<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmSetShopData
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmSetShopData))
        Me.Label17 = New System.Windows.Forms.Label()
        Me.txtTown = New System.Windows.Forms.TextBox()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.txtDivision = New System.Windows.Forms.TextBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.txtVSRmk = New System.Windows.Forms.TextBox()
        Me.txtSType = New System.Windows.Forms.TextBox()
        Me.txtVPhNo = New System.Windows.Forms.TextBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.txtVAddress = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.txtVShop = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label17.Location = New System.Drawing.Point(7, 293)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(30, 26)
        Me.Label17.TabIndex = 3400
        Me.Label17.Text = "မြို့"
        '
        'txtTown
        '
        Me.txtTown.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtTown.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTown.ForeColor = System.Drawing.Color.Black
        Me.txtTown.Location = New System.Drawing.Point(116, 290)
        Me.txtTown.Name = "txtTown"
        Me.txtTown.Size = New System.Drawing.Size(400, 33)
        Me.txtTown.TabIndex = 7
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label16.Location = New System.Drawing.Point(7, 257)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(106, 26)
        Me.Label16.TabIndex = 3399
        Me.Label16.Text = "ပြည်နယ် / တိုင်း"
        '
        'txtDivision
        '
        Me.txtDivision.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDivision.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDivision.ForeColor = System.Drawing.Color.Black
        Me.txtDivision.Location = New System.Drawing.Point(116, 254)
        Me.txtDivision.Name = "txtDivision"
        Me.txtDivision.Size = New System.Drawing.Size(400, 33)
        Me.txtDivision.TabIndex = 6
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label15.Location = New System.Drawing.Point(7, 180)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(64, 26)
        Me.Label15.TabIndex = 3398
        Me.Label15.Text = "မှတ်ချက်"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label14.Location = New System.Drawing.Point(7, 50)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(103, 26)
        Me.Label14.TabIndex = 3397
        Me.Label14.Text = "ဆိုင်အမျိုးအစား"
        '
        'txtVSRmk
        '
        Me.txtVSRmk.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtVSRmk.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtVSRmk.ForeColor = System.Drawing.Color.Black
        Me.txtVSRmk.Location = New System.Drawing.Point(116, 180)
        Me.txtVSRmk.Multiline = True
        Me.txtVSRmk.Name = "txtVSRmk"
        Me.txtVSRmk.Size = New System.Drawing.Size(400, 71)
        Me.txtVSRmk.TabIndex = 5
        '
        'txtSType
        '
        Me.txtSType.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSType.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSType.ForeColor = System.Drawing.Color.Black
        Me.txtSType.Location = New System.Drawing.Point(116, 47)
        Me.txtSType.Name = "txtSType"
        Me.txtSType.Size = New System.Drawing.Size(400, 33)
        Me.txtSType.TabIndex = 2
        '
        'txtVPhNo
        '
        Me.txtVPhNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtVPhNo.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtVPhNo.ForeColor = System.Drawing.Color.Black
        Me.txtVPhNo.Location = New System.Drawing.Point(116, 144)
        Me.txtVPhNo.Name = "txtVPhNo"
        Me.txtVPhNo.Size = New System.Drawing.Size(400, 33)
        Me.txtVPhNo.TabIndex = 4
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label12.Location = New System.Drawing.Point(7, 147)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(71, 26)
        Me.Label12.TabIndex = 3396
        Me.Label12.Text = "ဖုန်းနံပါတ်"
        '
        'txtVAddress
        '
        Me.txtVAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtVAddress.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtVAddress.ForeColor = System.Drawing.Color.Black
        Me.txtVAddress.Location = New System.Drawing.Point(116, 83)
        Me.txtVAddress.Multiline = True
        Me.txtVAddress.Name = "txtVAddress"
        Me.txtVAddress.Size = New System.Drawing.Size(400, 58)
        Me.txtVAddress.TabIndex = 3
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label11.Location = New System.Drawing.Point(7, 83)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(53, 26)
        Me.Label11.TabIndex = 3395
        Me.Label11.Text = "လိပ်စာ"
        '
        'txtVShop
        '
        Me.txtVShop.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtVShop.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtVShop.ForeColor = System.Drawing.Color.Black
        Me.txtVShop.Location = New System.Drawing.Point(116, 12)
        Me.txtVShop.Name = "txtVShop"
        Me.txtVShop.Size = New System.Drawing.Size(400, 33)
        Me.txtVShop.TabIndex = 1
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label10.Location = New System.Drawing.Point(7, 15)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(75, 26)
        Me.Label10.TabIndex = 3394
        Me.Label10.Text = "ဆိုင်အမည်"
        '
        'Button4
        '
        Me.Button4.BackColor = System.Drawing.Color.White
        Me.Button4.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.sale_credit_sale
        Me.Button4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button4.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button4.ForeColor = System.Drawing.Color.White
        Me.Button4.Location = New System.Drawing.Point(382, 329)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(134, 35)
        Me.Button4.TabIndex = 3401
        Me.Button4.Text = "SAVE"
        Me.Button4.UseVisualStyleBackColor = False
        '
        'FrmSetShopData
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(520, 367)
        Me.Controls.Add(Me.Button4)
        Me.Controls.Add(Me.Label17)
        Me.Controls.Add(Me.txtTown)
        Me.Controls.Add(Me.Label16)
        Me.Controls.Add(Me.txtDivision)
        Me.Controls.Add(Me.Label15)
        Me.Controls.Add(Me.Label14)
        Me.Controls.Add(Me.txtVSRmk)
        Me.Controls.Add(Me.txtSType)
        Me.Controls.Add(Me.txtVPhNo)
        Me.Controls.Add(Me.Label12)
        Me.Controls.Add(Me.txtVAddress)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.txtVShop)
        Me.Controls.Add(Me.Label10)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(2, 4, 2, 4)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmSetShopData"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "ဘောက်ချာပိုင်း အချက်အလက်များထည့်ရန်"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label17 As Label
    Friend WithEvents txtTown As TextBox
    Friend WithEvents Label16 As Label
    Friend WithEvents txtDivision As TextBox
    Friend WithEvents Label15 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents txtVSRmk As TextBox
    Friend WithEvents txtSType As TextBox
    Friend WithEvents txtVPhNo As TextBox
    Friend WithEvents Label12 As Label
    Friend WithEvents txtVAddress As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents txtVShop As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents Button4 As Button
End Class
