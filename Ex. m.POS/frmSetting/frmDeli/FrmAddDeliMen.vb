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

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click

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
            'Dim PAmt As Double = ChangeNumber(txtPayAmt.Text)
            'Dim YAmt As Double = ChangeNumber(txtYaAmt.Text)
            'Dim SvAmt As Double = 0
            'If PAmt > 0 Then
            '    SvAmt = -1 * PAmt
            'Else
            '    SvAmt = YAmt
            'End If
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
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/DeliMen_Add", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    sqLiteUpdate = responseDictnew("sqlite").ToString
                    If AID.Text = "" Then
                        Get_DeliMen()
                        SendNoti("DeliMen", "")
                        'Dim cAID As Integer = GetString_to_ID_off("Select  AID From TblDMenProfile Where MName = '" & txtName.Text & "' LIMT 1")
                        'If cAID = 0 Then
                        '    sqLiteUpdate = sqLiteUpdate & "INSERT INTO TblDMenProfile (IDNo,MName,PhNo,Town,DAID) Values ('" &
                        '       txtIDNo.Text & "','" & txtName.Text & "','" & txtPhNo.Text & "','" & txtTown.Text & "','" & DAID.Text & "');"
                        'End If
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
    End Sub

    Private Sub FrmAddDeliMen_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        DAID.Text = ""
    End Sub


End Class