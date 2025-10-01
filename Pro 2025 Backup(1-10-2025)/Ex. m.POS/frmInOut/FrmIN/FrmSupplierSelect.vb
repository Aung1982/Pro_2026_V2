Public Class FrmSupplierSelect
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Close()
        'FrmIn.Show()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        FrmSupplierIn.Text = Button5.Text
        FrmSupplierIn.ShowDialog()
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        FrmSupplierIn.Text = Button6.Text
        FrmSupplierIn.ShowDialog()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        FrmSupplierIn.Text = Button1.Text
        FrmSupplierIn.ShowDialog()
    End Sub
End Class