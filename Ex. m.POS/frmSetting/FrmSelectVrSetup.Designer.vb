<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmSelectVrSetup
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmSelectVrSetup))
        Me.Button1 = New System.Windows.Forms.Button()
        Me.CboPVrStyle = New System.Windows.Forms.ComboBox()
        Me.lblFonts = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.CboPVrSize = New System.Windows.Forms.ComboBox()
        Me.cboPrinterName = New System.Windows.Forms.ComboBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.chkPrinterMiddle = New System.Windows.Forms.CheckBox()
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
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.White
        Me.Button1.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.bg_btn_ok
        Me.Button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button1.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.ForeColor = System.Drawing.Color.White
        Me.Button1.Location = New System.Drawing.Point(462, 4)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(85, 40)
        Me.Button1.TabIndex = 3406
        Me.Button1.Text = "Fonts"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'CboPVrStyle
        '
        Me.CboPVrStyle.BackColor = System.Drawing.Color.White
        Me.CboPVrStyle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CboPVrStyle.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboPVrStyle.ForeColor = System.Drawing.Color.Black
        Me.CboPVrStyle.FormattingEnabled = True
        Me.CboPVrStyle.Items.AddRange(New Object() {"Normal", "Simple"})
        Me.CboPVrStyle.Location = New System.Drawing.Point(107, 94)
        Me.CboPVrStyle.Name = "CboPVrStyle"
        Me.CboPVrStyle.Size = New System.Drawing.Size(168, 34)
        Me.CboPVrStyle.TabIndex = 3396
        '
        'lblFonts
        '
        Me.lblFonts.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblFonts.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.lblFonts.Location = New System.Drawing.Point(107, 14)
        Me.lblFonts.Name = "lblFonts"
        Me.lblFonts.Size = New System.Drawing.Size(349, 26)
        Me.lblFonts.TabIndex = 3408
        Me.lblFonts.Text = "ဆိုင်အမည် ဆိုင်အမည် ဆိုင် "
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(5, 103)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(98, 26)
        Me.Label3.TabIndex = 3397
        Me.Label3.Text = "Voucher Style"
        '
        'CboPVrSize
        '
        Me.CboPVrSize.BackColor = System.Drawing.Color.White
        Me.CboPVrSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CboPVrSize.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboPVrSize.ForeColor = System.Drawing.Color.Black
        Me.CboPVrSize.FormattingEnabled = True
        Me.CboPVrSize.Items.AddRange(New Object() {"", "A4", "A5", "4 in Paper", "3 in Slip", "2 in Slip"})
        Me.CboPVrSize.Location = New System.Drawing.Point(390, 98)
        Me.CboPVrSize.Name = "CboPVrSize"
        Me.CboPVrSize.Size = New System.Drawing.Size(157, 34)
        Me.CboPVrSize.TabIndex = 3
        '
        'cboPrinterName
        '
        Me.cboPrinterName.BackColor = System.Drawing.Color.White
        Me.cboPrinterName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboPrinterName.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboPrinterName.ForeColor = System.Drawing.Color.Black
        Me.cboPrinterName.FormattingEnabled = True
        Me.cboPrinterName.Location = New System.Drawing.Point(107, 54)
        Me.cboPrinterName.Name = "cboPrinterName"
        Me.cboPrinterName.Size = New System.Drawing.Size(440, 34)
        Me.cboPrinterName.TabIndex = 1
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label10.Location = New System.Drawing.Point(5, 63)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(96, 26)
        Me.Label10.TabIndex = 32
        Me.Label10.Text = "Printer Name"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label14.Location = New System.Drawing.Point(290, 102)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(97, 26)
        Me.Label14.TabIndex = 34
        Me.Label14.Text = "Voucher Type"
        '
        'chkPrinterMiddle
        '
        Me.chkPrinterMiddle.AutoSize = True
        Me.chkPrinterMiddle.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkPrinterMiddle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.chkPrinterMiddle.Location = New System.Drawing.Point(30, 140)
        Me.chkPrinterMiddle.Name = "chkPrinterMiddle"
        Me.chkPrinterMiddle.Size = New System.Drawing.Size(180, 30)
        Me.chkPrinterMiddle.TabIndex = 48
        Me.chkPrinterMiddle.Text = "အလယ်ဆွဲ (eg. Cannon)"
        Me.chkPrinterMiddle.UseVisualStyleBackColor = True
        '
        'chkPrinterLeft
        '
        Me.chkPrinterLeft.AutoSize = True
        Me.chkPrinterLeft.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkPrinterLeft.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.chkPrinterLeft.Location = New System.Drawing.Point(30, 179)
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
        Me.chkA45Sign.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.chkA45Sign.Location = New System.Drawing.Point(30, 257)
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
        Me.chkA45Line.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.chkA45Line.Location = New System.Drawing.Point(30, 217)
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
        Me.Label9.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label9.Location = New System.Drawing.Point(72, 310)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(83, 26)
        Me.Label9.TabIndex = 3499
        Me.Label9.Text = "Left mergin"
        '
        'txtLMergin
        '
        Me.txtLMergin.BackColor = System.Drawing.Color.White
        Me.txtLMergin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtLMergin.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtLMergin.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.txtLMergin.Location = New System.Drawing.Point(30, 303)
        Me.txtLMergin.Name = "txtLMergin"
        Me.txtLMergin.Size = New System.Drawing.Size(40, 33)
        Me.txtLMergin.TabIndex = 3498
        '
        'ChkPrintPrv
        '
        Me.ChkPrintPrv.AutoSize = True
        Me.ChkPrintPrv.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ChkPrintPrv.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.ChkPrintPrv.Location = New System.Drawing.Point(293, 403)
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
        Me.ChkVrMyanmar.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.ChkVrMyanmar.Location = New System.Drawing.Point(293, 187)
        Me.ChkVrMyanmar.Name = "ChkVrMyanmar"
        Me.ChkVrMyanmar.Size = New System.Drawing.Size(211, 30)
        Me.ChkVrMyanmar.TabIndex = 51
        Me.ChkVrMyanmar.Text = "ဘောင်ချာကို မြန်မာဘာသာဖြင့်"
        Me.ChkVrMyanmar.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(76, 394)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(79, 26)
        Me.Label1.TabIndex = 52
        Me.Label1.Text = "Print Copy"
        '
        'txtCopy
        '
        Me.txtCopy.BackColor = System.Drawing.Color.White
        Me.txtCopy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCopy.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCopy.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.txtCopy.Location = New System.Drawing.Point(30, 387)
        Me.txtCopy.Name = "txtCopy"
        Me.txtCopy.Size = New System.Drawing.Size(41, 33)
        Me.txtCopy.TabIndex = 53
        Me.txtCopy.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'chkDisInVr
        '
        Me.chkDisInVr.AutoSize = True
        Me.chkDisInVr.CheckAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.chkDisInVr.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkDisInVr.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.chkDisInVr.Location = New System.Drawing.Point(293, 260)
        Me.chkDisInVr.Name = "chkDisInVr"
        Me.chkDisInVr.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.chkDisInVr.Size = New System.Drawing.Size(188, 30)
        Me.chkDisInVr.TabIndex = 3495
        Me.chkDisInVr.Text = "လျော့ငွေ တစ်ကွက်တိုးမည်"
        Me.chkDisInVr.UseVisualStyleBackColor = True
        '
        'chkSlip3InNo
        '
        Me.chkSlip3InNo.AutoSize = True
        Me.chkSlip3InNo.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkSlip3InNo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.chkSlip3InNo.Location = New System.Drawing.Point(293, 296)
        Me.chkSlip3InNo.Name = "chkSlip3InNo"
        Me.chkSlip3InNo.Size = New System.Drawing.Size(191, 30)
        Me.chkSlip3InNo.TabIndex = 3497
        Me.chkSlip3InNo.Text = "3 in တွင် နံပါတ်စဉ်တပ်မည်"
        Me.chkSlip3InNo.UseVisualStyleBackColor = True
        '
        'ChkVrInPoint
        '
        Me.ChkVrInPoint.AutoSize = True
        Me.ChkVrInPoint.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ChkVrInPoint.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.ChkVrInPoint.Location = New System.Drawing.Point(293, 223)
        Me.ChkVrInPoint.Name = "ChkVrInPoint"
        Me.ChkVrInPoint.Size = New System.Drawing.Size(164, 30)
        Me.ChkVrInPoint.TabIndex = 3498
        Me.ChkVrInPoint.Text = "ငွေဒသမကိုနှစ်လုံးထိပြ"
        Me.ChkVrInPoint.UseVisualStyleBackColor = True
        '
        'ChkVrInChange
        '
        Me.ChkVrInChange.AutoSize = True
        Me.ChkVrInChange.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ChkVrInChange.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.ChkVrInChange.Location = New System.Drawing.Point(293, 330)
        Me.ChkVrInChange.Name = "ChkVrInChange"
        Me.ChkVrInChange.Size = New System.Drawing.Size(182, 30)
        Me.ChkVrInChange.TabIndex = 3499
        Me.ChkVrInChange.Text = "ပေးငွေ၊ အမ်းငွေဖေါ်ပြမည်"
        Me.ChkVrInChange.UseVisualStyleBackColor = True
        '
        'ChkVrInUnitPrice
        '
        Me.ChkVrInUnitPrice.AutoSize = True
        Me.ChkVrInUnitPrice.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ChkVrInUnitPrice.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.ChkVrInUnitPrice.Location = New System.Drawing.Point(293, 366)
        Me.ChkVrInUnitPrice.Name = "ChkVrInUnitPrice"
        Me.ChkVrInUnitPrice.Size = New System.Drawing.Size(189, 30)
        Me.ChkVrInUnitPrice.TabIndex = 3500
        Me.ChkVrInUnitPrice.Text = "ဈေး (ကိုက် ဈေး) ဖြုတ်မည်"
        Me.ChkVrInUnitPrice.UseVisualStyleBackColor = True
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label15.Location = New System.Drawing.Point(288, 148)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(64, 26)
        Me.Label15.TabIndex = 3502
        Me.Label15.Text = "မှတ်ချက်"
        '
        'txtVSRmk
        '
        Me.txtVSRmk.BackColor = System.Drawing.Color.White
        Me.txtVSRmk.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtVSRmk.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtVSRmk.ForeColor = System.Drawing.Color.Black
        Me.txtVSRmk.Location = New System.Drawing.Point(390, 138)
        Me.txtVSRmk.Name = "txtVSRmk"
        Me.txtVSRmk.Size = New System.Drawing.Size(157, 33)
        Me.txtVSRmk.TabIndex = 3501
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(75, 350)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(94, 26)
        Me.Label2.TabIndex = 3501
        Me.Label2.Text = "Right mergin"
        '
        'txtRMergin
        '
        Me.txtRMergin.BackColor = System.Drawing.Color.White
        Me.txtRMergin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRMergin.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRMergin.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.txtRMergin.Location = New System.Drawing.Point(30, 348)
        Me.txtRMergin.Name = "txtRMergin"
        Me.txtRMergin.Size = New System.Drawing.Size(40, 33)
        Me.txtRMergin.TabIndex = 3500
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.Panel1.Controls.Add(Me.Button2)
        Me.Panel1.Controls.Add(Me.Button3)
        Me.Panel1.Location = New System.Drawing.Point(-1, 449)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(562, 72)
        Me.Panel1.TabIndex = 3503
        '
        'Button2
        '
        Me.Button2.BackColor = System.Drawing.Color.Transparent
        Me.Button2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button2.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.Button2.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button2.ForeColor = System.Drawing.Color.Black
        Me.Button2.Location = New System.Drawing.Point(46, 19)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(189, 40)
        Me.Button2.TabIndex = 8
        Me.Button2.Text = "Cancel"
        Me.Button2.UseVisualStyleBackColor = False
        '
        'Button3
        '
        Me.Button3.BackColor = System.Drawing.Color.Transparent
        Me.Button3.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.bg_btn_ok
        Me.Button3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button3.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.Button3.Location = New System.Drawing.Point(325, 19)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(189, 40)
        Me.Button3.TabIndex = 7
        Me.Button3.Text = "OK"
        Me.Button3.UseVisualStyleBackColor = False
        '
        'FrmSelectVrSetup
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(559, 520)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.chkA45Sign)
        Me.Controls.Add(Me.txtRMergin)
        Me.Controls.Add(Me.txtLMergin)
        Me.Controls.Add(Me.chkPrinterLeft)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.chkA45Line)
        Me.Controls.Add(Me.chkPrinterMiddle)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.lblFonts)
        Me.Controls.Add(Me.CboPVrStyle)
        Me.Controls.Add(Me.Label15)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txtVSRmk)
        Me.Controls.Add(Me.ChkVrInUnitPrice)
        Me.Controls.Add(Me.CboPVrSize)
        Me.Controls.Add(Me.Label14)
        Me.Controls.Add(Me.ChkVrInChange)
        Me.Controls.Add(Me.cboPrinterName)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.ChkVrInPoint)
        Me.Controls.Add(Me.chkSlip3InNo)
        Me.Controls.Add(Me.chkDisInVr)
        Me.Controls.Add(Me.txtCopy)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.ChkVrMyanmar)
        Me.Controls.Add(Me.ChkPrintPrv)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmSelectVrSetup"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Select Voucher Setting"
        Me.Panel1.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents CboPVrSize As ComboBox
    Friend WithEvents cboPrinterName As ComboBox
    Friend WithEvents Label10 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents chkPrinterMiddle As CheckBox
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
    Friend WithEvents Button1 As Button
    Friend WithEvents lblFonts As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Button2 As Button
    Friend WithEvents Button3 As Button
End Class
