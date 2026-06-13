
Public Class FrmExpireUpdateYesNo
    Public isExpiredEdit As Boolean

    Private Sub FrmImeiEditOrDelete_Load(sender As Object, e As EventArgs) Handles Me.Load
        isExpiredEdit = False
        Me.ControlBox = True
    End Sub

        Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        isExpiredEdit = True
        Close()
        End Sub

        Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        isExpiredEdit = False
        Close()
        End Sub
    End Class