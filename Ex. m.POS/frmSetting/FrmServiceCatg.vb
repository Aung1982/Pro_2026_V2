Imports System.Security.Cryptography
Imports Newtonsoft.Json.Linq

Public Class FrmServiceCatg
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

    Public Async Sub LoadServicesName()
        Try
            DGV_SrvName.Rows.Clear()
            Dim dt As New DataTable
            Me.Cursor = Cursors.WaitCursor
            dt = Await Api_DtTable(HttpPrefix & "/api/Setting/loadDGV_ServiceNew/" & DbName & "/" & RegKey)
            Me.Cursor = Cursors.Arrow
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                For j As Integer = 0 To dt.Rows().Count - 1
                    DGV_SrvName.Rows.Add()
                    With dt.Rows(j)
                        DGV_SrvName.Rows(j).Cells(0).Value = .Item("Row").ToString
                        DGV_SrvName.Rows(j).Cells(1).Value = .Item("SName").ToString
                        DGV_SrvName.Rows(j).Cells(2).Value = .Item("AID").ToString
                    End With
                Next
                DGV_SrvName.Columns(4).Visible = False
                DGV_SrvName.Columns(3).Visible = False
                DGV_SrvName.DefaultCellStyle.WrapMode = DataGridViewTriState.True
                DGV_SrvName.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        Me.Cursor = Cursors.Arrow
    End Sub

    Private Sub FrmServiceCatg_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(DGV_SrvName)
        LoadServicesName()
        txtName.Text = ""
        AID.Text = ""
        txtOName.Text = ""
        isUpdate = False
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        SaveUpdate()
    End Sub
    Private Sub SaveUpdate()
        txtName.Text = UnUsedRemove(txtName.Text)
        If txtName.Text = "" Then
            MsgBox("Fill Data!")
            Exit Sub
        End If
        'Dim M_Lite As String = ""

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
                isUpdate = True
                txtName.Text = ""
                AID.Text = ""
                txtOName.Text = ""
                AID.Text = ""
                LoadServicesName()
                txtName.Focus()
            End If
            MsgBox(responseDictnew("message").ToString)
        End If
    End Sub
    Private Sub Dele()
        Try
            Dim d2 As Integer = MessageBox.Show("You want to Delete?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim StSDrt As String = ""
                Dim AID_ As Integer = ChangeNumber(DGV_SrvName.CurrentRow.Cells(2).Value.ToString)
                Dim Name_ As String = DGV_SrvName.CurrentRow.Cells(1).Value.ToString
                If AID_ > 0 Then '
                    Dim jsonObjectnew As New JObject()
                    jsonObjectnew("AID") = AID_.ToString
                    jsonObjectnew("Name_") = Name_
                    jsonObjectnew("RegKey") = RegKey
                    jsonObjectnew("RegAcNo") = RegAcNo
                    Dim jsonToSendnew As String = jsonObjectnew.ToString() ' Sqlite ထဲက data ဖျက်ရန်ကျန်
                    Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/Dele_ServiceNew", jsonToSendnew)
                    If responseDictnew.ContainsKey("message") Then
                        If responseDictnew("std") = 0 Then
                            DGV_SrvName.Rows.Remove(DGV_SrvName.CurrentRow)
                            txtName.Text = ""
                            AID.Text = ""
                            txtOName.Text = ""
                            isUpdate = True
                            AID.Text = ""
                            txtName.Focus()
                        End If
                        MsgBox(responseDictnew("message").ToString)
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub DGV_SrvName_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DGV_SrvName.CellFormatting
        If e.RowIndex < 0 Then Exit Sub
        If DGV_SrvName.Columns(e.ColumnIndex).Name = "Column7" Then
            e.Value = My.Resources.Resources.Edit_last_edit
            e.FormattingApplied = True
        ElseIf DGV_SrvName.Columns(e.ColumnIndex).Name = "Column1" Then
            e.Value = My.Resources.Resources.delete_7_2026
            e.FormattingApplied = True
        End If
    End Sub
    Private Sub DGV_SrvName_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGV_SrvName.CellClick
        If e.RowIndex < 0 Then Exit Sub
        If DGV_SrvName.Columns(e.ColumnIndex).Name = "Column7" Then
            Try
                txtOName.Text = DGV_SrvName.CurrentRow.Cells(1).Value.ToString
                txtName.Text = DGV_SrvName.CurrentRow.Cells(1).Value.ToString
                AID.Text = DGV_SrvName.CurrentRow.Cells(2).Value
                txtName.Focus()
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        ElseIf DGV_SrvName.Columns(e.ColumnIndex).Name = "Column1" Then
            Dele()
        End If
    End Sub

    Private Sub txtName_KeyDown(sender As Object, e As KeyEventArgs) Handles txtName.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                SaveUpdate()
        End Select
    End Sub
End Class