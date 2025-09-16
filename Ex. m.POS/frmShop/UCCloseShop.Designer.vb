<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UCCloseShop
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.lblTotal = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.lblShopDate = New System.Windows.Forms.Label()
        Me.lblShop = New System.Windows.Forms.Label()
        Me.lblCounter = New System.Windows.Forms.Label()
        Me.lblCashire = New System.Windows.Forms.Label()
        Me.btnCloseShop = New System.Windows.Forms.Button()
        Me.btnLogOut = New System.Windows.Forms.Button()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.DgvUSing = New System.Windows.Forms.DataGridView()
        Me.EmployeeID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgvUSing, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblTotal
        '
        Me.lblTotal.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTotal.Font = New System.Drawing.Font("Pyidaungsu", 32.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotal.Location = New System.Drawing.Point(683, 24)
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.Size = New System.Drawing.Size(358, 63)
        Me.lblTotal.TabIndex = 3355
        Me.lblTotal.Text = "0"
        Me.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label2
        '
        Me.Label2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(790, 1)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(47, 27)
        Me.Label2.TabIndex = 3354
        Me.Label2.Text = "Total"
        '
        'lblShopDate
        '
        Me.lblShopDate.AutoSize = True
        Me.lblShopDate.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblShopDate.ForeColor = System.Drawing.Color.Blue
        Me.lblShopDate.Location = New System.Drawing.Point(19, 139)
        Me.lblShopDate.Name = "lblShopDate"
        Me.lblShopDate.Size = New System.Drawing.Size(80, 27)
        Me.lblShopDate.TabIndex = 3359
        Me.lblShopDate.Text = "30/7/2021"
        '
        'lblShop
        '
        Me.lblShop.AutoSize = True
        Me.lblShop.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblShop.ForeColor = System.Drawing.Color.Blue
        Me.lblShop.Location = New System.Drawing.Point(19, 177)
        Me.lblShop.Name = "lblShop"
        Me.lblShop.Size = New System.Drawing.Size(75, 27)
        Me.lblShop.TabIndex = 3360
        Me.lblShop.Text = "ဆိုင်ခွဲ (၁)"
        '
        'lblCounter
        '
        Me.lblCounter.AutoSize = True
        Me.lblCounter.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCounter.ForeColor = System.Drawing.Color.Blue
        Me.lblCounter.Location = New System.Drawing.Point(19, 215)
        Me.lblCounter.Name = "lblCounter"
        Me.lblCounter.Size = New System.Drawing.Size(107, 27)
        Me.lblCounter.TabIndex = 3361
        Me.lblCounter.Text = "ကောင်တာ (၁)"
        '
        'lblCashire
        '
        Me.lblCashire.AutoSize = True
        Me.lblCashire.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCashire.ForeColor = System.Drawing.Color.Blue
        Me.lblCashire.Location = New System.Drawing.Point(19, 253)
        Me.lblCashire.Name = "lblCashire"
        Me.lblCashire.Size = New System.Drawing.Size(86, 27)
        Me.lblCashire.TabIndex = 3362
        Me.lblCashire.Text = "မောင်မောင်"
        '
        'btnCloseShop
        '
        Me.btnCloseShop.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnCloseShop.BackColor = System.Drawing.Color.White
        Me.btnCloseShop.BackgroundImage = Global.Ex.m.POS.My.Resources.Resources.sale_credit_sale
        Me.btnCloseShop.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnCloseShop.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCloseShop.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCloseShop.ForeColor = System.Drawing.Color.White
        Me.btnCloseShop.Location = New System.Drawing.Point(174, 576)
        Me.btnCloseShop.Name = "btnCloseShop"
        Me.btnCloseShop.Size = New System.Drawing.Size(237, 35)
        Me.btnCloseShop.TabIndex = 3370
        Me.btnCloseShop.Text = "ဆိုင်ပိတ်မည်"
        Me.btnCloseShop.UseVisualStyleBackColor = False
        '
        'btnLogOut
        '
        Me.btnLogOut.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnLogOut.BackColor = System.Drawing.Color.White
        Me.btnLogOut.BackgroundImage = Global.Ex.m.POS.My.Resources.Resources.sale_credit_sale
        Me.btnLogOut.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnLogOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLogOut.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLogOut.ForeColor = System.Drawing.Color.White
        Me.btnLogOut.Location = New System.Drawing.Point(781, 576)
        Me.btnLogOut.Name = "btnLogOut"
        Me.btnLogOut.Size = New System.Drawing.Size(237, 35)
        Me.btnLogOut.TabIndex = 3371
        Me.btnLogOut.Text = "ထွက်ရန်"
        Me.btnLogOut.UseVisualStyleBackColor = False
        '
        'Label4
        '
        Me.Label4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Pyidaungsu", 14.25!)
        Me.Label4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label4.Location = New System.Drawing.Point(1039, 54)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(34, 33)
        Me.Label4.TabIndex = 3372
        Me.Label4.Text = "Ks"
        '
        'PictureBox1
        '
        Me.PictureBox1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PictureBox1.BackgroundImage = Global.Ex.m.POS.My.Resources.Resources.h2
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PictureBox1.Location = New System.Drawing.Point(196, 24)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(37, 37)
        Me.PictureBox1.TabIndex = 3394
        Me.PictureBox1.TabStop = False
        Me.PictureBox1.Visible = False
        '
        'DgvUSing
        '
        Me.DgvUSing.AllowUserToAddRows = False
        Me.DgvUSing.AllowUserToDeleteRows = False
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.White
        Me.DgvUSing.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.DgvUSing.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom), System.Windows.Forms.AnchorStyles)
        Me.DgvUSing.BackgroundColor = System.Drawing.Color.White
        Me.DgvUSing.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.DgvUSing.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(CType(CType(49, Byte), Integer), CType(CType(49, Byte), Integer), CType(CType(83, Byte), Integer))
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(49, Byte), Integer), CType(CType(49, Byte), Integer), CType(CType(83, Byte), Integer))
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DgvUSing.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.DgvUSing.ColumnHeadersHeight = 50
        Me.DgvUSing.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.DgvUSing.ColumnHeadersVisible = False
        Me.DgvUSing.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.EmployeeID, Me.Column4})
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.WhiteSmoke
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.White
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DgvUSing.DefaultCellStyle = DataGridViewCellStyle4
        Me.DgvUSing.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.DgvUSing.EnableHeadersVisualStyles = False
        Me.DgvUSing.GridColor = System.Drawing.Color.FromArgb(CType(CType(218, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(218, Byte), Integer))
        Me.DgvUSing.Location = New System.Drawing.Point(358, 92)
        Me.DgvUSing.Name = "DgvUSing"
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(190, Byte), Integer))
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DgvUSing.RowHeadersDefaultCellStyle = DataGridViewCellStyle5
        Me.DgvUSing.RowHeadersVisible = False
        Me.DgvUSing.RowHeadersWidth = 51
        Me.DgvUSing.RowTemplate.Height = 38
        Me.DgvUSing.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DgvUSing.Size = New System.Drawing.Size(377, 478)
        Me.DgvUSing.TabIndex = 3444
        '
        'EmployeeID
        '
        Me.EmployeeID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.EmployeeID.HeaderText = "ခေါင်းစဉ်"
        Me.EmployeeID.MinimumWidth = 6
        Me.EmployeeID.Name = "EmployeeID"
        '
        'Column4
        '
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle3.Format = "N2"
        Me.Column4.DefaultCellStyle = DataGridViewCellStyle3
        Me.Column4.HeaderText = "အသုံးစားရိတ်"
        Me.Column4.Name = "Column4"
        Me.Column4.Width = 200
        '
        'UCCloseShop
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.Controls.Add(Me.DgvUSing)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.btnLogOut)
        Me.Controls.Add(Me.btnCloseShop)
        Me.Controls.Add(Me.lblCashire)
        Me.Controls.Add(Me.lblCounter)
        Me.Controls.Add(Me.lblShop)
        Me.Controls.Add(Me.lblShopDate)
        Me.Controls.Add(Me.lblTotal)
        Me.Controls.Add(Me.Label2)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.Name = "UCCloseShop"
        Me.Size = New System.Drawing.Size(1092, 612)
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgvUSing, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblTotal As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents lblShopDate As Label
    Friend WithEvents lblShop As Label
    Friend WithEvents lblCounter As Label
    Friend WithEvents lblCashire As Label
    Friend WithEvents btnCloseShop As Button
    Friend WithEvents btnLogOut As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents DgvUSing As DataGridView
    Friend WithEvents EmployeeID As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
End Class
