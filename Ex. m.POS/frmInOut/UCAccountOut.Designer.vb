<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class UCAccountOut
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(UCAccountOut))
        Me.lblCashBook = New System.Windows.Forms.Label()
        Me.lblTril = New System.Windows.Forms.Label()
        Me.PrintPreviewDialog1 = New System.Windows.Forms.PrintPreviewDialog()
        Me.lblLedger = New System.Windows.Forms.Label()
        Me.pnlCashBook = New System.Windows.Forms.Panel()
        Me.pnlTril = New System.Windows.Forms.Panel()
        Me.pnlLedger = New System.Windows.Forms.Panel()
        Me.pnlCredit = New System.Windows.Forms.Panel()
        Me.lblCredit = New System.Windows.Forms.Label()
        Me.pnlFixed = New System.Windows.Forms.Panel()
        Me.lblFixed = New System.Windows.Forms.Label()
        Me.pnlCashBook.SuspendLayout()
        Me.pnlTril.SuspendLayout()
        Me.pnlLedger.SuspendLayout()
        Me.pnlCredit.SuspendLayout()
        Me.pnlFixed.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblCashBook
        '
        Me.lblCashBook.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblCashBook.AutoSize = True
        Me.lblCashBook.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblCashBook.Font = New System.Drawing.Font("Pyidaungsu", 14.25!)
        Me.lblCashBook.ForeColor = System.Drawing.Color.Black
        Me.lblCashBook.Location = New System.Drawing.Point(31, 7)
        Me.lblCashBook.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblCashBook.Name = "lblCashBook"
        Me.lblCashBook.Size = New System.Drawing.Size(94, 33)
        Me.lblCashBook.TabIndex = 3329
        Me.lblCashBook.Text = "CashBook"
        '
        'lblTril
        '
        Me.lblTril.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTril.AutoSize = True
        Me.lblTril.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblTril.Font = New System.Drawing.Font("Pyidaungsu", 14.25!)
        Me.lblTril.ForeColor = System.Drawing.Color.Black
        Me.lblTril.Location = New System.Drawing.Point(17, 7)
        Me.lblTril.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblTril.Name = "lblTril"
        Me.lblTril.Size = New System.Drawing.Size(121, 33)
        Me.lblTril.TabIndex = 3327
        Me.lblTril.Text = "Trial Balance"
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
        'lblLedger
        '
        Me.lblLedger.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblLedger.AutoSize = True
        Me.lblLedger.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblLedger.Font = New System.Drawing.Font("Pyidaungsu", 14.25!)
        Me.lblLedger.ForeColor = System.Drawing.Color.Black
        Me.lblLedger.Location = New System.Drawing.Point(41, 7)
        Me.lblLedger.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblLedger.Name = "lblLedger"
        Me.lblLedger.Size = New System.Drawing.Size(70, 33)
        Me.lblLedger.TabIndex = 3334
        Me.lblLedger.Text = "Ledger"
        '
        'pnlCashBook
        '
        Me.pnlCashBook.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlCashBook.Controls.Add(Me.lblCashBook)
        Me.pnlCashBook.Location = New System.Drawing.Point(471, 34)
        Me.pnlCashBook.Name = "pnlCashBook"
        Me.pnlCashBook.Size = New System.Drawing.Size(155, 46)
        Me.pnlCashBook.TabIndex = 3432
        '
        'pnlTril
        '
        Me.pnlTril.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlTril.Controls.Add(Me.lblTril)
        Me.pnlTril.Location = New System.Drawing.Point(791, 34)
        Me.pnlTril.Name = "pnlTril"
        Me.pnlTril.Size = New System.Drawing.Size(155, 46)
        Me.pnlTril.TabIndex = 3433
        '
        'pnlLedger
        '
        Me.pnlLedger.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlLedger.Controls.Add(Me.lblLedger)
        Me.pnlLedger.Location = New System.Drawing.Point(631, 34)
        Me.pnlLedger.Name = "pnlLedger"
        Me.pnlLedger.Size = New System.Drawing.Size(155, 46)
        Me.pnlLedger.TabIndex = 3434
        '
        'pnlCredit
        '
        Me.pnlCredit.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlCredit.Controls.Add(Me.lblCredit)
        Me.pnlCredit.Location = New System.Drawing.Point(951, 34)
        Me.pnlCredit.Name = "pnlCredit"
        Me.pnlCredit.Size = New System.Drawing.Size(155, 46)
        Me.pnlCredit.TabIndex = 3434
        '
        'lblCredit
        '
        Me.lblCredit.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblCredit.AutoSize = True
        Me.lblCredit.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblCredit.Font = New System.Drawing.Font("Pyidaungsu", 14.25!)
        Me.lblCredit.ForeColor = System.Drawing.Color.Black
        Me.lblCredit.Location = New System.Drawing.Point(2, 7)
        Me.lblCredit.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblCredit.Name = "lblCredit"
        Me.lblCredit.Size = New System.Drawing.Size(151, 33)
        Me.lblCredit.TabIndex = 3327
        Me.lblCredit.Text = "အကြွေးစာရင်းချုပ်"
        '
        'pnlFixed
        '
        Me.pnlFixed.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlFixed.Controls.Add(Me.lblFixed)
        Me.pnlFixed.Location = New System.Drawing.Point(1111, 34)
        Me.pnlFixed.Name = "pnlFixed"
        Me.pnlFixed.Size = New System.Drawing.Size(155, 46)
        Me.pnlFixed.TabIndex = 3435
        '
        'lblFixed
        '
        Me.lblFixed.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblFixed.AutoSize = True
        Me.lblFixed.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblFixed.Font = New System.Drawing.Font("Pyidaungsu", 14.25!)
        Me.lblFixed.ForeColor = System.Drawing.Color.Black
        Me.lblFixed.Location = New System.Drawing.Point(3, 7)
        Me.lblFixed.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblFixed.Name = "lblFixed"
        Me.lblFixed.Size = New System.Drawing.Size(150, 33)
        Me.lblFixed.TabIndex = 3327
        Me.lblFixed.Text = "လစဉ်တန်ဖိုးလျှော့"
        '
        'UCAccountOut
        '
        Me.AccessibleDescription = " "
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.Controls.Add(Me.pnlFixed)
        Me.Controls.Add(Me.pnlCredit)
        Me.Controls.Add(Me.pnlTril)
        Me.Controls.Add(Me.pnlLedger)
        Me.Controls.Add(Me.pnlCashBook)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(2, 4, 2, 4)
        Me.Name = "UCAccountOut"
        Me.Size = New System.Drawing.Size(1280, 113)
        Me.pnlCashBook.ResumeLayout(False)
        Me.pnlCashBook.PerformLayout()
        Me.pnlTril.ResumeLayout(False)
        Me.pnlTril.PerformLayout()
        Me.pnlLedger.ResumeLayout(False)
        Me.pnlLedger.PerformLayout()
        Me.pnlCredit.ResumeLayout(False)
        Me.pnlCredit.PerformLayout()
        Me.pnlFixed.ResumeLayout(False)
        Me.pnlFixed.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents lblCashBook As Label
    Friend WithEvents lblTril As Label
    Friend WithEvents PrintPreviewDialog1 As PrintPreviewDialog
    Friend WithEvents lblLedger As Label
    Friend WithEvents pnlCashBook As Panel
    Friend WithEvents pnlTril As Panel
    Friend WithEvents pnlLedger As Panel
    Friend WithEvents pnlCredit As Panel
    Friend WithEvents lblCredit As Label
    Friend WithEvents pnlFixed As Panel
    Friend WithEvents lblFixed As Label
End Class
