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
        Me.lblDraft = New System.Windows.Forms.Label()
        Me.lblSale = New System.Windows.Forms.Label()
        Me.lblVr = New System.Windows.Forms.Label()
        Me.PrintPreviewDialog1 = New System.Windows.Forms.PrintPreviewDialog()
        Me.pnlSale = New System.Windows.Forms.Panel()
        Me.pnlDraft = New System.Windows.Forms.Panel()
        Me.pnlVou = New System.Windows.Forms.Panel()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.chkSaleFoc = New System.Windows.Forms.CheckBox()
        Me.pnlSale.SuspendLayout()
        Me.pnlDraft.SuspendLayout()
        Me.pnlVou.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblDraft
        '
        Me.lblDraft.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblDraft.AutoSize = True
        Me.lblDraft.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblDraft.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.lblDraft.ForeColor = System.Drawing.Color.Black
        Me.lblDraft.Location = New System.Drawing.Point(3, 8)
        Me.lblDraft.Name = "lblDraft"
        Me.lblDraft.Size = New System.Drawing.Size(102, 26)
        Me.lblDraft.TabIndex = 3245
        Me.lblDraft.Text = "အရောင်းဆိုင်းငံ့"
        '
        'lblSale
        '
        Me.lblSale.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblSale.AutoSize = True
        Me.lblSale.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblSale.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSale.ForeColor = System.Drawing.Color.Black
        Me.lblSale.Location = New System.Drawing.Point(23, 8)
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
        Me.lblVr.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.lblVr.ForeColor = System.Drawing.Color.Black
        Me.lblVr.Location = New System.Drawing.Point(0, 8)
        Me.lblVr.Name = "lblVr"
        Me.lblVr.Size = New System.Drawing.Size(122, 26)
        Me.lblVr.TabIndex = 3250
        Me.lblVr.Text = "အရောင်းဘောင်ချာ"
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
        'pnlSale
        '
        Me.pnlSale.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlSale.Controls.Add(Me.lblSale)
        Me.pnlSale.Location = New System.Drawing.Point(892, 14)
        Me.pnlSale.Name = "pnlSale"
        Me.pnlSale.Size = New System.Drawing.Size(122, 39)
        Me.pnlSale.TabIndex = 3431
        '
        'pnlDraft
        '
        Me.pnlDraft.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlDraft.Controls.Add(Me.lblDraft)
        Me.pnlDraft.Location = New System.Drawing.Point(1018, 14)
        Me.pnlDraft.Name = "pnlDraft"
        Me.pnlDraft.Size = New System.Drawing.Size(122, 39)
        Me.pnlDraft.TabIndex = 3432
        '
        'pnlVou
        '
        Me.pnlVou.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlVou.Controls.Add(Me.lblVr)
        Me.pnlVou.Location = New System.Drawing.Point(1144, 14)
        Me.pnlVou.Name = "pnlVou"
        Me.pnlVou.Size = New System.Drawing.Size(122, 39)
        Me.pnlVou.TabIndex = 3433
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Label4.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.Label4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Label4.Location = New System.Drawing.Point(92, 20)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(33, 26)
        Me.Label4.TabIndex = 3498
        Me.Label4.Text = "F11"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Label10.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.Label10.ForeColor = System.Drawing.Color.Black
        Me.Label10.Location = New System.Drawing.Point(19, 20)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(67, 26)
        Me.Label10.TabIndex = 3497
        Me.Label10.Text = "Discount"
        '
        'chkSaleFoc
        '
        Me.chkSaleFoc.AutoSize = True
        Me.chkSaleFoc.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.chkSaleFoc.Location = New System.Drawing.Point(173, 18)
        Me.chkSaleFoc.Name = "chkSaleFoc"
        Me.chkSaleFoc.Size = New System.Drawing.Size(57, 30)
        Me.chkSaleFoc.TabIndex = 3499
        Me.chkSaleFoc.Text = "FOC"
        Me.chkSaleFoc.UseVisualStyleBackColor = True
        '
        'UCSaleOut
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.Controls.Add(Me.chkSaleFoc)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.pnlVou)
        Me.Controls.Add(Me.pnlDraft)
        Me.Controls.Add(Me.pnlSale)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!)
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Name = "UCSaleOut"
        Me.Size = New System.Drawing.Size(1280, 65)
        Me.pnlSale.ResumeLayout(False)
        Me.pnlSale.PerformLayout()
        Me.pnlDraft.ResumeLayout(False)
        Me.pnlDraft.PerformLayout()
        Me.pnlVou.ResumeLayout(False)
        Me.pnlVou.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblDraft As Label
    Friend WithEvents lblSale As Label
    Friend WithEvents lblVr As Label
    Friend WithEvents PrintPreviewDialog1 As PrintPreviewDialog
    Friend WithEvents pnlSale As Panel
    Friend WithEvents pnlDraft As Panel
    Friend WithEvents pnlVou As Panel
    Friend WithEvents Label4 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents chkSaleFoc As CheckBox
End Class
