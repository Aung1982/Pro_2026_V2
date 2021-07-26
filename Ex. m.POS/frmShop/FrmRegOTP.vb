Public Class FrmRegOTP
    Private Sub FrmRegOTP_Load(sender As Object, e As EventArgs) Handles Me.Load
        txtRegPhNo.Text = ""
    End Sub

    Private Sub btnOtpSend_Click(sender As Object, e As EventArgs) Handles btnOtpSend.Click
        txtRegPhNo.Text = ChangePhNoNumber(txtRegPhNo.Text)
        Dim VlaidPh As String = ValidPhNo(txtRegPhNo.Text)
        If VlaidPh <> "" Then
            MsgBox(VlaidPh)
            Exit Sub
        Else
            Me.Close()
        End If
    End Sub
End Class