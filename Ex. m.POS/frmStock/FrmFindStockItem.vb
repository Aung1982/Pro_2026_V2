Imports System.Data.SQLite

Public Class FrmFindStockItem
    Dim UC_ItemRegister As UCRegisterItem
    Dim UC_ItemSetPrice As UCItemSetPrice
    Public SearchFrom As String
    Private Sub BcodeSet()
        Dim ds As New DataSet
        Dim qy As String = " Where Store = N'" & LoginStore & "'"
        Dim qyLite As String = " Where Store = '" & LoginStore & "'"
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select Barcode From TblStock " & qyLite & "  Group By Barcode", con_off)
        da.Fill(ds, "A")
        Dim R As DataRow = ds.Tables("A").NewRow
        R("Barcode") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        CboSerch.DataSource = ds.Tables("A")
        CboSerch.DisplayMember = "Barcode"
    End Sub
    Private Sub CatgSet()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select Catg From TblStock Where Store = '" & LoginStore & "' Group by Catg", con_off)
        da.Fill(ds, "A")
        Dim R As DataRow = ds.Tables("A").NewRow
        R("Catg") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        CboSerch.DataSource = ds.Tables("A")
        CboSerch.DisplayMember = "Catg"
    End Sub
    Private Sub StoreSet()
        Dim ds As New DataSet
        Dim qy As String = " Where Store = N'" & LoginStore & "'"
        Dim qyLite As String = " Where Store = '" & LoginStore & "'"
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select StockName From TblStock " & qyLite & " Group By StockName", con_off)
        da.Fill(ds, "A")
        Dim R As DataRow = ds.Tables("A").NewRow
        R("StockName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        CboSerch.DataSource = ds.Tables("A")
        CboSerch.DisplayMember = "StockName"
    End Sub

    Private Sub cboDoType_TextChanged(sender As Object, e As EventArgs) Handles cboDoType.TextChanged
        Select Case cboDoType.Text
            Case "Barcode"
                BcodeSet()
            Case "အမျိုးအစား"
                CatgSet()

            Case "ဆိုင် / ဆိုင်ခွဲ"
                Dim dt As DataTable
                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select Store From TblStore", con_off)
                da.Fill(ds, "A")
                dt = ds.Tables("A")
                CboSerch.DataSource = ds.Tables("A")
                CboSerch.DisplayMember = "Store"

            Case "အမည်"
                StoreSet()
        End Select

    End Sub
    Private Sub CboSerch_KeyDown(sender As Object, e As KeyEventArgs) Handles CboSerch.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                If CboSerch.Text <> "" Then 'And cboDoType.Text = "Barcode" Then
                    Dim Sq As String = " Where rKey = '" & RegKey & "'"
                    Dim Sc_ As String = " and Store = N'" & LoginStore & "'"
                    Select Case cboDoType.Text
                        Case "Barcode"
                            Sq = Sq & " and Barcode = N'" & CboSerch.Text & "'" & Sc_
                        Case "အမျိုးအစား"
                            Sq = Sq & " and Catg = N'" & CboSerch.Text & "'" & Sc_
                        Case "ဆိုင် / ဆိုင်ခွဲ"
                            Sq = Sq & " and Store = N'" & CboSerch.Text & "'"
                        Case "အမည်"
                            Sq = Sq & " and StockName = N'" & CboSerch.Text & "'" & Sc_
                    End Select
                    Me.Cursor = Cursors.WaitCursor
                    If SearchFrom = "1" Then
                        FrmStockRegister.ReportSellByDateItemRegister(cboDoType.Text, CboSerch.Text)
                    ElseIf SearchFrom = "2" Then
                        UC_ItemSetPrice.U.ReportSellByDate(cboDoType.Text, CboSerch.Text)
                    End If
                    'If SearchFrom = "1" Then
                    '    UC_ItemRegister.U.ReportSellByDateItemRegister(cboDoType.Text, CboSerch.Text)
                    'ElseIf SearchFrom = "2" Then
                    '    UC_ItemSetPrice.U.ReportSellByDate(cboDoType.Text, CboSerch.Text)
                    'End If
                    Me.Cursor = Cursors.Arrow
                    Me.Close()
                End If

        End Select

    End Sub
End Class