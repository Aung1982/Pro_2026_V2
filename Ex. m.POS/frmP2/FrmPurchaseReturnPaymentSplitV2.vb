Imports System.Net

Public Class PurchaseReturnPaymentSplitRow
    Public Property PaymentMethod As String
    Public Property PaymentAccountId As Integer
    Public Property AccountName As String
    Public Property Amount As Decimal
    Public Property ReferenceNo As String
End Class

''' <summary>
''' Selects the Cash/Bank accounts that receive only the excess purchase-return
''' refund after the supplier voucher outstanding has been reduced first.
''' Code-only form: no Designer or resx file is required.
''' </summary>
Public Class FrmPurchaseReturnPaymentSplitV2
    Inherits Form

    Private ReadOnly _purchaseNo As String
    Private ReadOnly _returnAmount As Decimal
    Private ReadOnly _payableOffset As Decimal
    Private ReadOnly _refundRequired As Decimal
    Private ReadOnly _accounts As New DataTable()

    Private ReadOnly cboAccount As New ComboBox()
    Private ReadOnly txtAmount As New TextBox()
    Private ReadOnly txtReference As New TextBox()
    Private ReadOnly btnAdd As New Button()
    Private ReadOnly dgvPayments As New DataGridView()
    Private ReadOnly lblReceived As New Label()
    Private ReadOnly lblRemaining As New Label()
    Private ReadOnly btnConfirm As New Button()
    Private ReadOnly btnCancel As New Button()

    Public ReadOnly Property Payments As New List(Of PurchaseReturnPaymentSplitRow)()

    Public Sub New(ByVal purchaseNo As String, ByVal returnAmount As Decimal,
                   ByVal payableOffset As Decimal, ByVal refundRequired As Decimal)
        _purchaseNo = purchaseNo
        _returnAmount = Math.Round(returnAmount, 4)
        _payableOffset = Math.Round(payableOffset, 4)
        _refundRequired = Math.Round(refundRequired, 4)
        BuildLayout()
    End Sub

    Private Sub BuildLayout()
        Text = "Purchase Return - Cash / Bank Split"
        StartPosition = FormStartPosition.CenterParent
        Width = 900
        Height = 620
        MinimizeBox = False
        MaximizeBox = False
        Font = New Font("Pyidaungsu", 11.0F)

        Dim lblHeader As New Label() With {
            .Left = 20, .Top = 12, .Width = 830, .Height = 36,
            .Font = New Font("Pyidaungsu", 14.0F, FontStyle.Bold),
            .Text = "Purchase Return Payment  -  " & _purchaseNo,
            .TextAlign = ContentAlignment.MiddleLeft
        }
        Controls.Add(lblHeader)

        Dim lblRule As New Label() With {
            .Left = 20, .Top = 48, .Width = 830, .Height = 58,
            .BackColor = Color.FromArgb(238, 246, 248),
            .ForeColor = Color.FromArgb(24, 96, 110),
            .Padding = New Padding(10, 5, 10, 5),
            .Text = "Return Total : " & _returnAmount.ToString("N0") &
                    "     Supplier ပေးရန်ရှိမှနုတ်မည့်ငွေ : " & _payableOffset.ToString("N0") &
                    "     Cash / Bank လက်ခံရန် : " & _refundRequired.ToString("N0")
        }
        Controls.Add(lblRule)

        Dim lblAccount As New Label() With {.Left = 20, .Top = 127, .Width = 115, .Text = "Account"}
        cboAccount.SetBounds(140, 120, 300, 38)
        cboAccount.DropDownStyle = ComboBoxStyle.DropDownList

        Dim lblAmount As New Label() With {.Left = 455, .Top = 127, .Width = 75, .Text = "Amount"}
        txtAmount.SetBounds(530, 120, 120, 38)
        txtAmount.TextAlign = HorizontalAlignment.Right

        Dim lblReference As New Label() With {.Left = 20, .Top = 174, .Width = 115, .Text = "Reference"}
        txtReference.SetBounds(140, 167, 510, 38)

        btnAdd.SetBounds(675, 120, 175, 85)
        btnAdd.Text = "Add Payment"
        AddHandler btnAdd.Click, AddressOf AddPayment
        Controls.AddRange(New Control() {lblAccount, cboAccount, lblAmount, txtAmount,
                                          lblReference, txtReference, btnAdd})

        dgvPayments.SetBounds(20, 225, 830, 245)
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

        lblReceived.SetBounds(20, 485, 400, 32)
        lblRemaining.SetBounds(450, 485, 400, 32)
        lblRemaining.TextAlign = ContentAlignment.MiddleRight
        Controls.Add(lblReceived)
        Controls.Add(lblRemaining)

        btnConfirm.SetBounds(530, 530, 155, 45)
        btnConfirm.Text = "Confirm"
        btnCancel.SetBounds(695, 530, 155, 45)
        btnCancel.Text = "Cancel"
        AddHandler btnConfirm.Click, AddressOf ConfirmPayment
        AddHandler btnCancel.Click, Sub() DialogResult = DialogResult.Cancel
        Controls.AddRange(New Control() {btnConfirm, btnCancel})

        AddHandler Load, AddressOf FormLoaded
        AcceptButton = btnConfirm
        CancelButton = btnCancel
    End Sub

    Private Sub FormLoaded(ByVal sender As Object, ByVal e As EventArgs)
        Try
            If _refundRequired <= 0D Then
                Throw New InvalidOperationException("Cash / Bank လက်ခံရန် ပမာဏမရှိပါ။")
            End If
            LoadAccounts()
            txtAmount.Text = _refundRequired.ToString("N0")
            Recalculate()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Purchase Return", MessageBoxButtons.OK, MessageBoxIcon.Error)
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
            Throw New InvalidOperationException("Payment Account များကို API မှ မရရှိပါ။ SQL 006 နှင့် API ကို update လုပ်ထားကြောင်း စစ်ပါ။")
        End If

        For Each row As DataRow In source.Rows
            Dim accountId As Integer = Convert.ToInt32(GetValue(row, "paymentAccountId"))
            Dim accountName As String = Convert.ToString(GetValue(row, "accountName"))
            Dim accountType As String = Convert.ToString(GetValue(row, "accountType")).ToUpperInvariant()
            Dim balance As Decimal = Convert.ToDecimal(GetValue(row, "currentBalance"))
            _accounts.Rows.Add(accountId,
                accountType & " - " & accountName & "  [" & balance.ToString("N0") & "]",
                accountName, accountType, balance)
        Next

        If _accounts.Rows.Count = 0 Then
            Throw New InvalidOperationException("ဒီ Store အတွက် အသုံးပြုနိုင်သော Cash / Bank Account မရှိသေးပါ။")
        End If

        cboAccount.DataSource = _accounts
        cboAccount.DisplayMember = "DisplayName"
        cboAccount.ValueMember = "PaymentAccountId"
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
                MessageBox.Show("ဒီ Account ကို ထည့်ပြီးပါပြီ။ Amount ပြင်ရန် Remove လုပ်ပြီး ပြန်ထည့်ပါ။")
                Exit Sub
            End If
        Next

        If ReceivedAmount() + amount > _refundRequired + 0.01D Then
            MessageBox.Show("Cash / Bank လက်ခံငွေသည် လိုအပ်သော Refund Amount ထက်များနေပါသည်။")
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

    Private Function ReceivedAmount() As Decimal
        Dim total As Decimal = 0D
        For Each row As DataGridViewRow In dgvPayments.Rows
            total += Convert.ToDecimal(row.Cells("Amount").Value)
        Next
        Return Math.Round(total, 4)
    End Function

    Private Sub Recalculate()
        Dim received As Decimal = ReceivedAmount()
        Dim remaining As Decimal = Math.Max(0D, _refundRequired - received)
        lblReceived.Text = "Received : " & received.ToString("N0")
        lblRemaining.Text = "Remaining : " & remaining.ToString("N0")
    End Sub

    Private Sub ConfirmPayment(ByVal sender As Object, ByVal e As EventArgs)
        Dim remaining As Decimal = Math.Round(_refundRequired - ReceivedAmount(), 4)
        If Math.Abs(remaining) > 0.01D Then
            MessageBox.Show("Cash / Bank လက်ခံရန် " & _refundRequired.ToString("N0") & " ပြည့်အောင် Account ခွဲထည့်ပါ။")
            Exit Sub
        End If

        Payments.Clear()
        For Each row As DataGridViewRow In dgvPayments.Rows
            Payments.Add(New PurchaseReturnPaymentSplitRow With {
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
