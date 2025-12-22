Public Class FrmSupplierOutSelect
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        FrmSupplierOut.Text = ""
        Me.Close()
        'FrmOut.Show()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        FrmSupplierOut.Text = Button5.Text
        FrmSupplierOut.ShowDialog()
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        FrmSupplierPaidByVouOnly.Text = Button6.Text
        FrmSupplierPaidByVouOnly.ShowDialog()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        FrmSupplierOut.Text = Button2.Text
        FrmSupplierOut.ShowDialog()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        FrmSupplierOut.Text = Button1.Text
        FrmSupplierOut.ShowDialog()
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        FrmSupplierOutPaidConsign.ShowDialog()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        FrmSupplierOut.Text = Button4.Text
        FrmSupplierOut.ShowDialog()
    End Sub
End Class