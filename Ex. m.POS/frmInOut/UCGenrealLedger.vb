Imports System.Threading
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.ListView
Imports Newtonsoft.Json.Linq
Imports Spire.Pdf.Exporting.XPS.Schema

Public Class UCGenrealLedger
    Public Shared U As UCGenrealLedger
    Public Shared dt_ As DataTable = New DataTable()
    Public Sub New()
        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
            'Throw New Exception("UCRegisterItem must be created on STA thread")
            Exit Sub
        End If
        InitializeComponent()
        U = Me
    End Sub
    Public Sub LoadIni()
        If dt_.Columns.Count = 0 Then
            dt_.Columns.AddRange(New DataColumn() {
          New DataColumn("Title", GetType(String)),
          New DataColumn("Plus", GetType(String)),
           New DataColumn("Minus", GetType(String)),
            New DataColumn("Action", GetType(String)),
               New DataColumn("Color", GetType(Font))
          })
        End If
        loadData()

        cboDate.SelectedIndex = 0
        cboDate.Visible = True

        If x_VrInPoint = True Then
            DgvRow.Columns(1).DefaultCellStyle.Format = "N2"
            DgvRow.Columns(2).DefaultCellStyle.Format = "N2"

            DgvDetails.Columns(2).DefaultCellStyle.Format = "N2"
        Else
            DgvRow.Columns(1).DefaultCellStyle.Format = "N0"
            DgvRow.Columns(2).DefaultCellStyle.Format = "N0"

            DgvDetails.Columns(2).DefaultCellStyle.Format = "N0"
        End If
    End Sub
    Private Sub loadData()
        DesignDGV(DgvRow)
        DesignDGV(DgvDetails)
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
            .DefaultCellStyle.SelectionBackColor = Color.White ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
            .RowTemplate.Height = 38
        End With
    End Sub
    Public Sub AddRow(ByVal Acc As String, ByVal plus As String, ByVal minus As String, ByVal act As String, ByVal f1 As Font)
        dt_.Rows.Add(New Object() {Acc, plus, minus, act, f1})
    End Sub
    Public Sub AssignToRow(ByVal Acc As String, ByVal plus As String, ByVal minus As String, ByVal act As String, ByVal f1 As Font, ByVal dte As String)
        DgvRow.Rows.Add()
        Dim rw As Integer = DgvRow.Rows.Count - 1
        DgvRow.Rows(rw).Cells(0).Value = Acc
        DgvRow.Rows(rw).Cells(1).Value = plus
        DgvRow.Rows(rw).Cells(2).Value = minus
        DgvRow.Rows(rw).Cells(3).Value = act
        DgvRow.Rows(rw).Cells(4).Value = dte
        DgvRow.Rows(rw).Cells(0).Style.Font = f1
    End Sub
    Private Sub DataSetFrom_()
        Me.Cursor = Cursors.WaitCursor
        Dim stDate As String = "" ' New Date(Today.Year, Today.Month, 1)   ' လ current ရဲ့ 1ရက်
        Dim edDate As String = "" 'Today.ToString("yyyy-MM-dd")         ' လက်ရှိ Date အပြည့်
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
        End Select

        '  Dim q As String = "Select IDate,Store,rKey,Description,Amt,Amt_b From dbo.fn_CashBookSummaryToday(NULL, N'mPosReg7764');" -- NULL ထည့်ရင် Store အားလုံး
        Try

            DgvRow.Rows.Clear()
            dt_.Rows.Clear()
            Dim st = ""
            If (cboStore.Text <> "") Then st = cboStore.Text
            'Dim dt As DataTable = Api_DtTable("http://" & ApiUrl & "/api/Cash/getLedger_SP_dt/" & DbName & "/" & cboDate.Text & "/" & st & "/" & RegKey & "/" & 1 & "/" & stDate & "/" & edDate)
            'Dim dt As DataTable = getLedger_SP_dt(cboStore.Text, stDate, edDate, 1) 'empty ဆို ရင် အားလုံး
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("cboDate") = cboDate.Text
            jsonObject("cboStore") = st
            jsonObject("isLedger") = 1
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
            End If
            LoadToDgv(cboDate.Text)
            Rpt_Print_Label = "Ledger (" & stDate & " to " & edDate & ")"
            Rpt_Print_Dgv = DgvRow
        Catch ex As Exception

        End Try
        cboDate.SelectedIndex = 0
        Me.Cursor = Cursors.Arrow
    End Sub
    Private Sub LoadToDgv(ByVal d As String)

        If dt_.Rows().Count > 0 Then
            For i As Integer = 0 To dt_.Rows().Count - 1
                Dim clr As Font = dt_.Rows(i).Item("Color")
                AssignToRow(dt_.Rows(i).Item("Title"), dt_.Rows(i).Item("Plus"), dt_.Rows(i).Item("Minus"), dt_.Rows(i).Item("Action"), clr, d)
            Next
        End If

    End Sub


    Private Sub PictureBox4_Click(sender As Object, e As EventArgs) Handles PictureBox4.Click
        DataSetFrom_()
    End Sub
    Private Sub DgvRow_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DgvRow.CellDoubleClick
        Me.Cursor = Cursors.WaitCursor
        Try
            Dim senderGrid = DirectCast(sender, DataGridView)
            If TypeOf senderGrid.Columns(e.ColumnIndex) Is DataGridViewTextBoxColumn AndAlso
            e.RowIndex >= 0 Then
                Dim chk As String = DgvRow.CurrentRow.Cells(3).Value.ToString
                If e.ColumnIndex = 0 Then
                    DetailClick(chk, DgvRow.CurrentRow.Cells(4).Value.ToString, DgvRow.CurrentRow.Cells(0).Value.ToString)
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        Me.Cursor = Cursors.Arrow
    End Sub

    '    Dim stDate As String = "" ' New Date(Today.Year, Today.Month, 1)   ' လ current ရဲ့ 1ရက်
    '    Dim edDate As String = "" 'Today.ToString("yyyy-MM-dd")         ' လက်ရှိ Date အပြည့်
    '    Select Case cboDate.Text
    '        Case "Today"
    '            stDate = Today.ToString("yyyy-MM-dd")
    '            edDate = Today.ToString("yyyy-MM-dd")
    '        Case "This Week"
    '            Dim today As Date = Date.Today
    '            ' Sunday = 0, Monday = 1, ... Saturday = 6
    '            Dim dow As Integer = CInt(today.DayOfWeek)

    '            ' Monday ကို start of week လိုချင်တာမလားဆိုတော့
    '            ' Sunday (0) ဆိုရင် 6 နေ့နောက်သွား, အခြားနေ့တွေဆိုရင် dow - 1 နဲ့နောက်သွား
    '            Dim offset As Integer = If(dow = 0, -6, (1 - dow))

    '            Dim startOfWeek As Date = today.AddDays(offset)
    '            Dim endOfWeek As Date = startOfWeek.AddDays(6)

    '            ' ဒီလထဲမှာ Clamp လုပ်ချင်ရင်
    '            Dim firstDayOfMonth As Date = New Date(today.Year, today.Month, 1)
    '            Dim lastDayOfMonth As Date = firstDayOfMonth.AddMonths(1).AddDays(-1)

    '            If startOfWeek < firstDayOfMonth Then
    '                startOfWeek = firstDayOfMonth
    '            End If
    '            If endOfWeek > lastDayOfMonth Then
    '                endOfWeek = lastDayOfMonth
    '            End If
    '            stDate = startOfWeek.ToString("yyyy-MM-dd")
    '            edDate = endOfWeek.ToString("yyyy-MM-dd")
    '        Case "This Month"
    '            Dim mth As Date = New Date(Today.Year, Today.Month, 1)
    '            stDate = mth
    '            edDate = mth.AddMonths(1).AddDays(-1)
    '        Case "Custom"
    '            stDate = txtSDate.Text
    '            edDate = txtEDate.Text
    '    End Select

    '    Dim dt As String = " and IDate Between '" & stDate & "' and '" & edDate & "'"
    '    DgvDetails.DataSource = Nothing
    '    Select Case cName
    '        Case "SLE"
    '            'လအလိုက် group ဖြင့် ပြရန်
    '            Dim a As String = "Select CONVERT(VARCHAR, IDate, 103) as IDate,VNo,(InAmt + InAmt_b) as Amt from TblBalance Where Store = N'" &
    '                LoginStore & "' and rKey = '" & RegKey & "' and Type ='SLE' and isCrdSale = '0'" & dt
    '            ShowDetails(a)

    '        Case "CrdSale"
    '            Dim a As String = "Select CONVERT(VARCHAR, IDate, 103) as IDate,VNo,(InAmt + InAmt_b) as Amt from TblBalance Where Store = N'" &
    '                LoginStore & "' and rKey = '" & RegKey & "' and Type ='SLE' and isCrdSale = '1'" & dt
    '            ShowDetails(a)

    '        Case "CInByAmt"
    '            Dim sq_ As String = "SELECT  CONVERT(VARCHAR,d.IDate, 103) as IDate,j.CName as VNo,(d.InAmt + d.InAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblCProfile AS j
    'ON j.AID = d.CAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type IN ('CInByAmt', 'CInByVou')  AND d.CAID > 0 " & dt & ";"
    '            ShowDetails(sq_)

    '        Case "CInSaYan"
    '            Dim sq_ As String = "SELECT  CONVERT(VARCHAR,d.IDate, 103) as IDate,j.CName as VNo,(d.InAmt + d.InAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblCProfile AS j
    'ON j.AID = d.CAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type = 'CInSaYan'  AND d.CAID > 0 " & dt & ";"
    '            ShowDetails(sq_)

    '        Case "CInCODYa"
    '            Dim sq_ As String = "SELECT  CONVERT(VARCHAR,d.IDate, 103) as IDate,j.DName as VNo,(d.InAmt + d.InAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblDProfile AS j
    'ON j.AID = d.DliAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type = 'CInCODYa'  AND d.DliAID > 0 " & dt & ";"
    '            ShowDetails(sq_)

    '        Case "CInYaYanShiYa"
    '            Dim sq_ As String = "SELECT  CONVERT(VARCHAR,d.IDate, 103) as IDate,j.CName as VNo,(d.InAmt + d.InAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblCProfile AS j
    'ON j.AID = d.CAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type = 'CInYaYanShiYa'  AND d.CAID > 0 " & dt & ";"
    '            ShowDetails(sq_)

    '        Case "SInSaYanBack"
    '            Dim sq_ As String = "SELECT  CONVERT(VARCHAR,d.IDate, 103) as IDate,j.SName as VNo,(d.InAmt + d.InAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblSProfile AS j
    'ON j.AID = d.SAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type = 'SInSaYanBack'  AND d.SAID > 0 " & dt & ";"
    '            ShowDetails(sq_)

    '        Case "SInYaYanShiYa"
    '            Dim sq_ As String = "SELECT  CONVERT(VARCHAR,d.IDate, 103) as IDate,j.SName as VNo,(d.InAmt + d.InAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblSProfile AS j
    'ON j.AID = d.SAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type = 'SInYaYanShiYa'  AND d.SAID > 0 " & dt & ";"
    '            ShowDetails(sq_)

    '        Case "OthInKyoYa"
    '            Dim sq_ As String = "SELECT  CONVERT(VARCHAR,d.IDate, 103) as IDate,j.CName as VNo,(d.InAmt + d.InAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblOProfile AS j
    'ON j.AID = d.OAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type = 'OthInKyoYa'  AND d.OAID > 0 " & dt & ";"
    '            ShowDetails(sq_)

    '        Case "OthInBnk"
    '            Dim sq_ As String = "SELECT  CONVERT(VARCHAR,d.IDate, 103) as IDate,j.CName as VNo,(d.InAmt + d.InAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblOProfile AS j
    'ON j.AID = d.OAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type = 'OthInBnk'  AND d.OAID > 0 " & dt & ";"
    '            ShowDetails(sq_)

    '        Case "OthInGenYa"
    '            Dim sq_ As String = "SELECT  CONVERT(VARCHAR,d.IDate, 103) as IDate,j.CName as VNo,(d.InAmt + d.InAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblOProfile AS j
    'ON j.AID = d.OAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type = 'OthInGenYa'  AND d.OAID > 0 " & dt & ";"
    '            ShowDetails(sq_)
    '        Case "TrIn"
    '            Dim Sq_ As String = "Select CONVERT(VARCHAR,d.IDate, 103) as IDate,Title as VNo,(InAmt + InAmt_b) as Amt from TblBalance Where Store = N'" &
    '                LoginStore & "' and rKey = '" & RegKey & "' and Type ='TrIn'" & dt
    '            ShowDetails(Sq_)

    '        Case "pReturn"
    '            Dim Sq_ As String = "Select CONVERT(VARCHAR,IDate, 103) as IDate,Title as VNo,(InAmt + InAmt_b) as Amt from TblBalance Where Store = N'" &
    '                LoginStore & "' and rKey = '" & RegKey & "' and Type = 'PRA'" & dt
    '            ShowDetails(Sq_)
    '            '########################## out #####################
    '        Case "PUR"
    '            Dim Sq_ As String = "Select  CONVERT(VARCHAR,IDate, 103) as IDate,VNo,(OutAmt + OutAmt_b) as Amt from TblBalance Where Store = N'" &
    '                LoginStore & "' and rKey = '" & RegKey & "' and Type = 'PUR' and isCrdPurchase = 0" & dt
    '            ShowDetails(Sq_)
    '        Case "CrdPUR"
    '            Dim Sq_ As String = "Select  CONVERT(VARCHAR,IDate, 103) as IDate,VNo,(OutAmt + OutAmt_b) as Amt  from TblBalance Where Store = N'" &
    '                LoginStore & "' and rKey = '" & RegKey & "' and Type = 'PUR' and isCrdPurchase = 1" & dt
    '            ShowDetails(Sq_)

    '        Case "COutPayYanShiPay"
    '            Dim sq_ As String = "SELECT  CONVERT(VARCHAR,d.IDate, 103) as IDate,j.SName as VNo,(d.OutAmt + d.OutAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblSProfile AS j
    'ON j.AID = d.SAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type = 'COutPayYanShiPay'  AND d.SAID > 0 " & dt & ";"
    '            ShowDetails(sq_)

    '        Case "COutSaYanBack"
    '            Dim sq_ As String = "SELECT CONVERT(VARCHAR,d.IDate, 103) as IDate,j.SName as VNo,(d.OutAmt + d.OutAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblCProfile AS j
    'ON j.AID = d.CAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type = 'COutSaYanBack'  AND d.CAID > 0 " & dt & ");"
    '            ShowDetails(sq_)

    '        Case "SOutByAmt"
    '            Dim sq_ As String = "SELECT  CONVERT(VARCHAR,d.IDate, 103) as IDate,j.SName as VNo,(d.OutAmt + d.OutAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblSProfile AS j
    'ON j.AID = d.SAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type IN ('SOutByAmt', 'SOutByVou')  AND d.SAID > 0 " & dt & ";"
    '            ShowDetails(sq_)

    '        Case "SOutSaYanPay"
    '            Dim sq_ As String = "SELECT  CONVERT(VARCHAR,d.IDate, 103) as IDate,j.SName as VNo,(d.OutAmt + d.OutAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblSProfile AS j
    'ON j.AID = d.SAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type = 'SOutSaYanPay'  AND d.SAID > 0  " & dt & ";"
    '            ShowDetails(sq_)

    '        Case "SOutPayYanShiPay"
    '            Dim sq_ As String = "SELECT  CONVERT(VARCHAR,d.IDate, 103) as IDate,j.SName as VNo,(d.OutAmt + d.OutAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblSProfile AS j
    'ON j.AID = d.SAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type = 'SOutPayYanShiPay'  AND d.SAID > 0  " & dt & ";"
    '            ShowDetails(sq_)

    '        Case "SOutConsg"
    '            Dim sq_ As String = "SELECT  CONVERT(VARCHAR,d.IDate, 103) as IDate,j.SName as VNo,(d.OutAmt + d.OutAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblSProfile AS j
    'ON j.AID = d.SAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type = 'SOutConsg'  AND d.SAID > 0 " & dt & ";"
    '            ShowDetails(sq_)

    '        Case "OthOutKyoAmt"
    '            Dim sq_ As String = "SELECT  CONVERT(VARCHAR,d.IDate, 103) as IDate,j.CName as VNo,(d.OutAmt + d.OutAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblOProfile AS j
    'ON j.AID = d.OAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type = 'OthOutKyoAmt'  AND d.OAID > 0 " & dt & ";"
    '            ShowDetails(sq_)

    '        Case "SOutBankAmt"
    '            Dim sq_ As String = "SELECT  CONVERT(VARCHAR,d.IDate, 103) as IDate,j.CName as VNo,(d.OutAmt + d.OutAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblOProfile AS j
    'ON j.AID = d.OAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type = 'SOutBankAmt'  AND d.OAID > 0 " & dt & ";"
    '            ShowDetails(sq_)

    '        Case "Refund"
    '            Dim Sq_ As String = "Select CONVERT(VARCHAR,IDate, 103) as IDate,VNo,(OutAmt + OutAmt_b) as Amt  from TblBalance Where Store = N'" &
    '                LoginStore & "' and rKey = '" & RegKey & "' and Type = 'SRA'" & dt
    '            ShowDetails(Sq_)

    '        Case "VCost"
    '            Dim Sq_ As String = "Select CONVERT(VARCHAR,IDate, 103) as IDate,Title as VNo,(OutAmt + OutAmt_b) as Amt  from TblBalance Where Store = N'" &
    '                LoginStore & "' and rKey = '" & RegKey & "' and Type = N'VC§'" & dt
    '            ShowDetails(Sq_)

    '        Case "OutSyFixed"
    '            Dim Sq_ As String = "Select CONVERT(VARCHAR,IDate, 103) as IDate,Title as VNo,(OutAmt + OutAmt_b) as Amt  from TblBalance Where Store = N'" &
    '                LoginStore & "' and rKey = '" & RegKey & "' and Type = 'OutSyFixed'" & dt
    '            ShowDetails(Sq_)

    '        Case "OutFxAsst"
    '            Dim Sq_ As String = "Select CONVERT(VARCHAR,IDate, 103) as IDate,Title as VNo,(OutAmt + OutAmt_b) as Amt  from TblBalance Where Store = N'" &
    '                LoginStore & "' and rKey = '" & RegKey & "' and Type = 'OutFxAsst'" & dt
    '            ShowDetails(Sq_)

    '        Case "pDrawing"
    '            Dim Sq_ As String = "Select CONVERT(VARCHAR,IDate, 103) as IDate,Title as VNo,(OutAmt + OutAmt_b) as Amt  from TblBalance Where Store = N'" &
    '                LoginStore & "' and rKey = '" & RegKey & "' and Type = N'PD§'" & dt
    '            ShowDetails(Sq_)

    '        Case "TrOut"
    '            Dim Sq_ As String = "Select CONVERT(VARCHAR,d.IDate, 103) as IDate,Title as VNo,(OutAmt + OutAmt_b) as Amt  from TblBalance Where Store = N'" &
    '                LoginStore & "' and rKey = '" & RegKey & "' and Type = 'TrOut'" & dt
    '            ShowDetails(Sq_)
    '        Case "Expense§"
    '            Dim Sq_ As String = "Select CONVERT(VARCHAR,IDate, 103) as IDate,Abt as VNo,SUM(OutAmt + OutAmt_b) as Amt From TblBalance Where  rKey = '" +
    '                RegKey + "' and Type = N'Expense§'" & dt & " and Title = N'" & DgvRow.CurrentRow.Cells(0).Value.ToString & "'  Group By Abt,rKey,Type,IDate"
    '            ShowDetails(Sq_)
    '    End Select
    Private Sub DetailClick(ByVal cName As String, ByVal d As String, ByVal title_ As String)
        Try
            Select Case cName
                Case "SLE", "CrdSale", "CInByAmt", "CInSaYan", "CInCODYa", "CInYaYanShiYa", "SInSaYanBack", "SInYaYanShiYa", "OthInKyoYa", "OthInBnk", "OthInGenYa", "PrepaidRecv", "TrIn", "PRA", "PUR", "CrdPUR",
                      "COutPayYanShiPay", "COutSaYanBack", "SOutByAmt", "SOutSaYanPay", "SOutPayYanShiPay", "SOutConsg", "OthOutKyoAmt", "SOutBankAmt", "Refund", "VCost", "OutSyFixed", "OutFxAsst", "PD§",
                      "TrOut", "OutFxAsstConPaid", "PrepaidExp", "Expense§"
                    Exit Select
                Case Else
                    MsgBox("ဒီခေါင်းစဉ်ကို အသေးစိတ်ကြည့်မရပါ")
                    Exit Sub
            End Select

            Dim stDate As String = txtSDate.Value.ToString("yyyy-MM-dd")
            Dim edDate As String = txtEDate.Value.ToString("yyyy-MM-dd")
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("cboDate") = d
            jsonObject("cName") = cName
            jsonObject("Title") = DgvRow.CurrentRow.Cells(0).Value.ToString
            jsonObject("txtSDate") = stDate
            jsonObject("txtEDate") = edDate
            jsonObject("LoginStore") = LoginStore
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Cash/getLedger_DetailClick_2", jsonToSend)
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
                    .ColumnCount = 3
                    .Columns(0).DataPropertyName = "IDate"
                    .Columns(1).DataPropertyName = "VNo"
                    .Columns(2).DataPropertyName = "Amt"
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

        cboDate.SelectedIndex = 0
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
    '                .ColumnCount = 3
    '                .Columns(0).DataPropertyName = "IDate"
    '                .Columns(1).DataPropertyName = "VNo"
    '                .Columns(2).DataPropertyName = "Amt"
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

    Private Sub UCGenrealLedger_Load(sender As Object, e As EventArgs) Handles Me.Load
        cboStore.DataSource = Store_Table
        cboStore.DisplayMember = "Store"
        cboDate.SelectedIndex = 0
        cboStore.Text = LoginStore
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
