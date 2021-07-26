Public Class FrmSaleSdraftCName
    Private Sub FrmSaleSdraftCName_Load(sender As Object, e As EventArgs) Handles Me.Load
        txtSearch.Text = ""
    End Sub

    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Me.Close()
        End Select
    End Sub
End Class