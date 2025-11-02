<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmCEditByVr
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmCEditByVr))
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtVr = New System.Windows.Forms.TextBox()
        Me.CAID = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtPaidAmt = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtTotal = New System.Windows.Forms.TextBox()
        Me.txtSDt = New System.Windows.Forms.TextBox()
        Me.UiGroupBox1 = New System.Windows.Forms.GroupBox()
        Me.cboBankName = New System.Windows.Forms.ComboBox()
        Me.lblBankName = New System.Windows.Forms.Label()
        Me.uiBtnAdd = New System.Windows.Forms.Button()
        Me.txtOrgPaidAmt = New System.Windows.Forms.TextBox()
        Me.txtCName = New System.Windows.Forms.TextBox()
        Me.txtDName = New System.Windows.Forms.TextBox()
        Me.DmAID = New System.Windows.Forms.TextBox()
        Me.DAID = New System.Windows.Forms.TextBox()
        Me.UiGroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(6, 23)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(77, 26)
        Me.Label2.TabIndex = 3216
        Me.Label2.Text = "ဘောက်ချာ"
        '
        'txtVr
        '
        Me.txtVr.BackColor = System.Drawing.Color.White
        Me.txtVr.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtVr.Enabled = False
        Me.txtVr.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtVr.Location = New System.Drawing.Point(107, 17)
        Me.txtVr.Name = "txtVr"
        Me.txtVr.Size = New System.Drawing.Size(232, 33)
        Me.txtVr.TabIndex = 3215
        Me.txtVr.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'CAID
        '
        Me.CAID.Location = New System.Drawing.Point(16, 212)
        Me.CAID.Name = "CAID"
        Me.CAID.Size = New System.Drawing.Size(30, 28)
        Me.CAID.TabIndex = 3212
        Me.CAID.Visible = False
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label4.Location = New System.Drawing.Point(6, 96)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(52, 26)
        Me.Label4.TabIndex = 3211
        Me.Label4.Text = "ပေးငွေ"
        '
        'txtPaidAmt
        '
        Me.txtPaidAmt.BackColor = System.Drawing.Color.White
        Me.txtPaidAmt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPaidAmt.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPaidAmt.ForeColor = System.Drawing.Color.Blue
        Me.txtPaidAmt.Location = New System.Drawing.Point(107, 90)
        Me.txtPaidAmt.Name = "txtPaidAmt"
        Me.txtPaidAmt.Size = New System.Drawing.Size(232, 33)
        Me.txtPaidAmt.TabIndex = 3210
        Me.txtPaidAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(6, 60)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(54, 26)
        Me.Label3.TabIndex = 3209
        Me.Label3.Text = "သင့်ငွေ"
        '
        'txtTotal
        '
        Me.txtTotal.BackColor = System.Drawing.Color.White
        Me.txtTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtTotal.Enabled = False
        Me.txtTotal.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTotal.Location = New System.Drawing.Point(107, 54)
        Me.txtTotal.Name = "txtTotal"
        Me.txtTotal.Size = New System.Drawing.Size(232, 33)
        Me.txtTotal.TabIndex = 3208
        Me.txtTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtSDt
        '
        Me.txtSDt.Location = New System.Drawing.Point(531, 144)
        Me.txtSDt.Name = "txtSDt"
        Me.txtSDt.Size = New System.Drawing.Size(153, 28)
        Me.txtSDt.TabIndex = 3192
        Me.txtSDt.Visible = False
        '
        'UiGroupBox1
        '
        Me.UiGroupBox1.Controls.Add(Me.cboBankName)
        Me.UiGroupBox1.Controls.Add(Me.lblBankName)
        Me.UiGroupBox1.Controls.Add(Me.Label2)
        Me.UiGroupBox1.Controls.Add(Me.txtVr)
        Me.UiGroupBox1.Controls.Add(Me.Label4)
        Me.UiGroupBox1.Controls.Add(Me.txtPaidAmt)
        Me.UiGroupBox1.Controls.Add(Me.Label3)
        Me.UiGroupBox1.Controls.Add(Me.txtTotal)
        Me.UiGroupBox1.Location = New System.Drawing.Point(5, 4)
        Me.UiGroupBox1.Name = "UiGroupBox1"
        Me.UiGroupBox1.Size = New System.Drawing.Size(345, 165)
        Me.UiGroupBox1.TabIndex = 3195
        Me.UiGroupBox1.TabStop = False
        '
        'cboBankName
        '
        Me.cboBankName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboBankName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboBankName.BackColor = System.Drawing.Color.White
        Me.cboBankName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboBankName.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold)
        Me.cboBankName.ForeColor = System.Drawing.Color.Black
        Me.cboBankName.FormattingEnabled = True
        Me.cboBankName.Location = New System.Drawing.Point(107, 126)
        Me.cboBankName.Name = "cboBankName"
        Me.cboBankName.Size = New System.Drawing.Size(232, 34)
        Me.cboBankName.TabIndex = 3476
        '
        'lblBankName
        '
        Me.lblBankName.AutoSize = True
        Me.lblBankName.Enabled = False
        Me.lblBankName.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.lblBankName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblBankName.Location = New System.Drawing.Point(6, 130)
        Me.lblBankName.Name = "lblBankName"
        Me.lblBankName.Size = New System.Drawing.Size(96, 26)
        Me.lblBankName.TabIndex = 3477
        Me.lblBankName.Text = "CASH / BANK"
        '
        'uiBtnAdd
        '
        Me.uiBtnAdd.BackColor = System.Drawing.Color.White
        Me.uiBtnAdd.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.sale_credit_sale
        Me.uiBtnAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.uiBtnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.uiBtnAdd.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.uiBtnAdd.ForeColor = System.Drawing.Color.White
        Me.uiBtnAdd.Location = New System.Drawing.Point(216, 175)
        Me.uiBtnAdd.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.uiBtnAdd.Name = "uiBtnAdd"
        Me.uiBtnAdd.Size = New System.Drawing.Size(134, 39)
        Me.uiBtnAdd.TabIndex = 3193
        Me.uiBtnAdd.Text = "ပြင်ရန်"
        Me.uiBtnAdd.UseVisualStyleBackColor = False
        '
        'txtOrgPaidAmt
        '
        Me.txtOrgPaidAmt.BackColor = System.Drawing.Color.White
        Me.txtOrgPaidAmt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtOrgPaidAmt.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOrgPaidAmt.ForeColor = System.Drawing.Color.Blue
        Me.txtOrgPaidAmt.Location = New System.Drawing.Point(54, 213)
        Me.txtOrgPaidAmt.Name = "txtOrgPaidAmt"
        Me.txtOrgPaidAmt.Size = New System.Drawing.Size(34, 33)
        Me.txtOrgPaidAmt.TabIndex = 3218
        Me.txtOrgPaidAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtOrgPaidAmt.Visible = False
        '
        'txtCName
        '
        Me.txtCName.Location = New System.Drawing.Point(531, 178)
        Me.txtCName.Name = "txtCName"
        Me.txtCName.Size = New System.Drawing.Size(153, 28)
        Me.txtCName.TabIndex = 3219
        Me.txtCName.Visible = False
        '
        'txtDName
        '
        Me.txtDName.Location = New System.Drawing.Point(102, 195)
        Me.txtDName.Name = "txtDName"
        Me.txtDName.Size = New System.Drawing.Size(30, 28)
        Me.txtDName.TabIndex = 3482
        Me.txtDName.Visible = False
        '
        'DmAID
        '
        Me.DmAID.Location = New System.Drawing.Point(112, 207)
        Me.DmAID.Name = "DmAID"
        Me.DmAID.Size = New System.Drawing.Size(30, 28)
        Me.DmAID.TabIndex = 3481
        Me.DmAID.Visible = False
        '
        'DAID
        '
        Me.DAID.Location = New System.Drawing.Point(102, 209)
        Me.DAID.Name = "DAID"
        Me.DAID.Size = New System.Drawing.Size(30, 28)
        Me.DAID.TabIndex = 3480
        Me.DAID.Visible = False
        '
        'FrmCEditByVr
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(355, 215)
        Me.Controls.Add(Me.txtDName)
        Me.Controls.Add(Me.DmAID)
        Me.Controls.Add(Me.DAID)
        Me.Controls.Add(Me.txtCName)
        Me.Controls.Add(Me.txtOrgPaidAmt)
        Me.Controls.Add(Me.CAID)
        Me.Controls.Add(Me.txtSDt)
        Me.Controls.Add(Me.UiGroupBox1)
        Me.Controls.Add(Me.uiBtnAdd)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmCEditByVr"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "ပြင်ရန်"
        Me.UiGroupBox1.ResumeLayout(False)
        Me.UiGroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label2 As Label
    Friend WithEvents txtVr As TextBox
    Friend WithEvents CAID As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtPaidAmt As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtTotal As TextBox
    Friend WithEvents txtSDt As TextBox
    Friend WithEvents UiGroupBox1 As GroupBox
    Friend WithEvents uiBtnAdd As Button
    Friend WithEvents txtOrgPaidAmt As TextBox
    Friend WithEvents txtCName As TextBox
    Friend WithEvents cboBankName As ComboBox
    Friend WithEvents lblBankName As Label
    Friend WithEvents txtDName As TextBox
    Friend WithEvents DmAID As TextBox
    Friend WithEvents DAID As TextBox
End Class
