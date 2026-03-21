Imports Newtonsoft.Json.Linq

Public Class FrmAddDeliMen
    Public Sub txtClrs()
        txtIDNo.Text = ""
        txtName.Text = ""
        txtPhNo.Text = ""
        AID.Text = ""
        txtTown.Text = ""
        txtOrgName.Text = ""
    End Sub

    Private Sub FrmAddDeli_Load(sender As Object, e As EventArgs) Handles Me.Load
        'Button4.BackgroundImage = img_
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try


            txtName.Text = UnUsedRemove(txtName.Text)
            txtPhNo.Text = UnUsedRemove(txtPhNo.Text)
            txtIDNo.Text = UnUsedRemove(txtIDNo.Text)
            txtTown.Text = UnUsedRemove(txtTown.Text)

            Dim sqLiteUpdate As String = ""
            If txtIDNo.Text = "" Then
                MsgBox("Fill ID No.")
                Exit Sub
            End If
            If txtName.Text <> "" Then
                Dim jsonObjectnew As New JObject()
                jsonObjectnew("AID") = AID.Text
                jsonObjectnew("DAID") = DAID.Text
                jsonObjectnew("txtName") = txtName.Text
                jsonObjectnew("RegKey") = RegKey
                jsonObjectnew("txtPhNo") = txtPhNo.Text
                jsonObjectnew("txtIDNo") = txtIDNo.Text
                jsonObjectnew("txtOrgName") = txtOrgName.Text
                jsonObjectnew("RegAcNo") = RegAcNo
                jsonObjectnew("txtTown") = txtTown.Text
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                'Me.Cursor = Cursors.WaitCursor
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/DeliMen_Add", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        sqLiteUpdate = responseDictnew("sqlite").ToString
                        If AID.Text = "" Then
                            Get_DeliMen()
                            SendNoti("DeliMen", "")
                        Else
                            If sqLiteUpdate <> "" Then
                                CreateTBL_Off(sqLiteUpdate.Replace("«", ";"))
                                SendNoti("", sqLiteUpdate)
                            End If
                        End If
                    End If
                    MsgBox(responseDictnew("message").ToString)
                    If AID.Text <> "" Then
                        Me.Close()
                    End If
                    txtClrs()
                    FrmDeli.LoadDeliMen(DAID.Text)
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub FrmAddDeliMen_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        DAID.Text = ""
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Del_DMen()
    End Sub
    Private Sub Del_DMen()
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
                jsonObjectnew("title") = txtOrgName.Text ' DgvMen.CurrentRow.Cells(2).Value.ToString
                jsonObjectnew("AID") = AID.Text ' DgvMen.CurrentRow.Cells(5).Value.ToString
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/Del_DMen", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        CreateTBL_Off("Delete from TblDMenProfile Where AID = '" & AID.Text & "';")
                        SendNoti("", "Delete from TblDMenProfile Where AID = '" & AID.Text & "'«")
                        FrmDeli.DgvMen.Rows.Remove(FrmDeli.DgvMen.CurrentRow)
                    End If
                    MsgBox(responseDictnew("message").ToString)
                End If
            End If
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
        Me.Cursor = Cursors.WaitCursor
        Me.Close()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub
End Class