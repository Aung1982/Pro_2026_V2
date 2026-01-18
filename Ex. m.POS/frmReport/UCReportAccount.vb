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
        Button5.Visible = False
        Button6.Visible = False
        Button7.Visible = False
        isMonthly = False
        cboStore.DataSource = Store_Table
        cboStore.DisplayMember = "Store"
        cboStore.Text = LoginStore
        btn_color()
        AddTiral()
        Button8.Visible = False

        cboGpType.Visible = False
        pnlTriPs.Visible = True
        Dgv_Tri.Visible = True
        Dgv_PL.Visible = False
        DgvDetails.Visible = True
        Dgv_BS.Visible = False
        Dgv_CF.Visible = False
        pnlCF.Visible = False
        PnlBS.Visible = False
        Button1.BackColor = Color.LightGray
        CboFromMonth.SelectedIndex = 0
        cboYear.Items.Clear()
        cboYearTo.Items.Clear()
        cboYearTo.Items.Add("")
        cboYear_CF.Items.Clear()
        cboYear_CF.Items.Add("2024")
        cboYearTo_CF.Items.Clear()
        cboBSYear.Items.Clear()

        For i As Integer = 2025 To Today.Year
            cboYear.Items.Add(i.ToString)
            cboYearTo.Items.Add(i.ToString)
            cboYear_CF.Items.Add(i.ToString)
            cboYearTo_CF.Items.Add(i.ToString)
            cboBSYear.Items.Add(i.ToString)
        Next
        cboYear.SelectedIndex = 0
        cboYearTo.SelectedIndex = 0
        cboBSYear.SelectedIndex = 0

        cboGpType.Enabled = True
        cboGpType.SelectedIndex = St_GpCalculationType
        cboMonth_CF.SelectedIndex = 0
        cboYear_CF.SelectedIndex = 0
        cboYearTo_CF.SelectedIndex = cboYearTo_CF.Items.Count - 1
        cboMonthTo_CF.SelectedIndex = 11


        cboBSYear.Visible = False
        cboBSMonth.Visible = False
        lblBs.Visible = False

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

        Details.Visible = False

        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("Inflow ထည့်ရန်", Nothing, New EventHandler(AddressOf Add_NewIn))
        MenuStrip1.Items.Add("Outflow ထည့်ရန်", Nothing, New EventHandler(AddressOf Add_NewOut))
        MenuStrip1.Hide()
    End Sub
    'Private Sub DgvBS_CellContentClick(sender As System.Object, e As DataGridViewCellEventArgs) Handles DgvBS.CellContentClick
    Private Sub DgvBS_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DgvBS.CellDoubleClick
        Me.Cursor = Cursors.WaitCursor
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
            MsgBox(ex.Message)
        End Try
        Me.Cursor = Cursors.Arrow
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
            Case "PersonalDraw"
                Return True
            Case "Non_Current_Assets_Opening"
                Return True
                'Case "TaxesPayable"
                '    Return True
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

            Details.Columns(1).DefaultCellStyle.Format = "N2"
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

            Details.Columns(1).DefaultCellStyle.Format = "N0"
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

            Select Case True
                Case Dgv_Tri.Visible
                    'If Dgv_Tri.Visible = True Then
                    If CboFromMonth.Text = "ယခုလအတွက်" Then
                        isMonthly = True
                        'lblSearch.Text = "Tiral: " & CboFromMonth.Text
                        Dim stMonth As String = New Date(Today.Year, Today.Month, 1)   ' လ current ရဲ့ 1ရက်
                        Dim curDate As String = Today.ToString("yyyy-MM-dd")         ' လက်ရှိ Date အပြည့်
                        Dim st = ""
                        If (cboStore.Text <> "") Then st = cboStore.Text
                        Dim stDate As String = stMonth.Replace("/", "-")
                        Dim edDate As String = curDate.Replace("/", "-")
                        'Dim dt As DataTable = Api_DtTable("http://" & ApiUrl & "/api/Cash/getLedger_SP_dt/" & DbName & "/" & CboSearch.Text & "/" & st & "/" & RegKey & "/" & 0 & "/" & stDate & "/" & edDate)

                        Dim jsonObject As New JObject()
                        jsonObject("RegKey") = RegKey
                        jsonObject("cboDate") = CboFromMonth.Text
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
                        Dim Total_Income As Double = 0
                        Dim Total_Outcome As Double = 0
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
                                        Total_Income += .Item("Amt_m")
                                        Total_Outcome += .Item("Amt_p")
                                    ElseIf .Item("ft") = 1 Then
                                        AddRow(.Item("Description"), "", "", "", Ft11b)
                                    End If
                                End With
                            Next

                            LoadToDgv()
                            AssignToRow("TOTAL", Total_Income, Total_Outcome, "", Ft12b)
                            Rpt_Print_Label = "Tiral Balance (" & CboFromMonth.Text & ")"
                            Rpt_Print_Dgv = Dgv_Tri
                            Me.Cursor = Cursors.Arrow
                        End If
                    Else
                        'If CboSearch.SelectedIndex < 0 Then
                        '    MsgBox("Select Month again!")
                        '    Exit Sub
                        'End If
                        If CboFromMonth.Text = "" Then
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
                        If CboFromMonth.Text = "" Then 'Yearly Search
                            'lblSearch.Text = "Tiral: " & cboYear.Text & " နှစ်အတွက်"
                            stMth_m = New Date(yr, 1, 1)
                            edMth_m = New Date(yr, 12, 31)
                        ElseIf cboMonth.Text <> "" And cboYearTo.Text <> "" Then
                            'lblSearch.Text = "Tiral: " & CboFromMonth.Text & "/ " & cboYear.Text & " မှ " & cboMonth.Text & "/ " & cboYearTo.Text & " အထိ"
                            Dim yrTo As Integer = ChangeNumber(cboYearTo.Text)
                            stMth_m = New Date(yr, CboFromMonth.SelectedIndex - 1, 1)
                            Dim endM As Date = New Date(yr, cboMonth.SelectedIndex, 1)
                            edMth_m = endM.AddMonths(1).AddDays(-1)
                        ElseIf CboFromMonth.Text <> "" Then
                            isMonthly = True
                            'lblSearch.Text = "Tiral: " & CboFromMonth.Text & "/ " & cboYear.Text & " အတွက်"
                            Dim stMth As Date = New Date(yr, CboFromMonth.SelectedIndex - 1, 1)   ' လ current ရဲ့ 1ရက်
                            stMonth = stMth.AddMonths(1).AddDays(-1)
                        End If

                        Dim StMMonth As String = stMth_m.ToString("yyyy-MM-dd")
                        Dim EdMMonth As String = edMth_m.ToString("yyyy-MM-dd")
                        Dim st As String = "Nothing"
                        If cboStore.Text <> "" Then st = cboStore.Text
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
                            Me.Cursor = Cursors.Arrow
                        End If
                    End If
                Case Dgv_PL.Visible
                    ProfitLoss()
                    Me.Cursor = Cursors.Arrow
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
    'Private Sub Dgv_Tri_CellContentClick(sender As System.Object, e As DataGridViewCellEventArgs) Handles DgvTri.CellContentClick
    Private Sub DgvTri_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DgvTri.CellDoubleClick
        Me.Cursor = Cursors.WaitCursor
        Try
            Dim senderGrid = DirectCast(sender, DataGridView)
            If TypeOf senderGrid.Columns(e.ColumnIndex) Is DataGridViewTextBoxColumn AndAlso
            e.RowIndex >= 0 Then
                Dim chk As String = Dgv_Tri.CurrentRow.Cells(3).Value.ToString
                If e.ColumnIndex = 0 Then
                    'Label1.Text = "Details: " & Dgv_Tri.CurrentRow.Cells(0).Value.ToString
                    DetailClick(chk, Dgv_Tri.CurrentRow.Cells(0).Value.ToString)
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        Me.Cursor = Cursors.Arrow
    End Sub
    'Private Sub Dgv_PL_CellContentClick(sender As System.Object, e As DataGridViewCellEventArgs) Handles DgvPL.CellContentClick
    Private Sub DgvPL_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DgvPL.CellDoubleClick
        Me.Cursor = Cursors.WaitCursor
        Try
            Dim senderGrid = DirectCast(sender, DataGridView)
            If TypeOf senderGrid.Columns(e.ColumnIndex) Is DataGridViewTextBoxColumn AndAlso
            e.RowIndex >= 0 Then
                Dim chk As String = Dgv_PL.CurrentRow.Cells(2).Value.ToString
                If e.ColumnIndex = 0 Then
                    'Label1.Text = "Details: " & Dgv_PL.CurrentRow.Cells(0).Value.ToString
                    DetailClick_PL(chk, Dgv_PL.CurrentRow.Cells(0).Value.ToString)
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        Me.Cursor = Cursors.Arrow
    End Sub
    Private Sub DetailClick(ByVal cName As String, ByVal title_ As String)
        If isMonthly = False Then
            MsgBox("ယခုလအတွင်းရှာသော အချက်အလက်များသာ အသေးစိတ်ကြည့်နိုင်ပါသည်")
            Exit Sub
        End If
        '"CAOpening", 
        Select Case cName
            Case "SLE", "CrdSale", "CInByAmt", "CInSaYan", "CInCODYa", "CInYaYanShiYa", "SInSaYanBack", "SInYaYanShiYa", "OthInKyoYa", "OthInBnk", "OthInGenYa",
                 "PrepaidRecv", "TrIn", "PRA", "PUR", "CrdPUR", "COutPayYanShiPay", "COutSaYanBack", "SOutByAmt", "SOutSaYanPay", "SOutPayYanShiPay", "SOutConsg", "OthOutKyoAmt",
                 "SOutBankAmt", "SRA", "VC§", "OutSyFixed", "OutFxAsst", "OutFxAsstConPaid", "PrepaidExp", "PD§", "TrOut", "Expense§",
                 "SOutBankAmtAtoe", "OthOutPayForTax", "CapitalIn"
            Case Else
                MsgBox("ဒီခေါင်းစဉ်ကို အသေးစိတ်ကြည့်မရပါ")
                Exit Sub
        End Select
        Dim yr As Integer = ChangeNumber(cboYear.Text)
        'Dim dt As String = "" ' " and IDate Between '" & txtSDate.Text & "' and '" & txtEDate.Text & "'"
        Dim stMonth As Date
        Dim curDate As String
        If CboFromMonth.Text = "ယခုလအတွက်" Then
            stMonth = New Date(Today.Year, Today.Month, 1)   ' လ current ရဲ့ 1ရက်
            curDate = Today.ToString("yyyy-MM-dd")
            'dt = " and IDate Between '" & stMonth & "' and '" & curDate & "'"
        Else
            If CboFromMonth.SelectedIndex < 0 Then
                MsgBox("Select Month again!")
                Exit Sub
            End If
            stMonth = New Date(yr, CboFromMonth.SelectedIndex - 1, 1)
            curDate = stMonth.AddMonths(1).AddDays(-1)
            'dt = " and IDate Between '" & stMonth & "' and '" & curDate & "'"
        End If

        DgvDetails.Columns(2).Visible = True
        DgvDetails.DataSource = Nothing

        Try
            Me.Cursor = Cursors.WaitCursor
            'Dim dt As DataTable
            Dim Sto As String = "Nothing"
            If (cboStore.Text <> "") Then Sto = cboStore.Text
            Dim StMMonth As String = stMonth.ToString("yyyy-MM-dd")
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
                    '(d.OutAmt + d.OutAmt_b) AS Amt2
                    If cName = "CInByAmt" Then
                        Dim rR1 As Double = dt.Compute("SUM(Amt2)", "")
                        Dim Rw As DataRow = dt.NewRow
                        Rw("VNo") = "ပြင်ဆင်ခြင်းမှ ပြန်အမ်းငွေများ (-)"
                        Rw("Amt") = rR1
                        dt.Rows.Add(Rw)
                    End If

                    If cName = "SOutByAmt" Then  '(d.OutAmt + d.OutAmt_b) AS Amt2
                        Dim rR1 As Double = dt.Compute("SUM(Amt2)", "")
                        Dim Rw As DataRow = dt.NewRow
                        Rw("VNo") = "ပြင်ဆင်ခြင်းမှ ပြန်ဝင်ငွေများ (-)"
                        Rw("Amt") = rR1
                        dt.Rows.Add(Rw)
                    End If

                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    .Columns(2).HeaderText = title_
                End If
            End With

        Catch ex As Exception
            MsgBox("Error: " & ex.Message)

        End Try
        Me.Cursor = Cursors.Arrow
    End Sub


    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Button8.Visible = False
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
        Details.Visible = False
        Dgv_BS.Visible = False
        pnlTriPs.Visible = True
        cboGpType.Visible = False
        Dgv_CF.Visible = False
        pnlCF.Visible = False
        DgvDetails.DataSource = Nothing
        PnlBS.Visible = False
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Button8.Visible = False
        If P_Rpt_PL = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        Button5.Visible = True
        Button6.Visible = True
        Button7.Visible = True
        AddPL()
        btn_color()
        Button2.BackColor = Color.LightGray
        Dgv_PL.Visible = True
        Dgv_Tri.Visible = False
        DgvDetails.Visible = True
        Dgv_BS.Visible = False
        Details.Visible = False
        pnlTriPs.Visible = True
        cboGpType.Visible = True
        Dgv_CF.Visible = False
        pnlCF.Visible = False
        DgvDetails.DataSource = Nothing
        PnlBS.Visible = False
    End Sub
    Private Sub AddTiral()
        CboFromMonth.Items.Clear()
        CboFromMonth.Items.Add("")
        CboFromMonth.Items.Add("ယခုလအတွက်")
        CboFromMonth.Items.Add("January")
        CboFromMonth.Items.Add("February")
        CboFromMonth.Items.Add("March")
        CboFromMonth.Items.Add("April")
        CboFromMonth.Items.Add("May")
        CboFromMonth.Items.Add("June")
        CboFromMonth.Items.Add("July")
        CboFromMonth.Items.Add("August")
        CboFromMonth.Items.Add("September")
        CboFromMonth.Items.Add("October")
        CboFromMonth.Items.Add("November")
        CboFromMonth.Items.Add("December")
    End Sub
    Private Sub AddPL()
        CboFromMonth.Items.Clear()
        CboFromMonth.Items.Add("")
        CboFromMonth.Items.Add("January")
        CboFromMonth.Items.Add("February")
        CboFromMonth.Items.Add("March")
        CboFromMonth.Items.Add("April")
        CboFromMonth.Items.Add("May")
        CboFromMonth.Items.Add("June")
        CboFromMonth.Items.Add("July")
        CboFromMonth.Items.Add("August")
        CboFromMonth.Items.Add("September")
        CboFromMonth.Items.Add("October")
        CboFromMonth.Items.Add("November")
        CboFromMonth.Items.Add("December")
    End Sub

    Private Sub ProfitLoss()
        isMonthly = False
        Dgv_PL.Rows.Clear()
        If cboYear.Text = "" Then
            MsgBox("Select Year again!")
            Exit Sub
        End If
        If St_GpCalculationType = 3 And cboGpType.SelectedIndex = 2 Then
            MsgBox("FIFO ဖြင့်ရှာမရပါ။")
            Exit Sub
        End If
        If St_GpCalculationType = 2 And cboGpType.SelectedIndex = 3 Then
            MsgBox("LIFO ဖြင့်ရှာမရပါ။")
            Exit Sub
        End If
        Dim yr As Integer = ChangeNumber(cboYear.Text)
        Dim dt_ft As String = ""
        Dim stMth_m As Date
        Dim edMth_m As Date
        Dim stMonth As String = "0"
        If CboFromMonth.Text = "" Then 'Yearly Search ok
            'lblSearch.Text = "Tiral: " & cboYear.Text & " နှစ်အတွက်"
            stMth_m = New Date(yr, 1, 1)
            edMth_m = New Date(yr, 12, 31)
        ElseIf cboMonth.Text <> "" And cboYearTo.Text <> "" Then ' Month to Month
            'lblSearch.Text = "Tiral: " & CboFromMonth.Text & "/ " & cboYear.Text & " မှ " & cboMonth.Text & "/ " & cboYearTo.Text & " အထိ"
            Dim yrTo As Integer = ChangeNumber(cboYearTo.Text)
            stMth_m = New Date(yr, CboFromMonth.SelectedIndex, 1)
            Dim endM As Date = New Date(yr, cboMonth.SelectedIndex, 1)
            edMth_m = endM.AddMonths(1).AddDays(-1)
        ElseIf CboFromMonth.Text <> "" Then 'Monthly
            isMonthly = True
            'lblSearch.Text = "Tiral: " & CboFromMonth.Text & "/ " & cboYear.Text & " အတွက်"
            Dim stMth As Date = New Date(yr, CboFromMonth.SelectedIndex, 1)   ' လ current ရဲ့ 1ရက်
            stMonth = stMth.AddMonths(1).AddDays(-1)
            stMth_m = stMth
            edMth_m = stMonth
        End If

        Dim St_Mth As String = stMth_m.ToString("yyyy-MM-dd")
        Dim Ed_Mth As String = edMth_m.ToString("yyyy-MM-dd")
        Dim st As String = "Nothing"
        If cboStore.Text <> "" Then st = cboStore.Text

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
        Details.Visible = True
        Dgv_BS.Visible = True
        pnlTriPs.Visible = False
        Dgv_CF.Visible = False
        pnlCF.Visible = False
        PnlBS.Visible = True
        cboBSType.SelectedIndex = 0
        Button8.Visible = True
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


    Private Sub CboSearch_TextChanged(sender As Object, e As EventArgs) Handles CboFromMonth.TextChanged
        If CboFromMonth.Text = "ယခုလအတွက်" Then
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
    Private Sub DetailClick_PL(ByVal cName As String, ByVal title_ As String)
        Select Case cName
            Case "SLE", "CrdSale", "SRA", "Tax", "StkValue", "DmgValue", "UsgValue", "FOC", "SOutBankAmtAtoe"
                Exit Select
            Case Else
                MsgBox("ဒီ ခေါင်းစဉ်အား အသေးစိတ်ကြည့်မရပါ")
                Exit Sub
        End Select
        If isMonthly = False Then
            MsgBox("တစ်လအတွင်းရှာသော အချက်အလက်များသာ အသေးစိတ်ကြည့်နိုင်ပါသည်")
            Exit Sub
        End If
        Dim yr As Integer = ChangeNumber(cboYear.Text)
        Dim stMonth As Date
        Dim curDate As String
        If CboFromMonth.SelectedIndex < 0 Then
            MsgBox("Select Month again!")
            Exit Sub
        End If
        stMonth = New Date(yr, CboFromMonth.SelectedIndex, 1)
        curDate = stMonth.AddMonths(1).AddDays(-1).ToString("yyyy-MM-dd")

        DgvDetails.Columns(2).Visible = False
        DgvDetails.DataSource = Nothing

        Try
            Me.Cursor = Cursors.WaitCursor
            Dim Sto As String = "Nothing"
            If (cboStore.Text <> "") Then Sto = cboStore.Text
            Dim ST_month As String = stMonth.ToString("yyyy-MM-dd")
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
                    .Columns(1).HeaderText = title_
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
        PnlBS.Visible = False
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

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Try
            Dim jsonObject As New JObject()
            jsonObject("rKey") = RegKey
            jsonObject("Store") = cboStore.Text
            Dim rtn As String = ""
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("RptPro/sp_ProfitLossInsertMonthly", jsonToSend)
            If api.Success Then
                rtn = api.val_1
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            If rtn = "Success" Then
                MsgBox("Profit and Loss for " & cboStore.Text & "  Complete!")
            Else
                MsgBox(rtn)
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        FrmRptForCheckGP.ShowDialog()
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        ProfitLoss_Test()
    End Sub
    Private Sub ProfitLoss_Test()
        isMonthly = True
        Dgv_PL.Rows.Clear()
        If cboYear.Text = "" Then
            MsgBox("Select Year again!")
            Exit Sub
        End If
        Dim yr As Integer = ChangeNumber(cboYear.Text)
        Dim dt_ft As String = ""
        Dim stMth_m As Date = LoginDate
        Dim edMth_m As Date = LoginDate
        Dim stMonth As String = LoginDate.ToString("yyyy-MM-dd")


        Dim St_Mth As String = stMth_m.ToString("yyyy-MM-dd")
        Dim Ed_Mth As String = edMth_m.ToString("yyyy-MM-dd")
        Dim st As String = "Nothing"
        If cboStore.Text <> "" Then st = cboStore.Text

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

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        'အားလုံး
        'Custom
        'Budget Year
        'Select Case cboBSType.SelectedIndex
        '    Case 0
        '    Case 1
        '    Case 2
        'End Select
        BalanceSheet("0")
    End Sub
    Private Sub BalanceSheet(ByVal BgY As String)
        If cboBSType.SelectedIndex < 0 Then
            MsgBox("Select Balance Sheet Type!")
            Exit Sub
        End If
        If cboBSType.SelectedIndex = 1 Then
            If cboBSMonth.SelectedIndex < 0 Then
                MsgBox("Select Month!")
                Exit Sub
            End If

            If cboBSYear.Text = "" Then
                MsgBox("Select Year!")
                Exit Sub
            End If
        End If
        If cboBSType.SelectedIndex = 2 Then
            If cboBSMonth.Text = "" Then
                MsgBox("Budget date အတွက် data မရှိသေးပါ။")
                Exit Sub
            End If
        End If
        Me.Cursor = Cursors.WaitCursor
        'Try
        dt_right.Rows.Clear()
        dt_left.Rows.Clear()
        Dgv_BS.Rows.Clear()
        'New Here
        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("BsYear") = cboBSYear.Text
        jsonObject("BsMonth") = CStr(cboBSMonth.SelectedIndex + 1)
        jsonObject("BsType") = cboBSType.SelectedIndex.ToString
        jsonObject("isBudgetYear") = BgY
        jsonObject("BgdDate") = cboBSMonth.Text
        Dim jsonToSend As String = jsonObject.ToString()
        Dim dt As DataTable
        Dim api As ApiResult = PostJsonToApi_DT("RptPro/BalanceSheetGet_dt_2", jsonToSend)
        If api.Success Then
            dt = api.Table
        Else
            MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
            Exit Sub
        End If
        'End New
        'Dim dt As DataTable = Api_DtTable("http://" & ApiUrl & "/api/RptPro/BalanceSheetGet_dt/" & DbName & "/" & RegKey & "/" & cboBSType.SelectedIndex.ToString)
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

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        BalanceSheet("1")
    End Sub

    Private Sub cboBSType_DropDownClosed(sender As Object, e As EventArgs) Handles cboBSType.DropDownClosed
        'အားလုံး
        'Custom
        'Budget Year
        Select Case cboBSType.SelectedIndex
            Case 0
                cboBSYear.Visible = False
                cboBSMonth.Visible = False
                lblBs.Visible = False
            Case 1
                cboBSYear.Visible = True
                cboBSMonth.Visible = True
                lblBs.Visible = True
                AddBSMonth()
            Case 2
                AddBS_BgYr()
                cboBSYear.Visible = False
                cboBSMonth.Visible = True
                lblBs.Visible = False
        End Select
    End Sub

    Private Sub AddBSMonth()
        cboBSMonth.Items.Clear()
        cboBSMonth.Items.Add("January")
        cboBSMonth.Items.Add("February")
        cboBSMonth.Items.Add("March")
        cboBSMonth.Items.Add("April")
        cboBSMonth.Items.Add("May")
        cboBSMonth.Items.Add("June")
        cboBSMonth.Items.Add("July")
        cboBSMonth.Items.Add("August")
        cboBSMonth.Items.Add("September")
        cboBSMonth.Items.Add("October")
        cboBSMonth.Items.Add("November")
        cboBSMonth.Items.Add("December")
    End Sub
    Private Sub AddBS_BgYr()
        Try
            cboBSMonth.Items.Clear()
            For i As Integer = 0 To BS_SaveDate_Table.Rows.Count - 1
                cboBSMonth.Items.Add(BS_SaveDate_Table.Rows(i).Item("IDate").ToString)
            Next
        Catch ex As Exception

        End Try
    End Sub
End Class
