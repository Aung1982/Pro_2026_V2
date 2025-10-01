Public Class FrmPCashSupplier
    Private Sub FrmPCashSupplier_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Try
        '    If CashSupplier_Table.Rows.Count = 0 Then
        '        Get_CashSupplier()
        '    End If
        'Catch ex As Exception
        '    Get_CashSupplier()
        'End Try
        'txtName.DataSource = CashSupplier_Table
        'txtName.DisplayMember = "Ch_sup"
        txtClrs()
    End Sub
    Private Sub txtClrs()
        txtName.Text = ""
    End Sub
    Private Sub Button16_Click(sender As Object, e As EventArgs) Handles Button16.Click
        Me.Close()
    End Sub

    Private Sub FrmPCashSupplier_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        txtName.Text = txtName.Text.Trim
        txtName.Text = txtName.Text.Replace(vbCrLf, " ")
        txtName.Text = txtName.Text.Replace("'", "")
        txtName.Text = txtName.Text.Replace("""", "")
    End Sub
End Class