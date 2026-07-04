<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmFindSVr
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmFindSVr))
        Me.cboSearchType = New System.Windows.Forms.ComboBox()
        Me.pnlDate = New System.Windows.Forms.Panel()
        Me.btnDtCustom = New System.Windows.Forms.Label()
        Me.btnDtMonth = New System.Windows.Forms.Label()
        Me.btnDtWeek = New System.Windows.Forms.Label()
        Me.btnDtToday = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtEDate = New System.Windows.Forms.DateTimePicker()
        Me.txtSDate = New System.Windows.Forms.DateTimePicker()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.pnlShop = New System.Windows.Forms.Panel()
        Me.PnlParentShop = New System.Windows.Forms.Panel()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.txtData = New System.Windows.Forms.ComboBox()
        Me.pnlDate.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.PnlParentShop.SuspendLayout()
        Me.SuspendLayout()
        '
        'cboSearchType
        '
        Me.cboSearchType.BackColor = System.Drawing.Color.White
        Me.cboSearchType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboSearchType.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.cboSearchType.ForeColor = System.Drawing.Color.Black
        Me.cboSearchType.FormattingEnabled = True
        Me.cboSearchType.Items.AddRange(New Object() {"Voucher No.", "အမည်", "Date"})
        Me.cboSearchType.Location = New System.Drawing.Point(28, 39)
        Me.cboSearchType.Name = "cboSearchType"
        Me.cboSearchType.Size = New System.Drawing.Size(192, 34)
        Me.cboSearchType.TabIndex = 3526
        '
        'pnlDate
        '
        Me.pnlDate.BackColor = System.Drawing.Color.White
        Me.pnlDate.Controls.Add(Me.btnDtCustom)
        Me.pnlDate.Controls.Add(Me.btnDtMonth)
        Me.pnlDate.Controls.Add(Me.btnDtWeek)
        Me.pnlDate.Controls.Add(Me.btnDtToday)
        Me.pnlDate.Controls.Add(Me.Label1)
        Me.pnlDate.Location = New System.Drawing.Point(234, 84)
        Me.pnlDate.Name = "pnlDate"
        Me.pnlDate.Size = New System.Drawing.Size(192, 250)
        Me.pnlDate.TabIndex = 3527
        '
        'btnDtCustom
        '
        Me.btnDtCustom.BackColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnDtCustom.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDtCustom.Location = New System.Drawing.Point(31, 200)
        Me.btnDtCustom.Name = "btnDtCustom"
        Me.btnDtCustom.Size = New System.Drawing.Size(129, 33)
        Me.btnDtCustom.TabIndex = 3550
        Me.btnDtCustom.Text = "Custom"
        Me.btnDtCustom.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnDtMonth
        '
        Me.btnDtMonth.BackColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnDtMonth.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDtMonth.Location = New System.Drawing.Point(31, 147)
        Me.btnDtMonth.Name = "btnDtMonth"
        Me.btnDtMonth.Size = New System.Drawing.Size(129, 33)
        Me.btnDtMonth.TabIndex = 3549
        Me.btnDtMonth.Text = "This Month"
        Me.btnDtMonth.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnDtWeek
        '
        Me.btnDtWeek.BackColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnDtWeek.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDtWeek.Location = New System.Drawing.Point(31, 93)
        Me.btnDtWeek.Name = "btnDtWeek"
        Me.btnDtWeek.Size = New System.Drawing.Size(129, 33)
        Me.btnDtWeek.TabIndex = 3548
        Me.btnDtWeek.Text = "This Week"
        Me.btnDtWeek.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnDtToday
        '
        Me.btnDtToday.BackColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnDtToday.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDtToday.Location = New System.Drawing.Point(31, 39)
        Me.btnDtToday.Name = "btnDtToday"
        Me.btnDtToday.Size = New System.Drawing.Size(129, 33)
        Me.btnDtToday.TabIndex = 3547
        Me.btnDtToday.Text = "Today"
        Me.btnDtToday.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(26, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(41, 26)
        Me.Label1.TabIndex = 3528
        Me.Label1.Text = "Date"
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.White
        Me.Panel2.Controls.Add(Me.Label4)
        Me.Panel2.Controls.Add(Me.txtEDate)
        Me.Panel2.Controls.Add(Me.txtSDate)
        Me.Panel2.Controls.Add(Me.Label3)
        Me.Panel2.Controls.Add(Me.Label2)
        Me.Panel2.Location = New System.Drawing.Point(440, 84)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(192, 250)
        Me.Panel2.TabIndex = 3542
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(26, 149)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(28, 26)
        Me.Label4.TabIndex = 3545
        Me.Label4.Text = "To"
        '
        'txtEDate
        '
        Me.txtEDate.CalendarMonthBackground = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.txtEDate.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.txtEDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtEDate.Location = New System.Drawing.Point(26, 181)
        Me.txtEDate.Name = "txtEDate"
        Me.txtEDate.Size = New System.Drawing.Size(129, 33)
        Me.txtEDate.TabIndex = 3544
        '
        'txtSDate
        '
        Me.txtSDate.CalendarMonthBackground = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.txtSDate.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.txtSDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtSDate.Location = New System.Drawing.Point(26, 89)
        Me.txtSDate.Name = "txtSDate"
        Me.txtSDate.Size = New System.Drawing.Size(129, 33)
        Me.txtSDate.TabIndex = 3543
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(26, 60)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(44, 26)
        Me.Label3.TabIndex = 3542
        Me.Label3.Text = "From"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(26, 9)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(60, 26)
        Me.Label2.TabIndex = 3528
        Me.Label2.Text = "Custom"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Label5.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(443, 373)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(65, 26)
        Me.Label5.TabIndex = 3546
        Me.Label5.Text = "Clear All"
        '
        'pnlShop
        '
        Me.pnlShop.AutoScroll = True
        Me.pnlShop.BackColor = System.Drawing.Color.White
        Me.pnlShop.Location = New System.Drawing.Point(25, 33)
        Me.pnlShop.Name = "pnlShop"
        Me.pnlShop.Size = New System.Drawing.Size(164, 215)
        Me.pnlShop.TabIndex = 3542
        '
        'PnlParentShop
        '
        Me.PnlParentShop.AutoScroll = True
        Me.PnlParentShop.BackColor = System.Drawing.Color.White
        Me.PnlParentShop.Controls.Add(Me.pnlShop)
        Me.PnlParentShop.Controls.Add(Me.Label13)
        Me.PnlParentShop.Location = New System.Drawing.Point(28, 84)
        Me.PnlParentShop.Name = "PnlParentShop"
        Me.PnlParentShop.Size = New System.Drawing.Size(192, 250)
        Me.PnlParentShop.TabIndex = 3547
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(31, 9)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(44, 26)
        Me.Label13.TabIndex = 3528
        Me.Label13.Text = "Shop"
        '
        'Button4
        '
        Me.Button4.BackColor = System.Drawing.Color.Transparent
        Me.Button4.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.bg_btn_ok
        Me.Button4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button4.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button4.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.Button4.Location = New System.Drawing.Point(233, 366)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(189, 40)
        Me.Button4.TabIndex = 3543
        Me.Button4.Text = "Search"
        Me.Button4.UseVisualStyleBackColor = False
        '
        'txtData
        '
        Me.txtData.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.txtData.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.txtData.BackColor = System.Drawing.Color.White
        Me.txtData.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtData.ForeColor = System.Drawing.Color.Black
        Me.txtData.FormattingEnabled = True
        Me.txtData.Location = New System.Drawing.Point(234, 39)
        Me.txtData.Name = "txtData"
        Me.txtData.Size = New System.Drawing.Size(399, 34)
        Me.txtData.TabIndex = 3566
        '
        'FrmFindSVr
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 26.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(667, 438)
        Me.Controls.Add(Me.txtData)
        Me.Controls.Add(Me.PnlParentShop)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Button4)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.pnlDate)
        Me.Controls.Add(Me.cboSearchType)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmFindSVr"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Filter"
        Me.pnlDate.ResumeLayout(False)
        Me.pnlDate.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.PnlParentShop.ResumeLayout(False)
        Me.PnlParentShop.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents cboSearchType As ComboBox
    Friend WithEvents pnlDate As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtEDate As DateTimePicker
    Friend WithEvents txtSDate As DateTimePicker
    Friend WithEvents Button4 As Button
    Friend WithEvents Label5 As Label
    Friend WithEvents pnlShop As Panel
    Friend WithEvents btnDtCustom As Label
    Friend WithEvents btnDtMonth As Label
    Friend WithEvents btnDtWeek As Label
    Friend WithEvents btnDtToday As Label
    Friend WithEvents PnlParentShop As Panel
    Friend WithEvents Label13 As Label
    Friend WithEvents txtData As ComboBox
End Class
