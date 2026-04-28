Public Class FrmIsRePrintYesNo
    Public isYes As Boolean
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        isYes = False
        Me.Close()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        isYes = True
        Me.Close()
    End Sub

    Private Sub FrmIsRePrintYesNo_Load(sender As Object, e As EventArgs) Handles Me.Load
        isYes = False
        Me.ControlBox = False
    End Sub
End Class