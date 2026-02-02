<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmDeliSale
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmDeliSale))
        Me.txtPrvAmtOrg = New System.Windows.Forms.TextBox()
        Me.chkPrint = New System.Windows.Forms.CheckBox()
        Me.chkPickDeli = New System.Windows.Forms.CheckBox()
        Me.lblDeliRemark = New System.Windows.Forms.Label()
        Me.txtDeliRemark = New System.Windows.Forms.TextBox()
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
        Me.lblTotal = New System.Windows.Forms.Label()
        Me.txtVNo = New System.Windows.Forms.TextBox()
        Me.lblTax = New System.Windows.Forms.Label()
        Me.txtTax = New System.Windows.Forms.TextBox()
        Me.chkPrvAmt = New System.Windows.Forms.CheckBox()
        Me.txtFoc = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtSCName = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.pnlPrint = New System.Windows.Forms.PictureBox()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.btnOption = New System.Windows.Forms.PictureBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.GroupBox1.SuspendLayout()
        Me.Panel1.SuspendLayout()
        CType(Me.pnlPrint, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        CType(Me.btnOption, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtPrvAmtOrg
        '
        Me.txtPrvAmtOrg.BackColor = System.Drawing.Color.White
        Me.txtPrvAmtOrg.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPrvAmtOrg.Enabled = False
        Me.txtPrvAmtOrg.Font = New System.Drawing.Font("Pyidaungsu", 14.25!)
        Me.txtPrvAmtOrg.Location = New System.Drawing.Point(379, 385)
        Me.txtPrvAmtOrg.Name = "txtPrvAmtOrg"
        Me.txtPrvAmtOrg.Size = New System.Drawing.Size(21, 40)
        Me.txtPrvAmtOrg.TabIndex = 3540
        Me.txtPrvAmtOrg.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtPrvAmtOrg.Visible = False
        '
        'chkPrint
        '
        Me.chkPrint.AutoSize = True
        Me.chkPrint.BackColor = System.Drawing.Color.Transparent
        Me.chkPrint.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkPrint.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.chkPrint.Location = New System.Drawing.Point(28, 19)
        Me.chkPrint.Name = "chkPrint"
        Me.chkPrint.Size = New System.Drawing.Size(51, 30)
        Me.chkPrint.TabIndex = 3508
        Me.chkPrint.Text = "     "
        Me.chkPrint.UseVisualStyleBackColor = False
        '
        'chkPickDeli
        '
        Me.chkPickDeli.AutoSize = True
        Me.chkPickDeli.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkPickDeli.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.chkPickDeli.Location = New System.Drawing.Point(188, 19)
        Me.chkPickDeli.Name = "chkPickDeli"
        Me.chkPickDeli.Size = New System.Drawing.Size(112, 30)
        Me.chkPickDeli.TabIndex = 13
        Me.chkPickDeli.Text = "Pick Delivery"
        Me.chkPickDeli.UseVisualStyleBackColor = True
        '
        'lblDeliRemark
        '
        Me.lblDeliRemark.AutoSize = True
        Me.lblDeliRemark.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDeliRemark.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.lblDeliRemark.Location = New System.Drawing.Point(128, 243)
        Me.lblDeliRemark.Name = "lblDeliRemark"
        Me.lblDeliRemark.Size = New System.Drawing.Size(64, 26)
        Me.lblDeliRemark.TabIndex = 3538
        Me.lblDeliRemark.Text = "မှတ်ချက်"
        '
        'txtDeliRemark
        '
        Me.txtDeliRemark.BackColor = System.Drawing.Color.White
        Me.txtDeliRemark.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDeliRemark.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDeliRemark.ForeColor = System.Drawing.Color.Black
        Me.txtDeliRemark.Location = New System.Drawing.Point(239, 235)
        Me.txtDeliRemark.Multiline = True
        Me.txtDeliRemark.Name = "txtDeliRemark"
        Me.txtDeliRemark.Size = New System.Drawing.Size(165, 73)
        Me.txtDeliRemark.TabIndex = 3
        '
        'lblDeliMen
        '
        Me.lblDeliMen.AutoSize = True
        Me.lblDeliMen.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDeliMen.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.lblDeliMen.Location = New System.Drawing.Point(128, 190)
        Me.lblDeliMen.Name = "lblDeliMen"
        Me.lblDeliMen.Size = New System.Drawing.Size(86, 26)
        Me.lblDeliMen.TabIndex = 3534
        Me.lblDeliMen.Text = "Rider Name"
        '
        'cboDeliMen
        '
        Me.cboDeliMen.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboDeliMen.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboDeliMen.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.cboDeliMen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboDeliMen.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboDeliMen.ForeColor = System.Drawing.Color.Black
        Me.cboDeliMen.FormattingEnabled = True
        Me.cboDeliMen.Location = New System.Drawing.Point(239, 186)
        Me.cboDeliMen.Name = "cboDeliMen"
        Me.cboDeliMen.Size = New System.Drawing.Size(165, 34)
        Me.cboDeliMen.TabIndex = 2
        '
        'lblDeli
        '
        Me.lblDeli.AutoSize = True
        Me.lblDeli.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblDeli.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDeli.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.lblDeli.Location = New System.Drawing.Point(128, 140)
        Me.lblDeli.Name = "lblDeli"
        Me.lblDeli.Size = New System.Drawing.Size(103, 26)
        Me.lblDeli.TabIndex = 3532
        Me.lblDeli.Text = "Delivery Name"
        '
        'cboDeli
        '
        Me.cboDeli.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboDeli.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboDeli.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.cboDeli.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboDeli.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboDeli.ForeColor = System.Drawing.Color.Black
        Me.cboDeli.FormattingEnabled = True
        Me.cboDeli.Location = New System.Drawing.Point(239, 136)
        Me.cboDeli.Name = "cboDeli"
        Me.cboDeli.Size = New System.Drawing.Size(165, 34)
        Me.cboDeli.TabIndex = 1
        '
        'lblTotalRemain
        '
        Me.lblTotalRemain.AutoSize = True
        Me.lblTotalRemain.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalRemain.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblTotalRemain.Location = New System.Drawing.Point(42, 398)
        Me.lblTotalRemain.Name = "lblTotalRemain"
        Me.lblTotalRemain.Size = New System.Drawing.Size(109, 26)
        Me.lblTotalRemain.TabIndex = 3530
        Me.lblTotalRemain.Text = "ကျန်ငွေစုစုပေါင်း"
        '
        'txtTotalRemain
        '
        Me.txtTotalRemain.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.txtTotalRemain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtTotalRemain.Enabled = False
        Me.txtTotalRemain.Font = New System.Drawing.Font("Pyidaungsu", 15.75!)
        Me.txtTotalRemain.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.txtTotalRemain.Location = New System.Drawing.Point(153, 389)
        Me.txtTotalRemain.Name = "txtTotalRemain"
        Me.txtTotalRemain.Size = New System.Drawing.Size(202, 44)
        Me.txtTotalRemain.TabIndex = 10
        Me.txtTotalRemain.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtAllTotal
        '
        Me.txtAllTotal.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.txtAllTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAllTotal.Enabled = False
        Me.txtAllTotal.Font = New System.Drawing.Font("Pyidaungsu", 15.75!)
        Me.txtAllTotal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.txtAllTotal.Location = New System.Drawing.Point(153, 232)
        Me.txtAllTotal.Name = "txtAllTotal"
        Me.txtAllTotal.Size = New System.Drawing.Size(202, 44)
        Me.txtAllTotal.TabIndex = 6
        Me.txtAllTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblAllTotal
        '
        Me.lblAllTotal.AutoSize = True
        Me.lblAllTotal.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAllTotal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblAllTotal.Location = New System.Drawing.Point(44, 241)
        Me.lblAllTotal.Name = "lblAllTotal"
        Me.lblAllTotal.Size = New System.Drawing.Size(106, 26)
        Me.lblAllTotal.TabIndex = 3527
        Me.lblAllTotal.Text = "ကျသင့်ငွေပေါင်း"
        '
        'txtPrvAmt
        '
        Me.txtPrvAmt.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.txtPrvAmt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPrvAmt.Enabled = False
        Me.txtPrvAmt.Font = New System.Drawing.Font("Pyidaungsu", 15.75!)
        Me.txtPrvAmt.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.txtPrvAmt.Location = New System.Drawing.Point(153, 183)
        Me.txtPrvAmt.Name = "txtPrvAmt"
        Me.txtPrvAmt.Size = New System.Drawing.Size(202, 44)
        Me.txtPrvAmt.TabIndex = 5
        Me.txtPrvAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblPrvAmt
        '
        Me.lblPrvAmt.AutoSize = True
        Me.lblPrvAmt.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPrvAmt.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblPrvAmt.Location = New System.Drawing.Point(44, 192)
        Me.lblPrvAmt.Name = "lblPrvAmt"
        Me.lblPrvAmt.Size = New System.Drawing.Size(91, 26)
        Me.lblPrvAmt.TabIndex = 3525
        Me.lblPrvAmt.Text = "ယခင်ကျန်ငွေ"
        '
        'lblSubTotal
        '
        Me.lblSubTotal.AutoSize = True
        Me.lblSubTotal.Location = New System.Drawing.Point(115, 552)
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
        Me.Label7.Location = New System.Drawing.Point(5, 87)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(103, 26)
        Me.Label7.TabIndex = 3523
        Me.Label7.Text = "လျှော့ငွေ / FOC"
        '
        'txtAddress
        '
        Me.txtAddress.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAddress.Location = New System.Drawing.Point(434, 397)
        Me.txtAddress.Name = "txtAddress"
        Me.txtAddress.Size = New System.Drawing.Size(25, 28)
        Me.txtAddress.TabIndex = 3522
        Me.txtAddress.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtAddress.Visible = False
        '
        'txtPhNo
        '
        Me.txtPhNo.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPhNo.Location = New System.Drawing.Point(403, 391)
        Me.txtPhNo.Name = "txtPhNo"
        Me.txtPhNo.Size = New System.Drawing.Size(25, 28)
        Me.txtPhNo.TabIndex = 3521
        Me.txtPhNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtPhNo.Visible = False
        '
        'lblRemain
        '
        Me.lblRemain.AutoSize = True
        Me.lblRemain.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRemain.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblRemain.Location = New System.Drawing.Point(42, 349)
        Me.lblRemain.Name = "lblRemain"
        Me.lblRemain.Size = New System.Drawing.Size(82, 26)
        Me.lblRemain.TabIndex = 3519
        Me.lblRemain.Text = "ယခုကျန်ငွေ"
        '
        'txtRemain
        '
        Me.txtRemain.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.txtRemain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRemain.Enabled = False
        Me.txtRemain.Font = New System.Drawing.Font("Pyidaungsu", 15.75!)
        Me.txtRemain.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.txtRemain.Location = New System.Drawing.Point(153, 340)
        Me.txtRemain.Name = "txtRemain"
        Me.txtRemain.Size = New System.Drawing.Size(202, 44)
        Me.txtRemain.TabIndex = 9
        Me.txtRemain.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblCash
        '
        Me.lblCash.AutoSize = True
        Me.lblCash.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCash.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblCash.Location = New System.Drawing.Point(44, 441)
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
        Me.lblBankName.Location = New System.Drawing.Point(44, 291)
        Me.lblBankName.Name = "lblBankName"
        Me.lblBankName.Size = New System.Drawing.Size(96, 26)
        Me.lblBankName.TabIndex = 3516
        Me.lblBankName.Text = "CASH / BANK"
        '
        'cboBankName
        '
        Me.cboBankName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboBankName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboBankName.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.cboBankName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboBankName.Font = New System.Drawing.Font("Pyidaungsu", 15.75!)
        Me.cboBankName.ForeColor = System.Drawing.Color.Black
        Me.cboBankName.FormattingEnabled = True
        Me.cboBankName.Location = New System.Drawing.Point(153, 281)
        Me.cboBankName.Name = "cboBankName"
        Me.cboBankName.Size = New System.Drawing.Size(202, 44)
        Me.cboBankName.TabIndex = 7
        '
        'txtDisP
        '
        Me.txtDisP.BackColor = System.Drawing.Color.White
        Me.txtDisP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDisP.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDisP.Location = New System.Drawing.Point(403, 390)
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
        Me.txtTotal.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtTotal.Enabled = False
        Me.txtTotal.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTotal.ForeColor = System.Drawing.Color.Black
        Me.txtTotal.Location = New System.Drawing.Point(361, 47)
        Me.txtTotal.Name = "txtTotal"
        Me.txtTotal.Size = New System.Drawing.Size(128, 26)
        Me.txtTotal.TabIndex = 4
        Me.txtTotal.Text = "1000"
        Me.txtTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtLimit
        '
        Me.txtLimit.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtLimit.Location = New System.Drawing.Point(434, 397)
        Me.txtLimit.Name = "txtLimit"
        Me.txtLimit.Size = New System.Drawing.Size(25, 28)
        Me.txtLimit.TabIndex = 3512
        Me.txtLimit.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtLimit.Visible = False
        '
        'txtDiscount
        '
        Me.txtDiscount.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.txtDiscount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDiscount.Font = New System.Drawing.Font("Pyidaungsu", 15.75!)
        Me.txtDiscount.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.txtDiscount.Location = New System.Drawing.Point(114, 78)
        Me.txtDiscount.Name = "txtDiscount"
        Me.txtDiscount.Size = New System.Drawing.Size(99, 44)
        Me.txtDiscount.TabIndex = 1
        Me.txtDiscount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtCash
        '
        Me.txtCash.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.txtCash.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCash.Font = New System.Drawing.Font("Pyidaungsu", 15.75!)
        Me.txtCash.ForeColor = System.Drawing.Color.Black
        Me.txtCash.Location = New System.Drawing.Point(153, 432)
        Me.txtCash.Name = "txtCash"
        Me.txtCash.Size = New System.Drawing.Size(202, 44)
        Me.txtCash.TabIndex = 8
        Me.txtCash.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblTotal
        '
        Me.lblTotal.AutoSize = True
        Me.lblTotal.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.lblTotal.Location = New System.Drawing.Point(283, 47)
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.Size = New System.Drawing.Size(72, 26)
        Me.lblTotal.TabIndex = 3511
        Me.lblTotal.Text = "ကျသင့်ငွေ"
        '
        'txtVNo
        '
        Me.txtVNo.BackColor = System.Drawing.Color.White
        Me.txtVNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtVNo.Enabled = False
        Me.txtVNo.Font = New System.Drawing.Font("Pyidaungsu", 14.25!)
        Me.txtVNo.Location = New System.Drawing.Point(388, 384)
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
        Me.lblTax.Location = New System.Drawing.Point(5, 136)
        Me.lblTax.Name = "lblTax"
        Me.lblTax.Size = New System.Drawing.Size(62, 26)
        Me.lblTax.TabIndex = 3546
        Me.lblTax.Text = "Tax() %"
        '
        'txtTax
        '
        Me.txtTax.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.txtTax.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtTax.Enabled = False
        Me.txtTax.Font = New System.Drawing.Font("Pyidaungsu", 15.75!)
        Me.txtTax.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.txtTax.Location = New System.Drawing.Point(114, 127)
        Me.txtTax.Name = "txtTax"
        Me.txtTax.Size = New System.Drawing.Size(114, 44)
        Me.txtTax.TabIndex = 3
        Me.txtTax.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'chkPrvAmt
        '
        Me.chkPrvAmt.AutoSize = True
        Me.chkPrvAmt.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.chkPrvAmt.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.chkPrvAmt.Location = New System.Drawing.Point(27, 27)
        Me.chkPrvAmt.Name = "chkPrvAmt"
        Me.chkPrvAmt.Size = New System.Drawing.Size(121, 30)
        Me.chkPrvAmt.TabIndex = 3547
        Me.chkPrvAmt.Text = "ယခင်ကျန်ငွေ +"
        Me.chkPrvAmt.UseVisualStyleBackColor = True
        '
        'txtFoc
        '
        Me.txtFoc.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.txtFoc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtFoc.Enabled = False
        Me.txtFoc.Font = New System.Drawing.Font("Pyidaungsu", 15.75!)
        Me.txtFoc.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.txtFoc.Location = New System.Drawing.Point(218, 78)
        Me.txtFoc.Name = "txtFoc"
        Me.txtFoc.Size = New System.Drawing.Size(99, 44)
        Me.txtFoc.TabIndex = 2
        Me.txtFoc.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(40, 48)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(90, 26)
        Me.Label1.TabIndex = 3559
        Me.Label1.Text = "ဝယ်သူအမည်"
        '
        'txtSCName
        '
        Me.txtSCName.AutoSize = True
        Me.txtSCName.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSCName.ForeColor = System.Drawing.Color.Black
        Me.txtSCName.Location = New System.Drawing.Point(140, 48)
        Me.txtSCName.Name = "txtSCName"
        Me.txtSCName.Size = New System.Drawing.Size(80, 26)
        Me.txtSCName.TabIndex = 3560
        Me.txtSCName.Text = "မောင်မောင်"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.chkPrvAmt)
        Me.GroupBox1.Controls.Add(Me.txtDiscount)
        Me.GroupBox1.Controls.Add(Me.Label7)
        Me.GroupBox1.Controls.Add(Me.txtFoc)
        Me.GroupBox1.Controls.Add(Me.txtTax)
        Me.GroupBox1.Controls.Add(Me.txtVNo)
        Me.GroupBox1.Controls.Add(Me.txtPrvAmtOrg)
        Me.GroupBox1.Controls.Add(Me.lblTax)
        Me.GroupBox1.Controls.Add(Me.txtAllTotal)
        Me.GroupBox1.Controls.Add(Me.cboBankName)
        Me.GroupBox1.Controls.Add(Me.lblBankName)
        Me.GroupBox1.Controls.Add(Me.lblPrvAmt)
        Me.GroupBox1.Controls.Add(Me.txtPrvAmt)
        Me.GroupBox1.Controls.Add(Me.lblAllTotal)
        Me.GroupBox1.Controls.Add(Me.txtRemain)
        Me.GroupBox1.Controls.Add(Me.lblRemain)
        Me.GroupBox1.Controls.Add(Me.txtAddress)
        Me.GroupBox1.Controls.Add(Me.txtTotalRemain)
        Me.GroupBox1.Controls.Add(Me.txtPhNo)
        Me.GroupBox1.Controls.Add(Me.lblTotalRemain)
        Me.GroupBox1.Controls.Add(Me.txtDisP)
        Me.GroupBox1.Controls.Add(Me.txtCash)
        Me.GroupBox1.Controls.Add(Me.lblCash)
        Me.GroupBox1.Controls.Add(Me.txtLimit)
        Me.GroupBox1.Location = New System.Drawing.Point(915, 37)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(467, 482)
        Me.GroupBox1.TabIndex = 3561
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Visible = False
        '
        'Panel1
        '
        Me.Panel1.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.des_reteng
        Me.Panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Panel1.Controls.Add(Me.pnlPrint)
        Me.Panel1.Controls.Add(Me.chkPickDeli)
        Me.Panel1.Controls.Add(Me.chkPrint)
        Me.Panel1.Location = New System.Drawing.Point(124, 359)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(311, 66)
        Me.Panel1.TabIndex = 3562
        '
        'pnlPrint
        '
        Me.pnlPrint.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.sale_printer
        Me.pnlPrint.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.pnlPrint.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pnlPrint.Location = New System.Drawing.Point(57, 22)
        Me.pnlPrint.Name = "pnlPrint"
        Me.pnlPrint.Size = New System.Drawing.Size(25, 25)
        Me.pnlPrint.TabIndex = 3563
        Me.pnlPrint.TabStop = False
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.Panel2.Controls.Add(Me.Button2)
        Me.Panel2.Controls.Add(Me.Button1)
        Me.Panel2.Location = New System.Drawing.Point(-1, 441)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(562, 72)
        Me.Panel2.TabIndex = 3563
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
        Me.Button2.TabIndex = 5
        Me.Button2.Text = "Cancel"
        Me.Button2.UseVisualStyleBackColor = False
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.Transparent
        Me.Button1.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.bg_btn_ok
        Me.Button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button1.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.Button1.Location = New System.Drawing.Point(325, 19)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(189, 40)
        Me.Button1.TabIndex = 4
        Me.Button1.Text = "OK"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'btnOption
        '
        Me.btnOption.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnOption.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.sale_staff_add
        Me.btnOption.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnOption.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnOption.Location = New System.Drawing.Point(407, 141)
        Me.btnOption.Name = "btnOption"
        Me.btnOption.Size = New System.Drawing.Size(25, 25)
        Me.btnOption.TabIndex = 3564
        Me.btnOption.TabStop = False
        '
        'PictureBox1
        '
        Me.PictureBox1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.PictureBox1.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.sale_staff_add
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PictureBox1.Location = New System.Drawing.Point(407, 191)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(25, 25)
        Me.PictureBox1.TabIndex = 3565
        Me.PictureBox1.TabStop = False
        '
        'FrmDeliSale
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(559, 512)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.btnOption)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.txtSCName)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.lblDeliRemark)
        Me.Controls.Add(Me.txtDeliRemark)
        Me.Controls.Add(Me.lblDeliMen)
        Me.Controls.Add(Me.cboDeliMen)
        Me.Controls.Add(Me.lblDeli)
        Me.Controls.Add(Me.cboDeli)
        Me.Controls.Add(Me.lblSubTotal)
        Me.Controls.Add(Me.txtTotal)
        Me.Controls.Add(Me.lblTotal)
        Me.DoubleBuffered = True
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmDeliSale"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Cash On Delivery"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.pnlPrint, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        CType(Me.btnOption, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtPrvAmtOrg As TextBox
    Friend WithEvents chkPrint As CheckBox
    Friend WithEvents chkPickDeli As CheckBox
    Friend WithEvents lblDeliRemark As Label
    Friend WithEvents txtDeliRemark As TextBox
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
    Friend WithEvents lblTotal As Label
    Friend WithEvents txtVNo As TextBox
    Friend WithEvents lblTax As Label
    Friend WithEvents txtTax As TextBox
    Friend WithEvents chkPrvAmt As CheckBox
    Friend WithEvents txtFoc As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents txtSCName As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents pnlPrint As PictureBox
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Button2 As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents btnOption As PictureBox
    Friend WithEvents PictureBox1 As PictureBox
End Class
