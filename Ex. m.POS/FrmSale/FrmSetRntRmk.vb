Public Class FrmSetRntRmk
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
    End Sub

    Private Sub FrmSetRntRmk_Load(sender As Object, e As EventArgs) Handles Me.Load
        txtRmk.Text = ""
    End Sub

    Private Sub txtRmk_KeyDown(sender As Object, e As KeyEventArgs) Handles txtRmk.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Me.Close()
        End Select
    End Sub

    Private Sub FrmSetRntRmk_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        txtRmk.Text = txtRmk.Text.Trim
        txtRmk.Text = txtRmk.Text.Replace(vbCrLf, " ")
        txtRmk.Text = txtRmk.Text.Replace("'", "")
        txtRmk.Text = txtRmk.Text.Replace("""", "")
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        Me.Close()
    End Sub
End Class