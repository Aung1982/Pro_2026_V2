<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmPurchaseSupplier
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmPurchaseSupplier))
        Me.txtCurStd = New System.Windows.Forms.TextBox()
        Me.txtAddress = New System.Windows.Forms.TextBox()
        Me.txtPhNo = New System.Windows.Forms.TextBox()
        Me.txtSCName = New System.Windows.Forms.TextBox()
        Me.lblCur = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtDisP = New System.Windows.Forms.TextBox()
        Me.lblDisc = New System.Windows.Forms.Label()
        Me.txtDiscount = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.lblSubTotal = New System.Windows.Forms.Label()
        Me.lbl_TotalRem = New System.Windows.Forms.Label()
        Me.lbl_Rem = New System.Windows.Forms.Label()
        Me.txtCash = New System.Windows.Forms.TextBox()
        Me.lbl_Cash = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.cboBankAcc = New System.Windows.Forms.ComboBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.chkPrint = New System.Windows.Forms.CheckBox()
        Me.chkPrvAmt = New System.Windows.Forms.CheckBox()
        Me.PicrEDate = New System.Windows.Forms.PictureBox()
        Me.txtSubTotal = New System.Windows.Forms.TextBox()
        Me.txtRemKs = New System.Windows.Forms.TextBox()
        Me.txtRemC = New System.Windows.Forms.TextBox()
        Me.txtTotal = New System.Windows.Forms.TextBox()
        Me.txtRemain = New System.Windows.Forms.TextBox()
        Me.txtTotalRemain = New System.Windows.Forms.TextBox()
        Me.txtFOC = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.Label4 = New System.Windows.Forms.Label()
        CType(Me.PicrEDate, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'txtCurStd
        '
        Me.txtCurStd.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCurStd.Location = New System.Drawing.Point(859, 386)
        Me.txtCurStd.Name = "txtCurStd"
        Me.txtCurStd.Size = New System.Drawing.Size(25, 28)
        Me.txtCurStd.TabIndex = 12
        Me.txtCurStd.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtCurStd.Visible = False
        '
        'txtAddress
        '
        Me.txtAddress.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAddress.Location = New System.Drawing.Point(859, 386)
        Me.txtAddress.Name = "txtAddress"
        Me.txtAddress.Size = New System.Drawing.Size(25, 28)
        Me.txtAddress.TabIndex = 3402
        Me.txtAddress.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtAddress.Visible = False
        '
        'txtPhNo
        '
        Me.txtPhNo.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPhNo.Location = New System.Drawing.Point(859, 386)
        Me.txtPhNo.Name = "txtPhNo"
        Me.txtPhNo.Size = New System.Drawing.Size(25, 28)
        Me.txtPhNo.TabIndex = 3401
        Me.txtPhNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtPhNo.Visible = False
        '
        'txtSCName
        '
        Me.txtSCName.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtSCName.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSCName.ForeColor = System.Drawing.Color.Black
        Me.txtSCName.Location = New System.Drawing.Point(145, 36)
        Me.txtSCName.Name = "txtSCName"
        Me.txtSCName.Size = New System.Drawing.Size(133, 26)
        Me.txtSCName.TabIndex = 3399
        Me.txtSCName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtSCName.Visible = False
        '
        'lblCur
        '
        Me.lblCur.AutoSize = True
        Me.lblCur.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.lblCur.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.lblCur.Location = New System.Drawing.Point(905, 236)
        Me.lblCur.Name = "lblCur"
        Me.lblCur.Size = New System.Drawing.Size(19, 26)
        Me.lblCur.TabIndex = 11
        Me.lblCur.Text = "$"
        Me.lblCur.Visible = False
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.Label12.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label12.Location = New System.Drawing.Point(762, 236)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(25, 26)
        Me.Label12.TabIndex = 10
        Me.Label12.Text = "ks"
        Me.Label12.Visible = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(145, Byte), Integer), CType(CType(145, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(138, 221)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(91, 26)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "ယခင်ကျန်ငွေ"
        '
        'txtDisP
        '
        Me.txtDisP.BackColor = System.Drawing.Color.White
        Me.txtDisP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDisP.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDisP.Location = New System.Drawing.Point(803, 340)
        Me.txtDisP.Name = "txtDisP"
        Me.txtDisP.Size = New System.Drawing.Size(62, 40)
        Me.txtDisP.TabIndex = 3152
        Me.txtDisP.Text = "0"
        Me.txtDisP.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtDisP.Visible = False
        '
        'lblDisc
        '
        Me.lblDisc.AutoSize = True
        Me.lblDisc.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.lblDisc.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.lblDisc.Location = New System.Drawing.Point(764, 46)
        Me.lblDisc.Name = "lblDisc"
        Me.lblDisc.Size = New System.Drawing.Size(64, 26)
        Me.lblDisc.TabIndex = 3150
        Me.lblDisc.Text = "လျော့ငွေ"
        Me.lblDisc.Visible = False
        '
        'txtDiscount
        '
        Me.txtDiscount.BackColor = System.Drawing.Color.White
        Me.txtDiscount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDiscount.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDiscount.Location = New System.Drawing.Point(764, 71)
        Me.txtDiscount.Name = "txtDiscount"
        Me.txtDiscount.Size = New System.Drawing.Size(140, 40)
        Me.txtDiscount.TabIndex = 3151
        Me.txtDiscount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtDiscount.Visible = False
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.Label9.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label9.Location = New System.Drawing.Point(871, 347)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(24, 26)
        Me.Label9.TabIndex = 3153
        Me.Label9.Text = "%"
        Me.Label9.Visible = False
        '
        'lblSubTotal
        '
        Me.lblSubTotal.AutoSize = True
        Me.lblSubTotal.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.lblSubTotal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.lblSubTotal.Location = New System.Drawing.Point(790, 115)
        Me.lblSubTotal.Name = "lblSubTotal"
        Me.lblSubTotal.Size = New System.Drawing.Size(64, 26)
        Me.lblSubTotal.TabIndex = 3148
        Me.lblSubTotal.Text = "စုစုပေါင်း"
        Me.lblSubTotal.Visible = False
        '
        'lbl_TotalRem
        '
        Me.lbl_TotalRem.AutoSize = True
        Me.lbl_TotalRem.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.lbl_TotalRem.ForeColor = System.Drawing.Color.Black
        Me.lbl_TotalRem.Location = New System.Drawing.Point(123, 277)
        Me.lbl_TotalRem.Name = "lbl_TotalRem"
        Me.lbl_TotalRem.Size = New System.Drawing.Size(109, 26)
        Me.lbl_TotalRem.TabIndex = 15
        Me.lbl_TotalRem.Text = "စုစုပေါင်းကျန်ငွေ"
        '
        'lbl_Rem
        '
        Me.lbl_Rem.AutoSize = True
        Me.lbl_Rem.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.lbl_Rem.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(145, Byte), Integer), CType(CType(145, Byte), Integer))
        Me.lbl_Rem.Location = New System.Drawing.Point(172, 171)
        Me.lbl_Rem.Name = "lbl_Rem"
        Me.lbl_Rem.Size = New System.Drawing.Size(57, 26)
        Me.lbl_Rem.TabIndex = 13
        Me.lbl_Rem.Text = "ကျန်ငွေ"
        '
        'txtCash
        '
        Me.txtCash.BackColor = System.Drawing.Color.White
        Me.txtCash.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCash.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCash.ForeColor = System.Drawing.Color.Black
        Me.txtCash.Location = New System.Drawing.Point(145, 97)
        Me.txtCash.Name = "txtCash"
        Me.txtCash.Size = New System.Drawing.Size(128, 33)
        Me.txtCash.TabIndex = 12
        Me.txtCash.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lbl_Cash
        '
        Me.lbl_Cash.AutoSize = True
        Me.lbl_Cash.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.lbl_Cash.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(145, Byte), Integer), CType(CType(145, Byte), Integer))
        Me.lbl_Cash.Location = New System.Drawing.Point(92, 100)
        Me.lbl_Cash.Name = "lbl_Cash"
        Me.lbl_Cash.Size = New System.Drawing.Size(48, 26)
        Me.lbl_Cash.TabIndex = 11
        Me.lbl_Cash.Text = "စရံငွေ"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.Label6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(145, Byte), Integer), CType(CType(145, Byte), Integer))
        Me.Label6.Location = New System.Drawing.Point(296, 36)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(72, 26)
        Me.Label6.TabIndex = 8
        Me.Label6.Text = "ကျသင့်ငွေ"
        '
        'cboBankAcc
        '
        Me.cboBankAcc.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboBankAcc.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboBankAcc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboBankAcc.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboBankAcc.ForeColor = System.Drawing.Color.Black
        Me.cboBankAcc.FormattingEnabled = True
        Me.cboBankAcc.Location = New System.Drawing.Point(384, 96)
        Me.cboBankAcc.Name = "cboBankAcc"
        Me.cboBankAcc.Size = New System.Drawing.Size(128, 34)
        Me.cboBankAcc.TabIndex = 1
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.Label7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(145, Byte), Integer), CType(CType(145, Byte), Integer))
        Me.Label7.Location = New System.Drawing.Point(310, 100)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(68, 26)
        Me.Label7.TabIndex = 3084
        Me.Label7.Text = "ငွေချေပုံစံ"
        '
        'chkPrint
        '
        Me.chkPrint.AutoSize = True
        Me.chkPrint.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.chkPrint.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.chkPrint.Location = New System.Drawing.Point(249, 350)
        Me.chkPrint.Name = "chkPrint"
        Me.chkPrint.Size = New System.Drawing.Size(15, 14)
        Me.chkPrint.TabIndex = 3405
        Me.chkPrint.UseVisualStyleBackColor = True
        '
        'chkPrvAmt
        '
        Me.chkPrvAmt.AutoSize = True
        Me.chkPrvAmt.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkPrvAmt.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.chkPrvAmt.Location = New System.Drawing.Point(826, 416)
        Me.chkPrvAmt.Name = "chkPrvAmt"
        Me.chkPrvAmt.Size = New System.Drawing.Size(266, 56)
        Me.chkPrvAmt.TabIndex = 3406
        Me.chkPrvAmt.Text = "ဘောင်ချာတွင် ယခင်ကျန်ငွေကို သင့်ငွေ" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "တွင်ပေါင်းထည့်မည်"
        Me.chkPrvAmt.UseVisualStyleBackColor = True
        Me.chkPrvAmt.Visible = False
        '
        'PicrEDate
        '
        Me.PicrEDate.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.sale_printer
        Me.PicrEDate.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PicrEDate.Location = New System.Drawing.Point(270, 341)
        Me.PicrEDate.Name = "PicrEDate"
        Me.PicrEDate.Size = New System.Drawing.Size(25, 25)
        Me.PicrEDate.TabIndex = 3441
        Me.PicrEDate.TabStop = False
        '
        'txtSubTotal
        '
        Me.txtSubTotal.BackColor = System.Drawing.Color.White
        Me.txtSubTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSubTotal.Enabled = False
        Me.txtSubTotal.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSubTotal.Location = New System.Drawing.Point(790, 140)
        Me.txtSubTotal.Name = "txtSubTotal"
        Me.txtSubTotal.Size = New System.Drawing.Size(155, 40)
        Me.txtSubTotal.TabIndex = 3449
        Me.txtSubTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtSubTotal.Visible = False
        '
        'txtRemKs
        '
        Me.txtRemKs.BackColor = System.Drawing.Color.White
        Me.txtRemKs.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtRemKs.Enabled = False
        Me.txtRemKs.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.txtRemKs.ForeColor = System.Drawing.Color.Black
        Me.txtRemKs.Location = New System.Drawing.Point(238, 221)
        Me.txtRemKs.Name = "txtRemKs"
        Me.txtRemKs.Size = New System.Drawing.Size(130, 26)
        Me.txtRemKs.TabIndex = 3450
        Me.txtRemKs.Text = "0"
        Me.txtRemKs.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtRemC
        '
        Me.txtRemC.BackColor = System.Drawing.Color.White
        Me.txtRemC.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRemC.Enabled = False
        Me.txtRemC.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRemC.Location = New System.Drawing.Point(790, 225)
        Me.txtRemC.Name = "txtRemC"
        Me.txtRemC.Size = New System.Drawing.Size(114, 40)
        Me.txtRemC.TabIndex = 3451
        Me.txtRemC.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtRemC.Visible = False
        '
        'txtTotal
        '
        Me.txtTotal.BackColor = System.Drawing.Color.White
        Me.txtTotal.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtTotal.Enabled = False
        Me.txtTotal.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTotal.ForeColor = System.Drawing.Color.Black
        Me.txtTotal.Location = New System.Drawing.Point(384, 36)
        Me.txtTotal.Name = "txtTotal"
        Me.txtTotal.Size = New System.Drawing.Size(128, 26)
        Me.txtTotal.TabIndex = 3452
        Me.txtTotal.Text = "0"
        Me.txtTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtRemain
        '
        Me.txtRemain.BackColor = System.Drawing.Color.White
        Me.txtRemain.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtRemain.Enabled = False
        Me.txtRemain.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRemain.ForeColor = System.Drawing.Color.Black
        Me.txtRemain.Location = New System.Drawing.Point(238, 171)
        Me.txtRemain.Name = "txtRemain"
        Me.txtRemain.Size = New System.Drawing.Size(130, 26)
        Me.txtRemain.TabIndex = 3453
        Me.txtRemain.Text = "0"
        Me.txtRemain.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtTotalRemain
        '
        Me.txtTotalRemain.BackColor = System.Drawing.Color.White
        Me.txtTotalRemain.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtTotalRemain.Enabled = False
        Me.txtTotalRemain.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTotalRemain.ForeColor = System.Drawing.Color.Black
        Me.txtTotalRemain.Location = New System.Drawing.Point(238, 277)
        Me.txtTotalRemain.Name = "txtTotalRemain"
        Me.txtTotalRemain.Size = New System.Drawing.Size(130, 26)
        Me.txtTotalRemain.TabIndex = 3454
        Me.txtTotalRemain.Text = "0"
        Me.txtTotalRemain.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtFOC
        '
        Me.txtFOC.BackColor = System.Drawing.Color.White
        Me.txtFOC.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtFOC.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtFOC.Location = New System.Drawing.Point(908, 71)
        Me.txtFOC.Name = "txtFOC"
        Me.txtFOC.Size = New System.Drawing.Size(140, 40)
        Me.txtFOC.TabIndex = 3455
        Me.txtFOC.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtFOC.Visible = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(910, 46)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(38, 26)
        Me.Label2.TabIndex = 3456
        Me.Label2.Text = "FOC"
        Me.Label2.Visible = False
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.Panel2.Controls.Add(Me.Button3)
        Me.Panel2.Controls.Add(Me.Button4)
        Me.Panel2.Location = New System.Drawing.Point(-1, 441)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(562, 72)
        Me.Panel2.TabIndex = 3566
        '
        'Button3
        '
        Me.Button3.BackColor = System.Drawing.Color.Transparent
        Me.Button3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button3.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.Button3.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button3.ForeColor = System.Drawing.Color.Black
        Me.Button3.Location = New System.Drawing.Point(46, 19)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(189, 40)
        Me.Button3.TabIndex = 8
        Me.Button3.Text = "Cancel"
        Me.Button3.UseVisualStyleBackColor = False
        '
        'Button4
        '
        Me.Button4.BackColor = System.Drawing.Color.Transparent
        Me.Button4.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.bg_btn_ok
        Me.Button4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button4.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.Button4.Location = New System.Drawing.Point(325, 19)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(189, 40)
        Me.Button4.TabIndex = 7
        Me.Button4.Text = "OK"
        Me.Button4.UseVisualStyleBackColor = False
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(145, Byte), Integer), CType(CType(145, Byte), Integer))
        Me.Label4.Location = New System.Drawing.Point(34, 36)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(106, 26)
        Me.Label4.TabIndex = 3567
        Me.Label4.Text = "Supplier အမည်"
        '
        'FrmPurchaseSupplier
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(559, 512)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.txtFOC)
        Me.Controls.Add(Me.txtTotalRemain)
        Me.Controls.Add(Me.txtRemain)
        Me.Controls.Add(Me.txtTotal)
        Me.Controls.Add(Me.txtRemC)
        Me.Controls.Add(Me.txtRemKs)
        Me.Controls.Add(Me.txtSubTotal)
        Me.Controls.Add(Me.txtAddress)
        Me.Controls.Add(Me.txtCurStd)
        Me.Controls.Add(Me.txtPhNo)
        Me.Controls.Add(Me.txtSCName)
        Me.Controls.Add(Me.PicrEDate)
        Me.Controls.Add(Me.cboBankAcc)
        Me.Controls.Add(Me.chkPrint)
        Me.Controls.Add(Me.lblCur)
        Me.Controls.Add(Me.txtCash)
        Me.Controls.Add(Me.Label12)
        Me.Controls.Add(Me.txtDisP)
        Me.Controls.Add(Me.txtDiscount)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.chkPrvAmt)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.lbl_TotalRem)
        Me.Controls.Add(Me.lbl_Rem)
        Me.Controls.Add(Me.lbl_Cash)
        Me.Controls.Add(Me.lblSubTotal)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.lblDisc)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.DoubleBuffered = True
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmPurchaseSupplier"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "အကြွေးဝယ်"
        CType(Me.PicrEDate, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label3 As Label
    Friend WithEvents lbl_TotalRem As Label
    Friend WithEvents lbl_Rem As Label
    Friend WithEvents txtCash As TextBox
    Friend WithEvents lbl_Cash As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents lblCur As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents txtCurStd As TextBox
    Friend WithEvents cboBankAcc As ComboBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txtSCName As TextBox
    Friend WithEvents txtDisP As TextBox
    Friend WithEvents lblDisc As Label
    Friend WithEvents txtDiscount As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents lblSubTotal As Label
    Friend WithEvents txtAddress As TextBox
    Friend WithEvents txtPhNo As TextBox
    Friend WithEvents chkPrint As CheckBox
    Friend WithEvents chkPrvAmt As CheckBox
    Friend WithEvents PicrEDate As PictureBox
    Friend WithEvents txtSubTotal As TextBox
    Friend WithEvents txtRemKs As TextBox
    Friend WithEvents txtRemC As TextBox
    Friend WithEvents txtTotal As TextBox
    Friend WithEvents txtRemain As TextBox
    Friend WithEvents txtTotalRemain As TextBox
    Friend WithEvents txtFOC As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Button3 As Button
    Friend WithEvents Button4 As Button
    Friend WithEvents Label4 As Label
End Class
