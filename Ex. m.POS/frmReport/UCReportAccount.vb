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
        lblPL.ForeColor = Color.FromArgb(188, 188, 188)
        lblBS.ForeColor = Color.FromArgb(188, 188, 188)
        lblCF.ForeColor = Color.FromArgb(188, 188, 188)
        lblRA.ForeColor = Color.FromArgb(188, 188, 188)

        lblPL.Font = Ft14
        lblBS.Font = Ft14
        lblCF.Font = Ft14
        lblRA.Font = Ft14
    End Sub
    Public Sub LoadIni()
        Button5.Visible = False
        Button6.Visible = False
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
        UIColor()
        lblPL.Font = Ft14b
        lblPL.ForeColor = Color.White

        lblPLTotalSale.Text = "0"
        lblPLCOGS.Text = "0"
        lblPLGp.Text = "0"
        lblPLExpenses.Text = "0"
        lblPLNetProfit.Text = "0"
        grpVisivle()
        pnlPL.Visible = True
        BtnRadtBackColor()
        DgvBS_Adj()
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
            .DefaultCellStyle.Font = Ft14
            .ColumnHeadersDefaultCellStyle.Font = Ft14
            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.Black

            .AlternatingRowsDefaultCellStyle.BackColor = Color.White ' Color.FromArgb(247, 247, 247) ' Color.WhiteSmoke

            .GridColor = Color.FromArgb(190, 190, 190)
            .DefaultCellStyle.BackColor = Color.White 'Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(250, 250, 250)  'Color.WhiteSmoke ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
            .ColumnHeadersHeight = 60
            .RowTemplate.Height = 50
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

    Private Sub grpVisivle()
        pnlRatio.Visible = False
        pnlBalanceSheet.Visible = False
        pnlCF.Visible = False
        pnlPL.Visible = False
    End Sub

    Public Async Sub ProfitLoss(ByVal St_Mth As String, ByVal Ed_Mth As String, ByVal st As String, ByVal serInfo As String)
        Dgv_PL.Rows.Clear()
        'Dim type_ As Integer
        'pnlTotal_PL.Visible = True
        'If St_GpCalculationType = 3 And cboGpType.SelectedIndex = 2 Then
        '    MsgBox("FIFO ဖြင့်ရှာမရပါ။")
        '    Exit Sub
        'End If
        'If St_GpCalculationType = 2 And cboGpType.SelectedIndex = 3 Then
        '    MsgBox("LIFO ဖြင့်ရှာမရပါ။")
        '    Exit Sub
        'End If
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
            lblProfitInfo.Text = serInfo
            For i As Integer = 0 To dt.Rows().Count - 1
                With dt.Rows(i)
                    Dim amt As Double = ChangeNumber(.Item("Amt").ToString)
                    AssignToPL(.Item("Description"), Tp(amt), .Item("Type"), .Item("ft"))
                    If .Item("Type") = "TotalSale" Then TotalSale += amt
                    If .Item("Type") = "COGS" Then COGS += amt
                    If .Item("Type") = "GP" Then GP += amt
                    If .Item("Type") = "Expenses_T" Then Expenses_T += amt
                    If .Item("Type") = "NetProfit" Then NetProfit += amt

                    'Select Case cboGpType.SelectedIndex
                    '    Case 3
                    '        Dim amt As Double = ChangeNumber(.Item("Lp").ToString)
                    '        AssignToPL(.Item("Description"), Tp(amt), .Item("Type"), .Item("ft"))
                    '        If .Item("Type") = "TotalSale" Then TotalSale += amt
                    '        If .Item("Type") = "COGS" Then COGS += amt
                    '        If .Item("Type") = "GP" Then GP += amt
                    '        If .Item("Type") = "Expenses_T" Then Expenses_T += amt
                    '        If .Item("Type") = "NetProfit" Then NetProfit += amt
                    '    Case 2 '1
                    '        Dim amt As Double = ChangeNumber(.Item("Avg").ToString)
                    '        AssignToPL(.Item("Description"), Tp(amt), .Item("Type"), .Item("ft"))
                    '        If .Item("Type") = "TotalSale" Then TotalSale += amt
                    '        If .Item("Type") = "COGS" Then COGS += amt
                    '        If .Item("Type") = "GP" Then GP += amt
                    '        If .Item("Type") = "Expenses_T" Then Expenses_T += amt
                    '        If .Item("Type") = "NetProfit" Then NetProfit += amt
                    '    Case 0 '2
                    '        Dim amt As Double = ChangeNumber(.Item("Amt").ToString)
                    '        AssignToPL(.Item("Description"), Tp(amt), .Item("Type"), .Item("ft"))
                    '        If .Item("Type") = "TotalSale" Then TotalSale += amt
                    '        If .Item("Type") = "COGS" Then COGS += amt
                    '        If .Item("Type") = "GP" Then GP += amt
                    '        If .Item("Type") = "Expenses_T" Then Expenses_T += amt
                    '        If .Item("Type") = "NetProfit" Then NetProfit += amt
                    '    Case 1
                    '        Dim amt As Double = ChangeNumber(.Item("lifo").ToString)
                    '        AssignToPL(.Item("Description"), Tp(amt), .Item("Type"), .Item("ft"))
                    '        If .Item("Type") = "TotalSale" Then TotalSale += amt
                    '        If .Item("Type") = "COGS" Then COGS += amt
                    '        If .Item("Type") = "GP" Then GP += amt
                    '        If .Item("Type") = "Expenses_T" Then Expenses_T += amt
                    '        If .Item("Type") = "NetProfit" Then NetProfit += amt
                    'End Select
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
    Private Sub DgvPL_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DgvPL.CellFormatting
        If e.RowIndex < 0 Then Exit Sub
        If DgvPL.Columns(e.ColumnIndex).Name = "Column1" Then
            e.Value = My.Resources.Resources.Edit_last_edit
            e.FormattingApplied = True
        End If
    End Sub
    Private Sub DgvPL_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvPL.CellClick
        If e.RowIndex < 0 Then Exit Sub
        If DgvPL.Columns(e.ColumnIndex).Name = "Column1" Then
            'GetDetails()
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

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Using frm As New frmCalculatePLAndBS(Me)
            frm.ShowDialog()
        End Using

    End Sub
    Public Async Sub CalProfAndBS(ByVal store_ As String)
        Try
            Dim st As String = store_
            If store_ = "All" Then
                st = ""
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
                MsgBox("Profit and Loss for " & store_ & "  Complete!")
                BSCalculate()
            Else
                MsgBox(rtn)
            End If
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
        End Try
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
    Private Sub BtnRadtBackColor()
        btnFifo.BackColor = Color.White
        btnFifo.ForeColor = Color.Black

        btnLifo.BackColor = Color.White
        btnLifo.ForeColor = Color.Black

        btnAvg.BackColor = Color.White
        btnAvg.ForeColor = Color.Black
    End Sub
    Private Sub btnFifo_Click(sender As Object, e As EventArgs) Handles btnFifo.Click, btnLifo.Click, btnAvg.Click
        BtnRadtBackColor()
        Dim lbl As Label = CType(sender, Label)
        lbl.BackColor = Color.FromArgb(26, 92, 107)
        lbl.ForeColor = Color.White
    End Sub
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles lblPL.Click
        If P_Rpt_PL = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        lblBsInfo.Visible = False
        UIColor()
        lblPL.Font = Ft14b
        lblPL.ForeColor = Color.White

        lblPLTotalSale.Text = "0"
        lblPLCOGS.Text = "0"
        lblPLGp.Text = "0"
        lblPLExpenses.Text = "0"
        lblPLNetProfit.Text = "0"
        grpVisivle()
        pnlPL.Visible = True
        Using frm As New frmFindPL(Me)
            frm.ShowDialog()
        End Using
        Button5.Visible = True
        Button6.Visible = True
    End Sub
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles lblBS.Click
        If P_Rpt_Balance = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        UIColor()
        lblBS.Font = Ft14b
        lblBS.ForeColor = Color.White

        Button5.Visible = True
        grpVisivle()
        pnlBalanceSheet.Visible = True
        Using frm As New FrmFindBS(Me)
            frm.ShowDialog()
        End Using
    End Sub
    Private Sub btnCF_Click(sender As Object, e As EventArgs) Handles lblCF.Click
        lblCashFlow.Text = "0"
        If P_Rpt_CF = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If

        UIColor()
        lblCF.Font = Ft14b
        lblCF.ForeColor = Color.White

        grpVisivle()
        pnlCF.Visible = True
        Using frm As New frmFindCF(Me)
            frm.ShowDialog()
        End Using
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles lblRA.Click
        If P_Acc_Lgr = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        UIColor()
        lblRA.Font = Ft14b
        lblRA.ForeColor = Color.White

        grpVisivle()
        pnlRatio.Visible = True
        Using frm As New FrmFindRatio(Me)
            frm.ShowDialog()
        End Using
    End Sub
    Private Sub DgvBS_Adj()
        Dgv_BS.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        With Dgv_BS.Columns
            .Item("clm1").FillWeight = 35
            .Item("clm2").FillWeight = 15
            .Item("clm3").FillWeight = 15
            .Item("clm4").FillWeight = 35
        End With
        'Dgv_BS.Columns("colNo").AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        'Dgv_BS.Columns("colNo").Width = 40

        Dgv_BS.Columns("clm2").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv_BS.Columns("clm2").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")

        Dgv_BS.Columns("clm4").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv_BS.Columns("clm4").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")

    End Sub
    'Private Async Sub BalanceSheet()

    '    'If cboBSMonth.SelectedIndex < 0 Then
    '    '    MsgBox("Select Month!")
    '    '    Exit Sub
    '    'End If

    '    If cboBSYear.Text = "" Then
    '        MsgBox("Select Year!")
    '        Exit Sub
    '    End If

    '    Dgv_Ratio.Rows.Clear()
    '    dt_right.Rows.Clear()
    '    dt_left.Rows.Clear()
    '    Dgv_BS.Rows.Clear()
    '    'New Here
    '    lblBS_Cash.Text = "0"
    '    lblBS_Item.Text = "0"
    '    lblBS_YaYanShi.Text = "0"
    '    lblBS_PaYanShi.Text = "0"
    '    lblBS_Fix.Text = "0"
    '    lblBS_PrvProfit.Text = "0"
    '    Dim jsonObject As New JObject()
    '    jsonObject("RegKey") = RegKey
    '    jsonObject("BsYear") = CInt(ChangeNumber(cboBSYear.Text))
    '    jsonObject("BsMonth") = cboBSMonth.SelectedIndex ' CStr(cboBSMonth.SelectedIndex) 'CStr(cboBSMonth.SelectedIndex + 1)
    '    Dim jsonToSend As String = jsonObject.ToString()
    '    Dim dt As DataTable
    '    Me.Cursor = Cursors.WaitCursor
    '    Dim api As ApiResult = Await PostJsonToApi_DT("RptPro/BalanceSheetGet_dt_3", jsonToSend)
    '    Me.Cursor = Cursors.Arrow
    '    If api.Success Then
    '        dt = api.Table
    '    Else
    '        MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
    '        Exit Sub
    '    End If
    '    'End New
    '    Dim CashBank As Double = 0
    '    Dim StkValue As Double = 0
    '    Dim YaYanShi As Double = 0
    '    Dim PayYanShi As Double = 0
    '    Dim FixAmt As Double = 0
    '    Dim thisYrProfit As Double = 0
    '    If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
    '        BuildBS_Aligned(dt)
    '        For i As Integer = 0 To dt.Rows().Count - 1
    '            With dt.Rows(i)
    '                If .Item("Type") = "CAClosingCash" Then CashBank += .Item("Amt_m")
    '                If .Item("Type") = "CAClosingBank" Then CashBank += .Item("Amt_m")
    '                If .Item("Type") = "StkInvAmt" Then StkValue += .Item("Amt_m")
    '                If .Item("Type") = "AccReceive" Then YaYanShi += .Item("Amt_m")
    '                If .Item("Type") = "AccountsPayable" Then PayYanShi += .Item("Amt_p")
    '                If .Item("Type") = "TotalFixed" Then FixAmt += .Item("Amt_m")
    '                If .Item("Type") = "AllProfitYearly" Then thisYrProfit += .Item("Amt_p")
    '            End With
    '        Next
    '        lblBS_Cash.Text = Tp(CashBank)
    '        lblBS_Item.Text = Tp(StkValue)
    '        lblBS_YaYanShi.Text = Tp(YaYanShi)
    '        lblBS_PaYanShi.Text = Tp(PayYanShi)
    '        lblBS_Fix.Text = Tp(FixAmt)
    '        lblBS_PrvProfit.Text = Tp(thisYrProfit)
    '        'LoadAll_BS()
    '        Rpt_Print_Label = "Balance Sheet"
    '        Rpt_Print_Dgv = Dgv_BS
    '    End If
    'End Sub
    Public Async Sub FindBalanceSheet(ByVal yr_ As Integer, ByVal mth_ As Integer, ByVal getInfo As String)
        'If cboBSYear.Text = "" Then
        '    MsgBox("Select Year!")
        '    Exit Sub
        'End If
        lblBsInfo.Visible = True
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
        jsonObject("BsYear") = yr_ ' CInt(ChangeNumber(cboBSYear.Text))
        jsonObject("BsMonth") = mth_ ' cboBSMonth.SelectedIndex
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
            lblBsInfo.Text = getInfo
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
            Rpt_Print_Label = "Balance Sheet"
            Rpt_Print_Dgv = Dgv_BS
        End If
    End Sub
    Public Async Sub FindCashFlow(ByVal fYear As Integer, ByVal fMonth As Integer, ByVal tYear As Integer, ByVal tMonth As Integer, ByVal fInfo As String)
        Try
            Dgv_Tri.Rows.Clear()
            lblBsInfo.Visible = True
            lblCashFlow.Text = "0"

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("st_Year") = fYear  'fYear 'CInt(ChangeNumber(cboYear.Text))
            jsonObject("st_Month") = fMonth ' CboFromMonth.SelectedIndex
            jsonObject("ed_Year") = tYear 'CInt(ChangeNumber(cboYearTo.Text))
            jsonObject("ed_Month") = tMonth ' cboMonth.SelectedIndex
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
                        Dgv_Tri.Rows(i).Cells(0).Value = .Item("AID").ToString
                        Dgv_Tri.Rows(i).Cells(1).Value = .Item("Description").ToString
                        Dgv_Tri.Rows(i).Cells(2).Value = .Item("Amount")
                        If .Item("ft") = 0 Then
                            Dgv_Tri.Rows(i).Cells(1).Style.Font = Ft14
                            Dgv_Tri.Rows(i).Cells(2).Style.Font = Ft14
                        Else
                            Dgv_Tri.Rows(i).Cells(1).Style.Font = Ft14b
                            Dgv_Tri.Rows(i).Cells(2).Style.Font = Ft14b
                        End If
                    End With
                Next
                lblBsInfo.Text = fInfo
                lblCashFlow.Text = "0"
                Rpt_Print_Label = "Tiral Balance (" & fInfo & ")"
                Rpt_Print_Dgv = Dgv_Tri
            End If

        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox(ex.Message)
        End Try
    End Sub

    Public Async Sub Ratio(ByVal yr_ As Integer, ByVal mth_ As Integer, ByVal info_ As String)
        Dgv_Ratio.Rows.Clear()

        'If cboBSMonth.Text = "" Then
        '    MsgBox("Select Month!")
        '    Exit Sub
        'End If
        'If cboBSYear.Text = "" Then
        '    MsgBox("Select Year!")
        '    Exit Sub
        'End If
        lblBsInfo.Visible = True
        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("st_Year") = yr_ ' CInt(ChangeNumber(cboBSYear.Text))
        jsonObject("st_Month") = mth_ ' cboBSMonth.SelectedIndex ' + 1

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
            lblBsInfo.Text = info_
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

            Rpt_Print_Label = "Ratio Analysis		 (" & info_ & ")"
            Rpt_Print_Dgv = Dgv_Ratio
        End If

    End Sub

End Class

