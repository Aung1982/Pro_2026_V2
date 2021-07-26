Imports System.Data.SqlClient
Imports System.Data.SQLite

Module Mud_OfflineToOnline
    Public Sub OfflineSaleOnline(ByVal TbAID As Integer)
        Dim Exq As String = ""
        Dim ds As New DataSet
        Dim da As SQLiteDataAdapter
        'IDate TEXT,SvData TEXT,SvData2
        da = New SQLiteDataAdapter("Select SvData,SvData2 From TblOffSale Where AID = '" & TbAID & "' LIMIT 1", con_off)
        da.Fill(ds, "E")
        If ds.Tables("E").Rows.Count > 0 Then
            Exq = Exq & ds.Tables("E").Rows(0).Item("SvData").ToString
            Dim Exq_2Qury() As String = ds.Tables("E").Rows(0).Item("SvData2").ToString.Split("£")
            'Dim t As String = "Select Qty,AID from TblStock Where Barcode = N'A001' and Store = N'Main Store' and rKey = 'AA' and CrStd = '0' and Qty > 0 Order By AID ASC©1Select Qty,AID from TblStock Where Barcode = N'f01' and Store = N'Main Store' and rKey = 'AA' and CrStd = '0' and Qty > 0 Order By AID ASC©1®"
            'Dim tt() As String = t.Split("£")
            For i As Integer = 0 To Exq_2Qury.Length - 1
                If Exq_2Qury(i) <> "" Then
                    Dim Gt_() As String = Exq_2Qury(i).Split("§")
                    Exq = Exq & UpdStock(Gt_(0), Gt_(1))
                    Exq = Exq & GetPPrice(Gt_(2), Gt_(1))
                End If
            Next

        End If
        If Exq <> "" Then
            If CreateTBL(Exq) = True Then
                CreateTBL_Off("Delete From TblOffSale Where AID = '" & TbAID & "' LIMIT 1")
            End If
        End If
    End Sub
    Private Function GetPPrice(ByVal BCode As String, ByVal Qty As Double) As String
        'TblPurchasePrice AID, SName, Qty, Price, Store, rKey
        'Dim RtnLst() As String
        'ReDim RtnLst(1)
        Dim Rtn As String = ""
        ' Dim RtnPrice As Double = 0
        Dim LoopCount As Integer = 0
        Dim OQty As Double = Qty
        Dim da1 As SqlDataAdapter
        Dim ds1 As New DataSet
        Dim Sq_ As String = "Select Qty,AID,Price from TblPurchasePrice Where SName = N'" & BCode & "' and rKey = '" & RegKey & "' and Qty > 0 Order By AID ASC"
        da1 = New SqlDataAdapter(Sq_, conn) ' and Store = N'" & St & "'
        da1.Fill(ds1, "F")
        If ds1.Tables("F").Rows().Count > 0 Then
            For i As Integer = 0 To ds1.Tables("F").Rows.Count - 1
                If OQty > 0 Then
                    If ds1.Tables("F").Rows(i).Item("Qty") >= OQty Then
                        'RtnPrice += ds1.Tables("F").Rows(i).Item("Price")
                        LoopCount += 1
                        If ds1.Tables("F").Rows(i).Item("Qty") = OQty Then Rtn = Rtn & "Delete From TblPurchasePrice  WHERE AID = '" & ds1.Tables("F").Rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
                        If ds1.Tables("F").Rows(i).Item("Qty") > OQty Then Rtn = Rtn & "UPDATE TblPurchasePrice SET Qty = Qty - '" & OQty & "' WHERE AID = '" & ds1.Tables("F").Rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
                        '  RtnLst(0) = RtnPrice / LoopCount
                        '   RtnLst(0) = Rtn
                        Return Rtn
                    Else
                        '  RtnPrice += ds1.Tables("F").Rows(i).Item("Price")
                        LoopCount += 1
                        OQty = OQty - ds1.Tables("F").Rows(i).Item("Qty")
                        Rtn = Rtn & "Delete From TblPurchasePrice  WHERE AID = '" & ds1.Tables("F").Rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
                    End If
                Else
                    Return Rtn
                End If
            Next
        End If
        ' RtnLst(0) = 0
        'RtnLst(0) = ""
        Return ""
    End Function
    Private Function UpdStock(ByVal Sq_ As String, ByVal Qty As Double) As String
        Dim Rtn As String = ""
        Dim OQty As Double = Qty
        Dim da1 As SqlDataAdapter
        Dim ds1 As New DataSet
        'Dim Sq_ As String = "Select Qty,AID from TblStock Where Barcode = N'" & BCode & "' and Store = N'" & St & "' and rKey = '" & RegKey & "' and CrStd = '" & CrStd & "' and Qty > 0 Order By AID ASC"
        da1 = New SqlDataAdapter(Sq_, conn)
        da1.Fill(ds1, "F")
        If ds1.Tables("F").Rows().Count > 0 Then
            For i As Integer = 0 To ds1.Tables("F").Rows.Count - 1
                If OQty > 0 Then
                    If ds1.Tables("F").Rows(i).Item("Qty") >= OQty Then
                        Rtn = Rtn & "UPDATE TblStock SET Qty=Qty - '" & OQty & "' WHERE AID = '" & ds1.Tables("F").Rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
                        Return Rtn
                    Else
                        OQty = OQty - ds1.Tables("F").Rows(i).Item("Qty")
                        Rtn = Rtn & "UPDATE TblStock SET Qty= '0' WHERE AID = '" & ds1.Tables("F").Rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
                    End If
                Else
                    Return Rtn
                End If
            Next
        End If
        Return ""
    End Function
End Module
