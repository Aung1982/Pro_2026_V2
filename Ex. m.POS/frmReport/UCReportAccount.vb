Imports System.Threading
Imports Newtonsoft.Json.Linq

Public Class UCReportAccount
    Dim U As UCReportAccount
    Dim AddCtrlStd As Boolean
    Dim Dgv_Tri As DataGridView
    Dim Dgv_PL As DataGridView
    Dim Dgv_BS As DataGridView
    Dim Dgv_CF As DataGridView
    Dim dt_ As DataTable = New DataTable()

    Dim dt_left As DataTable = New DataTable()
    Dim dt_right As DataTable = New DataTable()
    Private isMonthly As Boolean
    Public Sub New()
        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
            'Throw New Exception("UCRegisterItem must be created on STA thread")
            Exit Sub
        End If
        InitializeComponent()
        U = Me
    End Sub
    Public Sub LoadIni()
        isMonthly = False
        cboStore.DataSource = Store_Table
        cboStore.DisplayMember = "Store"
        cboStore.Text = LoginStore
        btn_color()
        AddTiral()

        cboGpType.Visible = False
        pnlTriPs.Visible = True
        Dgv_Tri.Visible = True
        Dgv_PL.Visible = False
        DgvDetails.Visible = True
        Dgv_BS.Visible = False
        Dgv_CF.Visible = False
        pnlCF.Visible = False
        lblCf.Visible = False
        Button1.BackColor = Color.LightGray
        CboSearch.SelectedIndex = 0
        cboYear.Items.Clear()
        cboYearTo.Items.Clear()
        cboYearTo.Items.Add("")
        cboYear_CF.Items.Clear()
        cboYear_CF.Items.Add("2024")
        cboYearTo_CF.Items.Clear()
        For i As Integer = 2025 To Today.Year
            cboYear.Items.Add(i.ToString)
            cboYearTo.Items.Add(i.ToString)
            cboYear_CF.Items.Add(i.ToString)
            cboYearTo_CF.Items.Add(i.ToString)
        Next
        cboYear.SelectedIndex = 0
        cboYearTo.SelectedIndex = 0
        cboGpType.Enabled = False
        cboGpType.SelectedIndex = St_GpCalculationType
        cboMonth_CF.SelectedIndex = 0
        cboYear_CF.SelectedIndex = 0
        cboYearTo_CF.SelectedIndex = cboYearTo_CF.Items.Count - 1
        cboMonthTo_CF.SelectedIndex = 11
        CtrlAdd()
        If dt_.Columns.Count = 0 Then
            dt_.Columns.AddRange(New DataColumn() {
          New DataColumn("Title", GetType(String)),
          New DataColumn("Plus", GetType(String)),
           New DataColumn("Minus", GetType(String)),
            New DataColumn("Action", GetType(String)),
               New DataColumn("Color", GetType(Font))
          })
        End If

        If dt_left.Columns.Count = 0 Then
            dt_left.Columns.AddRange(New DataColumn() {
          New DataColumn("Description", GetType(String)),
          New DataColumn("Amt", GetType(String)),
            New DataColumn("Type", GetType(String)),
              New DataColumn("ft", GetType(Integer))
          })
        End If

        If dt_right.Columns.Count = 0 Then
            dt_right.Columns.AddRange(New DataColumn() {
          New DataColumn("Description", GetType(String)),
          New DataColumn("Amt", GetType(String)),
            New DataColumn("Type", GetType(String)),
               New DataColumn("ft", GetType(Integer))
          })
        End If
        DgvMoney()
    End Sub
    Public Sub btn_color()
        Button1.BackColor = Color.White
        Button2.BackColor = Color.White
        Button3.BackColor = Color.White
        Button4.BackColor = Color.White
    End Sub
    Public Sub CtrlAdd()
        AddCtrlStd = True
    End Sub
    Public Sub CtrlRemove()
        AddCtrlStd = False
    End Sub
    Private Sub UC_P2_VisibleChanged(sender As Object, e As EventArgs) Handles Me.VisibleChanged
        If Me.Visible = False AndAlso AddCtrlStd = True Then
            CtrlRemove()
        End If
    End Sub
    Private Sub UC_P2_Leave(sender As Object, e As EventArgs) Handles Me.Leave
        If AddCtrlStd = True Then
            CtrlRemove()
        End If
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
    Private Sub UCReportAccount_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(DgvTri)
        DesignDGV(DgvDetails)
        DesignDGV(DgvPL)
        DesignDGV(DgvBS)
        DesignDGV(DgvCF)
        DesignDGV(Details)

        Dgv_Tri = Me.DgvTri
        Dgv_PL = Me.DgvPL
        Dgv_BS = Me.DgvBS
        Dgv_CF = Me.DgvCF

        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("Inflow ထည့်ရန်", Nothing, New EventHandler(AddressOf Add_NewIn))
        MenuStrip1.Items.Add("Outflow ထည့်ရန်", Nothing, New EventHandler(AddressOf Add_NewOut))
        MenuStrip1.Hide()
    End Sub
    Private Sub DgvBS_CellContentClick(sender As System.Object, e As DataGridViewCellEventArgs) Handles DgvBS.CellContentClick
        Try
            Dim senderGrid = DirectCast(sender, DataGridView)
            If TypeOf senderGrid.Columns(e.ColumnIndex) Is DataGridViewTextBoxColumn AndAlso
            e.RowIndex >= 0 Then
                'Dim chk As String = Dgv_PL.CurrentRow.Cells(2).Value.ToString
                Dim click_L As String = DgvBS.CurrentRow.Cells(4).Value
                Dim click_R As String = DgvBS.CurrentRow.Cells(5).Value
                If e.ColumnIndex = 0 Or e.ColumnIndex = 1 Then
                    If click_L <> "" Then
                        If isTitle(click_L) Then
                            DetailClick_BS(click_L)
                            Details.Columns(0).HeaderText = DgvBS.CurrentRow.Cells(0).Value.ToString
                        Else
                            MsgBox("ဒီ ခေါင်းစဉ်အား အသေးစိတ်ကြည့်မရပါ။")
                        End If
                    End If
                    ElseIf e.ColumnIndex = 2 Or e.ColumnIndex = 3 Then
                    If click_R <> "" Then
                        If isTitle(click_R) Then
                            DetailClick_BS(click_R)
                            Details.Columns(0).HeaderText = DgvBS.CurrentRow.Cells(2).Value.ToString
                        Else
                            MsgBox("ဒီ ခေါင်းစဉ်အား အသေးစိတ်ကြည့်မရပါ။")
                        End If
                    End If
                End If
            End If
        Catch ex As Exception
            MsgBox("error: " & ex.Message)
        End Try
    End Sub
    Private Function isTitle(ByVal t As String) As Boolean
        Select Case t
            Case "AccReceive"
                Return True
            Case "CInYaYanShiYa"
                Return True
            Case "Capital"
                Return True
            Case "AccountsPayable"
                Return True
            Case "Prepaid_Received"
                Return True
            Case "Long_term_Loan"
                Return True
            Case "Hire_Purchase"
                Return True

        End Select
        Return False
    End Function
    Private Sub DetailClick_BS(ByVal title As String)
        DgvDetails.DataSource = Nothing

        Try
            Me.Cursor = Cursors.WaitCursor
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("title") = title
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("RptPro/DetailClick_BS", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            With Details
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 2
                    .Columns(0).DataPropertyName = "Description"
                    .Columns(1).DataPropertyName = "Amt_m"
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                End If
            End With

        Catch ex As Exception
            MsgBox("Error: " & ex.Message)

        End Try
        Me.Cursor = Cursors.Arrow
    End Sub

    Private Sub DgvMoney()
        If x_VrInPoint = True Then
            Dgv_CF.Columns(1).DefaultCellStyle.Format = "N2"
            Dgv_CF.Columns(2).DefaultCellStyle.Format = "N2"
            Dgv_CF.Columns(3).DefaultCellStyle.Format = "N2"
            Dgv_CF.Columns(4).DefaultCellStyle.Format = "N2"

            Dgv_BS.Columns(1).DefaultCellStyle.Format = "N2"
            Dgv_BS.Columns(3).DefaultCellStyle.Format = "N2"

            Dgv_PL.Columns(1).DefaultCellStyle.Format = "N2"

            Dgv_Tri.Columns(1).DefaultCellStyle.Format = "N2"
            Dgv_Tri.Columns(2).DefaultCellStyle.Format = "N2"

            DgvDetails.Columns(3).DefaultCellStyle.Format = "N2"
        Else
            Dgv_CF.Columns(1).DefaultCellStyle.Format = "N0"
            Dgv_CF.Columns(2).DefaultCellStyle.Format = "N0"
            Dgv_CF.Columns(3).DefaultCellStyle.Format = "N0"
            Dgv_CF.Columns(4).DefaultCellStyle.Format = "N0"

            Dgv_BS.Columns(1).DefaultCellStyle.Format = "N0"
            Dgv_BS.Columns(3).DefaultCellStyle.Format = "N0"

            Dgv_PL.Columns(1).DefaultCellStyle.Format = "N0"

            Dgv_Tri.Columns(1).DefaultCellStyle.Format = "N0"
            Dgv_Tri.Columns(2).DefaultCellStyle.Format = "N0"

            DgvDetails.Columns(3).DefaultCellStyle.Format = "N0"
        End If
    End Sub
    Private Sub Add_NewIn()
        MenuStrip1.Hide()
        Try
            Dim click_M As Integer = Dgv_CF.CurrentRow.Cells(5).Value
            Dim click_Yr As Integer = Dgv_CF.CurrentRow.Cells(6).Value
            Dim Now_m As Integer = Today.Month
            Dim Now_y As Integer = Today.Year
            If (click_M >= Now_m And click_Yr = Now_y) Or (click_Yr > Now_y) Then
                With frmCF_Inflow
                    .InsMonth = click_M
                    .InsYear = Now_y
                    .Text = "Inflow"
                    .ShowDialog()
                End With
                'Show bOX
            Else
                MsgBox("invalid")
            End If
            Cal_CashFlow()
        Catch ex As Exception

        End Try
    End Sub
    Private Sub Add_NewOut()
        MenuStrip1.Hide()
        Try
            Dim click_M As Integer = Dgv_CF.CurrentRow.Cells(5).Value
            Dim click_Yr As Integer = Dgv_CF.CurrentRow.Cells(6).Value
            Dim Now_m As Integer = Today.Month
            Dim Now_y As Integer = Today.Year
            If (click_M >= Now_m And click_Yr = Now_y) Or (click_Yr > Now_y) Then
                With frmCF_Inflow
                    .InsMonth = click_M
                    .InsYear = Now_y
                    .Text = "Outflow"
                    .ShowDialog()
                End With
                'Show bOX
            Else
                MsgBox("invalid")
            End If
            Cal_CashFlow()
        Catch ex As Exception

        End Try
    End Sub
    Private Sub MenuStrip1_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip1.MouseLeave
        MenuStrip1.Hide()
    End Sub
    Private Sub MenuStrip1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip1.Paint
        Form_Gradient(Me.MenuStrip1, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub DGPurchase_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles DgvCF.MouseClick
        Try
            If DgvCF.Rows.Count > 0 Then
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = DgvCF.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = DgvCF.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    Dim click_M As Integer = Dgv_CF.CurrentRow.Cells(5).Value
                    Dim click_Yr As Integer = Dgv_CF.CurrentRow.Cells(6).Value
                    Dim Now_m As Integer = Today.Month
                    Dim Now_y As Integer = Today.Year
                    If (click_M >= Now_m And click_Yr = Now_y) Or (click_Yr > Now_y) Then
                        Dim c_ As Integer = Dgv_CF.CurrentCell.ColumnIndex
                        MenuStrip1.Items.Clear()
                        If c_ = 2 Then
                            MenuStrip1.Items.Add("Inflow ထည့်ရန်", Nothing, New EventHandler(AddressOf Add_NewIn))
                            'MenuStrip1.Items.Add("Outflow ထည့်ရန်", Nothing, New EventHandler(AddressOf Add_NewOut))
                        End If
                        If c_ = 3 Then
                            'MenuStrip1.Items.Add("Inflow ထည့်ရန်", Nothing, New EventHandler(AddressOf Add_NewIn))
                            MenuStrip1.Items.Add("Outflow ထည့်ရန်", Nothing, New EventHandler(AddressOf Add_NewOut))
                        End If
                        hitTestInfo = DgvCF.HitTest(e.X, e.Y)
                        If c_ = 2 Or c_ = 3 Then
                            If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                                MenuStrip1.Location = New Point(e.X + 350, e.Y + 100)
                                MenuStrip1.Show()
                            End If
                        End If
                    End If

                End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub PictureBox4_Click(sender As Object, e As EventArgs) Handles PictureBox4.Click
        Me.Cursor = Cursors.WaitCursor
        Try
            isMonthly = False
            DgvDetails.DataSource = Nothing
            Dgv_BS.Rows.Clear()
            Dgv_Tri.Rows.Clear()
            DgvTri.Rows.Clear()
            dt_.Rows.Clear()
            lblSearch.Text = ""
            Select Case True
                Case Dgv_Tri.Visible
                    'If Dgv_Tri.Visible = True Then
                    If CboSearch.Text = "ယခုလအတွက်" Then
                        isMonthly = True
                        lblSearch.Text = "Tiral: " & CboSearch.Text
                        Dim stMonth As String = New Date(Today.Year, Today.Month, 1)   ' လ current ရဲ့ 1ရက်
                        Dim curDate As String = Today.ToString("yyyy-MM-dd")         ' လက်ရှိ Date အပြည့်
                        Dim st = ""
                        If (cboStore.Text <> "") Then st = cboStore.Text
                        Dim stDate As String = stMonth.Replace("/", "-")
                        Dim edDate As String = curDate.Replace("/", "-")
                        'Dim dt As DataTable = Api_DtTable("http://" & ApiUrl & "/api/Cash/getLedger_SP_dt/" & DbName & "/" & CboSearch.Text & "/" & st & "/" & RegKey & "/" & 0 & "/" & stDate & "/" & edDate)

                        Dim jsonObject As New JObject()
                        jsonObject("RegKey") = RegKey
                        jsonObject("cboDate") = CboSearch.Text
                        jsonObject("cboStore") = st
                        jsonObject("isLedger") = 0
                        jsonObject("txtSDate") = stDate
                        jsonObject("txtEDate") = edDate
                        Dim jsonToSend As String = jsonObject.ToString()
                        Dim dt As DataTable
                        Dim api As ApiResult = PostJsonToApi_DT("Cash/getLedger_SP_dt_2", jsonToSend)
                        If api.Success Then
                            dt = api.Table
                        Else
                            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                            Exit Sub
                        End If

                        'Dim dt As DataTable = getLedger_SP_dt(cboStore.Text, stMonth, curDate, 0)
                        If dt.Rows().Count > 0 Then
                            For i As Integer = 0 To dt.Rows().Count - 1
                                With dt.Rows(i)
                                    If .Item("ft") = 0 Then
                                        If .Item("Type") = "CAClosing" Or .Item("Type") = "CAOpening" Then
                                            AddRow(.Item("Description"), Tp(.Item("Amt_m")), Tp(.Item("Amt_p")), .Item("Type"), Ft11b)
                                        Else
                                            AddRow(.Item("Description"), Tp(.Item("Amt_m")), Tp(.Item("Amt_p")), .Item("Type"), Ft11)
                                        End If
                                    ElseIf .Item("ft") = 1 Then
                                        AddRow(.Item("Description"), "", "", "", Ft11b)
                                    End If
                                End With
                            Next
                            LoadToDgv()
                            Rpt_Print_Label = "Tiral Balance (" & CboSearch.Text & ")"
                            Rpt_Print_Dgv = Dgv_Tri
                        End If
                    Else
                        'If CboSearch.SelectedIndex < 0 Then
                        '    MsgBox("Select Month again!")
                        '    Exit Sub
                        'End If
                        If CboSearch.Text = "" Then
                            MsgBox("Select Month!")
                            Exit Sub
                        End If

                        If cboYear.Text = "" Then
                            MsgBox("Select Year!")
                            Exit Sub
                        End If

                        If cboMonth.Text = "" Then
                            MsgBox("Select Month!")
                            Exit Sub
                        End If

                        If cboYearTo.Text = "" Then
                            MsgBox("Select Year!")
                            Exit Sub
                        End If
                        Dim yr As Integer = ChangeNumber(cboYear.Text)
                        Dim dt_ft As String = ""
                        Dim stMonth As String = "0"
                        Dim stMth_m As Date
                        Dim edMth_m As Date
                        If CboSearch.Text = "" Then 'Yearly Search
                            lblSearch.Text = "Tiral: " & cboYear.Text & " နှစ်အတွက်"
                            stMth_m = New Date(yr, 1, 1)
                            edMth_m = New Date(yr, 12, 31)
                            'dt_ft = " And IDate BETWEEN '" & stMth_m.ToString("yyyy-MM-dd") & "' AND '" & edMth_m.ToString("yyyy-MM-dd") & "'"
                        ElseIf cboMonth.Text <> "" And cboYearTo.Text <> "" Then ' Month to Month
                            lblSearch.Text = "Tiral: " & CboSearch.Text & "/ " & cboYear.Text & " မှ " & cboMonth.Text & "/ " & cboYearTo.Text & " အထိ"
                            Dim yrTo As Integer = ChangeNumber(cboYearTo.Text)
                            stMth_m = New Date(yr, CboSearch.SelectedIndex - 1, 1)

                            Dim endM As Date = New Date(yr, cboMonth.SelectedIndex, 1)
                            edMth_m = endM.AddMonths(1).AddDays(-1)

                            'dt_ft = " And IDate BETWEEN '" & stMth_m.ToString("yyyy-MM-dd") & "' AND '" & edMth_m.ToString("yyyy-MM-dd") & "'"
                        ElseIf CboSearch.Text <> "" Then 'Monthly
                            isMonthly = True
                            lblSearch.Text = "Tiral: " & CboSearch.Text & "/ " & cboYear.Text & " အတွက်"
                            Dim stMth As Date = New Date(yr, CboSearch.SelectedIndex - 1, 1)   ' လ current ရဲ့ 1ရက်
                            stMonth = stMth.AddMonths(1).AddDays(-1)
                            'dt_ft = " And IDate = '" & stMonth & "'"
                        End If
                        'month to month
                        ' yearly

                        'Dim st As String = ""
                        'If cboStore.Text <> "" Then st = " AND Store = N'" & cboStore.Text & "'"
                        ''အစဉ်လိုက် မဖြစ်သေး
                        'Dim g As String = " Group By Description,Type,ft  ORDER BY aid;"
                        'Dim str As String = "Select  MIN(aid) AS aid,Description,Sum(Amt_m) as Amt_m,Sum(Amt_p) as Amt_p,Type,ft From TblMonthlyTiral Where rKey = '" & RegKey & "'" & dt_ft & st & g
                        'Dim da As SqlDataAdapter
                        'Dim ds As New DataSet
                        'da = New SqlDataAdapter(str, conn)
                        'da.Fill(ds, "E")
                        'Dim dt As DataTable = ds.Tables("E")
                        'If dt.Rows().Count > 0 Then

                        Dim StMMonth As String = stMth_m.ToString("yyyy-MM-dd")
                        Dim EdMMonth As String = edMth_m.ToString("yyyy-MM-dd")
                        Dim st As String = "Nothing"
                        If cboStore.Text <> "" Then st = cboStore.Text
                        'Dim dt As DataTable = Api_DtTable("http://" & ApiUrl & "/api/RptPro/PictureBox4_Click/" & DbName & "/" & st & "/" & RegKey & "/" & StMMonth & "/" & EdMMonth & "/" & stMonth)

                        Dim jsonObject As New JObject()
                        jsonObject("RegKey") = RegKey
                        jsonObject("cboStore") = st
                        jsonObject("stMth_m") = StMMonth
                        jsonObject("edMth_m") = EdMMonth
                        jsonObject("stMonth") = stMonth
                        Dim jsonToSend As String = jsonObject.ToString()
                        Dim dt As DataTable
                        Dim api As ApiResult = PostJsonToApi_DT("RptPro/PictureBox4_Click_2", jsonToSend)
                        If api.Success Then
                            dt = api.Table
                        Else
                            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                            Exit Sub
                        End If

                        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                            For i As Integer = 0 To dt.Rows().Count - 1
                                With dt.Rows(i)
                                    If .Item("ft") = 0 Then
                                        AddRow(.Item("Description"), Tp(.Item("Amt_m")), Tp(.Item("Amt_p")), .Item("Type"), Ft11)
                                    ElseIf .Item("ft") = 1 Then
                                        AddRow(.Item("Description"), "", "", "", Ft11b)
                                    End If
                                End With
                            Next
                            LoadToDgv()
                            Rpt_Print_Label = "Tiral Balance (" & StMMonth & " to " & EdMMonth & ")"
                            Rpt_Print_Dgv = Dgv_Tri
                        End If
                    End If
                Case Dgv_PL.Visible
                    ProfitLoss()
                    'Case Dgv_BS.Visible
                    '    BalanceSheet()
            End Select

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        Me.Cursor = Cursors.Arrow
    End Sub
    Private Sub LoadToDgv()
        If dt_.Rows().Count > 0 Then
            For i As Integer = 0 To dt_.Rows().Count - 1
                Dim clr As Font = dt_.Rows(i).Item("Color")
                AssignToRow(dt_.Rows(i).Item("Title"), dt_.Rows(i).Item("Plus"), dt_.Rows(i).Item("Minus"), dt_.Rows(i).Item("Action"), clr)
            Next
        End If


    End Sub
    Public Sub AddRow(ByVal Acc As String, ByVal plus As String, ByVal minus As String, ByVal act As String, ByVal f1 As Font)
        dt_.Rows.Add(New Object() {Acc, plus, minus, act, f1})
    End Sub
    Public Sub AssignToRow(ByVal Acc As String, ByVal plus As String, ByVal minus As String, ByVal act As String, ByVal f1 As Font)
        Dgv_Tri.Rows.Add()
        Dim rw As Integer = Dgv_Tri.Rows.Count - 1
        Dgv_Tri.Rows(rw).Cells(0).Value = Acc
        Dgv_Tri.Rows(rw).Cells(1).Value = plus
        Dgv_Tri.Rows(rw).Cells(2).Value = minus
        Dgv_Tri.Rows(rw).Cells(3).Value = act
        Dgv_Tri.Rows(rw).Cells(0).Style.Font = f1
    End Sub
    Private Sub Dgv_Tri_CellContentClick(sender As System.Object, e As DataGridViewCellEventArgs) Handles DgvTri.CellContentClick
        Try
            Dim senderGrid = DirectCast(sender, DataGridView)
            If TypeOf senderGrid.Columns(e.ColumnIndex) Is DataGridViewTextBoxColumn AndAlso
            e.RowIndex >= 0 Then
                Dim chk As String = Dgv_Tri.CurrentRow.Cells(3).Value.ToString
                If e.ColumnIndex = 0 Then
                    Label1.Text = "Details: " & Dgv_Tri.CurrentRow.Cells(0).Value.ToString
                    DetailClick(chk)
                End If
            End If
        Catch ex As Exception
            MsgBox("error: " & ex.Message)
        End Try

    End Sub
    Private Sub Dgv_PL_CellContentClick(sender As System.Object, e As DataGridViewCellEventArgs) Handles DgvPL.CellContentClick
        Try
            Dim senderGrid = DirectCast(sender, DataGridView)
            If TypeOf senderGrid.Columns(e.ColumnIndex) Is DataGridViewTextBoxColumn AndAlso
            e.RowIndex >= 0 Then
                Dim chk As String = Dgv_PL.CurrentRow.Cells(2).Value.ToString
                If e.ColumnIndex = 0 Then
                    Label1.Text = "Details: " & Dgv_PL.CurrentRow.Cells(0).Value.ToString
                    DetailClick_PL(chk)
                End If
            End If
        Catch ex As Exception
            MsgBox("error: " & ex.Message)
        End Try

    End Sub
    Private Sub DetailClick(ByVal cName As String)
        If isMonthly = False Then
            MsgBox("တစ်လအတွင်းရှာသော အချက်အလက်များသာ အသေးစိတ်ကြည့်နိုင်ပါသည်")
            Exit Sub
        End If
        Dim yr As Integer = ChangeNumber(cboYear.Text)
        'Dim dt As String = "" ' " and IDate Between '" & txtSDate.Text & "' and '" & txtEDate.Text & "'"
        Dim stMonth As Date
        Dim curDate As String
        If CboSearch.Text = "ယခုလအတွက်" Then
            stMonth = New Date(Today.Year, Today.Month, 1)   ' လ current ရဲ့ 1ရက်
            curDate = Today.ToString("yyyy-MM-dd")
            'dt = " and IDate Between '" & stMonth & "' and '" & curDate & "'"
        Else
            If CboSearch.SelectedIndex < 0 Then
                MsgBox("Select Month again!")
                Exit Sub
            End If
            stMonth = New Date(yr, CboSearch.SelectedIndex - 1, 1)
            curDate = stMonth.AddMonths(1).AddDays(-1)
            'dt = " and IDate Between '" & stMonth & "' and '" & curDate & "'"
        End If

        'dt = " and IDate Between '" & stMonth & "' and '" & curDate & "'"
        'Dim rw As String = "ROW_NUMBER() OVER(ORDER BY d.IDate ASC) AS Row,"
        'Dim r As String = "ROW_NUMBER() OVER(ORDER BY IDate ASC) AS Row,"
        'Dim st As String = ""
        'Dim st_d As String = ""
        'If cboStore.Text <> "" Then
        '    st = " AND Store = N'" & cboStore.Text & "'"
        '    st_d = " AND d.Store = N'" & cboStore.Text & "'"
        'End If
        DgvDetails.Columns(2).Visible = True
        DgvDetails.DataSource = Nothing
        '    Select Case cName
        '        Case "CAOpening"
        '            Dim dtOpening As Date = stMonth.AddDays(-1)
        '            Dim Sq As String = "Select CONVERT(VARCHAR, " & stMonth & ", 103) as IDate,CashAccount  as VNo,(OpAmt + OpAmt_b) as  Amt TblCA_OpeningDaily Where  rKey = '" & RegKey &
        '        "'" & dt & st
        '            ShowDetails(Sq)
        '        Case "SLE"
        '            Dim a As String = "Select " & r & "CONVERT(VARCHAR, IDate, 103) as IDate,'' as VNo,Sum(InAmt + InAmt_b) as Amt from TblBalance Where  rKey = '" & RegKey &
        '                "' and Type ='SLE' and isCrdSale = '0'" & dt & st & " Group By IDate"
        '            ShowDetails(a)

        '        Case "CrdSale"
        '            Dim a As String = "Select " & r & "CONVERT(VARCHAR, IDate, 103) as IDate,'' as VNo,Sum(InAmt + InAmt_b) as Amt from TblBalance Where  rKey = '" & RegKey &
        '                "' and Type ='SLE' and isCrdSale = '1'" & dt & st & " Group By IDate"
        '            ShowDetails(a)

        '        Case "CInByAmt"
        '            Dim sq_ As String = "SELECT  " & rw & "CONVERT(VARCHAR,d.IDate, 103) as IDate,j.CName as VNo,(d.InAmt + d.InAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblCProfile AS j
        'ON j.AID = d.CAID AND j.rKey = d.rKey WHERE  d.rKey = '" & RegKey & "'  AND d.Type IN ('CInByAmt', 'CInByVou')  AND d.CAID > 0 " & dt & st_d & ";"
        '            ShowDetails(sq_)

        '        Case "CInSaYan"
        '            Dim sq_ As String = "SELECT  " & rw & "CONVERT(VARCHAR,d.IDate, 103) as IDate,j.CName as VNo,(d.InAmt + d.InAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblCProfile AS j
        'ON j.AID = d.CAID AND j.rKey = d.rKey WHERE d.rKey = '" & RegKey & "'  AND d.Type = 'CInSaYan'  AND d.CAID > 0 " & dt & st & ";"
        '            ShowDetails(sq_)

        '        Case "CInCODYa"
        '            Dim sq_ As String = "SELECT  " & rw & "CONVERT(VARCHAR,d.IDate, 103) as IDate,j.DName as VNo,(d.InAmt + d.InAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblDProfile AS j
        'ON j.AID = d.DliAID AND j.rKey = d.rKey WHERE  d.rKey = '" & RegKey & "'  AND d.Type = 'CInCODYa'  AND d.DliAID > 0 " & dt & st_d & ";"
        '            ShowDetails(sq_)

        '        Case "CInYaYanShiYa"
        '            Dim sq_ As String = "SELECT  " & rw & "CONVERT(VARCHAR,d.IDate, 103) as IDate,j.CName as VNo,(d.InAmt + d.InAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblCProfile AS j
        'ON j.AID = d.CAID AND j.rKey = d.rKey WHERE  d.rKey = '" & RegKey & "'  AND d.Type = 'CInYaYanShiYa'  AND d.CAID > 0 " & dt & st_d & ";"
        '            ShowDetails(sq_)

        '        Case "SInSaYanBack"
        '            Dim sq_ As String = "SELECT  " & rw & "CONVERT(VARCHAR,d.IDate, 103) as IDate,j.SName as VNo,(d.InAmt + d.InAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblSProfile AS j
        'ON j.AID = d.SAID AND j.rKey = d.rKey WHERE  d.rKey = '" & RegKey & "'  AND d.Type = 'SInSaYanBack'  AND d.SAID > 0 " & dt & st_d & ";"
        '            ShowDetails(sq_)

        '        Case "SInYaYanShiYa"
        '            Dim sq_ As String = "SELECT  " & rw & "CONVERT(VARCHAR,d.IDate, 103) as IDate,j.SName as VNo,(d.InAmt + d.InAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblSProfile AS j
        'ON j.AID = d.SAID AND j.rKey = d.rKey WHERE  d.rKey = '" & RegKey & "'  AND d.Type = 'SInYaYanShiYa'  AND d.SAID > 0 " & dt & st_d & ";"
        '            ShowDetails(sq_)

        '        Case "OthInKyoYa"
        '            Dim sq_ As String = "SELECT  " & rw & "CONVERT(VARCHAR,d.IDate, 103) as IDate,j.CName as VNo,(d.InAmt + d.InAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblOProfile AS j
        'ON j.AID = d.OAID AND j.rKey = d.rKey WHERE  d.rKey = '" & RegKey & "'  AND d.Type = 'OthInKyoYa'  AND d.OAID > 0 " & dt & st_d & ";"
        '            ShowDetails(sq_)

        '        Case "OthInBnk"
        '            Dim sq_ As String = "SELECT  " & rw & "CONVERT(VARCHAR,d.IDate, 103) as IDate,j.CName as VNo,(d.InAmt + d.InAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblOProfile AS j
        'ON j.AID = d.OAID AND j.rKey = d.rKey WHERE  d.rKey = '" & RegKey & "'  AND d.Type = 'OthInBnk'  AND d.OAID > 0 " & dt & st_d & ";"
        '            ShowDetails(sq_)

        '        Case "OthInGenYa"
        '            Dim sq_ As String = "SELECT  " & rw & "CONVERT(VARCHAR,d.IDate, 103) as IDate,j.CName as VNo,(d.InAmt + d.InAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblOProfile AS j
        'ON j.AID = d.OAID AND j.rKey = d.rKey WHERE  d.rKey = '" & RegKey & "'  AND d.Type = 'OthInGenYa'  AND d.OAID > 0 " & dt & st_d & ";"
        '            ShowDetails(sq_)
        '        Case "TrIn"
        '            Dim Sq_ As String = "Select " & rw & "CONVERT(VARCHAR,d.IDate, 103) as IDate,Title as VNo,(InAmt + InAmt_b) as Amt from TblBalance Where rKey = '" &
        '                RegKey & "' and Type ='TrIn'" & dt & st
        '            ShowDetails(Sq_)

        '        Case "pReturn"
        '            Dim Sq_ As String = "Select " & r & "CONVERT(VARCHAR,IDate, 103) as IDate,Title as VNo,(InAmt + InAmt_b) as Amt from TblBalance Where  rKey = '" &
        '                RegKey & "' and Type = 'PRA'" & dt & st
        '            ShowDetails(Sq_)
        '            '########################## out #####################
        '        Case "PUR"
        '            Dim Sq_ As String = "Select  " & r & "CONVERT(VARCHAR,IDate, 103) as IDate,VNo,(OutAmt + OutAmt_b) as Amt from TblBalance Where  rKey = '" &
        '                RegKey & "' and Type = 'PUR' and isCrdPurchase = 0" & dt & st
        '            ShowDetails(Sq_)
        '        Case "CrdPUR"
        '            Dim Sq_ As String = "Select  " & r & "CONVERT(VARCHAR,IDate, 103) as IDate,VNo,(OutAmt + OutAmt_b) as Amt  from TblBalance Where  rKey = '" &
        '                RegKey & "' and Type = 'PUR' and isCrdPurchase = 1" & dt & st
        '            ShowDetails(Sq_)

        '        Case "COutPayYanShiPay"
        '            Dim sq_ As String = "SELECT  " & rw & "CONVERT(VARCHAR,d.IDate, 103) as IDate,j.SName as VNo,(d.OutAmt + d.OutAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblSProfile AS j
        'ON j.AID = d.SAID AND j.rKey = d.rKey WHERE  d.rKey = '" & RegKey & "'  AND d.Type = 'COutPayYanShiPay'  AND d.SAID > 0 " & dt & st_d & ";"
        '            ShowDetails(sq_)

        '        Case "COutSaYanBack"
        '            Dim sq_ As String = "SELECT " & rw & "CONVERT(VARCHAR,d.IDate, 103) as IDate,j.SName as VNo,(d.OutAmt + d.OutAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblCProfile AS j
        'ON j.AID = d.CAID AND j.rKey = d.rKey WHERE  d.rKey = '" & RegKey & "'  AND d.Type = 'COutSaYanBack'  AND d.CAID > 0 " & dt & st_d & ");"
        '            ShowDetails(sq_)

        '        Case "SOutByAmt"
        '            Dim sq_ As String = "SELECT  " & rw & "CONVERT(VARCHAR,d.IDate, 103) as IDate,j.SName as VNo,(d.OutAmt + d.OutAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblSProfile AS j
        'ON j.AID = d.SAID AND j.rKey = d.rKey WHERE  d.rKey = '" & RegKey & "'  AND d.Type IN ('SOutByAmt', 'SOutByVou')  AND d.SAID > 0 " & dt & st_d & ";"
        '            ShowDetails(sq_)

        '        Case "SOutSaYanPay"
        '            Dim sq_ As String = "SELECT  " & rw & "CONVERT(VARCHAR,d.IDate, 103) as IDate,j.SName as VNo,(d.OutAmt + d.OutAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblSProfile AS j
        'ON j.AID = d.SAID AND j.rKey = d.rKey WHERE  d.rKey = '" & RegKey & "'  AND d.Type = 'SOutSaYanPay'  AND d.SAID > 0  " & dt & st_d & ";"
        '            ShowDetails(sq_)

        '        Case "SOutPayYanShiPay"
        '            Dim sq_ As String = "SELECT  " & rw & "CONVERT(VARCHAR,d.IDate, 103) as IDate,j.SName as VNo,(d.OutAmt + d.OutAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblSProfile AS j
        'ON j.AID = d.SAID AND j.rKey = d.rKey WHERE  d.rKey = '" & RegKey & "'  AND d.Type = 'SOutPayYanShiPay'  AND d.SAID > 0  " & dt & st_d & ";"
        '            ShowDetails(sq_)

        '        Case "SOutConsg"
        '            Dim sq_ As String = "SELECT  " & rw & "CONVERT(VARCHAR,d.IDate, 103) as IDate,j.SName as VNo,(d.OutAmt + d.OutAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblSProfile AS j
        'ON j.AID = d.SAID AND j.rKey = d.rKey WHERE  d.rKey = '" & RegKey & "'  AND d.Type = 'SOutConsg'  AND d.SAID > 0 " & dt & st_d & ";"
        '            ShowDetails(sq_)

        '        Case "OthOutKyoAmt"
        '            Dim sq_ As String = "SELECT  " & rw & "CONVERT(VARCHAR,d.IDate, 103) as IDate,j.CName as VNo,(d.OutAmt + d.OutAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblOProfile AS j
        'ON j.AID = d.OAID AND j.rKey = d.rKey WHERE  d.rKey = '" & RegKey & "'  AND d.Type = 'OthOutKyoAmt'  AND d.OAID > 0 " & dt & st_d & ";"
        '            ShowDetails(sq_)

        '        Case "SOutBankAmt"
        '            Dim sq_ As String = "SELECT  " & rw & "CONVERT(VARCHAR,d.IDate, 103) as IDate,j.CName as VNo,(d.OutAmt + d.OutAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblOProfile AS j
        'ON j.AID = d.OAID AND j.rKey = d.rKey WHERE  d.rKey = '" & RegKey & "'  AND d.Type = 'SOutBankAmt'  AND d.OAID > 0 " & dt & st_d & ";"
        '            ShowDetails(sq_)

        '        Case "Refund"
        '            Dim Sq_ As String = "Select " & r & "CONVERT(VARCHAR,IDate, 103) as IDate,VNo,(OutAmt + OutAmt_b) as Amt  from TblBalance Where  rKey = '" &
        '                RegKey & "' and Type = 'SRA'" & dt & st
        '            ShowDetails(Sq_)

        '        Case "VCost"
        '            Dim Sq_ As String = "Select " & r & "CONVERT(VARCHAR,IDate, 103) as IDate,Title as VNo,(OutAmt + OutAmt_b) as Amt  from TblBalance Where rKey = '" &
        '                RegKey & "' and Type = N'VC§'" & dt & st
        '            ShowDetails(Sq_)

        '        Case "OutSyFixed"
        '            Dim Sq_ As String = "Select " & r & "CONVERT(VARCHAR,IDate, 103) as IDate,Title as VNo,(OutAmt + OutAmt_b) as Amt  from TblBalance Where rKey = '" &
        '                RegKey & "' and Type = 'OutSyFixed'" & dt & st
        '            ShowDetails(Sq_)

        '        Case "OutFxAsst"
        '            Dim Sq_ As String = "Select " & r & "CONVERT(VARCHAR,IDate, 103) as IDate,Title as VNo,(OutAmt + OutAmt_b) as Amt  from TblBalance Where rKey = '" &
        '                RegKey & "' and Type = 'OutFxAsst'" & dt & st
        '            ShowDetails(Sq_)

        '        Case "pDrawing"
        '            Dim Sq_ As String = "Select " & r & "CONVERT(VARCHAR,IDate, 103) as IDate,Title as VNo,(OutAmt + OutAmt_b) as Amt  from TblBalance Where  rKey = '" &
        '                RegKey & "' and Type = N'PD§'" & dt & st
        '            ShowDetails(Sq_)

        '        Case "TrOut"
        '            Dim Sq_ As String = "Select " & r & "CONVERT(VARCHAR,d.IDate, 103) as IDate,Title as VNo,(OutAmt + OutAmt_b) as Amt  from TblBalance Where rKey = '" &
        '                RegKey & "' and Type = 'TrOut'" & dt & st
        '            ShowDetails(Sq_)
        '        Case "Expense§"
        '            Dim Sq_ As String = "Select " & r & "CONVERT(VARCHAR,IDate, 103) as IDate,Abt as VNo,SUM(OutAmt + OutAmt_b) as Amt From TblBalance Where  rKey = '" +
        '                RegKey + "' and Type = N'Expense§'" & dt & " and Title = N'" & Dgv_Tri.CurrentRow.Cells(0).Value.ToString & "'" & st & "  Group By Abt,rKey,Type,IDate"
        '            ShowDetails(Sq_)
        '    End Select
        Try
            Me.Cursor = Cursors.WaitCursor
            'Dim dt As DataTable
            Dim Sto As String = "Nothing"
            If (cboStore.Text <> "") Then Sto = cboStore.Text
            Dim StMMonth As String = stMonth.ToString("yyyy-MM-dd")
            'dt = Api_DtTable("http://" & ApiUrl & "/api/RptPro/DetailClick/" & DbName & "/" & Sto & "/" & cName.Replace("/", "^") & "/" & RegKey & "/" &
            '                 StMMonth & "/" & curDate & "/" & Dgv_Tri.CurrentRow.Cells(0).Value.ToString.Replace("/", "^"))

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("cboStore") = Sto
            jsonObject("cName") = cName
            jsonObject("stMonth") = StMMonth
            jsonObject("curDate") = curDate
            jsonObject("title") = Dgv_Tri.CurrentRow.Cells(0).Value.ToString
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("RptPro/DetailClick_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            With DgvDetails
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 4
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "VNo"
                    .Columns(3).DataPropertyName = "Amt"
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                End If
            End With

        Catch ex As Exception
            MsgBox("Error: " & ex.Message)

        End Try
        Me.Cursor = Cursors.Arrow
    End Sub
    'Public Sub ShowDetails(ByVal sq As String) ', ByVal isVisi As Boolean)
    '    Try
    '        Me.Cursor = Cursors.WaitCursor
    '        Dim dt As DataTable
    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet
    '        da = New SqlDataAdapter(sq, conn)
    '        da.Fill(ds, "E")
    '        dt = ds.Tables("E")
    '        With DgvDetails
    '            .DataSource = Nothing
    '            If dt.Rows().Count > 0 Then
    '                .AutoGenerateColumns = False
    '                .ColumnCount = 4
    '                .Columns(0).DataPropertyName = "Row"
    '                .Columns(1).DataPropertyName = "IDate"
    '                .Columns(2).DataPropertyName = "VNo"
    '                .Columns(3).DataPropertyName = "Amt"
    '                .DataSource = dt
    '                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
    '            End If
    '        End With

    '    Catch ex As Exception
    '        MsgBox("Error: " & ex.Message)

    '    End Try
    '    Me.Cursor = Cursors.Arrow
    'End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        If P_Rpt_Tri = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        AddTiral()
        btn_color()
        Button1.BackColor = Color.LightGray
        Dgv_PL.Visible = False
        Dgv_Tri.Visible = True
        DgvDetails.Visible = True
        Dgv_BS.Visible = False
        pnlTriPs.Visible = True
        cboGpType.Visible = False
        Dgv_CF.Visible = False
        pnlCF.Visible = False
        DgvDetails.DataSource = Nothing
        lblCf.Visible = False
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If P_Rpt_PL = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If

        AddPL()
        btn_color()
        Button2.BackColor = Color.LightGray
        Dgv_PL.Visible = True
        Dgv_Tri.Visible = False
        DgvDetails.Visible = True
        Dgv_BS.Visible = False
        pnlTriPs.Visible = True
        cboGpType.Visible = True
        Dgv_CF.Visible = False
        pnlCF.Visible = False
        DgvDetails.DataSource = Nothing
        lblCf.Visible = False
    End Sub
    Private Sub AddTiral()
        CboSearch.Items.Clear()
        CboSearch.Items.Add("")
        CboSearch.Items.Add("ယခုလအတွက်")
        CboSearch.Items.Add("January")
        CboSearch.Items.Add("February")
        CboSearch.Items.Add("March")
        CboSearch.Items.Add("April")
        CboSearch.Items.Add("May")
        CboSearch.Items.Add("June")
        CboSearch.Items.Add("July")
        CboSearch.Items.Add("August")
        CboSearch.Items.Add("September")
        CboSearch.Items.Add("October")
        CboSearch.Items.Add("November")
        CboSearch.Items.Add("December")
    End Sub
    Private Sub AddPL()
        CboSearch.Items.Clear()
        CboSearch.Items.Add("")
        CboSearch.Items.Add("January")
        CboSearch.Items.Add("February")
        CboSearch.Items.Add("March")
        CboSearch.Items.Add("April")
        CboSearch.Items.Add("May")
        CboSearch.Items.Add("June")
        CboSearch.Items.Add("July")
        CboSearch.Items.Add("August")
        CboSearch.Items.Add("September")
        CboSearch.Items.Add("October")
        CboSearch.Items.Add("November")
        CboSearch.Items.Add("December")
    End Sub

    Private Sub ProfitLoss()
        isMonthly = False
        Dgv_PL.Rows.Clear()
        If cboYear.Text = "" Then
            MsgBox("Select Year again!")
            Exit Sub
        End If
        Dim yr As Integer = ChangeNumber(cboYear.Text)
        Dim dt_ft As String = ""
        Dim stMth_m As Date
        Dim edMth_m As Date
        Dim stMonth As String = "0"
        If CboSearch.Text = "" Then 'Yearly Search
            lblSearch.Text = "Tiral: " & cboYear.Text & " နှစ်အတွက်"
            stMth_m = New Date(yr, 1, 1)
            edMth_m = New Date(yr, 12, 31)
            'dt_ft = " And IDate BETWEEN '" & stMth_m.ToString("yyyy-MM-dd") & "' AND '" & edMth_m.ToString("yyyy-MM-dd") & "'"
        ElseIf cboMonth.Text <> "" And cboYearTo.Text <> "" Then ' Month to Month
            lblSearch.Text = "Tiral: " & CboSearch.Text & "/ " & cboYear.Text & " မှ " & cboMonth.Text & "/ " & cboYearTo.Text & " အထိ"
            Dim yrTo As Integer = ChangeNumber(cboYearTo.Text)
            stMth_m = New Date(yr, CboSearch.SelectedIndex, 1)

            Dim endM As Date = New Date(yr, cboMonth.SelectedIndex, 1)
            edMth_m = endM.AddMonths(1).AddDays(-1)

            'dt_ft = " And IDate BETWEEN '" & stMth_m.ToString("yyyy-MM-dd") & "' AND '" & edMth_m.ToString("yyyy-MM-dd") & "'"
        ElseIf CboSearch.Text <> "" Then 'Monthly
            isMonthly = True
            lblSearch.Text = "Tiral: " & CboSearch.Text & "/ " & cboYear.Text & " အတွက်"
            Dim stMth As Date = New Date(yr, CboSearch.SelectedIndex, 1)   ' လ current ရဲ့ 1ရက်
            stMonth = stMth.AddMonths(1).AddDays(-1)
            'dt_ft = " And IDate = '" & stMonth & "'"
        End If

        'Dim st As String = "Nothing"
        'If cboStore.Text <> "" Then st = " AND Store = N'" & cboStore.Text & "'"
        'Dim g As String = " Group By Description,Type,ft  ORDER BY aid;"
        'Dim str As String = "Select  MIN(aid) AS aid,Description,Sum(Amt) as Amt,Type,ft,Sum(Amt_Lp) as Lp,Sum(Amt_Avg) as Avg From TblProfitLossMonthly Where rKey = '" & RegKey & "'" &
        '    st & dt_ft & g
        'Dim da As SqlDataAdapter
        'Dim ds As New DataSet
        'da = New SqlDataAdapter(str, conn)
        'da.Fill(ds, "E")
        'Dim dt As DataTable = ds.Tables("E")

        Dim St_Mth As String = stMth_m.ToString("yyyy-MM-dd")
        Dim Ed_Mth As String = edMth_m.ToString("yyyy-MM-dd")
        Dim st As String = "Nothing"
        If cboStore.Text <> "" Then st = cboStore.Text
        'Dim dt As DataTable = Api_DtTable("http://" & ApiUrl & "/api/RptPro/ProfitLoss/" & DbName & "/" & st & "/" & RegKey & "/" & St_Mth & "/" & Ed_Mth & "/" & stMonth)

        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("cboStore") = st
        jsonObject("stMth_m") = St_Mth
        jsonObject("edMth_m") = Ed_Mth
        jsonObject("stMonth") = stMonth
        Dim jsonToSend As String = jsonObject.ToString()
        Dim dt As DataTable
        Dim api As ApiResult = PostJsonToApi_DT("RptPro/ProfitLoss_2", jsonToSend)
        If api.Success Then
            dt = api.Table
        Else
            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
            Exit Sub
        End If

        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
            For i As Integer = 0 To dt.Rows().Count - 1
                With dt.Rows(i)
                    Select Case cboGpType.SelectedIndex
                        Case 0
                            AssignToPL(.Item("Description"), Tp(.Item("Lp")), .Item("Type"), .Item("ft"))
                        Case 1
                            AssignToPL(.Item("Description"), Tp(.Item("Avg")), .Item("Type"), .Item("ft"))
                        Case 2
                            AssignToPL(.Item("Description"), Tp(.Item("Amt")), .Item("Type"), .Item("ft"))
                        Case 3
                            AssignToPL(.Item("Description"), Tp(.Item("lifo")), .Item("Type"), .Item("ft"))
                    End Select
                End With
            Next
            Rpt_Print_Label = "Profit / Loss (" & St_Mth & " to " & Ed_Mth & ")"
            Rpt_Print_Dgv = Dgv_PL
        End If
    End Sub
    Public Sub AssignToPL(ByVal Acc As String, ByVal amt As String, ByVal act As String, ByVal f1 As Integer)
        Dgv_PL.Rows.Add()
        Dim rw As Integer = Dgv_PL.Rows.Count - 1
        Dgv_PL.Rows(rw).Cells(0).Value = Acc
        Dgv_PL.Rows(rw).Cells(2).Value = act
        Select Case f1
            Case 0
                Dgv_PL.Rows(rw).Cells(1).Value = amt
                Dgv_PL.Rows(rw).Cells(0).Style.Font = Ft11
                Dgv_PL.Rows(rw).Cells(0).Style.Alignment = DataGridViewContentAlignment.MiddleLeft
            Case 1
                Dgv_PL.Rows(rw).Cells(1).Value = ""
                Dgv_PL.Rows(rw).Cells(0).Style.Font = Ft11b
                Dgv_PL.Rows(rw).Cells(0).Style.Alignment = DataGridViewContentAlignment.MiddleLeft
            Case 2
                Dgv_PL.Rows(rw).Cells(1).Value = ""
                Dgv_PL.Rows(rw).Cells(0).Style.Font = Ft11b
                Dgv_PL.Rows(rw).Cells(0).Style.Alignment = DataGridViewContentAlignment.MiddleCenter
            Case 3
                Dgv_PL.Rows(rw).Cells(1).Value = amt
                Dgv_PL.Rows(rw).Cells(0).Style.Font = Ft12b
                Dgv_PL.Rows(rw).Cells(0).Style.ForeColor = Color.Orange
                Dgv_PL.Rows(rw).Cells(0).Style.Alignment = DataGridViewContentAlignment.MiddleLeft
        End Select

    End Sub
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If P_Rpt_Balance = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        btn_color()
        Button3.BackColor = Color.LightGray
        Dgv_PL.Visible = False
        Dgv_Tri.Visible = False
        DgvDetails.Visible = False
        Dgv_BS.Visible = True
        pnlTriPs.Visible = False
        Dgv_CF.Visible = False
        pnlCF.Visible = False
        BalanceSheet()
        lblCf.Visible = False
        'sp_BalanceSheetGet   @Store NVARCHAR(50) = NULL,
        '@rKey NVARCHAR(50)
        'AID Int IDENTITY(1, 1) Not NULL,
        'isLeft Int,
        'Description NVARCHAR(200),
        'Amt_m FLOAT,
        'Amt_p FLOAT,
        'Type NVARCHAR(50),
        'ft INT
    End Sub
    Private Sub BalanceSheet()
        Me.Cursor = Cursors.WaitCursor
        'Try
        dt_right.Rows.Clear()
        dt_left.Rows.Clear()
        Dgv_BS.Rows.Clear()
        'Dim dt As DataTable = sp_BalanceSheetGet_dt()
        Dim dt As DataTable = Api_DtTable("http://" & ApiUrl & "/api/RptPro/BalanceSheetGet_dt/" & DbName & "/" & RegKey)
        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
            For i As Integer = 0 To dt.Rows().Count - 1
                With dt.Rows(i)
                    If .Item("isLeft") = 0 Then
                        dt_right.Rows.Add(New Object() { .Item("Description"), Tp(.Item("Amt_p")), .Item("Type"), .Item("ft")})
                    ElseIf .Item("isLeft") = 1 Then
                        dt_left.Rows.Add(New Object() { .Item("Description"), Tp(.Item("Amt_m")), .Item("Type"), .Item("ft")})
                    End If
                End With
            Next
                LoadAll_BS()
                Rpt_Print_Label = "Balance Sheet"
                Rpt_Print_Dgv = Dgv_BS
            End If
        'Catch ex As Exception
        '    MsgBox(ex.Message)
        'End Try
        Me.Cursor = Cursors.Arrow
    End Sub
    Private Sub LoadAll_BS()
        Dim rc As Integer = dt_right.Rows().Count - 1
        Dim lc As Integer = dt_left.Rows.Count - 1
        Dim nf As Font = Ft11
        Dim stCount As Integer = lc
        If rc > lc Then stCount = rc
        For i As Integer = 0 To stCount
            Dim lf_d As String = ""
            Dim lf_a As String = ""
            Dim lf_t As String = ""
            Dim lf_f As String = ""

            Dim rf_d As String = ""
            Dim rf_a As String = ""
            Dim rf_t As String = ""
            Dim rf_f As String = ""
            If i <= lc Then
                lf_d = dt_left.Rows(i).Item("Description")
                lf_a = dt_left.Rows(i).Item("Amt")
                lf_t = dt_left.Rows(i).Item("Type")
                lf_f = dt_left.Rows(i).Item("ft")
            End If

            If i <= rc Then
                rf_d = dt_right.Rows(i).Item("Description")
                rf_a = dt_right.Rows(i).Item("Amt")
                rf_t = dt_right.Rows(i).Item("Type")
                rf_f = dt_right.Rows(i).Item("ft")
            End If
            AssignToBS(lf_d, lf_a, rf_d, rf_a, lf_t, rf_t, lf_f, rf_f)

        Next
    End Sub
    Public Sub AssignToBS(ByVal t1 As String, ByVal amt1 As String, ByVal t2 As String, ByVal amt2 As String,
                           ByVal k1 As String, ByVal k2 As String, ByVal f1 As String, ByVal f2 As String)
        Dgv_BS.Rows.Add()
        Dim rw As Integer = Dgv_BS.Rows.Count - 1
        Dgv_BS.Rows(rw).Cells(0).Value = t1
        Dgv_BS.Rows(rw).Cells(1).Value = amt1
        Dgv_BS.Rows(rw).Cells(2).Value = t2
        Dgv_BS.Rows(rw).Cells(3).Value = amt2
        Dgv_BS.Rows(rw).Cells(4).Value = k1
        Dgv_BS.Rows(rw).Cells(5).Value = k2

        Select Case f1
            Case "1"
                Dgv_BS.Rows(rw).Cells(0).Style.Font = Ft11
            Case "2"
                Dgv_BS.Rows(rw).Cells(0).Style.Font = Ft11b
                Dgv_BS.Rows(rw).Cells(0).Style.BackColor = Color.Gray

                Dgv_BS.Rows(rw).Cells(1).Value = ""
                Dgv_BS.Rows(rw).Cells(1).Style.BackColor = Color.Gray
            Case "3"
                Dgv_BS.Rows(rw).Cells(0).Style.Font = Ft11
                Dgv_BS.Rows(rw).Cells(0).Style.ForeColor = Color.Red
            Case "4"
                Dgv_BS.Rows(rw).Cells(0).Style.Font = Ft14b
                Dgv_BS.Rows(rw).Cells(0).Style.ForeColor = Color.Yellow
                Dgv_BS.Rows(rw).Cells(0).Style.BackColor = Color.Gray

                Dgv_BS.Rows(rw).Cells(1).Style.Font = Ft14b
                Dgv_BS.Rows(rw).Cells(1).Style.ForeColor = Color.Yellow
                Dgv_BS.Rows(rw).Cells(1).Style.BackColor = Color.Gray
        End Select

        Select Case f2
            Case "1"
                Dgv_BS.Rows(rw).Cells(2).Style.Font = Ft11
            Case "2"
                Dgv_BS.Rows(rw).Cells(2).Style.Font = Ft11b
                Dgv_BS.Rows(rw).Cells(2).Style.BackColor = Color.Gray

                Dgv_BS.Rows(rw).Cells(3).Value = ""
                Dgv_BS.Rows(rw).Cells(3).Style.BackColor = Color.Gray
            Case "3"
                Dgv_BS.Rows(rw).Cells(2).Style.Font = Ft11
                Dgv_BS.Rows(rw).Cells(2).Style.ForeColor = Color.Red
            Case "4"
                Dgv_BS.Rows(rw).Cells(2).Style.Font = Ft14b
                Dgv_BS.Rows(rw).Cells(2).Style.ForeColor = Color.Yellow
                Dgv_BS.Rows(rw).Cells(2).Style.BackColor = Color.Gray

                Dgv_BS.Rows(rw).Cells(3).Style.Font = Ft14b
                Dgv_BS.Rows(rw).Cells(3).Style.ForeColor = Color.Yellow
                Dgv_BS.Rows(rw).Cells(3).Style.BackColor = Color.Gray
        End Select
    End Sub
    Private Sub CboSearch_TextChanged(sender As Object, e As EventArgs) Handles CboSearch.TextChanged
        If CboSearch.Text = "ယခုလအတွက်" Then
            cboYear.Visible = False
            Label2.Visible = False
            cboMonth.Visible = False
            cboYearTo.Visible = False
        Else
            cboYear.Visible = True
            Label2.Visible = True
            cboMonth.Visible = True
            cboYearTo.Visible = True
        End If
    End Sub
    Private Sub DetailClick_PL(ByVal cName As String)
        If isMonthly = False Then
            MsgBox("တစ်လအတွင်းရှာသော အချက်အလက်များသာ အသေးစိတ်ကြည့်နိုင်ပါသည်")
            Exit Sub
        End If
        Dim yr As Integer = ChangeNumber(cboYear.Text)
        'Dim dt As String = "" ' " and IDate Between '" & txtSDate.Text & "' and '" & txtEDate.Text & "'"
        Dim stMonth As Date
        Dim curDate As String
        If CboSearch.Text = "ယခုလအတွက်" Then
            stMonth = New Date(Today.Year, Today.Month, 1)   ' လ current ရဲ့ 1ရက်
            curDate = Today.ToString("yyyy-MM-dd")
            'dt = " and IDate Between '" & stMonth & "' and '" & curDate & "'"
        Else
            If CboSearch.SelectedIndex < 0 Then
                MsgBox("Select Month again!")
                Exit Sub
            End If
            stMonth = New Date(yr, CboSearch.SelectedIndex - 1, 1)
            curDate = stMonth.AddMonths(1).AddDays(-1)
            'dt = " and IDate Between '" & stMonth & "' and '" & curDate & "'"
        End If

        'dt = " and IDate Between '" & stMonth & "' and '" & curDate & "'"
        'Dim rw As String = "ROW_NUMBER() OVER(ORDER BY d.IDate ASC) AS Row,"
        'Dim r As String = "ROW_NUMBER() OVER(ORDER BY IDate ASC) AS Row,"
        'Dim st As String = ""
        'Dim st_d As String = ""
        'If cboStore.Text <> "" Then
        '    st = " AND Store = N'" & cboStore.Text & "'"
        '    st_d = " AND d.Store = N'" & cboStore.Text & "'"
        'End If
        ''တစ်ခြားဟာတွေက Details ပါပြီးသားဖြစ်တဲ့ အတွက် မထည့်ထားတာဖြစ်တယ်
        'Dim p_ As String = "FifoPrice"
        'Select Case cboGpType.Text
        '    Case "FIFO"
        '        p_ = "FifoPrice"
        '    Case "Last Price"
        '        p_ = "PPriceLP"
        '    Case "Average"
        '        p_ = "PPrice"
        'End Select
        DgvDetails.Columns(2).Visible = False
        DgvDetails.DataSource = Nothing
        'Select Case cName
        '    Case "SLE"
        '        Dim a As String = "Select " & r & "CONVERT(VARCHAR, IDate, 103) as IDate,'' as VNo,Sum(InAmt + InAmt_b) as Amt from TblBalance Where  rKey = '" & RegKey &
        '            "' and Type ='SLE' and isCrdSale = '0'" & dt & st & " Group By IDate"
        '        ShowDetails(a)

        '    Case "CrdSale"
        '        Dim a As String = "Select " & r & "CONVERT(VARCHAR, IDate, 103) as IDate,'' as VNo,Sum(InAmt + InAmt_b) as Amt from TblBalance Where  rKey = '" & RegKey &
        '            "' and Type ='SLE' and isCrdSale = '1'" & dt & st & " Group By IDate"
        '        ShowDetails(a)

        '    Case "SRA"
        '        Dim Sq_ As String = "Select " & r & "CONVERT(VARCHAR,IDate, 103) as IDate,'' as VNo,Sum(OutAmt + OutAmt_b) as Amt  from TblBalance Where  rKey = '" &
        '            RegKey & "' and Type = 'SRA'" & dt & st & " Group By IDate"
        '        ShowDetails(Sq_)

        '    Case "Tax" 'New
        '        Dim Sq_ As String = "Select " & r & "CONVERT(VARCHAR,IDate, 103) as IDate,'' as VNo, ISNULL(SUM(Tax * Qty),0) as Amt  from TblSale Where  rKey = '" &
        '            RegKey & "' and isFOC = 0 AND isReturn = 0" & dt & st & " Group By IDate"
        '        ShowDetails(Sq_)

        '    Case "StkValue" 'New
        '        Dim Sq_ As String = "Select " & r & "CONVERT(VARCHAR,IDate, 103) as IDate,'' as VNo,ISNULL(SUM(" & p_ & " * Qty),0) as Amt  from TblSale Where  rKey = '" &
        '            RegKey & "' and isFOC = 0 AND isReturn = 0" & dt & st & " Group By IDate"
        '        ShowDetails(Sq_)

        '    Case "DmgValue" 'New
        '        Dim Sq_ As String = "Select " & r & "CONVERT(VARCHAR,IDate, 103) as IDate,'' as VNo,ISNULL(SUM(" & p_ & " * Qty),0) as Amt  from TblUsgDmg Where  rKey = '" &
        '            RegKey & "' AND U_Std = 2" & dt & st & " Group By IDate"
        '        ShowDetails(Sq_)

        '    Case "UsgValue" 'New
        '        Dim Sq_ As String = "Select " & r & "CONVERT(VARCHAR,IDate, 103) as IDate,'' as VNo,ISNULL(SUM(" & p_ & " * Qty),0) as Amt  from TblUsgDmg Where  rKey = '" &
        '            RegKey & "' AND U_Std = 1" & dt & st & " Group By IDate"
        '        ShowDetails(Sq_)

        '    Case "FOC" 'New
        '        Dim Sq_ As String = "Select " & r & "CONVERT(VARCHAR,IDate, 103) as IDate,'' as VNo,ISNULL(SUM(" & p_ & " * Qty),0) as Amt  from TblSale Where  rKey = '" &
        '            RegKey & "' and isFOC = 0 AND isReturn = 0" & dt & st & " Group By IDate"
        '        ShowDetails(Sq_)
        'End Select
        Try
            Me.Cursor = Cursors.WaitCursor
            'Dim dt As DataTable
            Dim Sto As String = "Nothing"
            If (cboStore.Text <> "") Then Sto = cboStore.Text
            Dim ST_month As String = stMonth.ToString("yyyy-MM-dd")
            'dt = Api_DtTable("http://" & ApiUrl & "/api/RptPro/DetailClick_PL/" & DbName & "/" & Sto & "/" & cName.Replace("/", "^") & "/" & RegKey & "/" & ST_month & "/" & curDate)

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("cboStore") = Sto
            jsonObject("cboGpType") = cboGpType.Text
            jsonObject("cName") = cName
            jsonObject("stMonth") = ST_month
            jsonObject("curDate") = curDate
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("RptPro/DetailClick_PL_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            With DgvDetails
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 4
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "VNo"
                    .Columns(3).DataPropertyName = "Amt"
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                End If
            End With

        Catch ex As Exception
            MsgBox("Error: " & ex.Message)

        End Try
        Me.Cursor = Cursors.Arrow
    End Sub
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If P_Rpt_CF = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If

        btn_color()
        Button4.BackColor = Color.LightGray
        Dgv_PL.Visible = False
        Dgv_Tri.Visible = False
        DgvDetails.Visible = False
        Dgv_BS.Visible = False
        pnlTriPs.Visible = False
        Dgv_CF.Visible = True
        pnlCF.Visible = True
        lblCf.Visible = True
    End Sub

    Public Sub Cal_CashFlow()

        Dgv_CF.Rows.Clear()
        If cboMonth_CF.Text = "" Then
            MsgBox("Select Starting Month")
            Exit Sub
        End If
        If cboYear_CF.Text = "" Then
            MsgBox("Select Starting Year")
            Exit Sub
        End If
        Dim m As Integer = cboMonth_CF.SelectedIndex + 1
        Dim y_ As Integer = ChangeNumber(cboYear_CF.Text)

        Dim To_m As Integer = cboMonthTo_CF.SelectedIndex + 1
        Dim To_y As Integer = ChangeNumber(cboYearTo_CF.Text)
        Me.Cursor = Cursors.WaitCursor
        Try
            dt_right.Rows.Clear()
            dt_left.Rows.Clear()
            Dgv_BS.Rows.Clear()
            'Dim dt As DataTable = Api_DtTable("http://" & ApiUrl & "/api/RptPro/Cal_CashFlow/" & DbName & "/" & RegKey & "/" & y_ & "/" & m & "/" & To_y & "/" & To_m)

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("yr") = y_
            jsonObject("mth") = m
            jsonObject("toYr") = To_y
            jsonObject("toMth") = To_m
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("RptPro/Cal_CashFlow_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                For i As Integer = 0 To dt.Rows().Count - 1
                    With dt.Rows(i)
                        AssignToCF(.Item("YM"), Tp(.Item("Opening")), Tp(.Item("Inflow")), Tp(.Item("Outflow")), Tp(.Item("Closing")), .Item("MthPos"), .Item("YrPos"))
                    End With
                Next
                '  LoadAll_BS() မလိုဘူးထင်လို့ ပိတ်ထား
                Rpt_Print_Label = "Cash Flow"
                Rpt_Print_Dgv = Dgv_CF
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        Me.Cursor = Cursors.Arrow

    End Sub

    Public Sub AssignToCF(ByVal Mth As String, ByVal Op As String, ByVal InF As String, ByVal OutF As String, ByVal Cl As String, ByVal m_pos As Integer, ByVal y_pos As Integer)
        Dgv_CF.Rows.Add()
        Dim rw As Integer = Dgv_CF.Rows.Count - 1
        Dgv_CF.Rows(rw).Cells(0).Value = Mth
        Dgv_CF.Rows(rw).Cells(1).Value = Op
        Dgv_CF.Rows(rw).Cells(2).Value = InF
        Dgv_CF.Rows(rw).Cells(3).Value = OutF
        Dgv_CF.Rows(rw).Cells(4).Value = Cl
        Dgv_CF.Rows(rw).Cells(5).Value = m_pos
        Dgv_CF.Rows(rw).Cells(6).Value = y_pos
        If ChangeNumber(Cl) < 0 Then
            Dgv_CF.Rows(rw).Cells(4).Style.BackColor = Color.Red
        End If

        'Dim click_M As Integer = Dgv_CF.CurrentRow.Cells(5).Value
        'Dim click_Yr As Integer = Dgv_CF.CurrentRow.Cells(6).Value
        Dim Now_m As Integer = Today.Month
        Dim Now_y As Integer = Today.Year
        If (m_pos >= Now_m And y_pos = Now_y) Or (y_pos > Now_y) Then
            Dgv_CF.Rows(rw).DefaultCellStyle.BackColor = Color.LightGray
        End If
        'Select Case f1
        '    Case 0
        '        Dgv_PL.Rows(rw).Cells(1).Value = amt
        '        Dgv_PL.Rows(rw).Cells(0).Style.Font = Ft11
        '        Dgv_PL.Rows(rw).Cells(0).Style.Alignment = DataGridViewContentAlignment.MiddleLeft
        '    Case 1
        '        Dgv_PL.Rows(rw).Cells(1).Value = ""
        '        Dgv_PL.Rows(rw).Cells(0).Style.Font = Ft11b
        '        Dgv_PL.Rows(rw).Cells(0).Style.Alignment = DataGridViewContentAlignment.MiddleLeft
        '    Case 2
        '        Dgv_PL.Rows(rw).Cells(1).Value = ""
        '        Dgv_PL.Rows(rw).Cells(0).Style.Font = Ft11b
        '        Dgv_PL.Rows(rw).Cells(0).Style.Alignment = DataGridViewContentAlignment.MiddleCenter
        '    Case 3
        '        Dgv_PL.Rows(rw).Cells(1).Value = amt
        '        Dgv_PL.Rows(rw).Cells(0).Style.Font = Ft12b
        '        Dgv_PL.Rows(rw).Cells(0).Style.ForeColor = Color.Orange
        '        Dgv_PL.Rows(rw).Cells(0).Style.Alignment = DataGridViewContentAlignment.MiddleLeft
        'End Select

    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        Cal_CashFlow()
    End Sub
End Class
