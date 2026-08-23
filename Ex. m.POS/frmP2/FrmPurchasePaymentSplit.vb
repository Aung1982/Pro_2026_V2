Imports System.Data.SQLite
Imports System.Net

Public Class PurchasePaymentSplitRow
    Public Property PaymentMethod As String
    Public Property PaymentAccountId As Integer
    Public Property AccountName As String
    Public Property Amount As Decimal
    Public Property ReferenceNo As String
End Class

Public Class FrmPurchasePaymentSplit
    Inherits Form

    Private ReadOnly _grandTotal As Decimal
    Private ReadOnly _allowCredit As Boolean
    Private ReadOnly _accounts As New DataTable()
    Private ReadOnly _suppliers As New DataTable()

    Private ReadOnly cboAccount As New ComboBox()
    Private ReadOnly txtAmount As New TextBox()
    Private ReadOnly txtReference As New TextBox()
    Private ReadOnly btnAdd As New Button()
    Private ReadOnly dgvPayments As New DataGridView()
    Private ReadOnly cboSupplier As New ComboBox()
    Private ReadOnly lblSupplier As New Label()
    Private ReadOnly lblPaid As New Label()
    Private ReadOnly lblRemaining As New Label()
    Private ReadOnly chkPrint As New CheckBox()
    Private ReadOnly btnSave As New Button()
    Private ReadOnly btnCancel As New Button()

    Public ReadOnly Property Payments As New List(Of PurchasePaymentSplitRow)()
    Public Property SupplierId As Integer
    Public Property SupplierName As String = String.Empty
    Public ReadOnly Property PrintVoucher As Boolean
        Get
            Return chkPrint.Checked
        End Get
    End Property

    Public Sub New(ByVal grandTotal As Decimal, ByVal allowCredit As Boolean)
        _grandTotal = Math.Round(grandTotal, 4)
        _allowCredit = allowCredit
        BuildLayout()
    End Sub

    Private Sub BuildLayout()
        Text = If(_allowCredit, "Credit Purchase Payment", "Purchase Cash / Bank Payment")
        StartPosition = FormStartPosition.CenterParent
        Width = 900
        Height = 620
        MinimizeBox = False
        MaximizeBox = False
        Font = New Font("Pyidaungsu", 11.0F)

        Dim lblTotal As New Label() With {
            .Left = 20, .Top = 15, .Width = 830, .Height = 34,
            .Font = New Font("Pyidaungsu", 15.0F, FontStyle.Bold),
            .Text = "Voucher Total : " & _grandTotal.ToString("N0"),
            .TextAlign = ContentAlignment.MiddleRight
        }
        Controls.Add(lblTotal)

        lblSupplier.SetBounds(20, 60, 130, 32)
        lblSupplier.Text = "Supplier"
        cboSupplier.SetBounds(155, 58, 370, 36)
        cboSupplier.DropDownStyle = ComboBoxStyle.DropDownList
        lblSupplier.Visible = _allowCredit
        cboSupplier.Visible = _allowCredit
        Controls.Add(lblSupplier)
        Controls.Add(cboSupplier)

        Dim lblAccount As New Label() With {.Left = 20, .Top = 112, .Width = 120, .Text = "Account"}
        cboAccount.SetBounds(145, 106, 275, 38)
        cboAccount.DropDownStyle = ComboBoxStyle.DropDownList

        Dim lblAmount As New Label() With {.Left = 435, .Top = 112, .Width = 75, .Text = "Amount"}
        txtAmount.SetBounds(510, 106, 135, 38)
        txtAmount.TextAlign = HorizontalAlignment.Right

        Dim lblReference As New Label() With {.Left = 20, .Top = 157, .Width = 120, .Text = "Reference"}
        txtReference.SetBounds(145, 151, 500, 38)

        btnAdd.SetBounds(670, 106, 180, 83)
        btnAdd.Text = "Add Payment"
        AddHandler btnAdd.Click, AddressOf AddPayment

        Controls.AddRange(New Control() {lblAccount, cboAccount, lblAmount, txtAmount,
                                          lblReference, txtReference, btnAdd})

        dgvPayments.SetBounds(20, 210, 830, 245)
        dgvPayments.AllowUserToAddRows = False
        dgvPayments.AllowUserToDeleteRows = False
        dgvPayments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvPayments.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvPayments.MultiSelect = False
        dgvPayments.RowHeadersVisible = False
        dgvPayments.Columns.Add("PaymentAccountId", "Account Id")
        dgvPayments.Columns("PaymentAccountId").Visible = False
        dgvPayments.Columns.Add("PaymentMethod", "Type")
        dgvPayments.Columns.Add("AccountName", "Account")
        dgvPayments.Columns.Add("Amount", "Amount")
        dgvPayments.Columns("Amount").DefaultCellStyle.Format = "N0"
        dgvPayments.Columns.Add("ReferenceNo", "Reference")
        Dim removeColumn As New DataGridViewButtonColumn() With {
            .Name = "Remove", .HeaderText = "", .Text = "Remove", .UseColumnTextForButtonValue = True
        }
        dgvPayments.Columns.Add(removeColumn)
        AddHandler dgvPayments.CellContentClick, AddressOf RemovePayment
        Controls.Add(dgvPayments)

        lblPaid.SetBounds(20, 470, 400, 32)
        lblRemaining.SetBounds(450, 470, 400, 32)
        lblRemaining.TextAlign = ContentAlignment.MiddleRight
        Controls.Add(lblPaid)
        Controls.Add(lblRemaining)

        chkPrint.SetBounds(20, 520, 180, 35)
        chkPrint.Text = "Print voucher"
        btnSave.SetBounds(530, 510, 155, 45)
        btnSave.Text = "Confirm"
        btnCancel.SetBounds(695, 510, 155, 45)
        btnCancel.Text = "Cancel"
        AddHandler btnSave.Click, AddressOf ConfirmPayment
        AddHandler btnCancel.Click, Sub() DialogResult = DialogResult.Cancel
        Controls.AddRange(New Control() {chkPrint, btnSave, btnCancel})

        AddHandler Load, AddressOf FormLoaded
        AcceptButton = btnSave
        CancelButton = btnCancel
    End Sub

    Private Sub FormLoaded(ByVal sender As Object, ByVal e As EventArgs)
        Try
            LoadAccounts()
            If _allowCredit Then LoadSuppliers()
            Recalculate()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Purchase Payment", MessageBoxButtons.OK, MessageBoxIcon.Error)
            DialogResult = DialogResult.Cancel
        End Try
    End Sub

    Private Sub LoadAccounts()
        _accounts.Columns.Add("PaymentAccountId", GetType(Integer))
        _accounts.Columns.Add("DisplayName", GetType(String))
        _accounts.Columns.Add("AccountName", GetType(String))
        _accounts.Columns.Add("AccountType", GetType(String))
        _accounts.Columns.Add("CurrentBalance", GetType(Decimal))

        Dim url As String = HttpPrefix & "/api/v2/purchase-finance/accounts/" & DbName &
            "?rKey=" & WebUtility.UrlEncode(RegKey) & "&storeName=" & WebUtility.UrlEncode(LoginStore)
        Dim source As DataTable = Api_DtTable_no_Anyc(url)
        If source Is Nothing Then
            Throw New InvalidOperationException("Payment Account များကို API မှ မရရှိပါ။ SQL 006 နှင့် API ကို update လုပ်ထားကြောင်းစစ်ပါ။")
        End If

        For Each row As DataRow In source.Rows
            Dim accountId As Integer = Convert.ToInt32(GetValue(row, "paymentAccountId"))
            Dim accountName As String = Convert.ToString(GetValue(row, "accountName"))
            Dim accountType As String = Convert.ToString(GetValue(row, "accountType")).ToUpperInvariant()
            Dim balance As Decimal = Convert.ToDecimal(GetValue(row, "currentBalance"))

            'The Cash portion must always use the Cash Account selected at Shop Login.
            'Bank accounts remain selectable for Cash/Bank split purchases.
            If accountType = "CASH" AndAlso
               Not String.Equals(accountName.Trim(), If(LoginCashAccount, "").Trim(),
                                 StringComparison.OrdinalIgnoreCase) Then
                Continue For
            End If
            _accounts.Rows.Add(accountId,
                accountType & " - " & accountName & "  [" & balance.ToString("N0") & "]",
                accountName, accountType, balance)
        Next

        If Not _accounts.AsEnumerable().Any(Function(item) item.Field(Of String)("AccountType") = "CASH") Then
            Throw New InvalidOperationException(
                "Login Cash Account '" & LoginCashAccount & "' ကို Store '" & LoginStore &
                "' အတွက် V2 Payment Account တွင်မတွေ့ပါ။ SQL 009 ကို Run ပါ။")
        End If

        If _accounts.Rows.Count = 0 Then
            Throw New InvalidOperationException("ဒီ Store အတွက် အသုံးပြုနိုင်သော Cash / Bank Account မရှိသေးပါ။")
        End If

        cboAccount.DataSource = _accounts
        cboAccount.DisplayMember = "DisplayName"
        cboAccount.ValueMember = "PaymentAccountId"
    End Sub

    Private Sub LoadSuppliers()
        _suppliers.Columns.Add("AID", GetType(Integer))
        _suppliers.Columns.Add("SName", GetType(String))
        _suppliers.Rows.Add(0, "-- Select Supplier --")

        Dim dataSet As New DataSet()
        Using adapter As New SQLiteDataAdapter("SELECT AID,SName FROM TblSProfile ORDER BY SName", con_off)
            adapter.Fill(dataSet, "Supplier")
        End Using
        For Each row As DataRow In dataSet.Tables("Supplier").Rows
            _suppliers.Rows.Add(Convert.ToInt32(row("AID")), row("SName").ToString())
        Next

        cboSupplier.DataSource = _suppliers
        cboSupplier.DisplayMember = "SName"
        cboSupplier.ValueMember = "AID"
    End Sub

    Private Shared Function GetValue(ByVal row As DataRow, ByVal columnName As String) As Object
        For Each column As DataColumn In row.Table.Columns
            If String.Equals(column.ColumnName, columnName, StringComparison.OrdinalIgnoreCase) Then
                Return row(column)
            End If
        Next
        Throw New InvalidOperationException("API response column missing: " & columnName)
    End Function

    Private Sub AddPayment(ByVal sender As Object, ByVal e As EventArgs)
        If cboAccount.SelectedItem Is Nothing Then Exit Sub

        Dim amount As Decimal
        If Not Decimal.TryParse(txtAmount.Text.Replace(",", ""), amount) OrElse amount <= 0D Then
            MessageBox.Show("မှန်ကန်သော Amount ထည့်ပါ။")
            txtAmount.Focus()
            Exit Sub
        End If

        Dim selected As DataRowView = DirectCast(cboAccount.SelectedItem, DataRowView)
        Dim accountId As Integer = Convert.ToInt32(selected("PaymentAccountId"))
        For Each row As DataGridViewRow In dgvPayments.Rows
            If Convert.ToInt32(row.Cells("PaymentAccountId").Value) = accountId Then
                MessageBox.Show("ဒီ Account ကို ထည့်ပြီးပါပြီ။ Amount ပြင်ရန် remove လုပ်ပြီး ပြန်ထည့်ပါ။")
                Exit Sub
            End If
        Next

        Dim newPaid As Decimal = PaidAmount() + amount
        If newPaid > _grandTotal + 0.01D Then
            MessageBox.Show("ပေးငွေစုစုပေါင်းသည် Voucher Total ထက်များနေပါသည်။")
            Exit Sub
        End If

        dgvPayments.Rows.Add(accountId, selected("AccountType").ToString(),
                             selected("AccountName").ToString(), amount,
                             txtReference.Text.Trim())
        txtAmount.Clear()
        txtReference.Clear()
        Recalculate()
    End Sub

    Private Sub RemovePayment(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 OrElse dgvPayments.Columns(e.ColumnIndex).Name <> "Remove" Then Exit Sub
        dgvPayments.Rows.RemoveAt(e.RowIndex)
        Recalculate()
    End Sub

    Private Function PaidAmount() As Decimal
        Dim total As Decimal = 0D
        For Each row As DataGridViewRow In dgvPayments.Rows
            total += Convert.ToDecimal(row.Cells("Amount").Value)
        Next
        Return Math.Round(total, 4)
    End Function

    Private Sub Recalculate()
        Dim paid As Decimal = PaidAmount()
        Dim remaining As Decimal = Math.Max(0D, _grandTotal - paid)
        lblPaid.Text = "Paid : " & paid.ToString("N0")
        lblRemaining.Text = If(_allowCredit, "Supplier Credit : ", "Remaining : ") & remaining.ToString("N0")
    End Sub

    Private Sub ConfirmPayment(ByVal sender As Object, ByVal e As EventArgs)
        Dim paid As Decimal = PaidAmount()
        Dim remaining As Decimal = Math.Round(_grandTotal - paid, 4)

        If Not _allowCredit AndAlso Math.Abs(remaining) > 0.01D Then
            MessageBox.Show("Full Purchase ဖြစ်သောကြောင့် Voucher Total ပြည့်အောင်ပေးရပါမည်။")
            Exit Sub
        End If

        If _allowCredit Then
            If cboSupplier.SelectedValue Is Nothing OrElse Convert.ToInt32(cboSupplier.SelectedValue) <= 0 Then
                MessageBox.Show("Supplier ရွေးပါ။")
                Exit Sub
            End If
            If remaining <= 0.01D Then
                MessageBox.Show("Credit Purchase တွင် Supplier သို့ပေးရန်ကျန်ငွေ ရှိရပါမည်။")
                Exit Sub
            End If
            SupplierId = Convert.ToInt32(cboSupplier.SelectedValue)
            SupplierName = cboSupplier.Text
        End If

        Payments.Clear()
        For Each row As DataGridViewRow In dgvPayments.Rows
            Payments.Add(New PurchasePaymentSplitRow With {
                .PaymentMethod = row.Cells("PaymentMethod").Value.ToString(),
                .PaymentAccountId = Convert.ToInt32(row.Cells("PaymentAccountId").Value),
                .AccountName = row.Cells("AccountName").Value.ToString(),
                .Amount = Convert.ToDecimal(row.Cells("Amount").Value),
                .ReferenceNo = Convert.ToString(row.Cells("ReferenceNo").Value)
            })
        Next

        DialogResult = DialogResult.OK
    End Sub
End Class
