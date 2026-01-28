Imports Newtonsoft.Json.Linq

Public Class FrmServicesNewAdd
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        txtName.Text = UnUsedRemove(txtName.Text)
        cboUnit.Text = UnUsedRemove(cboUnit.Text)

        If txtName.Text = "" Then
            MsgBox("Fill Data!")
            Exit Sub
        End If
        Dim M_Lite As String = ""

        Dim jsonObjectnew As New JObject()
        jsonObjectnew("AID") = AID.Text
        jsonObjectnew("txtName") = txtName.Text
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("txtPrice") = ChangeNumber(txtPrice.Text).ToString
        jsonObjectnew("cboUnit") = cboUnit.Text
        jsonObjectnew("txtOName") = txtOName.Text
        jsonObjectnew("RegAcNo") = RegAcNo
        If txtOName.Text = "" Then
            jsonObjectnew("Std") = ""
        Else
            Dim Std As String = GetID_to_String_off("SELECT SName FROM TblServicesNew  WHERE SName = '" & txtOName.Text & "' LIMIT 1")
            jsonObjectnew("Std") = Std
        End If
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/ServiceNew_Add", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                FrmServicesSetting.isActionService = True
                'M_Lite = responseDictnew("sqlite").ToString
                'If M_Lite <> "" Then
                '    CreateTBL_Off(M_Lite.Replace("«", ";"))
                '    SendNoti("Services", "")
                'End If
                txtName.Text = ""
                txtPrice.Text = "0"
                cboUnit.Text = ""
                txtOName.Text = ""
                FrmServicesSetting.LoadServicesName()
                'Rnt, "Service")
                If AID.Text <> "" Then
                    Me.Close()
                End If
            End If
            MsgBox(responseDictnew("message").ToString)

        End If
    End Sub
End Class

