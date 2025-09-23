Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports System.Net.NetworkInformation
Imports Newtonsoft.Json.Linq
Public Class FrmLogin
    Private myProcess As Process
    'Private myProcess_B As Process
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
        If (txtUName.Text = "Enter Account No. . . .") Then
            'txtUName.Text = "Enter Username . . ."
            txtUName.ForeColor = Color.Silver
            txtUName.Font = Ft11
        Else
            txtUName.ForeColor = Color.Black
            txtUName.Font = Ft11b
        End If
    End Sub

    Private Sub txtUName_MouseDown(sender As Object, e As MouseEventArgs) Handles txtUName.MouseDown
        If txtUName.Text = "Enter Account No. . . ." Then
            txtUName.Text = ""
        End If
    End Sub
    Private Sub txtPwd_TextChanged(sender As Object, e As EventArgs) Handles txtPwd.TextChanged
        If (txtPwd.Text = "Password . . .") Then
            'txtUName.Text = "Enter Username . . ."
            txtPwd.ForeColor = Color.Silver
            txtPwd.Font = Ft11
        Else
            txtPwd.ForeColor = Color.Black
            txtPwd.Font = Ft11b
        End If
    End Sub

    Private Sub txtPwd_MouseDown(sender As Object, e As MouseEventArgs) Handles txtPwd.MouseDown
        If txtPwd.Text = "Password . . ." Then
            txtPwd.Text = ""
        End If
    End Sub
    Private Sub offLogIn()
        'TblAccount (AID INTEGER ,UserName TEXT,Pwd TEXT,RegPhNo1 TEXT,RegPhNo2 TEXT,LoginType
        Dim ESql As String = "Select  AID,UserName,Pwd,RegPhNo1,RegPhNo2,LoginType From TblAccount Where UserName = '" & txtUName.Text & "' and Pwd = '" & txtPwd.Text & "'"
        Dim ds As New DataSet
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter(ESql, con_off)
        da.Fill(ds, "E")
        If ds.Tables("E").Rows.Count > 0 Then

            RegAcNo = txtUName.Text
            RegPhNo = ds.Tables("E").Rows(0).Item("RegPhNo1").ToString
            RegPhNo2 = ds.Tables("E").Rows(0).Item("RegPhNo2").ToString
            SaveUserNameAndpwd()
            txtPwd.Text = ""
            Form1.Show()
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
    Private Sub OffRegLogin()
        Db_Updating()
        Dim AcBlc As String = "(Select SUM(InAmt - OutAmt) As Blc From TblTopup As D Where D.rKey = S.rKey Group By D.rKey) as Blc,"
        Dim ESql As String = "Select  " + AcBlc + "AID,UserName,Pwd,ExpDate,LoginType,Mac,LogInStd_79,rKey,PrttStore From TblAccount As S Where UserName = N'" & txtUName.Text & "' and Pwd = N'" & txtPwd.Text & "'"
        Dim ds As New DataSet
        Dim da As SqlDataAdapter
        da = New SqlDataAdapter(ESql, conn)
        da.Fill(ds, "E")
        If ds.Tables("E").Rows.Count > 0 Then
            Store_AccLogin = ds.Tables("E").Rows(0).Item("PrttStore").ToString()
            Dim LogAID As Integer = ds.Tables("E").Rows(0).Item("AID").ToString()
            Dim UpdSql As String = "Update TblAccount Set LogInStd_79 = '1' Where AID = '" & ds.Tables("E").Rows(0).Item("AID").ToString() & "';"
            UpdSql = UpdSql & "INSERT INTO TblLog (Action,Usr,rKey) values (N'Login Account',N'" & txtUName.Text & "','" & RegKey & "');"
            If CreateTBL(UpdSql) = True Then
                SaveUserNameAndpwd()
                RegAcNo = txtUName.Text
                txtPwd.Text = ""
                Form1.Show()
                Me.Hide()
            End If
        Else
            MsgBox("Wrong User Name or Password!")
        End If
    End Sub
    Private Sub LoginDo()
        lblFocus.Focus()
        If txtUName.Text = "" Or txtUName.Text = "Enter Account No. . . ." Then
            MsgBox("Fill User Name!")
            Exit Sub
        End If

        If txtPwd.Text = "" Or txtPwd.Text = "Password . . ." Then
            MsgBox("Fill User Password!")
            Exit Sub
        End If

        If SrvCloud = "f" Then
            OffRegLogin()

            Exit Sub
        End If

        If Intr_Condi = False Then
            offLogIn()
            Exit Sub
        Else
            Dim GuidString As String = GetLocalMachineId()
            Dim uname As String = txtUName.Text.Replace("/", "^")
            Dim pwd As String = txtPwd.Text.Replace("/", "^")
            If pwd = "" Then
                MsgBox("Invalid pwd!")
                txtPwd.Focus()
                Exit Sub
            End If

            'Dim url_ As String = "http://" & SrvIPAddress & ":8090/api/SpleshData/getLogin/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey & "/" & uname & "/" & pwd
            'Dim url_ As String = "http://" & SrvIPAddress & ":8090/api/SpleshData/getLogin_79_2/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey & "/" & uname & "/" & pwd & "/" & x_VrIn3inRemark
            'Dim dt As DataTable = Api_DtTable(url_)
            Dim dt As System.Data.DataTable
            dt = Api_DtTable("http://150.95.89.109:8090/api/Splesh/getLogin_79_2/" & RegKey & "/" & uname & "/" & pwd & "/" & x_VrIn3inRemark)
            If dt.Rows.Count > 0 Then
                Dim LoginAA As String = txtUName.Text.Substring(0, 2)
                Store_AccLogin = dt.Rows(0).Item("PrttStore").ToString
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

                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Splesh/getAccount", jsonToSendnew)
                If responseDictnew.ContainsKey("std") Then
                    If responseDictnew("std") = 0 Then
                        If Intr_Condi = True Then KillPrvExe()
                        SaveUserNameAndpwd()
                        RegAcNo = txtUName.Text
                        txtPwd.Text = ""

                        Form1.Show()
                        Me.Hide()
                    End If
                Else
                    MsgBox("Wrong User Name or Password!")
                End If
                '    Dim UpdSql As String = "Update TblAccount Set LogInStd_79 = '1'" & UpdMac & ",RegPhNo1 = '" & RegPhNo & "',RegPhNo2 = '" & RegPhNo2 & "' Where AID = '" & dt.Rows(0).Item("AID").ToString() & "' and rKey = '" & RegKey & "';"
                '    UpdSql = UpdSql & "INSERT INTO TblLog (Action,Usr,rKey) values (N'Acc Login',N'" & txtUName.Text & "','" & RegKey & "');"

                '    UpdSql = UpdSql & "IF NOT EXISTS (SELECT Top(1) OutAmt FROM TblTopup"
                '    UpdSql = UpdSql & " WHERE IDate = { fn CURDATE() } AND rKey= '" & RegKey & "' and AccNo = N'" & txtUName.Text &
                '         "') BEGIN INSERT INTO TblTopup (IDate,InAmt,OutAmt,AccNo,Abt,Remark,rKey) values ({ fn CURDATE() }"
                '    UpdSql = UpdSql & ",'0','0',N'" & txtUName.Text & "',N'နေ့စဉ်အသုံးပြုခြင်း','','" & RegKey & "') End;"

                '    UpdSql = UpdSql & "Update TblAccount Set ExpDate = '" & Today.Date & "' Where  rKey = '" & RegKey & "';"

                '    'UpdSql = UpdSql & "Delete From TblNoti WHERE SysDate < DATEADD(hour, - 24, GETDATE()) and rKey = '" & RegKey & "';"

                '    UpdSql = UpdSql & "Delete From TblStockUpd Where AcNo = '" & txtUName.Text & "' and rKey = '" & RegKey & "';" 'Update လုပ်တဲ့အခါဖျက်ရန်
                '    UpdSql = UpdSql & "WITH CTE AS ( SELECT *,ROW_NUMBER() OVER (PARTITION BY sUName ORDER BY sUName) AS RN FROM TblSaleUnit where rKey = '" & RegKey & "') DELETE FROM CTE WHERE RN<>1 and rKey = '" & RegKey & "';"

                '    Dim Qry_Acc As String = "http://" & SrvIPAddress & ":8090/api/SpleshData/getAccount/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey
                '    Dim dt_Acc As DataTable = Api_DtTable(Qry_Acc)
                '    Dim k As Integer = 0
                '    For i As Integer = 0 To dt_Acc.Rows.Count - 1
                '        Dim LoginAdm As String = dt_Acc.Rows(i).Item("UserName").ToString.Substring(0, 2)
                '        If ChkLoginAdmin(LoginAdm) = False And dt_Acc.Rows(i).Item("UserName").ToString <> txtUName.Text Then
                '            k += 1
                '        End If
                '    Next
                '    ReDim Oth_AccountNo(k - 1)
                '    Dim x As Integer = 0
                '    For i As Integer = 0 To dt_Acc.Rows.Count - 1
                '        Dim LoginAdm As String = dt_Acc.Rows(i).Item("UserName").ToString.Substring(0, 2)
                '        If ChkLoginAdmin(LoginAdm) = False And dt_Acc.Rows(i).Item("UserName").ToString <> txtUName.Text And x <= k Then
                '            Oth_AccountNo(x) = dt_Acc.Rows(i).Item("UserName").ToString
                '            x += 1
                '        End If
                '    Next

                '    If CreateTBL(UpdSql) = True Then
                '        If Intr_Condi = True Then KillPrvExe()
                '        SaveUserNameAndpwd()
                '        RegAcNo = txtUName.Text
                '        txtPwd.Text = ""

                '        Form1.Show()
                '        Me.Hide()
                '        'GotoLogin(LogAID)
                '    End If
                'Else
                '    MsgBox("Wrong User Name or Password!")
            End If
        End If
    End Sub

    'Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
    '    Task.Run(Sub()
    '                 Try
    '                     Dim client As New SignalRClient()

    '                     ' Start connection (blocking)
    '                     client.StartAsync().GetAwaiter().GetResult()

    '                     ' Join group
    '                     client.JoinGroup(RegKey).GetAwaiter().GetResult()

    '                     ' Send message
    '                     client.SendMessage(RegKey, "Hello from VB client!").GetAwaiter().GetResult()

    '                     ' UI update must be invoked
    '                     Me.Invoke(Sub()
    '                                   LoginDo()
    '                               End Sub)

    '                 Catch ex As Exception
    '                     ' UI thread invoke for message box
    '                     Me.Invoke(Sub()
    '                                   MessageBox.Show("SignalR Error: " & ex.Message)
    '                               End Sub)
    '                 End Try
    '             End Sub)
    'End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        LoginDo()
    End Sub

    ' Optional logging for this Form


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

    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        If Intr_Condi = False And SrvCloud = "c" Then
            MsgBox("no internet connection!")
            Exit Sub
        End If
        FrmChangeAccPwd.ShowDialog()
    End Sub

    'Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
    '    If l_TermCondi <> "" Then NavigateWebURL(l_TermCondi, l_Browser)
    'End Sub

    Private Sub FrmLogin_Load(sender As Object, e As EventArgs) Handles Me.Load
        LoadUserNameAndpwd()
        lblRegPhNo.Text = "Please call to register your shop
 " & Ln_PhNo
    End Sub

    Private Sub SaveUserNameAndpwd()
        'GrantAccess(Application.StartupPath & "\Config.ini")
        'Dim IniFileConfig As New IniFile
        'IniFileConfig.Load(Application.StartupPath & "\Config.ini")
        'If chkPwdSav.Checked = True Then
        '    IniFileConfig.SetKeyValue("CONFIG", "SaveUPwd", "1")
        '    IniFileConfig.SetKeyValue("CONFIG", "UserName", txtUName.Text)
        '    IniFileConfig.SetKeyValue("CONFIG", "Password", txtPwd.Text)
        'Else
        '    IniFileConfig.SetKeyValue("CONFIG", "SaveUPwd", "0")
        '    IniFileConfig.SetKeyValue("CONFIG", "UserName", "")
        '    IniFileConfig.SetKeyValue("CONFIG", "Password", "")
        'End If
        'IniFileConfig.Save(Application.StartupPath & "\Config.ini")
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
        'Try
        '    Dim IniFileConfig As New IniFile
        '    IniFileConfig.Load(Application.StartupPath & "\Config.ini")
        '    Dim SaveUPwd As String = IniFileConfig.GetSection("CONFIG").GetKey("SaveUPwd").Value
        '    If SaveUPwd = "1" Then
        '        chkPwdSav.Checked = True
        '    Else
        '        chkPwdSav.Checked = False
        '    End If
        '    Dim uName As String = IniFileConfig.GetSection("CONFIG").GetKey("UserName").Value
        '    Dim Pwd As String = IniFileConfig.GetSection("CONFIG").GetKey("Password").Value
        '    If uName <> "" Then txtUName.Text = uName
        '    If Pwd <> "" Then txtPwd.Text = Pwd
        'Catch ex As Exception

        'End Try

    End Sub
End Class