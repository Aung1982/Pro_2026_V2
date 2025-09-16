Imports System.Data.SqlClient
Module Mod_Public
    'TblPurchase (IDate,VNo,Barcode,StockName,Catg,Qty,Price,Store,SID,rKey)
    ' INTO TblStock (Barcode,StockName,Catg,Qty,SPrice1,SPrice2,Reorder,Store,rKey
    Public Sub Db_Updating()

    End Sub
    Public Function ChkDboff(ByVal v1 As String) As Boolean
        Try
            Dim sqladp As SqlDataAdapter = New SqlDataAdapter(v1, conn)
            Dim ds As New DataSet
            sqladp.Fill(ds, "Table")
            If ds.Tables("Table").Rows.Count > 0 Then
                Return True
            Else
                Return False
            End If
        Catch ex As Exception
            Return False
        End Try
    End Function
End Module
