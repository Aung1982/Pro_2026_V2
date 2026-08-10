<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmRegOTP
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmRegOTP))
        Me.txtRegPhNo = New System.Windows.Forms.TextBox()
        Me.RadioButton2 = New System.Windows.Forms.RadioButton()
        Me.chkMail = New System.Windows.Forms.RadioButton()
        Me.txtEmail = New System.Windows.Forms.TextBox()
        Me.btnSend = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'txtRegPhNo
        '
        Me.txtRegPhNo.BackColor = System.Drawing.Color.White
        Me.txtRegPhNo.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtRegPhNo.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRegPhNo.Location = New System.Drawing.Point(179, 226)
        Me.txtRegPhNo.Name = "txtRegPhNo"
        Me.txtRegPhNo.Size = New System.Drawing.Size(437, 33)
        Me.txtRegPhNo.TabIndex = 3208
        '
        'RadioButton2
        '
        Me.RadioButton2.AutoSize = True
        Me.RadioButton2.BackColor = System.Drawing.Color.Transparent
        Me.RadioButton2.Checked = True
        Me.RadioButton2.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.RadioButton2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.RadioButton2.Location = New System.Drawing.Point(128, 177)
        Me.RadioButton2.Name = "RadioButton2"
        Me.RadioButton2.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.RadioButton2.Size = New System.Drawing.Size(174, 30)
        Me.RadioButton2.TabIndex = 3220
        Me.RadioButton2.TabStop = True
        Me.RadioButton2.Text = "                                    "
        Me.RadioButton2.UseVisualStyleBackColor = False
        '
        'chkMail
        '
        Me.chkMail.AutoSize = True
        Me.chkMail.BackColor = System.Drawing.Color.Transparent
        Me.chkMail.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.chkMail.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.chkMail.Location = New System.Drawing.Point(128, 330)
        Me.chkMail.Name = "chkMail"
        Me.chkMail.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.chkMail.Size = New System.Drawing.Size(194, 30)
        Me.chkMail.TabIndex = 3219
        Me.chkMail.Text = "                                         "
        Me.chkMail.UseVisualStyleBackColor = False
        '
        'txtEmail
        '
        Me.txtEmail.BackColor = System.Drawing.Color.White
        Me.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtEmail.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtEmail.Location = New System.Drawing.Point(179, 381)
        Me.txtEmail.Name = "txtEmail"
        Me.txtEmail.Size = New System.Drawing.Size(437, 33)
        Me.txtEmail.TabIndex = 3216
        '
        'btnSend
        '
        Me.btnSend.BackColor = System.Drawing.Color.Transparent
        Me.btnSend.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSend.Location = New System.Drawing.Point(248, 499)
        Me.btnSend.Name = "btnSend"
        Me.btnSend.Size = New System.Drawing.Size(263, 53)
        Me.btnSend.TabIndex = 3221
        '
        'FrmRegOTP
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 19.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources._1_NoDeleteSendOtp1
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(760, 604)
        Me.Controls.Add(Me.btnSend)
        Me.Controls.Add(Me.txtEmail)
        Me.Controls.Add(Me.chkMail)
        Me.Controls.Add(Me.RadioButton2)
        Me.Controls.Add(Me.txtRegPhNo)
        Me.DoubleBuffered = True
        Me.Font = New System.Drawing.Font("Pyidaungsu", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.Color.White
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmRegOTP"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "PHONE NO."
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents txtRegPhNo As TextBox
    Friend WithEvents RadioButton2 As RadioButton
    Friend WithEvents chkMail As RadioButton
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents btnSend As Label
End Class
