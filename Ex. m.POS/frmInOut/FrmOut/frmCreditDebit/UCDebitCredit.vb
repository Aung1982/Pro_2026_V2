Imports System.Data.Entity.Migrations
Imports System.Data.SQLite
Imports System.IO
Imports System.Security.Cryptography.X509Certificates
Imports System.Security.Policy
Imports System.Threading
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar
Imports Newtonsoft.Json.Linq

Public Class UCDebitCredit
    Public Shared U As UCDebitCredit
    Dim pAID As Integer
    Public Shared DGV_AllProfile As DataGridView
    Public Shared DGV_DueDate As DataGridView
    Public Shared DGV_Point As DataGridView
    Public Shared Dgv_ByOne As DataGridView
    Dim ByOneCrdLossKey As String
    Public Sub New()
        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
            Exit Sub
        End If
        InitializeComponent()
        U = Me
    End Sub
    Private Sub DesignDGV2(ByVal dgv As DataGridView)
        With dgv
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft11
            .ColumnHeadersDefaultCellStyle.Font = Ft11

            '.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(102, 102, 102)
            '.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(102, 102, 102)
            '.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(102, 102, 102)
            '.ColumnHeadersDefaultCellStyle.ForeColor = Color.White

            .AlternatingRowsDefaultCellStyle.BackColor = Color.White ' Color.WhiteSmoke

            .GridColor = Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.BackColor = Color.White ' Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(247, 247, 247) 'Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
            .RowTemplate.Height = 38

            .RowHeadersVisible = False
            .AllowUserToAddRows = False
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            '.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        End With
    End Sub
    Private Sub DesignDGV(ByVal dgv As DataGridView)
        With dgv
            .RowTemplate.Height = 38
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft11
            .ColumnHeadersDefaultCellStyle.Font = Ft11

            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(125, 125, 125)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(125, 125, 125)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(125, 125, 125)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White

            .AlternatingRowsDefaultCellStyle.BackColor = Color.White 'Color.FromArgb(247, 247, 247) '  Color.WhiteSmoke

            .GridColor = Color.FromArgb(190, 190, 190)
            .DefaultCellStyle.BackColor = Color.White ' Color.FromArgb(247, 247, 247) 'Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(247, 247, 247) ' Color.White ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        cboDate.SelectedIndex = 0
    End Sub
    Private Sub AddTitle()
        cboType.Items.Clear()
        cboType.Items.Add("Customer")
        cboType.Items.Add("Supplier")
        If is_Delivery Then cboType.Items.Add("Delivery")
        cboType.Items.Add("Other")
        cboType.Items.Add("ဝန်ထမ်း")
        cboType.Items.Add("Bank")
    End Sub
    Private Sub ForCustomer()
        cboSearch.Items.Clear()
        cboSearch.Items.Add("All")
        cboSearch.Items.Add("အမည်")
        cboSearch.Items.Add("Due Date")
    End Sub
    Private Sub ForNotCustomer()
        cboSearch.Items.Clear()
        cboSearch.Items.Add("All")
        cboSearch.Items.Add("အမည်")
    End Sub
    Private Sub LoadTextFiles()
        Dim fl As String = Application.StartupPath & "\Division.txt"
        If System.IO.File.Exists(fl) Then
            Dim lines As String() = File.ReadAllLines(fl)
            FrmOpeningProfile.cboDivision.Items.Clear()
            FrmOpeningProfile.cboDivision.Items.AddRange(lines)
        End If
    End Sub
    Public Sub LoadIni()
        ByOneCrdLossKey = ""
        pnlAllSC.Visible = False
        AddTitle()
        cboDate.SelectedIndex = 0
        pAID = 0
        lblVrNo.Text = ""
        pnlAllSC.Location = New Point(txtFind.Location.X, txtFind.Location.Y + 30)

        'MenuStrip1.Font = Ft11
        'MenuStrip1.ForeColor = Color.White
        'MenuStrip1.Items.Clear()
        'MenuStrip1.Items.Add("အကြွေးဆုံးသတ်မှတ်ရန်", Nothing, New EventHandler(AddressOf SetCreditLoss))
        'MenuStrip1.Items.Add("အကြွေးဆုံးသတ်မှတ်ထားခြင်းကို ပယ်ဖျက်ရန်", Nothing, New EventHandler(AddressOf RemoveDB))
        'MenuStrip1.Hide()
        lblCrdLoss.Visible = False
        btnCrdLoss.Visible = False

        DGV_AllProfile.Visible = True
        DGV_DueDate.Visible = False
        DGV_Point.Visible = False
        Dgv_ByOne.Visible = False

        txtFind.Visible = False
        Button15.Visible = False
        pnlDate.Visible = False
        btnAll.Visible = True

        cboType.SelectedIndex = 0
        cboSearch.SelectedIndex = 0
        DgvDetails.DataSource = Nothing
        lblVrNo.Text = ""
        LoadTextFiles()

        If is_Opening Then
            Label2.Visible = True
            Button2.Visible = True
        Else
            Label2.Visible = False
            Button2.Visible = False
        End If

        Dim orgWdt As Integer = Me.Width - 1115
        DGV_AllProfile.Width = 705 + orgWdt + pnlVr.Width
        DGV_DueDate.Width = 705 + orgWdt + pnlVr.Width
        DGV_Point.Width = 705 + orgWdt + pnlVr.Width
    End Sub

    Private Sub RemoveDB()
        Try
            Dim c_ As String = DGVAllProfile.CurrentRow.Cells(16).Value.ToString
            If c_ <> "Customer" Then
                MsgBox("Customer ကိုသာ အကြွေးဆုံးသတ်မှတ်နိုင်သည်။")
                Exit Sub
            End If
            Dim aid As String = DGVAllProfile.CurrentRow.Cells(12).Value.ToString
            If aid <> "" Then
                Dim jsonObjectnew As New JObject()
                jsonObjectnew("aid") = aid
                jsonObjectnew("RegAcNo") = RegAcNo
                jsonObjectnew("RegKey") = RegKey
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/SetCreditLossReverse", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        MsgBox("")
                    End If
                    MsgBox(responseDictnew("message").ToString)
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub DataGridView1_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellDoubleClick
        Try
            txtFind.Text = DataGridView1.CurrentRow.Cells(0).Value
            txtFind.Focus()
            pAID = DataGridView1.CurrentRow.Cells(3).Value
        Catch ex As Exception
        End Try
        pnlAllSC.Visible = False
    End Sub
    Private Sub DataGridView1_KeyDown(sender As Object, e As KeyEventArgs) Handles DataGridView1.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Try
                    txtFind.Text = DataGridView1.CurrentRow.Cells(0).Value
                    txtFind.Focus()
                    pAID = DataGridView1.CurrentRow.Cells(3).Value

                Catch ex As Exception
                End Try
                pnlAllSC.Visible = False
            Case Keys.Up
                If pnlAllSC.Visible = True And DataGridView1.RowCount > 1 And DataGridView1.CurrentRow.Index = 0 Then
                    txtFind.Focus()
                End If
        End Select
    End Sub
    Private Sub txtSCAll_KeyDown(sender As Object, e As KeyEventArgs) Handles txtFind.KeyDown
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
    Private Sub txtSCAll_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtFind.TextChanged
        pAID = 0
        If txtFind.Text = "" Then
            pnlAllSC.Visible = False
            Exit Sub
        End If
        If cboSearch.Text = "All" Then
            pnlAllSC.Visible = False
            Exit Sub
        End If
        pnlAllSC.Visible = True
        Select Case cboType.Text
            Case "Customer"
                Select Case cboSearch.Text
                    Case "အမည်", "Due Date"
                        Find_List_All("Select  AID,CName,PhNo,Address From TblCProfile Where UPPER(CName) like UPPER('%" & txtFind.Text & "%')  order by CName")
                    Case "ဖုန်းနံပါတ်"
                        Find_List_All("Select  AID,CName,PhNo,Address From TblCProfile Where UPPER(PhNo) like UPPER('%" & txtFind.Text & "%')  order by PhNo")
                    Case "လိပ်စာ"
                        Find_List_All("Select  AID,CName,PhNo,Address From TblCProfile Where UPPER(Address) like UPPER('%" & txtFind.Text & "%')  order by Address")
                    Case "မြို့အမည်"
                        Find_List_All("Select  AID,CName,PhNo,Address From TblCProfile Where UPPER(Town) like UPPER('%" & txtFind.Text & "%')  order by Town")
                End Select
            Case "Supplier"
                Select Case cboSearch.Text
                    Case "အမည်"
                        ' Dim sq As String = "Select  AID,SName,PhNo,Address From TblSProfile Where " & clm & " Like '" & v1 & "%' LIMIT 100"
                        Find_List_All("Select  AID,SName as CName,PhNo,Address From TblSProfile Where  SName Like '" & txtFind.Text & "%' LIMIT 100")
                        'Case "ဖုန်းနံပါတ်"
                        '    Find_List_Sup_All(txtFindBySelect.Text, "PhNo")
                        'Case "လိပ်စာ"
                        '    Find_List_Sup_All(txtFindBySelect.Text, "Address")
                        'Case "မြို့အမည်"
                        '    Find_List_Sup_All(txtFindBySelect.Text, "Town")
                End Select
            Case "Delivery"
                'ဒီနေရာက စရန်
                Select Case cboSearch.Text
                    Case "အမည်"
                        Find_List_All("Select  AID,DName as CName,PhNo,Address From TblDProfile Where UPPER(DName) like UPPER('%" & txtFind.Text & "%')  order by DName")
                    Case "ဖုန်းနံပါတ်"
                        Find_List_All("Select  AID,DName as CName,PhNo,Address From TblDProfile Where UPPER(PhNo) like UPPER('%" & txtFind.Text & "%')  order by PhNo")
                    Case "လိပ်စာ"
                        Find_List_All("Select  AID,DName as CName,PhNo,Address From TblDProfile Where UPPER(Address) like UPPER('%" & txtFind.Text & "%')  order by Address")
                End Select
            Case "Other", "ဝန်ထမ်း", "Bank"
                Select Case cboSearch.Text
                    Case "အမည်"
                        Find_List_All("Select  AID, CName,PhNo,Address From TblOProfile Where UPPER(CName) like UPPER('%" & txtFind.Text & "%')  order by CName")
                    Case "ဖုန်းနံပါတ်"
                        Find_List_All("Select  AID,CName,PhNo,Address From TblOProfile Where UPPER(PhNo) like UPPER('%" & txtFind.Text & "%')  order by PhNo")
                    Case "လိပ်စာ"
                        Find_List_All("Select  AID,CName,PhNo,Address From TblOProfile Where UPPER(Address) like UPPER('%" & txtFind.Text & "%')  order by Address")
                End Select
        End Select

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
    Private Sub Button15_Click(sender As Object, e As EventArgs) Handles Button15.Click, btnAll.Click
        lblCrdLoss.Visible = False
        btnCrdLoss.Visible = False
        ByOneCrdLossKey = ""
        DgvDetails.DataSource = Nothing
        lblVrNo.Text = ""
        If cboType.Text = "" Then
            MsgBox("Select Profile!")
            Exit Sub
        End If
        Dim stDate As String = "" ' New Date(Today.Year, Today.Month, 1)   ' လ current ရဲ့ 1ရက်
        Dim edDate As String = "" 'Today.ToString("yyyy-MM-dd")         ' လက်ရှိ Date အပြည့်
        Select Case cboDate.Text
            Case "All"
                Dim sd As Date = New Date(2000, 1, 1)
                stDate = sd.ToString("yyyy-MM-dd")
                edDate = Today.ToString("yyyy-MM-dd")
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

        Select Case cboSearch.Text
            Case "All"
                DGV_AllProfile.Visible = True
                DGV_DueDate.Visible = False
                DGV_Point.Visible = False
                Dgv_ByOne.Visible = False
                LoadAllProfile()
                pAID = 0
                txtFind.Text = ""
            Case "အမည်"
                'တစ်ဦးချင်း
                ByOneCrdLossKey = cboType.Text
                DGV_AllProfile.Visible = False
                DGV_DueDate.Visible = False
                DGV_Point.Visible = False
                Dgv_ByOne.Visible = True
                If pAID = 0 Then
                    MsgBox("Select profile!")
                    Exit Sub
                End If
                Find_CustDeli_ByOne(stDate, edDate)
                'pAID = 0
                'txtFind.Text = ""
            Case "Due Date"
                If cboType.Text <> "Customer" Then
                    MsgBox("Customer ကိုသာလျင် due date ဖြင့် ရှာနိုင်သည်။")
                    Exit Sub
                End If
                If pAID = 0 Then
                    MsgBox("Select customer!")
                    Exit Sub
                End If
                DGV_AllProfile.Visible = False
                DGV_DueDate.Visible = True
                DGV_Point.Visible = False
                Dgv_ByOne.Visible = False
                FindByDueDate(stDate, edDate)
                'pAID = 0
                'txtFind.Text = ""
            Case "Point History"
                If cboType.Text <> "Customer" Then
                    MsgBox("Customer ကိုသာလျင် Point ကို ရှာနိုင်သည်။")
                    Exit Sub
                End If
                If pAID = 0 Then
                    MsgBox("Select customer!")
                    Exit Sub
                End If
                DGV_AllProfile.Visible = False
                DGV_DueDate.Visible = False
                DGV_Point.Visible = True
                Dgv_ByOne.Visible = False
                FindByPoint()
                'pAID = 0
                'txtFind.Text = ""
        End Select
    End Sub
    Private Sub Find_CustDeli_ByOne(ByVal d1 As String, ByVal d2 As String)
        If cboType.Text = "Customer" Or cboType.Text = "Delivery" Then
            lblCrdLoss.Visible = True
            btnCrdLoss.Visible = True
        Else
            lblCrdLoss.Visible = False
            btnCrdLoss.Visible = False
        End If

        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("pAID") = pAID
        jsonObject("txtSDate") = d1
        jsonObject("txtEDate") = d2
        jsonObject("cboRptType") = cboType.Text
        Dim jsonToSend As String = jsonObject.ToString()
        Dim dt As DataTable
        Dim api As ApiResult = PostJsonToApi_DT("Cash/Find_Profile_Details", jsonToSend)
        If api.Success Then
            dt = api.Table
        Else
            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
            Exit Sub
        End If

        Try
            With Dgv_ByOne
                .DataSource = Nothing

                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then

                    .AutoGenerateColumns = False
                    .ColumnCount = 8
                    'IDate, Title, About, Credit, Paid, VNo, pAID, CreditF, PaidF
                    .Columns(0).DataPropertyName = "AID"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "Title"
                    .Columns(3).DataPropertyName = "About"
                    .Columns(4).DataPropertyName = "Credit"
                    .Columns(5).DataPropertyName = "Paid"
                    .Columns(6).DataPropertyName = "VNo"
                    .Columns(7).DataPropertyName = "p_AID"

                    Try
                        Dim Rw As DataRow = dt.NewRow
                        Dim r1 As Double = dt.Compute("SUM(Credit)", " VNo <> 'Hide'")
                        Dim r2 As Double = dt.Compute("SUM(Paid)", " VNo <> 'Hide'")
                        Rw("Title") = "စုစုပေါင်း"
                        Rw("Credit") = Math.Round(r1, 2)
                        Rw("Paid") = Math.Round(r2, 2)
                        Rw("AID") = dt.Rows.Count
                        Rw("VNo") = ""
                        dt.Rows.Add(Rw)
                    Catch ex As Exception

                    End Try
                    Dim dv As New DataView(dt)
                    dv.RowFilter = "VNo <> 'Hide'"
                    .DataSource = dv
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders

                    Dim r01 As Double = dt.AsEnumerable().
    Where(Function(r) r("Title").ToString() = "စုစုပေါင်းရရန်ရှိ").
    Sum(Function(r) If(IsDBNull(r("Paid")), 0, CDbl(r("Paid"))))
                    'VNo = 'Hide'
                    Dim r31 As Double = dt.AsEnumerable().
    Where(Function(r) r("Title").ToString().Contains("စုစုပေါင်းပေးရန်ရှိ")).
    Sum(Function(r) If(IsDBNull(r("Credit")), 0, CDbl(r("Credit"))))

                    lblAmount.Text = Tp(r01 - r31)
                End If
            End With
            'pnlOutBar.Width = Dgv_ByOne.Width
            Rpt_Print_Label = cboType.Text & " တစ်ဦးချင်း " & txtFind.Text
            Rpt_Print_Dgv = Dgv_ByOne
        Catch Ex As Exception
            MsgBox("Error: " & Ex.Message)
        End Try
    End Sub
    Public Sub LoadAllProfile()
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("cboRptType") = cboType.Text
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Cash/LoadAllProfile", jsonToSend) 'U_Type
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            With DGV_AllProfile
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 14
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "Name_"
                    .Columns(2).DataPropertyName = "PhNo"
                    .Columns(3).DataPropertyName = "Address"
                    .Columns(4).DataPropertyName = "TwnDivi"
                    .Columns(5).DataPropertyName = "limitAmt"
                    .Columns(6).DataPropertyName = "Amt_Ya"
                    .Columns(7).DataPropertyName = "Amt_Pay"
                    .Columns(8).DataPropertyName = "AID"
                    .Columns(9).DataPropertyName = "PointAmt"
                    .Columns(10).DataPropertyName = "Remark"
                    .Columns(11).DataPropertyName = "Type"
                    .Columns(12).DataPropertyName = "Opening"
                    .Columns(13).DataPropertyName = "Profile"
                    Dim R As DataRow = dt.NewRow
                    Dim r0 As Double = dt.Compute("SUM(Amt_Ya)", "")
                    Dim r3 As Double = dt.Compute("SUM(Amt_Pay)", "")
                    R("Address") = "Total"
                    R("Amt_Ya") = r0
                    R("Amt_Pay") = r3
                    dt.Rows.Add(R)
                    .DataSource = dt ' ds.Tables("E")
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    lblAmount.Text = Tp(r0 - r3)
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                    .Columns(3).Visible = False
                    .Columns(4).Visible = False
                    .Columns(5).Visible = False

                    .Columns(9).Visible = False
                    .Columns(10).Visible = False
                    Select Case cboType.Text
                        Case "Customer"
                            '.Columns(3).Visible = True
                            .Columns(4).Visible = True
                            .Columns(5).Visible = True
                            .Columns(9).Visible = True
                        Case "Supplier"
                            '.Columns(3).Visible = True
                            .Columns(4).Visible = True
                            '.Columns(5).Visible = True
                            '.Columns(5).Visible = True
                            'Case "Delivery"
                            'Case "Other", "ဝန်ထမ်း", "Bank"
                            '    '.Columns(4).Visible = False
                            'Case 
                            '    '.Columns(8).Visible = True
                            '    '.Columns(9).Visible = True
                    End Select
                End If
            End With
            'pnlOutBar.Width = DGV_AllProfile.Width
            Rpt_Print_Label = cboType.Text & " အားလုံး"
            Rpt_Print_Dgv = DGV_AllProfile
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    Private Sub UCDebitCredit_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(DGVAllProfile)
        DesignDGV(DGVDueDate)
        DesignDGV(DGVPoint)
        DesignDGV(DgvByOne)
        DesignDGV(DataGridView1)
        DesignDGV2(DgvDetails)

        DGVAllProfile.Location = New Point(1, 98)
        DGVAllProfile.Width = 705
        DGVAllProfile.Height = 527

        DGVDueDate.Location = New Point(1, 98)
        DGVDueDate.Width = 705
        DGVDueDate.Height = 527

        DGVPoint.Location = New Point(1, 98)
        DGVPoint.Width = 705
        DGVPoint.Height = 527

        DgvByOne.Location = New Point(1, 98)
        DgvByOne.Width = 705
        DgvByOne.Height = 527

        DGV_AllProfile = Me.DGVAllProfile
        DGV_DueDate = Me.DGVDueDate
        DGV_Point = Me.DGVPoint
        Dgv_ByOne = Me.DgvByOne

        If x_VrInPoint = True Then
            DgvByOne.Columns(4).DefaultCellStyle.Format = "N2"
            DgvByOne.Columns(5).DefaultCellStyle.Format = "N2"
            DgvByOne.Columns(6).DefaultCellStyle.Format = "N2"
            DgvByOne.Columns(7).DefaultCellStyle.Format = "N2"

            'DGVDueDate.Columns(5).DefaultCellStyle.Format = "N2"
            'DGVDueDate.Columns(6).DefaultCellStyle.Format = "N2"
            'DGVDueDate.Columns(7).DefaultCellStyle.Format = "N2"
            'DGVDueDate.Columns(8).DefaultCellStyle.Format = "N2"

            DGVAllProfile.Columns(5).DefaultCellStyle.Format = "N2"
            DGVAllProfile.Columns(6).DefaultCellStyle.Format = "N2"
            DGVAllProfile.Columns(7).DefaultCellStyle.Format = "N2"
            DGVAllProfile.Columns(8).DefaultCellStyle.Format = "N2"
            DGVAllProfile.Columns(9).DefaultCellStyle.Format = "N2"

            DgvDetails.Columns(4).DefaultCellStyle.Format = "N2"
        Else
            DgvByOne.Columns(4).DefaultCellStyle.Format = "N0"
            DgvByOne.Columns(5).DefaultCellStyle.Format = "N0"
            DgvByOne.Columns(6).DefaultCellStyle.Format = "N0"
            DgvByOne.Columns(7).DefaultCellStyle.Format = "N0"

            'DGVDueDate.Columns(5).DefaultCellStyle.Format = "N0"
            'DGVDueDate.Columns(6).DefaultCellStyle.Format = "N0"
            'DGVDueDate.Columns(7).DefaultCellStyle.Format = "N0"
            'DGVDueDate.Columns(8).DefaultCellStyle.Format = "N0"

            DGVAllProfile.Columns(5).DefaultCellStyle.Format = "N0"
            DGVAllProfile.Columns(6).DefaultCellStyle.Format = "N0"
            DGVAllProfile.Columns(7).DefaultCellStyle.Format = "N0"
            DGVAllProfile.Columns(8).DefaultCellStyle.Format = "N0"
            DGVAllProfile.Columns(9).DefaultCellStyle.Format = "N0"

            DgvDetails.Columns(4).DefaultCellStyle.Format = "N0"
        End If

    End Sub

    Private Sub DgvByOne_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvByOne.CellDoubleClick

        lblVrNo.Text = ""
        Try
            Dim vNo As String = DgvByOne.CurrentRow.Cells(6).Value.ToString
            If vNo = "" Then
                MsgBox("အရောင်းအဝယ် ဘောင်ချာများကိုသာ အသေးစိတ်ကြည့်လို့ရနိုင်သည်။")
                Exit Sub
            End If
            If cboType.Text = "Other" Or cboType.Text = "ဝန်ထမ်း" Or cboType.Text = "Bank" Then
                MsgBox(" အသေးစိတ်ကြည့်မရနိုင်ပါ။")
                Exit Sub
            End If
            Dim CID As Integer = ChangeNumber(DgvByOne.CurrentRow.Cells(7).Value.ToString)
            lblVrNo.Text = vNo
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("pAID") = CID
            jsonObject("VNo") = vNo
            jsonObject("cboRptType") = cboType.Text
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Cash/Get_CreditLedger_VrDetails", jsonToSend)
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
                    .ColumnCount = 5
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "Barcode"
                    .Columns(2).DataPropertyName = "StockName"
                    .Columns(3).DataPropertyName = "Qty"
                    .Columns(4).DataPropertyName = "Total"
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                End If
            End With
            Rpt_Print_Label = cboType.Text & " Vou No. " & vNo
            Rpt_Print_Dgv = Dgv_ByOne

        Catch ex As Exception

        End Try
    End Sub

    Private Sub FindByDueDate(ByVal d1 As String, ByVal d2 As String)
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("CID") = pAID
            jsonObject("StartDate") = d1
            jsonObject("EndDate") = d2
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Cash/FindByDueDate_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            With DGV_DueDate
                .Visible = True
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 8
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "VNo"
                    .Columns(3).DataPropertyName = "CName"
                    .Columns(4).DataPropertyName = "dueDay"
                    .Columns(5).DataPropertyName = "OverDueDays"
                    .Columns(6).DataPropertyName = "CID"
                    .Columns(7).DataPropertyName = "isDDay"
                    .Columns(6).Visible = False
                    .Columns(7).Visible = False
                    Dim r5 As Double = dt.Compute("SUM(BlcAmt)", "")

                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    '.Columns(5).Visible = False

                    lblAmount.Text = Tp(r5)
                    For i As Integer = 0 To DGV_DueDate.Rows.Count - 1
                        If DGV_DueDate.Rows(i).Cells(7).Value.ToString = "1" And DGV_DueDate.Rows(i).Cells(6).Value.ToString <> "0 days" Then
                            DGV_DueDate.Rows(i).Cells(6).Style.BackColor = Color.Red
                        Else
                            DGV_DueDate.Rows(i).Cells(6).Style.ForeColor = Color.FromArgb(247, 247, 247)
                        End If
                    Next
                End If
            End With
            'pnlOutBar.Width = DGV_DueDate.Width
            Rpt_Print_Label = "Customer Sale Due Date (" & txtFind.Text & ")"
            Rpt_Print_Dgv = DGV_DueDate
            Me.Cursor = Cursors.Arrow
            'PnlSupCust.Visible = False
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub
    Private Sub DGV_DueDate_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGVDueDate.CellDoubleClick
        lblVrNo.Text = ""
        Try
            Dim vNo As String = DGV_DueDate.CurrentRow.Cells(2).Value.ToString
            If vNo = "" Then
                MsgBox("အရောင်းအဝယ် ဘောင်ချာများကိုသာ အသေးစိတ်ကြည့်လို့ရနိုင်သည်။")
                Exit Sub
            End If
            If cboType.Text = "Other" Or cboType.Text = "ဝန်ထမ်း" Or cboType.Text = "Bank" Then
                MsgBox(" အသေးစိတ်ကြည့်မရနိုင်ပါ။")
                Exit Sub
            End If
            Dim CID As Integer = ChangeNumber(DGV_DueDate.CurrentRow.Cells(6).Value.ToString)
            lblVrNo.Text = vNo
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("pAID") = CID
            jsonObject("VNo") = vNo
            jsonObject("cboRptType") = cboType.Text
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Cash/Get_CreditLedger_VrDetails", jsonToSend)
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
                    .ColumnCount = 5
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "Barcode"
                    .Columns(2).DataPropertyName = "StockName"
                    .Columns(3).DataPropertyName = "Qty"
                    .Columns(4).DataPropertyName = "Total"
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                End If
            End With
            Rpt_Print_Label = cboType.Text & " Vou No. " & vNo
            Rpt_Print_Dgv = Dgv_ByOne

        Catch ex As Exception

        End Try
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
        Try
            With DGV_Point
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
            Dim r0 As Double = 0
            Dim r3 As Double = 0
            'pnlOutBar.Width = DGV_Point.Width
            'Dim obj1 = dt.Compute("SUM(Credit)", "Title = 'စုစုပေါင်းရရန်ရှိ'")
            'Dim obj2 = dt.Compute("SUM(Credit)", "Title = 'စုစုပေါင်းပေးရန်ရှိ'")
            'If Not IsDBNull(obj1) Then r0 = CDbl(obj1)
            'If Not IsDBNull(obj2) Then r3 = CDbl(obj2)
            lblAmount.Text = Tp(0)

            Rpt_Print_Label = cboType.Text & " တစ်ဦးချင်း Point History"
            Rpt_Print_Dgv = DGV_Point

        Catch Ex As Exception
            MsgBox("Error: " & Ex.Message)
        End Try
    End Sub
    Private Sub cboType_TextChanged(sender As Object, e As EventArgs) Handles cboType.TextChanged
        If cboType.Text = "Customer" Then
            ForCustomer()
        Else
            ForNotCustomer()
        End If
    End Sub
    Private Sub cboSearch_TextChanged(sender As Object, e As EventArgs) Handles cboSearch.TextChanged, cboType.TextChanged
        ChangeUI()
    End Sub
    Private Sub ChangeUI()
        pAID = 0
        txtFind.Text = ""
        DgvDetails.DataSource = Nothing
        DGV_AllProfile.DataSource = Nothing
        Dgv_ByOne.DataSource = Nothing
        DGV_Point.DataSource = Nothing
        DGV_DueDate.DataSource = Nothing

        Dim orgWdt As Integer = Me.Width - 1115
        If cboSearch.Text = "All" Then ' "အမည်" Then
            Button15.Visible = False
            pnlDate.Visible = False
            txtFind.Visible = False
            btnAll.Visible = True

            pnlVr.Visible = False
            DGV_DueDate.Visible = False
            DGV_Point.Visible = False
            Dgv_ByOne.Visible = False

            DGV_AllProfile.Visible = True

        Else
            Button15.Visible = True
            pnlDate.Visible = True
            txtFind.Visible = True
            btnAll.Visible = False

            DGV_DueDate.Visible = False
            DGV_Point.Visible = False
            Dgv_ByOne.Visible = False

            Select Case cboSearch.Text
                Case "အမည်"
                    Dgv_ByOne.Visible = True
                    pnlVr.Visible = True
                Case "Due Date"
                    DGV_DueDate.Visible = True
                    DGV_DueDate.Width = 705 + orgWdt
                    pnlVr.Visible = True
                Case "Point History"
                    DGV_Point.Visible = True
                    pnlVr.Visible = False
            End Select

            DGV_AllProfile.Visible = False
            'DGV_AllProfile.Width = 705 + orgWdt

            If cboType.Text = "Customer" Or cboType.Text = "Delivery" Or cboType.Text = "Supplier" Then
                If cboSearch.Text <> "Point History" Then
                    pnlVr.Visible = True
                    Dgv_ByOne.Width = 705 + orgWdt
                Else
                    pnlVr.Visible = False
                    Dgv_ByOne.Width = 705 + orgWdt + pnlVr.Width
                End If

            Else
                    pnlVr.Visible = False
                Dgv_ByOne.Width = 705 + orgWdt + pnlVr.Width
            End If

        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        FrmOpeningProfile.ShowDialog()
    End Sub
    Private Sub SetCreditLoss()
        Try
            lblCrdLoss.Visible = False
            btnCrdLoss.Visible = False
            If ByOneCrdLossKey <> "Customer" Then
                MsgBox("Customer ကိုသာ အကြွေးဆုံးသတ်မှတ်နိုင်သည်။")
                Exit Sub
            End If
            'Dim aid As String = DGVAllProfile.CurrentRow.Cells(10).Value.ToString
            If pAID > 0 Then
                Dim Amt_Ya As Double = ChangeNumber(lblAmount.Text) ' Dgv_ByOne.CurrentRow.Cells(5).Value.ToString)
                If Amt_Ya > 0 Then
                    Dim jsonObjectnew As New JObject()
                    jsonObjectnew("aid") = pAID.ToString
                    'jsonObjectnew("Amt_Ya") = Amt_Ya.ToString
                    jsonObjectnew("MeText") = "အကြွေးဆုံးသတ်မှတ်ခြင်း"
                    jsonObjectnew("RegAcNo") = RegAcNo
                    jsonObjectnew("RegKey") = RegKey
                    jsonObjectnew("LoginStore") = LoginStore
                    Dim jsonToSendnew As String = jsonObjectnew.ToString()
                    Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/SetCreditLoss", jsonToSendnew)
                    If responseDictnew.ContainsKey("message") Then
                        'If responseDictnew("std") = 0 Then
                        'End If
                        MsgBox(responseDictnew("message").ToString)
                    End If
                Else
                    MsgBox("အကြွေးဆုံးသတ်မှတ်ရန် ရရန်ရှိ ငွေမရှိပါ။")
                End If
            End If

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles btnCrdLoss.Click
        SetCreditLoss()
    End Sub
End Class
