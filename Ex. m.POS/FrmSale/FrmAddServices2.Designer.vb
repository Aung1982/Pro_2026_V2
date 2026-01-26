<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmAddServices2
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmAddServices2))
        Me.lblSubTotal = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.txtAmount = New System.Windows.Forms.TextBox()
        Me.txtDiscount = New System.Windows.Forms.TextBox()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.AID = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.txtPrice = New System.Windows.Forms.TextBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.CboName = New System.Windows.Forms.ComboBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.txtUnit = New System.Windows.Forms.TextBox()
        Me.txtPriceC1 = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.cboCatg1 = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtPriceC2 = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.cboCatg2 = New System.Windows.Forms.ComboBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtPriceC3 = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.cboCatg3 = New System.Windows.Forms.ComboBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtSRate = New System.Windows.Forms.TextBox()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblSubTotal
        '
        Me.lblSubTotal.AutoSize = True
        Me.lblSubTotal.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.lblSubTotal.Enabled = False
        Me.lblSubTotal.Font = New System.Drawing.Font("Pyidaungsu", 14.25!, System.Drawing.FontStyle.Bold)
        Me.lblSubTotal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lblSubTotal.Location = New System.Drawing.Point(13, 6)
        Me.lblSubTotal.Name = "lblSubTotal"
        Me.lblSubTotal.Size = New System.Drawing.Size(102, 33)
        Me.lblSubTotal.TabIndex = 3564
        Me.lblSubTotal.Text = "ဝန်ဆောင်မှု"
        '
        'PictureBox1
        '
        Me.PictureBox1.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.close
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox1.Location = New System.Drawing.Point(623, 12)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(25, 25)
        Me.PictureBox1.TabIndex = 3563
        Me.PictureBox1.TabStop = False
        '
        'txtAmount
        '
        Me.txtAmount.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.txtAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAmount.Enabled = False
        Me.txtAmount.Font = New System.Drawing.Font("Pyidaungsu", 15.75!)
        Me.txtAmount.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.txtAmount.Location = New System.Drawing.Point(432, 350)
        Me.txtAmount.Name = "txtAmount"
        Me.txtAmount.Size = New System.Drawing.Size(202, 44)
        Me.txtAmount.TabIndex = 3578
        Me.txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtDiscount
        '
        Me.txtDiscount.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.txtDiscount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDiscount.Font = New System.Drawing.Font("Pyidaungsu", 15.75!)
        Me.txtDiscount.Location = New System.Drawing.Point(130, 350)
        Me.txtDiscount.Name = "txtDiscount"
        Me.txtDiscount.Size = New System.Drawing.Size(228, 44)
        Me.txtDiscount.TabIndex = 9
        Me.txtDiscount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label16.Location = New System.Drawing.Point(373, 359)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(54, 26)
        Me.Label16.TabIndex = 3574
        Me.Label16.Text = "သင့်ငွေ"
        '
        'AID
        '
        Me.AID.Location = New System.Drawing.Point(14, 398)
        Me.AID.Name = "AID"
        Me.AID.Size = New System.Drawing.Size(30, 28)
        Me.AID.TabIndex = 3577
        Me.AID.Visible = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(46, 359)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(64, 26)
        Me.Label1.TabIndex = 3576
        Me.Label1.Text = "လျော့ငွေ"
        '
        'Button4
        '
        Me.Button4.BackColor = System.Drawing.Color.White
        Me.Button4.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.sale_credit_sale
        Me.Button4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button4.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.Button4.ForeColor = System.Drawing.Color.White
        Me.Button4.Location = New System.Drawing.Point(150, 434)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(388, 46)
        Me.Button4.TabIndex = 10
        Me.Button4.Text = "ADD"
        Me.Button4.UseVisualStyleBackColor = False
        '
        'txtPrice
        '
        Me.txtPrice.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.txtPrice.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPrice.Font = New System.Drawing.Font("Pyidaungsu", 15.75!)
        Me.txtPrice.Location = New System.Drawing.Point(432, 94)
        Me.txtPrice.Name = "txtPrice"
        Me.txtPrice.Size = New System.Drawing.Size(202, 44)
        Me.txtPrice.TabIndex = 2
        Me.txtPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label15.Location = New System.Drawing.Point(373, 103)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(34, 26)
        Me.Label15.TabIndex = 3573
        Me.Label15.Text = "နှုန်း"
        '
        'CboName
        '
        Me.CboName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.CboName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.CboName.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.CboName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CboName.Font = New System.Drawing.Font("Pyidaungsu", 15.75!)
        Me.CboName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.CboName.FormattingEnabled = True
        Me.CboName.Location = New System.Drawing.Point(130, 94)
        Me.CboName.Name = "CboName"
        Me.CboName.Size = New System.Drawing.Size(228, 44)
        Me.CboName.TabIndex = 1
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label10.Location = New System.Drawing.Point(46, 103)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(50, 26)
        Me.Label10.TabIndex = 3571
        Me.Label10.Text = "အမည်"
        '
        'txtUnit
        '
        Me.txtUnit.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.txtUnit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtUnit.Font = New System.Drawing.Font("Pyidaungsu", 15.75!)
        Me.txtUnit.Location = New System.Drawing.Point(61, 421)
        Me.txtUnit.Name = "txtUnit"
        Me.txtUnit.Size = New System.Drawing.Size(35, 44)
        Me.txtUnit.TabIndex = 3579
        Me.txtUnit.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtUnit.Visible = False
        '
        'txtPriceC1
        '
        Me.txtPriceC1.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.txtPriceC1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPriceC1.Font = New System.Drawing.Font("Pyidaungsu", 15.75!)
        Me.txtPriceC1.Location = New System.Drawing.Point(432, 159)
        Me.txtPriceC1.Name = "txtPriceC1"
        Me.txtPriceC1.Size = New System.Drawing.Size(202, 44)
        Me.txtPriceC1.TabIndex = 4
        Me.txtPriceC1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(373, 168)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(34, 26)
        Me.Label2.TabIndex = 3583
        Me.Label2.Text = "နှုန်း"
        '
        'cboCatg1
        '
        Me.cboCatg1.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboCatg1.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboCatg1.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.cboCatg1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboCatg1.Font = New System.Drawing.Font("Pyidaungsu", 15.75!)
        Me.cboCatg1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.cboCatg1.FormattingEnabled = True
        Me.cboCatg1.Location = New System.Drawing.Point(130, 159)
        Me.cboCatg1.Name = "cboCatg1"
        Me.cboCatg1.Size = New System.Drawing.Size(228, 44)
        Me.cboCatg1.TabIndex = 3
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(46, 168)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(64, 26)
        Me.Label3.TabIndex = 3582
        Me.Label3.Text = "အဆင့် ၁"
        '
        'txtPriceC2
        '
        Me.txtPriceC2.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.txtPriceC2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPriceC2.Font = New System.Drawing.Font("Pyidaungsu", 15.75!)
        Me.txtPriceC2.Location = New System.Drawing.Point(432, 221)
        Me.txtPriceC2.Name = "txtPriceC2"
        Me.txtPriceC2.Size = New System.Drawing.Size(202, 44)
        Me.txtPriceC2.TabIndex = 6
        Me.txtPriceC2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label4.Location = New System.Drawing.Point(373, 230)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(34, 26)
        Me.Label4.TabIndex = 3587
        Me.Label4.Text = "နှုန်း"
        '
        'cboCatg2
        '
        Me.cboCatg2.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboCatg2.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboCatg2.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.cboCatg2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboCatg2.Font = New System.Drawing.Font("Pyidaungsu", 15.75!)
        Me.cboCatg2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.cboCatg2.FormattingEnabled = True
        Me.cboCatg2.Location = New System.Drawing.Point(130, 221)
        Me.cboCatg2.Name = "cboCatg2"
        Me.cboCatg2.Size = New System.Drawing.Size(228, 44)
        Me.cboCatg2.TabIndex = 5
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label5.Location = New System.Drawing.Point(46, 230)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(64, 26)
        Me.Label5.TabIndex = 3586
        Me.Label5.Text = "အဆင့် ၁"
        '
        'txtPriceC3
        '
        Me.txtPriceC3.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.txtPriceC3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPriceC3.Font = New System.Drawing.Font("Pyidaungsu", 15.75!)
        Me.txtPriceC3.Location = New System.Drawing.Point(432, 285)
        Me.txtPriceC3.Name = "txtPriceC3"
        Me.txtPriceC3.Size = New System.Drawing.Size(202, 44)
        Me.txtPriceC3.TabIndex = 8
        Me.txtPriceC3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label6.Location = New System.Drawing.Point(373, 294)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(34, 26)
        Me.Label6.TabIndex = 3591
        Me.Label6.Text = "နှုန်း"
        '
        'cboCatg3
        '
        Me.cboCatg3.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboCatg3.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboCatg3.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.cboCatg3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboCatg3.Font = New System.Drawing.Font("Pyidaungsu", 15.75!)
        Me.cboCatg3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.cboCatg3.FormattingEnabled = True
        Me.cboCatg3.Location = New System.Drawing.Point(130, 285)
        Me.cboCatg3.Name = "cboCatg3"
        Me.cboCatg3.Size = New System.Drawing.Size(228, 44)
        Me.cboCatg3.TabIndex = 7
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.Label7.Location = New System.Drawing.Point(46, 294)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(64, 26)
        Me.Label7.TabIndex = 3590
        Me.Label7.Text = "အဆင့် ၁"
        '
        'txtSRate
        '
        Me.txtSRate.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.txtSRate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSRate.Font = New System.Drawing.Font("Pyidaungsu", 15.75!)
        Me.txtSRate.Location = New System.Drawing.Point(109, 421)
        Me.txtSRate.Name = "txtSRate"
        Me.txtSRate.Size = New System.Drawing.Size(35, 44)
        Me.txtSRate.TabIndex = 3592
        Me.txtSRate.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtSRate.Visible = False
        '
        'FrmAddServices2
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(660, 520)
        Me.Controls.Add(Me.txtSRate)
        Me.Controls.Add(Me.txtPriceC3)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.cboCatg3)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.txtPriceC2)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.cboCatg2)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.txtPriceC1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.cboCatg1)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txtUnit)
        Me.Controls.Add(Me.txtAmount)
        Me.Controls.Add(Me.txtDiscount)
        Me.Controls.Add(Me.Label16)
        Me.Controls.Add(Me.AID)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Button4)
        Me.Controls.Add(Me.txtPrice)
        Me.Controls.Add(Me.Label15)
        Me.Controls.Add(Me.CboName)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.lblSubTotal)
        Me.Controls.Add(Me.PictureBox1)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmAddServices2"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FrmAddServices2"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblSubTotal As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents txtAmount As TextBox
    Friend WithEvents txtDiscount As TextBox
    Friend WithEvents Label16 As Label
    Friend WithEvents AID As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Button4 As Button
    Friend WithEvents txtPrice As TextBox
    Friend WithEvents Label15 As Label
    Friend WithEvents CboName As ComboBox
    Friend WithEvents Label10 As Label
    Friend WithEvents txtUnit As TextBox
    Friend WithEvents txtPriceC1 As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents cboCatg1 As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtPriceC2 As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents cboCatg2 As ComboBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtPriceC3 As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents cboCatg3 As ComboBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txtSRate As TextBox
End Class
