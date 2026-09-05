Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports System.Threading.Tasks
Imports System.Windows.Forms

Public Class FrmServiceReceiptListV2

    Private ReadOnly _api As New ServiceReceiptV2ApiClient()
    Private _rows As New List(Of ServiceReceiptV2ListRow)()
    Private _selectedId As Long = 0

    Private Async Sub FrmServiceReceiptListV2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cboStatus.Items.Clear()
        cboStatus.Items.Add("")
        cboStatus.Items.Add("RECEIVED")
        cboStatus.Items.Add("IN_SERVICE")
        cboStatus.Items.Add("WAITING_PART")
        cboStatus.Items.Add("READY")
        cboStatus.Items.Add("UNREPAIRABLE")
        cboStatus.Items.Add("DELIVERED")
        cboStatus.Items.Add("CANCELLED")
        cboStatus.SelectedIndex = 0

        Await LoadListAsync()
    End Sub

    Private Async Function LoadListAsync() As Task
        Try
            SetBusy(True)

            _rows = Await _api.GetListAsync(
                txtFind.Text.Trim(),
                cboStatus.Text.Trim(),
                "")

            dgv.DataSource = Nothing
            dgv.DataSource = _rows

            ConfigureGrid()

            lblCount.Text = "Total: " & _rows.Count.ToString()
            _selectedId = 0
            ClearSummary()

        Catch ex As Exception
            ShowError(ex.Message)
        Finally
            SetBusy(False)
        End Try
    End Function

    Private Sub ConfigureGrid()
        If dgv.Columns.Count = 0 Then Exit Sub

        SetColumn("ServiceReceiptId", "ID", 55)
        SetColumn("ReceiptNo", "Receipt No", 180)
        SetColumn("ReceiptDate", "Receipt Date", 125)
        SetColumn("CustomerNameSnapshot", "Customer", 150)
        SetColumn("CustomerPhoneSnapshot", "Phone", 105)
        SetColumn("ItemSummary", "Item", 180)
        SetColumn("ServiceStatus", "Service Status", 105)
        SetColumn("FinancialStatus", "Financial Status", 115)
        SetColumn("AssignedStaff", "Staff", 100)
        SetColumn("LatestSaleNo", "Sale No", 170)

        HideColumn("StoreName")
        HideColumn("CustomerId")
        HideColumn("ExpectedDate")
        HideColumn("CompletedDate")
        HideColumn("DeliveredDate")
        HideColumn("ReceivedBy")
        HideColumn("DeliveredBy")
        HideColumn("Remark")
        HideColumn("ItemCount")
        HideColumn("LinkedSaleCount")
    End Sub

    Private Sub SetColumn(name As String, header As String, width As Integer)
        If Not dgv.Columns.Contains(name) Then Exit Sub
        With dgv.Columns(name)
            .HeaderText = header
            .Width = width
            .Visible = True
        End With
    End Sub

    Private Sub HideColumn(name As String)
        If dgv.Columns.Contains(name) Then dgv.Columns(name).Visible = False
    End Sub

    Private Sub dgv_SelectionChanged(sender As Object, e As EventArgs) Handles dgv.SelectionChanged
        If dgv.CurrentRow Is Nothing OrElse dgv.CurrentRow.DataBoundItem Is Nothing Then
            _selectedId = 0
            ClearSummary()
            Exit Sub
        End If

        Dim row = TryCast(dgv.CurrentRow.DataBoundItem, ServiceReceiptV2ListRow)
        If row Is Nothing Then Exit Sub

        _selectedId = row.ServiceReceiptId
        lblReceipt.Text = row.ReceiptNo
        lblCustomer.Text = row.CustomerNameSnapshot
        lblItem.Text = row.ItemSummary
        lblServiceStatus.Text = row.ServiceStatus
        lblFinancialStatus.Text = row.FinancialStatus
        lblStaff.Text = row.AssignedStaff
        lblSale.Text = row.LatestSaleNo
        txtRemark.Text = row.Remark
        ApplyActionState(row.ServiceStatus, row.FinancialStatus)
    End Sub

    Private Sub ApplyActionState(status As String, financialStatus As String)
        status = If(status, "").Trim().ToUpperInvariant()
        financialStatus = If(financialStatus, "").Trim().ToUpperInvariant()

        btnInService.Enabled = (status = "RECEIVED" OrElse status = "WAITING_PART")
        btnWaitingPart.Enabled = (status = "IN_SERVICE")
        btnReady.Enabled = (status = "RECEIVED" OrElse status = "IN_SERVICE" OrElse status = "WAITING_PART")
        btnUnrepairable.Enabled = btnReady.Enabled
        btnDelivered.Enabled = (status = "READY" OrElse status = "UNREPAIRABLE")
        btnCancel.Enabled = (status <> "DELIVERED" AndAlso status <> "CANCELLED")

        'Phase 3: new Service Sale can start only from physical READY.
        'UNBILLED = first billing; SALE_CANCELLED = allowed re-bill after the old Sale was cancelled.
        btnServiceSale.Enabled =
            (status = "READY") AndAlso
            (financialStatus = "UNBILLED" OrElse financialStatus = "SALE_CANCELLED")
    End Sub

    Private Async Function ChangeStatusAsync(newStatus As String) As Task
        If _selectedId <= 0 Then
            ShowError("Service Receipt ရွေးပါ။")
            Return
        End If

        Dim remark As String = txtStatusRemark.Text.Trim()

        If MessageBox.Show(
            "Service Status ကို " & newStatus & " ပြောင်းမည်လား?",
            "Service Receipt V2",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question) <> DialogResult.Yes Then Return

        Try
            SetBusy(True)
            Dim result = Await _api.ChangeStatusAsync(
                _selectedId,
                newStatus,
                RegAcNo,
                remark)

            MessageBox.Show(
                "Status Change Complete." & Environment.NewLine &
                result.ReceiptNo & Environment.NewLine &
                result.ServiceStatus & " / " & result.FinancialStatus,
                "Service Receipt V2",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

            Await LoadListAsync()

        Catch ex As Exception
            ShowError(ex.Message)
        Finally
            SetBusy(False)
        End Try
    End Function

    Private Async Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        Await LoadListAsync()
    End Sub

    Private Async Sub btnFind_Click(sender As Object, e As EventArgs) Handles btnFind.Click
        Await LoadListAsync()
    End Sub

    Private Async Sub txtFind_KeyDown(sender As Object, e As KeyEventArgs) Handles txtFind.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            Await LoadListAsync()
        End If
    End Sub

    Private Async Sub cboStatus_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboStatus.SelectedIndexChanged
        If Me.IsHandleCreated Then Await LoadListAsync()
    End Sub

    Private Async Sub btnInService_Click(sender As Object, e As EventArgs) Handles btnInService.Click
        Await ChangeStatusAsync("IN_SERVICE")
    End Sub

    Private Async Sub btnWaitingPart_Click(sender As Object, e As EventArgs) Handles btnWaitingPart.Click
        Await ChangeStatusAsync("WAITING_PART")
    End Sub

    Private Async Sub btnReady_Click(sender As Object, e As EventArgs) Handles btnReady.Click
        Await ChangeStatusAsync("READY")
    End Sub

    Private Async Sub btnUnrepairable_Click(sender As Object, e As EventArgs) Handles btnUnrepairable.Click
        Await ChangeStatusAsync("UNREPAIRABLE")
    End Sub

    Private Async Sub btnDelivered_Click(sender As Object, e As EventArgs) Handles btnDelivered.Click
        Await ChangeStatusAsync("DELIVERED")
    End Sub

    Private Async Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Await ChangeStatusAsync("CANCELLED")
    End Sub

    Private Sub btnNewReceipt_Click(sender As Object, e As EventArgs) Handles btnNewReceipt.Click
        Using frm As New FrmServiceReceiptV2()
            frm.ShowDialog(Me)
        End Using
    End Sub


    Private Sub btnServiceSale_Click(sender As Object, e As EventArgs) Handles btnServiceSale.Click
        If dgv.CurrentRow Is Nothing OrElse dgv.CurrentRow.DataBoundItem Is Nothing Then
            ShowError("Service Receipt ရွေးပါ။")
            Exit Sub
        End If

        Dim row = TryCast(dgv.CurrentRow.DataBoundItem, ServiceReceiptV2ListRow)
        If row Is Nothing OrElse row.ServiceReceiptId <= 0 Then
            ShowError("Service Receipt data မမှန်ပါ။")
            Exit Sub
        End If

        Dim serviceStatus As String = If(row.ServiceStatus, "").Trim().ToUpperInvariant()
        Dim financialStatus As String = If(row.FinancialStatus, "").Trim().ToUpperInvariant()

        If serviceStatus <> "READY" Then
            ShowError("Service Sale စရန် Service Status = READY ဖြစ်ရပါမည်။")
            Exit Sub
        End If

        If financialStatus <> "UNBILLED" AndAlso financialStatus <> "SALE_CANCELLED" Then
            ShowError("ယခု Financial Status မှ Service Sale အသစ်မဖွင့်နိုင်ပါ။ Status = " & financialStatus)
            Exit Sub
        End If

        'Do not mix an already-built unrelated cart with this receipt.
        If UCSale.dt_Src IsNot Nothing AndAlso UCSale.dt_Src.Rows.Count > 0 Then
            ShowError("Sale စာရင်းထဲ Data ရှိနေပါသည်။ အရင် Sale ကိုရှင်းပြီး Service Receipt မှ Service Sale စပါ။")
            Exit Sub
        End If

        'Receipt list itself is cloud-backed. Require online when starting.
        'If connectivity is lost at final Sale POST, the normal Sale V2 queue keeps
        'the same payload including ServiceReceiptId and links it when synced.
        If Not Intr_Condi Then
            ShowError("Service Receipt မှ Service Sale စရန် ONLINE ဖြစ်ရပါမည်။")
            Exit Sub
        End If

        Try
            ServiceReceiptSaleV2Context.BeginReceiptSale(
                row.ServiceReceiptId,
                row.ReceiptNo,
                If(row.CustomerId.HasValue, row.CustomerId.Value, 0),
                row.CustomerNameSnapshot,
                row.ItemSummary)

            'Sale V2 BuildSaleV2Data already reads these shared customer values.
            UCSale.CustID = ServiceReceiptSaleV2Context.CustomerId
            UCSale.CustName = ServiceReceiptSaleV2Context.CustomerName

            Me.Hide()

            'Service Receipt item is CUSTOMER-OWNED, not a Sale/stock line.
            'Show it inside the Service Fee dialog as a read-only Amount=0
            'information row so the cashier/customer can identify the job.
            FrmSetServices.PrepareServiceReceiptItemDisplay(
                ServiceReceiptSaleV2Context.ItemSummary)

            'Reuse the already-frozen Service Sale V2 selector.
            FrmSetServices.ShowDialog()

            Dim hasServiceLine As Boolean = False
            If UCSale.dt_Src IsNot Nothing Then
                For Each r As DataRow In UCSale.dt_Src.Rows
                    Dim isService As Boolean =
                        Convert.ToString(r("Services")) = "1" OrElse
                        Convert.ToString(r("Catg")).Equals("Services", StringComparison.OrdinalIgnoreCase)
                    If isService Then
                        hasServiceLine = True
                        Exit For
                    End If
                Next
            End If

            If Not hasServiceLine Then
                ServiceReceiptSaleV2Context.Clear()
                Me.Show()
                ShowError("Service မရွေးထားသောကြောင့် Service Sale link ကို Cancel လုပ်ထားပါသည်။")
                Exit Sub
            End If

            'Service line(s) are now in the normal Sale screen.
            'Keep the one-shot context until SaleV2Submitter captures it.
            Me.Close()

        Catch ex As Exception
            ServiceReceiptSaleV2Context.Clear()
            If Not Me.Visible Then Me.Show()
            ShowError(ex.Message)
        End Try
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Close()
    End Sub

    Private Sub SetBusy(value As Boolean)
        UseWaitCursor = value
        pnlTop.Enabled = Not value
        pnlActions.Enabled = Not value
        dgv.Enabled = Not value
    End Sub

    Private Sub ClearSummary()
        lblReceipt.Text = "-"
        lblCustomer.Text = "-"
        lblItem.Text = "-"
        lblServiceStatus.Text = "-"
        lblFinancialStatus.Text = "-"
        lblStaff.Text = "-"
        lblSale.Text = "-"
        txtRemark.Text = ""
        btnInService.Enabled = False
        btnWaitingPart.Enabled = False
        btnReady.Enabled = False
        btnUnrepairable.Enabled = False
        btnDelivered.Enabled = False
        btnCancel.Enabled = False
        btnServiceSale.Enabled = False
    End Sub

    Private Sub ShowError(message As String)
        With FrmNoData
            .data_ = message
            .ShowDialog()
        End With
    End Sub
End Class

'Imports System
'Imports System.Collections.Generic
'Imports System.Linq
'Imports System.Threading.Tasks
'Imports System.Windows.Forms

'Public Class FrmServiceReceiptListV2

'    Private ReadOnly _api As New ServiceReceiptV2ApiClient()
'    Private _rows As New List(Of ServiceReceiptV2ListRow)()
'    Private _selectedId As Long = 0

'    Private Async Sub FrmServiceReceiptListV2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
'        cboStatus.Items.Clear()
'        cboStatus.Items.Add("")
'        cboStatus.Items.Add("RECEIVED")
'        cboStatus.Items.Add("IN_SERVICE")
'        cboStatus.Items.Add("WAITING_PART")
'        cboStatus.Items.Add("READY")
'        cboStatus.Items.Add("UNREPAIRABLE")
'        cboStatus.Items.Add("DELIVERED")
'        cboStatus.Items.Add("CANCELLED")
'        cboStatus.SelectedIndex = 0

'        Await LoadListAsync()
'    End Sub

'    Private Async Function LoadListAsync() As Task
'        Try
'            SetBusy(True)

'            _rows = Await _api.GetListAsync(
'                txtFind.Text.Trim(),
'                cboStatus.Text.Trim(),
'                "")

'            dgv.DataSource = Nothing
'            dgv.DataSource = _rows

'            ConfigureGrid()

'            lblCount.Text = "Total: " & _rows.Count.ToString()
'            _selectedId = 0
'            ClearSummary()

'        Catch ex As Exception
'            ShowError(ex.Message)
'        Finally
'            SetBusy(False)
'        End Try
'    End Function

'    Private Sub ConfigureGrid()
'        If dgv.Columns.Count = 0 Then Exit Sub

'        SetColumn("ServiceReceiptId", "ID", 55)
'        SetColumn("ReceiptNo", "Receipt No", 180)
'        SetColumn("ReceiptDate", "Receipt Date", 125)
'        SetColumn("CustomerNameSnapshot", "Customer", 150)
'        SetColumn("CustomerPhoneSnapshot", "Phone", 105)
'        SetColumn("ItemSummary", "Item", 180)
'        SetColumn("ServiceStatus", "Service Status", 105)
'        SetColumn("FinancialStatus", "Financial Status", 115)
'        SetColumn("AssignedStaff", "Staff", 100)
'        SetColumn("LatestSaleNo", "Sale No", 170)

'        HideColumn("StoreName")
'        HideColumn("CustomerId")
'        HideColumn("ExpectedDate")
'        HideColumn("CompletedDate")
'        HideColumn("DeliveredDate")
'        HideColumn("ReceivedBy")
'        HideColumn("DeliveredBy")
'        HideColumn("Remark")
'        HideColumn("ItemCount")
'        HideColumn("LinkedSaleCount")
'    End Sub

'    Private Sub SetColumn(name As String, header As String, width As Integer)
'        If Not dgv.Columns.Contains(name) Then Exit Sub
'        With dgv.Columns(name)
'            .HeaderText = header
'            .Width = width
'            .Visible = True
'        End With
'    End Sub

'    Private Sub HideColumn(name As String)
'        If dgv.Columns.Contains(name) Then dgv.Columns(name).Visible = False
'    End Sub

'    Private Sub dgv_SelectionChanged(sender As Object, e As EventArgs) Handles dgv.SelectionChanged
'        If dgv.CurrentRow Is Nothing OrElse dgv.CurrentRow.DataBoundItem Is Nothing Then
'            _selectedId = 0
'            ClearSummary()
'            Exit Sub
'        End If

'        Dim row = TryCast(dgv.CurrentRow.DataBoundItem, ServiceReceiptV2ListRow)
'        If row Is Nothing Then Exit Sub

'        _selectedId = row.ServiceReceiptId
'        lblReceipt.Text = row.ReceiptNo
'        lblCustomer.Text = row.CustomerNameSnapshot
'        lblItem.Text = row.ItemSummary
'        lblServiceStatus.Text = row.ServiceStatus
'        lblFinancialStatus.Text = row.FinancialStatus
'        lblStaff.Text = row.AssignedStaff
'        lblSale.Text = row.LatestSaleNo
'        txtRemark.Text = row.Remark
'        ApplyActionState(row.ServiceStatus, row.FinancialStatus)
'    End Sub

'    Private Sub ApplyActionState(status As String, financialStatus As String)
'        status = If(status, "").Trim().ToUpperInvariant()
'        financialStatus = If(financialStatus, "").Trim().ToUpperInvariant()

'        btnInService.Enabled = (status = "RECEIVED" OrElse status = "WAITING_PART")
'        btnWaitingPart.Enabled = (status = "IN_SERVICE")
'        btnReady.Enabled = (status = "RECEIVED" OrElse status = "IN_SERVICE" OrElse status = "WAITING_PART")
'        btnUnrepairable.Enabled = btnReady.Enabled
'        btnDelivered.Enabled = (status = "READY" OrElse status = "UNREPAIRABLE")
'        btnCancel.Enabled = (status <> "DELIVERED" AndAlso status <> "CANCELLED")

'        'Phase 3: new Service Sale can start only from physical READY.
'        'UNBILLED = first billing; SALE_CANCELLED = allowed re-bill after the old Sale was cancelled.
'        btnServiceSale.Enabled =
'            (status = "READY") AndAlso
'            (financialStatus = "UNBILLED" OrElse financialStatus = "SALE_CANCELLED")
'    End Sub

'    Private Async Function ChangeStatusAsync(newStatus As String) As Task
'        If _selectedId <= 0 Then
'            ShowError("Service Receipt ရွေးပါ။")
'            Return
'        End If

'        Dim remark As String = txtStatusRemark.Text.Trim()

'        If MessageBox.Show(
'            "Service Status ကို " & newStatus & " ပြောင်းမည်လား?",
'            "Service Receipt V2",
'            MessageBoxButtons.YesNo,
'            MessageBoxIcon.Question) <> DialogResult.Yes Then Return

'        Try
'            SetBusy(True)
'            Dim result = Await _api.ChangeStatusAsync(
'                _selectedId,
'                newStatus,
'                RegAcNo,
'                remark)

'            MessageBox.Show(
'                "Status Change Complete." & Environment.NewLine &
'                result.ReceiptNo & Environment.NewLine &
'                result.ServiceStatus & " / " & result.FinancialStatus,
'                "Service Receipt V2",
'                MessageBoxButtons.OK,
'                MessageBoxIcon.Information)

'            Await LoadListAsync()

'        Catch ex As Exception
'            ShowError(ex.Message)
'        Finally
'            SetBusy(False)
'        End Try
'    End Function

'    Private Async Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
'        Await LoadListAsync()
'    End Sub

'    Private Async Sub btnFind_Click(sender As Object, e As EventArgs) Handles btnFind.Click
'        Await LoadListAsync()
'    End Sub

'    Private Async Sub txtFind_KeyDown(sender As Object, e As KeyEventArgs) Handles txtFind.KeyDown
'        If e.KeyCode = Keys.Enter Then
'            e.SuppressKeyPress = True
'            Await LoadListAsync()
'        End If
'    End Sub

'    Private Async Sub cboStatus_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboStatus.SelectedIndexChanged
'        If Me.IsHandleCreated Then Await LoadListAsync()
'    End Sub

'    Private Async Sub btnInService_Click(sender As Object, e As EventArgs) Handles btnInService.Click
'        Await ChangeStatusAsync("IN_SERVICE")
'    End Sub

'    Private Async Sub btnWaitingPart_Click(sender As Object, e As EventArgs) Handles btnWaitingPart.Click
'        Await ChangeStatusAsync("WAITING_PART")
'    End Sub

'    Private Async Sub btnReady_Click(sender As Object, e As EventArgs) Handles btnReady.Click
'        Await ChangeStatusAsync("READY")
'    End Sub

'    Private Async Sub btnUnrepairable_Click(sender As Object, e As EventArgs) Handles btnUnrepairable.Click
'        Await ChangeStatusAsync("UNREPAIRABLE")
'    End Sub

'    Private Async Sub btnDelivered_Click(sender As Object, e As EventArgs) Handles btnDelivered.Click
'        Await ChangeStatusAsync("DELIVERED")
'    End Sub

'    Private Async Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
'        Await ChangeStatusAsync("CANCELLED")
'    End Sub

'    Private Sub btnNewReceipt_Click(sender As Object, e As EventArgs) Handles btnNewReceipt.Click
'        Using frm As New FrmServiceReceiptV2()
'            frm.ShowDialog(Me)
'        End Using
'    End Sub


'    Private Sub btnServiceSale_Click(sender As Object, e As EventArgs) Handles btnServiceSale.Click
'        If dgv.CurrentRow Is Nothing OrElse dgv.CurrentRow.DataBoundItem Is Nothing Then
'            ShowError("Service Receipt ရွေးပါ။")
'            Exit Sub
'        End If

'        Dim row = TryCast(dgv.CurrentRow.DataBoundItem, ServiceReceiptV2ListRow)
'        If row Is Nothing OrElse row.ServiceReceiptId <= 0 Then
'            ShowError("Service Receipt data မမှန်ပါ။")
'            Exit Sub
'        End If

'        Dim serviceStatus As String = If(row.ServiceStatus, "").Trim().ToUpperInvariant()
'        Dim financialStatus As String = If(row.FinancialStatus, "").Trim().ToUpperInvariant()

'        If serviceStatus <> "READY" Then
'            ShowError("Service Sale စရန် Service Status = READY ဖြစ်ရပါမည်။")
'            Exit Sub
'        End If

'        If financialStatus <> "UNBILLED" AndAlso financialStatus <> "SALE_CANCELLED" Then
'            ShowError("ယခု Financial Status မှ Service Sale အသစ်မဖွင့်နိုင်ပါ။ Status = " & financialStatus)
'            Exit Sub
'        End If

'        'Do not mix an already-built unrelated cart with this receipt.
'        If UCSale.dt_Src IsNot Nothing AndAlso UCSale.dt_Src.Rows.Count > 0 Then
'            ShowError("Sale စာရင်းထဲ Data ရှိနေပါသည်။ အရင် Sale ကိုရှင်းပြီး Service Receipt မှ Service Sale စပါ။")
'            Exit Sub
'        End If

'        'Receipt list itself is cloud-backed. Require online when starting.
'        'If connectivity is lost at final Sale POST, the normal Sale V2 queue keeps
'        'the same payload including ServiceReceiptId and links it when synced.
'        If Not Intr_Condi Then
'            ShowError("Service Receipt မှ Service Sale စရန် ONLINE ဖြစ်ရပါမည်။")
'            Exit Sub
'        End If

'        Try
'            ServiceReceiptSaleV2Context.BeginReceiptSale(
'                row.ServiceReceiptId,
'                row.ReceiptNo,
'                If(row.CustomerId.HasValue, row.CustomerId.Value, 0),
'                row.CustomerNameSnapshot)

'            'Sale V2 BuildSaleV2Data already reads these shared customer values.
'            UCSale.CustID = ServiceReceiptSaleV2Context.CustomerId
'            UCSale.CustName = ServiceReceiptSaleV2Context.CustomerName

'            Me.Hide()

'            'Reuse the already-frozen Service Sale V2 selector.
'            FrmSetServices.ShowDialog()

'            Dim hasServiceLine As Boolean = False
'            If UCSale.dt_Src IsNot Nothing Then
'                For Each r As DataRow In UCSale.dt_Src.Rows
'                    Dim isService As Boolean =
'                        Convert.ToString(r("Services")) = "1" OrElse
'                        Convert.ToString(r("Catg")).Equals("Services", StringComparison.OrdinalIgnoreCase)
'                    If isService Then
'                        hasServiceLine = True
'                        Exit For
'                    End If
'                Next
'            End If

'            If Not hasServiceLine Then
'                ServiceReceiptSaleV2Context.Clear()
'                Me.Show()
'                ShowError("Service မရွေးထားသောကြောင့် Service Sale link ကို Cancel လုပ်ထားပါသည်။")
'                Exit Sub
'            End If

'            'Service line(s) are now in the normal Sale screen.
'            'Keep the one-shot context until SaleV2Submitter captures it.
'            Me.Close()

'        Catch ex As Exception
'            ServiceReceiptSaleV2Context.Clear()
'            If Not Me.Visible Then Me.Show()
'            ShowError(ex.Message)
'        End Try
'    End Sub

'    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
'        Close()
'    End Sub

'    Private Sub SetBusy(value As Boolean)
'        UseWaitCursor = value
'        pnlTop.Enabled = Not value
'        pnlActions.Enabled = Not value
'        dgv.Enabled = Not value
'    End Sub

'    Private Sub ClearSummary()
'        lblReceipt.Text = "-"
'        lblCustomer.Text = "-"
'        lblItem.Text = "-"
'        lblServiceStatus.Text = "-"
'        lblFinancialStatus.Text = "-"
'        lblStaff.Text = "-"
'        lblSale.Text = "-"
'        txtRemark.Text = ""
'        btnInService.Enabled = False
'        btnWaitingPart.Enabled = False
'        btnReady.Enabled = False
'        btnUnrepairable.Enabled = False
'        btnDelivered.Enabled = False
'        btnCancel.Enabled = False
'        btnServiceSale.Enabled = False
'    End Sub

'    Private Sub ShowError(message As String)
'        With FrmNoData
'            .data_ = message
'            .ShowDialog()
'        End With
'    End Sub
'End Class
