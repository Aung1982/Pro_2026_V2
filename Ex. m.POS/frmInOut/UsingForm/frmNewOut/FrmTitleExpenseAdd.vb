Imports Newtonsoft.Json.Linq

Public Class FrmTitleExpenseAdd
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button1.Click
        txtName.Text = UnUsedRemove(txtName.Text)

        If txtName.Text = "" Then
            MsgBox("Fill Data!")
            Exit Sub
        End If
        Dim M_Lite As String = ""

        Dim jsonObjectnew As New JObject()
        jsonObjectnew("AID") = AID.Text
        jsonObjectnew("txtName") = txtName.Text
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("txtOName") = txtOName.Text
        jsonObjectnew("RegAcNo") = RegAcNo
        If txtOName.Text = "" Then
            jsonObjectnew("Std") = ""
        Else
            Dim Std As String = GetID_to_String_off("SELECT tName FROM TblExpTitle  WHERE tName = '" & txtOName.Text & "' LIMIT 1")
            jsonObjectnew("Std") = Std
        End If
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/ExpenTitle_Add", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                FrmTitleExpense.isActionService = True
                txtName.Text = ""
                txtOName.Text = ""
                FrmTitleExpense.LoadTitleName()
                If AID.Text <> "" Then
                    Me.Close()
                End If
            End If
            MsgBox(responseDictnew("message").ToString)

        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub
End Class


