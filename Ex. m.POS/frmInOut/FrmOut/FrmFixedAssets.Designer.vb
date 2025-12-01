<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmFixedAssets
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmFixedAssets))
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.txtRemark = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.cboAbout = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.txtCashAccount = New System.Windows.Forms.TextBox()
        Me.cboCashBank = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.lblCounter = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtOBalance = New System.Windows.Forms.TextBox()
        Me.DgvRow = New System.Windows.Forms.DataGridView()
        Me.txtAmount = New System.Windows.Forms.TextBox()
        Me.pikEDate = New System.Windows.Forms.DateTimePicker()
        Me.txtFixedMonth = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.txtSaYanAmt = New System.Windows.Forms.TextBox()
        Me.LinkLabel1 = New System.Windows.Forms.LinkLabel()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtNetAmt = New System.Windows.Forms.TextBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.txtOName = New System.Windows.Forms.TextBox()
        Me.btnStore = New System.Windows.Forms.PictureBox()
        Me.txtAmtIn = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.ChkIsConsign = New System.Windows.Forms.CheckBox()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn15 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.GroupBox1.SuspendLayout()
        CType(Me.DgvRow, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        CType(Me.btnStore, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        Me.MenuStrip1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.MenuStrip1.Dock = System.Windows.Forms.DockStyle.None
        Me.MenuStrip1.Font = New System.Drawing.Font("Pyidaungsu", 9.0!)
        Me.MenuStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.MenuStrip1.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.Table
        Me.MenuStrip1.Location = New System.Drawing.Point(39, 82)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(6, 4)
        Me.MenuStrip1.TabIndex = 3559
        Me.MenuStrip1.Text = "ကက"
        '
        'txtRemark
        '
        Me.txtRemark.BackColor = System.Drawing.Color.White
        Me.txtRemark.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRemark.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.txtRemark.Location = New System.Drawing.Point(133, 276)
        Me.txtRemark.Name = "txtRemark"
        Me.txtRemark.Size = New System.Drawing.Size(251, 33)
        Me.txtRemark.TabIndex = 3551
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.Label4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label4.Location = New System.Drawing.Point(4, 279)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(64, 26)
        Me.Label4.TabIndex = 3552
        Me.Label4.Text = "မှတ်ချက်"
        '
        'cboAbout
        '
        Me.cboAbout.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboAbout.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboAbout.BackColor = System.Drawing.Color.White
        Me.cboAbout.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboAbout.ForeColor = System.Drawing.Color.Black
        Me.cboAbout.FormattingEnabled = True
        Me.cboAbout.Items.AddRange(New Object() {"မြေ", "အဆောက်အအုံ", "လုပ်ငန်းသုံးယာဉ်များ", "စက်ပစ္စည်းများ", "ရုံးသုံးပစ္စည်းများ"})
        Me.cboAbout.Location = New System.Drawing.Point(133, 239)
        Me.cboAbout.Name = "cboAbout"
        Me.cboAbout.Size = New System.Drawing.Size(251, 34)
        Me.cboAbout.TabIndex = 3550
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(4, 241)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(104, 26)
        Me.Label2.TabIndex = 3553
        Me.Label2.Text = "အကြောင်းအရာ"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.Label5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label5.Location = New System.Drawing.Point(4, 315)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(127, 26)
        Me.Label5.TabIndex = 3555
        Me.Label5.Text = "ပုံသေပိုင် ကျသင့်ငွေ"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.txtCashAccount)
        Me.GroupBox1.Controls.Add(Me.cboCashBank)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.lblCounter)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.txtOBalance)
        Me.GroupBox1.Location = New System.Drawing.Point(6, 105)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(380, 128)
        Me.GroupBox1.TabIndex = 3557
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Your Account"
        '
        'txtCashAccount
        '
        Me.txtCashAccount.BackColor = System.Drawing.Color.White
        Me.txtCashAccount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCashAccount.Enabled = False
        Me.txtCashAccount.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.txtCashAccount.Location = New System.Drawing.Point(127, 16)
        Me.txtCashAccount.Name = "txtCashAccount"
        Me.txtCashAccount.Size = New System.Drawing.Size(246, 33)
        Me.txtCashAccount.TabIndex = 3500
        '
        'cboCashBank
        '
        Me.cboCashBank.BackColor = System.Drawing.Color.White
        Me.cboCashBank.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboCashBank.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboCashBank.ForeColor = System.Drawing.Color.Black
        Me.cboCashBank.FormattingEnabled = True
        Me.cboCashBank.Items.AddRange(New Object() {"ငွေလွဲရန်", "ငွေသွင်းရန်"})
        Me.cboCashBank.Location = New System.Drawing.Point(127, 52)
        Me.cboCashBank.Name = "cboCashBank"
        Me.cboCashBank.Size = New System.Drawing.Size(246, 34)
        Me.cboCashBank.TabIndex = 3497
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(5, 54)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(63, 26)
        Me.Label3.TabIndex = 3504
        Me.Label3.Text = "Account"
        '
        'lblCounter
        '
        Me.lblCounter.AutoSize = True
        Me.lblCounter.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.lblCounter.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblCounter.Location = New System.Drawing.Point(5, 21)
        Me.lblCounter.Name = "lblCounter"
        Me.lblCounter.Size = New System.Drawing.Size(98, 26)
        Me.lblCounter.TabIndex = 3501
        Me.lblCounter.Text = "Cash Account"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(5, 94)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(63, 26)
        Me.Label1.TabIndex = 3503
        Me.Label1.Text = "Balance"
        '
        'txtOBalance
        '
        Me.txtOBalance.BackColor = System.Drawing.Color.White
        Me.txtOBalance.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtOBalance.Enabled = False
        Me.txtOBalance.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.txtOBalance.Location = New System.Drawing.Point(127, 89)
        Me.txtOBalance.Name = "txtOBalance"
        Me.txtOBalance.Size = New System.Drawing.Size(246, 33)
        Me.txtOBalance.TabIndex = 3502
        Me.txtOBalance.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'DgvRow
        '
        Me.DgvRow.AllowUserToAddRows = False
        Me.DgvRow.AllowUserToDeleteRows = False
        Me.DgvRow.BackgroundColor = System.Drawing.Color.White
        Me.DgvRow.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.DgvRow.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(49, Byte), Integer), CType(CType(49, Byte), Integer), CType(CType(83, Byte), Integer))
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Pyidaungsu", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(49, Byte), Integer), CType(CType(49, Byte), Integer), CType(CType(83, Byte), Integer))
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DgvRow.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.DgvRow.ColumnHeadersHeight = 30
        Me.DgvRow.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.DgvRow.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn6, Me.DataGridViewTextBoxColumn15, Me.Column2, Me.Column1, Me.Column3, Me.Column4})
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(CType(CType(218, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(218, Byte), Integer))
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Pyidaungsu", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(228, Byte), Integer), CType(CType(243, Byte), Integer))
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DgvRow.DefaultCellStyle = DataGridViewCellStyle4
        Me.DgvRow.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DgvRow.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.DgvRow.EnableHeadersVisualStyles = False
        Me.DgvRow.GridColor = System.Drawing.Color.White
        Me.DgvRow.Location = New System.Drawing.Point(3, 22)
        Me.DgvRow.Name = "DgvRow"
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(190, Byte), Integer))
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Pyidaungsu", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DgvRow.RowHeadersDefaultCellStyle = DataGridViewCellStyle5
        Me.DgvRow.RowHeadersVisible = False
        Me.DgvRow.RowHeadersWidth = 51
        Me.DgvRow.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect
        Me.DgvRow.Size = New System.Drawing.Size(374, 156)
        Me.DgvRow.TabIndex = 3556
        '
        'txtAmount
        '
        Me.txtAmount.BackColor = System.Drawing.Color.White
        Me.txtAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAmount.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.txtAmount.Location = New System.Drawing.Point(133, 312)
        Me.txtAmount.Name = "txtAmount"
        Me.txtAmount.Size = New System.Drawing.Size(251, 33)
        Me.txtAmount.TabIndex = 3554
        Me.txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'pikEDate
        '
        Me.pikEDate.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.pikEDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.pikEDate.Location = New System.Drawing.Point(133, 349)
        Me.pikEDate.Name = "pikEDate"
        Me.pikEDate.Size = New System.Drawing.Size(123, 33)
        Me.pikEDate.TabIndex = 3562
        '
        'txtFixedMonth
        '
        Me.txtFixedMonth.BackColor = System.Drawing.Color.White
        Me.txtFixedMonth.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtFixedMonth.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.txtFixedMonth.Location = New System.Drawing.Point(349, 348)
        Me.txtFixedMonth.Name = "txtFixedMonth"
        Me.txtFixedMonth.Size = New System.Drawing.Size(34, 33)
        Me.txtFixedMonth.TabIndex = 3560
        Me.txtFixedMonth.Text = "1"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.Label6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label6.Location = New System.Drawing.Point(260, 353)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(82, 26)
        Me.Label6.TabIndex = 3563
        Me.Label6.Text = "ကာလ (လ)"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.Label7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label7.Location = New System.Drawing.Point(4, 352)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(114, 26)
        Me.Label7.TabIndex = 3564
        Me.Label7.Text = "စတင်သုံးမည့်ရက်"
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.MenuStrip1)
        Me.GroupBox3.Controls.Add(Me.DgvRow)
        Me.GroupBox3.Location = New System.Drawing.Point(6, 499)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(380, 181)
        Me.GroupBox3.TabIndex = 3565
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "မှတ်တမ်း (ပြင်မရ မှားခဲ့ရင် ဖျက်ပါ)"
        '
        'txtSaYanAmt
        '
        Me.txtSaYanAmt.BackColor = System.Drawing.Color.White
        Me.txtSaYanAmt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSaYanAmt.Enabled = False
        Me.txtSaYanAmt.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.txtSaYanAmt.Location = New System.Drawing.Point(133, 385)
        Me.txtSaYanAmt.Name = "txtSaYanAmt"
        Me.txtSaYanAmt.Size = New System.Drawing.Size(251, 33)
        Me.txtSaYanAmt.TabIndex = 3566
        Me.txtSaYanAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'LinkLabel1
        '
        Me.LinkLabel1.AutoSize = True
        Me.LinkLabel1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.LinkLabel1.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.LinkLabel1.LinkColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.LinkLabel1.Location = New System.Drawing.Point(4, 386)
        Me.LinkLabel1.Name = "LinkLabel1"
        Me.LinkLabel1.Size = New System.Drawing.Size(114, 26)
        Me.LinkLabel1.TabIndex = 3568
        Me.LinkLabel1.TabStop = True
        Me.LinkLabel1.Text = "စရံငွေမှ ယူသုံးငွေ"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.Label8.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label8.Location = New System.Drawing.Point(4, 424)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(101, 26)
        Me.Label8.TabIndex = 3570
        Me.Label8.Text = "ယခု ကျသင့်ငွေ"
        '
        'txtNetAmt
        '
        Me.txtNetAmt.BackColor = System.Drawing.Color.White
        Me.txtNetAmt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNetAmt.Enabled = False
        Me.txtNetAmt.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.txtNetAmt.Location = New System.Drawing.Point(133, 421)
        Me.txtNetAmt.Name = "txtNetAmt"
        Me.txtNetAmt.Size = New System.Drawing.Size(251, 33)
        Me.txtNetAmt.TabIndex = 3569
        Me.txtNetAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.txtOName)
        Me.GroupBox2.Controls.Add(Me.btnStore)
        Me.GroupBox2.Controls.Add(Me.txtAmtIn)
        Me.GroupBox2.Controls.Add(Me.Label9)
        Me.GroupBox2.Controls.Add(Me.Label10)
        Me.GroupBox2.Location = New System.Drawing.Point(6, 7)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(380, 89)
        Me.GroupBox2.TabIndex = 3571
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Other"
        '
        'txtOName
        '
        Me.txtOName.BackColor = System.Drawing.Color.White
        Me.txtOName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtOName.Enabled = False
        Me.txtOName.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.txtOName.Location = New System.Drawing.Point(129, 15)
        Me.txtOName.Name = "txtOName"
        Me.txtOName.Size = New System.Drawing.Size(208, 33)
        Me.txtOName.TabIndex = 3506
        '
        'btnStore
        '
        Me.btnStore.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnStore.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.plus
        Me.btnStore.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnStore.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnStore.Location = New System.Drawing.Point(343, 16)
        Me.btnStore.Name = "btnStore"
        Me.btnStore.Size = New System.Drawing.Size(30, 30)
        Me.btnStore.TabIndex = 3505
        Me.btnStore.TabStop = False
        '
        'txtAmtIn
        '
        Me.txtAmtIn.BackColor = System.Drawing.Color.White
        Me.txtAmtIn.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAmtIn.Enabled = False
        Me.txtAmtIn.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.txtAmtIn.Location = New System.Drawing.Point(129, 51)
        Me.txtAmtIn.Name = "txtAmtIn"
        Me.txtAmtIn.Size = New System.Drawing.Size(244, 33)
        Me.txtAmtIn.TabIndex = 3500
        Me.txtAmtIn.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.Label9.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label9.Location = New System.Drawing.Point(5, 54)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(118, 26)
        Me.Label9.TabIndex = 3504
        Me.Label9.Text = "စုစုပေါင်းရရန်ကျန်"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.Label10.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label10.Location = New System.Drawing.Point(5, 18)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(50, 26)
        Me.Label10.TabIndex = 3501
        Me.Label10.Text = "အမည်"
        '
        'ChkIsConsign
        '
        Me.ChkIsConsign.AutoSize = True
        Me.ChkIsConsign.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ChkIsConsign.Location = New System.Drawing.Point(135, 459)
        Me.ChkIsConsign.Name = "ChkIsConsign"
        Me.ChkIsConsign.Size = New System.Drawing.Size(73, 26)
        Me.ChkIsConsign.TabIndex = 3592
        Me.ChkIsConsign.Text = "အရစ်ကျ"
        Me.ChkIsConsign.UseVisualStyleBackColor = True
        '
        'Button4
        '
        Me.Button4.BackColor = System.Drawing.Color.White
        Me.Button4.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.sale_credit_sale
        Me.Button4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button4.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button4.ForeColor = System.Drawing.Color.White
        Me.Button4.Location = New System.Drawing.Point(249, 461)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(134, 35)
        Me.Button4.TabIndex = 3558
        Me.Button4.Text = "SAVE"
        Me.Button4.UseVisualStyleBackColor = False
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.Label11.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label11.Location = New System.Drawing.Point(4, 680)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(311, 52)
        Me.Label11.TabIndex = 3593
        Me.Label11.Text = "Down Payment ပေးချေလိုလျင် - ပုံသေပိုင်အရစ်ကျ" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "ပေးချေရန် နေရာမှ ပေးချေရမည်။"
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.DataGridViewTextBoxColumn6.HeaderText = "အကြောင်းအရာ"
        Me.DataGridViewTextBoxColumn6.MinimumWidth = 6
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        '
        'DataGridViewTextBoxColumn15
        '
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopRight
        Me.DataGridViewTextBoxColumn15.DefaultCellStyle = DataGridViewCellStyle2
        Me.DataGridViewTextBoxColumn15.HeaderText = "CASH"
        Me.DataGridViewTextBoxColumn15.MinimumWidth = 6
        Me.DataGridViewTextBoxColumn15.Name = "DataGridViewTextBoxColumn15"
        Me.DataGridViewTextBoxColumn15.Visible = False
        Me.DataGridViewTextBoxColumn15.Width = 110
        '
        'Column2
        '
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.Column2.DefaultCellStyle = DataGridViewCellStyle3
        Me.Column2.HeaderText = "ကျသင့်ငွေ"
        Me.Column2.Name = "Column2"
        Me.Column2.Width = 110
        '
        'Column1
        '
        Me.Column1.HeaderText = "AID"
        Me.Column1.Name = "Column1"
        Me.Column1.Visible = False
        '
        'Column3
        '
        Me.Column3.HeaderText = "SY_AID_Fixed"
        Me.Column3.Name = "Column3"
        Me.Column3.Visible = False
        '
        'Column4
        '
        Me.Column4.HeaderText = "Column4"
        Me.Column4.Name = "Column4"
        Me.Column4.Visible = False
        '
        'FrmFixedAssets
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 19.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(392, 733)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.ChkIsConsign)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.txtNetAmt)
        Me.Controls.Add(Me.LinkLabel1)
        Me.Controls.Add(Me.txtSaYanAmt)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.pikEDate)
        Me.Controls.Add(Me.txtFixedMonth)
        Me.Controls.Add(Me.txtRemark)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.cboAbout)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.Button4)
        Me.Controls.Add(Me.txtAmount)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmFixedAssets"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "ပုံသေပိုင်ဝယ် (fixed assets)"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.DgvRow, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        CType(Me.btnStore, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents txtRemark As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents cboAbout As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents txtCashAccount As TextBox
    Friend WithEvents cboCashBank As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents lblCounter As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents txtOBalance As TextBox
    Friend WithEvents DgvRow As DataGridView
    Friend WithEvents Button4 As Button
    Friend WithEvents txtAmount As TextBox
    Friend WithEvents pikEDate As DateTimePicker
    Friend WithEvents txtFixedMonth As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents txtSaYanAmt As TextBox
    Friend WithEvents LinkLabel1 As LinkLabel
    Friend WithEvents Label8 As Label
    Friend WithEvents txtNetAmt As TextBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents txtOName As TextBox
    Friend WithEvents btnStore As PictureBox
    Friend WithEvents txtAmtIn As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents ChkIsConsign As CheckBox
    Friend WithEvents Label11 As Label
    Friend WithEvents DataGridViewTextBoxColumn6 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn15 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
End Class
