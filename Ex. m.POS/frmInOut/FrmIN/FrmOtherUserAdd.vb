Imports Newtonsoft.Json.Linq

Public Class FrmOtherUserAdd
    Private New_Old As Integer
    Public Sub txtClrs()
        txtAddress.Text = ""
        txtName.Text = ""
        txtPhNo.Text = ""
        AID.Text = ""
        txtOrgName.Text = ""
    End Sub

    Private Sub uiBtnAdd_Click(sender As Object, e As EventArgs) Handles Button4.Click
        txtName.Text = UnUsedRemove(txtName.Text)
        txtPhNo.Text = UnUsedRemove(txtPhNo.Text)
        txtAddress.Text = UnUsedRemove(txtAddress.Text)

        If txtName.Text <> "" Then
            Dim sqLiteUpdate As String = ""
            Dim M_ As String = ""
            '****************************************
            Dim jsonObjectnew As New JObject()
            jsonObjectnew("AID") = AID.Text
            jsonObjectnew("txtName") = txtName.Text
            jsonObjectnew("RegKey") = RegKey
            jsonObjectnew("txtPhNo") = txtPhNo.Text
            jsonObjectnew("txtAddress") = txtAddress.Text
            jsonObjectnew("isFixed") = FrmOtherUserList.isFixed.ToString
            jsonObjectnew("txtOrgName") = txtOrgName.Text
            jsonObjectnew("RegAcNo") = RegAcNo
            jsonObjectnew("OpnAmt") = "0"
            jsonObjectnew("isOpening") = "0"
            Me.Cursor = Cursors.WaitCursor
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/Other_UserAdd", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    sqLiteUpdate = responseDictnew("sqlite").ToString
                    New_Old = responseDictnew("new_old")
                    If New_Old = 1 Then
                        'Get_OtherName()
                        'SendNoti("Other", "")
                    Else
                        If sqLiteUpdate <> "" Then
                            CreateTBL_Off(sqLiteUpdate)
                            SendNoti("", sqLiteUpdate)
                        End If
                    End If
                End If
                MsgBox(responseDictnew("message").ToString)
                Me.Cursor = Cursors.Arrow
                Dim aid_ As Integer = ChangeNumber(AID.Text)
                If aid_ > 0 Then
                    Me.Close()
                Else
                    txtClrs()
                End If
            End If
            Me.Cursor = Cursors.Arrow
        End If
        Me.Cursor = Cursors.Arrow
    End Sub

    Private Sub FrmAddCustomer_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        Dim aid_ As Integer = ChangeNumber(AID.Text)
        If aid_ = 0 Then
            Get_OtherName()
            SendNoti("Other", "")
        End If
        txtClrs()
    End Sub

    Private Sub FrmAddCustomer_Load(sender As Object, e As EventArgs) Handles Me.Load
        txtName.Enabled = True
        If AID.Text = "" Then
            New_Old = 1
        Else
            New_Old = 0
        End If

        'If (FrmOtherUserList.isFixed = 3 Or FrmOtherUserList.isFixed = 4) Then
        '    txtYaAmt.Enabled = False
        '    txtPayAmt.Enabled = False

        '    Me.Height = 260
        '    GroupBox1.Height = 170
        '    Button4.Location = New Point(260, 180)
        'Else
        '    txtYaAmt.Enabled = True
        '    txtPayAmt.Enabled = True

        '    Me.Height = 335
        '    GroupBox1.Height = 244
        '    Button4.Location = New Point(260, 255)
        'End If
    End Sub

End Class