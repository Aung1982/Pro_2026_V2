Imports System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder
Imports System.Data.Entity.Migrations
Imports System.Data.SqlClient

Public Class UCGenrealLedger
    Public Shared U As UCGenrealLedger
    Public Shared dt_ As DataTable = New DataTable()
    Public Sub New()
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
    Public Sub AssignToRow(ByVal Acc As String, ByVal plus As String, ByVal minus As String, ByVal act As String, ByVal f1 As Font)
        DgvRow.Rows.Add()
        Dim rw As Integer = DgvRow.Rows.Count - 1
        DgvRow.Rows(rw).Cells(0).Value = Acc
        DgvRow.Rows(rw).Cells(1).Value = plus
        DgvRow.Rows(rw).Cells(2).Value = minus
        DgvRow.Rows(rw).Cells(3).Value = act
        DgvRow.Rows(rw).Cells(0).Style.Font = f1
    End Sub
    Private Sub DataSetFrom_()
        Me.Cursor = Cursors.WaitCursor
        '  Dim q As String = "Select IDate,Store,rKey,Description,Amt,Amt_b From dbo.fn_CashBookSummaryToday(NULL, N'mPosReg7764');" -- NULL ထည့်ရင် Store အားလုံး
        Try
            DgvRow.Rows.Clear()
            dt_.Rows.Clear()
            Dim dt As DataTable = getLedger_SP_dt(LoginStore, txtSDate.Text, txtEDate.Text, 1) 'empty ဆို ရင် အားလုံး
            If dt.Rows().Count > 0 Then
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
            LoadToDgv()
        Catch ex As Exception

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


    Private Sub PictureBox4_Click(sender As Object, e As EventArgs) Handles PictureBox4.Click
        DataSetFrom_()
        'pnlLoading.Visible = True
        'dt_.Rows.Clear()
        'DgvDetails.DataSource = Nothing
        'DgvRow.Rows.Clear()
        'BackgroundWorker1.RunWorkerAsync()
    End Sub
    Private Sub DgvRow_CellContentClick(sender As System.Object, e As DataGridViewCellEventArgs) Handles DgvRow.CellContentClick
        Try
            Dim senderGrid = DirectCast(sender, DataGridView)
            If TypeOf senderGrid.Columns(e.ColumnIndex) Is DataGridViewTextBoxColumn AndAlso
            e.RowIndex >= 0 Then
                Dim chk As String = DgvRow.CurrentRow.Cells(3).Value.ToString
                If e.ColumnIndex = 0 Then
                    Label1.Text = "Details: " & DgvRow.CurrentRow.Cells(0).Value.ToString
                    DetailClick(chk)
                End If
            End If
        Catch ex As Exception
            MsgBox("error: " & ex.Message)
        End Try

    End Sub
    Private Sub DetailClick(ByVal cName As String)
        Dim dt As String = " and IDate Between '" & txtSDate.Text & "' and '" & txtEDate.Text & "'"
        DgvDetails.DataSource = Nothing
        Select Case cName
            Case "SLE"
                Dim a As String = "Select CONVERT(VARCHAR, IDate, 103) as IDate,VNo,(InAmt + InAmt_b) as Amt from TblBalance Where Store = N'" &
                    LoginStore & "' and rKey = '" & RegKey & "' and Type ='SLE' and isCrdSale = '0'" & dt
                ShowDetails(a)

            Case "CrdSale"
                Dim a As String = "Select CONVERT(VARCHAR, IDate, 103) as IDate,VNo,(InAmt + InAmt_b) as Amt from TblBalance Where Store = N'" &
                    LoginStore & "' and rKey = '" & RegKey & "' and Type ='SLE' and isCrdSale = '1'" & dt
                ShowDetails(a)

            Case "CInByAmt"
                Dim sq_ As String = "SELECT  CONVERT(VARCHAR,d.IDate, 103) as IDate,j.CName as VNo,(d.InAmt + d.InAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblCProfile AS j
    ON j.AID = d.CAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type IN ('CInByAmt', 'CInByVou')  AND d.CAID > 0 " & dt & ";"
                ShowDetails(sq_)

            Case "CInSaYan"
                Dim sq_ As String = "SELECT  CONVERT(VARCHAR,d.IDate, 103) as IDate,j.CName as VNo,(d.InAmt + d.InAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblCProfile AS j
    ON j.AID = d.CAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type = 'CInSaYan'  AND d.CAID > 0 " & dt & ";"
                ShowDetails(sq_)

            Case "CInCODYa"
                Dim sq_ As String = "SELECT  CONVERT(VARCHAR,d.IDate, 103) as IDate,j.DName as VNo,(d.InAmt + d.InAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblDProfile AS j
    ON j.AID = d.DliAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type = 'CInCODYa'  AND d.DliAID > 0 " & dt & ";"
                ShowDetails(sq_)

            Case "CInYaYanShiYa"
                Dim sq_ As String = "SELECT  CONVERT(VARCHAR,d.IDate, 103) as IDate,j.CName as VNo,(d.InAmt + d.InAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblCProfile AS j
    ON j.AID = d.CAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type = 'CInYaYanShiYa'  AND d.CAID > 0 " & dt & ";"
                ShowDetails(sq_)

            Case "SInSaYanBack"
                Dim sq_ As String = "SELECT  CONVERT(VARCHAR,d.IDate, 103) as IDate,j.SName as VNo,(d.InAmt + d.InAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblSProfile AS j
    ON j.AID = d.SAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type = 'SInSaYanBack'  AND d.SAID > 0 " & dt & ";"
                ShowDetails(sq_)

            Case "SInYaYanShiYa"
                Dim sq_ As String = "SELECT  CONVERT(VARCHAR,d.IDate, 103) as IDate,j.SName as VNo,(d.InAmt + d.InAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblSProfile AS j
    ON j.AID = d.SAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type = 'SInYaYanShiYa'  AND d.SAID > 0 " & dt & ";"
                ShowDetails(sq_)

            Case "OthInKyoYa"
                Dim sq_ As String = "SELECT  CONVERT(VARCHAR,d.IDate, 103) as IDate,j.CName as VNo,(d.InAmt + d.InAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblOProfile AS j
    ON j.AID = d.OAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type = 'OthInKyoYa'  AND d.OAID > 0 " & dt & ";"
                ShowDetails(sq_)

            Case "OthInBnk"
                Dim sq_ As String = "SELECT  CONVERT(VARCHAR,d.IDate, 103) as IDate,j.CName as VNo,(d.InAmt + d.InAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblOProfile AS j
    ON j.AID = d.OAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type = 'OthInBnk'  AND d.OAID > 0 " & dt & ";"
                ShowDetails(sq_)

            Case "OthInGenYa"
                Dim sq_ As String = "SELECT  CONVERT(VARCHAR,d.IDate, 103) as IDate,j.CName as VNo,(d.InAmt + d.InAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblOProfile AS j
    ON j.AID = d.OAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type = 'OthInGenYa'  AND d.OAID > 0 " & dt & ";"
                ShowDetails(sq_)
            Case "TrIn"
                Dim Sq_ As String = "Select CONVERT(VARCHAR,d.IDate, 103) as IDate,Title as VNo,(InAmt + InAmt_b) as Amt from TblBalance Where Store = N'" &
                    LoginStore & "' and rKey = '" & RegKey & "' and Type ='TrIn'" & dt
                ShowDetails(sq_)

            Case "pReturn"
                Dim Sq_ As String = "Select CONVERT(VARCHAR,IDate, 103) as IDate,Title as VNo,(InAmt + InAmt_b) as Amt from TblBalance Where Store = N'" &
                    LoginStore & "' and rKey = '" & RegKey & "' and Type = 'PRA'" & dt
                ShowDetails(sq_)
                '########################## out #####################
            Case "PUR"
                Dim Sq_ As String = "Select  CONVERT(VARCHAR,IDate, 103) as IDate,VNo,(OutAmt + OutAmt_b) as Amt from TblBalance Where Store = N'" &
                    LoginStore & "' and rKey = '" & RegKey & "' and Type = 'PUR' and isCrdPurchase = 0" & dt
                ShowDetails(Sq_)
            Case "CrdPUR"
                Dim Sq_ As String = "Select  CONVERT(VARCHAR,IDate, 103) as IDate,VNo,(OutAmt + OutAmt_b) as Amt  from TblBalance Where Store = N'" &
                    LoginStore & "' and rKey = '" & RegKey & "' and Type = 'PUR' and isCrdPurchase = 1" & dt
                ShowDetails(Sq_)

            Case "COutPayYanShiPay"
                Dim sq_ As String = "SELECT  CONVERT(VARCHAR,d.IDate, 103) as IDate,j.SName as VNo,(d.OutAmt + d.OutAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblSProfile AS j
    ON j.AID = d.SAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type = 'COutPayYanShiPay'  AND d.SAID > 0 " & dt & ";"
                ShowDetails(sq_)

            Case "COutSaYanBack"
                Dim sq_ As String = "SELECT CONVERT(VARCHAR,d.IDate, 103) as IDate,j.SName as VNo,(d.OutAmt + d.OutAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblCProfile AS j
    ON j.AID = d.CAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type = 'COutSaYanBack'  AND d.CAID > 0 " & dt & ");"
                ShowDetails(sq_)

            Case "SOutByAmt"
                Dim sq_ As String = "SELECT  CONVERT(VARCHAR,d.IDate, 103) as IDate,j.SName as VNo,(d.OutAmt + d.OutAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblSProfile AS j
    ON j.AID = d.SAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type IN ('SOutByAmt', 'SOutByVou')  AND d.SAID > 0 " & dt & ";"
                ShowDetails(sq_)

            Case "SOutSaYanPay"
                Dim sq_ As String = "SELECT  CONVERT(VARCHAR,d.IDate, 103) as IDate,j.SName as VNo,(d.OutAmt + d.OutAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblSProfile AS j
    ON j.AID = d.SAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type = 'SOutSaYanPay'  AND d.SAID > 0  " & dt & ";"
                ShowDetails(sq_)

            Case "SOutPayYanShiPay"
                Dim sq_ As String = "SELECT  CONVERT(VARCHAR,d.IDate, 103) as IDate,j.SName as VNo,(d.OutAmt + d.OutAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblSProfile AS j
    ON j.AID = d.SAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type = 'SOutPayYanShiPay'  AND d.SAID > 0  " & dt & ";"
                ShowDetails(sq_)

            Case "SOutConsg"
                Dim sq_ As String = "SELECT  CONVERT(VARCHAR,d.IDate, 103) as IDate,j.SName as VNo,(d.OutAmt + d.OutAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblSProfile AS j
    ON j.AID = d.SAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type = 'SOutConsg'  AND d.SAID > 0 " & dt & ";"
                ShowDetails(sq_)

            Case "OthOutKyoAmt"
                Dim sq_ As String = "SELECT  CONVERT(VARCHAR,d.IDate, 103) as IDate,j.CName as VNo,(d.OutAmt + d.OutAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblOProfile AS j
    ON j.AID = d.OAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type = 'OthOutKyoAmt'  AND d.OAID > 0 " & dt & ";"
                ShowDetails(sq_)

            Case "SOutBankAmt"
                Dim sq_ As String = "SELECT  CONVERT(VARCHAR,d.IDate, 103) as IDate,j.CName as VNo,(d.OutAmt + d.OutAmt_b) AS Amt FROM TblBalance AS d INNER JOIN TblOProfile AS j
    ON j.AID = d.OAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type = 'SOutBankAmt'  AND d.OAID > 0 " & dt & ";"
                ShowDetails(sq_)

            Case "Refund"
                Dim Sq_ As String = "Select CONVERT(VARCHAR,IDate, 103) as IDate,VNo,(OutAmt + OutAmt_b) as Amt  from TblBalance Where Store = N'" &
                    LoginStore & "' and rKey = '" & RegKey & "' and Type = 'SRA'" & dt
                ShowDetails(Sq_)

            Case "VCost"
                Dim Sq_ As String = "Select CONVERT(VARCHAR,IDate, 103) as IDate,Title as VNo,(OutAmt + OutAmt_b) as Amt  from TblBalance Where Store = N'" &
                    LoginStore & "' and rKey = '" & RegKey & "' and Type = N'VC§'" & dt
                ShowDetails(Sq_)

            Case "OutSyFixed"
                Dim Sq_ As String = "Select CONVERT(VARCHAR,IDate, 103) as IDate,Title as VNo,(OutAmt + OutAmt_b) as Amt  from TblBalance Where Store = N'" &
                    LoginStore & "' and rKey = '" & RegKey & "' and Type = 'OutSyFixed'" & dt
                ShowDetails(Sq_)

            Case "OutFxAsst"
                Dim Sq_ As String = "Select CONVERT(VARCHAR,IDate, 103) as IDate,Title as VNo,(OutAmt + OutAmt_b) as Amt  from TblBalance Where Store = N'" &
                    LoginStore & "' and rKey = '" & RegKey & "' and Type = 'OutFxAsst'" & dt
                ShowDetails(Sq_)

            Case "pDrawing"
                Dim Sq_ As String = "Select CONVERT(VARCHAR,IDate, 103) as IDate,Title as VNo,(OutAmt + OutAmt_b) as Amt  from TblBalance Where Store = N'" &
                    LoginStore & "' and rKey = '" & RegKey & "' and Type = N'PD§'" & dt
                ShowDetails(Sq_)

            Case "TrOut"
                Dim Sq_ As String = "Select CONVERT(VARCHAR,d.IDate, 103) as IDate,Title as VNo,(OutAmt + OutAmt_b) as Amt  from TblBalance Where Store = N'" &
                    LoginStore & "' and rKey = '" & RegKey & "' and Type = 'TrOut'" & dt
                ShowDetails(Sq_)
            Case "Expense§"
                Dim Sq_ As String = "Select CONVERT(VARCHAR,IDate, 103) as IDate,Abt as VNo,SUM(OutAmt + OutAmt_b) as Amt From TblBalance Where  rKey = '" +
                    RegKey + "' and Type = N'Expense§'" & dt & " and Title = N'" & DgvRow.CurrentRow.Cells(0).Value.ToString & "'  Group By Abt,rKey,Type,IDate"
                ShowDetails(Sq_)
        End Select
    End Sub
    Public Sub ShowDetails(ByVal sq As String) ', ByVal isVisi As Boolean)
        Try
            'CASE WHEN (InAmt = 0 and InAmtC > 0 and CuryRate >0 ) THEN  (CuryRate * InAmtC) ELSE InAmt END

            'CASE WHEN (OutAmt = 0 and OutAmtC > 0 and CuryRate >0 ) THEN  ISNULL(SUM((CuryRate * OutAmtC)),0) ELSE OutAmt END

            '            Dim k As String = "SELECT     ROUND(SUM(CASE WHEN isFOC = 0 THEN Qty * (Price + Tax - Discount) ELSE 0 END), 2) AS Total,VNo FROM TblSale AS S
            'WHERE Qty <> 0  AND IDate = '" & LoginDate & "'  AND isReturn = 0 GROUP BY VNo;"
            'DgvDetails.Columns(2).Visible = isVisi
            Me.Cursor = Cursors.WaitCursor
            Dim dt As DataTable
            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            da = New SqlDataAdapter(sq, conn)
            da.Fill(ds, "E")
            dt = ds.Tables("E")
            With DgvDetails
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 3
                    .Columns(0).DataPropertyName = "IDate"
                    .Columns(1).DataPropertyName = "VNo"
                    .Columns(2).DataPropertyName = "Amt"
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
    '    Public Sub getLedger()
    '        Dim dt As String = " and IDate Between '" & txtSDate.Text & "' and '" & txtEDate.Text & "'"
    '        BackgroundWorker1.ReportProgress(0)

    '        AddRow("ဝင်ငွေများ", "", "", "", Ft11b)
    '        Dim CashSaleq As String = "Select Top(1) SUM(InAmt + InAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '  "' and Type ='SLE' and isCrdSale = '0'" & dt
    '        AddRow("လက်ငင်းအရောင်း", "", GetString_to_Double(CashSaleq), "CashSale", Ft11)
    '        BackgroundWorker1.ReportProgress(3)

    '        Dim crdSaleq As String = "Select Top(1) SUM(InAmt + InAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    ' "' and Type ='SLE' and isCrdSale = '1'" & dt
    '        AddRow("အကြွေးအရောင်း", "", GetString_to_Double(crdSaleq), "CrdSale", Ft11)
    '        BackgroundWorker1.ReportProgress(6)

    '        Dim a1 As String = "Select Top(1) SUM(InAmt + InAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '           "' and (Type ='CInByAmt' or Type = 'CInByVou') and CAID > 0" & dt
    '        AddRow("Customer ဆီမှ အကြွေးရငွေ", "", GetString_to_Double(a1), "CInByAmt", Ft11)
    '        BackgroundWorker1.ReportProgress(9)

    '        Dim a5 As String = "Select Top(1) SUM(InAmt + InAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '"' and Type ='CInSaYan' and CAID > 0" & dt
    '        AddRow("Customer ဆီမှ စရံရငွေ", "", GetString_to_Double(a5), "CInSaYan", Ft11)
    '        BackgroundWorker1.ReportProgress(12)

    '        Dim a9 As String = "Select Top(1) SUM(InAmt + InAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '"' and Type = 'CInCODYa' and DliAID > '0'" & dt
    '        AddRow("Customer ဆီမှ Deli COD ရငွေ", "", GetString_to_Double(a9), "CInCODYa", Ft11)
    '        BackgroundWorker1.ReportProgress(15)

    '        Dim a7 As String = "Select Top(1) SUM(InAmt + InAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '      "' and Type = 'CInYaYanShiYa' and CAID > '0'" & dt
    '        AddRow("Customer ဆီမှ ရရန်ရှိ (ရ)", "", GetString_to_Double(a7), "CInYaYanShiYa", Ft11)
    '        BackgroundWorker1.ReportProgress(18)

    '        Dim a17 As String = "Select Top(1) SUM(InAmt + InAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    ' "' and Type = 'SInSaYanBack'  and SAID > 0" & dt
    '        AddRow("Supplier ဆီမှ စရံပြန်အမ်း", "", GetString_to_Double(a17), "SInSaYanBack", Ft11)
    '        BackgroundWorker1.ReportProgress(21)

    '        Dim a21 As String = "Select Top(1) SUM(InAmt + InAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '"' and Type ='SInYaYanShiYa' and SAID >0" & dt
    '        AddRow("Supplier ဆီမှ ရရန်ရှိ (ရ)", "", GetString_to_Double(a21), "SInYaYanShiYa", Ft11)
    '        BackgroundWorker1.ReportProgress(24)

    '        Dim a29 As String = "Select Top(1) SUM(InAmt + InAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '"' and Type = 'OthInKyoYa'" & dt
    '        AddRow("အခြားဆီမှငွေပြန်ရ", "", GetString_to_Double(a29), "OthInKyoYa", Ft11) 'ကြိုငွေပြန်ရ ထည့်ထား
    '        BackgroundWorker1.ReportProgress(27)

    '        Dim a26 As String = "Select Top(1) SUM(InAmt + InAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '           "' and Type = 'OthInBnk'" & dt
    '        AddRow("အခြားဆီမှ ဘဏ်ချေးငွေရ", "", GetString_to_Double(a26), "OthInBnk", Ft11)
    '        BackgroundWorker1.ReportProgress(30)

    '        Dim a28 As String = "Select Top(1) SUM(InAmt + InAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '"' and Type = 'OthInGenYa'" & dt
    '        AddRow("အခြားဆီမှ အထွေထွေရ", "", GetString_to_Double(a28), "OthInGenYa", Ft11)
    '        BackgroundWorker1.ReportProgress(33)

    '        Dim a31 As String = "Select Top(1) SUM(InAmt + InAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '"' and Type = 'TrIn'" & dt
    '        AddRow("လုပ်ငန်းတွင်းလွှဲငွေ (ဝင်)", "", GetString_to_Double(a31), "TrIn", Ft11)
    '        BackgroundWorker1.ReportProgress(36)

    '        Dim a20 As String = "Select Top(1) SUM(InAmt + InAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '"' and Type ='PRA'" & dt
    '        AddRow("Purchase Return", "", GetString_to_Double(a20), "pReturn", Ft11)
    '        BackgroundWorker1.ReportProgress(39)

    '        AddRow("ထွက်ငွေများ", "", "", "", Ft11b) 'here

    '        Dim a13 As String = "Select Top(1) SUM(OutAmt+ OutAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '"' and Type = 'PUR' and isCrdPurchase = 0" & dt
    '        AddRow("ကုန်ပစ္စည်းဝယ်လက်ငင်း", GetString_to_Double(a13), "", "CashPurchase", Ft11)
    '        BackgroundWorker1.ReportProgress(42)

    '        Dim n1 As String = "Select Top(1) SUM(OutAmt+ OutAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '"' and Type = 'PUR' and isCrdPurchase = 1" & dt
    '        AddRow("ကုန်ပစ္စည်းအကြွေးဝယ်", GetString_to_Double(n1), "", "CrdPurchase", Ft11) 'New
    '        BackgroundWorker1.ReportProgress(45)

    '        Dim a8 As String = "Select Top(1) SUM(OutAmt + OutAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '    "' and Type = 'COutPayYanShiPay' and CAID > '0'" & dt
    '        AddRow("Customer ဆီသို့ ပေးရန်ရှိ (ပေး)", GetString_to_Double(a8), "", "COutPayYanShiPay", Ft11)
    '        BackgroundWorker1.ReportProgress(48)

    '        Dim a6 As String = "Select Top(1) SUM(OutAmt + OutAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '          "' and Type = 'COutSaYanBack' and CAID > '0'" & dt
    '        AddRow("Customer သို့စရံငွေပြန်အမ်း", GetString_to_Double(a6), "", "COutSaYanBack", Ft11)
    '        BackgroundWorker1.ReportProgress(51)

    '        Dim a15 As String = "Select Top(1) SUM(OutAmt + OutAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '          "' and (Type = 'SOutByAmt' or Type ='SOutByVou') and SAID > '0'" & dt
    '        AddRow("Supplier ဆီသို့ အကြွေးဆပ်", GetString_to_Double(a15), "", "SOutByAmt", Ft11)
    '        BackgroundWorker1.ReportProgress(54)

    '        Dim a16 As String = "Select Top(1) SUM(OutAmt + OutAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '         "' and Type = 'SOutSaYanPay'  and SAID > 0" & dt
    '        AddRow("Supplier ဆီသို့ စရံပေး", GetString_to_Double(a16), "", "SOutSaYanPay", Ft11)
    '        BackgroundWorker1.ReportProgress(57)

    '        Dim a22 As String = "Select Top(1) SUM(OutAmt + OutAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '"' and Type ='SOutPayYanShiPay' and SAID >0" & dt
    '        AddRow("Supplier ဆီသို့ ပေးရန်ရှိ (ပေး)", GetString_to_Double(a22), "", "SOutPayYanShiPay", Ft11)
    '        BackgroundWorker1.ReportProgress(60)

    '        Dim a24 As String = "Select Top(1) SUM(OutAmt + OutAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '"' and Type ='SOutConsg' and SAID >0" & dt
    '        AddRow("Supplier ဆီသို့ Consigment ပေးငွေ", GetString_to_Double(a24), "", "SOutConsg", Ft11)
    '        BackgroundWorker1.ReportProgress(63)

    '        Dim a30 As String = "Select Top(1) SUM(OutAmt + OutAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '"' and Type = 'OthOutKyoAmt'" & dt
    '        AddRow("အခြားဆီသို့ ကြိုငွေပေး", GetString_to_Double(a30), "", "OthOutKyoAmt", Ft11)
    '        BackgroundWorker1.ReportProgress(66)

    '        Dim a27 As String = "Select Top(1) SUM(OutAmt + OutAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '    "' and Type = 'SOutBankAmt'" & dt
    '        AddRow("အခြားဆီသို့ ဘဏ်ချေးငွေဆပ်", GetString_to_Double(a27), "", "SOutBankAmt", Ft11)
    '        BackgroundWorker1.ReportProgress(69)

    '        Dim a2 As String = "Select Top(1) SUM(OutAmt + OutAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '     "' and Type = 'SRA'" & dt
    '        AddRow("Sale Refund", GetString_to_Double(a2), "", "Refund", Ft11)
    '        BackgroundWorker1.ReportProgress(72)

    '        AddRow("အသုံးစားရိတ်", "", "", "", Ft11b) 'ခေါင်းစဉ်
    '        load_Expense(dt)
    '        BackgroundWorker1.ReportProgress(82)
    '        'Loop
    '        Dim a25 As String = "Select Top(1) SUM(OutAmt + OutAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '"' and Type ='VC§'" & dt
    '        AddRow("Variable Cost", GetString_to_Double(a25), "", "VCost", Ft11)
    '        BackgroundWorker1.ReportProgress(85)

    '        AddRow("ပုံသေပိုင်", "", "", "", Ft11b) 'ခေါင်းစဉ်
    '        'load_FixedAsst(dt)
    '        Dim a11 As String = "Select Top(1) SUM(OutAmt + OutAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '"' and Type = 'OutSyFixed'" & dt
    '        AddRow("ပုံသေပိုင်အတွက် စရံပေး", GetString_to_Double(a11), "", "OutSyFixed", Ft11) 'New
    '        BackgroundWorker1.ReportProgress(88)

    '        Dim n2 As String = "Select Top(1) SUM(OutAmt + OutAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '"' and Type = 'OutFxAsst'" & dt
    '        AddRow("ပုံသေပိုင်ဝယ်/ငှား(fixed assets)", GetString_to_Double(n2), "", "OutFxAsst", Ft11) 'New
    '        BackgroundWorker1.ReportProgress(91)

    '        Dim a33 As String = "Select Top(1) SUM(OutAmt + OutAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '"' and Type = 'PD§'" & dt
    '        AddRow("ပိုင်ရှင်ယူငွေ", GetString_to_Double(a33), "", "pDrawing", Ft11)
    '        BackgroundWorker1.ReportProgress(94)

    '        Dim a32 As String = "Select Top(1) SUM(OutAmt + OutAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '"' and Type = 'TrOut'" & dt
    '        AddRow("လုပ်ငန်းတွင်းလွှဲငွေ (ထွက်)", GetString_to_Double(a32), "", "TrOut", Ft11)
    '        BackgroundWorker1.ReportProgress(100)

    '    End Sub
    'Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
    '    getLedger()
    'End Sub
    'Private Sub BackgroundWorker1_ProgressChanged(sender As Object, e As System.ComponentModel.ProgressChangedEventArgs) Handles BackgroundWorker1.ProgressChanged
    '    ProgressBar1.Value = e.ProgressPercentage
    '    lblProgrssStd.Text = "Processing....." & ProgressBar1.Value.ToString() & "%"
    'End Sub
    'Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
    '    LoadToDgv()
    '    pnlLoading.Visible = False
    'End Sub
    'Private Sub load_Expense(ByVal dt_ As String)
    '    '        Dim a31 As String = "Select Top(1) SUM(InAmt + InAmt_b) from TblBalance as J Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '    '"' and Type = 'OthInGenYa'" & dt_
    '    Dim qry As String = "Select Title,SUM(OutAmt + OutAmt_b) as amt From TblBalance Where  rKey = '" + RegKey +
    '        "' and Type = N'Expense§'" & dt_ & "  Group By Title,rKey,Type" ' "' and " & ftr
    '    Dim da As SqlDataAdapter
    '    Dim ds As New DataSet
    '    da = New SqlDataAdapter(qry, conn)
    '    da.Fill(ds, "E")
    '    If ds.Tables("E").Rows().Count > 0 Then
    '        For i As Integer = 0 To ds.Tables("E").Rows().Count - 1
    '            AddRow(ds.Tables("E").Rows(i).Item("Title"), ds.Tables("E").Rows(i).Item("amt"), "", "Expense§", Ft11)
    '        Next
    '    End If
    'End Sub
    'Private Sub load_FixedAsst(ByVal dt_ As String)
    '    '        Dim a31 As String = "Select Top(1) SUM(InAmt + InAmt_b) from TblBalance as J Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '    '"' and Type = 'OthInGenYa'" & dt_
    '    Dim qry As String = "Select Abt,SUM(OutAmt + OutAmt_b) as amt From TblBalance Where  rKey = '" + RegKey +
    '        "' and Type = N'OutFxAsst'" & dt_ & "  Group By Abt,rKey,Type" ' "' and " & ftr
    '    Dim da As SqlDataAdapter
    '    Dim ds As New DataSet
    '    da = New SqlDataAdapter(qry, conn)
    '    da.Fill(ds, "E")
    '    If ds.Tables("E").Rows().Count > 0 Then
    '        For i As Integer = 0 To ds.Tables("E").Rows().Count - 1
    '            AddRow(ds.Tables("E").Rows(i).Item("Abt"), ds.Tables("E").Rows(i).Item("amt"), "", "OutFxAsst", Ft11)
    '        Next
    '    End If
    'End Sub
End Class
