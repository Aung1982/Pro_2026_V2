<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UCItemOut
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
        Me.lblItem = New System.Windows.Forms.Label()
        Me.lblSH = New System.Windows.Forms.Label()
        Me.lblSB = New System.Windows.Forms.Label()
        Me.lblSalePrice = New System.Windows.Forms.Label()
        Me.imgSalePrice = New System.Windows.Forms.PictureBox()
        Me.imgSB = New System.Windows.Forms.PictureBox()
        Me.imgItem = New System.Windows.Forms.PictureBox()
        Me.imgSH = New System.Windows.Forms.PictureBox()
        Me.btnOption = New System.Windows.Forms.PictureBox()
        CType(Me.imgSalePrice, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgSB, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgItem, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgSH, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnOption, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblItem
        '
        Me.lblItem.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblItem.AutoSize = True
        Me.lblItem.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblItem.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblItem.ForeColor = System.Drawing.Color.White
        Me.lblItem.Location = New System.Drawing.Point(1185, 12)
        Me.lblItem.Name = "lblItem"
        Me.lblItem.Size = New System.Drawing.Size(74, 26)
        Me.lblItem.TabIndex = 3313
        Me.lblItem.Text = "ကုန်ပစ္စည်း"
        '
        'lblSH
        '
        Me.lblSH.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblSH.AutoSize = True
        Me.lblSH.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblSH.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSH.ForeColor = System.Drawing.Color.White
        Me.lblSH.Location = New System.Drawing.Point(1067, 12)
        Me.lblSH.Name = "lblSH"
        Me.lblSH.Size = New System.Drawing.Size(96, 26)
        Me.lblSH.TabIndex = 3312
        Me.lblSH.Text = "Stock History"
        '
        'lblSB
        '
        Me.lblSB.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblSB.AutoSize = True
        Me.lblSB.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblSB.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSB.ForeColor = System.Drawing.Color.White
        Me.lblSB.Location = New System.Drawing.Point(962, 12)
        Me.lblSB.Name = "lblSB"
        Me.lblSB.Size = New System.Drawing.Size(93, 26)
        Me.lblSB.TabIndex = 3316
        Me.lblSB.Text = "Stock Ledger"
        '
        'lblSalePrice
        '
        Me.lblSalePrice.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblSalePrice.AutoSize = True
        Me.lblSalePrice.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblSalePrice.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSalePrice.ForeColor = System.Drawing.Color.White
        Me.lblSalePrice.Location = New System.Drawing.Point(864, 12)
        Me.lblSalePrice.Name = "lblSalePrice"
        Me.lblSalePrice.Size = New System.Drawing.Size(74, 26)
        Me.lblSalePrice.TabIndex = 3318
        Me.lblSalePrice.Text = "ရောင်းဈေး"
        '
        'imgSalePrice
        '
        Me.imgSalePrice.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.imgSalePrice.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.sale_select2
        Me.imgSalePrice.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.imgSalePrice.Location = New System.Drawing.Point(863, 42)
        Me.imgSalePrice.Name = "imgSalePrice"
        Me.imgSalePrice.Size = New System.Drawing.Size(75, 11)
        Me.imgSalePrice.TabIndex = 3319
        Me.imgSalePrice.TabStop = False
        '
        'imgSB
        '
        Me.imgSB.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.imgSB.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.sale_select2
        Me.imgSB.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.imgSB.Location = New System.Drawing.Point(971, 42)
        Me.imgSB.Name = "imgSB"
        Me.imgSB.Size = New System.Drawing.Size(75, 11)
        Me.imgSB.TabIndex = 3317
        Me.imgSB.TabStop = False
        '
        'imgItem
        '
        Me.imgItem.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.imgItem.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.sale_select_empty
        Me.imgItem.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.imgItem.Location = New System.Drawing.Point(1181, 42)
        Me.imgItem.Name = "imgItem"
        Me.imgItem.Size = New System.Drawing.Size(75, 11)
        Me.imgItem.TabIndex = 3315
        Me.imgItem.TabStop = False
        '
        'imgSH
        '
        Me.imgSH.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.imgSH.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.sale_select2
        Me.imgSH.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.imgSH.Location = New System.Drawing.Point(1076, 42)
        Me.imgSH.Name = "imgSH"
        Me.imgSH.Size = New System.Drawing.Size(75, 11)
        Me.imgSH.TabIndex = 3314
        Me.imgSH.TabStop = False
        '
        'btnOption
        '
        Me.btnOption.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.enter_img
        Me.btnOption.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnOption.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnOption.Enabled = False
        Me.btnOption.Location = New System.Drawing.Point(141, 9)
        Me.btnOption.Margin = New System.Windows.Forms.Padding(2, 4, 2, 4)
        Me.btnOption.Name = "btnOption"
        Me.btnOption.Size = New System.Drawing.Size(45, 45)
        Me.btnOption.TabIndex = 3332
        Me.btnOption.TabStop = False
        '
        'UCItemOut
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Controls.Add(Me.btnOption)
        Me.Controls.Add(Me.imgSalePrice)
        Me.Controls.Add(Me.lblSalePrice)
        Me.Controls.Add(Me.imgSB)
        Me.Controls.Add(Me.lblSB)
        Me.Controls.Add(Me.imgItem)
        Me.Controls.Add(Me.imgSH)
        Me.Controls.Add(Me.lblItem)
        Me.Controls.Add(Me.lblSH)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.Name = "UCItemOut"
        Me.Size = New System.Drawing.Size(1280, 65)
        CType(Me.imgSalePrice, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgSB, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgItem, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgSH, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnOption, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents imgItem As PictureBox
    Friend WithEvents imgSH As PictureBox
    Friend WithEvents lblItem As Label
    Friend WithEvents lblSH As Label
    Friend WithEvents imgSB As PictureBox
    Friend WithEvents lblSB As Label
    Friend WithEvents imgSalePrice As PictureBox
    Friend WithEvents lblSalePrice As Label
    Friend WithEvents btnOption As PictureBox
End Class
