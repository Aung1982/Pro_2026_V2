Imports Newtonsoft.Json.Linq

Public Class FrmSalePerson
    Private Sub DesignDGV(ByVal dgv As DataGridView)
        With dgv
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft11
            .ColumnHeadersDefaultCellStyle.Font = Ft11

            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(102, 102, 102)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(102, 102, 102)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(102, 102, 102)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White

            .AlternatingRowsDefaultCellStyle.BackColor = Color.White ' Color.WhiteSmoke

            .GridColor = Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.BackColor = Color.White ' Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.WhiteSmoke ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
            .RowTemplate.Height = 38
        End With
    End Sub
    Private Sub FrmStore_Load(sender As Object, e As EventArgs) Handles Me.Load
        loadDGV()
        DesignDGV(DgvEdit)
        Me.ControlBox = False
    End Sub

    Private Sub Edit_()
        'MenuStrip1.Hide()
        Try
            With FrmAddSalePerson
                .txtName.Text = DgvEdit.CurrentRow.Cells(0).Value
                .txtOrgName.Text = DgvEdit.CurrentRow.Cells(0).Value
                .AID.Text = DgvEdit.CurrentRow.Cells(1).Value
                .ShowDialog()
            End With
        Catch ex As Exception

        End Try
    End Sub


    Public Async Sub loadDGV()
        Try
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            dt = Await Api_DtTable("http://" & ApiUrl & "/api/Splesh/Get_StaffName/" & DbName & "/" & RegKey)
            Me.Cursor = Cursors.Arrow
            With DgvEdit
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 3
                    .Columns(0).DataPropertyName = "Staff"
                    .Columns(1).DataPropertyName = "AID"
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                End If
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button2.Click
        FrmAddSalePerson.txtOrgName.Text = ""
        FrmAddSalePerson.AID.Text = ""
        FrmAddSalePerson.ShowDialog()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Close()
    End Sub
    Private Sub DataGridView1_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DgvEdit.CellFormatting
        If e.RowIndex < 0 Then Exit Sub
        If DgvEdit.Columns(e.ColumnIndex).Name = "Column1" Then
            e.Value = My.Resources.Resources.book_in_dgv
            e.FormattingApplied = True
        End If
    End Sub
    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvEdit.CellClick
        If e.RowIndex < 0 Then Exit Sub
        If DgvEdit.Columns(e.ColumnIndex).Name = "Column1" Then
            Try
                Edit_()
            Catch ex As Exception

            End Try
        End If
    End Sub
End Class