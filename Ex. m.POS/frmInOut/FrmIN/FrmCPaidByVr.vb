Imports Newtonsoft.Json.Linq

Public Class FrmCPaidByVr
    Private Sub uiBtnAdd_Click(sender As Object, e As EventArgs) Handles uiBtnAdd.Click
        txtRemark.Text = UnUsedRemove(txtRemark.Text)

        Dim caid_ As Integer = ChangeNumber(CAID.Text)
        If caid_ = 0 Then
            MsgBox("Invalid Customer!")
            Exit Sub
        End If
        'If cboStation.Text = "" Then
        '    MsgBox("Select Store!")
        '    Exit Sub
        'End If
        Dim bankName As String = cboBankName.Text
        If bankName = "" Then
            MsgBox("Select CASH / BANK !")
            Exit Sub
        End If

        'New Insert
        Dim D_AID As Integer = ChangeNumber(DAID.Text)
        Dim Dm_AID As Integer = ChangeNumber(DmAID.Text)

        Dim Deli As String = txtDName.Text

        If Me.Text = "Deli COD ရငွေ" Then
            If D_AID = 0 Or Deli = "" Then
                MsgBox("Deli COD ရငွေ ပေချေ၍ မရပါ။")
                Me.Close()
            End If
        End If
        'End insert

        Dim Amt As Double = ChangeNumber(txtCash.Text)
        Dim tAmt As Double = ChangeNumber(txtTotal.Text)
        Dim pAmt As Double = ChangeNumber(txtPaidAmt.Text)
        If (tAmt - pAmt) < Amt Then
            MsgBox("ကျန်ငွေထက် ပေးငွေကများနေသည်၊ ငွေပေးချေမရပါ။")
            Exit Sub
        End If
        If txtVr.Text <> "" And caid_ > 0 Then
            Dim VNo As String = txtVr.Text
            Dim jsonObjectnew As New JObject()
            jsonObjectnew("caid_") = caid_.ToString
            jsonObjectnew("bankName") = bankName
            jsonObjectnew("D_AID") = D_AID.ToString
            jsonObjectnew("Dm_AID") = Dm_AID.ToString
            jsonObjectnew("Deli") = Deli
            jsonObjectnew("Amt") = Amt.ToString
            jsonObjectnew("txtCName") = txtCName.Text
            jsonObjectnew("txtRemark") = txtRemark.Text
            jsonObjectnew("txtSDt") = txtSDt.Text
            jsonObjectnew("VNo") = VNo
            jsonObjectnew("MeText") = Me.Text
            jsonObjectnew("LoginStore") = LoginStore
            jsonObjectnew("LoginCashAccount") = LoginCashAccount
            jsonObjectnew("RegKey") = RegKey
            jsonObjectnew("RegAcNo") = RegAcNo
            If Me.Text = "Deli COD ရငွေ" Then
                jsonObjectnew("Type") = "CInCODYa"
            Else
                jsonObjectnew("Type") = "CInByVou"
            End If

            Me.Cursor = Cursors.WaitCursor
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/CPaidByVr_Add", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    Print()
                    Dim isdli As Boolean = False
                    If FrmCustomerInPaidByVouOnly.Text = "Deli COD ရငွေ" Then
                        isdli = True
                    End If
                    FrmCustomerInPaidByVouOnly.PaidByVouchercusp(FrmCustomerInPaidByVouOnly.txtSDate.Value.ToString("yyyy-MM-dd"), FrmCustomerInPaidByVouOnly.txtEDate.Value.ToString("yyyy-MM-dd"),
                                                                 FrmCustomerInPaidByVouOnly.CAID, "CustomerIn", FrmCustomerInPaidByVouOnly.Text, isdli)
                End If
                Me.Cursor = Cursors.Arrow
                MsgBox(responseDictnew("message").ToString)

                Me.Close()
            End If
        Else
            MsgBox("Invalid Edit!")
        End If
        Me.Cursor = Cursors.Arrow
    End Sub

    Private Sub Print()
        If chkPrint.Checked = True Then
            AddToVrDGV()
            Dim Lbl_P() As String
            ReDim Lbl_P(9)
            Lbl_P(0) = "သင့်ငွေ"
            Lbl_P(1) = "ပေးပြီးငွေ"
            Lbl_P(2) = ""
            Lbl_P(3) = ""
            Lbl_P(4) = "ကျန်ငွေ"
            Lbl_P(5) = "ရငွေ"
            Lbl_P(6) = ""
            Lbl_P(7) = ""
            Lbl_P(8) = ""
            Lbl_P(9) = ""
            Dim tAmt As Double = ChangeNumber(txtTotal.Text)
            Dim pAmt As Double = ChangeNumber(txtPaidAmt.Text)
            Dim RAmt As Double = ChangeNumber(txtRAmt.Text)
            Dim Amt As Double = ChangeNumber(txtCash.Text)

            VouFooterList = New List(Of Tuple(Of String, String, Boolean))()
            VouFooterList.Add(Tuple.Create("သင့်ငွေ", Tpc(tAmt), False))
            VouFooterList.Add(Tuple.Create("ပေးပြီးငွေ", Tpc(pAmt), False))
            VouFooterList.Add(Tuple.Create("ကျန်ငွေ", Tpc(RAmt), False))
            VouFooterList.Add(Tuple.Create("ရငွေ", Tpc(Amt), True))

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
    End Sub
    Private Sub AddToVrDGV()
        Dim Amt As Double = ChangeNumber(txtCash.Text)
        Prt_Vr_DGV_2.Rows.Clear()
        'For j = 0 To SDgv.RowCount - 1
        '    With SDgv.Rows(j)
        Prt_Vr_DGV_2.Rows.Add()
        Prt_Vr_DGV_2.Rows(0).Cells(0).Value = "1" ' .Cells(0).Value
        Prt_Vr_DGV_2.Rows(0).Cells(1).Value = Me.Text ' "Customer မှ ဘောက်ချာလိုက် အကြွေးဆပ်" '.Cells(2).Value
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
        'Dim bTable As DataTable = Get_BankCADataTable(1, LoginCashAccount, True)
        cboBankName.DataSource = CashAccount_Table
        cboBankName.DisplayMember = "Account"
        cboBankName.Text = "CASH"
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