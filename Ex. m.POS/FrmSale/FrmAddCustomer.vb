Imports Newtonsoft.Json.Linq

Public Class FrmAddCustomer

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
    End Sub

    Private Sub uiBtnAdd_Click(sender As Object, e As EventArgs) Handles Button1.Click
        txtName.Text = UnUsedRemove(txtName.Text)
        txtPhNo.Text = UnUsedRemove(txtPhNo.Text)
        txtAddress.Text = UnUsedRemove(txtAddress.Text)
        txtRemark.Text = UnUsedRemove(txtRemark.Text)
        cboTown.Text = UnUsedRemove(cboTown.Text)
        cboDivision.Text = UnUsedRemove(cboDivision.Text)
        If txtName.Text <> "" Then
            Dim sqLiteUpdate As String = ""
            Dim M_ As String = ""
            Dim jsonObjectnew As New JObject()
            jsonObjectnew("AID") = AID.Text
            jsonObjectnew("txtName") = txtName.Text
            jsonObjectnew("RegKey") = RegKey
            jsonObjectnew("txtPhNo") = txtPhNo.Text
            jsonObjectnew("txtAddress") = txtAddress.Text
            jsonObjectnew("SvAmt") = "0"
            jsonObjectnew("isOpening") = "0"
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

    Private Sub FrmAddCustomer_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        Dim aid_ As Integer = ChangeNumber(AID.Text)
        If aid_ = 0 Then
            Get_Customer()
            SendNoti("Customer", "")
        End If
        txtClrs()
    End Sub
    Private Sub FrmAddCustomer_Load(sender As Object, e As EventArgs) Handles Me.Load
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
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Del_Profile()
    End Sub
    Private Sub Del_Profile()
        If AID.Text = "" Or txtOrgName.Text = "" Then
            MsgBox("No Data!")
            Exit Sub
        End If
        If Intr_Condi = False Then
            MsgBox("Offline mode ဖြင့် ဖျက်မရပါ")
            Exit Sub
        End If
        Try
            'Dim d2 As Integer = MessageBox.Show("You want to customer profile?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            'If d2 = 6 Then
            Dim jsonObjectnew As New JObject()
            jsonObjectnew("AID") = AID.Text ' DGV_AllList.CurrentRow.Cells(3).Value.ToString
            jsonObjectnew("RegKey") = RegKey
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/Del_Profile", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    CreateTBL_Off("Delete from TblCProfile Where AID = '" & AID.Text & "';")
                    SendNoti("", "Delete from TblCProfile Where AID = '" & AID.Text & "'«")
                End If
                FrmCustomerInList.LoadCustomer("")
                MsgBox(responseDictnew("message").ToString)
            End If
            'End If
        Catch ex As Exception

        End Try

    End Sub


End Class