<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmPrintSetup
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmPrintSetup))
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.RadLansc = New System.Windows.Forms.RadioButton()
        Me.RadPortrait = New System.Windows.Forms.RadioButton()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.txtBotton = New System.Windows.Forms.TextBox()
        Me.txtRight = New System.Windows.Forms.TextBox()
        Me.txtTop = New System.Windows.Forms.TextBox()
        Me.txtLeft = New System.Windows.Forms.TextBox()
        Me.CboPaperSize = New System.Windows.Forms.ComboBox()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(156, 68)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(13, 22)
        Me.Label6.TabIndex = 3161
        Me.Label6.Text = ":"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(110, 69)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(49, 21)
        Me.Label8.TabIndex = 3160
        Me.Label8.Text = "Bottom"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(41, 68)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(13, 22)
        Me.Label9.TabIndex = 3159
        Me.Label9.Text = ":"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(6, 69)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(30, 21)
        Me.Label10.TabIndex = 3158
        Me.Label10.Text = "Top"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(156, 35)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(13, 22)
        Me.Label3.TabIndex = 3157
        Me.Label3.Text = ":"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(110, 36)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(37, 21)
        Me.Label4.TabIndex = 3156
        Me.Label4.Text = "Right"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(41, 35)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(13, 22)
        Me.Label1.TabIndex = 3155
        Me.Label1.Text = ":"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(6, 36)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(30, 21)
        Me.Label2.TabIndex = 3154
        Me.Label2.Text = "Left"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(48, 9)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(13, 21)
        Me.Label5.TabIndex = 3153
        Me.Label5.Text = ":"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(12, 9)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(30, 21)
        Me.Label7.TabIndex = 3152
        Me.Label7.Text = "Size"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.RadLansc)
        Me.GroupBox1.Controls.Add(Me.RadPortrait)
        Me.GroupBox1.Location = New System.Drawing.Point(8, 40)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(221, 49)
        Me.GroupBox1.TabIndex = 3162
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Orientation"
        '
        'RadLansc
        '
        Me.RadLansc.AutoSize = True
        Me.RadLansc.Location = New System.Drawing.Point(112, 18)
        Me.RadLansc.Name = "RadLansc"
        Me.RadLansc.Size = New System.Drawing.Size(83, 25)
        Me.RadLansc.TabIndex = 3164
        Me.RadLansc.Text = "Landscape"
        Me.RadLansc.UseVisualStyleBackColor = True
        '
        'RadPortrait
        '
        Me.RadPortrait.AutoSize = True
        Me.RadPortrait.Checked = True
        Me.RadPortrait.Location = New System.Drawing.Point(6, 18)
        Me.RadPortrait.Name = "RadPortrait"
        Me.RadPortrait.Size = New System.Drawing.Size(67, 25)
        Me.RadPortrait.TabIndex = 3163
        Me.RadPortrait.TabStop = True
        Me.RadPortrait.Text = "Portrait"
        Me.RadPortrait.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.txtBotton)
        Me.GroupBox2.Controls.Add(Me.txtRight)
        Me.GroupBox2.Controls.Add(Me.txtTop)
        Me.GroupBox2.Controls.Add(Me.txtLeft)
        Me.GroupBox2.Controls.Add(Me.Label2)
        Me.GroupBox2.Controls.Add(Me.Label1)
        Me.GroupBox2.Controls.Add(Me.Label6)
        Me.GroupBox2.Controls.Add(Me.Label4)
        Me.GroupBox2.Controls.Add(Me.Label8)
        Me.GroupBox2.Controls.Add(Me.Label3)
        Me.GroupBox2.Controls.Add(Me.Label9)
        Me.GroupBox2.Controls.Add(Me.Label10)
        Me.GroupBox2.Location = New System.Drawing.Point(8, 95)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(221, 100)
        Me.GroupBox2.TabIndex = 3163
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Margins (inches)"
        '
        'txtBotton
        '
        Me.txtBotton.Location = New System.Drawing.Point(175, 66)
        Me.txtBotton.Name = "txtBotton"
        Me.txtBotton.Size = New System.Drawing.Size(40, 28)
        Me.txtBotton.TabIndex = 4
        '
        'txtRight
        '
        Me.txtRight.Location = New System.Drawing.Point(175, 33)
        Me.txtRight.Name = "txtRight"
        Me.txtRight.Size = New System.Drawing.Size(40, 28)
        Me.txtRight.TabIndex = 3
        '
        'txtTop
        '
        Me.txtTop.Location = New System.Drawing.Point(59, 67)
        Me.txtTop.Name = "txtTop"
        Me.txtTop.Size = New System.Drawing.Size(40, 28)
        Me.txtTop.TabIndex = 2
        '
        'txtLeft
        '
        Me.txtLeft.Location = New System.Drawing.Point(59, 33)
        Me.txtLeft.Name = "txtLeft"
        Me.txtLeft.Size = New System.Drawing.Size(40, 28)
        Me.txtLeft.TabIndex = 1
        '
        'CboPaperSize
        '
        Me.CboPaperSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CboPaperSize.FormattingEnabled = True
        Me.CboPaperSize.Items.AddRange(New Object() {"A3", "A4", "A5", "B4 (JIS)", "B5 (JIS)", "Legal", "Letter", "Statement", "Tabloid"})
        Me.CboPaperSize.Location = New System.Drawing.Point(67, 5)
        Me.CboPaperSize.Name = "CboPaperSize"
        Me.CboPaperSize.Size = New System.Drawing.Size(156, 29)
        Me.CboPaperSize.TabIndex = 3164
        '
        'Button4
        '
        Me.Button4.BackColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.Button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button4.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button4.ForeColor = System.Drawing.Color.White
        Me.Button4.Location = New System.Drawing.Point(130, 202)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(99, 33)
        Me.Button4.TabIndex = 5
        Me.Button4.Text = "Save"
        Me.Button4.UseVisualStyleBackColor = False
        '
        'FrmPrintSetup
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(237, 241)
        Me.Controls.Add(Me.Button4)
        Me.Controls.Add(Me.CboPaperSize)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label7)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmPrintSetup"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Print Setup"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label6 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents RadLansc As RadioButton
    Friend WithEvents RadPortrait As RadioButton
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents txtBotton As TextBox
    Friend WithEvents txtRight As TextBox
    Friend WithEvents txtTop As TextBox
    Friend WithEvents txtLeft As TextBox
    Friend WithEvents CboPaperSize As ComboBox
    Friend WithEvents Button4 As Button
End Class
