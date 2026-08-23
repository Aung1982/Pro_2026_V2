Imports Newtonsoft.Json.Linq

Public Class FrmCashAccountRecord
    Public Shared Dgv_CA As DataGridView
    Private Sub FrmCashAccountRecord_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(DgvCA)
        Dgv_CA = Me.DgvCA
        DgvDesignByDgvCA()

        cboCashAccount.DataSource = Get_CashAccountDataTable("") 'cboStore.Text)
        cboCashAccount.DisplayMember = "CashAccount"

        cboDate.SelectedIndex = 0
        Dgv_CA.DataSource = Nothing
    End Sub

    Private Sub DgvDesignByDgvCA()
        DgvCA.Columns.Clear()
        DgvCA.AutoGenerateColumns = False
        DgvCA.Columns.Add("Row", "စဉ်")
        DgvCA.Columns.Add("IDate", "ရက်စွဲ")
        DgvCA.Columns.Add("sTime", "အချိန်")
        DgvCA.Columns.Add("VNo", "ခေါင်းစဉ်")
        DgvCA.Columns.Add("inA", "ဝင်ငွေ")
        DgvCA.Columns.Add("outA", "ထွက်ငွေ")
        DgvCA.Columns.Add("InAmtC", "ဝင်ငွေ (c)")
        DgvCA.Columns.Add("OutAmtC", "ထွက်ငွေ (c)")
        DgvCA.Columns.Add("Abt", "အကြောင်းအရာ")
        DgvCA.Columns.Add("Remark", "မှတ်ချက်")

        With DgvCA.Columns
            .Item("Row").FillWeight = 5
            .Item("IDate").FillWeight = 10
            .Item("sTime").FillWeight = 11
            .Item("VNo").FillWeight = 16
            .Item("inA").FillWeight = 10
            .Item("outA").FillWeight = 10
            '.Item("InAmtC").FillWeight = 40
            '.Item("OutAmtC").FillWeight = 40
            .Item("Abt").FillWeight = 19
            .Item("Remark").FillWeight = 19
        End With

        DgvCA.Columns.Item("InAmtC").Visible = False
        DgvCA.Columns.Item("OutAmtC").Visible = False

        DgvCA.Columns("Row").AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        DgvCA.Columns("Row").Width = 40

        DgvCA.Columns("Row").DisplayIndex = 0
        DgvCA.Columns("IDate").DisplayIndex = 1
        DgvCA.Columns("sTime").DisplayIndex = 2
        DgvCA.Columns("VNo").DisplayIndex = 3
        DgvCA.Columns("inA").DisplayIndex = 4
        DgvCA.Columns("outA").DisplayIndex = 5
        DgvCA.Columns("Abt").DisplayIndex = 6
        DgvCA.Columns("Remark").DisplayIndex = 7

        DgvCA.Columns("inA").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")
        DgvCA.Columns("outA").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")

        DgvCA.Columns("inA").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        DgvCA.Columns("outA").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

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
    Private Async Sub cboCashAccount_TextChanged(sender As Object, e As EventArgs) Handles cboCashAccount.TextChanged
        If cboCashAccount.Text <> "" Then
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
                'Exit Sub
            End If
            cboCashBank.DataSource = CashAccount_Table
            cboCashBank.DisplayMember = "Account"
        End If
    End Sub
    Private Async Sub Button4_Click(sender As Object, e As EventArgs) Handles PictureBox4.Click

        If cboCashAccount.Text = "" Then
            MsgBox("Cash Account ရွေးပါ။")
            Exit Sub
        End If
        If cboCashBank.Text = "" Then
            MsgBox("Cash / Bank ရွေးပါ။")
            Exit Sub
        End If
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
        Dim isC As Integer = 0
        If cboCashBank.Text = "CASH" Then
            isC = 1
            'If Std_Currency <> "" Then
            '    Dgv_CA.Columns(5).Visible = True
            '    Dgv_CA.Columns(6).Visible = True
            'End If
            'Else
            '    Dgv_CA.Columns(5).Visible = False
            '    Dgv_CA.Columns(6).Visible = False
        End If
        Dgv_CA.Columns(7).Visible = False
        Dgv_CA.Columns(6).Visible = False
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("sDt") = stDate
            jsonObject("eDt") = edDate
            jsonObject("CA") = cboCashAccount.Text
            jsonObject("BN") = cboCashBank.Text
            jsonObject("isCash") = isC
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("Cash/sp_ReportCashAccountHistory_dt_2", jsonToSend)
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
                    .ColumnCount = 10
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "sTime"
                    .Columns(3).DataPropertyName = "VNo"
                    .Columns(4).DataPropertyName = "inA"
                    .Columns(5).DataPropertyName = "outA"
                    .Columns(6).DataPropertyName = "InAmtC"
                    .Columns(7).DataPropertyName = "OutAmtC"
                    .Columns(8).DataPropertyName = "Abt"
                    .Columns(9).DataPropertyName = "Remark"
                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(inA)", "")
                    Dim r2 As Double = dt.Compute("SUM(outA)", "")
                    Dim r3 As Double = dt.Compute("SUM(InAmtC)", "")
                    Dim r4 As Double = dt.Compute("SUM(OutAmtC)", "")
                    R("sTime") = "Total"
                    R("inA") = r1
                    R("outA") = r2
                    R("InAmtC") = r3
                    R("OutAmtC") = r4

                    dt.Rows.Add(R)
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b

                    Dgv_CA.Columns(5).Visible = True
                    'Dgv_CA.Columns(6).Visible = False

                    Rpt_Print_Label = "Cash Account (ငွေသွင်း/ငွေထုတ် မှတ်တမ်း) " & stDate & " to " & edDate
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