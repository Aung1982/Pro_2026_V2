Public Class FrmChangeAccPwd
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If txtAcName.Text = "" Then
            MsgBox("Fill user name!")
            Exit Sub
        End If
        If txtOldPwd.Text = "" Or txtNewPwd.Text = "" Then
            MsgBox("Fill Password!")
            Exit Sub
        End If

        Dim ChkOld As Integer = GetString_to_ID("Select Top(1) AID From TblAccount Where UserName = N'" & txtAcName.Text & "' and Pwd = N'" & txtOldPwd.Text & "' and rKey = '" & RegKey & "'")
        If ChkOld > 0 Then
            Dim M_ As String = "Update TblAccount Set Pwd = N'" & txtNewPwd.Text & "' Where AID = '" & ChkOld & "' and rKey = '" & RegKey & "';"
            M_ = M_ & "INSERT INTO TblLog (Action,Usr,rKey,Remark) values (N'Acc password change',N'" & txtAcName.Text & "','" & RegKey & "',N'New Password: " & txtNewPwd.Text & "' );"
            If CreateTBL(M_) = True Then
                MsgBox("Update Complete!")
                Me.Close()
            Else
                MsgBox("Update fail!")
            End If
        Else
            MsgBox("Wrong old password!")
        End If
    End Sub

    Private Sub FrmChangeAccPwd_Load(sender As Object, e As EventArgs) Handles Me.Load
        txtAcName.Text = ""
        txtNewPwd.Text = ""
        txtOldPwd.Text = ""
    End Sub
End Class