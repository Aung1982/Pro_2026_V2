Public Class FrmSetSaleNumPad
    Dim UC_Sale As UCSale = New UCSale

    Public SaleU1, SaleU2, SaleU3, SaleU4 As Double
        'Public SalesUnitName As String
        'Public SalesUnitAmount As String
        Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click, Button2.Click, Button3.Click, Button4.Click, Button5.Click, Button6.Click, Button7.Click, Button8.Click, Button9.Click, Button10.Click, Button12.Click
            Dim lbl As Button = CType(sender, Button)
            txtQty.Text = txtQty.Text & lbl.Text
        End Sub

        Private Sub Label6_Click(sender As Object, e As EventArgs) Handles lblUnit1.Click
            txtQty.Text = ""
        End Sub


    Private Sub Button11_Click(sender As Object, e As EventArgs) Handles Button11.Click 'Close
        Me.Close()
    End Sub

    Private Sub FrmSetSaleQty_Load(sender As Object, e As EventArgs) Handles Me.Load

    End Sub

End Class