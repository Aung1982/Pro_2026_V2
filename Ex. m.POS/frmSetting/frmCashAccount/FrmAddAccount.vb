Imports Newtonsoft.Json.Linq

Public Class FrmAddAccount
    Public OldAccount As String
    Dim UC_Opening As UCOpening = New UCOpening
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Save()
    End Sub
    'Private Sub Save()
    '    txtAccount.Text = UnUsedRemove(txtAccount.Text)
    '    If txtAccount.Text = "" Then
    '        MsgBox("Fill Account Name!")
    '        Exit Sub
    '    End If
    '    Dim M_ As String = ""
    '    Dim isBank As Integer = 0
    '    Dim orderListnew As New List(Of Dictionary(Of String, String))()
    '    Dim jsonObjectnew As New JObject()
    '    jsonObjectnew("AID") = AID.Text
    '    jsonObjectnew("isBank") = 1 ' isBank.ToString
    '    jsonObjectnew("txtAccount") = txtAccount.Text
    '    jsonObjectnew("RegKey") = RegKey
    '    jsonObjectnew("OldAccount") = OldAccount
    '    Dim jsonToSendnew As String = jsonObjectnew.ToString()
    '    Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/Save_AddAccountName_2", jsonToSendnew)
    '    If responseDictnew.ContainsKey("message") Then
    '        If responseDictnew("std") = 0 Then
    '            txtAccount.Text = ""
    '            txtOName.Text = ""
    '            AID.Text = ""
    '            OldAccount = ""
    '            UCCashAccount.U.LoadCashBank("Owner Account")
    '            Me.Close()
    '        End If
    '        MsgBox(responseDictnew("message").ToString)
    '    End If
    'End Sub
    Private Async Sub Save()
        Dim oldBankAccount As String = If(txtOName.Text, String.Empty).Trim()
        txtBankAccount.Text = UnUsedRemove(txtBankAccount.Text).Trim()
        If String.IsNullOrWhiteSpace(txtBankAccount.Text) Then
            MsgBox("Fill Bank Account Name!")
            txtBankAccount.Focus()
            Exit Sub
        End If
        'If String.IsNullOrWhiteSpace(cboStore.Text) Then
        '    MsgBox("ဆိုင်/ဆိုင်ခွဲ ?")
        '    cboStore.Focus()
        '    Exit Sub
        'End If
        If String.IsNullOrWhiteSpace(cboCashAccount.Text) Then
            MsgBox("Cash Account ရွေးပေးပါ။")
            cboCashAccount.Focus()
            Exit Sub
        End If
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("AID") = If(AID.Text, String.Empty)
        jsonObjectnew("BankAccount") = txtBankAccount.Text
        jsonObjectnew("RegKey") = If(RegKey, String.Empty)
        jsonObjectnew("OldAccount") = oldBankAccount
        If String.IsNullOrWhiteSpace(txtAmount.Text) Then
            jsonObjectnew("OpeningAmt") = 0
        Else
            jsonObjectnew("OpeningAmt") = ChangeNumber(txtAmount.Text)
        End If
        jsonObjectnew("Blc_AID") = If(txtBlc_AID.Text, String.Empty)
        jsonObjectnew("cboStore") = LoginStore
        jsonObjectnew("CashAcName") = cboCashAccount.Text
        jsonObjectnew("Usr") = If(RegAcNo, String.Empty)
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/SaveUpdate_BankAccount", jsonToSendnew)
        If responseDictnew Is Nothing OrElse responseDictnew.Count = 0 Then
            Exit Sub
        End If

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
            MsgBox("API Response std တန်ဖိုးမှားနေပါသည်။")
            Exit Sub
        End If
        Dim apiMessage As String = String.Empty

        If responseDictnew.ContainsKey("message") Then
            apiMessage = Convert.ToString(responseDictnew("message"))
        End If
        If std <> 0 Then
            If String.IsNullOrWhiteSpace(apiMessage) Then
                apiMessage = "Save Fail"
            End If
            MsgBox(apiMessage)
            Exit Sub
        End If

        '--------------------------------------------------
        'Success
        '--------------------------------------------------
        If String.IsNullOrWhiteSpace(apiMessage) Then
            apiMessage = "Complete"
        End If

        MsgBox(apiMessage)
        txtBankAccount.Text = ""
        txtOName.Text = ""
        AID.Text = ""
        txtAmount.Text = ""
        txtBlc_AID.Text = ""
        'Bank Account List ပြန်ခေါ်မည့် Function
        Await UC_Opening.LoadBank()
        Me.Close()
    End Sub
    Private Sub txtAccount_KeyDown(sender As Object, e As KeyEventArgs) Handles txtBankAccount.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Save()
        End Select
    End Sub
    Private Sub FrmAddAccount_Load(sender As Object, e As EventArgs) Handles Me.Load
        UCCashAccount.isProcessed = True
        'Me.ControlBox = False
    End Sub

    Private Sub Button1_Click_1(sender As Object, e As EventArgs)
        Me.Close()
    End Sub

    Private Sub Button3_Click_1(sender As Object, e As EventArgs) Handles Button3.Click
        Dele_Acc()
    End Sub
    Private Sub Dele_Acc()
        Try
            If AID.Text <> "" And OldAccount = "" Then
                MsgBox("Invalid Account!")
                Exit Sub
            End If

            Dim d2 As Integer = MessageBox.Show("You want to Delete?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                'Dim AID_ As Integer = DGV_CBName.CurrentRow.Cells(4).Value
                Dim BankName As String = OldAccount ' DGV_CBName.CurrentRow.Cells(2).Value.ToString
                Dim orderListnew As New List(Of Dictionary(Of String, String))()
                Dim jsonObjectnew As New JObject()
                jsonObjectnew("AID_") = AID.Text
                jsonObjectnew("BankName") = BankName
                jsonObjectnew("RegKey") = RegKey
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/Dele_BankAccount", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        txtBankAccount.Text = ""
                        txtOName.Text = ""
                        AID.Text = ""
                        OldAccount = ""
                        UCCashAccount.U.LoadCashBank("Owner Account")
                        Me.Close()
                    End If
                    MsgBox(responseDictnew("message").ToString)
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub
End Class