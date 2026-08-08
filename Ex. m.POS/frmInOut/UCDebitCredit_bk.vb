Imports System.Data.Entity.Migrations
Imports System.Data.SQLite
Imports System.IO
Imports System.Security.Cryptography.X509Certificates
Imports System.Security.Policy
Imports System.Threading
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar
Imports Newtonsoft.Json.Linq

Public Class UCDebitCredit_bk
    Public Shared U As UCDebitCredit_bk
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
        If is_Consigment Then cboType.Items.Add("Consignment")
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
        DgvDesignForAll()
        DgvDesignByOne()
        DgvDesignByDueDate()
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
            pAID = 0
            pAID = DataGridView1.CurrentRow.Cells(3).Value
            txtFind.Text = DataGridView1.CurrentRow.Cells(0).Value
            txtFind.Focus()

        Catch ex As Exception
        End Try
        pnlAllSC.Visible = False
    End Sub
    Private Sub DataGridView1_KeyDown(sender As Object, e As KeyEventArgs) Handles DataGridView1.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Try
                    pAID = 0
                    pAID = DataGridView1.CurrentRow.Cells(3).Value
                    txtFind.Text = DataGridView1.CurrentRow.Cells(0).Value
                    txtFind.Focus()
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
            Case "Supplier", "Consignment"
                Select Case cboSearch.Text
                    Case "အမည်"
                        ' Dim sq As String = "Select  AID,SName,PhNo,Address From TblSProfile Where " & clm & " Like '" & v1 & "%' LIMIT 100"
                        If cboType.Text = "Supplier" Then
                            Find_List_All("Select  AID,SName as CName,PhNo,Address From TblSProfile Where  SName Like '" & txtFind.Text & "%' AND isConsign = 0 LIMIT 100")
                        Else
                            Find_List_All("Select  AID,SName as CName,PhNo,Address From TblSProfile Where  SName Like '" & txtFind.Text & "%' AND isConsign = 1 LIMIT 100")
                        End If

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
            Case "ဝန်ထမ်း"
                Select Case cboSearch.Text
                    Case "အမည်"
                        Find_List_All("Select  AID, CName,PhNo,Address From TblOProfile Where UPPER(CName) like UPPER('%" & txtFind.Text & "%')  and Type = 'Staff' order by CName")
                    Case "ဖုန်းနံပါတ်"
                        Find_List_All("Select  AID,CName,PhNo,Address From TblOProfile Where UPPER(PhNo) like UPPER('%" & txtFind.Text & "%')   and Type = 'Staff'  order by PhNo")
                    Case "လိပ်စာ"
                        Find_List_All("Select  AID,CName,PhNo,Address From TblOProfile Where UPPER(Address) like UPPER('%" & txtFind.Text & "%')   and Type = 'Staff'  order by Address")
                End Select
            Case "Other"
                Select Case cboSearch.Text
                    Case "အမည်"
                        Find_List_All("Select  AID, CName,PhNo,Address From TblOProfile Where UPPER(CName) like UPPER('%" & txtFind.Text & "%') and Type NOT IN ('Staff','Bank')  order by CName")
                    Case "ဖုန်းနံပါတ်"
                        Find_List_All("Select  AID,CName,PhNo,Address From TblOProfile Where UPPER(PhNo) like UPPER('%" & txtFind.Text & "%') and Type NOT IN ('Staff','Bank')   order by PhNo")
                    Case "လိပ်စာ"
                        Find_List_All("Select  AID,CName,PhNo,Address From TblOProfile Where UPPER(Address) like UPPER('%" & txtFind.Text & "%') and Type NOT IN ('Staff','Bank')   order by Address")
                End Select
            Case "Bank"
                Select Case cboSearch.Text
                    Case "အမည်"
                        Find_List_All("Select  AID, CName,PhNo,Address From TblOProfile Where UPPER(CName) like UPPER('%" & txtFind.Text & "%')   and Type = 'Bank'  order by CName")
                    Case "ဖုန်းနံပါတ်"
                        Find_List_All("Select  AID,CName,PhNo,Address From TblOProfile Where UPPER(PhNo) like UPPER('%" & txtFind.Text & "%')   and Type = 'Bank'  order by PhNo")
                    Case "လိပ်စာ"
                        Find_List_All("Select  AID,CName,PhNo,Address From TblOProfile Where UPPER(Address) like UPPER('%" & txtFind.Text & "%')   and Type = 'Bank'  order by Address")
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
        lblAmount.Text = ""
        Label4.Text = ""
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
                'If pAID = 0 Then
                '    MsgBox("Select customer!")
                '    Exit Sub
                'End If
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
    Private Async Sub Find_CustDeli_ByOne(ByVal d1 As String, ByVal d2 As String)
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
        Me.Cursor = Cursors.WaitCursor
        Dim api As ApiResult = Await PostJsonToApi_DT("Cash/Find_Profile_Details", jsonToSend)
        Me.Cursor = Cursors.Arrow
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

                    Dim TYa As Double = 0
                    Dim TPay As Double = 0
                    Dim rows As DataRow() = dt.Select(" Title = 'TYa'")
                    If rows.Count > 0 Then
                        TYa = rows(0).Item("Credit")
                    End If

                    Dim rows2 As DataRow() = dt.Select(" Title = 'TPay'")
                    If rows2.Count > 0 Then
                        TPay = rows2(0).Item("Credit")
                    End If

                    'Dim r3 As Double = dt.Compute("SUM(Paid)", " VNo = 'TYa'")
                    Try
                        If cboType.Text <> "Consignment" Then
                            Dim Rw As DataRow = dt.NewRow
                            Dim r1 As Double = GetSafeDouble(dt.Compute("SUM(Credit)", "VNo <> 'Hide'"))
                            Dim r2 As Double = GetSafeDouble(dt.Compute("SUM(Paid)", "VNo <> 'Hide'"))

                            Rw("Title") = "စုစုပေါင်း"
                            Rw("Credit") = Math.Round(r1, 2)
                            Rw("Paid") = Math.Round(r2, 2)
                            Rw("AID") = dt.Rows.Count
                            Rw("VNo") = ""
                            Rw("IDate") = Today.Date.ToString("yyyy-MM-dd")
                            Rw("About") = ""
                            Rw("p_AID") = 0
                            dt.Rows.Add(Rw)
                        End If
                    Catch ex As Exception

                    End Try
                    Dim dv As New DataView(dt)
                    dv.RowFilter = "VNo <> 'Hide'"
                    .DataSource = dv
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders

                    If cboType.Text = "Bank" Then
                        If TYa > 0 Then
                            Label4.Text = "စုစုပေါင်းပေးရန်ကျန်ငွေ"
                            lblAmount.Text = Tp(TYa)
                        End If
                        If TPay > 0 Then
                            Label4.Text = "စုစုပေါင်းရရန်ကျန်ငွေ"
                            lblAmount.Text = Tp(TPay)
                        End If

                    Else
                        If TYa > 0 Then
                            Label4.Text = "စုစုပေါင်းရရန်ကျန်ငွေ"
                            lblAmount.Text = Tp(TYa)
                        End If
                        If TPay > 0 Then
                            Label4.Text = "စုစုပေါင်းပေးရန်ကျန်ငွေ"
                            lblAmount.Text = Tp(TPay)
                        End If
                    End If

                End If
            End With
            'pnlOutBar.Width = Dgv_ByOne.Width
            Rpt_Print_Label = cboType.Text & " တစ်ဦးချင်း " & txtFind.Text
            Rpt_Print_Dgv = Dgv_ByOne
        Catch Ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("Error: " & Ex.Message)
        End Try
    End Sub
    Public Async Sub LoadAllProfile()
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("cboRptType") = cboType.Text
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("Cash/LoadAllProfile", jsonToSend) 'U_Type
            Me.Cursor = Cursors.Arrow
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
                    Dim r0 As Double = GetSafeDouble(dt.Compute("SUM(Amt_Ya)", ""))
                    Dim r3 As Double = GetSafeDouble(dt.Compute("SUM(Amt_Pay)", ""))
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

                    .Columns(11).Visible = False
                    If (r0 - r3) > 0 Then
                        Label4.Text = "စုစုပေါင်းရရန်ကျန်ငွေ"
                        lblAmount.Text = Tp((r0 - r3))
                    End If
                    If (r0 - r3) < 0 Then
                        Label4.Text = "စုစုပေါင်းပေးရန်ကျန်ငွေ"
                        lblAmount.Text = Tp(-1 * (r0 - r3))
                    End If

                    Select Case cboType.Text
                        Case "Other"
                            .Columns(11).Visible = True
                            .Columns(11).Width = 120
                        Case "Customer"
                            '.Columns(3).Visible = True
                            .Columns(4).Visible = True
                            .Columns(5).Visible = True
                            .Columns(9).Visible = is_PointUsed
                        Case "Supplier", "Consignment"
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

                            If (r0 - r3) > 0 Then
                                Label4.Text = "စုစုပေါင်းရရန်ကျန်ငွေ"
                                lblAmount.Text = Tp((r0 - r3))
                            End If
                            If (r0 - r3) < 0 Then
                                Label4.Text = "စုစုပေါင်းပေးရန်ကျန်ငွေ"
                                lblAmount.Text = Tp(-1 * (r0 - r3))
                            End If
                    End Select
                End If
            End With

            Rpt_Print_Label = cboType.Text & " အားလုံး"
            Rpt_Print_Dgv = DGV_AllProfile
        Catch ex As Exception

            MsgBox("Error: " & ex.Message)
        End Try
        DGV_AllProfile.Cursor = Cursors.Arrow
        Me.Cursor = Cursors.Arrow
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

        'DgvDesignForAll()

        DGV_AllProfile = Me.DGVAllProfile
        DGV_DueDate = Me.DGVDueDate
        DGV_Point = Me.DGVPoint
        Dgv_ByOne = Me.DgvByOne

        If x_VrInPoint = True Then
            DgvByOne.Columns(4).DefaultCellStyle.Format = "N2"
            DgvByOne.Columns(5).DefaultCellStyle.Format = "N2"
            DgvByOne.Columns(6).DefaultCellStyle.Format = "N2"
            DgvByOne.Columns(7).DefaultCellStyle.Format = "N2"

            'DGVAllProfile.Columns(5).DefaultCellStyle.Format = "N2"
            'DGVAllProfile.Columns(6).DefaultCellStyle.Format = "N2"
            'DGVAllProfile.Columns(7).DefaultCellStyle.Format = "N2"
            'DGVAllProfile.Columns(8).DefaultCellStyle.Format = "N2"
            'DGVAllProfile.Columns(9).DefaultCellStyle.Format = "N2"

            DgvDetails.Columns(4).DefaultCellStyle.Format = "N2"
        Else
            DgvByOne.Columns(4).DefaultCellStyle.Format = "N0"
            DgvByOne.Columns(5).DefaultCellStyle.Format = "N0"
            DgvByOne.Columns(6).DefaultCellStyle.Format = "N0"
            DgvByOne.Columns(7).DefaultCellStyle.Format = "N0"

            'DGVAllProfile.Columns(5).DefaultCellStyle.Format = "N0"
            'DGVAllProfile.Columns(6).DefaultCellStyle.Format = "N0"
            'DGVAllProfile.Columns(7).DefaultCellStyle.Format = "N0"
            'DGVAllProfile.Columns(8).DefaultCellStyle.Format = "N0"
            'DGVAllProfile.Columns(9).DefaultCellStyle.Format = "N0"

            DgvDetails.Columns(4).DefaultCellStyle.Format = "N0"
        End If

    End Sub

    Private Async Sub DgvByOne_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvByOne.CellDoubleClick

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
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("Cash/Get_CreditLedger_VrDetails", jsonToSend)
            Me.Cursor = Cursors.Arrow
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
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub

    Private Async Sub FindByDueDate(ByVal d1 As String, ByVal d2 As String)
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("CID") = pAID
            jsonObject("StartDate") = d1
            jsonObject("EndDate") = d2
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("Cash/FindByDueDate_2", jsonToSend)
            Me.Cursor = Cursors.Arrow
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
                    Label4.Text = "စုစုပေါင်း"
                    For i As Integer = 0 To DGV_DueDate.Rows.Count - 1 ' DGV_DueDate.Rows.Count - 1
                        If DGV_DueDate.Rows(i).Cells(7).Value.ToString = "1" And DGV_DueDate.Rows(i).Cells(5).Value.ToString <> "0 days" Then
                            DGV_DueDate.Rows(i).Cells(5).Style.BackColor = Color.Red
                            DGV_DueDate.Rows(i).Cells(5).Style.ForeColor = Color.White
                            If DGV_DueDate.Rows(i).Cells(5).Value >= 0 Then
                                DGV_DueDate.Rows(i).Cells(5).Value = DGV_DueDate.Rows(i).Cells(5).Value.ToString & " days over"
                            Else
                                DGV_DueDate.Rows(i).Cells(5).Value = CStr(-1 * DGV_DueDate.Rows(i).Cells(5).Value) & " days left"
                            End If
                            'Else
                            '                          --	THEN CAST(DATEDIFF(DAY,dD,GETDATE()) AS NVARCHAR) + ' days'
                            '--	ELSE CAST(DATEDIFF(DAY,ID,GETDATE()) AS NVARCHAR) + ' days ago'
                            '    DGV_DueDate.Rows(i).Cells(5).Style.ForeColor = Color.FromArgb(247, 247, 247)
                        Else
                            DGV_DueDate.Rows(i).Cells(5).Value = DGV_DueDate.Rows(i).Cells(5).Value.ToString & " days ago"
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
    Private Async Sub DGV_DueDate_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGVDueDate.CellDoubleClick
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
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("Cash/Get_CreditLedger_VrDetails", jsonToSend)
            Me.Cursor = Cursors.Arrow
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
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub
    Private Async Sub FindByPoint()
        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("pAID") = pAID
        Dim jsonToSend As String = jsonObject.ToString()
        Dim dt As DataTable
        Me.Cursor = Cursors.WaitCursor
        Dim api As ApiResult = Await PostJsonToApi_DT("Cash/Find_Cust_Point_History", jsonToSend)
        Me.Cursor = Cursors.Arrow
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
            Me.Cursor = Cursors.Arrow
            MsgBox("Error: " & Ex.Message)
        End Try
    End Sub
    Private Sub cboType_TextChanged(sender As Object, e As EventArgs) Handles cboType.TextChanged
        If cboType.Text = "Customer" Then
            ForCustomer()
        Else
            ForNotCustomer()
        End If
        cboSearch.SelectedIndex = 0
        lblAmount.Text = ""
        Label4.Text = ""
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

            If cboType.Text = "Customer" Or cboType.Text = "Delivery" Or cboType.Text = "Supplier" Or cboType.Text = "Consignment" Then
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
                    Dim result As DialogResult = MessageBox.Show("အကြွေးဆုံးသတ်မှတ်မည်!", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                    If result <> DialogResult.Yes Then
                        Exit Sub
                    End If

                    Dim jsonObjectnew As New JObject()
                    jsonObjectnew("aid") = pAID.ToString
                    'jsonObjectnew("Amt_Ya") = Amt_Ya.ToString
                    jsonObjectnew("MeText") = "အကြွေးဆုံးသတ်မှတ်ခြင်း"
                    jsonObjectnew("RegAcNo") = RegAcNo
                    jsonObjectnew("RegKey") = RegKey
                    jsonObjectnew("LoginStore") = LoginStore
                    Dim jsonToSendnew As String = jsonObjectnew.ToString()
                    Me.Cursor = Cursors.WaitCursor
                    Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/SetCreditLoss", jsonToSendnew)
                    Me.Cursor = Cursors.Arrow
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
            Me.Cursor = Cursors.Arrow
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles btnCrdLoss.Click
        SetCreditLoss()
    End Sub
    Private Sub DgvDesignForAll()
        DGVAllProfile.Columns.Clear()
        DGVAllProfile.AutoGenerateColumns = False
        DGVAllProfile.Columns.Add("ColNo", "စဉ်")
        DGVAllProfile.Columns.Add("ColName", "အမည်")
        DGVAllProfile.Columns.Add("ColPhNo", "ဖုန်းနံပါတ်")
        DGVAllProfile.Columns.Add("ColAddress", "လိပ်စာ")
        DGVAllProfile.Columns.Add("ColDivi", "မြို့ ၊ တိုင်း/ပြည်နယ်")
        DGVAllProfile.Columns.Add("ColLimit", "Limit")
        DGVAllProfile.Columns.Add("ColYaAmt", "ရရန်ရှိ")
        DGVAllProfile.Columns.Add("ColPayAmt", "ပေးရန်ရှိ")
        DGVAllProfile.Columns.Add("ColAID", "AID")
        DGVAllProfile.Columns.Add("ColPoint", "Point")
        DGVAllProfile.Columns.Add("ColRemark", "မှတ်ချက်")
        DGVAllProfile.Columns.Add("ColType", "Type")
        DGVAllProfile.Columns.Add("ColOpening", "Opening")
        DGVAllProfile.Columns.Add("ColProfile", "Profile")

        With DGVAllProfile.Columns
            .Item("ColNo").FillWeight = 3
            .Item("ColName").FillWeight = 20
            .Item("ColPhNo").FillWeight = 10
            .Item("ColAddress").FillWeight = 10
            .Item("ColDivi").FillWeight = 10
            .Item("ColLimit").FillWeight = 8
            .Item("ColYaAmt").FillWeight = 12
            .Item("ColPayAmt").FillWeight = 10
            .Item("ColPoint").FillWeight = 8
            .Item("ColRemark").FillWeight = 10
        End With

        DGVAllProfile.Columns.Item("ColAID").Visible = False
        DGVAllProfile.Columns.Item("ColType").Visible = False
        DGVAllProfile.Columns.Item("ColOpening").Visible = False
        DGVAllProfile.Columns.Item("ColProfile").Visible = False

        DGVAllProfile.Columns("ColNo").AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        DGVAllProfile.Columns("ColNo").Width = 40

        DGVAllProfile.Columns("ColNo").DisplayIndex = 0
        DGVAllProfile.Columns("ColName").DisplayIndex = 1
        DGVAllProfile.Columns("ColPhNo").DisplayIndex = 2
        DGVAllProfile.Columns("ColAddress").DisplayIndex = 3
        DGVAllProfile.Columns("ColDivi").DisplayIndex = 4
        DGVAllProfile.Columns("ColLimit").DisplayIndex = 5
        DGVAllProfile.Columns("ColYaAmt").DisplayIndex = 6
        DGVAllProfile.Columns("ColPayAmt").DisplayIndex = 7
        DGVAllProfile.Columns("ColPoint").DisplayIndex = 8
        DGVAllProfile.Columns("ColRemark").DisplayIndex = 9

        DGVAllProfile.DefaultCellStyle.Padding = New Padding(0)
        DGVAllProfile.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        DGVAllProfile.Columns("ColLimit").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")
        DGVAllProfile.Columns("ColYaAmt").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")
        DGVAllProfile.Columns("ColPayAmt").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")
        DGVAllProfile.Columns("ColPoint").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")

        DGVAllProfile.Columns("ColLimit").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        DGVAllProfile.Columns("ColYaAmt").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        DGVAllProfile.Columns("ColPayAmt").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        DGVAllProfile.Columns("ColPoint").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

        DGVAllProfile.DefaultCellStyle.WrapMode = DataGridViewTriState.True
        DGVAllProfile.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
    End Sub
    Private Sub DgvDesignByOne()
        DgvByOne.Columns.Clear()
        DgvByOne.AutoGenerateColumns = False
        DgvByOne.Columns.Add("ColNo", "စဉ်")
        DgvByOne.Columns.Add("ColDate", "ရက်စွဲ")
        DgvByOne.Columns.Add("ColTitle", "ခေါင်းစဉ်")
        DgvByOne.Columns.Add("ColAbout", "အကြောင်းအရာ")
        DgvByOne.Columns.Add("ColCredit", "အကြွေး")
        DgvByOne.Columns.Add("ColPaid", "ပေးငွေ")
        DgvByOne.Columns.Add("ColVNo", "VNo")
        DgvByOne.Columns.Add("ColAID", "pAID")

        With DgvByOne.Columns
            .Item("ColNo").FillWeight = 5
            .Item("ColDate").FillWeight = 20
            .Item("ColTitle").FillWeight = 20
            .Item("ColAbout").FillWeight = 25
            .Item("ColCredit").FillWeight = 15
            .Item("ColPaid").FillWeight = 15
            '.Item("ColVNo").FillWeight = 1
            '.Item("ColAID").FillWeight = 1

        End With

        DgvByOne.Columns.Item("ColVNo").Visible = False
        DgvByOne.Columns.Item("ColAID").Visible = False

        DgvByOne.Columns("ColNo").AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        DgvByOne.Columns("ColNo").Width = 40

        DgvByOne.Columns("ColNo").DisplayIndex = 0
        DgvByOne.Columns("ColDate").DisplayIndex = 1
        DgvByOne.Columns("ColTitle").DisplayIndex = 2
        DgvByOne.Columns("ColAbout").DisplayIndex = 3
        DgvByOne.Columns("ColCredit").DisplayIndex = 4
        DgvByOne.Columns("ColPaid").DisplayIndex = 5
        DgvByOne.Columns("ColVNo").DisplayIndex = 6
        DgvByOne.Columns("ColAID").DisplayIndex = 7

        DgvByOne.DefaultCellStyle.Padding = New Padding(0)
        DgvByOne.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        DgvByOne.Columns("ColCredit").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")
        DgvByOne.Columns("ColPaid").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")

        DgvByOne.Columns("ColCredit").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        DgvByOne.Columns("ColPaid").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

        DgvByOne.DefaultCellStyle.WrapMode = DataGridViewTriState.True
        DgvByOne.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
    End Sub

    Private Sub DgvDesignByDueDate()
        DGVDueDate.Columns.Clear()
        DGVDueDate.AutoGenerateColumns = False
        DGVDueDate.Columns.Add("Row", "စဉ်")
        DGVDueDate.Columns.Add("IDate", "ရက်စွဲ")
        DGVDueDate.Columns.Add("VNo", "ဘောင်ချာ")
        DGVDueDate.Columns.Add("CName", "Customer")
        DGVDueDate.Columns.Add("dueDay", "Due Date")
        DGVDueDate.Columns.Add("OverDueDays", "Overdue")
        DGVDueDate.Columns.Add("CID", "CID")
        DGVDueDate.Columns.Add("isDDay", "isDDay")
        With DGVDueDate.Columns
            .Item("Row").FillWeight = 5
            .Item("IDate").FillWeight = 20
            .Item("VNo").FillWeight = 20
            .Item("CName").FillWeight = 25
            .Item("dueDay").FillWeight = 15
            .Item("OverDueDays").FillWeight = 15
            '.Item("ColVNo").FillWeight = 1
            '.Item("ColAID").FillWeight = 1

        End With

        DGVDueDate.Columns.Item("CID").Visible = False
        DGVDueDate.Columns.Item("isDDay").Visible = False

        DGVDueDate.Columns("Row").AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        DGVDueDate.Columns("Row").Width = 40

        DGVDueDate.Columns("Row").DisplayIndex = 0
        DGVDueDate.Columns("IDate").DisplayIndex = 1
        DGVDueDate.Columns("VNo").DisplayIndex = 2
        DGVDueDate.Columns("CName").DisplayIndex = 3
        DGVDueDate.Columns("dueDay").DisplayIndex = 4
        DGVDueDate.Columns("OverDueDays").DisplayIndex = 5
        'DgvByOne.Columns("ColVNo").DisplayIndex = 6
        'DgvByOne.Columns("ColAID").DisplayIndex = 7

        DGVDueDate.DefaultCellStyle.Padding = New Padding(0)
        DGVDueDate.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        'DgvByOne.Columns("ColCredit").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")
        'DgvByOne.Columns("ColPaid").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")

        'DgvByOne.Columns("ColCredit").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        'DgvByOne.Columns("ColPaid").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

        DGVDueDate.DefaultCellStyle.WrapMode = DataGridViewTriState.True
        DGVDueDate.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        FrmDeperationRecord.ShowDialog()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        FrmCashAccountRecord.ShowDialog()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        FrmCashBookRecord.ShowDialog()
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        FrmCashBankAmountByDuration.ShowDialog()
    End Sub
End Class

