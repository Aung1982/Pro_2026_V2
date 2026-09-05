<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmServiceReceiptListV2
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer
    Friend WithEvents pnlTop As Panel
    Friend WithEvents txtFind As TextBox
    Friend WithEvents cboStatus As ComboBox
    Friend WithEvents btnFind As Button
    Friend WithEvents btnRefresh As Button
    Friend WithEvents btnNewReceipt As Button
    Friend WithEvents dgv As DataGridView
    Friend WithEvents pnlDetail As Panel
    Friend WithEvents lblReceipt As Label
    Friend WithEvents lblCustomer As Label
    Friend WithEvents lblItem As Label
    Friend WithEvents lblServiceStatus As Label
    Friend WithEvents lblFinancialStatus As Label
    Friend WithEvents lblStaff As Label
    Friend WithEvents lblSale As Label
    Friend WithEvents txtRemark As TextBox
    Friend WithEvents pnlActions As Panel
    Friend WithEvents txtStatusRemark As TextBox
    Friend WithEvents btnInService As Button
    Friend WithEvents btnWaitingPart As Button
    Friend WithEvents btnReady As Button
    Friend WithEvents btnUnrepairable As Button
    Friend WithEvents btnDelivered As Button
    Friend WithEvents btnCancel As Button
    Friend WithEvents btnServiceSale As Button
    Friend WithEvents btnClose As Button
    Friend WithEvents lblCount As Label

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then components.Dispose()
        MyBase.Dispose(disposing)
    End Sub

    Private Sub InitializeComponent()
        Me.pnlTop = New Panel()
        Me.txtFind = New TextBox()
        Me.cboStatus = New ComboBox()
        Me.btnFind = New Button()
        Me.btnRefresh = New Button()
        Me.btnNewReceipt = New Button()
        Me.dgv = New DataGridView()
        Me.pnlDetail = New Panel()
        Me.lblReceipt = New Label()
        Me.lblCustomer = New Label()
        Me.lblItem = New Label()
        Me.lblServiceStatus = New Label()
        Me.lblFinancialStatus = New Label()
        Me.lblStaff = New Label()
        Me.lblSale = New Label()
        Me.txtRemark = New TextBox()
        Me.pnlActions = New Panel()
        Me.txtStatusRemark = New TextBox()
        Me.btnInService = New Button()
        Me.btnWaitingPart = New Button()
        Me.btnReady = New Button()
        Me.btnUnrepairable = New Button()
        Me.btnDelivered = New Button()
        Me.btnCancel = New Button()
        Me.btnServiceSale = New Button()
        Me.btnClose = New Button()
        Me.lblCount = New Label()
        CType(Me.dgv, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()

        Me.Text = "Service Receipt V2 - List"
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Size = New Drawing.Size(1380, 780)
        Me.MinimumSize = New Drawing.Size(1150, 650)

        Me.pnlTop.Dock = DockStyle.Top
        Me.pnlTop.Height = 60
        Me.Controls.Add(Me.pnlTop)

        Me.txtFind.Location = New Drawing.Point(15, 18)
        Me.txtFind.Size = New Drawing.Size(300, 27)
        Me.pnlTop.Controls.Add(Me.txtFind)

        Me.cboStatus.DropDownStyle = ComboBoxStyle.DropDownList
        Me.cboStatus.Location = New Drawing.Point(325, 18)
        Me.cboStatus.Size = New Drawing.Size(150, 27)
        Me.pnlTop.Controls.Add(Me.cboStatus)

        Me.btnFind.Text = "Search"
        Me.btnFind.Location = New Drawing.Point(485, 15)
        Me.btnFind.Size = New Drawing.Size(90, 32)
        Me.pnlTop.Controls.Add(Me.btnFind)

        Me.btnRefresh.Text = "Refresh"
        Me.btnRefresh.Location = New Drawing.Point(580, 15)
        Me.btnRefresh.Size = New Drawing.Size(90, 32)
        Me.pnlTop.Controls.Add(Me.btnRefresh)

        Me.btnNewReceipt.Text = "New Receipt"
        Me.btnNewReceipt.Location = New Drawing.Point(675, 15)
        Me.btnNewReceipt.Size = New Drawing.Size(110, 32)
        Me.pnlTop.Controls.Add(Me.btnNewReceipt)

        Me.lblCount.AutoSize = True
        Me.lblCount.Location = New Drawing.Point(805, 22)
        Me.lblCount.Text = "Total: 0"
        Me.pnlTop.Controls.Add(Me.lblCount)

        Me.dgv.Dock = DockStyle.Fill
        Me.dgv.ReadOnly = True
        Me.dgv.AllowUserToAddRows = False
        Me.dgv.AllowUserToDeleteRows = False
        Me.dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        Me.dgv.MultiSelect = False
        Me.dgv.AutoGenerateColumns = True
        Me.dgv.RowHeadersVisible = False
        Me.Controls.Add(Me.dgv)

        Me.pnlDetail.Dock = DockStyle.Right
        Me.pnlDetail.Width = 310
        Me.pnlDetail.Padding = New Padding(12)
        Me.Controls.Add(Me.pnlDetail)

        AddCaption(Me.pnlDetail, "Receipt", 15, 15)
        SetupValue(Me.lblReceipt, 15, 35)
        AddCaption(Me.pnlDetail, "Customer", 15, 70)
        SetupValue(Me.lblCustomer, 15, 90)
        AddCaption(Me.pnlDetail, "Item", 15, 125)
        SetupValue(Me.lblItem, 15, 145)
        AddCaption(Me.pnlDetail, "Service Status", 15, 180)
        SetupValue(Me.lblServiceStatus, 15, 200)
        AddCaption(Me.pnlDetail, "Financial Status", 155, 180)
        SetupValue(Me.lblFinancialStatus, 155, 200)
        AddCaption(Me.pnlDetail, "Staff", 15, 235)
        SetupValue(Me.lblStaff, 15, 255)
        AddCaption(Me.pnlDetail, "Sale", 15, 290)
        SetupValue(Me.lblSale, 15, 310)
        AddCaption(Me.pnlDetail, "Remark", 15, 345)
        Me.txtRemark.Location = New Drawing.Point(15, 365)
        Me.txtRemark.Size = New Drawing.Size(275, 70)
        Me.txtRemark.Multiline = True
        Me.txtRemark.ReadOnly = True
        Me.pnlDetail.Controls.Add(Me.txtRemark)

        Me.pnlActions.Dock = DockStyle.Bottom
        Me.pnlActions.Height = 105
        Me.Controls.Add(Me.pnlActions)

        Me.txtStatusRemark.Location = New Drawing.Point(15, 12)
        Me.txtStatusRemark.Size = New Drawing.Size(320, 27)
        Me.pnlActions.Controls.Add(Me.txtStatusRemark)

        SetupButton(Me.btnInService, "In Service", 350, 10, 95)
        SetupButton(Me.btnWaitingPart, "Waiting Part", 450, 10, 105)
        SetupButton(Me.btnReady, "Ready", 560, 10, 85)
        SetupButton(Me.btnUnrepairable, "Unrepairable", 650, 10, 110)
        SetupButton(Me.btnDelivered, "Delivered", 765, 10, 95)
        SetupButton(Me.btnCancel, "Cancel", 865, 10, 85)
        SetupButton(Me.btnServiceSale, "Service Sale", 955, 10, 110)
        SetupButton(Me.btnClose, "Close", 1070, 10, 85)

        CType(Me.dgv, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub

    Private Sub AddCaption(parent As Control, text As String, x As Integer, y As Integer)
        Dim l As New Label()
        l.Text = text
        l.AutoSize = True
        l.Location = New Drawing.Point(x, y)
        parent.Controls.Add(l)
    End Sub

    Private Sub SetupValue(label As Label, x As Integer, y As Integer)
        label.AutoSize = True
        label.Text = "-"
        label.Font = New Drawing.Font(label.Font, Drawing.FontStyle.Bold)
        label.Location = New Drawing.Point(x, y)
        Me.pnlDetail.Controls.Add(label)
    End Sub

    Private Sub SetupButton(button As Button, text As String, x As Integer, y As Integer, width As Integer)
        button.Text = text
        button.Location = New Drawing.Point(x, y)
        button.Size = New Drawing.Size(width, 32)
        Me.pnlActions.Controls.Add(button)
    End Sub
End Class
