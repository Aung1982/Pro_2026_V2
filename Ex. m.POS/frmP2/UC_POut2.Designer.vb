<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UC_POut2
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(UC_POut2))
        Me.lblExRate = New System.Windows.Forms.Label()
        Me.lblSubTotal = New System.Windows.Forms.Label()
        Me.PrintPreviewDialog1 = New System.Windows.Forms.PrintPreviewDialog()
        Me.DataGridView2 = New System.Windows.Forms.DataGridView()
        Me.lblDraft = New System.Windows.Forms.Label()
        Me.lblSup = New System.Windows.Forms.Label()
        Me.lblPurchase = New System.Windows.Forms.Label()
        Me.lblReprint = New System.Windows.Forms.Label()
        Me.imgVr = New System.Windows.Forms.PictureBox()
        Me.btnSupplier = New System.Windows.Forms.PictureBox()
        Me.btnDraft = New System.Windows.Forms.PictureBox()
        Me.btnPurchase = New System.Windows.Forms.PictureBox()
        Me.btnOption = New System.Windows.Forms.PictureBox()
        Me.PicExLogo = New System.Windows.Forms.PictureBox()
        CType(Me.DataGridView2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgVr, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnSupplier, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnDraft, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnPurchase, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnOption, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PicExLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblExRate
        '
        Me.lblExRate.AutoSize = True
        Me.lblExRate.Font = New System.Drawing.Font("Pyidaungsu", 14.25!)
        Me.lblExRate.ForeColor = System.Drawing.Color.White
        Me.lblExRate.Location = New System.Drawing.Point(55, 15)
        Me.lblExRate.Name = "lblExRate"
        Me.lblExRate.Size = New System.Drawing.Size(73, 33)
        Me.lblExRate.TabIndex = 3231
        Me.lblExRate.Text = "1560 ks"
        '
        'lblSubTotal
        '
        Me.lblSubTotal.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lblSubTotal.Font = New System.Drawing.Font("Pyidaungsu", 15.75!, System.Drawing.FontStyle.Bold)
        Me.lblSubTotal.ForeColor = System.Drawing.Color.White
        Me.lblSubTotal.Location = New System.Drawing.Point(459, 10)
        Me.lblSubTotal.Name = "lblSubTotal"
        Me.lblSubTotal.Size = New System.Drawing.Size(123, 36)
        Me.lblSubTotal.TabIndex = 3225
        Me.lblSubTotal.Text = "25000"
        Me.lblSubTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblSubTotal.Visible = False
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
        'DataGridView2
        '
        Me.DataGridView2.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView2.Location = New System.Drawing.Point(316, 26)
        Me.DataGridView2.Name = "DataGridView2"
        Me.DataGridView2.RowHeadersWidth = 51
        Me.DataGridView2.Size = New System.Drawing.Size(10, 24)
        Me.DataGridView2.TabIndex = 3238
        Me.DataGridView2.Visible = False
        '
        'lblDraft
        '
        Me.lblDraft.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblDraft.AutoSize = True
        Me.lblDraft.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblDraft.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.lblDraft.ForeColor = System.Drawing.Color.White
        Me.lblDraft.Location = New System.Drawing.Point(1096, 13)
        Me.lblDraft.Name = "lblDraft"
        Me.lblDraft.Size = New System.Drawing.Size(67, 26)
        Me.lblDraft.TabIndex = 3260
        Me.lblDraft.Text = "ခဏသိမ်း"
        '
        'lblSup
        '
        Me.lblSup.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblSup.AutoSize = True
        Me.lblSup.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblSup.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.lblSup.ForeColor = System.Drawing.Color.White
        Me.lblSup.Location = New System.Drawing.Point(645, 7)
        Me.lblSup.Name = "lblSup"
        Me.lblSup.Size = New System.Drawing.Size(64, 26)
        Me.lblSup.TabIndex = 3261
        Me.lblSup.Text = "Supplier"
        Me.lblSup.Visible = False
        '
        'lblPurchase
        '
        Me.lblPurchase.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblPurchase.AutoSize = True
        Me.lblPurchase.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblPurchase.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.lblPurchase.ForeColor = System.Drawing.Color.White
        Me.lblPurchase.Location = New System.Drawing.Point(1008, 13)
        Me.lblPurchase.Name = "lblPurchase"
        Me.lblPurchase.Size = New System.Drawing.Size(51, 26)
        Me.lblPurchase.TabIndex = 3265
        Me.lblPurchase.Text = "အဝယ်"
        '
        'lblReprint
        '
        Me.lblReprint.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblReprint.AutoSize = True
        Me.lblReprint.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblReprint.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblReprint.ForeColor = System.Drawing.Color.White
        Me.lblReprint.Location = New System.Drawing.Point(1186, 13)
        Me.lblReprint.Name = "lblReprint"
        Me.lblReprint.Size = New System.Drawing.Size(70, 26)
        Me.lblReprint.TabIndex = 3323
        Me.lblReprint.Text = "ဘောင်ချာ"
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
        'btnSupplier
        '
        Me.btnSupplier.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnSupplier.BackgroundImage = Global.Ex.m.POS.My.Resources.Resources.sale_select2
        Me.btnSupplier.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnSupplier.Location = New System.Drawing.Point(640, 37)
        Me.btnSupplier.Name = "btnSupplier"
        Me.btnSupplier.Size = New System.Drawing.Size(75, 11)
        Me.btnSupplier.TabIndex = 3322
        Me.btnSupplier.TabStop = False
        Me.btnSupplier.Visible = False
        '
        'btnDraft
        '
        Me.btnDraft.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnDraft.BackgroundImage = Global.Ex.m.POS.My.Resources.Resources.sale_select2
        Me.btnDraft.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnDraft.Location = New System.Drawing.Point(1091, 43)
        Me.btnDraft.Name = "btnDraft"
        Me.btnDraft.Size = New System.Drawing.Size(75, 11)
        Me.btnDraft.TabIndex = 3321
        Me.btnDraft.TabStop = False
        '
        'btnPurchase
        '
        Me.btnPurchase.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnPurchase.BackgroundImage = Global.Ex.m.POS.My.Resources.Resources.sale_select2
        Me.btnPurchase.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnPurchase.Location = New System.Drawing.Point(995, 43)
        Me.btnPurchase.Name = "btnPurchase"
        Me.btnPurchase.Size = New System.Drawing.Size(75, 11)
        Me.btnPurchase.TabIndex = 3320
        Me.btnPurchase.TabStop = False
        '
        'btnOption
        '
        Me.btnOption.BackgroundImage = Global.Ex.m.POS.My.Resources.Resources.enter_img
        Me.btnOption.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnOption.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnOption.Location = New System.Drawing.Point(141, 9)
        Me.btnOption.Name = "btnOption"
        Me.btnOption.Size = New System.Drawing.Size(45, 45)
        Me.btnOption.TabIndex = 3271
        Me.btnOption.TabStop = False
        '
        'PicExLogo
        '
        Me.PicExLogo.BackgroundImage = Global.Ex.m.POS.My.Resources.Resources.US
        Me.PicExLogo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PicExLogo.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PicExLogo.Location = New System.Drawing.Point(5, 9)
        Me.PicExLogo.Name = "PicExLogo"
        Me.PicExLogo.Size = New System.Drawing.Size(45, 45)
        Me.PicExLogo.TabIndex = 3230
        Me.PicExLogo.TabStop = False
        '
        'UC_POut2
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Controls.Add(Me.imgVr)
        Me.Controls.Add(Me.lblReprint)
        Me.Controls.Add(Me.btnSupplier)
        Me.Controls.Add(Me.btnDraft)
        Me.Controls.Add(Me.btnPurchase)
        Me.Controls.Add(Me.btnOption)
        Me.Controls.Add(Me.lblPurchase)
        Me.Controls.Add(Me.lblSup)
        Me.Controls.Add(Me.lblDraft)
        Me.Controls.Add(Me.DataGridView2)
        Me.Controls.Add(Me.lblExRate)
        Me.Controls.Add(Me.PicExLogo)
        Me.Controls.Add(Me.lblSubTotal)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.Name = "UC_POut2"
        Me.Size = New System.Drawing.Size(1280, 65)
        CType(Me.DataGridView2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgVr, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnSupplier, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnDraft, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnPurchase, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnOption, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PicExLogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblExRate As Label
    Friend WithEvents PicExLogo As PictureBox
    Friend WithEvents lblSubTotal As Label
    Friend WithEvents PrintPreviewDialog1 As PrintPreviewDialog
    Friend WithEvents DataGridView2 As DataGridView
    Friend WithEvents lblDraft As Label
    Friend WithEvents lblSup As Label
    Friend WithEvents lblPurchase As Label
    Friend WithEvents btnOption As PictureBox
    Friend WithEvents btnPurchase As PictureBox
    Friend WithEvents btnDraft As PictureBox
    Friend WithEvents btnSupplier As PictureBox
    Friend WithEvents imgVr As PictureBox
    Friend WithEvents lblReprint As Label
End Class
