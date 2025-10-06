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

        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Shop/ChangeChrPwd", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then Me.Close()

            MsgBox(responseDictnew("message").ToString)
        End If
        'Dim Sq_ As String = "Select AID  from TblLogin Where UserName = '" & UsrName_ & "'  and PWD = '" & txtOldPwd.Text & "' and rKey = '" & RegKey & "'"
        'Dim ChkOld As Integer = GetString_to_ID(Sq_)
        'If ChkOld > 0 Then
        '    Dim M_ As String = "Update TblLogin Set PWD = N'" & txtNewPwd.Text & "' Where AID = '" & ChkOld & "' and rKey = '" & RegKey & "';"
        '    M_ = M_ & "INSERT INTO TblLog (Action,Usr,rKey,Remark) values (N'Shop Password change',N'" & UsrName_ & "','" & RegKey & "',N'New Password: " & txtNewPwd.Text & "' );"
        '    If CreateTBL(M_) = True Then
        '        MsgBox("Update Complete!")
        '        Me.Close()
        '    Else
        '        MsgBox("Update fail!")
        '    End If
        'Else
        '    MsgBox("Wrong old password!")
        'End If

    End Sub


    Private Sub FrmChangeAccPwd_Load(sender As Object, e As EventArgs) Handles Me.Load
        txtNewPwd.Text = ""
        txtOldPwd.Text = ""
    End Sub
End Class