Imports Newtonsoft.Json.Linq

Public Class FrmDeperationRecord
    Private isFixed As Boolean
    Private Sub FrmDeperationRecord_Load(sender As Object, e As EventArgs) Handles Me.Load
        cboSearchType.SelectedIndex = 0
        chkPeroid.Checked = True
        DesignDGV(DGV_AllList)
        If x_VrInPoint = True Then
            DGV_AllList.Columns(2).DefaultCellStyle.Format = "N2"
            DGV_AllList.Columns(5).DefaultCellStyle.Format = "N2"
            DGV_AllList.Columns(6).DefaultCellStyle.Format = "N2"
        Else
            DGV_AllList.Columns(2).DefaultCellStyle.Format = "N0"
            DGV_AllList.Columns(5).DefaultCellStyle.Format = "N0"
            DGV_AllList.Columns(6).DefaultCellStyle.Format = "N0"
        End If
        isFixed = False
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
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(230, 230, 230) ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub
    Private Async Sub PictureBox4_Click(sender As Object, e As EventArgs) Handles PictureBox4.Click
        If cboSearchType.Text = "" Then
            MsgBox("ရှာဖွေပုံစံ ရွေးပါ။")
            Exit Sub
        End If

        Me.Cursor = Cursors.WaitCursor
        Dim stDate As String = ""
        Dim edDate As String = ""
        Select Case cboDate.Text
            Case "All"
                Dim sd As Date = New Date(2000, 1, 1)
                stDate = sd.ToString("yyyy-MM-dd")
                edDate = Today.ToString("yyyy-MM-dd")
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
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("Cash/GetAssetRemainingValue", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            isFixed = False
            'With DGV_AllList
            '    .DataSource = Nothing
            DGV_AllList.Rows.Clear()

            If dt.Rows().Count > 0 Then
                For j As Integer = 0 To dt.Rows().Count - 1
                    DGV_AllList.Rows.Add()
                    With dt.Rows(j)
                        DGV_AllList.Rows(j).Cells(0).Value = .Item("Row").ToString
                        DGV_AllList.Rows(j).Cells(1).Value = .Item("Abt").ToString
                        DGV_AllList.Rows(j).Cells(2).Value = .Item("FixNetAmount")
                        DGV_AllList.Rows(j).Cells(3).Value = .Item("fixStDate").ToString
                        DGV_AllList.Rows(j).Cells(4).Value = .Item("GetMonth").ToString
                        If .Item("AccDep") < .Item("RemainingValue") Then
                        End If
                        DGV_AllList.Rows(j).Cells(5).Value = .Item("AccDep")
                        DGV_AllList.Rows(j).Cells(6).Value = .Item("RemainingValue")
                        DGV_AllList.Rows(j).Cells(7).Value = .Item("AID")
                        If .Item("isFixed") = 1 Then
                            DGV_AllList.Rows(j).Cells(8).Value = True
                        Else
                            DGV_AllList.Rows(j).Cells(8).Value = False
                        End If
                    End With
                Next

                '.AutoGenerateColumns = False
                '.ColumnCount = 9
                '.Columns(0).DataPropertyName = "Row"
                '.Columns(1).DataPropertyName = "Abt"
                '.Columns(2).DataPropertyName = "FixNetAmount"
                '.Columns(3).DataPropertyName = "fixStDate"
                '.Columns(4).DataPropertyName = "GetMonth"
                '.Columns(5).DataPropertyName = "AccDep"
                '.Columns(6).DataPropertyName = "RemainingValue"
                '.Columns(7).DataPropertyName = "AID"
                '.Columns(8).DataPropertyName = "isFixed"
                '.DataSource = dt
                DGV_AllList.DefaultCellStyle.WrapMode = DataGridViewTriState.True
                DGV_AllList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                If cboSearchType.Text = "ပုံသေပိုင်ပစ္စည်း" Then isFixed = True
            End If
            'End With
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub

    'Private Sub Dep_Stop()
    '    Try
    '        Dim aid As String = DGV_AllList.CurrentRow.Cells(7).Value.ToString
    '        Dim b_ As Boolean = DGV_AllList.CurrentRow.Cells(8).Value
    '        If aid <> "" And b_ Then
    '            Dim d2 As Integer = MessageBox.Show("Depreciation တွက်ချက်မှုရပ်တန့်မည်?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '            If d2 = 6 Then
    '                Dim jsonObjectnew As New JObject()
    '                jsonObjectnew("aid") = aid
    '                jsonObjectnew("MeText") = Me.Text
    '                jsonObjectnew("RegAcNo") = RegAcNo
    '                jsonObjectnew("RegKey") = RegKey
    '                Dim jsonToSendnew As String = jsonObjectnew.ToString()
    '                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("UCFix/StopDepreciation", jsonToSendnew)
    '                If responseDictnew.ContainsKey("message") Then
    '                    If responseDictnew("std") = 0 Then
    '                        'loadToday()
    '                    End If
    '                    MsgBox(responseDictnew("message").ToString)
    '                End If
    '            End If
    '        End If
    '    Catch ex As Exception

    '    End Try
    'End Sub

    'Private Sub DGV_AllList_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGV_AllList.CellContentClick
    '    Try
    '        If isFixed Then
    '            Dep_Stop()
    '        End If
    '    Catch ex As Exception

    '    End Try

    'End Sub
End Class