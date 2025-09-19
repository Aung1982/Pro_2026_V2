Imports Newtonsoft.Json.Linq

Public Class FrmCPwd
    Dim UC_Shop As UCShop = New UCShop
    Public St_ As String
    Public CashAc_ As String
    Public Usr_ As String
    Public CashAmt, BankAmt As Double
    Public loginStd As Boolean

    Private opAmt_c As Double
    Private opAmt_b As Double
    Private Sub GetClosingCA()
        opAmt_c = 0
        opAmt_b = 0
        Me.Cursor = Cursors.WaitCursor
        Try
            Dim sq As String = "SELECT  ISNULL(SUM(B.InAmt) - SUM(B.OutAmt), 0) AS Closing_C, ISNULL(SUM(B.InAmt_b) - SUM(B.OutAmt_b), 0) AS Closing_B
FROM TblBalance AS B WHERE B.rKey = '" & RegKey & "' AND B.CashAccount IN (SELECT CashAccount  FROM TblCashAccount  WHERE Store = N'" & St_ & "'   AND rKey = '" & RegKey & "');"
            Dim g() As Double = GetString_to_Double2Val(sq)
            opAmt_c = g(0)
            opAmt_b = g(1)
        Catch ex As Exception

        End Try
        Me.Cursor = Cursors.Arrow
    End Sub
    Private Sub txtQty_KeyDown(sender As Object, e As KeyEventArgs) Handles txtPwd.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Dim AID As Integer = 0
                If Intr_Condi = True Or SrvCloud = "f" Then
                    AID = loadPermission(Usr_, txtPwd.Text)
                Else
                    AID = loadPermission_off(Usr_, txtPwd.Text)
                End If
                If AID = 0 Then
                    MsgBox("အသုံးပြုသူနှင့် လျှိုဝှက်နံပါတ်မှားနေသည် (သို့) အသုံးပြုသူသည် အခြားစက်တွင်အသုံးပြုနေသည်။")
                    Exit Sub
                End If


                Dim Log_Std As Boolean = True
                'Dim lgRmk As String = "ဆိုင်/ဆိုင်ခွဲ၊ " & St_ & ", Cash Account: " & CashAc_ & "(Cash: " & Tp(CashAmt) & ", Bank: " & Tp(BankAmt) & ")"
                'Dim Sq As String = "INSERT INTO TblLog (Action,Usr,rKey,Remark) values (N'Shop Login',N'" & LoginUser & "','" & RegKey & "',N'" & lgRmk & "');"
                'Sq = Sq & "Update TblStore Set StoreDate = '" + LoginDate + "',StartNum = '0' Where  rKey = '" + RegKey + "' and Store = N'" + St_ + "';"

                'If Intr_Condi = True Or SrvCloud = "f" Then
                '    Log_Std = CreateTBL(Sq)
                'End If
                If Intr_Condi = True Or SrvCloud = "f" Then

                    Dim jsonObject As New JObject()
                    jsonObject("LoginDate") = LoginDate
                    jsonObject("CashAc_") = CashAc_
                    jsonObject("CashAmt") = CashAmt.ToString
                    jsonObject("BankAmt") = BankAmt.ToString
                    jsonObject("LoginUser") = LoginUser
                    jsonObject("rKey") = RegKey
                    jsonObject("Store") = St_
                    Dim jsonToSend As String = jsonObject.ToString()
                    Dim responseDict As Dictionary(Of String, Object) = PostJsonToApi("Shop/LoginCPwd", jsonToSend)
                    If responseDict("std") = 0 Then
                        Log_Std = True
                    End If
                    'Log_Std = PostMethodToAPISimple("http://150.95.89.109:8090/api/Global/PostLog/" & St_ & LoginUser & "/" & RegKey & "/" & CashAc_ & "/" & CashAmt & "/" & BankAmt & "/" & LoginDate)
                End If

                If Log_Std = True Then
                    LoginStore = St_
                    LoginUser = Usr_
                    LoginCashAccount = CashAc_
                    loginStd = True
                    If SrvCloud = "c" And SqlCopyRun = False And Intr_Condi = True Then
                        If System.IO.File.Exists(Application.StartupPath & "\Cloud_Sqlite_DefineStore.exe") Then
                            Process.Start(Application.StartupPath & "\Cloud_Sqlite_DefineStore.exe", LoginStore & "£" & sf_SrvPwd & "£" & Item_row_limit)
                            Form1.dwn_DefineStore = 1
                            Form1.chkDownTimer.Start()
                        Else
                            MsgBox("File မစုံပါ။ Excellent နှင့်ဆက်သွယ်ပါ။")
                            End
                        End If
                        'If System.IO.File.Exists(Application.StartupPath & "\Cloud_Sqlite_DefineStore.exe") Then
                        '    Process.Start(Application.StartupPath & "\Cloud_Sqlite_DefineStore.exe", LoginStore)
                        'Else
                        '    MsgBox("File မစုံပါ။ Excellent နှင့်ဆက်သွယ်ပါ။")
                        '    End
                        'End If
                        SqlCopyRun = True
                    End If
                Else
                    MsgBox("Login Fail")
                    loginStd = False
                End If
                Me.Close()
        End Select
    End Sub

    Private Sub FrmCPwd_Load(sender As Object, e As EventArgs) Handles Me.Load
        loginStd = False
        txtPwd.Text = ""
    End Sub

    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        If Intr_Condi = False And SrvCloud = "c" Then
            MsgBox("no internet connection!")
            Exit Sub
        End If
        FrmChangeChrPwd.UsrName_ = Usr_
        FrmChangeChrPwd.ShowDialog()
    End Sub
End Class