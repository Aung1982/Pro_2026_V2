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
        Me.txtPrvAmt = New System.Windows.Forms.TextBox()
        Me.lblPrvAmt = New System.Windows.Forms.Label()
        Me.lblSubTotal = New System.Windows.Forms.Label()
        Me.txtAddress = New System.Windows.Forms.TextBox()
        Me.txtPhNo = New System.Windows.Forms.TextBox()
        Me.lblRemain = New System.Windows.Forms.Label()
        Me.txtRemain = New System.Windows.Forms.TextBox()
        Me.txtTotal = New System.Windows.Forms.TextBox()
        Me.txtDiscount = New System.Windows.Forms.TextBox()
        Me.lblTotal = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.btnOption = New System.Windows.Forms.PictureBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.cboSeller = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.lblPoint = New System.Windows.Forms.Label()
        Me.txtPoint = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.lblCDetails = New System.Windows.Forms.Label()
        Me.txtSCName = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.ChkDisPercent = New System.Windows.Forms.CheckBox()
        Me.txtSubTotal = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.GroupBox1.SuspendLayout()
        CType(Me.btnOption, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel3.SuspendLayout()
        Me.Panel1.SuspendLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel4.SuspendLayout()
        Me.SuspendLayout()
        '
        'chkPrint
        '
        Me.chkPrint.AutoSize = True
        Me.chkPrint.BackColor = System.Drawing.Color.Transparent
        Me.chkPrint.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkPrint.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.chkPrint.Location = New System.Drawing.Point(38, 457)
        Me.chkPrint.Name = "chkPrint"
        Me.chkPrint.Size = New System.Drawing.Size(67, 34)
        Me.chkPrint.TabIndex = 3508
        Me.chkPrint.Text = "Print"
        Me.chkPrint.UseVisualStyleBackColor = False
        '
        'chkPickDeli
        '
        Me.chkPickDeli.AutoSize = True
        Me.chkPickDeli.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkPickDeli.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.chkPickDeli.Location = New System.Drawing.Point(170, 333)
        Me.chkPickDeli.Name = "chkPickDeli"
        Me.chkPickDeli.Size = New System.Drawing.Size(123, 34)
        Me.chkPickDeli.TabIndex = 13
        Me.chkPickDeli.Text = "Pick Delivery"
        Me.chkPickDeli.UseVisualStyleBackColor = True
        '
        'lblDeliRemark
        '
        Me.lblDeliRemark.AutoSize = True
        Me.lblDeliRemark.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDeliRemark.ForeColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.lblDeliRemark.Location = New System.Drawing.Point(83, 277)
        Me.lblDeliRemark.Name = "lblDeliRemark"
        Me.lblDeliRemark.Size = New System.Drawing.Size(72, 30)
        Me.lblDeliRemark.TabIndex = 3538
        Me.lblDeliRemark.Text = "မှတ်ချက်"
        '
        'txtDeliRemark
        '
        Me.txtDeliRemark.BackColor = System.Drawing.Color.White
        Me.txtDeliRemark.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDeliRemark.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDeliRemark.ForeColor = System.Drawing.Color.Black
        Me.txtDeliRemark.Location = New System.Drawing.Point(160, 274)
        Me.txtDeliRemark.Name = "txtDeliRemark"
        Me.txtDeliRemark.Size = New System.Drawing.Size(165, 37)
        Me.txtDeliRemark.TabIndex = 3
        '
        'lblDeliMen
        '
        Me.lblDeliMen.AutoSize = True
        Me.lblDeliMen.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDeliMen.ForeColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.lblDeliMen.Location = New System.Drawing.Point(58, 207)
        Me.lblDeliMen.Name = "lblDeliMen"
        Me.lblDeliMen.Size = New System.Drawing.Size(97, 30)
        Me.lblDeliMen.TabIndex = 3534
        Me.lblDeliMen.Text = "Rider Name"
        '
        'cboDeliMen
        '
        Me.cboDeliMen.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboDeliMen.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboDeliMen.BackColor = System.Drawing.Color.White
        Me.cboDeliMen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboDeliMen.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboDeliMen.ForeColor = System.Drawing.Color.Black
        Me.cboDeliMen.FormattingEnabled = True
        Me.cboDeliMen.Location = New System.Drawing.Point(160, 202)
        Me.cboDeliMen.Name = "cboDeliMen"
        Me.cboDeliMen.Size = New System.Drawing.Size(165, 38)
        Me.cboDeliMen.TabIndex = 2
        '
        'lblDeli
        '
        Me.lblDeli.AutoSize = True
        Me.lblDeli.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblDeli.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDeli.ForeColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.lblDeli.Location = New System.Drawing.Point(39, 136)
        Me.lblDeli.Name = "lblDeli"
        Me.lblDeli.Size = New System.Drawing.Size(116, 30)
        Me.lblDeli.TabIndex = 3532
        Me.lblDeli.Text = "Delivery Name"
        '
        'cboDeli
        '
        Me.cboDeli.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboDeli.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboDeli.BackColor = System.Drawing.Color.White
        Me.cboDeli.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboDeli.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboDeli.ForeColor = System.Drawing.Color.Black
        Me.cboDeli.FormattingEnabled = True
        Me.cboDeli.Location = New System.Drawing.Point(160, 132)
        Me.cboDeli.Name = "cboDeli"
        Me.cboDeli.Size = New System.Drawing.Size(165, 38)
        Me.cboDeli.TabIndex = 1
        '
        'lblTotalRemain
        '
        Me.lblTotalRemain.AutoSize = True
        Me.lblTotalRemain.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalRemain.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblTotalRemain.Location = New System.Drawing.Point(41, 195)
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
        Me.txtTotalRemain.Location = New System.Drawing.Point(152, 186)
        Me.txtTotalRemain.Name = "txtTotalRemain"
        Me.txtTotalRemain.Size = New System.Drawing.Size(202, 44)
        Me.txtTotalRemain.TabIndex = 10
        Me.txtTotalRemain.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtPrvAmt
        '
        Me.txtPrvAmt.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.txtPrvAmt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPrvAmt.Enabled = False
        Me.txtPrvAmt.Font = New System.Drawing.Font("Pyidaungsu", 15.75!)
        Me.txtPrvAmt.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.txtPrvAmt.Location = New System.Drawing.Point(152, 40)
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
        Me.lblPrvAmt.Location = New System.Drawing.Point(43, 49)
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
        'txtAddress
        '
        Me.txtAddress.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAddress.Location = New System.Drawing.Point(385, 40)
        Me.txtAddress.Name = "txtAddress"
        Me.txtAddress.Size = New System.Drawing.Size(25, 28)
        Me.txtAddress.TabIndex = 3522
        Me.txtAddress.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtAddress.Visible = False
        '
        'txtPhNo
        '
        Me.txtPhNo.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPhNo.Location = New System.Drawing.Point(385, 74)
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
        Me.lblRemain.Location = New System.Drawing.Point(41, 146)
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
        Me.txtRemain.Location = New System.Drawing.Point(152, 137)
        Me.txtRemain.Name = "txtRemain"
        Me.txtRemain.Size = New System.Drawing.Size(202, 44)
        Me.txtRemain.TabIndex = 9
        Me.txtRemain.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtTotal
        '
        Me.txtTotal.BackColor = System.Drawing.Color.White
        Me.txtTotal.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtTotal.Enabled = False
        Me.txtTotal.Font = New System.Drawing.Font("Pyidaungsu", 26.25!, System.Drawing.FontStyle.Bold)
        Me.txtTotal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(107, Byte), Integer))
        Me.txtTotal.Location = New System.Drawing.Point(160, 26)
        Me.txtTotal.Name = "txtTotal"
        Me.txtTotal.Size = New System.Drawing.Size(165, 61)
        Me.txtTotal.TabIndex = 4
        Me.txtTotal.Text = "1000"
        Me.txtTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtDiscount
        '
        Me.txtDiscount.BackColor = System.Drawing.Color.White
        Me.txtDiscount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDiscount.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDiscount.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.txtDiscount.Location = New System.Drawing.Point(144, 79)
        Me.txtDiscount.Name = "txtDiscount"
        Me.txtDiscount.Size = New System.Drawing.Size(173, 40)
        Me.txtDiscount.TabIndex = 1
        Me.txtDiscount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblTotal
        '
        Me.lblTotal.AutoSize = True
        Me.lblTotal.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.lblTotal.Location = New System.Drawing.Point(74, 43)
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.Size = New System.Drawing.Size(81, 30)
        Me.lblTotal.TabIndex = 3511
        Me.lblTotal.Text = "ပေးချေရန်"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.lblPrvAmt)
        Me.GroupBox1.Controls.Add(Me.txtPrvAmt)
        Me.GroupBox1.Controls.Add(Me.txtRemain)
        Me.GroupBox1.Controls.Add(Me.lblRemain)
        Me.GroupBox1.Controls.Add(Me.txtTotalRemain)
        Me.GroupBox1.Controls.Add(Me.lblTotalRemain)
        Me.GroupBox1.Controls.Add(Me.txtAddress)
        Me.GroupBox1.Controls.Add(Me.txtPhNo)
        Me.GroupBox1.Location = New System.Drawing.Point(1097, 120)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(467, 235)
        Me.GroupBox1.TabIndex = 3561
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Visible = False
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.Transparent
        Me.Button1.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.btn_7_2026
        Me.Button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button1.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.Button1.Location = New System.Drawing.Point(351, 449)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(189, 50)
        Me.Button1.TabIndex = 4
        Me.Button1.Text = "OK"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'btnOption
        '
        Me.btnOption.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnOption.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.Plus_7_2026
        Me.btnOption.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnOption.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnOption.Location = New System.Drawing.Point(330, 137)
        Me.btnOption.Name = "btnOption"
        Me.btnOption.Size = New System.Drawing.Size(25, 25)
        Me.btnOption.TabIndex = 3564
        Me.btnOption.TabStop = False
        '
        'PictureBox1
        '
        Me.PictureBox1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.PictureBox1.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.Plus_7_2026
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PictureBox1.Location = New System.Drawing.Point(330, 210)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(25, 25)
        Me.PictureBox1.TabIndex = 3565
        Me.PictureBox1.TabStop = False
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.White
        Me.Panel3.Controls.Add(Me.txtTotal)
        Me.Panel3.Controls.Add(Me.chkPickDeli)
        Me.Panel3.Controls.Add(Me.PictureBox1)
        Me.Panel3.Controls.Add(Me.lblTotal)
        Me.Panel3.Controls.Add(Me.btnOption)
        Me.Panel3.Controls.Add(Me.cboDeliMen)
        Me.Panel3.Controls.Add(Me.lblDeliRemark)
        Me.Panel3.Controls.Add(Me.cboDeli)
        Me.Panel3.Controls.Add(Me.txtDeliRemark)
        Me.Panel3.Controls.Add(Me.lblDeli)
        Me.Panel3.Controls.Add(Me.lblDeliMen)
        Me.Panel3.Location = New System.Drawing.Point(3, 1)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(438, 439)
        Me.Panel3.TabIndex = 3592
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.White
        Me.Panel1.Controls.Add(Me.PictureBox2)
        Me.Panel1.Controls.Add(Me.cboSeller)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.lblPoint)
        Me.Panel1.Controls.Add(Me.txtPoint)
        Me.Panel1.Controls.Add(Me.Label5)
        Me.Panel1.Controls.Add(Me.lblCDetails)
        Me.Panel1.Controls.Add(Me.txtSCName)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Location = New System.Drawing.Point(448, 138)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(438, 302)
        Me.Panel1.TabIndex = 3614
        '
        'PictureBox2
        '
        Me.PictureBox2.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.PictureBox2.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.Plus_7_2026
        Me.PictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PictureBox2.Location = New System.Drawing.Point(327, 27)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(25, 25)
        Me.PictureBox2.TabIndex = 3608
        Me.PictureBox2.TabStop = False
        '
        'cboSeller
        '
        Me.cboSeller.BackColor = System.Drawing.Color.White
        Me.cboSeller.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboSeller.ForeColor = System.Drawing.Color.Black
        Me.cboSeller.FormattingEnabled = True
        Me.cboSeller.Items.AddRange(New Object() {"Retails (F10)", "Wholesales 1", "Wholesales 2", "Wholesales 3"})
        Me.cboSeller.Location = New System.Drawing.Point(147, 206)
        Me.cboSeller.Name = "cboSeller"
        Me.cboSeller.Size = New System.Drawing.Size(173, 38)
        Me.cboSeller.TabIndex = 3528
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(24, 213)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(117, 30)
        Me.Label2.TabIndex = 3527
        Me.Label2.Text = "ရောင်းသူအမည်"
        '
        'lblPoint
        '
        Me.lblPoint.AutoSize = True
        Me.lblPoint.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPoint.ForeColor = System.Drawing.Color.Black
        Me.lblPoint.Location = New System.Drawing.Point(327, 142)
        Me.lblPoint.Name = "lblPoint"
        Me.lblPoint.Size = New System.Drawing.Size(57, 30)
        Me.lblPoint.TabIndex = 3526
        Me.lblPoint.Text = "25,000"
        '
        'txtPoint
        '
        Me.txtPoint.BackColor = System.Drawing.Color.White
        Me.txtPoint.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPoint.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPoint.ForeColor = System.Drawing.Color.Black
        Me.txtPoint.Location = New System.Drawing.Point(147, 137)
        Me.txtPoint.Name = "txtPoint"
        Me.txtPoint.Size = New System.Drawing.Size(173, 40)
        Me.txtPoint.TabIndex = 3524
        Me.txtPoint.Text = "0"
        Me.txtPoint.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.Label5.Location = New System.Drawing.Point(50, 142)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(91, 30)
        Me.Label5.TabIndex = 3525
        Me.Label5.Text = "Point Used"
        '
        'lblCDetails
        '
        Me.lblCDetails.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCDetails.ForeColor = System.Drawing.Color.Black
        Me.lblCDetails.Location = New System.Drawing.Point(46, 66)
        Me.lblCDetails.Name = "lblCDetails"
        Me.lblCDetails.Size = New System.Drawing.Size(303, 63)
        Me.lblCDetails.TabIndex = 3523
        Me.lblCDetails.Text = "."
        '
        'txtSCName
        '
        Me.txtSCName.BackColor = System.Drawing.Color.White
        Me.txtSCName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.txtSCName.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSCName.ForeColor = System.Drawing.Color.Black
        Me.txtSCName.FormattingEnabled = True
        Me.txtSCName.Items.AddRange(New Object() {"Retails (F10)", "Wholesales 1", "Wholesales 2", "Wholesales 3"})
        Me.txtSCName.Location = New System.Drawing.Point(147, 19)
        Me.txtSCName.Name = "txtSCName"
        Me.txtSCName.Size = New System.Drawing.Size(173, 38)
        Me.txtSCName.TabIndex = 3522
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(39, 24)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(102, 30)
        Me.Label3.TabIndex = 3521
        Me.Label3.Text = "ဝယ်သူအမည်"
        '
        'Panel4
        '
        Me.Panel4.BackColor = System.Drawing.Color.White
        Me.Panel4.Controls.Add(Me.txtDiscount)
        Me.Panel4.Controls.Add(Me.ChkDisPercent)
        Me.Panel4.Controls.Add(Me.txtSubTotal)
        Me.Panel4.Controls.Add(Me.Label4)
        Me.Panel4.Controls.Add(Me.Label6)
        Me.Panel4.Location = New System.Drawing.Point(448, 1)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(438, 131)
        Me.Panel4.TabIndex = 3613
        '
        'ChkDisPercent
        '
        Me.ChkDisPercent.AutoSize = True
        Me.ChkDisPercent.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ChkDisPercent.Location = New System.Drawing.Point(327, 82)
        Me.ChkDisPercent.Name = "ChkDisPercent"
        Me.ChkDisPercent.Size = New System.Drawing.Size(46, 34)
        Me.ChkDisPercent.TabIndex = 3520
        Me.ChkDisPercent.Text = "%"
        Me.ChkDisPercent.UseVisualStyleBackColor = True
        '
        'txtSubTotal
        '
        Me.txtSubTotal.BackColor = System.Drawing.Color.White
        Me.txtSubTotal.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtSubTotal.Enabled = False
        Me.txtSubTotal.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSubTotal.ForeColor = System.Drawing.Color.Black
        Me.txtSubTotal.Location = New System.Drawing.Point(144, 21)
        Me.txtSubTotal.Name = "txtSubTotal"
        Me.txtSubTotal.Size = New System.Drawing.Size(173, 33)
        Me.txtSubTotal.TabIndex = 3590
        Me.txtSubTotal.Text = "100"
        Me.txtSubTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.Label4.Location = New System.Drawing.Point(60, 22)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(81, 30)
        Me.Label4.TabIndex = 3487
        Me.Label4.Text = "ကျသင့်ငွေ"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.Label6.Location = New System.Drawing.Point(66, 84)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(75, 30)
        Me.Label6.TabIndex = 3487
        Me.Label6.Text = "Discount"
        '
        'FrmDeliSale
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(887, 511)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Panel4)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.chkPrint)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.lblSubTotal)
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
        CType(Me.btnOption, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel4.ResumeLayout(False)
        Me.Panel4.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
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
    Friend WithEvents txtPrvAmt As TextBox
    Friend WithEvents lblPrvAmt As Label
    Friend WithEvents lblSubTotal As Label
    Friend WithEvents txtAddress As TextBox
    Friend WithEvents txtPhNo As TextBox
    Friend WithEvents lblRemain As Label
    Friend WithEvents txtRemain As TextBox
    Friend WithEvents txtTotal As TextBox
    Friend WithEvents txtDiscount As TextBox
    Friend WithEvents lblTotal As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Button1 As Button
    Friend WithEvents btnOption As PictureBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Panel1 As Panel
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents cboSeller As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents lblPoint As Label
    Friend WithEvents txtPoint As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents lblCDetails As Label
    Friend WithEvents txtSCName As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Panel4 As Panel
    Friend WithEvents ChkDisPercent As CheckBox
    Friend WithEvents txtSubTotal As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label6 As Label
End Class
