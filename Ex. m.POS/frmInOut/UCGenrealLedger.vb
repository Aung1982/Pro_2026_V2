Imports System.Net.Sockets
Imports System.Runtime.Remoting.Metadata.W3cXsd2001
Imports System.Security.Cryptography
Imports System.Threading
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.ListView
Imports Newtonsoft.Json.Linq
Imports Spire.Pdf.Exporting.XPS.Schema

Public Class UCGenrealLedger
    Public Shared U As UCGenrealLedger
    Public Shared dt_ As DataTable = New DataTable()
    Public Sub New()
        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
            'Throw New Exception("UCRegisterItem must be created on STA thread")
            Exit Sub
        End If
        InitializeComponent()
        U = Me
    End Sub
    Public Sub LoadIni()
        cboBSYear.Items.Clear()
        For i As Integer = 2025 To Today.Year
            cboBSYear.Items.Add(i.ToString)
        Next
        Try
            cboBSYear.SelectedIndex = cboBSYear.Items.Count - 1
            cboBSMonth.SelectedIndex = Today.Month '- 1
        Catch ex As Exception

        End Try

        If dt_.Columns.Count = 0 Then
            dt_.Columns.AddRange(New DataColumn() {
          New DataColumn("Title", GetType(String)),
          New DataColumn("Plus", GetType(String)),
           New DataColumn("Minus", GetType(String)),
            New DataColumn("Action", GetType(String)),
               New DataColumn("Color", GetType(Font)),
               New DataColumn("AID", GetType(Integer))
          })
        End If
        loadData()
        lblDetailsTotal.Text = "0"

        If x_VrInPoint = True Then
            DgvRow.Columns(1).DefaultCellStyle.Format = "N2"
            DgvRow.Columns(2).DefaultCellStyle.Format = "N2"

            DgvDetails.Columns(1).DefaultCellStyle.Format = "N2"
            DgvDetails.Columns(2).DefaultCellStyle.Format = "N2"
        Else
            DgvRow.Columns(1).DefaultCellStyle.Format = "N0"
            DgvRow.Columns(2).DefaultCellStyle.Format = "N0"

            DgvDetails.Columns(1).DefaultCellStyle.Format = "N0"
            DgvDetails.Columns(2).DefaultCellStyle.Format = "N0"
        End If
    End Sub
    Private Sub loadData()
        DesignDGV(DgvRow)
        DesignDGV_Details(DgvDetails)
    End Sub
    Private Sub DesignDGV_Details(ByVal dgv As DataGridView)
        With dgv
            .RowTemplate.Height = 38
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft11
            .ColumnHeadersDefaultCellStyle.Font = Ft11

            .ColumnHeadersDefaultCellStyle.BackColor = Color.White 'Color.FromArgb(125, 125, 125)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(125, 125, 125)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(125, 125, 125)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(125, 125, 125) ' Color.White

            .AlternatingRowsDefaultCellStyle.BackColor = Color.White 'Color.FromArgb(247, 247, 247) '  Color.WhiteSmoke

            .GridColor = Color.FromArgb(190, 190, 190)
            .DefaultCellStyle.BackColor = Color.White ' Color.FromArgb(247, 247, 247) 'Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.FromArgb(125, 125, 125) ' Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(247, 247, 247) ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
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
    Public Sub AddRow(ByVal Acc As String, ByVal plus As String, ByVal minus As String, ByVal act As String, ByVal f1 As Font, ByVal aid As Integer)
        dt_.Rows.Add(New Object() {Acc, plus, minus, act, f1, aid})
    End Sub
    Public Sub AssignToRow(ByVal Acc As String, ByVal plus As String, ByVal minus As String, ByVal act As String, ByVal f1 As Font, ByVal dte As String, ByVal aid_ As Integer)
        DgvRow.Rows.Add()
        Dim rw As Integer = DgvRow.Rows.Count - 1
        DgvRow.Rows(rw).Cells(0).Value = Acc
        DgvRow.Rows(rw).Cells(1).Value = plus
        DgvRow.Rows(rw).Cells(2).Value = minus
        DgvRow.Rows(rw).Cells(3).Value = act
        DgvRow.Rows(rw).Cells(4).Value = dte
        DgvRow.Rows(rw).Cells(5).Value = aid_
        DgvRow.Rows(rw).Cells(0).Style.Font = f1
    End Sub
    Private Async Sub DataSetFrom_()
        '  Dim q As String = "Select IDate,Store,rKey,Description,Amt,Amt_b From dbo.fn_CashBookSummaryToday(NULL, N'mPosReg7764');" -- NULL ထည့်ရင် Store အားလုံး
        Try
            DgvRow.Rows.Clear()
            dt_.Rows.Clear()
            Dim st = ""
            'If (cboStore.Text <> "") Then st = cboStore.Text
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("Store") = st
            jsonObject("year_") = CInt(ChangeNumber(cboBSYear.Text))
            jsonObject("month_") = cboBSMonth.SelectedIndex '+ 1
            Me.Cursor = Cursors.WaitCursor
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = Await PostJsonToApi_DT("Cash/TriToLedger", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                Dim AmtIn As Double = dt.Compute("SUM(Amt_p)", "")
                Dim AmtOut As Double = dt.Compute("SUM(Amt_m)", "")
                lblDetailsTotal.Text = Tp(AmtIn - AmtOut)
                For i As Integer = 0 To dt.Rows().Count - 1
                    With dt.Rows(i)
                        If .Item("ft") = 0 Then
                            AddRow(.Item("Description"), Tp(.Item("Amt_m")), Tp(.Item("Amt_p")), .Item("Type"), Ft11, .Item("IOs"))
                        ElseIf .Item("ft") = 1 Then
                            AddRow(.Item("Description"), "", "", "", Ft11b, 0)
                        End If
                    End With
                Next
                AddRow("TOTAL", Tp(AmtOut), Tp(AmtIn), "", Ft11b, 0)
            End If

            LoadToDgv(cboBSYear.Text & "/" & cboBSMonth.Text)
            Rpt_Print_Label = "Ledger (" & cboBSYear.Text & " to " & cboBSMonth.Text & ")"
            Rpt_Print_Dgv = DgvRow
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
        End Try
        DgvRow.Cursor = Cursors.Arrow
        DgvDetails.Cursor = Cursors.Arrow
    End Sub
    'Private Async Sub DataSetFrom_()
    '    Dim stDate As String = "" ' New Date(Today.Year, Today.Month, 1)   ' လ current ရဲ့ 1ရက်
    '    Dim edDate As String = "" 'Today.ToString("yyyy-MM-dd")         ' လက်ရှိ Date အပြည့်
    '    Select Case cboDate.Text
    '        Case "Today"
    '            stDate = Today.ToString("yyyy-MM-dd")
    '            edDate = Today.ToString("yyyy-MM-dd")
    '        Case "This Week"
    '            Dim today As Date = Date.Today

    '            Dim dow As Integer = CInt(today.DayOfWeek)
    '            Dim offset As Integer = If(dow = 0, -6, (1 - dow))

    '            Dim startOfWeek As Date = today.AddDays(offset)
    '            Dim endOfWeek As Date = startOfWeek.AddDays(6)

    '            ' ဒီလထဲမှာ Clamp လုပ်ချင်ရင်
    '            Dim firstDayOfMonth As Date = New Date(today.Year, today.Month, 1)
    '            Dim lastDayOfMonth As Date = firstDayOfMonth.AddMonths(1).AddDays(-1)

    '            If startOfWeek < firstDayOfMonth Then
    '                startOfWeek = firstDayOfMonth
    '            End If
    '            If endOfWeek > lastDayOfMonth Then
    '                endOfWeek = lastDayOfMonth
    '            End If
    '            stDate = startOfWeek.ToString("yyyy-MM-dd")
    '            edDate = endOfWeek.ToString("yyyy-MM-dd")
    '        Case "This Month"
    '            Dim mth As Date = New Date(Today.Year, Today.Month, 1)
    '            stDate = mth.ToString("yyyy-MM-dd")
    '            edDate = mth.AddMonths(1).AddDays(-1).ToString("yyyy-MM-dd")
    '        Case "Custom"
    '            stDate = txtSDate.Value.ToString("yyyy-MM-dd")
    '            edDate = txtEDate.Value.ToString("yyyy-MM-dd")
    '    End Select

    '    '  Dim q As String = "Select IDate,Store,rKey,Description,Amt,Amt_b From dbo.fn_CashBookSummaryToday(NULL, N'mPosReg7764');" -- NULL ထည့်ရင် Store အားလုံး
    '    Try

    '        '        EXEC sp_TriToLedger  @Store   = 'Main Store',
    '        '@rKey= 'mPosReg7764',
    '        '@Year_ =2026,
    '        '@Month_ = 4; 
    '        DgvRow.Rows.Clear()
    '        dt_.Rows.Clear()
    '        Dim st = ""
    '        If (cboStore.Text <> "") Then st = cboStore.Text
    '        Dim jsonObject As New JObject()
    '        jsonObject("RegKey") = RegKey
    '        jsonObject("cboDate") = cboDate.Text
    '        jsonObject("cboStore") = st
    '        jsonObject("isLedger") = 1
    '        jsonObject("txtSDate") = stDate
    '        jsonObject("txtEDate") = edDate
    '        Me.Cursor = Cursors.WaitCursor
    '        Dim jsonToSend As String = jsonObject.ToString()
    '        Dim dt As DataTable
    '        Dim api As ApiResult = Await PostJsonToApi_DT("Cash/getLedger_SP_dt_2", jsonToSend)
    '        Me.Cursor = Cursors.Arrow
    '        If api.Success Then
    '            dt = api.Table
    '        Else
    '            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
    '            Exit Sub
    '        End If

    '        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
    '            Dim AmtIn As Double = dt.Compute("SUM(Amt_p)", "")
    '            Dim AmtOut As Double = dt.Compute("SUM(Amt_m)", "")
    '            lblDetailsTotal.Text = Tp(AmtIn - AmtOut)
    '            For i As Integer = 0 To dt.Rows().Count - 1
    '                With dt.Rows(i)
    '                    If .Item("ft") = 0 Then
    '                        AddRow(.Item("Description"), Tp(.Item("Amt_m")), Tp(.Item("Amt_p")), .Item("Type"), Ft11)
    '                    ElseIf .Item("ft") = 1 Then
    '                        AddRow(.Item("Description"), "", "", "", Ft11b)
    '                    End If
    '                End With
    '            Next
    '        End If
    '        LoadToDgv(cboDate.Text)
    '        Rpt_Print_Label = "Ledger (" & stDate & " to " & edDate & ")"
    '        Rpt_Print_Dgv = DgvRow
    '    Catch ex As Exception
    '        Me.Cursor = Cursors.Arrow
    '    End Try
    'End Sub

    Private Sub LoadToDgv(ByVal d As String)

        If dt_.Rows().Count > 0 Then
            For i As Integer = 0 To dt_.Rows().Count - 1
                Dim clr As Font = dt_.Rows(i).Item("Color")
                AssignToRow(dt_.Rows(i).Item("Title"), dt_.Rows(i).Item("Plus"), dt_.Rows(i).Item("Minus"), dt_.Rows(i).Item("Action"), clr, d, dt_.Rows(i).Item("AID"))
            Next
        End If

    End Sub


    Private Sub PictureBox4_Click(sender As Object, e As EventArgs)
        DataSetFrom_()
    End Sub
    Private Sub DgvRow_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DgvRow.CellDoubleClick
        Try
            Dim senderGrid = DirectCast(sender, DataGridView)
            If TypeOf senderGrid.Columns(e.ColumnIndex) Is DataGridViewTextBoxColumn AndAlso
            e.RowIndex >= 0 Then
                Dim chk As String = DgvRow.CurrentRow.Cells(3).Value.ToString
                If e.ColumnIndex = 0 Then
                    Dim In_ As Double = ChangeNumber(DgvRow.CurrentRow.Cells(1).Value.ToString)
                    Dim Out_ As Double = ChangeNumber(DgvRow.CurrentRow.Cells(2).Value.ToString)
                    Dim aid_ As Integer = ChangeNumber(DgvRow.CurrentRow.Cells(5).Value.ToString)
                    Dim Amt As Double = In_
                    If Out_ <> 0 Then Amt = Out_
                    DetailClick(chk, DgvRow.CurrentRow.Cells(0).Value.ToString, Amt, aid_) ' DgvRow.CurrentRow.Cells(4).Value.ToString,
                End If
                End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub DetailClick(ByVal cName As String, ByVal title_ As String, ByVal CurrentAmount As Double, ByVal aid_ As Integer)
        Try
            'If cName = "AccReceive" Or cName = "AccountsPayable" Then
            '    MsgBox("အကြွေး Tab တွင် Ledger ကို ကြည့်ပါရန်။")
            '    Exit Sub
            'End If
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            'jsonObject("cboDate") = get_d
            jsonObject("Type") = cName
            jsonObject("CurrentAmount") = CurrentAmount
            jsonObject("year_") = CInt(ChangeNumber(cboBSYear.Text))
            jsonObject("month_") = cboBSMonth.SelectedIndex
            'jsonObject("Store") = cboStore.Text
            jsonObject("Title") = title_
            jsonObject("AID") = aid_
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Cash/getLedger_DetailClick_3", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            With DgvDetails
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 3
                    .Columns(0).DataPropertyName = "Description"
                    .Columns(1).DataPropertyName = "Amt_m"
                    .Columns(2).DataPropertyName = "Amt_p"

                    'Dim rR1 As Double = dt.Compute("SUM(Amt_m)", "")
                    'Dim rR2 As Double = dt.Compute("SUM(Amt_p)", "")
                    'Dim Rw As DataRow = dt.NewRow
                    'Rw("Description") = "TOTAL"
                    'Rw("Amt_m") = rR1
                    'Rw("Amt_p") = rR2
                    'dt.Rows.Add(Rw)
                    'If cName = "CInByAmt" Then
                    '    Dim rR1 As Double = dt.Compute("SUM(Amt2)", "")
                    '    Dim Rw As DataRow = dt.NewRow
                    '    Rw("VNo") = "ပြင်ဆင်ခြင်းမှ ပြန်အမ်းငွေများ (-)"
                    '    Rw("Amt") = rR1
                    '    dt.Rows.Add(Rw)
                    'End If

                    'If cName = "SOutByAmt" Then  '(d.OutAmt + d.OutAmt_b) AS Amt2
                    '    Dim rR1 As Double = dt.Compute("SUM(Amt2)", "")
                    '    Dim Rw As DataRow = dt.NewRow
                    '    Rw("VNo") = "ပြင်ဆင်ခြင်းမှ ပြန်ဝင်ငွေများ (-)"
                    '    Rw("Amt") = rR1
                    '    dt.Rows.Add(Rw)
                    'End If

                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    .Columns(0).HeaderText = title_ & " Ledger"
                End If
            End With

        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    'Private Sub UCGenrealLedger_Load(sender As Object, e As EventArgs) Handles Me.Load
    '    cboStore.DataSource = Store_Table
    '    cboStore.DisplayMember = "Store"
    '    cboStore.Text = LoginStore
    'End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs)
        'DGTOEXEL(DgvRow, "abc", "", " Date: ")
        FrmDeperationRecord.ShowDialog()
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        DataSetFrom_()
    End Sub
End Class
