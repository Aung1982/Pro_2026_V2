Imports System.Drawing.Printing

Public Class FrmRptOption
    Private GridPrinter As DataGridPrinter
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
        Try
            Exp_Excel()
        Catch ex As Exception

        End Try

    End Sub
    'Dim PrtLabel As String = UCRptOut.Do_Dgv
    'Select Case UCRptOut.Do_Dgv
    '    Case "Sale1"
    '        Exp_Excel(UCRpt_PS.Dgv_Sale)
    '    Case "Sale2"
    '        Exp_Excel(UCRpt_PS.Dgv_SaleBSelling)
    '    Case "Sale3"
    '        Exp_Excel(UCRpt_PS.Dgv_Sale2)
    '    Case "Sale4"
    '        Exp_Excel(UCRpt_PS.Dgv_Sale3)
    '    Case "Sale5"
    '        Exp_Excel(UCRpt_PS.Dgv_Sale4)
    '    Case "Purchase"
    '        Exp_Excel(UCRpt_PS.Dgv_Purchase)
    '    Case "Stock"
    '        Exp_Excel(UCRpt_PS.Dgv_Stock)

    '    Case "In", "Out"
    '        Exp_Excel(UCRptInOut.Dgv_InOut)

    '    Case "Balance"
    '        Exp_Excel(UCRptBalance.Dgv_Balance)
    '    Case "Profit"
    '        Exp_Excel(UCRptBalance.Dgv_Balance)
    '    Case "Supplier"
    '        Exp_Excel(UCSupCust.Dgv_Sup)
    '        Exp_Excel(UCSupCust.Dgv_Sup2)

    '    Case "Customer"
    '        Exp_Excel(UCSupCust.Dgv_Cust)
    '        Exp_Excel(UCSupCust.Dgv_Cust2)

    '    Case "SupplierAll", "CustomerAll"
    '        Exp_Excel(UCSupCust.Dgv_All)

    '    Case "Expire"
    '        Exp_Excel(UCRpt_PS.Dgv_Expired)
    'End Select

    'Me.Close()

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

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
        FrmPrintSetup.ShowDialog()
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        Me.Close()

        Try
            exam_DGV_1()
            printbonus_1(Rpt_Print_Label) ' & ", Date: " & LoginDate.ToString("yyyy-MM-dd"))
        Catch ex As Exception

        End Try

    End Sub
    'Dim PrtLabel As String = ""
    'Select Case UCRptOut.Do_Dgv
    '    Case "Sale1"
    '        PrtLabel = "အရောင်းစာရင်း"
    '        exam_DGV_1(UCRpt_PS.Dgv_Sale)
    '    Case "Sale2"
    '        PrtLabel = "အရောင်းစာရင်း"
    '        exam_DGV_1(UCRpt_PS.Dgv_SaleBSelling)
    '    Case "Sale3"
    '        PrtLabel = "အရောင်းစာရင်း"
    '        exam_DGV_1(UCRpt_PS.Dgv_Sale2)
    '    Case "Sale4"
    '        PrtLabel = "အရောင်းစာရင်း"
    '        exam_DGV_1(UCRpt_PS.Dgv_Sale3)
    '    Case "Sale5"
    '        PrtLabel = "အရောင်းစာရင်း"
    '        exam_DGV_1(UCRpt_PS.Dgv_Sale4)
    '    Case "Purchase"
    '        PrtLabel = "အဝယ်စာရင်း"
    '        exam_DGV_1(UCRpt_PS.Dgv_Purchase)
    '    Case "Stock"
    '        PrtLabel = "လက်ကျန်စာရင်း"
    '        exam_DGV_1(UCRpt_PS.Dgv_Stock)

    '    Case "Expire"
    '        PrtLabel = "Expired Stock"
    '        exam_DGV_1(UCRpt_PS.Dgv_Expired)

    '    Case "In"
    '        PrtLabel = "အခြားဝင်ငွေ"
    '        exam_DGV_1(UCRptInOut.Dgv_InOut)

    '    Case "Out"
    '        PrtLabel = "အသုံးစာရိတ်"
    '        exam_DGV_1(UCRptInOut.Dgv_InOut)

    '    Case "Balance"
    '        PrtLabel = "စာရင်းချုပ်"
    '        exam_DGV_1(UCRptBalance.Dgv_Balance)

    '    Case "Profit"
    '        PrtLabel = "အရှုံးအမြတ် " & UCRptBalance.lbl_Profit.Text
    '        exam_DGV_1(UCRptBalance.Dgv_Balance)

    '    Case "Supplier"
    '        PrtLabel = "ကုန်သွင်းသူ အမည်၊ " & UCSupCust.Srh_Name.Text & " (ပစ္စည်း စာရင်း)"
    '        exam_DGV_1(UCSupCust.Dgv_Sup)
    '        printbonus_1(PrtLabel & ", Date: " & LoginDate)

    '        PrtLabel = "ကုန်သွင်းသူ အမည်၊ " & UCSupCust.Srh_Name.Text & " (ပေးငွေ စာရင်း)"
    '        exam_DGV_1(UCSupCust.Dgv_Sup2)
    '        printbonus_1(PrtLabel & ", Date: " & LoginDate)
    '        Exit Sub
    '        'Exp_Excel(UCSupCust.Dgv_Sup2)

    '    Case "Customer"
    '        PrtLabel = "ဝယ်သူ အမည်၊ " & UCSupCust.Srh_Name.Text & " (ပစ္စည်းယူ စာရင်း)"
    '        exam_DGV_1(UCSupCust.Dgv_Cust)
    '        printbonus_1(PrtLabel & ", Date: " & LoginDate)

    '        'PrtLabel = "ဝယ်သူ စာရင်း (ငွေသွင်း)"
    '        PrtLabel = "ဝယ်သူ အမည်၊ " & UCSupCust.Srh_Name.Text & " (သွင်းငွေ စာရင်း)"
    '        exam_DGV_1(UCSupCust.Dgv_Cust2)
    '        printbonus_1(PrtLabel & ", Date: " & LoginDate)
    '        Exit Sub
    '        'Exp_Excel(UCSupCust.Dgv_Cust2)

    '    Case "SupplierAll", "CustomerAll"
    '        PrtLabel = "အသေးစိတ် အချက်အလက်"
    '        exam_DGV_1(UCSupCust.Dgv_All)
    'End Select
    'Me.Close()
    ''exam_DGV_1(DGV_AllList)
    '

    Private Sub btnClose_KeyDown(sender As Object, e As KeyEventArgs) Handles btnClose.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        frmRptPrintRowSetting.ShowDialog()
    End Sub

    Private Sub FrmRptOption_Load(sender As Object, e As EventArgs) Handles Me.Load
        btnClose.Focus()
    End Sub
End Class