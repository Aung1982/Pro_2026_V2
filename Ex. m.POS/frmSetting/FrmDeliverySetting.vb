Imports Newtonsoft.Json.Linq

Public Class FrmDeliverySetting
    Public isUpdate As Boolean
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

    Public Async Sub LoadDeli()
        Try
            DgvDeli.Rows.Clear()
            Me.Cursor = Cursors.WaitCursor
            Dim dt As DataTable
            dt = Await Api_DtTable(HttpPrefix & "/api/Setting/LoadDeli/" & DbName & "/" & RegKey)
            Me.Cursor = Cursors.Arrow
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                For j As Integer = 0 To dt.Rows().Count - 1
                    DgvDeli.Rows.Add()
                    With dt.Rows(j)
                        DgvDeli.Rows(j).Cells(0).Value = .Item("Row").ToString
                        DgvDeli.Rows(j).Cells(1).Value = .Item("DName").ToString
                        DgvDeli.Rows(j).Cells(2).Value = .Item("PhNo").ToString
                        DgvDeli.Rows(j).Cells(3).Value = .Item("AID").ToString
                        'DgvDeli.Rows(j).Cells(3).Value = .Item("Address").ToString
                        'DgvDeli.Rows(j).Cells(4).Value = .Item("Town").ToString
                        'DgvDeli.Rows(j).Cells(5).Value = .Item("OAmt").ToString
                    End With
                Next
                DgvDeli.DefaultCellStyle.WrapMode = DataGridViewTriState.True
                DgvDeli.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
            End If
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
        Me.Cursor = Cursors.Arrow
    End Sub

    Private Sub SaveAndUpdate()
        txtDelivery.Text = UnUsedRemove(txtDelivery.Text)
        txtPhNo.Text = UnUsedRemove(txtPhNo.Text)

        Dim sqLiteUpdate As String = ""
        If txtDelivery.Text = "" Then
            MsgBox("Fill Data!")
            Exit Sub
        End If
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("AID") = AID.Text
        jsonObjectnew("txtName") = txtDelivery.Text
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("txtPhNo") = txtPhNo.Text
        jsonObjectnew("txtAddress") = "" ' txtAddress.Text
        jsonObjectnew("bAmt") = "0" ' bAmt.ToString
        jsonObjectnew("txtOrgName") = txtOName.Text
        jsonObjectnew("RegAcNo") = RegAcNo
        jsonObjectnew("txtTown") = "" ' txtTown.Text
        jsonObjectnew("isOpening") = "0"
        jsonObjectnew("cboDivision") = ""
        jsonObjectnew("txtRemark") = ""
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/Deli_Add", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                isUpdate = True
                sqLiteUpdate = responseDictnew("sqlite").ToString
                If sqLiteUpdate <> "" Then
                    CreateTBL_Off(sqLiteUpdate.Replace("«", ";"))
                    SendNoti("", sqLiteUpdate)
                End If
                LoadDeli()
            End If
            txtClrs()
            MsgBox(responseDictnew("message").ToString)
            txtDelivery.Focus()
        End If

    End Sub

    Private Sub FrmAddDeli_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        Dim aid_ As Integer = ChangeNumber(AID.Text)
        If aid_ = 0 Then
            Get_Deli()
            SendNoti("Deli", "")
        End If
        txtClrs()
    End Sub
    Private Sub DeleteDelivery()
        If Intr_Condi = False Then
            MsgBox("Offline mode ဖြင့် ဖျက်မရပါ")
            Exit Sub
        End If
        Try
            Dim d2 As Integer = MessageBox.Show("You want to deli profile?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim jsonObjectnew As New JObject()
                jsonObjectnew("RegAcNo") = RegAcNo
                jsonObjectnew("RegKey") = RegKey
                jsonObjectnew("title") = DgvDeli.CurrentRow.Cells(1).Value.ToString ' txtOrgName.Text ' 
                jsonObjectnew("AID") = DgvDeli.CurrentRow.Cells(3).Value.ToString
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/Del_Profile", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        isUpdate = True
                        CreateTBL_Off("Delete from TblDProfile Where AID = '" & AID.Text & "';" &
                                      "Delete from TblDMenProfile Where DAID = '" & AID.Text & "';")
                        DgvDeli.Rows.Remove(DgvDeli.CurrentRow)
                    End If
                    MsgBox(responseDictnew("message").ToString)
                    txtClrs()
                    txtDelivery.Focus()
                End If
            End If
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    Public Sub txtClrs()
        txtDelivery.Text = ""
        txtPhNo.Text = ""
        AID.Text = ""
        txtOName.Text = ""
    End Sub

    Private Sub DgvDeli_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DgvDeli.CellFormatting
        If e.RowIndex < 0 Then Exit Sub
        If DgvDeli.Columns(e.ColumnIndex).Name = "Column8" Then
            e.Value = My.Resources.Resources.Edit_last_edit
            e.FormattingApplied = True
        ElseIf DgvDeli.Columns(e.ColumnIndex).Name = "Column1" Then
            e.Value = My.Resources.Resources.delete_7_2026
            e.FormattingApplied = True
        End If
    End Sub
    Private Sub DgvDeli_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvDeli.CellClick
        If e.RowIndex < 0 Then Exit Sub
        If DgvDeli.Columns(e.ColumnIndex).Name = "Column8" Then
            Try
                txtOName.Text = DgvDeli.CurrentRow.Cells(1).Value.ToString
                txtDelivery.Text = DgvDeli.CurrentRow.Cells(1).Value.ToString
                txtPhNo.Text = DgvDeli.CurrentRow.Cells(2).Value.ToString
                AID.Text = DgvDeli.CurrentRow.Cells(3).Value
                txtDelivery.Focus()
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        ElseIf DgvDeli.Columns(e.ColumnIndex).Name = "Column1" Then
            DeleteDelivery()
        End If
    End Sub

    Private Sub txtDelivery_KeyDown(sender As Object, e As KeyEventArgs) Handles txtDelivery.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                SaveAndUpdate()
        End Select
    End Sub

    Private Sub FrmDeliverySetting_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(DgvDeli)
        LoadDeli()
        txtClrs()
        isUpdate = False
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        SaveAndUpdate()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Me.Close()
    End Sub
End Class