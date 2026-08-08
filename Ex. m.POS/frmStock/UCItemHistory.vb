Imports System.Data.SQLite
Imports System.Drawing.Printing
Imports System.Threading
Imports Newtonsoft.Json.Linq

Public Class UCItemHistory
    Dim U As UCItemHistory
    Public Shared Dgv_history, Dgv_His2 As DataGridView
    Dim Sr_Type As String
    Private GridPrinter As DataGridPrinter
    Public Sub New()
        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
            Exit Sub
        End If
        InitializeComponent()
        U = Me
    End Sub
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
            .RowTemplate.Height = 68
        End With
    End Sub

    Public Sub LoadIni()
        CtrlAdd()
        lblSearchInfo.Text = ""
        'AddComboNormal()
    End Sub
    Private Sub UCItemHistory_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(DgvHis2)
        DesignDGV(DgvHistory)
        LoadIni()
    End Sub
    'Public Sub AddComboNormal()
    '    AllStoreLoad()
    'End Sub

    Public Sub Find_StockHistory(ByVal HistoryStore As String, ByVal DoType As String, ByVal SerchData As String)
        Me.Cursor = Cursors.WaitCursor
        Try
            Dgv_His2.Rows.Clear()
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("LoginStore") = HistoryStore ' CboHistoryStore.Text
            jsonObject("cboDoType") = DoType 'cboDoTypeHistory.Text
            jsonObject("CboBlcSerch") = SerchData ' CboSerchHistory.Text
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Stock/SearchStk_For_History", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                With FrmNoData
                    .data_ = api.ErrorCode
                    .ShowDialog()
                End With
                Exit Sub
            End If
            If dt.Rows.Count > 0 Then
                lblSearchInfo.Text = HistoryStore & " " & DoType & " " & SerchData
                With Dgv_His2
                    For j As Integer = 0 To dt.Rows().Count - 1
                        .Rows.Add()
                        .Rows(j).Cells(0).Value = j + 1
                        .Rows(j).Cells(1).Value = dt.Rows(j).Item("Barcode").ToString
                        .Rows(j).Cells(2).Value = dt.Rows(j).Item("StockName").ToString
                        .Rows(j).Cells(3).Value = dt.Rows(j).Item("Catg")
                        .Rows(j).Cells(4).Value = dt.Rows(j).Item("SubCatg")
                        .Rows(j).Cells(5).Value = dt.Rows(j).Item("BrdnName").ToString
                        .Rows(j).Cells(6).Value = dt.Rows(j).Item("Store").ToString
                        .Rows(j).Cells(7).Value = dt.Rows(j).Item("UName").ToString
                        .Rows(j).Cells(8).Value = dt.Rows(j).Item("AID").ToString
                    Next
                End With
            End If
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            With FrmNoData
                .data_ = (ex.Message)
                .ShowDialog()
            End With

        End Try
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        FindHistory_2.ShowDialog()
    End Sub
    Public Sub CtrlAdd()
        Dgv_history = Me.DgvHistory
        Dgv_His2 = Me.DgvHis2

        RemoveHandler Dgv_His2.CellFormatting, AddressOf Dgv_His2_CellFormatting
        RemoveHandler Dgv_His2.CellClick, AddressOf Dgv_His2_CellClick

        AddHandler Dgv_His2.CellFormatting, AddressOf Dgv_His2_CellFormatting
        AddHandler Dgv_His2.CellClick, AddressOf Dgv_His2_CellClick

    End Sub
    Private Sub Dgv_His2_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) 'Handles DgvVr.CellFormatting
        If e.RowIndex < 0 Then Exit Sub
        If Dgv_His2.Columns(e.ColumnIndex).Name = "Column5" Then
            e.Value = My.Resources.Resources.details_in_dgv
            e.FormattingApplied = True
        End If
    End Sub
    Private Sub Dgv_His2_CellClick(sender As Object, e As DataGridViewCellEventArgs) 'Handles DgvVr.CellClick
        If e.RowIndex < 0 Then Exit Sub
        If Dgv_His2.Columns(e.ColumnIndex).Name = "Column5" Then
            StockHistory()
        End If
    End Sub
    Public Async Sub StockHistory()
        Try
            Dim bcode As String = Dgv_His2.CurrentRow.Cells(1).Value.ToString
            Dim store As String = Dgv_His2.CurrentRow.Cells(6).Value.ToString
            lblStockName.Text = Dgv_His2.CurrentRow.Cells(2).Value.ToString

            Dgv_history.Rows.Clear()
            Dim InQty As Double = 0
            Dim OutQty As Double = 0
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("Store") = store
            jsonObject("Barcode") = bcode
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("Stock/StockHistory_2", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                With FrmNoData
                    .data_ = api.ErrorCode
                    .ShowDialog()
                End With
                Exit Sub
            End If
            If dt.Rows.Count > 0 Then
                Dim dv As New DataView(dt)
                dv.Sort = "IDate  DESC"   ' Column နာမည်
                Dim sortedDt As DataTable = dv.ToTable()
                With Dgv_history
                    .Rows.Clear()
                    If sortedDt IsNot Nothing AndAlso sortedDt.Rows.Count > 0 Then
                        For j As Integer = 0 To sortedDt.Rows().Count - 1
                            Dgv_history.Rows.Add()
                            With sortedDt.Rows(j)
                                Dgv_history.Rows(j).Cells(0).Value = j + 1
                                Dgv_history.Rows(j).Cells(1).Value = .Item("IDate").ToString
                                Dgv_history.Rows(j).Cells(2).Value = .Item("TranType").ToString
                                Dgv_history.Rows(j).Cells(3).Value = .Item("InQty")
                                Dgv_history.Rows(j).Cells(4).Value = .Item("OutQty")
                                Dgv_history.Rows(j).Cells(5).Value = .Item("UName").ToString
                                InQty += .Item("InQty")
                                OutQty += .Item("OutQty")
                            End With
                        Next
                        Dgv_history.Columns(3).HeaderText = InQty
                        Dgv_history.Columns(4).HeaderText = OutQty

                        Dgv_history.Rows.Add()
                        Dgv_history.Rows(Dgv_history.Rows.Count - 1).Cells(2).Value = "Total"
                        Dgv_history.Rows(Dgv_history.Rows.Count - 1).Cells(3).Value = InQty
                        Dgv_history.Rows(Dgv_history.Rows.Count - 1).Cells(4).Value = OutQty
                        Dgv_history.Rows(Dgv_history.Rows.Count - 1).Cells(3).Style.Font = Ft11b
                        Dgv_history.Rows(Dgv_history.Rows.Count - 1).Cells(4).Style.Font = Ft11b
                        Dim rQty As Double = 0
                        Dim jsonObj As New JObject()
                        jsonObj("RegKey") = RegKey
                        jsonObj("Store") = store
                        jsonObj("Barcode") = bcode
                        Dim jsonSend As String = jsonObj.ToString()
                        Dim ai As ApiResult = Await PostJsonToApi_DT("Stock/StockHistoryGetQty_2", jsonSend)
                        If ai.Success Then
                            rQty = ChangeNumber(ai.val_1)
                        Else
                            MsgBox("Error: " & ai.Message & " (Code: " & ai.ErrorCode & ")")
                            'Exit Sub
                        End If
                        Dgv_history.Rows.Add()
                        Dgv_history.Rows(Dgv_history.Rows.Count - 1).Cells(2).Value = "ဆိုင်လက်ကျန်"
                        Dgv_history.Rows(Dgv_history.Rows.Count - 1).Cells(3).Value = rQty
                        Dgv_history.Rows(Dgv_history.Rows.Count - 1).Cells(4).Value = 0
                        Dgv_history.Rows(Dgv_history.Rows.Count - 1).Cells(3).Style.Font = Ft13b

                        .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                        .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                        Rpt_Print_Label = "Stock Hstory"
                        Rpt_Print_Dgv = Dgv_history
                    End If
                End With
            End If
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            With FrmNoData
                .data_ = ex.Message
                .ShowDialog()
            End With
        End Try
    End Sub

    '==========================
    Public Sub printbonus_1(ByVal Title_ As String)
        GridPrinter = Nothing
        If GridPrinter Is Nothing Then
            GridPrinter = New DataGridPrinter(Me.DataGridView7)
        End If
        With GridPrinter
            .HeaderText = Title_ ' "ROOM ITEM(Light Food)"
            .HeaderHeightPercent = CInt(4)
            .FooterHeightPercent = CInt(4)
            .InterSectionSpacingPercent = CInt(1)
            .HeaderPen = New Pen(Color.Black)
            .FooterPen = New Pen(Color.Black)
            .GridPen = New Pen(Color.Black)
            'Page Setup
            Dim a As New System.Drawing.Printing.PaperSize("A4", 827, 1169)
            a.PaperName = Paper_Kind
            Dim ps As New PageSettings
            ps.PaperSize = a
            ps.Landscape = Paper_Lansc
            ps.Margins.Top = Paper_Top
            ps.Margins.Bottom = Paper_Bottom
            ps.Margins.Left = Paper_Left
            ps.Margins.Right = Paper_Right
            .PrintDocument.DefaultPageSettings = ps
            'End Page Set Up
            .PrintDocument.PrinterSettings.PrinterName = x_PrinterName
        End With
        With Me.PrintPreviewDialog1
            'PrintPreviewDialog1.window
            .Document = GridPrinter.PrintDocument
            If .ShowDialog = DialogResult.OK Then
                GridPrinter.Print()
            End If
        End With
    End Sub
    Public Sub exam_DGV_1() ' ByVal lst() As Integer, ByVal work_Std() As Boolean)
        Dim dt As New DataTable
        ReDim AlignBoday(Rpt_Print_Dgv.Columns.Count - 1)
        For j As Integer = 0 To Rpt_Print_Dgv.Columns.Count - 1
            If Rpt_Print_Dgv.Columns(j).Visible = True Then
                dt.Columns.Add(Rpt_Print_Dgv.Columns(j).HeaderText, GetType(String))
                If Rpt_Print_Dgv.Columns(j).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight Then
                    AlignBoday(j) = 1
                Else
                    AlignBoday(j) = 0
                End If
            End If
            'If work_Std(j) = True Then dt.Columns.Add(Dgv.Columns(j).HeaderText, GetType(String))
        Next

        For i As Integer = 0 To Rpt_Print_Dgv.Rows.Count - 1
            Dim StRow As DataRow = dt.NewRow()
            Dim k As Integer = 0
            For j As Integer = 0 To Rpt_Print_Dgv.Columns.Count - 1
                If Rpt_Print_Dgv.Columns(j).Visible = True Then
                    StRow(k) = Rpt_Print_Dgv.Rows(i).Cells(j).Value & " "
                    k += 1
                End If
            Next
            dt.Rows.Add(StRow)
        Next

        With Me.DataGridView7
            .DataSource = dt
            Dim k As Integer = 0
            For j As Integer = 0 To Rpt_Print_Dgv.Columns.Count - 1
                If Rpt_Print_Dgv.Columns(j).Visible = True Then
                    .Columns(k).Width = Rpt_Print_Dgv.Columns(j).Width
                    k += 1
                End If
            Next
        End With
    End Sub
    Private Sub Exp_Excel() 'ByVal Dgv As DataGridView)
        'ExplorereVisible()
        Dim SD As New SaveFileDialog()
        SD.Filter = "Excel (*.xlsx)|*.xlsx"
        If SD.ShowDialog() = DialogResult.OK Then
            If SD.FileName <> "" Then

                Dim TemPDgv As New DataGridView
                Dim PrCount As Integer = 0
                For i As Integer = 0 To Rpt_Print_Dgv.Columns.Count - 1
                    If Rpt_Print_Dgv.Columns(i).Visible = True Then
                        PrCount += 1
                    End If
                Next

                Dim Clm As Integer = 0
                TemPDgv.ColumnCount = PrCount  ' Dgv.Columns.Count
                For i As Integer = 0 To Rpt_Print_Dgv.Columns.Count - 1
                    If Rpt_Print_Dgv.Columns(i).Visible = True Then
                        TemPDgv.Columns(Clm).HeaderText = Rpt_Print_Dgv.Columns(i).HeaderText
                        Clm += 1
                    End If
                Next

                For cc As Integer = 0 To Rpt_Print_Dgv.Rows.Count - 1
                    Dim AddClm As Integer = 0
                    TemPDgv.Rows.Add()
                    For j As Integer = 0 To Rpt_Print_Dgv.Columns.Count - 1
                        If Rpt_Print_Dgv.Columns(j).Visible = True Then

                            TemPDgv.Rows(cc).Cells(AddClm).Value = Rpt_Print_Dgv.Rows(cc).Cells(j).Value
                            'End If
                            AddClm += 1
                        End If
                    Next
                    'End If
                Next

                Cls_Global.dgv = TemPDgv
                FrmExportToExcelProgrss.File_Name = SD.FileName
                FrmExportToExcelProgrss.ShowDialog()

            End If
        End If
    End Sub

    Private Sub Button3_Click_1(sender As Object, e As EventArgs) Handles Button3.Click
        Try
            Exp_Excel()
        Catch ex As Exception

        End Try
    End Sub
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Try
            exam_DGV_1()
            printbonus_1(Rpt_Print_Label)
        Catch ex As Exception

        End Try
    End Sub
End Class
