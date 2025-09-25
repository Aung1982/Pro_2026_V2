Imports System.Data.SqlClient
Imports System.Data.SQLite

Public Class FrmFindStockItem
    Public SearchFrom As String
    Private Sub BcodeSet()
        Dim ds As New DataSet
        Dim qy As String = " Where Store = N'" & LoginStore & "'"
        Dim qyLite As String = " Where Store = '" & LoginStore & "'"
        ds = New DataSet()

        If SrvCloud = "f" Then
            Dim da As SqlDataAdapter
            da = New SqlDataAdapter("Select Barcode From TblStock " & qy & "  Group By Barcode", conn)
            da.Fill(ds, "A")
        Else
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select Barcode From TblStock " & qyLite & "  Group By Barcode", con_off)
            da.Fill(ds, "A")
        End If
        Dim R As DataRow = ds.Tables("A").NewRow
        R("Barcode") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        CboSerch.DataSource = ds.Tables("A")
        CboSerch.DisplayMember = "Barcode"
    End Sub
    Private Sub CatgSet()
        Dim ds As New DataSet
        ds = New DataSet()

        If SrvCloud = "f" Then
            Dim da As SqlDataAdapter
            da = New SqlDataAdapter("Select Catg From TblStock Where Store = N'" & LoginStore & "' Group by Catg", conn)
            da.Fill(ds, "A")
        Else
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select Catg From TblStock Where Store = '" & LoginStore & "' Group by Catg", con_off)
            da.Fill(ds, "A")
        End If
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

        If SrvCloud = "f" Then
            Dim da As SqlDataAdapter
            da = New SqlDataAdapter("Select StockName From TblStock " & qy & " Group By StockName", conn)
            da.Fill(ds, "A")
        Else
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select StockName From TblStock " & qyLite & " Group By StockName", con_off)
            da.Fill(ds, "A")
        End If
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

            Case "နေရာ"
                Dim dt As DataTable
                Dim ds As New DataSet
                ds = New DataSet()
                If SrvCloud = "f" Then
                    Dim da As SqlDataAdapter
                    da = New SqlDataAdapter("Select Store From TblStore", conn)
                    da.Fill(ds, "A")
                Else
                    Dim da As SQLiteDataAdapter
                    da = New SQLiteDataAdapter("Select Store From TblStore", con_off)
                    da.Fill(ds, "A")
                End If

                dt = ds.Tables("A")
                'Dim R As DataRow = ds.Tables("A").NewRow
                'R("Store") = ""
                'ds.Tables("A").Rows.InsertAt(R, 0)

                CboSerch.DataSource = ds.Tables("A")
                CboSerch.DisplayMember = "Store"

            Case "အမည်"
                StoreSet()
                'Case "အချက်အလက်မစုံသောပစ္စည်းများ"
                '    Dim Sq As String = " Where rKey = '" & RegKey & "'"
                '    Dim Sc_ As String = " and Store = N'" & LoginStore & "'"
                '    'If St_StockQtyCtrl = 1 Then
                '    'Sc_ = Sc_ & " and Qty <= '0'"
                '    'End If
                '    'Sc_ = Sc_ & " and Price <= '0'"
                '    Sc_ = Sc_ & " and (Price <= '0' Or Qty <= '0')"
                '    Me.Cursor = Cursors.WaitCursor
                '    UCRtnEdit.U.ReportSellByDate(Sq & Sc_)
                '    Me.Cursor = Cursors.Arrow
                '    Me.Close()

        End Select

    End Sub
    Private Sub CboSerch_KeyDown(sender As Object, e As KeyEventArgs) Handles CboSerch.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                If CboSerch.Text <> "" Then 'And cboDoType.Text = "Barcode" Then
                    Dim Sq As String = " Where rKey = '" & RegKey & "'"
                    If SrvCloud = "f" Then Sq = " Where AID > 0"
                    Dim Sc_ As String = " and Store = N'" & LoginStore & "'"
                        Select Case cboDoType.Text
                            Case "Barcode"
                                Sq = Sq & " and Barcode = N'" & CboSerch.Text & "'" & Sc_
                            Case "အမျိုးအစား"
                                Sq = Sq & " and Catg = N'" & CboSerch.Text & "'" & Sc_
                            Case "နေရာ"
                                Sq = Sq & " and Store = N'" & CboSerch.Text & "'"
                            Case "အမည်"
                                Sq = Sq & " and StockName = N'" & CboSerch.Text & "'" & Sc_
                                'Case "အဝါရောင် ပစ္စည်းများ"
                                '    'Dim Sq As String = " Where rKey = '" & RegKey & "'"
                                '    'Dim Sc_ As String = " and Store = N'" & LoginStore & "'"
                                '    If St_StockQtyCtrl = 1 Then
                                '        Sc_ = Sc_ & " and Qty <= '0'"
                                '    End If
                                '    Sc_ = Sc_ & " and Price <= '0'"

                                '    Me.Cursor = Cursors.WaitCursor
                                '    UCRtnEdit.U.ReportSellByDate(Sq & Sc_)
                                '    Me.Cursor = Cursors.Arrow
                                '    Me.Close()
                        End Select
                        Me.Cursor = Cursors.WaitCursor
                    'If SearchFrom = "1" Then
                    '    UCItemRegister.U.ReportSellByDate(Sq)
                    'ElseIf SearchFrom = "2" Then
                    '    UCItemSetPrice.U.ReportSellByDate(Sq)
                    'End If
                    If SearchFrom = "1" Then
                        'If SrvCloud = "f" Then UCItemRegister.U.ReportSellByDate(Sq)
                        UCItemRegister.U.ReportSellByDateItemRegister(cboDoType.Text, CboSerch.Text)
                    ElseIf SearchFrom = "2" Then

                        'If SrvCloud = "f" Then UCItemSetPrice.U.ReportSellByDate(Sq)
                        UCItemSetPrice.U.ReportSellByDate(cboDoType.Text, CboSerch.Text)

                    End If

                    Me.Cursor = Cursors.Arrow
                        Me.Close()
                    End If

        End Select

    End Sub
End Class