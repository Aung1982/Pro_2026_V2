Imports System.Data.SQLite
Imports System.Threading
Imports Newtonsoft.Json.Linq

Public Class UCCreditAll
    Public Shared U As UCCreditAll
    Public Shared Dgv_Sup As DataGridView
    Public Shared Dgv_ByOne As DataGridView
    Public Shared DGV_Cust As DataGridView
    Public Shared DGV_Oth As DataGridView
    Public Shared Dgv_ByOneSup As DataGridView
    Public Shared DGV_DueDate As DataGridView
    Public Shared DGV_Point As DataGridView
    Dim isAllFilter As Boolean
    Dim pAID As Integer
    Public Sub New()
        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
            'Throw New Exception("UCRegisterItem must be created on STA thread")
            Exit Sub
        End If
        InitializeComponent()
        U = Me
    End Sub
    Public Sub LoadIni()
        isAllFilter = False
        pAID = 0

        DGV_DueDate.Visible = False
        Dgv_ByOneSup.Visible = False
        DGV_Oth.Visible = False
        DGV_Point.Visible = False
        DGV_Cust.Visible = False
        pnlAllSC.Visible = False
        Dgv_ByOne.Visible = False
        Dgv_Sup.Visible = True

        txtSDate.Visible = False
        PictureBox4.Visible = False
        txtEDate.Visible = False
        PictureBox3.Visible = False

        If Std_Currency <> "" Then
            Dgv_ByOneSup.Columns(7).HeaderText = "သင့်ငွေ (" & Std_Currency & ")"
            Dgv_ByOneSup.Columns(10).HeaderText = "ပေးငွေ (" & Std_Currency & ")"

            Dgv_Sup.Columns(6).HeaderText = "စာရင်းဖွင့် (" & Std_Currency & ")"
            Dgv_Sup.Columns(8).HeaderText = "ပေးရန်ကျန် (" & Std_Currency & ")"
            Dgv_Sup.Columns(10).HeaderText = "ရရန်ကျန် (" & Std_Currency & ")"
        End If
        AddTitle()

        If x_VrInPoint = True Then
            DGV_DueDate.Columns(5).DefaultCellStyle.Format = "N2"
            DGV_DueDate.Columns(6).DefaultCellStyle.Format = "N2"
            DGV_DueDate.Columns(7).DefaultCellStyle.Format = "N2"
            DGV_DueDate.Columns(8).DefaultCellStyle.Format = "N2"

            Dgv_Sup.Columns(5).DefaultCellStyle.Format = "N2"
            Dgv_Sup.Columns(6).DefaultCellStyle.Format = "N2"
            Dgv_Sup.Columns(7).DefaultCellStyle.Format = "N2"
            Dgv_Sup.Columns(8).DefaultCellStyle.Format = "N2"
            Dgv_Sup.Columns(9).DefaultCellStyle.Format = "N2"
            Dgv_Sup.Columns(10).DefaultCellStyle.Format = "N2"

            Dgv_ByOne.Columns(6).DefaultCellStyle.Format = "N2"
            Dgv_ByOne.Columns(7).DefaultCellStyle.Format = "N2"
            Dgv_ByOne.Columns(8).DefaultCellStyle.Format = "N2"

            DGV_Cust.Columns(5).DefaultCellStyle.Format = "N2"
            DGV_Cust.Columns(6).DefaultCellStyle.Format = "N2"
            DGV_Cust.Columns(7).DefaultCellStyle.Format = "N2"
            DGV_Cust.Columns(8).DefaultCellStyle.Format = "N2"
            DGV_Cust.Columns(9).DefaultCellStyle.Format = "N2"
            DGV_Cust.Columns(15).DefaultCellStyle.Format = "N2"

            DGV_Oth.Columns(5).DefaultCellStyle.Format = "N2"
            DGV_Oth.Columns(6).DefaultCellStyle.Format = "N2"

            Dgv_ByOneSup.Columns(6).DefaultCellStyle.Format = "N2"
            Dgv_ByOneSup.Columns(7).DefaultCellStyle.Format = "N2"
            Dgv_ByOneSup.Columns(8).DefaultCellStyle.Format = "N2"
            Dgv_ByOneSup.Columns(9).DefaultCellStyle.Format = "N2"
            Dgv_ByOneSup.Columns(10).DefaultCellStyle.Format = "N2"

            DGV_Point.Columns(3).DefaultCellStyle.Format = "N2"
            DGV_Point.Columns(4).DefaultCellStyle.Format = "N2"
        Else
            DGV_DueDate.Columns(5).DefaultCellStyle.Format = "N0"
            DGV_DueDate.Columns(6).DefaultCellStyle.Format = "N0"
            DGV_DueDate.Columns(7).DefaultCellStyle.Format = "N0"
            DGV_DueDate.Columns(8).DefaultCellStyle.Format = "N0"

            Dgv_Sup.Columns(5).DefaultCellStyle.Format = "N0"
            Dgv_Sup.Columns(6).DefaultCellStyle.Format = "N0"
            Dgv_Sup.Columns(7).DefaultCellStyle.Format = "N0"
            Dgv_Sup.Columns(8).DefaultCellStyle.Format = "N0"
                        Dgv_Sup.Columns(9).DefaultCellStyle.Format = "N0"
            Dgv_Sup.Columns(10).DefaultCellStyle.Format = "N0"

            Dgv_ByOne.Columns(6).DefaultCellStyle.Format = "N0"
            Dgv_ByOne.Columns(7).DefaultCellStyle.Format = "N0"
            Dgv_ByOne.Columns(8).DefaultCellStyle.Format = "N0"

            DGV_Cust.Columns(5).DefaultCellStyle.Format = "N0"
            DGV_Cust.Columns(6).DefaultCellStyle.Format = "N0"
            DGV_Cust.Columns(7).DefaultCellStyle.Format = "N0"
            DGV_Cust.Columns(8).DefaultCellStyle.Format = "N0"
            DGV_Cust.Columns(9).DefaultCellStyle.Format = "N0"
            DGV_Cust.Columns(15).DefaultCellStyle.Format = "N0"

            DGV_Oth.Columns(5).DefaultCellStyle.Format = "N0"
            DGV_Oth.Columns(6).DefaultCellStyle.Format = "N0"

            Dgv_ByOneSup.Columns(6).DefaultCellStyle.Format = "N0"
            Dgv_ByOneSup.Columns(7).DefaultCellStyle.Format = "N0"
            Dgv_ByOneSup.Columns(8).DefaultCellStyle.Format = "N0"
            Dgv_ByOneSup.Columns(9).DefaultCellStyle.Format = "N0"
            Dgv_ByOneSup.Columns(10).DefaultCellStyle.Format = "N0"

            DGV_Point.Columns(3).DefaultCellStyle.Format = "N0"
            DGV_Point.Columns(4).DefaultCellStyle.Format = "N0"
        End If

        pnlAllSC.Location = New Point(txtFindBySelect.Location.X, txtFindBySelect.Location.Y + 30)
    End Sub
    Private Sub AddTitle()
        cboRptType.Items.Clear()
        cboRptType.Items.Add("Customer")
        cboRptType.Items.Add("Supplier")
        If is_Delivery Then cboRptType.Items.Add("Delivery")
        cboRptType.Items.Add("Other")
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
        DesignDGV(DGVDueDate)
        DesignDGV(DGVPoint)

        DGVPoint.Location = New Point(1, 98)
        DGVPoint.Width = 1092
        DGVPoint.Height = 511

        DGVDueDate.Location = New Point(1, 98)
        DGVDueDate.Width = 1092
        DGVDueDate.Height = 511

        DgvByOneSup.Location = New Point(1, 98)
        DgvByOneSup.Width = 1092
        DgvByOneSup.Height = 511

        DGVOth.Location = New Point(1, 98)
        DGVOth.Width = 1092
        DGVOth.Height = 511

        DGVSup.Location = New Point(1, 98)
        DGVSup.Width = 1092
        DGVSup.Height = 511

        DgvByOne.Location = New Point(1, 98)
        DgvByOne.Width = 1092
        DgvByOne.Height = 511

        DGVCust.Location = New Point(1, 98)
        DGVCust.Width = 1092
        DGVCust.Height = 511

        DGV_DueDate = Me.DGVDueDate
        Dgv_Sup = Me.DGVSup
        Dgv_ByOne = Me.DgvByOne
        DGV_Cust = Me.DGVCust
        DGV_Oth = Me.DGVOth
        Dgv_ByOneSup = Me.DgvByOneSup
        DGV_Point = Me.DGVPoint
        'pnlAllSC.Location = New Point(txtFindBySelect.Location.X, txtFindBySelect.Location.Y + 30)
    End Sub
    Private Sub UIbyOneOrAll(ByVal v As Boolean)
        pnlAllSC.Visible = False
        txtSDate.Visible = v
        PictureBox4.Visible = v
        txtEDate.Visible = v
        PictureBox3.Visible = v
    End Sub
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Select Case cboAllorByOne.Text
            Case "အားလုံး"
                FindByAll()
            Case "တစ်ဦးချင်း"
                FindByOne()
            Case "By Due Date"
                FindByDueDate()
            Case "Point History"
                UIbyOneOrAll(False)
                FindByPoint()
        End Select

        'If cboAllorByOne.Text = "တစ်ဦးချင်း" Then
        'Else
        'End If
    End Sub
    Private Sub FindByPoint()
        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("pAID") = pAID
        Dim jsonToSend As String = jsonObject.ToString()
        Dim dt As DataTable
        Dim api As ApiResult = PostJsonToApi_DT("Cash/Find_Cust_Point_History", jsonToSend)
        If api.Success Then
            dt = api.Table
        Else
            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
            Exit Sub
        End If
        'AID Int IDENTITY(1, 1) Not NULL,
        'IDate Date,
        'Description NVARCHAR(200),
        'Amt_m FLOAT,
        'Amt_p FLOAT
        Try
            With DGV_Point
                .Visible = True
                DGV_Cust.Visible = False
                Dgv_Sup.Visible = False
                DGV_Oth.Visible = False
                Dgv_ByOneSup.Visible = False
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 5
                    .Columns(0).DataPropertyName = "AID"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "Description"
                    .Columns(3).DataPropertyName = "Amt_m"
                    .Columns(4).DataPropertyName = "Amt_p"
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                End If
            End With
            Rpt_Print_Label = cboRptType.Text & " တစ်ဦးချင်း Point History"
            Rpt_Print_Dgv = Dgv_Point

        Catch Ex As Exception
            MsgBox("Error: " & Ex.Message)
        End Try
    End Sub
    Private Sub FindByDueDate()
        Try
            Dim dt As DataTable
            dt = Api_DtTable("http://" & ApiUrl & "/api/Cash/FindByDueDate/" & DbName & "/" & RegKey & "/" & pAID)
            With DGV_DueDate
                .Visible = True
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 15
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "VNo"
                    .Columns(3).DataPropertyName = "CName"
                    .Columns(4).DataPropertyName = "Qty"
                    .Columns(5).DataPropertyName = "DisTotal"
                    .Columns(6).DataPropertyName = "Total"
                    .Columns(7).DataPropertyName = "paidAmt"
                    .Columns(8).DataPropertyName = "BlcAmt"
                    .Columns(9).DataPropertyName = "Store"
                    .Columns(10).DataPropertyName = "CID"
                    .Columns(11).DataPropertyName = "DName"
                    .Columns(12).DataPropertyName = "DliAID"
                    .Columns(13).DataPropertyName = "DMenAID"
                    .Columns(14).DataPropertyName = "pQty"

                    Dim R As DataRow = dt.NewRow
                    'Dim r1 As Double = dt.Compute("SUM(Qty)", "")
                    Dim r2 As Double = dt.Compute("SUM(Total)", "")
                    Dim r3 As Double = dt.Compute("SUM(DisTotal)", "")
                    Dim r30 As Double = dt.Compute("SUM(TaxTotal)", "")
                    Dim r4 As Double = dt.Compute("SUM(paidAmt)", "")
                    Dim r5 As Double = dt.Compute("SUM(BlcAmt)", "")
                    R("VNo") = "Total"
                    'R("Qty") = r1
                    R("Total") = r2
                    R("DisTotal") = r3
                    R("paidAmt") = r4
                    R("BlcAmt") = r5
                    dt.Rows.Add(R)

                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    .Columns(5).Visible = False
                    'lbl_YaAmt.Text = Tp(CStr(r2))
                    'lblTotal.Text = Tp(CStr(r2))
                End If
            End With
            Rpt_Print_Label = "Customer Sale Due Date (" & txtFindBySelect.Text & ")"
            Rpt_Print_Dgv = DGV_DueDate
            Me.Cursor = Cursors.Arrow
            'PnlSupCust.Visible = False
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub
    Private Sub FindByAll()
        Select Case cboRptType.Text
            Case "Customer", "Delivery", "Other"
                LoadDgvAllCust()
            Case "Supplier"
                LoadDgvAllSup()
        End Select
    End Sub
    Private Sub FindByOne()
        If pAID = 0 Then
            MsgBox("Find User First!")
            Exit Sub
        End If

        Find_CustDeli_ByOne()
    End Sub
    Private Sub Find_CustDeli_ByOne()
        'Dim dt As DataTable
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
        Dim stDate As String = txtSDate.Value.ToString("yyyy-MM-dd")
        Dim edDate As String = txtEDate.Value.ToString("yyyy-MM-dd")
        'dt = Api_DtTable("http://" & ApiUrl & "/api/Cash/Find_CustDeli_ByOne/" & DbName & "/" & pAID & "/" & stDate & "/" & edDate & "/" & RegKey & "/" & cboRptType.Text.Replace("/", "^"))

        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("pAID") = pAID
        jsonObject("cboRptType") = cboRptType.Text
        jsonObject("txtSDate") = stDate
        jsonObject("txtEDate") = edDate
        Dim jsonToSend As String = jsonObject.ToString()
        Dim dt As DataTable
        Dim api As ApiResult = PostJsonToApi_DT("Cash/Find_CustDeli_ByOne_2", jsonToSend)
        If api.Success Then
            dt = api.Table
        Else
            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
            Exit Sub
        End If

        Try
            Select Case cboRptType.Text
                Case "Customer", "Delivery"
                    With Dgv_ByOne
                        .Visible = True
                        DGV_Cust.Visible = False
                        Dgv_Sup.Visible = False
                        DGV_Oth.Visible = False
                        DGV_Point.Visible = False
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
                    Rpt_Print_Label = cboRptType.Text & " တစ်ဦးချင်း " & txtFindBySelect.Text
                    Rpt_Print_Dgv = Dgv_ByOne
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
                    Rpt_Print_Label = cboRptType.Text & " တစ်ဦးချင်း " & txtFindBySelect.Text
                    Rpt_Print_Dgv = DGV_Oth
                Case "Supplier"
                    With Dgv_ByOneSup
                        .Visible = True
                        DGV_Cust.Visible = False
                        Dgv_Sup.Visible = False
                        DGV_Oth.Visible = False
                        DGV_Point.Visible = False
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
                    Rpt_Print_Label = cboRptType.Text & " တစ်ဦးချင်း " & txtFindBySelect.Text
                    Rpt_Print_Dgv = Dgv_ByOneSup
            End Select

        Catch Ex As Exception
            MsgBox("Error: " & Ex.Message)
        End Try

    End Sub
    Private Sub cboAllorByOne_DropDownClosed(sender As Object, e As EventArgs) Handles cboAllorByOne.DropDownClosed
        '        cboAllorByOne.Items.Add("By Due Date")
        Select Case cboAllorByOne.Text
            Case "အားလုံး"
                UIbyOneOrAll(False)
                Dgv_ByOne.Visible = False
                DGV_DueDate.Visible = False
                If cboRptType.Text = "Supplier" Then
                    Dgv_Sup.Visible = True
                    DGV_Cust.Visible = False
                Else
                    DGV_Cust.Visible = True
                    Dgv_Sup.Visible = False
                End If
            Case "တစ်ဦးချင်း"
                UIbyOneOrAll(True)
                DGV_DueDate.Visible = False
                DGV_Cust.Visible = False
                Dgv_Sup.Visible = False
                DGV_Oth.Visible = False
                DGV_Point.Visible = False
                Dgv_ByOne.Visible = True
                Dgv_ByOneSup.Visible = True
            Case "By Due Date"
                UIbyOneOrAll(False)
                DGV_DueDate.Visible = True
                DGV_Cust.Visible = False
                Dgv_Sup.Visible = False
                DGV_Oth.Visible = False
                DGV_Point.Visible = False
                Dgv_ByOne.Visible = False
                Dgv_ByOneSup.Visible = False
            Case "Point History"
                UIbyOneOrAll(False)
                DGV_DueDate.Visible = False
                DGV_Cust.Visible = False
                Dgv_Sup.Visible = False
                DGV_Oth.Visible = False
                DGV_Point.Visible = True
                Dgv_ByOne.Visible = False
                Dgv_ByOneSup.Visible = False
        End Select
        'If cboAllorByOne.Text = "အားလုံး" Then
        'Else
        'End If
        cboSearchType.SelectedIndex = 0
        txtFindBySelect.Text = ""
    End Sub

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

    'Dim dt As DataTable
    'Dim da As SqlDataAdapter
    'Dim ds As New DataSet
    'da = New SqlDataAdapter(qy, conn)
    'da.Fill(ds, "E")
    'dt = Api_DtTable("http://" & ApiUrl & "/api/Cash/LoadDgvAllCust/" & DbName & "/" & isAllFilter & "/" & cboSearchType.Text.Replace("/", "^") & "/" &
    'SrType & "/" & cboRptType.Text.Replace("/", "^") & "/" & RegKey)
    Public Sub LoadDgvAllCust() 'ByVal v1 As String, ByVal str As String)
        Try
            Dim SrType As String = ""
            If txtFindBySelect.Text <> "" Then SrType = txtFindBySelect.Text
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("isAllFilter") = isAllFilter
            jsonObject("cboSearchType") = cboSearchType.Text
            jsonObject("txtFindBySelect") = SrType
            jsonObject("cboRptType") = cboRptType.Text
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Cash/LoadDgvAllCust_2", jsonToSend) 'U_Type
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            With DGV_Cust
                .Visible = True
                Dgv_ByOne.Visible = False
                Dgv_Sup.Visible = False
                DGV_Oth.Visible = False
                DGV_Point.Visible = False
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 16
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "SName"
                    .Columns(2).DataPropertyName = "PhNo"
                    .Columns(3).DataPropertyName = "Address"
                    .Columns(4).DataPropertyName = "TwnDivi"
                    .Columns(5).DataPropertyName = "limitAmt"
                    .Columns(6).DataPropertyName = "OAmt"
                    .Columns(7).DataPropertyName = "OAmt_Pay"
                    .Columns(8).DataPropertyName = "PreExpOpening"
                    .Columns(9).DataPropertyName = "PreRcveOpening"
                    .Columns(10).DataPropertyName = "Amt_Ya"
                    .Columns(11).DataPropertyName = "Amt_Pay"
                    .Columns(12).DataPropertyName = "AID"
                    .Columns(13).DataPropertyName = "Remark"
                    .Columns(14).DataPropertyName = "U_Type"
                    .Columns(15).DataPropertyName = "PointAmt"

                    Dim R As DataRow = dt.NewRow
                    Dim r0 As Double = dt.Compute("SUM(Amt_Ya)", "")
                    Dim r1 As Double = dt.Compute("SUM(OAmt)", "")
                    Dim r2 As Double = dt.Compute("SUM(OAmt_Pay)", "")
                    Dim r3 As Double = dt.Compute("SUM(Amt_Pay)", "")
                    Dim r4 As Double = dt.Compute("SUM(PreExpOpening)", "")
                    Dim r5 As Double = dt.Compute("SUM(PreRcveOpening)", "")

                    R("Address") = "Total"
                    R("Amt_Ya") = r0
                    R("OAmt") = r1
                    R("OAmt_Pay") = r2
                    R("Amt_Pay") = r3
                    R("PreExpOpening") = r4
                    R("PreRcveOpening") = r5
                    dt.Rows.Add(R)
                    .DataSource = dt ' ds.Tables("E")
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders

                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                    Select Case cboRptType.Text
                        Case "Customer"
                            .Columns(4).Visible = True
                            .Columns(5).Visible = True

                            .Columns(6).Visible = True
                            .Columns(7).Visible = True

                            .Columns(8).Visible = False
                            .Columns(9).Visible = False

                            .Columns(10).Visible = True
                            .Columns(11).Visible = True

                            .Columns(13).Visible = True

                            .Columns(14).Visible = False
                            .Columns(15).Visible = True
                        Case "Delivery"
                            .Columns(4).Visible = False
                            .Columns(5).Visible = False

                            .Columns(6).Visible = False
                            .Columns(7).Visible = False

                            .Columns(8).Visible = False
                            .Columns(9).Visible = False

                            .Columns(13).Visible = False
                            .Columns(14).Visible = False
                            .Columns(15).Visible = False
                        Case "Other"
                            .Columns(4).Visible = False
                            .Columns(5).Visible = False

                            .Columns(6).Visible = True
                            .Columns(7).Visible = True
                            .Columns(8).Visible = True
                            .Columns(9).Visible = True

                            .Columns(10).Visible = True
                            .Columns(11).Visible = True

                            .Columns(13).Visible = False
                            .Columns(14).Visible = True
                            .Columns(15).Visible = False
                    End Select
                    'If DoSle_Std = "CustomerAll" Then
                    '    lblYaAmtKs.Text = Tp(CStr(r0))
                    'Else
                    '    lblPayAmtKs.Text = Tp(CStr(r0))
                    '    lblPayAmtC.Text = Tp(CStr(r2))
                    'End If
                End If
            End With
            Rpt_Print_Label = cboRptType.Text & " အားလုံး"
            Rpt_Print_Dgv = DGV_Cust
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub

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
    Public Sub LoadDgvAllSup()
        Try
            Dim FindBySelect As String = ""
            If txtFindBySelect.Text <> "" Then FindBySelect = txtFindBySelect.Text
            'Dim dt As DataTable
            'dt = Api_DtTable("http://" & ApiUrl & "/api/Cash/LoadDgvAllSup/" & DbName & "/" & isAllFilter &
            '                 "/" & cboSearchType.Text.Replace("/", "^") & "/" & FindBySelect & "/" & RegKey)

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("isAllFilter") = isAllFilter
            jsonObject("cboSearchType") = cboSearchType.Text
            jsonObject("txtFindBySelect") = FindBySelect

            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Cash/LoadDgvAllSup_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            With Dgv_Sup
                .Visible = True
                Dgv_ByOne.Visible = False
                DGV_Cust.Visible = False
                DGV_Oth.Visible = False
                DGV_Point.Visible = False
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 13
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
                        .Columns(10).Visible = True
                        .Columns(8).Visible = True
                        .Columns(6).Visible = True
                    Else
                        .Columns(10).Visible = False
                        .Columns(8).Visible = False
                        .Columns(6).Visible = False
                    End If
                    .Columns(9).DataPropertyName = "YaYanAmt"
                    .Columns(10).DataPropertyName = "YaYanAmt_f"

                    .Columns(11).DataPropertyName = "AID"
                    .Columns(12).DataPropertyName = "Remark"
                    Dim R As DataRow = dt.NewRow
                    Dim r0 As Double = dt.Compute("SUM(Amt)", "")
                    Dim r2 As Double = dt.Compute("SUM(FrAmt)", "")
                    Dim p1 As Double = dt.Compute("SUM(OAmt)", "")
                    Dim p2 As Double = dt.Compute("SUM(FAmt)", "")
                    Dim y1 As Double = dt.Compute("SUM(YaYanAmt)", "")
                    Dim y2 As Double = dt.Compute("SUM(YaYanAmt_f)", "")

                    R("Address") = "Total"
                    R("Amt") = r0
                    R("FrAmt") = r2
                    R("OAmt") = p1
                    R("FAmt") = p2
                    R("YaYanAmt") = y1
                    R("YaYanAmt_f") = y2
                    dt.Rows.Add(R)
                    .DataSource = dt ' ds.Tables("E")
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders

                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                End If
            End With
            Rpt_Print_Label = cboRptType.Text & " အားလုံး"
            Rpt_Print_Dgv = Dgv_Sup
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    Private Sub DataGridView1_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellDoubleClick
        Try
            isAllFilter = True
            txtFindBySelect.Text = DataGridView1.CurrentRow.Cells(0).Value
            txtFindBySelect.Focus()
            pAID = DataGridView1.CurrentRow.Cells(3).Value

        Catch ex As Exception
        End Try
        pnlAllSC.Visible = False
    End Sub
    Private Sub DataGridView1_KeyDown(sender As Object, e As KeyEventArgs) Handles DataGridView1.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Try
                    isAllFilter = True
                    txtFindBySelect.Text = DataGridView1.CurrentRow.Cells(0).Value
                    txtFindBySelect.Focus()
                    pAID = DataGridView1.CurrentRow.Cells(3).Value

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
        If isAllFilter Then
            isAllFilter = False
            Exit Sub
        End If
        pAID = 0
        If txtFindBySelect.Text <> "" Then
            pnlAllSC.Visible = True
            Select Case cboRptType.Text
                Case "Customer"
                    Select Case cboSearchType.Text
                        Case "အမည်"
                            Find_List_All("Select  AID,CName,PhNo,Address From TblCProfile Where UPPER(CName) like UPPER('%" & txtFindBySelect.Text & "%')  order by CName")
                        Case "ဖုန်းနံပါတ်"
                            Find_List_All("Select  AID,CName,PhNo,Address From TblCProfile Where UPPER(PhNo) like UPPER('%" & txtFindBySelect.Text & "%')  order by PhNo")
                        Case "လိပ်စာ"
                            Find_List_All("Select  AID,CName,PhNo,Address From TblCProfile Where UPPER(Address) like UPPER('%" & txtFindBySelect.Text & "%')  order by Address")
                        Case "မြို့အမည်"
                            Find_List_All("Select  AID,CName,PhNo,Address From TblCProfile Where UPPER(Town) like UPPER('%" & txtFindBySelect.Text & "%')  order by Town")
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
                Case "Delivery"
                    'ဒီနေရာက စရန်
                    Select Case cboSearchType.Text
                        Case "အမည်"
                            Find_List_All("Select  AID,DName as CName,PhNo,Address From TblDProfile Where UPPER(DName) like UPPER('%" & txtFindBySelect.Text & "%')  order by DName")
                        Case "ဖုန်းနံပါတ်"
                            Find_List_All("Select  AID,DName as CName,PhNo,Address From TblDProfile Where UPPER(PhNo) like UPPER('%" & txtFindBySelect.Text & "%')  order by PhNo")
                        Case "လိပ်စာ"
                            Find_List_All("Select  AID,DName as CName,PhNo,Address From TblDProfile Where UPPER(Address) like UPPER('%" & txtFindBySelect.Text & "%')  order by Address")
                    End Select
                Case "Other"
                    Select Case cboSearchType.Text
                        Case "အမည်"
                            Find_List_All("Select  AID, CName,PhNo,Address From TblOProfile Where UPPER(CName) like UPPER('%" & txtFindBySelect.Text & "%')  order by CName")
                        Case "ဖုန်းနံပါတ်"
                            Find_List_All("Select  AID,CName,PhNo,Address From TblOProfile Where UPPER(PhNo) like UPPER('%" & txtFindBySelect.Text & "%')  order by PhNo")
                        Case "လိပ်စာ"
                            Find_List_All("Select  AID,CName,PhNo,Address From TblOProfile Where UPPER(Address) like UPPER('%" & txtFindBySelect.Text & "%')  order by Address")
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
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter(v1, con_off)
            da.Fill(ds, "A")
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
            Dim sq As String = "Select  AID,SName,PhNo,Address From TblSProfile Where " & clm & " Like '" & v1 & "%' LIMIT 100"
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter(sq, con_off)
            da.Fill(ds, "A")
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
    Private Sub AddDueDate()
        cboAllorByOne.Items.Clear()
        cboAllorByOne.Items.Add("တစ်ဦးချင်း")
        cboAllorByOne.Items.Add("အားလုံး")
        cboAllorByOne.Items.Add("By Due Date")
        cboAllorByOne.Items.Add("Point History")
    End Sub
    Private Sub Normal()
        cboAllorByOne.Items.Clear()
        cboAllorByOne.Items.Add("တစ်ဦးချင်း")
        cboAllorByOne.Items.Add("အားလုံး")
        'cboAllorByOne.Items.Add("Point History")
    End Sub
    Private Sub cboRptType_DropDownClosed(sender As Object, e As EventArgs) Handles cboRptType.DropDownClosed
        Select Case cboRptType.Text
            Case "Customer"
                DGV_Cust.Visible = True
                Dgv_Sup.Visible = False
                DGV_Oth.Visible = False
                DGV_Point.Visible = False
                Dgv_ByOneSup.Visible = False
                AddComboTwn()
                AddDueDate()
            Case "Supplier"
                AddComboTwn()
                Dgv_Sup.Visible = True
                DGV_Cust.Visible = False
                DGV_Oth.Visible = False
                DGV_Point.Visible = False
                Dgv_ByOneSup.Visible = False
                Normal()
            Case "Delivery", "Other"
                AddCombo()
                DGV_Cust.Visible = True
                Dgv_Sup.Visible = False
                DGV_Oth.Visible = False
                DGV_Point.Visible = False
                Dgv_ByOneSup.Visible = False
                Normal()
        End Select
    End Sub
End Class
