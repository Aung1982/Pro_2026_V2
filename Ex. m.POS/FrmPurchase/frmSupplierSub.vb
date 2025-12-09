Imports Newtonsoft.Json.Linq

Public Class frmSupplierSub
    'Private New_Old As Integer
    Public Sub txtClrs()
        txtAddress.Text = ""
        txtName.Text = ""
        txtOAmt.Text = ""
        txtOYaAmt.Text = ""
        txtPhNo.Text = ""
        cboDivision.Text = ""
        cboTown.Text = ""
        txtOAmtF.Text = ""
        txtOYaAmtF.Text = ""
        AID.Text = ""
        txtRemark.Text = ""
        txtOrgName.Text = ""
        ChkConsig.Checked = False
    End Sub

    Private Sub uiBtnAdd_Click(sender As Object, e As EventArgs) Handles Button1.Click
        txtName.Text = UnUsedRemove(txtName.Text)
        txtPhNo.Text = UnUsedRemove(txtPhNo.Text)
        txtAddress.Text = UnUsedRemove(txtAddress.Text)
        txtRemark.Text = UnUsedRemove(txtRemark.Text)
        cboTown.Text = UnUsedRemove(cboTown.Text)
        cboDivision.Text = UnUsedRemove(cboDivision.Text)
        Dim aid_ As Integer = ChangeNumber(AID.Text)
        Dim isConsig As Integer = 0
        If is_Consigment = True And ChkConsig.Checked = True Then
            isConsig = 1
        End If
        If txtName.Text <> "" Then
            Dim OpPayAmt As Double = ChangeNumber(txtOAmt.Text)
            Dim OpPayAmt_f As Double = ChangeNumber(txtOAmtF.Text)

            Dim OpYaAmt As Double = ChangeNumber(txtOYaAmt.Text)
            Dim OpYaAmt_f As Double = ChangeNumber(txtOYaAmtF.Text)

            Dim SvAmt As Double = 0
            If OpPayAmt > 0 Then
                SvAmt = OpPayAmt
            Else
                SvAmt = -1 * OpYaAmt
            End If

            Dim SvAmtF As Double = 0
            If OpPayAmt_f > 0 Then
                SvAmtF = OpPayAmt_f
            Else
                SvAmtF = -1 * OpYaAmt_f
            End If

            Dim M_ As String = ""
            Dim sqLiteUpdate As String = ""

            Dim jsonObjectnew As New JObject()
            jsonObjectnew("AID") = aid_

            jsonObjectnew("txtName") = txtName.Text
            jsonObjectnew("RegKey") = RegKey
            jsonObjectnew("txtPhNo") = txtPhNo.Text
            jsonObjectnew("txtAddress") = txtAddress.Text
            jsonObjectnew("txtOrgName") = txtOrgName.Text
            jsonObjectnew("RegAcNo") = RegAcNo
            jsonObjectnew("txtTown") = cboTown.Text
            jsonObjectnew("txtRemark") = txtRemark.Text
            jsonObjectnew("isConsig") = isConsig.ToString
            jsonObjectnew("PAmt") = SvAmt.ToString
            jsonObjectnew("YAmt") = SvAmtF.ToString
            jsonObjectnew("cboDivision") = cboDivision.Text
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/Add_SupplierSub", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    sqLiteUpdate = responseDictnew("sqlite").ToString
                    If aid_ = 0 Then
                        Get_SupplierCloudToOff()
                        SendNoti("Supplier", "")
                        'Dim cAID As Integer = GetString_to_ID_off("Select  AID from TblSProfile Where SName = '" & txtName.Text & "' LIMIT 1")
                        'If cAID = 0 Then
                        '    sqLiteUpdate = sqLiteUpdate & "INSERT INTO  TblSProfile (SName,PhNo,Address,Town,Division,isConsign) values ('" &
                        '    txtName.Text & "','" & txtPhNo.Text & "','" & txtAddress.Text & "','" & cboTown.Text & "','" &
                        '     cboDivision.Text & "','" & isConsig & "');"
                        'End If
                    Else
                        If sqLiteUpdate <> "" Then
                            CreateTBL_Off(sqLiteUpdate.Replace("«", ";"))
                            SendNoti("", sqLiteUpdate)
                        End If
                    End If

                End If
                MsgBox(responseDictnew("message").ToString)
                Me.Close()
                txtClrs()
            End If
        End If
    End Sub

    'If AID.Text = "" Then
    '    Dim ChkName As Integer = GetString_to_ID("Select Top(1) AID From TblSProfile Where SName = N'" & txtName.Text &
    '                                             "' and rKey = '" & RegKey & "'")
    '    If ChkName > 0 Then
    '        MsgBox("နာမည်တူရှိနေပါသည် အခြားအမည်း ထည့်ပါ။")
    '        txtName.Focus()
    '        Exit Sub
    '    End If

    '    'New_Old = 1
    '    M_ = M_ & "IF NOT EXISTS (SELECT Top(1) SName FROM TblSProfile" &
    '    " WHERE SName = N'" & txtName.Text & "' AND rKey= '" & RegKey & "') BEGIN INSERT INTO TblSProfile " &
    '        "(SName,PhNo,Address,OAmt,FAmt,rKey,Remark,Town,isConsign,Division) values (N'" &
    '    txtName.Text & "',N'" & txtPhNo.Text & "',N'" & txtAddress.Text & "',N'" & PAmt & "','" & YAmt & "','" &
    '        RegKey & "',N'" & txtRemark.Text & "',N'" & cboTown.Text & "','" & isConsig & "',N'" & cboDivision.Text & "') End;"
    '    'Dim sLite As String = "INSERT INTO TblSProfile " 'ထပ်ရေးရန်
    'Else
    '    If txtOrgName.Text <> txtName.Text Then
    '        Dim ChkName As Integer = GetString_to_ID("Select Top(1) AID From TblSProfile Where SName = N'" & txtName.Text &
    '                                                 "' and rKey = '" & RegKey & "'")
    '        If ChkName > 0 Then
    '            MsgBox("နာမည်တူရှိနေပါသည် အခြားအမည်း ထည့်ပါ။")
    '            txtName.Focus()
    '            Exit Sub
    '        End If
    '        M_ = M_ & "Update TblSProfile Set SName = N'" & txtName.Text & "',PhNo = N'" & txtPhNo.Text & "',Address = N'" &
    '            txtAddress.Text & "',OAmt = '" & PAmt & "',FAmt = '" & YAmt & "',Remark = N'" & txtRemark.Text &
    '            "',Town = N'" & cboTown.Text & "',Division = N'" & cboDivision.Text & "',isConsign = '" & isConsig & "' Where AID = '" & AID.Text & "' and rKey = '" & RegKey & "';"

    '        sqLiteUpdate = "Update TblSProfile Set SName = '" & txtName.Text & "',PhNo = '" & txtPhNo.Text & "',Address = '" &
    '       txtAddress.Text & "',isConsign = '" & isConsig & "' Where AID = '" & AID.Text & "';"
    '    Else
    '        M_ = M_ & "Update TblSProfile Set PhNo = N'" & txtPhNo.Text & "',Address = N'" & txtAddress.Text & "',OAmt = '" &
    '            PAmt & "',FAmt = '" & YAmt & "',Remark = N'" & txtRemark.Text & "',Town = N'" & cboTown.Text &
    '            "',Division = '" & cboDivision.Text & "',isConsign = '" & isConsig & "' Where AID = '" & AID.Text & "' and rKey = '" &
    '            RegKey & "';"

    '        sqLiteUpdate = "Update TblSProfile Set PhNo = '" & txtPhNo.Text & "',Address = '" & txtAddress.Text &
    '            "',isConsign = '" & isConsig & "' Where AID = '" & AID.Text & "';"
    '    End If
    '    'New_Old = 0
    '    'M_ = M_ & SqLiteUpdateStock("Supplier©" & AID.Text, "TblStockUpd")
    'End If

    'If sqLiteUpdate <> "" Then
    '    M_ = M_ & SqLiteUpdateStock("Supplier©" & sqLiteUpdate, "TblStockUpd")
    'End If
    'If CreateTBL(M_) = True Then

    '    If sqLiteUpdate <> "" Then
    '        CreateTBL_Off(sqLiteUpdate)
    '    Else
    '        If AID.Text = "" Then
    '            Dim sqLiteInsert As String = ""
    '            Dim cAID As Integer = GetString_to_ID("Select Top(1) AID from TblSProfile Where rKey = '" & RegKey & "' Order By AID DESC")
    '            If cAID > 0 Then
    '                sqLiteInsert = "INSERT INTO TblSProfile (AID,SName,PhNo,Address,isConsign) values ('" & cAID & "','" &
    '            txtName.Text & "','" & txtPhNo.Text & "','" & txtAddress.Text & "','" & isConsig & "');"
    '            End If
    '            If sqLiteInsert <> "" Then
    '                CreateTBL_Off(sqLiteInsert)
    '                Dim oth_ As String = SqLiteUpdateStock("Supplier©" & cAID & "©" & sqLiteInsert, "TblStockUpd")
    '                If oth_ <> "" Then CreateTBL(oth_)
    '            End If
    '        End If
    '    End If

    '    txtName.Enabled = True
    '    'New_Old = 0
    '    txtClrs()
    '    Me.Close()
    'End If


    Private Sub FrmAddSupplier_Load(sender As Object, e As EventArgs) Handles Me.Load
        txtName.Enabled = True
        txtName.Focus()
        lblCurSymbol.Text = Std_Currency
        lblCurSymbol2.Text = Std_Currency

        If is_Consigment = True And Std_Currency <> "" Then
            'ChkConsig.Location = New Point(136, 313)

            'Me.Height = 436
            'GroupBox1.Height = 349
            'Button1.Location = New Point(267, 360)
            ChkConsig.Visible = True

            lblCurSymbol.Visible = True
            lblCurSymbol2.Visible = True
            'txtOAmtF.Visible = True
            txtOYaAmtF.Visible = True
            Label5.Visible = True

        ElseIf is_Consigment = False And Std_Currency <> "" Then
            ChkConsig.Visible = False

            lblCurSymbol.Visible = True
            lblCurSymbol2.Visible = True
            txtOAmtF.Visible = True
            txtOYaAmtF.Visible = True
            'Label5.Visible = True

            'Me.Height = 400
            'GroupBox1.Height = 312
            'Button1.Location = New Point(267, 324)

        ElseIf is_Consigment = True And Std_Currency = "" Then
            ChkConsig.Visible = True
            'ChkConsig.Location = New Point(136, 276)

            lblCurSymbol.Visible = False
            lblCurSymbol2.Visible = False
            txtOAmtF.Visible = False
            txtOYaAmtF.Visible = False
            'Label5.Visible = False

            'Me.Height = 400
            'GroupBox1.Height = 312
            'Button1.Location = New Point(267, 324)

        ElseIf is_Consigment = False And Std_Currency = "" Then
            ChkConsig.Visible = False

            lblCurSymbol.Visible = False
            lblCurSymbol2.Visible = False
            txtOAmtF.Visible = False
            txtOYaAmtF.Visible = False
            'Label5.Visible = False

            'Me.Height = 362
            'GroupBox1.Height = 276
            'Button1.Location = New Point(267, 288)
        End If
    End Sub

    Private Sub FrmAddSupplier_Closed(sender As Object, e As EventArgs) Handles Me.Closed

    End Sub
    Private Sub cboDivision_TextChanged(sender As Object, e As EventArgs) Handles cboDivision.TextChanged
        Try
            If cboDivision.Text <> "" Then
                LoadComboxAID_off(cboTown, "Select  name From tbltownship where dvi_name = '" & cboDivision.Text & "' ")
            End If
        Catch ex As Exception
            MsgBox("Message: " & ex.Message)
        End Try
    End Sub

End Class