Imports Newtonsoft.Json.Linq

Public Class FrmAddAccount
    Public OldAccount As String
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
        If AID.Text <> "" And OldAccount = "" Then
            MsgBox("Invalid Account!")
            Exit Sub
        End If
        Dim M_ As String = ""
        Dim CA_AID As Integer = ChangeNumber(UCCashAccount.CA_AID)
        Dim isBank As Integer = 0
        If cboCashBank.Text <> "CASH" Then isBank = 1
        Dim orderListnew As New List(Of Dictionary(Of String, String))()
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("CA_AID") = CA_AID.ToString
        jsonObjectnew("AID") = AID.Text
        jsonObjectnew("isBank") = isBank.ToString
        jsonObjectnew("txtAccount") = txtAccount.Text
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("LinkCA") = cboLinkCA.Text
        jsonObjectnew("LinkCA_CB") = cboLinkBank.Text
        jsonObjectnew("OldAccount") = OldAccount
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/Save_AddAccountName", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                txtAccount.Text = ""
                txtOName.Text = ""
                AID.Text = ""
                OldAccount = ""
                UCCashAccount.U.LoadCashBank("Main Account")
                Me.Close()
            End If
            MsgBox(responseDictnew("message").ToString)
        End If
    End Sub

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

    Private Sub txtAccount_KeyDown(sender As Object, e As KeyEventArgs) Handles txtAccount.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Save()
        End Select
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        MsgBox("Link Cash Account BANK ကို auto ငွေလွှဲမည်။")
    End Sub
    Private Sub Un_CA_Load()
        Try

            Dim dt As DataTable
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("LoginCashAccount") = txtCAName.Text

            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_DT("Shop/sp_getCashAccount_UN_CA", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                'Exit Sub
            End If
            Dim R As DataRow = dt.NewRow
            R("CashAccount") = ""
            dt.Rows.InsertAt(R, 0)
            cboLinkCA.DataSource = dt
            cboLinkCA.DisplayMember = "CashAccount"
        Catch ex As Exception

        End Try
    End Sub



    Private Sub cboLinkCA_DropDownClosed(sender As Object, e As EventArgs) Handles cboLinkCA.DropDownClosed
        'sp_getCashAccount_UN_CA_Bank
        If cboLinkCA.Text <> "" Then
            Un_CA_Load_Bank()
        Else
            cboLinkBank.DataSource = Nothing
        End If
    End Sub
    Private Sub Un_CA_Load_Bank()
        Me.Cursor = Cursors.WaitCursor
        Try

            Dim dt As DataTable
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("CashAccount") = cboLinkCA.Text

            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_DT("Shop/sp_getCashAccount_UN_CA_Bank", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                'Exit Sub
            End If

            'Dim R As DataRow = dt.NewRow
            'R("Account") = ""
            'dt.Rows.InsertAt(R, 0)

            cboLinkBank.DataSource = dt
            cboLinkBank.DisplayMember = "Account"
        Catch ex As Exception

        End Try
        Me.Cursor = Cursors.Arrow
    End Sub

    Private Sub FrmAddAccount_Load(sender As Object, e As EventArgs) Handles Me.Load
        Un_CA_Load()
    End Sub
End Class