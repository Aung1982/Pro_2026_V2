'Public Class UCPosRpt_bak
Imports System.Data.SQLite
Imports System.IO
Imports System.Management
Imports System.Threading
Imports Newtonsoft.Json.Linq
Imports Spire.Pdf.HtmlConverter

Public Class UCPosRpt_bak
    Dim U As UCPosRpt_bak
    Dim Dgv_Stock As DataGridView
    Dim Dgv_Sale As DataGridView
    Dim Dgv_ByVou As DataGridView

    Public Sub New()
        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
            'Throw New Exception("UCRegisterItem must be created on STA thread")
            Exit Sub
        End If
        InitializeComponent()
        U = Me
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
    Private Sub DesignDGV2(ByVal dgv As DataGridView)
        With dgv
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft11
            .ColumnHeadersDefaultCellStyle.Font = Ft11

            '.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(102, 102, 102)
            '.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(102, 102, 102)
            '.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(102, 102, 102)
            '.ColumnHeadersDefaultCellStyle.ForeColor = Color.White

            .AlternatingRowsDefaultCellStyle.BackColor = Color.White ' Color.WhiteSmoke

            .GridColor = Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.BackColor = Color.White ' Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.WhiteSmoke ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
            .RowTemplate.Height = 38

            .RowHeadersVisible = False
            .AllowUserToAddRows = False
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            '.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        End With
    End Sub
    Private Sub UIColor()
        btnSale.ForeColor = Color.FromArgb(125, 125, 125)
        btnPurchase.ForeColor = Color.FromArgb(125, 125, 125)
        btnStock.ForeColor = Color.FromArgb(125, 125, 125)

        btnSale.BackColor = Color.White
        btnPurchase.BackColor = Color.White
        btnStock.BackColor = Color.White
    End Sub
    Public Sub LoadIni()
        UIColor()
        pnlSaleDgv.Visible = True
        Dgv_Stock.Visible = False
        btnSale.BackColor = Color.FromArgb(125, 125, 125)
        btnSale.ForeColor = Color.White

        'AddComboStock()
        AddComboSale()
        cboSaleStore.DataSource = Store_Table_with_All
        cboSaleStore.DisplayMember = "Store"

        cboSaleDate.SelectedIndex = 0
        pnlByVou.Visible = False
        lblSaleQtyName.Visible = False
        lblSaleQty.Visible = False
        lblSaleQtyPcs.Visible = False
        cboSaleType.SelectedIndex = 0

        PictureBox2.Visible = False
        lblDelItem.Visible = False
        'If is_SaleRptInGp Then
        lblSaleGpName.Visible = is_SaleRptInGp
        lblSaleGp.Visible = is_SaleRptInGp
        lblSaleGpKs.Visible = is_SaleRptInGp
        'End If
    End Sub

    Private Sub btnSale_Click(sender As Object, e As EventArgs) Handles btnSale.Click
        RadByTotal.Visible = True
        RadByItem.Visible = True
        Label4.Visible = True

        BtnRemVal.Visible = False
        UIColor()
        pnlSaleDgv.Visible = True
        Dgv_Stock.Visible = False

        Dgv_Sale.DataSource = Nothing
        btnSale.BackColor = Color.FromArgb(125, 125, 125)
        btnSale.ForeColor = Color.White

        AddComboSale()
        cboSaleType.SelectedIndex = 0

        cboSaleDate.SelectedIndex = 0
        cboSaleDate.Enabled = True

        lblSaleRfName.Text = "Refund Total"
    End Sub

    Private Sub UCPosRpt_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(DgvSale)
        DesignDGV(DgvByVou)
        DesignDGV2(DgvDetails)
        DesignDGV(DGVStock)

        pnlSaleDgv.Location = New Point(1, 99)
        pnlSaleDgv.Width = 1112
        pnlSaleDgv.Height = 563

        DGVStock.Location = New Point(1, 99)
        DGVStock.Width = 1112
        DGVStock.Height = 563

        Dgv_ByVou = Me.DgvByVou
        Dgv_Sale = Me.DgvSale
        Dgv_Stock = Me.DGVStock
    End Sub

    Private Sub cboSaleDate_TextChanged(sender As Object, e As EventArgs) Handles cboSaleDate.TextChanged
        If cboSaleDate.Text = "Custom" Then
            txtSaleSDate.Visible = True
            txtSaleEDate.Visible = True
            cboSaleDate.Visible = False
        Else
            txtSaleSDate.Visible = False
            txtSaleEDate.Visible = False
            cboSaleDate.Visible = True
        End If
    End Sub

    Public Enum SaleReportType
        ByItem
        ByTotal
        ByCatgItem
        ByCatgItemTotal
        ByOther
        ByOtherTotal
        ByFocTaxDis
        ByVou
        ByStaffCompair
        ByPurchaseItem
        ByPurchaseTotal
        ByVouPurchase
        ByGiftSet
        ByStockItem
        ByStockDis
        ByUsgDmg
        ByStockAdjust
        ByIMEI_History
        ByExpired
        ByTransfer
        ByItemPurchase
        ByCatgItemPurchase
        ByFocTaxDisPurchase
        ByStockByRemainingValue
        ByStockPurchasePrice
        ByStockByRemainingValueByItem
        ByStockValue
        BySaleRefund
        BySaleItemByItemDate
    End Enum
    Public Sub SetupSaleReportGrid(dgv As DataGridView, rptType As SaleReportType)
        dgv.Columns.Clear()
        dgv.AutoGenerateColumns = False
        Select Case rptType
        '==============================
            ' BY ITEM REPORT
            Case SaleReportType.BySaleItemByItemDate
                dgv.Columns.Add("colNo", "စဉ်")
                dgv.Columns.Add("colDate", "ရက်စွဲ")
                dgv.Columns.Add("colBarcode", "Barcode")
                dgv.Columns.Add("colName", "အမည်")
                dgv.Columns.Add("colCatg", "အမျိုးအစား")
                dgv.Columns.Add("colQty", "အရေအတွက်")
                dgv.Columns.Add("colSalePrice", "ရောင်းဈေး")
                dgv.Columns.Add("colDiscount", "Discount")
                dgv.Columns.Add("colTotal", "ကျသင့်ငွေ")
                dgv.Columns.Add("colStore", "ဆိုင် / ဆိုင်ခွဲ")
                dgv.Columns.Add("colCust", "ဝယ်သူအမည်")
                dgv.Columns.Add("colStaff", "ဝန်ထမ်းအမည်")
                'Date / Barcode / ပစ္စည်းအမည် / အမျိုးအစား / အရေအတွက် / ရောင်းဈေး / Discount / ကျသင့်ငွေ / ဂိုထောင်အမည် / ဝယ်သူအမည် / ဝန်ထမ်းအမည်
                With dgv.Columns
                    .Item("colNo").FillWeight = 4
                    .Item("colDate").FillWeight = 8
                    .Item("colBarcode").FillWeight = 8
                    .Item("colName").FillWeight = 10
                    .Item("colCatg").FillWeight = 10
                    .Item("colQty").FillWeight = 8 '50
                    .Item("colSalePrice").FillWeight = 8 '54
                    .Item("colDiscount").FillWeight = 6
                    .Item("colTotal").FillWeight = 8
                    .Item("colStore").FillWeight = 8
                    .Item("colCust").FillWeight = 8
                    .Item("colStaff").FillWeight = 8
                End With
                dgv.Columns("colNo").AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                dgv.Columns("colNo").Width = 40

                dgv.Columns("colSalePrice").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                dgv.Columns("colSalePrice").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")

                dgv.Columns("colDiscount").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                dgv.Columns("colDiscount").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")

                dgv.Columns("colTotal").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                dgv.Columns("colTotal").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")
            '==============================

            Case SaleReportType.ByStockValue
                dgv.Columns.Add("colNo", "စဉ်")
                dgv.Columns.Add("colStore", "ဆိုင် / ဆိုင်ခွဲ")
                dgv.Columns.Add("colTotal", "စုစုပေါင်း")

                With dgv.Columns
                    .Item("colNo").FillWeight = 10
                    .Item("colStore").FillWeight = 50
                    .Item("colTotal").FillWeight = 40
                End With
                dgv.Columns("colNo").AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                dgv.Columns("colNo").Width = 50

                dgv.Columns("colTotal").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                dgv.Columns("colTotal").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")

            Case SaleReportType.ByStockPurchasePrice
                dgv.Columns.Add("colNo", "စဉ်")
                dgv.Columns.Add("colDate", "ရက်စွဲ")
                dgv.Columns.Add("colBarcode", "Barcode")
                dgv.Columns.Add("colStockName", "အမည်")
                dgv.Columns.Add("colPrice", "ဝယ်ဈေး")
                dgv.Columns.Add("colFPrice", "ဝယ်ဈေး")

                With dgv.Columns
                    .Item("colNo").FillWeight = 6
                    .Item("colDate").FillWeight = 40
                    .Item("colBarcode").FillWeight = 24
                    .Item("colStockName").FillWeight = 30
                    .Item("colPrice").FillWeight = 30
                    .Item("colFPrice").FillWeight = 30
                End With
                dgv.Columns("colNo").AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                dgv.Columns("colNo").Width = 50
                dgv.Columns("colPrice").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                dgv.Columns("colPrice").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")

                dgv.Columns("colFPrice").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                dgv.Columns("colFPrice").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")
                If Std_Currency = "" Then
                    dgv.Columns("colFPrice").Visible = False
                End If
            Case SaleReportType.ByStockByRemainingValue
                dgv.Columns.Add("colNo", "စဉ်")
                dgv.Columns.Add("colCatg", "အမျိုးအစား")
                dgv.Columns.Add("colStore", "ဆိုင်/ဆိုင်ခွဲး")
                dgv.Columns.Add("colTotal", "ကျသင့်ငွေ")

                With dgv.Columns
                    .Item("colNo").FillWeight = 6
                    .Item("colCatg").FillWeight = 40
                    .Item("colStore").FillWeight = 24
                    .Item("colTotal").FillWeight = 30
                End With
                dgv.Columns("colNo").AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                dgv.Columns("colNo").Width = 50
                dgv.Columns("colTotal").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                dgv.Columns("colTotal").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")

            Case SaleReportType.ByStockByRemainingValueByItem
                dgv.Columns.Add("colNo", "စဉ်")
                dgv.Columns.Add("colDate", "ရက်စွဲ")
                dgv.Columns.Add("colBarcode", "Barcode")
                dgv.Columns.Add("colName", "အမည်")
                dgv.Columns.Add("colQty", "အရေအတွက်")
                dgv.Columns.Add("colTotal", "ကျသင့်ငွေ")

                With dgv.Columns
                    .Item("colNo").FillWeight = 6
                    .Item("colDate").FillWeight = 15
                    .Item("colBarcode").FillWeight = 15
                    .Item("colName").FillWeight = 25
                    .Item("colQty").FillWeight = 24
                    .Item("colTotal").FillWeight = 15
                End With
                dgv.Columns("colNo").AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                dgv.Columns("colNo").Width = 50
                dgv.Columns("colTotal").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                dgv.Columns("colTotal").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")
            Case SaleReportType.ByStockItem
                dgv.Columns.Add("colNo", "စဉ်")
                dgv.Columns.Add("colBarcode", "Barcode")
                dgv.Columns.Add("colName", "အမည်")
                dgv.Columns.Add("colCatg", "အမျိုးအစား")
                dgv.Columns.Add("colQty", "အရေအတွက်")

                With dgv.Columns
                    .Item("colNo").FillWeight = 6
                    .Item("colBarcode").FillWeight = 12
                    .Item("colName").FillWeight = 18
                    .Item("colCatg").FillWeight = 24
                    .Item("colQty").FillWeight = 40
                End With
                dgv.Columns("colNo").AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                dgv.Columns("colNo").Width = 50
                dgv.Columns("colQty").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

            Case SaleReportType.ByItem
                dgv.Columns.Add("colNo", "စဉ်")
                dgv.Columns.Add("colDate", "ရက်စွဲ")
                dgv.Columns.Add("colBarcode", "Barcode")
                dgv.Columns.Add("colName", "အမည်")
                dgv.Columns.Add("colQty", "အရေအတွက်")
                dgv.Columns.Add("colTotal", "ကျသင့်ငွေ")

                With dgv.Columns
                    .Item("colNo").FillWeight = 6
                    .Item("colDate").FillWeight = 10
                    .Item("colBarcode").FillWeight = 18
                    .Item("colName").FillWeight = 25
                    .Item("colQty").FillWeight = 27
                    .Item("colTotal").FillWeight = 14
                End With
                dgv.Columns("colNo").AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                dgv.Columns("colNo").Width = 50

                dgv.Columns("colQty").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                dgv.Columns("colTotal").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

                dgv.Columns("colTotal").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")

            Case SaleReportType.BySaleRefund
                dgv.Columns.Add("colNo", "စဉ်")
                dgv.Columns.Add("colDate", "ရက်စွဲ")
                dgv.Columns.Add("colVou", "ဘောင်ချာ")
                dgv.Columns.Add("colName", "အမည်")
                dgv.Columns.Add("colQty", "အရေအတွက်")
                dgv.Columns.Add("colTotal", "ကျသင့်ငွေ")
                dgv.Columns.Add("colTotalF", "ကျသင့်ငွေ")
                dgv.Columns.Add("colCust", "Name")
                dgv.Columns.Add("colRemark", "မှတ်ချက်")
                With dgv.Columns
                    .Item("colNo").FillWeight = 6
                    .Item("colDate").FillWeight = 10
                    .Item("colVou").FillWeight = 13 'ppp
                    .Item("colName").FillWeight = 14
                    .Item("colQty").FillWeight = 15
                    .Item("colTotal").FillWeight = 10
                    .Item("colTotalF").FillWeight = 10
                    .Item("colCust").FillWeight = 12 ''nn
                    .Item("colRemark").FillWeight = 10
                End With
                dgv.Columns("colNo").AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                dgv.Columns("colNo").Width = 50

                dgv.Columns("colQty").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                dgv.Columns("colTotal").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                dgv.Columns("colTotal").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")

                dgv.Columns("colTotalF").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                dgv.Columns("colTotalF").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")
                'BySaleRefund  colNo,colDate,colName,colQty,colTotal,colRemark ,colVou ,colCust
            Case SaleReportType.ByItemPurchase
                dgv.Columns.Add("colNo", "စဉ်")
                dgv.Columns.Add("colDate", "ရက်စွဲ")
                dgv.Columns.Add("colBarcode", "Barcode")
                dgv.Columns.Add("colName", "အမည်")
                dgv.Columns.Add("colQty", "အရေအတွက်")
                dgv.Columns.Add("colTotal", "ကျသင့်ငွေ")
                dgv.Columns.Add("colTotalF", "ကျသင့်ငွေ")

                With dgv.Columns
                    .Item("colNo").FillWeight = 6
                    .Item("colDate").FillWeight = 10
                    .Item("colBarcode").FillWeight = 18
                    .Item("colName").FillWeight = 23
                    .Item("colQty").FillWeight = 23
                    .Item("colTotal").FillWeight = 10
                    .Item("colTotalF").FillWeight = 10
                End With
                dgv.Columns("colNo").AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                dgv.Columns("colNo").Width = 50

                dgv.Columns("colQty").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

                dgv.Columns("colTotal").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                dgv.Columns("colTotalF").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

                dgv.Columns("colTotal").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")
                dgv.Columns("colTotalF").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")

                If Std_Currency = "" Then
                    dgv.Columns("colTotal").Visible = False
                End If

        '==============================
            Case SaleReportType.ByTotal
                dgv.Columns.Add("colNo", "စဉ်")
                dgv.Columns.Add("colBarcode", "Barcode")
                dgv.Columns.Add("colName", "အမည်")
                dgv.Columns.Add("colQty", "အရေအတွက်")
                dgv.Columns.Add("colTotal", "စုစုပေါင်းကျသင့်ငွေ")

                With dgv.Columns
                    .Item("colNo").FillWeight = 6
                    .Item("colBarcode").FillWeight = 14
                    .Item("colName").FillWeight = 30
                    .Item("colQty").FillWeight = 32
                    .Item("colTotal").FillWeight = 18
                End With
                dgv.Columns("colNo").AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                dgv.Columns("colNo").Width = 50

                dgv.Columns("colQty").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                dgv.Columns("colTotal").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                dgv.Columns("colTotal").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")

            Case SaleReportType.ByCatgItem
                dgv.Columns.Add("colNo", "စဉ်")
                dgv.Columns.Add("colDate", "ရက်စွဲ")
                dgv.Columns.Add("colName", "အမည်")
                dgv.Columns.Add("colCatg", cboSaleType.Text)
                dgv.Columns.Add("colQty", "အရေအတွက်")
                dgv.Columns.Add("colTotal", "ကျသင့်ငွေ")
                With dgv.Columns
                    .Item("colNo").FillWeight = 6
                    .Item("colDate").FillWeight = 10
                    .Item("colName").FillWeight = 25
                    .Item("colCatg").FillWeight = 15
                    .Item("colQty").FillWeight = 30
                    .Item("colTotal").FillWeight = 14
                End With
                dgv.Columns("colNo").AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                dgv.Columns("colNo").Width = 50

                dgv.Columns("colQty").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                dgv.Columns("colTotal").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

                dgv.Columns("colTotal").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")

            Case SaleReportType.ByCatgItemPurchase
                dgv.Columns.Add("colNo", "စဉ်")
                dgv.Columns.Add("colDate", "ရက်စွဲ")
                dgv.Columns.Add("colName", "အမည်")
                dgv.Columns.Add("colCatg", cboSaleType.Text)
                dgv.Columns.Add("colQty", "အရေအတွက်")
                dgv.Columns.Add("colTotal", "ကျသင့်ငွေ")
                dgv.Columns.Add("colTotalF", "ကျသင့်ငွေ")
                With dgv.Columns
                    .Item("colNo").FillWeight = 6
                    .Item("colDate").FillWeight = 10
                    .Item("colName").FillWeight = 22
                    .Item("colCatg").FillWeight = 15
                    .Item("colQty").FillWeight = 27
                    .Item("colTotal").FillWeight = 10
                    .Item("colTotalF").FillWeight = 10
                End With
                dgv.Columns("colNo").AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                dgv.Columns("colNo").Width = 50

                dgv.Columns("colQty").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                dgv.Columns("colTotal").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                dgv.Columns("colTotalF").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

                dgv.Columns("colTotal").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")
                dgv.Columns("colTotalF").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")
                If Std_Currency = "" Then
                    dgv.Columns("colTotal").Visible = False
                End If
            Case SaleReportType.ByCatgItemTotal
                dgv.Columns.Add("colNo", "စဉ်")
                dgv.Columns.Add("colName", "အမည်")
                dgv.Columns.Add("colCatg", cboSaleType.Text)
                dgv.Columns.Add("colQty", "အရေအတွက်")
                dgv.Columns.Add("colTotal", "စုစုပေါင်းကျသင့်ငွေ")

                With dgv.Columns
                    .Item("colNo").FillWeight = 6
                    .Item("colName").FillWeight = 20
                    .Item("colCatg").FillWeight = 20
                    .Item("colQty").FillWeight = 34
                    .Item("colTotal").FillWeight = 20
                End With
                dgv.Columns("colNo").AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                dgv.Columns("colNo").Width = 50

                dgv.Columns("colQty").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                dgv.Columns("colTotal").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

                dgv.Columns("colTotal").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")

            Case SaleReportType.ByOther
                dgv.Columns.Add("colNo", "စဉ်")
                dgv.Columns.Add("colDate", "ရက်စွဲ")
                dgv.Columns.Add("colName", "အမည်")
                dgv.Columns.Add("colQty", "အရေအတွက်")
                dgv.Columns.Add("colTotal", "ကျသင့်ငွေ")

                With dgv.Columns
                    .Item("colNo").FillWeight = 6
                    .Item("colDate").FillWeight = 12
                    .Item("colName").FillWeight = 30
                    .Item("colQty").FillWeight = 35
                    .Item("colTotal").FillWeight = 17
                End With
                dgv.Columns("colNo").AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                dgv.Columns("colNo").Width = 50

                dgv.Columns("colQty").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                dgv.Columns("colTotal").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

                dgv.Columns("colTotal").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")

            Case SaleReportType.ByOtherTotal
                dgv.Columns.Add("colNo", "စဉ်")
                dgv.Columns.Add("colName", "အမည်")
                dgv.Columns.Add("colQty", "အရေအတွက်")
                dgv.Columns.Add("colTotal", "ကျသင့်ငွေ")

                With dgv.Columns
                    .Item("colNo").FillWeight = 6
                    .Item("colName").FillWeight = 36
                    .Item("colQty").FillWeight = 38
                    .Item("colTotal").FillWeight = 20
                End With
                dgv.Columns("colNo").AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                dgv.Columns("colNo").Width = 50

                dgv.Columns("colQty").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                dgv.Columns("colTotal").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

                dgv.Columns("colTotal").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")

            Case SaleReportType.ByFocTaxDis
                dgv.Columns.Add("colNo", "စဉ်")
                dgv.Columns.Add("colDate", "ရက်စွဲ")
                dgv.Columns.Add("colName", "အမည်")
                dgv.Columns.Add("colQty", "အရေအတွက်")
                dgv.Columns.Add("Gp", cboSaleType.Text)
                dgv.Columns.Add("colTotal", "ကျသင့်ငွေ")

                With dgv.Columns
                    .Item("colNo").FillWeight = 6
                    .Item("colDate").FillWeight = 10
                    .Item("colName").FillWeight = 25
                    .Item("colQty").FillWeight = 30
                    .Item("Gp").FillWeight = 15
                    .Item("colTotal").FillWeight = 14
                End With
                dgv.Columns("colNo").AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                dgv.Columns("colNo").Width = 50

                dgv.Columns("colQty").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                dgv.Columns("Gp").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                dgv.Columns("colTotal").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

                dgv.Columns("Gp").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")
                dgv.Columns("colTotal").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")

            Case SaleReportType.ByFocTaxDisPurchase
                dgv.Columns.Add("colNo", "စဉ်")
                dgv.Columns.Add("colDate", "ရက်စွဲ")
                dgv.Columns.Add("colName", "အမည်")
                dgv.Columns.Add("colQty", "အရေအတွက်")
                dgv.Columns.Add("Gp", cboSaleType.Text)
                dgv.Columns.Add("colTotal", "ကျသင့်ငွေ")
                dgv.Columns.Add("colTotalF", "ကျသင့်ငွေ")
                With dgv.Columns
                    .Item("colNo").FillWeight = 6
                    .Item("colDate").FillWeight = 10
                    .Item("colName").FillWeight = 20
                    .Item("colQty").FillWeight = 25
                    .Item("Gp").FillWeight = 15
                    .Item("colTotal").FillWeight = 12
                    .Item("colTotalF").FillWeight = 12
                End With
                dgv.Columns("colNo").AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                dgv.Columns("colNo").Width = 50

                dgv.Columns("colQty").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                dgv.Columns("Gp").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                dgv.Columns("colTotal").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                dgv.Columns("colTotalF").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

                dgv.Columns("Gp").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")
                dgv.Columns("colTotal").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")
                dgv.Columns("colTotalF").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")
                If Std_Currency = "" Then
                    dgv.Columns("colTotal").Visible = False
                End If
            Case SaleReportType.ByVou
                dgv.Columns.Add("colNo", "စဉ်")
                dgv.Columns.Add("colDate", "ရက်စွဲ")
                dgv.Columns.Add("colVou", "ဘောင်ချာ")
                dgv.Columns.Add("colTotal", "ကျသင့်ငွေ")
                dgv.Columns.Add("colCust", "ဝယ်သူအမည်")

                With dgv.Columns
                    .Item("colNo").FillWeight = 6
                    .Item("colDate").FillWeight = 24
                    .Item("colVou").FillWeight = 26
                    .Item("colTotal").FillWeight = 22
                    .Item("colCust").FillWeight = 22
                End With
                dgv.Columns("colNo").AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                dgv.Columns("colNo").Width = 50

                dgv.Columns("colVou").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                dgv.Columns("colTotal").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                dgv.Columns("colTotal").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")

            Case SaleReportType.ByVouPurchase
                dgv.Columns.Add("colNo", "စဉ်")
                dgv.Columns.Add("colDate", "ရက်စွဲ")
                dgv.Columns.Add("colVou", "ဘောင်ချာ")
                dgv.Columns.Add("ColQty", "အရေအတွက်")
                dgv.Columns.Add("colTotal", "ကျသင့်ငွေ")
                dgv.Columns.Add("colTotalF", "ကျသင့်ငွေ")
                dgv.Columns.Add("colCust", "Supplier အမည်")
                '                    If dt.Columns(j).ColumnName <> "SumTotal" And dt.Columns(j).ColumnName <> "SumFTotal" And dt.Columns(j).ColumnName <> "Qty" Then
                'dgv.Columns.Add("SumTotal", " ")
                'dgv.Columns.Add("SumFTotal", " ")
                'dgv.Columns.Add("Qty", " ")
                With dgv.Columns
                    .Item("colNo").FillWeight = 6
                    .Item("colDate").FillWeight = 19
                    .Item("colVou").FillWeight = 20
                    .Item("ColQty").FillWeight = 13
                    .Item("colTotal").FillWeight = 15
                    .Item("colTotalF").FillWeight = 15
                    .Item("colCust").FillWeight = 13
                    '.Item("SumTotal").FillWeight = 1
                    '.Item("SumFTotal").FillWeight = 1
                    '.Item("Qty").FillWeight = 1
                End With
                dgv.Columns("colNo").AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                dgv.Columns("colNo").Width = 50

                dgv.Columns("ColQty").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                dgv.Columns("colVou").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                dgv.Columns("colTotal").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                dgv.Columns("colTotalF").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

                dgv.Columns("colTotal").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")
                dgv.Columns("colTotalF").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")

                If Std_Currency = "" Then
                    dgv.Columns("colTotal").Visible = False
                End If
            Case SaleReportType.ByStaffCompair
                dgv.Columns.Add("colNo", "စဉ်")
                dgv.Columns.Add("colStaff", "ဝန်ထမ်းအမည်")
                dgv.Columns.Add("colTotal", "ရောင်းရငွေ")
                dgv.Columns.Add("colSPer", "ရာခိုင်နှုန်း")

                With dgv.Columns
                    .Item("colNo").FillWeight = 10
                    .Item("colStaff").FillWeight = 35
                    .Item("colTotal").FillWeight = 35
                    .Item("colSPer").FillWeight = 20
                End With
                dgv.Columns("colNo").AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                dgv.Columns("colNo").Width = 50

                dgv.Columns("colSPer").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                dgv.Columns("colTotal").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                dgv.Columns("colTotal").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")

            Case SaleReportType.ByStockDis
                dgv.Columns.Add("colNo", "စဉ်")
                dgv.Columns.Add("colBarcode", "Barcode")
                dgv.Columns.Add("colName", "အမည်")
                dgv.Columns.Add("colCatg", "အမျိုးအစား")
                dgv.Columns.Add("colD1", "လက်လီ %")
                dgv.Columns.Add("colD2", "လက်ကား၁ %")
                dgv.Columns.Add("colD3", "လက်ကား၂ %")

                With dgv.Columns
                    .Item("colNo").FillWeight = 6
                    .Item("colBarcode").FillWeight = 12
                    .Item("colName").FillWeight = 28
                    .Item("colCatg").FillWeight = 24
                    .Item("colD1").FillWeight = 10
                    .Item("colD2").FillWeight = 10
                    .Item("colD3").FillWeight = 10
                End With
                dgv.Columns("colNo").AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                dgv.Columns("colNo").Width = 50
                dgv.Columns("colD1").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                dgv.Columns("colD2").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                dgv.Columns("colD3").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

            Case SaleReportType.ByUsgDmg
                dgv.Columns.Add("Row", "စဉ်")
                dgv.Columns.Add("IDate", "IDate")
                dgv.Columns.Add("Barcode", "Barcode")
                dgv.Columns.Add("StockName", "အမည်")
                dgv.Columns.Add("Catg", "Catg")
                dgv.Columns.Add("dQty", "အရေအတွက်")
                dgv.Columns.Add("Price", "ဈေးနှုန်း")
                dgv.Columns.Add("Total", "ကျသင့်ငွေ")
                dgv.Columns.Add("Store", "Store")
                dgv.Columns.Add("Remark", "မှတ်ချက်")
                dgv.Columns.Add("U_Std", "U_Std")
                dgv.Columns.Add("pQty", "pQty")
                dgv.Columns.Add("AID", "AID")
                dgv.Columns.Add("ExpDate", "ExpDate")

                With dgv.Columns
                    .Item("Row").FillWeight = 5
                    .Item("Barcode").FillWeight = 11
                    .Item("StockName").FillWeight = 19
                    .Item("dQty").FillWeight = 19
                    .Item("Price").FillWeight = 11
                    .Item("Total").FillWeight = 11
                    .Item("Remark").FillWeight = 17

                    .Item("IDate").FillWeight = 1
                    .Item("Catg").FillWeight = 1
                    .Item("Store").FillWeight = 1
                    .Item("U_Std").FillWeight = 1
                    .Item("pQty").FillWeight = 1
                    .Item("AID").FillWeight = 1
                    .Item("ExpDate").FillWeight = 1
                End With
                dgv.Columns("Row").AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                dgv.Columns("Row").Width = 50

                dgv.Columns("dQty").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

                dgv.Columns("Price").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                dgv.Columns("Price").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")

                dgv.Columns("Total").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                dgv.Columns("Total").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")

                dgv.Columns("IDate").Visible = False
                dgv.Columns("Catg").Visible = False
                dgv.Columns("Store").Visible = False
                dgv.Columns("U_Std").Visible = False
                dgv.Columns("pQty").Visible = False
                dgv.Columns("AID").Visible = False
                dgv.Columns("ExpDate").Visible = False

            Case SaleReportType.ByStockAdjust
                dgv.Columns.Add("Row", "စဉ်")
                dgv.Columns.Add("IDate", "ရက်စွဲ")
                dgv.Columns.Add("Barcode", "Barcode")
                dgv.Columns.Add("StockName", "အမည်")
                dgv.Columns.Add("oQty", "အရေအတွက်မှ")
                dgv.Columns.Add("eQty", "အရေအတွက်သို့")
                dgv.Columns.Add("Unit", "Unit")
                'OVER(ORDER BY AID ASC) AS Row, CONVERT(VARCHAR(10), IDate, 23) AS IDate,Barcode,StockName,Catg,Store,Unit, oQty, eQty
                With dgv.Columns
                    .Item("Row").FillWeight = 6
                    .Item("IDate").FillWeight = 12
                    .Item("Barcode").FillWeight = 20
                    .Item("StockName").FillWeight = 20
                    .Item("oQty").FillWeight = 12
                    .Item("eQty").FillWeight = 12
                    .Item("Unit").FillWeight = 18
                End With
                dgv.Columns("Row").AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                dgv.Columns("Row").Width = 50

                dgv.Columns("oQty").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                dgv.Columns("eQty").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

            Case SaleReportType.ByIMEI_History
                dgv.Columns.Add("IDate", "ရက်စွဲ")
                dgv.Columns.Add("TranType", "ခေါင်းစဉ်")
                dgv.Columns.Add("InImei", "အဝင်")
                dgv.Columns.Add("OutImei", "အထွက်")
                dgv.Columns.Add("StockImei", "လက်ကျန်")
                With dgv.Columns
                    .Item("IDate").FillWeight = 12
                    .Item("TranType").FillWeight = 28
                    .Item("InImei").FillWeight = 20
                    .Item("OutImei").FillWeight = 20
                    .Item("StockImei").FillWeight = 20
                End With

                dgv.Columns("InImei").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                dgv.Columns("OutImei").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                dgv.Columns("StockImei").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            Case SaleReportType.ByExpired
                '  '   Row, S.SName,Qty,Amt,StockName,UName,ExpDate
                dgv.Columns.Add("Row", "စဉ်")
                dgv.Columns.Add("SName", "Barcode")
                dgv.Columns.Add("StockName", "အမည်")
                dgv.Columns.Add("Qty", "အရေအတွက်")
                dgv.Columns.Add("UName", "Unit")
                dgv.Columns.Add("ExpDate", "သက်တမ်းကုန်ရက်")
                dgv.Columns.Add("ovDate", "Status")
                With dgv.Columns
                    .Item("Row").FillWeight = 6
                    .Item("SName").FillWeight = 16
                    .Item("StockName").FillWeight = 25
                    .Item("Qty").FillWeight = 13
                    .Item("UName").FillWeight = 20
                    .Item("ExpDate").FillWeight = 10
                    .Item("ovDate").FillWeight = 10 '6
                End With
                dgv.Columns("Row").AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                dgv.Columns("Row").Width = 50
                dgv.Columns("Qty").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                dgv.Columns("ovDate").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

            Case SaleReportType.ByTransfer
                '   'Row, Convert(VARCHAR(10), IDate, 23) As IDate, VNo, Barcode, StockName,  dQty As Qty, " +     "Remark
                dgv.Columns.Add("Row", "စဉ်")
                dgv.Columns.Add("IDate", "ရက်စွဲ")
                dgv.Columns.Add("VNo", "ဘောင်ချာ")
                dgv.Columns.Add("Barcode", "Barcode")
                dgv.Columns.Add("StockName", "အမည်")
                dgv.Columns.Add("Qty", "အရေအတွက်")
                dgv.Columns.Add("TrnRemark", "မှတ်ချက်")
                With dgv.Columns
                    .Item("Row").FillWeight = 6
                    .Item("IDate").FillWeight = 12
                    .Item("VNo").FillWeight = 14
                    .Item("Barcode").FillWeight = 12
                    .Item("StockName").FillWeight = 20
                    .Item("Qty").FillWeight = 20
                    .Item("TrnRemark").FillWeight = 16
                End With
                dgv.Columns("Row").AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                dgv.Columns("Row").Width = 50
                dgv.Columns("Qty").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        End Select

    End Sub
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        cboSaleDate.SelectedIndex = 0
    End Sub
    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        Select Case Color.FromArgb(125, 125, 125)
            Case btnSale.BackColor
                If P_Rpt_Sale = 0 Then
                    MsgBox("Not Allowed!")
                    Exit Sub
                End If
                SaleRpt()
            Case btnPurchase.BackColor
                If P_Rpt_Purchase = 0 Then
                    MsgBox("Not Allowed!")
                    Exit Sub
                End If
                PurchaseRpt()
            Case btnStock.BackColor
                If P_Rpt_Remain = 0 Then
                    MsgBox("Not Allowed!")
                    Exit Sub
                End If
                StockRpt()
        End Select
    End Sub
    Private Sub SaleRpt()
        Dgv_Sale.DataSource = Nothing
        Dim Sdt As String = ""
        Dim Edt As String = ""
        Select Case cboSaleDate.Text
            Case "Today"
                Sdt = Today.ToString("yyyy-MM-dd")
                Edt = Today.ToString("yyyy-MM-dd")
            Case "This Week"
                Dim today As Date = Date.Today
                Dim dow As Integer = CInt(today.DayOfWeek)
                Dim offset As Integer = If(dow = 0, -6, (1 - dow))
                Dim startOfWeek As Date = today.AddDays(offset)
                Dim endOfWeek As Date = startOfWeek.AddDays(6)
                Dim firstDayOfMonth As Date = New Date(today.Year, today.Month, 1)
                Dim lastDayOfMonth As Date = firstDayOfMonth.AddMonths(1).AddDays(-1)
                If startOfWeek < firstDayOfMonth Then
                    startOfWeek = firstDayOfMonth
                End If
                If endOfWeek > lastDayOfMonth Then
                    endOfWeek = lastDayOfMonth
                End If
                Sdt = startOfWeek.ToString("yyyy-MM-dd")
                Edt = endOfWeek.ToString("yyyy-MM-dd")
            Case "This Month"
                Dim mth As Date = New Date(Today.Year, Today.Month, 1)
                Sdt = mth.ToString("yyyy-MM-dd")
                Edt = mth.AddMonths(1).AddDays(-1).ToString("yyyy-MM-dd")
            Case "Custom"
                Sdt = txtSaleSDate.Value.ToString("yyyy-MM-dd")
                Edt = txtSaleEDate.Value.ToString("yyyy-MM-dd")
        End Select

        Dim Sq As String = " and S.rKey = '" & RegKey & "'"
        If cboSaleStore.Text <> "All" Then
            Sq = Sq & " and S.Store = N'" & cboSaleStore.Text & "'"
        End If
        Dim p_ As String = "" ' "@VNo"
        Dim v_ As String = ""
        If cboSaleSearch.Text <> "" Then v_ = cboSaleSearch.Text
        lblSaleGpName.Text = "Gross Profit"
        'lblSaleGpName.Visible = True
        'lblSaleGp.Visible = True
        'lblSaleGpKs.Visible = True

        lblSaleGpName.Visible = is_SaleRptInGp
        lblSaleGp.Visible = is_SaleRptInGp
        lblSaleGpKs.Visible = is_SaleRptInGp

        lblSaleRf.Visible = True
        lblSaleRfKs.Visible = True
        lblSaleRfName.Visible = True

        If ChkAllItembydate.Checked Then
            Select Case cboSaleType.Text
                Case "Barcode"
                    p_ = "@Barcode"
                Case "ကုန်ပစ္စည်းအမည်"
                    p_ = "@StockName"
                Case "အမျိုးအစား", "အမျိုးအစားခွဲ", "Brand", "ဝန်ဆောင်ခများ"
                    If cboSaleType.Text = "အမျိုးအစား" Then p_ = "@Catg"
                    If cboSaleType.Text = "အမျိုးအစားခွဲ" Then p_ = "@SubCatg"
                    If cboSaleType.Text = "Brand" Then p_ = "@BrdnName"
                    If cboSaleType.Text = "ဝန်ဆောင်ခများ" Then
                        p_ = "@Catg"
                        v_ = "Services"
                    End If
                Case "Cash Account အလိုက်", "ဝန်ထမ်းတစ်ဦးချင်း", "မြို့နယ်အလိုက်", "တိုင်း/ပြည်နယ်အလိုက်"
                    If cboSaleType.Text = "Cash Account အလိုက်" Then p_ = "@Counter"
                    If cboSaleType.Text = "ဝန်ထမ်းတစ်ဦးချင်း" Then p_ = "@Staff"
                    If cboSaleType.Text = "မြို့နယ်အလိုက်" Then p_ = "@Town"
                    If cboSaleType.Text = "တိုင်း/ပြည်နယ်အလိုက်" Then p_ = "@Division"
                Case "လက်ငင်းရောင်း", "အကြွေးရောင်း", "လက်လီရောင်း", "လက်ကားများ"
                    If cboSaleType.Text = "လက်ငင်းရောင်း" Then
                        p_ = "@isCrdSale"
                        v_ = "0"
                    End If
                    If cboSaleType.Text = "အကြွေးရောင်း" Then
                        p_ = "@isCrdSale"
                        v_ = "1"
                    End If
                    If cboSaleType.Text = "လက်လီရောင်း" Then
                        p_ = "@SaleType"
                        v_ = "လက်လီ"
                    End If
                    If cboSaleType.Text = "လက်ကားများ" Then
                        p_ = "@SaleType"
                        v_ = "လက်ကား ၁"
                    End If
            End Select
            SetupSaleReportGrid(Dgv_Sale, SaleReportType.BySaleItemByItemDate)
            GetByItemByTotal(p_, v_, Sdt, Edt, "sp_RptSaleByItem_by_Date", Dgv_Sale)
            ChkAllItembydate.Checked = False
            Exit Sub
        End If
        Select Case cboSaleType.Text
            'Case "All Item by date"
            '    SetupSaleReportGrid(Dgv_Sale, SaleReportType.BySaleItemByItemDate)
            '    GetByItemByTotal(p_, v_, Sdt, Edt, "sp_RptSaleByItem_by_Date", Dgv_Sale)
            'SaleReportType.BySaleItemByItemDate
            Case "All"
                If RadByItem.Checked Then
                    SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByItem)
                    GetByItemByTotal(p_, v_, Sdt, Edt, "sp_RptSaleByItem", Dgv_Sale)
                Else
                    SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByTotal)
                    GetByItemByTotal(p_, v_, Sdt, Edt, "sp_RptSaleByItem_Total", Dgv_Sale)
                End If
            Case "Barcode", "ကုန်ပစ္စည်းအမည်"
                If v_ = "" Then
                    MsgBox("ရှာဖွေမည့်အချက်အလက်ထည့်ပါ။")
                    Exit Sub
                End If
                If cboSaleType.Text = "ကုန်ပစ္စည်းအမည်" Then
                    p_ = "@StockName"
                Else
                    p_ = "@Barcode"
                End If
                If RadByItem.Checked Then
                    SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByItem)
                    GetByItemByTotal(p_, v_, Sdt, Edt, "sp_RptSaleByItem", Dgv_Sale)
                Else
                    SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByTotal)
                    GetByItemByTotal(p_, v_, Sdt, Edt, "sp_RptSaleByItem_Total", Dgv_Sale)
                End If
            Case "အမျိုးအစား", "အမျိုးအစားခွဲ", "Brand", "ဝန်ဆောင်ခများ"
                If v_ = "" And cboSaleType.Text <> "ဝန်ဆောင်ခများ" Then
                    MsgBox("ရှာဖွေမည့်အချက်အလက်ထည့်ပါ။")
                    Exit Sub
                End If
                If cboSaleType.Text = "အမျိုးအစား" Then p_ = "@Catg"
                If cboSaleType.Text = "အမျိုးအစားခွဲ" Then p_ = "@SubCatg"
                If cboSaleType.Text = "Brand" Then p_ = "@BrdnName"

                If cboSaleType.Text = "ဝန်ဆောင်ခများ" Then
                    p_ = "@Catg"
                    v_ = "Services"
                End If
                If RadByItem.Checked Then
                    SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByCatgItem)
                    GetByItemByTotal(p_, v_, Sdt, Edt, "sp_RptSaleByItemCatg", Dgv_Sale)
                Else
                    SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByCatgItemTotal)
                    GetByItemByTotal(p_, v_, Sdt, Edt, "sp_RptSaleByItemCatg_Total", Dgv_Sale)
                End If

            Case "Cash Account အလိုက်", "ဝန်ထမ်းတစ်ဦးချင်း", "မြို့နယ်အလိုက်", "တိုင်း/ပြည်နယ်အလိုက်"
                If v_ = "" Then
                    MsgBox("ရှာဖွေမည့်အချက်အလက်ထည့်ပါ။")
                    Exit Sub
                End If

                If cboSaleType.Text = "Cash Account အလိုက်" Then p_ = "@Counter"
                If cboSaleType.Text = "ဝန်ထမ်းတစ်ဦးချင်း" Then p_ = "@Staff"
                If cboSaleType.Text = "မြို့နယ်အလိုက်" Then p_ = "@Town"
                If cboSaleType.Text = "တိုင်း/ပြည်နယ်အလိုက်" Then p_ = "@Division"
                If RadByItem.Checked Then
                    SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByItem)
                    Dgv_Sale.Columns("colBarcode").Visible = False
                    GetByItemByTotal(p_, v_, Sdt, Edt, "sp_RptSaleByItem", Dgv_Sale)
                Else
                    SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByTotal)
                    Dgv_Sale.Columns("colBarcode").Visible = False
                    GetByItemByTotal(p_, v_, Sdt, Edt, "sp_RptSaleByItem_Total", Dgv_Sale)
                End If
            Case "လက်ငင်းရောင်း", "အကြွေးရောင်း", "လက်လီရောင်း", "လက်ကားများ"
                If cboSaleType.Text = "လက်ငင်းရောင်း" Then
                    p_ = "@isCrdSale"
                    v_ = "0"
                End If
                If cboSaleType.Text = "အကြွေးရောင်း" Then
                    p_ = "@isCrdSale"
                    v_ = "1"
                End If
                If cboSaleType.Text = "လက်လီရောင်း" Then
                    p_ = "@SaleType"
                    v_ = "လက်လီ"
                End If
                If cboSaleType.Text = "လက်ကားများ" Then
                    p_ = "@SaleType"
                    v_ = "လက်ကား ၁"
                End If
                If RadByItem.Checked Then
                    SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByItem)
                    Dgv_Sale.Columns("colBarcode").Visible = False
                    GetByItemByTotal(p_, v_, Sdt, Edt, "sp_RptSaleByItem", Dgv_Sale)
                Else
                    SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByTotal)
                    Dgv_Sale.Columns("colBarcode").Visible = False
                    GetByItemByTotal(p_, v_, Sdt, Edt, "sp_RptSaleByItem_Total", Dgv_Sale)
                End If

            Case "FOC", "ရောင်းအကောင်းဆုံးကုန်ပစ္စည်း", "အရောင်းထိုင်းကုန်ပစ္စည်း", "အမြတ်အများဆုံးကုန်ပစ္စည်း"
                If RadByItem.Checked Then
                    SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByOther)
                    If cboSaleType.Text = "ရောင်းအကောင်းဆုံးကုန်ပစ္စည်း" Then GetBySaleQtyAndPrice(Sdt, Edt, "sp_RptSaleByPriceUpDown", 1)
                    If cboSaleType.Text = "အရောင်းထိုင်းကုန်ပစ္စည်း" Then GetBySaleQtyAndPrice(Sdt, Edt, "sp_RptSaleByPriceUpDown", 0)
                    If cboSaleType.Text = "အမြတ်အများဆုံးကုန်ပစ္စည်း" Then GetBySaleQtyAndPrice(Sdt, Edt, "sp_RptSaleByPriceUpDown", 2)

                    If cboSaleType.Text = "FOC" Then
                        lblSaleGpName.Visible = False
                        lblSaleGp.Visible = False
                        lblSaleGpKs.Visible = False
                        SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByFocTaxDis) 'colDate
                        Dgv_Sale.Columns("Gp").Visible = False
                        GetBySaleFocTaxDis(Sdt, Edt, "sp_RptSaleBy_FocDisTax", "FOC", 1)
                    End If
                Else
                    SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByOtherTotal)
                    If cboSaleType.Text = "ရောင်းအကောင်းဆုံးကုန်ပစ္စည်း" Then GetBySaleQtyAndPrice(Sdt, Edt, "sp_RptSaleByPriceUpDown_Total", 1)
                    If cboSaleType.Text = "အရောင်းထိုင်းကုန်ပစ္စည်း" Then GetBySaleQtyAndPrice(Sdt, Edt, "sp_RptSaleByPriceUpDown_Total", 0)
                    If cboSaleType.Text = "အမြတ်အများဆုံးကုန်ပစ္စည်း" Then GetBySaleQtyAndPrice(Sdt, Edt, "sp_RptSaleByPriceUpDown_Total", 2)

                    If cboSaleType.Text = "FOC" Then
                        lblSaleGpName.Visible = False
                        lblSaleGp.Visible = False
                        lblSaleGpKs.Visible = False
                        SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByFocTaxDis) 'colDate
                        Dgv_Sale.Columns("Gp").Visible = False
                        Dgv_Sale.Columns("colDate").Visible = False
                        GetBySaleFocTaxDis(Sdt, Edt, "sp_RptSaleBy_FocDisTax", "FOC", 0)
                    End If
                End If

            Case "ဘောင်ချာများ", "Customer အမည်ဖြင့်", "Delivery"
                Dgv_ByVou.DataSource = Nothing
                DgvDetails.DataSource = Nothing
                lblVrNo.Text = ""
                SetupSaleReportGrid(Dgv_ByVou, SaleReportType.ByVou) 'colDate
                If cboSaleType.Text = "Customer အမည်ဖြင့်" And v_ = "" Then
                    MsgBox("ရှာဖွေမည့် Customer ထည့်ပါ။")
                    Exit Sub
                End If

                If cboSaleType.Text = "Delivery" And v_ = "" Then
                    MsgBox("ရှာဖွေမည့် Delivery ထည့်ပါ။")
                    Exit Sub
                End If
                If cboSaleType.Text = "ဘောင်ချာများ" Then
                    p_ = "@VNo"
                ElseIf cboSaleType.Text = "Customer အမည်ဖြင့်" Then
                    p_ = "@CName"
                ElseIf cboSaleType.Text = "Delivery" Then
                    p_ = "@Delivery"
                    Dgv_ByVou.Columns("colCust").HeaderText = "Delivery"
                End If
                GetByItemByTotal(p_, v_, Sdt, Edt, "sp_RptSaleByVou", Dgv_ByVou)
                'sp_RptSaleByVou_ByCategory
            Case "Customer Level"
                Dgv_ByVou.DataSource = Nothing
                DgvDetails.DataSource = Nothing
                lblVrNo.Text = ""
                SetupSaleReportGrid(Dgv_ByVou, SaleReportType.ByVou) 'colDate
                If v_ = "" Then
                    MsgBox("ရှာဖွေမည့် Customer Level ထည့်ပါ။")
                    Exit Sub
                End If
                p_ = "@Category"
                GetByItemByTotal(p_, v_, Sdt, Edt, "sp_RptSaleByVou_ByCategory", Dgv_ByVou)

            Case "ဝန်ထမ်းရောင်းအားနှိုင်းယှဉ်ချက်"
                SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByStaffCompair) 'colDate
                GetByItemByTotal("", "", Sdt, Edt, "sp_RptSaleByStaffCompair", Dgv_Sale)

            Case "Discount များ", "Taxes များ"
                If RadByItem.Checked Then
                    SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByFocTaxDis) 'colDate
                    If cboSaleType.Text = "Discount များ" Then
                        Dgv_Sale.Columns("Gp").HeaderText = "Discount"
                        GetBySaleFocTaxDis(Sdt, Edt, "sp_RptSaleBy_FocDisTax", "Dis", 1)
                        lblSaleGpName.Text = "Total Discount"
                    Else
                        lblSaleGpName.Text = "Total Taxes"
                        Dgv_Sale.Columns("Gp").HeaderText = "Taxes"
                        GetBySaleFocTaxDis(Sdt, Edt, "sp_RptSaleBy_FocDisTax", "Tax", 1)
                    End If
                Else
                    SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByFocTaxDis) 'colDate
                    Dgv_Sale.Columns("colDate").Visible = False
                    If cboSaleType.Text = "Discount များ" Then
                        Dgv_Sale.Columns("Gp").HeaderText = "Total Discount"
                        GetBySaleFocTaxDis(Sdt, Edt, "sp_RptSaleBy_FocDisTax", "Dis", 0)
                        lblSaleGpName.Text = "Total Discount"
                    Else
                        lblSaleGpName.Text = "Total Taxes"
                        Dgv_Sale.Columns("Gp").HeaderText = "Total Tax"
                        GetBySaleFocTaxDis(Sdt, Edt, "sp_RptSaleBy_FocDisTax", "Tax", 0)
                    End If
                End If
                lblSaleGpName.Visible = True
                lblSaleGp.Visible = True
                lblSaleGpKs.Visible = True

                lblSaleRf.Visible = False
                lblSaleRfKs.Visible = False
                lblSaleRfName.Visible = False
            Case "အရောင်းငွေပြန်အမ်း"
                If P_Rpt_Refund = 0 Then
                    MsgBox("Not Allowed!")
                    Exit Sub
                End If

                lblSaleGpName.Visible = False
                lblSaleGp.Visible = False
                lblSaleGpKs.Visible = False

                lblSaleRf.Visible = False
                lblSaleRfKs.Visible = False
                lblSaleRfName.Visible = False
                SetupSaleReportGrid(Dgv_Sale, SaleReportType.BySaleRefund)
                Dgv_Sale.Columns("colTotalF").Visible = False
                GetByItemByTotal("", "", Sdt, Edt, "sp_RptSaleByRefund", Dgv_Sale)
                '                'BySaleRefund  colNo,colDate,colName,colQty,colTotal,colRemark ,colVou ,colCust
                'cboDoType.Items.Add("Delivery")
        End Select
    End Sub
    Private Sub PurchaseRpt()
        Dgv_Sale.DataSource = Nothing
        Dim Sdt As String = ""
        Dim Edt As String = ""
        Select Case cboSaleDate.Text
            Case "Today"
                Sdt = Today.ToString("yyyy-MM-dd")
                Edt = Today.ToString("yyyy-MM-dd")
            Case "This Week"
                Dim today As Date = Date.Today
                Dim dow As Integer = CInt(today.DayOfWeek)
                Dim offset As Integer = If(dow = 0, -6, (1 - dow))
                Dim startOfWeek As Date = today.AddDays(offset)
                Dim endOfWeek As Date = startOfWeek.AddDays(6)
                Dim firstDayOfMonth As Date = New Date(today.Year, today.Month, 1)
                Dim lastDayOfMonth As Date = firstDayOfMonth.AddMonths(1).AddDays(-1)
                If startOfWeek < firstDayOfMonth Then
                    startOfWeek = firstDayOfMonth
                End If
                If endOfWeek > lastDayOfMonth Then
                    endOfWeek = lastDayOfMonth
                End If
                Sdt = startOfWeek.ToString("yyyy-MM-dd")
                Edt = endOfWeek.ToString("yyyy-MM-dd")
            Case "This Month"
                Dim mth As Date = New Date(Today.Year, Today.Month, 1)
                Sdt = mth.ToString("yyyy-MM-dd")
                Edt = mth.AddMonths(1).AddDays(-1).ToString("yyyy-MM-dd")
            Case "Custom"
                Sdt = txtSaleSDate.Value.ToString("yyyy-MM-dd")
                Edt = txtSaleEDate.Value.ToString("yyyy-MM-dd")
        End Select

        Dim Sq As String = " and S.rKey = '" & RegKey & "'"
        If cboSaleStore.Text <> "All" Then
            Sq = Sq & " and S.Store = N'" & cboSaleStore.Text & "'"
        End If
        Dim p_ As String = ""
        Dim v_ As String = ""
        If cboSaleSearch.Text <> "" Then v_ = cboSaleSearch.Text

        lblSaleGpName.Text = "Qty"
        lblSaleGpName.Visible = True
        lblSaleGp.Visible = True
        lblSaleGpKs.Visible = True

        If Std_Currency <> "" Then
            lblSaleQtyName.Text = "Total"
            lblSaleQtyName.Visible = True
            lblSaleQty.Visible = True
            lblSaleQtyPcs.Visible = True
            lblSaleQtyPcs.Text = Std_Currency
        End If
        'lblSaleQtyName.Visible = True
        Select Case cboSaleType.Text
            Case "All"
                SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByItemPurchase)
                If RadByItem.Checked Then
                    GetByPurchaseItem(p_, v_, Sdt, Edt, "sp_RptPurchaseByItem", Dgv_Sale, 1)
                Else
                    Dgv_Sale.Columns("colDate").Visible = False
                    GetByPurchaseItem(p_, v_, Sdt, Edt, "sp_RptPurchaseByItem", Dgv_Sale, 0)
                End If

            Case "Barcode", "ကုန်ပစ္စည်းအမည်", "စာရင်းဖွင့်ကုန်ပစ္စည်း", "Consign ကုန်ပစ္စည်း"
                If cboSaleType.Text = "Barcode" Or cboSaleType.Text = "ကုန်ပစ္စည်းအမည်" Then
                    If v_ = "" Then
                        MsgBox("ရှာဖွေမည့်အချက်အလက်ထည့်ပါ။")
                        Exit Sub
                    End If

                End If
                If cboSaleType.Text = "စာရင်းဖွင့်ကုန်ပစ္စည်း" Then
                    p_ = "@isOpening"
                    v_ = "1"
                End If
                If cboSaleType.Text = "Consign ကုန်ပစ္စည်း" Then
                    p_ = "@isConsig"
                    v_ = "1"
                End If

                If cboSaleType.Text = "ကုန်ပစ္စည်းအမည်" Then p_ = "@StockName"
                If cboSaleType.Text = "Barcode" Then p_ = "@Barcode"

                SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByItemPurchase)
                If RadByItem.Checked Then
                    GetByPurchaseItem(p_, v_, Sdt, Edt, "sp_RptPurchaseByItem", Dgv_Sale, 1)
                Else
                    Dgv_Sale.Columns("colDate").Visible = False
                    GetByPurchaseItem(p_, v_, Sdt, Edt, "sp_RptPurchaseByItem", Dgv_Sale, 0)
                End If

            Case "အမျိုးအစား", "အမျိုးအစားခွဲ", "Brand"
                If v_ = "" Then
                    MsgBox("ရှာဖွေမည့်အချက်အလက်ထည့်ပါ။")
                    Exit Sub
                End If
                If cboSaleType.Text = "အမျိုးအစား" Then p_ = "@Catg"
                If cboSaleType.Text = "အမျိုးအစားခွဲ" Then p_ = "@SubCatg"
                If cboSaleType.Text = "Brand" Then p_ = "@BrdnName"
                SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByCatgItemPurchase)
                If RadByItem.Checked Then
                    GetByPurchaseItem(p_, v_, Sdt, Edt, "sp_RptPurchseByCatg", Dgv_Sale, 1)
                Else
                    Dgv_Sale.Columns("colDate").Visible = False
                    GetByPurchaseItem(p_, v_, Sdt, Edt, "sp_RptPurchseByCatg", Dgv_Sale, 0)
                End If

            Case "Cash Account အလိုက်"
                If v_ = "" Then
                    MsgBox("ရှာဖွေမည့်အချက်အလက်ထည့်ပါ။")
                    Exit Sub
                End If

                If cboSaleType.Text = "Cash Account အလိုက်" Then p_ = "@CashAccount"
                If RadByItem.Checked Then
                    SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByItemPurchase)
                    Dgv_Sale.Columns("colBarcode").Visible = False
                    GetByPurchaseItem(p_, v_, Sdt, Edt, "sp_RptPurchaseByItem", Dgv_Sale, 1)
                Else
                    SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByItemPurchase)
                    Dgv_Sale.Columns("colBarcode").Visible = False
                    Dgv_Sale.Columns("colDate").Visible = False
                    GetByPurchaseItem(p_, v_, Sdt, Edt, "sp_RptPurchaseByItem", Dgv_Sale, 0)
                End If

            Case "အကြွေးအဝယ်", "လက်ငင်းအဝယ်"
                If cboSaleType.Text = "လက်ငင်းအဝယ်" Then
                    p_ = "@isCrdPurchase"
                    v_ = "0"
                End If
                If cboSaleType.Text = "အကြွေးအဝယ်" Then
                    p_ = "@isCrdPurchase"
                    v_ = "1"
                End If

                If RadByItem.Checked Then
                    SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByItemPurchase)
                    Dgv_Sale.Columns("colBarcode").Visible = False
                    GetByPurchaseItem(p_, v_, Sdt, Edt, "sp_RptPurchaseByItem", Dgv_Sale, 1)
                Else
                    SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByItemPurchase)
                    Dgv_Sale.Columns("colBarcode").Visible = False
                    Dgv_Sale.Columns("colDate").Visible = False
                    GetByPurchaseItem(p_, v_, Sdt, Edt, "sp_RptPurchaseByItem", Dgv_Sale, 0)
                End If
            Case "ဘောင်ချာများ", "Supplier တစ်ဦးချင်း"
                Dgv_ByVou.DataSource = Nothing
                DgvDetails.DataSource = Nothing
                lblVrNo.Text = ""
                If cboSaleType.Text = "Supplier တစ်ဦးချင်း" And v_ = "" Then
                    MsgBox("ရှာဖွေမည့်အချက်အလက်ထည့်ပါ။")
                    Exit Sub
                End If
                If cboSaleType.Text = "ဘောင်ချာများ" Then
                    p_ = "@VNo"
                Else
                    p_ = "@SName"
                End If
                SetupSaleReportGrid(Dgv_ByVou, SaleReportType.ByVouPurchase) 'colDate
                GetByPurchaseItem(p_, v_, Sdt, Edt, "sp_RptPurchaseByVou", Dgv_ByVou, 1)

            Case "Discount များ", "FOC"
                'FOC အဝယ်မှာက ဝယ်ဈေး
                SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByFocTaxDisPurchase) 'colDate
                If cboSaleType.Text = "FOC" Then
                    Dgv_Sale.Columns("Gp").Visible = False
                    If RadByItem.Checked Then
                        Dgv_Sale.Columns("colDate").Visible = True
                        GetByPurchaseFocDis(Sdt, Edt, "sp_RptPurchaseBy_FocDis", "FOC", 1)
                    Else
                        Dgv_Sale.Columns("colDate").Visible = False
                        GetByPurchaseFocDis(Sdt, Edt, "sp_RptPurchaseBy_FocDis", "FOC", 0)
                    End If
                Else
                    Dgv_Sale.Columns("Gp").HeaderText = "Discount"
                    If RadByItem.Checked Then
                        Dgv_Sale.Columns("colDate").Visible = True
                        GetByPurchaseFocDis(Sdt, Edt, "sp_RptPurchaseBy_FocDis", "Dis", 1)
                    Else
                        Dgv_Sale.Columns("colDate").Visible = False
                        GetByPurchaseFocDis(Sdt, Edt, "sp_RptPurchaseBy_FocDis", "Dis", 0)
                    End If
                End If
                'END FOC

            Case "အဝယ်ပြန်ပို့"
                If P_Rpt_Return = 0 Then
                    MsgBox("Not Allowed!")
                    Exit Sub
                End If
                SetupSaleReportGrid(Dgv_Sale, SaleReportType.BySaleRefund)
                GetByPurchaseItem("", "", Sdt, Edt, "sp_RptPurchaseByReturn", Dgv_Sale, 1)

            Case "Gift Set Record"
                'cboSaleType.Items.Add("Gift Set Record")
                RptConv(Sdt, Edt)

                ' "IMEI ရာဇဝင်ကြည့်ရန်"
            Case "ဝယ်ဈေး"
                'ByStockPurchasePrice [sp_RptPurchasePrice] colNo,colDate,colBarcode,colStockName,colPrice,colFPrice
                p_ = "@StkName"
                SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByStockPurchasePrice)
                GetByPurchaseItem(p_, v_, Sdt, Edt, "sp_RptPurchasePrice", Dgv_Sale, 0)
        End Select
    End Sub
    Public Async Sub RptConv(ByVal d1 As String, ByVal d2 As String)
        Try

            Dim Store As String = ""
            If cboSaleStore.Text <> "All" Then Store = cboSaleStore.Text
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("StartDate") = d1
            jsonObject("EndDate") = d2
            jsonObject("Store") = Store
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("Stock/RptConv_2", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            BuildTreeGrid(dt)
            Dgv_Sale.DefaultCellStyle.WrapMode = DataGridViewTriState.True
            Dgv_Sale.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders

            Rpt_Print_Label = cboSaleType.Text
            Rpt_Print_Dgv = Dgv_Sale
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    Private Sub BuildTreeGrid(dt As DataTable)
        Dgv_Sale.Columns.Clear()
        Dgv_Sale.Rows.Clear()
        Dgv_Sale.AllowUserToAddRows = False
        Dgv_Sale.AutoGenerateColumns = False
        ' Define columns
        Dgv_Sale.Columns.Add("Row", "No.")
        Dgv_Sale.Columns.Add("cBarcode", "Barcode")
        Dgv_Sale.Columns.Add("cName", "ပစ္စည်းအမည်")
        Dgv_Sale.Columns.Add("Store", "ဆိုင်/ဆိုင်ခွဲ")
        Dgv_Sale.Columns.Add("Qty", "အရေအတွက်")
        Dgv_Sale.Columns.Add("unit", "Unit")

        With Dgv_Sale.Columns
            .Item("Row").FillWeight = 6
            .Item("cBarcode").FillWeight = 15
            .Item("cName").FillWeight = 25
            .Item("Store").FillWeight = 14
            .Item("Qty").FillWeight = 20
            .Item("unit").FillWeight = 20
        End With
        Dgv_Sale.Columns("Row").AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        Dgv_Sale.Columns("Row").Width = 50
        Dgv_Sale.Columns("unit").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

        Dim groups = dt.AsEnumerable().
    GroupBy(Function(r)
                Dim dtVal As Date
                Dim raw = r("IDate").ToString()
                If Not Date.TryParseExact(raw, {"dd/MM/yyyy", "MM/dd/yyyy", "yyyy-MM-dd"},
                                  Globalization.CultureInfo.InvariantCulture,
                                  Globalization.DateTimeStyles.None, dtVal) Then
                    dtVal = Date.MinValue
                End If
                Return New With {
            Key .cBarcode = If(IsDBNull(r("cBarcode")), "", r("cBarcode").ToString()),
            Key .Date = dtVal
        }
            End Function)

        Dim i As Integer = 1
        For Each grp In groups
            ' Add Header Row
            Dim cQty As Double = 0
            Dim Dr() As DataRow
            Dr = dt.Select("cBarcode = '" & grp.Key.cBarcode & "'")
            Dim CName As String = Dr(0).Item("cName").ToString

            For g As Integer = 0 To Dr.Length - 1
                If Dr(g).Item("cQty") > 0 Then
                    cQty = Dr(g).Item("cQty")
                    Exit For
                End If
            Next

            Dim headerText = $"{grp.Key.cBarcode} ({grp.Key.Date:yyyy-MM-dd})"
            Dim headerIndex = Dgv_Sale.Rows.Add(i, headerText, CName, Dr(0).Item("Store"), cQty, Dr(0).Item("Unit"))
            Dgv_Sale.Rows(headerIndex).DefaultCellStyle.BackColor = Color.LightGray
            Dgv_Sale.Rows(headerIndex).DefaultCellStyle.Font = New Font(Dgv_Sale.Font, FontStyle.Bold)
            i += 1
            For Each r In grp
                Dim indentItem = "    " & r.Field(Of String)("Barcode")
                Dgv_Sale.Rows.Add("", r.Field(Of String)("Barcode"), r.Field(Of String)("SName"), r.Field(Of String)("Store"), r.Field(Of Double)("Qty"), r.Field(Of String)("unit"))
            Next
        Next
    End Sub
    Public Async Sub GetByPurchaseFocDis(ByVal d1 As String, ByVal d2 As String, ByVal sp As String, ByVal type As String, ByVal ByDate As Integer) 'As DataTable
        Try
            Dim Store As String = ""
            If cboSaleStore.Text <> "All" Then Store = cboSaleStore.Text
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("d1") = d1
            jsonObject("d2") = d2
            jsonObject("Store") = Store
            jsonObject("Sp") = sp
            jsonObject("Type") = type
            jsonObject("ByDate") = ByDate
            jsonObject("Std_Currency") = Std_Currency
            jsonObject("Tp") = If(x_VrInPoint, "N2", "N0")
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("RptPro/RptPurchaseFocDis", jsonToSend) 'RptSaleByItem_dt
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                For j As Integer = 0 To dt.Columns.Count - 1
                    If dt.Columns(j).ColumnName <> "SumTotal" And dt.Columns(j).ColumnName <> "SumFTotal" And dt.Columns(j).ColumnName <> "Qty" Then
                        Dgv_Sale.Columns(dt.Columns(j).ColumnName).DataPropertyName = dt.Columns(j).ColumnName
                    End If
                Next
                Dgv_Sale.DataSource = dt
                Dim total As Double = dt.Compute("SUM(SumTotal)", "")
                Dim totalf As Double = dt.Compute("SUM(SumFTotal)", "")
                Dim Gp As Double = dt.Compute("SUM(Gp)", "")

                lblSaleGp.Text = Tp(Gp)
                lblSaleTotal.Text = Tp(total)
                lblSaleQty.Text = Tp(totalf)

                'lblRefundTotal.Text = Tp()
            End If

            Rpt_Print_Label = "အရောင်းစာရင်း (" & cboSaleType.Text & ")"
            Rpt_Print_Dgv = Dgv_Sale
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox(ex.Message)
        End Try
    End Sub
    Public Async Sub GetByPurchaseItem(ByVal para As String, ByVal vlue As String, ByVal d1 As String, ByVal d2 As String, ByVal sp As String, ByVal dgv As DataGridView, ByVal ByDate As Integer) 'As DataTable
        Try
            Dim Store As String = ""
            If cboSaleStore.Text <> "All" Then Store = cboSaleStore.Text
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("d1") = d1
            jsonObject("d2") = d2
            jsonObject("para") = para
            jsonObject("vlue") = vlue
            jsonObject("Store") = Store
            jsonObject("Sp") = sp
            jsonObject("Std_Currency") = Std_Currency
            jsonObject("ByDate") = ByDate
            jsonObject("Tp") = If(x_VrInPoint, "N2", "N0")
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("RptPro/RptPurchaseByItem_dt", jsonToSend) 'RptSaleByItem_dt
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                For j As Integer = 0 To dt.Columns.Count - 1
                    If dt.Columns(j).ColumnName <> "SumTotal" And dt.Columns(j).ColumnName <> "SumFTotal" And dt.Columns(j).ColumnName <> "Qty" Then
                        dgv.Columns(dt.Columns(j).ColumnName).DataPropertyName = dt.Columns(j).ColumnName
                    End If
                Next
                dgv.DataSource = dt
                dgv.ResumeLayout()
                dgv.Refresh()
                'Dgv_ByVou.Visible = True
                Debug.Print("DT Rows = " & dt.Rows.Count)
                Debug.Print("DGV Rows = " & dgv.Rows.Count)
                If sp <> "sp_RptPurchasePrice" Then
                    Dim total As Double = dt.Compute("SUM(SumTotal)", "")
                    Dim totalf As Double = dt.Compute("SUM(SumFTotal)", "")
                    Dim Qty As Double = dt.Compute("SUM(Qty)", "")

                    lblSaleGp.Text = Tp(Qty)
                    lblSaleTotal.Text = Tp(total)
                    lblSaleQty.Text = Tp(totalf)
                    Panel2.Visible = True
                Else
                    Panel2.Visible = False
                    'lblSaleGp.Visible = False
                    'lblSaleTotal.Visible = False
                    'lblSaleQty.Visible = False

                    'lblSaleGpKs.Visible = False
                    'Label3.Visible = False
                End If

            End If
            Rpt_Print_Label = "အရောင်းစာရင်း (" & cboSaleType.Text & ")"
            Rpt_Print_Dgv = dgv
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Async Sub DgvByVou_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvByVou.CellDoubleClick
        lblVrNo.Text = ""
        Try
            Dim cust As String = Dgv_ByVou.Columns.Item("colCust").HeaderText
            Dim vNo As String = Dgv_ByVou.CurrentRow.Cells("colVou").Value.ToString
            lblVrNo.Text = vNo
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("VNo") = vNo
            jsonObject("CSign") = Std_Currency
            jsonObject("Tp") = If(x_VrInPoint, "N2", "N0")
            If cust = "ဝယ်သူအမည်" Or cust = "Delivery" Then
                jsonObject("cboRptType") = "Customer"
            Else
                jsonObject("cboRptType") = "Supplier"
            End If

            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("RptPro/Get_Report_VrDetails", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            With DgvDetails
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 5
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "Barcode"
                    .Columns(2).DataPropertyName = "StockName"
                    .Columns(3).DataPropertyName = "Qty"
                    .Columns(4).DataPropertyName = "Total"
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                End If
            End With
            Rpt_Print_Label = cboSaleType.Text '& " Vou No. " & vNo
            Rpt_Print_Dgv = DgvByVou
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub
    Public Async Sub GetByItemByTotal(ByVal para As String, ByVal vlue As String, ByVal d1 As String, ByVal d2 As String, ByVal sp As String, ByVal dgv As DataGridView) 'As DataTable
        Try
            Dim Store As String = ""
            If cboSaleStore.Text <> "All" Then Store = cboSaleStore.Text
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("d1") = d1
            jsonObject("d2") = d2
            jsonObject("para") = para
            jsonObject("vlue") = vlue
            jsonObject("Store") = Store
            jsonObject("Sp") = sp
            jsonObject("GpType") = St_GpCalculationType
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("RptPro/RptSaleByItem_dt", jsonToSend) 'RptSaleByItem_dt
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                For j As Integer = 0 To dt.Columns.Count - 1
                    If dt.Columns(j).ColumnName <> "GP" And dt.Columns(j).ColumnName <> "colRefund" Then
                        dgv.Columns(dt.Columns(j).ColumnName).DataPropertyName = dt.Columns(j).ColumnName
                    End If
                Next
                'BySaleRefund  colNo,colDate,colName,colQty,colTotal,colRemark ,colVou ,colCust
                dgv.DataSource = dt
                Dim gp As Double = dt.Compute("SUM(Gp)", "")
                Dim total As Double = dt.Compute("SUM(colTotal)", "")
                Dim RefundTotal As Double = dt.Compute("SUM(colRefund)", "")
                lblSaleRf.Text = Tp(RefundTotal)

                lblSaleGp.Text = Tp(gp)
                lblSaleTotal.Text = Tp(total)

            End If

            Rpt_Print_Label = "အရောင်းစာရင်း (" & cboSaleType.Text & ")"
            Rpt_Print_Dgv = dgv
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox(ex.Message)
        End Try
        dgv.Cursor = Cursors.Arrow
    End Sub
    Public Async Sub GetBySaleQtyAndPrice(ByVal d1 As String, ByVal d2 As String, ByVal sp As String, ByVal type As Integer) 'As DataTable
        Try
            Dim Store As String = ""
            If cboSaleStore.Text <> "All" Then Store = cboSaleStore.Text
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("d1") = d1
            jsonObject("d2") = d2
            jsonObject("Store") = Store
            jsonObject("Sp") = sp
            jsonObject("Tp") = type
            jsonObject("GpType") = St_GpCalculationType
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("RptPro/RptSaleQtyAndPrice", jsonToSend) 'RptSaleByItem_dt
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                For j As Integer = 0 To dt.Columns.Count - 1
                    If dt.Columns(j).ColumnName <> "Gp" And dt.Columns(j).ColumnName <> "colRefund" Then
                        Dgv_Sale.Columns(dt.Columns(j).ColumnName).DataPropertyName = dt.Columns(j).ColumnName
                    End If
                Next

                Dgv_Sale.DataSource = dt
                Dim gp As Double = dt.Compute("SUM(Gp)", "")
                Dim total As Double = dt.Compute("SUM(colTotal)", "")
                Dim RefundTotal As Double = dt.Compute("SUM(colRefund)", "")
                lblSaleRf.Text = Tp(RefundTotal)

                lblSaleGp.Text = Tp(gp)
                lblSaleTotal.Text = Tp(total)
            End If

            Rpt_Print_Label = "အရောင်းစာရင်း (" & cboSaleType.Text & ")"
            Rpt_Print_Dgv = Dgv_Sale
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox(ex.Message)
        End Try
    End Sub
    Public Async Sub GetBySaleFocTaxDis(ByVal d1 As String, ByVal d2 As String, ByVal sp As String, ByVal type As String, ByVal ByDate As Integer) 'As DataTable
        Try
            Dim Store As String = ""
            If cboSaleStore.Text <> "All" Then Store = cboSaleStore.Text
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("d1") = d1
            jsonObject("d2") = d2
            jsonObject("Store") = Store
            jsonObject("Sp") = sp
            jsonObject("Type") = type
            jsonObject("ByDate") = ByDate
            Me.Cursor = Cursors.WaitCursor
            Dim jsonToSend As String = jsonObject.ToString()
            Me.Cursor = Cursors.Arrow
            Dim dt As DataTable
            Dim api As ApiResult = Await PostJsonToApi_DT("RptPro/RptSaleFocTaxDis", jsonToSend) 'RptSaleByItem_dt
            If api.Success Then
                dt = api.Table
            Else
                MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                For j As Integer = 0 To dt.Columns.Count - 1
                    Dgv_Sale.Columns(dt.Columns(j).ColumnName).DataPropertyName = dt.Columns(j).ColumnName
                Next
                Dgv_Sale.DataSource = dt

                Dim gp As Double = dt.Compute("SUM(Gp)", "")
                Dim total As Double = dt.Compute("SUM(colTotal)", "")

                lblSaleGp.Text = Tp(gp)
                lblSaleTotal.Text = Tp(total)
            End If

            Rpt_Print_Label = "အရောင်းစာရင်း (" & cboSaleType.Text & ")"
            Rpt_Print_Dgv = Dgv_Sale
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub cboSaleType_DropDownClosed(sender As Object, e As EventArgs) Handles cboSaleType.DropDownClosed
        If btnStock.BackColor = Color.FromArgb(125, 125, 125) Then
            cboSaleDate.SelectedIndex = 0
            cboSaleDate.Enabled = False
        End If
        Dim qyLite As String = ""
        If cboSaleStore.Text <> "All" Then
            qyLite = " Where Store = '" & cboSaleStore.Text & "'"
        End If
        cboSaleSearch.DataSource = Nothing
        Dgv_Sale.Visible = True
        pnlByVou.Visible = False
        Select Case cboSaleType.Text
            Case "Barcode", "IMEI အဝင်အထွက်မှတ်တမ်း"
                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select Barcode From TblStock " & qyLite & " Group By Barcode", con_off)
                da.Fill(ds, "A")
                Dim R As DataRow = ds.Tables("A").NewRow
                R("Barcode") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                cboSaleSearch.DataSource = ds.Tables("A")
                cboSaleSearch.DisplayMember = "Barcode"

            Case "ကုန်ပစ္စည်းအမည်", "ပျက်စီးစာရင်း", "ဆိုင်သုံးစာရင်း", "အရေအတွက်ညှိမှတ်တမ်း", "ကုန်လက်ကျန်တန်ဘိုး", "ဝယ်ဈေး"
                If cboSaleType.Text = "ပျက်စီးစာရင်း" Or cboSaleType.Text = "ဆိုင်သုံးစာရင်း" Or cboSaleType.Text = "အရေအတွက်ညှိမှတ်တမ်း" Then
                    cboSaleDate.Enabled = True
                End If

                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select StockName From TblStock " & qyLite & " Group By StockName", con_off)
                da.Fill(ds, "A")
                Dim R As DataRow = ds.Tables("A").NewRow
                R("StockName") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                cboSaleSearch.DataSource = ds.Tables("A")
                cboSaleSearch.DisplayMember = "StockName"

            Case "အမျိုးအစား"
                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select Catg From TblCatg Group By Catg", con_off)
                da.Fill(ds, "A")
                Dim R As DataRow = ds.Tables("A").NewRow
                R("Catg") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                cboSaleSearch.DataSource = ds.Tables("A")
                cboSaleSearch.DisplayMember = "Catg"

            Case "Delivery"
                Dim bTable As DataTable = Get_DeliOff()
                Dim Rd As DataRow = bTable.NewRow
                Rd("DName") = ""
                bTable.Rows.InsertAt(Rd, 0)
                cboSaleSearch.DataSource = bTable
                cboSaleSearch.DisplayMember = "DName"
                Dgv_Sale.Visible = False
                pnlByVou.Visible = True

            Case "အမျိုးအစားခွဲ"
                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select SubCatg From TblCatg Group By SubCatg", con_off)
                da.Fill(ds, "A")
                Dim R As DataRow = ds.Tables("A").NewRow
                R("SubCatg") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                cboSaleSearch.DataSource = ds.Tables("A")
                cboSaleSearch.DisplayMember = "SubCatg"

            Case "Brand"
                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select BrdnName From TblBrdnName", con_off)
                da.Fill(ds, "A")
                Dim R As DataRow = ds.Tables("A").NewRow
                R("BrdnName") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                cboSaleSearch.DataSource = ds.Tables("A")
                cboSaleSearch.DisplayMember = "BrdnName"

            Case "Customer အမည်ဖြင့်"
                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select CName From TblCProfile", con_off)
                da.Fill(ds, "E")
                Dim R As DataRow = ds.Tables("E").NewRow
                R("CName") = ""
                ds.Tables("E").Rows.InsertAt(R, 0)
                cboSaleSearch.DataSource = ds.Tables("E")
                cboSaleSearch.DisplayMember = "CName"
                Dgv_Sale.Visible = False
                pnlByVou.Visible = True

            Case "Customer Level"

                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select Category From TblCusSupCatg Where Type = 'Cust'", con_off)
                da.Fill(ds, "E")
                Dim R As DataRow = ds.Tables("E").NewRow
                R("Category") = ""
                ds.Tables("E").Rows.InsertAt(R, 0)
                cboSaleSearch.DataSource = ds.Tables("E")
                cboSaleSearch.DisplayMember = "Category"
                Dgv_Sale.Visible = False
                pnlByVou.Visible = True
            Case "Cash Account အလိုက်"
                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select CashAccount From TblCashAccount", con_off)
                da.Fill(ds, "A")
                Dim R As DataRow = ds.Tables("A").NewRow
                R("CashAccount") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                cboSaleSearch.DataSource = ds.Tables("A")
                cboSaleSearch.DisplayMember = "CashAccount"

            Case "ဝန်ထမ်းတစ်ဦးချင်း"
                Dim qry As String = "Select Staff From TblStaff"
                Dim ds As New DataSet
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter(qry, con_off)
                da.Fill(ds, "E")
                Dim R As DataRow = ds.Tables("E").NewRow
                R("Staff") = ""
                ds.Tables("E").Rows.InsertAt(R, 0)
                cboSaleSearch.DataSource = ds.Tables("E")
                cboSaleSearch.DisplayMember = "Staff"

            Case "မြို့နယ်အလိုက်"
                Dim qry As String = "Select  name From tbltownship where dvi_name <> ''"
                Dim ds As New DataSet
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter(qry, con_off)
                da.Fill(ds, "E")
                Dim R As DataRow = ds.Tables("E").NewRow
                R("name") = ""
                ds.Tables("E").Rows.InsertAt(R, 0)
                cboSaleSearch.DataSource = ds.Tables("E")
                cboSaleSearch.DisplayMember = "name"

            Case "တိုင်း/ပြည်နယ်အလိုက်"
                Dim fl As String = Application.StartupPath & "\Division.txt"
                If System.IO.File.Exists(fl) Then
                    Dim lines As String() = File.ReadAllLines(fl)
                    cboSaleSearch.Items.Clear()
                    cboSaleSearch.Items.AddRange(lines)
                End If
            Case "ဘောင်ချာများ"
                Dgv_Sale.Visible = False
                pnlByVou.Visible = True

            Case "အပြောင်းအရွှေ့စာရင်း"
                cboSaleDate.Enabled = True
                Dim dtSt As DataTable = Store_Table.Copy()
                cboSaleSearch.DataSource = dtSt ' Store_Table
                cboSaleSearch.DisplayMember = "Store"

            Case "Supplier တစ်ဦးချင်း"
                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select SName From TblSProfile", con_off)
                da.Fill(ds, "E")
                Dim R As DataRow = ds.Tables("E").NewRow
                R("SName") = ""
                ds.Tables("E").Rows.InsertAt(R, 0)
                cboSaleSearch.DataSource = ds.Tables("E")
                cboSaleSearch.DisplayMember = "SName"
                Dgv_Sale.Visible = False
                pnlByVou.Visible = True
            Case "Expired"
                Dim dt_Exp As DataTable = New DataTable()
                dt_Exp.Rows.Clear()

                dt_Exp.Columns.AddRange(New DataColumn() {
                  New DataColumn("Title", GetType(String))
                   })
                dt_Exp.Rows.Add(New Object() {"သက်တမ်းကုန်"})
                dt_Exp.Rows.Add(New Object() {"၇ ရက်"})
                dt_Exp.Rows.Add(New Object() {"၁၅ ရက်"})
                dt_Exp.Rows.Add(New Object() {"၁ လ"})
                dt_Exp.Rows.Add(New Object() {"၂ လ"})
                cboSaleSearch.DataSource = dt_Exp
                cboSaleSearch.DisplayMember = "Title"
        End Select

    End Sub
    Public Sub AddComboSale()
        cboSaleType.Items.Clear()
        cboSaleType.Items.Add("All")
        'cboSaleType.Items.Add("All Item by date")
        cboSaleType.Items.Add("Barcode")
        cboSaleType.Items.Add("ကုန်ပစ္စည်းအမည်")
        cboSaleType.Items.Add("အမျိုးအစား")
        cboSaleType.Items.Add("အမျိုးအစားခွဲ")
        cboSaleType.Items.Add("Brand")
        cboSaleType.Items.Add("ဝန်ဆောင်ခများ")
        cboSaleType.Items.Add("ဘောင်ချာများ")
        cboSaleType.Items.Add("Cash Account အလိုက်")
        cboSaleType.Items.Add("Customer အမည်ဖြင့်")
        cboSaleType.Items.Add("Customer Level")
        cboSaleType.Items.Add("ဝန်ထမ်းတစ်ဦးချင်း")
        cboSaleType.Items.Add("ဝန်ထမ်းရောင်းအားနှိုင်းယှဉ်ချက်")
        cboSaleType.Items.Add("လက်ငင်းရောင်း")
        cboSaleType.Items.Add("အကြွေးရောင်း")
        cboSaleType.Items.Add("လက်လီရောင်း")
        cboSaleType.Items.Add("လက်ကားများ")
        cboSaleType.Items.Add("FOC")
        cboSaleType.Items.Add("Discount များ")
        cboSaleType.Items.Add("Taxes များ")
        cboSaleType.Items.Add("အရောင်းငွေပြန်အမ်း")
        cboSaleType.Items.Add("မြို့နယ်အလိုက်")
        cboSaleType.Items.Add("တိုင်း/ပြည်နယ်အလိုက်")
        cboSaleType.Items.Add("ရောင်းအကောင်းဆုံးကုန်ပစ္စည်း")
        cboSaleType.Items.Add("အရောင်းထိုင်းကုန်ပစ္စည်း")
        cboSaleType.Items.Add("အမြတ်အများဆုံးကုန်ပစ္စည်း")
        If is_Delivery Then cboSaleType.Items.Add("Delivery")
    End Sub
    Public Sub AddComboPurchase()
        cboSaleType.Items.Clear()
        cboSaleType.Items.Add("All")
        cboSaleType.Items.Add("Barcode")
        cboSaleType.Items.Add("ကုန်ပစ္စည်းအမည်")
        cboSaleType.Items.Add("အမျိုးအစား")
        cboSaleType.Items.Add("အမျိုးအစားခွဲ")
        cboSaleType.Items.Add("Brand")
        cboSaleType.Items.Add("ဘောင်ချာများ")
        cboSaleType.Items.Add("Cash Account အလိုက်")
        cboSaleType.Items.Add("Supplier တစ်ဦးချင်း")
        cboSaleType.Items.Add("လက်ငင်းအဝယ်")
        cboSaleType.Items.Add("အကြွေးအဝယ်")
        cboSaleType.Items.Add("FOC")
        cboSaleType.Items.Add("Discount များ")
        cboSaleType.Items.Add("အဝယ်ပြန်ပို့")
        If is_Consigment Then cboSaleType.Items.Add("Consign ကုန်ပစ္စည်း")
        cboSaleType.Items.Add("Gift Set Record")
        cboSaleType.Items.Add("စာရင်းဖွင့်ကုန်ပစ္စည်း")
        cboSaleType.Items.Add("ဝယ်ဈေး")
    End Sub
    Private Sub StockRpt()
        Dgv_Stock.DataSource = Nothing
        Dim Sdt As String = ""
        Dim Edt As String = ""
        Select Case cboSaleDate.Text
            Case "Today"
                Sdt = Today.ToString("yyyy-MM-dd")
                Edt = Today.ToString("yyyy-MM-dd")
            Case "This Week"
                Dim today As Date = Date.Today
                Dim dow As Integer = CInt(today.DayOfWeek)
                Dim offset As Integer = If(dow = 0, -6, (1 - dow))
                Dim startOfWeek As Date = today.AddDays(offset)
                Dim endOfWeek As Date = startOfWeek.AddDays(6)
                Dim firstDayOfMonth As Date = New Date(today.Year, today.Month, 1)
                Dim lastDayOfMonth As Date = firstDayOfMonth.AddMonths(1).AddDays(-1)
                If startOfWeek < firstDayOfMonth Then
                    startOfWeek = firstDayOfMonth
                End If
                If endOfWeek > lastDayOfMonth Then
                    endOfWeek = lastDayOfMonth
                End If
                Sdt = startOfWeek.ToString("yyyy-MM-dd")
                Edt = endOfWeek.ToString("yyyy-MM-dd")
            Case "This Month"
                Dim mth As Date = New Date(Today.Year, Today.Month, 1)
                Sdt = mth.ToString("yyyy-MM-dd")
                Edt = mth.AddMonths(1).AddDays(-1).ToString("yyyy-MM-dd")
            Case "Custom"
                Sdt = txtSaleSDate.Value.ToString("yyyy-MM-dd")
                Edt = txtSaleEDate.Value.ToString("yyyy-MM-dd")
        End Select
        Dim Sq As String = " and S.rKey = '" & RegKey & "'"
        If cboSaleStore.Text <> "All" Then
            Sq = Sq & " and S.Store = N'" & cboSaleStore.Text & "'"
        End If
        Dgv_Sale.DataSource = Nothing
        Dim p_ As String = "" ' "@VNo"
        Dim v_ As String = ""
        If cboSaleSearch.Text <> "" Then v_ = cboSaleSearch.Text
        Select Case cboSaleType.Text
            Case "All"
                SetupSaleReportGrid(Dgv_Stock, SaleReportType.ByStockItem)
                GetByStockItem(p_, v_, "sp_RptStockByItem", Dgv_Stock)

            Case "ကုန်လက်ကျန်တန်ဘိုး"
                'If cboSaleSearch.Text <> "" Then v_ = cboSaleSearch.Text
                SetupSaleReportGrid(Dgv_Stock, SaleReportType.ByStockValue)
                GetByStockItem("", "", "sp_RptStockByRemaingValueByStore", Dgv_Stock)

                'Case SaleReportType.ByStockValue
                'dgv.Columns.Add("colNo", "စဉ်")
            '    dgv.Columns.Add("colStore", "ဆိုင် / ဆိုင်ခွဲ")
            '    dgv.Columns.Add("colTotal", "စုစုပေါင်း")

            Case "Barcode", "ကုန်ပစ္စည်းအမည်", "လက်ကျန်မလို"
                If v_ = "" And cboSaleType.Text <> "လက်ကျန်မလို" Then
                    MsgBox("ရှာဖွေမည့်အချက်အလက်ထည့်ပါ။")
                    Exit Sub
                End If

                If cboSaleType.Text = "ကုန်ပစ္စည်းအမည်" Then p_ = "@StockName"
                If cboSaleType.Text = "Barcode" Then p_ = "@Barcode"

                If cboSaleType.Text = "လက်ကျန်မလို" Then
                    p_ = "@isNoStock"
                    v_ = "1"
                End If

                SetupSaleReportGrid(Dgv_Stock, SaleReportType.ByStockItem)
                Dgv_Stock.Columns("colCatg").Visible = False
                GetByStockItem(p_, v_, "sp_RptStockByItem", Dgv_Stock)

            Case "Consignment ကုန်ပစ္စည်း"
                p_ = "@Consign"
                v_ = "1"
                SetupSaleReportGrid(Dgv_Stock, SaleReportType.ByStockItem)
                Dgv_Stock.Columns("colCatg").Visible = False
                GetByStockItem(p_, v_, "sp_RptStockByItem", Dgv_Stock)

            Case "အမျိုးအစား", "အမျိုးအစားခွဲ", "Brand"
                If v_ = "" Then
                    MsgBox("ရှာဖွေမည့်အချက်အလက်ထည့်ပါ။")
                    Exit Sub
                End If

                If cboSaleType.Text = "အမျိုးအစား" Then p_ = "@Catg"
                If cboSaleType.Text = "အမျိုးအစားခွဲ" Then p_ = "@SubCatg"
                If cboSaleType.Text = "Brand" Then p_ = "@BrdnName"
                SetupSaleReportGrid(Dgv_Stock, SaleReportType.ByStockItem)
                Dgv_Stock.Columns("colCatg").HeaderText = cboSaleType.Text
                '     dgv.Columns.Add("colCatg", "အမျိုးအစား")
                GetByStockItem(p_, v_, "sp_RptStockByItem", Dgv_Stock)

            Case "Discount %"
                'FOC အဝယ်မှာက ဝယ်ဈေး ByStockDis sp_RptStockByDisc
                SetupSaleReportGrid(Dgv_Stock, SaleReportType.ByStockDis) 'colDate
                GetByStockItem("", "", "sp_RptStockByDisc", Dgv_Stock)

            Case "လက်ကျန်အများဆုံး", "လက်ကျန်အနည်းဆုံး", "လက်ကျန်မရှိ", "သတ်မှတ်လက်ကျန်အောက်"
                If cboSaleType.Text = "သတ်မှတ်လက်ကျန်အောက်" Then
                    p_ = "@Reorder"
                    v_ = "1"
                End If
                If cboSaleType.Text = "လက်ကျန်အများဆုံး" Then
                    p_ = "@Odr"
                    v_ = "0"
                End If
                If cboSaleType.Text = "လက်ကျန်အနည်းဆုံး" Then
                    p_ = "@Odr"
                    v_ = "1"
                End If
                If cboSaleType.Text = "လက်ကျန်မရှိ" Then
                    p_ = "@Qty"
                    v_ = "0"
                End If
                SetupSaleReportGrid(Dgv_Stock, SaleReportType.ByStockItem)
                GetByStockItem(p_, v_, "sp_RptStockByItem", Dgv_Stock)

            Case "ပျက်စီးစာရင်း", "ဆိုင်သုံးစာရင်း" 'အမည်ဖြင့်ရှာတာထည့်ပြီး
                p_ = ""
                If cboSaleType.Text = "ပျက်စီးစာရင်း" Then
                    If P_Rpt_Dmg = 0 Then
                        MsgBox("Not Allowed!")
                        Exit Sub
                    End If
                    lblDelItem.Text = "ပျက်စီးစာရင်းအား ဖျက်ရန်"
                    v_ = "2"
                Else
                    If P_Rpt_Used = 0 Then
                        MsgBox("Not Allowed!")
                        Exit Sub
                    End If
                    v_ = "1"
                    lblDelItem.Text = "ဆိုင်သုံးစာရင်း ဖျက်ရန်"
                End If
                SetupSaleReportGrid(Dgv_Stock, SaleReportType.ByUsgDmg)
                'Dgv_Stock.Columns("AID").Visible = False
                'GetDmgOrUsaged(ByVal d1 As String, ByVal d2 As String, ByVal t As Integer, ByVal dgv As DataGridView)
                GetDmgOrUsaged(Sdt, Edt, v_, Dgv_Stock)

            Case "အရေအတွက်ညှိမှတ်တမ်း" 'အမည်ဖြင့်ရှာတာထည့်ပြီး
                '"ပျက်စီးစာရင်း", "ဆိုင်သုံးစာရင်း", "အရေအတွက်ညှိမှတ်တမ်း"
                SetupSaleReportGrid(Dgv_Stock, SaleReportType.ByStockAdjust)
                GetByStockAdjust(Sdt, Edt, Dgv_Stock)

            Case "IMEI အဝင်အထွက်မှတ်တမ်း"
                If v_ = "" Then
                    MsgBox("ရှာဖွေမည့် Barcode ထည့်ပါ။")
                    Exit Sub
                End If
                Dim Store As String = ""
                If cboSaleStore.Text <> "All" Then Store = cboSaleStore.Text

                If Store = "" Then
                    MsgBox("ရှာဖွေမည့် ဆိုင် ထည့်ပါ။")
                    Exit Sub
                End If
                SetupSaleReportGrid(Dgv_Stock, SaleReportType.ByIMEI_History)
                IMEI_History(v_, Store, Dgv_Stock)

            Case "Expired"
                If P_Rpt_ExpStk = 0 Then
                    MsgBox("Not Allowed!")
                    Exit Sub
                End If

                SetupSaleReportGrid(Dgv_Stock, SaleReportType.ByExpired)
                ReportExpired(Dgv_Stock) 'မတိုင်ခင်ရက် ထည့်ထား
            Case "အပြောင်းအရွှေ့စာရင်း"
                If P_Rpt_Tran = 0 Then
                    MsgBox("Not Allowed!")
                    Exit Sub
                End If
                SetupSaleReportGrid(Dgv_Stock, SaleReportType.ByTransfer)
                getTranser(Sdt, Edt, Dgv_Stock)
                'Case "ကုန်လက်ကျန်တန်ဘိုး"
                '    p_ = "@StkName"
                '    SetupSaleReportGrid(Dgv_Stock, SaleReportType.ByStockByRemainingValue)
                '    GetByStockItem(p_, v_, "sp_RptStockByRemaingValue", Dgv_Stock)

        End Select
    End Sub
    Public Sub AddComboStock()
        cboSaleType.Items.Clear()
        cboSaleType.Items.Add("All")
        cboSaleType.Items.Add("Barcode")
        cboSaleType.Items.Add("ကုန်ပစ္စည်းအမည်")
        cboSaleType.Items.Add("အမျိုးအစား")
        cboSaleType.Items.Add("အမျိုးအစားခွဲ")
        cboSaleType.Items.Add("Brand")
        cboSaleType.Items.Add("လက်ကျန်မလို")
        cboSaleType.Items.Add("Discount %")
        If is_ExpiredUsed Then cboSaleType.Items.Add("Expired")
        cboSaleType.Items.Add("လက်ကျန်အများဆုံး")
        cboSaleType.Items.Add("လက်ကျန်အနည်းဆုံး")
        cboSaleType.Items.Add("လက်ကျန်မရှိ")
        cboSaleType.Items.Add("သတ်မှတ်လက်ကျန်အောက်")
        cboSaleType.Items.Add("အပြောင်းအရွှေ့စာရင်း")
        cboSaleType.Items.Add("ပျက်စီးစာရင်း")
        cboSaleType.Items.Add("ဆိုင်သုံးစာရင်း")
        cboSaleType.Items.Add("အရေအတွက်ညှိမှတ်တမ်း")
        cboSaleType.Items.Add("ကုန်လက်ကျန်တန်ဘိုး")
        If is_ImeiUsed Then cboSaleType.Items.Add("IMEI အဝင်အထွက်မှတ်တမ်း")
        If is_Consigment Then cboSaleType.Items.Add("Consignment ကုန်ပစ္စည်း")
        'cboSaleType.Items.Add("ကုန်လက်ကျန်တန်ဘိုး")
    End Sub
    Public Async Sub ReportExpired(ByVal dgv As DataGridView)
        Try

            Dim Store As String = ""
            If cboSaleStore.Text <> "All" Then Store = cboSaleStore.Text
            Dim val As String = ""
            Dim bDay As String = (cboSaleSearch.Text)
            If bDay = "" Then
                MsgBox("ရှာဖွေမည့်ပုံစံ ထည့်ပါ") 'သက်တမ်းကုန်ရန်
                Exit Sub
            End If
            'If bDay > 0 Then
            '    Dim chkDt As Date = Today.AddDays(bDay)
            '    val = chkDt.ToString("yyyy-MM-dd")
            'End If
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            'jsonObject("cboSearch") = val
            jsonObject("cboStore") = Store
            jsonObject("Peroid") = bDay
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("RptPro/ReportExpired_dt_2", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                For j As Integer = 0 To dt.Columns.Count - 1
                    dgv.Columns(dt.Columns(j).ColumnName).DataPropertyName = dt.Columns(j).ColumnName
                Next
                dgv.DataSource = dt

                For i As Integer = 0 To dgv.Rows.Count - 1
                    If dgv.Rows(i).Cells(6).Value >= 0 Then
                        dgv.Rows(i).Cells(6).Style.BackColor = Color.Red
                        dgv.Rows(i).Cells(6).Style.ForeColor = Color.White
                        dgv.Rows(i).Cells(6).Value = dgv.Rows(i).Cells(6).Value.ToString & " days over"
                    Else
                        dgv.Rows(i).Cells(6).Value = CStr(-1 * dgv.Rows(i).Cells(6).Value) & " days left"
                    End If
                Next
            End If

            Rpt_Print_Label = cboSaleType.Text
            Rpt_Print_Dgv = dgv

        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox(ex.Message)
        End Try

    End Sub
    Private Async Sub getTranser(ByVal d1 As String, ByVal d2 As String, ByVal dgv As DataGridView)
        Me.Cursor = Cursors.WaitCursor
        If cboSaleStore.Text = "All" Then
            MsgBox("ရွေးချယ်ပါ ဆိုင်မှ")
            Exit Sub
        End If
        If cboSaleSearch.Text = "" Then
            MsgBox("ရွေးချယ်ပါ ဆိုင်သို့")
            Exit Sub
        End If
        'Row, Convert(VARCHAR(10), IDate, 23) As IDate, VNo, Barcode, StockName, Catg, dQty As Qty, " +     "Remark
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("cboStore") = cboSaleStore.Text
            jsonObject("ToStore") = cboSaleSearch.Text
            jsonObject("d1") = d1
            jsonObject("d2") = d2

            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("RptPro/getTranser_2", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                For j As Integer = 0 To dt.Columns.Count - 1
                    dgv.Columns(dt.Columns(j).ColumnName).DataPropertyName = dt.Columns(j).ColumnName
                Next
                dgv.DataSource = dt
            End If

            Rpt_Print_Label = cboSaleType.Text
            Rpt_Print_Dgv = dgv
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox(ex.Message)
        End Try
    End Sub
    Public Async Sub IMEI_History(ByVal bcode As String, ByVal store As String, ByVal dgv As DataGridView)
        Me.Cursor = Cursors.WaitCursor
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("Store") = store
            jsonObject("Barcode") = bcode
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("RptPro/IMEI_History_2", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                For j As Integer = 0 To dt.Columns.Count - 1
                    dgv.Columns(dt.Columns(j).ColumnName).DataPropertyName = dt.Columns(j).ColumnName
                Next
                Dim dv As New DataView(dt)
                dv.Sort = "IDate  DESC"
                Dim sortedDt As DataTable = dv.ToTable()
                dgv.DataSource = dt
            End If
            Rpt_Print_Label = cboSaleType.Text
            Rpt_Print_Dgv = dgv

        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("Error: " & ex.Message)
        End Try

    End Sub
    Public Async Sub GetByStockAdjust(ByVal d1 As String, ByVal d2 As String, ByVal dgv As DataGridView)
        Try
            Me.Cursor = Cursors.WaitCursor
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("dts") = d1
            jsonObject("dte") = d2
            jsonObject("vlue") = cboSaleSearch.Text
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("RptPro/RptStockAdjust_dt", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                For j As Integer = 0 To dt.Columns.Count - 1
                    If dt.Columns(j).ColumnName <> "Store" And dt.Columns(j).ColumnName <> "Catg" Then
                        'OVER(ORDER BY AID ASC) AS Row, CONVERT(VARCHAR(10), IDate, 23) AS IDate,Barcode,StockName,Catg,Store,Unit, oQty, eQty
                        dgv.Columns(dt.Columns(j).ColumnName).DataPropertyName = dt.Columns(j).ColumnName
                    End If
                Next
                dgv.DataSource = dt
            End If
            Rpt_Print_Label = cboSaleType.Text
            Rpt_Print_Dgv = dgv
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub
    Public Async Sub GetByStockItem(ByVal para As String, ByVal vlue As String, ByVal sp As String, ByVal dgv As DataGridView) 'As DataTable
        Try
            Dim Store As String = ""
            If cboSaleStore.Text <> "All" Then Store = cboSaleStore.Text
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("para") = para
            jsonObject("vlue") = vlue
            jsonObject("Store") = Store
            jsonObject("Sp") = sp
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("RptPro/RptStockByItem_dt", jsonToSend) 'RptSaleByItem_dt
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                For j As Integer = 0 To dt.Columns.Count - 1
                    dgv.Columns(dt.Columns(j).ColumnName).DataPropertyName = dt.Columns(j).ColumnName
                Next
                dgv.DataSource = dt
            End If

            Rpt_Print_Label = "ကုန်လက်ကျန် (" & cboSaleType.Text & ")"
            Rpt_Print_Dgv = dgv
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub btnPurchase_Click(sender As Object, e As EventArgs) Handles btnPurchase.Click
        RadByTotal.Visible = True
        RadByItem.Visible = True
        Label4.Visible = True

        BtnRemVal.Visible = False
        UIColor()
        pnlSaleDgv.Visible = True
        Dgv_Stock.Visible = False
        Dgv_Sale.DataSource = Nothing

        btnPurchase.BackColor = Color.FromArgb(125, 125, 125)
        btnPurchase.ForeColor = Color.White

        AddComboPurchase()
        cboSaleType.SelectedIndex = 0

        cboSaleDate.SelectedIndex = 0
        cboSaleDate.Enabled = True

        lblSaleRfName.Text = "Return Total"
        lblSaleRf.Visible = False
        lblSaleRfKs.Visible = False
        lblSaleRfName.Visible = False
    End Sub
    Private Sub btnStock_Click(sender As Object, e As EventArgs) Handles btnStock.Click
        RadByTotal.Visible = False
        RadByItem.Visible = False
        Label4.Visible = False

        BtnRemVal.Visible = True
        UIColor()
        pnlSaleDgv.Visible = False
        Dgv_Stock.Visible = True

        btnStock.BackColor = Color.FromArgb(125, 125, 125)
        btnStock.ForeColor = Color.White

        AddComboStock()
        cboSaleType.SelectedIndex = 0

        cboSaleDate.SelectedIndex = 0
        cboSaleDate.Enabled = False
    End Sub
    Private Sub BtnDel_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        PictureBox2.Visible = False
        lblDelItem.Visible = False
        Dele_Dmg_Usage()
    End Sub
    Private Sub DGVStock_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGVStock.CellDoubleClick
        Try
            Dim std As Double = ChangeNumber(Dgv_Stock.CurrentRow.Cells(10).Value.ToString)
            If std = 1 Or std = 2 Then
                PictureBox2.Visible = True
                lblDelItem.Visible = True
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub Dele_Dmg_Usage()
        Try
            Dim str As String = ""
            Dim std As Double = ChangeNumber(Dgv_Stock.CurrentRow.Cells(10).Value.ToString)
            Select Case std
                Case 1
                    str = "ဆိုင်သုံးစာရင်း"
                Case 2
                    str = "အပျက်စာရင်း"
                Case Else
                    Exit Sub
            End Select
            Dim d2 As Integer = MessageBox.Show(str + " ဖျက်မည်?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim Qty As Double = ChangeNumber(Dgv_Stock.CurrentRow.Cells(11).Value.ToString)
                If Qty > 0 Then
                    Delete_(str)
                Else
                    MsgBox("Invalid Qty!")
                End If
            End If
        Catch ex As Exception

        End Try

    End Sub
    Public Sub Delete_(ByVal Del_Section As String)
        Try
            Dim ExSq As String = ""
            Dim sName As String = Dgv_Stock.CurrentRow.Cells(3).Value
            Dim DefQty As Double = 0
            With Dgv_Stock.CurrentRow
                DefQty = .Cells(11).Value
                Dim K_Bcode As String = .Cells(2).Value
                Dim K_Store As String = .Cells(8).Value
                Dim K_exp As String = .Cells(13).Value
                Dim AID As Integer = .Cells(12).Value
                Dim K_PPrice As Double = .Cells(6).Value
                If DefQty <> 0 Then
                    If K_Bcode <> "" Then
                        Dim jsonObjectnew As New JObject()
                        jsonObjectnew("AID") = AID.ToString
                        jsonObjectnew("K_Bcode") = K_Bcode.ToString
                        jsonObjectnew("LoginStore") = LoginStore
                        jsonObjectnew("K_Store") = K_Store
                        jsonObjectnew("RegKey") = RegKey
                        jsonObjectnew("DefQty") = DefQty.ToString
                        jsonObjectnew("K_PPrice") = K_PPrice.ToString
                        jsonObjectnew("K_exp") = K_exp.ToString
                        jsonObjectnew("LoginUser") = RegAcNo.ToString
                        jsonObjectnew("Del_Section") = Del_Section.ToString
                        jsonObjectnew("is_ExpiredUsed") = is_ExpiredUsed.ToString
                        jsonObjectnew("is_ImeiUsed") = is_ImeiUsed.ToString

                        jsonObjectnew("sName") = sName.ToString 'sTOCKnAME
                        Dim jsonToSendnew As String = jsonObjectnew.ToString()
                        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("RptPro/sp_ReportDeleteUsgDmg", jsonToSendnew)
                        If responseDictnew.ContainsKey("message") Then MsgBox(responseDictnew("message").ToString)
                        Dgv_Stock.Rows.Remove(Dgv_Stock.CurrentRow)
                    End If
                End If
                'End If
                'End If
            End With
        Catch ex As Exception
            'If conn.State = ConnectionState.Open Then conn.Close()
            MsgBox(ex.Message)
        End Try
    End Sub
    Public Async Sub GetByUsgDmg(ByVal d1 As String, ByVal d2 As String, ByVal U_Std As String, ByVal dgv As DataGridView) 'As DataTable
        Try
            Me.Cursor = Cursors.WaitCursor
            Dim Store As String = ""
            If cboSaleStore.Text <> "All" Then Store = cboSaleStore.Text
            Dim jsonObject As New JObject()
            jsonObject("SDate") = d1
            jsonObject("EDate") = d2
            jsonObject("RegKey") = RegKey
            jsonObject("Store") = Store
            jsonObject("U_Std") = U_Std
            jsonObject("GpType") = St_GpCalculationType
            jsonObject("vlue") = cboSaleSearch.Text

            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("RptPro/RptUsgDmg_dt", jsonToSend) 'RptSaleByItem_dt
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                For j As Integer = 0 To dt.Columns.Count - 1
                    dgv.Columns(dt.Columns(j).ColumnName).DataPropertyName = dt.Columns(j).ColumnName
                Next
                dgv.DataSource = dt
            End If

            Rpt_Print_Label = cboSaleType.Text
            Rpt_Print_Dgv = dgv
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Async Sub GetDmgOrUsaged(ByVal d1 As String, ByVal d2 As String, ByVal t As Integer, ByVal dgv As DataGridView)
        Try
            Dim Store As String = ""
            If cboSaleStore.Text <> "All" Then Store = cboSaleStore.Text
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("cboSearch") = cboSaleSearch.Text
            jsonObject("cboStore") = Store
            'jsonObject("cboDoType") = DoType
            jsonObject("d1") = d1
            jsonObject("d2") = d2
            jsonObject("t") = t
            'jsonObject("cboSubCatg") = cboSubCatg.Text
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("RptPro/GetDmgOrUsaged_3", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                For j As Integer = 0 To dt.Columns.Count - 1
                    dgv.Columns(dt.Columns(j).ColumnName).DataPropertyName = dt.Columns(j).ColumnName
                Next
                dgv.DataSource = dt
            End If
            Rpt_Print_Label = cboSaleType.Text
            Rpt_Print_Dgv = Dgv_Stock
        Catch Ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox(Ex.Message)
        End Try
    End Sub

    Private Sub BtnRemVal_Click(sender As Object, e As EventArgs) Handles BtnRemVal.Click
        Dim p_ As String = "@StkName"
        Dim v_ As String = ""
        If cboSaleSearch.Text <> "" Then v_ = cboSaleSearch.Text
        SetupSaleReportGrid(Dgv_Stock, SaleReportType.ByStockByRemainingValueByItem)
        GetByStockItem(p_, v_, "sp_RptStockByRemaingValueByItem", Dgv_Stock)
        'GetByStockItem(p_, v_, "sp_RptStockByRemaingValue", Dgv_Stock)
    End Sub
End Class

