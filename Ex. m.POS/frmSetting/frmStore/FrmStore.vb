Imports Newtonsoft.Json.Linq
'Imports System.Reflection

Public Class FrmStore
    Private Sub DesignDGV(ByVal dgv As DataGridView)
        With dgv
            .RowTemplate.Height = 38
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft11
            .ColumnHeadersDefaultCellStyle.Font = Ft11

            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(125, 125, 125)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(125, 125, 125)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White ' Color.FromArgb(125, 125, 125)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White

            .AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 247, 247) '  Color.WhiteSmoke

            .GridColor = Color.FromArgb(190, 190, 190)
            .DefaultCellStyle.BackColor = Color.FromArgb(247, 247, 247) 'Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.White ' Color.FromArgb(247, 247, 247) ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub
    Private Sub FrmStore_Load(sender As Object, e As EventArgs) Handles Me.Load
        loadDGV()
        DesignDGV(DgvEdit)
    End Sub

    Public Sub loadDGV()
        Try
            Dim dt As DataTable
            dt = Api_DtTable("http://" & ApiUrl & "/api/Setting/loadDGV_Store/" & DbName & "/" & RegKey)
            'With DgvEdit
            '    .DataSource = Nothing
            '    If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
            '        .AutoGenerateColumns = False
            '        .ColumnCount = 4
            '        .Columns(0).DataPropertyName = "Row"
            '        .Columns(1).DataPropertyName = "Store"
            '        .Columns(2).DataPropertyName = "AID"
            '        .Columns(2).Visible = False
            '        .DataSource = dt
            '        .DefaultCellStyle.WrapMode = DataGridViewTriState.True
            '        .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders

            '    End If
            'End With
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                For j As Integer = 0 To dt.Rows().Count - 1
                    DgvEdit.Rows.Add()
                    With dt.Rows(j)
                        DgvEdit.Rows(j).Cells(0).Value = .Item("Row").ToString
                        DgvEdit.Rows(j).Cells(1).Value = .Item("Store").ToString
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

    Private Sub BtnDelivery_Click(sender As Object, e As EventArgs) Handles Button4.Click
        FrmAddStore.ShowDialog()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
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
                With FrmAddStore
                    If DgvEdit.CurrentRow.Cells(1).Value = "Main Store" Then
                        MsgBox("Main Store အား ပြင်/ဖျက် မရပါ။")
                        Exit Sub
                    End If
                    .txtStore.Text = DgvEdit.CurrentRow.Cells(1).Value
                    .txtOName.Text = DgvEdit.CurrentRow.Cells(1).Value
                    .AID.Text = DgvEdit.CurrentRow.Cells(2).Value
                    .ShowDialog()
                End With
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If
    End Sub
End Class