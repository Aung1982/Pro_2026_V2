Imports Newtonsoft.Json.Linq

Public Class FrmOpeningOther
    Private New_Old As Integer
    Public Sub txtClrs()
        txtAddress.Text = ""
        txtName.Text = ""
        txtPhNo.Text = ""
        AID.Text = ""
        txtOrgName.Text = ""
    End Sub

    Private Sub uiBtnAdd_Click(sender As Object, e As EventArgs) Handles Button1.Click
        txtName.Text = UnUsedRemove(txtName.Text)
        txtPhNo.Text = UnUsedRemove(txtPhNo.Text)
        txtAddress.Text = UnUsedRemove(txtAddress.Text)

        If txtName.Text <> "" Then
            Dim sqLiteUpdate As String = ""
            Dim M_ As String = ""

            Dim OpnAmt As Double = 0
            Dim YaAmt As Double = ChangeNumber(txtYaAmt.Text)
            Dim PayAmt As Double = ChangeNumber(txtPayAmt.Text)

            If YaAmt > 0 Then
                OpnAmt = -1 * YaAmt
            ElseIf PayAmt > 0 Then
                OpnAmt = PayAmt
            End If

            Dim jsonObjectnew As New JObject()
            jsonObjectnew("AID") = AID.Text
            jsonObjectnew("txtName") = txtName.Text
            jsonObjectnew("RegKey") = RegKey
            jsonObjectnew("txtPhNo") = txtPhNo.Text
            jsonObjectnew("txtAddress") = txtAddress.Text
            jsonObjectnew("isFixed") = "10" 'FrmOtherUserList.isFixed.ToString 'စာရင်းဖွင့်ထည့်ရတာဖြစ်တဲ့အတွက် ဘယ်က profile လဲဆိုတာ မသိတော့ဘူး
            jsonObjectnew("txtOrgName") = txtOrgName.Text
            jsonObjectnew("RegAcNo") = RegAcNo
            jsonObjectnew("OpnAmt") = OpnAmt.ToString
            jsonObjectnew("isOpening") = "1"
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
    Private Sub FrmOpeningOther_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        Dim aid_ As Integer = ChangeNumber(AID.Text)
        If aid_ = 0 Then SendNoti("Other", "")
        txtClrs()
    End Sub
    Private Sub FrmAddCustomer_Load(sender As Object, e As EventArgs) Handles Me.Load

        If AID.Text = "" Then
            New_Old = 1
        Else
            New_Old = 0
        End If

        'If (FrmOtherUserList.isFixed = 3 Or FrmOtherUserList.isFixed = 4) Then
        '    txtYaAmt.Enabled = False
        '    txtPayAmt.Enabled = False
        'Else
        '    txtYaAmt.Enabled = True
        '    txtPayAmt.Enabled = True
        'End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub

End Class