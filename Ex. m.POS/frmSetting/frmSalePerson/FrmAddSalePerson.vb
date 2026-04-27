Imports Newtonsoft.Json.Linq

Public Class FrmAddSalePerson
    Public Sub txtClrs()
        txtName.Text = ""
        AID.Text = ""
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        DoStaff()
    End Sub
    Private Sub DoStaff()
        txtName.Text = UnUsedRemove(txtName.Text)
        Dim sqLiteUpdate As String = ""
        If txtName.Text <> "" Then
            Dim jsonObjectnew As New JObject()
            jsonObjectnew("AID") = AID.Text
            jsonObjectnew("txtName") = txtName.Text
            jsonObjectnew("RegKey") = RegKey
            jsonObjectnew("RegAcNo") = RegAcNo
            jsonObjectnew("txtOrgName") = txtOrgName.Text
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/SalePerson_Add", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    sqLiteUpdate = responseDictnew("sqlite").ToString
                    If AID.Text = "" Then
                        Get_StaffName()
                        SendNoti("StaffName", "")
                        'Dim cAID As Integer = GetString_to_ID_off("Select  AID From TblDProfile Where DName = '" & txtName.Text & "' LIMT 1")
                        'If cAID = 0 Then
                        '    sqLiteUpdate = sqLiteUpdate & " INSERT INTO TblDProfile (DName,PhNo,Address,OAmt,Town) ('" &
                        '       txtName.Text & "','" & txtPhNo.Text & "','" & txtAddress.Text & "','" & bAmt & "','" & txtTown.Text & "');"
                        'End If
                    Else
                        If sqLiteUpdate <> "" Then
                            CreateTBL_Off(sqLiteUpdate.Replace("«", ";"))
                            SendNoti("", sqLiteUpdate)
                        End If
                    End If
                End If
                MsgBox(responseDictnew("message").ToString)
                FrmSalePerson.loadDGV()
                txtClrs()
                Me.Close()
            End If
        End If
    End Sub
    Private Sub txtName_KeyDown(sender As Object, e As KeyEventArgs) Handles txtName.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                DoStaff()
        End Select
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub
    Private Sub Dele()

        If Intr_Condi = False Then
            MsgBox("Offline mode ဖြင့် ဖျက်မရပါ")
            Exit Sub
        End If
        Try
            Dim d2 As Integer = MessageBox.Show("You want to delivery men profile?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim jsonObjectnew As New JObject()
                jsonObjectnew("RegAcNo") = RegAcNo
                jsonObjectnew("RegKey") = RegKey
                jsonObjectnew("Staff") = txtOrgName.Text ' DgvEdit.CurrentRow.Cells(0).Value.ToString
                jsonObjectnew("AID") = AID.Text ' DgvEdit.CurrentRow.Cells(1).Value.ToString
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/Del_Staff", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        CreateTBL_Off("Delete from TblStaff Where Staff = '" & txtOrgName.Text & "';")
                        SendNoti("", "Delete from TblStaff Where Staff = '" & txtOrgName.Text & "'«")
                        FrmSalePerson.DgvEdit.Rows.Remove(FrmSalePerson.DgvEdit.CurrentRow)
                        Me.Close()
                    End If
                    MsgBox(responseDictnew("message").ToString)
                End If
            End If

        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If txtOrgName.Text <> "" And AID.Text <> "" Then
            Dele()
        Else
            MsgBox("Invalid data!")
        End If
    End Sub

    Private Sub FrmAddSalePerson_Load(sender As Object, e As EventArgs) Handles Me.Load
        Me.ControlBox = False
    End Sub
End Class
