<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UCDeskboard_Owner
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.tlpDashboard = New System.Windows.Forms.TableLayoutPanel()
        Me.pnlOwnerArea = New System.Windows.Forms.Panel()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.cboDashboardStore = New System.Windows.Forms.ComboBox()
        Me.tlpSummary = New System.Windows.Forms.TableLayoutPanel()
        Me.pnlTotalIncome = New System.Windows.Forms.Panel()
        Me.lblCashTotal = New System.Windows.Forms.Label()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.lblBankTotal = New System.Windows.Forms.Label()
        Me.lblTodayTotalIncome = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.pnlGrossProfit = New System.Windows.Forms.Panel()
        Me.lblGrossProfit = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.pnlTodaySales = New System.Windows.Forms.Panel()
        Me.lblCreditSale = New System.Windows.Forms.Label()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.lblCashSale = New System.Windows.Forms.Label()
        Me.lblTodaySales = New System.Windows.Forms.Label()
        Me.lblTodaySalesTitle = New System.Windows.Forms.Label()
        Me.tlpKPI = New System.Windows.Forms.TableLayoutPanel()
        Me.pnlTotal = New System.Windows.Forms.Panel()
        Me.lblTotalBalance = New System.Windows.Forms.Label()
        Me.Label32 = New System.Windows.Forms.Label()
        Me.Label33 = New System.Windows.Forms.Label()
        Me.pnlRefund = New System.Windows.Forms.Panel()
        Me.lblRefundQty = New System.Windows.Forms.Label()
        Me.lblRefundAmt = New System.Windows.Forms.Label()
        Me.Label29 = New System.Windows.Forms.Label()
        Me.Label30 = New System.Windows.Forms.Label()
        Me.pnlReceivable = New System.Windows.Forms.Panel()
        Me.lblTotalReceivable = New System.Windows.Forms.Label()
        Me.Label26 = New System.Windows.Forms.Label()
        Me.Label27 = New System.Windows.Forms.Label()
        Me.pnlPayable = New System.Windows.Forms.Panel()
        Me.lblTotalPayable = New System.Windows.Forms.Label()
        Me.Label23 = New System.Windows.Forms.Label()
        Me.Label24 = New System.Windows.Forms.Label()
        Me.pnlBank = New System.Windows.Forms.Panel()
        Me.lblBankBalance = New System.Windows.Forms.Label()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.pnlCash = New System.Windows.Forms.Panel()
        Me.lblCashBalance = New System.Windows.Forms.Label()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.pnlInventory = New System.Windows.Forms.Panel()
        Me.lblInventoryCost = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.pnlStock = New System.Windows.Forms.Panel()
        Me.lblTotalStockQty = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.flpPayment = New System.Windows.Forms.FlowLayoutPanel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label34 = New System.Windows.Forms.Label()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.tlpDashboard.SuspendLayout()
        Me.pnlHeader.SuspendLayout()
        Me.tlpSummary.SuspendLayout()
        Me.pnlTotalIncome.SuspendLayout()
        Me.pnlGrossProfit.SuspendLayout()
        Me.pnlTodaySales.SuspendLayout()
        Me.tlpKPI.SuspendLayout()
        Me.pnlTotal.SuspendLayout()
        Me.pnlRefund.SuspendLayout()
        Me.pnlReceivable.SuspendLayout()
        Me.pnlPayable.SuspendLayout()
        Me.pnlBank.SuspendLayout()
        Me.pnlCash.SuspendLayout()
        Me.pnlInventory.SuspendLayout()
        Me.pnlStock.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.Panel6.SuspendLayout()
        Me.SuspendLayout()
        '
        'tlpDashboard
        '
        Me.tlpDashboard.BackColor = System.Drawing.Color.White
        Me.tlpDashboard.ColumnCount = 2
        Me.tlpDashboard.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 65.0!))
        Me.tlpDashboard.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35.0!))
        Me.tlpDashboard.Controls.Add(Me.Panel6, 0, 1)
        Me.tlpDashboard.Controls.Add(Me.pnlHeader, 0, 0)
        Me.tlpDashboard.Controls.Add(Me.tlpSummary, 1, 1)
        Me.tlpDashboard.Controls.Add(Me.tlpKPI, 0, 2)
        Me.tlpDashboard.Controls.Add(Me.Panel2, 1, 2)
        Me.tlpDashboard.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpDashboard.Location = New System.Drawing.Point(0, 0)
        Me.tlpDashboard.Margin = New System.Windows.Forms.Padding(0)
        Me.tlpDashboard.Name = "tlpDashboard"
        Me.tlpDashboard.RowCount = 3
        Me.tlpDashboard.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 70.0!))
        Me.tlpDashboard.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 52.0!))
        Me.tlpDashboard.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 48.0!))
        Me.tlpDashboard.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tlpDashboard.Size = New System.Drawing.Size(1800, 900)
        Me.tlpDashboard.TabIndex = 3433
        '
        'pnlOwnerArea
        '
        Me.pnlOwnerArea.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlOwnerArea.BackColor = System.Drawing.Color.White
        Me.pnlOwnerArea.Location = New System.Drawing.Point(2, 2)
        Me.pnlOwnerArea.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.pnlOwnerArea.Name = "pnlOwnerArea"
        Me.pnlOwnerArea.Padding = New System.Windows.Forms.Padding(10)
        Me.pnlOwnerArea.Size = New System.Drawing.Size(1158, 423)
        Me.pnlOwnerArea.TabIndex = 3433
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.tlpDashboard.SetColumnSpan(Me.pnlHeader, 2)
        Me.pnlHeader.Controls.Add(Me.Label2)
        Me.pnlHeader.Controls.Add(Me.Label1)
        Me.pnlHeader.Controls.Add(Me.cboDashboardStore)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlHeader.Location = New System.Drawing.Point(3, 3)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(1794, 64)
        Me.pnlHeader.TabIndex = 3434
        '
        'cboDashboardStore
        '
        Me.cboDashboardStore.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cboDashboardStore.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboDashboardStore.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboDashboardStore.BackColor = System.Drawing.Color.FromArgb(CType(CType(215, Byte), Integer), CType(CType(215, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.cboDashboardStore.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboDashboardStore.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboDashboardStore.ForeColor = System.Drawing.Color.Black
        Me.cboDashboardStore.FormattingEnabled = True
        Me.cboDashboardStore.Location = New System.Drawing.Point(1621, 16)
        Me.cboDashboardStore.Name = "cboDashboardStore"
        Me.cboDashboardStore.Size = New System.Drawing.Size(161, 34)
        Me.cboDashboardStore.TabIndex = 3326
        '
        'tlpSummary
        '
        Me.tlpSummary.ColumnCount = 1
        Me.tlpSummary.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.tlpSummary.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.tlpSummary.Controls.Add(Me.pnlTotalIncome, 0, 2)
        Me.tlpSummary.Controls.Add(Me.pnlGrossProfit, 0, 1)
        Me.tlpSummary.Controls.Add(Me.pnlTodaySales, 0, 0)
        Me.tlpSummary.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpSummary.Location = New System.Drawing.Point(1172, 72)
        Me.tlpSummary.Margin = New System.Windows.Forms.Padding(2)
        Me.tlpSummary.Name = "tlpSummary"
        Me.tlpSummary.RowCount = 3
        Me.tlpSummary.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.tlpSummary.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.tlpSummary.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.tlpSummary.Size = New System.Drawing.Size(626, 427)
        Me.tlpSummary.TabIndex = 3435
        '
        'pnlTotalIncome
        '
        Me.pnlTotalIncome.BackColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(105, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pnlTotalIncome.Controls.Add(Me.lblCashTotal)
        Me.pnlTotalIncome.Controls.Add(Me.Panel4)
        Me.pnlTotalIncome.Controls.Add(Me.lblBankTotal)
        Me.pnlTotalIncome.Controls.Add(Me.lblTodayTotalIncome)
        Me.pnlTotalIncome.Controls.Add(Me.Label10)
        Me.pnlTotalIncome.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlTotalIncome.Location = New System.Drawing.Point(0, 284)
        Me.pnlTotalIncome.Margin = New System.Windows.Forms.Padding(0)
        Me.pnlTotalIncome.Name = "pnlTotalIncome"
        Me.pnlTotalIncome.Padding = New System.Windows.Forms.Padding(15)
        Me.pnlTotalIncome.Size = New System.Drawing.Size(626, 143)
        Me.pnlTotalIncome.TabIndex = 2
        '
        'lblCashTotal
        '
        Me.lblCashTotal.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblCashTotal.AutoSize = True
        Me.lblCashTotal.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblCashTotal.ForeColor = System.Drawing.Color.Gainsboro
        Me.lblCashTotal.Location = New System.Drawing.Point(31, 108)
        Me.lblCashTotal.Name = "lblCashTotal"
        Me.lblCashTotal.Size = New System.Drawing.Size(28, 15)
        Me.lblCashTotal.TabIndex = 11
        Me.lblCashTotal.Text = "0 Ks"
        '
        'Panel4
        '
        Me.Panel4.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel4.BackColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.Panel4.Location = New System.Drawing.Point(12, 87)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(602, 1)
        Me.Panel4.TabIndex = 6
        '
        'lblBankTotal
        '
        Me.lblBankTotal.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblBankTotal.AutoSize = True
        Me.lblBankTotal.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblBankTotal.ForeColor = System.Drawing.Color.Gainsboro
        Me.lblBankTotal.Location = New System.Drawing.Point(467, 108)
        Me.lblBankTotal.Name = "lblBankTotal"
        Me.lblBankTotal.Size = New System.Drawing.Size(28, 15)
        Me.lblBankTotal.TabIndex = 11
        Me.lblBankTotal.Text = "0 Ks"
        '
        'lblTodayTotalIncome
        '
        Me.lblTodayTotalIncome.AutoSize = True
        Me.lblTodayTotalIncome.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTodayTotalIncome.ForeColor = System.Drawing.Color.White
        Me.lblTodayTotalIncome.Location = New System.Drawing.Point(18, 46)
        Me.lblTodayTotalIncome.Name = "lblTodayTotalIncome"
        Me.lblTodayTotalIncome.Size = New System.Drawing.Size(48, 25)
        Me.lblTodayTotalIncome.TabIndex = 4
        Me.lblTodayTotalIncome.Text = "0 Ks"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.White
        Me.Label10.Location = New System.Drawing.Point(18, 15)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(279, 26)
        Me.Label10.TabIndex = 3
        Me.Label10.Text = "ယနေ့ စုစုပေါင်းဝင်ငွေ (Today Total Income)"
        '
        'pnlGrossProfit
        '
        Me.pnlGrossProfit.BackColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(105, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pnlGrossProfit.Controls.Add(Me.lblGrossProfit)
        Me.pnlGrossProfit.Controls.Add(Me.Label7)
        Me.pnlGrossProfit.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlGrossProfit.Location = New System.Drawing.Point(0, 142)
        Me.pnlGrossProfit.Margin = New System.Windows.Forms.Padding(0, 0, 0, 2)
        Me.pnlGrossProfit.Name = "pnlGrossProfit"
        Me.pnlGrossProfit.Padding = New System.Windows.Forms.Padding(15)
        Me.pnlGrossProfit.Size = New System.Drawing.Size(626, 140)
        Me.pnlGrossProfit.TabIndex = 1
        '
        'lblGrossProfit
        '
        Me.lblGrossProfit.AutoSize = True
        Me.lblGrossProfit.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblGrossProfit.ForeColor = System.Drawing.Color.White
        Me.lblGrossProfit.Location = New System.Drawing.Point(18, 81)
        Me.lblGrossProfit.Name = "lblGrossProfit"
        Me.lblGrossProfit.Size = New System.Drawing.Size(48, 25)
        Me.lblGrossProfit.TabIndex = 4
        Me.lblGrossProfit.Text = "0 Ks"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.White
        Me.Label7.Location = New System.Drawing.Point(18, 8)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(246, 26)
        Me.Label7.TabIndex = 3
        Me.Label7.Text = "ယနေ့ အမြတ်ငွေ (Gross Profit Margin)"
        '
        'pnlTodaySales
        '
        Me.pnlTodaySales.BackColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(105, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pnlTodaySales.Controls.Add(Me.lblCreditSale)
        Me.pnlTodaySales.Controls.Add(Me.Panel3)
        Me.pnlTodaySales.Controls.Add(Me.lblCashSale)
        Me.pnlTodaySales.Controls.Add(Me.lblTodaySales)
        Me.pnlTodaySales.Controls.Add(Me.lblTodaySalesTitle)
        Me.pnlTodaySales.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlTodaySales.Location = New System.Drawing.Point(0, 0)
        Me.pnlTodaySales.Margin = New System.Windows.Forms.Padding(0, 0, 0, 2)
        Me.pnlTodaySales.Name = "pnlTodaySales"
        Me.pnlTodaySales.Padding = New System.Windows.Forms.Padding(15)
        Me.pnlTodaySales.Size = New System.Drawing.Size(626, 140)
        Me.pnlTodaySales.TabIndex = 0
        '
        'lblCreditSale
        '
        Me.lblCreditSale.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCreditSale.ForeColor = System.Drawing.Color.Gainsboro
        Me.lblCreditSale.Location = New System.Drawing.Point(425, 110)
        Me.lblCreditSale.Name = "lblCreditSale"
        Me.lblCreditSale.Size = New System.Drawing.Size(195, 15)
        Me.lblCreditSale.TabIndex = 6
        Me.lblCreditSale.Text = "Credit Sale: 0 "
        Me.lblCreditSale.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Panel3
        '
        Me.Panel3.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel3.BackColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.Panel3.Location = New System.Drawing.Point(12, 88)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(602, 1)
        Me.Panel3.TabIndex = 5
        '
        'lblCashSale
        '
        Me.lblCashSale.AutoSize = True
        Me.lblCashSale.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCashSale.ForeColor = System.Drawing.Color.Gainsboro
        Me.lblCashSale.Location = New System.Drawing.Point(16, 108)
        Me.lblCashSale.Name = "lblCashSale"
        Me.lblCashSale.Size = New System.Drawing.Size(75, 15)
        Me.lblCashSale.TabIndex = 2
        Me.lblCashSale.Text = "Cash Sale: 0  "
        '
        'lblTodaySales
        '
        Me.lblTodaySales.AutoSize = True
        Me.lblTodaySales.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTodaySales.ForeColor = System.Drawing.Color.White
        Me.lblTodaySales.Location = New System.Drawing.Point(15, 52)
        Me.lblTodaySales.Name = "lblTodaySales"
        Me.lblTodaySales.Size = New System.Drawing.Size(48, 25)
        Me.lblTodaySales.TabIndex = 1
        Me.lblTodaySales.Text = "0 Ks"
        '
        'lblTodaySalesTitle
        '
        Me.lblTodaySalesTitle.AutoSize = True
        Me.lblTodaySalesTitle.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTodaySalesTitle.ForeColor = System.Drawing.Color.White
        Me.lblTodaySalesTitle.Location = New System.Drawing.Point(15, 10)
        Me.lblTodaySalesTitle.Name = "lblTodaySalesTitle"
        Me.lblTodaySalesTitle.Size = New System.Drawing.Size(263, 26)
        Me.lblTodaySalesTitle.TabIndex = 0
        Me.lblTodaySalesTitle.Text = "ယနေ့ ရောင်းရငွေ (Today Sales Revenue)"
        '
        'tlpKPI
        '
        Me.tlpKPI.ColumnCount = 4
        Me.tlpKPI.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlpKPI.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlpKPI.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlpKPI.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlpKPI.Controls.Add(Me.pnlTotal, 3, 1)
        Me.tlpKPI.Controls.Add(Me.pnlRefund, 2, 1)
        Me.tlpKPI.Controls.Add(Me.pnlReceivable, 1, 1)
        Me.tlpKPI.Controls.Add(Me.pnlPayable, 0, 1)
        Me.tlpKPI.Controls.Add(Me.pnlBank, 3, 0)
        Me.tlpKPI.Controls.Add(Me.pnlCash, 2, 0)
        Me.tlpKPI.Controls.Add(Me.pnlInventory, 1, 0)
        Me.tlpKPI.Controls.Add(Me.pnlStock, 0, 0)
        Me.tlpKPI.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpKPI.Location = New System.Drawing.Point(2, 503)
        Me.tlpKPI.Margin = New System.Windows.Forms.Padding(2)
        Me.tlpKPI.Name = "tlpKPI"
        Me.tlpKPI.RowCount = 2
        Me.tlpKPI.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.tlpKPI.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.tlpKPI.Size = New System.Drawing.Size(1166, 395)
        Me.tlpKPI.TabIndex = 3436
        '
        'pnlTotal
        '
        Me.pnlTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlTotal.Controls.Add(Me.lblTotalBalance)
        Me.pnlTotal.Controls.Add(Me.Label32)
        Me.pnlTotal.Controls.Add(Me.Label33)
        Me.pnlTotal.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlTotal.Location = New System.Drawing.Point(875, 199)
        Me.pnlTotal.Margin = New System.Windows.Forms.Padding(2)
        Me.pnlTotal.Name = "pnlTotal"
        Me.pnlTotal.Padding = New System.Windows.Forms.Padding(10)
        Me.pnlTotal.Size = New System.Drawing.Size(289, 194)
        Me.pnlTotal.TabIndex = 8
        '
        'lblTotalBalance
        '
        Me.lblTotalBalance.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblTotalBalance.AutoSize = True
        Me.lblTotalBalance.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalBalance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(105, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.lblTotalBalance.Location = New System.Drawing.Point(15, 164)
        Me.lblTotalBalance.Name = "lblTotalBalance"
        Me.lblTotalBalance.Size = New System.Drawing.Size(39, 20)
        Me.lblTotalBalance.TabIndex = 11
        Me.lblTotalBalance.Text = "0 Ks"
        '
        'Label32
        '
        Me.Label32.AutoSize = True
        Me.Label32.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label32.ForeColor = System.Drawing.Color.Gray
        Me.Label32.Location = New System.Drawing.Point(15, 47)
        Me.Label32.Name = "Label32"
        Me.Label32.Size = New System.Drawing.Size(84, 17)
        Me.Label32.TabIndex = 10
        Me.Label32.Text = "Total Balance"
        '
        'Label33
        '
        Me.Label33.AutoSize = True
        Me.Label33.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label33.ForeColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.Label33.Location = New System.Drawing.Point(15, 9)
        Me.Label33.Name = "Label33"
        Me.Label33.Size = New System.Drawing.Size(138, 30)
        Me.Label33.TabIndex = 9
        Me.Label33.Text = "စုစုပေါင်းလက်ကျန်"
        '
        'pnlRefund
        '
        Me.pnlRefund.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlRefund.Controls.Add(Me.lblRefundQty)
        Me.pnlRefund.Controls.Add(Me.lblRefundAmt)
        Me.pnlRefund.Controls.Add(Me.Label29)
        Me.pnlRefund.Controls.Add(Me.Label30)
        Me.pnlRefund.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlRefund.Location = New System.Drawing.Point(584, 199)
        Me.pnlRefund.Margin = New System.Windows.Forms.Padding(2)
        Me.pnlRefund.Name = "pnlRefund"
        Me.pnlRefund.Padding = New System.Windows.Forms.Padding(10)
        Me.pnlRefund.Size = New System.Drawing.Size(287, 194)
        Me.pnlRefund.TabIndex = 7
        '
        'lblRefundQty
        '
        Me.lblRefundQty.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblRefundQty.AutoSize = True
        Me.lblRefundQty.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRefundQty.ForeColor = System.Drawing.Color.Red
        Me.lblRefundQty.Location = New System.Drawing.Point(165, 164)
        Me.lblRefundQty.Name = "lblRefundQty"
        Me.lblRefundQty.Size = New System.Drawing.Size(49, 20)
        Me.lblRefundQty.TabIndex = 12
        Me.lblRefundQty.Text = " 0 Pcs"
        '
        'lblRefundAmt
        '
        Me.lblRefundAmt.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblRefundAmt.AutoSize = True
        Me.lblRefundAmt.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRefundAmt.ForeColor = System.Drawing.Color.Red
        Me.lblRefundAmt.Location = New System.Drawing.Point(15, 164)
        Me.lblRefundAmt.Name = "lblRefundAmt"
        Me.lblRefundAmt.Size = New System.Drawing.Size(39, 20)
        Me.lblRefundAmt.TabIndex = 11
        Me.lblRefundAmt.Text = "0 Ks"
        '
        'Label29
        '
        Me.Label29.AutoSize = True
        Me.Label29.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label29.ForeColor = System.Drawing.Color.Gray
        Me.Label29.Location = New System.Drawing.Point(15, 47)
        Me.Label29.Name = "Label29"
        Me.Label29.Size = New System.Drawing.Size(49, 17)
        Me.Label29.TabIndex = 10
        Me.Label29.Text = "Refund"
        '
        'Label30
        '
        Me.Label30.AutoSize = True
        Me.Label30.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label30.ForeColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.Label30.Location = New System.Drawing.Point(15, 9)
        Me.Label30.Name = "Label30"
        Me.Label30.Size = New System.Drawing.Size(133, 30)
        Me.Label30.TabIndex = 9
        Me.Label30.Text = "ပြန်အမ်း / Refund"
        '
        'pnlReceivable
        '
        Me.pnlReceivable.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlReceivable.Controls.Add(Me.lblTotalReceivable)
        Me.pnlReceivable.Controls.Add(Me.Label26)
        Me.pnlReceivable.Controls.Add(Me.Label27)
        Me.pnlReceivable.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlReceivable.Location = New System.Drawing.Point(293, 199)
        Me.pnlReceivable.Margin = New System.Windows.Forms.Padding(2)
        Me.pnlReceivable.Name = "pnlReceivable"
        Me.pnlReceivable.Padding = New System.Windows.Forms.Padding(10)
        Me.pnlReceivable.Size = New System.Drawing.Size(287, 194)
        Me.pnlReceivable.TabIndex = 6
        '
        'lblTotalReceivable
        '
        Me.lblTotalReceivable.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblTotalReceivable.AutoSize = True
        Me.lblTotalReceivable.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalReceivable.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(105, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.lblTotalReceivable.Location = New System.Drawing.Point(15, 164)
        Me.lblTotalReceivable.Name = "lblTotalReceivable"
        Me.lblTotalReceivable.Size = New System.Drawing.Size(62, 20)
        Me.lblTotalReceivable.TabIndex = 11
        Me.lblTotalReceivable.Text = "0 Items"
        '
        'Label26
        '
        Me.Label26.AutoSize = True
        Me.Label26.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label26.ForeColor = System.Drawing.Color.Gray
        Me.Label26.Location = New System.Drawing.Point(15, 47)
        Me.Label26.Name = "Label26"
        Me.Label26.Size = New System.Drawing.Size(106, 17)
        Me.Label26.TabIndex = 10
        Me.Label26.Text = " Total Receivable"
        '
        'Label27
        '
        Me.Label27.AutoSize = True
        Me.Label27.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label27.ForeColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.Label27.Location = New System.Drawing.Point(15, 9)
        Me.Label27.Name = "Label27"
        Me.Label27.Size = New System.Drawing.Size(56, 30)
        Me.Label27.TabIndex = 9
        Me.Label27.Text = "ရရန်ရှိ"
        '
        'pnlPayable
        '
        Me.pnlPayable.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlPayable.Controls.Add(Me.lblTotalPayable)
        Me.pnlPayable.Controls.Add(Me.Label23)
        Me.pnlPayable.Controls.Add(Me.Label24)
        Me.pnlPayable.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlPayable.Location = New System.Drawing.Point(2, 199)
        Me.pnlPayable.Margin = New System.Windows.Forms.Padding(2)
        Me.pnlPayable.Name = "pnlPayable"
        Me.pnlPayable.Padding = New System.Windows.Forms.Padding(10)
        Me.pnlPayable.Size = New System.Drawing.Size(287, 194)
        Me.pnlPayable.TabIndex = 5
        '
        'lblTotalPayable
        '
        Me.lblTotalPayable.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblTotalPayable.AutoSize = True
        Me.lblTotalPayable.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalPayable.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(105, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.lblTotalPayable.Location = New System.Drawing.Point(15, 164)
        Me.lblTotalPayable.Name = "lblTotalPayable"
        Me.lblTotalPayable.Size = New System.Drawing.Size(39, 20)
        Me.lblTotalPayable.TabIndex = 11
        Me.lblTotalPayable.Text = "0 Ks"
        '
        'Label23
        '
        Me.Label23.AutoSize = True
        Me.Label23.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label23.ForeColor = System.Drawing.Color.Gray
        Me.Label23.Location = New System.Drawing.Point(15, 47)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(85, 17)
        Me.Label23.TabIndex = 10
        Me.Label23.Text = "Total Payable"
        '
        'Label24
        '
        Me.Label24.AutoSize = True
        Me.Label24.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label24.ForeColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.Label24.Location = New System.Drawing.Point(15, 9)
        Me.Label24.Name = "Label24"
        Me.Label24.Size = New System.Drawing.Size(70, 30)
        Me.Label24.TabIndex = 9
        Me.Label24.Text = "ပေးရန်ရှိ"
        '
        'pnlBank
        '
        Me.pnlBank.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlBank.Controls.Add(Me.lblBankBalance)
        Me.pnlBank.Controls.Add(Me.Label20)
        Me.pnlBank.Controls.Add(Me.Label21)
        Me.pnlBank.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlBank.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(105, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.pnlBank.Location = New System.Drawing.Point(875, 2)
        Me.pnlBank.Margin = New System.Windows.Forms.Padding(2)
        Me.pnlBank.Name = "pnlBank"
        Me.pnlBank.Padding = New System.Windows.Forms.Padding(10)
        Me.pnlBank.Size = New System.Drawing.Size(289, 193)
        Me.pnlBank.TabIndex = 4
        '
        'lblBankBalance
        '
        Me.lblBankBalance.AutoSize = True
        Me.lblBankBalance.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Bold)
        Me.lblBankBalance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(105, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.lblBankBalance.Location = New System.Drawing.Point(15, 163)
        Me.lblBankBalance.Name = "lblBankBalance"
        Me.lblBankBalance.Size = New System.Drawing.Size(39, 20)
        Me.lblBankBalance.TabIndex = 8
        Me.lblBankBalance.Text = "0 Ks"
        Me.lblBankBalance.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label20.ForeColor = System.Drawing.Color.Gray
        Me.Label20.Location = New System.Drawing.Point(15, 46)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(83, 17)
        Me.Label20.TabIndex = 10
        Me.Label20.Text = "Bank Balance"
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label21.ForeColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.Label21.Location = New System.Drawing.Point(15, 8)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(117, 30)
        Me.Label21.TabIndex = 9
        Me.Label21.Text = "ဘဏ်လက်ကျန်"
        '
        'pnlCash
        '
        Me.pnlCash.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlCash.Controls.Add(Me.lblCashBalance)
        Me.pnlCash.Controls.Add(Me.Label17)
        Me.pnlCash.Controls.Add(Me.Label18)
        Me.pnlCash.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlCash.Location = New System.Drawing.Point(584, 2)
        Me.pnlCash.Margin = New System.Windows.Forms.Padding(2)
        Me.pnlCash.Name = "pnlCash"
        Me.pnlCash.Padding = New System.Windows.Forms.Padding(10)
        Me.pnlCash.Size = New System.Drawing.Size(287, 193)
        Me.pnlCash.TabIndex = 3
        '
        'lblCashBalance
        '
        Me.lblCashBalance.AutoSize = True
        Me.lblCashBalance.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Bold)
        Me.lblCashBalance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(105, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.lblCashBalance.Location = New System.Drawing.Point(15, 163)
        Me.lblCashBalance.Name = "lblCashBalance"
        Me.lblCashBalance.Size = New System.Drawing.Size(39, 20)
        Me.lblCashBalance.TabIndex = 7
        Me.lblCashBalance.Text = "0 Ks"
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.ForeColor = System.Drawing.Color.Gray
        Me.Label17.Location = New System.Drawing.Point(15, 46)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(84, 17)
        Me.Label17.TabIndex = 10
        Me.Label17.Text = "Cash Balance"
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label18.ForeColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.Label18.Location = New System.Drawing.Point(15, 8)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(130, 30)
        Me.Label18.TabIndex = 9
        Me.Label18.Text = "ငွေသားလက်ကျန်"
        '
        'pnlInventory
        '
        Me.pnlInventory.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlInventory.Controls.Add(Me.lblInventoryCost)
        Me.pnlInventory.Controls.Add(Me.Label14)
        Me.pnlInventory.Controls.Add(Me.Label15)
        Me.pnlInventory.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlInventory.Location = New System.Drawing.Point(293, 2)
        Me.pnlInventory.Margin = New System.Windows.Forms.Padding(2)
        Me.pnlInventory.Name = "pnlInventory"
        Me.pnlInventory.Padding = New System.Windows.Forms.Padding(10)
        Me.pnlInventory.Size = New System.Drawing.Size(287, 193)
        Me.pnlInventory.TabIndex = 2
        '
        'lblInventoryCost
        '
        Me.lblInventoryCost.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblInventoryCost.AutoSize = True
        Me.lblInventoryCost.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblInventoryCost.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(105, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.lblInventoryCost.Location = New System.Drawing.Point(15, 163)
        Me.lblInventoryCost.Name = "lblInventoryCost"
        Me.lblInventoryCost.Size = New System.Drawing.Size(39, 20)
        Me.lblInventoryCost.TabIndex = 11
        Me.lblInventoryCost.Text = "0 Ks"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.ForeColor = System.Drawing.Color.Gray
        Me.Label14.Location = New System.Drawing.Point(15, 46)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(91, 17)
        Me.Label14.TabIndex = 10
        Me.Label14.Text = "Inventory Cost"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.ForeColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.Label15.Location = New System.Drawing.Point(15, 8)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(132, 30)
        Me.Label15.TabIndex = 9
        Me.Label15.Text = " ကုန်ပစ္စည်းတန်ဖိုး"
        '
        'pnlStock
        '
        Me.pnlStock.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlStock.Controls.Add(Me.lblTotalStockQty)
        Me.pnlStock.Controls.Add(Me.Label11)
        Me.pnlStock.Controls.Add(Me.Label12)
        Me.pnlStock.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlStock.Location = New System.Drawing.Point(2, 2)
        Me.pnlStock.Margin = New System.Windows.Forms.Padding(2)
        Me.pnlStock.Name = "pnlStock"
        Me.pnlStock.Padding = New System.Windows.Forms.Padding(10)
        Me.pnlStock.Size = New System.Drawing.Size(287, 193)
        Me.pnlStock.TabIndex = 1
        '
        'lblTotalStockQty
        '
        Me.lblTotalStockQty.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblTotalStockQty.AutoSize = True
        Me.lblTotalStockQty.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalStockQty.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(105, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.lblTotalStockQty.Location = New System.Drawing.Point(15, 165)
        Me.lblTotalStockQty.Name = "lblTotalStockQty"
        Me.lblTotalStockQty.Size = New System.Drawing.Size(62, 20)
        Me.lblTotalStockQty.TabIndex = 8
        Me.lblTotalStockQty.Text = "0 Items"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.ForeColor = System.Drawing.Color.Gray
        Me.Label11.Location = New System.Drawing.Point(15, 48)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(123, 17)
        Me.Label11.TabIndex = 7
        Me.Label11.Text = "Total Stock Quantity"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.ForeColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.Label12.Location = New System.Drawing.Point(15, 10)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(142, 30)
        Me.Label12.TabIndex = 6
        Me.Label12.Text = "ကုန်ပစ္စည်းစုစုပေါင်း"
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.FromArgb(CType(CType(215, Byte), Integer), CType(CType(215, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.Panel2.Controls.Add(Me.flpPayment)
        Me.Panel2.Controls.Add(Me.Panel1)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(1173, 504)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(624, 393)
        Me.Panel2.TabIndex = 3437
        '
        'flpPayment
        '
        Me.flpPayment.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.flpPayment.AutoScroll = True
        Me.flpPayment.BackColor = System.Drawing.Color.White
        Me.flpPayment.FlowDirection = System.Windows.Forms.FlowDirection.TopDown
        Me.flpPayment.Location = New System.Drawing.Point(1, 70)
        Me.flpPayment.Name = "flpPayment"
        Me.flpPayment.Size = New System.Drawing.Size(622, 321)
        Me.flpPayment.TabIndex = 3437
        Me.flpPayment.WrapContents = False
        '
        'Panel1
        '
        Me.Panel1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel1.BackColor = System.Drawing.Color.White
        Me.Panel1.Controls.Add(Me.Label34)
        Me.Panel1.Controls.Add(Me.Panel5)
        Me.Panel1.Location = New System.Drawing.Point(1, 1)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(622, 70)
        Me.Panel1.TabIndex = 0
        '
        'Label34
        '
        Me.Label34.AutoSize = True
        Me.Label34.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label34.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(105, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.Label34.Location = New System.Drawing.Point(17, 19)
        Me.Label34.Name = "Label34"
        Me.Label34.Size = New System.Drawing.Size(274, 26)
        Me.Label34.TabIndex = 11
        Me.Label34.Text = "ပေးချေမှုအမျိုးအစား (Payment Breakdown)"
        '
        'Panel5
        '
        Me.Panel5.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel5.BackColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.Panel5.ForeColor = System.Drawing.Color.Gray
        Me.Panel5.Location = New System.Drawing.Point(17, 59)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(594, 1)
        Me.Panel5.TabIndex = 12
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(105, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(20, 12)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(125, 30)
        Me.Label1.TabIndex = 3327
        Me.Label1.Text = "ပိုင်ရှင်ကြည့်ရှုရန်"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Gray
        Me.Label2.Location = New System.Drawing.Point(22, 46)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(295, 13)
        Me.Label2.TabIndex = 3328
        Me.Label2.Text = "Owner Overview Dashboard - Real-time POS monitoring"
        '
        'Panel6
        '
        Me.Panel6.BackColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.Panel6.Controls.Add(Me.pnlOwnerArea)
        Me.Panel6.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel6.Location = New System.Drawing.Point(4, 72)
        Me.Panel6.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.Panel6.Name = "Panel6"
        Me.Panel6.Padding = New System.Windows.Forms.Padding(10)
        Me.Panel6.Size = New System.Drawing.Size(1162, 427)
        Me.Panel6.TabIndex = 3438
        '
        'UCDeskboard_Owner
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 26.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.Controls.Add(Me.tlpDashboard)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.Name = "UCDeskboard_Owner"
        Me.Size = New System.Drawing.Size(1800, 900)
        Me.tlpDashboard.ResumeLayout(False)
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.tlpSummary.ResumeLayout(False)
        Me.pnlTotalIncome.ResumeLayout(False)
        Me.pnlTotalIncome.PerformLayout()
        Me.pnlGrossProfit.ResumeLayout(False)
        Me.pnlGrossProfit.PerformLayout()
        Me.pnlTodaySales.ResumeLayout(False)
        Me.pnlTodaySales.PerformLayout()
        Me.tlpKPI.ResumeLayout(False)
        Me.pnlTotal.ResumeLayout(False)
        Me.pnlTotal.PerformLayout()
        Me.pnlRefund.ResumeLayout(False)
        Me.pnlRefund.PerformLayout()
        Me.pnlReceivable.ResumeLayout(False)
        Me.pnlReceivable.PerformLayout()
        Me.pnlPayable.ResumeLayout(False)
        Me.pnlPayable.PerformLayout()
        Me.pnlBank.ResumeLayout(False)
        Me.pnlBank.PerformLayout()
        Me.pnlCash.ResumeLayout(False)
        Me.pnlCash.PerformLayout()
        Me.pnlInventory.ResumeLayout(False)
        Me.pnlInventory.PerformLayout()
        Me.pnlStock.ResumeLayout(False)
        Me.pnlStock.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel6.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents tlpDashboard As TableLayoutPanel
    Friend WithEvents Panel5 As Panel
    Friend WithEvents Label34 As Label
    Friend WithEvents pnlOwnerArea As Panel
    Friend WithEvents pnlHeader As Panel
    Friend WithEvents tlpSummary As TableLayoutPanel
    Friend WithEvents pnlTotalIncome As Panel
    Friend WithEvents Panel4 As Panel
    Friend WithEvents lblTodayTotalIncome As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents pnlGrossProfit As Panel
    Friend WithEvents lblGrossProfit As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents pnlTodaySales As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents lblCashSale As Label
    Friend WithEvents lblTodaySales As Label
    Friend WithEvents lblTodaySalesTitle As Label
    Friend WithEvents tlpKPI As TableLayoutPanel
    Friend WithEvents pnlTotal As Panel
    Friend WithEvents lblTotalBalance As Label
    Friend WithEvents Label32 As Label
    Friend WithEvents Label33 As Label
    Friend WithEvents pnlRefund As Panel
    Friend WithEvents lblRefundAmt As Label
    Friend WithEvents Label29 As Label
    Friend WithEvents Label30 As Label
    Friend WithEvents pnlReceivable As Panel
    Friend WithEvents lblTotalReceivable As Label
    Friend WithEvents Label26 As Label
    Friend WithEvents Label27 As Label
    Friend WithEvents pnlPayable As Panel
    Friend WithEvents lblTotalPayable As Label
    Friend WithEvents Label23 As Label
    Friend WithEvents Label24 As Label
    Friend WithEvents pnlBank As Panel
    Friend WithEvents lblBankTotal As Label
    Friend WithEvents Label20 As Label
    Friend WithEvents Label21 As Label
    Friend WithEvents pnlCash As Panel
    Friend WithEvents lblCashTotal As Label
    Friend WithEvents Label17 As Label
    Friend WithEvents Label18 As Label
    Friend WithEvents pnlInventory As Panel
    Friend WithEvents lblInventoryCost As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents pnlStock As Panel
    Friend WithEvents lblTotalStockQty As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents lblCreditSale As Label
    Friend WithEvents lblBankBalance As Label
    Friend WithEvents lblCashBalance As Label
    Friend WithEvents lblRefundQty As Label
    Friend WithEvents cboDashboardStore As ComboBox
    Friend WithEvents flpPayment As FlowLayoutPanel
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Panel6 As Panel
End Class
