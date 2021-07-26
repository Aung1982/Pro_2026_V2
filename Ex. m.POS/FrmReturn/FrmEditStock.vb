Public Class FrmEditStock
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If txtName.Text = "" And txtStore.Text = "" Then
            MsgBox("Unable to Edit!")
            Exit Sub
        End If
        If CboItCatg.Text = "" Then
            MsgBox("Select Categores!")
            Exit Sub
        End If
        UCRtnEdit.U.EditStock_(txtStore.Text, txtName.Text, CboItCatg.Text, cboUnit.Text, ChangeNumber(txtReorder.Text), txtBarcode.Text)
        Me.Close()
    End Sub



End Class