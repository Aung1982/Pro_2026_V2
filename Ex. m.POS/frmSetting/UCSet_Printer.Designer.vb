<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UCSet_Printer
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
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.cbocPort = New System.Windows.Forms.ComboBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.cboComBRate = New System.Windows.Forms.ComboBox()
        Me.cboComPort = New System.Windows.Forms.ComboBox()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.LinkLabel2 = New System.Windows.Forms.LinkLabel()
        Me.PicA4 = New System.Windows.Forms.PictureBox()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.LinkLabel3 = New System.Windows.Forms.LinkLabel()
        Me.PicA5 = New System.Windows.Forms.PictureBox()
        Me.OpenFileDialog2 = New System.Windows.Forms.OpenFileDialog()
        Me.cboWeb = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.grpDatabase = New System.Windows.Forms.GroupBox()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.btnWeb = New System.Windows.Forms.Button()
        Me.OpenFileDialog3 = New System.Windows.Forms.OpenFileDialog()
        Me.SaveFileDialog1 = New System.Windows.Forms.SaveFileDialog()
        Me.chkOffUpd = New System.Windows.Forms.Button()
        Me.GroupBox5 = New System.Windows.Forms.GroupBox()
        Me.LinkLabel1 = New System.Windows.Forms.LinkLabel()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.radSlipR = New System.Windows.Forms.RadioButton()
        Me.radSlipM = New System.Windows.Forms.RadioButton()
        Me.radSlipL = New System.Windows.Forms.RadioButton()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.PicSlip = New System.Windows.Forms.PictureBox()
        Me.OpenFileDialog4 = New System.Windows.Forms.OpenFileDialog()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.btnStore = New System.Windows.Forms.PictureBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        CType(Me.PicA4, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox4.SuspendLayout()
        CType(Me.PicA5, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpDatabase.SuspendLayout()
        Me.GroupBox5.SuspendLayout()
        CType(Me.PicSlip, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnStore, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.GroupBox1.Controls.Add(Me.cbocPort)
        Me.GroupBox1.Controls.Add(Me.Label7)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.cboComBRate)
        Me.GroupBox1.Controls.Add(Me.cboComPort)
        Me.GroupBox1.Location = New System.Drawing.Point(9, 142)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(276, 132)
        Me.GroupBox1.TabIndex = 3301
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Customer Display Setting"
        '
        'cbocPort
        '
        Me.cbocPort.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbocPort.FormattingEnabled = True
        Me.cbocPort.Items.AddRange(New Object() {"1", "2", "3", "4", "5", "6"})
        Me.cbocPort.Location = New System.Drawing.Point(91, 92)
        Me.cbocPort.Name = "cbocPort"
        Me.cbocPort.Size = New System.Drawing.Size(179, 34)
        Me.cbocPort.TabIndex = 3307
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label7.Location = New System.Drawing.Point(7, 96)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(76, 26)
        Me.Label7.TabIndex = 3306
        Me.Label7.Text = "Com Port "
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label4.Location = New System.Drawing.Point(7, 61)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(82, 26)
        Me.Label4.TabIndex = 3304
        Me.Label4.Text = "Buad Rate "
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(7, 26)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(43, 26)
        Me.Label1.TabIndex = 3303
        Me.Label1.Text = "Port "
        '
        'cboComBRate
        '
        Me.cboComBRate.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboComBRate.FormattingEnabled = True
        Me.cboComBRate.Items.AddRange(New Object() {"2400", "9600"})
        Me.cboComBRate.Location = New System.Drawing.Point(91, 57)
        Me.cboComBRate.Name = "cboComBRate"
        Me.cboComBRate.Size = New System.Drawing.Size(179, 34)
        Me.cboComBRate.TabIndex = 3302
        '
        'cboComPort
        '
        Me.cboComPort.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboComPort.FormattingEnabled = True
        Me.cboComPort.Items.AddRange(New Object() {"1", "2", "3", "4", "5", "6"})
        Me.cboComPort.Location = New System.Drawing.Point(91, 22)
        Me.cboComPort.Name = "cboComPort"
        Me.cboComPort.Size = New System.Drawing.Size(179, 34)
        Me.cboComPort.TabIndex = 2
        '
        'GroupBox3
        '
        Me.GroupBox3.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.GroupBox3.Controls.Add(Me.LinkLabel2)
        Me.GroupBox3.Controls.Add(Me.PicA4)
        Me.GroupBox3.Location = New System.Drawing.Point(300, 90)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(780, 184)
        Me.GroupBox3.TabIndex = 3303
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "for A4 voucher in Logo (Max Size 7.4 in x 1.75 in)"
        '
        'LinkLabel2
        '
        Me.LinkLabel2.AutoSize = True
        Me.LinkLabel2.Location = New System.Drawing.Point(681, 161)
        Me.LinkLabel2.Name = "LinkLabel2"
        Me.LinkLabel2.Size = New System.Drawing.Size(81, 21)
        Me.LinkLabel2.TabIndex = 3496
        Me.LinkLabel2.TabStop = True
        Me.LinkLabel2.Text = "Remove Logo"
        '
        'PicA4
        '
        Me.PicA4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PicA4.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PicA4.Location = New System.Drawing.Point(21, 18)
        Me.PicA4.Name = "PicA4"
        Me.PicA4.Size = New System.Drawing.Size(740, 140)
        Me.PicA4.TabIndex = 0
        Me.PicA4.TabStop = False
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
        '
        'GroupBox4
        '
        Me.GroupBox4.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.GroupBox4.Controls.Add(Me.LinkLabel3)
        Me.GroupBox4.Controls.Add(Me.PicA5)
        Me.GroupBox4.Location = New System.Drawing.Point(300, 292)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(550, 181)
        Me.GroupBox4.TabIndex = 3304
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "for A5 voucher in Logo (Max Size 5.35 in x 1.5 in)"
        '
        'LinkLabel3
        '
        Me.LinkLabel3.AutoSize = True
        Me.LinkLabel3.Location = New System.Drawing.Point(463, 153)
        Me.LinkLabel3.Name = "LinkLabel3"
        Me.LinkLabel3.Size = New System.Drawing.Size(81, 21)
        Me.LinkLabel3.TabIndex = 3496
        Me.LinkLabel3.TabStop = True
        Me.LinkLabel3.Text = "Remove Logo"
        '
        'PicA5
        '
        Me.PicA5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PicA5.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PicA5.Location = New System.Drawing.Point(8, 20)
        Me.PicA5.Name = "PicA5"
        Me.PicA5.Size = New System.Drawing.Size(535, 130)
        Me.PicA5.TabIndex = 0
        Me.PicA5.TabStop = False
        '
        'OpenFileDialog2
        '
        Me.OpenFileDialog2.FileName = "OpenFileDialog1"
        '
        'cboWeb
        '
        Me.cboWeb.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.cboWeb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboWeb.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboWeb.FormattingEnabled = True
        Me.cboWeb.Items.AddRange(New Object() {"default", "Firefox", "Chrome"})
        Me.cboWeb.Location = New System.Drawing.Point(98, 98)
        Me.cboWeb.Name = "cboWeb"
        Me.cboWeb.Size = New System.Drawing.Size(185, 34)
        Me.cboWeb.TabIndex = 3306
        '
        'Label2
        '
        Me.Label2.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(9, 102)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(79, 26)
        Me.Label2.TabIndex = 3307
        Me.Label2.Text = "IE Browser"
        '
        'grpDatabase
        '
        Me.grpDatabase.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.grpDatabase.Controls.Add(Me.Button3)
        Me.grpDatabase.Controls.Add(Me.Button2)
        Me.grpDatabase.Controls.Add(Me.Button1)
        Me.grpDatabase.Controls.Add(Me.btnWeb)
        Me.grpDatabase.Location = New System.Drawing.Point(149, 498)
        Me.grpDatabase.Name = "grpDatabase"
        Me.grpDatabase.Size = New System.Drawing.Size(587, 77)
        Me.grpDatabase.TabIndex = 3393
        Me.grpDatabase.TabStop = False
        Me.grpDatabase.Text = "Database Setting"
        '
        'Button3
        '
        Me.Button3.BackColor = System.Drawing.Color.Red
        Me.Button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button3.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button3.ForeColor = System.Drawing.Color.White
        Me.Button3.Location = New System.Drawing.Point(428, 27)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(131, 35)
        Me.Button3.TabIndex = 3376
        Me.Button3.Text = "View Jobs"
        Me.Button3.UseVisualStyleBackColor = False
        '
        'Button2
        '
        Me.Button2.BackColor = System.Drawing.Color.Red
        Me.Button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button2.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button2.ForeColor = System.Drawing.Color.White
        Me.Button2.Location = New System.Drawing.Point(291, 27)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(131, 35)
        Me.Button2.TabIndex = 3375
        Me.Button2.Text = "Reset Database"
        Me.Button2.UseVisualStyleBackColor = False
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.Magenta
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button1.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.ForeColor = System.Drawing.Color.White
        Me.Button1.Location = New System.Drawing.Point(145, 27)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(140, 35)
        Me.Button1.TabIndex = 3374
        Me.Button1.Text = "Restore Database"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'btnWeb
        '
        Me.btnWeb.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnWeb.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnWeb.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnWeb.ForeColor = System.Drawing.Color.White
        Me.btnWeb.Location = New System.Drawing.Point(8, 27)
        Me.btnWeb.Name = "btnWeb"
        Me.btnWeb.Size = New System.Drawing.Size(131, 35)
        Me.btnWeb.TabIndex = 3373
        Me.btnWeb.Text = "Backup Database"
        Me.btnWeb.UseVisualStyleBackColor = False
        '
        'OpenFileDialog3
        '
        Me.OpenFileDialog3.FileName = "OpenFileDialog1"
        '
        'chkOffUpd
        '
        Me.chkOffUpd.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.chkOffUpd.BackColor = System.Drawing.Color.Green
        Me.chkOffUpd.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.chkOffUpd.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkOffUpd.ForeColor = System.Drawing.Color.White
        Me.chkOffUpd.Location = New System.Drawing.Point(744, 525)
        Me.chkOffUpd.Name = "chkOffUpd"
        Me.chkOffUpd.Size = New System.Drawing.Size(338, 35)
        Me.chkOffUpd.TabIndex = 3376
        Me.chkOffUpd.Text = "Check Update (Internet ရနေဖို့လိုအပ်ပါသည်)"
        Me.chkOffUpd.UseVisualStyleBackColor = False
        '
        'GroupBox5
        '
        Me.GroupBox5.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.GroupBox5.Controls.Add(Me.LinkLabel1)
        Me.GroupBox5.Controls.Add(Me.Label6)
        Me.GroupBox5.Controls.Add(Me.radSlipR)
        Me.GroupBox5.Controls.Add(Me.radSlipM)
        Me.GroupBox5.Controls.Add(Me.radSlipL)
        Me.GroupBox5.Controls.Add(Me.Label5)
        Me.GroupBox5.Controls.Add(Me.PicSlip)
        Me.GroupBox5.Location = New System.Drawing.Point(866, 293)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Size = New System.Drawing.Size(210, 180)
        Me.GroupBox5.TabIndex = 3396
        Me.GroupBox5.TabStop = False
        Me.GroupBox5.Text = "for 3in, 2in Slip"
        '
        'LinkLabel1
        '
        Me.LinkLabel1.AutoSize = True
        Me.LinkLabel1.Location = New System.Drawing.Point(123, 152)
        Me.LinkLabel1.Name = "LinkLabel1"
        Me.LinkLabel1.Size = New System.Drawing.Size(81, 21)
        Me.LinkLabel1.TabIndex = 3495
        Me.LinkLabel1.TabStop = True
        Me.LinkLabel1.Text = "Remove Logo"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label6.Location = New System.Drawing.Point(4, 138)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(111, 21)
        Me.Label6.TabIndex = 5
        Me.Label6.Text = "Logo Size 1 in x 1in."
        '
        'radSlipR
        '
        Me.radSlipR.AutoSize = True
        Me.radSlipR.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.radSlipR.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.radSlipR.Location = New System.Drawing.Point(119, 110)
        Me.radSlipR.Name = "radSlipR"
        Me.radSlipR.Size = New System.Drawing.Size(64, 30)
        Me.radSlipR.TabIndex = 4
        Me.radSlipR.Text = "Right"
        Me.radSlipR.UseVisualStyleBackColor = True
        '
        'radSlipM
        '
        Me.radSlipM.AutoSize = True
        Me.radSlipM.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.radSlipM.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.radSlipM.Location = New System.Drawing.Point(119, 75)
        Me.radSlipM.Name = "radSlipM"
        Me.radSlipM.Size = New System.Drawing.Size(72, 30)
        Me.radSlipM.TabIndex = 3
        Me.radSlipM.Text = "Middle"
        Me.radSlipM.UseVisualStyleBackColor = True
        '
        'radSlipL
        '
        Me.radSlipL.AutoSize = True
        Me.radSlipL.Checked = True
        Me.radSlipL.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.radSlipL.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.radSlipL.Location = New System.Drawing.Point(119, 41)
        Me.radSlipL.Name = "radSlipL"
        Me.radSlipL.Size = New System.Drawing.Size(53, 30)
        Me.radSlipL.TabIndex = 2
        Me.radSlipL.TabStop = True
        Me.radSlipL.Text = "Left"
        Me.radSlipL.UseVisualStyleBackColor = True
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label5.Location = New System.Drawing.Point(110, 16)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(99, 26)
        Me.Label5.TabIndex = 1
        Me.Label5.Text = "Logo Position"
        '
        'PicSlip
        '
        Me.PicSlip.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PicSlip.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PicSlip.Location = New System.Drawing.Point(8, 23)
        Me.PicSlip.Name = "PicSlip"
        Me.PicSlip.Size = New System.Drawing.Size(100, 100)
        Me.PicSlip.TabIndex = 0
        Me.PicSlip.TabStop = False
        '
        'OpenFileDialog4
        '
        Me.OpenFileDialog4.FileName = "OpenFileDialog1"
        '
        'Label8
        '
        Me.Label8.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label8.Location = New System.Drawing.Point(3, 293)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(257, 26)
        Me.Label8.TabIndex = 3492
        Me.Label8.Text = "ဘောက်ချာပိုင်းအချက်အလက်များထည့်ရန်"
        '
        'btnStore
        '
        Me.btnStore.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnStore.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.sale_staff_add
        Me.btnStore.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnStore.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnStore.Location = New System.Drawing.Point(266, 293)
        Me.btnStore.Name = "btnStore"
        Me.btnStore.Size = New System.Drawing.Size(30, 30)
        Me.btnStore.TabIndex = 3491
        Me.btnStore.TabStop = False
        '
        'Label11
        '
        Me.Label11.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label11.Location = New System.Drawing.Point(3, 331)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(217, 26)
        Me.Label11.TabIndex = 3494
        Me.Label11.Text = "Printer အချက်အလက်များထည့်ရန်"
        '
        'PictureBox1
        '
        Me.PictureBox1.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.PictureBox1.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.sale_staff_add
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PictureBox1.Location = New System.Drawing.Point(266, 331)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(30, 30)
        Me.PictureBox1.TabIndex = 3493
        Me.PictureBox1.TabStop = False
        '
        'Label3
        '
        Me.Label3.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(161, 445)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(97, 26)
        Me.Label3.TabIndex = 3495
        Me.Label3.Text = "Print Preview"
        '
        'PictureBox2
        '
        Me.PictureBox2.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.PictureBox2.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.Sale_Save
        Me.PictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PictureBox2.Location = New System.Drawing.Point(264, 443)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(30, 30)
        Me.PictureBox2.TabIndex = 3496
        Me.PictureBox2.TabStop = False
        '
        'UCSet_Printer
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.Controls.Add(Me.PictureBox2)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.btnStore)
        Me.Controls.Add(Me.GroupBox5)
        Me.Controls.Add(Me.chkOffUpd)
        Me.Controls.Add(Me.grpDatabase)
        Me.Controls.Add(Me.cboWeb)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.GroupBox4)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox1)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.Name = "UCSet_Printer"
        Me.Size = New System.Drawing.Size(1092, 612)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        CType(Me.PicA4, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox4.PerformLayout()
        CType(Me.PicA5, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpDatabase.ResumeLayout(False)
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox5.PerformLayout()
        CType(Me.PicSlip, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnStore, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents cboComBRate As ComboBox
    Friend WithEvents cboComPort As ComboBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents PicA4 As PictureBox
    Friend WithEvents OpenFileDialog1 As OpenFileDialog
    Friend WithEvents GroupBox4 As GroupBox
    Friend WithEvents PicA5 As PictureBox
    Friend WithEvents OpenFileDialog2 As OpenFileDialog
    Friend WithEvents cboWeb As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents grpDatabase As GroupBox
    Friend WithEvents Button1 As Button
    Friend WithEvents btnWeb As Button
    Friend WithEvents OpenFileDialog3 As OpenFileDialog
    Friend WithEvents SaveFileDialog1 As SaveFileDialog
    Friend WithEvents chkOffUpd As Button
    Friend WithEvents GroupBox5 As GroupBox
    Friend WithEvents Label6 As Label
    Friend WithEvents radSlipR As RadioButton
    Friend WithEvents radSlipM As RadioButton
    Friend WithEvents radSlipL As RadioButton
    Friend WithEvents Label5 As Label
    Friend WithEvents PicSlip As PictureBox
    Friend WithEvents OpenFileDialog4 As OpenFileDialog
    Friend WithEvents cbocPort As ComboBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents btnStore As PictureBox
    Friend WithEvents Label11 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Button3 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents LinkLabel1 As LinkLabel
    Friend WithEvents LinkLabel2 As LinkLabel
    Friend WithEvents LinkLabel3 As LinkLabel
    Friend WithEvents Label3 As Label
    Friend WithEvents PictureBox2 As PictureBox
End Class
