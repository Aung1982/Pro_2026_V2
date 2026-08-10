<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmSplesh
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmSplesh))
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.lblNet = New System.Windows.Forms.Label()
        Me.NICComboBox = New System.Windows.Forms.ComboBox()
        Me.BandwidthUpdateTimer = New System.Windows.Forms.Timer(Me.components)
        Me.lblsf_version = New System.Windows.Forms.Label()
        Me.CustomProgressBar1 = New Ex.m.POS_PRO.CustomProgressBar()
        Me.lblLoading = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'BackgroundWorker1
        '
        Me.BackgroundWorker1.WorkerReportsProgress = True
        '
        'lblStatus
        '
        Me.lblStatus.BackColor = System.Drawing.Color.Transparent
        Me.lblStatus.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStatus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(146, Byte), Integer), CType(CType(181, Byte), Integer), CType(CType(189, Byte), Integer))
        Me.lblStatus.Location = New System.Drawing.Point(138, 371)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(349, 26)
        Me.lblStatus.TabIndex = 3178
        Me.lblStatus.Text = "Initiali"
        Me.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblNet
        '
        Me.lblNet.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblNet.Location = New System.Drawing.Point(44, 352)
        Me.lblNet.Name = "lblNet"
        Me.lblNet.Size = New System.Drawing.Size(10, 26)
        Me.lblNet.TabIndex = 3180
        Me.lblNet.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblNet.Visible = False
        '
        'NICComboBox
        '
        Me.NICComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.NICComboBox.FormattingEnabled = True
        Me.NICComboBox.Location = New System.Drawing.Point(44, 328)
        Me.NICComboBox.Name = "NICComboBox"
        Me.NICComboBox.Size = New System.Drawing.Size(10, 21)
        Me.NICComboBox.TabIndex = 3181
        Me.NICComboBox.Visible = False
        '
        'BandwidthUpdateTimer
        '
        Me.BandwidthUpdateTimer.Enabled = True
        Me.BandwidthUpdateTimer.Interval = 1000
        '
        'lblsf_version
        '
        Me.lblsf_version.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblsf_version.AutoSize = True
        Me.lblsf_version.Font = New System.Drawing.Font("Pyidaungsu", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblsf_version.ForeColor = System.Drawing.Color.Gray
        Me.lblsf_version.Location = New System.Drawing.Point(959, 575)
        Me.lblsf_version.Name = "lblsf_version"
        Me.lblsf_version.Size = New System.Drawing.Size(29, 16)
        Me.lblsf_version.TabIndex = 3404
        Me.lblsf_version.Text = "2.0.0.1"
        '
        'CustomProgressBar1
        '
        Me.CustomProgressBar1.CornerRadius = 8
        Me.CustomProgressBar1.Location = New System.Drawing.Point(134, 403)
        Me.CustomProgressBar1.Maximum = 100
        Me.CustomProgressBar1.Name = "CustomProgressBar1"
        Me.CustomProgressBar1.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.CustomProgressBar1.Size = New System.Drawing.Size(485, 10)
        Me.CustomProgressBar1.TabIndex = 3410
        Me.CustomProgressBar1.Text = "CustomProgressBar1"
        Me.CustomProgressBar1.TrackColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.CustomProgressBar1.Value = 0
        '
        'lblLoading
        '
        Me.lblLoading.BackColor = System.Drawing.Color.Transparent
        Me.lblLoading.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLoading.ForeColor = System.Drawing.Color.White
        Me.lblLoading.Location = New System.Drawing.Point(446, 371)
        Me.lblLoading.Name = "lblLoading"
        Me.lblLoading.Size = New System.Drawing.Size(178, 26)
        Me.lblLoading.TabIndex = 3411
        Me.lblLoading.Text = "loading 0%"
        Me.lblLoading.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'FrmSplesh
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources._3_No_Delete
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(760, 499)
        Me.Controls.Add(Me.lblLoading)
        Me.Controls.Add(Me.CustomProgressBar1)
        Me.Controls.Add(Me.lblsf_version)
        Me.Controls.Add(Me.NICComboBox)
        Me.Controls.Add(Me.lblNet)
        Me.Controls.Add(Me.lblStatus)
        Me.DoubleBuffered = True
        Me.ForeColor = System.Drawing.Color.Transparent
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmSplesh"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FrmSplesh"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents lblStatus As Label
    Friend WithEvents lblNet As Label
    Friend WithEvents NICComboBox As ComboBox
    Friend WithEvents BandwidthUpdateTimer As Timer
    Friend WithEvents lblsf_version As Label
    Friend WithEvents CustomProgressBar1 As CustomProgressBar
    Friend WithEvents lblLoading As Label
End Class
