Imports System.Data.SqlClient
Imports System.Drawing.Printing
Public Class UC_PSup2
    Public Shared U As UC_PSup2
    Private _toolTip As New ToolTip()
    Private GridPrinter As DataGridPrinter

    Public Shared Dgv_Sup As DataGridView
    Public Shared Dgv_Sup2 As DataGridView
    Public Shared Dgv_All As DataGridView
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub LoadIni()
        LoadDgvAll(" Where  rKey = '" & RegKey & "'")
    End Sub
    Private Sub ToolTpLoad()
        Dim Info1 As String = "ENTER (Find)."
        _toolTip.Active = True
        _toolTip.AutoPopDelay = 5000
        _toolTip.IsBalloon = True
        _toolTip.InitialDelay = 100
        _toolTip.ToolTipIcon = ToolTipIcon.Info
        _toolTip.SetToolTip(CboSName, Info1)
    End Sub
    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboSearchType.SelectedIndexChanged
        'Private Sub cboSearchType_DropDownClosed(sender As Object, e As EventArgs) Handles cboSearchType.DropDownClosed
        'Private Sub cboSearchType_TextChanged(sender As Object, e As EventArgs)

        If cboSearchType.Text = "တစ်ဉီးချင်း" Then
            'If cboSearchType.SelectedIndex = 0 Then
            Dgv_All.Visible = False
            Dgv_Sup.Visible = True
            Dgv_Sup2.Visible = True
            Label5.Visible = True
            Label7.Visible = True
            Label8.Visible = True
            lblAddress.Visible = True

            CboSName.Visible = True
            txtSDate.Visible = True
            txtEDate.Visible = True
            chkAll.Visible = True
            LoadDgvAll(" Where  rKey = '" & RegKey & "'")
        Else
            Dgv_All.Visible = True
            Dgv_Sup.Visible = False
            Dgv_Sup2.Visible = False

            Label5.Visible = False
            Label7.Visible = False
            Label8.Visible = False
            lblAddress.Visible = False

            CboSName.Visible = False
            txtSDate.Visible = False
            txtEDate.Visible = False
            chkAll.Visible = False
            CboSName.DataSource = Sup_Table
            CboSName.DisplayMember = "SName"
        End If
    End Sub
    Public Sub LoadDgvAll(ByVal v1 As String)
        Try
            'TblPurchase AID, IDate, VNo, Barcode, StockName, Catg, Qty, Price, Store, SID, rKey, Remark, AVrID, UName, FPrice, CrAID, CrRate
            'TblSProfile AID, SName, PhNo, Address, OAmt, rKey, FAmt

            ' TblBalance AID,IDate,VNo,InAmt,OutAmt,InAmtC,OutAmtC,DisAmt,DisAmtC,SAID,CAID,Abt,Remark,CrAID,CrRate,rKey
            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            Dim PAmt As String = " ISNULL((Select Sum(OutAmt + DisAmt) from TblBalance As D1 where D1.SAID = S.AID and rKey = '" & RegKey & "' Group By D1.SAID),0)"
            Dim BuyAmt As String = "(ISNULL((Select Sum(Price * Qty) from TblPurchase As D1 where D1.SID = S.AID and rKey = '" & RegKey & "' Group by D1.SID),0) +  ISNULL(S.OAmt,0)) - "

            Dim PAmtC As String = " ISNULL((Select Sum(OutAmtC + DisAmtC) from TblBalance As D1 where D1.SAID = S.AID and rKey = '" & RegKey & "' Group By D1.SAID),0)"
            Dim BuyAmtC As String = "(ISNULL((Select Sum(FPrice * Qty) from TblPurchase As D1 where D1.SID = S.AID and rKey = '" & RegKey & "' Group by D1.SID),0) +  ISNULL(S.FAmt,0)) - "
            Dim Sq_ As String = "Select (" & BuyAmt & PAmt & ") As Blc,(" & BuyAmtC & PAmtC & ") As Blc2,ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,SName,PhNo,Address,AID,OAmt,FAmt from TblSProfile As S " & v1

            da = New SqlDataAdapter(Sq_, conn)
            da.Fill(ds, "E")
            With DGVAllList
                .DataSource = Nothing
                If ds.Tables("E").Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 9
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "SName"
                    .Columns(2).DataPropertyName = "PhNo"
                    .Columns(3).DataPropertyName = "Address"
                    .Columns(4).DataPropertyName = "Blc"
                    .Columns(5).DataPropertyName = "Blc2"
                    If Std_Currency <> "" Then
                        .Columns(5).Visible = True
                    Else
                        .Columns(5).Visible = True
                    End If
                    .Columns(6).DataPropertyName = "AID"
                    .Columns(7).DataPropertyName = "OAmt"
                    .Columns(8).DataPropertyName = "FAmt"
                    Dim R As DataRow = ds.Tables("E").NewRow
                    Dim r0 As Double = ds.Tables("E").Compute("SUM(Blc)", "")
                    Dim r2 As Double = ds.Tables("E").Compute("SUM(Blc2)", "")
                    R("Address") = "Total"
                    R("Blc") = r0
                    R("Blc2") = r2
                    ds.Tables("E").Rows.Add(R)
                    .DataSource = ds.Tables("E")
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders

                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft9b

                    lblBalanceKs.Text = CStr(r0)
                    lblBalanceC.Text = CStr(r2)
                End If
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    Private Sub UCPSupplierList_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dgv_All = Me.DGVAllList
        Dgv_Sup = Me.DgvSup
        Dgv_Sup2 = Me.DgvSup2

        Dgv_All.DefaultCellStyle.Font = Ft10
        Dgv_All.ColumnHeadersDefaultCellStyle.Font = Ft9b

        Dgv_Sup.DefaultCellStyle.Font = Ft10
        Dgv_Sup.ColumnHeadersDefaultCellStyle.Font = Ft9b

        Dgv_Sup2.DefaultCellStyle.Font = Ft10
        Dgv_Sup2.ColumnHeadersDefaultCellStyle.Font = Ft9b

        Dgv_All.Location = New Point(1, 132)
        Dgv_All.Width = 1091
        Dgv_All.Height = 443

        Dgv_Sup.Location = New Point(1, 132)
        Dgv_Sup.Width = 533
        Dgv_Sup.Height = 443

        Dgv_Sup2.Location = New Point(534, 132)
        Dgv_Sup2.Width = 558
        Dgv_Sup2.Height = 443

        'Public Shared Dgv_Sup As DataGridView
        'Public Shared Dgv_Sup2 As DataGridView
        'Public Shared Dgv_All As DataGridView
        Dgv_All.Visible = True
        Dgv_Sup.Visible = False
        Dgv_Sup2.Visible = False

        Label5.Visible = False
        Label7.Visible = False
        Label8.Visible = False
        lblAddress.Visible = False

        CboSName.Visible = False
        txtSDate.Visible = False
        txtEDate.Visible = False
        chkAll.Visible = False

        If Std_Currency <> "" Then
            lblBalanceC.Visible = True
            Label12.Visible = True
            lblCury.Visible = True
            lblCury.Text = Std_Currency
        Else
            lblBalanceC.Visible = False
            Label12.Visible = False
            lblCury.Visible = False
        End If
    End Sub


    Private Sub FindDta()
        If CboSName.Text = "" Then
            MsgBox("ကုန်သွင်းသူကို ရွေးချယ်ပါ။")
            Exit Sub
        End If
        Dim Sq As String = ""
        'If cboStation.Text <> "" Then
        '    Sq = " and Store = N'" & cboStation.Text & "'"
        'End If
        If chkAll.Checked = False Then
            Sq = " and S.IDate BETWEEN '" & txtSDate.Text & "' AND '" & txtEDate.Text & "'"
        End If
        LoadByOne(Sq, CboSName.Text)
    End Sub

    Private Sub SupGetAmt(ByVal S_Name As String)
        Dim SetStr As String = ""
        Dim Str2 As String = ""
        Dim da As SqlDataAdapter
        Dim ds As New DataSet
        Dim Q1 As String = "((ISNULL((Select  Sum(D.Price * D.Qty) As Amt from TblPurchase As D where D.SID = S.AID and rKey = '" & RegKey & "' Group By D.SID),0) + S.OAmt) "
        Q1 = Q1 & " - ISNULL((Select Sum(OutAmt + DisAmt) from TblBalance As D1 where D1.SAID = S.AID and rKey = '" & RegKey & "' Group By D1.SAID),0)) As Amt,"
        Q1 = Q1 & "ISNULL(((ISNULL((Select  Sum(D.FPrice * D.Qty) As Amt from TblPurchase As D where D.SID = S.AID and rKey = '" & RegKey & "' Group By D.SID),0) + S.FAmt) "
        Q1 = Q1 & " - ISNULL((Select Sum(OutAmtC + DisAmtC) from TblBalance As D1 where D1.SAID = S.AID and rKey = '" & RegKey & "' Group By D1.SAID),0)),0) As FrAmt"
        Dim Qry As String = "Select Top(1) AID,SName,PhNo,Address," & Q1 & " from TblSProfile As S Where rKey = '" & RegKey & "' and SName = N'" & S_Name & "' Order By AID DESC"
        da = New SqlDataAdapter(Qry, conn)
        da.Fill(ds, "E")
        If ds.Tables("E").Rows().Count > 0 Then
            lblAddress.Text = "Address: " & ds.Tables("E").Rows(0).Item("Address").ToString & ",  Ph.No. " & ds.Tables("E").Rows(0).Item("PhNo").ToString
            Dim Amt As Double = ds.Tables("E").Rows(0).Item("Amt")
            If Amt > 0 Then
                SetStr = SetStr & "ပေးရန်ရှိငွေ၊ " & Amt & ",  "
            Else
                SetStr = SetStr & "ကြိုတင်ငွေ၊ " & (-1 * Amt) & ",  "
            End If

            Dim AmtC As Double = ds.Tables("E").Rows(0).Item("FrAmt")
            If AmtC > 0 Then
                Str2 = Str2 & "ပေးရန်ရှိငွေ (C)၊ " & AmtC & "."
            Else
                Str2 = Str2 & "ကြိုတင်ငွေ (C)၊ " & (-1 * AmtC) & "."
            End If
            lblBalanceKs.Text = CStr(Amt)
            lblBalanceC.Text = CStr(AmtC)
        End If

    End Sub
    Public Sub LoadByOne(ByVal valDate As String, ByVal SName As String)
        Try
            'TblPurchase AID, IDate, VNo, Barcode, StockName, Catg, Qty, Price, Store, SID, rKey, Remark, AVrID, UName, FPrice, CrAID, CrRate
            'TblSProfile AID, SName, PhNo, Address, OAmt, rKey, FAmt
            SupGetAmt(SName)
            ' TblBalance AID,IDate,VNo,InAmt,OutAmt,InAmtC,OutAmtC,DisAmt,DisAmtC,SAID,CAID,Abt,Remark,CrAID,CrRate,rKey
            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            Dim SupName As String = " and S.SID = (Select Top(1) AID From TblSProfile Where SName = N'" & SName & "' and rKey = '" & RegKey & "')"
            Dim Sq As String = " Where  rKey = '" & RegKey & "'"
            Dim Sq_ As String = "Select  ROW_NUMBER() OVER(ORDER BY S.VNo ASC) AS Row,Max(Store) Store,Max(IDate) as IDate,VNo,Sum(Qty * Price) as Total,Sum(Qty * ISNULL(FPrice,0)) as FTotal from TblPurchase As S "
            Sq_ = Sq_ & Sq & valDate & SupName & " Group By VNo"
            da = New SqlDataAdapter(Sq_, conn)
            da.Fill(ds, "E")
            With Dgv_Sup
                .DataSource = Nothing
                If ds.Tables("E").Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 6
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "VNo"
                    .Columns(3).DataPropertyName = "Total"
                    .Columns(4).DataPropertyName = "FTotal"
                    If Std_Currency <> "" Then
                        .Columns(4).Visible = True
                    Else
                        .Columns(4).Visible = False
                    End If
                    .Columns(5).DataPropertyName = "Store"
                    Dim R As DataRow = ds.Tables("E").NewRow
                    Dim r2 As Double = ds.Tables("E").Compute("SUM(Total)", "")
                    Dim r3 As Double = ds.Tables("E").Compute("SUM(FTotal)", "")
                    R("VNo") = "Total"
                    R("Total") = r2
                    R("FTotal") = r3
                    ds.Tables("E").Rows.Add(R)
                    .DataSource = ds.Tables("E")
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft9b
                End If
            End With
            ReportSub(valDate, SName)
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    Public Sub ReportSub(ByVal valDate_ As String, ByVal SName_ As String)
        Try
            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            Dim SupName As String = " and S.SAID = (Select Top(1) AID From TblSProfile Where SName = N'" & SName_ & "' and rKey = '" & RegKey & "')"
            Dim Sq As String = " Where  rKey = '" & RegKey & "'"
            Dim Sq_ As String = "Select  ROW_NUMBER() OVER(ORDER BY S.IDate ASC) AS Row,IDate,OutAmt,OutAmtC,DisAmt,DisAmtC,Abt,Remark,Store from TblBalance As S "
            Sq_ = Sq_ & Sq & valDate_ & SupName
            da = New SqlDataAdapter(Sq_, conn)
            da.Fill(ds, "E")
            With Dgv_Sup2
                .DataSource = Nothing
                If ds.Tables("E").Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 9
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "Abt"
                    .Columns(3).DataPropertyName = "OutAmt"
                    .Columns(4).DataPropertyName = "DisAmt"
                    .Columns(5).DataPropertyName = "OutAmtC"
                    .Columns(6).DataPropertyName = "DisAmtC"
                    If Std_Currency <> "" Then
                        .Columns(5).Visible = True
                        .Columns(6).Visible = True
                    Else
                        .Columns(5).Visible = False
                        .Columns(6).Visible = False
                    End If
                    .Columns(7).DataPropertyName = "Store"
                    .Columns(8).DataPropertyName = "Remark"
                    Dim R As DataRow = ds.Tables("E").NewRow
                    Dim r2 As Double = ds.Tables("E").Compute("SUM(OutAmt)", "")
                    Dim r3 As Double = ds.Tables("E").Compute("SUM(DisAmt)", "")
                    Dim r4 As Double = ds.Tables("E").Compute("SUM(OutAmtC)", "")
                    Dim r5 As Double = ds.Tables("E").Compute("SUM(DisAmtC)", "")
                    R("Abt") = "Total"
                    R("OutAmt") = r2
                    R("DisAmt") = r3
                    R("OutAmtC") = r4
                    R("DisAmtC") = r5
                    ds.Tables("E").Rows.Add(R)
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

    'Private Sub LinkLabel3_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs)
    '    FrmPrintSetup.ShowDialog()
    'End Sub

    'Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs)
    '    Exp_Excel(DGV_AllList)

    'End Sub
    'Private Sub Exp_Excel(ByVal Dgv As DataGridView)
    '    'ExplorereVisible()
    '    Dim SD As New SaveFileDialog()
    '    SD.Filter = "Excel (*.xlsx)|*.xlsx"
    '    If SD.ShowDialog() = DialogResult.OK Then
    '        If SD.FileName <> "" Then

    '            Dim TemPDgv As New DataGridView
    '            Dim PrCount As Integer = 0
    '            For i As Integer = 0 To Dgv.Columns.Count - 1
    '                If Dgv.Columns(i).Visible = True Then
    '                    PrCount += 1
    '                End If
    '            Next

    '            Dim Clm As Integer = 0
    '            TemPDgv.ColumnCount = PrCount  ' Dgv.Columns.Count
    '            For i As Integer = 0 To Dgv.Columns.Count - 1
    '                If Dgv.Columns(i).Visible = True Then
    '                    TemPDgv.Columns(Clm).HeaderText = Dgv.Columns(i).HeaderText
    '                    Clm += 1
    '                End If
    '            Next

    '            For cc As Integer = 0 To Dgv.Rows.Count - 1
    '                Dim AddClm As Integer = 0
    '                TemPDgv.Rows.Add()
    '                For j As Integer = 0 To Dgv.Columns.Count - 1
    '                    If Dgv.Columns(j).Visible = True Then
    '                        If IsDate(Dgv.Rows(cc).Cells(j).Value) = True Then
    '                            TemPDgv.Rows(cc).Cells(AddClm).Value = CDate(Dgv.Rows(cc).Cells(j).Value).ToShortDateString
    '                        Else
    '                            TemPDgv.Rows(cc).Cells(AddClm).Value = Dgv.Rows(cc).Cells(j).Value
    '                        End If
    '                        AddClm += 1
    '                    End If
    '                Next
    '                'End If
    '            Next

    '            Cls_Global.dgv = TemPDgv
    '            FrmExportToExcelProgrss.File_Name = SD.FileName
    '            FrmExportToExcelProgrss.BackgroundWorker1.RunWorkerAsync()

    '        End If
    '    End If
    'End Sub
    'Private Sub LinkLabel2_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs)
    '    Dim V_lbl() As Integer
    '    ReDim V_lbl(8)
    '    V_lbl(0) = 0
    '    V_lbl(1) = 0
    '    V_lbl(2) = 0
    '    V_lbl(3) = 0
    '    V_lbl(4) = 1
    '    V_lbl(5) = 1
    '    V_lbl(6) = 0
    '    V_lbl(7) = 0
    '    V_lbl(8) = 0

    '    Dim V_Std() As Boolean
    '    ReDim V_Std(8)
    '    V_Std(0) = True
    '    V_Std(1) = True
    '    V_Std(2) = True
    '    V_Std(3) = True
    '    V_Std(4) = True
    '    If Std_Currency <> "" Then
    '        V_Std(5) = True
    '    Else
    '        V_Std(5) = False
    '    End If
    '    V_Std(6) = True
    '    V_Std(7) = False
    '    V_Std(8) = False

    '    exam_DGV_1(DGV_AllList, V_lbl, V_Std)
    '    printbonus_1("Date: " & LoginDate & " ကုန်သွင်သူ ပေးရရန်ရှိစာရင်း")
    'End Sub
    'Public Sub printbonus_1(ByVal Title_ As String)
    '    GridPrinter = Nothing
    '    If GridPrinter Is Nothing Then
    '        GridPrinter = New DataGridPrinter(Me.DataGridView7)
    '    End If
    '    With GridPrinter
    '        .HeaderText = Title_ ' "ROOM ITEM(Light Food)"
    '        .HeaderHeightPercent = CInt(4)
    '        .FooterHeightPercent = CInt(4)
    '        .InterSectionSpacingPercent = CInt(1)
    '        .HeaderPen = New Pen(Color.Black)
    '        .FooterPen = New Pen(Color.Black)
    '        .GridPen = New Pen(Color.Black)
    '        'Page Setup
    '        Dim a As New System.Drawing.Printing.PaperSize("A4", 827, 1169)
    '        a.PaperName = Paper_Kind
    '        Dim ps As New PageSettings
    '        ps.PaperSize = a
    '        ps.Landscape = Paper_Lansc
    '        ps.Margins.Top = Paper_Top
    '        ps.Margins.Bottom = Paper_Bottom
    '        ps.Margins.Left = Paper_Left
    '        ps.Margins.Right = Paper_Right
    '        .PrintDocument.DefaultPageSettings = ps
    '        'End Page Set Up
    '        .PrintDocument.PrinterSettings.PrinterName = x_PrinterName
    '    End With
    '    With Me.PrintPreviewDialog1
    '        'PrintPreviewDialog1.window
    '        .Document = GridPrinter.PrintDocument
    '        If .ShowDialog = DialogResult.OK Then
    '            GridPrinter.Print()
    '        End If
    '    End With
    'End Sub
    'Public Sub exam_DGV_1(ByVal Dgv As DataGridView, ByVal lst() As Integer, ByVal work_Std() As Boolean)
    '    Dim dt As New DataTable
    '    For j As Integer = 0 To Dgv.Columns.Count - 1
    '        If work_Std(j) = True Then dt.Columns.Add(Dgv.Columns(j).HeaderText, GetType(String))
    '    Next

    '    ReDim AlignBoday(lst.Count)
    '    For ls As Integer = 0 To lst.Count - 1
    '        If work_Std(ls) = True Then AlignBoday(ls) = lst(ls)
    '    Next

    '    For i As Integer = 0 To Dgv.Rows.Count - 1
    '        Dim StRow As DataRow = dt.NewRow()
    '        Dim k As Integer = 0
    '        For j As Integer = 0 To Dgv.Columns.Count - 1
    '            If work_Std(j) = True Then
    '                StRow(k) = Dgv.Rows(i).Cells(j).Value
    '                k += 1
    '            End If
    '        Next
    '        dt.Rows.Add(StRow)
    '    Next

    '    With Me.DataGridView7
    '        .DataSource = dt
    '        Dim k As Integer = 0
    '        For j As Integer = 0 To Dgv.Columns.Count - 1
    '            If work_Std(j) = True Then
    '                .Columns(k).Width = Dgv.Columns(j).Width
    '                k += 1
    '            End If
    '        Next
    '    End With
    'End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If cboSearchType.Text = "တစ်ဉီးချင်း" Then
            FindDta()

        Else
            LoadDgvAll(" Where  rKey = '" & RegKey & "'")
        End If
    End Sub

    Private Sub cboSearchType_DropDownClosed(sender As Object, e As EventArgs) Handles cboSearchType.DropDownClosed
        If cboSearchType.Text = "တစ်ဉီးချင်း" Then
            Dgv_Sup.Visible = True
            Dgv_Sup2.Visible = True
        Else
            Dgv_All.Visible = True
        End If
    End Sub

    'Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
    '    FindDta()
    'End Sub
End Class

