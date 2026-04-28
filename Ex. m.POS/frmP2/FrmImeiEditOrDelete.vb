Public Class FrmImeiEditOrDelete
    Public Action As Integer

    Private Sub FrmImeiEditOrDelete_Load(sender As Object, e As EventArgs) Handles Me.Load
        Action = 0
        Me.ControlBox = False
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        Action = 1
        Close()
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Action = 2
        Close()
    End Sub
End Class