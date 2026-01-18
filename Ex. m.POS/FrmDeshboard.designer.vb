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
        Me.btnBonus = New System.Windows.Forms.Button()
        Me.lblChatPlus = New System.Windows.Forms.Label()
        Me.Timer2 = New System.Windows.Forms.Timer(Me.components)
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker()
        Me.DgvRptPrint = New System.Windows.Forms.DataGridView()
        Me.btnPurchase = New System.Windows.Forms.Panel()
        Me.lblPurchase = New System.Windows.Forms.Label()
        Me.btnAccounting = New System.Windows.Forms.Panel()
        Me.lblCashBook = New System.Windows.Forms.Label()
        Me.btnReport = New System.Windows.Forms.Panel()
        Me.lblReport = New System.Windows.Forms.Label()
        Me.BtnSetting = New System.Windows.Forms.Panel()
        Me.lblSetting = New System.Windows.Forms.Label()
        Me.btnItemReg = New System.Windows.Forms.Panel()
        Me.lblItem = New System.Windows.Forms.Label()
        Me.btnSale = New System.Windows.Forms.Panel()
        Me.lblSale = New System.Windows.Forms.Label()
        Me.btnHome = New System.Windows.Forms.Panel()
        Me.lblShop = New System.Windows.Forms.Label()
        Me.btnOption = New System.Windows.Forms.PictureBox()
        Me.icoShop = New System.Windows.Forms.PictureBox()
        Me.icoSale = New System.Windows.Forms.PictureBox()
        Me.icoItem = New System.Windows.Forms.PictureBox()
        Me.icoSetting = New System.Windows.Forms.PictureBox()
        Me.icoReport = New System.Windows.Forms.PictureBox()
        Me.icoCashBook = New System.Windows.Forms.PictureBox()
        Me.icoPurchase = New System.Windows.Forms.PictureBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.btnChat = New System.Windows.Forms.Button()
        Me.btnConnection = New System.Windows.Forms.Button()
        CType(Me.DgvRptPrint, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.btnPurchase.SuspendLayout()
        Me.btnAccounting.SuspendLayout()
        Me.btnReport.SuspendLayout()
        Me.BtnSetting.SuspendLayout()
        Me.btnItemReg.SuspendLayout()
        Me.btnSale.SuspendLayout()
        Me.btnHome.SuspendLayout()
        CType(Me.btnOption, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.icoShop, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.icoSale, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.icoItem, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.icoSetting, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.icoReport, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.icoCashBook, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.icoPurchase, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel_Main
        '
        Me.Panel_Main.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel_Main.BackColor = System.Drawing.Color.White
        Me.Panel_Main.Location = New System.Drawing.Point(133, 0)
        Me.Panel_Main.Name = "Panel_Main"
        Me.Panel_Main.Size = New System.Drawing.Size(1131, 663)
        Me.Panel_Main.TabIndex = 3185
        '
        'Panel_Out
        '
        Me.Panel_Out.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel_Out.BackColor = System.Drawing.Color.White
        Me.Panel_Out.Location = New System.Drawing.Point(133, 664)
        Me.Panel_Out.Name = "Panel_Out"
        Me.Panel_Out.Size = New System.Drawing.Size(1131, 65)
        Me.Panel_Out.TabIndex = 3186
        '
        'Timer1
        '
        Me.Timer1.Interval = 10000
        '
        'btnBonus
        '
        Me.btnBonus.BackColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.btnBonus.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnBonus.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBonus.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBonus.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.btnBonus.ForeColor = System.Drawing.Color.White
        Me.btnBonus.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnBonus.Location = New System.Drawing.Point(0, 506)
        Me.btnBonus.Name = "btnBonus"
        Me.btnBonus.Size = New System.Drawing.Size(111, 39)
        Me.btnBonus.TabIndex = 3208
        Me.btnBonus.Text = "Bonus"
        Me.btnBonus.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnBonus.UseVisualStyleBackColor = False
        Me.btnBonus.Visible = False
        '
        'lblChatPlus
        '
        Me.lblChatPlus.AutoSize = True
        Me.lblChatPlus.BackColor = System.Drawing.Color.Red
        Me.lblChatPlus.Font = New System.Drawing.Font("Pyidaungsu", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblChatPlus.ForeColor = System.Drawing.Color.White
        Me.lblChatPlus.Location = New System.Drawing.Point(81, 585)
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
        Me.lblStatus.Location = New System.Drawing.Point(0, 92)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(130, 22)
        Me.lblStatus.TabIndex = 3416
        Me.lblStatus.Text = "aaa"
        Me.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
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
        Me.DgvRptPrint.Location = New System.Drawing.Point(1, 565)
        Me.DgvRptPrint.Name = "DgvRptPrint"
        Me.DgvRptPrint.RowHeadersVisible = False
        Me.DgvRptPrint.Size = New System.Drawing.Size(72, 22)
        Me.DgvRptPrint.TabIndex = 1
        Me.DgvRptPrint.Visible = False
        '
        'btnPurchase
        '
        Me.btnPurchase.BackColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.btnPurchase.Controls.Add(Me.lblPurchase)
        Me.btnPurchase.Controls.Add(Me.icoPurchase)
        Me.btnPurchase.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnPurchase.Location = New System.Drawing.Point(1, 252)
        Me.btnPurchase.Name = "btnPurchase"
        Me.btnPurchase.Size = New System.Drawing.Size(130, 39)
        Me.btnPurchase.TabIndex = 3418
        '
        'lblPurchase
        '
        Me.lblPurchase.AutoSize = True
        Me.lblPurchase.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblPurchase.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPurchase.ForeColor = System.Drawing.Color.White
        Me.lblPurchase.Location = New System.Drawing.Point(36, 8)
        Me.lblPurchase.Name = "lblPurchase"
        Me.lblPurchase.Size = New System.Drawing.Size(51, 26)
        Me.lblPurchase.TabIndex = 3408
        Me.lblPurchase.Text = "အဝယ်"
        '
        'btnAccounting
        '
        Me.btnAccounting.Controls.Add(Me.lblCashBook)
        Me.btnAccounting.Controls.Add(Me.icoCashBook)
        Me.btnAccounting.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnAccounting.Location = New System.Drawing.Point(1, 348)
        Me.btnAccounting.Name = "btnAccounting"
        Me.btnAccounting.Size = New System.Drawing.Size(130, 39)
        Me.btnAccounting.TabIndex = 3420
        '
        'lblCashBook
        '
        Me.lblCashBook.AutoSize = True
        Me.lblCashBook.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblCashBook.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCashBook.ForeColor = System.Drawing.Color.White
        Me.lblCashBook.Location = New System.Drawing.Point(36, 8)
        Me.lblCashBook.Name = "lblCashBook"
        Me.lblCashBook.Size = New System.Drawing.Size(68, 26)
        Me.lblCashBook.TabIndex = 3408
        Me.lblCashBook.Text = "ငွေစာရင်း"
        '
        'btnReport
        '
        Me.btnReport.Controls.Add(Me.lblReport)
        Me.btnReport.Controls.Add(Me.icoReport)
        Me.btnReport.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnReport.Location = New System.Drawing.Point(1, 396)
        Me.btnReport.Name = "btnReport"
        Me.btnReport.Size = New System.Drawing.Size(130, 39)
        Me.btnReport.TabIndex = 3421
        '
        'lblReport
        '
        Me.lblReport.AutoSize = True
        Me.lblReport.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblReport.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblReport.ForeColor = System.Drawing.Color.White
        Me.lblReport.Location = New System.Drawing.Point(36, 8)
        Me.lblReport.Name = "lblReport"
        Me.lblReport.Size = New System.Drawing.Size(88, 26)
        Me.lblReport.TabIndex = 3408
        Me.lblReport.Text = "မှတ်တမ်းများ"
        '
        'BtnSetting
        '
        Me.BtnSetting.Controls.Add(Me.lblSetting)
        Me.BtnSetting.Controls.Add(Me.icoSetting)
        Me.BtnSetting.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnSetting.Location = New System.Drawing.Point(0, 444)
        Me.BtnSetting.Name = "BtnSetting"
        Me.BtnSetting.Size = New System.Drawing.Size(130, 39)
        Me.BtnSetting.TabIndex = 3422
        '
        'lblSetting
        '
        Me.lblSetting.AutoSize = True
        Me.lblSetting.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblSetting.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSetting.ForeColor = System.Drawing.Color.White
        Me.lblSetting.Location = New System.Drawing.Point(36, 8)
        Me.lblSetting.Name = "lblSetting"
        Me.lblSetting.Size = New System.Drawing.Size(57, 26)
        Me.lblSetting.TabIndex = 3408
        Me.lblSetting.Text = "Setting"
        '
        'btnItemReg
        '
        Me.btnItemReg.Controls.Add(Me.lblItem)
        Me.btnItemReg.Controls.Add(Me.icoItem)
        Me.btnItemReg.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnItemReg.Location = New System.Drawing.Point(1, 300)
        Me.btnItemReg.Name = "btnItemReg"
        Me.btnItemReg.Size = New System.Drawing.Size(130, 39)
        Me.btnItemReg.TabIndex = 3423
        '
        'lblItem
        '
        Me.lblItem.AutoSize = True
        Me.lblItem.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblItem.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblItem.ForeColor = System.Drawing.Color.White
        Me.lblItem.Location = New System.Drawing.Point(36, 8)
        Me.lblItem.Name = "lblItem"
        Me.lblItem.Size = New System.Drawing.Size(74, 26)
        Me.lblItem.TabIndex = 3408
        Me.lblItem.Text = "ကုန်ပစ္စည်း"
        '
        'btnSale
        '
        Me.btnSale.Controls.Add(Me.lblSale)
        Me.btnSale.Controls.Add(Me.icoSale)
        Me.btnSale.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSale.Location = New System.Drawing.Point(1, 204)
        Me.btnSale.Name = "btnSale"
        Me.btnSale.Size = New System.Drawing.Size(130, 39)
        Me.btnSale.TabIndex = 3424
        '
        'lblSale
        '
        Me.lblSale.AutoSize = True
        Me.lblSale.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblSale.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSale.ForeColor = System.Drawing.Color.White
        Me.lblSale.Location = New System.Drawing.Point(36, 8)
        Me.lblSale.Name = "lblSale"
        Me.lblSale.Size = New System.Drawing.Size(64, 26)
        Me.lblSale.TabIndex = 3408
        Me.lblSale.Text = "အရောင်း"
        '
        'btnHome
        '
        Me.btnHome.Controls.Add(Me.lblShop)
        Me.btnHome.Controls.Add(Me.icoShop)
        Me.btnHome.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnHome.Location = New System.Drawing.Point(1, 156)
        Me.btnHome.Name = "btnHome"
        Me.btnHome.Size = New System.Drawing.Size(130, 39)
        Me.btnHome.TabIndex = 3425
        '
        'lblShop
        '
        Me.lblShop.AutoSize = True
        Me.lblShop.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblShop.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblShop.ForeColor = System.Drawing.Color.White
        Me.lblShop.Location = New System.Drawing.Point(36, 8)
        Me.lblShop.Name = "lblShop"
        Me.lblShop.Size = New System.Drawing.Size(37, 26)
        Me.lblShop.TabIndex = 3408
        Me.lblShop.Text = "ဆိုင်"
        '
        'btnOption
        '
        Me.btnOption.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnOption.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.m_enter
        Me.btnOption.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnOption.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnOption.Location = New System.Drawing.Point(44, 670)
        Me.btnOption.Name = "btnOption"
        Me.btnOption.Size = New System.Drawing.Size(38, 38)
        Me.btnOption.TabIndex = 3426
        Me.btnOption.TabStop = False
        '
        'icoShop
        '
        Me.icoShop.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.m_shop
        Me.icoShop.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.icoShop.Location = New System.Drawing.Point(5, 5)
        Me.icoShop.Name = "icoShop"
        Me.icoShop.Size = New System.Drawing.Size(30, 30)
        Me.icoShop.TabIndex = 3419
        Me.icoShop.TabStop = False
        '
        'icoSale
        '
        Me.icoSale.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.m_sale
        Me.icoSale.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.icoSale.Location = New System.Drawing.Point(5, 5)
        Me.icoSale.Name = "icoSale"
        Me.icoSale.Size = New System.Drawing.Size(30, 30)
        Me.icoSale.TabIndex = 3419
        Me.icoSale.TabStop = False
        '
        'icoItem
        '
        Me.icoItem.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.m_StockItem
        Me.icoItem.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.icoItem.Location = New System.Drawing.Point(5, 5)
        Me.icoItem.Name = "icoItem"
        Me.icoItem.Size = New System.Drawing.Size(30, 30)
        Me.icoItem.TabIndex = 3419
        Me.icoItem.TabStop = False
        '
        'icoSetting
        '
        Me.icoSetting.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.m_setting
        Me.icoSetting.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.icoSetting.Location = New System.Drawing.Point(5, 5)
        Me.icoSetting.Name = "icoSetting"
        Me.icoSetting.Size = New System.Drawing.Size(30, 30)
        Me.icoSetting.TabIndex = 3419
        Me.icoSetting.TabStop = False
        '
        'icoReport
        '
        Me.icoReport.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.m_rpt
        Me.icoReport.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.icoReport.Location = New System.Drawing.Point(5, 5)
        Me.icoReport.Name = "icoReport"
        Me.icoReport.Size = New System.Drawing.Size(30, 30)
        Me.icoReport.TabIndex = 3419
        Me.icoReport.TabStop = False
        '
        'icoCashBook
        '
        Me.icoCashBook.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.m_report
        Me.icoCashBook.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.icoCashBook.Location = New System.Drawing.Point(5, 5)
        Me.icoCashBook.Name = "icoCashBook"
        Me.icoCashBook.Size = New System.Drawing.Size(30, 30)
        Me.icoCashBook.TabIndex = 3419
        Me.icoCashBook.TabStop = False
        '
        'icoPurchase
        '
        Me.icoPurchase.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.m_purchase_2
        Me.icoPurchase.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.icoPurchase.Location = New System.Drawing.Point(5, 5)
        Me.icoPurchase.Name = "icoPurchase"
        Me.icoPurchase.Size = New System.Drawing.Size(30, 30)
        Me.icoPurchase.TabIndex = 3419
        Me.icoPurchase.TabStop = False
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.White
        Me.Button1.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.m1
        Me.Button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button1.ForeColor = System.Drawing.Color.White
        Me.Button1.Location = New System.Drawing.Point(38, 24)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(60, 64)
        Me.Button1.TabIndex = 3417
        Me.Button1.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Button1.UseVisualStyleBackColor = False
        '
        'btnChat
        '
        Me.btnChat.BackColor = System.Drawing.Color.White
        Me.btnChat.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.chat1
        Me.btnChat.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnChat.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnChat.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnChat.ForeColor = System.Drawing.Color.White
        Me.btnChat.Location = New System.Drawing.Point(76, 591)
        Me.btnChat.Name = "btnChat"
        Me.btnChat.Size = New System.Drawing.Size(26, 25)
        Me.btnChat.TabIndex = 3414
        Me.btnChat.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnChat.UseVisualStyleBackColor = False
        Me.btnChat.Visible = False
        '
        'btnConnection
        '
        Me.btnConnection.BackColor = System.Drawing.Color.Transparent
        Me.btnConnection.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.connect
        Me.btnConnection.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnConnection.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnConnection.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnConnection.ForeColor = System.Drawing.Color.White
        Me.btnConnection.Location = New System.Drawing.Point(86, 565)
        Me.btnConnection.Name = "btnConnection"
        Me.btnConnection.Size = New System.Drawing.Size(26, 20)
        Me.btnConnection.TabIndex = 3413
        Me.btnConnection.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnConnection.UseVisualStyleBackColor = False
        Me.btnConnection.Visible = False
        '
        'FrmDeshboard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1264, 729)
        Me.Controls.Add(Me.btnOption)
        Me.Controls.Add(Me.btnHome)
        Me.Controls.Add(Me.btnSale)
        Me.Controls.Add(Me.btnItemReg)
        Me.Controls.Add(Me.BtnSetting)
        Me.Controls.Add(Me.btnReport)
        Me.Controls.Add(Me.btnAccounting)
        Me.Controls.Add(Me.btnPurchase)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.Panel_Main)
        Me.Controls.Add(Me.DgvRptPrint)
        Me.Controls.Add(Me.lblStatus)
        Me.Controls.Add(Me.lblChatPlus)
        Me.Controls.Add(Me.btnChat)
        Me.Controls.Add(Me.btnConnection)
        Me.Controls.Add(Me.btnBonus)
        Me.Controls.Add(Me.Panel_Out)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FrmDeshboard"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "EXCELLENT POS - PROFESSIONAL VERSION"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.DgvRptPrint, System.ComponentModel.ISupportInitialize).EndInit()
        Me.btnPurchase.ResumeLayout(False)
        Me.btnPurchase.PerformLayout()
        Me.btnAccounting.ResumeLayout(False)
        Me.btnAccounting.PerformLayout()
        Me.btnReport.ResumeLayout(False)
        Me.btnReport.PerformLayout()
        Me.BtnSetting.ResumeLayout(False)
        Me.BtnSetting.PerformLayout()
        Me.btnItemReg.ResumeLayout(False)
        Me.btnItemReg.PerformLayout()
        Me.btnSale.ResumeLayout(False)
        Me.btnSale.PerformLayout()
        Me.btnHome.ResumeLayout(False)
        Me.btnHome.PerformLayout()
        CType(Me.btnOption, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.icoShop, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.icoSale, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.icoItem, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.icoSetting, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.icoReport, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.icoCashBook, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.icoPurchase, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Panel_Main As Panel
    Friend WithEvents Panel_Out As Panel
    Friend WithEvents Timer1 As Timer
    Friend WithEvents btnBonus As Button
    Friend WithEvents btnConnection As Button
    Friend WithEvents lblChatPlus As Label
    Friend WithEvents btnChat As Button
    Friend WithEvents Timer2 As Timer
    Friend WithEvents lblStatus As Label
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents DgvRptPrint As DataGridView
    Friend WithEvents Button1 As Button
    Friend WithEvents btnPurchase As Panel
    Friend WithEvents lblPurchase As Label
    Friend WithEvents icoPurchase As PictureBox
    Friend WithEvents btnAccounting As Panel
    Friend WithEvents lblCashBook As Label
    Friend WithEvents icoCashBook As PictureBox
    Friend WithEvents btnReport As Panel
    Friend WithEvents lblReport As Label
    Friend WithEvents icoReport As PictureBox
    Friend WithEvents BtnSetting As Panel
    Friend WithEvents lblSetting As Label
    Friend WithEvents icoSetting As PictureBox
    Friend WithEvents btnItemReg As Panel
    Friend WithEvents lblItem As Label
    Friend WithEvents icoItem As PictureBox
    Friend WithEvents btnSale As Panel
    Friend WithEvents lblSale As Label
    Friend WithEvents icoSale As PictureBox
    Friend WithEvents btnHome As Panel
    Friend WithEvents lblShop As Label
    Friend WithEvents icoShop As PictureBox
    Friend WithEvents btnOption As PictureBox
End Class
