<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmSalePacking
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmSalePacking))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.cboExpDate = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.cboSuPrice = New System.Windows.Forms.ComboBox()
        Me.lbl4Unit = New System.Windows.Forms.Label()
        Me.txt4Unit = New System.Windows.Forms.TextBox()
        Me.lbl3Unit = New System.Windows.Forms.Label()
        Me.txt3Unit = New System.Windows.Forms.TextBox()
        Me.lbl2Unit = New System.Windows.Forms.Label()
        Me.txt2Unit = New System.Windows.Forms.TextBox()
        Me.lbl1Unit = New System.Windows.Forms.Label()
        Me.txt1Unit = New System.Windows.Forms.TextBox()
        Me.txtPrQty = New System.Windows.Forms.TextBox()
        Me.txtSlQty = New System.Windows.Forms.TextBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label1.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label1.Location = New System.Drawing.Point(195, 364)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(92, 26)
        Me.Label1.TabIndex = 3416
        Me.Label1.Text = "Expired Date"
        '
        'cboExpDate
        '
        Me.cboExpDate.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboExpDate.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboExpDate.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.cboExpDate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboExpDate.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cboExpDate.Font = New System.Drawing.Font("Pyidaungsu", 15.75!)
        Me.cboExpDate.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.cboExpDate.FormattingEnabled = True
        Me.cboExpDate.Location = New System.Drawing.Point(290, 355)
        Me.cboExpDate.Name = "cboExpDate"
        Me.cboExpDate.Size = New System.Drawing.Size(202, 44)
        Me.cboExpDate.TabIndex = 6
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label3.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label3.Location = New System.Drawing.Point(195, 312)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(74, 26)
        Me.Label3.TabIndex = 3414
        Me.Label3.Text = "ရောင်းဈေး"
        '
        'cboSuPrice
        '
        Me.cboSuPrice.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboSuPrice.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboSuPrice.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.cboSuPrice.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboSuPrice.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cboSuPrice.Font = New System.Drawing.Font("Pyidaungsu", 15.75!)
        Me.cboSuPrice.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.cboSuPrice.FormattingEnabled = True
        Me.cboSuPrice.Items.AddRange(New Object() {"Retails (F10)", "Wholesales 1", "Wholesales 2", "Wholesales 3"})
        Me.cboSuPrice.Location = New System.Drawing.Point(290, 303)
        Me.cboSuPrice.Name = "cboSuPrice"
        Me.cboSuPrice.Size = New System.Drawing.Size(202, 44)
        Me.cboSuPrice.TabIndex = 5
        '
        'lbl4Unit
        '
        Me.lbl4Unit.AutoSize = True
        Me.lbl4Unit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl4Unit.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lbl4Unit.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.lbl4Unit.Location = New System.Drawing.Point(196, 262)
        Me.lbl4Unit.Name = "lbl4Unit"
        Me.lbl4Unit.Size = New System.Drawing.Size(35, 26)
        Me.lbl4Unit.TabIndex = 3412
        Me.lbl4Unit.Text = "ထွာ"
        '
        'txt4Unit
        '
        Me.txt4Unit.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.txt4Unit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt4Unit.Font = New System.Drawing.Font("Pyidaungsu", 15.75!)
        Me.txt4Unit.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.txt4Unit.Location = New System.Drawing.Point(290, 253)
        Me.txt4Unit.Name = "txt4Unit"
        Me.txt4Unit.Size = New System.Drawing.Size(202, 44)
        Me.txt4Unit.TabIndex = 4
        Me.txt4Unit.Text = "0"
        '
        'lbl3Unit
        '
        Me.lbl3Unit.AutoSize = True
        Me.lbl3Unit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl3Unit.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lbl3Unit.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.lbl3Unit.Location = New System.Drawing.Point(196, 207)
        Me.lbl3Unit.Name = "lbl3Unit"
        Me.lbl3Unit.Size = New System.Drawing.Size(53, 26)
        Me.lbl3Unit.TabIndex = 3410
        Me.lbl3Unit.Text = "တောင်"
        '
        'txt3Unit
        '
        Me.txt3Unit.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.txt3Unit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt3Unit.Font = New System.Drawing.Font("Pyidaungsu", 15.75!)
        Me.txt3Unit.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.txt3Unit.Location = New System.Drawing.Point(290, 202)
        Me.txt3Unit.Name = "txt3Unit"
        Me.txt3Unit.Size = New System.Drawing.Size(202, 44)
        Me.txt3Unit.TabIndex = 3
        Me.txt3Unit.Text = "0"
        '
        'lbl2Unit
        '
        Me.lbl2Unit.AutoSize = True
        Me.lbl2Unit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl2Unit.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lbl2Unit.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.lbl2Unit.Location = New System.Drawing.Point(196, 155)
        Me.lbl2Unit.Name = "lbl2Unit"
        Me.lbl2Unit.Size = New System.Drawing.Size(30, 26)
        Me.lbl2Unit.TabIndex = 3408
        Me.lbl2Unit.Text = "ပေ"
        '
        'txt2Unit
        '
        Me.txt2Unit.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.txt2Unit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt2Unit.Font = New System.Drawing.Font("Pyidaungsu", 15.75!)
        Me.txt2Unit.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.txt2Unit.Location = New System.Drawing.Point(290, 151)
        Me.txt2Unit.Name = "txt2Unit"
        Me.txt2Unit.Size = New System.Drawing.Size(202, 44)
        Me.txt2Unit.TabIndex = 2
        Me.txt2Unit.Text = "0"
        '
        'lbl1Unit
        '
        Me.lbl1Unit.AutoSize = True
        Me.lbl1Unit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl1Unit.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lbl1Unit.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.lbl1Unit.Location = New System.Drawing.Point(196, 106)
        Me.lbl1Unit.Name = "lbl1Unit"
        Me.lbl1Unit.Size = New System.Drawing.Size(44, 26)
        Me.lbl1Unit.TabIndex = 3406
        Me.lbl1Unit.Text = "ကိုက်"
        '
        'txt1Unit
        '
        Me.txt1Unit.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.txt1Unit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt1Unit.Font = New System.Drawing.Font("Pyidaungsu", 15.75!)
        Me.txt1Unit.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.txt1Unit.Location = New System.Drawing.Point(290, 101)
        Me.txt1Unit.Name = "txt1Unit"
        Me.txt1Unit.Size = New System.Drawing.Size(202, 44)
        Me.txt1Unit.TabIndex = 1
        Me.txt1Unit.Text = "0"
        '
        'txtPrQty
        '
        Me.txtPrQty.Enabled = False
        Me.txtPrQty.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPrQty.Location = New System.Drawing.Point(564, 431)
        Me.txtPrQty.Name = "txtPrQty"
        Me.txtPrQty.Size = New System.Drawing.Size(39, 33)
        Me.txtPrQty.TabIndex = 8
        Me.txtPrQty.Text = "0"
        Me.txtPrQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtPrQty.Visible = False
        '
        'txtSlQty
        '
        Me.txtSlQty.Enabled = False
        Me.txtSlQty.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSlQty.Location = New System.Drawing.Point(564, 490)
        Me.txtSlQty.Multiline = True
        Me.txtSlQty.Name = "txtSlQty"
        Me.txtSlQty.Size = New System.Drawing.Size(39, 10)
        Me.txtSlQty.TabIndex = 3416
        Me.txtSlQty.Text = "0"
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.White
        Me.Button1.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.sale_credit_sale
        Me.Button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button1.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.Button1.ForeColor = System.Drawing.Color.White
        Me.Button1.Location = New System.Drawing.Point(160, 405)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(388, 46)
        Me.Button1.TabIndex = 7
        Me.Button1.Text = "OK"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'TextBox1
        '
        Me.TextBox1.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.TextBox1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TextBox1.Enabled = False
        Me.TextBox1.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.TextBox1.Location = New System.Drawing.Point(19, 12)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(218, 33)
        Me.TextBox1.TabIndex = 3562
        Me.TextBox1.Text = "Sale"
        '
        'PictureBox1
        '
        Me.PictureBox1.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.close
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox1.Enabled = False
        Me.PictureBox1.Location = New System.Drawing.Point(629, 18)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(25, 25)
        Me.PictureBox1.TabIndex = 3561
        Me.PictureBox1.TabStop = False
        '
        'FrmSalePacking
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(660, 520)
        Me.Controls.Add(Me.TextBox1)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtSlQty)
        Me.Controls.Add(Me.txtPrQty)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.cboSuPrice)
        Me.Controls.Add(Me.lbl4Unit)
        Me.Controls.Add(Me.txt1Unit)
        Me.Controls.Add(Me.txt4Unit)
        Me.Controls.Add(Me.lbl1Unit)
        Me.Controls.Add(Me.lbl3Unit)
        Me.Controls.Add(Me.txt2Unit)
        Me.Controls.Add(Me.txt3Unit)
        Me.Controls.Add(Me.lbl2Unit)
        Me.Controls.Add(Me.cboExpDate)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmSalePacking"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "အရေအတွက်များထည့်ရန်"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lbl4Unit As Label
    Friend WithEvents txt4Unit As TextBox
    Friend WithEvents lbl3Unit As Label
    Friend WithEvents txt3Unit As TextBox
    Friend WithEvents lbl2Unit As Label
    Friend WithEvents txt2Unit As TextBox
    Friend WithEvents lbl1Unit As Label
    Friend WithEvents txt1Unit As TextBox
    Friend WithEvents Button1 As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents cboSuPrice As ComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents cboExpDate As ComboBox
    Friend WithEvents txtPrQty As TextBox
    Friend WithEvents txtSlQty As TextBox
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents PictureBox1 As PictureBox
End Class
