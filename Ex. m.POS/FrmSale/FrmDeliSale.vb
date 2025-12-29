Imports System.Data.SqlClient
Public Class FrmDeliSale
    Private _toolTip As New ToolTip()
    Dim UC_Sale As UCSale = New UCSale
    Dim town_ As String
    Dim dividion_ As String
    Private Sub ToolTpLoad()
        _toolTip.Active = True
        _toolTip.AutoPopDelay = 5000
        _toolTip.IsBalloon = True
        _toolTip.InitialDelay = 100
        _toolTip.ToolTipIcon = ToolTipIcon.Info
        _toolTip.SetToolTip(txtCash, "F1 (Sale Not Print),F2 (Sale and Print).")
        _toolTip.SetToolTip(txtDiscount, "ENTER (Set Discount).")
        _toolTip.SetToolTip(txtDisP, "ENTER (Set Discount).")
        _toolTip.SetToolTip(txtSCName, "ENTER (Set Customer).")
    End Sub
    Private Sub LoadCustomer()
        Try
            'Dim Stq As String = " +  ISNULL(S.OAmt,0)"
            'Dim Q1 As String = "((ISNULL((Select  Sum(((Price -  ISNULL(Discount,0)) *  Qty) - (RQty * (Price  -  ISNULL(Discount,0)))) As Amt from TblSale As D where D.CID = S.AID  and rKey = '" & RegKey & "' and isFOC = 0 Group By D.CID),0)" & Stq & ") "
            'Q1 = Q1 & " - ISNULL((Select Sum(InAmt - OutAmt) from TblBalance As D1 where D1.CAID = S.AID  and rKey = '" & RegKey & "' Group By D1.CAID),0)) As Amt"
            ''Dim Qry As String = "Select Top(1) AID," & Q1 & " from TblCProfile As S Where rKey = '" & RegKey & "' and CName = N'" & txtSCName.Text & "'"
            'Dim ds As New DataSet
            'Dim da As SqlDataAdapter
            'da = New SqlDataAdapter("Select Top(1) AID,CName,PhNo,Address," & Q1 & ",Town,Division From TblCProfile AS S Where AID = '" & UCSale.CustID & "'", conn)
            'da.Fill(ds, "E")
            Dim dt As DataTable
            dt = Api_DtTable("http://" & ApiUrl & "/api/Sale/LoadCustomer_Deli_Sale/" & DbName & "/" & UCSale.CustID & "/" & RegKey)
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                txtSCName.Text = dt.Rows(0).Item("CName").ToString
                txtAddress.Text = dt.Rows(0).Item("Address").ToString
                txtPhNo.Text = dt.Rows(0).Item("PhNo").ToString
                txtPrvAmtOrg.Text = Tp(dt.Rows(0).Item("Amt"))
                txtPrvAmt.Text = Tp(dt.Rows(0).Item("Amt"))
                town_ = dt.Rows(0).Item("Town").ToString
                dividion_ = dt.Rows(0).Item("Division").ToString
            Else
                txtPrvAmt.Text = "0"
                txtPrvAmtOrg.Text = "0"
                txtAddress.Text = ""
                txtPhNo.Text = ""
                town_ = ""
                dividion_ = ""
                MsgBox("Customer not registed!")
                Me.Close()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txtCash_TextChanged(sender As Object, e As EventArgs) Handles txtCash.TextChanged
        Calculate()
    End Sub
    Private Sub txtCash_KeyDown(sender As Object, e As KeyEventArgs) Handles txtCash.KeyDown
        Select Case e.KeyData
            Case Keys.F1
                SaveToPurchase(False)', "CASH")
            Case Keys.F2
                SaveToPurchase(True) ', "CASH")
        End Select
    End Sub
    Private Sub SaveToPurchase(ByVal prt As Boolean) ', ByVal CashTp As String)
        If UCSale.dt_Src.Rows.Count = 0 Then
            MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
            Exit Sub
        End If
        Dim DeliAID As Integer = 0
        Dim DMenAid As Integer = 0
        Dim DPickDeli As Integer = 0
        Dim DCashTyp As String = ""
        Dim DCashTypVr As String = ""
        Dim DeliRmk As String = ""
        Dim CrdSaleStd As Integer = 1
        If is_Delivery Then
            If cboDeli.Text <> "" Then
                DeliRmk = txtDeliRemark.Text
                If cboDeliCashType.Text <> "" Then
                    CrdSaleStd = 0
                    DCashTyp = "COD"
                    DCashTypVr = cboDeliCashType.Text
                End If
                If chkPickDeli.Checked Then DPickDeli = 1

                DeliAID = GetString_to_ID_off("Select AID From TblDProfile Where DName = '" & cboDeli.Text & "' LIMIT 1")
                If cboDeliMen.Text <> "" Then DMenAid = GetString_to_ID_off("Select AID From TblDMenProfile Where MName = '" & cboDeliMen.Text & "' LIMIT 1")
            End If
        End If
        Dim dueDate As String = ""
        If CrdSaleStd = 1 And chkDueDate.Checked = True Then
            Try
                Dim gDate As Date = DateSerial(CInt(ChangeNumber(txtYear.Text)), CInt(ChangeNumber(txtMonth.Text)), CInt(ChangeNumber(txtDay.Text)))
                dueDate = "'" & gDate.ToString & "',"
            Catch ex As Exception
                MsgBox("Wrong Due Date: " & ex.Message)
                Exit Sub
            End Try
        End If

        Dim D_Amt As Double = ChangeNumber(txtDiscount.Text)
        Dim Dp_Amt As Double = ChangeNumber(txtDisP.Text)

        Dim L_Amt As Double = ChangeNumber(txtLimit.Text)
        Dim PayAmt_ As Double = ChangeNumber(txtCash.Text)
        Dim TotalAmt As Double = ChangeNumber(txtTotal.Text)
        Dim RemainAmt As Double = ChangeNumber(txtRemain.Text)

        Dim Srv_Amt As Double = 0 'ChangeNumber(txtServices.Text)
        Dim Prv_Amt As Double = ChangeNumber(txtPrvAmt.Text)
        Dim TotalRemain As Double = ChangeNumber(txtTotalRemain.Text)
        Dim AllTotal As Double = ChangeNumber(txtAllTotal.Text)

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

        If cboBankName.Text = "CASH" Then
            ch_A = tmp_pay
        Else
            b_A = tmp_pay
        End If

        Dim Discount_ As Double = ChangeNumber(txtDiscount.Text)
        Dim NetCrdSaleAmt As Double = (UCSale.Sale_SubTotal_ + UCSale.Sale_Tax_) - (Discount_)

        UCSale.U.SaveSale(Lbl_P, Lbl_Dta, V_lbl, chkPrint.Checked,
                          x_CrPrintPreview, cboBankName.Text, ch_A, b_A, cr_A, DeliAID, DMenAid, DCashTyp, DPickDeli, CrdSaleStd, dueDate, NetCrdSaleAmt)
        Me.Close()

    End Sub
    Private Sub LoadDesign()
        If is_TaxInclude And get_TaxPer > 0 Then
            lblTax.Text = "Tax (" & Tp(get_TaxPer) & ") %"
            lblTax.Visible = True
            txtTax.Visible = True
            lblTotal.Location = New Point(14, 153)
            txtTotal.Location = New Point(137, 143)

            lblPrvAmt.Location = New Point(14, 193)
            txtPrvAmt.Location = New Point(137, 184)

            lblAllTotal.Location = New Point(14, 234)
            txtAllTotal.Location = New Point(137, 225)

            lblBankName.Location = New Point(14, 274)
            cboBankName.Location = New Point(137, 266)

            lblCash.Location = New Point(14, 317)
            txtCash.Location = New Point(137, 308)

            lblRemain.Location = New Point(14, 358)
            txtRemain.Location = New Point(137, 349)

            lblTotalRemain.Location = New Point(14, 399)
            txtTotalRemain.Location = New Point(137, 390)

            lblDeli.Location = New Point(14, 441)
            cboDeli.Location = New Point(137, 432)

            lblDeliMen.Location = New Point(14, 484)
            cboDeliMen.Location = New Point(137, 475)

            chkPickDeli.Location = New Point(140, 520)

            lblDeliCashType.Location = New Point(14, 558)
            cboDeliCashType.Location = New Point(137, 549)

            lblDeliRemark.Location = New Point(14, 602)
            txtDeliRemark.Location = New Point(137, 593)

            If is_SaleDueDate Then
                Me.Height = 766
                PnlDueDate.Visible = True

                PnlDueDate.Location = New Point(17, 655)
                chkPrint.Location = New Point(150, 714)
                PicPrinter.Location = New Point(169, 705)
                btnCash.Location = New Point(218, 704)

                chkPrvAmt.Location = New Point(20, 712)
            Else
                Me.Height = 722
                PnlDueDate.Visible = False

                chkPrint.Location = New Point(150, 669)
                PicPrinter.Location = New Point(169, 660)
                btnCash.Location = New Point(218, 659)

                chkPrvAmt.Location = New Point(20, 662)
            End If
        Else
            lblTax.Visible = False
            txtTax.Visible = False

            lblTotal.Location = New Point(14, 110)
            txtTotal.Location = New Point(137, 100)

            lblPrvAmt.Location = New Point(14, 153)
            txtPrvAmt.Location = New Point(137, 143)

            lblAllTotal.Location = New Point(14, 193)
            txtAllTotal.Location = New Point(137, 184)

            lblBankName.Location = New Point(14, 234)
            cboBankName.Location = New Point(137, 225)

            lblCash.Location = New Point(14, 274)
            txtCash.Location = New Point(137, 266)

            lblRemain.Location = New Point(14, 317)
            txtRemain.Location = New Point(137, 308)

            lblTotalRemain.Location = New Point(14, 358)
            txtTotalRemain.Location = New Point(137, 394)

            lblDeli.Location = New Point(14, 399)
            cboDeli.Location = New Point(137, 390)

            lblDeliMen.Location = New Point(14, 441)
            cboDeliMen.Location = New Point(137, 432)

            chkPickDeli.Location = New Point(140, 477)

            lblDeliCashType.Location = New Point(14, 473)
            cboDeliCashType.Location = New Point(137, 509)

            lblDeliRemark.Location = New Point(14, 515)
            txtDeliRemark.Location = New Point(137, 551)
            'ဒီနေရာ
            If is_SaleDueDate Then
                Me.Height = 722
                PnlDueDate.Visible = True
                PnlDueDate.Location = New Point(17, 615)
                chkPrint.Location = New Point(150, 671)
                PicPrinter.Location = New Point(169, 662)
                btnCash.Location = New Point(218, 661)

                chkPrvAmt.Location = New Point(20, 664)
            Else
                Me.Height = 684
                PnlDueDate.Visible = False

                chkPrint.Location = New Point(150, 628)
                PicPrinter.Location = New Point(169, 619)
                btnCash.Location = New Point(218, 618)
                chkPrvAmt.Location = New Point(20, 621)
            End If
        End If
    End Sub
    Private Sub FrmSaleCustomer_Load(sender As Object, e As EventArgs) Handles Me.Load
        LoadDesign()
        cboBankName.Text = "CASH"
        chkPickDeli.Checked = False
        chkPickDeli.Enabled = False
        LoadCustomer()
        ToolTpLoad()
        Dim PrvAmt As Double = ChangeNumber(txtPrvAmt.Text)
        Dim SubTotal As Double = UCSale.Sale_SubTotal_ ' ChangeNumber(lblSubTotal.Text)
        Dim Discount As Double = UCSale.Sale_Dis_ ' ChangeNumber(txtDiscount.Text)
        Dim Total As Double = (SubTotal + UCSale.Sale_Tax_) - (Discount)
        Dim Cash As Double = ChangeNumber(txtCash.Text)
        Dim AllTotal As Double = Total + PrvAmt
        txtAllTotal.Text = Tp(AllTotal)
        If (Total - Cash) < 0 Then
            txtRemain.Text = "0"
        Else
            txtRemain.Text = Tp(Total - Cash)
        End If
        txtTotalRemain.Text = Tp(AllTotal - Cash)
        txtCash.Focus()
        txtCash.SelectAll()

        cboDeli.SelectedIndex = 0
        cboDeliMen.DataSource = Nothing
        cboDeliCashType.SelectedIndex = 0
        txtDeliRemark.Text = ""
        'Dim bTable As DataTable = Get_BankCADataTable(1, LoginCashAccount, True)
        cboBankName.DataSource = CashAccount_Table
        cboBankName.DisplayMember = "Account"
        cboBankName.Text = "CASH"

        txtYear.Text = Today.Year
        txtMonth.Text = Today.Month
        txtDay.Text = Today.Day
        If Intr_Condi = True Then
            CashLabelStd()
        Else
            CashLabelStd_off()
        End If
    End Sub
    Private Sub CashLabelStd()
        Calculate()
        'Dim PrvAmt_ As Double = ChangeNumber(txtPrvAmt.Text)
        Dim NetTotal_ As Double = ChangeNumber(txtTotal.Text)
        Dim Cash_ As Double = ChangeNumber(txtCash.Text)
        Dim PrvAmt As Double = ChangeNumber(txtPrvAmt.Text)
        Dim TotalRemain As Double = NetTotal_ + PrvAmt
        Dim CalTotal As Double = 0
        If chkPrvAmt.Checked = True Then
            CalTotal = NetTotal_ + PrvAmt
        Else
            CalTotal = NetTotal_
        End If
        txtTotal.Text = CalTotal
        If UC_Sale.U.CustID = 0 Then
            lblCash.Text = "ပေးချေငွေ"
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
                lblCash.Text = "စရံငွေ"
                lblRemain.Text = "ကျန်ငွေ"
                txtRemain.Text = CalTotal - Cash_
            Else
                lblCash.Text = "ပေးချေငွေ"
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
        Dim Cash_ As Double = ChangeNumber(txtCash.Text)
        lblCash.Text = "ပေးချေငွေ"
        lblRemain.Text = "အမ်းငွေ"
        txtTotalRemain.Text = "0"
        txtPrvAmt.Text = "0"
        If Cash_ <= NetTotal_ Then
            txtRemain.Text = NetTotal_ - Cash_
        Else
            txtRemain.Text = 0
        End If
    End Sub
    Private Sub DisKeyDown()
        Dim Discount_ As Double = ChangeNumber(txtDiscount.Text)
        'Dim SubTotal_ As Double = ChangeNumber(lblSubTotal.Text)
        Dim DisRate As Double = 0
        DisRate = (100 * Discount_) / UCSale.Sale_SubTotal_
        For i As Integer = 0 To UCSale.dt_Src.Rows.Count - 1
            With UCSale.dt_Src.Rows(i)
                If .Item("isFOC") = 0 Then .Item("Discount") = DisRate
            End With
        Next
        UC_Sale.AddingToDgv()
        Calculate()
    End Sub

    Private Sub Calculate()
        'Dim SubTotal As Double = ChangeNumber(lblSubTotal.Text)
        Dim Discount As Double = ChangeNumber(txtDiscount.Text)
        Dim Total As Double = (UCSale.Sale_SubTotal_ + UCSale.Sale_Tax_) - (Discount)
        Dim Cash As Double = ChangeNumber(txtCash.Text)
        txtTotal.Text = Tp(Total)
        Dim PrvAmt As Double = ChangeNumber(txtPrvAmt.Text)
        Dim AllTotal As Double = Total + PrvAmt
        txtAllTotal.Text = Tp(AllTotal)
        If (Total - Cash) < 0 Then
            txtRemain.Text = "0"
        Else
            txtRemain.Text = Tp(Total - Cash)
        End If
        txtTotalRemain.Text = Tp(AllTotal - Cash)
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles btnCash.Click
        If cboBankName.Text = "" Then
            MsgBox("Select CASH / BANK!")
            Exit Sub
        End If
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

    Private Sub Label6_Click(sender As Object, e As EventArgs) Handles Label6.Click
        Me.Close()
    End Sub

    Private Sub PicrEDate_Click(sender As Object, e As EventArgs) Handles PicPrinter.Click
        If chkPrint.Checked Then
            chkPrint.Checked = False
        Else
            chkPrint.Checked = True
        End If
    End Sub

    Private Sub txtDiscount_KeyDown(sender As Object, e As KeyEventArgs) Handles txtDiscount.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                DisKeyDown()
                txtCash.Focus()
                If is_SaleInDis Then
                    UCSale.SDgv.Columns(5).Visible = False
                End If
        End Select
    End Sub
    Private Sub txtDiscountLostFocus(sender As Object, e As EventArgs) Handles txtDiscount.LostFocus
        Dim dis As Double = ChangeNumber(txtDiscount.Text)
        If dis > 0 Then
            DisKeyDown()
        End If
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
            cboDeliCashType.Enabled = True
        Else
            txtDeliRemark.Enabled = False
            txtDeliRemark.Text = ""

            cboDeliCashType.SelectedIndex = 0
            cboDeliCashType.Enabled = False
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

    Private Sub cboDeliCashType_DropDownClosed(sender As Object, e As EventArgs) Handles cboDeliCashType.DropDownClosed
        If cboDeliCashType.Text <> "" Then
            txtPrvAmt.Text = "0"
            txtCash.Enabled = False
            txtCash.Text = "0"
        Else
            txtCash.Enabled = True
            txtPrvAmt.Text = txtPrvAmtOrg.Text
        End If
        Calculate()
    End Sub
End Class