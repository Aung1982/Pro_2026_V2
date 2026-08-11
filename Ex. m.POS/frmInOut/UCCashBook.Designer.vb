<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class UCCashBook
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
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
        Dim DataGridViewCellStyle13 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle14 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle15 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle16 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle17 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle18 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.dgvCashIn = New System.Windows.Forms.DataGridView()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column4 = New System.Windows.Forms.DataGridViewImageColumn()
        Me.lblStore = New System.Windows.Forms.Label()
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.pnlRightUnder = New System.Windows.Forms.Panel()
        Me.dgvCashOut = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewImageColumn1 = New System.Windows.Forms.DataGridViewImageColumn()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.lblTotalOutTotal = New System.Windows.Forms.Label()
        Me.lblClosingTotal = New System.Windows.Forms.Label()
        Me.lblTotalBankOutTotal = New System.Windows.Forms.Label()
        Me.lblTotalCashOutTotal = New System.Windows.Forms.Label()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.lblClosingBank = New System.Windows.Forms.Label()
        Me.lblClosingCash = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.lblTotalOutBank = New System.Windows.Forms.Label()
        Me.lblTotalOutCash = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.pnlLaftIUnder = New System.Windows.Forms.Panel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.lblTotalInTotal = New System.Windows.Forms.Label()
        Me.lblOpeningTotal = New System.Windows.Forms.Label()
        Me.lblTotalBankInTotal = New System.Windows.Forms.Label()
        Me.lblTotalCashInTotal = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.lblTotalInBank = New System.Windows.Forms.Label()
        Me.lblTotalInCash = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.lblOpeningBank = New System.Windows.Forms.Label()
        Me.lblOpeningCash = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.btnIn = New System.Windows.Forms.Panel()
        Me.picIn = New System.Windows.Forms.PictureBox()
        Me.lblIn = New System.Windows.Forms.Label()
        Me.btnOut = New System.Windows.Forms.Panel()
        Me.picOut = New System.Windows.Forms.PictureBox()
        Me.lblOut = New System.Windows.Forms.Label()
        Me.btnSearch = New System.Windows.Forms.PictureBox()
        CType(Me.dgvCashIn, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.pnlRightUnder.SuspendLayout()
        CType(Me.dgvCashOut, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel3.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlLaftIUnder.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.btnIn.SuspendLayout()
        CType(Me.picIn, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.btnOut.SuspendLayout()
        CType(Me.picOut, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnSearch, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvCashIn
        '
        Me.dgvCashIn.AllowUserToAddRows = False
        Me.dgvCashIn.AllowUserToDeleteRows = False
        Me.dgvCashIn.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvCashIn.BackgroundColor = System.Drawing.Color.White
        Me.dgvCashIn.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvCashIn.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle13.BackColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer))
        DataGridViewCellStyle13.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle13.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle13.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer))
        DataGridViewCellStyle13.SelectionForeColor = System.Drawing.Color.White
        DataGridViewCellStyle13.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvCashIn.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle13
        Me.dgvCashIn.ColumnHeadersHeight = 60
        Me.dgvCashIn.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvCashIn.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column1, Me.Column2, Me.Column3, Me.Column4})
        DataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle14.BackColor = System.Drawing.Color.FromArgb(CType(CType(218, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(218, Byte), Integer))
        DataGridViewCellStyle14.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle14.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle14.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(228, Byte), Integer), CType(CType(243, Byte), Integer))
        DataGridViewCellStyle14.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        DataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvCashIn.DefaultCellStyle = DataGridViewCellStyle14
        Me.dgvCashIn.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.dgvCashIn.EnableHeadersVisualStyles = False
        Me.dgvCashIn.GridColor = System.Drawing.Color.White
        Me.dgvCashIn.Location = New System.Drawing.Point(1, 1)
        Me.dgvCashIn.Name = "dgvCashIn"
        DataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle15.BackColor = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(190, Byte), Integer))
        DataGridViewCellStyle15.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle15.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle15.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle15.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle15.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvCashIn.RowHeadersDefaultCellStyle = DataGridViewCellStyle15
        Me.dgvCashIn.RowHeadersVisible = False
        Me.dgvCashIn.RowHeadersWidth = 51
        Me.dgvCashIn.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect
        Me.dgvCashIn.Size = New System.Drawing.Size(874, 631)
        Me.dgvCashIn.TabIndex = 3531
        '
        'Column1
        '
        Me.Column1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.Column1.HeaderText = "Description"
        Me.Column1.Name = "Column1"
        '
        'Column2
        '
        Me.Column2.HeaderText = "Cash"
        Me.Column2.Name = "Column2"
        Me.Column2.Width = 180
        '
        'Column3
        '
        Me.Column3.HeaderText = "Bank"
        Me.Column3.Name = "Column3"
        Me.Column3.Width = 180
        '
        'Column4
        '
        Me.Column4.HeaderText = "Details"
        Me.Column4.Name = "Column4"
        Me.Column4.Width = 60
        '
        'lblStore
        '
        Me.lblStore.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblStore.AutoSize = True
        Me.lblStore.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStore.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblStore.Location = New System.Drawing.Point(801, 66)
        Me.lblStore.Name = "lblStore"
        Me.lblStore.Size = New System.Drawing.Size(0, 26)
        Me.lblStore.TabIndex = 3533
        Me.lblStore.Visible = False
        '
        'BackgroundWorker1
        '
        Me.BackgroundWorker1.WorkerReportsProgress = True
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TableLayoutPanel1.ColumnCount = 3
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 10.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.pnlRightUnder, 2, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.Panel3, 2, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.pnlLaftIUnder, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.Panel1, 0, 1)
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(14, 110)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 2
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 151.0!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(1774, 790)
        Me.TableLayoutPanel1.TabIndex = 3563
        '
        'pnlRightUnder
        '
        Me.pnlRightUnder.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlRightUnder.BackColor = System.Drawing.Color.FromArgb(CType(CType(215, Byte), Integer), CType(CType(215, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pnlRightUnder.Controls.Add(Me.dgvCashOut)
        Me.pnlRightUnder.Location = New System.Drawing.Point(895, 3)
        Me.pnlRightUnder.Name = "pnlRightUnder"
        Me.pnlRightUnder.Size = New System.Drawing.Size(876, 633)
        Me.pnlRightUnder.TabIndex = 3568
        '
        'dgvCashOut
        '
        Me.dgvCashOut.AllowUserToAddRows = False
        Me.dgvCashOut.AllowUserToDeleteRows = False
        Me.dgvCashOut.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvCashOut.BackgroundColor = System.Drawing.Color.White
        Me.dgvCashOut.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvCashOut.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle16.BackColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer))
        DataGridViewCellStyle16.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle16.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle16.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer))
        DataGridViewCellStyle16.SelectionForeColor = System.Drawing.Color.White
        DataGridViewCellStyle16.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvCashOut.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle16
        Me.dgvCashOut.ColumnHeadersHeight = 60
        Me.dgvCashOut.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvCashOut.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.DataGridViewImageColumn1})
        DataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle17.BackColor = System.Drawing.Color.FromArgb(CType(CType(218, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(218, Byte), Integer))
        DataGridViewCellStyle17.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle17.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle17.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(228, Byte), Integer), CType(CType(243, Byte), Integer))
        DataGridViewCellStyle17.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        DataGridViewCellStyle17.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvCashOut.DefaultCellStyle = DataGridViewCellStyle17
        Me.dgvCashOut.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.dgvCashOut.EnableHeadersVisualStyles = False
        Me.dgvCashOut.GridColor = System.Drawing.Color.White
        Me.dgvCashOut.Location = New System.Drawing.Point(1, 1)
        Me.dgvCashOut.Name = "dgvCashOut"
        DataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle18.BackColor = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(190, Byte), Integer))
        DataGridViewCellStyle18.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle18.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle18.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle18.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle18.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvCashOut.RowHeadersDefaultCellStyle = DataGridViewCellStyle18
        Me.dgvCashOut.RowHeadersVisible = False
        Me.dgvCashOut.RowHeadersWidth = 51
        Me.dgvCashOut.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect
        Me.dgvCashOut.Size = New System.Drawing.Size(874, 631)
        Me.dgvCashOut.TabIndex = 3532
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.DataGridViewTextBoxColumn1.HeaderText = "Description"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.HeaderText = "Cash"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.Width = 180
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.HeaderText = "Bank"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.Width = 180
        '
        'DataGridViewImageColumn1
        '
        Me.DataGridViewImageColumn1.HeaderText = "Details"
        Me.DataGridViewImageColumn1.Name = "DataGridViewImageColumn1"
        Me.DataGridViewImageColumn1.Width = 60
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.PictureBox1)
        Me.Panel3.Controls.Add(Me.lblTotalOutTotal)
        Me.Panel3.Controls.Add(Me.lblClosingTotal)
        Me.Panel3.Controls.Add(Me.lblTotalBankOutTotal)
        Me.Panel3.Controls.Add(Me.lblTotalCashOutTotal)
        Me.Panel3.Controls.Add(Me.Label18)
        Me.Panel3.Controls.Add(Me.lblClosingBank)
        Me.Panel3.Controls.Add(Me.lblClosingCash)
        Me.Panel3.Controls.Add(Me.Label15)
        Me.Panel3.Controls.Add(Me.lblTotalOutBank)
        Me.Panel3.Controls.Add(Me.lblTotalOutCash)
        Me.Panel3.Controls.Add(Me.Label6)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel3.Location = New System.Drawing.Point(895, 642)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(876, 145)
        Me.Panel3.TabIndex = 3534
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.Color.White
        Me.PictureBox1.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.details_in_dgv
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PictureBox1.Location = New System.Drawing.Point(693, 60)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(30, 30)
        Me.PictureBox1.TabIndex = 3592
        Me.PictureBox1.TabStop = False
        '
        'lblTotalOutTotal
        '
        Me.lblTotalOutTotal.AutoSize = True
        Me.lblTotalOutTotal.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalOutTotal.ForeColor = System.Drawing.Color.Black
        Me.lblTotalOutTotal.Location = New System.Drawing.Point(255, 13)
        Me.lblTotalOutTotal.Name = "lblTotalOutTotal"
        Me.lblTotalOutTotal.Size = New System.Drawing.Size(24, 33)
        Me.lblTotalOutTotal.TabIndex = 3591
        Me.lblTotalOutTotal.Text = "0"
        Me.lblTotalOutTotal.Visible = False
        '
        'lblClosingTotal
        '
        Me.lblClosingTotal.AutoSize = True
        Me.lblClosingTotal.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblClosingTotal.ForeColor = System.Drawing.Color.Black
        Me.lblClosingTotal.Location = New System.Drawing.Point(255, 56)
        Me.lblClosingTotal.Name = "lblClosingTotal"
        Me.lblClosingTotal.Size = New System.Drawing.Size(24, 33)
        Me.lblClosingTotal.TabIndex = 3590
        Me.lblClosingTotal.Text = "0"
        Me.lblClosingTotal.Visible = False
        '
        'lblTotalBankOutTotal
        '
        Me.lblTotalBankOutTotal.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalBankOutTotal.ForeColor = System.Drawing.Color.Black
        Me.lblTotalBankOutTotal.Location = New System.Drawing.Point(541, 103)
        Me.lblTotalBankOutTotal.Name = "lblTotalBankOutTotal"
        Me.lblTotalBankOutTotal.Size = New System.Drawing.Size(143, 33)
        Me.lblTotalBankOutTotal.TabIndex = 3589
        Me.lblTotalBankOutTotal.Text = "0"
        Me.lblTotalBankOutTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblTotalCashOutTotal
        '
        Me.lblTotalCashOutTotal.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalCashOutTotal.ForeColor = System.Drawing.Color.Black
        Me.lblTotalCashOutTotal.Location = New System.Drawing.Point(379, 103)
        Me.lblTotalCashOutTotal.Name = "lblTotalCashOutTotal"
        Me.lblTotalCashOutTotal.Size = New System.Drawing.Size(143, 33)
        Me.lblTotalCashOutTotal.TabIndex = 3588
        Me.lblTotalCashOutTotal.Text = "0"
        Me.lblTotalCashOutTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label18.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label18.Location = New System.Drawing.Point(14, 103)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(71, 30)
        Me.Label18.TabIndex = 3587
        Me.Label18.Text = "စုစုပေါင်း"
        '
        'lblClosingBank
        '
        Me.lblClosingBank.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblClosingBank.ForeColor = System.Drawing.Color.Black
        Me.lblClosingBank.Location = New System.Drawing.Point(541, 59)
        Me.lblClosingBank.Name = "lblClosingBank"
        Me.lblClosingBank.Size = New System.Drawing.Size(143, 33)
        Me.lblClosingBank.TabIndex = 3586
        Me.lblClosingBank.Text = "0"
        Me.lblClosingBank.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblClosingCash
        '
        Me.lblClosingCash.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblClosingCash.ForeColor = System.Drawing.Color.Black
        Me.lblClosingCash.Location = New System.Drawing.Point(379, 59)
        Me.lblClosingCash.Name = "lblClosingCash"
        Me.lblClosingCash.Size = New System.Drawing.Size(143, 33)
        Me.lblClosingCash.TabIndex = 3585
        Me.lblClosingCash.Text = "0"
        Me.lblClosingCash.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label15.Location = New System.Drawing.Point(14, 59)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(104, 30)
        Me.Label15.TabIndex = 3584
        Me.Label15.Text = "စာရင်းပိတ်ငွေ"
        '
        'lblTotalOutBank
        '
        Me.lblTotalOutBank.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalOutBank.ForeColor = System.Drawing.Color.Black
        Me.lblTotalOutBank.Location = New System.Drawing.Point(541, 13)
        Me.lblTotalOutBank.Name = "lblTotalOutBank"
        Me.lblTotalOutBank.Size = New System.Drawing.Size(143, 33)
        Me.lblTotalOutBank.TabIndex = 3583
        Me.lblTotalOutBank.Text = "0"
        Me.lblTotalOutBank.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblTotalOutCash
        '
        Me.lblTotalOutCash.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalOutCash.ForeColor = System.Drawing.Color.Black
        Me.lblTotalOutCash.Location = New System.Drawing.Point(379, 13)
        Me.lblTotalOutCash.Name = "lblTotalOutCash"
        Me.lblTotalOutCash.Size = New System.Drawing.Size(143, 33)
        Me.lblTotalOutCash.TabIndex = 3582
        Me.lblTotalOutCash.Text = "0"
        Me.lblTotalOutCash.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label6.Location = New System.Drawing.Point(14, 13)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(127, 30)
        Me.Label6.TabIndex = 3581
        Me.Label6.Text = "ထွက်ငွေစုစုပေါင်း"
        '
        'pnlLaftIUnder
        '
        Me.pnlLaftIUnder.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlLaftIUnder.BackColor = System.Drawing.Color.FromArgb(CType(CType(215, Byte), Integer), CType(CType(215, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.pnlLaftIUnder.Controls.Add(Me.dgvCashIn)
        Me.pnlLaftIUnder.Location = New System.Drawing.Point(3, 3)
        Me.pnlLaftIUnder.Name = "pnlLaftIUnder"
        Me.pnlLaftIUnder.Size = New System.Drawing.Size(876, 633)
        Me.pnlLaftIUnder.TabIndex = 3567
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.lblTotalInTotal)
        Me.Panel1.Controls.Add(Me.lblOpeningTotal)
        Me.Panel1.Controls.Add(Me.lblTotalBankInTotal)
        Me.Panel1.Controls.Add(Me.lblTotalCashInTotal)
        Me.Panel1.Controls.Add(Me.Label12)
        Me.Panel1.Controls.Add(Me.lblTotalInBank)
        Me.Panel1.Controls.Add(Me.lblTotalInCash)
        Me.Panel1.Controls.Add(Me.Label9)
        Me.Panel1.Controls.Add(Me.lblOpeningBank)
        Me.Panel1.Controls.Add(Me.lblOpeningCash)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(3, 642)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(876, 145)
        Me.Panel1.TabIndex = 3533
        '
        'lblTotalInTotal
        '
        Me.lblTotalInTotal.AutoSize = True
        Me.lblTotalInTotal.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalInTotal.ForeColor = System.Drawing.Color.Black
        Me.lblTotalInTotal.Location = New System.Drawing.Point(217, 14)
        Me.lblTotalInTotal.Name = "lblTotalInTotal"
        Me.lblTotalInTotal.Size = New System.Drawing.Size(24, 33)
        Me.lblTotalInTotal.TabIndex = 3591
        Me.lblTotalInTotal.Text = "0"
        Me.lblTotalInTotal.Visible = False
        '
        'lblOpeningTotal
        '
        Me.lblOpeningTotal.AutoSize = True
        Me.lblOpeningTotal.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblOpeningTotal.ForeColor = System.Drawing.Color.Black
        Me.lblOpeningTotal.Location = New System.Drawing.Point(217, 57)
        Me.lblOpeningTotal.Name = "lblOpeningTotal"
        Me.lblOpeningTotal.Size = New System.Drawing.Size(24, 33)
        Me.lblOpeningTotal.TabIndex = 3590
        Me.lblOpeningTotal.Text = "0"
        Me.lblOpeningTotal.Visible = False
        '
        'lblTotalBankInTotal
        '
        Me.lblTotalBankInTotal.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalBankInTotal.ForeColor = System.Drawing.Color.Black
        Me.lblTotalBankInTotal.Location = New System.Drawing.Point(552, 103)
        Me.lblTotalBankInTotal.Name = "lblTotalBankInTotal"
        Me.lblTotalBankInTotal.Size = New System.Drawing.Size(143, 33)
        Me.lblTotalBankInTotal.TabIndex = 3589
        Me.lblTotalBankInTotal.Text = "0"
        Me.lblTotalBankInTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblTotalCashInTotal
        '
        Me.lblTotalCashInTotal.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalCashInTotal.ForeColor = System.Drawing.Color.Black
        Me.lblTotalCashInTotal.Location = New System.Drawing.Point(392, 103)
        Me.lblTotalCashInTotal.Name = "lblTotalCashInTotal"
        Me.lblTotalCashInTotal.Size = New System.Drawing.Size(143, 33)
        Me.lblTotalCashInTotal.TabIndex = 3588
        Me.lblTotalCashInTotal.Text = "0"
        Me.lblTotalCashInTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label12.Location = New System.Drawing.Point(14, 103)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(71, 30)
        Me.Label12.TabIndex = 3587
        Me.Label12.Text = "စုစုပေါင်း"
        '
        'lblTotalInBank
        '
        Me.lblTotalInBank.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalInBank.ForeColor = System.Drawing.Color.Black
        Me.lblTotalInBank.Location = New System.Drawing.Point(552, 14)
        Me.lblTotalInBank.Name = "lblTotalInBank"
        Me.lblTotalInBank.Size = New System.Drawing.Size(143, 33)
        Me.lblTotalInBank.TabIndex = 3586
        Me.lblTotalInBank.Text = "0"
        Me.lblTotalInBank.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblTotalInCash
        '
        Me.lblTotalInCash.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalInCash.ForeColor = System.Drawing.Color.Black
        Me.lblTotalInCash.Location = New System.Drawing.Point(392, 14)
        Me.lblTotalInCash.Name = "lblTotalInCash"
        Me.lblTotalInCash.Size = New System.Drawing.Size(143, 33)
        Me.lblTotalInCash.TabIndex = 3585
        Me.lblTotalInCash.Text = "0"
        Me.lblTotalInCash.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label9.Location = New System.Drawing.Point(14, 58)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(96, 30)
        Me.Label9.TabIndex = 3584
        Me.Label9.Text = "စာရင်းဖွင့်ငွေ"
        '
        'lblOpeningBank
        '
        Me.lblOpeningBank.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblOpeningBank.ForeColor = System.Drawing.Color.Black
        Me.lblOpeningBank.Location = New System.Drawing.Point(552, 57)
        Me.lblOpeningBank.Name = "lblOpeningBank"
        Me.lblOpeningBank.Size = New System.Drawing.Size(143, 33)
        Me.lblOpeningBank.TabIndex = 3583
        Me.lblOpeningBank.Text = "0"
        Me.lblOpeningBank.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblOpeningCash
        '
        Me.lblOpeningCash.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblOpeningCash.ForeColor = System.Drawing.Color.Black
        Me.lblOpeningCash.Location = New System.Drawing.Point(392, 57)
        Me.lblOpeningCash.Name = "lblOpeningCash"
        Me.lblOpeningCash.Size = New System.Drawing.Size(143, 33)
        Me.lblOpeningCash.TabIndex = 3582
        Me.lblOpeningCash.Text = "0"
        Me.lblOpeningCash.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(14, 15)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(111, 30)
        Me.Label3.TabIndex = 3581
        Me.Label3.Text = "ဝင်ငွေစုစုပေါင်း"
        '
        'btnIn
        '
        Me.btnIn.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnIn.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(107, Byte), Integer))
        Me.btnIn.Controls.Add(Me.picIn)
        Me.btnIn.Controls.Add(Me.lblIn)
        Me.btnIn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnIn.ForeColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.btnIn.Location = New System.Drawing.Point(669, 32)
        Me.btnIn.Name = "btnIn"
        Me.btnIn.Size = New System.Drawing.Size(224, 74)
        Me.btnIn.TabIndex = 3565
        '
        'picIn
        '
        Me.picIn.BackColor = System.Drawing.Color.Transparent
        Me.picIn.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.Plus_2026_2
        Me.picIn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.picIn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.picIn.Location = New System.Drawing.Point(23, 13)
        Me.picIn.Margin = New System.Windows.Forms.Padding(0)
        Me.picIn.Name = "picIn"
        Me.picIn.Padding = New System.Windows.Forms.Padding(5)
        Me.picIn.Size = New System.Drawing.Size(48, 48)
        Me.picIn.TabIndex = 3556
        Me.picIn.TabStop = False
        '
        'lblIn
        '
        Me.lblIn.AutoSize = True
        Me.lblIn.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblIn.ForeColor = System.Drawing.Color.White
        Me.lblIn.Location = New System.Drawing.Point(100, 21)
        Me.lblIn.Name = "lblIn"
        Me.lblIn.Size = New System.Drawing.Size(78, 33)
        Me.lblIn.TabIndex = 0
        Me.lblIn.Text = "ငွေအဝင်"
        '
        'btnOut
        '
        Me.btnOut.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnOut.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(107, Byte), Integer))
        Me.btnOut.Controls.Add(Me.picOut)
        Me.btnOut.Controls.Add(Me.lblOut)
        Me.btnOut.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnOut.ForeColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.btnOut.Location = New System.Drawing.Point(910, 32)
        Me.btnOut.Name = "btnOut"
        Me.btnOut.Size = New System.Drawing.Size(224, 74)
        Me.btnOut.TabIndex = 3566
        '
        'picOut
        '
        Me.picOut.BackColor = System.Drawing.Color.Transparent
        Me.picOut.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.Minus_2026_2
        Me.picOut.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.picOut.Cursor = System.Windows.Forms.Cursors.Hand
        Me.picOut.Location = New System.Drawing.Point(146, 13)
        Me.picOut.Margin = New System.Windows.Forms.Padding(0)
        Me.picOut.Name = "picOut"
        Me.picOut.Padding = New System.Windows.Forms.Padding(5)
        Me.picOut.Size = New System.Drawing.Size(48, 48)
        Me.picOut.TabIndex = 3556
        Me.picOut.TabStop = False
        '
        'lblOut
        '
        Me.lblOut.AutoSize = True
        Me.lblOut.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblOut.ForeColor = System.Drawing.Color.White
        Me.lblOut.Location = New System.Drawing.Point(33, 21)
        Me.lblOut.Name = "lblOut"
        Me.lblOut.Size = New System.Drawing.Size(95, 33)
        Me.lblOut.TabIndex = 0
        Me.lblOut.Text = "ငွေအထွက်"
        '
        'btnSearch
        '
        Me.btnSearch.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(107, Byte), Integer))
        Me.btnSearch.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.Serarch_7_2026
        Me.btnSearch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSearch.Location = New System.Drawing.Point(14, 32)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(209, 74)
        Me.btnSearch.TabIndex = 3564
        Me.btnSearch.TabStop = False
        '
        'UCCashBook
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.Controls.Add(Me.btnOut)
        Me.Controls.Add(Me.btnIn)
        Me.Controls.Add(Me.btnSearch)
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.Controls.Add(Me.lblStore)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.Name = "UCCashBook"
        Me.Size = New System.Drawing.Size(1800, 900)
        CType(Me.dgvCashIn, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.pnlRightUnder.ResumeLayout(False)
        CType(Me.dgvCashOut, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlLaftIUnder.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.btnIn.ResumeLayout(False)
        Me.btnIn.PerformLayout()
        CType(Me.picIn, System.ComponentModel.ISupportInitialize).EndInit()
        Me.btnOut.ResumeLayout(False)
        Me.btnOut.PerformLayout()
        CType(Me.picOut, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnSearch, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents dgvCashIn As DataGridView
    Friend WithEvents lblStore As Label
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents dgvCashOut As DataGridView
    Friend WithEvents Panel3 As Panel
    Friend WithEvents lblTotalBankOutTotal As Label
    Friend WithEvents lblTotalCashOutTotal As Label
    Friend WithEvents Label18 As Label
    Friend WithEvents lblClosingBank As Label
    Friend WithEvents lblClosingCash As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents lblTotalOutBank As Label
    Friend WithEvents lblTotalOutCash As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents lblTotalBankInTotal As Label
    Friend WithEvents lblTotalCashInTotal As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents lblTotalInBank As Label
    Friend WithEvents lblTotalInCash As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents lblOpeningBank As Label
    Friend WithEvents lblOpeningCash As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents lblOpeningTotal As Label
    Friend WithEvents lblTotalInTotal As Label
    Friend WithEvents lblTotalOutTotal As Label
    Friend WithEvents lblClosingTotal As Label
    Friend WithEvents btnSearch As PictureBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents btnIn As Panel
    Friend WithEvents picIn As PictureBox
    Friend WithEvents lblIn As Label
    Friend WithEvents btnOut As Panel
    Friend WithEvents picOut As PictureBox
    Friend WithEvents lblOut As Label
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewImageColumn
    Friend WithEvents pnlLaftIUnder As Panel
    Friend WithEvents pnlRightUnder As Panel
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewImageColumn1 As DataGridViewImageColumn
End Class
