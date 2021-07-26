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
        Me.lblShopName = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lblOther = New System.Windows.Forms.Label()
        Me.cboStore = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtOpAmt = New System.Windows.Forms.TextBox()
        Me.txtSDate = New System.Windows.Forms.DateTimePicker()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.lblAcNo = New System.Windows.Forms.Label()
        Me.cboCounter = New System.Windows.Forms.ComboBox()
        Me.CboUName = New System.Windows.Forms.ComboBox()
        Me.lblExpDate = New System.Windows.Forms.Label()
        Me.lblULevel = New System.Windows.Forms.Label()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.lblLoginStd = New System.Windows.Forms.Label()
        Me.btnInfo = New System.Windows.Forms.Button()
        Me.btnChat = New System.Windows.Forms.Button()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.txtBlc = New System.Windows.Forms.TextBox()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.Label2 = New System.Windows.Forms.Label()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblShopName
        '
        Me.lblShopName.AutoSize = True
        Me.lblShopName.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold)
        Me.lblShopName.Location = New System.Drawing.Point(4, 41)
        Me.lblShopName.Name = "lblShopName"
        Me.lblShopName.Size = New System.Drawing.Size(192, 33)
        Me.lblShopName.TabIndex = 3293
        Me.lblShopName.Text = "အရောင်းအဝယ်စာရင်း"
        '
        'Panel1
        '
        Me.Panel1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Panel1.Location = New System.Drawing.Point(3, 91)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1089, 2)
        Me.Panel1.TabIndex = 3292
        '
        'Label1
        '
        Me.Label1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Pyidaungsu", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Red
        Me.Label1.Location = New System.Drawing.Point(1029, 29)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(16, 16)
        Me.Label1.TabIndex = 3296
        Me.Label1.Text = "1+"
        '
        'lblOther
        '
        Me.lblOther.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblOther.AutoSize = True
        Me.lblOther.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblOther.Location = New System.Drawing.Point(16, 508)
        Me.lblOther.Name = "lblOther"
        Me.lblOther.Size = New System.Drawing.Size(152, 27)
        Me.lblOther.TabIndex = 3297
        Me.lblOther.Text = "အရောင်းအဝယ်စာရင်း"
        '
        'cboStore
        '
        Me.cboStore.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.cboStore.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboStore.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboStore.BackColor = System.Drawing.Color.White
        Me.cboStore.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboStore.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboStore.ForeColor = System.Drawing.Color.Black
        Me.cboStore.FormattingEnabled = True
        Me.cboStore.Items.AddRange(New Object() {"ဘောက်ချာနံပါတ်"})
        Me.cboStore.Location = New System.Drawing.Point(809, 275)
        Me.cboStore.Name = "cboStore"
        Me.cboStore.Size = New System.Drawing.Size(161, 35)
        Me.cboStore.TabIndex = 3325
        '
        'Label3
        '
        Me.Label3.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(620, 127)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(177, 27)
        Me.Label3.TabIndex = 3326
        Me.Label3.Text = "ကောင်တာစာရင်းဖွင့်ငွေ"
        '
        'txtOpAmt
        '
        Me.txtOpAmt.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtOpAmt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtOpAmt.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOpAmt.Location = New System.Drawing.Point(809, 120)
        Me.txtOpAmt.Name = "txtOpAmt"
        Me.txtOpAmt.Size = New System.Drawing.Size(161, 40)
        Me.txtOpAmt.TabIndex = 3327
        Me.txtOpAmt.Text = "0"
        Me.txtOpAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtSDate
        '
        Me.txtSDate.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtSDate.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtSDate.Location = New System.Drawing.Point(809, 227)
        Me.txtSDate.Name = "txtSDate"
        Me.txtSDate.Size = New System.Drawing.Size(161, 35)
        Me.txtSDate.TabIndex = 3329
        '
        'Label4
        '
        Me.Label4.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(620, 234)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(96, 27)
        Me.Label4.TabIndex = 3330
        Me.Label4.Text = "ဆိုင်ဖွင့်ရက်စွဲ"
        '
        'Label5
        '
        Me.Label5.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(620, 281)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(99, 27)
        Me.Label5.TabIndex = 3331
        Me.Label5.Text = "ဆိုင်/ဂိုထောင်"
        '
        'Label6
        '
        Me.Label6.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(620, 328)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(81, 27)
        Me.Label6.TabIndex = 3332
        Me.Label6.Text = "ကောင်တာ"
        '
        'Label7
        '
        Me.Label7.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(620, 375)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(121, 27)
        Me.Label7.TabIndex = 3333
        Me.Label7.Text = "အသုံးပြုသူအမည်"
        '
        'Label8
        '
        Me.Label8.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(337, 560)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(121, 27)
        Me.Label8.TabIndex = 3334
        Me.Label8.Text = "အသုံးပြုသူအဆင့်"
        Me.Label8.Visible = False
        '
        'Label9
        '
        Me.Label9.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(730, 570)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(182, 27)
        Me.Label9.TabIndex = 3335
        Me.Label9.Text = "အကောင့်သက်တမ်းကုန်ရန်"
        Me.Label9.Visible = False
        '
        'Label11
        '
        Me.Label11.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(620, 184)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(62, 27)
        Me.Label11.TabIndex = 3337
        Me.Label11.Text = "အကာင့်"
        '
        'lblAcNo
        '
        Me.lblAcNo.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblAcNo.AutoSize = True
        Me.lblAcNo.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAcNo.Location = New System.Drawing.Point(809, 184)
        Me.lblAcNo.Name = "lblAcNo"
        Me.lblAcNo.Size = New System.Drawing.Size(103, 27)
        Me.lblAcNo.TabIndex = 3338
        Me.lblAcNo.Text = "A012347586"
        '
        'cboCounter
        '
        Me.cboCounter.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.cboCounter.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboCounter.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboCounter.BackColor = System.Drawing.Color.White
        Me.cboCounter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboCounter.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboCounter.ForeColor = System.Drawing.Color.Black
        Me.cboCounter.FormattingEnabled = True
        Me.cboCounter.Items.AddRange(New Object() {"ဘောက်ချာနံပါတ်"})
        Me.cboCounter.Location = New System.Drawing.Point(809, 323)
        Me.cboCounter.Name = "cboCounter"
        Me.cboCounter.Size = New System.Drawing.Size(161, 35)
        Me.cboCounter.TabIndex = 3339
        '
        'CboUName
        '
        Me.CboUName.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.CboUName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.CboUName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.CboUName.BackColor = System.Drawing.Color.White
        Me.CboUName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CboUName.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboUName.ForeColor = System.Drawing.Color.Black
        Me.CboUName.FormattingEnabled = True
        Me.CboUName.Items.AddRange(New Object() {"ဘောက်ချာနံပါတ်"})
        Me.CboUName.Location = New System.Drawing.Point(809, 371)
        Me.CboUName.Name = "CboUName"
        Me.CboUName.Size = New System.Drawing.Size(161, 35)
        Me.CboUName.TabIndex = 3340
        '
        'lblExpDate
        '
        Me.lblExpDate.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblExpDate.AutoSize = True
        Me.lblExpDate.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblExpDate.Location = New System.Drawing.Point(919, 570)
        Me.lblExpDate.Name = "lblExpDate"
        Me.lblExpDate.Size = New System.Drawing.Size(103, 27)
        Me.lblExpDate.TabIndex = 3341
        Me.lblExpDate.Text = "A012347586"
        Me.lblExpDate.Visible = False
        '
        'lblULevel
        '
        Me.lblULevel.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblULevel.AutoSize = True
        Me.lblULevel.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblULevel.Location = New System.Drawing.Point(526, 560)
        Me.lblULevel.Name = "lblULevel"
        Me.lblULevel.Size = New System.Drawing.Size(103, 27)
        Me.lblULevel.TabIndex = 3342
        Me.lblULevel.Text = "A012347586"
        Me.lblULevel.Visible = False
        '
        'Button4
        '
        Me.Button4.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Button4.BackColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.Button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button4.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button4.ForeColor = System.Drawing.Color.White
        Me.Button4.Location = New System.Drawing.Point(809, 425)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(161, 35)
        Me.Button4.TabIndex = 3363
        Me.Button4.Text = "Save"
        Me.Button4.UseVisualStyleBackColor = False
        '
        'lblLoginStd
        '
        Me.lblLoginStd.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblLoginStd.AutoSize = True
        Me.lblLoginStd.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLoginStd.ForeColor = System.Drawing.Color.Red
        Me.lblLoginStd.Location = New System.Drawing.Point(436, 65)
        Me.lblLoginStd.Name = "lblLoginStd"
        Me.lblLoginStd.Size = New System.Drawing.Size(193, 22)
        Me.lblLoginStd.TabIndex = 3364
        Me.lblLoginStd.Text = "အသုံးပြုသူ ဝင်ရောက်ထားခြင်းမရှိပါ"
        '
        'btnInfo
        '
        Me.btnInfo.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnInfo.BackColor = System.Drawing.Color.White
        Me.btnInfo.BackgroundImage = Global.Ex.m.POS.My.Resources.Resources.Noti
        Me.btnInfo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnInfo.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnInfo.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnInfo.ForeColor = System.Drawing.Color.White
        Me.btnInfo.Location = New System.Drawing.Point(1012, 23)
        Me.btnInfo.Name = "btnInfo"
        Me.btnInfo.Size = New System.Drawing.Size(35, 44)
        Me.btnInfo.TabIndex = 3295
        Me.btnInfo.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnInfo.UseVisualStyleBackColor = False
        '
        'btnChat
        '
        Me.btnChat.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnChat.BackColor = System.Drawing.Color.White
        Me.btnChat.BackgroundImage = Global.Ex.m.POS.My.Resources.Resources.Chat
        Me.btnChat.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnChat.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnChat.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnChat.ForeColor = System.Drawing.Color.White
        Me.btnChat.Location = New System.Drawing.Point(950, 27)
        Me.btnChat.Name = "btnChat"
        Me.btnChat.Size = New System.Drawing.Size(35, 31)
        Me.btnChat.TabIndex = 3294
        Me.btnChat.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnChat.UseVisualStyleBackColor = False
        '
        'PictureBox1
        '
        Me.PictureBox1.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PictureBox1.Location = New System.Drawing.Point(16, 132)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(480, 370)
        Me.PictureBox1.TabIndex = 0
        Me.PictureBox1.TabStop = False
        '
        'txtBlc
        '
        Me.txtBlc.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtBlc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBlc.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBlc.Location = New System.Drawing.Point(976, 121)
        Me.txtBlc.Name = "txtBlc"
        Me.txtBlc.Size = New System.Drawing.Size(83, 40)
        Me.txtBlc.TabIndex = 3365
        Me.txtBlc.Text = "0"
        Me.txtBlc.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtBlc.Visible = False
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
        '
        'Label2
        '
        Me.Label2.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Pyidaungsu", 8.25!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Gray
        Me.Label2.Location = New System.Drawing.Point(306, 507)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(187, 19)
        Me.Label2.TabIndex = 3366
        Me.Label2.Text = "width 4.8in x Height 3.7in, .jpg format"
        '
        'UCShop
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txtBlc)
        Me.Controls.Add(Me.lblLoginStd)
        Me.Controls.Add(Me.Button4)
        Me.Controls.Add(Me.lblULevel)
        Me.Controls.Add(Me.lblExpDate)
        Me.Controls.Add(Me.CboUName)
        Me.Controls.Add(Me.cboCounter)
        Me.Controls.Add(Me.lblAcNo)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.txtSDate)
        Me.Controls.Add(Me.txtOpAmt)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.cboStore)
        Me.Controls.Add(Me.lblOther)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.btnInfo)
        Me.Controls.Add(Me.btnChat)
        Me.Controls.Add(Me.lblShopName)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.PictureBox1)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.Name = "UCShop"
        Me.Size = New System.Drawing.Size(1092, 612)
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents lblShopName As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents btnChat As Button
    Friend WithEvents btnInfo As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents lblOther As Label
    Friend WithEvents cboStore As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtOpAmt As TextBox
    Friend WithEvents txtSDate As DateTimePicker
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents lblAcNo As Label
    Friend WithEvents cboCounter As ComboBox
    Friend WithEvents CboUName As ComboBox
    Friend WithEvents lblExpDate As Label
    Friend WithEvents lblULevel As Label
    Friend WithEvents Button4 As Button
    Friend WithEvents lblLoginStd As Label
    Friend WithEvents txtBlc As TextBox
    Friend WithEvents OpenFileDialog1 As OpenFileDialog
    Friend WithEvents Label2 As Label
End Class
