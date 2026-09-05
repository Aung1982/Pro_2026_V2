Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq

Public Class FrmSaledRefundDialog
    Dim SelectAIDNo As String
    Dim UCSVr As UC_SVr = New UC_SVr
    Public cName As String

    Private _saleReturnV2ClientRequestId As Guid = Guid.Empty
    Private _saleReturnV2ReturnNo As String = ""
    Private _saleReturnV2SaleId As Long = 0

    Public Property V2LastSaveSuccess As Boolean = False

    'V2 UX: when neither the remaining paid portion nor the remaining credit
    'portion can cover the selected Return by itself, a split is mandatory.
    'Hide the old single-payment radio choices in that state so the user sees
    'only one payment concept: Sale Return Payment Split.
    Private _v2SplitRequired As Boolean = False
    Private _v2SplitNoticePanel As Panel = Nothing
    Private _v2SplitNoticeTitle As Label = Nothing
    Private _v2SplitNoticeDetail As Label = Nothing
    Private ReadOnly _v2PaymentRadioButtons As New List(Of RadioButton)()

    Private Sub EnsureSaleReturnV2RetryIdentity(
        ByVal saleId As Long)

        If _saleReturnV2ClientRequestId = Guid.Empty OrElse
           _saleReturnV2SaleId <> saleId Then

            _saleReturnV2ClientRequestId = Guid.NewGuid()
            _saleReturnV2SaleId = saleId

            _saleReturnV2ReturnNo =
                "SR." &
                DateTime.Now.ToString(
                    "yyyyMMdd.HHmmssfff") &
                "." &
                saleId.ToString() &
                "." &
                _saleReturnV2ClientRequestId.
                    ToString("N").
                    Substring(0, 8)
        End If
    End Sub

    Private Sub ResetSaleReturnV2RetryIdentity()
        _saleReturnV2ClientRequestId = Guid.Empty
        _saleReturnV2ReturnNo = ""
        _saleReturnV2SaleId = 0
    End Sub

    Private Function IsV2FullCreditVoucher(
        ByVal voucher As SaleReturnV2VoucherInfo
    ) As Boolean

        If voucher Is Nothing OrElse
           Not voucher.CustomerId.HasValue Then
            Return False
        End If

        Return voucher.GrandTotal > 0.01D AndAlso
               voucher.PaidTotal <= 0.01D AndAlso
               voucher.CreditTotal > 0.01D AndAlso
               Math.Abs(voucher.GrandTotal - voucher.CreditTotal) <= 0.01D
    End Function
    Private Sub DesignDGV(ByVal dgv As DataGridView)
        With dgv
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft13
            .ColumnHeadersDefaultCellStyle.Font = Ft13
            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.Black

            .AlternatingRowsDefaultCellStyle.BackColor = Color.White ' Color.FromArgb(247, 247, 247) ' Color.WhiteSmoke

            .GridColor = Color.FromArgb(190, 190, 190)
            .DefaultCellStyle.BackColor = Color.White 'Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(250, 250, 250)  'Color.WhiteSmoke ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
            .RowTemplate.Height = 60
        End With
    End Sub
    Private Sub FrmSaledRefundDialog_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(DgvRefundedItem)

        V2LastSaveSuccess = False

        If RegKey.Equals(
            "mPosReg7766",
            StringComparison.OrdinalIgnoreCase) Then

            If Not Intr_Condi Then
                With FrmNoData
                    .data_ =
                        "Sale Return V2 ကို ONLINE mode ဖြင့်သာ အသုံးပြုနိုင်ပါသည်။"
                    .ShowDialog()
                End With
                Me.Close()
                Exit Sub
            End If

            LoadBankV2()

            Dim voucher As SaleReturnV2VoucherInfo =
                SaleReturnV2Client.CurrentVoucher

            Dim allowCredit As Boolean =
                voucher IsNot Nothing AndAlso
                voucher.CustomerId.HasValue AndAlso
                voucher.RemainingCreditAdjustable > 0.0001D

            Dim fullCreditVoucher As Boolean =
                IsV2FullCreditVoucher(voucher)

            RadCredit.Enabled = allowCredit
            RadCash.Enabled = Not fullCreditVoucher

            'A fully unpaid CREDIT sale must reduce receivable on return.
            'Do not default to CASH because that would pay cash to a customer
            'who has not paid the original sale amount.
            If fullCreditVoucher Then
                RadCash.Checked = False
                RadCredit.Checked = True
            ElseIf Not allowCredit AndAlso RadCredit.Checked Then
                RadCash.Checked = True
            End If

            UpdateV2PaymentUi()
        Else
            LoadBank()
        End If

        SelectAIDNo = ""
        Panel3.Visible = False

        txtQty.Text = "0"
        lblUnit.Text = ""
        SelectAIDNo = ""
        txtBarCode.Text = ""
        DgvRefundedItem.Rows.Clear()

        UpdateDgv()
        txtQty.Focus()
    End Sub
    Private Sub UpdateV2PaymentUi()
        If Not RegKey.Equals(
            "mPosReg7766",
            StringComparison.OrdinalIgnoreCase) Then

            Exit Sub
        End If

        If _v2SplitRequired Then
            cboBankName.Visible = False
            cboBankName.Enabled = False
            Exit Sub
        End If

        'Bank account selector is needed only when BANK is selected.
        'When CASH or CREDIT is selected, keep it hidden to avoid confusion.
        cboBankName.Visible =
            (Not RadCash.Checked AndAlso Not RadCredit.Checked)

        cboBankName.Enabled = cboBankName.Visible
    End Sub

    Private Sub EnsureV2SplitNoticeUi()
        If _v2SplitNoticePanel IsNot Nothing Then Exit Sub
        If RadCash Is Nothing OrElse RadCash.Parent Is Nothing Then Exit Sub

        Dim host As Control = RadCash.Parent
        Dim minLeft As Integer = RadCash.Left
        Dim minTop As Integer = RadCash.Top

        _v2PaymentRadioButtons.Clear()

        For Each control As Control In host.Controls
            If TypeOf control Is RadioButton Then
                Dim radio As RadioButton = DirectCast(control, RadioButton)
                _v2PaymentRadioButtons.Add(radio)
                minLeft = Math.Min(minLeft, radio.Left)
                minTop = Math.Min(minTop, radio.Top)
            End If
        Next

        _v2SplitNoticePanel = New Panel() With {
            .Left = minLeft,
            .Top = Math.Max(0, minTop - 4),
            .Width = Math.Max(330, host.ClientSize.Width - minLeft - 10),
            .Height = Math.Max(74, cboBankName.Bottom - minTop + 10),
            .BackColor = host.BackColor,
            .Visible = False
        }

        _v2SplitNoticeTitle = New Label() With {
            .Left = 0,
            .Top = 2,
            .Width = _v2SplitNoticePanel.Width,
            .Height = 30,
            .Font = New Font("Pyidaungsu", 11.5F, FontStyle.Bold),
            .TextAlign = ContentAlignment.MiddleLeft,
            .Text = "Payment : SPLIT"
        }

        _v2SplitNoticeDetail = New Label() With {
            .Left = 0,
            .Top = 32,
            .Width = _v2SplitNoticePanel.Width,
            .Height = 38,
            .Font = New Font("Pyidaungsu", 10.0F, FontStyle.Regular),
            .TextAlign = ContentAlignment.MiddleLeft
        }

        _v2SplitNoticePanel.Controls.Add(_v2SplitNoticeTitle)
        _v2SplitNoticePanel.Controls.Add(_v2SplitNoticeDetail)
        host.Controls.Add(_v2SplitNoticePanel)
        _v2SplitNoticePanel.BringToFront()
    End Sub

    Private Sub SetV2SplitRequiredUi(
        ByVal required As Boolean,
        ByVal returnTotal As Decimal,
        ByVal remainingPaid As Decimal,
        ByVal remainingCredit As Decimal)

        EnsureV2SplitNoticeUi()
        _v2SplitRequired = required

        If _v2SplitNoticePanel Is Nothing Then
            UpdateV2PaymentUi()
            Exit Sub
        End If

        For Each radio As RadioButton In _v2PaymentRadioButtons
            radio.Visible = Not required
        Next

        If required Then
            cboBankName.Visible = False
            cboBankName.Enabled = False

            _v2SplitNoticeTitle.Text = "Payment : SPLIT (Required)"
            _v2SplitNoticeDetail.Text =
                "Return " & returnTotal.ToString("N4") &
                " = Cash/Bank " & remainingPaid.ToString("N4") &
                " + Credit " & remainingCredit.ToString("N4") &
                "   •   Save နှိပ်၍ Split ကို Confirm လုပ်ပါ။"

            _v2SplitNoticePanel.Visible = True
            _v2SplitNoticePanel.BringToFront()
        Else
            _v2SplitNoticePanel.Visible = False
            UpdateV2PaymentUi()
        End If
    End Sub

    Private Sub RefreshV2SplitRequiredUi(ByVal returnTotal As Decimal)
        If Not RegKey.Equals(
            "mPosReg7766",
            StringComparison.OrdinalIgnoreCase) Then
            Exit Sub
        End If

        Dim voucher As SaleReturnV2VoucherInfo =
            SaleReturnV2Client.CurrentVoucher

        If voucher Is Nothing OrElse returnTotal <= 0.0001D Then
            SetV2SplitRequiredUi(False, 0D, 0D, 0D)
            Exit Sub
        End If

        Dim remainingPaid As Decimal =
            Math.Round(
                Math.Max(
                    0D,
                    voucher.PaidTotal -
                    voucher.ReturnedCashBankRefundTotal),
                4)

        Dim remainingCredit As Decimal =
            Math.Round(
                Math.Max(
                    0D,
                    voucher.CreditTotal -
                    voucher.ReturnedCreditAdjustedTotal),
                4)

        Dim remainingFinance As Decimal =
            Math.Round(remainingPaid + remainingCredit, 4)

        Dim tolerance As Decimal = 0.0001D

        'Mandatory split only when neither side can cover the Return alone,
        'but their combined remaining capacity can cover it.
        Dim required As Boolean =
            returnTotal > remainingPaid + tolerance AndAlso
            returnTotal > remainingCredit + tolerance AndAlso
            returnTotal <= remainingFinance + tolerance

        SetV2SplitRequiredUi(
            required,
            Math.Round(returnTotal, 4),
            remainingPaid,
            remainingCredit)
    End Sub

    Private Sub RadCash_CheckedChanged(
        sender As Object,
        e As EventArgs
    ) Handles RadCash.CheckedChanged

        UpdateV2PaymentUi()
    End Sub

    Private Sub RadCredit_CheckedChanged(
        sender As Object,
        e As EventArgs
    ) Handles RadCredit.CheckedChanged

        UpdateV2PaymentUi()
    End Sub

    Private Sub EditQty()
        Try
            If SelectAIDNo = "" Then
                With FrmNoData
                    .data_ = "Select Item first!"
                    .ShowDialog()
                End With
                Exit Sub
            End If

            Dim rows As DataRow() =
                FindRefundRowByUiKey(
                    SelectAIDNo)

            If rows.Count = 0 Then Exit Sub

            Dim oQty As Decimal =
                Convert.ToDecimal(
                    rows(0).Item("oQty"))

            lblUnit.Text =
                rows(0).Item("UName").ToString

            Dim eQty As Decimal =
                CDec(ChangeNumber(txtQty.Text))

            If eQty <= 0D Then
                With FrmNoData
                    .data_ =
                        "Return Qty သည် 0 ထက်ကြီးရပါမည်။"
                    .ShowDialog()
                End With
                Exit Sub
            End If

            If eQty > oQty + 0.000001D Then
                With FrmNoData
                    .data_ =
                        "ရှိသော Return Qty ထက်ကျော်လွန်နေပါသည်။"
                    .ShowDialog()
                End With
                Exit Sub
            End If

            Dim r As DataRow = rows(0)

            r.BeginEdit()
            r("mQty") = eQty
            r("isEdit") = 1
            r.EndEdit()
            r.AcceptChanges()

            txtQty.Text = "0"
            lblUnit.Text = ""
            SelectAIDNo = ""
            txtBarCode.Text = ""

            UpdateDgv()
            txtBarCode.Focus()

        Catch ex As Exception
            With FrmNoData
                .data_ = ex.Message
                .ShowDialog()
            End With
        End Try
    End Sub
    Private Sub UpdateDgv()
        Dim total As Decimal = 0D

        DgvRefundedItem.Rows.Clear()

        If UCSVr.dt_Refund Is Nothing OrElse
           UCSVr.dt_Refund.Rows.Count = 0 Then

            txtTotal.Text = "0"
            RefreshV2SplitRequiredUi(0D)
            Exit Sub
        End If

        Dim isV2 As Boolean =
            RegKey.Equals(
                "mPosReg7766",
                StringComparison.OrdinalIgnoreCase) AndAlso
            UCSVr.dt_Refund.Columns.Contains(
                "V2OriginalSaleLineId")

        Dim x As Integer = 0

        For k As Integer = 0 To UCSVr.dt_Refund.Rows.Count - 1
            Dim row As DataRow =
                UCSVr.dt_Refund.Rows(k)

            Dim qty As Decimal =
                Convert.ToDecimal(
                    row("mQty"))

            If qty <= 0D Then Continue For

            Dim lineAmount As Decimal

            If isV2 Then
                lineAmount =
                    V2RefundPreviewAmount(
                        row,
                        qty)
            Else
                lineAmount =
                    Math.Round(
                        qty *
                        Convert.ToDecimal(
                            row("Price")),
                        4)
            End If

            DgvRefundedItem.Rows.Add()

            DgvRefundedItem.Rows(x).Cells(0).Value =
                x + 1

            DgvRefundedItem.Rows(x).Cells(1).Value =
                row("StockName_o").ToString

            DgvRefundedItem.Rows(x).Cells(2).Value =
                Tp(Convert.ToDouble(qty)) &
                " " &
                row("UName").ToString

            Dim unitPreview As Decimal =
                If(
                    qty > 0D,
                    lineAmount / qty,
                    0D)

            DgvRefundedItem.Rows(x).Cells(3).Value =
                unitPreview

            DgvRefundedItem.Rows(x).Cells(4).Value =
                Tp(Convert.ToDouble(lineAmount))

            If isV2 Then
                DgvRefundedItem.Rows(x).Cells(5).Value =
                    row("V2OriginalSaleLineId")
            Else
                DgvRefundedItem.Rows(x).Cells(5).Value =
                    row("AID")
            End If

            total += lineAmount
            x += 1
        Next

        txtTotal.Text =
            Tp(Convert.ToDouble(total))

        If isV2 Then
            RefreshV2SplitRequiredUi(Math.Round(total, 4))
        End If
    End Sub
    '===============================
    Private Sub DgvRefundedItem_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DgvRefundedItem.CellFormatting
        If e.RowIndex < 0 Then Exit Sub
        If DgvRefundedItem.Columns(e.ColumnIndex).Name = "DataGridViewImageColumn2" Then
            e.Value = My.Resources.Resources.delete_in_dgv
            e.FormattingApplied = True
        End If
    End Sub
    Private Sub DgvRefundedItem_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvRefundedItem.CellClick
        If e.RowIndex < 0 Then Exit Sub
        If DgvRefundedItem.Columns(e.ColumnIndex).Name = "DataGridViewImageColumn2" Then
            ReDelQty()
        End If
    End Sub
    Private Sub ReDelQty()
        Try
            If DgvRefundedItem.CurrentRow Is Nothing Then
                Exit Sub
            End If

            Dim keyValue As String =
                Convert.ToString(
                    DgvRefundedItem.
                        CurrentRow.
                        Cells(5).
                        Value)

            Dim rows As DataRow() =
                FindRefundRowByUiKey(
                    keyValue)

            If rows.Count > 0 Then
                rows(0).Item("mQty") = 0D
                rows(0).Item("isEdit") = 0
                UpdateDgv()
            End If

        Catch ex As Exception
            With FrmNoData
                .data_ = ex.Message
                .ShowDialog()
            End With
        End Try
    End Sub
    Private Sub chkRefundAllItem_CheckedChanged(sender As Object, e As EventArgs) Handles chkRefundAllItem.CheckedChanged
        If chkRefundAllItem.Checked Then
            For k As Integer = 0 To UCSVr.dt_Refund.Rows().Count - 1
                UCSVr.dt_Refund.Rows(k).Item("mQty") = UCSVr.dt_Refund.Rows(k).Item("oQty")
                UCSVr.dt_Refund.Rows(k).Item("isEdit") = 1
            Next
        Else
            For k As Integer = 0 To UCSVr.dt_Refund.Rows().Count - 1
                UCSVr.dt_Refund.Rows(k).Item("mQty") = 0
                UCSVr.dt_Refund.Rows(k).Item("isEdit") = 0
            Next
        End If
        UpdateDgv()
    End Sub

    Private Async Sub getCB()
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("LoginCashAccount") = LoginCashAccount
            jsonObject("LoginStore") = LoginStore
            Dim jsonToSend As String = jsonObject.ToString()
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("Shop/sp_getCashAccountCashBankAmount_2", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                CashAccount_Table = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
            End If
        Catch ex As Exception

        End Try
        Me.Cursor = Cursors.Arrow
    End Sub
    Private Sub LoadBankV2()
        cboBankName.Items.Clear()

        Dim source As DataTable =
            SaleReturnV2Client.LoadPaymentAccounts()

        For Each row As DataRow In source.Rows
            Dim accountType As String =
                Convert.ToString(
                    SaleReturnV2Client.GetValue(
                        row,
                        "accountType")).
                    Trim().
                    ToUpperInvariant()

            Dim accountName As String =
                Convert.ToString(
                    SaleReturnV2Client.GetValue(
                        row,
                        "accountName")).
                    Trim()

            If accountType = "BANK" AndAlso
               accountName <> "" Then

                cboBankName.Items.Add(accountName)
            End If
        Next

        If cboBankName.Items.Count > 0 Then
            cboBankName.SelectedIndex = 0
        End If
    End Sub

    Private Function FindRefundRowByUiKey(
        ByVal keyValue As String
    ) As DataRow()

        If RegKey.Equals(
            "mPosReg7766",
            StringComparison.OrdinalIgnoreCase) AndAlso
           UCSVr.dt_Refund.Columns.Contains(
               "V2OriginalSaleLineId") Then

            Dim lineId As Long = 0

            If Long.TryParse(keyValue, lineId) Then
                Return UCSVr.dt_Refund.Select(
                    "V2OriginalSaleLineId = " &
                    lineId.ToString())
            End If

            Return New DataRow() {}
        End If

        Dim aid As Integer = ChangeNumber(keyValue)

        If aid <= 0 Then
            Return New DataRow() {}
        End If

        Return UCSVr.dt_Refund.Select(
            "AID = " &
            aid.ToString())
    End Function

    Private Function V2RefundPreviewAmount(
        ByVal row As DataRow,
        ByVal quantity As Decimal
    ) As Decimal

        If quantity <= 0D Then Return 0D

        Dim originalQty As Decimal =
            Convert.ToDecimal(
                row("V2OriginalQuantity"))

        Dim originalBase As Decimal =
            Convert.ToDecimal(
                row("V2OriginalBaseQuantity"))

        Dim remainingBase As Decimal =
            Convert.ToDecimal(
                row("V2RemainingBaseQuantity"))

        Dim factor As Decimal =
            Convert.ToDecimal(
                row("V2UnitFactorToBase"))

        Dim originalNet As Decimal =
            Convert.ToDecimal(
                row("V2NetAmount"))

        'SERVICE / no-stock V2 line:
        'BaseQuantity is intentionally 0. Return value must therefore be
        'calculated from Sale Quantity, not BaseQuantity.
        If originalBase <= 0D Then
            If originalQty <= 0D Then Return 0D

            Dim remainingQty As Decimal =
                Convert.ToDecimal(
                    row("oQty"))

            If quantity >
               remainingQty + 0.000001D Then

                Throw New InvalidOperationException(
                    "Return Qty သည် remaining quantity ထက်များနေပါသည်။")
            End If

            Return Math.Round(
                originalNet *
                quantity /
                originalQty,
                4)
        End If

        If factor <= 0D Then
            Throw New InvalidOperationException(
                "Sale Unit Factor is invalid.")
        End If

        Dim requestBase As Decimal =
            Math.Round(
                quantity * factor,
                6)

        If requestBase >
           remainingBase + 0.000001D Then

            Throw New InvalidOperationException(
                "Return Qty သည် remaining quantity ထက်များနေပါသည်။")
        End If

        'Server is authoritative. This proportional preview is also used
        'as the payment request amount; SQL allows 0.01 settlement tolerance.
        Return Math.Round(
            originalNet *
            requestBase /
            originalBase,
            4)
    End Function

    Private Sub LoadBank()
        Try
            If CashAccount_Table.Rows.Count = 0 Then
                getCB()
            End If
        Catch ex As Exception
            getCB()
        End Try
        cboBankName.Items.Clear()
        For i As Integer = 0 To CashAccount_Table.Rows.Count - 1
            If CashAccount_Table.Rows(i).Item("Account") <> "CASH" And CashAccount_Table.Rows(i).Item("Account") <> "" Then
                cboBankName.Items.Add(CashAccount_Table.Rows(i).Item("Account"))
            End If
        Next
        'cboBankName.DataSource = CashAccount_Table
        'cboBankName.DisplayMember = "Account"
        Try
            cboBankName.SelectedIndex = 0
        Catch ex As Exception

        End Try
    End Sub
    Private Sub Edit_PurchaseingV2(
        ByVal remark As String)

        V2LastSaveSuccess = False

        If Not Intr_Condi Then
            With FrmNoData
                .data_ =
                    "Sale Return V2 ကို ONLINE mode ဖြင့်သာ အသုံးပြုနိုင်ပါသည်။"
                .ShowDialog()
            End With
            Exit Sub
        End If

        Dim voucher As SaleReturnV2VoucherInfo =
            SaleReturnV2Client.CurrentVoucher

        If voucher Is Nothing OrElse
           voucher.SaleId <= 0 Then

            With FrmNoData
                .data_ =
                    "Sale Return V2 voucher data မရှိပါ။ Voucher ကို ပြန်ရွေးပါ။"
                .ShowDialog()
            End With
            Exit Sub
        End If

        'Always refresh the authoritative voucher immediately before POST.
        'This is important for partial/multiple returns because another return
        'may already have consumed part of the original Paid/Credit capacity.
        Try
            voucher =
                SaleReturnV2Client.GetVoucher(
                    voucher.SaleNo,
                    LoginStore)
        Catch ex As Exception
            With FrmNoData
                .data_ =
                    "Sale Return V2 voucher ကို Save မလုပ်မီ refresh မရပါ။" & vbCrLf &
                    ex.Message
                .ShowDialog()
            End With
            Exit Sub
        End Try

        If voucher Is Nothing OrElse voucher.SaleId <= 0 Then
            With FrmNoData
                .data_ =
                    "Sale Return V2 voucher refresh data မရရှိပါ။"
                .ShowDialog()
            End With
            Exit Sub
        End If

        Dim quantities As New Dictionary(Of Long, Decimal)()
        Dim selectedLines As New List(Of SaleReturnV2LineInfo)()
        Dim returnTotal As Decimal = 0D

        For Each row As DataRow In UCSVr.dt_Refund.Rows
            If Convert.ToInt32(row("isEdit")) <> 1 Then
                Continue For
            End If

            Dim qty As Decimal =
                Convert.ToDecimal(
                    row("mQty"))

            If qty <= 0D Then Continue For

            Dim saleLineId As Long =
                Convert.ToInt64(
                    row("V2OriginalSaleLineId"))

            Dim line As SaleReturnV2LineInfo =
                voucher.Lines.
                    FirstOrDefault(
                        Function(x)
                            Return x.SaleLineId = saleLineId
                        End Function)

            If line Is Nothing Then
                Throw New InvalidOperationException(
                    "SaleLineId " &
                    saleLineId.ToString() &
                    " ကို V2 voucher data တွင်မတွေ့ပါ။")
            End If

            quantities(saleLineId) = qty
            selectedLines.Add(line)

            returnTotal +=
                V2RefundPreviewAmount(
                    row,
                    qty)
        Next

        returnTotal =
            Math.Round(
                returnTotal,
                4)

        If selectedLines.Count = 0 Then
            With FrmNoData
                .data_ =
                    "Refund လုပ်ရန် Data မရှိပါ။"
                .ShowDialog()
            End With
            Exit Sub
        End If

        'Dim payments As New List(Of SaleReturnV2PaymentInfo)()
        'Dim tolerance As Decimal = 0.0001D

        ''Recalculate from the refreshed authoritative header values as an
        ''additional client-side safety check. The SP also returns the precomputed
        ''Remaining* values; both calculations must describe the same capacity.
        'Dim remainingPaidCalculated As Decimal =
        '    Math.Round(
        '        Math.Max(
        '            0D,
        '            voucher.PaidTotal -
        '            voucher.ReturnedCashBankRefundTotal),
        '        4)

        'Dim remainingCreditCalculated As Decimal =
        '    Math.Round(
        '        Math.Max(
        '            0D,
        '            voucher.CreditTotal -
        '            voucher.ReturnedCreditAdjustedTotal),
        '        4)

        'Dim remainingPaid As Decimal =
        '    Math.Round(
        '        Math.Max(0D, voucher.RemainingPaidRefundable),
        '        4)

        'Dim remainingCredit As Decimal =
        '    Math.Round(
        '        Math.Max(0D, voucher.RemainingCreditAdjustable),
        '        4)

        ''Prefer the independently recalculated values if the serialized
        ''Remaining* values differ. This prevents a stale cached value from
        ''building an invalid CASH/BANK-only payload.
        'If Math.Abs(remainingPaid - remainingPaidCalculated) > tolerance Then
        '    remainingPaid = remainingPaidCalculated
        'End If

        'If Math.Abs(remainingCredit - remainingCreditCalculated) > tolerance Then
        '    remainingCredit = remainingCreditCalculated
        'End If

        'Dim remainingFinance As Decimal =
        '    Math.Round(remainingPaid + remainingCredit, 4)

        'If returnTotal > remainingFinance + tolerance Then
        '    With FrmNoData
        '        .data_ =
        '            "Return Amount သည် ကျန် Financial Return Amount ထက်ကျော်နေပါသည်။" & vbCrLf &
        '            "Return = " & returnTotal.ToString("N4") & vbCrLf &
        '            "Paid Remaining = " & remainingPaid.ToString("N4") & vbCrLf &
        '            "Credit Remaining = " & remainingCredit.ToString("N4")
        '        .ShowDialog()
        '    End With
        '    Exit Sub
        'End If

        'If IsV2FullCreditVoucher(voucher) AndAlso
        '   Not RadCredit.Checked Then

        '    With FrmNoData
        '        .data_ =
        '            "ဒီ Sale Voucher သည် အကြွေးအပြည့်ရောင်းထားသော Voucher ဖြစ်သောကြောင့် Return ကို Credit ဖြင့်သာ ပြန်လျှော့ရပါမည်။"
        '        .ShowDialog()
        '    End With
        '    Exit Sub
        'End If

        'If returnTotal > 0D Then
        '    If RadCredit.Checked Then
        '        If Not voucher.CustomerId.HasValue OrElse
        '           remainingCredit <= tolerance Then

        '            With FrmNoData
        '                .data_ =
        '                    "ဒီ Sale Voucher တွင် Credit Return လက်ကျန်မရှိပါ။"
        '                .ShowDialog()
        '            End With
        '            Exit Sub
        '        End If

        '        If returnTotal <= remainingCredit + tolerance Then
        '            payments.Add(
        '                New SaleReturnV2PaymentInfo With {
        '                    .PaymentNo = 1,
        '                    .PaymentMethod = "CREDIT",
        '                    .PaymentAccountId = Nothing,
        '                    .AccountName = Nothing,
        '                    .Amount = returnTotal,
        '                    .ReferenceNo = Nothing
        '                })
        '        Else
        '            'The selected CREDIT portion is not enough for this Return.
        '            'Open the real split UI instead of only showing a Yes/No message.
        '            Using splitForm As New FrmSaleReturnPaymentSplitV2(
        '                returnTotal,
        '                remainingPaid,
        '                remainingCredit,
        '                "CREDIT",
        '                cboBankName.Text.Trim())

        '                If splitForm.ShowDialog(Me) <> DialogResult.OK Then
        '                    Exit Sub
        '                End If

        '                payments =
        '                    New List(Of SaleReturnV2PaymentInfo)(
        '                        splitForm.Payments)
        '            End Using
        '        End If

        '    Else
        '        'CASH or BANK is the selected paid-refund method.
        '        Dim paidAmount As Decimal =
        '            Math.Round(
        '                Math.Min(returnTotal, remainingPaid),
        '                4)

        '        Dim creditAmount As Decimal =
        '            Math.Round(
        '                returnTotal - paidAmount,
        '                4)

        '        If creditAmount > tolerance Then
        '            If Not voucher.CustomerId.HasValue OrElse
        '               remainingCredit + tolerance < creditAmount Then

        '                With FrmNoData
        '                    .data_ =
        '                        "Credit Return လက်ကျန်မလုံလောက်ပါ။" & vbCrLf &
        '                        "Required Credit = " & creditAmount.ToString("N4") & vbCrLf &
        '                        "Credit Remaining = " & remainingCredit.ToString("N4")
        '                    .ShowDialog()
        '                End With
        '                Exit Sub
        '            End If

        '            Dim preferredMethod As String =
        '                If(RadCash.Checked, "CASH", "BANK")

        '            'A mixed Return requires a visible split UI so the user can
        '            'review/change CASH, BANK and CREDIT amounts before POST.
        '            Using splitForm As New FrmSaleReturnPaymentSplitV2(
        '                returnTotal,
        '                remainingPaid,
        '                remainingCredit,
        '                preferredMethod,
        '                cboBankName.Text.Trim())

        '                If splitForm.ShowDialog(Me) <> DialogResult.OK Then
        '                    Exit Sub
        '                End If

        '                payments =
        '                    New List(Of SaleReturnV2PaymentInfo)(
        '                        splitForm.Payments)
        '            End Using

        '        Else
        '            Dim paymentNo As Integer = 1

        '            If RadCash.Checked Then
        '                Dim account As SaleReturnV2PaymentAccountInfo =
        '                    SaleReturnV2Client.
        '                        ResolvePaymentAccount(
        '                            "CASH",
        '                            LoginCashAccount)

        '                payments.Add(
        '                    New SaleReturnV2PaymentInfo With {
        '                        .PaymentNo = paymentNo,
        '                        .PaymentMethod = "CASH",
        '                        .PaymentAccountId = account.PaymentAccountId,
        '                        .AccountName = account.AccountName,
        '                        .Amount = returnTotal,
        '                        .ReferenceNo = Nothing
        '                    })
        '            Else
        '                Dim bankName As String =
        '                    cboBankName.Text.Trim()

        '                If bankName = "" Then
        '                    With FrmNoData
        '                        .data_ = "ဘဏ်အမည်ရွေးချယ်ပါ။"
        '                        .ShowDialog()
        '                    End With
        '                    Exit Sub
        '                End If

        '                Dim account As SaleReturnV2PaymentAccountInfo =
        '                    SaleReturnV2Client.
        '                        ResolvePaymentAccount(
        '                            "BANK",
        '                            bankName)

        '                payments.Add(
        '                    New SaleReturnV2PaymentInfo With {
        '                        .PaymentNo = paymentNo,
        '                        .PaymentMethod = "BANK",
        '                        .PaymentAccountId = account.PaymentAccountId,
        '                        .AccountName = account.AccountName,
        '                        .Amount = returnTotal,
        '                        .ReferenceNo = Nothing
        '                    })
        '            End If
        '        End If
        '    End If
        'End If

        ''Final local guard before sending JSON. SQL remains authoritative,
        ''but the POS must never knowingly send a payment split that exceeds the
        ''remaining Paid/Credit portions of the original voucher.
        'Dim paymentCashBankTotal As Decimal = 0D
        'Dim paymentCreditTotal As Decimal = 0D

        'For Each payment As SaleReturnV2PaymentInfo In payments
        '    Dim method As String =
        '        If(payment.PaymentMethod, "").Trim().ToUpperInvariant()

        '    If method = "CASH" OrElse method = "BANK" Then
        '        paymentCashBankTotal += payment.Amount
        '    ElseIf method = "CREDIT" Then
        '        paymentCreditTotal += payment.Amount
        '    End If
        'Next

        'paymentCashBankTotal = Math.Round(paymentCashBankTotal, 4)
        'paymentCreditTotal = Math.Round(paymentCreditTotal, 4)

        'Dim paymentGrandTotal As Decimal =
        '    Math.Round(paymentCashBankTotal + paymentCreditTotal, 4)

        'If Math.Abs(paymentGrandTotal - returnTotal) > tolerance Then
        '    With FrmNoData
        '        .data_ =
        '            "Sale Return Payment Split မကိုက်ပါ။" & vbCrLf &
        '            "Return = " & returnTotal.ToString("N4") & vbCrLf &
        '            "Payment = " & paymentGrandTotal.ToString("N4")
        '        .ShowDialog()
        '    End With
        '    Exit Sub
        'End If

        'If paymentCashBankTotal > remainingPaid + tolerance Then
        '    With FrmNoData
        '        .data_ =
        '            "Cash/Bank Return Amount သည် ကျန် Paid portion ထက်ကျော်နေပါသည်။" & vbCrLf &
        '            "Cash/Bank = " & paymentCashBankTotal.ToString("N4") & vbCrLf &
        '            "Paid Remaining = " & remainingPaid.ToString("N4")
        '        .ShowDialog()
        '    End With
        '    Exit Sub
        'End If

        'If paymentCreditTotal > remainingCredit + tolerance Then
        '    With FrmNoData
        '        .data_ =
        '            "Credit Return Amount သည် ကျန် Credit portion ထက်ကျော်နေပါသည်။" & vbCrLf &
        '            "Credit = " & paymentCreditTotal.ToString("N4") & vbCrLf &
        '            "Credit Remaining = " & remainingCredit.ToString("N4")
        '        .ShowDialog()
        '    End With
        '    Exit Sub
        'End If
        Dim payments As New List(Of SaleReturnV2PaymentInfo)()
        Dim tolerance As Decimal = 0.0001D

        Dim isCodVoucher As Boolean =
    String.Equals(
        If(voucher.SaleType, "").Trim(),
        "COD",
        StringComparison.OrdinalIgnoreCase)

        '==========================================================
        ' Remaining financial capacity
        ' CASH/CREDIT  -> Paid + Credit
        ' COD          -> Delivery Receivable
        '==========================================================
        Dim remainingPaidCalculated As Decimal =
    Math.Round(
        Math.Max(
            0D,
            voucher.PaidTotal -
            voucher.ReturnedCashBankRefundTotal),
        4)

        Dim remainingCreditCalculated As Decimal =
    Math.Round(
        Math.Max(
            0D,
            voucher.CreditTotal -
            voucher.ReturnedCreditAdjustedTotal),
        4)

        Dim remainingDeliveryCalculated As Decimal =
    Math.Round(
        Math.Max(
            0D,
            voucher.DeliveryReceivableTotal -
            voucher.ReturnedDeliveryReceivableAdjustedTotal),
        4)

        Dim remainingPaid As Decimal =
    Math.Round(
        Math.Max(
            0D,
            voucher.RemainingPaidRefundable),
        4)

        Dim remainingCredit As Decimal =
    Math.Round(
        Math.Max(
            0D,
            voucher.RemainingCreditAdjustable),
        4)

        Dim remainingDelivery As Decimal =
    Math.Round(
        Math.Max(
            0D,
            voucher.RemainingDeliveryReceivableAdjustable),
        4)

        'Protect against stale serialized Remaining* values.
        If Math.Abs(remainingPaid - remainingPaidCalculated) > tolerance Then
            remainingPaid = remainingPaidCalculated
        End If

        If Math.Abs(remainingCredit - remainingCreditCalculated) > tolerance Then
            remainingCredit = remainingCreditCalculated
        End If

        If Math.Abs(remainingDelivery - remainingDeliveryCalculated) > tolerance Then
            remainingDelivery = remainingDeliveryCalculated
        End If

        Dim remainingFinance As Decimal

        If isCodVoucher Then
            remainingFinance = remainingDelivery
        Else
            remainingFinance =
        Math.Round(
            remainingPaid + remainingCredit,
            4)
        End If

        If returnTotal > remainingFinance + tolerance Then
            With FrmNoData
                If isCodVoucher Then
                    .data_ =
                "Return Amount သည် ကျန် Delivery Receivable Amount ထက်ကျော်နေပါသည်။" & vbCrLf &
                "Return = " & returnTotal.ToString("N4") & vbCrLf &
                "Delivery Remaining = " & remainingDelivery.ToString("N4")
                Else
                    .data_ =
                "Return Amount သည် ကျန် Financial Return Amount ထက်ကျော်နေပါသည်။" & vbCrLf &
                "Return = " & returnTotal.ToString("N4") & vbCrLf &
                "Paid Remaining = " & remainingPaid.ToString("N4") & vbCrLf &
                "Credit Remaining = " & remainingCredit.ToString("N4")
                End If

                .ShowDialog()
            End With
            Exit Sub
        End If

        '==========================================================
        ' COD Return:
        '   No CASH/BANK refund
        '   No CREDIT adjustment
        '   No SaleReturnPaymentV2 rows
        '
        ' Normal CASH/CREDIT Sale Return:
        '   Keep existing payment/refund flow
        '==========================================================
        If Not isCodVoucher Then

            If IsV2FullCreditVoucher(voucher) AndAlso
       Not RadCredit.Checked Then

                With FrmNoData
                    .data_ =
                "ဒီ Sale Voucher သည် အကြွေးအပြည့်ရောင်းထားသော Voucher ဖြစ်သောကြောင့် Return ကို Credit ဖြင့်သာ ပြန်လျှော့ရပါမည်။"
                    .ShowDialog()
                End With
                Exit Sub
            End If

            If returnTotal > 0D Then

                If RadCredit.Checked Then

                    If Not voucher.CustomerId.HasValue OrElse
               remainingCredit <= tolerance Then

                        With FrmNoData
                            .data_ =
                        "ဒီ Sale Voucher တွင် Credit Return လက်ကျန်မရှိပါ။"
                            .ShowDialog()
                        End With
                        Exit Sub
                    End If

                    If returnTotal <= remainingCredit + tolerance Then

                        payments.Add(
                    New SaleReturnV2PaymentInfo With {
                        .PaymentNo = 1,
                        .PaymentMethod = "CREDIT",
                        .PaymentAccountId = Nothing,
                        .AccountName = Nothing,
                        .Amount = returnTotal,
                        .ReferenceNo = Nothing
                    })

                    Else

                        Using splitForm As New FrmSaleReturnPaymentSplitV2(
                    returnTotal,
                    remainingPaid,
                    remainingCredit,
                    "CREDIT",
                    cboBankName.Text.Trim())

                            If splitForm.ShowDialog(Me) <> DialogResult.OK Then
                                Exit Sub
                            End If

                            payments =
                        New List(Of SaleReturnV2PaymentInfo)(
                            splitForm.Payments)
                        End Using

                    End If

                Else

                    'CASH or BANK is the selected paid-refund method.
                    Dim paidAmount As Decimal =
                Math.Round(
                    Math.Min(
                        returnTotal,
                        remainingPaid),
                    4)

                    Dim creditAmount As Decimal =
                Math.Round(
                    returnTotal - paidAmount,
                    4)

                    If creditAmount > tolerance Then

                        If Not voucher.CustomerId.HasValue OrElse
                   remainingCredit + tolerance < creditAmount Then

                            With FrmNoData
                                .data_ =
                            "Credit Return လက်ကျန်မလုံလောက်ပါ။" & vbCrLf &
                            "Required Credit = " & creditAmount.ToString("N4") & vbCrLf &
                            "Credit Remaining = " & remainingCredit.ToString("N4")
                                .ShowDialog()
                            End With
                            Exit Sub
                        End If

                        Dim preferredMethod As String =
                    If(
                        RadCash.Checked,
                        "CASH",
                        "BANK")

                        Using splitForm As New FrmSaleReturnPaymentSplitV2(
                    returnTotal,
                    remainingPaid,
                    remainingCredit,
                    preferredMethod,
                    cboBankName.Text.Trim())

                            If splitForm.ShowDialog(Me) <> DialogResult.OK Then
                                Exit Sub
                            End If

                            payments =
                        New List(Of SaleReturnV2PaymentInfo)(
                            splitForm.Payments)
                        End Using

                    Else

                        Dim paymentNo As Integer = 1

                        If RadCash.Checked Then

                            Dim account As SaleReturnV2PaymentAccountInfo =
                        SaleReturnV2Client.
                            ResolvePaymentAccount(
                                "CASH",
                                LoginCashAccount)

                            payments.Add(
                        New SaleReturnV2PaymentInfo With {
                            .PaymentNo = paymentNo,
                            .PaymentMethod = "CASH",
                            .PaymentAccountId = account.PaymentAccountId,
                            .AccountName = account.AccountName,
                            .Amount = returnTotal,
                            .ReferenceNo = Nothing
                        })

                        Else

                            Dim bankName As String =
                        cboBankName.Text.Trim()

                            If bankName = "" Then
                                With FrmNoData
                                    .data_ = "ဘဏ်အမည်ရွေးချယ်ပါ။"
                                    .ShowDialog()
                                End With
                                Exit Sub
                            End If

                            Dim account As SaleReturnV2PaymentAccountInfo =
                        SaleReturnV2Client.
                            ResolvePaymentAccount(
                                "BANK",
                                bankName)

                            payments.Add(
                        New SaleReturnV2PaymentInfo With {
                            .PaymentNo = paymentNo,
                            .PaymentMethod = "BANK",
                            .PaymentAccountId = account.PaymentAccountId,
                            .AccountName = account.AccountName,
                            .Amount = returnTotal,
                            .ReferenceNo = Nothing
                        })

                        End If
                    End If
                End If
            End If
        End If

        '==========================================================
        ' Final local payment guard
        '==========================================================
        Dim paymentCashBankTotal As Decimal = 0D
        Dim paymentCreditTotal As Decimal = 0D

        For Each payment As SaleReturnV2PaymentInfo In payments

            Dim method As String =
        If(
            payment.PaymentMethod,
            "").Trim().ToUpperInvariant()

            If method = "CASH" OrElse
       method = "BANK" Then

                paymentCashBankTotal += payment.Amount

            ElseIf method = "CREDIT" Then

                paymentCreditTotal += payment.Amount
            End If
        Next

        paymentCashBankTotal =
    Math.Round(
        paymentCashBankTotal,
        4)

        paymentCreditTotal =
    Math.Round(
        paymentCreditTotal,
        4)

        If isCodVoucher Then

            'COD must NEVER send SaleReturnPaymentV2 rows.
            If payments.Count > 0 Then
                With FrmNoData
                    .data_ =
                "COD Sale Return တွင် Cash/Bank/Credit Payment Row မရှိရပါ။"
                    .ShowDialog()
                End With
                Exit Sub
            End If

        Else

            Dim paymentGrandTotal As Decimal =
        Math.Round(
            paymentCashBankTotal +
            paymentCreditTotal,
            4)

            If Math.Abs(
        paymentGrandTotal -
        returnTotal) > tolerance Then

                With FrmNoData
                    .data_ =
                "Sale Return Payment Split မကိုက်ပါ။" & vbCrLf &
                "Return = " & returnTotal.ToString("N4") & vbCrLf &
                "Payment = " & paymentGrandTotal.ToString("N4")
                    .ShowDialog()
                End With
                Exit Sub
            End If

            If paymentCashBankTotal >
       remainingPaid + tolerance Then

                With FrmNoData
                    .data_ =
                "Cash/Bank Return Amount သည် ကျန် Paid portion ထက်ကျော်နေပါသည်။" & vbCrLf &
                "Cash/Bank = " & paymentCashBankTotal.ToString("N4") & vbCrLf &
                "Paid Remaining = " & remainingPaid.ToString("N4")
                    .ShowDialog()
                End With
                Exit Sub
            End If

            If paymentCreditTotal >
       remainingCredit + tolerance Then

                With FrmNoData
                    .data_ =
                "Credit Return Amount သည် ကျန် Credit portion ထက်ကျော်နေပါသည်။" & vbCrLf &
                "Credit = " & paymentCreditTotal.ToString("N4") & vbCrLf &
                "Credit Remaining = " & remainingCredit.ToString("N4")
                    .ShowDialog()
                End With
                Exit Sub
            End If

        End If
        EnsureSaleReturnV2RetryIdentity(
            voucher.SaleId)

        Me.Cursor = Cursors.WaitCursor

        Dim result As SaleReturnV2PostInfo =
            SaleReturnV2Client.PostReturn(
                _saleReturnV2ReturnNo,
                _saleReturnV2ClientRequestId,
                voucher.SaleId,
                remark,
                selectedLines,
                quantities,
                payments)

        Me.Cursor = Cursors.Arrow

        If Not result.Success Then
            With FrmNoData
                .data_ = result.Message
                .ShowDialog()
            End With
            Exit Sub
        End If

        'Use server-calculated authoritative return amount for print.
        Print(
            Convert.ToDouble(
                result.NetReturnAmount))

        V2LastSaveSuccess = True

        With FrmNoData
            If result.AlreadyPosted Then
                .data_ = "Sale Return ပြီးသားဖြစ်ပါသည်။"
            Else
                .data_ = "Sale Return Complete!"
            End If
            .ShowDialog()
        End With

        For Each row As DataRow In UCSVr.dt_Refund.Rows
            row("mQty") = 0D
            row("isEdit") = 0
        Next

        DgvRefundedItem.Rows.Clear()

        ResetSaleReturnV2RetryIdentity()
    End Sub

    Public Sub Edit_Purchaseing(ByVal DelStd As Boolean, ByVal rmk As String)
        If RegKey.Equals(
            "mPosReg7766",
            StringComparison.OrdinalIgnoreCase) Then

            Edit_PurchaseingV2(rmk)
            Exit Sub
        End If

        Try

            If Intr_Condi = True Then
                Dim isCreditSale As Integer = UCSVr.dt_Refund.Rows(0).Item("isCrdSale")
                Dim CID_ As Integer = UCSVr.dt_Refund.Rows(0).Item("CID")
                Dim isCrdeit_ As Boolean = False
                'Start 
                If isCreditSale = 1 And CID_ <> 0 Then
                    'With FrmReturnCashOrCreditvb
                    '.ShowDialog()
                    isCrdeit_ = RadCredit.Checked '.isCredit
                    'End With
                End If
                'End

                Dim DefAmt As Double = 0
                Dim Store As String = ""
                Dim CashBank As String = ""
                If isCrdeit_ = False Then ' false လက်ငင် - ငွေပြန်အမ်း
                    If RadCash.Checked Then
                        CashBank = "CASH"
                    Else
                        CashBank = cboBankName.Text 'CASH မပါရ
                        If CashBank = "" Then
                            With FrmNoData
                                .data_ = "ဘဏ်အမည်ရွေးချယ်ပါ။"
                                .ShowDialog()
                            End With
                            Exit Sub
                        End If
                        'With FrmRefundCashBank
                        '    .ShowDialog()
                        '    If .isReturn = False Then Exit Sub
                        '    CashBank = .cboBankName.Text 'CASH မပါရ
                        'End With
                    End If
                End If

                'Qty * ((Price + Tax) - Discount)
                For j As Integer = 0 To UCSVr.dt_Refund.Rows().Count - 1
                    With UCSVr.dt_Refund.Rows(j)
                        If .Item("isEdit") = 1 And .Item("isFOC") = 0 Then
                            DefAmt += .Item("mQty") * .Item("Price")
                        End If
                    End With
                Next

                Dim ReFundAmt As Double = DefAmt
                Prt_Vr_DGV_2.Rows.Clear()
                Dim p As Integer = 0
                Dim PrintAmt As Double = 0 'ChangeNumber(txtAmount.Text)
                Dim orderListnew As New List(Of Dictionary(Of String, String))()
                For j As Integer = 0 To UCSVr.dt_Refund.Rows().Count - 1
                    With UCSVr.dt_Refund.Rows(j)
                        If .Item("isEdit") = 1 Then
                            Dim map As New Dictionary(Of String, String)()
                            map("SaveSuName") = .Item("SaveSuName").ToString
                            map("SaveSuQtyFList") = .Item("SaveSuQtyFList").ToString
                            map("SaveSuQty") = .Item("SaveSuQty").ToString
                            map("K_BPrice") = .Item("PPrice").ToString ' .Cells(9).Value.ToString()
                            map("K_Bcode") = .Item("Barcode").ToString ' .Cells(7).Value.ToString()
                            map("K_Store") = .Item("Store").ToString '  .Cells(8).Value.ToString()
                            map("AID") = .Item("AID").ToString '  .Cells(10).Value.ToString()
                            map("isConsign") = .Item("isConsign").ToString '  .Cells(18).Value.ToString()
                            map("IMEI") = .Item("IMEI").ToString '  .Cells(17).Value.ToString()
                            map("ReduceRQty") = .Item("mQty").ToString '  .Cells(24).Value.ToString()
                            map("sUName") = .Item("UName").ToString '  .Cells(33).Value.ToString() ' အသစ်ထည့်ထား
                            map("StockName") = .Item("StockName_o").ToString '  .Cells(1).Value.ToString() ' အသစ်ထည့်ထား
                            map("Price") = .Item("Price").ToString '  .Cells(3).Value.ToString() ' အသစ်ထည့်ထား 
                            'Print
                            Prt_Vr_DGV_2.Rows.Add()
                            Prt_Vr_DGV_2.Rows(p).Cells(0).Value = p + 1
                            Prt_Vr_DGV_2.Rows(p).Cells(1).Value = .Item("StockName_o").ToString
                            Prt_Vr_DGV_2.Rows(p).Cells(2).Value = .Item("mQty").ToString & " " & .Item("UName").ToString
                            Prt_Vr_DGV_2.Rows(p).Cells(3).Value = .Item("Price").ToString
                            Prt_Vr_DGV_2.Rows(p).Cells(4).Value = Tp(.Item("Price") * .Item("mQty")) ' Tpc(.Cells(8).Value)
                            Prt_Vr_DGV_2.Rows(p).Cells(5).Value = "0" 'Tpc(Dis)
                            Prt_Vr_DGV_2.Rows(p).Cells(6).Value = .Item("UName").ToString
                            Prt_Vr_DGV_2.Rows(p).Cells(7).Value = ""
                            PrintAmt += (.Item("Price") * .Item("mQty"))
                            p += 1
                            'End Prin
                            '#########
                            'ဒီနေရာကျန်
                            orderListnew.Add(map)
                        End If
                    End With
                Next

                If isCrdeit_ = True Then 'true ဆိုရင် ငွေ ပြန်မအမ်းတော့ဘူး /  false လက်ငင် - ငွေပြန်အမ်း
                    ReFundAmt = 0
                End If

                Dim jsonObjectnew As New JObject()
                jsonObjectnew("Rmk") = rmk
                jsonObjectnew("Selected_SalePerson") = Selected_SalePerson
                jsonObjectnew("CashBank") = CashBank
                jsonObjectnew("LoginDate") = LoginDate.ToString("yyyy-MM-dd")
                jsonObjectnew("RegKey") = RegKey
                jsonObjectnew("is_ImeiUsed") = is_ImeiUsed.ToString
                jsonObjectnew("is_ExpiredUsed") = is_ExpiredUsed.ToString
                jsonObjectnew("VrNo") = UCSVr.SelectedVouNo
                jsonObjectnew("ReFundAmt") = ReFundAmt.ToString
                jsonObjectnew("LoginStore") = LoginStore
                jsonObjectnew("LoginCashAccount") = LoginCashAccount
                jsonObjectnew("isCreditSale") = isCreditSale.ToString
                jsonObjectnew("RegAcNo") = RegAcNo
                jsonObjectnew("is_Consigment") = is_Consigment.ToString
                jsonObjectnew("CID_") = CID_.ToString
                jsonObjectnew("LogType") = "Sale refund" 'rtnType
                'Dim isFIFO_Lifi As Integer = 0
                'If St_GpCalculationType = 2 Then isFIFO_Lifi = 1
                'If St_GpCalculationType = 3 Then isFIFO_Lifi = 2
                'jsonObjectnew("FifoLifo") = isFIFO_Lifi.ToString

                jsonObjectnew("address") = JArray.FromObject(orderListnew)
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Me.Cursor = Cursors.WaitCursor
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/Edit_Refund_Sale", jsonToSendnew)
                Me.Cursor = Cursors.Arrow
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        Print(PrintAmt)
                        'Try
                        '    UCSVr.Dgv_Vr.Rows.Remove(UCSVr.Dgv_Vr.CurrentRow)
                        'Catch ex As Exception
                        '    UCSVr.Dgv_Vr.Rows.Clear()
                        'End Try
                        'UCSVr.dt_Refund.Rows.Clear()
                        'UCSVr.Dgv_Refund.Rows.Clear()
                        DgvRefundedItem.Rows.Clear()
                        'Empty()
                    End If
                    MsgBox(responseDictnew("message").ToString())
                End If
            Else
                MsgBox("Offline mode ဖြင့် သုံးမရပါ")
            End If
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub Print(ByVal amt As Double)
        If RadNotPrint.Checked = False Then
            Dim Lbl_P() As String
            ReDim Lbl_P(9)
            Lbl_P(0) = ""
            Lbl_P(1) = ""
            Lbl_P(2) = ""
            Lbl_P(3) = ""
            Lbl_P(4) = "စုစုပေါင်း"
            Lbl_P(5) = ""
            Lbl_P(6) = ""
            Lbl_P(7) = ""
            Lbl_P(8) = ""
            Lbl_P(9) = ""
            '        P_lbl_5 = Ar_lbl(4)
            VouFooterList = New List(Of Tuple(Of String, String, Boolean))()
            VouFooterList.Add(Tuple.Create("စုစုပေါင်း", Tpc(amt), False))

            Dim Lbl_Dta() As String
            ReDim Lbl_Dta(9)
            Lbl_Dta(0) = ""
            Lbl_Dta(1) = ""
            Lbl_Dta(2) = ""
            Lbl_Dta(3) = ""
            Lbl_Dta(4) = Tp(amt)
            Lbl_Dta(5) = ""
            Lbl_Dta(6) = ""
            Lbl_Dta(7) = ""
            Lbl_Dta(8) = ""
            Lbl_Dta(9) = ""

            Dim V_lbl() As String
            ReDim V_lbl(11)
            V_lbl(0) = cName
            V_lbl(1) = "Sale Refund Voucher"
            V_lbl(2) = ""
            V_lbl(3) = UCSVr.SelectedVouNo
            V_lbl(4) = LoginDate & ": " & TimeOfDay()
            V_lbl(5) = RegAcNo
            V_lbl(6) = ""
            V_lbl(7) = "0"
            V_lbl(8) = ""
            V_lbl(9) = ""
            V_lbl(10) = ""
            Global_Print(Lbl_P, Lbl_Dta, V_lbl, True, x_PrinterName, x_CrPrintVrSize, cName, 1, "Simple", 0)
        End If
    End Sub
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Try
            Dim rows As DataRow() =
                UCSVr.dt_Refund.Select(
                    "isEdit = 1")

            If rows.Count = 0 Then
                MsgBox("Refund လုပ်ရန် Data မရှိပါ။")
                Exit Sub
            End If

            With FrmSetRntRmk
                .ShowDialog()

                If Not .isReturn Then
                    Exit Sub
                End If

                Edit_Purchaseing(
                    False,
                    .txtRmk.Text)
            End With

            If RegKey.Equals(
                "mPosReg7766",
                StringComparison.OrdinalIgnoreCase) Then

                If Not V2LastSaveSuccess Then
                    Exit Sub
                End If
            End If

            UCSVr.SelectedVouNo = ""
            Me.Close()

        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox(ex.Message)
        End Try
    End Sub
    'SearchFrom Saled Item
    Private Sub txtBarCode_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtBarCode.TextChanged
        If txtBarCode.Text <> "" Then
            Panel3.Visible = True
            Find_List()
            'Find_List("(UPPER(Barcode) like UPPER('" & txtBarCode.Text & "%') or UPPER(SrtSName) like UPPER('" &
            '          txtBarCode.Text & "%'))  and UPPER(Store) = UPPER('" & LoginStore & "')  order by Barcode")
        Else
            Panel3.Visible = False
        End If
    End Sub
    Private Sub Find_List()
        Try
            DataGridView2.Rows.Clear()

            Dim findText As String =
                txtBarCode.Text.Replace("'", "''").
                                Replace("[", "[[]").
                                Replace("%", "[%]").
                                Replace("*", "[*]")

            Dim rows As DataRow() =
                UCSVr.dt_Refund.Select(
                    "StockName Like '" & findText & "%' or Barcode Like '" & findText & "%'")
            If rows.Count > 0 Then
                'rows(0).Item("mQty") = 0
                For j As Integer = 0 To rows.Count - 1
                    DataGridView2.Rows.Add()
                    With rows(j)
                        DataGridView2.Rows(j).Cells(0).Value = .Item("Barcode").ToString
                        DataGridView2.Rows(j).Cells(1).Value = .Item("StockName").ToString
                        DataGridView2.Rows(j).Cells(2).Value = .Item("UName").ToString
                        DataGridView2.Rows(j).Cells(3).Value = .Item("UName").ToString ' CalDta
                        If RegKey.Equals("mPosReg7766", StringComparison.OrdinalIgnoreCase) AndAlso
                           UCSVr.dt_Refund.Columns.Contains("V2OriginalSaleLineId") Then
                            DataGridView2.Rows(j).Cells(5).Value = .Item("V2OriginalSaleLineId").ToString
                        Else
                            DataGridView2.Rows(j).Cells(5).Value = .Item("AID").ToString
                        End If
                        DataGridView2.Rows(j).Height = 45
                    End With
                Next
            Else
                Panel3.Visible = False
            End If
        Catch ex As Exception
            With FrmNoData
                .data_ = "Error : " & ex.Message
                .ShowDialog()
            End With
            'MsgBox("Error : " & ex.Message)
        End Try
    End Sub
    Private Sub SelectRefundSearchRow()
        If DataGridView2.CurrentRow Is Nothing Then Exit Sub

        SelectAIDNo =
            Convert.ToString(
                DataGridView2.CurrentRow.Cells(5).Value)

        Dim rows As DataRow() =
            FindRefundRowByUiKey(
                SelectAIDNo)

        If rows.Count = 0 Then
            txtQty.Text = "0"
            lblUnit.Text = ""
            SelectAIDNo = ""
            Exit Sub
        End If

        Dim row As DataRow = rows(0)

        txtBarCode.Text =
            Convert.ToString(
                row("Barcode"))

        lblUnit.Text =
            Convert.ToString(
                row("UName"))

        txtQty.Text =
            Convert.ToDecimal(
                row("oQty")).ToString()

        txtQty.SelectAll()
        txtQty.Focus()
    End Sub

    Private Sub DataGridView2_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView2.CellDoubleClick
        Try
            SelectRefundSearchRow()
        Catch ex As Exception
            With FrmNoData
                .data_ = ex.Message
                .ShowDialog()
            End With
        End Try
        Panel3.Visible = False
    End Sub
    Private Sub DataGridView2_KeyDown(sender As Object, e As KeyEventArgs) Handles DataGridView2.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Try
                    SelectRefundSearchRow()
                Catch ex As Exception
                    With FrmNoData
                        .data_ = ex.Message
                        .ShowDialog()
                    End With
                End Try
                Panel3.Visible = False
            Case Keys.Up
                If Panel3.Visible = True And DataGridView2.RowCount > 0 And DataGridView2.CurrentRow.Index = 0 Then
                    txtBarCode.Focus()
                End If
        End Select
    End Sub
    Private Sub txtBarCode_MouseDown(sender As Object, e As KeyEventArgs) Handles txtBarCode.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                If txtBarCode.Text <> "" Then
                    Try
                        Dim findText As String =
                            txtBarCode.Text.Replace("'", "''")

                        Dim rows As DataRow() =
                            UCSVr.dt_Refund.Select(
                                "Barcode = '" & findText & "'")

                        'V2 SERVICE has no barcode. Allow exact Service/Stock name
                        'selection while keeping legacy barcode behavior unchanged.
                        If rows.Count = 0 AndAlso
                           RegKey.Equals("mPosReg7766", StringComparison.OrdinalIgnoreCase) AndAlso
                           UCSVr.dt_Refund.Columns.Contains("V2OriginalSaleLineId") Then

                            rows =
                                UCSVr.dt_Refund.Select(
                                    "StockName = '" & findText & "'")
                        End If

                        If rows.Count > 0 Then
                            lblUnit.Text = rows(0).Item("UName").ToString
                            txtQty.Text = rows(0).Item("oQty")
                            If RegKey.Equals("mPosReg7766", StringComparison.OrdinalIgnoreCase) AndAlso
                               UCSVr.dt_Refund.Columns.Contains("V2OriginalSaleLineId") Then
                                SelectAIDNo = rows(0).Item("V2OriginalSaleLineId").ToString
                            Else
                                SelectAIDNo = rows(0).Item("AID").ToString
                            End If
                            txtQty.SelectAll()
                            txtQty.Focus()
                        Else
                            txtQty.Text = "0"
                            lblUnit.Text = ""
                            SelectAIDNo = ""
                        End If
                    Catch ex As Exception
                    End Try
                Else
                    txtQty.Text = "0"
                    lblUnit.Text = ""
                    SelectAIDNo = ""
                End If
        End Select
    End Sub
    Private Sub txtQty_KeyDown(sender As Object, e As KeyEventArgs) Handles txtQty.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                EditQty()
        End Select

    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        EditQty()
    End Sub
