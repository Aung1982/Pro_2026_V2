Public Class FrmPurchasePacking
    Private Sub FrmPurchasePacking_Load(sender As Object, e As EventArgs) Handles Me.Load
        txtPackQty.Text = ""
        txtCoins.Text = ""
        txtPackSize.Text = ""
        txtQty.Text = ""

        txtPackQty.Focus()
    End Sub
    Private Sub txtPackSize_TextChanged(sender As Object, e As EventArgs) Handles txtPackSize.TextChanged, txtCoins.TextChanged, txtPackQty.TextChanged
        ' If St_itmPackSize = 1 Then
        txtQty.Text = (ChangeNumber(txtPackSize.Text) * ChangeNumber(txtPackQty.Text)) + ChangeNumber(txtCoins.Text)
        '    End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
    End Sub
End Class