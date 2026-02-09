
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
        'txtAmtIn.Text = ""
        txtCashAccount.Text = LoginCashAccount
        ChkIsConsign.Checked = False
        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("LoginCashAccount") = LoginCashAccount
        jsonObject("LoginStore") = LoginStore
        Dim jsonToSend As String = jsonObject.ToString()
        Dim api As ApiResult = PostJsonToApi_DT("Shop/sp_getCashAccountCashBankAmount_2", jsonToSend)
        If api.Success Then
            CashAccount_Table = api.Table
        Else
            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
            'Exit Sub
        End If

        cboCashBank.DataSource = CashAccount_Table
        cboCashBank.DisplayMember = "Account"

        DgvDesign2(DgvRow)
        loadToday()

        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("Depreciation တွက်ချက်မှုရပ်တန့်မည်", Nothing, New EventHandler(AddressOf Dep_Stop))
        MenuStrip1.Items.Add("ဖျက်ရန်", Nothing, New EventHandler(AddressOf Dele))
        MenuStrip1.Hide()

        'LoadAbt()

        FrmSaYanForFixed.SY_AID = ""
        FrmSaYanForFixed.SY_Qry = ""

        OName = ""
        OAID = 0
        LoadAmount()
        Me.Cursor = Cursors.Arrow
    End Sub
    Private Sub Dep_Stop()
        MenuStrip1.Hide()
        Try
            Dim d2 As Integer = MessageBox.Show("Depreciation တွက်ချက်မှုရပ်တန့်မည်?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim aid As String = DgvRow.CurrentRow.Cells(3).Value.ToString
                If aid <> "" Then
                    Dim jsonObjectnew As New JObject()
                    jsonObjectnew("aid") = aid
                    jsonObjectnew("MeText") = Me.Text
                    jsonObjectnew("RegAcNo") = RegAcNo
                    jsonObjectnew("RegKey") = RegKey
                    Dim jsonToSendnew As String = jsonObjectnew.ToString()
                    Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("UCFix/StopDepreciation", jsonToSendnew)
                    If responseDictnew.ContainsKey("message") Then
                        If responseDictnew("std") = 0 Then
                            loadToday()
                        End If
                        MsgBox(responseDictnew("message").ToString)
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub Dele()
        MenuStrip1.Hide()
        Try
            Dim aid As String = DgvRow.CurrentRow.Cells(3).Value.ToString
            If aid <> "" Then
                Dim cash As Double = ChangeNumber(DgvRow.CurrentRow.Cells(1).Value.ToString)
                Dim bank As Double = ChangeNumber(DgvRow.CurrentRow.Cells(2).Value.ToString)
                'Dim op As Integer = ChangeNumber(DgvRow.CurrentRow.Cells(5).Value.ToString)
                'If op = 1 Then
                '    MsgBox("Opening fixed assets များကို ဖျက်မရပါ")
                '    Exit Sub
                'End If
                'If op = 1 And isAppInRealWorkflow = True Then
                '    MsgBox("Opening fixed assets များကို ဖျက်မရပါ")
                '    Exit Sub
                'End If
                Dim jsonObjectnew As New JObject()
                jsonObjectnew("aid") = aid
                jsonObjectnew("cash") = cash.ToString
                jsonObjectnew("bank") = bank.ToString
                jsonObjectnew("S_AID") = DgvRow.CurrentRow.Cells(4).Value.ToString
                jsonObjectnew("MeText") = Me.Text
                jsonObjectnew("RegAcNo") = RegAcNo
                jsonObjectnew("RegKey") = RegKey
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/Dele_FixedAssets", jsonToSendnew)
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
            Dim LDate = LoginDate.ToString("yyyy-MM-dd")
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("LoginDate") = LDate
            jsonObject("LoginCashAccount") = LoginCashAccount

            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("UCFix/loadToday_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            'N'ပုံသေပိုင်ဝယ် (fixed assets)' isActiveDepItem
            With DgvRow
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 6
                    .Columns(0).DataPropertyName = "bankName"
                    .Columns(1).DataPropertyName = "OutAmt"
                    .Columns(2).DataPropertyName = "OutAmt_b"
                    .Columns(3).DataPropertyName = "AID" 
                    .Columns(4).DataPropertyName = "SY_AID_Fixed"
                    '.Columns(5).DataPropertyName = "isOpening"
                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(OutAmt)", "")
                    Dim r2 As Double = dt.Compute("SUM(OutAmt_b)", "")
                    R("bankName") = "Total"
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
            txtOBalance.Text = Tp(getBalance)
        Else
            txtOBalance.Text = "0"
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
        Dim Amt As Double = ChangeNumber(txtOBalance.Text)
        If Amt <= 0 Then
            MsgBox("ငွေမလုံလောက်ပါ။")
            Exit Sub
        End If

        Dim NetAmt As Double = ChangeNumber(txtNetAmt.Text)
        If NetAmt < 0 Then
            MsgBox("Invalid amount")
            Exit Sub
        End If

        If Amt < NetAmt Then
            MsgBox("လက်ကျန်ငွေ မလုံလောက်ပါ။")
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

        jsonObjectnew("txtCashAccount") = txtCashAccount.Text
        jsonObjectnew("cboCashBank") = cboCashBank.Text
        'jsonObjectnew("Amt") = Amt.ToString
        jsonObjectnew("SY_AID") = FrmSaYanForFixed.SY_AID.ToString
        jsonObjectnew("TranAmt") = NetAmt.ToString
        jsonObjectnew("PerMonth") = PerMonth.ToString
        jsonObjectnew("Dt_e") = Dt_e.ToString
        jsonObjectnew("abt") = abt
        jsonObjectnew("rmk") = rmk
        jsonObjectnew("MeText") = Me.Text
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("LoginStore") = LoginStore
        jsonObjectnew("RegAcNo") = RegAcNo
        jsonObjectnew("SY_Qry") = FrmSaYanForFixed.SY_Qry
        jsonObjectnew("isCondsign") = ChkIsConsign.Checked
        jsonObjectnew("Amt") = ChangeNumber(txtAmount.Text).ToString 'FixNetAmount
        jsonObjectnew("NetAmt") = (NetAmt).ToString '(TranAmt - DpAmt).ToString
        jsonObjectnew("OAID") = (OAID).ToString
        Me.Cursor = Cursors.WaitCursor
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/Frmfixedast_DoAction", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                cboCashBank.SelectedIndex = 0
                txtClrs()
                loadToday()
            End If
            MsgBox(responseDictnew("message").ToString)
        End If
        Me.Cursor = Cursors.Arrow
    End Sub

    Private Sub txtClrs()
        txtNetAmt.Text = ""
        txtSaYanAmt.Text = ""
        txtRemark.Text = ""
        txtAmount.Text = ""
        'cboAbout.Text = ""
        txtOBalance.Text = ""
        txtFixedMonth.Text = "1"
        cboCashBank.SelectedIndex = 0
        ChkIsConsign.Checked = False
        'txtDPAmt.Text = ""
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

    Private Sub txtAmount_TextChanged(sender As Object, e As EventArgs) Handles txtAmount.TextChanged
        txtNetAmt.Text = ChangeNumber(txtAmount.Text) - ChangeNumber(txtSaYanAmt.Text)
    End Sub

    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        FrmSaYanForFixed.ShowDialog()
        txtSaYanAmt.Text = FrmSaYanForFixed.txtNetAmt.Text
        txtNetAmt.Text = ChangeNumber(txtAmount.Text) - ChangeNumber(txtSaYanAmt.Text)
    End Sub

    Private Sub btnStore_Click(sender As Object, e As EventArgs) Handles btnStore.Click
        OAID = 0
        OName = ""
        FrmOtherUserList.type = "OutFxAsst"
        FrmOtherUserList.ShowDialog()
        txtOName.Text = OName
        'If OAID > 0 Then
        '    CalculateB()
        'End If
    End Sub
    'Private Sub CalculateB()

    '    Dim Amt As Double = 0 'GetDataFromApi("http://" & ApiUrl & "/api/Cash/CalculateB/" & DbName & "/" & RegKey & "/" & OAID)
    '    Dim jsonObject As New JObject()
    '    jsonObject("RegKey") = RegKey
    '    jsonObject("OAID") = OAID.ToString
    '    Dim jsonToSend As String = jsonObject.ToString()
    '    Dim api As ApiResult = PostJsonToApi_DT("Cash/CalculateB_2", jsonToSend)
    '    If api.Success Then
    '        Amt = ChangeNumber(api.val_1)
    '    Else
    '        MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
    '        Exit Sub
    '    End If

    '    If Amt > 0 Then
    '        txtAmtIn.Text = Tp(Amt)
    '        Label9.Text = "စုစုပေါင်းရရန်ကျန်"
    '    Else
    '        txtAmtIn.Text = Tp((-1) * Amt)
    '        Label9.Text = "စုစုပေါင်းပေးရန်ကျန်"
    '    End If
    'End Sub

End Class


