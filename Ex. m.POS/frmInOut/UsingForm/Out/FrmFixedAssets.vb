
Imports Newtonsoft.Json.Linq
Imports Spire.Xls

Public Class FrmFixedAssets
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
        ChkIsConsign.Checked = False

        cboCashBank.DataSource = If(LoginCashAccount = "Owner Account", CashAccount_Table, GetCashOnlyTable(False))
        cboCashBank.DisplayMember = "Account"
        cboCashBank.Text = "CASH"

        DgvDesign2(DgvRow)
        'loadToday()

        OName = ""
        OAID = 0
        LoadAbt()
    End Sub
    Private Sub LoadAbt()
        Try
            Dim rows() As DataRow = ExpenseTitle_Table.Select("Type = 'OutFxAsst'")
            Dim New_Dt As DataTable
            If rows.Length > 0 Then
                New_Dt = rows.CopyToDataTable()
                cboAboutTitle.DataSource = New_Dt
                cboAboutTitle.DisplayMember = "Abt"
            End If
        Catch ex As Exception

        End Try
    End Sub
    'Private Sub Dep_Stop()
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
    '                        'loadToday()
    '                    End If
    '                    MsgBox(responseDictnew("message").ToString)
    '                End If
    '            End If
    '        End If
    '    Catch ex As Exception

    '    End Try
    'End Sub
    'Private Sub Dele()
    '    Try
    '        Dim aid As String = DgvRow.CurrentRow.Cells(3).Value.ToString
    '        If aid <> "" Then
    '            Dim cash As Double = ChangeNumber(DgvRow.CurrentRow.Cells(1).Value.ToString)
    '            Dim bank As Double = ChangeNumber(DgvRow.CurrentRow.Cells(2).Value.ToString)

    '            Dim jsonObjectnew As New JObject()
    '            jsonObjectnew("aid") = aid
    '            jsonObjectnew("cash") = cash.ToString
    '            jsonObjectnew("bank") = bank.ToString
    '            jsonObjectnew("S_AID") = DgvRow.CurrentRow.Cells(4).Value.ToString
    '            jsonObjectnew("MeText") = Me.Text
    '            jsonObjectnew("RegAcNo") = RegAcNo
    '            jsonObjectnew("RegKey") = RegKey
    '            Dim jsonToSendnew As String = jsonObjectnew.ToString()
    '            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/Dele_FixedAssets", jsonToSendnew)
    '            If responseDictnew.ContainsKey("message") Then
    '                If responseDictnew("std") = 0 Then
    '                    'loadToday()
    '                End If
    '                MsgBox(responseDictnew("message").ToString)
    '            End If
    '        End If
    '    Catch ex As Exception

    '    End Try
    'End Sub

    'Private Async Sub loadToday()
    '    Try
    '        Dim LDate = LoginDate.ToString("yyyy-MM-dd")
    '        Dim jsonObject As New JObject()
    '        jsonObject("RegKey") = RegKey
    '        jsonObject("LoginDate") = LDate
    '        jsonObject("LoginCashAccount") = LoginCashAccount

    '        Dim jsonToSend As String = jsonObject.ToString()
    '        Dim dt As DataTable
    '        Dim api As ApiResult = Await PostJsonToApi_DT("UCFix/loadToday_2", jsonToSend)
    '        If api.Success Then
    '            dt = api.Table
    '        Else
    '            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
    '            Exit Sub
    '        End If
    '        'N'ပုံသေပိုင်ဝယ် (fixed assets)' isActiveDepItem
    '        With DgvRow
    '            .DataSource = Nothing
    '            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
    '                .AutoGenerateColumns = False
    '                .ColumnCount = 6
    '                .Columns(0).DataPropertyName = "bankName"
    '                .Columns(1).DataPropertyName = "OutAmt"
    '                .Columns(2).DataPropertyName = "OutAmt_b"
    '                .Columns(3).DataPropertyName = "AID"
    '                .Columns(4).DataPropertyName = "SY_AID_Fixed"
    '                '.Columns(5).DataPropertyName = "isOpening"
    '                Dim R As DataRow = dt.NewRow
    '                Dim r1 As Double = dt.Compute("SUM(OutAmt)", "")
    '                Dim r2 As Double = dt.Compute("SUM(OutAmt_b)", "")
    '                R("bankName") = "Total"
    '                R("OutAmt") = r1
    '                R("OutAmt_b") = r2
    '                dt.Rows.Add(R)
    '                .DataSource = dt
    '                If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
    '                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
    '            End If
    '        End With

    '    Catch ex As Exception
    '        Me.Cursor = Cursors.Arrow
    '        MsgBox("message: " & ex.Message)
    '    End Try
    'End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button1.Click
        DoAction()
    End Sub

    Private Sub DoAction()

        If cboCashBank.Text = "" Then
            MsgBox("invalid account!")
            Exit Sub
        End If

        Dim NetAmt As Double = ChangeNumber(txtNetAmt.Text)
        If NetAmt < 0 Then
            MsgBox("Invalid amount")
            Exit Sub
        End If

        If ChkIsConsign.Checked Then
            If OAID = 0 Then
                MsgBox("အရစ်ကျ ပစ္စည်းဖြစ်လျင် အမည် ရွေးချယ်ရမည်။")
                Exit Sub
            End If
        End If


        Dim abt As String = UnUsedRemove(cboAbout.Text)
        Dim rmk As String = UnUsedRemove(txtRemark.Text)
        Dim AbtTitle As String = UnUsedRemove(cboAboutTitle.Text)

        Dim PerMonth As Integer = ChangeNumber(txtFixedMonth.Text)
        If PerMonth <= 0 Then
            MsgBox("ငွေ Amount မှားနေသည်။")
            Exit Sub
        End If
        If PerMonth <= 0 Then
            MsgBox("သက်တမ်း မှားနေသည်။")
            Exit Sub
        End If
        'New
        Dim Dt_e As String = pikEDate.Value.ToString("yyyy-MM-dd")
        Dim orderListnew As New List(Of Dictionary(Of String, String))()
        Dim jsonObjectnew As New JObject()

        jsonObjectnew("txtCashAccount") = LoginCashAccount
        jsonObjectnew("cboCashBank") = cboCashBank.Text
        'jsonObjectnew("Amt") = Amt.ToString
        'jsonObjectnew("SY_AID") = FrmSaYanForFixed.SY_AID.ToString
        jsonObjectnew("TranAmt") = NetAmt.ToString
        jsonObjectnew("PerMonth") = PerMonth.ToString
        jsonObjectnew("Dt_e") = Dt_e.ToString
        jsonObjectnew("abt") = abt
        jsonObjectnew("rmk") = rmk
        jsonObjectnew("MeText") = Me.Text
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("LoginStore") = LoginStore
        jsonObjectnew("RegAcNo") = RegAcNo
        'jsonObjectnew("SY_Qry") = FrmSaYanForFixed.SY_Qry
        jsonObjectnew("isCondsign") = ChkIsConsign.Checked
        'jsonObjectnew("Amt") = ChangeNumber(txtAmount.Text).ToString 'FixNetAmount
        jsonObjectnew("AbtTitle") = AbtTitle
        jsonObjectnew("OAID") = (OAID).ToString
        Me.Cursor = Cursors.WaitCursor
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/Frmfixedast_DoAction", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then

                Dim Dr() As DataRow = ExpenseTitle_Table.Select("Abt = '" & abt & "'  and Type = 'OutFxAsst'")
                If Dr.Length = 0 Then
                    Dim R As DataRow = ExpenseTitle_Table.NewRow
                    R("Abt") = abt
                    R("Type") = "OutFxAsst"
                    ExpenseTitle_Table.Rows.InsertAt(R, 0)
                End If
                LoadAbt()

                cboCashBank.SelectedIndex = 0
                txtClrs()
                'loadToday()
            End If
            MsgBox(responseDictnew("message").ToString)
        End If
        Me.Cursor = Cursors.Arrow
    End Sub

    Private Sub txtClrs()
        txtNetAmt.Text = ""
        txtRemark.Text = ""
        txtFixedMonth.Text = "1"
        cboCashBank.SelectedIndex = 0
        ChkIsConsign.Checked = False
    End Sub
    Private Sub txtAmount_KeyDown(sender As Object, e As KeyEventArgs)
        Select Case e.KeyData
            Case Keys.Enter
                DoAction()
        End Select
    End Sub


    Private Sub btnStore_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        OAID = 0
        OName = ""
        FrmOtherUserList.type = "OutFxAsst"
        FrmOtherUserList.ShowDialog()
        txtOName.Text = OName
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub
End Class


