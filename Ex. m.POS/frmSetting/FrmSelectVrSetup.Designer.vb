<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmSelectVrSetup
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmSelectVrSetup))
        Me.Button4 = New System.Windows.Forms.Button()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.cboFonts = New System.Windows.Forms.ComboBox()
        Me.lblFonts = New System.Windows.Forms.Label()
        Me.CboPVrStyle = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.CboPVrSize = New System.Windows.Forms.ComboBox()
        Me.cboPrinterName = New System.Windows.Forms.ComboBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.chkPrinterMiddle = New System.Windows.Forms.CheckBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.chkPrinterLeft = New System.Windows.Forms.CheckBox()
        Me.chkA45Sign = New System.Windows.Forms.CheckBox()
        Me.chkA45Line = New System.Windows.Forms.CheckBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txtLMergin = New System.Windows.Forms.TextBox()
        Me.ChkPrintPrv = New System.Windows.Forms.CheckBox()
        Me.ChkVrMyanmar = New System.Windows.Forms.CheckBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtCopy = New System.Windows.Forms.TextBox()
        Me.chkDisInVr = New System.Windows.Forms.CheckBox()
        Me.chkSlip3InNo = New System.Windows.Forms.CheckBox()
        Me.ChkVrInPoint = New System.Windows.Forms.CheckBox()
        Me.ChkVrInChange = New System.Windows.Forms.CheckBox()
        Me.ChkVrInUnitPrice = New System.Windows.Forms.CheckBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.txtVSRmk = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtRMergin = New System.Windows.Forms.TextBox()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.SuspendLayout()
        '
        'Button4
        '
        Me.Button4.BackColor = System.Drawing.Color.White
        Me.Button4.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.sale_credit_sale
        Me.Button4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button4.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button4.ForeColor = System.Drawing.Color.White
        Me.Button4.Location = New System.Drawing.Point(261, 696)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(99, 35)
        Me.Button4.TabIndex = 46
        Me.Button4.Text = "Save"
        Me.Button4.UseVisualStyleBackColor = False
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Button1)
        Me.GroupBox1.Controls.Add(Me.cboFonts)
        Me.GroupBox1.Controls.Add(Me.lblFonts)
        Me.GroupBox1.Controls.Add(Me.CboPVrStyle)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.CboPVrSize)
        Me.GroupBox1.Controls.Add(Me.cboPrinterName)
        Me.GroupBox1.Controls.Add(Me.Label10)
        Me.GroupBox1.Controls.Add(Me.Label14)
        Me.GroupBox1.Location = New System.Drawing.Point(7, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(353, 178)
        Me.GroupBox1.TabIndex = 47
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Printer and Voucher Setting For PC"
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(288, 139)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(59, 34)
        Me.Button1.TabIndex = 3406
        Me.Button1.Text = "Fonts"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'cboFonts
        '
        Me.cboFonts.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cboFonts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboFonts.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboFonts.FormattingEnabled = True
        Me.cboFonts.Location = New System.Drawing.Point(107, 139)
        Me.cboFonts.Name = "cboFonts"
        Me.cboFonts.Size = New System.Drawing.Size(80, 34)
        Me.cboFonts.TabIndex = 3404
        '
        'lblFonts
        '
        Me.lblFonts.AutoSize = True
        Me.lblFonts.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblFonts.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblFonts.Location = New System.Drawing.Point(6, 142)
        Me.lblFonts.Name = "lblFonts"
        Me.lblFonts.Size = New System.Drawing.Size(75, 26)
        Me.lblFonts.TabIndex = 3405
        Me.lblFonts.Text = "ဆိုင်အမည်"
        '
        'CboPVrStyle
        '
        Me.CboPVrStyle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CboPVrStyle.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboPVrStyle.FormattingEnabled = True
        Me.CboPVrStyle.Items.AddRange(New Object() {"Normal", "Simple"})
        Me.CboPVrStyle.Location = New System.Drawing.Point(107, 101)
        Me.CboPVrStyle.Name = "CboPVrStyle"
        Me.CboPVrStyle.Size = New System.Drawing.Size(240, 34)
        Me.CboPVrStyle.TabIndex = 3396
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(6, 105)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(98, 26)
        Me.Label3.TabIndex = 3397
        Me.Label3.Text = "Voucher Style"
        '
        'CboPVrSize
        '
        Me.CboPVrSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CboPVrSize.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboPVrSize.FormattingEnabled = True
        Me.CboPVrSize.Items.AddRange(New Object() {"", "A4", "A5", "4 in Paper", "3 in Slip", "2 in Slip"})
        Me.CboPVrSize.Location = New System.Drawing.Point(107, 63)
        Me.CboPVrSize.Name = "CboPVrSize"
        Me.CboPVrSize.Size = New System.Drawing.Size(240, 34)
        Me.CboPVrSize.TabIndex = 3
        '
        'cboPrinterName
        '
        Me.cboPrinterName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboPrinterName.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboPrinterName.FormattingEnabled = True
        Me.cboPrinterName.Location = New System.Drawing.Point(107, 25)
        Me.cboPrinterName.Name = "cboPrinterName"
        Me.cboPrinterName.Size = New System.Drawing.Size(240, 34)
        Me.cboPrinterName.TabIndex = 1
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label10.Location = New System.Drawing.Point(6, 29)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(96, 26)
        Me.Label10.TabIndex = 32
        Me.Label10.Text = "Printer Name"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label14.Location = New System.Drawing.Point(6, 70)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(97, 26)
        Me.Label14.TabIndex = 34
        Me.Label14.Text = "Voucher Type"
        '
        'chkPrinterMiddle
        '
        Me.chkPrinterMiddle.AutoSize = True
        Me.chkPrinterMiddle.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkPrinterMiddle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.chkPrinterMiddle.Location = New System.Drawing.Point(7, 22)
        Me.chkPrinterMiddle.Name = "chkPrinterMiddle"
        Me.chkPrinterMiddle.Size = New System.Drawing.Size(180, 30)
        Me.chkPrinterMiddle.TabIndex = 48
        Me.chkPrinterMiddle.Text = "အလယ်ဆွဲ (eg. Cannon)"
        Me.chkPrinterMiddle.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.chkPrinterLeft)
        Me.GroupBox2.Controls.Add(Me.chkPrinterMiddle)
        Me.GroupBox2.Controls.Add(Me.chkA45Sign)
        Me.GroupBox2.Controls.Add(Me.chkA45Line)
        Me.GroupBox2.Location = New System.Drawing.Point(7, 193)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(198, 164)
        Me.GroupBox2.TabIndex = 49
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "For Vr. A5"
        '
        'chkPrinterLeft
        '
        Me.chkPrinterLeft.AutoSize = True
        Me.chkPrinterLeft.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkPrinterLeft.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.chkPrinterLeft.Location = New System.Drawing.Point(7, 57)
        Me.chkPrinterLeft.Name = "chkPrinterLeft"
        Me.chkPrinterLeft.Size = New System.Drawing.Size(151, 30)
        Me.chkPrinterLeft.TabIndex = 49
        Me.chkPrinterLeft.Text = "ဘေးဆွဲ (eg. Epson)"
        Me.chkPrinterLeft.UseVisualStyleBackColor = True
        '
        'chkA45Sign
        '
        Me.chkA45Sign.AutoSize = True
        Me.chkA45Sign.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkA45Sign.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.chkA45Sign.Location = New System.Drawing.Point(7, 128)
        Me.chkA45Sign.Name = "chkA45Sign"
        Me.chkA45Sign.Size = New System.Drawing.Size(140, 30)
        Me.chkA45Sign.TabIndex = 3492
        Me.chkA45Sign.Text = "လက်မှတ်မထည့်ပါ"
        Me.chkA45Sign.UseVisualStyleBackColor = True
        '
        'chkA45Line
        '
        Me.chkA45Line.AutoSize = True
        Me.chkA45Line.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkA45Line.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.chkA45Line.Location = New System.Drawing.Point(7, 93)
        Me.chkA45Line.Name = "chkA45Line"
        Me.chkA45Line.Size = New System.Drawing.Size(155, 30)
        Me.chkA45Line.TabIndex = 3491
        Me.chkA45Line.Text = "မျဉ်းကြောင်းမထည့်ပါ"
        Me.chkA45Line.UseVisualStyleBackColor = True
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label9.Location = New System.Drawing.Point(6, 38)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(83, 26)
        Me.Label9.TabIndex = 3499
        Me.Label9.Text = "Left mergin"
        '
        'txtLMergin
        '
        Me.txtLMergin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtLMergin.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtLMergin.ForeColor = System.Drawing.Color.Black
        Me.txtLMergin.Location = New System.Drawing.Point(103, 35)
        Me.txtLMergin.Name = "txtLMergin"
        Me.txtLMergin.Size = New System.Drawing.Size(40, 33)
        Me.txtLMergin.TabIndex = 3498
        '
        'ChkPrintPrv
        '
        Me.ChkPrintPrv.AutoSize = True
        Me.ChkPrintPrv.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ChkPrintPrv.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.ChkPrintPrv.Location = New System.Drawing.Point(12, 590)
        Me.ChkPrintPrv.Name = "ChkPrintPrv"
        Me.ChkPrintPrv.Size = New System.Drawing.Size(116, 30)
        Me.ChkPrintPrv.TabIndex = 50
        Me.ChkPrintPrv.Text = "Print Preview"
        Me.ChkPrintPrv.UseVisualStyleBackColor = True
        '
        'ChkVrMyanmar
        '
        Me.ChkVrMyanmar.AutoSize = True
        Me.ChkVrMyanmar.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ChkVrMyanmar.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.ChkVrMyanmar.Location = New System.Drawing.Point(12, 362)
        Me.ChkVrMyanmar.Name = "ChkVrMyanmar"
        Me.ChkVrMyanmar.Size = New System.Drawing.Size(219, 30)
        Me.ChkVrMyanmar.TabIndex = 51
        Me.ChkVrMyanmar.Text = "ဘောက်ချာတွင် မြန်မာလိုပေါ်ရန်"
        Me.ChkVrMyanmar.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(222, 593)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(79, 26)
        Me.Label1.TabIndex = 52
        Me.Label1.Text = "Print Copy"
        '
        'txtCopy
        '
        Me.txtCopy.BackColor = System.Drawing.Color.White
        Me.txtCopy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCopy.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCopy.Location = New System.Drawing.Point(311, 590)
        Me.txtCopy.Name = "txtCopy"
        Me.txtCopy.Size = New System.Drawing.Size(43, 33)
        Me.txtCopy.TabIndex = 53
        Me.txtCopy.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'chkDisInVr
        '
        Me.chkDisInVr.AutoSize = True
        Me.chkDisInVr.CheckAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.chkDisInVr.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkDisInVr.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.chkDisInVr.Location = New System.Drawing.Point(12, 438)
        Me.chkDisInVr.Name = "chkDisInVr"
        Me.chkDisInVr.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.chkDisInVr.Size = New System.Drawing.Size(215, 30)
        Me.chkDisInVr.TabIndex = 3495
        Me.chkDisInVr.Text = "A4,A5 တွင် လျော့ငွေ ထည့်မည်။"
        Me.chkDisInVr.UseVisualStyleBackColor = True
        '
        'chkSlip3InNo
        '
        Me.chkSlip3InNo.AutoSize = True
        Me.chkSlip3InNo.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkSlip3InNo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.chkSlip3InNo.Location = New System.Drawing.Point(12, 514)
        Me.chkSlip3InNo.Name = "chkSlip3InNo"
        Me.chkSlip3InNo.Size = New System.Drawing.Size(227, 30)
        Me.chkSlip3InNo.TabIndex = 3497
        Me.chkSlip3InNo.Text = "3in Slip တွင် နံပါတ်စဉ်ထည့်မည်။"
        Me.chkSlip3InNo.UseVisualStyleBackColor = True
        '
        'ChkVrInPoint
        '
        Me.ChkVrInPoint.AutoSize = True
        Me.ChkVrInPoint.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ChkVrInPoint.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.ChkVrInPoint.Location = New System.Drawing.Point(12, 400)
        Me.ChkVrInPoint.Name = "ChkVrInPoint"
        Me.ChkVrInPoint.Size = New System.Drawing.Size(247, 30)
        Me.ChkVrInPoint.TabIndex = 3498
        Me.ChkVrInPoint.Text = "ငွေများကို ဒသမနှစ်လုံးထိ ဖေါ်ပြမည်။"
        Me.ChkVrInPoint.UseVisualStyleBackColor = True
        '
        'ChkVrInChange
        '
        Me.ChkVrInChange.AutoSize = True
        Me.ChkVrInChange.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ChkVrInChange.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.ChkVrInChange.Location = New System.Drawing.Point(12, 552)
        Me.ChkVrInChange.Name = "ChkVrInChange"
        Me.ChkVrInChange.Size = New System.Drawing.Size(297, 30)
        Me.ChkVrInChange.TabIndex = 3499
        Me.ChkVrInChange.Text = "ဘောက်ချာတွင် ပေးငွေနှင့် အမ်းငွေဖေါ်ပြမည်။"
        Me.ChkVrInChange.UseVisualStyleBackColor = True
        '
        'ChkVrInUnitPrice
        '
        Me.ChkVrInUnitPrice.AutoSize = True
        Me.ChkVrInUnitPrice.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ChkVrInUnitPrice.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.ChkVrInUnitPrice.Location = New System.Drawing.Point(12, 476)
        Me.ChkVrInUnitPrice.Name = "ChkVrInUnitPrice"
        Me.ChkVrInUnitPrice.Size = New System.Drawing.Size(289, 30)
        Me.ChkVrInUnitPrice.TabIndex = 3500
        Me.ChkVrInUnitPrice.Text = "ဘောက်ချာတွင် ဈေး (ကိုက် ဈေး) ဖြုတ်မည်။"
        Me.ChkVrInUnitPrice.UseVisualStyleBackColor = True
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label15.Location = New System.Drawing.Point(7, 621)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(133, 26)
        Me.Label15.TabIndex = 3502
        Me.Label15.Text = "ဘောက်ချာ မှတ်ချက်"
        '
        'txtVSRmk
        '
        Me.txtVSRmk.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtVSRmk.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtVSRmk.ForeColor = System.Drawing.Color.Black
        Me.txtVSRmk.Location = New System.Drawing.Point(7, 650)
        Me.txtVSRmk.Multiline = True
        Me.txtVSRmk.Name = "txtVSRmk"
        Me.txtVSRmk.Size = New System.Drawing.Size(353, 45)
        Me.txtVSRmk.TabIndex = 3501
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(6, 80)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(94, 26)
        Me.Label2.TabIndex = 3501
        Me.Label2.Text = "Right mergin"
        '
        'txtRMergin
        '
        Me.txtRMergin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRMergin.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRMergin.ForeColor = System.Drawing.Color.Black
        Me.txtRMergin.Location = New System.Drawing.Point(103, 77)
        Me.txtRMergin.Name = "txtRMergin"
        Me.txtRMergin.Size = New System.Drawing.Size(40, 33)
        Me.txtRMergin.TabIndex = 3500
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.Label2)
        Me.GroupBox3.Controls.Add(Me.txtLMergin)
        Me.GroupBox3.Controls.Add(Me.Label9)
        Me.GroupBox3.Controls.Add(Me.txtRMergin)
        Me.GroupBox3.Location = New System.Drawing.Point(211, 192)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(149, 164)
        Me.GroupBox3.TabIndex = 3493
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "For Vr. A5 / A5"
        '
        'FrmSelectVrSetup
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(367, 732)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.Label15)
        Me.Controls.Add(Me.txtVSRmk)
        Me.Controls.Add(Me.ChkVrInUnitPrice)
        Me.Controls.Add(Me.ChkVrInChange)
        Me.Controls.Add(Me.ChkVrInPoint)
        Me.Controls.Add(Me.chkSlip3InNo)
        Me.Controls.Add(Me.chkDisInVr)
        Me.Controls.Add(Me.txtCopy)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.ChkVrMyanmar)
        Me.Controls.Add(Me.ChkPrintPrv)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.Button4)
        Me.Controls.Add(Me.GroupBox1)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmSelectVrSetup"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Select Voucher Setting"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Button4 As Button
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents CboPVrSize As ComboBox
    Friend WithEvents cboPrinterName As ComboBox
    Friend WithEvents Label10 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents chkPrinterMiddle As CheckBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents chkPrinterLeft As CheckBox
    Friend WithEvents ChkPrintPrv As CheckBox
    Friend WithEvents ChkVrMyanmar As CheckBox
    Friend WithEvents Label1 As Label
    Friend WithEvents txtCopy As TextBox
    Friend WithEvents CboPVrStyle As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents chkDisInVr As CheckBox
    Friend WithEvents chkA45Sign As CheckBox
    Friend WithEvents chkA45Line As CheckBox
    Friend WithEvents Label9 As Label
    Friend WithEvents txtLMergin As TextBox
    Friend WithEvents chkSlip3InNo As CheckBox
    Friend WithEvents ChkVrInPoint As CheckBox
    Friend WithEvents ChkVrInChange As CheckBox
    Friend WithEvents ChkVrInUnitPrice As CheckBox
    Friend WithEvents Label15 As Label
    Friend WithEvents txtVSRmk As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtRMergin As TextBox
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents cboFonts As ComboBox
    Friend WithEvents lblFonts As Label
    Friend WithEvents Button1 As Button
End Class
