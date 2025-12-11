<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPrepaidExpensesPaid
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
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmPrepaidExpensesPaid))
        Me.txtCgnItm = New System.Windows.Forms.TextBox()
        Me.txtOName = New System.Windows.Forms.TextBox()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.txtPayAmt = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.DgvRow = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtPaidAmt = New System.Windows.Forms.TextBox()
        Me.txtAmount = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtRemark = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.btnStore = New System.Windows.Forms.PictureBox()
        Me.Button4 = New System.Windows.Forms.Button()
        CType(Me.DgvRow, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        CType(Me.btnStore, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtCgnItm
        '
        Me.txtCgnItm.BackColor = System.Drawing.Color.White
        Me.txtCgnItm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCgnItm.Enabled = False
        Me.txtCgnItm.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.txtCgnItm.Location = New System.Drawing.Point(161, 16)
        Me.txtCgnItm.Multiline = True
        Me.txtCgnItm.Name = "txtCgnItm"
        Me.txtCgnItm.Size = New System.Drawing.Size(210, 56)
        Me.txtCgnItm.TabIndex = 3632
        '
        'txtOName
        '
        Me.txtOName.BackColor = System.Drawing.Color.White
        Me.txtOName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtOName.Enabled = False
        Me.txtOName.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.txtOName.Location = New System.Drawing.Point(160, 78)
        Me.txtOName.Name = "txtOName"
        Me.txtOName.Size = New System.Drawing.Size(251, 33)
        Me.txtOName.TabIndex = 3617
        '
        'MenuStrip1
        '
        Me.MenuStrip1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.MenuStrip1.Dock = System.Windows.Forms.DockStyle.None
        Me.MenuStrip1.Font = New System.Drawing.Font("Pyidaungsu", 9.0!)
        Me.MenuStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.MenuStrip1.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.Table
        Me.MenuStrip1.Location = New System.Drawing.Point(48, 326)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(6, 4)
        Me.MenuStrip1.TabIndex = 3619
        Me.MenuStrip1.Text = "ကက"
        '
        'txtPayAmt
        '
        Me.txtPayAmt.BackColor = System.Drawing.Color.White
        Me.txtPayAmt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPayAmt.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.txtPayAmt.Location = New System.Drawing.Point(159, 224)
        Me.txtPayAmt.Name = "txtPayAmt"
        Me.txtPayAmt.Size = New System.Drawing.Size(251, 33)
        Me.txtPayAmt.TabIndex = 3629
        Me.txtPayAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.Label10.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label10.Location = New System.Drawing.Point(107, 80)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(50, 26)
        Me.Label10.TabIndex = 3616
        Me.Label10.Text = "အမည်"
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
        Me.DgvRow.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn6, Me.Column2, Me.Column1, Me.Column3})
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(CType(CType(218, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(218, Byte), Integer))
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(228, Byte), Integer), CType(CType(243, Byte), Integer))
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DgvRow.DefaultCellStyle = DataGridViewCellStyle3
        Me.DgvRow.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.DgvRow.EnableHeadersVisualStyles = False
        Me.DgvRow.GridColor = System.Drawing.Color.White
        Me.DgvRow.Location = New System.Drawing.Point(9, 314)
        Me.DgvRow.Name = "DgvRow"
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(190, Byte), Integer))
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DgvRow.RowHeadersDefaultCellStyle = DataGridViewCellStyle4
        Me.DgvRow.RowHeadersVisible = False
        Me.DgvRow.RowHeadersWidth = 51
        Me.DgvRow.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect
        Me.DgvRow.Size = New System.Drawing.Size(408, 236)
        Me.DgvRow.TabIndex = 3618
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.DataGridViewTextBoxColumn6.HeaderText = "Date"
        Me.DataGridViewTextBoxColumn6.MinimumWidth = 6
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        '
        'Column2
        '
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.Column2.DefaultCellStyle = DataGridViewCellStyle2
        Me.Column2.HeaderText = "AMOUNT"
        Me.Column2.Name = "Column2"
        Me.Column2.Width = 120
        '
        'Column1
        '
        Me.Column1.HeaderText = "AID"
        Me.Column1.Name = "Column1"
        Me.Column1.Visible = False
        '
        'Column3
        '
        Me.Column3.HeaderText = "SAID"
        Me.Column3.Name = "Column3"
        Me.Column3.Visible = False
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.Label6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label6.Location = New System.Drawing.Point(80, 226)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(77, 26)
        Me.Label6.TabIndex = 3630
        Me.Label6.Text = "ယခုပေးငွေ"
        '
        'txtPaidAmt
        '
        Me.txtPaidAmt.BackColor = System.Drawing.Color.White
        Me.txtPaidAmt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPaidAmt.Enabled = False
        Me.txtPaidAmt.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.txtPaidAmt.Location = New System.Drawing.Point(159, 187)
        Me.txtPaidAmt.Name = "txtPaidAmt"
        Me.txtPaidAmt.Size = New System.Drawing.Size(251, 33)
        Me.txtPaidAmt.TabIndex = 3627
        Me.txtPaidAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtAmount
        '
        Me.txtAmount.BackColor = System.Drawing.Color.White
        Me.txtAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAmount.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.txtAmount.Location = New System.Drawing.Point(160, 150)
        Me.txtAmount.Name = "txtAmount"
        Me.txtAmount.Size = New System.Drawing.Size(251, 33)
        Me.txtAmount.TabIndex = 3623
        Me.txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.Label8.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label8.Location = New System.Drawing.Point(89, 189)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(68, 26)
        Me.Label8.TabIndex = 3628
        Me.Label8.Text = "ပေးပြီးငွေ"
        '
        'txtRemark
        '
        Me.txtRemark.BackColor = System.Drawing.Color.White
        Me.txtRemark.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRemark.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.txtRemark.Location = New System.Drawing.Point(160, 114)
        Me.txtRemark.Name = "txtRemark"
        Me.txtRemark.Size = New System.Drawing.Size(251, 33)
        Me.txtRemark.TabIndex = 3620
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.Label4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label4.Location = New System.Drawing.Point(93, 116)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(64, 26)
        Me.Label4.TabIndex = 3621
        Me.Label4.Text = "မှတ်ချက်"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.Label5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label5.Location = New System.Drawing.Point(85, 152)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(72, 26)
        Me.Label5.TabIndex = 3624
        Me.Label5.Text = "ကျသင့်ငွေ"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(7, 19)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(150, 52)
        Me.Label2.TabIndex = 3622
        Me.Label2.Text = "အငှားအတွက်ကြိုပေး" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & " အသုံးစားရိတ် ခေါင်းစဉ်"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.txtCgnItm)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.txtOName)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.txtPayAmt)
        Me.GroupBox1.Controls.Add(Me.txtRemark)
        Me.GroupBox1.Controls.Add(Me.Label10)
        Me.GroupBox1.Controls.Add(Me.Label8)
        Me.GroupBox1.Controls.Add(Me.txtAmount)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.btnStore)
        Me.GroupBox1.Controls.Add(Me.txtPaidAmt)
        Me.GroupBox1.Location = New System.Drawing.Point(5, 7)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(417, 263)
        Me.GroupBox1.TabIndex = 3633
        Me.GroupBox1.TabStop = False
        '
        'btnStore
        '
        Me.btnStore.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.plus
        Me.btnStore.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnStore.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnStore.Location = New System.Drawing.Point(374, 16)
        Me.btnStore.Name = "btnStore"
        Me.btnStore.Size = New System.Drawing.Size(30, 30)
        Me.btnStore.TabIndex = 3631
        Me.btnStore.TabStop = False
        '
        'Button4
        '
        Me.Button4.BackColor = System.Drawing.Color.White
        Me.Button4.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.sale_credit_sale
        Me.Button4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button4.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button4.ForeColor = System.Drawing.Color.White
        Me.Button4.Location = New System.Drawing.Point(282, 276)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(134, 35)
        Me.Button4.TabIndex = 3626
        Me.Button4.Text = "SAVE"
        Me.Button4.UseVisualStyleBackColor = False
        '
        'frmPrepaidExpensesPaid
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(426, 553)
        Me.Controls.Add(Me.MenuStrip1)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.DgvRow)
        Me.Controls.Add(Me.Button4)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmPrepaidExpensesPaid"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frmPrepaidExpensesPaid"
        CType(Me.DgvRow, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.btnStore, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtCgnItm As TextBox
    Friend WithEvents txtOName As TextBox
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents txtPayAmt As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents DgvRow As DataGridView
    Friend WithEvents Label6 As Label
    Friend WithEvents txtPaidAmt As TextBox
    Friend WithEvents btnStore As PictureBox
    Friend WithEvents Button4 As Button
    Friend WithEvents txtAmount As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents txtRemark As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents DataGridViewTextBoxColumn6 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
End Class
