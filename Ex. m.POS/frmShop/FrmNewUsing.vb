Public Class FrmNewUsing
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub

    Private Sub FrmNewUsing_Load(sender As Object, e As EventArgs) Handles Me.Load
        Label6.Text = RegAcNo
        Me.ControlBox = False
    End Sub
End Class