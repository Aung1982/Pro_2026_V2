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
        Me.txtExpYear = New System.Windows.Forms.TextBox()
        Me.txtExpMonth = New System.Windows.Forms.TextBox()
        Me.txtExpDay = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtOrgExpDate = New System.Windows.Forms.TextBox()
        Me.txtpOrgPrice = New System.Windows.Forms.TextBox()
        Me.pnlExp = New System.Windows.Forms.Panel()
        Me.Panel1.SuspendLayout()
        Me.pnlExp.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(80, 57)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(172, 26)
        Me.Label3.TabIndex = 21
        Me.Label3.Text = "အဝယ်ခဲ့သည့် အရေအတွက်"
        '
        'txtQty
        '
        Me.txtQty.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtQty.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtQty.Location = New System.Drawing.Point(256, 95)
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
        Me.Label10.Location = New System.Drawing.Point(162, 98)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(90, 26)
        Me.Label10.TabIndex = 0
        Me.Label10.Text = "အရေအတွက်"
        '
        'txtPOrgQty
        '
        Me.txtPOrgQty.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPOrgQty.Enabled = False
        Me.txtPOrgQty.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPOrgQty.Location = New System.Drawing.Point(256, 54)
        Me.txtPOrgQty.Name = "txtPOrgQty"
        Me.txtPOrgQty.Size = New System.Drawing.Size(100, 33)
        Me.txtPOrgQty.TabIndex = 3166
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
        Me.lblUnit.Location = New System.Drawing.Point(362, 56)
        Me.lblUnit.Name = "lblUnit"
        Me.lblUnit.Size = New System.Drawing.Size(33, 26)
        Me.lblUnit.TabIndex = 3437
        Me.lblUnit.Text = "pcs"
        '
        'lblUnit2
        '
        Me.lblUnit2.AutoSize = True
        Me.lblUnit2.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblUnit2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.lblUnit2.Location = New System.Drawing.Point(362, 98)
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
        Me.lblks.Location = New System.Drawing.Point(362, 137)
        Me.lblks.Name = "lblks"
        Me.lblks.Size = New System.Drawing.Size(33, 26)
        Me.lblks.TabIndex = 3441
        Me.lblks.Text = "pcs"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(191, 137)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(61, 26)
        Me.Label2.TabIndex = 3439
        Me.Label2.Text = "ဝယ်ဈေး"
        '
        'txtPPrice
        '
        Me.txtPPrice.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPPrice.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPPrice.Location = New System.Drawing.Point(256, 134)
        Me.txtPPrice.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtPPrice.Name = "txtPPrice"
        Me.txtPPrice.Size = New System.Drawing.Size(100, 33)
        Me.txtPPrice.TabIndex = 3440
        Me.txtPPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtExpYear
        '
        Me.txtExpYear.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtExpYear.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtExpYear.ForeColor = System.Drawing.Color.Silver
        Me.txtExpYear.Location = New System.Drawing.Point(228, 43)
        Me.txtExpYear.Name = "txtExpYear"
        Me.txtExpYear.Size = New System.Drawing.Size(60, 33)
        Me.txtExpYear.TabIndex = 3445
        Me.txtExpYear.Text = "နှစ်"
        Me.txtExpYear.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtExpMonth
        '
        Me.txtExpMonth.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtExpMonth.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtExpMonth.ForeColor = System.Drawing.Color.Silver
        Me.txtExpMonth.Location = New System.Drawing.Point(192, 43)
        Me.txtExpMonth.Name = "txtExpMonth"
        Me.txtExpMonth.Size = New System.Drawing.Size(33, 33)
        Me.txtExpMonth.TabIndex = 3444
        Me.txtExpMonth.Text = "လ"
        Me.txtExpMonth.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtExpDay
        '
        Me.txtExpDay.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtExpDay.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtExpDay.ForeColor = System.Drawing.Color.Silver
        Me.txtExpDay.Location = New System.Drawing.Point(157, 43)
        Me.txtExpDay.Name = "txtExpDay"
        Me.txtExpDay.Size = New System.Drawing.Size(33, 33)
        Me.txtExpDay.TabIndex = 3443
        Me.txtExpDay.Text = "ရက်"
        Me.txtExpDay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label4.Location = New System.Drawing.Point(16, 7)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(137, 26)
        Me.Label4.TabIndex = 3446
        Me.Label4.Text = "လက်ရှိ Expired Date"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label5.Location = New System.Drawing.Point(12, 46)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(141, 26)
        Me.Label5.TabIndex = 3442
        Me.Label5.Text = "ပြင်မည့် Expired Date"
        '
        'txtOrgExpDate
        '
        Me.txtOrgExpDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtOrgExpDate.Enabled = False
        Me.txtOrgExpDate.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOrgExpDate.Location = New System.Drawing.Point(157, 4)
        Me.txtOrgExpDate.Name = "txtOrgExpDate"
        Me.txtOrgExpDate.Size = New System.Drawing.Size(131, 33)
        Me.txtOrgExpDate.TabIndex = 3447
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
        'pnlExp
        '
        Me.pnlExp.Controls.Add(Me.txtOrgExpDate)
        Me.pnlExp.Controls.Add(Me.Label5)
        Me.pnlExp.Controls.Add(Me.txtExpYear)
        Me.pnlExp.Controls.Add(Me.Label4)
        Me.pnlExp.Controls.Add(Me.txtExpMonth)
        Me.pnlExp.Controls.Add(Me.txtExpDay)
        Me.pnlExp.Location = New System.Drawing.Point(98, 172)
        Me.pnlExp.Name = "pnlExp"
        Me.pnlExp.Size = New System.Drawing.Size(318, 82)
        Me.pnlExp.TabIndex = 3449
        '
        'FrmPurchaseEdit
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(559, 340)
        Me.Controls.Add(Me.pnlExp)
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
        Me.Text = "အဝယ်ပြင်ရန်"
        Me.Panel1.ResumeLayout(False)
        Me.pnlExp.ResumeLayout(False)
        Me.pnlExp.PerformLayout()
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
    Friend WithEvents txtExpYear As TextBox
    Friend WithEvents txtExpMonth As TextBox
    Friend WithEvents txtExpDay As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents txtOrgExpDate As TextBox
    Friend WithEvents txtpOrgPrice As TextBox
    Friend WithEvents pnlExp As Panel
End Class
