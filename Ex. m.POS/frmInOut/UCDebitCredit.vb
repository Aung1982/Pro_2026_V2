Imports System.Data.Entity.Migrations
Imports System.Data.SQLite
Imports System.IO
Imports System.Security.Cryptography.X509Certificates
Imports System.Security.Policy
Imports System.Threading
Imports Newtonsoft.Json.Linq

Public Class UCDebitCredit
    Public Shared U As UCDebitCredit
    Public Shared pAID As Integer
    Public Shared DGV_AllProfile As DataGridView
    Public Shared DGV_DueDate As DataGridView
    Public Shared DGV_Point As DataGridView
    Public Shared Dgv_ByOne, Dgv_Details As DataGridView
    Public Shared ByOneCrdLossKey As String
    Public Shared lbl_CrdLoss, lbl_VrNo, lbl_Amount, lbl_AmountTitle As Label
    Public Shared btn_CrdLoss As PictureBox
    Public Shared pnl_VouVr, pnl_All, pnl_UpperLabel As Panel
    Public Shared lbl_AllTitle, txt_AllAmount, lbl_SearchName As Label
    Public Shared SelectType_ As String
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
            .DefaultCellStyle.Font = Ft14
            .ColumnHeadersDefaultCellStyle.Font = Ft14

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
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft14
            .ColumnHeadersDefaultCellStyle.Font = Ft14
            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.Black

            .AlternatingRowsDefaultCellStyle.BackColor = Color.White ' Color.FromArgb(247, 247, 247) ' Color.WhiteSmoke

            .GridColor = Color.FromArgb(190, 190, 190)
            .DefaultCellStyle.BackColor = Color.White 'Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(250, 250, 250)  'Color.WhiteSmoke ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
            .RowTemplate.Height = 45
        End With
    End Sub
    'Private Sub Button1_Click(sender As Object, e As EventArgs)
    '    cboDate.SelectedIndex = 0
    'End Sub
    'Private Sub AddTitle()
    '    cboType.Items.Clear()
    '    cboType.Items.Add("Customer")
    '    cboType.Items.Add("Supplier")
    '    If is_Consigment Then cboType.Items.Add("Consignment")
    '    If is_Delivery Then cboType.Items.Add("Delivery")
    '    cboType.Items.Add("Other")
    '    cboType.Items.Add("ဝန်ထမ်း")
    '    cboType.Items.Add("Bank")
    'End Sub
    'Private Sub ForCustomer()
    '    cboSearch.Items.Clear()
    '    cboSearch.Items.Add("All")
    '    cboSearch.Items.Add("အမည်")
    '    cboSearch.Items.Add("Due Date")
    'End Sub
    'Private Sub ForNotCustomer()
    '    cboSearch.Items.Clear()
    '    cboSearch.Items.Add("All")
    '    cboSearch.Items.Add("အမည်")
    'End Sub
    Private Sub LoadTextFiles()
        Dim fl As String = Application.StartupPath & "\Division.txt"
        If System.IO.File.Exists(fl) Then
            Dim lines As String() = File.ReadAllLines(fl)
            FrmOpeningProfile.cboDivision.Items.Clear()
            FrmOpeningProfile.cboDivision.Items.AddRange(lines)
        End If
    End Sub
    Public Sub LoadIni()
        SelectType_ = ""
        DgvDesignForAll()
        DgvDesignByOne()
        DgvDesignByDueDate()
        ByOneCrdLossKey = ""
        'pnlAllSC.Visible = False
        'AddTitle()
        'cboDate.SelectedIndex = 0
        pAID = 0
        lbl_VrNo.Text = ""
        lbl_SearchName.Text = ""
        'pnlAllSC.Location = New Point(txtFind.Location.X, txtFind.Location.Y + 30)

        'MenuStrip1.Font = Ft11
        'MenuStrip1.ForeColor = Color.White
        'MenuStrip1.Items.Clear()
        'MenuStrip1.Items.Add("အကြွေးဆုံးသတ်မှတ်ရန်", Nothing, New EventHandler(AddressOf SetCreditLoss))
        'MenuStrip1.Items.Add("အကြွေးဆုံးသတ်မှတ်ထားခြင်းကို ပယ်ဖျက်ရန်", Nothing, New EventHandler(AddressOf RemoveDB))
        'MenuStrip1.Hide()

        lbl_CrdLoss.Visible = False
        btn_CrdLoss.Visible = False

        DGV_AllProfile.Visible = True
        DGV_DueDate.Visible = False
        DGV_Point.Visible = False
        Dgv_ByOne.Visible = False

        'txtFind.Visible = False
        'Button15.Visible = False
        'pnlDate.Visible = False
        'btnAll.Visible = True
        'cboType.SelectedIndex = 0
        'cboSearch.SelectedIndex = 0
        DgvDetails.DataSource = Nothing
        lblVrNo.Text = ""
        LoadTextFiles()

        'Dim orgWdt As Integer = Me.Width - 1115
        'DGV_AllProfile.Width = 705 + orgWdt + pnlVr.Width
        'DGV_DueDate.Width = 705 + orgWdt + pnlVr.Width
        'DGV_Point.Width = 705 + orgWdt + pnlVr.Width
        pnl_UpperLabel.Visible = False
        pnl_VouVr.Visible = False
        pnl_All.Visible = True

        'pnl_VouVr = Me.pnlVouVr
        'pnl_All = Me.pnlAll
        'lbl_AllTitle = Me.lblAllTitle
        'txt_AllAmount = Me.txtAllAmount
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
    'Private Sub DataGridView1_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellDoubleClick
    '    Try
    '        pAID = 0
    '        pAID = DataGridView1.CurrentRow.Cells(3).Value
    '        txtFind.Text = DataGridView1.CurrentRow.Cells(0).Value
    '        txtFind.Focus()
    '    Catch ex As Exception
    '    End Try
    '    pnlAllSC.Visible = False
    'End Sub

    'Private Sub DataGridView1_KeyDown(sender As Object, e As KeyEventArgs) Handles DataGridView1.KeyDown
    '    Select Case e.KeyData
    '        Case Keys.Enter
    '            Try
    '                pAID = 0
    '                pAID = DataGridView1.CurrentRow.Cells(3).Value
    '                txtFind.Text = DataGridView1.CurrentRow.Cells(0).Value
    '                txtFind.Focus()
    '            Catch ex As Exception
    '            End Try
    '            pnlAllSC.Visible = False
    '        Case Keys.Up
    '            If pnlAllSC.Visible = True And DataGridView1.RowCount > 1 And DataGridView1.CurrentRow.Index = 0 Then
    '                txtFind.Focus()
    '            End If
    '    End Select
    'End Sub
    'Private Sub txtSCAll_KeyDown(sender As Object, e As KeyEventArgs)
    '    Select Case e.KeyData
    '        Case Keys.Down
    '            If pnlAllSC.Visible = True And DataGridView1.RowCount > 1 Then
    '                DataGridView1.Focus()
    '                DataGridView1.Rows(0).Selected = True
    '            End If
    '        Case Keys.Enter
    '            pnlAllSC.Visible = False

    '    End Select
    'End Sub
    'Private Sub txtSCAll_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)

    '    If txtFind.Text = "" Then
    '        pnlAllSC.Visible = False
    '        Exit Sub
    '    End If
    '    If cboSearch.Text = "All" Then
    '        pnlAllSC.Visible = False
    '        Exit Sub
    '    End If
    '    pnlAllSC.Visible = True
    '    Select Case cboType.Text
    '        Case "Customer"
    '            Select Case cboSearch.Text
    '                Case "အမည်", "Due Date"
    '                    Find_List_All("Select  AID,CName,PhNo,Address From TblCProfile Where UPPER(CName) like UPPER('%" & txtFind.Text & "%')  order by CName")
    '                Case "ဖုန်းနံပါတ်"
    '                    Find_List_All("Select  AID,CName,PhNo,Address From TblCProfile Where UPPER(PhNo) like UPPER('%" & txtFind.Text & "%')  order by PhNo")
    '                Case "လိပ်စာ"
    '                    Find_List_All("Select  AID,CName,PhNo,Address From TblCProfile Where UPPER(Address) like UPPER('%" & txtFind.Text & "%')  order by Address")
    '                Case "မြို့အမည်"
    '                    Find_List_All("Select  AID,CName,PhNo,Address From TblCProfile Where UPPER(Town) like UPPER('%" & txtFind.Text & "%')  order by Town")
    '            End Select
    '        Case "Supplier", "Consignment"
    '            Select Case cboSearch.Text
    '                Case "အမည်"
    '                    ' Dim sq As String = "Select  AID,SName,PhNo,Address From TblSProfile Where " & clm & " Like '" & v1 & "%' LIMIT 100"
    '                    If cboType.Text = "Supplier" Then
    '                        Find_List_All("Select  AID,SName as CName,PhNo,Address From TblSProfile Where  SName Like '" & txtFind.Text & "%' AND isConsign = 0 LIMIT 100")
    '                    Else
    '                        Find_List_All("Select  AID,SName as CName,PhNo,Address From TblSProfile Where  SName Like '" & txtFind.Text & "%' AND isConsign = 1 LIMIT 100")
    '                    End If

    '                    'Case "ဖုန်းနံပါတ်"
    '                    '    Find_List_Sup_All(txtFindBySelect.Text, "PhNo")
    '                    'Case "လိပ်စာ"
    '                    '    Find_List_Sup_All(txtFindBySelect.Text, "Address")
    '                    'Case "မြို့အမည်"
    '                    '    Find_List_Sup_All(txtFindBySelect.Text, "Town")
    '            End Select
    '        Case "Delivery"
    '            'ဒီနေရာက စရန်
    '            Select Case cboSearch.Text
    '                Case "အမည်"
    '                    Find_List_All("Select  AID,DName as CName,PhNo,Address From TblDProfile Where UPPER(DName) like UPPER('%" & txtFind.Text & "%')  order by DName")
    '                Case "ဖုန်းနံပါတ်"
    '                    Find_List_All("Select  AID,DName as CName,PhNo,Address From TblDProfile Where UPPER(PhNo) like UPPER('%" & txtFind.Text & "%')  order by PhNo")
    '                Case "လိပ်စာ"
    '                    Find_List_All("Select  AID,DName as CName,PhNo,Address From TblDProfile Where UPPER(Address) like UPPER('%" & txtFind.Text & "%')  order by Address")
    '            End Select
    '        Case "ဝန်ထမ်း"
    '            Select Case cboSearch.Text
    '                Case "အမည်"
    '                    Find_List_All("Select  AID, CName,PhNo,Address From TblOProfile Where UPPER(CName) like UPPER('%" & txtFind.Text & "%')  and Type = 'Staff' order by CName")
    '                Case "ဖုန်းနံပါတ်"
    '                    Find_List_All("Select  AID,CName,PhNo,Address From TblOProfile Where UPPER(PhNo) like UPPER('%" & txtFind.Text & "%')   and Type = 'Staff'  order by PhNo")
    '                Case "လိပ်စာ"
    '                    Find_List_All("Select  AID,CName,PhNo,Address From TblOProfile Where UPPER(Address) like UPPER('%" & txtFind.Text & "%')   and Type = 'Staff'  order by Address")
    '            End Select
    '        Case "Other"
    '            Select Case cboSearch.Text
    '                Case "အမည်"
    '                    Find_List_All("Select  AID, CName,PhNo,Address From TblOProfile Where UPPER(CName) like UPPER('%" & txtFind.Text & "%') and Type NOT IN ('Staff','Bank')  order by CName")
    '                Case "ဖုန်းနံပါတ်"
    '                    Find_List_All("Select  AID,CName,PhNo,Address From TblOProfile Where UPPER(PhNo) like UPPER('%" & txtFind.Text & "%') and Type NOT IN ('Staff','Bank')   order by PhNo")
    '                Case "လိပ်စာ"
    '                    Find_List_All("Select  AID,CName,PhNo,Address From TblOProfile Where UPPER(Address) like UPPER('%" & txtFind.Text & "%') and Type NOT IN ('Staff','Bank')   order by Address")
    '            End Select
    '        Case "Bank"
    '            Select Case cboSearch.Text
    '                Case "အမည်"
    '                    Find_List_All("Select  AID, CName,PhNo,Address From TblOProfile Where UPPER(CName) like UPPER('%" & txtFind.Text & "%')   and Type = 'Bank'  order by CName")
    '                Case "ဖုန်းနံပါတ်"
    '                    Find_List_All("Select  AID,CName,PhNo,Address From TblOProfile Where UPPER(PhNo) like UPPER('%" & txtFind.Text & "%')   and Type = 'Bank'  order by PhNo")
    '                Case "လိပ်စာ"
    '                    Find_List_All("Select  AID,CName,PhNo,Address From TblOProfile Where UPPER(Address) like UPPER('%" & txtFind.Text & "%')   and Type = 'Bank'  order by Address")
    '            End Select
    '    End Select

    'End Sub
    'Private Sub Find_List_All(ByVal v1 As String)
    '    Try
    '        DataGridView1.Rows.Clear()
    '        Dim ds As New DataSet
    '        ds = New DataSet()
    '        Dim da As SQLiteDataAdapter
    '        da = New SQLiteDataAdapter(v1, con_off)
    '        da.Fill(ds, "A")
    '        If ds.Tables("A").Rows().Count > 0 Then
    '            For j As Integer = 0 To ds.Tables("A").Rows().Count - 1
    '                DataGridView1.Rows.Add()
    '                With ds.Tables("A").Rows(j)
    '                    DataGridView1.Rows(j).Cells(0).Value = .Item("CName").ToString
    '                    DataGridView1.Rows(j).Cells(1).Value = .Item("PhNo").ToString
    '                    DataGridView1.Rows(j).Cells(2).Value = .Item("Address").ToString
    '                    DataGridView1.Rows(j).Cells(3).Value = .Item("AID")
    '                    DataGridView1.Rows(j).Height = 25
    '                End With
    '            Next
    '        Else
    '            pnlAllSC.Visible = False
    '        End If
    '    Catch ex As Exception
    '        MsgBox("Error : " & ex.Message)
    '    End Try
    'End Sub
    'Private Sub cboDate_TextChanged(sender As Object, e As EventArgs)
    '    If cboDate.Text = "Custom" Then
    '        txtSDate.Visible = True
    '        txtEDate.Visible = True
    '        cboDate.Visible = False
    '    Else
    '        txtSDate.Visible = False
    '        txtEDate.Visible = False
    '        cboDate.Visible = True
    '    End If
    'End Sub
    Public Sub FindDataByPoint(ByVal s_AID As Integer)
        pnl_UpperLabel.Visible = False
        pnl_VouVr.Visible = False
        pnl_All.Visible = True

        lbl_CrdLoss.Visible = False
        btn_CrdLoss.Visible = False
        ByOneCrdLossKey = ""
        pAID = 0
        Dgv_Details.DataSource = Nothing
        lbl_VrNo.Text = ""
        If SelectType_ = "" Then
            MsgBox("Select Profile!")
            Exit Sub
        End If
        lbl_Amount.Text = ""
        lbl_AmountTitle.Text = ""

        If SelectType_ <> "Customer" Then
            MsgBox("Customer ကိုသာလျင် Point ကို ရှာနိုင်သည်။")
            Exit Sub
        End If
        If s_AID = 0 Then
            MsgBox("Select customer!")
            Exit Sub
        End If
        DGV_AllProfile.Visible = False
        DGV_DueDate.Visible = False
        DGV_Point.Visible = True
        Dgv_ByOne.Visible = False

        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("pAID") = s_AID
        Dim jsonToSend As String = jsonObject.ToString()
        Dim dt As DataTable
        Me.Cursor = Cursors.WaitCursor
        Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Cash/Find_Cust_Point_History", jsonToSend)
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
            lbl_Amount.Text = Tp(0)
            Rpt_Print_Label = SelectType_ & " တစ်ဦးချင်း Point History"
            Rpt_Print_Dgv = DGV_Point
        Catch Ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("Error: " & Ex.Message)
        End Try
    End Sub
    Public Sub FindDataByName(ByVal stDate As String, ByVal edDate As String, ByVal s_AID As Integer, ByVal serchName As String)
        pnl_UpperLabel.Visible = True
        pnl_VouVr.Visible = True
        pnl_All.Visible = False

        lbl_CrdLoss.Visible = False
        btn_CrdLoss.Visible = False
        ByOneCrdLossKey = ""
        pAID = 0
        Dgv_Details.DataSource = Nothing
        lbl_VrNo.Text = ""
        If SelectType_ = "" Then
            MsgBox("Select Profile!")
            Exit Sub
        End If
        lbl_Amount.Text = ""
        lbl_AmountTitle.Text = ""
        lbl_SearchName.Text = ""
        ByOneCrdLossKey = SelectType_ ' cboType.Text
        pAID = s_AID
        DGV_AllProfile.Visible = False
        DGV_DueDate.Visible = False
        DGV_Point.Visible = False
        Dgv_ByOne.Visible = True
        If s_AID = 0 Then
            MsgBox("Select profile!")
            Exit Sub
        End If
        If SelectType_ = "Customer" Or SelectType_ = "Delivery" Then
            lbl_CrdLoss.Visible = True
            btn_CrdLoss.Visible = True
        Else
            lbl_CrdLoss.Visible = False
            btn_CrdLoss.Visible = False
        End If

        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("pAID") = s_AID ' pAID
        jsonObject("txtSDate") = stDate
        jsonObject("txtEDate") = edDate
        jsonObject("cboRptType") = SelectType_ 'cboType.Text
        Dim jsonToSend As String = jsonObject.ToString()
        Dim dt As DataTable
        Me.Cursor = Cursors.WaitCursor
        Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Cash/Find_Profile_Details", jsonToSend)
        Me.Cursor = Cursors.Arrow
        If api.Success Then
            dt = api.Table
        Else
            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
            Exit Sub
        End If
        Try
            '================
            Dim TYa As Double = 0
            Dim TPay As Double = 0
            Dim r1 As Double = 0 ' GetSafeDouble(dt.Compute("SUM(Credit)", "VNo <> 'Hide'"))
            Dim r2 As Double = 0 'GetSafeDouble(dt.Compute("SUM(Paid)", "VNo <> 'Hide'"))
            Dim p As Integer = 0
            Dgv_ByOne.Rows.Clear()
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                For j As Integer = 0 To dt.Rows().Count - 1
                    With dt.Rows(j)
                        If .Item("VNo").ToString <> "Hide" Then
                            Dgv_ByOne.Rows.Add()
                            Dgv_ByOne.Rows(p).Cells(0).Value = .Item("AID").ToString
                            Dgv_ByOne.Rows(p).Cells(1).Value = .Item("IDate")
                            Dgv_ByOne.Rows(p).Cells(2).Value = .Item("Title").ToString
                            Dgv_ByOne.Rows(p).Cells(3).Value = .Item("About").ToString
                            Dgv_ByOne.Rows(p).Cells(4).Value = .Item("Credit").ToString
                            Dgv_ByOne.Rows(p).Cells(5).Value = .Item("Paid").ToString
                            Dgv_ByOne.Rows(p).Cells(6).Value = .Item("VNo").ToString
                            Dgv_ByOne.Rows(p).Cells(7).Value = .Item("p_AID").ToString
                            p += 1
                        End If

                        If .Item("Title").ToString = "TYa" Then TYa += .Item("Credit")
                        If .Item("Title").ToString = "TPay" Then TPay += .Item("Credit")
                        If SelectType_ <> "Consignment" Then
                            If .Item("VNo").ToString <> "Hide" Then r1 += .Item("Credit")
                            If .Item("VNo").ToString <> "Hide" Then r2 += .Item("Paid")
                        End If
                    End With
                Next

                If SelectType_ <> "Consignment" Then
                    Dim k As Integer = dt.Rows().Count - 1
                    Dgv_ByOne.Rows.Add()
                    Dgv_ByOne.Rows(k).Cells(0).Value = ""
                    Dgv_ByOne.Rows(k).Cells(1).Value = Today.Date.ToString("yyyy-MM-dd")
                    Dgv_ByOne.Rows(k).Cells(2).Value = "စုစုပေါင်း"
                    Dgv_ByOne.Rows(k).Cells(3).Value = ""
                    Dgv_ByOne.Rows(k).Cells(4).Value = Math.Round(r1, 2)
                    Dgv_ByOne.Rows(k).Cells(5).Value = Math.Round(r2, 2)
                    Dgv_ByOne.Rows(k).Cells(6).Value = ""
                    Dgv_ByOne.Rows(k).Cells(7).Value = 0
                End If
            End If
            lbl_SearchName.Text = serchName
            If SelectType_ = "Bank" Then
                If TYa > 0 Then
                    lbl_AmountTitle.Text = "စုစုပေါင်းပေးရန်ကျန်ငွေ"
                    lbl_Amount.Text = Tp(TYa)
                End If
                If TPay > 0 Then
                    lbl_AmountTitle.Text = "စုစုပေါင်းရရန်ကျန်ငွေ"
                    lbl_Amount.Text = Tp(TPay)
                End If

            Else
                If TYa > 0 Then
                    lbl_AmountTitle.Text = "စုစုပေါင်းရရန်ကျန်ငွေ"
                    lbl_Amount.Text = Tp(TYa)
                End If
                If TPay > 0 Then
                    lbl_AmountTitle.Text = "စုစုပေါင်းပေးရန်ကျန်ငွေ"
                    lbl_Amount.Text = Tp(TPay)
                End If
            End If
            Rpt_Print_Label = SelectType_ & " တစ်ဦးချင်း " & serchName ' txtFind.Text
            Rpt_Print_Dgv = Dgv_ByOne
        Catch Ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("Error: " & Ex.Message)
        End Try
    End Sub
    '===============
    'With Dgv_ByOne
    '            .DataSource = Nothing
    '            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
    '                .AutoGenerateColumns = False
    '                .ColumnCount = 8
    '                .Columns(0).DataPropertyName = "AID"
    '                .Columns(1).DataPropertyName = "IDate"
    '                .Columns(2).DataPropertyName = "Title"
    '                .Columns(3).DataPropertyName = "About"
    '                .Columns(4).DataPropertyName = "Credit"
    '                .Columns(5).DataPropertyName = "Paid"
    '                .Columns(6).DataPropertyName = "VNo"
    '                .Columns(7).DataPropertyName = "p_AID"

    '                'Dim TYa As Double = 0
    '                'Dim TPay As Double = 0
    '                'Dim rows As DataRow() = dt.Select(" Title = 'TYa'")
    '                'If rows.Count > 0 Then
    '                '    TYa = rows(0).Item("Credit")
    '                'End If

    '                'Dim rows2 As DataRow() = dt.Select(" Title = 'TPay'")
    '                'If rows2.Count > 0 Then
    '                '    TPay = rows2(0).Item("Credit")
    '                'End If
    '                'Try
    '                '    If Type_ <> "Consignment" Then
    '                '        Dim Rw As DataRow = dt.NewRow
    '                '        Dim r1 As Double = GetSafeDouble(dt.Compute("SUM(Credit)", "VNo <> 'Hide'"))
    '                '        Dim r2 As Double = GetSafeDouble(dt.Compute("SUM(Paid)", "VNo <> 'Hide'"))

    '                '        Rw("Title") = "စုစုပေါင်း"
    '                '        Rw("Credit") = Math.Round(r1, 2)
    '                '        Rw("Paid") = Math.Round(r2, 2)
    '                '        Rw("AID") = dt.Rows.Count
    '                '        Rw("VNo") = ""
    '                '        Rw("IDate") = Today.Date.ToString("yyyy-MM-dd")
    '                '        Rw("About") = ""
    '                '        Rw("p_AID") = 0
    '                '        dt.Rows.Add(Rw)
    '                '    End If
    '                'Catch ex As Exception

    '                'End Try
    '                Dim dv As New DataView(dt)
    '                dv.RowFilter = "VNo <> 'Hide'"
    '                .DataSource = dv
    '                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders

    '                If Type_ = "Bank" Then
    '                    If TYa > 0 Then
    '                        lbl_AmountTitle.Text = "စုစုပေါင်းပေးရန်ကျန်ငွေ"
    '                        lbl_Amount.Text = Tp(TYa)
    '                    End If
    '                    If TPay > 0 Then
    '                        lbl_AmountTitle.Text = "စုစုပေါင်းရရန်ကျန်ငွေ"
    '                        lbl_Amount.Text = Tp(TPay)
    '                    End If

    '                Else
    '                    If TYa > 0 Then
    '                        lbl_AmountTitle.Text = "စုစုပေါင်းရရန်ကျန်ငွေ"
    '                        lbl_Amount.Text = Tp(TYa)
    '                    End If
    '                    If TPay > 0 Then
    '                        lbl_AmountTitle.Text = "စုစုပေါင်းပေးရန်ကျန်ငွေ"
    '                        lbl_Amount.Text = Tp(TPay)
    '                    End If
    '                End If
    '            End If
    '        End With

    Public Sub FindDataByDueDate(ByVal stDate As String, ByVal edDate As String, ByVal s_AID As Integer, ByVal serchName As String)
        pnl_VouVr.Visible = True
        pnl_All.Visible = False

        lbl_CrdLoss.Visible = False
        btn_CrdLoss.Visible = False
        ByOneCrdLossKey = ""
        pAID = 0
        Dgv_Details.DataSource = Nothing
        lbl_VrNo.Text = ""
        If SelectType_ = "" Then
            MsgBox("Select Profile!")
            Exit Sub
        End If
        lbl_Amount.Text = ""
        lbl_AmountTitle.Text = ""
        lbl_SearchName.Text = ""
        If SelectType_ <> "Customer" Then
            MsgBox("Customer ကိုသာလျင် due date ဖြင့် ရှာနိုင်သည်။")
            Exit Sub
        End If
        DGV_AllProfile.Visible = False
        DGV_DueDate.Visible = True
        DGV_Point.Visible = False
        Dgv_ByOne.Visible = False
        'FindByDueDate(stDate, edDate)
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("CID") = s_AID ' pAID
            jsonObject("StartDate") = stDate
            jsonObject("EndDate") = edDate
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Cash/FindByDueDate_2", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            Dim r5 As Double = 0
            DGV_DueDate.Rows.Clear()
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                For j As Integer = 0 To dt.Rows().Count - 1
                    With dt.Rows(j)
                        DGV_DueDate.Rows.Add()
                        DGV_DueDate.Rows(j).Cells(0).Value = .Item("Row").ToString
                        DGV_DueDate.Rows(j).Cells(1).Value = .Item("IDate")
                        DGV_DueDate.Rows(j).Cells(2).Value = .Item("VNo").ToString
                        DGV_DueDate.Rows(j).Cells(3).Value = .Item("CName").ToString
                        DGV_DueDate.Rows(j).Cells(4).Value = .Item("dueDay").ToString
                        DGV_DueDate.Rows(j).Cells(5).Value = .Item("OverDueDays")
                        DGV_DueDate.Rows(j).Cells(6).Value = .Item("CID").ToString
                        DGV_DueDate.Rows(j).Cells(7).Value = .Item("isDDay").ToString
                        '===================
                        If .Item("isDDay").ToString = "1" And .Item("OverDueDays").ToString <> "0 days" Then
                            DGV_DueDate.Rows(j).Cells(5).Style.BackColor = Color.Red
                            DGV_DueDate.Rows(j).Cells(5).Style.ForeColor = Color.White
                            If ChangeNumber(.Item("OverDueDays").ToString) >= 0 Then
                                DGV_DueDate.Rows(j).Cells(5).Value = .Item("OverDueDays").ToString & " days over"
                            Else
                                DGV_DueDate.Rows(j).Cells(5).Value = CStr(-1 * ChangeNumber(.Item("OverDueDays").ToString)) & " days left"
                            End If
                        Else
                            DGV_DueDate.Rows(j).Cells(5).Value = .Item("OverDueDays").ToString & " days ago"
                        End If
                        '===================
                        r5 += .Item("BlcAmt")
                    End With
                Next
                lbl_Amount.Text = Tp(r5)
                lbl_AmountTitle.Text = "စုစုပေါင်း"
                lbl_SearchName.Text = serchName
            End If
            Rpt_Print_Label = "Customer Sale Due Date (" & serchName & ")"
            Rpt_Print_Dgv = DGV_DueDate
            Me.Cursor = Cursors.Arrow
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub

    'With DGV_DueDate
    '    .Visible = True
    '    .DataSource = Nothing
    '    If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
    '        .AutoGenerateColumns = False
    '        .ColumnCount = 8
    '        .Columns(0).DataPropertyName = "Row"
    '        .Columns(1).DataPropertyName = "IDate"
    '        .Columns(2).DataPropertyName = "VNo"
    '        .Columns(3).DataPropertyName = "CName"
    '        .Columns(4).DataPropertyName = "dueDay"
    '        .Columns(5).DataPropertyName = "OverDueDays"
    '        .Columns(6).DataPropertyName = "CID"
    '        .Columns(7).DataPropertyName = "isDDay"
    '        .Columns(6).Visible = False
    '        .Columns(7).Visible = False
    '        Dim r5 As Double = dt.Compute("SUM(BlcAmt)", "")
    '        .DataSource = dt

    '        .DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '        .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
    '        lbl_Amount.Text = Tp(r5)
    '        lbl_AmountTitle.Text = "စုစုပေါင်း"
    '        lbl_SearchName.Text = serchName
    '        For i As Integer = 0 To DGV_DueDate.Rows.Count - 1
    '            If DGV_DueDate.Rows(i).Cells(7).Value.ToString = "1" And DGV_DueDate.Rows(i).Cells(5).Value.ToString <> "0 days" Then
    '                DGV_DueDate.Rows(i).Cells(5).Style.BackColor = Color.Red
    '                DGV_DueDate.Rows(i).Cells(5).Style.ForeColor = Color.White
    '                If DGV_DueDate.Rows(i).Cells(5).Value >= 0 Then
    '                    DGV_DueDate.Rows(i).Cells(5).Value = DGV_DueDate.Rows(i).Cells(5).Value.ToString & " days over"
    '                Else
    '                    DGV_DueDate.Rows(i).Cells(5).Value = CStr(-1 * DGV_DueDate.Rows(i).Cells(5).Value) & " days left"
    '                End If
    '            Else
    '                DGV_DueDate.Rows(i).Cells(5).Value = DGV_DueDate.Rows(i).Cells(5).Value.ToString & " days ago"
    '            End If
    '        Next
    '    End If
    'End With

    Public Sub FindDataByAll(ByVal lvl As String, ByVal isBalance As Integer)
        pnl_UpperLabel.Visible = False
        pnl_VouVr.Visible = False
        pnl_All.Visible = True

        lbl_CrdLoss.Visible = False
        btn_CrdLoss.Visible = False
        ByOneCrdLossKey = ""
        pAID = 0
        Dgv_Details.DataSource = Nothing
        lbl_VrNo.Text = ""
        If SelectType_ = "" Then
            MsgBox("Select Profile!")
            Exit Sub
        End If
        txt_AllAmount.Text = ""
        lbl_AllTitle.Text = ""

        DGV_AllProfile.Visible = True
        DGV_DueDate.Visible = False
        DGV_Point.Visible = False
        Dgv_ByOne.Visible = False
        '====================New Adding
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("cboRptType") = SelectType_ 'cboType.Text
            jsonObject("level") = lvl
            jsonObject("isBalance") = isBalance
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Cash/LoadAllProfile", jsonToSend) 'U_Type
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
                    txt_AllAmount.Text = Tp(r0 - r3)
                    'If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft14b
                    .Columns(3).Visible = False
                    .Columns(4).Visible = False
                    .Columns(5).Visible = False
                    .Columns(9).Visible = False
                    .Columns(10).Visible = False
                    .Columns(11).Visible = False
                    If (r0 - r3) > 0 Then
                        lbl_AllTitle.Text = "စုစုပေါင်းရရန်ကျန်ငွေ"
                        txt_AllAmount.Text = Tp((r0 - r3))
                    End If
                    If (r0 - r3) < 0 Then
                        lbl_AllTitle.Text = "စုစုပေါင်းပေးရန်ကျန်ငွေ"
                        txt_AllAmount.Text = Tp(-1 * (r0 - r3))
                    End If

                    Select Case SelectType_'cboType.Text
                        Case "Other"
                            .Columns(11).Visible = True
                            .Columns(11).Width = 120
                        Case "Customer"
                            .Columns(4).Visible = True
                            .Columns(5).Visible = True
                            .Columns(9).Visible = is_PointUsed
                        Case "Supplier", "Consignment"
                            .Columns(4).Visible = True
                            If (r0 - r3) > 0 Then
                                lbl_AllTitle.Text = "စုစုပေါင်းရရန်ကျန်ငွေ"
                                txt_AllAmount.Text = Tp((r0 - r3))
                            End If
                            If (r0 - r3) < 0 Then
                                lbl_AllTitle.Text = "စုစုပေါင်းပေးရန်ကျန်ငွေ"
                                txt_AllAmount.Text = Tp(-1 * (r0 - r3))
                            End If
                    End Select
                End If
            End With

            Rpt_Print_Label = SelectType_ & " အားလုံး" ' cboType.Text & " အားလုံး"
            Rpt_Print_Dgv = DGV_AllProfile
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
        DGV_AllProfile.Cursor = Cursors.Arrow
        Me.Cursor = Cursors.Arrow
        '====================End Adding
    End Sub
    'Private Sub Button15_Click(sender As Object, e As EventArgs)
    '    lbl_CrdLoss.Visible = False
    '    btn_CrdLoss.Visible = False
    '    ByOneCrdLossKey = ""
    '    Dgv_Details.DataSource = Nothing
    '    lbl_VrNo.Text = ""
    '    If cboType.Text = "" Then
    '        MsgBox("Select Profile!")
    '        Exit Sub
    '    End If
    '    lbl_Amount.Text = ""
    '    lbl_AmountTitle.Text = ""
    '    Dim stDate As String = ""
    '    Dim edDate As String = ""
    '    Select Case cboDate.Text
    '        Case "All"
    '            Dim sd As Date = New Date(2000, 1, 1)
    '            stDate = sd.ToString("yyyy-MM-dd")
    '            edDate = Today.ToString("yyyy-MM-dd")
    '        Case "Today"
    '            stDate = Today.ToString("yyyy-MM-dd")
    '            edDate = Today.ToString("yyyy-MM-dd")
    '        Case "This Week"
    '            Dim today As Date = Date.Today

    '            Dim dow As Integer = CInt(today.DayOfWeek)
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
    '            stDate = mth.ToString("yyyy-MM-dd")
    '            edDate = mth.AddMonths(1).AddDays(-1).ToString("yyyy-MM-dd")
    '        Case "Custom"
    '            stDate = txtSDate.Value.ToString("yyyy-MM-dd")
    '            edDate = txtEDate.Value.ToString("yyyy-MM-dd")
    '    End Select

    '    Select Case cboSearch.Text
    '        Case "All"
    '            DGV_AllProfile.Visible = True
    '            DGV_DueDate.Visible = False
    '            DGV_Point.Visible = False
    '            Dgv_ByOne.Visible = False
    '            'LoadAllProfile()
    '            pAID = 0
    '            txtFind.Text = ""
    '        Case "အမည်"
    '            'တစ်ဦးချင်း
    '            ByOneCrdLossKey = cboType.Text
    '            DGV_AllProfile.Visible = False
    '            DGV_DueDate.Visible = False
    '            DGV_Point.Visible = False
    '            Dgv_ByOne.Visible = True
    '            If pAID = 0 Then
    '                MsgBox("Select profile!")
    '                Exit Sub
    '            End If
    '            Find_CustDeli_ByOne(stDate, edDate)
    '            'pAID = 0
    '            'txtFind.Text = ""
    '        Case "Due Date"
    '            If cboType.Text <> "Customer" Then
    '                MsgBox("Customer ကိုသာလျင် due date ဖြင့် ရှာနိုင်သည်။")
    '                Exit Sub
    '            End If
    '            'If pAID = 0 Then
    '            '    MsgBox("Select customer!")
    '            '    Exit Sub
    '            'End If
    '            DGV_AllProfile.Visible = False
    '            DGV_DueDate.Visible = True
    '            DGV_Point.Visible = False
    '            Dgv_ByOne.Visible = False
    '            'FindByDueDate(stDate, edDate)
    '            'pAID = 0
    '            'txtFind.Text = ""
    '        Case "Point History"
    '            If cboType.Text <> "Customer" Then
    '                MsgBox("Customer ကိုသာလျင် Point ကို ရှာနိုင်သည်။")
    '                Exit Sub
    '            End If
    '            If pAID = 0 Then
    '                MsgBox("Select customer!")
    '                Exit Sub
    '            End If
    '            DGV_AllProfile.Visible = False
    '            DGV_DueDate.Visible = False
    '            DGV_Point.Visible = True
    '            Dgv_ByOne.Visible = False
    '            FindByPoint()
    '            'pAID = 0
    '            'txtFind.Text = ""
    '    End Select
    'End Sub
    Private Sub UCDebitCredit_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(DGVAllProfile)
        DesignDGV(DGVDueDate)
        DesignDGV(DGVPoint)
        DesignDGV(DgvByOne)
        'DesignDGV(DataGridView1)
        DesignDGV2(DgvDetails)

        DGV_AllProfile = Me.DGVAllProfile
        DGV_DueDate = Me.DGVDueDate
        DGV_Point = Me.DGVPoint
        Dgv_ByOne = Me.DgvByOne
        Dgv_Details = Me.DgvDetails

        pnl_UpperLabel = Me.pnlUpperLabel
        pnl_VouVr = Me.pnlVouVr
        pnl_All = Me.pnlAll
        lbl_AllTitle = Me.lblAllTitle
        txt_AllAmount = Me.txtAllAmount

        lbl_SearchName = Me.lblSearchName

        lbl_CrdLoss = Me.lblCrdLoss
        lbl_VrNo = Me.lblVrNo
        lbl_Amount = Me.lblAmount
        lbl_AmountTitle = Me.lblAmountTitle
        btn_CrdLoss = Me.btnCrdLoss

        If x_VrInPoint = True Then
            DgvByOne.Columns(4).DefaultCellStyle.Format = "N2"
            DgvByOne.Columns(5).DefaultCellStyle.Format = "N2"
            DgvByOne.Columns(6).DefaultCellStyle.Format = "N2"
            DgvByOne.Columns(7).DefaultCellStyle.Format = "N2"

            DgvDetails.Columns(4).DefaultCellStyle.Format = "N2"
        Else
            DgvByOne.Columns(4).DefaultCellStyle.Format = "N0"
            DgvByOne.Columns(5).DefaultCellStyle.Format = "N0"
            DgvByOne.Columns(6).DefaultCellStyle.Format = "N0"
            DgvByOne.Columns(7).DefaultCellStyle.Format = "N0"

            DgvDetails.Columns(4).DefaultCellStyle.Format = "N0"
        End If

    End Sub

    'Private Async Sub FindByDueDate(ByVal d1 As String, ByVal d2 As String)
    '    Try
    '        Dim jsonObject As New JObject()
    '        jsonObject("RegKey") = RegKey
    '        jsonObject("CID") = pAID
    '        jsonObject("StartDate") = d1
    '        jsonObject("EndDate") = d2
    '        Dim jsonToSend As String = jsonObject.ToString()
    '        Dim dt As DataTable
    '        Me.Cursor = Cursors.WaitCursor
    '        Dim api As ApiResult = Await PostJsonToApi_DT("Cash/FindByDueDate_2", jsonToSend)
    '        Me.Cursor = Cursors.Arrow
    '        If api.Success Then
    '            dt = api.Table
    '        Else
    '            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
    '            Exit Sub
    '        End If

    '        With DGV_DueDate
    '            .Visible = True
    '            .DataSource = Nothing
    '            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
    '                .AutoGenerateColumns = False
    '                .ColumnCount = 8
    '                .Columns(0).DataPropertyName = "Row"
    '                .Columns(1).DataPropertyName = "IDate"
    '                .Columns(2).DataPropertyName = "VNo"
    '                .Columns(3).DataPropertyName = "CName"
    '                .Columns(4).DataPropertyName = "dueDay"
    '                .Columns(5).DataPropertyName = "OverDueDays"
    '                .Columns(6).DataPropertyName = "CID"
    '                .Columns(7).DataPropertyName = "isDDay"
    '                .Columns(6).Visible = False
    '                .Columns(7).Visible = False
    '                Dim r5 As Double = dt.Compute("SUM(BlcAmt)", "")

    '                .DataSource = dt
    '                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
    '                '.Columns(5).Visible = False

    '                lblAmount.Text = Tp(r5)
    '                lblAmountTitle.Text = "စုစုပေါင်း"
    '                For i As Integer = 0 To DGV_DueDate.Rows.Count - 1 ' DGV_DueDate.Rows.Count - 1
    '                    If DGV_DueDate.Rows(i).Cells(7).Value.ToString = "1" And DGV_DueDate.Rows(i).Cells(5).Value.ToString <> "0 days" Then
    '                        DGV_DueDate.Rows(i).Cells(5).Style.BackColor = Color.Red
    '                        DGV_DueDate.Rows(i).Cells(5).Style.ForeColor = Color.White
    '                        If DGV_DueDate.Rows(i).Cells(5).Value >= 0 Then
    '                            DGV_DueDate.Rows(i).Cells(5).Value = DGV_DueDate.Rows(i).Cells(5).Value.ToString & " days over"
    '                        Else
    '                            DGV_DueDate.Rows(i).Cells(5).Value = CStr(-1 * DGV_DueDate.Rows(i).Cells(5).Value) & " days left"
    '                        End If
    '                        'Else
    '                        '                          --	THEN CAST(DATEDIFF(DAY,dD,GETDATE()) AS NVARCHAR) + ' days'
    '                        '--	ELSE CAST(DATEDIFF(DAY,ID,GETDATE()) AS NVARCHAR) + ' days ago'
    '                        '    DGV_DueDate.Rows(i).Cells(5).Style.ForeColor = Color.FromArgb(247, 247, 247)
    '                    Else
    '                        DGV_DueDate.Rows(i).Cells(5).Value = DGV_DueDate.Rows(i).Cells(5).Value.ToString & " days ago"
    '                    End If
    '                Next
    '            End If
    '        End With
    '        'pnlOutBar.Width = DGV_DueDate.Width
    '        Rpt_Print_Label = "Customer Sale Due Date (" & txtFind.Text & ")"
    '        Rpt_Print_Dgv = DGV_DueDate
    '        Me.Cursor = Cursors.Arrow
    '        'PnlSupCust.Visible = False
    '    Catch ex As Exception
    '        MsgBox("Error: " & ex.Message)
    '        Me.Cursor = Cursors.Arrow
    '    End Try
    'End Sub


    'Private Sub cboType_TextChanged(sender As Object, e As EventArgs)
    '    If cboType.Text = "Customer" Then
    '        ForCustomer()
    '    Else
    '        ForNotCustomer()
    '    End If
    '    cboSearch.SelectedIndex = 0
    '    lblAmount.Text = ""
    '    lblAmountTitle.Text = ""
    'End Sub
    'Private Sub cboSearch_TextChanged(sender As Object, e As EventArgs) Handles cboType.TextChanged
    '    ChangeUI()
    'End Sub
    'Private Sub ChangeUI()
    '    pAID = 0
    '    txtFind.Text = ""
    '    DgvDetails.DataSource = Nothing
    '    DGV_AllProfile.DataSource = Nothing
    '    Dgv_ByOne.DataSource = Nothing
    '    DGV_Point.DataSource = Nothing
    '    DGV_DueDate.DataSource = Nothing

    '    Dim orgWdt As Integer = Me.Width - 1115
    '    If cboSearch.Text = "All" Then ' "အမည်" Then
    '        Button15.Visible = False
    '        pnlDate.Visible = False
    '        txtFind.Visible = False
    '        btnAll.Visible = True

    '        pnlVr.Visible = False
    '        DGV_DueDate.Visible = False
    '        DGV_Point.Visible = False
    '        Dgv_ByOne.Visible = False

    '        DGV_AllProfile.Visible = True

    '    Else
    '        Button15.Visible = True
    '        pnlDate.Visible = True
    '        txtFind.Visible = True
    '        btnAll.Visible = False

    '        DGV_DueDate.Visible = False
    '        DGV_Point.Visible = False
    '        Dgv_ByOne.Visible = False

    '        Select Case cboSearch.Text
    '            Case "အမည်"
    '                Dgv_ByOne.Visible = True
    '                pnlVr.Visible = True
    '            Case "Due Date"
    '                DGV_DueDate.Visible = True
    '                DGV_DueDate.Width = 705 + orgWdt
    '                pnlVr.Visible = True
    '            Case "Point History"
    '                DGV_Point.Visible = True
    '                pnlVr.Visible = False
    '        End Select

    '        DGV_AllProfile.Visible = False
    '        'DGV_AllProfile.Width = 705 + orgWdt

    '        If cboType.Text = "Customer" Or cboType.Text = "Delivery" Or cboType.Text = "Supplier" Or cboType.Text = "Consignment" Then
    '            If cboSearch.Text <> "Point History" Then
    '                pnlVr.Visible = True
    '                Dgv_ByOne.Width = 705 + orgWdt
    '            Else
    '                pnlVr.Visible = False
    '                Dgv_ByOne.Width = 705 + orgWdt + pnlVr.Width
    '            End If

    '        Else
    '            pnlVr.Visible = False
    '            Dgv_ByOne.Width = 705 + orgWdt + pnlVr.Width
    '        End If

    '    End If
    'End Sub
    Private Sub SetCreditLoss()
        Try
            lbl_CrdLoss.Visible = False
            btn_CrdLoss.Visible = False
            If ByOneCrdLossKey <> "Customer" Then
                MsgBox("Customer ကိုသာ အကြွေးဆုံးသတ်မှတ်နိုင်သည်။")
                Exit Sub
            End If
            If pAID > 0 Then
                Dim Amt_Ya As Double = ChangeNumber(lblAmount.Text)
                If Amt_Ya > 0 Then
                    Dim result As DialogResult = MessageBox.Show("အကြွေးဆုံးသတ်မှတ်မည်!", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                    If result <> DialogResult.Yes Then
                        Exit Sub
                    End If
                    Dim jsonObjectnew As New JObject()
                    jsonObjectnew("aid") = pAID.ToString
                    jsonObjectnew("MeText") = "အကြွေးဆုံးသတ်မှတ်ခြင်း"
                    jsonObjectnew("RegAcNo") = RegAcNo
                    jsonObjectnew("RegKey") = RegKey
                    jsonObjectnew("LoginStore") = LoginStore
                    Dim jsonToSendnew As String = jsonObjectnew.ToString()
                    Me.Cursor = Cursors.WaitCursor
                    Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/SetCreditLoss", jsonToSendnew)
                    Me.Cursor = Cursors.Arrow
                    If responseDictnew.ContainsKey("message") Then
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
        With DGV_AllProfile
            .Columns.Clear()
            .AutoGenerateColumns = False
            .Columns.Add("ColNo", "စဉ်")
            .Columns.Add("ColName", "အမည်")
            .Columns.Add("ColPhNo", "ဖုန်းနံပါတ်")
            .Columns.Add("ColAddress", "လိပ်စာ")
            .Columns.Add("ColDivi", "Location")
            .Columns.Add("ColLimit", "Limit")
            .Columns.Add("ColYaAmt", "ရရန်ရှိ")
            .Columns.Add("ColPayAmt", "ပေးရန်ရှိ")
            .Columns.Add("ColAID", "AID")
            .Columns.Add("ColPoint", "Point")
            .Columns.Add("ColRemark", "မှတ်ချက်")
            .Columns.Add("ColType", "Type")
            .Columns.Add("ColOpening", "Opening")
            .Columns.Add("ColProfile", "Profile")
        End With


        With DGV_AllProfile.Columns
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

        With DGV_AllProfile
            .Columns.Item("ColAID").Visible = False
            .Columns.Item("ColType").Visible = False
            .Columns.Item("ColOpening").Visible = False
            .Columns.Item("ColProfile").Visible = False
            .Columns("ColNo").AutoSizeMode = DataGridViewAutoSizeColumnMode.None
            .Columns("ColNo").Width = 65
            .Columns("ColNo").DisplayIndex = 0
            .Columns("ColName").DisplayIndex = 1
            .Columns("ColPhNo").DisplayIndex = 2
            .Columns("ColAddress").DisplayIndex = 3
            .Columns("ColDivi").DisplayIndex = 4
            .Columns("ColLimit").DisplayIndex = 5
            .Columns("ColYaAmt").DisplayIndex = 6
            .Columns("ColPayAmt").DisplayIndex = 7
            .Columns("ColPoint").DisplayIndex = 8
            .Columns("ColRemark").DisplayIndex = 9
            .DefaultCellStyle.Padding = New Padding(0)
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            .Columns("ColLimit").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")
            .Columns("ColYaAmt").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")
            .Columns("ColPayAmt").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")
            .Columns("ColPoint").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")

            .Columns("ColLimit").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            .Columns("ColYaAmt").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            .Columns("ColPayAmt").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            .Columns("ColPoint").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

            .DefaultCellStyle.WrapMode = DataGridViewTriState.True
            .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
        End With
    End Sub
    Private Sub DgvDesignByOne()
        With Dgv_ByOne
            .Columns.Clear()
            .AutoGenerateColumns = False
            .Columns.Add("ColNo", "စဉ်")
            .Columns.Add("ColDate", "ရက်စွဲ")
            .Columns.Add("ColTitle", "ခေါင်းစဉ်")
            .Columns.Add("ColAbout", "အကြောင်းအရာ")
            .Columns.Add("ColCredit", "အကြွေး")
            .Columns.Add("ColPaid", "ပေးငွေ")
            .Columns.Add("ColVNo", "VNo")
            .Columns.Add("ColAID", "pAID")
            'Image Column
            Dim imgCol As New DataGridViewImageColumn()
            imgCol.Name = "ColDetails"
            imgCol.HeaderText = "Details"
            imgCol.ImageLayout = DataGridViewImageCellLayout.Zoom
            imgCol.Width = 60
            .Columns.Add(imgCol)
        End With

        With Dgv_ByOne.Columns
            .Item("ColNo").FillWeight = 8
            .Item("ColDate").FillWeight = 16
            .Item("ColTitle").FillWeight = 15
            .Item("ColAbout").FillWeight = 18
            .Item("ColCredit").FillWeight = 15
            .Item("ColPaid").FillWeight = 15
            .Item("ColDetails").FillWeight = 8
            '.Item("ColAID").FillWeight = 1
        End With

        With Dgv_ByOne
            .Columns.Item("ColVNo").Visible = False
            .Columns.Item("ColAID").Visible = False

            .Columns("ColNo").AutoSizeMode = DataGridViewAutoSizeColumnMode.None
            .Columns("ColNo").Width = 65

            .Columns("ColNo").DisplayIndex = 0
            .Columns("ColDate").DisplayIndex = 1
            .Columns("ColTitle").DisplayIndex = 2
            .Columns("ColAbout").DisplayIndex = 3
            .Columns("ColCredit").DisplayIndex = 4
            .Columns("ColPaid").DisplayIndex = 5
            .Columns("ColVNo").DisplayIndex = 6
            .Columns("ColAID").DisplayIndex = 7
            .Columns("ColDetails").DisplayIndex = 8

            .DefaultCellStyle.Padding = New Padding(0)
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

            .Columns("ColCredit").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")
            .Columns("ColPaid").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")

            .Columns("ColCredit").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            .Columns("ColPaid").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

            .DefaultCellStyle.WrapMode = DataGridViewTriState.True
            .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
        End With
    End Sub
    Private Sub DgvDesignByDueDate()
        With DGV_DueDate
            .Columns.Clear()
            .AutoGenerateColumns = False
            .Columns.Add("Row", "စဉ်")
            .Columns.Add("IDate", "ရက်စွဲ")
            .Columns.Add("VNo", "ဘောင်ချာ")
            .Columns.Add("CName", "Customer")
            .Columns.Add("dueDay", "Due Date")
            .Columns.Add("OverDueDays", "Overdue")
            .Columns.Add("CID", "CID")
            .Columns.Add("isDDay", "isDDay")

            Dim imgCol As New DataGridViewImageColumn()
            imgCol.Name = "ColDetails"
            imgCol.HeaderText = "Details"
            imgCol.ImageLayout = DataGridViewImageCellLayout.Zoom
            imgCol.Width = 60
            .Columns.Add(imgCol)
        End With

        With DGV_DueDate.Columns
            .Item("Row").FillWeight = 5
            .Item("IDate").FillWeight = 20
            .Item("VNo").FillWeight = 17
            .Item("CName").FillWeight = 20
            .Item("dueDay").FillWeight = 15
            .Item("OverDueDays").FillWeight = 15
            .Item("ColDetails").FillWeight = 8
        End With

        With DGV_DueDate
            .Columns.Item("CID").Visible = False
            .Columns.Item("isDDay").Visible = False

            .Columns("Row").AutoSizeMode = DataGridViewAutoSizeColumnMode.None
            .Columns("Row").Width = 65

            .Columns("Row").DisplayIndex = 0
            .Columns("IDate").DisplayIndex = 1
            .Columns("VNo").DisplayIndex = 2
            .Columns("CName").DisplayIndex = 3
            .Columns("dueDay").DisplayIndex = 4
            .Columns("OverDueDays").DisplayIndex = 5
            .Columns("ColDetails").DisplayIndex = 6

            .DefaultCellStyle.Padding = New Padding(0)
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

            .DefaultCellStyle.WrapMode = DataGridViewTriState.True
            .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
        End With
    End Sub

    'Private Sub DgvByOne_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DgvByOne.CellFormatting
    '    If e.RowIndex < 0 Then Exit Sub
    '    If DgvByOne.Columns(e.ColumnIndex).Name = "ColDetails" Then
    '        'N'အကြွေးဝယ်',
    '        e.Value = My.Resources.Resources.details_in_dgv
    '        e.FormattingApplied = True
    '    End If
    'End Sub
    Private Sub DgvByOne_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DgvByOne.CellFormatting
        If e.RowIndex < 0 Then Exit Sub
        If e.ColumnIndex < 0 Then Exit Sub
        If DgvByOne.Columns(e.ColumnIndex).Name = "ColDetails" Then
            Dim titleValue As String = Convert.ToString(DgvByOne.Rows(e.RowIndex).Cells("ColTitle").Value).Trim()
            If titleValue = "အကြွေးဝယ်" Then
                e.Value = My.Resources.Resources.details_in_dgv
            Else
                e.Value = My.Resources.Resources.empty_in_dgv
            End If
            e.FormattingApplied = True
        End If
    End Sub
    Private Sub DgvByOne_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvByOne.CellClick
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Exit Sub
        If DgvByOne.Columns(e.ColumnIndex).Name = "ColDetails" Then
            Dim titleValue As String = Convert.ToString(DgvByOne.Rows(e.RowIndex).Cells("ColTitle").Value).Trim()
            If titleValue <> "အကြွေးဝယ်" Then Exit Sub
            GetDetailsByOne()
        End If
    End Sub

    Private Sub DGVDueDate_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DGVDueDate.CellFormatting
        If e.RowIndex < 0 Then Exit Sub
        If e.ColumnIndex < 0 Then Exit Sub
        If DGVDueDate.Columns(e.ColumnIndex).Name = "ColDetails" Then
            'Dim titleValue As String = Convert.ToString(DGVDueDate.Rows(e.RowIndex).Cells("ColTitle").Value).Trim()
            'If titleValue = "အကြွေးဝယ်" Then
            e.Value = My.Resources.Resources.details_in_dgv
                'Else
                '    e.Value = My.Resources.Resources.empty_in_dgv
                'End If
                e.FormattingApplied = True
        End If
    End Sub

    Private Sub DGVDueDate_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGVDueDate.CellClick
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Exit Sub
        If DGVDueDate.Columns(e.ColumnIndex).Name = "ColDetails" Then
            'Dim titleValue As String = Convert.ToString(DGVDueDate.Rows(e.RowIndex).Cells("ColTitle").Value).Trim()
            'If titleValue <> "အကြွေးဝယ်" Then Exit Sub
            GetDetailsByDueDate()
        End If
    End Sub

    'Private Async Sub DGV_DueDate_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGVDueDate.CellDoubleClick
    Private Sub GetDetailsByDueDate()
        lblVrNo.Text = ""
        Try
            Dim vNo As String = DGV_DueDate.CurrentRow.Cells(2).Value.ToString
            If vNo = "" Then
                MsgBox("အရောင်းအဝယ် ဘောင်ချာများကိုသာ အသေးစိတ်ကြည့်လို့ရနိုင်သည်။")
                Exit Sub
            End If
            If SelectType_ = "Other" Or SelectType_ = "ဝန်ထမ်း" Or SelectType_ = "Bank" Then
                MsgBox(" အသေးစိတ်ကြည့်မရနိုင်ပါ။")
                Exit Sub
            End If
            Dim CID As Integer = ChangeNumber(DGV_DueDate.CurrentRow.Cells(6).Value.ToString)
            lblVrNo.Text = vNo
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("pAID") = CID
            jsonObject("VNo") = vNo
            jsonObject("cboRptType") = SelectType_
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Cash/Get_CreditLedger_VrDetails", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            With Dgv_Details
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .RowTemplate.Height = 45
                    .ColumnCount = 5
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "Barcode"
                    .Columns(2).DataPropertyName = "StockName"
                    .Columns(3).DataPropertyName = "Qty"
                    .Columns(4).DataPropertyName = "Total"
                    .DataSource = dt
                    For Each r As DataGridViewRow In .Rows
                        r.Height = 45
                    Next
                    '.DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    '.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                End If
            End With
            Rpt_Print_Dgv = Dgv_ByOne
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub

    Private Sub GetDetailsByOne()
        lblVrNo.Text = ""
        Try
            Dim vNo As String = DgvByOne.CurrentRow.Cells(6).Value.ToString
            If vNo = "" Then
                MsgBox("အရောင်းအဝယ် ဘောင်ချာများကိုသာ အသေးစိတ်ကြည့်လို့ရနိုင်သည်။")
                Exit Sub
            End If
            If SelectType_ = "Other" Or SelectType_ = "ဝန်ထမ်း" Or SelectType_ = "Bank" Then
                MsgBox(" အသေးစိတ်ကြည့်မရနိုင်ပါ။")
                Exit Sub
            End If
            Dim CID As Integer = ChangeNumber(DgvByOne.CurrentRow.Cells(7).Value.ToString)
            lblVrNo.Text = vNo
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("pAID") = CID
            jsonObject("VNo") = vNo
            jsonObject("cboRptType") = SelectType_ ' cboType.Text
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Cash/Get_CreditLedger_VrDetails", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            With Dgv_Details
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .RowTemplate.Height = 45
                    .ColumnCount = 5
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "Barcode"
                    .Columns(2).DataPropertyName = "StockName"
                    .Columns(3).DataPropertyName = "Qty"
                    .Columns(4).DataPropertyName = "Total"
                    .DataSource = dt
                    '.DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    '.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    For Each r As DataGridViewRow In .Rows
                        r.Height = 45
                    Next

                End If
            End With
            Rpt_Print_Label = SelectType_ & " Vou No. " & vNo
            Rpt_Print_Dgv = Dgv_ByOne

        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
        End Try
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

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        FrmFindCredit.ShowDialog()
    End Sub
End Class
