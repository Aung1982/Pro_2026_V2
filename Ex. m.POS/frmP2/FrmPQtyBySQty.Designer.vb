<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmPQtyBySQty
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmPQtyBySQty))
        Me.Button1 = New System.Windows.Forms.Button()
        Me.grpQty = New System.Windows.Forms.GroupBox()
        Me.txtSaleUnit = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtPQty = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.lbl4Unit = New System.Windows.Forms.Label()
        Me.txt4Unit = New System.Windows.Forms.TextBox()
        Me.lbl3Unit = New System.Windows.Forms.Label()
        Me.txt3Unit = New System.Windows.Forms.TextBox()
        Me.lbl2Unit = New System.Windows.Forms.Label()
        Me.txt2Unit = New System.Windows.Forms.TextBox()
        Me.lbl1Unit = New System.Windows.Forms.Label()
        Me.txt1Unit = New System.Windows.Forms.TextBox()
        Me.txtOQty1 = New System.Windows.Forms.TextBox()
        Me.txtOQty2 = New System.Windows.Forms.TextBox()
        Me.txtOQty3 = New System.Windows.Forms.TextBox()
        Me.txtOQty4 = New System.Windows.Forms.TextBox()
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
        Me.Button1.Location = New System.Drawing.Point(281, 207)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(124, 35)
        Me.Button1.TabIndex = 6
        Me.Button1.Text = "OK"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'grpQty
        '
        Me.grpQty.Controls.Add(Me.txtSaleUnit)
        Me.grpQty.Controls.Add(Me.Label1)
        Me.grpQty.Controls.Add(Me.txtPQty)
        Me.grpQty.Controls.Add(Me.Label3)
        Me.grpQty.Controls.Add(Me.lbl4Unit)
        Me.grpQty.Controls.Add(Me.txt4Unit)
        Me.grpQty.Controls.Add(Me.lbl3Unit)
        Me.grpQty.Controls.Add(Me.txt3Unit)
        Me.grpQty.Controls.Add(Me.lbl2Unit)
        Me.grpQty.Controls.Add(Me.txt2Unit)
        Me.grpQty.Controls.Add(Me.lbl1Unit)
        Me.grpQty.Controls.Add(Me.txt1Unit)
        Me.grpQty.Location = New System.Drawing.Point(10, 6)
        Me.grpQty.Name = "grpQty"
        Me.grpQty.Size = New System.Drawing.Size(395, 198)
        Me.grpQty.TabIndex = 8
        Me.grpQty.TabStop = False
        '
        'txtSaleUnit
        '
        Me.txtSaleUnit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSaleUnit.ForeColor = System.Drawing.Color.Black
        Me.txtSaleUnit.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.txtSaleUnit.Location = New System.Drawing.Point(80, 20)
        Me.txtSaleUnit.Name = "txtSaleUnit"
        Me.txtSaleUnit.Size = New System.Drawing.Size(309, 52)
        Me.txtSaleUnit.TabIndex = 3418
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label1.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label1.Location = New System.Drawing.Point(3, 161)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(129, 26)
        Me.Label1.TabIndex = 3417
        Me.Label1.Text = "အဝယ်အရေအတွက်"
        '
        'txtPQty
        '
        Me.txtPQty.Enabled = False
        Me.txtPQty.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPQty.Location = New System.Drawing.Point(166, 158)
        Me.txtPQty.Name = "txtPQty"
        Me.txtPQty.Size = New System.Drawing.Size(223, 33)
        Me.txtPQty.TabIndex = 3416
        Me.txtPQty.Text = "0"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label3.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label3.Location = New System.Drawing.Point(4, 20)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(70, 26)
        Me.Label3.TabIndex = 3414
        Me.Label3.Text = "Sale Unit"
        '
        'lbl4Unit
        '
        Me.lbl4Unit.AutoSize = True
        Me.lbl4Unit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl4Unit.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.lbl4Unit.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.lbl4Unit.Location = New System.Drawing.Point(209, 119)
        Me.lbl4Unit.Name = "lbl4Unit"
        Me.lbl4Unit.Size = New System.Drawing.Size(35, 26)
        Me.lbl4Unit.TabIndex = 3412
        Me.lbl4Unit.Text = "ထွာ"
        '
        'txt4Unit
        '
        Me.txt4Unit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt4Unit.Location = New System.Drawing.Point(299, 115)
        Me.txt4Unit.Name = "txt4Unit"
        Me.txt4Unit.Size = New System.Drawing.Size(90, 33)
        Me.txt4Unit.TabIndex = 5
        Me.txt4Unit.Text = "0"
        '
        'lbl3Unit
        '
        Me.lbl3Unit.AutoSize = True
        Me.lbl3Unit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl3Unit.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.lbl3Unit.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.lbl3Unit.Location = New System.Drawing.Point(209, 80)
        Me.lbl3Unit.Name = "lbl3Unit"
        Me.lbl3Unit.Size = New System.Drawing.Size(53, 26)
        Me.lbl3Unit.TabIndex = 3410
        Me.lbl3Unit.Text = "တောင်"
        '
        'txt3Unit
        '
        Me.txt3Unit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt3Unit.Location = New System.Drawing.Point(299, 75)
        Me.txt3Unit.Name = "txt3Unit"
        Me.txt3Unit.Size = New System.Drawing.Size(90, 33)
        Me.txt3Unit.TabIndex = 4
        Me.txt3Unit.Text = "0"
        '
        'lbl2Unit
        '
        Me.lbl2Unit.AutoSize = True
        Me.lbl2Unit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl2Unit.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.lbl2Unit.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.lbl2Unit.Location = New System.Drawing.Point(4, 121)
        Me.lbl2Unit.Name = "lbl2Unit"
        Me.lbl2Unit.Size = New System.Drawing.Size(30, 26)
        Me.lbl2Unit.TabIndex = 3408
        Me.lbl2Unit.Text = "ပေ"
        '
        'txt2Unit
        '
        Me.txt2Unit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt2Unit.Location = New System.Drawing.Point(80, 117)
        Me.txt2Unit.Name = "txt2Unit"
        Me.txt2Unit.Size = New System.Drawing.Size(90, 33)
        Me.txt2Unit.TabIndex = 3
        Me.txt2Unit.Text = "0"
        '
        'lbl1Unit
        '
        Me.lbl1Unit.AutoSize = True
        Me.lbl1Unit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl1Unit.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.lbl1Unit.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.lbl1Unit.Location = New System.Drawing.Point(4, 82)
        Me.lbl1Unit.Name = "lbl1Unit"
        Me.lbl1Unit.Size = New System.Drawing.Size(44, 26)
        Me.lbl1Unit.TabIndex = 3406
        Me.lbl1Unit.Text = "ကိုက်"
        '
        'txt1Unit
        '
        Me.txt1Unit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt1Unit.Location = New System.Drawing.Point(80, 77)
        Me.txt1Unit.Name = "txt1Unit"
        Me.txt1Unit.Size = New System.Drawing.Size(90, 33)
        Me.txt1Unit.TabIndex = 2
        Me.txt1Unit.Text = "0"
        '
        'txtOQty1
        '
        Me.txtOQty1.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOQty1.Location = New System.Drawing.Point(477, 41)
        Me.txtOQty1.Name = "txtOQty1"
        Me.txtOQty1.Size = New System.Drawing.Size(90, 33)
        Me.txtOQty1.TabIndex = 3416
        Me.txtOQty1.Visible = False
        '
        'txtOQty2
        '
        Me.txtOQty2.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOQty2.Location = New System.Drawing.Point(477, 78)
        Me.txtOQty2.Name = "txtOQty2"
        Me.txtOQty2.Size = New System.Drawing.Size(90, 33)
        Me.txtOQty2.TabIndex = 3417
        Me.txtOQty2.Visible = False
        '
        'txtOQty3
        '
        Me.txtOQty3.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOQty3.Location = New System.Drawing.Point(477, 115)
        Me.txtOQty3.Name = "txtOQty3"
        Me.txtOQty3.Size = New System.Drawing.Size(90, 33)
        Me.txtOQty3.TabIndex = 3418
        Me.txtOQty3.Visible = False
        '
        'txtOQty4
        '
        Me.txtOQty4.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOQty4.Location = New System.Drawing.Point(477, 154)
        Me.txtOQty4.Name = "txtOQty4"
        Me.txtOQty4.Size = New System.Drawing.Size(90, 33)
        Me.txtOQty4.TabIndex = 3419
        Me.txtOQty4.Visible = False
        '
        'FrmPQtyBySQty
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 26.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(412, 247)
        Me.Controls.Add(Me.txtOQty4)
        Me.Controls.Add(Me.txtOQty3)
        Me.Controls.Add(Me.txtOQty2)
        Me.Controls.Add(Me.txtOQty1)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.grpQty)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmPQtyBySQty"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "အရေအတွက်"
        Me.grpQty.ResumeLayout(False)
        Me.grpQty.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Button1 As Button
    Friend WithEvents grpQty As GroupBox
    Friend WithEvents Label3 As Label
    Friend WithEvents lbl4Unit As Label
    Friend WithEvents txt4Unit As TextBox
    Friend WithEvents lbl3Unit As Label
    Friend WithEvents txt3Unit As TextBox
    Friend WithEvents lbl2Unit As Label
    Friend WithEvents txt2Unit As TextBox
    Friend WithEvents lbl1Unit As Label
    Friend WithEvents txt1Unit As TextBox
    Friend WithEvents txtOQty1 As TextBox
    Friend WithEvents txtOQty2 As TextBox
    Friend WithEvents txtOQty3 As TextBox
    Friend WithEvents txtOQty4 As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents txtPQty As TextBox
    Friend WithEvents txtSaleUnit As Label
End Class
