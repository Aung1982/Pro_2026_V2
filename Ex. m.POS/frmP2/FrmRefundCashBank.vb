Public Class FrmRefundCashBank
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If cboBankName.Text <> "" Then
            Me.Close()
        Else
            MsgBox("Select Bank Name!")
        End If
    End Sub

    Private Sub FrmRefundCashBank_Load(sender As Object, e As EventArgs) Handles Me.Load
        'Dim bTable As DataTable = Get_BankCADataTable(1, LoginCashAccount, False)
        CashAccount_Table = Api_DtTable("http://150.95.89.109:8090/api/Shop/sp_getCashAccountCashBankAmount/" & RegKey & "/" & LoginCashAccount & "/" & LoginStore)
        cboBankName.DataSource = CashAccount_Table
        cboBankName.DisplayMember = "Account"
        'cboBankName.Text = "CASH"
    End Sub
End Class