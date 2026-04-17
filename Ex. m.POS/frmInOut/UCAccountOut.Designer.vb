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
        Me.lblFix = New System.Windows.Forms.Label()
        Me.PrintPreviewDialog1 = New System.Windows.Forms.PrintPreviewDialog()
        Me.lblCredit = New System.Windows.Forms.Label()
        Me.lblCA = New System.Windows.Forms.Label()
        Me.pnlCashBook = New System.Windows.Forms.Panel()
        Me.pnlLedger = New System.Windows.Forms.Panel()
        Me.pnlCashAccount = New System.Windows.Forms.Panel()
        Me.pnlCredit = New System.Windows.Forms.Panel()
        Me.pnlCashBook.SuspendLayout()
        Me.pnlLedger.SuspendLayout()
        Me.pnlCashAccount.SuspendLayout()
        Me.pnlCredit.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblCashBook
        '
        Me.lblCashBook.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblCashBook.AutoSize = True
        Me.lblCashBook.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblCashBook.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCashBook.ForeColor = System.Drawing.Color.Black
        Me.lblCashBook.Location = New System.Drawing.Point(14, 7)
        Me.lblCashBook.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblCashBook.Name = "lblCashBook"
        Me.lblCashBook.Size = New System.Drawing.Size(75, 26)
        Me.lblCashBook.TabIndex = 3329
        Me.lblCashBook.Text = "CashBook"
        '
        'lblFix
        '
        Me.lblFix.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblFix.AutoSize = True
        Me.lblFix.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblFix.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblFix.ForeColor = System.Drawing.Color.Black
        Me.lblFix.Location = New System.Drawing.Point(4, 7)
        Me.lblFix.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblFix.Name = "lblFix"
        Me.lblFix.Size = New System.Drawing.Size(96, 26)
        Me.lblFix.TabIndex = 3327
        Me.lblFix.Text = "Trial Balance"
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
        'lblCredit
        '
        Me.lblCredit.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblCredit.AutoSize = True
        Me.lblCredit.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblCredit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCredit.ForeColor = System.Drawing.Color.Black
        Me.lblCredit.Location = New System.Drawing.Point(22, 7)
        Me.lblCredit.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblCredit.Name = "lblCredit"
        Me.lblCredit.Size = New System.Drawing.Size(58, 26)
        Me.lblCredit.TabIndex = 3334
        Me.lblCredit.Text = "အကြွေး"
        '
        'lblCA
        '
        Me.lblCA.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblCA.AutoSize = True
        Me.lblCA.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblCA.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCA.ForeColor = System.Drawing.Color.Black
        Me.lblCA.Location = New System.Drawing.Point(3, 7)
        Me.lblCA.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblCA.Name = "lblCA"
        Me.lblCA.Size = New System.Drawing.Size(98, 26)
        Me.lblCA.TabIndex = 3336
        Me.lblCA.Text = "Cash Account"
        '
        'pnlCashBook
        '
        Me.pnlCashBook.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlCashBook.Controls.Add(Me.lblCashBook)
        Me.pnlCashBook.Location = New System.Drawing.Point(844, 14)
        Me.pnlCashBook.Name = "pnlCashBook"
        Me.pnlCashBook.Size = New System.Drawing.Size(104, 39)
        Me.pnlCashBook.TabIndex = 3432
        '
        'pnlLedger
        '
        Me.pnlLedger.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlLedger.Controls.Add(Me.lblFix)
        Me.pnlLedger.Location = New System.Drawing.Point(951, 14)
        Me.pnlLedger.Name = "pnlLedger"
        Me.pnlLedger.Size = New System.Drawing.Size(104, 39)
        Me.pnlLedger.TabIndex = 3433
        '
        'pnlCashAccount
        '
        Me.pnlCashAccount.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlCashAccount.Controls.Add(Me.lblCA)
        Me.pnlCashAccount.Location = New System.Drawing.Point(1165, 14)
        Me.pnlCashAccount.Name = "pnlCashAccount"
        Me.pnlCashAccount.Size = New System.Drawing.Size(104, 39)
        Me.pnlCashAccount.TabIndex = 3435
        '
        'pnlCredit
        '
        Me.pnlCredit.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlCredit.Controls.Add(Me.lblCredit)
        Me.pnlCredit.Location = New System.Drawing.Point(1058, 14)
        Me.pnlCredit.Name = "pnlCredit"
        Me.pnlCredit.Size = New System.Drawing.Size(104, 39)
        Me.pnlCredit.TabIndex = 3434
        '
        'UCAccountOut
        '
        Me.AccessibleDescription = " "
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.Controls.Add(Me.pnlCashAccount)
        Me.Controls.Add(Me.pnlLedger)
        Me.Controls.Add(Me.pnlCredit)
        Me.Controls.Add(Me.pnlCashBook)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(2, 4, 2, 4)
        Me.Name = "UCAccountOut"
        Me.Size = New System.Drawing.Size(1280, 65)
        Me.pnlCashBook.ResumeLayout(False)
        Me.pnlCashBook.PerformLayout()
        Me.pnlLedger.ResumeLayout(False)
        Me.pnlLedger.PerformLayout()
        Me.pnlCashAccount.ResumeLayout(False)
        Me.pnlCashAccount.PerformLayout()
        Me.pnlCredit.ResumeLayout(False)
        Me.pnlCredit.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents lblCashBook As Label
    Friend WithEvents lblFix As Label
    Friend WithEvents PrintPreviewDialog1 As PrintPreviewDialog
    Friend WithEvents lblCredit As Label
    Friend WithEvents lblCA As Label
    Friend WithEvents pnlCashBook As Panel
    Friend WithEvents pnlLedger As Panel
    Friend WithEvents pnlCashAccount As Panel
    Friend WithEvents pnlCredit As Panel
End Class
