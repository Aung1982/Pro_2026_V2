<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmOutEditAmt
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmOutEditAmt))
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.GrpStore = New System.Windows.Forms.GroupBox()
        Me.CAID = New System.Windows.Forms.TextBox()
        Me.txtSupplier = New System.Windows.Forms.TextBox()
        Me.txtPhNo = New System.Windows.Forms.TextBox()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.txtAddress = New System.Windows.Forms.TextBox()
        Me.Label22 = New System.Windows.Forms.Label()
        Me.Label23 = New System.Windows.Forms.Label()
        Me.Label24 = New System.Windows.Forms.Label()
        Me.txtDiscC = New System.Windows.Forms.TextBox()
        Me.Label25 = New System.Windows.Forms.Label()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.txtKyanC = New System.Windows.Forms.TextBox()
        Me.Label26 = New System.Windows.Forms.Label()
        Me.txtCashC = New System.Windows.Forms.TextBox()
        Me.cboStation = New System.Windows.Forms.ComboBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtRemark = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.AID = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtKyan = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtDisc = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtCash = New System.Windows.Forms.TextBox()
        Me.UiGroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.txtDate = New System.Windows.Forms.DateTimePicker()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.CboAbt = New System.Windows.Forms.ComboBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.CrAID = New System.Windows.Forms.TextBox()
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.UiGroupBox2 = New System.Windows.Forms.GroupBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.GrpStore.SuspendLayout()
        Me.UiGroupBox1.SuspendLayout()
        Me.UiGroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(6, 27)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(43, 22)
        Me.Label10.TabIndex = 0
        Me.Label10.Text = "အမည်"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.Location = New System.Drawing.Point(6, 69)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(58, 22)
        Me.Label14.TabIndex = 2
        Me.Label14.Text = "ဖုန်နံပါတ်"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.Location = New System.Drawing.Point(6, 107)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(46, 22)
        Me.Label15.TabIndex = 4
        Me.Label15.Text = "လိပ်စာ"
        '
        'GrpStore
        '
        Me.GrpStore.Controls.Add(Me.CAID)
        Me.GrpStore.Controls.Add(Me.txtSupplier)
        Me.GrpStore.Controls.Add(Me.txtPhNo)
        Me.GrpStore.Controls.Add(Me.Label10)
        Me.GrpStore.Controls.Add(Me.Label14)
        Me.GrpStore.Controls.Add(Me.Label15)
        Me.GrpStore.Controls.Add(Me.Label18)
        Me.GrpStore.Controls.Add(Me.Label19)
        Me.GrpStore.Controls.Add(Me.Label20)
        Me.GrpStore.Controls.Add(Me.txtAddress)
        Me.GrpStore.Location = New System.Drawing.Point(5, 7)
        Me.GrpStore.Name = "GrpStore"
        Me.GrpStore.Size = New System.Drawing.Size(332, 145)
        Me.GrpStore.TabIndex = 3189
        Me.GrpStore.TabStop = False
        '
        'CAID
        '
        Me.CAID.Location = New System.Drawing.Point(54, 96)
        Me.CAID.Name = "CAID"
        Me.CAID.Size = New System.Drawing.Size(30, 33)
        Me.CAID.TabIndex = 3167
        Me.CAID.Visible = False
        '
        'txtSupplier
        '
        Me.txtSupplier.BackColor = System.Drawing.Color.White
        Me.txtSupplier.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSupplier.Enabled = False
        Me.txtSupplier.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSupplier.Location = New System.Drawing.Point(112, 23)
        Me.txtSupplier.Name = "txtSupplier"
        Me.txtSupplier.Size = New System.Drawing.Size(215, 30)
        Me.txtSupplier.TabIndex = 30
        '
        'txtPhNo
        '
        Me.txtPhNo.BackColor = System.Drawing.Color.White
        Me.txtPhNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPhNo.Enabled = False
        Me.txtPhNo.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPhNo.Location = New System.Drawing.Point(112, 63)
        Me.txtPhNo.Name = "txtPhNo"
        Me.txtPhNo.Size = New System.Drawing.Size(215, 30)
        Me.txtPhNo.TabIndex = 2
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label18.Location = New System.Drawing.Point(96, 27)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(14, 22)
        Me.Label18.TabIndex = 15
        Me.Label18.Text = ":"
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label19.Location = New System.Drawing.Point(96, 107)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(14, 22)
        Me.Label19.TabIndex = 17
        Me.Label19.Text = ":"
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label20.Location = New System.Drawing.Point(96, 69)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(14, 22)
        Me.Label20.TabIndex = 16
        Me.Label20.Text = ":"
        '
        'txtAddress
        '
        Me.txtAddress.BackColor = System.Drawing.Color.White
        Me.txtAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAddress.Enabled = False
        Me.txtAddress.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAddress.Location = New System.Drawing.Point(112, 101)
        Me.txtAddress.Name = "txtAddress"
        Me.txtAddress.Size = New System.Drawing.Size(215, 30)
        Me.txtAddress.TabIndex = 3
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label22.Location = New System.Drawing.Point(95, 185)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(14, 22)
        Me.Label22.TabIndex = 3188
        Me.Label22.Text = ":"
        '
        'Label23
        '
        Me.Label23.AutoSize = True
        Me.Label23.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label23.Location = New System.Drawing.Point(6, 185)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(71, 22)
        Me.Label23.TabIndex = 3186
        Me.Label23.Text = "ကျန်ငွေ (C)"
        '
        'Label24
        '
        Me.Label24.AutoSize = True
        Me.Label24.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label24.Location = New System.Drawing.Point(95, 152)
        Me.Label24.Name = "Label24"
        Me.Label24.Size = New System.Drawing.Size(14, 22)
        Me.Label24.TabIndex = 3185
        Me.Label24.Text = ":"
        '
        'txtDiscC
        '
        Me.txtDiscC.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtDiscC.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDiscC.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDiscC.Location = New System.Drawing.Point(111, 148)
        Me.txtDiscC.Name = "txtDiscC"
        Me.txtDiscC.Size = New System.Drawing.Size(215, 30)
        Me.txtDiscC.TabIndex = 3182
        Me.txtDiscC.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label25
        '
        Me.Label25.AutoSize = True
        Me.Label25.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label25.Location = New System.Drawing.Point(6, 119)
        Me.Label25.Name = "Label25"
        Me.Label25.Size = New System.Drawing.Size(63, 22)
        Me.Label25.TabIndex = 3184
        Me.Label25.Text = "ပေငွေ (C)"
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label21.Location = New System.Drawing.Point(6, 152)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(77, 22)
        Me.Label21.TabIndex = 3189
        Me.Label21.Text = "လျော့ငွေ (C)"
        '
        'txtKyanC
        '
        Me.txtKyanC.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtKyanC.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtKyanC.Enabled = False
        Me.txtKyanC.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtKyanC.Location = New System.Drawing.Point(111, 181)
        Me.txtKyanC.Name = "txtKyanC"
        Me.txtKyanC.Size = New System.Drawing.Size(215, 30)
        Me.txtKyanC.TabIndex = 3187
        Me.txtKyanC.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label26
        '
        Me.Label26.AutoSize = True
        Me.Label26.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label26.Location = New System.Drawing.Point(95, 119)
        Me.Label26.Name = "Label26"
        Me.Label26.Size = New System.Drawing.Size(14, 22)
        Me.Label26.TabIndex = 3183
        Me.Label26.Text = ":"
        '
        'txtCashC
        '
        Me.txtCashC.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCashC.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCashC.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCashC.Location = New System.Drawing.Point(111, 115)
        Me.txtCashC.Name = "txtCashC"
        Me.txtCashC.Size = New System.Drawing.Size(215, 30)
        Me.txtCashC.TabIndex = 3181
        Me.txtCashC.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'cboStation
        '
        Me.cboStation.BackColor = System.Drawing.Color.White
        Me.cboStation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboStation.Font = New System.Drawing.Font("Pyidaungsu", 9.0!)
        Me.cboStation.Location = New System.Drawing.Point(112, 65)
        Me.cboStation.Name = "cboStation"
        Me.cboStation.Size = New System.Drawing.Size(215, 29)
        Me.cboStation.TabIndex = 3180
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(96, 69)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(14, 21)
        Me.Label11.TabIndex = 3179
        Me.Label11.Text = ":"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Pyidaungsu", 9.75!)
        Me.Label13.Location = New System.Drawing.Point(6, 69)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(31, 22)
        Me.Label13.TabIndex = 3178
        Me.Label13.Text = "ဆိုင်"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(95, 215)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(14, 22)
        Me.Label5.TabIndex = 35
        Me.Label5.Text = ":"
        '
        'txtRemark
        '
        Me.txtRemark.BackColor = System.Drawing.Color.White
        Me.txtRemark.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRemark.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRemark.Location = New System.Drawing.Point(111, 215)
        Me.txtRemark.Multiline = True
        Me.txtRemark.Name = "txtRemark"
        Me.txtRemark.Size = New System.Drawing.Size(215, 88)
        Me.txtRemark.TabIndex = 3
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(6, 215)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(56, 22)
        Me.Label9.TabIndex = 33
        Me.Label9.Text = "မှတ်ချက်"
        '
        'AID
        '
        Me.AID.Location = New System.Drawing.Point(53, 249)
        Me.AID.Name = "AID"
        Me.AID.Size = New System.Drawing.Size(30, 33)
        Me.AID.TabIndex = 3166
        Me.AID.Visible = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(6, 53)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(56, 22)
        Me.Label2.TabIndex = 32
        Me.Label2.Text = "လျော့ငွေ"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(95, 86)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(14, 22)
        Me.Label4.TabIndex = 31
        Me.Label4.Text = ":"
        '
        'txtKyan
        '
        Me.txtKyan.BackColor = System.Drawing.Color.FromArgb(CType(CType(179, Byte), Integer), CType(CType(212, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtKyan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtKyan.Enabled = False
        Me.txtKyan.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtKyan.Location = New System.Drawing.Point(111, 82)
        Me.txtKyan.Name = "txtKyan"
        Me.txtKyan.Size = New System.Drawing.Size(215, 30)
        Me.txtKyan.TabIndex = 30
        Me.txtKyan.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(6, 86)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(50, 22)
        Me.Label1.TabIndex = 29
        Me.Label1.Text = "ကျန်ငွေ"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(95, 53)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(14, 22)
        Me.Label3.TabIndex = 28
        Me.Label3.Text = ":"
        '
        'txtDisc
        '
        Me.txtDisc.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtDisc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDisc.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDisc.Location = New System.Drawing.Point(111, 49)
        Me.txtDisc.Name = "txtDisc"
        Me.txtDisc.Size = New System.Drawing.Size(215, 30)
        Me.txtDisc.TabIndex = 2
        Me.txtDisc.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(6, 20)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(42, 22)
        Me.Label6.TabIndex = 26
        Me.Label6.Text = "ပေငွေ"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(95, 20)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(14, 22)
        Me.Label8.TabIndex = 20
        Me.Label8.Text = ":"
        '
        'txtCash
        '
        Me.txtCash.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCash.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCash.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCash.Location = New System.Drawing.Point(111, 16)
        Me.txtCash.Name = "txtCash"
        Me.txtCash.Size = New System.Drawing.Size(215, 30)
        Me.txtCash.TabIndex = 1
        Me.txtCash.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'UiGroupBox1
        '
        Me.UiGroupBox1.Controls.Add(Me.Label12)
        Me.UiGroupBox1.Controls.Add(Me.txtDate)
        Me.UiGroupBox1.Controls.Add(Me.Label17)
        Me.UiGroupBox1.Controls.Add(Me.CboAbt)
        Me.UiGroupBox1.Controls.Add(Me.Label7)
        Me.UiGroupBox1.Controls.Add(Me.Label16)
        Me.UiGroupBox1.Controls.Add(Me.cboStation)
        Me.UiGroupBox1.Controls.Add(Me.Label11)
        Me.UiGroupBox1.Controls.Add(Me.Label13)
        Me.UiGroupBox1.Location = New System.Drawing.Point(5, 169)
        Me.UiGroupBox1.Name = "UiGroupBox1"
        Me.UiGroupBox1.Size = New System.Drawing.Size(332, 146)
        Me.UiGroupBox1.TabIndex = 3190
        Me.UiGroupBox1.TabStop = False
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.Location = New System.Drawing.Point(97, 27)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(14, 21)
        Me.Label12.TabIndex = 3199
        Me.Label12.Text = ":"
        '
        'txtDate
        '
        Me.txtDate.BackColor = System.Drawing.Color.FromArgb(CType(CType(179, Byte), Integer), CType(CType(212, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtDate.Font = New System.Drawing.Font("Pyidaungsu", 9.75!)
        Me.txtDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtDate.Location = New System.Drawing.Point(112, 23)
        Me.txtDate.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtDate.Name = "txtDate"
        Me.txtDate.Size = New System.Drawing.Size(215, 30)
        Me.txtDate.TabIndex = 3198
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Pyidaungsu", 9.75!)
        Me.Label17.Location = New System.Drawing.Point(6, 26)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(40, 22)
        Me.Label17.TabIndex = 3197
        Me.Label17.Text = "ရက်စွဲ"
        '
        'CboAbt
        '
        Me.CboAbt.BackColor = System.Drawing.Color.White
        Me.CboAbt.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CboAbt.Font = New System.Drawing.Font("Pyidaungsu", 9.0!)
        Me.CboAbt.Location = New System.Drawing.Point(112, 109)
        Me.CboAbt.Name = "CboAbt"
        Me.CboAbt.Size = New System.Drawing.Size(215, 29)
        Me.CboAbt.TabIndex = 3194
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(6, 112)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(56, 22)
        Me.Label7.TabIndex = 3193
        Me.Label7.Text = "ခေါင်းစဉ်"
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.Location = New System.Drawing.Point(96, 112)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(14, 22)
        Me.Label16.TabIndex = 3195
        Me.Label16.Text = ":"
        '
        'CrAID
        '
        Me.CrAID.Location = New System.Drawing.Point(21, 249)
        Me.CrAID.Name = "CrAID"
        Me.CrAID.Size = New System.Drawing.Size(30, 33)
        Me.CrAID.TabIndex = 3196
        Me.CrAID.Visible = False
        '
        'ToolTip1
        '
        Me.ToolTip1.AutoPopDelay = 5000
        Me.ToolTip1.InitialDelay = 50
        Me.ToolTip1.ReshowDelay = 50
        Me.ToolTip1.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info
        '
        'UiGroupBox2
        '
        Me.UiGroupBox2.Controls.Add(Me.txtCash)
        Me.UiGroupBox2.Controls.Add(Me.Label8)
        Me.UiGroupBox2.Controls.Add(Me.Label6)
        Me.UiGroupBox2.Controls.Add(Me.CrAID)
        Me.UiGroupBox2.Controls.Add(Me.txtDisc)
        Me.UiGroupBox2.Controls.Add(Me.Label3)
        Me.UiGroupBox2.Controls.Add(Me.Label1)
        Me.UiGroupBox2.Controls.Add(Me.txtKyan)
        Me.UiGroupBox2.Controls.Add(Me.Label4)
        Me.UiGroupBox2.Controls.Add(Me.Label2)
        Me.UiGroupBox2.Controls.Add(Me.AID)
        Me.UiGroupBox2.Controls.Add(Me.Label21)
        Me.UiGroupBox2.Controls.Add(Me.Label9)
        Me.UiGroupBox2.Controls.Add(Me.Label22)
        Me.UiGroupBox2.Controls.Add(Me.txtRemark)
        Me.UiGroupBox2.Controls.Add(Me.txtKyanC)
        Me.UiGroupBox2.Controls.Add(Me.Label5)
        Me.UiGroupBox2.Controls.Add(Me.Label23)
        Me.UiGroupBox2.Controls.Add(Me.txtCashC)
        Me.UiGroupBox2.Controls.Add(Me.Label24)
        Me.UiGroupBox2.Controls.Add(Me.Label26)
        Me.UiGroupBox2.Controls.Add(Me.txtDiscC)
        Me.UiGroupBox2.Controls.Add(Me.Label25)
        Me.UiGroupBox2.Location = New System.Drawing.Point(343, 7)
        Me.UiGroupBox2.Name = "UiGroupBox2"
        Me.UiGroupBox2.Size = New System.Drawing.Size(332, 308)
        Me.UiGroupBox2.TabIndex = 3200
        Me.UiGroupBox2.TabStop = False
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button1.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.ForeColor = System.Drawing.Color.White
        Me.Button1.Location = New System.Drawing.Point(565, 317)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(110, 35)
        Me.Button1.TabIndex = 3348
        Me.Button1.Text = "ပြင်ရန်"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'FrmOutEditAmt
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 26.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(683, 357)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.UiGroupBox2)
        Me.Controls.Add(Me.GrpStore)
        Me.Controls.Add(Me.UiGroupBox1)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmOutEditAmt"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "ထွက်ငွေပြင်ရန်"
        Me.GrpStore.ResumeLayout(False)
        Me.GrpStore.PerformLayout()
        Me.UiGroupBox1.ResumeLayout(False)
        Me.UiGroupBox1.PerformLayout()
        Me.UiGroupBox2.ResumeLayout(False)
        Me.UiGroupBox2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Label10 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents GrpStore As GroupBox
    Friend WithEvents ToolTip1 As ToolTip
    Friend WithEvents txtPhNo As TextBox
    Friend WithEvents Label18 As Label
    Friend WithEvents Label19 As Label
    Friend WithEvents Label20 As Label
    Friend WithEvents txtAddress As TextBox
    Friend WithEvents Label22 As Label
    Friend WithEvents Label23 As Label
    Friend WithEvents Label24 As Label
    Friend WithEvents txtDiscC As TextBox
    Friend WithEvents Label25 As Label
    Friend WithEvents Label21 As Label
    Friend WithEvents txtKyanC As TextBox
    Friend WithEvents Label26 As Label
    Friend WithEvents txtCashC As TextBox
    Friend WithEvents cboStation As ComboBox
    Friend WithEvents Label11 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents txtRemark As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents AID As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtKyan As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtDisc As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents txtCash As TextBox
    Friend WithEvents UiGroupBox1 As GroupBox
    Friend WithEvents txtSupplier As TextBox
    Friend WithEvents CAID As TextBox
    Friend WithEvents CboAbt As ComboBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents CrAID As TextBox
    Friend WithEvents Label12 As Label
    Friend WithEvents txtDate As DateTimePicker
    Friend WithEvents Label17 As Label
    Friend WithEvents UiGroupBox2 As GroupBox
    Friend WithEvents Button1 As Button
End Class
