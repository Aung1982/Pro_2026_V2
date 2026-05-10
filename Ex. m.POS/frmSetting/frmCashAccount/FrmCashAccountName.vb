Imports Newtonsoft.Json.Linq

Public Class FrmCashAccountName
    Dim UC_CashAccount As UCCashAccount = New UCCashAccount
    'Public OldCashAccount As String
    Private Sub txtAcNo_KeyDown(sender As Object, e As KeyEventArgs) Handles txtCashAcName.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Save()
        End Select
    End Sub
    Private Sub Save()
        Dim isLgAcc As Boolean = False
        Dim O_CashAccount As String = txtOName.Text
        If O_CashAccount = LoginCashAccount Then isLgAcc = True
        txtCashAcName.Text = UnUsedRemove(txtCashAcName.Text)
        If txtCashAcName.Text = "" Then
            MsgBox("Fill Account Name!")
            Exit Sub
        End If
        If cboStore.Text = "" Then
            MsgBox("ဆိုင်/ဆိုင်ခွဲ ?")
            Exit Sub
        End If
        Dim orderListnew As New List(Of Dictionary(Of String, String))()
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("AID_") = AID.Text
        jsonObjectnew("txtCashAcName") = txtCashAcName.Text
        jsonObjectnew("cboStore") = cboStore.Text
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("OldCashAccount") = txtOName.Text
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/Save_CashAccountName", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                txtCashAcName.Text = ""
                txtOName.Text = ""
                AID.Text = ""
                If isLgAcc Then
                    MsgBox("လက်ရှိအသုံးပြုနေသော Cash Account ကို ပြင်သောကြောင့် Software မှ ထွက်ပြီး ပြန်ဝင်ပေးပါ။")
                    FrmDeshboard.Close_ShopFunction()
                    End
                End If
                UCCashAccount.U.LoadCashAcName()
                Me.Close()
            End If
            MsgBox(responseDictnew("message").ToString)
        End If
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Save()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
    End Sub

    Private Sub Button3_Click_1(sender As Object, e As EventArgs) Handles Button3.Click
        Dele()
    End Sub
    Private Sub Dele()

        Try
            Dim c_ As String = txtOName.Text
            If c_ = "Owner Account" Then
                MsgBox("Owner Account ကို ဖျက်မရပါ။")
                Exit Sub
            End If
            Dim d2 As Integer = MessageBox.Show("You want to Delete?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim AID_ As Integer = ChangeNumber(AID.Text)
                Dim CashAccount As String = txtOName.Text
                Dim orderListnew As New List(Of Dictionary(Of String, String))()
                Dim jsonObjectnew As New JObject()

                jsonObjectnew("AID_") = AID_.ToString
                jsonObjectnew("CashAccount") = CashAccount
                jsonObjectnew("RegKey") = RegKey

                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/Dele_CashAccount", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        txtCashAcName.Text = ""
                        txtOName.Text = ""
                        AID.Text = ""
                        UCCashAccount.U.LoadCashAcName()
                        Me.Close()
                    End If
                    MsgBox(responseDictnew("message").ToString)
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub FrmCashAccountName_Load(sender As Object, e As EventArgs) Handles Me.Load
        UCCashAccount.isProcessed = True
        Me.ControlBox = False
    End Sub
End Class