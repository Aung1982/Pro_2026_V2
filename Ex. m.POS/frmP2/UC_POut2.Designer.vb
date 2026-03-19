<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class UC_POut2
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(UC_POut2))
        Me.lblSubTotal = New System.Windows.Forms.Label()
        Me.PrintPreviewDialog1 = New System.Windows.Forms.PrintPreviewDialog()
        Me.DataGridView2 = New System.Windows.Forms.DataGridView()
        Me.lblDraft = New System.Windows.Forms.Label()
        Me.lblPurchase = New System.Windows.Forms.Label()
        Me.lblVou = New System.Windows.Forms.Label()
        Me.pnlPurchase = New System.Windows.Forms.Panel()
        Me.pnlDraft = New System.Windows.Forms.Panel()
        Me.pnlVou = New System.Windows.Forms.Panel()
        Me.ChkConsig = New System.Windows.Forms.CheckBox()
        Me.ChkPurByCury = New System.Windows.Forms.CheckBox()
        Me.lblF11 = New System.Windows.Forms.Label()
        Me.lblDiscount = New System.Windows.Forms.Label()
        CType(Me.DataGridView2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlPurchase.SuspendLayout()
        Me.pnlDraft.SuspendLayout()
        Me.pnlVou.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblSubTotal
        '
        Me.lblSubTotal.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lblSubTotal.Font = New System.Drawing.Font("Pyidaungsu", 15.75!, System.Drawing.FontStyle.Bold)
        Me.lblSubTotal.ForeColor = System.Drawing.Color.White
        Me.lblSubTotal.Location = New System.Drawing.Point(747, 26)
        Me.lblSubTotal.Name = "lblSubTotal"
        Me.lblSubTotal.Size = New System.Drawing.Size(10, 36)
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
        Me.DataGridView2.Location = New System.Drawing.Point(696, 26)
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
        Me.lblDraft.ForeColor = System.Drawing.Color.Black
        Me.lblDraft.Location = New System.Drawing.Point(18, 6)
        Me.lblDraft.Name = "lblDraft"
        Me.lblDraft.Size = New System.Drawing.Size(89, 26)
        Me.lblDraft.TabIndex = 3260
        Me.lblDraft.Text = "အဝယ်ဆိုင်းငံ့"
        '
        'lblPurchase
        '
        Me.lblPurchase.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblPurchase.AutoSize = True
        Me.lblPurchase.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblPurchase.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.lblPurchase.ForeColor = System.Drawing.Color.Black
        Me.lblPurchase.Location = New System.Drawing.Point(34, 7)
        Me.lblPurchase.Name = "lblPurchase"
        Me.lblPurchase.Size = New System.Drawing.Size(51, 26)
        Me.lblPurchase.TabIndex = 3265
        Me.lblPurchase.Text = "အဝယ်"
        '
        'lblVou
        '
        Me.lblVou.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblVou.AutoSize = True
        Me.lblVou.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblVou.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblVou.ForeColor = System.Drawing.Color.Black
        Me.lblVou.Location = New System.Drawing.Point(7, 6)
        Me.lblVou.Name = "lblVou"
        Me.lblVou.Size = New System.Drawing.Size(109, 26)
        Me.lblVou.TabIndex = 3323
        Me.lblVou.Text = "အဝယ်ဘောင်ချာ"
        '
        'pnlPurchase
        '
        Me.pnlPurchase.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlPurchase.Controls.Add(Me.lblPurchase)
        Me.pnlPurchase.Location = New System.Drawing.Point(894, 14)
        Me.pnlPurchase.Name = "pnlPurchase"
        Me.pnlPurchase.Size = New System.Drawing.Size(122, 39)
        Me.pnlPurchase.TabIndex = 3433
        '
        'pnlDraft
        '
        Me.pnlDraft.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlDraft.Controls.Add(Me.lblDraft)
        Me.pnlDraft.Location = New System.Drawing.Point(1021, 14)
        Me.pnlDraft.Name = "pnlDraft"
        Me.pnlDraft.Size = New System.Drawing.Size(122, 39)
        Me.pnlDraft.TabIndex = 3434
        '
        'pnlVou
        '
        Me.pnlVou.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlVou.Controls.Add(Me.lblVou)
        Me.pnlVou.Location = New System.Drawing.Point(1148, 14)
        Me.pnlVou.Name = "pnlVou"
        Me.pnlVou.Size = New System.Drawing.Size(122, 39)
        Me.pnlVou.TabIndex = 3434
        '
        'ChkConsig
        '
        Me.ChkConsig.AutoSize = True
        Me.ChkConsig.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.ChkConsig.Location = New System.Drawing.Point(159, 18)
        Me.ChkConsig.Name = "ChkConsig"
        Me.ChkConsig.Size = New System.Drawing.Size(82, 30)
        Me.ChkConsig.TabIndex = 3500
        Me.ChkConsig.Text = "Consign"
        Me.ChkConsig.UseVisualStyleBackColor = True
        '
        'ChkPurByCury
        '
        Me.ChkPurByCury.AutoSize = True
        Me.ChkPurByCury.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.ChkPurByCury.Location = New System.Drawing.Point(280, 18)
        Me.ChkPurByCury.Name = "ChkPurByCury"
        Me.ChkPurByCury.Size = New System.Drawing.Size(87, 30)
        Me.ChkPurByCury.TabIndex = 3501
        Me.ChkPurByCury.Text = "Currency"
        Me.ChkPurByCury.UseVisualStyleBackColor = True
        '
        'lblF11
        '
        Me.lblF11.AutoSize = True
        Me.lblF11.BackColor = System.Drawing.Color.Transparent
        Me.lblF11.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblF11.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.lblF11.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lblF11.Location = New System.Drawing.Point(93, 20)
        Me.lblF11.Name = "lblF11"
        Me.lblF11.Size = New System.Drawing.Size(33, 26)
        Me.lblF11.TabIndex = 3503
        Me.lblF11.Text = "F11"
        '
        'lblDiscount
        '
        Me.lblDiscount.AutoSize = True
        Me.lblDiscount.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblDiscount.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.lblDiscount.ForeColor = System.Drawing.Color.Black
        Me.lblDiscount.Location = New System.Drawing.Point(20, 20)
        Me.lblDiscount.Name = "lblDiscount"
        Me.lblDiscount.Size = New System.Drawing.Size(67, 26)
        Me.lblDiscount.TabIndex = 3502
        Me.lblDiscount.Text = "Discount"
        '
        'UC_POut2
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.Controls.Add(Me.lblF11)
        Me.Controls.Add(Me.lblDiscount)
        Me.Controls.Add(Me.ChkPurByCury)
        Me.Controls.Add(Me.ChkConsig)
        Me.Controls.Add(Me.pnlVou)
        Me.Controls.Add(Me.pnlDraft)
        Me.Controls.Add(Me.pnlPurchase)
        Me.Controls.Add(Me.DataGridView2)
        Me.Controls.Add(Me.lblSubTotal)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.Name = "UC_POut2"
        Me.Size = New System.Drawing.Size(1280, 65)
        CType(Me.DataGridView2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlPurchase.ResumeLayout(False)
        Me.pnlPurchase.PerformLayout()
        Me.pnlDraft.ResumeLayout(False)
        Me.pnlDraft.PerformLayout()
        Me.pnlVou.ResumeLayout(False)
        Me.pnlVou.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblSubTotal As Label
    Friend WithEvents PrintPreviewDialog1 As PrintPreviewDialog
    Friend WithEvents DataGridView2 As DataGridView
    Friend WithEvents lblDraft As Label
    Friend WithEvents lblPurchase As Label
    Friend WithEvents lblVou As Label
    Friend WithEvents pnlPurchase As Panel
    Friend WithEvents pnlDraft As Panel
    Friend WithEvents pnlVou As Panel
    Friend WithEvents ChkConsig As CheckBox
    Friend WithEvents ChkPurByCury As CheckBox
    Friend WithEvents lblF11 As Label
    Friend WithEvents lblDiscount As Label
End Class
