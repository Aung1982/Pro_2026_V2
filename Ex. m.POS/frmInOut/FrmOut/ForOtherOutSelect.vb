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
End Class