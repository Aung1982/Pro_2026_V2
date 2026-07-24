<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UC_AccountReceivable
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
        Me.pnlPeople = New System.Windows.Forms.Panel()
        Me.btnCod = New System.Windows.Forms.Label()
        Me.btnCustomer = New System.Windows.Forms.Label()
        Me.pnlContent = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.pnlPeople.SuspendLayout()
        Me.pnlContent.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlPeople
        '
        Me.pnlPeople.BackColor = System.Drawing.Color.FromArgb(CType(CType(209, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(209, Byte), Integer))
        Me.pnlPeople.Controls.Add(Me.btnCod)
        Me.pnlPeople.Controls.Add(Me.btnCustomer)
        Me.pnlPeople.Location = New System.Drawing.Point(1, 0)
        Me.pnlPeople.Name = "pnlPeople"
        Me.pnlPeople.Size = New System.Drawing.Size(398, 44)
        Me.pnlPeople.TabIndex = 3547
        '
        'btnCod
        '
        Me.btnCod.BackColor = System.Drawing.Color.White
        Me.btnCod.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCod.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCod.ForeColor = System.Drawing.Color.Black
        Me.btnCod.Location = New System.Drawing.Point(100, 1)
        Me.btnCod.Name = "btnCod"
        Me.btnCod.Size = New System.Drawing.Size(98, 42)
        Me.btnCod.TabIndex = 1
        Me.btnCod.Text = "COD"
        Me.btnCod.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnCustomer
        '
        Me.btnCustomer.BackColor = System.Drawing.Color.White
        Me.btnCustomer.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCustomer.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCustomer.ForeColor = System.Drawing.Color.Black
        Me.btnCustomer.Location = New System.Drawing.Point(1, 1)
        Me.btnCustomer.Name = "btnCustomer"
        Me.btnCustomer.Size = New System.Drawing.Size(98, 42)
        Me.btnCustomer.TabIndex = 0
        Me.btnCustomer.Text = "Customer"
        Me.btnCustomer.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pnlContent
        '
        Me.pnlContent.BackColor = System.Drawing.Color.White
        Me.pnlContent.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlContent.Controls.Add(Me.Label1)
        Me.pnlContent.Location = New System.Drawing.Point(1, 48)
        Me.pnlContent.Name = "pnlContent"
        Me.pnlContent.Size = New System.Drawing.Size(398, 351)
        Me.pnlContent.TabIndex = 3548
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.ForeColor = System.Drawing.Color.Red
        Me.Label1.Location = New System.Drawing.Point(155, 186)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(39, 26)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "ကျန်"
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
        Me.Size = New System.Drawing.Size(400, 400)
        Me.pnlPeople.ResumeLayout(False)
        Me.pnlContent.ResumeLayout(False)
        Me.pnlContent.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents pnlPeople As Panel
    Friend WithEvents btnCod As Label
    Friend WithEvents btnCustomer As Label
    Friend WithEvents pnlContent As Panel
    Friend WithEvents Label1 As Label
End Class
