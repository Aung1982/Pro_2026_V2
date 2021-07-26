Imports System.Drawing.Printing
Public Class UCRptOut
    Public Shared U As UCRptOut

    Dim UC_BuySale As UCRpt_PS = New UCRpt_PS
    Dim UC_SupCust As UCSupCust = New UCSupCust
    Dim UC_InOut As UCRptInOut = New UCRptInOut
    Dim UC_Balance As UCRptBalance = New UCRptBalance

    Private GridPrinter As DataGridPrinter

    Public Shared Do_Dgv As String
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub InClr()
        btnInOut.BackColor = N_Clr
        btnInOut.ForeColor = N_Clr

        btnProfit.BackColor = N_Clr
        btnProfit.ForeColor = N_Clr

        btnBuySale.BackColor = N_Clr
        btnBuySale.ForeColor = N_Clr

        btnSupCust.BackColor = N_Clr
        btnSupCust.ForeColor = N_Clr
    End Sub
    Public Sub LoadIni()
        'UCRptBalance.S_Cbo.Items.Clear()
        'UCRptInOut.S_Cbo.Items.Clear()
        'UCRpt_PS.S_Cbo.Items.Clear()
        'Dim UnitKey = Store_Table.AsEnumerable().GroupBy(Function(row) row.Field(Of String)("Store"))
        'For Each Ugp In UnitKey
        '    UCRpt_PS.S_Cbo.Items.Add(Ugp.Key)
        '    UCRptBalance.S_Cbo.Items.Add(Ugp.Key)
        '    UCRptInOut.S_Cbo.Items.Add(Ugp.Key)
        'Next
    End Sub

    Private Sub btnBuySale_Click(sender As Object, e As EventArgs) Handles btnBuySale.Click
        InClr()
        btnBuySale.BackColor = Sl_Clr
        btnBuySale.ForeColor = Sl_Clr
        Form1.UCFormPanel(UC_BuySale, Form1.Panel_Main)
        UC_BuySale.IniClr()
        UC_BuySale.DoSle = "Sale"
        UC_BuySale.DGVSale.Visible = True
        UC_BuySale.lblTitle.Text = UC_BuySale.btnSale.Text
        UC_BuySale.btnSale.BackColor = Sl_ClrM
        UC_BuySale.btnSale.ForeColor = Color.White
        UC_BuySale.LoadIni()
        UC_BuySale.AddCombo()
    End Sub

    Private Sub btnSupCust_Click(sender As Object, e As EventArgs) Handles btnSupCust.Click
        InClr()
        btnSupCust.BackColor = Sl_Clr
        btnSupCust.ForeColor = Sl_Clr
        Form1.UCFormPanel(UC_SupCust, Form1.Panel_Main)
        UC_SupCust.IniClr()
        UC_SupCust.DoSle = "Customer"
        UC_SupCust.DgvCust.Visible = True
        UC_SupCust.DgvCust2.Visible = True
        UC_SupCust.lblTitle.Text = UC_SupCust.btnCustomer.Text
        UC_SupCust.btnCustomer.BackColor = Sl_ClrM
        UC_SupCust.btnCustomer.ForeColor = Color.White
        UC_SupCust.LoadIni()
        UC_SupCust.LoadCust()
        UC_SupCust.LblVisi(False)
    End Sub

    Private Sub btnProfit_Click(sender As Object, e As EventArgs) Handles btnProfit.Click
        InClr()
        btnProfit.BackColor = Sl_Clr
        btnProfit.ForeColor = Sl_Clr
        Form1.UCFormPanel(UC_Balance, Form1.Panel_Main)
        UC_Balance.IniClr()
        UC_Balance.DoSle = "Customer"
        UC_Balance.PnlProfitLoss.Visible = True
        UC_Balance.cboMonth.Visible = True
        UC_Balance.cboYear.Visible = True
        UC_Balance.lblTitle.Text = UC_Balance.btnProfit.Text
        UC_Balance.btnProfit.BackColor = Sl_ClrM
        UC_Balance.btnProfit.ForeColor = Color.White
        UC_Balance.LoadIni()

    End Sub

    Private Sub btnInOut_Click(sender As Object, e As EventArgs) Handles btnInOut.Click
        'Try
        '    Dim DD As Integer = AboutOut_Table.Rows.Count
        'Catch ex As Exception
        '    Get_AboutTitleOut()
        'End Try
        If AboutOut_Table.Rows.Count = 0 Then
            Get_AboutTitleOut()
        End If

        'Try
        '    Dim DD As Integer = About_Table.Rows.Count
        'Catch ex As Exception
        '    Get_AboutTitle()
        'End Try
        If About_Table.Rows.Count = 0 Then
            Get_AboutTitle()
        End If
        UC_InOut.cboAbt.DataSource = About_Table
        UC_InOut.cboAbt.DisplayMember = "Abt"
        UC_InOut.DoSle = "In"


        InClr()
        btnInOut.BackColor = Sl_Clr
        btnInOut.ForeColor = Sl_Clr
        Form1.UCFormPanel(UC_InOut, Form1.Panel_Main)
        UC_InOut.IniClr()
        UC_InOut.lblTitle.Text = UC_InOut.btnIn.Text
        UC_InOut.btnIn.BackColor = Sl_ClrM
        UC_InOut.btnIn.ForeColor = Color.White
        UC_InOut.LoadIni()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Select Case Do_Dgv
            Case "Sale1"
                Exp_Excel(UCRpt_PS.Dgv_Sale)
            Case "Sale2"
                Exp_Excel(UCRpt_PS.Dgv_SaleBSelling)
            Case "Purchase"
                Exp_Excel(UCRpt_PS.Dgv_Purchase)
            Case "Stock"
                Exp_Excel(UCRpt_PS.Dgv_Stock)

            Case "InOut"
                Exp_Excel(UCRptInOut.Dgv_InOut)

            Case "Balance"
                Exp_Excel(UCRptBalance.Dgv_Balance)

            Case "Supplier"
                Exp_Excel(UCSupCust.Dgv_Sup)
                Exp_Excel(UCSupCust.Dgv_Sup2)

            Case "Customer"
                Exp_Excel(UCSupCust.Dgv_Cust)
                Exp_Excel(UCSupCust.Dgv_Cust2)

            Case "SupplierAll", "CustomerAll"
                Exp_Excel(UCSupCust.Dgv_All)
        End Select

    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Select Case Do_Dgv
            Case "Sale1"
                exam_DGV_1(UCRpt_PS.Dgv_Sale)
            Case "Sale2"
                exam_DGV_1(UCRpt_PS.Dgv_SaleBSelling)
            Case "Purchase"
                exam_DGV_1(UCRpt_PS.Dgv_Purchase)
            Case "Stock"
                exam_DGV_1(UCRpt_PS.Dgv_Stock)

            Case "InOut"
                exam_DGV_1(UCRptInOut.Dgv_InOut)

            Case "Balance"
                exam_DGV_1(UCRptBalance.Dgv_Balance)

            Case "Supplier"
                exam_DGV_1(UCSupCust.Dgv_Sup)
                'Exp_Excel(UCSupCust.Dgv_Sup2)

            Case "Customer"
                exam_DGV_1(UCSupCust.Dgv_Cust)
                'Exp_Excel(UCSupCust.Dgv_Cust2)

            Case "SupplierAll", "CustomerAll"
                exam_DGV_1(UCSupCust.Dgv_All)
        End Select

        'exam_DGV_1(DGV_AllList)
        printbonus_1("Date: " & LoginDate & " ကုန်သွင်သူ ပေးရရန်ရှိစာရင်း")
    End Sub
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
    Public Sub exam_DGV_1(ByVal Dgv As DataGridView) ' ByVal lst() As Integer, ByVal work_Std() As Boolean)
        Dim dt As New DataTable
        ReDim AlignBoday(Dgv.Columns.Count - 1)
        For j As Integer = 0 To Dgv.Columns.Count - 1
            If Dgv.Columns(j).Visible = True Then
                dt.Columns.Add(Dgv.Columns(j).HeaderText, GetType(String))
                If Dgv.Columns(j).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight Then
                    AlignBoday(j) = 1
                Else
                    AlignBoday(j) = 0
                End If
            End If
            'If work_Std(j) = True Then dt.Columns.Add(Dgv.Columns(j).HeaderText, GetType(String))
        Next

        For i As Integer = 0 To Dgv.Rows.Count - 1
            Dim StRow As DataRow = dt.NewRow()
            Dim k As Integer = 0
            For j As Integer = 0 To Dgv.Columns.Count - 1
                If Dgv.Columns(j).Visible = True Then
                    StRow(k) = Dgv.Rows(i).Cells(j).Value
                    k += 1
                End If
            Next
            dt.Rows.Add(StRow)
        Next

        With Me.DataGridView7
            .DataSource = dt
            Dim k As Integer = 0
            For j As Integer = 0 To Dgv.Columns.Count - 1
                If Dgv.Columns(j).Visible = True Then
                    .Columns(k).Width = Dgv.Columns(j).Width
                    k += 1
                End If
            Next
        End With
    End Sub
    Private Sub Exp_Excel(ByVal Dgv As DataGridView)
        'ExplorereVisible()
        Dim SD As New SaveFileDialog()
        SD.Filter = "Excel (*.xlsx)|*.xlsx"
        If SD.ShowDialog() = DialogResult.OK Then
            If SD.FileName <> "" Then

                Dim TemPDgv As New DataGridView
                Dim PrCount As Integer = 0
                For i As Integer = 0 To Dgv.Columns.Count - 1
                    If Dgv.Columns(i).Visible = True Then
                        PrCount += 1
                    End If
                Next

                Dim Clm As Integer = 0
                TemPDgv.ColumnCount = PrCount  ' Dgv.Columns.Count
                For i As Integer = 0 To Dgv.Columns.Count - 1
                    If Dgv.Columns(i).Visible = True Then
                        TemPDgv.Columns(Clm).HeaderText = Dgv.Columns(i).HeaderText
                        Clm += 1
                    End If
                Next

                For cc As Integer = 0 To Dgv.Rows.Count - 1
                    Dim AddClm As Integer = 0
                    TemPDgv.Rows.Add()
                    For j As Integer = 0 To Dgv.Columns.Count - 1
                        If Dgv.Columns(j).Visible = True Then
                            If IsDate(Dgv.Rows(cc).Cells(j).Value) = True Then
                                TemPDgv.Rows(cc).Cells(AddClm).Value = CDate(Dgv.Rows(cc).Cells(j).Value).ToShortDateString
                            Else
                                TemPDgv.Rows(cc).Cells(AddClm).Value = Dgv.Rows(cc).Cells(j).Value
                            End If
                            AddClm += 1
                        End If
                    Next
                    'End If
                Next

                Cls_Global.dgv = TemPDgv
                FrmExportToExcelProgrss.File_Name = SD.FileName
                FrmExportToExcelProgrss.BackgroundWorker1.RunWorkerAsync()

            End If
        End If
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        FrmPrintSetup.ShowDialog()
    End Sub
End Class
