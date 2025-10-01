Imports System.Data.SqlClient
Imports System.Data.SQLite

Module Mud_OfflineToOnline


    Public Function Upload_ToWeb(ByVal v1 As String, ByVal D_type As String) As Boolean
        Try
            Dim da As SQLiteDataAdapter
            Dim ds As New DataSet
            da = New SQLiteDataAdapter(v1, con_off)
            da.Fill(ds, "E")
            If ds.Tables("E").Rows().Count > 0 Then
                Dim xRowsLoaded As Long = 0
                Dim xBcp As New SqlBulkCopy(conn, SqlBulkCopyOptions.[Default], Nothing)
                xBcp.DestinationTableName = D_type
                xBcp.BatchSize = ds.Tables("E").Rows.Count
                xBcp.BulkCopyTimeout = 0
                If conn.State = ConnectionState.Closed Then
                    conn.Open()
                End If
                xBcp.WriteToServer(ds.Tables("E"))
                xRowsLoaded = ds.Tables("E").Rows.Count
                xBcp.Close()
                If conn.State = ConnectionState.Open Then
                    conn.Close()
                End If

            End If
            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function

    Public Function Upload_ToCloud(ByVal v1 As String, ByVal D_type As String) As Boolean 'ByVal N_ As Integer,
        Try
            '@@@@@@
            Dim Ins_1 As String = ""
            Dim da As SQLiteDataAdapter
            Dim ds As New DataSet
            da = New SQLiteDataAdapter(v1, con_off)
            da.Fill(ds, "E")
            If ds.Tables("E").Rows.Count > 0 Then
                Dim ClmName As String = ""
                Dim Clm_Count As Integer = ds.Tables("E").Columns.Count - 1
                For i As Integer = 0 To Clm_Count
                    ClmName = ClmName & ds.Tables("E").Columns(i).ColumnName
                    If i <> Clm_Count Then
                        ClmName = ClmName & ","
                    End If
                Next
                Ins_1 = "Insert Into " & D_type & " (" & ClmName & ") values "
                For k As Integer = 0 To ds.Tables("E").Rows.Count - 1
                    Dim Add_Dta As String = "("
                    For j As Integer = 0 To Clm_Count
                        With ds.Tables("E")
                            If j = Clm_Count Then
                                Add_Dta = Add_Dta & "N'" & .Rows(k).Item(j) & "'"
                            Else
                                Add_Dta = Add_Dta & "N'" & .Rows(k).Item(j) & "',"
                            End If
                        End With
                    Next
                    'New
                    If (k Mod 500 = 0) And k <> 0 Then
                        If Ins_1 <> "" Then
                            If CreateTBL(Ins_1 & Add_Dta & ");") = True Then
                                Ins_1 = "Insert Into " & D_type & " (" & ClmName & ") values "
                            End If
                        End If
                    Else
                        If k = ds.Tables("E").Rows.Count - 1 Then
                            Add_Dta = Add_Dta & ");"
                        Else
                            Add_Dta = Add_Dta & "),"
                        End If
                        Ins_1 = Ins_1 & Add_Dta
                    End If
                    'end
                Next
                CreateTBL(Ins_1)
            End If
            'If D_type = "TblTopup" Then
            '    WriteToDLL("SaveToCloudTopUp", Ins_1)
            'End If
            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function
    Public Sub OfflineSaleOnline() 'ByVal TbAID As Integer)
        Try
            Dim dt_Consign As New DataTable()
            dt_Consign.Columns.Add("Barcode", GetType(String))
            dt_Consign.Columns.Add("Qty", GetType(Double))
            dt_Consign.Columns.Add("Store", GetType(String))
            dt_Consign.Columns.Add("rKey", GetType(String))

            Dim dt_Exp As New DataTable()
            dt_Exp.Columns.Add("Barcode", GetType(String))
            dt_Exp.Columns.Add("Qty", GetType(Double))
            dt_Exp.Columns.Add("Store", GetType(String))
            dt_Exp.Columns.Add("rKey", GetType(String))
            dt_Exp.Columns.Add("ExpDate", GetType(String))
            '=========================================

            Dim u_qy As String = ""
            Dim u_qyLite As String = ""
            Dim Exq As String = ""
            Dim ds As New DataSet
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select AID,SvData,SvData2,VrNo From TblOffSale order by AID ASC", con_off)
            da.Fill(ds, "E")
            If ds.Tables("E").Rows.Count > 0 Then
                For k As Integer = 0 To ds.Tables("E").Rows.Count - 1
                    Exq = Exq & ds.Tables("E").Rows(k).Item("SvData").ToString
                    If ds.Tables("E").Rows(k).Item("SvData2").ToString <> "" Then
                        Dim Exq_2Qury() As String = ds.Tables("E").Rows(k).Item("SvData2").ToString.Split("£")
                        For i As Integer = 0 To Exq_2Qury.Length - 1
                            If Exq_2Qury(i) <> "" Then
                                Dim Gt_() As String = Exq_2Qury(i).Split("§")
                                Exq = Exq & Gt_(0)
                                Exq = Exq & GetPPrice(Gt_(2), Gt_(1), Gt_(3), Gt_(4))
                                '    Private Function GetPPrice(ByVal SName As String, ByVal Qty As Double, ByVal Sro As String, ByVal expDt As String) As String
                                If is_ExpiredUsed = True Then
                                    u_qy = u_qy & " and SName = N'" & Gt_(2) & "' and Store = N'" & Gt_(3) & "'"
                                    u_qyLite = u_qyLite & " Where SName = '" & Gt_(2) & "' and Store = '" & Gt_(3) & "'"
                                End If
                            End If
                        Next
                    End If
                    'Excute
                    If Exq <> "" Then
                        If DoSaleProcedure(Exq, ds.Tables("E").Rows(k).Item("VrNo").ToString, False, dt_Consign, dt_Exp, 0) = True Then
                            Exq = ""
                            If CreateTBL_Off("Delete From TblOffSale Where AID = '" & ds.Tables("E").Rows(k).Item("AID").ToString & "'") = False Then
                                MsgBox("Error.")
                            End If
                            If is_ExpiredUsed = True And u_qy <> "" Then
                                ReIni_SqLite_PPrice(u_qyLite, RegKey, conn, u_qy)
                            End If
                        Else
                            Dim SqLiteSave As String = "INSERT INTO TblErrLog (IDate,SvData,SvData2) values ('" & Today.Date & "',""" & Exq & """,'Sale')"
                            CreateTBL_Off(SqLiteSave)
                        End If
                    End If
                    'End Excute
                Next
            End If
        Catch ex As Exception
            MsgBox("Error Offfline Sale to Online Sale. " & ex.Message)
        End Try
    End Sub

    Private Function GetPPrice(ByVal SName As String, ByVal Qty As Double, ByVal Sro As String, ByVal expDt As String) As String
        'New
        Dim Rtn As String = "Delete From TblPurchasePrice Where Qty <= 0 and rKey = '" & RegKey & "';"
        Dim OQty As Double = Qty
        Dim da1 As SqlDataAdapter
        Dim ds1 As New DataSet
        Dim Sq_ As String = "Select Qty,AID,Price from TblPurchasePrice Where SName = N'" & SName & "' and rKey = '" & RegKey & "' and Store = N'" & Sro & "' Order By AID ASC"
        If is_ExpiredUsed = True And IsDate(expDt) = True Then
            Sq_ = "Select Qty,AID,Price from TblPurchasePrice Where SName = N'" & SName & "' and rKey = '" & RegKey & "' and Store = N'" & Sro & "' and ExpDate = '" & expDt & "' Order By AID ASC"
        End If
        da1 = New SqlDataAdapter(Sq_, conn)
        da1.Fill(ds1, "F")
        If ds1.Tables("F").Rows().Count > 0 Then
            For i As Integer = 0 To ds1.Tables("F").Rows.Count - 1
                If OQty > 0 Then
                    If ds1.Tables("F").Rows(i).Item("Qty") >= OQty Then
                        If ds1.Tables("F").Rows(i).Item("Qty") = OQty Then Rtn = Rtn & "Delete From TblPurchasePrice  WHERE AID = '" & ds1.Tables("F").Rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
                        If ds1.Tables("F").Rows(i).Item("Qty") > OQty Then Rtn = Rtn & "UPDATE TblPurchasePrice SET Qty = Round(Qty - '" & OQty & "',5) WHERE AID = '" & ds1.Tables("F").Rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
                        Return Rtn
                    Else
                        OQty = OQty - ds1.Tables("F").Rows(i).Item("Qty")
                        Rtn = Rtn & "Delete From TblPurchasePrice  WHERE AID = '" & ds1.Tables("F").Rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
                    End If
                Else
                    Return Rtn
                End If
            Next
        Else
            Return Rtn
        End If
        Return Rtn

    End Function
    Public Function ReIni_SqLite_PPrice(ByVal LiteQy As String, ByVal rkey As String, ByVal conn_ As SqlConnection, ByVal qy As String) As String
        Dim DelSq As String = "Delete From TblPurchasePrice " & LiteQy
        Try 'AID,SName,Qty,Price
            Dim str As String = "Select Qty,AID,Price,SName,Store,CONVERT(VARCHAR(10), ExpDate, 103) AS ExpDate From TblPurchasePrice Where rKey = '" + rkey + "'" & qy
            Dim ds As New DataSet
            ds = New DataSet()
            Dim da As SqlDataAdapter
            da = New SqlDataAdapter(str, conn_)
            da.Fill(ds, "A")
            Dim dt As DataTable = ds.Tables("A")
            CreateTBL_Off(DelSq)
            If dt.Rows.Count > 0 Then
                Dim ClmName As String = ""
                Dim Clm_Count As Integer = dt.Columns.Count - 1
                For i As Integer = 0 To Clm_Count
                    ClmName = ClmName & dt.Columns(i).ColumnName
                    If i <> Clm_Count Then
                        ClmName = ClmName & ","
                    End If
                Next
                Dim Ins_1 As String = "Insert Into TblPurchasePrice (" & ClmName & ") values "
                For k As Integer = 0 To dt.Rows.Count - 1
                    Dim Add_Dta As String = "("
                    For j As Integer = 0 To Clm_Count
                        With dt
                            If j = Clm_Count Then
                                Add_Dta = Add_Dta & "'" & .Rows(k).Item(j) & "'"
                            Else
                                Add_Dta = Add_Dta & "'" & .Rows(k).Item(j) & "',"
                            End If
                        End With
                    Next
                    If k = dt.Rows.Count - 1 Then
                        Add_Dta = Add_Dta & ");"
                    Else
                        Add_Dta = Add_Dta & "),"
                    End If
                    Ins_1 = Ins_1 & Add_Dta
                Next
                CreateTBL_Off(Ins_1)
            End If
            Return ""
        Catch Ex As Exception
            Return ""
        End Try

    End Function
End Module
