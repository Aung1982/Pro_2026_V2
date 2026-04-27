Imports Newtonsoft.Json.Linq

Public Class FrmTitleExpenseAdd
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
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
        Catch ex As Exception

        End Try
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dele()
    End Sub
    Private Sub Dele()
        If txtOName.Text = "" Or AID.Text = "" Then
            MsgBox("No Data!")
            Exit Sub
        End If
        Try
            'Dim d_ As String = DGV_TitleName.CurrentRow.Cells(1).Value.ToString
            If txtOName.Text = "ဆိုင်ပေါ်အရောက်စရိတ်များ (Purchase Expenses)" Then
                MsgBox("ဒီခေါင်းစဉ်ကို ဖျက်မရပါ။")
                Exit Sub
            End If
            'Dim d2 As Integer = MessageBox.Show("You want to Delete?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            'If d2 = 6 Then
            Dim StSDrt As String = ""
            Dim AID_ As Integer = AID.Text 'DGV_TitleName.CurrentRow.Cells(2).Value
            Dim Name_ As String = txtOName.Text 'DGV_TitleName.CurrentRow.Cells(1).Value.ToString
            If AID_ > 0 Then ' check all Store in table
                Dim jsonObjectnew As New JObject()
                jsonObjectnew("AID") = AID_.ToString
                jsonObjectnew("Name_") = Name_
                jsonObjectnew("RegKey") = RegKey
                jsonObjectnew("RegAcNo") = RegAcNo
                Dim jsonToSendnew As String = jsonObjectnew.ToString() ' Sqlite ထဲက data ဖျက်ရန်ကျန်
                Me.Cursor = Cursors.WaitCursor
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/Dele_ExpTitle", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        FrmTitleExpense.isActionService = True
                        FrmTitleExpense.DGV_TitleName.Rows.Remove(FrmTitleExpense.DGV_TitleName.CurrentRow)
                    End If
                    MsgBox(responseDictnew("message").ToString)
                End If
            End If
            'End If
        Catch ex As Exception

        End Try
        Me.Cursor = Cursors.Arrow
    End Sub

    Private Sub FrmTitleExpenseAdd_Load(sender As Object, e As EventArgs) Handles Me.Load
        Me.ControlBox = False
    End Sub
End Class


