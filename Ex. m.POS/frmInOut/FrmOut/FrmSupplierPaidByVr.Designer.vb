<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmSupplierPaidByVr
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmSupplierPaidByVr))
        Me.txtSDt = New System.Windows.Forms.TextBox()
        Me.txtCName = New System.Windows.Forms.TextBox()
        Me.cboBankName = New System.Windows.Forms.ComboBox()
        Me.lblBankName = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.lblRAmt = New System.Windows.Forms.Label()
        Me.txtRAmt = New System.Windows.Forms.TextBox()
        Me.txtVr = New System.Windows.Forms.TextBox()
        Me.CAID = New System.Windows.Forms.TextBox()
        Me.lblPaidAmt = New System.Windows.Forms.Label()
        Me.txtPaidAmt = New System.Windows.Forms.TextBox()
        Me.lblTotal = New System.Windows.Forms.Label()
        Me.txtTotal = New System.Windows.Forms.TextBox()
        Me.txtRemark = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.lblCash = New System.Windows.Forms.Label()
        Me.txtCash = New System.Windows.Forms.TextBox()
        Me.UiGroupBox1 = New System.Windows.Forms.GroupBox()
        Me.txtPh = New System.Windows.Forms.TextBox()
        Me.txtAddress = New System.Windows.Forms.TextBox()
        Me.pnlPrinter = New System.Windows.Forms.Panel()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.PictureBox3 = New System.Windows.Forms.PictureBox()
        Me.chkPrint = New System.Windows.Forms.CheckBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.UiGroupBox1.SuspendLayout()
        Me.pnlPrinter.SuspendLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'txtSDt
        '
        Me.txtSDt.Location = New System.Drawing.Point(538, 343)
        Me.txtSDt.Name = "txtSDt"
        Me.txtSDt.Size = New System.Drawing.Size(30, 30)
        Me.txtSDt.TabIndex = 3479
        Me.txtSDt.Visible = False
        '
        'txtCName
        '
        Me.txtCName.Location = New System.Drawing.Point(525, 378)
        Me.txtCName.Name = "txtCName"
        Me.txtCName.Size = New System.Drawing.Size(30, 30)
        Me.txtCName.TabIndex = 3476
        Me.txtCName.Visible = False
        '
        'cboBankName
        '
        Me.cboBankName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboBankName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboBankName.BackColor = System.Drawing.Color.White
        Me.cboBankName.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboBankName.ForeColor = System.Drawing.Color.Black
        Me.cboBankName.FormattingEnabled = True
        Me.cboBankName.Location = New System.Drawing.Point(222, 87)
        Me.cboBankName.Name = "cboBankName"
        Me.cboBankName.Size = New System.Drawing.Size(165, 34)
        Me.cboBankName.TabIndex = 3474
        '
        'lblBankName
        '
        Me.lblBankName.AutoSize = True
        Me.lblBankName.Enabled = False
        Me.lblBankName.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.lblBankName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.lblBankName.Location = New System.Drawing.Point(146, 90)
        Me.lblBankName.Name = "lblBankName"
        Me.lblBankName.Size = New System.Drawing.Size(70, 26)
        Me.lblBankName.TabIndex = 3475
        Me.lblBankName.Text = "ငွေပေးပုံစံ"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(33, 145)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(70, 26)
        Me.Label2.TabIndex = 3216
        Me.Label2.Text = "ဘောင်ချာ"
        '
        'lblRAmt
        '
        Me.lblRAmt.AutoSize = True
        Me.lblRAmt.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRAmt.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblRAmt.Location = New System.Drawing.Point(4, 94)
        Me.lblRAmt.Name = "lblRAmt"
        Me.lblRAmt.Size = New System.Drawing.Size(57, 26)
        Me.lblRAmt.TabIndex = 3214
        Me.lblRAmt.Text = "ကျန်ငွေ"
        '
        'txtRAmt
        '
        Me.txtRAmt.BackColor = System.Drawing.Color.White
        Me.txtRAmt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRAmt.Enabled = False
        Me.txtRAmt.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRAmt.Location = New System.Drawing.Point(116, 88)
        Me.txtRAmt.Name = "txtRAmt"
        Me.txtRAmt.Size = New System.Drawing.Size(236, 33)
        Me.txtRAmt.TabIndex = 3213
        Me.txtRAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtVr
        '
        Me.txtVr.BackColor = System.Drawing.Color.White
        Me.txtVr.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtVr.Enabled = False
        Me.txtVr.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtVr.Location = New System.Drawing.Point(116, 124)
        Me.txtVr.Name = "txtVr"
        Me.txtVr.Size = New System.Drawing.Size(236, 33)
        Me.txtVr.TabIndex = 3215
        Me.txtVr.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'CAID
        '
        Me.CAID.Location = New System.Drawing.Point(522, 343)
        Me.CAID.Name = "CAID"
        Me.CAID.Size = New System.Drawing.Size(30, 30)
        Me.CAID.TabIndex = 3212
        Me.CAID.Visible = False
        '
        'lblPaidAmt
        '
        Me.lblPaidAmt.AutoSize = True
        Me.lblPaidAmt.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPaidAmt.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblPaidAmt.Location = New System.Drawing.Point(4, 58)
        Me.lblPaidAmt.Name = "lblPaidAmt"
        Me.lblPaidAmt.Size = New System.Drawing.Size(68, 26)
        Me.lblPaidAmt.TabIndex = 3211
        Me.lblPaidAmt.Text = "ပေးပြီးငွေ"
        '
        'txtPaidAmt
        '
        Me.txtPaidAmt.BackColor = System.Drawing.Color.White
        Me.txtPaidAmt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPaidAmt.Enabled = False
        Me.txtPaidAmt.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPaidAmt.Location = New System.Drawing.Point(116, 52)
        Me.txtPaidAmt.Name = "txtPaidAmt"
        Me.txtPaidAmt.Size = New System.Drawing.Size(236, 33)
        Me.txtPaidAmt.TabIndex = 3210
        Me.txtPaidAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblTotal
        '
        Me.lblTotal.AutoSize = True
        Me.lblTotal.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.lblTotal.Location = New System.Drawing.Point(144, 42)
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.Size = New System.Drawing.Size(72, 26)
        Me.lblTotal.TabIndex = 3209
        Me.lblTotal.Text = "ကျသင့်ငွေ"
        '
        'txtTotal
        '
        Me.txtTotal.BackColor = System.Drawing.Color.White
        Me.txtTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtTotal.Enabled = False
        Me.txtTotal.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTotal.Location = New System.Drawing.Point(222, 39)
        Me.txtTotal.Name = "txtTotal"
        Me.txtTotal.Size = New System.Drawing.Size(165, 33)
        Me.txtTotal.TabIndex = 3208
        Me.txtTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtRemark
        '
        Me.txtRemark.BackColor = System.Drawing.Color.White
        Me.txtRemark.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRemark.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRemark.Location = New System.Drawing.Point(116, 196)
        Me.txtRemark.Multiline = True
        Me.txtRemark.Name = "txtRemark"
        Me.txtRemark.Size = New System.Drawing.Size(236, 104)
        Me.txtRemark.TabIndex = 3
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label9.Location = New System.Drawing.Point(4, 196)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(64, 26)
        Me.Label9.TabIndex = 33
        Me.Label9.Text = "မှတ်ချက်"
        '
        'lblCash
        '
        Me.lblCash.AutoSize = True
        Me.lblCash.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCash.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.lblCash.Location = New System.Drawing.Point(164, 144)
        Me.lblCash.Name = "lblCash"
        Me.lblCash.Size = New System.Drawing.Size(52, 26)
        Me.lblCash.TabIndex = 26
        Me.lblCash.Text = "ပေးငွေ"
        '
        'txtCash
        '
        Me.txtCash.BackColor = System.Drawing.Color.White
        Me.txtCash.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCash.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCash.Location = New System.Drawing.Point(222, 137)
        Me.txtCash.Name = "txtCash"
        Me.txtCash.Size = New System.Drawing.Size(165, 33)
        Me.txtCash.TabIndex = 1
        Me.txtCash.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'UiGroupBox1
        '
        Me.UiGroupBox1.Controls.Add(Me.lblRAmt)
        Me.UiGroupBox1.Controls.Add(Me.txtRAmt)
        Me.UiGroupBox1.Controls.Add(Me.lblPaidAmt)
        Me.UiGroupBox1.Controls.Add(Me.txtPaidAmt)
        Me.UiGroupBox1.Controls.Add(Me.txtRemark)
        Me.UiGroupBox1.Controls.Add(Me.Label9)
        Me.UiGroupBox1.Controls.Add(Me.txtVr)
        Me.UiGroupBox1.Controls.Add(Me.Label2)
        Me.UiGroupBox1.Location = New System.Drawing.Point(708, 251)
        Me.UiGroupBox1.Name = "UiGroupBox1"
        Me.UiGroupBox1.Size = New System.Drawing.Size(104, 57)
        Me.UiGroupBox1.TabIndex = 3478
        Me.UiGroupBox1.TabStop = False
        Me.UiGroupBox1.Visible = False
        '
        'txtPh
        '
        Me.txtPh.Location = New System.Drawing.Point(575, 343)
        Me.txtPh.Name = "txtPh"
        Me.txtPh.Size = New System.Drawing.Size(30, 30)
        Me.txtPh.TabIndex = 3481
        Me.txtPh.Visible = False
        '
        'txtAddress
        '
        Me.txtAddress.Location = New System.Drawing.Point(561, 378)
        Me.txtAddress.Name = "txtAddress"
        Me.txtAddress.Size = New System.Drawing.Size(30, 30)
        Me.txtAddress.TabIndex = 3480
        Me.txtAddress.Visible = False
        '
        'pnlPrinter
        '
        Me.pnlPrinter.Controls.Add(Me.PictureBox2)
        Me.pnlPrinter.Controls.Add(Me.PictureBox3)
        Me.pnlPrinter.Controls.Add(Me.chkPrint)
        Me.pnlPrinter.Location = New System.Drawing.Point(0, 182)
        Me.pnlPrinter.Name = "pnlPrinter"
        Me.pnlPrinter.Size = New System.Drawing.Size(104, 34)
        Me.pnlPrinter.TabIndex = 3565
        '
        'PictureBox2
        '
        Me.PictureBox2.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.printsetting
        Me.PictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox2.Location = New System.Drawing.Point(70, 0)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(32, 32)
        Me.PictureBox2.TabIndex = 3539
        Me.PictureBox2.TabStop = False
        '
        'PictureBox3
        '
        Me.PictureBox3.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.printer
        Me.PictureBox3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox3.Location = New System.Drawing.Point(33, 0)
        Me.PictureBox3.Name = "PictureBox3"
        Me.PictureBox3.Size = New System.Drawing.Size(32, 32)
        Me.PictureBox3.TabIndex = 3538
        Me.PictureBox3.TabStop = False
        '
        'chkPrint
        '
        Me.chkPrint.AutoSize = True
        Me.chkPrint.BackColor = System.Drawing.Color.Transparent
        Me.chkPrint.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkPrint.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.chkPrint.Location = New System.Drawing.Point(6, 1)
        Me.chkPrint.Name = "chkPrint"
        Me.chkPrint.Size = New System.Drawing.Size(55, 30)
        Me.chkPrint.TabIndex = 3537
        Me.chkPrint.Text = "      "
        Me.chkPrint.UseVisualStyleBackColor = False
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.Panel1.Controls.Add(Me.Button2)
        Me.Panel1.Controls.Add(Me.Button1)
        Me.Panel1.Location = New System.Drawing.Point(-1, 218)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(562, 72)
        Me.Panel1.TabIndex = 3566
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
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.Transparent
        Me.Button1.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.bg_btn_ok
        Me.Button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button1.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.Button1.Location = New System.Drawing.Point(325, 19)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(189, 40)
        Me.Button1.TabIndex = 7
        Me.Button1.Text = "OK"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'FrmSupplierPaidByVr
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 22.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(559, 289)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.cboBankName)
        Me.Controls.Add(Me.lblBankName)
        Me.Controls.Add(Me.pnlPrinter)
        Me.Controls.Add(Me.txtPh)
        Me.Controls.Add(Me.lblTotal)
        Me.Controls.Add(Me.txtAddress)
        Me.Controls.Add(Me.lblCash)
        Me.Controls.Add(Me.txtTotal)
        Me.Controls.Add(Me.txtCash)
        Me.Controls.Add(Me.txtSDt)
        Me.Controls.Add(Me.txtCName)
        Me.Controls.Add(Me.UiGroupBox1)
        Me.Controls.Add(Me.CAID)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmSupplierPaidByVr"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "ဘောင်ချာလိုက်ငွေပေးချေရန်"
        Me.UiGroupBox1.ResumeLayout(False)
        Me.UiGroupBox1.PerformLayout()
        Me.pnlPrinter.ResumeLayout(False)
        Me.pnlPrinter.PerformLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtSDt As TextBox
    Friend WithEvents txtCName As TextBox
    Friend WithEvents cboBankName As ComboBox
    Friend WithEvents lblBankName As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents lblRAmt As Label
    Friend WithEvents txtRAmt As TextBox
    Friend WithEvents txtVr As TextBox
    Friend WithEvents CAID As TextBox
    Friend WithEvents lblPaidAmt As Label
    Friend WithEvents txtPaidAmt As TextBox
    Friend WithEvents lblTotal As Label
    Friend WithEvents txtTotal As TextBox
    Friend WithEvents txtRemark As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents lblCash As Label
    Friend WithEvents txtCash As TextBox
    Friend WithEvents UiGroupBox1 As GroupBox
    Friend WithEvents txtPh As TextBox
    Friend WithEvents txtAddress As TextBox
    Friend WithEvents pnlPrinter As Panel
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents chkPrint As CheckBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Button2 As Button
    Friend WithEvents Button1 As Button
End Class
