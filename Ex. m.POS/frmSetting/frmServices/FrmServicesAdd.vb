Public Class FrmServicesAdd
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        txtName.Text = txtName.Text.Trim
        txtName.Text = txtName.Text.Replace(vbCrLf, " ")
        txtName.Text = txtName.Text.Replace("'", "")
        txtName.Text = txtName.Text.Replace("""", "")

        cboUnit.Text = cboUnit.Text.Trim
        cboUnit.Text = cboUnit.Text.Replace(vbCrLf, " ")
        cboUnit.Text = cboUnit.Text.Replace("'", "")
        cboUnit.Text = cboUnit.Text.Replace("""", "")
        If txtName.Text = "" Then
            MsgBox("Fill Data!")
            Exit Sub
        End If
        Dim M_ As String = ""
        Dim M_Lite As String = ""
        If AID.Text = "" Then
            M_ = M_ & "IF NOT EXISTS (SELECT Top(1) SName FROM TblServices"
            M_ = M_ & " WHERE SName = N'" & txtName.Text & "' AND rKey= '" & RegKey & "') BEGIN INSERT INTO TblServices (SName,Price,UName,rKey) values (N'"
            M_ = M_ & txtName.Text & "','" & ChangeNumber(txtPrice.Text) & "',N'" & cboUnit.Text & "','" & RegKey & "') End;"
        Else
            M_ = "Update TblServices Set SName = N'" & txtName.Text & "',Price = '" & ChangeNumber(txtPrice.Text) & "',UName = N'" & cboUnit.Text & "' Where AID = '" & AID.Text & "' and rKey = '" & RegKey & "';"
        End If
        If txtOName.Text = "" Then
            M_Lite = "INSERT INTO TblServices (SName,Price,UName) values ('"
            M_Lite = M_Lite & txtName.Text & "','" & ChangeNumber(txtPrice.Text) & "','" & cboUnit.Text & "');"
        Else
            Dim Std As String = GetID_to_String_off("SELECT SName FROM TblServices  WHERE SName = '" & txtOName.Text & "' LIMIT 1")
            M_Lite = "Update TblServices Set SName = '" & txtName.Text & "',Price = '" & ChangeNumber(txtPrice.Text) & "',UName = '" & cboUnit.Text & "' Where SName = '" & Std & "';"
        End If
        If Intr_Condi = True Then M_ = M_ & SqLiteUpdateStock(M_Lite, "TblStockUpd")
        If CreateTBL(M_) = True Then
            If SrvCloud = "c" Then CreateTBL_Off(M_Lite)
            txtName.Text = ""
            txtPrice.Text = "0"
            cboUnit.Text = ""
            txtOName.Text = ""
            'Dim Rnt As String = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,SName As gName,Price,UName,AID,rKey From TblServices Where rKey = '" & RegKey & "'"
            frmServices.loadDGV() 'Rnt, "Service")
            If AID.Text <> "" Then
                Me.Close()
            End If
        End If
    End Sub
End Class