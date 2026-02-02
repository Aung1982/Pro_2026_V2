Imports Newtonsoft.Json.Linq

Public Class FrmOpeningSupplier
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

    Private Sub uiBtnAdd_Click(sender As Object, e As EventArgs) Handles Button3.Click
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

    Private Sub FrmAddSupplier_Load(sender As Object, e As EventArgs) Handles Me.Load
        txtName.Focus()
        ChkConsig.Visible = is_Consigment

        lblCurSymbol.Text = Std_Currency
        lblCurSymbol2.Text = Std_Currency

        If Std_Currency <> "" Then
            lblCurSymbol.Visible = True
            lblCurSymbol2.Visible = True
            txtOYaAmtF.Visible = True
            Label5.Visible = True
        Else
            lblCurSymbol.Visible = False
            lblCurSymbol2.Visible = False
            txtOYaAmtF.Visible = False
            Label5.Visible = False
        End If

        'If Std_Currency <> "" Then
        '    lblCurSymbol.Visible = True
        '    lblCurSymbol2.Visible = True
        '    txtOYaAmtF.Visible = True
        '    Label5.Visible = True
        'ElseIf is_Consigment = False And Std_Currency <> "" Then
        '    ChkConsig.Visible = False
        '    lblCurSymbol.Visible = True
        '    lblCurSymbol2.Visible = True
        '    txtOAmtF.Visible = True
        '    txtOYaAmtF.Visible = True
        'ElseIf is_Consigment = True And Std_Currency = "" Then
        '    ChkConsig.Visible = True
        '    lblCurSymbol.Visible = False
        '    lblCurSymbol2.Visible = False
        '    txtOAmtF.Visible = False
        '    txtOYaAmtF.Visible = False
        'ElseIf is_Consigment = False And Std_Currency = "" Then
        '    ChkConsig.Visible = False
        '    lblCurSymbol.Visible = False
        '    lblCurSymbol2.Visible = False
        '    txtOAmtF.Visible = False
        '    txtOYaAmtF.Visible = False
        'End If
    End Sub

    Private Sub FrmAddSupplier_Closed(sender As Object, e As EventArgs) Handles Me.Closed
        Dim aid_ As Integer = ChangeNumber(AID.Text)
        If aid_ = 0 Then SendNoti("Supplier", "")
        txtClrs()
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

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub
End Class