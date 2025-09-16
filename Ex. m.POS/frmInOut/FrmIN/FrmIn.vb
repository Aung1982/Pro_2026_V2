Public Class FrmIn
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Close()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Hide()
        FrmOtherInSelect.ShowDialog()
    End Sub

    Private Sub Button16_Click(sender As Object, e As EventArgs) Handles Button16.Click
        Me.Hide()
        FrmCustomerInSelect.ShowDialog()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Hide()
        FrmSupplierSelect.ShowDialog()



    End Sub

    Private Sub FrmIn_Load(sender As Object, e As EventArgs) Handles Me.Load
        FrmCustomerIn.CAID = 0
        FrmCustomerIn.CName = ""

        FrmSupplierIn.SAID = 0
        FrmSupplierIn.CName = ""

        frmOtherIn.OAID = 0
        frmOtherIn.OName = ""
    End Sub
End Class