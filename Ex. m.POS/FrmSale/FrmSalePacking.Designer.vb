<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmSalePacking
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
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label1.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label1.Location = New System.Drawing.Point(322, 223)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(92, 26)
        Me.Label1.TabIndex = 3416
        Me.Label1.Text = "Expired Date"
        '
        'cboExpDate
        '
        Me.cboExpDate.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboExpDate.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboExpDate.BackColor = System.Drawing.Color.White
        Me.cboExpDate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboExpDate.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboExpDate.ForeColor = System.Drawing.Color.Black
        Me.cboExpDate.FormattingEnabled = True
        Me.cboExpDate.Location = New System.Drawing.Point(188, 217)
        Me.cboExpDate.Name = "cboExpDate"
        Me.cboExpDate.Size = New System.Drawing.Size(128, 34)
        Me.cboExpDate.TabIndex = 6
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Black
        Me.Label3.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label3.Location = New System.Drawing.Point(322, 186)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(131, 26)
        Me.Label3.TabIndex = 3414
        Me.Label3.Text = "ဈေးဖြင့်ရောင်းပါမည်"
        '
        'cboSuPrice
        '
        Me.cboSuPrice.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboSuPrice.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboSuPrice.BackColor = System.Drawing.Color.White
        Me.cboSuPrice.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboSuPrice.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboSuPrice.ForeColor = System.Drawing.Color.Black
        Me.cboSuPrice.FormattingEnabled = True
        Me.cboSuPrice.Items.AddRange(New Object() {"Retails (F10)", "Wholesales 1", "Wholesales 2", "Wholesales 3"})
        Me.cboSuPrice.Location = New System.Drawing.Point(188, 179)
        Me.cboSuPrice.Name = "cboSuPrice"
        Me.cboSuPrice.Size = New System.Drawing.Size(128, 34)
        Me.cboSuPrice.TabIndex = 5
        '
        'lbl4Unit
        '
        Me.lbl4Unit.AutoSize = True
        Me.lbl4Unit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl4Unit.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.lbl4Unit.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.lbl4Unit.Location = New System.Drawing.Point(322, 148)
        Me.lbl4Unit.Name = "lbl4Unit"
        Me.lbl4Unit.Size = New System.Drawing.Size(35, 26)
        Me.lbl4Unit.TabIndex = 3412
        Me.lbl4Unit.Text = "ထွာ"
        '
        'txt4Unit
        '
        Me.txt4Unit.BackColor = System.Drawing.Color.White
        Me.txt4Unit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt4Unit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt4Unit.ForeColor = System.Drawing.Color.Black
        Me.txt4Unit.Location = New System.Drawing.Point(188, 142)
        Me.txt4Unit.Name = "txt4Unit"
        Me.txt4Unit.Size = New System.Drawing.Size(128, 33)
        Me.txt4Unit.TabIndex = 4
        Me.txt4Unit.Text = "0"
        '
        'lbl3Unit
        '
        Me.lbl3Unit.AutoSize = True
        Me.lbl3Unit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl3Unit.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.lbl3Unit.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.lbl3Unit.Location = New System.Drawing.Point(322, 111)
        Me.lbl3Unit.Name = "lbl3Unit"
        Me.lbl3Unit.Size = New System.Drawing.Size(53, 26)
        Me.lbl3Unit.TabIndex = 3410
        Me.lbl3Unit.Text = "တောင်"
        '
        'txt3Unit
        '
        Me.txt3Unit.BackColor = System.Drawing.Color.White
        Me.txt3Unit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt3Unit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt3Unit.ForeColor = System.Drawing.Color.Black
        Me.txt3Unit.Location = New System.Drawing.Point(188, 106)
        Me.txt3Unit.Name = "txt3Unit"
        Me.txt3Unit.Size = New System.Drawing.Size(128, 33)
        Me.txt3Unit.TabIndex = 3
        Me.txt3Unit.Text = "0"
        '
        'lbl2Unit
        '
        Me.lbl2Unit.AutoSize = True
        Me.lbl2Unit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl2Unit.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.lbl2Unit.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.lbl2Unit.Location = New System.Drawing.Point(322, 75)
        Me.lbl2Unit.Name = "lbl2Unit"
        Me.lbl2Unit.Size = New System.Drawing.Size(30, 26)
        Me.lbl2Unit.TabIndex = 3408
        Me.lbl2Unit.Text = "ပေ"
        '
        'txt2Unit
        '
        Me.txt2Unit.BackColor = System.Drawing.Color.White
        Me.txt2Unit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt2Unit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt2Unit.ForeColor = System.Drawing.Color.Black
        Me.txt2Unit.Location = New System.Drawing.Point(188, 70)
        Me.txt2Unit.Name = "txt2Unit"
        Me.txt2Unit.Size = New System.Drawing.Size(128, 33)
        Me.txt2Unit.TabIndex = 2
        Me.txt2Unit.Text = "0"
        '
        'lbl1Unit
        '
        Me.lbl1Unit.AutoSize = True
        Me.lbl1Unit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl1Unit.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.lbl1Unit.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.lbl1Unit.Location = New System.Drawing.Point(322, 39)
        Me.lbl1Unit.Name = "lbl1Unit"
        Me.lbl1Unit.Size = New System.Drawing.Size(44, 26)
        Me.lbl1Unit.TabIndex = 3406
        Me.lbl1Unit.Text = "ကိုက်"
        '
        'txt1Unit
        '
        Me.txt1Unit.BackColor = System.Drawing.Color.White
        Me.txt1Unit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt1Unit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt1Unit.ForeColor = System.Drawing.Color.Black
        Me.txt1Unit.Location = New System.Drawing.Point(188, 33)
        Me.txt1Unit.Name = "txt1Unit"
        Me.txt1Unit.Size = New System.Drawing.Size(128, 33)
        Me.txt1Unit.TabIndex = 1
        Me.txt1Unit.Text = "0"
        '
        'txtPrQty
        '
        Me.txtPrQty.Enabled = False
        Me.txtPrQty.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPrQty.Location = New System.Drawing.Point(12, 50)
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
        Me.txtSlQty.Location = New System.Drawing.Point(59, 362)
        Me.txtSlQty.Multiline = True
        Me.txtSlQty.Name = "txtSlQty"
        Me.txtSlQty.Size = New System.Drawing.Size(39, 10)
        Me.txtSlQty.TabIndex = 3416
        Me.txtSlQty.Text = "0"
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.Panel1.Controls.Add(Me.Button2)
        Me.Panel1.Controls.Add(Me.Button1)
        Me.Panel1.Location = New System.Drawing.Point(-1, 269)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(562, 72)
        Me.Panel1.TabIndex = 3417
        '
        'Button2
        '
        Me.Button2.BackColor = System.Drawing.Color.Transparent
        Me.Button2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button2.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.Button2.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.Button2.Location = New System.Drawing.Point(46, 11)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(189, 50)
        Me.Button2.TabIndex = 8
        Me.Button2.Text = "Cancel"
        Me.Button2.UseVisualStyleBackColor = False
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.Transparent
        Me.Button1.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.bg_btn_ok
        Me.Button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button1.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.Button1.Location = New System.Drawing.Point(325, 11)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(189, 50)
        Me.Button1.TabIndex = 7
        Me.Button1.Text = "OK"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'FrmSalePacking
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(559, 340)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtSlQty)
        Me.Controls.Add(Me.txtPrQty)
        Me.Controls.Add(Me.Label3)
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
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmSalePacking"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "ရောင်းမည့်အရေအတွက်"
        Me.Panel1.ResumeLayout(False)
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
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Button2 As Button
End Class
