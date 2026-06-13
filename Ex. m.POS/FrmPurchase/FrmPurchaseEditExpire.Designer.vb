<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmPurchaseEditExpire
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmPurchaseEditExpire))
        Me.txtExpYear = New System.Windows.Forms.TextBox()
        Me.txtExpMonth = New System.Windows.Forms.TextBox()
        Me.txtExpDay = New System.Windows.Forms.TextBox()
        Me.txtStockQty = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.txtOrgExpDate = New System.Windows.Forms.TextBox()
        Me.AID = New System.Windows.Forms.TextBox()
        Me.txtSID = New System.Windows.Forms.TextBox()
        Me.txtStore = New System.Windows.Forms.TextBox()
        Me.txtPrice = New System.Windows.Forms.TextBox()
        Me.txtPQty = New System.Windows.Forms.TextBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'txtExpYear
        '
        Me.txtExpYear.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtExpYear.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtExpYear.ForeColor = System.Drawing.Color.Silver
        Me.txtExpYear.Location = New System.Drawing.Point(340, 155)
        Me.txtExpYear.Name = "txtExpYear"
        Me.txtExpYear.Size = New System.Drawing.Size(60, 33)
        Me.txtExpYear.TabIndex = 3
        Me.txtExpYear.Text = "နှစ်"
        Me.txtExpYear.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtExpMonth
        '
        Me.txtExpMonth.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtExpMonth.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtExpMonth.ForeColor = System.Drawing.Color.Silver
        Me.txtExpMonth.Location = New System.Drawing.Point(304, 155)
        Me.txtExpMonth.Name = "txtExpMonth"
        Me.txtExpMonth.Size = New System.Drawing.Size(33, 33)
        Me.txtExpMonth.TabIndex = 2
        Me.txtExpMonth.Text = "လ"
        Me.txtExpMonth.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtExpDay
        '
        Me.txtExpDay.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtExpDay.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtExpDay.ForeColor = System.Drawing.Color.Silver
        Me.txtExpDay.Location = New System.Drawing.Point(269, 155)
        Me.txtExpDay.Name = "txtExpDay"
        Me.txtExpDay.Size = New System.Drawing.Size(33, 33)
        Me.txtExpDay.TabIndex = 1
        Me.txtExpDay.Text = "ရက်"
        Me.txtExpDay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtStockQty
        '
        Me.txtStockQty.Enabled = False
        Me.txtStockQty.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtStockQty.Location = New System.Drawing.Point(537, 66)
        Me.txtStockQty.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtStockQty.Name = "txtStockQty"
        Me.txtStockQty.Size = New System.Drawing.Size(10, 33)
        Me.txtStockQty.TabIndex = 23
        Me.txtStockQty.Visible = False
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label5.Location = New System.Drawing.Point(460, 103)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(153, 26)
        Me.Label5.TabIndex = 24
        Me.Label5.Text = "လက်ကျန် အရေအတွက်"
        Me.Label5.Visible = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(115, 119)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(137, 26)
        Me.Label3.TabIndex = 21
        Me.Label3.Text = "လက်ရှိ Expired Date"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label10.Location = New System.Drawing.Point(115, 158)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(141, 26)
        Me.Label10.TabIndex = 0
        Me.Label10.Text = "ပြင်မည့် Expired Date"
        '
        'txtOrgExpDate
        '
        Me.txtOrgExpDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtOrgExpDate.Enabled = False
        Me.txtOrgExpDate.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOrgExpDate.Location = New System.Drawing.Point(269, 116)
        Me.txtOrgExpDate.Name = "txtOrgExpDate"
        Me.txtOrgExpDate.Size = New System.Drawing.Size(131, 33)
        Me.txtOrgExpDate.TabIndex = 3166
        '
        'AID
        '
        Me.AID.Enabled = False
        Me.AID.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.AID.Location = New System.Drawing.Point(416, 13)
        Me.AID.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.AID.Name = "AID"
        Me.AID.Size = New System.Drawing.Size(25, 30)
        Me.AID.TabIndex = 3170
        Me.AID.Visible = False
        '
        'txtSID
        '
        Me.txtSID.Enabled = False
        Me.txtSID.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSID.Location = New System.Drawing.Point(447, 13)
        Me.txtSID.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtSID.Name = "txtSID"
        Me.txtSID.Size = New System.Drawing.Size(25, 30)
        Me.txtSID.TabIndex = 3292
        Me.txtSID.Visible = False
        '
        'txtStore
        '
        Me.txtStore.Enabled = False
        Me.txtStore.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtStore.Location = New System.Drawing.Point(478, 13)
        Me.txtStore.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtStore.Name = "txtStore"
        Me.txtStore.Size = New System.Drawing.Size(25, 30)
        Me.txtStore.TabIndex = 3293
        Me.txtStore.Visible = False
        '
        'txtPrice
        '
        Me.txtPrice.Enabled = False
        Me.txtPrice.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPrice.Location = New System.Drawing.Point(509, 13)
        Me.txtPrice.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtPrice.Name = "txtPrice"
        Me.txtPrice.Size = New System.Drawing.Size(25, 30)
        Me.txtPrice.TabIndex = 3294
        Me.txtPrice.Visible = False
        '
        'txtPQty
        '
        Me.txtPQty.Enabled = False
        Me.txtPQty.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPQty.Location = New System.Drawing.Point(540, 13)
        Me.txtPQty.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtPQty.Name = "txtPQty"
        Me.txtPQty.Size = New System.Drawing.Size(25, 30)
        Me.txtPQty.TabIndex = 3295
        Me.txtPQty.Visible = False
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.Panel1.Controls.Add(Me.Button2)
        Me.Panel1.Controls.Add(Me.Button4)
        Me.Panel1.Location = New System.Drawing.Point(-2, 269)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(562, 72)
        Me.Panel1.TabIndex = 3437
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
        'FrmPurchaseEditExpire
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(559, 340)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.txtExpYear)
        Me.Controls.Add(Me.txtExpMonth)
        Me.Controls.Add(Me.txtExpDay)
        Me.Controls.Add(Me.txtPQty)
        Me.Controls.Add(Me.txtStockQty)
        Me.Controls.Add(Me.txtPrice)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.txtStore)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txtSID)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.AID)
        Me.Controls.Add(Me.txtOrgExpDate)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmPurchaseEditExpire"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Expired Date ပြင်ရန်"
        Me.Panel1.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents txtStockQty As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents txtOrgExpDate As TextBox
    Friend WithEvents txtExpYear As TextBox
    Friend WithEvents txtExpMonth As TextBox
    Friend WithEvents txtExpDay As TextBox
    Friend WithEvents AID As TextBox
    Friend WithEvents txtSID As TextBox
    Friend WithEvents txtStore As TextBox
    Friend WithEvents txtPrice As TextBox
    Friend WithEvents txtPQty As TextBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Button2 As Button
    Friend WithEvents Button4 As Button
End Class
