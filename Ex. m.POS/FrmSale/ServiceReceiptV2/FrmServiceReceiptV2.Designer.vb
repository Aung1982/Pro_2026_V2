Imports System.Windows.Forms
Imports System.Drawing

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmServiceReceiptV2
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private Sub InitializeComponent()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.grpHeader = New System.Windows.Forms.GroupBox()
        Me.txtCustomerAddress = New System.Windows.Forms.TextBox()
        Me.txtCustomerPhone = New System.Windows.Forms.TextBox()
        Me.cboCustomer = New System.Windows.Forms.ComboBox()
        Me.cboAssignedStaff = New System.Windows.Forms.ComboBox()
        Me.dtpExpectedDate = New System.Windows.Forms.DateTimePicker()
        Me.dtpReceiptDate = New System.Windows.Forms.DateTimePicker()
        Me.txtReceiptNo = New System.Windows.Forms.TextBox()
        Me.txtHeaderRemark = New System.Windows.Forms.TextBox()
        Me.lblCustomerAddress = New System.Windows.Forms.Label()
        Me.lblCustomerPhone = New System.Windows.Forms.Label()
        Me.lblCustomer = New System.Windows.Forms.Label()
        Me.lblAssignedStaff = New System.Windows.Forms.Label()
        Me.lblExpectedDate = New System.Windows.Forms.Label()
        Me.lblReceiptDate = New System.Windows.Forms.Label()
        Me.lblReceiptNo = New System.Windows.Forms.Label()
        Me.lblHeaderRemark = New System.Windows.Forms.Label()
        Me.grpItem = New System.Windows.Forms.GroupBox()
        Me.nudQty = New System.Windows.Forms.NumericUpDown()
        Me.txtCustomerRemark = New System.Windows.Forms.TextBox()
        Me.txtPhysicalCondition = New System.Windows.Forms.TextBox()
        Me.txtAccessories = New System.Windows.Forms.TextBox()
        Me.txtProblem = New System.Windows.Forms.TextBox()
        Me.txtIMEI2 = New System.Windows.Forms.TextBox()
        Me.txtIMEI1 = New System.Windows.Forms.TextBox()
        Me.txtSerialNo = New System.Windows.Forms.TextBox()
        Me.txtColor = New System.Windows.Forms.TextBox()
        Me.txtModel = New System.Windows.Forms.TextBox()
        Me.txtBrand = New System.Windows.Forms.TextBox()
        Me.txtDeviceType = New System.Windows.Forms.TextBox()
        Me.txtItemName = New System.Windows.Forms.TextBox()
        Me.btnAddItem = New System.Windows.Forms.Button()
        Me.lblCustomerRemark = New System.Windows.Forms.Label()
        Me.lblPhysicalCondition = New System.Windows.Forms.Label()
        Me.lblAccessories = New System.Windows.Forms.Label()
        Me.lblProblem = New System.Windows.Forms.Label()
        Me.lblQty = New System.Windows.Forms.Label()
        Me.lblIMEI2 = New System.Windows.Forms.Label()
        Me.lblIMEI1 = New System.Windows.Forms.Label()
        Me.lblSerialNo = New System.Windows.Forms.Label()
        Me.lblColor = New System.Windows.Forms.Label()
        Me.lblModel = New System.Windows.Forms.Label()
        Me.lblBrand = New System.Windows.Forms.Label()
        Me.lblDeviceType = New System.Windows.Forms.Label()
        Me.lblItemName = New System.Windows.Forms.Label()
        Me.dgvItems = New System.Windows.Forms.DataGridView()
        Me.btnRemoveItem = New System.Windows.Forms.Button()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.grpHeader.SuspendLayout()
        Me.grpItem.SuspendLayout()
        CType(Me.nudQty, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvItems, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        ' lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.Location = New System.Drawing.Point(18, 12)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(250, 32)
        Me.lblTitle.Text = "Service Receipt V2"
        '
        ' grpHeader
        '
        Me.grpHeader.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.grpHeader.Controls.Add(Me.txtCustomerAddress)
        Me.grpHeader.Controls.Add(Me.txtCustomerPhone)
        Me.grpHeader.Controls.Add(Me.cboCustomer)
        Me.grpHeader.Controls.Add(Me.cboAssignedStaff)
        Me.grpHeader.Controls.Add(Me.dtpExpectedDate)
        Me.grpHeader.Controls.Add(Me.dtpReceiptDate)
        Me.grpHeader.Controls.Add(Me.txtReceiptNo)
        Me.grpHeader.Controls.Add(Me.txtHeaderRemark)
        Me.grpHeader.Controls.Add(Me.lblCustomerAddress)
        Me.grpHeader.Controls.Add(Me.lblCustomerPhone)
        Me.grpHeader.Controls.Add(Me.lblCustomer)
        Me.grpHeader.Controls.Add(Me.lblAssignedStaff)
        Me.grpHeader.Controls.Add(Me.lblExpectedDate)
        Me.grpHeader.Controls.Add(Me.lblReceiptDate)
        Me.grpHeader.Controls.Add(Me.lblReceiptNo)
        Me.grpHeader.Controls.Add(Me.lblHeaderRemark)
        Me.grpHeader.Location = New System.Drawing.Point(20, 55)
        Me.grpHeader.Name = "grpHeader"
        Me.grpHeader.Size = New System.Drawing.Size(1160, 175)
        Me.grpHeader.TabStop = False
        Me.grpHeader.Text = "Receipt Header"
        '
        ' header controls
        '
        Me.lblReceiptNo.SetBounds(18, 30, 90, 25)
        Me.lblReceiptNo.Text = "Receipt No"
        Me.txtReceiptNo.SetBounds(110, 27, 230, 28)
        Me.lblReceiptDate.SetBounds(365, 30, 90, 25)
        Me.lblReceiptDate.Text = "Receipt Date"
        Me.dtpReceiptDate.SetBounds(455, 27, 220, 28)
        Me.dtpReceiptDate.CustomFormat = "yyyy-MM-dd HH:mm"
        Me.dtpReceiptDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.lblExpectedDate.SetBounds(700, 30, 95, 25)
        Me.lblExpectedDate.Text = "Expected Date"
        Me.dtpExpectedDate.SetBounds(800, 27, 220, 28)
        Me.dtpExpectedDate.CustomFormat = "yyyy-MM-dd HH:mm"
        Me.dtpExpectedDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpExpectedDate.ShowCheckBox = True
        Me.dtpExpectedDate.Checked = False
        Me.lblCustomer.SetBounds(18, 70, 90, 25)
        Me.lblCustomer.Text = "Customer"
        Me.cboCustomer.SetBounds(110, 67, 230, 28)
        Me.cboCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown
        Me.lblCustomerPhone.SetBounds(365, 70, 90, 25)
        Me.lblCustomerPhone.Text = "Phone"
        Me.txtCustomerPhone.SetBounds(455, 67, 220, 28)
        Me.lblCustomerAddress.SetBounds(700, 70, 90, 25)
        Me.lblCustomerAddress.Text = "Address"
        Me.txtCustomerAddress.SetBounds(800, 67, 330, 28)
        Me.lblAssignedStaff.SetBounds(18, 110, 90, 25)
        Me.lblAssignedStaff.Text = "Staff"
        Me.cboAssignedStaff.SetBounds(110, 107, 230, 28)
        Me.cboAssignedStaff.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown
        Me.lblHeaderRemark.SetBounds(365, 110, 90, 25)
        Me.lblHeaderRemark.Text = "Remark"
        Me.txtHeaderRemark.SetBounds(455, 107, 675, 45)
        Me.txtHeaderRemark.Multiline = True
        '
        ' grpItem
        '
        Me.grpItem.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.grpItem.Controls.Add(Me.nudQty)
        Me.grpItem.Controls.Add(Me.txtCustomerRemark)
        Me.grpItem.Controls.Add(Me.txtPhysicalCondition)
        Me.grpItem.Controls.Add(Me.txtAccessories)
        Me.grpItem.Controls.Add(Me.txtProblem)
        Me.grpItem.Controls.Add(Me.txtIMEI2)
        Me.grpItem.Controls.Add(Me.txtIMEI1)
        Me.grpItem.Controls.Add(Me.txtSerialNo)
        Me.grpItem.Controls.Add(Me.txtColor)
        Me.grpItem.Controls.Add(Me.txtModel)
        Me.grpItem.Controls.Add(Me.txtBrand)
        Me.grpItem.Controls.Add(Me.txtDeviceType)
        Me.grpItem.Controls.Add(Me.txtItemName)
        Me.grpItem.Controls.Add(Me.btnAddItem)
        Me.grpItem.Controls.Add(Me.lblCustomerRemark)
        Me.grpItem.Controls.Add(Me.lblPhysicalCondition)
        Me.grpItem.Controls.Add(Me.lblAccessories)
        Me.grpItem.Controls.Add(Me.lblProblem)
        Me.grpItem.Controls.Add(Me.lblQty)
        Me.grpItem.Controls.Add(Me.lblIMEI2)
        Me.grpItem.Controls.Add(Me.lblIMEI1)
        Me.grpItem.Controls.Add(Me.lblSerialNo)
        Me.grpItem.Controls.Add(Me.lblColor)
        Me.grpItem.Controls.Add(Me.lblModel)
        Me.grpItem.Controls.Add(Me.lblBrand)
        Me.grpItem.Controls.Add(Me.lblDeviceType)
        Me.grpItem.Controls.Add(Me.lblItemName)
        Me.grpItem.Location = New System.Drawing.Point(20, 240)
        Me.grpItem.Name = "grpItem"
        Me.grpItem.Size = New System.Drawing.Size(1160, 235)
        Me.grpItem.TabStop = False
        Me.grpItem.Text = "Received Item"
        '
        ' row 1
        '
        Me.lblItemName.SetBounds(18, 30, 75, 25) : Me.lblItemName.Text = "Item Name"
        Me.txtItemName.SetBounds(95, 27, 190, 28)
        Me.lblDeviceType.SetBounds(300, 30, 82, 25) : Me.lblDeviceType.Text = "Device Type"
        Me.txtDeviceType.SetBounds(385, 27, 150, 28)
        Me.lblBrand.SetBounds(550, 30, 50, 25) : Me.lblBrand.Text = "Brand"
        Me.txtBrand.SetBounds(600, 27, 125, 28)
        Me.lblModel.SetBounds(740, 30, 50, 25) : Me.lblModel.Text = "Model"
        Me.txtModel.SetBounds(790, 27, 125, 28)
        Me.lblColor.SetBounds(930, 30, 45, 25) : Me.lblColor.Text = "Color"
        Me.txtColor.SetBounds(975, 27, 155, 28)
        '
        ' row 2
        '
        Me.lblSerialNo.SetBounds(18, 70, 75, 25) : Me.lblSerialNo.Text = "Serial No"
        Me.txtSerialNo.SetBounds(95, 67, 190, 28)
        Me.lblIMEI1.SetBounds(300, 70, 50, 25) : Me.lblIMEI1.Text = "IMEI 1"
        Me.txtIMEI1.SetBounds(350, 67, 185, 28)
        Me.lblIMEI2.SetBounds(550, 70, 50, 25) : Me.lblIMEI2.Text = "IMEI 2"
        Me.txtIMEI2.SetBounds(600, 67, 185, 28)
        Me.lblQty.SetBounds(800, 70, 40, 25) : Me.lblQty.Text = "Qty"
        Me.nudQty.SetBounds(840, 67, 75, 28)
        Me.nudQty.DecimalPlaces = 2
        Me.nudQty.Minimum = 0.01D
        Me.nudQty.Maximum = 999999D
        Me.nudQty.Value = 1D
        '
        ' row 3
        '
        Me.lblProblem.SetBounds(18, 110, 75, 25) : Me.lblProblem.Text = "Problem"
        Me.txtProblem.SetBounds(95, 107, 440, 45) : Me.txtProblem.Multiline = True
        Me.lblAccessories.SetBounds(550, 110, 80, 25) : Me.lblAccessories.Text = "Accessories"
        Me.txtAccessories.SetBounds(635, 107, 495, 45) : Me.txtAccessories.Multiline = True
        '
        ' row 4
        '
        Me.lblPhysicalCondition.SetBounds(18, 165, 115, 25) : Me.lblPhysicalCondition.Text = "Physical Condition"
        Me.txtPhysicalCondition.SetBounds(135, 162, 400, 45) : Me.txtPhysicalCondition.Multiline = True
        Me.lblCustomerRemark.SetBounds(550, 165, 110, 25) : Me.lblCustomerRemark.Text = "Customer Remark"
        Me.txtCustomerRemark.SetBounds(665, 162, 350, 45) : Me.txtCustomerRemark.Multiline = True
        Me.btnAddItem.SetBounds(1025, 162, 105, 45)
        Me.btnAddItem.Text = "Add Item"
        '
        ' dgvItems
        '
        Me.dgvItems.AllowUserToAddRows = False
        Me.dgvItems.AllowUserToDeleteRows = False
        Me.dgvItems.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells
        Me.dgvItems.Location = New System.Drawing.Point(20, 485)
        Me.dgvItems.MultiSelect = False
        Me.dgvItems.Name = "dgvItems"
        Me.dgvItems.ReadOnly = True
        Me.dgvItems.RowHeadersVisible = False
        Me.dgvItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvItems.Size = New System.Drawing.Size(1160, 220)
        '
        ' buttons/status
        '
        Me.btnRemoveItem.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnRemoveItem.SetBounds(20, 718, 120, 40)
        Me.btnRemoveItem.Text = "Remove Item"
        Me.lblStatus.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblStatus.SetBounds(155, 728, 480, 25)
        Me.lblStatus.Text = "Ready"
        Me.btnSave.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnSave.SetBounds(930, 718, 120, 40)
        Me.btnSave.Text = "Save Receipt"
        Me.btnClose.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnClose.SetBounds(1060, 718, 120, 40)
        Me.btnClose.Text = "Close"
        '
        ' FrmServiceReceiptV2
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1200, 775)
        Me.Controls.Add(Me.lblStatus)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.btnRemoveItem)
        Me.Controls.Add(Me.dgvItems)
        Me.Controls.Add(Me.grpItem)
        Me.Controls.Add(Me.grpHeader)
        Me.Controls.Add(Me.lblTitle)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.MinimumSize = New System.Drawing.Size(1050, 700)
        Me.Name = "FrmServiceReceiptV2"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Service Receipt V2"
        Me.grpHeader.ResumeLayout(False)
        Me.grpHeader.PerformLayout()
        Me.grpItem.ResumeLayout(False)
        Me.grpItem.PerformLayout()
        CType(Me.nudQty, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvItems, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents grpHeader As GroupBox
    Friend WithEvents txtReceiptNo As TextBox
    Friend WithEvents dtpReceiptDate As DateTimePicker
    Friend WithEvents dtpExpectedDate As DateTimePicker
    Friend WithEvents cboCustomer As ComboBox
    Friend WithEvents txtCustomerPhone As TextBox
    Friend WithEvents txtCustomerAddress As TextBox
    Friend WithEvents cboAssignedStaff As ComboBox
    Friend WithEvents txtHeaderRemark As TextBox
    Friend WithEvents lblReceiptNo As Label
    Friend WithEvents lblReceiptDate As Label
    Friend WithEvents lblExpectedDate As Label
    Friend WithEvents lblCustomer As Label
    Friend WithEvents lblCustomerPhone As Label
    Friend WithEvents lblCustomerAddress As Label
    Friend WithEvents lblAssignedStaff As Label
    Friend WithEvents lblHeaderRemark As Label
    Friend WithEvents grpItem As GroupBox
    Friend WithEvents txtItemName As TextBox
    Friend WithEvents txtDeviceType As TextBox
    Friend WithEvents txtBrand As TextBox
    Friend WithEvents txtModel As TextBox
    Friend WithEvents txtColor As TextBox
    Friend WithEvents txtSerialNo As TextBox
    Friend WithEvents txtIMEI1 As TextBox
    Friend WithEvents txtIMEI2 As TextBox
    Friend WithEvents nudQty As NumericUpDown
    Friend WithEvents txtProblem As TextBox
    Friend WithEvents txtAccessories As TextBox
    Friend WithEvents txtPhysicalCondition As TextBox
    Friend WithEvents txtCustomerRemark As TextBox
    Friend WithEvents btnAddItem As Button
    Friend WithEvents lblItemName As Label
    Friend WithEvents lblDeviceType As Label
    Friend WithEvents lblBrand As Label
    Friend WithEvents lblModel As Label
    Friend WithEvents lblColor As Label
    Friend WithEvents lblSerialNo As Label
    Friend WithEvents lblIMEI1 As Label
    Friend WithEvents lblIMEI2 As Label
    Friend WithEvents lblQty As Label
    Friend WithEvents lblProblem As Label
    Friend WithEvents lblAccessories As Label
    Friend WithEvents lblPhysicalCondition As Label
    Friend WithEvents lblCustomerRemark As Label
    Friend WithEvents dgvItems As DataGridView
    Friend WithEvents btnRemoveItem As Button
    Friend WithEvents btnSave As Button
    Friend WithEvents btnClose As Button
    Friend WithEvents lblStatus As Label
End Class
