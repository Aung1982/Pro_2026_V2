Public Class FrmNewUserAcc
    Dim UC_UsrAcc As UCSet_USrAcc = New UCSet_USrAcc
    Private Sub Button16_Click(sender As Object, e As EventArgs) Handles Button16.Click
        If txtName.Text = "" Or txtPwd.Text = "" Then
            MsgBox("Fill Data!")
            Exit Sub
        End If
        '   Dim Sq_ As String = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,AID,UserName,Pwd,ExpDate,LoginType,Mac,LogInStd,rKey from TblAccount As S Where rKey = '" & RegKey & "' Order By AID"
        Dim M_ As String = ""
        If AID.Text = "" Then
            M_ = M_ & "IF NOT EXISTS (SELECT Top(1) UserName FROM TblAccount"
            M_ = M_ & " WHERE UserName = N'" & txtName.Text & "') BEGIN INSERT INTO TblAccount (UserName,Pwd,LoginType,Mac,LogInStd,rKey) values (N'"
            M_ = M_ & txtName.Text & "',N'" & txtPwd.Text & "','PC','','0','" & RegKey & "') End;"
        Else
            M_ = "Update TblAccount Set UserName = N'" & txtName.Text & "',Pwd = N'" & txtPwd.Text & "' Where AID = '" & AID.Text & "';"
        End If

        If CreateTBL(M_) = True Then
            txtName.Text = ""
            txtPwd.Text = ""
            AID.Text = ""
            UC_UsrAcc.ReportSellByDate()
            If AID.Text <> "" Then
                Me.Close()
            End If
        End If
    End Sub
End Class