<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmSalePrinterSetting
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmSalePrinterSetting))
        Me.CboPVrStyle = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.CboPVrSize = New System.Windows.Forms.ComboBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.cboPrinterName = New System.Windows.Forms.ComboBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.txtCopy = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.ChkPrintPrv = New System.Windows.Forms.CheckBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'CboPVrStyle
        '
        Me.CboPVrStyle.BackColor = System.Drawing.Color.White
        Me.CboPVrStyle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CboPVrStyle.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboPVrStyle.ForeColor = System.Drawing.Color.Black
        Me.CboPVrStyle.FormattingEnabled = True
        Me.CboPVrStyle.Items.AddRange(New Object() {"Normal", "Simple", "OneUnit"})
        Me.CboPVrStyle.Location = New System.Drawing.Point(244, 202)
        Me.CboPVrStyle.Name = "CboPVrStyle"
        Me.CboPVrStyle.Size = New System.Drawing.Size(165, 34)
        Me.CboPVrStyle.TabIndex = 3405
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(140, 206)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(98, 26)
        Me.Label3.TabIndex = 3406
        Me.Label3.Text = "Voucher Style"
        '
        'CboPVrSize
        '
        Me.CboPVrSize.BackColor = System.Drawing.Color.White
        Me.CboPVrSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CboPVrSize.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboPVrSize.ForeColor = System.Drawing.Color.Black
        Me.CboPVrSize.FormattingEnabled = True
        Me.CboPVrSize.Items.AddRange(New Object() {"", "A4", "A5", "4 in Paper", "3 in Slip", "2 in Slip"})
        Me.CboPVrSize.Location = New System.Drawing.Point(244, 141)
        Me.CboPVrSize.Name = "CboPVrSize"
        Me.CboPVrSize.Size = New System.Drawing.Size(165, 34)
        Me.CboPVrSize.TabIndex = 3399
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.Label14.Location = New System.Drawing.Point(141, 145)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(97, 26)
        Me.Label14.TabIndex = 3401
        Me.Label14.Text = "Voucher Type"
        '
        'cboPrinterName
        '
        Me.cboPrinterName.BackColor = System.Drawing.Color.White
        Me.cboPrinterName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboPrinterName.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboPrinterName.ForeColor = System.Drawing.Color.Black
        Me.cboPrinterName.FormattingEnabled = True
        Me.cboPrinterName.Location = New System.Drawing.Point(244, 83)
        Me.cboPrinterName.Name = "cboPrinterName"
        Me.cboPrinterName.Size = New System.Drawing.Size(165, 34)
        Me.cboPrinterName.TabIndex = 3398
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.Label10.Location = New System.Drawing.Point(142, 87)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(96, 26)
        Me.Label10.TabIndex = 3400
        Me.Label10.Text = "Printer Name"
        '
        'txtCopy
        '
        Me.txtCopy.BackColor = System.Drawing.Color.White
        Me.txtCopy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCopy.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCopy.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.txtCopy.Location = New System.Drawing.Point(244, 265)
        Me.txtCopy.Name = "txtCopy"
        Me.txtCopy.Size = New System.Drawing.Size(34, 33)
        Me.txtCopy.TabIndex = 3404
        Me.txtCopy.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(194, 268)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(44, 26)
        Me.Label1.TabIndex = 3403
        Me.Label1.Text = "Copy"
        '
        'ChkPrintPrv
        '
        Me.ChkPrintPrv.AutoSize = True
        Me.ChkPrintPrv.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ChkPrintPrv.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.ChkPrintPrv.Location = New System.Drawing.Point(147, 329)
        Me.ChkPrintPrv.Name = "ChkPrintPrv"
        Me.ChkPrintPrv.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.ChkPrintPrv.Size = New System.Drawing.Size(116, 30)
        Me.ChkPrintPrv.TabIndex = 3402
        Me.ChkPrintPrv.Text = "Print Preview"
        Me.ChkPrintPrv.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.Panel1.Controls.Add(Me.Button2)
        Me.Panel1.Controls.Add(Me.Button4)
        Me.Panel1.Location = New System.Drawing.Point(-1, 441)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(562, 72)
        Me.Panel1.TabIndex = 3569
        '
        'Button2
        '
        Me.Button2.BackColor = System.Drawing.Color.Transparent
        Me.Button2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button2.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.Button2.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button2.ForeColor = System.Drawing.Color.Black
        Me.Button2.Location = New System.Drawing.Point(46, 19)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(189, 40)
        Me.Button2.TabIndex = 8
        Me.Button2.Text = "Cancel"
        Me.Button2.UseVisualStyleBackColor = False
        '
        'Button4
        '
        Me.Button4.BackColor = System.Drawing.Color.Transparent
        Me.Button4.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.bg_btn_ok
        Me.Button4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button4.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.Button4.Location = New System.Drawing.Point(325, 19)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(189, 40)
        Me.Button4.TabIndex = 7
        Me.Button4.Text = "OK"
        Me.Button4.UseVisualStyleBackColor = False
        '
        'FrmSalePrinterSetting
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(559, 512)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.CboPVrStyle)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.CboPVrSize)
        Me.Controls.Add(Me.Label14)
        Me.Controls.Add(Me.cboPrinterName)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.txtCopy)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.ChkPrintPrv)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmSalePrinterSetting"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Printer Setting"
        Me.Panel1.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents CboPVrStyle As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents CboPVrSize As ComboBox
    Friend WithEvents Label14 As Label
    Friend WithEvents cboPrinterName As ComboBox
    Friend WithEvents Label10 As Label
    Friend WithEvents txtCopy As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents ChkPrintPrv As CheckBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Button2 As Button
    Friend WithEvents Button4 As Button
End Class
