<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmFindStockBalance2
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmFindStockBalance2))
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
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtEDate = New System.Windows.Forms.DateTimePicker()
        Me.txtSDate = New System.Windows.Forms.DateTimePicker()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.pnlDate = New System.Windows.Forms.Panel()
        Me.btnDtCustom = New System.Windows.Forms.Label()
        Me.btnDtMonth = New System.Windows.Forms.Label()
        Me.btnDtWeek = New System.Windows.Forms.Label()
        Me.btnDtToday = New System.Windows.Forms.Label()
        Me.Panel1.SuspendLayout()
        Me.pnlItem.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.pnlDate.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.FromArgb(CType(CType(190, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(190, Byte), Integer))
        Me.Panel3.Location = New System.Drawing.Point(0, 38)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(488, 2)
        Me.Panel3.TabIndex = 3595
        '
        'txtData
        '
        Me.txtData.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.txtData.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.txtData.BackColor = System.Drawing.Color.White
        Me.txtData.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtData.ForeColor = System.Drawing.Color.Black
        Me.txtData.FormattingEnabled = True
        Me.txtData.Location = New System.Drawing.Point(23, 282)
        Me.txtData.Name = "txtData"
        Me.txtData.Size = New System.Drawing.Size(450, 38)
        Me.txtData.TabIndex = 3594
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
        Me.Button4.Location = New System.Drawing.Point(151, 18)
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
        Me.pnlShop.Location = New System.Drawing.Point(0, 74)
        Me.pnlShop.Name = "pnlShop"
        Me.pnlShop.Size = New System.Drawing.Size(488, 60)
        Me.pnlShop.TabIndex = 3591
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.ForeColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(107, Byte), Integer))
        Me.Label13.Location = New System.Drawing.Point(23, 39)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(56, 33)
        Me.Label13.TabIndex = 3589
        Me.Label13.Text = "Shop"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Label5.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(420, 9)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(65, 26)
        Me.Label5.TabIndex = 3592
        Me.Label5.Text = "Clear All"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(107, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(23, 136)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(54, 33)
        Me.Label1.TabIndex = 3590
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
        Me.Panel1.Location = New System.Drawing.Point(0, 514)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(488, 84)
        Me.Panel1.TabIndex = 3593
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
        Me.pnlItem.Location = New System.Drawing.Point(0, 171)
        Me.pnlItem.Name = "pnlItem"
        Me.pnlItem.Size = New System.Drawing.Size(488, 106)
        Me.pnlItem.TabIndex = 3588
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
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(107, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(23, 420)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(76, 33)
        Me.Label2.TabIndex = 3597
        Me.Label2.Text = "Custom"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(107, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(23, 320)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(52, 33)
        Me.Label3.TabIndex = 3598
        Me.Label3.Text = "Date"
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.Panel2.Controls.Add(Me.Label4)
        Me.Panel2.Controls.Add(Me.txtEDate)
        Me.Panel2.Controls.Add(Me.txtSDate)
        Me.Panel2.Controls.Add(Me.Label6)
        Me.Panel2.Location = New System.Drawing.Point(0, 455)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(488, 59)
        Me.Panel2.TabIndex = 3599
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(233, 16)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(31, 30)
        Me.Label4.TabIndex = 3545
        Me.Label4.Text = "To"
        '
        'txtEDate
        '
        Me.txtEDate.CalendarMonthBackground = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.txtEDate.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtEDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtEDate.Location = New System.Drawing.Point(289, 11)
        Me.txtEDate.Name = "txtEDate"
        Me.txtEDate.Size = New System.Drawing.Size(130, 40)
        Me.txtEDate.TabIndex = 3544
        '
        'txtSDate
        '
        Me.txtSDate.CalendarMonthBackground = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.txtSDate.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtSDate.Location = New System.Drawing.Point(80, 11)
        Me.txtSDate.Name = "txtSDate"
        Me.txtSDate.Size = New System.Drawing.Size(130, 40)
        Me.txtSDate.TabIndex = 3543
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(23, 16)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(50, 30)
        Me.Label6.TabIndex = 3542
        Me.Label6.Text = "From"
        '
        'pnlDate
        '
        Me.pnlDate.BackColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pnlDate.Controls.Add(Me.btnDtCustom)
        Me.pnlDate.Controls.Add(Me.btnDtMonth)
        Me.pnlDate.Controls.Add(Me.btnDtWeek)
        Me.pnlDate.Controls.Add(Me.btnDtToday)
        Me.pnlDate.Location = New System.Drawing.Point(0, 356)
        Me.pnlDate.Name = "pnlDate"
        Me.pnlDate.Size = New System.Drawing.Size(488, 60)
        Me.pnlDate.TabIndex = 3596
        '
        'btnDtCustom
        '
        Me.btnDtCustom.BackColor = System.Drawing.Color.White
        Me.btnDtCustom.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDtCustom.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDtCustom.Location = New System.Drawing.Point(360, 8)
        Me.btnDtCustom.Name = "btnDtCustom"
        Me.btnDtCustom.Size = New System.Drawing.Size(110, 44)
        Me.btnDtCustom.TabIndex = 3550
        Me.btnDtCustom.Text = "Custom"
        Me.btnDtCustom.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnDtMonth
        '
        Me.btnDtMonth.BackColor = System.Drawing.Color.White
        Me.btnDtMonth.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDtMonth.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDtMonth.Location = New System.Drawing.Point(246, 8)
        Me.btnDtMonth.Name = "btnDtMonth"
        Me.btnDtMonth.Size = New System.Drawing.Size(110, 44)
        Me.btnDtMonth.TabIndex = 3549
        Me.btnDtMonth.Text = "This Month"
        Me.btnDtMonth.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnDtWeek
        '
        Me.btnDtWeek.BackColor = System.Drawing.Color.White
        Me.btnDtWeek.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDtWeek.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDtWeek.Location = New System.Drawing.Point(133, 8)
        Me.btnDtWeek.Name = "btnDtWeek"
        Me.btnDtWeek.Size = New System.Drawing.Size(110, 44)
        Me.btnDtWeek.TabIndex = 3548
        Me.btnDtWeek.Text = "This Week"
        Me.btnDtWeek.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnDtToday
        '
        Me.btnDtToday.BackColor = System.Drawing.Color.White
        Me.btnDtToday.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDtToday.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDtToday.Location = New System.Drawing.Point(19, 8)
        Me.btnDtToday.Name = "btnDtToday"
        Me.btnDtToday.Size = New System.Drawing.Size(110, 44)
        Me.btnDtToday.TabIndex = 3547
        Me.btnDtToday.Text = "Today"
        Me.btnDtToday.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'FrmFindStockBalance2
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 26.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(488, 597)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.pnlDate)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.txtData)
        Me.Controls.Add(Me.pnlShop)
        Me.Controls.Add(Me.Label13)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.pnlItem)
        Me.Controls.Add(Me.Label3)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmFindStockBalance2"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Filter"
        Me.Panel1.ResumeLayout(False)
        Me.pnlItem.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.pnlDate.ResumeLayout(False)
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
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label4 As Label
    Friend WithEvents txtEDate As DateTimePicker
    Friend WithEvents txtSDate As DateTimePicker
    Friend WithEvents Label6 As Label
    Friend WithEvents pnlDate As Panel
    Friend WithEvents btnDtCustom As Label
    Friend WithEvents btnDtMonth As Label
    Friend WithEvents btnDtWeek As Label
    Friend WithEvents btnDtToday As Label
End Class
