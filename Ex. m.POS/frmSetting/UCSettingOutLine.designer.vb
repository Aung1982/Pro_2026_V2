<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class UCSettingOutLine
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
        Me.lblShopDetails = New System.Windows.Forms.Label()
        Me.lblPermission = New System.Windows.Forms.Label()
        Me.lblLog = New System.Windows.Forms.Label()
        Me.lblPrtVr = New System.Windows.Forms.Label()
        Me.pnlShopDetails = New System.Windows.Forms.Panel()
        Me.pnlPermission = New System.Windows.Forms.Panel()
        Me.pnlLog = New System.Windows.Forms.Panel()
        Me.pnlPrtVr = New System.Windows.Forms.Panel()
        Me.pnlCashAccount = New System.Windows.Forms.Panel()
        Me.lblCashAccount = New System.Windows.Forms.Label()
        Me.pnlShopDetails.SuspendLayout()
        Me.pnlPermission.SuspendLayout()
        Me.pnlLog.SuspendLayout()
        Me.pnlPrtVr.SuspendLayout()
        Me.pnlCashAccount.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblShopDetails
        '
        Me.lblShopDetails.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblShopDetails.AutoSize = True
        Me.lblShopDetails.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblShopDetails.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblShopDetails.ForeColor = System.Drawing.Color.Black
        Me.lblShopDetails.Location = New System.Drawing.Point(8, 6)
        Me.lblShopDetails.Name = "lblShopDetails"
        Me.lblShopDetails.Size = New System.Drawing.Size(84, 26)
        Me.lblShopDetails.TabIndex = 3221
        Me.lblShopDetails.Text = "Shop Setup"
        '
        'lblPermission
        '
        Me.lblPermission.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblPermission.AutoSize = True
        Me.lblPermission.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblPermission.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPermission.ForeColor = System.Drawing.Color.Black
        Me.lblPermission.Location = New System.Drawing.Point(15, 6)
        Me.lblPermission.Name = "lblPermission"
        Me.lblPermission.Size = New System.Drawing.Size(73, 26)
        Me.lblPermission.TabIndex = 3241
        Me.lblPermission.Text = "လုပ်ပိုင်ခွင့်"
        '
        'lblLog
        '
        Me.lblLog.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblLog.AutoSize = True
        Me.lblLog.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblLog.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLog.ForeColor = System.Drawing.Color.Black
        Me.lblLog.Location = New System.Drawing.Point(20, 6)
        Me.lblLog.Name = "lblLog"
        Me.lblLog.Size = New System.Drawing.Size(62, 26)
        Me.lblLog.TabIndex = 3243
        Me.lblLog.Text = "MyShop"
        '
        'lblPrtVr
        '
        Me.lblPrtVr.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblPrtVr.AutoSize = True
        Me.lblPrtVr.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblPrtVr.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPrtVr.ForeColor = System.Drawing.Color.Black
        Me.lblPrtVr.Location = New System.Drawing.Point(24, 6)
        Me.lblPrtVr.Name = "lblPrtVr"
        Me.lblPrtVr.Size = New System.Drawing.Size(55, 26)
        Me.lblPrtVr.TabIndex = 3247
        Me.lblPrtVr.Text = "Printer"
        '
        'pnlShopDetails
        '
        Me.pnlShopDetails.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlShopDetails.Controls.Add(Me.lblShopDetails)
        Me.pnlShopDetails.Location = New System.Drawing.Point(735, 14)
        Me.pnlShopDetails.Name = "pnlShopDetails"
        Me.pnlShopDetails.Size = New System.Drawing.Size(104, 39)
        Me.pnlShopDetails.TabIndex = 3433
        '
        'pnlPermission
        '
        Me.pnlPermission.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlPermission.Controls.Add(Me.lblPermission)
        Me.pnlPermission.Location = New System.Drawing.Point(843, 14)
        Me.pnlPermission.Name = "pnlPermission"
        Me.pnlPermission.Size = New System.Drawing.Size(104, 39)
        Me.pnlPermission.TabIndex = 3434
        '
        'pnlLog
        '
        Me.pnlLog.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlLog.Controls.Add(Me.lblLog)
        Me.pnlLog.Location = New System.Drawing.Point(1165, 13)
        Me.pnlLog.Name = "pnlLog"
        Me.pnlLog.Size = New System.Drawing.Size(104, 39)
        Me.pnlLog.TabIndex = 3435
        '
        'pnlPrtVr
        '
        Me.pnlPrtVr.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlPrtVr.Controls.Add(Me.lblPrtVr)
        Me.pnlPrtVr.Location = New System.Drawing.Point(1058, 14)
        Me.pnlPrtVr.Name = "pnlPrtVr"
        Me.pnlPrtVr.Size = New System.Drawing.Size(104, 39)
        Me.pnlPrtVr.TabIndex = 3435
        '
        'pnlCashAccount
        '
        Me.pnlCashAccount.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlCashAccount.Controls.Add(Me.lblCashAccount)
        Me.pnlCashAccount.Location = New System.Drawing.Point(950, 14)
        Me.pnlCashAccount.Name = "pnlCashAccount"
        Me.pnlCashAccount.Size = New System.Drawing.Size(104, 39)
        Me.pnlCashAccount.TabIndex = 3434
        '
        'lblCashAccount
        '
        Me.lblCashAccount.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblCashAccount.AutoSize = True
        Me.lblCashAccount.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblCashAccount.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCashAccount.ForeColor = System.Drawing.Color.Black
        Me.lblCashAccount.Location = New System.Drawing.Point(17, 6)
        Me.lblCashAccount.Name = "lblCashAccount"
        Me.lblCashAccount.Size = New System.Drawing.Size(68, 26)
        Me.lblCashAccount.TabIndex = 3221
        Me.lblCashAccount.Text = "စာရင်းဖွင့်"
        '
        'UCSettingOutLine
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.Controls.Add(Me.pnlCashAccount)
        Me.Controls.Add(Me.pnlPrtVr)
        Me.Controls.Add(Me.pnlLog)
        Me.Controls.Add(Me.pnlPermission)
        Me.Controls.Add(Me.pnlShopDetails)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!)
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.Name = "UCSettingOutLine"
        Me.Size = New System.Drawing.Size(1280, 65)
        Me.pnlShopDetails.ResumeLayout(False)
        Me.pnlShopDetails.PerformLayout()
        Me.pnlPermission.ResumeLayout(False)
        Me.pnlPermission.PerformLayout()
        Me.pnlLog.ResumeLayout(False)
        Me.pnlLog.PerformLayout()
        Me.pnlPrtVr.ResumeLayout(False)
        Me.pnlPrtVr.PerformLayout()
        Me.pnlCashAccount.ResumeLayout(False)
        Me.pnlCashAccount.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents lblShopDetails As Label
    Friend WithEvents lblPermission As Label
    Friend WithEvents lblLog As Label
    Friend WithEvents lblPrtVr As Label
    Friend WithEvents pnlShopDetails As Panel
    Friend WithEvents pnlPermission As Panel
    Friend WithEvents pnlLog As Panel
    Friend WithEvents pnlPrtVr As Panel
    Friend WithEvents pnlCashAccount As Panel
    Friend WithEvents lblCashAccount As Label
End Class
