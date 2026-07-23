Public Class FrmSaledCancelYesNoDiaglog
    Public isYes As Boolean
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        isYes = True
        Me.Close()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        isYes = False
        Me.Close()
    End Sub

    Private Sub FrmSaledCancelYesNoDiaglog_Load(sender As Object, e As EventArgs) Handles Me.Load
        isYes = False
    End Sub
End Class