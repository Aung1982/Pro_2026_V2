Imports System.Data.SqlClient
Imports Newtonsoft.Json.Linq
Imports System.Security.Cryptography
Imports System.Security.Policy
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar

Public Class frmPurchaseUnit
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
        Try
            With FrmAddPUnit
                .txtUnit.Text = DgvEdit.CurrentRow.Cells(1).Value
                .txtOName.Text = DgvEdit.CurrentRow.Cells(1).Value
                .AID.Text = DgvEdit.CurrentRow.Cells(2).Value
                .ShowDialog()
            End With

        Catch ex As Exception

        End Try
    End Sub
    Private Sub DgvEdit_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvEdit.CellDoubleClick
        Edit_()
    End Sub


    Public Async Sub loadDGV()
        Try

            Dim dt As DataTable
            dt = Await Api_DtTable("http://" & ApiUrl & "/api/Stock/loadDGVPurchaseUnit/" & DbName & "/" & RegKey)
            With DgvEdit
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 3
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "UName"
                    .Columns(2).DataPropertyName = "AID"
                    .Columns(2).Visible = False
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders

                End If
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button3.Click
        FrmAddPUnit.ShowDialog()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub

    Private Sub frmPurchaseUnit_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        'Get_CloudPUnit()
    End Sub
End Class