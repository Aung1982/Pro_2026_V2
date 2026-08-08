Imports Microsoft.VisualBasic.ApplicationServices
Imports Newtonsoft.Json.Linq

Public Class FrmCashAccountName
    Dim UC_Opening As UCOpening = New UCOpening

    Private Sub txtAcNo_KeyDown(sender As Object, e As KeyEventArgs) Handles txtAmount.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Save()
        End Select
    End Sub
    'Private Sub Save()
    '    Dim isLgAcc As Boolean = False
    '    Dim O_CashAccount As String = txtOName.Text
    '    If O_CashAccount = LoginCashAccount Then isLgAcc = True
    '    txtCashAcName.Text = UnUsedRemove(txtCashAcName.Text)

    '    If txtCashAcName.Text = "" Then
    '        MsgBox("Fill Account Name!")
    '        Exit Sub
    '    End If
    '    If cboStore.Text = "" Then
    '        MsgBox("ဆိုင်/ဆိုင်ခွဲ ?")
    '        Exit Sub
    '    End If

    '    Dim orderListnew As New List(Of Dictionary(Of String, String))()
    '    Dim jsonObjectnew As New JObject()
    '    jsonObjectnew("AID_") = AID.Text
    '    jsonObjectnew("txtCashAcName") = txtCashAcName.Text
    '    jsonObjectnew("cboStore") = cboStore.Text
    '    jsonObjectnew("RegKey") = RegKey
    '    jsonObjectnew("OldCashAccount") = txtOName.Text
    '    jsonObjectnew("OpeningAmt") = ChangeNumber(txtAmount.Text)
    '    jsonObjectnew("Blc_AID") = txtBlc_AID.Text
    '    jsonObjectnew("Usr") = RegAcNo
    '    Dim jsonToSendnew As String = jsonObjectnew.ToString()
    '    Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/SaveUpdate_CashAccount", jsonToSendnew)
    '    If responseDictnew.ContainsKey("message") Then
    '        If responseDictnew("std") = 0 Then
    '            txtCashAcName.Text = ""
    '            txtOName.Text = ""
    '            AID.Text = ""
    '            txtAmount.Text = ""
    '            txtBlc_AID.Text = ""
    '            If isLgAcc Then
    '                MsgBox("လက်ရှိအသုံးပြုနေသော Cash Account ကို ပြင်သောကြောင့် Software မှ ထွက်ပြီး ပြန်ဝင်ပေးပါ။")
    '                FrmDeshboard.Close_ShopFunction()
    '                End
    '            End If
    '            UCCashAccount.U.LoadCashAcName()
    '            Me.Close()
    '        End If
    '        MsgBox(responseDictnew("message").ToString)
    '    End If
    'End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Save()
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
    End Sub


    Private Async Sub Save()
        Dim oldCashAccount As String = If(txtOName.Text, String.Empty).Trim()
        Dim currentLoginCashAccount As String = If(LoginCashAccount, String.Empty).Trim()
        'ပြင်မည့် Account က လက်ရှိ Login Cash Account ဟုတ်/မဟုတ်
        Dim isLgAcc As Boolean = String.Equals(oldCashAccount, currentLoginCashAccount, StringComparison.Ordinal)
        txtCashAcName.Text = UnUsedRemove(txtCashAcName.Text).Trim()
        If String.IsNullOrWhiteSpace(txtCashAcName.Text) Then
            MsgBox("Fill Account Name!")
            txtCashAcName.Focus()
            Exit Sub
        End If

        cboStore.Text = cboStore.Text.Trim()
        If String.IsNullOrWhiteSpace(cboStore.Text) Then
            MsgBox("ဆိုင်/ဆိုင်ခွဲ ?")
            cboStore.Focus()
            Exit Sub
        End If

        Dim jsonObjectnew As New JObject()

        'API JSON Property Name များ
        jsonObjectnew("AID_") = If(AID.Text, String.Empty).Trim()
        jsonObjectnew("txtCashAcName") = txtCashAcName.Text.Trim()
        jsonObjectnew("cboStore") = cboStore.Text.Trim()
        jsonObjectnew("RegKey") = If(RegKey, String.Empty).Trim()
        jsonObjectnew("OldCashAccount") = oldCashAccount
        If String.IsNullOrWhiteSpace(txtAmount.Text) Then
            jsonObjectnew("OpeningAmt") = 0
        Else
            jsonObjectnew("OpeningAmt") = ChangeNumber(txtAmount.Text)
        End If
        jsonObjectnew("Blc_AID") = If(txtBlc_AID.Text, String.Empty).Trim()
        jsonObjectnew("Usr") = If(RegAcNo, String.Empty).Trim()
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/SaveUpdate_CashAccount", jsonToSendnew)
        'Connection Error သို့မဟုတ် API Result အလွတ်
        If responseDictnew Is Nothing OrElse responseDictnew.Count = 0 Then
            Exit Sub
        End If

        'API မှာ std မပါလျှင်
        If Not responseDictnew.ContainsKey("std") Then
            Dim unknownMessage As String = "API Response မှာ std မပါပါ။"
            If responseDictnew.ContainsKey("message") Then
                unknownMessage &= vbCrLf & Convert.ToString(responseDictnew("message"))
            End If
            MsgBox(unknownMessage)
            Exit Sub
        End If

        Dim std As Integer
        If Not Integer.TryParse(Convert.ToString(responseDictnew("std")), std) Then
            MsgBox("API Response std တန်ဖိုး မှားနေပါသည်။")
            Exit Sub
        End If

        Dim apiMessage As String = String.Empty
        If responseDictnew.ContainsKey("message") Then
            apiMessage = Convert.ToString(responseDictnew("message"))
        End If

        'SP/API Error
        If std <> 0 Then
            If String.IsNullOrWhiteSpace(apiMessage) Then
                apiMessage = "Save Fail"
            End If
            MsgBox(apiMessage)
            Exit Sub
        End If

        '------------------------------------------------------
        txtCashAcName.Text = ""
        txtOName.Text = ""
        AID.Text = ""
        txtAmount.Text = ""
        txtBlc_AID.Text = ""

        If isLgAcc Then
            MsgBox("လက်ရှိအသုံးပြုနေသော Cash Account ကို ပြင်သောကြောင့် " & "Software မှ ထွက်ပြီး ပြန်ဝင်ပေးပါ။")
            FrmDeshboard.Close_ShopFunction()
            End
        End If
        Await UC_Opening.LoadWallet()
        If String.IsNullOrWhiteSpace(apiMessage) Then
            apiMessage = "Complete"
        End If
        MsgBox(apiMessage)
        Me.Close()
    End Sub


End Class