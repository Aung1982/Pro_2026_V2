Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq

Public Class FrmCashBookRecord
        Public Shared Dgv_CA As DataGridView
        Private Sub FrmCashAccountRecord_Load(sender As Object, e As EventArgs) Handles Me.Load
            DesignDGV(DgvCA)
            Dgv_CA = Me.DgvCA
            DgvDesignByDgvCA()
        LoadTitle()
        Dgv_CA.DataSource = Nothing
        cboDate.SelectedIndex = 0
        CboStore.DataSource = Store_Table
        CboStore.DisplayMember = "Store"
    End Sub
    Private Sub LoadTitle()
        cboTitle.DataSource = Nothing
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select tName From TblCashBookTitle", con_off)
        da.Fill(ds, "A")
        Dim R As DataRow = ds.Tables("A").NewRow
        R("tName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        cboTitle.DataSource = ds.Tables("A")
        cboTitle.DisplayMember = "tName"
    End Sub
    Private Sub DgvDesignByDgvCA()
        DgvCA.Columns.Clear()
        DgvCA.AutoGenerateColumns = False
        DgvCA.Columns.Add("Row", "စဉ်")
        DgvCA.Columns.Add("IDate", "ရက်စွဲ")
        DgvCA.Columns.Add("VNo", "Description")
        DgvCA.Columns.Add("CB", "C / B")
        DgvCA.Columns.Add("CA", "Cash Account")
        DgvCA.Columns.Add("inA", "ဝင်ငွေ")
        DgvCA.Columns.Add("outA", "ထွက်ငွေ")
        DgvCA.Columns.Add("InAmtC", "ဝင်ငွေ (c)")
        DgvCA.Columns.Add("OutAmtC", "ထွက်ငွေ (c)")
        DgvCA.Columns.Add("Remark", "မှတ်ချက်")

        With DgvCA.Columns
            .Item("Row").FillWeight = 5
            .Item("IDate").FillWeight = 7
            .Item("VNo").FillWeight = 30
            .Item("CB").FillWeight = 8
            .Item("CA").FillWeight = 8
            .Item("inA").FillWeight = 8
            .Item("outA").FillWeight = 8
            .Item("InAmtC").FillWeight = 8
            .Item("OutAmtC").FillWeight = 9 '44 + 14 = 46 + 12 = 58 + 9 = 67 / 42
            .Item("Remark").FillWeight = 10
        End With

        'DgvCA.Columns.Item("InAmtC").Visible = False
        'DgvCA.Columns.Item("OutAmtC").Visible = False
        If Std_Currency <> "" Then
            Dgv_CA.Columns(8).Visible = True
            Dgv_CA.Columns(7).Visible = True
        Else
            Dgv_CA.Columns(8).Visible = False
            Dgv_CA.Columns(7).Visible = False
        End If

        DgvCA.Columns("Row").AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        DgvCA.Columns("Row").Width = 40

        DgvCA.Columns("Row").DisplayIndex = 0
        DgvCA.Columns("IDate").DisplayIndex = 1
        DgvCA.Columns("VNo").DisplayIndex = 2
        DgvCA.Columns("CB").DisplayIndex = 3
        DgvCA.Columns("CA").DisplayIndex = 4
        DgvCA.Columns("inA").DisplayIndex = 5
        DgvCA.Columns("outA").DisplayIndex = 6
        DgvCA.Columns("InAmtC").DisplayIndex = 7
        DgvCA.Columns("OutAmtC").DisplayIndex = 8
        DgvCA.Columns("Remark").DisplayIndex = 9

        DgvCA.Columns("inA").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")
        DgvCA.Columns("outA").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")

        DgvCA.Columns("InAmtC").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")
        DgvCA.Columns("OutAmtC").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")

        DgvCA.Columns("inA").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        DgvCA.Columns("outA").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

        DgvCA.Columns("InAmtC").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        DgvCA.Columns("OutAmtC").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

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
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(247, 247, 247) ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub

    Private Async Sub Button4_Click(sender As Object, e As EventArgs) Handles PictureBox4.Click

        'If cboTitle.Text = "" Then
        '    MsgBox("Cash Account ရွေးပါ။")
        '    Exit Sub
        'End If
        'If cboSubTitle.Text = "" Then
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
            jsonObject("Store") = CboStore.Text
            jsonObject("Title") = cboTitle.Text
            jsonObject("SubTitle") = cboSubTitle.Text
            'အဝယ် (Purchase)
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("Cash/GetCashBookHistory", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            ' Row,CONVERT(VARCHAR(10), IDate, 23) AS IDate,Title +  CASE WHEN Title <> '' THEN ', ' END +  Abt + ', ' + VNo as Description," +
            '  "(InAmt - DisAmt) AS inA, (OutAmt - DisAmt) AS outA, InAmtC,OutAmtC,bankName, CashAccount,Remark
            With Dgv_CA
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 10
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "Description"
                    .Columns(3).DataPropertyName = "bankName"
                    .Columns(4).DataPropertyName = "CashAccount"
                    .Columns(5).DataPropertyName = "inA"
                    .Columns(6).DataPropertyName = "outA"
                    .Columns(7).DataPropertyName = "InAmtC"
                    .Columns(8).DataPropertyName = "OutAmtC"
                    .Columns(9).DataPropertyName = "Remark"
                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(inA)", "")
                    Dim r2 As Double = dt.Compute("SUM(outA)", "")
                    Dim r3 As Double = dt.Compute("SUM(InAmtC)", "")
                    Dim r4 As Double = dt.Compute("SUM(OutAmtC)", "")
                    R("Description") = "Total"
                    R("inA") = r1
                    R("outA") = r2
                    R("InAmtC") = r3
                    R("OutAmtC") = r4

                    dt.Rows.Add(R)
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b

                    'Dgv_CA.Columns(5).Visible = True
                    'Dgv_CA.Columns(6).Visible = False

                    Rpt_Print_Label = "Cash Book Ledger  " & stDate & " to " & edDate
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

    Private Sub cboTitle_DropDownClosed(sender As Object, e As EventArgs) Handles cboTitle.DropDownClosed
        If cboTitle.Text <> "" Then
            '	--TblExpSubTitle AID,tAID,SubName,rKey
            cboSubTitle.DataSource = Nothing
            Dim ds As New DataSet
            ds = New DataSet()
            Dim da As SQLiteDataAdapter
            'TblCashBookSubTitle " + "(tName TEXT DEFAULT '',SubName
            da = New SQLiteDataAdapter("Select SubName From TblCashBookSubTitle where tName =   '" & cboTitle.Text & "'", con_off)
            'da = New SQLiteDataAdapter("Select SubName From TblExpSubTitle where tAID = (Select AID From TblExpTitle Where tName = '" & cboTitle.Text & "' LIMIT 1)", con_off)
            da.Fill(ds, "A")
            Dim R As DataRow = ds.Tables("A").NewRow
            R("SubName") = ""
            ds.Tables("A").Rows.InsertAt(R, 0)
            cboSubTitle.DataSource = ds.Tables("A")
            cboSubTitle.DisplayMember = "SubName"
        End If
    End Sub

End Class