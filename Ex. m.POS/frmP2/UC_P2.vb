Imports System.Data.SQLite
Imports System.Threading
Imports Newtonsoft.Json.Linq
Imports Spire.Pdf.HtmlConverter

Public Class UC_P2
    Public Shared U As UC_P2
    Private GridPrinter As DataGridPrinter
    Public Shared dt_Src As DataTable = New DataTable()
    Public Shared SelectedCurrency As String
    Public Shared Dgv As DataGridView
    Public Shared lbl_Total, lbl_CustomerName, lbl_Qty, lbl_CurySign As Label
    Dim ItSelected As Boolean
    Private _toolTip As New ToolTip()
    Dim BCodeEnter As Boolean
    Dim _PUnit, _SUnit, _Catg, _SubCatg, _BrdName As String
    Dim isImei_ As Integer
    Public Shared CustName As String
    Public Shared CustID As Integer
    Public Shared ConsigID As Integer

    Public Shared Btn_New As PictureBox
    Public Shared txt_Barcode As TextBox
    Public PurchasedIMEI As String
    Public Shared AddCtrlStd As Boolean
    Private isSaleUnitInsert As Boolean
    Dim DgvEdit As Boolean
    Dim isStockIsNew As Boolean

    'Dim UCPOut2 As UC_POut2 = New UC_POut2
    Public Sub New()
        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
            'Throw New Exception("UCRegisterItem must be created on STA thread")
            Exit Sub
        End If
        InitializeComponent()
        U = Me
    End Sub
    'Edit Delete Qty
    Private Sub DataGridView1_EditingControlShowing(sender As System.Object, e As DataGridViewEditingControlShowingEventArgs) 'Handles SDgv.EditingControlShowing
        If DgvEdit = False Then
            Dim tb As TextBox = CType(e.Control, TextBox)
            AddHandler tb.PreviewKeyDown, AddressOf TextBox_PreviewKeyDown
            AddHandler tb.TextChanged, AddressOf txt_TextChanged
            DgvEdit = True
        End If
    End Sub
    Private Sub txt_TextChanged(sender As Object, e As EventArgs) ' Handles txtPackSize.TextChanged
        Dim txt As TextBox = sender
        Dim Ss As String = txt.Text
        If Ss <> "" Then Edit_Qty(Ss)
    End Sub
    Private Sub TextBox_PreviewKeyDown(ByVal sender As Object, ByVal e As PreviewKeyDownEventArgs)
        If e.KeyCode = Keys.Enter Or e.KeyCode = Keys.Return Then
            txtBarcode.Focus()
        End If
    End Sub
    Private Sub Edit_(ByVal edQty As Double)
        Try
            If Dgv.CurrentRow.Cells(1).Value.ToString = "" Then
                MsgBox("Can't Edit!")
                Exit Sub
            End If
            'Dim isFoc_ As Integer = 0
            'If chkFoc.Checked Then isFoc_ = 1
            'Dim qy As String = " Barcode = '" & txtBCode.Text.Trim & "' and Store = '" & LoginStore & "' and isFOC = '" & isFoc_ & "'"
            'If is_ExpiredUsed = True Then qy = " Barcode = '" & txtBCode.Text.Trim & "' and Store = '" & LoginStore & "' and ExpDate = '" & St_Dt & "' and isFOC = '" & isFoc_ & "'"

            Dim rows As DataRow() = dt_Src.Select(" Barcode = '" & Dgv.CurrentRow.Cells(1).Value.ToString & "'")
            If rows.Count > 0 Then
                Dim BPrice As Double = rows(0).Item("BPrice")
                Dim BDis As Double = rows(0).Item("BDis")
                rows(0).Item("Qty") = edQty
                rows(0).Item("Total") = (BPrice - BDis) * edQty
                BCodeEnter = True
                Panel3.Visible = False
                dt_Src.AcceptChanges()
                AddingToDgv()
                txtBCode.Focus()
            Else
                MsgBox("ပြင်မရပါ")
                Exit Sub
            End If

        Catch ex As Exception
            'MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub Edit_Qty(ByVal q As String)
        Try
            Dim RtQt As Double = ChangeNumber(q)
            If RtQt > 0 Then
                Edit_(RtQt)
                'EditSaleDgv(bCode, RtQt, cPrc, pSize)
            Else
                DeleteStock() '     DelSaleDgv(bCode, cPrc, pSize)
            End If
        Catch ex As Exception

        End Try
    End Sub

    'Private Sub EditSaleDgv(ByVal b_Code As String, ByVal EQt As Double, ByVal Price As Double, ByVal pz As Double)
    '    If LoginStore = "" Then
    '        MsgBox("Select Store!")
    '        Exit Sub
    '    End If

    '    Dim qy As String = " BCode = '" & b_Code & "' and DpyPrice = '" & Price & "' and pSize = '" & pz & "'"
    '    If b_Code = "" Then qy = " StockName = '" & SDgv.CurrentRow.Cells(2).Value.ToString & "' and DpyPrice = '" & Price & "'"
    '    Dim DpyUnit As String = ""
    '    Dim rows As DataRow() = dt_Src.Select(qy)
    '    If rows.Count > 0 Then
    '        Dim OQty As Double = 0
    '        Dim Pk As Double = rows(0).Item("pSize")
    '        If Pk > 0 Then
    '            OQty = EQt * Pk
    '        Else
    '            OQty = EQt
    '        End If
    '        rows(0).Item("DpyQty") = EQt
    '        rows(0).Item("Qty") = OQty
    '        rows(0).Item("Total") = EQt * rows(0).Item("DpyPrice")

    '        With SDgv.CurrentRow
    '            .Cells(3).Value = EQt
    '            .Cells(9).Value = OQty
    '            .Cells(7).Value = EQt * rows(0).Item("DpyPrice")
    '            Dim DRate As Double = ((rows(0).Item("Price") * ChangeNumber(rows(0).Item("Discount").ToString)) / 100) 'Item("Discount")
    '            .Cells(11).Value = (EQt * rows(0).Item("DpyPrice")) - (DRate * OQty)
    '        End With
    '        'SDgv.Update()
    '        'AddingToDgv()
    '        GetTota()
    '    Else
    '        MsgBox("ပြင်မရပါ")
    '        Exit Sub
    '    End If
    '    'AddingToDgv_CellEdit()
    'End Sub
    'Private Sub DelSaleDgv(ByVal b_Code As String, ByVal Price As Double, ByVal pz As Double)
    '    For Each row As DataRow In dt_Src.Rows
    '        If row.Item("BCode") = b_Code And row.Item("DpyPrice") = Price And row.Item("pSize") = pz Then
    '            dt_Src.Rows.Remove(row)
    '            SDgv.Rows.Remove(SDgv.CurrentRow)
    '            'AddingToDgv()
    '            For i As Integer = 0 To SDgv.Rows.Count - 1
    '                SDgv.Rows(i).Cells(0).Value = i + 1
    '            Next
    '            Exit Sub
    '        End If
    '    Next
    'End Sub
    Private Sub DeleteStock()
        'MenuStrip1.Hide()
        Try
            If Dgv.CurrentRow.Cells(1).Value.ToString = "" Then
                MsgBox("Can't Delete!")
                Exit Sub
            End If
            Dim Dr() As DataRow
            Dr = dt_Src.Select("Barcode = '" & Dgv.CurrentRow.Cells(1).Value.ToString & "'")
            For i As Integer = 0 To Dr.Length - 1
                If Dr(i).Item("Barcode") = Dgv.CurrentRow.Cells(1).Value.ToString Then
                    dt_Src.Rows.Remove(Dr(i))
                    Dgv.Rows.Remove(Dgv.CurrentRow)
                    Exit For
                End If
            Next
            dt_Src.AcceptChanges()
            AddingToDgv()
            'End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    'End
    Private Sub DgvDesign(ByVal dgv As DataGridView)
        With dgv
            .RowTemplate.Height = 38
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft11
            .ColumnHeadersDefaultCellStyle.Font = Ft11

            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(125, 125, 125)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(125, 125, 125)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White ' Color.FromArgb(125, 125, 125)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White

            .AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 247, 247) '  Color.WhiteSmoke

            .GridColor = Color.FromArgb(190, 190, 190)
            .DefaultCellStyle.BackColor = Color.FromArgb(247, 247, 247) 'Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.White ' Color.FromArgb(247, 247, 247) ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub
    Private Sub DgvDesign_White(ByVal dgv As DataGridView)
        With dgv
            .RowTemplate.Height = 38
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft11
            .ColumnHeadersDefaultCellStyle.Font = Ft11

            .ColumnHeadersDefaultCellStyle.BackColor = Color.White '  Color.FromArgb(125, 125, 125)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White '  Color.FromArgb(125, 125, 125)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(91, 91, 91) ' Color.White ' Color.FromArgb(125, 125, 125)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(91, 91, 91) ' Color.White

            .AlternatingRowsDefaultCellStyle.BackColor = Color.White ' Color.FromArgb(247, 247, 247) '  Color.WhiteSmoke

            .GridColor = Color.FromArgb(190, 190, 190)
            .DefaultCellStyle.BackColor = Color.White ' Color.FromArgb(247, 247, 247) 'Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.White ' Color.FromArgb(247, 247, 247) ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub
    Private Sub UC_P2_Load(sender As Object, e As EventArgs) Handles Me.Load
        DgvDesign(DGVSell)
        DgvDesign(DgvHeader)
        DgvDesign_White(DgvPrice)

        DgvDesign(DataGridView2)
        DgvDesign(DataGridView1)
    End Sub
    Private Sub DgvMoneyColumn()
        If x_VrInPoint = True Then
            Dgv.Columns(4).DefaultCellStyle.Format = "N2"
            Dgv.Columns(7).DefaultCellStyle.Format = "N2"
            Dgv.Columns(8).DefaultCellStyle.Format = "N2"

            DgvPrice.Columns(1).DefaultCellStyle.Format = "N2"
            DgvPrice.Columns(2).DefaultCellStyle.Format = "N2"
            DgvPrice.Columns(3).DefaultCellStyle.Format = "N2"
        Else
            Dgv.Columns(4).DefaultCellStyle.Format = "N0"
            Dgv.Columns(7).DefaultCellStyle.Format = "N0"
            Dgv.Columns(8).DefaultCellStyle.Format = "N0"

            DgvPrice.Columns(1).DefaultCellStyle.Format = "N0"
            DgvPrice.Columns(2).DefaultCellStyle.Format = "N0"
            DgvPrice.Columns(3).DefaultCellStyle.Format = "N0"
        End If
    End Sub
    Public Sub LoadIni()
        isStockIsNew = True
        SelectedCurrency = ""
        isImei_ = 0
        _PUnit = ""
        _SUnit = ""
        _Catg = ""
        _SubCatg = ""
        _BrdName = ""
        If P_p_Purchase = 0 Then
            txtBCode.Enabled = False
            MsgBox("Not Allowed!")
        Else
            txtBCode.Enabled = True
        End If
        BCodeEnter = False
        DgvEdit = False
        Panel3.Visible = False
        CtrlAdd()
        txtClrs_SUnit()

        If Std_Currency <> "" Then
            chkSaleCury.Visible = True
            chkSaleCury.Text = Std_Currency & "Sale"
        Else
            chkSaleCury.Visible = False
        End If
        If dt_Src.Columns.Count = 0 Then
            dt_Src.Columns.AddRange(New DataColumn() {
          New DataColumn("No.", GetType(Integer)),
          New DataColumn("Barcode", GetType(String)),
          New DataColumn("StockName", GetType(String)),
          New DataColumn("Catg", GetType(String)),
         New DataColumn("Reorder", GetType(Double)),
         New DataColumn("UName", GetType(String)),
         New DataColumn("BPrice", GetType(Double)),
         New DataColumn("BDisPer", GetType(Double)),
         New DataColumn("BDis", GetType(Double)),
         New DataColumn("SPrice1", GetType(Double)),
         New DataColumn("SPrice2", GetType(Double)),
         New DataColumn("SPrice3", GetType(Double)),
         New DataColumn("Su2Price1", GetType(Double)),
         New DataColumn("Su2Price2", GetType(Double)),
         New DataColumn("Su2Price3", GetType(Double)),
        New DataColumn("Su3Price1", GetType(Double)),
         New DataColumn("Su3Price2", GetType(Double)),
         New DataColumn("Su3Price3", GetType(Double)),
         New DataColumn("Su4Price1", GetType(Double)),
         New DataColumn("Su4Price2", GetType(Double)),
         New DataColumn("Su4Price3", GetType(Double)),
         New DataColumn("Qty", GetType(Double)),
         New DataColumn("Remark", GetType(String)),
         New DataColumn("Store", GetType(String)),
          New DataColumn("CrStd", GetType(Integer)),
         New DataColumn("Total", GetType(Double)),
         New DataColumn("sUName", GetType(String)),
           New DataColumn("ExpDate", GetType(String)),
            New DataColumn("SubCatg", GetType(String)),
             New DataColumn("BrdnName", GetType(String)),
              New DataColumn("IMEI_List", GetType(String)),
                New DataColumn("isIMEI", GetType(Integer)),
                 New DataColumn("isFOC", GetType(Integer))
        })
        End If

        dt_Src.Rows.Clear()
        ItSelected = False
        ToolTpLoad()
        txtClrs_1()

        'AddHandler Dgv.CellContentClick, AddressOf DataGridView1_CellContentClick
        Btn_New.BackgroundImage = My.Resources.sale_customer ' img_Sale_C
        CustID = 0
        ConsigID = 0
        CustName = ""
        DgvMoneyColumn()

        isSaleUnitInsert = False
        LoadForStockRegister()

        lblCurSign.Text = "Ks"
        Sf_Design()
        chkSaleCury.Checked = False
        If Std_Currency <> "" Then
            chkSaleCury.Visible = True
        Else
            chkSaleCury.Visible = False
        End If

        chkConsig.Checked = False
        If is_Consigment Then
            chkConsig.Visible = True
        Else
            chkConsig.Visible = False
        End If

    End Sub
    Private Sub Sf_Design()
        DgvHeader.Columns(5).Visible = False   ' Expire or Imei

        Dgv.Columns(5).Visible = False 'Expire
        Dgv.Columns(6).Visible = False 'IMEI

        pnlExpDate.Visible = False

        btnImei.Visible = False

        If is_ExpiredUsed = True Then
            pnlExpDate.Visible = True

            DgvHeader.Columns(5).Visible = True
            DgvHeader.Columns(5).HeaderText = "Expired Date"

            Dgv.Columns(5).Visible = True
        Else
            If is_ImeiUsed = True Then
                DgvHeader.Columns(5).Visible = True
                DgvHeader.Columns(5).HeaderText = "IMEI"
                Dgv.Columns(6).Visible = True
                btnImei.Visible = True
            End If
        End If

        Dim StNameClmW As Integer = Dgv.Columns(2).Width
        cboItemName.Width = StNameClmW
        pnlQty.Location = New Point(cboItemName.Location.X + StNameClmW + 1, 1)

        If is_PurchaseFocUsed Then
            'DgvHeader.Columns(4).HeaderText = "(FOC)ဝယ်ဈေး"
            chkFoc.Visible = True
            Label10.Visible = True
        Else
            'DgvHeader.Columns(4).HeaderText = "ဝယ်ဈေးနှုန်း"
            chkFoc.Visible = False
            Label10.Visible = False
        End If

        pnlPPrice.Location = New Point(pnlQty.Location.X + pnlQty.Width + 1, 1)

        If is_ExpiredUsed = True Then
            pnlExpDate.Location = New Point(pnlPPrice.Location.X + pnlPPrice.Width + 1, 1)

            txtDiscountDgv.Location = New Point(pnlExpDate.Location.X + pnlExpDate.Width + 1, 1)
            txtTotalDgv.Location = New Point(txtDiscountDgv.Location.X + txtDiscountDgv.Width + 1, 1)
        ElseIf is_ImeiUsed = True Then
            btnImei.Location = New Point(pnlPPrice.Location.X + pnlPPrice.Width + 1, 1)

            txtDiscountDgv.Location = New Point(btnImei.Location.X + btnImei.Width + 1, 1)
            txtTotalDgv.Location = New Point(txtDiscountDgv.Location.X + txtDiscountDgv.Width + 1, 1)
        Else
            txtDiscountDgv.Location = New Point(pnlPPrice.Location.X + pnlPPrice.Width + 1, 1)
            txtTotalDgv.Location = New Point(txtDiscountDgv.Location.X + txtDiscountDgv.Width + 1, 1)
        End If
        Select Case St_NumSalePrice
            Case 1
                FrmPurchaseInSalePriceShow.DgvRow.Columns(2).Visible = False
                FrmPurchaseInSalePriceShow.DgvRow.Columns(3).Visible = False
            Case 2
                FrmPurchaseInSalePriceShow.DgvRow.Columns(3).Visible = False
        End Select
        Select Case St_NumSalePrice
            Case 1
                DgvPrice.Columns(2).Visible = False
                DgvPrice.Columns(3).Visible = False
            Case 2
                DgvPrice.Columns(3).Visible = False
        End Select
    End Sub

    Public Sub CtrlAdd()
        AddCtrlStd = True
        Dgv = Me.DGVSell
        lbl_Total = Me.lblTotal
        lbl_CurySign = Me.lblCurSign
        lbl_CustomerName = Me.lblCustomerName
        lbl_Qty = Me.lblQty
        Btn_New = Me.btnIn
        txt_Barcode = Me.txtBCode
        If Dgv Is Nothing Then Exit Sub

        'RemoveHandler Dgv.CellDoubleClick, AddressOf DGVSell_CellDoubleClick
        RemoveHandler Dgv.CellContentClick, AddressOf DataGridView1_CellContentClick
        'RemoveHandler dt_Src.DefaultView.ListChanged, AddressOf Dt_ListChanged
        RemoveHandler Dgv.EditingControlShowing, AddressOf DataGridView1_EditingControlShowing

        'AddHandler Dgv.CellDoubleClick, AddressOf DGVSell_CellDoubleClick
        AddHandler Dgv.CellContentClick, AddressOf DataGridView1_CellContentClick
        'AddHandler dt_Src.DefaultView.ListChanged, AddressOf Dt_ListChanged
        AddHandler Dgv.EditingControlShowing, AddressOf DataGridView1_EditingControlShowing
    End Sub

    'Private Sub Dt_RowChanged(sender As Object, e As DataRowChangeEventArgs)
    '    If dt_Src.Rows.Count > 0 Then
    '        UC_POut2.Chk_Consig.Enabled = False
    '        UC_POut2.Chk_PurByCury.Enabled = False
    '    Else
    '        UC_POut2.Chk_Consig.Enabled = True
    '        UC_POut2.Chk_PurByCury.Enabled = True
    '    End If
    'End Sub
    Private Sub UC_P2_Enter(sender As Object, e As EventArgs) Handles Me.Enter
        If AddCtrlStd = False Then
            CtrlAdd()
        End If
    End Sub
    Private Sub UC_P2_VisibleChanged(sender As Object, e As EventArgs) Handles Me.VisibleChanged
        'If Me.Visible = False AndAlso AddCtrlStd = True Then
        '    CtrlRemove()
        'End If
    End Sub
    Private Sub UC_P2_Leave(sender As Object, e As EventArgs) Handles Me.Leave
        'If AddCtrlStd = True Then
        '    CtrlRemove()
        'End If
    End Sub
    Public Sub CtrlRemove()
        AddCtrlStd = False
        'RemoveHandler Dgv.CellDoubleClick, AddressOf DGVSell_CellDoubleClick
        RemoveHandler Dgv.CellContentClick, AddressOf DataGridView1_CellContentClick
        Dgv.Controls.Clear()
        lbl_Total.Controls.Clear()
        lbl_CurySign.Controls.Clear()
        lbl_CustomerName.Controls.Clear()
        lbl_Qty.Controls.Clear()
        Btn_New.Controls.Clear()
        txt_Barcode.Controls.Clear()
        If isSaleUnitInsert Then
            Get_CloudTblSaleUnit()
            SendNoti("SaleUnit", "")
        End If
    End Sub
    Public Sub ImeiClick(ByVal bar_ As String)
        Dim rows As DataRow() = dt_Src.Select(" Barcode = '" & bar_ & "'")
        If rows.Count > 0 Then
            Dim suName As String = rows(0).Item("sUName")
            'u2Qty
            'Dim SecondUnit As Double = GetString_to_Double("Select Top(1) u2Qty From TblSaleUnit Where rKey = '" & RegKey & "' and sUName = N'" & suName & "'")
            'Unit သည် တစ်ခုဝင် တစ်ခုထွက် ဖြစ်ရမည်
            Dim SecondUnit As Double = 0 ' GetDataFromApi("http://" & ApiUrl & "/api/Purchase/ImeiClick/" & DbName & "/" & RegKey & "/" & suName)
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("suName") = suName
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_DT("Purchase/ImeiClick_2", jsonToSend)
            If api.Success Then
                SecondUnit = ChangeNumber(api.val_1)
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            If SecondUnit > 0 Then
                MsgBox("IMEI အသုံးပြုရာတွင် အရောင်း Unit ကို  ၁ ခု ဝင် ၁ ထွက် Unit ကို အသုံးပြုရမည်")
            Else
                FrmPurchaseIMEI.isEditType = 1
                FrmPurchaseIMEI.lblQty.Text = "Qty: " & rows(0).Item("Qty").ToString
                FrmPurchaseIMEI.PurchasedIMEI = rows(0).Item("IMEI_List").ToString
                FrmPurchaseIMEI.ShowDialog()
                rows(0).Item("IMEI_List") = FrmPurchaseIMEI.PurchasedIMEI
                Dim i_count() As String = FrmPurchaseIMEI.PurchasedIMEI.Split("£")
                Dgv.CurrentRow.Cells(6).Value = CStr(i_count.Count - 1)
            End If
        End If
    End Sub
    Private Sub DataGridView1_CellContentClick(sender As System.Object, e As DataGridViewCellEventArgs) ' Handles DataGridView1.CellContentClick
        Dim senderGrid = DirectCast(sender, DataGridView)
        If TypeOf senderGrid.Columns(e.ColumnIndex) Is DataGridViewButtonColumn AndAlso
        e.RowIndex >= 0 Then
            Dim b_ As String = Dgv.CurrentRow.Cells(1).Value.ToString
            Try
                If e.ColumnIndex = 6 And b_ <> "" Then
                    ImeiClick(b_)
                End If
            Catch ex As Exception
                Me.Cursor = Cursors.Arrow
            End Try
            Me.Cursor = Cursors.Arrow
        End If

    End Sub
    'Else
    '    If e.ColumnIndex = 12 And b_ <> "" Then 'ဒီ‌ေနရာပြန်စစ်ရန်
    '        Dim rows As DataRow() = dt_Src.Select(" Barcode = '" & b_ & "'")
    '        If rows.Count > 0 Then
    '            '//////////////////////
    '            Find_SaleUnit(rows(0).Item("sUName"))
    '            Dim CrStd As Integer = ChangeNumber(rows(0).Item("CrStd").ToString)
    '            With FrmPurchaseInSalePriceShow.DgvRow
    '                If CrStd = 0 Then
    '                    .Columns(1).HeaderText = "လက်လီ Ks"
    '                    .Columns(2).HeaderText = "လက်ကား Ks"
    '                    .Columns(3).HeaderText = "လက်ကား Ks"
    '                Else
    '                    .Columns(1).HeaderText = "လက်လီ " & SelectedCurrency
    '                    .Columns(2).HeaderText = "လက်ကား " & SelectedCurrency
    '                    .Columns(3).HeaderText = "လက်ကား " & SelectedCurrency
    '                End If
    '                .Rows(0).Cells(1).Value = rows(0).Item("SPrice1")
    '                .Rows(0).Cells(2).Value = rows(0).Item("SPrice2")
    '                .Rows(0).Cells(3).Value = rows(0).Item("SPrice3")

    '                .Rows(1).Cells(1).Value = rows(0).Item("Su2Price1")
    '                .Rows(1).Cells(2).Value = rows(0).Item("Su2Price2")
    '                .Rows(1).Cells(3).Value = rows(0).Item("Su2Price3")

    '                .Rows(2).Cells(1).Value = rows(0).Item("Su3Price1")
    '                .Rows(2).Cells(2).Value = rows(0).Item("Su3Price2")
    '                .Rows(2).Cells(3).Value = rows(0).Item("Su3Price3")

    '                .Rows(3).Cells(1).Value = rows(0).Item("Su4Price1")
    '                .Rows(3).Cells(2).Value = rows(0).Item("Su4Price2")
    '                .Rows(3).Cells(3).Value = rows(0).Item("Su4Price3")
    '                'If FrmPurchaseInSalePriceShow.chkSaleCury.Checked Then ရောင်းဈေး သတ်မှတ်တဲ့ နေရာ - အဝယ်မဟုတ်
    '                '    .Rows(3).Cells(3).Value = rows(0).Item("Su4Price3")
    '                'End If

    '            End With
    '            FrmPurchaseInSalePriceShow.ShowDialog()
    '            With FrmPurchaseInSalePriceShow.DgvRow
    '                For Each row As DataRow In dt_Src.Rows
    '                    If row("Barcode") = b_ Then
    '                        row("SPrice1") = ChangeNumber(.Rows(0).Cells(1).Value.ToString)
    '                        row("SPrice2") = ChangeNumber(.Rows(0).Cells(2).Value.ToString)
    '                        row("SPrice3") = ChangeNumber(.Rows(0).Cells(3).Value.ToString)

    '                        row("Su2Price1") = ChangeNumber(.Rows(1).Cells(1).Value.ToString)
    '                        row("Su2Price2") = ChangeNumber(.Rows(1).Cells(2).Value.ToString)
    '                        row("Su2Price3") = ChangeNumber(.Rows(1).Cells(3).Value.ToString)

    '                        row("Su3Price1") = ChangeNumber(.Rows(2).Cells(1).Value.ToString)
    '                        row("Su3Price2") = ChangeNumber(.Rows(2).Cells(2).Value.ToString)
    '                        row("Su3Price3") = ChangeNumber(.Rows(2).Cells(3).Value.ToString)

    '                        row("Su4Price1") = ChangeNumber(.Rows(3).Cells(1).Value.ToString)
    '                        row("Su4Price2") = ChangeNumber(.Rows(3).Cells(2).Value.ToString)
    '                        row("Su4Price3") = ChangeNumber(.Rows(3).Cells(3).Value.ToString)
    '                        Exit For
    '                    End If
    '                Next
    '            End With
    '            dt_Src.AcceptChanges()
    '            '/////////////////////
    '        End If
    '    End If

    Private Sub ToolTpLoad()
        Dim Info1 As String = "F1 (ADD Stock),F2 (CASH),F7 (CASH By Supplier),F8 (SAVE DRAFT)."
        _toolTip.Active = True
        _toolTip.AutoPopDelay = 5000
        _toolTip.IsBalloon = True
        _toolTip.InitialDelay = 100
        _toolTip.ToolTipIcon = ToolTipIcon.Info
        _toolTip.SetToolTip(txtBCode, "F1 (Purchase Not Print),F2 (Purchase and Print),F3 (FIND STOCK),F6 (Purchase By C. Rate),F7 (CASH By Supplier),F8 (SAVE DRAFT),F10 (SET DISCOUNT).")
    End Sub
    Private Function SaveToDt(ByVal Qty As Double) As Boolean
        Dim St_Dt As String = ""
        If is_ExpiredUsed = True Then
            If txtExpDay.Text <> "ရက်" And txtExpMonth.Text <> "လ" And txtExpYear.Text <> "နှစ်" And txtExpDay.Text <> "" And txtExpMonth.Text <> "" And txtExpYear.Text <> "" Then
                Dim eDay As Integer = ChangeNumber(txtExpDay.Text)
                Dim eMonth As Integer = ChangeNumber(txtExpMonth.Text)
                Dim eYear As Integer = ChangeNumber(txtExpYear.Text)
                If DateCheck(eDay, eMonth, eYear) = False Then
                    MsgBox("Expire Date ထည့်သွင်းရာတွင်မပြည့်စုံခြင်း (သို့) Date Format မှားနေပါသည် Format(DD/MM/YYYY)")
                    txtExpDay.Focus()
                    Return False
                End If
                St_Dt = New Date(eYear, eMonth, eDay)
            End If
        End If
        Dim ChkSUnitExits As Integer = GetString_to_ID_off("Select AID From TblSaleUnit Where sUName = '" & _SUnit & "' LIMIT 1")
        If ChkSUnitExits = 0 Then
            MsgBox("Sale Unit မှားနေပါသည် ပြန်ရွေးပါ။")
            Return False
        End If

        txtBCode.Text = UnUsedRemove(txtBCode.Text)
        cboItemName.Text = UnUsedRemove(cboItemName.Text)
        Dim ChkPUnitExits As Integer = GetString_to_ID_off("Select AID From TblUnit Where UName = '" & _PUnit & "' LIMIT 1")
        Dim CrySaleItem As Integer = GetString_to_ID_off("Select CrStd From TblStock Where Barcode = '" & txtBCode.Text.Trim &
        "' and Store = '" & LoginStore & "' LIMIT 1")

        If ChkPUnitExits = 0 Then
            MsgBox("Purchase Unit မှားနေပါသည် ပြန်ရွေးပါ။")
            Return False
        End If

        Dim BPrice As Double = ChangeNumber(txtPPrice.Text)
        'Dim BDisPer As Double = 0 ' ChangeNumber(txtBDisPer.Text)
        Dim BDis As Double = ChangeNumber(txtDiscountDgv.Text)

        Dim SPrice1 As Double = 0
        Dim SPrice2 As Double = 0
        Dim SPrice3 As Double = 0

        Dim Spk1 As Double = 0
        Dim Spk2 As Double = 0
        Dim Spk3 As Double = 0

        Dim u3Spk1 As Double = 0
        Dim u3Spk2 As Double = 0
        Dim u3Spk3 As Double = 0

        Dim u4Spk1 As Double = 0
        Dim u4Spk2 As Double = 0
        Dim u4Spk3 As Double = 0

        With FrmPurchaseInSalePriceShow.DgvRow
            SPrice1 = ChangeNumber(.Rows(0).Cells(1).Value.ToString)
            SPrice2 = ChangeNumber(.Rows(0).Cells(2).Value.ToString)
            SPrice3 = ChangeNumber(.Rows(0).Cells(3).Value.ToString)

            Spk1 = ChangeNumber(.Rows(1).Cells(1).Value.ToString)
            Spk2 = ChangeNumber(.Rows(1).Cells(2).Value.ToString)
            Spk3 = ChangeNumber(.Rows(1).Cells(3).Value.ToString)

            u3Spk1 = ChangeNumber(.Rows(2).Cells(1).Value.ToString)
            u3Spk2 = ChangeNumber(.Rows(2).Cells(2).Value.ToString)
            u3Spk3 = ChangeNumber(.Rows(2).Cells(3).Value.ToString)

            u4Spk1 = ChangeNumber(.Rows(3).Cells(1).Value.ToString)
            u4Spk2 = ChangeNumber(.Rows(3).Cells(2).Value.ToString)
            u4Spk3 = ChangeNumber(.Rows(3).Cells(3).Value.ToString)
        End With
        Dim isFoc_ As Integer = 0
        If chkFoc.Checked Then isFoc_ = 1
        Dim qy As String = " Barcode = '" & txtBCode.Text.Trim & "' and Store = '" & LoginStore & "' and isFOC = '" & isFoc_ & "'"
        If is_ExpiredUsed = True Then qy = " Barcode = '" & txtBCode.Text.Trim & "' and Store = '" & LoginStore & "' and ExpDate = '" & St_Dt & "' and isFOC = '" & isFoc_ & "'"
        Dim rows As DataRow() = dt_Src.Select(qy)
        If rows.Count > 0 Then
            If rows(0).Item("CrStd") > 0 And SelectedCurrency = "" Then
                MsgBox("Barcode: " & txtBCode.Text & " သည် Currency ဖြင့် ရောင်းဈေးသတ်မှတ်ထားသည်။ Currency ရွေးချယ်ထားခြင်းမရှိသဖြင့် စာရင်းသွင်းမရပါ။")
                txtBCode.Text = ""
                txtBCode.Focus()
                Return False
            End If
            Dim updQty As Double = Qty + rows(0).Item("Qty")
            rows(0).Item("Qty") = updQty
            rows(0).Item("Reorder") = 0
            rows(0).Item("UName") = _PUnit
            rows(0).Item("BPrice") = BPrice
            rows(0).Item("BDisPer") = 0
            rows(0).Item("BDis") = BDis
            rows(0).Item("SPrice1") = SPrice1
            rows(0).Item("SPrice2") = SPrice2
            rows(0).Item("SPrice3") = SPrice3
            rows(0).Item("Su2Price1") = Spk1
            rows(0).Item("Su2Price2") = Spk2
            rows(0).Item("Su2Price3") = Spk3
            rows(0).Item("Su3Price1") = u3Spk1
            rows(0).Item("Su3Price2") = u3Spk2
            rows(0).Item("Su3Price3") = u3Spk3
            rows(0).Item("Su4Price1") = u4Spk1
            rows(0).Item("Su4Price2") = u4Spk2
            rows(0).Item("Su4Price3") = u4Spk3
            rows(0).Item("Remark") = ""
            rows(0).Item("Store") = LoginStore
            rows(0).Item("sUName") = _SUnit
            rows(0).Item("Total") = (BPrice - BDis) * updQty '(rows(0).Item("Qty"))
            rows(0).Item("ExpDate") = St_Dt
        Else
            Dim result As String = Chk_MMKCur()
            If result <> "" Then
                MsgBox(result)
                txtBCode.Focus()
                Return False
            End If
            Dim PrvImei As String = ""
            If is_ImeiUsed = True Then
                PrvImei = PurchasedIMEI
            End If
            dt_Src.Rows.Add(New Object() {dt_Src.Rows.Count + 1, txtBCode.Text.Trim, cboItemName.Text,
                _Catg, 0, _PUnit, BPrice, 0, BDis, SPrice1, SPrice2, SPrice3, Spk1, Spk2, Spk3,
                u3Spk1, u3Spk2, u3Spk3, u4Spk1, u4Spk2, u4Spk3, Qty, "", LoginStore,
                CrySaleItem, (BPrice - BDis) * Qty, _SUnit, St_Dt, _SubCatg, _BrdName, PrvImei, isImei_, isFoc_})
        End If
        AddingToDgv()
        Return True
    End Function
    Private Sub txtClrs()
        cboItemName.Text = ""
        txtPPrice.Text = ""
        txtQty.Text = "1"
        _PUnit = ""
        _SUnit = ""
        isImei_ = 0
        ItSelected = False
        txtBCode.Enabled = True
        sUAID.Text = ""
        txtExpDay.Text = "ရက်"
        txtExpMonth.Text = "လ"
        txtExpYear.Text = "နှစ်"
    End Sub
    Private Sub itmBcode_QtyEnter(ByVal cryItem As Integer)
        Dim Qty As Double = ChangeNumber(txtQty.Text)
        If cboItemName.Text.Trim = "" Or txtBCode.Text = "" Then
            MsgBox("Fill Data Complete!")
            Exit Sub
        Else
            Dim result As String = Chk_MMKCur()
            If result <> "" Then
                'Dim msg As String = "Stock Name " & cboItemName.Text & " သည် " & SelectedCurrency & " ဖြင့်စာရင်းသွင်းထားပြီး ဖြစ်သဖြင့် MMK  ဖြင့်စာရင်းသွင်းမရပါ၊ အမည်းပြောင်းပါ။"
                'msg = "Stock Name " & cboItemName.Text & " သည် MMK ဖြင့်စာရင်းသွင်းထားပြီး ဖြစ်သဖြင့် " & SelectedCurrency & " ဖြင့်စာရင်းသွင်းမရပါ၊ အမည်းပြောင်းပါ။"
                MsgBox(result)
                cboItemName.Focus()
                Exit Sub
            End If
            If SaveToDt(Qty) = True Then
                txtBCode.Text = ""
                txtQty.Text = "1"
                txtBCode.Focus()
            End If
        End If
    End Sub
    Public Sub toCash()
        If dt_Src.Rows.Count = 0 Then
            MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
            Exit Sub
        End If
        If UC_POut2.Chk_PurByCury.Checked Then
            MsgBox("Currency ဖြင့် အဝယ်ပစ္စည်းများကို အကြွေးဖြင့်စာရင်းသွင်းမရပါ။")
            Exit Sub
        End If

        If Intr_Condi = True Then
            If CustID <> 0 Then
                If ConsigID <> 0 Then
                    MsgBox("Consigment Supplier ဖြစ်နေသည် အကြွေးဖြင့်စာရင်းသွင်းမရပါ။")
                    Exit Sub
                End If
                If UC_POut2.Chk_Consig.Checked Then
                    MsgBox("Consigment ပစ္စည်းများ ဖြစ်နေသည် အကြွေးဖြင့်စာရင်းသွင်းမရပါ။")
                    Exit Sub
                End If

                'If ConsigID <> 0 And UC_POut2.Chk_Consig.Checked Then
                '    MsgBox("Consigment ဖြင့် သွင်းထားသော ပစ္စည်းများဖြစ်သည် အကြွေးဖြင့်စာ")
                '    'Consigment Item
                '    'Consigment Supplier
                'End If

                With FrmPurchaseSupplier
                    .txtRemKs.Text = "0"
                    .txtRemC.Text = "0"
                    .txtRemain.Text = "0"
                    .txtTotalRemain.Text = "0"
                    .txtSubTotal.Text = FrmPurchaseDiscount.lblSubTotal.Text
                    .txtDiscount.Text = FrmPurchaseDiscount.txtDiscount.Text
                    .txtTotal.Text = lbl_Total.Text
                    .txtCurStd.Text = SelectedCurrency
                    .ShowDialog()
                End With
            Else
                Btn_New.BackgroundImage = My.Resources.sale_customer ' img_Sale_C
                CustID = 0
                ConsigID = 0
                CustName = ""
                lbl_CustomerName.Text = ""
                FrmSupplierInList.ShowDialog()
                If CustID <> 0 Then
                    If ConsigID <> 0 Then
                        MsgBox("Consigment Supplier ဖြစ်နေသည် အကြွေးဖြင့်စာရင်းသွင်းမရပါ။")
                        Exit Sub
                    End If
                    If UC_POut2.Chk_Consig.Checked Then
                        MsgBox("Consigment ပစ္စည်းများ ဖြစ်နေသည် အကြွေးဖြင့်စာရင်းသွင်းမရပါ။")
                        Exit Sub
                    End If

                    lbl_CustomerName.Text = CustName
                    Btn_New.BackgroundImage = My.Resources.sale_customer_select '  img_Sale_CAdd
                    With FrmPurchaseSupplier
                        .txtRemKs.Text = "0"
                        .txtRemC.Text = "0"
                        .txtRemain.Text = "0"
                        .txtTotalRemain.Text = "0"
                        .txtSubTotal.Text = FrmPurchaseDiscount.lblSubTotal.Text
                        .txtDiscount.Text = FrmPurchaseDiscount.txtDiscount.Text
                        .txtTotal.Text = lbl_Total.Text
                        .txtCurStd.Text = SelectedCurrency
                        .ShowDialog()
                    End With
                Else
                    MsgBox("ဖေါက်သည်အမည် ရွေးချယ်ပါ။")
                    Exit Sub
                End If
            End If
        Else
            MsgBox("Offline အရောင်းတွင် အကြွေးဖြင့် စာရင်းသွင်းမရပါ")
        End If
    End Sub
    Private Function Chk_MMKCur() As String
        If Std_Currency = "" Then
            Return ""
        End If
        Dim ChkAID As Integer = 0
        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("txtBCode") = txtBCode.Text
        jsonObject("LoginStore") = LoginStore
        Dim jsonToSend As String = jsonObject.ToString()
        Dim api As ApiResult = PostJsonToApi_DT("Purchase/Chk_MMKCur_2", jsonToSend)
        If api.Success Then
            ChkAID = ChangeNumber(api.val_1)
        Else
            Return "Connection Error: " & api.Message & " (Code: " & api.ErrorCode & ")"
        End If
        ' "Select Top(1) CrStd  From TblStock Where  Barcode = N'" + txtBCode + "' and Store = N'" + LoginStore + "' and rKey = '" + RegKey + "'"
        'CrStd 1 သည် - ရောင်းဈေး $ ဖြင့် ရောင်းမည်ကို ဆိုလိုသည်
        ' အဒီကသည် ks ဖြင့် ရောင်းဈေးသတ်မှတ်ထားရင် $ ဖြင့် ရောင်းဈေး မသတ်မှတ်ရ
        '<> ------- $ ဖြင့် ရောင်းဈေးသတ်မှတ်ထားရင် KS ဖြင့် ရောင်းဈေး မသတ်မှတ်ရ

        If SelectedCurrency = "" Then
            FrmPurchaseInSalePriceShow.DgvRow.Columns(1).HeaderText = "လက်လီ Ks"
            FrmPurchaseInSalePriceShow.DgvRow.Columns(2).HeaderText = "လက်ကား Ks"
            FrmPurchaseInSalePriceShow.DgvRow.Columns(3).HeaderText = "လက်ကား ၂ Ks"
            Return ""
        Else
            If ChkAID = 1 Then
                FrmPurchaseInSalePriceShow.DgvRow.Columns(1).HeaderText = "လက်လီ " & SelectedCurrency
                FrmPurchaseInSalePriceShow.DgvRow.Columns(2).HeaderText = "လက်ကား " & SelectedCurrency
                FrmPurchaseInSalePriceShow.DgvRow.Columns(3).HeaderText = "လက်ကား ၂" & SelectedCurrency
                Return ""
            ElseIf ChkAID = 0 Then
                FrmPurchaseInSalePriceShow.DgvRow.Columns(1).HeaderText = "လက်လီ Ks"
                FrmPurchaseInSalePriceShow.DgvRow.Columns(2).HeaderText = "လက်ကား Ks"
                FrmPurchaseInSalePriceShow.DgvRow.Columns(3).HeaderText = "လက်ကား ၂ Ks"
                Return ""
            End If
        End If
        Return ""
        '    If SelectedCurrency <> "" And ChkAID = 1 Then
        '        Return ""
        '    ElseIf SelectedCurrency = "" And ChkAID = 0 Then
        '        Return ""
        '    ElseIf SelectedCurrency <> "" And ChkAID = 0 Then
        '        Return "Stock Name " & cboItemName.Text & " သည် MMK ဖြင့်စာရင်းသွင်းထားပြီး ဖြစ်သဖြင့် " & SelectedCurrency & " ဖြင့်စာရင်းသွင်းမရပါ၊ အမည်းပြောင်းပါ။"
        '    ElseIf SelectedCurrency = "" And ChkAID = 1 Then
        '        Return "Stock Name " & cboItemName.Text & " သည် " & SelectedCurrency & " ဖြင့်စာရင်းသွင်းထားပြီး ဖြစ်သဖြင့် MMK  ဖြင့်စာရင်းသွင်းမရပါ၊ အမည်းပြောင်းပါ။"
        '    End If
        'End If
    End Function
    Public Sub SaveDraft(ByVal pName As String)
        Panel3.Visible = False
        If dt_Src.Rows.Count = 0 Then
            MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
            Exit Sub
        End If
        Dim CaNo As String = ""
        If RegAcNo.Count > 1 Then
            CaNo = RegAcNo.Substring(0, 2)
        Else
            CaNo = RegAcNo
        End If
        Dim isConsign As Integer = 0
        If UC_POut2.Chk_Consig.Checked = True Then
            isConsign = 1
        End If
        Dim SID_ As Integer = ChangeNumber(CustID)
        Dim VrAID As Integer = GetDataFromApi("http://" & ApiUrl & "/api/Purchase/VrAID/" & DbName & "/" & RegKey)
        Dim VID As String = "p." & CaNo & "." & VrAID + 1 & Now.Year & Now.Day & Now.Minute & Now.Second

        Dim ss As String = SelectedCurrency
        Dim orderListnew As New List(Of Dictionary(Of String, String))()
        For Each row As DataRow In dt_Src.Rows
            Dim map As New Dictionary(Of String, String)()
            map("Barcode") = row("Barcode").ToString()
            map("StockName") = row("StockName").ToString()
            map("Catg") = row("Catg").ToString()
            map("Reorder") = row("Reorder").ToString()
            map("UName") = row("UName").ToString()
            map("BPrice") = row("BPrice").ToString()
            map("BDisPer") = row("BDisPer").ToString()
            map("BDis") = row("BDis").ToString()
            map("Qty") = row("Qty").ToString()
            map("Remark") = row("Remark").ToString()
            map("Store") = row("Store").ToString()
            map("CrStd") = row("CrStd").ToString()
            map("Total") = row("Total").ToString()
            map("sUName") = row("sUName").ToString()
            map("SPrice1") = row("SPrice1").ToString()
            map("SPrice2") = row("SPrice2").ToString()
            map("SPrice3") = row("SPrice3").ToString()
            map("Su2Price1") = row("Su2Price1").ToString()
            map("Su2Price2") = row("Su2Price2").ToString()
            map("Su2Price3") = row("Su2Price3").ToString()
            map("Su3Price1") = row("Su3Price1").ToString()
            map("Su3Price2") = row("Su3Price2").ToString()
            map("Su3Price3") = row("Su3Price3").ToString()
            map("Su4Price1") = row("Su4Price1").ToString()
            map("Su4Price2") = row("Su4Price2").ToString()
            map("Su4Price3") = row("Su4Price3").ToString()
            map("ExpDate") = row("ExpDate").ToString()
            map("IMEI_List") = row("IMEI_List").ToString()
            map("SubCatg") = row("SubCatg").ToString()
            map("BrdnName") = row("BrdnName").ToString()
            map("isIMEI") = row("isIMEI").ToString()
            orderListnew.Add(map)
        Next

        Dim jsonObjectnew As New JObject()
        jsonObjectnew("rkey") = RegKey
        jsonObjectnew("SID_") = SID_.ToString
        jsonObjectnew("VID") = VID
        jsonObjectnew("SelectedCurrency") = SelectedCurrency
        jsonObjectnew("LoginDate") = LoginDate.ToString("yyyy-MM-dd")
        jsonObjectnew("pName") = pName
        jsonObjectnew("isConsign") = isConsign.ToString
        jsonObjectnew("address") = JArray.FromObject(orderListnew)
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Try
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/SaveDraft", jsonToSendnew)
            Dim std As Boolean = responseDictnew("std")
            If std = True Then
                MsgBox("Save Complete!")
                UC_POut2.Chk_Consig.Checked = False
                dt_Src.Rows.Clear()
                Dgv.Rows.Clear()
                txtClrs()
                txtBCode.Text = ""
                txtBCode.Focus()
                lbl_Total.Text = "0"
                CustID = 0
                ConsigID = 0
                CustName = ""
                lbl_CustomerName.Text = ""
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Public Sub CallSaveDraft(ByVal val As String, ByVal Cury_Std As String)
        If SelectedCurrency <> "" Then
            If Cury_Std <> SelectedCurrency Then
                MsgBox("Save Draft သိမ်းစည်းမှုသည် Currency နှင့်ကိုက်ညီမှုမရှိပါ။ Change Currency Type!")
                Exit Sub
            End If
        End If
        Dim d_cid As Integer = 0
        Dim Purchase_Consign As Integer = 0
        dt_Src.Rows.Clear()

        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("VrNo") = val
        Dim jsonToSend As String = jsonObject.ToString()
        Dim dt As DataTable
        Dim api As ApiResult = PostJsonToApi_DT("Purchase/CallSaveDraft_2", jsonToSend)
        If api.Success Then
            dt = api.Table
        Else
            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
            Exit Sub
        End If

        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
            For j As Integer = 0 To dt.Rows().Count - 1
                With dt.Rows(j)
                    d_cid = ChangeNumber(dt.Rows(0).Item("SID").ToString)
                    Purchase_Consign = dt.Rows(0).Item("isConsign")
                    dt_Src.Rows.Add(New Object() {dt_Src.Rows.Count + 1, .Item("Barcode").ToString, .Item("StockName").ToString,
                              .Item("Catg").ToString, .Item("Reorder"), .Item("UName").ToString, .Item("BPrice"), .Item("BDisPer"),
                              .Item("BDis"), .Item("SPrice1"),
                             .Item("SPrice2"), .Item("SPrice3"), .Item("Su2Price1"), .Item("Su2Price2"), .Item("Su2Price3"),
                             .Item("Su3Price1"), .Item("Su3Price2"), .Item("Su3Price3"),
                            .Item("Su4Price1"), .Item("Su4Price2"), .Item("Su4Price3"), .Item("Qty"),
                            .Item("Remark").ToString, .Item("Station").ToString,
                             .Item("CrStd"), .Item("Total"), .Item("sUName"), .Item("ExpDate"), .Item("SubCatg").ToString,
                             .Item("BrdnName").ToString, .Item("IMEI_List").ToString, .Item("isIMEI"), .Item("isFOC")})
                End With
            Next
            Dim std As Boolean = False

            Dim jsonObj As New JObject()
            jsonObj("RegKey") = RegKey
            jsonObj("vrNo") = val
            Dim jsonSend As String = jsonObj.ToString()
            Dim api_2 As ApiResult = PostJsonToApi_DT("Purchase/DeleteCallSaveDraft_2", jsonSend)
            std = api_2.Success
            If api_2.Success = False Then
                MsgBox("Error: " & api_2.Message & " (Code: " & api_2.ErrorCode & ")")
                Exit Sub
            End If

            If std = False Then
                MsgBox("Delete Draft Error!")
                d_cid = 0
                Purchase_Consign = 0
                dt_Src.Rows.Clear()
                Exit Sub
            End If
            If d_cid > 0 Then
                CustID = d_cid
                'ConsigID = GetString_to_ID("SELECT isConsign FROM TblPSaveDraft As S Where S.rKey = '" & RegKey & "' and VrNo = '" & val & "' and SID = '" & d_cid & "'")
                'Dim Vrno As String = (val)
                'ConsigID = GetDataFromApi("http://" & ApiUrl & "/api/Purchase/ReturnCallSaveDraftInt/" & DbName & "/" & RegKey & "/" & Vrno & "/" & d_cid)
                Dim jsonO As New JObject()
                jsonO("RegKey") = RegKey
                jsonO("vrNo") = val
                jsonO("d_cid") = d_cid.ToString
                Dim jSend As String = jsonO.ToString()
                Dim ap As ApiResult = PostJsonToApi_DT("Purchase/ReturnCallSaveDraftInt_2", jSend)
                If ap.Success Then
                    ConsigID = CInt(ChangeNumber(ap.val_1))
                Else
                    MsgBox("Error: " & ap.Message & " (Code: " & ap.ErrorCode & ")")
                    Exit Sub
                End If

                lbl_CustomerName.Text = GetID_to_String_off("Select SName From TblSProfile Where AID = '" & CustID & "' LIMIT 1")
                Btn_New.BackgroundImage = My.Resources.sale_customer_select ' img_Sale_CAdd
            Else
                CustID = 0
                ConsigID = 0
                CustName = ""
                lbl_CustomerName.Text = ""
                Btn_New.BackgroundImage = My.Resources.sale_customer ' img_Sale_C
            End If
            If Purchase_Consign > 0 And is_Consigment = True Then
                UC_POut2.Chk_Consig.Checked = True
            Else
                UC_POut2.Chk_Consig.Checked = False
            End If
            AddingToDgv()
            txtClrs()
            If Cury_Std <> "Ks" And Std_Currency <> "" Then
                SelectedCurrency = Std_Currency
                lbl_CurySign.Text = SelectedCurrency
                UC_POut2.Chk_PurByCury.Checked = True
            Else
                SelectedCurrency = ""
                lbl_CurySign.Text = "Ks"
                UC_POut2.Chk_PurByCury.Checked = False
            End If
            txtBCode.Text = ""
            txtBCode.Focus()
            MsgBox("Draft Call Complete")
        End If
    End Sub
    Public Sub AddingToDgv()
        Dgv.Rows.Clear()
        For j = 0 To dt_Src.Rows.Count - 1
            With dt_Src.Rows(j)
                Dgv.Rows.Add()
                Dgv.Rows(j).Cells(0).Value = .Item("No.")
                Dgv.Rows(j).Cells(1).Value = .Item("Barcode")
                If .Item("isFOC") = 1 Then
                    Dgv.Rows(j).Cells(2).Value = .Item("StockName") & " #FOC"
                Else
                    Dgv.Rows(j).Cells(2).Value = .Item("StockName")
                End If
                Dgv.Rows(j).Cells(3).Value = .Item("Qty")
                Dgv.Rows(j).Cells(4).Value = .Item("BPrice")
                Dgv.Rows(j).Cells(5).Value = .Item("ExpDate")
                Dgv.Rows(j).Cells(7).Value = .Item("BDis")
                Dgv.Rows(j).Cells(8).Value = .Item("Total")
                Dim i_ As String = .Item("IMEI_List").ToString
                Dim i_count() As String = i_.Split("£")
                Dgv.Rows(j).Cells(6).Value = CStr(i_count.Count - 1)
                Dgv.Rows(j).Height = 38

                Dgv.Rows(j).Cells(3).Style.BackColor = Color.FromArgb(218, 218, 218)
                Dgv.Rows(j).Cells(0).ReadOnly = True
                Dgv.Rows(j).Cells(1).ReadOnly = True
                Dgv.Rows(j).Cells(2).ReadOnly = True
                Dgv.Rows(j).Cells(3).ReadOnly = False
                Dgv.Rows(j).Cells(4).ReadOnly = True
                Dgv.Rows(j).Cells(5).ReadOnly = True
                Dgv.Rows(j).Cells(6).ReadOnly = True

            End With
        Next
        Cal_Total()
    End Sub
    Private Sub txtBCode_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtBCode.TextChanged
        If txtBCode.Text <> "" Then
            Panel3.Visible = True
            Dim Cv As String = ""
            If UC_POut2.Chk_Consig.Checked Then
                Cv = " and isConsign = '1'"
            Else
                Cv = " and isConsign = '0'"

            End If
            If UC_POut2.Chk_PurByCury.Checked Then
                Cv = Cv & " and CrStd = '1'"
            Else
                Cv = Cv & " and CrStd = '0'"
            End If
            Find_List(" UPPER(Barcode) like UPPER('" & txtBCode.Text &
                   "%') and UPPER(Store) = UPPER('" & LoginStore & "')  and isConversion <> '1'" & Cv & " order by Barcode")
        Else
            Panel3.Visible = False
        End If
    End Sub
    Private Sub Find_List(ByVal v1 As String)
        Try
            DataGridView2.Rows.Clear()
            Dim q_ As String = ",CASE WHEN CrStd > 0 THEN '" & SelectedCurrency & "' ELSE 'Ks' END AS Cry"
            Dim ds As New DataSet
            ds = New DataSet()
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select Barcode,StockName,Catg,Store" & q_ & " From TblStock Where " & v1 & " LIMIT 100", con_off)
            da.Fill(ds, "A")
            If ds.Tables("A").Rows().Count > 0 Then
                For j As Integer = 0 To ds.Tables("A").Rows().Count - 1
                    DataGridView2.Rows.Add()
                    With ds.Tables("A").Rows(j)
                        DataGridView2.Rows(j).Cells(0).Value = .Item("Barcode").ToString
                        DataGridView2.Rows(j).Cells(1).Value = .Item("StockName").ToString
                        DataGridView2.Rows(j).Cells(2).Value = .Item("Catg").ToString
                        DataGridView2.Rows(j).Cells(3).Value = .Item("Store").ToString
                        DataGridView2.Rows(j).Cells(4).Value = .Item("Cry").ToString
                        DataGridView2.Rows(j).Height = 25
                    End With
                Next
            Else
                If CkDownToSqLite() <> "" Then
                    MsgBox("Cloud မှ Data များ Local Database အတွင်း Download လုပ်နေသောကြောင့် ခဏစောင့်ပေးပါ။")
                End If
                Panel3.Visible = False
            End If

        Catch ex As Exception
            MsgBox("Error : " & ex.Message)
        End Try
    End Sub
    Private Sub DataGridView2_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView2.CellDoubleClick
        Try
            txtBCode.Text = DataGridView2.CurrentRow.Cells(0).Value
            txtBCode.Focus()
        Catch ex As Exception
        End Try
        Panel3.Visible = False
    End Sub
    Private Sub DataGridView2_KeyDown(sender As Object, e As KeyEventArgs) Handles DataGridView2.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Try
                    txtBCode.Text = DataGridView2.CurrentRow.Cells(0).Value
                    txtBCode.Focus()
                Catch ex As Exception
                End Try
                Panel3.Visible = False
            Case Keys.Up
                If Panel3.Visible = True And DataGridView2.RowCount > 0 And DataGridView2.CurrentRow.Index = 0 Then
                    txtBCode.Focus()
                End If
        End Select
    End Sub
    Private Sub txtBCode_KeyDown(sender As Object, e As KeyEventArgs) Handles txtBCode.KeyDown
        Select Case e.KeyData
            Case Keys.F8
                If dt_Src.Rows.Count = 0 Then
                    MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
                    Exit Sub
                End If
                Dim CName As String = ""
                If lbl_CustomerName.Text = "" Then
                    Dim d2 As Integer = MessageBox.Show("ကုန်သွင်းသူအမည် ထည့်မည်။", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                    If d2 = 6 Then
                        With FrmPurchaseDraftPName
                            .ShowDialog()
                            CName = .txtSearch.Text
                        End With
                    End If
                Else
                    CName = lbl_CustomerName.Text
                End If

                SaveDraft(CName)
            Case Keys.Enter
                NoItmBCode_BEnter()
            Case Keys.F2
                If dt_Src.Rows.Count = 0 Then
                    MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
                    Exit Sub
                End If
                Dim d2 As Integer = MessageBox.Show("အဝယ်စာရင်းသွင်းမည် / အဝယ်ဘောင်ချာထုတ်မည် Press(Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                If d2 = 6 Then
                    Dim PayAmt As Double = ChangeNumber(lbl_Total.Text)
                    CashSave(True, "CASH", PayAmt, 0, False)
                End If
            Case Keys.F1
                If dt_Src.Rows.Count = 0 Then
                    MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
                    Exit Sub
                End If
                Dim d2 As Integer = MessageBox.Show("အဝယ်စာရင်းသွင်းမည် / အဝယ်ဘောင်ချာမထုတ်ပါ Press(Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                If d2 = 6 Then
                    Dim PayAmt As Double = ChangeNumber(lbl_Total.Text)
                    CashSave(False, "CASH", PayAmt, 0, False)
                End If
            Case Keys.F7
                If dt_Src.Rows.Count = 0 Then
                    MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
                    Exit Sub
                End If
                'If FrmPurchaseOption.chkOpening.Checked = True Then
                '    MsgBox("စာရင်းဖွင့်သွင်းရာတွင် Suppliter ထည့်မရပါ။")
                '    Exit Sub
                'End If
                'If isAppInRealWorkflow = False And FrmPurchaseOption.chkOpening.Checked = True Then
                '    MsgBox("စာရင်းဖွင့်သွင်းရာတွင် Suppliter ထည့်မရပါ။")
                '    Exit Sub
                'End If
                toCash()
            Case Keys.F3
                With frmFindStockNew
                    .StName = LoginStore
                    .ShowDialog()
                    txt_Barcode.Text = .SelectBCode
                End With
                Panel3.Hide()
            Case Keys.Down
                If Panel3.Visible = True And DataGridView2.RowCount > 0 Then
                    DataGridView2.Focus()
                    DataGridView2.Rows(0).Selected = True
                End If
            Case Keys.F6

            Case Keys.F11
                FrmPurchaseDiscount.ShowDialog()
            Case Keys.F10
                If dt_Src.Rows.Count = 0 Then
                    MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
                    Exit Sub
                End If
                CashByBank(True)
        End Select
    End Sub
    Private Sub NoItmBCode_BEnter()
        If txtBCode.Text <> "" Then
            BCodeEnter = True
            Panel3.Visible = False

            Dim dt As DataTable
            Dim SCurrency As String = ""
            If SelectedCurrency <> "" Then SCurrency = SelectedCurrency
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("txtBCode") = txtBCode.Text
            jsonObject("LoginStore") = LoginStore
            jsonObject("SelectedCurrency") = SCurrency
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_DT("Purchase/CurrencyPrice_2", jsonToSend)
            If api.Success Then
                'txtPPrice.Text = Math.Round(ChangeNumber(api.val_1), 2)
                dt = api.Table
            Else
                MsgBox(api.Message)
                Exit Sub
            End If
            If dt.Rows().Count > 0 Then
                With dt.Rows(0)
                    'If .Item("isNoStock") = 1 Then
                    '    MsgBox("လက်ကျန်မလိုအပ်သော ပစ္စည်းဖြစ်သဖြင့် အဝယ်")
                    'End If
                    If .Item("CrStd") > 0 And SelectedCurrency = "" Then
                        MsgBox("Barcode: " & txtBCode.Text & " သည် Currency ဖြင့် ရောင်းဈေးသတ်မှတ်ထားသည်။ Currency ရွေးချယ်ထားခြင်းမရှိသဖြင့် စာရင်းသွင်းမရပါ။")
                        txtBCode.Text = ""
                        txtBCode.Focus()
                        Exit Sub
                    End If
                    Find_SaleUnit(.Item("sUName"))
                    cboItemName.Text = .Item("StockName").ToString
                    If .Item("CrStd") = 0 Then
                        With FrmPurchaseInSalePriceShow.DgvRow
                            If .Rows.Count = 0 Then
                                FrmPurchaseInSalePriceShow.DgvRow.Rows.Add()
                            End If
                            .Columns(1).HeaderText = "လက်လီ Ks"
                            .Columns(2).HeaderText = "လက်ကား Ks"
                            .Columns(3).HeaderText = "လက်ကား Ks"
                            .Rows(0).Cells(1).Value = dt.Rows(0).Item("SPrice1")
                            .Rows(0).Cells(2).Value = dt.Rows(0).Item("SPrice2")
                            .Rows(0).Cells(3).Value = dt.Rows(0).Item("SPrice3")

                            If .Rows.Count = 1 Then
                                FrmPurchaseInSalePriceShow.DgvRow.Rows.Add()
                            End If

                            .Rows(1).Cells(1).Value = dt.Rows(0).Item("Su2Price1")
                            .Rows(1).Cells(2).Value = dt.Rows(0).Item("Su2Price2")
                            .Rows(1).Cells(3).Value = dt.Rows(0).Item("Su2Price3")

                            If .Rows.Count = 2 Then
                                FrmPurchaseInSalePriceShow.DgvRow.Rows.Add()
                            End If
                            .Rows(2).Cells(1).Value = dt.Rows(0).Item("Su3Price1")
                            .Rows(2).Cells(2).Value = dt.Rows(0).Item("Su3Price2")
                            .Rows(2).Cells(3).Value = dt.Rows(0).Item("Su3Price3")

                            If .Rows.Count = 3 Then
                                FrmPurchaseInSalePriceShow.DgvRow.Rows.Add()
                            End If
                            .Rows(3).Cells(1).Value = dt.Rows(0).Item("Su4Price1")
                            .Rows(3).Cells(2).Value = dt.Rows(0).Item("Su4Price2")
                            .Rows(3).Cells(3).Value = dt.Rows(0).Item("Su4Price3")
                        End With
                    Else
                        With FrmPurchaseInSalePriceShow.DgvRow
                            If .Rows.Count = 0 Then
                                FrmPurchaseInSalePriceShow.DgvRow.Rows.Add()
                            End If
                            .Columns(1).HeaderText = "လက်လီ " & SelectedCurrency
                            .Columns(2).HeaderText = "လက်ကား " & SelectedCurrency
                            .Columns(3).HeaderText = "လက်ကား " & SelectedCurrency
                            .Rows(0).Cells(1).Value = dt.Rows(0).Item("FSPrice1")
                            .Rows(0).Cells(2).Value = dt.Rows(0).Item("FSPrice2")
                            .Rows(0).Cells(3).Value = dt.Rows(0).Item("FSPrice3")

                            .Rows(1).Cells(1).Value = dt.Rows(0).Item("FSu2Price1")
                            .Rows(1).Cells(2).Value = dt.Rows(0).Item("FSu2Price2")
                            .Rows(1).Cells(3).Value = dt.Rows(0).Item("FSu2Price3")

                            .Rows(2).Cells(1).Value = dt.Rows(0).Item("FSu3Price1")
                            .Rows(2).Cells(2).Value = dt.Rows(0).Item("FSu3Price2")
                            .Rows(2).Cells(3).Value = dt.Rows(0).Item("FSu3Price3")

                            .Rows(3).Cells(1).Value = dt.Rows(0).Item("FSu4Price1")
                            .Rows(3).Cells(2).Value = dt.Rows(0).Item("FSu4Price2")
                            .Rows(3).Cells(3).Value = dt.Rows(0).Item("FSu4Price3")
                        End With
                    End If
                    txtPPrice.Text = Math.Round(ChangeNumber(dt.Rows(0).Item("Price")), 2)
                    ItSelected = True
                    _PUnit = .Item("UName")
                    _SUnit = .Item("sUName")
                    _Catg = .Item("Catg").ToString
                    isImei_ = .Item("isIMEI")
                    _SubCatg = .Item("SubCatg").ToString
                    _BrdName = .Item("BrdnName").ToString
                    'asdasd
                    If .Item("isNoStock") = 1 Then
                        txtQty.Text = "0"
                        If txtPPrice.Enabled = True Then
                            txtPPrice.SelectAll()
                            txtPPrice.Focus()
                        ElseIf txtExpDay.Visible = True Then
                            txtExpDay.Focus()
                        ElseIf txtDiscountDgv.Enabled = True Then
                            txtDiscountDgv.SelectAll()
                            txtDiscountDgv.Focus()
                        Else
                            AddingtoPList()
                        End If
                    Else
                        txtQty.Enabled = True
                        If txtBCode.Text <> "" Then
                            txtQty.Focus()
                        End If
                    End If
                End With
            Else
                txtClrs()
                MsgBox("ကုန်ပစ္စည်းစာရင်းသွင်းထားခြင်းမရှိပါ။")
                txtBCode.Text = ""
                'FrmStockRegister.ShowDialog()
                'txtBCode.Focus()
            End If
        Else
            txtClrs()
            MsgBox("ကုန်ပစ္စည်းစာရင်းသွင်းထားခြင်းမရှိပါ။")
            txtBCode.Text = ""
            txtBCode.Focus()
        End If
    End Sub
    Private Sub txtPPrice_TextChanged(sender As Object, e As EventArgs) Handles txtPPrice.TextChanged
        txtTotalDgv.Text = Tp((ChangeNumber(txtPPrice.Text) - ChangeNumber(txtDiscountDgv.Text)) * ChangeNumber(txtQty.Text))
    End Sub
    Private Sub AddingtoPList()
        If BCodeEnter = False Then
            MessageBox.Show("Barcode ထည့်ပြီး Enter နိပ်ရမည်", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            txtBCode.Focus()
            Exit Sub
        End If
        If txtBCode.Text = "" Then
            MsgBox("Barcode ထည့်ပါ။")
            Exit Sub
        End If
        Dim Qty As Double = ChangeNumber(txtQty.Text)
        If cboItemName.Text.Trim = "" Then
            MsgBox("Fill Data Complete!")
            Exit Sub
        Else
            Dim result As String = Chk_MMKCur()
            If result <> "" Then
                'Dim msg As String = "Stock Name " & cboItemName.Text & " သည် " & SelectedCurrency & " ဖြင့်စာရင်းသွင်းထားပြီး ဖြစ်သဖြင့် MMK  ဖြင့်စာရင်းသွင်းမရပါ၊ အမည်းပြောင်းပါ။"
                'msg = "Stock Name " & cboItemName.Text & " သည် MMK ဖြင့်စာရင်းသွင်းထားပြီး ဖြစ်သဖြင့် " & SelectedCurrency & " ဖြင့်စာရင်းသွင်းမရပါ၊ အမည်းပြောင်းပါ။"
                MsgBox(result)
                txtBCode.Focus()
                Exit Sub
            End If
            If SaveToDt(Qty) = True Then
                txtBCode.Enabled = True
                txtQty.Enabled = True
                txtClrs()
                BCodeEnter = False
                txtBCode.Text = ""
                txtTotalDgv.Text = ""
                txtDiscountDgv.Text = ""
                chkFoc.Checked = False
                txtBCode.Focus()
            End If
        End If
    End Sub
    Private Sub txtQty_KeyDown(sender As Object, e As KeyEventArgs) Handles txtQty.KeyDown ', txtRemark.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                If BCodeEnter = False Then
                    MessageBox.Show("Barcode ထည့်ပြီး Enter နိပ်ရမည်", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    txtBCode.Focus()
                ElseIf txtPPrice.Enabled = True Then
                    txtPPrice.SelectAll()
                    txtPPrice.Focus()
                ElseIf txtExpDay.Visible = True Then
                    txtExpDay.Focus()
                ElseIf txtDiscountDgv.Enabled = True Then
                    txtDiscountDgv.SelectAll()
                    txtDiscountDgv.Focus()
                Else
                    AddingtoPList()
                End If
            Case Keys.F4
                With FrmPQtyBySQty
                    .txtSaleUnit.Text = _SUnit
                    .ShowDialog()
                    txtQty.Text = .txtPQty.Text
                End With
        End Select
    End Sub
    Private Sub txtSPrice1_KeyDown(sender As Object, e As KeyEventArgs) Handles txtPPrice.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                If BCodeEnter = False Then
                    MessageBox.Show("Barcode ထည့်ပြီး Enter နိပ်ရမည်", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    txtBCode.Focus()
                ElseIf txtExpDay.Visible = True Then
                    txtExpDay.Focus()
                ElseIf txtDiscountDgv.Enabled = True Then
                    txtDiscountDgv.SelectAll()
                    txtDiscountDgv.Focus()
                Else
                    AddingtoPList()
                End If

        End Select
    End Sub
    Private Sub txtDiscountDgv_KeyDown(sender As Object, e As KeyEventArgs) Handles txtDiscountDgv.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                If BCodeEnter = False Then
                    MessageBox.Show("Barcode ထည့်ပြီး Enter နိပ်ရမည်", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    txtBCode.Focus()
                Else
                    AddingtoPList()
                End If
        End Select
    End Sub
    Private Function VrInSupData() As Array
        Dim ds As New DataSet
        'Dim dt As DataTable
        Dim rtn() As String
        ReDim rtn(2)
        Dim qry As String = "Select SName,PhNo,Address" &
                " from TblSProfile Where AID = '" & CustID & "' LIMIT 1"
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter(qry, con_off)
        da.Fill(ds, "E")
        If ds.Tables("E").Rows.Count > 0 Then
            rtn(0) = ds.Tables("E").Rows(0).Item("PhNo").ToString
            rtn(1) = ds.Tables("E").Rows(0).Item("Address").ToString
        Else
            rtn(0) = ""
            rtn(1) = ""
        End If
        Return rtn
    End Function
    Public Sub CashByBank(ByVal Pt_ As Boolean)
        Dim CAmt_ As Double = 0
        Dim BAmt_ As Double = 0
        Dim CashTp_ As String = "CASH"
        Dim PayAmt As Double = ChangeNumber(lbl_Total.Text)
        'If UC_POut2.SetBank = True And St_BankCash = 1 Then
        With FrmSelectBank
            .txtTotal.Text = PayAmt
            .txtBankAmt.Text = PayAmt
            .ShowDialog()
            If .BankName = "" Then
                Exit Sub
            End If
            CashTp_ = .BankName
            CAmt_ = ChangeNumber(.txtCash.Text)
            BAmt_ = ChangeNumber(.txtBankAmt.Text)
            Pt_ = .chkPrint.CheckState
        End With
        'End If
        CashSave(Pt_, CashTp_, CAmt_, BAmt_, False)
    End Sub
    Public Sub CashSave(ByVal Prt_ As Boolean, ByVal CashTp As String, ByVal CAmt As Double, ByVal BAmt As Double, ByVal isOpeningStock As Boolean)
        If dt_Src.Rows.Count = 0 Then
            MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
            Exit Sub
        End If
        If isOpeningStock Then
            lbl_CustomerName.Text = ""
            CustName = ""
            CustID = 0
            ConsigID = 0
        End If
        'ဒီနေရာမှာ စစ်ရန်

        If UC_POut2.Chk_Consig.Checked Then
            If ConsigID = 0 Or CustID = 0 Then
                MsgBox("Consigment ပစ္စည်းများ စာရင်းသွင်းရန်အတွက် Consigment supplier ရွေးချယ်ပါ။")
                Exit Sub
            End If
        Else
            If ConsigID <> 0 Then
                MsgBox("Consigment supplier ရွေးချယ်ထားသဖြင့် စာရင်းသွင်းမရပါ။")
                Exit Sub
            End If
        End If

        Dim PayAmt As Double = ChangeNumber(lbl_Total.Text)
        Dim pName As String = lbl_CustomerName.Text
        Dim supDta() As String = VrInSupData()
        Dim pAdd As String = supDta(1)
        Dim pPh As String = supDta(0)

        'New Adding 
        Dim S_Total As Double = ChangeNumber(FrmPurchaseDiscount.lblSubTotal.Text)
        Dim D_Amt As Double = ChangeNumber(FrmPurchaseDiscount.txtDiscount.Text)
        Dim foc_ As Double = ChangeNumber(FrmPurchaseSupplier.txtFOC.Text)
        Dim Lbl_P() As String
        ReDim Lbl_P(9)
        Lbl_P(0) = Vr_Footer_SubTotal
        Lbl_P(1) = Vr_Footer_Dis
        Lbl_P(2) = Vr_Footer_FOC
        Lbl_P(3) = ""
        Lbl_P(4) = Vr_Footer_Total
        Lbl_P(5) = Vr_Footer_Ca_Cash
        Lbl_P(6) = ""
        Lbl_P(7) = ""
        Lbl_P(8) = ""
        Lbl_P(9) = ""

        VouFooterList = New List(Of Tuple(Of String, String, Boolean))()
        VouFooterList.Add(Tuple.Create(Vr_Footer_SubTotal, Tp(S_Total + foc_), False))
        If Tp(D_Amt) <> "0" Then VouFooterList.Add(Tuple.Create(Vr_Footer_Dis, Tp(D_Amt), False))
        If foc_ <> "0" Then VouFooterList.Add(Tuple.Create(Vr_Footer_FOC, Tp(foc_), False))
        VouFooterList.Add(Tuple.Create(Vr_Footer_Total, Tp(PayAmt), True))
        VouFooterList.Add(Tuple.Create(Vr_Footer_Ca_Cash, Tp(PayAmt), False))

        Dim Lbl_Dta() As String
        ReDim Lbl_Dta(9)
        Lbl_Dta(0) = Tpc(S_Total)
        Lbl_Dta(1) = Tpc(D_Amt)
        Lbl_Dta(2) = Tpc(foc_)
        Lbl_Dta(3) = Tpc(0)
        Lbl_Dta(4) = Tpc(PayAmt)
        Lbl_Dta(5) = Tpc(PayAmt) '"Cash_Show
        Lbl_Dta(6) = "0"
        Lbl_Dta(7) = "0"
        Lbl_Dta(8) = "0"
        Lbl_Dta(9) = "0"

        Dim V_lbl() As String
        ReDim V_lbl(11)
        V_lbl(0) = pName 'CName
        V_lbl(1) = pAdd
        V_lbl(2) = pPh
        V_lbl(3) = ""
        V_lbl(4) = LoginDate & ": " & TimeOfDay()
        V_lbl(5) = Selected_SalePerson ' LoginUser
        V_lbl(6) = "Purchase"
        V_lbl(7) = ""
        V_lbl(8) = ""
        V_lbl(9) = ""
        V_lbl(10) = ""
        'End
        Dim isPurchacing As Boolean = True
        If isOpeningStock Then
            isPurchacing = False
        End If
        'If isAppInRealWorkflow = False And FrmPurchaseOption.chkOpening.Checked = True Then
        '    isPurchacing = False
        'End If
        SaveToPurchase(0, CashTp, Prt_, Lbl_P, Lbl_Dta, V_lbl, CAmt, BAmt, isPurchacing, 0)
    End Sub

    Public Function GetVrNo(ByVal p As Boolean)
        Dim rtn() As String
        ReDim rtn(1)
        Dim CaNo As String = ""
        If LoginStore.Count > 1 Then
            CaNo = LoginStore.Substring(0, 1)
        Else
            CaNo = LoginStore
        End If
        Dim AcNo As String = ""
        If RegAcNo.Count > 1 Then
            AcNo = RegAcNo.Substring(0, 1)
        Else
            AcNo = RegAcNo
        End If
        Dim StVr As Integer = 1
        Try
            Dim get2() As String = GetData2valFromApi("http://" & ApiUrl & "/api/Purchase/GetVrNo/" & DbName & "/" & RegKey)
            StVr = ChangeNumber(get2(0)) + 1
            LoginDate = get2(1)
        Catch ex As Exception

        End Try
        Dim pre As String = "p." & LoginDate.ToString("yyyy-MM-dd")
        If p = False Then
            pre = "Opening - "
        End If
        rtn(0) = pre & "." & AcNo & "." & Now.TimeOfDay.Hours & Now.TimeOfDay.Minutes & Now.TimeOfDay.Seconds & "." & CaNo & "." & StVr
        rtn(1) = StVr
        Return rtn
    End Function
    Public Sub SaveToPurchase(ByVal isCreditPurchase As Integer, ByVal CashType As String,
                              ByVal Prt As Boolean, ByVal P_lbl() As String, ByVal P_Dta() As String,
                              ByVal P_Vr() As String, ByVal CashAmt As Double, ByVal BankAmt As Double,
                              ByVal isAppInRW As Boolean, ByVal _NetCrdPurchaseAmt As Double)
        Try
            Dim isConsign As Integer = 0
            If UC_POut2.Chk_Consig.Checked = True And is_Consigment = True Then
                If isCreditPurchase = 0 And ConsigID = 1 Then
                    isConsign = 1
                Else
                    MsgBox("Consigment Supplier ရွေးချယ်ပါ။")
                    OpenSupplier()
                    Exit Sub
                End If
            End If

            If is_ImeiUsed = True Then
                For i As Integer = 0 To dt_Src.Rows.Count - 1
                    With dt_Src.Rows(i)
                        If .Item("IMEI_List").ToString <> "" Then
                            Dim imei() As String = .Item("IMEI_List").ToString.Split("£")
                            Dim Qty As Double = .Item("Qty")
                            If (imei.Count - 1) <> Qty Then
                                MsgBox("ဖုန်းအရေအတွက်နှင့် IMEI အရေအတွက် မတူပါ။ အမည်၊ " & .Item("StockName").ToString)
                                Exit Sub
                            End If
                        Else
                            If .Item("isIMEI") = 1 Then
                                MsgBox("IMEI သတ်မှတ်ထားသော Stock ဖြစ်သည်။ အမည်၊ " & .Item("StockName").ToString & " ကို IMEI ထည့်သွင်းရမည်။")
                                Exit Sub
                            End If
                        End If
                    End With
                Next
            End If

            Dim g() As String = GetVrNo(isAppInRW)
            P_Vr(3) = g(0)
            Dim VrAID As Integer = ChangeNumber(g(1))
            Dim orderListnew As New List(Of Dictionary(Of String, String))()
            Dim jsonObjectnew As New JObject()
            For Each row As DataRow In dt_Src.Rows
                Dim map As New Dictionary(Of String, String)()
                map("UName") = row("UName").ToString()
                map("sUName") = row("sUName").ToString()
                map("Barcode") = row("Barcode").ToString()
                map("BPrice") = row("BPrice").ToString()
                map("BDis") = row("BDis").ToString()
                map("IMEI_List") = row("IMEI_List").ToString()
                map("CrStd") = row("CrStd").ToString()
                map("Qty") = row("Qty").ToString()
                map("SPrice1") = row("SPrice1").ToString()
                map("SPrice2") = row("SPrice2").ToString()
                map("SPrice3") = row("SPrice3").ToString()
                map("Su2Price1") = row("Su2Price1").ToString()
                map("Su2Price2") = row("Su2Price2").ToString()
                map("Su2Price3") = row("Su2Price3").ToString()
                map("Su3Price1") = row("Su3Price1").ToString()
                map("Su3Price2") = row("Su3Price2").ToString()
                map("Su3Price3") = row("Su3Price3").ToString()
                map("Su4Price1") = row("Su4Price1").ToString()
                map("Su4Price2") = row("Su4Price2").ToString()
                map("Su4Price3") = row("Su4Price3").ToString()
                map("Store") = row("Store").ToString()
                map("ExpDate") = row("ExpDate").ToString()
                map("StockName") = row("StockName").ToString()
                map("Catg") = row("Catg").ToString()
                map("Remark") = row("Remark").ToString()
                map("SubCatg") = row("SubCatg").ToString()
                map("BrdnName") = row("BrdnName").ToString()
                map("FifoQty") = row("Qty").ToString()
                map("isFOC") = row("isFOC").ToString()
                map("BDis") = row("BDis").ToString()
                orderListnew.Add(map)
            Next
            jsonObjectnew("SelectedCurrency") = SelectedCurrency
            jsonObjectnew("is_ImeiUsed") = is_ImeiUsed
            jsonObjectnew("RegKey") = RegKey
            jsonObjectnew("is_ExpiredUsed") = is_ExpiredUsed
            jsonObjectnew("isCreditPurchase") = isCreditPurchase
            jsonObjectnew("LoginDate") = LoginDate.ToString("yyyy-MM-dd")
            jsonObjectnew("VrAID") = VrAID
            jsonObjectnew("CustID") = CustID
            jsonObjectnew("CashType") = CashType
            jsonObjectnew("Selected_SalePerson") = Selected_SalePerson
            jsonObjectnew("LoginCashAccount") = LoginCashAccount
            jsonObjectnew("LoginUser") = RegAcNo
            jsonObjectnew("LoginStore") = LoginStore
            jsonObjectnew("isConsign") = isConsign
            jsonObjectnew("CashAmt") = CashAmt
            jsonObjectnew("BankAmt") = BankAmt
            jsonObjectnew("_NetCrdPurchaseAmt") = _NetCrdPurchaseAmt
            jsonObjectnew("Currency_Rate") = Currency_Rate
            jsonObjectnew("Machinetype") = "Pc"
            jsonObjectnew("isAppInRealWorkflow") = isAppInRW ' isAppInRealWorkflow
            jsonObjectnew("RegAcNo") = RegAcNo

            Dim P_lbllist As New List(Of Dictionary(Of String, String))()
            Dim P_Dtalist As New List(Of Dictionary(Of String, String))()
            Dim P_Vrlist As New List(Of Dictionary(Of String, String))()
            For Each lbl As String In P_lbl
                Dim dict As New Dictionary(Of String, String)()
                dict("Label") = lbl
                P_lbllist.Add(dict)
            Next
            For Each lbl As String In P_Dta
                Dim dict As New Dictionary(Of String, String)()
                dict("Label") = lbl
                P_Dtalist.Add(dict)
            Next
            For Each lbl As String In P_Vr
                Dim dict As New Dictionary(Of String, String)()
                dict("Label") = lbl
                P_Vrlist.Add(dict)
            Next
            jsonObjectnew("P_lbllist") = JArray.FromObject(P_lbllist)
            jsonObjectnew("P_Dtalist") = JArray.FromObject(P_Dtalist)
            jsonObjectnew("P_Vrlist") = JArray.FromObject(P_Vrlist)
            jsonObjectnew("address") = JArray.FromObject(orderListnew)
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Me.Cursor = Cursors.WaitCursor
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/SaveToPurchase_2", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    If Prt Then
                        AddToVrDGV()
                        Global_Print(P_lbl, P_Dta, P_Vr, x_CrPrintPreview, x_PrinterName, x_CrPrintVrSize, P_Vr(0), True) ', "")
                    End If
                    Me.Cursor = Cursors.Arrow
                    Dgv.Rows.Clear()
                    dt_Src.Rows.Clear()
                    lblCurSign.Text = "Ks"
                    txtClrs_1()
                    CustID = 0
                    ConsigID = 0
                    CustName = ""
                    lbl_CustomerName.Text = ""
                    If is_Consigment Then UC_POut2.Chk_Consig.Checked = False
                    If Std_Currency <> "" Then UC_POut2.Chk_PurByCury.Checked = False
                End If
                Btn_New.BackgroundImage = My.Resources.sale_customer
                FrmSaleComplete.ShowToast(responseDictnew("message").ToString(), "Message")
                'MsgBox(responseDictnew("message").ToString())
            End If
        Catch ex As Exception
            'Me.Cursor = Cursors.Arrow
        End Try
        Me.Cursor = Cursors.Arrow
    End Sub

    Private Sub AddToVrDGV()
        Prt_Vr_DGV_2.Rows.Clear()
        'For j = 0 To Dgv.RowCount - 1
        Dim j As Integer = 0
        For Each row As DataRow In dt_Src.Rows
            With Dgv.Rows(j)
                Prt_Vr_DGV_2.Rows.Add()
                Prt_Vr_DGV_2.Rows(j).Cells(0).Value = j + 1 ' .Cells(0).Value
                Prt_Vr_DGV_2.Rows(j).Cells(1).Value = row("StockName").ToString() ' .Cells(2).Value
                Prt_Vr_DGV_2.Rows(j).Cells(2).Value = row("Qty").ToString() & " " & row("UName").ToString() ' .Cells(3).Value & " " & .Cells(11).Value.ToString 'Qty pUnit
                Prt_Vr_DGV_2.Rows(j).Cells(3).Value = Tp(row("BPrice")) ' Tpc(.Cells(4).Value) ' price
                Prt_Vr_DGV_2.Rows(j).Cells(5).Value = Tp(row("BDis")) 'Tpc(.Cells(9).Value) 'Dis Adding
                Prt_Vr_DGV_2.Rows(j).Cells(4).Value = Tp(row("Total")) 'Tpc(.Cells(10).Value) 'total
                Prt_Vr_DGV_2.Rows(j).Cells(6).Value = row("UName").ToString() ' .Cells(11).Value.ToString 'P Unit
                j += 1
            End With
        Next
    End Sub
    Private Sub txtClrs_1()
        lbl_Qty.Text = "0"
        lbl_Total.Text = "0"
        UC_POut2.lbl_SubTotal.Text = "0"
    End Sub
    Public Sub Cal_Total()
        Dim Total_ As Double = 0
        Dim Dis_ As Double = 0
        Dim Qty_ As Double = 0
        Dim Foc_ As Double = 0

        For j As Integer = 0 To dt_Src.Rows.Count - 1
            With dt_Src.Rows(j)
                If .Item("isFOC") = 1 Then
                    Foc_ += .Item("Qty") * .Item("BPrice")
                Else
                    Total_ += .Item("Qty") * .Item("BPrice")
                    Dis_ += .Item("Qty") * .Item("BDis")
                End If
                Qty_ += .Item("Qty")
            End With
        Next
        lbl_Total.Text = Tp(Total_ - Dis_)
        UC_POut2.lbl_SubTotal.Text = Tp(Total_ - Dis_)
        lbl_Qty.Text = Tp(Qty_)

        FrmPurchaseDiscount.lblSubTotal.Text = Tp(Total_)
        FrmPurchaseDiscount.txtDiscount.Text = Tp(Dis_)

        FrmPurchaseSupplier.txtSubTotal.Text = Tp(Total_)
        FrmPurchaseSupplier.txtDiscount.Text = Tp(Dis_)
        FrmPurchaseSupplier.txtFOC.Text = Tp(Foc_)
    End Sub
#Region "Text Over lay"
    'Expire Date
    Private Sub txtExpDay_TextChanged(sender As Object, e As EventArgs) Handles txtExpDay.TextChanged
        If (txtExpDay.Text = "ရက်") Then
            txtExpDay.ForeColor = Color.Silver
            txtExpDay.Font = Ft14I
        Else
            txtExpDay.ForeColor = Color.Black
            txtExpDay.Font = Ft14b
        End If
    End Sub
    Private Sub txtExpMonth_TextChanged(sender As Object, e As EventArgs) Handles txtExpMonth.TextChanged
        If (txtExpMonth.Text = "လ") Then
            txtExpMonth.ForeColor = Color.Silver
            txtExpMonth.Font = Ft14I
        Else
            txtExpMonth.ForeColor = Color.Black
            txtExpMonth.Font = Ft14b
        End If
    End Sub
    Private Sub txtExpYear_TextChanged(sender As Object, e As EventArgs) Handles txtExpYear.TextChanged
        If (txtExpYear.Text = "နှစ်") Then
            txtExpYear.ForeColor = Color.Silver
            txtExpYear.Font = Ft14I
        Else
            txtExpYear.ForeColor = Color.Black
            txtExpYear.Font = Ft14b
        End If
    End Sub

    Private Sub txtExpDay_MouseDown(sender As Object, e As MouseEventArgs) Handles txtExpDay.MouseDown
        If txtExpDay.Text = "ရက်" Then
            txtExpDay.Text = ""
        End If
    End Sub
    Private Sub txtExpMonth_MouseDown(sender As Object, e As MouseEventArgs) Handles txtExpMonth.MouseDown
        If txtExpMonth.Text = "လ" Then
            txtExpMonth.Text = ""
        End If
    End Sub
    Private Sub txtExpYear_MouseDown(sender As Object, e As MouseEventArgs) Handles txtExpYear.MouseDown
        If txtExpYear.Text = "နှစ်" Then
            txtExpYear.Text = ""
        End If
    End Sub

    Private Sub txtExpDay_GotFocus(sender As Object, e As EventArgs) Handles txtExpDay.GotFocus
        If txtExpDay.Text = "ရက်" Then
            txtExpDay.Text = ""
        End If
    End Sub
    Private Sub txtExpMonth_GotFocus(sender As Object, e As EventArgs) Handles txtExpMonth.GotFocus
        If txtExpMonth.Text = "လ" Then
            txtExpMonth.Text = ""
        End If
    End Sub
    Private Sub txtExpYear_GotFocus(sender As Object, e As EventArgs) Handles txtExpYear.GotFocus
        If txtExpYear.Text = "နှစ်" Then
            txtExpYear.Text = ""
        End If
    End Sub


#End Region

    Private Sub Find_SaleUnit(ByVal v1 As String)
        Try
            FrmPurchaseInSalePriceShow.DgvRow.Rows.Clear()
            Dim ds As New DataSet
            ds = New DataSet()
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select pUName,sUName,u1Name,u2Name,u3Name,u4Name,u1Qty,u2Qty,u3Qty,u4Qty From TblSaleUnit Where sUName = '" & v1 & "' LIMIT 1", con_off)
            da.Fill(ds, "A")
            If ds.Tables("A").Rows().Count > 0 Then
                With ds.Tables("A").Rows(0)
                    Dim s_ As String = .Item("u1Qty") & " - " & .Item("u1Name")
                    If .Item("u2Name") <> "" Then s_ = s_ & ", " & .Item("u2Qty") & " - " & .Item("u2Name")
                    If .Item("u3Name") <> "" Then s_ = s_ & ", " & .Item("u3Qty") & " - " & .Item("u3Name")
                    If .Item("u4Name") <> "" Then s_ = s_ & ", " & .Item("u4Qty") & " - " & .Item("u4Name")
                    sUAID.Text = .Item("sUName").ToString
                    With FrmPurchaseInSalePriceShow.DgvRow
                        .Rows.Add()
                        .Rows(0).Cells(0).Value = ds.Tables("A").Rows(0).Item("u1Name")
                        .Rows(0).Height = 38
                        .Rows(0).Cells(0).ReadOnly = True
                        .Rows(0).Cells(1).ReadOnly = False
                        .Rows(0).Cells(2).ReadOnly = False
                        .Rows(0).Cells(3).ReadOnly = False

                        .Rows.Add()
                        .Rows(1).Cells(0).Value = ds.Tables("A").Rows(0).Item("u2Name")
                        .Rows(1).Height = 38
                        .Rows(1).Cells(0).ReadOnly = True
                        .Rows(1).Cells(1).ReadOnly = False
                        .Rows(1).Cells(2).ReadOnly = False
                        .Rows(1).Cells(3).ReadOnly = False
                        If ds.Tables("A").Rows(0).Item("u2Name").ToString = "" Then .Rows(1).Visible = False

                        .Rows.Add()
                        .Rows(2).Cells(0).Value = ds.Tables("A").Rows(0).Item("u3Name")
                        .Rows(2).Height = 38
                        .Rows(2).Cells(0).ReadOnly = True
                        .Rows(2).Cells(1).ReadOnly = False
                        .Rows(2).Cells(2).ReadOnly = False
                        .Rows(2).Cells(3).ReadOnly = False
                        If ds.Tables("A").Rows(0).Item("u3Name").ToString = "" Then .Rows(2).Visible = False

                        .Rows.Add()
                        .Rows(3).Cells(0).Value = ds.Tables("A").Rows(0).Item("u4Name")
                        .Rows(3).Height = 38
                        .Rows(3).Cells(0).ReadOnly = True
                        .Rows(3).Cells(1).ReadOnly = False
                        .Rows(3).Cells(2).ReadOnly = False
                        .Rows(3).Cells(3).ReadOnly = False
                        If ds.Tables("A").Rows(0).Item("u4Name").ToString = "" Then .Rows(3).Visible = False
                    End With

                    FrmPurchaseInSalePriceShow.lblSaleUnit.Text = "အရောင်း Unit (" & s_ & ")"
                    'lblU1Sale.Text = .Item("u1Name")
                    'lblU2Sale.Text = .Item("u2Name")
                    'lblU3Sale.Text = .Item("u3Name")
                    'lblU4Sale.Text = .Item("u4Name")
                    'Visi_SUnit()
                End With

            Else
                FrmPurchaseInSalePriceShow.DgvRow.Rows.Clear()
                sUAID.Text = ""
                'lblSaleUnit.Text = ""
                'LbluPrc()
            End If

        Catch ex As Exception
            MsgBox("Error : " & ex.Message)
        End Try
    End Sub

    Private Function CkDownToSqLite() As String
        Dim pName As String = "Cloud_Sqlite_DefineStore"
        Dim psList() As Process
        Try
            psList = Process.GetProcesses()
            For Each p As Process In psList
                If (pName = p.ProcessName) Then
                    Return "Cloud မှ Data များ Local Database အတွင်း Download လုပ်နေသောကြောင့် ခဏစောင့်ပေးပါ။"
                    '  Exit Sub
                End If
            Next p
        Catch ex As Exception
            Return ""
        End Try
        Return ""
        ' MsgBox("Barcode အား Register ထည့်သွင်းထားခြင်းမရှိပါ သို့မဟုတ် Refesh ကိုနိပ်ပါ!")
    End Function
    Private Sub BtnNew_Click(sender As Object, e As EventArgs) Handles btnIn.Click
        OpenSupplier()
        'If FrmPurchaseOption.chkOpening.Checked = True Then
        '    MsgBox("စာရင်းဖွင့်သွင်းရာတွင် Suppliter ထည့်မရပါ။")
        '    Exit Sub
        'End If

        'If isAppInRealWorkflow = False And FrmPurchaseOption.chkOpening.Checked = True Then
        '    MsgBox("စာရင်းဖွင့်သွင်းရာတွင် Suppliter ထည့်မရပါ။")
        '    Exit Sub
        'End If
    End Sub
    Private Sub OpenSupplier()
        Btn_New.BackgroundImage = My.Resources.sale_customer ' img_Sale_C
        CustID = 0
        ConsigID = 0
        lbl_CustomerName.Text = ""
        CustName = ""
        FrmSupplierInList.ShowDialog()
        If CustID <> 0 Then
            lbl_CustomerName.Text = CustName
            Btn_New.BackgroundImage = My.Resources.sale_customer_select ' img_Sale_CAdd
        End If
    End Sub
    'Private Sub PSidxSUnit(ByVal str As String)
    '    Dim ixd As Integer = FrmPQtyBySQty.cboSaleUnit.FindString(str)
    '    FrmPQtyBySQty.cboSaleUnit.SelectedIndex = ixd
    '    If str <> "" Then
    '        FrmPQtyBySQty.cboSaleUnit.Enabled = False
    '    Else
    '        FrmPQtyBySQty.cboSaleUnit.Enabled = True
    '    End If
    'End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnQtyDetails.Click
        If _SUnit <> "" Then
            With FrmPQtyBySQty
                .txtSaleUnit.Text = _SUnit
                'PSidxSUnit(cboSaleUnit.Text)
                .ShowDialog()
                txtQty.Text = .txtPQty.Text
            End With
        Else
            MsgBox("Select data first!")
        End If
    End Sub
    Private Sub btnShowPrice_Click(sender As Object, e As EventArgs) Handles btnShowPrice.Click
        If _SUnit <> "" Then
            FrmPurchaseInSalePriceShow.ShowDialog()
        End If
    End Sub
    Private Sub txtExpDay_KeyDown(sender As Object, e As KeyEventArgs) Handles txtExpDay.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                txtExpMonth.Text = ""
                txtExpMonth.Focus()
        End Select
    End Sub



    Private Sub txtExpMonth_KeyDown(sender As Object, e As KeyEventArgs) Handles txtExpMonth.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                txtExpYear.Text = ""
                txtExpYear.Focus()
        End Select
    End Sub


    Private Sub txtExpYear_KeyDown(sender As Object, e As KeyEventArgs) Handles txtExpYear.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                If BCodeEnter = False Then
                    MessageBox.Show("Barcode ထည့်ပြီး Enter နိပ်ရမည်", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    txtBCode.Focus()
                ElseIf txtDiscountDgv.Enabled = True Then
                    txtDiscountDgv.SelectAll()
                    txtDiscountDgv.Focus()
                Else
                    AddingtoPList()
                End If
        End Select
    End Sub

#Region "For Stock"
    Private Sub LoadForStockRegister()

        'LoadSaleUnit()
        LoadCatg()
        LoadBrdName()

        Dim sq As String = "Select DISTINCT u1Name From TblSaleUnit"
        LoadComboxAID_off(cbo1Unit, sq)
        LoadComboxAID_off(cbo2Unit, "Select DISTINCT u2Name From TblSaleUnit")
        LoadComboxAID_off(cbo3Unit, "Select DISTINCT u3Name From TblSaleUnit")
        LoadComboxAID_off(cbo4Unit, "Select DISTINCT u4Name From TblSaleUnit")
        LoadUnit()
    End Sub
    Private Sub LoadCatg()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select Catg From TblCatg Group By Catg", con_off) 'Group By Catg
        da.Fill(ds, "A")

        Dim R As DataRow = ds.Tables("A").NewRow
        R("Catg") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        cboCatg.DataSource = ds.Tables("A")
        cboCatg.DisplayMember = "Catg"
    End Sub
    Private Sub cboCatg_TextChanged(sender As Object, e As EventArgs) Handles cboCatg.TextChanged
        If cboCatg.Text <> "" Then
            Dim ds As New DataSet
            ds = New DataSet()
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select SubCatg From TblCatg Where Catg = '" & cboCatg.Text & "' Group By SubCatg", con_off) 'Group By Catg
            da.Fill(ds, "A")

            Dim R As DataRow = ds.Tables("A").NewRow
            R("SubCatg") = ""
            ds.Tables("A").Rows.InsertAt(R, 0)
            cboSubCatg.DataSource = ds.Tables("A")
            cboSubCatg.DisplayMember = "SubCatg"
        Else
            cboSubCatg.DataSource = Nothing
        End If

    End Sub
    Private Sub LoadBrdName()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select BrdnName From TblBrdnName Group By BrdnName", con_off) 'Group By Catg
        da.Fill(ds, "A")
        Dim R As DataRow = ds.Tables("A").NewRow
        R("BrdnName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        cboBrdName.DataSource = ds.Tables("A")
        cboBrdName.DisplayMember = "BrdnName"
    End Sub
    Private Sub LoadUnit()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select UName From TblUnit Group By UName", con_off)
        da.Fill(ds, "A")
        Dim R As DataRow = ds.Tables("A").NewRow
        R("UName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        cboPUnit.DataSource = ds.Tables("A")
        cboPUnit.DisplayMember = "UName"
    End Sub
    Private Sub LoadSaleUnit()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select sUName From TblSaleUnit Group By sUName", con_off)
        da.Fill(ds, "A")
        Dim R As DataRow = ds.Tables("A").NewRow
        R("sUName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        cboSUnit.DataSource = ds.Tables("A")
        cboSUnit.DisplayMember = "sUName"
    End Sub
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        FrmAddPUnit.ShowDialog()
        LoadUnit()
    End Sub
#End Region
#Region "Sale Unit"
    Private Sub ClrsUnNeed()
        cboPUnit.Text = UnUsedRemove(cboPUnit.Text)
        txtSaleUName.Text = UnUsedRemove(txtSaleUName.Text)
        cbo1Unit.Text = UnUsedRemove(cbo1Unit.Text)
        cbo2Unit.Text = UnUsedRemove(cbo2Unit.Text)
        cbo3Unit.Text = UnUsedRemove(cbo3Unit.Text)
        cbo4Unit.Text = UnUsedRemove(cbo4Unit.Text)
    End Sub

    Private Function Chk() As String
        If cbo1Unit.Text = "" Then
            Return "1st Unit အမည်ထည့်ရမည်။"
        End If
        Dim u1q As Double = ChangeNumber(txt1Unit.Text)
        Dim u2q As Double = ChangeNumber(txt2Unit.Text)
        Dim u3q As Double = ChangeNumber(txt3Unit.Text)
        Dim u4q As Double = ChangeNumber(txt4Unit.Text)
        If u1q = 0 Then
            Return "1st Unit Qty အမည်ထည့်ရမည်။"
        End If
        If u2q > 0 And cbo2Unit.Text = "" Then
            Return "2nd Unit Qty ထည့်လျှင် Unit အမည်ပါထည့်ရမည်။"
        End If
        If u2q = 0 And cbo2Unit.Text <> "" Then
            Return "2nd Unit ထည့်လျှင် 2nd Unit Qty အမည်ပါထည့်ရမည်။"
        End If

        If u2q > 0 And cbo2Unit.Text <> "" Then
            If u3q > 0 And cbo3Unit.Text = "" Then
                Return "3rd Unit Qty ထည့်လျှင် Unit အမည်ပါထည့်ရမည်။"
            End If
            If u3q = 0 And cbo3Unit.Text <> "" Then
                Return "3rd Unit ထည့်လျှင် 2rd Unit Qty အမည်ပါထည့်ရမည်။"
            End If

            If u3q > 0 And cbo3Unit.Text <> "" Then
                If u4q > 0 And cbo4Unit.Text = "" Then
                    Return "4th Unit Qty ထည့်လျှင် Unit အမည်ပါထည့်ရမည်။"
                End If
                If u4q = 0 And cbo4Unit.Text <> "" Then
                    Return "4th Unit ထည့်လျှင် 4th Unit Qty အမည်ပါထည့်ရမည်။"
                End If
            Else
                txt3Unit.Text = "0"
                cbo3Unit.Text = ""

                txt4Unit.Text = "0"
                cbo4Unit.Text = ""
            End If
        Else
            txt2Unit.Text = "0"
            cbo2Unit.Text = ""

            txt3Unit.Text = "0"
            cbo3Unit.Text = ""

            txt4Unit.Text = "0"
            cbo4Unit.Text = ""
        End If
        Return ""
    End Function
    Private Sub Clrs_sUnitLbl()
        lblPU1.Text = ""
        lblPU2.Text = ""
        lblPU3.Text = ""
        lblPU4.Text = ""
    End Sub
    Private Sub txtClrs_SUnit()
        isStockIsNew = True
        txtSaleUName.Text = ""
        cbo1Unit.Text = ""
        cbo2Unit.Text = ""
        cbo3Unit.Text = ""
        cbo4Unit.Text = ""
        txt1Unit.Text = ""
        txt2Unit.Text = ""
        txt3Unit.Text = ""
        txt4Unit.Text = ""

        cboCatg.Text = ""
        cboSubCatg.Text = ""
        cboBrdName.Text = ""
        txtStName.Text = ""

        chkConsig.Checked = False
        chkSaleCury.Checked = False
        chkNoQty.Checked = False
        chkNoTax.Checked = False

        chkSaleCury.Enabled = True
        chkConsig.Enabled = True
        chkNoQty.Enabled = True

        txtReorder.Text = "0"
        cboPUnit.Text = ""
        lblPU1.Text = ""
        lblPU2.Text = ""
        lblPU3.Text = ""
        lblPU4.Text = ""
        DgvPrice.Rows.Clear()
        'AID.Text = ""
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        FrmStockRegister.ShowDialog()
    End Sub

    'Private Sub cboPUnit_TextChanged(sender As Object, e As EventArgs) Handles cboPUnit.TextChanged 'DropDownClosed
    Private Sub cboPUnit_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboPUnit.SelectedIndexChanged
        'If Not cboPUnit.Focused Then Exit Sub
        If cboPUnit.Text <> "" Then
            lblPU1.Text = "၁ " & cboPUnit.Text & " ="
            txt1Unit.Text = "1"
            cbo1Unit.Text = cboPUnit.Text
            SalePrice()
        Else
            lblPU1.Text = ""
            txt1Unit.Text = ""
            cbo1Unit.Text = ""
        End If
    End Sub


    Private Sub cbo1Unit_TextChanged(sender As Object, e As EventArgs) Handles cbo1Unit.TextChanged
        If cbo1Unit.Text <> "" Then
            SUName()
            lblPU2.Text = "၁ " & cbo1Unit.Text & " ="
            SalePrice()
        Else
            lblPU2.Text = ""
        End If
    End Sub
    Private Sub cbo2Unit_TextChanged(sender As Object, e As EventArgs) Handles cbo2Unit.TextChanged
        If cbo2Unit.Text <> "" Then
            SUName()
            lblPU3.Text = "၁ " & cbo2Unit.Text & " ="
            SalePrice()
        Else
            lblPU3.Text = ""
        End If
    End Sub
    Private Sub cbo3Unit_TextChanged(sender As Object, e As EventArgs) Handles cbo3Unit.TextChanged
        If cbo3Unit.Text <> "" Then
            SUName()
            lblPU4.Text = "၁ " & cbo3Unit.Text & " ="
            SalePrice()
        Else
            lblPU4.Text = ""
        End If
    End Sub
    Private Sub SUName()
        SalePrice()
        Dim rtn As String = ""
        If cbo1Unit.Text <> "" Then rtn = rtn & txt1Unit.Text & cbo1Unit.Text & " "
        If cbo2Unit.Text <> "" Then rtn = rtn & txt2Unit.Text & cbo2Unit.Text & " "
        If cbo3Unit.Text <> "" Then rtn = rtn & txt3Unit.Text & cbo3Unit.Text & " "
        If cbo4Unit.Text <> "" Then rtn = rtn & txt4Unit.Text & cbo4Unit.Text '& " "
        If cbo1Unit.Text = "" And cbo2Unit.Text = "" And cbo3Unit.Text = "" And cbo4Unit.Text = "" Then
            txtSaleUName.Text = ""
        Else
            txtSaleUName.Text = rtn.Trim
        End If
    End Sub

    Private Sub cbo4Unit_TextChanged(sender As Object, e As EventArgs) Handles cbo4Unit.TextChanged
        SUName()
    End Sub

    'Private Sub cboSUnit_DropDownClosed(sender As Object, e As EventArgs) Handles cboSUnit.DropDownClosed
    '    If cboSUnit.Text <> "" Then
    '        Dim ds As New DataSet
    '        ds = New DataSet()
    '        Dim da As SQLiteDataAdapter
    '        da = New SQLiteDataAdapter("Select pUName,sUName,u1Name,u2Name,u3Name,u4Name,u1Qty,u2Qty,u3Qty,u4Qty From TblSaleUnit Where sUName = '" & cboSUnit.Text & "'", con_off)
    '        da.Fill(ds, "A")
    '        Dim dt As DataTable = ds.Tables("A")
    '        If dt.Rows.Count > 0 Then
    '            txtSaleUName.Text = dt.Rows(0).Item("sUName").ToString

    '            cboPUnit.Text = dt.Rows(0).Item("pUName").ToString
    '            cbo1Unit.Text = dt.Rows(0).Item("u1Name").ToString
    '            cbo2Unit.Text = dt.Rows(0).Item("u2Name").ToString
    '            cbo3Unit.Text = dt.Rows(0).Item("u3Name").ToString
    '            cbo4Unit.Text = dt.Rows(0).Item("u4Name").ToString

    '            txt1Unit.Text = dt.Rows(0).Item("u1Qty").ToString
    '            txt2Unit.Text = dt.Rows(0).Item("u2Qty").ToString
    '            txt3Unit.Text = dt.Rows(0).Item("u3Qty").ToString
    '            txt4Unit.Text = dt.Rows(0).Item("u4Qty").ToString

    '            If cboPUnit.Text <> "" Then
    '                lblPU1.Text = "၁ " & cboPUnit.Text & " ="
    '            Else
    '                lblPU1.Text = ""
    '            End If
    '            If cbo1Unit.Text <> "" Then
    '                lblPU2.Text = "၁ " & cbo1Unit.Text & " ="
    '            Else
    '                lblPU2.Text = ""
    '            End If
    '            If cbo2Unit.Text <> "" Then
    '                lblPU3.Text = "၁ " & cbo2Unit.Text & " ="
    '            Else
    '                lblPU3.Text = ""
    '            End If
    '            If cbo3Unit.Text <> "" Then
    '                lblPU4.Text = "၁ " & cbo3Unit.Text & " ="
    '            Else
    '                lblPU4.Text = ""
    '            End If
    '        End If
    '    End If
    'End Sub
#End Region
    'Private Sub Button16_Click(sender As Object, e As EventArgs) Handles Button2.Click
    Private Sub SaveStock()
        ClrsUnNeed()
        If cboPUnit.Text = "" Then
            MsgBox("Main unit ထည့်ပါ")
            Exit Sub
        End If
        If txtSaleUName.Text = "" Then
            MsgBox("အရောင်း unit အမည်ထည့်ရမည်။")
            Exit Sub
        End If
        If cbo1Unit.Text = "" Then
            MsgBox("1st Unit အမည်ထည့်ရမည်။")
            Exit Sub
        End If
        Dim u1q As Double = ChangeNumber(txt1Unit.Text)
        Dim u2q As Double = ChangeNumber(txt2Unit.Text)
        Dim u3q As Double = ChangeNumber(txt3Unit.Text)
        Dim u4q As Double = ChangeNumber(txt4Unit.Text)
        Dim rData As String = Chk()
        If rData <> "" Then
            MsgBox(rData)
            Exit Sub
        End If

        Dim TblName As String = ""
        'TblSaleUnit AID,pUaid,u1Name,u1Qty,u2Name,u2Qty,u3Name,u3Qty,u4Name,u4Qty,rKey
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("cboPUnit") = cboPUnit.Text
        jsonObjectnew("txtSaleUName") = txtSaleUName.Text

        jsonObjectnew("cbo1Unit") = cbo1Unit.Text
        jsonObjectnew("cbo2Unit") = cbo2Unit.Text
        jsonObjectnew("cbo3Unit") = cbo3Unit.Text
        jsonObjectnew("cbo4Unit") = cbo4Unit.Text
        jsonObjectnew("u1q") = u1q.ToString
        jsonObjectnew("u2q") = u2q.ToString
        jsonObjectnew("u3q") = u3q.ToString
        jsonObjectnew("u4q") = u4q.ToString

        jsonObjectnew("AID") = "0" 'AID.Text
        jsonObjectnew("RegKey") = RegKey
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Stock/SaleUnitFormulaAdd", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                Dim sqLite = responseDictnew("sqLite").ToString
                If sqLite <> "" Then
                    CreateTBL_Off(sqLite)
                    'LoadSaleUnit()
                    isSaleUnitInsert = True
                End If
                'SendNoti("SaleUnit", "")
                'FrmSaleUnitFormula.LoadDgv()
                txtClrs_SUnit()
                'Me.Close()
                'ဒီနေရာမှာ Item Save
                SaveItem()
            Else
                MsgBox("Sale unit error: " & responseDictnew("message").ToString)
            End If
            'MsgBox(responseDictnew("message").ToString)
        End If
    End Sub



    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles PictureBox1.Click
        DoSU()
    End Sub
    Private Sub DoSU()
        txtBarcode.Text = UnUsedRemove(txtBarcode.Text)
        txtStName.Text = UnUsedRemove(txtStName.Text)
        cboCatg.Text = UnUsedRemove(cboCatg.Text)
        cboSubCatg.Text = UnUsedRemove(cboSubCatg.Text)
        cboBrdName.Text = UnUsedRemove(cboBrdName.Text)

        txtReorder.Text = ChangeNumber(txtReorder.Text)
        'If cboStore.Text = "" Then
        '    MsgBox("ဆိုင် / ဆိုင်ခွဲ ရွေးချယ်ပါ")
        '    cboStore.Focus()
        '    Exit Sub
        'End If
        If txtBarcode.Text = "" Then
            MsgBox("Barcode ထည့်ပါ။")
            txtBarcode.Focus()
            Exit Sub
        End If

        If txtStName.Text = "" Then
            MsgBox("အမည်ထည့်ပါ ထည့်ပါ။")
            txtStName.Focus()
            Exit Sub
        End If
        'Dim dd As String = cboCatg.Text
        If cboCatg.Text = "" Then
            MsgBox("အမျိုးအစား ထည့်ပါ။")
            cboCatg.Focus()
            Exit Sub
        End If

        If cboSubCatg.Text = "" Then
            MsgBox("အမျိုးအစားခွဲ ထည့်ပါ။")
            cboSubCatg.Focus()
            Exit Sub
        End If

        If cboPUnit.Text = "" Then
            MsgBox("Main unit ထည့်ပါ။")
            cboPUnit.Focus()
            Exit Sub
        End If
        If txtSaleUName.Text = "" Then
            MsgBox("အရောင်း unit မှားနေသည်။")
            cboPUnit.Focus()
            Exit Sub
        End If
        SaveItem()

        txtBarcode.Enabled = True
    End Sub

    Private Sub SaveItem()
        ClrsUnNeed()
        If cboPUnit.Text = "" Then
            MsgBox("Main unit ထည့်ပါ")
            Exit Sub
        End If
        If txtSaleUName.Text = "" Then
            MsgBox("အရောင်း unit အမည်ထည့်ရမည်။")
            Exit Sub
        End If
        If cbo1Unit.Text = "" Then
            MsgBox("1st Unit အမည်ထည့်ရမည်။")
            Exit Sub
        End If
        Dim u1q As Double = ChangeNumber(txt1Unit.Text)
        Dim u2q As Double = ChangeNumber(txt2Unit.Text)
        Dim u3q As Double = ChangeNumber(txt3Unit.Text)
        Dim u4q As Double = ChangeNumber(txt4Unit.Text)
        Dim rData As String = Chk()
        If rData <> "" Then
            MsgBox(rData)
            Exit Sub
        End If

        Dim cStd As Integer = 0
        If chkSaleCury.Checked Then cStd = 1

        Dim isConsig As Integer = 0
        If chkConsig.Checked And is_Consigment Then isConsig = 1

        Dim jsonObject As New JObject()
        'jsonObject("cboPUnit") = cboPUnit.Text
        'jsonObject("txtSaleUName") = txtSaleUName.Text

        jsonObject("cbo1Unit") = cbo1Unit.Text
        jsonObject("cbo2Unit") = cbo2Unit.Text
        jsonObject("cbo3Unit") = cbo3Unit.Text
        jsonObject("cbo4Unit") = cbo4Unit.Text
        jsonObject("u1q") = u1q.ToString
        jsonObject("u2q") = u2q.ToString
        jsonObject("u3q") = u3q.ToString
        jsonObject("u4q") = u4q.ToString

        jsonObject("cboPUnit") = cboPUnit.Text
        jsonObject("cboSUnit") = txtSaleUName.Text 'cboSUnit.Text

        jsonObject("rkey") = RegKey
        jsonObject("Store") = LoginStore ' cboStore.Text
        jsonObject("Barcode") = txtBarcode.Text
        jsonObject("RegAcNo") = RegAcNo
        jsonObject("cStd") = cStd
        jsonObject("isConsig") = isConsig
        jsonObject("txtStName") = txtStName.Text
        jsonObject("STName") = txtStName.Text
        jsonObject("cboCatg") = cboCatg.Text
        jsonObject("txtReorder") = txtReorder.Text
        jsonObject("cboSubCatg") = cboSubCatg.Text
        jsonObject("cboBrdName") = cboBrdName.Text
        jsonObject("shortName") = MMWords(txtStName.Text)
        jsonObject("is_ImeiUsed") = is_ImeiUsed

        Dim isNoQty As Integer = 0
        If chkNoQty.Checked Then isNoQty = 1
        Dim isNoTax As Integer = 0
        If chkNoTax.Checked Then isNoTax = 1
        jsonObject("isNoQty") = isNoQty
        jsonObject("isNoTax") = isNoTax
        'For Sale Price
        '   SPrice1,SPrice2,SPrice3,Su2Price1,Su2Price2,Su2Price3,Su3Price1,Su3Price2,Su3Price3,Su4Price1,Su4Price2,Su4Price3," +
        '"FSPrice1,FSPrice2,FSPrice3,FSu2Price1,FSu2Price2,FSu2Price3,FSu3Price1,FSu3Price2,FSu3Price3,FSu4Price1,FSu4Price2,FSu4Price3
        jsonObject("D1") = "0"
        jsonObject("D2") = "0"
        jsonObject("D3") = "0"

        jsonObject("SPrice1") = "0"
        jsonObject("SPrice2") = "0"
        jsonObject("SPrice3") = "0"

        jsonObject("Su2Price1") = "0"
        jsonObject("Su2Price2") = "0"
        jsonObject("Su2Price3") = "0"

        jsonObject("Su3Price1") = "0"
        jsonObject("Su3Price2") = "0"
        jsonObject("Su3Price3") = "0"

        jsonObject("Su4Price1") = "0"
        jsonObject("Su4Price2") = "0"
        jsonObject("Su4Price3") = "0"

        jsonObject("FSPrice1") = "0"
        jsonObject("FSPrice2") = "0"
        jsonObject("FSPrice3") = "0"

        jsonObject("FSu2Price1") = "0"
        jsonObject("FSu2Price2") = "0"
        jsonObject("FSu2Price3") = "0"

        jsonObject("FSu3Price1") = "0"
        jsonObject("FSu3Price2") = "0"
        jsonObject("FSu3Price3") = "0"

        jsonObject("FSu4Price1") = "0"
        jsonObject("FSu4Price2") = "0"
        jsonObject("FSu4Price3") = "0"

        For i As Integer = 0 To DgvPrice.Rows.Count - 1
            Select Case i
                Case 0
                    If cStd = 0 Then
                        jsonObject("SPrice1") = ChangeNumber(DgvPrice.Rows(i).Cells(1).Value.ToString).ToString
                        jsonObject("SPrice2") = ChangeNumber(DgvPrice.Rows(i).Cells(2).Value.ToString).ToString
                        jsonObject("SPrice3") = ChangeNumber(DgvPrice.Rows(i).Cells(3).Value.ToString).ToString
                    Else
                        jsonObject("FSPrice1") = ChangeNumber(DgvPrice.Rows(i).Cells(1).Value.ToString).ToString
                        jsonObject("FSPrice2") = ChangeNumber(DgvPrice.Rows(i).Cells(2).Value.ToString).ToString
                        jsonObject("FSPrice3") = ChangeNumber(DgvPrice.Rows(i).Cells(3).Value.ToString).ToString
                    End If
                Case 1
                    If cStd = 0 Then
                        jsonObject("Su2Price1") = ChangeNumber(DgvPrice.Rows(i).Cells(1).Value.ToString).ToString
                        jsonObject("Su2Price2") = ChangeNumber(DgvPrice.Rows(i).Cells(2).Value.ToString).ToString
                        jsonObject("Su2Price3") = ChangeNumber(DgvPrice.Rows(i).Cells(3).Value.ToString).ToString
                    Else
                        jsonObject("FSu2Price1") = ChangeNumber(DgvPrice.Rows(i).Cells(1).Value.ToString).ToString
                        jsonObject("FSu2Price2") = ChangeNumber(DgvPrice.Rows(i).Cells(2).Value.ToString).ToString
                        jsonObject("FSu2Price3") = ChangeNumber(DgvPrice.Rows(i).Cells(3).Value.ToString).ToString
                    End If
                Case 2
                    If cStd = 0 Then
                        jsonObject("Su3Price1") = ChangeNumber(DgvPrice.Rows(i).Cells(1).Value.ToString).ToString
                        jsonObject("Su3Price2") = ChangeNumber(DgvPrice.Rows(i).Cells(2).Value.ToString).ToString
                        jsonObject("Su3Price3") = ChangeNumber(DgvPrice.Rows(i).Cells(3).Value.ToString).ToString
                    Else
                        jsonObject("FSu3Price1") = ChangeNumber(DgvPrice.Rows(i).Cells(1).Value.ToString).ToString
                        jsonObject("FSu3Price2") = ChangeNumber(DgvPrice.Rows(i).Cells(2).Value.ToString).ToString
                        jsonObject("FSu3Price3") = ChangeNumber(DgvPrice.Rows(i).Cells(3).Value.ToString).ToString
                    End If
                Case 3
                    If cStd = 0 Then
                        jsonObject("Su4Price1") = ChangeNumber(DgvPrice.Rows(i).Cells(1).Value.ToString).ToString
                        jsonObject("Su4Price2") = ChangeNumber(DgvPrice.Rows(i).Cells(2).Value.ToString).ToString
                        jsonObject("Su4Price3") = ChangeNumber(DgvPrice.Rows(i).Cells(3).Value.ToString).ToString
                    Else
                        jsonObject("FSu4Price1") = ChangeNumber(DgvPrice.Rows(i).Cells(1).Value.ToString).ToString
                        jsonObject("FSu4Price2") = ChangeNumber(DgvPrice.Rows(i).Cells(2).Value.ToString).ToString
                        jsonObject("FSu4Price3") = ChangeNumber(DgvPrice.Rows(i).Cells(3).Value.ToString).ToString
                    End If
            End Select
        Next
        'End Sale Price

        Dim orderList As New List(Of Dictionary(Of String, String))()
        Dim jsonToSend As String = jsonObject.ToString()
        Dim responseDict As Dictionary(Of String, Object) = PostJsonToApi("Stock/SaveItem_WithSaleUnit", jsonToSend)
        If responseDict.ContainsKey("message") Then
            If responseDict("std") = 0 Then
                Dim OffChk As Integer = GetString_to_ID_off("Select  AID From TblStock Where Barcode = '" & txtBarcode.Text &
                                                "' and Store = '" & LoginStore & "' LIMIT 1")
                Dim ExcuteSLite As String = ""
                Dim SLite As String = responseDict("sliite").ToString
                If OffChk = 0 Then
                    ExcuteSLite = ExcuteSLite & SLite
                Else
                    ExcuteSLite = ExcuteSLite & "Update TblStock set StockName = '" & txtStName.Text & "',Catg = '" & cboCatg.Text &
                    "',UName = '" & cboPUnit.Text & "',sUName = '" & txtSaleUName.Text & "',SubCatg = '" & cboSubCatg.Text & "',BrdnName = '" &
                    cboBrdName.Text & "',SrtSName = '" & MMWords(txtStName.Text) & "',Reorder = '" & txtReorder.Text &
                    "',CrStd = '" & cStd & "',isConsign = '" & isConsig & "',isNoStock = '" & isNoQty & "',isNoTax = '" & isNoTax &
                    "' Where Barcode = '" & txtBarcode.Text & "' and Store = '" & LoginStore & "'«"
                End If
                Dim StdCatg As String = GetID_to_String_off("SELECT Catg FROM TblCatg  WHERE  Catg = '" & cboCatg.Text & "' and SubCatg = '" & cboSubCatg.Text & "' LIMIT 1")
                If StdCatg = "" Then
                    ExcuteSLite = ExcuteSLite & "INSERT INTO TblCatg (Catg,SubCatg) values ('" & cboCatg.Text & "','" & cboSubCatg.Text & "')«"
                End If
                Dim StdUnit As String = GetID_to_String_off("SELECT UName FROM TblUnit  WHERE UName = '" & cboPUnit.Text & "' LIMIT 1")
                If StdUnit = "" Then
                    ExcuteSLite = ExcuteSLite & "INSERT INTO TblUnit (UName) values ('" & cboPUnit.Text & "')«"
                End If

                Dim StdBrdName As String = GetID_to_String_off("SELECT BrdnName FROM TblBrdnName  WHERE BrdnName = '" & cboBrdName.Text & "' LIMIT 1")
                If StdBrdName = "" Then
                    ExcuteSLite = ExcuteSLite & "INSERT INTO TblBrdnName (BrdnName) values ('" & cboBrdName.Text & "')«"
                End If
                If ExcuteSLite <> "" Then
                    CreateTBL_Off(ExcuteSLite.Replace("«", ";"))
                    SendNoti("", ExcuteSLite)
                End If
                If responseDict("isUnitInsert") = 1 Then isSaleUnitInsert = True
                'Add_Dgv()
                If ExcuteSLite <> "" Then
                    LoadCatg()
                    LoadUnit()
                    'LoadSaleUnit()
                    'LoadStore()
                    'LoadSubCatg()
                    LoadBrdName()
                End If
                txtClrs_SUnit()
                'txtAID.Text = ""
                isStockIsNew = False
                txtBarcode.Text = ""
                txtStName.Text = ""
                txtReorder.Text = "0"
                chkConsig.Enabled = True
                chkConsig.Checked = False
                chkSaleCury.Checked = False
                txtBarcode.Focus()
            End If
            MsgBox(responseDict("message").ToString)
        End If
    End Sub
    Private Sub DgvPrice_EditingControlShowing(sender As Object, e As DataGridViewEditingControlShowingEventArgs) Handles DgvPrice.EditingControlShowing
        Dim tb As TextBox = TryCast(e.Control, TextBox)
        If tb Is Nothing Then Exit Sub
        ' duplicate handler မဖြစ်အောင်
        RemoveHandler tb.TextChanged, AddressOf PriceTextChanged
        AddHandler tb.TextChanged, AddressOf PriceTextChanged

        RemoveHandler tb.KeyDown, AddressOf Editing_KeyDown
        AddHandler tb.KeyDown, AddressOf Editing_KeyDown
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
    Private Sub DgvPrice_KeyDown(sender As Object, e As KeyEventArgs) Handles DgvPrice.KeyDown
        If e.KeyCode = Keys.F1 Then
            e.Handled = True
            e.SuppressKeyPress = True   ' system help မထွက်အောင်
            DoSU()
        End If
    End Sub
    Private Sub Editing_KeyDown(sender As Object, e As KeyEventArgs)
        If e.KeyCode = Keys.F1 Then
            e.Handled = True
            e.SuppressKeyPress = True
            DgvPrice.EndEdit()   ' value commit
            DoSU()
        End If
    End Sub

    Private Sub SalePrice()
        If isStockIsNew = False Then Exit Sub
        With DgvPrice
            .Rows.Clear()
            If chkSaleCury.Checked = False Then
                .Columns(1).HeaderText = "လက်လီ Ks"
                .Columns(2).HeaderText = "လက်ကား Ks"
                .Columns(3).HeaderText = "လက်ကား ၂ Ks"
            Else
                .Columns(1).HeaderText = "လက်လီ " & SelectedCurrency
                .Columns(2).HeaderText = "လက်ကား " & SelectedCurrency
                .Columns(3).HeaderText = "လက်ကား ၂ " & SelectedCurrency
            End If
            If cbo1Unit.Text <> "" And cbo1Unit.Text <> "System.Data.DataRowView" Then
                .Rows.Add()
                .Rows(0).Cells(0).Value = cbo1Unit.Text
                .Rows(0).Cells(1).Value = 0
                .Rows(0).Cells(2).Value = 0
                .Rows(0).Cells(3).Value = 0
                If cbo2Unit.Text <> "" Then
                    .Rows.Add()
                    .Rows(1).Cells(0).Value = cbo2Unit.Text
                    .Rows(1).Cells(1).Value = 0
                    .Rows(1).Cells(2).Value = 0
                    .Rows(1).Cells(3).Value = 0
                    If cbo3Unit.Text <> "" Then
                        .Rows.Add()
                        .Rows(2).Cells(0).Value = cbo3Unit.Text
                        .Rows(2).Cells(1).Value = 0
                        .Rows(2).Cells(2).Value = 0
                        .Rows(2).Cells(3).Value = 0
                        If cbo4Unit.Text <> "" Then
                            .Rows.Add()
                            .Rows(3).Cells(0).Value = cbo4Unit.Text
                            .Rows(3).Cells(1).Value = 0
                            .Rows(3).Cells(2).Value = 0
                            .Rows(3).Cells(3).Value = 0
                        End If
                    End If
                End If
            End If
        End With
    End Sub

#Region "FindStock"
    Private Sub txtBarcode_KeyDown(sender As Object, e As KeyEventArgs) Handles txtBarcode.KeyDown
        Select Case e.KeyData
            Case Keys.Down
                If pnlStockHints.Visible = True And DataGridView1.RowCount > 0 Then
                    DataGridView1.Focus()
                    DataGridView1.Rows(0).Selected = True
                End If
            Case Keys.Enter
                pnlStockHints.Visible = False
                StockSerachForRegUpdate()
        End Select
    End Sub

    Private Sub txtBarcode_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtBarcode.TextChanged
        If txtBarcode.Text <> "" Then
            pnlStockHints.Visible = True
            Find_List_ForReg("UPPER(Barcode) like UPPER('" & txtBarcode.Text.Trim & "%') and UPPER(Store) = UPPER('" & LoginStore & "')  order by Barcode")
        Else
            pnlStockHints.Visible = False
        End If
    End Sub
    Private Sub Find_List_ForReg(ByVal v1 As String)
        Try
            DataGridView1.Rows.Clear()
            Dim ds As New DataSet
            ds = New DataSet()
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select * From TblStock Where " & v1 & " LIMIT 100", con_off)
            da.Fill(ds, "A")
            If ds.Tables("A").Rows().Count > 0 Then
                For j As Integer = 0 To ds.Tables("A").Rows().Count - 1
                    DataGridView1.Rows.Add()
                    With ds.Tables("A").Rows(j)
                        DataGridView1.Rows(j).Cells(0).Value = .Item("Barcode").ToString
                        DataGridView1.Rows(j).Cells(1).Value = .Item("StockName").ToString
                        DataGridView1.Rows(j).Height = 25
                        'j += 1
                    End With
                Next
            Else
                pnlStockHints.Visible = False
            End If
        Catch ex As Exception
            MsgBox("Error : " & ex.Message)
        End Try
    End Sub
    Private Sub DataGridView1_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellDoubleClick
        Try
            txtBarcode.Text = DataGridView1.CurrentRow.Cells(0).Value
            txtBarcode.Focus()
        Catch ex As Exception
        End Try
        pnlStockHints.Visible = False
    End Sub
    Private Sub DataGridView1_KeyDown(sender As Object, e As KeyEventArgs) Handles DataGridView1.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Try
                    txtBarcode.Text = DataGridView1.CurrentRow.Cells(0).Value
                    txtBarcode.Focus()
                Catch ex As Exception
                End Try
                pnlStockHints.Visible = False
            Case Keys.Up
                If pnlStockHints.Visible = True And DataGridView1.RowCount > 0 And DataGridView1.CurrentRow.Index = 0 Then
                    txtBarcode.Focus()
                End If
        End Select
    End Sub
    Private Sub StockSerachForRegUpdate()
        If txtBarcode.Text <> "" Then
            Dim dt As DataTable
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("txtBCode") = txtBarcode.Text
            jsonObject("LoginStore") = LoginStore
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_DT("Purchase/SearchStockAllColumn", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox(api.Message)
                Exit Sub
            End If
            If dt.Rows().Count > 0 Then
                With dt.Rows(0)
                    Find_SaleUnit_ForReg(.Item("sUName"))
                    txtStName.Text = .Item("StockName").ToString
                    If .Item("CrStd") = 0 Then
                        With DgvPrice
                            .Columns(1).HeaderText = "လက်လီ Ks"
                            .Columns(2).HeaderText = "လက်ကား Ks"
                            .Columns(3).HeaderText = "လက်ကား Ks"
                            If cbo1Unit.Text <> "" Then
                                If .Rows.Count = 0 Then
                                    DgvPrice.Rows.Add()
                                    .Rows(0).Height = 38
                                    .Rows(0).Cells(0).ReadOnly = True
                                    .Rows(0).Cells(1).ReadOnly = False
                                    .Rows(0).Cells(2).ReadOnly = False
                                    .Rows(0).Cells(3).ReadOnly = False
                                End If
                                .Rows(0).Cells(0).Value = cbo1Unit.Text
                                .Rows(0).Cells(1).Value = dt.Rows(0).Item("SPrice1")
                                .Rows(0).Cells(2).Value = dt.Rows(0).Item("SPrice2")
                                .Rows(0).Cells(3).Value = dt.Rows(0).Item("SPrice3")
                                If cbo2Unit.Text <> "" Then
                                    If .Rows.Count = 1 Then
                                        DgvPrice.Rows.Add()
                                        .Rows(1).Height = 38
                                        .Rows(1).Cells(0).ReadOnly = True
                                        .Rows(1).Cells(1).ReadOnly = False
                                        .Rows(1).Cells(2).ReadOnly = False
                                        .Rows(1).Cells(3).ReadOnly = False
                                    End If
                                    .Rows(1).Cells(0).Value = cbo2Unit.Text
                                    .Rows(1).Cells(1).Value = dt.Rows(0).Item("Su2Price1")
                                    .Rows(1).Cells(2).Value = dt.Rows(0).Item("Su2Price2")
                                    .Rows(1).Cells(3).Value = dt.Rows(0).Item("Su2Price3")
                                End If

                                If cbo3Unit.Text <> "" Then
                                    If .Rows.Count = 2 Then
                                        DgvPrice.Rows.Add()
                                        .Rows(2).Height = 38
                                        .Rows(2).Cells(0).ReadOnly = True
                                        .Rows(2).Cells(1).ReadOnly = False
                                        .Rows(2).Cells(2).ReadOnly = False
                                        .Rows(2).Cells(3).ReadOnly = False
                                    End If
                                    .Rows(2).Cells(0).Value = cbo3Unit.Text
                                    .Rows(2).Cells(1).Value = dt.Rows(0).Item("Su3Price1")
                                    .Rows(2).Cells(2).Value = dt.Rows(0).Item("Su3Price2")
                                    .Rows(2).Cells(3).Value = dt.Rows(0).Item("Su3Price3")
                                End If

                                If cbo4Unit.Text <> "" Then
                                    If .Rows.Count = 3 Then
                                        DgvPrice.Rows.Add()
                                        .Rows(3).Height = 38
                                        .Rows(3).Cells(0).ReadOnly = True
                                        .Rows(3).Cells(1).ReadOnly = False
                                        .Rows(3).Cells(2).ReadOnly = False
                                        .Rows(3).Cells(3).ReadOnly = False
                                    End If
                                    .Rows(3).Cells(0).Value = cbo4Unit.Text
                                    .Rows(3).Cells(1).Value = dt.Rows(0).Item("Su4Price1")
                                    .Rows(3).Cells(2).Value = dt.Rows(0).Item("Su4Price2")
                                    .Rows(3).Cells(3).Value = dt.Rows(0).Item("Su4Price3")
                                End If
                            End If
                        End With
                    Else
                        With DgvPrice
                            If .Rows.Count = 0 Then
                                DgvPrice.Rows.Add()
                            End If
                            .Columns(1).HeaderText = "လက်လီ " & SelectedCurrency
                            .Columns(2).HeaderText = "လက်ကား " & SelectedCurrency
                            .Columns(3).HeaderText = "လက်ကား " & SelectedCurrency
                            If cbo1Unit.Text <> "" Then
                                If .Rows.Count = 0 Then
                                    DgvPrice.Rows.Add()
                                    .Rows(0).Height = 38
                                    .Rows(0).Cells(0).ReadOnly = True
                                    .Rows(0).Cells(1).ReadOnly = False
                                    .Rows(0).Cells(2).ReadOnly = False
                                    .Rows(0).Cells(3).ReadOnly = False
                                End If
                                .Rows(0).Cells(0).Value = cbo1Unit.Text
                                .Rows(0).Cells(1).Value = dt.Rows(0).Item("FSPrice1")
                                .Rows(0).Cells(2).Value = dt.Rows(0).Item("FSPrice2")
                                .Rows(0).Cells(3).Value = dt.Rows(0).Item("FSPrice3")
                                If cbo2Unit.Text <> "" Then
                                    If .Rows.Count = 1 Then
                                        DgvPrice.Rows.Add()
                                        .Rows(1).Height = 38
                                        .Rows(1).Cells(0).ReadOnly = True
                                        .Rows(1).Cells(1).ReadOnly = False
                                        .Rows(1).Cells(2).ReadOnly = False
                                        .Rows(1).Cells(3).ReadOnly = False
                                    End If
                                    .Rows(1).Cells(0).Value = cbo2Unit.Text
                                    .Rows(1).Cells(1).Value = dt.Rows(0).Item("FSu2Price1")
                                    .Rows(1).Cells(2).Value = dt.Rows(0).Item("FSu2Price2")
                                    .Rows(1).Cells(3).Value = dt.Rows(0).Item("FSu2Price3")
                                End If

                                If cbo3Unit.Text <> "" Then
                                    If .Rows.Count = 2 Then
                                        DgvPrice.Rows.Add()
                                        .Rows(2).Height = 38
                                        .Rows(2).Cells(0).ReadOnly = True
                                        .Rows(2).Cells(1).ReadOnly = False
                                        .Rows(2).Cells(2).ReadOnly = False
                                        .Rows(2).Cells(3).ReadOnly = False
                                    End If
                                    .Rows(2).Cells(0).Value = cbo3Unit.Text
                                    .Rows(2).Cells(1).Value = dt.Rows(0).Item("FSu3Price1")
                                    .Rows(2).Cells(2).Value = dt.Rows(0).Item("FSu3Price2")
                                    .Rows(2).Cells(3).Value = dt.Rows(0).Item("FSu3Price3")
                                End If

                                If cbo4Unit.Text <> "" Then
                                    If .Rows.Count = 3 Then
                                        DgvPrice.Rows.Add()
                                        .Rows(3).Height = 38
                                        .Rows(3).Cells(0).ReadOnly = True
                                        .Rows(3).Cells(1).ReadOnly = False
                                        .Rows(3).Cells(2).ReadOnly = False
                                        .Rows(3).Cells(3).ReadOnly = False
                                    End If
                                    .Rows(3).Cells(0).Value = cbo4Unit.Text
                                    .Rows(3).Cells(1).Value = dt.Rows(0).Item("FSu4Price1")
                                    .Rows(3).Cells(2).Value = dt.Rows(0).Item("FSu4Price2")
                                    .Rows(3).Cells(3).Value = dt.Rows(0).Item("FSu4Price3")
                                End If
                            End If

                        End With
                    End If
                    cboPUnit.Text = .Item("UName")
                    txtSaleUName.Text = .Item("sUName")
                    cboCatg.Text = .Item("Catg").ToString
                    'isImei_ = .Item("isIMEI")
                    cboSubCatg.Text = .Item("SubCatg").ToString
                    cboBrdName.Text = .Item("BrdnName").ToString
                    DgvPrice.Refresh()
                    If .Item("isConversion") = 1 Then
                        chkSaleCury.Enabled = False
                        chkConsig.Enabled = False
                        chkNoQty.Enabled = False
                    Else
                        chkSaleCury.Enabled = True
                        chkConsig.Enabled = True
                        chkNoQty.Enabled = True

                        If .Item("CrStd") = 0 Then
                            chkSaleCury.Checked = False
                        Else
                            chkSaleCury.Checked = True
                        End If
                        If .Item("isConsign") = 0 Then
                            chkConsig.Checked = False
                        Else
                            chkConsig.Checked = True
                        End If
                        If .Item("isNoStock") = 0 Then
                            chkNoQty.Checked = False
                        Else
                            chkNoQty.Checked = True
                        End If
                    End If
                    If .Item("isNoTax") = 0 Then
                        chkNoTax.Checked = False
                    Else
                        chkNoTax.Checked = True
                    End If
                End With
                isStockIsNew = False
            Else
                txtClrs_SUnit()
                txtStName.Focus()

            End If
        Else
            txtClrs_SUnit()
            txtStName.Focus()
            'txtClrs()
            'MsgBox("ကုန်ပစ္စည်းစာရင်းသွင်းထားခြင်းမရှိပါ။")
            'txtBarcode.Text = ""
            'txtBarcode.Focus()
        End If
    End Sub
    Private Sub Find_SaleUnit_ForReg(ByVal v1 As String)
        Try
            DgvPrice.Rows.Clear()
            Dim ds As New DataSet
            ds = New DataSet()
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select pUName,sUName,u1Name,u2Name,u3Name,u4Name,u1Qty,u2Qty,u3Qty,u4Qty From TblSaleUnit Where sUName = '" & v1 & "' LIMIT 1", con_off)
            da.Fill(ds, "A")
            If ds.Tables("A").Rows().Count > 0 Then
                With ds.Tables("A").Rows(0)
                    Dim s_ As String = .Item("u1Qty") & " - " & .Item("u1Name")
                    If .Item("u2Name") <> "" Then s_ = s_ & ", " & .Item("u2Qty") & " - " & .Item("u2Name")
                    If .Item("u3Name") <> "" Then s_ = s_ & ", " & .Item("u3Qty") & " - " & .Item("u3Name")
                    If .Item("u4Name") <> "" Then s_ = s_ & ", " & .Item("u4Qty") & " - " & .Item("u4Name")
                    sUAID.Text = .Item("sUName").ToString

                    txt1Unit.Text = ds.Tables("A").Rows(0).Item("u1Qty")
                    cbo1Unit.Text = ds.Tables("A").Rows(0).Item("u1Name")

                    txt2Unit.Text = ds.Tables("A").Rows(0).Item("u2Qty")
                    cbo2Unit.Text = ds.Tables("A").Rows(0).Item("u2Name")

                    txt3Unit.Text = ds.Tables("A").Rows(0).Item("u3Qty")
                    cbo3Unit.Text = ds.Tables("A").Rows(0).Item("u3Name")

                    txt4Unit.Text = ds.Tables("A").Rows(0).Item("u4Qty")
                    cbo4Unit.Text = ds.Tables("A").Rows(0).Item("u4Name")

                    'With DgvPrice
                    '    .Rows.Add()
                    '    txt1Unit.Text = ds.Tables("A").Rows(0).Item("u1Qty")
                    '    cbo1Unit.Text = ds.Tables("A").Rows(0).Item("u1Name")
                    '    .Rows(0).Cells(0).Value = ds.Tables("A").Rows(0).Item("u1Name")
                    '    .Rows(0).Height = 38
                    '    .Rows(0).Cells(0).ReadOnly = True
                    '    .Rows(0).Cells(1).ReadOnly = False
                    '    .Rows(0).Cells(2).ReadOnly = False
                    '    .Rows(0).Cells(3).ReadOnly = False

                    '    .Rows.Add()
                    '    txt2Unit.Text = ds.Tables("A").Rows(0).Item("u2Qty")
                    '    cbo2Unit.Text = ds.Tables("A").Rows(0).Item("u2Name")
                    '    .Rows(1).Cells(0).Value = ds.Tables("A").Rows(0).Item("u2Name")
                    '    .Rows(1).Height = 38
                    '    .Rows(1).Cells(0).ReadOnly = True
                    '    .Rows(1).Cells(1).ReadOnly = False
                    '    .Rows(1).Cells(2).ReadOnly = False
                    '    .Rows(1).Cells(3).ReadOnly = False
                    '    If ds.Tables("A").Rows(0).Item("u2Name").ToString = "" Then .Rows(1).Visible = False

                    '    .Rows.Add()
                    '    txt3Unit.Text = ds.Tables("A").Rows(0).Item("u3Qty")
                    '    cbo3Unit.Text = ds.Tables("A").Rows(0).Item("u3Name")
                    '    .Rows(2).Cells(0).Value = ds.Tables("A").Rows(0).Item("u3Name")
                    '    .Rows(2).Height = 38
                    '    .Rows(2).Cells(0).ReadOnly = True
                    '    .Rows(2).Cells(1).ReadOnly = False
                    '    .Rows(2).Cells(2).ReadOnly = False
                    '    .Rows(2).Cells(3).ReadOnly = False
                    '    If ds.Tables("A").Rows(0).Item("u3Name").ToString = "" Then .Rows(2).Visible = False

                    '    .Rows.Add()
                    '    txt4Unit.Text = ds.Tables("A").Rows(0).Item("u4Qty")
                    '    cbo4Unit.Text = ds.Tables("A").Rows(0).Item("u4Name")
                    '    .Rows(3).Cells(0).Value = ds.Tables("A").Rows(0).Item("u4Name")
                    '    .Rows(3).Height = 38
                    '    .Rows(3).Cells(0).ReadOnly = True
                    '    .Rows(3).Cells(1).ReadOnly = False
                    '    .Rows(3).Cells(2).ReadOnly = False
                    '    .Rows(3).Cells(3).ReadOnly = False
                    '    If ds.Tables("A").Rows(0).Item("u4Name").ToString = "" Then .Rows(3).Visible = False
                    'End With
                End With

            Else
                DgvPrice.Rows.Clear()
                sUAID.Text = ""
            End If

        Catch ex As Exception
            MsgBox("Error : " & ex.Message)
        End Try
    End Sub

    Private Sub txt1Unit_KeyDown(sender As Object, e As KeyEventArgs) Handles txt1Unit.KeyDown, txt2Unit.KeyDown, txt4Unit.KeyDown, txt3Unit.KeyDown, cbo1Unit.KeyDown, cbo2Unit.KeyDown, cbo3Unit.KeyDown, cbo4Unit.KeyDown
        Select Case e.KeyData
            Case Keys.F1
                DoSU()
        End Select
    End Sub

    Private Sub chkSaleCury_CheckedChanged(sender As Object, e As EventArgs) Handles chkSaleCury.CheckedChanged
        'If chkSaleCury.Checked Then
        '    FrmPurchaseInSalePriceShow.DgvRow.Columns(1).HeaderText = "လက်လီ " & SelectedCurrency
        '    FrmPurchaseInSalePriceShow.DgvRow.Columns(2).HeaderText = "လက်ကား " & SelectedCurrency
        '    FrmPurchaseInSalePriceShow.DgvRow.Columns(3).HeaderText = "လက်ကား ၂" & SelectedCurrency
        'Else
        '    FrmPurchaseInSalePriceShow.DgvRow.Columns(1).HeaderText = "လက်လီ Ks"
        '    FrmPurchaseInSalePriceShow.DgvRow.Columns(2).HeaderText = "လက်ကား Ks"
        '    FrmPurchaseInSalePriceShow.DgvRow.Columns(3).HeaderText = "လက်ကား ၂ Ks"
        'End If
        If chkSaleCury.Checked = False Then
            DgvPrice.Columns(1).HeaderText = "လက်လီ Ks"
            DgvPrice.Columns(2).HeaderText = "လက်ကား Ks"
            DgvPrice.Columns(3).HeaderText = "လက်ကား ၂ Ks"
        Else
            DgvPrice.Columns(1).HeaderText = "လက်လီ " & SelectedCurrency
            DgvPrice.Columns(2).HeaderText = "လက်ကား " & SelectedCurrency
            DgvPrice.Columns(3).HeaderText = "လက်ကား ၂ " & SelectedCurrency
        End If
    End Sub
#End Region


End Class

