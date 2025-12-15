Public Class ForOtherOutSelect
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Width = 5
        Me.Height = 5
        Me.Close()
        FrmOut.Show()
        Me.Width = 257
        Me.Height = 309
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Me.Width = 5
        Me.Height = 5
        FrmBankLoneForPaid.ShowDialog()
        Me.Width = 257
        Me.Height = 309
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Me.Width = 5
        Me.Height = 5
        FrmOtherOut.Text = Button5.Text
        FrmOtherOut.ShowDialog()
        Me.Width = 257
        Me.Height = 309
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Width = 5
        Me.Height = 5

        FrmPrepaidExpensesSelect.ShowDialog()
        Me.Width = 257
        Me.Height = 309
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Width = 5
        Me.Height = 5
        FrmPaidForTax.ShowDialog()
        Me.Width = 257
        Me.Height = 309
    End Sub
End Class