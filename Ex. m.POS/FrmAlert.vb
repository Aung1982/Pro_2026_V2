Public Class FrmAlert
    Private closeTimer As New Timer()

    Public Sub New(ByVal title As String, ByVal message As String)
        InitializeComponent()
        Me.Text = title
        lblMsg.Text = message
    End Sub

    Private Sub FrmAlert_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.TopMost = True
        Me.StartPosition = FormStartPosition.Manual
        Me.Location = New Point(Screen.PrimaryScreen.WorkingArea.Width - Me.Width - 10, 10)
        closeTimer.Interval = 3000 ' auto close after 3 sec
        AddHandler closeTimer.Tick, AddressOf CloseMe
        closeTimer.Start()
    End Sub

    Private Sub CloseMe(sender As Object, e As EventArgs)
        closeTimer.Stop()
        Me.Close()
    End Sub
End Class
