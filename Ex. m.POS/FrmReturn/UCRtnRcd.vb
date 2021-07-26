Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports System.Drawing.Printing
Public Class UCRtnRcd
    Public Shared U As UCRtnRcd
    'Public Shared Dgv As DataGridView
    Private GridPrinter As DataGridPrinter
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub LoadIni()
        DataGridView1.DefaultCellStyle.Font = Ft9b
        DataGridView1.ColumnHeadersDefaultCellStyle.Font = Ft9b

        cboStation.DataSource = Store_Table
        cboStation.DisplayMember = "Store"
    End Sub
    Public Sub ReportSellByDate(ByVal v1 As String, ByVal FindType As String)
        Try
            '=========
            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            'Row,RDate,VNo,Barcode,StockName,Catg,Store,Qt,Total,SC_Name,RDateRcd,RQtyRcd
            da = New SqlDataAdapter(v1, conn)
            da.Fill(ds, "E")
            With DataGridView1
                .DataSource = Nothing
                If ds.Tables("E").Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 13
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "RDate"
                    .Columns(2).DataPropertyName = "VNo"
                    .Columns(3).DataPropertyName = "Barcode"
                    .Columns(4).DataPropertyName = "StockName"
                    .Columns(5).DataPropertyName = "Catg"
                    .Columns(6).DataPropertyName = "Store"
                    .Columns(7).DataPropertyName = "Qt"
                    .Columns(8).DataPropertyName = "Total"
                    .Columns(9).DataPropertyName = "TotalF"

                    If (FindType = "4" Or FindType = "5") Then
                        .Columns(1).HeaderText = "ရက်စွဲ"
                        .Columns(9).Visible = False
                        .Columns(2).Visible = False
                    Else
                        .Columns(9).Visible = True
                        .Columns(2).Visible = True
                    End If
                    If FindType = "3" Then
                        .Columns(2).Visible = False
                        .Columns(8).Visible = False
                        .Columns(9).Visible = False
                    Else
                        .Columns(2).Visible = True
                        .Columns(8).Visible = True
                        .Columns(9).Visible = True
                    End If
                    If FindType = "2" Then
                        .Columns(9).Visible = True
                    Else
                        .Columns(9).Visible = False
                    End If
                    .Columns(10).DataPropertyName = "SC_Name"
                    .Columns(11).DataPropertyName = "RDateRcd"
                    .Columns(12).DataPropertyName = "RQtyRcd"
                    If FindType = "3" Then
                        .Columns(1).HeaderText = "ရက်စွဲ"
                        .Columns(6).HeaderText = "Unit"
                        .Columns(10).HeaderText = "ဆိုင်မှ"
                        .Columns(11).HeaderText = "ဆိုင်သို့"
                        .Columns(12).HeaderText = "မှတ်ချက်"
                    End If

                    Dim R As DataRow = ds.Tables("E").NewRow
                    Dim r1 As Double = ds.Tables("E").Compute("SUM(Qt)", "")
                    Dim r2 As Double = ds.Tables("E").Compute("SUM(Total)", "")
                    If FindType = "2" Then
                        Dim r3 As Double = ds.Tables("E").Compute("SUM(TotalF)", "")
                        R("TotalF") = r3
                    End If
                    R("Store") = "Total"
                    R("Qt") = r1
                    R("Total") = r2
                    ds.Tables("E").Rows.Add(R)
                    .DataSource = ds.Tables("E")
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    'UCRptExcelPrint.U.txtRptType.Text = FindType
                End If
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    Private Function GetTbl() As String
        Dim Rnt As String = "" '"TblSale"

        Dim Sq As String = ""
        If cboStation.Text <> "" Then
            Sq = Sq & " and Store = N'" & cboStation.Text & "'"
        End If

        Select Case cboDoType.Text
            Case "အရောင်းပြန်ပို့"
                Dim SupName As String = "ISNULL((Select Top(1) D1.CName from TblCProfile As D1 where D1.AID = S.CID  and rKey = '" & RegKey & "'),'') As SC_Name,"
                Dim Stro As String = "Catg,UName,RQtyRcd,RDateRcd,Barcode,"
                Dim Sq_ As String = "Select " & SupName & Stro & "ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,StockName,Store,RDate,VNo,(RQty) As Qt,(RQty * (Price - ISNULL(Discount,0))) as Total"
                Sq_ = Sq_ & " from TblSale As S Where RQty > 0  " & Sq & " and rKey = '" & RegKey & "' and RDate BETWEEN '" & txtSDate.Text & "' and '" & txtEDate.Text & "' Order by AID"
                Rnt = Sq_
        'RQty,RDate
        'RQtyRcd,RDateRcd 
            Case "အဝယ်ပြန်ပို့"
                Dim SupName As String = "ISNULL((Select Top(1) D1.SName from TblSProfile As D1 where D1.AID = S.SID and rKey = '" & RegKey & "'),'') As SC_Name,"
                Dim P_Std As String = "CASE WHEN ISNULL(CrAID,0) > 0 THEN 0 ELSE (RQty * Price) END As Total,"
                Dim P_StdF As String = "CASE WHEN ISNULL(CrAID,0) > 0 THEN (RQty * ISNULL(FPrice,0)) ELSE 0 END As TotalF,"
                Dim Stro As String = "Catg,UName,RQtyRcd,RDateRcd,Barcode,"

                Dim Sq_ As String = "Select " & SupName & Stro & P_Std & P_StdF & "ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,StockName,Store,RDate,VNo,(RQty) As Qt"
                Sq_ = Sq_ & " from TblPurchase As S Where RQty > 0  " & Sq & " and rKey = '" & RegKey & "' and RDate BETWEEN '" & txtSDate.Text & "' and '" & txtEDate.Text & "' Order By AID"
                Rnt = Sq_
                'Currency အတွက် ဖေါ်ပြရန်
            Case "အပြောင်းအရွှေ့"
                Dim Sq_Tran As String = ""
                If cboStation.Text <> "" Then
                    Sq_Tran = Sq_Tran & " and ToStore = N'" & cboStation.Text & "'"
                End If
                Dim Sq_ As String = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,IDate as RDate,'' as  VNo,Barcode,StockName,Catg,(ToStore) as Store,(Qty) as Qt,"
                Sq_ = Sq_ & "'' as SC_Name,'' as RDateRcd,(Remark) as RQtyRcd,0 as Total,0  as TotalF From TblStockTranfer  Where rKey = '" & RegKey & "'" & Sq_Tran & " and IDate BETWEEN '" & txtSDate.Text & "' and '" & txtEDate.Text & "' Order By AID"
                Rnt = Sq_
              '  TblStockTranfer (IDate,Barcode,StockName,Catg,Qty,UName,Remark,FrmStore,ToStore,rKey
            Case "အပျက်စာရင်း"
                'Row,RDate,VNo,Barcode,StockName,Catg,Store,Qt,Total,SC_Name,RDateRcd,RQtyRcd
                Dim Sq_ As String = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,IDate as RDate,'' As VNo,Barcode,StockName,Catg,(Qty) as Qt,"
                Sq_ = Sq_ & "Store,(Qty * SPrice) As Total,(UName) as SC_Name,(Remark) as RDateRcd,0  As TotalF From TblUsgDmg Where U_Std = 2 and rKey = '" & RegKey & "'" & Sq & " and IDate BETWEEN '" & txtSDate.Text & "' and '" & txtEDate.Text & "' Order By AID"
                'TblUsgDmg (IDate,Barcode,StockName,Catg,Qty,SPrice,Store,PPrice,UName,Remark,U_Std,rKey
                Rnt = Sq_
            Case "ဆိုင်သုံးစာရင်း"
                Dim Sq_ As String = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,IDate as RDate,'' As VNo,Barcode,StockName,Catg,(Qty) as Qt,"
                Sq_ = Sq_ & "Store,(Qty * SPrice) As Total,(UName) as SC_Name,(Remark) as RDateRcd,0  As TotalF From TblUsgDmg Where U_Std = 1 and rKey = '" & RegKey & "'" & Sq & " and IDate BETWEEN '" & txtSDate.Text & "' and '" & txtEDate.Text & "' Order By AID"
                'TblUsgDmg (IDate,Barcode,StockName,Catg,Qty,SPrice,Store,PPrice,UName,Remark,U_Std,rKey
                Rnt = Sq_
        End Select
        Return Rnt
    End Function
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If cboDoType.Text = "" Then
            MsgBox("Select ရှာဖွေမှုပုံစံ")
            Exit Sub
        End If
        Label1.Text = cboDoType.Text & " မှတ်တမ်း"
        ReportSellByDate(GetTbl(), cboDoType.Text)

    End Sub

    Private Sub LinkLabel3_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) 
        FrmPrintSetup.ShowDialog()
    End Sub

    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) 
        Exp_Excel(DataGridView1)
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

    Private Sub LinkLabel2_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) 
        Dim V_lbl() As Integer
        ReDim V_lbl(8)
        V_lbl(0) = 0
        V_lbl(1) = 0
        V_lbl(2) = 0
        V_lbl(3) = 0
        V_lbl(4) = 1
        V_lbl(5) = 1
        V_lbl(6) = 0
        V_lbl(7) = 0
        V_lbl(8) = 0

        Dim V_Std() As Boolean
        ReDim V_Std(8)
        V_Std(0) = True
        V_Std(1) = True
        V_Std(2) = True
        V_Std(3) = True
        V_Std(4) = True
        If Std_Currency <> "" Then
            V_Std(5) = True
        Else
            V_Std(5) = False
        End If
        V_Std(6) = True
        V_Std(7) = False
        V_Std(8) = False

        exam_DGV_1(DataGridView1, V_lbl, V_Std)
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
    Public Sub exam_DGV_1(ByVal Dgv As DataGridView, ByVal lst() As Integer, ByVal work_Std() As Boolean)
        Dim dt As New DataTable
        For j As Integer = 0 To Dgv.Columns.Count - 1
            If work_Std(j) = True Then dt.Columns.Add(Dgv.Columns(j).HeaderText, GetType(String))
        Next

        ReDim AlignBoday(lst.Count)
        For ls As Integer = 0 To lst.Count - 1
            If work_Std(ls) = True Then AlignBoday(ls) = lst(ls)
        Next

        For i As Integer = 0 To Dgv.Rows.Count - 1
            Dim StRow As DataRow = dt.NewRow()
            Dim k As Integer = 0
            For j As Integer = 0 To Dgv.Columns.Count - 1
                If work_Std(j) = True Then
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
                If work_Std(j) = True Then
                    .Columns(k).Width = Dgv.Columns(j).Width
                    k += 1
                End If
            Next
        End With
    End Sub
End Class
