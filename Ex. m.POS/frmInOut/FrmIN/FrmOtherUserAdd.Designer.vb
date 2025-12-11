<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmOtherUserAdd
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmOtherUserAdd))
        Me.Button4 = New System.Windows.Forms.Button()
        Me.txtOrgName = New System.Windows.Forms.TextBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.txtPayAmt = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtYaAmt = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.txtPhNo = New System.Windows.Forms.TextBox()
        Me.txtAddress = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.AID = New System.Windows.Forms.TextBox()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Button4
        '
        Me.Button4.BackColor = System.Drawing.Color.White
        Me.Button4.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.sale_credit_sale
        Me.Button4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button4.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.Button4.ForeColor = System.Drawing.Color.White
        Me.Button4.Location = New System.Drawing.Point(260, 255)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(99, 35)
        Me.Button4.TabIndex = 10
        Me.Button4.Text = "Ok"
        Me.Button4.UseVisualStyleBackColor = False
        '
        'txtOrgName
        '
        Me.txtOrgName.Location = New System.Drawing.Point(52, 283)
        Me.txtOrgName.Name = "txtOrgName"
        Me.txtOrgName.Size = New System.Drawing.Size(30, 28)
        Me.txtOrgName.TabIndex = 55
        Me.txtOrgName.Visible = False
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.txtPayAmt)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.txtYaAmt)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.txtName)
        Me.GroupBox1.Controls.Add(Me.txtPhNo)
        Me.GroupBox1.Controls.Add(Me.txtAddress)
        Me.GroupBox1.Controls.Add(Me.Label10)
        Me.GroupBox1.Controls.Add(Me.Label14)
        Me.GroupBox1.Controls.Add(Me.Label15)
        Me.GroupBox1.Location = New System.Drawing.Point(6, 4)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(353, 244)
        Me.GroupBox1.TabIndex = 54
        Me.GroupBox1.TabStop = False
        '
        'txtPayAmt
        '
        Me.txtPayAmt.BackColor = System.Drawing.Color.White
        Me.txtPayAmt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPayAmt.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.txtPayAmt.Location = New System.Drawing.Point(133, 204)
        Me.txtPayAmt.Name = "txtPayAmt"
        Me.txtPayAmt.Size = New System.Drawing.Size(215, 33)
        Me.txtPayAmt.TabIndex = 8
        Me.txtPayAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(5, 209)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(121, 26)
        Me.Label1.TabIndex = 41
        Me.Label1.Text = "စာရင်းဖွင့် ပေးရန်ရှိ"
        '
        'txtYaAmt
        '
        Me.txtYaAmt.BackColor = System.Drawing.Color.White
        Me.txtYaAmt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtYaAmt.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.txtYaAmt.Location = New System.Drawing.Point(133, 168)
        Me.txtYaAmt.Name = "txtYaAmt"
        Me.txtYaAmt.Size = New System.Drawing.Size(215, 33)
        Me.txtYaAmt.TabIndex = 5
        Me.txtYaAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(5, 173)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(108, 26)
        Me.Label2.TabIndex = 43
        Me.Label2.Text = "စာရင်းဖွင့် ရရန်ရှိ"
        '
        'txtName
        '
        Me.txtName.BackColor = System.Drawing.Color.White
        Me.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtName.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.txtName.Location = New System.Drawing.Point(133, 15)
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(215, 33)
        Me.txtName.TabIndex = 1
        '
        'txtPhNo
        '
        Me.txtPhNo.BackColor = System.Drawing.Color.White
        Me.txtPhNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPhNo.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.txtPhNo.Location = New System.Drawing.Point(133, 50)
        Me.txtPhNo.Name = "txtPhNo"
        Me.txtPhNo.Size = New System.Drawing.Size(215, 33)
        Me.txtPhNo.TabIndex = 2
        '
        'txtAddress
        '
        Me.txtAddress.BackColor = System.Drawing.Color.White
        Me.txtAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAddress.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.txtAddress.Location = New System.Drawing.Point(133, 85)
        Me.txtAddress.Multiline = True
        Me.txtAddress.Name = "txtAddress"
        Me.txtAddress.Size = New System.Drawing.Size(215, 80)
        Me.txtAddress.TabIndex = 3
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label10.Location = New System.Drawing.Point(5, 20)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(50, 26)
        Me.Label10.TabIndex = 34
        Me.Label10.Text = "အမည်"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label14.Location = New System.Drawing.Point(5, 56)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(71, 26)
        Me.Label14.TabIndex = 37
        Me.Label14.Text = "ဖုန်းနံပါတ်"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label15.Location = New System.Drawing.Point(5, 91)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(53, 26)
        Me.Label15.TabIndex = 39
        Me.Label15.Text = "လိပ်စာ"
        '
        'AID
        '
        Me.AID.Location = New System.Drawing.Point(16, 279)
        Me.AID.Name = "AID"
        Me.AID.Size = New System.Drawing.Size(30, 28)
        Me.AID.TabIndex = 53
        Me.AID.Visible = False
        '
        'FrmOtherUserAdd
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(364, 296)
        Me.Controls.Add(Me.Button4)
        Me.Controls.Add(Me.txtOrgName)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.AID)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmOtherUserAdd"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Add New Other"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Button4 As Button
    Friend WithEvents txtOrgName As TextBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents txtName As TextBox
    Friend WithEvents txtPhNo As TextBox
    Friend WithEvents txtAddress As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents AID As TextBox
    Friend WithEvents txtYaAmt As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtPayAmt As TextBox
    Friend WithEvents Label1 As Label
End Class
