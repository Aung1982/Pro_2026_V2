Imports Newtonsoft.Json.Linq

Public Class FrmServicesNewAdd
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button1.Click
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
        jsonObjectnew("txtPrice") = "0" 'ChangeNumber(txtPrice.Text).ToString
        jsonObjectnew("cboUnit") = "" ' cboUnit.Text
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
                If responseDictnew("sqlite").ToString() <> "" Then
                    CreateTBL_Off(responseDictnew("sqlite").ToString())
                End If
                FrmServicesSetting.isActionService = True
                txtName.Text = ""
                cboUnit.Text = ""
                txtOName.Text = ""
                FrmServicesSetting.LoadServicesName()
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

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dele()
    End Sub
    Private Sub Dele()

        Try
            Dim d2 As Integer = MessageBox.Show("You want to Delete?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim StSDrt As String = ""
                Dim AID_ As Integer = ChangeNumber(AID.Text)
                Dim Name_ As String = txtOName.Text ' DGV_SrvName.CurrentRow.Cells(1).Value.ToString
                If AID_ > 0 Then ' check all Store in table
                    Dim jsonObjectnew As New JObject()
                    jsonObjectnew("AID") = AID_.ToString
                    jsonObjectnew("Name_") = Name_
                    jsonObjectnew("RegKey") = RegKey
                    jsonObjectnew("RegAcNo") = RegAcNo
                    Dim jsonToSendnew As String = jsonObjectnew.ToString() ' Sqlite ထဲက data ဖျက်ရန်ကျန်
                    Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/Dele_ServiceNew", jsonToSendnew)
                    If responseDictnew.ContainsKey("message") Then
                        If responseDictnew("std") = 0 Then
                            FrmServicesSetting.isActionService = True
                            'SendNoti("Services", "")
                            FrmServicesSetting.DGV_SrvName.Rows.Remove(FrmServicesSetting.DGV_SrvName.CurrentRow)
                        End If
                        MsgBox(responseDictnew("message").ToString)
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub FrmServicesNewAdd_Load(sender As Object, e As EventArgs) Handles Me.Load
        Me.ControlBox = False
    End Sub
End Class

