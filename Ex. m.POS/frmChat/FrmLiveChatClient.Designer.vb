<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmLiveChatClient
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmLiveChatClient))
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.txtSendMsg = New System.Windows.Forms.RichTextBox()
        Me.lblAllMsg = New System.Windows.Forms.LinkLabel()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.txtMsg = New System.Windows.Forms.RichTextBox()
        Me.txtGrpName = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtChatTo = New System.Windows.Forms.TextBox()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.Button4 = New System.Windows.Forms.Button()
        Me.txtUName = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'lblStatus
        '
        Me.lblStatus.AutoSize = True
        Me.lblStatus.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStatus.ForeColor = System.Drawing.Color.Green
        Me.lblStatus.Location = New System.Drawing.Point(494, 8)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(0, 22)
        Me.lblStatus.TabIndex = 3446
        '
        'txtSendMsg
        '
        Me.txtSendMsg.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSendMsg.Location = New System.Drawing.Point(6, 641)
        Me.txtSendMsg.Name = "txtSendMsg"
        Me.txtSendMsg.Size = New System.Drawing.Size(601, 63)
        Me.txtSendMsg.TabIndex = 3445
        Me.txtSendMsg.Text = ""
        '
        'lblAllMsg
        '
        Me.lblAllMsg.AutoSize = True
        Me.lblAllMsg.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAllMsg.LinkColor = System.Drawing.Color.Gray
        Me.lblAllMsg.Location = New System.Drawing.Point(361, 8)
        Me.lblAllMsg.Name = "lblAllMsg"
        Me.lblAllMsg.Size = New System.Drawing.Size(123, 22)
        Me.lblAllMsg.TabIndex = 3443
        Me.lblAllMsg.TabStop = True
        Me.lblAllMsg.Text = "Show all message....."
        '
        'Button2
        '
        Me.Button2.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button2.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button2.ForeColor = System.Drawing.Color.White
        Me.Button2.Location = New System.Drawing.Point(686, 6)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(96, 36)
        Me.Button2.TabIndex = 3441
        Me.Button2.Text = "join chat"
        Me.Button2.UseVisualStyleBackColor = False
        '
        'txtMsg
        '
        Me.txtMsg.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.txtMsg.Location = New System.Drawing.Point(6, 39)
        Me.txtMsg.Name = "txtMsg"
        Me.txtMsg.Size = New System.Drawing.Size(672, 596)
        Me.txtMsg.TabIndex = 3442
        Me.txtMsg.Text = ""
        '
        'txtGrpName
        '
        Me.txtGrpName.Enabled = False
        Me.txtGrpName.Location = New System.Drawing.Point(256, 5)
        Me.txtGrpName.Name = "txtGrpName"
        Me.txtGrpName.Size = New System.Drawing.Size(99, 28)
        Me.txtGrpName.TabIndex = 3439
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(6, 6)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(86, 27)
        Me.Label1.TabIndex = 3438
        Me.Label1.Text = "User Name"
        '
        'txtChatTo
        '
        Me.txtChatTo.Location = New System.Drawing.Point(692, 34)
        Me.txtChatTo.Name = "txtChatTo"
        Me.txtChatTo.Size = New System.Drawing.Size(79, 28)
        Me.txtChatTo.TabIndex = 3444
        Me.txtChatTo.Visible = False
        '
        'Timer1
        '
        Me.Timer1.Interval = 5000
        '
        'Button4
        '
        Me.Button4.BackColor = System.Drawing.SystemColors.Control
        Me.Button4.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.m_enter
        Me.Button4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button4.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button4.ForeColor = System.Drawing.SystemColors.Control
        Me.Button4.Location = New System.Drawing.Point(613, 641)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(65, 63)
        Me.Button4.TabIndex = 3440
        Me.Button4.UseVisualStyleBackColor = False
        '
        'txtUName
        '
        Me.txtUName.Enabled = False
        Me.txtUName.Location = New System.Drawing.Point(93, 5)
        Me.txtUName.Name = "txtUName"
        Me.txtUName.Size = New System.Drawing.Size(101, 28)
        Me.txtUName.TabIndex = 3448
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(200, 6)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(55, 27)
        Me.Label2.TabIndex = 3447
        Me.Label2.Text = "Group"
        '
        'FrmLiveChatClient
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(688, 709)
        Me.Controls.Add(Me.lblStatus)
        Me.Controls.Add(Me.txtSendMsg)
        Me.Controls.Add(Me.lblAllMsg)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.txtMsg)
        Me.Controls.Add(Me.txtGrpName)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtChatTo)
        Me.Controls.Add(Me.Button4)
        Me.Controls.Add(Me.txtUName)
        Me.Controls.Add(Me.Label2)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.Name = "FrmLiveChatClient"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.Text = "Live Chat - Client"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblStatus As Label
    Friend WithEvents txtSendMsg As RichTextBox
    Friend WithEvents lblAllMsg As LinkLabel
    Friend WithEvents Button2 As Button
    Friend WithEvents txtMsg As RichTextBox
    Friend WithEvents txtGrpName As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents txtChatTo As TextBox
    Friend WithEvents Timer1 As Timer
    Friend WithEvents Button4 As Button
    Friend WithEvents txtUName As TextBox
    Friend WithEvents Label2 As Label
End Class
