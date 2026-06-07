Imports Newtonsoft.Json.Linq

Public Class FrmRefundCashBank
    Public isReturn As Boolean
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If cboBankName.Text <> "" Then
            isReturn = True
            Me.Close()
        Else
            MsgBox("Select Bank Name!")
        End If
    End Sub
    Private Async Sub CB()
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("LoginCashAccount") = LoginCashAccount
            jsonObject("LoginStore") = LoginStore
            Dim jsonToSend As String = jsonObject.ToString()
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("Shop/sp_getCashAccountCashBankAmount_2", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                CashAccount_Table = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                'Exit Sub
            End If
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub
    Private Sub FrmRefundCashBank_Load(sender As Object, e As EventArgs) Handles Me.Load
        'Dim bTable As DataTable = Get_BankCADataTable(1, LoginCashAccount, False)
        Try
            If CashAccount_Table.Rows.Count = 0 Then
                CB()
            End If
        Catch ex As Exception
            CB()
        End Try

        cboBankName.DataSource = CashAccount_Table
        cboBankName.DisplayMember = "Account"
        Try
            cboBankName.SelectedIndex = 0
        Catch ex As Exception

        End Try

        Me.ControlBox = False
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        isReturn = False
        Me.Close()
    End Sub
End Class