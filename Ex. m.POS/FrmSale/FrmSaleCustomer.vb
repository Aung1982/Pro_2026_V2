Imports Newtonsoft.Json.Linq

Public Class FrmSaleCustomer
    Private _toolTip As New ToolTip()
    Dim UC_Sale As UCSale = New UCSale
    'Dim UC_ShopClose As UCCloseShop = New UCCloseShop
    Private isDisKDownAmt As Double
    Private isDiscountKDownAmt As Double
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
    End Sub

    Private Sub CustTxtClrs()
        txtPrvReamin.Text = "0"
        txtAddress.Text = ""
        txtPhNo.Text = ""
        txtLimit.Text = ""
    End Sub
    Private Sub CashLabelStd()
        Calculate()
        'Dim PrvAmt_ As Double = ChangeNumber(txtPrvReamin.Text)
        Dim NetTotal_ As Double = ChangeNumber(txtTotal.Text)
        Dim Cash_ As Double = ChangeNumber(txtCash.Text)
        Dim PrvAmt As Double = ChangeNumber(txtPrvReamin.Text)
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
            txtPrvReamin.Text = "0"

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
        Dim PrvAmt_ As Double = ChangeNumber(txtPrvReamin.Text)
        Dim NetTotal_ As Double = ChangeNumber(txtTotal.Text)
        Dim Cash_ As Double = ChangeNumber(txtCash.Text)
        lblCash.Text = "ပေးချေငွေ"
        lblRemain.Text = "အမ်းငွေ"
        txtTotalRemain.Text = "0"
        txtPrvReamin.Text = "0"
        If Cash_ <= NetTotal_ Then
            txtRemain.Text = NetTotal_ - Cash_
        Else
            txtRemain.Text = 0
        End If
    End Sub
    Private Sub txtCash_TextChanged(sender As Object, e As EventArgs) Handles txtCash.TextChanged ', txtDiscount.TextChanged 'txtTax.TextChanged,
        Dim Tax_ As Double = 0
        Dim Discount_ As Double = ChangeNumber(txtDiscount.Text)
        Dim Total As Double = (UCSale.Sale_SubTotal_ + Tax_) - (Discount_)
        txtTotal.Text = Total
        If Intr_Condi = True Then
            CashLabelStd()
        Else
            CashLabelStd_off()
        End If
    End Sub

    Private Sub txtCash_KeyDown(sender As Object, e As KeyEventArgs) Handles txtCash.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                If UC_Sale.U.CustID = 0 Then
                    MsgBox("Select Customer")
                    Exit Sub
                End If
                SaveToPurchase()
        End Select
    End Sub
    Private Sub SaveToPurchase()
        If UCSale.dt_Src.Rows.Count = 0 Then
            MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
            Exit Sub
        End If
        If cboBankAcc.Text = "" Then
            MsgBox("Select CASH / BANK!")
            Exit Sub
        End If
        Dim D_Amt As Double = ChangeNumber(txtDiscount.Text)
        Dim Dp_Amt As Double = ChangeNumber(txtDisP.Text)
        If UCSale.DoDisEnter Then
            If D_Amt <> isDiscountKDownAmt Or Dp_Amt <> isDisKDownAmt Then
                If D_Amt > 0 Then
                    DisKeyDown()
                Else
                    DisPKeyDown()
                End If
            End If
        End If
        '############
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

        Dim L_Amt As Double = ChangeNumber(txtLimit.Text)
        Dim PayAmt_ As Double = ChangeNumber(txtCash.Text)
        Dim TotalAmt As Double = ChangeNumber(txtTotal.Text)
        Dim RemainAmt As Double = ChangeNumber(txtRemain.Text)
        Dim InAmt As Double = PayAmt_

        Dim Srv_Amt As Double = 0 'ChangeNumber(txtServices.Text)
        Dim Prv_Amt As Double = ChangeNumber(txtPrvReamin.Text)
        Dim TotalRemain As Double = ChangeNumber(txtTotalRemain.Text)
        If L_Amt > 0 Then
            '  Dim NowSellAmt As Double = (Prv_Amt + )
            If TotalRemain > L_Amt Then
                MsgBox("သတ်မှတ်ငွေ Amount ထက်ကျော်လွန်နေသဖြင့် အကြွေးရောင်းမရပါ။")
                Exit Sub
            End If
        End If
        Dim CashTp As String = cboBankAcc.Text
        Dim Bank_Amt As Double = 0
        Dim Cash_Amt As Double = PayAmt_
        Dim Crd_Amt As Double = PayAmt_
        If CashTp <> "CASH" Then
            txtCash.Text = PayAmt_
            Bank_Amt = PayAmt_
            Cash_Amt = 0
            Crd_Amt = 0
            InAmt = TotalAmt
        End If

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

        Dim PrvShow As String = ""
        If chkPrvAmt.Checked = True And Prv_Amt > 0 Then
            PrvShow = Tpc(Prv_Amt)
        End If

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
        ReDim V_lbl(11)
        V_lbl(0) = UCSale.CustName
        V_lbl(1) = txtAddress.Text 'Address
        V_lbl(2) = txtPhNo.Text 'Ph No.
        V_lbl(3) = "" ' UCSale.U.GetVrNo ' txtVNo.Text
        V_lbl(4) = LoginDate & ": " & TimeOfDay()
        V_lbl(5) = Selected_SalePerson ' LoginUser ' UCSaleSetting.tx_Cashier.Text
        V_lbl(6) = "" 'Tp(ChangeNumber(txtTotalQty.Text))
        V_lbl(7) = ""
        V_lbl(8) = ""
        V_lbl(9) = town_
        V_lbl(10) = dividion_

        Dim dueDate As String = ""
        If chkDueDate.Checked = True Then
            Try
                Dim gDate As Date = DateSerial(CInt(ChangeNumber(txtYear.Text)), CInt(ChangeNumber(txtMonth.Text)), CInt(ChangeNumber(txtDay.Text)))
                dueDate = "'" & gDate.ToString & "',"
            Catch ex As Exception
                MsgBox("Wrong Due Date: " & ex.Message)
                Exit Sub
            End Try
        End If

        Dim Discount_ As Double = ChangeNumber(txtDiscount.Text)
        Dim NetCrdSaleAmt As Double = (UCSale.Sale_SubTotal_ + UCSale.Sale_Tax_) - (Discount_)

        UCSale.U.SaveSale(Lbl_P, Lbl_Dta, V_lbl, chkPrint.Checked, x_CrPrintPreview, CashTp, Cash_Amt, Bank_Amt, Crd_Amt, 0, 0, "", 0, 1, dueDate, NetCrdSaleAmt)
        'DeliAID, DMenAid, DCashTyp, DPickDeli, CrdSaleStd, dueDate
        Me.Close()
    End Sub

    Private Sub FrmSaleCustomer_Load(sender As Object, e As EventArgs) Handles Me.Load
        If is_TaxInclude And get_TaxPer > 0 Then
            lblTax.Text = "Tax (" & Tp(get_TaxPer) & ") %"

            lblTax.Visible = True
            txtTax.Visible = True

            lblSubTotal.Location = New Point(27, 148)
            txtSubTotal.Location = New Point(139, 140)

            lblPrvReamin.Location = New Point(27, 189)
            txtPrvReamin.Location = New Point(139, 182)

            lblTotal.Location = New Point(27, 232)
            txtTotal.Location = New Point(139, 225)

            lblBankAcc.Location = New Point(26, 275)
            cboBankAcc.Location = New Point(139, 268)

            lblCash.Location = New Point(27, 320)
            txtCash.Location = New Point(139, 313)

            lblRemain.Location = New Point(27, 364)
            txtRemain.Location = New Point(139, 356)

            lblTotalRemain.Location = New Point(27, 406)
            txtTotalRemain.Location = New Point(139, 399)

            If is_SaleDueDate Then
                Me.Height = 551
                PnlDueDate.Visible = True

                PnlDueDate.Location = New Point(32, 444)
                chkPrint.Location = New Point(161, 504)
                PicPrinter.Location = New Point(182, 495)
                Button2.Location = New Point(220, 494)
                chkPrvAmt.Location = New Point(20, 504)
            Else
                Me.Height = 500
                PnlDueDate.Visible = False

                chkPrint.Location = New Point(161, 452)
                PicPrinter.Location = New Point(182, 443)
                Button2.Location = New Point(220, 442)
                chkPrvAmt.Location = New Point(20, 452)
            End If
        Else
            lblTax.Visible = False
            txtTax.Visible = False

            lblSubTotal.Location = New Point(27, 104)
            txtSubTotal.Location = New Point(139, 97)

            lblPrvReamin.Location = New Point(27, 148)
            txtPrvReamin.Location = New Point(139, 140)

            lblTotal.Location = New Point(27, 189)
            txtTotal.Location = New Point(139, 182)

            lblBankAcc.Location = New Point(26, 232)
            cboBankAcc.Location = New Point(139, 225)

            lblCash.Location = New Point(27, 275)
            txtCash.Location = New Point(139, 268)

            lblRemain.Location = New Point(27, 320)
            txtRemain.Location = New Point(139, 313)

            lblTotalRemain.Location = New Point(27, 364)
            txtTotalRemain.Location = New Point(139, 356)
            If is_SaleDueDate Then
                Me.Height = 503
                PnlDueDate.Visible = True
                PnlDueDate.Location = New Point(33, 399)
                chkPrint.Location = New Point(161, 458)
                PicPrinter.Location = New Point(182, 449)
                Button2.Location = New Point(220, 448)

                chkPrvAmt.Location = New Point(20, 458)
            Else
                Me.Height = 457
                PnlDueDate.Visible = False

                chkPrint.Location = New Point(161, 410)
                PicPrinter.Location = New Point(182, 401)
                Button2.Location = New Point(220, 400)

                chkPrvAmt.Location = New Point(20, 410)
            End If
        End If
        Button1.Location = New Point(103, txtCash.Location.Y)
        txtFOC.Enabled = False
        isDisKDownAmt = 0
        isDiscountKDownAmt = 0
        If IsConnectedToInternet() = False And Intr_Condi = True Then
            Dim result As DialogResult = MessageBox.Show("internet connection မရှိပါ/ ပြန်လည်ချိတ်ဆက်ပါ။ Logout လုပ်ပြီး Oflline အရောင်းသုံးမည် Press(Yes), Internet ရသည်အထိစောင့်နေမည် Press(No)!", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            Select Case result
                Case DialogResult.Yes
                    Intr_Condi = False
                    End
                    'UC_ShopClose.Close_ShopFunction()
                Case DialogResult.No
                    Exit Sub
            End Select
        End If
        ToolTpLoad()
        CustTxtClrs()
        cboBankAcc.Text = ""
        'txtSubTotal.Text = ChangeNumber(txtSubTotal.Text)
        town_ = ""
        dividion_ = ""
        LoadCust()

        'Dim bTable As DataTable = Get_BankCADataTable(1, LoginCashAccount, True)
        cboBankAcc.DataSource = CashAccount_Table
        cboBankAcc.DisplayMember = "Account"
        cboBankAcc.Text = "CASH"

        If Intr_Condi = True Then
            CashLabelStd()
        Else
            CashLabelStd_off()
        End If
        txtYear.Text = Today.Year
        txtMonth.Text = Today.Month
        txtDay.Text = Today.Day
    End Sub

    Private Sub txtDiscount_KeyDown(sender As Object, e As KeyEventArgs) Handles txtDiscount.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                UCSale.DoDisEnter = True
                DisKeyDown()
        End Select
    End Sub
    Private Sub DisKeyDown()
        'Dim SubTotal_ As Double = ChangeNumber(txtSubTotal.Text)
        Dim Discount_ As Double = ChangeNumber(txtDiscount.Text)
        isDiscountKDownAmt = Discount_
        Dim Total As Double = (UCSale.Sale_SubTotal_ + UCSale.Sale_Tax_) - (Discount_)
        txtTotal.Text = Total
        Dim DisRate As Double = (100 * Discount_) / (UCSale.Sale_SubTotal_)
        txtDisP.Text = Tp(DisRate)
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
        'Dim SubTotal_ As Double = ChangeNumber(txtSubTotal.Text)
        Dim Discount_ As Double = ChangeNumber(txtDiscount.Text)
        Dim DisRate As Double = ChangeNumber(txtDisP.Text)
        txtDiscount.Text = Discount_
        Dim Total As Double = (UCSale.Sale_SubTotal_ + UCSale.Sale_Tax_) - (Discount_)
        txtTotal.Text = Total
        txtDisP.Text = DisRate
    End Sub
    Private Sub txtDisP_KeyDown(sender As Object, e As KeyEventArgs) Handles txtDisP.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                UCSale.DoDisEnter = True
                DisPKeyDown()
                '    End If
        End Select
    End Sub
    Private Sub DisPKeyDown()
        'Dim SubTotal_ As Double = ChangeNumber(txtSubTotal.Text)
        Dim Discount_ As Double = 0 ' ChangeNumber(txtDiscount.Text)
        Dim DisRate As Double = ChangeNumber(txtDisP.Text)
        isDisKDownAmt = DisRate
        Discount_ = (UCSale.Sale_SubTotal_ * DisRate) / 100
        txtDiscount.Text = Discount_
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
    Private Sub chkPrvAmt_CheckedChanged(sender As Object, e As EventArgs) Handles chkPrvAmt.CheckedChanged
        If Intr_Condi = True Then
            CashLabelStd()
        End If
    End Sub

    'sender As Object, e As EventArgs)
    '        Dim Cust As String = "SELECT TOP (1)  S.limitAmt,S.AID,S.CName,S.PhNo,S.Address,S.OAmt,S.Town,S.Division,S.AID,S.OAmt + ISNULL(SUM_Sale.TotalSale, 0) - ISNULL(SUM_Balance.TotalBalance, 0) AS Amt
    'FROM TblCProfile AS S LEFT JOIN (SELECT  D.CID,SUM(((D.Price + D.Tax) - D.Discount) * D.Qty  - ((D.Price + D.Tax) - D.Discount) * D.RQty) AS TotalSale
    '    FROM TblSale AS D  WHERE D.rKey = '" & RegKey & "' and D.isFOC = 0 GROUP BY D.CID) AS SUM_Sale   ON SUM_Sale.CID = S.AID LEFT JOIN (SELECT  D1.CAID,
    'SUM((D1.InAmt + D1.DisAmt + D1.InAmt_b) - (D1.OutAmt + D1.OutAmt_b)) AS TotalBalance  FROM TblBalance AS D1 WHERE D1.rKey = '" & RegKey & "'
    '      AND D1.DliCashType != 'COD' GROUP BY D1.CAID) AS SUM_Balance  ON SUM_Balance.CAID = S.AID WHERE S.rKey = '" & RegKey & "'  AND S.AID = N'" & UC_Sale.U.CustID & "';"

    '        Dim c2 As String = "SELECT  TOP (1)  S.limitAmt,S.AID,S.CName,S.PhNo,S.Address,S.OAmt,S.Town,S.Division,S.AID,(ISNULL(S.OAmt,0)  + ISNULL(SaleData.SaleAmt,0) 
    '+ ISNULL(BalData.OutAmt,0)  - ISNULL(BalData.InAmt,0)) AS Amt FROM TblCProfile AS S LEFT JOIN (SELECT D.CID, SUM(((D.Price + D.Tax - D.Discount) * D.Qty)   -
    '((D.Price + D.Tax - D.Discount) * D.RQty)) AS SaleAmt    FROM TblSale AS D   WHERE D.rKey = '" & RegKey & "' and isFOC = 0   GROUP BY D.CID) SaleData ON SaleData.CID = S.AID LEFT JOIN ( SELECT D1.CAID,
    '           SUM(CASE WHEN D1.DliCashType != 'COD' THEN (OutAmt + OutAmt_b) ELSE 0 END) AS OutAmt,  SUM(CASE WHEN D1.DliCashType != 'COD' THEN (InAmt + DisAmt + InAmt_b) ELSE 0 END) AS InAmt
    '    FROM TblBalance AS D1    WHERE D1.rKey ='" & RegKey & "'    GROUP BY D1.CAID) BalData ON BalData.CAID = S.AID WHERE S.rKey = '" & RegKey & "'  AND S.AID = '" & UC_Sale.U.CustID & "';"

    '        Dim ds As New DataSet
    '        Dim da As SqlDataAdapter
    '        da = New SqlDataAdapter(c2, conn)
    '        da.Fill(ds, "E")
    Private Sub LoadCust()
        Try
            Dim dt As DataTable
            dt = Api_DtTable("http://" & ApiUrl & "/api/Sale/LoadCustomer_SaleCustomer/" & DbName & "/" & UC_Sale.U.CustID & "/" & RegKey)
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                txtSCName.Text = dt.Rows(0).Item("CName").ToString
                txtAddress.Text = dt.Rows(0).Item("Address").ToString
                txtPhNo.Text = dt.Rows(0).Item("PhNo").ToString
                txtPrvReamin.Text = Tp(dt.Rows(0).Item("Amt").ToString)
                txtLimit.Text = dt.Rows(0).Item("limitAmt").ToString
                town_ = dt.Rows(0).Item("Town").ToString
                dividion_ = dt.Rows(0).Item("Division").ToString
                FrmCustPointSet.PrvPoint = dt.Rows(0).Item("PrvPoint")
            Else
                MsgBox("Invalid Customer!")
                Me.Close()
            End If

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub


    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click
        Me.Close()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If UC_Sale.U.CustID = 0 Then
            MsgBox("Select Customer။")
            Exit Sub
        End If
        SaveToPurchase()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        FrmCustPointSet.ShowDialog()
    End Sub
End Class