Imports System.Data.SqlClient

Public Class FrmEditPPriceList
    Private Sub DesignDGV(ByVal dgv As DataGridView)
        With dgv
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft11
            .ColumnHeadersDefaultCellStyle.Font = Ft11

            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(153, 153, 153)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(153, 153, 153)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(153, 153, 153)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White

            .AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke

            .DefaultCellStyle.BackColor = Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub

    Private Sub FrmEditPPriceList_Load(sender As Object, e As EventArgs) Handles Me.Load
        DgvEdit.Columns(3).HeaderText = "ဝယ်ဈေး (" & Std_Currency & ")"
        If Std_Currency <> "" Then
            DgvEdit.Columns(3).Visible = True
            DgvEdit.Columns(4).Visible = True
        Else
            DgvEdit.Columns(3).Visible = False
            DgvEdit.Columns(4).Visible = False
        End If
        DesignDGV(DgvEdit)
        LoadDGV()
    End Sub
    Private Sub LoadDGV()
        Try
            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            da = New SqlDataAdapter("", conn)
            da.Fill(ds, "E")
            With DgvEdit
                .DataSource = Nothing
                If ds.Tables("E").Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 6
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "Price"
                    .Columns(3).DataPropertyName = "FPrice"
                    .Columns(4).DataPropertyName = "CrRate"
                    .Columns(5).DataPropertyName = "Store"
                    .DataSource = ds.Tables("E")
                End If
            End With
            Me.Cursor = Cursors.Arrow
        Catch Ex As Exception
            MsgBox("Error: " & Ex.Message)
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub
End Class