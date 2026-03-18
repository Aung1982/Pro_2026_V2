Imports Newtonsoft.Json.Linq

Public Class FrmSetBankAcc
    Public BankName As String

    'Private Sub CB()
    '    Dim jsonObject As New JObject()
    '    jsonObject("RegKey") = RegKey
    '    jsonObject("LoginCashAccount") = LoginCashAccount
    '    jsonObject("LoginStore") = LoginStore
    '    Dim jsonToSend As String = jsonObject.ToString()
    '    Dim api As ApiResult = PostJsonToApi_DT("Shop/sp_getCashAccountCashBankAmount_2", jsonToSend)
    '    If api.Success Then
    '        CashAccount_Table = api.Table
    '    Else
    '        MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
    '        'Exit Sub
    '    End If
    'End Sub
    Private Sub FrmSetBank_Load(sender As Object, e As EventArgs) Handles Me.Load
        BankName = ""
        txtCash.Text = "0"
        txtBankAmt.Text = txtTotal.Text
        'Try
        '    If CashAccount_Table.Rows.Count = 0 Then
        '        'CashAccount_Table = Api_DtTable("http://" & ApiUrl & "/api/Shop/sp_getCashAccountCashBankAmount/" & DbName & "/" & RegKey &
        '        '                                "/" & LoginCashAccount.Replace("/", "^") & "/" & LoginStore.Replace("/", "^"))
        '        CB()
        '    End If
        'Catch ex As Exception
        '    CB()
        '    'CashAccount_Table = Api_DtTable("http://" & ApiUrl & "/api/Shop/sp_getCashAccountCashBankAmount/" & DbName & "/" & RegKey &
        '    '                                "/" & LoginCashAccount.Replace("/", "^") & "/" & LoginStore.Replace("/", "^"))
        'End Try


        Dim rows = CashAccount_Table.Select("Account <> 'CASH'")
        Dim newDt As DataTable = CashAccount_Table.Clone()
        For Each r In rows
            newDt.ImportRow(r)
        Next
        cboBankAcc.DataSource = newDt
        cboBankAcc.DisplayMember = "Account"
    End Sub

    Private Sub txtCash_TextChanged(sender As Object, e As EventArgs) Handles txtCash.TextChanged
        txtBankAmt.Text = ChangeNumber(txtTotal.Text) - ChangeNumber(txtCash.Text)
    End Sub


    Private Sub Paid()
        Dim CashAmt As Double = ChangeNumber(txtCash.Text)
        Dim BankAmt As Double = ChangeNumber(txtBankAmt.Text)
        Dim TotalAmt As Double = ChangeNumber(txtTotal.Text)
        If (TotalAmt <> (CashAmt + BankAmt)) Then
            MsgBox("ကျသင့်ငွေနှင့် ပေးချေငွေမကိုက်ပါ။")
            Exit Sub
        End If
        If BankAmt > 0 Then
            If cboBankAcc.Text = "" Then
                MsgBox("ဘဏ်အမည် ထည့်ပါ။")
                Exit Sub
            End If
            If cboBankAcc.Text = "CASH" Then
                MsgBox("ဘဏ်အမည် ရွေးချယ်ပါ။")
                Exit Sub
            End If
        End If
        BankName = cboBankAcc.Text
        Me.Close()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Paid()
    End Sub
    Private Sub cboBankAcc_KeyDown(sender As Object, e As KeyEventArgs) Handles cboBankAcc.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Paid()
        End Select
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        BankName = ""
        Me.Close()
    End Sub
End Class