Public Class FrmCashierPwd
    Dim UC_Shop As UCShop = New UCShop
    Public St_ As String
    Public Ctr_ As String
    Public Usr_ As String
    Public loginStd As Boolean
    'Public Sh_op As Boolean
    Private Sub FrmCashierPwd_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Usr_.Count > 1 Then
            txtUser.Text = Usr_.Substring(0, 2)
        Else
            txtUser.Text = Usr_
        End If
        txtPrDefine.Text = txtDate.Value.Day & "-" & txtDate.Value.Month & "-" & txtDate.Value.Year
        lblVrNo.Text = txtPrDefine.Text & "." & txtUser.Text & "." & "1"
        loginStd = False
        txtPwd.Text = ""
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim AID As Integer = loadPermission(Usr_, txtPwd.Text)
        If AID = 0 Then
            MsgBox("အသုံးပြုသူနှင့် လျှိုဝှက်နံပါတ်မှားနေသည် (သို့) အသုံးပြုသူသည် အခြားစက်တွင်အသုံးပြုနေသည်။")
            Exit Sub
        End If
        Dim Sq As String = "Update TblStore Set StoreStd = 1,StoreDate = '" & txtDate.Text & "',StartVrNo = N'" & txtPrDefine.Text & "',StartNum = 0 where rKey = '" & RegKey & "' and Store = N'" & St_ & "';"
        If CreateTBL(Sq) = True Then
            UC_Shop.lblStd.Text = "အသုံးပြုသူ ဝင်ရောက်ပြီးဖြစ်ပါသည်။"
            UC_Shop.lblStd.ForeColor = Color.DarkGreen
            LoginStore = St_
            LoginUser = Usr_
            LoginDate = txtDate.Text
            LoginCounter = Ctr_
            'Form1.lblShop.Text = LoginStore
            'LoginDate = txtDate.Text
            LoginStVrNo = txtPrDefine.Text
            MsgBox("(" & txtDate.Text & ") ရက်စွဲနှင့် ဆိုင် / ကောင်တာ (" & St_ & ")  ကို ဖွင့်ပြီးပါပြီ။")
            loginStd = True
            Me.Close()
            Exit Sub
        End If
    End Sub
End Class