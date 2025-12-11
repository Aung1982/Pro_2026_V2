Public Class ForOtherOutSelect
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Close()
        FrmOut.Show()
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        'FrmOtherOut.Text = Button6.Text
        FrmBankLoneForPaid.ShowDialog()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        FrmOtherOut.Text = Button5.Text
        FrmOtherOut.ShowDialog()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Width = 5
        Me.Height = 5

        FrmPrepaidExpensesSelect.ShowDialog()
        Me.Width = 257
        Me.Height = 244
    End Sub
End Class