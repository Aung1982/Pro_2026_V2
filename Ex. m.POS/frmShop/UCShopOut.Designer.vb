<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UCShopOut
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
        Me.lblChatExc = New System.Windows.Forms.Label()
        Me.lblChatweb = New System.Windows.Forms.Label()
        Me.lblInfo = New System.Windows.Forms.Label()
        Me.picInfo = New System.Windows.Forms.PictureBox()
        CType(Me.picInfo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblChatExc
        '
        Me.lblChatExc.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblChatExc.AutoSize = True
        Me.lblChatExc.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblChatExc.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblChatExc.ForeColor = System.Drawing.Color.White
        Me.lblChatExc.Location = New System.Drawing.Point(1152, 87)
        Me.lblChatExc.Name = "lblChatExc"
        Me.lblChatExc.Size = New System.Drawing.Size(105, 22)
        Me.lblChatExc.TabIndex = 3254
        Me.lblChatExc.Text = "To Excellent Chat"
        Me.lblChatExc.Visible = False
        '
        'lblChatweb
        '
        Me.lblChatweb.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblChatweb.AutoSize = True
        Me.lblChatweb.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblChatweb.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblChatweb.ForeColor = System.Drawing.Color.White
        Me.lblChatweb.Location = New System.Drawing.Point(1013, 87)
        Me.lblChatweb.Name = "lblChatweb"
        Me.lblChatweb.Size = New System.Drawing.Size(95, 22)
        Me.lblChatweb.TabIndex = 3252
        Me.lblChatweb.Text = "From Web Chat"
        Me.lblChatweb.Visible = False
        '
        'lblInfo
        '
        Me.lblInfo.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lblInfo.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblInfo.ForeColor = System.Drawing.Color.Yellow
        Me.lblInfo.Location = New System.Drawing.Point(354, 83)
        Me.lblInfo.Name = "lblInfo"
        Me.lblInfo.Size = New System.Drawing.Size(10, 22)
        Me.lblInfo.TabIndex = 3371
        Me.lblInfo.Text = "123"
        Me.lblInfo.Visible = False
        '
        'picInfo
        '
        Me.picInfo.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.picInfo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.picInfo.Cursor = System.Windows.Forms.Cursors.Hand
        Me.picInfo.Location = New System.Drawing.Point(8, 5)
        Me.picInfo.Name = "picInfo"
        Me.picInfo.Size = New System.Drawing.Size(1267, 102)
        Me.picInfo.TabIndex = 3373
        Me.picInfo.TabStop = False
        '
        'UCShopOut
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.Controls.Add(Me.picInfo)
        Me.Controls.Add(Me.lblChatExc)
        Me.Controls.Add(Me.lblChatweb)
        Me.Controls.Add(Me.lblInfo)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.Name = "UCShopOut"
        Me.Size = New System.Drawing.Size(1280, 113)
        CType(Me.picInfo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblChatExc As Label
    Friend WithEvents lblChatweb As Label
    Friend WithEvents lblInfo As Label
    Friend WithEvents picInfo As PictureBox
End Class
