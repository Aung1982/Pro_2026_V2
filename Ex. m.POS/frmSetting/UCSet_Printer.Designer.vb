<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UCSet_Printer
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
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
        Me.lblShopName = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.ChkPrintPrv = New System.Windows.Forms.CheckBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.chkPrinterLeft = New System.Windows.Forms.CheckBox()
        Me.chkPrinterMiddle = New System.Windows.Forms.CheckBox()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.CboPVrSize = New System.Windows.Forms.ComboBox()
        Me.cboPrinterName = New System.Windows.Forms.ComboBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.cboComBRate = New System.Windows.Forms.ComboBox()
        Me.cboComPort = New System.Windows.Forms.ComboBox()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblShopName
        '
        Me.lblShopName.AutoSize = True
        Me.lblShopName.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold)
        Me.lblShopName.Location = New System.Drawing.Point(4, 41)
        Me.lblShopName.Name = "lblShopName"
        Me.lblShopName.Size = New System.Drawing.Size(78, 33)
        Me.lblShopName.TabIndex = 3297
        Me.lblShopName.Text = "Setting"
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Panel1.Location = New System.Drawing.Point(3, 91)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1089, 2)
        Me.Panel1.TabIndex = 3296
        '
        'ChkPrintPrv
        '
        Me.ChkPrintPrv.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.ChkPrintPrv.AutoSize = True
        Me.ChkPrintPrv.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ChkPrintPrv.Location = New System.Drawing.Point(230, 361)
        Me.ChkPrintPrv.Name = "ChkPrintPrv"
        Me.ChkPrintPrv.Size = New System.Drawing.Size(111, 25)
        Me.ChkPrintPrv.TabIndex = 3301
        Me.ChkPrintPrv.Text = "Print Preview"
        Me.ChkPrintPrv.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.GroupBox2.Controls.Add(Me.chkPrinterLeft)
        Me.GroupBox2.Controls.Add(Me.chkPrinterMiddle)
        Me.GroupBox2.Location = New System.Drawing.Point(220, 295)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(327, 60)
        Me.GroupBox2.TabIndex = 3300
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
        'Button4
        '
        Me.Button4.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Button4.BackColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.Button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button4.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button4.ForeColor = System.Drawing.Color.White
        Me.Button4.Location = New System.Drawing.Point(402, 374)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(145, 35)
        Me.Button4.TabIndex = 3298
        Me.Button4.Text = "Print Preview"
        Me.Button4.UseVisualStyleBackColor = False
        '
        'CboPVrSize
        '
        Me.CboPVrSize.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.CboPVrSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CboPVrSize.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboPVrSize.FormattingEnabled = True
        Me.CboPVrSize.Items.AddRange(New Object() {"", "A4", "A5", "3 in Slip"})
        Me.CboPVrSize.Location = New System.Drawing.Point(311, 252)
        Me.CboPVrSize.Name = "CboPVrSize"
        Me.CboPVrSize.Size = New System.Drawing.Size(236, 30)
        Me.CboPVrSize.TabIndex = 3
        '
        'cboPrinterName
        '
        Me.cboPrinterName.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.cboPrinterName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboPrinterName.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboPrinterName.FormattingEnabled = True
        Me.cboPrinterName.Location = New System.Drawing.Point(311, 215)
        Me.cboPrinterName.Name = "cboPrinterName"
        Me.cboPrinterName.Size = New System.Drawing.Size(236, 30)
        Me.cboPrinterName.TabIndex = 1
        '
        'Label10
        '
        Me.Label10.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(216, 219)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(83, 22)
        Me.Label10.TabIndex = 32
        Me.Label10.Text = "Printer Name"
        '
        'Label14
        '
        Me.Label14.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.Location = New System.Drawing.Point(216, 256)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(85, 22)
        Me.Label14.TabIndex = 34
        Me.Label14.Text = "Voucher Type"
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.cboComBRate)
        Me.GroupBox1.Controls.Add(Me.cboComPort)
        Me.GroupBox1.Location = New System.Drawing.Point(571, 210)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(327, 70)
        Me.GroupBox1.TabIndex = 3301
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Customer Display Setting"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Pyidaungsu", 9.75!)
        Me.Label4.Location = New System.Drawing.Point(150, 29)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(75, 22)
        Me.Label4.TabIndex = 3304
        Me.Label4.Text = "Buad Rate :"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Pyidaungsu", 9.75!)
        Me.Label1.Location = New System.Drawing.Point(6, 29)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(69, 22)
        Me.Label1.TabIndex = 3303
        Me.Label1.Text = "Com Port :"
        '
        'cboComBRate
        '
        Me.cboComBRate.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboComBRate.FormattingEnabled = True
        Me.cboComBRate.Items.AddRange(New Object() {"2400", "9600"})
        Me.cboComBRate.Location = New System.Drawing.Point(231, 25)
        Me.cboComBRate.Name = "cboComBRate"
        Me.cboComBRate.Size = New System.Drawing.Size(90, 30)
        Me.cboComBRate.TabIndex = 3302
        '
        'cboComPort
        '
        Me.cboComPort.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboComPort.FormattingEnabled = True
        Me.cboComPort.Items.AddRange(New Object() {"1", "2", "3", "4", "5", "6"})
        Me.cboComPort.Location = New System.Drawing.Point(81, 25)
        Me.cboComPort.Name = "cboComPort"
        Me.cboComPort.Size = New System.Drawing.Size(62, 30)
        Me.cboComPort.TabIndex = 2
        '
        'UCSet_Printer
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.CboPVrSize)
        Me.Controls.Add(Me.ChkPrintPrv)
        Me.Controls.Add(Me.cboPrinterName)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.Label14)
        Me.Controls.Add(Me.Button4)
        Me.Controls.Add(Me.lblShopName)
        Me.Controls.Add(Me.Panel1)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.Name = "UCSet_Printer"
        Me.Size = New System.Drawing.Size(1092, 612)
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblShopName As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents ChkPrintPrv As CheckBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents chkPrinterLeft As CheckBox
    Friend WithEvents chkPrinterMiddle As CheckBox
    Friend WithEvents Button4 As Button
    Friend WithEvents CboPVrSize As ComboBox
    Friend WithEvents cboPrinterName As ComboBox
    Friend WithEvents Label10 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents cboComBRate As ComboBox
    Friend WithEvents cboComPort As ComboBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label1 As Label
End Class
