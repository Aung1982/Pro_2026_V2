<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmSaleVrChangeTax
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmSaleVrChangeTax))
        Me.pnlCancel = New System.Windows.Forms.Panel()
        Me.pnlChange = New System.Windows.Forms.Panel()
        Me.btnCancel = New System.Windows.Forms.Button()
        Me.txtOrgDis = New System.Windows.Forms.TextBox()
        Me.lblSubTotal = New System.Windows.Forms.Label()
        Me.txtDiscount = New System.Windows.Forms.TextBox()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.btnOk = New System.Windows.Forms.Button()
        Me.pnlOk = New System.Windows.Forms.Panel()
        Me.pnlCash = New System.Windows.Forms.Panel()
        Me.txtTotal = New System.Windows.Forms.TextBox()
        Me.txtChange = New System.Windows.Forms.TextBox()
        Me.pnlTotal = New System.Windows.Forms.Panel()
        Me.lblCash = New System.Windows.Forms.Label()
        Me.lblChange = New System.Windows.Forms.Label()
        Me.lblTotal = New System.Windows.Forms.Label()
        Me.txtCash = New System.Windows.Forms.TextBox()
        Me.txtTax = New System.Windows.Forms.TextBox()
        Me.pnlTax = New System.Windows.Forms.Panel()
        Me.lblTax = New System.Windows.Forms.Label()
        Me.txtFOC = New System.Windows.Forms.TextBox()
        Me.SuspendLayout()
        '
        'pnlCancel
        '
        Me.pnlCancel.BackColor = System.Drawing.Color.White
        Me.pnlCancel.Location = New System.Drawing.Point(0, 482)
        Me.pnlCancel.Name = "pnlCancel"
        Me.pnlCancel.Size = New System.Drawing.Size(504, 1)
        Me.pnlCancel.TabIndex = 3492
        '
        'pnlChange
        '
        Me.pnlChange.BackColor = System.Drawing.Color.White
        Me.pnlChange.Location = New System.Drawing.Point(0, 330)
        Me.pnlChange.Name = "pnlChange"
        Me.pnlChange.Size = New System.Drawing.Size(504, 1)
        Me.pnlChange.TabIndex = 3485
        '
        'btnCancel
        '
        Me.btnCancel.FlatAppearance.BorderColor = System.Drawing.Color.Black
        Me.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCancel.Font = New System.Drawing.Font("Pyidaungsu", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCancel.ForeColor = System.Drawing.Color.White
        Me.btnCancel.Location = New System.Drawing.Point(2, 409)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(490, 71)
        Me.btnCancel.TabIndex = 3491
        Me.btnCancel.Text = "CANCEL"
        Me.btnCancel.UseVisualStyleBackColor = True
        '
        'txtOrgDis
        '
        Me.txtOrgDis.BackColor = System.Drawing.Color.Black
        Me.txtOrgDis.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtOrgDis.Font = New System.Drawing.Font("Pyidaungsu", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOrgDis.ForeColor = System.Drawing.Color.White
        Me.txtOrgDis.Location = New System.Drawing.Point(18, 424)
        Me.txtOrgDis.Name = "txtOrgDis"
        Me.txtOrgDis.Size = New System.Drawing.Size(34, 56)
        Me.txtOrgDis.TabIndex = 3490
        Me.txtOrgDis.Text = "0"
        Me.txtOrgDis.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtOrgDis.Visible = False
        '
        'lblSubTotal
        '
        Me.lblSubTotal.AutoSize = True
        Me.lblSubTotal.ForeColor = System.Drawing.Color.White
        Me.lblSubTotal.Location = New System.Drawing.Point(14, 176)
        Me.lblSubTotal.Name = "lblSubTotal"
        Me.lblSubTotal.Size = New System.Drawing.Size(16, 21)
        Me.lblSubTotal.TabIndex = 3489
        Me.lblSubTotal.Text = "0"
        Me.lblSubTotal.Visible = False
        '
        'txtDiscount
        '
        Me.txtDiscount.BackColor = System.Drawing.Color.Black
        Me.txtDiscount.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtDiscount.Font = New System.Drawing.Font("Pyidaungsu", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDiscount.ForeColor = System.Drawing.Color.White
        Me.txtDiscount.Location = New System.Drawing.Point(157, 5)
        Me.txtDiscount.Name = "txtDiscount"
        Me.txtDiscount.Size = New System.Drawing.Size(150, 56)
        Me.txtDiscount.TabIndex = 3476
        Me.txtDiscount.Text = "0"
        Me.txtDiscount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Panel4
        '
        Me.Panel4.BackColor = System.Drawing.Color.White
        Me.Panel4.Location = New System.Drawing.Point(0, 68)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(504, 1)
        Me.Panel4.TabIndex = 3488
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Pyidaungsu", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.White
        Me.Label3.Location = New System.Drawing.Point(6, 15)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(141, 36)
        Me.Label3.TabIndex = 3487
        Me.Label3.Text = "လျှော့ငွေ / FOC"
        '
        'btnOk
        '
        Me.btnOk.FlatAppearance.BorderColor = System.Drawing.Color.Black
        Me.btnOk.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnOk.Font = New System.Drawing.Font("Pyidaungsu", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOk.ForeColor = System.Drawing.Color.White
        Me.btnOk.Location = New System.Drawing.Point(2, 334)
        Me.btnOk.Name = "btnOk"
        Me.btnOk.Size = New System.Drawing.Size(490, 71)
        Me.btnOk.TabIndex = 3477
        Me.btnOk.Text = "OK"
        Me.btnOk.UseVisualStyleBackColor = True
        '
        'pnlOk
        '
        Me.pnlOk.BackColor = System.Drawing.Color.White
        Me.pnlOk.Location = New System.Drawing.Point(0, 408)
        Me.pnlOk.Name = "pnlOk"
        Me.pnlOk.Size = New System.Drawing.Size(504, 1)
        Me.pnlOk.TabIndex = 3483
        '
        'pnlCash
        '
        Me.pnlCash.BackColor = System.Drawing.Color.White
        Me.pnlCash.Location = New System.Drawing.Point(0, 262)
        Me.pnlCash.Name = "pnlCash"
        Me.pnlCash.Size = New System.Drawing.Size(504, 1)
        Me.pnlCash.TabIndex = 3482
        '
        'txtTotal
        '
        Me.txtTotal.BackColor = System.Drawing.Color.Black
        Me.txtTotal.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtTotal.Enabled = False
        Me.txtTotal.Font = New System.Drawing.Font("Pyidaungsu", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTotal.ForeColor = System.Drawing.Color.White
        Me.txtTotal.Location = New System.Drawing.Point(187, 138)
        Me.txtTotal.Name = "txtTotal"
        Me.txtTotal.Size = New System.Drawing.Size(283, 56)
        Me.txtTotal.TabIndex = 3486
        Me.txtTotal.Text = "0"
        Me.txtTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtChange
        '
        Me.txtChange.BackColor = System.Drawing.Color.Black
        Me.txtChange.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtChange.Enabled = False
        Me.txtChange.Font = New System.Drawing.Font("Pyidaungsu", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtChange.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.txtChange.Location = New System.Drawing.Point(187, 268)
        Me.txtChange.Name = "txtChange"
        Me.txtChange.Size = New System.Drawing.Size(283, 56)
        Me.txtChange.TabIndex = 3484
        Me.txtChange.Text = "0"
        Me.txtChange.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'pnlTotal
        '
        Me.pnlTotal.BackColor = System.Drawing.Color.White
        Me.pnlTotal.Location = New System.Drawing.Point(0, 197)
        Me.pnlTotal.Name = "pnlTotal"
        Me.pnlTotal.Size = New System.Drawing.Size(504, 1)
        Me.pnlTotal.TabIndex = 3481
        '
        'lblCash
        '
        Me.lblCash.AutoSize = True
        Me.lblCash.Font = New System.Drawing.Font("Pyidaungsu", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCash.ForeColor = System.Drawing.Color.White
        Me.lblCash.Location = New System.Drawing.Point(6, 212)
        Me.lblCash.Name = "lblCash"
        Me.lblCash.Size = New System.Drawing.Size(70, 36)
        Me.lblCash.TabIndex = 3480
        Me.lblCash.Text = "ပေးငွေ"
        '
        'lblChange
        '
        Me.lblChange.AutoSize = True
        Me.lblChange.Font = New System.Drawing.Font("Pyidaungsu", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblChange.ForeColor = System.Drawing.Color.White
        Me.lblChange.Location = New System.Drawing.Point(6, 278)
        Me.lblChange.Name = "lblChange"
        Me.lblChange.Size = New System.Drawing.Size(78, 36)
        Me.lblChange.TabIndex = 3478
        Me.lblChange.Text = "အမ်းငွေ"
        '
        'lblTotal
        '
        Me.lblTotal.AutoSize = True
        Me.lblTotal.Font = New System.Drawing.Font("Pyidaungsu", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotal.ForeColor = System.Drawing.Color.White
        Me.lblTotal.Location = New System.Drawing.Point(6, 148)
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.Size = New System.Drawing.Size(97, 36)
        Me.lblTotal.TabIndex = 3479
        Me.lblTotal.Text = "ကျသင့်ငွေ"
        '
        'txtCash
        '
        Me.txtCash.BackColor = System.Drawing.Color.Black
        Me.txtCash.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtCash.Font = New System.Drawing.Font("Pyidaungsu", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCash.ForeColor = System.Drawing.Color.White
        Me.txtCash.Location = New System.Drawing.Point(187, 202)
        Me.txtCash.Name = "txtCash"
        Me.txtCash.Size = New System.Drawing.Size(283, 56)
        Me.txtCash.TabIndex = 3475
        Me.txtCash.Text = "0"
        Me.txtCash.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtTax
        '
        Me.txtTax.BackColor = System.Drawing.Color.Black
        Me.txtTax.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtTax.Enabled = False
        Me.txtTax.Font = New System.Drawing.Font("Pyidaungsu", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTax.ForeColor = System.Drawing.Color.White
        Me.txtTax.Location = New System.Drawing.Point(188, 73)
        Me.txtTax.Name = "txtTax"
        Me.txtTax.Size = New System.Drawing.Size(283, 56)
        Me.txtTax.TabIndex = 3489
        Me.txtTax.Text = "0"
        Me.txtTax.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'pnlTax
        '
        Me.pnlTax.BackColor = System.Drawing.Color.White
        Me.pnlTax.Location = New System.Drawing.Point(1, 134)
        Me.pnlTax.Name = "pnlTax"
        Me.pnlTax.Size = New System.Drawing.Size(504, 1)
        Me.pnlTax.TabIndex = 3491
        '
        'lblTax
        '
        Me.lblTax.AutoSize = True
        Me.lblTax.Font = New System.Drawing.Font("Pyidaungsu", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTax.ForeColor = System.Drawing.Color.White
        Me.lblTax.Location = New System.Drawing.Point(7, 83)
        Me.lblTax.Name = "lblTax"
        Me.lblTax.Size = New System.Drawing.Size(91, 36)
        Me.lblTax.TabIndex = 3490
        Me.lblTax.Text = "Tax () %"
        '
        'txtFOC
        '
        Me.txtFOC.BackColor = System.Drawing.Color.Black
        Me.txtFOC.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtFOC.Enabled = False
        Me.txtFOC.Font = New System.Drawing.Font("Pyidaungsu", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtFOC.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.txtFOC.Location = New System.Drawing.Point(312, 6)
        Me.txtFOC.Name = "txtFOC"
        Me.txtFOC.Size = New System.Drawing.Size(160, 56)
        Me.txtFOC.TabIndex = 3493
        Me.txtFOC.Text = "0"
        Me.txtFOC.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'FrmSaleVrChangeTax
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Black
        Me.ClientSize = New System.Drawing.Size(504, 484)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txtFOC)
        Me.Controls.Add(Me.txtTax)
        Me.Controls.Add(Me.pnlCancel)
        Me.Controls.Add(Me.pnlTax)
        Me.Controls.Add(Me.lblTax)
        Me.Controls.Add(Me.pnlChange)
        Me.Controls.Add(Me.btnCancel)
        Me.Controls.Add(Me.txtOrgDis)
        Me.Controls.Add(Me.lblSubTotal)
        Me.Controls.Add(Me.txtDiscount)
        Me.Controls.Add(Me.Panel4)
        Me.Controls.Add(Me.btnOk)
        Me.Controls.Add(Me.pnlOk)
        Me.Controls.Add(Me.pnlCash)
        Me.Controls.Add(Me.txtTotal)
        Me.Controls.Add(Me.txtChange)
        Me.Controls.Add(Me.pnlTotal)
        Me.Controls.Add(Me.lblCash)
        Me.Controls.Add(Me.lblChange)
        Me.Controls.Add(Me.lblTotal)
        Me.Controls.Add(Me.txtCash)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmSaleVrChangeTax"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FrmSaleVrChangeTax"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents pnlCancel As Panel
    Friend WithEvents pnlChange As Panel
    Friend WithEvents btnCancel As Button
    Friend WithEvents txtOrgDis As TextBox
    Friend WithEvents lblSubTotal As Label
    Friend WithEvents txtDiscount As TextBox
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Label3 As Label
    Friend WithEvents btnOk As Button
    Friend WithEvents pnlOk As Panel
    Friend WithEvents pnlCash As Panel
    Friend WithEvents txtTotal As TextBox
    Friend WithEvents txtChange As TextBox
    Friend WithEvents pnlTotal As Panel
    Friend WithEvents lblCash As Label
    Friend WithEvents lblChange As Label
    Friend WithEvents lblTotal As Label
    Friend WithEvents txtCash As TextBox
    Friend WithEvents txtTax As TextBox
    Friend WithEvents pnlTax As Panel
    Friend WithEvents lblTax As Label
    Friend WithEvents txtFOC As TextBox
End Class
