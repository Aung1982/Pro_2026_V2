
Imports Newtonsoft.Json.Linq

Public Class FrmPayYanShiPaid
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
        txtAmount.Text = ""

        txtCashAccount.Text = LoginCashAccount
        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("LoginCashAccount") = LoginCashAccount
        jsonObject("LoginStore") = LoginStore
        Dim jsonToSend As String = jsonObject.ToString()
        Dim api As ApiResult = PostJsonToApi_DT("Shop/sp_getCashAccountCashBankAmount_2", jsonToSend)
        If api.Success Then
            CashAccount_Table = api.Table
        Else
            MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
            'Exit Sub
        End If

        cboCashBank.DataSource = CashAccount_Table
        cboCashBank.DisplayMember = "Account"

        DgvDesign2(DgvRow)
        loadToday()

        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("ပြင်ရန်", Nothing, New EventHandler(AddressOf Edit))
        MenuStrip1.Items.Add("ဖျက်ရန်", Nothing, New EventHandler(AddressOf Dele))
        MenuStrip1.Hide()

        LoadAbt()
        If x_VrInPoint = True Then
            DgvRow.Columns(1).DefaultCellStyle.Format = "N2"
            DgvRow.Columns(2).DefaultCellStyle.Format = "N2"
        Else
            DgvRow.Columns(1).DefaultCellStyle.Format = "N0"
            DgvRow.Columns(2).DefaultCellStyle.Format = "N0"
        End If

        LoadAmount()
        Me.Cursor = Cursors.Arrow
    End Sub
    Private Sub Dele()
        MenuStrip1.Hide()
        Try
            Dim aid As String = DgvRow.CurrentRow.Cells(3).Value.ToString
            If aid <> "" Then
                Dim cash As Double = ChangeNumber(DgvRow.CurrentRow.Cells(1).Value.ToString)
                Dim bank As Double = ChangeNumber(DgvRow.CurrentRow.Cells(2).Value.ToString)
                Dim jsonObjectnew As New JObject()
                jsonObjectnew("aid") = aid
                jsonObjectnew("cash") = cash.ToString
                jsonObjectnew("bank") = bank.ToString
                jsonObjectnew("MeText") = Me.Text
                jsonObjectnew("RegAcNo") = RegAcNo
                jsonObjectnew("RegKey") = RegKey

                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/Dele_CustomerIn", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        DgvRow.Rows.Remove(DgvRow.CurrentRow)
                        loadToday()
                    End If
                    MsgBox(responseDictnew("message").ToString)
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub Edit()
        MenuStrip1.Hide()
        Try
            Dim aid As String = DgvRow.CurrentRow.Cells(3).Value.ToString
            Dim cash As Double = ChangeNumber(DgvRow.CurrentRow.Cells(1).Value.ToString)
            Dim bank As Double = ChangeNumber(DgvRow.CurrentRow.Cells(2).Value.ToString)
            If aid <> "" Then
                With FrmEditInCashAccount
                    If bank > 0 Then
                        .txtAmt.Text = Tp(bank)
                    Else
                        .txtAmt.Text = Tp(cash)
                    End If
                    .ShowDialog()
                    Dim eAmt As Double = ChangeNumber(.txtAmt.Text)
                    Dim jsonObjectnew As New JObject()
                    jsonObjectnew("aid") = aid
                    jsonObjectnew("cash") = cash.ToString
                    jsonObjectnew("bank") = bank.ToString
                    jsonObjectnew("eAmt") = eAmt.ToString
                    jsonObjectnew("MeText") = Me.Text
                    jsonObjectnew("RegAcNo") = RegAcNo
                    jsonObjectnew("RegKey") = RegKey
                    Dim jsonToSendnew As String = jsonObjectnew.ToString()
                    Dim act As String = "Edit_CustomerOut"
                    If Me.Text = "ရရန်ရှိဝင်ငွေ (ရ)" Then
                        act = "Edit_CustomerIn"
                    End If
                    Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/" & act, jsonToSendnew)
                    If responseDictnew.ContainsKey("message") Then
                        If responseDictnew("std") = 0 Then
                            loadToday()
                            txtClrs()
                            cboCashBank.SelectedText = 0
                        End If
                        MsgBox(responseDictnew("message").ToString)
                    End If
                End With
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub loadToday()
        Try
            If Me.Text = "ရရန်ရှိဝင်ငွေ (ရ)" Then
                Plus()
            Else
                Minus()
            End If
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("message: " & ex.Message)
        End Try
    End Sub
    Private Sub Plus()
        Try
            Dim LDate As String = LoginDate.ToString("yyyy-MM-dd")
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("LoginDate") = LDate
            jsonObject("LoginCashAccount") = LoginCashAccount
            jsonObject("type") = GetDoType()
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Cash/loadToday_forOtherIn", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            With DgvRow
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 4
                    .Columns(0).DataPropertyName = "Name_"
                    .Columns(1).DataPropertyName = "InAmt"
                    .Columns(2).DataPropertyName = "OutAmt_b"
                    .Columns(3).DataPropertyName = "AID"
                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(InAmt)", "")
                    Dim r2 As Double = dt.Compute("SUM(InAmt_b)", "")
                    R("Name_") = "Total"
                    R("InAmt") = r1
                    R("InAmt_b") = r2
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
    Private Sub Minus()
        Try
            Dim LDate As String = LoginDate.ToString("yyyy-MM-dd")
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("LoginDate") = LDate
            jsonObject("LoginCashAccount") = LoginCashAccount
            jsonObject("type") = GetDoType()
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Cash/FrmOthOut_loadToday_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            With DgvRow
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 4
                    .Columns(0).DataPropertyName = "Name_"
                    .Columns(1).DataPropertyName = "OutAmt"
                    .Columns(2).DataPropertyName = "OutAmt_b"
                    .Columns(3).DataPropertyName = "AID"
                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(OutAmt)", "")
                    Dim r2 As Double = dt.Compute("SUM(OutAmt_b)", "")
                    R("Name_") = "Total"
                    R("OutAmt") = r1
                    R("OutAmt_b") = r2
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
    Private Sub cboOAccount_DropDownClosed(sender As Object, e As EventArgs) Handles cboCashBank.DropDownClosed
        LoadAmount()
    End Sub
    Private Sub LoadAmount()
        If cboCashBank.Text <> "" Then
            Dim getBalance As Double = (From r In CashAccount_Table.AsEnumerable()
                                        Where r.Field(Of String)("Account") = cboCashBank.Text
                                        Select r.Field(Of Double)("Amt")).FirstOrDefault()
            txtBalance.Text = Tp(getBalance)
        Else
            txtBalance.Text = "0"
        End If
    End Sub
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        DoAction()
    End Sub
    Private Sub DoAction()
        If txtCashAccount.Text = "" Then
            MsgBox("invalid your cash account!")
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

        Dim Balance As Double = ChangeNumber(txtBalance.Text)
        Dim PaidAmt As Double = ChangeNumber(txtPaid.Text)
        Dim Amount As Double = ChangeNumber(txtAmount.Text)

        If PaidAmt <= 0 Then
            MsgBox("Invalid amount")
            Exit Sub
        End If
        If Balance <= 0 Then
            MsgBox("လက်ကျန်ငွေ မလုံလောက်ပါ။")
            Exit Sub
        End If

        If PaidAmt > Balance Then
            MsgBox("ပေးရန်ရှိအသုံးစရိတ်ပေါင်းထက် ပေးငွေက များနေပါသည်။")
            Exit Sub
        End If

        Dim abt As String = UnUsedRemove(cboAboutTitle.Text)
        Dim rmk As String = UnUsedRemove(txtRemark.Text)
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("txtCashAccount") = txtCashAccount.Text
        jsonObjectnew("cboCashBank") = cboCashBank.Text
        jsonObjectnew("PaidAmt") = PaidAmt.ToString
        jsonObjectnew("OAID") = OAID.ToString
        jsonObjectnew("abt") = abt
        jsonObjectnew("rmk") = rmk
        jsonObjectnew("MeText") = Me.Text
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("LoginStore") = LoginStore
        jsonObjectnew("RegAcNo") = RegAcNo
        jsonObjectnew("LoginDate") = LoginDate
        jsonObjectnew("Type") = GetDoType()
        Me.Cursor = Cursors.WaitCursor
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/FrmPayYanShiPaid", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                Dim t As String = GetDoType()
                Dim Dr() As DataRow = ExpenseTitle_Table.Select("Abt = '" & abt & "'  and Type = '" & t & "'")
                If Dr.Length = 0 Then
                    Dim R As DataRow = ExpenseTitle_Table.NewRow
                    R("Abt") = abt
                    R("Type") = t
                    ExpenseTitle_Table.Rows.InsertAt(R, 0)
                End If
                LoadAbt()
                OAID = 0
                OName = ""
                cboCashBank.SelectedIndex = 0
                txtClrs()
                loadToday()
            End If
            MsgBox(responseDictnew("message").ToString)
        End If
        Me.Cursor = Cursors.Arrow
    End Sub
    Private Function GetDoType() As String
        Dim rtn As String = ""
        Select Case Me.Text
            Case "ရရန်ရှိဝင်ငွေ (ရ)"
                rtn = "OthInYaYanShiIncome"
            Case "ပေးရန်ရှိအသုံးစရိတ်ပေး"
                rtn = "OthOutPayYanShiExpense"
        End Select
        Return rtn
    End Function
    Private Sub LoadAbt()
        Dim rows() As DataRow = ExpenseTitle_Table.Select("Type = '" & GetDoType() & "'")
        Dim New_Dt As DataTable
        If rows.Length > 0 Then
            New_Dt = rows.CopyToDataTable()
            cboAboutTitle.DataSource = New_Dt
            cboAboutTitle.DisplayMember = "Abt"
        End If
    End Sub
    Private Sub txtClrs()
        txtOName.Text = ""
        txtAmount.Text = ""
        txtRemark.Text = ""
        txtPaid.Text = ""
        cboAboutTitle.Text = ""
        txtBalance.Text = ""
        cboCashBank.SelectedIndex = 0
    End Sub
    Private Sub txtAmount_KeyDown(sender As Object, e As KeyEventArgs) Handles txtPaid.KeyDown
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
                        MenuStrip1.Location = New Point(e.X, e.Y + 250)
                        MenuStrip1.Show()
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnStore_Click(sender As Object, e As EventArgs) Handles btnStore.Click
        OAID = 0
        OName = ""
        FrmOtherUserList.type = GetDoType()
        FrmOtherUserList.ShowDialog()
        txtOName.Text = OName
        If OAID > 0 Then
            CalculateB()
        End If
    End Sub
    Private Sub CalculateB()
        Dim rtn As String = "Calculate_B_PayYanShi"
        Label6.Text = "ပေးရန်ရှိအသုံးစရိတ်ပေါင်း"
        If Me.Text = "ရရန်ရှိဝင်ငွေ (ရ)" Then
            rtn = "Calculate_B_YaYanShi"
            Label6.Text = "ရရန်ရှိဝင်ငွေပေါင်း"
        End If

        Dim Amt As Double = 0
        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("OAID") = OAID.ToString
        Dim jsonToSend As String = jsonObject.ToString()
        Dim api As ApiResult = PostJsonToApi_DT("Cash/" & rtn, jsonToSend)
        If api.Success Then
            Amt = ChangeNumber(api.val_1)
        Else
            MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
            Exit Sub
        End If
        txtAmount.Text = Tp(Amt)
        'If Amt > 0 Then

        '    Label6.Text = "စုစုပေါင်းရရန်ကျန်"
        'Else
        '    txtAmtIn.Text = Tp((-1) * Amt)
        '    Label6.Text = "စုစုပေါင်းပေးရန်ကျန်"
        'End If
    End Sub
End Class

