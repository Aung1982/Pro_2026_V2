<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmInEditAmt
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmInEditAmt))
        Me.UiComboBoxItem1 = New System.Windows.Forms.ComboBox()
        Me.UiComboBoxItem2 = New System.Windows.Forms.ComboBox()
        Me.UiGroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtDiscount = New System.Windows.Forms.TextBox()
        Me.txtRemark = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtCashByBank = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtCash = New System.Windows.Forms.TextBox()
        Me.AID = New System.Windows.Forms.TextBox()
        Me.uiBtnAdd = New System.Windows.Forms.Button()
        Me.CAID = New System.Windows.Forms.TextBox()
        Me.txtVrNo = New System.Windows.Forms.TextBox()
        Me.txtCustomer = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtOutAmt = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtOutAmtBank = New System.Windows.Forms.TextBox()
        Me.UiGroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'UiComboBoxItem1
        '
        Me.UiComboBoxItem1.Location = New System.Drawing.Point(0, 0)
        Me.UiComboBoxItem1.Name = "UiComboBoxItem1"
        Me.UiComboBoxItem1.Size = New System.Drawing.Size(121, 21)
        Me.UiComboBoxItem1.TabIndex = 0
        Me.UiComboBoxItem1.Text = "အကြွေးဆပ်"
        '
        'UiComboBoxItem2
        '
        Me.UiComboBoxItem2.Location = New System.Drawing.Point(0, 0)
        Me.UiComboBoxItem2.Name = "UiComboBoxItem2"
        Me.UiComboBoxItem2.Size = New System.Drawing.Size(121, 21)
        Me.UiComboBoxItem2.TabIndex = 0
        Me.UiComboBoxItem2.Text = "ကြိုသွင်းငွေ"
        '
        'UiGroupBox1
        '
        Me.UiGroupBox1.Controls.Add(Me.Label4)
        Me.UiGroupBox1.Controls.Add(Me.txtOutAmtBank)
        Me.UiGroupBox1.Controls.Add(Me.Label3)
        Me.UiGroupBox1.Controls.Add(Me.txtOutAmt)
        Me.UiGroupBox1.Controls.Add(Me.Label1)
        Me.UiGroupBox1.Controls.Add(Me.txtDiscount)
        Me.UiGroupBox1.Controls.Add(Me.txtRemark)
        Me.UiGroupBox1.Controls.Add(Me.Label9)
        Me.UiGroupBox1.Controls.Add(Me.Label2)
        Me.UiGroupBox1.Controls.Add(Me.txtCashByBank)
        Me.UiGroupBox1.Controls.Add(Me.Label6)
        Me.UiGroupBox1.Controls.Add(Me.txtCash)
        Me.UiGroupBox1.Location = New System.Drawing.Point(7, 4)
        Me.UiGroupBox1.Name = "UiGroupBox1"
        Me.UiGroupBox1.Size = New System.Drawing.Size(318, 305)
        Me.UiGroupBox1.TabIndex = 3187
        Me.UiGroupBox1.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(8, 94)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(64, 26)
        Me.Label1.TabIndex = 35
        Me.Label1.Text = "လျော့ငွေ"
        '
        'txtDiscount
        '
        Me.txtDiscount.BackColor = System.Drawing.Color.White
        Me.txtDiscount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDiscount.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold)
        Me.txtDiscount.Location = New System.Drawing.Point(117, 91)
        Me.txtDiscount.Name = "txtDiscount"
        Me.txtDiscount.Size = New System.Drawing.Size(196, 33)
        Me.txtDiscount.TabIndex = 3
        Me.txtDiscount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtRemark
        '
        Me.txtRemark.BackColor = System.Drawing.Color.White
        Me.txtRemark.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRemark.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold)
        Me.txtRemark.Location = New System.Drawing.Point(117, 196)
        Me.txtRemark.Multiline = True
        Me.txtRemark.Name = "txtRemark"
        Me.txtRemark.Size = New System.Drawing.Size(196, 104)
        Me.txtRemark.TabIndex = 4
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label9.Location = New System.Drawing.Point(8, 196)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(64, 26)
        Me.Label9.TabIndex = 33
        Me.Label9.Text = "မှတ်ချက်"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(8, 58)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(90, 26)
        Me.Label2.TabIndex = 32
        Me.Label2.Text = "ရငွေ (BANK)"
        '
        'txtCashByBank
        '
        Me.txtCashByBank.BackColor = System.Drawing.Color.White
        Me.txtCashByBank.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCashByBank.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold)
        Me.txtCashByBank.Location = New System.Drawing.Point(117, 55)
        Me.txtCashByBank.Name = "txtCashByBank"
        Me.txtCashByBank.Size = New System.Drawing.Size(196, 33)
        Me.txtCashByBank.TabIndex = 2
        Me.txtCashByBank.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label6.Location = New System.Drawing.Point(8, 22)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(39, 26)
        Me.Label6.TabIndex = 26
        Me.Label6.Text = "ရငွေ"
        '
        'txtCash
        '
        Me.txtCash.BackColor = System.Drawing.Color.White
        Me.txtCash.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCash.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold)
        Me.txtCash.Location = New System.Drawing.Point(117, 19)
        Me.txtCash.Name = "txtCash"
        Me.txtCash.Size = New System.Drawing.Size(196, 33)
        Me.txtCash.TabIndex = 1
        Me.txtCash.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'AID
        '
        Me.AID.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.AID.Location = New System.Drawing.Point(104, 320)
        Me.AID.Name = "AID"
        Me.AID.Size = New System.Drawing.Size(30, 33)
        Me.AID.TabIndex = 3167
        Me.AID.Visible = False
        '
        'uiBtnAdd
        '
        Me.uiBtnAdd.BackColor = System.Drawing.Color.White
        Me.uiBtnAdd.BackgroundImage = Global.Ex.m.POS.My.Resources.Resources.sale_credit_sale
        Me.uiBtnAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.uiBtnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.uiBtnAdd.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.uiBtnAdd.ForeColor = System.Drawing.Color.White
        Me.uiBtnAdd.Location = New System.Drawing.Point(191, 316)
        Me.uiBtnAdd.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.uiBtnAdd.Name = "uiBtnAdd"
        Me.uiBtnAdd.Size = New System.Drawing.Size(134, 35)
        Me.uiBtnAdd.TabIndex = 5
        Me.uiBtnAdd.Text = "ပြင်ရန်"
        Me.uiBtnAdd.UseVisualStyleBackColor = False
        '
        'CAID
        '
        Me.CAID.Location = New System.Drawing.Point(68, 320)
        Me.CAID.Name = "CAID"
        Me.CAID.Size = New System.Drawing.Size(30, 33)
        Me.CAID.TabIndex = 3188
        Me.CAID.Visible = False
        '
        'txtVrNo
        '
        Me.txtVrNo.Location = New System.Drawing.Point(41, 320)
        Me.txtVrNo.Name = "txtVrNo"
        Me.txtVrNo.Size = New System.Drawing.Size(30, 33)
        Me.txtVrNo.TabIndex = 3207
        Me.txtVrNo.Visible = False
        '
        'txtCustomer
        '
        Me.txtCustomer.Location = New System.Drawing.Point(140, 320)
        Me.txtCustomer.Name = "txtCustomer"
        Me.txtCustomer.Size = New System.Drawing.Size(30, 33)
        Me.txtCustomer.TabIndex = 3208
        Me.txtCustomer.Visible = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(8, 128)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(55, 26)
        Me.Label3.TabIndex = 3477
        Me.Label3.Text = "စိုက်ငွေ"
        '
        'txtOutAmt
        '
        Me.txtOutAmt.BackColor = System.Drawing.Color.White
        Me.txtOutAmt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtOutAmt.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOutAmt.Location = New System.Drawing.Point(117, 126)
        Me.txtOutAmt.Name = "txtOutAmt"
        Me.txtOutAmt.Size = New System.Drawing.Size(196, 33)
        Me.txtOutAmt.TabIndex = 3476
        Me.txtOutAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label4.Location = New System.Drawing.Point(8, 163)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(106, 26)
        Me.Label4.TabIndex = 3479
        Me.Label4.Text = "စိုက်ငွေ (BANK)"
        '
        'txtOutAmtBank
        '
        Me.txtOutAmtBank.BackColor = System.Drawing.Color.White
        Me.txtOutAmtBank.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtOutAmtBank.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOutAmtBank.Location = New System.Drawing.Point(117, 161)
        Me.txtOutAmtBank.Name = "txtOutAmtBank"
        Me.txtOutAmtBank.Size = New System.Drawing.Size(196, 33)
        Me.txtOutAmtBank.TabIndex = 3478
        Me.txtOutAmtBank.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'FrmInEditAmt
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 26.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(330, 357)
        Me.Controls.Add(Me.txtCustomer)
        Me.Controls.Add(Me.txtVrNo)
        Me.Controls.Add(Me.AID)
        Me.Controls.Add(Me.CAID)
        Me.Controls.Add(Me.UiGroupBox1)
        Me.Controls.Add(Me.uiBtnAdd)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmInEditAmt"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "ဝင်ငွေ ပြင်ရန်"
        Me.UiGroupBox1.ResumeLayout(False)
        Me.UiGroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents UiGroupBox1 As GroupBox
    Friend WithEvents txtRemark As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtCashByBank As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents txtCash As TextBox
    Friend WithEvents uiBtnAdd As Button
    Friend WithEvents AID As TextBox
    Friend WithEvents UiComboBoxItem1 As ComboBox
    Friend WithEvents UiComboBoxItem2 As ComboBox
    Friend WithEvents CAID As TextBox
    Friend WithEvents txtVrNo As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents txtDiscount As TextBox
    Friend WithEvents txtCustomer As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtOutAmt As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtOutAmtBank As TextBox
End Class
