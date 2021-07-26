Public Class FrmServicesAdd
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If txtName.Text = "" Then
            MsgBox("Fill Data!")
            Exit Sub
        End If
        Dim M_ As String = ""
        If AID.Text = "" Then
            M_ = M_ & "IF NOT EXISTS (SELECT Top(1) SName FROM TblServices"
            M_ = M_ & " WHERE SName = N'" & txtName.Text & "' AND rKey= '" & RegKey & "') BEGIN INSERT INTO TblServices (SName,Price,UName,rKey) values (N'"
            M_ = M_ & txtName.Text & "','" & ChangeNumber(txtPrice.Text) & "',N'" & cboUnit.Text & "','" & RegKey & "') End;"
        Else
            M_ = "Update TblServices Set SName = N'" & txtName.Text & "',Price = '" & ChangeNumber(txtPrice.Text) & "',UName = N'" & cboUnit.Text & "' Where AID = '" & AID.Text & "' and rKey = '" & RegKey & "';"
        End If
        If CreateTBL(M_) = True Then
            txtName.Text = ""
            txtPrice.Text = "0"
            cboUnit.Text = ""
            Dim Rnt As String = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,SName As gName,Price,UName,AID,rKey From TblServices Where rKey = '" & RegKey & "'"
            FrmSpEdit.ReportSellByDate(Rnt, "Service")
            If AID.Text <> "" Then
                Me.Close()
            End If
        End If
    End Sub
End Class