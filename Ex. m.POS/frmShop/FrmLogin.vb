Imports System.Data.SqlClient
Public Class FrmLogin
    Private Sub txtUName_TextChanged(sender As Object, e As EventArgs) Handles txtUName.TextChanged
        If (txtUName.Text = "Enter Username . . .") Then
            'txtUName.Text = "Enter Username . . ."
            txtUName.ForeColor = Color.Silver
            txtUName.Font = Ft9
        Else
            txtUName.ForeColor = Color.Black
            txtUName.Font = Ft11b
        End If
    End Sub

    Private Sub txtUName_MouseDown(sender As Object, e As MouseEventArgs) Handles txtUName.MouseDown
        If txtUName.Text = "Enter Username . . ." Then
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

    End Sub
    Private Sub LoginDo()
        'FrmSqliteShowData.ShowDialog()
        If txtUName.Text = "" Or txtUName.Text = "Enter Username . . ." Then
            MsgBox("Fill User Name!")
            Exit Sub
        End If

        If txtPwd.Text = "" Or txtPwd.Text = "Password . . ." Then
            MsgBox("Fill User Password!")
            Exit Sub
        End If
        If Intr_Condi = False Then

        Else
            Dim GuidString As Guid = GetLocalMachineId()
            'TblStore ADD StoreStd int,StoreDate
            'Dim StStd As String = ",ISNULL((Select Top(1) StoreStd From TblStore As D where D.rKey = S.rKey and D.Store = S.Store),0) as OpenShop"
            'Dim StDate As String = ",(Select Top(1) StoreDate From TblStore As D where D.rKey = S.rKey and D.Store = S.Store) as ShopDate"
            'Dim StVrNo As String = ",(Select Top(1) StartVrNo From TblStore As D where D.rKey = S.rKey and D.Store = S.Store) as StartVrNo"
            'Dim LoginSql As String = "Select Top(1) AID,Counter,UserName,Pwd,ULevel,Store,RegPhNo,ExpDate,TopUpList,LoginType,rKey,Mac,LogInStd" & StStd & StDate & StVrNo & " From TblLogIn As S Where UserName = N'" & cboUser.Text & "' and Pwd = N'" & txtPwd.Text & "' and rKey = '" & RegKey & "'"
            '  Select Case Top(200) AID, UserName, Pwd, RegPhNo1, RegPhNo2, ExpDate, LoginType, Mac, LogInStd, rKey
            'From TblAccount
            Dim ESql As String = "Select  AID,UserName,Pwd,ExpDate,LoginType,Mac,LogInStd,rKey,RegPhNo1,RegPhNo2 From TblAccount Where UserName = N'" & txtUName.Text & "' and Pwd = N'" & txtPwd.Text & "' and rKey = '" & RegKey & "'"
            Dim ds As New DataSet
            Dim da As SqlDataAdapter
            da = New SqlDataAdapter(ESql, conn)
            da.Fill(ds, "E")
            If ds.Tables("E").Rows.Count > 0 Then
                RegPhNo = ds.Tables("E").Rows(0).Item("RegPhNo1").ToString ' IniFileConfig.GetSection("CONFIG").GetKey("RegPhNo").Value
                RegPhNo2 = ds.Tables("E").Rows(0).Item("RegPhNo2").ToString
                If ds.Tables("E").Rows(0).Item("LogInStd") = 1 Then
                    If GuidString.ToString <> ds.Tables("E").Rows(0).Item("Mac").ToString Then
                        Dim d2 As Integer = MessageBox.Show(txtUName.Text & " သည် အခြား computer တွင်အသုံးပြုနေသည်၊ လက်ရှိ Computer တွင်သုံးမည် Press(Yes)!", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                        If d2 = 6 Then
                            With FrmOTP
                                .type_Otp = "login"
                                .lblRegPhNo.Text = RegPhNo ' ds.Tables("E").Rows(0).Item("RegPhNo1").ToString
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
                LoginExpDate = ds.Tables("E").Rows(0).Item("ExpDate")
                If LoginExpDate < Today.Date Then
                    Dim d7 As Integer = MessageBox.Show(txtUName.Text & " သည် သက်တမ်းကုန်နေပါသည် Expire Date: (" & LoginExpDate & ") Topup ဖြင့်ငွေဖြည့်မည် Press(Yes) or Edit App(No)!", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                    If d7 = 6 Then
                        MsgBox("သက်တမ်းကုန်နေပါသည်")
                        End
                        'End If
                    Else
                        End
                    End If
                End If
                Dim LogAID As Integer = ds.Tables("E").Rows(0).Item("AID").ToString()
                Dim UpdSql As String = "Update TblAccount Set LogInStd = '1',Mac = '" & GuidString.ToString & "' Where AID = '" & ds.Tables("E").Rows(0).Item("AID").ToString() & "' and rKey = '" & RegKey & "';"
                UpdSql = UpdSql & "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey) values (N'Login Account','" & LoginDate & "','" & Now.TimeOfDay().ToString() & "',N'" & txtUName.Text & "','" & RegKey & "');"
                If CreateTBL(UpdSql) = True Then
                    RegAcNo = txtUName.Text
                    txtPwd.Text = ""
                    UpdReg()
                    Form1.Show()
                    Me.Hide()
                    'GotoLogin(LogAID)
                End If
            Else
                MsgBox("Wrong User Name or Password!")
            End If
        End If
    End Sub
    Private Sub UpdReg()
        Dim IniFileConfig As New IniFile
        IniFileConfig.Load(Application.StartupPath & "\RegConfig.ini")
        IniFileConfig.SetKeyValue("CONFIG", "RegPhNo", RegPhNo)
        IniFileConfig.SetKeyValue("CONFIG", "RegPhNo2", RegPhNo2)
        IniFileConfig.Save(Application.StartupPath & "\RegConfig.ini")
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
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
End Class