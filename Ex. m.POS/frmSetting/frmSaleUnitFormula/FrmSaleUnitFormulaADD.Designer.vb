<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmSaleUnitFormulaADD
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmSaleUnitFormulaADD))
        Me.AID = New System.Windows.Forms.TextBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.cboPUnit = New System.Windows.Forms.ComboBox()
        Me.txt1Unit = New System.Windows.Forms.TextBox()
        Me.cbo1Unit = New System.Windows.Forms.ComboBox()
        Me.txt2Unit = New System.Windows.Forms.TextBox()
        Me.cbo2Unit = New System.Windows.Forms.ComboBox()
        Me.txt4Unit = New System.Windows.Forms.TextBox()
        Me.cbo4Unit = New System.Windows.Forms.ComboBox()
        Me.txt3Unit = New System.Windows.Forms.TextBox()
        Me.cbo3Unit = New System.Windows.Forms.ComboBox()
        Me.GroupBox7 = New System.Windows.Forms.GroupBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.PAID = New System.Windows.Forms.TextBox()
        Me.Button16 = New System.Windows.Forms.Button()
        Me.txtSaleUName = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.lblPU4 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.lblPU3 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.lblPU2 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.lblPU1 = New System.Windows.Forms.Label()
        Me.GroupBox7.SuspendLayout()
        Me.SuspendLayout()
        '
        'AID
        '
        Me.AID.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.AID.Location = New System.Drawing.Point(42, 525)
        Me.AID.Name = "AID"
        Me.AID.Size = New System.Drawing.Size(25, 28)
        Me.AID.TabIndex = 12
        Me.AID.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.AID.Visible = False
        '
        'Button1
        '
        Me.Button1.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.plus
        Me.Button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button1.ForeColor = System.Drawing.Color.White
        Me.Button1.Location = New System.Drawing.Point(344, 5)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(29, 29)
        Me.Button1.TabIndex = 2
        Me.Button1.UseVisualStyleBackColor = True
        '
        'cboPUnit
        '
        Me.cboPUnit.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboPUnit.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboPUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboPUnit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboPUnit.FormattingEnabled = True
        Me.cboPUnit.Location = New System.Drawing.Point(5, 3)
        Me.cboPUnit.Name = "cboPUnit"
        Me.cboPUnit.Size = New System.Drawing.Size(333, 34)
        Me.cboPUnit.TabIndex = 1
        '
        'txt1Unit
        '
        Me.txt1Unit.BackColor = System.Drawing.Color.White
        Me.txt1Unit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt1Unit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt1Unit.Location = New System.Drawing.Point(263, 300)
        Me.txt1Unit.Name = "txt1Unit"
        Me.txt1Unit.Size = New System.Drawing.Size(87, 33)
        Me.txt1Unit.TabIndex = 5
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
        Me.cbo1Unit.Location = New System.Drawing.Point(354, 300)
        Me.cbo1Unit.Name = "cbo1Unit"
        Me.cbo1Unit.Size = New System.Drawing.Size(132, 34)
        Me.cbo1Unit.TabIndex = 6
        Me.cbo1Unit.Visible = False
        '
        'txt2Unit
        '
        Me.txt2Unit.BackColor = System.Drawing.Color.White
        Me.txt2Unit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt2Unit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt2Unit.Location = New System.Drawing.Point(150, 43)
        Me.txt2Unit.Name = "txt2Unit"
        Me.txt2Unit.Size = New System.Drawing.Size(87, 33)
        Me.txt2Unit.TabIndex = 7
        Me.txt2Unit.Text = "0"
        Me.txt2Unit.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'cbo2Unit
        '
        Me.cbo2Unit.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cbo2Unit.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cbo2Unit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.cbo2Unit.FormattingEnabled = True
        Me.cbo2Unit.Location = New System.Drawing.Point(241, 43)
        Me.cbo2Unit.Name = "cbo2Unit"
        Me.cbo2Unit.Size = New System.Drawing.Size(132, 34)
        Me.cbo2Unit.TabIndex = 8
        '
        'txt4Unit
        '
        Me.txt4Unit.BackColor = System.Drawing.Color.White
        Me.txt4Unit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt4Unit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt4Unit.Location = New System.Drawing.Point(150, 115)
        Me.txt4Unit.Name = "txt4Unit"
        Me.txt4Unit.Size = New System.Drawing.Size(87, 33)
        Me.txt4Unit.TabIndex = 11
        Me.txt4Unit.Text = "0"
        Me.txt4Unit.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'cbo4Unit
        '
        Me.cbo4Unit.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cbo4Unit.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cbo4Unit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.cbo4Unit.FormattingEnabled = True
        Me.cbo4Unit.Location = New System.Drawing.Point(241, 115)
        Me.cbo4Unit.Name = "cbo4Unit"
        Me.cbo4Unit.Size = New System.Drawing.Size(132, 34)
        Me.cbo4Unit.TabIndex = 12
        '
        'txt3Unit
        '
        Me.txt3Unit.BackColor = System.Drawing.Color.White
        Me.txt3Unit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt3Unit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt3Unit.Location = New System.Drawing.Point(150, 79)
        Me.txt3Unit.Name = "txt3Unit"
        Me.txt3Unit.Size = New System.Drawing.Size(87, 33)
        Me.txt3Unit.TabIndex = 9
        Me.txt3Unit.Text = "0"
        Me.txt3Unit.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'cbo3Unit
        '
        Me.cbo3Unit.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cbo3Unit.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cbo3Unit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.cbo3Unit.FormattingEnabled = True
        Me.cbo3Unit.Location = New System.Drawing.Point(241, 79)
        Me.cbo3Unit.Name = "cbo3Unit"
        Me.cbo3Unit.Size = New System.Drawing.Size(132, 34)
        Me.cbo3Unit.TabIndex = 10
        '
        'GroupBox7
        '
        Me.GroupBox7.Controls.Add(Me.Label1)
        Me.GroupBox7.Location = New System.Drawing.Point(21, 494)
        Me.GroupBox7.Name = "GroupBox7"
        Me.GroupBox7.Size = New System.Drawing.Size(333, 72)
        Me.GroupBox7.TabIndex = 23
        Me.GroupBox7.TabStop = False
        Me.GroupBox7.Text = "ရှင်းလင်းချက်"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(6, 24)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(323, 42)
        Me.Label1.TabIndex = 3135
        Me.Label1.Text = "1st Unit, 2nd Unit, 3rd Unit နှင့် 4th Unit တို့တွင် ထည့်သွင်းရမည့်" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & " ပမာဏမှာ အဝယ" &
    "် 1 Qty နှင့်ညီမျှသော ကိန်းဂဏန်းဖြစ်ပါသည်။"
        '
        'PAID
        '
        Me.PAID.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PAID.Location = New System.Drawing.Point(12, 195)
        Me.PAID.Name = "PAID"
        Me.PAID.Size = New System.Drawing.Size(25, 28)
        Me.PAID.TabIndex = 24
        Me.PAID.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.PAID.Visible = False
        '
        'Button16
        '
        Me.Button16.BackColor = System.Drawing.Color.White
        Me.Button16.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.sale_credit_sale
        Me.Button16.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button16.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button16.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.Button16.ForeColor = System.Drawing.Color.White
        Me.Button16.Location = New System.Drawing.Point(249, 188)
        Me.Button16.Name = "Button16"
        Me.Button16.Size = New System.Drawing.Size(124, 35)
        Me.Button16.TabIndex = 14
        Me.Button16.Text = "သတ်မှတ်ရန်"
        Me.Button16.UseVisualStyleBackColor = False
        '
        'txtSaleUName
        '
        Me.txtSaleUName.BackColor = System.Drawing.Color.White
        Me.txtSaleUName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSaleUName.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSaleUName.Location = New System.Drawing.Point(108, 152)
        Me.txtSaleUName.Name = "txtSaleUName"
        Me.txtSaleUName.Size = New System.Drawing.Size(265, 33)
        Me.txtSaleUName.TabIndex = 13
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(5, 157)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(95, 26)
        Me.Label2.TabIndex = 26
        Me.Label2.Text = "အရောင်း Unit"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(129, 119)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(16, 22)
        Me.Label9.TabIndex = 34
        Me.Label9.Text = "="
        '
        'lblPU4
        '
        Me.lblPU4.AutoSize = True
        Me.lblPU4.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPU4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.lblPU4.Location = New System.Drawing.Point(5, 120)
        Me.lblPU4.Name = "lblPU4"
        Me.lblPU4.Size = New System.Drawing.Size(57, 26)
        Me.lblPU4.TabIndex = 33
        Me.lblPU4.Text = "၁ မီတာ"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(129, 83)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(16, 22)
        Me.Label7.TabIndex = 32
        Me.Label7.Text = "="
        '
        'lblPU3
        '
        Me.lblPU3.AutoSize = True
        Me.lblPU3.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPU3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.lblPU3.Location = New System.Drawing.Point(5, 84)
        Me.lblPU3.Name = "lblPU3"
        Me.lblPU3.Size = New System.Drawing.Size(57, 26)
        Me.lblPU3.TabIndex = 31
        Me.lblPU3.Text = "၁ မီတာ"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(129, 47)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(16, 22)
        Me.Label5.TabIndex = 30
        Me.Label5.Text = "="
        '
        'lblPU2
        '
        Me.lblPU2.AutoSize = True
        Me.lblPU2.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPU2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.lblPU2.Location = New System.Drawing.Point(5, 48)
        Me.lblPU2.Name = "lblPU2"
        Me.lblPU2.Size = New System.Drawing.Size(57, 26)
        Me.lblPU2.TabIndex = 29
        Me.lblPU2.Text = "၁ မီတာ"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(242, 304)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(16, 22)
        Me.Label4.TabIndex = 28
        Me.Label4.Text = "="
        Me.Label4.Visible = False
        '
        'lblPU1
        '
        Me.lblPU1.AutoSize = True
        Me.lblPU1.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPU1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.lblPU1.Location = New System.Drawing.Point(118, 305)
        Me.lblPU1.Name = "lblPU1"
        Me.lblPU1.Size = New System.Drawing.Size(57, 26)
        Me.lblPU1.TabIndex = 27
        Me.lblPU1.Text = "၁ မီတာ"
        Me.lblPU1.Visible = False
        '
        'FrmSaleUnitFormulaADD
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(377, 228)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.cbo4Unit)
        Me.Controls.Add(Me.cboPUnit)
        Me.Controls.Add(Me.txt4Unit)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.txtSaleUName)
        Me.Controls.Add(Me.lblPU4)
        Me.Controls.Add(Me.Button16)
        Me.Controls.Add(Me.cbo3Unit)
        Me.Controls.Add(Me.PAID)
        Me.Controls.Add(Me.txt3Unit)
        Me.Controls.Add(Me.GroupBox7)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.AID)
        Me.Controls.Add(Me.lblPU3)
        Me.Controls.Add(Me.cbo2Unit)
        Me.Controls.Add(Me.txt2Unit)
        Me.Controls.Add(Me.lblPU1)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.lblPU2)
        Me.Controls.Add(Me.txt1Unit)
        Me.Controls.Add(Me.cbo1Unit)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmSaleUnitFormulaADD"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Unit Formula သတ်မှတ်ရန်"
        Me.GroupBox7.ResumeLayout(False)
        Me.GroupBox7.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents AID As TextBox
    Friend WithEvents cboPUnit As ComboBox
    Friend WithEvents Button1 As Button
    Friend WithEvents txt1Unit As TextBox
    Friend WithEvents cbo1Unit As ComboBox
    Friend WithEvents txt2Unit As TextBox
    Friend WithEvents cbo2Unit As ComboBox
    Friend WithEvents txt4Unit As TextBox
    Friend WithEvents cbo4Unit As ComboBox
    Friend WithEvents txt3Unit As TextBox
    Friend WithEvents cbo3Unit As ComboBox
    Friend WithEvents GroupBox7 As GroupBox
    Friend WithEvents PAID As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Button16 As Button
    Friend WithEvents txtSaleUName As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents lblPU4 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents lblPU3 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents lblPU2 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents lblPU1 As Label
End Class
