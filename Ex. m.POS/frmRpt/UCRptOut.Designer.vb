<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UCRptOut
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(UCRptOut))
        Me.PrintPreviewDialog1 = New System.Windows.Forms.PrintPreviewDialog()
        Me.lblSale = New System.Windows.Forms.Label()
        Me.lblCredit = New System.Windows.Forms.Label()
        Me.lblStock = New System.Windows.Forms.Label()
        Me.lblProfit = New System.Windows.Forms.Label()
        Me.imgProfit = New System.Windows.Forms.PictureBox()
        Me.imgStock = New System.Windows.Forms.PictureBox()
        Me.imgCredit = New System.Windows.Forms.PictureBox()
        Me.imgSale = New System.Windows.Forms.PictureBox()
        Me.btnOption = New System.Windows.Forms.PictureBox()
        CType(Me.imgProfit, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgStock, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgCredit, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgSale, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnOption, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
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
        'lblSale
        '
        Me.lblSale.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblSale.AutoSize = True
        Me.lblSale.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblSale.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSale.ForeColor = System.Drawing.Color.White
        Me.lblSale.Location = New System.Drawing.Point(864, 14)
        Me.lblSale.Name = "lblSale"
        Me.lblSale.Size = New System.Drawing.Size(172, 26)
        Me.lblSale.TabIndex = 3293
        Me.lblSale.Text = "အရောင်း/အဝယ်/လက်ကျန်"
        '
        'lblCredit
        '
        Me.lblCredit.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblCredit.AutoSize = True
        Me.lblCredit.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblCredit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCredit.ForeColor = System.Drawing.Color.White
        Me.lblCredit.Location = New System.Drawing.Point(1056, 14)
        Me.lblCredit.Name = "lblCredit"
        Me.lblCredit.Size = New System.Drawing.Size(81, 26)
        Me.lblCredit.TabIndex = 3294
        Me.lblCredit.Text = "အကြွေး/စရံ"
        '
        'lblStock
        '
        Me.lblStock.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblStock.AutoSize = True
        Me.lblStock.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblStock.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStock.ForeColor = System.Drawing.Color.White
        Me.lblStock.Location = New System.Drawing.Point(650, 9)
        Me.lblStock.Name = "lblStock"
        Me.lblStock.Size = New System.Drawing.Size(71, 26)
        Me.lblStock.TabIndex = 3295
        Me.lblStock.Text = "လက်ကျန်"
        Me.lblStock.Visible = False
        '
        'lblProfit
        '
        Me.lblProfit.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblProfit.AutoSize = True
        Me.lblProfit.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblProfit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblProfit.ForeColor = System.Drawing.Color.White
        Me.lblProfit.Location = New System.Drawing.Point(1172, 14)
        Me.lblProfit.Name = "lblProfit"
        Me.lblProfit.Size = New System.Drawing.Size(73, 26)
        Me.lblProfit.TabIndex = 3296
        Me.lblProfit.Text = "စာရင်းချုပ်"
        '
        'imgProfit
        '
        Me.imgProfit.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.imgProfit.BackgroundImage = Global.Ex.m.POS.My.Resources.Resources.sale_select2
        Me.imgProfit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.imgProfit.Location = New System.Drawing.Point(1173, 43)
        Me.imgProfit.Name = "imgProfit"
        Me.imgProfit.Size = New System.Drawing.Size(75, 11)
        Me.imgProfit.TabIndex = 3327
        Me.imgProfit.TabStop = False
        '
        'imgStock
        '
        Me.imgStock.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.imgStock.BackgroundImage = Global.Ex.m.POS.My.Resources.Resources.sale_select2
        Me.imgStock.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.imgStock.Location = New System.Drawing.Point(655, 36)
        Me.imgStock.Name = "imgStock"
        Me.imgStock.Size = New System.Drawing.Size(75, 11)
        Me.imgStock.TabIndex = 3326
        Me.imgStock.TabStop = False
        Me.imgStock.Visible = False
        '
        'imgCredit
        '
        Me.imgCredit.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.imgCredit.BackgroundImage = Global.Ex.m.POS.My.Resources.Resources.sale_select2
        Me.imgCredit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.imgCredit.Location = New System.Drawing.Point(1059, 43)
        Me.imgCredit.Name = "imgCredit"
        Me.imgCredit.Size = New System.Drawing.Size(75, 11)
        Me.imgCredit.TabIndex = 3325
        Me.imgCredit.TabStop = False
        '
        'imgSale
        '
        Me.imgSale.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.imgSale.BackgroundImage = Global.Ex.m.POS.My.Resources.Resources.sale_select2
        Me.imgSale.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.imgSale.Location = New System.Drawing.Point(914, 43)
        Me.imgSale.Name = "imgSale"
        Me.imgSale.Size = New System.Drawing.Size(75, 11)
        Me.imgSale.TabIndex = 3324
        Me.imgSale.TabStop = False
        '
        'btnOption
        '
        Me.btnOption.BackgroundImage = Global.Ex.m.POS.My.Resources.Resources.enter_img
        Me.btnOption.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnOption.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnOption.Location = New System.Drawing.Point(141, 9)
        Me.btnOption.Name = "btnOption"
        Me.btnOption.Size = New System.Drawing.Size(45, 45)
        Me.btnOption.TabIndex = 3300
        Me.btnOption.TabStop = False
        '
        'UCRptOut
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Controls.Add(Me.imgProfit)
        Me.Controls.Add(Me.imgStock)
        Me.Controls.Add(Me.imgCredit)
        Me.Controls.Add(Me.imgSale)
        Me.Controls.Add(Me.btnOption)
        Me.Controls.Add(Me.lblProfit)
        Me.Controls.Add(Me.lblStock)
        Me.Controls.Add(Me.lblCredit)
        Me.Controls.Add(Me.lblSale)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.Name = "UCRptOut"
        Me.Size = New System.Drawing.Size(1280, 65)
        CType(Me.imgProfit, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgStock, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgCredit, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgSale, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnOption, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents PrintPreviewDialog1 As PrintPreviewDialog
    Friend WithEvents lblSale As Label
    Friend WithEvents lblCredit As Label
    Friend WithEvents lblStock As Label
    Friend WithEvents lblProfit As Label
    Friend WithEvents btnOption As PictureBox
    Friend WithEvents imgSale As PictureBox
    Friend WithEvents imgCredit As PictureBox
    Friend WithEvents imgStock As PictureBox
    Friend WithEvents imgProfit As PictureBox
End Class
