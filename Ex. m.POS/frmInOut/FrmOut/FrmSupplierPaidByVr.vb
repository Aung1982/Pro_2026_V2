Imports Newtonsoft.Json.Linq

Public Class FrmSupplierPaidByVr
    Public isCurrency As Boolean
    Private Sub uiBtnAdd_Click(sender As Object, e As EventArgs) Handles uiBtnAdd.Click
        txtRemark.Text = UnUsedRemove(txtRemark.Text)

        Dim caid_ As Integer = ChangeNumber(CAID.Text)
        If caid_ = 0 Then
            MsgBox("Invalid Customer!")
            Exit Sub
        End If

        Dim bankName As String = cboBankName.Text
        If bankName = "" Then
            MsgBox("Select CASH / BANK !")
            Exit Sub
        End If

        Dim Amt As Double = ChangeNumber(txtCash.Text)
        Dim tAmt As Double = ChangeNumber(txtTotal.Text)
        Dim pAmt As Double = ChangeNumber(txtPaidAmt.Text)
        If (tAmt - pAmt) < Amt Then
            MsgBox("ကျန်ငွေထက် ပေးငွေကများနေသည်၊ ငွေပေးချေမရပါ။")
            Exit Sub
        End If
        If txtVr.Text <> "" And caid_ > 0 Then

            'Dim STime As String = Now.TimeOfDay().ToString()
            'New 
            Dim VNo As String = txtVr.Text
            'Dim Abt As String = "By Vr Cash"
            'Dim M_ As String = ""

            'TblBalance AID, IDate, VNo, InAmt, OutAmt, InAmtC, OutAmtC, DisAmt, DisAmtC, SAID, CAID, Abt, Remark, CuryRate, rKey, Store,
            'Type, sTime, bankName, CashAccount, DliAID, DMenAID, DliCashType, CrdSaleAmt, CrdPurchaseAmt, 
            '                  isCrdSale, isCrdPurchase, dueDay, InAmt_b, OutAmt_b

            'Dim cb As String = "OutAmt"
            'If bankName <> "CASH" Then
            '    cb = "OutAmt_b"
            'End If
            'If isCurrency Then
            '    cb = "OutAmtC"
            'End If



            Dim jsonObjectnew As New JObject()
            jsonObjectnew("caid_") = caid_.ToString
            jsonObjectnew("bankName") = bankName

            jsonObjectnew("Amt") = Amt.ToString
            jsonObjectnew("txtCName") = txtCName.Text
            jsonObjectnew("txtRemark") = txtRemark.Text
            jsonObjectnew("txtSDt") = txtSDt.Text
            jsonObjectnew("VNo") = VNo

            jsonObjectnew("LoginStore") = LoginStore
            jsonObjectnew("LoginCashAccount") = LoginCashAccount
            jsonObjectnew("RegKey") = RegKey
            jsonObjectnew("RegAcNo") = RegAcNo
            jsonObjectnew("isCurrency") = isCurrency.ToString
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/SupplierPaidByVr_Add", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    If chkPrint.Checked = True Then
                        AddToVrDGV()
                        Dim Lbl_P() As String
                        ReDim Lbl_P(9)
                        Lbl_P(0) = lblTotal.Text
                        Lbl_P(1) = lblPaidAmt.Text
                        Lbl_P(2) = ""
                        Lbl_P(3) = ""
                        Lbl_P(4) = lblRAmt.Text
                        Lbl_P(5) = lblCash.Text
                        Lbl_P(6) = ""
                        Lbl_P(7) = ""
                        Lbl_P(8) = ""
                        Lbl_P(9) = ""

                        Dim RAmt As Double = ChangeNumber(txtRAmt.Text)

                        VouFooterList = New List(Of Tuple(Of String, String, Boolean))()
                        VouFooterList.Add(Tuple.Create(lblTotal.Text, Tpc(tAmt), False))
                        VouFooterList.Add(Tuple.Create(lblPaidAmt.Text, Tpc(pAmt), False))
                        VouFooterList.Add(Tuple.Create(lblRAmt.Text, Tpc(RAmt), False))
                        VouFooterList.Add(Tuple.Create(lblCash.Text, Tpc(Amt), True))

                        'Dim tAmt As Double = ChangeNumber(txtTotal.Text)
                        'Dim pAmt As Double = ChangeNumber(txtPaidAmt.Text)
                        Dim Lbl_Dta() As String
                        ReDim Lbl_Dta(9)
                        Lbl_Dta(0) = Tpc(tAmt)
                        Lbl_Dta(1) = Tpc(pAmt)
                        Lbl_Dta(2) = ""
                        Lbl_Dta(3) = ""
                        Lbl_Dta(4) = Tpc(RAmt)
                        Lbl_Dta(5) = Tpc(Amt)
                        Lbl_Dta(6) = ""
                        Lbl_Dta(7) = ""
                        Lbl_Dta(8) = ""
                        Lbl_Dta(9) = ""

                        Dim V_lbl() As String
                        ReDim V_lbl(11)
                        V_lbl(0) = txtCName.Text
                        V_lbl(1) = txtAddress.Text
                        V_lbl(2) = txtPh.Text
                        V_lbl(3) = txtVr.Text
                        V_lbl(4) = LoginDate & ": " & TimeOfDay()
                        V_lbl(5) = LoginUser
                        V_lbl(6) = ""
                        V_lbl(7) = "0"
                        V_lbl(8) = ""
                        V_lbl(9) = ""
                        V_lbl(10) = ""
                        Global_Print(Lbl_P, Lbl_Dta, V_lbl, True, x_PrinterName, x_CrPrintVrSize, "")
                    End If

                    Dim dte1 As String = FrmSupplierOut.txtSDate.Text
                    Dim dte2 As String = FrmSupplierOut.txtEDate.Text
                    FrmSupplierOutPaidByVr.PaidByVoucher(dte1, dte2, caid_, "")
                End If
                MsgBox(responseDictnew("message").ToString)
                Me.Close()

                '     M_ = M_ & "INSERT INTO TblBalance (VNo," & cb & ",DisAmt,SAID,Abt,Remark,Store,rKey,sTime,bankName,CashAccount,Type) values (" &
                '"N'" & VNo & "','" & Amt & "','0','" & caid_ & "',N'" & Abt & "',N'" & txtRemark.Text & "',N'" & LoginStore & "','" &
                '             RegKey & "','" & STime & "',N'" & bankName & "',N'" & LoginCashAccount & "','SOutByVou');"

                '     'TblPurchase AID, IDate, VNo, Barcode, StockName, Catg, Qty, Price, Store, SID, rKey, Remark, AVrID, UName, FPrice, CuryRate, ExpDate, rRemark, bankName, SubCatg, BrdnName, isReturn, 
                '     '                         isCreditPurchase, Staff, Counter, Cashier, Device, isConsig, ITime, RQty, RDate, VrPaid, Division, Town

                '     M_ = M_ & "UPDATE TblPurchase SET VrPaid = VrPaid + '" & Amt & "' WHERE AID  IN " &
                '     "(SELECT TOP(1) AID FROM TblPurchase  WHERE IDate = '" & txtSDt.Text & "' and VNo = N'" & txtVr.Text &
                '      "' and SID = '" & CAID.Text & "' and rKey = '" & RegKey & "' ORDER BY AID ASC);"

                '     M_ = M_ & "INSERT INTO TblLog (Action,Usr,rKey,Remark) values (N'ကုန်သွင်းသူသို့ ဘောက်ချာလိုက်ငွေချေခြင်း',N'" & RegAcNo & "','" & RegKey &
                '             "',N'ကုန်သွင်းသူအမည် ၊ " & txtCName.Text & ", မှတ်ချက်၊ " & txtRemark.Text & "');"

                '     If CreateTBL(M_) = True Then
                '         If chkPrint.Checked = True Then
                '             AddToVrDGV()
                '             Dim Lbl_P() As String
                '             ReDim Lbl_P(9)
                '             Lbl_P(0) = lblTotal.Text
                '             Lbl_P(1) = lblPaidAmt.Text
                '             Lbl_P(2) = ""
                '             Lbl_P(3) = ""
                '             Lbl_P(4) = lblRAmt.Text
                '             Lbl_P(5) = lblCash.Text
                '             Lbl_P(6) = ""
                '             Lbl_P(7) = ""
                '             Lbl_P(8) = ""
                '             Lbl_P(9) = ""

                '             Dim RAmt As Double = ChangeNumber(txtRAmt.Text)
                '             'Dim tAmt As Double = ChangeNumber(txtTotal.Text)
                '             'Dim pAmt As Double = ChangeNumber(txtPaidAmt.Text)
                '             Dim Lbl_Dta() As String
                '             ReDim Lbl_Dta(9)
                '             Lbl_Dta(0) = Tpc(tAmt)
                '             Lbl_Dta(1) = Tpc(pAmt)
                '             Lbl_Dta(2) = ""
                '             Lbl_Dta(3) = ""
                '             Lbl_Dta(4) = Tpc(RAmt)
                '             Lbl_Dta(5) = Tpc(Amt)
                '             Lbl_Dta(6) = ""
                '             Lbl_Dta(7) = ""
                '             Lbl_Dta(8) = ""
                '             Lbl_Dta(9) = ""

                '             Dim V_lbl() As String
                '             ReDim V_lbl(11)
                '             V_lbl(0) = txtCName.Text
                '             V_lbl(1) = txtAddress.Text
                '             V_lbl(2) = txtPh.Text
                '             V_lbl(3) = txtVr.Text
                '             V_lbl(4) = LoginDate & ": " & TimeOfDay()
                '             V_lbl(5) = LoginUser
                '             V_lbl(6) = ""
                '             V_lbl(7) = "0"
                '             V_lbl(8) = ""
                '             V_lbl(9) = ""
                '             V_lbl(10) = ""
                '             Global_Print(Lbl_P, Lbl_Dta, V_lbl, x_VrPrtCopy, True, x_PrinterName, x_CrPrintVrSize, "")
                '         End If

                '         Dim dte1 As String = FrmSupplierOut.txtSDate.Text
                '         Dim dte2 As String = FrmSupplierOut.txtEDate.Text
                '         Dim Sq As String = " Where S.rKey = '" & RegKey & "'"
                '         Sq = Sq & " and S.SID = '" & caid_ & "'"
                '         'FrmSupplierOutPaidByVr.PaidByVoucher(Sq & " and S.IDate BETWEEN '" & dte1 & "' AND '" & dte2 & "'")
                '         FrmSupplierOutPaidByVr.PaidByVoucher(dte1, dte2, caid_, "")
                '         'UC_SupplierCredit.ReportSell_2(Sq & " and S.IDate BETWEEN '" & dte1 & "' AND '" & dte2 & "'") ', "", caid_)

                '         Me.Close()
                '     Else
                '         MsgBox("Fail!")
                '         Me.Close()
            End If
        Else
            MsgBox("Invalid Edit!")
        End If
    End Sub
    Private Sub AddToVrDGV()
        Dim Amt As Double = ChangeNumber(txtCash.Text)
        'Dim AmtC As Double = ChangeNumber(txtC)
        Prt_Vr_DGV_2.Rows.Clear()
        'For j = 0 To SDgv.RowCount - 1
        '    With SDgv.Rows(j)
        Prt_Vr_DGV_2.Rows.Add()
        Prt_Vr_DGV_2.Rows(0).Cells(0).Value = "1" ' .Cells(0).Value
        Prt_Vr_DGV_2.Rows(0).Cells(1).Value = "Supplier သို့ ဘောက်ချာလိုက်အကြွေးဆပ်" '.Cells(2).Value
        Prt_Vr_DGV_2.Rows(0).Cells(2).Value = "" '.Cells(3).Value
        Prt_Vr_DGV_2.Rows(0).Cells(3).Value = "" ' Tpc(.Cells(6).Value)
        'If DoDisEnter = True Then
        '    Prt_Vr_DGV_2.Rows(j).Cells(4).Value = Tpc(.Cells(10).Value * .Cells(6).Value)
        'Else
        Prt_Vr_DGV_2.Rows(0).Cells(4).Value = Tpc(Amt) ' Tpc(.Cells(8).Value)
        'End If
        Prt_Vr_DGV_2.Rows(0).Cells(5).Value = "" 'Tpc(.Cells(6).Value)
        Prt_Vr_DGV_2.Rows(0).Cells(6).Value = "" '.Cells(5).Value.ToString
        '    End With
        'Next
    End Sub
    Private Sub FrmInEditAmt_Load(sender As Object, e As EventArgs) Handles Me.Load

        'CashAccount_Table = Api_DtTable("http://" & ApiUrl & "/api/Shop/sp_getCashAccountCashBankAmount/" & DbName & "/" & RegKey & "/" & LoginCashAccount.Replace("/", "^") & "/" & LoginStore.Replace("/", "^"))
        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("LoginCashAccount") = LoginCashAccount
        jsonObject("LoginStore") = LoginStore
        Dim jsonToSend As String = jsonObject.ToString()
        Dim api As ApiResult = PostJsonToApi_DT("Shop/sp_getCashAccountCashBankAmount_2", jsonToSend)
        If api.Success Then
            CashAccount_Table = api.Table
        Else
            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
            'Exit Sub
        End If
        cboBankName.DataSource = CashAccount_Table
        cboBankName.DisplayMember = "Account"
        cboBankName.Text = "CASH"

        If isCurrency Then
            cboBankName.Enabled = False
            lblCash.Text = "ပေးငွေ (" & Std_Currency & ")"
            lblPaidAmt.Text = "ပေးပြီးငွေ (" & Std_Currency & ")"
            lblTotal.Text = "သင့်ငွေ (" & Std_Currency & ")"
            lblRAmt.Text = "ကျန်ငွေ (" & Std_Currency & ")"

        Else
            lblCash.Text = "ပေးငွေ"
            lblPaidAmt.Text = "ပေးပြီးငွေ"
            lblTotal.Text = "သင့်ငွေ"
            lblRAmt.Text = "ကျန်ငွေ"
            cboBankName.Enabled = True
        End If
    End Sub
    Private Sub txtClrs()
        txtCash.Text = ""
        txtPaidAmt.Text = ""
        txtRAmt.Text = ""
        txtRemark.Text = ""
        txtTotal.Text = ""
        txtVr.Text = ""
    End Sub

    Private Sub FrmCPaidByVr_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        txtClrs()
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        FrmSelectVrSetup.ShowDialog()
    End Sub


End Class
