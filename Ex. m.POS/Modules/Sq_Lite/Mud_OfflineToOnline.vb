
Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq

Module Mud_OfflineToOnline

    Public Sub OfflineSaleOnline() 'ByVal TbAID As Integer)
        Try
            Dim ds As New DataSet
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select AID,SvData,VrNo From TblOffSale order by AID ASC", con_off) ''  Where VrNo IS NOT NULL
            da.Fill(ds, "E")
            If ds.Tables("E").Rows.Count > 0 Then
                For k As Integer = 0 To ds.Tables("E").Rows.Count - 1
                    If ds.Tables("E").Rows(k).Item("VrNo").ToString <> "" And ds.Tables("E").Rows(k).Item("SvData").ToString <> "" Then
                        Dim jsonStr As String = ds.Tables("E").Rows(k).Item("SvData").ToString
                        Dim CompleteStd As Boolean = False
                        'Dim jobj As JObject = JObject.Parse(jsonStr)
                        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi_ForSale("Sale/SaveSale3", jsonStr, "1")
                        If responseDictnew.ContainsKey("message") Then
                            CompleteStd = responseDictnew("std")
                        End If
                        If CompleteStd = False Then
                            SaveOfflineSale(jsonStr, "TblErrLog")
                        End If
                        CreateTBL_Off("Delete From TblOffSale Where AID = '" & ds.Tables("E").Rows(k).Item("AID").ToString & "'")
                    End If

                Next
            End If
        Catch ex As Exception
            '   MsgBox("Error Offfline Sale to Online Sale. " & ex.Message)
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
