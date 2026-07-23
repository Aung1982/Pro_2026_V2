Public Class FrmSetSaleQty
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

    Private Sub txtU1_Click(sender As Object, e As EventArgs) Handles txtU1.Click, txtU2.Click, txtU3.Click
        SetSaleTypeBackColor()

        Dim lbl As Label = CType(sender, Label)
        lbl.BackColor = Color.FromArgb(26, 92, 107)
        lbl.ForeColor = Color.White
    End Sub

    Private Sub Button11_Click(sender As Object, e As EventArgs) Handles Button11.Click 'Close
        SelectSaleType()
        UC_Sale.SaledUnitQty = ChangeNumber(txtQty.Text)
        Me.Close()
    End Sub


    Private Sub SetSaleTypeBackColor()
        txtU1.BackColor = Color.White ' Color.FromArgb(26, 92, 107)
        txtU2.BackColor = Color.White '  Color.FromArgb(26, 92, 107)
        txtU3.BackColor = Color.White '  Color.FromArgb(26, 92, 107)

        txtU1.ForeColor = Color.Black
        txtU2.ForeColor = Color.Black
        txtU3.ForeColor = Color.Black
    End Sub

    Private Sub FrmSetSaleQty_Load(sender As Object, e As EventArgs) Handles Me.Load
        SetSaleTypeBackColor()


        SaleU1 = 0
        SaleU2 = 0
        SaleU3 = 0
        SaleU4 = 0

        Select Case UC_Sale.SaledUnitPosition
            Case 1
                txtU1.BackColor = Color.FromArgb(26, 92, 107)
                txtU1.ForeColor = Color.White
            Case 2
                txtU2.BackColor = Color.FromArgb(26, 92, 107)
                txtU2.ForeColor = Color.White
            Case 3
                txtU3.BackColor = Color.FromArgb(26, 92, 107)
                txtU3.ForeColor = Color.White
            Case Else
                txtU1.BackColor = Color.FromArgb(26, 92, 107)
                txtU1.ForeColor = Color.White
        End Select
    End Sub
    Private Sub SelectSaleType()
        Select Case Color.FromArgb(26, 92, 107)
            Case txtU1.BackColor
                UC_Sale.SaledUnitPosition = 1
                UC_Sale.SaledUnitName = txtU1.Text
            Case txtU2.BackColor
                UC_Sale.SaledUnitName = txtU2.Text
                UC_Sale.SaledUnitPosition = 2
            Case txtU3.BackColor
                UC_Sale.SaledUnitName = txtU3.Text
                UC_Sale.SaledUnitPosition = 3
        End Select
    End Sub
    ' SaledUnitQty = 0
    'SaledUnitPosition = 1
    'SaledUnitName = lblu1
End Class