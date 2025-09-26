Imports Newtonsoft.Json.Linq

Public Class FrmCashierPwd
    Dim UC_Shop As UCShop = New UCShop
    Public St_ As String
    Public CashAc_ As String
    Public Usr_ As String

    Public loginStd As Boolean

    Private opAmt_c As Double
    Private opAmt_b As Double
    Private Sub FrmCashierPwd_Load(sender As Object, e As EventArgs) Handles Me.Load

        Dim CaNo As String = ""
        If Usr_.Count > 3 Then
            CaNo = Usr_.Substring(Usr_.Count - 3, 3)
        Else
            CaNo = Usr_
        End If
        Dim AcNo As String = ""
        If RegAcNo.Count > 3 Then
            AcNo = RegAcNo.Substring(RegAcNo.Count - 3, 3)
        Else
            AcNo = RegAcNo
        End If
        txtPrDefine.Text = txtDate.Value.Day & "-" & txtDate.Value.Month & "-" & txtDate.Value.Year
        lblVrNo.Text = txtPrDefine.Text & "." & AcNo & "." & Now.TimeOfDay.Seconds & "." & CaNo & "." & "1" ' & "." & txtUser.Text & "." & "1"
        loginStd = False
        txtPwd.Text = ""
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Login()
    End Sub
    Private Sub GetClosingCA()
        opAmt_c = 0
        opAmt_b = 0
        Me.Cursor = Cursors.WaitCursor
        Try
            '        Dim a As String = "(SELECT Top(1) AID FROM  TblCashAccount Where Store = N'" & St_ & "' and rKey = '" & RegKey & "' and CashAccount = N'" & CashAc_ & "')"
            '        Dim Sq As String = "Select OpAmt from TblCA_OpeningDaily Where CA_AID = " & a & " and rKey = '" & RegKey &
            '"' and IDate = '" & LoginDate & "' and isBank = 0"

            '        Dim a As String = "(SELECT TOP(1) AID FROM TblCashAccount 
            '                WHERE Store = N'" & St_ & "' 
            '                  AND rKey = '" & RegKey & "' 
            '                  AND CashAccount = N'" & CashAc_ & "')"

            '        Dim Sq As String = "SELECT 
            '    MAX(CASE WHEN isBank = 0 THEN OpAmt END) AS CashOpAmt,
            '    MAX(CASE WHEN isBank = 1 THEN OpAmt END) AS BankOpAmt
            'FROM TblCA_OpeningDaily
            'WHERE CA_AID = " & a & " 
            '  AND rKey = '" & RegKey & "'
            '  AND IDate = '" & LoginDate & "'"


            '            Dim sq As String = "SELECT  ISNULL(SUM(B.InAmt) - SUM(B.OutAmt), 0) AS Closing_C, ISNULL(SUM(B.InAmt_b) - SUM(B.OutAmt_b), 0) AS Closing_B
            'FROM TblBalance AS B WHERE B.rKey = '" & RegKey & "' AND B.CashAccount IN (SELECT CashAccount  FROM TblCashAccount  WHERE Store = N'" & St_ & "'   AND rKey = '" & RegKey & "');"
            'Dim g() As Double = GetString_to_Double2Val(sq)

            Dim g() As String = GetData2valFromApi("http://150.95.89.109:8090/api/Shop/GetClosingCA/" & RegKey & "/" & St_ & "/" & CashAc_ & "/" & LoginDate)

            opAmt_c = g(0)
            opAmt_b = g(1)
        Catch ex As Exception

        End Try
        Me.Cursor = Cursors.Arrow
    End Sub
    Private Sub Login()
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
        GetClosingCA()

        Dim jsonObject As New JObject()
        jsonObject("StoreDate") = txtDate.Text
        jsonObject("StartVrNo") = txtPrDefine.Text
        jsonObject("LoginUser") = LoginUser

        jsonObject("rKey") = RegKey
        jsonObject("Store") = St_
        Dim jsonToSend As String = jsonObject.ToString()
        Dim responseDict As Dictionary(Of String, Object) = PostJsonToApi("Shop/LoginCashierPwd", jsonToSend)

        'Dim Sq As String = "Update TblStore Set StoreStd = 1,StoreDate = '" & txtDate.Text & "',StartVrNo = N'" & txtPrDefine.Text &
        '    "',StartNum = 0 where rKey = '" & RegKey & "' and Store = N'" & St_ & "';"
        'Sq = Sq & "INSERT INTO TblLog (Action,Usr,rKey) values (N'Login',N'" & LoginUser & "','" & RegKey & "');"


        Dim Sq_off As String = "Update TblStore Set StoreStd = 1,StoreDate = '" & txtDate.Text & "',StartVrNo = '" & txtPrDefine.Text &
"',StartNum = 0,CashOpening ='" & opAmt_c & "',BankOpening = '" & opAmt_b & "' where  Store = '" & St_ & "';"

        'Save 
        Dim Std As Boolean
        If Intr_Condi = True Or SrvCloud = "f" Then
            If responseDict("std") = 0 Then
                Std = True
            End If
            'Std = CreateTBL(Sq)
        Else
            Std = CreateTBL_Off(Sq_off)
        End If
        If Std = True Then
            UC_Shop.pnlLogInSuccess.BackgroundImage = UC_Shop.img_LoginFinish
            UC_Shop.pnlLogInSuccess.Visible = True
            LoginStore = St_
            LoginUser = Usr_
            LoginDate = txtDate.Text
            LoginCashAccount = CashAc_
            LoginStVrNo = txtPrDefine.Text
            If SrvCloud = "c" And SqlCopyRun = False And Intr_Condi = True Then
                If System.IO.File.Exists(Application.StartupPath & "\Cloud_Sqlite_DefineStore.exe") Then
                    Process.Start(Application.StartupPath & "\Cloud_Sqlite_DefineStore.exe", LoginStore)
                Else
                    MsgBox("File မစုံပါ။ Excellent နှင့်ဆက်သွယ်ပါ။")
                    End
                End If
                SqlCopyRun = True
            End If
            MsgBox("(" & txtDate.Text & ") ရက်စွဲနှင့် ဆိုင်  (" & St_ & ")  ကို ဖွင့်ပြီးပါပြီ။")
            loginStd = True
            Me.Close()
            Exit Sub
        End If
    End Sub
    Private Sub txtQty_KeyDown(sender As Object, e As KeyEventArgs) Handles txtPwd.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Login()
        End Select
    End Sub

End Class