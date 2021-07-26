Public Class FrmAddCustomer
    Public Sub txtClrs()
        txtAddress.Text = ""
        txtName.Text = ""
        txtPayAmt.Text = ""
        txtPhNo.Text = ""
        txtYaAmt.Text = ""
        AID.Text = ""
    End Sub
    ' TblSProfile AID, SName, PhNo, Address, OAmt, rKey
    Private Sub uiBtnAdd_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If txtName.Text <> "" Then
            Dim PAmt As Double = ChangeNumber(txtPayAmt.Text)
            Dim YAmt As Double = ChangeNumber(txtYaAmt.Text)
            Dim SvAmt As Double = 0
            If PAmt > 0 Then
                SvAmt = -1 * PAmt
            Else
                SvAmt = YAmt
            End If
            Dim M_ As String = ""
            If AID.Text = "" Then
                Dim ChkName As Integer = GetString_to_ID("Select Top(1) AID From TblCProfile Where CName = N'" & txtName.Text & "' and rKey = '" & RegKey & "'")
                If ChkName > 0 Then
                    MsgBox("နာမည်တူရှိနေပါသည် အခြားအမည်း ထည့်ပါ။")
                    txtName.Focus()
                    Exit Sub
                End If
                M_ = M_ & "IF NOT EXISTS (SELECT Top(1) CName FROM TblCProfile"
                M_ = M_ & " WHERE CName = N'" & txtName.Text & "' AND rKey= '" & RegKey & "') BEGIN INSERT INTO TblCProfile (CName,PhNo,Address,OAmt,rKey) values (N'"
                M_ = M_ & txtName.Text & "',N'" & txtPhNo.Text & "',N'" & txtAddress.Text & "',N'" & SvAmt & "','" & RegKey & "') End;"
            Else
                M_ = M_ & "Update TblCProfile Set PhNo = N'" & txtPhNo.Text & "',Address = N'" & txtAddress.Text & "',OAmt = '" & SvAmt & "' Where AID = '" & AID.Text & "' and rKey = '" & RegKey & "';"
            End If
            If CreateTBL(M_) = True Then
                txtName.Enabled = True
                txtClrs()
                Me.Close()
            End If
        End If
    End Sub

    Private Sub FrmAddCustomer_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        Get_Customer()
        AllLoadCust()
    End Sub

End Class