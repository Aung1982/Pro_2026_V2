Imports System.Threading
Imports Newtonsoft.Json.Linq

Public Class UCCashAccount
    Public Shared U As UCCashAccount
    Public Shared Dgv_CA As DataGridView
    Public Shared DGVCBName As DataGridView
    Public Shared DGVCAName As DataGridView

    Dim AddCtrlStd As Boolean
    Public Shared CA_AID As Integer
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
            .DefaultCellStyle.SelectionBackColor = Color.WhiteSmoke ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
            .RowTemplate.Height = 38
        End With
    End Sub
    'Private Sub btnCounter_Click(sender As Object, e As EventArgs) Handles btnCounter.Click
    '    FrmCashAccount.ShowDialog()
    '    Try
    '        Me.Cursor = Cursors.WaitCursor
    '        Get_CA_Account()
    '        Get_CashAccount()
    '        Me.Cursor = Cursors.Arrow
    '    Catch ex As Exception
    '        Me.Cursor = Cursors.Arrow
    '    End Try
    'End Sub

    Private Sub UCCashAccount_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(DgvCA)

        DesignDGV(DGV_CAName)
        DesignDGV(DGV_CBName)

        DGVCAName = Me.DGV_CAName
        Dgv_CA = Me.DgvCA
        DGVCBName = Me.DGV_CBName
        Dgv_CA.Location = New Point(1, 98)
        Dgv_CA.Width = 1092
        Dgv_CA.Height = 511
    End Sub
    Public Sub LoadIni()
        CA_AID = 0
        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("ပြင်ရန်", Nothing, New EventHandler(AddressOf Edit_))
        MenuStrip1.Items.Add("ဖျက်ရန်", Nothing, New EventHandler(AddressOf Dele))
        MenuStrip1.Hide()

        MenuStrip2.Font = Ft11
        MenuStrip2.ForeColor = Color.White
        MenuStrip2.Items.Clear()
        MenuStrip2.Items.Add("ပြင်ရန်", Nothing, New EventHandler(AddressOf Edit_Acc))
        MenuStrip2.Items.Add("ဖျက်ရန်", Nothing, New EventHandler(AddressOf Dele_Acc))
        MenuStrip2.Hide()

        'DesignDGV(DGV_CAName)
        'DesignDGV(DGV_CBName)
        'LoadCashAcName()
        CA_AID = 0
        txtCA_Name.Text = ""
        'CboType.SelectedText = 1

        pnlCashAccount.Visible = False

        cboCashAccount.Visible = True
        cboCashBank.Visible = True
        pnlDate.Visible = True
        Button4.Visible = True
        Dgv_CA.Visible = True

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
    End Sub
    Private Sub UC_P2_VisibleChanged(sender As Object, e As EventArgs) Handles Me.VisibleChanged
        If Me.Visible = False AndAlso AddCtrlStd = True Then
            Try
                Me.Cursor = Cursors.WaitCursor
                Get_CA_Account()
                Get_CashAccount()
                Me.Cursor = Cursors.Arrow
            Catch ex As Exception
                Me.Cursor = Cursors.Arrow
            End Try
        End If
    End Sub
    Private Sub UC_P2_Leave(sender As Object, e As EventArgs) Handles Me.Leave
        If AddCtrlStd = True Then
            Try
                Me.Cursor = Cursors.WaitCursor
                Get_CA_Account()
                Get_CashAccount()
                Me.Cursor = Cursors.Arrow
            Catch ex As Exception
                Me.Cursor = Cursors.Arrow
            End Try
        End If
    End Sub


    Private Sub CboType_TextChanged(sender As Object, e As EventArgs) Handles CboType.TextChanged
        If CboType.Text = "Cash Account" Then
            pnlCashAccount.Visible = True

            cboCashAccount.Visible = False
            cboCashBank.Visible = False
            pnlDate.Visible = False
            Button4.Visible = False
            Dgv_CA.Visible = False
            LoadCashAcName()
        Else
            pnlCashAccount.Visible = False
            cboCashAccount.Visible = True
            cboCashBank.Visible = True
            pnlDate.Visible = True
            Button4.Visible = True
            Dgv_CA.Visible = True
        End If
        '        Cash Account
        'ငွေသွင်း/ ငွေထုတ် မှတ်တမ်း
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        FrmCashAccountName.AID.Text = ""
        FrmCashAccountName.ShowDialog()
    End Sub
    Private Sub MenuStrip1_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip1.MouseLeave
        MenuStrip1.Hide()
    End Sub
    Private Sub MenuStrip1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip1.Paint
        Form_Gradient(Me.MenuStrip1, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub DataGridView1_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles DGV_CAName.MouseClick
        Try
            If DGV_CAName.Rows.Count > 0 Then
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = DGV_CAName.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = DGV_CAName.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = DGV_CAName.HitTest(e.X, e.Y)
                    If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                        MenuStrip1.Location = New Point(e.X, e.Y + 10)
                        MenuStrip1.Show()
                    End If
                End If
            End If
        Catch ex As Exception
            MsgBox("Invalid Edit!")
        End Try
    End Sub
    Public Sub LoadCashAcName()
        'Dim Rnt As String = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,AID,Store,CashAccount,rKey  From TblCashAccount Where rKey = '" & RegKey & "'"
        'Dim da As SqlDataAdapter
        Dim dt As New DataTable
        'da = New SqlDataAdapter(Rnt, conn)
        'da.Fill(ds, "E")
        dt = Api_DtTable("http://" & ApiUrl & "/api/Cash/LoadCashAcName/" & DbName & "/" & RegKey)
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
    Private Sub Dele()
        MenuStrip1.Hide()
        Try
            Dim d2 As Integer = MessageBox.Show("You want to Delete?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim AID_ As Integer = DGV_CAName.CurrentRow.Cells(3).Value
                Dim CashAccount As String = DGV_CAName.CurrentRow.Cells(2).Value.ToString

                Dim orderListnew As New List(Of Dictionary(Of String, String))()
                Dim jsonObjectnew As New JObject()

                jsonObjectnew("AID_") = AID_.ToString
                jsonObjectnew("CashAccount") = CashAccount
                jsonObjectnew("RegKey") = RegKey

                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/Dele_CashAccount", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        DGV_CAName.Rows.Remove(DGV_CAName.CurrentRow)
                    End If
                    MsgBox(responseDictnew("message").ToString)
                End If

                '    Dim AID_ As Integer = DGV_CAName.CurrentRow.Cells(3).Value
                '    If AID_ > 0 Then 'ဒီ bank account မှာ balance 0 ဆိုရင် ဖျက်ခွင့်ရှိရမယ် အဲ့ဒါကိုပြင်ရင် 
                '        Dim Chk_AID As Integer = GetString_to_ID("Select Top(1) AID From TblBalance Where CashAccount = N'" & DGV_CAName.CurrentRow.Cells(2).Value.ToString & "' and rKey = '" & RegKey & "'")
                '        If Chk_AID > 0 Then
                '            MsgBox("Already Used, Can't Delete!")
                '            Exit Sub
                '        End If
                '        Dim Del As String = "Delete From TblCashAccount Where AID  = '" & AID_ & "' and rKey = '" & RegKey & "';"
                '        If CreateTBL(Del) = True Then
                '            DGV_CAName.Rows.Remove(DGV_CAName.CurrentRow)
                '            MsgBox("Delete Complete!")
                '        End If
                '    Else
                '        MsgBox("Invalid Delete!")
                '    End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub Edit_()
        MenuStrip1.Hide()
        Try
            Dim AID_ As Integer = DGV_CAName.CurrentRow.Cells(3).Value
            If AID_ > 0 Then
                With FrmCashAccountName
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
            Dim AID_ As Integer = DGV_CAName.CurrentRow.Cells(3).Value
            If AID_ > 0 Then
                Me.Cursor = Cursors.WaitCursor
                CA_AID = AID_
                txtCA_Name.Text = DGV_CAName.CurrentRow.Cells(2).Value.ToString
                LoadCashBank(AID_)
            End If
            Me.Cursor = Cursors.Arrow
        Catch ex As Exception
            CA_AID = 0
            txtCA_Name.Text = ""
            Me.Cursor = Cursors.Arrow
        End Try

    End Sub
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim x_ As Integer = CA_AID ' ChangeNumber(txtCA_AID.Text)
        If x_ > 0 Then
            With FrmAddAccount
                .txtCAName.Text = txtCA_Name.Text
                .ShowDialog()
            End With
        Else
            MsgBox("Select Cash Account!")
        End If
    End Sub
    Public Sub LoadCashBank(ByVal id As Integer)
        'TblCA_Account AID, CA_AID, Account, isBank, rKey
        '",CASE WHEN  (InAmt > 0 or OutAmt> 0) THEN N'CASH' ELSE bankName END as bankName"
        'Dim a_ As String = ",CASE WHEN isBank = 1 THEN N'BANK' ELSE N'CASH' END as CB"
        'Dim Rnt As String = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,CA_AID,Account,isBank,rKey" & a_ & "  From TblCA_Account Where rKey = '" &
        '    RegKey & "' and CA_AID = '" & id & "'"
        'Dim da As SqlDataAdapter
        'Dim ds As New DataSet
        'da = New SqlDataAdapter(Rnt, conn)
        'da.Fill(ds, "E")
        Dim dt As New DataTable
        dt = Api_DtTable("http://" & ApiUrl & "/api/Cash/LoadCashBank/" & DbName & "/" & RegKey & "/" & id)
        With DGVCBName
            .DataSource = Nothing
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                .AutoGenerateColumns = False
                .ColumnCount = 6
                .Columns(0).DataPropertyName = "Row"
                .Columns(1).DataPropertyName = "Account"
                .Columns(2).DataPropertyName = "CB"
                .Columns(3).DataPropertyName = "isBank"
                .Columns(4).DataPropertyName = "AID"
                .Columns(5).DataPropertyName = "CA_AID"
                .DataSource = dt
                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
            End If
        End With
    End Sub
    'New Account
    Private Sub Edit_Acc()
        MenuStrip2.Hide()
        Try
            Dim AID_ As Integer = DGV_CBName.CurrentRow.Cells(4).Value
            If AID_ > 0 Then
                With FrmAddAccount
                    .txtCAName.Text = txtCA_Name.Text
                    .txtOName.Text = DGV_CBName.CurrentRow.Cells(1).Value.ToString
                    .txtAccount.Text = DGV_CBName.CurrentRow.Cells(1).Value.ToString
                    Dim isB As Integer = DGV_CBName.CurrentRow.Cells(3).Value
                    If isB = 1 Then
                        .cboCashBank.SelectedIndex = 0
                    Else
                        .cboCashBank.SelectedIndex = 1
                    End If

                    CA_AID = DGV_CBName.CurrentRow.Cells(5).Value
                    .AID.Text = DGV_CBName.CurrentRow.Cells(4).Value
                    .ShowDialog()
                End With
            End If

        Catch ex As Exception

        End Try
    End Sub
    Private Sub Dele_Acc()
        MenuStrip2.Hide()
        Try
            Dim d2 As Integer = MessageBox.Show("You want to Delete?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim AID_ As Integer = DGV_CBName.CurrentRow.Cells(4).Value
                Dim BankName As String = DGV_CBName.CurrentRow.Cells(2).Value.ToString
                Dim orderListnew As New List(Of Dictionary(Of String, String))()
                Dim jsonObjectnew As New JObject()
                jsonObjectnew("AID_") = AID_.ToString
                jsonObjectnew("BankName") = BankName
                jsonObjectnew("RegKey") = RegKey
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/Dele_BankAccount", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        DGV_CBName.Rows.Remove(DGV_CBName.CurrentRow)
                    End If
                    MsgBox(responseDictnew("message").ToString)
                End If




                'If AID_ > 0 Then 'ဒီ bank account မှာ balance 0 ဆိုရင် ဖျက်ခွင့်ရှိရမယ် အဲ့ဒါကိုပြင်ရင် 
                '    Dim Chk_AID As Integer = GetString_to_ID("Select Top(1) AID From TblBalance Where bankName = N'" & DGV_CBName.CurrentRow.Cells(2).Value.ToString & "' and rKey = '" & RegKey & "'")
                '    If Chk_AID > 0 Then
                '        MsgBox("Already Used, Can't Delete!")
                '        Exit Sub
                '    End If
                '    Dim Del As String = "Delete From TblCA_Account Where AID  = '" & AID_ & "' and rKey = '" & RegKey & "';"
                '    If CreateTBL(Del) = True Then
                '        DGV_CBName.Rows.Remove(DGV_CBName.CurrentRow)
                '        MsgBox("Delete Complete!")
                '    End If
                'Else
                '    MsgBox("Invalid Delete!")
                'End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub MenuStrip2_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip2.MouseLeave
        MenuStrip2.Hide()
    End Sub
    Private Sub MenuStrip2_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip2.Paint
        Form_Gradient(Me.MenuStrip2, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub DGV_CBName_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles DGV_CBName.MouseClick
        Try
            If DGV_CBName.Rows.Count > 0 Then
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = DGV_CBName.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = DGV_CBName.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = DGV_CBName.HitTest(e.X, e.Y)
                    If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                        MenuStrip2.Location = New Point(e.X + DGV_CAName.Width + 10, e.Y + 10)
                        MenuStrip2.Show()
                    End If
                End If
            End If
        Catch ex As Exception
            MsgBox("Invalid Edit!")
        End Try
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        'If isAppInRealWorkflow = True Then
        '    MsgBox("လုပ်ငန်းလည်ပါနေပြီဖြစ်သဖြင့် စာရင်းဖွင့်ထည့်မရပါ")
        '    Exit Sub
        'Else
        '    Dim ARW As Integer = GetDataFromApi("http://" & ApiUrl & "/api/Splesh/ARW_Return/" & DbName & "/" & RegKey)
        '    If ARW = 0 Then isAppInRealWorkflow = True
        '    If isAppInRealWorkflow = False Then
        FrmAddCAccount.ShowDialog()
        '    End If
        'End If
    End Sub

    Private Sub cboCashAccount_TextChanged(sender As Object, e As EventArgs) Handles cboCashAccount.TextChanged
        If cboCashAccount.Text <> "" Then
            'CashAccount_Table = Api_DtTable("http://" & ApiUrl & "/api/Shop/sp_getCashAccountCashBankAmount/" & DbName & "/" & RegKey & "/" & LoginCashAccount.Replace("/", "^") & "/" & LoginStore.Replace("/", "^"))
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
        End If
    End Sub
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click

        If cboCashAccount.Text = "" Then
            MsgBox("Cash Account ရွေးပါ။")
            Exit Sub
        End If
        If cboCashBank.Text = "" Then
            MsgBox("Cash / Bank ရွေးပါ။")
            Exit Sub
        End If
        Me.Cursor = Cursors.WaitCursor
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

                Dim mth As Date = New Date(Today.Year, Today.Month, 1)
                edDate = mth.ToString("yyyy-MM-dd")
        End Select
        '        Select Case Top(200) AID, IDate, VNo, InAmt, OutAmt, InAmtC, OutAmtC, DisAmt, DisAmtC, SAID, CAID, Abt, Remark, CuryRate, rKey, Store, Type, sTime, bankName, CashAccount,
        '        DliAID, DMenAID, DliCashType, CrdSaleAmt, 
        '                         CrdPurchaseAmt, isCrdSale, isCrdPurchase, dueDay, InAmt_b, OutAmt_b, PrdMonth, LstDate, PerAmt, isSYFixedUsed, SY_AID_Fixed, OAID, Title, fixStDate, isOpening
        'From TblBalance sp_ReportCashAccountHistory
        'Dim in_ As String = "(InAmt_b - DisAmt) as inA,"
        'Dim out_ As String = "(OutAmt_b - DisAmt) as OutA,"
        Dim isC As Integer = 0
        If cboCashBank.Text = "CASH" Then
            isC = 1
            'in_ = "(InAmt - DisAmt) as inA,"
            'out_ = "(OutAmt - DisAmt) as outA,"
            If Std_Currency <> "" Then
                Dgv_CA.Columns(5).Visible = True
                Dgv_CA.Columns(6).Visible = True
            End If
        Else
            Dgv_CA.Columns(5).Visible = False
            Dgv_CA.Columns(6).Visible = False
        End If

        '        Dim qy As String = " Where rKey = '" & RegKey & "' and IDate Between '" & stDate & "' and '" & edDate & "' and CashAccount = N'" &
        '            cboCashAccount.Text & "' and bankName = N'" & cboCashBank.Text & "' Order By AID"

        '        Dim sq As String = "Select ROW_NUMBER() OVER (ORDER BY AID ASC) AS Row,CONVERT(VARCHAR(10),IDate, 103) AS IDate," & in_ & out_ &
        '"InAmtC,OutAmtC,IDate,VNo,Abt,Remark,sTime From TblBalance " & qy

        'New
        Try
            'Dim dt As DataTable = sp_ReportCashAccountHistory_dt(stDate, edDate, cboCashAccount.Text, cboCashBank.Text, isC)
            'Dim dt As DataTable = Api_DtTable("http://" & ApiUrl & "/api/Cash/sp_ReportCashAccountHistory_dt/" & DbName &
            '                                  "/" & stDate & "/" & edDate & "/" & cboCashAccount.Text.Replace("/", "^") & "/" & cboCashBank.Text.Replace("/", "^") & "/" & isC & "/" & RegKey)

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("sDt") = stDate
            jsonObject("eDt") = edDate
            jsonObject("CA") = cboCashAccount.Text
            jsonObject("BN") = cboCashBank.Text
            jsonObject("isCash") = isC
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Cash/sp_ReportCashAccountHistory_dt_2", jsonToSend)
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
                    .Columns(3).DataPropertyName = "inA"
                    .Columns(4).DataPropertyName = "outA"
                    .Columns(5).DataPropertyName = "InAmtC"
                    .Columns(6).DataPropertyName = "OutAmtC"
                    .Columns(7).DataPropertyName = "VNo"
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

                    Rpt_Print_Label = "Cash Account (ငွေသွင်း/ငွေထုတ် မှတ်တမ်း) " & stDate & " to " & edDate
                    Rpt_Print_Dgv = Dgv_CA
                End If
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try

        Me.Cursor = Cursors.Arrow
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
