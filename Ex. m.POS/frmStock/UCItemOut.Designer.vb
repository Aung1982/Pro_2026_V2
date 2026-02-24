<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class UCItemOut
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
        Me.lblItem = New System.Windows.Forms.Label()
        Me.lblHistory = New System.Windows.Forms.Label()
        Me.lblStock = New System.Windows.Forms.Label()
        Me.lblPrice = New System.Windows.Forms.Label()
        Me.pnlPrice = New System.Windows.Forms.Panel()
        Me.pnlStock = New System.Windows.Forms.Panel()
        Me.pnlHistory = New System.Windows.Forms.Panel()
        Me.pnlPrice.SuspendLayout()
        Me.pnlStock.SuspendLayout()
        Me.pnlHistory.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblItem
        '
        Me.lblItem.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblItem.AutoSize = True
        Me.lblItem.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblItem.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblItem.ForeColor = System.Drawing.Color.Black
        Me.lblItem.Location = New System.Drawing.Point(181, 13)
        Me.lblItem.Name = "lblItem"
        Me.lblItem.Size = New System.Drawing.Size(74, 26)
        Me.lblItem.TabIndex = 3313
        Me.lblItem.Text = "ကုန်ပစ္စည်း"
        Me.lblItem.Visible = False
        '
        'lblHistory
        '
        Me.lblHistory.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblHistory.AutoSize = True
        Me.lblHistory.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblHistory.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblHistory.ForeColor = System.Drawing.Color.Black
        Me.lblHistory.Location = New System.Drawing.Point(30, 6)
        Me.lblHistory.Name = "lblHistory"
        Me.lblHistory.Size = New System.Drawing.Size(57, 26)
        Me.lblHistory.TabIndex = 3312
        Me.lblHistory.Text = "History"
        '
        'lblStock
        '
        Me.lblStock.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblStock.AutoSize = True
        Me.lblStock.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblStock.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStock.ForeColor = System.Drawing.Color.Black
        Me.lblStock.Location = New System.Drawing.Point(8, 6)
        Me.lblStock.Name = "lblStock"
        Me.lblStock.Size = New System.Drawing.Size(98, 26)
        Me.lblStock.TabIndex = 3316
        Me.lblStock.Text = "ကုန်စာရင်းချုပ်"
        '
        'lblPrice
        '
        Me.lblPrice.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblPrice.AutoSize = True
        Me.lblPrice.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblPrice.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPrice.ForeColor = System.Drawing.Color.Black
        Me.lblPrice.Location = New System.Drawing.Point(1, 6)
        Me.lblPrice.Name = "lblPrice"
        Me.lblPrice.Size = New System.Drawing.Size(113, 26)
        Me.lblPrice.TabIndex = 3318
        Me.lblPrice.Text = "ရောင်းဈေးပြင်ရန်"
        '
        'pnlPrice
        '
        Me.pnlPrice.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlPrice.Controls.Add(Me.lblPrice)
        Me.pnlPrice.Location = New System.Drawing.Point(916, 14)
        Me.pnlPrice.Name = "pnlPrice"
        Me.pnlPrice.Size = New System.Drawing.Size(115, 39)
        Me.pnlPrice.TabIndex = 3435
        '
        'pnlStock
        '
        Me.pnlStock.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlStock.Controls.Add(Me.lblStock)
        Me.pnlStock.Location = New System.Drawing.Point(1035, 14)
        Me.pnlStock.Name = "pnlStock"
        Me.pnlStock.Size = New System.Drawing.Size(115, 39)
        Me.pnlStock.TabIndex = 3436
        '
        'pnlHistory
        '
        Me.pnlHistory.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlHistory.Controls.Add(Me.lblHistory)
        Me.pnlHistory.Location = New System.Drawing.Point(1154, 14)
        Me.pnlHistory.Name = "pnlHistory"
        Me.pnlHistory.Size = New System.Drawing.Size(115, 39)
        Me.pnlHistory.TabIndex = 3437
        '
        'UCItemOut
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.Controls.Add(Me.pnlHistory)
        Me.Controls.Add(Me.pnlStock)
        Me.Controls.Add(Me.pnlPrice)
        Me.Controls.Add(Me.lblItem)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.Name = "UCItemOut"
        Me.Size = New System.Drawing.Size(1280, 65)
        Me.pnlPrice.ResumeLayout(False)
        Me.pnlPrice.PerformLayout()
        Me.pnlStock.ResumeLayout(False)
        Me.pnlStock.PerformLayout()
        Me.pnlHistory.ResumeLayout(False)
        Me.pnlHistory.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblItem As Label
    Friend WithEvents lblHistory As Label
    Friend WithEvents lblStock As Label
    Friend WithEvents lblPrice As Label
    Friend WithEvents pnlPrice As Panel
    Friend WithEvents pnlStock As Panel
    Friend WithEvents pnlHistory As Panel
End Class
