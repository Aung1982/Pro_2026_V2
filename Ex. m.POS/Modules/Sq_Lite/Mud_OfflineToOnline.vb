
Imports System.Data.SQLite

Module Mud_OfflineToOnline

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

                                If is_ExpiredUsed = True Then
                                    u_qy = u_qy & " and SName = N'" & Gt_(2) & "' and Store = N'" & Gt_(3) & "'"
                                    u_qyLite = u_qyLite & " Where SName = '" & Gt_(2) & "' and Store = '" & Gt_(3) & "'"
                                End If
                            End If
                        Next
                    End If

                    'If Exq <> "" Then
                    '    If DoSaleProcedure(Exq, ds.Tables("E").Rows(k).Item("VrNo").ToString, False, dt_Consign, dt_Exp, 0) = True Then
                    '        Exq = ""
                    '        If CreateTBL_Off("Delete From TblOffSale Where AID = '" & ds.Tables("E").Rows(k).Item("AID").ToString & "'") = False Then
                    '            MsgBox("Error.")
                    '        End If
                    '        If is_ExpiredUsed = True And u_qy <> "" Then
                    '            'ReIni_SqLite_PPrice(u_qyLite, RegKey, conn, u_qy)
                    '        End If
                    '    Else
                    '        Dim SqLiteSave As String = "INSERT INTO TblErrLog (IDate,SvData,SvData2) values ('" & Today.Date & "',""" & Exq & """,'Sale')"
                    '        CreateTBL_Off(SqLiteSave)
                    '    End If
                    'End If

                Next
            End If
        Catch ex As Exception
            MsgBox("Error Offfline Sale to Online Sale. " & ex.Message)
        End Try
    End Sub

    'Public Function ReIni_SqLite_PPrice(ByVal LiteQy As String, ByVal rkey As String, ByVal conn_ As SqlConnection, ByVal qy As String) As String
    '    Dim DelSq As String = "Delete From TblPurchasePrice " & LiteQy
    '    Try 'AID,SName,Qty,Price
    '        Dim str As String = "Select Qty,AID,Price,SName,Store,CONVERT(VARCHAR(10), ExpDate, 103) AS ExpDate From TblPurchasePrice Where rKey = '" + rkey + "'" & qy
    '        Dim ds As New DataSet
    '        ds = New DataSet()
    '        Dim da As SqlDataAdapter
    '        da = New SqlDataAdapter(str, conn_)
    '        da.Fill(ds, "A")
    '        Dim dt As DataTable = ds.Tables("A")
    '        CreateTBL_Off(DelSq)
    '        If dt.Rows.Count > 0 Then
    '            Dim ClmName As String = ""
    '            Dim Clm_Count As Integer = dt.Columns.Count - 1
    '            For i As Integer = 0 To Clm_Count
    '                ClmName = ClmName & dt.Columns(i).ColumnName
    '                If i <> Clm_Count Then
    '                    ClmName = ClmName & ","
    '                End If
    '            Next
    '            Dim Ins_1 As String = "Insert Into TblPurchasePrice (" & ClmName & ") values "
    '            For k As Integer = 0 To dt.Rows.Count - 1
    '                Dim Add_Dta As String = "("
    '                For j As Integer = 0 To Clm_Count
    '                    With dt
    '                        If j = Clm_Count Then
    '                            Add_Dta = Add_Dta & "'" & .Rows(k).Item(j) & "'"
    '                        Else
    '                            Add_Dta = Add_Dta & "'" & .Rows(k).Item(j) & "',"
    '                        End If
    '                    End With
    '                Next
    '                If k = dt.Rows.Count - 1 Then
    '                    Add_Dta = Add_Dta & ");"
    '                Else
    '                    Add_Dta = Add_Dta & "),"
    '                End If
    '                Ins_1 = Ins_1 & Add_Dta
    '            Next
    '            CreateTBL_Off(Ins_1)
    '        End If
    '        Return ""
    '    Catch Ex As Exception
    '        Return ""
    '    End Try

    'End Function
End Module
