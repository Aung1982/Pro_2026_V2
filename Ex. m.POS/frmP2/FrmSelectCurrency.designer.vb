<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmSelectCurrency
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmSelectCurrency))
        Me.RadLocal = New System.Windows.Forms.RadioButton()
        Me.RadForegin = New System.Windows.Forms.RadioButton()
        Me.uiBtnAdd = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'RadLocal
        '
        Me.RadLocal.AutoSize = True
        Me.RadLocal.Checked = True
        Me.RadLocal.Font = New System.Drawing.Font("Pyidaungsu", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RadLocal.ForeColor = System.Drawing.Color.Blue
        Me.RadLocal.Location = New System.Drawing.Point(32, 27)
        Me.RadLocal.Name = "RadLocal"
        Me.RadLocal.Size = New System.Drawing.Size(196, 50)
        Me.RadLocal.TabIndex = 0
        Me.RadLocal.TabStop = True
        Me.RadLocal.Text = "MMK (Local)"
        '
        'RadForegin
        '
        Me.RadForegin.AutoSize = True
        Me.RadForegin.Font = New System.Drawing.Font("Pyidaungsu", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RadForegin.ForeColor = System.Drawing.Color.Black
        Me.RadForegin.Location = New System.Drawing.Point(257, 27)
        Me.RadForegin.Name = "RadForegin"
        Me.RadForegin.Size = New System.Drawing.Size(196, 50)
        Me.RadForegin.TabIndex = 1
        Me.RadForegin.Text = "MMK (Local)"
        '
        'uiBtnAdd
        '
        Me.uiBtnAdd.BackColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.uiBtnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.uiBtnAdd.ForeColor = System.Drawing.Color.White
        Me.uiBtnAdd.Location = New System.Drawing.Point(292, 84)
        Me.uiBtnAdd.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.uiBtnAdd.Name = "uiBtnAdd"
        Me.uiBtnAdd.Size = New System.Drawing.Size(148, 46)
        Me.uiBtnAdd.TabIndex = 3166
        Me.uiBtnAdd.Text = "SELECT"
        Me.uiBtnAdd.UseVisualStyleBackColor = False
        '
        'FrmSelectCurrency
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(11.0!, 33.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(460, 142)
        Me.Controls.Add(Me.uiBtnAdd)
        Me.Controls.Add(Me.RadForegin)
        Me.Controls.Add(Me.RadLocal)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmSelectCurrency"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "SELECT CURRENCY"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents RadLocal As RadioButton
    Friend WithEvents RadForegin As RadioButton
    Friend WithEvents uiBtnAdd As Button
End Class
