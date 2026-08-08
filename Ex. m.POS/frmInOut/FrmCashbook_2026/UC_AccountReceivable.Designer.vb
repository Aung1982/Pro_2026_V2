<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class UC_AccountReceivable
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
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
        Me.pnlPeople = New System.Windows.Forms.Panel()
        Me.btnCod = New System.Windows.Forms.Label()
        Me.btnCustomer = New System.Windows.Forms.Label()
        Me.pnlContent = New System.Windows.Forms.Panel()
        Me.pnlPeople.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlPeople
        '
        Me.pnlPeople.BackColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.pnlPeople.Controls.Add(Me.btnCod)
        Me.pnlPeople.Controls.Add(Me.btnCustomer)
        Me.pnlPeople.Location = New System.Drawing.Point(1, 1)
        Me.pnlPeople.Name = "pnlPeople"
        Me.pnlPeople.Size = New System.Drawing.Size(395, 52)
        Me.pnlPeople.TabIndex = 3547
        '
        'btnCod
        '
        Me.btnCod.BackColor = System.Drawing.Color.White
        Me.btnCod.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCod.Font = New System.Drawing.Font("Pyidaungsu", 12.75!)
        Me.btnCod.ForeColor = System.Drawing.Color.Black
        Me.btnCod.Location = New System.Drawing.Point(100, 1)
        Me.btnCod.Name = "btnCod"
        Me.btnCod.Size = New System.Drawing.Size(97, 50)
        Me.btnCod.TabIndex = 1
        Me.btnCod.Text = "COD"
        Me.btnCod.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnCustomer
        '
        Me.btnCustomer.BackColor = System.Drawing.Color.White
        Me.btnCustomer.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCustomer.Font = New System.Drawing.Font("Pyidaungsu", 12.75!)
        Me.btnCustomer.ForeColor = System.Drawing.Color.Black
        Me.btnCustomer.Location = New System.Drawing.Point(1, 1)
        Me.btnCustomer.Name = "btnCustomer"
        Me.btnCustomer.Size = New System.Drawing.Size(97, 50)
        Me.btnCustomer.TabIndex = 0
        Me.btnCustomer.Text = "Customer"
        Me.btnCustomer.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pnlContent
        '
        Me.pnlContent.BackColor = System.Drawing.Color.White
        Me.pnlContent.Location = New System.Drawing.Point(1, 59)
        Me.pnlContent.Name = "pnlContent"
        Me.pnlContent.Size = New System.Drawing.Size(395, 530)
        Me.pnlContent.TabIndex = 3548
        '
        'UC_AccountReceivable
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 26.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.Controls.Add(Me.pnlContent)
        Me.Controls.Add(Me.pnlPeople)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.Name = "UC_AccountReceivable"
        Me.Size = New System.Drawing.Size(397, 590)
        Me.pnlPeople.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents pnlPeople As Panel
    Friend WithEvents btnCod As Label
    Friend WithEvents btnCustomer As Label
    Friend WithEvents pnlContent As Panel
End Class
