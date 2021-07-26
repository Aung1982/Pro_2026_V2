Imports System.Data.SqlClient
Public Class UCRptInOut
    Public Shared U As UCRptInOut
    Public Shared Dgv_InOut As DataGridView
    'Public Shared S_Cbo As ComboBox
    Public DoSle As String
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub LoadIni()
        txtTotal.Text = "0"
        Dgv_InOut.DefaultCellStyle.Font = Ft9b
        Dgv_InOut.ColumnHeadersDefaultCellStyle.Font = Ft9b

        cboStore.DataSource = Store_Table
        cboStore.DisplayMember = "Store"
    End Sub
    Public Sub IniClr()
        btnIn.BackColor = Color.White
        btnIn.ForeColor = Color.Black

        btnOut.BackColor = Color.White
        btnOut.ForeColor = Color.Black

    End Sub
    Private Sub UCSupCust_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dgv_InOut = Me.DgvInOut

        Dgv_InOut.Location = New Point(1, 168)
        Dgv_InOut.Width = 1091
        Dgv_InOut.Height = 443

        'cboStore.Items.Clear()
        'Dim UnitKey = Store_Table.AsEnumerable().GroupBy(Function(row) row.Field(Of String)("Store"))
        'For Each Ugp In UnitKey
        '    cboStore.Items.Add(Ugp.Key)
        'Next
    End Sub

    Private Sub btnIn_Click(sender As Object, e As EventArgs) Handles btnIn.Click
        DoSle = "In"
        cboAbt.DataSource = About_Table
        cboAbt.DisplayMember = "Abt"
        IniClr()
        btnIn.BackColor = Sl_ClrM
        btnIn.ForeColor = Color.White
        lblTitle.Text = btnIn.Text
    End Sub

    Private Sub btnOut_Click(sender As Object, e As EventArgs) Handles btnOut.Click
        DoSle = "Out"
        cboAbt.DataSource = AboutOut_Table
        cboAbt.DisplayMember = "Abt"
        IniClr()
        btnOut.BackColor = Sl_ClrM
        btnOut.ForeColor = Color.White
        lblTitle.Text = btnOut.Text
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        UCRptOut.Do_Dgv = "InOut"
        Dim Sq As String = " Where rKey = '" & RegKey & "'"
        If cboStore.Text <> "" Then
            Sq = Sq & " and Store = N'" & cboStore.Text & "'"
        End If
        If DoSle = "In" Then
            Sq = Sq & " and InAmt > 0"
        Else
            Sq = Sq & " and (OutAmt > 0 or OutAmtC > 0)"
            UCRptOut.Do_Dgv = "Sale1"
        End If
        If cboAbt.Text <> "" Then
            Sq = Sq & " and Abt = N'" & cboAbt.Text & "'"
        End If
        ReportSellByDate(Sq & " and S.IDate BETWEEN '" & txtSDate.Text & "' AND '" & txtEDate.Text & "'")
    End Sub
    Public Sub ReportSellByDate(ByVal v1 As String)
        Try
            'TblSale AID, IDate, VNo, Barcode, StockName, Catg, Qty, Discount, Price, Store, CID, rKey, SaleType, AvAID, PPrice, UName, Tax
            'TblCProfile AID, CName, PhNo, Address, OAmt, rKey
            ' Top(200) AID, IDate, VNo, InAmt, OutAmt, InAmtC, OutAmtC, DisAmt, DisAmtC, SAID, CAID, Abt, Remark, CrAID, CrRate, rKey, Store, Edit_Std
            'From TblBalance
            Dim da As SqlDataAdapter
            Dim ds As New DataSet

            Dim Sq_ As String = "Select ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,IDate,Abt,(OutAmt - DisAmt) As OAmt,(OutAmtC - DisAmtC) As OAmtC,"
            Sq_ = Sq_ & "(InAmt - DisAmt) As IAmt,Remark,Store from TblBalance As S " & v1 & " and Edit_Std = '0' and SAID = '0' and CAID = '0' Order By IDate"

            da = New SqlDataAdapter(Sq_, conn)
            da.Fill(ds, "E")
            With Dgv_InOut
                .DataSource = Nothing
                If ds.Tables("E").Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 8
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "Abt"
                    .Columns(3).DataPropertyName = "OAmt"
                    .Columns(4).DataPropertyName = "OAmtC"
                    .Columns(5).DataPropertyName = "IAmt"
                    .Columns(6).DataPropertyName = "Store"
                    .Columns(7).DataPropertyName = "Remark"

                    Dim R As DataRow = ds.Tables("E").NewRow
                    Dim r1 As Double = ds.Tables("E").Compute("SUM(OAmt)", "")
                    Dim r2 As Double = ds.Tables("E").Compute("SUM(OAmtC)", "")
                    Dim r3 As Double = ds.Tables("E").Compute("SUM(IAmt)", "")
                    R("Abt") = "Total"
                    R("OAmt") = r1
                    R("OAmtC") = r2
                    R("IAmt") = r3

                    ds.Tables("E").Rows.Add(R)
                    .DataSource = ds.Tables("E")
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft9b

                    If DoSle = "In" Then
                        .Columns(3).Visible = False
                        .Columns(4).Visible = False
                        .Columns(5).Visible = True
                        txtTotal.Text = CStr(r3)
                    Else
                        If Std_Currency <> "" Then
                            .Columns(4).Visible = True
                        Else
                            .Columns(4).Visible = False
                        End If
                        .Columns(3).Visible = True
                        .Columns(5).Visible = False
                        txtTotal.Text = CStr(r1)
                    End If
                End If

                'UCRptExcelPrint.U.txtRptType.Text = "In Out Rpt"
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
End Class
