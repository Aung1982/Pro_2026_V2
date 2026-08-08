<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UC_FixedAssets_Buy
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
        Me.cboAboutTitle = New System.Windows.Forms.ComboBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.cboCashBank = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.ChkIsConsign = New System.Windows.Forms.CheckBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtNetAmt = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.pikEDate = New System.Windows.Forms.DateTimePicker()
        Me.txtFixedMonth = New System.Windows.Forms.TextBox()
        Me.txtRemark = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.cboAbout = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtSCName = New System.Windows.Forms.ComboBox()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'cboAboutTitle
        '
        Me.cboAboutTitle.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboAboutTitle.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboAboutTitle.BackColor = System.Drawing.Color.White
        Me.cboAboutTitle.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboAboutTitle.ForeColor = System.Drawing.Color.Black
        Me.cboAboutTitle.FormattingEnabled = True
        Me.cboAboutTitle.Items.AddRange(New Object() {"မြေ", "အဆောက်အအုံ", "လုပ်ငန်းသုံးယာဉ်များ", "စက်ပစ္စည်းများ", "ရုံးသုံးပစ္စည်းများ"})
        Me.cboAboutTitle.Location = New System.Drawing.Point(135, 222)
        Me.cboAboutTitle.Name = "cboAboutTitle"
        Me.cboAboutTitle.Size = New System.Drawing.Size(165, 41)
        Me.cboAboutTitle.TabIndex = 3635
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label5.Location = New System.Drawing.Point(16, 228)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(117, 30)
        Me.Label5.TabIndex = 3650
        Me.Label5.Text = "အကြောင်းအရာ"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(187, 470)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(31, 30)
        Me.Label1.TabIndex = 3649
        Me.Label1.Text = "လ"
        '
        'PictureBox1
        '
        Me.PictureBox1.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.Plus_7_2026
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PictureBox1.Location = New System.Drawing.Point(302, 49)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(24, 24)
        Me.PictureBox1.TabIndex = 3648
        Me.PictureBox1.TabStop = False
        '
        'cboCashBank
        '
        Me.cboCashBank.BackColor = System.Drawing.Color.White
        Me.cboCashBank.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboCashBank.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboCashBank.ForeColor = System.Drawing.Color.Black
        Me.cboCashBank.FormattingEnabled = True
        Me.cboCashBank.Items.AddRange(New Object() {"ငွေလွဲရန်", "ငွေသွင်းရန်"})
        Me.cboCashBank.Location = New System.Drawing.Point(135, 100)
        Me.cboCashBank.Name = "cboCashBank"
        Me.cboCashBank.Size = New System.Drawing.Size(165, 41)
        Me.cboCashBank.TabIndex = 3633
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(55, 106)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(78, 30)
        Me.Label3.TabIndex = 3642
        Me.Label3.Text = "ငွေပေးပုံစံ"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label10.Location = New System.Drawing.Point(16, 48)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(117, 30)
        Me.Label10.TabIndex = 3641
        Me.Label10.Text = "ရောင်းသူအမည်"
        '
        'ChkIsConsign
        '
        Me.ChkIsConsign.AutoSize = True
        Me.ChkIsConsign.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ChkIsConsign.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.ChkIsConsign.Location = New System.Drawing.Point(138, 514)
        Me.ChkIsConsign.Name = "ChkIsConsign"
        Me.ChkIsConsign.Size = New System.Drawing.Size(188, 34)
        Me.ChkIsConsign.TabIndex = 3640
        Me.ChkIsConsign.Text = "Hire Puchase အရစ်ကျ"
        Me.ChkIsConsign.UseVisualStyleBackColor = True
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label8.Location = New System.Drawing.Point(52, 350)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(81, 30)
        Me.Label8.TabIndex = 3647
        Me.Label8.Text = "ငွေပမာဏ"
        '
        'txtNetAmt
        '
        Me.txtNetAmt.BackColor = System.Drawing.Color.White
        Me.txtNetAmt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNetAmt.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNetAmt.Location = New System.Drawing.Point(135, 345)
        Me.txtNetAmt.Name = "txtNetAmt"
        Me.txtNetAmt.Size = New System.Drawing.Size(165, 40)
        Me.txtNetAmt.TabIndex = 3637
        Me.txtNetAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label7.Location = New System.Drawing.Point(19, 412)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(114, 30)
        Me.Label7.TabIndex = 3646
        Me.Label7.Text = "စတင်သည့်ရက်"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label6.Location = New System.Drawing.Point(52, 470)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(81, 30)
        Me.Label6.TabIndex = 3645
        Me.Label6.Text = "သက်တမ်း"
        '
        'pikEDate
        '
        Me.pikEDate.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pikEDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.pikEDate.Location = New System.Drawing.Point(135, 407)
        Me.pikEDate.Name = "pikEDate"
        Me.pikEDate.Size = New System.Drawing.Size(165, 40)
        Me.pikEDate.TabIndex = 3638
        '
        'txtFixedMonth
        '
        Me.txtFixedMonth.BackColor = System.Drawing.Color.White
        Me.txtFixedMonth.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtFixedMonth.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtFixedMonth.Location = New System.Drawing.Point(134, 465)
        Me.txtFixedMonth.Name = "txtFixedMonth"
        Me.txtFixedMonth.Size = New System.Drawing.Size(47, 40)
        Me.txtFixedMonth.TabIndex = 3639
        Me.txtFixedMonth.Text = "1"
        '
        'txtRemark
        '
        Me.txtRemark.BackColor = System.Drawing.Color.White
        Me.txtRemark.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRemark.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRemark.Location = New System.Drawing.Point(135, 284)
        Me.txtRemark.Name = "txtRemark"
        Me.txtRemark.Size = New System.Drawing.Size(165, 40)
        Me.txtRemark.TabIndex = 3636
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label4.Location = New System.Drawing.Point(61, 289)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(72, 30)
        Me.Label4.TabIndex = 3643
        Me.Label4.Text = "မှတ်ချက်"
        '
        'cboAbout
        '
        Me.cboAbout.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboAbout.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboAbout.BackColor = System.Drawing.Color.White
        Me.cboAbout.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboAbout.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboAbout.ForeColor = System.Drawing.Color.Black
        Me.cboAbout.FormattingEnabled = True
        Me.cboAbout.Items.AddRange(New Object() {"မြေ", "အဆောက်အအုံ", "လုပ်ငန်းသုံးယာဉ်များ", "စက်ပစ္စည်းများ", "ရုံးသုံးပစ္စည်းများ"})
        Me.cboAbout.Location = New System.Drawing.Point(135, 160)
        Me.cboAbout.Name = "cboAbout"
        Me.cboAbout.Size = New System.Drawing.Size(165, 41)
        Me.cboAbout.TabIndex = 3634
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(62, 166)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(71, 30)
        Me.Label2.TabIndex = 3644
        Me.Label2.Text = "ခေါင်းစဉ်"
        '
        'txtSCName
        '
        Me.txtSCName.BackColor = System.Drawing.Color.White
        Me.txtSCName.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSCName.ForeColor = System.Drawing.Color.Black
        Me.txtSCName.FormattingEnabled = True
        Me.txtSCName.Items.AddRange(New Object() {"Retails (F10)", "Wholesales 1", "Wholesales 2", "Wholesales 3"})
        Me.txtSCName.Location = New System.Drawing.Point(135, 41)
        Me.txtSCName.Name = "txtSCName"
        Me.txtSCName.Size = New System.Drawing.Size(165, 41)
        Me.txtSCName.TabIndex = 3651
        '
        'UC_FixedAssets_Buy
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 26.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.Controls.Add(Me.txtSCName)
        Me.Controls.Add(Me.cboAboutTitle)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.cboCashBank)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.ChkIsConsign)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.txtNetAmt)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.pikEDate)
        Me.Controls.Add(Me.txtFixedMonth)
        Me.Controls.Add(Me.txtRemark)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.cboAbout)
        Me.Controls.Add(Me.Label2)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.Name = "UC_FixedAssets_Buy"
        Me.Size = New System.Drawing.Size(397, 590)
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents cboAboutTitle As ComboBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents cboCashBank As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents ChkIsConsign As CheckBox
    Friend WithEvents Label8 As Label
    Friend WithEvents txtNetAmt As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents pikEDate As DateTimePicker
    Friend WithEvents txtFixedMonth As TextBox
    Friend WithEvents txtRemark As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents cboAbout As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtSCName As ComboBox
End Class
