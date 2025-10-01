Public Class FrmShopName
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
    End Sub

    Private Sub FrmShopName_Load(sender As Object, e As EventArgs) Handles Me.Load

        Dim x As Integer
        Dim y As Integer
        x = Screen.PrimaryScreen.WorkingArea.Width
        y = Screen.PrimaryScreen.WorkingArea.Height - Me.Height

        Do Until x = Screen.PrimaryScreen.WorkingArea.Width - Me.Width
            x = x - 1
            Me.Location = New Point(x, y - 300)
        Loop

        ''Me.StartPosition = Form1.StartPosition
        ''Dim y As Integer = Form1.ge Screen.PrimaryScreen.WorkingArea.Height - Form1.Height
        ''Dim x As Integer = x = Screen.PrimaryScreen.WorkingArea.Width - Form1.Width
        '' Me.Location = New Point(x, y)
    End Sub
End Class