Imports System.Reflection
Imports Newtonsoft.Json.Linq
Imports Spire.Xls

Public Class FrmKyoTinPayPrePaidExpnsOpening
    Public OAID As Integer
    Public OName As String

    Private Sub DgvDesign2(ByVal dgv As DataGridView)
        With dgv
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft11
            .ColumnHeadersDefaultCellStyle.Font = Ft11

            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(102, 102, 102)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(102, 102, 102)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(102, 102, 102)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White

            .AlternatingRowsDefaultCellStyle.BackColor = Color.White ' Color.WhiteSmoke

            .GridColor = Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.BackColor = Color.White ' Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.WhiteSmoke ' Color.White ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub

    Private Sub FrmPersonalDrawing_Load(sender As Object, e As EventArgs) Handles Me.Load
        Me.Cursor = Cursors.WaitCursor
        OAID = 0
        OName = ""
        txtOName.Text = ""
        'txtAmtIn.Text = ""
        DgvDesign2(DgvRow)
        loadToday()
        txtNetAmt.Enabled = False

        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Clear()
        'MenuStrip1.Items.Add("Depreciation တွက်ချက်မှုရပ်တန့်မည်", Nothing, New EventHandler(AddressOf Dep_Stop))
        MenuStrip1.Items.Add("ဖျက်ရန်", Nothing, New EventHandler(AddressOf Dele))
        MenuStrip1.Hide()

        OName = ""
        OAID = 0
        LoadAbt()
        Me.Cursor = Cursors.Arrow
    End Sub
    'Private Sub Dep_Stop()
    '    MenuStrip1.Hide()
    '    Try
    '        Dim d2 As Integer = MessageBox.Show("Depreciation တွက်ချက်မှုရပ်တန့်မည်?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '        If d2 = 6 Then
    '            Dim aid As String = DgvRow.CurrentRow.Cells(3).Value.ToString
    '            If aid <> "" Then
    '                Dim jsonObjectnew As New JObject()
    '                jsonObjectnew("aid") = aid
    '                jsonObjectnew("MeText") = Me.Text
    '                jsonObjectnew("RegAcNo") = RegAcNo
    '                jsonObjectnew("RegKey") = RegKey
    '                Dim jsonToSendnew As String = jsonObjectnew.ToString()
    '                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("UCFix/StopDepreciation", jsonToSendnew)
    '                If responseDictnew.ContainsKey("message") Then
    '                    If responseDictnew("std") = 0 Then
    '                        loadToday()
    '                    End If
    '                    MsgBox(responseDictnew("message").ToString)
    '                End If
    '            End If
    '        End If
    '    Catch ex As Exception

    '    End Try
    'End Sub
    Private Sub Dele()
        MenuStrip1.Hide()
        Try
            Dim aid As String = DgvRow.CurrentRow.Cells(3).Value.ToString
            If aid <> "" Then
                Dim jsonObjectnew As New JObject()
                jsonObjectnew("aid") = aid
                jsonObjectnew("MeText") = "စာရင်းဖွင့် ကြိုတင်ပေးအသုံးစာရိတ်"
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

    Private Sub loadToday()
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("Store") = LoginStore
            jsonObject("Type") = "PrePaidExpense"
            jsonObject("VNo") = "စာရင်းဖွင့် ကြိုတင်ပေးအသုံးစာရိတ်"
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Cash/loadToday_PrepaidOpening", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            With DgvRow
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False ' "N'စားရင်းဖွင့် ပုံသေပိုင်'
                    .ColumnCount = 4
                    ' Abt,FixAmount,FixNetAmount,AID
                    .Columns(0).DataPropertyName = "Abt"
                    .Columns(1).DataPropertyName = "FixAmount"
                    .Columns(2).DataPropertyName = "FixNetAmount"
                    .Columns(3).DataPropertyName = "AID"

                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(FixAmount)", "")
                    Dim r2 As Double = dt.Compute("SUM(FixNetAmount)", "")
                    R("Abt") = "Total"
                    R("FixAmount") = r1
                    R("FixNetAmount") = r2
                    dt.Rows.Add(R)
                    .DataSource = dt
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                End If
            End With

        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("message: " & ex.Message)
        End Try
    End Sub
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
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
        jsonObjectnew("Type") = "PrePaidExpense"
        jsonObjectnew("VNo") = "စာရင်းဖွင့် ကြိုတင်ပေးအသုံးစာရိတ်"

        Me.Cursor = Cursors.WaitCursor
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/PrePaidOpening", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                Dim Dr() As DataRow = ExpenseTitle_Table.Select("Abt = '" & abt & "'  and Type = 'PrePaidExpense'")
                If Dr.Length = 0 Then
                    Dim R As DataRow = ExpenseTitle_Table.NewRow
                    R("Abt") = abt
                    R("Type") = "PrePaidExpense"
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
    Private Sub MenuStrip1_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip1.MouseLeave
        MenuStrip1.Hide()
    End Sub
    Private Sub MenuStrip1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip1.Paint
        Form_Gradient(Me.MenuStrip1, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub DGPurchase_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles DgvRow.MouseClick
        Try
            If DgvRow.Rows.Count > 0 Then
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = DgvRow.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = DgvRow.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = DgvRow.HitTest(e.X, e.Y)
                    If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                        MenuStrip1.Location = New Point(e.X, e.Y + 10)
                        MenuStrip1.Show()
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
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
            'Dim diffMonth As Integer = DateDiff(DateInterval.Month, dt, today)

            'Dim PeMth As Double = amt / mth
            'Dim net As Double = (mth - diffMonth) * PeMth
            'txtNetAmt.Text = CInt(net)
            Dim diffMonth As Integer = DateDiff(DateInterval.Day, dt, today)
            Dim PerDay As Double = (amt / mth / 30.41666)
            Dim net As Double = amt - (PerDay * diffMonth)
            'MessageBox.Show("Month Difference = " & diffMonth)
            If net > 0 Then
                txtNetAmt.Text = CInt(net)
            Else
                txtNetAmt.Text = "0"
            End If
        Else
            txtNetAmt.Text = "0"
        End If
    End Sub
    Private Sub btnStore_Click(sender As Object, e As EventArgs) Handles btnStore.Click
        OAID = 0
        OName = ""
        FrmOtherUserList.type = "PrePaidExpense"
        FrmOtherUserList.ShowDialog()
        txtOName.Text = OName
        'If OAID > 0 Then
        '    CalculateB()
        'End If
    End Sub
    Private Sub LoadAbt()
        Try
            Dim rows() As DataRow = ExpenseTitle_Table.Select("Type = 'PrePaidExpense'")
            Dim New_Dt As DataTable
            If rows.Length > 0 Then
                New_Dt = rows.CopyToDataTable()
                cboAbout.DataSource = New_Dt
                cboAbout.DisplayMember = "Abt"
            End If
        Catch ex As Exception

        End Try
    End Sub
End Class




