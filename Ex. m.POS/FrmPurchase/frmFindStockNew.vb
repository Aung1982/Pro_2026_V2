Imports System.ComponentModel
Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq

Public Class frmFindStockNew
    Dim Cls As UCSale = New UCSale
    Public SelectBCode As String
    Public StName As String
    Private _toolTip As New ToolTip()
    Private dt As DataTable
    Private SLiteQry As String

    Private Sub FrmSerchStockItem_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SelectBCode = ""
        TxtName.Text = ""
        cboSearchType.SelectedIndex = 0
        DesignDGV(DGVStock)
        DesignDGV(DataGridView2)
        _toolTip.Active = True
        _toolTip.AutoPopDelay = 5000
        _toolTip.IsBalloon = True
        _toolTip.InitialDelay = 100
        _toolTip.ToolTipIcon = ToolTipIcon.Info

        If x_VrInPoint = True Then
            DGVStock.Columns(6).DefaultCellStyle.Format = "N2"
            DGVStock.Columns(7).DefaultCellStyle.Format = "N2"
            DGVStock.Columns(8).DefaultCellStyle.Format = "N2"
        Else
            DGVStock.Columns(6).DefaultCellStyle.Format = "N0"
            DGVStock.Columns(7).DefaultCellStyle.Format = "N0"
            DGVStock.Columns(8).DefaultCellStyle.Format = "N0"
        End If

        'If is_SalePPrice Then
        '    DGVStock.Columns(5).Visible = True
        'Else
        '    DGVStock.Columns(5).Visible = False
        'End If
        If chkStockQty.Checked Then
            DGVStock.Columns(4).Visible = True
        Else
            DGVStock.Columns(4).Visible = False
        End If
        If chkPrice1.Checked Then
            DGVStock.Columns(6).Visible = True
        Else
            DGVStock.Columns(6).Visible = False
        End If
        If chkPrice2.Checked Then
            DGVStock.Columns(7).Visible = True
            DGVStock.Columns(8).Visible = True
        Else
            DGVStock.Columns(7).Visible = False
            DGVStock.Columns(8).Visible = False
        End If
        If is_SalePPrice = False Then
            DGVStock.Columns(5).Visible = False
        ElseIf chkPPrice.Checked Then
            DGVStock.Columns(5).Visible = True
        Else
            DGVStock.Columns(5).Visible = False
        End If
        Panel3.Visible = False
    End Sub
    Private Sub TxtName_TextChanged(sender As Object, e As EventArgs) Handles TxtName.TextChanged
        If TxtName.Text <> "" Then
            Panel3.Visible = True
            Dim Sq_ As String = ""
            Select Case cboSearchType.SelectedIndex
                Case 0
                    Sq_ = " Where UPPER(StockName) like UPPER('" & TxtName.Text & "%') and UPPER(Store) = UPPER('" & StName & "')"
                Case 3
                    Sq_ = "Where UPPER(SrtSName) like UPPER('%" & TxtName.Text & "%') and UPPER(Store) = UPPER('" & StName & "')"
                Case 1
                    Sq_ = " Where UPPER(Barcode) like UPPER('" & TxtName.Text & "%') and UPPER(Store) = UPPER('" & StName & "')"
                Case 2
                    Sq_ = " Where UPPER(Catg) like UPPER('" & TxtName.Text & "%') and UPPER(Store) = UPPER('" & StName & "')"
            End Select
            Find_List(Sq_)
        Else
            Panel3.Visible = False
        End If
        'End If

    End Sub
    Private Async Sub LoadDGV_Cloud(ByVal b_ As String, ByVal s_ As String, ByVal c_ As String)
        Try
            Me.Cursor = Cursors.WaitCursor
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("Barcode") = b_
            jsonObject("Store") = StName
            jsonObject("StockName") = s_
            jsonObject("Catg") = c_
            Dim jsonToSend As String = jsonObject.ToString()
            'Dim dt As DataTable
            Dim api As ApiResult = Await PostJsonToApi_DT("Sale/SearchStockItem_New", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            With DGVStock
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 9
                    .Columns(0).DataPropertyName = "colNo"
                    .Columns(1).DataPropertyName = "colBarcode"
                    .Columns(2).DataPropertyName = "colName"
                    .Columns(3).DataPropertyName = "colCatg"
                    .Columns(4).DataPropertyName = "colQty"
                    .Columns(5).DataPropertyName = "PurchseRate"
                    .Columns(6).DataPropertyName = "SPrice1"
                    .Columns(7).DataPropertyName = "SPrice2"
                    .Columns(8).DataPropertyName = "SPrice3"
                    'Dim R As DataRow = dt.NewRow
                    'Dim r1 As Double = dt.Compute("SUM(Qty)", "")
                    'Dim r2 As Double = dt.Compute("SUM(SPrice1)", "")

                    'R("Store") = "Total"
                    'R("Qty") = Math.Round(r1, 2)
                    'dt.Rows.Add(R)
                    .DataSource = dt

                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    'If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                End If
            End With
            'If chkStock.Checked = False Then
            '    ChkVisi(False)
            'Else
            '    ChkVisi(True)
            '    Visi_Std()
            'End If
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
        End Try
        Me.Cursor = Cursors.Arrow
    End Sub
    Private Sub TxtName_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles TxtName.KeyDown
        Try
            Select Case e.KeyData
                Case Keys.Enter
                    Panel3.Visible = False
                    If TxtName.Text <> "" Then
                        Dim b_ As String = ""
                        Dim s_ As String = ""
                        Dim c_ As String = ""
                        Select Case cboSearchType.SelectedIndex
                            Case 0
                                s_ = TxtName.Text
                            Case 1
                                b_ = TxtName.Text
                            Case 2
                                c_ = TxtName.Text
                        End Select
                        LoadDGV_Cloud(b_, s_, c_)
                    Else
                        MsgBox("fill data!")
                    End If
                Case Keys.Tab
                    DGVStock.Focus()
                Case Keys.Down
                    If Panel3.Visible = True And DataGridView2.RowCount > 1 Then
                        DataGridView2.Focus()
                        DataGridView2.Rows(0).Selected = True
                    End If
            End Select
        Catch ex As Exception

        End Try
    End Sub
    'New Adding
    Private Sub Find_List(ByVal v1 As String)
        Try
            DataGridView2.Rows.Clear()
            Dim ds As New DataSet
            ds = New DataSet()
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select * From TblStock " & v1 & " LIMIT 100", con_off)
            da.Fill(ds, "A")
            If ds.Tables("A").Rows().Count > 0 Then
                For j As Integer = 0 To ds.Tables("A").Rows().Count - 1
                    DataGridView2.Rows.Add()
                    With ds.Tables("A").Rows(j)
                        DataGridView2.Rows(j).Cells(0).Value = .Item("Barcode").ToString
                        DataGridView2.Rows(j).Cells(1).Value = .Item("StockName").ToString
                        DataGridView2.Rows(j).Cells(2).Value = .Item("Catg").ToString
                        DataGridView2.Rows(j).Height = 25
                    End With
                Next
            Else
                Panel3.Visible = False
            End If
        Catch ex As Exception
            MsgBox("Error : " & ex.Message)
        End Try
    End Sub
    Private Sub DataGridView2_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView2.CellDoubleClick
        Try
            If TxtName.Text <> "" Then
                LoadDGV_Cloud(DataGridView2.CurrentRow.Cells(0).Value.ToString, "", "")
            Else
                MsgBox("fill data!")
            End If

        Catch ex As Exception
        End Try
        Panel3.Visible = False
    End Sub
    Private Sub DataGridView2_KeyDown(sender As Object, e As KeyEventArgs) Handles DataGridView2.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                If TxtName.Text <> "" Then
                    LoadDGV_Cloud(DataGridView2.CurrentRow.Cells(0).Value.ToString, "", "")
                Else
                    MsgBox("fill data!")
                End If
                Panel3.Visible = False
            Case Keys.Up
                If Panel3.Visible = True And DataGridView2.RowCount > 1 And DataGridView2.CurrentRow.Index = 0 Then
                    TxtName.Focus()
                End If
        End Select
    End Sub
    Private Sub DataGridView1_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DGVStock.CellDoubleClick
        Try
            SelectBCode = DGVStock.CurrentRow.Cells(1).Value.ToString
            Me.Close()
        Catch ex As Exception
        End Try
    End Sub
    Private Sub DataGridView1_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles DGVStock.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                SelectBCode = DGVStock.CurrentRow.Cells(1).Value.ToString
                Me.Close()
            Case Keys.Up
                If DGVStock.RowCount > 1 And DGVStock.CurrentRow.Index = 0 Then
                    TxtName.Focus()
                End If
        End Select
    End Sub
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
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(247, 247, 247) ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
            .RowTemplate.Height = 38

            .RowHeadersVisible = False
            .AllowUserToAddRows = False
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        End With
    End Sub

    Private Sub chkStockQty_CheckedChanged(sender As Object, e As EventArgs) Handles chkStockQty.CheckedChanged
        If chkStockQty.Checked Then
            DGVStock.Columns(4).Visible = True
        Else
            DGVStock.Columns(4).Visible = False
        End If
    End Sub
    Private Sub chkPrice1_CheckedChanged(sender As Object, e As EventArgs) Handles chkPrice1.CheckedChanged
        If chkPrice1.Checked Then
            DGVStock.Columns(6).Visible = True
        Else
            DGVStock.Columns(6).Visible = False
        End If
    End Sub

    Private Sub chkPrice2_CheckedChanged(sender As Object, e As EventArgs) Handles chkPrice2.CheckedChanged
        If chkPrice2.Checked Then
            DGVStock.Columns(7).Visible = True
            DGVStock.Columns(8).Visible = True
        Else
            DGVStock.Columns(7).Visible = False
            DGVStock.Columns(8).Visible = False
        End If
    End Sub

    Private Sub chkPPrice_CheckedChanged(sender As Object, e As EventArgs) Handles chkPPrice.CheckedChanged
        If is_SalePPrice = False Then
            DGVStock.Columns(5).Visible = False
        ElseIf chkPPrice.Checked Then
            DGVStock.Columns(5).Visible = True
        Else
            DGVStock.Columns(5).Visible = False
        End If

    End Sub
End Class
