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
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.txtData = New System.Windows.Forms.ComboBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.pnlDate.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'cboSearchType
        '
        Me.cboSearchType.BackColor = System.Drawing.Color.White
        Me.cboSearchType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboSearchType.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.cboSearchType.ForeColor = System.Drawing.Color.Black
        Me.cboSearchType.FormattingEnabled = True
        Me.cboSearchType.Items.AddRange(New Object() {"Customer", "Voucher No."})
        Me.cboSearchType.Location = New System.Drawing.Point(28, 75)
        Me.cboSearchType.Name = "cboSearchType"
        Me.cboSearchType.Size = New System.Drawing.Size(168, 34)
        Me.cboSearchType.TabIndex = 3526
        '
        'pnlDate
        '
        Me.pnlDate.BackColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pnlDate.Controls.Add(Me.btnDtCustom)
        Me.pnlDate.Controls.Add(Me.btnDtMonth)
        Me.pnlDate.Controls.Add(Me.btnDtWeek)
        Me.pnlDate.Controls.Add(Me.btnDtToday)
        Me.pnlDate.Location = New System.Drawing.Point(0, 241)
        Me.pnlDate.Name = "pnlDate"
        Me.pnlDate.Size = New System.Drawing.Size(504, 60)
        Me.pnlDate.TabIndex = 3527
        '
        'btnDtCustom
        '
        Me.btnDtCustom.BackColor = System.Drawing.Color.White
        Me.btnDtCustom.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDtCustom.Location = New System.Drawing.Point(368, 8)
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
        Me.btnDtMonth.Location = New System.Drawing.Point(254, 8)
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
        Me.btnDtWeek.Location = New System.Drawing.Point(141, 8)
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
        Me.btnDtToday.Location = New System.Drawing.Point(27, 8)
        Me.btnDtToday.Name = "btnDtToday"
        Me.btnDtToday.Size = New System.Drawing.Size(110, 44)
        Me.btnDtToday.TabIndex = 3547
        Me.btnDtToday.Text = "Today"
        Me.btnDtToday.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(107, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(33, 212)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(41, 26)
        Me.Label1.TabIndex = 3528
        Me.Label1.Text = "Date"
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.Panel2.Controls.Add(Me.Label4)
        Me.Panel2.Controls.Add(Me.txtEDate)
        Me.Panel2.Controls.Add(Me.txtSDate)
        Me.Panel2.Controls.Add(Me.Label3)
        Me.Panel2.Location = New System.Drawing.Point(0, 340)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(504, 59)
        Me.Panel2.TabIndex = 3542
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(222, 16)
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
        Me.txtEDate.Location = New System.Drawing.Point(299, 13)
        Me.txtEDate.Name = "txtEDate"
        Me.txtEDate.Size = New System.Drawing.Size(110, 33)
        Me.txtEDate.TabIndex = 3544
        '
        'txtSDate
        '
        Me.txtSDate.CalendarMonthBackground = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.txtSDate.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.txtSDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtSDate.Location = New System.Drawing.Point(82, 13)
        Me.txtSDate.Name = "txtSDate"
        Me.txtSDate.Size = New System.Drawing.Size(110, 33)
        Me.txtSDate.TabIndex = 3543
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(32, 16)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(44, 26)
        Me.Label3.TabIndex = 3542
        Me.Label3.Text = "From"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(107, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(33, 311)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(60, 26)
        Me.Label2.TabIndex = 3528
        Me.Label2.Text = "Custom"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Label5.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(440, 4)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(65, 26)
        Me.Label5.TabIndex = 3546
        Me.Label5.Text = "Clear All"
        '
        'pnlShop
        '
        Me.pnlShop.AutoScroll = True
        Me.pnlShop.BackColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pnlShop.Location = New System.Drawing.Point(0, 144)
        Me.pnlShop.Name = "pnlShop"
        Me.pnlShop.Size = New System.Drawing.Size(504, 60)
        Me.pnlShop.TabIndex = 3542
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.ForeColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(107, Byte), Integer))
        Me.Label13.Location = New System.Drawing.Point(33, 115)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(44, 26)
        Me.Label13.TabIndex = 3528
        Me.Label13.Text = "Shop"
        '
        'Button4
        '
        Me.Button4.BackColor = System.Drawing.Color.Transparent
        Me.Button4.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.btn_7_2026
        Me.Button4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button4.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button4.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.Button4.Location = New System.Drawing.Point(170, 19)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(190, 44)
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
        Me.txtData.Location = New System.Drawing.Point(202, 75)
        Me.txtData.Name = "txtData"
        Me.txtData.Size = New System.Drawing.Size(276, 34)
        Me.txtData.TabIndex = 3566
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(107, Byte), Integer))
        Me.Label6.Location = New System.Drawing.Point(33, 46)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(60, 26)
        Me.Label6.TabIndex = 3543
        Me.Label6.Text = "SELECT"
        '
        'Panel1
        '
        Me.Panel1.AutoScroll = True
        Me.Panel1.BackColor = System.Drawing.Color.White
        Me.Panel1.Controls.Add(Me.Button4)
        Me.Panel1.Location = New System.Drawing.Point(0, 399)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(504, 84)
        Me.Panel1.TabIndex = 3548
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.FromArgb(CType(CType(190, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(190, Byte), Integer))
        Me.Panel3.Location = New System.Drawing.Point(0, 33)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(504, 2)
        Me.Panel3.TabIndex = 3567
        '
        'FrmFindSVr
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 26.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(504, 483)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.pnlShop)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label13)
        Me.Controls.Add(Me.txtData)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Label5)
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
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.Panel1.ResumeLayout(False)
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
    Friend WithEvents Label13 As Label
    Friend WithEvents txtData As ComboBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel3 As Panel
End Class
