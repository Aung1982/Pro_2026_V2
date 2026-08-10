Imports System.ComponentModel
Imports System.Drawing.Drawing2D

Public Class CustomProgressBar
    Inherits Control

    Private _maximum As Integer = 100
    Private _value As Integer = 0
    Private _progressColor As Color = Color.FromArgb(255, 110, 0)   'orange
    Private _trackColor As Color = Color.FromArgb(90, 125, 140)     'gray-blue
    Private _cornerRadius As Integer = 8

    Public Sub New()
        Me.DoubleBuffered = True
        Me.Size = New Size(480, 12)
    End Sub

    <Category("Custom")>
    Public Property Maximum As Integer
        Get
            Return _maximum
        End Get
        Set(value As Integer)
            If value <= 0 Then value = 1
            _maximum = value
            If _value > _maximum Then _value = _maximum
            Me.Invalidate()
        End Set
    End Property

    <Category("Custom")>
    Public Property Value As Integer
        Get
            Return _value
        End Get
        Set(value As Integer)
            If value < 0 Then value = 0
            If value > _maximum Then value = _maximum
            _value = value
            Me.Invalidate()
        End Set
    End Property

    <Category("Custom")>
    Public Property ProgressColor As Color
        Get
            Return _progressColor
        End Get
        Set(value As Color)
            _progressColor = value
            Me.Invalidate()
        End Set
    End Property

    <Category("Custom")>
    Public Property TrackColor As Color
        Get
            Return _trackColor
        End Get
        Set(value As Color)
            _trackColor = value
            Me.Invalidate()
        End Set
    End Property

    <Category("Custom")>
    Public Property CornerRadius As Integer
        Get
            Return _cornerRadius
        End Get
        Set(value As Integer)
            If value < 1 Then value = 1
            _cornerRadius = value
            Me.Invalidate()
        End Set
    End Property

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias

        Dim rectBack As New Rectangle(0, 0, Me.Width - 1, Me.Height - 1)

        Using pathBack As GraphicsPath = GetRoundedPath(rectBack, _cornerRadius),
              brBack As New SolidBrush(_trackColor)

            e.Graphics.FillPath(brBack, pathBack)
        End Using

        Dim percent As Double = _value / _maximum
        Dim fillWidth As Integer = CInt((Me.Width - 1) * percent)

        If fillWidth > 0 Then
            Dim rectFill As New Rectangle(0, 0, fillWidth, Me.Height - 1)

            Using pathFill As GraphicsPath = GetRoundedPath(rectFill, _cornerRadius),
                  brFill As New SolidBrush(_progressColor)

                e.Graphics.FillPath(brFill, pathFill)
            End Using
        End If
    End Sub

    Private Function GetRoundedPath(rect As Rectangle, radius As Integer) As GraphicsPath
        Dim path As New GraphicsPath()

        If rect.Width <= 0 OrElse rect.Height <= 0 Then
            Return path
        End If

        Dim d As Integer = radius * 2

        If d > rect.Width Then d = rect.Width
        If d > rect.Height Then d = rect.Height

        path.StartFigure()
        path.AddArc(rect.X, rect.Y, d, d, 180, 90)
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90)
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90)
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90)
        path.CloseFigure()

        Return path
    End Function
End Class