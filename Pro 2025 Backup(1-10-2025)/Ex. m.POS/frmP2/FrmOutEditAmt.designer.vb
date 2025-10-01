<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmOutEditAmt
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmOutEditAmt))
        Me.Label25 = New System.Windows.Forms.Label()
        Me.txtCashC = New System.Windows.Forms.TextBox()
        Me.txtRemark = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtCash = New System.Windows.Forms.TextBox()
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.UiGroupBox2 = New System.Windows.Forms.GroupBox()
        Me.txtOutAmtBank = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtCashBank = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtOutAmt = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtOutAmtC = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.AID = New System.Windows.Forms.TextBox()
        Me.txtSupplier = New System.Windows.Forms.TextBox()
        Me.CAID = New System.Windows.Forms.TextBox()
        Me.UiGroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label25
        '
        Me.Label25.AutoSize = True
        Me.Label25.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label25.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label25.Location = New System.Drawing.Point(6, 60)
        Me.Label25.Name = "Label25"
        Me.Label25.Size = New System.Drawing.Size(61, 26)
        Me.Label25.TabIndex = 3184
        Me.Label25.Text = "ရငွေ ($)"
        '
        'txtCashC
        '
        Me.txtCashC.BackColor = System.Drawing.Color.White
        Me.txtCashC.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCashC.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCashC.Location = New System.Drawing.Point(109, 55)
        Me.txtCashC.Name = "txtCashC"
        Me.txtCashC.Size = New System.Drawing.Size(173, 33)
        Me.txtCashC.TabIndex = 2
        Me.txtCashC.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtRemark
        '
        Me.txtRemark.BackColor = System.Drawing.Color.White
        Me.txtRemark.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRemark.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRemark.Location = New System.Drawing.Point(109, 235)
        Me.txtRemark.Multiline = True
        Me.txtRemark.Name = "txtRemark"
        Me.txtRemark.Size = New System.Drawing.Size(173, 88)
        Me.txtRemark.TabIndex = 7
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label9.Location = New System.Drawing.Point(6, 236)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(64, 26)
        Me.Label9.TabIndex = 33
        Me.Label9.Text = "မှတ်ချက်"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label6.Location = New System.Drawing.Point(6, 24)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(39, 26)
        Me.Label6.TabIndex = 26
        Me.Label6.Text = "ရငွေ"
        '
        'txtCash
        '
        Me.txtCash.BackColor = System.Drawing.Color.White
        Me.txtCash.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCash.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCash.Location = New System.Drawing.Point(109, 19)
        Me.txtCash.Name = "txtCash"
        Me.txtCash.Size = New System.Drawing.Size(173, 33)
        Me.txtCash.TabIndex = 1
        Me.txtCash.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'ToolTip1
        '
        Me.ToolTip1.AutoPopDelay = 5000
        Me.ToolTip1.InitialDelay = 50
        Me.ToolTip1.ReshowDelay = 50
        Me.ToolTip1.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info
        '
        'UiGroupBox2
        '
        Me.UiGroupBox2.Controls.Add(Me.txtOutAmtBank)
        Me.UiGroupBox2.Controls.Add(Me.Label2)
        Me.UiGroupBox2.Controls.Add(Me.txtCashBank)
        Me.UiGroupBox2.Controls.Add(Me.Label1)
        Me.UiGroupBox2.Controls.Add(Me.txtOutAmt)
        Me.UiGroupBox2.Controls.Add(Me.Label3)
        Me.UiGroupBox2.Controls.Add(Me.txtOutAmtC)
        Me.UiGroupBox2.Controls.Add(Me.Label4)
        Me.UiGroupBox2.Controls.Add(Me.txtCash)
        Me.UiGroupBox2.Controls.Add(Me.Label6)
        Me.UiGroupBox2.Controls.Add(Me.Label9)
        Me.UiGroupBox2.Controls.Add(Me.txtRemark)
        Me.UiGroupBox2.Controls.Add(Me.txtCashC)
        Me.UiGroupBox2.Controls.Add(Me.Label25)
        Me.UiGroupBox2.Location = New System.Drawing.Point(6, 3)
        Me.UiGroupBox2.Name = "UiGroupBox2"
        Me.UiGroupBox2.Size = New System.Drawing.Size(286, 328)
        Me.UiGroupBox2.TabIndex = 3200
        Me.UiGroupBox2.TabStop = False
        '
        'txtOutAmtBank
        '
        Me.txtOutAmtBank.BackColor = System.Drawing.Color.White
        Me.txtOutAmtBank.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtOutAmtBank.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOutAmtBank.Location = New System.Drawing.Point(109, 199)
        Me.txtOutAmtBank.Name = "txtOutAmtBank"
        Me.txtOutAmtBank.Size = New System.Drawing.Size(173, 33)
        Me.txtOutAmtBank.TabIndex = 6
        Me.txtOutAmtBank.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(6, 204)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(103, 26)
        Me.Label2.TabIndex = 3485
        Me.Label2.Text = "ပေးငွေ (BANK)"
        '
        'txtCashBank
        '
        Me.txtCashBank.BackColor = System.Drawing.Color.White
        Me.txtCashBank.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCashBank.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCashBank.Location = New System.Drawing.Point(109, 91)
        Me.txtCashBank.Name = "txtCashBank"
        Me.txtCashBank.Size = New System.Drawing.Size(173, 33)
        Me.txtCashBank.TabIndex = 3
        Me.txtCashBank.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(6, 96)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(90, 26)
        Me.Label1.TabIndex = 3483
        Me.Label1.Text = "ရငွေ (BANK)"
        '
        'txtOutAmt
        '
        Me.txtOutAmt.BackColor = System.Drawing.Color.White
        Me.txtOutAmt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtOutAmt.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOutAmt.Location = New System.Drawing.Point(109, 127)
        Me.txtOutAmt.Name = "txtOutAmt"
        Me.txtOutAmt.Size = New System.Drawing.Size(173, 33)
        Me.txtOutAmt.TabIndex = 4
        Me.txtOutAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(6, 132)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(52, 26)
        Me.Label3.TabIndex = 3200
        Me.Label3.Text = "ပေးငွေ"
        '
        'txtOutAmtC
        '
        Me.txtOutAmtC.BackColor = System.Drawing.Color.White
        Me.txtOutAmtC.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtOutAmtC.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOutAmtC.Location = New System.Drawing.Point(109, 163)
        Me.txtOutAmtC.Name = "txtOutAmtC"
        Me.txtOutAmtC.Size = New System.Drawing.Size(173, 33)
        Me.txtOutAmtC.TabIndex = 5
        Me.txtOutAmtC.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label4.Location = New System.Drawing.Point(6, 168)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(74, 26)
        Me.Label4.TabIndex = 3202
        Me.Label4.Text = "ပေးငွေ ($)"
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.White
        Me.Button1.BackgroundImage = Global.Ex.m.POS.My.Resources.Resources.sale_credit_sale
        Me.Button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button1.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.ForeColor = System.Drawing.Color.White
        Me.Button1.Location = New System.Drawing.Point(158, 337)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(134, 35)
        Me.Button1.TabIndex = 8
        Me.Button1.Text = "ပြင်ရန်"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'AID
        '
        Me.AID.BackColor = System.Drawing.Color.White
        Me.AID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.AID.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.AID.Location = New System.Drawing.Point(6, 342)
        Me.AID.Name = "AID"
        Me.AID.Size = New System.Drawing.Size(43, 33)
        Me.AID.TabIndex = 3486
        Me.AID.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.AID.Visible = False
        '
        'txtSupplier
        '
        Me.txtSupplier.BackColor = System.Drawing.Color.White
        Me.txtSupplier.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSupplier.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSupplier.Location = New System.Drawing.Point(55, 340)
        Me.txtSupplier.Name = "txtSupplier"
        Me.txtSupplier.Size = New System.Drawing.Size(43, 33)
        Me.txtSupplier.TabIndex = 3490
        Me.txtSupplier.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtSupplier.Visible = False
        '
        'CAID
        '
        Me.CAID.BackColor = System.Drawing.Color.White
        Me.CAID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.CAID.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CAID.Location = New System.Drawing.Point(104, 340)
        Me.CAID.Name = "CAID"
        Me.CAID.Size = New System.Drawing.Size(43, 33)
        Me.CAID.TabIndex = 3491
        Me.CAID.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.CAID.Visible = False
        '
        'FrmOutEditAmt
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 26.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(298, 375)
        Me.Controls.Add(Me.CAID)
        Me.Controls.Add(Me.txtSupplier)
        Me.Controls.Add(Me.AID)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.UiGroupBox2)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmOutEditAmt"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "ထွက်ငွေပြင်ရန်"
        Me.UiGroupBox2.ResumeLayout(False)
        Me.UiGroupBox2.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents ToolTip1 As ToolTip
    Friend WithEvents Label25 As Label
    Friend WithEvents txtCashC As TextBox
    Friend WithEvents txtRemark As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents txtCash As TextBox
    Friend WithEvents UiGroupBox2 As GroupBox
    Friend WithEvents Button1 As Button
    Friend WithEvents txtOutAmt As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtOutAmtC As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtOutAmtBank As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtCashBank As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents AID As TextBox
    Friend WithEvents txtSupplier As TextBox
    Friend WithEvents CAID As TextBox
End Class
