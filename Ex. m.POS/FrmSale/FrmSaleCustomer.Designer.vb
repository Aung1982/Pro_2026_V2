<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmSaleCustomer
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmSaleCustomer))
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.txtCurStd = New System.Windows.Forms.TextBox()
        Me.txtTotalRemain = New System.Windows.Forms.TextBox()
        Me.lblTotalRemain = New System.Windows.Forms.Label()
        Me.txtRemain = New System.Windows.Forms.TextBox()
        Me.lblRem = New System.Windows.Forms.Label()
        Me.txtCash = New System.Windows.Forms.TextBox()
        Me.lblCash = New System.Windows.Forms.Label()
        Me.txtSubTotal = New System.Windows.Forms.TextBox()
        Me.txtTotal = New System.Windows.Forms.TextBox()
        Me.lblTotal = New System.Windows.Forms.Label()
        Me.lblDisc = New System.Windows.Forms.Label()
        Me.txtDiscount = New System.Windows.Forms.TextBox()
        Me.lblSubTotal = New System.Windows.Forms.Label()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.txtAddress = New System.Windows.Forms.TextBox()
        Me.txtPhNo = New System.Windows.Forms.TextBox()
        Me.CID = New System.Windows.Forms.TextBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.cboCust = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtPrvReamin = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.txtDate = New System.Windows.Forms.DateTimePicker()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtVNo = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.txtCurStd)
        Me.GroupBox3.Controls.Add(Me.txtTotalRemain)
        Me.GroupBox3.Controls.Add(Me.lblTotalRemain)
        Me.GroupBox3.Controls.Add(Me.txtRemain)
        Me.GroupBox3.Controls.Add(Me.lblRem)
        Me.GroupBox3.Controls.Add(Me.txtCash)
        Me.GroupBox3.Controls.Add(Me.lblCash)
        Me.GroupBox3.Controls.Add(Me.txtSubTotal)
        Me.GroupBox3.Controls.Add(Me.txtTotal)
        Me.GroupBox3.Controls.Add(Me.lblTotal)
        Me.GroupBox3.Controls.Add(Me.lblDisc)
        Me.GroupBox3.Controls.Add(Me.txtDiscount)
        Me.GroupBox3.Controls.Add(Me.lblSubTotal)
        Me.GroupBox3.Location = New System.Drawing.Point(6, 156)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(280, 240)
        Me.GroupBox3.TabIndex = 6
        Me.GroupBox3.TabStop = False
        '
        'txtCurStd
        '
        Me.txtCurStd.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCurStd.Location = New System.Drawing.Point(61, 19)
        Me.txtCurStd.Name = "txtCurStd"
        Me.txtCurStd.Size = New System.Drawing.Size(25, 28)
        Me.txtCurStd.TabIndex = 12
        Me.txtCurStd.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtCurStd.Visible = False
        '
        'txtTotalRemain
        '
        Me.txtTotalRemain.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtTotalRemain.Enabled = False
        Me.txtTotalRemain.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTotalRemain.Location = New System.Drawing.Point(100, 200)
        Me.txtTotalRemain.Name = "txtTotalRemain"
        Me.txtTotalRemain.Size = New System.Drawing.Size(174, 28)
        Me.txtTotalRemain.TabIndex = 16
        Me.txtTotalRemain.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblTotalRemain
        '
        Me.lblTotalRemain.AutoSize = True
        Me.lblTotalRemain.Location = New System.Drawing.Point(5, 207)
        Me.lblTotalRemain.Name = "lblTotalRemain"
        Me.lblTotalRemain.Size = New System.Drawing.Size(86, 21)
        Me.lblTotalRemain.TabIndex = 15
        Me.lblTotalRemain.Text = "စုစုပေါင်းကျန်ငွေ"
        '
        'txtRemain
        '
        Me.txtRemain.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtRemain.Enabled = False
        Me.txtRemain.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRemain.Location = New System.Drawing.Point(100, 163)
        Me.txtRemain.Name = "txtRemain"
        Me.txtRemain.Size = New System.Drawing.Size(174, 28)
        Me.txtRemain.TabIndex = 14
        Me.txtRemain.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblRem
        '
        Me.lblRem.AutoSize = True
        Me.lblRem.Location = New System.Drawing.Point(5, 171)
        Me.lblRem.Name = "lblRem"
        Me.lblRem.Size = New System.Drawing.Size(46, 21)
        Me.lblRem.TabIndex = 13
        Me.lblRem.Text = "ကျန်ငွေ"
        '
        'txtCash
        '
        Me.txtCash.BackColor = System.Drawing.Color.White
        Me.txtCash.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCash.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCash.Location = New System.Drawing.Point(100, 126)
        Me.txtCash.Name = "txtCash"
        Me.txtCash.Size = New System.Drawing.Size(174, 35)
        Me.txtCash.TabIndex = 8
        Me.txtCash.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblCash
        '
        Me.lblCash.AutoSize = True
        Me.lblCash.Location = New System.Drawing.Point(5, 132)
        Me.lblCash.Name = "lblCash"
        Me.lblCash.Size = New System.Drawing.Size(75, 21)
        Me.lblCash.TabIndex = 11
        Me.lblCash.Text = "စရံ/ပေးချေငွေ"
        '
        'txtSubTotal
        '
        Me.txtSubTotal.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtSubTotal.Enabled = False
        Me.txtSubTotal.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSubTotal.Location = New System.Drawing.Point(100, 15)
        Me.txtSubTotal.Name = "txtSubTotal"
        Me.txtSubTotal.Size = New System.Drawing.Size(174, 28)
        Me.txtSubTotal.TabIndex = 10
        Me.txtSubTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtTotal
        '
        Me.txtTotal.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtTotal.Enabled = False
        Me.txtTotal.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTotal.Location = New System.Drawing.Point(100, 89)
        Me.txtTotal.Name = "txtTotal"
        Me.txtTotal.Size = New System.Drawing.Size(174, 28)
        Me.txtTotal.TabIndex = 9
        Me.txtTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblTotal
        '
        Me.lblTotal.AutoSize = True
        Me.lblTotal.Location = New System.Drawing.Point(5, 95)
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.Size = New System.Drawing.Size(43, 21)
        Me.lblTotal.TabIndex = 8
        Me.lblTotal.Text = "သင့်ငွေ"
        '
        'lblDisc
        '
        Me.lblDisc.AutoSize = True
        Me.lblDisc.Location = New System.Drawing.Point(5, 59)
        Me.lblDisc.Name = "lblDisc"
        Me.lblDisc.Size = New System.Drawing.Size(52, 21)
        Me.lblDisc.TabIndex = 4
        Me.lblDisc.Text = "လျော့ငွေ"
        '
        'txtDiscount
        '
        Me.txtDiscount.BackColor = System.Drawing.Color.White
        Me.txtDiscount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDiscount.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDiscount.Location = New System.Drawing.Point(100, 52)
        Me.txtDiscount.Name = "txtDiscount"
        Me.txtDiscount.Size = New System.Drawing.Size(174, 35)
        Me.txtDiscount.TabIndex = 7
        Me.txtDiscount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblSubTotal
        '
        Me.lblSubTotal.AutoSize = True
        Me.lblSubTotal.Location = New System.Drawing.Point(5, 22)
        Me.lblSubTotal.Name = "lblSubTotal"
        Me.lblSubTotal.Size = New System.Drawing.Size(50, 21)
        Me.lblSubTotal.TabIndex = 2
        Me.lblSubTotal.Text = "စုစုပေါင်း"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.txtAddress)
        Me.GroupBox2.Controls.Add(Me.txtPhNo)
        Me.GroupBox2.Controls.Add(Me.CID)
        Me.GroupBox2.Controls.Add(Me.Label12)
        Me.GroupBox2.Controls.Add(Me.Button1)
        Me.GroupBox2.Controls.Add(Me.cboCust)
        Me.GroupBox2.Controls.Add(Me.Label3)
        Me.GroupBox2.Controls.Add(Me.txtPrvReamin)
        Me.GroupBox2.Controls.Add(Me.Label4)
        Me.GroupBox2.Location = New System.Drawing.Point(6, 65)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(280, 85)
        Me.GroupBox2.TabIndex = 4
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "ဖေါက်သည်"
        '
        'txtAddress
        '
        Me.txtAddress.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAddress.Location = New System.Drawing.Point(69, 18)
        Me.txtAddress.Name = "txtAddress"
        Me.txtAddress.Size = New System.Drawing.Size(25, 28)
        Me.txtAddress.TabIndex = 19
        Me.txtAddress.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtAddress.Visible = False
        '
        'txtPhNo
        '
        Me.txtPhNo.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPhNo.Location = New System.Drawing.Point(41, 24)
        Me.txtPhNo.Name = "txtPhNo"
        Me.txtPhNo.Size = New System.Drawing.Size(25, 28)
        Me.txtPhNo.TabIndex = 18
        Me.txtPhNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtPhNo.Visible = False
        '
        'CID
        '
        Me.CID.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CID.Location = New System.Drawing.Point(61, 48)
        Me.CID.Name = "CID"
        Me.CID.Size = New System.Drawing.Size(25, 28)
        Me.CID.TabIndex = 17
        Me.CID.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.CID.Visible = False
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(248, 57)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(21, 21)
        Me.Label12.TabIndex = 10
        Me.Label12.Text = "ks"
        '
        'Button1
        '
        Me.Button1.BackgroundImage = Global.Ex.m.POS.My.Resources.Resources.Plus
        Me.Button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button1.ForeColor = System.Drawing.Color.White
        Me.Button1.Location = New System.Drawing.Point(247, 17)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(29, 29)
        Me.Button1.TabIndex = 7
        Me.Button1.UseVisualStyleBackColor = True
        '
        'cboCust
        '
        Me.cboCust.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboCust.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboCust.FormattingEnabled = True
        Me.cboCust.Location = New System.Drawing.Point(100, 17)
        Me.cboCust.Name = "cboCust"
        Me.cboCust.Size = New System.Drawing.Size(143, 29)
        Me.cboCust.TabIndex = 5
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(5, 55)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(46, 21)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "ကျန်ငွေ"
        '
        'txtPrvReamin
        '
        Me.txtPrvReamin.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtPrvReamin.Enabled = False
        Me.txtPrvReamin.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPrvReamin.Location = New System.Drawing.Point(100, 50)
        Me.txtPrvReamin.Name = "txtPrvReamin"
        Me.txtPrvReamin.Size = New System.Drawing.Size(143, 21)
        Me.txtPrvReamin.TabIndex = 3
        Me.txtPrvReamin.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(5, 22)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(40, 21)
        Me.Label4.TabIndex = 2
        Me.Label4.Text = "အမည်"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.txtDate)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Location = New System.Drawing.Point(6, 8)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(280, 51)
        Me.GroupBox1.TabIndex = 1
        Me.GroupBox1.TabStop = False
        '
        'txtDate
        '
        Me.txtDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtDate.Location = New System.Drawing.Point(100, 16)
        Me.txtDate.Name = "txtDate"
        Me.txtDate.Size = New System.Drawing.Size(174, 28)
        Me.txtDate.TabIndex = 2
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(317, 83)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(39, 21)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "နံပါတ်"
        Me.Label2.Visible = False
        '
        'txtVNo
        '
        Me.txtVNo.Location = New System.Drawing.Point(411, 79)
        Me.txtVNo.Name = "txtVNo"
        Me.txtVNo.Size = New System.Drawing.Size(174, 28)
        Me.txtVNo.TabIndex = 3
        Me.txtVNo.Visible = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(6, 20)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(37, 21)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "ရက်စွဲ"
        '
        'FrmSaleCustomer
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(291, 398)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.txtVNo)
        Me.Controls.Add(Me.GroupBox1)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmSaleCustomer"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "ဖေါက်သည်ဖြင့် အရောင်းစာရင်းသွင်းရန်"
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents txtCurStd As TextBox
    Friend WithEvents txtTotalRemain As TextBox
    Friend WithEvents lblTotalRemain As Label
    Friend WithEvents txtRemain As TextBox
    Friend WithEvents lblRem As Label
    Friend WithEvents txtCash As TextBox
    Friend WithEvents lblCash As Label
    Friend WithEvents txtSubTotal As TextBox
    Friend WithEvents txtTotal As TextBox
    Friend WithEvents lblTotal As Label
    Friend WithEvents lblDisc As Label
    Friend WithEvents txtDiscount As TextBox
    Friend WithEvents lblSubTotal As Label
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents CID As TextBox
    Friend WithEvents Label12 As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents cboCust As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtPrvReamin As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents txtDate As DateTimePicker
    Friend WithEvents Label2 As Label
    Friend WithEvents txtVNo As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents txtAddress As TextBox
    Friend WithEvents txtPhNo As TextBox
End Class
