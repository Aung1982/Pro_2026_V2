Public Class FrmIn
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Close()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Width = 5
        Me.Height = 5
        FrmOtherInSelect.ShowDialog()
        '257, 217
        Me.Width = 257
        Me.Height = 217
    End Sub

    Private Sub Button16_Click(sender As Object, e As EventArgs) Handles Button16.Click
        Me.Width = 5
        Me.Height = 5
        FrmCustomerInSelect.ShowDialog()
        Me.Width = 257
        Me.Height = 217
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Width = 5
        Me.Height = 5
        FrmSupplierSelect.ShowDialog()
        Me.Width = 257
        Me.Height = 217
    End Sub

    Private Sub FrmIn_Load(sender As Object, e As EventArgs) Handles Me.Load
        FrmCustomerIn.CAID = 0
        FrmCustomerIn.CName = ""

        FrmSupplierIn.SAID = 0
        FrmSupplierIn.CName = ""

        frmOtherIn.OAID = 0
        frmOtherIn.OName = ""

    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click

    End Sub
End Class