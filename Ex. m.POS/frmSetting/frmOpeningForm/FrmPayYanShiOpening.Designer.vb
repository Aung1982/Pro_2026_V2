<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmPayYanShiOpening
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmPayYanShiOpening))
        Me.pnlPeople = New System.Windows.Forms.Panel()
        Me.btnBank = New System.Windows.Forms.Label()
        Me.btnOther = New System.Windows.Forms.Label()
        Me.btnStaff = New System.Windows.Forms.Label()
        Me.btnSupplier = New System.Windows.Forms.Label()
        Me.btnCustomer = New System.Windows.Forms.Label()
        Me.pnlContent = New System.Windows.Forms.Panel()
        Me.pnlPeople.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlPeople
        '
        Me.pnlPeople.BackColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.pnlPeople.Controls.Add(Me.btnBank)
        Me.pnlPeople.Controls.Add(Me.btnOther)
        Me.pnlPeople.Controls.Add(Me.btnStaff)
        Me.pnlPeople.Controls.Add(Me.btnSupplier)
        Me.pnlPeople.Controls.Add(Me.btnCustomer)
        Me.pnlPeople.Location = New System.Drawing.Point(1, 5)
        Me.pnlPeople.Name = "pnlPeople"
        Me.pnlPeople.Size = New System.Drawing.Size(558, 52)
        Me.pnlPeople.TabIndex = 3552
        '
        'btnBank
        '
        Me.btnBank.BackColor = System.Drawing.Color.White
        Me.btnBank.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBank.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBank.ForeColor = System.Drawing.Color.Black
        Me.btnBank.Location = New System.Drawing.Point(223, 1)
        Me.btnBank.Name = "btnBank"
        Me.btnBank.Size = New System.Drawing.Size(108, 50)
        Me.btnBank.TabIndex = 4
        Me.btnBank.Text = "Bank"
        Me.btnBank.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnOther
        '
        Me.btnOther.BackColor = System.Drawing.Color.White
        Me.btnOther.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnOther.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOther.ForeColor = System.Drawing.Color.Black
        Me.btnOther.Location = New System.Drawing.Point(445, 1)
        Me.btnOther.Name = "btnOther"
        Me.btnOther.Size = New System.Drawing.Size(108, 50)
        Me.btnOther.TabIndex = 3
        Me.btnOther.Text = "Other"
        Me.btnOther.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnStaff
        '
        Me.btnStaff.BackColor = System.Drawing.Color.White
        Me.btnStaff.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnStaff.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnStaff.ForeColor = System.Drawing.Color.Black
        Me.btnStaff.Location = New System.Drawing.Point(334, 1)
        Me.btnStaff.Name = "btnStaff"
        Me.btnStaff.Size = New System.Drawing.Size(108, 50)
        Me.btnStaff.TabIndex = 2
        Me.btnStaff.Text = "ဝန်ထမ်း"
        Me.btnStaff.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnSupplier
        '
        Me.btnSupplier.BackColor = System.Drawing.Color.White
        Me.btnSupplier.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSupplier.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSupplier.ForeColor = System.Drawing.Color.Black
        Me.btnSupplier.Location = New System.Drawing.Point(112, 1)
        Me.btnSupplier.Name = "btnSupplier"
        Me.btnSupplier.Size = New System.Drawing.Size(108, 50)
        Me.btnSupplier.TabIndex = 1
        Me.btnSupplier.Text = "Supplier"
        Me.btnSupplier.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnCustomer
        '
        Me.btnCustomer.BackColor = System.Drawing.Color.White
        Me.btnCustomer.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCustomer.Font = New System.Drawing.Font("Pyidaungsu", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCustomer.ForeColor = System.Drawing.Color.Black
        Me.btnCustomer.Location = New System.Drawing.Point(1, 1)
        Me.btnCustomer.Name = "btnCustomer"
        Me.btnCustomer.Size = New System.Drawing.Size(108, 50)
        Me.btnCustomer.TabIndex = 0
        Me.btnCustomer.Text = "Customer"
        Me.btnCustomer.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pnlContent
        '
        Me.pnlContent.BackColor = System.Drawing.Color.White
        Me.pnlContent.Location = New System.Drawing.Point(1, 58)
        Me.pnlContent.Name = "pnlContent"
        Me.pnlContent.Size = New System.Drawing.Size(558, 557)
        Me.pnlContent.TabIndex = 3553
        '
        'FrmPayYanShiOpening
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 26.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(559, 616)
        Me.Controls.Add(Me.pnlContent)
        Me.Controls.Add(Me.pnlPeople)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmPayYanShiOpening"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "ပေးရန်ရှိ Opening"
        Me.pnlPeople.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlPeople As Panel
    Friend WithEvents btnBank As Label
    Friend WithEvents btnOther As Label
    Friend WithEvents btnStaff As Label
    Friend WithEvents btnSupplier As Label
    Friend WithEvents btnCustomer As Label
    Friend WithEvents pnlContent As Panel
End Class
