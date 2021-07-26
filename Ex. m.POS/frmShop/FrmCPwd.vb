Public Class FrmCPwd
    Dim UC_Shop As UCShop = New UCShop
    Public St_ As String
    Public Ctr_ As String
    Public Usr_ As String
    Public loginStd As Boolean
    Private Sub txtQty_KeyDown(sender As Object, e As KeyEventArgs) Handles txtPwd.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Dim AID As Integer = loadPermission(Usr_, txtPwd.Text)
                If AID = 0 Then
                    MsgBox("အသုံးပြုသူနှင့် လျှိုဝှက်နံပါတ်မှားနေသည် (သို့) အသုံးပြုသူသည် အခြားစက်တွင်အသုံးပြုနေသည်။")
                    Exit Sub
                End If
                UC_Shop.lblStd.Text = "အသုံးပြုသူ ဝင်ရောက်ပြီးဖြစ်ပါသည်။"
                UC_Shop.lblStd.ForeColor = Color.DarkGreen
                LoginStore = St_
                LoginUser = Usr_
                LoginCounter = Ctr_
                loginStd = True
                MsgBox("Login complete")
                Me.Close()
        End Select
    End Sub

    Private Sub FrmCPwd_Load(sender As Object, e As EventArgs) Handles Me.Load
        loginStd = False
        txtPwd.Text = ""
    End Sub
End Class