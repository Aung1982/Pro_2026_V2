Imports System.Threading
Imports Newtonsoft.Json.Linq

Public Class UCCashBook
    Public Shared U As UCCashBook
    'Public isLoadType As Integer
    Public Shared dt_left As DataTable = New DataTable()
    Public Shared dt_right As DataTable = New DataTable()
    Public Sub New()
        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
            'Throw New Exception("UCRegisterItem must be created on STA thread")
            Exit Sub
        End If
        InitializeComponent()
        U = Me
    End Sub
    Public Sub UCCashBook_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(DgvCB)
        DesignDGV(DgvRow)

        cboStore.DataSource = Store_Table
        cboStore.DisplayMember = "Store"

        cboStore.Text = LoginStore
    End Sub
    Public Sub LoadIni()
        If P_Acc_CB = 0 Then
            MsgBox("Not Allowed!")
            Button15.Enabled = False
            Button3.Enabled = False
            Button4.Enabled = False
        Else
            Button15.Enabled = True
            Button3.Enabled = True
            Button4.Enabled = True
        End If

        'isUpdate = False
        If dt_left.Columns.Count = 0 Then
            dt_left.Columns.AddRange(New DataColumn() {
          New DataColumn("Title", GetType(String)),
          New DataColumn("Cash", GetType(String)),
           New DataColumn("Bank", GetType(String)),
            New DataColumn("Total", GetType(String)),
            New DataColumn("Key", GetType(String))
          })
        End If

        If dt_right.Columns.Count = 0 Then
            dt_right.Columns.AddRange(New DataColumn() {
          New DataColumn("Title", GetType(String)),
          New DataColumn("Cash", GetType(String)),
           New DataColumn("Bank", GetType(String)),
            New DataColumn("Total", GetType(String)),
            New DataColumn("Key", GetType(String))
          })
        End If
        DataSetFrom_(LoginStore)

        If x_VrInPoint = True Then
            DgvCB.Columns(1).DefaultCellStyle.Format = "N2"
            DgvCB.Columns(2).DefaultCellStyle.Format = "N2"
            DgvCB.Columns(3).DefaultCellStyle.Format = "N2"
            DgvCB.Columns(5).DefaultCellStyle.Format = "N2"
            DgvCB.Columns(6).DefaultCellStyle.Format = "N2"
            DgvCB.Columns(7).DefaultCellStyle.Format = "N2"

            DgvCB.Columns(1).DefaultCellStyle.Format = "N2"
            DgvCB.Columns(2).DefaultCellStyle.Format = "N2"
        Else
            DgvCB.Columns(1).DefaultCellStyle.Format = "N0"
            DgvCB.Columns(2).DefaultCellStyle.Format = "N0"
            DgvCB.Columns(3).DefaultCellStyle.Format = "N0"
            DgvCB.Columns(5).DefaultCellStyle.Format = "N0"
            DgvCB.Columns(6).DefaultCellStyle.Format = "N0"
            DgvCB.Columns(7).DefaultCellStyle.Format = "N0"

            DgvCB.Columns(1).DefaultCellStyle.Format = "N0"
            DgvCB.Columns(2).DefaultCellStyle.Format = "N0"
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

    Private Sub LoadAll()
        Dim in_c, in_b, in_t As Double
        Dim out_c, out_b, out_t As Double
        in_c = 0
        in_b = 0
        in_t = 0

        out_c = 0
        out_b = 0
        out_t = 0
        Dim rc As Integer = dt_right.Rows().Count - 1
        Dim lc As Integer = dt_left.Rows.Count - 1
        Dim nf As Font = Ft11
        DgvCB.Rows.Clear()
        If rc > 0 Then
            For i As Integer = 0 To rc
                Dim outT As Double = ChangeNumber(dt_right.Rows(i).Item("Total").ToString)
                If lc >= i Then
                    If dt_left.Rows(i).Item("Title") = "ယနေ့စာရင်းဖွင့်ငွေ" Then
                        nf = Ft11b
                    Else
                        nf = Ft11
                    End If
                    Dim inT As Double = ChangeNumber(dt_left.Rows(i).Item("Total").ToString)
                    If inT <> 0 Or outT <> 0 Then
                        AssignToRow(dt_left.Rows(i).Item("Title"), dt_left.Rows(i).Item("Cash"), dt_left.Rows(i).Item("Bank"), dt_left.Rows(i).Item("Total"),
                                dt_right.Rows(i).Item("Title"), dt_right.Rows(i).Item("Cash"), dt_right.Rows(i).Item("Bank"), dt_right.Rows(i).Item("Total"), nf, Ft11,
                                dt_left.Rows(i).Item("Key"), dt_right.Rows(i).Item("Key"))
                    ElseIf inT <> 0 Then
                        AssignToRow(dt_left.Rows(i).Item("Title"), dt_left.Rows(i).Item("Cash"), dt_left.Rows(i).Item("Bank"), dt_left.Rows(i).Item("Total"),
                               "", "", "", "", nf, Ft11,
                               dt_left.Rows(i).Item("Key"), "")
                    ElseIf outT <> 0 Then
                        AssignToRow("", "", "", "",
         dt_right.Rows(i).Item("Title"), dt_right.Rows(i).Item("Cash"), dt_right.Rows(i).Item("Bank"), dt_right.Rows(i).Item("Total"), nf, Ft11,
       "", dt_right.Rows(i).Item("Key"))
                    End If
                    in_c += ChangeNumber(dt_left.Rows(i).Item("Cash").ToString)
                    in_b += ChangeNumber(dt_left.Rows(i).Item("Bank").ToString)
                    in_t += inT ' ChangeNumber(dt_left.Rows(i).Item("Total").ToString)
                Else
                    If dt_right.Rows(i).Item("Title") = "ယနေ့စာရင်းပိတ်ငွေ" Then
                        nf = Ft11b
                    Else
                        nf = Ft11
                    End If
                    If outT <> 0 Then
                        AssignToRow("", "", "", "",
                              dt_right.Rows(i).Item("Title"), dt_right.Rows(i).Item("Cash"), dt_right.Rows(i).Item("Bank"), dt_right.Rows(i).Item("Total"), Ft11, nf,
"", dt_right.Rows(i).Item("Key"))
                    End If

                End If
                out_c += ChangeNumber(dt_right.Rows(i).Item("Cash").ToString)
                out_b += ChangeNumber(dt_right.Rows(i).Item("Bank").ToString)
                out_t += outT ' ChangeNumber(dt_right.Rows(i).Item("Total").ToString)
            Next
            AssignToRow("စုစုပေါင်း", Tp(in_c), Tp(in_b), Tp(in_t),
                              "စုစုပေါင်း", Tp(out_c), Tp(out_b), Tp(out_t), Ft11b, Ft11b, "", "")


        End If
    End Sub
    Public Sub AssignToRow(ByVal t1 As String, ByVal cash1 As String, ByVal bank1 As String, ByVal total1 As String,
                           ByVal t2 As String, ByVal cash2 As String, ByVal bank2 As String, ByVal total2 As String,
                           ByVal f1 As Font, ByVal f2 As Font, ByVal k1 As String, ByVal k2 As String)
        DgvCB.Rows.Add()
        Dim rw As Integer = DgvCB.Rows.Count - 1
        If ChangeNumber(total1) <> 0 Then
            DgvCB.Rows(rw).Cells(0).Value = t1
            DgvCB.Rows(rw).Cells(1).Value = cash1
            DgvCB.Rows(rw).Cells(2).Value = bank1
            DgvCB.Rows(rw).Cells(3).Value = total1
        Else
            DgvCB.Rows(rw).Cells(0).Value = ""
            DgvCB.Rows(rw).Cells(1).Value = ""
            DgvCB.Rows(rw).Cells(2).Value = ""
            DgvCB.Rows(rw).Cells(3).Value = ""
        End If
        If ChangeNumber(total2) <> 0 Then
            DgvCB.Rows(rw).Cells(4).Value = t2
            DgvCB.Rows(rw).Cells(5).Value = cash2
            DgvCB.Rows(rw).Cells(6).Value = bank2
            DgvCB.Rows(rw).Cells(7).Value = total2
        Else
            DgvCB.Rows(rw).Cells(4).Value = ""
            DgvCB.Rows(rw).Cells(5).Value = ""
            DgvCB.Rows(rw).Cells(6).Value = ""
            DgvCB.Rows(rw).Cells(7).Value = ""
        End If

        DgvCB.Rows(rw).Cells(0).Style.Font = f1
        DgvCB.Rows(rw).Cells(4).Style.Font = f2
        DgvCB.Rows(rw).Cells(8).Value = k1
        DgvCB.Rows(rw).Cells(9).Value = k2
        'DgvRow.Rows(rw).DefaultCellStyle.BackColor = dgv_BClr
    End Sub
    'ဒီက စရန်
    Private Sub DataSetFrom_(ByVal st As String)
        If st = "" Then
            lblStore.Text = "ဆိုင်/ဆိုင်ခွဲ၊ အားလုံး"
        Else
            lblStore.Text = "ဆိုင်/ဆိုင်ခွဲ၊ " & st
        End If
        Me.Cursor = Cursors.WaitCursor
        '  Dim q As String = "Select IDate,Store,rKey,Description,Amt,Amt_b From dbo.fn_CashBookSummaryToday(NULL, N'mPosReg7764');" -- NULL ထည့်ရင် Store အားလုံး
        'Try
        dt_right.Rows.Clear()
        dt_left.Rows.Clear()
        DgvCB.Rows.Clear()
        DgvRow.DataSource = Nothing

        'Dim dt As DataTable = getCashBook_SP_dt(st) 'empty ဆို ရင် အားလုံး
        'Dim dt As DataTable = Api_DtTable("http://" & ApiUrl & "/api/Cash/getCashBook_SP_dt/" & RegKey & "/" & st)
        'If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
        Dim store As String = "Nothing"
        If cboStore.Text <> "" Then store = cboStore.Text
        'Dim dt As DataTable = Api_DtTable("http://" & ApiUrl & "/api/Cash/getCashBook_SP_dt/" & DbName & "/" & RegKey & "/" & store.Replace("/", "^"))

        'New
        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("Store") = store
        Dim jsonToSend As String = jsonObject.ToString()
        Dim dt As DataTable '= PostJsonToApi_DT("Cash/getCashBook_SP_dt_2", jsonToSend)
        Dim api As ApiResult = PostJsonToApi_DT("Cash/getCashBook_SP_dt_2", jsonToSend)
        If api.Success Then
            dt = api.Table
        Else
            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
            Exit Sub
        End If
        'New End
        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
            'If dt.Rows().Count > 0 Then
            For i As Integer = 0 To dt.Rows().Count - 1
                With dt.Rows(i)
                    If .Item("IOs") = 0 Then
                        dt_left.Rows.Add(New Object() { .Item("Description"), Tp(.Item("Amt")), Tp(.Item("Amt_b")), Tp(.Item("Amt") + .Item("Amt_b")), .Item("Type")})
                    ElseIf .Item("IOs") = 1 Then
                        dt_right.Rows.Add(New Object() { .Item("Description"), Tp(.Item("Amt")), Tp(.Item("Amt_b")), Tp(.Item("Amt") + .Item("Amt_b")), .Item("Type")})
                    End If
                End With 'dt.Rows(i).Item("Type")
            Next
        End If
        LoadAll()
        Rpt_Print_Label = "Cash Book (Today)"
        Rpt_Print_Dgv = DgvCB
        'Catch ex As Exception

        'End Try
        Me.Cursor = Cursors.Arrow
    End Sub
    Private Sub Prv_rcd_Search()
        DgvCB.Rows.Clear()
        dt_right.Rows.Clear()
        dt_left.Rows.Clear()
        DgvRow.DataSource = Nothing
        Me.Cursor = Cursors.WaitCursor
        Dim stMonth As String = txtSDate.Value.ToString("yyyy-MM-dd")
        'Dim st As String = ""
        'If cboStore.Text <> "" Then st = " AND Store = N'" & cboStore.Text & "'"
        ''အစဉ်လိုက် မဖြစ်သေး
        ''TblCashBookSummary (Store, rKey, IDate, Description, Amt, Amt_b)
        'Dim g As String = " Group By Description,Type,IOs  ORDER BY aid;"
        'Dim str As String = "Select  MIN(aid) AS aid,Description,Sum(Amt) as Amt,Sum(Amt_b) as Amt_b,Type,IOs From TblCashBookSummary Where rKey = '" & RegKey & "' And IDate = '" & stMonth & "'" & st & g
        'Dim da As SqlDataAdapter
        'Dim ds As New DataSet
        'da = New SqlDataAdapter(str, conn)
        'da.Fill(ds, "E")
        'Dim dt As DataTable = ds.Tables("E")
        Dim st As String = "Nothing"
        If cboStore.Text <> "" Then st = cboStore.Text
        'Dim dt As DataTable = Api_DtTable("http://" & ApiUrl & "/api/Cash/Prv_rcd_Search/" & DbName & "/" & RegKey & "/" & st.Replace("/", "^") & "/" & stMonth)
        'New
        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("Store") = st
        jsonObject("stMonth") = stMonth
        Dim jsonToSend As String = jsonObject.ToString()
        Dim dt As DataTable ' = PostJsonToApi_DT("Cash/Prv_rcd_Search_2", jsonToSend)
        Dim api As ApiResult = PostJsonToApi_DT("Cash/Prv_rcd_Search_2", jsonToSend)
        If api.Success Then
            dt = api.Table
        Else
            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
            Exit Sub
        End If
        'New End
        If dt.Rows().Count > 0 Then
            For i As Integer = 0 To dt.Rows().Count - 1
                With dt.Rows(i)
                    If .Item("IOs") = 0 Then
                        dt_left.Rows.Add(New Object() { .Item("Description"), Tp(.Item("Amt")), Tp(.Item("Amt_b")), Tp(.Item("Amt") + .Item("Amt_b")), .Item("Type")})
                    ElseIf .Item("IOs") = 1 Then
                        dt_right.Rows.Add(New Object() { .Item("Description"), Tp(.Item("Amt")), Tp(.Item("Amt_b")), Tp(.Item("Amt") + .Item("Amt_b")), .Item("Type")})
                    End If
                End With
            Next
        End If
        LoadAll()
        Rpt_Print_Label = "Cash Book (" & stMonth & ")"
        Rpt_Print_Dgv = DgvCB
        Me.Cursor = Cursors.Arrow
    End Sub
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        FrmIn.ShowDialog()
        DataSetFrom_(LoginStore)
        'isLoadType = 1
        'If isUpdate Then
        '    'isLoadType = 0
        '    Button3.Enabled = False
        '    Button4.Enabled = False
        '    pnlLoading.Visible = True
        '    BackgroundWorker1.RunWorkerAsync()
        'End If
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        FrmOut.ShowDialog()
        DataSetFrom_(LoginStore)
        'If isUpdate Then
        '    'isLoadType = 0
        '    Button3.Enabled = False
        '    Button4.Enabled = False
        '    pnlLoading.Visible = True
        '    BackgroundWorker1.RunWorkerAsync()
        'End If
    End Sub

    'Public Sub GetCashSale(ByVal sq As String, ByVal isVisi As Boolean)
    '    Try
    '        '            Dim k As String = "SELECT     ROUND(SUM(CASE WHEN isFOC = 0 THEN Qty * (Price + Tax - Discount) ELSE 0 END), 2) AS Total,VNo FROM TblSale AS S
    '        'WHERE Qty <> 0  AND IDate = '" & LoginDate & "'  AND isReturn = 0 GROUP BY VNo;"
    '        DgvRow.Columns(2).Visible = isVisi
    '        Me.Cursor = Cursors.WaitCursor
    '        Dim dt As DataTable
    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet
    '        da = New SqlDataAdapter(sq, conn)
    '        da.Fill(ds, "E")
    '        dt = ds.Tables("E")
    '        With DgvRow
    '            .DataSource = Nothing
    '            If dt.Rows().Count > 0 Then
    '                .AutoGenerateColumns = False
    '                .ColumnCount = 3
    '                .Columns(0).DataPropertyName = "VNo"
    '                .Columns(1).DataPropertyName = "Amt"
    '                .Columns(2).DataPropertyName = "Amt_b"

    '                .DataSource = dt
    '                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
    '                'If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
    '            End If
    '        End With

    '    Catch ex As Exception
    '        MsgBox("Error: " & ex.Message)

    '    End Try
    '    Me.Cursor = Cursors.Arrow
    'End Sub


    Private Sub Button15_Click(sender As Object, e As EventArgs) Handles Button15.Click
        'isLoadType = 0
        If txtSDate.Value.Date = Today.Date Then
            DataSetFrom_(cboStore.Text)
        Else
            Prv_rcd_Search()
        End If

        'Button3.Enabled = False
        'Button4.Enabled = False
        'pnlLoading.Visible = True
        'BackgroundWorker1.RunWorkerAsync()
    End Sub
    Private Sub DgvCB_CellContentClick(sender As System.Object, e As DataGridViewCellEventArgs) Handles DgvCB.CellContentClick
        Try
            Dim senderGrid = DirectCast(sender, DataGridView)
            If TypeOf senderGrid.Columns(e.ColumnIndex) Is DataGridViewTextBoxColumn AndAlso
            e.RowIndex >= 0 Then
                Dim chk As String = DgvCB.CurrentRow.Cells(8).Value.ToString
                If e.ColumnIndex = 0 Then
                    Label1.Text = "Details: " & DgvCB.CurrentRow.Cells(0).Value.ToString
                    DetailClick(chk)
                End If
                Dim chk2 As String = DgvCB.CurrentRow.Cells(9).Value.ToString
                If e.ColumnIndex = 4 Then
                    Label1.Text = "Details: " & DgvCB.CurrentRow.Cells(4).Value.ToString
                    DetailClick(chk2)
                End If
            End If
        Catch ex As Exception
            MsgBox("error: " & ex.Message)
        End Try

    End Sub
    Private Sub DetailClick(ByVal cName As String)
        'Dim st As String = ""
        Dim st_d As String = ""

        Dim st As String = "Nothing"
        If cboStore.Text <> "" Then st = cboStore.Text
        Dim dtime As Date = txtSDate.Value.ToString("yyyy-MM-dd")
        Dim title As String = DgvCB.CurrentRow.Cells(4).Value.ToString
        'Dim dt As DataTable = Api_DtTable("http://" & ApiUrl & "/api/Cash/DetailClick/" & DbName & "/" & RegKey & "/" & st.Replace("/", "^") & "/" & dtime & "/" & cName.Replace("/", "^") & "/" & title)
        'New
        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("Store") = st
        jsonObject("serDate") = dtime
        jsonObject("cName") = cName
        jsonObject("title") = title
        Dim jsonToSend As String = jsonObject.ToString()
        Dim dt As DataTable '= PostJsonToApi_DT("Cash/DetailClick_2", jsonToSend)
        Dim api As ApiResult = PostJsonToApi_DT("Cash/DetailClick_2", jsonToSend)
        If api.Success Then
            dt = api.Table
        Else
            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
            Exit Sub
        End If
        'New End
        Try
            DgvRow.Columns(2).Visible = True
            Me.Cursor = Cursors.WaitCursor
            With DgvRow
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 3
                    .Columns(0).DataPropertyName = "VNo"
                    .Columns(1).DataPropertyName = "Amt"
                    .Columns(2).DataPropertyName = "Amt_b"

                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    'If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                End If
            End With

        Catch Ex As Exception
            MsgBox("Error: " & Ex.Message)

        End Try
        Me.Cursor = Cursors.Arrow

        '   If cboStore.Text <> "" Then
        '       st = " AND Store = N'" & cboStore.Text & "'"
        '       st_d = " AND d.Store = N'" & cboStore.Text & "'"
        '   End If

        '   Dim dt As Date = txtSDate.Value.Date
        '   Dim serDate As String = dt.ToString("yyyy-MM-dd")
        '   Select Case cName
        '       Case "CAOpening"
        '           Dim dtOpening As Date = dt.AddDays(-1)
        '           Dim Sq As String = "Select CashAccount  as VNo,OpAmt as  Amt,OpAmt_b as Amt_b from TblCA_OpeningDaily Where  rKey = '" & RegKey &
        '       "' and IDate = '" & dtOpening & "'" & st
        '           GetCashSale(Sq, True)

        '       Case "SLE"
        '           Dim Sq_ As String = "Select   VNo,InAmt as Amt,InAmt_b as Amt_b from TblBalance Where rKey = '" & RegKey &
        '     "' and Type ='SLE' and isCrdSale = '0' and IDate = '" & serDate & "'" & st
        '           GetCashSale(Sq_, True)

        '       Case "CInByAmt"
        '           Dim sq_ As String = "SELECT  j.CName as VNo,d.InAmt AS Amt,d.InAmt_b AS Amt_b FROM TblBalance AS d INNER JOIN TblCProfile AS j
        '      ON j.AID = d.CAID AND j.rKey = d.rKey WHERE d.rKey = '" & RegKey & "'  AND d.Type IN ('CInByAmt', 'CInByVou')
        '    AND d.CAID > 0  AND d.IDate = CONVERT(date, '" & serDate & "')" & st_d & ";"
        '           GetCashSale(sq_, True)

        '       Case "CInSaYan"
        '           Dim sq_ As String = "SELECT  j.CName as VNo,d.InAmt AS Amt,d.InAmt_b AS Amt_b FROM TblBalance AS d INNER JOIN TblCProfile AS j
        '      ON j.AID = d.CAID AND j.rKey = d.rKey WHERE d.rKey = '" & RegKey & "'  AND d.Type = 'CInSaYan'
        '    AND d.CAID > 0  AND d.IDate = CONVERT(date, '" & serDate & "')" & st_d & ";"
        '           GetCashSale(sq_, True)

        '       Case "CInCODYa"
        '           Dim sq_ As String = "SELECT  j.DName as VNo,d.InAmt AS Amt,d.InAmt_b AS Amt_b FROM TblBalance AS d INNER JOIN TblDProfile AS j
        '      ON j.AID = d.DliAID AND j.rKey = d.rKey WHERE d.rKey = '" & RegKey & "'  AND d.Type = 'CInCODYa'
        '    AND d.DliAID > 0  AND d.IDate = CONVERT(date, '" & serDate & "')" & st_d & ";"
        '           GetCashSale(sq_, True)

        '       Case "CInYaYanShiYa"
        '           Dim sq_ As String = "SELECT  j.CName as VNo,d.InAmt AS Amt,d.InAmt_b AS Amt_b FROM TblBalance AS d INNER JOIN TblCProfile AS j
        '      ON j.AID = d.CAID AND j.rKey = d.rKey WHERE d.rKey = '" & RegKey & "'  AND d.Type = 'CInYaYanShiYa'
        '    AND d.CAID > 0  AND d.IDate = CONVERT(date, '" & serDate & "')" & st_d & ";"
        '           GetCashSale(sq_, True)

        '       Case "SInSaYanBack"
        '           Dim sq_ As String = "SELECT  j.SName as VNo,d.InAmt AS Amt,d.InAmt_b AS Amt_b FROM TblBalance AS d INNER JOIN TblSProfile AS j
        '      ON j.AID = d.SAID AND j.rKey = d.rKey WHERE d.rKey = '" & RegKey & "'  AND d.Type = 'SInSaYanBack'
        '    AND d.SAID > 0  AND d.IDate = CONVERT(date, '" & serDate & "')" & st_d & ";"
        '           GetCashSale(sq_, True)

        '       Case "SInYaYanShiYa"
        '           Dim sq_ As String = "SELECT  j.SName as VNo,d.InAmt AS Amt,d.InAmt_b AS Amt_b FROM TblBalance AS d INNER JOIN TblSProfile AS j
        '      ON j.AID = d.SAID AND j.rKey = d.rKey WHERE d.rKey = '" & RegKey & "'  AND d.Type = 'SInYaYanShiYa'
        '    AND d.SAID > 0  AND d.IDate = CONVERT(date, '" & serDate & "')" & st_d & ";"
        '           GetCashSale(sq_, True)

        '       Case "OthInKyoYa"
        '           Dim sq_ As String = "SELECT  j.CName as VNo,d.InAmt AS Amt,d.InAmt_b AS Amt_b FROM TblBalance AS d INNER JOIN TblOProfile AS j
        '      ON j.AID = d.OAID AND j.rKey = d.rKey WHERE d.rKey = '" & RegKey & "'  AND d.Type = 'OthInKyoYa'
        '    AND d.OAID > 0  AND d.IDate = CONVERT(date, '" & serDate & "')" & st_d & ";"
        '           GetCashSale(sq_, True)

        '       Case "OthInBnk"
        '           Dim sq_ As String = "SELECT  j.CName as VNo,d.InAmt AS Amt,d.InAmt_b AS Amt_b FROM TblBalance AS d INNER JOIN TblOProfile AS j
        '      ON j.AID = d.OAID AND j.rKey = d.rKey WHERE d.rKey = '" & RegKey & "'  AND d.Type = 'OthInBnk'
        '    AND d.OAID > 0  AND d.IDate = CONVERT(date, '" & serDate & "')" & st_d & ";"
        '           GetCashSale(sq_, True)

        '       Case "OthInGenYa"
        '           Dim sq_ As String = "SELECT  j.CName as VNo,d.InAmt AS Amt,d.InAmt_b AS Amt_b FROM TblBalance AS d INNER JOIN TblOProfile AS j
        '      ON j.AID = d.OAID AND j.rKey = d.rKey WHERE d.rKey = '" & RegKey & "'  AND d.Type = 'OthInGenYa'
        '    AND d.OAID > 0  AND d.IDate = CONVERT(date, '" & serDate & "')" & st_d & ";"
        '           GetCashSale(sq_, True)

        '       Case "TrIn"
        '           Dim Sq_ As String = "Select Title as VNo,InAmt as Amt,InAmt_b as Amt_b from TblBalance Where rKey = '" & RegKey &
        '         "' and Type ='TrIn' and IDate = '" & serDate & "'" & st
        '           GetCashSale(Sq_, True)

        '       Case "PRA"
        '           Dim Sq_ As String = "Select Title as VNo,InAmt as Amt,InAmt_b as Amt_b from TblBalance Where rKey = '" & RegKey &
        '                "' and Type = 'PRA' and IDate = '" & serDate & "'" & st
        '           GetCashSale(Sq_, True)

        '                  'Credit ##########################################

        '       Case "PUR"
        '           Dim Sq_ As String = "Select  VNo,OutAmt as Amt,OutAmt_b as Amt_b from TblBalance Where rKey = '" & RegKey &
        '       "' and Type = 'PUR' and isCrdPurchase = 0 and IDate = '" & serDate & "'" & st
        '           GetCashSale(Sq_, True)

        '       Case "COutPayYanShiPay"
        '           Dim sq_ As String = "SELECT  j.CName as VNo,d.OutAmt AS Amt,d.OutAmt_b AS Amt_b FROM TblBalance AS d INNER JOIN TblCProfile AS j
        '      ON j.AID = d.CAID AND j.rKey = d.rKey WHERE d.rKey = '" & RegKey & "'  AND d.Type = 'COutPayYanShiPay'
        '    AND d.CAID > 0  AND d.IDate = CONVERT(date, '" & serDate & "')" & st_d & ";"
        '           GetCashSale(sq_, True)

        '       Case "COutSaYanBack"
        '           Dim sq_ As String = "SELECT  j.CName as VNo,d.OutAmt AS Amt,d.OutAmt_b AS Amt_b FROM TblBalance AS d INNER JOIN TblCProfile AS j
        '      ON j.AID = d.CAID AND j.rKey = d.rKey WHERE d.rKey = '" & RegKey & "'  AND d.Type = 'COutSaYanBack'
        '    AND d.CAID > 0  AND d.IDate = CONVERT(date, '" & serDate & "')" & st_d & ";"
        '           GetCashSale(sq_, True)

        '       Case "SOutByAmt"
        '           Dim sq_ As String = "SELECT  j.SName as VNo,d.OutAmt AS Amt,d.OutAmt_b AS Amt_b FROM TblBalance AS d INNER JOIN TblSProfile AS j
        '      ON j.AID = d.SAID AND j.rKey = d.rKey WHERE d.rKey = '" & RegKey & "'  AND d.Type IN ('SOutByAmt', 'SOutByVou')
        '    AND d.SAID > 0  AND d.IDate = CONVERT(date, '" & serDate & "')" & st_d & ";"
        '           GetCashSale(sq_, True)

        '       Case "SOutSaYanPay"
        '           Dim sq_ As String = "SELECT  j.SName as VNo,d.OutAmt AS Amt,d.OutAmt_b AS Amt_b FROM TblBalance AS d INNER JOIN TblSProfile AS j
        '      ON j.AID = d.SAID AND j.rKey = d.rKey WHERE d.rKey = '" & RegKey & "'  AND d.Type = 'SOutSaYanPay'
        '    AND d.SAID > 0  AND d.IDate = CONVERT(date, '" & serDate & "')" & st_d & ";"
        '           GetCashSale(sq_, True)

        '       Case "SOutSaYan" '"Supplier ဆီသို့ စရံပေး"
        '           Dim sq_ As String = "SELECT  j.SName as VNo,d.OutAmt AS Amt,d.OutAmt_b AS Amt_b FROM TblBalance AS d INNER JOIN TblSProfile AS j
        '      ON j.AID = d.SAID AND j.rKey = d.rKey WHERE d.rKey = '" & RegKey & "'  AND d.Type = 'SOutSaYan'
        '    AND d.SAID > 0  AND d.IDate = CONVERT(date, '" & serDate & "')" & st_d & ";"
        '           GetCashSale(sq_, True)

        '       Case "SOutPayYanShiPay" '"Supplier ဆီသို့ ပေးရန်ရှိ (ပေး)"
        '           Dim sq_ As String = "SELECT  j.SName as VNo,d.OutAmt AS Amt,d.OutAmt_b AS Amt_b FROM TblBalance AS d INNER JOIN TblSProfile AS j
        '      ON j.AID = d.SAID AND j.rKey = d.rKey WHERE d.rKey = '" & RegKey & "'  AND d.Type = 'SOutPayYanShiPay'
        '    AND d.SAID > 0  AND d.IDate = CONVERT(date, '" & serDate & "')" & st_d & ";"
        '           GetCashSale(sq_, True)

        '       Case "SOutConsg" '"Supplier ထံသို့ Consigment ပေးငွေ"
        '           Dim sq_ As String = "SELECT  j.SName as VNo,d.OutAmt AS Amt,d.OutAmt_b AS Amt_b FROM TblBalance AS d INNER JOIN TblSProfile AS j
        '      ON j.AID = d.SAID AND j.rKey = d.rKey WHERE d.rKey = '" & RegKey & "'  AND d.Type = 'SOutConsg'
        '    AND d.SAID > 0  AND d.IDate = CONVERT(date, '" & serDate & "')" & st_d & ";"
        '           GetCashSale(sq_, True)

        '       Case "OthOutKyoAmt" '"အခြားဆီသို့ ကြိုငွေပေး"
        '           Dim sq_ As String = "SELECT  j.CName as VNo,d.OutAmt AS Amt,d.OutAmt_b AS Amt_b FROM TblBalance AS d INNER JOIN TblOProfile AS j
        '      ON j.AID = d.OAID AND j.rKey = d.rKey WHERE d.rKey = '" & RegKey & "'  AND d.Type = 'OthOutKyoAmt'
        '    AND d.OAID > 0  AND d.IDate = CONVERT(date, '" & serDate & "')" & st_d & ";"
        '           GetCashSale(sq_, True)

        '       Case "SOutBankAmt" '"အခြားဆီသို့ ဘဏ်ချေးငွေဆပ်"
        '           Dim sq_ As String = "SELECT  j.CName as VNo,d.OutAmt AS Amt,d.OutAmt_b AS Amt_b FROM TblBalance AS d INNER JOIN TblOProfile AS j
        '      ON j.AID = d.OAID AND j.rKey = d.rKey WHERE d.rKey = '" & RegKey & "'  AND d.Type = 'SOutBankAmt'
        '    AND d.OAID > 0  AND d.IDate = CONVERT(date, '" & serDate & "')" & st_d & ";"
        '           GetCashSale(sq_, True)

        '       Case "SRA" '"Sale Refund"
        '           Dim Sq_ As String = "Select VNo,OutAmt as Amt,OutAmt_b as Amt_b from TblBalance Where rKey = '" & RegKey &
        '"' and Type = 'SRA' and IDate = '" & serDate & "'" & st
        '           GetCashSale(Sq_, True)

        '       Case "Expense§"
        '           Dim qry As String = "Select Abt as VNo,SUM(OutAmt) as Amt, Sum(OutAmt_b) as Amt_b From TblBalance Where  rKey = '" + RegKey +
        '       "' and Type = N'Expense§' and IDate = '" & serDate & "' and Title = N'" & DgvCB.CurrentRow.Cells(4).Value.ToString & "'  Group By Abt,rKey,Type"
        '           GetCashSale(qry, True)

        '       Case "VC§" ' "Variable Cost"
        '           Dim Sq_ As String = "Select Title as VNo,OutAmt as Amt,OutAmt_b as Amt_b from TblBalance Where rKey = '" & RegKey &
        '         "' and Type = N'VC§' and IDate = '" & serDate & "'"
        '           GetCashSale(Sq_, True)

        '       Case "OutSyFixed" '"ပုံသေပိုင်အတွက် စရံပေး"
        '           Dim Sq_ As String = "Select Title as VNo,OutAmt as Amt,OutAmt_b as Amt_b from TblBalance Where rKey = '" & RegKey &
        '   "' and Type = 'OutSyFixed'  and IDate = '" & serDate & "'"
        '           GetCashSale(Sq_, True)

        '       Case "OutFxAsst" '"ပုံသေပိုင်ဝယ်/ငှား(fixed assets)"
        '           Dim Sq_ As String = "Select Title as VNo,OutAmt as Amt,OutAmt_b as Amt_b from TblBalance Where rKey = '" & RegKey &
        '   "' and Type = 'OutFxAsst' and IDate = '" & serDate & "'" & st
        '           GetCashSale(Sq_, True)

        '       Case "PD§" '"ပိုင်ရှင်ယူငွေ"
        '           Dim Sq_ As String = "Select Title as VNo,OutAmt as Amt,OutAmt_b as Amt_b from TblBalance Where rKey = '" & RegKey &
        '           "' and Type = N'PD§' and IDate = '" & serDate & "'" & st
        '           GetCashSale(Sq_, True)

        '       Case "TrOut" '"လုပ်ငန်းတွင်းလွှဲငွေ (ထွက်)"
        '           Dim Sq_ As String = "Select Title as VNo,OutAmt as Amt,OutAmt_b as Amt_b from TblBalance Where rKey = '" & RegKey &
        '         "' and Type = 'TrOut' and IDate = '" & serDate & "'" & st
        '           GetCashSale(Sq_, True)

        '       Case "CAClosing"
        '           If txtSDate.Value.Date = Today.Date Then
        '               clickCloseAC()
        '           Else
        '               Dim Sq As String = "Select CashAccount  as VNo,OpAmt as  Amt,OpAmt_b as Amt_b from TblCA_OpeningDaily Where  rKey = '" & RegKey &
        '           "' and IDate = '" & serDate & "'" & st
        '               GetCashSale(Sq, True)
        '           End If
        '   End Select
    End Sub
    'Public Sub clickCloseAC()
    '    Try
    '        Me.Cursor = Cursors.WaitCursor
    '        Dim dt As DataTable = sp_CashBookCAClosingDetails(cboStore.Text, "sp_CashBookCAClosingDetails")
    '        With DgvRow
    '            .DataSource = Nothing
    '            If dt.Rows().Count > 0 Then
    '                .AutoGenerateColumns = False
    '                .ColumnCount = 3
    '                .Columns(0).DataPropertyName = "VNo"
    '                .Columns(1).DataPropertyName = "Amt"
    '                .Columns(2).DataPropertyName = "Amt_b"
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

End Class
