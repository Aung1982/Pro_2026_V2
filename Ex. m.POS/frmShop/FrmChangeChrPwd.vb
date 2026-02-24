Imports Newtonsoft.Json.Linq

Public Class FrmChangeChrPwd
    Public UsrName_ As String
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If txtOldPwd.Text = "" Or txtNewPwd.Text = "" Then
            MsgBox("Fill Password!")
            Exit Sub
        End If
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("UsrName_") = UsrName_.ToString
        jsonObjectnew("txtOldPwd") = txtOldPwd.Text
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("txtNewPwd") = txtNewPwd.Text
        jsonObjectnew("RegAcNo") = RegAcNo
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Shop/ChangeChrPwd", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then Me.Close()
            MsgBox(responseDictnew("message").ToString)
        End If
    End Sub

    Private Sub FrmChangeAccPwd_Load(sender As Object, e As EventArgs) Handles Me.Load
        txtNewPwd.Text = ""
        txtOldPwd.Text = ""
    End Sub
End Class