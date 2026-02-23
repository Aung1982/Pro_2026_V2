Imports System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar
Imports Newtonsoft.Json.Linq

Public Class FrmOpeningProfile
    Private Sub cboDivision_TextChanged(sender As Object, e As EventArgs) Handles cboDivision.TextChanged
        Try
            If cboDivision.Text <> "" Then
                LoadComboxAID_off(cboTown, "Select  name From tbltownship where dvi_name = '" & cboDivision.Text & "'")
            End If
        Catch ex As Exception
            MsgBox("Message: " & ex.Message)
        End Try
    End Sub

    Private Sub cboProfile_TextChanged(sender As Object, e As EventArgs) Handles cboProfile.TextChanged
        lblLimit.Visible = False
        txtLAmt.Visible = False
        pnlSCOpening.Visible = False
        ChkConsig.Visible = False
        Select Case cboProfile.Text
            Case "Customer"
                lblLimit.Visible = True
                txtLAmt.Visible = True
            Case "Supplier"
                'If Std_Currency <> "" Then pnlSCOpening.Visible = True
                ChkConsig.Visible = True
        End Select
    End Sub
    Public Sub txtClrs()
        txtAddress.Text = ""
        txtName.Text = ""
        txtPhNo.Text = ""
        AID.Text = ""
        txtRemark.Text = ""
        txtOrgName.Text = ""
        txtLAmt.Text = ""
        cboTown.Text = ""
        cboDivision.Text = ""
        ChkConsig.Checked = False
        txtOAmtF.Text = ""
        txtOYaAmtF.Text = ""
        lblCurSymbol.Text = Std_Currency
        lblCurSymbol2.Text = Std_Currency
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If cboProfile.Text = "" Then
            MsgBox("Select profile!")
            Exit Sub
        End If
        Select Case cboProfile.Text
            Case "Customer"
                Customer()
            Case "Supplier"
                Supplier()
            Case "Delivery"
                Delivery()
            Case "Other"
                Other("Other")
            Case "ဝန်ထမ်း"
                Other("Staff")
            Case "Bank"
                Other("Bank")
            Case "ပေးရန်ရှိအသုံးစားရိတ်"
                Other("PaYanShiExpense")
                ''PaYanShiExpense' 
            Case "ရရန်ရှိဝင်ငွေ"
                Other("YaYanShiIncome")
                ''YaYanShiIncome' 
        End Select
    End Sub
    Private Sub Customer()
        txtName.Text = UnUsedRemove(txtName.Text)
        txtPhNo.Text = UnUsedRemove(txtPhNo.Text)
        txtAddress.Text = UnUsedRemove(txtAddress.Text)
        txtRemark.Text = UnUsedRemove(txtRemark.Text)
        cboTown.Text = UnUsedRemove(cboTown.Text)
        cboDivision.Text = UnUsedRemove(cboDivision.Text)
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
            jsonObjectnew("isOpening") = "1"
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/Save_Customer", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    sqLiteUpdate = responseDictnew("sqlite").ToString
                    If AID.Text = "" Then
                        'Get_Customer()
                        'SendNoti("Customer", "")
                    Else
                        If sqLiteUpdate <> "" Then
                            CreateTBL_Off(sqLiteUpdate.Replace("«", ";"))
                            SendNoti("", sqLiteUpdate)
                        End If
                    End If
                End If
                MsgBox(responseDictnew("message").ToString)
                Dim aid_ As Integer = ChangeNumber(AID.Text)
                If aid_ > 0 Then
                    Me.Close()
                Else
                    txtClrs()
                End If
            End If
        End If
    End Sub
    Private Sub Supplier()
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
            Dim OpPayAmt As Double = ChangeNumber(txtPayAmt.Text)
            Dim OpPayAmt_f As Double = ChangeNumber(txtOAmtF.Text)

            Dim OpYaAmt As Double = ChangeNumber(txtYaAmt.Text)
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
            jsonObjectnew("isOpening") = "1"
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/Add_SupplierSub", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    sqLiteUpdate = responseDictnew("sqlite").ToString
                    If aid_ = 0 Then
                        'Get_SupplierCloudToOff()
                        'SendNoti("Supplier", "")
                    Else
                        If sqLiteUpdate <> "" Then
                            CreateTBL_Off(sqLiteUpdate.Replace("«", ";"))
                            SendNoti("", sqLiteUpdate)
                        End If
                    End If
                End If
                MsgBox(responseDictnew("message").ToString)
                Dim id_ As Integer = ChangeNumber(AID.Text)
                If id_ > 0 Then
                    Me.Close()
                Else
                    txtClrs()
                End If
            End If
        End If
    End Sub
    Private Sub Delivery()
        Dim PAmt As Double = ChangeNumber(txtPayAmt.Text)
        Dim YAmt As Double = ChangeNumber(txtYaAmt.Text)
        Dim SvAmt As Double = 0
        If PAmt > 0 Then
            SvAmt = -1 * PAmt
        Else
            SvAmt = YAmt
        End If
        txtName.Text = UnUsedRemove(txtName.Text)
        txtPhNo.Text = UnUsedRemove(txtPhNo.Text)
        txtAddress.Text = UnUsedRemove(txtAddress.Text)
        cboTown.Text = UnUsedRemove(cboTown.Text)
        cboDivision.Text = UnUsedRemove(cboDivision.Text)
        txtRemark.Text = UnUsedRemove(txtRemark.Text)
        Dim sqLiteUpdate As String = ""
        If txtName.Text <> "" Then
            Dim jsonObjectnew As New JObject()
            jsonObjectnew("AID") = AID.Text
            jsonObjectnew("txtName") = txtName.Text
            jsonObjectnew("RegKey") = RegKey
            jsonObjectnew("txtPhNo") = txtPhNo.Text
            jsonObjectnew("txtAddress") = txtAddress.Text
            jsonObjectnew("bAmt") = SvAmt.ToString
            jsonObjectnew("txtOrgName") = txtOrgName.Text
            jsonObjectnew("RegAcNo") = RegAcNo
            jsonObjectnew("txtTown") = cboTown.Text
            jsonObjectnew("isOpening") = "1"
            jsonObjectnew("cboDivision") = cboDivision.Text
            jsonObjectnew("txtRemark") = txtRemark.Text
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/Deli_Add", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    sqLiteUpdate = responseDictnew("sqlite").ToString
                    If AID.Text = "" Then
                        'Get_Deli()
                        'SendNoti("Deli", "")
                    Else
                        If sqLiteUpdate <> "" Then
                            CreateTBL_Off(sqLiteUpdate.Replace("«", ";"))
                            SendNoti("", sqLiteUpdate)
                        End If
                    End If
                    FrmDeli.LoadDeli()
                End If
                MsgBox(responseDictnew("message").ToString)
                Dim aid_ As Integer = ChangeNumber(AID.Text)
                If aid_ > 0 Then
                    Me.Close()
                Else
                    txtClrs()
                End If
            End If
        End If
    End Sub
    Private Sub Other(ByVal t As String)
        txtName.Text = UnUsedRemove(txtName.Text)
        txtPhNo.Text = UnUsedRemove(txtPhNo.Text)
        txtAddress.Text = UnUsedRemove(txtAddress.Text)
        cboTown.Text = UnUsedRemove(cboTown.Text)
        cboDivision.Text = UnUsedRemove(cboDivision.Text)
        txtRemark.Text = UnUsedRemove(txtRemark.Text)
        If txtName.Text <> "" Then
            Dim sqLiteUpdate As String = ""
            Dim M_ As String = ""

            Dim OpnAmt As Double = 0
            Dim YaAmt As Double = ChangeNumber(txtYaAmt.Text)
            Dim PayAmt As Double = ChangeNumber(txtPayAmt.Text)

            If YaAmt > 0 Then
                OpnAmt = YaAmt
            ElseIf PayAmt > 0 Then
                OpnAmt = -1 * PayAmt
            End If

            Dim jsonObjectnew As New JObject()
            jsonObjectnew("AID") = AID.Text
            jsonObjectnew("txtName") = txtName.Text
            jsonObjectnew("RegKey") = RegKey
            jsonObjectnew("txtPhNo") = txtPhNo.Text
            jsonObjectnew("txtAddress") = txtAddress.Text
            jsonObjectnew("Type") = t
            jsonObjectnew("txtOrgName") = txtOrgName.Text
            jsonObjectnew("RegAcNo") = RegAcNo
            jsonObjectnew("OpnAmt") = OpnAmt.ToString
            jsonObjectnew("isOpening") = "1"
            jsonObjectnew("txtTown") = cboTown.Text
            jsonObjectnew("cboDivision") = cboDivision.Text
            jsonObjectnew("txtRemark") = txtRemark.Text
            Me.Cursor = Cursors.WaitCursor
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/Other_UserAdd", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    sqLiteUpdate = responseDictnew("sqlite").ToString
                    'New_Old = responseDictnew("new_old")
                    'If New_Old = 1 Then
                    '    'Get_OtherName()
                    '    'SendNoti("Other", "")
                    'Else
                    If sqLiteUpdate <> "" Then
                        CreateTBL_Off(sqLiteUpdate)
                        SendNoti("", sqLiteUpdate)
                    End If
                    'End If
                End If
                MsgBox(responseDictnew("message").ToString)
                Me.Cursor = Cursors.Arrow
                Dim id_ As Integer = ChangeNumber(AID.Text)
                If id_ > 0 Then
                    Me.Close()
                Else
                    txtClrs()
                End If
            End If
            Me.Cursor = Cursors.Arrow
        End If
        Me.Cursor = Cursors.Arrow
    End Sub

    'Edit Profile

    'End Edit
End Class