<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmAddAccount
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmAddAccount))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lblStore = New System.Windows.Forms.Label()
        Me.cboCashBank = New System.Windows.Forms.ComboBox()
        Me.txtAccount = New System.Windows.Forms.TextBox()
        Me.txtOName = New System.Windows.Forms.TextBox()
        Me.AID = New System.Windows.Forms.TextBox()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtCAName = New System.Windows.Forms.TextBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.cboLinkCA = New System.Windows.Forms.ComboBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.cboLinkBank = New System.Windows.Forms.ComboBox()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(7, 83)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(104, 26)
        Me.Label1.TabIndex = 3347
        Me.Label1.Text = "Account Name"
        '
        'lblStore
        '
        Me.lblStore.AutoSize = True
        Me.lblStore.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.lblStore.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.lblStore.Location = New System.Drawing.Point(7, 46)
        Me.lblStore.Name = "lblStore"
        Me.lblStore.Size = New System.Drawing.Size(96, 26)
        Me.lblStore.TabIndex = 3346
        Me.lblStore.Text = "CASH / BANK"
        '
        'cboCashBank
        '
        Me.cboCashBank.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboCashBank.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboCashBank.BackColor = System.Drawing.Color.White
        Me.cboCashBank.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboCashBank.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.cboCashBank.ForeColor = System.Drawing.Color.Black
        Me.cboCashBank.FormattingEnabled = True
        Me.cboCashBank.Items.AddRange(New Object() {"BANK", "CASH"})
        Me.cboCashBank.Location = New System.Drawing.Point(117, 42)
        Me.cboCashBank.Name = "cboCashBank"
        Me.cboCashBank.Size = New System.Drawing.Size(230, 34)
        Me.cboCashBank.TabIndex = 2
        '
        'txtAccount
        '
        Me.txtAccount.BackColor = System.Drawing.Color.White
        Me.txtAccount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAccount.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAccount.Location = New System.Drawing.Point(117, 80)
        Me.txtAccount.Name = "txtAccount"
        Me.txtAccount.Size = New System.Drawing.Size(230, 33)
        Me.txtAccount.TabIndex = 3
        '
        'txtOName
        '
        Me.txtOName.Location = New System.Drawing.Point(283, 237)
        Me.txtOName.Name = "txtOName"
        Me.txtOName.Size = New System.Drawing.Size(30, 28)
        Me.txtOName.TabIndex = 3342
        Me.txtOName.Visible = False
        '
        'AID
        '
        Me.AID.Location = New System.Drawing.Point(247, 237)
        Me.AID.Name = "AID"
        Me.AID.Size = New System.Drawing.Size(30, 28)
        Me.AID.TabIndex = 3341
        Me.AID.Visible = False
        '
        'Button3
        '
        Me.Button3.BackColor = System.Drawing.Color.White
        Me.Button3.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.sale_credit_sale
        Me.Button3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button3.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button3.ForeColor = System.Drawing.Color.White
        Me.Button3.Location = New System.Drawing.Point(6, 217)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(346, 35)
        Me.Button3.TabIndex = 4
        Me.Button3.Text = "OK"
        Me.Button3.UseVisualStyleBackColor = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(7, 8)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(98, 26)
        Me.Label2.TabIndex = 3349
        Me.Label2.Text = "Cash Account"
        '
        'txtCAName
        '
        Me.txtCAName.BackColor = System.Drawing.Color.White
        Me.txtCAName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCAName.Enabled = False
        Me.txtCAName.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCAName.Location = New System.Drawing.Point(117, 5)
        Me.txtCAName.Name = "txtCAName"
        Me.txtCAName.Size = New System.Drawing.Size(230, 33)
        Me.txtCAName.TabIndex = 1
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.cboLinkCA)
        Me.GroupBox1.Controls.Add(Me.Button1)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.cboLinkBank)
        Me.GroupBox1.Location = New System.Drawing.Point(7, 116)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(345, 95)
        Me.GroupBox1.TabIndex = 3350
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Link Account"
        '
        'cboLinkCA
        '
        Me.cboLinkCA.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboLinkCA.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboLinkCA.BackColor = System.Drawing.Color.White
        Me.cboLinkCA.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboLinkCA.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.cboLinkCA.ForeColor = System.Drawing.Color.Black
        Me.cboLinkCA.FormattingEnabled = True
        Me.cboLinkCA.Items.AddRange(New Object() {"BANK", "CASH"})
        Me.cboLinkCA.Location = New System.Drawing.Point(110, 16)
        Me.cboLinkCA.Name = "cboLinkCA"
        Me.cboLinkCA.Size = New System.Drawing.Size(230, 34)
        Me.cboLinkCA.TabIndex = 3354
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(317, 54)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(23, 34)
        Me.Button1.TabIndex = 3351
        Me.Button1.Text = "?"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(5, 20)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(98, 26)
        Me.Label3.TabIndex = 3353
        Me.Label3.Text = "Cash Account"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.Label4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label4.Location = New System.Drawing.Point(7, 58)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(48, 26)
        Me.Label4.TabIndex = 3352
        Me.Label4.Text = "BANK"
        '
        'cboLinkBank
        '
        Me.cboLinkBank.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboLinkBank.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboLinkBank.BackColor = System.Drawing.Color.White
        Me.cboLinkBank.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboLinkBank.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.cboLinkBank.ForeColor = System.Drawing.Color.Black
        Me.cboLinkBank.FormattingEnabled = True
        Me.cboLinkBank.Items.AddRange(New Object() {"BANK", "CASH"})
        Me.cboLinkBank.Location = New System.Drawing.Point(110, 54)
        Me.cboLinkBank.Name = "cboLinkBank"
        Me.cboLinkBank.Size = New System.Drawing.Size(203, 34)
        Me.cboLinkBank.TabIndex = 3351
        '
        'FrmAddAccount
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(359, 257)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txtCAName)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.lblStore)
        Me.Controls.Add(Me.cboCashBank)
        Me.Controls.Add(Me.txtAccount)
        Me.Controls.Add(Me.Button3)
        Me.Controls.Add(Me.txtOName)
        Me.Controls.Add(Me.AID)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmAddAccount"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "ADD Account"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents lblStore As Label
    Friend WithEvents cboCashBank As ComboBox
    Friend WithEvents txtAccount As TextBox
    Friend WithEvents Button3 As Button
    Friend WithEvents txtOName As TextBox
    Friend WithEvents AID As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtCAName As TextBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents cboLinkBank As ComboBox
    Friend WithEvents cboLinkCA As ComboBox
    Friend WithEvents Button1 As Button
End Class
