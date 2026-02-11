<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UCReportOut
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
        Me.lblCashBook = New System.Windows.Forms.Label()
        Me.lblPOS = New System.Windows.Forms.Label()
        Me.pnlCashBook = New System.Windows.Forms.Panel()
        Me.pnlPOS = New System.Windows.Forms.Panel()
        Me.pnlCashBook.SuspendLayout()
        Me.pnlPOS.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblCashBook
        '
        Me.lblCashBook.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblCashBook.AutoSize = True
        Me.lblCashBook.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblCashBook.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCashBook.ForeColor = System.Drawing.Color.Black
        Me.lblCashBook.Location = New System.Drawing.Point(18, 6)
        Me.lblCashBook.Name = "lblCashBook"
        Me.lblCashBook.Size = New System.Drawing.Size(68, 26)
        Me.lblCashBook.TabIndex = 3325
        Me.lblCashBook.Text = "ငွေစာရင်း"
        Me.lblCashBook.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblPOS
        '
        Me.lblPOS.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblPOS.AutoSize = True
        Me.lblPOS.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblPOS.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPOS.ForeColor = System.Drawing.Color.Black
        Me.lblPOS.Location = New System.Drawing.Point(30, 6)
        Me.lblPOS.Name = "lblPOS"
        Me.lblPOS.Size = New System.Drawing.Size(39, 26)
        Me.lblPOS.TabIndex = 3328
        Me.lblPOS.Text = "POS"
        Me.lblPOS.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pnlCashBook
        '
        Me.pnlCashBook.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlCashBook.Controls.Add(Me.lblCashBook)
        Me.pnlCashBook.Location = New System.Drawing.Point(1057, 14)
        Me.pnlCashBook.Name = "pnlCashBook"
        Me.pnlCashBook.Size = New System.Drawing.Size(104, 39)
        Me.pnlCashBook.TabIndex = 3434
        '
        'pnlPOS
        '
        Me.pnlPOS.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlPOS.Controls.Add(Me.lblPOS)
        Me.pnlPOS.Location = New System.Drawing.Point(1165, 14)
        Me.pnlPOS.Name = "pnlPOS"
        Me.pnlPOS.Size = New System.Drawing.Size(104, 39)
        Me.pnlPOS.TabIndex = 3435
        '
        'UCReportOut
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.Controls.Add(Me.pnlPOS)
        Me.Controls.Add(Me.pnlCashBook)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.Name = "UCReportOut"
        Me.Size = New System.Drawing.Size(1280, 65)
        Me.pnlCashBook.ResumeLayout(False)
        Me.pnlCashBook.PerformLayout()
        Me.pnlPOS.ResumeLayout(False)
        Me.pnlPOS.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents lblCashBook As Label
    Friend WithEvents lblPOS As Label
    Friend WithEvents pnlCashBook As Panel
    Friend WithEvents pnlPOS As Panel
End Class
