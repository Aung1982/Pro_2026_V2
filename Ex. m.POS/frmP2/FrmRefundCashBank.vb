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
        Try
            If CashAccount_Table.Rows.Count = 0 Then
                CashAccount_Table = Api_DtTable("http://" & ApiUrl & "/api/Shop/sp_getCashAccountCashBankAmount/" & DbName & "/" & RegKey & "/" & LoginCashAccount & "/" & LoginStore)
            End If
        Catch ex As Exception
            CashAccount_Table = Api_DtTable("http://" & ApiUrl & "/api/Shop/sp_getCashAccountCashBankAmount/" & DbName & "/" & RegKey & "/" & LoginCashAccount & "/" & LoginStore)
        End Try

        cboBankName.DataSource = CashAccount_Table
        cboBankName.DisplayMember = "Account"
        Try
            cboBankName.SelectedIndex = 0
        Catch ex As Exception

        End Try

        'cboBankName.Text = "CASH"
    End Sub
End Class