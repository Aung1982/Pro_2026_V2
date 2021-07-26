Public Class frmSupplierSub
    Public Sub txtClrs()
        txtAddress.Text = ""
        txtName.Text = ""
        txtOAmt.Text = ""
        txtPhNo.Text = ""
        txtOAmtF.Text = ""
        AID.Text = ""
    End Sub

    Private Sub uiBtnAdd_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If txtName.Text <> "" Then

            Dim PAmt As Double = ChangeNumber(txtOAmt.Text)
            Dim YAmt As Double = ChangeNumber(txtOAmtF.Text)
            Dim M_ As String = ""

            If AID.Text = "" Then
                Dim ChkName As Integer = GetString_to_ID("Select Top(1) AID From TblSProfile Where SName = N'" & txtName.Text & "' and rKey = '" & RegKey & "'")
                If ChkName > 0 Then
                    MsgBox("နာမည်တူရှိနေပါသည် အခြားအမည်း ထည့်ပါ။")
                    txtName.Focus()
                    Exit Sub
                End If
                M_ = M_ & "IF NOT EXISTS (SELECT Top(1) SName FROM TblSProfile"
                M_ = M_ & " WHERE SName = N'" & txtName.Text & "' AND rKey= '" & RegKey & "') BEGIN INSERT INTO TblSProfile (SName,PhNo,Address,OAmt,FAmt,rKey) values (N'"
                M_ = M_ & txtName.Text & "',N'" & txtPhNo.Text & "',N'" & txtAddress.Text & "',N'" & PAmt & "','" & YAmt & "','" & RegKey & "') End;"
            Else
                M_ = M_ & "Update TblSProfile Set PhNo = N'" & txtPhNo.Text & "',Address = N'" & txtAddress.Text & "',OAmt = '" & PAmt & "',FAmt = '" & YAmt & "' Where AID = '" & AID.Text & "' and rKey = '" & RegKey & "';"
            End If

            'M_ = M_ & "INSERT INTO TblSProfile (SName,PhNo,Address,OAmt,FAmt,rKey) values ('"
            'M_ = M_ & txtName.Text & "',N'" & txtPhNo.Text & "',N'" & txtAddress.Text & "',N'" & PAmt & "','" & YAmt & "','" & RegKey & "');"
            If CreateTBL(M_) = True Then
                txtName.Enabled = True
                Get_Supllier()
                txtClrs()
                Me.Close()
            End If
        End If
    End Sub

    Private Sub FrmAddSupplier_Load(sender As Object, e As EventArgs) Handles Me.Load
        txtName.Focus()
        lblCurSymbol.Text = Std_Currency

        If Std_Currency <> "" Then
            lblCurSymbol.Visible = True
            txtOAmtF.Visible = True
            Label5.Visible = True
            GroupBox1.Height = 171
            Me.Height = 257
            Button1.Location = New Point(253, 182)
        Else
            lblCurSymbol.Visible = False
            txtOAmtF.Visible = False
            Label5.Visible = False
            GroupBox1.Height = 137
            Me.Height = 222
            Button1.Location = New Point(253, 150)
        End If
        End Sub

        Private Sub FrmAddSupplier_Closed(sender As Object, e As EventArgs) Handles Me.Closed
            Get_Supllier()
        End Sub
    End Class