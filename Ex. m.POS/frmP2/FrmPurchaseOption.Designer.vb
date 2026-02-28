<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmPurchaseOption
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmPurchaseOption))
        Me.btnClose = New System.Windows.Forms.Button()
        Me.btnFindStock = New System.Windows.Forms.Button()
        Me.btnDraft = New System.Windows.Forms.Button()
        Me.btnCashPrint = New System.Windows.Forms.Button()
        Me.btnBarcodeLabel = New System.Windows.Forms.Button()
        Me.btnIptExcel = New System.Windows.Forms.Button()
        Me.btnCrdSale = New System.Windows.Forms.Button()
        Me.btnBank = New System.Windows.Forms.Button()
        Me.btnDiscount = New System.Windows.Forms.Button()
        Me.btnCash = New System.Windows.Forms.Button()
        Me.DataGridView7 = New System.Windows.Forms.DataGridView()
        Me.PrintPreviewDialog1 = New System.Windows.Forms.PrintPreviewDialog()
        Me.ChkConsig = New System.Windows.Forms.CheckBox()
        Me.ChkPurByCury = New System.Windows.Forms.CheckBox()
        Me.chkOpening = New System.Windows.Forms.CheckBox()
        Me.DataGridView2 = New System.Windows.Forms.DataGridView()
        CType(Me.DataGridView7, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataGridView2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnClose
        '
        Me.btnClose.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(204, Byte), Integer))
        Me.btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnClose.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnClose.FlatAppearance.BorderSize = 0
        Me.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClose.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.btnClose.ForeColor = System.Drawing.Color.Black
        Me.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnClose.Location = New System.Drawing.Point(1, 479)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(113, 43)
        Me.btnClose.TabIndex = 3323
        Me.btnClose.Text = "Close"
        Me.btnClose.UseVisualStyleBackColor = False
        '
        'btnFindStock
        '
        Me.btnFindStock.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(204, Byte), Integer))
        Me.btnFindStock.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnFindStock.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnFindStock.FlatAppearance.BorderSize = 0
        Me.btnFindStock.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnFindStock.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.btnFindStock.ForeColor = System.Drawing.Color.Black
        Me.btnFindStock.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnFindStock.Location = New System.Drawing.Point(1, 91)
        Me.btnFindStock.Name = "btnFindStock"
        Me.btnFindStock.Size = New System.Drawing.Size(210, 43)
        Me.btnFindStock.TabIndex = 3321
        Me.btnFindStock.Text = "FIND STOCK                    F3"
        Me.btnFindStock.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnFindStock.UseVisualStyleBackColor = False
        '
        'btnDraft
        '
        Me.btnDraft.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(204, Byte), Integer))
        Me.btnDraft.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnDraft.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDraft.FlatAppearance.BorderSize = 0
        Me.btnDraft.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDraft.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.btnDraft.ForeColor = System.Drawing.Color.Black
        Me.btnDraft.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnDraft.Location = New System.Drawing.Point(1, 181)
        Me.btnDraft.Name = "btnDraft"
        Me.btnDraft.Size = New System.Drawing.Size(210, 43)
        Me.btnDraft.TabIndex = 3320
        Me.btnDraft.Text = "အဝယ်ဆိုင်းငံ့ / Preorder   F8"
        Me.btnDraft.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnDraft.UseVisualStyleBackColor = False
        '
        'btnCashPrint
        '
        Me.btnCashPrint.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(204, Byte), Integer))
        Me.btnCashPrint.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnCashPrint.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCashPrint.FlatAppearance.BorderSize = 0
        Me.btnCashPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCashPrint.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.btnCashPrint.ForeColor = System.Drawing.Color.Black
        Me.btnCashPrint.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnCashPrint.Location = New System.Drawing.Point(1, 46)
        Me.btnCashPrint.Name = "btnCashPrint"
        Me.btnCashPrint.Size = New System.Drawing.Size(210, 43)
        Me.btnCashPrint.TabIndex = 3319
        Me.btnCashPrint.Text = "CASH      Print                  F2"
        Me.btnCashPrint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnCashPrint.UseVisualStyleBackColor = False
        '
        'btnBarcodeLabel
        '
        Me.btnBarcodeLabel.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(204, Byte), Integer))
        Me.btnBarcodeLabel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnBarcodeLabel.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBarcodeLabel.FlatAppearance.BorderSize = 0
        Me.btnBarcodeLabel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBarcodeLabel.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.btnBarcodeLabel.ForeColor = System.Drawing.Color.Black
        Me.btnBarcodeLabel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnBarcodeLabel.Location = New System.Drawing.Point(1, 361)
        Me.btnBarcodeLabel.Name = "btnBarcodeLabel"
        Me.btnBarcodeLabel.Size = New System.Drawing.Size(210, 43)
        Me.btnBarcodeLabel.TabIndex = 3316
        Me.btnBarcodeLabel.Text = "Barcode label print"
        Me.btnBarcodeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnBarcodeLabel.UseVisualStyleBackColor = False
        '
        'btnIptExcel
        '
        Me.btnIptExcel.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(204, Byte), Integer))
        Me.btnIptExcel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnIptExcel.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnIptExcel.FlatAppearance.BorderSize = 0
        Me.btnIptExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnIptExcel.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.btnIptExcel.ForeColor = System.Drawing.Color.Black
        Me.btnIptExcel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnIptExcel.Location = New System.Drawing.Point(1, 316)
        Me.btnIptExcel.Name = "btnIptExcel"
        Me.btnIptExcel.Size = New System.Drawing.Size(210, 43)
        Me.btnIptExcel.TabIndex = 3315
        Me.btnIptExcel.Text = "Import from excel"
        Me.btnIptExcel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnIptExcel.UseVisualStyleBackColor = False
        '
        'btnCrdSale
        '
        Me.btnCrdSale.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(204, Byte), Integer))
        Me.btnCrdSale.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnCrdSale.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCrdSale.FlatAppearance.BorderSize = 0
        Me.btnCrdSale.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCrdSale.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.btnCrdSale.ForeColor = System.Drawing.Color.Black
        Me.btnCrdSale.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnCrdSale.Location = New System.Drawing.Point(1, 136)
        Me.btnCrdSale.Name = "btnCrdSale"
        Me.btnCrdSale.Size = New System.Drawing.Size(210, 43)
        Me.btnCrdSale.TabIndex = 3314
        Me.btnCrdSale.Text = "အကြွေးဝယ်                      F7"
        Me.btnCrdSale.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnCrdSale.UseVisualStyleBackColor = False
        '
        'btnBank
        '
        Me.btnBank.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(204, Byte), Integer))
        Me.btnBank.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnBank.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBank.FlatAppearance.BorderSize = 0
        Me.btnBank.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBank.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.btnBank.ForeColor = System.Drawing.Color.Black
        Me.btnBank.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnBank.Location = New System.Drawing.Point(1, 271)
        Me.btnBank.Name = "btnBank"
        Me.btnBank.Size = New System.Drawing.Size(210, 43)
        Me.btnBank.TabIndex = 3313
        Me.btnBank.Text = "ဘဏ်ဖြင့်ငွေချေ                F11"
        Me.btnBank.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnBank.UseVisualStyleBackColor = False
        '
        'btnDiscount
        '
        Me.btnDiscount.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(204, Byte), Integer))
        Me.btnDiscount.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnDiscount.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDiscount.FlatAppearance.BorderSize = 0
        Me.btnDiscount.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDiscount.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.btnDiscount.ForeColor = System.Drawing.Color.Black
        Me.btnDiscount.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnDiscount.Location = New System.Drawing.Point(1, 226)
        Me.btnDiscount.Name = "btnDiscount"
        Me.btnDiscount.Size = New System.Drawing.Size(210, 43)
        Me.btnDiscount.TabIndex = 3312
        Me.btnDiscount.Text = "Discount                          F10"
        Me.btnDiscount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnDiscount.UseVisualStyleBackColor = False
        '
        'btnCash
        '
        Me.btnCash.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(204, Byte), Integer))
        Me.btnCash.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnCash.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCash.FlatAppearance.BorderSize = 0
        Me.btnCash.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCash.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.btnCash.ForeColor = System.Drawing.Color.Black
        Me.btnCash.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnCash.Location = New System.Drawing.Point(1, 1)
        Me.btnCash.Name = "btnCash"
        Me.btnCash.Size = New System.Drawing.Size(210, 43)
        Me.btnCash.TabIndex = 3311
        Me.btnCash.Text = "CASH                              F1"
        Me.btnCash.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnCash.UseVisualStyleBackColor = False
        '
        'DataGridView7
        '
        Me.DataGridView7.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView7.DefaultCellStyle = DataGridViewCellStyle1
        Me.DataGridView7.Location = New System.Drawing.Point(120, 422)
        Me.DataGridView7.Name = "DataGridView7"
        Me.DataGridView7.RowHeadersWidth = 51
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView7.RowsDefaultCellStyle = DataGridViewCellStyle2
        Me.DataGridView7.RowTemplate.DefaultCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView7.Size = New System.Drawing.Size(25, 17)
        Me.DataGridView7.TabIndex = 3324
        Me.DataGridView7.Visible = False
        '
        'PrintPreviewDialog1
        '
        Me.PrintPreviewDialog1.AutoScrollMargin = New System.Drawing.Size(0, 0)
        Me.PrintPreviewDialog1.AutoScrollMinSize = New System.Drawing.Size(0, 0)
        Me.PrintPreviewDialog1.ClientSize = New System.Drawing.Size(400, 300)
        Me.PrintPreviewDialog1.Enabled = True
        Me.PrintPreviewDialog1.Icon = CType(resources.GetObject("PrintPreviewDialog1.Icon"), System.Drawing.Icon)
        Me.PrintPreviewDialog1.Name = "PrintPreviewDialog1"
        Me.PrintPreviewDialog1.Visible = False
        '
        'ChkConsig
        '
        Me.ChkConsig.AutoSize = True
        Me.ChkConsig.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ChkConsig.ForeColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.ChkConsig.Location = New System.Drawing.Point(5, 408)
        Me.ChkConsig.Name = "ChkConsig"
        Me.ChkConsig.Size = New System.Drawing.Size(114, 30)
        Me.ChkConsig.TabIndex = 3347
        Me.ChkConsig.Text = "Consignment"
        Me.ChkConsig.UseVisualStyleBackColor = True
        '
        'ChkPurByCury
        '
        Me.ChkPurByCury.AutoSize = True
        Me.ChkPurByCury.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ChkPurByCury.ForeColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.ChkPurByCury.Location = New System.Drawing.Point(5, 445)
        Me.ChkPurByCury.Name = "ChkPurByCury"
        Me.ChkPurByCury.Size = New System.Drawing.Size(149, 30)
        Me.ChkPurByCury.TabIndex = 3348
        Me.ChkPurByCury.Text = "Currency Purchase"
        Me.ChkPurByCury.UseVisualStyleBackColor = True
        '
        'chkOpening
        '
        Me.chkOpening.AutoSize = True
        Me.chkOpening.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkOpening.ForeColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.chkOpening.Location = New System.Drawing.Point(120, 486)
        Me.chkOpening.Name = "chkOpening"
        Me.chkOpening.Size = New System.Drawing.Size(87, 30)
        Me.chkOpening.TabIndex = 3349
        Me.chkOpening.Text = "စာရင်းဖွင့်"
        Me.chkOpening.UseVisualStyleBackColor = True
        '
        'DataGridView2
        '
        Me.DataGridView2.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView2.Location = New System.Drawing.Point(181, 430)
        Me.DataGridView2.Name = "DataGridView2"
        Me.DataGridView2.RowHeadersWidth = 51
        Me.DataGridView2.Size = New System.Drawing.Size(10, 24)
        Me.DataGridView2.TabIndex = 3350
        Me.DataGridView2.Visible = False
        '
        'FrmPurchaseOption
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(213, 522)
        Me.Controls.Add(Me.DataGridView2)
        Me.Controls.Add(Me.chkOpening)
        Me.Controls.Add(Me.ChkPurByCury)
        Me.Controls.Add(Me.ChkConsig)
        Me.Controls.Add(Me.DataGridView7)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.btnFindStock)
        Me.Controls.Add(Me.btnDraft)
        Me.Controls.Add(Me.btnCashPrint)
        Me.Controls.Add(Me.btnBarcodeLabel)
        Me.Controls.Add(Me.btnIptExcel)
        Me.Controls.Add(Me.btnCrdSale)
        Me.Controls.Add(Me.btnBank)
        Me.Controls.Add(Me.btnDiscount)
        Me.Controls.Add(Me.btnCash)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmPurchaseOption"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FrmSaleOption"
        CType(Me.DataGridView7, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataGridView2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnClose As Button
    Friend WithEvents btnFindStock As Button
    Friend WithEvents btnDraft As Button
    Friend WithEvents btnCashPrint As Button
    Friend WithEvents btnBarcodeLabel As Button
    Friend WithEvents btnIptExcel As Button
    Friend WithEvents btnCrdSale As Button
    Friend WithEvents btnBank As Button
    Friend WithEvents btnDiscount As Button
    Friend WithEvents btnCash As Button
    Friend WithEvents DataGridView7 As DataGridView
    Friend WithEvents PrintPreviewDialog1 As PrintPreviewDialog
    Friend WithEvents ChkConsig As CheckBox
    Friend WithEvents ChkPurByCury As CheckBox
    Friend WithEvents chkOpening As CheckBox
    Friend WithEvents DataGridView2 As DataGridView
End Class
