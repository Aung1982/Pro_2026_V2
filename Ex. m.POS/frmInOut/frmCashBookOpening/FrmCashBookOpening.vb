Public Class FrmCashBookOpening
    Private Sub Button16_Click(sender As Object, e As EventArgs) Handles Button16.Click
        Me.Width = 5
        Me.Height = 5
        FrmAddCAccount.ShowDialog()
        Me.Width = 257
        Me.Height = 217
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Close()
    End Sub
End Class