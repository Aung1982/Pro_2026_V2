Public Class FrmCustomerInSelect
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        FrmCustomerIn.Text = ""
        Me.Close()
        'FrmIn.Width = 257
        'FrmIn.Width = 217
        'FrmIn.Show()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        FrmCustomerIn.Text = Button5.Text
        FrmCustomerIn.ShowDialog()
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        FrmCustomerInPaidByVouOnly.Text = Button6.Text
        FrmCustomerInPaidByVouOnly.ShowDialog()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        FrmCustomerIn.Text = Button2.Text
        FrmCustomerIn.ShowDialog()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        FrmCustomerIn.Text = Button1.Text
        FrmCustomerIn.ShowDialog()
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        FrmCustomerInPaidByVouOnly.Text = Button7.Text
        FrmCustomerInPaidByVouOnly.ShowDialog()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        FrmCustomerIn.Text = Button4.Text
        FrmCustomerIn.ShowDialog()
    End Sub
End Class