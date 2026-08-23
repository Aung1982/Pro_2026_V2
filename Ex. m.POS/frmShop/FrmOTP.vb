Imports System.ComponentModel
Imports System.Data.SqlClient
Imports System.Drawing.Drawing2D
Public Class FrmOTP
    Public VerifyStd As Boolean
    Private ButtonTimer As New Timer
    Private ButtonCountDown As Integer
    Private BkWorkerStd As Boolean
    Public type_Otp As String
    Public Dm_Ph As String
    Public Dm_AID As Integer
    Public OTP_Mail As String
    Private OTPBoxes() As TextBox
    Private Sub FrmOTP_Load(sender As Object, e As EventArgs) Handles Me.Load
        MeLoad()
        VerifyStd = False
        IniLoad()
        OTPBoxes = {txtOTP1, txtOTP2, txtOTP3, txtOTP4, txtOTP5, txtOTP6}

        For Each txt As TextBox In OTPBoxes
            txt.MaxLength = 1
            txt.TextAlign = HorizontalAlignment.Center
        Next
        SetOTPTextBoxStyle()
        txtOTP1.Focus()
    End Sub
    Private Sub OTP_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtOTP1.KeyPress, txtOTP2.KeyPress, txtOTP3.KeyPress, txtOTP4.KeyPress, txtOTP5.KeyPress, txtOTP6.KeyPress
        'Backspace ကို Allow
        If e.KeyChar = ChrW(Keys.Back) Then
            Return
        End If
        '0 - 9 မဟုတ်ရင် Block
        If Not Char.IsDigit(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub
    Private Sub OTP_TextChanged(sender As Object, e As EventArgs) Handles txtOTP1.TextChanged, txtOTP2.TextChanged, txtOTP3.TextChanged, txtOTP4.TextChanged, txtOTP5.TextChanged, txtOTP6.TextChanged
        Dim currentTextBox As TextBox = DirectCast(sender, TextBox)
        If currentTextBox.Text.Length = 0 Then
            Exit Sub
        End If
        'Digit မဟုတ်တာ တစ်နည်းနည်းနဲ့ ဝင်လာရင် ဖယ်
        If Not Char.IsDigit(currentTextBox.Text(0)) Then
            currentTextBox.Clear()
            Exit Sub
        End If
        Dim currentIndex As Integer = Array.IndexOf(OTPBoxes, currentTextBox)
        'နောက် TextBox ရှိရင် Focus ပြောင်း
        If currentIndex >= 0 AndAlso
       currentIndex < OTPBoxes.Length - 1 Then
            OTPBoxes(currentIndex + 1).Focus()
            OTPBoxes(currentIndex + 1).SelectAll()
        End If
    End Sub
    Private Sub OTP_KeyDown(sender As Object, e As KeyEventArgs) Handles txtOTP1.KeyDown, txtOTP2.KeyDown, txtOTP3.KeyDown, txtOTP4.KeyDown, txtOTP5.KeyDown, txtOTP6.KeyDown
        Dim currentTextBox As TextBox = DirectCast(sender, TextBox)
        Dim currentIndex As Integer = Array.IndexOf(OTPBoxes, currentTextBox)
        'Backspace
        If e.KeyCode = Keys.Back Then
            If currentTextBox.Text = "" AndAlso currentIndex > 0 Then
                OTPBoxes(currentIndex - 1).Focus()
                OTPBoxes(currentIndex - 1).SelectAll()
                e.SuppressKeyPress = True
            End If
            Exit Sub
        End If
        'Left Arrow
        If e.KeyCode = Keys.Left Then
            If currentIndex > 0 Then
                OTPBoxes(currentIndex - 1).Focus()
                OTPBoxes(currentIndex - 1).SelectAll()
            End If
            e.SuppressKeyPress = True
            Exit Sub
        End If
        'Right Arrow
        If e.KeyCode = Keys.Right Then
            If currentIndex < OTPBoxes.Length - 1 Then
                OTPBoxes(currentIndex + 1).Focus()
                OTPBoxes(currentIndex + 1).SelectAll()
            End If
            e.SuppressKeyPress = True
            Exit Sub
        End If
        'CTRL + V = Paste OTP

        If e.Control AndAlso e.KeyCode = Keys.V Then
            PasteOTP()
            e.SuppressKeyPress = True
            Exit Sub
        End If

        'Enter = Verify
        '------------------------------------------
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            VerifyOTP()
        End If
    End Sub
    Private Sub PasteOTP()
        Try
            If Not Clipboard.ContainsText() Then
                Exit Sub
            End If
            Dim code As String = Clipboard.GetText().Trim()
            'Digit တွေပဲယူ
            code = New String(code.Where(Function(c) Char.IsDigit(c)).ToArray())
            If code.Length = 0 Then
                Exit Sub
            End If
            'Maximum 6 လုံး
            If code.Length > 6 Then
                code = code.Substring(0, 6)
            End If
            ClearOTP()
            For i As Integer = 0 To code.Length - 1
                OTPBoxes(i).Text = code(i).ToString()
            Next
            If code.Length >= 6 Then
                txtOTP6.Focus()
                txtOTP6.SelectAll()
            Else
                OTPBoxes(code.Length).Focus()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub
    Private Function GetOTPCode() As String
        Dim otp As String = ""
        For Each txt As TextBox In OTPBoxes
            otp &= txt.Text.Trim()
        Next
        Return otp
    End Function
    Private Sub btnVerify_Click(sender As Object, e As EventArgs) Handles btnVerify.Click
        VerifyOTP()
    End Sub
    Private Sub FocusFirstEmptyOTP()
        For Each txt As TextBox In OTPBoxes
            If String.IsNullOrWhiteSpace(txt.Text) Then
                txt.Focus()
                Exit Sub
            End If
        Next
    End Sub
    Private Sub ClearOTP()
        For Each txt As TextBox In OTPBoxes
            txt.Clear()
        Next
    End Sub
    Private Sub SetOTPTextBoxStyle()
        For Each txt As TextBox In OTPBoxes
            txt.MaxLength = 1
            txt.TextAlign = HorizontalAlignment.Center
            txt.Font = New Font("Segoe UI", 22, FontStyle.Bold)
            txt.BackColor = Color.White
            txt.ForeColor = Color.FromArgb(25, 90, 105)
            txt.BorderStyle = BorderStyle.FixedSingle
        Next
    End Sub
    'Private Sub VerifyOTP()
    '    Dim otp As String = GetOTPCode()
    '    '----------------------------------------
    '    '6 လုံးပြည့်/မပြည့် စစ်
    '    '----------------------------------------
    '    If otp.Length <> 6 Then
    '        MessageBox.Show("OTP Code 6 လုံး ပြည့်အောင်ထည့်ပါ။", "OTP Verification", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    '        FocusFirstEmptyOTP()
    '        Exit Sub
    '    End If
    '    'OTP API ကို ဒီနေရာမှာ Verify
    '    'Example Only
    '    If otp = "492123" Then
    '        MessageBox.Show("OTP Verification Complete.", "OTP Verification", MessageBoxButtons.OK, MessageBoxIcon.Information)
    '    Else
    'MessageBox.Show(  "OTP Code မှားနေပါသည်။",            "OTP Verification",            MessageBoxButtons.OK,            MessageBoxIcon.Warning        )
    '        ClearOTP()
    '        txtOTP1.Focus()
    '    End If
    'End Sub
    Private Sub IniLoad()
        ButtonCountDown = 40
        AddHandler ButtonTimer.Tick, AddressOf ButtonTimer_Tick
        ButtonTimer.Interval = 1000
        ButtonTimer.Start()
        BkWorkerStd = True
        BackgroundWorker2.RunWorkerAsync()
    End Sub
    Private Sub ButtonTimer_Tick(ByVal obj As Object, ByVal e As EventArgs)
        ButtonCountDown -= 1
        lblreSend.Text = CStr(ButtonCountDown)
        If Not ButtonCountDown = 0 Then Exit Sub
        ButtonTimer.Stop()
        RemoveHandler ButtonTimer.Tick, AddressOf ButtonTimer_Tick
        ButtonTimer.Dispose()
        lblreSend.Text = "reSend OTP"
        BtnIni()
        MsgBox("Time Out! reSend OTP!")
    End Sub
    Private Sub BtnIni()
        VerifyStd = False
        'txtOTP1.Enabled = False
        'lblDisplay.Visible = True
    End Sub
    'Private Sub VerifyOTP()
    '    Try
    '        Dim GetOTPCode As String = ""
    '        Dim mgs_ As String = ""
    '        Dim Sdr_Ph As String = lblRegPhNo.Text
    '        Select Case type_Otp
    '            Case "new"
    '                GetOTPCode = GenerateOTP(6)
    '                mgs_ = " Registration for PRO POS."
    '            Case "login"
    '                GetOTPCode = GenerateOTPLogin(6)
    '                mgs_ = " Login for PRO POS."
    '        End Select
    '        Dim rtn As Integer = ExcuteToServer(GetOTPCode, Sdr_Ph, mgs_, OTP_Mail)
    '        If rtn = 1 Then
    '            txtOTP1.Enabled = True
    '            If OTP_Mail <> "" Then
    '                MsgBox("Send OTP to " & OTP_Mail)
    '            Else
    '                MsgBox("Send OTP to " & lblRegPhNo.Text)
    '            End If
    '            'BkWorkerStd = True
    '            'BackgroundWorker2.ReportProgress(100)
    '        Else
    '            MsgBox("OTP Services error!")
    '            BkWorkerStd = False
    '        End If

    '    Catch ex As Exception
    '        BkWorkerStd = False
    '    End Try
    'End Sub
    Private Sub BackgroundWorker2_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker2.DoWork
        Try
            Dim GetOTPCode As String = ""
            Dim mgs_ As String = ""
            Dim Sdr_Ph As String = lblRegPhNo.Text
            Select Case type_Otp
                Case "new"
                    GetOTPCode = GenerateOTP(6)
                    mgs_ = " Registration for PRO POS."
                Case "login"
                    GetOTPCode = GenerateOTPLogin(6)
                    mgs_ = " Login for PRO POS."
            End Select
            Dim rtn As Integer = ExcuteToServer(GetOTPCode, Sdr_Ph, mgs_, OTP_Mail)
            If rtn = 1 Then
                BkWorkerStd = True
                BackgroundWorker2.ReportProgress(100)
            Else
                MsgBox("OTP Services error!")
                BkWorkerStd = False
            End If
        Catch ex As Exception
            BkWorkerStd = False
        End Try
    End Sub
    Private Sub BackgroundWorker2_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles BackgroundWorker2.RunWorkerCompleted
        ButtonTimer.Stop()
        RemoveHandler ButtonTimer.Tick, AddressOf ButtonTimer_Tick
        ButtonTimer.Dispose()
        lblreSend.Text = "reSend OTP"
        If BkWorkerStd = True Then
            'txtOTP1.Enabled = True
            If OTP_Mail <> "" Then
                MsgBox("Send OTP to " & OTP_Mail)
            Else
                MsgBox("Send OTP to " & lblRegPhNo.Text)
            End If
        Else
            BtnIni()
        End If
    End Sub
    Public Function ExcuteToServer(ByVal otp As String, ByVal regPhNo As String, ByVal t As String, ByVal mal As String) As Integer
        Try
            Dim mail As String = "none"
            If mal <> "" Then mail = mal
            Dim dt As DataTable
            Dim Qry_Login As String = "/api/ControlRpt/RegStdReport_V3/" & otp &
                "/" & regPhNo & "/" & mail & "/" & t
            dt = Api_DtTable_no_Anyc_Control(Qry_Login)
            If dt.Rows().Count > 0 Then
                Dim Amt As Integer = dt.Rows(0).Item("AID")
                Return Amt
            Else
                Return 0
            End If
        Catch ex As Exception
            Return 0
        End Try
    End Function
    'Private Sub txtOTP_TextChanged(sender As Object, e As EventArgs) Handles txtOTP1.TextChanged
    Private Sub VerifyOTP()
        Dim otp As String = GetOTPCode()
        Dim ChCount As Integer = otp.Count ' txtOTP1.Text.Count
        Select Case type_Otp
            Case "new"
                If ChCount = 6 Then
                    ConfirmToServer(otp, lblRegPhNo.Text, OTP_Mail, 0)
                    'VerifyLogin(0)
                End If
            Case "login"
                If ChCount = 6 Then
                    ConfirmToServer(otp, lblRegPhNo.Text, OTP_Mail, 1)
                    'VerifyLogin(1)
                End If
        End Select

    End Sub
    Public Sub ConfirmToServer(ByVal otp As String, ByVal regPNo_ As String, ByVal mal As String, ByVal login_ As Integer)
        Try
            Dim mail As String = "none"
            If mal <> "" Then mail = mal
            Dim dt As DataTable
            Dim Qry_Login As String = "/api/ControlRpt/ConfirmOtpReport_Pro2026/" & otp & "/" & mail & "/" & regPNo_
            dt = Api_DtTable_no_Anyc_Control(Qry_Login)
            If dt.Rows().Count > 0 Then
                Dim Amt As Integer = dt.Rows(0).Item("AID")
                Select Case Amt
                    Case > 0
                        If login_ = 1 Then
                            VerifyStd = True
                            lblDisplay.Visible = False
                            Me.Close()
                            Exit Sub
                        Else
                            Dim db_get As String = UnHideKey(dt.Rows(0).Item("DBName").ToString())
                            Dim ChkMin As String = db_get.Substring(db_get.Length - 4, 4)
                            If ChkMin <> "Pr26" And ChkMin <> "Test" Then
                                MsgBox("PRO Register ဖုန်နံပါတ်မဟုတ်သောကြောင့် PRO POS ကို register လုပ်မရပါ။")
                                End
                            End If
                        End If
                        RegKey = dt.Rows(0).Item("RegKey").ToString()
                        DbName = UnHideKey(dt.Rows(0).Item("DBName").ToString())
                        SrvAddress = UnHideKey(dt.Rows(0).Item("SrvAddress").ToString())
                        RegPhNo2 = dt.Rows(0).Item("RegPhNo2").ToString()
                        RegPhNo = regPNo_
                        If SrvAddress <> "" And DbName <> "" And regPNo_ <> "" Then
                            If SaveReg() = False Then
                                MsgBox("မှတ်ပုံတင်ခြင်း မအောင်မြင်ပါ၊ Installation folder full permission မဖြစ်ပါ။ ပြန်လည်မှတ်ပုံတင်ပါ။")
                                End
                            Else
                                ApiUrl = dt.Rows(0).Item("ApiSrvAddress").ToString() 'SrvAddress.Trim & ":7070"
                                InitApiBaseUrlClient(ApiUrl, "/api/Splesh/TestApi/" & DbName)
                                FrmSplesh.NewUsr()
                                If dt.Rows(0).Item("Registed") = 1 Then
                                    MsgBox("New pc registed!")
                                End If
                                VerifyStd = True
                                MsgBox("Register complete, Software ပြန်ဖွင့်ပါ")
                                End
                            End If
                        Else
                            VerifyStd = False
                            MsgBox("Register fail!")
                            End
                        End If
                    Case 0
                        MsgBox("Ph no မှားနေသည် (သို့မဟုတ်) OTP နံပါတ်မှားနေသည်။")
                    Case -1
                        MsgBox("Update to database server fails!")
                End Select
            Else
                MsgBox("no data return!")
            End If
        Catch ex As Exception
            MsgBox("error. " & ex.Message)
        End Try
    End Sub

    Private Sub lblreSend_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lblreSend.LinkClicked
        If lblreSend.Text = "reSend OTP" Then
            VerifyStd = False
            lblRegPhNo.Text = RegPhNo2
            IniLoad()
        End If
    End Sub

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