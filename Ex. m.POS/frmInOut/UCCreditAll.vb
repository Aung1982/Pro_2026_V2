Imports System.Data.SqlClient
Imports System.Data.SQLite

Public Class UCCreditAll
    Public Shared U As UCCreditAll
    Public Shared Dgv_Sup As DataGridView
    Public Shared Dgv_ByOne As DataGridView
    Public Shared DGV_Cust As DataGridView
    Public Shared DGV_Oth As DataGridView
    Public Shared Dgv_ByOneSup As DataGridView
    Dim isAllFilter As Boolean
    Dim pAID As Integer
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub LoadIni()
        isAllFilter = False
        pAID = 0

        Dgv_ByOneSup.Visible = False
        DGV_Oth.Visible = False
        DGV_Cust.Visible = False
        pnlAllSC.Visible = False
        Dgv_ByOne.Visible = False
        Dgv_Sup.Visible = True
        'cboSearchType.Visible = False
        'txtFindBySelect.Visible = False
        txtSDate.Visible = False
        PictureBox4.Visible = False
        txtEDate.Visible = False
        PictureBox3.Visible = False

        If Std_Currency <> "" Then
            Dgv_ByOneSup.Columns(7).HeaderText = "သင့်ငွေ (" & Std_Currency & ")"
            Dgv_ByOneSup.Columns(10).HeaderText = "ပေးငွေ (" & Std_Currency & ")"

            Dgv_Sup.Columns(8).HeaderText = "စာရင်းဖွင့် (" & Std_Currency & ")"
            Dgv_Sup.Columns(6).HeaderText = "ပေးရန်ကျန် (" & Std_Currency & ")"
        End If
    End Sub
    Private Sub DesignDGV(ByVal dgv As DataGridView)
        With dgv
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
    Private Sub UCCreditAll_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(DGVSup)
        DesignDGV(DgvByOne)
        DesignDGV(DGVCust)
        DesignDGV(DGVOth)
        DesignDGV(DgvByOneSup)

        DgvByOneSup.Location = New Point(1, 65)
        DgvByOneSup.Width = 1091
        DgvByOneSup.Height = 547

        DGVOth.Location = New Point(1, 65)
        DGVOth.Width = 1091
        DGVOth.Height = 547

        DGVSup.Location = New Point(1, 65)
        DGVSup.Width = 1091
        DGVSup.Height = 547

        DgvByOne.Location = New Point(1, 65)
        DgvByOne.Width = 1091
        DgvByOne.Height = 547

        DGVCust.Location = New Point(1, 65)
        DGVCust.Width = 1091
        DGVCust.Height = 547

        Dgv_Sup = Me.DGVSup
        Dgv_ByOne = Me.DgvByOne
        DGV_Cust = Me.DGVCust
        DGV_Oth = Me.DGVOth
        Dgv_ByOneSup = Me.DgvByOneSup
        pnlAllSC.Location = New Point(txtFindBySelect.Location.X, txtFindBySelect.Location.Y + 30)
    End Sub
    Private Sub UIbyOneOrAll(ByVal v As Boolean)
        ' cboSearchType.Visible = True
        pnlAllSC.Visible = False
        'txtFindBySelect.Visible = True
        txtSDate.Visible = v
        PictureBox4.Visible = v
        txtEDate.Visible = v
        PictureBox3.Visible = v
    End Sub
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If cboAllorByOne.Text = "တစ်ဦးချင်း" Then
            FindByOne()
        Else
            FindByAll()
        End If
    End Sub
    Private Sub FindByAll()
        Select Case cboRptType.Text
            Case "Customer", "Deli", "Other"
                LoadDgvAllCust()
            Case "Supplier"
                LoadDgvAllSup()
        End Select
    End Sub
    Private Sub FindByOne()
        If isAllFilter = False Then
            MsgBox("Find User First!")
            Exit Sub
        End If
        'Select Case cboRptType.Text
        '    Case "Customer", "Deli", "Other"
        Find_CustDeli_ByOne()
        '    Case "Supplier"
        'End Select
    End Sub
    Private Sub Find_CustDeli_ByOne()
        Dim dt As DataTable
        'Select Case cboRptType.Text
        '    Case "Customer"
        '        dt = sp_CreditCustomerLedger(pAID, txtSDate.Text, txtEDate.Text, "sp_CreditCustomerLedger")
        '    Case "Deli"
        '        dt = sp_CreditCustomerLedger(pAID, txtSDate.Text, txtEDate.Text, "sp_CreditDeliLedger")
        '    Case "Other"
        '        dt = sp_CreditCustomerLedger(pAID, txtSDate.Text, txtEDate.Text, "sp_CreditOtherLedger")
        '    Case "Supplier"
        '        dt = sp_CreditCustomerLedger(pAID, txtSDate.Text, txtEDate.Text, "sp_CreditSupplierLedger")
        'End Select
        Dim stDate As String = ConvertandSplit(txtSDate.Value.ToString)
        Dim edDate As String = ConvertandSplit(txtEDate.Value.ToString)
        dt = Api_DtTable("http://150.95.89.109:8090/api/Cash/Find_CustDeli_ByOne/" & pAID & "/" & stDate & "/" & edDate & "/" & RegKey & "/" & cboRptType.Text)

        Try
            Select Case cboRptType.Text
                Case "Customer", "Deli"
                    With Dgv_ByOne
                        .Visible = True
                        DGV_Cust.Visible = False
                        Dgv_Sup.Visible = False
                        DGV_Oth.Visible = False
                        Dgv_ByOneSup.Visible = False
                        .DataSource = Nothing
                        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                            .AutoGenerateColumns = False
                            .ColumnCount = 11
                            .Columns(0).DataPropertyName = "AID"
                            .Columns(1).DataPropertyName = "IDate"
                            .Columns(2).DataPropertyName = "VNo"
                            .Columns(3).DataPropertyName = "Barcode"
                            .Columns(4).DataPropertyName = "StockName"
                            .Columns(5).DataPropertyName = "Qty"
                            .Columns(6).DataPropertyName = "Total"
                            .Columns(7).DataPropertyName = "Dis"
                            .Columns(8).DataPropertyName = "Cash"
                            .Columns(9).DataPropertyName = "Remark"
                            .Columns(10).DataPropertyName = "Store"
                            .DataSource = dt
                            .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                            .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                        End If
                    End With
                Case "Other"
                    With DGV_Oth
                        .Visible = True
                        DGV_Cust.Visible = False
                        Dgv_Sup.Visible = False
                        Dgv_ByOne.Visible = False
                        Dgv_ByOneSup.Visible = False
                        .DataSource = Nothing
                        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                            .AutoGenerateColumns = False
                            .ColumnCount = 9
                            .Columns(0).DataPropertyName = "AID"
                            .Columns(1).DataPropertyName = "IDate"
                            .Columns(2).DataPropertyName = "VNo"
                            .Columns(3).DataPropertyName = "Abt"
                            .Columns(4).DataPropertyName = "Title"
                            .Columns(5).DataPropertyName = "OutAmt"
                            .Columns(6).DataPropertyName = "InAmt"
                            .Columns(7).DataPropertyName = "Remark"
                            .Columns(8).DataPropertyName = "Store"
                            .DataSource = dt
                            .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                            .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                        End If
                    End With
                Case "Supplier"
                    With Dgv_ByOneSup
                        .Visible = True
                        DGV_Cust.Visible = False
                        Dgv_Sup.Visible = False
                        DGV_Oth.Visible = False
                        Dgv_ByOne.Visible = False
                        .DataSource = Nothing
                        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                            .AutoGenerateColumns = False
                            .ColumnCount = 13
                            .Columns(0).DataPropertyName = "AID"
                            .Columns(1).DataPropertyName = "IDate"
                            .Columns(2).DataPropertyName = "VNo"
                            .Columns(3).DataPropertyName = "Barcode"
                            .Columns(4).DataPropertyName = "StockName"
                            .Columns(5).DataPropertyName = "Qty"
                            .Columns(6).DataPropertyName = "Total"
                            .Columns(7).DataPropertyName = "TotalF"
                            .Columns(8).DataPropertyName = "Dis"
                            .Columns(9).DataPropertyName = "Cash"
                            .Columns(10).DataPropertyName = "CashF"
                            .Columns(11).DataPropertyName = "Remark"
                            .Columns(12).DataPropertyName = "Store"
                            If Std_Currency <> "" Then
                                .Columns(7).Visible = True
                                .Columns(10).Visible = True
                            Else
                                .Columns(7).Visible = False
                                .Columns(10).Visible = False
                            End If
                            .DataSource = dt
                            .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                            .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                        End If
                    End With

            End Select

        Catch Ex As Exception
            MsgBox("Error: " & Ex.Message)
        End Try

    End Sub
    Private Sub cboAllorByOne_DropDownClosed(sender As Object, e As EventArgs) Handles cboAllorByOne.DropDownClosed
        If cboAllorByOne.Text = "အားလုံး" Then
            UIbyOneOrAll(False)
            Dgv_ByOne.Visible = False
            If cboRptType.Text = "Supplier" Then
                Dgv_Sup.Visible = True
                DGV_Cust.Visible = False
            Else
                DGV_Cust.Visible = True
                Dgv_Sup.Visible = False
            End If
        Else
            UIbyOneOrAll(True)
            DGV_Cust.Visible = False
            Dgv_Sup.Visible = False
            DGV_Oth.Visible = False
            Dgv_ByOne.Visible = True
            Dgv_ByOneSup.Visible = True
        End If
        cboSearchType.SelectedIndex = 0
        txtFindBySelect.Text = ""
    End Sub
    Public Sub LoadDgvAllCust() 'ByVal v1 As String, ByVal str As String)
        Try
            '            Dim adding As String = ""
            '            If isAllFilter Then
            '                Select Case cboSearchType.Text
            '                    Case "အမည်"
            '                        adding = " and S.CName = N'" & txtFindBySelect.Text & "'"
            '                    Case "ဖုန်းနံပါတ်"
            '                        adding = " and S.PhNo = N'" & txtFindBySelect.Text & "'"
            '                    Case "လိပ်စာ"
            '                        adding = " and S.Address = N'" & txtFindBySelect.Text & "'"
            '                    Case "မြို့အမည်"
            '                        adding = " and S.Town = N'" & txtFindBySelect.Text & "'"
            '                End Select
            '            End If

            '            Dim qy As String = ""
            '            Select Case cboRptType.Text
            '                Case "Customer"
            '                    '                  qy = "SELECT ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,S.AID,S.CName AS SName,S.PhNo,S.Address,S.OAmt,ISNULL(Sale.Amt,0) + S.OAmt - ISNULL(Bal.Amt,0) AS Blc,
            '                    '  S.Remark,S.limitAmt,(S.Town + ', ' + S.Division) AS TwnDivi FROM TblCProfile AS S LEFT JOIN (SELECT CID, SUM((Price - Discount + Tax) * Qty) AS Amt   FROM TblSale   WHERE isFOC = 0           
            '                    '  GROUP BY CID) AS Sale ON Sale.CID = S.AID LEFT JOIN (SELECT CAID, SUM(((InAmt + InAmt_b) + DisAmt) - (OutAmt + OutAmt_b)) AS Amt  FROM TblBalance  GROUP BY CAID) AS Bal ON Bal.CAID = S.AID WHERE S.AID > 0  
            '                    'AND S.rKey = '" & RegKey & "'" & adding & ";"

            '                    qy = "SELECT  ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,S.CName AS SName,S.PhNo,S.Address,S.OAmt,S.AID,S.Remark,S.limitAmt,
            '(S.Town + ', ' + S.Division) AS TwnDivi,( ISNULL(S.OAmt,0)  + ISNULL(SaleData.SaleAmt,0)   + ISNULL(BalData.OutAmt,0)  - ISNULL(BalData.InAmt,0)
            '    ) AS Amt FROM TblCProfile AS S LEFT JOIN (SELECT D.CID, SUM(((D.Price + D.Tax - D.Discount) * D.Qty)    - ((D.Price + D.Tax - D.Discount) * D.RQty)) AS SaleAmt
            '    FROM TblSale AS D   WHERE D.rKey = '" & RegKey & "' and isFOC = 0   GROUP BY D.CID) SaleData ON SaleData.CID = S.AID LEFT JOIN ( SELECT D1.CAID,
            '           SUM(CASE WHEN D1.DliCashType != 'COD' THEN (OutAmt + OutAmt_b) ELSE 0 END) AS OutAmt,  SUM(CASE WHEN D1.DliCashType != 'COD' THEN (InAmt + DisAmt + InAmt_b) ELSE 0 END) AS InAmt
            '    FROM TblBalance AS D1    WHERE D1.rKey ='" & RegKey & "' GROUP BY D1.CAID) BalData ON BalData.CAID = S.AID WHERE S.rKey = '" & RegKey & "'" & adding & ";"
            '                Case "Deli"
            '                    '                  qy = "SELECT ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,S.AID,S.DName AS SName,S.PhNo,S.Address,0 as OAmt,ISNULL(Sale.Amt,0)  - ISNULL(Bal.Amt,0) AS Blc,
            '                    '  '' as Remark,0 as limitAmt,'' AS TwnDivi FROM TblDProfile AS S LEFT JOIN (SELECT DliAID, SUM((Price - Discount + Tax) * Qty) AS Amt   FROM TblSale   WHERE isFOC = 0           
            '                    '  GROUP BY DliAID) AS Sale ON Sale.DliAID = S.AID LEFT JOIN (SELECT DliAID, SUM(((InAmt + InAmt_b) + DisAmt) - (OutAmt + OutAmt_b)) AS Amt  FROM TblBalance  GROUP BY DliAID) AS Bal ON Bal.DliAID = S.AID WHERE S.AID > 0  
            '                    'AND S.rKey = '" & RegKey & "'" & adding & ";"

            '                    qy = "SELECT   ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,S.DName AS SName,S.PhNo,S.Address,S.OAmt,S.AID,'' as Remark,0 as limitAmt,
            'S.Town AS TwnDivi,(ISNULL(S.OAmt,0) + ISNULL(SaleData.SaleAmt,0)  + ISNULL(BalData.OutAmt,0)  - ISNULL(BalData.InAmt,0)) AS Amt FROM TblDProfile AS S
            'LEFT JOIN (SELECT D.DliAID,   SUM(((D.Price + D.Tax - D.Discount) * D.Qty)  - ((D.Price + D.Tax - D.Discount) * D.RQty)) AS SaleAmt
            '    FROM TblSale AS D    WHERE D.rKey ='" & RegKey & "' AND D.isFOC = 0    GROUP BY D.DliAID) SaleData ON SaleData.DliAID = S.AID LEFT JOIN (SELECT D1.DliAID,
            '           SUM(CASE WHEN D1.DliCashType != 'COD' THEN (OutAmt + OutAmt_b) ELSE 0 END) AS OutAmt,
            '           SUM(CASE WHEN D1.DliCashType != 'COD' THEN (InAmt + DisAmt + InAmt_b) ELSE 0 END) AS InAmt
            '    FROM TblBalance AS D1     WHERE D1.rKey = '" & RegKey & "'    GROUP BY D1.DliAID
            ') BalData ON BalData.DliAID = S.AID WHERE S.rKey = '" & RegKey & "'" & adding & ";"

            '                Case "Other"
            '                    Dim Q As String = "(SELECT ISNULL(SUM(D1.OutAmt + D1.OutAmt_b),0)  - ISNULL(SUM(D1.InAmt + D1.InAmt_b),0) from TblBalance As D1 where D1.OAID = S.AID and rKey = '" + RegKey + "' Group By D1.OAID) As Amt"
            '                    qy = "SELECT  CName AS SName,PhNo,Address,0 as OAmt,'' as Remark,0 as limitAmt,'' AS TwnDivi," & Q & " FROM    TblOProfile As S Where S.rKey = '" & RegKey & "'" & adding & ""
            '            End Select

            Dim dt As DataTable
            'Dim da As SqlDataAdapter
            'Dim ds As New DataSet
            'da = New SqlDataAdapter(qy, conn)
            'da.Fill(ds, "E")
            dt = Api_DtTable("http://150.95.89.109:8090/api/Cash/LoadDgvAllCust/" & isAllFilter & "/" & cboSearchType.Text & "/" & txtFindBySelect.Text & "/" & cboRptType.Text & "/" & RegKey)
            With DGV_Cust
                .Visible = True
                Dgv_ByOne.Visible = False
                Dgv_Sup.Visible = False
                DGV_Oth.Visible = False
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 10
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "SName"
                    .Columns(2).DataPropertyName = "PhNo"
                    .Columns(3).DataPropertyName = "Address"
                    .Columns(4).DataPropertyName = "TwnDivi"
                    .Columns(5).DataPropertyName = "limitAmt"
                    .Columns(6).DataPropertyName = "OAmt"
                    .Columns(7).DataPropertyName = "Amt"
                    .Columns(8).DataPropertyName = "AID"
                    .Columns(9).DataPropertyName = "Remark"
                    Dim R As DataRow = dt.NewRow
                    Dim r0 As Double = dt.Compute("SUM(Amt)", "")
                    R("Address") = "Total"
                    R("Amt") = r0
                    dt.Rows.Add(R)
                    .DataSource = dt ' ds.Tables("E")
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders

                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft9b
                    Select Case cboRptType.Text
                        Case "Customer"
                            .Columns(4).Visible = True
                            .Columns(5).Visible = True
                            .Columns(6).Visible = True
                            .Columns(9).Visible = True
                        Case "Deli", "Other"
                            .Columns(4).Visible = False
                            .Columns(5).Visible = False
                            .Columns(6).Visible = False
                            .Columns(9).Visible = False
                    End Select
                    'If DoSle_Std = "CustomerAll" Then
                    '    lblYaAmtKs.Text = Tp(CStr(r0))
                    'Else
                    '    lblPayAmtKs.Text = Tp(CStr(r0))
                    '    lblPayAmtC.Text = Tp(CStr(r2))
                    'End If
                End If
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    Public Sub LoadDgvAllSup()
        Try
            'Dim adding As String = ""
            'If isAllFilter Then
            '    Select Case cboSearchType.Text
            '        Case "အမည်"
            '            adding = " and S.SName = N'" & txtFindBySelect.Text & "'"
            '        Case "ဖုန်းနံပါတ်"
            '            adding = " and S.PhNo = N'" & txtFindBySelect.Text & "'"
            '        Case "လိပ်စာ"
            '            adding = " and S.Address = N'" & txtFindBySelect.Text & "'"
            '        Case "မြို့အမည်"
            '            adding = " and S.Town = N'" & txtFindBySelect.Text & "'"
            '    End Select
            'End If
            Dim dt As DataTable
            dt = Api_DtTable("http://150.95.89.109:8090/api/Cash/LoadDgvAllSup/" & isAllFilter & "/" & cboSearchType.Text & "/" & txtFindBySelect.Text & "/" & RegKey)
            '            '            Dim qy As String = "SELECT  S.AID,S.SName,S.PhNo,S.Address,S.OAmt,S.FAmt,S.Remark,ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,(S.Town + ', ' + S.Division) as TwnDivi,
            '            '    ISNULL(P.PAmt, 0) + S.OAmt - ISNULL(B.BAmt, 0) AS Blc,ISNULL(P.FAmt, 0) + S.FAmt - ISNULL(B.BAmtC, 0) AS Blc2 FROM TblSProfile AS S
            '            'LEFT JOIN (SELECT SID, SUM(Price * Qty) AS PAmt, SUM(FPrice * Qty) AS FAmt  FROM TblPurchase  GROUP BY SID) AS P ON P.SID = S.AID
            '            'LEFT JOIN (SELECT SAID, SUM(OutAmt + DisAmt) AS BAmt, SUM(OutAmtC + DisAmtC) AS BAmtC  FROM TblBalance Where  isFOC = 0    GROUP BY SAID) AS B ON B.SAID = S.AID
            '            'WHERE S.AID > 0  AND S.rKey = '" & RegKey & "'" & adding & ";"
            '            Dim qy As String = "SELECT  S.AID,S.SName,S.PhNo,S.Address,S.OAmt,S.FAmt,S.Remark,ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,
            '(S.Town + ', ' + S.Division) as TwnDivi,(ISNULL(S.OAmt,0)  + ISNULL(P.PurchaseAmt,0) + ISNULL(B.InAmt,0)
            '        - ISNULL(B.OutAmt,0) ) AS Amt, ( ISNULL(P.FPurchaseAmt,0)
            '        - ISNULL(B.OutCost,0)) AS FrAmt FROM TblSProfile AS S LEFT JOIN ( SELECT D.SID,
            '           SUM((D.Price * D.Qty) - (D.Price * D.RQty)) AS PurchaseAmt,
            '           SUM((D.FPrice * D.Qty) - (D.FPrice * D.RQty)) AS FPurchaseAmt
            '    FROM TblPurchase AS D    WHERE rKey = '" & RegKey & "' AND isFOC = 0
            '    GROUP BY D.SID) P ON P.SID = S.AID LEFT JOIN ( SELECT D1.SAID,
            '           SUM(ISNULL(InAmt,0) + ISNULL(DisAmt,0) + ISNULL(InAmt_b,0)) AS InAmt,
            '           SUM(ISNULL(OutAmt,0) + ISNULL(DisAmt,0) + ISNULL(OutAmt_b,0)) AS OutAmt,
            '           SUM(ISNULL(OutAmtC,0) + ISNULL(DisAmtC,0)) AS OutCost
            '    FROM TblBalance AS D1    WHERE rKey = '" & RegKey & "'    GROUP BY D1.SAID) B ON B.SAID = S.AID WHERE S.rKey = '" & RegKey & "'" & adding & ";"
            '            Dim da As SqlDataAdapter
            '            Dim ds As New DataSet
            '            da = New SqlDataAdapter(qy, conn)
            '            da.Fill(ds, "E")
            '            dt = ds.Tables("E")
            With Dgv_Sup
                .Visible = True
                Dgv_ByOne.Visible = False
                DGV_Cust.Visible = False
                DGV_Oth.Visible = False
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 11
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "SName"
                    .Columns(2).DataPropertyName = "PhNo"
                    .Columns(3).DataPropertyName = "Address"
                    .Columns(4).DataPropertyName = "TwnDivi"
                    .Columns(5).DataPropertyName = "OAmt"
                    .Columns(6).DataPropertyName = "FAmt"
                    .Columns(7).DataPropertyName = "Amt"
                    .Columns(8).DataPropertyName = "FrAmt"
                    If Std_Currency <> "" Then 'Dgv_Sup
                        .Columns(8).Visible = True
                        .Columns(6).Visible = True
                    Else
                        .Columns(8).Visible = True
                        .Columns(6).Visible = True
                    End If
                    .Columns(9).DataPropertyName = "AID"
                    .Columns(10).DataPropertyName = "Remark"
                    Dim R As DataRow = dt.NewRow
                    Dim r0 As Double = dt.Compute("SUM(Amt)", "")
                    Dim r2 As Double = dt.Compute("SUM(FrAmt)", "")
                    R("Address") = "Total"
                    R("Amt") = r0
                    R("FrAmt") = r2
                    dt.Rows.Add(R)
                    .DataSource = dt ' ds.Tables("E")
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders

                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft9b

                    'If DoSle_Std = "CustomerAll" Then
                    '    lblYaAmtKs.Text = Tp(CStr(r0))
                    'Else
                    '    lblPayAmtKs.Text = Tp(CStr(r0))
                    '    lblPayAmtC.Text = Tp(CStr(r2))
                    'End If
                End If
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    Private Sub DataGridView1_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellDoubleClick
        Try
            txtFindBySelect.Text = DataGridView1.CurrentRow.Cells(0).Value
            txtFindBySelect.Focus()
            pAID = DataGridView1.CurrentRow.Cells(3).Value
            isAllFilter = True
        Catch ex As Exception
        End Try
        pnlAllSC.Visible = False
    End Sub
    Private Sub DataGridView1_KeyDown(sender As Object, e As KeyEventArgs) Handles DataGridView1.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Try
                    txtFindBySelect.Text = DataGridView1.CurrentRow.Cells(0).Value
                    txtFindBySelect.Focus()
                    pAID = DataGridView1.CurrentRow.Cells(3).Value
                    isAllFilter = True
                Catch ex As Exception
                End Try
                pnlAllSC.Visible = False
            Case Keys.Up
                If pnlAllSC.Visible = True And DataGridView1.RowCount > 1 And DataGridView1.CurrentRow.Index = 0 Then
                    txtFindBySelect.Focus()
                End If
        End Select
    End Sub
    Private Sub txtSCAll_KeyDown(sender As Object, e As KeyEventArgs) Handles txtFindBySelect.KeyDown
        Select Case e.KeyData
            Case Keys.Down
                If pnlAllSC.Visible = True And DataGridView1.RowCount > 1 Then
                    DataGridView1.Focus()
                    DataGridView1.Rows(0).Selected = True
                End If
            Case Keys.Enter
                pnlAllSC.Visible = False

        End Select
    End Sub
    Private Sub txtSCAll_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtFindBySelect.TextChanged
        isAllFilter = False
        pAID = 0
        If txtFindBySelect.Text <> "" Then
            pnlAllSC.Visible = True
            Select Case cboRptType.Text
                Case "Customer"
                    Select Case cboSearchType.Text
                        Case "အမည်"
                            If SrvCloud = "f" Then
                                Find_List_All("Select Top(100)  AID,CName,PhNo,Address From TblCProfile Where CName like N'%" & txtFindBySelect.Text & "%' order by CName")
                            Else
                                Find_List_All("Select  AID,CName,PhNo,Address From TblCProfile Where UPPER(CName) like UPPER('%" & txtFindBySelect.Text & "%')  order by CName")
                            End If
                        Case "ဖုန်းနံပါတ်"
                            If SrvCloud = "f" Then
                                Find_List_All("Select Top(100)  AID,CName,PhNo,Address From TblCProfile Where PhNo like N'%" & txtFindBySelect.Text & "%' order by PhNo")
                            Else
                                Find_List_All("Select  AID,CName,PhNo,Address From TblCProfile Where UPPER(PhNo) like UPPER('%" & txtFindBySelect.Text & "%')  order by PhNo")
                            End If
                        Case "လိပ်စာ"
                            If SrvCloud = "f" Then
                                Find_List_All("Select Top(100)  AID,CName,PhNo,Address From TblCProfile Where Address like N'%" & txtFindBySelect.Text & "%' order by Address")
                            Else
                                Find_List_All("Select  AID,CName,PhNo,Address From TblCProfile Where UPPER(Address) like UPPER('%" & txtFindBySelect.Text & "%')  order by Address")
                            End If
                        Case "မြို့အမည်"
                            If SrvCloud = "f" Then
                                Find_List_All("Select Top(100)  AID,CName,PhNo,Address From TblCProfile Where Town  like N'%" & txtFindBySelect.Text & "%' order by Town")
                            Else
                                Find_List_All("Select  AID,CName,PhNo,Address From TblCProfile Where UPPER(Town) like UPPER('%" & txtFindBySelect.Text & "%')  order by Town")
                            End If
                    End Select
                Case "Supplier"
                    Select Case cboSearchType.Text
                        Case "အမည်"
                            Find_List_Sup_All(txtFindBySelect.Text, "SName")
                        Case "ဖုန်းနံပါတ်"
                            Find_List_Sup_All(txtFindBySelect.Text, "PhNo")
                        Case "လိပ်စာ"
                            Find_List_Sup_All(txtFindBySelect.Text, "Address")
                        Case "မြို့အမည်"
                            Find_List_Sup_All(txtFindBySelect.Text, "Town")
                    End Select
                Case "Deli"
                    'ဒီနေရာက စရန်
                    Select Case cboSearchType.Text
                        Case "အမည်"
                            If SrvCloud = "f" Then
                                Find_List_All("Select Top(100)  AID,DName as CName,PhNo,Address From TblDProfile Where DName like N'%" & txtFindBySelect.Text & "%' order by DName")
                            Else
                                Find_List_All("Select  AID,DName as CName,PhNo,Address From TblDProfile Where UPPER(DName) like UPPER('%" & txtFindBySelect.Text & "%')  order by DName")
                            End If
                        Case "ဖုန်းနံပါတ်"
                            If SrvCloud = "f" Then
                                Find_List_All("Select Top(100)  AID,DName as CName,PhNo,Address From TblDProfile Where PhNo like N'%" & txtFindBySelect.Text & "%' order by PhNo")
                            Else
                                Find_List_All("Select  AID,DName as CName,PhNo,Address From TblDProfile Where UPPER(PhNo) like UPPER('%" & txtFindBySelect.Text & "%')  order by PhNo")
                            End If
                        Case "လိပ်စာ"
                            If SrvCloud = "f" Then
                                Find_List_All("Select Top(100)  AID,DName as CName,PhNo,Address From TblDProfile Where Address like N'%" & txtFindBySelect.Text & "%' order by Address")
                            Else
                                Find_List_All("Select  AID,DName as CName,PhNo,Address From TblDProfile Where UPPER(Address) like UPPER('%" & txtFindBySelect.Text & "%')  order by Address")
                            End If
                    End Select
                Case "Other"
                    Select Case cboSearchType.Text
                        Case "အမည်"
                            If SrvCloud = "f" Then
                                Find_List_All("Select Top(100)  AID,CName,PhNo,Address From TblOProfile Where CName like N'%" & txtFindBySelect.Text & "%' order by CName")
                            Else
                                Find_List_All("Select  AID, CName,PhNo,Address From TblOProfile Where UPPER(CName) like UPPER('%" & txtFindBySelect.Text & "%')  order by CName")
                            End If
                        Case "ဖုန်းနံပါတ်"
                            If SrvCloud = "f" Then
                                Find_List_All("Select Top(100)  AID,CName,PhNo,Address From TblOProfile Where PhNo like N'%" & txtFindBySelect.Text & "%' order by PhNo")
                            Else
                                Find_List_All("Select  AID,CName,PhNo,Address From TblOProfile Where UPPER(PhNo) like UPPER('%" & txtFindBySelect.Text & "%')  order by PhNo")
                            End If
                        Case "လိပ်စာ"
                            If SrvCloud = "f" Then
                                Find_List_All("Select Top(100)  AID,CName,PhNo,Address From TblOProfile Where Address like N'%" & txtFindBySelect.Text & "%' order by Address")
                            Else
                                Find_List_All("Select  AID,CName,PhNo,Address From TblOProfile Where UPPER(Address) like UPPER('%" & txtFindBySelect.Text & "%')  order by Address")
                            End If
                    End Select
            End Select
        Else
            pnlAllSC.Visible = False
        End If
    End Sub
    Private Sub AddComboTwn()
        cboSearchType.Items.Clear()
        cboSearchType.Items.Add("အမည်")
        cboSearchType.Items.Add("ဖုန်းနံပါတ်")
        cboSearchType.Items.Add("လိပ်စာ")
        cboSearchType.Items.Add("မြို့အမည်")
    End Sub
    Private Sub AddCombo()
        cboSearchType.Items.Clear()
        cboSearchType.Items.Add("အမည်")
        cboSearchType.Items.Add("ဖုန်းနံပါတ်")
        cboSearchType.Items.Add("လိပ်စာ")
    End Sub
    Private Sub Find_List_All(ByVal v1 As String)
        Try
            DataGridView1.Rows.Clear()
            Dim ds As New DataSet
            ds = New DataSet()
            If SrvCloud = "f" Then
                Dim da As SqlDataAdapter
                da = New SqlDataAdapter(v1, conn)
                da.Fill(ds, "A")
            Else
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter(v1, con_off)
                da.Fill(ds, "A")
            End If
            If ds.Tables("A").Rows().Count > 0 Then
                For j As Integer = 0 To ds.Tables("A").Rows().Count - 1
                    DataGridView1.Rows.Add()
                    With ds.Tables("A").Rows(j)
                        DataGridView1.Rows(j).Cells(0).Value = .Item("CName").ToString
                        DataGridView1.Rows(j).Cells(1).Value = .Item("PhNo").ToString
                        DataGridView1.Rows(j).Cells(2).Value = .Item("Address").ToString
                        DataGridView1.Rows(j).Cells(3).Value = .Item("AID")
                        DataGridView1.Rows(j).Height = 25
                    End With
                Next
            Else
                pnlAllSC.Visible = False
            End If
        Catch ex As Exception
            MsgBox("Error : " & ex.Message)
        End Try
    End Sub
    Private Sub Find_List_Sup_All(ByVal v1 As String, ByVal clm As String)
        Try
            DataGridView1.Rows.Clear()
            Dim ds As New DataSet
            ds = New DataSet()
            If SrvCloud = "f" Then
                Dim sq As String = "Select Top(100)  AID,SName,PhNo,Address From TblSProfile Where " & clm & " Like N'" & v1 & "%'"
                Dim da As SqlDataAdapter
                da = New SqlDataAdapter(sq, conn)
                da.Fill(ds, "A")
            Else
                Dim sq As String = "Select  AID,SName,PhNo,Address From TblSProfile Where " & clm & " Like '" & v1 & "%' LIMIT 100"
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter(sq, con_off)
                da.Fill(ds, "A")
            End If
            If ds.Tables("A").Rows().Count > 0 Then
                For i As Integer = 0 To ds.Tables("A").Rows().Count - 1
                    DataGridView1.Rows.Add()
                    DataGridView1.Rows(i).Cells(0).Value = ds.Tables("A").Rows(i).Item(clm) '"SName")
                    DataGridView1.Rows(i).Cells(1).Value = ds.Tables("A").Rows(i).Item("PhNo").ToString
                    DataGridView1.Rows(i).Cells(2).Value = ds.Tables("A").Rows(i).Item("Address").ToString
                    DataGridView1.Rows(i).Cells(3).Value = ds.Tables("A").Rows(i).Item("AID")
                    DataGridView1.Rows(i).Height = 25
                    'i += 1
                Next
            Else
                pnlAllSC.Visible = False
            End If
        Catch ex As Exception
            MsgBox("Error : " & ex.Message)
        End Try
    End Sub

    Private Sub cboRptType_DropDownClosed(sender As Object, e As EventArgs) Handles cboRptType.DropDownClosed
        Select Case cboRptType.Text
            Case "Customer"
                DGV_Cust.Visible = True
                Dgv_Sup.Visible = False
                DGV_Oth.Visible = False
                Dgv_ByOneSup.Visible = False
                AddComboTwn()
            Case "Supplier"
                AddComboTwn()
                Dgv_Sup.Visible = True
                DGV_Cust.Visible = False
                DGV_Oth.Visible = False
                Dgv_ByOneSup.Visible = False
            Case "Deli", "Other"
                AddCombo()
                DGV_Cust.Visible = True
                Dgv_Sup.Visible = False
                DGV_Oth.Visible = False
                Dgv_ByOneSup.Visible = False
        End Select
    End Sub
End Class
