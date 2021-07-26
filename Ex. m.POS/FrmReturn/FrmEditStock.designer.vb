<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmEditStock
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmEditStock))
        Me.GrpStore = New System.Windows.Forms.GroupBox()
        Me.txtBarcode = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.cboUnit = New System.Windows.Forms.ComboBox()
        Me.Label24 = New System.Windows.Forms.Label()
        Me.CboItCatg = New System.Windows.Forms.ComboBox()
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtReorder = New System.Windows.Forms.TextBox()
        Me.txtStore = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.GrpStore.SuspendLayout()
        Me.SuspendLayout()
        '
        'GrpStore
        '
        Me.GrpStore.Controls.Add(Me.txtBarcode)
        Me.GrpStore.Controls.Add(Me.Label3)
        Me.GrpStore.Controls.Add(Me.cboUnit)
        Me.GrpStore.Controls.Add(Me.Label24)
        Me.GrpStore.Controls.Add(Me.CboItCatg)
        Me.GrpStore.Controls.Add(Me.txtName)
        Me.GrpStore.Controls.Add(Me.Label1)
        Me.GrpStore.Controls.Add(Me.txtReorder)
        Me.GrpStore.Controls.Add(Me.txtStore)
        Me.GrpStore.Controls.Add(Me.Label10)
        Me.GrpStore.Controls.Add(Me.Label14)
        Me.GrpStore.Controls.Add(Me.Label15)
        Me.GrpStore.Location = New System.Drawing.Point(8, 12)
        Me.GrpStore.Name = "GrpStore"
        Me.GrpStore.Size = New System.Drawing.Size(288, 253)
        Me.GrpStore.TabIndex = 3174
        Me.GrpStore.TabStop = False
        '
        'txtBarcode
        '
        Me.txtBarcode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBarcode.Enabled = False
        Me.txtBarcode.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBarcode.Location = New System.Drawing.Point(101, 48)
        Me.txtBarcode.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtBarcode.Name = "txtBarcode"
        Me.txtBarcode.Size = New System.Drawing.Size(181, 30)
        Me.txtBarcode.TabIndex = 3159
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(5, 53)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(56, 22)
        Me.Label3.TabIndex = 3157
        Me.Label3.Text = "Barcode"
        '
        'cboUnit
        '
        Me.cboUnit.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboUnit.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboUnit.Font = New System.Drawing.Font("Pyidaungsu", 9.0!)
        Me.cboUnit.Location = New System.Drawing.Point(101, 185)
        Me.cboUnit.Name = "cboUnit"
        Me.cboUnit.Size = New System.Drawing.Size(181, 29)
        Me.cboUnit.TabIndex = 2
        '
        'Label24
        '
        Me.Label24.AutoSize = True
        Me.Label24.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label24.Location = New System.Drawing.Point(5, 191)
        Me.Label24.Name = "Label24"
        Me.Label24.Size = New System.Drawing.Size(32, 22)
        Me.Label24.TabIndex = 3154
        Me.Label24.Text = "Unit"
        '
        'CboItCatg
        '
        Me.CboItCatg.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.CboItCatg.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.CboItCatg.Font = New System.Drawing.Font("Pyidaungsu", 9.0!)
        Me.CboItCatg.Location = New System.Drawing.Point(101, 152)
        Me.CboItCatg.Name = "CboItCatg"
        Me.CboItCatg.Size = New System.Drawing.Size(181, 29)
        Me.CboItCatg.TabIndex = 1
        '
        'txtName
        '
        Me.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtName.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtName.Location = New System.Drawing.Point(101, 82)
        Me.txtName.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtName.Multiline = True
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(181, 65)
        Me.txtName.TabIndex = 23
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(5, 86)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(43, 22)
        Me.Label1.TabIndex = 21
        Me.Label1.Text = "အမည်"
        '
        'txtReorder
        '
        Me.txtReorder.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtReorder.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtReorder.Location = New System.Drawing.Point(101, 218)
        Me.txtReorder.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtReorder.Name = "txtReorder"
        Me.txtReorder.Size = New System.Drawing.Size(181, 30)
        Me.txtReorder.TabIndex = 3
        '
        'txtStore
        '
        Me.txtStore.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtStore.Enabled = False
        Me.txtStore.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtStore.Location = New System.Drawing.Point(101, 14)
        Me.txtStore.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtStore.Name = "txtStore"
        Me.txtStore.Size = New System.Drawing.Size(181, 30)
        Me.txtStore.TabIndex = 18
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(5, 158)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(69, 22)
        Me.Label10.TabIndex = 0
        Me.Label10.Text = "အမျိုးအစား"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.Location = New System.Drawing.Point(5, 19)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(40, 22)
        Me.Label14.TabIndex = 2
        Me.Label14.Text = "နေရာ"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.Location = New System.Drawing.Point(5, 223)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(54, 22)
        Me.Label15.TabIndex = 4
        Me.Label15.Text = "Reorder"
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button1.Font = New System.Drawing.Font("Pyidaungsu", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.ForeColor = System.Drawing.Color.White
        Me.Button1.Location = New System.Drawing.Point(162, 269)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(134, 35)
        Me.Button1.TabIndex = 3175
        Me.Button1.Text = "Ok"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'FrmEditStock
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(304, 307)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.GrpStore)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmEditStock"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "အမျိုးအစား၊ Unit, Reorder ပြင်ရန်"
        Me.GrpStore.ResumeLayout(False)
        Me.GrpStore.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GrpStore As GroupBox
    Friend WithEvents txtName As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents txtReorder As TextBox
    Friend WithEvents txtStore As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents CboItCatg As ComboBox
    Friend WithEvents cboUnit As ComboBox
    Friend WithEvents Label24 As Label
    Friend WithEvents txtBarcode As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Button1 As Button
End Class
