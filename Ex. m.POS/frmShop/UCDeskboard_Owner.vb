
Imports System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder
Imports Newtonsoft.Json.Linq
Public Class UCDeskboard_Owner
    Private DashboardTable As DataTable = Nothing
    Private IsDashboardLoaded As Boolean = False
    Private IsStoreLoading As Boolean = False
    Private _ucShop As UCShop

    'Public Sub LoadIni()
    '    If Me.InvokeRequired Then
    '        Me.BeginInvoke(New Action(AddressOf LoadIni))
    '        Exit Sub
    '    End If
    Public Async Function LoadIniAsync() As Task
        If Threading.Thread.CurrentThread.GetApartmentState() <>
           Threading.ApartmentState.STA Then

            Throw New Exception(
                "UCDeskboard_Owner must run on UI STA Thread."
            )

        End If
        LoadShopLogin()
        Await LoadDashboardDataAsync()
        'cboDashboardStore.DataSource = Store_Table
        'cboDashboardStore.DisplayMember = "Store"
    End Function

    Private Sub LoadShopLogin()
        If _ucShop IsNot Nothing Then Exit Sub
        _ucShop = New UCShop()
        With _ucShop
            .Dock = DockStyle.Fill
            .Margin = New Padding(0)
        End With
        AddHandler _ucShop.LoginSuccess, AddressOf ShopLoginSuccess
        pnlOwnerArea.Controls.Clear()
        pnlOwnerArea.Controls.Add(_ucShop)
        _ucShop.loadIni()
    End Sub
    '==========================================================
    Private Sub ShopLoginSuccess(storeName As String, cashAccount As String)
        If DashboardTable Is Nothing Then Exit Sub
        If StoreExists(storeName) Then
            cboDashboardStore.Text = storeName
            ShowDashboard(storeName)
        Else
            cboDashboardStore.Text = "All Store"
            ShowDashboard("All Store")
        End If
    End Sub
    '==========================================================
    Private Async Function LoadDashboardDataAsync() As Task
        Try
            If IsDashboardLoaded Then Exit Function
            Me.Cursor = Cursors.WaitCursor
            Dim jsonObject As New JObject()
            jsonObject("rKey") = RegKey
            Dim api As ApiResult = Await PostJsonToApi_DT("Splesh/OwnerDashboard_Daily_2026", jsonObject.ToString())
            If api.Success = False Then
                MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Function
            End If
            If api.Table Is Nothing OrElse api.Table.Rows.Count = 0 Then
                ClearDashboard()
                Exit Function
            End If
            DashboardTable = api.Table
            IsDashboardLoaded = True
            FillDashboardStore()
            Dim defaultStore As String = "All Store"
            If Not String.IsNullOrWhiteSpace(LoginStore) AndAlso
           StoreExists(LoginStore) Then
                defaultStore = LoginStore
            End If
            cboDashboardStore.Text = defaultStore
            ShowDashboard(defaultStore)
        Catch ex As Exception
            MsgBox("Dashboard Load Error: " & ex.Message)
        Finally
            Me.Cursor = Cursors.Arrow
        End Try
    End Function
    'Private Async Sub LoadDashboardData()
    '    Try
    '        If IsDashboardLoaded Then Exit Sub
    '        Me.Cursor = Cursors.WaitCursor
    '        Dim jsonObject As New JObject()
    '        jsonObject("rKey") = RegKey
    '        'API က လက်ရှိ @Store parameter လက်ခံနေသေးလို့ ပို့ထားမယ်
    '        'SP မှာတော့ Store Filter အတွက် မသုံးတော့ဘူး
    '        'jsonObject("Store") = If(String.IsNullOrWhiteSpace(LoginStore), "All Store", LoginStore)
    '        Dim api As ApiResult = Await PostJsonToApi_DT("Splesh/OwnerDashboard_Daily_2026", jsonObject.ToString())
    '        If api.Success = False Then
    '            MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
    '            Exit Sub
    '        End If

    '        If api.Table Is Nothing OrElse
    '           api.Table.Rows.Count = 0 Then
    '            ClearDashboard()
    '            Exit Sub
    '        End If

    '        DashboardTable = api.Table
    '        IsDashboardLoaded = True
    '        FillDashboardStore()
    '        Dim defaultStore As String = "All Store"
    '        If Not String.IsNullOrWhiteSpace(LoginStore) AndAlso
    '           StoreExists(LoginStore) Then
    '            defaultStore = LoginStore
    '        End If
    '        cboDashboardStore.Text = defaultStore
    '        ShowDashboard(defaultStore)
    '    Catch ex As Exception
    '        MsgBox("Dashboard Load Error: " & ex.Message)
    '    Finally
    '        Me.Cursor = Cursors.Arrow
    '    End Try
    'End Sub
    Private Sub FillDashboardStore()
        Try
            IsStoreLoading = True
            cboDashboardStore.DataSource = Nothing
            cboDashboardStore.Items.Clear()
            If DashboardTable Is Nothing Then Exit Sub
            Dim dv As New DataView(DashboardTable)
            dv.RowFilter = "RowType = 'SUMMARY'"
            Dim dtStore As DataTable = dv.ToTable(True, "Store")
            'All Store ကို ပထမဆုံးထားချင်လို့
            Dim dt As New DataTable()
            dt.Columns.Add("Store", GetType(String))
            '----------------------------------------------
            If StoreExists("All Store") Then
                Dim nr As DataRow = dt.NewRow()
                nr("Store") = "All Store"
                dt.Rows.Add(nr)
            End If
            '----------------------------------------------
            For Each row As DataRow In dtStore.Rows
                Dim storeName As String = row("Store").ToString()
                If Not storeName.Equals("All Store", StringComparison.OrdinalIgnoreCase) Then
                    Dim nr As DataRow = dt.NewRow()
                    nr("Store") = storeName
                    dt.Rows.Add(nr)
                End If
            Next
            cboDashboardStore.DataSource = dt
            cboDashboardStore.DisplayMember = "Store"
            cboDashboardStore.ValueMember = "Store"
        Finally
            IsStoreLoading = False
        End Try
    End Sub
    '==========================================================
    Private Sub cboDashboardStore_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cboDashboardStore.SelectionChangeCommitted
        If IsStoreLoading Then Exit Sub
        If DashboardTable Is Nothing Then Exit Sub
        ShowDashboard(cboDashboardStore.Text)
    End Sub
    '==========================================================
    Private Sub ShowDashboard(storeName As String)
        Try
            If DashboardTable Is Nothing Then
                ClearDashboard()
                Exit Sub
            End If
            Dim filterStore As String = SqlFilterValue(storeName)
            '==================================================
            Dim summaryRows() As DataRow = DashboardTable.Select("RowType = 'SUMMARY' AND " & "Store = '" & filterStore & "'")
            If summaryRows.Length = 0 Then
                ClearDashboard()
                Exit Sub
            End If
            Dim row As DataRow = summaryRows(0)
            ShowSummary(row)
            '==================================================
            Dim paymentRows() As DataRow =
                DashboardTable.Select("RowType = 'PAYMENT' AND " & "Store = '" & filterStore & "'", "PaymentName ASC")
            ShowPaymentBreakdown(paymentRows)
        Catch ex As Exception
            MsgBox("Dashboard Display Error: " & ex.Message)
        End Try
    End Sub

    Private Sub ShowSummary(row As DataRow)
        lblTodaySales.Text = MoneyText(row, "TodaySalesRevenue")
        lblCashSale.Text = "Cash Sale: " & MoneyText(row, "CashSale")
        lblCreditSale.Text = "Credit Sale: " & MoneyText(row, "CreditSale")
        lblGrossProfit.Text = MoneyText(row, "GrossProfit")
        'lblGrossProfitPercent.Text = NumberValue(row, "GrossProfitPercent").ToString("#,##0.##") & "%"
        lblTodayTotalIncome.Text = MoneyText(row, "TodayTotalIncome")
        lblCashTotal.Text = "ငွေသားဝင်ငွေ  " & MoneyText(row, "TodayTotalIncome")
        lblBankTotal.Text = "ဘဏ်လွှဲဝင်ငွေ  " & MoneyText(row, "TodayTotalIncome")

        lblTotalStockQty.Text = NumberValue(row, "TotalStockQty").ToString("#,##0.##") & " Items"
        lblInventoryCost.Text = MoneyText(row, "InventoryCost")

        lblTotalPayable.Text = MoneyText(row, "TotalPayable")
        lblTotalReceivable.Text = MoneyText(row, "TotalReceivable")
        lblRefundAmt.Text = MoneyText(row, "RefundAmount")
        lblRefundQty.Text = NumberValue(row, "RefundQty").ToString("#,##0.##") & " Pcs"

        lblCashBalance.Text = MoneyText(row, "CashBalance")
        lblBankBalance.Text = MoneyText(row, "BankBalance")
        lblTotalBalance.Text = MoneyText(row, "TotalBalance")
    End Sub

    Private Sub ShowPaymentBreakdown(paymentRows() As DataRow)
        flpPayment.SuspendLayout()
        Try
            flpPayment.Controls.Clear()
            If paymentRows Is Nothing OrElse
               paymentRows.Length = 0 Then
                Dim lblEmpty As New Label()

                With lblEmpty
                    .Text = "No payment data"
                    .AutoSize = False
                    .Width = flpPayment.ClientSize.Width - 10
                    .Height = 30
                    .TextAlign = ContentAlignment.MiddleLeft
                    .ForeColor = Color.Gray
                End With
                flpPayment.Controls.Add(lblEmpty)
                Exit Sub
            End If
            For Each row As DataRow In paymentRows
                AddPaymentRow(row("PaymentName").ToString(), NumberValue(row, "PaymentAmount"),
                    NumberValue(row, "PaymentPercent"))
            Next
        Finally
            flpPayment.ResumeLayout()
        End Try

    End Sub
    Private Sub AddPaymentRow(paymentName As String, amount As Decimal, percentage As Decimal)
        Dim pnl As New Panel()
        With pnl
            .Width = Math.Max(flpPayment.ClientSize.Width - 10, 100)
            .Height = 38
            .Margin = New Padding(0, 0, 0, 2)
        End With
        Dim lblName As New Label()
        With lblName
            .Text = paymentName
            .AutoSize = False
            .Location = New Point(10, 5)
            .Size = New Size(120, 25)
            .TextAlign = ContentAlignment.MiddleLeft
            .Font = New Font("Pyidaungsu", 11.0!, FontStyle.Regular)
        End With
        '    Public Ft10b As Font = New Font("Pyidaungsu", 10, FontStyle.Bold)
        Dim lblAmount As New Label()
        With lblAmount
            .Text = amount.ToString("#,##0.##") & " Ks"
            .AutoSize = False
            .Anchor = AnchorStyles.Top Or AnchorStyles.Right
            .Size = New Size(160, 25)
            .Location = New Point(pnl.Width - 170, 5)
            .TextAlign = ContentAlignment.MiddleRight
            .Font = New Font("Pyidaungsu", 11.0!, FontStyle.Bold)
        End With
        pnl.Controls.Add(lblName)
        pnl.Controls.Add(lblAmount)
        flpPayment.Controls.Add(pnl)
    End Sub
    Private Function NumberValue(row As DataRow, columnName As String) As Decimal
        If row Is Nothing Then
            Return 0D
        End If
        If Not row.Table.Columns.Contains(columnName) Then
            Return 0D
        End If
        If row(columnName) Is DBNull.Value Then
            Return 0D
        End If
        Dim value As Decimal = 0D
        Decimal.TryParse(row(columnName).ToString(), value)
        Return value
    End Function
    Private Function MoneyText(row As DataRow, columnName As String) As String
        Return NumberValue(row, columnName).ToString("#,##0.##") & " Ks"
    End Function
    Private Function SqlFilterValue(value As String) As String
        Return If(value, "").Replace("'", "''")
    End Function
    Private Function StoreExists(storeName As String) As Boolean
        If DashboardTable Is Nothing Then
            Return False
        End If
        Dim rows() As DataRow = DashboardTable.Select("RowType = 'SUMMARY' AND " & "Store = '" & SqlFilterValue(storeName) & "'")
        Return rows.Length > 0
    End Function
    Private Sub ClearDashboard()
        lblTodaySales.Text = "0 Ks"
        lblCashSale.Text = "Cash Sale: 0 Ks"
        lblCreditSale.Text = "Credit Sale: 0 Ks"
        lblGrossProfit.Text = "0 Ks"        'lblGrossProfitPercent.Text = "0%"
        lblTodayTotalIncome.Text = "0 Ks"

        lblCashTotal.Text = "ငွေသားဝင်ငွေ  " & "0 Ks"
        lblBankTotal.Text = "ဘဏ်လွှဲဝင်ငွေ  " & "0 Ks"

        lblTotalStockQty.Text = "0 Items"
        lblInventoryCost.Text = "0 Ks"
        lblCashBalance.Text = "0 Ks"
        lblBankBalance.Text = "0 Ks"
        lblTotalPayable.Text = "0 Ks"
        lblTotalReceivable.Text = "0 Ks"
        lblRefundAmt.Text = "0 Ks"
        lblRefundQty.Text = "0 Pcs"
        lblTotalBalance.Text = "0 Ks"
        If flpPayment IsNot Nothing Then
            flpPayment.Controls.Clear()
        End If
    End Sub
End Class

