Imports System.Data.SqlClient
Public Class UCRpt_PS
    Public Shared U As UCRpt_PS
    'Dim Rp_Out As UCRptOut = New UCRptOut

    Public Shared Dgv_Sale As DataGridView
    Public Shared Dgv_SaleBSelling As DataGridView
    Public Shared Dgv_Purchase As DataGridView
    Public Shared Dgv_Stock As DataGridView

    Public Shared DoSle As String
    'Public Shared S_Cbo As ComboBox
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub LoadIni()
        'Dgv_Sale = Me.DGVSale
        'Dgv_SaleBSelling = Me.DGVSaleBSelling
        'Dgv_Purchase = Me.DGVPurchase
        'Dgv_Stock = Me.DGVStock

        Dgv_SaleBSelling.DefaultCellStyle.Font = Ft9b
        Dgv_SaleBSelling.ColumnHeadersDefaultCellStyle.Font = Ft9b

        Dgv_Sale.DefaultCellStyle.Font = Ft9b
        Dgv_Sale.ColumnHeadersDefaultCellStyle.Font = Ft9b

        Dgv_Purchase.DefaultCellStyle.Font = Ft9b
        Dgv_Purchase.ColumnHeadersDefaultCellStyle.Font = Ft9b

        Dgv_Stock.DefaultCellStyle.Font = Ft9b
        Dgv_Stock.ColumnHeadersDefaultCellStyle.Font = Ft9b

        cboStore.DataSource = Store_Table
        cboStore.DisplayMember = "Store"
    End Sub
    Public Sub IniClr()
        btnSale.BackColor = Color.White
        btnSale.ForeColor = Color.Black

        btnPurchase.BackColor = Color.White
        btnPurchase.ForeColor = Color.Black

        btnStock.BackColor = Color.White
        btnStock.ForeColor = Color.Black

        Dgv_Purchase.Visible = False
        Dgv_Sale.Visible = False
        Dgv_SaleBSelling.Visible = False
        Dgv_Stock.Visible = False

    End Sub

    Private Sub btnSale_Click(sender As Object, e As EventArgs) Handles btnSale.Click
        lblTitle.Text = btnSale.Text
        DoSle = "Sale"
        IniClr()
        btnSale.BackColor = Sl_ClrM
        btnSale.ForeColor = Color.White
        Dgv_Sale.Visible = True
        AddCombo()
    End Sub

    Private Sub btnPurchase_Click(sender As Object, e As EventArgs) Handles btnPurchase.Click
        lblTitle.Text = btnPurchase.Text
        DoSle = "Purchase"
        IniClr()
        btnPurchase.BackColor = Sl_ClrM
        btnPurchase.ForeColor = Color.White
        DGVPurchase.Visible = True
        AddCombo_Purchase()
    End Sub

    Private Sub btnStock_Click(sender As Object, e As EventArgs) Handles btnStock.Click
        lblTitle.Text = btnStock.Text
        DoSle = "Stock"
        IniClr()
        btnStock.BackColor = Sl_ClrM
        btnStock.ForeColor = Color.White
        Dgv_Stock.Visible = True
        AddCombo_Stock()
    End Sub

    Public Sub AddCombo()
        cboDoType.Items.Clear()
        cboDoType.Items.Add("Barcode")
        cboDoType.Items.Add("အမည်")
        cboDoType.Items.Add("အမျိုးအစား")
        cboDoType.Items.Add("ဘောက်ချာနံပါတ်")
        cboDoType.Items.Add("ဝယ်သူအမည်")
        cboDoType.Items.Add("အရောင်းအကောင်းဆုံးပစ္စည်းများ")
        cboDoType.Items.Add("အရောင်းထိုင်သောပစ္စည်းများ")
        cboDoType.Items.Add("အမြတ်အများဆုံးပစ္စည်းစာရင်း")
        cboDoType.Items.Add("အားလုံးရှာရန်")
    End Sub
    Public Sub AddCombo_Purchase()
        cboDoType.Items.Clear()
        cboDoType.Items.Add("Barcode")
        cboDoType.Items.Add("အမည်")
        cboDoType.Items.Add("အမျိုးအစား")
        cboDoType.Items.Add("ဘောက်ချာနံပါတ်")
        cboDoType.Items.Add("ကုန်သွင်းသူအမည်")
        cboDoType.Items.Add("အားလုံးရှာရန်")
    End Sub
    Public Sub AddCombo_Stock()
        cboDoType.Items.Clear()
        cboDoType.Items.Add("Barcode")
        cboDoType.Items.Add("အမည်")
        cboDoType.Items.Add("အမျိုးအစား")
        cboDoType.Items.Add("အနည်းဆုံးလက်ကျန်အောက်")
        cboDoType.Items.Add("အများဆုံးလက်ကျန်")
        cboDoType.Items.Add("အနည်းဆုံးလက်ကျန်")
        cboDoType.Items.Add("လက်ကျန်မရှိသောစာရင်း")
    End Sub
    Private Sub StLblVisi(ByVal Std As Boolean)
        txtSDate.Visible = Std
        txtEDate.Visible = Std
        Label7.Visible = Std
        Label4.Visible = Std
    End Sub
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Select Case DoSle
            Case "Sale"
                StLblVisi(True)
                UCRptOut.U.Do_Dgv = "Sale1"
                Dim Sq As String = " Where rKey = '" & RegKey & "'"
                If cboStore.Text <> "" Then
                    Sq = Sq & " and Store = N'" & cboStore.Text & "'"
                End If

                Select Case cboDoType.Text
                    Case "Barcode"
                        If txtSearch.Text <> "" Then Sq = Sq & " and Barcode = N'" & txtSearch.Text & "'"
                    Case "အမည်"
                        If txtSearch.Text <> "" Then Sq = Sq & " and StockName = N'" & txtSearch.Text & "'"
                    Case "အမျိုးအစား"
                        If txtSearch.Text <> "" Then Sq = Sq & " and Catg = N'" & txtSearch.Text & "'"
                    Case "ဘောက်ချာနံပါတ်"
                        If txtSearch.Text <> "" Then Sq = Sq & " and VNo = N'" & txtSearch.Text & "'"
                    Case "ဝယ်သူအမည်"
                        If txtSearch.Text <> "" Then Sq = Sq & " and S.CID = (Select Top(1) AID From TblCProfile Where CName = N'" & txtSearch.Text & "' and rKey = '" & RegKey & "')"
                    Case "အရောင်းအကောင်းဆုံးပစ္စည်းများ"
                        UCRptOut.U.Do_Dgv = "Sale2"
                        ReportSell_BSelItm(Sq & " and IDate BETWEEN '" & txtSDate.Text & "' AND '" & txtEDate.Text & "'", "Qty DESC")
                        Exit Sub
                    Case "အရောင်းထိုင်သောပစ္စည်းများ"
                        UCRptOut.U.Do_Dgv = "Sale2"
                        ReportSell_BSelItm(Sq & " and IDate BETWEEN '" & txtSDate.Text & "' AND '" & txtEDate.Text & "'", "Qty ASC")
                        Exit Sub
                    Case "အမြတ်အများဆုံးပစ္စည်းစာရင်း"
                        UCRptOut.U.Do_Dgv = "Sale2"
                        ReportSell_BSelItm(Sq & " and IDate BETWEEN '" & txtSDate.Text & "' AND '" & txtEDate.Text & "'", "TProfit DESC")
                        Exit Sub
                    Case "အားလုံးရှာရန်"
                End Select
                ReportSell(Sq & " and S.IDate BETWEEN '" & txtSDate.Text & "' AND '" & txtEDate.Text & "'")
            Case "Purchase"
                StLblVisi(True)
                UCRptOut.U.Do_Dgv = "Purchase"
                Dim Sq As String = " Where rKey = '" & RegKey & "'"
                If cboStore.Text <> "" Then
                    Sq = Sq & " and Store = N'" & cboStore.Text & "'"
                End If

                Select Case cboDoType.Text
                    Case "Barcode"
                        If txtSearch.Text <> "" Then Sq = Sq & " and Barcode = N'" & txtSearch.Text & "'"
                    Case "အမည်"
                        If txtSearch.Text <> "" Then Sq = Sq & " and StockName = N'" & txtSearch.Text & "'"
                    Case "အမျိုးအစား"
                        If txtSearch.Text <> "" Then Sq = Sq & " and Catg = N'" & txtSearch.Text & "'"
                    Case "ဘောက်ချာနံပါတ်"
                        If txtSearch.Text <> "" Then Sq = Sq & " and VNo = N'" & txtSearch.Text & "'"
                    Case "ကုန်သွင်းသူအမည်"
                        If txtSearch.Text <> "" Then Sq = Sq & " and S.SID = (Select Top(1) AID From TblSProfile Where SName = N'" & txtSearch.Text & "' and rKey = '" & RegKey & "')"
                    Case "အားလုံးရှာရန်"
                End Select
                ReportPurchase(Sq & " and S.IDate BETWEEN '" & txtSDate.Text & "' AND '" & txtEDate.Text & "'")
            Case "Stock"
                StLblVisi(False)
                UCRptOut.U.Do_Dgv = "Stock"
                Dim Sq As String = " Where rKey = '" & RegKey & "'"
                If cboStore.Text <> "" Then
                    Sq = Sq & " and Store = N'" & cboStore.Text & "'"
                End If
                Dim Sq2 As String = ""
                Select Case cboDoType.Text
                    Case "Barcode"
                        If txtSearch.Text <> "" Then Sq = Sq & " and Barcode = N'" & txtSearch.Text & "'"
                    Case "အမည်"
                        If txtSearch.Text <> "" Then Sq = Sq & " and StockName = N'" & txtSearch.Text & "'"
                    Case "အမျိုးအစား"
                        If txtSearch.Text <> "" Then Sq = Sq & " and Catg = N'" & txtSearch.Text & "'"
                    Case "အနည်းဆုံးလက်ကျန်အောက်"
                        Sq = Sq & " and (Select Qty From TblStock As D Where  D.Barcode = S.Barcode and D.Store = S.Store and rKey = '" & RegKey & "') <"
                        Sq = Sq & " (Select Reorder From TblStock As D Where  D.Barcode = S.Barcode and D.Store = S.Store and rKey = '" & RegKey & "')"
                    Case "အများဆုံးလက်ကျန်"
                        Sq2 = Sq2 & " Order By (Qty) DESC "
                    Case "အနည်းဆုံးလက်ကျန်"
                        Sq2 = Sq2 & " Order By (Qty) ASC "
                    Case "လက်ကျန်မရှိသောစာရင်း"
                        Sq2 = Sq2 & " and Qty <= '0' Order By (Qty) ASC "
                End Select
                ReportStock(Sq, Sq2)
        End Select
    End Sub
    Public Sub ReportStock(ByVal v1 As String, ByVal OrdBy As String)
        Try

            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            Dim Stro As String = "Catg,Reorder,SPrice1,SPrice2,SPrice3,SPrice4,UName,"
            Stro = Stro & "FSPrice1,FSPrice2,FSPrice3,FSPrice4,D1,D2,D3,D4,"
            Stro = Stro & "ISNULL((PkSale1),0) As PkSale1,ISNULL((PkSale2),0) As PkSale2,ISNULL((PkSale3),0) As PkSale3,ISNULL((PkSale4),0) As PkSale4,"
            Stro = Stro & "ISNULL((FPkSale1),0) As FPkSale1,ISNULL((FPkSale2),0) As FPkSale2,ISNULL((FPkSale3),0) As FPkSale3,ISNULL((FPkSale4),0) As FPkSale4,ISNULL((PackSize),0) As PackSize,"
            Dim Sq_ As String = "Select " & Stro & "ROW_NUMBER() OVER(ORDER BY S.Barcode ASC) AS Row,StockName,(Qty) As Qt,Store,Barcode from TblStock As S " & v1

            da = New SqlDataAdapter(Sq_ & OrdBy, conn)
            da.Fill(ds, "E")
            With Dgv_Stock
                .DataSource = Nothing
                If ds.Tables("E").Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 29
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "Barcode"
                    .Columns(2).DataPropertyName = "StockName"
                    .Columns(3).DataPropertyName = "Catg"
                    .Columns(4).DataPropertyName = "Store"
                    .Columns(5).DataPropertyName = "Qt"
                    .Columns(6).DataPropertyName = "UName"
                    .Columns(7).DataPropertyName = "Reorder"
                    .Columns(8).DataPropertyName = "SPrice1"
                    .Columns(9).DataPropertyName = "SPrice2"
                    .Columns(10).DataPropertyName = "SPrice3"
                    .Columns(11).DataPropertyName = "SPrice4"

                    .Columns(12).DataPropertyName = "D1"
                    .Columns(13).DataPropertyName = "D2"
                    .Columns(14).DataPropertyName = "D3"
                    .Columns(15).DataPropertyName = "D4"

                    .Columns(16).DataPropertyName = "FSPrice1"
                    .Columns(17).DataPropertyName = "FSPrice2"
                    .Columns(18).DataPropertyName = "FSPrice3"
                    .Columns(19).DataPropertyName = "FSPrice4"

                    .Columns(20).DataPropertyName = "PackSize"

                    .Columns(21).DataPropertyName = "PkSale1"
                    .Columns(22).DataPropertyName = "PkSale2"
                    .Columns(23).DataPropertyName = "PkSale3"
                    .Columns(24).DataPropertyName = "PkSale4"

                    .Columns(25).DataPropertyName = "FPkSale1"
                    .Columns(26).DataPropertyName = "FPkSale2"
                    .Columns(27).DataPropertyName = "FPkSale3"
                    .Columns(28).DataPropertyName = "FPkSale4"

                    Dim R As DataRow = ds.Tables("E").NewRow
                    Dim r1 As Double = ds.Tables("E").Compute("SUM(Qt)", "")
                    Dim r2 As Double = ds.Tables("E").Compute("SUM(SPrice1)", "")
                    Dim r3 As Double = ds.Tables("E").Compute("SUM(SPrice2)", "")
                    Dim r4 As Double = ds.Tables("E").Compute("SUM(SPrice3)", "")
                    Dim r5 As Double = ds.Tables("E").Compute("SUM(SPrice4)", "")

                    R("Store") = "Total"
                    R("Qt") = r1
                    R("SPrice1") = r2
                    R("SPrice2") = r3
                    R("SPrice3") = r4
                    R("SPrice4") = r5

                    Dim r12 As Double = ds.Tables("E").Compute("SUM(FSPrice1)", "")
                    Dim r13 As Double = ds.Tables("E").Compute("SUM(FSPrice2)", "")
                    Dim r14 As Double = ds.Tables("E").Compute("SUM(FSPrice3)", "")
                    Dim r15 As Double = ds.Tables("E").Compute("SUM(FSPrice4)", "")
                    R("FSPrice1") = r12
                    R("FSPrice2") = r13
                    R("FSPrice3") = r14
                    R("FSPrice4") = r15

                    Dim ar12 As Double = ds.Tables("E").Compute("SUM(PkSale1)", "")
                    Dim ar13 As Double = ds.Tables("E").Compute("SUM(PkSale2)", "")
                    Dim ar14 As Double = ds.Tables("E").Compute("SUM(PkSale3)", "")
                    Dim ar15 As Double = ds.Tables("E").Compute("SUM(PkSale4)", "")
                    R("PkSale1") = ar12
                    R("PkSale2") = ar13
                    R("PkSale3") = ar14
                    R("PkSale4") = ar15

                    Dim br12 As Double = ds.Tables("E").Compute("SUM(FPkSale1)", "")
                    Dim br13 As Double = ds.Tables("E").Compute("SUM(FPkSale2)", "")
                    Dim br14 As Double = ds.Tables("E").Compute("SUM(FPkSale3)", "")
                    Dim br15 As Double = ds.Tables("E").Compute("SUM(FPkSale4)", "")
                    R("FPkSale1") = br12
                    R("FPkSale2") = br13
                    R("FPkSale3") = br14
                    R("FPkSale4") = br15

                    ds.Tables("E").Rows.Add(R)
                    .DataSource = ds.Tables("E")

                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft9b
                    lblTotalQty.Text = CStr(r1)
                    lblTotal.Text = CStr(r2)
                    'UCRptExcelPrint.U.txtRptType.Text = "Stock"
                End If
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub

    Public Sub Visi_Std()
        With Dgv_Stock
            Select Case St_NumSalePrice
                Case 3
                    .Columns(11).Visible = False
                    .Columns(15).Visible = False
                Case 2
                    .Columns(11).Visible = False
                    .Columns(10).Visible = False
                    .Columns(14).Visible = False
                    .Columns(15).Visible = False
                Case 1
                    .Columns(11).Visible = False
                    .Columns(10).Visible = False
                    .Columns(9).Visible = False

                    .Columns(13).Visible = False
                    .Columns(14).Visible = False
                    .Columns(15).Visible = False
            End Select

            If Std_Currency <> "" Then
                Select Case St_NumSalePrice
                    Case 3
                        .Columns(19).Visible = False
                    Case 2
                        .Columns(19).Visible = False
                        .Columns(18).Visible = False
                    Case 1
                        .Columns(19).Visible = False
                        .Columns(18).Visible = False
                        .Columns(17).Visible = False
                End Select
            Else
                .Columns(19).Visible = False
                .Columns(18).Visible = False
                .Columns(17).Visible = False
                .Columns(16).Visible = False
            End If
            If St_itmPackSize = 0 Then
                For r As Integer = 20 To 28
                    .Columns(r).Visible = False
                Next
            Else
                Select Case St_NumSalePrice
                    Case 3
                        .Columns(24).Visible = False
                    Case 2
                        .Columns(24).Visible = False
                        .Columns(23).Visible = False
                    Case 1
                        .Columns(24).Visible = False
                        .Columns(23).Visible = False
                        .Columns(22).Visible = False
                End Select
                If Std_Currency <> "" Then
                    Select Case St_NumSalePrice
                        Case 3
                            .Columns(28).Visible = False
                        Case 2
                            .Columns(28).Visible = False
                            .Columns(27).Visible = False
                        Case 1
                            .Columns(28).Visible = False
                            .Columns(27).Visible = False
                            .Columns(26).Visible = False
                    End Select
                Else
                    .Columns(25).Visible = False
                    .Columns(26).Visible = False
                    .Columns(27).Visible = False
                    .Columns(28).Visible = False
                End If
            End If
        End With
    End Sub
    Public Sub ReportPurchase(ByVal v1 As String)
        Try
            'TblPurchase AID, IDate, VNo, Barcode, StockName, Catg, Qty, Price, Store, SID, rKey, Remark, AVrID, UName, FPrice, CrAID, CrRate
            'TblSProfile AID, SName, PhNo, Address, OAmt, rKey, FAmt

            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            Dim SupName As String = "ISNULL((Select Top(1) D1.SName from TblSProfile As D1 where D1.AID = S.SID and rKey = '" & RegKey & "'),'') As SName,"
            Dim Stro As String = "Catg,UName, Remark,"
            Dim Sq_ As String = "Select " & SupName & Stro & "ROW_NUMBER() OVER(ORDER BY S.StockName ASC) AS Row,Barcode,StockName,Store,IDate,VNo,Qty,Price,FPrice,(Qty * Price) as Total,"
            Sq_ = Sq_ & "(Qty * ISNULL(FPrice,0)) as FTotal from TblPurchase As S " & v1 & " and Qty > 0 Order by AID ASC"
            da = New SqlDataAdapter(Sq_, conn)
            da.Fill(ds, "E")
            With Dgv_Purchase
                .DataSource = Nothing
                If ds.Tables("E").Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 15
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "VNo"
                    .Columns(3).DataPropertyName = "Barcode"
                    .Columns(4).DataPropertyName = "StockName"
                    .Columns(5).DataPropertyName = "Catg"
                    .Columns(6).DataPropertyName = "Qty"
                    .Columns(7).DataPropertyName = "UName"
                    .Columns(8).DataPropertyName = "Price"
                    .Columns(9).DataPropertyName = "FPrice"
                    If Std_Currency <> "" Then
                        .Columns(9).Visible = True
                    Else
                        .Columns(9).Visible = False
                    End If
                    .Columns(10).DataPropertyName = "Total"
                    .Columns(11).DataPropertyName = "FTotal"
                    If Std_Currency <> "" Then
                        .Columns(11).Visible = True
                    Else
                        .Columns(11).Visible = False
                    End If
                    .Columns(12).DataPropertyName = "Store"
                    .Columns(13).DataPropertyName = "SName"
                    .Columns(14).DataPropertyName = "Remark"
                    Dim R As DataRow = ds.Tables("E").NewRow
                    Dim r1 As Double = ds.Tables("E").Compute("SUM(Qty)", "")
                    Dim r2 As Double = ds.Tables("E").Compute("SUM(Total)", "")
                    R("Catg") = "Total"
                    R("Qty") = r1
                    R("Total") = r2
                    Dim r3 As Double = ds.Tables("E").Compute("SUM(FTotal)", "")
                    R("FTotal") = r3
                    ds.Tables("E").Rows.Add(R)
                    .DataSource = ds.Tables("E")
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft9b
                    lblTotalQty.Text = CStr(r1)
                    lblTotal.Text = CStr(r2)
                    'UCRptExcelPrint.U.txtRptType.Text = "Purchase"
                End If
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    Public Sub ReportSell_BSelItm(ByVal v1 As String, ByVal Ord As String)
        Try
            Dim AA As String = "Select ROW_NUMBER() OVER(ORDER BY Sum(Qty) ASC) AS Row,Max(Barcode) As Barcode,Store,Max(StockName) As StockName,"
            AA = AA & "Max(Catg) As Catg,Max(UName) As UName,Sum(Qty) As Qty,Sum(((Price - Discount) - PPrice) *  (Qty)) as TProfit  From TblSale "
            AA = AA & v1 & " And (Barcode Is Not NULL) And (Barcode <> '') and Qty > 0  Group By Barcode,Store"
            Dim da As SqlDataAdapter
            Dim ds As New DataSet

            da = New SqlDataAdapter(AA, conn)
            da.Fill(ds, "E")
            With Dgv_SaleBSelling
                .DataSource = Nothing
                If ds.Tables("E").Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 7
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "Barcode"
                    .Columns(2).DataPropertyName = "StockName"
                    .Columns(3).DataPropertyName = "Catg"
                    .Columns(4).DataPropertyName = "Qty"
                    .Columns(5).DataPropertyName = "UName"
                    .Columns(6).DataPropertyName = "Store"

                    ds.Tables("E").DefaultView.Sort = Ord
                    .DataSource = ds.Tables("E")
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft9b
                    '   UCRptExcelPrint.U.txtRptType.Text = "Sale"
                    lblTotalQty.Text = ""
                    lblTotal.Text = ""
                End If
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    Public Sub ReportSell(ByVal v1 As String)
        Try
            'TblSale AID, IDate, VNo, Barcode, StockName, Catg, Qty, Discount, Price, Store, CID, rKey, SaleType, AvAID, PPrice, UName, Tax
            'TblCProfile AID, CName, PhNo, Address, OAmt, rKey
            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            Dim SupName As String = "ISNULL((Select Top(1) D1.CName from TblCProfile As D1 where D1.AID = S.CID and rKey = '" & RegKey & "'),'') As CName,"
            Dim Stro As String = "Catg,UName,SaleType,"
            Dim Sq_ As String = "Select " & SupName & Stro & "ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,Barcode,StockName,Store,IDate,VNo,Qty,Price,(Qty * (Price - Discount)) as Total,"
            Sq_ = Sq_ & "(Qty * ISNULL(Discount,0)) as DisTotal from TblSale As S " & v1 & " and Qty > 0 Order By AID ASC" ',(Qty * ISNULL(Tax,0)) as TaxTotal

            da = New SqlDataAdapter(Sq_, conn)
            da.Fill(ds, "E")
            With Dgv_Sale
                .DataSource = Nothing
                If ds.Tables("E").Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 14
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "VNo"
                    .Columns(3).DataPropertyName = "Barcode"
                    .Columns(4).DataPropertyName = "StockName"
                    .Columns(5).DataPropertyName = "Catg"
                    .Columns(6).DataPropertyName = "Qty"
                    .Columns(7).DataPropertyName = "UName"
                    .Columns(8).DataPropertyName = "Price"
                    .Columns(9).DataPropertyName = "DisTotal"
                    .Columns(10).DataPropertyName = "Total"
                    .Columns(11).DataPropertyName = "SaleType"
                    .Columns(12).DataPropertyName = "Store"
                    .Columns(13).DataPropertyName = "CName"

                    Dim R As DataRow = ds.Tables("E").NewRow
                    Dim r1 As Double = ds.Tables("E").Compute("SUM(Qty)", "")
                    Dim r2 As Double = ds.Tables("E").Compute("SUM(Total)", "")
                    Dim r3 As Double = ds.Tables("E").Compute("SUM(DisTotal)", "")
                    'Dim r4 As Double = ds.Tables("E").Compute("SUM(TaxTotal)", "")
                    R("Catg") = "Total"
                    R("Qty") = r1
                    R("Total") = r2
                    R("DisTotal") = r3
                    'R("TaxTotal") = r4

                    ds.Tables("E").Rows.Add(R)
                    .DataSource = ds.Tables("E")
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft9b
                    '   UCRptExcelPrint.U.txtRptType.Text = "Sale"
                    lblTotalQty.Text = CStr(r1)
                    lblTotal.Text = CStr(r2)
                End If
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub cboDoType_DropDownClosed(sender As Object, e As EventArgs) Handles cboDoType.DropDownClosed
        If DoSle = "Sale" Then
            If cboDoType.Text = "အရောင်းအကောင်းဆုံးပစ္စည်းများ" Or cboDoType.Text = "အရောင်းထိုင်သောပစ္စည်းများ" Or cboDoType.Text = "အမြတ်အများဆုံးပစ္စည်းစာရင်း" Then
                Dgv_SaleBSelling.Visible = True
                Dgv_Sale.Visible = False
            Else
                Dgv_SaleBSelling.Visible = False
                Dgv_Sale.Visible = True
            End If
        Else
            Dgv_SaleBSelling.Visible = False
            Dgv_Sale.Visible = False
        End If
    End Sub

    Private Sub UCRptPurSell_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dgv_Sale = Me.DGVSale
        Dgv_SaleBSelling = Me.DGVSaleBSelling
        Dgv_Purchase = Me.DGVPurchase
        Dgv_Stock = Me.DGVStock

        Dgv_Sale.Location = New Point(1, 168)
        Dgv_Sale.Width = 1091
        Dgv_Sale.Height = 443

        Dgv_SaleBSelling.Location = New Point(1, 168)
        Dgv_SaleBSelling.Width = 1091
        Dgv_SaleBSelling.Height = 443

        Dgv_Purchase.Location = New Point(1, 168)
        Dgv_Purchase.Width = 1091
        Dgv_Purchase.Height = 443

        Dgv_Stock.Location = New Point(1, 168)
        Dgv_Stock.Width = 1091
        Dgv_Stock.Height = 443

        Visi_Std()
    End Sub
End Class

