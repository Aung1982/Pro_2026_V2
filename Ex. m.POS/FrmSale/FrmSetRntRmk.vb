Public Class FrmSetRntRmk
    Public isReturn As Boolean
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button3.Click
        isReturn = True
        Me.Close()
    End Sub

    Private Sub FrmSetRntRmk_Load(sender As Object, e As EventArgs) Handles Me.Load
        txtRmk.Text = ""
        Me.ControlBox = False
    End Sub

    Private Sub txtRmk_KeyDown(sender As Object, e As KeyEventArgs) Handles txtRmk.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                isReturn = True
                Me.Close()
        End Select
    End Sub

    Private Sub FrmSetRntRmk_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        txtRmk.Text = UnUsedRemove(txtRmk.Text)
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        isReturn = False
        Me.Close()
    End Sub
End Class