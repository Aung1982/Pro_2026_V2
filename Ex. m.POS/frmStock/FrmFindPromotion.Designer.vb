<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmFindPromotion
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmFindPromotion))
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.txtData = New System.Windows.Forms.ComboBox()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.pnlShop = New System.Windows.Forms.Panel()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnItmCatg = New System.Windows.Forms.Label()
        Me.btnItmName = New System.Windows.Forms.Label()
        Me.btnItmBarcode = New System.Windows.Forms.Label()
        Me.btnItmAll = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.pnlItem = New System.Windows.Forms.Panel()
        Me.btnItmSubCatg = New System.Windows.Forms.Label()
        Me.btnItmBrand = New System.Windows.Forms.Label()
        Me.Panel1.SuspendLayout()
        Me.pnlItem.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.FromArgb(CType(CType(190, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(190, Byte), Integer))
        Me.Panel3.Location = New System.Drawing.Point(0, 37)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(488, 2)
        Me.Panel3.TabIndex = 3587
        '
        'txtData
        '
        Me.txtData.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.txtData.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.txtData.BackColor = System.Drawing.Color.White
        Me.txtData.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtData.ForeColor = System.Drawing.Color.Black
        Me.txtData.FormattingEnabled = True
        Me.txtData.Location = New System.Drawing.Point(20, 282)
        Me.txtData.Name = "txtData"
        Me.txtData.Size = New System.Drawing.Size(450, 41)
        Me.txtData.TabIndex = 3586
        '
        'Button4
        '
        Me.Button4.BackColor = System.Drawing.Color.Transparent
        Me.Button4.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.btn_7_2026
        Me.Button4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button4.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button4.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.Button4.Location = New System.Drawing.Point(149, 20)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(190, 50)
        Me.Button4.TabIndex = 3543
        Me.Button4.Text = "Search"
        Me.Button4.UseVisualStyleBackColor = False
        '
        'pnlShop
        '
        Me.pnlShop.AutoScroll = True
        Me.pnlShop.BackColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pnlShop.Location = New System.Drawing.Point(0, 73)
        Me.pnlShop.Name = "pnlShop"
        Me.pnlShop.Size = New System.Drawing.Size(488, 60)
        Me.pnlShop.TabIndex = 3583
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.ForeColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(107, Byte), Integer))
        Me.Label13.Location = New System.Drawing.Point(20, 41)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(56, 33)
        Me.Label13.TabIndex = 3581
        Me.Label13.Text = "Shop"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Label5.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(419, 8)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(65, 26)
        Me.Label5.TabIndex = 3584
        Me.Label5.Text = "Clear All"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(107, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(20, 134)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(54, 33)
        Me.Label1.TabIndex = 3582
        Me.Label1.Text = "Type"
        '
        'btnItmCatg
        '
        Me.btnItmCatg.BackColor = System.Drawing.Color.White
        Me.btnItmCatg.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnItmCatg.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnItmCatg.Location = New System.Drawing.Point(360, 8)
        Me.btnItmCatg.Name = "btnItmCatg"
        Me.btnItmCatg.Size = New System.Drawing.Size(110, 44)
        Me.btnItmCatg.TabIndex = 3550
        Me.btnItmCatg.Text = "အမျိုးအစား"
        Me.btnItmCatg.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnItmName
        '
        Me.btnItmName.BackColor = System.Drawing.Color.White
        Me.btnItmName.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnItmName.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnItmName.Location = New System.Drawing.Point(246, 8)
        Me.btnItmName.Name = "btnItmName"
        Me.btnItmName.Size = New System.Drawing.Size(110, 44)
        Me.btnItmName.TabIndex = 3549
        Me.btnItmName.Text = "အမည်"
        Me.btnItmName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnItmBarcode
        '
        Me.btnItmBarcode.BackColor = System.Drawing.Color.White
        Me.btnItmBarcode.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnItmBarcode.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnItmBarcode.Location = New System.Drawing.Point(133, 8)
        Me.btnItmBarcode.Name = "btnItmBarcode"
        Me.btnItmBarcode.Size = New System.Drawing.Size(110, 44)
        Me.btnItmBarcode.TabIndex = 3548
        Me.btnItmBarcode.Text = "Barcode"
        Me.btnItmBarcode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnItmAll
        '
        Me.btnItmAll.BackColor = System.Drawing.Color.White
        Me.btnItmAll.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnItmAll.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnItmAll.Location = New System.Drawing.Point(19, 8)
        Me.btnItmAll.Name = "btnItmAll"
        Me.btnItmAll.Size = New System.Drawing.Size(110, 44)
        Me.btnItmAll.TabIndex = 3547
        Me.btnItmAll.Text = "All"
        Me.btnItmAll.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Panel1
        '
        Me.Panel1.AutoScroll = True
        Me.Panel1.BackColor = System.Drawing.Color.White
        Me.Panel1.Controls.Add(Me.Button4)
        Me.Panel1.Location = New System.Drawing.Point(0, 330)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(488, 84)
        Me.Panel1.TabIndex = 3585
        '
        'pnlItem
        '
        Me.pnlItem.BackColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pnlItem.Controls.Add(Me.btnItmSubCatg)
        Me.pnlItem.Controls.Add(Me.btnItmBrand)
        Me.pnlItem.Controls.Add(Me.btnItmCatg)
        Me.pnlItem.Controls.Add(Me.btnItmName)
        Me.pnlItem.Controls.Add(Me.btnItmBarcode)
        Me.pnlItem.Controls.Add(Me.btnItmAll)
        Me.pnlItem.Location = New System.Drawing.Point(0, 170)
        Me.pnlItem.Name = "pnlItem"
        Me.pnlItem.Size = New System.Drawing.Size(488, 106)
        Me.pnlItem.TabIndex = 3580
        '
        'btnItmSubCatg
        '
        Me.btnItmSubCatg.BackColor = System.Drawing.Color.White
        Me.btnItmSubCatg.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnItmSubCatg.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnItmSubCatg.Location = New System.Drawing.Point(133, 56)
        Me.btnItmSubCatg.Name = "btnItmSubCatg"
        Me.btnItmSubCatg.Size = New System.Drawing.Size(110, 44)
        Me.btnItmSubCatg.TabIndex = 3552
        Me.btnItmSubCatg.Text = "အမျိုးအစားခွဲ"
        Me.btnItmSubCatg.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnItmBrand
        '
        Me.btnItmBrand.BackColor = System.Drawing.Color.White
        Me.btnItmBrand.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnItmBrand.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnItmBrand.Location = New System.Drawing.Point(19, 56)
        Me.btnItmBrand.Name = "btnItmBrand"
        Me.btnItmBrand.Size = New System.Drawing.Size(110, 44)
        Me.btnItmBrand.TabIndex = 3551
        Me.btnItmBrand.Text = "Brand"
        Me.btnItmBrand.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'FrmFindPromotion
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 26.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(488, 413)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.txtData)
        Me.Controls.Add(Me.pnlShop)
        Me.Controls.Add(Me.Label13)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.pnlItem)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmFindPromotion"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Filter"
        Me.Panel1.ResumeLayout(False)
        Me.pnlItem.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Panel3 As Panel
    Friend WithEvents txtData As ComboBox
    Friend WithEvents Button4 As Button
    Friend WithEvents pnlShop As Panel
    Friend WithEvents Label13 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents btnItmCatg As Label
    Friend WithEvents btnItmName As Label
    Friend WithEvents btnItmBarcode As Label
    Friend WithEvents btnItmAll As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents pnlItem As Panel
    Friend WithEvents btnItmSubCatg As Label
    Friend WithEvents btnItmBrand As Label
End Class
