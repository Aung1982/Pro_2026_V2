Imports Newtonsoft.Json.Linq

Public Class FrmSupplierEditByVr
    Private Sub uiBtnAdd_Click(sender As Object, e As EventArgs) Handles uiBtnAdd.Click

        Dim bankName As String = cboBankName.Text
        If bankName = "" Then
            MsgBox("Fill CASH or BANK")
            Exit Sub
        End If

        Dim caid_ As Integer = ChangeNumber(CAID.Text)
        Dim tAmt As Double = ChangeNumber(txtTotal.Text)
        Dim pAmt As Double = ChangeNumber(txtPaidAmt.Text)
        Dim OrgPAmt As Double = ChangeNumber(txtOrgPaidAmt.Text)
        If (tAmt < pAmt) Then
            MsgBox("ကျသင့်ငွေထက် ပေးငွေကများနေသည်၊ ပြင်မရပါ။")
            Exit Sub
        End If

        If txtVr.Text <> "" And caid_ > 0 Then
            Dim STime As String = Now.TimeOfDay().ToString()
            Dim VNo As String = txtVr.Text

            Dim jsonObjectnew As New JObject()
            jsonObjectnew("caid_") = caid_.ToString
            jsonObjectnew("bankName") = bankName
            jsonObjectnew("CashAccount") = LoginCashAccount
            jsonObjectnew("pAmt") = pAmt.ToString
            jsonObjectnew("OrgPAmt") = OrgPAmt.ToString
            jsonObjectnew("txtCName") = txtCName.Text
            jsonObjectnew("MeText") = "အဝယ် ဘောက်ချာလိုက်ပေးငွေ ပြင်ဆင်ခြင်း" ' FrmSupplierIn.Text
            jsonObjectnew("txtSDt") = txtSDt.Text
            jsonObjectnew("VNo") = VNo
            jsonObjectnew("LoginStore") = LoginStore
            jsonObjectnew("RegKey") = RegKey
            jsonObjectnew("RegAcNo") = RegAcNo
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Me.Cursor = Cursors.WaitCursor
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/SupplierEditByVr_Add", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    Dim dte1 As String = FrmSupplierPaidByVouOnly.txtSDate.Text
                    Dim dte2 As String = FrmSupplierPaidByVouOnly.txtEDate.Text
                    FrmSupplierPaidByVouOnly.PaidByVoucher(dte1, dte2, caid_, "")
                    Me.Cursor = Cursors.Arrow
                    Me.Close()
                End If
                Me.Cursor = Cursors.Arrow
                MsgBox(responseDictnew("message").ToString)
                Me.Close()
            End If
        Else
            MsgBox("Invalid Edit!")
        End If
    End Sub
    Private Sub FrmInEditAmt_Load(sender As Object, e As EventArgs) Handles Me.Load
        Me.Cursor = Cursors.WaitCursor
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
        Me.Cursor = Cursors.Arrow
    End Sub
    Private Sub txtClrs()
        txtPaidAmt.Text = ""
        txtOrgPaidAmt.Text = ""
        txtTotal.Text = ""
        txtVr.Text = ""

    End Sub

    Private Sub FrmCPaidByVr_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        txtClrs()
    End Sub
End Class
