Public Class FrmSelectCurrency
    Public ExcCurrency As Integer
    Private Sub FrmSelectCurrency_Load(sender As Object, e As EventArgs) Handles Me.Load
        RadForegin.Text = Std_Currency & " (Foregin)"
        ExcCurrency = 0
    End Sub

    Private Sub uiBtnAdd_Click(sender As Object, e As EventArgs) Handles uiBtnAdd.Click
        If RadForegin.Checked = True Then
            ExcCurrency = 1
        Else
            ExcCurrency = 0
        End If
        Me.Close()
    End Sub
End Class