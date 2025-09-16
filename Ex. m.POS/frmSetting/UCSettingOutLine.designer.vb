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
        Me.lblRcd = New System.Windows.Forms.Label()
        Me.lblPrtVr = New System.Windows.Forms.Label()
        Me.lblDb = New System.Windows.Forms.Label()
        Me.imgPtr = New System.Windows.Forms.PictureBox()
        Me.imgRcd = New System.Windows.Forms.PictureBox()
        Me.imgPermission = New System.Windows.Forms.PictureBox()
        Me.imgShop = New System.Windows.Forms.PictureBox()
        CType(Me.imgPtr, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgRcd, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgPermission, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgShop, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblShopDetails
        '
        Me.lblShopDetails.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblShopDetails.AutoSize = True
        Me.lblShopDetails.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblShopDetails.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblShopDetails.ForeColor = System.Drawing.Color.White
        Me.lblShopDetails.Location = New System.Drawing.Point(856, 14)
        Me.lblShopDetails.Name = "lblShopDetails"
        Me.lblShopDetails.Size = New System.Drawing.Size(99, 26)
        Me.lblShopDetails.TabIndex = 3221
        Me.lblShopDetails.Text = "အချက်အလက်"
        '
        'lblPermission
        '
        Me.lblPermission.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblPermission.AutoSize = True
        Me.lblPermission.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblPermission.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPermission.ForeColor = System.Drawing.Color.White
        Me.lblPermission.Location = New System.Drawing.Point(971, 14)
        Me.lblPermission.Name = "lblPermission"
        Me.lblPermission.Size = New System.Drawing.Size(73, 26)
        Me.lblPermission.TabIndex = 3241
        Me.lblPermission.Text = "လုပ်ပိုင်ခွင့်"
        '
        'lblRcd
        '
        Me.lblRcd.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblRcd.AutoSize = True
        Me.lblRcd.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblRcd.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRcd.ForeColor = System.Drawing.Color.White
        Me.lblRcd.Location = New System.Drawing.Point(1068, 14)
        Me.lblRcd.Name = "lblRcd"
        Me.lblRcd.Size = New System.Drawing.Size(88, 26)
        Me.lblRcd.TabIndex = 3243
        Me.lblRcd.Text = "မှတ်တမ်းများ"
        '
        'lblPrtVr
        '
        Me.lblPrtVr.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblPrtVr.AutoSize = True
        Me.lblPrtVr.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblPrtVr.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPrtVr.ForeColor = System.Drawing.Color.White
        Me.lblPrtVr.Location = New System.Drawing.Point(1186, 14)
        Me.lblPrtVr.Name = "lblPrtVr"
        Me.lblPrtVr.Size = New System.Drawing.Size(55, 26)
        Me.lblPrtVr.TabIndex = 3247
        Me.lblPrtVr.Text = "Printer"
        '
        'lblDb
        '
        Me.lblDb.AutoSize = True
        Me.lblDb.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblDb.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold)
        Me.lblDb.ForeColor = System.Drawing.Color.White
        Me.lblDb.Location = New System.Drawing.Point(3, 0)
        Me.lblDb.Name = "lblDb"
        Me.lblDb.Size = New System.Drawing.Size(71, 26)
        Me.lblDb.TabIndex = 3249
        Me.lblDb.Text = "Database"
        Me.lblDb.Visible = False
        '
        'imgPtr
        '
        Me.imgPtr.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.imgPtr.BackgroundImage = Global.Ex.m.POS.My.Resources.Resources.sale_select2
        Me.imgPtr.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.imgPtr.Location = New System.Drawing.Point(1178, 43)
        Me.imgPtr.Name = "imgPtr"
        Me.imgPtr.Size = New System.Drawing.Size(75, 11)
        Me.imgPtr.TabIndex = 3323
        Me.imgPtr.TabStop = False
        '
        'imgRcd
        '
        Me.imgRcd.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.imgRcd.BackgroundImage = Global.Ex.m.POS.My.Resources.Resources.sale_select2
        Me.imgRcd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.imgRcd.Location = New System.Drawing.Point(1075, 43)
        Me.imgRcd.Name = "imgRcd"
        Me.imgRcd.Size = New System.Drawing.Size(75, 11)
        Me.imgRcd.TabIndex = 3324
        Me.imgRcd.TabStop = False
        '
        'imgPermission
        '
        Me.imgPermission.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.imgPermission.BackgroundImage = Global.Ex.m.POS.My.Resources.Resources.sale_select2
        Me.imgPermission.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.imgPermission.Location = New System.Drawing.Point(971, 43)
        Me.imgPermission.Name = "imgPermission"
        Me.imgPermission.Size = New System.Drawing.Size(75, 11)
        Me.imgPermission.TabIndex = 3325
        Me.imgPermission.TabStop = False
        '
        'imgShop
        '
        Me.imgShop.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.imgShop.BackgroundImage = Global.Ex.m.POS.My.Resources.Resources.sale_select2
        Me.imgShop.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.imgShop.Location = New System.Drawing.Point(869, 43)
        Me.imgShop.Name = "imgShop"
        Me.imgShop.Size = New System.Drawing.Size(75, 11)
        Me.imgShop.TabIndex = 3328
        Me.imgShop.TabStop = False
        '
        'UCSettingOutLine
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Controls.Add(Me.imgShop)
        Me.Controls.Add(Me.imgPermission)
        Me.Controls.Add(Me.imgRcd)
        Me.Controls.Add(Me.imgPtr)
        Me.Controls.Add(Me.lblDb)
        Me.Controls.Add(Me.lblPrtVr)
        Me.Controls.Add(Me.lblRcd)
        Me.Controls.Add(Me.lblPermission)
        Me.Controls.Add(Me.lblShopDetails)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!)
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.Name = "UCSettingOutLine"
        Me.Size = New System.Drawing.Size(1280, 65)
        CType(Me.imgPtr, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgRcd, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgPermission, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgShop, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblShopDetails As Label
    Friend WithEvents lblPermission As Label
    Friend WithEvents lblRcd As Label
    Friend WithEvents lblPrtVr As Label
    Friend WithEvents lblDb As Label
    Friend WithEvents imgPtr As PictureBox
    Friend WithEvents imgRcd As PictureBox
    Friend WithEvents imgPermission As PictureBox
    Friend WithEvents imgShop As PictureBox
End Class
