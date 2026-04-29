
Imports Newtonsoft.Json.Linq

    Public Class FrmSubServicesAdd
        Public OldAccount As String
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Save()
    End Sub
    Private Sub Save()
        Try
            txtSrvName.Text = UnUsedRemove(txtSrvName.Text)
            If txtSrvName.Text = "" Then
                MsgBox("Empty Service Name!")
                Exit Sub
            End If
            If txtSubSrvName.Text = "" Then
                MsgBox("Empty SubService Name!")
                Exit Sub
            End If
            If AID.Text <> "" And OldAccount = "" Then
                MsgBox("Invalid Account!")
                Exit Sub
            End If
            Dim Srv_AID As Integer = ChangeNumber(FrmServicesSetting.Srv_AID)
            Dim orderListnew As New List(Of Dictionary(Of String, String))()
            Dim jsonObjectnew As New JObject()
            jsonObjectnew("Srv_AID") = Srv_AID.ToString
            jsonObjectnew("AID") = AID.Text
            jsonObjectnew("SubSrvName") = txtSubSrvName.Text
            jsonObjectnew("Amount") = ChangeNumber(txtAmount.Text).ToString
            jsonObjectnew("RegKey") = RegKey
            jsonObjectnew("OldAccount") = OldAccount
            Me.Cursor = Cursors.WaitCursor
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/Save_SubServiceName", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    If responseDictnew("sqlite").ToString() <> "" Then
                        CreateTBL_Off(responseDictnew("sqlite").ToString())
                    End If
                    txtAmount.Text = ""
                    AID.Text = ""
                    OldAccount = ""
                    FrmServicesSetting.isActionService = True
                    FrmServicesSetting.LoadSubServices(Srv_AID)
                End If
                MsgBox(responseDictnew("message").ToString)
            End If

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        Me.Cursor = Cursors.Arrow
        Me.Close()
    End Sub

    Private Sub txtAccount_KeyDown(sender As Object, e As KeyEventArgs) Handles txtAmount.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Save()
        End Select
    End Sub

    Private Sub Button3_Click_1(sender As Object, e As EventArgs) Handles Button3.Click
        Dele_Acc()
    End Sub
    Private Sub Dele_Acc()
        Try
            Dim d2 As Integer = MessageBox.Show("You want to Delete?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim AID_ As Integer = ChangeNumber(AID.Text)
                Dim orderListnew As New List(Of Dictionary(Of String, String))()
                Dim jsonObjectnew As New JObject()
                jsonObjectnew("AID_") = AID_.ToString
                jsonObjectnew("RegKey") = RegKey
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Me.Cursor = Cursors.WaitCursor
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/Dele_SubServices", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        FrmServicesSetting.isActionService = True
                        FrmServicesSetting.DGV_SubSrvName.Rows.Remove(FrmServicesSetting.DGV_SubSrvName.CurrentRow)
                    End If
                    MsgBox(responseDictnew("message").ToString)
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        Me.Cursor = Cursors.Arrow
        Me.Close()
    End Sub

    Private Sub FrmSubServicesAdd_Load(sender As Object, e As EventArgs) Handles Me.Load
        Me.ControlBox = False
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub
End Class