Imports System.Threading
Imports Newtonsoft.Json.Linq
Imports Spire.Pdf.Exporting.XPS.Schema

Public Class UCReportAccount
    Dim U As UCReportAccount
    Dim AddCtrlStd As Boolean
    Dim Dgv_Tri As DataGridView
    Dim Dgv_PL As DataGridView
    Dim Dgv_BS, Dgv_Ratio As DataGridView
    Dim dt_ As DataTable = New DataTable()

    Dim dt_left As DataTable = New DataTable()
    Dim dt_right As DataTable = New DataTable()
    'Private isMonthly As Boolean
    Public Sub New()
        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
            'Throw New Exception("UCRegisterItem must be created on STA thread")
            Exit Sub
        End If
        InitializeComponent()
        U = Me
    End Sub
    Private Sub UIColor()
        btnBS.ForeColor = Color.FromArgb(125, 125, 125)
        btnCF.ForeColor = Color.FromArgb(125, 125, 125)
        btnPL.ForeColor = Color.FromArgb(125, 125, 125)
        btnRatio.ForeColor = Color.FromArgb(125, 125, 125)

        btnBS.BackColor = Color.White
        btnCF.BackColor = Color.White
        btnPL.BackColor = Color.White
        btnRatio.BackColor = Color.White
    End Sub
    Public Sub LoadIni()
        UIColor()

        btnPL.BackColor = Color.FromArgb(125, 125, 125)
        btnPL.ForeColor = Color.White

        Button5.Visible = False
        Button6.Visible = False

        cboStore.DataSource = Store_Table_with_All
        cboStore.DisplayMember = "Store"
        cboStore.Text = LoginStore

        AddTiral()
        pnlTriPs.Visible = True
        pnlCF.Visible = False

        pnlPL.Visible = True
        pnlBalanceSheet.Visible = False

        PnlBS.Visible = False

        cboYear.Items.Clear()
        cboYearTo.Items.Clear()
        cboYearTo.Items.Add("")
        cboBSYear.Items.Clear()

        cboYear.Items.Add("2020")
        cboYearTo.Items.Add("2020")

        cboYear.Items.Add("2021")
        cboYearTo.Items.Add("2021")

        For i As Integer = 2025 To Today.Year
            cboYear.Items.Add(i.ToString)
            cboYearTo.Items.Add(i.ToString)
            cboBSYear.Items.Add(i.ToString)
        Next
        cboYear.SelectedIndex = 0
        cboYearTo.SelectedIndex = 0
        Try
            cboBSYear.SelectedIndex = cboBSYear.Items.Count - 1
            cboBSMonth.SelectedIndex = Today.Month '- 1
            CboFromMonth.SelectedIndex = Today.Month '1
            cboYear.SelectedIndex = cboBSYear.Items.Count - 1
        Catch ex As Exception

        End Try

        CtrlAdd()
        If dt_.Columns.Count = 0 Then
            dt_.Columns.AddRange(New DataColumn() {
                     New DataColumn("No", GetType(String)),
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
        PictureBox1.Focus()
        cboGpType.SelectedIndex = 0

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
        DesignDGV(DgvPL)
        DesignDGV(DgvBS)
        DesignDGV(DgvRatio)
        Dgv_Tri = Me.DgvTri
        Dgv_PL = Me.DgvPL
        Dgv_BS = Me.DgvBS
        Dgv_Ratio = Me.DgvRatio
    End Sub

    Private Sub DgvMoney()
        If x_VrInPoint = True Then
            Dgv_BS.Columns(1).DefaultCellStyle.Format = "N2"
            Dgv_BS.Columns(3).DefaultCellStyle.Format = "N2"

            Dgv_PL.Columns(1).DefaultCellStyle.Format = "N2"

            Dgv_Tri.Columns(1).DefaultCellStyle.Format = "N2"
            Dgv_Tri.Columns(2).DefaultCellStyle.Format = "N2"
        Else

            Dgv_BS.Columns(1).DefaultCellStyle.Format = "N0"
            Dgv_BS.Columns(3).DefaultCellStyle.Format = "N0"

            Dgv_PL.Columns(1).DefaultCellStyle.Format = "N0"

            Dgv_Tri.Columns(1).DefaultCellStyle.Format = "N0"
            Dgv_Tri.Columns(2).DefaultCellStyle.Format = "N0"
        End If
    End Sub

    Private Async Sub PictureBox4_Click(sender As Object, e As EventArgs) Handles PictureBox3.Click
        Try
            If pnlCF.Visible = True Then 'ဒီမှာ CF ရေးရန်
                lblTriOpening.Text = "0"
                lblTriClosing.Text = "0"
                lblTriInTotal.Text = "0"
                lblTriOutTotal.Text = "0"
                'isMonthly = False
                Dgv_BS.Rows.Clear()
                Dgv_Tri.Rows.Clear()
                DgvTri.Rows.Clear()
                dt_.Rows.Clear()
                Dim edDate As String = ""
                Dim stDate As String = ""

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
                'Dim st = ""
                'If (cboStore.Text <> "") Then st = cboStore.Text
                Dim jsonObject As New JObject()
                jsonObject("RegKey") = RegKey
                jsonObject("st_Year") = CInt(ChangeNumber(cboYear.Text))
                jsonObject("st_Month") = CboFromMonth.SelectedIndex
                jsonObject("ed_Year") = CInt(ChangeNumber(cboYearTo.Text))
                jsonObject("ed_Month") = cboMonth.SelectedIndex
                Dim jsonToSend As String = jsonObject.ToString()
                Dim dt As DataTable
                Me.Cursor = Cursors.WaitCursor
                Dim api As ApiResult = Await PostJsonToApi_DT("RptPro/get_Calculate_CF", jsonToSend)
                Me.Cursor = Cursors.Arrow
                If api.Success Then
                    dt = api.Table
                Else
                    MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                    Exit Sub
                End If
                Dgv_Tri.Rows.Clear()
                If dt.Rows().Count > 0 Then
                    For i As Integer = 0 To dt.Rows().Count - 1
                        With dt.Rows(i)
                            Dgv_Tri.Rows.Add()
                            'Dim rw As Integer = Dgv_Tri.Rows.Count - 1
                            Dgv_Tri.Rows(i).Cells(0).Value = .Item("AID").ToString
                            Dgv_Tri.Rows(i).Cells(1).Value = .Item("Description").ToString
                            Dgv_Tri.Rows(i).Cells(2).Value = .Item("Amount")
                            If .Item("ft") = 0 Then
                                Dgv_Tri.Rows(i).Cells(1).Style.Font = Ft11
                                Dgv_Tri.Rows(i).Cells(2).Style.Font = Ft11
                            Else
                                Dgv_Tri.Rows(i).Cells(1).Style.Font = Ft11b
                                Dgv_Tri.Rows(i).Cells(2).Style.Font = Ft11b
                            End If
                        End With
                    Next
                    pnlTotal_Tri.Visible = False
                    Rpt_Print_Label = "Tiral Balance (" & CboFromMonth.Text & ")"
                    Rpt_Print_Dgv = Dgv_Tri

                End If
            ElseIf pnlPL.Visible = True Then
                Dgv_BS.Rows.Clear()
                Dgv_Tri.Rows.Clear()
                DgvTri.Rows.Clear()
                dt_.Rows.Clear()
                ProfitLoss()
            End If
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox(ex.Message)
        End Try
    End Sub
    '            Dim jsonToSend As String = jsonObject.ToString()
    '            Dim dt As DataTable
    '            Me.Cursor = Cursors.WaitCursor
    '            Dim api As ApiResult = Await PostJsonToApi_DT("Cash/get_Calculate_CF", jsonToSend) 'getLedger_SP_dt_2
    '            Me.Cursor = Cursors.Arrow
    '            If api.Success Then
    '                dt = api.Table
    '            Else
    '                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
    '                Exit Sub
    '            End If
    '            Dim Total_Income As Double = 0
    '            Dim Total_Outcome As Double = 0
    '            Dim In_total As Double = 0
    '            Dim Out_total As Double = 0
    '            Dim Opening As Double = 0
    '            Dim Closing As Double = 0
    '            Dim g As Integer = 1
    '            If dt.Rows().Count > 0 Then
    '                For i As Integer = 0 To dt.Rows().Count - 1
    '                    With dt.Rows(i)
    '                        If .Item("ft") = 0 Then
    '                            If .Item("Type") = "CAClosing" Or .Item("Type") = "CAOpening" Then
    '                                AddRow(g.ToString, .Item("Description"), Tp(.Item("Amt_m")), Tp(.Item("Amt_p")), .Item("Type"), Ft11b)
    '                                If .Item("Type") = "CAOpening" Then Opening = .Item("Amt_p")
    '                                If .Item("Type") = "CAClosing" Then Closing = .Item("Amt_m")
    '                            Else
    '                                AddRow(g.ToString, .Item("Description"), Tp(.Item("Amt_m")), Tp(.Item("Amt_p")), .Item("Type"), Ft11)
    '                                In_total += .Item("Amt_p")
    '                                Out_total += .Item("Amt_m")
    '                            End If
    '                            Total_Income += .Item("Amt_p")
    '                            Total_Outcome += .Item("Amt_m")
    '                        ElseIf .Item("ft") = 1 Then
    '                            AddRow("", .Item("Description"), "", "", "", Ft11b)
    '                        End If
    '                        g += 1
    '                    End With
    '                Next
    '                LoadToDgv()
    '                AssignToRow("", "TOTAL", Tp(Total_Outcome), Tp(Total_Income), "", Ft12b)
    '                lblTriOpening.Text = Tp(Opening)
    '                lblTriClosing.Text = Tp(Closing)
    '                lblTriInTotal.Text = Tp(Total_Income)
    '                lblTriOutTotal.Text = Tp(Total_Outcome)
    '                Rpt_Print_Label = "Tiral Balance (" & CboFromMonth.Text & ")"
    '                Rpt_Print_Dgv = Dgv_Tri
    '                CboFromMonth.SelectedIndex = 1
    '            End If
    '        ElseIf pnlPL.Visible = True Then
    '            Dgv_BS.Rows.Clear()
    '                Dgv_Tri.Rows.Clear()
    '                DgvTri.Rows.Clear()
    '                dt_.Rows.Clear()
    '                ProfitLoss()
    '            End If
    '    Catch ex As Exception
    '        Me.Cursor = Cursors.Arrow
    '        MsgBox(ex.Message)
    '    End Try
    'End Sub
    Private Sub BkForPF_Click(sender As Object, e As EventArgs) ' Handles btnTri.Click
        Me.Cursor = Cursors.WaitCursor
        Try
            'isMonthly = False
            Dgv_BS.Rows.Clear()
            Dgv_Tri.Rows.Clear()
            DgvTri.Rows.Clear()
            dt_.Rows.Clear()
            ProfitLoss()

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        Me.Cursor = Cursors.Arrow
    End Sub
    Private Sub LoadToDgv()
        If dt_.Rows().Count > 0 Then
            For i As Integer = 0 To dt_.Rows().Count - 1
                Dim clr As Font = dt_.Rows(i).Item("Color")
                AssignToRow(dt_.Rows(i).Item("No"), dt_.Rows(i).Item("Title"), dt_.Rows(i).Item("Plus"), dt_.Rows(i).Item("Minus"), dt_.Rows(i).Item("Action"), clr)
            Next
        End If
    End Sub

    Public Sub AddRow(ByVal No As String, ByVal Acc As String, ByVal plus As String, ByVal minus As String, ByVal act As String, ByVal f1 As Font)
        dt_.Rows.Add(New Object() {No, Acc, plus, minus, act, f1})
    End Sub
    Public Sub AssignToRow(ByVal no As String, ByVal Acc As String, ByVal plus As String, ByVal minus As String, ByVal act As String, ByVal f1 As Font)
        Dgv_Tri.Rows.Add()
        Dim rw As Integer = Dgv_Tri.Rows.Count - 1
        Dgv_Tri.Rows(rw).Cells(0).Value = no
        Dgv_Tri.Rows(rw).Cells(1).Value = Acc
        Dgv_Tri.Rows(rw).Cells(2).Value = minus
        Dgv_Tri.Rows(rw).Cells(3).Value = plus
        Dgv_Tri.Rows(rw).Cells(4).Value = act
        Dgv_Tri.Rows(rw).Cells(1).Style.Font = f1
    End Sub
    Private Sub btnCF_Click(sender As Object, e As EventArgs) Handles btnCF.Click

        lblTriOpening.Text = "0"
        lblTriClosing.Text = "0"
        lblTriInTotal.Text = "0"
        lblTriOutTotal.Text = "0"
        If P_Rpt_CF = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        cboGpType.Visible = False
        AddTiral()

        UIColor()
        btnCF.BackColor = Color.FromArgb(125, 125, 125)
        btnCF.ForeColor = Color.White

        pnlPL.Visible = False
        pnlCF.Visible = True
        pnlBalanceSheet.Visible = False
        pnlTriPs.Visible = True
        PnlBS.Visible = False

        pnlTotalBS.Visible = False
        pnlTotal_Tri.Visible = False
        pnlTotal_PL.Visible = False

        cboStore.Visible = False
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btnPL.Click
        If P_Rpt_PL = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        cboGpType.Visible = True
        Button5.Visible = True
        Button6.Visible = True
        AddPL()
        UIColor()
        btnPL.BackColor = Color.FromArgb(125, 125, 125)
        btnPL.ForeColor = Color.White

        lblPLTotalSale.Text = "0"
        lblPLCOGS.Text = "0"
        lblPLGp.Text = "0"
        lblPLExpenses.Text = "0"
        lblPLNetProfit.Text = "0"

        pnlPL.Visible = True
        pnlCF.Visible = False
        pnlBalanceSheet.Visible = False
        pnlTriPs.Visible = True
        PnlBS.Visible = False

        pnlTotalBS.Visible = False
        pnlTotal_Tri.Visible = False
        pnlTotal_PL.Visible = True
    End Sub
    Private Sub AddTiral()
        CboFromMonth.Items.Clear()
        CboFromMonth.Items.Add("")
        'CboFromMonth.Items.Add("ယခုလအတွက်")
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

    Private Async Sub ProfitLoss()
        'isMonthly = False
        Dgv_PL.Rows.Clear()
        If cboYear.Text = "" Then
            MsgBox("Select Year again!")
            Exit Sub
        End If
        Dim type_ As Integer
        'pnlTotal_PL.Visible = True
        'If St_GpCalculationType = 3 And cboGpType.SelectedIndex = 2 Then
        '    MsgBox("FIFO ဖြင့်ရှာမရပါ။")
        '    Exit Sub
        'End If
        'If St_GpCalculationType = 2 And cboGpType.SelectedIndex = 3 Then
        '    MsgBox("LIFO ဖြင့်ရှာမရပါ။")
        '    Exit Sub
        'End If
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
            'isMonthly = True
            'lblSearch.Text = "Tiral: " & CboFromMonth.Text & "/ " & cboYear.Text & " အတွက်"
            Dim stMth As Date = New Date(yr, CboFromMonth.SelectedIndex, 1)   ' လ current ရဲ့ 1ရက်
            stMonth = stMth.AddMonths(1).AddDays(-1)
            stMth_m = stMth
            edMth_m = stMonth
        End If
        Dim St_Mth As String = stMth_m.ToString("yyyy-MM-dd")
        Dim Ed_Mth As String = edMth_m.ToString("yyyy-MM-dd")
        Dim st As String = ""
        If cboStore.Text <> "All" Then st = cboStore.Text

        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("cboStore") = st
        jsonObject("stMth_m") = St_Mth
        jsonObject("edMth_m") = Ed_Mth
        Dim jsonToSend As String = jsonObject.ToString()
        Dim dt As DataTable
        Me.Cursor = Cursors.WaitCursor
        Dim api As ApiResult = Await PostJsonToApi_DT("RptPro/ProfitLoss_2", jsonToSend)
        Me.Cursor = Cursors.Arrow
        If api.Success Then
            dt = api.Table
        Else
            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
            Exit Sub
        End If
        Dim TotalSale As Double = 0
        Dim COGS As Double = 0
        Dim GP As Double = 0
        Dim Expenses_T As Double = 0
        Dim NetProfit As Double = 0
        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
            For i As Integer = 0 To dt.Rows().Count - 1
                With dt.Rows(i)
                    'FIFO
                    'LIFO
                    'Average

                    Select Case cboGpType.SelectedIndex
                        Case 3
                            Dim amt As Double = ChangeNumber(.Item("Lp").ToString)
                            AssignToPL(.Item("Description"), Tp(amt), .Item("Type"), .Item("ft"))
                            If .Item("Type") = "TotalSale" Then TotalSale += amt
                            If .Item("Type") = "COGS" Then COGS += amt
                            If .Item("Type") = "GP" Then GP += amt
                            If .Item("Type") = "Expenses_T" Then Expenses_T += amt
                            If .Item("Type") = "NetProfit" Then NetProfit += amt
                        Case 2 '1
                            Dim amt As Double = ChangeNumber(.Item("Avg").ToString)
                            AssignToPL(.Item("Description"), Tp(amt), .Item("Type"), .Item("ft"))
                            If .Item("Type") = "TotalSale" Then TotalSale += amt
                            If .Item("Type") = "COGS" Then COGS += amt
                            If .Item("Type") = "GP" Then GP += amt
                            If .Item("Type") = "Expenses_T" Then Expenses_T += amt
                            If .Item("Type") = "NetProfit" Then NetProfit += amt
                        Case 0 '2
                            Dim amt As Double = ChangeNumber(.Item("Amt").ToString)
                            AssignToPL(.Item("Description"), Tp(amt), .Item("Type"), .Item("ft"))
                            If .Item("Type") = "TotalSale" Then TotalSale += amt
                            If .Item("Type") = "COGS" Then COGS += amt
                            If .Item("Type") = "GP" Then GP += amt
                            If .Item("Type") = "Expenses_T" Then Expenses_T += amt
                            If .Item("Type") = "NetProfit" Then NetProfit += amt
                        Case 1
                            Dim amt As Double = ChangeNumber(.Item("lifo").ToString)
                            AssignToPL(.Item("Description"), Tp(amt), .Item("Type"), .Item("ft"))
                            If .Item("Type") = "TotalSale" Then TotalSale += amt
                            If .Item("Type") = "COGS" Then COGS += amt
                            If .Item("Type") = "GP" Then GP += amt
                            If .Item("Type") = "Expenses_T" Then Expenses_T += amt
                            If .Item("Type") = "NetProfit" Then NetProfit += amt
                    End Select
                End With
            Next
            lblPLTotalSale.Text = Tp(TotalSale)
            lblPLCOGS.Text = Tp(COGS)
            lblPLGp.Text = Tp(GP)
            lblPLExpenses.Text = Tp(Expenses_T)
            lblPLNetProfit.Text = Tp(NetProfit)

            Rpt_Print_Label = "Profit / Loss (" & St_Mth & " to " & Ed_Mth & ")"
            Rpt_Print_Dgv = Dgv_PL
            Dgv_PL.Cursor = Cursors.Arrow
        End If
    End Sub
    Public Sub AssignToPL(ByVal Acc As String, ByVal amt As String, ByVal act As String, ByVal f1 As Integer)
        Dgv_PL.Rows.Add()
        Dim rw As Integer = Dgv_PL.Rows.Count - 1
        Dgv_PL.Rows(rw).Cells(0).Value = Acc
        Dgv_PL.Rows(rw).Cells(2).Value = act
        Select Case f1
            'Case 0
            '    Dgv_PL.Rows(rw).Cells(1).Value = amt
            '    Dgv_PL.Rows(rw).Cells(0).Style.Font = Ft11
            '    Dgv_PL.Rows(rw).Cells(0).Style.Alignment = DataGridViewContentAlignment.MiddleLeft
            Case 1
                Dgv_PL.Rows(rw).Cells(1).Value = amt
                'Dgv_PL.Rows(rw).Cells(0).Style.Font = Ft11
                Dgv_PL.Rows(rw).Cells(0).Style.Alignment = DataGridViewContentAlignment.MiddleLeft
                Dgv_PL.Rows(rw).Cells(0).Style.ForeColor = Color.FromArgb(125, 125, 125)
            'Case 2
            '    Dgv_PL.Rows(rw).Cells(1).Value = ""
            '    Dgv_PL.Rows(rw).Cells(0).Style.Font = Ft11b
            '    Dgv_PL.Rows(rw).Cells(0).Style.Alignment = DataGridViewContentAlignment.MiddleCenter
            Case 3
                Dgv_PL.Rows(rw).Cells(1).Value = amt
                'Dgv_PL.Rows(rw).Cells(0).Style.Font = Ft11
                Dgv_PL.Rows(rw).Cells(0).Style.ForeColor = Color.Black
                Dgv_PL.Rows(rw).Cells(0).Style.Alignment = DataGridViewContentAlignment.MiddleLeft
            Case Else
                Dgv_PL.Rows(rw).Cells(1).Value = amt
                'Dgv_PL.Rows(rw).Cells(0).Style.Font = Ft11
                Dgv_PL.Rows(rw).Cells(0).Style.Alignment = DataGridViewContentAlignment.MiddleLeft
                Dgv_PL.Rows(rw).Cells(0).Style.ForeColor = Color.FromArgb(125, 125, 125)
        End Select

    End Sub
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles btnBS.Click
        If P_Rpt_Balance = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        cboGpType.Visible = False
        DgvBS.Visible = True
        pnlTotalBS.Visible = True
        DgvRatio.Visible = False

        Button5.Visible = True
        UIColor()
        btnBS.BackColor = Color.FromArgb(125, 125, 125)
        btnBS.ForeColor = Color.White
        pnlPL.Visible = False
        pnlCF.Visible = False
        pnlBalanceSheet.Visible = True
        pnlTriPs.Visible = False
        PnlBS.Visible = True

        'pnlTotalBS.Visible = True
        pnlTotal_Tri.Visible = False
        pnlTotal_PL.Visible = False
    End Sub
    'Private Sub CboSearch_TextChanged(sender As Object, e As EventArgs) Handles CboFromMonth.TextChanged
    '    If CboFromMonth.Text = "ယခုလအတွက်" Then
    '        cboYear.Visible = False
    '        Label2.Visible = False
    '        Label3.Visible = False
    '        cboMonth.Visible = False
    '        cboYearTo.Visible = False
    '    Else
    '        cboYear.Visible = True
    '        Label2.Visible = True
    '        Label3.Visible = True
    '        cboMonth.Visible = True
    '        cboYearTo.Visible = True
    '    End If
    'End Sub
    'Private Sub DetailClick_PL(ByVal cName As String, ByVal title_ As String)
    '    Select Case cName
    '        Case "SLE", "CrdSale", "SRA", "Tax", "StkValue", "DmgValue", "UsgValue", "FOC", "SOutBankAmtAtoe"
    '            Exit Select
    '        Case Else
    '            MsgBox("ဒီ ခေါင်းစဉ်အား အသေးစိတ်ကြည့်မရပါ")
    '            Exit Sub
    '    End Select
    '    If isMonthly = False Then
    '        MsgBox("တစ်လအတွင်းရှာသော အချက်အလက်များသာ အသေးစိတ်ကြည့်နိုင်ပါသည်")
    '        Exit Sub
    '    End If
    '    Dim yr As Integer = ChangeNumber(cboYear.Text)
    '    Dim stMonth As Date
    '    Dim curDate As String
    '    If CboFromMonth.SelectedIndex < 0 Then
    '        MsgBox("Select Month again!")
    '        Exit Sub
    '    End If
    '    stMonth = New Date(yr, CboFromMonth.SelectedIndex, 1)
    '    curDate = stMonth.AddMonths(1).AddDays(-1).ToString("yyyy-MM-dd")

    '    Try
    '        Me.Cursor = Cursors.WaitCursor
    '        Dim Sto As String = "Nothing"
    '        If (cboStore.Text <> "") Then Sto = cboStore.Text
    '        Dim ST_month As String = stMonth.ToString("yyyy-MM-dd")
    '        Dim jsonObject As New JObject()
    '        jsonObject("RegKey") = RegKey
    '        jsonObject("cboStore") = Sto
    '        jsonObject("cboGpType") = cboGpType.Text
    '        jsonObject("cName") = cName
    '        jsonObject("stMonth") = ST_month
    '        jsonObject("curDate") = curDate
    '        Dim jsonToSend As String = jsonObject.ToString()
    '        Dim dt As DataTable
    '        Dim api As ApiResult = PostJsonToApi_DT("RptPro/DetailClick_PL_2", jsonToSend)
    '        If api.Success Then
    '            dt = api.Table
    '        Else
    '            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
    '            Exit Sub
    '        End If

    '        With DgvDetails
    '            .DataSource = Nothing
    '            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
    '                .AutoGenerateColumns = False
    '                .ColumnCount = 4
    '                .Columns(0).DataPropertyName = "Row"
    '                .Columns(1).DataPropertyName = "IDate"
    '                .Columns(2).DataPropertyName = "VNo"
    '                .Columns(3).DataPropertyName = "Amt"
    '                .DataSource = dt
    '                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
    '                .Columns(1).HeaderText = title_
    '            End If
    '        End With

    '    Catch ex As Exception
    '        MsgBox("Error: " & ex.Message)

    '    End Try
    '    Me.Cursor = Cursors.Arrow
    'End Sub

    Private Async Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Try
            Dim st As String = cboStore.Text
            If cboStore.Text = "All" Then
                st = ""
                'MsgBox("ဆိုင်/ဆိုင်ခွဲ ရွေးချယ်ပါ။")
                'Exit Sub
            End If
            Dim jsonObject As New JObject()
            jsonObject("rKey") = RegKey
            jsonObject("Store") = st
            Dim rtn As String = ""
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("RptPro/sp_ProfitLossInsertMonthly_2", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                rtn = api.val_1
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            If rtn = "Success" Then
                MsgBox("Profit and Loss for " & cboStore.Text & "  Complete!")
                BSCalculate()
            Else
                MsgBox(rtn)
            End If
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
        End Try
        Me.Cursor = Cursors.Arrow
    End Sub

    Private Sub BSCalculate()
        Try
            Dim jsonObject As New JObject()
            jsonObject("rKey") = RegKey
            Dim rtn As String = ""
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("RptPro/sp_BalanceSheetGet_4", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If responseDictnew.ContainsKey("message") Then
                'If responseDictnew("std") = 0 Then

                'End If
                MsgBox(responseDictnew("message").ToString())
            End If

        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub
    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        FrmRptForCheckGP.ShowDialog()
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs)
        ProfitLoss_Test()
    End Sub
    Private Async Sub ProfitLoss_Test()
        'isMonthly = True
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
        Dim st As String = ""
        If cboStore.Text <> "All" Then st = cboStore.Text

        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("cboStore") = st
        jsonObject("stMth_m") = St_Mth
        jsonObject("edMth_m") = Ed_Mth
        jsonObject("stMonth") = stMonth
        Dim jsonToSend As String = jsonObject.ToString()
        Dim dt As DataTable
        Me.Cursor = Cursors.WaitCursor
        Dim api As ApiResult = Await PostJsonToApi_DT("RptPro/ProfitLoss_2", jsonToSend)
        Me.Cursor = Cursors.Arrow
        If api.Success Then
            dt = api.Table
        Else
            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
            Exit Sub
        End If

        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
            For i As Integer = 0 To dt.Rows().Count - 1
                With dt.Rows(i)
                    Select Case St_GpCalculationType'cboGpType.SelectedIndex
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

    Private Async Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        If btnRatio.BackColor = Color.FromArgb(125, 125, 125) Then
            Ratio()
        Else
            BalanceSheet()
        End If

    End Sub
    Private Async Sub BalanceSheet()

        'If cboBSMonth.SelectedIndex < 0 Then
        '    MsgBox("Select Month!")
        '    Exit Sub
        'End If

        If cboBSYear.Text = "" Then
            MsgBox("Select Year!")
            Exit Sub
        End If

        Dgv_Ratio.Rows.Clear()
        dt_right.Rows.Clear()
        dt_left.Rows.Clear()
        Dgv_BS.Rows.Clear()
        'New Here
        lblBS_Cash.Text = "0"
        lblBS_Item.Text = "0"
        lblBS_YaYanShi.Text = "0"
        lblBS_PaYanShi.Text = "0"
        lblBS_Fix.Text = "0"
        lblBS_PrvProfit.Text = "0"
        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("BsYear") = CInt(ChangeNumber(cboBSYear.Text))
        jsonObject("BsMonth") = cboBSMonth.SelectedIndex ' CStr(cboBSMonth.SelectedIndex) 'CStr(cboBSMonth.SelectedIndex + 1)
        Dim jsonToSend As String = jsonObject.ToString()
        Dim dt As DataTable
        Me.Cursor = Cursors.WaitCursor
        Dim api As ApiResult = Await PostJsonToApi_DT("RptPro/BalanceSheetGet_dt_3", jsonToSend)
        Me.Cursor = Cursors.Arrow
        If api.Success Then
            dt = api.Table
        Else
            MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
            Exit Sub
        End If
        'End New
        Dim CashBank As Double = 0
        Dim StkValue As Double = 0
        Dim YaYanShi As Double = 0
        Dim PayYanShi As Double = 0
        Dim FixAmt As Double = 0
        Dim thisYrProfit As Double = 0
        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
            BuildBS_Aligned(dt)
            For i As Integer = 0 To dt.Rows().Count - 1
                With dt.Rows(i)
                    If .Item("Type") = "CAClosingCash" Then CashBank += .Item("Amt_m")
                    If .Item("Type") = "CAClosingBank" Then CashBank += .Item("Amt_m")
                    If .Item("Type") = "StkInvAmt" Then StkValue += .Item("Amt_m")
                    If .Item("Type") = "AccReceive" Then YaYanShi += .Item("Amt_m")
                    If .Item("Type") = "AccountsPayable" Then PayYanShi += .Item("Amt_p")
                    If .Item("Type") = "TotalFixed" Then FixAmt += .Item("Amt_m")
                    If .Item("Type") = "AllProfitYearly" Then thisYrProfit += .Item("Amt_p")
                End With
            Next
            lblBS_Cash.Text = Tp(CashBank)
            lblBS_Item.Text = Tp(StkValue)
            lblBS_YaYanShi.Text = Tp(YaYanShi)
            lblBS_PaYanShi.Text = Tp(PayYanShi)
            lblBS_Fix.Text = Tp(FixAmt)
            lblBS_PrvProfit.Text = Tp(thisYrProfit)
            'LoadAll_BS()
            Rpt_Print_Label = "Balance Sheet"
            Rpt_Print_Dgv = Dgv_BS
        End If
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
                Dgv_BS.Rows(rw).Cells(0).Style.ForeColor = Color.FromArgb(125, 125, 125)
            Case "2"
                Dgv_BS.Rows(rw).Cells(0).Style.Font = Ft11
                Dgv_BS.Rows(rw).Cells(0).Style.ForeColor = Color.Black

                Dgv_BS.Rows(rw).Cells(1).Value = ""
            Case "3"
                Dgv_BS.Rows(rw).Cells(0).Style.Font = Ft11b
                Dgv_BS.Rows(rw).Cells(0).Style.ForeColor = Color.Black
                Dgv_BS.Rows(rw).DefaultCellStyle.BackColor = Color.FromArgb(238, 238, 238)
            Case "4"
                Dgv_BS.Rows(rw).Cells(0).Style.Font = Ft11b
                Dgv_BS.Rows(rw).Cells(0).Style.ForeColor = Color.Black
                Dgv_BS.Rows(rw).DefaultCellStyle.BackColor = Color.FromArgb(125, 125, 125)
        End Select

        Select Case f2
            Case "1"
                Dgv_BS.Rows(rw).Cells(3).Style.Font = Ft11
                Dgv_BS.Rows(rw).Cells(3).Style.ForeColor = Color.FromArgb(125, 125, 125)
            Case "2"
                Dgv_BS.Rows(rw).Cells(2).Style.Font = Ft11
                Dgv_BS.Rows(rw).Cells(2).Style.ForeColor = Color.Black

                Dgv_BS.Rows(rw).Cells(3).Value = ""
            Case "3"
                Dgv_BS.Rows(rw).Cells(2).Style.Font = Ft11b
                Dgv_BS.Rows(rw).Cells(2).Style.ForeColor = Color.Black

            Case "4"
                Dgv_BS.Rows(rw).Cells(2).Style.Font = Ft11b
                Dgv_BS.Rows(rw).Cells(2).Style.ForeColor = Color.Black
                'Dgv_BS.Rows(rw).DefaultCellStyle.BackColor = Color.FromArgb(238, 238, 238)
        End Select
    End Sub
    Private Sub AddBSMonth()
        cboBSMonth.Items.Clear()
        cboBSMonth.Items.Add("")
        cboBSMonth.Items.Add("Jan")
        cboBSMonth.Items.Add("Feb")
        cboBSMonth.Items.Add("Mar")
        cboBSMonth.Items.Add("Apr")
        cboBSMonth.Items.Add("May")
        cboBSMonth.Items.Add("Jun")
        cboBSMonth.Items.Add("Jul")
        cboBSMonth.Items.Add("Aug")
        cboBSMonth.Items.Add("Sep")
        cboBSMonth.Items.Add("Oct")
        cboBSMonth.Items.Add("Nov")
        cboBSMonth.Items.Add("Dec")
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
    Private Class BSRow
        Public Desc As String
        Public Amt As String
        Public Ft As Integer
    End Class

    Private Function IsSectionTitle(ft As Integer) As Boolean
        Return ft = 2
    End Function

    Private Function MakeRow(desc As String, amt As String, ft As Integer) As BSRow
        Return New BSRow With {.Desc = desc, .Amt = amt, .Ft = ft}
    End Function

    Private Function BlankRow() As BSRow
        Return New BSRow With {.Desc = "", .Amt = "", .Ft = 0}
    End Function

    Private Sub BuildBS_Aligned(dt As DataTable)

        Dim L As New List(Of BSRow)()
        Dim R As New List(Of BSRow)()

        Dim LTotal As BSRow = Nothing
        Dim RTotal As BSRow = Nothing
        ' --- 1) Split dt to L/R (keep ft=2/1/3, hold ft=4 separately) ---
        For Each dr As DataRow In dt.Rows
            Dim isLeft As Integer = CInt(dr("isLeft"))
            Dim ft As Integer = CInt(dr("ft"))
            Dim desc As String = dr("Description").ToString().Trim()
            Dim typ As String = dr("Type").ToString().Trim()

            ' optional: filler none rows skip
            If desc = "" AndAlso typ = "none" Then Continue For
            If isLeft = 1 Then
                Dim a_m As Double = ChangeNumber(dr("Amt_m").ToString)
                Dim amt As String = Tp(a_m)
                If a_m = -0.123456 Then amt = ""
                If ft = 4 Then
                    LTotal = MakeRow(If(desc = "", "Total", desc), amt, 4)
                Else
                    L.Add(MakeRow(desc, amt, ft))
                End If
            Else
                Dim a_p As Double = ChangeNumber(dr("Amt_p").ToString)
                Dim amt As String = Tp(a_p)
                If a_p = -0.123456 Then amt = ""
                If ft = 4 Then
                    RTotal = MakeRow(If(desc = "", "Total", desc), amt, 4)
                Else
                    R.Add(MakeRow(desc, amt, ft))
                End If
            End If
        Next

        ' --- 2) Align by sections (ft=2 blocks) ---
        Dim LA As New List(Of BSRow)()
        Dim RA As New List(Of BSRow)()

        Dim li As Integer = 0
        Dim ri As Integer = 0

        While li < L.Count OrElse ri < R.Count

            Dim LBlock As New List(Of BSRow)()
            Dim RBlock As New List(Of BSRow)()

            ' take next left block (from next ft=2 to before next ft=2)
            If li < L.Count Then
                If IsSectionTitle(L(li).Ft) Then
                    LBlock.Add(L(li)) : li += 1
                    While li < L.Count AndAlso Not IsSectionTitle(L(li).Ft)
                        LBlock.Add(L(li)) : li += 1
                    End While
                Else
                    ' safety: if data starts without title
                    LBlock.Add(L(li)) : li += 1
                End If
            End If

            ' take next right block
            If ri < R.Count Then
                If IsSectionTitle(R(ri).Ft) Then
                    RBlock.Add(R(ri)) : ri += 1
                    While ri < R.Count AndAlso Not IsSectionTitle(R(ri).Ft)
                        RBlock.Add(R(ri)) : ri += 1
                    End While
                Else
                    RBlock.Add(R(ri)) : ri += 1
                End If
            End If

            ' pad shorter block with blank rows
            Dim maxLen As Integer = Math.Max(LBlock.Count, RBlock.Count)
            While LBlock.Count < maxLen : LBlock.Add(BlankRow()) : End While
            While RBlock.Count < maxLen : RBlock.Add(BlankRow()) : End While

            ' append to aligned lists
            LA.AddRange(LBlock)
            RA.AddRange(RBlock)
        End While

        ' --- 3) Render to DGV ---
        Dgv_BS.Rows.Clear()
        Dim count As Integer = Math.Max(LA.Count, RA.Count)
        For i As Integer = 0 To count - 1
            Dim lrow As BSRow = If(i < LA.Count, LA(i), BlankRow())
            Dim rrow As BSRow = If(i < RA.Count, RA(i), BlankRow())

            AssignToBS(lrow.Desc, lrow.Amt, rrow.Desc, rrow.Amt, lrow.Ft, rrow.Ft)
        Next

        ' --- 4) Add Grand Total row (one row) ---
        If LTotal Is Nothing Then LTotal = MakeRow("Total", "", 4)
        If RTotal Is Nothing Then RTotal = MakeRow("Total", "", 4)

        AssignToBS(LTotal.Desc, LTotal.Amt, RTotal.Desc, RTotal.Amt, 4, 4)

    End Sub
    Public Sub AssignToBS(lDesc As String, lAmt As String,
                      rDesc As String, rAmt As String,
                      ftL As Integer, ftR As Integer)

        Dgv_BS.Rows.Add()
        Dim r As Integer = Dgv_BS.Rows.Count - 1
        Dim row = Dgv_BS.Rows(r)

        row.Cells(0).Value = lDesc
        row.Cells(1).Value = lAmt
        row.Cells(2).Value = rDesc
        row.Cells(3).Value = rAmt

        StyleSide(r, True, ftL)
        StyleSide(r, False, ftR)

        ' Grand Total row background (full row)
        If ftL = 4 OrElse ftR = 4 Then
            row.DefaultCellStyle.BackColor = Color.FromArgb(238, 238, 238)
        End If
        If ftL = 2 OrElse ftR = 2 Then
            row.DefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250)
        End If
    End Sub

    Private Sub StyleSide(rowIndex As Integer, isLeft As Boolean, ft As Integer)

        Dim cDesc As Integer = If(isLeft, 0, 2)
        Dim cAmt As Integer = If(isLeft, 1, 3)

        Dim row = Dgv_BS.Rows(rowIndex)

        Select Case ft
            Case 2 ' Title
                row.Cells(cDesc).Style.Font = Ft11b
                row.Cells(cDesc).Style.ForeColor = Color.Black

            Case 1 ' Item (indent + gray)
                row.Cells(cDesc).Style.Padding = New Padding(18, 0, 0, 0)
                row.Cells(cDesc).Style.ForeColor = Color.FromArgb(120, 120, 120)

            Case 3 ' Section subtotal
                row.Cells(cDesc).Style.Font = Ft11b
                row.Cells(cAmt).Style.Font = Ft11b
                row.Cells(cDesc).Style.ForeColor = Color.Black

            Case 4 ' Grand total
                row.Cells(cDesc).Style.Font = Ft11b
                row.Cells(cAmt).Style.Font = Ft11b
                row.Cells(cDesc).Style.ForeColor = Color.Black
        End Select

    End Sub

    Private Sub DgvBS_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvBS.CellContentClick
        Try
            'Dim n_ As String = DgvBS.CurrentRow.Cells(2).Value.ToString
            Dim n3_ As String = DgvBS.CurrentCell.Value.ToString
            If n3_ = "ရင်းနှီးမတည်ငွေ Capital ⚠" Then
                FrmCapitalRecord.ShowDialog()
                Exit Sub
            End If
            'N'ကြိုတင်ရဝင်ငွေ Pre-received Income ⚠'
            If n3_ = "ကြိုတင်ရဝင်ငွေ Pre-received Income ⚠" Then
                With FrmDepcrationRecord
                    .LoadIni("ကြိုတင်ရဝင်ငွေ")
                    .ShowDialog()

                End With
                Exit Sub
            End If
            If n3_ = "ပိုင်ရှင်ထုတ်ယူငွေ Personal Drawing ⚠" Then
                FrmPDRecord.ShowDialog()
                Exit Sub
            End If
            If n3_ = "ယခုနှစ်ဘဏ္ဏာရေးနှစ်အမြတ်ငွေ Net Income ⚠" Then
                FrmProfitRecord.ShowDialog()
                Exit Sub
            End If
            ''ယခုနှစ်ဘဏ္ဏာရေးနှစ်အမြတ်ငွေ Net Income >'
            'Dim n2_ As String = DgvBS.CurrentRow.Cells(0).Value.ToString
            If n3_ = "ကြိုတင်ပေးအသုံးစားရိတ် Prepaid Expenses ⚠" Then '"ကြိုတင်ပေးအသုံးစားရိတ် Prepaid Expenses >" Then
                With FrmDepcrationRecord
                    .LoadIni("ကြိုတင်ပေးအသုံးစားရိတ်")
                    .ShowDialog()
                End With
                Exit Sub
            End If
            If n3_ = "ပုံသေပိုင် Fixed Assets ⚠" Then
                With FrmDepcrationRecord
                    .LoadIni("ပုံသေပိုင်ပစ္စည်း")
                    .ShowDialog()
                    Exit Sub
                End With
            End If

            If n3_ = "လက်ကျန်ငွေ Cash ⚠" Then
                With FrmBS_Cash_Bank_Details
                    .LoadIni("Cash")
                    .ShowDialog()
                    Exit Sub
                End With
            End If

            If n3_ = "ဘဏ်လက်ကျန်ငွေ Bank ⚠" Then
                With FrmBS_Cash_Bank_Details
                    .LoadIni("Bank")
                    .ShowDialog()
                    Exit Sub
                End With
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnRatio.Click
        If P_Acc_Lgr = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        cboGpType.Visible = False
        DgvBS.Visible = False
        pnlTotalBS.Visible = False
        DgvRatio.Visible = True

        Button5.Visible = True
        UIColor()
        btnRatio.BackColor = Color.FromArgb(125, 125, 125)
        btnRatio.ForeColor = Color.White
        pnlPL.Visible = False
        pnlCF.Visible = False
        pnlBalanceSheet.Visible = True
        pnlTriPs.Visible = False
        PnlBS.Visible = True

        'pnlTotalBS.Visible = True
        pnlTotal_Tri.Visible = False
        pnlTotal_PL.Visible = False

    End Sub
    Private Async Sub Ratio()
        Dgv_Ratio.Rows.Clear()
        Dgv_BS.Rows.Clear()
        Dgv_Tri.Rows.Clear()
        DgvTri.Rows.Clear()
        dt_.Rows.Clear()

        If cboBSMonth.Text = "" Then
            MsgBox("Select Month!")
            Exit Sub
        End If
        If cboBSYear.Text = "" Then
            MsgBox("Select Year!")
            Exit Sub
        End If

        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("st_Year") = CInt(ChangeNumber(cboBSYear.Text))
        jsonObject("st_Month") = cboBSMonth.SelectedIndex ' + 1

        Dim jsonToSend As String = jsonObject.ToString()
        Dim dt As DataTable
        Me.Cursor = Cursors.WaitCursor
        Dim api As ApiResult = Await PostJsonToApi_DT("RptPro/get_Calculate_Ratio", jsonToSend)
        Me.Cursor = Cursors.Arrow
        If api.Success Then
            dt = api.Table
        Else
            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
            Exit Sub
        End If
        Dgv_Ratio.Rows.Clear()
        If dt.Rows().Count > 0 Then
            For i As Integer = 0 To dt.Rows().Count - 1
                With dt.Rows(i)
                    Dgv_Ratio.Rows.Add()
                    'Description, Operation,Result, ft
                    Dgv_Ratio.Rows(i).Cells(0).Value = .Item("AID").ToString
                    Dgv_Ratio.Rows(i).Cells(1).Value = .Item("Description").ToString
                    Dgv_Ratio.Rows(i).Cells(2).Value = .Item("Operation").ToString
                    Dgv_Ratio.Rows(i).Cells(3).Value = .Item("Result").ToString
                    If .Item("ft") = 1 Then
                        Dgv_Ratio.Rows(i).Cells(1).Style.Font = Ft11b
                        Dgv_Ratio.Rows(i).Cells(2).Style.Font = Ft11b
                    End If
                End With
            Next

            Rpt_Print_Label = "Ratio Analysis		 (" & cboBSYear.Text & "/" & cboBSMonth.Text & ")"
            Rpt_Print_Dgv = Dgv_Ratio
        End If

    End Sub
End Class

