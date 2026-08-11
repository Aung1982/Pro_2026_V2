<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmItemSetup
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmItemSetup))
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.pnlStockHints = New System.Windows.Forms.Panel()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn13 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn17 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.txtBarcode = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtStName = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.cboCatg = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtReorder = New System.Windows.Forms.TextBox()
        Me.cboSubCatg = New System.Windows.Forms.ComboBox()
        Me.cboBrdName = New System.Windows.Forms.ComboBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.chkSaleCury = New System.Windows.Forms.CheckBox()
        Me.chkNoTax = New System.Windows.Forms.CheckBox()
        Me.chkNoQty = New System.Windows.Forms.CheckBox()
        Me.chkConsig = New System.Windows.Forms.CheckBox()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.lblPU1 = New System.Windows.Forms.Label()
        Me.txt1Unit = New System.Windows.Forms.TextBox()
        Me.cbo1Unit = New System.Windows.Forms.ComboBox()
        Me.cboSUnit = New System.Windows.Forms.ComboBox()
        Me.cbo4Unit = New System.Windows.Forms.ComboBox()
        Me.txt4Unit = New System.Windows.Forms.TextBox()
        Me.txtSaleUName = New System.Windows.Forms.TextBox()
        Me.lblPU4 = New System.Windows.Forms.Label()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.cbo3Unit = New System.Windows.Forms.ComboBox()
        Me.txt3Unit = New System.Windows.Forms.TextBox()
        Me.lblPU3 = New System.Windows.Forms.Label()
        Me.cbo2Unit = New System.Windows.Forms.ComboBox()
        Me.txt2Unit = New System.Windows.Forms.TextBox()
        Me.lblPU2 = New System.Windows.Forms.Label()
        Me.cboPUnit = New System.Windows.Forms.ComboBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.Panel5.SuspendLayout()
        Me.pnlStockHints.SuspendLayout()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel5
        '
        Me.Panel5.BackColor = System.Drawing.Color.White
        Me.Panel5.Controls.Add(Me.pnlStockHints)
        Me.Panel5.Controls.Add(Me.Label10)
        Me.Panel5.Controls.Add(Me.txtBarcode)
        Me.Panel5.Controls.Add(Me.Label1)
        Me.Panel5.Controls.Add(Me.txtStName)
        Me.Panel5.Controls.Add(Me.Label2)
        Me.Panel5.Controls.Add(Me.cboCatg)
        Me.Panel5.Controls.Add(Me.Label3)
        Me.Panel5.Controls.Add(Me.txtReorder)
        Me.Panel5.Controls.Add(Me.cboSubCatg)
        Me.Panel5.Controls.Add(Me.cboBrdName)
        Me.Panel5.Controls.Add(Me.Label4)
        Me.Panel5.Controls.Add(Me.Label5)
        Me.Panel5.Controls.Add(Me.Label6)
        Me.Panel5.Location = New System.Drawing.Point(1, 1)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(438, 439)
        Me.Panel5.TabIndex = 3576
        '
        'pnlStockHints
        '
        Me.pnlStockHints.Controls.Add(Me.DataGridView1)
        Me.pnlStockHints.Location = New System.Drawing.Point(159, 96)
        Me.pnlStockHints.Name = "pnlStockHints"
        Me.pnlStockHints.Size = New System.Drawing.Size(266, 306)
        Me.pnlStockHints.TabIndex = 3596
        '
        'DataGridView1
        '
        Me.DataGridView1.AllowUserToAddRows = False
        Me.DataGridView1.AllowUserToOrderColumns = True
        Me.DataGridView1.AllowUserToResizeColumns = False
        Me.DataGridView1.AllowUserToResizeRows = False
        Me.DataGridView1.BackgroundColor = System.Drawing.Color.White
        Me.DataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.DataGridView1.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(190, Byte), Integer))
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView1.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.DataGridView1.ColumnHeadersHeight = 45
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.DataGridView1.ColumnHeadersVisible = False
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn13, Me.DataGridViewTextBoxColumn17})
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(179, Byte), Integer), CType(CType(212, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridView1.DefaultCellStyle = DataGridViewCellStyle2
        Me.DataGridView1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DataGridView1.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.DataGridView1.EnableHeadersVisualStyles = False
        Me.DataGridView1.GridColor = System.Drawing.Color.Silver
        Me.DataGridView1.Location = New System.Drawing.Point(0, 0)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.RowHeadersVisible = False
        Me.DataGridView1.RowHeadersWidth = 51
        Me.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DataGridView1.Size = New System.Drawing.Size(266, 306)
        Me.DataGridView1.TabIndex = 4
        '
        'DataGridViewTextBoxColumn13
        '
        Me.DataGridViewTextBoxColumn13.HeaderText = "BCode"
        Me.DataGridViewTextBoxColumn13.MinimumWidth = 6
        Me.DataGridViewTextBoxColumn13.Name = "DataGridViewTextBoxColumn13"
        Me.DataGridViewTextBoxColumn13.ReadOnly = True
        Me.DataGridViewTextBoxColumn13.Width = 130
        '
        'DataGridViewTextBoxColumn17
        '
        Me.DataGridViewTextBoxColumn17.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.DataGridViewTextBoxColumn17.HeaderText = "Name"
        Me.DataGridViewTextBoxColumn17.MinimumWidth = 6
        Me.DataGridViewTextBoxColumn17.Name = "DataGridViewTextBoxColumn17"
        Me.DataGridViewTextBoxColumn17.ReadOnly = True
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.Black
        Me.Label10.Location = New System.Drawing.Point(7, 6)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(77, 30)
        Me.Label10.TabIndex = 3596
        Me.Label10.Text = "Item info"
        '
        'txtBarcode
        '
        Me.txtBarcode.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtBarcode.BackColor = System.Drawing.Color.White
        Me.txtBarcode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBarcode.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBarcode.Location = New System.Drawing.Point(159, 59)
        Me.txtBarcode.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtBarcode.Name = "txtBarcode"
        Me.txtBarcode.Size = New System.Drawing.Size(180, 37)
        Me.txtBarcode.TabIndex = 1
        Me.txtBarcode.Text = " "
        '
        'Label1
        '
        Me.Label1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(81, 62)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(72, 30)
        Me.Label1.TabIndex = 3577
        Me.Label1.Text = "Barcode"
        '
        'txtStName
        '
        Me.txtStName.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtStName.BackColor = System.Drawing.Color.White
        Me.txtStName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtStName.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtStName.Location = New System.Drawing.Point(159, 119)
        Me.txtStName.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtStName.Name = "txtStName"
        Me.txtStName.Size = New System.Drawing.Size(180, 37)
        Me.txtStName.TabIndex = 2
        '
        'Label2
        '
        Me.Label2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(95, 122)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(57, 30)
        Me.Label2.TabIndex = 3591
        Me.Label2.Text = "အမည်"
        '
        'cboCatg
        '
        Me.cboCatg.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cboCatg.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboCatg.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboCatg.BackColor = System.Drawing.Color.White
        Me.cboCatg.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboCatg.Location = New System.Drawing.Point(159, 177)
        Me.cboCatg.Name = "cboCatg"
        Me.cboCatg.Size = New System.Drawing.Size(180, 38)
        Me.cboCatg.TabIndex = 3
        '
        'Label3
        '
        Me.Label3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(67, 180)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(89, 30)
        Me.Label3.TabIndex = 3592
        Me.Label3.Text = "အမျိုးအစား"
        '
        'txtReorder
        '
        Me.txtReorder.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtReorder.BackColor = System.Drawing.Color.White
        Me.txtReorder.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtReorder.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtReorder.Location = New System.Drawing.Point(159, 356)
        Me.txtReorder.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtReorder.Name = "txtReorder"
        Me.txtReorder.Size = New System.Drawing.Size(180, 37)
        Me.txtReorder.TabIndex = 6
        Me.txtReorder.Text = "0"
        Me.txtReorder.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'cboSubCatg
        '
        Me.cboSubCatg.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cboSubCatg.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboSubCatg.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboSubCatg.BackColor = System.Drawing.Color.White
        Me.cboSubCatg.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboSubCatg.Location = New System.Drawing.Point(159, 236)
        Me.cboSubCatg.Name = "cboSubCatg"
        Me.cboSubCatg.Size = New System.Drawing.Size(180, 38)
        Me.cboSubCatg.TabIndex = 4
        '
        'cboBrdName
        '
        Me.cboBrdName.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cboBrdName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboBrdName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboBrdName.BackColor = System.Drawing.Color.White
        Me.cboBrdName.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboBrdName.Location = New System.Drawing.Point(159, 297)
        Me.cboBrdName.Name = "cboBrdName"
        Me.cboBrdName.Size = New System.Drawing.Size(180, 38)
        Me.cboBrdName.TabIndex = 5
        '
        'Label4
        '
        Me.Label4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.Label4.Location = New System.Drawing.Point(58, 239)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(99, 30)
        Me.Label4.TabIndex = 3593
        Me.Label4.Text = "အမျိုးအစားခွဲ"
        '
        'Label5
        '
        Me.Label5.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.Label5.Location = New System.Drawing.Point(95, 300)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(56, 30)
        Me.Label5.TabIndex = 3594
        Me.Label5.Text = "Brand"
        '
        'Label6
        '
        Me.Label6.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.Label6.Location = New System.Drawing.Point(84, 358)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(69, 30)
        Me.Label6.TabIndex = 3595
        Me.Label6.Text = "Reorder"
        '
        'chkSaleCury
        '
        Me.chkSaleCury.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.chkSaleCury.AutoSize = True
        Me.chkSaleCury.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkSaleCury.ForeColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.chkSaleCury.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.chkSaleCury.Location = New System.Drawing.Point(231, 80)
        Me.chkSaleCury.Name = "chkSaleCury"
        Me.chkSaleCury.Size = New System.Drawing.Size(97, 34)
        Me.chkSaleCury.TabIndex = 3585
        Me.chkSaleCury.Text = "USD Sale"
        Me.chkSaleCury.UseVisualStyleBackColor = True
        '
        'chkNoTax
        '
        Me.chkNoTax.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.chkNoTax.AutoSize = True
        Me.chkNoTax.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkNoTax.ForeColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.chkNoTax.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.chkNoTax.Location = New System.Drawing.Point(229, 30)
        Me.chkNoTax.Name = "chkNoTax"
        Me.chkNoTax.Size = New System.Drawing.Size(114, 34)
        Me.chkNoTax.TabIndex = 3588
        Me.chkNoTax.Text = "အခွန်မတွက်"
        Me.chkNoTax.UseVisualStyleBackColor = True
        '
        'chkNoQty
        '
        Me.chkNoQty.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.chkNoQty.AutoSize = True
        Me.chkNoQty.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkNoQty.ForeColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.chkNoQty.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.chkNoQty.Location = New System.Drawing.Point(60, 27)
        Me.chkNoQty.Name = "chkNoQty"
        Me.chkNoQty.Size = New System.Drawing.Size(127, 34)
        Me.chkNoQty.TabIndex = 3587
        Me.chkNoQty.Text = "လက်ကျန်မလို"
        Me.chkNoQty.UseVisualStyleBackColor = True
        '
        'chkConsig
        '
        Me.chkConsig.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.chkConsig.AutoSize = True
        Me.chkConsig.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkConsig.ForeColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.chkConsig.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.chkConsig.Location = New System.Drawing.Point(60, 80)
        Me.chkConsig.Name = "chkConsig"
        Me.chkConsig.Size = New System.Drawing.Size(126, 34)
        Me.chkConsig.TabIndex = 3586
        Me.chkConsig.Text = "Consign item"
        Me.chkConsig.UseVisualStyleBackColor = True
        '
        'Panel2
        '
        Me.Panel2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel2.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.Panel2.Controls.Add(Me.lblPU1)
        Me.Panel2.Controls.Add(Me.txt1Unit)
        Me.Panel2.Controls.Add(Me.cbo1Unit)
        Me.Panel2.Controls.Add(Me.cboSUnit)
        Me.Panel2.Controls.Add(Me.cbo4Unit)
        Me.Panel2.Controls.Add(Me.txt4Unit)
        Me.Panel2.Controls.Add(Me.txtSaleUName)
        Me.Panel2.Controls.Add(Me.lblPU4)
        Me.Panel2.Location = New System.Drawing.Point(884, 362)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(46, 19)
        Me.Panel2.TabIndex = 3584
        Me.Panel2.Visible = False
        '
        'lblPU1
        '
        Me.lblPU1.AutoSize = True
        Me.lblPU1.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPU1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.lblPU1.Location = New System.Drawing.Point(89, 29)
        Me.lblPU1.Name = "lblPU1"
        Me.lblPU1.Size = New System.Drawing.Size(57, 26)
        Me.lblPU1.TabIndex = 3558
        Me.lblPU1.Text = "၁ မီတာ"
        Me.lblPU1.Visible = False
        '
        'txt1Unit
        '
        Me.txt1Unit.BackColor = System.Drawing.Color.White
        Me.txt1Unit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt1Unit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt1Unit.Location = New System.Drawing.Point(44, 104)
        Me.txt1Unit.Name = "txt1Unit"
        Me.txt1Unit.Size = New System.Drawing.Size(30, 33)
        Me.txt1Unit.TabIndex = 3556
        Me.txt1Unit.Text = "0"
        Me.txt1Unit.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txt1Unit.Visible = False
        '
        'cbo1Unit
        '
        Me.cbo1Unit.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cbo1Unit.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cbo1Unit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.cbo1Unit.FormattingEnabled = True
        Me.cbo1Unit.Location = New System.Drawing.Point(306, 10)
        Me.cbo1Unit.Name = "cbo1Unit"
        Me.cbo1Unit.Size = New System.Drawing.Size(139, 34)
        Me.cbo1Unit.TabIndex = 3557
        Me.cbo1Unit.Visible = False
        '
        'cboSUnit
        '
        Me.cboSUnit.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboSUnit.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboSUnit.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cboSUnit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboSUnit.FormattingEnabled = True
        Me.cboSUnit.Location = New System.Drawing.Point(80, 100)
        Me.cboSUnit.Name = "cboSUnit"
        Me.cboSUnit.Size = New System.Drawing.Size(150, 34)
        Me.cboSUnit.TabIndex = 8
        Me.cboSUnit.Visible = False
        '
        'cbo4Unit
        '
        Me.cbo4Unit.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cbo4Unit.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cbo4Unit.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cbo4Unit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.cbo4Unit.FormattingEnabled = True
        Me.cbo4Unit.Location = New System.Drawing.Point(540, 120)
        Me.cbo4Unit.Name = "cbo4Unit"
        Me.cbo4Unit.Size = New System.Drawing.Size(59, 34)
        Me.cbo4Unit.TabIndex = 14
        Me.cbo4Unit.Visible = False
        '
        'txt4Unit
        '
        Me.txt4Unit.BackColor = System.Drawing.Color.White
        Me.txt4Unit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt4Unit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt4Unit.ForeColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.txt4Unit.Location = New System.Drawing.Point(512, 120)
        Me.txt4Unit.Name = "txt4Unit"
        Me.txt4Unit.Size = New System.Drawing.Size(16, 33)
        Me.txt4Unit.TabIndex = 13
        Me.txt4Unit.Text = "0"
        Me.txt4Unit.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txt4Unit.Visible = False
        '
        'txtSaleUName
        '
        Me.txtSaleUName.BackColor = System.Drawing.Color.White
        Me.txtSaleUName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSaleUName.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSaleUName.Location = New System.Drawing.Point(181, 29)
        Me.txtSaleUName.Name = "txtSaleUName"
        Me.txtSaleUName.Size = New System.Drawing.Size(119, 33)
        Me.txtSaleUName.TabIndex = 3543
        Me.txtSaleUName.Visible = False
        '
        'lblPU4
        '
        Me.lblPU4.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPU4.ForeColor = System.Drawing.Color.Black
        Me.lblPU4.Location = New System.Drawing.Point(41, 104)
        Me.lblPU4.Name = "lblPU4"
        Me.lblPU4.Size = New System.Drawing.Size(10, 26)
        Me.lblPU4.TabIndex = 3549
        Me.lblPU4.Text = "၁ တောင့် ="
        Me.lblPU4.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblPU4.Visible = False
        '
        'PictureBox2
        '
        Me.PictureBox2.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.Plus_7_2026
        Me.PictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PictureBox2.Location = New System.Drawing.Point(347, 64)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(30, 30)
        Me.PictureBox2.TabIndex = 3565
        Me.PictureBox2.TabStop = False
        '
        'cbo3Unit
        '
        Me.cbo3Unit.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cbo3Unit.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cbo3Unit.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbo3Unit.ForeColor = System.Drawing.Color.Black
        Me.cbo3Unit.FormattingEnabled = True
        Me.cbo3Unit.Location = New System.Drawing.Point(228, 224)
        Me.cbo3Unit.Name = "cbo3Unit"
        Me.cbo3Unit.Size = New System.Drawing.Size(120, 38)
        Me.cbo3Unit.TabIndex = 12
        '
        'txt3Unit
        '
        Me.txt3Unit.BackColor = System.Drawing.Color.White
        Me.txt3Unit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt3Unit.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt3Unit.ForeColor = System.Drawing.Color.Black
        Me.txt3Unit.Location = New System.Drawing.Point(170, 224)
        Me.txt3Unit.Name = "txt3Unit"
        Me.txt3Unit.Size = New System.Drawing.Size(54, 37)
        Me.txt3Unit.TabIndex = 11
        Me.txt3Unit.Text = "0"
        Me.txt3Unit.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblPU3
        '
        Me.lblPU3.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPU3.ForeColor = System.Drawing.Color.Black
        Me.lblPU3.Location = New System.Drawing.Point(18, 231)
        Me.lblPU3.Name = "lblPU3"
        Me.lblPU3.Size = New System.Drawing.Size(149, 26)
        Me.lblPU3.TabIndex = 3547
        Me.lblPU3.Text = "၁ တောင့် ="
        Me.lblPU3.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'cbo2Unit
        '
        Me.cbo2Unit.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cbo2Unit.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cbo2Unit.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbo2Unit.ForeColor = System.Drawing.Color.Black
        Me.cbo2Unit.FormattingEnabled = True
        Me.cbo2Unit.Location = New System.Drawing.Point(228, 161)
        Me.cbo2Unit.Name = "cbo2Unit"
        Me.cbo2Unit.Size = New System.Drawing.Size(120, 38)
        Me.cbo2Unit.TabIndex = 10
        '
        'txt2Unit
        '
        Me.txt2Unit.BackColor = System.Drawing.Color.White
        Me.txt2Unit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt2Unit.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt2Unit.ForeColor = System.Drawing.Color.Black
        Me.txt2Unit.Location = New System.Drawing.Point(170, 161)
        Me.txt2Unit.Name = "txt2Unit"
        Me.txt2Unit.Size = New System.Drawing.Size(54, 37)
        Me.txt2Unit.TabIndex = 9
        Me.txt2Unit.Text = "0"
        Me.txt2Unit.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblPU2
        '
        Me.lblPU2.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPU2.ForeColor = System.Drawing.Color.Black
        Me.lblPU2.Location = New System.Drawing.Point(18, 168)
        Me.lblPU2.Name = "lblPU2"
        Me.lblPU2.Size = New System.Drawing.Size(149, 26)
        Me.lblPU2.TabIndex = 3545
        Me.lblPU2.Text = "၁ ဖာ ="
        Me.lblPU2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'cboPUnit
        '
        Me.cboPUnit.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboPUnit.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboPUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboPUnit.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboPUnit.ForeColor = System.Drawing.Color.Black
        Me.cboPUnit.FormattingEnabled = True
        Me.cboPUnit.Location = New System.Drawing.Point(170, 59)
        Me.cboPUnit.Name = "cboPUnit"
        Me.cboPUnit.Size = New System.Drawing.Size(175, 38)
        Me.cboPUnit.TabIndex = 8
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.Black
        Me.Label8.Location = New System.Drawing.Point(57, 122)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(110, 30)
        Me.Label8.TabIndex = 3533
        Me.Label8.Text = "အရောင်းယူနစ်"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.Black
        Me.Label7.Location = New System.Drawing.Point(72, 64)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(95, 30)
        Me.Label7.TabIndex = 3532
        Me.Label7.Text = "အဝယ်ယူနစ်"
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.White
        Me.Panel1.Controls.Add(Me.chkNoQty)
        Me.Panel1.Controls.Add(Me.chkNoTax)
        Me.Panel1.Controls.Add(Me.chkConsig)
        Me.Panel1.Controls.Add(Me.chkSaleCury)
        Me.Panel1.Location = New System.Drawing.Point(445, 1)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(438, 138)
        Me.Panel1.TabIndex = 3596
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.White
        Me.Panel3.Controls.Add(Me.Label9)
        Me.Panel3.Controls.Add(Me.PictureBox2)
        Me.Panel3.Controls.Add(Me.cboPUnit)
        Me.Panel3.Controls.Add(Me.Label7)
        Me.Panel3.Controls.Add(Me.Label8)
        Me.Panel3.Controls.Add(Me.cbo3Unit)
        Me.Panel3.Controls.Add(Me.lblPU2)
        Me.Panel3.Controls.Add(Me.txt2Unit)
        Me.Panel3.Controls.Add(Me.cbo2Unit)
        Me.Panel3.Controls.Add(Me.lblPU3)
        Me.Panel3.Controls.Add(Me.txt3Unit)
        Me.Panel3.Location = New System.Drawing.Point(445, 145)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(438, 295)
        Me.Panel3.TabIndex = 3597
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.Black
        Me.Label9.Location = New System.Drawing.Point(8, 9)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(43, 30)
        Me.Label9.TabIndex = 3566
        Me.Label9.Text = "Unit"
        '
        'btnSave
        '
        Me.btnSave.BackColor = System.Drawing.Color.Transparent
        Me.btnSave.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.btn_7_2026
        Me.btnSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnSave.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSave.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.ForeColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.btnSave.Location = New System.Drawing.Point(348, 452)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(189, 50)
        Me.btnSave.TabIndex = 3600
        Me.btnSave.Text = "Save"
        Me.btnSave.UseVisualStyleBackColor = False
        '
        'FrmItemSetup
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 26.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(887, 511)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel5)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmItemSetup"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Item Setup"
        Me.Panel5.ResumeLayout(False)
        Me.Panel5.PerformLayout()
        Me.pnlStockHints.ResumeLayout(False)
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Panel5 As Panel
    Friend WithEvents txtBarcode As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents txtStName As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents cboCatg As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtReorder As TextBox
    Friend WithEvents cboSubCatg As ComboBox
    Friend WithEvents cboBrdName As ComboBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents pnlStockHints As Panel
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents chkSaleCury As CheckBox
    Friend WithEvents chkNoTax As CheckBox
    Friend WithEvents chkNoQty As CheckBox
    Friend WithEvents chkConsig As CheckBox
    Friend WithEvents Panel2 As Panel
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents lblPU1 As Label
    Friend WithEvents txt1Unit As TextBox
    Friend WithEvents cbo1Unit As ComboBox
    Friend WithEvents cboSUnit As ComboBox
    Friend WithEvents cbo4Unit As ComboBox
    Friend WithEvents txt4Unit As TextBox
    Friend WithEvents txtSaleUName As TextBox
    Friend WithEvents lblPU4 As Label
    Friend WithEvents cbo3Unit As ComboBox
    Friend WithEvents txt3Unit As TextBox
    Friend WithEvents lblPU3 As Label
    Friend WithEvents cbo2Unit As ComboBox
    Friend WithEvents txt2Unit As TextBox
    Friend WithEvents lblPU2 As Label
    Friend WithEvents cboPUnit As ComboBox
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents btnSave As Button
    Friend WithEvents Label10 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents DataGridViewTextBoxColumn13 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn17 As DataGridViewTextBoxColumn
End Class
