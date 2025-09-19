
Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports System.Management
Imports Newtonsoft.Json.Linq

Public Class UCStockBalance
    Public Shared U As UCStockBalance
    Private _toolTip As New ToolTip()
    Public Shared Dgv_1 As DataGridView
    Public Shared Dgv_StkAdj As DataGridView
    Public Shared Action As String
    Dim DgvEdit As Boolean
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Private Sub ToolTpLoad()
        Dim Info1 As String = "ENTER (Search). အရေအတွက်ညှိရန်အတွက် ပြင်သည့် အရေအတွက် တွင် Enter နိပ်ရမည်။"
        _toolTip.Active = True
        _toolTip.AutoPopDelay = 5000
        _toolTip.IsBalloon = True
        _toolTip.InitialDelay = 100
        _toolTip.ToolTipIcon = ToolTipIcon.Info
        _toolTip.SetToolTip(CboSerch, Info1)

    End Sub
    Public Sub LoadIni()

        CtrlAdd()
        'IniClr()
        ToolTpLoad()
        cboType.SelectedIndex = 0
        If pr_Edit = 1 Then
            CboSerch.DataSource = Nothing
            cboDoType.SelectedIndex = 0

            cboStore.Visible = False
            cboStore.SelectedIndex = 0
            'cboStore.Enabled = True
            PnlAdj.Visible = False
            pNlDate.Visible = True
            'CboSerch.Enabled = True
            'New
            Action = "other"
            btnDoStkAdj.Visible = False
            Dgv_1.Visible = True
            Dgv_StkAdj.Visible = False
        Else
            'cboStore.Enabled = False
            PnlAdj.Visible = True
            pNlDate.Visible = False
            'CboSerch.Enabled = False
        End If

        BcodeSet()
        DgvEdit = False
        If x_VrInPoint = True Then
            Dgv_1.Columns(4).DefaultCellStyle.Format = "N2"
            Dgv_1.Columns(5).DefaultCellStyle.Format = "N2"
            Dgv_1.Columns(6).DefaultCellStyle.Format = "N2"
            Dgv_1.Columns(7).DefaultCellStyle.Format = "N2"
            Dgv_1.Columns(8).DefaultCellStyle.Format = "N2"
            Dgv_1.Columns(9).DefaultCellStyle.Format = "N2"
            Dgv_1.Columns(10).DefaultCellStyle.Format = "N2"
            Dgv_1.Columns(11).DefaultCellStyle.Format = "N2"
            Dgv_1.Columns(12).DefaultCellStyle.Format = "N2"
            Dgv_1.Columns(13).DefaultCellStyle.Format = "N2"
        Else
            Dgv_1.Columns(4).DefaultCellStyle.Format = "N0"
            Dgv_1.Columns(5).DefaultCellStyle.Format = "N0"
            Dgv_1.Columns(6).DefaultCellStyle.Format = "N0"
            Dgv_1.Columns(7).DefaultCellStyle.Format = "N0"
            Dgv_1.Columns(8).DefaultCellStyle.Format = "N0"
            Dgv_1.Columns(9).DefaultCellStyle.Format = "N0"
            Dgv_1.Columns(10).DefaultCellStyle.Format = "N0"
            Dgv_1.Columns(11).DefaultCellStyle.Format = "N0"
            Dgv_1.Columns(12).DefaultCellStyle.Format = "N0"
            Dgv_1.Columns(13).DefaultCellStyle.Format = "N0"
        End If
    End Sub

    Private Sub UCRtnEdit_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim ds As New DataSet
        ds = New DataSet()
        If SrvCloud = "f" Then
            Dim da As SqlDataAdapter
            da = New SqlDataAdapter("Select Store From TblStore", conn)
            da.Fill(ds, "A")
        Else
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select Store From TblStore", con_off)
            da.Fill(ds, "A")
        End If
        'Dim R As DataRow = ds.Tables("A").NewRow
        'R("Store") = ""
        'ds.Tables("A").Rows.InsertAt(R, 0)

        DataGridView1.Location = New Point(1, 134)
        DataGridView1.Width = 1091
        DataGridView1.Height = 478

        DataGridView2.Location = New Point(1, 134)
        DataGridView2.Width = 1091
        DataGridView2.Height = 478

        cboStore.DataSource = ds.Tables("A")
        cboStore.DisplayMember = "Store"
        cboStore.SelectedIndex = 0

        cboBlcStore.DataSource = ds.Tables("A")
        cboBlcStore.DisplayMember = "Store"
        cboBlcStore.SelectedIndex = 0

        DesignDGV(DataGridView1)
        DesignDGV(DataGridView2)
    End Sub
    Private Sub DesignDGV(ByVal dgv As DataGridView)
        With dgv
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft11
            .ColumnHeadersDefaultCellStyle.Font = Ft11

            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(153, 153, 153)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(153, 153, 153)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(153, 153, 153)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White

            .AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke

            .DefaultCellStyle.BackColor = Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub
    '  Public Sub StockBalance(ByVal v1 As String)
    '      Dim i_ As Integer = GetString_to_ID("Select Top(1) AID From TblStockOpn Where rKey = '" & RegKey & "' and IDate = '" &
    '                                              txtEDate.Text & "' and Store = N'" & cboBlcStore.Text & "'")
    '      Dim Clo As String = "(Select Top(1) Qty From TblStockOpn as j Where j.IDate = '" & txtEDate.Text &
    '              "' and j.rKey = S.rKey and j.Barcode = S.Barcode and j.Store = S.Store) as Closing,"
    '      If i_ = 0 Then
    '          Clo = "Qty as Closing,"
    '      End If

    '      '"ISNULL((SELECT TOP(1) cQty  FROM TblConversionCreate AS j  WHERE j.IDate Between '" & txtSDate.Text & "' AND '" & txtEDate.Text & "' AND j.rKey = S.rKey  AND j.CBarcode = S.Barcode AND j.Store = S.Store),0) AS Conv," &
    '      Dim q As String = "SELECT   ISNULL((SELECT TOP(1) Qty    FROM TblStockOpn AS j    WHERE j.IDate <= '" & txtSDate.Text & "'  AND j.rKey = S.rKey AND j.Barcode = S.Barcode   AND j.Store = S.Store),0) AS Opening," &
    '"ISNULL((SELECT SUM(Qty)  FROM TblPurchase AS j  WHERE j.IDate Between '" & txtSDate.Text & "' AND '" & txtEDate.Text & "' AND j.rKey = S.rKey  AND j.Barcode = S.Barcode AND j.Store = S.Store),0) AS Pur," &
    '"ISNULL((SELECT SUM(cQty)  FROM TblConversionCreate AS j  WHERE j.IDate Between '" & txtSDate.Text & "' AND '" & txtEDate.Text & "' AND j.rKey = S.rKey  AND j.CBarcode = S.Barcode AND j.Store = S.Store),0) AS ConvIn," &
    '"ISNULL((SELECT SUM(Qty)  FROM TblStockTranfer AS j  WHERE j.IDate Between '" & txtSDate.Text & "' AND '" & txtEDate.Text & "' AND j.rKey = S.rKey  AND j.Barcode = S.Barcode AND j.ToStore = S.Store),0) AS TranIn," &
    '    "ISNULL((SELECT SUM(Qty) FROM TblSale As j WHERE j.IDate Between '" & txtSDate.Text & "' AND '" & txtEDate.Text & "' AND j.rKey = S.rKey AND j.Barcode = S.Barcode AND j.Store = S.Store),0) AS Sale," &
    '     "ISNULL((SELECT SUM(Qty) FROM TblStockTranfer As j WHERE j.IDate Between '" & txtSDate.Text & "' AND '" & txtEDate.Text & "' AND j.rKey = S.rKey AND j.Barcode = S.Barcode AND j.FrmStore = S.Store),0) AS TranOut," &
    '       "ISNULL((SELECT SUM(Qty)  FROM TblConversionCreate AS j  WHERE j.IDate Between '" & txtSDate.Text & "' AND '" & txtEDate.Text & "' AND j.rKey = S.rKey  AND j.CBarcode = S.Barcode AND j.Store = S.Store),0) AS ConvOut," &
    '      "ISNULL((SELECT SUM(pQty) FROM TblUsgDmg As j WHERE j.IDate Between '" & txtSDate.Text & "' AND '" & txtEDate.Text & "' AND j.rKey = S.rKey AND j.Barcode = S.Barcode AND j.Store = S.Store AND U_Std ='1'),0) AS Dmg," &
    '        "ISNULL((SELECT SUM(pQty) FROM TblUsgDmg As j WHERE j.IDate Between '" & txtSDate.Text & "' AND '" & txtEDate.Text & "' AND j.rKey = S.rKey AND j.Barcode = S.Barcode AND j.Store = S.Store AND U_Std ='2'),0) AS Usg," & Clo &
    '     "ROW_NUMBER() OVER (ORDER BY S.Barcode ASC) AS [Row],StockName,Store,Barcode,UName FROM TblStock AS S " & v1 & ";" 'WHERE rKey = ''  AND Catg = N'ဂွ'  AND Store = N'Main Store'"

    '      '************ လက်ဆောင်ခြင်း ကျန်


    '      '(SELECT ROUND(SUM(pQty), 5) AS A  FROM TblUsgDmg AS S
    '      'WHERE(Barcode = C.Barcode) And (Store = C.Store) And (rKey = C.rKey)) +
    '      '(SELECT ROUND(SUM(Qty), 5) AS A  FROM TblStockTranfer AS S
    '      'WHERE(Barcode = C.Barcode) And (ToStore = C.Store) And (rKey = C.rKey)) -

    '      '(SELECT ROUND(SUM(cQty), 5) AS A  FROM TblConversionCreate AS S
    '      'WHERE(CBarcode = C.Barcode) And (CStore = C.Store) And (rKey = C.rKey)) +
    '      Try
    '          Dim da As SqlDataAdapter
    '          Dim ds As New DataSet
    '          'Dim Opn As String = "(Select Top(1) Qty From TblStockOpn as j Where j.IDate =< '" & txtSDate.Text &
    '          '    "' and j.rKey = S.rKey and j.Barcode = S.Barcode and j.Store = S.Store) as Opening,"
    '          'Dim Pur As String = "(Select Top(1) Qty From TblPurchase as j Where j.IDate Between '" & txtSDate.Text & "' and '" & txtEDate.Text &
    '          '    "' and j.rKey = S.rKey and j.Barcode = S.Barcode and j.Store = S.Store) as Pur,"
    '          'Dim Sale As String = "(Select Top(1) Qty From TblSale as j Where j.IDate Between '" & txtSDate.Text & "' and '" & txtEDate.Text &
    '          '    "' and j.rKey = S.rKey and j.Barcode = S.Barcode and j.Store = S.Store) as Sale,"
    '          'Dim Sq_ As String = "Select " & Opn & Pur & Sale & Clo & "ROW_NUMBER() OVER(ORDER BY S.Barcode ASC) AS Row,StockName,Store,Barcode,UName from TblStock As S " & v1
    '          da = New SqlDataAdapter(q, conn)
    '          da.Fill(ds, "E")
    '          With Dgv_1
    '              .DataSource = Nothing
    '              If ds.Tables("E").Rows().Count > 0 Then
    '                  .AutoGenerateColumns = False
    '                  .ColumnCount = 15
    '                  .Columns(0).DataPropertyName = "Row"
    '                  .Columns(1).DataPropertyName = "Barcode"
    '                  .Columns(2).DataPropertyName = "StockName"
    '                  .Columns(3).DataPropertyName = "Store"
    '                  .Columns(4).DataPropertyName = "Opening"
    '                  .Columns(5).DataPropertyName = "Pur"
    '                  .Columns(6).DataPropertyName = "ConvIn"
    '                  .Columns(7).DataPropertyName = "TranIn"

    '                  .Columns(8).DataPropertyName = "Sale"
    '                  .Columns(9).DataPropertyName = "TranOut" ' TrnOut
    '                  .Columns(10).DataPropertyName = "Dmg" ' Damage
    '                  .Columns(11).DataPropertyName = "Usg" 'Usage
    '                  .Columns(12).DataPropertyName = "ConvOut" 'Conv
    '                  .Columns(13).DataPropertyName = "Closing"
    '                  .Columns(14).DataPropertyName = "UName"

    '                  'Dim R As DataRow = ds.Tables("E").NewRow
    '                  'Dim r1 As Double = ds.Tables("E").Compute("SUM(Opening)", "")
    '                  'Dim r2 As Double = ds.Tables("E").Compute("SUM(SPrice1)", "")
    '                  'Dim r3 As Double = ds.Tables("E").Compute("SUM(SPrice2)", "")
    '                  'Dim r4 As Double = ds.Tables("E").Compute("SUM(SPrice3)", "")
    '                  'Dim r5 As Double = ds.Tables("E").Compute("SUM(SPrice4)", "")

    '                  'R("Store") = "Total"
    '                  'R("Qt") = r1
    '                  'R("SPrice1") = r2
    '                  'R("SPrice2") = r3
    '                  'R("SPrice3") = r4
    '                  'R("SPrice4") = r5

    '                  'Dim r12 As Double = ds.Tables("E").Compute("SUM(FSPrice1)", "")
    '                  'Dim r13 As Double = ds.Tables("E").Compute("SUM(FSPrice2)", "")
    '                  'Dim r14 As Double = ds.Tables("E").Compute("SUM(FSPrice3)", "")
    '                  'Dim r15 As Double = ds.Tables("E").Compute("SUM(FSPrice4)", "")
    '                  'R("FSPrice1") = r12
    '                  'R("FSPrice2") = r13
    '                  'R("FSPrice3") = r14
    '                  'R("FSPrice4") = r15
    '                  '' End If

    '                  'Dim ar12 As Double = ds.Tables("E").Compute("SUM(PkSale1)", "")
    '                  'Dim ar13 As Double = ds.Tables("E").Compute("SUM(PkSale2)", "")
    '                  'Dim ar14 As Double = ds.Tables("E").Compute("SUM(PkSale3)", "")
    '                  'Dim ar15 As Double = ds.Tables("E").Compute("SUM(PkSale4)", "")
    '                  'R("PkSale1") = ar12
    '                  'R("PkSale2") = ar13
    '                  'R("PkSale3") = ar14
    '                  'R("PkSale4") = ar15

    '                  'Dim br12 As Double = ds.Tables("E").Compute("SUM(FPkSale1)", "")
    '                  'Dim br13 As Double = ds.Tables("E").Compute("SUM(FPkSale2)", "")
    '                  'Dim br14 As Double = ds.Tables("E").Compute("SUM(FPkSale3)", "")
    '                  'Dim br15 As Double = ds.Tables("E").Compute("SUM(FPkSale4)", "")
    '                  'R("FPkSale1") = br12
    '                  'R("FPkSale2") = br13
    '                  'R("FPkSale3") = br14
    '                  'R("FPkSale4") = br15

    '                  'ds.Tables("E").Rows.Add(R)
    '                  .DataSource = ds.Tables("E")

    '                  .DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '                  .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
    '                  If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
    '              End If
    '          End With
    '          'MsgBox(Sq_)
    '      Catch ex As Exception
    '          Me.Cursor = Cursors.Arrow
    '          MsgBox("Error: " & ex.Message)
    '      End Try
    '  End Sub
    Public Sub StockBalance()

        Dim dts As String = txtSDate.Text.Replace("/", "^")
        Dim dte As String = txtEDate.Text.Replace("/", "^")
        Dim strBlcType As String = cboBlcType.Text
        Dim strBlcSerch As String = CboBlcSerch.Text
        Dim strBlcStore As String = cboBlcStore.Text
        strBlcType = If(String.IsNullOrWhiteSpace(strBlcType), "NULL", strBlcType)
        strBlcSerch = If(String.IsNullOrWhiteSpace(strBlcSerch), "NULL", strBlcSerch)
        strBlcStore = If(String.IsNullOrWhiteSpace(strBlcStore), "NULL", strBlcStore)
        Dim dt As DataTable
        dt = Api_DtTable("http://150.95.89.109:8090/api/Stock/StockBalance/" & RegKey & "/" & LoginStore & "/" & strBlcType & "/" & dts & "/" & dte & "/" & strBlcSerch & "/" & strBlcStore)


        Try

            With Dgv_1
                .DataSource = Nothing

                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 15
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "Barcode"
                    .Columns(2).DataPropertyName = "StockName"
                    .Columns(3).DataPropertyName = "Store"
                    .Columns(4).DataPropertyName = "Opening"
                    .Columns(5).DataPropertyName = "Pur"
                    .Columns(6).DataPropertyName = "ConvIn"
                    .Columns(7).DataPropertyName = "TranIn"

                    .Columns(8).DataPropertyName = "Sale"
                    .Columns(9).DataPropertyName = "TranOut" ' TrnOut
                    .Columns(10).DataPropertyName = "Dmg" ' Damage
                    .Columns(11).DataPropertyName = "Usg" 'Usage
                    .Columns(12).DataPropertyName = "ConvOut" 'Conv
                    .Columns(13).DataPropertyName = "Closing"
                    .Columns(14).DataPropertyName = "UName"

                    'Dim R As DataRow = ds.Tables("E").NewRow
                    'Dim r1 As Double = ds.Tables("E").Compute("SUM(Opening)", "")
                    'Dim r2 As Double = ds.Tables("E").Compute("SUM(SPrice1)", "")
                    'Dim r3 As Double = ds.Tables("E").Compute("SUM(SPrice2)", "")
                    'Dim r4 As Double = ds.Tables("E").Compute("SUM(SPrice3)", "")
                    'Dim r5 As Double = ds.Tables("E").Compute("SUM(SPrice4)", "")

                    'R("Store") = "Total"
                    'R("Qt") = r1
                    'R("SPrice1") = r2
                    'R("SPrice2") = r3
                    'R("SPrice3") = r4
                    'R("SPrice4") = r5

                    'Dim r12 As Double = ds.Tables("E").Compute("SUM(FSPrice1)", "")
                    'Dim r13 As Double = ds.Tables("E").Compute("SUM(FSPrice2)", "")
                    'Dim r14 As Double = ds.Tables("E").Compute("SUM(FSPrice3)", "")
                    'Dim r15 As Double = ds.Tables("E").Compute("SUM(FSPrice4)", "")
                    'R("FSPrice1") = r12
                    'R("FSPrice2") = r13
                    'R("FSPrice3") = r14
                    'R("FSPrice4") = r15
                    '' End If

                    'Dim ar12 As Double = ds.Tables("E").Compute("SUM(PkSale1)", "")
                    'Dim ar13 As Double = ds.Tables("E").Compute("SUM(PkSale2)", "")
                    'Dim ar14 As Double = ds.Tables("E").Compute("SUM(PkSale3)", "")
                    'Dim ar15 As Double = ds.Tables("E").Compute("SUM(PkSale4)", "")
                    'R("PkSale1") = ar12
                    'R("PkSale2") = ar13
                    'R("PkSale3") = ar14
                    'R("PkSale4") = ar15

                    'Dim br12 As Double = ds.Tables("E").Compute("SUM(FPkSale1)", "")
                    'Dim br13 As Double = ds.Tables("E").Compute("SUM(FPkSale2)", "")
                    'Dim br14 As Double = ds.Tables("E").Compute("SUM(FPkSale3)", "")
                    'Dim br15 As Double = ds.Tables("E").Compute("SUM(FPkSale4)", "")
                    'R("FPkSale1") = br12
                    'R("FPkSale2") = br13
                    'R("FPkSale3") = br14
                    'R("FPkSale4") = br15

                    'ds.Tables("E").Rows.Add(R)
                    .DataSource = dt
                    '.DataSource = ds.Tables("E")

                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                End If
            End With
            'MsgBox(Sq_)
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    Private Sub CboSerch_KeyDown(sender As Object, e As KeyEventArgs) Handles CboSerch.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                If CboSerch.Text <> "" Then 'And cboDoType.Text = "Barcode" Then
                    Dim Sq As String = " Where rKey = '" & RegKey & "'"
                    Dim Sc_ As String = " and Store = N'" & LoginStore & "'"

                    Select Case cboDoType.Text
                        Case "Barcode"
                            Sq = Sq & " and Barcode = N'" & CboSerch.Text & "'" & Sc_
                        Case "အမျိုးအစား"
                            Sq = Sq & " and Catg = N'" & CboSerch.Text & "'" & Sc_
                        Case "နေရာ"
                            Sq = Sq & " and  Store = N'" & CboSerch.Text & "'"
                        Case "အမည်"
                            Sq = Sq & " and  StockName = N'" & CboSerch.Text & "'" & Sc_
                    End Select
                    Me.Cursor = Cursors.WaitCursor

                    'If Action = "other" Then
                    '    ReportSellByDate(Sq)
                    'Else
                    'SearchStkAdj(Sq)
                    SearchStkAdj()
                    'End If
                    Me.Cursor = Cursors.Arrow
                End If

        End Select

    End Sub
    Private Sub BcodeSet()
        Dim qy As String = ""
        Dim qyLite As String = ""
        'If LoginAdmin = True And cboStore.Text <> "" Then
        '    qy = " Where Store = N'" & cboStore.Text & "'"
        '    qyLite = " Where Store = '" & cboStore.Text & "'"
        'Else
        qy = " Where Store = N'" & LoginStore & "'"
        qyLite = " Where Store = '" & LoginStore & "'"
        'End If
        Dim ds As New DataSet
        ds = New DataSet()
        If SrvCloud = "f" Then
            Dim da As SqlDataAdapter
            da = New SqlDataAdapter("Select Barcode From TblStock " & qy & " Group By Barcode", conn)
            da.Fill(ds, "A")
        Else
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select Barcode From TblStock " & qyLite & "  Group By Barcode", con_off)
            da.Fill(ds, "A")
        End If

        Dim R As DataRow = ds.Tables("A").NewRow
        R("Barcode") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        CboSerch.DataSource = ds.Tables("A")
        CboSerch.DisplayMember = "Barcode"

        CboBlcSerch.DataSource = ds.Tables("A")
        CboBlcSerch.DisplayMember = "Barcode"
    End Sub
    Private Sub cboDoType_TextChanged(sender As Object, e As EventArgs) Handles cboDoType.TextChanged
        Select Case cboDoType.Text
            Case "Barcode"
                BcodeSet()
            Case "အမျိုးအစား"
                Dim ds As New DataSet
                ds = New DataSet()
                If SrvCloud = "f" Then
                    Dim da As SqlDataAdapter
                    da = New SqlDataAdapter("Select DISTINCT Catg From TblStock Where Catg <>'' and Catg IS NOT NULL", conn)
                    da.Fill(ds, "A")
                Else
                    Dim da As SQLiteDataAdapter
                    da = New SQLiteDataAdapter("Select Catg From TblCatg", con_off)
                    da.Fill(ds, "A")
                End If

                Dim R As DataRow = ds.Tables("A").NewRow
                R("Catg") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                CboSerch.DataSource = ds.Tables("A")
                CboSerch.DisplayMember = "Catg"

                CboBlcSerch.DataSource = ds.Tables("A")
                CboBlcSerch.DisplayMember = "Catg"
            Case "နေရာ"
                Dim ds As New DataSet
                ds = New DataSet()
                If SrvCloud = "f" Then
                    Dim da As SqlDataAdapter
                    da = New SqlDataAdapter("Select Store From TblStore", conn)
                    da.Fill(ds, "A")
                Else
                    Dim da As SQLiteDataAdapter
                    da = New SQLiteDataAdapter("Select Store From TblStore", con_off)
                    da.Fill(ds, "A")
                End If

                Dim R As DataRow = ds.Tables("A").NewRow
                R("Store") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)

                CboSerch.DataSource = ds.Tables("A")
                CboSerch.DisplayMember = "Store"

            Case "အမည်"
                Dim qy As String = ""
                Dim qyLite As String = ""
                'If LoginAdmin = True And cboStore.Text <> "" Then
                '    qy = " Where Store = N'" & cboStore.Text & "'"
                '    qyLite = " Where Store = '" & cboStore.Text & "'"
                'Else
                qy = " Where Store = N'" & LoginStore & "'"
                qyLite = " Where Store = '" & LoginStore & "'"
                'End If

                Dim ds As New DataSet
                ds = New DataSet()
                If SrvCloud = "f" Then
                    Dim da As SqlDataAdapter
                    da = New SqlDataAdapter("Select StockName From TblStock " & qy & " Group By StockName", conn)
                    da.Fill(ds, "A")
                Else
                    Dim da As SQLiteDataAdapter
                    da = New SQLiteDataAdapter("Select StockName From TblStock " & qyLite & " Group By StockName", con_off)
                    da.Fill(ds, "A")
                End If

                Dim R As DataRow = ds.Tables("A").NewRow
                R("StockName") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                CboSerch.DataSource = ds.Tables("A")
                CboSerch.DisplayMember = "StockName"

                CboBlcSerch.DataSource = ds.Tables("A")
                CboBlcSerch.DisplayMember = "StockName"
        End Select

    End Sub
    Private Sub cboBlcType_TextChanged(sender As Object, e As EventArgs) Handles cboBlcType.TextChanged
        Select Case cboBlcType.Text
            Case "Barcode"
                BcodeSet()
            Case "အမျိုးအစား"
                Dim ds As New DataSet
                ds = New DataSet()
                If SrvCloud = "f" Then
                    Dim da As SqlDataAdapter
                    da = New SqlDataAdapter("Select DISTINCT Catg From TblStock Where Catg <>'' and Catg IS NOT NULL", conn)
                    da.Fill(ds, "A")
                Else
                    Dim da As SQLiteDataAdapter
                    da = New SQLiteDataAdapter("Select Catg From TblCatg", con_off)
                    da.Fill(ds, "A")
                End If

                Dim R As DataRow = ds.Tables("A").NewRow
                R("Catg") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                CboBlcSerch.DataSource = ds.Tables("A")
                CboBlcSerch.DisplayMember = "Catg"
            'Case "နေရာ"
            '    Dim ds As New DataSet
            '    ds = New DataSet()
            '    If SrvCloud = "f" Then
            '        Dim da As SqlDataAdapter
            '        da = New SqlDataAdapter("Select Store From TblStore", conn)
            '        da.Fill(ds, "A")
            '    Else
            '        Dim da As SQLiteDataAdapter
            '        da = New SQLiteDataAdapter("Select Store From TblStore", con_off)
            '        da.Fill(ds, "A")
            '    End If

            '    Dim R As DataRow = ds.Tables("A").NewRow
            '    R("Store") = ""
            '    ds.Tables("A").Rows.InsertAt(R, 0)

            '    CboSerch.DataSource = ds.Tables("A")
            '    CboSerch.DisplayMember = "Store"

            Case "အမည်"
                Dim qy As String = ""
                Dim qyLite As String = ""
                qy = " Where Store = N'" & LoginStore & "'"
                qyLite = " Where Store = '" & LoginStore & "'"

                Dim ds As New DataSet
                ds = New DataSet()
                If SrvCloud = "f" Then
                    Dim da As SqlDataAdapter
                    da = New SqlDataAdapter("Select StockName From TblStock " & qy & " Group By StockName", conn)
                    da.Fill(ds, "A")
                Else
                    Dim da As SQLiteDataAdapter
                    da = New SQLiteDataAdapter("Select StockName From TblStock " & qyLite & " Group By StockName", con_off)
                    da.Fill(ds, "A")
                End If

                Dim R As DataRow = ds.Tables("A").NewRow
                R("StockName") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                CboBlcSerch.DataSource = ds.Tables("A")
                CboBlcSerch.DisplayMember = "StockName"
        End Select

    End Sub
    'Private Sub Button1_Click(sender As Object, e As EventArgs)
    '    Dim Stro As String = LoginStore
    '    'If LoginAdmin = True Then
    '    '    Stro = cboStore.Text
    '    'End If
    '    If Stro = "" Then
    '        MsgBox("Select Store!")
    '        Exit Sub
    '    End If
    '    If cboDoType.Text <> "အမျိုးအစား" Then
    '        MsgBox("အမျိုးအစားကိုရွေးပါ")
    '        Exit Sub
    '    End If
    '    If CboSerch.Text = "" Then
    '        MsgBox("ရောင်းဈေးပြင်လိုသည့် အမျိုးအစားကိုရွေးပါ")
    '        Exit Sub
    '    End If
    '    Dim AID_ As Integer = GetString_to_ID("Select Top (1) AID From TblStock Where rKey = '" & RegKey & "' and Store = N'" & Stro & "' and Catg = N'" & CboSerch.Text & "'")
    '    If AID_ = 0 Then
    '        MsgBox("အမျိုးအစား မှားနေပါသည်။")
    '        Exit Sub
    '    End If
    '    With FrmEditSalePricePercent
    '        .txtCatg.Text = CboSerch.Text
    '        .txtStore.Text = Stro
    '        .txtPercent.Text = "0"
    '        .ShowDialog()
    '    End With
    '    If CboSerch.Text <> "" Then
    '        Dim Sq As String = " Where rKey = '" & RegKey & "'"
    '        Dim Sc_ As String = " and Store = N'" & Stro & "'"
    '        'If LoginAdmin = True Then
    '        '    Sc_ = ""
    '        '    If Stro <> "" Then Sc_ = " and Store = N'" & Stro & "'"
    '        'End If
    '        Sq = Sq & " and Catg = N'" & CboSerch.Text & "'" & Sc_
    '        Me.Cursor = Cursors.WaitCursor

    '        ReportSellByDate(Sq)
    '        Me.Cursor = Cursors.Arrow
    '    End If
    'End Sub

    'Public Sub SearchStkAdj(ByVal v1 As String)
    '    Try
    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet
    '        Dim Sq_ As String = "Select ROW_NUMBER() OVER(ORDER BY S.Barcode ASC) AS Row,StockName,(Qty) As Qt,(Qty) as eQt,Store,Barcode,Catg,UName,'' as Edit from TblStock As S " & v1
    '        da = New SqlDataAdapter(Sq_, conn)
    '        da.Fill(ds, "E")
    '        With Dgv_StkAdj
    '            .DataSource = Nothing
    '            If ds.Tables("E").Rows().Count > 0 Then
    '                .AutoGenerateColumns = False
    '                .ColumnCount = 9
    '                .Columns(0).DataPropertyName = "Row"
    '                .Columns(1).DataPropertyName = "Barcode"
    '                .Columns(2).DataPropertyName = "StockName"
    '                .Columns(3).DataPropertyName = "Catg"
    '                .Columns(4).DataPropertyName = "Store"
    '                .Columns(5).DataPropertyName = "Qt"
    '                .Columns(6).DataPropertyName = "eQt"
    '                .Columns(7).DataPropertyName = "UName"
    '                .Columns(8).DataPropertyName = "Edit"

    '                .Columns(0).ReadOnly = True
    '                .Columns(1).ReadOnly = True
    '                .Columns(2).ReadOnly = True
    '                .Columns(3).ReadOnly = True
    '                .Columns(4).ReadOnly = True
    '                .Columns(5).ReadOnly = True
    '                .Columns(6).ReadOnly = False
    '                .Columns(7).ReadOnly = True
    '                .Columns(8).ReadOnly = True

    '                Dim R As DataRow = ds.Tables("E").NewRow
    '                Dim r1 As Double = ds.Tables("E").Compute("SUM(Qt)", "")

    '                'R("Store") = "Total"
    '                'R("Qt") = r1
    '                'ds.Tables("E").Rows.Add(R)
    '                .DataSource = ds.Tables("E")

    '                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
    '                'If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
    '            End If
    '        End With
    '        'MsgBox(Sq_)
    '    Catch ex As Exception
    '        Me.Cursor = Cursors.Arrow
    '        MsgBox("Error: " & ex.Message)
    '    End Try
    'End Sub
    Public Sub SearchStkAdj()
        Try
            Dim dt As DataTable
            dt = Api_DtTable("http://150.95.89.109:8090/api/Stock/SearchStkAdj/" & RegKey & "/" & LoginStore & "/" & cboDoType.Text & "/" & CboBlcSerch.Text)
            With Dgv_StkAdj
                .DataSource = Nothing
                'If ds.Tables("E").Rows().Count > 0 Then
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 9
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "Barcode"
                    .Columns(2).DataPropertyName = "StockName"
                    .Columns(3).DataPropertyName = "Catg"
                    .Columns(4).DataPropertyName = "Store"
                    .Columns(5).DataPropertyName = "Qt"
                    .Columns(6).DataPropertyName = "eQt"
                    .Columns(7).DataPropertyName = "UName"
                    .Columns(8).DataPropertyName = "Edit"

                    .Columns(0).ReadOnly = True
                    .Columns(1).ReadOnly = True
                    .Columns(2).ReadOnly = True
                    .Columns(3).ReadOnly = True
                    .Columns(4).ReadOnly = True
                    .Columns(5).ReadOnly = True
                    .Columns(6).ReadOnly = False
                    .Columns(7).ReadOnly = True
                    .Columns(8).ReadOnly = True

                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(Qt)", "")

                    'R("Store") = "Total"
                    'R("Qt") = r1
                    'ds.Tables("E").Rows.Add(R)
                    .DataSource = dt

                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    'If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                End If
            End With
            'MsgBox(Sq_)
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    Private Sub DataGridView1_EditingControlShowing(sender As System.Object, e As DataGridViewEditingControlShowingEventArgs) 'Handles SDgv.EditingControlShowing
        '  If DgvEdit = False Then
        Dim tb As TextBox = CType(e.Control, TextBox)
        AddHandler tb.PreviewKeyDown, AddressOf TextBox_PreviewKeyDown
        AddHandler tb.TextChanged, AddressOf txt_TextChanged
        DgvEdit = True
        '  End If

    End Sub
    Private Sub txt_TextChanged(sender As Object, e As EventArgs) ' Handles txtPackSize.TextChanged
        Dim txt As TextBox = sender
        Dim Ss As String = txt.Text
        ' If Ss <> "" Then Edit_Qty(Ss)
    End Sub
    Private Sub TextBox_PreviewKeyDown(ByVal sender As Object, ByVal e As PreviewKeyDownEventArgs)
        If e.KeyCode = Keys.Enter Or e.KeyCode = Keys.Return Then
            ' txtBarCode.Focus()
            DgvEdit = True
            If Dgv_StkAdj.CurrentRow.Cells(1).Value.ToString <> "" Then
                Dgv_StkAdj.CurrentRow.Cells(8).Value = "to Edit" 'Dgv_StkAdj.CurrentRow.Cells(1).Value
                Dgv_StkAdj.CurrentRow.Cells(8).Style.SelectionForeColor = Color.Green
                Dim currentRowIndex As Integer = Dgv_StkAdj.CurrentCell.RowIndex
                Dim currentColumnIndex As Integer = Dgv_StkAdj.CurrentCell.ColumnIndex

                If currentRowIndex < Dgv_StkAdj.Rows.Count - 1 Then
                    Dgv_StkAdj.CurrentCell = Dgv_StkAdj.Rows(currentRowIndex).Cells(currentColumnIndex)
                End If
                ' Dgv_StkAdj.CurrentRow.Cells(6).Value = ChangeNumber(Dgv_StkAdj.CurrentRow.Cells(6).Value.ToString)
            Else
                Dgv_StkAdj.CurrentRow.Cells(6).Value = 0
            End If
        End If
    End Sub
    Public Sub CtrlAdd()
        Dgv_1 = Me.DataGridView1
        Dgv_StkAdj = Me.DataGridView2
        ' AddHandler DataGridView1.CellMouseClick, AddressOf DataGridView1_MouseClick

        AddHandler Dgv_StkAdj.EditingControlShowing, AddressOf DataGridView1_EditingControlShowing
    End Sub
    Public Sub CtrlRemove()
        RemoveHandler Dgv_StkAdj.EditingControlShowing, AddressOf DataGridView1_EditingControlShowing

        Dgv_1 = Me.DataGridView1
        Dgv_StkAdj = Me.DataGridView2
        'RemoveHandler DataGridView1.CellMouseClick, AddressOf DataGridView1_MouseClick
    End Sub

    Private Sub UCRtnEdit_Leave(sender As Object, e As EventArgs) Handles Me.Leave
        CtrlRemove()
    End Sub

    Private Sub btnDoStkAdj_Click(sender As Object, e As EventArgs) Handles btnDoStkAdj.Click
        Me.Cursor = Cursors.Hand
        'If (St_StockAdj = 1) And (pr_EditStkAdj = 1) Then
        If (DgvEdit = True) Then
            DgvEdit = False
            Dim ins_ajd As String = ""
            Dim exq_c As String = ""
            Dim exq_l As String = ""
            '   Dim StUpdSqLiteOth As String = ""
            'For i As Integer = 0 To Dgv_StkAdj.Rows.Count - 1
            '    With Dgv_StkAdj.Rows(i)
            '    If .Cells(8).Value.ToString <> "" Then
            '        Dim oQty As Double = ChangeNumber(.Cells(5).Value.ToString)
            '        Dim eQty As Double = ChangeNumber(.Cells(6).Value.ToString)
            '        Dim b_ As String = .Cells(1).Value.ToString
            '        Dim st_ As String = .Cells(2).Value.ToString
            '        Dim ctg_ As String = .Cells(3).Value.ToString
            '        Dim u_ As String = .Cells(7).Value.ToString
            '        Dim s_ As String = .Cells(4).Value.ToString
            '        exq_c = exq_c & "Update TblStock Set Qty ='" & eQty & "' Where Barcode = N'" & b_ & "' and Store = N'" & s_ & "' and rKey = '" & RegKey & "';"
            '        ins_ajd = ins_ajd & "Insert into TblStkAdj(IDate,ITime,Barcode,StockName,Catg,Store,Unit,oQty,eQty,dfQty,rKey) Values ('" + LoginDate + "','" &
            '                TimeOfDay() & "',N'" & b_ & "',N'" & st_ & "',N'" & ctg_ & "',N'" & s_ & "',N'" & u_ & "','" & oQty & "','" & eQty & "','" & (eQty - oQty) & "','" & RegKey & "');"
            '        exq_l = exq_l & "Update TblStock Set Qty ='" & eQty & "' Where UPPER(Barcode) = UPPER('" & b_ & "') and UPPER(Store) = UPPER('" & s_ & "');"
            '    End If
            'End With
            'Next
            'If Intr_Condi = True Then exq_c = exq_c & SqLiteUpdateStock(exq_l, "TblStockUpd")
            'If CreateTBL(exq_c & ins_ajd) = True Then
            '    If SrvCloud = "c" Then CreateTBL_Off(exq_l)
            '    '##############
            '    For i As Integer = 0 To Dgv_StkAdj.Rows.Count - 1
            '        With Dgv_StkAdj.Rows(i)
            '        If .Cells(8).Value.ToString <> "" Then
            '            Dim b_ As String = .Cells(1).Value.ToString
            '            Dim s_ As String = .Cells(4).Value.ToString
            '            UpdCurrentStock_Stj_StoProc(s_, b_)
            '        End If
            '    End With
            '    Next
            '    '##########

            '    Dgv_StkAdj.DataSource = Nothing
            '    MsgBox("Update Complete")
            '    Me.Cursor = Cursors.Arrow
            'Else
            '    MsgBox("Update Error!")
            'End If

            Dim orderList As New List(Of Dictionary(Of String, String))()
            For i As Integer = 0 To Dgv_StkAdj.Rows.Count - 1
                With Dgv_StkAdj.Rows(i)
                    If .Cells(8).Value.ToString <> "" Then
                        Dim map As New Dictionary(Of String, String)()
                        map("oQty") = ChangeNumber(.Cells(5).Value.ToString)
                        map("eQty") = ChangeNumber(.Cells(6).Value.ToString)
                        map("b_") = .Cells(1).Value.ToString
                        map("st_") = .Cells(2).Value.ToString
                        map("ctg_") = .Cells(3).Value.ToString
                        map("u_") = .Cells(7).Value.ToString
                        map("s_") = .Cells(4).Value.ToString
                        orderList.Add(map)
                    End If
                End With
            Next
            Dim jsonObjectnew As New JObject()
            jsonObjectnew("rkey") = RegKey
            jsonObjectnew("RegAcNo") = RegAcNo
            jsonObjectnew("St_StockAdj") = St_StockAdj.ToString
            jsonObjectnew("LoginDate") = LoginDate.ToString("MM/dd/yyyy")
            jsonObjectnew("address") = JArray.FromObject(orderList)
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Stock/DoStkAdj", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then

                If responseDictnew("std") = 0 Then
                    exq_l = responseDictnew("exq_l").ToString
                    If SrvCloud = "c" Then CreateTBL_Off(exq_l)

                    Dgv_StkAdj.DataSource = Nothing
                    Me.Cursor = Cursors.Arrow
                End If
                MsgBox(responseDictnew("message").ToString)
            End If
        Else
            MsgBox("ပြင်ဆင်မည့် အရေအတွက် သတ်မှတ်ထားခြင်းမရှိပါ။")
        End If
        'Else
        '    MsgBox("Not Permitted")
        'End If

    End Sub

    Private Sub cboType_DropDownClosed(sender As Object, e As EventArgs) Handles cboType.DropDownClosed
        If cboType.Text = "Stock Balance" Then
            Action = "other"
            btnDoStkAdj.Visible = False
            Dgv_1.Visible = True
            Dgv_StkAdj.Visible = False
            pNlDate.Visible = True
            PnlAdj.Visible = False
        Else
            PnlAdj.Visible = True
            pNlDate.Visible = False
            Action = "adj"
            btnDoStkAdj.Visible = True
            Dgv_1.Visible = False
            Dgv_StkAdj.Visible = True
        End If
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If CboBlcSerch.Text <> "" Then
            Dim Sq As String = " Where rKey = '" & RegKey & "'"
            Dim Sc_ As String = " and Store = N'" & LoginStore & "'"

            Select Case cboBlcType.Text
                Case "Barcode"
                    Sq = Sq & " and Barcode = N'" & CboBlcSerch.Text & "'" & Sc_
                Case "အမျိုးအစား"
                    Sq = Sq & " and Catg = N'" & CboBlcSerch.Text & "'" & Sc_
                'Case "နေရာ"
                '    Sq = Sq & " and  Store = N'" & CboSerch.Text & "'"
                Case "အမည်"
                    Sq = Sq & " and  StockName = N'" & CboBlcSerch.Text & "'" & Sc_
            End Select
            Me.Cursor = Cursors.WaitCursor

            'If Action = "other" Then
            'StockBalance(Sq)
            StockBalance()
            'Else
            '    SearchStkAdj(Sq)
            'End If
            Me.Cursor = Cursors.Arrow
        End If

    End Sub
End Class



