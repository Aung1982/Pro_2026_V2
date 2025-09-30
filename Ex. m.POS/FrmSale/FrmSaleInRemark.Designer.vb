<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmSaleInRemark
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmSaleInRemark))
        Me.Button16 = New System.Windows.Forms.Button()
        Me.txtRmk = New System.Windows.Forms.TextBox()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.ChkTrnPrice = New System.Windows.Forms.CheckBox()
        Me.PicPrinter = New System.Windows.Forms.PictureBox()
        Me.chkPrint = New System.Windows.Forms.CheckBox()
        Me.GroupBox3.SuspendLayout()
        CType(Me.PicPrinter, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Button16
        '
        Me.Button16.BackColor = System.Drawing.Color.White
        Me.Button16.BackgroundImage = Global.Ex.m.POS.My.Resources.Resources.sale_credit_sale
        Me.Button16.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button16.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button16.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.Button16.ForeColor = System.Drawing.Color.White
        Me.Button16.Location = New System.Drawing.Point(473, 149)
        Me.Button16.Name = "Button16"
        Me.Button16.Size = New System.Drawing.Size(124, 35)
        Me.Button16.TabIndex = 8
        Me.Button16.Text = "Close"
        Me.Button16.UseVisualStyleBackColor = False
        '
        'txtRmk
        '
        Me.txtRmk.BackColor = System.Drawing.Color.White
        Me.txtRmk.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRmk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtRmk.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRmk.Location = New System.Drawing.Point(3, 24)
        Me.txtRmk.Multiline = True
        Me.txtRmk.Name = "txtRmk"
        Me.txtRmk.Size = New System.Drawing.Size(585, 103)
        Me.txtRmk.TabIndex = 1
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.txtRmk)
        Me.GroupBox3.Location = New System.Drawing.Point(6, 6)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(591, 130)
        Me.GroupBox3.TabIndex = 9
        Me.GroupBox3.TabStop = False
        '
        'ChkTrnPrice
        '
        Me.ChkTrnPrice.AutoSize = True
        Me.ChkTrnPrice.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ChkTrnPrice.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.ChkTrnPrice.Location = New System.Drawing.Point(6, 139)
        Me.ChkTrnPrice.Name = "ChkTrnPrice"
        Me.ChkTrnPrice.Size = New System.Drawing.Size(401, 56)
        Me.ChkTrnPrice.TabIndex = 10
        Me.ChkTrnPrice.Text = "Main Store - ရောင်းဈေးအတိုင်း Transfer လုပ်မည် (Check) Or " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Main Store ရောင်းဈေး " &
    "အတိုင်းထားမည် (Uncheck)။"
        Me.ChkTrnPrice.UseVisualStyleBackColor = True
        '
        'PicPrinter
        '
        Me.PicPrinter.BackgroundImage = Global.Ex.m.POS.My.Resources.Resources.printer
        Me.PicPrinter.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PicPrinter.Location = New System.Drawing.Point(435, 149)
        Me.PicPrinter.Name = "PicPrinter"
        Me.PicPrinter.Size = New System.Drawing.Size(32, 32)
        Me.PicPrinter.TabIndex = 3459
        Me.PicPrinter.TabStop = False
        Me.PicPrinter.Visible = False
        '
        'chkPrint
        '
        Me.chkPrint.AutoSize = True
        Me.chkPrint.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkPrint.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.chkPrint.Location = New System.Drawing.Point(414, 158)
        Me.chkPrint.Name = "chkPrint"
        Me.chkPrint.Size = New System.Drawing.Size(15, 14)
        Me.chkPrint.TabIndex = 3458
        Me.chkPrint.UseVisualStyleBackColor = True
        Me.chkPrint.Visible = False
        '
        'FrmSaleInRemark
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(607, 196)
        Me.Controls.Add(Me.PicPrinter)
        Me.Controls.Add(Me.chkPrint)
        Me.Controls.Add(Me.Button16)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.ChkTrnPrice)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmSaleInRemark"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "မှတ်ချက်ထည့်ရန်"
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        CType(Me.PicPrinter, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Button16 As Button
    Friend WithEvents txtRmk As TextBox
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents ChkTrnPrice As CheckBox
    Friend WithEvents PicPrinter As PictureBox
    Friend WithEvents chkPrint As CheckBox
End Class
