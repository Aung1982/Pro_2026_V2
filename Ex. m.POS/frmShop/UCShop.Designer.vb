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
        Me.lblStore = New System.Windows.Forms.Label()
        Me.lblCounter = New System.Windows.Forms.Label()
        Me.lblAccount = New System.Windows.Forms.Label()
        Me.lblAcNo = New System.Windows.Forms.Label()
        Me.cboCashAccount = New System.Windows.Forms.ComboBox()
        Me.lblExpAmt = New System.Windows.Forms.Label()
        Me.btnNoti = New System.Windows.Forms.Button()
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker()
        Me.lblRegPhNo = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.btnChat2 = New System.Windows.Forms.Button()
        Me.lblShopName = New System.Windows.Forms.Label()
        Me.btnStarting = New System.Windows.Forms.Button()
        Me.lblShopDate = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtOpAmtB = New System.Windows.Forms.Label()
        Me.txtOpAmt = New System.Windows.Forms.Label()
        Me.lblOpening = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.btnOption = New System.Windows.Forms.PictureBox()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Label5 = New System.Windows.Forms.Label()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnOption, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblNotiPlus
        '
        Me.lblNotiPlus.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblNotiPlus.AutoSize = True
        Me.lblNotiPlus.BackColor = System.Drawing.Color.Red
        Me.lblNotiPlus.Font = New System.Drawing.Font("Pyidaungsu", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNotiPlus.ForeColor = System.Drawing.Color.White
        Me.lblNotiPlus.Location = New System.Drawing.Point(1023, 248)
        Me.lblNotiPlus.Name = "lblNotiPlus"
        Me.lblNotiPlus.Size = New System.Drawing.Size(0, 16)
        Me.lblNotiPlus.TabIndex = 3296
        Me.lblNotiPlus.Visible = False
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
        Me.cboStore.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboStore.ForeColor = System.Drawing.Color.Black
        Me.cboStore.FormattingEnabled = True
        Me.cboStore.Location = New System.Drawing.Point(487, 222)
        Me.cboStore.Name = "cboStore"
        Me.cboStore.Size = New System.Drawing.Size(161, 34)
        Me.cboStore.TabIndex = 3325
        '
        'lblStore
        '
        Me.lblStore.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lblStore.AutoSize = True
        Me.lblStore.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStore.ForeColor = System.Drawing.Color.Black
        Me.lblStore.Location = New System.Drawing.Point(370, 228)
        Me.lblStore.Name = "lblStore"
        Me.lblStore.Size = New System.Drawing.Size(76, 26)
        Me.lblStore.TabIndex = 3331
        Me.lblStore.Text = "ဆိုင်/ဆိုင်ခွဲ"
        '
        'lblCounter
        '
        Me.lblCounter.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lblCounter.AutoSize = True
        Me.lblCounter.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCounter.ForeColor = System.Drawing.Color.Black
        Me.lblCounter.Location = New System.Drawing.Point(370, 267)
        Me.lblCounter.Name = "lblCounter"
        Me.lblCounter.Size = New System.Drawing.Size(98, 26)
        Me.lblCounter.TabIndex = 3332
        Me.lblCounter.Text = "Cash Account"
        '
        'lblAccount
        '
        Me.lblAccount.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lblAccount.AutoSize = True
        Me.lblAccount.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAccount.ForeColor = System.Drawing.Color.Black
        Me.lblAccount.Location = New System.Drawing.Point(370, 187)
        Me.lblAccount.Name = "lblAccount"
        Me.lblAccount.Size = New System.Drawing.Size(67, 26)
        Me.lblAccount.TabIndex = 3337
        Me.lblAccount.Text = "အ‌ကောင့်"
        '
        'lblAcNo
        '
        Me.lblAcNo.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lblAcNo.AutoSize = True
        Me.lblAcNo.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAcNo.ForeColor = System.Drawing.Color.Black
        Me.lblAcNo.Location = New System.Drawing.Point(489, 187)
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
        Me.cboCashAccount.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboCashAccount.ForeColor = System.Drawing.Color.Black
        Me.cboCashAccount.FormattingEnabled = True
        Me.cboCashAccount.Location = New System.Drawing.Point(487, 262)
        Me.cboCashAccount.Name = "cboCashAccount"
        Me.cboCashAccount.Size = New System.Drawing.Size(161, 34)
        Me.cboCashAccount.TabIndex = 3339
        '
        'lblExpAmt
        '
        Me.lblExpAmt.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblExpAmt.Font = New System.Drawing.Font("Pyidaungsu", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblExpAmt.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lblExpAmt.Location = New System.Drawing.Point(900, 326)
        Me.lblExpAmt.Name = "lblExpAmt"
        Me.lblExpAmt.Size = New System.Drawing.Size(123, 39)
        Me.lblExpAmt.TabIndex = 3341
        Me.lblExpAmt.Text = "0.0"
        Me.lblExpAmt.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblExpAmt.Visible = False
        '
        'btnNoti
        '
        Me.btnNoti.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnNoti.BackColor = System.Drawing.Color.White
        Me.btnNoti.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnNoti.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNoti.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnNoti.ForeColor = System.Drawing.Color.White
        Me.btnNoti.Location = New System.Drawing.Point(1001, 248)
        Me.btnNoti.Name = "btnNoti"
        Me.btnNoti.Size = New System.Drawing.Size(35, 43)
        Me.btnNoti.TabIndex = 3295
        Me.btnNoti.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnNoti.UseVisualStyleBackColor = False
        Me.btnNoti.Visible = False
        '
        'BackgroundWorker1
        '
        Me.BackgroundWorker1.WorkerReportsProgress = True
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
        Me.Label2.Location = New System.Drawing.Point(927, 245)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(0, 16)
        Me.Label2.TabIndex = 3406
        Me.Label2.Visible = False
        '
        'btnChat2
        '
        Me.btnChat2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnChat2.BackColor = System.Drawing.Color.White
        Me.btnChat2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.btnChat2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnChat2.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnChat2.ForeColor = System.Drawing.Color.White
        Me.btnChat2.Location = New System.Drawing.Point(895, 249)
        Me.btnChat2.Name = "btnChat2"
        Me.btnChat2.Size = New System.Drawing.Size(46, 40)
        Me.btnChat2.TabIndex = 3405
        Me.btnChat2.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnChat2.UseVisualStyleBackColor = False
        Me.btnChat2.Visible = False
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
        'btnStarting
        '
        Me.btnStarting.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnStarting.BackColor = System.Drawing.Color.Red
        Me.btnStarting.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnStarting.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnStarting.ForeColor = System.Drawing.Color.Yellow
        Me.btnStarting.Location = New System.Drawing.Point(393, 542)
        Me.btnStarting.Name = "btnStarting"
        Me.btnStarting.Size = New System.Drawing.Size(390, 51)
        Me.btnStarting.TabIndex = 3418
        Me.btnStarting.Text = "လုပ်ငန်းစတင်လည်ပါတ်ပါမည်"
        Me.btnStarting.UseVisualStyleBackColor = False
        '
        'lblShopDate
        '
        Me.lblShopDate.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lblShopDate.AutoSize = True
        Me.lblShopDate.Font = New System.Drawing.Font("Pyidaungsu", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblShopDate.ForeColor = System.Drawing.Color.Black
        Me.lblShopDate.Location = New System.Drawing.Point(449, 46)
        Me.lblShopDate.Name = "lblShopDate"
        Me.lblShopDate.Size = New System.Drawing.Size(192, 46)
        Me.lblShopDate.TabIndex = 3330
        Me.lblShopDate.Text = "လပြည့်ဝန်းစတိုး"
        '
        'Label1
        '
        Me.Label1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(1002, 572)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(69, 22)
        Me.Label1.TabIndex = 3428
        Me.Label1.Text = "Ai Chatbox"
        '
        'txtOpAmtB
        '
        Me.txtOpAmtB.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.txtOpAmtB.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold)
        Me.txtOpAmtB.ForeColor = System.Drawing.Color.Black
        Me.txtOpAmtB.Location = New System.Drawing.Point(487, 355)
        Me.txtOpAmtB.Name = "txtOpAmtB"
        Me.txtOpAmtB.Size = New System.Drawing.Size(161, 29)
        Me.txtOpAmtB.TabIndex = 3419
        Me.txtOpAmtB.Text = "09"
        Me.txtOpAmtB.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'txtOpAmt
        '
        Me.txtOpAmt.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.txtOpAmt.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold)
        Me.txtOpAmt.ForeColor = System.Drawing.Color.Black
        Me.txtOpAmt.Location = New System.Drawing.Point(487, 313)
        Me.txtOpAmt.Name = "txtOpAmt"
        Me.txtOpAmt.Size = New System.Drawing.Size(161, 29)
        Me.txtOpAmt.TabIndex = 3418
        Me.txtOpAmt.Text = "09"
        Me.txtOpAmt.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblOpening
        '
        Me.lblOpening.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lblOpening.AutoSize = True
        Me.lblOpening.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblOpening.ForeColor = System.Drawing.Color.Black
        Me.lblOpening.Location = New System.Drawing.Point(370, 314)
        Me.lblOpening.Name = "lblOpening"
        Me.lblOpening.Size = New System.Drawing.Size(115, 26)
        Me.lblOpening.TabIndex = 3326
        Me.lblOpening.Text = "ငွေသားလက်ကျန်"
        '
        'Label3
        '
        Me.Label3.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Black
        Me.Label3.Location = New System.Drawing.Point(370, 356)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(104, 26)
        Me.Label3.TabIndex = 3416
        Me.Label3.Text = "ဘဏ်လက်ကျန်"
        '
        'Label4
        '
        Me.Label4.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(8, 570)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(69, 22)
        Me.Label4.TabIndex = 3430
        Me.Label4.Text = "User Guide"
        Me.Label4.Visible = False
        '
        'PictureBox1
        '
        Me.PictureBox1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.PictureBox1.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.manual_book
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PictureBox1.Location = New System.Drawing.Point(22, 524)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(43, 43)
        Me.PictureBox1.TabIndex = 3429
        Me.PictureBox1.TabStop = False
        Me.PictureBox1.Visible = False
        '
        'btnOption
        '
        Me.btnOption.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnOption.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.des_aichat
        Me.btnOption.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnOption.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnOption.Location = New System.Drawing.Point(1016, 524)
        Me.btnOption.Name = "btnOption"
        Me.btnOption.Size = New System.Drawing.Size(43, 43)
        Me.btnOption.TabIndex = 3427
        Me.btnOption.TabStop = False
        '
        'Button3
        '
        Me.Button3.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Button3.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.sale_credit_sale
        Me.Button3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button3.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button3.ForeColor = System.Drawing.Color.White
        Me.Button3.Location = New System.Drawing.Point(488, 405)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(153, 68)
        Me.Button3.TabIndex = 3412
        Me.Button3.Text = "OK"
        Me.Button3.UseVisualStyleBackColor = True
        '
        'Panel2
        '
        Me.Panel2.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Panel2.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.succcess
        Me.Panel2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Panel2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Panel2.Location = New System.Drawing.Point(488, 127)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(103, 24)
        Me.Panel2.TabIndex = 3411
        '
        'Label5
        '
        Me.Label5.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(18, 451)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(61, 22)
        Me.Label5.TabIndex = 3431
        Me.Label5.Text = "Feedback"
        Me.Label5.Visible = False
        '
        'UCShop
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.txtOpAmtB)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtOpAmt)
        Me.Controls.Add(Me.btnOption)
        Me.Controls.Add(Me.lblOpening)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.btnStarting)
        Me.Controls.Add(Me.lblShopName)
        Me.Controls.Add(Me.Button3)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.btnChat2)
        Me.Controls.Add(Me.lblRegPhNo)
        Me.Controls.Add(Me.lblNotiPlus)
        Me.Controls.Add(Me.lblExpAmt)
        Me.Controls.Add(Me.cboCashAccount)
        Me.Controls.Add(Me.lblAcNo)
        Me.Controls.Add(Me.lblAccount)
        Me.Controls.Add(Me.lblCounter)
        Me.Controls.Add(Me.lblStore)
        Me.Controls.Add(Me.lblShopDate)
        Me.Controls.Add(Me.cboStore)
        Me.Controls.Add(Me.lblOther)
        Me.Controls.Add(Me.btnNoti)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.Name = "UCShop"
        Me.Size = New System.Drawing.Size(1092, 612)
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnOption, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents btnNoti As Button
    Friend WithEvents lblNotiPlus As Label
    Friend WithEvents lblOther As Label
    Friend WithEvents cboStore As ComboBox
    Friend WithEvents lblOpening As Label
    Friend WithEvents lblStore As Label
    Friend WithEvents lblCounter As Label
    Friend WithEvents lblAccount As Label
    Friend WithEvents lblAcNo As Label
    Friend WithEvents cboCashAccount As ComboBox
    Friend WithEvents lblExpAmt As Label
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents lblRegPhNo As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents btnChat2 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Panel2 As Panel
    Friend WithEvents lblShopName As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents btnStarting As Button
    Friend WithEvents lblShopDate As Label
    Friend WithEvents btnOption As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents txtOpAmtB As Label
    Friend WithEvents txtOpAmt As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
End Class
