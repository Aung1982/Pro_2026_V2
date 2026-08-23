
Imports System.Data.SQLite
Imports System.Drawing.Drawing2D
Imports Newtonsoft.Json.Linq
Imports Seagull.BarTender.Print.LabelFormat
Public Class FrmLogin
    Private myProcess As Process

    Private Sub KillPrvExe()
        Try
            Dim listProc() As System.Diagnostics.Process
            listProc = System.Diagnostics.Process.GetProcessesByName("Cloud_Sqlite_DefineStore")
            If listProc.Length > 0 Then
                myProcess.WaitForExit(10000)
                If Not myProcess.HasExited Then
                    myProcess.Kill()
                End If
                Threading.Thread.Sleep(1)
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub txtUName_TextChanged(sender As Object, e As EventArgs) Handles txtUName.TextChanged
        If (txtUName.Text = "User name") Then
            'txtUName.Text = "Enter Username . . ."
            txtUName.ForeColor = Color.Silver
            txtUName.Font = Ft11
        Else
            txtUName.ForeColor = Color.Black
            txtUName.Font = Ft11b
        End If
    End Sub

    Private Sub txtUName_MouseDown(sender As Object, e As MouseEventArgs) Handles txtUName.MouseDown
        If txtUName.Text = "User name" Then
            txtUName.Text = ""
        End If
    End Sub
    'Private Sub txtPwd_TextChanged(sender As Object, e As EventArgs) Handles txtPwd.TextChanged
    '    If (txtPwd.Text = "Password") Then
    '        txtPwd.ForeColor = Color.Silver
    '        txtPwd.Font = Ft11
    '    Else
    '        txtPwd.ForeColor = Color.Black
    '        txtPwd.Font = Ft11b
    '    End If
    'End Sub

    Private Sub txtPwd_MouseDown(sender As Object, e As MouseEventArgs) Handles txtPwd.MouseDown
        If txtPwd.Text = "Password" Then
            txtPwd.Text = ""
        End If
    End Sub
    Private Sub offLogIn()
        'TblAccount (AID INTEGER ,UserName TEXT,Pwd TEXT,RegPhNo1 TEXT,RegPhNo2 TEXT,LoginType
        Dim ESql As String = "Select  AID,UserName,Pwd,RegPhNo1,RegPhNo2,LoginType,s_EdPrice From TblAccount Where UserName = '" & txtUName.Text & "' and Pwd = '" & txtPwd.Text & "'"
        Dim ds As New DataSet
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter(ESql, con_off)
        da.Fill(ds, "E")
        If ds.Tables("E").Rows.Count > 0 Then
            RegAcNo = txtUName.Text
            RegPhNo = ds.Tables("E").Rows(0).Item("RegPhNo1").ToString
            RegPhNo2 = ds.Tables("E").Rows(0).Item("RegPhNo2").ToString
            P_s_EdPrice = ChangeNumber(ds.Tables("E").Rows(0).Item("s_EdPrice").ToString)
            SaveUserNameAndpwd()
            txtPwd.Text = ""
            FrmDeshboard.Show()
            Me.Hide()
        Else
            MsgBox("Wrong User Name or Password!")
        End If
    End Sub
    Private Function ChkLoginAdmin(ByVal std As String) As Boolean
        Try
            If CInt(std) = 0 Then
                Return True
            Else
                Return True
            End If
        Catch ex As Exception
            Return False
        End Try

    End Function

    Private Async Sub LoginDo()
        'Me.Cursor = Cursors.WaitCursor
        lblFocus.Focus()
        If txtUName.Text = "" Or txtUName.Text = "User name" Then
            MsgBox("Fill User Name!")
            Exit Sub
        End If
        If txtPwd.Text = "" Or txtPwd.Text = "Password" Then
            MsgBox("Fill User Password!")
            Exit Sub
        End If
        LoginStore = ""
        LoginCashAccount = ""
        LoginCashAccountId = 0
        If Intr_Condi = False Then
            offLogIn()
            Exit Sub
        Else
            Dim GuidString As String = GetLocalMachineId()
            Dim uname As String = txtUName.Text
            Dim pwd As String = txtPwd.Text
            If pwd = "" Then
                MsgBox("Invalid pwd!")
                txtPwd.Focus()
                Exit Sub
            End If

            Try
                Dim jsonObject As New JObject()
                jsonObject("rkey") = RegKey
                jsonObject("uname") = uname
                jsonObject("pwd") = pwd
                jsonObject("IsDeliRmk") = x_VrIn3inRemark
                Dim jsonToSend As String = jsonObject.ToString()
                Dim dt As DataTable
                'Dim api As ApiResult = PostJsonToApi_DT("Splesh/getLogin_79_22", jsonToSend)
                Me.Cursor = Cursors.WaitCursor
                Dim api As ApiResult = Await PostJsonToApi_DT("Splesh/getLogin_79_6", jsonToSend)
                If api.Success Then
                    dt = api.Table
                Else
                    MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                    Exit Sub
                End If
                If dt.Rows.Count > 0 Then
                    Dim LoginAA As String = txtUName.Text.Substring(0, 2)
                    Store_AccLogin = dt.Rows(0).Item("PrttStore").ToString
                    CAccount_AccLogin = dt.Rows(0).Item("PrttCashAcc").ToString
                    If dt.Rows(0).Item("LogInStd_79") = 1 Then
                        If GuidString <> dt.Rows(0).Item("Mac").ToString Then
                            Dim d2 As Integer = MessageBox.Show(txtUName.Text & " သည် အခြား computer တွင်အသုံးပြုနေသည်၊ လက်ရှိ Computer တွင်သုံးမည် Press(Yes)!", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                            If d2 = 6 Then
                                With FrmOTP
                                    .OTP_Mail = ""
                                    If RegMail <> "" Then
                                        Dim d As Integer = MessageBox.Show("Ph. No. (" & RegPhNo & ") သို့ OTP Code ပို့ရန်အတွက် (Yes) ကိုနိပ်ပါ, eMail (" & RegMail & ") ပို့ရန်အတွက် (No) ကိုနိပ်ပါ!", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                                        If d <> 6 Then
                                            .OTP_Mail = RegMail
                                        End If
                                    End If
                                    .type_Otp = "login"
                                    .lblRegPhNo.Text = RegPhNo
                                    .ShowDialog()
                                    If .VerifyStd = False Then
                                        Exit Sub
                                    End If
                                End With
                            Else
                                Exit Sub
                            End If
                        End If
                    End If
                    Dim Blc_Amt As Double = dt.Rows(0).Item("Blc")
                    'Rate_perday = 0
                    LoginBalance = Blc_Amt
                    If Blc_Amt < 0 Then
                        MsgBox("ငွေလက်ကျန် မလုံလောက်ပါ, ငွေဖြည့်ပါ")
                        End
                    End If
                    Dim UpdMac As String = ",Mac = '" & GuidString & "'"
                    Dim LogAID As Integer = dt.Rows(0).Item("AID").ToString()
                    Dim jsonObjectnew As New JObject()
                    jsonObjectnew("RegKey") = RegKey
                    jsonObjectnew("UpdMac") = UpdMac
                    jsonObjectnew("RegPhNo") = RegPhNo
                    jsonObjectnew("RegPhNo2") = RegPhNo2
                    jsonObjectnew("AID") = dt.Rows(0).Item("AID").ToString()
                    jsonObjectnew("txtUName") = txtUName.Text
                    jsonObjectnew("RegAcNo") = RegAcNo
                    Dim jsonToSendnew As String = jsonObjectnew.ToString()
                    Dim responseDictnew As Dictionary(Of String, Object) = Await PostJsonToApi_Async("Splesh/getAccount", jsonToSendnew)
                    Me.Cursor = Cursors.Arrow
                    If responseDictnew.ContainsKey("std") Then
                        If responseDictnew("std") = 0 Then
                            loadPermission_Account(dt, txtUName.Text)
                            If Intr_Condi = True Then KillPrvExe()
                            SaveUserNameAndpwd()
                            RegAcNo = txtUName.Text
                            txtPwd.Text = ""
                            FrmDeshboard.Show()
                            Me.Hide()
                        End If
                    Else
                        MsgBox("Wrong User Name or Password!")
                    End If
                Else
                    MsgBox("Wrong User Name or Password!")
                End If

            Catch ex As Exception
                MsgBox("Wrong User Name or Password (or) Wrong Register No, Now is: " & uname)
            End Try
        End If
        Me.Cursor = Cursors.Arrow
    End Sub
    Public Function loadPermission_Account(ByVal dt As DataTable, ByVal ac_ As String) As Integer
        Try
            'Dim dt As DataTable

            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                If isOwnerAccount(ac_) Then
                    P_s_SaleCancel = 1
                    P_s_PlaneVou = 1

                    P_s_Sale = 1
                    P_s_EdPrice = 1
                    P_s_Tran = 1
                    P_s_Used = 1
                    P_s_Dmg = 1
                    P_s_RePrint = 1
                    P_s_Refund = 1
                    P_s_EdCB = 1
                    P_s_EdStaff = 1
                    P_s_pikDeli = 1
                    P_s_RemDeli = 1
                    P_s_pPrice = 1
                    'Public P_p_Purchase, P_p_Return, P_p_EdCB, P_p_EdStaff As Integer
                    P_p_Purchase = 1
                    P_p_Return = 1
                    P_p_EdCB = 1
                    P_p_EdStaff = 1

                    'Public P_stk_Stock, P_stk_Price, P_stk_Lgr, P_stk_History As Integer
                    P_stk_Stock = 1
                    P_stk_Price = 1
                    P_stk_Lgr = 1
                    P_stk_History = 1

                    'Public P_Acc_CB, P_Acc_Lgr, P_Acc_Credit, P_Acc_CA As Integer
                    P_Acc_CB = 1
                    P_Acc_Lgr = 1
                    P_Acc_Credit = 1
                    P_Acc_CA = 1
                    P_Acc_CB_BankIn = 1
                    P_Acc_CB_BankOut = 1

                    'Public P_Sett_Info, P_Sett_Permit, P_Sett_Log, P_Sett_Ptr As Integer
                    P_Sett_Info = 1
                    P_Sett_Permit = 1
                    P_Sett_Log = 1
                    P_Sett_Ptr = 1

                    'Public P_Rpt_Tri, P_Rpt_PL, P_Rpt_Balance, P_Rpt_CF,
                    P_Rpt_Tri = 1
                    P_Rpt_PL = 1
                    P_Rpt_Balance = 1
                    P_Rpt_CF = 1

                    'P_Rpt_Sale, P_Rpt_Purchase, P_Rpt_Remain, P_Rpt_Refund, P_Rpt_Return,
                    P_Rpt_Sale = 1
                    P_Rpt_Purchase = 1
                    P_Rpt_Remain = 1
                    P_Rpt_Refund = 1
                    P_Rpt_Return = 1

                    'P_Rpt_Tran, P_Rpt_Used, P_Rpt_Dmg, P_Rpt_ExpStk, P_Rpt_Deli As Integer
                    P_Rpt_Tran = 1
                    P_Rpt_Used = 1
                    P_Rpt_Dmg = 1
                    P_Rpt_ExpStk = 1
                    P_Rpt_Deli = 1
                Else
                    'Public P_s_Sale, P_s_EdPrice, P_s_Tran, P_s_Used, P_s_Dmg, P_s_RePrint, P_s_Refund, P_s_EdCB, P_s_EdStaff, P_s_pikDeli, P_s_RemDeli As Integer
                    P_s_Sale = dt.Rows(0).Item("s_Sale")
                    P_s_EdPrice = dt.Rows(0).Item("s_EdPrice")
                    P_s_Tran = dt.Rows(0).Item("s_Tran")
                    P_s_Used = dt.Rows(0).Item("s_Used")
                    P_s_Dmg = dt.Rows(0).Item("s_Dmg")
                    P_s_RePrint = dt.Rows(0).Item("s_RePrint")
                    P_s_Refund = dt.Rows(0).Item("s_Refund")
                    P_s_EdCB = dt.Rows(0).Item("s_EdCB")
                    P_s_EdStaff = dt.Rows(0).Item("s_EdStaff")
                    P_s_pikDeli = dt.Rows(0).Item("s_pikDeli")
                    P_s_RemDeli = dt.Rows(0).Item("s_RemDeli")
                    P_s_pPrice = dt.Rows(0).Item("s_pPrice")
                    'Public P_p_Purchase, P_p_Return, P_p_EdCB, P_p_EdStaff As Integer
                    P_p_Purchase = dt.Rows(0).Item("p_Purchase")
                    P_p_Return = dt.Rows(0).Item("p_Return")
                    P_p_EdCB = dt.Rows(0).Item("p_EdCB")
                    P_p_EdStaff = dt.Rows(0).Item("p_EdStaff")

                    P_s_SaleCancel = dt.Rows(0).Item("s_SaleCancel")
                    P_s_PlaneVou = dt.Rows(0).Item("s_PlaneVouPrint")

                    'Public P_stk_Stock, P_stk_Price, P_stk_Lgr, P_stk_History As Integer
                    P_stk_Stock = dt.Rows(0).Item("stk_Stock")
                    P_stk_Price = dt.Rows(0).Item("stk_Price")
                    P_stk_Lgr = dt.Rows(0).Item("stk_Lgr")
                    P_stk_History = dt.Rows(0).Item("stk_History")

                    'Public P_Acc_CB, P_Acc_Lgr, P_Acc_Credit, P_Acc_CA As Integer
                    P_Acc_CB = dt.Rows(0).Item("Acc_CB")
                    P_Acc_Lgr = dt.Rows(0).Item("Acc_Lgr")
                    P_Acc_Credit = dt.Rows(0).Item("Acc_Credit")
                    P_Acc_CA = dt.Rows(0).Item("Acc_CA")
                    P_Acc_CB_BankIn = dt.Rows(0).Item("Acc_CB_BankIn")
                    P_Acc_CB_BankOut = dt.Rows(0).Item("Acc_CB_BankOut")

                    'Public P_Sett_Info, P_Sett_Permit, P_Sett_Log, P_Sett_Ptr As Integer
                    P_Sett_Info = dt.Rows(0).Item("Sett_Info")
                    P_Sett_Permit = dt.Rows(0).Item("Sett_Permit")
                    P_Sett_Log = dt.Rows(0).Item("Sett_Log")
                    P_Sett_Ptr = dt.Rows(0).Item("Sett_Ptr")

                    'Public P_Rpt_Tri, P_Rpt_PL, P_Rpt_Balance, P_Rpt_CF,
                    P_Rpt_Tri = dt.Rows(0).Item("Rpt_Tri")
                    P_Rpt_PL = dt.Rows(0).Item("Rpt_PL")
                    P_Rpt_Balance = dt.Rows(0).Item("Rpt_Balance")
                    P_Rpt_CF = dt.Rows(0).Item("Rpt_CF")

                    'P_Rpt_Sale, P_Rpt_Purchase, P_Rpt_Remain, P_Rpt_Refund, P_Rpt_Return,
                    P_Rpt_Sale = dt.Rows(0).Item("Rpt_Sale")
                    P_Rpt_Purchase = dt.Rows(0).Item("Rpt_Purchase")
                    P_Rpt_Remain = dt.Rows(0).Item("Rpt_Remain")
                    P_Rpt_Refund = dt.Rows(0).Item("Rpt_Refund")
                    P_Rpt_Return = dt.Rows(0).Item("Rpt_Return")

                    'P_Rpt_Tran, P_Rpt_Used, P_Rpt_Dmg, P_Rpt_ExpStk, P_Rpt_Deli As Integer
                    P_Rpt_Tran = dt.Rows(0).Item("Rpt_Tran")
                    P_Rpt_Used = dt.Rows(0).Item("Rpt_Used")
                    P_Rpt_Dmg = dt.Rows(0).Item("Rpt_Dmg")
                    P_Rpt_ExpStk = dt.Rows(0).Item("Rpt_ExpStk")
                    P_Rpt_Deli = dt.Rows(0).Item("Rpt_Deli")
                    'p_SC_IO = dt.Rows(0).Item("p_SC_IO")
                    'pb_SP_S_Prt = dt.Rows(0).Item("pb_SP_S_Prt")
                End If

                'End If
                Return dt.Rows(0).Item("AID")
            Else
                Return 0
            End If
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Return 0
        End Try
    End Function
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnDoLogin.Click
        LoginDo()
    End Sub
    Private Sub FrmLogin_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        End
    End Sub

    Private Sub txtPwd_GotFocus(sender As Object, e As EventArgs) Handles txtPwd.GotFocus
        txtPwd.Text = ""
        txtPwd.PasswordChar = "*"
    End Sub

    Private Sub txtPwd_KeyDown(sender As Object, e As KeyEventArgs) Handles txtPwd.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                LoginDo()
        End Select
    End Sub
    Private Sub FrmLogin_Load(sender As Object, e As EventArgs) Handles Me.Load
        MeLoad()
        LoadUserNameAndpwd()
        '       lblRegPhNo.Text = "Please call to register your shop
        '" & Ln_PhNo

        If (txtPwd.Text = "Password") Then
            txtPwd.PasswordChar = ""
        Else
            txtPwd.PasswordChar = "*"
        End If
        'txtUName.Focus()
        'txtUName.SelectionStart = txtUName.TextLength
        'txtUName.SelectionLength = 0
        txtUName.Focus()
        txtUName.Select(txtUName.TextLength, 0)
    End Sub

    Private Sub SaveUserNameAndpwd()
        Dim sv As Integer = 0
        If chkPwdSav.Checked = True Then sv = 1
        Dim q_ As String = "Update TblConfig Set Valx = '" & sv & "' Where Title = 'SaveUPwd';" &
         "Update TblConfig Set Valx = '" & txtUName.Text & "' Where Title = 'UserName';" &
           "Update TblConfig Set Valx = '" & txtPwd.Text & "' Where Title = 'Password';"
        CreateTBL_Off(q_)
    End Sub
    Private Sub LoadUserNameAndpwd()
        Dim svPwd As Integer = GetString_to_ID_off("Select Valx From TblConfig Where Title = 'SaveUPwd' LIMIT 1")
        Dim uName As String = GetID_to_String_off("Select Valx From TblConfig Where Title = 'UserName' LIMIT 1")
        Dim Pwd As String = GetID_to_String_off("Select Valx From TblConfig Where Title = 'Password' LIMIT 1")

        If svPwd = 1 Then
            chkPwdSav.Checked = True
        Else
            chkPwdSav.Checked = False
        End If
        If uName <> "" Then txtUName.Text = uName
        If Pwd <> "" Then txtPwd.Text = Pwd

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If TermCondiLink <> "" Then NavigateWebURL(TermCondiLink, l_Browser)
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click
        If Intr_Condi = False Then
            MsgBox("no internet connection!")
            Exit Sub
        End If
        FrmChangeAccPwd.ShowDialog()
    End Sub

    Private Sub PictureBox6_Click(sender As Object, e As EventArgs) Handles PictureBox6.Click
        Me.Close()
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

    Private Sub btnHide_Click(sender As Object, e As EventArgs) Handles lblClickHide.Click
        If txtPwd.Text <> "Password" Then
            If txtPwd.PasswordChar = "*" Then
                txtPwd.PasswordChar = ""
            Else
                txtPwd.PasswordChar = "*"
            End If
        End If
    End Sub

    Private Sub txtPwd_TextChanged(sender As Object, e As EventArgs) Handles txtPwd.TextChanged
        If (txtPwd.Text = "Password") Then
            txtPwd.PasswordChar = ""
            txtPwd.ForeColor = Color.Silver
            txtPwd.Font = Ft11
        Else
            txtPwd.PasswordChar = "*"
            txtPwd.ForeColor = Color.Black
            txtPwd.Font = Ft11b
        End If
    End Sub
End Class
'Imports System.Data.SQLite
'Imports System.Drawing.Drawing2D
'Imports Newtonsoft.Json.Linq
'Imports Seagull.BarTender.Print.LabelFormat
'Public Class FrmLogin
'    Private myProcess As Process

'    Private Sub KillPrvExe()
'        Try
'            Dim listProc() As System.Diagnostics.Process
'            listProc = System.Diagnostics.Process.GetProcessesByName("Cloud_Sqlite_DefineStore")
'            If listProc.Length > 0 Then
'                myProcess.WaitForExit(10000)
'                If Not myProcess.HasExited Then
'                    myProcess.Kill()
'                End If
'                Threading.Thread.Sleep(1)
'            End If
'        Catch ex As Exception

'        End Try
'    End Sub
'    Private Sub txtUName_TextChanged(sender As Object, e As EventArgs) Handles txtUName.TextChanged
'        If (txtUName.Text = "User name") Then
'            'txtUName.Text = "Enter Username . . ."
'            txtUName.ForeColor = Color.Silver
'            txtUName.Font = Ft11
'        Else
'            txtUName.ForeColor = Color.Black
'            txtUName.Font = Ft11b
'        End If
'    End Sub

'    Private Sub txtUName_MouseDown(sender As Object, e As MouseEventArgs) Handles txtUName.MouseDown
'        If txtUName.Text = "User name" Then
'            txtUName.Text = ""
'        End If
'    End Sub
'    'Private Sub txtPwd_TextChanged(sender As Object, e As EventArgs) Handles txtPwd.TextChanged
'    '    If (txtPwd.Text = "Password") Then
'    '        txtPwd.ForeColor = Color.Silver
'    '        txtPwd.Font = Ft11
'    '    Else
'    '        txtPwd.ForeColor = Color.Black
'    '        txtPwd.Font = Ft11b
'    '    End If
'    'End Sub

'    Private Sub txtPwd_MouseDown(sender As Object, e As MouseEventArgs) Handles txtPwd.MouseDown
'        If txtPwd.Text = "Password" Then
'            txtPwd.Text = ""
'        End If
'    End Sub
'    Private Sub offLogIn()
'        'TblAccount (AID INTEGER ,UserName TEXT,Pwd TEXT,RegPhNo1 TEXT,RegPhNo2 TEXT,LoginType
'        Dim ESql As String = "Select  AID,UserName,Pwd,RegPhNo1,RegPhNo2,LoginType,s_EdPrice From TblAccount Where UserName = '" & txtUName.Text & "' and Pwd = '" & txtPwd.Text & "'"
'        Dim ds As New DataSet
'        Dim da As SQLiteDataAdapter
'        da = New SQLiteDataAdapter(ESql, con_off)
'        da.Fill(ds, "E")
'        If ds.Tables("E").Rows.Count > 0 Then
'            RegAcNo = txtUName.Text
'            RegPhNo = ds.Tables("E").Rows(0).Item("RegPhNo1").ToString
'            RegPhNo2 = ds.Tables("E").Rows(0).Item("RegPhNo2").ToString
'            P_s_EdPrice = ChangeNumber(ds.Tables("E").Rows(0).Item("s_EdPrice").ToString)
'            SaveUserNameAndpwd()
'            txtPwd.Text = ""
'            FrmDeshboard.Show()
'            Me.Hide()
'        Else
'            MsgBox("Wrong User Name or Password!")
'        End If
'    End Sub
'    Private Function ChkLoginAdmin(ByVal std As String) As Boolean
'        Try
'            If CInt(std) = 0 Then
'                Return True
'            Else
'                Return True
'            End If
'        Catch ex As Exception
'            Return False
'        End Try

'    End Function

'    Private Async Sub LoginDo()
'        'Me.Cursor = Cursors.WaitCursor
'        lblFocus.Focus()
'        If txtUName.Text = "" Or txtUName.Text = "User name" Then
'            MsgBox("Fill User Name!")
'            Exit Sub
'        End If
'        If txtPwd.Text = "" Or txtPwd.Text = "Password" Then
'            MsgBox("Fill User Password!")
'            Exit Sub
'        End If
'        LoginStore = ""
'        LoginCashAccount = ""
'        If Intr_Condi = False Then
'            offLogIn()
'            Exit Sub
'        Else
'            Dim GuidString As String = GetLocalMachineId()
'            Dim uname As String = txtUName.Text
'            Dim pwd As String = txtPwd.Text
'            If pwd = "" Then
'                MsgBox("Invalid pwd!")
'                txtPwd.Focus()
'                Exit Sub
'            End If

'            Try
'                Dim jsonObject As New JObject()
'                jsonObject("rkey") = RegKey
'                jsonObject("uname") = uname
'                jsonObject("pwd") = pwd
'                jsonObject("IsDeliRmk") = x_VrIn3inRemark
'                Dim jsonToSend As String = jsonObject.ToString()
'                Dim dt As DataTable
'                'Dim api As ApiResult = PostJsonToApi_DT("Splesh/getLogin_79_22", jsonToSend)
'                Me.Cursor = Cursors.WaitCursor
'                Dim api As ApiResult = Await PostJsonToApi_DT("Splesh/getLogin_79_6", jsonToSend)

'                If api.Success Then
'                    dt = api.Table
'                Else
'                    MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
'                    Exit Sub
'                End If
'                If dt.Rows.Count > 0 Then
'                    Dim LoginAA As String = txtUName.Text.Substring(0, 2)
'                    Store_AccLogin = dt.Rows(0).Item("PrttStore").ToString
'                    CAccount_AccLogin = dt.Rows(0).Item("PrttCashAcc").ToString
'                    If dt.Rows(0).Item("LogInStd_79") = 1 Then
'                        If GuidString <> dt.Rows(0).Item("Mac").ToString Then
'                            Dim d2 As Integer = MessageBox.Show(txtUName.Text & " သည် အခြား computer တွင်အသုံးပြုနေသည်၊ လက်ရှိ Computer တွင်သုံးမည် Press(Yes)!", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
'                            If d2 = 6 Then
'                                With FrmOTP
'                                    .OTP_Mail = ""
'                                    If RegMail <> "" Then
'                                        Dim d As Integer = MessageBox.Show("Ph. No. (" & RegPhNo & ") သို့ OTP Code ပို့ရန်အတွက် (Yes) ကိုနိပ်ပါ, eMail (" & RegMail & ") ပို့ရန်အတွက် (No) ကိုနိပ်ပါ!", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
'                                        If d <> 6 Then
'                                            .OTP_Mail = RegMail
'                                        End If
'                                    End If
'                                    .type_Otp = "login"
'                                    .lblRegPhNo.Text = RegPhNo
'                                    .ShowDialog()
'                                    If .VerifyStd = False Then
'                                        Exit Sub
'                                    End If
'                                End With
'                            Else
'                                Exit Sub
'                            End If
'                        End If
'                    End If
'                    Dim Blc_Amt As Double = dt.Rows(0).Item("Blc")
'                    'Rate_perday = 0
'                    LoginBalance = Blc_Amt
'                    If Blc_Amt < 0 Then
'                        MsgBox("ငွေလက်ကျန် မလုံလောက်ပါ, ငွေဖြည့်ပါ")
'                        End
'                    End If
'                    Dim UpdMac As String = ",Mac = '" & GuidString & "'"
'                    Dim LogAID As Integer = dt.Rows(0).Item("AID").ToString()
'                    Dim jsonObjectnew As New JObject()
'                    jsonObjectnew("RegKey") = RegKey
'                    jsonObjectnew("UpdMac") = UpdMac
'                    jsonObjectnew("RegPhNo") = RegPhNo
'                    jsonObjectnew("RegPhNo2") = RegPhNo2
'                    jsonObjectnew("AID") = dt.Rows(0).Item("AID").ToString()
'                    jsonObjectnew("txtUName") = txtUName.Text
'                    jsonObjectnew("RegAcNo") = RegAcNo
'                    Dim jsonToSendnew As String = jsonObjectnew.ToString()
'                    Dim responseDictnew As Dictionary(Of String, Object) = Await PostJsonToApi_Async("Splesh/getAccount", jsonToSendnew)
'                    Me.Cursor = Cursors.Arrow
'                    If responseDictnew.ContainsKey("std") Then
'                        If responseDictnew("std") = 0 Then
'                            loadPermission_Account(dt, txtUName.Text)
'                            If Intr_Condi = True Then KillPrvExe()
'                            SaveUserNameAndpwd()
'                            RegAcNo = txtUName.Text
'                            txtPwd.Text = ""
'                            FrmDeshboard.Show()
'                            Me.Hide()
'                        End If
'                    Else
'                        MsgBox("Wrong User Name or Password!")
'                    End If
'                Else
'                    MsgBox("Wrong User Name or Password!")
'                End If

'            Catch ex As Exception
'                MsgBox("Wrong User Name or Password (or) Wrong Register No, Now is: " & uname)
'            End Try
'        End If
'        Me.Cursor = Cursors.Arrow
'    End Sub
'    Public Function loadPermission_Account(ByVal dt As DataTable, ByVal ac_ As String) As Integer
'        Try
'            'Dim dt As DataTable

'            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
'                If isOwnerAccount(ac_) Then
'                    P_s_SaleCancel = 1
'                    P_s_PlaneVou = 1

'                    P_s_Sale = 1
'                    P_s_EdPrice = 1
'                    P_s_Tran = 1
'                    P_s_Used = 1
'                    P_s_Dmg = 1
'                    P_s_RePrint = 1
'                    P_s_Refund = 1
'                    P_s_EdCB = 1
'                    P_s_EdStaff = 1
'                    P_s_pikDeli = 1
'                    P_s_RemDeli = 1
'                    P_s_pPrice = 1
'                    'Public P_p_Purchase, P_p_Return, P_p_EdCB, P_p_EdStaff As Integer
'                    P_p_Purchase = 1
'                    P_p_Return = 1
'                    P_p_EdCB = 1
'                    P_p_EdStaff = 1

'                    'Public P_stk_Stock, P_stk_Price, P_stk_Lgr, P_stk_History As Integer
'                    P_stk_Stock = 1
'                    P_stk_Price = 1
'                    P_stk_Lgr = 1
'                    P_stk_History = 1

'                    'Public P_Acc_CB, P_Acc_Lgr, P_Acc_Credit, P_Acc_CA As Integer
'                    P_Acc_CB = 1
'                    P_Acc_Lgr = 1
'                    P_Acc_Credit = 1
'                    P_Acc_CA = 1
'                    P_Acc_CB_BankIn = 1
'                    P_Acc_CB_BankOut = 1

'                    'Public P_Sett_Info, P_Sett_Permit, P_Sett_Log, P_Sett_Ptr As Integer
'                    P_Sett_Info = 1
'                    P_Sett_Permit = 1
'                    P_Sett_Log = 1
'                    P_Sett_Ptr = 1

'                    'Public P_Rpt_Tri, P_Rpt_PL, P_Rpt_Balance, P_Rpt_CF,
'                    P_Rpt_Tri = 1
'                    P_Rpt_PL = 1
'                    P_Rpt_Balance = 1
'                    P_Rpt_CF = 1

'                    'P_Rpt_Sale, P_Rpt_Purchase, P_Rpt_Remain, P_Rpt_Refund, P_Rpt_Return,
'                    P_Rpt_Sale = 1
'                    P_Rpt_Purchase = 1
'                    P_Rpt_Remain = 1
'                    P_Rpt_Refund = 1
'                    P_Rpt_Return = 1

'                    'P_Rpt_Tran, P_Rpt_Used, P_Rpt_Dmg, P_Rpt_ExpStk, P_Rpt_Deli As Integer
'                    P_Rpt_Tran = 1
'                    P_Rpt_Used = 1
'                    P_Rpt_Dmg = 1
'                    P_Rpt_ExpStk = 1
'                    P_Rpt_Deli = 1
'                Else
'                    'Public P_s_Sale, P_s_EdPrice, P_s_Tran, P_s_Used, P_s_Dmg, P_s_RePrint, P_s_Refund, P_s_EdCB, P_s_EdStaff, P_s_pikDeli, P_s_RemDeli As Integer
'                    P_s_Sale = dt.Rows(0).Item("s_Sale")
'                    P_s_EdPrice = dt.Rows(0).Item("s_EdPrice")
'                    P_s_Tran = dt.Rows(0).Item("s_Tran")
'                    P_s_Used = dt.Rows(0).Item("s_Used")
'                    P_s_Dmg = dt.Rows(0).Item("s_Dmg")
'                    P_s_RePrint = dt.Rows(0).Item("s_RePrint")
'                    P_s_Refund = dt.Rows(0).Item("s_Refund")
'                    P_s_EdCB = dt.Rows(0).Item("s_EdCB")
'                    P_s_EdStaff = dt.Rows(0).Item("s_EdStaff")
'                    P_s_pikDeli = dt.Rows(0).Item("s_pikDeli")
'                    P_s_RemDeli = dt.Rows(0).Item("s_RemDeli")
'                    P_s_pPrice = dt.Rows(0).Item("s_pPrice")
'                    'Public P_p_Purchase, P_p_Return, P_p_EdCB, P_p_EdStaff As Integer
'                    P_p_Purchase = dt.Rows(0).Item("p_Purchase")
'                    P_p_Return = dt.Rows(0).Item("p_Return")
'                    P_p_EdCB = dt.Rows(0).Item("p_EdCB")
'                    P_p_EdStaff = dt.Rows(0).Item("p_EdStaff")

'                    P_s_SaleCancel = dt.Rows(0).Item("s_SaleCancel")
'                    P_s_PlaneVou = dt.Rows(0).Item("s_PlaneVouPrint")

'                    'Public P_stk_Stock, P_stk_Price, P_stk_Lgr, P_stk_History As Integer
'                    P_stk_Stock = dt.Rows(0).Item("stk_Stock")
'                    P_stk_Price = dt.Rows(0).Item("stk_Price")
'                    P_stk_Lgr = dt.Rows(0).Item("stk_Lgr")
'                    P_stk_History = dt.Rows(0).Item("stk_History")

'                    'Public P_Acc_CB, P_Acc_Lgr, P_Acc_Credit, P_Acc_CA As Integer
'                    P_Acc_CB = dt.Rows(0).Item("Acc_CB")
'                    P_Acc_Lgr = dt.Rows(0).Item("Acc_Lgr")
'                    P_Acc_Credit = dt.Rows(0).Item("Acc_Credit")
'                    P_Acc_CA = dt.Rows(0).Item("Acc_CA")
'                    P_Acc_CB_BankIn = dt.Rows(0).Item("Acc_CB_BankIn")
'                    P_Acc_CB_BankOut = dt.Rows(0).Item("Acc_CB_BankOut")

'                    'Public P_Sett_Info, P_Sett_Permit, P_Sett_Log, P_Sett_Ptr As Integer
'                    P_Sett_Info = dt.Rows(0).Item("Sett_Info")
'                    P_Sett_Permit = dt.Rows(0).Item("Sett_Permit")
'                    P_Sett_Log = dt.Rows(0).Item("Sett_Log")
'                    P_Sett_Ptr = dt.Rows(0).Item("Sett_Ptr")

'                    'Public P_Rpt_Tri, P_Rpt_PL, P_Rpt_Balance, P_Rpt_CF,
'                    P_Rpt_Tri = dt.Rows(0).Item("Rpt_Tri")
'                    P_Rpt_PL = dt.Rows(0).Item("Rpt_PL")
'                    P_Rpt_Balance = dt.Rows(0).Item("Rpt_Balance")
'                    P_Rpt_CF = dt.Rows(0).Item("Rpt_CF")

'                    'P_Rpt_Sale, P_Rpt_Purchase, P_Rpt_Remain, P_Rpt_Refund, P_Rpt_Return,
'                    P_Rpt_Sale = dt.Rows(0).Item("Rpt_Sale")
'                    P_Rpt_Purchase = dt.Rows(0).Item("Rpt_Purchase")
'                    P_Rpt_Remain = dt.Rows(0).Item("Rpt_Remain")
'                    P_Rpt_Refund = dt.Rows(0).Item("Rpt_Refund")
'                    P_Rpt_Return = dt.Rows(0).Item("Rpt_Return")

'                    'P_Rpt_Tran, P_Rpt_Used, P_Rpt_Dmg, P_Rpt_ExpStk, P_Rpt_Deli As Integer
'                    P_Rpt_Tran = dt.Rows(0).Item("Rpt_Tran")
'                    P_Rpt_Used = dt.Rows(0).Item("Rpt_Used")
'                    P_Rpt_Dmg = dt.Rows(0).Item("Rpt_Dmg")
'                    P_Rpt_ExpStk = dt.Rows(0).Item("Rpt_ExpStk")
'                    P_Rpt_Deli = dt.Rows(0).Item("Rpt_Deli")
'                    'p_SC_IO = dt.Rows(0).Item("p_SC_IO")
'                    'pb_SP_S_Prt = dt.Rows(0).Item("pb_SP_S_Prt")
'                End If

'                'End If
'                Return dt.Rows(0).Item("AID")
'            Else
'                Return 0
'            End If
'        Catch ex As Exception
'            MsgBox("Error: " & ex.Message)
'            Return 0
'        End Try
'    End Function
'    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnDoLogin.Click
'        LoginDo()
'    End Sub
'    Private Sub FrmLogin_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
'        End
'    End Sub

'    Private Sub txtPwd_GotFocus(sender As Object, e As EventArgs) Handles txtPwd.GotFocus
'        txtPwd.Text = ""
'        txtPwd.PasswordChar = "*"
'    End Sub

'    Private Sub txtPwd_KeyDown(sender As Object, e As KeyEventArgs) Handles txtPwd.KeyDown
'        Select Case e.KeyData
'            Case Keys.Enter
'                LoginDo()
'        End Select
'    End Sub
'    Private Sub FrmLogin_Load(sender As Object, e As EventArgs) Handles Me.Load
'        MeLoad()
'        LoadUserNameAndpwd()
'        '       lblRegPhNo.Text = "Please call to register your shop
'        '" & Ln_PhNo

'        If (txtPwd.Text = "Password") Then
'            txtPwd.PasswordChar = ""
'        Else
'            txtPwd.PasswordChar = "*"
'        End If
'        'txtUName.Focus()
'        'txtUName.SelectionStart = txtUName.TextLength
'        'txtUName.SelectionLength = 0
'        txtUName.Focus()
'        txtUName.Select(txtUName.TextLength, 0)
'    End Sub

'    Private Sub SaveUserNameAndpwd()
'        Dim sv As Integer = 0
'        If chkPwdSav.Checked = True Then sv = 1
'        Dim q_ As String = "Update TblConfig Set Valx = '" & sv & "' Where Title = 'SaveUPwd';" &
'         "Update TblConfig Set Valx = '" & txtUName.Text & "' Where Title = 'UserName';" &
'           "Update TblConfig Set Valx = '" & txtPwd.Text & "' Where Title = 'Password';"
'        CreateTBL_Off(q_)
'    End Sub
'    Private Sub LoadUserNameAndpwd()
'        Dim svPwd As Integer = GetString_to_ID_off("Select Valx From TblConfig Where Title = 'SaveUPwd' LIMIT 1")
'        Dim uName As String = GetID_to_String_off("Select Valx From TblConfig Where Title = 'UserName' LIMIT 1")
'        Dim Pwd As String = GetID_to_String_off("Select Valx From TblConfig Where Title = 'Password' LIMIT 1")

'        If svPwd = 1 Then
'            chkPwdSav.Checked = True
'        Else
'            chkPwdSav.Checked = False
'        End If
'        If uName <> "" Then txtUName.Text = uName
'        If Pwd <> "" Then txtPwd.Text = Pwd

'    End Sub

'    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
'        If TermCondiLink <> "" Then NavigateWebURL(TermCondiLink, l_Browser)
'    End Sub

'    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click
'        If Intr_Condi = False Then
'            MsgBox("no internet connection!")
'            Exit Sub
'        End If
'        FrmChangeAccPwd.ShowDialog()
'    End Sub

'    Private Sub PictureBox6_Click(sender As Object, e As EventArgs) Handles PictureBox6.Click
'        Me.Close()
'    End Sub

'    '========================== New Ui

'    Private Sub MeLoad()
'        Me.FormBorderStyle = FormBorderStyle.None
'        Me.StartPosition = FormStartPosition.CenterScreen
'        Me.BackColor = Color.FromArgb(28, 98, 114)   'teal blue
'        Me.DoubleBuffered = True
'        ApplyRoundedCorners(28)
'    End Sub

'    Private Sub FrmSplash_Resize(sender As Object, e As EventArgs) Handles Me.Resize
'        ApplyRoundedCorners(28)
'    End Sub

'    Private Sub ApplyRoundedCorners(radius As Integer)
'        Dim path As GraphicsPath = GetRoundedPath(New Rectangle(0, 0, Me.Width, Me.Height), radius)
'        Me.Region = New Region(path)
'    End Sub
'    Private Function GetRoundedPath(rect As Rectangle, radius As Integer) As GraphicsPath
'        Dim path As New GraphicsPath()
'        Dim d As Integer = radius * 2
'        path.StartFigure()
'        path.AddArc(rect.X, rect.Y, d, d, 180, 90)
'        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90)
'        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90)
'        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90)
'        path.CloseFigure()
'        Return path
'    End Function

'    Private Sub btnHide_Click(sender As Object, e As EventArgs) Handles lblClickHide.Click
'        If txtPwd.Text <> "Password" Then
'            If txtPwd.PasswordChar = "*" Then
'                txtPwd.PasswordChar = ""
'            Else
'                txtPwd.PasswordChar = "*"
'            End If
'        End If
'    End Sub

'    Private Sub txtPwd_TextChanged(sender As Object, e As EventArgs) Handles txtPwd.TextChanged
'        If (txtPwd.Text = "Password") Then
'            txtPwd.PasswordChar = ""
'            txtPwd.ForeColor = Color.Silver
'            txtPwd.Font = Ft11
'        Else
'            txtPwd.PasswordChar = "*"
'            txtPwd.ForeColor = Color.Black
'            txtPwd.Font = Ft11b
'        End If
'    End Sub
'End Class