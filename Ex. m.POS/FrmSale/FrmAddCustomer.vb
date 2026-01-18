Imports Newtonsoft.Json.Linq

Public Class FrmAddCustomer
    Public isOpening As Boolean
    Public Sub txtClrs()
        txtAddress.Text = ""
        txtName.Text = ""
        txtPayAmt.Text = ""
        txtPhNo.Text = ""
        txtYaAmt.Text = ""
        AID.Text = ""
        txtRemark.Text = ""
        txtOrgName.Text = ""
        txtLAmt.Text = ""
        cboTown.Text = ""
        cboDivision.Text = ""
    End Sub

    Private Sub uiBtnAdd_Click(sender As Object, e As EventArgs) Handles Button4.Click
        txtName.Text = UnUsedRemove(txtName.Text)
        txtPhNo.Text = UnUsedRemove(txtPhNo.Text)
        txtAddress.Text = UnUsedRemove(txtAddress.Text)
        txtRemark.Text = UnUsedRemove(txtRemark.Text)
        cboTown.Text = UnUsedRemove(cboTown.Text)
        cboDivision.Text = UnUsedRemove(cboDivision.Text)
        'Dim aid_ As Integer = ChangeNumber(AID.Text)

        If txtName.Text <> "" Then
            Dim PAmt As Double = ChangeNumber(txtPayAmt.Text)
            Dim YAmt As Double = ChangeNumber(txtYaAmt.Text)
            Dim SvAmt As Double = 0
            If PAmt > 0 Then
                SvAmt = -1 * PAmt
            Else
                SvAmt = YAmt
            End If
            Dim sqLiteUpdate As String = ""
            Dim M_ As String = ""
            Dim jsonObjectnew As New JObject()
            jsonObjectnew("AID") = AID.Text
            jsonObjectnew("txtName") = txtName.Text
            jsonObjectnew("RegKey") = RegKey
            jsonObjectnew("txtPhNo") = txtPhNo.Text
            jsonObjectnew("txtAddress") = txtAddress.Text
            jsonObjectnew("SvAmt") = SvAmt.ToString
            jsonObjectnew("txtRemark") = txtRemark.Text
            jsonObjectnew("txtLAmt") = txtLAmt.Text
            jsonObjectnew("cboTown") = cboTown.Text
            jsonObjectnew("cboDivision") = cboDivision.Text
            jsonObjectnew("txtOrgName") = txtOrgName.Text
            jsonObjectnew("RegAcNo") = RegAcNo
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/Save_Customer", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    sqLiteUpdate = responseDictnew("sqlite").ToString
                    If AID.Text = "" Then
                        Get_Customer()
                        SendNoti("Customer", "")
                        'Dim cAID As Integer = GetString_to_ID_off("Select AID from TblCProfile Where CName = '" & txtName.Text & "' LIMIT 1")
                        'If cAID = 0 Then
                        '    sqLiteUpdate = sqLiteUpdate & "INSERT INTO  TblCProfile (CName,PhNo,Address,OAmt,limitAmt,Town) values ('" &
                        '    txtName.Text & "','" & txtPhNo.Text & "','" & txtAddress.Text & "','" & SvAmt & "','" &
                        '    ChangeNumber(txtLAmt.Text) & "','" & cboTown.Text & "');"
                        'End If
                    Else
                        If sqLiteUpdate <> "" Then
                            CreateTBL_Off(sqLiteUpdate.Replace("«", ";"))
                            SendNoti("", sqLiteUpdate)
                        End If
                    End If
                End If
                MsgBox(responseDictnew("message").ToString)
                txtName.Enabled = True
                txtClrs()
                Me.Close()
            End If
        End If
    End Sub
    '        If AID.Text = "" Then
    '            Dim ChkName As Integer = GetString_to_ID("Select Top(1) AID From TblCProfile Where CName = N'" & txtName.Text & "' and rKey = '" & RegKey & "'")
    '            If ChkName > 0 Then
    '                MsgBox("နာမည်တူရှိနေပါသည် အခြားအမည်း ထည့်ပါ။")
    '                txtName.Focus()
    '                Exit Sub
    '            End If
    '            New_Old = 1
    '            M_ = M_ & "IF NOT EXISTS (SELECT Top(1) CName FROM TblCProfile" & " WHERE CName = N'" & txtName.Text & "' AND rKey= '" & RegKey &
    '                "') BEGIN INSERT INTO TblCProfile (CName,PhNo,Address,OAmt,rKey,Remark,limitAmt,Town,Division) values (N'"
    '            M_ = M_ & txtName.Text & "',N'" & txtPhNo.Text & "',N'" & txtAddress.Text & "',N'" &
    '                SvAmt & "','" & RegKey & "',N'" & txtRemark.Text & "','" & ChangeNumber(txtLAmt.Text) & "',N'" & cboTown.Text & "',N'" & cboDivision.Text & "') End;"
    '        Else
    '            If txtOrgName.Text <> txtName.Text Then
    '                Dim ChkName As Integer = GetString_to_ID("Select Top(1) AID From TblCProfile Where CName = N'" & txtName.Text & "' and rKey = '" & RegKey & "'")
    '                If ChkName > 0 Then
    '                    MsgBox("နာမည်တူရှိနေပါသည် အခြားအမည်း ထည့်ပါ။")
    '                    txtName.Focus()
    '                    Exit Sub
    '                End If
    '                New_Old = 0
    '                M_ = M_ & "Update TblCProfile Set CName = N'" & txtName.Text & "',PhNo = N'" &
    '                    txtPhNo.Text & "',Address = N'" & txtAddress.Text & "',OAmt = '" & SvAmt &
    '                    "',Remark = N'" & txtRemark.Text & "',limitAmt = '" & ChangeNumber(txtLAmt.Text) &
    '                    "',Town = N'" & cboTown.Text & "',Division = N'" & cboDivision.Text & "' Where AID = '" & AID.Text & "' and rKey = '" & RegKey & "';"

    '                sqLiteUpdate = "Update TblCProfile Set CName = '" & txtName.Text & "',PhNo = '" & txtPhNo.Text & "',Address = '" &
    ' txtAddress.Text & "',OAmt = '" & SvAmt & "',Remark = '" & txtRemark.Text & "',limitAmt = '" & ChangeNumber(txtLAmt.Text) &
    '"',Town = '" & cboTown.Text & "' Where AID = '" & AID.Text & "';"
    '            Else
    '                M_ = M_ & "Update TblCProfile Set PhNo = N'" & txtPhNo.Text & "',Address = N'" &
    '                    txtAddress.Text & "',OAmt = '" & SvAmt & "',Remark = N'" & txtRemark.Text &
    '                    "',limitAmt = '" & ChangeNumber(txtLAmt.Text) & "',Town = N'" & cboTown.Text & "',Division = N'" & cboDivision.Text & "' Where AID = '" & AID.Text &
    '                    "' and rKey = '" & RegKey & "';"

    '                sqLiteUpdate = "Update TblCProfile Set PhNo = '" & txtPhNo.Text & "',Address = '" & txtAddress.Text & "',OAmt = '" & SvAmt &
    '        "',Remark = '" & txtRemark.Text & "',limitAmt = '" & ChangeNumber(txtLAmt.Text) & "',Town = '" & cboTown.Text & "' Where AID = '" & AID.Text & "';"
    '            End If
    '            M_ = M_ & SqLiteUpdateStock("Customer©" & AID.Text, "TblStockUpd")
    '        End If
    '        'If New_Old = 1 Then M_ = M_ & SqLiteUpdateStock("Customer©0", "TblStockUpd")
    '        If CreateTBL(M_) = True Then

    '            If sqLiteUpdate <> "" Then
    '                CreateTBL_Off(sqLiteUpdate)
    '            Else
    '                If AID.Text = "" Then
    '                    Dim sqLiteInsert As String = ""
    '                    Dim cAID As Integer = GetString_to_ID("Select Top(1) AID from TblCProfile Where rKey = '" & RegKey & "' Order By AID DESC")
    '                    If cAID > 0 Then
    '                        sqLiteInsert = "INSERT INTO  TblCProfile (AID,CName,PhNo,Address,OAmt,limitAmt,Town) values ('" & cAID & " ','" &
    '                        txtName.Text & "','" & txtPhNo.Text & "','" & txtAddress.Text & "','" & SvAmt & "','" &
    '                        ChangeNumber(txtLAmt.Text) & "','" & cboTown.Text & "');"
    '                    End If
    '                    If sqLiteInsert <> "" Then
    '                        CreateTBL_Off(sqLiteInsert)
    '                        Dim oth_ As String = SqLiteUpdateStock("Customer©" & cAID & "©" & sqLiteInsert, "TblStockUpd")
    '                        If oth_ <> "" Then CreateTBL(oth_)
    '                    End If
    '                End If
    '            End If

    '            txtName.Enabled = True
    '            txtClrs()
    '            Me.Close()
    '        End If


    Private Sub FrmAddCustomer_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        'If SrvCloud = "c" Then Get_Customer()
        'AllLoadCust()
    End Sub

    Private Sub FrmAddCustomer_Load(sender As Object, e As EventArgs) Handles Me.Load
        txtName.Enabled = True

        'If isOpening Then
        '    Label1.Location = New Point(5, 380)
        '    txtLAmt.Location = New Point(153, 377)
        '    Button4.Location = New Point(283, 430)
        '    Me.Height = 511
        'Else

        '    Label1.Location = New Point(5, 311)
        '    txtLAmt.Location = New Point(153, 305)

        '    GroupBox1.Height = 342
        '    Button4.Location = New Point(283, 354)
        '    Me.Height = 432
        'End If
    End Sub

    Private Sub cboDivision_TextChanged(sender As Object, e As EventArgs) Handles cboDivision.TextChanged
        Try
            If cboDivision.Text <> "" Then
                LoadComboxAID_off(cboTown, "Select  name From tbltownship where dvi_name = '" & cboDivision.Text & "'")
            End If
        Catch ex As Exception
            MsgBox("Message: " & ex.Message)
        End Try
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        Me.Close()
    End Sub
End Class