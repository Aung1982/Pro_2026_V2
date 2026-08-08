Imports System.Data
Imports System.Drawing
Imports System.Runtime.Remoting.Metadata.W3cXsd2001
Imports System.Security.Cryptography
Imports System.Threading
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar
Imports Newtonsoft.Json.Linq

Public Class UCCashBook
    Public Shared U As UCCashBook
    Public Sub New()
        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
            Exit Sub
        End If
        InitializeComponent()
        U = Me
    End Sub

    Private Enum SrcColumn As Integer
        AID = 0
        Description = 4
        CashAmount = 5
        BankAmount = 6
        TotalAmount = 7
        EntryType = 9
        InOut = 10
    End Enum

    Private Structure AmountInfo
        Public Cash As Decimal
        Public Bank As Decimal
        Public Total As Decimal
    End Structure
    Private Sub SetupCashInGrid()
        With dgvCashIn
            .DataSource = Nothing
            .Columns.Clear()
            '.AllowUserToAddRows = False
            '.AllowUserToDeleteRows = False
            '.AllowUserToResizeRows = False
            .ReadOnly = True
            .MultiSelect = False
            .RowHeadersVisible = False
            '.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            '.BackgroundColor = Color.White
            '.BorderStyle = BorderStyle.FixedSingle
            '.RowTemplate.Height = 36
            '.ColumnHeadersHeight = 38
        End With

        'Hidden AID
        Dim colAID As New DataGridViewTextBoxColumn()
        With colAID
            .Name = "colAID"
            .HeaderText = "AID"
            .Visible = False
        End With
        dgvCashIn.Columns.Add(colAID)

        'Hidden Type
        Dim colType As New DataGridViewTextBoxColumn()
        With colType
            .Name = "colType"
            .HeaderText = "Type"
            .Visible = False
        End With
        dgvCashIn.Columns.Add(colType)

        Dim colDescription As New DataGridViewTextBoxColumn()
        With colDescription
            .Name = "colDescription"
            .HeaderText = "DESCRIPTION"
            .FillWeight = 47
        End With
        dgvCashIn.Columns.Add(colDescription)

        Dim colCash As New DataGridViewTextBoxColumn()
        With colCash
            .Name = "colCash"
            .HeaderText = "CASH"
            .FillWeight = 16
            .DefaultCellStyle.Alignment =
            DataGridViewContentAlignment.MiddleRight
            .DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")
        End With
        dgvCashIn.Columns.Add(colCash)

        Dim colBank As New DataGridViewTextBoxColumn()
        With colBank
            .Name = "colBank"
            .HeaderText = "BANK"
            .FillWeight = 16
            .DefaultCellStyle.Alignment =
            DataGridViewContentAlignment.MiddleRight
            .DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")
        End With
        dgvCashIn.Columns.Add(colBank)

        Dim colTotal As New DataGridViewTextBoxColumn()
        With colTotal
            .Name = "colTotal"
            .HeaderText = "TOTAL"
            .FillWeight = 17
            .DefaultCellStyle.Alignment =
            DataGridViewContentAlignment.MiddleRight
            .DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")
        End With
        dgvCashIn.Columns.Add(colTotal)

        Dim colDetails As New DataGridViewImageColumn 'DataGridViewButtonColumn()
        With colDetails
            .Name = "colDetails"
            .AutoSizeMode = DataGridViewAutoSizeColumnMode.None
            .HeaderText = ""
            .Width = 60
            '.Text = "Details"
            '.UseColumnTextForButtonValue = True
            '.FillWeight = 13
            '.FlatStyle = FlatStyle.Flat
        End With
        dgvCashIn.Columns.Add(colDetails)

    End Sub
    Private Sub BuildCashInGrid(ByVal dt As DataTable)
        dgvCashIn.Rows.Clear()
        If dt Is Nothing OrElse dt.Rows.Count = 0 Then
            Return
        End If
        For Each dr As DataRow In dt.Rows
            Dim typeCode As String = NzText(dr(CInt(SrcColumn.EntryType)))
            Dim inOut As Integer = NzInteger(dr(CInt(SrcColumn.InOut)))

            'Cash In ပဲပြမယ်
            If inOut <> 0 Then Continue For

            'Summary rows တွေ Grid ထဲမပြဘူး
            If IsSummaryType(typeCode) Then Continue For
            Dim cashAmount As Decimal = NzDecimal(dr(CInt(SrcColumn.CashAmount)))
            Dim bankAmount As Decimal = NzDecimal(dr(CInt(SrcColumn.BankAmount)))
            Dim totalAmount As Decimal = NzDecimal(dr(CInt(SrcColumn.TotalAmount)))

            'Total မရောက်လာလျှင် Cash + Bank တွက်မယ်
            If totalAmount = 0D AndAlso
           (cashAmount <> 0D OrElse bankAmount <> 0D) Then
                totalAmount = cashAmount + bankAmount
            End If
            dgvCashIn.Rows.Add(NzLong(dr(CInt(SrcColumn.AID))), typeCode, NzText(dr(CInt(SrcColumn.Description))), cashAmount, bankAmount, totalAmount)

            'Amount 0 ဖြစ်သော row မပြချင်လျှင် အပေါ်မှာ
            'အောက်ပါ condition ထည့်နိုင်သည်။
            '
            'If cashAmount = 0D AndAlso bankAmount = 0D Then Continue For
        Next
    End Sub
    Private Function FindSourceRow(ByVal dt As DataTable, ByVal requiredType As String, Optional ByVal requiredInOut As Nullable(Of Integer) = Nothing) As DataRow

        For Each dr As DataRow In dt.Rows
            Dim typeCode As String = NzText(dr(CInt(SrcColumn.EntryType)))
            If Not String.Equals(typeCode.Trim(), requiredType, StringComparison.OrdinalIgnoreCase) Then
                Continue For
            End If
            If requiredInOut.HasValue Then
                Dim inOut As Integer = NzInteger(dr(CInt(SrcColumn.InOut)))
                If inOut <> requiredInOut.Value Then
                    Continue For
                End If
            End If
            Return dr
        Next

        Return Nothing

    End Function

    'Summery
    Private Sub BuildCashSummaryLabels(ByVal dt As DataTable)
        ClearCashSummaryLabels()
        If dt Is Nothing OrElse dt.Rows.Count = 0 Then
            Return
        End If

        'Opening Balance
        Dim openingRow As DataRow = FindSourceRow(dt, "CAOpening")
        Dim opening As AmountInfo = GetRowAmounts(openingRow)
        'Total Cash In
        Dim totalInRow As DataRow = FindSourceRow(dt, "NoCalculate", 0)
        'Dim totalIn As New AmountInfo()
        'If totalInRow IsNot Nothing Then
        '    totalIn = GetRowAmounts(totalInRow)
        'Else
        '    totalIn = SumNormalRows(dt, 0)
        'End If
        'Total Cash Out
        Dim totalOutRow As DataRow = FindSourceRow(dt, "NoCalculate", 1)

        'Dim totalOut As New AmountInfo()
        'If totalOutRow IsNot Nothing Then
        '    totalOut = GetRowAmounts(totalOutRow)
        'Else
        '    totalOut = SumNormalRows(dt, 1)
        'End If

        Dim totalIn As AmountInfo = SumNormalRows(dt, 0)
        Dim totalOut As AmountInfo = SumNormalRows(dt, 1)

        'Closing Balance
        Dim closingRow As DataRow = FindSourceRow(dt, "CAClosing")
            Dim closing As New AmountInfo()
            If closingRow IsNot Nothing Then
                closing = GetRowAmounts(closingRow)
            Else
                closing.Cash = opening.Cash + totalIn.Cash - totalOut.Cash
                closing.Bank = opening.Bank + totalIn.Bank - totalOut.Bank
                closing.Total = closing.Cash + closing.Bank
            End If
        'Display Summary
        SetSummaryAmount(lblOpeningCash, lblOpeningBank, lblOpeningTotal, opening)
        SetSummaryAmount(lblTotalInCash, lblTotalInBank, lblTotalInTotal, totalIn)
        SetSummaryAmount(lblTotalOutCash, lblTotalOutBank, lblTotalOutTotal, totalOut)
        SetSummaryAmount(lblClosingCash, lblClosingBank, lblClosingTotal, closing)

        lblTotalCashInTotal.Text = Tp(opening.Cash + totalIn.Cash)
        lblTotalBankInTotal.Text = Tp(opening.Bank + totalIn.Bank)

        lblTotalCashOutTotal.Text = Tp(closing.Cash + totalOut.Cash)
        lblTotalBankOutTotal.Text = Tp(closing.Bank + totalOut.Bank)
    End Sub
    Private Sub SetSummaryAmount(ByVal lblCash As Label, ByVal lblBank As Label, ByVal lblTotal As Label, ByVal amount As AmountInfo)
        SetAmountLabel(lblCash, amount.Cash)
        SetAmountLabel(lblBank, amount.Bank)
        SetAmountLabel(lblTotal, amount.Total)
    End Sub

    Private Sub SetAmountLabel(ByVal lbl As Label, ByVal amount As Decimal)
        lbl.Text = Tp(amount)
        If amount < 0D Then
            lbl.ForeColor = Color.Firebrick
        Else
            lbl.ForeColor = Color.Black
        End If
    End Sub
    Private Sub ClearCashSummaryLabels()
        Dim amountLabels() As Label = {lblOpeningCash, lblOpeningBank, lblOpeningTotal,
        lblTotalInCash, lblTotalInBank, lblTotalInTotal,
        lblTotalOutCash, lblTotalOutBank, lblTotalOutTotal,
        lblClosingCash, lblClosingBank, lblClosingTotal}
        For Each lbl As Label In amountLabels
            lbl.Text = "0"
            lbl.ForeColor = Color.Black
        Next
    End Sub
    'Data ရပြီးသည့်အချိန် ခေါ်ရန်
    Private Sub DisplayCashBook(ByVal dt As DataTable)
        SetupCashInGrid()
        SetupCashOutGrid()
        BuildCashInGrid(dt)
        BuildCashOutGrid(dt)
        BuildCashSummaryLabels(dt)
    End Sub

    'Private Sub DisplayCashBook(ByVal dt As DataTable)
    '    SetupCashInGrid()
    '    SetupCashOutGrid()
    '    BuildCashInGrid(dt)
    '    BuildCashOutGrid(dt)
    '    BuildCashSummaryLabels(dt)
    'End Sub
    Private Function SumNormalRows(ByVal dt As DataTable, ByVal requiredInOut As Integer) As AmountInfo
        Dim result As New AmountInfo()
        For Each dr As DataRow In dt.Rows
            Dim typeCode As String = NzText(dr(CInt(SrcColumn.EntryType)))
            Dim inOut As Integer = NzInteger(dr(CInt(SrcColumn.InOut)))
            If inOut <> requiredInOut Then Continue For
            If IsSummaryType(typeCode) Then Continue For
            result.Cash += NzDecimal(dr(CInt(SrcColumn.CashAmount)))
            result.Bank += NzDecimal(dr(CInt(SrcColumn.BankAmount)))
        Next
        result.Total = result.Cash + result.Bank
        Return result
    End Function
    Private Function GetRowAmounts(ByVal dr As DataRow) As AmountInfo
        Dim result As New AmountInfo()
        If dr Is Nothing Then Return result

        result.Cash = NzDecimal(dr(CInt(SrcColumn.CashAmount)))
        result.Bank = NzDecimal(dr(CInt(SrcColumn.BankAmount)))
        result.Total = NzDecimal(dr(CInt(SrcColumn.TotalAmount)))
        If result.Total = 0D AndAlso
       (result.Cash <> 0D OrElse result.Bank <> 0D) Then
            result.Total = result.Cash + result.Bank
        End If
        Return result
    End Function
    Private Function IsSummaryType(ByVal typeCode As String) As Boolean
        Select Case typeCode.Trim().ToUpperInvariant()
            Case "CAOPENING",
             "CACLOSING",
             "NOCALCULATE"
                Return True
            Case Else
                Return False
        End Select
    End Function
    Private Function NzText(ByVal value As Object) As String
        If value Is Nothing OrElse value Is DBNull.Value Then
            Return String.Empty
        End If
        Return value.ToString()
    End Function

    Private Function NzDecimal(ByVal value As Object) As Decimal
        If value Is Nothing OrElse value Is DBNull.Value Then
            Return 0D
        End If

        Dim result As Decimal
        If Decimal.TryParse(value.ToString(), result) Then
            Return result
        End If
        Return 0D

    End Function

    Private Function NzInteger(ByVal value As Object) As Integer
        If value Is Nothing OrElse value Is DBNull.Value Then
            Return 0
        End If

        Dim result As Integer
        If Integer.TryParse(value.ToString(), result) Then
            Return result
        End If
        Return 0
    End Function

    Private Function NzLong(ByVal value As Object) As Long
        If value Is Nothing OrElse value Is DBNull.Value Then
            Return 0
        End If
        Dim result As Long
        If Long.TryParse(value.ToString(), result) Then
            Return result
        End If
        Return 0

    End Function
    Private Sub dgvCashIn_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvCashIn.CellContentClick
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
        If dgvCashIn.Columns(e.ColumnIndex).Name <> "colDetails" Then
            Return
        End If
        Dim row As DataGridViewRow = dgvCashIn.Rows(e.RowIndex)
        Dim aid As Long = NzLong(row.Cells("colAID").Value)
        Dim typeCode As String = NzText(row.Cells("colType").Value)
        'နောက်တစ်ဆင့်မှာ Type အလိုက် Details Form ခေါ်မယ်
        OpenCashInDetails(aid, typeCode)
    End Sub

    Private Sub OpenCashInDetails(ByVal aid As Long, ByVal typeCode As String)
        'ဥပမာ
        'Select Case typeCode
        '    Case "SLE"
        '    Case "CInByAmt"
        '    Case "GenIncome"
        'End Select
    End Sub
    Private Sub SetupCashOutGrid()

        With dgvCashOut
            .DataSource = Nothing
            .Columns.Clear()
            '.AllowUserToAddRows = False
            '.AllowUserToDeleteRows = False
            '.AllowUserToResizeRows = False
            .ReadOnly = True
            .MultiSelect = False
            .RowHeadersVisible = False
            '.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            '.BackgroundColor = Color.White
            '.BorderStyle = BorderStyle.FixedSingle
            '.RowTemplate.Height = 36
            '.ColumnHeadersHeight = 38
        End With

        'Hidden AID
        Dim colAID As New DataGridViewTextBoxColumn()
        With colAID
            .Name = "colAID"
            .HeaderText = "AID"
            .Visible = False
        End With

        dgvCashOut.Columns.Add(colAID)
        'Hidden Type
        Dim colType As New DataGridViewTextBoxColumn()
        With colType
            .Name = "colType"
            .HeaderText = "Type"
            .Visible = False
        End With

        dgvCashOut.Columns.Add(colType)
        'Description
        Dim colDescription As New DataGridViewTextBoxColumn()
        With colDescription
            .Name = "colDescription"
            .HeaderText = "DESCRIPTION"
            .FillWeight = 47
        End With
        dgvCashOut.Columns.Add(colDescription)

        'Cash
        Dim colCash As New DataGridViewTextBoxColumn()
        With colCash
            .Name = "colCash"
            .HeaderText = "CASH"
            .FillWeight = 16
            .DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            .DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")
        End With

        dgvCashOut.Columns.Add(colCash)
        'Bank
        Dim colBank As New DataGridViewTextBoxColumn()
        With colBank
            .Name = "colBank"
            .HeaderText = "BANK"
            .FillWeight = 16
            .DefaultCellStyle.Alignment =
            DataGridViewContentAlignment.MiddleRight
            .DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")
        End With
        dgvCashOut.Columns.Add(colBank)
        'Total
        Dim colTotal As New DataGridViewTextBoxColumn()
        With colTotal
            .Name = "colTotal"
            .HeaderText = "TOTAL"
            .FillWeight = 17
            .DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            .DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")
        End With

        dgvCashOut.Columns.Add(colTotal)
        'Details Button

        Dim colDetails As New DataGridViewImageColumn()
        With colDetails
            .Name = "colDetails"
            .HeaderText = ""
            .AutoSizeMode = DataGridViewAutoSizeColumnMode.None
            .Width = 60
        End With
        dgvCashOut.Columns.Add(colDetails)

    End Sub
    Private Sub BuildCashOutGrid(ByVal dt As DataTable)
        If dgvCashOut.Columns.Count = 0 Then
            SetupCashOutGrid()
        End If
        dgvCashOut.Rows.Clear()
        If dt Is Nothing OrElse dt.Rows.Count = 0 Then
            Return
        End If

        For Each dr As DataRow In dt.Rows
            Dim typeCode As String = NzText(dr(CInt(SrcColumn.EntryType)))
            Dim inOut As Integer = NzInteger(dr(CInt(SrcColumn.InOut)))
            'InOut = 1 သည် Cash Out
            If inOut <> 1 Then
                Continue For
            End If
            'Opening, Closing, Total Row မပြပါ
            If IsSummaryType(typeCode) Then
                Continue For
            End If

            Dim cashAmount As Decimal = NzDecimal(dr(CInt(SrcColumn.CashAmount)))
            Dim bankAmount As Decimal = NzDecimal(dr(CInt(SrcColumn.BankAmount)))
            Dim totalAmount As Decimal = NzDecimal(dr(CInt(SrcColumn.TotalAmount)))

            If totalAmount = 0D AndAlso
           (cashAmount <> 0D OrElse bankAmount <> 0D) Then
                totalAmount = cashAmount + bankAmount
            End If
            dgvCashOut.Rows.Add(NzLong(dr(CInt(SrcColumn.AID))), typeCode, NzText(dr(CInt(SrcColumn.Description))), cashAmount, bankAmount, totalAmount)
        Next

    End Sub
    'End Summery
    Public Sub UCCashBook_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(dgvCashIn)
        DesignDGV(dgvCashOut)
    End Sub

    Public Async Sub LoadIni()
        If is_Opening Then

        Else

        End If
        If P_Acc_CB = 0 Then
            MsgBox("Not Allowed!")
            btnSearch.Enabled = False
            btnIn.Enabled = False
            btnOut.Enabled = False
        Else
            btnSearch.Enabled = True
            btnIn.Enabled = True
            btnOut.Enabled = True
        End If


        DataSetFrom_(LoginStore)

        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("LoginCashAccount") = LoginCashAccount
        jsonObject("LoginStore") = LoginStore
        Dim jsonToSend As String = jsonObject.ToString()
        Dim api As ApiResult = Await PostJsonToApi_DT("Shop/sp_getCashAccountCashBankAmount_2", jsonToSend)
        If api.Success Then
            CashAccount_Table = api.Table
        Else
            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
        End If

    End Sub

    Private Sub DesignDGV(ByVal dgv As DataGridView)
        With dgv
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft14
            .ColumnHeadersDefaultCellStyle.Font = Ft14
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
            .RowTemplate.Height = 40
        End With
    End Sub
    Public Async Sub Prv_rcd_Search(ByVal date_ As String, ByVal store_ As String)
        dgvCashIn.Rows.Clear()

        'Dim stMonth As String = txtSDate.Value.ToString("yyyy-MM-dd")
        Dim st As String = "Nothing"
        If store_ <> "" Then st = store_ ' cboStore.Text
        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("Store") = st
        jsonObject("stMonth") = date_
        Dim jsonToSend As String = jsonObject.ToString()
        Dim dt_d As DataTable
        Me.Cursor = Cursors.WaitCursor
        Dim api As ApiResult = Await PostJsonToApi_DT("Cash/Prv_rcd_Search_2", jsonToSend)
        Me.Cursor = Cursors.Arrow
        If api.Success Then
            dt_d = api.Table
        Else
            MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
            Exit Sub
        End If

        'BuildCashBookGrid(dt_d)

        Rpt_Print_Label = "Cash Book (" & date_ & ")"
        Rpt_Print_Dgv = dgvCashIn
    End Sub
    Public Async Sub DataSetFrom_(ByVal st As String)
        If st = "" Then
            lblStore.Text = "ဆိုင်/ဆိုင်ခွဲ၊ အားလုံး"
        Else
            lblStore.Text = "ဆိုင်/ဆိုင်ခွဲ၊ " & st
        End If

        Me.Cursor = Cursors.WaitCursor
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("Store") = st
            jsonObject("IDate") = Today.Date.ToString("yyyy-MM-dd")
            Dim api As ApiResult = Await PostJsonToApi_DT("Cash/getCashBook_SP_dt_2", jsonObject.ToString())
            If Not api.Success Then
                MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            'BuildCashBookGrid(api.Table)
            DisplayCashBook(api.Table)
            Rpt_Print_Label = "Cash Book (Today)"
            Rpt_Print_Dgv = dgvCashIn

        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            Me.Cursor = Cursors.Arrow
        End Try
        dgvCashIn.Cursor = Cursors.Arrow
    End Sub

    Private Sub btnIn_Click(sender As Object, e As EventArgs) Handles btnIn.Click, picIn.Click, lblIn.Click
        FrmCashIn.ShowDialog()
    End Sub

    Private Sub btnOut_Click(sender As Object, e As EventArgs) Handles btnOut.Click, lblOut.Click, picOut.Click
        FrmCashOut.ShowDialog()
    End Sub

    Private Sub dgvCashIn_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvCashIn.CellFormatting
        If e.RowIndex < 0 Then Exit Sub
        If dgvCashIn.Columns(e.ColumnIndex).Name = "colDetails" Then
            e.Value = My.Resources.Resources.details_in_dgv
            e.FormattingApplied = True
        End If
    End Sub
    Private Sub dgvCashIn_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvCashIn.CellClick
        If e.RowIndex < 0 Then Exit Sub
        If dgvCashIn.Columns(e.ColumnIndex).Name = "colDetails" Then
            MsgBox("dgv in click!")
            'GetRefund()
        End If
    End Sub

    Private Sub dgvCashOut_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvCashOut.CellFormatting
        If e.RowIndex < 0 Then Exit Sub
        If dgvCashOut.Columns(e.ColumnIndex).Name = "colDetails" Then
            e.Value = My.Resources.Resources.details_in_dgv
            e.FormattingApplied = True
        End If
    End Sub
    Private Sub dgvCashOut_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvCashOut.CellClick
        If e.RowIndex < 0 Then Exit Sub
        If dgvCashOut.Columns(e.ColumnIndex).Name = "colDetails" Then
            MsgBox("dgv in click!")
            'GetRefund()
        End If
    End Sub
    Private Sub Button15_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        FrmFindCashBook.ShowDialog()
    End Sub
End Class

