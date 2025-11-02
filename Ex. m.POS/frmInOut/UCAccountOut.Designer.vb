<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class UCAccountOut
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(UCAccountOut))
        Me.lblCashBook = New System.Windows.Forms.Label()
        Me.lblFix = New System.Windows.Forms.Label()
        Me.PrintPreviewDialog1 = New System.Windows.Forms.PrintPreviewDialog()
        Me.imgFix = New System.Windows.Forms.PictureBox()
        Me.imgCashBook = New System.Windows.Forms.PictureBox()
        Me.btnOption = New System.Windows.Forms.PictureBox()
        Me.lblCredit = New System.Windows.Forms.Label()
        Me.btnCredit = New System.Windows.Forms.PictureBox()
        Me.lblCA = New System.Windows.Forms.Label()
        Me.btnCA = New System.Windows.Forms.PictureBox()
        CType(Me.imgFix, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgCashBook, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnOption, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnCredit, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnCA, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblCashBook
        '
        Me.lblCashBook.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblCashBook.AutoSize = True
        Me.lblCashBook.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblCashBook.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCashBook.ForeColor = System.Drawing.Color.White
        Me.lblCashBook.Location = New System.Drawing.Point(869, 14)
        Me.lblCashBook.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblCashBook.Name = "lblCashBook"
        Me.lblCashBook.Size = New System.Drawing.Size(75, 26)
        Me.lblCashBook.TabIndex = 3329
        Me.lblCashBook.Text = "CashBook"
        '
        'lblFix
        '
        Me.lblFix.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblFix.AutoSize = True
        Me.lblFix.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblFix.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblFix.ForeColor = System.Drawing.Color.White
        Me.lblFix.Location = New System.Drawing.Point(989, 14)
        Me.lblFix.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblFix.Name = "lblFix"
        Me.lblFix.Size = New System.Drawing.Size(54, 26)
        Me.lblFix.TabIndex = 3327
        Me.lblFix.Text = "Ledger"
        '
        'PrintPreviewDialog1
        '
        Me.PrintPreviewDialog1.AutoScrollMargin = New System.Drawing.Size(0, 0)
        Me.PrintPreviewDialog1.AutoScrollMinSize = New System.Drawing.Size(0, 0)
        Me.PrintPreviewDialog1.ClientSize = New System.Drawing.Size(400, 300)
        Me.PrintPreviewDialog1.Enabled = True
        Me.PrintPreviewDialog1.Icon = CType(resources.GetObject("PrintPreviewDialog1.Icon"), System.Drawing.Icon)
        Me.PrintPreviewDialog1.Name = "PrintPreviewDialog1"
        Me.PrintPreviewDialog1.Visible = False
        '
        'imgFix
        '
        Me.imgFix.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.imgFix.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.sale_select2
        Me.imgFix.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.imgFix.Location = New System.Drawing.Point(979, 43)
        Me.imgFix.Margin = New System.Windows.Forms.Padding(2, 4, 2, 4)
        Me.imgFix.Name = "imgFix"
        Me.imgFix.Size = New System.Drawing.Size(75, 11)
        Me.imgFix.TabIndex = 3333
        Me.imgFix.TabStop = False
        '
        'imgCashBook
        '
        Me.imgCashBook.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.imgCashBook.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.sale_select2
        Me.imgCashBook.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.imgCashBook.Location = New System.Drawing.Point(870, 43)
        Me.imgCashBook.Margin = New System.Windows.Forms.Padding(2, 4, 2, 4)
        Me.imgCashBook.Name = "imgCashBook"
        Me.imgCashBook.Size = New System.Drawing.Size(75, 11)
        Me.imgCashBook.TabIndex = 3332
        Me.imgCashBook.TabStop = False
        '
        'btnOption
        '
        Me.btnOption.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.enter_img
        Me.btnOption.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnOption.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnOption.Enabled = False
        Me.btnOption.Location = New System.Drawing.Point(106, 12)
        Me.btnOption.Margin = New System.Windows.Forms.Padding(2, 4, 2, 4)
        Me.btnOption.Name = "btnOption"
        Me.btnOption.Size = New System.Drawing.Size(45, 45)
        Me.btnOption.TabIndex = 3331
        Me.btnOption.TabStop = False
        '
        'lblCredit
        '
        Me.lblCredit.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblCredit.AutoSize = True
        Me.lblCredit.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblCredit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCredit.ForeColor = System.Drawing.Color.White
        Me.lblCredit.Location = New System.Drawing.Point(1089, 14)
        Me.lblCredit.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblCredit.Name = "lblCredit"
        Me.lblCredit.Size = New System.Drawing.Size(58, 26)
        Me.lblCredit.TabIndex = 3334
        Me.lblCredit.Text = "အကြွေး"
        '
        'btnCredit
        '
        Me.btnCredit.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnCredit.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.sale_select2
        Me.btnCredit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnCredit.Location = New System.Drawing.Point(1082, 43)
        Me.btnCredit.Margin = New System.Windows.Forms.Padding(2, 4, 2, 4)
        Me.btnCredit.Name = "btnCredit"
        Me.btnCredit.Size = New System.Drawing.Size(75, 11)
        Me.btnCredit.TabIndex = 3335
        Me.btnCredit.TabStop = False
        '
        'lblCA
        '
        Me.lblCA.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblCA.AutoSize = True
        Me.lblCA.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblCA.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCA.ForeColor = System.Drawing.Color.White
        Me.lblCA.Location = New System.Drawing.Point(1173, 14)
        Me.lblCA.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblCA.Name = "lblCA"
        Me.lblCA.Size = New System.Drawing.Size(98, 26)
        Me.lblCA.TabIndex = 3336
        Me.lblCA.Text = "Cash Account"
        '
        'btnCA
        '
        Me.btnCA.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnCA.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.sale_select2
        Me.btnCA.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnCA.Location = New System.Drawing.Point(1185, 43)
        Me.btnCA.Margin = New System.Windows.Forms.Padding(2, 4, 2, 4)
        Me.btnCA.Name = "btnCA"
        Me.btnCA.Size = New System.Drawing.Size(75, 11)
        Me.btnCA.TabIndex = 3337
        Me.btnCA.TabStop = False
        '
        'UCAccountOut
        '
        Me.AccessibleDescription = " "
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Controls.Add(Me.lblCA)
        Me.Controls.Add(Me.btnCA)
        Me.Controls.Add(Me.lblCredit)
        Me.Controls.Add(Me.btnCredit)
        Me.Controls.Add(Me.lblCashBook)
        Me.Controls.Add(Me.lblFix)
        Me.Controls.Add(Me.imgFix)
        Me.Controls.Add(Me.imgCashBook)
        Me.Controls.Add(Me.btnOption)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(2, 4, 2, 4)
        Me.Name = "UCAccountOut"
        Me.Size = New System.Drawing.Size(1280, 65)
        CType(Me.imgFix, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgCashBook, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnOption, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnCredit, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnCA, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblCashBook As Label
    Friend WithEvents lblFix As Label
    Friend WithEvents PrintPreviewDialog1 As PrintPreviewDialog
    Friend WithEvents imgFix As PictureBox
    Friend WithEvents imgCashBook As PictureBox
    Friend WithEvents btnOption As PictureBox
    Friend WithEvents lblCredit As Label
    Friend WithEvents btnCredit As PictureBox
    Friend WithEvents lblCA As Label
    Friend WithEvents btnCA As PictureBox
End Class
