<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmPurchaseBySuppliervb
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmPurchaseBySuppliervb))
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.cboSeller = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.txtSCName = New System.Windows.Forms.ComboBox()
        Me.lblCDetails = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.txtSubTotal = New System.Windows.Forms.TextBox()
        Me.lblSubTotal = New System.Windows.Forms.Label()
        Me.txtDiscount = New System.Windows.Forms.TextBox()
        Me.lblDisc = New System.Windows.Forms.Label()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.txtTotal = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtCash = New System.Windows.Forms.TextBox()
        Me.lbl_Cash = New System.Windows.Forms.Label()
        Me.cboBankAcc = New System.Windows.Forms.ComboBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtTotalRemain = New System.Windows.Forms.TextBox()
        Me.lbl_TotalRem = New System.Windows.Forms.Label()
        Me.txtAddress = New System.Windows.Forms.TextBox()
        Me.txtPhNo = New System.Windows.Forms.TextBox()
        Me.txtFOC = New System.Windows.Forms.TextBox()
        Me.txtRemain = New System.Windows.Forms.TextBox()
        Me.txtRemKs = New System.Windows.Forms.TextBox()
        Me.chkPrint = New System.Windows.Forms.CheckBox()
        Me.txtDisP = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.chkPrvAmt = New System.Windows.Forms.CheckBox()
        Me.lbl_Rem = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.Panel1.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel4.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.White
        Me.Panel1.Controls.Add(Me.cboSeller)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.PictureBox1)
        Me.Panel1.Controls.Add(Me.txtSCName)
        Me.Panel1.Controls.Add(Me.lblCDetails)
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Location = New System.Drawing.Point(448, 138)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(438, 302)
        Me.Panel1.TabIndex = 3616
        '
        'cboSeller
        '
        Me.cboSeller.BackColor = System.Drawing.Color.White
        Me.cboSeller.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboSeller.ForeColor = System.Drawing.Color.Black
        Me.cboSeller.FormattingEnabled = True
        Me.cboSeller.Items.AddRange(New Object() {"Retails (F10)", "Wholesales 1", "Wholesales 2", "Wholesales 3"})
        Me.cboSeller.Location = New System.Drawing.Point(160, 185)
        Me.cboSeller.Name = "cboSeller"
        Me.cboSeller.Size = New System.Drawing.Size(173, 41)
        Me.cboSeller.TabIndex = 3649
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(43, 192)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(110, 30)
        Me.Label1.TabIndex = 3648
        Me.Label1.Text = "ဝန်ထမ်းအမည်"
        '
        'PictureBox1
        '
        Me.PictureBox1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.PictureBox1.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.Plus_7_2026
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PictureBox1.Location = New System.Drawing.Point(337, 41)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(25, 25)
        Me.PictureBox1.TabIndex = 3647
        Me.PictureBox1.TabStop = False
        '
        'txtSCName
        '
        Me.txtSCName.BackColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.txtSCName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.txtSCName.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSCName.ForeColor = System.Drawing.Color.Black
        Me.txtSCName.FormattingEnabled = True
        Me.txtSCName.Items.AddRange(New Object() {"Retails (F10)", "Wholesales 1", "Wholesales 2", "Wholesales 3"})
        Me.txtSCName.Location = New System.Drawing.Point(160, 33)
        Me.txtSCName.Name = "txtSCName"
        Me.txtSCName.Size = New System.Drawing.Size(173, 41)
        Me.txtSCName.TabIndex = 3646
        '
        'lblCDetails
        '
        Me.lblCDetails.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCDetails.ForeColor = System.Drawing.Color.Black
        Me.lblCDetails.Location = New System.Drawing.Point(30, 95)
        Me.lblCDetails.Name = "lblCDetails"
        Me.lblCDetails.Size = New System.Drawing.Size(303, 63)
        Me.lblCDetails.TabIndex = 3645
        Me.lblCDetails.Text = "."
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(145, Byte), Integer), CType(CType(145, Byte), Integer))
        Me.Label4.Location = New System.Drawing.Point(63, 38)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(90, 30)
        Me.Label4.TabIndex = 3644
        Me.Label4.Text = "ကုန်သွင်းသူ"
        '
        'Panel4
        '
        Me.Panel4.BackColor = System.Drawing.Color.White
        Me.Panel4.Controls.Add(Me.txtSubTotal)
        Me.Panel4.Controls.Add(Me.lblSubTotal)
        Me.Panel4.Controls.Add(Me.txtDiscount)
        Me.Panel4.Controls.Add(Me.lblDisc)
        Me.Panel4.Location = New System.Drawing.Point(448, 1)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(438, 131)
        Me.Panel4.TabIndex = 3615
        '
        'txtSubTotal
        '
        Me.txtSubTotal.BackColor = System.Drawing.Color.White
        Me.txtSubTotal.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtSubTotal.Enabled = False
        Me.txtSubTotal.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSubTotal.Location = New System.Drawing.Point(168, 23)
        Me.txtSubTotal.Name = "txtSubTotal"
        Me.txtSubTotal.Size = New System.Drawing.Size(165, 33)
        Me.txtSubTotal.TabIndex = 3636
        Me.txtSubTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblSubTotal
        '
        Me.lblSubTotal.AutoSize = True
        Me.lblSubTotal.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSubTotal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.lblSubTotal.Location = New System.Drawing.Point(72, 24)
        Me.lblSubTotal.Name = "lblSubTotal"
        Me.lblSubTotal.Size = New System.Drawing.Size(81, 30)
        Me.lblSubTotal.TabIndex = 3625
        Me.lblSubTotal.Text = "ကျသင့်ငွေ"
        '
        'txtDiscount
        '
        Me.txtDiscount.BackColor = System.Drawing.Color.White
        Me.txtDiscount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDiscount.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDiscount.Location = New System.Drawing.Point(168, 76)
        Me.txtDiscount.Name = "txtDiscount"
        Me.txtDiscount.Size = New System.Drawing.Size(165, 40)
        Me.txtDiscount.TabIndex = 3627
        Me.txtDiscount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblDisc
        '
        Me.lblDisc.AutoSize = True
        Me.lblDisc.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDisc.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.lblDisc.Location = New System.Drawing.Point(78, 81)
        Me.lblDisc.Name = "lblDisc"
        Me.lblDisc.Size = New System.Drawing.Size(75, 30)
        Me.lblDisc.TabIndex = 3626
        Me.lblDisc.Text = "Discount"
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.White
        Me.Panel3.Controls.Add(Me.txtTotal)
        Me.Panel3.Controls.Add(Me.Label6)
        Me.Panel3.Controls.Add(Me.txtCash)
        Me.Panel3.Controls.Add(Me.lbl_Cash)
        Me.Panel3.Controls.Add(Me.cboBankAcc)
        Me.Panel3.Controls.Add(Me.Label7)
        Me.Panel3.Controls.Add(Me.txtTotalRemain)
        Me.Panel3.Controls.Add(Me.lbl_TotalRem)
        Me.Panel3.Location = New System.Drawing.Point(3, 1)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(438, 439)
        Me.Panel3.TabIndex = 3614
        '
        'txtTotal
        '
        Me.txtTotal.BackColor = System.Drawing.Color.White
        Me.txtTotal.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtTotal.Enabled = False
        Me.txtTotal.Font = New System.Drawing.Font("Pyidaungsu", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTotal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(107, Byte), Integer))
        Me.txtTotal.Location = New System.Drawing.Point(182, 38)
        Me.txtTotal.Name = "txtTotal"
        Me.txtTotal.Size = New System.Drawing.Size(165, 47)
        Me.txtTotal.TabIndex = 3638
        Me.txtTotal.Text = "0"
        Me.txtTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.Black
        Me.Label6.Location = New System.Drawing.Point(94, 52)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(81, 30)
        Me.Label6.TabIndex = 3619
        Me.Label6.Text = "ပေးချေရန်"
        '
        'txtCash
        '
        Me.txtCash.BackColor = System.Drawing.Color.White
        Me.txtCash.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCash.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCash.ForeColor = System.Drawing.Color.Black
        Me.txtCash.Location = New System.Drawing.Point(182, 144)
        Me.txtCash.Name = "txtCash"
        Me.txtCash.Size = New System.Drawing.Size(165, 40)
        Me.txtCash.TabIndex = 3621
        Me.txtCash.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lbl_Cash
        '
        Me.lbl_Cash.AutoSize = True
        Me.lbl_Cash.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_Cash.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(145, Byte), Integer), CType(CType(145, Byte), Integer))
        Me.lbl_Cash.Location = New System.Drawing.Point(97, 147)
        Me.lbl_Cash.Name = "lbl_Cash"
        Me.lbl_Cash.Size = New System.Drawing.Size(78, 30)
        Me.lbl_Cash.TabIndex = 3620
        Me.lbl_Cash.Text = "စရံပေးငွေ"
        '
        'cboBankAcc
        '
        Me.cboBankAcc.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboBankAcc.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboBankAcc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboBankAcc.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboBankAcc.ForeColor = System.Drawing.Color.Black
        Me.cboBankAcc.FormattingEnabled = True
        Me.cboBankAcc.Location = New System.Drawing.Point(182, 233)
        Me.cboBankAcc.Name = "cboBankAcc"
        Me.cboBankAcc.Size = New System.Drawing.Size(165, 41)
        Me.cboBankAcc.TabIndex = 3617
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(145, Byte), Integer), CType(CType(145, Byte), Integer))
        Me.Label7.Location = New System.Drawing.Point(85, 237)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(90, 30)
        Me.Label7.TabIndex = 3624
        Me.Label7.Text = "Cash/Bank"
        '
        'txtTotalRemain
        '
        Me.txtTotalRemain.BackColor = System.Drawing.Color.White
        Me.txtTotalRemain.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtTotalRemain.Enabled = False
        Me.txtTotalRemain.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTotalRemain.ForeColor = System.Drawing.Color.Black
        Me.txtTotalRemain.Location = New System.Drawing.Point(182, 317)
        Me.txtTotalRemain.Name = "txtTotalRemain"
        Me.txtTotalRemain.Size = New System.Drawing.Size(165, 33)
        Me.txtTotalRemain.TabIndex = 3640
        Me.txtTotalRemain.Text = "0"
        Me.txtTotalRemain.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lbl_TotalRem
        '
        Me.lbl_TotalRem.AutoSize = True
        Me.lbl_TotalRem.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_TotalRem.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(145, Byte), Integer), CType(CType(145, Byte), Integer))
        Me.lbl_TotalRem.Location = New System.Drawing.Point(28, 317)
        Me.lbl_TotalRem.Name = "lbl_TotalRem"
        Me.lbl_TotalRem.Size = New System.Drawing.Size(147, 30)
        Me.lbl_TotalRem.TabIndex = 3623
        Me.lbl_TotalRem.Text = "ပေးရန်ကျန်စုစုပေါင်း"
        '
        'txtAddress
        '
        Me.txtAddress.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAddress.Location = New System.Drawing.Point(1003, 91)
        Me.txtAddress.Name = "txtAddress"
        Me.txtAddress.Size = New System.Drawing.Size(25, 28)
        Me.txtAddress.TabIndex = 3632
        Me.txtAddress.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtAddress.Visible = False
        '
        'txtPhNo
        '
        Me.txtPhNo.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPhNo.Location = New System.Drawing.Point(1003, 125)
        Me.txtPhNo.Name = "txtPhNo"
        Me.txtPhNo.Size = New System.Drawing.Size(25, 28)
        Me.txtPhNo.TabIndex = 3631
        Me.txtPhNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtPhNo.Visible = False
        '
        'txtFOC
        '
        Me.txtFOC.BackColor = System.Drawing.Color.White
        Me.txtFOC.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtFOC.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtFOC.Location = New System.Drawing.Point(1003, 247)
        Me.txtFOC.Name = "txtFOC"
        Me.txtFOC.Size = New System.Drawing.Size(140, 40)
        Me.txtFOC.TabIndex = 3641
        Me.txtFOC.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtFOC.Visible = False
        '
        'txtRemain
        '
        Me.txtRemain.BackColor = System.Drawing.Color.White
        Me.txtRemain.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtRemain.Enabled = False
        Me.txtRemain.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRemain.ForeColor = System.Drawing.Color.Black
        Me.txtRemain.Location = New System.Drawing.Point(991, 467)
        Me.txtRemain.Name = "txtRemain"
        Me.txtRemain.Size = New System.Drawing.Size(130, 26)
        Me.txtRemain.TabIndex = 3639
        Me.txtRemain.Text = "0"
        Me.txtRemain.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtRemKs
        '
        Me.txtRemKs.BackColor = System.Drawing.Color.White
        Me.txtRemKs.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtRemKs.Enabled = False
        Me.txtRemKs.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.txtRemKs.ForeColor = System.Drawing.Color.Black
        Me.txtRemKs.Location = New System.Drawing.Point(991, 517)
        Me.txtRemKs.Name = "txtRemKs"
        Me.txtRemKs.Size = New System.Drawing.Size(130, 26)
        Me.txtRemKs.TabIndex = 3637
        Me.txtRemKs.Text = "0"
        Me.txtRemKs.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'chkPrint
        '
        Me.chkPrint.AutoSize = True
        Me.chkPrint.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkPrint.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.chkPrint.Location = New System.Drawing.Point(23, 450)
        Me.chkPrint.Name = "chkPrint"
        Me.chkPrint.Size = New System.Drawing.Size(67, 34)
        Me.chkPrint.TabIndex = 3633
        Me.chkPrint.Text = "Print"
        Me.chkPrint.UseVisualStyleBackColor = True
        '
        'txtDisP
        '
        Me.txtDisP.BackColor = System.Drawing.Color.White
        Me.txtDisP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDisP.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDisP.Location = New System.Drawing.Point(1010, 337)
        Me.txtDisP.Name = "txtDisP"
        Me.txtDisP.Size = New System.Drawing.Size(62, 40)
        Me.txtDisP.TabIndex = 3628
        Me.txtDisP.Text = "0"
        Me.txtDisP.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtDisP.Visible = False
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.Label9.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label9.Location = New System.Drawing.Point(1078, 344)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(24, 26)
        Me.Label9.TabIndex = 3629
        Me.Label9.Text = "%"
        Me.Label9.Visible = False
        '
        'chkPrvAmt
        '
        Me.chkPrvAmt.AutoSize = True
        Me.chkPrvAmt.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkPrvAmt.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.chkPrvAmt.Location = New System.Drawing.Point(949, 397)
        Me.chkPrvAmt.Name = "chkPrvAmt"
        Me.chkPrvAmt.Size = New System.Drawing.Size(259, 56)
        Me.chkPrvAmt.TabIndex = 3634
        Me.chkPrvAmt.Text = "ဘောင်ချာတွင် ယခင်ကျန်ငွေကို သင့်ငွေ" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "တွင်ပေါင်းထည့်မည်"
        Me.chkPrvAmt.UseVisualStyleBackColor = True
        Me.chkPrvAmt.Visible = False
        '
        'lbl_Rem
        '
        Me.lbl_Rem.AutoSize = True
        Me.lbl_Rem.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.lbl_Rem.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(145, Byte), Integer), CType(CType(145, Byte), Integer))
        Me.lbl_Rem.Location = New System.Drawing.Point(925, 467)
        Me.lbl_Rem.Name = "lbl_Rem"
        Me.lbl_Rem.Size = New System.Drawing.Size(57, 26)
        Me.lbl_Rem.TabIndex = 3622
        Me.lbl_Rem.Text = "ကျန်ငွေ"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(145, Byte), Integer), CType(CType(145, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(891, 517)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(91, 26)
        Me.Label3.TabIndex = 3618
        Me.Label3.Text = "ယခင်ကျန်ငွေ"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(1005, 222)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(38, 26)
        Me.Label2.TabIndex = 3642
        Me.Label2.Text = "FOC"
        Me.Label2.Visible = False
        '
        'Button4
        '
        Me.Button4.BackColor = System.Drawing.Color.Transparent
        Me.Button4.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.btn_7_2026
        Me.Button4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button4.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.Button4.Location = New System.Drawing.Point(351, 451)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(189, 50)
        Me.Button4.TabIndex = 7
        Me.Button4.Text = "OK"
        Me.Button4.UseVisualStyleBackColor = False
        '
        'FrmPurchaseBySuppliervb
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 26.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(887, 511)
        Me.Controls.Add(Me.Button4)
        Me.Controls.Add(Me.txtAddress)
        Me.Controls.Add(Me.txtPhNo)
        Me.Controls.Add(Me.txtFOC)
        Me.Controls.Add(Me.txtRemain)
        Me.Controls.Add(Me.txtRemKs)
        Me.Controls.Add(Me.chkPrint)
        Me.Controls.Add(Me.txtDisP)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.chkPrvAmt)
        Me.Controls.Add(Me.lbl_Rem)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Panel4)
        Me.Controls.Add(Me.Panel3)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmPurchaseBySuppliervb"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Credit Purchase"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel4.ResumeLayout(False)
        Me.Panel4.PerformLayout()
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label4 As Label
    Friend WithEvents txtAddress As TextBox
    Friend WithEvents txtPhNo As TextBox
    Friend WithEvents Button4 As Button
    Friend WithEvents txtFOC As TextBox
    Friend WithEvents txtTotalRemain As TextBox
    Friend WithEvents txtRemain As TextBox
    Friend WithEvents txtTotal As TextBox
    Friend WithEvents txtRemKs As TextBox
    Friend WithEvents txtSubTotal As TextBox
    Friend WithEvents cboBankAcc As ComboBox
    Friend WithEvents chkPrint As CheckBox
    Friend WithEvents txtCash As TextBox
    Friend WithEvents txtDisP As TextBox
    Friend WithEvents txtDiscount As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents chkPrvAmt As CheckBox
    Friend WithEvents Label7 As Label
    Friend WithEvents lbl_TotalRem As Label
    Friend WithEvents lbl_Rem As Label
    Friend WithEvents lbl_Cash As Label
    Friend WithEvents lblSubTotal As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents lblDisc As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents lblCDetails As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents txtSCName As ComboBox
    Friend WithEvents cboSeller As ComboBox
    Friend WithEvents Label1 As Label
End Class
