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

        ''Me.StartPosition = FrmDeshboard.StartPosition
        ''Dim y As Integer = FrmDeshboard.ge Screen.PrimaryScreen.WorkingArea.Height - FrmDeshboard.Height
        ''Dim x As Integer = x = Screen.PrimaryScreen.WorkingArea.Width - FrmDeshboard.Width
        '' Me.Location = New Point(x, y)
    End Sub
End Class