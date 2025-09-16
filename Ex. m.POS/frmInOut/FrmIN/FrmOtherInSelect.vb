Public Class FrmOtherInSelect
    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        frmOtherIn.Text = Button5.Text
        frmOtherIn.ShowDialog()
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        frmOtherIn.Text = Button6.Text
        frmOtherIn.ShowDialog()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        frmOtherIn.Text = ""
        Me.Close()
        FrmIn.Show()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        frmOtherIn.Text = Button1.Text
        frmOtherIn.ShowDialog()
    End Sub
End Class