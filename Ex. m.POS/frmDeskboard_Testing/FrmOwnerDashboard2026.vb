Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Public Class FrmOwnerDashboard2026

    '========================================================
    ' THEME COLORS
    '========================================================
    Private ReadOnly ColorSidebar As Color =
        Color.FromArgb(29, 101, 116)

    Private ReadOnly ColorSidebarHover As Color =
        Color.FromArgb(38, 116, 130)

    Private ReadOnly ColorOrange As Color =
        Color.FromArgb(255, 104, 0)

    Private ReadOnly ColorCard As Color =
        Color.FromArgb(31, 105, 120)

    Private ReadOnly ColorBorder As Color =
        Color.FromArgb(225, 228, 230)

    Private ReadOnly ColorTextDark As Color =
        Color.FromArgb(50, 50, 50)

    Private ReadOnly ColorTextGray As Color =
        Color.FromArgb(115, 115, 115)

    Private ReadOnly ColorPageBack As Color =
        Color.FromArgb(247, 248, 249)

    '========================================================
    ' MAIN CONTROLS
    '========================================================
    Private tlpRoot As TableLayoutPanel
    Private pnlSidebar As Panel

    Private tlpMain As TableLayoutPanel
    Private pnlHeader As Panel

    Private lblDashboardTitle As Label
    Private lblDashboardSubTitle As Label
    Private cboShopFilter As ComboBox

    Private tlpDashboard As TableLayoutPanel
    Private tlpTop As TableLayoutPanel
    Private tlpBottom As TableLayoutPanel

    'Login Section
    Private pnlLoginArea As Panel
    Private tlpLoginCenter As TableLayoutPanel

    Private lblOwnerTitle As Label
    Private lblAccount As Label
    Private lblAccountValue As Label

    Private lblStore As Label
    Private cboStore As ComboBox

    Private lblWallet As Label
    Private cboWallet As ComboBox

    Private lblOpening As Label
    Private lblOpeningValue As Label

    Private lblClosing As Label
    Private lblClosingValue As Label

    Private btnLogin As Button

    'Summary
    Private tlpSummary As TableLayoutPanel

    Private lblTodaySales As Label
    Private lblGrossProfit As Label
    Private lblTotalIncome As Label

    'KPI
    Private tlpKPI As TableLayoutPanel

    Private lblStockQty As Label
    Private lblInventoryCost As Label
    Private lblCashBalance As Label
    Private lblBankBalance As Label

    Private lblPayable As Label
    Private lblReceivable As Label
    Private lblRefund As Label
    Private lblOtherBalance As Label

    'Payment
    Private pnlPayment As Panel
    Private tlpPayment As TableLayoutPanel

    Private lblCashPayment As Label
    Private lblKPayPayment As Label
    Private lblCBPayPayment As Label
    Private lblWavePayment As Label

    '========================================================
    ' CONSTRUCTOR
    '========================================================
    Public Sub New()

        'InitializeDashboard()

    End Sub

    '========================================================
    ' FORM
    '========================================================
    Private Sub InitializeDashboard()
        Me.SuspendLayout()
        Me.Text = "EXCELLENT POS - PROFESSIONAL VERSION"
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.WindowState = FormWindowState.Maximized
        Me.MinimumSize = New Size(1100, 700)
        Me.BackColor = ColorPageBack
        Me.Font = New Font("Pyidaungsu", 9.0F)
        Me.DoubleBuffered = True
        CreateRootLayout()
        CreateMainArea()
        Me.ResumeLayout(True)
    End Sub

    '========================================================
    ' ROOT
    '========================================================
    Private Sub CreateRootLayout()
        tlpRoot = New TableLayoutPanel()
        With tlpRoot
            .Dock = DockStyle.Fill
            .ColumnCount = 2
            .RowCount = 1
            .Margin = New Padding(0)
            .Padding = New Padding(0)
            .ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 76))
            .ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
            .RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        End With
        Me.Controls.Add(tlpRoot)
    End Sub
    '========================================================
    Private Function CreateMenuButton(symbol As String, caption As String, active As Boolean) As Button
        Dim btn As New Button()
        With btn
            .Dock = DockStyle.Fill
            .FlatStyle = FlatStyle.Flat
            .FlatAppearance.BorderSize = 0
            .BackColor = If(active, ColorOrange, ColorSidebar)
            .ForeColor = Color.White
            .Text = symbol & vbCrLf & caption
            .Font = New Font("Pyidaungsu", 8.5F)
            .TextAlign = ContentAlignment.MiddleCenter
            .Margin = New Padding(0)
            .Cursor = Cursors.Hand
            .TabStop = False
        End With

        AddHandler btn.MouseEnter, Sub()
                                       If Not active Then
                                           btn.BackColor = ColorSidebarHover
                                       End If
                                   End Sub

        AddHandler btn.MouseLeave, Sub()
                                       If Not active Then
                                           btn.BackColor = ColorSidebar
                                       End If
                                   End Sub
        Return btn

    End Function

    '========================================================
    ' MAIN AREA
    '========================================================
    Private Sub CreateMainArea()
        tlpMain = New TableLayoutPanel()
        With tlpMain
            .Dock = DockStyle.Fill
            .BackColor = ColorPageBack
            .ColumnCount = 1
            .RowCount = 2
            .Margin = New Padding(0)
            .ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
            .RowStyles.Add(New RowStyle(SizeType.Absolute, 82))
            .RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        End With
        tlpRoot.Controls.Add(tlpMain, 1, 0)
        CreateHeader()
        CreateDashboardBody()
    End Sub

    '========================================================
    ' HEADER
    '========================================================
    Private Sub CreateHeader()
        pnlHeader = New Panel()
        With pnlHeader
            .Dock = DockStyle.Fill
            .BackColor = Color.White
            .Margin = New Padding(8, 7, 8, 2)
            .Padding = New Padding(18, 8, 18, 8)
        End With
        tlpMain.Controls.Add(pnlHeader, 0, 0)
        lblDashboardTitle = New Label()
        With lblDashboardTitle
            .AutoSize = True
            .Text = "ပိုင်ရှင် ဒက်ရှ်ဘုတ်"
            .Font = New Font("Pyidaungsu", 16.0F, FontStyle.Bold)
            .ForeColor = ColorTextDark
            .Location = New Point(20, 12)
        End With

        pnlHeader.Controls.Add(lblDashboardTitle)
        lblDashboardSubTitle = New Label()

        With lblDashboardSubTitle
            .AutoSize = True
            .Text = "Owner Overview Dashboard - Real-time POS monitoring"
            .Font = New Font("Segoe UI", 8.0F)
            .ForeColor = ColorTextGray
            .Location = New Point(22, 46)
        End With

        pnlHeader.Controls.Add(lblDashboardSubTitle)
        cboShopFilter = New ComboBox()
        With cboShopFilter
            .DropDownStyle = ComboBoxStyle.DropDownList
            .Font = New Font("Pyidaungsu", 9.0F)
            .Width = 120
            .Anchor = AnchorStyles.Top Or AnchorStyles.Right
            .Location = New Point(pnlHeader.Width - 145, 22)
            .Items.Add("All Shop")
            .Items.Add("Main Store")
            .Items.Add("Shop 2")
            .Items.Add("Shop 3")
            .SelectedIndex = 0
        End With

        pnlHeader.Controls.Add(cboShopFilter)
        AddHandler pnlHeader.Resize, Sub()
                                         cboShopFilter.Left = pnlHeader.ClientSize.Width - cboShopFilter.Width - 20
                                     End Sub

    End Sub

    '========================================================
    ' DASHBOARD BODY
    '========================================================
    Private Sub CreateDashboardBody()
        tlpDashboard = New TableLayoutPanel()
        With tlpDashboard
            .Dock = DockStyle.Fill
            .ColumnCount = 1
            .RowCount = 2
            .Margin = New Padding(8, 3, 8, 8)
            .BackColor = ColorPageBack
            .ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
            .RowStyles.Add(New RowStyle(SizeType.Percent, 52))
            .RowStyles.Add(New RowStyle(SizeType.Percent, 48))
        End With
        tlpMain.Controls.Add(tlpDashboard, 0, 1)
        CreateTopArea()
        CreateBottomArea()
    End Sub

    '========================================================
    ' TOP AREA
    '========================================================
    Private Sub CreateTopArea()
        tlpTop = New TableLayoutPanel()
        With tlpTop
            .Dock = DockStyle.Fill
            .ColumnCount = 2
            .RowCount = 1
            .Margin = New Padding(0)
            .ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 65))
            .ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 35))
            .RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        End With
        tlpDashboard.Controls.Add(tlpTop, 0, 0)
        CreateLoginArea()
        CreateSummaryArea()
    End Sub

    '========================================================
    ' LOGIN AREA
    '========================================================
    Private Sub CreateLoginArea()
        pnlLoginArea = CreateWhitePanel()
        pnlLoginArea.Margin = New Padding(0, 0, 5, 5)
        tlpTop.Controls.Add(pnlLoginArea, 0, 0)

        tlpLoginCenter = New TableLayoutPanel()
        With tlpLoginCenter
            .ColumnCount = 2
            .RowCount = 7
            .AutoSize = True
            .Anchor = AnchorStyles.None
            .BackColor = Color.White

            .ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 145))
            .ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 185))
            .RowStyles.Add(New RowStyle(SizeType.Absolute, 50))

            For i As Integer = 1 To 5
                .RowStyles.Add(New RowStyle(SizeType.Absolute, 39))
            Next
            .RowStyles.Add(New RowStyle(SizeType.Absolute, 55
                )
            )

        End With

        pnlLoginArea.Controls.Add(
            tlpLoginCenter
        )

        AddHandler pnlLoginArea.Resize,
            AddressOf CenterLoginPanel

        '----------------------------------------------------
        ' Shop Title
        '----------------------------------------------------
        lblOwnerTitle =
            New Label()

        With lblOwnerTitle

            .Text = "KH Testing"

            .Dock =
                DockStyle.Fill

            .Font =
                New Font(
                    "Segoe UI",
                    15.0F,
                    FontStyle.Bold
                )

            .ForeColor =
                ColorTextDark

            .TextAlign =
                ContentAlignment.MiddleCenter

        End With

        tlpLoginCenter.Controls.Add(
            lblOwnerTitle,
            0,
            0
        )

        tlpLoginCenter.SetColumnSpan(
            lblOwnerTitle,
            2
        )

        '----------------------------------------------------
        ' Account
        '----------------------------------------------------
        lblAccount =
            CreateCaptionLabel(
                "အကောင့်"
            )

        lblAccountValue =
            CreateValueLabel(
                "azl"
            )

        tlpLoginCenter.Controls.Add(
            lblAccount,
            0,
            1
        )

        tlpLoginCenter.Controls.Add(
            lblAccountValue,
            1,
            1
        )

        '----------------------------------------------------
        ' Store
        '----------------------------------------------------
        lblStore =
            CreateCaptionLabel(
                "ဆိုင်/ဆိုင်ခွဲ"
            )

        cboStore =
            CreateCombo()

        cboStore.Items.Add(
            "Main Store"
        )

        cboStore.Items.Add(
            "Shop 2"
        )

        cboStore.Items.Add(
            "Shop 3"
        )

        cboStore.SelectedIndex = 0

        tlpLoginCenter.Controls.Add(
            lblStore,
            0,
            2
        )

        tlpLoginCenter.Controls.Add(
            cboStore,
            1,
            2
        )

        '----------------------------------------------------
        ' Wallet
        '----------------------------------------------------
        lblWallet =
            CreateCaptionLabel(
                "Wallet"
            )

        cboWallet =
            CreateCombo()

        cboWallet.Items.Add(
            "Owner Wallet"
        )

        cboWallet.Items.Add(
            "Counter"
        )

        cboWallet.Items.Add(
            "Cashiers"
        )

        cboWallet.SelectedIndex = 0

        tlpLoginCenter.Controls.Add(
            lblWallet,
            0,
            3
        )

        tlpLoginCenter.Controls.Add(
            cboWallet,
            1,
            3
        )

        '----------------------------------------------------
        ' Opening
        '----------------------------------------------------
        lblOpening =
            CreateCaptionLabel(
                "ငွေစာရင်းအဖွင့်"
            )

        lblOpeningValue =
            CreateMoneyValueLabel(
                "1,000,000"
            )

        tlpLoginCenter.Controls.Add(
            lblOpening,
            0,
            4
        )

        tlpLoginCenter.Controls.Add(
            lblOpeningValue,
            1,
            4
        )

        '----------------------------------------------------
        ' Closing
        '----------------------------------------------------
        lblClosing =
            CreateCaptionLabel(
                "လက်ကျန်ငွေ"
            )

        lblClosingValue =
            CreateMoneyValueLabel(
                "1,000,000"
            )

        tlpLoginCenter.Controls.Add(
            lblClosing,
            0,
            5
        )

        tlpLoginCenter.Controls.Add(
            lblClosingValue,
            1,
            5
        )

        '----------------------------------------------------
        ' Login Button
        '----------------------------------------------------
        btnLogin =
            New Button()

        With btnLogin

            .Text = "Login"

            .FlatStyle =
                FlatStyle.Flat

            .FlatAppearance.BorderSize = 0

            .BackColor =
                ColorSidebar

            .ForeColor =
                Color.White

            .Font =
                New Font(
                    "Segoe UI",
                    9.5F,
                    FontStyle.Bold
                )

            .Width = 125
            .Height = 35

            .Anchor =
                AnchorStyles.None

            .Cursor =
                Cursors.Hand

        End With

        tlpLoginCenter.Controls.Add(
            btnLogin,
            1,
            6
        )

    End Sub

    Private Sub CenterLoginPanel(
        sender As Object,
        e As EventArgs
    )

        If tlpLoginCenter Is Nothing Then
            Exit Sub
        End If

        tlpLoginCenter.Left =
            Math.Max(
                0,
                (pnlLoginArea.ClientSize.Width -
                 tlpLoginCenter.Width) \ 2
            )

        tlpLoginCenter.Top =
            Math.Max(
                0,
                (pnlLoginArea.ClientSize.Height -
                 tlpLoginCenter.Height) \ 2
            )

    End Sub

    '========================================================
    ' SUMMARY RIGHT
    '========================================================
    Private Sub CreateSummaryArea()

        tlpSummary =
            New TableLayoutPanel()

        With tlpSummary

            .Dock = DockStyle.Fill

            .ColumnCount = 1
            .RowCount = 3

            .Margin =
                New Padding(
                    0,
                    0,
                    0,
                    5
                )

            .RowStyles.Add(
                New RowStyle(
                    SizeType.Percent,
                    33.333F
                )
            )

            .RowStyles.Add(
                New RowStyle(
                    SizeType.Percent,
                    33.333F
                )
            )

            .RowStyles.Add(
                New RowStyle(
                    SizeType.Percent,
                    33.334F
                )
            )

        End With

        tlpTop.Controls.Add(
            tlpSummary,
            1,
            0
        )

        Dim pnlSales As Panel =
            CreateSummaryCard(
                "ယနေ့ ရောင်းရငွေ (Today Sales Revenue)",
                "1,000,000 Ks",
                "Cash Sale: 800,000          Credit Sale: 200,000",
                lblTodaySales
            )

        Dim pnlProfit As Panel =
            CreateSummaryCard(
                "ယနေ့ အမြတ်ငွေ (Gross Profit Margin)",
                "900,000 Ks",
                "",
                lblGrossProfit
            )

        Dim pnlIncome As Panel =
            CreateSummaryCard(
                "ယနေ့ စုစုပေါင်းဝင်ငွေ (Today Total Income)",
                "1,850,000 Ks",
                "ဝင်ငွေခွဲခြမ်းစိတ်ဖြာမှု",
                lblTotalIncome
            )

        tlpSummary.Controls.Add(
            pnlSales,
            0,
            0
        )

        tlpSummary.Controls.Add(
            pnlProfit,
            0,
            1
        )

        tlpSummary.Controls.Add(
            pnlIncome,
            0,
            2
        )

    End Sub

    Private Function CreateSummaryCard(
        title As String,
        value As String,
        footer As String,
        ByRef valueLabel As Label
    ) As Panel

        Dim pnl As New Panel()

        With pnl

            .Dock = DockStyle.Fill

            .BackColor =
                ColorCard

            .Margin =
                New Padding(
                    0,
                    0,
                    0,
                    4
                )

            .Padding =
                New Padding(
                    14,
                    10,
                    14,
                    8
                )

        End With

        Dim tlp As New TableLayoutPanel()

        With tlp

            .Dock = DockStyle.Fill
            .ColumnCount = 1
            .RowCount = 3

            .RowStyles.Add(
                New RowStyle(
                    SizeType.Absolute,
                    26
                )
            )

            .RowStyles.Add(
                New RowStyle(
                    SizeType.Percent,
                    100
                )
            )

            .RowStyles.Add(
                New RowStyle(
                    SizeType.Absolute,
                    24
                )
            )

        End With

        pnl.Controls.Add(tlp)

        Dim lblTitle As New Label()

        With lblTitle

            .Dock = DockStyle.Fill

            .Text = title

            .ForeColor =
                Color.White

            .Font =
                New Font(
                    "Pyidaungsu",
                    8.5F,
                    FontStyle.Bold
                )

            .TextAlign =
                ContentAlignment.MiddleLeft

        End With

        valueLabel =
            New Label()

        With valueLabel

            .Dock = DockStyle.Fill

            .Text = value

            .ForeColor =
                Color.White

            .Font =
                New Font(
                    "Segoe UI",
                    16.0F,
                    FontStyle.Bold
                )

            .TextAlign =
                ContentAlignment.MiddleLeft

        End With

        Dim lblFooter As New Label()

        With lblFooter

            .Dock = DockStyle.Fill

            .Text = footer

            .ForeColor =
                Color.FromArgb(
                    210,
                    230,
                    234
                )

            .Font =
                New Font(
                    "Segoe UI",
                    7.5F
                )

            .TextAlign =
                ContentAlignment.MiddleLeft

        End With

        tlp.Controls.Add(
            lblTitle,
            0,
            0
        )

        tlp.Controls.Add(
            valueLabel,
            0,
            1
        )

        tlp.Controls.Add(
            lblFooter,
            0,
            2
        )

        Return pnl

    End Function

    '========================================================
    ' BOTTOM
    '========================================================
    Private Sub CreateBottomArea()

        tlpBottom =
            New TableLayoutPanel()

        With tlpBottom

            .Dock = DockStyle.Fill

            .ColumnCount = 2
            .RowCount = 1

            .Margin =
                New Padding(0)

            .ColumnStyles.Add(
                New ColumnStyle(
                    SizeType.Percent,
                    65
                )
            )

            .ColumnStyles.Add(
                New ColumnStyle(
                    SizeType.Percent,
                    35
                )
            )

        End With

        tlpDashboard.Controls.Add(
            tlpBottom,
            0,
            1
        )

        CreateKPICards()
        CreatePaymentBreakdown()

    End Sub

    '========================================================
    ' KPI GRID
    '========================================================
    Private Sub CreateKPICards()

        tlpKPI =
            New TableLayoutPanel()

        With tlpKPI

            .Dock = DockStyle.Fill

            .ColumnCount = 4
            .RowCount = 2

            .Margin =
                New Padding(
                    0,
                    0,
                    5,
                    0
                )

            For i As Integer = 0 To 3

                .ColumnStyles.Add(
                    New ColumnStyle(
                        SizeType.Percent,
                        25
                    )
                )

            Next

            .RowStyles.Add(
                New RowStyle(
                    SizeType.Percent,
                    50
                )
            )

            .RowStyles.Add(
                New RowStyle(
                    SizeType.Percent,
                    50
                )
            )

        End With

        tlpBottom.Controls.Add(
            tlpKPI,
            0,
            0
        )

        'Row 1
        tlpKPI.Controls.Add(
            CreateKPICard(
                "ကုန်ပစ္စည်းစုစုပေါင်း",
                "Total Stock Quantity",
                "1000 Items",
                ColorSidebar,
                lblStockQty
            ),
            0,
            0
        )

        tlpKPI.Controls.Add(
            CreateKPICard(
                "ကုန်ပစ္စည်းတန်ဖိုး",
                "Inventory Cost",
                "1,000,000 Ks",
                ColorSidebar,
                lblInventoryCost
            ),
            1,
            0
        )

        tlpKPI.Controls.Add(
            CreateKPICard(
                "ငွေသားလက်ကျန်",
                "Cash Balance",
                "1,250,000 Ks",
                ColorSidebar,
                lblCashBalance
            ),
            2,
            0
        )

        tlpKPI.Controls.Add(
            CreateKPICard(
                "ဘဏ်လက်ကျန်",
                "Bank Balance",
                "3,450,000 Ks",
                ColorSidebar,
                lblBankBalance
            ),
            3,
            0
        )

        'Row 2
        tlpKPI.Controls.Add(
            CreateKPICard(
                "ပေးရန်ရှိ",
                "Total Payable",
                "1,000,000 Ks",
                ColorSidebar,
                lblPayable
            ),
            0,
            1
        )

        tlpKPI.Controls.Add(
            CreateKPICard(
                "ရရန်ရှိ",
                "Total Receivable",
                "1,000,000 Ks",
                ColorSidebar,
                lblReceivable
            ),
            1,
            1
        )

        tlpKPI.Controls.Add(
            CreateKPICard(
                "ပြန်အမ်း / Refund",
                "Refund",
                "1,250,000 Ks     3 Pcs",
                Color.Red,
                lblRefund
            ),
            2,
            1
        )

        tlpKPI.Controls.Add(
            CreateKPICard(
                "စုစုပေါင်းလက်ကျန်",
                "Total Balance",
                "3,450,000 Ks",
                ColorSidebar,
                lblOtherBalance
            ),
            3,
            1
        )

    End Sub

    Private Function CreateKPICard(
        mmTitle As String,
        enTitle As String,
        value As String,
        valueColor As Color,
        ByRef valueLabel As Label
    ) As Panel

        Dim pnl As Panel =
            CreateWhitePanel()

        pnl.Margin =
            New Padding(
                0,
                0,
                4,
                4
            )

        pnl.Padding =
            New Padding(
                10,
                8,
                10,
                8
            )

        Dim tlp As New TableLayoutPanel()

        With tlp

            .Dock =
                DockStyle.Fill

            .ColumnCount = 1
            .RowCount = 3

            .RowStyles.Add(
                New RowStyle(
                    SizeType.Absolute,
                    27
                )
            )

            .RowStyles.Add(
                New RowStyle(
                    SizeType.Absolute,
                    23
                )
            )

            .RowStyles.Add(
                New RowStyle(
                    SizeType.Percent,
                    100
                )
            )

        End With

        pnl.Controls.Add(tlp)

        Dim lblMM As New Label()

        With lblMM

            .Dock =
                DockStyle.Fill

            .Text =
                mmTitle

            .Font =
                New Font(
                    "Pyidaungsu",
                    9.0F,
                    FontStyle.Bold
                )

            .ForeColor =
                ColorTextDark

            .TextAlign =
                ContentAlignment.MiddleLeft

        End With

        Dim lblEN As New Label()

        With lblEN

            .Dock =
                DockStyle.Fill

            .Text =
                enTitle

            .Font =
                New Font(
                    "Segoe UI",
                    8.0F
                )

            .ForeColor =
                ColorTextGray

            .TextAlign =
                ContentAlignment.MiddleLeft

        End With

        valueLabel =
            New Label()

        With valueLabel

            .Dock =
                DockStyle.Fill

            .Text =
                value

            .Font =
                New Font(
                    "Segoe UI",
                    10.5F,
                    FontStyle.Bold
                )

            .ForeColor =
                valueColor

            .TextAlign =
                ContentAlignment.BottomLeft

        End With

        tlp.Controls.Add(
            lblMM,
            0,
            0
        )

        tlp.Controls.Add(
            lblEN,
            0,
            1
        )

        tlp.Controls.Add(
            valueLabel,
            0,
            2
        )

        Return pnl

    End Function

    '========================================================
    ' PAYMENT BREAKDOWN
    '========================================================
    Private Sub CreatePaymentBreakdown()

        pnlPayment =
            CreateWhitePanel()

        pnlPayment.Margin =
            New Padding(
                0,
                0,
                0,
                4
            )

        pnlPayment.Padding =
            New Padding(
                14,
                10,
                14,
                10
            )

        tlpBottom.Controls.Add(
            pnlPayment,
            1,
            0
        )

        tlpPayment =
            New TableLayoutPanel()

        With tlpPayment

            .Dock =
                DockStyle.Fill

            .ColumnCount = 1
            .RowCount = 7

            .RowStyles.Add(
                New RowStyle(
                    SizeType.Absolute,
                    30
                )
            )

            .RowStyles.Add(
                New RowStyle(
                    SizeType.Absolute,
                    18
                )
            )

            For i As Integer = 2 To 6

                .RowStyles.Add(
                    New RowStyle(
                        SizeType.Percent,
                        20
                    )
                )

            Next

        End With

        pnlPayment.Controls.Add(
            tlpPayment
        )

        Dim lblTitle As New Label()

        With lblTitle

            .Dock =
                DockStyle.Fill

            .Text =
                "ပေးချေမှုအမျိုးအစား (Payment Breakdown)"

            .Font =
                New Font(
                    "Pyidaungsu",
                    9.5F,
                    FontStyle.Bold
                )

            .ForeColor =
                ColorSidebar

            .TextAlign =
                ContentAlignment.MiddleLeft

        End With

        tlpPayment.Controls.Add(
            lblTitle,
            0,
            0
        )

        Dim pnlBar =
            CreatePaymentBar()

        tlpPayment.Controls.Add(
            pnlBar,
            0,
            1
        )

        tlpPayment.Controls.Add(
            CreatePaymentRow(
                "● Cash",
                "1,250,000 Ks",
                lblCashPayment
            ),
            0,
            2
        )

        tlpPayment.Controls.Add(
            CreatePaymentRow(
                "● KPay",
                "350,000 Ks",
                lblKPayPayment
            ),
            0,
            3
        )

        tlpPayment.Controls.Add(
            CreatePaymentRow(
                "● CBPay",
                "150,000 Ks",
                lblCBPayPayment
            ),
            0,
            4
        )

        tlpPayment.Controls.Add(
            CreatePaymentRow(
                "● WaveMoney",
                "100,000 Ks",
                lblWavePayment
            ),
            0,
            5
        )

    End Sub

    Private Function CreatePaymentBar() As Panel

        Dim pnl As New Panel()

        pnl.Dock =
            DockStyle.Fill

        pnl.Margin =
            New Padding(
                0,
                3,
                0,
                3
            )

        Dim tlp As New TableLayoutPanel()

        With tlp

            .Dock =
                DockStyle.Fill

            .ColumnCount = 4
            .RowCount = 1

            .ColumnStyles.Add(
                New ColumnStyle(
                    SizeType.Percent,
                    65
                )
            )

            .ColumnStyles.Add(
                New ColumnStyle(
                    SizeType.Percent,
                    18
                )
            )

            .ColumnStyles.Add(
                New ColumnStyle(
                    SizeType.Percent,
                    10
                )
            )

            .ColumnStyles.Add(
                New ColumnStyle(
                    SizeType.Percent,
                    7
                )
            )

        End With

        pnl.Controls.Add(tlp)

        Dim colors() As Color = {
            ColorSidebar,
            ColorOrange,
            Color.Gold,
            Color.Crimson
        }

        For i As Integer = 0 To 3

            Dim p As New Panel()

            p.Dock =
                DockStyle.Fill

            p.Margin =
                New Padding(0)

            p.BackColor =
                colors(i)

            tlp.Controls.Add(
                p,
                i,
                0
            )

        Next

        Return pnl

    End Function

    Private Function CreatePaymentRow(
        title As String,
        value As String,
        ByRef valueLabel As Label
    ) As Control

        Dim tlp As New TableLayoutPanel()

        With tlp

            .Dock =
                DockStyle.Fill

            .ColumnCount = 2
            .RowCount = 1

            .ColumnStyles.Add(
                New ColumnStyle(
                    SizeType.Percent,
                    60
                )
            )

            .ColumnStyles.Add(
                New ColumnStyle(
                    SizeType.Percent,
                    40
                )
            )

        End With

        Dim lblTitle As New Label()

        With lblTitle

            .Dock =
                DockStyle.Fill

            .Text =
                title

            .Font =
                New Font(
                    "Segoe UI",
                    8.5F
                )

            .ForeColor =
                ColorTextDark

            .TextAlign =
                ContentAlignment.MiddleLeft

        End With

        valueLabel =
            New Label()

        With valueLabel

            .Dock =
                DockStyle.Fill

            .Text =
                value

            .Font =
                New Font(
                    "Segoe UI",
                    8.5F,
                    FontStyle.Bold
                )

            .ForeColor =
                ColorTextDark

            .TextAlign =
                ContentAlignment.MiddleRight

        End With

        tlp.Controls.Add(
            lblTitle,
            0,
            0
        )

        tlp.Controls.Add(
            valueLabel,
            1,
            0
        )

        Return tlp

    End Function

    '========================================================
    ' HELPERS
    '========================================================
    Private Function CreateWhitePanel() As Panel

        Dim pnl As New Panel()

        With pnl

            .Dock =
                DockStyle.Fill

            .BackColor =
                Color.White

            .BorderStyle =
                BorderStyle.FixedSingle

        End With

        Return pnl

    End Function

    Private Function CreateCaptionLabel(
        textValue As String
    ) As Label

        Dim lbl As New Label()

        With lbl

            .Dock =
                DockStyle.Fill

            .Text =
                textValue

            .Font =
                New Font(
                    "Pyidaungsu",
                    9.5F
                )

            .ForeColor =
                ColorTextDark

            .TextAlign =
                ContentAlignment.MiddleRight

            .Padding =
                New Padding(
                    0,
                    0,
                    12,
                    0
                )

        End With

        Return lbl

    End Function

    Private Function CreateValueLabel(
        textValue As String
    ) As Label

        Dim lbl As New Label()

        With lbl

            .Dock =
                DockStyle.Fill

            .Text =
                textValue

            .Font =
                New Font(
                    "Segoe UI",
                    9.5F
                )

            .ForeColor =
                ColorTextDark

            .TextAlign =
                ContentAlignment.MiddleLeft

        End With

        Return lbl

    End Function

    Private Function CreateMoneyValueLabel(
        textValue As String
    ) As Label

        Dim lbl As New Label()

        With lbl

            .Dock =
                DockStyle.Fill

            .Text =
                textValue

            .Font =
                New Font(
                    "Segoe UI",
                    9.5F,
                    FontStyle.Bold
                )

            .ForeColor =
                ColorTextDark

            .TextAlign =
                ContentAlignment.MiddleRight

            .Padding =
                New Padding(
                    0,
                    0,
                    8,
                    0
                )

        End With

        Return lbl

    End Function

    Private Function CreateCombo() As ComboBox

        Dim cbo As New ComboBox()

        With cbo

            .Dock =
                DockStyle.Fill

            .DropDownStyle =
                ComboBoxStyle.DropDownList

            .Font =
                New Font(
                    "Pyidaungsu",
                    9.0F
                )

            .Margin =
                New Padding(
                    3,
                    5,
                    3,
                    3
                )

        End With

        Return cbo

    End Function

    '========================================================
    ' PUBLIC DATA UPDATE METHODS
    ' API / SQL DATA ရပြီးမှ ဒီ Functions တွေခေါ်နိုင်တယ်
    '========================================================
    Public Sub SetShopName(
        value As String
    )

        lblOwnerTitle.Text =
            value

    End Sub

    Public Sub SetLoginAccount(
        value As String
    )

        lblAccountValue.Text =
            value

    End Sub

    Public Sub SetOpeningAmount(
        amount As Decimal
    )

        lblOpeningValue.Text =
            amount.ToString("#,##0")

    End Sub

    Public Sub SetClosingAmount(
        amount As Decimal
    )

        lblClosingValue.Text =
            amount.ToString("#,##0")

    End Sub

    Public Sub SetTodaySales(
        amount As Decimal
    )

        lblTodaySales.Text =
            amount.ToString("#,##0") &
            " Ks"

    End Sub

    Public Sub SetGrossProfit(
        amount As Decimal
    )

        lblGrossProfit.Text =
            amount.ToString("#,##0") &
            " Ks"

    End Sub

    Public Sub SetTotalIncome(
        amount As Decimal
    )

        lblTotalIncome.Text =
            amount.ToString("#,##0") &
            " Ks"

    End Sub

    Public Sub SetStockQuantity(
        qty As Decimal
    )

        lblStockQty.Text =
            qty.ToString("#,##0") &
            " Items"

    End Sub

    Public Sub SetInventoryCost(
        amount As Decimal
    )

        lblInventoryCost.Text =
            amount.ToString("#,##0") &
            " Ks"

    End Sub

    Public Sub SetCashBalance(
        amount As Decimal
    )

        lblCashBalance.Text =
            amount.ToString("#,##0") &
            " Ks"

    End Sub

    Public Sub SetBankBalance(
        amount As Decimal
    )

        lblBankBalance.Text =
            amount.ToString("#,##0") &
            " Ks"

    End Sub

    Public Sub SetPayable(
        amount As Decimal
    )

        lblPayable.Text =
            amount.ToString("#,##0") &
            " Ks"

    End Sub

    Public Sub SetReceivable(
        amount As Decimal
    )

        lblReceivable.Text =
            amount.ToString("#,##0") &
            " Ks"

    End Sub

    Public Sub SetRefund(
        amount As Decimal,
        pcs As Integer
    )

        lblRefund.Text =
            amount.ToString("#,##0") &
            " Ks     " &
            pcs.ToString() &
            " Pcs"

    End Sub

    Public Sub SetPaymentBreakdown(
        cash As Decimal,
        kpay As Decimal,
        cbpay As Decimal,
        wave As Decimal
    )

        lblCashPayment.Text =
            cash.ToString("#,##0") &
            " Ks"

        lblKPayPayment.Text =
            kpay.ToString("#,##0") &
            " Ks"

        lblCBPayPayment.Text =
            cbpay.ToString("#,##0") &
            " Ks"

        lblWavePayment.Text =
            wave.ToString("#,##0") &
            " Ks"

    End Sub

End Class