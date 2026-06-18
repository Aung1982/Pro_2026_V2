Imports System.Data.SQLite
Imports System.Threading
Imports Newtonsoft.Json.Linq

Public Class UCItemSetPrice
    Public Shared U As UCItemSetPrice
    Dim UC_ItemOut As UCItemOut
    Dim Dgv_Row As DataGridView

    Dim sAID As Integer
    Dim isByOne As Boolean
    Public Sub New()
        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
            'Throw New Exception("UCRegisterItem must be created on STA thread")
            Exit Sub
        End If
        InitializeComponent()
        U = Me
    End Sub
    Private Sub DgvDesign(ByVal dgv As DataGridView)
        With dgv
            .RowTemplate.Height = 38
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft11
            .ColumnHeadersDefaultCellStyle.Font = Ft11

            .ColumnHeadersDefaultCellStyle.BackColor = Color.White ' Color.FromArgb(125, 125, 125)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White ' Color.FromArgb(125, 125, 125)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(91, 91, 91)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(91, 91, 91)

            .AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 247, 247) '  Color.WhiteSmoke

            .GridColor = Color.FromArgb(190, 190, 190)
            .DefaultCellStyle.BackColor = Color.FromArgb(247, 247, 247) 'Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.White ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub
    Private Sub DgvDesign2(ByVal dgv As DataGridView)
        With dgv
            .RowTemplate.Height = 38
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft11
            .ColumnHeadersDefaultCellStyle.Font = Ft11

            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(125, 125, 125)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(125, 125, 125)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(125, 125, 125)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White

            .AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 247, 247) '  Color.WhiteSmoke

            .GridColor = Color.FromArgb(190, 190, 190)
            .DefaultCellStyle.BackColor = Color.FromArgb(247, 247, 247) 'Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.White ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub
    Public Sub LoadIni()
        If isOwnerAccount(RegAcNo) = False Then
            lblAll.Visible = False
            btnAll.Visible = False
        Else
            lblAll.Visible = True
            btnAll.Visible = True
        End If
        sAID = 0
        isByOne = False
        Dgv_Row = Me.DgvRow
        cboDoType.SelectedIndex = 0
        pnlByOneAction.Visible = True
        pnlAllAction.Visible = False
        chkDoAction.Checked = True
        CatgSet_byStore()
        If x_VrInPoint = True Then
            DgvPrice.Columns(1).DefaultCellStyle.Format = "N2"
            DgvPrice.Columns(2).DefaultCellStyle.Format = "N2"
            DgvPrice.Columns(3).DefaultCellStyle.Format = "N2"
            DgvPrice.Columns(4).DefaultCellStyle.Format = "N2"
        Else
            DgvPrice.Columns(1).DefaultCellStyle.Format = "N0"
            DgvPrice.Columns(2).DefaultCellStyle.Format = "N0"
            DgvPrice.Columns(3).DefaultCellStyle.Format = "N0"
            DgvPrice.Columns(4).DefaultCellStyle.Format = "N0"
        End If

        Select Case St_NumSalePrice
            Case 1
                DgvPrice.Columns(3).Visible = False
                DgvPrice.Columns(4).Visible = False
            Case 2
                DgvPrice.Columns(4).Visible = False
        End Select
    End Sub
    Private Sub CatgSet_byStore()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select Catg From TblStock Where Store = '" & LoginStore & "' Group by Catg", con_off)
        da.Fill(ds, "A")
        Dim R As DataRow = ds.Tables("A").NewRow
        R("Catg") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)

        cboStoreByCatg.DataSource = ds.Tables("A")
        cboStoreByCatg.DisplayMember = "Catg"
    End Sub

    'Public Sub Visi_Std()
    '    With DgvRow
    '        .Columns(7).Visible = True
    '        .Columns(8).Visible = True

    '        .Columns(13).Visible = True
    '        .Columns(14).Visible = True
    '        .Columns(15).Visible = True
    '        .Columns(16).Visible = True

    '        .Columns(17).Visible = True
    '        .Columns(18).Visible = True
    '        .Columns(19).Visible = True
    '        .Columns(20).Visible = True
    '    End With
    '    With DgvRow
    '        Select Case St_NumSalePrice
    '            Case 2
    '                .Columns(8).Visible = False

    '                .Columns(17).Visible = False
    '                .Columns(18).Visible = False
    '                .Columns(19).Visible = False
    '                .Columns(20).Visible = False
    '            Case 1
    '                .Columns(7).Visible = False
    '                .Columns(8).Visible = False

    '                .Columns(13).Visible = False
    '                .Columns(14).Visible = False
    '                .Columns(15).Visible = False
    '                .Columns(16).Visible = False

    '                .Columns(17).Visible = False
    '                .Columns(18).Visible = False
    '                .Columns(19).Visible = False
    '                .Columns(20).Visible = False
    '                'For i = 14 + 1 To 23 + 1
    '                '    .Columns(i).Visible = False
    '                'Next
    '        End Select
    '    End With
    'End Sub

    Public Async Sub ReportSellByDate(ByVal cboDoType As String, ByVal CboSerch As String)
        Try
            sAID = 0
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("LoginStore") = LoginStore
            jsonObject("cboDoType") = cboDoType
            jsonObject("CboBlcSerch") = CboSerch
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("Stock/ReportSellByDateSetPrice_2", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                Dgv_Row.Rows.Clear()
                For i As Integer = 0 To dt.Rows().Count - 1
                    Dgv_Row.Rows.Add()
                    With Dgv_Row.Rows(i)
                        .Cells(0).Value = i + 1
                        .Cells(1).Value = dt.Rows(i).Item("Store").ToString
                        .Cells(2).Value = dt.Rows(i).Item("Barcode").ToString
                        .Cells(3).Value = dt.Rows(i).Item("StockName").ToString
                        .Cells(4).Value = dt.Rows(i).Item("Catg").ToString
                        .Cells(5).Value = dt.Rows(i).Item("SubCatg").ToString
                        .Cells(6).Value = dt.Rows(i).Item("AID")
                        .Cells(7).Value = dt.Rows(i).Item("CrStd")
                        .Cells(8).Value = dt.Rows(i).Item("BrdnName").ToString
                        .Height = 38

                        Select Case cboDoType
                            Case "Barcode", "အမည်"
                                sAID = dt.Rows(0).Item("AID")
                                isByOne = True
                                pnlAllAction.Visible = False
                                pnlByOneAction.Visible = True
                                Find_SaleUnit(dt.Rows(0).Item("sUName").ToString) 'sUName
                                'lblPPrice.Text = "ဝယ်ဈေး၊ ( ၁ " & dt.Rows(0).Item("UName").ToString & ") " & Tp(dt.Rows(0).Item("PPrice")).ToString & " ks"
                                Dim CrStd As Integer = dt.Rows(0).Item("CrStd")
                                With DgvPrice 'FrmPurchaseInSalePriceShow.DgvRow
                                    If CrStd = 0 Then
                                        .Columns(2).HeaderText = "လက်လီ Ks"
                                        .Columns(3).HeaderText = "လက်ကား Ks"
                                        .Columns(4).HeaderText = "လက်ကား Ks"

                                        .Rows(0).Cells(1).Value = "" 'dt.Rows(0).Item("PPrice")
                                        .Rows(0).Cells(2).Value = dt.Rows(0).Item("D1")
                                        .Rows(0).Cells(3).Value = dt.Rows(0).Item("D2")
                                        .Rows(0).Cells(4).Value = dt.Rows(0).Item("D3")

                                        .Rows(1).Cells(1).Value = dt.Rows(0).Item("PPrice") / .Rows(1).Cells(5).Value
                                        .Rows(1).Cells(2).Value = dt.Rows(0).Item("SPrice1")
                                        .Rows(1).Cells(3).Value = dt.Rows(0).Item("SPrice2")
                                        .Rows(1).Cells(4).Value = dt.Rows(0).Item("SPrice3")
                                        'DgvPrice .Rows(3).Cells(5).Value
                                        .Rows(2).Cells(1).Value = .Rows(1).Cells(1).Value / .Rows(2).Cells(5).Value
                                        .Rows(2).Cells(2).Value = dt.Rows(0).Item("Su2Price1")
                                        .Rows(2).Cells(3).Value = dt.Rows(0).Item("Su2Price2")
                                        .Rows(2).Cells(4).Value = dt.Rows(0).Item("Su2Price3")

                                        .Rows(3).Cells(1).Value = .Rows(2).Cells(1).Value / .Rows(3).Cells(5).Value
                                        .Rows(3).Cells(2).Value = dt.Rows(0).Item("Su3Price1")
                                        .Rows(3).Cells(3).Value = dt.Rows(0).Item("Su3Price2")
                                        .Rows(3).Cells(4).Value = dt.Rows(0).Item("Su3Price3")

                                        .Rows(4).Cells(1).Value = .Rows(3).Cells(1).Value / .Rows(4).Cells(5).Value
                                        .Rows(4).Cells(2).Value = dt.Rows(0).Item("Su4Price1")
                                        .Rows(4).Cells(3).Value = dt.Rows(0).Item("Su4Price2")
                                        .Rows(4).Cells(4).Value = dt.Rows(0).Item("Su4Price3")
                                    Else
                                        .Columns(2).HeaderText = "လက်လီ " & Std_Currency
                                        .Columns(3).HeaderText = "လက်ကား " & Std_Currency
                                        .Columns(4).HeaderText = "လက်ကား " & Std_Currency
                                        '.Rows(0).Cells(1).Value = dt.Rows(0).Item("PPrice")
                                        '.Rows(0).Cells(2).Value = dt.Rows(0).Item("PPrice")
                                        '.Rows(0).Cells(3).Value = dt.Rows(0).Item("PPrice")
                                        .Rows(0).Cells(1).Value = ""
                                        .Rows(0).Cells(2).Value = dt.Rows(0).Item("D1")
                                        .Rows(0).Cells(3).Value = dt.Rows(0).Item("D2")
                                        .Rows(0).Cells(4).Value = dt.Rows(0).Item("D3")

                                        .Rows(1).Cells(1).Value = dt.Rows(0).Item("PPrice") / .Rows(1).Cells(5).Value
                                        .Rows(1).Cells(2).Value = dt.Rows(0).Item("FSPrice1")
                                        .Rows(1).Cells(3).Value = dt.Rows(0).Item("FSPrice2")
                                        .Rows(1).Cells(4).Value = dt.Rows(0).Item("FSPrice3")

                                        .Rows(2).Cells(1).Value = .Rows(1).Cells(1).Value / .Rows(2).Cells(5).Value
                                        .Rows(2).Cells(2).Value = dt.Rows(0).Item("FSu2Price1")
                                        .Rows(2).Cells(3).Value = dt.Rows(0).Item("FSu2Price2")
                                        .Rows(2).Cells(4).Value = dt.Rows(0).Item("FSu2Price3")

                                        .Rows(3).Cells(1).Value = .Rows(2).Cells(1).Value / .Rows(3).Cells(5).Value
                                        .Rows(3).Cells(2).Value = dt.Rows(0).Item("FSu3Price1")
                                        .Rows(3).Cells(3).Value = dt.Rows(0).Item("FSu3Price2")
                                        .Rows(3).Cells(4).Value = dt.Rows(0).Item("FSu3Price3")

                                        .Rows(4).Cells(1).Value = .Rows(3).Cells(1).Value / .Rows(4).Cells(5).Value
                                        .Rows(4).Cells(2).Value = dt.Rows(0).Item("FSu4Price1")
                                        .Rows(4).Cells(3).Value = dt.Rows(0).Item("FSu4Price2")
                                        .Rows(4).Cells(4).Value = dt.Rows(0).Item("FSu4Price3")
                                    End If
                                    'If FrmPurchaseInSalePriceShow.chkSaleCury.Checked Then ရောင်းဈေး သတ်မှတ်တဲ့ နေရာ - အဝယ်မဟုတ်
                                    '    .Rows(3).Cells(3).Value = rows(0).Item("Su4Price3")
                                    'End If
                                End With
                            Case Else
                                isByOne = False
                                'sAID = dt.Rows(0).Item("AID")
                                Find_SaleUnit_PPrice(dt.Rows(0).Item("sUName").ToString) 'sUName
                                With DgvPriceByPer
                                    .Rows(0).Cells(1).Value = "0"
                                    .Rows(0).Cells(2).Value = "0"
                                    .Rows(0).Cells(3).Value = "0"
                                    .Rows(0).Cells(4).Value = "%"

                                    .Rows(1).Cells(1).Value = "0"
                                    .Rows(1).Cells(2).Value = "0"
                                    .Rows(1).Cells(3).Value = "0"
                                    .Rows(1).Cells(4).Value = "%"

                                    .Rows(2).Cells(1).Value = "0"
                                    .Rows(2).Cells(2).Value = "0"
                                    .Rows(2).Cells(3).Value = "0"
                                    .Rows(2).Cells(4).Value = "%"

                                    .Rows(3).Cells(1).Value = "0"
                                    .Rows(3).Cells(2).Value = "0"
                                    .Rows(3).Cells(3).Value = "0"
                                    .Rows(3).Cells(4).Value = "%"
                                End With
                                pnlByOneAction.Visible = False
                                pnlAllAction.Visible = True
                        End Select
                    End With
                Next
                Rpt_Print_Label = "Sale Price"
                Rpt_Print_Dgv = Dgv_Row
            End If
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("Error: " & ex.Message)
        End Try

    End Sub
    '    Private Sub DataGridView1_CellContentClick(sender As System.Object, e As DataGridViewCellEventArgs) ' Handles DataGridView1.CellContentClick
    '        Dim senderGrid = DirectCast(sender, DataGridView)
    '        If TypeOf senderGrid.Columns(e.ColumnIndex) Is DataGridViewButtonColumn AndAlso
    'e.RowIndex >= 0 Then
    '            Dim g_ As String = Dgv_Row.CurrentRow.Cells(4).Value.ToString
    '            If g_ <> "Update" Then
    '                'MsgBox("Already Updated!")
    '                Exit Sub
    '            End If
    '            Try
    '                If e.ColumnIndex = 4 Then
    '                    With Dgv_Row.CurrentRow
    '                        Dim upd As String = ""
    '                        Dim jsonObjectnew As New JObject()
    '                        jsonObjectnew("rkey") = RegKey
    '                        jsonObjectnew("CrStd") = Dgv_Row.CurrentRow.Cells(23).Value.ToString
    '                        jsonObjectnew("Reorder") = .Cells(20 + 1).Value.ToString
    '                        jsonObjectnew("D1") = .Cells(5 + 1).Value.ToString
    '                        jsonObjectnew("D2") = .Cells(6 + 1).Value.ToString
    '                        jsonObjectnew("D3") = .Cells(7 + 1).Value.ToString
    '                        jsonObjectnew("SPrice1") = .Cells(8 + 1).Value.ToString
    '                        jsonObjectnew("Su2Price1") = .Cells(9 + 1).Value.ToString
    '                        jsonObjectnew("Su3Price1") = .Cells(10 + 1).Value.ToString
    '                        jsonObjectnew("Su4Price1") = .Cells(11 + 1).Value.ToString
    '                        jsonObjectnew("SPrice2") = .Cells(12 + 1).Value.ToString
    '                        jsonObjectnew("Su2Price2") = .Cells(13 + 1).Value.ToString
    '                        jsonObjectnew("Su3Price2") = .Cells(14 + 1).Value.ToString
    '                        jsonObjectnew("Su4Price2") = .Cells(15 + 1).Value.ToString
    '                        jsonObjectnew("SPrice3") = .Cells(16 + 1).Value.ToString
    '                        jsonObjectnew("Su2Price3") = .Cells(17 + 1).Value.ToString
    '                        jsonObjectnew("Su3Price3") = .Cells(18 + 1).Value.ToString
    '                        jsonObjectnew("Su4Price3") = .Cells(19 + 1).Value.ToString
    '                        jsonObjectnew("Store") = .Cells(1).Value.ToString
    '                        jsonObjectnew("Barcode") = .Cells(2).Value.ToString
    '                        jsonObjectnew("RegAcNo") = RegAcNo

    '                        Dim jsonToSendnew As String = jsonObjectnew.ToString()
    '                        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Stock/UpdatePricePurchase", jsonToSendnew)
    '                        If responseDictnew.ContainsKey("message") Then
    '                            If responseDictnew("std") = 0 Then
    '                                Dim upd_SLite As String = responseDictnew("upd_SLite").ToString
    '                                CreateTBL_Off(upd_SLite)
    '                                .Cells(4).Value = "Updated"
    '                                .Cells(4).Style.ForeColor = Color.Gray
    '                                .Cells(4).Style.Font = Ft11I
    '                            Else

    '                            End If
    '                            MsgBox(responseDictnew("message").ToString)
    '                        End If
    '                    End With
    '                ElseIf e.ColumnIndex = 6 Then
    '                End If
    '            Catch ex As Exception
    '                Me.Cursor = Cursors.Arrow
    '            End Try
    '            Me.Cursor = Cursors.Arrow
    '        End If

    '    End Sub

    Private Sub UCItemSetPrice_Load(sender As Object, e As EventArgs) Handles Me.Load
        DgvDesign2(DgvRow)
        DgvDesign(DgvPrice)
        DgvDesign(DgvPriceByPer)
    End Sub
    Private Sub cboDoType_TextChanged(sender As Object, e As EventArgs) Handles cboDoType.TextChanged
        cboStoreByCatg.Visible = False
        btnFind.Visible = False
        btnSerch.Visible = True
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

                cboStoreByCatg.Visible = True
                btnFind.Visible = True
                btnSerch.Visible = False
            Case "အမည်"
                StoreSet()
            Case "အမျိုးအစားခွဲ"
                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select SubCatg From TblCatg Group By SubCatg", con_off)
                da.Fill(ds, "A")
                Dim R As DataRow = ds.Tables("A").NewRow
                R("SubCatg") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                CboSerch.DataSource = ds.Tables("A")
                CboSerch.DisplayMember = "SubCatg"
        End Select

    End Sub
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

        cboStoreByCatg.DataSource = ds.Tables("A")
        cboStoreByCatg.DisplayMember = "Catg"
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
    Private Sub CboSerch_KeyDown(sender As Object, e As KeyEventArgs) Handles CboSerch.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Serch_data()
        End Select
    End Sub
    Private Sub Find_SaleUnit_PPrice(ByVal v1 As String)
        Try
            DgvPriceByPer.Rows.Clear()
            Dim ds As New DataSet
            ds = New DataSet()
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select pUName,sUName,u1Name,u2Name,u3Name,u4Name,u1Qty,u2Qty,u3Qty,u4Qty From TblSaleUnit Where sUName = '" & v1 & "' LIMIT 1", con_off)
            da.Fill(ds, "A")
            If ds.Tables("A").Rows().Count > 0 Then
                With ds.Tables("A").Rows(0)
                    With DgvPriceByPer
                        .Rows.Add()
                        .Rows(0).Cells(0).Value = ds.Tables("A").Rows(0).Item("u1Name")
                        .Rows(0).Height = 38
                        .Rows(0).Cells(0).ReadOnly = True
                        .Rows(0).Cells(1).ReadOnly = False
                        .Rows(0).Cells(2).ReadOnly = False
                        .Rows(0).Cells(3).ReadOnly = False
                        .Rows(0).Cells(4).ReadOnly = True

                        .Rows.Add()
                        .Rows(1).Cells(0).Value = ds.Tables("A").Rows(0).Item("u2Name")
                        .Rows(1).Height = 38
                        .Rows(1).Cells(0).ReadOnly = True
                        .Rows(1).Cells(1).ReadOnly = False
                        .Rows(1).Cells(2).ReadOnly = False
                        .Rows(1).Cells(3).ReadOnly = False
                        .Rows(1).Cells(4).ReadOnly = True
                        If ds.Tables("A").Rows(0).Item("u2Name").ToString = "" Then .Rows(1).Visible = False

                        .Rows.Add()
                        .Rows(2).Cells(0).Value = ds.Tables("A").Rows(0).Item("u3Name")
                        .Rows(2).Height = 38
                        .Rows(2).Cells(0).ReadOnly = True
                        .Rows(2).Cells(1).ReadOnly = False
                        .Rows(2).Cells(2).ReadOnly = False
                        .Rows(2).Cells(3).ReadOnly = False
                        .Rows(2).Cells(4).ReadOnly = True
                        If ds.Tables("A").Rows(0).Item("u3Name").ToString = "" Then .Rows(2).Visible = False

                        .Rows.Add()
                        .Rows(3).Cells(0).Value = ds.Tables("A").Rows(0).Item("u4Name")
                        .Rows(3).Height = 38
                        .Rows(3).Cells(0).ReadOnly = True
                        .Rows(3).Cells(1).ReadOnly = False
                        .Rows(3).Cells(2).ReadOnly = False
                        .Rows(3).Cells(3).ReadOnly = False
                        .Rows(3).Cells(4).ReadOnly = True
                        If ds.Tables("A").Rows(0).Item("u4Name").ToString = "" Then .Rows(3).Visible = False
                    End With
                End With

            Else
                DgvPriceByPer.Rows.Clear()
            End If

        Catch ex As Exception
            MsgBox("Error : " & ex.Message)
        End Try
    End Sub
    Private Sub Find_SaleUnit(ByVal v1 As String)
        Try
            DgvPrice.Rows.Clear()
            Dim ds As New DataSet
            ds = New DataSet()
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select pUName,sUName,u1Name,u2Name,u3Name,u4Name,u1Qty,u2Qty,u3Qty,u4Qty From TblSaleUnit Where sUName = '" & v1 & "' LIMIT 1", con_off)
            da.Fill(ds, "A")
            If ds.Tables("A").Rows().Count > 0 Then
                With ds.Tables("A").Rows(0)
                    'Dim s_ As String = .Item("u1Qty") & " - " & .Item("u1Name")
                    'If .Item("u2Name") <> "" Then s_ = s_ & ", " & .Item("u2Qty") & " - " & .Item("u2Name")
                    'If .Item("u3Name") <> "" Then s_ = s_ & ", " & .Item("u3Qty") & " - " & .Item("u3Name")
                    'If .Item("u4Name") <> "" Then s_ = s_ & ", " & .Item("u4Qty") & " - " & .Item("u4Name")
                    'sUAID.Text = .Item("sUName").ToString
                    With DgvPrice
                        'For Discount
                        '.Rows.Add()
                        '.Rows(0).Cells(0).Value = "ဝယ်ဈေး"
                        '.Rows(0).Height = 38
                        '.Rows(0).Cells(0).ReadOnly = True
                        '.Rows(0).Cells(1).ReadOnly = True
                        '.Rows(0).Cells(2).ReadOnly = True
                        '.Rows(0).Cells(3).ReadOnly = True

                        .Rows.Add()
                        .Rows(0).Cells(0).Value = "Discount %"
                        .Rows(0).Height = 38
                        .Rows(0).Cells(0).ReadOnly = True
                        .Rows(0).Cells(1).ReadOnly = True
                        .Rows(0).Cells(2).ReadOnly = False
                        .Rows(0).Cells(3).ReadOnly = False
                        .Rows(0).Cells(4).ReadOnly = False

                        .Rows.Add()
                        .Rows(1).Cells(0).Value = ds.Tables("A").Rows(0).Item("u1Name")
                        .Rows(1).Height = 38
                        .Rows(1).Cells(0).ReadOnly = True
                        .Rows(1).Cells(1).ReadOnly = True
                        .Rows(1).Cells(2).ReadOnly = False
                        .Rows(1).Cells(3).ReadOnly = False
                        .Rows(1).Cells(4).ReadOnly = False
                        .Rows(1).Cells(5).Value = ds.Tables("A").Rows(0).Item("u1Qty")

                        .Rows.Add()
                        .Rows(2).Cells(0).Value = ds.Tables("A").Rows(0).Item("u2Name")
                        .Rows(2).Height = 38
                        .Rows(2).Cells(0).ReadOnly = True
                        .Rows(2).Cells(1).ReadOnly = True
                        .Rows(2).Cells(2).ReadOnly = False
                        .Rows(2).Cells(3).ReadOnly = False
                        .Rows(2).Cells(4).ReadOnly = False
                        .Rows(2).Cells(5).Value = ds.Tables("A").Rows(0).Item("u2Qty")
                        If ds.Tables("A").Rows(0).Item("u2Name").ToString = "" Then .Rows(2).Visible = False

                        .Rows.Add()
                        .Rows(3).Cells(0).Value = ds.Tables("A").Rows(0).Item("u3Name")
                        .Rows(3).Height = 38
                        .Rows(3).Cells(0).ReadOnly = True
                        .Rows(3).Cells(1).ReadOnly = True
                        .Rows(3).Cells(2).ReadOnly = False
                        .Rows(3).Cells(3).ReadOnly = False
                        .Rows(3).Cells(4).ReadOnly = False
                        .Rows(3).Cells(5).Value = ds.Tables("A").Rows(0).Item("u3Qty")
                        If ds.Tables("A").Rows(0).Item("u3Name").ToString = "" Then .Rows(3).Visible = False

                        .Rows.Add()
                        .Rows(4).Cells(0).Value = ds.Tables("A").Rows(0).Item("u4Name")
                        .Rows(4).Height = 38
                        .Rows(4).Cells(0).ReadOnly = True
                        .Rows(4).Cells(1).ReadOnly = True
                        .Rows(4).Cells(2).ReadOnly = False
                        .Rows(4).Cells(3).ReadOnly = False
                        .Rows(4).Cells(4).ReadOnly = False
                        .Rows(4).Cells(5).Value = ds.Tables("A").Rows(0).Item("u4Qty")
                        If ds.Tables("A").Rows(0).Item("u4Name").ToString = "" Then .Rows(4).Visible = False
                    End With

                    'lblSaleUnit.Text = "အရောင်း Unit (" & s_ & ")"
                    'lblU1Sale.Text = .Item("u1Name")
                    'lblU2Sale.Text = .Item("u2Name")
                    'lblU3Sale.Text = .Item("u3Name")
                    'lblU4Sale.Text = .Item("u4Name")
                    'Visi_SUnit()
                End With

            Else
                DgvPrice.Rows.Clear()
                'sUAID.Text = ""
                'lblSaleUnit.Text = ""
                'LbluPrc()
            End If

        Catch ex As Exception
            MsgBox("Error : " & ex.Message)
        End Try
    End Sub

    Private Sub EditByOne(ByVal isAll As Integer)
        If sAID = 0 Then
            MsgBox("Select Data First!")
            Exit Sub
        End If

        'New Adding
        Dim isOverPPrice As Integer = 0
        Dim isPercent As Integer = 0
        Dim AmountUpDown As Double = 0
        If chkDoActionByPPriceBO.Checked Then
            AmountUpDown = ChangeNumber(txtBOAmount.Text)
            If AmountUpDown = 0 Then
                MsgBox("ပမာဏထည့်ပါ။")
                Exit Sub
            End If
            isOverPPrice = 1
            If ChkBOPercent.Checked Then isPercent = 1
        End If
        'End Adding

        Dim upd As String = ""
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("rkey") = RegKey
        jsonObjectnew("CrStd") = Dgv_Row.Rows(0).Cells(7).Value.ToString

        If isAll = 0 Then
            jsonObjectnew("Store") = Dgv_Row.Rows(0).Cells(1).Value.ToString
        Else
            jsonObjectnew("Store") = "" 'Dgv_Row.Rows(0).Cells(1).Value.ToString
        End If

        jsonObjectnew("Barcode") = Dgv_Row.Rows(0).Cells(2).Value.ToString
        jsonObjectnew("RegAcNo") = RegAcNo
        jsonObjectnew("AID") = sAID.ToString

        jsonObjectnew("isOverPPrice") = isOverPPrice.ToString
        jsonObjectnew("isPercent") = isPercent.ToString
        jsonObjectnew("AmountUpDown") = AmountUpDown.ToString
        jsonObjectnew("StockName") = Dgv_Row.Rows(0).Cells(3).Value.ToString
        'jsonObjectnew("Reorder") = .Cells(20 + 1).Value.ToString
        With DgvPrice
            jsonObjectnew("D1") = ChangeNumber(.Rows(0).Cells(2).Value.ToString).ToString
            jsonObjectnew("D2") = ChangeNumber(.Rows(0).Cells(3).Value.ToString).ToString
            jsonObjectnew("D3") = ChangeNumber(.Rows(0).Cells(4).Value.ToString).ToString

            jsonObjectnew("SPrice1") = ChangeNumber(.Rows(1).Cells(2).Value.ToString).ToString
            jsonObjectnew("SPrice2") = ChangeNumber(.Rows(1).Cells(3).Value.ToString).ToString
            jsonObjectnew("SPrice3") = ChangeNumber(.Rows(1).Cells(4).Value.ToString).ToString

            jsonObjectnew("Su2Price1") = ChangeNumber(.Rows(2).Cells(2).Value.ToString).ToString
            jsonObjectnew("Su2Price2") = ChangeNumber(.Rows(2).Cells(3).Value.ToString).ToString
            jsonObjectnew("Su2Price3") = ChangeNumber(.Rows(2).Cells(4).Value.ToString).ToString

            jsonObjectnew("Su3Price1") = ChangeNumber(.Rows(3).Cells(2).Value.ToString).ToString
            jsonObjectnew("Su3Price2") = ChangeNumber(.Rows(3).Cells(3).Value.ToString).ToString
            jsonObjectnew("Su3Price3") = ChangeNumber(.Rows(3).Cells(4).Value.ToString).ToString

            jsonObjectnew("Su4Price1") = ChangeNumber(.Rows(4).Cells(2).Value.ToString).ToString
            jsonObjectnew("Su4Price2") = ChangeNumber(.Rows(4).Cells(3).Value.ToString).ToString
            jsonObjectnew("Su4Price3") = ChangeNumber(.Rows(4).Cells(4).Value.ToString).ToString
        End With

        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Stock/UpdatePricePurchase", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                'Dim upd_SLite As String = responseDictnew("upd_SLite").ToString
                'CreateTBL_Off(upd_SLite)
            End If
            MsgBox(responseDictnew("message").ToString)
        End If

        Dgv_Row.Rows.Clear()
        DgvPrice.Rows.Clear()
        pnlByOneAction.Visible = True
        sAID = 0
        isByOne = False
    End Sub
    Private Sub EditByAllPercent(ByVal isAll As Integer)

        If chkDoActionByPPrice.Checked = False Then
            MsgBox("Check      ရာခိုင်နှုန်းဖြင့် သတ်မှတ်မည်!")
            Exit Sub
        End If
        If cboDoType.Text = "" Or CboSerch.Text = "" Then
            MsgBox("ရှာဖွေပုံစံမရှိပါ, ပြန်လည်ရှာဖွေပါ။")
            Exit Sub
        End If

        Dim upd As String = ""
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("rkey") = RegKey
        jsonObjectnew("DoType") = cboDoType.Text
        jsonObjectnew("CboSerch") = CboSerch.Text
        jsonObjectnew("RegAcNo") = RegAcNo
        jsonObjectnew("isAll") = isAll
        With DgvPriceByPer
            jsonObjectnew("SPrice1") = ChangeNumber(.Rows(0).Cells(1).Value.ToString).ToString
            jsonObjectnew("SPrice2") = ChangeNumber(.Rows(0).Cells(2).Value.ToString).ToString
            jsonObjectnew("SPrice3") = ChangeNumber(.Rows(0).Cells(3).Value.ToString).ToString

            jsonObjectnew("Su2Price1") = ChangeNumber(.Rows(1).Cells(1).Value.ToString).ToString
            jsonObjectnew("Su2Price2") = ChangeNumber(.Rows(1).Cells(2).Value.ToString).ToString
            jsonObjectnew("Su2Price3") = ChangeNumber(.Rows(1).Cells(3).Value.ToString).ToString

            jsonObjectnew("Su3Price1") = ChangeNumber(.Rows(2).Cells(1).Value.ToString).ToString
            jsonObjectnew("Su3Price2") = ChangeNumber(.Rows(2).Cells(2).Value.ToString).ToString
            jsonObjectnew("Su3Price3") = ChangeNumber(.Rows(2).Cells(3).Value.ToString).ToString

            jsonObjectnew("Su4Price1") = ChangeNumber(.Rows(3).Cells(1).Value.ToString).ToString
            jsonObjectnew("Su4Price2") = ChangeNumber(.Rows(3).Cells(2).Value.ToString).ToString
            jsonObjectnew("Su4Price3") = ChangeNumber(.Rows(3).Cells(3).Value.ToString).ToString
        End With

        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Stock/UpdatePricePurchaseListByPer", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                'Dim upd_SLite As String = responseDictnew("upd_SLite").ToString
                'CreateTBL_Off(upd_SLite)
            End If
            MsgBox(responseDictnew("message").ToString)
        End If

        Dgv_Row.Rows.Clear()
        DgvPrice.Rows.Clear()
        DgvPriceByPer.Rows.Clear()

        sAID = 0
        isByOne = False
    End Sub
    Private Sub EditByAll(ByVal isAll As Integer)
        If chkDoAction.Checked = False Then
            MsgBox("Check confirm!")
            Exit Sub
        End If
        If cboDoType.Text = "" Or CboSerch.Text = "" Then
            MsgBox("ရှာဖွေပုံစံမရှိပါ, ပြန်လည်ရှာဖွေပါ။")
            Exit Sub
        End If
        Dim UpDownAmt As Double = ChangeNumber(txtAmount.Text).ToString()
        If UpDownAmt = 0 Then
            MsgBox("Empty Amount!")
            Exit Sub
        End If
        Dim upd As String = ""
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("rkey") = RegKey
        Dim Act As String = "Amt"
        If ChkPercent.Checked Then Act = "%"
        jsonObjectnew("Action") = Act
        jsonObjectnew("Amount") = ChangeNumber(txtAmount.Text).ToString
        jsonObjectnew("DoType") = cboDoType.Text
        jsonObjectnew("CboSerch") = CboSerch.Text
        jsonObjectnew("isAll") = isAll
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Stock/UpdatePricePurchase_ByList", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                'Dim upd_SLite As String = responseDictnew("upd_SLite").ToString
                'CreateTBL_Off(upd_SLite)
            End If
            MsgBox(responseDictnew("message").ToString)
        End If

        ChkPercent.Checked = False
        txtAmount.Text = "0"
        Dgv_Row.Rows.Clear()
        DgvPrice.Rows.Clear()
        pnlByOneAction.Visible = True
        sAID = 0
        isByOne = False
    End Sub

    Private Async Sub DeleteStock()
        Try
            Dim b_ As String = Dgv_Row.Rows(0).Cells(2).Value.ToString
            Dim s_ As String = Dgv_Row.Rows(0).Cells(3).Value.ToString

            Dim d2 As Integer = MessageBox.Show("Barcode: " & b_ & ", Stock Name: " & s_ & " ကိုဖျက်မည်", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 <> 6 Then
                Exit Sub
            End If

            'Dim isConvert As Integer = ChangeNumber(Dgv_Row.Rows(0).Cells(12).Value.ToString)
            'Dim Qty_ As Double = ChangeNumber(Dgv_Row.Rows(0).Cells(13).Value)
            ''If isConvert = 0 Then
            'If Qty_ > 0.0001 Or Qty_ < 0 Then
            '    MsgBox("ဖျက်မရပါ၊ လက်ကျန်အရေအတွက်ရှိနေပါသည်။")
            '    Exit Sub
            'End If
            'End If
            Dim rtn As String = ""
            Dim jsonObject As New JObject()
            jsonObject("Rkey") = RegKey
            jsonObject("bcode") = b_
            jsonObject("store") = Dgv_Row.Rows(0).Cells(1).Value.ToString
            jsonObject("user") = RegAcNo
            'jsonObject("isconver") = isConvert
            jsonObject("stkname") = s_
            Dim jsonToSend As String = jsonObject.ToString()
            'Dim dt As DataTable
            Dim api As ApiResult = Await PostJsonToApi_DT("Stock/sp_DeleteConversionItemdt_2", jsonToSend)
            If api.Success Then
                rtn = api.val_1
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            If rtn = "Success" Then
                MsgBox("Delete Complete!")
                Dgv_Row.Rows.Remove(Dgv_Row.CurrentRow)
            Else
                MsgBox(rtn)
            End If
        Catch Ex As Exception
            MsgBox(Ex.Message)
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        DeleteStock()
    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles btnSerch.Click
        Serch_data()
    End Sub
    Private Sub Serch_data()
        lblDelStock.Visible = False
        btnDelete.Visible = False
        If CboSerch.Text <> "" Then 'And cboDoType.Text = "Barcode" Then
            Dim Sq As String = " Where rKey = '" & RegKey & "'"
            Dim Sc_ As String = " and Store = N'" & LoginStore & "'"
            Select Case cboDoType.Text
                Case "Barcode"
                    lblDelStock.Visible = True
                    btnDelete.Visible = True
                    Sq = Sq & " and Barcode = N'" & CboSerch.Text & "'" & Sc_
                Case "အမျိုးအစား"
                    Sq = Sq & " and Catg = N'" & CboSerch.Text & "'" & Sc_
                Case " အမျိုးအစားခွဲ"
                    Sq = Sq & " and SubCatg = N'" & CboSerch.Text & "'" & Sc_
                'Case "ဆိုင် / ဆိုင်ခွဲ"
                '    Sq = Sq & " and Store = N'" & CboSerch.Text & "'"
                Case "အမည်"
                    lblDelStock.Visible = True
                    btnDelete.Visible = True
                    Sq = Sq & " and StockName = N'" & CboSerch.Text & "'" & Sc_
            End Select
            sAID = 0
            ReportSellByDate(cboDoType.Text, CboSerch.Text)
        End If
    End Sub

    Private Sub btnFind_Click(sender As Object, e As EventArgs) Handles btnFind.Click
        If CboSerch.Text <> "" Then
            Dim Sq As String = " Where rKey = '" & RegKey & "'"
            Dim Sc_ As String = " and Store = N'" & CboSerch.Text & "'"
            If cboStoreByCatg.Text <> "" Then
                Sc_ = Sc_ & " and Catg = N'" & cboStoreByCatg.Text & "'"
            End If
        Else
            MsgBox("ဆိုင်အမည် ရွေးချယ်ပါ!")
            Exit Sub
        End If
        sAID = 0
        lblDelStock.Visible = False
        btnDelete.Visible = False
        ReportSellByDate(cboDoType.Text, CboSerch.Text)
    End Sub

    Private Sub DgvPrice_EditingControlShowing(sender As Object, e As DataGridViewEditingControlShowingEventArgs) Handles DgvPrice.EditingControlShowing
        Dim tb As TextBox = TryCast(e.Control, TextBox)
        If tb Is Nothing Then Exit Sub
        ' duplicate handler မဖြစ်အောင်
        RemoveHandler tb.TextChanged, AddressOf PriceTextChanged
        AddHandler tb.TextChanged, AddressOf PriceTextChanged
    End Sub

    Private Sub PriceTextChanged(sender As Object, e As EventArgs)
        If Not DgvPrice.IsCurrentCellInEditMode Then Exit Sub
        Dim tb As TextBox = CType(sender, TextBox)
        Dim rowIndex As Integer = DgvPrice.CurrentCell.RowIndex
        Dim colIndex As Integer = DgvPrice.CurrentCell.ColumnIndex
        Dim val As Decimal = 0
        Decimal.TryParse(tb.Text, val)
        DgvPrice.Rows(rowIndex).Cells(colIndex).Value = val
    End Sub
    Private Sub DgvPrice_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles DgvPrice.CellEndEdit
        Dim cell = DgvPrice.Rows(e.RowIndex).Cells(e.ColumnIndex)
        If cell.Value Is Nothing OrElse cell.Value.ToString.Trim = "" Then
            cell.Value = 0
        End If
        'RecalcRow(e.RowIndex)
    End Sub
    'By Group

    Private Sub DgvPriceByPer_EditingControlShowing(sender As Object, e As DataGridViewEditingControlShowingEventArgs) Handles DgvPriceByPer.EditingControlShowing
        Dim tb As TextBox = TryCast(e.Control, TextBox)
        If tb Is Nothing Then Exit Sub
        ' duplicate handler မဖြစ်အောင်
        RemoveHandler tb.TextChanged, AddressOf PriceTextChangedDgvPriceByPer
        AddHandler tb.TextChanged, AddressOf PriceTextChangedDgvPriceByPer
    End Sub

    Private Sub PriceTextChangedDgvPriceByPer(sender As Object, e As EventArgs)
        If Not DgvPriceByPer.IsCurrentCellInEditMode Then Exit Sub
        Dim tb As TextBox = CType(sender, TextBox)
        Dim rowIndex As Integer = DgvPriceByPer.CurrentCell.RowIndex
        Dim colIndex As Integer = DgvPriceByPer.CurrentCell.ColumnIndex
        Dim val As Decimal = 0
        Decimal.TryParse(tb.Text, val)
        DgvPriceByPer.Rows(rowIndex).Cells(colIndex).Value = val
    End Sub
    Private Sub DgvPriceByPer_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles DgvPriceByPer.CellEndEdit
        Dim cell = DgvPriceByPer.Rows(e.RowIndex).Cells(e.ColumnIndex)
        If cell.Value Is Nothing OrElse cell.Value.ToString.Trim = "" Then
            cell.Value = 0
        End If
        'RecalcRow(e.RowIndex)
    End Sub

    Private Sub btnAll_Click(sender As Object, e As EventArgs) Handles btnAll.Click
        If isByOne And sAID > 0 Then
            EditByOne(1)
        Else
            If chkDoAction.Checked Then
                EditByAll(1)
            Else
                EditByAllPercent(1)
            End If
        End If
    End Sub

    Private Sub btnByOne_Click(sender As Object, e As EventArgs) Handles btnByOne.Click
        If isByOne And sAID > 0 Then
            EditByOne(0)
        Else
            If chkDoAction.Checked Then
                EditByAll(0)
            Else
                EditByAllPercent(0)
            End If
        End If
    End Sub
End Class
