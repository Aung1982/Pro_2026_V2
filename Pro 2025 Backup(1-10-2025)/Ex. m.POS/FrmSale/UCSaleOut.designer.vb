<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class UCSaleOut
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(UCSaleOut))
        Me.lblExRate = New System.Windows.Forms.Label()
        Me.lblDraft = New System.Windows.Forms.Label()
        Me.lblCredit = New System.Windows.Forms.Label()
        Me.lblSale = New System.Windows.Forms.Label()
        Me.lblVr = New System.Windows.Forms.Label()
        Me.PrintPreviewDialog1 = New System.Windows.Forms.PrintPreviewDialog()
        Me.imgVr = New System.Windows.Forms.PictureBox()
        Me.imgCredit = New System.Windows.Forms.PictureBox()
        Me.imgDraft = New System.Windows.Forms.PictureBox()
        Me.imgSale = New System.Windows.Forms.PictureBox()
        Me.btnOption = New System.Windows.Forms.PictureBox()
        Me.PicExLogo = New System.Windows.Forms.PictureBox()
        CType(Me.imgVr, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgCredit, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgDraft, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgSale, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnOption, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PicExLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblExRate
        '
        Me.lblExRate.AutoSize = True
        Me.lblExRate.Font = New System.Drawing.Font("Pyidaungsu", 14.25!)
        Me.lblExRate.ForeColor = System.Drawing.Color.White
        Me.lblExRate.Location = New System.Drawing.Point(54, 17)
        Me.lblExRate.Name = "lblExRate"
        Me.lblExRate.Size = New System.Drawing.Size(73, 33)
        Me.lblExRate.TabIndex = 3232
        Me.lblExRate.Text = "1560 ks"
        '
        'lblDraft
        '
        Me.lblDraft.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblDraft.AutoSize = True
        Me.lblDraft.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblDraft.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDraft.ForeColor = System.Drawing.Color.White
        Me.lblDraft.Location = New System.Drawing.Point(1084, 14)
        Me.lblDraft.Name = "lblDraft"
        Me.lblDraft.Size = New System.Drawing.Size(67, 26)
        Me.lblDraft.TabIndex = 3245
        Me.lblDraft.Text = "ခဏသိမ်း"
        '
        'lblCredit
        '
        Me.lblCredit.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblCredit.AutoSize = True
        Me.lblCredit.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblCredit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCredit.ForeColor = System.Drawing.Color.White
        Me.lblCredit.Location = New System.Drawing.Point(712, 14)
        Me.lblCredit.Name = "lblCredit"
        Me.lblCredit.Size = New System.Drawing.Size(72, 26)
        Me.lblCredit.TabIndex = 3246
        Me.lblCredit.Text = "Customer"
        Me.lblCredit.Visible = False
        '
        'lblSale
        '
        Me.lblSale.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblSale.AutoSize = True
        Me.lblSale.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblSale.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSale.ForeColor = System.Drawing.Color.White
        Me.lblSale.Location = New System.Drawing.Point(981, 14)
        Me.lblSale.Name = "lblSale"
        Me.lblSale.Size = New System.Drawing.Size(64, 26)
        Me.lblSale.TabIndex = 3248
        Me.lblSale.Text = "အရောင်း"
        '
        'lblVr
        '
        Me.lblVr.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblVr.AutoSize = True
        Me.lblVr.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblVr.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblVr.ForeColor = System.Drawing.Color.White
        Me.lblVr.Location = New System.Drawing.Point(1184, 14)
        Me.lblVr.Name = "lblVr"
        Me.lblVr.Size = New System.Drawing.Size(77, 26)
        Me.lblVr.TabIndex = 3250
        Me.lblVr.Text = "ဘောက်ချာ"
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
        'imgVr
        '
        Me.imgVr.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.imgVr.BackgroundImage = Global.Ex.m.POS.My.Resources.Resources.sale_select2
        Me.imgVr.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.imgVr.Location = New System.Drawing.Point(1185, 43)
        Me.imgVr.Name = "imgVr"
        Me.imgVr.Size = New System.Drawing.Size(75, 11)
        Me.imgVr.TabIndex = 3324
        Me.imgVr.TabStop = False
        '
        'imgCredit
        '
        Me.imgCredit.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.imgCredit.BackgroundImage = Global.Ex.m.POS.My.Resources.Resources.sale_select2
        Me.imgCredit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.imgCredit.Location = New System.Drawing.Point(712, 43)
        Me.imgCredit.Name = "imgCredit"
        Me.imgCredit.Size = New System.Drawing.Size(75, 11)
        Me.imgCredit.TabIndex = 3323
        Me.imgCredit.TabStop = False
        Me.imgCredit.Visible = False
        '
        'imgDraft
        '
        Me.imgDraft.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.imgDraft.BackgroundImage = Global.Ex.m.POS.My.Resources.Resources.sale_select2
        Me.imgDraft.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.imgDraft.Location = New System.Drawing.Point(1080, 43)
        Me.imgDraft.Name = "imgDraft"
        Me.imgDraft.Size = New System.Drawing.Size(75, 11)
        Me.imgDraft.TabIndex = 3322
        Me.imgDraft.TabStop = False
        '
        'imgSale
        '
        Me.imgSale.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.imgSale.BackgroundImage = Global.Ex.m.POS.My.Resources.Resources.sale_select2
        Me.imgSale.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.imgSale.Location = New System.Drawing.Point(975, 43)
        Me.imgSale.Name = "imgSale"
        Me.imgSale.Size = New System.Drawing.Size(75, 11)
        Me.imgSale.TabIndex = 3321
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
        Me.btnOption.TabIndex = 3272
        Me.btnOption.TabStop = False
        '
        'PicExLogo
        '
        Me.PicExLogo.BackgroundImage = Global.Ex.m.POS.My.Resources.Resources.US
        Me.PicExLogo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PicExLogo.Location = New System.Drawing.Point(5, 11)
        Me.PicExLogo.Name = "PicExLogo"
        Me.PicExLogo.Size = New System.Drawing.Size(45, 45)
        Me.PicExLogo.TabIndex = 3231
        Me.PicExLogo.TabStop = False
        '
        'UCSaleOut
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Controls.Add(Me.imgVr)
        Me.Controls.Add(Me.imgCredit)
        Me.Controls.Add(Me.imgDraft)
        Me.Controls.Add(Me.imgSale)
        Me.Controls.Add(Me.btnOption)
        Me.Controls.Add(Me.lblVr)
        Me.Controls.Add(Me.lblSale)
        Me.Controls.Add(Me.lblCredit)
        Me.Controls.Add(Me.lblDraft)
        Me.Controls.Add(Me.lblExRate)
        Me.Controls.Add(Me.PicExLogo)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!)
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Name = "UCSaleOut"
        Me.Size = New System.Drawing.Size(1280, 65)
        CType(Me.imgVr, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgCredit, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgDraft, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgSale, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnOption, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PicExLogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblExRate As Label
    Friend WithEvents PicExLogo As PictureBox
    Friend WithEvents lblDraft As Label
    Friend WithEvents lblCredit As Label
    Friend WithEvents lblSale As Label
    Friend WithEvents lblVr As Label
    Friend WithEvents PrintPreviewDialog1 As PrintPreviewDialog
    Friend WithEvents btnOption As PictureBox
    Friend WithEvents imgSale As PictureBox
    Friend WithEvents imgDraft As PictureBox
    Friend WithEvents imgCredit As PictureBox
    Friend WithEvents imgVr As PictureBox
End Class
