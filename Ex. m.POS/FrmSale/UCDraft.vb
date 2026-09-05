Imports System.Data.SQLite
Imports System.Net
Imports System.Threading
Imports Newtonsoft.Json.Linq
Imports Spire.Pdf.HtmlConverter

Public Class UCDraft
    Public Shared U As UCDraft
    Dim UC_Sale As UCSale = New UCSale
    Public Shared Dgv_Draft As DataGridView
    Public Shared Dgv_All As DataGridView
    Public Shared Dgv_Item As DataGridView
    Public Shared Dgv_Service As DataGridView

    Public Shared AddCtrlStd As Boolean
    Private d_vrNo As String
    Dim V_lbl() As String
    Dim Lbl_Dta() As String
    Dim Lbl_P() As String
    Dim Rp_SubTotal As Double = 0
    Dim Rp_Discount As Double = 0
    Public Sub New()
        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
            'Throw New Exception("UCRegisterItem must be created on STA thread")
            Exit Sub
        End If
        InitializeComponent()
        U = Me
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
            .RowTemplate.Height = 60
        End With
    End Sub
    Public Async Sub CallDraft(ByVal val As String, ByVal isService As String)
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("type") = val
            jsonObject("LoginStore") = LoginStore
            jsonObject("isService") = isService
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("Sale/CallDraft_2", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            Dgv_Draft.Rows.Clear()
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                For j As Integer = 0 To dt.Rows().Count - 1
                    Dgv_Draft.Rows.Add()
                    With dt.Rows(j)
                        Dgv_Draft.Rows(j).Cells(0).Value = .Item("Row").ToString
                        Dgv_Draft.Rows(j).Cells(1).Value = .Item("VrNo").ToString
                        Dgv_Draft.Rows(j).Cells(2).Value = .Item("dt").ToString
                        Dgv_Draft.Rows(j).Cells(3).Value = .Item("Tim").ToString
                        Dgv_Draft.Rows(j).Cells(4).Value = .Item("Qt").ToString
                        Dgv_Draft.Rows(j).Cells(5).Value = .Item("total").ToString
                        Dgv_Draft.Rows(j).Cells(6).Value = .Item("CName").ToString
                        Dgv_Draft.Rows(j).Cells(7).Value = .Item("S_AID").ToString
                        Dgv_Draft.Rows(j).Cells(8).Value = .Item("OdType").ToString
                        If .Item("LinkItem").ToString = "" Then
                            Dgv_Draft.Rows(j).Cells(9).Value = "Sale"
                        Else
                            Dgv_Draft.Rows(j).Cells(9).Value = "Services"
                        End If
                        'LinkItem,LinkQty,LinkRemark,LinkStaff
                        Dgv_Draft.Rows(j).Cells(10).Value = .Item("LinkItem").ToString
                        Dgv_Draft.Rows(j).Cells(11).Value = .Item("LinkQty").ToString
                        Dgv_Draft.Rows(j).Cells(12).Value = .Item("LinkRemark").ToString
                        Dgv_Draft.Rows(j).Cells(13).Value = .Item("LinkStaff").ToString
                        Dgv_Draft.Rows(j).Height = 40
                    End With
                Next
                Rpt_Print_Label = cboSearchType.Text
                Rpt_Print_Dgv = Dgv_Draft
            End If

        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
        End Try

    End Sub
    Private Sub Dgv_Purchase_CellContentClick(sender As System.Object, e As DataGridViewCellEventArgs)
        Dim senderGrid = DirectCast(sender, DataGridView)
        If TypeOf senderGrid.Columns(e.ColumnIndex) Is DataGridViewButtonColumn AndAlso
        e.RowIndex >= 0 Then
            Try
                Dim imei_ As String = Dgv_Draft.CurrentRow.Cells(9).Value.ToString
                Dim v_ As String = Dgv_Draft.CurrentRow.Cells(1).Value.ToString
                Dim cName_ As String = Dgv_Draft.CurrentRow.Cells(6).Value.ToString
                Dim cAID_ As String = Dgv_Draft.CurrentRow.Cells(7).Value.ToString
                Dim i_ As String = Dgv_Draft.CurrentRow.Cells(10).Value.ToString
                Dim q_ As String = Dgv_Draft.CurrentRow.Cells(11).Value.ToString
                Dim rmk_ As String = Dgv_Draft.CurrentRow.Cells(12).Value.ToString
                Dim staff_ As String = Dgv_Draft.CurrentRow.Cells(13).Value.ToString
                If e.ColumnIndex = 9 Then
                    If imei_ = "Sale" And i_ = "" Then
                        MsgBox("လက်ခံပစ္စည်းမရှိပါ။")
                    Else
                        getServiceItem(v_, cName_, cAID_, i_, q_, rmk_, staff_)
                    End If
                End If
            Catch Ex As Exception
                MsgBox(Ex.Message)
            End Try
        End If
    End Sub
    Private Sub load_StaffName()
        Try
            Dim qry As String = "Select Staff From TblStaff"
            Dim dt As DataTable
            Dim ds As New DataSet
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter(qry, con_off)
            da.Fill(ds, "E")
            dt = ds.Tables("E")
            Dim R As DataRow = dt.NewRow
            R("Staff") = ""
            dt.Rows.InsertAt(R, 0)
            FrmAddServiceItem.cboStaffName.DataSource = dt
            FrmAddServiceItem.cboStaffName.DisplayMember = "Staff"
        Catch ex As Exception

        End Try

    End Sub
    Public Sub getServiceItem(ByVal DrfNo As String, ByVal N_ As String, ByVal id_ As String, ByVal itm As String, ByVal qty As String, ByVal rmk As String, ByVal sta_ As String)
        Me.Cursor = Cursors.WaitCursor
        Try
            Dim q_ As Integer = 0
            Dim imei_ As String = ""
            If itm <> "" Then
                With FrmAddServiceItem
                    .DraftNo = DrfNo
                    .txtSCName.Text = N_
                    .CAID = ChangeNumber(id_)
                    '.cboStaffName.SelectedText = sta_
                    .cboStaffName.SelectedIndex = .cboStaffName.FindStringExact(sta_)
                    'For i As Integer = 0 To .cboStaffName.Items.Count - 1
                    '    If .cboStaffName.GetItemText(.cboStaffName.Items(i)) = sta_ Then
                    '        .cboStaffName.SelectedIndex = i
                    '        Exit For
                    '    End If
                    'Next
                    LoadCustomer(id_)
                    .SaleDgv.Rows.Clear()
                    Dim Qty_() As String = qty.Split("§")
                    Dim IMEI() As String = itm.Split("§")
                    Dim remark() As String = rmk.Split("§")
                    If IMEI.Count > 0 Then
                        For j As Integer = 0 To IMEI.Count - 2
                            If IMEI(j).ToString <> "" Then
                                .SaleDgv.Rows.Add()
                                .SaleDgv.Rows(j).Cells(0).Value = j + 1
                                .SaleDgv.Rows(j).Cells(1).Value = IMEI(j).ToString
                                .SaleDgv.Rows(j).Cells(2).Value = Qty_(j).ToString
                                .SaleDgv.Rows(j).Cells(3).Value = remark(j).ToString
                            End If
                        Next
                    End If
                    .ShowDialog()
                End With
            Else
                MsgBox("Service ပစ္စည်းမရှိပါ")
                Exit Sub
            End If

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        Me.Cursor = Cursors.Arrow
    End Sub

    Private Sub LoadCustomer(ByVal id_ As String)
        Dim dt As DataTable
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select  AID,CName,PhNo,Address,Town From TblCProfile Where AID = '" & id_ & "' LIMIT 1", con_off)
        da.Fill(ds, "A")
        dt = ds.Tables("A")
        If ds.Tables("A").Rows().Count > 0 Then
            FrmAddServiceItem.CPh = ds.Tables("A").Rows(0).Item("PhNo").ToString
            FrmAddServiceItem.CAddress = ds.Tables("A").Rows(0).Item("Address").ToString
        End If
    End Sub
    Private Sub DgvMoney()
        If x_VrInPoint = True Then
            Dgv_Draft.Columns(5).DefaultCellStyle.Format = "N2"

            Dgv_All.Columns(5).DefaultCellStyle.Format = "N2"
            Dgv_All.Columns(6).DefaultCellStyle.Format = "N2"
            Dgv_All.Columns(7).DefaultCellStyle.Format = "N2"
        Else
            Dgv_Draft.Columns(5).DefaultCellStyle.Format = "N0"

            Dgv_All.Columns(5).DefaultCellStyle.Format = "N0"
            Dgv_All.Columns(6).DefaultCellStyle.Format = "N0"
            Dgv_All.Columns(7).DefaultCellStyle.Format = "N0"
        End If
    End Sub
    Public Sub LoadIni()
        CtrlAdd()
        d_vrNo = ""
        Dgv_Draft.Visible = True
        DGV_AllList.Visible = True
        Dgv_Item.Visible = False
        Dgv_Service.Visible = False

        cboSearchType.SelectedIndex = 0
        CallDraft("0", "")

        Dgv_All.Rows.Clear()
        lblAmount.Text = ""
        Label2.Text = ""
        lblName.Text = ""
        Label3.Visible = False
        If x_VrInPoint = True Then
            Dgv_All.Columns(5).DefaultCellStyle.Format = "N2"
            Dgv_Draft.Columns(7).DefaultCellStyle.Format = "N2"
        Else
            Dgv_All.Columns(5).DefaultCellStyle.Format = "N0"
            Dgv_Draft.Columns(7).DefaultCellStyle.Format = "N0"
        End If

        If is_ImeiUsed = True Then
            Dgv_All.Columns(9).Visible = True
        Else
            Dgv_All.Columns(9).Visible = False
        End If

        cboSearchType.Items.Clear()
        cboSearchType.Items.Add("အရောင်းဆိုင်ငံ့ / Preorder")
        cboSearchType.Items.Add("အော်ဒါကောက်")
        cboSearchType.Items.Add("အရောင်းဆိုင်ငံ့ စာရင်းများ")
        cboSearchType.Items.Add("အော်ဒါကောက် စာရင်းများ")
        cboSearchType.Items.Add("Service လက်ခံပစ္စည်းများ")
        cboSearchType.SelectedIndex = 0

        InClr()

        btnPreOrder.ForeColor = Color.White
        btnPreOrder.Font = Ft14b
        'AddHandler Dgv_Draft.MouseClick, AddressOf Dgv_Draft_MouseClick
        DgvMoney()
        load_StaffName()
        'DesignDGV(Dgv_All)
    End Sub
    Public Sub CtrlAdd()
        AddCtrlStd = True
        Dgv_Draft = Me.DGV_AllList
        Dgv_All = Me.DetailsDgv
        Dgv_Item = Me.DGVStock
        Dgv_Service = Me.DgvService
        If Dgv_Draft Is Nothing Then Exit Sub   ' 🔒 safety
        'AddHandler Dgv_Draft.MouseClick, AddressOf Dgv_Draft_MouseClick
        RemoveHandler Dgv_Draft.CellContentClick, AddressOf Dgv_Purchase_CellContentClick

        AddHandler Dgv_Draft.CellContentClick, AddressOf Dgv_Purchase_CellContentClick

        RemoveHandler Dgv_Draft.CellFormatting, AddressOf DgvVr_CellFormatting
        RemoveHandler Dgv_Draft.CellClick, AddressOf DgvVr_CellClick

        AddHandler Dgv_Draft.CellFormatting, AddressOf DgvVr_CellFormatting
        AddHandler Dgv_Draft.CellClick, AddressOf DgvVr_CellClick
    End Sub
    Private Sub DgvVr_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) 'Handles DgvVr.CellFormatting
        If e.RowIndex < 0 Then Exit Sub
        If Dgv_Draft.Columns(e.ColumnIndex).Name = "Column15" Then
            e.Value = My.Resources.Resources.Edit_last_edit 'details_in_dgv
            e.FormattingApplied = True
        End If
    End Sub
    Private Sub DgvVr_CellClick(sender As Object, e As DataGridViewCellEventArgs) 'Handles DgvVr.CellClick
        If e.RowIndex < 0 Then Exit Sub
        If Dgv_Draft.Columns(e.ColumnIndex).Name = "Column15" Then
            GetDetails()
        End If
    End Sub

    Private Sub SetToSale()
        If Dgv_Draft.CurrentRow.Cells(1).Value.ToString <> "" Then
            Dim rDix As Integer = Dgv_Draft.CurrentRow.Index
            Dim VNo_ As String = Dgv_Draft.CurrentRow.Cells(1).Value.ToString
            Dim OdType As String = Dgv_Draft.CurrentRow.Cells(8).Value.ToString
            Dim CAID_ As String = Dgv_Draft.CurrentRow.Cells(7).Value.ToString

            FrmDeshboard.UCFormPanel(UC_Sale, FrmDeshboard.Panel_Main)
            UC_Sale.LoadSaleSetting()
            UC_Sale.CallSaveDraft(VNo_, OdType, CAID_)
            UCSaleOut.U.InClr()
            UCSaleOut.U.LoadIni()

            UC_POut2.pnl_Draft.BackColor = Color.White
            UC_POut2.lbl_Draft.ForeColor = Color.Black

            'UCSaleOut.U.chk_SaleFoc.Visible = True
            UCSaleOut.U.lbl_Discount.Visible = True
            UCSaleOut.U.lbl_F11.Visible = True

            FrmDeshboard.Option_Select = "Sale"
            FrmDeshboard.btnOption.Visible = True
        Else
            MsgBox("Not aviliable!")
        End If
    End Sub
    Private Sub ViewDetails()
        Try
            LoadAllDraft(Dgv_Draft.CurrentRow.Cells(1).Value.ToString)
        Catch ex As Exception

        End Try
    End Sub
    Private Sub Dele()
        If Dgv_Draft Is Nothing OrElse Dgv_Draft.CurrentRow Is Nothing Then
            MsgBox("Select voucher first!")
            Exit Sub
        End If
        Try
            ' IMPORTANT: Delete must target the row selected now, not an old Details selection.
            Dim selectedVrNo As String = Convert.ToString(Dgv_Draft.CurrentRow.Cells(1).Value).Trim()
            If selectedVrNo = "" Then
                MsgBox("Select voucher first!")
                Exit Sub
            End If
            d_vrNo = selectedVrNo

            Dim d2 As Integer = MessageBox.Show("You want to delete Draft?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim rtn As String = ""
                Dim Val As String = Convert.ToString(Dgv_Draft.CurrentRow.Cells(8).Value).Trim()
                Dim jsonObjectnew As New JObject()
                jsonObjectnew("rkey") = RegKey
                jsonObjectnew("Val") = Val
                jsonObjectnew("vno") = selectedVrNo
                jsonObjectnew("isStockQtyNoSale") = is_StockQtyNoSale
                jsonObjectnew("RegAcNo") = RegAcNo
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/UCDraft_Delete", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        Dgv_Draft.Rows.Remove(Dgv_Draft.CurrentRow)
                    End If
                    MsgBox(responseDictnew("message").ToString)
                End If
            End If
        Catch ex As Exception
        End Try
        d_vrNo = ""
    End Sub
    Public Sub InClr()
        btnPreOrder.ForeColor = Color.FromArgb(188, 188, 188)
        btnOrder.ForeColor = Color.FromArgb(188, 188, 188)
        btnService.ForeColor = Color.FromArgb(188, 188, 188)
        btnPreODetails.ForeColor = Color.FromArgb(188, 188, 188)
        btnODetails.ForeColor = Color.FromArgb(188, 188, 188)
        btnSrvDetails.ForeColor = Color.FromArgb(188, 188, 188)

        btnPreOrder.Font = Ft14
        btnOrder.Font = Ft14
        btnService.Font = Ft14
        btnPreODetails.Font = Ft14
        btnODetails.Font = Ft14
        btnSrvDetails.Font = Ft14
    End Sub
    Private Sub UC_PDraft_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(DGV_AllList)
        DesignDGV(DGVStock)
        DesignDGV(DetailsDgv)
        DesignDGV(DgvService)
        lblAmount.Text = "0"
        lblName.Text = ""
    End Sub
    Public Async Sub CallDraftByItem(ByVal val As String)
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("type") = val
            jsonObject("LoginStore") = LoginStore
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("Sale/CallDraftByItem_2", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                With FrmNoData
                    .data_ = "Error: " & api.Message & " (Code: " & api.ErrorCode & ")"
                    .ShowDialog()
                End With
                Exit Sub
            End If
            With Dgv_Item
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 6
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "BCode"
                    .Columns(2).DataPropertyName = "StockName"
                    .Columns(3).DataPropertyName = "Catg"
                    .Columns(4).DataPropertyName = "sQty"
                    .Columns(5).DataPropertyName = "UName"
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    Rpt_Print_Label = val 'cboSearchType.Text
                    Rpt_Print_Dgv = Dgv_Item
                End If
            End With
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub
    Public Async Sub CallDraftByItem_AllServices(ByVal val As String)
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("type") = val
            jsonObject("LoginStore") = LoginStore
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("Sale/CallDraftByItem_2", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                With FrmNoData
                    .data_ = "Error: " & api.Message & " (Code: " & api.ErrorCode & ")"
                    .ShowDialog()
                End With
                Exit Sub
            End If
            StringToDgv(dt)
            ' LinkItem,LinkQty,LinkRemark,LinkStaff
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub
    Private Sub StringToDgv(ByVal dt_ As DataTable)
        Dim temp_dt As DataTable = New DataTable()

        temp_dt.Columns.AddRange(New DataColumn() {
          New DataColumn("Row", GetType(String)),
          New DataColumn("LinkItem", GetType(String)),
          New DataColumn("LinkQty", GetType(String)),
           New DataColumn("LinkRemark", GetType(String)),
          New DataColumn("LinkStaff", GetType(String))})

        DgvService.Rows.Clear()
        Dim d As Integer = 0
        For i As Integer = 0 To dt_.Rows.Count - 1
            Dim lnkItem As String = dt_.Rows(i).Item("LinkItem").ToString
            Dim lnkQty As String = dt_.Rows(i).Item("LinkQty").ToString
            Dim lnkRmk As String = dt_.Rows(i).Item("LinkRemark").ToString
            Dim lnkStaff As String = dt_.Rows(i).Item("LinkStaff").ToString
            '==============
            Dim itm() As String = lnkItem.Split("§")
            Dim qty() As String = lnkQty.Split("§")
            Dim rmk() As String = lnkRmk.Split("§")
            Dim stf() As String = lnkStaff.Split("§")
            If itm.Count > 0 Then
                For j As Integer = 0 To itm.Count - 2
                    If itm(j).ToString <> "" Then
                        DgvService.Rows.Add()
                        'Dgv_All.Rows(d).DefaultCellStyle.Font = Ft11
                        DgvService.Rows(d).Cells(0).Value = j + 1
                        DgvService.Rows(d).Cells(1).Value = itm(j).ToString
                        DgvService.Rows(d).Cells(2).Value = qty(j).ToString & " x pcs"
                        DgvService.Rows(d).Cells(3).Value = rmk(j).ToString
                        DgvService.Rows(d).Cells(4).Value = stf(j).ToString
                        DgvService.Rows(d).Height = 35
                    End If
                Next
            End If
        Next
    End Sub
    Public Sub LoadAllService(ByVal DrfNo As String, ByVal N_ As String, ByVal id_ As String, ByVal itm As String, ByVal qty As String, ByVal rmk As String, ByVal sta_ As String)
        Try
            Label2.Text = "အမည်"
            Label3.Visible = True
            Dgv_All.Rows.Clear()

            Dim Qty_() As String = qty.Split("§")
            Dim IMEI() As String = itm.Split("§")
            Dim remark() As String = rmk.Split("§")
            If IMEI.Count > 0 Then
                For j As Integer = 0 To IMEI.Count - 2
                    If IMEI(j).ToString <> "" Then
                        Dgv_All.Rows.Add()
                        Dgv_All.Rows(j).DefaultCellStyle.Font = Ft11
                        Dgv_All.Rows(j).Cells(0).Value = j + 1
                        Dgv_All.Rows(j).Cells(1).Value = "Services"
                        If remark(j).ToString <> "" Then
                            Dgv_All.Rows(j).Cells(2).Value = IMEI(j).ToString & ", " & remark(j).ToString
                        Else
                            Dgv_All.Rows(j).Cells(2).Value = IMEI(j).ToString
                        End If
                        Dgv_All.Rows(j).Cells(3).Value = ""
                        Dgv_All.Rows(j).Cells(4).Value = Qty_(j).ToString & " x pcs"
                        Dgv_All.Rows(j).Cells(5).Value = 0
                        Dgv_All.Rows(j).Cells(6).Value = 0
                        Dgv_All.Rows(j).Cells(7).Value = 0
                        Dgv_All.Rows(j).Cells(8).Value = ""
                        Dgv_All.Rows(j).Cells(9).Value = ""
                        Dgv_All.Rows(j).Height = 40
                    End If
                Next
            End If
            'BCode,StockName,Qty,
            Dgv_All.Columns(1).Visible = False
            Dgv_All.Columns(2).Width = 280
            lblAmount.Text = Tp(0)
            lblName.Text = N_

            Rpt_Print_Label = "Services" 'cboSearchType.Text
            Rpt_Print_Dgv = Dgv_All
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
        End Try

    End Sub
    Private Sub GetDetails()
        Try
            d_vrNo = DGV_AllList.CurrentRow.Cells(1).Value.ToString
            Dim isSale As String = Dgv_Draft.CurrentRow.Cells(9).Value.ToString
            If isSale = "Services" Then
                'd_vrNo = "Services"
                Dim imei_ As String = Dgv_Draft.CurrentRow.Cells(9).Value.ToString
                Dim v_ As String = Dgv_Draft.CurrentRow.Cells(1).Value.ToString
                Dim cName_ As String = Dgv_Draft.CurrentRow.Cells(6).Value.ToString
                Dim cAID_ As String = Dgv_Draft.CurrentRow.Cells(7).Value.ToString
                Dim i_ As String = Dgv_Draft.CurrentRow.Cells(10).Value.ToString
                Dim q_ As String = Dgv_Draft.CurrentRow.Cells(11).Value.ToString
                Dim rmk_ As String = Dgv_Draft.CurrentRow.Cells(12).Value.ToString
                Dim staff_ As String = Dgv_Draft.CurrentRow.Cells(13).Value.ToString
                LoadAllService(v_, cName_, cAID_, i_, q_, rmk_, staff_)
            Else
                LoadAllDraft(d_vrNo)
            End If
        Catch ex As Exception

        End Try
    End Sub
    'Private Sub DGV_AllList_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGV_AllList.CellDoubleClick
    '    Try
    '        d_vrNo = DGV_AllList.CurrentRow.Cells(1).Value.ToString
    '        Dim isSale As String = Dgv_Draft.CurrentRow.Cells(9).Value.ToString
    '        If isSale = "Services" Then
    '            'd_vrNo = "Services"
    '            Dim imei_ As String = Dgv_Draft.CurrentRow.Cells(9).Value.ToString
    '            Dim v_ As String = Dgv_Draft.CurrentRow.Cells(1).Value.ToString
    '            Dim cName_ As String = Dgv_Draft.CurrentRow.Cells(6).Value.ToString
    '            Dim cAID_ As String = Dgv_Draft.CurrentRow.Cells(7).Value.ToString
    '            Dim i_ As String = Dgv_Draft.CurrentRow.Cells(10).Value.ToString
    '            Dim q_ As String = Dgv_Draft.CurrentRow.Cells(11).Value.ToString
    '            Dim rmk_ As String = Dgv_Draft.CurrentRow.Cells(12).Value.ToString
    '            Dim staff_ As String = Dgv_Draft.CurrentRow.Cells(13).Value.ToString
    '            LoadAllService(v_, cName_, cAID_, i_, q_, rmk_, staff_)
    '        Else
    '            LoadAllDraft(d_vrNo)
    '        End If

    '    Catch ex As Exception

    '    End Try
    'End Sub

    Private Sub PictureBox4_Click(sender As Object, e As EventArgs) Handles BtnDelete.Click ', Label4.Click
        Dele()
    End Sub
    Private Sub SetToSale_By_VrNo()
        Try
            If Dgv_Draft Is Nothing OrElse Dgv_Draft.CurrentRow Is Nothing Then
                With FrmNoData
                    .data_ = "Select voucher first!"
                    .ShowDialog()
                End With
                Exit Sub
            End If

            ' IMPORTANT: Always use the row selected at the moment Open is clicked.
            ' d_vrNo can be stale because it is also populated by the Details flow.
            Dim VNo_ As String = Convert.ToString(Dgv_Draft.CurrentRow.Cells(1).Value).Trim()
            If VNo_ = "" Then
                With FrmNoData
                    .data_ = "Select voucher first!"
                    .ShowDialog()
                End With
                Exit Sub
            End If

            Dim OdType As String = Convert.ToString(Dgv_Draft.CurrentRow.Cells(8).Value).Trim()
            Dim CAID_ As String = Convert.ToString(Dgv_Draft.CurrentRow.Cells(7).Value).Trim()

            ' Keep the legacy variable synchronized only for Details/Delete compatibility.
            d_vrNo = VNo_

            FrmDeshboard.UCFormPanel(UC_Sale, FrmDeshboard.Panel_Main)
            UC_Sale.LoadSaleSetting()
            UC_Sale.CallSaveDraft(VNo_, OdType, CAID_)
            UCSaleOut.U.InClr()
            UCSaleOut.U.LoadIni()

            FrmDeshboard.Option_Select = "Sale"
            FrmDeshboard.btnOption.Visible = False
            d_vrNo = ""
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles BtnOpen.Click
        SetToSale_By_VrNo()
    End Sub

    Public Async Sub LoadAllDraft(ByVal nSq As String)
        Try
            Label2.Text = "အမည်"
            Label3.Visible = True
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("VrNo") = nSq
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("Sale/LoadAllDraft_2", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            Rp_SubTotal = 0
            Rp_Discount = 0
            Dim total As Double = 0
            Dgv_All.Rows.Clear()
            If dt.Rows().Count > 0 Then
                For j = 0 To dt.Rows.Count - 1
                    'BCode,StockName,Qty,
                    Dgv_All.Rows.Add()
                    Dgv_All.Rows(j).DefaultCellStyle.Font = Ft14
                    Dgv_All.Rows(j).Cells(0).Value = j + 1
                    Dgv_All.Rows(j).Cells(1).Value = dt.Rows(j).Item("BCode").ToString
                    Dgv_All.Rows(j).Cells(2).Value = dt.Rows(j).Item("StockName").ToString
                    Dgv_All.Rows(j).Cells(3).Value = dt.Rows(j).Item("dQty").ToString
                    Dgv_All.Rows(j).Cells(4).Value = dt.Rows(j).Item("dQty").ToString & " x " & dt.Rows(j).Item("DpyPrice").ToString
                    Dgv_All.Rows(j).Cells(5).Value = dt.Rows(j).Item("DpyPrice").ToString

                    Dim DRate As Double = ((dt.Rows(j).Item("DpyPrice") * ChangeNumber(dt.Rows(j).Item("Discount").ToString)) / 100) 'Item("Discount")
                    Dgv_All.Rows(j).Cells(6).Value = DRate * dt.Rows(j).Item("sQty")
                    Dgv_All.Rows(j).Cells(7).Value = CStr(dt.Rows(j).Item("Total") - (DRate * dt.Rows(j).Item("sQty"))) '& " ks"
                    Dgv_All.Rows(j).Cells(8).Value = dt.Rows(j).Item("CName").ToString
                    Dgv_All.Rows(j).Cells(9).Value = dt.Rows(j).Item("ExpDate").ToString '
                    Dgv_All.Rows(j).Height = 40
                    total += dt.Rows(j).Item("Total")
                    Rp_Discount += DRate * dt.Rows(j).Item("sQty")
                    Rp_SubTotal += dt.Rows(j).Item("Total")
                Next
                Dgv_All.Columns(1).Visible = False
                Dgv_All.Columns(2).Width = 280
                lblAmount.Text = Tp(total)
                lblName.Text = dt.Rows(0).Item("CName").ToString

                Rpt_Print_Label = nSq 'cboSearchType.Text
                Rpt_Print_Dgv = Dgv_All
            End If
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
        End Try

    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles BtnPPrint.Click
        If d_vrNo = "" Then
            MsgBox("Select voucher first!")
            Exit Sub
        End If
        Dim srv As String = Dgv_All.Rows(0).Cells(1).Value '= "Services"
        If srv = "Services" Then
            MsgBox("Service များကို ဘောက်ချာ ထုတ်မရပါ!")
            Exit Sub
        End If
        If Dgv_All.Rows().Count > 0 Then
            Prt_Vr_DGV_2.Rows.Clear()
            'If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
            '#############
            For j = 0 To Dgv_All.Rows.Count - 1
                Prt_Vr_DGV_2.Rows.Add()
                Prt_Vr_DGV_2.Rows(j).Cells(0).Value = Dgv_All.Rows(j).Cells(0).Value.ToString
                Prt_Vr_DGV_2.Rows(j).Cells(1).Value = Dgv_All.Rows(j).Cells(2).Value.ToString ' Dgv_All.Rows(j).Item("Description").ToString & dt.Rows(j).Item("foc").ToString
                'If dt.Rows(j).Item("Description").ToString = "ယခင်ကျန်ငွေ" Then
                '    Prt_Vr_DGV_2.Rows(j).Cells(2).Value = ""
                '    Prt_Vr_DGV_2.Rows(j).Cells(3).Value = ""
                '    Prt_Vr_DGV_2.Rows(j).Cells(5).Value = ""
                'Else
                Prt_Vr_DGV_2.Rows(j).Cells(2).Value = Dgv_All.Rows(j).Cells(4).Value.ToString '  dt.Rows(j).Item("Qty").ToString
                Prt_Vr_DGV_2.Rows(j).Cells(3).Value = Tp(Dgv_All.Rows(j).Cells(5).Value.ToString) 'Tp2(dt.Rows(j).Item("Price"))
                Prt_Vr_DGV_2.Rows(j).Cells(4).Value = Tp(Dgv_All.Rows(j).Cells(7).Value.ToString) ' Tp2(dt.Rows(j).Item("Amount"))
                Prt_Vr_DGV_2.Rows(j).Cells(5).Value = Tp(Dgv_All.Rows(j).Cells(6).Value.ToString) ' Tp2(dt.Rows(j).Item("Discount"))
                'End If
                Prt_Vr_DGV_2.Rows(j).Cells(6).Value = "" 'dt.Rows(j).Item("duPriceName").ToString
                Prt_Vr_DGV_2.Rows(j).Cells(7).Value = "" 'dt.Rows(j).Item("foc").ToString
            Next
            'lblAmount.Text = Tp(total)

            ReDim Lbl_P(9)
            Lbl_P(0) = "Sub Total" ' dt.Rows(0).Item("L_SubTotal").ToString
            Lbl_P(1) = "Discount" 'dt.Rows(0).Item("L_Discount").ToString
            Lbl_P(2) = "" ' dt.Rows(0).Item("L_FOC").ToString
            Lbl_P(3) = "" ' dt.Rows(0).Item("L_Tax").ToString
            Lbl_P(4) = "Total" ' dt.Rows(0).Item("L_Total").ToString
            Lbl_P(5) = "" ' dt.Rows(0).Item("L_Cash").ToString
            Lbl_P(6) = "" ' dt.Rows(0).Item("L_Change").ToString
            Lbl_P(7) = "" 'dt.Rows(0).Item("L_PrvAmt").ToString
            Lbl_P(8) = "" 'dt.Rows(0).Item("L_TotalRemain").ToString
            Lbl_P(9) = ""

            VouFooterList = New List(Of Tuple(Of String, String, Boolean))()
            VouFooterList.Add(Tuple.Create("Sub Total", Tp(Rp_SubTotal), False))
            VouFooterList.Add(Tuple.Create("Discount", Tp(Rp_Discount), False))
            VouFooterList.Add(Tuple.Create("Total", Tp(Rp_SubTotal - Rp_Discount), False))
            'If dt.Rows(0).Item("L_Tax").ToString <> "" Then VouFooterList.Add(Tuple.Create(dt.Rows(0).Item("L_Tax").ToString, dt.Rows(0).Item("D_Tax").ToString, False))
            '    If dt.Rows(0).Item("L_Total").ToString <> "" Then VouFooterList.Add(Tuple.Create(dt.Rows(0).Item("L_Total").ToString, dt.Rows(0).Item("D_Total").ToString, True))
            '    If dt.Rows(0).Item("L_Cash").ToString <> "" Then VouFooterList.Add(Tuple.Create(dt.Rows(0).Item("L_Cash").ToString, dt.Rows(0).Item("D_Cash").ToString, False))
            '    If dt.Rows(0).Item("L_Change").ToString <> "" Then VouFooterList.Add(Tuple.Create(dt.Rows(0).Item("L_Change").ToString, dt.Rows(0).Item("D_Change").ToString, False))
            '    If dt.Rows(0).Item("L_PrvAmt").ToString <> "" Then VouFooterList.Add(Tuple.Create(dt.Rows(0).Item("L_PrvAmt").ToString, dt.Rows(0).Item("D_PrvAmt").ToString, False))
            '    If dt.Rows(0).Item("L_TotalRemain").ToString <> "" Then VouFooterList.Add(Tuple.Create(dt.Rows(0).Item("L_TotalRemain").ToString, dt.Rows(0).Item("D_TotalRemain").ToString, False))
            ReDim Lbl_Dta(9)
            Lbl_Dta(0) = Tp(Rp_SubTotal)
            Lbl_Dta(1) = Tp(Rp_Discount) ' dt.Rows(0).Item("D_Discount").ToString
            Lbl_Dta(2) = "" ' dt.Rows(0).Item("D_FOC").ToString '"" PrvAmt
            Lbl_Dta(3) = "" ' dt.Rows(0).Item("D_Tax").ToString
            Lbl_Dta(4) = Tp(Rp_SubTotal - Rp_Discount) ' dt.Rows(0).Item("D_Total").ToString
            Lbl_Dta(5) = "" 'dt.Rows(0).Item("D_Cash").ToString
            Lbl_Dta(6) = "" 'dt.Rows(0).Item("D_Change").ToString
            Lbl_Dta(7) = "" 'dt.Rows(0).Item("D_PrvAmt").ToString
            Lbl_Dta(8) = "" ' dt.Rows(0).Item("D_TotalRemain").ToString
            Lbl_Dta(9) = ""
            'L_SubTotal, L_Discount, L_FOC, L_Tax, L_Total, L_Cash, L_Change, L_PrvAmt, L_TotalRemain, D_SubTotal, D_Discount, D_FOC, D_Tax, D_Total, D_Cash, D_Change,
            '             D_PrvAmt, D_TotalRemain
            ReDim V_lbl(8)

            V_lbl(0) = lblName.Text ' dt.Rows(0).Item("CName").ToString
            V_lbl(1) = "" ' dt.Rows(0).Item("CAddress").ToString
            V_lbl(2) = "" 'dt.Rows(0).Item("CPh").ToString
            V_lbl(3) = "Pre_Print" ' dt.Rows(0).Item("VrNo").ToString
            V_lbl(4) = Today.Date.ToString '& " : " &  dt.Rows(0).Item("DTime").ToString
            V_lbl(5) = RegAcNo ' LoginCashAccount ' dt.Rows(0).Item("Cashier").ToString
            V_lbl(6) = "" 'Tp(ChangeNumber(txtTotalQty.Text))
            V_lbl(7) = "0"
            V_lbl(8) = ""
            'lblName.Text = dt.Rows(0).Item("CName").ToString
            'lblVrNo.Text = dt.Rows(0).Item("VrNo").ToString
            Global_Print(Lbl_P, Lbl_Dta, V_lbl, True, x_PrinterName, x_CrPrintVrSize, V_lbl(0), 1, x_CrPrintStyle, x_VrInDis)
            Prt_Vr_DGV_2.Rows.Clear()
            lblName.Text = ""
            'lblVrNo.Text = ""
            lblAmount.Text = "0"

            'Else
            '    MsgBox("အရောင်း ဘောင်ချာမရှိပါ ( " & v1 & " )  reprint ထုတ်လို့မရပါ။")
        End If
        'End If
    End Sub

    Private Sub cboSearchType_DropDownClosed(sender As Object, e As EventArgs) Handles cboSearchType.DropDownClosed
        Select Case cboSearchType.Text
            Case "အရောင်းဆိုင်ငံ့ / Preorder" '"အရောင်းဆိုင်းငံ့ / Preorder"
                Dgv_Draft.Visible = True
                DGV_AllList.Visible = True
                Dgv_Item.Visible = False
                Dgv_Service.Visible = False
                CallDraft("0", "")
            'Case "အော်ဒါကောက် / Service" '"အော်ဒါကောက်"
            Case "အော်ဒါကောက်" '"အော်ဒါကောက်"
                Dgv_Draft.Visible = True
                DGV_AllList.Visible = True
                Dgv_Item.Visible = False
                Dgv_Service.Visible = False
                CallDraft("1", "")
            'Case "Distribution Order"
            '    Dgv_Draft.Visible = True
            '    DGV_AllList.Visible = True
            '    Dgv_Item.Visible = False
            '    CallDraft("2")
            Case "အော်ဒါကောက် စာရင်းများ" '"အော်ဒါ ကုန်ပစ္စည်းစာရင်း"
                Dgv_Draft.Visible = False
                DGV_AllList.Visible = False
                Dgv_Item.Visible = True
                CallDraftByItem("1")
            Case "အရောင်းဆိုင်ငံ့ စာရင်းများ" '"အရောင်းဆိုင်းငံ့ ကုန်ပစ္စည်းစာရင်း"
                Dgv_Draft.Visible = False
                DGV_AllList.Visible = False
                Dgv_Item.Visible = True
                CallDraftByItem("0")
            Case "Service လက်ခံပစ္စည်းများ"
                Dgv_Draft.Visible = True
                DGV_AllList.Visible = True
                Dgv_Item.Visible = False
                CallDraft("0", "1")
        End Select
    End Sub

    Private Sub btnOrder_Click(sender As Object, e As EventArgs) Handles btnOrder.Click
        InClr()
        btnOrder.ForeColor = Color.White
        btnOrder.Font = Ft14b
        Dgv_Draft.Visible = True
        DGV_AllList.Visible = True
        Dgv_Item.Visible = False
        Dgv_Service.Visible = False
        CallDraft("1", "")
    End Sub

    Private Sub btnService_Click(sender As Object, e As EventArgs) Handles btnService.Click
        InClr()
        btnService.ForeColor = Color.White
        btnService.Font = Ft14b
        Dgv_Draft.Visible = True
        DGV_AllList.Visible = True
        Dgv_Item.Visible = False
        Dgv_Service.Visible = False
        CallDraft("0", "1")
    End Sub

    Private Sub btnPreODetails_Click(sender As Object, e As EventArgs) Handles btnPreODetails.Click
        InClr()

        btnPreODetails.ForeColor = Color.White
        btnPreODetails.Font = Ft14b
        Dgv_Draft.Visible = False
        DGV_AllList.Visible = False
        Dgv_Item.Visible = True
        Dgv_Service.Visible = False
        CallDraftByItem("0")
    End Sub

    Private Sub btnODetails_Click(sender As Object, e As EventArgs) Handles btnODetails.Click
        InClr()
        btnODetails.ForeColor = Color.White
        btnODetails.Font = Ft14b
        Dgv_Draft.Visible = False
        DGV_AllList.Visible = False
        Dgv_Item.Visible = True
        Dgv_Service.Visible = False
        CallDraftByItem("1")
    End Sub
    Private Sub btnSrvDetails_Click(sender As Object, e As EventArgs) Handles btnSrvDetails.Click
        InClr()
        btnSrvDetails.ForeColor = Color.White
        btnSrvDetails.Font = Ft14b
        Dgv_Draft.Visible = False
        DGV_AllList.Visible = False
        Dgv_Item.Visible = False
        Dgv_Service.Visible = True
        CallDraftByItem_AllServices("2")
    End Sub
    Private Sub btnPreOrder_Click(sender As Object, e As EventArgs) Handles btnPreOrder.Click
        InClr()
        btnPreOrder.ForeColor = Color.White
        btnPreOrder.Font = Ft14b
        Dgv_Draft.Visible = True
        DGV_AllList.Visible = True
        Dgv_Item.Visible = False

        CallDraft("0", "")
    End Sub
End Class

'Imports System.Data.SQLite
'Imports System.Net
'Imports System.Threading
'Imports Newtonsoft.Json.Linq
'Imports Spire.Pdf.HtmlConverter

'Public Class UCDraft
'    Public Shared U As UCDraft
'    Dim UC_Sale As UCSale = New UCSale
'    Public Shared Dgv_Draft As DataGridView
'    Public Shared Dgv_All As DataGridView
'    Public Shared Dgv_Item As DataGridView
'    Public Shared Dgv_Service As DataGridView

'    Public Shared AddCtrlStd As Boolean
'    Private d_vrNo As String
'    Dim V_lbl() As String
'    Dim Lbl_Dta() As String
'    Dim Lbl_P() As String
'    Dim Rp_SubTotal As Double = 0
'    Dim Rp_Discount As Double = 0
'    Public Sub New()
'        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
'            'Throw New Exception("UCRegisterItem must be created on STA thread")
'            Exit Sub
'        End If
'        InitializeComponent()
'        U = Me
'    End Sub
'    Private Sub DesignDGV(ByVal dgv As DataGridView)
'        With dgv
'            .BorderStyle = BorderStyle.None
'            .DefaultCellStyle.Font = Ft14
'            .ColumnHeadersDefaultCellStyle.Font = Ft14
'            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
'            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
'            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
'            .ColumnHeadersDefaultCellStyle.ForeColor = Color.Black

'            .AlternatingRowsDefaultCellStyle.BackColor = Color.White ' Color.FromArgb(247, 247, 247) ' Color.WhiteSmoke

'            .GridColor = Color.FromArgb(190, 190, 190)
'            .DefaultCellStyle.BackColor = Color.White 'Color.FromArgb(218, 218, 218)
'            .DefaultCellStyle.ForeColor = Color.Black
'            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(250, 250, 250)  'Color.WhiteSmoke ' Color.FromArgb(212, 228, 243)
'            .DefaultCellStyle.SelectionForeColor = Color.Black
'            .RowTemplate.Height = 60
'        End With
'    End Sub
'    Public Async Sub CallDraft(ByVal val As String, ByVal isService As String)
'        Try
'            Dim jsonObject As New JObject()
'            jsonObject("RegKey") = RegKey
'            jsonObject("type") = val
'            jsonObject("LoginStore") = LoginStore
'            jsonObject("isService") = isService
'            Dim jsonToSend As String = jsonObject.ToString()
'            Dim dt As DataTable
'            Me.Cursor = Cursors.WaitCursor
'            Dim api As ApiResult = Await PostJsonToApi_DT("Sale/CallDraft_2", jsonToSend)
'            Me.Cursor = Cursors.Arrow
'            If api.Success Then
'                dt = api.Table
'            Else
'                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
'                Exit Sub
'            End If
'            Dgv_Draft.Rows.Clear()
'            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
'                For j As Integer = 0 To dt.Rows().Count - 1
'                    Dgv_Draft.Rows.Add()
'                    With dt.Rows(j)
'                        Dgv_Draft.Rows(j).Cells(0).Value = .Item("Row").ToString
'                        Dgv_Draft.Rows(j).Cells(1).Value = .Item("VrNo").ToString
'                        Dgv_Draft.Rows(j).Cells(2).Value = .Item("dt").ToString
'                        Dgv_Draft.Rows(j).Cells(3).Value = .Item("Tim").ToString
'                        Dgv_Draft.Rows(j).Cells(4).Value = .Item("Qt").ToString
'                        Dgv_Draft.Rows(j).Cells(5).Value = .Item("total").ToString
'                        Dgv_Draft.Rows(j).Cells(6).Value = .Item("CName").ToString
'                        Dgv_Draft.Rows(j).Cells(7).Value = .Item("S_AID").ToString
'                        Dgv_Draft.Rows(j).Cells(8).Value = .Item("OdType").ToString
'                        If .Item("LinkItem").ToString = "" Then
'                            Dgv_Draft.Rows(j).Cells(9).Value = "Sale"
'                        Else
'                            Dgv_Draft.Rows(j).Cells(9).Value = "Services"
'                        End If
'                        'LinkItem,LinkQty,LinkRemark,LinkStaff
'                        Dgv_Draft.Rows(j).Cells(10).Value = .Item("LinkItem").ToString
'                        Dgv_Draft.Rows(j).Cells(11).Value = .Item("LinkQty").ToString
'                        Dgv_Draft.Rows(j).Cells(12).Value = .Item("LinkRemark").ToString
'                        Dgv_Draft.Rows(j).Cells(13).Value = .Item("LinkStaff").ToString
'                        Dgv_Draft.Rows(j).Height = 40
'                    End With
'                Next
'                Rpt_Print_Label = cboSearchType.Text
'                Rpt_Print_Dgv = Dgv_Draft
'            End If

'        Catch ex As Exception
'            Me.Cursor = Cursors.Arrow
'        End Try

'    End Sub
'    Private Sub Dgv_Purchase_CellContentClick(sender As System.Object, e As DataGridViewCellEventArgs)
'        Dim senderGrid = DirectCast(sender, DataGridView)
'        If TypeOf senderGrid.Columns(e.ColumnIndex) Is DataGridViewButtonColumn AndAlso
'        e.RowIndex >= 0 Then
'            Try
'                Dim imei_ As String = Dgv_Draft.CurrentRow.Cells(9).Value.ToString
'                Dim v_ As String = Dgv_Draft.CurrentRow.Cells(1).Value.ToString
'                Dim cName_ As String = Dgv_Draft.CurrentRow.Cells(6).Value.ToString
'                Dim cAID_ As String = Dgv_Draft.CurrentRow.Cells(7).Value.ToString
'                Dim i_ As String = Dgv_Draft.CurrentRow.Cells(10).Value.ToString
'                Dim q_ As String = Dgv_Draft.CurrentRow.Cells(11).Value.ToString
'                Dim rmk_ As String = Dgv_Draft.CurrentRow.Cells(12).Value.ToString
'                Dim staff_ As String = Dgv_Draft.CurrentRow.Cells(13).Value.ToString
'                If e.ColumnIndex = 9 Then
'                    If imei_ = "Sale" And i_ = "" Then
'                        MsgBox("လက်ခံပစ္စည်းမရှိပါ။")
'                    Else
'                        getServiceItem(v_, cName_, cAID_, i_, q_, rmk_, staff_)
'                    End If
'                End If
'            Catch Ex As Exception
'                MsgBox(Ex.Message)
'            End Try
'        End If
'    End Sub
'    Private Sub load_StaffName()
'        Try
'            Dim qry As String = "Select Staff From TblStaff"
'            Dim dt As DataTable
'            Dim ds As New DataSet
'            Dim da As SQLiteDataAdapter
'            da = New SQLiteDataAdapter(qry, con_off)
'            da.Fill(ds, "E")
'            dt = ds.Tables("E")
'            Dim R As DataRow = dt.NewRow
'            R("Staff") = ""
'            dt.Rows.InsertAt(R, 0)
'            FrmAddServiceItem.cboStaffName.DataSource = dt
'            FrmAddServiceItem.cboStaffName.DisplayMember = "Staff"
'        Catch ex As Exception

'        End Try

'    End Sub
'    Public Sub getServiceItem(ByVal DrfNo As String, ByVal N_ As String, ByVal id_ As String, ByVal itm As String, ByVal qty As String, ByVal rmk As String, ByVal sta_ As String)
'        Me.Cursor = Cursors.WaitCursor
'        Try
'            Dim q_ As Integer = 0
'            Dim imei_ As String = ""
'            If itm <> "" Then
'                With FrmAddServiceItem
'                    .DraftNo = DrfNo
'                    .txtSCName.Text = N_
'                    .CAID = ChangeNumber(id_)
'                    '.cboStaffName.SelectedText = sta_
'                    .cboStaffName.SelectedIndex = .cboStaffName.FindStringExact(sta_)
'                    'For i As Integer = 0 To .cboStaffName.Items.Count - 1
'                    '    If .cboStaffName.GetItemText(.cboStaffName.Items(i)) = sta_ Then
'                    '        .cboStaffName.SelectedIndex = i
'                    '        Exit For
'                    '    End If
'                    'Next
'                    LoadCustomer(id_)
'                    .SaleDgv.Rows.Clear()
'                    Dim Qty_() As String = qty.Split("§")
'                    Dim IMEI() As String = itm.Split("§")
'                    Dim remark() As String = rmk.Split("§")
'                    If IMEI.Count > 0 Then
'                        For j As Integer = 0 To IMEI.Count - 2
'                            If IMEI(j).ToString <> "" Then
'                                .SaleDgv.Rows.Add()
'                                .SaleDgv.Rows(j).Cells(0).Value = j + 1
'                                .SaleDgv.Rows(j).Cells(1).Value = IMEI(j).ToString
'                                .SaleDgv.Rows(j).Cells(2).Value = Qty_(j).ToString
'                                .SaleDgv.Rows(j).Cells(3).Value = remark(j).ToString
'                            End If
'                        Next
'                    End If
'                    .ShowDialog()
'                End With
'            Else
'                MsgBox("Service ပစ္စည်းမရှိပါ")
'                Exit Sub
'            End If

'        Catch ex As Exception
'            MsgBox(ex.Message)
'        End Try
'        Me.Cursor = Cursors.Arrow
'    End Sub

'    Private Sub LoadCustomer(ByVal id_ As String)
'        Dim dt As DataTable
'        Dim ds As New DataSet
'        ds = New DataSet()
'        Dim da As SQLiteDataAdapter
'        da = New SQLiteDataAdapter("Select  AID,CName,PhNo,Address,Town From TblCProfile Where AID = '" & id_ & "' LIMIT 1", con_off)
'        da.Fill(ds, "A")
'        dt = ds.Tables("A")
'        If ds.Tables("A").Rows().Count > 0 Then
'            FrmAddServiceItem.CPh = ds.Tables("A").Rows(0).Item("PhNo").ToString
'            FrmAddServiceItem.CAddress = ds.Tables("A").Rows(0).Item("Address").ToString
'        End If
'    End Sub
'    Private Sub DgvMoney()
'        If x_VrInPoint = True Then
'            Dgv_Draft.Columns(5).DefaultCellStyle.Format = "N2"

'            Dgv_All.Columns(5).DefaultCellStyle.Format = "N2"
'            Dgv_All.Columns(6).DefaultCellStyle.Format = "N2"
'            Dgv_All.Columns(7).DefaultCellStyle.Format = "N2"
'        Else
'            Dgv_Draft.Columns(5).DefaultCellStyle.Format = "N0"

'            Dgv_All.Columns(5).DefaultCellStyle.Format = "N0"
'            Dgv_All.Columns(6).DefaultCellStyle.Format = "N0"
'            Dgv_All.Columns(7).DefaultCellStyle.Format = "N0"
'        End If
'    End Sub
'    Public Sub LoadIni()
'        CtrlAdd()
'        d_vrNo = ""
'        Dgv_Draft.Visible = True
'        DGV_AllList.Visible = True
'        Dgv_Item.Visible = False
'        Dgv_Service.Visible = False

'        cboSearchType.SelectedIndex = 0
'        CallDraft("0", "")

'        Dgv_All.Rows.Clear()
'        lblAmount.Text = ""
'        Label2.Text = ""
'        lblName.Text = ""
'        Label3.Visible = False
'        If x_VrInPoint = True Then
'            Dgv_All.Columns(5).DefaultCellStyle.Format = "N2"
'            Dgv_Draft.Columns(7).DefaultCellStyle.Format = "N2"
'        Else
'            Dgv_All.Columns(5).DefaultCellStyle.Format = "N0"
'            Dgv_Draft.Columns(7).DefaultCellStyle.Format = "N0"
'        End If

'        If is_ImeiUsed = True Then
'            Dgv_All.Columns(9).Visible = True
'        Else
'            Dgv_All.Columns(9).Visible = False
'        End If

'        cboSearchType.Items.Clear()
'        cboSearchType.Items.Add("အရောင်းဆိုင်ငံ့ / Preorder")
'        cboSearchType.Items.Add("အော်ဒါကောက်")
'        cboSearchType.Items.Add("အရောင်းဆိုင်ငံ့ စာရင်းများ")
'        cboSearchType.Items.Add("အော်ဒါကောက် စာရင်းများ")
'        cboSearchType.Items.Add("Service လက်ခံပစ္စည်းများ")
'        cboSearchType.SelectedIndex = 0

'        InClr()

'        btnPreOrder.ForeColor = Color.White
'        btnPreOrder.Font = Ft14b
'        'AddHandler Dgv_Draft.MouseClick, AddressOf Dgv_Draft_MouseClick
'        DgvMoney()
'        load_StaffName()
'        'DesignDGV(Dgv_All)
'    End Sub
'    Public Sub CtrlAdd()
'        AddCtrlStd = True
'        Dgv_Draft = Me.DGV_AllList
'        Dgv_All = Me.DetailsDgv
'        Dgv_Item = Me.DGVStock
'        Dgv_Service = Me.DgvService
'        If Dgv_Draft Is Nothing Then Exit Sub   ' 🔒 safety
'        'AddHandler Dgv_Draft.MouseClick, AddressOf Dgv_Draft_MouseClick
'        RemoveHandler Dgv_Draft.CellContentClick, AddressOf Dgv_Purchase_CellContentClick

'        AddHandler Dgv_Draft.CellContentClick, AddressOf Dgv_Purchase_CellContentClick

'        RemoveHandler Dgv_Draft.CellFormatting, AddressOf DgvVr_CellFormatting
'        RemoveHandler Dgv_Draft.CellClick, AddressOf DgvVr_CellClick

'        AddHandler Dgv_Draft.CellFormatting, AddressOf DgvVr_CellFormatting
'        AddHandler Dgv_Draft.CellClick, AddressOf DgvVr_CellClick
'    End Sub
'    Private Sub DgvVr_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) 'Handles DgvVr.CellFormatting
'        If e.RowIndex < 0 Then Exit Sub
'        If Dgv_Draft.Columns(e.ColumnIndex).Name = "Column15" Then
'            e.Value = My.Resources.Resources.Edit_last_edit 'details_in_dgv
'            e.FormattingApplied = True
'        End If
'    End Sub
'    Private Sub DgvVr_CellClick(sender As Object, e As DataGridViewCellEventArgs) 'Handles DgvVr.CellClick
'        If e.RowIndex < 0 Then Exit Sub
'        If Dgv_Draft.Columns(e.ColumnIndex).Name = "Column15" Then
'            GetDetails()
'        End If
'    End Sub

'    Private Sub SetToSale()
'        If Dgv_Draft.CurrentRow.Cells(1).Value.ToString <> "" Then
'            Dim rDix As Integer = Dgv_Draft.CurrentRow.Index
'            Dim VNo_ As String = Dgv_Draft.CurrentRow.Cells(1).Value.ToString
'            Dim OdType As String = Dgv_Draft.CurrentRow.Cells(8).Value.ToString
'            Dim CAID_ As String = Dgv_Draft.CurrentRow.Cells(7).Value.ToString

'            FrmDeshboard.UCFormPanel(UC_Sale, FrmDeshboard.Panel_Main)
'            UC_Sale.LoadSaleSetting()
'            If Not UC_Sale.CallSaveDraft(VNo_, OdType, CAID_) Then
'                Exit Sub
'            End If
'            UCSaleOut.U.InClr()
'            UCSaleOut.U.LoadIni()

'            UC_POut2.pnl_Draft.BackColor = Color.White
'            UC_POut2.lbl_Draft.ForeColor = Color.Black

'            'UCSaleOut.U.chk_SaleFoc.Visible = True
'            UCSaleOut.U.lbl_Discount.Visible = True
'            UCSaleOut.U.lbl_F11.Visible = True

'            FrmDeshboard.Option_Select = "Sale"
'            FrmDeshboard.btnOption.Visible = True
'        Else
'            MsgBox("Not aviliable!")
'        End If
'    End Sub
'    Private Sub ViewDetails()
'        Try
'            LoadAllDraft(Dgv_Draft.CurrentRow.Cells(1).Value.ToString)
'        Catch ex As Exception

'        End Try
'    End Sub
'    Private Sub Dele()
'        If d_vrNo = "" Then
'            MsgBox("Select voucher first!")
'            Exit Sub
'        End If
'        Try
'            Dim d2 As Integer = MessageBox.Show("You want to delete Draft?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
'            If d2 = 6 Then
'                Dim rtn As String = ""
'                Dim Val As String = Dgv_Draft.CurrentRow.Cells(8).Value.ToString
'                Dim jsonObjectnew As New JObject()
'                jsonObjectnew("rkey") = RegKey
'                jsonObjectnew("Val") = Val
'                jsonObjectnew("vno") = d_vrNo ' vno
'                jsonObjectnew("isStockQtyNoSale") = is_StockQtyNoSale
'                jsonObjectnew("RegAcNo") = RegAcNo
'                Dim jsonToSendnew As String = jsonObjectnew.ToString()
'                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/UCDraft_Delete", jsonToSendnew)
'                If responseDictnew.ContainsKey("message") Then
'                    If responseDictnew("std") = 0 Then
'                        Dgv_Draft.Rows.Remove(Dgv_Draft.CurrentRow)
'                    End If
'                    MsgBox(responseDictnew("message").ToString)
'                End If
'            End If
'        Catch ex As Exception
'        End Try
'        d_vrNo = ""
'    End Sub
'    Public Sub InClr()
'        btnPreOrder.ForeColor = Color.FromArgb(188, 188, 188)
'        btnOrder.ForeColor = Color.FromArgb(188, 188, 188)
'        btnService.ForeColor = Color.FromArgb(188, 188, 188)
'        btnPreODetails.ForeColor = Color.FromArgb(188, 188, 188)
'        btnODetails.ForeColor = Color.FromArgb(188, 188, 188)
'        btnSrvDetails.ForeColor = Color.FromArgb(188, 188, 188)

'        btnPreOrder.Font = Ft14
'        btnOrder.Font = Ft14
'        btnService.Font = Ft14
'        btnPreODetails.Font = Ft14
'        btnODetails.Font = Ft14
'        btnSrvDetails.Font = Ft14
'    End Sub
'    Private Sub UC_PDraft_Load(sender As Object, e As EventArgs) Handles Me.Load
'        DesignDGV(DGV_AllList)
'        DesignDGV(DGVStock)
'        DesignDGV(DetailsDgv)
'        DesignDGV(DgvService)
'        lblAmount.Text = "0"
'        lblName.Text = ""
'    End Sub
'    Public Async Sub CallDraftByItem(ByVal val As String)
'        Try
'            Dim jsonObject As New JObject()
'            jsonObject("RegKey") = RegKey
'            jsonObject("type") = val
'            jsonObject("LoginStore") = LoginStore
'            Dim jsonToSend As String = jsonObject.ToString()
'            Dim dt As DataTable
'            Me.Cursor = Cursors.WaitCursor
'            Dim api As ApiResult = Await PostJsonToApi_DT("Sale/CallDraftByItem_2", jsonToSend)
'            Me.Cursor = Cursors.Arrow
'            If api.Success Then
'                dt = api.Table
'            Else
'                With FrmNoData
'                    .data_ = "Error: " & api.Message & " (Code: " & api.ErrorCode & ")"
'                    .ShowDialog()
'                End With
'                Exit Sub
'            End If
'            With Dgv_Item
'                .DataSource = Nothing
'                If dt.Rows().Count > 0 Then
'                    .AutoGenerateColumns = False
'                    .ColumnCount = 6
'                    .Columns(0).DataPropertyName = "Row"
'                    .Columns(1).DataPropertyName = "BCode"
'                    .Columns(2).DataPropertyName = "StockName"
'                    .Columns(3).DataPropertyName = "Catg"
'                    .Columns(4).DataPropertyName = "sQty"
'                    .Columns(5).DataPropertyName = "UName"
'                    .DataSource = dt
'                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
'                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
'                    Rpt_Print_Label = val 'cboSearchType.Text
'                    Rpt_Print_Dgv = Dgv_Item
'                End If
'            End With
'        Catch ex As Exception
'            Me.Cursor = Cursors.Arrow
'        End Try
'    End Sub
'    Public Async Sub CallDraftByItem_AllServices(ByVal val As String)
'        Try
'            Dim jsonObject As New JObject()
'            jsonObject("RegKey") = RegKey
'            jsonObject("type") = val
'            jsonObject("LoginStore") = LoginStore
'            Dim jsonToSend As String = jsonObject.ToString()
'            Dim dt As DataTable
'            Me.Cursor = Cursors.WaitCursor
'            Dim api As ApiResult = Await PostJsonToApi_DT("Sale/CallDraftByItem_2", jsonToSend)
'            Me.Cursor = Cursors.Arrow
'            If api.Success Then
'                dt = api.Table
'            Else
'                With FrmNoData
'                    .data_ = "Error: " & api.Message & " (Code: " & api.ErrorCode & ")"
'                    .ShowDialog()
'                End With
'                Exit Sub
'            End If
'            StringToDgv(dt)
'            ' LinkItem,LinkQty,LinkRemark,LinkStaff
'        Catch ex As Exception
'            Me.Cursor = Cursors.Arrow
'        End Try
'    End Sub
'    Private Sub StringToDgv(ByVal dt_ As DataTable)
'        Dim temp_dt As DataTable = New DataTable()

'        temp_dt.Columns.AddRange(New DataColumn() {
'          New DataColumn("Row", GetType(String)),
'          New DataColumn("LinkItem", GetType(String)),
'          New DataColumn("LinkQty", GetType(String)),
'           New DataColumn("LinkRemark", GetType(String)),
'          New DataColumn("LinkStaff", GetType(String))})

'        DgvService.Rows.Clear()
'        Dim d As Integer = 0
'        For i As Integer = 0 To dt_.Rows.Count - 1
'            Dim lnkItem As String = dt_.Rows(i).Item("LinkItem").ToString
'            Dim lnkQty As String = dt_.Rows(i).Item("LinkQty").ToString
'            Dim lnkRmk As String = dt_.Rows(i).Item("LinkRemark").ToString
'            Dim lnkStaff As String = dt_.Rows(i).Item("LinkStaff").ToString
'            '==============
'            Dim itm() As String = lnkItem.Split("§")
'            Dim qty() As String = lnkQty.Split("§")
'            Dim rmk() As String = lnkRmk.Split("§")
'            Dim stf() As String = lnkStaff.Split("§")
'            If itm.Count > 0 Then
'                For j As Integer = 0 To itm.Count - 2
'                    If itm(j).ToString <> "" Then
'                        DgvService.Rows.Add()
'                        'Dgv_All.Rows(d).DefaultCellStyle.Font = Ft11
'                        DgvService.Rows(d).Cells(0).Value = j + 1
'                        DgvService.Rows(d).Cells(1).Value = itm(j).ToString
'                        DgvService.Rows(d).Cells(2).Value = qty(j).ToString & " x pcs"
'                        DgvService.Rows(d).Cells(3).Value = rmk(j).ToString
'                        DgvService.Rows(d).Cells(4).Value = stf(j).ToString
'                        DgvService.Rows(d).Height = 35
'                    End If
'                Next
'            End If
'        Next
'    End Sub
'    Public Sub LoadAllService(ByVal DrfNo As String, ByVal N_ As String, ByVal id_ As String, ByVal itm As String, ByVal qty As String, ByVal rmk As String, ByVal sta_ As String)
'        Try
'            Label2.Text = "အမည်"
'            Label3.Visible = True
'            Dgv_All.Rows.Clear()

'            Dim Qty_() As String = qty.Split("§")
'            Dim IMEI() As String = itm.Split("§")
'            Dim remark() As String = rmk.Split("§")
'            If IMEI.Count > 0 Then
'                For j As Integer = 0 To IMEI.Count - 2
'                    If IMEI(j).ToString <> "" Then
'                        Dgv_All.Rows.Add()
'                        Dgv_All.Rows(j).DefaultCellStyle.Font = Ft11
'                        Dgv_All.Rows(j).Cells(0).Value = j + 1
'                        Dgv_All.Rows(j).Cells(1).Value = "Services"
'                        If remark(j).ToString <> "" Then
'                            Dgv_All.Rows(j).Cells(2).Value = IMEI(j).ToString & ", " & remark(j).ToString
'                        Else
'                            Dgv_All.Rows(j).Cells(2).Value = IMEI(j).ToString
'                        End If
'                        Dgv_All.Rows(j).Cells(3).Value = ""
'                        Dgv_All.Rows(j).Cells(4).Value = Qty_(j).ToString & " x pcs"
'                        Dgv_All.Rows(j).Cells(5).Value = 0
'                        Dgv_All.Rows(j).Cells(6).Value = 0
'                        Dgv_All.Rows(j).Cells(7).Value = 0
'                        Dgv_All.Rows(j).Cells(8).Value = ""
'                        Dgv_All.Rows(j).Cells(9).Value = ""
'                        Dgv_All.Rows(j).Height = 40
'                    End If
'                Next
'            End If
'            'BCode,StockName,Qty,
'            Dgv_All.Columns(1).Visible = False
'            Dgv_All.Columns(2).Width = 280
'            lblAmount.Text = Tp(0)
'            lblName.Text = N_

'            Rpt_Print_Label = "Services" 'cboSearchType.Text
'            Rpt_Print_Dgv = Dgv_All
'        Catch ex As Exception
'            Me.Cursor = Cursors.Arrow
'        End Try

'    End Sub
'    Private Sub GetDetails()
'        Try
'            d_vrNo = DGV_AllList.CurrentRow.Cells(1).Value.ToString
'            Dim isSale As String = Dgv_Draft.CurrentRow.Cells(9).Value.ToString
'            If isSale = "Services" Then
'                'd_vrNo = "Services"
'                Dim imei_ As String = Dgv_Draft.CurrentRow.Cells(9).Value.ToString
'                Dim v_ As String = Dgv_Draft.CurrentRow.Cells(1).Value.ToString
'                Dim cName_ As String = Dgv_Draft.CurrentRow.Cells(6).Value.ToString
'                Dim cAID_ As String = Dgv_Draft.CurrentRow.Cells(7).Value.ToString
'                Dim i_ As String = Dgv_Draft.CurrentRow.Cells(10).Value.ToString
'                Dim q_ As String = Dgv_Draft.CurrentRow.Cells(11).Value.ToString
'                Dim rmk_ As String = Dgv_Draft.CurrentRow.Cells(12).Value.ToString
'                Dim staff_ As String = Dgv_Draft.CurrentRow.Cells(13).Value.ToString
'                LoadAllService(v_, cName_, cAID_, i_, q_, rmk_, staff_)
'            Else
'                LoadAllDraft(d_vrNo)
'            End If
'        Catch ex As Exception

'        End Try
'    End Sub
'    'Private Sub DGV_AllList_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGV_AllList.CellDoubleClick
'    '    Try
'    '        d_vrNo = DGV_AllList.CurrentRow.Cells(1).Value.ToString
'    '        Dim isSale As String = Dgv_Draft.CurrentRow.Cells(9).Value.ToString
'    '        If isSale = "Services" Then
'    '            'd_vrNo = "Services"
'    '            Dim imei_ As String = Dgv_Draft.CurrentRow.Cells(9).Value.ToString
'    '            Dim v_ As String = Dgv_Draft.CurrentRow.Cells(1).Value.ToString
'    '            Dim cName_ As String = Dgv_Draft.CurrentRow.Cells(6).Value.ToString
'    '            Dim cAID_ As String = Dgv_Draft.CurrentRow.Cells(7).Value.ToString
'    '            Dim i_ As String = Dgv_Draft.CurrentRow.Cells(10).Value.ToString
'    '            Dim q_ As String = Dgv_Draft.CurrentRow.Cells(11).Value.ToString
'    '            Dim rmk_ As String = Dgv_Draft.CurrentRow.Cells(12).Value.ToString
'    '            Dim staff_ As String = Dgv_Draft.CurrentRow.Cells(13).Value.ToString
'    '            LoadAllService(v_, cName_, cAID_, i_, q_, rmk_, staff_)
'    '        Else
'    '            LoadAllDraft(d_vrNo)
'    '        End If

'    '    Catch ex As Exception

'    '    End Try
'    'End Sub

'    Private Sub PictureBox4_Click(sender As Object, e As EventArgs) Handles BtnDelete.Click ', Label4.Click
'        Dele()
'    End Sub
'    Private Sub SetToSale_By_VrNo()
'        If d_vrNo = "" Then

'            With FrmNoData
'                .data_ = ("Select voucher first!")
'                .ShowDialog()
'            End With
'            Exit Sub
'        End If
'        Dim pos As Integer = 0
'        For i = 0 To Dgv_Draft.Rows.Count - 1
'            If Dgv_Draft.Rows(i).Cells(1).Value.ToString = d_vrNo Then
'                pos = i
'                Exit For
'            End If
'        Next
'        If pos >= 0 Then
'            'Dim VNo_ As String = Dgv_Draft.Rows(pos).Cells(1).Value.ToString
'            Dim OdType As String = Dgv_Draft.Rows(pos).Cells(8).Value.ToString
'            Dim CAID_ As String = Dgv_Draft.Rows(pos).Cells(7).Value.ToString

'            FrmDeshboard.UCFormPanel(UC_Sale, FrmDeshboard.Panel_Main)
'            UC_Sale.LoadSaleSetting()
'            If Not UC_Sale.CallSaveDraft(d_vrNo, OdType, CAID_) Then
'                Exit Sub
'            End If
'            UCSaleOut.U.InClr()
'            UCSaleOut.U.LoadIni()

'            'UCSaleOut.U.chk_SaleFoc.Visible = True
'            'UCSaleOut.U.lbl_Discount.Visible = True
'            'UCSaleOut.U.lbl_F11.Visible = True

'            FrmDeshboard.Option_Select = "Sale"
'            FrmDeshboard.btnOption.Visible = False
'            d_vrNo = ""
'        Else
'            MsgBox("No voucher in DGV!")
'            Exit Sub
'        End If
'    End Sub
'    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles BtnOpen.Click
'        SetToSale_By_VrNo()
'    End Sub

'    Public Async Sub LoadAllDraft(ByVal nSq As String)
'        Try
'            Label2.Text = "အမည်"
'            Label3.Visible = True
'            Dim jsonObject As New JObject()
'            jsonObject("RegKey") = RegKey
'            jsonObject("VrNo") = nSq
'            Dim jsonToSend As String = jsonObject.ToString()
'            Dim dt As DataTable
'            Me.Cursor = Cursors.WaitCursor
'            Dim api As ApiResult = Await PostJsonToApi_DT("Sale/LoadAllDraft_2", jsonToSend)
'            Me.Cursor = Cursors.Arrow
'            If api.Success Then
'                dt = api.Table
'            Else
'                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
'                Exit Sub
'            End If
'            Rp_SubTotal = 0
'            Rp_Discount = 0
'            Dim total As Double = 0
'            Dgv_All.Rows.Clear()
'            If dt.Rows().Count > 0 Then
'                For j = 0 To dt.Rows.Count - 1
'                    'BCode,StockName,Qty,
'                    Dgv_All.Rows.Add()
'                    Dgv_All.Rows(j).DefaultCellStyle.Font = Ft14
'                    Dgv_All.Rows(j).Cells(0).Value = j + 1
'                    Dgv_All.Rows(j).Cells(1).Value = dt.Rows(j).Item("BCode").ToString
'                    Dgv_All.Rows(j).Cells(2).Value = dt.Rows(j).Item("StockName").ToString
'                    Dgv_All.Rows(j).Cells(3).Value = dt.Rows(j).Item("dQty").ToString
'                    Dgv_All.Rows(j).Cells(4).Value = dt.Rows(j).Item("dQty").ToString & " x " & dt.Rows(j).Item("DpyPrice").ToString
'                    Dgv_All.Rows(j).Cells(5).Value = dt.Rows(j).Item("DpyPrice").ToString

'                    Dim DRate As Double = ((dt.Rows(j).Item("DpyPrice") * ChangeNumber(dt.Rows(j).Item("Discount").ToString)) / 100) 'Item("Discount")
'                    Dgv_All.Rows(j).Cells(6).Value = DRate * dt.Rows(j).Item("sQty")
'                    Dgv_All.Rows(j).Cells(7).Value = CStr(dt.Rows(j).Item("Total") - (DRate * dt.Rows(j).Item("sQty"))) '& " ks"
'                    Dgv_All.Rows(j).Cells(8).Value = dt.Rows(j).Item("CName").ToString
'                    Dgv_All.Rows(j).Cells(9).Value = dt.Rows(j).Item("ExpDate").ToString '
'                    Dgv_All.Rows(j).Height = 40
'                    total += dt.Rows(j).Item("Total")
'                    Rp_Discount += DRate * dt.Rows(j).Item("sQty")
'                    Rp_SubTotal += dt.Rows(j).Item("Total")
'                Next
'                Dgv_All.Columns(1).Visible = False
'                Dgv_All.Columns(2).Width = 280
'                lblAmount.Text = Tp(total)
'                lblName.Text = dt.Rows(0).Item("CName").ToString

'                Rpt_Print_Label = nSq 'cboSearchType.Text
'                Rpt_Print_Dgv = Dgv_All
'            End If
'        Catch ex As Exception
'            Me.Cursor = Cursors.Arrow
'        End Try

'    End Sub

'    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles BtnPPrint.Click
'        If d_vrNo = "" Then
'            MsgBox("Select voucher first!")
'            Exit Sub
'        End If
'        Dim srv As String = Dgv_All.Rows(0).Cells(1).Value '= "Services"
'        If srv = "Services" Then
'            MsgBox("Service များကို ဘောက်ချာ ထုတ်မရပါ!")
'            Exit Sub
'        End If
'        If Dgv_All.Rows().Count > 0 Then
'            Prt_Vr_DGV_2.Rows.Clear()
'            'If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
'            '#############
'            For j = 0 To Dgv_All.Rows.Count - 1
'                Prt_Vr_DGV_2.Rows.Add()
'                Prt_Vr_DGV_2.Rows(j).Cells(0).Value = Dgv_All.Rows(j).Cells(0).Value.ToString
'                Prt_Vr_DGV_2.Rows(j).Cells(1).Value = Dgv_All.Rows(j).Cells(2).Value.ToString ' Dgv_All.Rows(j).Item("Description").ToString & dt.Rows(j).Item("foc").ToString
'                'If dt.Rows(j).Item("Description").ToString = "ယခင်ကျန်ငွေ" Then
'                '    Prt_Vr_DGV_2.Rows(j).Cells(2).Value = ""
'                '    Prt_Vr_DGV_2.Rows(j).Cells(3).Value = ""
'                '    Prt_Vr_DGV_2.Rows(j).Cells(5).Value = ""
'                'Else
'                Prt_Vr_DGV_2.Rows(j).Cells(2).Value = Dgv_All.Rows(j).Cells(4).Value.ToString '  dt.Rows(j).Item("Qty").ToString
'                Prt_Vr_DGV_2.Rows(j).Cells(3).Value = Tp(Dgv_All.Rows(j).Cells(5).Value.ToString) 'Tp2(dt.Rows(j).Item("Price"))
'                Prt_Vr_DGV_2.Rows(j).Cells(4).Value = Tp(Dgv_All.Rows(j).Cells(7).Value.ToString) ' Tp2(dt.Rows(j).Item("Amount"))
'                Prt_Vr_DGV_2.Rows(j).Cells(5).Value = Tp(Dgv_All.Rows(j).Cells(6).Value.ToString) ' Tp2(dt.Rows(j).Item("Discount"))
'                'End If
'                Prt_Vr_DGV_2.Rows(j).Cells(6).Value = "" 'dt.Rows(j).Item("duPriceName").ToString
'                Prt_Vr_DGV_2.Rows(j).Cells(7).Value = "" 'dt.Rows(j).Item("foc").ToString
'            Next
'            'lblAmount.Text = Tp(total)

'            ReDim Lbl_P(9)
'            Lbl_P(0) = "Sub Total" ' dt.Rows(0).Item("L_SubTotal").ToString
'            Lbl_P(1) = "Discount" 'dt.Rows(0).Item("L_Discount").ToString
'            Lbl_P(2) = "" ' dt.Rows(0).Item("L_FOC").ToString
'            Lbl_P(3) = "" ' dt.Rows(0).Item("L_Tax").ToString
'            Lbl_P(4) = "Total" ' dt.Rows(0).Item("L_Total").ToString
'            Lbl_P(5) = "" ' dt.Rows(0).Item("L_Cash").ToString
'            Lbl_P(6) = "" ' dt.Rows(0).Item("L_Change").ToString
'            Lbl_P(7) = "" 'dt.Rows(0).Item("L_PrvAmt").ToString
'            Lbl_P(8) = "" 'dt.Rows(0).Item("L_TotalRemain").ToString
'            Lbl_P(9) = ""

'            VouFooterList = New List(Of Tuple(Of String, String, Boolean))()
'            VouFooterList.Add(Tuple.Create("Sub Total", Tp(Rp_SubTotal), False))
'            VouFooterList.Add(Tuple.Create("Discount", Tp(Rp_Discount), False))
'            VouFooterList.Add(Tuple.Create("Total", Tp(Rp_SubTotal - Rp_Discount), False))
'            'If dt.Rows(0).Item("L_Tax").ToString <> "" Then VouFooterList.Add(Tuple.Create(dt.Rows(0).Item("L_Tax").ToString, dt.Rows(0).Item("D_Tax").ToString, False))
'            '    If dt.Rows(0).Item("L_Total").ToString <> "" Then VouFooterList.Add(Tuple.Create(dt.Rows(0).Item("L_Total").ToString, dt.Rows(0).Item("D_Total").ToString, True))
'            '    If dt.Rows(0).Item("L_Cash").ToString <> "" Then VouFooterList.Add(Tuple.Create(dt.Rows(0).Item("L_Cash").ToString, dt.Rows(0).Item("D_Cash").ToString, False))
'            '    If dt.Rows(0).Item("L_Change").ToString <> "" Then VouFooterList.Add(Tuple.Create(dt.Rows(0).Item("L_Change").ToString, dt.Rows(0).Item("D_Change").ToString, False))
'            '    If dt.Rows(0).Item("L_PrvAmt").ToString <> "" Then VouFooterList.Add(Tuple.Create(dt.Rows(0).Item("L_PrvAmt").ToString, dt.Rows(0).Item("D_PrvAmt").ToString, False))
'            '    If dt.Rows(0).Item("L_TotalRemain").ToString <> "" Then VouFooterList.Add(Tuple.Create(dt.Rows(0).Item("L_TotalRemain").ToString, dt.Rows(0).Item("D_TotalRemain").ToString, False))
'            ReDim Lbl_Dta(9)
'            Lbl_Dta(0) = Tp(Rp_SubTotal)
'            Lbl_Dta(1) = Tp(Rp_Discount) ' dt.Rows(0).Item("D_Discount").ToString
'            Lbl_Dta(2) = "" ' dt.Rows(0).Item("D_FOC").ToString '"" PrvAmt
'            Lbl_Dta(3) = "" ' dt.Rows(0).Item("D_Tax").ToString
'            Lbl_Dta(4) = Tp(Rp_SubTotal - Rp_Discount) ' dt.Rows(0).Item("D_Total").ToString
'            Lbl_Dta(5) = "" 'dt.Rows(0).Item("D_Cash").ToString
'            Lbl_Dta(6) = "" 'dt.Rows(0).Item("D_Change").ToString
'            Lbl_Dta(7) = "" 'dt.Rows(0).Item("D_PrvAmt").ToString
'            Lbl_Dta(8) = "" ' dt.Rows(0).Item("D_TotalRemain").ToString
'            Lbl_Dta(9) = ""
'            'L_SubTotal, L_Discount, L_FOC, L_Tax, L_Total, L_Cash, L_Change, L_PrvAmt, L_TotalRemain, D_SubTotal, D_Discount, D_FOC, D_Tax, D_Total, D_Cash, D_Change,
'            '             D_PrvAmt, D_TotalRemain
'            ReDim V_lbl(8)

'            V_lbl(0) = lblName.Text ' dt.Rows(0).Item("CName").ToString
'            V_lbl(1) = "" ' dt.Rows(0).Item("CAddress").ToString
'            V_lbl(2) = "" 'dt.Rows(0).Item("CPh").ToString
'            V_lbl(3) = "Pre_Print" ' dt.Rows(0).Item("VrNo").ToString
'            V_lbl(4) = Today.Date.ToString '& " : " &  dt.Rows(0).Item("DTime").ToString
'            V_lbl(5) = RegAcNo ' LoginCashAccount ' dt.Rows(0).Item("Cashier").ToString
'            V_lbl(6) = "" 'Tp(ChangeNumber(txtTotalQty.Text))
'            V_lbl(7) = "0"
'            V_lbl(8) = ""
'            'lblName.Text = dt.Rows(0).Item("CName").ToString
'            'lblVrNo.Text = dt.Rows(0).Item("VrNo").ToString
'            Global_Print(Lbl_P, Lbl_Dta, V_lbl, True, x_PrinterName, x_CrPrintVrSize, V_lbl(0), 1, x_CrPrintStyle, x_VrInDis)
'            Prt_Vr_DGV_2.Rows.Clear()
'            lblName.Text = ""
'            'lblVrNo.Text = ""
'            lblAmount.Text = "0"

'            'Else
'            '    MsgBox("အရောင်း ဘောင်ချာမရှိပါ ( " & v1 & " )  reprint ထုတ်လို့မရပါ။")
'        End If
'        'End If
'    End Sub

'    Private Sub cboSearchType_DropDownClosed(sender As Object, e As EventArgs) Handles cboSearchType.DropDownClosed
'        Select Case cboSearchType.Text
'            Case "အရောင်းဆိုင်ငံ့ / Preorder" '"အရောင်းဆိုင်းငံ့ / Preorder"
'                Dgv_Draft.Visible = True
'                DGV_AllList.Visible = True
'                Dgv_Item.Visible = False
'                Dgv_Service.Visible = False
'                CallDraft("0", "")
'            'Case "အော်ဒါကောက် / Service" '"အော်ဒါကောက်"
'            Case "အော်ဒါကောက်" '"အော်ဒါကောက်"
'                Dgv_Draft.Visible = True
'                DGV_AllList.Visible = True
'                Dgv_Item.Visible = False
'                Dgv_Service.Visible = False
'                CallDraft("1", "")
'            'Case "Distribution Order"
'            '    Dgv_Draft.Visible = True
'            '    DGV_AllList.Visible = True
'            '    Dgv_Item.Visible = False
'            '    CallDraft("2")
'            Case "အော်ဒါကောက် စာရင်းများ" '"အော်ဒါ ကုန်ပစ္စည်းစာရင်း"
'                Dgv_Draft.Visible = False
'                DGV_AllList.Visible = False
'                Dgv_Item.Visible = True
'                CallDraftByItem("1")
'            Case "အရောင်းဆိုင်ငံ့ စာရင်းများ" '"အရောင်းဆိုင်းငံ့ ကုန်ပစ္စည်းစာရင်း"
'                Dgv_Draft.Visible = False
'                DGV_AllList.Visible = False
'                Dgv_Item.Visible = True
'                CallDraftByItem("0")
'            Case "Service လက်ခံပစ္စည်းများ"
'                Dgv_Draft.Visible = True
'                DGV_AllList.Visible = True
'                Dgv_Item.Visible = False
'                CallDraft("0", "1")
'        End Select
'    End Sub

'    Private Sub btnOrder_Click(sender As Object, e As EventArgs) Handles btnOrder.Click
'        InClr()
'        btnOrder.ForeColor = Color.White
'        btnOrder.Font = Ft14b
'        Dgv_Draft.Visible = True
'        DGV_AllList.Visible = True
'        Dgv_Item.Visible = False
'        Dgv_Service.Visible = False
'        CallDraft("1", "")
'    End Sub

'    Private Sub btnService_Click(sender As Object, e As EventArgs) Handles btnService.Click
'        InClr()
'        btnService.ForeColor = Color.White
'        btnService.Font = Ft14b
'        Dgv_Draft.Visible = True
'        DGV_AllList.Visible = True
'        Dgv_Item.Visible = False
'        Dgv_Service.Visible = False
'        CallDraft("0", "1")
'    End Sub

'    Private Sub btnPreODetails_Click(sender As Object, e As EventArgs) Handles btnPreODetails.Click
'        InClr()

'        btnPreODetails.ForeColor = Color.White
'        btnPreODetails.Font = Ft14b
'        Dgv_Draft.Visible = False
'        DGV_AllList.Visible = False
'        Dgv_Item.Visible = True
'        Dgv_Service.Visible = False
'        CallDraftByItem("0")
'    End Sub

'    Private Sub btnODetails_Click(sender As Object, e As EventArgs) Handles btnODetails.Click
'        InClr()
'        btnODetails.ForeColor = Color.White
'        btnODetails.Font = Ft14b
'        Dgv_Draft.Visible = False
'        DGV_AllList.Visible = False
'        Dgv_Item.Visible = True
'        Dgv_Service.Visible = False
'        CallDraftByItem("1")
'    End Sub
'    Private Sub btnSrvDetails_Click(sender As Object, e As EventArgs) Handles btnSrvDetails.Click
'        InClr()
'        btnSrvDetails.ForeColor = Color.White
'        btnSrvDetails.Font = Ft14b
'        Dgv_Draft.Visible = False
'        DGV_AllList.Visible = False
'        Dgv_Item.Visible = False
'        Dgv_Service.Visible = True
'        CallDraftByItem_AllServices("2")
'    End Sub
'    Private Sub btnPreOrder_Click(sender As Object, e As EventArgs) Handles btnPreOrder.Click
'        InClr()
'        btnPreOrder.ForeColor = Color.White
'        btnPreOrder.Font = Ft14b
'        Dgv_Draft.Visible = True
'        DGV_AllList.Visible = True
'        Dgv_Item.Visible = False

'        CallDraft("0", "")
'    End Sub
'End Class
