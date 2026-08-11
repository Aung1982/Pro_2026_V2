<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmFindCredit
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmFindCredit))
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.cboSearch = New System.Windows.Forms.ComboBox()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.pnlSelect = New System.Windows.Forms.Panel()
        Me.btnSelectLevel = New System.Windows.Forms.Label()
        Me.btnSelectInCredit = New System.Windows.Forms.Label()
        Me.btnSelectDueDate = New System.Windows.Forms.Label()
        Me.btnSelectAll = New System.Windows.Forms.Label()
        Me.btnSelectName = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnTypeOther = New System.Windows.Forms.Label()
        Me.btnTypeDeli = New System.Windows.Forms.Label()
        Me.btnTypeSupplier = New System.Windows.Forms.Label()
        Me.btnTypeCustomer = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.pnlType = New System.Windows.Forms.Panel()
        Me.btnTypeConsign = New System.Windows.Forms.Label()
        Me.btnTypeBank = New System.Windows.Forms.Label()
        Me.btnTypeStaff = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtEDate = New System.Windows.Forms.DateTimePicker()
        Me.txtSDate = New System.Windows.Forms.DateTimePicker()
        Me.pnlDate = New System.Windows.Forms.Panel()
        Me.btnDtCustom = New System.Windows.Forms.Label()
        Me.btnDtMonth = New System.Windows.Forms.Label()
        Me.btnDtWeek = New System.Windows.Forms.Label()
        Me.btnDtToday = New System.Windows.Forms.Label()
        Me.pnlSelect.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.pnlType.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.pnlDate.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.FromArgb(CType(CType(190, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(190, Byte), Integer))
        Me.Panel3.Location = New System.Drawing.Point(0, 31)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(504, 2)
        Me.Panel3.TabIndex = 3595
        '
        'cboSearch
        '
        Me.cboSearch.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboSearch.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboSearch.BackColor = System.Drawing.Color.White
        Me.cboSearch.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboSearch.ForeColor = System.Drawing.Color.Black
        Me.cboSearch.FormattingEnabled = True
        Me.cboSearch.Location = New System.Drawing.Point(21, 324)
        Me.cboSearch.Name = "cboSearch"
        Me.cboSearch.Size = New System.Drawing.Size(448, 41)
        Me.cboSearch.TabIndex = 3594
        '
        'Button4
        '
        Me.Button4.BackColor = System.Drawing.Color.Transparent
        Me.Button4.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.btn_7_2026
        Me.Button4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button4.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button4.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button4.ForeColor = System.Drawing.Color.White
        Me.Button4.Location = New System.Drawing.Point(153, 21)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(190, 50)
        Me.Button4.TabIndex = 3543
        Me.Button4.Text = "Search"
        Me.Button4.UseVisualStyleBackColor = False
        '
        'pnlSelect
        '
        Me.pnlSelect.AutoScroll = True
        Me.pnlSelect.BackColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pnlSelect.Controls.Add(Me.btnSelectLevel)
        Me.pnlSelect.Controls.Add(Me.btnSelectInCredit)
        Me.pnlSelect.Controls.Add(Me.btnSelectDueDate)
        Me.pnlSelect.Controls.Add(Me.btnSelectAll)
        Me.pnlSelect.Controls.Add(Me.btnSelectName)
        Me.pnlSelect.Location = New System.Drawing.Point(0, 217)
        Me.pnlSelect.Name = "pnlSelect"
        Me.pnlSelect.Size = New System.Drawing.Size(488, 106)
        Me.pnlSelect.TabIndex = 3591
        '
        'btnSelectLevel
        '
        Me.btnSelectLevel.BackColor = System.Drawing.Color.White
        Me.btnSelectLevel.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSelectLevel.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSelectLevel.Location = New System.Drawing.Point(18, 56)
        Me.btnSelectLevel.Name = "btnSelectLevel"
        Me.btnSelectLevel.Size = New System.Drawing.Size(110, 44)
        Me.btnSelectLevel.TabIndex = 3558
        Me.btnSelectLevel.Text = "Level"
        Me.btnSelectLevel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnSelectInCredit
        '
        Me.btnSelectInCredit.BackColor = System.Drawing.Color.White
        Me.btnSelectInCredit.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSelectInCredit.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSelectInCredit.Location = New System.Drawing.Point(359, 7)
        Me.btnSelectInCredit.Name = "btnSelectInCredit"
        Me.btnSelectInCredit.Size = New System.Drawing.Size(110, 44)
        Me.btnSelectInCredit.TabIndex = 3557
        Me.btnSelectInCredit.Text = "အကြွေးကျန်"
        Me.btnSelectInCredit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnSelectDueDate
        '
        Me.btnSelectDueDate.BackColor = System.Drawing.Color.White
        Me.btnSelectDueDate.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSelectDueDate.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSelectDueDate.Location = New System.Drawing.Point(246, 7)
        Me.btnSelectDueDate.Name = "btnSelectDueDate"
        Me.btnSelectDueDate.Size = New System.Drawing.Size(110, 44)
        Me.btnSelectDueDate.TabIndex = 3556
        Me.btnSelectDueDate.Text = "Due Date"
        Me.btnSelectDueDate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnSelectAll
        '
        Me.btnSelectAll.BackColor = System.Drawing.Color.White
        Me.btnSelectAll.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSelectAll.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSelectAll.Location = New System.Drawing.Point(18, 7)
        Me.btnSelectAll.Name = "btnSelectAll"
        Me.btnSelectAll.Size = New System.Drawing.Size(110, 44)
        Me.btnSelectAll.TabIndex = 3554
        Me.btnSelectAll.Text = "All"
        Me.btnSelectAll.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnSelectName
        '
        Me.btnSelectName.BackColor = System.Drawing.Color.White
        Me.btnSelectName.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSelectName.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSelectName.Location = New System.Drawing.Point(132, 7)
        Me.btnSelectName.Name = "btnSelectName"
        Me.btnSelectName.Size = New System.Drawing.Size(110, 44)
        Me.btnSelectName.TabIndex = 3555
        Me.btnSelectName.Text = "အမည်"
        Me.btnSelectName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.ForeColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(107, Byte), Integer))
        Me.Label13.Location = New System.Drawing.Point(19, 36)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(120, 33)
        Me.Label13.TabIndex = 3589
        Me.Label13.Text = "SELECT TYPE"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Label5.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(423, 2)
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
        Me.Label1.Location = New System.Drawing.Point(19, 182)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(75, 33)
        Me.Label1.TabIndex = 3590
        Me.Label1.Text = "SELECT"
        '
        'btnTypeOther
        '
        Me.btnTypeOther.BackColor = System.Drawing.Color.White
        Me.btnTypeOther.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnTypeOther.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTypeOther.Location = New System.Drawing.Point(246, 8)
        Me.btnTypeOther.Name = "btnTypeOther"
        Me.btnTypeOther.Size = New System.Drawing.Size(110, 44)
        Me.btnTypeOther.TabIndex = 3550
        Me.btnTypeOther.Text = "Other"
        Me.btnTypeOther.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnTypeDeli
        '
        Me.btnTypeDeli.BackColor = System.Drawing.Color.White
        Me.btnTypeDeli.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnTypeDeli.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTypeDeli.Location = New System.Drawing.Point(246, 56)
        Me.btnTypeDeli.Name = "btnTypeDeli"
        Me.btnTypeDeli.Size = New System.Drawing.Size(110, 44)
        Me.btnTypeDeli.TabIndex = 3549
        Me.btnTypeDeli.Text = "Delivery"
        Me.btnTypeDeli.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnTypeSupplier
        '
        Me.btnTypeSupplier.BackColor = System.Drawing.Color.White
        Me.btnTypeSupplier.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnTypeSupplier.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTypeSupplier.Location = New System.Drawing.Point(132, 8)
        Me.btnTypeSupplier.Name = "btnTypeSupplier"
        Me.btnTypeSupplier.Size = New System.Drawing.Size(110, 44)
        Me.btnTypeSupplier.TabIndex = 3548
        Me.btnTypeSupplier.Text = "Supplier"
        Me.btnTypeSupplier.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnTypeCustomer
        '
        Me.btnTypeCustomer.BackColor = System.Drawing.Color.White
        Me.btnTypeCustomer.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnTypeCustomer.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTypeCustomer.Location = New System.Drawing.Point(18, 8)
        Me.btnTypeCustomer.Name = "btnTypeCustomer"
        Me.btnTypeCustomer.Size = New System.Drawing.Size(110, 44)
        Me.btnTypeCustomer.TabIndex = 3547
        Me.btnTypeCustomer.Text = "Customer"
        Me.btnTypeCustomer.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Panel1
        '
        Me.Panel1.AutoScroll = True
        Me.Panel1.BackColor = System.Drawing.Color.White
        Me.Panel1.Controls.Add(Me.Button4)
        Me.Panel1.Location = New System.Drawing.Point(-1, 548)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(488, 84)
        Me.Panel1.TabIndex = 3593
        '
        'pnlType
        '
        Me.pnlType.BackColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pnlType.Controls.Add(Me.btnTypeConsign)
        Me.pnlType.Controls.Add(Me.btnTypeBank)
        Me.pnlType.Controls.Add(Me.btnTypeStaff)
        Me.pnlType.Controls.Add(Me.btnTypeOther)
        Me.pnlType.Controls.Add(Me.btnTypeDeli)
        Me.pnlType.Controls.Add(Me.btnTypeSupplier)
        Me.pnlType.Controls.Add(Me.btnTypeCustomer)
        Me.pnlType.Location = New System.Drawing.Point(0, 72)
        Me.pnlType.Name = "pnlType"
        Me.pnlType.Size = New System.Drawing.Size(488, 106)
        Me.pnlType.TabIndex = 3588
        '
        'btnTypeConsign
        '
        Me.btnTypeConsign.BackColor = System.Drawing.Color.White
        Me.btnTypeConsign.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnTypeConsign.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTypeConsign.Location = New System.Drawing.Point(132, 56)
        Me.btnTypeConsign.Name = "btnTypeConsign"
        Me.btnTypeConsign.Size = New System.Drawing.Size(110, 44)
        Me.btnTypeConsign.TabIndex = 3553
        Me.btnTypeConsign.Text = "Consigment"
        Me.btnTypeConsign.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnTypeBank
        '
        Me.btnTypeBank.BackColor = System.Drawing.Color.White
        Me.btnTypeBank.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnTypeBank.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTypeBank.Location = New System.Drawing.Point(18, 56)
        Me.btnTypeBank.Name = "btnTypeBank"
        Me.btnTypeBank.Size = New System.Drawing.Size(110, 44)
        Me.btnTypeBank.TabIndex = 3552
        Me.btnTypeBank.Text = "Bank"
        Me.btnTypeBank.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnTypeStaff
        '
        Me.btnTypeStaff.BackColor = System.Drawing.Color.White
        Me.btnTypeStaff.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnTypeStaff.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTypeStaff.Location = New System.Drawing.Point(359, 8)
        Me.btnTypeStaff.Name = "btnTypeStaff"
        Me.btnTypeStaff.Size = New System.Drawing.Size(110, 44)
        Me.btnTypeStaff.TabIndex = 3551
        Me.btnTypeStaff.Text = "ဝန်ထမ်း"
        Me.btnTypeStaff.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(107, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(19, 369)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(57, 33)
        Me.Label2.TabIndex = 3596
        Me.Label2.Text = "DATE"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(107, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(19, 466)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(85, 33)
        Me.Label3.TabIndex = 3597
        Me.Label3.Text = "CUSTOM"
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.Panel2.Controls.Add(Me.Label4)
        Me.Panel2.Controls.Add(Me.txtEDate)
        Me.Panel2.Controls.Add(Me.txtSDate)
        Me.Panel2.Location = New System.Drawing.Point(0, 502)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(488, 48)
        Me.Panel2.TabIndex = 3600
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(164, 9)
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
        Me.txtEDate.Location = New System.Drawing.Point(212, 4)
        Me.txtEDate.Name = "txtEDate"
        Me.txtEDate.Size = New System.Drawing.Size(130, 40)
        Me.txtEDate.TabIndex = 3544
        '
        'txtSDate
        '
        Me.txtSDate.CalendarMonthBackground = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.txtSDate.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtSDate.Location = New System.Drawing.Point(21, 4)
        Me.txtSDate.Name = "txtSDate"
        Me.txtSDate.Size = New System.Drawing.Size(130, 40)
        Me.txtSDate.TabIndex = 3543
        '
        'pnlDate
        '
        Me.pnlDate.BackColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pnlDate.Controls.Add(Me.btnDtCustom)
        Me.pnlDate.Controls.Add(Me.btnDtMonth)
        Me.pnlDate.Controls.Add(Me.btnDtWeek)
        Me.pnlDate.Controls.Add(Me.btnDtToday)
        Me.pnlDate.Location = New System.Drawing.Point(0, 404)
        Me.pnlDate.Name = "pnlDate"
        Me.pnlDate.Size = New System.Drawing.Size(488, 60)
        Me.pnlDate.TabIndex = 3598
        '
        'btnDtCustom
        '
        Me.btnDtCustom.BackColor = System.Drawing.Color.White
        Me.btnDtCustom.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDtCustom.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDtCustom.Location = New System.Drawing.Point(359, 8)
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
        Me.btnDtWeek.Location = New System.Drawing.Point(132, 8)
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
        Me.btnDtToday.Location = New System.Drawing.Point(18, 8)
        Me.btnDtToday.Name = "btnDtToday"
        Me.btnDtToday.Size = New System.Drawing.Size(110, 44)
        Me.btnDtToday.TabIndex = 3547
        Me.btnDtToday.Text = "Today"
        Me.btnDtToday.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'FrmFindCredit
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 26.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(488, 631)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.pnlDate)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.cboSearch)
        Me.Controls.Add(Me.pnlSelect)
        Me.Controls.Add(Me.Label13)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.pnlType)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmFindCredit"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Filter"
        Me.pnlSelect.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.pnlType.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.pnlDate.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Panel3 As Panel
    Friend WithEvents cboSearch As ComboBox
    Friend WithEvents Button4 As Button
    Friend WithEvents pnlSelect As Panel
    Friend WithEvents Label13 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents btnTypeOther As Label
    Friend WithEvents btnTypeDeli As Label
    Friend WithEvents btnTypeSupplier As Label
    Friend WithEvents btnTypeCustomer As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents pnlType As Panel
    Friend WithEvents btnTypeBank As Label
    Friend WithEvents btnTypeStaff As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label4 As Label
    Friend WithEvents txtEDate As DateTimePicker
    Friend WithEvents txtSDate As DateTimePicker
    Friend WithEvents pnlDate As Panel
    Friend WithEvents btnDtCustom As Label
    Friend WithEvents btnDtMonth As Label
    Friend WithEvents btnDtWeek As Label
    Friend WithEvents btnDtToday As Label
    Friend WithEvents btnSelectDueDate As Label
    Friend WithEvents btnSelectAll As Label
    Friend WithEvents btnSelectName As Label
    Friend WithEvents btnTypeConsign As Label
    Friend WithEvents btnSelectLevel As Label
    Friend WithEvents btnSelectInCredit As Label
End Class
