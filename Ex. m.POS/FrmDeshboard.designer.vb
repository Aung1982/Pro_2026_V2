<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmDeshboard
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmDeshboard))
        Me.Panel_Main = New System.Windows.Forms.Panel()
        Me.Panel_Out = New System.Windows.Forms.Panel()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.lblChatPlus = New System.Windows.Forms.Label()
        Me.Timer2 = New System.Windows.Forms.Timer(Me.components)
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker()
        Me.DgvRptPrint = New System.Windows.Forms.DataGridView()
        Me.btnPurchase = New System.Windows.Forms.Panel()
        Me.lblPurchase = New System.Windows.Forms.Label()
        Me.icoPurchase = New System.Windows.Forms.PictureBox()
        Me.btnAccounting = New System.Windows.Forms.Panel()
        Me.lblCashBook = New System.Windows.Forms.Label()
        Me.icoCashBook = New System.Windows.Forms.PictureBox()
        Me.btnReport = New System.Windows.Forms.Panel()
        Me.lblReport = New System.Windows.Forms.Label()
        Me.icoReport = New System.Windows.Forms.PictureBox()
        Me.BtnSetting = New System.Windows.Forms.Panel()
        Me.lblSetting = New System.Windows.Forms.Label()
        Me.icoSetting = New System.Windows.Forms.PictureBox()
        Me.btnItemReg = New System.Windows.Forms.Panel()
        Me.lblStock = New System.Windows.Forms.Label()
        Me.icoItem = New System.Windows.Forms.PictureBox()
        Me.btnSale = New System.Windows.Forms.Panel()
        Me.lblSale = New System.Windows.Forms.Label()
        Me.icoSale = New System.Windows.Forms.PictureBox()
        Me.btnHome = New System.Windows.Forms.Panel()
        Me.lblShop = New System.Windows.Forms.Label()
        Me.icoShop = New System.Windows.Forms.PictureBox()
        Me.lblConnectionStd = New System.Windows.Forms.Label()
        Me.lblExRate = New System.Windows.Forms.Label()
        Me.lblCurrency = New System.Windows.Forms.Label()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.btnOption = New System.Windows.Forms.PictureBox()
        Me.btnConnection = New System.Windows.Forms.Button()
        CType(Me.DgvRptPrint, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.btnPurchase.SuspendLayout()
        CType(Me.icoPurchase, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.btnAccounting.SuspendLayout()
        CType(Me.icoCashBook, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.btnReport.SuspendLayout()
        CType(Me.icoReport, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.BtnSetting.SuspendLayout()
        CType(Me.icoSetting, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.btnItemReg.SuspendLayout()
        CType(Me.icoItem, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.btnSale.SuspendLayout()
        CType(Me.icoSale, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.btnHome.SuspendLayout()
        CType(Me.icoShop, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnOption, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel_Main
        '
        Me.Panel_Main.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel_Main.BackColor = System.Drawing.Color.White
        Me.Panel_Main.Location = New System.Drawing.Point(86, 0)
        Me.Panel_Main.Name = "Panel_Main"
        Me.Panel_Main.Size = New System.Drawing.Size(1818, 950)
        Me.Panel_Main.TabIndex = 3185
        '
        'Panel_Out
        '
        Me.Panel_Out.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel_Out.BackColor = System.Drawing.Color.White
        Me.Panel_Out.Location = New System.Drawing.Point(86, 949)
        Me.Panel_Out.Name = "Panel_Out"
        Me.Panel_Out.Size = New System.Drawing.Size(1818, 93)
        Me.Panel_Out.TabIndex = 3186
        '
        'Timer1
        '
        Me.Timer1.Interval = 10000
        '
        'lblChatPlus
        '
        Me.lblChatPlus.AutoSize = True
        Me.lblChatPlus.BackColor = System.Drawing.Color.Red
        Me.lblChatPlus.Font = New System.Drawing.Font("Pyidaungsu", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblChatPlus.ForeColor = System.Drawing.Color.White
        Me.lblChatPlus.Location = New System.Drawing.Point(132, 142)
        Me.lblChatPlus.Name = "lblChatPlus"
        Me.lblChatPlus.Size = New System.Drawing.Size(0, 16)
        Me.lblChatPlus.TabIndex = 3415
        Me.lblChatPlus.Visible = False
        '
        'Timer2
        '
        Me.Timer2.Interval = 60000
        '
        'lblStatus
        '
        Me.lblStatus.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.lblStatus.ForeColor = System.Drawing.Color.White
        Me.lblStatus.Location = New System.Drawing.Point(7, 93)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(113, 22)
        Me.lblStatus.TabIndex = 3416
        Me.lblStatus.Text = "aaa"
        Me.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblStatus.Visible = False
        '
        'BackgroundWorker1
        '
        Me.BackgroundWorker1.WorkerReportsProgress = True
        '
        'DgvRptPrint
        '
        Me.DgvRptPrint.AllowUserToAddRows = False
        Me.DgvRptPrint.AllowUserToDeleteRows = False
        Me.DgvRptPrint.AllowUserToResizeColumns = False
        Me.DgvRptPrint.AllowUserToResizeRows = False
        Me.DgvRptPrint.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DgvRptPrint.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.DgvRptPrint.Location = New System.Drawing.Point(35, 79)
        Me.DgvRptPrint.Name = "DgvRptPrint"
        Me.DgvRptPrint.RowHeadersVisible = False
        Me.DgvRptPrint.RowHeadersWidth = 51
        Me.DgvRptPrint.Size = New System.Drawing.Size(10, 11)
        Me.DgvRptPrint.TabIndex = 1
        Me.DgvRptPrint.Visible = False
        '
        'btnPurchase
        '
        Me.btnPurchase.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(107, Byte), Integer))
        Me.btnPurchase.Controls.Add(Me.lblPurchase)
        Me.btnPurchase.Controls.Add(Me.icoPurchase)
        Me.btnPurchase.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnPurchase.ForeColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.btnPurchase.Location = New System.Drawing.Point(1, 259)
        Me.btnPurchase.Name = "btnPurchase"
        Me.btnPurchase.Size = New System.Drawing.Size(85, 60)
        Me.btnPurchase.TabIndex = 3418
        '
        'lblPurchase
        '
        Me.lblPurchase.AutoSize = True
        Me.lblPurchase.Font = New System.Drawing.Font("Pyidaungsu", 10.0!)
        Me.lblPurchase.ForeColor = System.Drawing.Color.White
        Me.lblPurchase.Location = New System.Drawing.Point(21, 35)
        Me.lblPurchase.Name = "lblPurchase"
        Me.lblPurchase.Size = New System.Drawing.Size(47, 24)
        Me.lblPurchase.TabIndex = 3421
        Me.lblPurchase.Text = "အဝယ်"
        '
        'icoPurchase
        '
        Me.icoPurchase.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources._nv_purchase
        Me.icoPurchase.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.icoPurchase.Location = New System.Drawing.Point(0, 0)
        Me.icoPurchase.Name = "icoPurchase"
        Me.icoPurchase.Size = New System.Drawing.Size(85, 60)
        Me.icoPurchase.TabIndex = 3419
        Me.icoPurchase.TabStop = False
        '
        'btnAccounting
        '
        Me.btnAccounting.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(107, Byte), Integer))
        Me.btnAccounting.Controls.Add(Me.lblCashBook)
        Me.btnAccounting.Controls.Add(Me.icoCashBook)
        Me.btnAccounting.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnAccounting.ForeColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.btnAccounting.Location = New System.Drawing.Point(1, 411)
        Me.btnAccounting.Name = "btnAccounting"
        Me.btnAccounting.Size = New System.Drawing.Size(85, 60)
        Me.btnAccounting.TabIndex = 3420
        '
        'lblCashBook
        '
        Me.lblCashBook.AutoSize = True
        Me.lblCashBook.Font = New System.Drawing.Font("Pyidaungsu", 10.0!)
        Me.lblCashBook.ForeColor = System.Drawing.Color.White
        Me.lblCashBook.Location = New System.Drawing.Point(13, 35)
        Me.lblCashBook.Name = "lblCashBook"
        Me.lblCashBook.Size = New System.Drawing.Size(62, 24)
        Me.lblCashBook.TabIndex = 3423
        Me.lblCashBook.Text = "ငွေစာရင်း"
        '
        'icoCashBook
        '
        Me.icoCashBook.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources._nv_cashbook
        Me.icoCashBook.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.icoCashBook.Location = New System.Drawing.Point(0, 0)
        Me.icoCashBook.Name = "icoCashBook"
        Me.icoCashBook.Size = New System.Drawing.Size(85, 60)
        Me.icoCashBook.TabIndex = 3419
        Me.icoCashBook.TabStop = False
        '
        'btnReport
        '
        Me.btnReport.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(107, Byte), Integer))
        Me.btnReport.Controls.Add(Me.lblReport)
        Me.btnReport.Controls.Add(Me.icoReport)
        Me.btnReport.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnReport.ForeColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.btnReport.Location = New System.Drawing.Point(1, 487)
        Me.btnReport.Name = "btnReport"
        Me.btnReport.Size = New System.Drawing.Size(85, 60)
        Me.btnReport.TabIndex = 3421
        '
        'lblReport
        '
        Me.lblReport.AutoSize = True
        Me.lblReport.Font = New System.Drawing.Font("Pyidaungsu", 10.0!)
        Me.lblReport.ForeColor = System.Drawing.Color.White
        Me.lblReport.Location = New System.Drawing.Point(19, 35)
        Me.lblReport.Name = "lblReport"
        Me.lblReport.Size = New System.Drawing.Size(51, 24)
        Me.lblReport.TabIndex = 3424
        Me.lblReport.Text = "Report"
        '
        'icoReport
        '
        Me.icoReport.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources._nv_report
        Me.icoReport.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.icoReport.Location = New System.Drawing.Point(0, 0)
        Me.icoReport.Name = "icoReport"
        Me.icoReport.Size = New System.Drawing.Size(85, 60)
        Me.icoReport.TabIndex = 3419
        Me.icoReport.TabStop = False
        '
        'BtnSetting
        '
        Me.BtnSetting.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(107, Byte), Integer))
        Me.BtnSetting.Controls.Add(Me.lblSetting)
        Me.BtnSetting.Controls.Add(Me.icoSetting)
        Me.BtnSetting.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnSetting.ForeColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.BtnSetting.Location = New System.Drawing.Point(1, 563)
        Me.BtnSetting.Name = "BtnSetting"
        Me.BtnSetting.Size = New System.Drawing.Size(85, 60)
        Me.BtnSetting.TabIndex = 3422
        '
        'lblSetting
        '
        Me.lblSetting.AutoSize = True
        Me.lblSetting.Font = New System.Drawing.Font("Pyidaungsu", 10.0!)
        Me.lblSetting.ForeColor = System.Drawing.Color.White
        Me.lblSetting.Location = New System.Drawing.Point(18, 34)
        Me.lblSetting.Name = "lblSetting"
        Me.lblSetting.Size = New System.Drawing.Size(52, 24)
        Me.lblSetting.TabIndex = 3425
        Me.lblSetting.Text = "Setting"
        '
        'icoSetting
        '
        Me.icoSetting.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources._nv_setting
        Me.icoSetting.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.icoSetting.Location = New System.Drawing.Point(0, 0)
        Me.icoSetting.Name = "icoSetting"
        Me.icoSetting.Size = New System.Drawing.Size(85, 60)
        Me.icoSetting.TabIndex = 3419
        Me.icoSetting.TabStop = False
        '
        'btnItemReg
        '
        Me.btnItemReg.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(107, Byte), Integer))
        Me.btnItemReg.Controls.Add(Me.lblStock)
        Me.btnItemReg.Controls.Add(Me.icoItem)
        Me.btnItemReg.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnItemReg.ForeColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.btnItemReg.Location = New System.Drawing.Point(1, 335)
        Me.btnItemReg.Name = "btnItemReg"
        Me.btnItemReg.Size = New System.Drawing.Size(85, 60)
        Me.btnItemReg.TabIndex = 3423
        '
        'lblStock
        '
        Me.lblStock.AutoSize = True
        Me.lblStock.Font = New System.Drawing.Font("Pyidaungsu", 10.0!)
        Me.lblStock.ForeColor = System.Drawing.Color.White
        Me.lblStock.Location = New System.Drawing.Point(9, 35)
        Me.lblStock.Name = "lblStock"
        Me.lblStock.Size = New System.Drawing.Size(70, 24)
        Me.lblStock.TabIndex = 3422
        Me.lblStock.Text = "ကုန်ပစ္စည်း"
        '
        'icoItem
        '
        Me.icoItem.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources._nv_stock
        Me.icoItem.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.icoItem.Location = New System.Drawing.Point(0, 0)
        Me.icoItem.Name = "icoItem"
        Me.icoItem.Size = New System.Drawing.Size(85, 60)
        Me.icoItem.TabIndex = 3419
        Me.icoItem.TabStop = False
        '
        'btnSale
        '
        Me.btnSale.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(107, Byte), Integer))
        Me.btnSale.Controls.Add(Me.lblSale)
        Me.btnSale.Controls.Add(Me.icoSale)
        Me.btnSale.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSale.ForeColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.btnSale.Location = New System.Drawing.Point(1, 183)
        Me.btnSale.Name = "btnSale"
        Me.btnSale.Size = New System.Drawing.Size(85, 60)
        Me.btnSale.TabIndex = 3424
        '
        'lblSale
        '
        Me.lblSale.AutoSize = True
        Me.lblSale.Font = New System.Drawing.Font("Pyidaungsu", 10.0!)
        Me.lblSale.ForeColor = System.Drawing.Color.White
        Me.lblSale.Location = New System.Drawing.Point(15, 35)
        Me.lblSale.Name = "lblSale"
        Me.lblSale.Size = New System.Drawing.Size(58, 24)
        Me.lblSale.TabIndex = 3420
        Me.lblSale.Text = "အရောင်း"
        '
        'icoSale
        '
        Me.icoSale.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources._nv_sale
        Me.icoSale.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.icoSale.Location = New System.Drawing.Point(0, 0)
        Me.icoSale.Name = "icoSale"
        Me.icoSale.Size = New System.Drawing.Size(85, 60)
        Me.icoSale.TabIndex = 3419
        Me.icoSale.TabStop = False
        '
        'btnHome
        '
        Me.btnHome.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(107, Byte), Integer))
        Me.btnHome.Controls.Add(Me.lblShop)
        Me.btnHome.Controls.Add(Me.icoShop)
        Me.btnHome.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnHome.ForeColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.btnHome.Location = New System.Drawing.Point(1, 107)
        Me.btnHome.Name = "btnHome"
        Me.btnHome.Size = New System.Drawing.Size(85, 60)
        Me.btnHome.TabIndex = 3425
        '
        'lblShop
        '
        Me.lblShop.AutoSize = True
        Me.lblShop.Font = New System.Drawing.Font("Pyidaungsu", 10.0!)
        Me.lblShop.ForeColor = System.Drawing.Color.White
        Me.lblShop.Location = New System.Drawing.Point(28, 35)
        Me.lblShop.Name = "lblShop"
        Me.lblShop.Size = New System.Drawing.Size(33, 24)
        Me.lblShop.TabIndex = 0
        Me.lblShop.Text = "ဆိုင်"
        '
        'icoShop
        '
        Me.icoShop.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources._nv_shop
        Me.icoShop.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.icoShop.Location = New System.Drawing.Point(0, 0)
        Me.icoShop.Name = "icoShop"
        Me.icoShop.Size = New System.Drawing.Size(85, 60)
        Me.icoShop.TabIndex = 3419
        Me.icoShop.TabStop = False
        '
        'lblConnectionStd
        '
        Me.lblConnectionStd.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblConnectionStd.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblConnectionStd.ForeColor = System.Drawing.Color.White
        Me.lblConnectionStd.Location = New System.Drawing.Point(2, 1013)
        Me.lblConnectionStd.Name = "lblConnectionStd"
        Me.lblConnectionStd.Size = New System.Drawing.Size(82, 22)
        Me.lblConnectionStd.TabIndex = 3430
        Me.lblConnectionStd.Text = "Connected."
        Me.lblConnectionStd.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblExRate
        '
        Me.lblExRate.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblExRate.AutoSize = True
        Me.lblExRate.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblExRate.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblExRate.ForeColor = System.Drawing.Color.White
        Me.lblExRate.Location = New System.Drawing.Point(19, 928)
        Me.lblExRate.Name = "lblExRate"
        Me.lblExRate.Size = New System.Drawing.Size(49, 22)
        Me.lblExRate.TabIndex = 3432
        Me.lblExRate.Text = "1560 ks"
        '
        'lblCurrency
        '
        Me.lblCurrency.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblCurrency.AutoSize = True
        Me.lblCurrency.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblCurrency.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCurrency.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lblCurrency.Location = New System.Drawing.Point(27, 889)
        Me.lblCurrency.Name = "lblCurrency"
        Me.lblCurrency.Size = New System.Drawing.Size(33, 22)
        Me.lblCurrency.TabIndex = 3433
        Me.lblCurrency.Text = "USD"
        '
        'PictureBox2
        '
        Me.PictureBox2.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.Banner_Dsb_7_2026
        Me.PictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PictureBox2.Location = New System.Drawing.Point(0, 0)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(85, 48)
        Me.PictureBox2.TabIndex = 3428
        Me.PictureBox2.TabStop = False
        '
        'btnOption
        '
        Me.btnOption.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnOption.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.des_enter
        Me.btnOption.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnOption.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnOption.Location = New System.Drawing.Point(28, 854)
        Me.btnOption.Name = "btnOption"
        Me.btnOption.Size = New System.Drawing.Size(30, 30)
        Me.btnOption.TabIndex = 3426
        Me.btnOption.TabStop = False
        Me.btnOption.Visible = False
        '
        'btnConnection
        '
        Me.btnConnection.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnConnection.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(107, Byte), Integer))
        Me.btnConnection.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources._nv_cloud
        Me.btnConnection.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnConnection.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnConnection.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnConnection.ForeColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(107, Byte), Integer))
        Me.btnConnection.Location = New System.Drawing.Point(27, 981)
        Me.btnConnection.Margin = New System.Windows.Forms.Padding(4)
        Me.btnConnection.Name = "btnConnection"
        Me.btnConnection.Size = New System.Drawing.Size(32, 21)
        Me.btnConnection.TabIndex = 3413
        Me.btnConnection.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnConnection.UseVisualStyleBackColor = False
        '
        'FrmDeshboard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(107, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1904, 1041)
        Me.Controls.Add(Me.lblCurrency)
        Me.Controls.Add(Me.lblExRate)
        Me.Controls.Add(Me.lblConnectionStd)
        Me.Controls.Add(Me.PictureBox2)
        Me.Controls.Add(Me.btnOption)
        Me.Controls.Add(Me.btnHome)
        Me.Controls.Add(Me.btnSale)
        Me.Controls.Add(Me.btnItemReg)
        Me.Controls.Add(Me.BtnSetting)
        Me.Controls.Add(Me.btnReport)
        Me.Controls.Add(Me.btnAccounting)
        Me.Controls.Add(Me.btnPurchase)
        Me.Controls.Add(Me.Panel_Main)
        Me.Controls.Add(Me.DgvRptPrint)
        Me.Controls.Add(Me.lblStatus)
        Me.Controls.Add(Me.lblChatPlus)
        Me.Controls.Add(Me.btnConnection)
        Me.Controls.Add(Me.Panel_Out)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!)
        Me.ForeColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FrmDeshboard"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "EXCELLENT POS - PROFESSIONAL VERSION"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.DgvRptPrint, System.ComponentModel.ISupportInitialize).EndInit()
        Me.btnPurchase.ResumeLayout(False)
        Me.btnPurchase.PerformLayout()
        CType(Me.icoPurchase, System.ComponentModel.ISupportInitialize).EndInit()
        Me.btnAccounting.ResumeLayout(False)
        Me.btnAccounting.PerformLayout()
        CType(Me.icoCashBook, System.ComponentModel.ISupportInitialize).EndInit()
        Me.btnReport.ResumeLayout(False)
        Me.btnReport.PerformLayout()
        CType(Me.icoReport, System.ComponentModel.ISupportInitialize).EndInit()
        Me.BtnSetting.ResumeLayout(False)
        Me.BtnSetting.PerformLayout()
        CType(Me.icoSetting, System.ComponentModel.ISupportInitialize).EndInit()
        Me.btnItemReg.ResumeLayout(False)
        Me.btnItemReg.PerformLayout()
        CType(Me.icoItem, System.ComponentModel.ISupportInitialize).EndInit()
        Me.btnSale.ResumeLayout(False)
        Me.btnSale.PerformLayout()
        CType(Me.icoSale, System.ComponentModel.ISupportInitialize).EndInit()
        Me.btnHome.ResumeLayout(False)
        Me.btnHome.PerformLayout()
        CType(Me.icoShop, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnOption, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Panel_Main As Panel
    Friend WithEvents Panel_Out As Panel
    Friend WithEvents Timer1 As Timer
    Friend WithEvents btnConnection As Button
    Friend WithEvents lblChatPlus As Label
    Friend WithEvents Timer2 As Timer
    Friend WithEvents lblStatus As Label
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents DgvRptPrint As DataGridView
    Friend WithEvents btnPurchase As Panel
    Friend WithEvents icoPurchase As PictureBox
    Friend WithEvents btnAccounting As Panel
    Friend WithEvents icoCashBook As PictureBox
    Friend WithEvents btnReport As Panel
    Friend WithEvents icoReport As PictureBox
    Friend WithEvents BtnSetting As Panel
    Friend WithEvents icoSetting As PictureBox
    Friend WithEvents btnItemReg As Panel
    Friend WithEvents icoItem As PictureBox
    Friend WithEvents btnSale As Panel
    Friend WithEvents icoSale As PictureBox
    Friend WithEvents btnHome As Panel
    Friend WithEvents icoShop As PictureBox
    Friend WithEvents btnOption As PictureBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents lblConnectionStd As Label
    Friend WithEvents lblExRate As Label
    Friend WithEvents lblCurrency As Label
    Friend WithEvents lblPurchase As Label
    Friend WithEvents lblCashBook As Label
    Friend WithEvents lblReport As Label
    Friend WithEvents lblSetting As Label
    Friend WithEvents lblStock As Label
    Friend WithEvents lblSale As Label
    Friend WithEvents lblShop As Label
End Class
