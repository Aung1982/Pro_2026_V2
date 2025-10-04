Imports Newtonsoft.Json.Linq

Public Class FrmAddAccount
    Private Sub cboCashBank_DropDownClosed(sender As Object, e As EventArgs) Handles cboCashBank.DropDownClosed
        If cboCashBank.Text = "CASH" Then
            txtAccount.Text = "CASH"
            txtAccount.Enabled = False
        Else
            txtAccount.Text = ""
            txtAccount.Enabled = True
        End If
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Save()
    End Sub
    Private Sub Save()
        txtAccount.Text = UnUsedRemove(txtAccount.Text)
        If txtAccount.Text = "" Then
            MsgBox("Fill Account Name!")
            Exit Sub
        End If
        If txtCAName.Text = "" Then
            MsgBox("Empty Cash Account!")
            Exit Sub
        End If
        Dim M_ As String = ""
        Dim CA_AID As Integer = ChangeNumber(FrmCashAccount.txtCA_AID.Text)
        Dim isBank As Integer = 0
        If cboCashBank.Text <> "CASH" Then isBank = 1

        Dim orderListnew As New List(Of Dictionary(Of String, String))()
        Dim jsonObjectnew As New JObject()

        jsonObjectnew("CA_AID") = CA_AID.ToString
        jsonObjectnew("AID") = AID.ToString
        jsonObjectnew("isBank") = isBank.ToString
        jsonObjectnew("txtAccount") = txtAccount.Text

        jsonObjectnew("RegKey") = RegKey


        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/Save_AddAccountName", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                txtAccount.Text = ""
                txtOName.Text = ""
                FrmCashAccount.LoadCashBank(CA_AID)

                Me.Close()
            End If
            MsgBox(responseDictnew("message").ToString)
        End If





        'If AID.Text = "" Then
        '    'TOP (200) AID, CA_AID, Account, isBank, rKey            From TblCA_Account
        '    M_ = M_ & "IF NOT EXISTS (SELECT Top(1) Account FROM TblCA_Account" &
        '    " WHERE Account = N'" & txtAccount.Text & "' AND CA_AID = '" & CA_AID & "' AND rKey= '" & RegKey & "' AND isBank = '" & isBank & "') BEGIN " &
        '        "INSERT INTO TblCA_Account (CA_AID,Account,isBank,rKey) values ('" & CA_AID & "',N'" & txtAccount.Text & "','" & isBank & "','" & RegKey & "') End;"
        'Else
        '    Dim c_ As Integer = GetString_to_ID("Select AID From TblCA_Account Where  Account = N'" & txtAccount.Text & "' and CA_AID = '" & CA_AID & "' and rKey = '" & RegKey & "'")
        '    If c_ > 0 Then
        '        MsgBox("နာမည်တူရှိနေသည် ပြင်မရပါ")
        '        Exit Sub
        '    End If
        '    M_ = "Update TblCA_Account Set Account = N'" & txtAccount.Text & "',CA_AID = N'" & CA_AID & "' Where AID = '" & AID.Text & "' and rKey = '" & RegKey & "';"
        'End If
        'If CreateTBL(M_) = True Then
        '    txtAccount.Text = ""
        '    txtOName.Text = ""
        '    FrmCashAccount.LoadCashBank(CA_AID)
        '    MsgBox("Complete!")
        '    Me.Close()
        'End If
    End Sub
    Private Sub txtAccount_KeyDown(sender As Object, e As KeyEventArgs) Handles txtAccount.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Save()
        End Select
    End Sub
End Class