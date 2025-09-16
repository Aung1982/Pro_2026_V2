Imports System.Data.Entity.Migrations
Imports System.Data.SqlClient
Imports Spire.Xls.Core.Spreadsheet

Public Class UCCashBook
    Public Shared U As UCCashBook
    'Public isLoadType As Integer
    Public Shared dt_left As DataTable = New DataTable()
    Public Shared dt_right As DataTable = New DataTable()
    'Public isUpdate As Boolean
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub UCCashBook_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(DgvCB)
        DesignDGV(DgvRow)
    End Sub
    Public Sub LoadIni()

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
        DataSetFrom_()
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
                    If inT > 0 Or outT > 0 Then
                        AssignToRow(dt_left.Rows(i).Item("Title"), dt_left.Rows(i).Item("Cash"), dt_left.Rows(i).Item("Bank"), dt_left.Rows(i).Item("Total"),
                                dt_right.Rows(i).Item("Title"), dt_right.Rows(i).Item("Cash"), dt_right.Rows(i).Item("Bank"), dt_right.Rows(i).Item("Total"), nf, Ft11,
                                dt_left.Rows(i).Item("Key"), dt_right.Rows(i).Item("Key"))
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
                    If outT > 0 Then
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
        DgvCB.Rows(rw).Cells(0).Value = t1
        DgvCB.Rows(rw).Cells(1).Value = cash1
        DgvCB.Rows(rw).Cells(2).Value = bank1
        DgvCB.Rows(rw).Cells(3).Value = total1
        DgvCB.Rows(rw).Cells(4).Value = t2
        DgvCB.Rows(rw).Cells(5).Value = cash2
        DgvCB.Rows(rw).Cells(6).Value = bank2
        DgvCB.Rows(rw).Cells(7).Value = total2
        DgvCB.Rows(rw).Cells(0).Style.Font = f1
        DgvCB.Rows(rw).Cells(4).Style.Font = f2
        DgvCB.Rows(rw).Cells(8).Value = k1
        DgvCB.Rows(rw).Cells(9).Value = k2
        'DgvRow.Rows(rw).DefaultCellStyle.BackColor = dgv_BClr
    End Sub
    'ဒီက စရန်
    Private Sub DataSetFrom_()
        Me.Cursor = Cursors.WaitCursor
        '  Dim q As String = "Select IDate,Store,rKey,Description,Amt,Amt_b From dbo.fn_CashBookSummaryToday(NULL, N'mPosReg7764');" -- NULL ထည့်ရင် Store အားလုံး
        'Try
        dt_right.Rows.Clear()
            dt_left.Rows.Clear()
            Dim dt As DataTable = getCashBook_SP_dt(LoginStore) 'empty ဆို ရင် အားလုံး
            If dt.Rows().Count > 0 Then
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
            'Catch ex As Exception

            'End Try
            Me.Cursor = Cursors.Arrow
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        FrmIn.ShowDialog()
        DataSetFrom_()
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
        DataSetFrom_()
        'If isUpdate Then
        '    'isLoadType = 0
        '    Button3.Enabled = False
        '    Button4.Enabled = False
        '    pnlLoading.Visible = True
        '    BackgroundWorker1.RunWorkerAsync()
        'End If
    End Sub

    Public Sub GetCashSale(ByVal sq As String, ByVal isVisi As Boolean)
        Try
            '            Dim k As String = "SELECT     ROUND(SUM(CASE WHEN isFOC = 0 THEN Qty * (Price + Tax - Discount) ELSE 0 END), 2) AS Total,VNo FROM TblSale AS S
            'WHERE Qty <> 0  AND IDate = '" & LoginDate & "'  AND isReturn = 0 GROUP BY VNo;"
            DgvRow.Columns(2).Visible = isVisi
            Me.Cursor = Cursors.WaitCursor
            Dim dt As DataTable
            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            da = New SqlDataAdapter(sq, conn)
            da.Fill(ds, "E")
            dt = ds.Tables("E")
            With DgvRow
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 3
                    .Columns(0).DataPropertyName = "VNo"
                    .Columns(1).DataPropertyName = "Amt"
                    .Columns(2).DataPropertyName = "Amt_b"

                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    'If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft9b
                End If
            End With

        Catch ex As Exception
            MsgBox("Error: " & ex.Message)

        End Try
        Me.Cursor = Cursors.Arrow
    End Sub

    Private Sub Button15_Click(sender As Object, e As EventArgs) Handles Button15.Click
        'isLoadType = 0
        DataSetFrom_()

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
        Select Case cName
            Case "CAOpening"
                '                ဒီနေရာပြင်ရန်
                '                SELECT TOP (200) AID, CashAccount, IDate, OpAmt, rKey, Store, OpAmt_b
                'FROM     TblCA_OpeningDaily

                Dim dtOpening As Date = LoginDate.AddDays(-1)
                Dim Sq As String = "Select CashAccount  as VNo,OpAmt as  Amt,OpAmt_b as Amt_b from TblCA_OpeningDaily Where Store = " & LoginStore & " and rKey = '" & RegKey &
            "' and IDate = '" & dtOpening & "'"


                '    Dim a As String = "(SELECT Top(1) AID FROM TblCashAccount Where Store = N'" & LoginStore & "' and rKey = '" & RegKey & "' and CashAccount = N'" & LoginCashAccount & "')"
                '    Dim Sq As String = "Select Account as VNo,OpAmt as  Amt,0 as Amt_b from TblCA_OpeningDaily Where CA_AID = " & a & " and rKey = '" & RegKey &
                '"' and IDate = '" & dtOpening & "'"
                GetCashSale(Sq, False)

            Case "SLE"
                Dim Sq_ As String = "Select   VNo,InAmt as Amt,InAmt_b as Amt_b from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
          "' and Type ='SLE' and isCrdSale = '0' and IDate = '" & LoginDate & "'"
                GetCashSale(Sq_, True)

            Case "CInByAmt"
                Dim sq_ As String = "SELECT  j.CName as VNo,d.InAmt AS Amt,d.InAmt_b AS Amt_b FROM TblBalance AS d INNER JOIN TblCProfile AS j
        ON j.AID = d.CAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type IN ('CInByAmt', 'CInByVou')
      AND d.CAID > 0  AND d.IDate = CONVERT(date, '" & LoginDate & "');"

                '       Dim n As String = "(Select Top(1) CName From TblCProfile as j Where j.AID = d.CAID and j.rKey = d.rKey) as "
                '       Dim Sq_ As String = "Select " & n & " VNo,InAmt as Amt,InAmt_b as Amt_b from TblBalance as d Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
                '"' and (Type ='CInByAmt' or Type = 'CInByVou') and CAID > 0 and IDate = '" & LoginDate & "'"
                GetCashSale(sq_, True)

            Case "CInSaYan"
                Dim sq_ As String = "SELECT  j.CName as VNo,d.InAmt AS Amt,d.InAmt_b AS Amt_b FROM TblBalance AS d INNER JOIN TblCProfile AS j
        ON j.AID = d.CAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type = 'CInSaYan'
      AND d.CAID > 0  AND d.IDate = CONVERT(date, '" & LoginDate & "');"
                '        Dim Sq_ As String = "Select Title as VNo,InAmt as Amt,InAmt_b as Amt_b from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
                '"' and Type ='CInSaYan' and CAID > 0 and IDate = '" & LoginDate & "'"
                GetCashSale(sq_, True)

            Case "CInCODYa"
                Dim sq_ As String = "SELECT  j.DName as VNo,d.InAmt AS Amt,d.InAmt_b AS Amt_b FROM TblBalance AS d INNER JOIN TblDProfile AS j
        ON j.AID = d.DliAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type = 'CInCODYa'
      AND d.DliAID > 0  AND d.IDate = CONVERT(date, '" & LoginDate & "');"
                '          Dim Sq_ As String = "Select Title as VNo,InAmt as Amt,InAmt_b as Amt_b from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
                '"' and Type ='CInCODYa' and DliAID > 0 and IDate = '" & LoginDate & "'"
                GetCashSale(sq_, True)

            Case "CInYaYanShiYa"
                Dim sq_ As String = "SELECT  j.CName as VNo,d.InAmt AS Amt,d.InAmt_b AS Amt_b FROM TblBalance AS d INNER JOIN TblCProfile AS j
        ON j.AID = d.CAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type = 'CInYaYanShiYa'
      AND d.CAID > 0  AND d.IDate = CONVERT(date, '" & LoginDate & "');"
                '        Dim Sq_ As String = "Select Title as VNo,InAmt as Amt,InAmt_b as Amt_b from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
                '"' and Type ='CInYaYanShiYa' and CAID > 0 and IDate = '" & LoginDate & "'"
                GetCashSale(sq_, True)

            Case "SInSaYanBack"
                Dim sq_ As String = "SELECT  j.SName as VNo,d.InAmt AS Amt,d.InAmt_b AS Amt_b FROM TblBalance AS d INNER JOIN TblSProfile AS j
        ON j.AID = d.SAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type = 'SInSaYanBack'
      AND d.SAID > 0  AND d.IDate = CONVERT(date, '" & LoginDate & "');"
                '              Dim Sq_ As String = "Select Title as VNo,InAmt as Amt,InAmt_b as Amt_b from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
                '"' and Type ='SInSaYanBack' and SAID > 0 and IDate = '" & LoginDate & "'"
                GetCashSale(sq_, True)

            Case "SInYaYanShiYa"
                Dim sq_ As String = "SELECT  j.SName as VNo,d.InAmt AS Amt,d.InAmt_b AS Amt_b FROM TblBalance AS d INNER JOIN TblSProfile AS j
        ON j.AID = d.SAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type = 'SInYaYanShiYa'
      AND d.SAID > 0  AND d.IDate = CONVERT(date, '" & LoginDate & "');"
                '        Dim Sq_ As String = "Select Title as VNo,InAmt as Amt,InAmt_b as Amt_b from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
                '"' and Type ='SInYaYanShiYa' and SAID > 0 and IDate = '" & LoginDate & "'"
                GetCashSale(sq_, True)

            Case "OthInKyoYa"
                Dim sq_ As String = "SELECT  j.CName as VNo,d.InAmt AS Amt,d.InAmt_b AS Amt_b FROM TblBalance AS d INNER JOIN TblOProfile AS j
        ON j.AID = d.OAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type = 'OthInKyoYa'
      AND d.OAID > 0  AND d.IDate = CONVERT(date, '" & LoginDate & "');"
                '        Dim Sq_ As String = "Select Title as VNo,InAmt as Amt,InAmt_b as Amt_b from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
                '"' and Type ='OthInKyoYa' and OAID > 0 and IDate = '" & LoginDate & "'"
                GetCashSale(sq_, True)

            Case "OthInBnk"
                Dim sq_ As String = "SELECT  j.CName as VNo,d.InAmt AS Amt,d.InAmt_b AS Amt_b FROM TblBalance AS d INNER JOIN TblOProfile AS j
        ON j.AID = d.OAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type = 'OthInBnk'
      AND d.OAID > 0  AND d.IDate = CONVERT(date, '" & LoginDate & "');"
                '        Dim Sq_ As String = "Select Title as VNo,InAmt as Amt,InAmt_b as Amt_b from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
                '"' and Type ='OthInBnk' and OAID > 0 and IDate = '" & LoginDate & "'"
                GetCashSale(sq_, True)

            Case "OthInGenYa"
                Dim sq_ As String = "SELECT  j.CName as VNo,d.InAmt AS Amt,d.InAmt_b AS Amt_b FROM TblBalance AS d INNER JOIN TblOProfile AS j
        ON j.AID = d.OAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type = 'OthInGenYa'
      AND d.OAID > 0  AND d.IDate = CONVERT(date, '" & LoginDate & "');"
                '           Dim Sq_ As String = "Select Title as VNo,InAmt as Amt,InAmt_b as Amt_b from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
                '"' and Type ='OthInGenYa' and OAID > 0 and IDate = '" & LoginDate & "'"
                GetCashSale(sq_, True)

            Case "TrIn"
                Dim Sq_ As String = "Select Title as VNo,InAmt as Amt,InAmt_b as Amt_b from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
              "' and Type ='TrIn' and IDate = '" & LoginDate & "'"
                GetCashSale(Sq_, True)

            Case "PRA"
                Dim Sq_ As String = "Select Title as VNo,InAmt as Amt,InAmt_b as Amt_b from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
                     "' and Type = 'PRA' and IDate = '" & LoginDate & "'"
                GetCashSale(Sq_, True)

                    'Credit ##########################################

            Case "PUR"
                Dim Sq_ As String = "Select  VNo,OutAmt as Amt,OutAmt_b as Amt_b from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
            "' and Type = 'PUR' and isCrdPurchase = 0 and IDate = '" & LoginDate & "'"
                GetCashSale(Sq_, True)

            Case "COutPayYanShiPay"
                Dim sq_ As String = "SELECT  j.CName as VNo,d.OutAmt AS Amt,d.OutAmt_b AS Amt_b FROM TblBalance AS d INNER JOIN TblCProfile AS j
        ON j.AID = d.CAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type = 'COutPayYanShiPay'
      AND d.CAID > 0  AND d.IDate = CONVERT(date, '" & LoginDate & "');"
                '         Dim Sq_ As String = "Select   VNo,OutAmt as Amt,OutAmt_b as Amt_b from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
                '"' and Type = 'COutPayYanShiPay' and CAID > '0' and IDate = '" & LoginDate & "'"
                GetCashSale(sq_, True)

            Case "COutSaYanBack"
                Dim sq_ As String = "SELECT  j.CName as VNo,d.OutAmt AS Amt,d.OutAmt_b AS Amt_b FROM TblBalance AS d INNER JOIN TblCProfile AS j
        ON j.AID = d.CAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type = 'COutSaYanBack'
      AND d.CAID > 0  AND d.IDate = CONVERT(date, '" & LoginDate & "');"
                '  Dim Sq_ As String = "Select VNo,OutAmt as Amt,OutAmt_b as Amt_b from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
                '"' and Type = 'COutSaYanBack' and CAID > '0' and IDate = '" & LoginDate & "'"
                GetCashSale(sq_, True)

            Case "SOutByAmt"
                Dim sq_ As String = "SELECT  j.SName as VNo,d.OutAmt AS Amt,d.OutAmt_b AS Amt_b FROM TblBalance AS d INNER JOIN TblSProfile AS j
        ON j.AID = d.SAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type IN ('SOutByAmt', 'SOutByVou')
      AND d.SAID > 0  AND d.IDate = CONVERT(date, '" & LoginDate & "');"
                '         Dim Sq_ As String = "Select VNo,OutAmt as Amt,OutAmt_b as Amt_b from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
                '"' and (Type = 'SOutByAmt' or Type ='SOutByVou') and SAID > '0' and IDate = '" & LoginDate & "'"
                GetCashSale(sq_, True)

            Case "SOutSaYanPay"
                '                Dim a4 As String = "Select Top(1) SUM(OutAmt),SUM(OutAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
                '"' and Type = 'SOutSaYanPay'  and SAID > 0 and IDate = '" & LoginDate & "'"
                '                Dim x4() As Double = GetString_to_Double2Val(a4)
                '                dt_right.Rows.Add(New Object() {"Supplier ဆီသို့ စရံပေး", Tp(x4(0)), Tp(x4(1)), Tp(x4(0) + x4(1)), "SOutSaYanPay"})

                Dim sq_ As String = "SELECT  j.SName as VNo,d.OutAmt AS Amt,d.OutAmt_b AS Amt_b FROM TblBalance AS d INNER JOIN TblSProfile AS j
        ON j.AID = d.SAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type = 'SOutSaYanPay'
      AND d.SAID > 0  AND d.IDate = CONVERT(date, '" & LoginDate & "');"

                GetCashSale(sq_, True)

            Case "SOutSaYan" '"Supplier ဆီသို့ စရံပေး"
                Dim sq_ As String = "SELECT  j.SName as VNo,d.OutAmt AS Amt,d.OutAmt_b AS Amt_b FROM TblBalance AS d INNER JOIN TblSProfile AS j
        ON j.AID = d.SAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type = 'SOutSaYan'
      AND d.SAID > 0  AND d.IDate = CONVERT(date, '" & LoginDate & "');"
                '                Dim Sq_ As String = "Select VNo,OutAmt as Amt,OutAmt_b as Amt_b from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
                '"' and Type = 'SOutSaYan'  and SAID > 0 and IDate = '" & LoginDate & "'"
                GetCashSale(sq_, True)

            Case "SOutPayYanShiPay" '"Supplier ဆီသို့ ပေးရန်ရှိ (ပေး)"
                Dim sq_ As String = "SELECT  j.SName as VNo,d.OutAmt AS Amt,d.OutAmt_b AS Amt_b FROM TblBalance AS d INNER JOIN TblSProfile AS j
        ON j.AID = d.SAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type = 'SOutPayYanShiPay'
      AND d.SAID > 0  AND d.IDate = CONVERT(date, '" & LoginDate & "');"
                '           Dim Sq_ As String = "Select VNo,OutAmt as Amt,OutAmt_b as Amt_b from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
                '"' and Type = 'SOutPayYanShiPay'  and SAID > 0 and IDate = '" & LoginDate & "'"
                GetCashSale(sq_, True)

            Case "SOutConsg" '"Supplier ထံသို့ Consigment ပေးငွေ"
                Dim sq_ As String = "SELECT  j.SName as VNo,d.OutAmt AS Amt,d.OutAmt_b AS Amt_b FROM TblBalance AS d INNER JOIN TblSProfile AS j
        ON j.AID = d.SAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type = 'SOutConsg'
      AND d.SAID > 0  AND d.IDate = CONVERT(date, '" & LoginDate & "');"
                '   Dim Sq_ As String = "Select VNo,OutAmt as Amt,OutAmt_b as Amt_b from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
                '"' and Type = 'SOutConsg'  and SAID > 0 and IDate = '" & LoginDate & "'"
                GetCashSale(sq_, True)

            Case "OthOutKyoAmt" '"အခြားဆီသို့ ကြိုငွေပေး"
                Dim sq_ As String = "SELECT  j.CName as VNo,d.OutAmt AS Amt,d.OutAmt_b AS Amt_b FROM TblBalance AS d INNER JOIN TblOProfile AS j
        ON j.AID = d.OAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type = 'OthOutKyoAmt'
      AND d.OAID > 0  AND d.IDate = CONVERT(date, '" & LoginDate & "');"
                '         Dim Sq_ As String = "Select VNo,OutAmt as Amt,OutAmt_b as Amt_b from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
                '"' and Type = 'OthOutKyoAmt'  and OAID > 0 and IDate = '" & LoginDate & "'"
                GetCashSale(sq_, True)

            Case "SOutBankAmt" '"အခြားဆီသို့ ဘဏ်ချေးငွေဆပ်"
                Dim sq_ As String = "SELECT  j.CName as VNo,d.OutAmt AS Amt,d.OutAmt_b AS Amt_b FROM TblBalance AS d INNER JOIN TblOProfile AS j
        ON j.AID = d.OAID AND j.rKey = d.rKey WHERE d.Store = N'" & LoginStore & "' AND d.rKey = '" & RegKey & "'  AND d.Type = 'SOutBankAmt'
      AND d.OAID > 0  AND d.IDate = CONVERT(date, '" & LoginDate & "');"
                '          Dim Sq_ As String = "Select VNo,OutAmt as Amt,OutAmt_b as Amt_b from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
                '"' and Type = 'SOutBankAmt'  and OAID > 0 and IDate = '" & LoginDate & "'"
                GetCashSale(sq_, True)

            Case "SRA" '"Sale Refund"
                Dim Sq_ As String = "Select VNo,OutAmt as Amt,OutAmt_b as Amt_b from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
     "' and Type = 'SRA' and IDate = '" & LoginDate & "'"
                GetCashSale(Sq_, True)

            Case "Expense§"
                '            Dim Sq_ As String = "Select Title as VNo,OutAmt as Amt,OutAmt_b as Amt_b From TblBalance Where  rKey = '" + RegKey +
                '"' and Type = N'Expense§' and IDate = '" & LoginDate & "'  Group By Title,rKey,Type"
                Dim qry As String = "Select Abt as VNo,SUM(OutAmt) as Amt, Sum(OutAmt_b) as Amt_b From TblBalance Where  rKey = '" + RegKey +
            "' and Type = N'Expense§' and IDate = '" & LoginDate & "' and Title = N'" & DgvCB.CurrentRow.Cells(4).Value.ToString & "'  Group By Abt,rKey,Type"
                GetCashSale(qry, True)
                    'ငွေစာရင်းခေါင်းစဉ်လိုက် loop ထည့်ရန်
                    'load_Expense()
                    'end
            Case "VC§" ' "Variable Cost"
                Dim Sq_ As String = "Select Title as VNo,OutAmt as Amt,OutAmt_b as Amt_b from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
              "' and Type = N'VC§' and IDate = '" & LoginDate & "'"
                GetCashSale(Sq_, True)

            Case "OutSyFixed" '"ပုံသေပိုင်အတွက် စရံပေး"
                Dim Sq_ As String = "Select Title as VNo,OutAmt as Amt,OutAmt_b as Amt_b from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
        "' and Type = 'OutSyFixed'  and IDate = '" & LoginDate & "'"
                GetCashSale(Sq_, True)

            Case "OutFxAsst" '"ပုံသေပိုင်ဝယ်/ငှား(fixed assets)"
                Dim Sq_ As String = "Select Title as VNo,OutAmt as Amt,OutAmt_b as Amt_b from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
        "' and Type = 'OutFxAsst' and IDate = '" & LoginDate & "'"
                GetCashSale(Sq_, True)

            Case "PD§" '"ပိုင်ရှင်ယူငွေ"
                Dim Sq_ As String = "Select Title as VNo,OutAmt as Amt,OutAmt_b as Amt_b from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
                "' and Type = N'PD§' and IDate = '" & LoginDate & "'"
                GetCashSale(Sq_, True)

            Case "TrOut" '"လုပ်ငန်းတွင်းလွှဲငွေ (ထွက်)"
                Dim Sq_ As String = "Select Title as VNo,OutAmt as Amt,OutAmt_b as Amt_b from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
              "' and Type = 'TrOut' and IDate = '" & LoginDate & "'"
                GetCashSale(Sq_, True)

            Case "CAClosing" '"ယနေ့စာရင်းပိတ်ငွေ"
                '                ဒီနေရာပြင်ရန်
                '                SELECT TOP (200) AID, CashAccount, IDate, OpAmt, rKey, Store, OpAmt_b
                'FROM     TblCA_OpeningDaily

                'ဒီနေရာပြင်ရန်
                clickCloseAC()
                '            Dim sq As String = "SELECT    CA.Account as VNo,0 as Amt_b,  CASE 
                '        WHEN ISNULL(CA.isBank, 0) = 1 
                '            THEN ISNULL(B.BInAmt,0) - ISNULL(B.BOutAmt,0)
                '        ELSE ISNULL(B.InAmt,0) - ISNULL(B.OutAmt,0)
                '    END AS Amt FROM TblCA_Account AS CA
                'INNER JOIN TblCashAccount AS CAcc 
                '    ON CA.CA_AID = CAcc.AID AND CA.rKey = CAcc.rKey
                'OUTER APPLY ( SELECT SUM(InAmt)   AS InAmt,
                '        SUM(OutAmt)  AS OutAmt,
                '        SUM(InAmt_B) AS BInAmt,
                '        SUM(OutAmt_B) AS BOutAmt    FROM TblBalance AS B    WHERE B.rKey = '" & RegKey & "'        -- RegKey တို့ကို တိုက်ရိုက်ထည့်
                '      AND B.CashAccount = CAcc.CashAccount
                '      AND B.bankName = CA.Account) AS B WHERE CA.rKey = '" & RegKey & "' and CAcc.Store = N'" & LoginStore & "';"
                '            GetCashSale(sq, False)

        End Select
    End Sub
    Public Sub clickCloseAC()
        Try
            Me.Cursor = Cursors.WaitCursor
            Dim dt As DataTable = sp_CashBookCAClosingDetails(LoginStore, "sp_CashBookCAClosingDetails")
            With DgvRow
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 3
                    .Columns(0).DataPropertyName = "VNo"
                    .Columns(1).DataPropertyName = "Amt"
                    .Columns(2).DataPropertyName = "Amt_b"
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
    'Private Sub loadData()
    '    'isLoadType = 0
    '    Button3.Enabled = False
    '    Button4.Enabled = False
    '    pnlLoading.Visible = False
    'End Sub

    'Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
    '    'LoadLeft_CA()
    '    'LoadRight_CA()
    'End Sub
    'Private Sub BackgroundWorker1_ProgressChanged(sender As Object, e As System.ComponentModel.ProgressChangedEventArgs) Handles BackgroundWorker1.ProgressChanged
    '    ProgressBar1.Value = e.ProgressPercentage
    '    lblProgrssStd.Text = "Processing....." & ProgressBar1.Value.ToString() & "%"
    'End Sub
    'Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
    '    LoadAll()
    '    'isUpdate = False
    '    pnlLoading.Visible = False
    '    Button3.Enabled = True
    '    Button4.Enabled = True
    'End Sub

    '    Public Sub LoadLeft_CA()
    '        'If isLoadType = 0 Or isLoadType = 1 Then
    '        dt_left.Rows.Clear()
    '        BackgroundWorker1.ReportProgress(0)
    '        Dim dtOpening As Date = LoginDate.AddDays(-1) 'Cash Account ရဲ့ Opening မဟုတ်ဘဲ Store ရဲ့ opening ယူရန်
    '        '        Dim ac As String = "(SELECT TOP(1) AID FROM TblCashAccount 
    '        '                WHERE Store = N'" & LoginStore & "' 
    '        '                  AND rKey = '" & RegKey & "' 
    '        '                  AND CashAccount = N'" & LoginCashAccount & "' and isBank = 0)"

    '        '        Dim Sqc As String = "SELECT       SUM(OpAmt)  
    '        'FROM TblCA_OpeningDaily
    '        'WHERE CA_AID = " & ac & " 
    '        '  AND rKey = '" & RegKey & "'
    '        '  AND IDate = '" & dtOpening & "'"

    '        '        Dim ab As String = "(SELECT TOP(1) AID FROM TblCashAccount 
    '        '                WHERE Store = N'" & LoginStore & "' 
    '        '                  AND rKey = '" & RegKey & "' 
    '        '                  AND CashAccount = N'" & LoginCashAccount & "' and isBank = 1)"
    '        '        Dim Sqb As String = "SELECT       SUM(OpAmt)  
    '        'FROM TblCA_OpeningDaily
    '        'WHERE CA_AID = " & ab & " 
    '        '  AND rKey = '" & RegKey & "'
    '        '  AND IDate = '" & dtOpening & "'"


    '        Dim Sqc As String = "SELECT SUM(OpAmt)  FROM TblCA_OpeningDaily  WHERE Store = N'" & LoginStore & "'  AND rKey = '" & RegKey & "'  AND IDate = '" & dtOpening & "' AND isBank = 0"
    '        Dim Sqb As String = "SELECT SUM(OpAmt)  FROM TblCA_OpeningDaily  WHERE Store = N'" & LoginStore & "'  AND rKey = '" & RegKey & "'  AND IDate = '" & dtOpening & "' AND isBank = 1"

    '        Dim c As Double = GetString_to_Double(Sqc)
    '        Dim b As Double = GetString_to_Double(Sqb)
    '        dt_left.Rows.Add(New Object() {"ယနေ့စာရင်းဖွင့်ငွေ", c, b, c + b, "CAOpening"})
    '        BackgroundWorker1.ReportProgress(10)

    '        Dim a1 As String = "Select Top(1) SUM(InAmt),SUM(InAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '      "' and Type ='SLE' and isCrdSale = '0' and IDate = '" & LoginDate & "'"
    '        Dim x1() As Double = GetString_to_Double2Val(a1)
    '        dt_left.Rows.Add(New Object() {"လက်ငင်းရောင်း", Tp(x1(0)), Tp(x1(1)), Tp(x1(0) + x1(1)), "SLE"})
    '        BackgroundWorker1.ReportProgress(20)

    '        Dim a2 As String = "Select Top(1) SUM(InAmt),SUM(InAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '        "' and (Type ='CInByAmt' or Type = 'CInByVou') and CAID > 0 and IDate = '" & LoginDate & "'"
    '        Dim x2() As Double = GetString_to_Double2Val(a2)
    '        dt_left.Rows.Add(New Object() {"Customer ဆီမှ အကြွေးရငွေ", Tp(x2(0)), Tp(x2(1)), Tp(x2(0) + x2(1)), "CInByAmt"})
    '        BackgroundWorker1.ReportProgress(30)

    '        Dim a4 As String = "Select Top(1) SUM(InAmt),SUM(InAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '"' and Type ='CInSaYan' and CAID > 0 and IDate = '" & LoginDate & "'"
    '        Dim x4() As Double = GetString_to_Double2Val(a4)
    '        dt_left.Rows.Add(New Object() {"Customer ဆီမှ စရံရငွေ", Tp(x4(0)), Tp(x4(1)), Tp(x4(0) + x4(1)), "CInSaYan"})
    '        BackgroundWorker1.ReportProgress(40)

    '        Dim n1 As String = "Select Top(1) SUM(InAmt),SUM(InAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '"' and Type ='CInCODYa' and DliAID > 0 and IDate = '" & LoginDate & "'"
    '        Dim q1() As Double = GetString_to_Double2Val(n1)
    '        dt_left.Rows.Add(New Object() {"Customer ဆီမှ Deli COD ရငွေ", Tp(q1(0)), Tp(q1(1)), Tp(q1(0) + q1(1)), "CInCODYa"})
    '        BackgroundWorker1.ReportProgress(45)

    '        Dim n2 As String = "Select Top(1) SUM(InAmt),SUM(InAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '"' and Type ='CInYaYanShiYa' and CAID > 0 and IDate = '" & LoginDate & "'"
    '        Dim q2() As Double = GetString_to_Double2Val(n2)
    '        dt_left.Rows.Add(New Object() {"Customer ဆီမှ ရရန်ရှိ (ရ)", Tp(q2(0)), Tp(q2(1)), Tp(q2(0) + q2(1)), "CInYaYanShiYa"})
    '        BackgroundWorker1.ReportProgress(50)

    '        Dim n3 As String = "Select Top(1) SUM(InAmt),SUM(InAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '"' and Type ='SInSaYanBack' and SAID > 0 and IDate = '" & LoginDate & "'"
    '        Dim q3() As Double = GetString_to_Double2Val(n3)
    '        dt_left.Rows.Add(New Object() {"Supplier ဆီမှ စရံပြန်အမ်း", Tp(q3(0)), Tp(q3(1)), Tp(q3(0) + q3(1)), "SInSaYanBack"})
    '        BackgroundWorker1.ReportProgress(55)

    '        Dim n4 As String = "Select Top(1) SUM(InAmt),SUM(InAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '"' and Type ='SInYaYanShiYa' and SAID > 0 and IDate = '" & LoginDate & "'"
    '        Dim q4() As Double = GetString_to_Double2Val(n4)
    '        dt_left.Rows.Add(New Object() {"Supplier ဆီမှ ရရန်ရှိ (ရ)", Tp(q4(0)), Tp(q4(1)), Tp(q4(0) + q4(1)), "SInYaYanShiYa"})
    '        BackgroundWorker1.ReportProgress(65)

    '        Dim n5 As String = "Select Top(1) SUM(InAmt),SUM(InAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '"' and Type ='OthInKyoYa' and OAID > 0 and IDate = '" & LoginDate & "'"
    '        Dim q5() As Double = GetString_to_Double2Val(n5)
    '        dt_left.Rows.Add(New Object() {"အခြားဆီမှ ကြိုငွေပြန်ရ", Tp(q5(0)), Tp(q5(1)), Tp(q5(0) + q5(1)), "OthInKyoYa"})
    '        BackgroundWorker1.ReportProgress(70)

    '        Dim n6 As String = "Select Top(1) SUM(InAmt),SUM(InAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '"' and Type ='OthInBnk' and OAID > 0 and IDate = '" & LoginDate & "'"
    '        Dim q6() As Double = GetString_to_Double2Val(n6)
    '        dt_left.Rows.Add(New Object() {"အခြားဆီမှ ဘဏ်ချေးငွေရ", Tp(q6(0)), Tp(q6(1)), Tp(q6(0) + q6(1)), "OthInBnk"})
    '        BackgroundWorker1.ReportProgress(75)

    '        Dim n7 As String = "Select Top(1) SUM(InAmt),SUM(InAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '"' and Type ='OthInGenYa' and OAID > 0 and IDate = '" & LoginDate & "'"
    '        Dim q7() As Double = GetString_to_Double2Val(n7)
    '        dt_left.Rows.Add(New Object() {"အခြားဆီမှ အထွေထွေရ", Tp(q7(0)), Tp(q7(1)), Tp(q7(0) + q7(1)), "OthInGenYa"})
    '        BackgroundWorker1.ReportProgress(80)

    '        Dim a6 As String = "Select Top(1) SUM(InAmt),SUM(InAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '      "' and Type ='TrIn' and IDate = '" & LoginDate & "'"
    '        Dim x6() As Double = GetString_to_Double2Val(a6)
    '        dt_left.Rows.Add(New Object() {"လုပ်ငန်းတွင်းလွှဲငွေ (ဝင်)", Tp(x6(0)), Tp(x6(1)), Tp(x6(0) + x6(1)), "TrIn"})
    '        BackgroundWorker1.ReportProgress(90)

    '        Dim a7 As String = "Select Top(1) SUM(InAmt),SUM(InAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '       "' and Type = 'PRA' and IDate = '" & LoginDate & "'"
    '        Dim x7() As Double = GetString_to_Double2Val(a7)
    '        dt_left.Rows.Add(New Object() {"Purchase Return", Tp(x7(0)), Tp(x7(1)), Tp(x7(0) + x7(1)), "PRA"})
    '        BackgroundWorker1.ReportProgress(100)
    '        'End If

    '    End Sub

    '    Public Sub LoadRight_CA()
    '        'If isLoadType = 0 Or isLoadType = 2 Then

    '        dt_right.Rows.Clear()
    '        BackgroundWorker1.ReportProgress(0)
    '        Dim a1 As String = "Select Top(1) SUM(OutAmt),SUM(OutAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '            "' and Type = 'PUR' and isCrdPurchase = 0 and IDate = '" & LoginDate & "'"
    '        Dim x1() As Double = GetString_to_Double4Val(a1)
    '        dt_right.Rows.Add(New Object() {"ကုန်ပစ္စည်းလက်ငင်းဝယ်", Tp(x1(0)), Tp(x1(1)), Tp(x1(0) + x1(1)), "PUR"})
    '        BackgroundWorker1.ReportProgress(4)

    '        Dim n1 As String = "Select Top(1) SUM(OutAmt),SUM(OutAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '      "' and Type = 'COutPayYanShiPay' and CAID > '0' and IDate = '" & LoginDate & "'"
    '        Dim q1() As Double = GetString_to_Double2Val(n1)
    '        dt_right.Rows.Add(New Object() {"Customer ဆီသို့ ပေးရန်ရှိ (ပေး)", Tp(q1(0)), Tp(q1(1)), Tp(q1(0) + q1(1)), "COutPayYanShiPay"})
    '        BackgroundWorker1.ReportProgress(8)

    '        Dim a12 As String = "Select Top(1) SUM(OutAmt),SUM(OutAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '      "' and Type = 'COutSaYanBack' and CAID > '0' and IDate = '" & LoginDate & "'"
    '        Dim x12() As Double = GetString_to_Double2Val(a12)
    '        dt_right.Rows.Add(New Object() {"Customer ဆီသို့ စရံငွေပြန်အမ်း", Tp(x12(0)), Tp(x12(1)), Tp(x12(0) + x12(1)), "COutSaYanBack"})
    '        BackgroundWorker1.ReportProgress(12)

    '        Dim a2 As String = "Select Top(1) SUM(OutAmt),SUM(OutAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '      "' and (Type = 'SOutByAmt' or Type ='SOutByVou') and SAID > '0' and IDate = '" & LoginDate & "'"
    '        Dim x2() As Double = GetString_to_Double2Val(a2)
    '        dt_right.Rows.Add(New Object() {"Supplier ဆီသို့ အကြွေးဆပ်", Tp(x2(0)), Tp(x2(1)), Tp(x2(0) + x2(1)), "SOutByAmt"})
    '        BackgroundWorker1.ReportProgress(16)

    '        Dim a4 As String = "Select Top(1) SUM(OutAmt),SUM(OutAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '     "' and Type = 'SOutSaYanPay'  and SAID > 0 and IDate = '" & LoginDate & "'"
    '        Dim x4() As Double = GetString_to_Double2Val(a4)
    '        dt_right.Rows.Add(New Object() {"Supplier ဆီသို့ စရံပေး", Tp(x4(0)), Tp(x4(1)), Tp(x4(0) + x4(1)), "SOutSaYanPay"})
    '        BackgroundWorker1.ReportProgress(20)

    '        Dim n2 As String = "Select Top(1) SUM(OutAmt),SUM(OutAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '     "' and Type = 'SOutPayYanShiPay'  and SAID > 0 and IDate = '" & LoginDate & "'"
    '        Dim q2() As Double = GetString_to_Double2Val(n2)
    '        dt_right.Rows.Add(New Object() {"Supplier ဆီသို့ ပေးရန်ရှိ (ပေး)", Tp(q2(0)), Tp(q2(1)), Tp(q2(0) + q2(1)), "SOutPayYanShiPay"})
    '        BackgroundWorker1.ReportProgress(24)

    '        Dim n3 As String = "Select Top(1) SUM(OutAmt),SUM(OutAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '     "' and Type = 'SOutConsg'  and SAID > 0 and IDate = '" & LoginDate & "'"
    '        Dim q3() As Double = GetString_to_Double2Val(n3)
    '        dt_right.Rows.Add(New Object() {"Supplier ထံသို့ Consigment ပေးငွေ", Tp(q3(0)), Tp(q3(1)), Tp(q3(0) + q3(1)), "SOutConsg"})
    '        BackgroundWorker1.ReportProgress(28)

    '        Dim n4 As String = "Select Top(1) SUM(OutAmt),SUM(OutAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '     "' and Type = 'OthOutKyoAmt'  and OAID > 0 and IDate = '" & LoginDate & "'"
    '        Dim q4() As Double = GetString_to_Double2Val(n4)
    '        dt_right.Rows.Add(New Object() {"အခြားဆီသို့ ကြိုငွေပေး", Tp(q4(0)), Tp(q4(1)), Tp(q4(0) + q4(1)), "OthOutKyoAmt"})
    '        BackgroundWorker1.ReportProgress(32)

    '        Dim n5 As String = "Select Top(1) SUM(OutAmt),SUM(OutAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '     "' and Type = 'SOutBankAmt'  and OAID > 0 and IDate = '" & LoginDate & "'"
    '        Dim q5() As Double = GetString_to_Double2Val(n5)
    '        dt_right.Rows.Add(New Object() {"အခြားဆီသို့ ဘဏ်ချေးငွေဆပ်", Tp(q5(0)), Tp(q5(1)), Tp(q5(0) + q5(1)), "SOutBankAmt"})
    '        BackgroundWorker1.ReportProgress(36)

    '        Dim a3 As String = "Select Top(1) SUM(OutAmt),SUM(OutAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '"' and Type = 'SRA' and IDate = '" & LoginDate & "'"
    '        Dim x3() As Double = GetString_to_Double2Val(a3)
    '        dt_right.Rows.Add(New Object() {"Sale Refund", Tp(x3(0)), Tp(x3(1)), Tp(x3(0) + x3(1)), "SRA"})
    '        BackgroundWorker1.ReportProgress(40)
    '        'ငွေစာရင်းခေါင်းစဉ်လိုက် loop ထည့်ရန်
    '        load_Expense()
    '        BackgroundWorker1.ReportProgress(60)

    '        Dim a13 As String = "Select Top(1) SUM(OutAmt),SUM(OutAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '      "' and Type = N'VC§' and IDate = '" & LoginDate & "'"
    '        Dim x13() As Double = GetString_to_Double2Val(a13)
    '        dt_right.Rows.Add(New Object() {"Variable Cost", Tp(x13(0)), Tp(x13(1)), Tp(x13(0) + x13(1)), "VC§"})
    '        BackgroundWorker1.ReportProgress(70)

    '        Dim a5 As String = "Select Top(1) SUM(OutAmt),SUM(OutAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '"' and Type = 'OutSyFixed'   and IDate = '" & LoginDate & "'"
    '        Dim x5() As Double = GetString_to_Double2Val(a5)
    '        dt_right.Rows.Add(New Object() {"ပုံသေပိုင်အတွက် စရံပေး", Tp(x5(0)), Tp(x5(1)), Tp(x5(0) + x5(1)), "OutSyFixed"})
    '        BackgroundWorker1.ReportProgress(75)

    '        Dim a9 As String = "Select Top(1) SUM(OutAmt),SUM(OutAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '"' and Type = 'OutFxAsst' and IDate = '" & LoginDate & "'"
    '        Dim x9() As Double = GetString_to_Double2Val(a9)
    '        dt_right.Rows.Add(New Object() {"ပုံသေပိုင်ဝယ်/ငှား(fixed assets)", Tp(x9(0)), Tp(x9(1)), Tp(x9(0) + x9(1)), "OutFxAsst"})
    '        BackgroundWorker1.ReportProgress(80)

    '        Dim a10 As String = "Select Top(1) SUM(OutAmt),SUM(OutAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '        "' and Type = N'PD§' and IDate = '" & LoginDate & "'"
    '        Dim x10() As Double = GetString_to_Double2Val(a10)
    '        dt_right.Rows.Add(New Object() {"ပိုင်ရှင်ယူငွေ", Tp(x10(0)), Tp(x10(1)), Tp(x10(0) + x10(1)), "PD§"})
    '        BackgroundWorker1.ReportProgress(85)

    '        Dim a11 As String = "Select Top(1) SUM(OutAmt),SUM(OutAmt_b) from TblBalance Where Store = N'" & LoginStore & "' and rKey = '" & RegKey &
    '      "' and Type = 'TrOut' and IDate = '" & LoginDate & "'"
    '        Dim x11() As Double = GetString_to_Double2Val(a11)
    '        dt_right.Rows.Add(New Object() {"လုပ်ငန်းတွင်းလွှဲငွေ (ထွက်)", Tp(x11(0)), Tp(x11(1)), Tp(x11(0) + x11(1)), "TrOut"})
    '        BackgroundWorker1.ReportProgress(90)

    '        'ပြီး
    '        Dim sq As String = "SELECT   SUM(CASE  WHEN ISNULL(CA.isBank, 0) = 1 THEN ISNULL(B.BInAmt,0) - ISNULL(B.BOutAmt,0)
    '            ELSE ISNULL(B.InAmt,0) - ISNULL(B.OutAmt,0)  END) AS OutAmt FROM TblCA_Account AS CA
    '    INNER JOIN TblCashAccount AS CAcc  ON CA.CA_AID = CAcc.AID AND CA.rKey = CAcc.rKey
    '    OUTER APPLY (SELECT  SUM(InAmt)  AS InAmt,SUM(OutAmt)  AS OutAmt, SUM(InAmt_B) AS BInAmt,
    '            SUM(OutAmt_B) AS BOutAmt  FROM TblBalance AS B    WHERE B.rKey = '" & RegKey & "'        -- RegKey တို့ကို တိုက်ရိုက်ထည့်
    '          AND B.CashAccount = CAcc.CashAccount  AND B.bankName = CA.Account) AS B WHERE CA.rKey = '" & RegKey & "' and CAcc.Store = N'" & LoginStore & "' AND CA.Account "
    '        Dim cq As String = sq & " = 'CASH';"
    '        Dim bq As String = sq & " <> 'CASH';"
    '        Dim c As Double = GetString_to_Double(cq)
    '        Dim b As Double = GetString_to_Double(bq)
    '        dt_right.Rows.Add(New Object() {"ယနေ့စာရင်းပိတ်ငွေ", Tp(c), Tp(b), Tp(c + b), "CAClosing"})
    '        'End If
    '        BackgroundWorker1.ReportProgress(100)
    '    End Sub
    'Private Sub load_Expense()
    '    Dim qry As String = "Select Title,SUM(OutAmt) as amt_c,SUM(OutAmt_b) as amt_b From TblBalance Where  rKey = '" + RegKey +
    '        "' and Type = N'Expense§' and IDate = '" & LoginDate & "' and Store = N'" & LoginStore & "'  Group By Title,rKey,Type"
    '    Dim da As SqlDataAdapter
    '    Dim ds As New DataSet
    '    da = New SqlDataAdapter(qry, conn)
    '    da.Fill(ds, "E")
    '    If ds.Tables("E").Rows().Count > 0 Then
    '        For i As Integer = 0 To ds.Tables("E").Rows().Count - 1
    '            dt_right.Rows.Add(New Object() {ds.Tables("E").Rows(i).Item("Title"), ds.Tables("E").Rows(i).Item("amt_c"), ds.Tables("E").Rows(i).Item("OutAmt_b"),
    '                              ds.Tables("E").Rows(i).Item("amt_c") + ds.Tables("E").Rows(i).Item("OutAmt_b"), "Expense§"})
    '        Next
    '    End If
    'End Sub
End Class
