<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmSelectVrSetup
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmSelectVrSetup))
        Me.Button4 = New System.Windows.Forms.Button()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.CboPVrSize = New System.Windows.Forms.ComboBox()
        Me.cboPrinterName = New System.Windows.Forms.ComboBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.chkPrinterMiddle = New System.Windows.Forms.CheckBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.chkPrinterLeft = New System.Windows.Forms.CheckBox()
        Me.ChkPrintPrv = New System.Windows.Forms.CheckBox()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'Button4
        '
        Me.Button4.BackColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.Button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button4.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button4.ForeColor = System.Drawing.Color.White
        Me.Button4.Location = New System.Drawing.Point(228, 211)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(99, 35)
        Me.Button4.TabIndex = 46
        Me.Button4.Text = "Save"
        Me.Button4.UseVisualStyleBackColor = False
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.CboPVrSize)
        Me.GroupBox1.Controls.Add(Me.cboPrinterName)
        Me.GroupBox1.Controls.Add(Me.Label10)
        Me.GroupBox1.Controls.Add(Me.Label14)
        Me.GroupBox1.Location = New System.Drawing.Point(7, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(320, 100)
        Me.GroupBox1.TabIndex = 47
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Printer and Voucher Setting For PC"
        '
        'CboPVrSize
        '
        Me.CboPVrSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CboPVrSize.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboPVrSize.FormattingEnabled = True
        Me.CboPVrSize.Items.AddRange(New Object() {"", "A4", "A5", "3 in Slip"})
        Me.CboPVrSize.Location = New System.Drawing.Point(101, 58)
        Me.CboPVrSize.Name = "CboPVrSize"
        Me.CboPVrSize.Size = New System.Drawing.Size(215, 30)
        Me.CboPVrSize.TabIndex = 3
        '
        'cboPrinterName
        '
        Me.cboPrinterName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboPrinterName.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboPrinterName.FormattingEnabled = True
        Me.cboPrinterName.Location = New System.Drawing.Point(101, 25)
        Me.cboPrinterName.Name = "cboPrinterName"
        Me.cboPrinterName.Size = New System.Drawing.Size(215, 30)
        Me.cboPrinterName.TabIndex = 1
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(6, 29)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(83, 22)
        Me.Label10.TabIndex = 32
        Me.Label10.Text = "Printer Name"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.Location = New System.Drawing.Point(6, 66)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(85, 22)
        Me.Label14.TabIndex = 34
        Me.Label14.Text = "Voucher Type"
        '
        'chkPrinterMiddle
        '
        Me.chkPrinterMiddle.AutoSize = True
        Me.chkPrinterMiddle.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkPrinterMiddle.Location = New System.Drawing.Point(10, 24)
        Me.chkPrinterMiddle.Name = "chkPrinterMiddle"
        Me.chkPrinterMiddle.Size = New System.Drawing.Size(165, 25)
        Me.chkPrinterMiddle.TabIndex = 48
        Me.chkPrinterMiddle.Text = "အလယ်ဆွဲ (eg. Cannon)"
        Me.chkPrinterMiddle.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.chkPrinterLeft)
        Me.GroupBox2.Controls.Add(Me.chkPrinterMiddle)
        Me.GroupBox2.Location = New System.Drawing.Point(7, 118)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(320, 60)
        Me.GroupBox2.TabIndex = 49
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "For Vr. A5"
        '
        'chkPrinterLeft
        '
        Me.chkPrinterLeft.AutoSize = True
        Me.chkPrinterLeft.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkPrinterLeft.Location = New System.Drawing.Point(182, 24)
        Me.chkPrinterLeft.Name = "chkPrinterLeft"
        Me.chkPrinterLeft.Size = New System.Drawing.Size(140, 25)
        Me.chkPrinterLeft.TabIndex = 49
        Me.chkPrinterLeft.Text = "ဘေးဆွဲ (eg. Epson)"
        Me.chkPrinterLeft.UseVisualStyleBackColor = True
        '
        'ChkPrintPrv
        '
        Me.ChkPrintPrv.AutoSize = True
        Me.ChkPrintPrv.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ChkPrintPrv.Location = New System.Drawing.Point(17, 184)
        Me.ChkPrintPrv.Name = "ChkPrintPrv"
        Me.ChkPrintPrv.Size = New System.Drawing.Size(111, 25)
        Me.ChkPrintPrv.TabIndex = 50
        Me.ChkPrintPrv.Text = "Print Preview"
        Me.ChkPrintPrv.UseVisualStyleBackColor = True
        '
        'FrmSelectVrSetup
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(336, 256)
        Me.Controls.Add(Me.ChkPrintPrv)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.Button4)
        Me.Controls.Add(Me.GroupBox1)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmSelectVrSetup"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Select Voucher Setting"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Button4 As Button
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents CboPVrSize As ComboBox
    Friend WithEvents cboPrinterName As ComboBox
    Friend WithEvents Label10 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents chkPrinterMiddle As CheckBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents chkPrinterLeft As CheckBox
    Friend WithEvents ChkPrintPrv As CheckBox
End Class
