Imports Newtonsoft.Json.Linq

Public Class FrmCashBankAmountByDuration
    Public Shared Dgv_CA As DataGridView
    Private Sub FrmCashAccountRecord_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(DgvCA)
        Dgv_CA = Me.DgvCA
        DgvDesignByDgvCA()

        'cboCashAccount.DataSource = Get_CashAccountDataTable("") 'cboStore.Text)
        'cboCashAccount.DisplayMember = "CashAccount"

        cboDate.SelectedIndex = 0
        Dgv_CA.DataSource = Nothing
    End Sub

    Private Sub DgvDesignByDgvCA()
        DgvCA.Columns.Clear()
        DgvCA.AutoGenerateColumns = False
        DgvCA.Columns.Add("Row", "စဉ်")
        DgvCA.Columns.Add("CASHBANK", "CASH/BANK")
        DgvCA.Columns.Add("Amount", "Amount")

        With DgvCA.Columns
            .Item("Row").FillWeight = 10
            .Item("CASHBANK").FillWeight = 70
            .Item("Amount").FillWeight = 20
        End With

        DgvCA.Columns("Row").AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        DgvCA.Columns("Row").Width = 40

        DgvCA.Columns("Row").DisplayIndex = 0
        DgvCA.Columns("CASHBANK").DisplayIndex = 1
        DgvCA.Columns("Amount").DisplayIndex = 2

        DgvCA.Columns("Amount").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")
        DgvCA.Columns("Amount").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

        DgvCA.DefaultCellStyle.Padding = New Padding(0)
        DgvCA.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        DgvCA.DefaultCellStyle.WrapMode = DataGridViewTriState.True
        DgvCA.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
    End Sub
    Private Sub DesignDGV(ByVal dgv As DataGridView)
        With dgv
            .RowTemplate.Height = 38
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft11
            .ColumnHeadersDefaultCellStyle.Font = Ft11

            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(125, 125, 125)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(125, 125, 125)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(125, 125, 125)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White

            .AlternatingRowsDefaultCellStyle.BackColor = Color.White 'Color.FromArgb(247, 247, 247) '  Color.WhiteSmoke

            .GridColor = Color.FromArgb(190, 190, 190)
            .DefaultCellStyle.BackColor = Color.White ' Color.FromArgb(247, 247, 247) 'Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(247, 247, 247) ' ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub
    'Private Async Sub cboCashAccount_TextChanged(sender As Object, e As EventArgs) Handles cboCashAccount.TextChanged
    '    If cboCashAccount.Text <> "" Then
    '        Dim jsonObject As New JObject()
    '        jsonObject("RegKey") = RegKey
    '        jsonObject("LoginCashAccount") = LoginCashAccount
    '        jsonObject("LoginStore") = LoginStore
    '        Dim jsonToSend As String = jsonObject.ToString()
    '        Dim api As ApiResult = Await PostJsonToApi_DT("Shop/sp_getCashAccountCashBankAmount_2", jsonToSend)
    '        If api.Success Then
    '            CashAccount_Table = api.Table
    '        Else
    '            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
    '            'Exit Sub
    '        End If
    '        cboCashBank.DataSource = CashAccount_Table
    '        cboCashBank.DisplayMember = "Account"
    '    End If
    'End Sub
    Private Async Sub Button4_Click(sender As Object, e As EventArgs) Handles PictureBox4.Click

        'If cboCashAccount.Text = "" Then
        '    MsgBox("Cash Account ရွေးပါ။")
        '    Exit Sub
        'End If
        'If cboCashBank.Text = "" Then
        '    MsgBox("Cash / Bank ရွေးပါ။")
        '    Exit Sub
        'End If
        Dim stDate As String = "All" ' New Date(Today.Year, Today.Month, 1)   ' လ current ရဲ့ 1ရက်
        Dim edDate As String = "All" 'Today.ToString("yyyy-MM-dd")         ' လက်ရှိ Date အပြည့်
        Select Case cboDate.Text
            Case "Today"
                stDate = Today.ToString("yyyy-MM-dd")
                edDate = Today.ToString("yyyy-MM-dd")
            Case "This Week"
                Dim today As Date = Date.Today

                Dim dow As Integer = CInt(today.DayOfWeek)
                Dim offset As Integer = If(dow = 0, -6, (1 - dow))

                Dim startOfWeek As Date = today.AddDays(offset)
                Dim endOfWeek As Date = startOfWeek.AddDays(6)

                ' ဒီလထဲမှာ Clamp လုပ်ချင်ရင်
                Dim firstDayOfMonth As Date = New Date(today.Year, today.Month, 1)
                Dim lastDayOfMonth As Date = firstDayOfMonth.AddMonths(1).AddDays(-1)

                If startOfWeek < firstDayOfMonth Then
                    startOfWeek = firstDayOfMonth
                End If
                If endOfWeek > lastDayOfMonth Then
                    endOfWeek = lastDayOfMonth
                End If
                stDate = startOfWeek.ToString("yyyy-MM-dd")
                edDate = endOfWeek.ToString("yyyy-MM-dd")
            Case "This Month"
                Dim mth As Date = New Date(Today.Year, Today.Month, 1)
                stDate = mth.ToString("yyyy-MM-dd")
                edDate = mth.AddMonths(1).AddDays(-1).ToString("yyyy-MM-dd")
            Case "Custom"
                stDate = txtSDate.Value.ToString("yyyy-MM-dd")
                edDate = txtEDate.Value.ToString("yyyy-MM-dd")
            Case "All Record"
                Dim sth As Date = New Date(2010, Today.Month, 1)
                stDate = sth.ToString("yyyy-MM-dd")
                'Dim mth As Date = New Date(Today.Year, Today.Month, 1)
                edDate = Today.Date.ToString("yyyy-MM-dd")
        End Select

        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("sDt") = stDate
            jsonObject("eDt") = edDate
            jsonObject("CA") = "" ' cboCashAccount.Text
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("Cash/sp_ReportCashBankAmountByDuration", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            With Dgv_CA
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 3
                    .Columns(0).DataPropertyName = "AID"
                    .Columns(1).DataPropertyName = "CB"
                    .Columns(2).DataPropertyName = "Amount"

                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(Amount)", "")

                    R("CB") = "Total"
                    R("Amount") = r1
                    dt.Rows.Add(R)
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                    Rpt_Print_Label = "CASH / BANK " & stDate & " to " & edDate
                    Rpt_Print_Dgv = Dgv_CA
                End If
            End With
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    Private Sub cboDate_TextChanged(sender As Object, e As EventArgs) Handles cboDate.TextChanged
        If cboDate.Text = "Custom" Then
            txtSDate.Visible = True
            txtEDate.Visible = True
            cboDate.Visible = False
        Else
            txtSDate.Visible = False
            txtEDate.Visible = False
            cboDate.Visible = True
        End If
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        cboDate.SelectedIndex = 0
    End Sub
End Class