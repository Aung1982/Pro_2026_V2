Imports Newtonsoft.Json.Linq

Public Class FrmTitleExpenseAddSub
        Public OldAccount As String
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Save()
    End Sub
    Private Sub Save()
        txtSrvName.Text = UnUsedRemove(txtSrvName.Text)
        If txtSrvName.Text = "" Then
            MsgBox("Empty Service Name!")
            Exit Sub
        End If
        If txtSubSrvName.Text = "" Then
            MsgBox("Empty SubService Name!")
            Exit Sub
        End If
        If AID.Text <> "" And OldAccount = "" Then
            MsgBox("Invalid Account!")
            Exit Sub
        End If
        Dim Srv_AID As Integer = ChangeNumber(FrmTitleExpense.Srv_AID)
        Dim orderListnew As New List(Of Dictionary(Of String, String))()
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("tAID") = Srv_AID.ToString
        jsonObjectnew("AID") = AID.Text
        jsonObjectnew("SubName") = txtSubSrvName.Text
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("OldAccount") = OldAccount
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/ExpenSubTitle_Add", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                AID.Text = ""
                OldAccount = ""
                FrmTitleExpense.isActionService = True
                FrmTitleExpense.LoadSubServices(Srv_AID)
                Me.Close()
            End If
            MsgBox(responseDictnew("message").ToString)
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub
End Class