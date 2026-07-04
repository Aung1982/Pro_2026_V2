Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq
Public Class FrmDeliSale
    Private _toolTip As New ToolTip()
    Dim UC_Sale As UCSale = New UCSale
    Dim town_ As String
    Dim dividion_ As String
    Private isDisKDownAmt As Double
    Private isDiscountKDownAmt As Double
    Private Sub ToolTpLoad()
        _toolTip.Active = True
        _toolTip.AutoPopDelay = 5000
        _toolTip.IsBalloon = True
        _toolTip.InitialDelay = 100
        _toolTip.ToolTipIcon = ToolTipIcon.Info
        '_toolTip.SetToolTip(txtCash, "F1 (Sale Not Print),F2 (Sale and Print).")
        _toolTip.SetToolTip(txtDiscount, "ENTER (Set Discount).")
        '_toolTip.SetToolTip(txtDisP, "ENTER (Set Discount).")
        '_toolTip.SetToolTip(txtSCName, "ENTER (Set Customer).")
    End Sub


    'Private Sub txtCash_TextChanged(sender As Object, e As EventArgs)
    '    Calculate()
    'End Sub
    'Private Sub txtCash_KeyDown(sender As Object, e As KeyEventArgs)
    '    Select Case e.KeyData
    '        Case Keys.F1
    '            SaveToPurchase(False)', "CASH")
    '        Case Keys.F2
    '            SaveToPurchase(True) ', "CASH")
    '    End Select
    'End Sub

    Private Sub SaveToPurchase(ByVal prt As Boolean) ', ByVal CashTp As String)
        'If UCSale.dt_Src.Rows.Count = 0 Then
        '    MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
        '    Exit Sub
        'End If
        Dim uPoint As Double = ChangeNumber(txtPoint.Text)
        If is_PointUsed = True And UC_Sale.CustID > 0 And uPoint > 0 Then
            Dim rm As Double = ChangeNumber(lblPoint.Text)
            If (rm - uPoint) < 0 Then
                With FrmNoData
                    .data_ = "Point အရေအတွက် မှားနေပါသည်။"
                    .ShowDialog()
                End With
                Exit Sub
            End If
            UC_Sale.UsedPoint = ChangeNumber(txtPoint.Text)
        End If

        Dim DeliAID As Integer = 0
        Dim DMenAid As Integer = 0
        Dim DPickDeli As Integer = 0
        Dim DCashTyp As String = ""
        Dim DCashTypVr As String = ""
        Dim DeliRmk As String = ""
        Dim CrdSaleStd As Integer = 1
        'If is_Delivery Then
        If cboDeli.Text <> "" Then
            DeliRmk = txtDeliRemark.Text
            'If cboDeliCashType.Text <> "" Then
            'CrdSaleStd = 0
            DCashTyp = "COD"
            DCashTypVr = "COD (Cash On Delivery)"
            'End If
            If chkPickDeli.Checked Then DPickDeli = 1
            DeliAID = GetString_to_ID_off("Select AID From TblDProfile Where DName = '" & cboDeli.Text & "' LIMIT 1")
            If cboDeliMen.Text <> "" Then DMenAid = GetString_to_ID_off("Select AID From TblDMenProfile Where MName = '" & cboDeliMen.Text & "' LIMIT 1")
        End If
        'End If
        Dim dueDate As String = ""
        'If CrdSaleStd = 1 And chkDueDate.Checked = True Then
        '    Try
        '        Dim gDate As Date = DateSerial(CInt(ChangeNumber(txtYear.Text)), CInt(ChangeNumber(txtMonth.Text)), CInt(ChangeNumber(txtDay.Text)))
        '        dueDate = "'" & gDate.ToString & "',"
        '    Catch ex As Exception
        '        MsgBox("Wrong Due Date: " & ex.Message)
        '        Exit Sub
        '    End Try
        'End If
        'Addding New From Cust Sale

        If Intr_Condi = True Then
            Dim dt As New DataTable()
            dt.Columns.Add("Barcode", GetType(String))
            dt.Columns.Add("Qty", GetType(Double))
            dt.Columns.Add("Store", GetType(String))
            dt.Columns.Add("rKey", GetType(String))
            Dim orderListnew As New List(Of Dictionary(Of String, String))()
            Dim jsonObjectnew As New JObject()

            Dim fruitGroups = UCSale.dt_Src.AsEnumerable().GroupBy(Function(row) New With {Key .BCode = row.Field(Of String)("BCode")})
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
                        Dim result As DialogResult = MessageBox.Show("stock လက်ကျန်မရှိပဲ အနုတ် (-)ဖြင့်ရောင်းလျင် စာရင်းချုပ်နှင့် အရှုံးအမြတ် မမှန်နိုင်ပါ။ ရောင်းမည် (Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                        Select Case result
                            Case DialogResult.Yes
                            Case DialogResult.No
                                Exit Sub
                        End Select
                    End If
                End If
            End If
        End If
        ''End
        Dim D_Amt As Double = ChangeNumber(txtDiscount.Text)
        If UCSale.DoDisEnter Then
            If D_Amt <> isDiscountKDownAmt Then 'Or Dp_Amt <> isDisKDownAmt Then
                If D_Amt > 0 Then
                    DisKeyDown()
                Else
                    DisPKeyDown()
                End If
            End If
        End If

        Dim L_Amt As Double = 0 'ChangeNumber(txtLimit.Text)
        Dim PayAmt_ As Double = 0 ' ChangeNumber(txtCash.Text)
        Dim TotalAmt As Double = ChangeNumber(txtTotal.Text)
        Dim RemainAmt As Double = ChangeNumber(txtRemain.Text)

        Dim Srv_Amt As Double = 0 'ChangeNumber(txtServices.Text)
        Dim Prv_Amt As Double = ChangeNumber(txtPrvAmt.Text)
        Dim TotalRemain As Double = ChangeNumber(txtTotalRemain.Text)
        'Dim AllTotal As Double = ChangeNumber(txtAllTotal.Text)

        Dim Lbl_P() As String
        ReDim Lbl_P(9)
        Lbl_P(0) = Vr_Footer_SubTotal ' lblSubTotal.Text
        Lbl_P(1) = ""
        Lbl_P(2) = ""
        Lbl_P(3) = ""
        Lbl_P(4) = Vr_Footer_Total ' lblTotal.Text
        Lbl_P(5) = Vr_Footer_Crd_Cash '"စရံ/ပေးချေငွေ"
        Lbl_P(6) = Vr_Footer_Crd_NowRem '  "ယခုကျန်ငွေ" 
        Lbl_P(7) = ""
        Lbl_P(8) = Vr_Footer_Crd_TotalRem '= "စုစုပေါင်းကျန်ငွေ" & Fr_Ft
        Lbl_P(9) = ""

        VouFooterList = New List(Of Tuple(Of String, String, Boolean))()
        VouFooterList.Add(Tuple.Create(Vr_Footer_SubTotal, Tp(UCSale.Sale_SubTotal_ + UCSale.Sale_Foc_), False))
        If Tp(D_Amt) > 0 Then
            VouFooterList.Add(Tuple.Create(Vr_Footer_Dis, Tp(D_Amt), False))
            Lbl_P(1) = Vr_Footer_Dis 'lblDisc.Text
        End If
        If Tp(UCSale.Sale_Foc_) > 0 Then
            VouFooterList.Add(Tuple.Create(Vr_Footer_FOC, Tp(UCSale.Sale_Foc_), False))
            Lbl_P(2) = Vr_Footer_FOC
        End If
        If Tp(UCSale.Sale_Tax_) > 0 Then
            VouFooterList.Add(Tuple.Create(Vr_Footer_Tax, Tp(UCSale.Sale_Tax_), False))
            Lbl_P(3) = Vr_Footer_Tax
        End If
        VouFooterList.Add(Tuple.Create(Vr_Footer_Total, Tp(TotalAmt), True))
        VouFooterList.Add(Tuple.Create(Vr_Footer_Crd_Cash, Tp(PayAmt_), False))
        VouFooterList.Add(Tuple.Create(Vr_Footer_Crd_NowRem, Tp(RemainAmt), False))
        If Tp(Prv_Amt) <> "0" Then
            VouFooterList.Add(Tuple.Create(Vr_Footer_Crd_Rem, Tp(Prv_Amt), False))
            Lbl_P(7) = Vr_Footer_Crd_Rem '= "ယခင်ကျန်ငွေ" & Fr_Ft
        End If
        VouFooterList.Add(Tuple.Create(Vr_Footer_Crd_TotalRem, Tp(TotalRemain), False))

        SavedStaff()

        Dim Lbl_Dta() As String
        ReDim Lbl_Dta(9)
        Lbl_Dta(0) = Tp(UCSale.Sale_SubTotal_ + UCSale.Sale_Foc_)
        Lbl_Dta(1) = Tp(D_Amt)
        Lbl_Dta(2) = Tp(UCSale.Sale_Foc_)
        Lbl_Dta(3) = Tp(UCSale.Sale_Tax_)
        Lbl_Dta(4) = Tp(TotalAmt)
        Lbl_Dta(5) = Tp(PayAmt_)
        Lbl_Dta(6) = Tp(RemainAmt)
        Lbl_Dta(7) = Tp(Prv_Amt)
        Lbl_Dta(8) = Tp(TotalRemain)
        Lbl_Dta(9) = ""

        Dim V_lbl() As String
        ReDim V_lbl(10)
        V_lbl(0) = txtSCName.Text
        V_lbl(1) = txtAddress.Text 'Address
        V_lbl(2) = txtPhNo.Text 'Ph No.
        V_lbl(3) = "" ' UCSale.U.GetVrNo ' txtVNo.Text
        V_lbl(4) = Today.Date.Day.ToString & "/" & Today.Date.Month.ToString & "/" & Today.Date.Year.ToString & "/" & ": " & TimeOfDay()
        V_lbl(5) = Selected_SalePerson ' RegAcNo '' LoginUser 
        V_lbl(6) = ""
        V_lbl(7) = DeliRmk
        V_lbl(8) = DCashTypVr
        V_lbl(9) = town_
        V_lbl(10) = dividion_

        'If cboBankName.Text <> "CASH" Then
        '    InAmt = TotalAmt
        'End If
        Dim ch_A As Double = 0
        Dim b_A As Double = 0
        Dim cr_A As Double = 0

        Dim tmp_pay As Double = 0
        If TotalAmt >= PayAmt_ Then
            tmp_pay = PayAmt_
            cr_A = TotalAmt - PayAmt_
        Else
            tmp_pay = TotalAmt
        End If

        'If cboBankName.Text = "CASH" Then
        ch_A = tmp_pay
            'Else
            '    b_A = tmp_pay
            'End If

            Dim Discount_ As Double = ChangeNumber(txtDiscount.Text)
        Dim NetCrdSaleAmt As Double = (UCSale.Sale_SubTotal_ + UCSale.Sale_Tax_) - (Discount_)

        UCSale.U.SaveSale(Lbl_P, Lbl_Dta, V_lbl, chkPrint.Checked,
                          x_CrPrintPreview, "CASH", ch_A, b_A, cr_A, DeliAID, DMenAid, DCashTyp, DPickDeli, CrdSaleStd, dueDate, NetCrdSaleAmt)
        Me.Close()

    End Sub
    'Private Sub LoadDesign()
    '    If is_TaxInclude And get_TaxPer > 0 Then
    '        lblTax.Text = "Tax (" & Tp(get_TaxPer) & ") %"
    '        lblTax.Visible = True
    '        'txtTax.Visible = True
    '    Else
    '        lblTax.Visible = False
    '        'txtTax.Visible = False

    '    End If
    'End Sub
    Private Sub LoadCustCatg()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select CName From TblCProfile", con_off)
        da.Fill(ds, "A")
        '"Select  AID,CName,PhNo,Address,Town,Division From TblCProfile "
        Dim R As DataRow = ds.Tables("A").NewRow
        R("CName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        txtSCName.DataSource = ds.Tables("A")
        txtSCName.DisplayMember = "CName"
    End Sub
    Private Sub FrmSaleCustomer_Load(sender As Object, e As EventArgs) Handles Me.Load
        isDisKDownAmt = 0
        isDiscountKDownAmt = 0
        LoadDeli()
        'cboBankName.Text = "CASH"
        chkPickDeli.Checked = False
        chkPickDeli.Enabled = False
        'LoadCustomer()
        LoadCustCatg()
        ToolTpLoad()
        Dim PrvAmt As Double = ChangeNumber(txtPrvAmt.Text)
        Dim SubTotal As Double = UCSale.Sale_SubTotal_ ' ChangeNumber(lblSubTotal.Text)
        Dim Discount As Double = UCSale.Sale_Dis_ ' ChangeNumber(txtDiscount.Text)
        Dim Total As Double = (SubTotal + UCSale.Sale_Tax_) - (Discount)
        Dim Cash As Double = 0 ' ChangeNumber(txtCash.Text)
        Dim AllTotal As Double = Total + PrvAmt
        'txtAllTotal.Text = Tp(AllTotal)
        If (Total - Cash) < 0 Then
            txtRemain.Text = "0"
        Else
            txtRemain.Text = Tp(Total - Cash)
        End If
        txtTotalRemain.Text = Tp(AllTotal - Cash)
        'txtCash.Focus()
        'txtCash.SelectAll()

        cboDeli.SelectedIndex = 0
        cboDeliMen.DataSource = Nothing
        'cboDeliCashType.SelectedIndex = 0
        txtDeliRemark.Text = ""

        'cboBankName.DataSource = CashAccount_Table
        'cboBankName.DisplayMember = "Account"
        'cboBankName.Text = "CASH"
        If Intr_Condi = True Then
            CashLabelStd()
        Else
            CashLabelStd_off()
        End If
        load_Staff()
        cboSeller.SelectedText = Selected_SalePerson
        'Me.ControlBox = False
    End Sub
    Private Sub SavedStaff()
        Dim stf_Name As String = UnUsedRemove(cboSeller.Text)
        Dim chk_ As String = GetID_to_String_off("SELECT Staff FROM TblStaff WHERE Staff = '" & stf_Name & "' LIMIT 1")
        If (chk_ = "") Then
            CreateTBL_Off("INSERT INTO TblStaff (Staff) values ('" + stf_Name + "')")
        End If
        Selected_SalePerson = stf_Name
    End Sub
    Private Sub load_Staff()
        Dim qry As String = "Select Staff From TblStaff"
        Dim dt As DataTable
        Dim ds As New DataSet
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter(qry, con_off)
        da.Fill(ds, "E")
        dt = ds.Tables("E")
        Dim R As DataRow = dt.NewRow
        R("Staff") = ""
        dt.Rows.InsertAt(R, 0)
        cboSeller.DataSource = dt
        cboSeller.DisplayMember = "Staff"
    End Sub
    Private Sub CashLabelStd()
        Calculate()
        'Dim PrvAmt_ As Double = ChangeNumber(txtPrvAmt.Text)
        Dim NetTotal_ As Double = ChangeNumber(txtTotal.Text)
        Dim Cash_ As Double = 0 ' ChangeNumber(txtCash.Text)
        Dim PrvAmt As Double = ChangeNumber(txtPrvAmt.Text)
        Dim TotalRemain As Double = NetTotal_ + PrvAmt
        Dim CalTotal As Double = 0
        'If chkPrvAmt.Checked = True Then
        '    CalTotal = NetTotal_ + PrvAmt
        'Else
        CalTotal = NetTotal_
        'End If
        txtTotal.Text = CalTotal
        If UC_Sale.U.CustID = 0 Then
            'lblCash.Text = "ပေးချေငွေ"
            lblRemain.Text = "အမ်းငွေ"
            txtTotalRemain.Text = "0"
            txtPrvAmt.Text = "0"

            If Cash_ >= CalTotal Then
                txtRemain.Text = Cash_ - CalTotal
            Else
                txtRemain.Text = 0
            End If
        Else
            If CalTotal > Cash_ Then
                'lblCash.Text = "စရံငွေ"
                lblRemain.Text = "ကျန်ငွေ"
                txtRemain.Text = CalTotal - Cash_
            Else
                'lblCash.Text = "ပေးချေငွေ"
                lblRemain.Text = "ကြိုတင်ငွေ"
                txtRemain.Text = Cash_ - CalTotal
            End If
            If (TotalRemain) > Cash_ Then
                txtTotalRemain.Text = (TotalRemain) - Cash_
                lblTotalRemain.Text = "စုစုပေါင်းကျန်ငွေ"
            Else
                txtTotalRemain.Text = Cash_ - (TotalRemain)
                lblTotalRemain.Text = "စုစုပေါင်းကြိုတင်ငွေ"
            End If
        End If
    End Sub
    Private Sub CashLabelStd_off()
        Dim PrvAmt_ As Double = ChangeNumber(txtPrvAmt.Text)
        Dim NetTotal_ As Double = ChangeNumber(txtTotal.Text)
        Dim Cash_ As Double = 0 ' ChangeNumber(txtCash.Text)
        'lblCash.Text = "ပေးချေငွေ"
        lblRemain.Text = "အမ်းငွေ"
        txtTotalRemain.Text = "0"
        txtPrvAmt.Text = "0"
        If Cash_ <= NetTotal_ Then
            txtRemain.Text = NetTotal_ - Cash_
        Else
            txtRemain.Text = 0
        End If
    End Sub


    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button1.Click
        'If cboBankName.Text = "" Then
        '    MsgBox("Select CASH / BANK!")
        '    Exit Sub
        'End If
        If cboDeli.Text = "" Then
            MsgBox("Select Delivery Name!")
            Exit Sub
        End If
        If chkPrint.Checked = False Then
            SaveToPurchase(False) ', "CASH")
        End If
        If chkPrint.Checked Then
            SaveToPurchase(True) ', "CASH")
        End If
    End Sub
    Private Sub LoadDeli()
        Dim bTable As DataTable = Get_DeliOff()
        Dim R As DataRow = bTable.NewRow
        R("DName") = ""
        bTable.Rows.InsertAt(R, 0)
        cboDeli.DataSource = bTable
        cboDeli.DisplayMember = "DName"
    End Sub

    Private Sub cboDeli_DropDownClosed(sender As Object, e As EventArgs) Handles cboDeli.DropDownClosed
        If cboDeli.Text <> "" Then
            Dim bTable As DataTable = Get_DeliManOff(cboDeli.Text)
            Dim R As DataRow = bTable.NewRow
            R("MName") = ""
            bTable.Rows.InsertAt(R, 0)
            cboDeliMen.DataSource = bTable
            cboDeliMen.DisplayMember = "MName"

            txtDeliRemark.Enabled = True
            'cboDeliCashType.Enabled = True
        Else
            txtDeliRemark.Enabled = False
            txtDeliRemark.Text = ""

            'cboDeliCashType.SelectedIndex = 0
            'cboDeliCashType.Enabled = False
            cboDeliMen.DataSource = Nothing
        End If
    End Sub

    Private Sub cboDeliMen_DropDownClosed(sender As Object, e As EventArgs) Handles cboDeliMen.DropDownClosed
        If cboDeliMen.Text <> "" Then
            chkPickDeli.Enabled = True
        Else
            chkPickDeli.Enabled = False
        End If
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles lblDeli.Click
        FrmDeli.ShowDialog()
    End Sub

    Private Sub btnOption_Click(sender As Object, e As EventArgs) Handles btnOption.Click
        FrmDeli.ShowDialog()
        LoadDeli()
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        FrmDeli.ShowDialog()
        LoadDeli()
    End Sub

    'New ===============
    'Private Async Sub LoadCustomer()
    '    Try
    '        Dim dt As DataTable
    '        dt = Await Api_DtTable(HttpPrefix & "/api/Sale/LoadCustomer_Deli_Sale/" & DbName & "/" & UCSale.CustID & "/" & RegKey)
    '        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
    '            txtSCName.Text = dt.Rows(0).Item("CName").ToString
    '            txtAddress.Text = dt.Rows(0).Item("Address").ToString
    '            txtPhNo.Text = dt.Rows(0).Item("PhNo").ToString
    '            'txtPrvAmtOrg.Text = Tp(dt.Rows(0).Item("Amt"))
    '            txtPrvAmt.Text = Tp(dt.Rows(0).Item("Amt"))
    '            town_ = dt.Rows(0).Item("Town").ToString
    '            dividion_ = dt.Rows(0).Item("Division").ToString
    '        Else
    '            txtPrvAmt.Text = "0"
    '            'txtPrvAmtOrg.Text = "0"
    '            txtAddress.Text = ""
    '            txtPhNo.Text = ""
    '            town_ = ""
    '            dividion_ = ""
    '            MsgBox("Customer not registed!")
    '            Me.Close()
    '        End If
    '    Catch ex As Exception
    '        MsgBox(ex.Message)
    '    End Try
    'End Sub

    Private Sub txtSCName_TextChanged(sender As Object, e As EventArgs) Handles txtSCName.TextChanged
        If txtSCName.Text <> "" Then
            If is_PointUsed = False Then
                cData_Offline()
            Else
                If Intr_Condi = True Then
                    cData_Online()
                Else
                    cData_Offline()
                End If
            End If
        Else
            txtCutClrs()
            lblCDetails.Text = ""
            If is_PointUsed = False Then
                txtPoint.Text = "Setting Off"
                txtPoint.ForeColor = Color.Red
                lblPoint.Text = ""
            Else
                txtPoint.ForeColor = Color.Black
                txtPoint.Text = "0"
                lblPoint.Text = ""
            End If
        End If
        Me.Cursor = Cursors.Arrow
    End Sub
    Private Sub cData_Offline()
        Try
            Dim dt As DataTable
            Dim ds As New DataSet
            ds = New DataSet()
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select * From TblCProfile Where CName = '" & txtSCName.Text & "'", con_off)
            da.Fill(ds, "A")
            dt = ds.Tables("A")
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                UC_Sale.U.CustID = dt.Rows(0).Item("AID")
                txtPoint.Text = "Setting Off"
                lblPoint.Text = ""
                lblCDetails.Text = dt.Rows(0).Item("Category").ToString & " " & dt.Rows(0).Item("PhNo").ToString & " " & dt.Rows(0).Item("Town").ToString
                txtAddress.Text = dt.Rows(0).Item("Address").ToString
                txtPhNo.Text = dt.Rows(0).Item("PhNo").ToString
                'txtPrvReamin.Text = Tp(dt.Rows(0).Item("Amt").ToString)
                'txtLimit.Text = dt.Rows(0).Item("limitAmt").ToString
                town_ = dt.Rows(0).Item("Town").ToString
                dividion_ = dt.Rows(0).Item("Division").ToString
                CashLabelStd_off()
                'Else
                '    With FrmNoData
                '        .data_ = "Invalid Customer!"
                '        .ShowDialog()
                '    End With
            End If
        Catch ex As Exception

            With FrmNoData
                .data_ = ex.Message
                .ShowDialog()
            End With
            Exit Sub
            'MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub txtCutClrs()
        'cboBankAcc.Text = ""
        town_ = ""
        dividion_ = ""
        lblPoint.Text = ""
        txtPoint.Text = "0"
        txtAddress.Text = ""
        txtPhNo.Text = ""
        'txtPrvReamin.Text = "0"
        'txtLimit.Text = "0"
    End Sub
    Private Sub cData_Online()
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("cName") = txtSCName.Text
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Sale/LoadCustomer_SaleCustomer_ByName", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                With FrmNoData
                    .data_ = "Error: " & api.Message & " (Code: " & api.ErrorCode & ")"
                    .ShowDialog()
                End With
                Exit Sub
            End If
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                UC_Sale.U.CustID = dt.Rows(0).Item("AID")
                Dim p As Double = dt.Rows(0).Item("PrvPoint")
                If is_PointUsed = False Then
                    txtPoint.Text = "Setting Off"
                    lblPoint.Text = ""
                Else
                    txtPoint.Text = "0"
                    lblPoint.Text = Tp(p)
                End If

                lblCDetails.Text = dt.Rows(0).Item("Category").ToString & " " & dt.Rows(0).Item("PhNo").ToString & " " & dt.Rows(0).Item("Town").ToString
                ' S.Category,S.limitAmt, S.AID, S.CName, S.PhNo,S.Address,S.OAmt, S.Town,S.Division
                'txtSCName.Text = dt.Rows(0).Item("Name_").ToString
                txtAddress.Text = dt.Rows(0).Item("Address").ToString
                txtPhNo.Text = dt.Rows(0).Item("PhNo").ToString
                'txtPrvReamin.Text = Tp(dt.Rows(0).Item("Amt").ToString)
                'txtLimit.Text = dt.Rows(0).Item("limitAmt").ToString
                town_ = dt.Rows(0).Item("Town").ToString
                dividion_ = dt.Rows(0).Item("Division").ToString
                'FrmCustPointSet.PrvPoint = dt.Rows(0).Item("PointAmt")
                'Else
                '    With FrmNoData
                '        .data_ = "Invalid Customer!"
                '        .ShowDialog()
                '    End With
                'If Intr_Condi = True Then
                CashLabelStd()
                'Else
                '    CashLabelStd_off()
                'End If
            End If
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            With FrmNoData
                .data_ = ex.Message
                .ShowDialog()
            End With
            Exit Sub
            'MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        FrmAddCustomer.ShowDialog()
        LoadCustCatg()
    End Sub


    Private Sub txtDiscount_KeyDown(sender As Object, e As KeyEventArgs) Handles txtDiscount.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Dim dis As Double = ChangeNumber(txtDiscount.Text)
                If dis > 0 Then
                    If ChkDisPercent.Checked Then
                        DisPKeyDown()
                    Else
                        DisKeyDown()
                    End If
                    UCSale.DoDisEnter = True
                    'txtCash.Focus()
                End If

                'DisKeyDown()
                If is_SaleInDis Then
                    UCSale.SDgv.Columns(5).Visible = False
                End If
        End Select
    End Sub
    Private Sub txtDiscountLostFocus(sender As Object, e As EventArgs) Handles txtDiscount.LostFocus
        Dim dis As Double = ChangeNumber(txtDiscount.Text)
        'Dim o_dis As Double = ChangeNumber(txtOrgDis.Text)
        If dis > 0 Then
            'DisKeyDown()
            If ChkDisPercent.Checked Then
                DisPKeyDown()
            Else
                DisKeyDown()
            End If
            UCSale.DoDisEnter = True
            'txtCash.Focus()
        End If
        'Dim dis As Double = ChangeNumber(txtDiscount.Text)
        'If dis > 0 Then
        '    DisKeyDown()
        'End If
    End Sub
    'Private Sub DisKeyDown()
    '    Dim Discount_ As Double = ChangeNumber(txtDiscount.Text)
    '    'Dim SubTotal_ As Double = ChangeNumber(lblSubTotal.Text)
    '    Dim DisRate As Double = 0
    '    DisRate = (100 * Discount_) / UCSale.Sale_SubTotal_
    '    For i As Integer = 0 To UCSale.dt_Src.Rows.Count - 1
    '        With UCSale.dt_Src.Rows(i)
    '            If .Item("isFOC") = 0 Then .Item("Discount") = DisRate
    '        End With
    '    Next
    '    UC_Sale.AddingToDgv()
    '    Calculate()
    'End Sub

    Private Sub DisKeyDown()
        Dim Discount_ As Double = ChangeNumber(txtDiscount.Text)
        isDiscountKDownAmt = Discount_
        Dim Total As Double = (UCSale.Sale_SubTotal_ + UCSale.Sale_Tax_) - (Discount_)
        txtTotal.Text = Total
        Dim DisRate As Double = (100 * Discount_) / (UCSale.Sale_SubTotal_)
        'txtDisP.Text = Tp(DisRate)
        For i As Integer = 0 To UCSale.dt_Src.Rows.Count - 1
            With UCSale.dt_Src.Rows(i)
                If .Item("isFOC") = 0 Then .Item("Discount") = DisRate
            End With
        Next
        UC_Sale.AddingToDgv()
        If Intr_Condi = True Then
            CashLabelStd()
        Else
            CashLabelStd_off()
        End If
    End Sub

    Private Sub Calculate()

        Dim Discount_ As Double = ChangeNumber(txtDiscount.Text)
        'Dim DisRate As Double = ChangeNumber(txtDisP.Text)
        txtDiscount.Text = Discount_
        Dim Total As Double = (UCSale.Sale_SubTotal_ + UCSale.Sale_Tax_) - (Discount_)
        txtTotal.Text = Total

        'Dim Discount As Double = ChangeNumber(txtDiscount.Text)
        'Dim Total As Double = (UCSale.Sale_SubTotal_ + UCSale.Sale_Tax_) - (Discount)
        'Dim Cash As Double = 0
        'txtTotal.Text = Tp(Total)
        'Dim PrvAmt As Double = ChangeNumber(txtPrvAmt.Text)
        'Dim AllTotal As Double = Total + PrvAmt
        ''txtAllTotal.Text = Tp(AllTotal)
        'If (Total - Cash) < 0 Then
        '    txtRemain.Text = "0"
        'Else
        '    txtRemain.Text = Tp(Total - Cash)
        'End If
        'txtTotalRemain.Text = Tp(AllTotal - Cash)
    End Sub
    Private Sub DisPKeyDown()
        Dim Discount_ As Double = 0
        Dim DisRate As Double = ChangeNumber(txtDiscount.Text)
        isDisKDownAmt = DisRate
        Discount_ = (UCSale.Sale_SubTotal_ * DisRate) / 100
        'txtDiscount.Text = Discount_
        Dim Total As Double = (UCSale.Sale_SubTotal_ + UCSale.Sale_Tax_) - (Discount_)
        txtTotal.Text = Total
        For i As Integer = 0 To UCSale.dt_Src.Rows.Count - 1
            With UCSale.dt_Src.Rows(i)
                If .Item("isFOC") = 0 Then .Item("Discount") = DisRate
            End With
        Next
        UC_Sale.AddingToDgv()
        If Intr_Condi = True Then
            CashLabelStd()
        Else
            CashLabelStd_off()
        End If
    End Sub
End Class