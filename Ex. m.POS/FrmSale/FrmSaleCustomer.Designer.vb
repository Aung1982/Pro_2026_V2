<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmSaleCustomer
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmSaleCustomer))
        Me.lblTotalRemain = New System.Windows.Forms.Label()
        Me.lblRemain = New System.Windows.Forms.Label()
        Me.txtCash = New System.Windows.Forms.TextBox()
        Me.lblCash = New System.Windows.Forms.Label()
        Me.lblTotal = New System.Windows.Forms.Label()
        Me.lblSubTotal = New System.Windows.Forms.Label()
        Me.txtDisP = New System.Windows.Forms.TextBox()
        Me.lblDisc = New System.Windows.Forms.Label()
        Me.txtDiscount = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txtLimit = New System.Windows.Forms.Label()
        Me.lblPrvReamin = New System.Windows.Forms.Label()
        Me.txtAddress = New System.Windows.Forms.TextBox()
        Me.txtPhNo = New System.Windows.Forms.TextBox()
        Me.txtVNo = New System.Windows.Forms.TextBox()
        Me.cboBankAcc = New System.Windows.Forms.ComboBox()
        Me.chkPrint = New System.Windows.Forms.CheckBox()
        Me.chkPrvAmt = New System.Windows.Forms.CheckBox()
        Me.txtSubTotal = New System.Windows.Forms.TextBox()
        Me.txtPrvReamin = New System.Windows.Forms.TextBox()
        Me.txtTotal = New System.Windows.Forms.TextBox()
        Me.txtRemain = New System.Windows.Forms.TextBox()
        Me.txtTotalRemain = New System.Windows.Forms.TextBox()
        Me.lblBankAcc = New System.Windows.Forms.Label()
        Me.PnlDueDate = New System.Windows.Forms.Panel()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.chkDueDate = New System.Windows.Forms.CheckBox()
        Me.txtYear = New System.Windows.Forms.TextBox()
        Me.txtMonth = New System.Windows.Forms.TextBox()
        Me.txtDay = New System.Windows.Forms.TextBox()
        Me.lblTax = New System.Windows.Forms.Label()
        Me.txtTax = New System.Windows.Forms.TextBox()
        Me.txtSCName = New System.Windows.Forms.TextBox()
        Me.txtFOC = New System.Windows.Forms.TextBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.PnlDueDate.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblTotalRemain
        '
        Me.lblTotalRemain.AutoSize = True
        Me.lblTotalRemain.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalRemain.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblTotalRemain.Location = New System.Drawing.Point(332, 278)
        Me.lblTotalRemain.Name = "lblTotalRemain"
        Me.lblTotalRemain.Size = New System.Drawing.Size(109, 26)
        Me.lblTotalRemain.TabIndex = 15
        Me.lblTotalRemain.Text = "စုစုပေါင်းကျန်ငွေ"
        '
        'lblRemain
        '
        Me.lblRemain.AutoSize = True
        Me.lblRemain.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRemain.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblRemain.Location = New System.Drawing.Point(332, 215)
        Me.lblRemain.Name = "lblRemain"
        Me.lblRemain.Size = New System.Drawing.Size(57, 26)
        Me.lblRemain.TabIndex = 13
        Me.lblRemain.Text = "ကျန်ငွေ"
        '
        'txtCash
        '
        Me.txtCash.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.txtCash.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCash.Font = New System.Drawing.Font("Pyidaungsu", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCash.ForeColor = System.Drawing.Color.Black
        Me.txtCash.Location = New System.Drawing.Point(445, 144)
        Me.txtCash.Name = "txtCash"
        Me.txtCash.Size = New System.Drawing.Size(202, 44)
        Me.txtCash.TabIndex = 8
        Me.txtCash.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblCash
        '
        Me.lblCash.AutoSize = True
        Me.lblCash.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCash.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblCash.Location = New System.Drawing.Point(332, 153)
        Me.lblCash.Name = "lblCash"
        Me.lblCash.Size = New System.Drawing.Size(72, 26)
        Me.lblCash.TabIndex = 11
        Me.lblCash.Text = "ပေးချေငွေ"
        '
        'lblTotal
        '
        Me.lblTotal.AutoSize = True
        Me.lblTotal.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblTotal.Location = New System.Drawing.Point(12, 348)
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.Size = New System.Drawing.Size(54, 26)
        Me.lblTotal.TabIndex = 8
        Me.lblTotal.Text = "သင့်ငွေ"
        '
        'lblSubTotal
        '
        Me.lblSubTotal.AutoSize = True
        Me.lblSubTotal.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSubTotal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblSubTotal.Location = New System.Drawing.Point(12, 215)
        Me.lblSubTotal.Name = "lblSubTotal"
        Me.lblSubTotal.Size = New System.Drawing.Size(64, 26)
        Me.lblSubTotal.TabIndex = 2
        Me.lblSubTotal.Text = "စုစုပေါင်း"
        '
        'txtDisP
        '
        Me.txtDisP.BackColor = System.Drawing.Color.White
        Me.txtDisP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDisP.Font = New System.Drawing.Font("Pyidaungsu", 14.25!)
        Me.txtDisP.ForeColor = System.Drawing.Color.Black
        Me.txtDisP.Location = New System.Drawing.Point(-1, 477)
        Me.txtDisP.Name = "txtDisP"
        Me.txtDisP.Size = New System.Drawing.Size(41, 40)
        Me.txtDisP.TabIndex = 8
        Me.txtDisP.Text = "0"
        Me.txtDisP.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtDisP.Visible = False
        '
        'lblDisc
        '
        Me.lblDisc.AutoSize = True
        Me.lblDisc.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDisc.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblDisc.Location = New System.Drawing.Point(12, 92)
        Me.lblDisc.Name = "lblDisc"
        Me.lblDisc.Size = New System.Drawing.Size(103, 26)
        Me.lblDisc.TabIndex = 4
        Me.lblDisc.Text = "လျော့ငွေ / FOC"
        '
        'txtDiscount
        '
        Me.txtDiscount.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.txtDiscount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDiscount.Font = New System.Drawing.Font("Pyidaungsu", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDiscount.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.txtDiscount.Location = New System.Drawing.Point(118, 83)
        Me.txtDiscount.Name = "txtDiscount"
        Me.txtDiscount.Size = New System.Drawing.Size(99, 44)
        Me.txtDiscount.TabIndex = 1
        Me.txtDiscount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label9.Location = New System.Drawing.Point(778, 175)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(21, 22)
        Me.Label9.TabIndex = 3141
        Me.Label9.Text = "%"
        '
        'txtLimit
        '
        Me.txtLimit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtLimit.Location = New System.Drawing.Point(58, 459)
        Me.txtLimit.Name = "txtLimit"
        Me.txtLimit.Size = New System.Drawing.Size(23, 27)
        Me.txtLimit.TabIndex = 3407
        Me.txtLimit.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.txtLimit.Visible = False
        '
        'lblPrvReamin
        '
        Me.lblPrvReamin.AutoSize = True
        Me.lblPrvReamin.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPrvReamin.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblPrvReamin.Location = New System.Drawing.Point(12, 278)
        Me.lblPrvReamin.Name = "lblPrvReamin"
        Me.lblPrvReamin.Size = New System.Drawing.Size(57, 26)
        Me.lblPrvReamin.TabIndex = 4
        Me.lblPrvReamin.Text = "ကျန်ငွေ"
        '
        'txtAddress
        '
        Me.txtAddress.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAddress.Location = New System.Drawing.Point(-1, 452)
        Me.txtAddress.Name = "txtAddress"
        Me.txtAddress.Size = New System.Drawing.Size(25, 28)
        Me.txtAddress.TabIndex = 19
        Me.txtAddress.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtAddress.Visible = False
        '
        'txtPhNo
        '
        Me.txtPhNo.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPhNo.Location = New System.Drawing.Point(46, 489)
        Me.txtPhNo.Name = "txtPhNo"
        Me.txtPhNo.Size = New System.Drawing.Size(25, 28)
        Me.txtPhNo.TabIndex = 18
        Me.txtPhNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtPhNo.Visible = False
        '
        'txtVNo
        '
        Me.txtVNo.Location = New System.Drawing.Point(19, 443)
        Me.txtVNo.Name = "txtVNo"
        Me.txtVNo.Size = New System.Drawing.Size(33, 28)
        Me.txtVNo.TabIndex = 3
        Me.txtVNo.Visible = False
        '
        'cboBankAcc
        '
        Me.cboBankAcc.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboBankAcc.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboBankAcc.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.cboBankAcc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboBankAcc.Font = New System.Drawing.Font("Pyidaungsu", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboBankAcc.ForeColor = System.Drawing.Color.Black
        Me.cboBankAcc.FormattingEnabled = True
        Me.cboBankAcc.Location = New System.Drawing.Point(445, 83)
        Me.cboBankAcc.Name = "cboBankAcc"
        Me.cboBankAcc.Size = New System.Drawing.Size(202, 44)
        Me.cboBankAcc.TabIndex = 7
        '
        'chkPrint
        '
        Me.chkPrint.AutoSize = True
        Me.chkPrint.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkPrint.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.chkPrint.Location = New System.Drawing.Point(445, 398)
        Me.chkPrint.Name = "chkPrint"
        Me.chkPrint.Size = New System.Drawing.Size(62, 30)
        Me.chkPrint.TabIndex = 3137
        Me.chkPrint.Text = "Print"
        Me.chkPrint.UseVisualStyleBackColor = True
        '
        'chkPrvAmt
        '
        Me.chkPrvAmt.AutoSize = True
        Me.chkPrvAmt.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkPrvAmt.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.chkPrvAmt.Location = New System.Drawing.Point(118, 398)
        Me.chkPrvAmt.Name = "chkPrvAmt"
        Me.chkPrvAmt.Size = New System.Drawing.Size(121, 30)
        Me.chkPrvAmt.TabIndex = 3138
        Me.chkPrvAmt.Text = "ယခင်ကျန်ငွေ +"
        Me.chkPrvAmt.UseVisualStyleBackColor = True
        '
        'txtSubTotal
        '
        Me.txtSubTotal.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.txtSubTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSubTotal.Enabled = False
        Me.txtSubTotal.Font = New System.Drawing.Font("Pyidaungsu", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSubTotal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.txtSubTotal.Location = New System.Drawing.Point(118, 206)
        Me.txtSubTotal.Name = "txtSubTotal"
        Me.txtSubTotal.Size = New System.Drawing.Size(202, 44)
        Me.txtSubTotal.TabIndex = 4
        Me.txtSubTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtPrvReamin
        '
        Me.txtPrvReamin.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.txtPrvReamin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPrvReamin.Enabled = False
        Me.txtPrvReamin.Font = New System.Drawing.Font("Pyidaungsu", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPrvReamin.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.txtPrvReamin.Location = New System.Drawing.Point(118, 269)
        Me.txtPrvReamin.Name = "txtPrvReamin"
        Me.txtPrvReamin.Size = New System.Drawing.Size(202, 44)
        Me.txtPrvReamin.TabIndex = 5
        Me.txtPrvReamin.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtTotal
        '
        Me.txtTotal.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.txtTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtTotal.Enabled = False
        Me.txtTotal.Font = New System.Drawing.Font("Pyidaungsu", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTotal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.txtTotal.Location = New System.Drawing.Point(118, 339)
        Me.txtTotal.Name = "txtTotal"
        Me.txtTotal.Size = New System.Drawing.Size(202, 44)
        Me.txtTotal.TabIndex = 6
        Me.txtTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtRemain
        '
        Me.txtRemain.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.txtRemain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRemain.Enabled = False
        Me.txtRemain.Font = New System.Drawing.Font("Pyidaungsu", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRemain.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.txtRemain.Location = New System.Drawing.Point(445, 206)
        Me.txtRemain.Name = "txtRemain"
        Me.txtRemain.Size = New System.Drawing.Size(202, 44)
        Me.txtRemain.TabIndex = 9
        Me.txtRemain.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtTotalRemain
        '
        Me.txtTotalRemain.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.txtTotalRemain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtTotalRemain.Enabled = False
        Me.txtTotalRemain.Font = New System.Drawing.Font("Pyidaungsu", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTotalRemain.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.txtTotalRemain.Location = New System.Drawing.Point(445, 269)
        Me.txtTotalRemain.Name = "txtTotalRemain"
        Me.txtTotalRemain.Size = New System.Drawing.Size(202, 44)
        Me.txtTotalRemain.TabIndex = 10
        Me.txtTotalRemain.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblBankAcc
        '
        Me.lblBankAcc.AutoSize = True
        Me.lblBankAcc.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBankAcc.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblBankAcc.Location = New System.Drawing.Point(332, 92)
        Me.lblBankAcc.Name = "lblBankAcc"
        Me.lblBankAcc.Size = New System.Drawing.Size(96, 26)
        Me.lblBankAcc.TabIndex = 3459
        Me.lblBankAcc.Text = "CASH / BANK"
        '
        'PnlDueDate
        '
        Me.PnlDueDate.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.PnlDueDate.Controls.Add(Me.Label14)
        Me.PnlDueDate.Controls.Add(Me.chkDueDate)
        Me.PnlDueDate.Controls.Add(Me.txtYear)
        Me.PnlDueDate.Controls.Add(Me.txtMonth)
        Me.PnlDueDate.Controls.Add(Me.txtDay)
        Me.PnlDueDate.Location = New System.Drawing.Point(338, 337)
        Me.PnlDueDate.Name = "PnlDueDate"
        Me.PnlDueDate.Size = New System.Drawing.Size(309, 48)
        Me.PnlDueDate.TabIndex = 3544
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label14.Location = New System.Drawing.Point(218, 11)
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
        Me.chkDueDate.Location = New System.Drawing.Point(3, 9)
        Me.chkDueDate.Name = "chkDueDate"
        Me.chkDueDate.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.chkDueDate.Size = New System.Drawing.Size(88, 30)
        Me.chkDueDate.TabIndex = 11
        Me.chkDueDate.Text = "Due Date"
        Me.chkDueDate.UseVisualStyleBackColor = True
        '
        'txtYear
        '
        Me.txtYear.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.txtYear.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtYear.Font = New System.Drawing.Font("Pyidaungsu", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtYear.ForeColor = System.Drawing.Color.Black
        Me.txtYear.Location = New System.Drawing.Point(166, 2)
        Me.txtYear.Name = "txtYear"
        Me.txtYear.Size = New System.Drawing.Size(50, 44)
        Me.txtYear.TabIndex = 14
        Me.txtYear.Text = "2012"
        Me.txtYear.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtMonth
        '
        Me.txtMonth.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.txtMonth.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtMonth.Font = New System.Drawing.Font("Pyidaungsu", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtMonth.ForeColor = System.Drawing.Color.Black
        Me.txtMonth.Location = New System.Drawing.Point(136, 2)
        Me.txtMonth.Name = "txtMonth"
        Me.txtMonth.Size = New System.Drawing.Size(26, 44)
        Me.txtMonth.TabIndex = 13
        Me.txtMonth.Text = "12"
        Me.txtMonth.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtDay
        '
        Me.txtDay.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.txtDay.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDay.Font = New System.Drawing.Font("Pyidaungsu", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDay.ForeColor = System.Drawing.Color.Black
        Me.txtDay.Location = New System.Drawing.Point(107, 2)
        Me.txtDay.Name = "txtDay"
        Me.txtDay.Size = New System.Drawing.Size(26, 44)
        Me.txtDay.TabIndex = 12
        Me.txtDay.Text = "12"
        Me.txtDay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblTax
        '
        Me.lblTax.AutoSize = True
        Me.lblTax.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTax.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblTax.Location = New System.Drawing.Point(12, 153)
        Me.lblTax.Name = "lblTax"
        Me.lblTax.Size = New System.Drawing.Size(62, 26)
        Me.lblTax.TabIndex = 3545
        Me.lblTax.Text = "Tax ()%"
        '
        'txtTax
        '
        Me.txtTax.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.txtTax.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtTax.Enabled = False
        Me.txtTax.Font = New System.Drawing.Font("Pyidaungsu", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTax.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.txtTax.Location = New System.Drawing.Point(118, 144)
        Me.txtTax.Name = "txtTax"
        Me.txtTax.Size = New System.Drawing.Size(202, 44)
        Me.txtTax.TabIndex = 3
        Me.txtTax.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtSCName
        '
        Me.txtSCName.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.txtSCName.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtSCName.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSCName.ForeColor = System.Drawing.Color.Black
        Me.txtSCName.Location = New System.Drawing.Point(227, 31)
        Me.txtSCName.Name = "txtSCName"
        Me.txtSCName.Size = New System.Drawing.Size(240, 26)
        Me.txtSCName.TabIndex = 3556
        Me.txtSCName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtFOC
        '
        Me.txtFOC.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.txtFOC.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtFOC.Font = New System.Drawing.Font("Pyidaungsu", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtFOC.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.txtFOC.Location = New System.Drawing.Point(221, 83)
        Me.txtFOC.Name = "txtFOC"
        Me.txtFOC.Size = New System.Drawing.Size(99, 44)
        Me.txtFOC.TabIndex = 2
        Me.txtFOC.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Button1
        '
        Me.Button1.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.Location = New System.Drawing.Point(409, 146)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(35, 40)
        Me.Button1.TabIndex = 3557
        Me.Button1.Text = "P*"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'PictureBox1
        '
        Me.PictureBox1.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.close
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox1.Location = New System.Drawing.Point(623, 12)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(25, 25)
        Me.PictureBox1.TabIndex = 3558
        Me.PictureBox1.TabStop = False
        '
        'Button2
        '
        Me.Button2.BackColor = System.Drawing.Color.White
        Me.Button2.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.sale_credit_sale
        Me.Button2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button2.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button2.ForeColor = System.Drawing.Color.White
        Me.Button2.Location = New System.Drawing.Point(166, 449)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(388, 46)
        Me.Button2.TabIndex = 15
        Me.Button2.Text = "ငွေရှင်းမည်"
        Me.Button2.UseVisualStyleBackColor = False
        '
        'TextBox1
        '
        Me.TextBox1.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.TextBox1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TextBox1.Enabled = False
        Me.TextBox1.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.TextBox1.Location = New System.Drawing.Point(13, 4)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(118, 33)
        Me.TextBox1.TabIndex = 3559
        Me.TextBox1.Text = "အကြွေးရောင်း"
        '
        'FrmSaleCustomer
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(660, 520)
        Me.Controls.Add(Me.TextBox1)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.txtFOC)
        Me.Controls.Add(Me.txtSCName)
        Me.Controls.Add(Me.lblTax)
        Me.Controls.Add(Me.txtTax)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.chkPrint)
        Me.Controls.Add(Me.PnlDueDate)
        Me.Controls.Add(Me.txtLimit)
        Me.Controls.Add(Me.lblBankAcc)
        Me.Controls.Add(Me.chkPrvAmt)
        Me.Controls.Add(Me.cboBankAcc)
        Me.Controls.Add(Me.txtTotalRemain)
        Me.Controls.Add(Me.lblTotalRemain)
        Me.Controls.Add(Me.txtRemain)
        Me.Controls.Add(Me.txtTotal)
        Me.Controls.Add(Me.txtPrvReamin)
        Me.Controls.Add(Me.lblRemain)
        Me.Controls.Add(Me.txtSubTotal)
        Me.Controls.Add(Me.txtCash)
        Me.Controls.Add(Me.lblCash)
        Me.Controls.Add(Me.lblPrvReamin)
        Me.Controls.Add(Me.lblTotal)
        Me.Controls.Add(Me.txtDisP)
        Me.Controls.Add(Me.txtAddress)
        Me.Controls.Add(Me.lblSubTotal)
        Me.Controls.Add(Me.txtPhNo)
        Me.Controls.Add(Me.lblDisc)
        Me.Controls.Add(Me.txtDiscount)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.txtVNo)
        Me.DoubleBuffered = True
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmSaleCustomer"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "ဖေါက်သည်ဖြင့် အရောင်းစာရင်းသွင်းရန်"
        Me.PnlDueDate.ResumeLayout(False)
        Me.PnlDueDate.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblTotalRemain As Label
    Friend WithEvents lblRemain As Label
    Friend WithEvents txtCash As TextBox
    Friend WithEvents lblCash As Label
    Friend WithEvents lblTotal As Label
    Friend WithEvents lblDisc As Label
    Friend WithEvents txtDiscount As TextBox
    Friend WithEvents lblSubTotal As Label
    Friend WithEvents lblPrvReamin As Label
    Friend WithEvents txtVNo As TextBox
    Friend WithEvents txtAddress As TextBox
    Friend WithEvents txtPhNo As TextBox
    Friend WithEvents cboBankAcc As ComboBox
    Friend WithEvents chkPrint As CheckBox
    Friend WithEvents chkPrvAmt As CheckBox
    Friend WithEvents txtDisP As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents txtLimit As Label
    Friend WithEvents txtSubTotal As TextBox
    Friend WithEvents txtPrvReamin As TextBox
    Friend WithEvents txtTotal As TextBox
    Friend WithEvents txtRemain As TextBox
    Friend WithEvents txtTotalRemain As TextBox
    Friend WithEvents Button2 As Button
    Friend WithEvents lblBankAcc As Label
    Friend WithEvents PnlDueDate As Panel
    Friend WithEvents Label14 As Label
    Friend WithEvents chkDueDate As CheckBox
    Friend WithEvents txtYear As TextBox
    Friend WithEvents txtMonth As TextBox
    Friend WithEvents txtDay As TextBox
    Friend WithEvents lblTax As Label
    Friend WithEvents txtTax As TextBox
    Friend WithEvents txtSCName As TextBox
    Friend WithEvents txtFOC As TextBox
    Friend WithEvents Button1 As Button
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents TextBox1 As TextBox
End Class
