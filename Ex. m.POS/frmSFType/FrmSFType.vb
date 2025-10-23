Public Class FrmSFType
    Private Sub uiBtnAdd_Click(sender As Object, e As EventArgs) Handles uiBtnAdd.Click
        Me.Close()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        RegKey = "OffRegNo"
        FrmRegOffline.ShowDialog()
    End Sub
End Class