<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class UCShop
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
        Me.lblNotiPlus = New System.Windows.Forms.Label()
        Me.lblOther = New System.Windows.Forms.Label()
        Me.cboStore = New System.Windows.Forms.ComboBox()
        Me.lblOpening = New System.Windows.Forms.Label()
        Me.txtOpAmt = New System.Windows.Forms.TextBox()
        Me.txtSDate = New System.Windows.Forms.DateTimePicker()
        Me.lblShopDate = New System.Windows.Forms.Label()
        Me.lblStore = New System.Windows.Forms.Label()
        Me.lblCounter = New System.Windows.Forms.Label()
        Me.lblUser = New System.Windows.Forms.Label()
        Me.lblAccount = New System.Windows.Forms.Label()
        Me.lblAcNo = New System.Windows.Forms.Label()
        Me.cboCashAccount = New System.Windows.Forms.ComboBox()
        Me.CboUName = New System.Windows.Forms.ComboBox()
        Me.lblExpAmt = New System.Windows.Forms.Label()
        Me.btnChat = New System.Windows.Forms.Button()
        Me.btnNoti = New System.Windows.Forms.Button()
        Me.lblChatPlus = New System.Windows.Forms.Label()
        Me.btnOfftoOn = New System.Windows.Forms.Button()
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lblRegPhNo = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.btnChat2 = New System.Windows.Forms.Button()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.PictureBox4 = New System.Windows.Forms.PictureBox()
        Me.PictureBox3 = New System.Windows.Forms.PictureBox()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.lblShopName = New System.Windows.Forms.Label()
        Me.txtOpAmtB = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.btnStarting = New System.Windows.Forms.Button()
        CType(Me.PictureBox4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblNotiPlus
        '
        Me.lblNotiPlus.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblNotiPlus.AutoSize = True
        Me.lblNotiPlus.BackColor = System.Drawing.Color.Red
        Me.lblNotiPlus.Font = New System.Drawing.Font("Pyidaungsu", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNotiPlus.ForeColor = System.Drawing.Color.White
        Me.lblNotiPlus.Location = New System.Drawing.Point(1034, 26)
        Me.lblNotiPlus.Name = "lblNotiPlus"
        Me.lblNotiPlus.Size = New System.Drawing.Size(0, 16)
        Me.lblNotiPlus.TabIndex = 3296
        '
        'lblOther
        '
        Me.lblOther.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblOther.AutoSize = True
        Me.lblOther.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblOther.Location = New System.Drawing.Point(165, 508)
        Me.lblOther.Name = "lblOther"
        Me.lblOther.Size = New System.Drawing.Size(152, 27)
        Me.lblOther.TabIndex = 3297
        Me.lblOther.Text = "အရောင်းအဝယ်စာရင်း"
        '
        'cboStore
        '
        Me.cboStore.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.cboStore.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboStore.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboStore.BackColor = System.Drawing.Color.White
        Me.cboStore.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboStore.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.cboStore.ForeColor = System.Drawing.Color.Black
        Me.cboStore.FormattingEnabled = True
        Me.cboStore.Location = New System.Drawing.Point(564, 259)
        Me.cboStore.Name = "cboStore"
        Me.cboStore.Size = New System.Drawing.Size(161, 34)
        Me.cboStore.TabIndex = 3325
        '
        'lblOpening
        '
        Me.lblOpening.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lblOpening.AutoSize = True
        Me.lblOpening.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.lblOpening.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblOpening.Location = New System.Drawing.Point(447, 339)
        Me.lblOpening.Name = "lblOpening"
        Me.lblOpening.Size = New System.Drawing.Size(98, 26)
        Me.lblOpening.TabIndex = 3326
        Me.lblOpening.Text = "Cash Balance"
        '
        'txtOpAmt
        '
        Me.txtOpAmt.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.txtOpAmt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtOpAmt.Enabled = False
        Me.txtOpAmt.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.txtOpAmt.ForeColor = System.Drawing.Color.Black
        Me.txtOpAmt.Location = New System.Drawing.Point(564, 335)
        Me.txtOpAmt.Name = "txtOpAmt"
        Me.txtOpAmt.Size = New System.Drawing.Size(161, 33)
        Me.txtOpAmt.TabIndex = 3327
        Me.txtOpAmt.Text = "0"
        Me.txtOpAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtSDate
        '
        Me.txtSDate.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.txtSDate.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.txtSDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtSDate.Location = New System.Drawing.Point(564, 222)
        Me.txtSDate.Name = "txtSDate"
        Me.txtSDate.Size = New System.Drawing.Size(161, 33)
        Me.txtSDate.TabIndex = 3329
        '
        'lblShopDate
        '
        Me.lblShopDate.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lblShopDate.AutoSize = True
        Me.lblShopDate.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.lblShopDate.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblShopDate.Location = New System.Drawing.Point(447, 229)
        Me.lblShopDate.Name = "lblShopDate"
        Me.lblShopDate.Size = New System.Drawing.Size(89, 26)
        Me.lblShopDate.TabIndex = 3330
        Me.lblShopDate.Text = "ဆိုင်ဖွင့်ရက်စွဲ"
        '
        'lblStore
        '
        Me.lblStore.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lblStore.AutoSize = True
        Me.lblStore.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.lblStore.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblStore.Location = New System.Drawing.Point(447, 265)
        Me.lblStore.Name = "lblStore"
        Me.lblStore.Size = New System.Drawing.Size(76, 26)
        Me.lblStore.TabIndex = 3331
        Me.lblStore.Text = "ဆိုင်/ဆိုင်ခွဲ"
        '
        'lblCounter
        '
        Me.lblCounter.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lblCounter.AutoSize = True
        Me.lblCounter.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.lblCounter.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblCounter.Location = New System.Drawing.Point(447, 302)
        Me.lblCounter.Name = "lblCounter"
        Me.lblCounter.Size = New System.Drawing.Size(98, 26)
        Me.lblCounter.TabIndex = 3332
        Me.lblCounter.Text = "Cash Account"
        '
        'lblUser
        '
        Me.lblUser.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lblUser.AutoSize = True
        Me.lblUser.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.lblUser.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblUser.Location = New System.Drawing.Point(447, 412)
        Me.lblUser.Name = "lblUser"
        Me.lblUser.Size = New System.Drawing.Size(113, 26)
        Me.lblUser.TabIndex = 3333
        Me.lblUser.Text = "အသုံးပြုသူအမည်"
        '
        'lblAccount
        '
        Me.lblAccount.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lblAccount.AutoSize = True
        Me.lblAccount.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.lblAccount.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblAccount.Location = New System.Drawing.Point(447, 188)
        Me.lblAccount.Name = "lblAccount"
        Me.lblAccount.Size = New System.Drawing.Size(67, 26)
        Me.lblAccount.TabIndex = 3337
        Me.lblAccount.Text = "အ‌ကောင့်"
        '
        'lblAcNo
        '
        Me.lblAcNo.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lblAcNo.AutoSize = True
        Me.lblAcNo.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.lblAcNo.ForeColor = System.Drawing.Color.Black
        Me.lblAcNo.Location = New System.Drawing.Point(564, 188)
        Me.lblAcNo.Name = "lblAcNo"
        Me.lblAcNo.Size = New System.Drawing.Size(83, 26)
        Me.lblAcNo.TabIndex = 3338
        Me.lblAcNo.Text = "A012347586"
        '
        'cboCashAccount
        '
        Me.cboCashAccount.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.cboCashAccount.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboCashAccount.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboCashAccount.BackColor = System.Drawing.Color.White
        Me.cboCashAccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboCashAccount.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.cboCashAccount.ForeColor = System.Drawing.Color.Black
        Me.cboCashAccount.FormattingEnabled = True
        Me.cboCashAccount.Location = New System.Drawing.Point(564, 297)
        Me.cboCashAccount.Name = "cboCashAccount"
        Me.cboCashAccount.Size = New System.Drawing.Size(161, 34)
        Me.cboCashAccount.TabIndex = 3339
        '
        'CboUName
        '
        Me.CboUName.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.CboUName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.CboUName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.CboUName.BackColor = System.Drawing.Color.White
        Me.CboUName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CboUName.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.CboUName.ForeColor = System.Drawing.Color.Black
        Me.CboUName.FormattingEnabled = True
        Me.CboUName.Location = New System.Drawing.Point(564, 408)
        Me.CboUName.Name = "CboUName"
        Me.CboUName.Size = New System.Drawing.Size(161, 34)
        Me.CboUName.TabIndex = 3340
        '
        'lblExpAmt
        '
        Me.lblExpAmt.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblExpAmt.Font = New System.Drawing.Font("Pyidaungsu", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblExpAmt.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lblExpAmt.Location = New System.Drawing.Point(872, 545)
        Me.lblExpAmt.Name = "lblExpAmt"
        Me.lblExpAmt.Size = New System.Drawing.Size(164, 39)
        Me.lblExpAmt.TabIndex = 3341
        Me.lblExpAmt.Text = "0.0"
        Me.lblExpAmt.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblExpAmt.Visible = False
        '
        'btnChat
        '
        Me.btnChat.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnChat.BackColor = System.Drawing.Color.White
        Me.btnChat.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnChat.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnChat.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnChat.ForeColor = System.Drawing.Color.White
        Me.btnChat.Location = New System.Drawing.Point(893, 149)
        Me.btnChat.Name = "btnChat"
        Me.btnChat.Size = New System.Drawing.Size(45, 40)
        Me.btnChat.TabIndex = 3294
        Me.btnChat.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnChat.UseVisualStyleBackColor = False
        Me.btnChat.Visible = False
        '
        'btnNoti
        '
        Me.btnNoti.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnNoti.BackColor = System.Drawing.Color.White
        Me.btnNoti.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnNoti.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNoti.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnNoti.ForeColor = System.Drawing.Color.White
        Me.btnNoti.Location = New System.Drawing.Point(1012, 26)
        Me.btnNoti.Name = "btnNoti"
        Me.btnNoti.Size = New System.Drawing.Size(35, 43)
        Me.btnNoti.TabIndex = 3295
        Me.btnNoti.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnNoti.UseVisualStyleBackColor = False
        '
        'lblChatPlus
        '
        Me.lblChatPlus.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblChatPlus.AutoSize = True
        Me.lblChatPlus.BackColor = System.Drawing.Color.Red
        Me.lblChatPlus.Font = New System.Drawing.Font("Pyidaungsu", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblChatPlus.ForeColor = System.Drawing.Color.White
        Me.lblChatPlus.Location = New System.Drawing.Point(921, 146)
        Me.lblChatPlus.Name = "lblChatPlus"
        Me.lblChatPlus.Size = New System.Drawing.Size(0, 16)
        Me.lblChatPlus.TabIndex = 3397
        Me.lblChatPlus.Visible = False
        '
        'btnOfftoOn
        '
        Me.btnOfftoOn.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnOfftoOn.BackColor = System.Drawing.Color.Red
        Me.btnOfftoOn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnOfftoOn.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOfftoOn.ForeColor = System.Drawing.Color.Yellow
        Me.btnOfftoOn.Location = New System.Drawing.Point(3, 464)
        Me.btnOfftoOn.Name = "btnOfftoOn"
        Me.btnOfftoOn.Size = New System.Drawing.Size(161, 35)
        Me.btnOfftoOn.TabIndex = 3398
        Me.btnOfftoOn.Text = "Offline Sale to Online"
        Me.btnOfftoOn.UseVisualStyleBackColor = False
        '
        'BackgroundWorker1
        '
        Me.BackgroundWorker1.WorkerReportsProgress = True
        '
        'Label1
        '
        Me.Label1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Pyidaungsu", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Gray
        Me.Label1.Location = New System.Drawing.Point(1052, 593)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(29, 16)
        Me.Label1.TabIndex = 3402
        Me.Label1.Text = "1.1.0.4"
        '
        'lblRegPhNo
        '
        Me.lblRegPhNo.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblRegPhNo.AutoSize = True
        Me.lblRegPhNo.BackColor = System.Drawing.Color.White
        Me.lblRegPhNo.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold)
        Me.lblRegPhNo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.lblRegPhNo.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.lblRegPhNo.Location = New System.Drawing.Point(161, 556)
        Me.lblRegPhNo.Name = "lblRegPhNo"
        Me.lblRegPhNo.Size = New System.Drawing.Size(186, 44)
        Me.lblRegPhNo.TabIndex = 3404
        Me.lblRegPhNo.Text = "Please call to register your shop" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "091234567 0943244321"
        '
        'Label2
        '
        Me.Label2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Red
        Me.Label2.Font = New System.Drawing.Font("Pyidaungsu", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.White
        Me.Label2.Location = New System.Drawing.Point(938, 23)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(0, 16)
        Me.Label2.TabIndex = 3406
        '
        'btnChat2
        '
        Me.btnChat2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnChat2.BackColor = System.Drawing.Color.White
        Me.btnChat2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.btnChat2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnChat2.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnChat2.ForeColor = System.Drawing.Color.White
        Me.btnChat2.Location = New System.Drawing.Point(906, 27)
        Me.btnChat2.Name = "btnChat2"
        Me.btnChat2.Size = New System.Drawing.Size(46, 40)
        Me.btnChat2.TabIndex = 3405
        Me.btnChat2.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnChat2.UseVisualStyleBackColor = False
        '
        'Button3
        '
        Me.Button3.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Button3.BackgroundImage = Global.Ex.m.POS.My.Resources.Resources.sale_credit_sale
        Me.Button3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button3.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button3.ForeColor = System.Drawing.Color.White
        Me.Button3.Location = New System.Drawing.Point(507, 478)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(153, 68)
        Me.Button3.TabIndex = 3412
        Me.Button3.Text = "OK"
        Me.Button3.UseVisualStyleBackColor = True
        '
        'Panel2
        '
        Me.Panel2.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Panel2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Panel2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Panel2.Location = New System.Drawing.Point(507, 456)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(153, 35)
        Me.Panel2.TabIndex = 3411
        '
        'Panel3
        '
        Me.Panel3.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Panel3.BackgroundImage = Global.Ex.m.POS.My.Resources.Resources.Sale_Logo
        Me.Panel3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Panel3.Location = New System.Drawing.Point(504, 61)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(159, 117)
        Me.Panel3.TabIndex = 3414
        '
        'PictureBox4
        '
        Me.PictureBox4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PictureBox4.BackgroundImage = Global.Ex.m.POS.My.Resources.Resources.h2
        Me.PictureBox4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox4.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PictureBox4.Location = New System.Drawing.Point(962, 27)
        Me.PictureBox4.Name = "PictureBox4"
        Me.PictureBox4.Size = New System.Drawing.Size(40, 40)
        Me.PictureBox4.TabIndex = 3394
        Me.PictureBox4.TabStop = False
        Me.PictureBox4.Visible = False
        '
        'PictureBox3
        '
        Me.PictureBox3.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.PictureBox3.BackColor = System.Drawing.Color.Gainsboro
        Me.PictureBox3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox3.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PictureBox3.Location = New System.Drawing.Point(111, 234)
        Me.PictureBox3.Name = "PictureBox3"
        Me.PictureBox3.Size = New System.Drawing.Size(16, 16)
        Me.PictureBox3.TabIndex = 3369
        Me.PictureBox3.TabStop = False
        Me.PictureBox3.Visible = False
        '
        'PictureBox2
        '
        Me.PictureBox2.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.PictureBox2.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.PictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.PictureBox2.Cursor = System.Windows.Forms.Cursors.Arrow
        Me.PictureBox2.Location = New System.Drawing.Point(80, 106)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(48, 48)
        Me.PictureBox2.TabIndex = 3367
        Me.PictureBox2.TabStop = False
        Me.PictureBox2.Visible = False
        '
        'PictureBox1
        '
        Me.PictureBox1.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.PictureBox1.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.PictureBox1.Cursor = System.Windows.Forms.Cursors.Arrow
        Me.PictureBox1.Location = New System.Drawing.Point(10, 112)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(64, 48)
        Me.PictureBox1.TabIndex = 0
        Me.PictureBox1.TabStop = False
        Me.PictureBox1.Visible = False
        '
        'lblShopName
        '
        Me.lblShopName.AutoSize = True
        Me.lblShopName.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblShopName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblShopName.Location = New System.Drawing.Point(3, 65)
        Me.lblShopName.Name = "lblShopName"
        Me.lblShopName.Size = New System.Drawing.Size(0, 27)
        Me.lblShopName.TabIndex = 3415
        '
        'txtOpAmtB
        '
        Me.txtOpAmtB.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.txtOpAmtB.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtOpAmtB.Enabled = False
        Me.txtOpAmtB.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.txtOpAmtB.ForeColor = System.Drawing.Color.Black
        Me.txtOpAmtB.Location = New System.Drawing.Point(564, 371)
        Me.txtOpAmtB.Name = "txtOpAmtB"
        Me.txtOpAmtB.Size = New System.Drawing.Size(161, 33)
        Me.txtOpAmtB.TabIndex = 3417
        Me.txtOpAmtB.Text = "0"
        Me.txtOpAmtB.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label3
        '
        Me.Label3.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(447, 375)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(99, 26)
        Me.Label3.TabIndex = 3416
        Me.Label3.Text = "Bank Balance"
        '
        'btnStarting
        '
        Me.btnStarting.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnStarting.BackColor = System.Drawing.Color.Red
        Me.btnStarting.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnStarting.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnStarting.ForeColor = System.Drawing.Color.Yellow
        Me.btnStarting.Location = New System.Drawing.Point(22, 36)
        Me.btnStarting.Name = "btnStarting"
        Me.btnStarting.Size = New System.Drawing.Size(355, 35)
        Me.btnStarting.TabIndex = 3418
        Me.btnStarting.Text = "လုပ်ငန်းစတင်လည်ပါတ်မည့်ရက် သတ်မှတ်ရန်"
        Me.btnStarting.UseVisualStyleBackColor = False
        '
        'UCShop
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.Controls.Add(Me.btnStarting)
        Me.Controls.Add(Me.txtOpAmtB)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.lblShopName)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Button3)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.btnChat2)
        Me.Controls.Add(Me.lblRegPhNo)
        Me.Controls.Add(Me.lblNotiPlus)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.btnOfftoOn)
        Me.Controls.Add(Me.lblChatPlus)
        Me.Controls.Add(Me.PictureBox4)
        Me.Controls.Add(Me.PictureBox3)
        Me.Controls.Add(Me.PictureBox2)
        Me.Controls.Add(Me.lblExpAmt)
        Me.Controls.Add(Me.CboUName)
        Me.Controls.Add(Me.cboCashAccount)
        Me.Controls.Add(Me.lblAcNo)
        Me.Controls.Add(Me.lblAccount)
        Me.Controls.Add(Me.lblUser)
        Me.Controls.Add(Me.lblCounter)
        Me.Controls.Add(Me.lblStore)
        Me.Controls.Add(Me.lblShopDate)
        Me.Controls.Add(Me.txtSDate)
        Me.Controls.Add(Me.txtOpAmt)
        Me.Controls.Add(Me.lblOpening)
        Me.Controls.Add(Me.cboStore)
        Me.Controls.Add(Me.lblOther)
        Me.Controls.Add(Me.btnNoti)
        Me.Controls.Add(Me.btnChat)
        Me.Controls.Add(Me.PictureBox1)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.Name = "UCShop"
        Me.Size = New System.Drawing.Size(1092, 612)
        CType(Me.PictureBox4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents btnChat As Button
    Friend WithEvents btnNoti As Button
    Friend WithEvents lblNotiPlus As Label
    Friend WithEvents lblOther As Label
    Friend WithEvents cboStore As ComboBox
    Friend WithEvents lblOpening As Label
    Friend WithEvents txtOpAmt As TextBox
    Friend WithEvents txtSDate As DateTimePicker
    Friend WithEvents lblShopDate As Label
    Friend WithEvents lblStore As Label
    Friend WithEvents lblCounter As Label
    Friend WithEvents lblUser As Label
    Friend WithEvents lblAccount As Label
    Friend WithEvents lblAcNo As Label
    Friend WithEvents cboCashAccount As ComboBox
    Friend WithEvents CboUName As ComboBox
    Friend WithEvents lblExpAmt As Label
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents PictureBox4 As PictureBox
    Friend WithEvents lblChatPlus As Label
    Friend WithEvents btnOfftoOn As Button
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents Label1 As Label
    Friend WithEvents lblRegPhNo As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents btnChat2 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents lblShopName As Label
    Friend WithEvents txtOpAmtB As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents btnStarting As Button
End Class
