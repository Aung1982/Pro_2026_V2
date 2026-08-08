Imports System.Security.Cryptography
Imports System.Threading
Imports Newtonsoft.Json.Linq

Public Class UCCashAccount
    Public Shared U As UCCashAccount
    Public Shared Dgv_CA As DataGridView
    Public Shared DGVCBName As DataGridView
    Public Shared DGVCAName As DataGridView
    Public Shared isProcessed As Boolean = False
    Dim AddCtrlStd As Boolean
    'Public Shared CA_AID As Integer
    Public Sub New()
        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
            'Throw New Exception("UCRegisterItem must be created on STA thread")
            Exit Sub
        End If
        InitializeComponent()
        U = Me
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

    Private Sub UCCashAccount_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(DgvCA)

        DesignDGV(DGV_CAName)
        DesignDGV(DGV_CBName)
        DesignDGV(DgvDetails)

        DGVCAName = Me.DGV_CAName
        Dgv_CA = Me.DgvCA
        DGVCBName = Me.DGV_CBName
        Dgv_CA.Location = New Point(1, 98)
        Dgv_CA.Width = 1092
        Dgv_CA.Height = 511
    End Sub
    Public Sub LoadIni()
        DgvDesignByDueDate()
        DgvDesignByDgvCA()

        isProcessed = False
        'txtCA_Name.Text = ""
        'CboType.SelectedText = 1
        pnlUpCA.Visible = True
        pnlCashAccount.Visible = False
        cboDate.SelectedIndex = 0
        cboCashAccount.Visible = False
        cboCashBank.Visible = False
        PictureBox4.Visible = False
        pnlDate.Visible = False
        Dgv_CA.Visible = False
        pnlCashAccount.Visible = True

        cboCashAccount.DataSource = Get_CashAccountDataTable("") 'cboStore.Text)
        cboCashAccount.DisplayMember = "CashAccount"

        If x_VrInPoint = True Then
            Dgv_CA.Columns(3).DefaultCellStyle.Format = "N2"
            Dgv_CA.Columns(4).DefaultCellStyle.Format = "N2"
            Dgv_CA.Columns(5).DefaultCellStyle.Format = "N2"
            Dgv_CA.Columns(6).DefaultCellStyle.Format = "N2"
        Else
            Dgv_CA.Columns(3).DefaultCellStyle.Format = "N0"
            Dgv_CA.Columns(4).DefaultCellStyle.Format = "N0"
            Dgv_CA.Columns(5).DefaultCellStyle.Format = "N0"
            Dgv_CA.Columns(6).DefaultCellStyle.Format = "N0"
        End If
        btnCA.BackColor = Color.FromArgb(125, 125, 125)
        btnCA.ForeColor = Color.White

        BtnRcd.BackColor = Color.White
        BtnRcd.ForeColor = Color.FromArgb(91, 91, 91)
        LoadCashAcName()
        LoadCashBank("Owner Account")

        Dim orgWdt As Integer = Me.Width - 1092
        If is_Opening Then
            PictureBox3.Visible = True
            lblOpening.Visible = True
            PnlOpening.Visible = True
            '333
            DGVCAName.Width = 475 + orgWdt
            DGVCBName.Location = New Point(478 + orgWdt, 0)

            lblInfo.Location = New Point(4 + orgWdt, 3)
            PictureBox1.Location = New Point(64 + orgWdt, 2)

            Label1.Location = New Point(225 + orgWdt, 3)
            PictureBox2.Location = New Point(274 + orgWdt, 2)
        Else
            lblInfo.Location = New Point(4 + PnlOpening.Width + orgWdt, 3)
            PictureBox1.Location = New Point(64 + PnlOpening.Width + orgWdt, 2)

            Label1.Location = New Point(225 + PnlOpening.Width + orgWdt, 3)
            PictureBox2.Location = New Point(274 + PnlOpening.Width + orgWdt, 2)

            DGVCAName.Width = 475 + PnlOpening.Width + orgWdt
            DGVCBName.Location = New Point(478 + PnlOpening.Width + orgWdt, 0)
            PictureBox3.Visible = False
            lblOpening.Visible = False
            PnlOpening.Visible = False
        End If
    End Sub
    Private Sub UC_P2_VisibleChanged(sender As Object, e As EventArgs) Handles Me.VisibleChanged
        If isProcessed Then
            Try
                isProcessed = False
                Me.Cursor = Cursors.WaitCursor
                Get_CA_Account()
                Get_CashAccount()

            Finally
                Me.Cursor = Cursors.Arrow
            End Try
        End If
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        FrmCashAccountName.AID.Text = ""
        FrmCashAccountName.cboStore.Enabled = True
        FrmCashAccountName.ShowDialog()
    End Sub
    Public Async Sub LoadCashAcName()
        Dim dt As New DataTable
        dt = Await Api_DtTable(HttpPrefix &  "/api/Cash/LoadCashAcName/" & DbName & "/" & RegKey)
        With DGVCAName
            .DataSource = Nothing
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                .AutoGenerateColumns = False
                .ColumnCount = 4
                .Columns(0).DataPropertyName = "Row"
                .Columns(1).DataPropertyName = "Store"
                .Columns(2).DataPropertyName = "CashAccount"
                .Columns(3).DataPropertyName = "AID"
                .Columns(3).Visible = False
                .DataSource = dt
                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
            End If
        End With
    End Sub
    'Private Sub Dele()
    '    MenuStrip1.Hide()
    '    Try
    '        Dim c_ As String = DGV_CAName.CurrentRow.Cells(2).Value.ToString
    '        If c_ = "Owner Account" Then
    '            MsgBox("Owner Account ကို ဖျက်မရပါ။")
    '            Exit Sub
    '        End If
    '        Dim d2 As Integer = MessageBox.Show("You want to Delete?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '        If d2 = 6 Then
    '            Dim AID_ As Integer = DGV_CAName.CurrentRow.Cells(3).Value
    '            Dim CashAccount As String = DGV_CAName.CurrentRow.Cells(2).Value.ToString

    '            Dim orderListnew As New List(Of Dictionary(Of String, String))()
    '            Dim jsonObjectnew As New JObject()

    '            jsonObjectnew("AID_") = AID_.ToString
    '            jsonObjectnew("CashAccount") = CashAccount
    '            jsonObjectnew("RegKey") = RegKey

    '            Dim jsonToSendnew As String = jsonObjectnew.ToString()
    '            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/Dele_CashAccount", jsonToSendnew)
    '            If responseDictnew.ContainsKey("message") Then
    '                If responseDictnew("std") = 0 Then
    '                    DGV_CAName.Rows.Remove(DGV_CAName.CurrentRow)
    '                End If
    '                MsgBox(responseDictnew("message").ToString)
    '            End If
    '        End If
    '    Catch ex As Exception

    '    End Try
    'End Sub
    Private Sub Edit_()
        Try
            Dim c_ As String = DGV_CAName.CurrentRow.Cells(2).Value.ToString
            If c_ = "Owner Account" Then
                MsgBox("Owner Account ကို ပြင်မရပါ။")
                Exit Sub
            End If
            Dim AID_ As Integer = DGV_CAName.CurrentRow.Cells(3).Value
            If AID_ > 0 Then
                With FrmCashAccountName
                    .cboStore.Enabled = False
                    .cboStore.Text = DGV_CAName.CurrentRow.Cells(1).Value.ToString
                    .txtOName.Text = DGV_CAName.CurrentRow.Cells(2).Value.ToString
                    .txtCashAcName.Text = DGV_CAName.CurrentRow.Cells(2).Value.ToString
                    .AID.Text = DGV_CAName.CurrentRow.Cells(3).Value
                    .ShowDialog()
                End With
            End If

        Catch ex As Exception

        End Try
    End Sub
    Private Sub DGV_CAName_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGV_CAName.CellDoubleClick
        Try
            Edit_()
            'Dim AID_ As Integer = DGV_CAName.CurrentRow.Cells(3).Value
            'If AID_ > 0 Then
            '    Me.Cursor = Cursors.WaitCursor
            '    CA_AID = AID_
            '    txtCA_Name.Text = DGV_CAName.CurrentRow.Cells(2).Value.ToString
            '    LoadCashBank(AID_)
            'End If
            Me.Cursor = Cursors.Arrow
        Catch ex As Exception
            'txtCA_Name.Text = ""
            Me.Cursor = Cursors.Arrow
        End Try

    End Sub
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        With FrmAddAccount
            .txtBankAccount.Text = ""
            .txtOName.Text = ""
            .AID.Text = ""
            .txtAmount.Text = ""
            .txtBlc_AID.Text = ""
            .ShowDialog()
        End With
    End Sub
    Public Async Sub LoadCashBank(ByVal ac As String)
        Dim dt As New DataTable
        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("ac") = ac
        'jsonObject("LoginStore") = LoginStore
        Dim jsonToSend As String = jsonObject.ToString()
        Me.Cursor = Cursors.WaitCursor
        Dim api As ApiResult = Await PostJsonToApi_DT("Cash/LoadCashBank_ByMainAccount", jsonToSend)
        Me.Cursor = Cursors.Arrow
        If api.Success Then
            dt = api.Table
        Else
            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
            Exit Sub
        End If
        'dt = Api_DtTable(HttpPrefix &  "/api/Cash/LoadCashBank_ByMainAccount/" & DbName & "/" & RegKey & "/" & ac)
        With DGVCBName
            .DataSource = Nothing
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                .AutoGenerateColumns = False
                .ColumnCount = 3
                .Columns(0).DataPropertyName = "Account"
                .Columns(1).DataPropertyName = "AID"
                .Columns(2).DataPropertyName = "CA_AID"
                .DataSource = dt
                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
            End If
        End With
    End Sub
    'New Account
    'Private Sub Edit_Acc()
    '    MenuStrip2.Hide()
    '    Try
    '        Dim AID_ As Integer = DGV_CBName.CurrentRow.Cells(4).Value
    '        If AID_ > 0 Then
    '            With FrmAddAccount
    '                '.txtCAName.Text = txtCA_Name.Text
    '                .txtOName.Text = DGV_CBName.CurrentRow.Cells(1).Value.ToString
    '                .txtAccount.Text = DGV_CBName.CurrentRow.Cells(1).Value.ToString
    '                .OldAccount = DGV_CBName.CurrentRow.Cells(1).Value.ToString
    '                CA_AID = DGV_CBName.CurrentRow.Cells(5).Value
    '                .AID.Text = DGV_CBName.CurrentRow.Cells(4).Value
    '                .ShowDialog()
    '            End With
    '        End If

    '    Catch ex As Exception

    '    End Try
    'End Sub
    'Private Sub Dele_Acc()
    '    MenuStrip2.Hide()
    '    Try
    '        Dim d2 As Integer = MessageBox.Show("You want to Delete?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '        If d2 = 6 Then
    '            Dim AID_ As Integer = DGV_CBName.CurrentRow.Cells(4).Value
    '            Dim BankName As String = DGV_CBName.CurrentRow.Cells(2).Value.ToString
    '            Dim orderListnew As New List(Of Dictionary(Of String, String))()
    '            Dim jsonObjectnew As New JObject()
    '            jsonObjectnew("AID_") = AID_.ToString
    '            jsonObjectnew("BankName") = BankName
    '            jsonObjectnew("RegKey") = RegKey
    '            Dim jsonToSendnew As String = jsonObjectnew.ToString()
    '            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/Dele_BankAccount", jsonToSendnew)
    '            If responseDictnew.ContainsKey("message") Then
    '                If responseDictnew("std") = 0 Then
    '                    DGV_CBName.Rows.Remove(DGV_CBName.CurrentRow)
    '                End If
    '                MsgBox(responseDictnew("message").ToString)
    '            End If
    '        End If
    '    Catch ex As Exception

    '    End Try
    'End Sub

    'Private Sub DGV_CBName_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles DGV_CBName.MouseClick
    '    Try
    '        If DGV_CBName.Rows.Count > 0 Then
    '            Dim hitTestInfo As DataGridView.HitTestInfo
    '            Dim RIndex As Integer = DGV_CBName.Rows.GetRowCount(DataGridViewElementStates.Displayed)
    '            Dim IndexRow As Integer
    '            If RIndex > 0 Then
    '                For i As Integer = 0 To RIndex - 1
    '                    IndexRow = DGV_CBName.CurrentRow.Index
    '                Next
    '            End If
    '            If (e.Button = Windows.Forms.MouseButtons.Right) Then
    '                hitTestInfo = DGV_CBName.HitTest(e.X, e.Y)
    '                If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
    '                    MenuStrip2.Location = New Point(e.X + DGV_CAName.Width + 10, e.Y + 10)
    '                    MenuStrip2.Show()
    '                End If
    '            End If
    '        End If
    '    Catch ex As Exception
    '        MsgBox("Invalid Edit!")
    '    End Try
    'End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles PictureBox3.Click
        'If isAppInRealWorkflow = True Then
        '    MsgBox("လုပ်ငန်းလည်ပါနေပြီဖြစ်သဖြင့် စာရင်းဖွင့်ထည့်မရပါ")
        '    Exit Sub
        'Else
        '    Dim ARW As Integer = GetDataFromApi(HttpPrefix &  "/api/Splesh/ARW_Return/" & DbName & "/" & RegKey)
        '    If ARW = 0 Then isAppInRealWorkflow = True
        '    If isAppInRealWorkflow = False Then
        Find_BankAmount()
        '    End If
        'End If
    End Sub

    Private Async Sub cboCashAccount_TextChanged(sender As Object, e As EventArgs) Handles cboCashAccount.TextChanged
        If cboCashAccount.Text <> "" Then
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("LoginCashAccount") = LoginCashAccount
            jsonObject("LoginStore") = LoginStore
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = Await PostJsonToApi_DT("Shop/sp_getCashAccountCashBankAmount_2", jsonToSend)
            If api.Success Then
                CashAccount_Table = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                'Exit Sub
            End If
            cboCashBank.DataSource = CashAccount_Table
            cboCashBank.DisplayMember = "Account"
        End If
    End Sub
    Private Async Sub Button4_Click(sender As Object, e As EventArgs) Handles PictureBox4.Click

        If cboCashAccount.Text = "" Then
            MsgBox("Cash Account ရွေးပါ။")
            Exit Sub
        End If
        If cboCashBank.Text = "" Then
            MsgBox("Cash / Bank ရွေးပါ။")
            Exit Sub
        End If
        Dim stDate As String = "All" ' New Date(Today.Year, Today.Month, 1)   ' လ current ရဲ့ 1ရက်
        Dim edDate As String = "All" 'Today.ToString("yyyy-MM-dd")         ' လက်ရှိ Date အပြည့်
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

                'Dim mth As Date = New Date(Today.Year, Today.Month, 1)
                edDate = Today.Date.ToString("yyyy-MM-dd")
        End Select
        Dim isC As Integer = 0
        If cboCashBank.Text = "CASH" Then
            isC = 1
            'If Std_Currency <> "" Then
            '    Dgv_CA.Columns(5).Visible = True
            '    Dgv_CA.Columns(6).Visible = True
            'End If
            'Else
            '    Dgv_CA.Columns(5).Visible = False
            '    Dgv_CA.Columns(6).Visible = False
        End If
        Dgv_CA.Columns(7).Visible = False
        Dgv_CA.Columns(6).Visible = False
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("sDt") = stDate
            jsonObject("eDt") = edDate
            jsonObject("CA") = cboCashAccount.Text
            jsonObject("BN") = cboCashBank.Text
            jsonObject("isCash") = isC
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("Cash/sp_ReportCashAccountHistory_dt_2", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            With Dgv_CA
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 10
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "sTime"
                    .Columns(3).DataPropertyName = "VNo"
                    .Columns(4).DataPropertyName = "inA"
                    .Columns(5).DataPropertyName = "outA"
                    .Columns(6).DataPropertyName = "InAmtC"
                    .Columns(7).DataPropertyName = "OutAmtC"
                    .Columns(8).DataPropertyName = "Abt"
                    .Columns(9).DataPropertyName = "Remark"
                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(inA)", "")
                    Dim r2 As Double = dt.Compute("SUM(outA)", "")
                    Dim r3 As Double = dt.Compute("SUM(InAmtC)", "")
                    Dim r4 As Double = dt.Compute("SUM(OutAmtC)", "")
                    R("sTime") = "Total"
                    R("inA") = r1
                    R("outA") = r2
                    R("InAmtC") = r3
                    R("OutAmtC") = r4

                    dt.Rows.Add(R)
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b

                    Dgv_CA.Columns(5).Visible = True
                    'Dgv_CA.Columns(6).Visible = False

                    Rpt_Print_Label = "Cash Account (ငွေသွင်း/ငွေထုတ် မှတ်တမ်း) " & stDate & " to " & edDate
                    Rpt_Print_Dgv = Dgv_CA
                End If
            End With
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("Error: " & ex.Message)
        End Try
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

    Private Sub btnCA_Click(sender As Object, e As EventArgs) Handles btnCA.Click
        btnCA.BackColor = Color.FromArgb(125, 125, 125)
        btnCA.ForeColor = Color.White

        BtnRcd.BackColor = Color.White
        BtnRcd.ForeColor = Color.FromArgb(91, 91, 91)

        pnlCashAccount.Visible = True

        cboCashAccount.Visible = False
        cboCashBank.Visible = False
        PictureBox4.Visible = False
        pnlDate.Visible = False
        Dgv_CA.Visible = False
        pnlUpCA.Visible = True
        LoadCashAcName()

    End Sub

    Private Sub BtnRcd_Click(sender As Object, e As EventArgs) Handles BtnRcd.Click
        btnCA.BackColor = Color.White
        btnCA.ForeColor = Color.FromArgb(91, 91, 91)

        BtnRcd.BackColor = Color.FromArgb(125, 125, 125)
        BtnRcd.ForeColor = Color.White

        pnlCashAccount.Visible = False
        cboCashAccount.Visible = True
        cboCashBank.Visible = True
        PictureBox4.Visible = True
        pnlDate.Visible = True
        Dgv_CA.Visible = True
        pnlUpCA.Visible = False
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        cboDate.SelectedIndex = 0
    End Sub

    Private Sub Edit_Acc()
        Try
            Dim AID_ As Integer = DGV_CBName.CurrentRow.Cells(1).Value
            If AID_ > 0 Then
                With FrmAddAccount
                    '.txtCAName.Text = txtCA_Name.Text
                    .txtOName.Text = DGV_CBName.CurrentRow.Cells(0).Value.ToString
                    .txtBankAccount.Text = DGV_CBName.CurrentRow.Cells(0).Value.ToString
                    .OldAccount = DGV_CBName.CurrentRow.Cells(0).Value.ToString
                    'CA_AID = DGV_CBName.CurrentRow.Cells(2).Value
                    .AID.Text = DGV_CBName.CurrentRow.Cells(1).Value
                    .ShowDialog()
                End With
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub DGV_CBName_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGV_CBName.CellDoubleClick
        Edit_Acc()
    End Sub
    Private Async Sub Find_BankAmount()
        Try
            DgvDetails.Rows.Clear()
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("Cash/CashBankOpeningList", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            'CashName,Opening,AID,BalanceAID,CA_AID,Account,isBank,rKey
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                For j As Integer = 0 To dt.Rows().Count - 1
                    With DgvDetails
                        .Rows.Add()
                        .Rows(j).Cells(0).Value = j + 1
                        If dt.Rows(j).Item("isBank") = 0 Then
                            .Rows(j).Cells(1).Value = dt.Rows(j).Item("CashName")
                        Else
                            .Rows(j).Cells(1).Value = dt.Rows(j).Item("Account")
                        End If
                        .Rows(j).Cells(2).Value = dt.Rows(j).Item("Opening")
                        .Rows(j).Cells(3).Value = "" 'dt.Rows(j).Item("AID")
                        .Rows(j).Cells(4).Value = dt.Rows(j).Item("BalanceAID")
                        .Rows(j).Cells(5).Value = "" ' dt.Rows(j).Item("CA_AID")
                        .Rows(j).Cells(6).Value = dt.Rows(j).Item("isBank")
                        .Rows(j).Cells(7).Value = dt.Rows(j).Item("CashAccount")
                        .Rows(j).Height = 38
                        .Rows(j).Cells(0).ReadOnly = True
                        .Rows(j).Cells(1).ReadOnly = True
                        .Rows(j).Cells(2).ReadOnly = False
                        'If dt.Rows(j).Item("IDate").ToString <> "" Then
                        '    Dim gDate As String = dt.Rows(j).Item("IDate").ToString
                        '    Dim dateFormat As String = "yyyy-MM-dd" '"dd/MM/yyyy"
                        '    Dim convertedDate As DateTime = DateTime.ParseExact(gDate, dateFormat, System.Globalization.CultureInfo.InvariantCulture)
                        '    If convertedDate <> LoginDate Then
                        '        .Rows(j).Cells(1).ReadOnly = True
                        '    Else
                        '        .Rows(j).Cells(1).ReadOnly = False
                        '    End If
                        'Else
                        '    .Rows(j).Cells(1).ReadOnly = False
                        'End If
                    End With
                Next
            Else
                DgvDetails.Rows.Clear()
            End If
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("Error : " & ex.Message)
        End Try
    End Sub

    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles PictureBox5.Click
        SaveUpdate()
    End Sub
    Private Sub SaveUpdate()
        Try
            Dim orderListnew As New List(Of Dictionary(Of String, String))()
            If DgvDetails.Rows.Count > 0 Then
                For i As Integer = 0 To DgvDetails.Rows.Count - 1
                    'CashName,Opening,BalanceAID,AID,CA_AID,Account,isBank,rKey
                    Dim bAmt As Double = ChangeNumber(DgvDetails.Rows(i).Cells(2).Value.ToString)
                    'If bAmt > 0 Then
                    Dim map As New Dictionary(Of String, String)()
                        map("CashName") = DgvDetails.Rows(i).Cells(1).Value.ToString
                        map("Opening") = bAmt.ToString
                        'map("AID") = DgvDetails.Rows(i).Cells(3).Value.ToString
                        map("BalanceAID") = DgvDetails.Rows(i).Cells(4).Value.ToString
                        map("CA_AID") = DgvDetails.Rows(i).Cells(5).Value.ToString
                        map("isBank") = DgvDetails.Rows(i).Cells(6).Value.ToString
                        map("CashAccount") = DgvDetails.Rows(i).Cells(7).Value.ToString
                        orderListnew.Add(map)
                    'End If
                Next
            End If
            Dim jsonObjectnew As New JObject()
            jsonObjectnew("LoginStore") = LoginStore
            jsonObjectnew("RegKey") = RegKey
            jsonObjectnew("address") = JArray.FromObject(orderListnew)
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Me.Cursor = Cursors.WaitCursor
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/SaveandUpdateCashBankOpening", jsonToSendnew)
            Me.Cursor = Cursors.Arrow
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    DgvDetails.Rows.Clear()
                End If
                MsgBox(responseDictnew("message").ToString)
            End If
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("Error : " & ex.Message)
        End Try
    End Sub

    Private Sub DgvPrice_EditingControlShowing(sender As Object, e As DataGridViewEditingControlShowingEventArgs) Handles DgvDetails.EditingControlShowing
        Dim tb As TextBox = TryCast(e.Control, TextBox)
        If tb Is Nothing Then Exit Sub
        ' duplicate handler မဖြစ်အောင်
        RemoveHandler tb.TextChanged, AddressOf PriceTextChanged
        AddHandler tb.TextChanged, AddressOf PriceTextChanged

        'RemoveHandler tb.KeyDown, AddressOf Editing_KeyDown
        'AddHandler tb.KeyDown, AddressOf Editing_KeyDown
    End Sub

    Private Sub PriceTextChanged(sender As Object, e As EventArgs)
        If Not DgvDetails.IsCurrentCellInEditMode Then Exit Sub
        Dim tb As TextBox = CType(sender, TextBox)
        Dim rowIndex As Integer = DgvDetails.CurrentCell.RowIndex
        Dim colIndex As Integer = DgvDetails.CurrentCell.ColumnIndex
        Dim val As Decimal = 0
        Decimal.TryParse(tb.Text, val)
        DgvDetails.Rows(rowIndex).Cells(colIndex).Value = val
    End Sub
    Private Sub DgvPrice_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles DgvDetails.CellEndEdit
        Dim cell = DgvDetails.Rows(e.RowIndex).Cells(e.ColumnIndex)
        If cell.Value Is Nothing OrElse cell.Value.ToString.Trim = "" Then
            cell.Value = 0
        End If
    End Sub

    Private Sub DgvDesignByDueDate()
        DGV_CAName.Columns.Clear()
        DGV_CAName.AutoGenerateColumns = False
        DGV_CAName.Columns.Add("Row", "စဉ်")
        DGV_CAName.Columns.Add("Store", "ဆိုင်/ဆိုင်ခွဲ")
        DGV_CAName.Columns.Add("CashAccount", "Cash Account")
        DGV_CAName.Columns.Add("AID", "AID")

        With DGV_CAName.Columns
            .Item("Row").FillWeight = 10
            .Item("Store").FillWeight = 40
            .Item("CashAccount").FillWeight = 40
        End With

        DGV_CAName.Columns.Item("AID").Visible = False

        DGV_CAName.Columns("Row").AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        DGV_CAName.Columns("Row").Width = 40

        DGV_CAName.Columns("Row").DisplayIndex = 0
        DGV_CAName.Columns("Store").DisplayIndex = 1
        DGV_CAName.Columns("CashAccount").DisplayIndex = 2
        DGV_CAName.Columns("AID").DisplayIndex = 3

        DGV_CAName.DefaultCellStyle.Padding = New Padding(0)
        DGV_CAName.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        DGV_CAName.DefaultCellStyle.WrapMode = DataGridViewTriState.True
        DGV_CAName.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
    End Sub
    Private Sub DgvDesignByDgvCA()
        DgvCA.Columns.Clear()
        DgvCA.AutoGenerateColumns = False
        DgvCA.Columns.Add("Row", "စဉ်")
        DgvCA.Columns.Add("IDate", "ရက်စွဲ")
        DgvCA.Columns.Add("sTime", "အချိန်")
        DgvCA.Columns.Add("VNo", "ခေါင်းစဉ်")
        DgvCA.Columns.Add("inA", "ဝင်ငွေ")
        DgvCA.Columns.Add("outA", "ထွက်ငွေ")
        DgvCA.Columns.Add("InAmtC", "ဝင်ငွေ (c)")
        DgvCA.Columns.Add("OutAmtC", "ထွက်ငွေ (c)")
        DgvCA.Columns.Add("Abt", "အကြောင်းအရာ")
        DgvCA.Columns.Add("Remark", "မှတ်ချက်")

        With DgvCA.Columns
            .Item("Row").FillWeight = 5
            .Item("IDate").FillWeight = 10
            .Item("sTime").FillWeight = 11
            .Item("VNo").FillWeight = 16
            .Item("inA").FillWeight = 10
            .Item("outA").FillWeight = 10
            '.Item("InAmtC").FillWeight = 40
            '.Item("OutAmtC").FillWeight = 40
            .Item("Abt").FillWeight = 19
            .Item("Remark").FillWeight = 19
        End With

        DgvCA.Columns.Item("InAmtC").Visible = False
        DgvCA.Columns.Item("OutAmtC").Visible = False

        DgvCA.Columns("Row").AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        DgvCA.Columns("Row").Width = 40

        DgvCA.Columns("Row").DisplayIndex = 0
        DgvCA.Columns("IDate").DisplayIndex = 1
        DgvCA.Columns("sTime").DisplayIndex = 2
        DgvCA.Columns("VNo").DisplayIndex = 3
        DgvCA.Columns("inA").DisplayIndex = 4
        DgvCA.Columns("outA").DisplayIndex = 5
        DgvCA.Columns("Abt").DisplayIndex = 6
        DgvCA.Columns("Remark").DisplayIndex = 7

        DgvCA.Columns("inA").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")
        DgvCA.Columns("outA").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")

        DgvCA.Columns("inA").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        DgvCA.Columns("outA").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

        DgvCA.DefaultCellStyle.Padding = New Padding(0)
        DgvCA.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        DgvCA.DefaultCellStyle.WrapMode = DataGridViewTriState.True
        DgvCA.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
    End Sub
End Class
