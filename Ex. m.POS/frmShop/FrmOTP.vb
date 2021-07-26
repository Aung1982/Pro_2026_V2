Imports System.ComponentModel
Imports System.Data.SqlClient
Public Class FrmOTP
    Public VerifyStd As Boolean
    Private ButtonTimer As New Timer
    Private ButtonCountDown As Integer
    Private BkWorkerStd As Boolean
    Public type_Otp As String
    Private Sub FrmOTP_Load(sender As Object, e As EventArgs) Handles Me.Load
        VerifyStd = False
        IniLoad()
    End Sub
    Private Sub IniLoad()
        ButtonCountDown = 40
        AddHandler ButtonTimer.Tick, AddressOf ButtonTimer_Tick
        ButtonTimer.Interval = 1000  'Every 1 sec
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

        'Enable Button
        lblreSend.Text = "reSend OTP"
        BtnIni()
        MsgBox("Time Out! reSend OTP!")
    End Sub
    Private Sub BtnIni()
        VerifyStd = False
            txtOTP.Enabled = False
        lblDisplay.Visible = True
    End Sub

    Private Sub BackgroundWorker2_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker2.DoWork
        Try
            Dim GetOTPCode As String = GenerateOTPLogin(5)
            Dim RegChk As Integer = 1
            Dim mgs_ As String = "OTP: " & GetOTPCode & " Login for Excellent POS."
            If type_Otp = "new" Then
                GetOTPCode = GenerateOTP(6)
                mgs_ = "OTP: " & GetOTPCode & " Registration for Excellent POS."
                RegChk = 0
            End If

            Dim UpdSql As String = "Update TblRegistration Set OTP = '" & GetOTPCode & "' Where RegPhNo = '" & lblRegPhNo.Text & "';" ' and Registed = '" & RegChk & "';"
            If CreateTBL_LogIn(UpdSql) = True Then
                'Temp_OTP = GetOTPCode
                If SendToOTP(lblRegPhNo.Text, mgs_) = True Then
                    BkWorkerStd = True
                    BackgroundWorker2.ReportProgress(100)
                Else
                    BkWorkerStd = False
                End If
            Else
                BkWorkerStd = False
                MsgBox("Connection Error!")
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
            'txtOTP.Enabled = True
            txtOTP.Enabled = True
            'MsgBox("OTP Code: " & Temp_OTP)
            MsgBox("Send OTP to " & lblRegPhNo.Text)
        Else
            BtnIni()
        End If
    End Sub

    Private Sub txtOTP_TextChanged(sender As Object, e As EventArgs) Handles txtOTP.TextChanged
        Dim ChCount As Integer = txtOTP.Text.Count
        If type_Otp <> "new" Then
            If ChCount = 5 Then
                txtOTP.Enabled = False
                VerifyLogin(1)
            End If
        Else
            If ChCount = 6 Then
                txtOTP.Enabled = False
                VerifyLogin(0)
            End If
        End If
    End Sub
    Private Sub VerifyLogin(ByVal Std As Integer)
        Dim OTP_AID As Integer = GetString_to_ID_Login("Select Top(1) AID From TblRegistration Where RegPhNo = '" & lblRegPhNo.Text & "' and OTP = '" & txtOTP.Text.Trim & "'") 'and Registed = '" & Std & "'
        If OTP_AID = 0 Then
            MsgBox("Wrong OTP Code! Try Again!")
            txtOTP.Enabled = True
            Exit Sub
        End If
        Dim UpdSql As String = "Update TblRegistration Set OTP = '' Where RegPhNo = '" & lblRegPhNo.Text & "';" ' and Registed = '" & Std & "';"
        If CreateTBL_LogIn(UpdSql) = True Then
            'MsgBox("Complete!")
            VerifyStd = True
            lblDisplay.Visible = False
            Me.Close()
        Else
            'MsgBox("မှတ်ပုံတင်ခြင်း မအောင်မြင်ပါ။ ပြန်လည်မှတ်ပုံတင်ပါ။")
            MsgBox("Fill to connect to server!")
            Exit Sub
        End If
    End Sub

    Private Sub lblreSend_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lblreSend.LinkClicked
        If lblreSend.Text = "reSend OTP" Then
            VerifyStd = False
            IniLoad()
            If type_Otp <> "new" Then lblRegPhNo.Text = RegPhNo2
        End If
    End Sub
End Class