<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UC_InternalTransferPaid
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
        Me.pnlContent = New System.Windows.Forms.Panel()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtRemark = New System.Windows.Forms.TextBox()
        Me.cboToStore = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtToCAccount = New System.Windows.Forms.ComboBox()
        Me.txtToAccount = New System.Windows.Forms.ComboBox()
        Me.cboOAccount = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtTranAmount = New System.Windows.Forms.TextBox()
        Me.pnlContent.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlContent
        '
        Me.pnlContent.BackColor = System.Drawing.Color.White
        Me.pnlContent.Controls.Add(Me.Label7)
        Me.pnlContent.Controls.Add(Me.txtRemark)
        Me.pnlContent.Controls.Add(Me.cboToStore)
        Me.pnlContent.Controls.Add(Me.Label1)
        Me.pnlContent.Controls.Add(Me.Label6)
        Me.pnlContent.Controls.Add(Me.txtToCAccount)
        Me.pnlContent.Controls.Add(Me.txtToAccount)
        Me.pnlContent.Controls.Add(Me.cboOAccount)
        Me.pnlContent.Controls.Add(Me.Label2)
        Me.pnlContent.Controls.Add(Me.Label3)
        Me.pnlContent.Controls.Add(Me.Label4)
        Me.pnlContent.Controls.Add(Me.Label5)
        Me.pnlContent.Controls.Add(Me.txtTranAmount)
        Me.pnlContent.Location = New System.Drawing.Point(0, 0)
        Me.pnlContent.Name = "pnlContent"
        Me.pnlContent.Size = New System.Drawing.Size(397, 590)
        Me.pnlContent.TabIndex = 3560
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label7.Location = New System.Drawing.Point(101, 384)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(72, 30)
        Me.Label7.TabIndex = 3572
        Me.Label7.Text = "မှတ်ချက်"
        '
        'txtRemark
        '
        Me.txtRemark.BackColor = System.Drawing.Color.White
        Me.txtRemark.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRemark.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRemark.Location = New System.Drawing.Point(176, 379)
        Me.txtRemark.Name = "txtRemark"
        Me.txtRemark.Size = New System.Drawing.Size(165, 40)
        Me.txtRemark.TabIndex = 3565
        Me.txtRemark.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'cboToStore
        '
        Me.cboToStore.BackColor = System.Drawing.Color.White
        Me.cboToStore.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboToStore.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboToStore.ForeColor = System.Drawing.Color.Black
        Me.cboToStore.FormattingEnabled = True
        Me.cboToStore.Items.AddRange(New Object() {"ငွေလွဲရန်", "ငွေသွင်းရန်"})
        Me.cboToStore.Location = New System.Drawing.Point(176, 103)
        Me.cboToStore.Name = "cboToStore"
        Me.cboToStore.Size = New System.Drawing.Size(165, 41)
        Me.cboToStore.TabIndex = 3561
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(78, 109)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(95, 30)
        Me.Label1.TabIndex = 3571
        Me.Label1.Text = "ဆိုင် / ဆိုင်ခွဲ"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label6.Location = New System.Drawing.Point(345, 314)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(28, 30)
        Me.Label6.TabIndex = 3570
        Me.Label6.Text = "ks"
        '
        'txtToCAccount
        '
        Me.txtToCAccount.BackColor = System.Drawing.Color.White
        Me.txtToCAccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.txtToCAccount.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtToCAccount.ForeColor = System.Drawing.Color.Black
        Me.txtToCAccount.FormattingEnabled = True
        Me.txtToCAccount.Items.AddRange(New Object() {"ငွေလွဲရန်", "ငွေသွင်းရန်"})
        Me.txtToCAccount.Location = New System.Drawing.Point(176, 169)
        Me.txtToCAccount.Name = "txtToCAccount"
        Me.txtToCAccount.Size = New System.Drawing.Size(165, 41)
        Me.txtToCAccount.TabIndex = 3562
        '
        'txtToAccount
        '
        Me.txtToAccount.BackColor = System.Drawing.Color.White
        Me.txtToAccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.txtToAccount.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtToAccount.ForeColor = System.Drawing.Color.Black
        Me.txtToAccount.FormattingEnabled = True
        Me.txtToAccount.Items.AddRange(New Object() {"ငွေလွဲရန်", "ငွေသွင်းရန်"})
        Me.txtToAccount.Location = New System.Drawing.Point(176, 238)
        Me.txtToAccount.Name = "txtToAccount"
        Me.txtToAccount.Size = New System.Drawing.Size(165, 41)
        Me.txtToAccount.TabIndex = 3563
        '
        'cboOAccount
        '
        Me.cboOAccount.BackColor = System.Drawing.Color.White
        Me.cboOAccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboOAccount.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboOAccount.ForeColor = System.Drawing.Color.Black
        Me.cboOAccount.FormattingEnabled = True
        Me.cboOAccount.Items.AddRange(New Object() {"ငွေလွဲရန်", "ငွေသွင်းရန်"})
        Me.cboOAccount.Location = New System.Drawing.Point(176, 36)
        Me.cboOAccount.Name = "cboOAccount"
        Me.cboOAccount.Size = New System.Drawing.Size(165, 41)
        Me.cboOAccount.TabIndex = 3560
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(44, 244)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(129, 30)
        Me.Label2.TabIndex = 3568
        Me.Label2.Text = "လက်ခံ ငွေပေးပုံစံ"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(95, 41)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(78, 30)
        Me.Label3.TabIndex = 3569
        Me.Label3.Text = "ငွေပေးပုံစံ"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label4.Location = New System.Drawing.Point(11, 175)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(162, 30)
        Me.Label4.TabIndex = 3566
        Me.Label4.Text = "လက်ခံ Cash Account"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.Label5.Location = New System.Drawing.Point(92, 315)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(81, 30)
        Me.Label5.TabIndex = 3567
        Me.Label5.Text = "ငွေပမာဏ"
        '
        'txtTranAmount
        '
        Me.txtTranAmount.BackColor = System.Drawing.Color.White
        Me.txtTranAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtTranAmount.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTranAmount.Location = New System.Drawing.Point(176, 310)
        Me.txtTranAmount.Name = "txtTranAmount"
        Me.txtTranAmount.Size = New System.Drawing.Size(165, 40)
        Me.txtTranAmount.TabIndex = 3564
        Me.txtTranAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'UC_InternalTransferPaid
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 26.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.Controls.Add(Me.pnlContent)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.Name = "UC_InternalTransferPaid"
        Me.Size = New System.Drawing.Size(397, 590)
        Me.pnlContent.ResumeLayout(False)
        Me.pnlContent.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents pnlContent As Panel
    Friend WithEvents Label7 As Label
    Friend WithEvents txtRemark As TextBox
    Friend WithEvents cboToStore As ComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents txtToCAccount As ComboBox
    Friend WithEvents txtToAccount As ComboBox
    Friend WithEvents cboOAccount As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents txtTranAmount As TextBox
End Class
