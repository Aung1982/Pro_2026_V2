Imports System.ComponentModel
Imports System.Data
Imports System.Data.SQLite
Imports System.Linq

Public Class FrmServiceReceiptV2

    Private ReadOnly _items As New BindingList(Of ServiceReceiptV2ItemRequest)()
    Private _isSaving As Boolean
    Private _isLoadingLookup As Boolean
    Private _clientRequestId As Guid = Guid.NewGuid()

    Public Property TenantKey As String
    Public Property StoreName As String
    Public Property LoginUser As String
    Public Property DeviceName As String = "Pc"
    Public Property CustomerId As Integer?
    Public Property ParentServiceReceiptId As Long?
    Public Property ReworkReason As String

    Public Event ReceiptSaved(serviceReceiptId As Long, receiptNo As String)

    Public Sub New()
        InitializeComponent()

        dgvItems.AutoGenerateColumns = True
        dgvItems.DataSource = _items
    End Sub

    Private Sub FrmServiceReceiptV2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            _isLoadingLookup = True

            If String.IsNullOrWhiteSpace(txtReceiptNo.Text) Then
                txtReceiptNo.Text = GenerateReceiptNo()
            End If

            dtpReceiptDate.Value = DateTime.Now
            dtpExpectedDate.Checked = False

            ' Use current POS login/session values by default.
            If String.IsNullOrWhiteSpace(TenantKey) Then TenantKey = RegKey
            If String.IsNullOrWhiteSpace(StoreName) Then StoreName = LoginStore
            If String.IsNullOrWhiteSpace(LoginUser) Then LoginUser = RegAcNo

            LoadCustomers()
            LoadStaff()

            lblStatus.Text = "New Receipt - RECEIVED / UNBILLED"

        Catch ex As Exception
            MessageBox.Show(
                "Service Receipt form load error." & Environment.NewLine & ex.Message,
                "Service Receipt V2",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)
        Finally
            _isLoadingLookup = False
        End Try
    End Sub

    ' ============================================================
    ' LOOKUP - CUSTOMER
    ' Source: local SQLite TblCProfile
    ' V2 rule: CustomerId + snapshot values are sent to API.
    ' ============================================================
    Private Sub LoadCustomers()
        Dim dt As New DataTable()

        Using da As New SQLiteDataAdapter(
            "SELECT AID, CName, PhNo, Address " &
            "FROM TblCProfile " &
            "ORDER BY CName", con_off)

            da.Fill(dt)
        End Using

        Dim blankRow As DataRow = dt.NewRow()
        blankRow("AID") = 0
        blankRow("CName") = ""
        blankRow("PhNo") = ""
        blankRow("Address") = ""
        dt.Rows.InsertAt(blankRow, 0)

        cboCustomer.DataSource = Nothing
        cboCustomer.DisplayMember = "CName"
        cboCustomer.ValueMember = "AID"
        cboCustomer.DataSource = dt
        cboCustomer.SelectedIndex = 0

        CustomerId = Nothing
        txtCustomerPhone.Clear()
        txtCustomerAddress.Clear()
    End Sub

    ' ============================================================
    ' LOOKUP - STAFF
    ' Source: local SQLite TblStaff
    ' ============================================================
    Private Sub LoadStaff()
        Dim dt As New DataTable()

        Using da As New SQLiteDataAdapter(
            "SELECT Staff FROM TblStaff " &
            "WHERE IFNULL(Staff,'') <> '' " &
            "ORDER BY Staff", con_off)

            da.Fill(dt)
        End Using

        Dim blankRow As DataRow = dt.NewRow()
        blankRow("Staff") = ""
        dt.Rows.InsertAt(blankRow, 0)

        cboAssignedStaff.DataSource = Nothing
        cboAssignedStaff.DisplayMember = "Staff"
        cboAssignedStaff.ValueMember = "Staff"
        cboAssignedStaff.DataSource = dt
        cboAssignedStaff.SelectedIndex = 0
    End Sub

    ' Optional injection methods - retained for compatibility/testing.
    Public Sub SetCustomers(customers As IEnumerable(Of ServiceReceiptCustomerOption))
        Dim list = If(customers, Enumerable.Empty(Of ServiceReceiptCustomerOption)()).ToList()

        cboCustomer.DataSource = Nothing
        cboCustomer.DisplayMember = NameOf(ServiceReceiptCustomerOption.Name)
        cboCustomer.ValueMember = NameOf(ServiceReceiptCustomerOption.Id)
        cboCustomer.DataSource = list
    End Sub

    Public Sub SetStaff(staffNames As IEnumerable(Of String))
        cboAssignedStaff.DataSource = Nothing
        cboAssignedStaff.DataSource = If(staffNames, Enumerable.Empty(Of String)()).
            Where(Function(x) Not String.IsNullOrWhiteSpace(x)).
            Distinct().
            OrderBy(Function(x) x).
            ToList()
    End Sub

    Private Sub cboCustomer_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboCustomer.SelectedIndexChanged
        Try
            If cboCustomer.SelectedItem Is Nothing Then
                ClearCustomerSelection()
                Return
            End If

            ' Normal runtime path: SQLite DataTable/DataRowView
            Dim rowView As DataRowView = TryCast(cboCustomer.SelectedItem, DataRowView)
            If rowView IsNot Nothing Then
                Dim id As Integer = 0
                Integer.TryParse(Convert.ToString(rowView("AID")), id)

                CustomerId = If(id > 0, CType(id, Integer?), Nothing)
                txtCustomerPhone.Text = Convert.ToString(rowView("PhNo"))
                txtCustomerAddress.Text = Convert.ToString(rowView("Address"))
                Return
            End If

            ' Compatibility/testing path: ServiceReceiptCustomerOption
            Dim selected = TryCast(cboCustomer.SelectedItem, ServiceReceiptCustomerOption)
            If selected IsNot Nothing Then
                CustomerId = If(selected.Id > 0, CType(selected.Id, Integer?), Nothing)
                txtCustomerPhone.Text = If(selected.Phone, "")
                txtCustomerAddress.Text = If(selected.Address, "")
                Return
            End If

            ClearCustomerSelection()

        Catch
            If Not _isLoadingLookup Then
                ClearCustomerSelection()
            End If
        End Try
    End Sub

    Private Sub ClearCustomerSelection()
        CustomerId = Nothing
        txtCustomerPhone.Clear()
        txtCustomerAddress.Clear()
    End Sub

    ' ============================================================
    ' RECEIVED ITEM ENTRY
    ' ============================================================
    Private Sub btnAddItem_Click(sender As Object, e As EventArgs) Handles btnAddItem.Click
        If String.IsNullOrWhiteSpace(txtItemName.Text) Then
            MessageBox.Show("Item Name ထည့်ပါ။", "Service Receipt V2", MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtItemName.Focus()
            Return
        End If

        If nudQty.Value <= 0D Then
            MessageBox.Show("Quantity သည် 0 ထက်ကြီးရပါမည်။", "Service Receipt V2", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        _items.Add(New ServiceReceiptV2ItemRequest With {
            .LineNumber = _items.Count + 1,
            .ItemName = Clean(txtItemName.Text),
            .DeviceType = Clean(txtDeviceType.Text),
            .Brand = Clean(txtBrand.Text),
            .Model = Clean(txtModel.Text),
            .Color = Clean(txtColor.Text),
            .SerialNo = Clean(txtSerialNo.Text),
            .IMEI1 = Clean(txtIMEI1.Text),
            .IMEI2 = Clean(txtIMEI2.Text),
            .Quantity = nudQty.Value,
            .ProblemDescription = Clean(txtProblem.Text),
            .Accessories = Clean(txtAccessories.Text),
            .PhysicalCondition = Clean(txtPhysicalCondition.Text),
            .CustomerRemark = Clean(txtCustomerRemark.Text)
        })

        ClearItemEntry()
        txtItemName.Focus()
    End Sub

    Private Sub btnRemoveItem_Click(sender As Object, e As EventArgs) Handles btnRemoveItem.Click
        If dgvItems.CurrentRow Is Nothing Then Return

        Dim item = TryCast(dgvItems.CurrentRow.DataBoundItem, ServiceReceiptV2ItemRequest)
        If item Is Nothing Then Return

        _items.Remove(item)
        RenumberItems()
    End Sub

    ' ============================================================
    ' SAVE RECEIPT V2
    ' Direct Service Receipt API only.
    ' NO Sale Draft / NO Sale Unit / NO stock logic.
    ' ============================================================
    Private Async Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If _isSaving Then Return

        Dim validationMessage As String = ValidateReceipt()
        If validationMessage <> "" Then
            MessageBox.Show(validationMessage, "Service Receipt V2", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim request = BuildRequest()

        _isSaving = True
        btnSave.Enabled = False
        Cursor = Cursors.WaitCursor
        lblStatus.Text = "Saving..."

        Try
            Dim client As New ServiceReceiptV2ApiClient()
            Dim result = Await client.PostReceiptAsync(request)

            lblStatus.Text = $"Saved: {result.ReceiptNo} | {result.ServiceStatus} / {result.FinancialStatus}"
            RaiseEvent ReceiptSaved(result.ServiceReceiptId, result.ReceiptNo)

            MessageBox.Show(
                $"Service Receipt Save Complete.{Environment.NewLine}" &
                $"Receipt No: {result.ReceiptNo}{Environment.NewLine}" &
                $"Status: {result.ServiceStatus} / {result.FinancialStatus}",
                "Service Receipt V2",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

            ResetAfterSuccessfulSave()

        Catch ex As ServiceReceiptV2ApiException
            lblStatus.Text = "Save failed"
            MessageBox.Show(ex.Message, "Service Receipt API", MessageBoxButtons.OK, MessageBoxIcon.Error)

        Catch ex As Exception
            lblStatus.Text = "Save failed"
            MessageBox.Show(ex.Message, "Service Receipt V2", MessageBoxButtons.OK, MessageBoxIcon.Error)

        Finally
            Cursor = Cursors.Default
            btnSave.Enabled = True
            _isSaving = False
        End Try
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Close()
    End Sub

    ' ============================================================
    ' VALIDATION / REQUEST
    ' ============================================================
    Private Function ValidateReceipt() As String
        If String.IsNullOrWhiteSpace(TenantKey) Then Return "TenantKey မသတ်မှတ်ရသေးပါ။"
        If String.IsNullOrWhiteSpace(StoreName) Then Return "StoreName မသတ်မှတ်ရသေးပါ။"
        If String.IsNullOrWhiteSpace(LoginUser) Then Return "LoginUser မသတ်မှတ်ရသေးပါ။"
        If String.IsNullOrWhiteSpace(txtReceiptNo.Text) Then Return "Receipt No မရှိပါ။"

        If Not CustomerId.HasValue OrElse CustomerId.Value <= 0 Then
            Return "Customer ရွေးပါ။"
        End If

        If String.IsNullOrWhiteSpace(cboCustomer.Text) Then
            Return "Customer Name မရှိပါ။"
        End If

        If _items.Count = 0 Then
            Return "Service လက်ခံပစ္စည်း အနည်းဆုံး 1 ခု ထည့်ပါ။"
        End If

        Return ""
    End Function

    Private Function BuildRequest() As ServiceReceiptV2PostRequest
        Return New ServiceReceiptV2PostRequest With {
            .TenantKey = TenantKey.Trim(),
            .ReceiptNo = txtReceiptNo.Text.Trim(),
            .ClientRequestId = _clientRequestId,
            .ReceiptDate = dtpReceiptDate.Value,
            .StoreName = StoreName.Trim(),
            .CustomerId = CustomerId,
            .CustomerName = Clean(cboCustomer.Text),
            .CustomerPhone = Clean(txtCustomerPhone.Text),
            .CustomerAddress = Clean(txtCustomerAddress.Text),
            .ExpectedDate = If(dtpExpectedDate.Checked, CType(dtpExpectedDate.Value, DateTime?), Nothing),
            .ReceivedBy = LoginUser.Trim(),
            .AssignedStaff = Clean(cboAssignedStaff.Text),
            .Remark = Clean(txtHeaderRemark.Text),
            .ParentServiceReceiptId = ParentServiceReceiptId,
            .ReworkReason = Clean(ReworkReason),
            .CreatedBy = LoginUser.Trim(),
            .Device = If(String.IsNullOrWhiteSpace(DeviceName), "Pc", DeviceName.Trim()),
            .Items = _items.Select(Function(x) New ServiceReceiptV2ItemRequest With {
                .LineNumber = x.LineNumber,
                .ItemName = x.ItemName,
                .DeviceType = x.DeviceType,
                .Brand = x.Brand,
                .Model = x.Model,
                .Color = x.Color,
                .SerialNo = x.SerialNo,
                .IMEI1 = x.IMEI1,
                .IMEI2 = x.IMEI2,
                .Quantity = x.Quantity,
                .ProblemDescription = x.ProblemDescription,
                .Accessories = x.Accessories,
                .PhysicalCondition = x.PhysicalCondition,
                .CustomerRemark = x.CustomerRemark
            }).ToList()
        }
    End Function

    ' ============================================================
    ' RESET / HELPERS
    ' ============================================================
    Private Sub ClearItemEntry()
        txtItemName.Clear()
        txtDeviceType.Clear()
        txtBrand.Clear()
        txtModel.Clear()
        txtColor.Clear()
        txtSerialNo.Clear()
        txtIMEI1.Clear()
        txtIMEI2.Clear()
        nudQty.Value = 1D
        txtProblem.Clear()
        txtAccessories.Clear()
        txtPhysicalCondition.Clear()
        txtCustomerRemark.Clear()
    End Sub

    Private Sub ResetAfterSuccessfulSave()
        _items.Clear()
        _clientRequestId = Guid.NewGuid()
        ParentServiceReceiptId = Nothing
        ReworkReason = Nothing

        txtHeaderRemark.Clear()
        txtReceiptNo.Text = GenerateReceiptNo()
        dtpReceiptDate.Value = DateTime.Now
        dtpExpectedDate.Checked = False

        If cboCustomer.Items.Count > 0 Then
            cboCustomer.SelectedIndex = 0
        Else
            ClearCustomerSelection()
        End If

        If cboAssignedStaff.Items.Count > 0 Then
            cboAssignedStaff.SelectedIndex = 0
        End If

        ClearItemEntry()
        lblStatus.Text = "New Receipt - RECEIVED / UNBILLED"
        cboCustomer.Focus()
    End Sub

    Private Sub RenumberItems()
        For i As Integer = 0 To _items.Count - 1
            _items(i).LineNumber = i + 1
        Next
        dgvItems.Refresh()
    End Sub

    Private Shared Function GenerateReceiptNo() As String
        Return "SRV-" & DateTime.Now.ToString("yyyyMMdd-HHmmssfff")
    End Function

    Private Shared Function Clean(value As String) As String
        If String.IsNullOrWhiteSpace(value) Then Return Nothing
        Return value.Trim()
    End Function

End Class

Public Class ServiceReceiptCustomerOption
    Public Property Id As Integer
    Public Property Name As String
    Public Property Phone As String
    Public Property Address As String

    Public Overrides Function ToString() As String
        Return Name
    End Function
End Class
