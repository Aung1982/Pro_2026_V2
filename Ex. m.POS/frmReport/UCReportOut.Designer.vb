<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UCReportOut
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
        Me.lblSale = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.imgPOS = New System.Windows.Forms.PictureBox()
        Me.imgAccount = New System.Windows.Forms.PictureBox()
        Me.btnOption = New System.Windows.Forms.PictureBox()
        CType(Me.imgPOS, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgAccount, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnOption, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblSale
        '
        Me.lblSale.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblSale.AutoSize = True
        Me.lblSale.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblSale.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSale.ForeColor = System.Drawing.Color.White
        Me.lblSale.Location = New System.Drawing.Point(1074, 14)
        Me.lblSale.Name = "lblSale"
        Me.lblSale.Size = New System.Drawing.Size(68, 26)
        Me.lblSale.TabIndex = 3325
        Me.lblSale.Text = "ငွေစာရင်း"
        Me.lblSale.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label1
        '
        Me.Label1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label1.AutoSize = True
        Me.Label1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Label1.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(1190, 15)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(39, 26)
        Me.Label1.TabIndex = 3328
        Me.Label1.Text = "POS"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'imgPOS
        '
        Me.imgPOS.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.imgPOS.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.sale_select2
        Me.imgPOS.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.imgPOS.Location = New System.Drawing.Point(1173, 43)
        Me.imgPOS.Name = "imgPOS"
        Me.imgPOS.Size = New System.Drawing.Size(75, 11)
        Me.imgPOS.TabIndex = 3329
        Me.imgPOS.TabStop = False
        '
        'imgAccount
        '
        Me.imgAccount.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.imgAccount.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.sale_select2
        Me.imgAccount.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.imgAccount.Location = New System.Drawing.Point(1070, 43)
        Me.imgAccount.Name = "imgAccount"
        Me.imgAccount.Size = New System.Drawing.Size(75, 11)
        Me.imgAccount.TabIndex = 3327
        Me.imgAccount.TabStop = False
        '
        'btnOption
        '
        Me.btnOption.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.enter_img
        Me.btnOption.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnOption.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnOption.Location = New System.Drawing.Point(193, 10)
        Me.btnOption.Name = "btnOption"
        Me.btnOption.Size = New System.Drawing.Size(45, 45)
        Me.btnOption.TabIndex = 3326
        Me.btnOption.TabStop = False
        '
        'UCReportOut
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Controls.Add(Me.imgPOS)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.imgAccount)
        Me.Controls.Add(Me.btnOption)
        Me.Controls.Add(Me.lblSale)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.Name = "UCReportOut"
        Me.Size = New System.Drawing.Size(1280, 65)
        CType(Me.imgPOS, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgAccount, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnOption, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents imgAccount As PictureBox
    Friend WithEvents btnOption As PictureBox
    Friend WithEvents lblSale As Label
    Friend WithEvents imgPOS As PictureBox
    Friend WithEvents Label1 As Label
End Class
