
Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq

Public Class UC_YaShi_PayYanShi_Expense
        Public OAID As Integer

    Private Sub FrmPersonalDrawing_Load(sender As Object, e As EventArgs) Handles Me.Load

    End Sub
    Public Sub LoadIni()
        btnCustomer.BackColor = Color.FromArgb(26, 92, 107)
        btnCustomer.ForeColor = Color.White

        OAID = 0

        If FrmCashIn._activeCashInCode = "OthInYaYanShiIncome" Then
            cboCashBank.DataSource = If(LoginCashAccount = "Owner Account", CashAccount_Table, GetCashOnlyTable(True))
        Else
            cboCashBank.DataSource = If(LoginCashAccount = "Owner Account", CashAccount_Table, GetCashOnlyTable(False))
        End If
        cboCashBank.DisplayMember = "Account"
        cboCashBank.Text = "CASH"
        LoadCustCatg()
        LoadAbt()
    End Sub
    'Private Async Sub Plus()
    '        Try
    '            Dim LDate As String = LoginDate.ToString("yyyy-MM-dd")
    '            Dim jsonObject As New JObject()
    '            jsonObject("RegKey") = RegKey
    '            jsonObject("LoginDate") = LDate
    '            jsonObject("LoginCashAccount") = LoginCashAccount
    '            jsonObject("type") = GetDoType()
    '            Dim jsonToSend As String = jsonObject.ToString()
    '            Dim dt As DataTable
    '            Dim api As ApiResult = Await PostJsonToApi_DT("Cash/loadToday_forOtherIn", jsonToSend)
    '            If api.Success Then
    '                dt = api.Table
    '            Else
    '                MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
    '                Exit Sub
    '            End If
    '            With DgvRow
    '                .DataSource = Nothing
    '                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
    '                    .AutoGenerateColumns = False
    '                    .ColumnCount = 2
    '                    .Columns(0).DataPropertyName = "Name_"
    '                    .Columns(1).DataPropertyName = "InTotal"
    '                    Dim R As DataRow = dt.NewRow
    '                    Dim r1 As Double = dt.Compute("SUM(InTotal)", "")

    '                    R("Name_") = "Total"
    '                    R("InTotal") = r1
    '                    'R("InAmt_b") = r2
    '                    dt.Rows.Add(R)
    '                    .DataSource = dt
    '                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
    '                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
    '                End If
    '            End With

    '        Catch ex As Exception
    '            Me.Cursor = Cursors.Arrow
    '            MsgBox("message: " & ex.Message)
    '        End Try
    '    End Sub
    'Private Async Sub Minus()
    '    Try
    '        Dim LDate As String = LoginDate.ToString("yyyy-MM-dd")
    '        Dim jsonObject As New JObject()
    '        jsonObject("RegKey") = RegKey
    '        jsonObject("LoginDate") = LDate
    '        jsonObject("LoginCashAccount") = LoginCashAccount
    '        jsonObject("type") = GetDoType()
    '        Dim jsonToSend As String = jsonObject.ToString()
    '        Dim dt As DataTable
    '        Dim api As ApiResult = Await PostJsonToApi_DT("Cash/FrmOthOut_loadToday_2", jsonToSend)
    '        If api.Success Then
    '            dt = api.Table
    '        Else
    '            MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
    '            Exit Sub
    '        End If
    '        With DgvRow
    '            .DataSource = Nothing
    '            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
    '                .AutoGenerateColumns = False
    '                .ColumnCount = 2
    '                .Columns(0).DataPropertyName = "Name_"
    '                .Columns(1).DataPropertyName = "OutTotal"
    '                '.Columns(2).DataPropertyName = "OutAmt_b"
    '                '.Columns(3).DataPropertyName = "AID"
    '                Dim R As DataRow = dt.NewRow
    '                Dim r1 As Double = dt.Compute("SUM(OutTotal)", "")
    '                'Dim r2 As Double = dt.Compute("SUM(OutAmt_b)", "")
    '                R("Name_") = "Total"
    '                R("OutTotal") = r1
    '                'R("OutAmt_b") = r2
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

    Public Sub DoAction()
        If String.IsNullOrWhiteSpace(FrmCashIn._activeCashInCode) Then
            MessageBox.Show("ငွေအဝင်အမျိုးအစား အရင်ရွေးပါ။", "Cash In", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        If cboCashBank.Text = "" Then
            MsgBox("invalid account!")
            Exit Sub
        End If

        If OAID = 0 Then
            MsgBox("အမည် ရွေးချယ်ပါ။")
            Exit Sub
        End If
        Dim PaidAmt As Double = ChangeNumber(txtPaid.Text)

        If PaidAmt <= 0 Then
            MsgBox("Invalid amount")
            Exit Sub
        End If

        Dim abt As String = UnUsedRemove(cboAboutTitle.Text)
        Dim rmk As String = UnUsedRemove(txtRemark.Text)
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("txtCashAccount") = LoginCashAccount
        jsonObjectnew("cboCashBank") = cboCashBank.Text
        jsonObjectnew("PaidAmt") = PaidAmt.ToString
        jsonObjectnew("OAID") = OAID.ToString
        jsonObjectnew("abt") = abt
        jsonObjectnew("rmk") = rmk
        'jsonObjectnew("MeText") = Me.Text
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("LoginStore") = LoginStore
        jsonObjectnew("RegAcNo") = RegAcNo
        jsonObjectnew("LoginDate") = LoginDate
        jsonObjectnew("Type") = FrmCashIn._activeCashInCode ' GetDoType()
        Me.Cursor = Cursors.WaitCursor
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/FrmPayYanShiPaid", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                'Dim t As String = GetDoType()
                Dim Dr() As DataRow = ExpenseTitle_Table.Select("Abt = '" & abt & "'  and Type = '" & FrmCashIn._activeCashInCode & "'")
                If Dr.Length = 0 Then
                    Dim R As DataRow = ExpenseTitle_Table.NewRow
                    R("Abt") = abt
                    R("Type") = FrmCashIn._activeCashInCode
                    ExpenseTitle_Table.Rows.InsertAt(R, 0)
                End If
                LoadAbt()
                cboCashBank.SelectedIndex = 0
                txtClrs()
            End If
            MsgBox(responseDictnew("message").ToString)
        End If
        Me.Cursor = Cursors.Arrow
    End Sub

    Private Sub LoadAbt()
        Dim rows() As DataRow = ExpenseTitle_Table.Select("Type = '" & FrmCashIn._activeCashInCode & "'")
        Dim New_Dt As DataTable
            If rows.Length > 0 Then
                New_Dt = rows.CopyToDataTable()
                cboAboutTitle.DataSource = New_Dt
                cboAboutTitle.DisplayMember = "Abt"
            End If
        End Sub
    Private Sub txtClrs()
        OAID = 0
        txtSCName.Text = ""
        txtRemark.Text = ""
        txtPaid.Text = ""
        cboAboutTitle.Text = ""
        cboCashBank.SelectedIndex = 0
    End Sub
    Private Sub txtAmount_KeyDown(sender As Object, e As KeyEventArgs) Handles txtPaid.KeyDown
            Select Case e.KeyData
                Case Keys.Enter
                    DoAction()
            End Select
        End Sub

    Private Sub btnStore_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        FrmOtherUserList.type = FrmCashIn._activeCashInCode
        OAID = 0
        FrmOtherUserAdd.ShowDialog()
        LoadCustCatg()
    End Sub
    Private Sub LoadCustCatg()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select CName From TblOProfile Where Type = '" & FrmCashIn._activeCashInCode & "'", con_off)
        da.Fill(ds, "A")
        Dim R As DataRow = ds.Tables("A").NewRow
        R("CName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        Me.txtSCName.DataSource = ds.Tables("A")
        Me.txtSCName.DisplayMember = "CName"
    End Sub
    Private Sub txtSCName_TextChanged(sender As Object, e As EventArgs) Handles txtSCName.TextChanged
        If txtSCName.Text <> "" Then
            OAID = GetString_to_ID_off("Select AID From TblOProfile Where CName = '" & txtSCName.Text & "' and Type = '" & FrmCashIn._activeCashInCode & "'")
        Else
            OAID = 0
        End If
    End Sub
    'Private Function GetDoType() As String
    '    Dim rtn As String = ""
    '    Select Case Me.Text
    '        Case "ရရန်ရှိဝင်ငွေရ (Received Accrued Income)"
    '            rtn = "OthInYaYanShiIncome"
    '        Case "ပေးရန်ရှိအသုံးစရိတ်ပေး (Paid Accrued Expenses)"
    '            rtn = "OthOutPayYanShiExpense"
    '    End Select
    '    Return rtn
    'End Function
End Class

