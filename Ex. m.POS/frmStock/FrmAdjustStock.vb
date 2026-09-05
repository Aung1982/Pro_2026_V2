'Public Class FrmAdjustStock
'    Public isOk As Boolean
'    Private Sub Button3_Click(sender As Object, e As EventArgs)
'        isOk = False
'        Me.Close()
'    End Sub

'    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
'        isOk = True
'        Me.Close()
'    End Sub

'    Private Sub FrmAdjustStock_Load(sender As Object, e As EventArgs) Handles Me.Load
'        isOk = False
'        'Me.ControlBox = False
'    End Sub
'End Class
Public Class FrmAdjustStock
    Public isOk As Boolean
    Private Sub Button3_Click(sender As Object, e As EventArgs)
        isOk = False
        Me.Close()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        isOk = True
        Me.Close()
    End Sub

    Private Sub FrmAdjustStock_Load(sender As Object, e As EventArgs) Handles Me.Load
        isOk = False
        'Me.ControlBox = False
    End Sub
End Class