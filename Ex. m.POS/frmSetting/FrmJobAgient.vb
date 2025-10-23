Imports System.Data.SqlClient
Imports System.IO
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.Window

Public Class FrmJobAgient
    'Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
    '    If MultiDbScheduler.DbList.Count = 0 Then
    '        MessageBox.Show("Please configure database list first.")
    '        Exit Sub
    '    End If

    '    Dim result = MessageBox.Show("Run Daily (sp_ClosingStock) for all DBs now?", "Confirm", MessageBoxButtons.YesNo)
    '    If result = DialogResult.Yes Then
    '        MultiDbScheduler.RunAllDatabases("Daily")
    '        MessageBox.Show("Daily SPs started (check log in TblJobHistory).")
    '    End If
    'End Sub

    'Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
    '    If MultiDbScheduler.DbList.Count = 0 Then
    '        MessageBox.Show("Please configure database list first.")
    '        Exit Sub
    '    End If

    '    Dim result = MessageBox.Show("Run Monthly (sp_InsertMonthlyTiralJob) for all DBs now?", "Confirm", MessageBoxButtons.YesNo)
    '    If result = DialogResult.Yes Then
    '        MultiDbScheduler.RunAllDatabases("Monthly")
    '        MessageBox.Show("Monthly SPs started (check log in TblJobHistory).")
    '    End If
    'End Sub

    Private Sub LoadLogs()
        Try
            ' //GetLogsJob
            Dim dt As New DataTable()
            dt = Api_DtTable("http://" & ApiUrl & "/api/OffReg/GetLogsJob/" & cmbJobType.Text)
            DgvLog.DataSource = dt
            'If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then

            'End If
            ' Row color by status
            For Each row As DataGridViewRow In DgvLog.Rows
                Dim status As String = row.Cells("Status").Value.ToString()
                If status = "Error" Then
                    row.DefaultCellStyle.BackColor = Color.MistyRose
                ElseIf status = "Success" Then
                    row.DefaultCellStyle.BackColor = Color.Honeydew
                End If
            Next
        Catch ex As Exception
            MessageBox.Show("Error loading logs: " & ex.Message)
        End Try
    End Sub
    Private Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        Try
            Dim dt As DataTable = TryCast(DgvLog.DataSource, DataTable)
            If dt Is Nothing OrElse dt.Rows.Count = 0 Then
                MessageBox.Show("No records to export.")
                Exit Sub
            End If

            Dim filePath As String = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                                                  "JobHistory_" & DateTime.Now.ToString("yyyyMMdd_HHmm") & ".csv")

            Using sw As New StreamWriter(filePath, False, System.Text.Encoding.UTF8)
                ' Header
                sw.WriteLine(String.Join(",", dt.Columns.Cast(Of DataColumn).Select(Function(c) c.ColumnName)))
                ' Rows
                For Each r As DataRow In dt.Rows
                    sw.WriteLine(String.Join(",", r.ItemArray.Select(Function(o) """" & o.ToString().Replace("""", "'") & """")))
                Next
            End Using

            MessageBox.Show("Exported to: " & filePath)
        Catch ex As Exception
            MessageBox.Show("Export error: " & ex.Message)
        End Try
    End Sub
    Private Sub FrmJobHistory_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadLogs()
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadLogs()
    End Sub

    Private Sub cmbJobType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbJobType.SelectedIndexChanged
        LoadLogs()
    End Sub
End Class