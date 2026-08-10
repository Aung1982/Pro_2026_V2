Imports Newtonsoft.Json.Linq

Public Class FrmSalePerson
    Private Sub DesignDGV(ByVal dgv As DataGridView)
        With dgv
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft14
            .ColumnHeadersDefaultCellStyle.Font = Ft14
            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.Black

            .AlternatingRowsDefaultCellStyle.BackColor = Color.White ' Color.FromArgb(247, 247, 247) ' Color.WhiteSmoke

            .GridColor = Color.FromArgb(190, 190, 190)
            .DefaultCellStyle.BackColor = Color.White 'Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(250, 250, 250)  'Color.WhiteSmoke ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
            .RowTemplate.Height = 60
        End With
    End Sub
    Private Sub FrmStore_Load(sender As Object, e As EventArgs) Handles Me.Load
        loadDGV()
        DesignDGV(DgvEdit)
    End Sub

    Public Async Sub loadDGV()
        Try
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            dt = Await Api_DtTable(HttpPrefix & "/api/Splesh/Get_StaffName/" & DbName & "/" & RegKey)
            Me.Cursor = Cursors.Arrow
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                For j As Integer = 0 To dt.Rows().Count - 1
                    DgvEdit.Rows.Add()
                    With dt.Rows(j)
                        DgvEdit.Rows(j).Cells(0).Value = j + 1
                        DgvEdit.Rows(j).Cells(1).Value = .Item("Staff").ToString
                        DgvEdit.Rows(j).Cells(2).Value = .Item("AID").ToString
                    End With
                Next
                DgvEdit.DefaultCellStyle.WrapMode = DataGridViewTriState.True
                DgvEdit.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
            End If

        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub DataGridView1_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DgvEdit.CellFormatting
        If e.RowIndex < 0 Then Exit Sub
        If DgvEdit.Columns(e.ColumnIndex).Name = "Column1" Then
            e.Value = My.Resources.Resources.Edit_last_edit
            e.FormattingApplied = True
        ElseIf DgvEdit.Columns(e.ColumnIndex).Name = "Column2" Then
            e.Value = My.Resources.Resources.delete_7_2026
            e.FormattingApplied = True
        End If

    End Sub
    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvEdit.CellClick
        If e.RowIndex < 0 Then Exit Sub
        If DgvEdit.Columns(e.ColumnIndex).Name = "Column1" Then
            Try
                txtName.Text = DgvEdit.CurrentRow.Cells(0).Value
                txtOrgName.Text = DgvEdit.CurrentRow.Cells(0).Value
                AID.Text = DgvEdit.CurrentRow.Cells(1).Value
                txtName.Focus()
            Catch ex As Exception

            End Try
        ElseIf DgvEdit.Columns(e.ColumnIndex).Name = "Column2" Then
            Dele()
        End If

    End Sub
    Private Sub Dele()
        If Intr_Condi = False Then
            MsgBox("Offline mode ဖြင့် ဖျက်မရပါ")
            Exit Sub
        End If
        Try
            Dim d2 As Integer = MessageBox.Show("You want to staff profile?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim jsonObjectnew As New JObject()
                jsonObjectnew("RegAcNo") = RegAcNo
                jsonObjectnew("RegKey") = RegKey
                jsonObjectnew("Staff") = DgvEdit.CurrentRow.Cells(1).Value.ToString
                jsonObjectnew("AID") = DgvEdit.CurrentRow.Cells(2).Value.ToString
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/Del_Staff", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        CreateTBL_Off("Delete from TblStaff Where Staff = '" & txtOrgName.Text & "';")
                        SendNoti("", "Delete from TblStaff Where Staff = '" & txtOrgName.Text & "'«")
                        DgvEdit.Rows.Remove(DgvEdit.CurrentRow)
                    End If
                    txtOrgName.Text = ""
                    txtName.Text = ""
                    AID.Text = ""
                    txtName.Focus()
                    MsgBox(responseDictnew("message").ToString)
                End If
            End If
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    Private Sub Button4_Click_1(sender As Object, e As EventArgs) Handles Button4.Click
        Me.Close()
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        DoStaff()
    End Sub

    Private Sub DoStaff()
        txtName.Text = UnUsedRemove(txtName.Text)
        Dim sqLiteUpdate As String = ""
        If txtName.Text <> "" Then
            Dim jsonObjectnew As New JObject()
            jsonObjectnew("AID") = AID.Text
            jsonObjectnew("txtName") = txtName.Text
            jsonObjectnew("RegKey") = RegKey
            jsonObjectnew("RegAcNo") = RegAcNo
            jsonObjectnew("txtOrgName") = txtOrgName.Text
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/SalePerson_Add", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    sqLiteUpdate = responseDictnew("sqlite").ToString
                    If AID.Text = "" Then
                        Get_StaffName()
                        SendNoti("StaffName", "")
                    Else
                        If sqLiteUpdate <> "" Then
                            CreateTBL_Off(sqLiteUpdate.Replace("«", ";"))
                            SendNoti("", sqLiteUpdate)
                        End If
                    End If
                End If
                MsgBox(responseDictnew("message").ToString)
                loadDGV()
                txtOrgName.Text = ""
                txtName.Text = ""
                AID.Text = ""
                txtName.Focus()
            End If
        End If
    End Sub
    Private Sub txtName_KeyDown(sender As Object, e As KeyEventArgs) Handles txtName.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                DoStaff()
        End Select
    End Sub
End Class