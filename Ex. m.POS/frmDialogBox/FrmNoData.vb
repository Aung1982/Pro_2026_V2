Public Class FrmNoData
    Public data_ As String
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Me.Close()
    End Sub

    Private Sub FrmNoData_Load(sender As Object, e As EventArgs) Handles Me.Load
        lblData.Text = data_
    End Sub
End Class