<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmOpeningProfile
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmOpeningProfile))
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtOrgName = New System.Windows.Forms.TextBox()
        Me.lblLimit = New System.Windows.Forms.Label()
        Me.cboDivision = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.AID = New System.Windows.Forms.TextBox()
        Me.txtLAmt = New System.Windows.Forms.TextBox()
        Me.txtRemark = New System.Windows.Forms.TextBox()
        Me.cboTown = New System.Windows.Forms.ComboBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.txtPhNo = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.txtAddress = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.cboProfile = New System.Windows.Forms.ComboBox()
        Me.ChkConsig = New System.Windows.Forms.CheckBox()
        Me.lblCurSymbol2 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.txtYaAmt = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtOYaAmtF = New System.Windows.Forms.TextBox()
        Me.txtOAmtF = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtPayAmt = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.lblCurSymbol = New System.Windows.Forms.Label()
        Me.pnlSCOpening = New System.Windows.Forms.Panel()
        Me.Panel1.SuspendLayout()
        Me.pnlSCOpening.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.Panel1.Controls.Add(Me.Button2)
        Me.Panel1.Controls.Add(Me.Button1)
        Me.Panel1.Location = New System.Drawing.Point(0, 488)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(562, 72)
        Me.Panel1.TabIndex = 3419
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
        Me.Button2.TabIndex = 16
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
        Me.Button1.TabIndex = 15
        Me.Button1.Text = "OK"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(110, 203)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(98, 26)
        Me.Label3.TabIndex = 3435
        Me.Label3.Text = "တိုင်း/ပြည်နယ်"
        '
        'txtOrgName
        '
        Me.txtOrgName.Location = New System.Drawing.Point(83, 123)
        Me.txtOrgName.Name = "txtOrgName"
        Me.txtOrgName.Size = New System.Drawing.Size(30, 28)
        Me.txtOrgName.TabIndex = 3431
        Me.txtOrgName.Visible = False
        '
        'lblLimit
        '
        Me.lblLimit.AutoSize = True
        Me.lblLimit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLimit.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.lblLimit.Location = New System.Drawing.Point(67, 326)
        Me.lblLimit.Name = "lblLimit"
        Me.lblLimit.Size = New System.Drawing.Size(141, 26)
        Me.lblLimit.TabIndex = 3433
        Me.lblLimit.Text = "အကြွေးကန့်သတ်ချက်"
        '
        'cboDivision
        '
        Me.cboDivision.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboDivision.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboDivision.BackColor = System.Drawing.Color.White
        Me.cboDivision.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboDivision.ForeColor = System.Drawing.Color.Black
        Me.cboDivision.FormattingEnabled = True
        Me.cboDivision.Location = New System.Drawing.Point(213, 199)
        Me.cboDivision.Name = "cboDivision"
        Me.cboDivision.Size = New System.Drawing.Size(165, 34)
        Me.cboDivision.TabIndex = 5
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(130, 245)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(78, 26)
        Me.Label2.TabIndex = 3434
        Me.Label2.Text = "မြို့/မြို့နယ်"
        '
        'AID
        '
        Me.AID.Location = New System.Drawing.Point(54, 129)
        Me.AID.Name = "AID"
        Me.AID.Size = New System.Drawing.Size(30, 28)
        Me.AID.TabIndex = 3430
        Me.AID.Visible = False
        '
        'txtLAmt
        '
        Me.txtLAmt.BackColor = System.Drawing.Color.White
        Me.txtLAmt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtLAmt.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtLAmt.ForeColor = System.Drawing.Color.Black
        Me.txtLAmt.Location = New System.Drawing.Point(213, 323)
        Me.txtLAmt.Name = "txtLAmt"
        Me.txtLAmt.Size = New System.Drawing.Size(165, 33)
        Me.txtLAmt.TabIndex = 8
        Me.txtLAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtRemark
        '
        Me.txtRemark.BackColor = System.Drawing.Color.White
        Me.txtRemark.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRemark.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRemark.ForeColor = System.Drawing.Color.Black
        Me.txtRemark.Location = New System.Drawing.Point(213, 283)
        Me.txtRemark.Name = "txtRemark"
        Me.txtRemark.Size = New System.Drawing.Size(165, 33)
        Me.txtRemark.TabIndex = 7
        '
        'cboTown
        '
        Me.cboTown.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboTown.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboTown.BackColor = System.Drawing.Color.White
        Me.cboTown.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboTown.ForeColor = System.Drawing.Color.Black
        Me.cboTown.FormattingEnabled = True
        Me.cboTown.Location = New System.Drawing.Point(213, 241)
        Me.cboTown.Name = "cboTown"
        Me.cboTown.Size = New System.Drawing.Size(165, 34)
        Me.cboTown.TabIndex = 6
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label15.Location = New System.Drawing.Point(154, 161)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(53, 26)
        Me.Label15.TabIndex = 3429
        Me.Label15.Text = "လိပ်စာ"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label6.Location = New System.Drawing.Point(144, 286)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(64, 26)
        Me.Label6.TabIndex = 3432
        Me.Label6.Text = "မှတ်ချက်"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label14.Location = New System.Drawing.Point(137, 118)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(71, 26)
        Me.Label14.TabIndex = 3428
        Me.Label14.Text = "ဖုန်းနံပါတ်"
        '
        'txtName
        '
        Me.txtName.BackColor = System.Drawing.Color.White
        Me.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtName.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtName.ForeColor = System.Drawing.Color.Black
        Me.txtName.Location = New System.Drawing.Point(213, 73)
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(165, 33)
        Me.txtName.TabIndex = 2
        '
        'txtPhNo
        '
        Me.txtPhNo.BackColor = System.Drawing.Color.White
        Me.txtPhNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPhNo.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPhNo.ForeColor = System.Drawing.Color.Black
        Me.txtPhNo.Location = New System.Drawing.Point(213, 115)
        Me.txtPhNo.Name = "txtPhNo"
        Me.txtPhNo.Size = New System.Drawing.Size(165, 33)
        Me.txtPhNo.TabIndex = 3
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label10.Location = New System.Drawing.Point(158, 76)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(50, 26)
        Me.Label10.TabIndex = 3427
        Me.Label10.Text = "အမည်"
        '
        'txtAddress
        '
        Me.txtAddress.BackColor = System.Drawing.Color.White
        Me.txtAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAddress.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAddress.ForeColor = System.Drawing.Color.Black
        Me.txtAddress.Location = New System.Drawing.Point(213, 158)
        Me.txtAddress.Name = "txtAddress"
        Me.txtAddress.Size = New System.Drawing.Size(165, 33)
        Me.txtAddress.TabIndex = 4
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label4.Location = New System.Drawing.Point(135, 36)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(73, 26)
        Me.Label4.TabIndex = 3437
        Me.Label4.Text = "ရွေးချယ်ပါ"
        '
        'cboProfile
        '
        Me.cboProfile.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboProfile.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboProfile.BackColor = System.Drawing.Color.White
        Me.cboProfile.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboProfile.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboProfile.ForeColor = System.Drawing.Color.Black
        Me.cboProfile.FormattingEnabled = True
        Me.cboProfile.Items.AddRange(New Object() {"Customer", "Supplier", "Delivery", "Other", "ဝန်ထမ်း", "Bank"})
        Me.cboProfile.Location = New System.Drawing.Point(213, 31)
        Me.cboProfile.Name = "cboProfile"
        Me.cboProfile.Size = New System.Drawing.Size(165, 34)
        Me.cboProfile.TabIndex = 1
        '
        'ChkConsig
        '
        Me.ChkConsig.AutoSize = True
        Me.ChkConsig.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ChkConsig.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.ChkConsig.Location = New System.Drawing.Point(213, 443)
        Me.ChkConsig.Name = "ChkConsig"
        Me.ChkConsig.Size = New System.Drawing.Size(184, 30)
        Me.ChkConsig.TabIndex = 11
        Me.ChkConsig.Text = "is Consignment Supplier"
        Me.ChkConsig.UseVisualStyleBackColor = True
        '
        'lblCurSymbol2
        '
        Me.lblCurSymbol2.AutoSize = True
        Me.lblCurSymbol2.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCurSymbol2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.lblCurSymbol2.Location = New System.Drawing.Point(128, 48)
        Me.lblCurSymbol2.Name = "lblCurSymbol2"
        Me.lblCurSymbol2.Size = New System.Drawing.Size(43, 26)
        Me.lblCurSymbol2.TabIndex = 3448
        Me.lblCurSymbol2.Text = "MMK"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label11.Location = New System.Drawing.Point(5, 48)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(27, 26)
        Me.Label11.TabIndex = 3447
        Me.Label11.Text = "Ks"
        '
        'txtYaAmt
        '
        Me.txtYaAmt.BackColor = System.Drawing.Color.White
        Me.txtYaAmt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtYaAmt.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtYaAmt.Location = New System.Drawing.Point(213, 404)
        Me.txtYaAmt.Name = "txtYaAmt"
        Me.txtYaAmt.Size = New System.Drawing.Size(165, 33)
        Me.txtYaAmt.TabIndex = 10
        Me.txtYaAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label5.Location = New System.Drawing.Point(86, 406)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(122, 26)
        Me.Label5.TabIndex = 3444
        Me.Label5.Text = "စာရင်းဖွင့်ရရန်ကျန်"
        '
        'txtOYaAmtF
        '
        Me.txtOYaAmtF.BackColor = System.Drawing.Color.White
        Me.txtOYaAmtF.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtOYaAmtF.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOYaAmtF.Location = New System.Drawing.Point(31, 45)
        Me.txtOYaAmtF.Name = "txtOYaAmtF"
        Me.txtOYaAmtF.Size = New System.Drawing.Size(97, 33)
        Me.txtOYaAmtF.TabIndex = 14
        Me.txtOYaAmtF.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtOAmtF
        '
        Me.txtOAmtF.BackColor = System.Drawing.Color.White
        Me.txtOAmtF.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtOAmtF.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOAmtF.Location = New System.Drawing.Point(31, 3)
        Me.txtOAmtF.Name = "txtOAmtF"
        Me.txtOAmtF.Size = New System.Drawing.Size(97, 33)
        Me.txtOAmtF.TabIndex = 13
        Me.txtOAmtF.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label7.Location = New System.Drawing.Point(73, 365)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(135, 26)
        Me.Label7.TabIndex = 3443
        Me.Label7.Text = "စာရင်းဖွင့်ပေးရန်ကျန်"
        '
        'txtPayAmt
        '
        Me.txtPayAmt.BackColor = System.Drawing.Color.White
        Me.txtPayAmt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPayAmt.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPayAmt.Location = New System.Drawing.Point(213, 362)
        Me.txtPayAmt.Name = "txtPayAmt"
        Me.txtPayAmt.Size = New System.Drawing.Size(165, 33)
        Me.txtPayAmt.TabIndex = 9
        Me.txtPayAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label8.Location = New System.Drawing.Point(5, 6)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(27, 26)
        Me.Label8.TabIndex = 3445
        Me.Label8.Text = "Ks"
        '
        'lblCurSymbol
        '
        Me.lblCurSymbol.AutoSize = True
        Me.lblCurSymbol.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCurSymbol.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.lblCurSymbol.Location = New System.Drawing.Point(128, 6)
        Me.lblCurSymbol.Name = "lblCurSymbol"
        Me.lblCurSymbol.Size = New System.Drawing.Size(43, 26)
        Me.lblCurSymbol.TabIndex = 3446
        Me.lblCurSymbol.Text = "MMK"
        '
        'pnlSCOpening
        '
        Me.pnlSCOpening.Controls.Add(Me.txtOAmtF)
        Me.pnlSCOpening.Controls.Add(Me.lblCurSymbol)
        Me.pnlSCOpening.Controls.Add(Me.lblCurSymbol2)
        Me.pnlSCOpening.Controls.Add(Me.Label8)
        Me.pnlSCOpening.Controls.Add(Me.txtOYaAmtF)
        Me.pnlSCOpening.Controls.Add(Me.Label11)
        Me.pnlSCOpening.Location = New System.Drawing.Point(379, 359)
        Me.pnlSCOpening.Name = "pnlSCOpening"
        Me.pnlSCOpening.Size = New System.Drawing.Size(182, 86)
        Me.pnlSCOpening.TabIndex = 12
        '
        'FrmOpeningProfile
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(561, 560)
        Me.Controls.Add(Me.pnlSCOpening)
        Me.Controls.Add(Me.ChkConsig)
        Me.Controls.Add(Me.txtYaAmt)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.txtPayAmt)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.cboProfile)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txtOrgName)
        Me.Controls.Add(Me.lblLimit)
        Me.Controls.Add(Me.cboDivision)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.AID)
        Me.Controls.Add(Me.txtLAmt)
        Me.Controls.Add(Me.txtRemark)
        Me.Controls.Add(Me.cboTown)
        Me.Controls.Add(Me.Label15)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label14)
        Me.Controls.Add(Me.txtName)
        Me.Controls.Add(Me.txtPhNo)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.txtAddress)
        Me.Controls.Add(Me.Panel1)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmOpeningProfile"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Opening အကြွေး"
        Me.Panel1.ResumeLayout(False)
        Me.pnlSCOpening.ResumeLayout(False)
        Me.pnlSCOpening.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Button2 As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents txtOrgName As TextBox
    Friend WithEvents lblLimit As Label
    Friend WithEvents cboDivision As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents AID As TextBox
    Friend WithEvents txtLAmt As TextBox
    Friend WithEvents txtRemark As TextBox
    Friend WithEvents cboTown As ComboBox
    Friend WithEvents Label15 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents txtName As TextBox
    Friend WithEvents txtPhNo As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents txtAddress As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents cboProfile As ComboBox
    Friend WithEvents ChkConsig As CheckBox
    Friend WithEvents lblCurSymbol2 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents txtYaAmt As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtOYaAmtF As TextBox
    Friend WithEvents txtOAmtF As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txtPayAmt As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents lblCurSymbol As Label
    Friend WithEvents pnlSCOpening As Panel
End Class
