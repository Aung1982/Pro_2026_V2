Imports Newtonsoft.Json.Linq

Public Class FrmAddSalePerson
    Public Sub txtClrs()
        txtName.Text = ""
        AID.Text = ""
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button3.Click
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
End Class
