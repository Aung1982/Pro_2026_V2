Imports System.Threading
Imports Newtonsoft.Json.Linq

Public Class UCSet_ULog
    Dim U As UCSet_ULog
    Dim Dgv_Log As DataGridView
    Dim Dgv_Topup As DataGridView
    'Public Shared DoSle As String

    Public Sub New()
        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
            'Throw New Exception("UCRegisterItem must be created on STA thread")
            Exit Sub
        End If
        InitializeComponent()
        U = Me
    End Sub
    Public Sub LoadIni()

        Dgv_Topup.Visible = False
        Dgv_Log.Visible = True
        Try
            If LogActionTitle_Table.Rows.Count = 0 Then
                Get_LogTitle()
            End If
        Catch ex As Exception
            Get_LogTitle()
        End Try
        CboAction.DataSource = LogActionTitle_Table
        CboAction.DisplayMember = "Action"

        If x_VrInPoint = True Then
            Dgv_Topup.Columns(2).DefaultCellStyle.Format = "N2"
            Dgv_Topup.Columns(3).DefaultCellStyle.Format = "N2"
        Else
            Dgv_Topup.Columns(2).DefaultCellStyle.Format = "N0"
            Dgv_Topup.Columns(3).DefaultCellStyle.Format = "N0"
        End If

        btnLog.BackColor = Color.FromArgb(125, 125, 125)
        btnLog.ForeColor = Color.White

        BtnSFee.BackColor = Color.White
        BtnSFee.ForeColor = Color.FromArgb(91, 91, 91)

        lblTotal.Visible = False
        txtTotal.Visible = False

        cboDate.SelectedIndex = 0
        CboAction.SelectedIndex = 0
    End Sub

    Private Sub UCSet_ULog_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(DgvLog)
        DesignDGV(DgvTopup)

        Dgv_Log = Me.DgvLog

        Dgv_Log.Location = New Point(1, 98)
        Dgv_Log.Width = 1091
        Dgv_Log.Height = 511

        Dgv_Topup = Me.DgvTopup
        Dgv_Topup.Location = New Point(1, 98)
        Dgv_Topup.Width = 1091
        Dgv_Topup.Height = 511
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
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(190, 190, 190) ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles PictureBox4.Click
        LoadLog()
    End Sub

    Public Async Sub LoadLog()
        Try
            Dim Sdt As String = ""
            Dim Edt As String = ""
            Select Case cboDate.Text
                Case "Today"
                    Sdt = Today.ToString("yyyy-MM-dd")
                    Edt = Today.ToString("yyyy-MM-dd")
                Case "This Week"
                    Dim today As Date = Date.Today
                    ' Sunday = 0, Monday = 1, ... Saturday = 6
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
                    Sdt = startOfWeek.ToString("yyyy-MM-dd")
                    Edt = endOfWeek.ToString("yyyy-MM-dd")
                Case "This Month"
                    Dim mth As Date = New Date(Today.Year, Today.Month, 1)
                    Sdt = mth.ToString("yyyy-MM-dd")
                    Edt = mth.AddMonths(1).AddDays(-1).ToString("yyyy-MM-dd")
                Case "Custom"
                    Sdt = txtSDate.Value.ToString("yyyy-MM-dd")
                    Edt = txtEDate.Value.ToString("yyyy-MM-dd")
            End Select

            Dim oaction As String = ""
            'Dim SDate As String = txtSDate.Value.ToString("yyyy-MM-dd")
            'Dim EDate As String = txtEDate.Value.ToString("yyyy-MM-dd")
            If CboAction.Text <> "" Then oaction = CboAction.Text
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("CboAction") = oaction
            jsonObject("txtSDate") = Sdt
            jsonObject("txtEDate") = Edt
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("Setting/LoadLog_2", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            With Dgv_Log
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 6
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "Date"
                    .Columns(2).DataPropertyName = "DTime"
                    .Columns(3).DataPropertyName = "Action"
                    .Columns(4).DataPropertyName = "Usr"
                    .Columns(5).DataPropertyName = "Remark"
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b

                    Rpt_Print_Label = CboAction.Text
                    Rpt_Print_Dgv = Dgv_Log
                End If
            End With
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub

    Public Async Sub LoadServerFee()
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("Setting/LoadServerFee_2", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            With Dgv_Topup
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 7
                    '  IDate, SUM(InAmt) AS InAmt, SUM(OutAmt) AS OutAmt, COUNT(AccNo) AS AccNo, MAX(Abt) AS Abt
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "InAmt"
                    .Columns(3).DataPropertyName = "OutAmt"
                    .Columns(4).DataPropertyName = "AccNo"
                    .Columns(5).DataPropertyName = "Abt"
                    .Columns(6).DataPropertyName = "Remark"
                    Dim R As DataRow = dt.NewRow
                    Dim r0 As Double = dt.Compute("SUM(InAmt)", "")
                    Dim r2 As Double = dt.Compute("SUM(OutAmt)", "")
                    'R("Address") = "Total"
                    R("InAmt") = r0
                    R("OutAmt") = r2
                    dt.Rows.Add(R)

                    'Dim Topup As Double = GetDataFromApi("http://" & ApiUrl & "/api/Setting/Topup_Amount/" & DbName & "/" & RegKey)
                    'Dim R1 As DataRow = dt.NewRow
                    'R1("AccNo") = "Total"
                    'R1("InAmt") = Topup
                    'dt.Rows.Add(R1)
                    .DataSource = dt

                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                    txtTotal.Text = Tp(r0 - r2)
                    Rpt_Print_Label = CboAction.Text
                    Rpt_Print_Dgv = Dgv_Topup
                End If
            End With
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub btnLog_Click(sender As Object, e As EventArgs) Handles btnLog.Click
        btnLog.BackColor = Color.FromArgb(125, 125, 125)
        btnLog.ForeColor = Color.White

        BtnSFee.BackColor = Color.White
        BtnSFee.ForeColor = Color.FromArgb(91, 91, 91)

        CboAction.DataSource = LogActionTitle_Table
        CboAction.DisplayMember = "Action"
        Dgv_Log.Visible = True
        Dgv_Topup.Visible = False

        CboAction.Visible = True
        pnlDate.Visible = True
        PictureBox4.Visible = True

        lblTotal.Visible = False
        txtTotal.Visible = False
    End Sub

    Private Sub BtnSFee_Click(sender As Object, e As EventArgs) Handles BtnSFee.Click
        BtnSFee.BackColor = Color.FromArgb(125, 125, 125)
        BtnSFee.ForeColor = Color.White

        btnLog.BackColor = Color.White
        btnLog.ForeColor = Color.FromArgb(91, 91, 91)

        Dgv_Log.Visible = False
        Dgv_Topup.Visible = True
        CboAction.DataSource = Nothing

        CboAction.Visible = False
        pnlDate.Visible = False
        PictureBox4.Visible = False

        lblTotal.Visible = True
        txtTotal.Visible = True
        LoadServerFee()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        cboDate.SelectedIndex = 0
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
End Class
