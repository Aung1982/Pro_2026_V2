<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmAddDeli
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmAddDeli))
        Me.Button4 = New System.Windows.Forms.Button()
        Me.txtTown = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.txtPhNo = New System.Windows.Forms.TextBox()
        Me.txtAddress = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.txtOrgName = New System.Windows.Forms.TextBox()
        Me.AID = New System.Windows.Forms.TextBox()
        Me.txtYaAmt = New System.Windows.Forms.TextBox()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'Button4
        '
        Me.Button4.BackColor = System.Drawing.Color.White
        Me.Button4.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.sale_credit_sale
        Me.Button4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button4.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button4.ForeColor = System.Drawing.Color.White
        Me.Button4.Location = New System.Drawing.Point(191, 195)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(134, 35)
        Me.Button4.TabIndex = 5
        Me.Button4.Text = "Ok"
        Me.Button4.UseVisualStyleBackColor = False
        '
        'txtTown
        '
        Me.txtTown.BackColor = System.Drawing.Color.White
        Me.txtTown.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtTown.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTown.Location = New System.Drawing.Point(80, 158)
        Me.txtTown.Name = "txtTown"
        Me.txtTown.Size = New System.Drawing.Size(245, 33)
        Me.txtTown.TabIndex = 4
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(3, 164)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(30, 26)
        Me.Label2.TabIndex = 50
        Me.Label2.Text = "မြို့"
        '
        'txtName
        '
        Me.txtName.BackColor = System.Drawing.Color.White
        Me.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtName.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtName.Location = New System.Drawing.Point(80, 3)
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(245, 33)
        Me.txtName.TabIndex = 1
        '
        'txtPhNo
        '
        Me.txtPhNo.BackColor = System.Drawing.Color.White
        Me.txtPhNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPhNo.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPhNo.Location = New System.Drawing.Point(80, 39)
        Me.txtPhNo.Name = "txtPhNo"
        Me.txtPhNo.Size = New System.Drawing.Size(245, 33)
        Me.txtPhNo.TabIndex = 2
        '
        'txtAddress
        '
        Me.txtAddress.BackColor = System.Drawing.Color.White
        Me.txtAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAddress.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAddress.Location = New System.Drawing.Point(80, 75)
        Me.txtAddress.Multiline = True
        Me.txtAddress.Name = "txtAddress"
        Me.txtAddress.Size = New System.Drawing.Size(245, 80)
        Me.txtAddress.TabIndex = 3
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label10.Location = New System.Drawing.Point(4, 8)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(50, 26)
        Me.Label10.TabIndex = 34
        Me.Label10.Text = "အမည်"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label14.Location = New System.Drawing.Point(4, 45)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(71, 26)
        Me.Label14.TabIndex = 37
        Me.Label14.Text = "ဖုန်းနံပါတ်"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label15.Location = New System.Drawing.Point(4, 81)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(53, 26)
        Me.Label15.TabIndex = 39
        Me.Label15.Text = "လိပ်စာ"
        '
        'txtOrgName
        '
        Me.txtOrgName.BackColor = System.Drawing.Color.White
        Me.txtOrgName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtOrgName.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOrgName.Location = New System.Drawing.Point(66, 224)
        Me.txtOrgName.Name = "txtOrgName"
        Me.txtOrgName.Size = New System.Drawing.Size(18, 33)
        Me.txtOrgName.TabIndex = 56
        Me.txtOrgName.Visible = False
        '
        'AID
        '
        Me.AID.BackColor = System.Drawing.Color.White
        Me.AID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.AID.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.AID.Location = New System.Drawing.Point(20, 197)
        Me.AID.Name = "AID"
        Me.AID.Size = New System.Drawing.Size(13, 33)
        Me.AID.TabIndex = 57
        Me.AID.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.AID.Visible = False
        '
        'txtYaAmt
        '
        Me.txtYaAmt.BackColor = System.Drawing.Color.White
        Me.txtYaAmt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtYaAmt.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtYaAmt.Location = New System.Drawing.Point(533, 270)
        Me.txtYaAmt.Name = "txtYaAmt"
        Me.txtYaAmt.Size = New System.Drawing.Size(230, 33)
        Me.txtYaAmt.TabIndex = 53
        Me.txtYaAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtYaAmt.Visible = False
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label16.Location = New System.Drawing.Point(403, 272)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(100, 26)
        Me.Label16.TabIndex = 54
        Me.Label16.Text = "ယခင်ရရန်ကျန်"
        Me.Label16.Visible = False
        '
        'FrmAddDeli
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(328, 233)
        Me.Controls.Add(Me.txtTown)
        Me.Controls.Add(Me.Button4)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txtName)
        Me.Controls.Add(Me.txtOrgName)
        Me.Controls.Add(Me.txtPhNo)
        Me.Controls.Add(Me.AID)
        Me.Controls.Add(Me.txtAddress)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.txtYaAmt)
        Me.Controls.Add(Me.Label14)
        Me.Controls.Add(Me.Label16)
        Me.Controls.Add(Me.Label15)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmAddDeli"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Deli"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Button4 As Button
    Friend WithEvents txtTown As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtName As TextBox
    Friend WithEvents txtPhNo As TextBox
    Friend WithEvents txtAddress As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents txtOrgName As TextBox
    Friend WithEvents AID As TextBox
    Friend WithEvents txtYaAmt As TextBox
    Friend WithEvents Label16 As Label
End Class