End Class

'==========================================================================
' Sale Return V2 - visible CASH / BANK / CREDIT split UI
' Kept in this file intentionally so only FrmSaledRefundDialog.vb needs
' replacing; no Designer.vb and no Add Existing Item step is required.
'==========================================================================
Public Class FrmSaleReturnPaymentSplitV2
    Inherits Form

    Private ReadOnly _returnTotal As Decimal
    Private ReadOnly _remainingPaid As Decimal
    Private ReadOnly _remainingCredit As Decimal
    Private ReadOnly _preferredMethod As String
    Private ReadOnly _preferredBankName As String
    Private Const Tolerance As Decimal = 0.0001D

    Private ReadOnly txtCash As New TextBox()
    Private ReadOnly txtBank As New TextBox()
    Private ReadOnly txtCredit As New TextBox()
    Private ReadOnly cboBank As New ComboBox()
    Private ReadOnly lblSplitTotal As New Label()
    Private ReadOnly lblDifference As New Label()
    Private ReadOnly btnAuto As New Button()
    Private ReadOnly btnConfirm As New Button()
    Private ReadOnly btnCancel As New Button()

    Private ReadOnly _bankAccounts As New DataTable()

    Public ReadOnly Property Payments As New List(Of SaleReturnV2PaymentInfo)()

    Public Sub New(
        ByVal returnTotal As Decimal,
        ByVal remainingPaid As Decimal,
        ByVal remainingCredit As Decimal,
        ByVal preferredMethod As String,
        ByVal preferredBankName As String)

        _returnTotal = Math.Round(returnTotal, 4)
        _remainingPaid = Math.Round(Math.Max(0D, remainingPaid), 4)
        _remainingCredit = Math.Round(Math.Max(0D, remainingCredit), 4)
        _preferredMethod = If(preferredMethod, "").Trim().ToUpperInvariant()
        _preferredBankName = If(preferredBankName, "").Trim()

        BuildLayout()
    End Sub

    Private Sub BuildLayout()
        Text = "Sale Return Payment Split"
        StartPosition = FormStartPosition.CenterParent
        FormBorderStyle = FormBorderStyle.FixedDialog
        Width = 760
        Height = 560
        MinimizeBox = False
        MaximizeBox = False
        ShowInTaskbar = False
        Font = New Font("Pyidaungsu", 11.0F)

        Dim lblTitle As New Label() With {
            .Left = 20,
            .Top = 18,
            .Width = 700,
            .Height = 38,
            .Font = New Font("Pyidaungsu", 16.0F, FontStyle.Bold),
            .Text = "Sale Return Payment Split",
            .TextAlign = ContentAlignment.MiddleCenter
        }
        Controls.Add(lblTitle)

        AddInfoLabel("Return Total", _returnTotal, 70)
        AddInfoLabel("Paid Remaining", _remainingPaid, 108)
        AddInfoLabel("Credit Remaining", _remainingCredit, 146)

        Dim sep As New Label() With {
            .Left = 20,
            .Top = 185,
            .Width = 700,
            .Height = 2,
            .BorderStyle = BorderStyle.Fixed3D
        }
        Controls.Add(sep)

        AddAmountRow("Cash", txtCash, 205)
        Dim lblCashAccount As New Label() With {
            .Left = 410,
            .Top = 211,
            .Width = 290,
            .Height = 30,
            .Text = "Account: " & If(LoginCashAccount, "")
        }
        Controls.Add(lblCashAccount)

        AddAmountRow("Bank", txtBank, 255)
        cboBank.SetBounds(410, 253, 290, 36)
        cboBank.DropDownStyle = ComboBoxStyle.DropDownList
        Controls.Add(cboBank)

        AddAmountRow("Credit", txtCredit, 305)

        lblSplitTotal.SetBounds(20, 365, 680, 32)
        lblSplitTotal.Font = New Font("Pyidaungsu", 12.0F, FontStyle.Bold)
        lblSplitTotal.TextAlign = ContentAlignment.MiddleRight
        Controls.Add(lblSplitTotal)

        lblDifference.SetBounds(20, 400, 680, 32)
        lblDifference.TextAlign = ContentAlignment.MiddleRight
        Controls.Add(lblDifference)

        btnAuto.SetBounds(20, 455, 170, 46)
        btnAuto.Text = "Auto Split"
        AddHandler btnAuto.Click, AddressOf AutoSplit_Click
        Controls.Add(btnAuto)

        btnConfirm.SetBounds(385, 455, 150, 46)
        btnConfirm.Text = "Confirm"
        AddHandler btnConfirm.Click, AddressOf Confirm_Click
        Controls.Add(btnConfirm)

        btnCancel.SetBounds(550, 455, 150, 46)
        btnCancel.Text = "Cancel"
        AddHandler btnCancel.Click,
            Sub()
                DialogResult = DialogResult.Cancel
                Close()
            End Sub
        Controls.Add(btnCancel)

        AddHandler txtCash.TextChanged, AddressOf Amount_TextChanged
        AddHandler txtBank.TextChanged, AddressOf Amount_TextChanged
        AddHandler txtCredit.TextChanged, AddressOf Amount_TextChanged
        AddHandler Load, AddressOf SplitForm_Load

        AcceptButton = btnConfirm
        CancelButton = btnCancel
    End Sub

    Private Sub AddInfoLabel(
        ByVal caption As String,
        ByVal amount As Decimal,
        ByVal top As Integer)

        Dim lbl As New Label() With {
            .Left = 55,
            .Top = top,
            .Width = 620,
            .Height = 30,
            .Text = caption & " : " & amount.ToString("N4"),
            .TextAlign = ContentAlignment.MiddleRight
        }
        Controls.Add(lbl)
    End Sub

    Private Sub AddAmountRow(
        ByVal caption As String,
        ByVal box As TextBox,
        ByVal top As Integer)

        Dim lbl As New Label() With {
            .Left = 60,
            .Top = top + 6,
            .Width = 120,
            .Height = 30,
            .Text = caption
        }
        Controls.Add(lbl)

        box.SetBounds(190, top, 190, 36)
        box.TextAlign = HorizontalAlignment.Right
        Controls.Add(box)
    End Sub

    Private Sub SplitForm_Load(
        ByVal sender As Object,
        ByVal e As EventArgs)

        Try
            LoadBankAccounts()
            ApplyAutoSplit()
            Recalculate()
        Catch ex As Exception
            MessageBox.Show(
                ex.Message,
                "Sale Return Payment Split",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)
            DialogResult = DialogResult.Cancel
            Close()
        End Try
    End Sub

    Private Sub LoadBankAccounts()
        _bankAccounts.Columns.Add("PaymentAccountId", GetType(Integer))
        _bankAccounts.Columns.Add("AccountName", GetType(String))
        _bankAccounts.Columns.Add("DisplayName", GetType(String))

        Dim source As DataTable = SaleReturnV2Client.LoadPaymentAccounts()

        For Each row As DataRow In source.Rows
            Dim accountType As String =
                Convert.ToString(GetDataValue(row, "accountType")).Trim().ToUpperInvariant()

            If accountType <> "BANK" Then Continue For

            Dim accountId As Integer =
                Convert.ToInt32(GetDataValue(row, "paymentAccountId"))
            Dim accountName As String =
                Convert.ToString(GetDataValue(row, "accountName")).Trim()

            _bankAccounts.Rows.Add(accountId, accountName, accountName)
        Next

        cboBank.DataSource = _bankAccounts
        cboBank.DisplayMember = "DisplayName"
        cboBank.ValueMember = "PaymentAccountId"

        If _bankAccounts.Rows.Count = 0 Then
            cboBank.Enabled = False
        ElseIf _preferredBankName <> "" Then
            For index As Integer = 0 To _bankAccounts.Rows.Count - 1
                If String.Equals(
                    _bankAccounts.Rows(index)("AccountName").ToString(),
                    _preferredBankName,
                    StringComparison.OrdinalIgnoreCase) Then

                    cboBank.SelectedIndex = index
                    Exit For
                End If
            Next
        End If
    End Sub

    Private Shared Function GetDataValue(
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
            "API response column missing: " & columnName)
    End Function

    Private Sub AutoSplit_Click(
        ByVal sender As Object,
        ByVal e As EventArgs)

        ApplyAutoSplit()
        Recalculate()
    End Sub

    Private Sub ApplyAutoSplit()
        Dim paidAmount As Decimal = 0D
        Dim creditAmount As Decimal = 0D

        If _preferredMethod = "CREDIT" Then
            creditAmount = Math.Min(_returnTotal, _remainingCredit)
            paidAmount = Math.Round(_returnTotal - creditAmount, 4)
        Else
            paidAmount = Math.Min(_returnTotal, _remainingPaid)
            creditAmount = Math.Round(_returnTotal - paidAmount, 4)
        End If

        paidAmount = Math.Round(paidAmount, 4)
        creditAmount = Math.Round(creditAmount, 4)

        If _preferredMethod = "BANK" AndAlso cboBank.Enabled Then
            txtCash.Text = "0.0000"
            txtBank.Text = paidAmount.ToString("0.0000")
        Else
            txtCash.Text = paidAmount.ToString("0.0000")
            txtBank.Text = "0.0000"
        End If

        txtCredit.Text = creditAmount.ToString("0.0000")
    End Sub

    Private Sub Amount_TextChanged(
        ByVal sender As Object,
        ByVal e As EventArgs)

        Recalculate()
    End Sub

    Private Function ReadAmount(ByVal box As TextBox) As Decimal
        Dim value As Decimal = 0D
        Decimal.TryParse(
            If(box.Text, "").Replace(",", ""),
            value)
        Return Math.Round(Math.Max(0D, value), 4)
    End Function

    Private Sub Recalculate()
        Dim cashAmount As Decimal = ReadAmount(txtCash)
        Dim bankAmount As Decimal = ReadAmount(txtBank)
        Dim creditAmount As Decimal = ReadAmount(txtCredit)
        Dim paidAmount As Decimal = Math.Round(cashAmount + bankAmount, 4)
        Dim total As Decimal = Math.Round(paidAmount + creditAmount, 4)
        Dim difference As Decimal = Math.Round(_returnTotal - total, 4)

        lblSplitTotal.Text =
            "Split Total : " & total.ToString("N4") &
            "    (Cash/Bank " & paidAmount.ToString("N4") &
            " + Credit " & creditAmount.ToString("N4") & ")"

        lblDifference.Text =
            "Difference : " & difference.ToString("N4")
    End Sub

    Private Sub Confirm_Click(
        ByVal sender As Object,
        ByVal e As EventArgs)

        Try
            Dim cashAmount As Decimal = ReadAmount(txtCash)
            Dim bankAmount As Decimal = ReadAmount(txtBank)
            Dim creditAmount As Decimal = ReadAmount(txtCredit)
            Dim paidAmount As Decimal = Math.Round(cashAmount + bankAmount, 4)
            Dim splitTotal As Decimal = Math.Round(paidAmount + creditAmount, 4)

            If Math.Abs(splitTotal - _returnTotal) > Tolerance Then
                Throw New InvalidOperationException(
                    "Split Total သည် Return Total နှင့်မကိုက်ပါ။" & vbCrLf &
                    "Return Total = " & _returnTotal.ToString("N4") & vbCrLf &
                    "Split Total = " & splitTotal.ToString("N4"))
            End If

            If paidAmount > _remainingPaid + Tolerance Then
                Throw New InvalidOperationException(
                    "Cash + Bank Amount သည် Paid Remaining ထက်ကျော်နေပါသည်။" & vbCrLf &
                    "Cash + Bank = " & paidAmount.ToString("N4") & vbCrLf &
                    "Paid Remaining = " & _remainingPaid.ToString("N4"))
            End If

            If creditAmount > _remainingCredit + Tolerance Then
                Throw New InvalidOperationException(
                    "Credit Amount သည် Credit Remaining ထက်ကျော်နေပါသည်။" & vbCrLf &
                    "Credit = " & creditAmount.ToString("N4") & vbCrLf &
                    "Credit Remaining = " & _remainingCredit.ToString("N4"))
            End If

            If bankAmount > Tolerance AndAlso
               (Not cboBank.Enabled OrElse cboBank.SelectedItem Is Nothing) Then

                Throw New InvalidOperationException(
                    "Bank Amount ထည့်ထားပါက Bank Account ရွေးရန်လိုအပ်ပါသည်။")
            End If

            Payments.Clear()
            Dim paymentNo As Integer = 0

            If cashAmount > Tolerance Then
                Dim cashAccount As SaleReturnV2PaymentAccountInfo =
                    SaleReturnV2Client.ResolvePaymentAccount(
                        "CASH",
                        LoginCashAccount)

                paymentNo += 1
                Payments.Add(
                    New SaleReturnV2PaymentInfo With {
                        .PaymentNo = paymentNo,
                        .PaymentMethod = "CASH",
                        .PaymentAccountId = cashAccount.PaymentAccountId,
                        .AccountName = cashAccount.AccountName,
                        .Amount = cashAmount,
                        .ReferenceNo = Nothing
                    })
            End If

            If bankAmount > Tolerance Then
                Dim selected As DataRowView =
                    DirectCast(cboBank.SelectedItem, DataRowView)

                paymentNo += 1
                Payments.Add(
                    New SaleReturnV2PaymentInfo With {
                        .PaymentNo = paymentNo,
                        .PaymentMethod = "BANK",
                        .PaymentAccountId = Convert.ToInt32(selected("PaymentAccountId")),
                        .AccountName = selected("AccountName").ToString(),
                        .Amount = bankAmount,
                        .ReferenceNo = Nothing
                    })
            End If

            If creditAmount > Tolerance Then
                paymentNo += 1
                Payments.Add(
                    New SaleReturnV2PaymentInfo With {
                        .PaymentNo = paymentNo,
                        .PaymentMethod = "CREDIT",
                        .PaymentAccountId = Nothing,
                        .AccountName = Nothing,
                        .Amount = creditAmount,
                        .ReferenceNo = Nothing
                    })
            End If

            If Payments.Count = 0 Then
                Throw New InvalidOperationException(
                    "Payment Split Amount မရှိပါ။")
            End If

            DialogResult = DialogResult.OK
            Close()

        Catch ex As Exception
            MessageBox.Show(
                ex.Message,
                "Sale Return Payment Split",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning)
        End Try
    End Sub
End Class
