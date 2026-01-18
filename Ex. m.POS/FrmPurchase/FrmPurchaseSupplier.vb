
Public Class FrmPurchaseSupplier
    Private _toolTip As New ToolTip()
    Dim UC_Purchase As UC_P2 = New UC_P2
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
        _toolTip.SetToolTip(txtCash, "F1 (Purchase Not Print),F2 (Purchase and Print),")
        _toolTip.SetToolTip(txtSCName, "ENTER (Set Supplier).")
    End Sub
    Private Sub LoadCustomer()
        'Dim Q1 As String = "(( (Select  Sum(D.Price * D.Qty) As Amt from TblPurchase As D where D.SID = S.AID  and D.isFOC = 0 Group By D.SID) + S.OAmt) "
        'Q1 = Q1 & " -  (Select Sum((OutAmt + DisAmt + OutAmt_b) - (InAmt + InAmt_b)) from TblBalance As D1 where D1.SAID = S.AID   Group By D1.SAID)) As Amt,"
        'Q1 = Q1 & "(((Select  Sum(D.FPrice * D.Qty) As Amt from TblPurchase As D where D.SID = S.AID and D.isFOC = 0  Group By D.SID) + S.FAmt) "
        'Q1 = Q1 & " - (Select Sum(OutAmtC + DisAmtC) from TblBalance As D1 where D1.SAID = S.AID  Group By D1.SAID)) As FrAmt"
        'Dim qry As String = "Select Top(1) Remark,AID,SName,PhNo,Address,OAmt,FAmt,Town,Division," & Q1 &
        '    " from TblSProfile As S   Where AID = '" & UC_Purchase.U.CustID & "' and rKey = '" & RegKey & "'"

        'Dim ds As New DataSet
        'Dim da As SqlDataAdapter
        'da = New SqlDataAdapter(qry, conn)
        'da.Fill(ds, "E")
        Try

            Dim dt As DataTable
        dt = Api_DtTable("http://" & ApiUrl & "/api/Purchase/LoadCustomer/" & DbName & "/" & RegKey & "/" & UC_Purchase.U.CustID)
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                txtSCName.Text = dt.Rows(0).Item("SName").ToString
                txtRemKs.Text = dt.Rows(0).Item("Amt").ToString
                If txtCurStd.Text <> "" Then
                    txtRemC.Text = dt.Rows(0).Item("FrAmt").ToString
                End If
                txtAddress.Text = dt.Rows(0).Item("Address").ToString
                txtPhNo.Text = dt.Rows(0).Item("PhNo").ToString

                town_ = dt.Rows(0).Item("Town").ToString
                dividion_ = dt.Rows(0).Item("Division").ToString
            Else
                town_ = ""
                dividion_ = ""
                txtRemKs.Text = "0"
                txtRemC.Text = "0"
                txtAddress.Text = ""
                txtPhNo.Text = ""
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub FrmPurchaseSupplier_Load(sender As Object, e As EventArgs) Handles Me.Load

        isDisKDownAmt = 0
        isDiscountKDownAmt = 0
        ToolTpLoad()
        txtCash.Text = ""
        lblCur.Text = txtCurStd.Text
        If txtCurStd.Text <> "" Then
            lblCur.Visible = True
            txtRemC.Visible = True
        Else

            lblCur.Visible = False
            txtRemC.Visible = False
        End If
        town_ = ""
        dividion_ = ""

        'Dim bTable As DataTable = Get_BankCADataTable(1, LoginCashAccount, True)
        cboBankAcc.DataSource = CashAccount_Table ' bTable
        cboBankAcc.DisplayMember = "Account"
        cboBankAcc.Text = "CASH"

        txtRemKs.Text = "0"
        txtRemC.Text = "0"

        txtAddress.Text = ""
        txtPhNo.Text = ""
        txtSCName.Text = ""
        chkPrvAmt.Visible = Intr_Condi
        LoadCustomer()
        CashLabelStd()

        If FrmPurchaseOption.ChkConsig.Checked And is_Consigment = True Then
            txtCash.Enabled = False
        Else
            txtCash.Enabled = True
        End If
        txtSCName.Visible = True
    End Sub
    Private Sub FrmPurchaseCash_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        txtCurStd.Text = ""
    End Sub
    Private Sub chkPrvAmt_CheckedChanged(sender As Object, e As EventArgs) Handles chkPrvAmt.CheckedChanged
        If Intr_Condi = True Then
            CashLabelStd()
        End If
    End Sub

    Private Sub CashLabelStd()
        Calculate()
        Dim PrvAmt_ As Double = Tp(ChangeNumber(txtRemKs.Text))
        If txtCurStd.Text <> "" Then
            PrvAmt_ = Tp(ChangeNumber(txtRemC.Text))
        End If
        Dim NetTotal_ As Double = Tp(ChangeNumber(txtTotal.Text))
        Dim Cash_ As Double = Tp(ChangeNumber(txtCash.Text))
        'Dim PrvAmt As Double = ChangeNumber(txtPrvReamin.Text)
        Dim TotalRemain As Double = NetTotal_ + PrvAmt_
        Dim CalTotal As Double = 0
        If chkPrvAmt.Checked = True Then
            CalTotal = NetTotal_ + PrvAmt_
        Else
            CalTotal = NetTotal_
        End If
        txtTotal.Text = CalTotal
        If CalTotal > Cash_ Then
            lbl_Cash.Text = "စရံငွေ"
            lbl_Rem.Text = "ကျန်ငွေ"
            txtRemain.Text = CalTotal - Cash_
        Else
            lbl_Cash.Text = "ပေးချေငွေ"
            lbl_Rem.Text = "ကြိုတင်ငွေ"
            txtRemain.Text = Cash_ - CalTotal
        End If
        If (TotalRemain) > Cash_ Then
            txtTotalRemain.Text = Tp((TotalRemain) - Cash_)
            lbl_TotalRem.Text = "စုစုပေါင်းကျန်ငွေ"
        Else
            txtTotalRemain.Text = Tp(Cash_ - (TotalRemain))
            lbl_TotalRem.Text = "စုစုပေါင်းကြိုတင်ငွေ"
        End If
    End Sub

    Private Sub sID_TextChanged(sender As Object, e As EventArgs)
        CashLabelStd()
    End Sub

    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles Button1.Click
        If cboBankAcc.Text = "" Then
            MsgBox("Select Cash Type!")
            Exit Sub
        End If

        Cash(cboBankAcc.Text, chkPrint.Checked)
    End Sub
    Private Sub Cash(ByVal CashTp As String, ByVal prt_ As Boolean)
        'Dim S_AID As Integer = ChangeNumber(UC_Purchase.U.CustID)
        If UC_Purchase.U.CustID < 1 Then
            MsgBox("Select Customer!")
            Exit Sub
        End If
        Dim D_Amt As Double = ChangeNumber(txtDiscount.Text)
        Dim Dp_Amt As Double = ChangeNumber(txtDisP.Text)
        If D_Amt <> isDiscountKDownAmt Or Dp_Amt <> isDisKDownAmt Then
            If D_Amt > 0 Then
                DisKeyDown()
            Else
                DisPKeyDown()
            End If
        End If

        Dim Cash_ As Double = ChangeNumber(txtCash.Text)
        Dim Bank_Amt As Double = 0
        Dim Cash_Amt As Double = Cash_
        If CashTp <> "CASH" Then
            'Cash_ = ChangeNumber(txtTotal.Text)
            'txtCash.Text = Cash_

            Bank_Amt = Cash_
            Cash_Amt = 0
        End If
        CashLabelStd()
        Dim PayAmt_ As Double = ChangeNumber(txtCash.Text)
        Dim TotalAmt As Double = ChangeNumber(txtTotal.Text)
        Dim RemainAmt As Double = ChangeNumber(txtRemain.Text)
        '   Dim CrdCheck As Integer = ChangeNumber(UC_Purchase.U.CustID)
        Dim InAmt As Double = PayAmt_

        Dim PCur As Boolean = FrmPurchaseOption.ChkPurByCury.Checked
        Dim S_Total As Double = ChangeNumber(txtSubTotal.Text)

        Dim foc_ As Double = ChangeNumber(txtFOC.Text)
        Dim Srv_Amt As Double = 0 'ChangeNumber(txtServices.Text)
        Dim Prv_Amt As Double = ChangeNumber(txtRemKs.Text)
        Dim Prv_AmtF As Double = ChangeNumber(txtRemC.Text)
        Dim TotalRemain As Double = ChangeNumber(txtTotalRemain.Text)

        Dim Lbl_P() As String
        ReDim Lbl_P(9)
        Lbl_P(0) = Vr_Footer_SubTotal
        Lbl_P(1) = Vr_Footer_Dis
        Lbl_P(2) = Vr_Footer_FOC
        Lbl_P(3) = ""
        Lbl_P(4) = Vr_Footer_Total
        Lbl_P(5) = Vr_Footer_Ca_Cash
        Lbl_P(6) = Vr_Footer_Crd_Rem ' lbl_Rem.Text & " "
        Lbl_P(7) = "ယခင်ကျန်ငွေ" & " "
        Lbl_P(8) = lbl_TotalRem.Text & " "
        Lbl_P(9) = ""

        VouFooterList = New List(Of Tuple(Of String, String, Boolean))()
        VouFooterList.Add(Tuple.Create(Vr_Footer_SubTotal, Tpc(S_Total), False))
        If Tp(D_Amt) <> "0" Then VouFooterList.Add(Tuple.Create(Vr_Footer_Dis, Tp(D_Amt), False))
        If foc_ <> "0" Then VouFooterList.Add(Tuple.Create(Vr_Footer_FOC, Tp(foc_), False))
        VouFooterList.Add(Tuple.Create(Vr_Footer_Total, Tp(TotalAmt), True))
        VouFooterList.Add(Tuple.Create(Vr_Footer_Ca_Cash, Tp(PayAmt_), False))
        VouFooterList.Add(Tuple.Create(Vr_Footer_Crd_Rem, Tp(RemainAmt), False))

        Dim Lbl_Dta() As String
        ReDim Lbl_Dta(9)
        Lbl_Dta(0) = Tpc(S_Total)
        Lbl_Dta(1) = Tpc(D_Amt)
        Lbl_Dta(2) = Tpc(foc_)
        Lbl_Dta(3) = Tpc(Srv_Amt)
        Lbl_Dta(4) = Tpc(TotalAmt)
        Lbl_Dta(5) = Tpc(PayAmt_)
        Lbl_Dta(6) = Tpc(RemainAmt)
        If chkPrvAmt.Checked = True Then
            If Prv_AmtF > 0 Then
                Lbl_Dta(7) = Tpc(Prv_Amt) & " Ks, " & Tpc(Prv_AmtF) & " " & txtCurStd.Text
                VouFooterList.Add(Tuple.Create("ယခင်ကျန်ငွေ" & " ", Tpc(Prv_Amt) & " Ks, " & Tpc(Prv_AmtF) & " " & txtCurStd.Text, False))
            Else
                Lbl_Dta(7) = Tpc(Prv_Amt) & " Ks"
                VouFooterList.Add(Tuple.Create("ယခင်ကျန်ငွေ" & " ", Tpc(Prv_Amt) & " Ks", False))
            End If
        Else
            Lbl_Dta(7) = "0"
        End If
        VouFooterList.Add(Tuple.Create(lbl_TotalRem.Text & " ", Tp(TotalRemain), False))
        Lbl_Dta(8) = Tpc(TotalRemain)
        Lbl_Dta(9) = "0"

        Dim V_lbl() As String
        ReDim V_lbl(11)
        V_lbl(0) = txtSCName.Text 'CName
        V_lbl(1) = txtAddress.Text
        V_lbl(2) = txtPhNo.Text
        V_lbl(3) = ""
        V_lbl(4) = LoginDate & ": " & TimeOfDay()
        V_lbl(5) = Selected_SalePerson 'LoginUser
        V_lbl(6) = "Purchase"
        V_lbl(7) = ""
        V_lbl(8) = ""
        V_lbl(9) = town_
        V_lbl(10) = dividion_

        Dim Discount_ As Double = ChangeNumber(txtDiscount.Text)
        Dim NetCrdPurAmt As Double = (S_Total - Discount_)

        UC_P2.U.SaveToPurchase(1, CashTp, prt_, Lbl_P, Lbl_Dta, V_lbl, Cash_Amt, Bank_Amt, True, NetCrdPurAmt)
        Me.Close()
    End Sub
    Private Sub txtCash_TextChanged(sender As Object, e As EventArgs) Handles txtCash.TextChanged ', txtDiscount.TextChanged
        CashLabelStd()
    End Sub

    Private Sub txtDiscount_MouseDown(sender As Object, e As KeyEventArgs) Handles txtDiscount.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                DisKeyDown()
        End Select
    End Sub
    Private Sub DisKeyDown()
        Dim Discount_ As Double = ChangeNumber(txtDiscount.Text)
        Dim SubTotal_ As Double = ChangeNumber(txtSubTotal.Text)
        isDiscountKDownAmt = Discount_
        Dim DisRate As Double = 0
        DisRate = (100 * Discount_) / SubTotal_
        For i As Integer = 0 To UC_P2.dt_Src.Rows.Count - 1
            With UC_P2.dt_Src.Rows(i)
                If .Item("isFOC") = 1 Then
                    Dim d_s As Double = (.Item("BPrice") * DisRate) / 100
                    .Item("BDis") = d_s
                    .Item("Total") = (.Item("BPrice") - d_s) * (.Item("Qty"))
                    .Item("BDisPer") = d_s * (.Item("Qty"))
                End If
            End With
        Next
        UC_Purchase.AddingToDgv()
        Calculate()
    End Sub
    Private Sub txtDisP_MouseDown(sender As Object, e As KeyEventArgs) Handles txtDisP.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                DisPKeyDown()
        End Select
    End Sub
    Private Sub DisPKeyDown()
        Dim SubTotal_ As Double = ChangeNumber(txtSubTotal.Text)
        Dim DisRate As Double = ChangeNumber(txtDisP.Text)
        isDisKDownAmt = DisRate
        For i As Integer = 0 To UC_P2.dt_Src.Rows.Count - 1
            With UC_P2.dt_Src.Rows(i)
                If .Item("isFOC") = 1 Then
                    Dim d_s As Double = (.Item("BPrice") * DisRate) / 100
                    .Item("BDis") = d_s
                    .Item("Total") = (.Item("BPrice") - d_s) * (.Item("Qty"))
                    .Item("BDisPer") = d_s * (.Item("Qty"))
                End If
            End With
        Next
        UC_Purchase.AddingToDgv()
        Calculate()
    End Sub
    Private Sub Calculate()
        Dim SubTotal_ As Double = ChangeNumber(txtSubTotal.Text)
        Dim Discount_ As Double = ChangeNumber(txtDiscount.Text)
        Dim DisRate As Double = ChangeNumber(txtDisP.Text)
        txtDiscount.Text = Discount_
        Dim Total As Double = SubTotal_ - Discount_
        UC_P2.lbl_Total.Text = Tp(Total)
        txtTotal.Text = Total
        txtDisP.Text = DisRate

        Dim pAmt As Double = ChangeNumber(txtCash.Text)
        txtRemain.Text = Tp(Total - pAmt)
        Dim PrvAmt As Double = 0

        If txtCurStd.Text <> "" Then
            PrvAmt = ChangeNumber(txtRemC.Text)
        Else
            PrvAmt = ChangeNumber(txtRemKs.Text)
        End If
        txtTotalRemain.Text = Tp((PrvAmt + Total) - pAmt)

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click
        Me.Close()
    End Sub
End Class
