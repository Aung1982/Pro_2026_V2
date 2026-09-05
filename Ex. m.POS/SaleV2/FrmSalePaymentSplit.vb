Imports System.Data.SQLite
Imports System.Net

Public Class FrmSalePaymentSplit
    Inherits Form

    Private ReadOnly _grandTotal As Decimal
    Private ReadOnly _allowCredit As Boolean

    Private ReadOnly _accounts As New DataTable()
    Private ReadOnly _customers As New DataTable()

    Private ReadOnly cboAccount As New ComboBox()
    Private ReadOnly txtAmount As New TextBox()
    Private ReadOnly txtReference As New TextBox()
    Private ReadOnly btnAdd As New Button()

    Private ReadOnly dgvPayments As New DataGridView()

    Private ReadOnly cboCustomer As New ComboBox()
    Private ReadOnly lblCustomer As New Label()

    Private ReadOnly lblPaid As New Label()
    Private ReadOnly lblRemaining As New Label()

    Private ReadOnly chkPrint As New CheckBox()
    Private ReadOnly btnSave As New Button()
    Private ReadOnly btnCancel As New Button()

    Public ReadOnly Property Payments As New List(Of SaleV2PaymentData)()

    Public Property CustomerId As Integer
    Public Property CustomerName As String = ""

    Public ReadOnly Property PrintVoucher As Boolean
        Get
            Return chkPrint.Checked
        End Get
    End Property

    Public ReadOnly Property PaidTotal As Decimal
        Get
            Return PaidAmount()
        End Get
    End Property

    Public ReadOnly Property CreditAmount As Decimal
        Get
            Return Math.Max(
                0D,
                Math.Round(_grandTotal - PaidAmount(), 4))
        End Get
    End Property

    Public Sub New(
        ByVal grandTotal As Decimal,
        ByVal allowCredit As Boolean)

        _grandTotal = Math.Round(grandTotal, 4)
        _allowCredit = allowCredit

        BuildLayout()
    End Sub

    Private Sub BuildLayout()

        Text =
            If(_allowCredit,
               "Credit Sale Payment",
               "Sale Cash / Bank Payment")

        StartPosition = FormStartPosition.CenterParent
        Width = 900
        Height = 620

        MinimizeBox = False
        MaximizeBox = False

        Font = New Font("Pyidaungsu", 11.0F)

        '====================================================
        ' Total
        '====================================================
        Dim lblTotal As New Label() With {
            .Left = 20,
            .Top = 15,
            .Width = 830,
            .Height = 34,
            .Font = New Font(
                "Pyidaungsu",
                15.0F,
                FontStyle.Bold),
            .Text =
                "Voucher Total : " &
                _grandTotal.ToString("N0"),
            .TextAlign =
                ContentAlignment.MiddleRight
        }

        Controls.Add(lblTotal)

        '====================================================
        ' Customer - Credit Sale only
        '====================================================
        lblCustomer.SetBounds(20, 60, 130, 32)
        lblCustomer.Text = "Customer"

        cboCustomer.SetBounds(155, 58, 370, 36)
        cboCustomer.DropDownStyle =
            ComboBoxStyle.DropDownList

        lblCustomer.Visible = _allowCredit
        cboCustomer.Visible = _allowCredit

        Controls.Add(lblCustomer)
        Controls.Add(cboCustomer)

        '====================================================
        ' Account
        '====================================================
        Dim lblAccount As New Label() With {
            .Left = 20,
            .Top = 112,
            .Width = 120,
            .Text = "Account"
        }

        cboAccount.SetBounds(145, 106, 275, 38)
        cboAccount.DropDownStyle =
            ComboBoxStyle.DropDownList

        '====================================================
        ' Amount
        '====================================================
        Dim lblAmount As New Label() With {
            .Left = 435,
            .Top = 112,
            .Width = 75,
            .Text = "Amount"
        }

        txtAmount.SetBounds(510, 106, 135, 38)
        txtAmount.TextAlign =
            HorizontalAlignment.Right

        '====================================================
        ' Reference
        '====================================================
        Dim lblReference As New Label() With {
            .Left = 20,
            .Top = 157,
            .Width = 120,
            .Text = "Reference"
        }

        txtReference.SetBounds(145, 151, 500, 38)

        '====================================================
        ' Add Payment
        '====================================================
        btnAdd.SetBounds(670, 106, 180, 83)
        btnAdd.Text = "Add Payment"

        AddHandler btnAdd.Click,
            AddressOf AddPayment

        Controls.AddRange(
            New Control() {
                lblAccount,
                cboAccount,
                lblAmount,
                txtAmount,
                lblReference,
                txtReference,
                btnAdd
            })

        '====================================================
        ' Payment Grid
        '====================================================
        dgvPayments.SetBounds(20, 210, 830, 245)

        dgvPayments.AllowUserToAddRows = False
        dgvPayments.AllowUserToDeleteRows = False
        dgvPayments.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill

        dgvPayments.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect

        dgvPayments.MultiSelect = False
        dgvPayments.RowHeadersVisible = False

        dgvPayments.Columns.Add(
            "PaymentAccountId",
            "Account Id")

        dgvPayments.Columns(
            "PaymentAccountId").Visible = False

        dgvPayments.Columns.Add(
            "PaymentType",
            "Type")

        dgvPayments.Columns.Add(
            "AccountName",
            "Account")

        dgvPayments.Columns.Add(
            "Amount",
            "Amount")

        dgvPayments.Columns(
            "Amount").DefaultCellStyle.Format = "N0"

        dgvPayments.Columns.Add(
            "ReferenceNo",
            "Reference")

        Dim removeColumn As New DataGridViewButtonColumn() With {
            .Name = "Remove",
            .HeaderText = "",
            .Text = "Remove",
            .UseColumnTextForButtonValue = True
        }

        dgvPayments.Columns.Add(removeColumn)

        AddHandler dgvPayments.CellContentClick,
            AddressOf RemovePayment

        Controls.Add(dgvPayments)

        '====================================================
        ' Totals
        '====================================================
        lblPaid.SetBounds(20, 470, 400, 32)

        lblRemaining.SetBounds(
            450,
            470,
            400,
            32)

        lblRemaining.TextAlign =
            ContentAlignment.MiddleRight

        Controls.Add(lblPaid)
        Controls.Add(lblRemaining)

        '====================================================
        ' Buttons
        '====================================================
        chkPrint.SetBounds(20, 520, 180, 35)
        chkPrint.Text = "Print voucher"

        btnSave.SetBounds(530, 510, 155, 45)
        btnSave.Text = "Confirm"

        btnCancel.SetBounds(695, 510, 155, 45)
        btnCancel.Text = "Cancel"

        AddHandler btnSave.Click,
            AddressOf ConfirmPayment

        AddHandler btnCancel.Click,
            Sub()
                DialogResult = DialogResult.Cancel
            End Sub

        Controls.AddRange(
            New Control() {
                chkPrint,
                btnSave,
                btnCancel
            })

        AddHandler Load,
            AddressOf FormLoaded

        AcceptButton = btnSave
        CancelButton = btnCancel

    End Sub

    Private Sub FormLoaded(
        ByVal sender As Object,
        ByVal e As EventArgs)
        'Intr_Condi = True
        Try

            LoadAccounts()

            If _allowCredit Then
                LoadCustomers()
            End If

            Recalculate()

        Catch ex As Exception

            MessageBox.Show(
                ex.Message,
                "Sale Payment",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

            DialogResult = DialogResult.Cancel

        End Try

    End Sub

    '========================================================
    ' CASH / BANK Accounts
    '========================================================
    Private Sub LoadAccounts()
        _accounts.Columns.Add("PaymentAccountId", GetType(Integer))
        _accounts.Columns.Add("DisplayName", GetType(String))
        _accounts.Columns.Add("AccountName", GetType(String))
        _accounts.Columns.Add("AccountType", GetType(String))
        _accounts.Columns.Add("CurrentBalance", GetType(Decimal))
        Dim url As String = HttpPrefix & "/api/v2/purchase-finance/accounts/" & DbName & "?rKey=" & WebUtility.UrlEncode(RegKey) & "&storeName=" & WebUtility.UrlEncode(LoginStore)
        'Dim source As DataTable = Api_DtTable_no_Anyc(url)
        'If source Is Nothing Then
        '    Throw New InvalidOperationException("Payment Account များကို API မှ မရရှိပါ။")
        'End If
        Dim source As DataTable = Nothing
        Try
            If Intr_Condi AndAlso IsConnectedToInternet() Then
                source = Api_DtTable_no_Anyc(url)
                If source IsNot Nothing AndAlso source.Rows.Count > 0 Then
                    CachePaymentAccountsToSQLite(source)
                End If
            End If
        Catch
            source = Nothing
        End Try

        If source Is Nothing OrElse source.Rows.Count = 0 Then
            source = LoadPaymentAccountsFromSQLite()
        End If

        'If source IsNot Nothing AndAlso source.Rows.Count > 0 Then
        '    CachePaymentAccountsToSQLite(source)
        'End If

        If source Is Nothing OrElse source.Rows.Count = 0 Then
            Throw New InvalidOperationException(
        "Payment Account များကို Online/Offline နှစ်ဘက်လုံးမှ မရရှိပါ။")
        End If

        For Each row As DataRow In source.Rows
            Dim accountId As Integer = Convert.ToInt32(GetValue(row, "paymentAccountId"))
            Dim accountName As String = Convert.ToString(GetValue(row, "accountName")).Trim()
            Dim accountType As String = Convert.ToString(GetValue(row, "accountType")).Trim().ToUpperInvariant()
            Dim balance As Decimal = Convert.ToDecimal(GetValue(row, "currentBalance"))

            'Cash = Login Cash Account only
            If accountType = "CASH" AndAlso Not String.Equals(accountName, If(LoginCashAccount, "").Trim(), StringComparison.OrdinalIgnoreCase) Then
                Continue For
            End If

            'Sale Payment only CASH / BANK
            If accountType <> "CASH" AndAlso accountType <> "BANK" Then
                Continue For
            End If
            _accounts.Rows.Add(accountId, accountType & " - " & accountName & "  [" & balance.ToString("N0") & "]", accountName, accountType, balance)
        Next

        If Not _accounts.AsEnumerable().Any(Function(x)
                                                Return x.Field(Of String)(
                        "AccountType") = "CASH"
                                            End Function) Then
            Throw New InvalidOperationException(
                "Login Cash Account '" & LoginCashAccount & "' ကို Store '" & LoginStore & "' အတွက် V2 Payment Account တွင်မတွေ့ပါ။")
        End If

        If _accounts.Rows.Count = 0 Then
            Throw New InvalidOperationException("အသုံးပြုနိုင်သော Cash / Bank Account မရှိပါ။")
        End If
        cboAccount.DataSource = _accounts
        cboAccount.DisplayMember = "DisplayName"
        cboAccount.ValueMember = "PaymentAccountId"

    End Sub
    Private Sub CachePaymentAccountsToSQLite(ByVal source As DataTable)
        If con_off Is Nothing Then
            Throw New InvalidOperationException(
                "SQLite connection is not initialized.")
        End If

        If con_off.State <> ConnectionState.Open Then
            con_off.Open()
        End If

        Using tran As SQLiteTransaction = con_off.BeginTransaction()

            Try
                For Each row As DataRow In source.Rows

                    Dim accountId As Integer =
                        Convert.ToInt32(
                            GetValue(row, "paymentAccountId"))

                    Dim accountName As String =
                        Convert.ToString(
                            GetValue(row, "accountName")).Trim()

                    Dim accountType As String =
                        Convert.ToString(
                            GetValue(row, "accountType")).
                                Trim().
                                ToUpperInvariant()

                    Dim balance As Decimal =
                        Convert.ToDecimal(
                            GetValue(row, "currentBalance"))

                    If accountId <= 0 Then Continue For

                    If accountType <> "CASH" AndAlso
                       accountType <> "BANK" Then
                        Continue For
                    End If

                    Dim storeName As Object = DBNull.Value
                    If accountType = "CASH" Then
                        storeName = LoginStore
                    End If

                    Using cmd As New SQLiteCommand(
                        "INSERT OR REPLACE INTO PaymentAccountV2Cache " &
                        "(PaymentAccountId,AccountName,AccountType,StoreName," &
                        "CurrentBalance,IsActive,UpdatedAt) " &
                        "VALUES " &
                        "(@Id,@Name,@Type,@Store,@Balance,1,@UpdatedAt)",
                        con_off,
                        tran)

                        cmd.Parameters.AddWithValue("@Id", accountId)
                        cmd.Parameters.AddWithValue("@Name", accountName)
                        cmd.Parameters.AddWithValue("@Type", accountType)
                        cmd.Parameters.AddWithValue("@Store", storeName)
                        cmd.Parameters.AddWithValue("@Balance", balance)
                        cmd.Parameters.AddWithValue("@UpdatedAt", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))

                        cmd.ExecuteNonQuery()

                    End Using

                Next

                tran.Commit()

            Catch
                tran.Rollback()
                Throw
            End Try

        End Using
        'If con_off Is Nothing Then
        '    Throw New InvalidOperationException(
        '    "SQLite connection is not initialized.")
        'End If

        'If con_off.State <> ConnectionState.Open Then
        '    con_off.Open()
        'End If
        'For Each row As DataRow In source.Rows
        '    Dim accountId As Integer = Convert.ToInt32(GetValue(row, "paymentAccountId"))
        '    Dim accountName As String = Convert.ToString(GetValue(row, "accountName")).Trim()
        '    Dim accountType As String = Convert.ToString(GetValue(row, "accountType")).Trim().ToUpperInvariant()
        '    If accountType = "CASH" Then
        '        Using cmd As New SQLiteCommand("UPDATE TblCashAccount " & "SET PaymentAccountId=@PaymentAccountId " &
        '        "WHERE Store=@Store " & "AND CashAccount=@CashAccount", con_off)
        '            cmd.Parameters.AddWithValue("@PaymentAccountId", accountId)
        '            cmd.Parameters.AddWithValue("@Store", LoginStore)
        '            cmd.Parameters.AddWithValue("@CashAccount", accountName)
        '            cmd.ExecuteNonQuery()
        '        End Using

        '    ElseIf accountType = "BANK" Then

        '        Using cmd As New SQLiteCommand("UPDATE TblCA_Account " &
        '        "SET PaymentAccountId=@PaymentAccountId " & "WHERE Account=@Account", con_off)
        '            cmd.Parameters.AddWithValue("@PaymentAccountId", accountId)
        '            cmd.Parameters.AddWithValue("@Account", accountName)
        '            cmd.ExecuteNonQuery()
        '        End Using
        '    End If
        'Next
    End Sub
    Private Function LoadPaymentAccountsFromSQLite() As DataTable
        If con_off Is Nothing Then
            Throw New InvalidOperationException(
                "SQLite connection is not initialized.")
        End If

        If con_off.State <> ConnectionState.Open Then
            con_off.Open()
        End If

        Dim result As New DataTable()
        result.Columns.Add("paymentAccountId", GetType(Integer))
        result.Columns.Add("accountName", GetType(String))
        result.Columns.Add("accountType", GetType(String))
        result.Columns.Add("currentBalance", GetType(Decimal))
        Using cmd As New SQLiteCommand(
            "SELECT PaymentAccountId,AccountName,AccountType," &
            "CurrentBalance,StoreName " & "FROM PaymentAccountV2Cache " &
            "WHERE IsActive=1 " & "AND (" & "AccountType='BANK' " &
            "OR " & "(AccountType='CASH' AND StoreName=@Store)" & ") " &
            "ORDER BY AccountType,AccountName",
            con_off)
            cmd.Parameters.AddWithValue("@Store", LoginStore)
            Using rd As SQLiteDataReader = cmd.ExecuteReader()
                While rd.Read()
                    result.Rows.Add(Convert.ToInt32(rd("PaymentAccountId")), rd("AccountName").ToString(), rd("AccountType").ToString(), Convert.ToDecimal(rd("CurrentBalance")))
                End While
            End Using
        End Using
        Return result
    End Function
    '========================================================
    Private Sub LoadCustomers()

        _customers.Columns.Add("AID", GetType(Integer))
        _customers.Columns.Add("CName", GetType(String))
        _customers.Rows.Add(0, "-- Select Customer --")
        Dim ds As New DataSet()
        Using adapter As New SQLiteDataAdapter("SELECT AID,CName FROM TblCProfile ORDER BY CName", con_off)
            adapter.Fill(ds, "Customer")
        End Using

        For Each row As DataRow In
            ds.Tables("Customer").Rows
            _customers.Rows.Add(Convert.ToInt32(row("AID")), row("CName").ToString())
        Next
        cboCustomer.DataSource = _customers
        cboCustomer.DisplayMember = "CName"
        cboCustomer.ValueMember = "AID"
    End Sub

    Private Shared Function GetValue(
        ByVal row As DataRow,
        ByVal columnName As String) As Object

        For Each column As DataColumn In row.Table.Columns

            If String.Equals(
                column.ColumnName,
                columnName,
                StringComparison.OrdinalIgnoreCase) Then

                Return row(column)

            End If

        Next

        Throw New InvalidOperationException(
            "API response column missing: " &
            columnName)

    End Function

    '========================================================
    ' Add Payment
    '========================================================
    Private Sub AddPayment(
        ByVal sender As Object,
        ByVal e As EventArgs)

        If cboAccount.SelectedItem Is Nothing Then
            Exit Sub
        End If

        Dim amount As Decimal

        If Not Decimal.TryParse(
            txtAmount.Text.Replace(",", ""),
            amount) OrElse amount <= 0D Then

            MessageBox.Show(
                "မှန်ကန်သော Amount ထည့်ပါ။")

            txtAmount.Focus()
            Exit Sub

        End If

        Dim selected As DataRowView =
            DirectCast(
                cboAccount.SelectedItem,
                DataRowView)

        Dim accountId As Integer =
            Convert.ToInt32(
                selected("PaymentAccountId"))

        'Same account cannot be duplicated
        For Each row As DataGridViewRow In
            dgvPayments.Rows

            If Convert.ToInt32(
                row.Cells(
                    "PaymentAccountId").Value) =
                accountId Then

                MessageBox.Show(
                    "ဒီ Account ကို ထည့်ပြီးပါပြီ။ " &
                    "Amount ပြင်ရန် Remove လုပ်ပြီး ပြန်ထည့်ပါ။")

                Exit Sub

            End If

        Next

        Dim newPaid As Decimal =
            PaidAmount() + amount

        If newPaid > _grandTotal + 0.01D Then

            MessageBox.Show(
                "ပေးငွေစုစုပေါင်းသည် Voucher Total ထက်များနေပါသည်။")

            Exit Sub

        End If

        dgvPayments.Rows.Add(
            accountId,
            selected("AccountType").ToString(),
            selected("AccountName").ToString(),
            amount,
            txtReference.Text.Trim())

        txtAmount.Clear()
        txtReference.Clear()

        Recalculate()

    End Sub

    Private Sub RemovePayment(
        ByVal sender As Object,
        ByVal e As DataGridViewCellEventArgs)

        If e.RowIndex < 0 Then Exit Sub

        If dgvPayments.Columns(
            e.ColumnIndex).Name <> "Remove" Then

            Exit Sub

        End If

        dgvPayments.Rows.RemoveAt(
            e.RowIndex)

        Recalculate()

    End Sub

    Private Function PaidAmount() As Decimal

        Dim total As Decimal = 0D

        For Each row As DataGridViewRow In
            dgvPayments.Rows

            total +=
                Convert.ToDecimal(
                    row.Cells("Amount").Value)

        Next

        Return Math.Round(total, 4)

    End Function

    Private Sub Recalculate()

        Dim paid As Decimal =
            PaidAmount()

        Dim remaining As Decimal =
            Math.Max(
                0D,
                _grandTotal - paid)

        lblPaid.Text =
            "Paid : " &
            paid.ToString("N0")

        If _allowCredit Then

            lblRemaining.Text =
                "Customer Credit : " &
                remaining.ToString("N0")

        Else

            lblRemaining.Text =
                "Remaining : " &
                remaining.ToString("N0")

        End If

    End Sub

    '========================================================
    ' Confirm
    '========================================================
    Private Sub ConfirmPayment(
        ByVal sender As Object,
        ByVal e As EventArgs)

        Dim paid As Decimal =
            PaidAmount()

        Dim remaining As Decimal =
            Math.Round(
                _grandTotal - paid,
                4)

        'Normal Cash/Bank Sale must be fully paid
        If Not _allowCredit AndAlso
           Math.Abs(remaining) > 0.01D Then

            MessageBox.Show(
                "Cash / Bank Sale ဖြစ်သောကြောင့် " &
                "Voucher Total ပြည့်အောင်ပေးရပါမည်။")

            Exit Sub

        End If

        'Credit Sale
        If _allowCredit Then

            If cboCustomer.SelectedValue Is Nothing OrElse
               Convert.ToInt32(
                   cboCustomer.SelectedValue) <= 0 Then

                MessageBox.Show(
                    "Customer ရွေးပါ။")

                Exit Sub

            End If

            If remaining <= 0.01D Then

                MessageBox.Show(
                    "Credit Sale တွင် Customer ထံမှ " &
                    "ရရန်ကျန်ငွေ ရှိရပါမည်။")

                Exit Sub

            End If

            CustomerId =
                Convert.ToInt32(
                    cboCustomer.SelectedValue)

            CustomerName =
                cboCustomer.Text

        End If

        Payments.Clear()

        For Each row As DataGridViewRow In
            dgvPayments.Rows

            Payments.Add(
                New SaleV2PaymentData With {
                    .PaymentType =
                        row.Cells(
                            "PaymentType").Value.ToString(),
                    .PaymentAccountId =
                        Convert.ToInt32(
                            row.Cells(
                                "PaymentAccountId").Value),
                    .PaymentAccountName =
                        row.Cells(
                            "AccountName").Value.ToString(),
                    .Amount =
                        Convert.ToDecimal(
                            row.Cells(
                                "Amount").Value)
                })

        Next

        DialogResult = DialogResult.OK

    End Sub

End Class