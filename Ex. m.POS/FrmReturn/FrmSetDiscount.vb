Public Class FrmSetDiscount
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If txtName.Text = "" And txtStore.Text = "" Then
            MsgBox("Unable to Edit!")
            Exit Sub
        End If
        If txtCatg.Text = "" Then
            MsgBox("Select Categores!")
            Exit Sub
        End If
        UCRtnEdit.U.SetDiscount_(txtName.Text, txtStore.Text, ChangeNumber(txtPrc1.Text), ChangeNumber(txtPrc2.Text), ChangeNumber(txtPrc3.Text), ChangeNumber(txtPrc4.Text), txtBCode.Text)
        Me.Close()
    End Sub

End Class