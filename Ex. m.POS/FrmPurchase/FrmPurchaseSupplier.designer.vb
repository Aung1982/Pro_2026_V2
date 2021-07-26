<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmPurchaseSupplier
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmPurchaseSupplier))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.DateTimePicker1 = New System.Windows.Forms.DateTimePicker()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.SID = New System.Windows.Forms.TextBox()
        Me.lblCur = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.txtRemC = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.cboSup = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtRemKs = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.txtCurStd = New System.Windows.Forms.TextBox()
        Me.txtTotalRemain = New System.Windows.Forms.TextBox()
        Me.lbl_TotalRem = New System.Windows.Forms.Label()
        Me.txtRemain = New System.Windows.Forms.TextBox()
        Me.lbl_Rem = New System.Windows.Forms.Label()
        Me.txtCash = New System.Windows.Forms.TextBox()
        Me.lbl_Cash = New System.Windows.Forms.Label()
        Me.txtTotal = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.DateTimePicker1)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Location = New System.Drawing.Point(8, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(280, 51)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        '
        'DateTimePicker1
        '
        Me.DateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DateTimePicker1.Location = New System.Drawing.Point(100, 16)
        Me.DateTimePicker1.Name = "DateTimePicker1"
        Me.DateTimePicker1.Size = New System.Drawing.Size(174, 28)
        Me.DateTimePicker1.TabIndex = 5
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
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.txtCurStd)
        Me.GroupBox2.Controls.Add(Me.SID)
        Me.GroupBox2.Controls.Add(Me.lblCur)
        Me.GroupBox2.Controls.Add(Me.Label12)
        Me.GroupBox2.Controls.Add(Me.txtRemC)
        Me.GroupBox2.Controls.Add(Me.Label5)
        Me.GroupBox2.Controls.Add(Me.Button1)
        Me.GroupBox2.Controls.Add(Me.cboSup)
        Me.GroupBox2.Controls.Add(Me.Label3)
        Me.GroupBox2.Controls.Add(Me.txtRemKs)
        Me.GroupBox2.Controls.Add(Me.Label4)
        Me.GroupBox2.Location = New System.Drawing.Point(8, 67)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(280, 118)
        Me.GroupBox2.TabIndex = 6
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "ကုန်သွင်းသူ"
        '
        'SID
        '
        Me.SID.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SID.Location = New System.Drawing.Point(61, 48)
        Me.SID.Name = "SID"
        Me.SID.Size = New System.Drawing.Size(25, 28)
        Me.SID.TabIndex = 17
        Me.SID.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.SID.Visible = False
        '
        'lblCur
        '
        Me.lblCur.AutoSize = True
        Me.lblCur.Location = New System.Drawing.Point(248, 85)
        Me.lblCur.Name = "lblCur"
        Me.lblCur.Size = New System.Drawing.Size(16, 21)
        Me.lblCur.TabIndex = 11
        Me.lblCur.Text = "$"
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
        'txtRemC
        '
        Me.txtRemC.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtRemC.Enabled = False
        Me.txtRemC.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRemC.Location = New System.Drawing.Point(100, 82)
        Me.txtRemC.Name = "txtRemC"
        Me.txtRemC.Size = New System.Drawing.Size(143, 21)
        Me.txtRemC.TabIndex = 9
        Me.txtRemC.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(5, 83)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(46, 21)
        Me.Label5.TabIndex = 8
        Me.Label5.Text = "ကျန်ငွေ"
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
        'cboSup
        '
        Me.cboSup.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboSup.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboSup.FormattingEnabled = True
        Me.cboSup.Location = New System.Drawing.Point(100, 17)
        Me.cboSup.Name = "cboSup"
        Me.cboSup.Size = New System.Drawing.Size(143, 29)
        Me.cboSup.TabIndex = 7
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
        'txtRemKs
        '
        Me.txtRemKs.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtRemKs.Enabled = False
        Me.txtRemKs.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRemKs.Location = New System.Drawing.Point(100, 50)
        Me.txtRemKs.Name = "txtRemKs"
        Me.txtRemKs.Size = New System.Drawing.Size(143, 21)
        Me.txtRemKs.TabIndex = 3
        Me.txtRemKs.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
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
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.txtTotalRemain)
        Me.GroupBox3.Controls.Add(Me.lbl_TotalRem)
        Me.GroupBox3.Controls.Add(Me.txtRemain)
        Me.GroupBox3.Controls.Add(Me.lbl_Rem)
        Me.GroupBox3.Controls.Add(Me.txtCash)
        Me.GroupBox3.Controls.Add(Me.lbl_Cash)
        Me.GroupBox3.Controls.Add(Me.txtTotal)
        Me.GroupBox3.Controls.Add(Me.Label6)
        Me.GroupBox3.Location = New System.Drawing.Point(8, 193)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(280, 163)
        Me.GroupBox3.TabIndex = 10
        Me.GroupBox3.TabStop = False
        '
        'txtCurStd
        '
        Me.txtCurStd.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCurStd.Location = New System.Drawing.Point(117, 57)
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
        Me.txtTotalRemain.Location = New System.Drawing.Point(100, 130)
        Me.txtTotalRemain.Name = "txtTotalRemain"
        Me.txtTotalRemain.Size = New System.Drawing.Size(174, 28)
        Me.txtTotalRemain.TabIndex = 16
        Me.txtTotalRemain.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lbl_TotalRem
        '
        Me.lbl_TotalRem.AutoSize = True
        Me.lbl_TotalRem.Location = New System.Drawing.Point(5, 137)
        Me.lbl_TotalRem.Name = "lbl_TotalRem"
        Me.lbl_TotalRem.Size = New System.Drawing.Size(86, 21)
        Me.lbl_TotalRem.TabIndex = 15
        Me.lbl_TotalRem.Text = "စုစုပေါင်းကျန်ငွေ"
        '
        'txtRemain
        '
        Me.txtRemain.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtRemain.Enabled = False
        Me.txtRemain.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRemain.Location = New System.Drawing.Point(100, 93)
        Me.txtRemain.Name = "txtRemain"
        Me.txtRemain.Size = New System.Drawing.Size(174, 28)
        Me.txtRemain.TabIndex = 14
        Me.txtRemain.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lbl_Rem
        '
        Me.lbl_Rem.AutoSize = True
        Me.lbl_Rem.Location = New System.Drawing.Point(5, 101)
        Me.lbl_Rem.Name = "lbl_Rem"
        Me.lbl_Rem.Size = New System.Drawing.Size(46, 21)
        Me.lbl_Rem.TabIndex = 13
        Me.lbl_Rem.Text = "ကျန်ငွေ"
        '
        'txtCash
        '
        Me.txtCash.BackColor = System.Drawing.Color.White
        Me.txtCash.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCash.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCash.Location = New System.Drawing.Point(100, 56)
        Me.txtCash.Name = "txtCash"
        Me.txtCash.Size = New System.Drawing.Size(174, 35)
        Me.txtCash.TabIndex = 12
        Me.txtCash.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lbl_Cash
        '
        Me.lbl_Cash.AutoSize = True
        Me.lbl_Cash.Location = New System.Drawing.Point(5, 62)
        Me.lbl_Cash.Name = "lbl_Cash"
        Me.lbl_Cash.Size = New System.Drawing.Size(57, 21)
        Me.lbl_Cash.TabIndex = 11
        Me.lbl_Cash.Text = "ပေးချေငွေ"
        '
        'txtTotal
        '
        Me.txtTotal.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtTotal.Enabled = False
        Me.txtTotal.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTotal.Location = New System.Drawing.Point(100, 19)
        Me.txtTotal.Name = "txtTotal"
        Me.txtTotal.Size = New System.Drawing.Size(174, 28)
        Me.txtTotal.TabIndex = 9
        Me.txtTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(5, 25)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(43, 21)
        Me.Label6.TabIndex = 8
        Me.Label6.Text = "သင့်ငွေ"
        '
        'FrmPurchaseSupplier
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(296, 363)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmPurchaseSupplier"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "အကြွေးဝယ်"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents DateTimePicker1 As DateTimePicker
    Friend WithEvents Label1 As Label
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents Button1 As Button
    Friend WithEvents cboSup As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtRemKs As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtRemC As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents txtTotalRemain As TextBox
    Friend WithEvents lbl_TotalRem As Label
    Friend WithEvents txtRemain As TextBox
    Friend WithEvents lbl_Rem As Label
    Friend WithEvents txtCash As TextBox
    Friend WithEvents lbl_Cash As Label
    Friend WithEvents txtTotal As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents lblCur As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents txtCurStd As TextBox
    Friend WithEvents SID As TextBox
End Class
