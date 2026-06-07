Public Class FrmIsSaleCancelYesNo
    Public vNo As String
    Public isYes As Boolean
    Private Sub FrmIsSaleCancelYesNo_Load(sender As Object, e As EventArgs) Handles Me.Load
        lblInfo.Text = vNo & "  အား ဖျက်၍ အရောင်းစာရင်းပြန်သွင်းမည်။"
        isYes = False
        Me.ControlBox = False
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        isYes = True
        Me.Close()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        isYes = False
        Me.Close()
    End Sub
End Class