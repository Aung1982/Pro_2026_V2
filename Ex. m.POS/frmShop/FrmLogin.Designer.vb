<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmLogin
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmLogin))
        Me.txtUName = New System.Windows.Forms.TextBox()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.txtPwd = New System.Windows.Forms.TextBox()
        Me.lblFocus = New System.Windows.Forms.Label()
        Me.chkPwdSav = New System.Windows.Forms.CheckBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.PictureBox6 = New System.Windows.Forms.PictureBox()
        Me.lblClickHide = New System.Windows.Forms.Label()
        Me.btnDoLogin = New System.Windows.Forms.Label()
        CType(Me.PictureBox6, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtUName
        '
        Me.txtUName.BorderStyle = System.Windows.Forms.BorderStyle.None
        resources.ApplyResources(Me.txtUName, "txtUName")
        Me.txtUName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.txtUName.Name = "txtUName"
        '
        'Button2
        '
        Me.Button2.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        resources.ApplyResources(Me.Button2, "Button2")
        Me.Button2.ForeColor = System.Drawing.Color.White
        Me.Button2.Name = "Button2"
        Me.Button2.UseVisualStyleBackColor = False
        '
        'txtPwd
        '
        Me.txtPwd.BorderStyle = System.Windows.Forms.BorderStyle.None
        resources.ApplyResources(Me.txtPwd, "txtPwd")
        Me.txtPwd.ForeColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.txtPwd.Name = "txtPwd"
        '
        'lblFocus
        '
        resources.ApplyResources(Me.lblFocus, "lblFocus")
        Me.lblFocus.Name = "lblFocus"
        '
        'chkPwdSav
        '
        resources.ApplyResources(Me.chkPwdSav, "chkPwdSav")
        Me.chkPwdSav.BackColor = System.Drawing.Color.Transparent
        Me.chkPwdSav.Cursor = System.Windows.Forms.Cursors.Hand
        Me.chkPwdSav.ForeColor = System.Drawing.Color.White
        Me.chkPwdSav.Name = "chkPwdSav"
        Me.chkPwdSav.UseVisualStyleBackColor = False
        '
        'Label1
        '
        resources.ApplyResources(Me.Label1, "Label1")
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Name = "Label1"
        '
        'PictureBox6
        '
        Me.PictureBox6.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(107, Byte), Integer))
        Me.PictureBox6.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.close_btn
        resources.ApplyResources(Me.PictureBox6, "PictureBox6")
        Me.PictureBox6.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PictureBox6.Name = "PictureBox6"
        Me.PictureBox6.TabStop = False
        '
        'lblClickHide
        '
        Me.lblClickHide.BackColor = System.Drawing.Color.Transparent
        Me.lblClickHide.Cursor = System.Windows.Forms.Cursors.Hand
        resources.ApplyResources(Me.lblClickHide, "lblClickHide")
        Me.lblClickHide.Name = "lblClickHide"
        '
        'btnDoLogin
        '
        Me.btnDoLogin.BackColor = System.Drawing.Color.Transparent
        Me.btnDoLogin.Cursor = System.Windows.Forms.Cursors.Hand
        resources.ApplyResources(Me.btnDoLogin, "btnDoLogin")
        Me.btnDoLogin.Name = "btnDoLogin"
        '
        'FrmLogin
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources._1_NoDeleteLogin
        Me.Controls.Add(Me.btnDoLogin)
        Me.Controls.Add(Me.lblClickHide)
        Me.Controls.Add(Me.PictureBox6)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.chkPwdSav)
        Me.Controls.Add(Me.lblFocus)
        Me.Controls.Add(Me.txtUName)
        Me.Controls.Add(Me.txtPwd)
        Me.Controls.Add(Me.Button2)
        Me.DoubleBuffered = True
        Me.ForeColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmLogin"
        Me.ShowIcon = False
        CType(Me.PictureBox6, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents txtUName As TextBox
    Friend WithEvents Button2 As Button
    Friend WithEvents txtPwd As TextBox
    Friend WithEvents lblFocus As Label
    Friend WithEvents chkPwdSav As CheckBox
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox6 As PictureBox
    Friend WithEvents lblClickHide As Label
    Friend WithEvents btnDoLogin As Label
End Class
