Imports Newtonsoft.Json.Linq

Public Class FrmAddDeli
    Public Sub txtClrs()
        txtAddress.Text = ""
        txtName.Text = ""
        txtPhNo.Text = ""
        AID.Text = ""
        txtTown.Text = ""
        txtOrgName.Text = ""
    End Sub

    Private Sub FrmAddDeli_Load(sender As Object, e As EventArgs) Handles Me.Load
        Me.ControlBox = False
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button1.Click
        txtName.Text = UnUsedRemove(txtName.Text)
        txtPhNo.Text = UnUsedRemove(txtPhNo.Text)
        txtAddress.Text = UnUsedRemove(txtAddress.Text)
        txtTown.Text = UnUsedRemove(txtTown.Text)

        Dim sqLiteUpdate As String = ""
        If txtName.Text <> "" Then
            Dim jsonObjectnew As New JObject()
            jsonObjectnew("AID") = AID.Text
            jsonObjectnew("txtName") = txtName.Text
            jsonObjectnew("RegKey") = RegKey
            jsonObjectnew("txtPhNo") = txtPhNo.Text
            jsonObjectnew("txtAddress") = txtAddress.Text
            jsonObjectnew("bAmt") = "0" ' bAmt.ToString
            jsonObjectnew("txtOrgName") = txtOrgName.Text
            jsonObjectnew("RegAcNo") = RegAcNo
            jsonObjectnew("txtTown") = txtTown.Text
            jsonObjectnew("isOpening") = "0"
            jsonObjectnew("cboDivision") = ""
            jsonObjectnew("txtRemark") = ""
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

    Private Sub FrmAddDeli_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        Dim aid_ As Integer = ChangeNumber(AID.Text)
        If aid_ = 0 Then
            Get_Deli()
            SendNoti("Deli", "")
        End If
        txtClrs()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub
    Private Sub Del_Profile()
        If Intr_Condi = False Then
            MsgBox("Offline mode ဖြင့် ဖျက်မရပါ")
            Exit Sub
        End If
        Try
            Dim d2 As Integer = MessageBox.Show("You want to deli profile?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim jsonObjectnew As New JObject()
                jsonObjectnew("RegAcNo") = RegAcNo
                jsonObjectnew("RegKey") = RegKey
                jsonObjectnew("title") = txtOrgName.Text ' DgvDeli.CurrentRow.Cells(1).Value.ToString
                jsonObjectnew("AID") = AID.Text ' DgvDeli.CurrentRow.Cells(6).Value.ToString
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/Del_Profile", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        CreateTBL_Off("Delete from TblDProfile Where AID = '" & AID.Text & "';" &
                                      "Delete from TblDMenProfile Where DAID = '" & AID.Text & "';")
                        FrmDeli.DgvDeli.Rows.Remove(FrmDeli.DgvDeli.CurrentRow)
                        FrmDeli.DgvMen.DataSource = Nothing
                    End If
                    MsgBox(responseDictnew("message").ToString)
                End If
            End If
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Del_Profile()
    End Sub
End Class