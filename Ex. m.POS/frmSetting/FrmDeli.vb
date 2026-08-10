Imports System.Data.SqlClient
Imports Newtonsoft.Json.Linq

Public Class FrmDeli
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
    Private Sub FrmDeli_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(DgvMen)
        isUpdate = False
        LoadDeli()
    End Sub

    Public Async Sub LoadDeli()
        Try

            Me.Cursor = Cursors.WaitCursor
            Dim dt As DataTable
            dt = Await Api_DtTable(HttpPrefix & "/api/Setting/LoadDeli/" & DbName & "/" & RegKey)
            Me.Cursor = Cursors.Arrow
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                cboFindDelivery.DataSource = dt
                cboFindDelivery.DisplayMember = "DName"

                cboSaveDelivery.DataSource = dt
                cboSaveDelivery.DisplayMember = "DName"
            End If
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
        Me.Cursor = Cursors.Arrow
    End Sub

    Public Async Sub LoadDeliMen(ByVal Delivery As String) 'LoadDeliMen_2026
        Try
            lblSearchType.Text = Delivery
            DgvMen.Rows.Clear()
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("Delivery") = Delivery
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("Setting/LoadDeliMen_2026", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            'Dim dt As DataTable
            'Me.Cursor = Cursors.WaitCursor
            'dt = Await Api_DtTable(HttpPrefix & "/api/Setting/LoadDeliMen/" & DbName & "/" & RegKey & "/" & DAID)
            'Me.Cursor = Cursors.Arrow
            'DgvMen.Rows.Clear()
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                For j As Integer = 0 To dt.Rows().Count - 1
                    DgvMen.Rows.Add()
                    With dt.Rows(j)
                        DgvMen.Rows(j).Cells(0).Value = .Item("Row").ToString
                        DgvMen.Rows(j).Cells(1).Value = .Item("MName").ToString
                        DgvMen.Rows(j).Cells(2).Value = .Item("PhNo").ToString
                        DgvMen.Rows(j).Cells(3).Value = .Item("AID").ToString

                        DgvMen.Rows(j).Cells(5).Value = .Item("IDNo").ToString
                        DgvMen.Rows(j).Cells(6).Value = .Item("Delivery").ToString
                        DgvMen.Rows(j).Cells(7).Value = .Item("DAID").ToString
                    End With
                Next
                DgvMen.DefaultCellStyle.WrapMode = DataGridViewTriState.True
                DgvMen.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
            End If
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub DgvMen_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DgvMen.CellFormatting
        If e.RowIndex < 0 Then Exit Sub
        If DgvMen.Columns(e.ColumnIndex).Name = "Column9" Then
            e.Value = My.Resources.Resources.Edit_last_edit
            e.FormattingApplied = True
        ElseIf DgvMen.Columns(e.ColumnIndex).Name = "Column10" Then
            e.Value = My.Resources.Resources.delete_7_2026
            e.FormattingApplied = True
        End If
    End Sub
    Private Async Sub DgvMen_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvMen.CellClick
        If e.RowIndex < 0 Then Exit Sub
        If DgvMen.Columns(e.ColumnIndex).Name = "Column9" Then
            If Intr_Condi = False Then
                MsgBox("Offline mode ဖြင့် ပြင်မရပါ")
                Exit Sub
            End If
            Try
                'Row,AID,DAID,IDNo,MName,PhNo,Town
                'With FrmAddDeliMen
                Dim dt As DataTable
                    Me.Cursor = Cursors.WaitCursor
                    dt = Await Api_DtTable(HttpPrefix & "/api/Setting/Edit_DMen/" & DbName & "/" & DgvMen.CurrentRow.Cells(5).Value & "/" & RegKey)
                    Me.Cursor = Cursors.Arrow
                    If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    txtName.Text = dt.Rows(0).Item("MName").ToString
                    txtPhNo.Text = dt.Rows(0).Item("PhNo").ToString
                    txtIDNo.Text = dt.Rows(0).Item("IDNo").ToString
                    txtOrgName.Text = dt.Rows(0).Item("MName").ToString
                    'txtTown.Text = dt.Rows(0).Item("Town").ToString
                    AID.Text = dt.Rows(0).Item("AID").ToString
                    cboSaveDelivery.Text = dt.Rows(0).Item("Delivery").ToString
                    cboSaveDelivery.SelectedText = dt.Rows(0).Item("Delivery").ToString
                    'DAID.Text = dt.Rows(0).Item("DAID").ToString
                    '.ShowDialog()
                    'LoadDeli()
                    Exit Sub
                    End If
                'End With
            Catch ex As Exception
                Me.Cursor = Cursors.Arrow
                MsgBox("Error: " & ex.Message)
            End Try
        ElseIf DgvMen.Columns(e.ColumnIndex).Name = "Column10" Then
            Delete_Rider()
        End If
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Me.Close()
    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        With FrmServiceCatg
            .ShowDialog()
            If .isUpdate Then
                LoadDeli()
            End If
        End With
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        SaveAndUpdate()
    End Sub

    Private Sub SaveAndUpdate()
        Try
            txtName.Text = UnUsedRemove(txtName.Text)
            txtPhNo.Text = UnUsedRemove(txtPhNo.Text)
            txtIDNo.Text = UnUsedRemove(txtIDNo.Text)

            Dim sqLiteUpdate As String = ""
            If cboSaveDelivery.Text = "" Then
                MsgBox("Delivery ရွေးချယ်ပါ!")
                Exit Sub
            End If
            If txtName.Text = "" Then
                MsgBox("အမည် ထည့်ပါ")
                Exit Sub
            End If
            Dim jsonObjectnew As New JObject()
            jsonObjectnew("AID") = AID.Text
            jsonObjectnew("Delivery") = cboSaveDelivery.Text
            jsonObjectnew("txtName") = txtName.Text
            jsonObjectnew("RegKey") = RegKey
            jsonObjectnew("txtPhNo") = txtPhNo.Text
            jsonObjectnew("txtIDNo") = txtIDNo.Text
            jsonObjectnew("txtOrgName") = txtOrgName.Text
            jsonObjectnew("RegAcNo") = RegAcNo
            jsonObjectnew("txtTown") = "" ' txtTown.Text
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Me.Cursor = Cursors.WaitCursor
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/DeliMen_Add_2026", jsonToSendnew)
            Me.Cursor = Cursors.Arrow
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    isUpdate = True
                    sqLiteUpdate = responseDictnew("sqlite").ToString
                    If sqLiteUpdate <> "" Then
                        CreateTBL_Off(sqLiteUpdate.Replace("«", ";"))
                    End If
                End If
                MsgBox(responseDictnew("message").ToString)
                txtClrs()

                LoadDeliMen(cboSaveDelivery.Text)
                txtIDNo.Focus()
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub Delete_Rider()
        If Intr_Condi = False Then
            MsgBox("Offline mode ဖြင့် ဖျက်မရပါ")
            Exit Sub
        End If
        Try
            Dim d2 As Integer = MessageBox.Show("You want to delivery men profile?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim jsonObjectnew As New JObject()
                jsonObjectnew("RegAcNo") = RegAcNo
                jsonObjectnew("RegKey") = RegKey
                jsonObjectnew("title") = txtOrgName.Text ' DgvMen.CurrentRow.Cells(2).Value.ToString
                jsonObjectnew("AID") = AID.Text ' DgvMen.CurrentRow.Cells(5).Value.ToString
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/Del_DMen", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        isUpdate = True
                        CreateTBL_Off("Delete from TblDMenProfile Where AID = '" & AID.Text & "';")
                        'SendNoti("", "Delete from TblDMenProfile Where AID = '" & AID.Text & "'«")
                        DgvMen.Rows.Remove(DgvMen.CurrentRow)
                        txtClrs()
                        txtIDNo.Focus()
                    End If
                    MsgBox(responseDictnew("message").ToString)
                End If
            End If
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
        Me.Cursor = Cursors.WaitCursor
        Me.Close()
    End Sub
    Public Sub txtClrs()
        txtIDNo.Text = ""
        txtName.Text = ""
        txtPhNo.Text = ""
        AID.Text = ""
        txtOrgName.Text = ""
    End Sub
    Private Sub txtPhNo_KeyDown(sender As Object, e As KeyEventArgs) Handles txtPhNo.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                SaveAndUpdate()
        End Select
    End Sub

    'Private Sub FrmDeli_Closed(sender As Object, e As EventArgs) Handles Me.Closed
    Private Sub FrmServicesSetting_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        If isUpdate Then
            Get_DeliMen()
            SendNoti("DeliMen", "")
        End If
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        If cboFindDelivery.Text Then
            MsgBox("Select Delivery!")
            Exit Sub
        End If
        LoadDeliMen(cboFindDelivery.Text)
    End Sub
End Class