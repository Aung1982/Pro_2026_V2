Imports System.ComponentModel
Imports System.Data.SqlClient
Public Class FrmOTP
    Public VerifyStd As Boolean
    Private ButtonTimer As New Timer
    Private ButtonCountDown As Integer
    Private BkWorkerStd As Boolean
    Public type_Otp As String
    Public Dm_Ph As String
    Public Dm_AID As Integer
    Public OTP_Mail As String
    Private Sub FrmOTP_Load(sender As Object, e As EventArgs) Handles Me.Load
        VerifyStd = False
        IniLoad()
    End Sub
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
        txtOTP.Enabled = False
        lblDisplay.Visible = True
    End Sub

    'Private Sub BackgroundWorker2_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker2.DoWork
    '    Try
    '        Dim GetOTPCode As String = ""
    '        Dim RegChk As Integer
    '        Dim mgs_ As String = ""
    '        Dim Sdr_Ph As String = lblRegPhNo.Text
    '        Dim UpdSql As String = ""
    '        Select Case type_Otp
    '            Case "new"
    '                GetOTPCode = GenerateOTP(6)
    '                mgs_ = "OTP: " & GetOTPCode & " Registration for POS Multi Pro."
    '                RegChk = 0
    '                UpdSql = "Update TblRegistration Set OTP = '" & GetOTPCode & "' Where RegPhNo = '" & Sdr_Ph & "';"
    '            Case "login"
    '                GetOTPCode = GenerateOTPLogin(5)
    '                mgs_ = "OTP: " & GetOTPCode & " Login for POS Multi Pro."
    '                RegChk = 1
    '                UpdSql = "Update TblRegistration Set OTP = '" & GetOTPCode & "' Where RegPhNo = '" & Sdr_Ph & "';"
    '            Case "Demo"
    '                GetOTPCode = GenerateOTPLogin(6)
    '                mgs_ = "OTP: " & GetOTPCode & " Demo for POS Multi Pro."
    '                RegChk = 1
    '                UpdSql = "Update TblDemoKey Set OTP = '" & GetOTPCode & "' Where AID = '" & Dm_AID & "';"
    '                Sdr_Ph = Dm_Ph
    '        End Select

    '        If CreateTBL_LogIn(UpdSql) = True Then
    '            If OTP_Mail <> "" Then
    '                '###
    '                If SendOTP_Mail(OTP_Mail, mgs_) = True Then
    '                    BkWorkerStd = True
    '                    BackgroundWorker2.ReportProgress(100)
    '                Else
    '                    MsgBox("OTP mail Services error!")
    '                    BkWorkerStd = False
    '                End If
    '                '###
    '            Else
    '                If SendToOTP(Sdr_Ph, mgs_) = True Then
    '                    BkWorkerStd = True
    '                    BackgroundWorker2.ReportProgress(100)
    '                Else
    '                    MsgBox("OTP Services error!")
    '                    BkWorkerStd = False
    '                End If
    '            End If
    '            'If SendToOTP(Sdr_Ph, mgs_) = True Then
    '            '    BkWorkerStd = True
    '            '    BackgroundWorker2.ReportProgress(100)
    '            'Else
    '            '    MsgBox("OTP Services error!")
    '            '    BkWorkerStd = False
    '            'End If
    '        Else
    '            BkWorkerStd = False
    '            MsgBox("Connection Error!")
    '        End If
    '    Catch ex As Exception
    '        BkWorkerStd = False
    '    End Try
    'End Sub
    'Private Sub BackgroundWorker2_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles BackgroundWorker2.RunWorkerCompleted
    '    ButtonTimer.Stop()
    '    RemoveHandler ButtonTimer.Tick, AddressOf ButtonTimer_Tick
    '    ButtonTimer.Dispose()
    '    lblreSend.Text = "reSend OTP"
    '    If BkWorkerStd = True Then
    '        txtOTP.Enabled = True
    '        MsgBox("Send OTP to " & lblRegPhNo.Text)
    '    Else
    '        BtnIni()
    '    End If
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
                    GetOTPCode = GenerateOTPLogin(5)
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
            txtOTP.Enabled = True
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
            Dim Qry_Login As String = "http://150.95.88.225:8030/api/ControlRpt/RegStdReport_V3/" & otp &
                "/" & regPhNo & "/" & mail & "/" & t
            dt = Api_DtTable(Qry_Login)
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
    Private Sub txtOTP_TextChanged(sender As Object, e As EventArgs) Handles txtOTP.TextChanged
        Dim ChCount As Integer = txtOTP.Text.Count

        Select Case type_Otp
            Case "new"
                If ChCount = 6 Then
                    txtOTP.Enabled = False
                    ConfirmToServer(txtOTP.Text.Trim, lblRegPhNo.Text, OTP_Mail, 0)
                    'VerifyLogin(0)
                End If
            Case "login"
                If ChCount = 5 Then
                    txtOTP.Enabled = False
                    ConfirmToServer(txtOTP.Text.Trim, lblRegPhNo.Text, OTP_Mail, 1)
                    'VerifyLogin(1)
                End If

        End Select
        'Dim ChCount As Integer = txtOTP.Text.Count
        'Select Case type_Otp
        '    Case "new"
        '        If ChCount = 6 Then
        '            txtOTP.Enabled = False
        '            VerifyLogin(0)
        '        End If
        '    Case "login"
        '        If ChCount = 5 Then
        '            txtOTP.Enabled = False
        '            VerifyLogin(1)
        '        End If
        '    Case "Demo"
        '        If ChCount = 6 Then
        '            txtOTP.Enabled = False
        '            VerifyLogin(0)
        '        End If
        'End Select
    End Sub
    Public Sub ConfirmToServer(ByVal otp As String, ByVal regPNo_ As String, ByVal mal As String, ByVal login_ As Integer)
        Try
            Dim mail As String = "none"
            If mal <> "" Then mail = mal
            Dim dt As DataTable
            Dim Qry_Login As String = "http://150.95.88.225:8030/api/ControlRpt/ConfirmOtpReport_V3/" &
                otp & "/" & mail & "/" & regPNo_
            dt = Api_DtTable(Qry_Login)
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
                            If ChkMin <> "Pr26" Then
                                MsgBox("PRO Register ဖုန်နံပါတ်မဟုတ်သောကြောင့် PRO POS ကို register လုပ်မရပါ။")
                                End
                            End If
                        End If

                        RegKey = dt.Rows(0).Item("RegKey").ToString()
                        DbName = UnHideKey(dt.Rows(0).Item("DBName").ToString())
                        SrvAddress = UnHideKey(dt.Rows(0).Item("SrvAddress").ToString())
                        'SrvPassword = UnHideKey(dt.Rows(0).Item("SrvPwd").ToString())
                        'regPhNo = regPhNo
                        RegPhNo2 = dt.Rows(0).Item("RegPhNo2").ToString()

                        wSrvAddress = KeyHide(SrvAddress).Replace("/", "£")
                        'wSrvPassword = KeyHide(SrvPassword).Replace("/", "£")
                        wDbName = KeyHide(DbName).Replace("/", "£")
                        SrvIPAddress = SrvAddress.Replace("-", ".")
                        RegPhNo = regPNo_
                        If SrvIPAddress <> "" And SrvAddress <> "" And DbName <> "" And regPNo_ <> "" Then
                            If SaveReg() = False Then
                                MsgBox("မှတ်ပုံတင်ခြင်း မအောင်မြင်ပါ၊ Installation folder full permission မဖြစ်ပါ။ ပြန်လည်မှတ်ပုံတင်ပါ။")
                                End
                            Else
                                ApiUrl = SrvAddress.Trim & ":7070"
                                'conn.ConnectionString = "DATA SOURCE=" & SrvAddress & ",1433;  Initial Catalog = " & DbName & "; User Id =sa; Password = " & SrvPassword & ";MultipleActiveResultSets=true;"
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

    'Private Sub VerifyLogin(ByVal Std As Integer)
    '    Dim Db_Str As String = GetID_to_String_Login("Select Top(1) DBName From TblRegistration Where RegPhNo = '" & lblRegPhNo.Text & "' and OTP = '" & txtOTP.Text.Trim & "'")
    '    Dim UpdSql As String = "Update TblRegistration Set OTP = '' Where RegPhNo = '" & lblRegPhNo.Text & "';"
    '    'If type_Otp = "Demo" Then
    '    '    OTP_AID = GetString_to_ID_Login("Select Top(1) AID From TblDemoKey Where AID = '" & Dm_AID & "' and OTP = '" & txtOTP.Text.Trim & "'")
    '    '    UpdSql = "Update TblDemoKey Set OTP = '' Where AID = '" & Dm_AID & "';"
    '    'End If
    '    If Db_Str = "" Then
    '        MsgBox("Wrong OTP Code! Try Again!")
    '        txtOTP.Enabled = True
    '        Exit Sub
    '    End If
    '    Dim CkPro As String = Db_Str.Substring(Db_Str.Length - 4, 4)
    '    If CkPro <> "_Pro" Then
    '        MsgBox("Excellent POS Pro version အတွက် Database မကိုက်ညီပါ, ကျေဇူးပြုပြီး Excellent နှင့်ဆက်သွယ်ပါ။")
    '        VerifyStd = False
    '        lblDisplay.Visible = False
    '        Me.Close()
    '    End If
    '    If CreateTBL_LogIn(UpdSql) = True Then
    '        VerifyStd = True
    '        lblDisplay.Visible = False
    '        Me.Close()
    '    Else
    '        MsgBox("Fill to connect to server!")
    '        Exit Sub
    '    End If
    'End Sub
    Private Sub lblreSend_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lblreSend.LinkClicked
        If lblreSend.Text = "reSend OTP" Then
            VerifyStd = False
            lblRegPhNo.Text = RegPhNo2
            IniLoad()
        End If
    End Sub
End Class