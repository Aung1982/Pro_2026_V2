<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UCSaleOut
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(UCSaleOut))
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.txtDiscount = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.lblExRate = New System.Windows.Forms.Label()
        Me.lblExlbl = New System.Windows.Forms.Label()
        Me.PnlExSlipter = New System.Windows.Forms.Panel()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.lblSubTotal = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.btnTransfer = New System.Windows.Forms.Button()
        Me.btnDraft = New System.Windows.Forms.Button()
        Me.PictureBox6 = New System.Windows.Forms.PictureBox()
        Me.PictureBox5 = New System.Windows.Forms.PictureBox()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.PicExLogo = New System.Windows.Forms.PictureBox()
        Me.PnlTran = New System.Windows.Forms.Panel()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.txtRemark = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.cboToStore = New System.Windows.Forms.ComboBox()
        Me.cboDoType = New System.Windows.Forms.ComboBox()
        Me.PnlSale = New System.Windows.Forms.Panel()
        CType(Me.PictureBox6, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PicExLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PnlTran.SuspendLayout()
        Me.PnlSale.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.White
        Me.Panel2.Location = New System.Drawing.Point(436, 66)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(110, 2)
        Me.Panel2.TabIndex = 3234
        '
        'txtDiscount
        '
        Me.txtDiscount.BackColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.txtDiscount.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtDiscount.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDiscount.ForeColor = System.Drawing.Color.DodgerBlue
        Me.txtDiscount.Location = New System.Drawing.Point(440, 39)
        Me.txtDiscount.Name = "txtDiscount"
        Me.txtDiscount.Size = New System.Drawing.Size(100, 33)
        Me.txtDiscount.TabIndex = 3235
        Me.txtDiscount.Text = "500"
        Me.txtDiscount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label3.ForeColor = System.Drawing.Color.White
        Me.Label3.Location = New System.Drawing.Point(327, 88)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(148, 27)
        Me.Label3.TabIndex = 3233
        Me.Label3.Text = "အကြွေးရောင်း (F7)"
        '
        'lblExRate
        '
        Me.lblExRate.AutoSize = True
        Me.lblExRate.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblExRate.ForeColor = System.Drawing.Color.White
        Me.lblExRate.Location = New System.Drawing.Point(78, 60)
        Me.lblExRate.Name = "lblExRate"
        Me.lblExRate.Size = New System.Drawing.Size(70, 27)
        Me.lblExRate.TabIndex = 3232
        Me.lblExRate.Text = "1560 ks"
        '
        'lblExlbl
        '
        Me.lblExlbl.AutoSize = True
        Me.lblExlbl.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold)
        Me.lblExlbl.ForeColor = System.Drawing.Color.White
        Me.lblExlbl.Location = New System.Drawing.Point(13, 13)
        Me.lblExlbl.Name = "lblExlbl"
        Me.lblExlbl.Size = New System.Drawing.Size(119, 26)
        Me.lblExlbl.TabIndex = 3230
        Me.lblExlbl.Text = "Exchange Rate"
        '
        'PnlExSlipter
        '
        Me.PnlExSlipter.BackColor = System.Drawing.Color.White
        Me.PnlExSlipter.Location = New System.Drawing.Point(152, 11)
        Me.PnlExSlipter.Name = "PnlExSlipter"
        Me.PnlExSlipter.Size = New System.Drawing.Size(3, 100)
        Me.PnlExSlipter.TabIndex = 3229
        '
        'Panel4
        '
        Me.Panel4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel4.BackColor = System.Drawing.Color.White
        Me.Panel4.Location = New System.Drawing.Point(1129, 11)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(3, 100)
        Me.Panel4.TabIndex = 3225
        '
        'Panel3
        '
        Me.Panel3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel3.BackColor = System.Drawing.Color.White
        Me.Panel3.Location = New System.Drawing.Point(989, 11)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(3, 100)
        Me.Panel3.TabIndex = 3224
        '
        'lblSubTotal
        '
        Me.lblSubTotal.Font = New System.Drawing.Font("Pyidaungsu", 15.75!, System.Drawing.FontStyle.Bold)
        Me.lblSubTotal.ForeColor = System.Drawing.Color.White
        Me.lblSubTotal.Location = New System.Drawing.Point(428, 5)
        Me.lblSubTotal.Name = "lblSubTotal"
        Me.lblSubTotal.Size = New System.Drawing.Size(123, 36)
        Me.lblSubTotal.TabIndex = 3222
        Me.lblSubTotal.Text = "25000"
        Me.lblSubTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label11.ForeColor = System.Drawing.Color.White
        Me.Label11.Location = New System.Drawing.Point(327, 52)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(74, 27)
        Me.Label11.TabIndex = 3221
        Me.Label11.Text = "လျှော့ငွေ"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label10.ForeColor = System.Drawing.Color.White
        Me.Label10.Location = New System.Drawing.Point(327, 15)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(82, 27)
        Me.Label10.TabIndex = 3220
        Me.Label10.Text = "ကျသင့်ငွေ"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Label8.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold)
        Me.Label8.ForeColor = System.Drawing.Color.White
        Me.Label8.Location = New System.Drawing.Point(39, 17)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(179, 26)
        Me.Label8.TabIndex = 3239
        Me.Label8.Text = "ဝန်ဆောင်ခပေါင်းထည့်ရန်"
        '
        'btnTransfer
        '
        Me.btnTransfer.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnTransfer.BackColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.btnTransfer.BackgroundImage = CType(resources.GetObject("btnTransfer.BackgroundImage"), System.Drawing.Image)
        Me.btnTransfer.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.btnTransfer.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnTransfer.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.btnTransfer.Location = New System.Drawing.Point(1133, 0)
        Me.btnTransfer.Name = "btnTransfer"
        Me.btnTransfer.Size = New System.Drawing.Size(135, 120)
        Me.btnTransfer.TabIndex = 3242
        Me.btnTransfer.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnTransfer.UseVisualStyleBackColor = False
        '
        'btnDraft
        '
        Me.btnDraft.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnDraft.BackColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.btnDraft.BackgroundImage = CType(resources.GetObject("btnDraft.BackgroundImage"), System.Drawing.Image)
        Me.btnDraft.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.btnDraft.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDraft.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.btnDraft.Location = New System.Drawing.Point(993, 0)
        Me.btnDraft.Name = "btnDraft"
        Me.btnDraft.Size = New System.Drawing.Size(135, 120)
        Me.btnDraft.TabIndex = 3241
        Me.btnDraft.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnDraft.UseVisualStyleBackColor = False
        '
        'PictureBox6
        '
        Me.PictureBox6.BackgroundImage = Global.Ex.m.POS.My.Resources.Resources.Down
        Me.PictureBox6.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox6.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PictureBox6.Location = New System.Drawing.Point(202, 24)
        Me.PictureBox6.Name = "PictureBox6"
        Me.PictureBox6.Size = New System.Drawing.Size(23, 13)
        Me.PictureBox6.TabIndex = 3240
        Me.PictureBox6.TabStop = False
        '
        'PictureBox5
        '
        Me.PictureBox5.BackgroundImage = Global.Ex.m.POS.My.Resources.Resources.Printer
        Me.PictureBox5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox5.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PictureBox5.Location = New System.Drawing.Point(48, 56)
        Me.PictureBox5.Name = "PictureBox5"
        Me.PictureBox5.Size = New System.Drawing.Size(35, 28)
        Me.PictureBox5.TabIndex = 3237
        Me.PictureBox5.TabStop = False
        '
        'PictureBox2
        '
        Me.PictureBox2.BackgroundImage = Global.Ex.m.POS.My.Resources.Resources.Plus
        Me.PictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PictureBox2.Location = New System.Drawing.Point(512, 84)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(30, 30)
        Me.PictureBox2.TabIndex = 3236
        Me.PictureBox2.TabStop = False
        '
        'PicExLogo
        '
        Me.PicExLogo.BackgroundImage = Global.Ex.m.POS.My.Resources.Resources.US
        Me.PicExLogo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PicExLogo.Location = New System.Drawing.Point(24, 43)
        Me.PicExLogo.Name = "PicExLogo"
        Me.PicExLogo.Size = New System.Drawing.Size(45, 45)
        Me.PicExLogo.TabIndex = 3231
        Me.PicExLogo.TabStop = False
        '
        'PnlTran
        '
        Me.PnlTran.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.PnlTran.BackColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.PnlTran.Controls.Add(Me.Button1)
        Me.PnlTran.Controls.Add(Me.Panel1)
        Me.PnlTran.Controls.Add(Me.txtRemark)
        Me.PnlTran.Controls.Add(Me.Label5)
        Me.PnlTran.Controls.Add(Me.cboToStore)
        Me.PnlTran.Controls.Add(Me.cboDoType)
        Me.PnlTran.Location = New System.Drawing.Point(161, 0)
        Me.PnlTran.Name = "PnlTran"
        Me.PnlTran.Size = New System.Drawing.Size(826, 120)
        Me.PnlTran.TabIndex = 3243
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button1.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.ForeColor = System.Drawing.Color.White
        Me.Button1.Location = New System.Drawing.Point(422, 29)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(99, 29)
        Me.Button1.TabIndex = 3236
        Me.Button1.Text = "Ok"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.White
        Me.Panel1.Location = New System.Drawing.Point(110, 90)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(600, 2)
        Me.Panel1.TabIndex = 3235
        '
        'txtRemark
        '
        Me.txtRemark.BackColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.txtRemark.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtRemark.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRemark.ForeColor = System.Drawing.Color.White
        Me.txtRemark.Location = New System.Drawing.Point(110, 69)
        Me.txtRemark.Name = "txtRemark"
        Me.txtRemark.Size = New System.Drawing.Size(600, 21)
        Me.txtRemark.TabIndex = 3234
        Me.txtRemark.Text = "1234"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.White
        Me.Label5.Location = New System.Drawing.Point(15, 71)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(102, 22)
        Me.Label5.TabIndex = 3233
        Me.Label5.Text = "မှတ်ချက်ရေးရန်"
        Me.Label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cboToStore
        '
        Me.cboToStore.BackColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.cboToStore.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboToStore.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboToStore.ForeColor = System.Drawing.Color.White
        Me.cboToStore.FormattingEnabled = True
        Me.cboToStore.Items.AddRange(New Object() {"အပြောင်းအရွှေ့", "အပျက်စာရင်းသွင်ရန်", "ဆိုင်သုံးစာရင်းသွင်းရန်"})
        Me.cboToStore.Location = New System.Drawing.Point(266, 28)
        Me.cboToStore.Name = "cboToStore"
        Me.cboToStore.Size = New System.Drawing.Size(150, 30)
        Me.cboToStore.TabIndex = 3204
        '
        'cboDoType
        '
        Me.cboDoType.BackColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.cboDoType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboDoType.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboDoType.ForeColor = System.Drawing.Color.White
        Me.cboDoType.FormattingEnabled = True
        Me.cboDoType.Items.AddRange(New Object() {"အပြောင်းအရွှေ့", "အပျက်စာရင်းသွင်ရန်", "ဆိုင်သုံးစာရင်းသွင်းရန်"})
        Me.cboDoType.Location = New System.Drawing.Point(110, 28)
        Me.cboDoType.Name = "cboDoType"
        Me.cboDoType.Size = New System.Drawing.Size(150, 30)
        Me.cboDoType.TabIndex = 3203
        '
        'PnlSale
        '
        Me.PnlSale.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.PnlSale.BackColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.PnlSale.Controls.Add(Me.Label8)
        Me.PnlSale.Controls.Add(Me.Label10)
        Me.PnlSale.Controls.Add(Me.Label11)
        Me.PnlSale.Controls.Add(Me.PictureBox6)
        Me.PnlSale.Controls.Add(Me.lblSubTotal)
        Me.PnlSale.Controls.Add(Me.Label3)
        Me.PnlSale.Controls.Add(Me.PictureBox5)
        Me.PnlSale.Controls.Add(Me.PictureBox2)
        Me.PnlSale.Controls.Add(Me.Panel2)
        Me.PnlSale.Controls.Add(Me.txtDiscount)
        Me.PnlSale.Location = New System.Drawing.Point(161, 0)
        Me.PnlSale.Name = "PnlSale"
        Me.PnlSale.Size = New System.Drawing.Size(826, 120)
        Me.PnlSale.TabIndex = 3244
        '
        'UCSaleOut
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.Controls.Add(Me.btnTransfer)
        Me.Controls.Add(Me.btnDraft)
        Me.Controls.Add(Me.lblExRate)
        Me.Controls.Add(Me.PicExLogo)
        Me.Controls.Add(Me.lblExlbl)
        Me.Controls.Add(Me.PnlExSlipter)
        Me.Controls.Add(Me.Panel4)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.PnlTran)
        Me.Controls.Add(Me.PnlSale)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!)
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Name = "UCSaleOut"
        Me.Size = New System.Drawing.Size(1280, 120)
        CType(Me.PictureBox6, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PicExLogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PnlTran.ResumeLayout(False)
        Me.PnlTran.PerformLayout()
        Me.PnlSale.ResumeLayout(False)
        Me.PnlSale.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Panel2 As Panel
    Friend WithEvents txtDiscount As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents lblExRate As Label
    Friend WithEvents PicExLogo As PictureBox
    Friend WithEvents lblExlbl As Label
    Friend WithEvents PnlExSlipter As Panel
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents lblSubTotal As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents PictureBox5 As PictureBox
    Friend WithEvents Label8 As Label
    Friend WithEvents PictureBox6 As PictureBox
    Friend WithEvents btnDraft As Button
    Friend WithEvents btnTransfer As Button
    Friend WithEvents PnlTran As Panel
    Friend WithEvents cboToStore As ComboBox
    Friend WithEvents cboDoType As ComboBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents txtRemark As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents PnlSale As Panel
End Class
