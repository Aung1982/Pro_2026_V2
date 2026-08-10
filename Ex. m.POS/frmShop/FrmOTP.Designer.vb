<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmOTP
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmOTP))
        Me.txtOTP1 = New System.Windows.Forms.TextBox()
        Me.lblRegPhNo = New System.Windows.Forms.TextBox()
        Me.BackgroundWorker2 = New System.ComponentModel.BackgroundWorker()
        Me.lblreSend = New System.Windows.Forms.LinkLabel()
        Me.lblDisplay = New System.Windows.Forms.TextBox()
        Me.txtOTP2 = New System.Windows.Forms.TextBox()
        Me.txtOTP3 = New System.Windows.Forms.TextBox()
        Me.txtOTP4 = New System.Windows.Forms.TextBox()
        Me.txtOTP5 = New System.Windows.Forms.TextBox()
        Me.txtOTP6 = New System.Windows.Forms.TextBox()
        Me.btnVerify = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'txtOTP1
        '
        Me.txtOTP1.BackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.txtOTP1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtOTP1.Font = New System.Drawing.Font("Pyidaungsu", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOTP1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(107, Byte), Integer))
        Me.txtOTP1.Location = New System.Drawing.Point(211, 259)
        Me.txtOTP1.Name = "txtOTP1"
        Me.txtOTP1.Size = New System.Drawing.Size(40, 42)
        Me.txtOTP1.TabIndex = 3359
        Me.txtOTP1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'lblRegPhNo
        '
        Me.lblRegPhNo.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(107, Byte), Integer))
        Me.lblRegPhNo.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.lblRegPhNo.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRegPhNo.ForeColor = System.Drawing.Color.Blue
        Me.lblRegPhNo.Location = New System.Drawing.Point(459, 68)
        Me.lblRegPhNo.Name = "lblRegPhNo"
        Me.lblRegPhNo.ReadOnly = True
        Me.lblRegPhNo.Size = New System.Drawing.Size(150, 33)
        Me.lblRegPhNo.TabIndex = 3363
        Me.lblRegPhNo.Text = "+9591234567"
        Me.lblRegPhNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.lblRegPhNo.WordWrap = False
        '
        'BackgroundWorker2
        '
        Me.BackgroundWorker2.WorkerReportsProgress = True
        '
        'lblreSend
        '
        Me.lblreSend.BackColor = System.Drawing.Color.Transparent
        Me.lblreSend.LinkColor = System.Drawing.Color.White
        Me.lblreSend.Location = New System.Drawing.Point(219, 391)
        Me.lblreSend.Name = "lblreSend"
        Me.lblreSend.Size = New System.Drawing.Size(295, 21)
        Me.lblreSend.TabIndex = 3364
        Me.lblreSend.TabStop = True
        Me.lblreSend.Text = "60 s"
        '
        'lblDisplay
        '
        Me.lblDisplay.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(107, Byte), Integer))
        Me.lblDisplay.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.lblDisplay.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDisplay.ForeColor = System.Drawing.Color.Blue
        Me.lblDisplay.Location = New System.Drawing.Point(446, 68)
        Me.lblDisplay.Name = "lblDisplay"
        Me.lblDisplay.Size = New System.Drawing.Size(163, 33)
        Me.lblDisplay.TabIndex = 3365
        '
        'txtOTP2
        '
        Me.txtOTP2.BackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.txtOTP2.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtOTP2.Font = New System.Drawing.Font("Pyidaungsu", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOTP2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(107, Byte), Integer))
        Me.txtOTP2.Location = New System.Drawing.Point(273, 259)
        Me.txtOTP2.Name = "txtOTP2"
        Me.txtOTP2.Size = New System.Drawing.Size(35, 42)
        Me.txtOTP2.TabIndex = 3366
        Me.txtOTP2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtOTP3
        '
        Me.txtOTP3.BackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.txtOTP3.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtOTP3.Font = New System.Drawing.Font("Pyidaungsu", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOTP3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(107, Byte), Integer))
        Me.txtOTP3.Location = New System.Drawing.Point(333, 259)
        Me.txtOTP3.Name = "txtOTP3"
        Me.txtOTP3.Size = New System.Drawing.Size(35, 42)
        Me.txtOTP3.TabIndex = 3367
        Me.txtOTP3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtOTP4
        '
        Me.txtOTP4.BackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.txtOTP4.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtOTP4.Font = New System.Drawing.Font("Pyidaungsu", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOTP4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(107, Byte), Integer))
        Me.txtOTP4.Location = New System.Drawing.Point(392, 259)
        Me.txtOTP4.Name = "txtOTP4"
        Me.txtOTP4.Size = New System.Drawing.Size(35, 42)
        Me.txtOTP4.TabIndex = 3368
        Me.txtOTP4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtOTP5
        '
        Me.txtOTP5.BackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.txtOTP5.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtOTP5.Font = New System.Drawing.Font("Pyidaungsu", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOTP5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(107, Byte), Integer))
        Me.txtOTP5.Location = New System.Drawing.Point(451, 259)
        Me.txtOTP5.Name = "txtOTP5"
        Me.txtOTP5.Size = New System.Drawing.Size(35, 42)
        Me.txtOTP5.TabIndex = 3369
        Me.txtOTP5.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtOTP6
        '
        Me.txtOTP6.BackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.txtOTP6.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtOTP6.Font = New System.Drawing.Font("Pyidaungsu", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOTP6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(107, Byte), Integer))
        Me.txtOTP6.Location = New System.Drawing.Point(513, 259)
        Me.txtOTP6.Name = "txtOTP6"
        Me.txtOTP6.Size = New System.Drawing.Size(35, 42)
        Me.txtOTP6.TabIndex = 3370
        Me.txtOTP6.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'btnVerify
        '
        Me.btnVerify.BackColor = System.Drawing.Color.Transparent
        Me.btnVerify.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnVerify.Location = New System.Drawing.Point(213, 334)
        Me.btnVerify.Name = "btnVerify"
        Me.btnVerify.Size = New System.Drawing.Size(335, 39)
        Me.btnVerify.TabIndex = 3371
        '
        'FrmOTP
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources._1_NoDeleteOtp
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(760, 499)
        Me.Controls.Add(Me.btnVerify)
        Me.Controls.Add(Me.txtOTP6)
        Me.Controls.Add(Me.txtOTP5)
        Me.Controls.Add(Me.txtOTP4)
        Me.Controls.Add(Me.txtOTP3)
        Me.Controls.Add(Me.txtOTP2)
        Me.Controls.Add(Me.lblDisplay)
        Me.Controls.Add(Me.lblreSend)
        Me.Controls.Add(Me.lblRegPhNo)
        Me.Controls.Add(Me.txtOTP1)
        Me.DoubleBuffered = True
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmOTP"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "O T P"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtOTP1 As TextBox
    Friend WithEvents lblRegPhNo As TextBox
    Friend WithEvents BackgroundWorker2 As System.ComponentModel.BackgroundWorker
    Friend WithEvents lblreSend As LinkLabel
    Friend WithEvents lblDisplay As TextBox
    Friend WithEvents txtOTP2 As TextBox
    Friend WithEvents txtOTP3 As TextBox
    Friend WithEvents txtOTP4 As TextBox
    Friend WithEvents txtOTP5 As TextBox
    Friend WithEvents txtOTP6 As TextBox
    Friend WithEvents btnVerify As Label
End Class
