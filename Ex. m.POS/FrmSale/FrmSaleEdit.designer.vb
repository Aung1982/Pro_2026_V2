<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmSaleEdit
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmSaleEdit))
        Me.GrpStore = New System.Windows.Forms.GroupBox()
        Me.txtQty = New System.Windows.Forms.TextBox()
        Me.txtAmt = New System.Windows.Forms.TextBox()
        Me.txtPrice = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.OrgQty = New System.Windows.Forms.TextBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.grpQty = New System.Windows.Forms.GroupBox()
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
        Me.GrpStore.SuspendLayout()
        Me.grpQty.SuspendLayout()
        Me.SuspendLayout()
        '
        'GrpStore
        '
        Me.GrpStore.Controls.Add(Me.txtQty)
        Me.GrpStore.Controls.Add(Me.txtAmt)
        Me.GrpStore.Controls.Add(Me.txtPrice)
        Me.GrpStore.Controls.Add(Me.Label10)
        Me.GrpStore.Controls.Add(Me.Label14)
        Me.GrpStore.Controls.Add(Me.Label15)
        Me.GrpStore.Location = New System.Drawing.Point(6, 9)
        Me.GrpStore.Name = "GrpStore"
        Me.GrpStore.Size = New System.Drawing.Size(292, 121)
        Me.GrpStore.TabIndex = 3172
        Me.GrpStore.TabStop = False
        '
        'txtQty
        '
        Me.txtQty.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtQty.Location = New System.Drawing.Point(147, 14)
        Me.txtQty.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtQty.Name = "txtQty"
        Me.txtQty.Size = New System.Drawing.Size(141, 30)
        Me.txtQty.TabIndex = 20
        Me.txtQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtAmt
        '
        Me.txtAmt.Enabled = False
        Me.txtAmt.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAmt.Location = New System.Drawing.Point(147, 85)
        Me.txtAmt.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtAmt.Name = "txtAmt"
        Me.txtAmt.Size = New System.Drawing.Size(141, 30)
        Me.txtAmt.TabIndex = 19
        Me.txtAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtPrice
        '
        Me.txtPrice.Enabled = False
        Me.txtPrice.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPrice.Location = New System.Drawing.Point(147, 49)
        Me.txtPrice.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtPrice.Name = "txtPrice"
        Me.txtPrice.Size = New System.Drawing.Size(141, 30)
        Me.txtPrice.TabIndex = 18
        Me.txtPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label10.Location = New System.Drawing.Point(4, 18)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(128, 22)
        Me.Label10.TabIndex = 0
        Me.Label10.Text = "အရောင်း အရေအတွက်"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label14.Location = New System.Drawing.Point(4, 54)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(30, 22)
        Me.Label14.TabIndex = 2
        Me.Label14.Text = "နှုန်း"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label15.Location = New System.Drawing.Point(4, 90)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(63, 22)
        Me.Label15.TabIndex = 4
        Me.Label15.Text = "ကျသင့်ငွေ"
        '
        'OrgQty
        '
        Me.OrgQty.Location = New System.Drawing.Point(18, 140)
        Me.OrgQty.Name = "OrgQty"
        Me.OrgQty.Size = New System.Drawing.Size(30, 28)
        Me.OrgQty.TabIndex = 3171
        Me.OrgQty.Visible = False
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button1.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.ForeColor = System.Drawing.Color.White
        Me.Button1.Location = New System.Drawing.Point(164, 132)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(134, 35)
        Me.Button1.TabIndex = 3290
        Me.Button1.Text = "Ok"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'grpQty
        '
        Me.grpQty.Controls.Add(Me.Label3)
        Me.grpQty.Controls.Add(Me.cboSuPrice)
        Me.grpQty.Controls.Add(Me.lbl4Unit)
        Me.grpQty.Controls.Add(Me.txt4Unit)
        Me.grpQty.Controls.Add(Me.lbl3Unit)
        Me.grpQty.Controls.Add(Me.txt3Unit)
        Me.grpQty.Controls.Add(Me.lbl2Unit)
        Me.grpQty.Controls.Add(Me.txt2Unit)
        Me.grpQty.Controls.Add(Me.lbl1Unit)
        Me.grpQty.Controls.Add(Me.txt1Unit)
        Me.grpQty.Location = New System.Drawing.Point(336, 12)
        Me.grpQty.Name = "grpQty"
        Me.grpQty.Size = New System.Drawing.Size(206, 223)
        Me.grpQty.TabIndex = 3291
        Me.grpQty.TabStop = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold)
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label3.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label3.Location = New System.Drawing.Point(2, 187)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(64, 22)
        Me.Label3.TabIndex = 3414
        Me.Label3.Text = "ရောင်းဈေး"
        '
        'cboSuPrice
        '
        Me.cboSuPrice.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboSuPrice.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboSuPrice.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboSuPrice.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold)
        Me.cboSuPrice.ForeColor = System.Drawing.Color.Black
        Me.cboSuPrice.FormattingEnabled = True
        Me.cboSuPrice.Items.AddRange(New Object() {"Retails (F10)", "Wholesales 1", "Wholesales 2", "Wholesales 3"})
        Me.cboSuPrice.Location = New System.Drawing.Point(83, 177)
        Me.cboSuPrice.Name = "cboSuPrice"
        Me.cboSuPrice.Size = New System.Drawing.Size(114, 35)
        Me.cboSuPrice.TabIndex = 3413
        '
        'lbl4Unit
        '
        Me.lbl4Unit.AutoSize = True
        Me.lbl4Unit.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl4Unit.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.lbl4Unit.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.lbl4Unit.Location = New System.Drawing.Point(7, 142)
        Me.lbl4Unit.Name = "lbl4Unit"
        Me.lbl4Unit.Size = New System.Drawing.Size(30, 22)
        Me.lbl4Unit.TabIndex = 3412
        Me.lbl4Unit.Text = "ထွာ"
        '
        'txt4Unit
        '
        Me.txt4Unit.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt4Unit.Location = New System.Drawing.Point(83, 136)
        Me.txt4Unit.Name = "txt4Unit"
        Me.txt4Unit.Size = New System.Drawing.Size(114, 35)
        Me.txt4Unit.TabIndex = 4
        Me.txt4Unit.Text = "0"
        '
        'lbl3Unit
        '
        Me.lbl3Unit.AutoSize = True
        Me.lbl3Unit.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl3Unit.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.lbl3Unit.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.lbl3Unit.Location = New System.Drawing.Point(7, 102)
        Me.lbl3Unit.Name = "lbl3Unit"
        Me.lbl3Unit.Size = New System.Drawing.Size(45, 22)
        Me.lbl3Unit.TabIndex = 3410
        Me.lbl3Unit.Text = "တောင်"
        '
        'txt3Unit
        '
        Me.txt3Unit.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt3Unit.Location = New System.Drawing.Point(83, 96)
        Me.txt3Unit.Name = "txt3Unit"
        Me.txt3Unit.Size = New System.Drawing.Size(114, 35)
        Me.txt3Unit.TabIndex = 3
        Me.txt3Unit.Text = "0"
        '
        'lbl2Unit
        '
        Me.lbl2Unit.AutoSize = True
        Me.lbl2Unit.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl2Unit.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.lbl2Unit.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.lbl2Unit.Location = New System.Drawing.Point(7, 62)
        Me.lbl2Unit.Name = "lbl2Unit"
        Me.lbl2Unit.Size = New System.Drawing.Size(25, 22)
        Me.lbl2Unit.TabIndex = 3408
        Me.lbl2Unit.Text = "ပေ"
        '
        'txt2Unit
        '
        Me.txt2Unit.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt2Unit.Location = New System.Drawing.Point(83, 56)
        Me.txt2Unit.Name = "txt2Unit"
        Me.txt2Unit.Size = New System.Drawing.Size(114, 35)
        Me.txt2Unit.TabIndex = 2
        Me.txt2Unit.Text = "0"
        '
        'lbl1Unit
        '
        Me.lbl1Unit.AutoSize = True
        Me.lbl1Unit.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl1Unit.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.lbl1Unit.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.lbl1Unit.Location = New System.Drawing.Point(7, 22)
        Me.lbl1Unit.Name = "lbl1Unit"
        Me.lbl1Unit.Size = New System.Drawing.Size(38, 22)
        Me.lbl1Unit.TabIndex = 3406
        Me.lbl1Unit.Text = "ကိုက်"
        '
        'txt1Unit
        '
        Me.txt1Unit.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt1Unit.Location = New System.Drawing.Point(83, 16)
        Me.txt1Unit.Name = "txt1Unit"
        Me.txt1Unit.Size = New System.Drawing.Size(114, 35)
        Me.txt1Unit.TabIndex = 1
        Me.txt1Unit.Text = "0"
        '
        'FrmSaleEdit
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(706, 305)
        Me.Controls.Add(Me.grpQty)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.GrpStore)
        Me.Controls.Add(Me.OrgQty)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmSaleEdit"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "အရောင်းပြင်ရန်"
        Me.GrpStore.ResumeLayout(False)
        Me.GrpStore.PerformLayout()
        Me.grpQty.ResumeLayout(False)
        Me.grpQty.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents GrpStore As GroupBox
    Friend WithEvents txtQty As TextBox
    Friend WithEvents txtAmt As TextBox
    Friend WithEvents txtPrice As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents OrgQty As TextBox
    Friend WithEvents Button1 As Button
    Friend WithEvents grpQty As GroupBox
    Friend WithEvents Label3 As Label
    Friend WithEvents cboSuPrice As ComboBox
    Friend WithEvents lbl4Unit As Label
    Friend WithEvents txt4Unit As TextBox
    Friend WithEvents lbl3Unit As Label
    Friend WithEvents txt3Unit As TextBox
    Friend WithEvents lbl2Unit As Label
    Friend WithEvents txt2Unit As TextBox
    Friend WithEvents lbl1Unit As Label
    Friend WithEvents txt1Unit As TextBox
End Class
