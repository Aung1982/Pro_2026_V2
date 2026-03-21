'Public Class 
Imports System.Drawing.Drawing2D

Public Class FrmSaleComplete

    Private closeTimer As New Timer()

    Private Sub FrmToastSuccess_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.FormBorderStyle = FormBorderStyle.None
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.ShowInTaskbar = False
        Me.TopMost = True
        Me.Width = 575
        Me.Height = 201
        Me.BackColor = Color.FromArgb(238, 238, 238)

        RoundForm(9)

        closeTimer.Interval = 1500
        AddHandler closeTimer.Tick, AddressOf CloseTimer_Tick
        closeTimer.Start()
    End Sub

    Private Sub CloseTimer_Tick(sender As Object, e As EventArgs)
        closeTimer.Stop()
        Me.Close()
    End Sub

    Private Sub RoundForm(radius As Integer)
        Dim path As New GraphicsPath()
        Dim rect As New Rectangle(0, 0, Me.Width, Me.Height)
        Dim d As Integer = radius * 2

        path.StartFigure()
        path.AddArc(rect.X, rect.Y, d, d, 180, 90)
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90)
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90)
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90)
        path.CloseFigure()

        Me.Region = New Region(path)
    End Sub

    Public Shared Sub ShowToast(messageText As String, Optional titleText As String = "Save")
        Dim f As New FrmSaleComplete()
        f.lblTitle.Text = titleText
        f.lblMessage.Text = messageText
        f.Show()
    End Sub



    Private Sub Panel2_MouseClick(sender As Object, e As MouseEventArgs) Handles Panel2.MouseClick
        Me.Close()
    End Sub
End Class