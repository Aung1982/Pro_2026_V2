<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmCB_CATransfer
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
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmCB_CATransfer))
        Me.txtOCAccount = New System.Windows.Forms.TextBox()
        Me.cboOAccount = New System.Windows.Forms.ComboBox()
        Me.lblCounter = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtOBalance = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.txtToCAccount = New System.Windows.Forms.ComboBox()
        Me.txtToAccount = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtTranAmount = New System.Windows.Forms.TextBox()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.DgvRow = New System.Windows.Forms.DataGridView()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn15 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        CType(Me.DgvRow, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox3.SuspendLayout()
        Me.SuspendLayout()
        '
        'txtOCAccount
        '
        Me.txtOCAccount.BackColor = System.Drawing.Color.White
        Me.txtOCAccount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtOCAccount.Enabled = False
        Me.txtOCAccount.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.txtOCAccount.Location = New System.Drawing.Point(122, 20)
        Me.txtOCAccount.Name = "txtOCAccount"
        Me.txtOCAccount.Size = New System.Drawing.Size(190, 33)
        Me.txtOCAccount.TabIndex = 3500
        '
        'cboOAccount
        '
        Me.cboOAccount.BackColor = System.Drawing.Color.White
        Me.cboOAccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboOAccount.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboOAccount.ForeColor = System.Drawing.Color.Black
        Me.cboOAccount.FormattingEnabled = True
        Me.cboOAccount.Items.AddRange(New Object() {"ငွေလွဲရန်", "ငွေသွင်းရန်"})
        Me.cboOAccount.Location = New System.Drawing.Point(122, 59)
        Me.cboOAccount.Name = "cboOAccount"
        Me.cboOAccount.Size = New System.Drawing.Size(190, 34)
        Me.cboOAccount.TabIndex = 3497
        '
        'lblCounter
        '
        Me.lblCounter.AutoSize = True
        Me.lblCounter.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.lblCounter.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblCounter.Location = New System.Drawing.Point(5, 25)
        Me.lblCounter.Name = "lblCounter"
        Me.lblCounter.Size = New System.Drawing.Size(98, 26)
        Me.lblCounter.TabIndex = 3501
        Me.lblCounter.Text = "Cash Account"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(5, 104)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(63, 26)
        Me.Label1.TabIndex = 3503
        Me.Label1.Text = "Balance"
        '
        'txtOBalance
        '
        Me.txtOBalance.BackColor = System.Drawing.Color.White
        Me.txtOBalance.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtOBalance.Enabled = False
        Me.txtOBalance.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.txtOBalance.Location = New System.Drawing.Point(122, 99)
        Me.txtOBalance.Name = "txtOBalance"
        Me.txtOBalance.Size = New System.Drawing.Size(190, 33)
        Me.txtOBalance.TabIndex = 3502
        Me.txtOBalance.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(5, 61)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(63, 26)
        Me.Label3.TabIndex = 3504
        Me.Label3.Text = "Account"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.txtOCAccount)
        Me.GroupBox1.Controls.Add(Me.cboOAccount)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.lblCounter)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.txtOBalance)
        Me.GroupBox1.Location = New System.Drawing.Point(6, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(318, 145)
        Me.GroupBox1.TabIndex = 3506
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Your Account"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.txtToCAccount)
        Me.GroupBox2.Controls.Add(Me.txtToAccount)
        Me.GroupBox2.Controls.Add(Me.Label2)
        Me.GroupBox2.Controls.Add(Me.Label4)
        Me.GroupBox2.Controls.Add(Me.Label5)
        Me.GroupBox2.Controls.Add(Me.txtTranAmount)
        Me.GroupBox2.Location = New System.Drawing.Point(6, 167)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(318, 145)
        Me.GroupBox2.TabIndex = 3507
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "လက်ခံ"
        '
        'txtToCAccount
        '
        Me.txtToCAccount.BackColor = System.Drawing.Color.White
        Me.txtToCAccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.txtToCAccount.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtToCAccount.ForeColor = System.Drawing.Color.Black
        Me.txtToCAccount.FormattingEnabled = True
        Me.txtToCAccount.Items.AddRange(New Object() {"ငွေလွဲရန်", "ငွေသွင်းရန်"})
        Me.txtToCAccount.Location = New System.Drawing.Point(122, 18)
        Me.txtToCAccount.Name = "txtToCAccount"
        Me.txtToCAccount.Size = New System.Drawing.Size(190, 34)
        Me.txtToCAccount.TabIndex = 3505
        '
        'txtToAccount
        '
        Me.txtToAccount.BackColor = System.Drawing.Color.White
        Me.txtToAccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.txtToAccount.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtToAccount.ForeColor = System.Drawing.Color.Black
        Me.txtToAccount.FormattingEnabled = True
        Me.txtToAccount.Items.AddRange(New Object() {"ငွေလွဲရန်", "ငွေသွင်းရန်"})
        Me.txtToAccount.Location = New System.Drawing.Point(122, 60)
        Me.txtToAccount.Name = "txtToAccount"
        Me.txtToAccount.Size = New System.Drawing.Size(190, 34)
        Me.txtToAccount.TabIndex = 3497
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(5, 62)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(63, 26)
        Me.Label2.TabIndex = 3504
        Me.Label2.Text = "Account"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.Label4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label4.Location = New System.Drawing.Point(5, 26)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(98, 26)
        Me.Label4.TabIndex = 3501
        Me.Label4.Text = "Cash Account"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.Label5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label5.Location = New System.Drawing.Point(5, 105)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(116, 26)
        Me.Label5.TabIndex = 3503
        Me.Label5.Text = "Transfer Amount"
        '
        'txtTranAmount
        '
        Me.txtTranAmount.BackColor = System.Drawing.Color.White
        Me.txtTranAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtTranAmount.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.txtTranAmount.Location = New System.Drawing.Point(122, 100)
        Me.txtTranAmount.Name = "txtTranAmount"
        Me.txtTranAmount.Size = New System.Drawing.Size(190, 33)
        Me.txtTranAmount.TabIndex = 3502
        Me.txtTranAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Button4
        '
        Me.Button4.BackColor = System.Drawing.Color.White
        Me.Button4.BackgroundImage = Global.Ex.m.POS.My.Resources.Resources.sale_credit_sale
        Me.Button4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button4.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button4.ForeColor = System.Drawing.Color.White
        Me.Button4.Location = New System.Drawing.Point(190, 316)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(134, 35)
        Me.Button4.TabIndex = 3508
        Me.Button4.Text = "Transfer"
        Me.Button4.UseVisualStyleBackColor = False
        '
        'DgvRow
        '
        Me.DgvRow.AllowUserToAddRows = False
        Me.DgvRow.AllowUserToDeleteRows = False
        Me.DgvRow.BackgroundColor = System.Drawing.Color.White
        Me.DgvRow.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.DgvRow.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(49, Byte), Integer), CType(CType(49, Byte), Integer), CType(CType(83, Byte), Integer))
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(49, Byte), Integer), CType(CType(49, Byte), Integer), CType(CType(83, Byte), Integer))
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DgvRow.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.DgvRow.ColumnHeadersHeight = 30
        Me.DgvRow.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.DgvRow.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn6, Me.DataGridViewTextBoxColumn15, Me.Column2, Me.Column1})
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(CType(CType(218, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(218, Byte), Integer))
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(228, Byte), Integer), CType(CType(243, Byte), Integer))
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DgvRow.DefaultCellStyle = DataGridViewCellStyle4
        Me.DgvRow.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DgvRow.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.DgvRow.EnableHeadersVisualStyles = False
        Me.DgvRow.GridColor = System.Drawing.Color.White
        Me.DgvRow.Location = New System.Drawing.Point(3, 24)
        Me.DgvRow.Name = "DgvRow"
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(190, Byte), Integer))
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DgvRow.RowHeadersDefaultCellStyle = DataGridViewCellStyle5
        Me.DgvRow.RowHeadersVisible = False
        Me.DgvRow.RowHeadersWidth = 51
        Me.DgvRow.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect
        Me.DgvRow.Size = New System.Drawing.Size(312, 170)
        Me.DgvRow.TabIndex = 3509
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.DgvRow)
        Me.GroupBox3.Location = New System.Drawing.Point(6, 357)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(318, 197)
        Me.GroupBox3.TabIndex = 3508
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "မှတ်တမ်း (ပြင်/ဖျက်မရ မှားခဲ့ရင် ပြန်လွဲပါ)"
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.DataGridViewTextBoxColumn6.HeaderText = "Account"
        Me.DataGridViewTextBoxColumn6.MinimumWidth = 6
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        '
        'DataGridViewTextBoxColumn15
        '
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopRight
        DataGridViewCellStyle2.Format = "N2"
        Me.DataGridViewTextBoxColumn15.DefaultCellStyle = DataGridViewCellStyle2
        Me.DataGridViewTextBoxColumn15.HeaderText = "CASH"
        Me.DataGridViewTextBoxColumn15.MinimumWidth = 6
        Me.DataGridViewTextBoxColumn15.Name = "DataGridViewTextBoxColumn15"
        Me.DataGridViewTextBoxColumn15.Width = 90
        '
        'Column2
        '
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle3.Format = "N2"
        Me.Column2.DefaultCellStyle = DataGridViewCellStyle3
        Me.Column2.HeaderText = "BANK"
        Me.Column2.Name = "Column2"
        Me.Column2.Width = 90
        '
        'Column1
        '
        Me.Column1.HeaderText = "AID"
        Me.Column1.Name = "Column1"
        Me.Column1.Visible = False
        '
        'FrmCB_CATransfer
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(332, 559)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.Button4)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmCB_CATransfer"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "လုပ်ငန်းငွေလွှဲရန်"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        CType(Me.DgvRow, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox3.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents txtOCAccount As TextBox
    Friend WithEvents cboOAccount As ComboBox
    Friend WithEvents lblCounter As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents txtOBalance As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents txtToCAccount As ComboBox
    Friend WithEvents txtToAccount As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents txtTranAmount As TextBox
    Friend WithEvents Button4 As Button
    Friend WithEvents DgvRow As DataGridView
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents DataGridViewTextBoxColumn6 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn15 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
End Class
