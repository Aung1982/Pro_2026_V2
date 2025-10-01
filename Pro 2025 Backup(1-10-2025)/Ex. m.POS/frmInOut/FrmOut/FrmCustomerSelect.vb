Public Class FrmCustomerSelect
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        FrmCustomerOut.Text = ""
        Me.Close()
        'FrmOut.Show()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        FrmCustomerOut.Text = Button5.Text
        FrmCustomerOut.ShowDialog()
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        FrmCustomerOut.Text = Button6.Text
        FrmCustomerOut.ShowDialog()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        FrmCustomerOut.Text = Button1.Text
        FrmCustomerOut.ShowDialog()
    End Sub
End Class