Imports Newtonsoft.Json.Linq

Public Class FrmDeperationRecord
    Private Sub FrmDeperationRecord_Load(sender As Object, e As EventArgs) Handles Me.Load
        cboSearchType.SelectedIndex = 0
        chkPeroid.Checked = True
        DesignDGV(DGV_AllList)
        If x_VrInPoint = True Then
            DGV_AllList.Columns(2).DefaultCellStyle.Format = "N2"
            DGV_AllList.Columns(5).DefaultCellStyle.Format = "N2"
        Else
            DGV_AllList.Columns(2).DefaultCellStyle.Format = "N0"
            DGV_AllList.Columns(5).DefaultCellStyle.Format = "N0"
        End If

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
    Private Sub PictureBox4_Click(sender As Object, e As EventArgs) Handles PictureBox4.Click
        If cboSearchType.Text = "" Then
            MsgBox("ရှာဖွေပုံစံ ရွေးပါ။")
            Exit Sub
        End If

        Me.Cursor = Cursors.WaitCursor
        Dim stDate As String = ""
        Dim edDate As String = ""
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

                Dim mth As Date = New Date(Today.Year, Today.Month, 1)
                edDate = mth.ToString("yyyy-MM-dd")
        End Select

        Dim isLive As String = ""
        If chkPeroid.Checked Then isLive = "1"
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("sDt") = stDate
            jsonObject("eDt") = edDate
            jsonObject("Type") = cboSearchType.Text
            jsonObject("isLive") = isLive
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Cash/GetAssetRemainingValue", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            With DGV_AllList
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 7
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "Abt"
                    .Columns(2).DataPropertyName = "FixNetAmount"
                    .Columns(3).DataPropertyName = "fixStDate"
                    .Columns(4).DataPropertyName = "GetMonth"
                    .Columns(5).DataPropertyName = "RemainingValue"
                    .Columns(6).DataPropertyName = "AID"
                    'Dim R As DataRow = dt.NewRow
                    'Dim r1 As Double = dt.Compute("SUM(inA)", "")
                    'Dim r2 As Double = dt.Compute("SUM(outA)", "")
                    'Dim r3 As Double = dt.Compute("SUM(InAmtC)", "")
                    'Dim r4 As Double = dt.Compute("SUM(OutAmtC)", "")
                    'R("sTime") = "Total"
                    'R("inA") = r1
                    'R("outA") = r2
                    'R("InAmtC") = r3
                    'R("OutAmtC") = r4
                    'dt.Rows.Add(R)

                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    'If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b

                    'Rpt_Print_Label = "Cash Account (ငွေသွင်း/ငွေထုတ် မှတ်တမ်း) " & stDate & " to " & edDate
                    'Rpt_Print_Dgv = Dgv_CA
                End If
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try

        Me.Cursor = Cursors.Arrow

    End Sub
End Class