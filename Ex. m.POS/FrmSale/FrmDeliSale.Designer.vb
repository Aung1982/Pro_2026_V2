<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmDeliSale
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmDeliSale))
        Me.txtPrvAmtOrg = New System.Windows.Forms.TextBox()
        Me.PicPrinter = New System.Windows.Forms.PictureBox()
        Me.chkPrint = New System.Windows.Forms.CheckBox()
        Me.btnCash = New System.Windows.Forms.Button()
        Me.chkPickDeli = New System.Windows.Forms.CheckBox()
        Me.lblDeliRemark = New System.Windows.Forms.Label()
        Me.txtDeliRemark = New System.Windows.Forms.TextBox()
        Me.lblDeliCashType = New System.Windows.Forms.Label()
        Me.cboDeliCashType = New System.Windows.Forms.ComboBox()
        Me.lblDeliMen = New System.Windows.Forms.Label()
        Me.cboDeliMen = New System.Windows.Forms.ComboBox()
        Me.lblDeli = New System.Windows.Forms.Label()
        Me.cboDeli = New System.Windows.Forms.ComboBox()
        Me.lblTotalRemain = New System.Windows.Forms.Label()
        Me.txtTotalRemain = New System.Windows.Forms.TextBox()
        Me.txtAllTotal = New System.Windows.Forms.TextBox()
        Me.lblAllTotal = New System.Windows.Forms.Label()
        Me.txtPrvAmt = New System.Windows.Forms.TextBox()
        Me.lblPrvAmt = New System.Windows.Forms.Label()
        Me.lblSubTotal = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtAddress = New System.Windows.Forms.TextBox()
        Me.txtPhNo = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.lblRemain = New System.Windows.Forms.Label()
        Me.txtRemain = New System.Windows.Forms.TextBox()
        Me.lblCash = New System.Windows.Forms.Label()
        Me.lblBankName = New System.Windows.Forms.Label()
        Me.cboBankName = New System.Windows.Forms.ComboBox()
        Me.txtDisP = New System.Windows.Forms.TextBox()
        Me.txtTotal = New System.Windows.Forms.TextBox()
        Me.txtLimit = New System.Windows.Forms.TextBox()
        Me.txtDiscount = New System.Windows.Forms.TextBox()
        Me.txtCash = New System.Windows.Forms.TextBox()
        Me.txtSCName = New System.Windows.Forms.TextBox()
        Me.lblTotal = New System.Windows.Forms.Label()
        Me.PnlDueDate = New System.Windows.Forms.Panel()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.chkDueDate = New System.Windows.Forms.CheckBox()
        Me.txtYear = New System.Windows.Forms.TextBox()
        Me.txtMonth = New System.Windows.Forms.TextBox()
        Me.txtDay = New System.Windows.Forms.TextBox()
        Me.txtVNo = New System.Windows.Forms.TextBox()
        Me.lblTax = New System.Windows.Forms.Label()
        Me.txtTax = New System.Windows.Forms.TextBox()
        Me.chkPrvAmt = New System.Windows.Forms.CheckBox()
        Me.txtFoc = New System.Windows.Forms.TextBox()
        CType(Me.PicPrinter, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PnlDueDate.SuspendLayout()
        Me.SuspendLayout()
        '
        'txtPrvAmtOrg
        '
        Me.txtPrvAmtOrg.BackColor = System.Drawing.Color.White
        Me.txtPrvAmtOrg.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPrvAmtOrg.Enabled = False
        Me.txtPrvAmtOrg.Font = New System.Drawing.Font("Pyidaungsu", 14.25!)
        Me.txtPrvAmtOrg.Location = New System.Drawing.Point(17, 27)
        Me.txtPrvAmtOrg.Name = "txtPrvAmtOrg"
        Me.txtPrvAmtOrg.Size = New System.Drawing.Size(21, 40)
        Me.txtPrvAmtOrg.TabIndex = 3540
        Me.txtPrvAmtOrg.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtPrvAmtOrg.Visible = False
        '
        'PicPrinter
        '
        Me.PicPrinter.BackgroundImage = Global.Ex.m.POS.My.Resources.Resources.printer
        Me.PicPrinter.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PicPrinter.Location = New System.Drawing.Point(169, 706)
        Me.PicPrinter.Name = "PicPrinter"
        Me.PicPrinter.Size = New System.Drawing.Size(32, 32)
        Me.PicPrinter.TabIndex = 3515
        Me.PicPrinter.TabStop = False
        '
        'chkPrint
        '
        Me.chkPrint.AutoSize = True
        Me.chkPrint.Font = New System.Drawing.Font("Pyidaungsu", 14.25!)
        Me.chkPrint.Location = New System.Drawing.Point(150, 715)
        Me.chkPrint.Name = "chkPrint"
        Me.chkPrint.Size = New System.Drawing.Size(15, 14)
        Me.chkPrint.TabIndex = 3508
        Me.chkPrint.UseVisualStyleBackColor = True
        '
        'btnCash
        '
        Me.btnCash.BackColor = System.Drawing.Color.White
        Me.btnCash.BackgroundImage = Global.Ex.m.POS.My.Resources.Resources.sale_credit_sale
        Me.btnCash.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnCash.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCash.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCash.ForeColor = System.Drawing.Color.White
        Me.btnCash.Location = New System.Drawing.Point(218, 705)
        Me.btnCash.Name = "btnCash"
        Me.btnCash.Size = New System.Drawing.Size(121, 35)
        Me.btnCash.TabIndex = 3509
        Me.btnCash.Text = "ငွေရှင်းမည်"
        Me.btnCash.UseVisualStyleBackColor = False
        '
        'chkPickDeli
        '
        Me.chkPickDeli.AutoSize = True
        Me.chkPickDeli.Location = New System.Drawing.Point(140, 520)
        Me.chkPickDeli.Name = "chkPickDeli"
        Me.chkPickDeli.Size = New System.Drawing.Size(72, 25)
        Me.chkPickDeli.TabIndex = 3539
        Me.chkPickDeli.Text = "Pick Deli"
        Me.chkPickDeli.UseVisualStyleBackColor = True
        '
        'lblDeliRemark
        '
        Me.lblDeliRemark.AutoSize = True
        Me.lblDeliRemark.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDeliRemark.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblDeliRemark.Location = New System.Drawing.Point(26, 602)
        Me.lblDeliRemark.Name = "lblDeliRemark"
        Me.lblDeliRemark.Size = New System.Drawing.Size(92, 26)
        Me.lblDeliRemark.TabIndex = 3538
        Me.lblDeliRemark.Text = "Deli မှတ်ချက်"
        '
        'txtDeliRemark
        '
        Me.txtDeliRemark.BackColor = System.Drawing.Color.White
        Me.txtDeliRemark.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDeliRemark.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDeliRemark.Location = New System.Drawing.Point(137, 593)
        Me.txtDeliRemark.Multiline = True
        Me.txtDeliRemark.Name = "txtDeliRemark"
        Me.txtDeliRemark.Size = New System.Drawing.Size(202, 61)
        Me.txtDeliRemark.TabIndex = 3537
        '
        'lblDeliCashType
        '
        Me.lblDeliCashType.AutoSize = True
        Me.lblDeliCashType.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDeliCashType.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblDeliCashType.Location = New System.Drawing.Point(26, 558)
        Me.lblDeliCashType.Name = "lblDeliCashType"
        Me.lblDeliCashType.Size = New System.Drawing.Size(89, 26)
        Me.lblDeliCashType.TabIndex = 3536
        Me.lblDeliCashType.Text = "ငွေကြေးစနစ်"
        '
        'cboDeliCashType
        '
        Me.cboDeliCashType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboDeliCashType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboDeliCashType.BackColor = System.Drawing.Color.White
        Me.cboDeliCashType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboDeliCashType.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboDeliCashType.ForeColor = System.Drawing.Color.Black
        Me.cboDeliCashType.FormattingEnabled = True
        Me.cboDeliCashType.Items.AddRange(New Object() {"", "COD (Cash On Delivery)"})
        Me.cboDeliCashType.Location = New System.Drawing.Point(137, 549)
        Me.cboDeliCashType.Name = "cboDeliCashType"
        Me.cboDeliCashType.Size = New System.Drawing.Size(202, 41)
        Me.cboDeliCashType.TabIndex = 3535
        '
        'lblDeliMen
        '
        Me.lblDeliMen.AutoSize = True
        Me.lblDeliMen.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDeliMen.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblDeliMen.Location = New System.Drawing.Point(26, 484)
        Me.lblDeliMen.Name = "lblDeliMen"
        Me.lblDeliMen.Size = New System.Drawing.Size(92, 26)
        Me.lblDeliMen.TabIndex = 3534
        Me.lblDeliMen.Text = "Delivery Men"
        '
        'cboDeliMen
        '
        Me.cboDeliMen.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboDeliMen.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboDeliMen.BackColor = System.Drawing.Color.White
        Me.cboDeliMen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboDeliMen.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboDeliMen.ForeColor = System.Drawing.Color.Black
        Me.cboDeliMen.FormattingEnabled = True
        Me.cboDeliMen.Location = New System.Drawing.Point(137, 475)
        Me.cboDeliMen.Name = "cboDeliMen"
        Me.cboDeliMen.Size = New System.Drawing.Size(202, 41)
        Me.cboDeliMen.TabIndex = 3533
        '
        'lblDeli
        '
        Me.lblDeli.AutoSize = True
        Me.lblDeli.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblDeli.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDeli.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblDeli.Location = New System.Drawing.Point(26, 441)
        Me.lblDeli.Name = "lblDeli"
        Me.lblDeli.Size = New System.Drawing.Size(77, 26)
        Me.lblDeli.TabIndex = 3532
        Me.lblDeli.Text = "Deli Name"
        '
        'cboDeli
        '
        Me.cboDeli.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboDeli.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboDeli.BackColor = System.Drawing.Color.White
        Me.cboDeli.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboDeli.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboDeli.ForeColor = System.Drawing.Color.Black
        Me.cboDeli.FormattingEnabled = True
        Me.cboDeli.Location = New System.Drawing.Point(137, 432)
        Me.cboDeli.Name = "cboDeli"
        Me.cboDeli.Size = New System.Drawing.Size(202, 41)
        Me.cboDeli.TabIndex = 3531
        '
        'lblTotalRemain
        '
        Me.lblTotalRemain.AutoSize = True
        Me.lblTotalRemain.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalRemain.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblTotalRemain.Location = New System.Drawing.Point(26, 399)
        Me.lblTotalRemain.Name = "lblTotalRemain"
        Me.lblTotalRemain.Size = New System.Drawing.Size(109, 26)
        Me.lblTotalRemain.TabIndex = 3530
        Me.lblTotalRemain.Text = "ကျန်ငွေစုစုပေါင်း"
        '
        'txtTotalRemain
        '
        Me.txtTotalRemain.BackColor = System.Drawing.Color.White
        Me.txtTotalRemain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtTotalRemain.Enabled = False
        Me.txtTotalRemain.Font = New System.Drawing.Font("Pyidaungsu", 14.25!)
        Me.txtTotalRemain.Location = New System.Drawing.Point(137, 390)
        Me.txtTotalRemain.Name = "txtTotalRemain"
        Me.txtTotalRemain.Size = New System.Drawing.Size(202, 40)
        Me.txtTotalRemain.TabIndex = 3529
        Me.txtTotalRemain.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtAllTotal
        '
        Me.txtAllTotal.BackColor = System.Drawing.Color.White
        Me.txtAllTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAllTotal.Enabled = False
        Me.txtAllTotal.Font = New System.Drawing.Font("Pyidaungsu", 14.25!)
        Me.txtAllTotal.Location = New System.Drawing.Point(137, 225)
        Me.txtAllTotal.Name = "txtAllTotal"
        Me.txtAllTotal.Size = New System.Drawing.Size(202, 40)
        Me.txtAllTotal.TabIndex = 3528
        Me.txtAllTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblAllTotal
        '
        Me.lblAllTotal.AutoSize = True
        Me.lblAllTotal.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAllTotal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblAllTotal.Location = New System.Drawing.Point(26, 234)
        Me.lblAllTotal.Name = "lblAllTotal"
        Me.lblAllTotal.Size = New System.Drawing.Size(106, 26)
        Me.lblAllTotal.TabIndex = 3527
        Me.lblAllTotal.Text = "ကျသင့်ငွေပေါင်း"
        '
        'txtPrvAmt
        '
        Me.txtPrvAmt.BackColor = System.Drawing.Color.White
        Me.txtPrvAmt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPrvAmt.Enabled = False
        Me.txtPrvAmt.Font = New System.Drawing.Font("Pyidaungsu", 14.25!)
        Me.txtPrvAmt.Location = New System.Drawing.Point(137, 184)
        Me.txtPrvAmt.Name = "txtPrvAmt"
        Me.txtPrvAmt.Size = New System.Drawing.Size(202, 40)
        Me.txtPrvAmt.TabIndex = 3526
        Me.txtPrvAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblPrvAmt
        '
        Me.lblPrvAmt.AutoSize = True
        Me.lblPrvAmt.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPrvAmt.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblPrvAmt.Location = New System.Drawing.Point(26, 193)
        Me.lblPrvAmt.Name = "lblPrvAmt"
        Me.lblPrvAmt.Size = New System.Drawing.Size(91, 26)
        Me.lblPrvAmt.TabIndex = 3525
        Me.lblPrvAmt.Text = "ယခင်ကျန်ငွေ"
        '
        'lblSubTotal
        '
        Me.lblSubTotal.AutoSize = True
        Me.lblSubTotal.Location = New System.Drawing.Point(511, 363)
        Me.lblSubTotal.Name = "lblSubTotal"
        Me.lblSubTotal.Size = New System.Drawing.Size(16, 21)
        Me.lblSubTotal.TabIndex = 3524
        Me.lblSubTotal.Text = "0"
        Me.lblSubTotal.Visible = False
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label7.Location = New System.Drawing.Point(26, 65)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(103, 26)
        Me.Label7.TabIndex = 3523
        Me.Label7.Text = "လျှော့ငွေ / FOC"
        '
        'txtAddress
        '
        Me.txtAddress.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAddress.Location = New System.Drawing.Point(490, 302)
        Me.txtAddress.Name = "txtAddress"
        Me.txtAddress.Size = New System.Drawing.Size(25, 28)
        Me.txtAddress.TabIndex = 3522
        Me.txtAddress.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtAddress.Visible = False
        '
        'txtPhNo
        '
        Me.txtPhNo.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPhNo.Location = New System.Drawing.Point(490, 268)
        Me.txtPhNo.Name = "txtPhNo"
        Me.txtPhNo.Size = New System.Drawing.Size(25, 28)
        Me.txtPhNo.TabIndex = 3521
        Me.txtPhNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtPhNo.Visible = False
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label6.Location = New System.Drawing.Point(283, 27)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(63, 26)
        Me.Label6.TabIndex = 3520
        Me.Label6.Text = "CANCEL"
        '
        'lblRemain
        '
        Me.lblRemain.AutoSize = True
        Me.lblRemain.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRemain.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblRemain.Location = New System.Drawing.Point(26, 358)
        Me.lblRemain.Name = "lblRemain"
        Me.lblRemain.Size = New System.Drawing.Size(82, 26)
        Me.lblRemain.TabIndex = 3519
        Me.lblRemain.Text = "ယခုကျန်ငွေ"
        '
        'txtRemain
        '
        Me.txtRemain.BackColor = System.Drawing.Color.White
        Me.txtRemain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRemain.Enabled = False
        Me.txtRemain.Font = New System.Drawing.Font("Pyidaungsu", 14.25!)
        Me.txtRemain.Location = New System.Drawing.Point(137, 349)
        Me.txtRemain.Name = "txtRemain"
        Me.txtRemain.Size = New System.Drawing.Size(202, 40)
        Me.txtRemain.TabIndex = 3518
        Me.txtRemain.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblCash
        '
        Me.lblCash.AutoSize = True
        Me.lblCash.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCash.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblCash.Location = New System.Drawing.Point(26, 317)
        Me.lblCash.Name = "lblCash"
        Me.lblCash.Size = New System.Drawing.Size(70, 26)
        Me.lblCash.TabIndex = 3517
        Me.lblCash.Text = "စရံပေးငွေ"
        '
        'lblBankName
        '
        Me.lblBankName.AutoSize = True
        Me.lblBankName.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBankName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblBankName.Location = New System.Drawing.Point(26, 274)
        Me.lblBankName.Name = "lblBankName"
        Me.lblBankName.Size = New System.Drawing.Size(96, 26)
        Me.lblBankName.TabIndex = 3516
        Me.lblBankName.Text = "CASH / BANK"
        '
        'cboBankName
        '
        Me.cboBankName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboBankName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboBankName.BackColor = System.Drawing.Color.White
        Me.cboBankName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboBankName.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboBankName.ForeColor = System.Drawing.Color.Black
        Me.cboBankName.FormattingEnabled = True
        Me.cboBankName.Location = New System.Drawing.Point(137, 266)
        Me.cboBankName.Name = "cboBankName"
        Me.cboBankName.Size = New System.Drawing.Size(202, 41)
        Me.cboBankName.TabIndex = 3506
        '
        'txtDisP
        '
        Me.txtDisP.BackColor = System.Drawing.Color.White
        Me.txtDisP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDisP.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDisP.Location = New System.Drawing.Point(525, 127)
        Me.txtDisP.Name = "txtDisP"
        Me.txtDisP.Size = New System.Drawing.Size(41, 33)
        Me.txtDisP.TabIndex = 3510
        Me.txtDisP.Text = "0"
        Me.txtDisP.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtDisP.Visible = False
        '
        'txtTotal
        '
        Me.txtTotal.BackColor = System.Drawing.Color.White
        Me.txtTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtTotal.Enabled = False
        Me.txtTotal.Font = New System.Drawing.Font("Pyidaungsu", 14.25!)
        Me.txtTotal.Location = New System.Drawing.Point(137, 143)
        Me.txtTotal.Name = "txtTotal"
        Me.txtTotal.Size = New System.Drawing.Size(202, 40)
        Me.txtTotal.TabIndex = 3513
        Me.txtTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtLimit
        '
        Me.txtLimit.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtLimit.Location = New System.Drawing.Point(490, 224)
        Me.txtLimit.Name = "txtLimit"
        Me.txtLimit.Size = New System.Drawing.Size(25, 28)
        Me.txtLimit.TabIndex = 3512
        Me.txtLimit.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtLimit.Visible = False
        '
        'txtDiscount
        '
        Me.txtDiscount.BackColor = System.Drawing.Color.White
        Me.txtDiscount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDiscount.Font = New System.Drawing.Font("Pyidaungsu", 14.25!)
        Me.txtDiscount.Location = New System.Drawing.Point(137, 58)
        Me.txtDiscount.Name = "txtDiscount"
        Me.txtDiscount.Size = New System.Drawing.Size(99, 40)
        Me.txtDiscount.TabIndex = 3505
        Me.txtDiscount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtCash
        '
        Me.txtCash.BackColor = System.Drawing.Color.White
        Me.txtCash.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCash.Font = New System.Drawing.Font("Pyidaungsu", 14.25!)
        Me.txtCash.Location = New System.Drawing.Point(137, 308)
        Me.txtCash.Name = "txtCash"
        Me.txtCash.Size = New System.Drawing.Size(202, 40)
        Me.txtCash.TabIndex = 3504
        Me.txtCash.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtSCName
        '
        Me.txtSCName.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtSCName.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSCName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.txtSCName.Location = New System.Drawing.Point(44, 26)
        Me.txtSCName.Name = "txtSCName"
        Me.txtSCName.Size = New System.Drawing.Size(233, 26)
        Me.txtSCName.TabIndex = 3514
        Me.txtSCName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'lblTotal
        '
        Me.lblTotal.AutoSize = True
        Me.lblTotal.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblTotal.Location = New System.Drawing.Point(26, 153)
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.Size = New System.Drawing.Size(64, 26)
        Me.lblTotal.TabIndex = 3511
        Me.lblTotal.Text = "စုစုပေါင်း"
        '
        'PnlDueDate
        '
        Me.PnlDueDate.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.PnlDueDate.Controls.Add(Me.Label14)
        Me.PnlDueDate.Controls.Add(Me.chkDueDate)
        Me.PnlDueDate.Controls.Add(Me.txtYear)
        Me.PnlDueDate.Controls.Add(Me.txtMonth)
        Me.PnlDueDate.Controls.Add(Me.txtDay)
        Me.PnlDueDate.Location = New System.Drawing.Point(17, 658)
        Me.PnlDueDate.Name = "PnlDueDate"
        Me.PnlDueDate.Size = New System.Drawing.Size(322, 44)
        Me.PnlDueDate.TabIndex = 3543
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label14.Location = New System.Drawing.Point(228, 10)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(88, 26)
        Me.Label14.TabIndex = 3544
        Me.Label14.Text = "dd/MM/yyyy"
        '
        'chkDueDate
        '
        Me.chkDueDate.AutoSize = True
        Me.chkDueDate.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkDueDate.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.chkDueDate.Location = New System.Drawing.Point(3, 8)
        Me.chkDueDate.Name = "chkDueDate"
        Me.chkDueDate.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.chkDueDate.Size = New System.Drawing.Size(88, 30)
        Me.chkDueDate.TabIndex = 3547
        Me.chkDueDate.Text = "Due Date"
        Me.chkDueDate.UseVisualStyleBackColor = True
        '
        'txtYear
        '
        Me.txtYear.BackColor = System.Drawing.Color.White
        Me.txtYear.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtYear.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtYear.Location = New System.Drawing.Point(175, 5)
        Me.txtYear.Name = "txtYear"
        Me.txtYear.Size = New System.Drawing.Size(36, 33)
        Me.txtYear.TabIndex = 3546
        Me.txtYear.Text = "2012"
        Me.txtYear.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtMonth
        '
        Me.txtMonth.BackColor = System.Drawing.Color.White
        Me.txtMonth.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtMonth.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtMonth.Location = New System.Drawing.Point(149, 5)
        Me.txtMonth.Name = "txtMonth"
        Me.txtMonth.Size = New System.Drawing.Size(22, 33)
        Me.txtMonth.TabIndex = 3545
        Me.txtMonth.Text = "12"
        Me.txtMonth.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtDay
        '
        Me.txtDay.BackColor = System.Drawing.Color.White
        Me.txtDay.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDay.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDay.Location = New System.Drawing.Point(122, 5)
        Me.txtDay.Name = "txtDay"
        Me.txtDay.Size = New System.Drawing.Size(22, 33)
        Me.txtDay.TabIndex = 3544
        Me.txtDay.Text = "12"
        Me.txtDay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtVNo
        '
        Me.txtVNo.BackColor = System.Drawing.Color.White
        Me.txtVNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtVNo.Enabled = False
        Me.txtVNo.Font = New System.Drawing.Font("Pyidaungsu", 14.25!)
        Me.txtVNo.Location = New System.Drawing.Point(63, 27)
        Me.txtVNo.Name = "txtVNo"
        Me.txtVNo.Size = New System.Drawing.Size(21, 40)
        Me.txtVNo.TabIndex = 3544
        Me.txtVNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtVNo.Visible = False
        '
        'lblTax
        '
        Me.lblTax.AutoSize = True
        Me.lblTax.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTax.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblTax.Location = New System.Drawing.Point(26, 107)
        Me.lblTax.Name = "lblTax"
        Me.lblTax.Size = New System.Drawing.Size(62, 26)
        Me.lblTax.TabIndex = 3546
        Me.lblTax.Text = "Tax() %"
        '
        'txtTax
        '
        Me.txtTax.BackColor = System.Drawing.Color.White
        Me.txtTax.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtTax.Enabled = False
        Me.txtTax.Font = New System.Drawing.Font("Pyidaungsu", 14.25!)
        Me.txtTax.Location = New System.Drawing.Point(137, 100)
        Me.txtTax.Name = "txtTax"
        Me.txtTax.Size = New System.Drawing.Size(202, 40)
        Me.txtTax.TabIndex = 3545
        Me.txtTax.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'chkPrvAmt
        '
        Me.chkPrvAmt.AutoSize = True
        Me.chkPrvAmt.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkPrvAmt.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.chkPrvAmt.Location = New System.Drawing.Point(20, 708)
        Me.chkPrvAmt.Name = "chkPrvAmt"
        Me.chkPrvAmt.Size = New System.Drawing.Size(121, 30)
        Me.chkPrvAmt.TabIndex = 3547
        Me.chkPrvAmt.Text = "ယခင်ကျန်ငွေ +"
        Me.chkPrvAmt.UseVisualStyleBackColor = True
        '
        'txtFoc
        '
        Me.txtFoc.BackColor = System.Drawing.Color.White
        Me.txtFoc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtFoc.Enabled = False
        Me.txtFoc.Font = New System.Drawing.Font("Pyidaungsu", 14.25!)
        Me.txtFoc.Location = New System.Drawing.Point(240, 58)
        Me.txtFoc.Name = "txtFoc"
        Me.txtFoc.Size = New System.Drawing.Size(99, 40)
        Me.txtFoc.TabIndex = 3548
        Me.txtFoc.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'FrmDeliSale
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.BackgroundImage = Global.Ex.m.POS.My.Resources.Resources.diaglog_background1
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(375, 766)
        Me.Controls.Add(Me.txtFoc)
        Me.Controls.Add(Me.chkPrvAmt)
        Me.Controls.Add(Me.PicPrinter)
        Me.Controls.Add(Me.chkPrint)
        Me.Controls.Add(Me.btnCash)
        Me.Controls.Add(Me.lblTax)
        Me.Controls.Add(Me.txtTax)
        Me.Controls.Add(Me.txtVNo)
        Me.Controls.Add(Me.PnlDueDate)
        Me.Controls.Add(Me.txtPrvAmtOrg)
        Me.Controls.Add(Me.chkPickDeli)
        Me.Controls.Add(Me.lblDeliRemark)
        Me.Controls.Add(Me.txtDeliRemark)
        Me.Controls.Add(Me.lblDeliCashType)
        Me.Controls.Add(Me.cboDeliCashType)
        Me.Controls.Add(Me.lblDeliMen)
        Me.Controls.Add(Me.cboDeliMen)
        Me.Controls.Add(Me.lblDeli)
        Me.Controls.Add(Me.cboDeli)
        Me.Controls.Add(Me.lblTotalRemain)
        Me.Controls.Add(Me.txtTotalRemain)
        Me.Controls.Add(Me.txtAllTotal)
        Me.Controls.Add(Me.lblAllTotal)
        Me.Controls.Add(Me.txtPrvAmt)
        Me.Controls.Add(Me.lblPrvAmt)
        Me.Controls.Add(Me.lblSubTotal)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.txtAddress)
        Me.Controls.Add(Me.txtPhNo)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.lblRemain)
        Me.Controls.Add(Me.txtRemain)
        Me.Controls.Add(Me.lblCash)
        Me.Controls.Add(Me.lblBankName)
        Me.Controls.Add(Me.cboBankName)
        Me.Controls.Add(Me.txtDisP)
        Me.Controls.Add(Me.txtTotal)
        Me.Controls.Add(Me.txtLimit)
        Me.Controls.Add(Me.txtDiscount)
        Me.Controls.Add(Me.txtCash)
        Me.Controls.Add(Me.txtSCName)
        Me.Controls.Add(Me.lblTotal)
        Me.DoubleBuffered = True
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmDeliSale"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FrmDeliSale"
        CType(Me.PicPrinter, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PnlDueDate.ResumeLayout(False)
        Me.PnlDueDate.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtPrvAmtOrg As TextBox
    Friend WithEvents PicPrinter As PictureBox
    Friend WithEvents chkPrint As CheckBox
    Friend WithEvents btnCash As Button
    Friend WithEvents chkPickDeli As CheckBox
    Friend WithEvents lblDeliRemark As Label
    Friend WithEvents txtDeliRemark As TextBox
    Friend WithEvents lblDeliCashType As Label
    Friend WithEvents cboDeliCashType As ComboBox
    Friend WithEvents lblDeliMen As Label
    Friend WithEvents cboDeliMen As ComboBox
    Friend WithEvents lblDeli As Label
    Friend WithEvents cboDeli As ComboBox
    Friend WithEvents lblTotalRemain As Label
    Friend WithEvents txtTotalRemain As TextBox
    Friend WithEvents txtAllTotal As TextBox
    Friend WithEvents lblAllTotal As Label
    Friend WithEvents txtPrvAmt As TextBox
    Friend WithEvents lblPrvAmt As Label
    Friend WithEvents lblSubTotal As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents txtAddress As TextBox
    Friend WithEvents txtPhNo As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents lblRemain As Label
    Friend WithEvents txtRemain As TextBox
    Friend WithEvents lblCash As Label
    Friend WithEvents lblBankName As Label
    Friend WithEvents cboBankName As ComboBox
    Friend WithEvents txtDisP As TextBox
    Friend WithEvents txtTotal As TextBox
    Friend WithEvents txtLimit As TextBox
    Friend WithEvents txtDiscount As TextBox
    Friend WithEvents txtCash As TextBox
    Friend WithEvents txtSCName As TextBox
    Friend WithEvents lblTotal As Label
    Friend WithEvents PnlDueDate As Panel
    Friend WithEvents chkDueDate As CheckBox
    Friend WithEvents txtYear As TextBox
    Friend WithEvents txtMonth As TextBox
    Friend WithEvents txtDay As TextBox
    Friend WithEvents Label14 As Label
    Friend WithEvents txtVNo As TextBox
    Friend WithEvents lblTax As Label
    Friend WithEvents txtTax As TextBox
    Friend WithEvents chkPrvAmt As CheckBox
    Friend WithEvents txtFoc As TextBox
End Class
