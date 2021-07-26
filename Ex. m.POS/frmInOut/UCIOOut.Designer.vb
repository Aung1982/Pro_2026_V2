<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UCIOOut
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
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.btnIn = New System.Windows.Forms.Button()
        Me.btnOut = New System.Windows.Forms.Button()
        Me.btnFix = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel1.BackColor = System.Drawing.Color.White
        Me.Panel1.Location = New System.Drawing.Point(847, 10)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(3, 100)
        Me.Panel1.TabIndex = 3257
        '
        'Panel4
        '
        Me.Panel4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel4.BackColor = System.Drawing.Color.White
        Me.Panel4.Location = New System.Drawing.Point(1129, 10)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(3, 100)
        Me.Panel4.TabIndex = 3253
        '
        'Panel3
        '
        Me.Panel3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel3.BackColor = System.Drawing.Color.White
        Me.Panel3.Location = New System.Drawing.Point(989, 10)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(3, 100)
        Me.Panel3.TabIndex = 3252
        '
        'btnIn
        '
        Me.btnIn.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnIn.BackColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.btnIn.BackgroundImage = Global.Ex.m.POS.My.Resources.Resources.oth_in
        Me.btnIn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.btnIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnIn.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.btnIn.Location = New System.Drawing.Point(851, 0)
        Me.btnIn.Name = "btnIn"
        Me.btnIn.Size = New System.Drawing.Size(135, 120)
        Me.btnIn.TabIndex = 3258
        Me.btnIn.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnIn.UseVisualStyleBackColor = False
        '
        'btnOut
        '
        Me.btnOut.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnOut.BackColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.btnOut.BackgroundImage = Global.Ex.m.POS.My.Resources.Resources.oth_out
        Me.btnOut.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.btnOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnOut.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.btnOut.Location = New System.Drawing.Point(993, 0)
        Me.btnOut.Name = "btnOut"
        Me.btnOut.Size = New System.Drawing.Size(135, 120)
        Me.btnOut.TabIndex = 3255
        Me.btnOut.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnOut.UseVisualStyleBackColor = False
        '
        'btnFix
        '
        Me.btnFix.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnFix.BackColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.btnFix.BackgroundImage = Global.Ex.m.POS.My.Resources.Resources.Fix
        Me.btnFix.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.btnFix.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnFix.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.btnFix.Location = New System.Drawing.Point(1133, 0)
        Me.btnFix.Name = "btnFix"
        Me.btnFix.Size = New System.Drawing.Size(135, 120)
        Me.btnFix.TabIndex = 3254
        Me.btnFix.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnFix.UseVisualStyleBackColor = False
        '
        'UCIOOut
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.Controls.Add(Me.btnIn)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.btnOut)
        Me.Controls.Add(Me.btnFix)
        Me.Controls.Add(Me.Panel4)
        Me.Controls.Add(Me.Panel3)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.Name = "UCIOOut"
        Me.Size = New System.Drawing.Size(1280, 120)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents btnIn As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents btnOut As Button
    Friend WithEvents btnFix As Button
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Panel3 As Panel
End Class
