<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmPuchaseExpiredDate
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmPuchaseExpiredDate))
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.txtExpYear = New System.Windows.Forms.TextBox()
        Me.txtExpDay = New System.Windows.Forms.TextBox()
        Me.txtExpMonth = New System.Windows.Forms.TextBox()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.White
        Me.Panel1.Controls.Add(Me.txtExpYear)
        Me.Panel1.Controls.Add(Me.txtExpDay)
        Me.Panel1.Controls.Add(Me.txtExpMonth)
        Me.Panel1.Location = New System.Drawing.Point(-1, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(336, 123)
        Me.Panel1.TabIndex = 3579
        '
        'txtExpYear
        '
        Me.txtExpYear.BackColor = System.Drawing.Color.White
        Me.txtExpYear.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtExpYear.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtExpYear.ForeColor = System.Drawing.Color.Silver
        Me.txtExpYear.Location = New System.Drawing.Point(181, 42)
        Me.txtExpYear.Name = "txtExpYear"
        Me.txtExpYear.Size = New System.Drawing.Size(96, 40)
        Me.txtExpYear.TabIndex = 10
        Me.txtExpYear.Text = "နှစ်"
        Me.txtExpYear.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtExpDay
        '
        Me.txtExpDay.BackColor = System.Drawing.Color.White
        Me.txtExpDay.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtExpDay.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtExpDay.ForeColor = System.Drawing.Color.Silver
        Me.txtExpDay.Location = New System.Drawing.Point(54, 42)
        Me.txtExpDay.Name = "txtExpDay"
        Me.txtExpDay.Size = New System.Drawing.Size(60, 40)
        Me.txtExpDay.TabIndex = 8
        Me.txtExpDay.Text = "ရက်"
        Me.txtExpDay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtExpMonth
        '
        Me.txtExpMonth.BackColor = System.Drawing.Color.White
        Me.txtExpMonth.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtExpMonth.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtExpMonth.ForeColor = System.Drawing.Color.Silver
        Me.txtExpMonth.Location = New System.Drawing.Point(118, 42)
        Me.txtExpMonth.Name = "txtExpMonth"
        Me.txtExpMonth.Size = New System.Drawing.Size(60, 40)
        Me.txtExpMonth.TabIndex = 9
        Me.txtExpMonth.Text = "လ"
        Me.txtExpMonth.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Button4
        '
        Me.Button4.BackColor = System.Drawing.Color.Transparent
        Me.Button4.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.btn_7_2026
        Me.Button4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button4.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.Button4.Location = New System.Drawing.Point(119, 128)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(105, 40)
        Me.Button4.TabIndex = 3578
        Me.Button4.Text = "OK"
        Me.Button4.UseVisualStyleBackColor = False
        '
        'FrmPuchaseExpiredDate
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 26.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(334, 171)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Button4)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmPuchaseExpiredDate"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = " Expire Date"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Button4 As Button
    Friend WithEvents txtExpYear As TextBox
    Friend WithEvents txtExpDay As TextBox
    Friend WithEvents txtExpMonth As TextBox
End Class
