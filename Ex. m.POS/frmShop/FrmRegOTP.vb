Imports System.Drawing.Drawing2D

Public Class FrmRegOTP
    Private Sub FrmRegOTP_Load(sender As Object, e As EventArgs) Handles Me.Load
        MeLoad()
        txtRegPhNo.Text = ""
    End Sub

    Private Sub btnOtpSend_Click(sender As Object, e As EventArgs) Handles btnSend.Click
        txtRegPhNo.Text = ChangePhNoNumber(txtRegPhNo.Text)
        Dim VlaidPh As String = ValidPhNo(txtRegPhNo.Text)
        If VlaidPh <> "" Then
            MsgBox(VlaidPh)
            Exit Sub
        Else
            FrmOTP.OTP_Mail = ""
            If chkMail.Checked = True Then
                If txtEmail.Text <> "" Then
                    If ValidateEmail(txtEmail.Text) = False Then
                        MsgBox("eMail မှားနေပါသည်")
                        Exit Sub
                    Else
                        FrmOTP.OTP_Mail = txtEmail.Text
                    End If
                Else
                    MsgBox("eMail address ထည့်ပါ။")
                    Exit Sub
                End If
            End If
        End If
        Me.Close()
    End Sub

    Public Function ValidateEmail(ByVal strCheck As String) As Boolean
        Try
            Dim vEmailAddress As New System.Net.Mail.MailAddress(strCheck)
        Catch ex As Exception
            Return False
        End Try
        Return True
    End Function
    '========================== New Ui

    Private Sub MeLoad()
        Me.FormBorderStyle = FormBorderStyle.None
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = Color.FromArgb(28, 98, 114)   'teal blue
        Me.DoubleBuffered = True
        ApplyRoundedCorners(28)
    End Sub

    Private Sub FrmSplash_Resize(sender As Object, e As EventArgs) Handles Me.Resize
        ApplyRoundedCorners(28)
    End Sub

    Private Sub ApplyRoundedCorners(radius As Integer)
        Dim path As GraphicsPath = GetRoundedPath(New Rectangle(0, 0, Me.Width, Me.Height), radius)
        Me.Region = New Region(path)
    End Sub
    Private Function GetRoundedPath(rect As Rectangle, radius As Integer) As GraphicsPath
        Dim path As New GraphicsPath()
        Dim d As Integer = radius * 2
        path.StartFigure()
        path.AddArc(rect.X, rect.Y, d, d, 180, 90)
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90)
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90)
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90)
        path.CloseFigure()
        Return path
    End Function
End Class