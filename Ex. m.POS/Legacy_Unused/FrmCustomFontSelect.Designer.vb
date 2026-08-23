<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmCustomFontSelect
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmCustomFontSelect))
        Me.cboFonts = New System.Windows.Forms.ComboBox()
        Me.lblFonts_2 = New System.Windows.Forms.Label()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.cboFontStyle = New System.Windows.Forms.ComboBox()
        Me.cboFontSize = New System.Windows.Forms.ComboBox()
        Me.lblFonts = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'cboFonts
        '
        Me.cboFonts.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cboFonts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboFonts.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboFonts.FormattingEnabled = True
        Me.cboFonts.Location = New System.Drawing.Point(303, 73)
        Me.cboFonts.Name = "cboFonts"
        Me.cboFonts.Size = New System.Drawing.Size(10, 34)
        Me.cboFonts.TabIndex = 3406
        Me.cboFonts.Visible = False
        '
        'lblFonts_2
        '
        Me.lblFonts_2.AutoSize = True
        Me.lblFonts_2.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblFonts_2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblFonts_2.Location = New System.Drawing.Point(4, 37)
        Me.lblFonts_2.Name = "lblFonts_2"
        Me.lblFonts_2.Size = New System.Drawing.Size(75, 26)
        Me.lblFonts_2.TabIndex = 3407
        Me.lblFonts_2.Text = "ဆိုင်အမည်"
        '
        'Button4
        '
        Me.Button4.BackColor = System.Drawing.Color.White
        Me.Button4.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.sale_credit_sale
        Me.Button4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button4.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button4.ForeColor = System.Drawing.Color.White
        Me.Button4.Location = New System.Drawing.Point(332, 73)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(99, 35)
        Me.Button4.TabIndex = 3408
        Me.Button4.Text = "Save"
        Me.Button4.UseVisualStyleBackColor = False
        '
        'cboFontStyle
        '
        Me.cboFontStyle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboFontStyle.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboFontStyle.FormattingEnabled = True
        Me.cboFontStyle.Location = New System.Drawing.Point(287, 33)
        Me.cboFontStyle.Name = "cboFontStyle"
        Me.cboFontStyle.Size = New System.Drawing.Size(96, 34)
        Me.cboFontStyle.TabIndex = 3409
        '
        'cboFontSize
        '
        Me.cboFontSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboFontSize.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboFontSize.FormattingEnabled = True
        Me.cboFontSize.Location = New System.Drawing.Point(386, 33)
        Me.cboFontSize.Name = "cboFontSize"
        Me.cboFontSize.Size = New System.Drawing.Size(45, 34)
        Me.cboFontSize.TabIndex = 3410
        '
        'lblFonts
        '
        Me.lblFonts.AutoSize = True
        Me.lblFonts.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblFonts.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblFonts.Location = New System.Drawing.Point(12, 77)
        Me.lblFonts.Name = "lblFonts"
        Me.lblFonts.Size = New System.Drawing.Size(258, 26)
        Me.lblFonts.TabIndex = 3411
        Me.lblFonts.Text = "မြန်မာစာ စမ်းသပ်ခြင်း / Voucher Preview"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(4, 4)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(409, 26)
        Me.Label1.TabIndex = 3412
        Me.Label1.Text = "Art fonts များ Openfilelocation ၏ VouFonts folder ထဲတွင်ရှိသည်။"
        '
        'FrmCustomFontSelect
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(438, 109)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.lblFonts)
        Me.Controls.Add(Me.cboFontSize)
        Me.Controls.Add(Me.cboFontStyle)
        Me.Controls.Add(Me.Button4)
        Me.Controls.Add(Me.cboFonts)
        Me.Controls.Add(Me.lblFonts_2)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmCustomFontSelect"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "ဘောင်ချာအတွက် Fonts ရွေးချယ်ခြင်း"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents cboFonts As ComboBox
    Friend WithEvents lblFonts_2 As Label
    Friend WithEvents Button4 As Button
    Friend WithEvents cboFontStyle As ComboBox
    Friend WithEvents cboFontSize As ComboBox
    Friend WithEvents lblFonts As Label
    Friend WithEvents Label1 As Label
End Class
