Imports System.Data.SqlClient
Public Class UCSet_ULog
    Public Shared U As UCSet_ULog
    Public Shared Dgv_Acc As DataGridView
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub LoadIni()
        DgvLog.DefaultCellStyle.Font = Ft9b
        DgvLog.ColumnHeadersDefaultCellStyle.Font = Ft9b

        Dgv_Acc = Me.DgvLog
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        ReportSellByDate(" Where Date BETWEEN '" & txtSDate.Text & "' AND '" & txtEDate.Text & "'")
    End Sub
    Public Sub ReportSellByDate(ByVal v1 As String)
        Try
            'TblLog Action,Date,DTime,Remark,Usr
            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            Dim Sq_ As String = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,Action,Date,DTime,Remark,Usr from TblLog " & v1 & " Order By AID DESC"
            da = New SqlDataAdapter(Sq_, conn)
            da.Fill(ds, "E")
            With DgvLog
                .DataSource = Nothing
                If ds.Tables("E").Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 6
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "Date"
                    .Columns(2).DataPropertyName = "DTime"
                    .Columns(3).DataPropertyName = "Action"
                    .Columns(4).DataPropertyName = "Usr"
                    .Columns(5).DataPropertyName = "Remark"
                    .DataSource = ds.Tables("E")
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft9b
                End If
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
End Class
