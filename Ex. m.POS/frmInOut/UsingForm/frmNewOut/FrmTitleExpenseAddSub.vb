Imports Newtonsoft.Json.Linq

Public Class FrmTitleExpenseAddSub
        Public OldAccount As String
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Save()
    End Sub
    Private Sub Save()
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
            MsgBox("Title ID is empty!")
            Exit Sub
        End If
        Dim Srv_AID As Integer = ChangeNumber(FrmTitleExpense.Srv_AID)
        Dim orderListnew As New List(Of Dictionary(Of String, String))()
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("tAID") = Srv_AID.ToString
        jsonObjectnew("AID") = AID.Text
        jsonObjectnew("SubName") = txtSubSrvName.Text
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("OldAccount") = OldAccount
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/ExpenSubTitle_Add", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                AID.Text = ""
                OldAccount = ""
                FrmTitleExpense.isActionService = True
                FrmTitleExpense.LoadSubServices(Srv_AID)
                Me.Close()
            End If
            MsgBox(responseDictnew("message").ToString)
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub
    Private Sub Dele_Acc()
        'MenuStrip2.Hide()
        'Dim d_ As String = DGVSubTitleName.CurrentRow.Cells(1).Value.ToString
        If OldAccount = "" Or AID.Text = "" Then
            MsgBox("No Data!")
            Exit Sub
        End If

        If OldAccount = "အကြွေးဆုံး" Then
            MsgBox("ဒီခေါင်းစဉ်ကို ဖျက်မရပါ။")
            Exit Sub
        End If
        Try 'Dele_ExpSubTitle
            'Dim d2 As Integer = MessageBox.Show("You want to Delete?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            'If d2 = 6 Then
            'Dim AID_ As Integer = DGVSubTitleName.CurrentRow.Cells(2).Value
            Dim orderListnew As New List(Of Dictionary(Of String, String))()
            Dim jsonObjectnew As New JObject()
            'jsonObjectnew("AID_") = AID.Text ' AID_.ToString
            jsonObjectnew("RegKey") = RegKey
            jsonObjectnew("AID") = AID.Text 'AID_.ToString
            jsonObjectnew("Name_") = OldAccount ' DGVSubTitleName.CurrentRow.Cells(1).Value.ToString
            jsonObjectnew("RegAcNo") = RegAcNo
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Me.Cursor = Cursors.WaitCursor
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/Dele_ExpSubTitle", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    FrmTitleExpense.isActionService = True
                    FrmTitleExpense.DGVSubTitleName.Rows.Remove(FrmTitleExpense.DGVSubTitleName.CurrentRow)
                End If
                MsgBox(responseDictnew("message").ToString)
            End If
            'End If
        Catch ex As Exception

        End Try
        Me.Cursor = Cursors.Arrow
    End Sub

    Private Sub Button3_Click_1(sender As Object, e As EventArgs) Handles Button3.Click
        Dele_Acc()
    End Sub

    Private Sub FrmTitleExpenseAddSub_Load(sender As Object, e As EventArgs) Handles Me.Load
        Me.ControlBox = False
    End Sub
End Class