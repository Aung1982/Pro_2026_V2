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
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.PnlDueDate.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtPrvAmtOrg
        '
        Me.txtPrvAmtOrg.BackColor = System.Drawing.Color.White
        Me.txtPrvAmtOrg.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPrvAmtOrg.Enabled = False
        Me.txtPrvAmtOrg.Font = New System.Drawing.Font("Pyidaungsu", 14.25!)
        Me.txtPrvAmtOrg.Location = New System.Drawing.Point(4, 473)
        Me.txtPrvAmtOrg.Name = "txtPrvAmtOrg"
        Me.txtPrvAmtOrg.Size = New System.Drawing.Size(21, 40)
        Me.txtPrvAmtOrg.TabIndex = 3540
        Me.txtPrvAmtOrg.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtPrvAmtOrg.Visible = False
        '
        'chkPrint
        '
        Me.chkPrint.AutoSize = True
        Me.chkPrint.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.chkPrint.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.chkPrint.Location = New System.Drawing.Point(455, 427)
        Me.chkPrint.Name = "chkPrint"
        Me.chkPrint.Size = New System.Drawing.Size(62, 30)
        Me.chkPrint.TabIndex = 3508
        Me.chkPrint.Text = "Print"
        Me.chkPrint.UseVisualStyleBackColor = True
        '
        'btnCash
        '
        Me.btnCash.BackColor = System.Drawing.Color.White
        Me.btnCash.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.sale_credit_sale
        Me.btnCash.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnCash.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCash.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCash.ForeColor = System.Drawing.Color.White
        Me.btnCash.Location = New System.Drawing.Point(140, 462)
        Me.btnCash.Name = "btnCash"
        Me.btnCash.Size = New System.Drawing.Size(388, 46)
        Me.btnCash.TabIndex = 20
        Me.btnCash.Text = "ငွေရှင်းမည်"
        Me.btnCash.UseVisualStyleBackColor = False
        '
        'chkPickDeli
        '
        Me.chkPickDeli.AutoSize = True
        Me.chkPickDeli.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.chkPickDeli.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.chkPickDeli.Location = New System.Drawing.Point(119, 427)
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
        Me.lblDeliRemark.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblDeliRemark.Location = New System.Drawing.Point(330, 305)
        Me.lblDeliRemark.Name = "lblDeliRemark"
        Me.lblDeliRemark.Size = New System.Drawing.Size(92, 26)
        Me.lblDeliRemark.TabIndex = 3538
        Me.lblDeliRemark.Text = "Deli မှတ်ချက်"
        '
        'txtDeliRemark
        '
        Me.txtDeliRemark.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.txtDeliRemark.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDeliRemark.Font = New System.Drawing.Font("Pyidaungsu", 15.75!)
        Me.txtDeliRemark.ForeColor = System.Drawing.Color.Black
        Me.txtDeliRemark.Location = New System.Drawing.Point(441, 297)
        Me.txtDeliRemark.Multiline = True
        Me.txtDeliRemark.Name = "txtDeliRemark"
        Me.txtDeliRemark.Size = New System.Drawing.Size(202, 61)
        Me.txtDeliRemark.TabIndex = 15
        '
        'lblDeliCashType
        '
        Me.lblDeliCashType.AutoSize = True
        Me.lblDeliCashType.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDeliCashType.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblDeliCashType.Location = New System.Drawing.Point(330, 257)
        Me.lblDeliCashType.Name = "lblDeliCashType"
        Me.lblDeliCashType.Size = New System.Drawing.Size(89, 26)
        Me.lblDeliCashType.TabIndex = 3536
        Me.lblDeliCashType.Text = "ငွေကြေးစနစ်"
        '
        'cboDeliCashType
        '
        Me.cboDeliCashType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboDeliCashType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboDeliCashType.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.cboDeliCashType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboDeliCashType.Font = New System.Drawing.Font("Pyidaungsu", 15.75!)
        Me.cboDeliCashType.ForeColor = System.Drawing.Color.Black
        Me.cboDeliCashType.FormattingEnabled = True
        Me.cboDeliCashType.Items.AddRange(New Object() {"", "COD (Cash On Delivery)"})
        Me.cboDeliCashType.Location = New System.Drawing.Point(441, 248)
        Me.cboDeliCashType.Name = "cboDeliCashType"
        Me.cboDeliCashType.Size = New System.Drawing.Size(202, 44)
        Me.cboDeliCashType.TabIndex = 14
        '
        'lblDeliMen
        '
        Me.lblDeliMen.AutoSize = True
        Me.lblDeliMen.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDeliMen.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblDeliMen.Location = New System.Drawing.Point(330, 208)
        Me.lblDeliMen.Name = "lblDeliMen"
        Me.lblDeliMen.Size = New System.Drawing.Size(92, 26)
        Me.lblDeliMen.TabIndex = 3534
        Me.lblDeliMen.Text = "Delivery Men"
        '
        'cboDeliMen
        '
        Me.cboDeliMen.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboDeliMen.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboDeliMen.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.cboDeliMen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboDeliMen.Font = New System.Drawing.Font("Pyidaungsu", 15.75!)
        Me.cboDeliMen.ForeColor = System.Drawing.Color.Black
        Me.cboDeliMen.FormattingEnabled = True
        Me.cboDeliMen.Location = New System.Drawing.Point(441, 199)
        Me.cboDeliMen.Name = "cboDeliMen"
        Me.cboDeliMen.Size = New System.Drawing.Size(202, 44)
        Me.cboDeliMen.TabIndex = 12
        '
        'lblDeli
        '
        Me.lblDeli.AutoSize = True
        Me.lblDeli.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblDeli.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDeli.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblDeli.Location = New System.Drawing.Point(330, 159)
        Me.lblDeli.Name = "lblDeli"
        Me.lblDeli.Size = New System.Drawing.Size(77, 26)
        Me.lblDeli.TabIndex = 3532
        Me.lblDeli.Text = "Deli Name"
        '
        'cboDeli
        '
        Me.cboDeli.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboDeli.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboDeli.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.cboDeli.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboDeli.Font = New System.Drawing.Font("Pyidaungsu", 15.75!)
        Me.cboDeli.ForeColor = System.Drawing.Color.Black
        Me.cboDeli.FormattingEnabled = True
        Me.cboDeli.Location = New System.Drawing.Point(441, 150)
        Me.cboDeli.Name = "cboDeli"
        Me.cboDeli.Size = New System.Drawing.Size(202, 44)
        Me.cboDeli.TabIndex = 11
        '
        'lblTotalRemain
        '
        Me.lblTotalRemain.AutoSize = True
        Me.lblTotalRemain.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalRemain.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblTotalRemain.Location = New System.Drawing.Point(330, 109)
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
        Me.txtTotalRemain.Location = New System.Drawing.Point(441, 100)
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
        Me.txtAllTotal.Location = New System.Drawing.Point(117, 248)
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
        Me.lblAllTotal.Location = New System.Drawing.Point(8, 257)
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
        Me.txtPrvAmt.Location = New System.Drawing.Point(117, 199)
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
        Me.lblPrvAmt.Location = New System.Drawing.Point(8, 208)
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
        Me.Label7.Location = New System.Drawing.Point(8, 60)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(103, 26)
        Me.Label7.TabIndex = 3523
        Me.Label7.Text = "လျှော့ငွေ / FOC"
        '
        'txtAddress
        '
        Me.txtAddress.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAddress.Location = New System.Drawing.Point(59, 485)
        Me.txtAddress.Name = "txtAddress"
        Me.txtAddress.Size = New System.Drawing.Size(25, 28)
        Me.txtAddress.TabIndex = 3522
        Me.txtAddress.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtAddress.Visible = False
        '
        'txtPhNo
        '
        Me.txtPhNo.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPhNo.Location = New System.Drawing.Point(28, 479)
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
        Me.lblRemain.Location = New System.Drawing.Point(330, 60)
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
        Me.txtRemain.Location = New System.Drawing.Point(441, 51)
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
        Me.lblCash.Location = New System.Drawing.Point(8, 376)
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
        Me.lblBankName.Location = New System.Drawing.Point(8, 307)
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
        Me.cboBankName.Location = New System.Drawing.Point(117, 297)
        Me.cboBankName.Name = "cboBankName"
        Me.cboBankName.Size = New System.Drawing.Size(202, 44)
        Me.cboBankName.TabIndex = 7
        '
        'txtDisP
        '
        Me.txtDisP.BackColor = System.Drawing.Color.White
        Me.txtDisP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDisP.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDisP.Location = New System.Drawing.Point(28, 478)
        Me.txtDisP.Name = "txtDisP"
        Me.txtDisP.Size = New System.Drawing.Size(41, 33)
        Me.txtDisP.TabIndex = 3510
        Me.txtDisP.Text = "0"
        Me.txtDisP.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtDisP.Visible = False
        '
        'txtTotal
        '
        Me.txtTotal.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.txtTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtTotal.Enabled = False
        Me.txtTotal.Font = New System.Drawing.Font("Pyidaungsu", 15.75!)
        Me.txtTotal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.txtTotal.Location = New System.Drawing.Point(117, 150)
        Me.txtTotal.Name = "txtTotal"
        Me.txtTotal.Size = New System.Drawing.Size(202, 44)
        Me.txtTotal.TabIndex = 4
        Me.txtTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtLimit
        '
        Me.txtLimit.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtLimit.Location = New System.Drawing.Point(59, 485)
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
        Me.txtDiscount.Location = New System.Drawing.Point(117, 51)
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
        Me.txtCash.Location = New System.Drawing.Point(117, 367)
        Me.txtCash.Name = "txtCash"
        Me.txtCash.Size = New System.Drawing.Size(202, 44)
        Me.txtCash.TabIndex = 8
        Me.txtCash.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtSCName
        '
        Me.txtSCName.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.txtSCName.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtSCName.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSCName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.txtSCName.Location = New System.Drawing.Point(221, 6)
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
        Me.lblTotal.Location = New System.Drawing.Point(8, 159)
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
        Me.PnlDueDate.Location = New System.Drawing.Point(335, 365)
        Me.PnlDueDate.Name = "PnlDueDate"
        Me.PnlDueDate.Size = New System.Drawing.Size(322, 49)
        Me.PnlDueDate.TabIndex = 3543
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label14.Location = New System.Drawing.Point(218, 12)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(88, 26)
        Me.Label14.TabIndex = 3544
        Me.Label14.Text = "dd-MM-yyyy"
        '
        'chkDueDate
        '
        Me.chkDueDate.AutoSize = True
        Me.chkDueDate.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkDueDate.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.chkDueDate.Location = New System.Drawing.Point(7, 10)
        Me.chkDueDate.Name = "chkDueDate"
        Me.chkDueDate.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.chkDueDate.Size = New System.Drawing.Size(88, 30)
        Me.chkDueDate.TabIndex = 16
        Me.chkDueDate.Text = "Due Date"
        Me.chkDueDate.UseVisualStyleBackColor = True
        '
        'txtYear
        '
        Me.txtYear.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.txtYear.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtYear.Font = New System.Drawing.Font("Pyidaungsu", 15.75!)
        Me.txtYear.ForeColor = System.Drawing.Color.Black
        Me.txtYear.Location = New System.Drawing.Point(164, 3)
        Me.txtYear.Name = "txtYear"
        Me.txtYear.Size = New System.Drawing.Size(50, 44)
        Me.txtYear.TabIndex = 19
        Me.txtYear.Text = "2012"
        Me.txtYear.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtMonth
        '
        Me.txtMonth.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.txtMonth.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtMonth.Font = New System.Drawing.Font("Pyidaungsu", 15.75!)
        Me.txtMonth.ForeColor = System.Drawing.Color.Black
        Me.txtMonth.Location = New System.Drawing.Point(135, 3)
        Me.txtMonth.Name = "txtMonth"
        Me.txtMonth.Size = New System.Drawing.Size(26, 44)
        Me.txtMonth.TabIndex = 18
        Me.txtMonth.Text = "12"
        Me.txtMonth.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtDay
        '
        Me.txtDay.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.txtDay.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDay.Font = New System.Drawing.Font("Pyidaungsu", 15.75!)
        Me.txtDay.ForeColor = System.Drawing.Color.Black
        Me.txtDay.Location = New System.Drawing.Point(105, 3)
        Me.txtDay.Name = "txtDay"
        Me.txtDay.Size = New System.Drawing.Size(26, 44)
        Me.txtDay.TabIndex = 17
        Me.txtDay.Text = "12"
        Me.txtDay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtVNo
        '
        Me.txtVNo.BackColor = System.Drawing.Color.White
        Me.txtVNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtVNo.Enabled = False
        Me.txtVNo.Font = New System.Drawing.Font("Pyidaungsu", 14.25!)
        Me.txtVNo.Location = New System.Drawing.Point(13, 472)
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
        Me.lblTax.Location = New System.Drawing.Point(8, 109)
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
        Me.txtTax.Location = New System.Drawing.Point(117, 100)
        Me.txtTax.Name = "txtTax"
        Me.txtTax.Size = New System.Drawing.Size(202, 44)
        Me.txtTax.TabIndex = 3
        Me.txtTax.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'chkPrvAmt
        '
        Me.chkPrvAmt.AutoSize = True
        Me.chkPrvAmt.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.chkPrvAmt.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.chkPrvAmt.Location = New System.Drawing.Point(254, 427)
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
        Me.txtFoc.Location = New System.Drawing.Point(221, 51)
        Me.txtFoc.Name = "txtFoc"
        Me.txtFoc.Size = New System.Drawing.Size(99, 44)
        Me.txtFoc.TabIndex = 2
        Me.txtFoc.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'PictureBox1
        '
        Me.PictureBox1.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.close
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox1.Location = New System.Drawing.Point(623, 12)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(25, 25)
        Me.PictureBox1.TabIndex = 3548
        Me.PictureBox1.TabStop = False
        '
        'TextBox1
        '
        Me.TextBox1.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.TextBox1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TextBox1.Enabled = False
        Me.TextBox1.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.TextBox1.Location = New System.Drawing.Point(13, 6)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(118, 33)
        Me.TextBox1.TabIndex = 3560
        Me.TextBox1.Text = "Delivery Sale"
        '
        'FrmDeliSale
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(660, 520)
        Me.Controls.Add(Me.TextBox1)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.txtFoc)
        Me.Controls.Add(Me.chkPrvAmt)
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
        Me.PnlDueDate.ResumeLayout(False)
        Me.PnlDueDate.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtPrvAmtOrg As TextBox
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
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents TextBox1 As TextBox
End Class
