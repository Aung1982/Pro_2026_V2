Imports System.Data.SQLite
Imports System.IO
Imports System.Management
Imports System.Threading
Imports System.Web.UI.WebControls.Expressions
Imports Newtonsoft.Json.Linq
Imports Spire.Pdf.HtmlConverter

Public Class UCPosRpt
    Dim U As UCPosRpt
    'Dim Dgv_Stock As DataGridView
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
            .ColumnHeadersHeight = 60
            .RowTemplate.Height = 50
        End With
    End Sub

    Private Sub UIColor()
        lblSale.ForeColor = Color.FromArgb(188, 188, 188)
        lblSale.Font = Ft14

        lblPurchase.ForeColor = Color.FromArgb(188, 188, 188)
        lblPurchase.Font = Ft14

        lblStock.ForeColor = Color.FromArgb(188, 188, 188)
        lblStock.Font = Ft14
    End Sub
    Public Sub LoadIni()
        UIColor()
        'pnlSaleDgv.Visible = True
        'Dgv_Stock.Visible = False
        lblSale.ForeColor = Color.White
        lblSale.Font = Ft14b
        'AddComboSale()

        'pnlByVou.Visible = False
        lblSaleQtyName.Visible = False
        lblSaleQty.Visible = False
        lblSaleQtyPcs.Visible = False

        PictureBox2.Visible = False
        lblDelItem.Visible = False
        'If is_SaleRptInGp Then
        lblSaleGpName.Visible = is_SaleRptInGp
        lblSaleGp.Visible = is_SaleRptInGp
        lblSaleGpKs.Visible = is_SaleRptInGp
        'End If

        pnlSaleDgv.Visible = True
        pnlByVou.Visible = False
    End Sub

    Private Sub btnSale_Click(sender As Object, e As EventArgs) Handles lblSale.Click
        BtnRemVal.Visible = False
        UIColor()
        'pnlSaleDgv.Visible = True
        'Dgv_Stock.Visible = Fals
        Dgv_Sale.DataSource = Nothing

        lblSale.ForeColor = Color.White
        lblSale.Font = Ft14b

        'AddComboSale()
        lblSaleRfName.Text = "Refund Total"
    End Sub

    Private Sub UCPosRpt_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(DgvSale)
        DesignDGV(DgvByVou)
        DesignDGV(DgvDetails)
        'DesignDGV(DGVStock)

        Dgv_ByVou = Me.DgvByVou
        Dgv_Sale = Me.DgvSale
        'Dgv_Stock = Me.DGVStock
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
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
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
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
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
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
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
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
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
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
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
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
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
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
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
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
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
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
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
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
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
                dgv.Columns.Add("colCatg", "အမျိုးအစား") ' cboSaleType.Text)
                dgv.Columns.Add("colQty", "အရေအတွက်")
                dgv.Columns.Add("colTotal", "ကျသင့်ငွေ")
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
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
                dgv.Columns.Add("colCatg", "အမျိုးအစား") ' cboSaleType.Text)
                dgv.Columns.Add("colQty", "အရေအတွက်")
                dgv.Columns.Add("colTotal", "ကျသင့်ငွေ")
                dgv.Columns.Add("colTotalF", "ကျသင့်ငွေ")
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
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
                dgv.Columns.Add("colCatg", "အမျိုးအစား") 'cboSaleType.Text)
                dgv.Columns.Add("colQty", "အရေအတွက်")
                dgv.Columns.Add("colTotal", "စုစုပေါင်းကျသင့်ငွေ")
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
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
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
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
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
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
                dgv.Columns.Add("Gp", "အမျိုးအစား") 'cboSaleType.Text)
                dgv.Columns.Add("colTotal", "ကျသင့်ငွေ")
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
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
                dgv.Columns.Add("Gp", "အမျိုးအစား") 'cboSaleType.Text)
                dgv.Columns.Add("colTotal", "ကျသင့်ငွေ")
                dgv.Columns.Add("colTotalF", "ကျသင့်ငွေ")
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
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

                Dim imgCol As New DataGridViewImageColumn()
                With imgCol
                    .Name = "Colimg"
                    .HeaderText = "Details"
                    .AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                    .Width = 60
                    '.ImageLayout = DataGridViewImageCellLayout.Zoom
                End With
                dgv.Columns.Add(imgCol)
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                With dgv.Columns
                    .Item("colNo").FillWeight = 6
                    .Item("colDate").FillWeight = 23
                    .Item("colVou").FillWeight = 26
                    .Item("colTotal").FillWeight = 22
                    .Item("colCust").FillWeight = 22
                    '.Item("Colimg").FillWeight = 1
                End With
                dgv.Columns("colNo").AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                dgv.Columns("colNo").Width = 50

                dgv.Columns("colVou").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                dgv.Columns("colTotal").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                dgv.Columns("colTotal").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")

                With dgv.Columns("Colimg")
                    .AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                    .Width = 60
                    .DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                End With
            Case SaleReportType.ByVouPurchase
                dgv.Columns.Add("colNo", "စဉ်")
                dgv.Columns.Add("colDate", "ရက်စွဲ")
                dgv.Columns.Add("colVou", "ဘောင်ချာ")
                dgv.Columns.Add("ColQty", "အရေအတွက်")
                dgv.Columns.Add("colTotal", "ကျသင့်ငွေ")
                dgv.Columns.Add("colTotalF", "ကျသင့်ငွေ")
                dgv.Columns.Add("colCust", "Supplier အမည်")
                Dim imgCol As New DataGridViewImageColumn()
                With imgCol
                    .Name = "Colimg"
                    .HeaderText = "Details"
                    .AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                    .Width = 60
                    '.ImageLayout = DataGridViewImageCellLayout.Zoom
                End With
                dgv.Columns.Add(imgCol)
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                With dgv.Columns
                    .Item("colNo").FillWeight = 6
                    .Item("colDate").FillWeight = 19
                    .Item("colVou").FillWeight = 19
                    .Item("ColQty").FillWeight = 13
                    .Item("colTotal").FillWeight = 15
                    .Item("colTotalF").FillWeight = 15
                    .Item("colCust").FillWeight = 13
                    '.Item("Colimg").FillWeight = 1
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
                With dgv.Columns("Colimg")
                    .AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                    .Width = 60
                    .DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                End With
            Case SaleReportType.ByStaffCompair
                dgv.Columns.Add("colNo", "စဉ်")
                dgv.Columns.Add("colStaff", "ဝန်ထမ်းအမည်")
                dgv.Columns.Add("colTotal", "ရောင်းရငွေ")
                dgv.Columns.Add("colSPer", "ရာခိုင်နှုန်း")
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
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
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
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
                Dim imgCol As New DataGridViewImageColumn()
                With imgCol
                    .Name = "Colimg"
                    .HeaderText = "Delete"
                    .AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                    .Width = 60
                    '.ImageLayout = DataGridViewImageCellLayout.Zoom
                End With
                dgv.Columns.Add(imgCol)
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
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
                With dgv.Columns("Colimg")
                    .AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                    .Width = 60
                    .DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                End With
            Case SaleReportType.ByStockAdjust
                dgv.Columns.Add("Row", "စဉ်")
                dgv.Columns.Add("IDate", "ရက်စွဲ")
                dgv.Columns.Add("Barcode", "Barcode")
                dgv.Columns.Add("StockName", "အမည်")
                dgv.Columns.Add("oQty", "အရေအတွက်မှ")
                dgv.Columns.Add("eQty", "အရေအတွက်သို့")
                dgv.Columns.Add("Unit", "Unit")
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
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
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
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
                dgv.Columns.Add("Row", "စဉ်")
                dgv.Columns.Add("SName", "Barcode")
                dgv.Columns.Add("StockName", "အမည်")
                dgv.Columns.Add("Qty", "အရေအတွက်")
                dgv.Columns.Add("UName", "Unit")
                dgv.Columns.Add("ExpDate", "သက်တမ်းကုန်ရက်")
                dgv.Columns.Add("ovDate", "Status")
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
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
                dgv.Columns.Add("Row", "စဉ်")
                dgv.Columns.Add("IDate", "ရက်စွဲ")
                dgv.Columns.Add("VNo", "ဘောင်ချာ")
                dgv.Columns.Add("Barcode", "Barcode")
                dgv.Columns.Add("StockName", "အမည်")
                dgv.Columns.Add("Qty", "အရေအတွက်")
                dgv.Columns.Add("TrnRemark", "မှတ်ချက်")
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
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

    'Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
    'ByVal Sdt As String, ByVal Edt As String, ByVal Store_Name As String, ByVal SearchType As String, ByVal SearchData As String, ByVal ViewTye As String
    Public Sub FindReport(ByVal d1 As String, ByVal d2 As String, ByVal Store_Name As String, ByVal Search_Type As String, ByVal Search_Data As String, ByVal View_Type As String, ByVal Chk_AllItembydate As Boolean)
        Select Case Color.White
            Case lblSale.ForeColor
                If P_Rpt_Sale = 0 Then
                    MsgBox("Not Allowed!")
                    Exit Sub
                End If
                SaleRpt(d1, d2, Store_Name, Search_Type, Search_Data, View_Type, Chk_AllItembydate)
            Case lblPurchase.ForeColor
                If P_Rpt_Purchase = 0 Then
                    MsgBox("Not Allowed!")
                    Exit Sub
                End If
                PurchaseRpt(d1, d2, Store_Name, Search_Type, Search_Data, View_Type)
            Case lblStock.ForeColor
                If P_Rpt_Remain = 0 Then
                    MsgBox("Not Allowed!")
                    Exit Sub
                End If
                StockRpt(d1, d2, Store_Name, Search_Type, Search_Data, View_Type)
        End Select
    End Sub
    Private Sub SaleRpt(ByVal Sdt As String, ByVal Edt As String, ByVal StoreName As String, ByVal SearchType As String, ByVal SearchData As String, ByVal ViewTye As String, ByVal ChkAllItembydate_ As Boolean)
        Dgv_Sale.DataSource = Nothing
        Dim Sq As String = " and S.rKey = '" & RegKey & "'"
        If StoreName <> "All" Then
            Sq = Sq & " and S.Store = N'" & StoreName & "'"
        End If
        Dim p_ As String = "" ' "@VNo"
        Dim v_ As String = ""
        If SearchData <> "" Then v_ = SearchData
        lblSaleGpName.Text = "Gross Profit"

        lblSaleGpName.Visible = is_SaleRptInGp
        lblSaleGp.Visible = is_SaleRptInGp
        lblSaleGpKs.Visible = is_SaleRptInGp

        lblSaleRf.Visible = True
        lblSaleRfKs.Visible = True
        lblSaleRfName.Visible = True

        If ChkAllItembydate_ Then '  If ChkAllItembydate.Checked Then
            Select Case SearchType
                Case "Barcode"
                    p_ = "@Barcode"
                Case "ကုန်ပစ္စည်းအမည်"
                    p_ = "@StockName"
                Case "အမျိုးအစား", "အမျိုးအစားခွဲ", "Brand", "ဝန်ဆောင်ခများ"
                    If SearchType = "အမျိုးအစား" Then p_ = "@Catg"
                    If SearchType = "အမျိုးအစားခွဲ" Then p_ = "@SubCatg"
                    If SearchType = "Brand" Then p_ = "@BrdnName"
                    If SearchType = "ဝန်ဆောင်ခများ" Then
                        p_ = "@Catg"
                        v_ = "Services"
                    End If
                Case "Cash Account အလိုက်", "ဝန်ထမ်းတစ်ဦးချင်း", "မြို့နယ်အလိုက်", "တိုင်း/ပြည်နယ်အလိုက်"
                    If SearchType = "Cash Account အလိုက်" Then p_ = "@Counter"
                    If SearchType = "ဝန်ထမ်းတစ်ဦးချင်း" Then p_ = "@Staff"
                    If SearchType = "မြို့နယ်အလိုက်" Then p_ = "@Town"
                    If SearchType = "တိုင်း/ပြည်နယ်အလိုက်" Then p_ = "@Division"
                Case "လက်ငင်းရောင်း", "အကြွေးရောင်း", "လက်လီရောင်း", "လက်ကားများ"
                    If SearchType = "လက်ငင်းရောင်း" Then
                        p_ = "@isCrdSale"
                        v_ = "0"
                    End If
                    If SearchType = "အကြွေးရောင်း" Then
                        p_ = "@isCrdSale"
                        v_ = "1"
                    End If
                    If SearchType = "လက်လီရောင်း" Then
                        p_ = "@SaleType"
                        v_ = "လက်လီ"
                    End If
                    If SearchType = "လက်ကားများ" Then
                        p_ = "@SaleType"
                        v_ = "လက်ကား ၁"
                    End If
            End Select
            SetupSaleReportGrid(Dgv_Sale, SaleReportType.BySaleItemByItemDate)
            GetByItemByTotal(p_, v_, Sdt, Edt, "sp_RptSaleByItem_by_Date", Dgv_Sale, StoreName, SearchType)
            'ChkAllItembydate.Checked = False
            Exit Sub
        End If
        Select Case SearchType
            Case "All", ""
                'If RadByItem.Checked Then
                If ViewTye = "RadByItem" Then
                    SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByItem)
                    GetByItemByTotal(p_, v_, Sdt, Edt, "sp_RptSaleByItem", Dgv_Sale, StoreName, SearchType)
                Else
                    SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByTotal)
                    GetByItemByTotal(p_, v_, Sdt, Edt, "sp_RptSaleByItem_Total", Dgv_Sale, StoreName, SearchType)
                End If
            Case "Barcode", "ကုန်ပစ္စည်းအမည်"
                If v_ = "" Then
                    MsgBox("ရှာဖွေမည့်အချက်အလက်ထည့်ပါ။")
                    Exit Sub
                End If
                If SearchType = "ကုန်ပစ္စည်းအမည်" Then
                    p_ = "@StockName"
                Else
                    p_ = "@Barcode"
                End If
                'If RadByItem.Checked Then
                If ViewTye = "RadByItem" Then
                    SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByItem)
                    GetByItemByTotal(p_, v_, Sdt, Edt, "sp_RptSaleByItem", Dgv_Sale, StoreName, SearchType)
                Else
                    SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByTotal)
                    GetByItemByTotal(p_, v_, Sdt, Edt, "sp_RptSaleByItem_Total", Dgv_Sale, StoreName, SearchType)
                End If
            Case "အမျိုးအစား", "အမျိုးအစားခွဲ", "Brand", "ဝန်ဆောင်ခများ"
                If v_ = "" And SearchType <> "ဝန်ဆောင်ခများ" Then
                    MsgBox("ရှာဖွေမည့်အချက်အလက်ထည့်ပါ။")
                    Exit Sub
                End If
                If SearchType = "အမျိုးအစား" Then p_ = "@Catg"
                If SearchType = "အမျိုးအစားခွဲ" Then p_ = "@SubCatg"
                If SearchType = "Brand" Then p_ = "@BrdnName"

                If SearchType = "ဝန်ဆောင်ခများ" Then
                    p_ = "@Catg"
                    v_ = "Services"
                End If
                'If RadByItem.Checked Then
                If ViewTye = "RadByItem" Then
                    SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByCatgItem)
                    GetByItemByTotal(p_, v_, Sdt, Edt, "sp_RptSaleByItemCatg", Dgv_Sale, StoreName, SearchType)
                Else
                    SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByCatgItemTotal)
                    GetByItemByTotal(p_, v_, Sdt, Edt, "sp_RptSaleByItemCatg_Total", Dgv_Sale, StoreName, SearchType)
                End If

            Case "Cash Account အလိုက်", "ဝန်ထမ်းတစ်ဦးချင်း", "မြို့နယ်အလိုက်", "တိုင်း/ပြည်နယ်အလိုက်"
                If v_ = "" Then
                    MsgBox("ရှာဖွေမည့်အချက်အလက်ထည့်ပါ။")
                    Exit Sub
                End If

                If SearchType = "Cash Account အလိုက်" Then p_ = "@Counter"
                If SearchType = "ဝန်ထမ်းတစ်ဦးချင်း" Then p_ = "@Staff"
                If SearchType = "မြို့နယ်အလိုက်" Then p_ = "@Town"
                If SearchType = "တိုင်း/ပြည်နယ်အလိုက်" Then p_ = "@Division"
                'If RadByItem.Checked Then
                If ViewTye = "RadByItem" Then
                    SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByItem)
                    Dgv_Sale.Columns("colBarcode").Visible = False
                    GetByItemByTotal(p_, v_, Sdt, Edt, "sp_RptSaleByItem", Dgv_Sale, StoreName, SearchType)
                Else
                    SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByTotal)
                    Dgv_Sale.Columns("colBarcode").Visible = False
                    GetByItemByTotal(p_, v_, Sdt, Edt, "sp_RptSaleByItem_Total", Dgv_Sale, StoreName, SearchType)
                End If
            Case "လက်ငင်းရောင်း", "အကြွေးရောင်း", "လက်လီရောင်း", "လက်ကားများ"
                If SearchType = "လက်ငင်းရောင်း" Then
                    p_ = "@isCrdSale"
                    v_ = "0"
                End If
                If SearchType = "အကြွေးရောင်း" Then
                    p_ = "@isCrdSale"
                    v_ = "1"
                End If
                If SearchType = "လက်လီရောင်း" Then
                    p_ = "@SaleType"
                    v_ = "လက်လီ"
                End If
                If SearchType = "လက်ကားများ" Then
                    p_ = "@SaleType"
                    v_ = "လက်ကား ၁"
                End If
                'If RadByItem.Checked Then
                If ViewTye = "RadByItem" Then
                    SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByItem)
                    Dgv_Sale.Columns("colBarcode").Visible = False
                    GetByItemByTotal(p_, v_, Sdt, Edt, "sp_RptSaleByItem", Dgv_Sale, StoreName, SearchType)
                Else
                    SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByTotal)
                    Dgv_Sale.Columns("colBarcode").Visible = False
                    GetByItemByTotal(p_, v_, Sdt, Edt, "sp_RptSaleByItem_Total", Dgv_Sale, StoreName, SearchType)
                End If

            Case "FOC", "ရောင်းအကောင်းဆုံးကုန်ပစ္စည်း", "အရောင်းထိုင်းကုန်ပစ္စည်း", "အမြတ်အများဆုံးကုန်ပစ္စည်း"
                'If RadByItem.Checked Then
                If ViewTye = "RadByItem" Then
                    SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByOther)
                    If SearchType = "ရောင်းအကောင်းဆုံးကုန်ပစ္စည်း" Then GetBySaleQtyAndPrice(Sdt, Edt, "sp_RptSaleByPriceUpDown", 1, StoreName, SearchType)
                    If SearchType = "အရောင်းထိုင်းကုန်ပစ္စည်း" Then GetBySaleQtyAndPrice(Sdt, Edt, "sp_RptSaleByPriceUpDown", 0, StoreName, SearchType)
                    If SearchType = "အမြတ်အများဆုံးကုန်ပစ္စည်း" Then GetBySaleQtyAndPrice(Sdt, Edt, "sp_RptSaleByPriceUpDown", 2, StoreName, SearchType)

                    If SearchType = "FOC" Then
                        lblSaleGpName.Visible = False
                        lblSaleGp.Visible = False
                        lblSaleGpKs.Visible = False
                        SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByFocTaxDis) 'colDate
                        Dgv_Sale.Columns("Gp").Visible = False
                        GetBySaleFocTaxDis(Sdt, Edt, "sp_RptSaleBy_FocDisTax", "FOC", 1, StoreName, SearchType)
                    End If
                Else
                    SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByOtherTotal)
                    If SearchType = "ရောင်းအကောင်းဆုံးကုန်ပစ္စည်း" Then GetBySaleQtyAndPrice(Sdt, Edt, "sp_RptSaleByPriceUpDown_Total", 1, StoreName, SearchType)
                    If SearchType = "အရောင်းထိုင်းကုန်ပစ္စည်း" Then GetBySaleQtyAndPrice(Sdt, Edt, "sp_RptSaleByPriceUpDown_Total", 0, StoreName, SearchType)
                    If SearchType = "အမြတ်အများဆုံးကုန်ပစ္စည်း" Then GetBySaleQtyAndPrice(Sdt, Edt, "sp_RptSaleByPriceUpDown_Total", 2, StoreName, SearchType)

                    If SearchType = "FOC" Then
                        lblSaleGpName.Visible = False
                        lblSaleGp.Visible = False
                        lblSaleGpKs.Visible = False
                        SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByFocTaxDis) 'colDate
                        Dgv_Sale.Columns("Gp").Visible = False
                        Dgv_Sale.Columns("colDate").Visible = False
                        GetBySaleFocTaxDis(Sdt, Edt, "sp_RptSaleBy_FocDisTax", "FOC", 0, StoreName, SearchType)
                    End If
                End If

            Case "ဘောင်ချာများ", "Customer အမည်ဖြင့်", "Delivery"
                Dgv_ByVou.DataSource = Nothing
                DgvDetails.DataSource = Nothing
                lblVrNo.Text = ""
                SetupSaleReportGrid(Dgv_ByVou, SaleReportType.ByVou) 'colDate
                If SearchType = "Customer အမည်ဖြင့်" And v_ = "" Then
                    MsgBox("ရှာဖွေမည့် Customer ထည့်ပါ။")
                    Exit Sub
                End If

                If SearchType = "Delivery" And v_ = "" Then
                    MsgBox("ရှာဖွေမည့် Delivery ထည့်ပါ။")
                    Exit Sub
                End If
                If SearchType = "ဘောင်ချာများ" Then
                    p_ = "@VNo"
                ElseIf SearchType = "Customer အမည်ဖြင့်" Then
                    p_ = "@CName"
                ElseIf SearchType = "Delivery" Then
                    p_ = "@Delivery"
                    Dgv_ByVou.Columns("colCust").HeaderText = "Delivery"
                End If

                GetByItemByTotal(p_, v_, Sdt, Edt, "sp_RptSaleByVou", Dgv_ByVou, StoreName, SearchType)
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
                GetByItemByTotal(p_, v_, Sdt, Edt, "sp_RptSaleByVou_ByCategory", Dgv_ByVou, StoreName, SearchType)

            Case "ဝန်ထမ်းရောင်းအားနှိုင်းယှဉ်ချက်"
                SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByStaffCompair) 'colDate
                GetByItemByTotal("", "", Sdt, Edt, "sp_RptSaleByStaffCompair", Dgv_Sale, StoreName, SearchType)

            Case "Discount များ", "Taxes များ"
                'If RadByItem.Checked Then
                If ViewTye = "RadByItem" Then
                    SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByFocTaxDis) 'colDate
                    If SearchType = "Discount များ" Then
                        Dgv_Sale.Columns("Gp").HeaderText = "Discount"
                        GetBySaleFocTaxDis(Sdt, Edt, "sp_RptSaleBy_FocDisTax", "Dis", 1, StoreName, SearchType)
                        lblSaleGpName.Text = "Total Discount"
                    Else
                        lblSaleGpName.Text = "Total Taxes"
                        Dgv_Sale.Columns("Gp").HeaderText = "Taxes"
                        GetBySaleFocTaxDis(Sdt, Edt, "sp_RptSaleBy_FocDisTax", "Tax", 1, StoreName, SearchType)
                    End If
                Else
                    SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByFocTaxDis) 'colDate
                    Dgv_Sale.Columns("colDate").Visible = False
                    If SearchType = "Discount များ" Then
                        Dgv_Sale.Columns("Gp").HeaderText = "Total Discount"
                        GetBySaleFocTaxDis(Sdt, Edt, "sp_RptSaleBy_FocDisTax", "Dis", 0, StoreName, SearchType)
                        lblSaleGpName.Text = "Total Discount"
                    Else
                        lblSaleGpName.Text = "Total Taxes"
                        Dgv_Sale.Columns("Gp").HeaderText = "Total Tax"
                        GetBySaleFocTaxDis(Sdt, Edt, "sp_RptSaleBy_FocDisTax", "Tax", 0, StoreName, SearchType)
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
                GetByItemByTotal("", "", Sdt, Edt, "sp_RptSaleByRefund", Dgv_Sale, StoreName, SearchType)
        End Select
    End Sub
    Private Sub PurchaseRpt(ByVal Sdt As String, ByVal Edt As String, ByVal StoreName As String, ByVal SearchType As String, ByVal SearchData As String, ByVal ViewTye As String)
        Dgv_Sale.DataSource = Nothing
        Dim Sq As String = " and S.rKey = '" & RegKey & "'"
        If StoreName <> "All" Then
            Sq = Sq & " and S.Store = N'" & StoreName & "'"
        End If
        Dim p_ As String = ""
        Dim v_ As String = SearchData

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
        Select Case SearchType
            Case "All", ""
                SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByItemPurchase)
                'If RadByItem.Checked Then
                If ViewTye = "RadByItem" Then
                    GetByPurchaseItem(p_, v_, Sdt, Edt, "sp_RptPurchaseByItem", Dgv_Sale, 1, StoreName, SearchType)
                Else
                    Dgv_Sale.Columns("colDate").Visible = False
                    GetByPurchaseItem(p_, v_, Sdt, Edt, "sp_RptPurchaseByItem", Dgv_Sale, 0, StoreName, SearchType)
                End If

            Case "Barcode", "ကုန်ပစ္စည်းအမည်", "စာရင်းဖွင့်ကုန်ပစ္စည်း", "Consign ကုန်ပစ္စည်း"
                If SearchType = "Barcode" Or SearchType = "ကုန်ပစ္စည်းအမည်" Then
                    If v_ = "" Then
                        MsgBox("ရှာဖွေမည့်အချက်အလက်ထည့်ပါ။")
                        Exit Sub
                    End If

                End If
                If SearchType = "စာရင်းဖွင့်ကုန်ပစ္စည်း" Then
                    p_ = "@isOpening"
                    v_ = "1"
                End If
                If SearchType = "Consign ကုန်ပစ္စည်း" Then
                    p_ = "@isConsig"
                    v_ = "1"
                End If

                If SearchType = "ကုန်ပစ္စည်းအမည်" Then p_ = "@StockName"
                If SearchType = "Barcode" Then p_ = "@Barcode"

                SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByItemPurchase)
                'If RadByItem.Checked Then
                If ViewTye = "RadByItem" Then
                    GetByPurchaseItem(p_, v_, Sdt, Edt, "sp_RptPurchaseByItem", Dgv_Sale, 1, StoreName, SearchType)
                Else
                    Dgv_Sale.Columns("colDate").Visible = False
                    GetByPurchaseItem(p_, v_, Sdt, Edt, "sp_RptPurchaseByItem", Dgv_Sale, 0, StoreName, SearchType)
                End If

            Case "အမျိုးအစား", "အမျိုးအစားခွဲ", "Brand"
                If v_ = "" Then
                    MsgBox("ရှာဖွေမည့်အချက်အလက်ထည့်ပါ။")
                    Exit Sub
                End If
                If SearchType = "အမျိုးအစား" Then p_ = "@Catg"
                If SearchType = "အမျိုးအစားခွဲ" Then p_ = "@SubCatg"
                If SearchType = "Brand" Then p_ = "@BrdnName"
                SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByCatgItemPurchase)
                'If RadByItem.Checked Then
                If ViewTye = "RadByItem" Then
                    GetByPurchaseItem(p_, v_, Sdt, Edt, "sp_RptPurchseByCatg", Dgv_Sale, 1, StoreName, SearchType)
                Else
                    Dgv_Sale.Columns("colDate").Visible = False
                    GetByPurchaseItem(p_, v_, Sdt, Edt, "sp_RptPurchseByCatg", Dgv_Sale, 0, StoreName, SearchType)
                End If

            Case "Cash Account အလိုက်"
                If v_ = "" Then
                    MsgBox("ရှာဖွေမည့်အချက်အလက်ထည့်ပါ။")
                    Exit Sub
                End If

                If SearchType = "Cash Account အလိုက်" Then p_ = "@CashAccount"
                'If RadByItem.Checked Then
                If ViewTye = "RadByItem" Then
                    SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByItemPurchase)
                    Dgv_Sale.Columns("colBarcode").Visible = False
                    GetByPurchaseItem(p_, v_, Sdt, Edt, "sp_RptPurchaseByItem", Dgv_Sale, 1, StoreName, SearchType)
                Else
                    SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByItemPurchase)
                    Dgv_Sale.Columns("colBarcode").Visible = False
                    Dgv_Sale.Columns("colDate").Visible = False
                    GetByPurchaseItem(p_, v_, Sdt, Edt, "sp_RptPurchaseByItem", Dgv_Sale, 0, StoreName, SearchType)
                End If

            Case "အကြွေးအဝယ်", "လက်ငင်းအဝယ်"
                If SearchType = "လက်ငင်းအဝယ်" Then
                    p_ = "@isCrdPurchase"
                    v_ = "0"
                End If
                If SearchType = "အကြွေးအဝယ်" Then
                    p_ = "@isCrdPurchase"
                    v_ = "1"
                End If

                'If RadByItem.Checked Then
                If ViewTye = "RadByItem" Then
                    SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByItemPurchase)
                    Dgv_Sale.Columns("colBarcode").Visible = False
                    GetByPurchaseItem(p_, v_, Sdt, Edt, "sp_RptPurchaseByItem", Dgv_Sale, 1, StoreName, SearchType)
                Else
                    SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByItemPurchase)
                    Dgv_Sale.Columns("colBarcode").Visible = False
                    Dgv_Sale.Columns("colDate").Visible = False
                    GetByPurchaseItem(p_, v_, Sdt, Edt, "sp_RptPurchaseByItem", Dgv_Sale, 0, StoreName, SearchType)
                End If
            Case "ဘောင်ချာများ", "Supplier တစ်ဦးချင်း"
                Dgv_ByVou.DataSource = Nothing
                DgvDetails.DataSource = Nothing
                lblVrNo.Text = ""
                If SearchType = "Supplier တစ်ဦးချင်း" And v_ = "" Then
                    MsgBox("ရှာဖွေမည့်အချက်အလက်ထည့်ပါ။")
                    Exit Sub
                End If
                If SearchType = "ဘောင်ချာများ" Then
                    p_ = "@VNo"
                Else
                    p_ = "@SName"
                End If
                SetupSaleReportGrid(Dgv_ByVou, SaleReportType.ByVouPurchase) 'colDate
                GetByPurchaseItem(p_, v_, Sdt, Edt, "sp_RptPurchaseByVou", Dgv_ByVou, 1, StoreName, SearchType)

            Case "Discount များ", "FOC"
                'FOC အဝယ်မှာက ဝယ်ဈေး
                SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByFocTaxDisPurchase) 'colDate
                If SearchType = "FOC" Then
                    Dgv_Sale.Columns("Gp").Visible = False
                    'If RadByItem.Checked Then
                    If ViewTye = "RadByItem" Then
                        Dgv_Sale.Columns("colDate").Visible = True
                        GetByPurchaseFocDis(Sdt, Edt, "sp_RptPurchaseBy_FocDis", "FOC", 1, StoreName, SearchType)
                    Else
                        Dgv_Sale.Columns("colDate").Visible = False
                        GetByPurchaseFocDis(Sdt, Edt, "sp_RptPurchaseBy_FocDis", "FOC", 0, StoreName, SearchType)
                    End If
                Else
                    Dgv_Sale.Columns("Gp").HeaderText = "Discount"
                    'If RadByItem.Checked Then
                    If ViewTye = "RadByItem" Then
                        Dgv_Sale.Columns("colDate").Visible = True
                        GetByPurchaseFocDis(Sdt, Edt, "sp_RptPurchaseBy_FocDis", "Dis", 1, StoreName, SearchType)
                    Else
                        Dgv_Sale.Columns("colDate").Visible = False
                        GetByPurchaseFocDis(Sdt, Edt, "sp_RptPurchaseBy_FocDis", "Dis", 0, StoreName, SearchType)
                    End If
                End If
                'END FOC

            Case "အဝယ်ပြန်ပို့"
                If P_Rpt_Return = 0 Then
                    MsgBox("Not Allowed!")
                    Exit Sub
                End If
                SetupSaleReportGrid(Dgv_Sale, SaleReportType.BySaleRefund)
                GetByPurchaseItem("", "", Sdt, Edt, "sp_RptPurchaseByReturn", Dgv_Sale, 1, StoreName, SearchType)

            Case "Gift Set Record"
                'cboSaleType.Items.Add("Gift Set Record")
                RptConv(Sdt, Edt, StoreName, SearchType)

                ' "IMEI ရာဇဝင်ကြည့်ရန်"
            Case "ဝယ်ဈေး"
                'ByStockPurchasePrice [sp_RptPurchasePrice] colNo,colDate,colBarcode,colStockName,colPrice,colFPrice
                p_ = "@StkName"
                SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByStockPurchasePrice)
                GetByPurchaseItem(p_, v_, Sdt, Edt, "sp_RptPurchasePrice", Dgv_Sale, 0, StoreName, SearchType)
        End Select
    End Sub
    Private Sub StockRpt(ByVal Sdt As String, ByVal Edt As String, ByVal StoreName As String, ByVal SearchType As String, ByVal SearchData As String, ByVal ViewTye As String)
        Dgv_Sale.DataSource = Nothing
        Dim Sq As String = " and S.rKey = '" & RegKey & "'"
        If StoreName <> "All" Then
            Sq = Sq & " and S.Store = N'" & StoreName & "'"
        End If
        Dgv_Sale.DataSource = Nothing
        Dim p_ As String = "" ' "@VNo"
        Dim v_ As String = SearchData
        Select Case SearchType
            Case "All", ""
                SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByStockItem)
                GetByStockItem(p_, v_, "sp_RptStockByItem", Dgv_Sale, StoreName, SearchType)

            Case "ကုန်လက်ကျန်တန်ဘိုး"
                SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByStockValue)
                GetByStockItem("", "", "sp_RptStockByRemaingValueByStore", Dgv_Sale, StoreName, SearchType)
            Case "Barcode", "ကုန်ပစ္စည်းအမည်", "လက်ကျန်မလို"
                If v_ = "" And SearchType <> "လက်ကျန်မလို" Then
                    MsgBox("ရှာဖွေမည့်အချက်အလက်ထည့်ပါ။")
                    Exit Sub
                End If
                If SearchType = "ကုန်ပစ္စည်းအမည်" Then p_ = "@StockName"
                If SearchType = "Barcode" Then p_ = "@Barcode"
                If SearchType = "လက်ကျန်မလို" Then
                    p_ = "@isNoStock"
                    v_ = "1"
                End If

                SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByStockItem)
                Dgv_Sale.Columns("colCatg").Visible = False
                GetByStockItem(p_, v_, "sp_RptStockByItem", Dgv_Sale, StoreName, SearchType)

            Case "Consignment ကုန်ပစ္စည်း"
                p_ = "@Consign"
                v_ = "1"
                SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByStockItem)
                Dgv_Sale.Columns("colCatg").Visible = False
                GetByStockItem(p_, v_, "sp_RptStockByItem", Dgv_Sale, StoreName, SearchType)

            Case "အမျိုးအစား", "အမျိုးအစားခွဲ", "Brand"
                If v_ = "" Then
                    MsgBox("ရှာဖွေမည့်အချက်အလက်ထည့်ပါ။")
                    Exit Sub
                End If

                If SearchType = "အမျိုးအစား" Then p_ = "@Catg"
                If SearchType = "အမျိုးအစားခွဲ" Then p_ = "@SubCatg"
                If SearchType = "Brand" Then p_ = "@BrdnName"
                SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByStockItem)
                Dgv_Sale.Columns("colCatg").HeaderText = SearchType
                GetByStockItem(p_, v_, "sp_RptStockByItem", Dgv_Sale, StoreName, SearchType)

            Case "Discount %"
                'FOC အဝယ်မှာက ဝယ်ဈေး ByStockDis sp_RptStockByDisc
                SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByStockDis) 'colDate
                GetByStockItem("", "", "sp_RptStockByDisc", Dgv_Sale, StoreName, SearchType)

            Case "လက်ကျန်အများဆုံး", "လက်ကျန်အနည်းဆုံး", "လက်ကျန်မရှိ", "သတ်မှတ်လက်ကျန်အောက်"
                If SearchType = "သတ်မှတ်လက်ကျန်အောက်" Then
                    p_ = "@Reorder"
                    v_ = "1"
                End If
                If SearchType = "လက်ကျန်အများဆုံး" Then
                    p_ = "@Odr"
                    v_ = "0"
                End If
                If SearchType = "လက်ကျန်အနည်းဆုံး" Then
                    p_ = "@Odr"
                    v_ = "1"
                End If
                If SearchType = "လက်ကျန်မရှိ" Then
                    p_ = "@Qty"
                    v_ = "0"
                End If
                SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByStockItem)
                GetByStockItem(p_, v_, "sp_RptStockByItem", Dgv_Sale, StoreName, SearchType)

            Case "ပျက်စီးစာရင်း", "ဆိုင်သုံးစာရင်း" 'အမည်ဖြင့်ရှာတာထည့်ပြီး
                p_ = ""
                If SearchType = "ပျက်စီးစာရင်း" Then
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
                SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByUsgDmg)
                'Dgv_Stock.Columns("AID").Visible = False
                'GetDmgOrUsaged(ByVal d1 As String, ByVal d2 As String, ByVal t As Integer, ByVal dgv As DataGridView)
                GetDmgOrUsaged(Sdt, Edt, v_, Dgv_Sale, StoreName, SearchType, SearchData)

            Case "အရေအတွက်ညှိမှတ်တမ်း" 'အမည်ဖြင့်ရှာတာထည့်ပြီး
                '"ပျက်စီးစာရင်း", "ဆိုင်သုံးစာရင်း", "အရေအတွက်ညှိမှတ်တမ်း"
                SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByStockAdjust)
                GetByStockAdjust(Sdt, Edt, Dgv_Sale, StoreName, SearchType)

            Case "IMEI အဝင်အထွက်မှတ်တမ်း"
                If v_ = "" Then
                    MsgBox("ရှာဖွေမည့် Barcode ထည့်ပါ။")
                    Exit Sub
                End If
                Dim Store As String = ""
                If StoreName <> "All" Then Store = StoreName
                If Store = "" Then
                    MsgBox("ရှာဖွေမည့် ဆိုင် ထည့်ပါ။")
                    Exit Sub
                End If
                SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByIMEI_History)
                IMEI_History(v_, Store, Dgv_Sale, SearchType)

            Case "Expired"
                If P_Rpt_ExpStk = 0 Then
                    MsgBox("Not Allowed!")
                    Exit Sub
                End If

                SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByExpired)
                ReportExpired(Dgv_Sale, StoreName, SearchType, SearchData) 'မတိုင်ခင်ရက် ထည့်ထား
            Case "အပြောင်းအရွှေ့စာရင်း"
                If P_Rpt_Tran = 0 Then
                    MsgBox("Not Allowed!")
                    Exit Sub
                End If
                SetupSaleReportGrid(Dgv_Sale, SaleReportType.ByTransfer)
                getTranser(Sdt, Edt, Dgv_Sale, StoreName, SearchType, SearchData)
                'Case "ကုန်လက်ကျန်တန်ဘိုး"
                '    p_ = "@StkName"
                '    SetupSaleReportGrid(Dgv_Stock, SaleReportType.ByStockByRemainingValue)
                '    GetByStockItem(p_, v_, "sp_RptStockByRemaingValue", Dgv_Stock)

        End Select
    End Sub
    Public Async Sub RptConv(ByVal d1 As String, ByVal d2 As String, ByVal StoreName As String, ByVal SearchType As String)
        Try

            Dim Store As String = ""
            If StoreName <> "All" Then Store = StoreName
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

            Rpt_Print_Label = SearchType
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
    Public Async Sub GetByPurchaseFocDis(ByVal d1 As String, ByVal d2 As String, ByVal sp As String, ByVal type As String, ByVal ByDate As Integer, ByVal StoreName As String, ByVal SearchType As String) 'As DataTable
        Try
            Dim Store As String = ""
            If StoreName <> "All" Then Store = StoreName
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

            Rpt_Print_Label = "အရောင်းစာရင်း (" & SearchType & ")"
            Rpt_Print_Dgv = Dgv_Sale
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox(ex.Message)
        End Try
    End Sub
    Public Async Sub GetByPurchaseItem(ByVal para As String, ByVal vlue As String, ByVal d1 As String, ByVal d2 As String, ByVal sp As String, ByVal dgv As DataGridView,
                                       ByVal ByDate As Integer, ByVal StoreName As String, ByVal SearchType As String) 'As DataTable
        Try
            Dim Store As String = ""
            If StoreName <> "All" Then Store = StoreName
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
                End If

            End If
            Rpt_Print_Label = "အရောင်းစာရင်း (" & SearchType & ")"
            Rpt_Print_Dgv = dgv
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox(ex.Message)
        End Try
    End Sub
    Public Async Sub GetByItemByTotal(ByVal para As String, ByVal vlue As String, ByVal d1 As String, ByVal d2 As String, ByVal sp As String, ByVal dgv As DataGridView, ByVal StoreName As String, ByVal SearchType As String)
        Try
            Dim Store As String = ""
            If StoreName <> "All" Then Store = StoreName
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
            Rpt_Print_Label = "အရောင်းစာရင်း (" & SearchType & ")"
            Rpt_Print_Dgv = dgv
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox(ex.Message)
        End Try
        dgv.Cursor = Cursors.Arrow
    End Sub
    Public Async Sub GetBySaleQtyAndPrice(ByVal d1 As String, ByVal d2 As String, ByVal sp As String, ByVal type As Integer, ByVal StoreName As String, ByVal SearchType As String) 'As DataTable
        Try
            Dim Store As String = ""
            If StoreName <> "All" Then Store = StoreName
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

            Rpt_Print_Label = "အရောင်းစာရင်း (" & SearchType & ")"
            Rpt_Print_Dgv = Dgv_Sale
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox(ex.Message)
        End Try
    End Sub
    Public Async Sub GetBySaleFocTaxDis(ByVal d1 As String, ByVal d2 As String, ByVal sp As String, ByVal type As String, ByVal ByDate As Integer, ByVal StoreName As String, ByVal SearchType As String) 'As DataTable
        Try
            Dim Store As String = ""
            If StoreName <> "All" Then Store = StoreName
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

            Rpt_Print_Label = "အရောင်းစာရင်း (" & SearchType & ")"
            Rpt_Print_Dgv = Dgv_Sale
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox(ex.Message)
        End Try
    End Sub
    Public Async Sub ReportExpired(ByVal dgv As DataGridView, ByVal Store_ As String, ByVal SearchType As String, ByVal SearchData As String)
        Try
            Dim Store As String = ""
            If Store_ <> "All" Then Store = Store_
            Dim val As String = ""
            Dim bDay As String = SearchData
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

            Rpt_Print_Label = SearchType
            Rpt_Print_Dgv = dgv

        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox(ex.Message)
        End Try

    End Sub
    Private Async Sub getTranser(ByVal d1 As String, ByVal d2 As String, ByVal dgv As DataGridView, ByVal Store_ As String, ByVal SearchType As String, ByVal SearchData As String)
        Me.Cursor = Cursors.WaitCursor
        If Store_ = "All" Then
            MsgBox("ရွေးချယ်ပါ ဆိုင်မှ")
            Exit Sub
        End If
        If SearchData = "" Then
            MsgBox("ရွေးချယ်ပါ ဆိုင်သို့")
            Exit Sub
        End If
        'Row, Convert(VARCHAR(10), IDate, 23) As IDate, VNo, Barcode, StockName, Catg, dQty As Qty, " +     "Remark
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("cboStore") = Store_
            jsonObject("ToStore") = SearchData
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

            Rpt_Print_Label = SearchType
            Rpt_Print_Dgv = dgv
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox(ex.Message)
        End Try
    End Sub
    Public Async Sub IMEI_History(ByVal bcode As String, ByVal store As String, ByVal dgv As DataGridView, ByVal SearchType As String)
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
            Rpt_Print_Label = SearchType
            Rpt_Print_Dgv = dgv

        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("Error: " & ex.Message)
        End Try

    End Sub
    Public Async Sub GetByStockAdjust(ByVal d1 As String, ByVal d2 As String, ByVal dgv As DataGridView, ByVal SearchType As String, ByVal SearchData As String)
        Try
            Me.Cursor = Cursors.WaitCursor
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("dts") = d1
            jsonObject("dte") = d2
            jsonObject("vlue") = SearchData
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
            Rpt_Print_Label = SearchType
            Rpt_Print_Dgv = dgv
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub
    Public Async Sub GetByStockItem(ByVal para As String, ByVal vlue As String, ByVal sp As String, ByVal dgv As DataGridView, ByVal Store_ As String, ByVal SearchType As String)
        Try
            Dim Store As String = ""
            If Store_ <> "All" Then Store = Store_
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

            Rpt_Print_Label = "ကုန်လက်ကျန် (" & SearchType & ")"
            Rpt_Print_Dgv = dgv
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub btnPurchase_Click(sender As Object, e As EventArgs) Handles lblPurchase.Click
        BtnRemVal.Visible = False
        UIColor()
        'pnlSaleDgv.Visible = True
        Dgv_Sale.DataSource = Nothing

        lblPurchase.ForeColor = Color.White
        lblPurchase.Font = Ft14b

        lblSaleRfName.Text = "Return Total"
        lblSaleRf.Visible = False
        lblSaleRfKs.Visible = False
        lblSaleRfName.Visible = False
    End Sub
    Private Sub btnStock_Click(sender As Object, e As EventArgs) Handles lblStock.Click
        BtnRemVal.Visible = True
        UIColor()
        'pnlSaleDgv.Visible = False
        lblStock.ForeColor = Color.White
        lblStock.Font = Ft14b
    End Sub
    Private Sub BtnDel_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        PictureBox2.Visible = False
        lblDelItem.Visible = False
        Dele_Dmg_Usage()
    End Sub

    Private Sub Dele_Dmg_Usage()
        Try
            Dim str As String = ""
            Dim std As Double = ChangeNumber(Dgv_Sale.CurrentRow.Cells(10).Value.ToString)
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
                Dim Qty As Double = ChangeNumber(Dgv_Sale.CurrentRow.Cells(11).Value.ToString)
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
            Dim sName As String = Dgv_Sale.CurrentRow.Cells(3).Value
            Dim DefQty As Double = 0
            With Dgv_Sale.CurrentRow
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
                        Dgv_Sale.Rows.Remove(Dgv_Sale.CurrentRow)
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
    Public Async Sub GetByUsgDmg(ByVal d1 As String, ByVal d2 As String, ByVal U_Std As String, ByVal dgv As DataGridView, ByVal Store_ As String, ByVal SearchType As String, ByVal SearchData As String)
        Try
            Me.Cursor = Cursors.WaitCursor
            Dim Store As String = ""
            If Store_ <> "All" Then Store = Store_
            Dim jsonObject As New JObject()
            jsonObject("SDate") = d1
            jsonObject("EDate") = d2
            jsonObject("RegKey") = RegKey
            jsonObject("Store") = Store
            jsonObject("U_Std") = U_Std
            jsonObject("GpType") = St_GpCalculationType
            jsonObject("vlue") = SearchData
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

            Rpt_Print_Label = SearchType
            Rpt_Print_Dgv = dgv
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Async Sub GetDmgOrUsaged(ByVal d1 As String, ByVal d2 As String, ByVal t As Integer, ByVal dgv As DataGridView, ByVal Store_ As String, ByVal SearchType As String, ByVal SearchData As String)
        Try
            Dim Store As String = ""
            If Store_ <> "All" Then Store = Store_
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("cboSearch") = SearchData
            jsonObject("cboStore") = Store
            jsonObject("d1") = d1
            jsonObject("d2") = d2
            jsonObject("t") = t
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
            Rpt_Print_Label = SearchType
            Rpt_Print_Dgv = Dgv_Sale
        Catch Ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox(Ex.Message)
        End Try
    End Sub
    Public Sub SaleTypeDropdown_Change(ByVal dta As String)
        pnlSaleDgv.Visible = True
        pnlByVou.Visible = False

        Select Case dta
            Case "Barcode", "IMEI အဝင်အထွက်မှတ်တမ်း"

            Case "ကုန်ပစ္စည်းအမည်", "ပျက်စီးစာရင်း", "ဆိုင်သုံးစာရင်း", "အရေအတွက်ညှိမှတ်တမ်း", "ကုန်လက်ကျန်တန်ဘိုး", "ဝယ်ဈေး"
                If dta = "ပျက်စီးစာရင်း" Or dta = "ဆိုင်သုံးစာရင်း" Or dta = "အရေအတွက်ညှိမှတ်တမ်း" Then
                    'cboSaleDate.Enabled = True
                End If

            Case "အမျိုးအစား"
            Case "Delivery"
                pnlSaleDgv.Visible = False
                pnlByVou.Visible = True
            Case "အမျိုးအစားခွဲ"
            Case "Brand"

            Case "Customer အမည်ဖြင့်"
                pnlSaleDgv.Visible = False
                pnlByVou.Visible = True

            Case "Customer Level"
                pnlSaleDgv.Visible = False
                pnlByVou.Visible = True

            Case "Cash Account အလိုက်"
            Case "ဝန်ထမ်းတစ်ဦးချင်း"
            Case "မြို့နယ်အလိုက်"
            Case "တိုင်း/ပြည်နယ်အလိုက်"
            Case "ဘောင်ချာများ"
                pnlSaleDgv.Visible = False
                pnlByVou.Visible = True

            Case "အပြောင်းအရွှေ့စာရင်း"
                'cboSaleDate.Enabled = True
            Case "Supplier တစ်ဦးချင်း"
                pnlSaleDgv.Visible = False
                pnlByVou.Visible = True
            Case "Expired"

        End Select
    End Sub

    Private Sub lblShipCost_Click(sender As Object, e As EventArgs) Handles lblShipCost.Click, picShipCost.Click, pnlShipCost.Click
        Using frm As New FrmFindPos(Me)
            Select Case Color.White
                Case lblSale.ForeColor
                    frm.SearchType = "Sale"
                Case lblPurchase.ForeColor
                    frm.SearchType = "Purchase"
                Case lblStock.ForeColor
                    frm.SearchType = "Stock"
            End Select
            frm.ShowDialog()
        End Using
    End Sub

    Private Sub DgvByVou_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DgvByVou.CellFormatting
        If e.RowIndex < 0 Then Exit Sub
        If DgvByVou.Columns(e.ColumnIndex).Name = "Colimg" Then
            e.Value = My.Resources.Resources.Edit_last_edit
            e.FormattingApplied = True
        End If
    End Sub
    Private Sub DgvByVou_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvByVou.CellClick
        If e.RowIndex < 0 Then Exit Sub
        If DgvByVou.Columns(e.ColumnIndex).Name = "Colimg" Then
            GetDetailsVou()
        End If
    End Sub '"U_Std
    'If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Exit Sub
    'If DgvByVou.Columns(e.ColumnIndex).Name <> "Colimg" Then Exit Sub
    'If DgvByVou.Columns.Contains("colStd") Then
    '    Dim v = DgvByVou.Rows(e.RowIndex).Cells("colStd").Value
    '    Dim std As Double = 0
    '    If v IsNot Nothing AndAlso v IsNot DBNull.Value Then
    '        std = ChangeNumber(v.ToString())
    '    End If
    '    If std = 1 OrElse std = 2 Then
    '        PictureBox2.Visible = True
    '        lblDelItem.Visible = True
    '    Else
    '        GetDetailsVou()
    '    End If
    'Else
    '    GetDetailsVou()
    'End If

    Private Sub DgvSale_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DgvSale.CellFormatting
        If e.RowIndex < 0 Then Exit Sub
        If DgvSale.Columns(e.ColumnIndex).Name = "Colimg" Then
            e.Value = My.Resources.Resources.Edit_last_edit
            e.FormattingApplied = True
        End If
    End Sub
    Private Sub DgvSale_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvSale.CellClick
        'If e.RowIndex < 0 Then Exit Sub
        'If DgvByVou.Columns(e.ColumnIndex).Name = "Colimg" Then
        '    GetDetailsVou()
        'End If
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Exit Sub
        If DgvSale.Columns(e.ColumnIndex).Name <> "Colimg" Then Exit Sub
        If DgvSale.Columns.Contains("U_Std") Then
            Dim v = DgvSale.Rows(e.RowIndex).Cells("U_Std").Value
            Dim std As Double = 0
            If v IsNot Nothing AndAlso v IsNot DBNull.Value Then
                std = ChangeNumber(v.ToString())
            End If
            If std = 1 OrElse std = 2 Then
                PictureBox2.Visible = True
                lblDelItem.Visible = True
            End If
        End If
    End Sub '"U_Std
    Private Sub DgvSale_CellMouseEnter(sender As Object, e As DataGridViewCellEventArgs) Handles DgvSale.CellMouseEnter
        If e.ColumnIndex >= 0 AndAlso
       DgvSale.Columns(e.ColumnIndex).Name = "Colimg" Then
            DgvSale.Cursor = Cursors.Hand
        Else
            DgvSale.Cursor = Cursors.Default
        End If
    End Sub
    'Private Sub DGVStock_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs)
    '    Try
    '        Dim std As Double = ChangeNumber(Dgv_Sale.CurrentRow.Cells(10).Value.ToString)
    '        If std = 1 Or std = 2 Then
    '            PictureBox2.Visible = True
    '            lblDelItem.Visible = True
    '        End If
    '    Catch ex As Exception

    '    End Try
    'End Sub
    Private Sub DgvByVou_CellMouseEnter(sender As Object, e As DataGridViewCellEventArgs) Handles DgvByVou.CellMouseEnter
        If e.ColumnIndex >= 0 AndAlso
       DgvByVou.Columns(e.ColumnIndex).Name = "Colimg" Then
            DgvByVou.Cursor = Cursors.Hand
        Else
            DgvByVou.Cursor = Cursors.Default
        End If
    End Sub
    Private Async Sub GetDetailsVou()
        'DgvByVou_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvByVou.CellDoubleClick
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
            lblName.Text = cust
            lblAmount.Text = Dgv_ByVou.CurrentRow.Cells("colTotal").Value.ToString 'colTotal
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
            Rpt_Print_Label = "Details"
            Rpt_Print_Dgv = DgvByVou
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub


    '=================================================
    'Public Async Sub GetByPurchaseItem(ByVal para As String, ByVal vlue As String, ByVal d1 As String, ByVal d2 As String, ByVal sp As String, ByVal dgv As DataGridView,
    '                                 ByVal ByDate As Integer, ByVal StoreName As String, ByVal SearchType As String) 'As DataTable
    '    Try asdasd Detail ပေါ်ရန်အတွက် Function တစ်ခုထုတ်ရန်
    '        Dim Store As String = ""
    '        If StoreName <> "All" Then Store = StoreName
    '        Dim jsonObject As New JObject()
    '        jsonObject("RegKey") = RegKey
    '        jsonObject("d1") = d1
    '        jsonObject("d2") = d2
    '        jsonObject("para") = para
    '        jsonObject("vlue") = vlue
    '        jsonObject("Store") = Store
    '        jsonObject("Sp") = sp
    '        jsonObject("Std_Currency") = Std_Currency
    '        jsonObject("ByDate") = ByDate
    '        jsonObject("Tp") = If(x_VrInPoint, "N2", "N0")
    '        Dim jsonToSend As String = jsonObject.ToString()
    '        Dim dt As DataTable
    '        Me.Cursor = Cursors.WaitCursor
    '        Dim api As ApiResult = Await PostJsonToApi_DT("RptPro/RptPurchaseByItem_dt", jsonToSend) 'RptSaleByItem_dt
    '        Me.Cursor = Cursors.Arrow
    '        If api.Success Then
    '            dt = api.Table
    '        Else
    '            MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
    '            Exit Sub
    '        End If

    '        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
    '            For j As Integer = 0 To dt.Columns.Count - 1
    '                If dt.Columns(j).ColumnName <> "SumTotal" And dt.Columns(j).ColumnName <> "SumFTotal" And dt.Columns(j).ColumnName <> "Qty" Then
    '                    dgv.Columns(dt.Columns(j).ColumnName).DataPropertyName = dt.Columns(j).ColumnName
    '                End If
    '            Next
    '            dgv.DataSource = dt
    '            dgv.ResumeLayout()
    '            dgv.Refresh()
    '            'Dgv_ByVou.Visible = True
    '            Debug.Print("DT Rows = " & dt.Rows.Count)
    '            Debug.Print("DGV Rows = " & dgv.Rows.Count)
    '            If sp <> "sp_RptPurchasePrice" Then
    '                Dim total As Double = dt.Compute("SUM(SumTotal)", "")
    '                Dim totalf As Double = dt.Compute("SUM(SumFTotal)", "")
    '                Dim Qty As Double = dt.Compute("SUM(Qty)", "")

    '                lblSaleGp.Text = Tp(Qty)
    '                lblSaleTotal.Text = Tp(total)
    '                lblSaleQty.Text = Tp(totalf)
    '            End If

    '        End If
    '        Rpt_Print_Label = "အရောင်းစာရင်း (" & SearchType & ")"
    '        Rpt_Print_Dgv = dgv
    '    Catch ex As Exception
    '        Me.Cursor = Cursors.Arrow
    '        MsgBox(ex.Message)
    '    End Try
    'End Sub

End Class
