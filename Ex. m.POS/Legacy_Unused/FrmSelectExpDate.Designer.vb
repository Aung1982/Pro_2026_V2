<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmSelectExpDate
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmSelectExpDate))
        Me.Button1 = New System.Windows.Forms.Button()
        Me.grpQty = New System.Windows.Forms.GroupBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtSlQty = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.cboExpDate = New System.Windows.Forms.ComboBox()
        Me.lbl4Unit = New System.Windows.Forms.Label()
        Me.txtPrQty = New System.Windows.Forms.TextBox()
        Me.grpQty.SuspendLayout()
        Me.SuspendLayout()
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.White
        Me.Button1.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.sale_credit_sale
        Me.Button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button1.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.Button1.ForeColor = System.Drawing.Color.White
        Me.Button1.Location = New System.Drawing.Point(206, 79)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(110, 35)
        Me.Button1.TabIndex = 3
        Me.Button1.Text = "OK"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'grpQty
        '
        Me.grpQty.Controls.Add(Me.Label1)
        Me.grpQty.Controls.Add(Me.txtSlQty)
        Me.grpQty.Controls.Add(Me.Label3)
        Me.grpQty.Controls.Add(Me.cboExpDate)
        Me.grpQty.Location = New System.Drawing.Point(6, 7)
        Me.grpQty.Name = "grpQty"
        Me.grpQty.Size = New System.Drawing.Size(316, 63)
        Me.grpQty.TabIndex = 1
        Me.grpQty.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label1.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label1.Location = New System.Drawing.Point(6, 72)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(153, 52)
        Me.Label1.TabIndex = 3416
        Me.Label1.Text = "လက်ကျန် အရေအတွက်" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "အရောင်း Unit"
        '
        'txtSlQty
        '
        Me.txtSlQty.Enabled = False
        Me.txtSlQty.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSlQty.Location = New System.Drawing.Point(160, 86)
        Me.txtSlQty.Multiline = True
        Me.txtSlQty.Name = "txtSlQty"
        Me.txtSlQty.Size = New System.Drawing.Size(145, 135)
        Me.txtSlQty.TabIndex = 3415
        Me.txtSlQty.Text = "0"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label3.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label3.Location = New System.Drawing.Point(6, 22)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(92, 26)
        Me.Label3.TabIndex = 3414
        Me.Label3.Text = "Expired Date"
        '
        'cboExpDate
        '
        Me.cboExpDate.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboExpDate.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboExpDate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboExpDate.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboExpDate.ForeColor = System.Drawing.Color.Black
        Me.cboExpDate.FormattingEnabled = True
        Me.cboExpDate.Location = New System.Drawing.Point(160, 18)
        Me.cboExpDate.Name = "cboExpDate"
        Me.cboExpDate.Size = New System.Drawing.Size(145, 34)
        Me.cboExpDate.TabIndex = 2
        '
        'lbl4Unit
        '
        Me.lbl4Unit.AutoSize = True
        Me.lbl4Unit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl4Unit.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.lbl4Unit.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.lbl4Unit.Location = New System.Drawing.Point(210, 321)
        Me.lbl4Unit.Name = "lbl4Unit"
        Me.lbl4Unit.Size = New System.Drawing.Size(153, 52)
        Me.lbl4Unit.TabIndex = 3412
        Me.lbl4Unit.Text = "လက်ကျန် အရေအတွက်" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Main Unit"
        Me.lbl4Unit.Visible = False
        '
        'txtPrQty
        '
        Me.txtPrQty.Enabled = False
        Me.txtPrQty.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPrQty.Location = New System.Drawing.Point(364, 326)
        Me.txtPrQty.Name = "txtPrQty"
        Me.txtPrQty.Size = New System.Drawing.Size(145, 33)
        Me.txtPrQty.TabIndex = 3
        Me.txtPrQty.Text = "0"
        Me.txtPrQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtPrQty.Visible = False
        '
        'FrmSelectExpDate
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(328, 121)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.grpQty)
        Me.Controls.Add(Me.txtPrQty)
        Me.Controls.Add(Me.lbl4Unit)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmSelectExpDate"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Expired Date ရွှေးရန်"
        Me.grpQty.ResumeLayout(False)
        Me.grpQty.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Button1 As Button
    Friend WithEvents grpQty As GroupBox
    Friend WithEvents Label3 As Label
    Friend WithEvents cboExpDate As ComboBox
    Friend WithEvents lbl4Unit As Label
    Friend WithEvents txtPrQty As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents txtSlQty As TextBox
End Class
