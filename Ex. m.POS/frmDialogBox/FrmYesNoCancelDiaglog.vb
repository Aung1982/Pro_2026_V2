Public Class FrmYesNoCancelDiaglog
    Public isYes As Integer ' yes = 1 , no = 0 , cancel = 2
    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        isYes = 2
        Me.Close()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        isYes = 0
        Me.Close()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        isYes = 1
        Me.Close()
    End Sub

    Private Sub FrmYesNoCancelDiaglog_Load(sender As Object, e As EventArgs) Handles Me.Load
        isYes = 0
        Me.ControlBox = False
    End Sub
End Class