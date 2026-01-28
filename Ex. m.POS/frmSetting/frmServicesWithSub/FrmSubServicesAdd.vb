
Imports Newtonsoft.Json.Linq

    Public Class FrmSubServicesAdd
        Public OldAccount As String
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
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
        Dim Srv_AID As Integer = ChangeNumber(FrmServicesSetting.Srv_AID)
        Dim orderListnew As New List(Of Dictionary(Of String, String))()
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("Srv_AID") = Srv_AID.ToString
        jsonObjectnew("AID") = AID.Text
        jsonObjectnew("SubSrvName") = txtSubSrvName.Text
        jsonObjectnew("Amount") = ChangeNumber(txtAmount.Text).ToString
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("OldAccount") = OldAccount
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/Save_SubServiceName", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                txtAmount.Text = ""
                AID.Text = ""
                OldAccount = ""
                FrmServicesSetting.isActionService = True
                FrmServicesSetting.LoadSubServices(Srv_AID)
                Me.Close()
            End If
            MsgBox(responseDictnew("message").ToString)
        End If
    End Sub

    Private Sub txtAccount_KeyDown(sender As Object, e As KeyEventArgs) Handles txtAmount.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Save()
        End Select
    End Sub


End Class