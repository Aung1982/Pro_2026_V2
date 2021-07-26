<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UCRptBalance
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.lblProfit = New System.Windows.Forms.Label()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.cboStore = New System.Windows.Forms.ComboBox()
        Me.btnProfit = New System.Windows.Forms.Button()
        Me.txtEDate = New System.Windows.Forms.DateTimePicker()
        Me.txtSDate = New System.Windows.Forms.DateTimePicker()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.btnBalance = New System.Windows.Forms.Button()
        Me.PnlProfitLoss = New System.Windows.Forms.Panel()
        Me.txtTotal = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtOthIn = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.txtProfit = New System.Windows.Forms.Label()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.txtFix = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.txtExpense = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.txtGp = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txtCOGS = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtSellAmt = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.DgvBalance = New System.Windows.Forms.DataGridView()
        Me.ID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.cboMonth = New System.Windows.Forms.ComboBox()
        Me.cboYear = New System.Windows.Forms.ComboBox()
        Me.PnlProfitLoss.SuspendLayout()
        CType(Me.DgvBalance, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblProfit
        '
        Me.lblProfit.AutoSize = True
        Me.lblProfit.Font = New System.Drawing.Font("Pyidaungsu", 14.25!)
        Me.lblProfit.Location = New System.Drawing.Point(372, 14)
        Me.lblProfit.Name = "lblProfit"
        Me.lblProfit.Size = New System.Drawing.Size(89, 33)
        Me.lblProfit.TabIndex = 3372
        Me.lblProfit.Text = "July 2021"
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.Location = New System.Drawing.Point(4, 41)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(221, 33)
        Me.lblTitle.TabIndex = 3361
        Me.lblTitle.Text = "အရှုံးအမြတ်နှင့်စာရင်းချုပ်"
        '
        'Panel1
        '
        Me.Panel1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Panel1.Location = New System.Drawing.Point(3, 90)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1089, 2)
        Me.Panel1.TabIndex = 3360
        '
        'cboStore
        '
        Me.cboStore.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cboStore.BackColor = System.Drawing.Color.White
        Me.cboStore.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboStore.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboStore.ForeColor = System.Drawing.Color.Black
        Me.cboStore.FormattingEnabled = True
        Me.cboStore.Items.AddRange(New Object() {"ဘောက်ချာနံပါတ်"})
        Me.cboStore.Location = New System.Drawing.Point(512, 98)
        Me.cboStore.Name = "cboStore"
        Me.cboStore.Size = New System.Drawing.Size(178, 30)
        Me.cboStore.TabIndex = 3363
        '
        'btnProfit
        '
        Me.btnProfit.BackColor = System.Drawing.Color.White
        Me.btnProfit.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnProfit.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnProfit.ForeColor = System.Drawing.Color.Black
        Me.btnProfit.Location = New System.Drawing.Point(3, 96)
        Me.btnProfit.Name = "btnProfit"
        Me.btnProfit.Size = New System.Drawing.Size(110, 35)
        Me.btnProfit.TabIndex = 3364
        Me.btnProfit.Text = "အရှုံးအမြတ်"
        Me.btnProfit.UseVisualStyleBackColor = False
        '
        'txtEDate
        '
        Me.txtEDate.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtEDate.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtEDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtEDate.Location = New System.Drawing.Point(836, 98)
        Me.txtEDate.Name = "txtEDate"
        Me.txtEDate.Size = New System.Drawing.Size(110, 30)
        Me.txtEDate.TabIndex = 3371
        '
        'txtSDate
        '
        Me.txtSDate.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtSDate.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtSDate.Location = New System.Drawing.Point(696, 98)
        Me.txtSDate.Name = "txtSDate"
        Me.txtSDate.Size = New System.Drawing.Size(110, 30)
        Me.txtSDate.TabIndex = 3370
        '
        'Label4
        '
        Me.Label4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(950, 102)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(25, 22)
        Me.Label4.TabIndex = 3369
        Me.Label4.Text = "ထိ"
        '
        'Label7
        '
        Me.Label7.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(811, 102)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(19, 22)
        Me.Label7.TabIndex = 3368
        Me.Label7.Text = "မှ"
        '
        'Button4
        '
        Me.Button4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Button4.BackColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.Button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button4.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button4.ForeColor = System.Drawing.Color.White
        Me.Button4.Location = New System.Drawing.Point(980, 96)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(110, 35)
        Me.Button4.TabIndex = 3367
        Me.Button4.Text = "ရှာရန်"
        Me.Button4.UseVisualStyleBackColor = False
        '
        'btnBalance
        '
        Me.btnBalance.BackColor = System.Drawing.Color.White
        Me.btnBalance.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBalance.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBalance.ForeColor = System.Drawing.Color.Black
        Me.btnBalance.Location = New System.Drawing.Point(115, 96)
        Me.btnBalance.Name = "btnBalance"
        Me.btnBalance.Size = New System.Drawing.Size(110, 35)
        Me.btnBalance.TabIndex = 3365
        Me.btnBalance.Text = "စာရင်းချုပ်"
        Me.btnBalance.UseVisualStyleBackColor = False
        '
        'PnlProfitLoss
        '
        Me.PnlProfitLoss.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.PnlProfitLoss.Controls.Add(Me.txtTotal)
        Me.PnlProfitLoss.Controls.Add(Me.Label8)
        Me.PnlProfitLoss.Controls.Add(Me.Label1)
        Me.PnlProfitLoss.Controls.Add(Me.txtOthIn)
        Me.PnlProfitLoss.Controls.Add(Me.Label3)
        Me.PnlProfitLoss.Controls.Add(Me.Label19)
        Me.PnlProfitLoss.Controls.Add(Me.Label18)
        Me.PnlProfitLoss.Controls.Add(Me.txtProfit)
        Me.PnlProfitLoss.Controls.Add(Me.Label17)
        Me.PnlProfitLoss.Controls.Add(Me.txtFix)
        Me.PnlProfitLoss.Controls.Add(Me.Label15)
        Me.PnlProfitLoss.Controls.Add(Me.txtExpense)
        Me.PnlProfitLoss.Controls.Add(Me.Label13)
        Me.PnlProfitLoss.Controls.Add(Me.txtGp)
        Me.PnlProfitLoss.Controls.Add(Me.Label9)
        Me.PnlProfitLoss.Controls.Add(Me.txtCOGS)
        Me.PnlProfitLoss.Controls.Add(Me.Label6)
        Me.PnlProfitLoss.Controls.Add(Me.txtSellAmt)
        Me.PnlProfitLoss.Controls.Add(Me.Label2)
        Me.PnlProfitLoss.Controls.Add(Me.lblProfit)
        Me.PnlProfitLoss.Location = New System.Drawing.Point(115, 140)
        Me.PnlProfitLoss.Name = "PnlProfitLoss"
        Me.PnlProfitLoss.Size = New System.Drawing.Size(851, 472)
        Me.PnlProfitLoss.TabIndex = 3374
        '
        'txtTotal
        '
        Me.txtTotal.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTotal.Location = New System.Drawing.Point(426, 428)
        Me.txtTotal.Name = "txtTotal"
        Me.txtTotal.Size = New System.Drawing.Size(171, 33)
        Me.txtTotal.TabIndex = 3391
        Me.txtTotal.Text = "0.0"
        Me.txtTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(253, 432)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(75, 27)
        Me.Label8.TabIndex = 3390
        Me.Label8.Text = "စုစုပေါင်း"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(253, 392)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(381, 27)
        Me.Label1.TabIndex = 3389
        Me.Label1.Text = "_________________________________________"
        '
        'txtOthIn
        '
        Me.txtOthIn.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOthIn.Location = New System.Drawing.Point(426, 361)
        Me.txtOthIn.Name = "txtOthIn"
        Me.txtOthIn.Size = New System.Drawing.Size(171, 33)
        Me.txtOthIn.TabIndex = 3388
        Me.txtOthIn.Text = "0.0"
        Me.txtOthIn.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(253, 365)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(100, 27)
        Me.Label3.TabIndex = 3387
        Me.Label3.Text = "အခြားဝင်ငွေ"
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label19.Location = New System.Drawing.Point(256, 293)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(381, 27)
        Me.Label19.TabIndex = 3386
        Me.Label19.Text = "_________________________________________"
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label18.Location = New System.Drawing.Point(256, 136)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(381, 27)
        Me.Label18.TabIndex = 3385
        Me.Label18.Text = "_________________________________________"
        '
        'txtProfit
        '
        Me.txtProfit.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtProfit.Location = New System.Drawing.Point(426, 320)
        Me.txtProfit.Name = "txtProfit"
        Me.txtProfit.Size = New System.Drawing.Size(171, 33)
        Me.txtProfit.TabIndex = 3384
        Me.txtProfit.Text = "0.0"
        Me.txtProfit.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.Location = New System.Drawing.Point(253, 324)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(93, 27)
        Me.Label17.TabIndex = 3383
        Me.Label17.Text = "အရှုံးအမြတ်"
        '
        'txtFix
        '
        Me.txtFix.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtFix.Location = New System.Drawing.Point(426, 262)
        Me.txtFix.Name = "txtFix"
        Me.txtFix.Size = New System.Drawing.Size(171, 33)
        Me.txtFix.TabIndex = 3382
        Me.txtFix.Text = "0.0"
        Me.txtFix.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.Location = New System.Drawing.Point(253, 266)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(188, 27)
        Me.Label15.TabIndex = 3381
        Me.Label15.Text = "လစဉ်ပုံသေကုန်ကျစာရိတ်"
        '
        'txtExpense
        '
        Me.txtExpense.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtExpense.Location = New System.Drawing.Point(426, 215)
        Me.txtExpense.Name = "txtExpense"
        Me.txtExpense.Size = New System.Drawing.Size(171, 33)
        Me.txtExpense.TabIndex = 3380
        Me.txtExpense.Text = "0.0"
        Me.txtExpense.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(253, 219)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(99, 27)
        Me.Label13.TabIndex = 3379
        Me.Label13.Text = "အသုံးစာရိတ်"
        '
        'txtGp
        '
        Me.txtGp.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtGp.Location = New System.Drawing.Point(426, 168)
        Me.txtGp.Name = "txtGp"
        Me.txtGp.Size = New System.Drawing.Size(171, 33)
        Me.txtGp.TabIndex = 3378
        Me.txtGp.Text = "0.0"
        Me.txtGp.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(253, 172)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(115, 27)
        Me.Label9.TabIndex = 3377
        Me.Label9.Text = "အကြမ်းအမြတ်"
        '
        'txtCOGS
        '
        Me.txtCOGS.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCOGS.Location = New System.Drawing.Point(426, 104)
        Me.txtCOGS.Name = "txtCOGS"
        Me.txtCOGS.Size = New System.Drawing.Size(171, 33)
        Me.txtCOGS.TabIndex = 3376
        Me.txtCOGS.Text = "0.0"
        Me.txtCOGS.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(253, 108)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(180, 27)
        Me.Label6.TabIndex = 3375
        Me.Label6.Text = "ကုန်ပစ္စည်းအရင်းတန်ဘိုး"
        '
        'txtSellAmt
        '
        Me.txtSellAmt.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSellAmt.Location = New System.Drawing.Point(426, 57)
        Me.txtSellAmt.Name = "txtSellAmt"
        Me.txtSellAmt.Size = New System.Drawing.Size(171, 33)
        Me.txtSellAmt.TabIndex = 3374
        Me.txtSellAmt.Text = "0.0"
        Me.txtSellAmt.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(253, 61)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(153, 27)
        Me.Label2.TabIndex = 3373
        Me.Label2.Text = "စုစုပေါင်းရောင်းရငွေ"
        '
        'DgvBalance
        '
        Me.DgvBalance.AllowUserToDeleteRows = False
        Me.DgvBalance.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DgvBalance.BackgroundColor = System.Drawing.Color.White
        Me.DgvBalance.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Black
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DgvBalance.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.DgvBalance.ColumnHeadersHeight = 50
        Me.DgvBalance.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.DgvBalance.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.ID, Me.Column2, Me.Column1, Me.Column3})
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(CType(CType(218, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(218, Byte), Integer))
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(228, Byte), Integer), CType(CType(243, Byte), Integer))
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DgvBalance.DefaultCellStyle = DataGridViewCellStyle3
        Me.DgvBalance.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.DgvBalance.EnableHeadersVisualStyles = False
        Me.DgvBalance.GridColor = System.Drawing.Color.White
        Me.DgvBalance.Location = New System.Drawing.Point(3, 192)
        Me.DgvBalance.Name = "DgvBalance"
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(190, Byte), Integer))
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DgvBalance.RowHeadersDefaultCellStyle = DataGridViewCellStyle4
        Me.DgvBalance.RowHeadersVisible = False
        Me.DgvBalance.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DgvBalance.Size = New System.Drawing.Size(462, 281)
        Me.DgvBalance.TabIndex = 3375
        '
        'ID
        '
        Me.ID.HeaderText = "စဉ်"
        Me.ID.Name = "ID"
        Me.ID.Width = 50
        '
        'Column2
        '
        Me.Column2.HeaderText = "အကြောင်းအရာ"
        Me.Column2.Name = "Column2"
        Me.Column2.Width = 500
        '
        'Column1
        '
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle2.Format = "N2"
        Me.Column1.DefaultCellStyle = DataGridViewCellStyle2
        Me.Column1.HeaderText = "Amount"
        Me.Column1.Name = "Column1"
        Me.Column1.Width = 200
        '
        'Column3
        '
        Me.Column3.HeaderText = "ဆိုင်"
        Me.Column3.Name = "Column3"
        Me.Column3.Width = 200
        '
        'cboMonth
        '
        Me.cboMonth.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cboMonth.BackColor = System.Drawing.Color.White
        Me.cboMonth.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboMonth.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboMonth.ForeColor = System.Drawing.Color.Black
        Me.cboMonth.FormattingEnabled = True
        Me.cboMonth.Items.AddRange(New Object() {"1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12"})
        Me.cboMonth.Location = New System.Drawing.Point(389, 98)
        Me.cboMonth.Name = "cboMonth"
        Me.cboMonth.Size = New System.Drawing.Size(117, 30)
        Me.cboMonth.TabIndex = 3376
        '
        'cboYear
        '
        Me.cboYear.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cboYear.BackColor = System.Drawing.Color.White
        Me.cboYear.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboYear.ForeColor = System.Drawing.Color.Black
        Me.cboYear.FormattingEnabled = True
        Me.cboYear.Items.AddRange(New Object() {"2021", "2022", "2023", "2024", "2025", "2026", "2027", "2028", "2029", "2030"})
        Me.cboYear.Location = New System.Drawing.Point(266, 99)
        Me.cboYear.Name = "cboYear"
        Me.cboYear.Size = New System.Drawing.Size(117, 30)
        Me.cboYear.TabIndex = 3377
        '
        'UCRptBalance
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.Controls.Add(Me.cboYear)
        Me.Controls.Add(Me.cboMonth)
        Me.Controls.Add(Me.PnlProfitLoss)
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.cboStore)
        Me.Controls.Add(Me.btnProfit)
        Me.Controls.Add(Me.txtEDate)
        Me.Controls.Add(Me.txtSDate)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Button4)
        Me.Controls.Add(Me.btnBalance)
        Me.Controls.Add(Me.DgvBalance)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.Name = "UCRptBalance"
        Me.Size = New System.Drawing.Size(1092, 612)
        Me.PnlProfitLoss.ResumeLayout(False)
        Me.PnlProfitLoss.PerformLayout()
        CType(Me.DgvBalance, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblProfit As Label
    Friend WithEvents lblTitle As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents cboStore As ComboBox
    Friend WithEvents btnProfit As Button
    Friend WithEvents txtEDate As DateTimePicker
    Friend WithEvents txtSDate As DateTimePicker
    Friend WithEvents Label4 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Button4 As Button
    Friend WithEvents btnBalance As Button
    Friend WithEvents PnlProfitLoss As Panel
    Friend WithEvents Label19 As Label
    Friend WithEvents Label18 As Label
    Friend WithEvents txtProfit As Label
    Friend WithEvents Label17 As Label
    Friend WithEvents txtFix As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents txtExpense As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents txtGp As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents txtCOGS As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents txtSellAmt As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents DgvBalance As DataGridView
    Friend WithEvents ID As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents cboMonth As ComboBox
    Friend WithEvents txtOthIn As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtTotal As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents cboYear As ComboBox
End Class
