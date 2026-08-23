<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmPurchaseEdit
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmPurchaseEdit))
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtQty = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.txtPOrgQty = New System.Windows.Forms.TextBox()
        Me.txtBarcode = New System.Windows.Forms.TextBox()
        Me.txtStore = New System.Windows.Forms.TextBox()
        Me.txtpAID = New System.Windows.Forms.TextBox()
        Me.txtStockQty = New System.Windows.Forms.TextBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.lblUnit = New System.Windows.Forms.Label()
        Me.lblUnit2 = New System.Windows.Forms.Label()
        Me.lblks = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtPPrice = New System.Windows.Forms.TextBox()
        Me.txtpOrgPrice = New System.Windows.Forms.TextBox()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(95, 91)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(158, 26)
        Me.Label3.TabIndex = 21
        Me.Label3.Text = "ဝယ်ခဲ့သည့်အရေအတွက် "
        Me.Label3.Visible = False
        '
        'txtQty
        '
        Me.txtQty.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtQty.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtQty.Location = New System.Drawing.Point(257, 129)
        Me.txtQty.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtQty.Name = "txtQty"
        Me.txtQty.Size = New System.Drawing.Size(100, 33)
        Me.txtQty.TabIndex = 20
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label10.Location = New System.Drawing.Point(163, 132)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(90, 26)
        Me.Label10.TabIndex = 0
        Me.Label10.Text = "အရေအတွက်"
        Me.Label10.Visible = False
        '
        'txtPOrgQty
        '
        Me.txtPOrgQty.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPOrgQty.Enabled = False
        Me.txtPOrgQty.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPOrgQty.Location = New System.Drawing.Point(257, 88)
        Me.txtPOrgQty.Name = "txtPOrgQty"
        Me.txtPOrgQty.Size = New System.Drawing.Size(100, 33)
        Me.txtPOrgQty.TabIndex = 3166
        Me.txtPOrgQty.Visible = False
        '
        'txtBarcode
        '
        Me.txtBarcode.Enabled = False
        Me.txtBarcode.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBarcode.Location = New System.Drawing.Point(426, 3)
        Me.txtBarcode.Name = "txtBarcode"
        Me.txtBarcode.Size = New System.Drawing.Size(36, 33)
        Me.txtBarcode.TabIndex = 3290
        Me.txtBarcode.Visible = False
        '
        'txtStore
        '
        Me.txtStore.Enabled = False
        Me.txtStore.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtStore.Location = New System.Drawing.Point(469, 3)
        Me.txtStore.Name = "txtStore"
        Me.txtStore.Size = New System.Drawing.Size(36, 33)
        Me.txtStore.TabIndex = 3291
        Me.txtStore.Visible = False
        '
        'txtpAID
        '
        Me.txtpAID.Enabled = False
        Me.txtpAID.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtpAID.Location = New System.Drawing.Point(511, 3)
        Me.txtpAID.Name = "txtpAID"
        Me.txtpAID.Size = New System.Drawing.Size(36, 33)
        Me.txtpAID.TabIndex = 3292
        Me.txtpAID.Visible = False
        '
        'txtStockQty
        '
        Me.txtStockQty.Enabled = False
        Me.txtStockQty.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtStockQty.Location = New System.Drawing.Point(380, 3)
        Me.txtStockQty.Name = "txtStockQty"
        Me.txtStockQty.Size = New System.Drawing.Size(36, 33)
        Me.txtStockQty.TabIndex = 3293
        Me.txtStockQty.Visible = False
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.Panel1.Controls.Add(Me.Button2)
        Me.Panel1.Controls.Add(Me.Button4)
        Me.Panel1.Location = New System.Drawing.Point(-1, 269)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(562, 72)
        Me.Panel1.TabIndex = 3436
        '
        'Button2
        '
        Me.Button2.BackColor = System.Drawing.Color.Transparent
        Me.Button2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button2.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.Button2.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button2.ForeColor = System.Drawing.Color.Black
        Me.Button2.Location = New System.Drawing.Point(46, 19)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(189, 40)
        Me.Button2.TabIndex = 6
        Me.Button2.Text = "Cancel"
        Me.Button2.UseVisualStyleBackColor = False
        '
        'Button4
        '
        Me.Button4.BackColor = System.Drawing.Color.Transparent
        Me.Button4.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.bg_btn_ok
        Me.Button4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button4.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.Button4.Location = New System.Drawing.Point(325, 19)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(189, 40)
        Me.Button4.TabIndex = 5
        Me.Button4.Text = "OK"
        Me.Button4.UseVisualStyleBackColor = False
        '
        'lblUnit
        '
        Me.lblUnit.AutoSize = True
        Me.lblUnit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblUnit.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.lblUnit.Location = New System.Drawing.Point(363, 90)
        Me.lblUnit.Name = "lblUnit"
        Me.lblUnit.Size = New System.Drawing.Size(33, 26)
        Me.lblUnit.TabIndex = 3437
        Me.lblUnit.Text = "pcs"
        Me.lblUnit.Visible = False
        '
        'lblUnit2
        '
        Me.lblUnit2.AutoSize = True
        Me.lblUnit2.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblUnit2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.lblUnit2.Location = New System.Drawing.Point(363, 132)
        Me.lblUnit2.Name = "lblUnit2"
        Me.lblUnit2.Size = New System.Drawing.Size(33, 26)
        Me.lblUnit2.TabIndex = 3438
        Me.lblUnit2.Text = "pcs"
        '
        'lblks
        '
        Me.lblks.AutoSize = True
        Me.lblks.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblks.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.lblks.Location = New System.Drawing.Point(363, 171)
        Me.lblks.Name = "lblks"
        Me.lblks.Size = New System.Drawing.Size(33, 26)
        Me.lblks.TabIndex = 3441
        Me.lblks.Text = "pcs"
        Me.lblks.Visible = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(192, 171)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(61, 26)
        Me.Label2.TabIndex = 3439
        Me.Label2.Text = "ဝယ်ဈေး"
        Me.Label2.Visible = False
        '
        'txtPPrice
        '
        Me.txtPPrice.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPPrice.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPPrice.Location = New System.Drawing.Point(257, 168)
        Me.txtPPrice.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtPPrice.Name = "txtPPrice"
        Me.txtPPrice.Size = New System.Drawing.Size(100, 33)
        Me.txtPPrice.TabIndex = 3440
        Me.txtPPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtPPrice.Visible = False
        '
        'txtpOrgPrice
        '
        Me.txtpOrgPrice.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtpOrgPrice.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtpOrgPrice.Location = New System.Drawing.Point(336, 3)
        Me.txtpOrgPrice.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtpOrgPrice.Name = "txtpOrgPrice"
        Me.txtpOrgPrice.Size = New System.Drawing.Size(38, 33)
        Me.txtpOrgPrice.TabIndex = 3448
        Me.txtpOrgPrice.Visible = False
        '
        'FrmPurchaseEdit
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(559, 340)
        Me.Controls.Add(Me.txtpOrgPrice)
        Me.Controls.Add(Me.lblks)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txtPPrice)
        Me.Controls.Add(Me.lblUnit2)
        Me.Controls.Add(Me.lblUnit)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.txtQty)
        Me.Controls.Add(Me.txtPOrgQty)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txtStockQty)
        Me.Controls.Add(Me.txtpAID)
        Me.Controls.Add(Me.txtStore)
        Me.Controls.Add(Me.txtBarcode)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmPurchaseEdit"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "ဝယ်သည့်အရေအတွက် "
        Me.Panel1.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents txtPOrgQty As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtQty As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents txtBarcode As TextBox
    Friend WithEvents txtStore As TextBox
    Friend WithEvents txtpAID As TextBox
    Friend WithEvents txtStockQty As TextBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Button2 As Button
    Friend WithEvents Button4 As Button
    Friend WithEvents lblUnit As Label
    Friend WithEvents lblUnit2 As Label
    Friend WithEvents lblks As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtPPrice As TextBox
    Friend WithEvents txtpOrgPrice As TextBox
End Class
