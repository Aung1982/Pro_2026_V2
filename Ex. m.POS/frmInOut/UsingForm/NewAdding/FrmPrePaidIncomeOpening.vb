Imports System.Reflection
Imports Newtonsoft.Json.Linq
Imports Spire.Xls

Public Class FrmPrePaidIncomeOpening
    Public OAID As Integer
    Public OName As String

    Private Sub DgvDesign2(ByVal dgv As DataGridView)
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
            .DefaultCellStyle.SelectionBackColor = Color.White ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub

    Private Sub FrmPersonalDrawing_Load(sender As Object, e As EventArgs) Handles Me.Load
        OAID = 0
        OName = ""
        txtOName.Text = ""
        txtNetAmt.Enabled = False
        DgvDesign2(DgvRow)
        loadToday()

        OName = ""
        OAID = 0
        LoadAbt()
        Me.ControlBox = False
    End Sub

    Private Sub DgvRow_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DgvRow.CellFormatting
        If e.RowIndex < 0 Then Exit Sub
        If DgvRow.Columns(e.ColumnIndex).Name = "Column3" Then
            Dim isDel As Integer = 0
            If e.Value IsNot Nothing Then
                Integer.TryParse(e.Value.ToString(), isDel)
            End If
            e.Value = My.Resources.Resources.del_in_dgv
            e.FormattingApplied = True
            Exit Sub
        End If

    End Sub
    Private Sub DgvRow_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvRow.CellClick
        If e.RowIndex < 0 Then Exit Sub
        If DgvRow.Columns(e.ColumnIndex).Name = "Column3" Then
            Dele()
        End If
        'DataSetFrom_(cboStore.Text)
        'DgvDetails.DataSource = Nothing
    End Sub

    Private Sub Dele()

        Try
            Dim aid As String = DgvRow.CurrentRow.Cells(3).Value.ToString
            If aid <> "" Then
                Dim jsonObjectnew As New JObject()
                jsonObjectnew("aid") = aid
                jsonObjectnew("MeText") = "စာရင်းဖွင့်ကြိုတင်ရဝင်ငွေ"
                jsonObjectnew("RegAcNo") = RegAcNo
                jsonObjectnew("RegKey") = RegKey
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/Dele_PrepaidOpening", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        loadToday()
                    End If
                    MsgBox(responseDictnew("message").ToString)
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Async Sub loadToday()
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("Store") = LoginStore
            jsonObject("Type") = "PrePaidIncome"
            jsonObject("VNo") = "စာရင်းဖွင့်ကြိုတင်ရဝင်ငွေ"
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("Cash/loadToday_PrepaidOpening", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            DgvRow.Rows.Clear()
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                For j As Integer = 0 To dt.Rows().Count - 1
                    DgvRow.Rows.Add()
                    With dt.Rows(j)
                        DgvRow.Rows(j).Cells(0).Value = .Item("Abt").ToString
                        DgvRow.Rows(j).Cells(1).Value = .Item("FixAmount").ToString
                        DgvRow.Rows(j).Cells(2).Value = .Item("FixNetAmount").ToString
                        DgvRow.Rows(j).Cells(3).Value = .Item("AID").ToString
                    End With
                Next
                DgvRow.DefaultCellStyle.WrapMode = DataGridViewTriState.True
                DgvRow.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
            End If

            'With DgvRow
            '    .DataSource = Nothing
            '    If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
            '        .AutoGenerateColumns = False ' "N'စားရင်းဖွင့် ပုံသေပိုင်'
            '        .ColumnCount = 4
            '        ' Abt,FixAmount,FixNetAmount,AID
            '        .Columns(0).DataPropertyName = "Abt"
            '        .Columns(1).DataPropertyName = "FixAmount"
            '        .Columns(2).DataPropertyName = "FixNetAmount"
            '        .Columns(3).DataPropertyName = "AID"

            '        Dim R As DataRow = dt.NewRow
            '        Dim r1 As Double = dt.Compute("SUM(FixAmount)", "")
            '        Dim r2 As Double = dt.Compute("SUM(FixNetAmount)", "")
            '        R("Abt") = "Total"
            '        R("FixAmount") = r1
            '        R("FixNetAmount") = r2
            '        dt.Rows.Add(R)
            '        .DataSource = dt
            '        If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
            '        .DefaultCellStyle.WrapMode = DataGridViewTriState.True
            '        .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
            '    End If
            'End With

        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("message: " & ex.Message)
        End Try
        Me.Cursor = Cursors.Arrow
    End Sub
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button1.Click
        DoAction()
    End Sub
    Private Sub DoAction()

        Dim NetAmt As Double = ChangeNumber(txtNetAmt.Text)
        If NetAmt < 0 Then
            MsgBox("ငွေ Amount မှားနေသည်။")
            Exit Sub
        End If

        Dim abt As String = UnUsedRemove(cboAbout.Text)
        Dim rmk As String = UnUsedRemove(txtRemark.Text)

        Dim PerMonth As Integer = ChangeNumber(txtFixedMonth.Text)
        If PerMonth <= 0 Then
            MsgBox("သက်တမ်း မှားနေသည်။")
            Exit Sub
        End If
        'New
        Dim Dt_e As String = pikEDate.Value.ToString("yyyy-MM-dd")
        Dim orderListnew As New List(Of Dictionary(Of String, String))()
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("Amt") = ChangeNumber(txtAmount.Text).ToString 'FixNetAmount
        jsonObjectnew("NetAmt") = NetAmt.ToString 'FixAmount
        jsonObjectnew("PerMonth") = PerMonth.ToString
        jsonObjectnew("Dt_e") = Dt_e
        jsonObjectnew("abt") = abt
        jsonObjectnew("rmk") = rmk
        jsonObjectnew("MeText") = Me.Text
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("LoginStore") = LoginStore
        jsonObjectnew("RegAcNo") = RegAcNo
        jsonObjectnew("OAID") = OAID.ToString
        jsonObjectnew("Type") = "PrePaidIncome"
        jsonObjectnew("VNo") = "စာရင်းဖွင့်ကြိုတင်ရဝင်ငွေ"

        Me.Cursor = Cursors.WaitCursor
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/PrePaidOpening", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                Dim Dr() As DataRow = ExpenseTitle_Table.Select("Abt = '" & abt & "'  and Type = 'PrePaidIncome'")
                If Dr.Length = 0 Then
                    Dim R As DataRow = ExpenseTitle_Table.NewRow
                    R("Abt") = abt
                    R("Type") = "PrePaidIncome"
                    ExpenseTitle_Table.Rows.InsertAt(R, 0)
                    LoadAbt()
                End If

                txtClrs()
                loadToday()
            End If
            MsgBox(responseDictnew("message").ToString)
        End If
        Me.Cursor = Cursors.Arrow
    End Sub

    Private Sub txtClrs()
        txtNetAmt.Text = ""
        txtRemark.Text = ""
        txtAmount.Text = ""
        txtFixedMonth.Text = "1"
        txtOName.Text = ""
        OName = ""
        OAID = 0
    End Sub
    Private Sub txtAmount_KeyDown(sender As Object, e As KeyEventArgs) Handles txtAmount.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                DoAction()
        End Select
    End Sub

    Private Sub txtAmount_TextChanged(sender As Object, e As EventArgs) Handles txtAmount.TextChanged, txtFixedMonth.TextChanged
        CalAmount()
    End Sub

    Private Sub DateTimePicker1_ValueChanged(sender As Object, e As EventArgs) Handles pikEDate.ValueChanged
        CalAmount()
    End Sub

    Private Sub CalAmount()
        Dim amt As Double = ChangeNumber(txtAmount.Text)
        Dim mth As Integer = ChangeNumber(txtFixedMonth.Text)
        If amt > 0 And mth > 0 Then
            Dim dt As Date = pikEDate.Value
            Dim today As Date = Date.Today

            Dim diffMonth As Integer = DateDiff(DateInterval.Day, dt, today)
            Dim PerDay As Double = (amt / mth / 30.41666)
            Dim net As Double = amt - (PerDay * diffMonth)
            If net > 0 Then
                txtNetAmt.Text = CInt(net)
            Else
                txtNetAmt.Text = "0"
            End If
        Else
            txtNetAmt.Text = "0"
        End If
    End Sub
    Private Sub btnStore_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        OAID = 0
        OName = ""
        FrmOtherUserList.type = "PrePaidIncome"
        FrmOtherUserList.ShowDialog()
        txtOName.Text = OName
        'If OAID > 0 Then
        '    CalculateB()
        'End If
    End Sub
    Private Sub LoadAbt()
        Try
            Dim rows() As DataRow = ExpenseTitle_Table.Select("Type = 'PrePaidIncome'")
            Dim New_Dt As DataTable
            If rows.Length > 0 Then
                New_Dt = rows.CopyToDataTable()
                cboAbout.DataSource = New_Dt
                cboAbout.DisplayMember = "Abt"
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub
End Class



