Imports System.Data.SQLite
Imports System.IO.Ports
Imports System.Threading
Imports Newtonsoft.Json.Linq

Public Class UCSale
    Public Shared dt_Src As DataTable = New DataTable()
    Public Shared dt_TSUPrice As DataTable = New DataTable()
    Dim tmpDt_ExpDt As New DataTable
    Public Shared U As UCSale
    Public Shared SDgv, Dgv_Upper As DataGridView
    Dim StockCur_Std As Integer
    Public Shared tx_Total As Label
    Public Shared Cbo_SType As ComboBox
    Private _toolTip As New ToolTip()
    Dim DgvEdit As Boolean

    Public Shared DoDisEnter As Boolean
    Public Shared AddCtrlStd As Boolean
    Public Shared tx_Price As TextBox
    Public Shared lbl_UShow As Label
    Public Shared lbl_SaleInfo As Label
    Public Shared tx_ExpDate As TextBox
    Public Shared tx_ExpQty As TextBox
    Public Shared chk_EditItem As CheckBox
    Public Shared Btn_New As Button
    Public Shared CustName As String
    Public Shared CustID As Integer
    Public Shared lbl_Total, lbl_CustomerName, lbl_Qty As Label
    Dim sl_SubCatg, sl_BrdnName As String

    Dim gImei As Integer = 0
    Dim gExp As Integer = 0
    Dim StkQty As Integer = 0
    Dim isCong As Integer = 0

    Public Shared Sale_SubTotal_ As Double = 0
    Public Shared Sale_NetTotal_ As Double = 0
    Public Shared Sale_tQty As Double = 0
    Public Shared Sale_Dis_ As Double = 0
    Public Shared Sale_Tax_ As Double = 0
    Public Shared Sale_Foc_ As Double = 0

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
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft10
            .ColumnHeadersDefaultCellStyle.Font = Ft10

            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(102, 102, 102)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(102, 102, 102)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(102, 102, 102)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White

            .AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke

            .DefaultCellStyle.BackColor = Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub
    Private Sub DgvDesign2(ByVal dgv As DataGridView)
        With dgv
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft11
            .ColumnHeadersDefaultCellStyle.Font = Ft11

            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(102, 102, 102)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(102, 102, 102)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(102, 102, 102)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White

            .AlternatingRowsDefaultCellStyle.BackColor = Color.White ' Color.WhiteSmoke

            .GridColor = Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.BackColor = Color.White ' Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.WhiteSmoke ' Color.White ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub
    Private Sub LoadSP()
        Cbo_SType.Items.Clear()
        Select Case St_NumSalePrice
            Case 1
                Cbo_SType.Items.Add("လက်လီ")
                If is_SaleFocUsed Then Cbo_SType.Items.Add("လက်ဆောင်")
            Case 2
                Cbo_SType.Items.Add("လက်လီ")
                Cbo_SType.Items.Add("လက်ကား ၁")
                If is_SaleFocUsed Then Cbo_SType.Items.Add("လက်ဆောင်")
            Case 3
                Cbo_SType.Items.Add("လက်လီ")
                Cbo_SType.Items.Add("လက်ကား ၁")
                Cbo_SType.Items.Add("လက်ကား ၂")
                If is_SaleFocUsed Then Cbo_SType.Items.Add("လက်ဆောင်")
            Case Else
                Cbo_SType.Items.Add("လက်လီ")
                If is_SaleFocUsed Then Cbo_SType.Items.Add("လက်ဆောင်")
        End Select
    End Sub
    Private Sub ToolTpLoad()
        _toolTip.Active = True
        _toolTip.AutoPopDelay = 5000
        _toolTip.IsBalloon = True
        _toolTip.InitialDelay = 100
        _toolTip.ToolTipIcon = ToolTipIcon.Info
        _toolTip.SetToolTip(txtBarCode, "F1 (Sale Not Print),F2 (Sale and Print),F7 (Sale with Customer),F8 (Save Draft).")
        _toolTip.SetToolTip(txtItDiscount, "Discount % or amount, rate.")
    End Sub
    Private Sub LoadSrvName()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select SName From TblServices Group By SName", con_off)
        da.Fill(ds, "A")
        Dim R As DataRow = ds.Tables("A").NewRow
        R("SName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        FrmAddServices.CboName.DataSource = ds.Tables("A")
        FrmAddServices.CboName.DisplayMember = "SName"
        'LoadSrvUnit()
    End Sub
    Private Sub DgvMoney()
        If x_VrInPoint = True Then

            SDgv.Columns(6).DefaultCellStyle.Format = "N2"
            SDgv.Columns(7).DefaultCellStyle.Format = "N2"
            SDgv.Columns(8).DefaultCellStyle.Format = "N2"
        Else
            SDgv.Columns(6).DefaultCellStyle.Format = "N0"
            SDgv.Columns(7).DefaultCellStyle.Format = "N0"
            SDgv.Columns(8).DefaultCellStyle.Format = "N0"
        End If
    End Sub

    Public Sub LoadSaleSetting()
        CtrlAdd()
        DgvMoney()
        If Intr_Condi = True Then
            If P_s_Sale = 0 Then
                txtBarCode.Enabled = False
                MsgBox("Not Allowed!")
            Else
                txtBarCode.Enabled = True
            End If
        End If
        LoadQtyChk()
        LoadSrvName()
        SDgv.Columns(10).Visible = False
        Dgv_Upper.Columns(10).Visible = False

        'If St_SaleInDis = 0 Then
        txtItDiscount.Visible = is_SaleInDis
        If txtItDiscount.Visible = False Then
            txtItDiscount.Enabled = False
        End If
        SDgv.Columns(7).Visible = is_SaleInDis
        Dgv_Upper.Columns(7).Visible = is_SaleInDis
        'Else
        '    txtItDiscount.Visible = True
        '    SDgv.Columns(7).Visible = True
        '    Dgv_Upper.Columns(7).Visible = True
        'End If

        If is_ExpiredUsed = True Then
            SDgv.Columns(4).Visible = True
            Dgv_Upper.Columns(4).Visible = True
            cboExpDate.Visible = True
            Dgv_Upper.Columns(4).HeaderText = "Expired Date"
        ElseIf is_ImeiUsed = True Then

            SDgv.Columns(4).Visible = True
            Dgv_Upper.Columns(4).Visible = True
            Dgv_Upper.Columns(4).HeaderText = "IMEI"
            cboExpDate.Visible = True

        Else
            SDgv.Columns(4).Visible = False
            Dgv_Upper.Columns(4).Visible = False
            cboExpDate.Visible = False
        End If
        Dim StNameClmW As Integer = SDgv.Columns(2).Width - 1

        txtStName.Width = StNameClmW
        txtQty.Location = New Point(txtStName.Location.X + StNameClmW + 1, 147)
        cboExpDate.Location = New Point(txtQty.Location.X + txtQty.Width + 1, 147)
        If is_ExpiredUsed = True Or is_ImeiUsed = True Then
            cboSlaeType.Location = New Point(cboExpDate.Location.X + cboExpDate.Width + 1, 147)
        Else
            cboSlaeType.Location = New Point(txtQty.Location.X + txtQty.Width + 1, 147)
        End If
        tx_Price.Location = New Point(cboSlaeType.Location.X + cboSlaeType.Width + 1, 147)
        txtItDiscount.Location = New Point(tx_Price.Location.X + tx_Price.Width + 1, 147)

        'DoOther = False
        DgvEdit = False
        DoDisEnter = False
        UCSaleOut.U.lblExRate.Text = CStr(Currency_Rate) & " Ks"
        ToolTpLoad()

        If dt_Src.Columns.Count = 0 Then
            dt_Src.Columns.AddRange(New DataColumn() {
          New DataColumn("No", GetType(Integer)),
          New DataColumn("StockName", GetType(String)),
          New DataColumn("dQty", GetType(String)),
          New DataColumn("BCode", GetType(String)),
          New DataColumn("Catg", GetType(String)),
          New DataColumn("Discount", GetType(Double)), '% သာထည့်ရန်
          New DataColumn("DpyPrice", GetType(Double)),
          New DataColumn("Total", GetType(Double)),
          New DataColumn("duPriceName", GetType(String)), 'ကဒ်ဈေး
          New DataColumn("uFormula", GetType(String)),
          New DataColumn("Store", GetType(String)),
          New DataColumn("SaleType", GetType(String)),
          New DataColumn("Services", GetType(String)),
          New DataColumn("CrStd", GetType(String)),
          New DataColumn("pUName", GetType(String)),
          New DataColumn("sUName", GetType(String)),
          New DataColumn("pQty", GetType(Double)),
          New DataColumn("sQty", GetType(Double)),
          New DataColumn("oPrice", GetType(Double)),
          New DataColumn("SaveSuName", GetType(String)),
          New DataColumn("SaveSuQtyFList", GetType(String)),
          New DataColumn("SaveSuQty", GetType(String)),
          New DataColumn("ExpDate", GetType(String)),
          New DataColumn("ChkCgPrice", GetType(Double)),
          New DataColumn("SubCatg", GetType(String)),
          New DataColumn("BrdnName", GetType(String)),
          New DataColumn("isConsign", GetType(Integer)),
          New DataColumn("TaxRate", GetType(Double)),
             New DataColumn("isFOC", GetType(Integer))
        })
        End If
        dt_Src.Rows.Clear()

        If dt_TSUPrice.Columns.Count = 0 Then
            dt_TSUPrice.Columns.AddRange(New DataColumn() {
          New DataColumn("SUnit", GetType(String)),
          New DataColumn("Stype", GetType(String)),
          New DataColumn("CrStd", GetType(Integer)),
           New DataColumn("Discount", GetType(Double)),
          New DataColumn("Amt", GetType(Double)),
             New DataColumn("SuQty", GetType(String)),
           New DataColumn("StockName", GetType(String)),
           New DataColumn("Barcode", GetType(String)),
           New DataColumn("Catg", GetType(String)),
           New DataColumn("UName", GetType(String)),
             New DataColumn("SuQtyOne", GetType(Double)),
             New DataColumn("SuList", GetType(String)),
              New DataColumn("SaveSunit", GetType(String))
           })
        End If
        dt_TSUPrice.Rows.Clear()
        LoadSP()
        Panel3.Visible = False
        txtBcodeEnt.Text = ""
        gImei = 0
        gExp = 0
        StkQty = 0
        isCong = 0
        SDgv.Rows.Clear()

        Cbo_SType.SelectedIndex = 0
        txtClrs_2()
        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("စာရင်းအား ပြင်ရန်", Nothing, New EventHandler(AddressOf Edit_))
        MenuStrip1.Items.Add("စာရင်းအား ဖျက်ရန်", Nothing, New EventHandler(AddressOf DeleteStock))
        MenuStrip1.Hide()

        Btn_New.BackgroundImage = My.Resources.add_customer ' img_Sale_C
        CustID = 0
        CustName = ""
        lbl_CustomerName.Text = ""
        sl_SubCatg = ""
        sl_BrdnName = ""

        'If is_Delivery = 1 Then
        Dim bTable As DataTable = Get_DeliOff()
        Dim R As DataRow = bTable.NewRow
        R("DName") = ""
        bTable.Rows.InsertAt(R, 0)
        FrmDeliSale.cboDeli.DataSource = bTable
        FrmDeliSale.cboDeli.DisplayMember = "DName"
        'End If

    End Sub
    Public Sub CtrlAdd()
        AddCtrlStd = True
        Cbo_SType = Me.cboSlaeType
        tx_Total = Me.txtTotal
        tx_ExpDate = Me.txtExpDate
        tx_ExpQty = Me.txtExpQty

        chk_EditItem = Me.chkEditItem
        SDgv = Me.SaleDgv
        Dgv_Upper = Me.DgvUpper
        tx_Price = Me.txtPrice
        lbl_UShow = Me.lblUShow
        lbl_SaleInfo = Me.lblSaleInfo
        lbl_CustomerName = Me.lblCustomerName
        lbl_Qty = Me.lblTotalQty
        Btn_New = Me.BtnNew

        AddHandler Cbo_SType.TabIndexChanged, AddressOf cboSlaeType_TabIndexChanged
        AddHandler Cbo_SType.DropDownClosed, AddressOf cboSlaeType_DropDownClosed
        AddHandler tx_Price.KeyDown, AddressOf txtPrice_KeyDown
        AddHandler SDgv.MouseClick, AddressOf DataGridView1_MouseClick
        AddHandler chk_EditItem.CheckedChanged, AddressOf chkEditItem_CheckedChanged
    End Sub
    Public Sub CtrlRemove()
        AddCtrlStd = False
        RemoveHandler Cbo_SType.TabIndexChanged, AddressOf cboSlaeType_TabIndexChanged
        RemoveHandler Cbo_SType.DropDownClosed, AddressOf cboSlaeType_DropDownClosed
        RemoveHandler tx_Price.KeyDown, AddressOf txtPrice_KeyDown
        RemoveHandler SDgv.MouseClick, AddressOf DataGridView1_MouseClick
        RemoveHandler chk_EditItem.CheckedChanged, AddressOf chkEditItem_CheckedChanged
        Cbo_SType.Controls.Clear()
        tx_Total.Controls.Clear()
        tx_ExpDate.Controls.Clear()
        tx_ExpQty.Controls.Clear()
        chk_EditItem.Controls.Clear()

        SDgv.Controls.Clear()
        tx_Price.Controls.Clear()
        lbl_UShow.Controls.Clear()
        lbl_SaleInfo.Controls.Clear()
    End Sub
    Private Sub UCSale_Load(sender As Object, e As EventArgs) Handles Me.Load
        DgvDesign2(SaleDgv)
        DgvDesign(DgvUpper)
    End Sub

    Private Sub DeleteStock()
        MenuStrip1.Hide()
        Try
            If SDgv.CurrentRow.Cells(1).Value.ToString = "" And SDgv.CurrentRow.Cells(2).Value.ToString = "" Then
                MsgBox("Can't Delete!")
                Exit Sub
            End If
            Dim d2 As Integer = MessageBox.Show("You want to Delete Stock?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim Dr() As DataRow
                If SDgv.CurrentRow.Cells(1).Value.ToString <> "" Then
                    Dr = dt_Src.Select("Bcode = '" & SDgv.CurrentRow.Cells(1).Value.ToString & "'")
                    For i As Integer = 0 To Dr.Length - 1
                        If Dr(i).Item("Bcode") = SDgv.CurrentRow.Cells(1).Value.ToString Then
                            dt_Src.Rows.Remove(Dr(i))
                            Exit For
                        End If
                    Next
                Else
                    Dr = dt_Src.Select("StockName = '" & SDgv.CurrentRow.Cells(2).Value.ToString & "'")
                    For i As Integer = 0 To Dr.Length - 1
                        If Dr(i).Item("StockName") = SDgv.CurrentRow.Cells(2).Value.ToString Then
                            dt_Src.Rows.Remove(Dr(i))
                            Exit For
                        End If
                    Next
                End If

                dt_Src.AcceptChanges()
                AddingToDgv()
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub MenuStrip1_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip1.MouseLeave
        MenuStrip1.Hide()
    End Sub
    Private Sub MenuStrip1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip1.Paint
        Form_Gradient(Me.MenuStrip1, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub DataGridView1_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) 'Handles DataGridView1.MouseClick
        Try
            If SDgv.Rows.Count > 0 Then
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = SDgv.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = SDgv.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = SDgv.HitTest(e.X, e.Y)
                    If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                        MenuStrip1.Location = New Point(e.X, e.Y + 140)
                        MenuStrip1.Show()
                    End If
                End If
            End If
            '     End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub txtBarCode_MouseDown(sender As Object, e As KeyEventArgs) Handles txtBarCode.KeyDown
        Select Case e.KeyData
            Case Keys.Down
                If Panel3.Visible = True And DataGridView2.RowCount > 1 Then
                    DataGridView2.Focus()
                    DataGridView2.Rows(0).Selected = True
                End If

            Case Keys.F12 ' And Keys.Control
                If Intr_Condi = True Then
                    With FrmSerchStockItem
                        .lblAll.Visible = True
                        .lblF1.Visible = True
                    End With
                Else
                    With FrmSerchStockItem
                        .lblAll.Visible = False
                        .lblF1.Visible = False
                    End With
                End If
                With FrmSerchStockItem
                    .StName = LoginStore
                    .ShowDialog()
                    txtBarCode.Text = .SelectBCode
                End With

            Case Keys.F3
                Action_Sale(Keys.F3)
            Case Keys.F2
                Action_Sale(Keys.F2)
            Case Keys.F1
                Action_Sale(Keys.F1)
            Case Keys.F6
                If is_Delivery Then Action_Sale(Keys.F6)
            Case Keys.F7
                Action_Sale(Keys.F7)
            Case Keys.Enter
                If LoginStore = "" Then
                    MsgBox("Select Store!")
                    Exit Sub
                End If
                Panel3.Visible = False
                BCodeKeyDown()

            Case Keys.F8
                Action_Sale(Keys.F8)
            Case Keys.F9
                Action_Sale(Keys.F9)
            Case Keys.F11
                FrmSaleDiscount.ShowDialog()

            Case Keys.F10
                Action_Sale(Keys.F10)
            Case Keys.F5
                If chk_EditItem.Checked = False Then
                    chk_EditItem.Checked = True
                Else
                    chk_EditItem.Checked = False
                End If
            Case Keys.F4
                FrmAddServices.ShowDialog()
        End Select

    End Sub
    Public Sub Action_Sale(ByVal k As Keys)
        Select Case k
            Case Keys.F1
                Dim d2 As Integer = MessageBox.Show("အရောင်းစာရင်းသွင်းမည်, Without Print Press(Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                If d2 = 6 Then
                    Dim CashTp As String = "CASH"
                    'Dim ch_ As Double = ChangeNumber(tx_Total.Text)
                    SaveToPurchase(False, CashTp, "", "", Sale_NetTotal_, 0, 0)
                End If
            Case Keys.F2
                Dim v_Change As String = ""
                Dim V_Cash As String = ""
                Dim SP_Chk As Boolean = False
                Dim d2 As Integer = MessageBox.Show("အရောင်းစာရင်းသွင်းမည်, With Print Press(Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                If d2 = 6 Then
                    Dim CashTp As String = "CASH"
                    If x_VrInChange = True Then
                        With FrmSaleVrChangeTax
                            .txtTotal.Text = Sale_NetTotal_
                            .txtCash.Text = Sale_NetTotal_
                            .ShowDialog()
                            v_Change = Tpc(ChangeNumber(.txtChange.Text))
                            V_Cash = Tpc(ChangeNumber(.txtCash.Text))
                            If .SaleDone = False Then Exit Sub
                            SP_Chk = True
                        End With
                    End If
                    '  Dim ch_ As Double = ChangeNumber(tx_Total.Text)
                    SaveToPurchase(True, CashTp, v_Change, V_Cash, Sale_NetTotal_, 0, 0)
                End If
            Case Keys.F3 And Keys.Control
                If Intr_Condi = True Then
                    With FrmSerchStockItem
                        .lblAll.Visible = True
                        .lblF1.Visible = True
                    End With
                Else
                    With FrmSerchStockItem
                        .lblAll.Visible = False
                        .lblF1.Visible = False
                    End With
                End If

                With FrmSerchStockItem
                    .StName = LoginStore
                    .ShowDialog()
                    txtBarCode.Text = .SelectBCode
                End With
            Case Keys.F3
                Dim v_Change As String = ""
                Dim V_Cash As String = ""
                Dim SP_Chk As Boolean = False
                Dim d2 As Integer = MessageBox.Show("အရောင်းစာရင်းသွင်းမည်, With Print Press(Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                If d2 = 6 Then
                    Dim CashTp As String = "CASH"
                    If x_VrInChange = True Then
                        With FrmSaleVrChangeTax
                            .txtTotal.Text = Sale_NetTotal_
                            '                            FOC နဲ့ Tax ကိုထည့်ထားတယ်
                            'vou နဲ့ refund  ပိုင်းပြင်ရမယ်
                            'Sale မှာ total amountပြောင်ထား - error က ဒီဟတွေ
                            .txtCash.Text = Sale_NetTotal_ ' tx_Total.Text
                            .ShowDialog()
                            v_Change = Tpc(ChangeNumber(.txtChange.Text))
                            V_Cash = Tpc(ChangeNumber(.txtCash.Text))
                            If .SaleDone = False Then Exit Sub
                            SP_Chk = True
                        End With
                    End If
                    '  Dim ch_ As Double = ChangeNumber(tx_Total.Text)
                    SaveToPurchase(False, CashTp, v_Change, V_Cash, Sale_NetTotal_, 0, 0)
                End If

            Case Keys.F4
                FrmAddServices.ShowDialog()
            Case Keys.F6
                If is_Delivery Then
                    If Intr_Condi = True Then
                        If CustID = 0 Then
                            Btn_New.BackgroundImage = My.Resources.add_customer ' img_Sale_C
                            CustID = 0
                            CustName = ""
                            lbl_CustomerName.Text = ""
                            FrmCustomerList.ShowDialog()
                            If CustID <> 0 Then
                                lbl_CustomerName.Text = CustName
                                Btn_New.BackgroundImage = My.Resources.added_customer ' img_Sale_CAdd
                            Else
                                MsgBox("Select Customer!")
                                Exit Sub
                            End If
                        End If
                        DeliSale()
                    Else
                        MsgBox("Deli Setting ပိတ်ထားသည်။")
                    End If
                Else
                    MsgBox("Offline အရောင်းတွင် အကြွေးဖြင့်ရောင်းမရပါ")
                End If
            Case Keys.F7
                CustSale()
            Case Keys.F8
                If Intr_Condi = True Then
                    Dim CName As String = ""
                    If CustID <> 0 Then
                        Dim ds As New DataSet
                        Dim da As SQLiteDataAdapter
                        da = New SQLiteDataAdapter("Select CName From TblCProfile Where AID = '" & CustID & "' LIMIT 1", con_off)
                        da.Fill(ds, "E")
                        If ds.Tables("E").Rows.Count > 0 Then
                            CName = ds.Tables("E").Rows(0).Item("CName").ToString
                        End If
                    Else
                        If CName = "" Then
                            Dim d2 As Integer = MessageBox.Show("ဖေါက်သည်အမည် ထည့်မည်။", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                            If d2 = 6 Then
                                With FrmSaleSdraftCName
                                    .ShowDialog()
                                    CName = .txtSearch.Text
                                End With
                            End If
                        End If
                    End If
                    SaveDraft(CName, 0, ChangeNumber(CustID))
                Else
                    MsgBox("Offline အရောင်းတွင် အော်ဒါကောက်မရပါ")
                End If

            Case Keys.F9
                If Intr_Condi = True Then
                    Dim CName As String = ""
                    If CustID <> 0 Then
                        Dim ds As New DataSet
                        Dim da As SQLiteDataAdapter
                        da = New SQLiteDataAdapter("Select CName From TblCProfile Where AID = '" & CustID & "' LIMIT 1", con_off)
                        da.Fill(ds, "E")
                        If ds.Tables("E").Rows.Count > 0 Then
                            CName = ds.Tables("E").Rows(0).Item("CName").ToString
                        End If
                    Else
                        Btn_New.BackgroundImage = My.Resources.add_customer ' img_Sale_C
                        CustID = 0
                        CustName = ""
                        lbl_CustomerName.Text = ""
                        FrmCustomerList.ShowDialog()
                        If CustID <> 0 Then
                            lbl_CustomerName.Text = CustName
                            Btn_New.BackgroundImage = My.Resources.added_customer 'img_Sale_CAdd
                            CName = GetID_to_String_off("Select CName From TblCProfile Where AID = '" & CustID & "' LIMIT 1")
                        Else
                            MsgBox("ဝယ်သူမရွေးချယ်ထားပါ။")
                            Exit Sub
                        End If
                    End If
                    SaveDraft(CName, 1, ChangeNumber(CustID))
                Else
                    MsgBox("Offline အရောင်းတွင် အော်ဒါကောက်မရပါ")
                End If
            Case Keys.F10
                Dim BName As String = ""
                With FrmSetBankAcc
                    .txtTotal.Text = Sale_NetTotal_ ' tx_Total.Text
                    .ShowDialog()
                    If .SaleDone = False Then Exit Sub
                    BName = .cboBankAcc.Text
                    Dim CAmt As Double = ChangeNumber(.txtCash.Text)
                    Dim BAmt As Double = ChangeNumber(.txtBankAmt.Text)
                    Dim V_Cash As String = Tpc(ChangeNumber(.txtCash.Text))
                    SaveToPurchase(.chkPrint.Checked, BName, "", V_Cash, CAmt, BAmt, 0)

                End With
            Case Keys.F11

            Case Keys.F12
                If Intr_Condi = True Then
                    With FrmSerchStockItem
                        .lblAll.Visible = True
                        .lblF1.Visible = True
                    End With
                Else
                    With FrmSerchStockItem
                        .lblAll.Visible = False
                        .lblF1.Visible = False
                    End With
                End If
                With FrmSerchStockItem
                    .StName = LoginStore
                    .ShowDialog()
                    txtBarCode.Text = .SelectBCode
                End With
        End Select
    End Sub
    Public Sub DeliSale()
        If dt_Src.Rows.Count = 0 Then
            MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
            Exit Sub
        End If
        With FrmDeliSale
            .txtVNo.Text = ""
            .txtFoc.Text = Tp(Sale_Foc_)
            ' .txtSubTotal.Text = Tp(Sale_SubTotal_) ' FrmSaleDiscount.lblSubTotal.Text
            .txtDiscount.Text = Tp(Sale_Dis_) ' FrmSaleDiscount.txtDiscount.Text
            .txtTotal.Text = Tp(Sale_NetTotal_) ' tx_Total.Text
            .txtTax.Text = Tp(Sale_Tax_)

            .txtDisP.Text = "0"
            .txtCash.Text = "0"
            .txtRemain.Text = "0"
            .txtTotalRemain.Text = "0"

            .txtDisP.Text = "0"
            .txtCash.Text = "0"
            .txtRemain.Text = "0"
            .ShowDialog()
        End With
    End Sub
    'Dim strQuery As String = " Where S.Barcode = N'" & txtBarCode.Text & "' and S.Store = N'" & LoginStore & "'"
    'Dim exp As String = "0 as exp,"
    'If is_ExpiredUsed = True Then
    '    exp = "CASE WHEN EXISTS (SELECT 1  FROM TblPurchasePrice AS i  WHERE i.SName = S.Barcode AND i.rKey = S.rKey AND i.Store = S.Store) THEN 1 ELSE 0 END AS exp,"
    'End If
    'Dim ime As String = "0 as imei,"
    'If is_ImeiUsed = True Then
    '    ime = "CASE WHEN EXISTS (SELECT 1 FROM TblStockIMEI AS i WHERE i.Barcode = S.Barcode AND i.rKey = S.rKey AND i.Store = S.Store) THEN 1 ELSE 0 END AS imei,"
    'End If
    'Dim MyNewQry As String = "SELECT  " & exp & ime & "S.Barcode,S.StockName,S.Catg,S.UName,S.sUName,S.CrStd,S.SPrice1, S.SPrice2, S.SPrice3,S.Su2Price1," &
    '    " S.Su2Price2, S.Su2Price3,S.Su3Price1, S.Su3Price2, S.Su3Price3,S.Su4Price1, S.Su4Price2, S.Su4Price3,S.FSPrice1, S.FSPrice2,S.FSPrice3,S.FSu2Price1," &
    '    "S.FSu2Price2, S.FSu2Price3,S.FSu3Price1,S.FSu3Price2,S.FSu3Price3,S.FSu4Price1,S.FSu4Price2,S.FSu4Price3,S.D1,S.D2, S.D3,D.u1Name,D.u2Name," &
    '    " D.u3Name,D.u4Name,D.u1Qty,D.u2Qty, D.u3Qty,D.u4Qty,S.SubCatg,S.BrdnName,S.Qty,S.isConsign FROM TblStock AS S LEFT JOIN TblSaleUnit AS D ON S.sUName = D.sUName" & strQuery
    'Dim da As SqlDataAdapter
    'da = New SqlDataAdapter(MyNewQry, conn)
    'da.Fill(ds, "A")

    Private Sub BCodeKeyDown() 'ByVal pSizeStr As String)
        Try
            Dim sU1Qty As Double = 0
            Dim sU2Qty As Double = 0
            Dim sU3Qty As Double = 0
            Dim sU4Qty As Double = 0

            Dim lblu1 As String = ""
            Dim lblu2 As String = ""
            Dim lblu3 As String = ""
            Dim lblu4 As String = ""

            Dim Q_Sp As Double = 0
            Dim Dis_ As Double = 0

            gImei = 0
            gExp = 0
            StkQty = 0
            isCong = 0
            Dim dt As DataTable
            If Intr_Condi = False Then
                'ဒီ Internet မရတဲ့ အခါမှာ TblPurchasePrice,TblStockIMEI မှာ update လုပ်မယ် ကျန်တဲ့အချိန် မလုပ်ဘူး
                'SF ဝင်ထွက်မှာ last update ကို down မယ် ဒီ TblPurchasePrice,TblStockIMEI Table ၂ ခုပဲ
                ' "INSERT INTO TblPurchasePrice (SName,Qty,Price,Store,rKey,ExpDate)
                'TblStockIMEI (Barcode,Store,IMEI,rKey)
                Dim ds As New DataSet
                ds = New DataSet()
                Dim strQuery As String = " Where S.Barcode = '" & txtBarCode.Text & "' and S.Store = '" & LoginStore & "'"
                Dim exp As String = "0 as exp,"
                If is_ExpiredUsed = True Then
                    exp = "CASE  WHEN EXISTS (SELECT 1  FROM TblPurchasePrice AS i  WHERE i.SName = S.Barcode AND i.Store = S.Store) THEN 1   ELSE 0  END AS exp,"
                    'exp = "CASE WHEN EXISTS (SELECT 1  FROM TblPurchasePrice AS i  WHERE i.SName = S.Barcode AND i.rKey = S.rKey AND i.Store = S.Store) THEN 1 ELSE 0 END AS exp,"
                End If
                Dim ime As String = "0 as imei,"
                If is_ImeiUsed = True Then
                    ime = "CASE  WHEN EXISTS (SELECT 1  FROM TblStockIMEI AS i  WHERE i.Barcode = S.Barcode AND i.Store = S.Store) THEN 1 ELSE 0  END AS imei,"
                    'ime = "CASE WHEN EXISTS (SELECT 1 FROM TblStockIMEI AS i WHERE i.Barcode = S.Barcode AND i.rKey = S.rKey AND i.Store = S.Store) THEN 1 ELSE 0 END AS imei,"
                End If
                'Dim MyNewQry As String = "SELECT  " & exp & ime & "S.Barcode,S.StockName,S.Catg,S.UName,S.sUName,S.CrStd,S.SPrice1, S.SPrice2, S.SPrice3,S.Su2Price1," &
                '    " S.Su2Price2, S.Su2Price3,S.Su3Price1, S.Su3Price2, S.Su3Price3,S.Su4Price1, S.Su4Price2, S.Su4Price3,S.FSPrice1, S.FSPrice2,S.FSPrice3,S.FSu2Price1," &
                '    "S.FSu2Price2, S.FSu2Price3,S.FSu3Price1,S.FSu3Price2,S.FSu3Price3,S.FSu4Price1,S.FSu4Price2,S.FSu4Price3,S.D1,S.D2, S.D3,D.u1Name,D.u2Name," &
                '    " D.u3Name,D.u4Name,D.u1Qty,D.u2Qty, D.u3Qty,D.u4Qty,S.SubCatg,S.BrdnName,S.Qty,S.isConsign FROM TblStock AS S LEFT JOIN TblSaleUnit AS D ON S.sUName = D.sUName" & strQuery

                Dim n_ As String = "SELECT " & exp & ime & "S.Barcode,S.StockName,S.Catg,S.UName,S.sUName,S.CrStd,S.SPrice1,
S.SPrice2, S.SPrice3,S.Su2Price1, S.Su2Price2, S.Su2Price3,S.Su3Price1, S.Su3Price2, S.Su3Price3,S.Su4Price1, S.Su4Price2,
S.Su4Price3,S.FSPrice1, S.FSPrice2, S.FSPrice3,S.FSu2Price1, S.FSu2Price2, 
S.FSu2Price3,S.FSu3Price1, S.FSu3Price2, S.FSu3Price3,S.FSu4Price1, S.FSu4Price2, S.FSu4Price3,S.D1, S.D2, S.D3, D.u1Name, D.u2Name, 
D.u3Name, D.u4Name,D.u1Qty, D.u2Qty, D.u3Qty, D.u4Qty,S.SubCatg,S.BrdnName,S.Qty,S.isConsign FROM TblStock AS S
LEFT JOIN TblSaleUnit AS D   ON S.sUName = D.sUName " & strQuery & ";"
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter(n_, con_off)
                da.Fill(ds, "A")
                dt = ds.Tables("A")
            Else
                'dt = Api_DtTable("http://" & ApiUrl & "/api/Sale/BarCode_KeyDown/" & DbName & "/" & txtBarCode.Text & "/" & LoginStore & "/" & is_ExpiredUsed & "/" & is_ImeiUsed & "/" & RegKey)

                Dim jsonObject As New JObject()
                jsonObject("RegKey") = RegKey
                jsonObject("BCode") = txtBarCode.Text
                jsonObject("LoginStore") = LoginStore
                jsonObject("is_ExpiredUsed") = is_ExpiredUsed
                jsonObject("is_ImeiUsed") = is_ImeiUsed
                Dim jsonToSend As String = jsonObject.ToString()
                'Dim dt As DataTable
                Dim api As ApiResult = PostJsonToApi_DT("Sale/BarCode_KeyDown_2", jsonToSend)
                If api.Success Then
                    dt = api.Table
                Else
                    MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                    Exit Sub
                End If

            End If
            dt_TSUPrice.Rows.Clear()
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                With dt.Rows(0)
                    gImei = .Item("imei")
                    gExp = .Item("exp")
                    StkQty = .Item("Qty")
                    isCong = .Item("isConsign")
                    txtBcodeEnt.Text = .Item("Barcode").ToString
                    txtStName.Text = .Item("StockName").ToString
                    sl_SubCatg = .Item("SubCatg").ToString
                    sl_BrdnName = .Item("BrdnName").ToString
                    StockCur_Std = .Item("CrStd")
                    sU1Qty = ChangeNumber(.Item("u1Qty").ToString)
                    sU2Qty = ChangeNumber(.Item("u2Qty").ToString)
                    txtU2QtyChk.Text = sU2Qty
                    sU3Qty = ChangeNumber(.Item("u3Qty").ToString)
                    sU4Qty = ChangeNumber(.Item("u4Qty").ToString)
                    Dim SuQty As String = sU1Qty & "¢" & sU2Qty & "¢" & sU3Qty & "¢" & sU4Qty
                    lblu1 = .Item("u1Name").ToString
                    lblu2 = .Item("u2Name").ToString
                    lblu3 = .Item("u3Name").ToString
                    lblu4 = .Item("u4Name").ToString
                    Dim SuList As String = lblu1 & "¢" & lblu2 & "¢" & lblu3 & "¢" & lblu4
                    '   'SUnit,Stype,CrStd,Discount,Amt,StockName,Barcode,Catg,UName
                    If lblu1 <> "" Then
                        If StockCur_Std = 1 And Std_Currency <> "" Then
                            dt_TSUPrice.Rows.Add(New Object() {lblu1, "လက်လီ", 1, ChangeNumber(.Item("D1").ToString), .Item("FSPrice1") * Currency_Rate, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 1, SuList, .Item("sUName")})
                            dt_TSUPrice.Rows.Add(New Object() {lblu1, "လက်ကား ၁", 1, ChangeNumber(.Item("D2").ToString), .Item("FSPrice2") * Currency_Rate, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 1, SuList, .Item("sUName")})
                            dt_TSUPrice.Rows.Add(New Object() {lblu1, "လက်ကား ၂", 1, ChangeNumber(.Item("D3").ToString), .Item("FSPrice3") * Currency_Rate, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 1, SuList, .Item("sUName")})
                            dt_TSUPrice.Rows.Add(New Object() {lblu1, "လက်ဆောင်", 1, 0, 0, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 1, SuList, .Item("sUName")})
                            '"လက်ဆောင်"
                        Else
                            dt_TSUPrice.Rows.Add(New Object() {lblu1, "လက်လီ", 0, ChangeNumber(.Item("D1").ToString), .Item("SPrice1"), SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 1, SuList, .Item("sUName")})
                            dt_TSUPrice.Rows.Add(New Object() {lblu1, "လက်ကား ၁", 0, ChangeNumber(.Item("D2").ToString), .Item("SPrice2"), SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 1, SuList, .Item("sUName")})
                            dt_TSUPrice.Rows.Add(New Object() {lblu1, "လက်ကား ၂", 0, ChangeNumber(.Item("D3").ToString), .Item("SPrice3"), SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 1, SuList, .Item("sUName")})
                            dt_TSUPrice.Rows.Add(New Object() {lblu1, "လက်ဆောင်", 0, 0, 0, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 1, SuList, .Item("sUName")})
                        End If
                    End If
                    If lblu2 <> "" Then
                        If StockCur_Std = 1 And Std_Currency <> "" Then
                            dt_TSUPrice.Rows.Add(New Object() {lblu2, "လက်လီ", 1, ChangeNumber(.Item("D1").ToString), .Item("FSu2Price1") * Currency_Rate, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 2, SuList, .Item("sUName")})
                            dt_TSUPrice.Rows.Add(New Object() {lblu2, "လက်ကား ၁", 1, ChangeNumber(.Item("D2").ToString), .Item("FSu2Price2") * Currency_Rate, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 2, SuList, .Item("sUName")})
                            dt_TSUPrice.Rows.Add(New Object() {lblu2, "လက်ကား ၂", 1, ChangeNumber(.Item("D3").ToString), .Item("FSu2Price3") * Currency_Rate, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 2, SuList, .Item("sUName")})
                            dt_TSUPrice.Rows.Add(New Object() {lblu2, "လက်ဆောင်", 1, 0, 0, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 2, SuList, .Item("sUName")})
                        Else
                            dt_TSUPrice.Rows.Add(New Object() {lblu2, "လက်လီ", 0, ChangeNumber(.Item("D1").ToString), .Item("Su2Price1"), SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 2, SuList, .Item("sUName")})
                            dt_TSUPrice.Rows.Add(New Object() {lblu2, "လက်ကား ၁", 0, ChangeNumber(.Item("D2").ToString), .Item("Su2Price2"), SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 2, SuList, .Item("sUName")})
                            dt_TSUPrice.Rows.Add(New Object() {lblu2, "လက်ကား ၂", 0, ChangeNumber(.Item("D3").ToString), .Item("Su2Price3"), SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 2, SuList, .Item("sUName")})
                            dt_TSUPrice.Rows.Add(New Object() {lblu2, "လက်ဆောင်", 0, 0, 0, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 2, SuList, .Item("sUName")})
                        End If
                    End If
                    If lblu3 <> "" Then
                        If StockCur_Std = 1 And Std_Currency <> "" Then
                            dt_TSUPrice.Rows.Add(New Object() {lblu3, "လက်လီ", 1, ChangeNumber(.Item("D1").ToString), .Item("FSu3Price1") * Currency_Rate, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 3, SuList, .Item("sUName")})
                            dt_TSUPrice.Rows.Add(New Object() {lblu3, "လက်ကား ၁", 1, ChangeNumber(.Item("D2").ToString), .Item("FSu3Price2") * Currency_Rate, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 3, SuList, .Item("sUName")})
                            dt_TSUPrice.Rows.Add(New Object() {lblu3, "လက်ကား ၂", 1, ChangeNumber(.Item("D3").ToString), .Item("FSu3Price3") * Currency_Rate, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 3, SuList, .Item("sUName")})
                            dt_TSUPrice.Rows.Add(New Object() {lblu3, "လက်ဆောင်", 1, 0, 0, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 3, SuList, .Item("sUName")})
                        Else
                            dt_TSUPrice.Rows.Add(New Object() {lblu3, "လက်လီ", 0, ChangeNumber(.Item("D1").ToString), .Item("Su3Price1"), SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 3, SuList, .Item("sUName")})
                            dt_TSUPrice.Rows.Add(New Object() {lblu3, "လက်ကား ၁", 0, ChangeNumber(.Item("D2").ToString), .Item("Su3Price2"), SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 3, SuList, .Item("sUName")})
                            dt_TSUPrice.Rows.Add(New Object() {lblu3, "လက်ကား ၂", 0, ChangeNumber(.Item("D3").ToString), .Item("Su3Price3"), SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 3, SuList, .Item("sUName")})
                            dt_TSUPrice.Rows.Add(New Object() {lblu3, "လက်ဆောင်", 0, 0, 0, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 3, SuList, .Item("sUName")})
                        End If
                    End If
                    If lblu4 <> "" Then
                        If StockCur_Std = 1 And Std_Currency <> "" Then
                            dt_TSUPrice.Rows.Add(New Object() {lblu4, "လက်လီ", 1, ChangeNumber(.Item("D1").ToString), .Item("FSu4Price1") * Currency_Rate, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 4, SuList, .Item("sUName")})
                            dt_TSUPrice.Rows.Add(New Object() {lblu4, "လက်ကား ၁", 1, ChangeNumber(.Item("D2").ToString), .Item("FSu4Price2") * Currency_Rate, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 4, SuList, .Item("sUName")})
                            dt_TSUPrice.Rows.Add(New Object() {lblu4, "လက်ကား ၂", 1, ChangeNumber(.Item("D3").ToString), .Item("FSu4Price3") * Currency_Rate, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 4, SuList, .Item("sUName")})
                            dt_TSUPrice.Rows.Add(New Object() {lblu4, "လက်ဆောင်", 1, 0, 0, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 4, SuList, .Item("sUName")})
                        Else
                            dt_TSUPrice.Rows.Add(New Object() {lblu4, "လက်လီ", 0, ChangeNumber(.Item("D1").ToString), .Item("Su4Price1"), SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 4, SuList, .Item("sUName")})
                            dt_TSUPrice.Rows.Add(New Object() {lblu4, "လက်ကား ၁", 0, ChangeNumber(.Item("D2").ToString), .Item("Su4Price2"), SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 4, SuList, .Item("sUName")})
                            dt_TSUPrice.Rows.Add(New Object() {lblu4, "လက်ကား ၂", 0, ChangeNumber(.Item("D3").ToString), .Item("Su4Price3"), SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 4, SuList, .Item("sUName")})
                            dt_TSUPrice.Rows.Add(New Object() {lblu4, "လက်ဆောင်", 0, 0, 0, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 4, SuList, .Item("sUName")})
                        End If
                    End If
                    If Cbo_SType.Text = "လက်ဆောင်" Then
                        Q_Sp = .Item("SPrice1")
                        Dis_ = 0
                        If StockCur_Std = 1 Then
                            If Std_Currency <> "" Then
                                Q_Sp = .Item("FSPrice1") * Currency_Rate
                            End If
                        End If
                    Else
                        Select Case Cbo_SType.Text
                            Case "လက်လီ"
                                Q_Sp = .Item("SPrice1")
                                Dis_ = ChangeNumber(.Item("D1").ToString)
                                If StockCur_Std = 1 Then
                                    If Std_Currency <> "" Then
                                        Q_Sp = .Item("FSPrice1") * Currency_Rate
                                    End If
                                End If
                            Case "လက်ကား ၁"
                                Q_Sp = .Item("SPrice2")
                                Dis_ = ChangeNumber(.Item("D2").ToString)
                                If StockCur_Std = 1 Then
                                    If Std_Currency <> "" Then
                                        Q_Sp = .Item("FSPrice2") * Currency_Rate
                                    End If
                                End If
                            Case "လက်ကား ၂"
                                Q_Sp = .Item("SPrice3")
                                Dis_ = ChangeNumber(.Item("D3").ToString)
                                If StockCur_Std = 1 Then
                                    If Std_Currency <> "" Then
                                        Q_Sp = .Item("FSPrice3") * Currency_Rate
                                    End If
                                End If
                        End Select
                    End If
                End With
            Else
                txtBcodeEnt.Text = ""
                CkDownToSqLite()
                txtBarCode.Focus()
                Exit Sub
            End If
            txtItDiscount.Text = Dis_
            tx_Price.Text = Q_Sp
            txtoPrice.Text = Q_Sp
            If sU2Qty > 0 Then
                txtQty.Enabled = False
                cboExpDate.DataSource = Nothing
                With FrmSalePacking
                    .lbl1Unit.Text = lblu1
                    .lbl2Unit.Text = lblu2
                    .lbl3Unit.Text = lblu3
                    .lbl4Unit.Text = lblu4
                    .txt1Unit.Text = "0"
                    .txt2Unit.Text = "0"
                    .txt3Unit.Text = "0"
                    .txt4Unit.Text = "0"
                    If lblu1 <> "" Then
                        .lbl1Unit.Enabled = True
                        .txt1Unit.Enabled = True
                    Else
                        .lbl1Unit.Enabled = False
                        .txt1Unit.Enabled = False
                    End If
                    If lblu2 <> "" Then
                        .lbl2Unit.Enabled = True
                        .txt2Unit.Enabled = True
                    Else
                        .lbl2Unit.Enabled = False
                        .txt2Unit.Enabled = False
                    End If
                    If lblu3 <> "" Then
                        .lbl3Unit.Enabled = True
                        .txt3Unit.Enabled = True
                    Else
                        .lbl3Unit.Enabled = False
                        .txt3Unit.Enabled = False
                    End If
                    If lblu4 <> "" Then
                        .lbl4Unit.Enabled = True
                        .txt4Unit.Enabled = True
                    Else
                        .lbl4Unit.Enabled = False
                        .txt4Unit.Enabled = False
                    End If
                    .cboSuPrice.Enabled = True
                    .cboSuPrice.Items.Clear()
                    .cboSuPrice.Items.Add(lblu1)
                    If lblu2 <> "" Then .cboSuPrice.Items.Add(lblu2)
                    If lblu3 <> "" Then .cboSuPrice.Items.Add(lblu3)
                    If lblu4 <> "" Then .cboSuPrice.Items.Add(lblu4)
                    .cboSuPrice.SelectedIndex = 0
                    'Set Expire Date
                    If sU2Qty > 0 Then
                        .cboExpDate.Enabled = True
                        If gExp > 0 Then Exp_Select_ForPack() '.Item("exp"))
                    Else
                        .cboExpDate.Enabled = False
                    End If
                    'End Expire
                    .ShowDialog()
                    lblUnit1.Text = .txt1Unit.Text
                    lblUnit2.Text = .txt2Unit.Text
                    lblUnit3.Text = .txt3Unit.Text
                    lblUnit4.Text = .txt4Unit.Text
                    lblUShow.Text = .cboSuPrice.Text
                End With
            End If

            If sU2Qty = 0 And txtQty.Enabled = False Then
                txtQty.Text = "1"
                lblUnit1.Text = "1"
                txtQty.Enabled = True
                lblUShow.Text = lblu1
                If (gExp > 0 Or gImei > 0) Then
                    If gExp > 0 Then
                        Exp_Select()
                    Else
                        Imei_Select()
                    End If
                End If
                If txtQty.Enabled = True Then
                    txtQty.Focus()
                    txtQty.SelectAll()
                    Exit Sub
                End If
            Else
                If sU2Qty = 0 And txtQty.Enabled = True Then
                    txtQty.Text = "1"
                    lblUnit1.Text = "1"
                    lblUShow.Text = lblu1
                    txtQty.Focus()
                    txtQty.SelectAll()
                    Exit Sub
                End If
            End If

            Select Case True
                Case tx_Price.Enabled
                    tx_Price.Focus()
                    tx_Price.SelectAll()
                Case txtItDiscount.Enabled 'And txtItDiscount.Visible
                    txtItDiscount.Focus()
                    txtItDiscount.SelectAll()
                Case Else
                    If txtBcodeEnt.Text <> "" And txtBarCode.Text <> "" Then AddToSell()
            End Select
        Catch ex As Exception
            MsgBox("message: " & ex.Message)
        End Try
    End Sub
    Private Sub txtQty_KeyDown(sender As Object, e As KeyEventArgs) Handles txtQty.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                If txtBcodeEnt.Text = "" Then
                    MsgBox("Barcode ထည့်ပြီး Enter နိပ်ပါ။")
                    txtBarCode.Focus()
                    Exit Sub
                End If
                If LoginStore = "" Then
                    MsgBox("Select Store!")
                    Exit Sub
                End If
                cboExpDate.DataSource = Nothing
                'tmpDt_ExpDt.Rows.Clear()
                lblUnit1.Text = txtQty.Text
                Dim u2Qty As Double = ChangeNumber(txtU2QtyChk.Text)
                If u2Qty = 0 Then
                    If (gExp > 0 Or gImei > 0) Then
                        If (gExp > 0) Then
                            Exp_Select()
                        Else
                            Imei_Select()
                        End If
                    End If
                    txtU2QtyChk.Text = ""
                End If
                If cboExpDate.Enabled = True Then
                    Dim isDropDown_ As Boolean = False
                    Try
                        If cboExpDate.Items.Count > 0 Then
                            cboExpDate.Focus()
                            cboExpDate.DroppedDown = True
                            isDropDown_ = True
                        End If
                    Catch ex As Exception

                    End Try
                    If isDropDown_ = False Then
                        'IMEI or  Expired Date မရှိရင်
                        If Cbo_SType.Enabled = True Then
                            Cbo_SType.Focus()
                            Cbo_SType.DroppedDown = True
                        ElseIf tx_Price.Enabled = True Then
                            tx_Price.Focus()
                            tx_Price.SelectAll()
                        ElseIf txtItDiscount.Enabled = True Then
                            txtItDiscount.Focus()
                            txtItDiscount.SelectAll()
                        Else
                            If txtBcodeEnt.Text <> "" And txtBcodeEnt.Text <> "" Then AddToSell()
                        End If
                        '####
                    End If

                ElseIf Cbo_SType.Enabled = True Then
                    Cbo_SType.Focus()
                    Cbo_SType.DroppedDown = True
                ElseIf tx_Price.Enabled = True Then
                    tx_Price.Focus()
                    tx_Price.SelectAll()
                ElseIf txtItDiscount.Enabled = True Then
                    txtItDiscount.Focus()
                    txtItDiscount.SelectAll()
                Else
                    If txtBcodeEnt.Text <> "" And txtBcodeEnt.Text <> "" Then AddToSell()
                End If

        End Select
    End Sub
    Private Sub cboExpDate_DropDownClosed(sender As Object, e As EventArgs) Handles cboExpDate.DropDownClosed
        If is_ExpiredUsed = True Then
            Try
                tx_ExpDate.Text = cboExpDate.Text
                Dim rows As DataRow() = tmpDt_ExpDt.Select("[ExpDate] = '" & cboExpDate.Text & "'")
                If rows.Count > 0 Then
                    tx_ExpQty.Text = CStr(rows(0).Item("Qty"))
                Else
                    tx_ExpQty.Text = ""
                End If
            Catch ex As Exception
                tx_ExpQty.Text = ""
            End Try
        ElseIf is_ImeiUsed = True Then
            If cboExpDate.Text <> "" Then
                txtQty.Text = "1"
            End If
        End If

        If Cbo_SType.Enabled = True Then
            Cbo_SType.Focus()
            Cbo_SType.DroppedDown = True
        ElseIf tx_Price.Enabled = True Then
            tx_Price.Focus()
            tx_Price.SelectAll()
        ElseIf txtItDiscount.Enabled = True Then
            txtItDiscount.Focus()
            txtItDiscount.SelectAll()
        Else
            If txtBcodeEnt.Text <> "" And txtBcodeEnt.Text <> "" Then AddToSell()
        End If
    End Sub
    Private Sub cboSlaeType_DropDownClosed(sender As Object, e As EventArgs) ' Handles cboSlaeType.DropDownClosed
        If tx_Price.Enabled = True Then
            tx_Price.Focus()
            tx_Price.SelectAll()
        ElseIf txtItDiscount.Enabled = True Then
            txtItDiscount.Focus()
            txtItDiscount.SelectAll()
        Else
            If txtBcodeEnt.Text <> "" And txtBcodeEnt.Text <> "" Then AddToSell()
        End If
    End Sub

    Private Sub Exp_Select_ForPack() 'byval isExp As Integer)
        Try
            tx_ExpDate.Text = ""
            tx_ExpQty.Text = ""
            FrmSalePacking.cboExpDate.DataSource = Nothing
            Dim dt As DataTable
            If Intr_Condi = False Then
                Dim MyNew As String = "SELECT  COALESCE(strftime('%d/%m/%Y', S.ExpDate), '') AS expDate,SUM(S.Qty) AS Qty," &
                "MAX(D.sUName) AS sUName,'' AS uSaleUnit FROM TblPurchasePrice AS S LEFT JOIN TblStock AS D " &
                "On S.SName = D.Barcode  AND S.Store = D.Store WHERE  S.SName = '" & txtBcodeEnt.Text & "'  AND S.Store = '" & LoginStore & "'" &
                "GROUP BY S.ExpDate, S.SName;"
                Dim dsExp As DataSet = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter(MyNew, con_off)
                da.Fill(dsExp, "A")
                dt = dsExp.Tables("A")
            Else
                'dt = Api_DtTable("http://" & ApiUrl & "/api/Sale/Exp_Select_ForPack/" & DbName & "/" & txtBcodeEnt.Text & "/" & LoginStore & "/" & RegKey)

                Dim jsonObject As New JObject()
                jsonObject("RegKey") = RegKey
                jsonObject("txtBcodeEnt") = txtBcodeEnt.Text
                jsonObject("LoginStore") = LoginStore
                Dim jsonToSend As String = jsonObject.ToString()
                'Dim dt As DataTable
                Dim api As ApiResult = PostJsonToApi_DT("Sale/Exp_Select_ForPack_2", jsonToSend)
                If api.Success Then
                    dt = api.Table
                Else
                    MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                    Exit Sub
                End If

            End If
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                With FrmSalePacking
                    Dim tmpDt As New DataTable
                    .cboExpDate.DataSource = Nothing
                    tmpDt.Columns.AddRange(New DataColumn() {
                          New DataColumn("ExpDate", GetType(String)),
                          New DataColumn("Qty", GetType(Double)),
                          New DataColumn("uSaleUnit", GetType(String)),
                           New DataColumn("sUName", GetType(String))
                           })
                    'Empty Dt Add
                    Dim R1 As DataRow = tmpDt.NewRow
                    tmpDt.Rows.InsertAt(R1, 0)
                    'End
                    For k As Integer = 0 To dt.Rows.Count - 1
                        Dim R As DataRow = tmpDt.NewRow
                        R("ExpDate") = dt.Rows(k).Item("ExpDate")
                        R("Qty") = dt.Rows(k).Item("Qty")
                        Dim saleQty As Double = ChangeNumber(dt_Src.Compute("Sum(pQty)", " BCode = '" & txtBcodeEnt.Text & "' and Store = '" & LoginStore & "'").ToString)
                        'ဒီနေရာမှာလဲ ပြင်ရန်
                        'Dim str As String = "Select Top(1) D.u1Name,D.u2Name,D.u3Name,D.u4Name,D.u1Qty,D.u2Qty,D.u3Qty,D.u4Qty From TblSaleUnit As D "
                        'Dim strQuery As String = " Where sUName = N'" & s_UName & "'"
                        R("uSaleUnit") = Cal_USaleUnit_Sqlite(dt.Rows(k).Item("Qty") - saleQty, dt.Rows(k).Item("sUName"))
                        R("sUName") = dt.Rows(k).Item("sUName").ToString
                        tmpDt.Rows.InsertAt(R, 0)
                    Next
                    If tmpDt.Rows.Count > 0 Then
                        .cboExpDate.Enabled = True
                        .txtPrQty.Text = tmpDt.Rows(0).Item("Qty")
                        .txtSlQty.Text = tmpDt.Rows(0).Item("uSaleUnit")
                        .dt_Expired = tmpDt
                        .cboExpDate.DataSource = tmpDt
                        .cboExpDate.DisplayMember = "ExpDate"
                        .cboExpDate.SelectedIndex = 0
                        '.ShowDialog()
                    End If
                End With
            End If
        Catch ex As Exception
            MsgBox("message: " & ex.Message)
        End Try
    End Sub

    Private Sub Exp_Select()
        tx_ExpDate.Text = ""
        tx_ExpQty.Text = ""
        'Dim dsExp As New DataSet
        'dsExp = New DataSet()

        'If SrvCloud = "c" Then
        '    Dim da As SQLiteDataAdapter
        '    Dim Ssq As String = "(Select  sUName From TblStock As D Where D.Barcode = S.SName and" &
        '        " D.Store = S.Store LIMIT 1) as sUName,'' as uSaleUnit,"
        '    Dim sq As String = "Select " & Ssq & "S.SName,S.ExpDate,Sum(S.Qty) as Qty From" &
        '        " TblPurchasePrice as S Where S.SName = '" & txtBcodeEnt.Text & "' and Store = '" &
        '        LoginStore & "' and S.ExpDate !='' Group by S.ExpDate,S.SName"
        '    da = New SQLiteDataAdapter(sq, con_off)
        '    da.Fill(dsExp, "A")
        'Else
        '   Dim MyNew As String = "SELECT CONVERT(VARCHAR(10), S.ExpDate, 103) AS expDate,SUM(S.Qty) AS Qty,MAX(D.sUName) AS sUName,'' AS uSaleUnit" &
        '       " From TblPurchasePrice AS S LEFT JOIN TblStock AS D ON S.SName = D.Barcode AND S.Store = D.Store  AND S.rKey = D.rKey " &
        '" Where S.SName = N'" & txtBcodeEnt.Text & "' and S.Store = N'" & LoginStore & "' and S.rKey = '" & RegKey & "' and S.ExpDate IS NOT NULL group by S.expDate,S.SName"
        Dim dt As DataTable
        If Intr_Condi = False Then
            Dim MyNew As String = "SELECT  COALESCE(strftime('%d/%m/%Y', S.ExpDate), '') AS expDate," &
            "SUM(S.Qty) AS Qty,MAX(D.sUName) AS sUName,'' AS uSaleUnit FROM TblPurchasePrice AS S " &
            "Left JOIN TblStock AS D ON S.SName = D.Barcode  AND S.Store = D.Store WHERE  S.SName = '" &
            txtBcodeEnt.Text & "' AND S.Store = '" & LoginStore & "'  AND S.ExpDate IS NOT NULL GROUP BY S.ExpDate, S.SName;"
            Dim dsExp As DataSet = New DataSet()
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter(MyNew, con_off)
            da.Fill(dsExp, "A")
            dt = dsExp.Tables("A")
        Else
            'dt = Api_DtTable("http://" & ApiUrl & "/api/Sale/Exp_Select/" & DbName & "/" & txtBcodeEnt.Text & "/" & LoginStore & "/" & RegKey)

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("txtBcodeEnt") = txtBcodeEnt.Text
            jsonObject("LoginStore") = LoginStore
            Dim jsonToSend As String = jsonObject.ToString()
            'Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Sale/Exp_Select_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
        End If

        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
            cboExpDate.Enabled = True
            tmpDt_ExpDt.Rows.Clear()
            cboExpDate.DataSource = Nothing
            If tmpDt_ExpDt.Columns.Count = 0 Then
                tmpDt_ExpDt.Columns.AddRange(New DataColumn() {
                      New DataColumn("ExpDate", GetType(String)),
                      New DataColumn("Qty", GetType(Double)),
                      New DataColumn("uSaleUnit", GetType(String)),
                       New DataColumn("sUName", GetType(String))
})
            End If
            'Empty Dt Add
            Dim R1 As DataRow = tmpDt_ExpDt.NewRow
            tmpDt_ExpDt.Rows.InsertAt(R1, 0)
            'End
            For k As Integer = 0 To dt.Rows.Count - 1
                Dim R As DataRow = tmpDt_ExpDt.NewRow
                R("ExpDate") = dt.Rows(k).Item("ExpDate")
                R("Qty") = dt.Rows(k).Item("Qty")
                Dim saleQty As Double = ChangeNumber(dt_Src.Compute("Sum(pQty)", " BCode = '" & txtBcodeEnt.Text & "' and Store = '" & LoginStore & "'").ToString)
                R("uSaleUnit") = Cal_USaleUnit_Sqlite(dt.Rows(k).Item("Qty") - saleQty, dt.Rows(k).Item("sUName"))
                R("sUName") = dt.Rows(k).Item("sUName").ToString
                tmpDt_ExpDt.Rows.InsertAt(R, 0)
            Next

            If tmpDt_ExpDt.Rows.Count > 0 Then
                cboExpDate.DataSource = tmpDt_ExpDt
                cboExpDate.DisplayMember = "ExpDate"
                cboExpDate.SelectedIndex = 0
                cboExpDate.DroppedDown = True
            End If
        Else
            cboExpDate.Enabled = False
        End If
        '    End If
    End Sub
    Private Sub Imei_Select()
        Try
            tx_ExpDate.Text = ""
            tx_ExpQty.Text = ""
            Dim CloudArray() As String
            Dim SaledList As New List(Of String)
            Dim Dr() As DataRow = dt_Src.Select("Bcode = '" & txtBcodeEnt.Text & "' and Store = '" & LoginStore & "'")
            For i As Integer = 0 To Dr.Length - 1
                If Dr(i).Item("ExpDate") <> "" Then
                    SaledList.Add(Dr(i)("ExpDate").ToString())
                End If
            Next
            Dim SaledArray() As String = SaledList.ToArray()
            'ရောင်းပြီးစား Table ထဲက Imei တွေ မပါရ လုပ်ရန်ကျန်
            Dim CloudList As New List(Of String)
            Dim dt As DataTable
            If Intr_Condi = False Then
                Dim MyNew As String = "SELECT IMEI AS expDate From TblStockIMEI  Where Barcode = '" & txtBcodeEnt.Text &
                             "' and Store = '" & LoginStore & "'  and IMEI IS NOT NULL"
                Dim dsExp As DataSet = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter(MyNew, con_off)
                da.Fill(dsExp, "A")
                dt = dsExp.Tables("A")
            Else
                'dt = Api_DtTable("http://" & ApiUrl & "/api/Sale/Imei_Select/" & DbName & "/" & txtBcodeEnt.Text & "/" & LoginStore & "/" & RegKey)
                Dim jsonObject As New JObject()
                jsonObject("RegKey") = RegKey
                jsonObject("txtBcodeEnt") = txtBcodeEnt.Text
                jsonObject("LoginStore") = LoginStore
                Dim jsonToSend As String = jsonObject.ToString()
                'Dim dt As DataTable
                Dim api As ApiResult = PostJsonToApi_DT("Sale/Imei_Select_2", jsonToSend)
                If api.Success Then
                    dt = api.Table
                Else
                    MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                    Exit Sub
                End If
            End If

            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                For k As Integer = 0 To dt.Rows.Count - 1
                    CloudList.Add(dt.Rows(k).Item("ExpDate").ToString)
                Next
                CloudArray = CloudList.ToArray()
                cboExpDate.Enabled = True
                cboExpDate.DataSource = Nothing
            Else
                cboExpDate.Enabled = False
            End If
            dt.Rows.Clear()
            Dim substituteArray() As String = CloudArray.Except(SaledArray).ToArray()
            If substituteArray.Length > 0 Then
                For i As Integer = 0 To substituteArray.Length - 1
                    Dim R1 As DataRow = dt.NewRow
                    R1("ExpDate") = substituteArray(i)
                    dt.Rows.InsertAt(R1, 0)
                Next
            End If
            Dim R As DataRow = dt.NewRow
            R("ExpDate") = ""
            dt.Rows.InsertAt(R, 0)
            cboExpDate.DataSource = dt 'tmpDt_ExpDt
            cboExpDate.DisplayMember = "ExpDate"
            cboExpDate.SelectedIndex = 0
            cboExpDate.DroppedDown = True
        Catch ex As Exception
            MsgBox("message: " & ex.Message)
        End Try
    End Sub
    Private Sub txtItDiscount_KeyDown(sender As Object, e As KeyEventArgs) Handles txtItDiscount.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                If txtBcodeEnt.Text = "" Then
                    MsgBox("Barcode ထည့်ပြီး Enter နိပ်ပါ။")
                    txtBarCode.Focus()
                    Exit Sub
                End If
                If LoginStore = "" Then
                    MsgBox("Select Store!")
                    Exit Sub
                End If
                CalAmount()
                If txtBcodeEnt.Text <> "" And txtBcodeEnt.Text <> "" Then AddToSell()
        End Select
    End Sub
    Private Sub txtPrice_KeyDown(sender As Object, e As KeyEventArgs) 'Handles tx_Price.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                If txtBcodeEnt.Text = "" Then
                    'MsgBox("Barcode ထည့်ပြီး Enter နိပ်ပါ။")
                    txtBarCode.Focus()
                    Exit Sub
                End If
                If LoginStore = "" And txtBcodeEnt.Text <> "" Then
                    MsgBox("Select Store!")
                    Exit Sub
                End If
                CalAmount()
                If txtItDiscount.Visible = True Then
                    txtItDiscount.Focus()
                    txtItDiscount.SelectAll()
                Else
                    If txtBcodeEnt.Text <> "" And txtBarCode.Text <> "" Then AddToSell()
                End If
        End Select
    End Sub
    Private Sub CalAmount()
        txtGTotal.Text = ChangeNumber(txtQty.Text) * (ChangeNumber(tx_Price.Text) - ChangeNumber(txtItDiscount.Text))
    End Sub
    Private Sub txtClrs_2()
        FrmSaleDiscount.txtDiscount.Text = "0"
        FrmSaleDiscount.txtDisP.Text = "0"

        Sale_SubTotal_ = 0
        Sale_NetTotal_ = 0
        Sale_tQty = 0
        Sale_Dis_ = 0
        Sale_Tax_ = 0
        Sale_Foc_ = 0
    End Sub
    Private Sub SendDisplay(ByVal Amt As String, ByVal qt As String)
        Try
            If x_cPort <> "" And x_BuadRate > 0 And x_ComPort > 0 Then
                Dim availableSerialPorts As System.Collections.ObjectModel.ReadOnlyCollection(Of String) = My.Computer.Ports.SerialPortNames
                If availableSerialPorts.Contains(x_cPort) Then
                    Dim sp As SerialPort = New SerialPort(x_cPort, x_BuadRate, Parity.None, x_ComPort, StopBits.One)
                    If sp.IsOpen = False Then sp.Open()
                    sp.Write(New Byte() {&HC}, 0, 1)
                    sp.Write("Total Qty = " & qt)
                    sp.Write(New Byte() {&HA, &HD}, 0, 2)
                    sp.Write("Total     = " & Tp2(Amt))
                    '    Thread.Sleep(500) '3000
                    If sp.IsOpen = True Then sp.Close()
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub AddToVrDGV()
        Prt_Vr_DGV_2.Rows.Clear()
        For j As Integer = 0 To dt_Src.Rows.Count - 1
            With SDgv.Rows(j)
                Prt_Vr_DGV_2.Rows.Add()
                Prt_Vr_DGV_2.Rows(j).Cells(0).Value = j + 1
                Dim imei_ As String = ""
                '          New DataColumn("ExpDate", GetType(String)),
                If (is_ImeiUsed = True And dt_Src.Rows(j).Item("ExpDate").ToString <> "") Then imei_ = " @(" & dt_Src.Rows(j).Item("ExpDate").ToString & ")"
                Dim foc As String = ""
                If dt_Src.Rows(j).Item("isFOC") = 1 Then foc = " #(FOC)"
                Prt_Vr_DGV_2.Rows(j).Cells(1).Value = dt_Src.Rows(j).Item("StockName").ToString & imei_ & foc
                Prt_Vr_DGV_2.Rows(j).Cells(2).Value = dt_Src.Rows(j).Item("dQty")
                Prt_Vr_DGV_2.Rows(j).Cells(3).Value = Tp(dt_Src.Rows(j).Item("DpyPrice"))
                Dim DRate As Double = 0
                If dt_Src.Rows(j).Item("isFOC") = 0 Then DRate = ((dt_Src.Rows(j).Item("DpyPrice") * ChangeNumber(dt_Src.Rows(j).Item("Discount").ToString)) / 100)
                If DoDisEnter = True Then
                    Prt_Vr_DGV_2.Rows(j).Cells(4).Value = Tp(dt_Src.Rows(j).Item("DpyPrice") * dt_Src.Rows(j).Item("sQty"))
                Else
                    Prt_Vr_DGV_2.Rows(j).Cells(4).Value = Tp(dt_Src.Rows(j).Item("Total") - (DRate * dt_Src.Rows(j).Item("sQty")))
                End If
                Prt_Vr_DGV_2.Rows(j).Cells(5).Value = Tp(DRate * dt_Src.Rows(j).Item("DpyPrice"))
                Prt_Vr_DGV_2.Rows(j).Cells(6).Value = dt_Src.Rows(j).Item("duPriceName")
                Prt_Vr_DGV_2.Rows(j).Cells(7).Value = foc
            End With
        Next
    End Sub
    Private Function getCustomerData() As Array
        Dim rtn() As String
        ReDim rtn(5)
        Dim dt As DataTable
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select  CName,PhNo,Address,Town,Division From TblCProfile  Where AID = '" & CustID & "' LIMIT 1", con_off)
        da.Fill(ds, "A")
        'TblCProfile (CName,PhNo,Address,OAmt,rKey,Remark,limitAmt)
        dt = ds.Tables("A")
        If ds.Tables("A").Rows().Count > 0 Then
            rtn(0) = ds.Tables("A").Rows(0).Item("CName").ToString
            rtn(1) = ds.Tables("A").Rows(0).Item("PhNo").ToString
            rtn(2) = ds.Tables("A").Rows(0).Item("Address").ToString
            rtn(3) = ds.Tables("A").Rows(0).Item("Town").ToString
            rtn(4) = ds.Tables("A").Rows(0).Item("Division").ToString
        Else
            rtn(0) = ""
            rtn(1) = ""
            rtn(2) = ""
            rtn(3) = ""
            rtn(4) = ""
        End If
        Return rtn
    End Function
    Public Sub SaveToPurchase(ByVal Prt As Boolean, ByVal CashTp As String, ByVal vChange As String,
                              ByVal Cash As String, ByVal Cash_Amt As Double, ByVal Bank_Amt As Double, ByVal Crd_Amt As Double)
        If dt_Src.Rows.Count = 0 Then
            MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
            Exit Sub
        End If
        Me.Cursor = Cursors.WaitCursor
        '############
        If Intr_Condi = True Then
            Dim dt As New DataTable()
            dt.Columns.Add("Barcode", GetType(String))
            dt.Columns.Add("Qty", GetType(Double))
            dt.Columns.Add("Store", GetType(String))
            dt.Columns.Add("rKey", GetType(String))
            Dim orderListnew As New List(Of Dictionary(Of String, String))()
            Dim jsonObjectnew As New JObject()

            Dim fruitGroups = dt_Src.AsEnumerable().GroupBy(Function(row) New With {Key .BCode = row.Field(Of String)("BCode")})
            For Each grp In fruitGroups
                If grp.First().Field(Of String)("BCode").ToString <> "" Then
                    dt.Rows.Add(grp.First().Field(Of String)("BCode").ToString, Math.Round(grp.Sum(Function(row) row.Field(Of Double)("pQty")), 5), LoginStore, RegKey)
                    Dim map As New Dictionary(Of String, String)()
                    map("BCode") = grp.First().Field(Of String)("BCode").ToString
                    map("pQty") = Math.Round(grp.Sum(Function(row) row.Field(Of Double)("pQty")), 5).ToString
                    map("LoginStore") = LoginStore
                    map("RegKey") = RegKey
                    orderListnew.Add(map)
                End If
            Next
            If orderListnew.Count > 0 Then
                jsonObjectnew("RegKey") = RegKey
                jsonObjectnew("address") = JArray.FromObject(orderListnew)
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/SaveDraft_CheckQty", jsonToSendnew)
                Dim Str As String = ""
                If responseDictnew.ContainsKey("message") Then Str = responseDictnew("message").ToString()
                If Str <> "" Then
                    If is_StockQtyNoSale = False Then
                        MsgBox("အရေအတွက် မလုံလောက်ပါ Barcode " & Str)
                        Me.Cursor = Cursors.Arrow
                        Exit Sub
                    Else
                        Dim result As DialogResult = MessageBox.Show("stock လက်ကျန်မရှိပဲ အနုတ် (-)ဖြင့်ရောင်းလျင် စာရင်းချုပ်နှင့် အရှုံးအမြတ် မမှန်နိုင်ပါ။ ရောင်းမည် (Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                        Select Case result
                            Case DialogResult.Yes
                            Case DialogResult.No
                                Me.Cursor = Cursors.Arrow
                                Exit Sub
                        End Select
                    End If
                End If
            End If
        End If

        Dim CName As String = ""
        Dim CPh As String = ""
        Dim CAddress As String = ""
        Dim CTown As String = ""
        Dim CDivision As String = ""
        If CustID <> 0 Then
            Dim g() As String = getCustomerData()
            CName = g(0)
            CPh = g(1)
            CAddress = g(2)
            CTown = g(3)
            CDivision = g(4)
        End If

        'Dim TotalAmt As Double = ChangeNumber(tx_Total.Text)
        'Dim InAmt As Double = TotalAmt
        'Dim Cash_Show As String = Tpc(Sale_NetTotal_)
        'If Cash <> "" Then
        '    Cash_Show = Cash
        'End If
        'Dim Srv_Amt As Double = 0

        Dim Lbl_P() As String
        ReDim Lbl_P(9)
        Lbl_P(0) = Vr_Footer_SubTotal 'Sub Total
        Lbl_P(1) = ""
        Lbl_P(2) = ""
        Lbl_P(3) = ""
        Lbl_P(4) = Vr_Footer_Total 'Total
        Lbl_P(5) = ""
        Lbl_P(6) = ""
        Lbl_P(7) = ""
        Lbl_P(8) = ""
        Lbl_P(9) = ""

        VouFooterList = New List(Of Tuple(Of String, String, Boolean))()
        VouFooterList.Add(Tuple.Create(Vr_Footer_SubTotal, Tp(Sale_SubTotal_ + UCSale.Sale_Foc_), False))
        If Sale_Dis_ > 0 Then
            VouFooterList.Add(Tuple.Create(Vr_Footer_Dis, Tp(Sale_Dis_), False))
            Lbl_P(1) = Vr_Footer_Dis 'Discount
        End If
        If Sale_Foc_ > 0 Then
            VouFooterList.Add(Tuple.Create(Vr_Footer_FOC, Tp(Sale_Foc_), False))
            Lbl_P(2) = Vr_Footer_FOC  'Tax
        End If
        If Sale_Tax_ > 0 Then
            VouFooterList.Add(Tuple.Create(Vr_Footer_Tax, Tp(Sale_Tax_), False))
            Lbl_P(3) = Vr_Footer_Tax 'FOC
        End If
        VouFooterList.Add(Tuple.Create(Vr_Footer_Total, Tp(Sale_NetTotal_), True))
        If x_VrInChange = True Then
            VouFooterList.Add(Tuple.Create(Vr_Footer_Ca_Cash, Cash, False))
            VouFooterList.Add(Tuple.Create(Vr_Footer_Change, vChange, False))
            Lbl_P(5) = Vr_Footer_Ca_Cash 'Cash
            Lbl_P(6) = Vr_Footer_Change 'Change
        End If

        Dim Lbl_Dta() As String
        ReDim Lbl_Dta(9)
        Lbl_Dta(0) = Tp(Sale_SubTotal_ + UCSale.Sale_Foc_)
        Lbl_Dta(1) = Tp(Sale_Dis_)
        Lbl_Dta(2) = Tp(Sale_Foc_)
        Lbl_Dta(3) = Tp(Sale_Tax_)
        Lbl_Dta(4) = Tp(Sale_NetTotal_)
        Lbl_Dta(5) = Cash
        Lbl_Dta(6) = vChange
        Lbl_Dta(7) = "0"
        Lbl_Dta(8) = "0"
        Lbl_Dta(9) = "0"

        Dim V_lbl() As String
        ReDim V_lbl(11)
        V_lbl(0) = CName
        V_lbl(1) = CAddress
        V_lbl(2) = CPh
        V_lbl(3) = ""
        V_lbl(4) = LoginDate & ": " & TimeOfDay()
        V_lbl(5) = Selected_SalePerson 'LoginUser
        V_lbl(6) = ""
        V_lbl(7) = ""
        V_lbl(8) = ""
        V_lbl(9) = CTown
        V_lbl(10) = CDivision
        SaveSale(Lbl_P, Lbl_Dta, V_lbl, Prt, x_CrPrintPreview, CashTp, Cash_Amt, Bank_Amt, Crd_Amt, 0, 0, "", 0, 0, "", 0)
    End Sub
    Public Sub SaveDraft(ByVal CName As String, ByVal Odr As Integer, ByVal CID_ As Integer)
        If dt_Src.Rows.Count = 0 Then
            MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
            Exit Sub
        End If
        'Check Stk
        If Odr = 1 Then
            If Intr_Condi = True Then
                Dim dt As New DataTable()
                dt.Columns.Add("Barcode", GetType(String))
                dt.Columns.Add("Qty", GetType(Double))
                dt.Columns.Add("Store", GetType(String))
                dt.Columns.Add("rKey", GetType(String))

                Dim orderListnew As New List(Of Dictionary(Of String, String))()
                Dim jsonObjectnew As New JObject()
                Dim fruitGroups = dt_Src.AsEnumerable().GroupBy(Function(row) New With {Key .BCode = row.Field(Of String)("BCode")})
                For Each grp In fruitGroups
                    If grp.First().Field(Of String)("BCode").ToString <> "" Then
                        dt.Rows.Add(grp.First().Field(Of String)("BCode").ToString, Math.Round(grp.Sum(Function(row) row.Field(Of Double)("pQty")), 5), LoginStore, RegKey)
                        Dim map As New Dictionary(Of String, String)()
                        map("BCode") = grp.First().Field(Of String)("BCode").ToString
                        map("pQty") = Math.Round(grp.Sum(Function(row) row.Field(Of Double)("pQty")), 5).ToString
                        map("LoginStore") = LoginStore
                        map("RegKey") = RegKey
                        orderListnew.Add(map)
                    End If
                Next
                If orderListnew.Count > 0 Then
                    jsonObjectnew("RegKey") = RegKey
                    jsonObjectnew("address") = JArray.FromObject(orderListnew)
                    Dim jsonToSendnew As String = jsonObjectnew.ToString()
                    Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/SaveDraft_CheckQty", jsonToSendnew)
                    Dim Str As String = ""
                    If responseDictnew.ContainsKey("message") Then Str = responseDictnew("message").ToString()
                    If Str <> "" Then
                        If is_StockQtyNoSale = False Then
                            MsgBox("အရေအတွက် မလုံလောက်ပါ Barcode " & Str)
                            Exit Sub
                        Else
                            Dim result As DialogResult = MessageBox.Show("stock လက်ကျန်မရှိပဲ အနုတ် (-)ဖြင့်အော်ဒါကောက်လျင် စာရင်းချုပ်နှင့် အရှုံးအမြတ် မမှန်နိုင်ပါ။ ရောင်းမည် (Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                            Select Case result
                                Case DialogResult.Yes
                                Case DialogResult.No
                                    Exit Sub
                            End Select
                        End If
                    End If
                End If
            End If
        End If
        '############
        Dim VID As String = LoginUser & ".Drf." & Now.Year & Now.Day & Now.Minute & Now.Second
        Dim off_m As String = ""
        Dim orderList As New List(Of Dictionary(Of String, String))()
        Dim jsonObject As New JObject()
        For Each row As DataRow In dt_Src.Rows
            Dim map As New Dictionary(Of String, String)()
            map("LoginDate") = LoginDate
            map("VID") = VID
            map("StockName") = row("StockName").ToString()

            map("dQty") = row("dQty").ToString()
            map("BCode") = row("BCode").ToString()
            map("Catg") = row("Catg").ToString()
            map("Discount") = row("Discount").ToString()
            map("DpyPrice") = row("DpyPrice").ToString()
            map("Store") = row("Store").ToString()
            map("SaleType") = row("SaleType").ToString()
            map("pUName") = row("pUName").ToString()
            map("Services") = row("Services").ToString()
            map("CID_") = CID_.ToString()
            map("CrStd") = row("CrStd").ToString()
            map("Total") = row("Total").ToString()
            map("CName") = CName
            map("duPriceName") = row("duPriceName").ToString()
            map("uFormula") = row("uFormula").ToString()
            map("pQty") = row("pQty").ToString()
            map("oPrice") = row("oPrice").ToString()
            map("sUName") = row("sUName").ToString()
            map("sQty") = row("sQty").ToString()
            map("SaveSuName") = row("SaveSuName").ToString()
            map("SaveSuQtyFList") = row("SaveSuQtyFList").ToString()
            map("SaveSuQty") = row("SaveSuQty").ToString()
            map("ExpDate") = row("ExpDate").ToString()
            map("ChkCgPrice") = row("ChkCgPrice").ToString()
            map("RegKey") = RegKey
            map("Odr") = Odr.ToString()
            map("SubCatg") = row("SubCatg").ToString()
            map("BrdnName") = row("BrdnName").ToString()
            map("isConsign") = row("isConsign").ToString()
            map("TaxRate") = row("TaxRate").ToString()
            map("isFOC") = row("isFOC").ToString()
            orderList.Add(map)
        Next
        jsonObject("address1") = JArray.FromObject(orderList)
        Dim jsonToSendnew1 As String = jsonObject.ToString()
        Dim responseDictnew1 As Dictionary(Of String, Object) = PostJsonToApi("Sale/SaveDraft", jsonToSendnew1)
        If responseDictnew1.ContainsKey("message") Then
            If responseDictnew1("std") = 0 Then
                SDgv.Rows.Clear()
                dt_Src.Rows.Clear()
                CustID = 0
                CustName = ""
                lbl_CustomerName.Text = ""
                txtClrs_2()
            End If
            MsgBox(responseDictnew1("message").ToString)
        End If
    End Sub
    'For i As Integer = 0 To dt_Src.Rows.Count - 1
    '    With dt_Src.Rows(i)
    '        off_m = off_m & "INSERT INTO TblSSaveDraft (IDate,VrNo,StockName,dQty,BCode,Catg,Discount,Price,Store,SaleType,UName,Services,CID,CrStd,Total,DpyPrice,CName,"
    '        off_m = off_m & "duPriceName,uFormula,pQty,oPrice,sUName,sQty,SaveSuName,SaveSuQtyFList,SaveSuQty,ExpDate,ChkCgPrice,rKey,OdType,SubCatg,BrdnName,isConsign,TaxRate,isFOC) values ('"
    '        off_m = off_m & LoginDate & "',N'" & VID & "',N'" & .Item("StockName").ToString & "',N'" & .Item("dQty") & "',N'" & .Item("BCode").ToString & "',N'"
    '        off_m = off_m & .Item("Catg") & "','" & .Item("Discount") & "','" & .Item("DpyPrice") & "',N'" & .Item("Store").ToString & "',N'" & .Item("SaleType").ToString & "',N'"
    '        off_m = off_m & .Item("pUName").ToString & "',N'" & .Item("Services").ToString & "','" & CID_ & "','" & .Item("CrStd") & "','"
    '        off_m = off_m & .Item("Total") & "','" & .Item("DpyPrice") & "',N'" & CName & "',N'" & .Item("duPriceName") & "',N'" & .Item("uFormula") & "','" & .Item("pQty") & "','" & .Item("oPrice") & "',N'"
    '        off_m = off_m & .Item("sUName") & "','" & .Item("sQty") & "',N'" & .Item("SaveSuName") & "',N'" & .Item("SaveSuQtyFList") &
    '            "',N'" & .Item("SaveSuQty") & "','" & .Item("ExpDate") & "','" & .Item("ChkCgPrice") & "','" & RegKey & "','" & Odr & "',N'" &
    '            .Item("SubCatg") & "',N'" & .Item("BrdnName") & "',N'" & .Item("isConsign") & "','" & .Item("TaxRate") & "','" & .Item("isFOC") & "');"

    '        If Odr = 1 Then
    '            Dim Upd As String = "UPDATE TblStock SET Qty= Qty - '" & .Item("Qty") & "' WHERE Barcode = N'" & .Item("BCode").ToString & "' and Store = N'" &
    '    .Item("Store").ToString & "' and rKey = '" & RegKey & "';"
    '            'UpdSqlite = UpdStock(.Item("StockName").ToString, .Item("Store").ToString, .Item("Qty"))
    '            'StUpdSqLiteOth = StUpdSqLiteOth &
    '            off_m = off_m & Upd
    '            'Sqlite_Qry = Sqlite_Qry & UpdSqlite(1)
    '        End If

    '    End With
    'Next
    ''If Intr_Condi = True And SrvCloud = "c" And StUpdSqLiteOth <> "" And Odr = 1 Then off_m = off_m &
    ''    SqLiteUpdateStock(StUpdSqLiteOth, "TblStockUpd")
    'If off_m <> "" Then
    '    If CreateTBL(off_m) = True Then
    '        'If Sqlite_Qry <> "" Then CreateTBL_Off(Sqlite_Qry)
    '        MsgBox("Save Draft Complete!")
    '        SDgv.Rows.Clear()
    '        dt_Src.Rows.Clear()
    '        CustID = 0
    '        CustName = ""
    '        lbl_CustomerName.Text = ""
    '        txtClrs_2()
    '    End If
    'End If


    'Private Function UpdStock(ByVal BCode As String, ByVal St As String, ByVal Qty As Double) As Array
    '    Dim RtnLst() As String
    '    ReDim RtnLst(2)
    '    'If St_StockQtyNoSale = 0 Then
    '    Dim Sq_ As String = "Select Top(1) Qty,AID from TblStock Where Barcode = N'" & BCode & "' and Store = N'" &
    '        St & "' and rKey = '" & RegKey & "'"
    '    RtnLst(0) = "UPDATE TblStock SET Qty= Qty - '" & Qty & "' WHERE Barcode = N'" & BCode & "' and Store = N'" &
    '        St & "' and rKey = '" & RegKey & "';"
    '    RtnLst(1) = "UPDATE TblStock SET Qty=Qty - '" & Qty & "' WHERE UPPER(Barcode) = UPPER('" & BCode &
    '        "') and UPPER(Store) = UPPER('" & St & "');"
    '    RtnLst(2) = Sq_
    '    Return RtnLst
    'End Function

    Public Sub UsgDmg(ByVal Std As Integer, ByVal Rmk As String, ByVal Msg As String)
        Dim dt_Consign As New DataTable()
        dt_Consign.Columns.Add("Barcode", GetType(String))
        dt_Consign.Columns.Add("Qty", GetType(Double))
        dt_Consign.Columns.Add("Store", GetType(String))
        dt_Consign.Columns.Add("rKey", GetType(String))
        '===================================
        Dim dt_Exp As New DataTable()
        dt_Exp.Columns.Add("Barcode", GetType(String))
        dt_Exp.Columns.Add("Qty", GetType(Double))
        dt_Exp.Columns.Add("Store", GetType(String))
        dt_Exp.Columns.Add("rKey", GetType(String))
        dt_Exp.Columns.Add("ExpDate", GetType(String))
        '===========================================
        If is_StockQtyNoSale = False Then
            If Intr_Condi = True Then
                Dim dt As New DataTable()
                dt.Columns.Add("Barcode", GetType(String))
                dt.Columns.Add("Qty", GetType(Double))
                dt.Columns.Add("Store", GetType(String))
                dt.Columns.Add("rKey", GetType(String))
                'Dim fruitGroups = dt_Src.AsEnumerable().GroupBy(Function(row) New With {Key .BCode = row.Field(Of String)("BCode")})
                'For Each grp In fruitGroups
                '    If grp.First().Field(Of String)("BCode").ToString <> "" Then
                '        dt.Rows.Add(grp.First().Field(Of String)("BCode").ToString, Math.Round(grp.Sum(Function(row) row.Field(Of Double)("pQty")), 5), LoginStore, RegKey)
                '    End If
                'Next
                Dim fruitGroups = dt_Src.AsEnumerable().GroupBy(Function(row) New With {Key .BCode = row.Field(Of String)("BCode")})
                Dim orderList As New List(Of Dictionary(Of String, String))()
                For Each grp In fruitGroups
                    If grp.First().Field(Of String)("BCode").ToString() <> "" Then
                        Dim map As New Dictionary(Of String, String)()
                        map("BCode") = grp.First().Field(Of String)("BCode").ToString()
                        map("pQty") = Math.Round(grp.Sum(Function(r) r.Field(Of Double)("pQty")), 5).ToString()
                        map("LoginStore") = LoginStore
                        map("RegKey") = RegKey
                        orderList.Add(map)
                    End If
                Next
                If orderList.Count > 0 Then
                    Dim Str As String = ""
                    'If dt.Rows.Count > 0 Then Str = CheckSaledInQty(dt) ' GetID_to_String("SELECT  dbo.chk_sale_qty(N'" & BStr & "', '" & QStr & "', N'" & SStr & "','" & RegKey & "', '|') AS Result")
                    Dim jsonObject As New JObject()
                    jsonObject("address") = JArray.FromObject(orderList)
                    Dim jsonToSend As String = jsonObject.ToString()
                    Dim responseDict As Dictionary(Of String, Object) = PostJsonToApi("Global/CheckSaledInQtyReturn", jsonToSend)
                    If orderList.Count > 0 Then Str = responseDict("message").ToString()
                    If Str <> "" Then
                        If is_StockQtyNoSale = False Then
                            MsgBox("အရေအတွက် မလုံလောက်ပါ Barcode " & Str)
                            Exit Sub
                        Else
                            Dim result As DialogResult = MessageBox.Show("stock လက်ကျန်မရှိပဲ အနုတ် (-)ဖြင့် ဆိုင်သုံးစာရင်း / အပျက်စာရင်းသွင်းလျင် စာရင်းချုပ်နှင့် အရှုံးအမြတ် မမှန်နိုင်ပါ။ ဆိုင်သုံးစာရင်း / အပျက်စာရင်းသွင်းမည် (Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                            Select Case result
                                Case DialogResult.Yes
                                Case DialogResult.No
                                    Exit Sub
                            End Select
                        End If
                    End If
                End If
            End If
        End If

        Dim M_ As String = ""
        Dim Noti_ As String = ""
        Dim orderListnew As New List(Of Dictionary(Of String, String))()
        For Each row As DataRow In dt_Src.Rows
            Dim map As New Dictionary(Of String, String)()
            map("BCode") = row("BCode").ToString()
            map("StockName") = row("StockName").ToString()
            map("Catg") = row("Catg").ToString()
            map("ExpDate") = row("ExpDate").ToString()
            map("Services") = row("Services").ToString()
            map("StockName") = row("StockName").ToString()
            map("Catg") = row("Catg").ToString()
            map("sQty") = row("sQty").ToString()
            map("oPrice") = row("oPrice").ToString()
            map("Store") = row("Store").ToString()

            map("pUName") = row("pUName").ToString()
            map("uFormula") = row("uFormula").ToString()
            map("duPriceName") = row("duPriceName").ToString()
            map("dQty") = row("dQty").ToString()
            map("pQty") = row("pQty").ToString()
            map("sUName") = row("sUName").ToString()
            map("SaveSuName") = row("SaveSuName").ToString()
            map("SaveSuQtyFList") = row("SaveSuQtyFList").ToString()
            map("SaveSuQty") = row("SaveSuQty").ToString()
            map("SubCatg") = row("SubCatg").ToString()
            map("BrdnName") = row("BrdnName").ToString()
            map("CrStd") = row("CrStd").ToString()
            map("isConsign") = row("isConsign").ToString()
            orderListnew.Add(map)
        Next

        Dim jsonObjectnew As New JObject()
        jsonObjectnew("rkey") = RegKey
        jsonObjectnew("LoginDate") = LoginDate.ToString("yyyy-MM-dd")
        jsonObjectnew("LoginStore") = LoginStore
        jsonObjectnew("Rmk") = Rmk
        jsonObjectnew("is_Consigment") = is_Consigment
        jsonObjectnew("is_ExpiredUsed") = is_ExpiredUsed
        jsonObjectnew("is_ImeiUsed") = is_ImeiUsed
        jsonObjectnew("Std") = Std
        jsonObjectnew("Std_Currency") = Std_Currency.ToString
        jsonObjectnew("Currency_Rate") = Currency_Rate.ToString
        jsonObjectnew("address") = JArray.FromObject(orderListnew)
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/UsgDmg", jsonToSendnew)
        If responseDictnew("std") = 0 Then
            MsgBox(Msg)
            SDgv.Rows.Clear()
            dt_Src.Rows.Clear()
            txtClrs_2()
            CustID = 0
            CustName = ""
            lbl_CustomerName.Text = ""
            txtBarCode.Focus()
        Else
            MsgBox("Error!")
        End If
    End Sub
    '    For i As Integer = 0 To dt_Src.Rows.Count - 1
    '        With dt_Src.Rows(i)
    '            If .Item("BCode").ToString <> "" Then
    '                Dim expClm As String = ""
    '                Dim expDta As String = ""
    '                If is_ExpiredUsed = True Then
    '                    If .Item("ExpDate").ToString <> "" And .Item("Services").ToString <> "1" And .Item("BCode").ToString <> "" Then
    '                        dt_Exp.Rows.Add(.Item("BCode").ToString, .Item("pQty"), .Item("Store").ToString, RegKey, .Item("ExpDate").ToString)
    '                        expClm = ",ExpDate"
    '                        expDta = ",'" & .Item("ExpDate").ToString & "'"
    '                        Try
    '                            Dim DtSplt() As String = .Item("ExpDate").ToString.Split("/")
    '                            Dim NDate As New Date(CInt(DtSplt(2)), CInt(DtSplt(1)), CInt(DtSplt(0)), 0, 0, 0)
    '                            Dim spd As String = NDate.ToString("yyyy-MM-dd")
    '                            expDta = ",'" & spd & "'"
    '                        Catch ex As Exception
    '                        End Try
    '                    End If
    '                ElseIf is_ImeiUsed = True Then
    '                    If .Item("ExpDate").ToString <> "" And .Item("Services").ToString <> "1" And .Item("BCode").ToString <> "" Then
    '                        expClm = ",IMEI"
    '                        expDta = ",N'" & .Item("ExpDate").ToString & "'"
    '                        M_ = M_ & "Delete From TblStockIMEI Where rKey = '" & RegKey & "' and IMEI = N'" & .Item("ExpDate").ToString & "' and Barcode = N'" & .Item("BCode").ToString &
    '                        "' and Store = N'" & .Item("Store").ToString & "';"
    '                    End If
    '                End If
    '                '   Dim gPPrice As String = "'0'"
    '                '   If .Item("BCode").ToString <> "" Then
    '                '       gPPrice = "(SELECT Top(50) CASE WHEN SUM(Qty) = 0 THEN 0  ELSE SUM(Price * Qty) / SUM(Qty)  END AS AvgPrice FROM TblPurchasePrice Where rKey = '" & RegKey &
    '                '"' and Barcode = N'" & .Item("BCode").ToString & "' and Store = N'" & .Item("Store").ToString & "' and Price > 0 Order By AID DESC)"
    '                '   End If

    '                M_ = M_ & "INSERT INTO TblUsgDmg (IDate,Barcode,StockName,Catg,Qty,SPrice,Store,UName,Remark,U_Std,uFormula," &
    '    "duPriceName,dQty,pQty,sUName,SaveSuName,SaveSuQtyFList,SaveSuQty,rKey" & expClm & ",SubCatg,BrdnName,Std_Currency,Currency_Rate) values ('" &
    'LoginDate & "',N'" & .Item("BCode").ToString & "',N'" & .Item("StockName").ToString & "',N'" &
    '.Item("Catg").ToString & "',N'" & .Item("sQty") & "','" & .Item("oPrice") & "',N'" & .Item("Store").ToString &
    '"',N'" & .Item("pUName").ToString & "',N'" & Rmk & "','" & Std & "',N'" &
    '.Item("uFormula").ToString & "',N'" & .Item("duPriceName").ToString & "',N'" & .Item("dQty").ToString &
    '"',N'" & .Item("pQty").ToString & "',N'" & .Item("sUName").ToString & "',N'" & .Item("SaveSuName").ToString &
    '"',N'" & .Item("SaveSuQtyFList").ToString & "',N'" & .Item("SaveSuQty").ToString & "','" & RegKey & "'" &
    'expDta & ",N'" & .Item("SubCatg").ToString & "',N'" & .Item("BrdnName").ToString & "',N'" & Std_Currency & "','" & Currency_Rate & "');"
    '                'SubCatg, BrdnName
    '                Noti_ = Noti_ & .Item("StockName").ToString & " . " & .Item("pQty").ToString & ", "

    '                Dim Upd As String = "UPDATE TblStock SET Qty= Round(Qty - '" & .Item("pQty") & "',5) WHERE Barcode = N'" & .Item("BCode").ToString &
    '                "' and Store = N'" & .Item("Store").ToString & "' and rKey = '" & RegKey & "' and CrStd = '" & .Item("CrStd") & "';"

    '                M_ = M_ & Upd
    '                If .Item("isConsign") = 1 And is_Consigment Then
    '                    dt_Consign.Rows.Add(.Item("BCode").ToString, .Item("pQty"), LoginStore, RegKey)
    '                End If

    '            End If
    '        End With
    '    Next

    '    If M_ <> "" Then
    '        Dim sale_Exp As Integer = 0
    '        If dt_Exp.Rows.Count > 0 Then
    '            sale_Exp = 1
    '        End If
    '        Dim sale_Consig As Integer = 0
    '        If dt_Consign.Rows.Count > 0 Then
    '            sale_Consig = 1
    '        End If
    '        '   CompleteStd = DoSaleProcedure(Online_Sale, P_Vr(3), sale_Consig, dt_Consign, dt_Exp, sale_Exp)
    '        Dim std_ As Boolean = ExcuteUseDmg(M_, sale_Consig, dt_Consign, dt_Exp, sale_Exp) 'Expired Date Item အထွက်
    '        If std_ Then
    '            'If CreateTBL(M_) = True Then
    '            'If Sqlite_Qry <> "" And SrvCloud = "c" Then CreateTBL_Off(Sqlite_Qry)
    '            MsgBox(Msg)
    '            SDgv.Rows.Clear()
    '            dt_Src.Rows.Clear()
    '            txtClrs_2()
    '            CustID = 0
    '            CustName = ""
    '            lbl_CustomerName.Text = ""
    '            txtBarCode.Focus()
    '        End If
    '    End If
    Public Sub StoreTransfer(ByVal FrmStore As String, ByVal ToStore As String, ByVal Rmk As String, ByVal P_Std As Boolean, ByVal prt As Boolean)
        ''===================================
        'Dim dt_Exp As New DataTable()
        'dt_Exp.Columns.Add("Barcode", GetType(String))
        'dt_Exp.Columns.Add("Qty", GetType(Double))
        'dt_Exp.Columns.Add("Store", GetType(String))
        'dt_Exp.Columns.Add("rKey", GetType(String))
        'dt_Exp.Columns.Add("ExpDate", GetType(String))
        If is_StockQtyNoSale = False Then
            If Intr_Condi = True Then
                Dim dt As New DataTable()
                dt.Columns.Add("Barcode", GetType(String))
                dt.Columns.Add("Qty", GetType(Double))
                dt.Columns.Add("Store", GetType(String))
                dt.Columns.Add("rKey", GetType(String))
                '====================
                'Dim fruitGroups = dt_Src.AsEnumerable().GroupBy(Function(row) New With {Key .BCode = row.Field(Of String)("BCode")})
                'For Each grp In fruitGroups
                '    If grp.First().Field(Of String)("BCode").ToString <> "" Then
                '        dt.Rows.Add(grp.First().Field(Of String)("BCode").ToString, Math.Round(grp.Sum(Function(row) row.Field(Of Double)("pQty")), 5), LoginStore, RegKey)
                '    End If
                'Next
                Dim fruitGroups = dt_Src.AsEnumerable().GroupBy(Function(row) New With {Key .BCode = row.Field(Of String)("BCode")})
                Dim orderList As New List(Of Dictionary(Of String, String))()
                For Each grp In fruitGroups
                    If grp.First().Field(Of String)("BCode").ToString() <> "" Then
                        Dim map As New Dictionary(Of String, String)()
                        map("BCode") = grp.First().Field(Of String)("BCode").ToString()
                        map("pQty") = Math.Round(grp.Sum(Function(r) r.Field(Of Double)("pQty")), 5).ToString()
                        map("LoginStore") = LoginStore
                        map("RegKey") = RegKey
                        orderList.Add(map)
                    End If
                Next
                If orderList.Count > 0 Then
                    Dim Str As String = ""
                    'If dt.Rows.Count > 0 Then Str = CheckSaledInQty(dt) ' GetID_to_String("SELECT  dbo.chk_sale_qty(N'" & BStr & "', '" & QStr & "', N'" & SStr & "','" & RegKey & "', '|') AS Result")
                    Dim jsonObject As New JObject()
                    jsonObject("address") = JArray.FromObject(orderList)
                    Dim jsonToSend As String = jsonObject.ToString()
                    Dim responseDict As Dictionary(Of String, Object) = PostJsonToApi("Global/CheckSaledInQtyReturn", jsonToSend)
                    If orderList.Count > 0 Then Str = responseDict("message").ToString()
                    If Str <> "" Then
                        If is_StockQtyNoSale = False Then
                            MsgBox("အရေအတွက် မလုံလောက်ပါ Barcode " & Str)
                            Exit Sub
                        Else
                            Dim result As DialogResult = MessageBox.Show("stock လက်ကျန်မရှိပဲ အနုတ် (-)ဖြင့် Store Transfer လုပ်လျင် စာရင်းချုပ်နှင့် အရှုံးအမြတ် မမှန်နိုင်ပါ။ Transfer လုပ်မည် (Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                            Select Case result
                                Case DialogResult.Yes
                                Case DialogResult.No
                                    Exit Sub
                            End Select
                        End If
                    End If
                End If
            End If
        End If

        Dim M_ As String = ""
        Dim Noti_ As String = ""

        Dim orderListnew As New List(Of Dictionary(Of String, String))()
        For Each row As DataRow In dt_Src.Rows
            Dim map As New Dictionary(Of String, String)()
            map("BCode") = row("BCode").ToString()
            map("Store") = row("Store").ToString()
            map("ExpDate") = row("ExpDate").ToString()
            map("Services") = row("Services").ToString()
            map("StockName") = row("StockName").ToString()
            map("Catg") = row("Catg").ToString()
            map("pQty") = row("pQty").ToString()
            map("pUName") = row("pUName").ToString()
            map("SubCatg") = row("SubCatg").ToString()
            map("CrStd") = row("CrStd").ToString()
            map("BrdnName") = row("BrdnName").ToString()
            map("dQty") = row("dQty").ToString()
            orderListnew.Add(map)
        Next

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

        Dim VNo As String = "Trn." & LoginDate & "." & AcNo & "." & Now.TimeOfDay.Hours & Now.TimeOfDay.Minutes & Now.TimeOfDay.Seconds & "." & CaNo
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("rkey") = RegKey
        jsonObjectnew("LoginDate") = LoginDate.ToString("yyyy-MM-dd")
        jsonObjectnew("Rmk") = Rmk
        jsonObjectnew("FrmStore") = FrmStore
        jsonObjectnew("ToStore") = ToStore
        jsonObjectnew("is_ExpiredUsed") = is_ExpiredUsed
        jsonObjectnew("is_ImeiUsed") = is_ImeiUsed
        jsonObjectnew("P_Std") = P_Std
        jsonObjectnew("VNo") = VNo
        jsonObjectnew("LoginUser") = LoginUser
        jsonObjectnew("address") = JArray.FromObject(orderListnew)
        jsonObjectnew("RegAcNo") = RegAcNo
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/StoreTransfer", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then

            If responseDictnew("std") = 0 Then
                Dim SqLite_Sq As String = responseDictnew("sqlite").ToString
                If SqLite_Sq <> "" Then CreateTBL_Off(SqLite_Sq)
                If prt Then
                    'AddToVrDGV()
                    'Global_Print(P_lbl, P_Dta, P_Vr, x_VrPrtCopy, PrtPrv, x_PrinterName, x_CrPrintVrSize, P_Vr(0))
                End If
                SDgv.Rows.Clear()
                dt_Src.Rows.Clear()
                txtClrs_2()
                txtBarCode.Focus()
            End If
            MsgBox(responseDictnew("message").ToString)
        End If
        'Dim std As Boolean
        'std = responseDictnew("std")
        'If (std = True) Then

        '    If SqLite_Sq <> "" Then CreateTBL_Off(SqLite_Sq)
        '    If prt Then
        '        'AddToVrDGV()
        '        'Global_Print(P_lbl, P_Dta, P_Vr, x_VrPrtCopy, PrtPrv, x_PrinterName, x_CrPrintVrSize, P_Vr(0))
        '    End If
        '    MsgBox("ကုန်ပစ္စည်း ဆိုင် / ဂိုထောင်ပြောင်းပြီးဖြစ်ပါသည်။")
        '    SDgv.Rows.Clear()
        '    dt_Src.Rows.Clear()
        '    txtClrs_2()
        '    txtBarCode.Focus()
        'End If
        'Dim StUpdSqLiteOth As String = ""
        'Dim StUpdSqLiteOth_Line As String = ""
        'Dim PPriceUpd_Off As String = ""
        'Dim PPriceUpd_Line As String = ""
        'For i As Integer = 0 To dt_Src.Rows.Count - 1
        '    With dt_Src.Rows(i)
        '        If .Item("BCode").ToString <> "" Then
        '            'Dim Get_PPrice() As String
        '            'Get_PPrice = GetPPrice_Exp(.Item("BCode").ToString, .Item("pQty"), .Item("Store").ToString, .Item("ExpDate").ToString)
        '            'Dim gPPrice As String = "'0'"
        '            'If .Item("BCode").ToString <> "" Then
        '            '    gPPrice = "(SELECT Top(50) CASE WHEN SUM(Qty) = 0 THEN 0  ELSE SUM(Price * Qty) / SUM(Qty)  END AS AvgPrice FROM TblPurchasePrice Where rKey = '" & RegKey &
        '            ' "' and Barcode = N'" & .Item("BCode").ToString & "' and Store = N'" & .Item("Store").ToString & "' and Price > 0 Order By AID DESC)"
        '            'End If
        '            Dim expClm As String = ""
        '            Dim expDta As String = ""
        '            If is_ExpiredUsed = True Then
        '                If .Item("ExpDate").ToString <> "" And .Item("Services").ToString <> "1" And .Item("BCode").ToString <> "" Then
        '                    expClm = ",ExpDate"
        '                    'M_ = M_ & GetPPrice_Exp_3(.Item("BCode").ToString, .Item("pQty"), .Item("Store").ToString, .Item("ExpDate").ToString)
        '                    'dt_Exp.Rows.Add(.Item("BCode").ToString, .Item("pQty"), .Item("Store").ToString, RegKey, .Item("ExpDate").ToString)
        '                    Try
        '                        Dim dtd() As String = .Item("ExpDate").ToString.Split("/")
        '                        Dim xmlDate_0 = New DateTime(dtd(2), dtd(1), dtd(0))
        '                        expDta = ",'" & xmlDate_0 & "'"
        '                    Catch ex As Exception
        '                        expDta = ",'" & .Item("ExpDate").ToString & "'"
        '                    End Try
        '                End If
        '            ElseIf is_ImeiUsed = True Then
        '                If .Item("ExpDate").ToString <> "" And .Item("Services").ToString <> "1" And .Item("BCode").ToString <> "" Then
        '                    expClm = ",IMEI"
        '                    expDta = "," & .Item("ExpDate").ToString
        '                    M_ = M_ & "Update TblStockIMEI Set Store = N'" & ToStore & "'  Where rKey = '" & RegKey & "' and IMEI = N'" & .Item("ExpDate").ToString & "' and Barcode = N'" & .Item("BCode").ToString & "';"
        '                End If
        '            End If

        '            '#####
        '            'M_ = M_ & "INSERT INTO TblPurchasePrice (SName,Qty,Price,Store,rKey" & expClm & ") values (N'" &
        '            '.Item("BCode").ToString & "','" & .Item("pQty") & "','" & Get_PPrice(0) & "',N'" & ToStore & "','" & RegKey &
        '            '"'" & expDta & ");"

        '            'SqLite_Sq = SqLite_Sq & "INSERT INTO TblPurchasePrice (SName,Qty,Price,Store" & expClm & ") values ('"
        '            'SqLite_Sq = SqLite_Sq & .Item("BCode").ToString & "','" & .Item("pQty") & "','" & Get_PPrice(0) & "','" & ToStore & "'" & expDta & ");"
        '            'End
        '            M_ = M_ & "INSERT INTO TblStockTranfer (IDate,Barcode,StockName,Catg,Qty,UName,Remark,FrmStore,ToStore,rKey" &
        '                expClm & ",SubCatg,BrdnName) values ('" & LoginDate & "',N'" & .Item("BCode").ToString & "',N'" &
        '                .Item("StockName").ToString & "',N'" & .Item("Catg").ToString & "','" & .Item("pQty") & "',N'" &
        '                .Item("pUName").ToString & "',N'" & Rmk & "',N'" & FrmStore & "',N'" & ToStore & "','" & RegKey &
        '                "'" & expDta & ",N'" & .Item("SubCatg").ToString & "',N'" & .Item("BrdnName").ToString & "');"
        '            'Dim Upd_SqLite() As String
        '            'Upd_SqLite = UpdStock(.Item("BCode").ToString, .Item("Store").ToString, .Item("pQty"), .Item("CrStd"))
        '            Dim Upd As String = "UPDATE TblStock SET Qty= Round(Qty - '" & .Item("pQty") & "',5) WHERE Barcode = N'" & .Item("BCode").ToString &
        '                "' and Store = N'" & .Item("Store").ToString & "' and rKey = '" & RegKey & "' and CrStd = '" & .Item("CrStd") & "';"
        '            M_ = M_ & Upd

        '            SqLite_Sq = SqLite_Sq & "UPDATE TblStock SET Qty= Round(Qty - '" & .Item("pQty") & "',5) WHERE UPPER(Barcode) = UPPER('" & .Item("BCode").ToString &
        '                "') and UPPER(Store) = UPPER('" & .Item("Store").ToString & "') and CrStd = '" & .Item("CrStd") & "';"
        '            'StUpdSqLiteOth_Line = StUpdSqLiteOth_Line & Upd_SqLite(1)

        '            'Dim epDt As String = " "
        '            'If .Item("ExpDate").ToString <> "" Then epDt = .Item("ExpDate").ToString
        '            'Dim Sv As String = .Item("BCode").ToString & "»" & .Item("pQty") & "»" & .Item("Store").ToString & "»" & epDt & "«"
        '            'PPriceUpd_Off = PPriceUpd_Off & Sv
        '            'PPriceUpd_Line = PPriceUpd_Line & "INSERT INTO TblPurchasePrice (SName,Qty,Price,Store" & expClm & ") values ('"
        '            'PPriceUpd_Line = PPriceUpd_Line & .Item("BCode").ToString & "','" & .Item("pQty") & "','" & Get_PPrice(0) & "','" & ToStore & "'" & expDta & ");"
        '            '#############
        '            Noti_ = Noti_ & .Item("StockName").ToString & ". " & .Item("pQty").ToString & ", "

        '            '                    "SELECT TOP (200) AID, Barcode, StockName, Catg, Qty, SPrice1, SPrice2, Reorder, Store, rKey, SPrice3, SPrice4, DSP1, DSP2, DSP3,
        '            '                    DSP4, UName, FSPrice1, FSPrice2, FSPrice3, FSPrice4, CrStd, D1, D2, D3, D4, PkSale1, PkSale2, PkSale3, PkSale4, FPkSale1, FPkSale2, FPkSale3,
        '            '                    FPkSale4, PackSize, sUName, Su2Price1, Su2Price2, Su2Price3, Su3Price1, Su3Price2, Su3Price3, Su4Price1, Su4Price2, Su4Price3, FSu2Price1,
        '            '                    FSu2Price2, FSu2Price3, FSu3Price1, FSu3Price2, FSu3Price3,FSu4Price1, FSu4Price2, FSu4Price3, PkUName, SrtSName, SubCatg, BrdnName, isConversion, isConsign
        '            'FROM     TblStock"
        '            Dim StQry As String = "INSERT INTO TblStock (Barcode,StockName,Catg,'" & .Item("pQty") & "' as Qty,SPrice1,SPrice2,Reorder,N'" & ToStore & "' as Store,rKey,SPrice3,SPrice4,DSP1,DSP2,DSP3" &
        '                ",DSP4,UName,FSPrice1,FSPrice2,FSPrice3,FSPrice4,CrStd,D1,D2,D3,D4,PkSale1,PkSale2,PkSale3,PkSale4,FPkSale1,FPkSale2,FPkSale3," &
        '                "FPkSale4,PackSize,sUName,Su2Price1,Su2Price2,Su2Price3,Su3Price1,Su3Price2,Su3Price3,Su4Price1,Su4Price2,Su4Price3,FSu2Price1," &
        '                "FSu2Price2,FSu2Price3,FSu3Price1,FSu3Price2,FSu3Price3,FSu4Price1,FSu4Price2,FSu4Price3,PkUName,SrtSName,SubCatg,BrdnName,isConversion,isConsign) " &
        '                "Select Top(1) Barcode,StockName,Catg,Qty,SPrice1,SPrice2,Reorder,Store,rKey,SPrice3,SPrice4,DSP1,DSP2,DSP3" &
        '                ",DSP4,UName,FSPrice1,FSPrice2,FSPrice3,FSPrice4,CrStd,D1,D2,D3,D4,PkSale1,PkSale2,PkSale3,PkSale4,FPkSale1,FPkSale2,FPkSale3," &
        '                "FPkSale4,PackSize,sUName,Su2Price1,Su2Price2,Su2Price3,Su3Price1, Su3Price2, Su3Price3,Su4Price1,Su4Price2,Su4Price3,FSu2Price1," &
        '                "FSu2Price2,FSu2Price3,FSu3Price1,FSu3Price2,FSu3Price3,FSu4Price1,FSu4Price2,FSu4Price3,PkUName,SrtSName,SubCatg,BrdnName,isConversion,isConsign From TblStock "
        '            Dim uPrice As String = ""
        '            If P_Std = True Then
        '                uPrice = TrnStr_ChPrice(.Item("BCode").ToString, FrmStore)
        '            End If
        '            StQry = StQry & "Where Barcode = N'" & .Item("BCode").ToString & "' and Store = N'" & FrmStore & "' and rKey = '" & RegKey & "'"

        '            Dim StUpd As String = "Update TblStock set Qty= Qty + '" & .Item("pQty") & "'" & uPrice & " Where Barcode = N'" & .Item("BCode").ToString & "' and rKey = '" & RegKey & "' and Store = N'" & ToStore & "';"
        '            M_ = M_ & "IF NOT EXISTS (SELECT Top(1) StockName FROM TblStock WHERE Barcode = N'" & .Item("BCode").ToString & "' AND rKey= '" & RegKey & "' and Store = N'" & ToStore & "') BEGIN "
        '            M_ = M_ & StQry & "  End ELSE " & StUpd

        '            'Dim StQry_Syn As String = StSaveSqlite(.Item("pQty"), ToStore, FrmStore, .Item("BCode").ToString)
        '            'StUpdSqLiteOth = StUpdSqLiteOth & StQry_Syn
        '            'StUpdSqLiteOth = StUpdSqLiteOth & "¢Update TblStock set Qty = Qty + '" & .Item("pQty") & "'" & uPrice & " WHERE UPPER(Barcode) = UPPER('" & .Item("BCode").ToString & "') and UPPER(Store) = UPPER('" & ToStore
        '            'StUpdSqLiteOth = StUpdSqLiteOth & "') and CrStd = '" & .Item("CrStd") & "';¢" & .Item("BCode").ToString & "¢" & ToStore & "¢"
        '            'If GetID_to_String_off("Select Barcode From TblStock  WHERE UPPER(Barcode) = UPPER('" & .Item("BCode").ToString & "') and UPPER(Store) = UPPER('" & ToStore & "') and CrStd = '" & .Item("CrStd") & "'") = "" Then
        '            '    SqLite_Sq = SqLite_Sq & StQry_Syn
        '            'Else
        '            '    SqLite_Sq = SqLite_Sq & "Update TblStock set Qty = Qty + '" & .Item("pQty") & "'" & uPrice & " WHERE UPPER(Barcode) = UPPER('" & .Item("BCode").ToString & "') and UPPER(Store) = UPPER('" & ToStore & "') and CrStd = '" & .Item("CrStd") & "';"
        '            'End If
        '        End If

        '    End With
        'Next
        ''Transfer လုပ်လိုက်တဲ့ Store က barcode မရှိသေးရင် အသစ်အတွက် ဖျက်ထား TblStock update လုပ်ပြီးမှ ထည့်မယ်
        'M_ = M_ & "INSERT INTO TblLog (Action,Usr,rKey,Remark) values (N'Stock Transfer',N'" & LoginUser & "','" & RegKey & "',N'From: " & FrmStore & ", To: " & ToStore & "');"
        ''If Intr_Condi = True Then
        ''M_ = M_ & SqLiteUpdateStock(StUpdSqLiteOth, "TblStockUpd")
        ''M_ = M_ & SqLiteUpdateStock(StUpdSqLiteOth_Line, "TblStockUpd")
        ''If PPriceUpd_Line <> "" Then M_ = M_ & SqLiteUpdateStock(PPriceUpd_Line, "TblStockUpd")
        ''If PPriceUpd_Off <> "" Then M_ = M_ & SqLiteUpdateStock(PPriceUpd_Off, "TblStockUpd")
        ''End If
        ''If c_SleTrans = 1 Then M_ = M_ & InsNoti("ကုန်ပစ္စည်းအပြောင်းအရွှေ့", "From: " & FrmStore & ", To: " & ToStore & ". (" & Noti_ & ")")
        'If M_ <> "" Then
        '    'Dim sale_Exp As Integer = 0
        '    'If dt_Exp.Rows.Count > 0 Then
        '    '    sale_Exp = 1
        '    'End If
        '    'Dim std As Boolean = CheckPRtnExpireReduce(M_, dt_Exp, sale_Exp)
        '    'If std Then
        '    If CreateTBL(M_) = True Then
        '        If SqLite_Sq <> "" Then CreateTBL_Off(SqLite_Sq)
        '        MsgBox("ကုန်ပစ္စည်း ဆိုင် / ဂိုထောင်ပြောင်းပြီးဖြစ်ပါသည်။")
        '        SDgv.Rows.Clear()
        '        dt_Src.Rows.Clear()
        '        txtClrs_2()
        '        txtBarCode.Focus()
        '    End If
        'End If

    End Sub

    'Private Function StSaveSqlite(ByVal qty As Double, ByVal tStore As String, ByVal fStore As String, ByVal bCode As String) As String
    '    Dim StQry_Syn As String = "INSERT INTO TblStock (Barcode,StockName,Catg,Qty,Reorder,Store,UName,CrStd,sUName,D1,D2,D3,"
    '    StQry_Syn = StQry_Syn & "SPrice1,SPrice2,SPrice3,Su2Price1,Su2Price2,Su2Price3,Su3Price1,Su3Price2,Su3Price3,Su4Price1,Su4Price2,Su4Price3,"
    '    StQry_Syn = StQry_Syn & "FSPrice1,FSPrice2,FSPrice3,FSu2Price1,FSu2Price2,FSu2Price3,FSu3Price1,FSu3Price2,FSu3Price3,FSu4Price1," &
    '        "FSu4Price2,FSu4Price3,Price,FPrice,SubCatg,BrdnName) values ('"

    '    Dim ds As New DataSet
    '    ds = New DataSet()
    '    Dim da As SQLiteDataAdapter
    '    Dim strQuery As String = "Select Barcode,StockName,Catg,Qty,Reorder,Store,UName,CrStd,sUName,D1,D2,D3,"
    '    strQuery = strQuery & "SPrice1,SPrice2,SPrice3,Su2Price1,Su2Price2,Su2Price3,Su3Price1,Su3Price2,Su3Price3,Su4Price1,Su4Price2,Su4Price3,FSPrice1,FSPrice2,FSPrice3,"
    '    strQuery = strQuery & "FSu2Price1,FSu2Price2,FSu2Price3,FSu3Price1,FSu3Price2,FSu3Price3,FSu4Price1,FSu4Price2,FSu4Price3,Price,FPrice,SubCatg,BrdnName  From TblStock As S "
    '    strQuery = strQuery & "  WHERE UPPER(Barcode) = UPPER('" & bCode & "') and UPPER(Store) = UPPER('" & fStore & "') LIMIT 1"
    '    da = New SQLiteDataAdapter(strQuery, con_off)
    '    da.Fill(ds, "A")
    '    If ds.Tables("A").Rows().Count > 0 Then
    '        With ds.Tables("A").Rows(0)
    '            StQry_Syn = StQry_Syn & .Item("Barcode").ToString & "','" & .Item("StockName").ToString & "','" & .Item("Catg").ToString & "','" & qty & "','" & .Item("Reorder") & "','" & tStore & "','" & .Item("UName") & "','"
    '            StQry_Syn = StQry_Syn & .Item("CrStd") & "','" & .Item("sUName") & "','" & .Item("D1") & "','" & .Item("D2") & "','" & .Item("D3") & "','" & .Item("SPrice1") & "','" & .Item("SPrice2") & "','" & .Item("SPrice3") & "','"
    '            StQry_Syn = StQry_Syn & .Item("Su2Price1") & "','" & .Item("Su2Price2") & "','" & .Item("Su2Price3") & "','" & .Item("Su3Price1") & "','" & .Item("Su3Price2") & "','" & .Item("Su3Price3") & "','" & .Item("Su4Price1") & "','" & .Item("Su4Price2") & "','"
    '            StQry_Syn = StQry_Syn & .Item("Su4Price3") & "','" & .Item("FSPrice1") & "','" & .Item("FSPrice2") & "','" & .Item("FSPrice3") & "','" & .Item("FSu2Price1") & "','" & .Item("FSu2Price2") & "','" & .Item("FSu2Price3") & "','"
    '            StQry_Syn = StQry_Syn & .Item("FSu3Price1") & "','" & .Item("FSu3Price2") & "','" & .Item("FSu3Price3") & "','" & .Item("FSu4Price1") & "','" & .Item("FSu4Price2") & "','" & .Item("FSu4Price3") & "','" & .Item("Price") & "','" & .Item("FPrice") & "');"
    '        End With
    '        Return StQry_Syn
    '    Else
    '        Return ""
    '    End If
    'End Function
    Private Function TrnStr_ChPrice(ByVal bCode As String, ByVal fStore As String) As String
        Dim rtn As String = ""
        'Dim da As SqlDataAdapter
        'Dim ds As New DataSet
        'Dim Sq As String = "SELECT Top(1) SPrice1,SPrice2,SPrice3,Su2Price1,Su2Price2,Su2Price3,Su3Price1,Su3Price2,Su3Price3,Su4Price1,Su4Price2,Su4Price3,"
        'Sq = Sq & "FSPrice1,FSPrice2,FSPrice3,FSu2Price1,FSu2Price2,FSu2Price3,FSu3Price1,FSu3Price2,FSu3Price3,FSu4Price1,FSu4Price2,FSu4Price3 FROM TblStock "
        'Sq = Sq & "Where Barcode = N'" & bCode & "' and Store = N'" & fStore & "' and rKey = '" & RegKey & "'"
        'da = New SqlDataAdapter(Sq, conn)
        'da.Fill(ds, "E")
        'If ds.Tables("E").Rows().Count > 0 Then
        '    With ds.Tables("E").Rows(0)
        Dim dt As DataTable
        dt = Api_DtTable("http://" & ApiUrl & "/api/Sale/TrnStr_ChPrice/" & DbName & "/" & bCode & "/" & fStore & "/" & RegKey)
        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
            With dt.Rows(0)
                rtn = rtn & ",SPrice1 = '" & .Item("SPrice1") & "',SPrice2 = '" & .Item("SPrice2") & "',SPrice3 = '" & .Item("SPrice3") & "',Su2Price1 = '" & .Item("Su2Price1")
                rtn = rtn & "',Su2Price2 = '" & .Item("Su2Price2") & "',Su2Price3 = '" & .Item("Su2Price3") & "',Su3Price1 = '" & .Item("Su3Price1") & "',Su3Price2 = '" & .Item("Su3Price2")
                rtn = rtn & "',Su3Price3 = '" & .Item("Su3Price3") & "',Su4Price1 = '" & .Item("Su4Price1") & "',Su4Price2 = '" & .Item("Su4Price2") & "',Su4Price3 = '" & .Item("Su4Price3")
                rtn = rtn & "',FSPrice1 = '" & .Item("FSPrice1") & "',FSPrice2 = '" & .Item("FSPrice2") & "',FSPrice3 = '" & .Item("FSPrice3") & "',FSu2Price1 = '" & .Item("FSu2Price1")
                rtn = rtn & "',FSu2Price2 = '" & .Item("FSu2Price2") & "',FSu2Price3 = '" & .Item("FSu2Price3") & "',FSu3Price1 = '" & .Item("FSu3Price1") & "',FSu3Price2 = '" & .Item("FSu3Price2")
                rtn = rtn & "',FSu3Price3 = '" & .Item("FSu3Price3") & "',FSu4Price1 = '" & .Item("FSu4Price1") & "',FSu4Price2 = '" & .Item("FSu4Price2") & "',FSu4Price3 = '" & .Item("FSu4Price3") & "'"
            End With
        End If
        Return rtn
    End Function
    Public Sub CallSaveDraft(ByVal val As String, ByVal CName As String, ByVal d_cid As String)
        dt_Src.Rows.Clear()
        'Dim da As SqlDataAdapter
        'Dim ds As New DataSet
        'da = New SqlDataAdapter("SELECT * FROM TblSSaveDraft As S Where VrNo = N'" & val & "'", conn)
        'da.Fill(ds, "E")
        'If ds.Tables("E").Rows().Count > 0 Then
        '    For j As Integer = 0 To ds.Tables("E").Rows().Count - 1
        '        With ds.Tables("E").Rows(j)

        'Dim dt As DataTable
        'dt = Api_DtTable("http://" & ApiUrl & "/api/Sale/CallSaveDraft/" & DbName & "/" & val & "/" & RegKey)

        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("VrNo") = val
        Dim jsonToSend As String = jsonObject.ToString()
        Dim dt As DataTable
        Dim api As ApiResult = PostJsonToApi_DT("Sale/CallSaveDraft_2", jsonToSend)
        If api.Success Then
            dt = api.Table
        Else
            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
            Exit Sub
        End If

        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
            For j As Integer = 0 To dt.Rows().Count - 1
                With dt.Rows(j)
                    dt_Src.Rows.Add(New Object() {dt_Src.Rows.Count + 1, .Item("StockName").ToString, .Item("dQty"), .Item("BCode").ToString,
                                                .Item("Catg").ToString, .Item("Discount"), .Item("DpyPrice"), .Item("Total").ToString,
                                             .Item("duPriceName").ToString, .Item("uFormula").ToString, .Item("Store").ToString, .Item("SaleType").ToString,
                                             .Item("Services").ToString, .Item("CrStd"), .Item("UName").ToString, .Item("sUName").ToString,
                                            .Item("pQty"), .Item("sQty"), .Item("oPrice"), .Item("SaveSuName").ToString, .Item("SaveSuQtyFList").ToString,
                                            .Item("SaveSuQty").ToString, .Item("ExpDate").ToString, .Item("ChkCgPrice"), .Item("SubCatg"), .Item("BrdnName"),
                                            .Item("isConsign"), .Item("TaxRate"), .Item("isFOC")}) 'ChkCgPrice
                End With
            Next
            'TaxRate,isFOC


            Dim c_ As Integer = ChangeNumber(d_cid)
            If c_ > 0 Then
                CustID = c_
                lbl_CustomerName.Text = GetID_to_String_off("Select CName From TblCProfile Where AID = '" & CustID & "' LIMIT 1")
                Btn_New.BackgroundImage = My.Resources.added_customer 'img_Sale_CAdd
            Else
                CustID = 0
                CustName = ""
                lbl_CustomerName.Text = ""
                Btn_New.BackgroundImage = My.Resources.add_customer ' img_Sale_C
            End If

            AddingToDgv()
            txtClrs_2()
            GetTota()
            MsgBox("Draft Call Complete")
        End If
    End Sub
    Public Function GetVrNo(ByVal i_Std As Integer)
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
        Dim Pre_ As String = ""
        Try
            If i_Std = 1 Then
                'Dim a As String = "Select Top(1) StartNum,FORMAT(GETDATE(), 'yyyy-MM-dd') AS FormattedDateTime  From  TblStore  Where rKey = '" & RegKey & "' and Store = N'" & LoginStore & "'"
                'Dim get2() As String = GetData2valFromApi("http://" & ApiUrl & "/api/Sale/GetVrNo/" & DbName & "/" & RegKey & "/" & LoginStore)

                Dim g1 As Integer = 0
                Dim g2 As String = Today.ToString("yyyy-MM-dd")
                Dim jsonObject As New JObject()
                jsonObject("RegKey") = RegKey
                jsonObject("LoginStore") = LoginStore
                Dim jsonToSend As String = jsonObject.ToString()
                Dim api As ApiResult = PostJsonToApi_DT("Sale/GetVrNo_2", jsonToSend)
                If api.Success Then
                    g1 = ChangeNumber(api.val_1)
                    g2 = api.val_2
                End If

                StVr = g1 + 1 ' ChangeNumber(get2(0)) + 1
                LoginDate = g2 ' get2(1)
            Else
                StVr = GetString_to_ID_off("Select StartNum From  TblStore  Where  Store = '" & LoginStore & "' LIMIT 1") + 1
                Pre_ = "off."
            End If
        Catch ex As Exception
            Pre_ = "off."
        End Try
        Return Pre_ & LoginDate.ToString("yyyy-MM-dd") & "." & AcNo & "." & Now.TimeOfDay.Hours & Now.TimeOfDay.Minutes & Now.TimeOfDay.Seconds & "." & CaNo & "." & StVr
    End Function

    Private Function GenerateChar() As String
        Dim str As String = "ABCDEFGHIJKLMNOPQRSTUVWXYZ"
        Dim rnd As New Random(Date.Now.Millisecond)
        Dim index As Int32 = rnd.Next(0, str.Length - 1)
        Dim rndChar As Char = str(index)
        Return rndChar
    End Function
    Public Sub SaveSale(ByVal P_lbl() As String, ByVal P_Dta() As String, ByVal P_Vr() As String, ByVal Prt As Boolean, ByVal PrtPrv As Boolean,
                        ByVal bankName As String, ByVal _CashAmt As Double, ByVal _BnkAmt As Double, ByVal _CrdAmt As Double, ByVal DliAID As Integer,
                        ByVal DMenAID As Integer, ByVal DliCashType As String, ByVal DeliPick As Integer, ByVal isCrdSale As Integer, ByVal dueDate As String, ByVal _NetCrdSaleAmt As Double)
        Try
            If IsConnectedToInternet() = False And Intr_Condi = True Then
                Dim result As DialogResult = MessageBox.Show("internet connection မရှိပါ/ ပြန်လည်ချိတ်ဆက်ပါ။ Logout လုပ်ပြီး Oflline အရောင်းလုပ်မည် Press(Yes), Internet ရသည်အထိစောင့်နေမည် Press(No)!", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                Select Case result
                    Case DialogResult.Yes
                        Intr_Condi = False
                        End
                    Case DialogResult.No
                        Exit Sub
                End Select
            End If

            Dim isFIFOUsed As Integer = 0
            Dim isLifoUsed As Integer = 0
            If St_GpCalculationType = 2 Then isFIFOUsed = 1
            If St_GpCalculationType = 3 Then isLifoUsed = 1

            Dim SaleTime As String = Now.TimeOfDay.ToString
            Dim pickSql As String = ""
            Dim pickData As String = ""
            Dim dliRmk As String = P_Vr(6)
            Dim dliCTRmk As String = P_Vr(8)
            Dim dueD_Clm As String = ""
            txtBarCode.Enabled = False
            Prt_Vr_DGV_2.Rows.Clear()
            Prt_Vr_DGV.Rows.Clear()
            Dim SaleType As Integer = 1
            If Intr_Condi = False Then SaleType = 2
            P_Vr(3) = GetVrNo(SaleType)

            Dim T_Per As Double = 0
            Dim Di As Double = ChangeNumber(P_Dta(1))
            Dim SrvStd As Boolean = False
            Dim Online_Sale As String = ""
            Dim Offline_Sale As String = ""
            Dim Offline_Sale2 As String = ""
            Dim Sqlite_Qry As String = ""
            Dim orderListnew As New List(Of Dictionary(Of String, String))()
            Dim jsonObjectnew As New JObject()
            For Each row As DataRow In dt_Src.Rows
                Dim map As New Dictionary(Of String, String)()
                map("isFOC") = row("isFOC").ToString()
                map("DpyPrice") = row("DpyPrice").ToString()
                map("Discount") = row("Discount").ToString()
                map("Total") = row("Total").ToString()
                map("sQty") = row("sQty").ToString()
                map("StockName") = row("StockName").ToString()
                map("dQty") = row("dQty").ToString()
                map("pUName") = row("pUName").ToString()
                map("uFormula") = row("uFormula").ToString()
                map("duPriceName") = row("duPriceName").ToString()
                map("sUName") = row("sUName").ToString()
                map("BCode") = row("BCode").ToString()
                map("isConsign") = row("isConsign").ToString()
                map("pQty") = row("pQty").ToString()
                map("oPrice") = row("oPrice").ToString()
                map("TaxRate") = row("TaxRate").ToString()
                map("Services") = row("Services").ToString()
                map("ExpDate") = row("ExpDate").ToString()
                map("Store") = row("Store").ToString()
                map("Catg") = row("Catg").ToString()
                map("StockName") = row("StockName").ToString()
                map("SaleType") = row("SaleType").ToString()
                map("SaveSuName") = row("SaveSuName").ToString()
                map("SaveSuQtyFList") = row("SaveSuQtyFList").ToString()
                map("SaveSuQty") = row("SaveSuQty").ToString()
                map("SubCatg") = row("SubCatg").ToString()
                map("BrdnName") = row("BrdnName").ToString()
                map("CrStd") = row("CrStd").ToString()
                If row("Services").ToString = "1" Then
                    Dim Std As String = GetID_to_String_off("SELECT SName FROM TblServices  WHERE UPPER(SName )= UPPER('" &
                                                      row("StockName").ToString & "') LIMIT 1")
                    If Std = "" Then
                        Sqlite_Qry = Sqlite_Qry & "INSERT INTO TblServices (SName,Price,UName) values ('" &
                               row("StockName").ToString & "','" & row("oPrice").ToString & "','" & row("uFormula").ToString & "');"
                        SrvStd = True
                    End If
                End If
                If SaleType = 2 Then
                    If is_ExpiredUsed Then Sqlite_Qry = Sqlite_Qry & GetPPrice_offExp(row("BCode").ToString, row("pQty"), row("Store").ToString, row("ExpDate").ToString)
                    If is_ImeiUsed Then
                        Sqlite_Qry = Sqlite_Qry & "Delete From TblStockIMEI Where  IMEI = '" & row("ExpDate").ToString & "' and Barcode = '" &
                          row("BCode").ToString() & "' and Store = '" + row("Store").ToString() & "';"
                    End If
                    Sqlite_Qry = Sqlite_Qry & "UPDATE TblStock SET Qty= Qty - '" & row("pQty") & "' WHERE Barcode = '" & row("BCode").ToString & "' and Store = '" &
                        row("Store").ToString & "' and CrStd = '" & row("CrStd") & "';"
                End If
                orderListnew.Add(map)
            Next
            jsonObjectnew("rkey") = RegKey
            jsonObjectnew("SaleTime") = SaleTime
            jsonObjectnew("dueDate") = dueDate
            jsonObjectnew("Std_Currency") = Std_Currency.ToString
            jsonObjectnew("LoginStore") = LoginStore
            jsonObjectnew("bankName") = bankName
            jsonObjectnew("LoginCashAccount") = LoginCashAccount
            jsonObjectnew("LoginUser") = LoginUser
            jsonObjectnew("Selected_SalePerson") = Selected_SalePerson
            jsonObjectnew("DliCashType") = DliCashType
            jsonObjectnew("LoginDate") = LoginDate
            jsonObjectnew("Machinetype") = "Pc"
            jsonObjectnew("isFIFOUsed") = isFIFOUsed.ToString
            jsonObjectnew("isLifoUsed") = isLifoUsed.ToString
            jsonObjectnew("RegAcNo") = RegAcNo
            jsonObjectnew("DoDisEnter") = DoDisEnter
            jsonObjectnew("is_Consigment") = is_Consigment
            jsonObjectnew("is_ExpiredUsed") = is_ExpiredUsed
            jsonObjectnew("is_ImeiUsed") = is_ImeiUsed
            jsonObjectnew("_CashAmt") = _CashAmt
            jsonObjectnew("_BnkAmt") = _BnkAmt
            jsonObjectnew("_NetCrdSaleAmt") = _NetCrdSaleAmt
            jsonObjectnew("Currency_Rate") = Currency_Rate ' isAppInRealWorkflow
            jsonObjectnew("DeliPick") = DeliPick
            jsonObjectnew("isCrdSale") = isCrdSale
            jsonObjectnew("DliAID") = DliAID
            jsonObjectnew("DMenAID") = DMenAID
            jsonObjectnew("CustID") = CustID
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
            If SaleType = 2 Then Sqlite_Qry = Sqlite_Qry & "Update TblStore Set StartNum = StartNum + '1' where  Store = '" & LoginStore & "';"
            Dim CompleteStd As Boolean = False
            Select Case SaleType
                Case 1
                    Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/SaveSale", jsonToSendnew)
                    If responseDictnew.ContainsKey("message") Then
                        CompleteStd = responseDictnew("std")
                    End If
                Case 2
                    CompleteStd = SaveOfflineSale(jsonToSendnew, "TblOffSale")
                Case 3
                    Exit Sub
            End Select
            If SaleType = 1 And CompleteStd = False Then
                CompleteStd = SaveOfflineSale(jsonToSendnew, "TblOffSale")
            End If
            'end 
            If CompleteStd = True Then
                If Sqlite_Qry <> "" Then CreateTBL_Off(Sqlite_Qry)
                If Prt = True Then
                    AddToVrDGV() 'If dt.Rows(0).Item("L_Tax").ToString <> "" Then VouFooterList.Add(Tuple.Create(dt.Rows(0).Item("L_Tax").ToString, dt.Rows(0).Item("D_Tax").ToString, False))
                    Global_Print(P_lbl, P_Dta, P_Vr, PrtPrv, x_PrinterName, x_CrPrintVrSize, P_Vr(0)) ' Android ကိုပြောရန် empty ဆိုရင် Print မှာ မပါ
                End If
                Me.Cursor = Cursors.Arrow
                MsgBox("Sale Complete!")
                SDgv.Rows.Clear()
                dt_Src.Rows.Clear()
                dt_TSUPrice.Rows.Clear()
                If is_ExpiredUsed = True Or is_ImeiUsed = True Then
                    cboExpDate.DataSource = Nothing
                    cboExpDate.Text = ""
                End If
                DoDisEnter = False
                txtClrs_2()
                tx_Price.Text = "0"
                tx_Total.Text = "0"
                lbl_Qty.Text = "0"
                txtoPrice.Text = "0"
                txtQty.Text = "0"
                txtGTotal.Text = "0"
                txtItDiscount.Text = "0"
                txtQty.Enabled = True
                txtClrs_sUnit()
                CustID = 0
                CustName = ""
                lbl_CustomerName.Text = ""
                Btn_New.BackgroundImage = My.Resources.add_customer
                If SrvStd = True Then
                    LoadSrvName()
                End If
                'If SaleType = 1 Then
                '    Dim ChkInt As String = ChkLoginUserStd()
                '    If ChkInt <> "" Then
                '        If ChkInt = "Internet connection မရပါ။" Then
                '            MsgBox(ChkInt)
                '            Exit Sub
                '        Else
                '            MsgBox(ChkInt)
                '            End
                '        End If
                '    End If
                'End If
            Else
                MsgBox("Sale not complete!")
            End If
        Catch Ex As Exception
            MsgBox("Internet connection error. " & Ex.Message)
            Me.Cursor = Cursors.Arrow
        End Try
        Me.Cursor = Cursors.Arrow
        txtBarCode.Enabled = True
        txtBarCode.Text = ""
        txtBarCode.Focus()
    End Sub
    'Public Sub SaveSale(ByVal P_lbl() As String, ByVal P_Dta() As String, ByVal P_Vr() As String, ByVal Prt As Boolean, ByVal PrtPrv As Boolean,
    '                    ByVal bankName As String, ByVal _CashAmt As Double, ByVal _BnkAmt As Double, ByVal _CrdAmt As Double, ByVal DliAID As Integer,
    '                    ByVal DMenAID As Integer, ByVal DliCashType As String, ByVal DeliPick As Integer, ByVal isCrdSale As Integer, ByVal dueDate As String)
    '    Try
    '        If IsConnectedToInternet() = False And Intr_Condi = True Then
    '            Dim result As DialogResult = MessageBox.Show("internet connection မရှိပါ/ ပြန်လည်ချိတ်ဆက်ပါ။ Logout လုပ်ပြီး Oflline အရောင်းလုပ်မည် Press(Yes), Internet ရသည်အထိစောင့်နေမည် Press(No)!", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '            Select Case result
    '                Case DialogResult.Yes
    '                    Intr_Condi = False
    '                    End
    '                    'UC_ShopClose.Close_ShopFunction()
    '                Case DialogResult.No
    '                    Exit Sub
    '            End Select
    '        End If
    '        'Offline Sale အတွက် ထည့် စဉ်းစာရန် မပါသေး
    '        'Offline Sale ရောင်းတဲ့ အခါ imei နဲ့ ExpDate နုတ်တာကို ထည့်မစဉ်စားပါ - SF အဝင် / အထွက် မှာ imei နဲ့ exp Date down မယ်
    '        'Dim dt_Consign As New DataTable()
    '        'dt_Consign.Columns.Add("Barcode", GetType(String))
    '        'dt_Consign.Columns.Add("Qty", GetType(Double))
    '        'dt_Consign.Columns.Add("Store", GetType(String))
    '        'dt_Consign.Columns.Add("rKey", GetType(String))
    '        ''===========================================
    '        'Dim dt_Exp As New DataTable()
    '        'dt_Exp.Columns.Add("Barcode", GetType(String))
    '        'dt_Exp.Columns.Add("Qty", GetType(Double))
    '        'dt_Exp.Columns.Add("Store", GetType(String))
    '        'dt_Exp.Columns.Add("rKey", GetType(String))
    '        'dt_Exp.Columns.Add("ExpDate", GetType(String))
    '        '=========================================
    '        Dim isFIFOUsed As Integer = 0
    '        If St_GpCalculationType = 2 Then isFIFOUsed = 1
    '        Dim SaleTime As String = Now.TimeOfDay.ToString
    '        Dim pickSql As String = ""
    '        Dim pickData As String = ""
    '        'If DeliPick = 1 Then
    '        '    pickSql = "pDate,pTime,"
    '        '    pickData = "'" & Today.Date & "','" & SaleTime & "',"
    '        'End If
    '        Dim dliRmk As String = P_Vr(6)
    '        Dim dliCTRmk As String = P_Vr(8)
    '        Dim dueD_Clm As String = ""
    '        'If dueDate <> "" Then dueD_Clm = "dueDay,"

    '        txtBarCode.Enabled = False
    '        Prt_Vr_DGV_2.Rows.Clear()
    '        Prt_Vr_DGV.Rows.Clear()
    '        Dim SaleType As Integer = 1
    '        If Intr_Condi = False Then SaleType = 2

    '        P_Vr(3) = GetVrNo(SaleType)
    '        Me.Cursor = Cursors.WaitCursor
    '        Dim T_Per As Double = 0
    '        Dim Di As Double = ChangeNumber(P_Dta(1))
    '        Dim SrvStd As Boolean = False
    '        Dim Online_Sale As String = ""
    '        Dim Offline_Sale As String = ""
    '        Dim Offline_Sale2 As String = ""
    '        Dim Sqlite_Qry As String = ""
    '        Dim orderListnew As New List(Of Dictionary(Of String, String))()
    '        Dim jsonObjectnew As New JObject()
    '        For Each row As DataRow In dt_Src.Rows
    '            Dim map As New Dictionary(Of String, String)()
    '            map("isFOC") = row("isFOC").ToString()
    '            map("DpyPrice") = row("DpyPrice").ToString()
    '            map("Discount") = row("Discount").ToString()
    '            map("Total") = row("Total").ToString()
    '            map("sQty") = row("sQty").ToString()
    '            map("StockName") = row("StockName").ToString()
    '            map("dQty") = row("dQty").ToString()
    '            map("pUName") = row("pUName").ToString()
    '            map("uFormula") = row("uFormula").ToString()
    '            map("duPriceName") = row("duPriceName").ToString()
    '            map("sUName") = row("sUName").ToString()
    '            map("BCode") = row("BCode").ToString()
    '            map("isConsign") = row("isConsign").ToString()
    '            map("pQty") = row("pQty").ToString()
    '            map("oPrice") = row("oPrice").ToString()
    '            map("TaxRate") = row("TaxRate").ToString()
    '            map("Services") = row("Services").ToString()
    '            map("ExpDate") = row("ExpDate").ToString()
    '            map("Store") = row("Store").ToString()
    '            map("Catg") = row("Catg").ToString()
    '            map("StockName") = row("StockName").ToString()
    '            map("SaleType") = row("SaleType").ToString()
    '            map("SaveSuName") = row("SaveSuName").ToString()
    '            map("SaveSuQtyFList") = row("SaveSuQtyFList").ToString()
    '            map("SaveSuQty") = row("SaveSuQty").ToString()
    '            map("SubCatg") = row("SubCatg").ToString()
    '            map("BrdnName") = row("BrdnName").ToString()
    '            map("CrStd") = row("CrStd").ToString()
    '            If row("Services").ToString = "1" Then
    '                Dim Std As String = GetID_to_String_off("SELECT SName FROM TblServices  WHERE UPPER(SName )= UPPER('" &
    '                                                  row("StockName").ToString & "') LIMIT 1")
    '                If Std = "" Then
    '                    Sqlite_Qry = Sqlite_Qry & "INSERT INTO TblServices (SName,Price,UName) values ('" &
    '                           row("StockName").ToString & "','" & row("oPrice").ToString & "','" & row("uFormula").ToString & "');"
    '                    SrvStd = True
    '                End If
    '            End If

    '            'Dim Upd_Stock As String = 
    '            'Offline_Sale2 = Offline_Sale2 & Upd_Stock & "§" & row("pQty").ToString & "§" & row("BCode").ToString & "§" & row("Store").ToString & "§" & row("ExpDate").ToString & "£" ' ဖျက်သင့်

    '            If SaleType = 2 Then
    '                'TblStockIMEI နဲ့ TblPurchasePrice ထဲ က အရေအတွက်နုတ်မယ်
    '                If is_ExpiredUsed Then Sqlite_Qry = Sqlite_Qry & GetPPrice_offExp(row("BCode").ToString, row("pQty"), row("Store").ToString, row("ExpDate").ToString)
    '                If is_ImeiUsed Then
    '                    Sqlite_Qry = Sqlite_Qry & "Delete From TblStockIMEI Where  IMEI = '" & row("ExpDate").GetString() & "' and Barcode = '" &
    '                      row("BCode").GetString() & "' and Store = '" + row("Store").GetString() & "';"
    '                End If

    '                Sqlite_Qry = Sqlite_Qry & "UPDATE TblStock SET Qty= Qty - '" & row("pQty") & "' WHERE Barcode = '" & row("BCode").ToString & "' and Store = '" &
    '                    row("Store").ToString & "' and CrStd = '" & row("CrStd") & "';"
    '            End If
    '            orderListnew.Add(map)
    '        Next

    '        jsonObjectnew("rkey") = RegKey
    '        jsonObjectnew("SaleTime") = SaleTime
    '        jsonObjectnew("dueDate") = dueDate
    '        jsonObjectnew("Std_Currency") = Std_Currency.ToString
    '        jsonObjectnew("LoginStore") = LoginStore
    '        jsonObjectnew("bankName") = bankName
    '        jsonObjectnew("LoginCashAccount") = LoginCashAccount
    '        jsonObjectnew("LoginUser") = LoginUser
    '        jsonObjectnew("Selected_SalePerson") = Selected_SalePerson
    '        jsonObjectnew("DliCashType") = DliCashType
    '        jsonObjectnew("LoginDate") = LoginDate
    '        jsonObjectnew("Machinetype") = "Pc"

    '        jsonObjectnew("isFIFOUsed") = isFIFOUsed.ToString
    '        jsonObjectnew("RegAcNo") = RegAcNo
    '        jsonObjectnew("DoDisEnter") = DoDisEnter
    '        jsonObjectnew("is_Consigment") = is_Consigment
    '        jsonObjectnew("is_ExpiredUsed") = is_ExpiredUsed
    '        jsonObjectnew("is_ImeiUsed") = is_ImeiUsed
    '        jsonObjectnew("_CashAmt") = _CashAmt
    '        jsonObjectnew("_BnkAmt") = _BnkAmt
    '        jsonObjectnew("Currency_Rate") = Currency_Rate ' isAppInRealWorkflow
    '        jsonObjectnew("DeliPick") = DeliPick ' isAppInRealWorkflow
    '        jsonObjectnew("isCrdSale") = isCrdSale ' isAppInRealWorkflow
    '        jsonObjectnew("DliAID") = DliAID ' isAppInRealWorkflow
    '        jsonObjectnew("DMenAID") = DMenAID ' isAppInRealWorkflow
    '        jsonObjectnew("CustID") = CustID ' isAppInRealWorkflow
    '        Dim P_lbllist As New List(Of Dictionary(Of String, String))()
    '        Dim P_Dtalist As New List(Of Dictionary(Of String, String))()
    '        Dim P_Vrlist As New List(Of Dictionary(Of String, String))()
    '        For Each lbl As String In P_lbl
    '            Dim dict As New Dictionary(Of String, String)()
    '            dict("Label") = lbl
    '            P_lbllist.Add(dict)
    '        Next
    '        For Each lbl As String In P_Dta
    '            Dim dict As New Dictionary(Of String, String)()
    '            dict("Label") = lbl
    '            P_Dtalist.Add(dict)
    '        Next
    '        For Each lbl As String In P_Vr
    '            Dim dict As New Dictionary(Of String, String)()
    '            dict("Label") = lbl
    '            P_Vrlist.Add(dict)
    '        Next
    '        jsonObjectnew("P_lbllist") = JArray.FromObject(P_lbllist)
    '        jsonObjectnew("P_Dtalist") = JArray.FromObject(P_Dtalist)
    '        jsonObjectnew("P_Vrlist") = JArray.FromObject(P_Vrlist)
    '        jsonObjectnew("address") = JArray.FromObject(orderListnew)
    '        Dim jsonToSendnew As String = jsonObjectnew.ToString()

    '        'For i As Integer = 0 To dt_Src.Rows.Count - 1
    '        '    With dt_Src.Rows(i)
    '        '        Dim M_ As String = ""
    '        '        Dim DlyDRate As Double = 0
    '        '        If .Item("isFOC") = 0 Then DlyDRate = ((.Item("DpyPrice") * ChangeNumber(.Item("Discount").ToString)) / 100)
    '        '        Dim DlyTotal As String = Tpc(.Item("Total") - (DlyDRate * .Item("sQty")))
    '        '        Dim DlyDisAmt As String = Tpc(DlyDRate * .Item("sQty"))
    '        '        If DoDisEnter = True Then
    '        '            DlyTotal = Tpc(.Item("DpyPrice") * .Item("sQty"))
    '        '        Else
    '        '            DlyTotal = Tpc(.Item("Total") - (DlyDRate * .Item("sQty")))
    '        '        End If
    '        '        Dim strFoc As String = ""
    '        '        If .Item("isFOC") = 1 Then strFoc = " (FOC)"

    '        '        M_ = M_ & "INSERT INTO TblRePrint (Description,Qty,Price,Discount,Amount,VrNo,DTime,CName,CAddress,CPh,Cashier," &
    '        '         "pUName,rpType,uFormula,duPriceName,sQty,sUName,rKey,dliRmk,dliCTRmk,isFOC," &
    '        '         "L_SubTotal, L_Discount, L_FOC, L_Tax, L_Total, L_Cash, L_Change, L_PrvAmt, L_TotalRemain," &
    '        '         "D_SubTotal, D_Discount, D_FOC, D_Tax, D_Total, D_Cash, D_Change, D_PrvAmt, D_TotalRemain) values (N'" &
    '        '         .Item("StockName").ToString & "',N'" & .Item("dQty").ToString & "',N'" & Tp(.Item("DpyPrice")) & "',N'" & DlyDisAmt & "',N'" & DlyTotal &
    '        '         "',N'" & P_Vr(3) & "',N'" & P_Vr(4) & "',N'" & P_Vr(0) & "',N'" & P_Vr(1) & "',N'" & P_Vr(2) & "',N'" & P_Vr(5) & "',N'" &
    '        '          .Item("pUName").ToString & "','Pc',N'" & .Item("uFormula").ToString & "',N'" & .Item("duPriceName").ToString & "','" &
    '        '        .Item("sQty").ToString & "',N'" & .Item("sUName").ToString & "',N'" & RegKey & "',N'" &
    '        '        dliRmk & "',N'" & dliCTRmk & "','" & .Item("isFOC") & "',N'" & P_lbl(0) & "',N'" & P_lbl(1) & "',N'" & P_lbl(2) & "',N'" & P_lbl(3) &
    '        '        "',N'" & P_lbl(4) & "',N'" & P_lbl(5) & "',N'" & P_lbl(6) & "',N'" & P_lbl(7) & "',N'" & P_lbl(8) & "',N'" & P_Dta(0) & "',N'" &
    '        '        P_Dta(1) & "',N'" & P_Dta(2) & "',N'" & P_Dta(3) & "',N'" & P_Dta(4) & "',N'" & P_Dta(5) & "',N'" & P_Dta(6) & "',N'" &
    '        '        P_Dta(7) & "',N'" & P_Dta(8) & "');"

    '        '        Dim FifiPrice As String = ""
    '        '        If .Item("BCode").ToString <> "" Then
    '        '            If .Item("isConsign") = 1 And is_Consigment Then
    '        '                dt_Consign.Rows.Add(.Item("BCode").ToString, .Item("pQty"), LoginStore, RegKey)
    '        '            End If
    '        '        End If
    '        '        Dim DRate As Double = 0
    '        '        If .Item("isFOC") = 0 Then DRate = ((.Item("oPrice") * ChangeNumber(.Item("Discount").ToString)) / 100)
    '        '        Dim TaxRate As Double = .Item("TaxRate")
    '        '        Dim PseQty As Double = ChangeNumber(.Item("pQty").ToString)
    '        '        If .Item("Services").ToString = "1" Then PseQty = 0
    '        '        Dim expClm As String = ""
    '        '        Dim expDta As String = ""
    '        '        If is_ExpiredUsed = True Then
    '        '            If .Item("ExpDate").ToString <> "" And .Item("Services").ToString <> "1" And .Item("BCode").ToString <> "" Then
    '        '                expClm = ",ExpDate"
    '        '                dt_Exp.Rows.Add(.Item("BCode").ToString, .Item("pQty"), .Item("Store").ToString, RegKey, .Item("ExpDate").ToString)
    '        '                Try
    '        '                    Dim dtd() As String = .Item("ExpDate").ToString.Split("/")
    '        '                    Dim xmlDate_0 = New DateTime(dtd(2), dtd(1), dtd(0))
    '        '                    expDta = ",'" & xmlDate_0 & "'"
    '        '                Catch ex As Exception
    '        '                    expDta = ",'" & .Item("ExpDate").ToString & "'"
    '        '                End Try
    '        '            End If
    '        '        ElseIf is_ImeiUsed = True Then
    '        '            If .Item("ExpDate").ToString <> "" And .Item("Services").ToString <> "1" And .Item("BCode").ToString <> "" Then
    '        '                expClm = ",IMEI"
    '        '                expDta = ",N'" & .Item("ExpDate").ToString & "'"
    '        '                M_ = M_ & "Delete From TblStockIMEI Where rKey = '" & RegKey & "' and IMEI = N'" & .Item("ExpDate").ToString & "' and Barcode = N'" & .Item("BCode").ToString &
    '        '                    "' and Store = N'" & .Item("Store").ToString & "';"
    '        '            End If
    '        '        End If

    '        '        Dim s_paid_c As Double = 0
    '        '        If isCrdSale = 1 And i = 0 Then s_paid_c = _CashAmt + _BnkAmt
    '        '        M_ = M_ & "INSERT INTO TblSale (IDate,VNo,Barcode,StockName,Catg,Qty,Price,Store,CID,Discount,SaleType,Tax,UName,bankName," &
    '        '            "Counter,Cashier,uFormula,duPriceName,dQty,pQty,sUName,SaveSuName,SaveSuQtyFList,SaveSuQty,rKey" & expClm &
    '        '            ",Staff,VrPaid,SubCatg,BrdnName,DliAID,DMenAID,DliCashType,dliRmk,isPick,isCrdSale,Device," &
    '        '            pickSql & dueD_Clm & "Town,Division,isConsign,isFOC,Std_Currency, Currency_Rate,isFIFOUsed) values ('" & 'TaxRate
    '        '            LoginDate & "',N'" & P_Vr(3) & "',N'" & .Item("BCode").ToString & "',N'" & .Item("StockName").ToString & "',N'" & .Item("Catg").ToString & "','" &
    '        '            .Item("sQty") & "','" & .Item("DpyPrice") & "',N'" & .Item("Store").ToString & "','" & CustID & "','" & DRate & "',N'" & .Item("SaleType").ToString &
    '        '            "','" & TaxRate & "',N'" & .Item("pUName").ToString & "',N'" & bankName & "',N'" & LoginCashAccount & "',N'" & LoginUser & "',N'" &
    '        '            .Item("uFormula").ToString & "',N'" & .Item("duPriceName").ToString & "',N'" & .Item("dQty").ToString & "','" & PseQty & "',N'" & .Item("sUName").ToString & "',N'" &
    '        '            .Item("SaveSuName").ToString & "',N'" & .Item("SaveSuQtyFList").ToString & "',N'" & .Item("SaveSuQty").ToString & "','" & RegKey &
    '        '            "'" & expDta & ",N'" & Selected_SalePerson & "','" & s_paid_c & "',N'" & .Item("SubCatg").ToString & "',N'" & .Item("BrdnName").ToString &
    '        '            "','" & DliAID & "','" & DMenAID & "',N'" & DliCashType & "',N'" & dliRmk & "','" & DeliPick & "','" & isCrdSale & "','Pc'," &
    '        '            pickData & dueDate & "N'" & P_Vr(9) & "',N'" & P_Vr(10) & "','" & .Item("isConsign") & "','" & .Item("isFOC") & "',N'" & Std_Currency &
    '        '            "','" & Currency_Rate & "','" & isFIFOUsed & "');"

    '        '        If .Item("Services").ToString = "1" Then
    '        '            M_ = M_ & "IF NOT EXISTS (SELECT Top(1) SName FROM TblServices"
    '        '            M_ = M_ & " WHERE SName = N'" & .Item("StockName").ToString & "' AND rKey= '" & RegKey & "') BEGIN INSERT INTO TblServices (SName,Price,UName,rKey) values (N'"
    '        '            M_ = M_ & .Item("StockName").ToString & "','" & .Item("oPrice") & "',N'" & .Item("pUName").ToString & "','" & RegKey & "') End;"

    '        '            'ToSave SQLite
    '        '            Dim Std As String = GetID_to_String_off("SELECT SName FROM TblServices  WHERE UPPER(SName )= UPPER('" &
    '        '                                           .Item("StockName").ToString & "') LIMIT 1")
    '        '            If Std = "" Then
    '        '                Sqlite_Qry = Sqlite_Qry & "INSERT INTO TblServices (SName,Price,UName) values ('" &
    '        '                    .Item("StockName").ToString & "','" & .Item("oPrice").ToString & "','" & .Item("pUName").ToString & "');"
    '        '            End If
    '        '            SrvStd = True
    '        '        End If

    '        '        Dim Upd_Stock As String = "UPDATE TblStock SET Qty= Round(Qty - '" & .Item("pQty") & "',5) WHERE Barcode = N'" & .Item("BCode").ToString & "' and Store = N'" &
    '        '            .Item("Store").ToString & "' and rKey = '" & RegKey & "' and CrStd = '" & .Item("CrStd") & "';"

    '        '        Online_Sale = Online_Sale & M_ & Upd_Stock '& Get_PPrice(1) Expired Date နဲ့ IMEI နုတ်တဲ့ အချိန် ပြန်ထည့်ရန်
    '        '        Offline_Sale = Offline_Sale & M_ '& Get_PPrice(1) Expired Date နဲ့ IMEI နုတ်တဲ့ အချိန် ပြန်ထည့်ရန်
    '        '        Offline_Sale2 = Offline_Sale2 & Upd_Stock & "§" & .Item("pQty").ToString & "§" & .Item("BCode").ToString & "§" & .Item("Store").ToString & "§" & .Item("ExpDate").ToString & "£" ' ဖျက်သင့်

    '        '        Sqlite_Qry = Sqlite_Qry '& Get_PPrice(1) Expired Date နဲ့ IMEI နုတ်တဲ့ အချိန် ပြန်ထည့်ရန်
    '        '    End With
    '        'Next
    '        'Dim Abt As String = "ကုန်ရောင်းမှ ရငွေ"
    '        'Dim O_ As String = "INSERT INTO TblBalance (VNo,InAmt,CAID,Abt,Store,Type,rKey,bankName,CashAccount,InAmt_b,CrdSaleAmt,isCrdSale) values (" &
    '        '   "N'" & P_Vr(3) & "','" & _CashAmt & "','" & CustID & "',N'" & Abt & "',N'" & LoginStore & "','SLE','" & RegKey & "',N'" & bankName &
    '        '    "',N'" & LoginCashAccount & "','" & _BnkAmt & "','" & _CashAmt & "','" & isCrdSale & "');"
    '        'O_ = O_ & "Update TblStore Set StartNum = StartNum + '1' where rKey = '" & RegKey & "' and Store = N'" & LoginStore & "';"
    '        'O_ = O_ & "INSERT INTO TblLog (Action,Usr,rKey,Remark) values (N'Sale',N'" & RegAcNo & "','" & RegKey & "',N'Vou No." & P_Vr(3) & ", Amount: " & P_Dta(4) & "');"

    '        'Dim sale_Consig As Integer = 0
    '        'If dt_Consign.Rows.Count > 0 Then
    '        '    sale_Consig = 1
    '        'End If
    '        'Dim sale_Exp As Integer = 0
    '        'If dt_Exp.Rows.Count > 0 Then
    '        '    sale_Exp = 1
    '        'End If

    '        'Online_Sale = Online_Sale & O_ & "DELETE FROM TblPurchasePrice WHERE Qty <= 0 AND rKey = '" & RegKey & "';"
    '        'Offline_Sale = Offline_Sale & O_ & "DELETE FROM TblPurchasePrice WHERE Qty <= 0 AND rKey = '" & RegKey & "';"

    '        If SaleType = 2 Then Sqlite_Qry = Sqlite_Qry & "Update TblStore Set StartNum = StartNum + '1' where  Store = '" & LoginStore & "';"

    '        Dim CompleteStd As Boolean = False
    '        Select Case SaleType
    '            Case 1
    '                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/SaveSale", jsonToSendnew)
    '                If responseDictnew.ContainsKey("message") Then
    '                    CompleteStd = responseDictnew("std")
    '                End If
    '            Case 2
    '                '(Online_Sale, P_Vr[3], sale_Consig, dt_Consign, dt_Exp, sale_Exp, rkey, con);
    '                CompleteStd = SaveOfflineSale(jsonToSendnew)
    '                'Dim SqLiteSave As String = "INSERT INTO TblOffSale (IDate,SvData,SvData2,VrNo) values ('" & Today.Date & "',""" & Offline_Sale & """,""" & Offline_Sale2 & """,'" & P_Vr(3) & "')"
    '                'CompleteStd = CreateTBL_Off(SqLiteSave)
    '            Case 3
    '                Exit Sub
    '        End Select
    '        'When online sale false to off sale
    '        If SaleType = 1 And CompleteStd = False Then
    '            CompleteStd = SaveOfflineSale(jsonToSendnew)
    '            'OfflineSale()
    '            'Dim SqLiteSave As String = "INSERT INTO TblOffSale (IDate,SvData,SvData2,VrNo) values ('" & Today.Date & "',""" & Offline_Sale & """,""" & Offline_Sale2 & """,'" & P_Vr(3) & "')"
    '            'CompleteStd = CreateTBL_Off(SqLiteSave)
    '        End If
    '        'end 
    '        If CompleteStd = True Then
    '            If Sqlite_Qry <> "" Then CreateTBL_Off(Sqlite_Qry)
    '            If Prt = True Then
    '                AddToVrDGV()
    '                Global_Print(P_lbl, P_Dta, P_Vr, x_VrPrtCopy, PrtPrv, x_PrinterName, x_CrPrintVrSize, P_Vr(0))
    '            End If
    '            Me.Cursor = Cursors.Arrow
    '            MsgBox("Sale Complete!")
    '            SDgv.Rows.Clear()
    '            dt_Src.Rows.Clear()
    '            dt_TSUPrice.Rows.Clear()
    '            If is_ExpiredUsed = True Or is_ImeiUsed = True Then
    '                cboExpDate.DataSource = Nothing
    '                cboExpDate.Text = ""
    '            End If
    '            DoDisEnter = False
    '            txtClrs_2()
    '            tx_Price.Text = "0"
    '            txtoPrice.Text = "0"
    '            txtQty.Text = "0"
    '            txtGTotal.Text = "0"
    '            txtItDiscount.Text = "0"
    '            'chkQty.Enabled = True
    '            txtQty.Enabled = True
    '            txtClrs_sUnit()

    '            CustID = 0
    '            CustName = ""
    '            lbl_CustomerName.Text = ""

    '            If SrvStd = True Then
    '                LoadSrvName()
    '            End If

    '            If SaleType = 1 Then
    '                Dim ChkInt As String = ChkLoginUserStd()
    '                If ChkInt <> "" Then
    '                    If ChkInt = "Internet connection မရပါ။" Then
    '                        MsgBox(ChkInt)
    '                        Exit Sub
    '                    Else
    '                        MsgBox(ChkInt)
    '                        End
    '                    End If
    '                End If
    '            End If
    '        Else
    '            MsgBox("Sale not complete!")
    '        End If
    '    Catch Ex As Exception
    '        MsgBox("Internet connection error. " & Ex.Message)
    '        Me.Cursor = Cursors.Arrow
    '    End Try
    '    Me.Cursor = Cursors.Arrow
    '    txtBarCode.Enabled = True
    '    txtBarCode.Text = ""
    '    txtBarCode.Focus()
    'End Sub

    Private Function GetPPrice_offExp(ByVal SName As String, ByVal Qty As Double, ByVal Sro As String, ByVal expDt As String) As String
        'Dim RtnLst() As String
        'ReDim RtnLst(1)
        Dim Rtn As String = "Delete From TblPurchasePrice Where Qty <= 0;"
        'Dim RtnPrice As Double = 0
        'Dim LoopCount As Double = 0
        Dim r_ As String = ""
        Dim ExpDo As Integer = 0
        Dim dt As DataTable
        Dim OQty As Double = Qty
        Dim da1 As SQLiteDataAdapter
        Dim ds1 As New DataSet
        Dim Sq_ As String = "Select IFNULL(Qty,0) as Qty,AID,IFNULL(Price,0) as Price,ExpDate from TblPurchasePrice Where SName = '" & SName & "' and Store = '" & Sro & "' Order By AID ASC"
        da1 = New SQLiteDataAdapter(Sq_, con_off)
        da1.Fill(ds1, "F")
        dt = ds1.Tables("F")
        If dt.Rows().Count > 0 Then
AA:         Dim qy As String = " AID > '0'"
            Dim expClm As String = ""
            If IsDate(expDt) = True Then
                Try
                    Dim dtd() As String = expDt.Split("/")
                    Dim xmlDate_0 = New DateTime(dtd(2), dtd(1), dtd(0))
                    expClm = xmlDate_0.ToString("dd/MM/yyyy")
                Catch ex As Exception
                    expClm = expDt
                End Try
            End If
            If expDt <> "" Then
                If ExpDo = 0 Then
                    qy = " ExpDate = '" & expClm & "'"
                Else
                    qy = " ExpDate <> '" & expClm & "'"
                End If
            End If
            Dim rows As DataRow() = dt.Select(qy)
            For i As Integer = 0 To rows.Count - 1
                If OQty > 0 Then
                    If rows(i).Item("Qty") >= OQty Then
                        'RtnPrice += rows(i).Item("Price") * OQty
                        'LoopCount += OQty
                        If rows(i).Item("Qty") = OQty Then Rtn = Rtn & "Delete From TblPurchasePrice  WHERE AID = '" & rows(i).Item("AID") & "';"
                        If rows(i).Item("Qty") > OQty Then Rtn = Rtn & "UPDATE TblPurchasePrice SET Qty = Round(Qty - '" & OQty & "',5) WHERE AID = '" & rows(i).Item("AID") & "';"
                        'RtnLst(0) = GetString_to_Double_off("Select Top(1) Price from TblPurchasePrice Where UPPER(SName) = UPPER('" & SName & "')and UPPER(Store) = UPPER('" & Sro & "') Order By AID DESC") 'RtnPrice / LoopCount
                        'RtnLst(1) = Rtn
                        Return Rtn
                    Else
                        'RtnPrice += rows(i).Item("Price") * rows(i).Item("Qty")
                        'LoopCount += rows(i).Item("Qty")
                        OQty = OQty - rows(i).Item("Qty")
                        Rtn = Rtn & "Delete From TblPurchasePrice  WHERE AID = '" & rows(i).Item("AID") & "';"
                    End If
                Else
                    'If LoopCount <> 0 Then
                    '    RtnLst(0) = GetString_to_Double_off("Select Top(1) Price from TblPurchasePrice Where UPPER(SName) = UPPER('" & SName & "')and UPPER(Store) = UPPER('" & Sro & "') Order By AID DESC") 'RtnPrice / LoopCount
                    'Else
                    '    RtnLst(0) = RtnPrice
                    'End If
                    Return Rtn
                End If
            Next
        Else
            'RtnLst(0) = GetString_to_Double_off("Select Top(1) Price from TblPurchasePrice Where UPPER(SName) = UPPER('" & SName & "')and UPPER(Store) = UPPER('" & Sro & "') Order By AID DESC")
            'RtnLst(1) = Rtn
            Return Rtn
        End If
        If OQty > 0 Then
            If ExpDo = 0 Then 'IsDate(expDt) = True And
                ExpDo = 1
                GoTo AA
                'Else
                '    'RtnLst(0) = GetString_to_Double_off("Select Top(1) Price from TblPurchasePrice Where UPPER(SName) = UPPER('" & SName & "')and UPPER(Store) = UPPER('" & Sro & "') Order By AID DESC")
                '    RtnLst(1) = Rtn
            End If
        End If
        Return Rtn
    End Function
    Public Sub SetServices(ByVal Qty As Double, ByVal SvName As String, ByVal Sprice As Double, ByVal Uit As String, ByVal D_ As Double)
        Dim is_Foc As Integer = 0
        Dim Sale_Type As String = "လက်လီ"
        Select Case Cbo_SType.Text
            Case "လက်ကား ၁"
                Sale_Type = "လက်ကား ၁"
            Case "လက်ကား ၂"
                Sale_Type = "လက်ကား ၂"
            Case "လက်ကား ၃"
                Sale_Type = "လက်ကား ၃"
            Case "လက်ဆောင်"
                Sale_Type = "လက်ဆောင်"
                is_Foc = 1
        End Select
        txtoPrice.Text = Sprice

        Dim Tax_ As Double = 0
        If is_TaxInclude And get_TaxPer > 0 And is_Foc = 0 Then
            Tax_ = (Sprice * get_TaxPer) / 100
        End If

        SaveToDt(SvName, Qty & Uit, "", "Services", D_, Sprice, "", Sale_Type, "1", 0, Uit, "", Qty, Qty, "", "", "", Tax_, is_Foc)
        txtoPrice.Text = "0"
        txtBcodeEnt.Text = ""
        txtBarCode.Text = ""
        sl_SubCatg = ""
        sl_BrdnName = ""
        gImei = 0
        gExp = 0
        StkQty = 0
        isCong = 0
        txtQty.Text = "0"
        txtGTotal.Text = "0"
        txtItDiscount.Text = "0"
        'chkQty.Enabled = True
        txtQty.Enabled = True
        txtClrs_sUnit()
        txtBarCode.Focus()
    End Sub
    Private Sub txtBarCode_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtBarCode.TextChanged
        If txtBarCode.Text <> "" Then
            Panel3.Visible = True
            Find_List("UPPER(Barcode) like UPPER('" & txtBarCode.Text & "%') and UPPER(Store) = UPPER('" & LoginStore & "')  order by Barcode")
        Else
            Panel3.Visible = False
        End If
    End Sub
    Private Sub Find_List(ByVal v1 As String)
        Try
            DataGridView2.Rows.Clear()
            Dim ds As New DataSet
            ds = New DataSet()
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select * From TblStock Where " & v1 & " LIMIT 100", con_off)
            da.Fill(ds, "A")
            If ds.Tables("A").Rows().Count > 0 Then
                For j As Integer = 0 To ds.Tables("A").Rows().Count - 1
                    DataGridView2.Rows.Add()
                    With ds.Tables("A").Rows(j)
                        DataGridView2.Rows(j).Cells(0).Value = .Item("Barcode").ToString
                        DataGridView2.Rows(j).Cells(1).Value = .Item("StockName").ToString
                        DataGridView2.Rows(j).Cells(2).Value = .Item("Catg").ToString
                        '    Dim CalDta As String = Cal_USaleUnit_Sqlite(.Item("Qty"), .Item("sUName").ToString)
                        DataGridView2.Rows(j).Cells(3).Value = .Item("Catg").ToString ' CalDta
                        DataGridView2.Rows(j).Cells(5).Value = .Item("Store").ToString
                        DataGridView2.Rows(j).Height = 25
                        'j += 1
                    End With
                Next
            Else
                Panel3.Visible = False
            End If
        Catch ex As Exception
            MsgBox("Error : " & ex.Message)
        End Try
    End Sub
    Private Sub DataGridView2_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView2.CellDoubleClick
        Try
            txtBarCode.Text = DataGridView2.CurrentRow.Cells(0).Value
            txtBarCode.Focus()
        Catch ex As Exception
        End Try
        Panel3.Visible = False
    End Sub
    Private Sub DataGridView2_KeyDown(sender As Object, e As KeyEventArgs) Handles DataGridView2.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Try
                    txtBarCode.Text = DataGridView2.CurrentRow.Cells(0).Value
                    txtBarCode.Focus()
                Catch ex As Exception
                End Try
                Panel3.Visible = False
            Case Keys.Up
                If Panel3.Visible = True And DataGridView2.RowCount > 1 And DataGridView2.CurrentRow.Index = 0 Then
                    txtBarCode.Focus()
                End If
        End Select
    End Sub
    Public Sub CustSale()
        If dt_Src.Rows.Count = 0 Then
            MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
            Exit Sub
        End If

        If Intr_Condi = True Then
            If CustID <> 0 Then
                With FrmSaleCustomer
                    .txtVNo.Text = ""
                    .txtDisP.Text = "0"
                    .txtFOC.Text = Tp(Sale_Foc_)
                    .txtSubTotal.Text = Tp(Sale_SubTotal_)
                    .txtDiscount.Text = Tp(Sale_Dis_)
                    .txtTotal.Text = Tp(Sale_NetTotal_)
                    .txtTax.Text = Tp(Sale_Tax_)
                    .txtCash.Text = "0"
                    .txtRemain.Text = "0"
                    .txtTotalRemain.Text = "0"
                    .ShowDialog()
                End With
            Else
                Btn_New.BackgroundImage = My.Resources.add_customer ' img_Sale_C
                CustID = 0
                CustName = ""
                lbl_CustomerName.Text = ""
                FrmCustomerList.ShowDialog()
                If CustID <> 0 Then
                    lbl_CustomerName.Text = CustName
                    Btn_New.BackgroundImage = My.Resources.added_customer 'img_Sale_CAdd

                    With FrmSaleCustomer
                        .txtVNo.Text = ""
                        '.txtDate.Text = LoginDate
                        .txtDisP.Text = "0"
                        .txtFOC.Text = Tp(Sale_Foc_)
                        .txtSubTotal.Text = Tp(Sale_SubTotal_) ' FrmSaleDiscount.lblSubTotal.Text
                        .txtDiscount.Text = Tp(Sale_Dis_) ' FrmSaleDiscount.txtDiscount.Text
                        .txtTotal.Text = Tp(Sale_NetTotal_) ' tx_Total.Text
                        .txtTax.Text = Tp(Sale_Tax_)
                        .txtCash.Text = "0"
                        .txtRemain.Text = "0"
                        .txtTotalRemain.Text = "0"
                        .ShowDialog()
                    End With

                Else
                    MsgBox("Select Customer!")
                    Exit Sub
                End If

            End If
        Else
            MsgBox("Offline အရောင်းတွင် အကြွေးဖြင့် အဝယ်စာရင်း သွင်းမရပါ")
        End If
    End Sub
    Private Sub UCSale_Leave(sender As Object, e As EventArgs) Handles Me.Leave
        Dim p_ As Integer = 0
        If chk_EditItem.Checked = True Then p_ = 1
        Dim e_ As Integer = 0
        'If chkEditPrice.Checked = True Then e_ = 1
        Dim q_ As String = "Update TblConfig Set Valx = '" & p_ & "' Where Title = 'SaleChkQty';Update TblConfig Set Valx = '" & e_ & "' Where Title = 'SaleChkPrice';"
        CreateTBL_Off(q_)
        CtrlRemove()
    End Sub
    Private Sub LoadQtyChk()
        Dim ckQty_ As Integer = GetString_to_ID_off("Select Valx From TblConfig Where Title = 'SaleChkQty' LIMIT 1")
        If ckQty_ > 0 Then
            chk_EditItem.Checked = True
            tx_Price.Enabled = True
        Else
            chk_EditItem.Checked = False
            tx_Price.Enabled = False
        End If
    End Sub
    Private Sub btnFresh_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles btnFresh.LinkClicked
        'GetStockUpdateApi()
    End Sub
    Private Sub cboSlaeType_TabIndexChanged(sender As Object, e As EventArgs) 'Handles cboSlaeType.TabIndexChanged
        If Cbo_SType.Text = "လက်ဆောင်" Then
            tx_Price.Text = 0
        Else
            getSPrice(lblUShow.Text, Cbo_SType.Text)
        End If
    End Sub
    Public Sub getSPrice(ByVal sUnitPrice As String, ByVal Stype As String)
        If sUnitPrice <> "" And Stype <> "" Then
            '  'SUnit,Stype,CrStd,Discount,Amt
            Dim rows As DataRow() = dt_TSUPrice.Select(" SUnit = '" & sUnitPrice & "' and Stype = '" & Stype & "'")
            If rows.Count > 0 Then
                tx_Price.Text = rows(0).Item("Amt")
                txtoPrice.Text = rows(0).Item("Amt")
            Else
                dt_TSUPrice.Rows.Clear()
                txtBarCode.Focus()
            End If
        End If
    End Sub

    Private Function RtnSUnitLintl(ByVal SuList As String, ByVal SuQty As String, ByVal pUnit As String) As Array
        Dim Rtn() As String
        ReDim Rtn(2)
        Dim Su_List() As String = SuList.Split("¢")

        Dim u1Q As Double = ChangeNumber(lblUnit1.Text)
        Dim u2Q As Double = ChangeNumber(lblUnit2.Text)
        Dim u3Q As Double = ChangeNumber(lblUnit3.Text)
        Dim u4Q As Double = ChangeNumber(lblUnit4.Text)
        Dim r1 As String = ""
        If u1Q > 0 Then r1 = r1 & u1Q & " " & Su_List(0)
        If u2Q > 0 Then
            If r1 <> "" Then
                r1 = r1 & ", " & u2Q & " " & Su_List(1)
            Else
                r1 = r1 & u2Q & " " & Su_List(1)
            End If
        End If
        If u3Q > 0 Then
            If r1 <> "" Then
                r1 = r1 & ", " & u3Q & " " & Su_List(2)
            Else
                r1 = r1 & u3Q & " " & Su_List(2)
            End If
        End If
        If u4Q > 0 Then
            If r1 <> "" Then
                r1 = r1 & ", " & u4Q & " " & Su_List(3)
            Else
                r1 = r1 & u4Q & " " & Su_List(3)
            End If
        End If
        Rtn(0) = r1

        Dim r2 As String = u1Q & "¢" & u2Q & "¢" & u3Q & "¢" & u4Q
        Rtn(1) = r2

        Dim Su_Qty() As String = SuQty.Split("¢")
        Dim uQty1 As Double = Su_Qty(0)
        Dim uQty2 As Double = Su_Qty(1)
        Dim uQty3 As Double = Su_Qty(2)
        Dim uQty4 As Double = Su_Qty(3)

        Dim r3 As String = "( ၁ " & pUnit & " = "
        If uQty1 > 0 Then r3 = r3 & uQty1 & " " & Su_List(0)
        If uQty2 > 0 Then
            If r3 <> "" Then
                r3 = r3 & ", " & uQty2 & " " & Su_List(1)
            Else
                r3 = r3 & uQty2 & " " & Su_List(1)
            End If
        End If
        If uQty3 > 0 Then
            If r3 <> "" Then
                r3 = r3 & ", " & uQty3 & " " & Su_List(2)
            Else
                r3 = r3 & uQty3 & " " & Su_List(2)
            End If
        End If
        If uQty4 > 0 Then
            If r3 <> "" Then
                r3 = r3 & ", " & uQty4 & " " & Su_List(3)
            Else
                r3 = r3 & uQty4 & " " & Su_List(3)
            End If
        End If
        Rtn(2) = r3 & ")"
        Return Rtn
    End Function
    Private Sub Edit_()
        MenuStrip1.Hide()
        Try
            If SDgv.CurrentRow.Cells(1).Value.ToString = "" Then
                MsgBox("ဝန်‌ဆောင်မှုများကိုပြင်မရပါ။")
                Exit Sub
            End If
            Dim SuP_Name As String = ""
            Dim rows As DataRow() = dt_Src.Select(" BCode = '" & SDgv.CurrentRow.Cells(1).Value.ToString & "'") '& "' and Station = '" & LoginStore 
            If rows.Count > 0 Then
                With FrmSalePacking
                    cboExpDate.DataSource = Nothing
                    Dim Su_Qty() As String = rows(0).Item("SaveSuQty").ToString.Split("¢")
                    Dim Su_List() As String = rows(0).Item("SaveSuName").ToString.Split("¢")
                    .lbl1Unit.Text = Su_List(0)
                    .lbl2Unit.Text = Su_List(1)
                    .lbl3Unit.Text = Su_List(2)
                    .lbl4Unit.Text = Su_List(3)

                    .txt1Unit.Text = Su_Qty(0)
                    .txt2Unit.Text = Su_Qty(1)
                    .txt3Unit.Text = Su_Qty(2)
                    .txt4Unit.Text = Su_Qty(3)
                    If Su_List(0) <> "" Then
                        .lbl1Unit.Enabled = True
                        .txt1Unit.Enabled = True
                    Else
                        .lbl1Unit.Enabled = False
                        .txt1Unit.Enabled = False
                    End If
                    If Su_List(1) <> "" Then
                        .lbl2Unit.Enabled = True
                        .txt2Unit.Enabled = True
                    Else
                        .lbl2Unit.Enabled = False
                        .txt2Unit.Enabled = False
                    End If
                    If Su_List(2) <> "" Then
                        .lbl3Unit.Enabled = True
                        .txt3Unit.Enabled = True
                    Else
                        .lbl3Unit.Enabled = False
                        .txt3Unit.Enabled = False
                    End If
                    If Su_List(3) <> "" Then
                        .lbl4Unit.Enabled = True
                        .txt4Unit.Enabled = True
                    Else
                        .lbl4Unit.Enabled = False
                        .txt4Unit.Enabled = False
                    End If
                    Dim SuPName As String = rows(0).Item("duPriceName").ToString
                    SuP_Name = SuPName.Replace(" ဈေး", "")
                    .cboSuPrice.Items.Clear()
                    .cboSuPrice.Items.Add(SuP_Name)
                    .cboSuPrice.SelectedIndex = 0
                    '.cboSuPrice.Text = SuP_Name
                    .cboSuPrice.Enabled = False
                    .cboExpDate.Enabled = False
                    .ShowDialog()
                    lblUnit1.Text = .txt1Unit.Text
                    lblUnit2.Text = .txt2Unit.Text
                    lblUnit3.Text = .txt3Unit.Text
                    lblUnit4.Text = .txt4Unit.Text
                    lblUShow.Text = .cboSuPrice.Text
                End With
                Dim Num As Integer = ChangeNumber(SDgv.CurrentRow.Cells(0).Value)
                Dim gRow As DataRow() = dt_Src.Select(" No = '" & Num & "'")
                If gRow.Count > 0 Then
                    Dim Suq As String = lblUnit1.Text & "¢" & lblUnit2.Text & "¢" & lblUnit3.Text & "¢" & lblUnit4.Text
                    Dim Su_Qty() As String = Suq.Split("¢")
                    'SaveSuName,SaveSuQtyFList,SaveSuQty
                    Dim Su_Name() As String = gRow(0).Item("SaveSuName").ToString.Split("¢")
                    Dim Su_Flist() As String = gRow(0).Item("SaveSuQtyFList").ToString.Split("¢")
                    Dim SuQtyOne_ As Double = 0
                    For r As Integer = 0 To Su_Name.Length - 1
                        If Su_Name(r) = SuP_Name Then
                            SuQtyOne_ = r + 1 'Su_Flist(r)
                            Exit For
                        End If
                    Next
                    Dim dpy_Sprice As Double = ChangeNumber(gRow(0).Item("DpyPrice").ToString)
                    Dim t_sQty As Double = Cal_SaleTotal(Su_Flist(0), Su_Flist(1), Su_Flist(2), Su_Flist(3), SuQtyOne_)
                    Dim pQty As Double = Cal_PurchaseTotal(Su_Flist(0), Su_Flist(1), Su_Flist(2), Su_Flist(3)) 'CalQty_Uint(Su_Flist(0), Su_Flist(1), Su_Flist(2), Su_Flist(3))
                    Dim Dis_ As Double = 0
                    Dim Dis_Rate As Double = 0
                    Dis_Rate = ChangeNumber(gRow(0).Item("Discount").ToString)
                    Dis_ = (dpy_Sprice * Dis_Rate) / 100

                    Dim Q_Sp As Double = dpy_Sprice
                    If t_sQty <= 0 Then
                        RmRow()
                        MsgBox("အရေအတွက်ပြင်မရပါ အရောင်းစာရင်ပြန်ထည့်ပါ")
                        txtBarCode.Focus()
                        Exit Sub
                    End If
                    Dim Get_Lst() As String = RtnSUnitLintl(gRow(0).Item("SaveSuName").ToString, Suq, gRow(0).Item("pUName").ToString)
                    Dim dQty As String = Get_Lst(0)

                    gRow(0).Item("dQty") = dQty
                    gRow(0).Item("Total") = t_sQty * dpy_Sprice
                    gRow(0).Item("pQty") = pQty
                    gRow(0).Item("sQty") = t_sQty
                    gRow(0).Item("SaveSuQty") = Suq

                Else
                    MsgBox("ပြင်မရပါ")
                    Exit Sub
                End If
                dt_Src.AcceptChanges()
                AddingToDgv()
            Else
                MsgBox("ပြင်မရပါ")
                Exit Sub
            End If
            txtClrs_sUnit()
        Catch ex As Exception
            txtClrs_sUnit()
            MsgBox("Error." & ex.Message)
        End Try
    End Sub
    Private Sub RmRow()
        Dim Dr() As DataRow
        Dr = dt_Src.Select("Barcode = '" & SDgv.CurrentRow.Cells(1).Value.ToString & "'")
        For i As Integer = 0 To Dr.Length - 1
            If Dr(i).Item("Barcode") = SDgv.CurrentRow.Cells(1).Value.ToString Then
                dt_Src.Rows.Remove(Dr(i))
                Exit For
            End If
        Next
    End Sub
    Private Sub GetTota()
        Sale_SubTotal_ = 0
        Sale_Foc_ = 0
        Sale_Dis_ = 0
        Sale_tQty = 0
        Sale_Tax_ = 0
        For j As Integer = 0 To dt_Src.Rows.Count - 1
            With dt_Src.Rows(j)
                If .Item("isFOC") = 1 Then
                    Sale_Foc_ += .Item("DpyPrice") * .Item("sQty")
                Else
                    Sale_SubTotal_ += .Item("DpyPrice") * .Item("sQty")
                    Dim DRate As Double = ((.Item("DpyPrice") * ChangeNumber(.Item("Discount").ToString)) / 100)
                    Sale_Dis_ += (DRate * .Item("sQty"))
                End If
                Sale_tQty += .Item("sQty")
                If is_TaxInclude And get_TaxPer > 0 And .Item("isFOC") = 0 Then
                    Sale_Tax_ += ((.Item("DpyPrice") * get_TaxPer) / 100) * .Item("sQty")
                End If
            End With
        Next
        lbl_Qty.Text = Tp(Sale_tQty)
        Sale_NetTotal_ = (Sale_SubTotal_ + Sale_Tax_) - (Sale_Dis_)
        tx_Total.Text = Tp(Sale_NetTotal_)
        SendDisplay(Sale_NetTotal_, Sale_tQty)
    End Sub
    Public Sub AddingToDgv()
        Try
            SDgv.Rows.Clear()
            For j As Integer = 0 To dt_Src.Rows.Count - 1
                SDgv.Rows.Add()
                With SDgv.Rows(j)
                    .Cells(0).Value = j + 1
                    .Cells(1).Value = dt_Src.Rows(j).Item("BCode")
                    Dim stName As String = dt_Src.Rows(j).Item("StockName").ToString
                    If dt_Src.Rows(j).Item("isFOC") = 1 Then stName = stName & " (FOC)"
                    .Cells(2).Value = stName
                    .Cells(3).Value = dt_Src.Rows(j).Item("dQty")
                    .Cells(4).Value = dt_Src.Rows(j).Item("ExpDate")
                    .Cells(5).Value = dt_Src.Rows(j).Item("duPriceName")
                    .Cells(6).Value = dt_Src.Rows(j).Item("DpyPrice")
                    Dim DRate As Double = 0
                    If dt_Src.Rows(j).Item("isFOC") = 0 Then DRate = ((dt_Src.Rows(j).Item("DpyPrice") * ChangeNumber(dt_Src.Rows(j).Item("Discount").ToString)) / 100)
                    .Cells(7).Value = (DRate * dt_Src.Rows(j).Item("sQty"))
                    .Cells(8).Value = dt_Src.Rows(j).Item("Total") - (DRate * dt_Src.Rows(j).Item("sQty"))
                    .Cells(9).Value = dt_Src.Rows(j).Item("uFormula")
                    .Cells(10).Value = dt_Src.Rows(j).Item("sQty")
                End With
            Next
            GetTota()
            txtQty.Enabled = True
        Catch ex As Exception

        End Try
    End Sub
    Private Sub AddToSell()
        If txtBcodeEnt.Text <> "" Then
            Dim rows As DataRow() = dt_TSUPrice.Select(" SUnit = '" & lblUShow.Text & "' and Stype = '" & Cbo_SType.Text & "'")
            If rows.Count > 0 Then
                Dim Su_Qty() As String = rows(0).Item("SuQty").ToString.Split("¢")
                Dim dpy_Sprice As Double = ChangeNumber(tx_Price.Text)
                Dim pQty As Double = Cal_PurchaseTotal(Su_Qty(0), Su_Qty(1), Su_Qty(2), Su_Qty(3)) ', SuQtyOne_)
                Dim is_Foc As Integer = 0

                Dim t_sQty As Double = Cal_SaleTotal(Su_Qty(0), Su_Qty(1), Su_Qty(2), Su_Qty(3), rows(0).Item("SuQtyOne"))
                Dim Q_Sp As Double = dpy_Sprice
                If pQty <= 0 Then
                    MsgBox("Invalid Qty!")
                    txtBarCode.Focus()
                    Exit Sub
                End If
                Dim Sale_Type As String = "လက်လီ"
                Select Case Cbo_SType.Text
                    Case "လက်ကား ၁" '2
                        Sale_Type = "လက်ကား ၁"
                    Case "လက်ကား ၂" ' 3
                        Sale_Type = "လက်ကား ၂"
                    Case "လက်ကား ၃" '4
                        Sale_Type = "လက်ကား ၃"
                    Case "လက်ဆောင်" '4
                        Sale_Type = "လက်ဆောင်"
                        is_Foc = 1
                End Select

                Dim Dis_Rate As Double = ChangeNumber(txtItDiscount.Text)
                Dim Dis_ As Double = 0
                If is_Foc = 0 Then Dis_ = Dis_Rate
                Dim Tax_ As Double = 0
                If is_TaxInclude And get_TaxPer > 0 And is_Foc = 0 Then
                    Tax_ = (dpy_Sprice * get_TaxPer) / 100
                End If

                Dim Get_Lst() As String = RtnSUnitLintl(rows(0).Item("SuList").ToString, rows(0).Item("SuQty").ToString, rows(0).Item("UName").ToString)
                Dim dQty As String = Get_Lst(0)
                Dim SaveSuName As String = rows(0).Item("SuList").ToString
                Dim SaveSuQtyFList As String = rows(0).Item("SuQty").ToString
                Dim SaveSuQty As String = Get_Lst(1)
                Dim u_Formula As String = Get_Lst(2)
                With rows(0)
                    SaveToDt(.Item("StockName").ToString, dQty, .Item("Barcode").ToString, .Item("Catg").ToString, Dis_, dpy_Sprice, u_Formula, Sale_Type, "0", .Item("CrStd"), .Item("UName").ToString, .Item("SaveSunit").ToString,
                        pQty, t_sQty, SaveSuName, SaveSuQtyFList, SaveSuQty, Tax_, is_Foc)
                End With
                sl_SubCatg = ""
                sl_BrdnName = ""
                dt_TSUPrice.Rows.Clear()
                txtBarCode.Text = ""
                txtBcodeEnt.Text = ""
                tx_Price.Text = "0"
                txtItDiscount.Text = "0"
                tx_ExpDate.Text = ""
                tx_ExpQty.Text = ""
                txtGTotal.Text = "0"
                gImei = 0
                gExp = 0
                StkQty = 0
                isCong = 0
                txtStName.Text = ""
                txtQty.Text = "1"
                txtClrs_sUnit()
                txtBarCode.Focus()
            Else
                txtBcodeEnt.Text = ""
                CkDownToSqLite()
                txtBarCode.Focus()
                Exit Sub
            End If
        End If
    End Sub


    'If IsDate(tx_ExpDate.Text) = True Then
    '    Dim ExpQty As Double = 0
    '    Dim expSq As String = ""
    '    Dim expClm As String = ""
    '    Try
    '        Dim dtd() As String = tx_ExpDate.Text.Split("/")
    '        Dim xmlDate_0 = New DateTime(dtd(2), dtd(1), dtd(0))
    '        expClm = xmlDate_0.ToString("dd/MM/yyyy")
    '    Catch ex As Exception
    '        expClm = tx_ExpDate.Text
    '    End Try
    '    expSq = " and ExpDate = '" & expClm & "'"
    '    ExpQty = ChangeNumber(tx_ExpQty.Text)
    '    Dim rows As DataRow() = dt_Src.Select(" BCode = '" & BCode & "' and Store = '" & LoginStore & "' and DpyPrice = '" & DpyPrice & "' and  CrStd = '" & CStd & "' and Services = '0'" & expSq)
    '    If rows.Count > 0 Then
    '        If tx_ExpDate.Text <> "" Then
    '            Dim saleQty As Double = ChangeNumber(dt_Src.Compute("Sum(pQty)", " BCode = '" & BCode & "' and Store = '" & LoginStore & "' and DpyPrice = '" &
    '                                                                DpyPrice & "' and  CrStd = '" & CStd & "' and Services = '0'" & expSq))
    '            If ExpQty < (pQty + saleQty) Then
    '                MsgBox("Expire လက်ကျန်ထက် အရောင်းအရေအတွက်များနေပါသည်။")
    '                Exit Sub
    '            End If
    '        End If
    '    End If
    'End If
    Private Sub SaveToDt(ByVal StName As String, ByVal dQty As String, ByVal BCode As String, ByVal StCatg As String, ByVal Dis As Double, ByVal DpyPrice As Double, ByVal uFormula As String, ByVal SType As String, ByVal SrvStd As String,
                 ByVal CStd As Integer, ByVal pUnit As String, ByVal sUnit As String, ByVal pQty As Double, ByVal sQty As Double,
                 ByVal SaveSuName As String, ByVal SaveSuQtyFList As String, ByVal SaveSuQty As String, ByVal Tax_Rate As Double, ByVal isFOC As Integer)
        If LoginStore = "" Then
            MsgBox("Select Store!")
            Exit Sub
        End If

        If is_StockQtyNoSale = False And StCatg <> "Services" Then
            If StkQty < pQty Then
                MsgBox("အရေအတွက် မလုံလောက်ပါ - လက်ကျန် (" & StkQty & " " & pUnit & ")")
                Exit Sub
            End If
        End If
        Dim exp_Imei As String = ""
        If is_ImeiUsed = True Then
            exp_Imei = cboExpDate.Text
            If cboExpDate.Items.Count > 0 And exp_Imei = "" Then
                MsgBox("Select IMEI!")
                Exit Sub
            End If
        ElseIf is_ExpiredUsed = True Then
            exp_Imei = tx_ExpDate.Text
            If cboExpDate.Items.Count > 0 And exp_Imei = "" Then
                MsgBox("Select Expired Date!")
                Exit Sub
            Else
                'IsDateMulti(tx_ExpDate.Text)
                If cboExpDate.Items.Count > 0 Then
                    exp_Imei = ToDate_YYYY_MM_DD(tx_ExpDate.Text)
                    If exp_Imei = "" Then
                        MsgBox("Expired Date is wrong!")
                        Exit Sub
                    End If
                End If
            End If
        End If
        dt_Src.Rows.Add(New Object() {dt_Src.Rows.Count + 1, StName, dQty, BCode, StCatg, Dis, DpyPrice, sQty * DpyPrice, lblUShow.Text & " ဈေး", uFormula, LoginStore, SType, SrvStd, CStd,
               pUnit, sUnit, pQty, sQty, DpyPrice, SaveSuName, SaveSuQtyFList, SaveSuQty, exp_Imei, ChangeNumber(txtoPrice.Text), sl_SubCatg, sl_BrdnName, isCong, Tax_Rate, isFOC})
        AddingToDgv()
        Exit Sub
    End Sub
    Public Function ToDate_YYYY_MM_DD(value As String) As String
        Dim dt As DateTime
        If DateTime.TryParse(value, dt) Then
            Return dt.ToString("yyyy-MM-dd")
        End If
        Return ""
    End Function

    Public Function IsDateMulti(value As String) As Boolean
        Dim dt As DateTime
        Dim formats() As String = {
        "dd/MM/yyyy",
        "MM/dd/yyyy",
        "yyyy-MM-dd",
        "dd-MM-yyyy",
        "yyyy/MM/dd"
    }

        Return DateTime.TryParseExact(
        value,
        formats,
        System.Globalization.CultureInfo.InvariantCulture,
        System.Globalization.DateTimeStyles.None,
        dt
    )
    End Function

    Public Function Cal_PurchaseTotal(ByVal q1 As Double, ByVal q2 As Double, ByVal q3 As Double, ByVal q4 As Double) As Double ', ByVal Su_Qty As Double
        Dim s1Q As Double = ChangeNumber(lblUnit1.Text)
        Dim s2Q As Double = ChangeNumber(lblUnit2.Text)
        Dim s3Q As Double = ChangeNumber(lblUnit3.Text)
        Dim s4Q As Double = ChangeNumber(lblUnit4.Text)

        Dim u1TotalQ As Double = 0
        'အားလုံးကို unit 1 Qty ပြောင်းပြီး (အဝယ် ၁ မှာရှိတဲ့ unit 1 ပမာဏနှင့်မြောက်)
        If q1 > 0 And s1Q > 0 Then u1TotalQ += s1Q
        If q2 > 0 And s2Q > 0 Then u1TotalQ += (s2Q / q2)
        If q3 > 0 And s3Q > 0 Then u1TotalQ += (s3Q / (q2 * q3))
        If q4 > 0 And s4Q > 0 Then u1TotalQ += (s4Q / (q2 * q3 * q4))
        Dim Rtn As Double = u1TotalQ / q1
        Return Rtn
    End Function
    '           Dim t_sQty As Double = Cal_SaleTotal(Su_Qty(0), Su_Qty(1), Su_Qty(2), Su_Qty(3), rows(0).Item("SuQtyOne"))
    Public Function Cal_SaleTotal(ByVal q1 As Double, ByVal q2 As Double, ByVal q3 As Double, ByVal q4 As Double, ByVal Su_Qty As Double) As Double
        Dim u1Q As Double = ChangeNumber(lblUnit1.Text)
        Dim u2Q As Double = ChangeNumber(lblUnit2.Text)
        Dim u3Q As Double = ChangeNumber(lblUnit3.Text)
        Dim u4Q As Double = ChangeNumber(lblUnit4.Text)
        Dim Rtn As Double = 0 'u1Q * (SuPrice / q1)
        Select Case Su_Qty
            Case 1
                If q1 > 0 And u1Q > 0 Then Rtn += u1Q
                If q2 > 0 And u2Q > 0 Then Rtn += (u2Q / q2)
                If q3 > 0 And u3Q > 0 Then Rtn += u3Q / (q2 * q3)
                If q4 > 0 And u4Q > 0 Then Rtn += u4Q / (q2 * q3 * q4)
            Case 2
                If q1 > 0 And u1Q > 0 Then Rtn += u1Q * q2
                If q2 > 0 And u2Q > 0 Then Rtn += u2Q
                If q3 > 0 And u3Q > 0 Then Rtn += (u3Q / q3)
                If q4 > 0 And u4Q > 0 Then Rtn += u4Q / (q3 * q4)
            Case 3
                If q1 > 0 And u1Q > 0 Then Rtn += (u1Q * q2) * q3
                If q2 > 0 And u2Q > 0 Then Rtn += u2Q * q3
                If q3 > 0 And u3Q > 0 Then Rtn += u3Q
                If q4 > 0 And u4Q > 0 Then Rtn += (u4Q / q4)
            Case 4
                If q1 > 0 And u1Q > 0 Then Rtn += ((u1Q * q2) * q3) * q4
                If q2 > 0 And u2Q > 0 Then Rtn += (u2Q * q3) * q4
                If q3 > 0 And u3Q > 0 Then Rtn += u3Q * q4
                If q4 > 0 And u4Q > 0 Then Rtn += u4Q
        End Select
        Return Rtn
    End Function

    Private Sub lblUShow_TextChanged(sender As Object, e As EventArgs) Handles lblUShow.TextChanged
        If lblUShow.Text <> "" Then
            lblSaleInfo.Text = lblUShow.Text & " - ရောင်းဈေးနှုန်းဖြစ်သည်။"
        Else
            lblSaleInfo.Text = ""
        End If
    End Sub

    Private Sub BtnNew_Click(sender As Object, e As EventArgs) Handles BtnNew.Click
        Btn_New.BackgroundImage = My.Resources.add_customer ' img_Sale_C
        CustID = 0
        lbl_CustomerName.Text = ""
        CustName = ""
        FrmCustomerList.ShowDialog()
        If CustID <> 0 Then
            lbl_CustomerName.Text = CustName
            Btn_New.BackgroundImage = My.Resources.added_customer 'img_Sale_CAdd
        End If
    End Sub

    Private Sub txtQty_TextChanged(sender As Object, e As EventArgs) Handles txtQty.TextChanged
        Dim qt As Double = ChangeNumber(txtQty.Text)
        If qt > 0 Then
            lblUnit1.Text = qt
        End If
    End Sub
    Private Sub txtClrs_sUnit()
        lblUnit1.Text = ""
        lblUnit2.Text = ""
        lblUnit3.Text = ""
        lblUnit4.Text = ""
        lblUShow.Text = ""
    End Sub
    Private Sub CkDownToSqLite()
        Dim pName As String = "Cloud_Sqlite_DefineStore"
        Dim psList() As Process
        Try
            psList = Process.GetProcesses()
            For Each p As Process In psList
                If (pName = p.ProcessName) Then
                    MsgBox("Cloud မှ Data များ Local Database အတွင်း Download လုပ်နေသောကြောင့် ခဏစောင့်ပေးပါ။")
                    Exit Sub
                End If
            Next p
        Catch ex As Exception
        End Try
        MsgBox("Barcode အား Register ထည့်သွင်းထားခြင်းမရှိပါ သို့မဟုတ် Refesh ကိုနိပ်ပါ!")
    End Sub

    Private Sub UCSaleFuel_Enter(sender As Object, e As EventArgs) Handles Me.Enter
        If AddCtrlStd = False Then
            CtrlAdd()
        End If
    End Sub

    Private Sub chkEditItem_CheckedChanged(sender As Object, e As EventArgs) Handles chkEditItem.CheckedChanged
        If chk_EditItem.Checked Then
            If P_s_EdPrice = 1 Then
                tx_Price.Enabled = True
            Else
                tx_Price.Enabled = False
            End If
            txtItDiscount.Enabled = is_SaleInDis
            'End If
        Else
            txtItDiscount.Enabled = False
            tx_Price.Enabled = False
        End If

        txtQty.Enabled = chk_EditItem.Checked
        Cbo_SType.Enabled = chk_EditItem.Checked
    End Sub
End Class
