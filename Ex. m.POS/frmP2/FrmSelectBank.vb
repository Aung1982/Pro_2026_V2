Imports Newtonsoft.Json.Linq

Public Class FrmSelectBank
    Public SaleDone As Boolean
    Private Sub CB()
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
    End Sub
    Private Sub FrmSelectBank_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            If CashAccount_Table.Rows.Count = 0 Then
                CB()
                'CashAccount_Table = Api_DtTable("http://" & ApiUrl & "/api/Shop/sp_getCashAccountCashBankAmount/" & DbName & "/" & RegKey & "/" & LoginCashAccount.Replace("/", "^") & "/" & LoginStore.Replace("/", "^"))
            End If
        Catch ex As Exception
            CB()
            'CashAccount_Table = Api_DtTable("http://" & ApiUrl & "/api/Shop/sp_getCashAccountCashBankAmount/" & DbName & "/" & RegKey & "/" & LoginCashAccount.Replace("/", "^") & "/" & LoginStore.Replace("/", "^"))
        End Try

        cboBankName.DataSource = CashAccount_Table 'Get_BankCADataTable(1, LoginCashAccount, False)
        cboBankName.DisplayMember = "Account"

        SaleDone = False
    End Sub
    Private Sub txtCash_TextChanged(sender As Object, e As EventArgs) Handles txtCash.TextChanged
        txtBankAmt.Text = ChangeNumber(txtTotal.Text) - ChangeNumber(txtCash.Text)
    End Sub
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click

        Dim CAmt As Double = ChangeNumber(txtCash.Text)
        Dim BAmt As Double = ChangeNumber(txtBankAmt.Text)
        Dim TAmt As Double = ChangeNumber(txtTotal.Text)
        If (CAmt + BAmt) <> TAmt Then
            MsgBox("ငွေ Amount မကိုက်ပါ။")
            Exit Sub
        Else
            If cboBankName.Text = "" Then
                MsgBox("ဘဏ်အမည် ထည့်ပါ။")
                Exit Sub
            End If
            If cboBankName.Text = "CASH" Then
                MsgBox("ဘဏ်အမည် ရွေးချယ်ပါ။")
                Exit Sub
            End If

            SaleDone = True
            Me.Close()
        End If

    End Sub

    Private Sub Label6_Click(sender As Object, e As EventArgs) Handles Label6.Click
        SaleDone = False
        Me.Close()
    End Sub
End Class