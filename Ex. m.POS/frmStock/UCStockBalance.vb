
'Imports System.Data.SqlClient
'Imports System.Data.SQLite
'Imports System.Drawing.Printing
'Imports System.Management
'Imports System.Threading
'Imports Newtonsoft.Json.Linq
'Public Class UCStockBalance
'    Dim U As UCStockBalance
'    Private _toolTip As New ToolTip()
'    Public Shared Dgv_1 As DataGridView

'    Private AID_, bCode_, StName_, Store_, Catg_, Unit_, Qty_ As String
'    Private isConvertion As Integer
'    Private isCosign As Integer
'    Private isImei As Integer

'    Private GridPrinter As DataGridPrinter
'    Public Sub New()
'        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
'            'Throw New Exception("UCRegisterItem must be created on STA thread")
'            Exit Sub
'        End If
'        InitializeComponent()
'        U = Me
'        'InitializeComponent()
'        'U = Me
'    End Sub

'    Public Sub LoadIni()
'        CtrlAdd()

'        Dgv_1.Visible = True
'        Dgv_1.Columns(4).DefaultCellStyle.Format = "N2"
'        Dgv_1.Columns(5).DefaultCellStyle.Format = "N2"
'        Dgv_1.Columns(6).DefaultCellStyle.Format = "N2"
'        Dgv_1.Columns(7).DefaultCellStyle.Format = "N2"

'        DgvDetails.Columns(1).DefaultCellStyle.Format = "N2"
'        DgvDetails.Columns(2).DefaultCellStyle.Format = "N2"
'        DgvDetails.Rows.Clear()
'    End Sub

'    Private Sub UCRtnEdit_Load(sender As Object, e As EventArgs) Handles Me.Load

'        DesignDGV(DataGridView1)
'        DesignDGV_Bw(DgvDetails)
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
'    Private Sub DesignDGV_Bw(ByVal dgv As DataGridView)
'        With dgv
'            .RowTemplate.Height = 38
'            .BorderStyle = BorderStyle.None
'            .DefaultCellStyle.Font = Ft14
'            .ColumnHeadersDefaultCellStyle.Font = Ft14b
'            .ColumnHeadersDefaultCellStyle.ForeColor = Color.Black
'            '.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(125, 125, 125)
'            '.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(125, 125, 125)
'            '.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(125, 125, 125)
'            '.ColumnHeadersDefaultCellStyle.ForeColor = Color.White

'            .AlternatingRowsDefaultCellStyle.BackColor = Color.White '  Color.FromArgb(247, 247, 247) '  Color.WhiteSmoke

'            .GridColor = Color.FromArgb(190, 190, 190)
'            .DefaultCellStyle.BackColor = Color.White '  Color.FromArgb(247, 247, 247) 'Color.FromArgb(218, 218, 218)
'            .DefaultCellStyle.ForeColor = Color.Black
'            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(247, 247, 247)  ' Color.FromArgb(212, 228, 243)
'            .DefaultCellStyle.SelectionForeColor = Color.Black
'        End With
'    End Sub
'    'Public Async Sub StockBalance()
'    '    DgvDetails.Rows.Clear()
'    '    DataClrs()
'    '    Dim dts As String = "" ' New Date(Today.Year, Today.Month, 1)   ' လ current ရဲ့ 1ရက်
'    '    Dim dte As String = "" 'Today.ToString("yyyy-MM-dd")         ' လက်ရှိ Date အပြည့်
'    '    Select Case cboDate.Text
'    '        Case "Today"
'    '            dts = Today.ToString("yyyy-MM-dd")
'    '            dte = Today.ToString("yyyy-MM-dd")
'    '        Case "This Week"
'    '            Dim today As Date = Date.Today
'    '            Dim dow As Integer = CInt(today.DayOfWeek)
'    '            Dim offset As Integer = If(dow = 0, -6, (1 - dow))

'    '            Dim startOfWeek As Date = today.AddDays(offset)
'    '            Dim endOfWeek As Date = startOfWeek.AddDays(6)

'    '            ' ဒီလထဲမှာ Clamp လုပ်ချင်ရင်
'    '            Dim firstDayOfMonth As Date = New Date(today.Year, today.Month, 1)
'    '            Dim lastDayOfMonth As Date = firstDayOfMonth.AddMonths(1).AddDays(-1)

'    '            If startOfWeek < firstDayOfMonth Then
'    '                startOfWeek = firstDayOfMonth
'    '            End If
'    '            If endOfWeek > lastDayOfMonth Then
'    '                endOfWeek = lastDayOfMonth
'    '            End If
'    '            dts = startOfWeek.ToString("yyyy-MM-dd")
'    '            dte = endOfWeek.ToString("yyyy-MM-dd")
'    '        Case "This Month"
'    '            Dim mth As Date = New Date(Today.Year, Today.Month, 1)
'    '            dts = mth.ToString("yyyy-MM-dd")
'    '            dte = mth.AddMonths(1).AddDays(-1).ToString("yyyy-MM-dd")
'    '        Case "Custom"
'    '            dts = txtSDate.Value.ToString("yyyy-MM-dd")
'    '            dte = txtEDate.Value.ToString("yyyy-MM-dd")
'    '    End Select
'    '    'Dim dts As String = txtSDate.Value.ToString("yyyy-MM-dd")
'    '    'Dim dte As String = txtEDate.Value.ToString("yyyy-MM-dd")

'    '    Dim strBlcType As String = cboBlcType.Text
'    '    Dim strBlcSerch As String = CboBlcSerch.Text
'    '    Dim strBlcStore As String = cboBlcStore.Text
'    '    strBlcType = If(String.IsNullOrWhiteSpace(strBlcType), "NULL", strBlcType)
'    '    strBlcSerch = If(String.IsNullOrWhiteSpace(strBlcSerch), "NULL", strBlcSerch)
'    '    strBlcStore = If(String.IsNullOrWhiteSpace(strBlcStore), "NULL", strBlcStore)
'    '    Dim jsonObject As New JObject()
'    '    jsonObject("RegKey") = RegKey
'    '    jsonObject("LoginStore") = LoginStore
'    '    jsonObject("cboBlcType") = strBlcType
'    '    jsonObject("CboBlcSerch") = strBlcSerch
'    '    jsonObject("cboBlcStore") = strBlcStore
'    '    jsonObject("dts") = dts
'    '    jsonObject("dte") = dte
'    '    Dim jsonToSend As String = jsonObject.ToString()
'    '    Dim dt As DataTable
'    '    Me.Cursor = Cursors.WaitCursor
'    '    Dim api As ApiResult = Await PostJsonToApi_DT("Stock/StockBalance_2", jsonToSend)
'    '    Me.Cursor = Cursors.Arrow
'    '    If api.Success Then
'    '        dt = api.Table
'    '    Else
'    '        MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
'    '        Exit Sub
'    '    End If
'    '    Dgv_1.DataSource = Nothing
'    '    Try
'    '        With Dgv_1
'    '            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
'    '                .AutoGenerateColumns = False
'    '                .ColumnCount = 28
'    '                .Columns(0).DataPropertyName = "Row"
'    '                .Columns(1).DataPropertyName = "Barcode"
'    '                .Columns(2).DataPropertyName = "StockName"
'    '                .Columns(3).DataPropertyName = "Store"
'    '                .Columns(4).DataPropertyName = "Opening"
'    '                .Columns(5).DataPropertyName = "InTotal"
'    '                .Columns(6).DataPropertyName = "OutTotal"
'    '                .Columns(7).DataPropertyName = "Closing"
'    '                .Columns(8).DataPropertyName = "AID"
'    '                .Columns(9).DataPropertyName = "Pur"
'    '                .Columns(10).DataPropertyName = "ConvIn"
'    '                .Columns(11).DataPropertyName = "TranIn"
'    '                .Columns(12).DataPropertyName = "Refund"
'    '                .Columns(13).DataPropertyName = "AdjIn"
'    '                .Columns(14).DataPropertyName = "Sale"
'    '                .Columns(15).DataPropertyName = "TranOut" ' TrnOut
'    '                .Columns(16).DataPropertyName = "Dmg" ' Damage
'    '                .Columns(17).DataPropertyName = "Usg" 'Usage
'    '                .Columns(18).DataPropertyName = "ConvOut" 'Conv
'    '                .Columns(19).DataPropertyName = "Rtn"
'    '                .Columns(20).DataPropertyName = "Ord"
'    '                .Columns(21).DataPropertyName = "AdjOut"
'    '                .Columns(22).DataPropertyName = "UName"
'    '                .Columns(23).DataPropertyName = "Qty"
'    '                .Columns(24).DataPropertyName = "Catg"
'    '                .Columns(25).DataPropertyName = "isConversion"
'    '                .Columns(26).DataPropertyName = "isConsign"
'    '                .Columns(27).DataPropertyName = "isImei"
'    '                .Columns(25).Visible = False
'    '                .Columns(26).Visible = False
'    '                .Columns(27).Visible = False
'    '                .DataSource = dt
'    '            End If
'    '        End With

'    '        Rpt_Print_Label = "အရေအတွက်ညှိ"
'    '        Rpt_Print_Dgv = Dgv_1
'    '    Catch ex As Exception
'    '        Me.Cursor = Cursors.Arrow
'    '        MsgBox("Error: " & ex.Message)
'    '    End Try
'    'End Sub
'    Public Async Sub FindStockBalance(ByVal dts As String, ByVal dte As String, ByVal strBlcType As String, ByVal strBlcSerch As String, ByVal strBlcStore As String, ByVal SrhInfo As String)
'        DgvDetails.Rows.Clear()
'        DataClrs()
'        lblSearchInfo.Text = ""
'        Dim jsonObject As New JObject()
'        jsonObject("RegKey") = RegKey
'        jsonObject("LoginStore") = LoginStore
'        jsonObject("cboBlcType") = strBlcType
'        jsonObject("CboBlcSerch") = strBlcSerch
'        jsonObject("cboBlcStore") = strBlcStore
'        jsonObject("dts") = dts
'        jsonObject("dte") = dte
'        Dim jsonToSend As String = jsonObject.ToString()
'        Dim dt As DataTable
'        Me.Cursor = Cursors.WaitCursor
'        Dim api As ApiResult = Await PostJsonToApi_DT("Stock/StockBalance_2", jsonToSend)
'        Me.Cursor = Cursors.Arrow
'        If api.Success Then
'            dt = api.Table
'        Else
'            With FrmWarrningDialog
'                .lblData.Text = ("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
'                .ShowDialog()
'            End With
'            'MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
'            Exit Sub
'        End If
'        'Dgv_1.DataSource = Nothing
'        Dgv_1.Rows.Clear()
'        Try
'            With Dgv_1
'                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
'                    lblSearchInfo.Text = SrhInfo
'                    For j = 0 To dt.Rows.Count - 1
'                        .Rows.Add()
'                        .Rows(j).Cells(0).Value = dt.Rows(j).Item("Row").ToString
'                        .Rows(j).Cells(1).Value = dt.Rows(j).Item("Barcode").ToString
'                        .Rows(j).Cells(2).Value = dt.Rows(j).Item("StockName").ToString
'                        .Rows(j).Cells(3).Value = dt.Rows(j).Item("Store").ToString
'                        .Rows(j).Cells(4).Value = dt.Rows(j).Item("Opening")
'                        .Rows(j).Cells(5).Value = dt.Rows(j).Item("InTotal")
'                        .Rows(j).Cells(6).Value = dt.Rows(j).Item("OutTotal")
'                        .Rows(j).Cells(7).Value = dt.Rows(j).Item("Closing")
'                        .Rows(j).Cells(8).Value = dt.Rows(j).Item("AID")
'                        .Rows(j).Cells(9).Value = dt.Rows(j).Item("Pur")
'                        .Rows(j).Cells(10).Value = dt.Rows(j).Item("ConvIn")
'                        .Rows(j).Cells(11).Value = dt.Rows(j).Item("TranIn")
'                        .Rows(j).Cells(12).Value = dt.Rows(j).Item("Refund")
'                        .Rows(j).Cells(13).Value = dt.Rows(j).Item("AdjIn")
'                        .Rows(j).Cells(14).Value = dt.Rows(j).Item("Sale")
'                        .Rows(j).Cells(15).Value = dt.Rows(j).Item("TranOut")
'                        .Rows(j).Cells(16).Value = dt.Rows(j).Item("Dmg")
'                        .Rows(j).Cells(17).Value = dt.Rows(j).Item("Usg")
'                        .Rows(j).Cells(18).Value = dt.Rows(j).Item("ConvOut")
'                        .Rows(j).Cells(19).Value = dt.Rows(j).Item("Rtn")
'                        .Rows(j).Cells(20).Value = dt.Rows(j).Item("Ord")
'                        .Rows(j).Cells(21).Value = dt.Rows(j).Item("AdjOut")
'                        .Rows(j).Cells(22).Value = dt.Rows(j).Item("UName")
'                        .Rows(j).Cells(23).Value = dt.Rows(j).Item("Qty")
'                        .Rows(j).Cells(24).Value = dt.Rows(j).Item("Catg").ToString
'                        .Rows(j).Cells(25).Value = dt.Rows(j).Item("isConversion")
'                        .Rows(j).Cells(26).Value = dt.Rows(j).Item("isConsign")
'                        .Rows(j).Cells(27).Value = dt.Rows(j).Item("isImei")
'                    Next

'                End If
'            End With
'            'Dgv_1.Columns(28).HeaderText = "Details"
'            'Dgv_1.Columns(28).colum
'            Rpt_Print_Label = "အရေအတွက်ညှိ"
'            Rpt_Print_Dgv = Dgv_1
'        Catch ex As Exception
'            Me.Cursor = Cursors.Arrow
'            With FrmWarrningDialog
'                .lblData.Text = ("Error: " & ex.Message)
'                .ShowDialog()
'            End With
'            'MsgBox("Error: " & ex.Message)
'        End Try
'    End Sub
'    Private Sub DataClrs()
'        Qty_ = ""
'        AID_ = ""
'        bCode_ = ""
'        Store_ = ""
'        Catg_ = ""
'        Unit_ = ""
'        StName_ = ""
'        lblStockName.Text = ""
'        lblTotalQty.Text = "0"
'        lblTotalIn.Text = "0"
'        lblTotalOut.Text = "0"
'        isConvertion = 0
'    End Sub
'    Private Async Sub Button3_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
'        If AID_ = "" Or bCode_ = "" Or Store_ = "" Or Catg_ = "" Or StName_ = "" Then
'            'MsgBox("Select data first")
'            With FrmNoData
'                .data_ = ("Select data first")
'                .ShowDialog()
'            End With
'            Exit Sub
'        End If
'        Try
'            'Dim isConvert As Integer = ChangeNumber(Dgv_Row.CurrentRow.Cells(12).Value.ToString)
'            Dim Qty_2 As Double = ChangeNumber(Qty_)
'            'If isConvertion = 0 Then
'            If Qty_2 > 0.0001 Or Qty_2 < 0 Then
'                With frmQtyNotEnoung
'                    .lblData.Text = "ဖျက်မရပါ၊ လက်ကျန်အရေအတွက်ရှိနေပါသည်။"
'                    .ShowDialog()
'                End With
'                'MsgBox("ဖျက်မရပါ၊ လက်ကျန်အရေအတွက်ရှိနေပါသည်။")
'                Exit Sub
'            End If

'            With FrmYesNoDiaglo
'                .lblStatus.Text = StName_ & " အားဖျက်မည်?"
'                .ShowDialog()
'                If .isYes = False Then
'                    Exit Sub
'                End If
'            End With

'            Dim rtn As String = ""
'            Dim jsonObject As New JObject()
'            jsonObject("Rkey") = RegKey
'            jsonObject("bcode") = bCode_
'            jsonObject("store") = Store_
'            jsonObject("user") = RegAcNo
'            jsonObject("isconver") = isConvertion
'            jsonObject("stkname") = StName_
'            Dim jsonToSend As String = jsonObject.ToString()
'            Dim dt As DataTable
'            Dim api As ApiResult = Await PostJsonToApi_DT("Stock/sp_DeleteConversionItemdt_2", jsonToSend)
'            If api.Success Then
'                rtn = api.val_1
'            Else
'                With FrmNoData
'                    .data_ = ("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
'                    .ShowDialog()
'                End With
'                Exit Sub
'                'MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
'                'Exit Sub
'            End If
'            DataClrs()
'            If rtn = "Success" Then
'                'MsgBox("Delete Complete!")
'                With FrmNoData
'                    .data_ = ("Delete Complete!")
'                    .ShowDialog()
'                End With
'                DataGridView1.Rows.Remove(DataGridView1.CurrentRow)
'            Else
'                'MsgBox(rtn)
'                With FrmNoData
'                    .data_ = rtn
'                    .ShowDialog()
'                End With
'            End If
'        Catch Ex As Exception

'        End Try
'    End Sub
'    Public Sub CtrlAdd()
'        Dgv_1 = Me.DataGridView1

'        RemoveHandler Dgv_1.CellFormatting, AddressOf Dgv_1_CellFormatting
'        RemoveHandler Dgv_1.CellClick, AddressOf Dgv_1_CellClick

'        AddHandler Dgv_1.CellFormatting, AddressOf Dgv_1_CellFormatting
'        AddHandler Dgv_1.CellClick, AddressOf Dgv_1_CellClick

'    End Sub

'    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
'        FrmFindStockBalance2.ShowDialog()
'    End Sub

'    Public Sub CtrlRemove()
'        'RemoveHandler Dgv_StkAdj.EditingControlShowing, AddressOf DataGridView1_EditingControlShowing
'        Dgv_1 = Me.DataGridView1
'    End Sub
'    Private Sub UCRtnEdit_Leave(sender As Object, e As EventArgs) Handles Me.Leave
'        CtrlRemove()
'    End Sub
'    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btnStkAdj.Click
'        If isConvertion = 1 Or isCosign = 1 Or isImei = 1 Then
'            With FrmNoData
'                .data_ = ("လက်ဆောင်ပစ္စည်း, Git Set နှင့် IMEI ပါဝင်သော ပစ္စည်းများကို အရေအတွက်ညှိမရပါ။")
'                .ShowDialog()
'            End With
'            'MsgBox("လက်ဆောင်ပစ္စည်း, Git Set နှင့် IMEI ပါဝင်သော ပစ္စည်းများကို အရေအတွက်ညှိမရပါ။")
'            Exit Sub
'        End If

'        If AID_ = "" Or bCode_ = "" Or Store_ = "" Or Catg_ = "" Or StName_ = "" Then
'            'MsgBox("Select data first")
'            With FrmNoData
'                .data_ = "Select data first"
'                .ShowDialog()
'            End With
'            Exit Sub
'        End If

'        Dim Qty As Double = ChangeNumber(lblTotalQty.Text)
'        With FrmAdjustStock
'            .txtQty.Text = Qty
'            .lblUnit.Text = DataGridView1.CurrentRow.Cells(22).Value.ToString
'            .ShowDialog()
'            Qty = ChangeNumber(.txtQty.Text)
'        End With
'        If AID_ <> "" And bCode_ <> "" And FrmAdjustStock.isOk Then
'            AdjQty(Qty)
'        Else
'            With FrmNoData
'                .data_ = ("Update cancel!")
'                .ShowDialog()
'            End With
'            'MsgBox("Update cancel!")
'        End If
'    End Sub
'    Private Sub AdjQty(ByVal eQty As Double)
'        Me.Cursor = Cursors.Hand
'        Dim ins_ajd As String = ""
'        Dim exq_c As String = ""
'        Dim imei As Integer = 0
'        If is_ImeiUsed Then imei = 1
'        Dim exp As Integer = 0
'        If is_ExpiredUsed Then exp = 1
'        Dim jsonObjectnew As New JObject()
'        jsonObjectnew("rkey") = RegKey
'        jsonObjectnew("RegAcNo") = RegAcNo
'        jsonObjectnew("is_ExpireUsed") = exp
'        jsonObjectnew("isIMEIUsed") = imei
'        jsonObjectnew("LoginDate") = LoginDate.ToString("yyyy-MM-dd")
'        'jsonObjectnew("address") = JArray.FromObject(orderList)
'        jsonObjectnew("oQty") = ChangeNumber(Qty_).ToString
'        jsonObjectnew("eQty") = eQty.ToString
'        jsonObjectnew("b_") = bCode_ 'Barcode
'        jsonObjectnew("st_") = StName_ 'StockName
'        jsonObjectnew("ctg_") = Catg_ 'Catg
'        jsonObjectnew("u_") = Unit_ 'Unit
'        jsonObjectnew("s_") = Store_ 'Store
'        jsonObjectnew("AID") = AID_ 'Store

'        Dim jsonToSendnew As String = jsonObjectnew.ToString()
'        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Stock/DoStkAdj", jsonToSendnew)
'        If responseDictnew.ContainsKey("message") Then
'            If responseDictnew("std") = 0 Then
'                Dgv_1.Rows.Remove(Dgv_1.CurrentRow)
'                Me.Cursor = Cursors.Arrow
'                DataClrs()
'                DgvDetails.Rows.Clear()
'            End If
'            MsgBox(responseDictnew("message").ToString)
'        End If
'    End Sub
'    Private Sub Button3_Click_1(sender As Object, e As EventArgs) Handles Button3.Click
'        Try
'            Exp_Excel()
'        Catch ex As Exception

'        End Try
'    End Sub
'    Private Sub Dgv_1_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) 'Handles DgvVr.CellFormatting
'        If e.RowIndex < 0 Then Exit Sub
'        If Dgv_1.Columns(e.ColumnIndex).Name = "Column21" Then
'            e.Value = My.Resources.Resources.Edit_last_edit
'            e.FormattingApplied = True
'        End If
'    End Sub
'    Private Sub Dgv_1_CellClick(sender As Object, e As DataGridViewCellEventArgs) 'Handles DgvVr.CellClick
'        If e.RowIndex < 0 Then Exit Sub
'        If Dgv_1.Columns(e.ColumnIndex).Name = "Column21" Then
'            GetDetails()
'        End If
'    End Sub
'    Private Sub GetDetails() ' DataGridView1_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellDoubleClick
'        Try

'            AID_ = DataGridView1.CurrentRow.Cells(8).Value.ToString
'            bCode_ = DataGridView1.CurrentRow.Cells(1).Value.ToString
'            Store_ = DataGridView1.CurrentRow.Cells(3).Value.ToString
'            Catg_ = DataGridView1.CurrentRow.Cells(24).Value.ToString
'            Unit_ = DataGridView1.CurrentRow.Cells(22).Value.ToString
'            StName_ = DataGridView1.CurrentRow.Cells(2).Value.ToString
'            Qty_ = DataGridView1.CurrentRow.Cells(23).Value.ToString
'            lblTotalQty.Text = Qty_
'            lblTotalIn.Text = DataGridView1.CurrentRow.Cells(5).Value.ToString
'            lblTotalOut.Text = DataGridView1.CurrentRow.Cells(6).Value.ToString

'            isConvertion = ChangeNumber(DataGridView1.CurrentRow.Cells(25).Value.ToString)
'            isCosign = ChangeNumber(DataGridView1.CurrentRow.Cells(26).Value.ToString)
'            isImei = ChangeNumber(DataGridView1.CurrentRow.Cells(27).Value.ToString)
'            lblStockName.Text = StName_
'            DgvDetails.Rows.Clear()
'            DgvDetails.Columns(2).HeaderText = "In - " & DataGridView1.CurrentRow.Cells(5).Value.ToString & " pcs"
'            DgvDetails.Columns(3).HeaderText = "Out - " & DataGridView1.CurrentRow.Cells(6).Value.ToString & " pcs"
'            If AID_ <> "" And bCode_ <> "" Then
'                With DgvDetails
'                    Dim k As Integer = 0
'                    .Rows.Add()
'                    .Rows(k).Cells(0).Value = k + 1
'                    .Rows(k).Cells(0 + 1).Value = "အဝယ်"
'                    .Rows(k).Cells(1 + 1).Value = DataGridView1.CurrentRow.Cells(9).Value
'                    .Rows(k).Cells(2 + 1).Value = "0"
'                    .Rows(k).Height = 38
'                    '--------------------
'                    k += 1
'                    .Rows.Add()
'                    .Rows(k).Cells(0).Value = k + 1
'                    .Rows(k).Cells(0 + 1).Value = "လက်ဆောင်ခြင်း"
'                    .Rows(k).Cells(1 + 1).Value = DataGridView1.CurrentRow.Cells(10).Value
'                    .Rows(k).Cells(2 + 1).Value = "0"
'                    .Rows(k).Height = 38
'                    '--------------------
'                    k += 1
'                    .Rows.Add()
'                    .Rows(k).Cells(0).Value = k + 1
'                    .Rows(k).Cells(0 + 1).Value = "အပြောင်းအရွှေ့"
'                    .Rows(k).Cells(1 + 1).Value = DataGridView1.CurrentRow.Cells(11).Value
'                    .Rows(k).Cells(2 + 1).Value = "0"
'                    .Rows(k).Height = 38
'                    '--------------------
'                    k += 1
'                    .Rows.Add()
'                    .Rows(k).Cells(0).Value = k + 1
'                    .Rows(k).Cells(0 + 1).Value = "အရောင်းငွေပြန်အမ်း"
'                    .Rows(k).Cells(1 + 1).Value = DataGridView1.CurrentRow.Cells(12).Value
'                    .Rows(k).Cells(2 + 1).Value = "0"
'                    .Rows(k).Height = 38
'                    '--------------------
'                    k += 1
'                    .Rows.Add()
'                    .Rows(k).Cells(0).Value = k + 1
'                    .Rows(k).Cells(0 + 1).Value = "အရေအတွက်ညှိ"
'                    .Rows(k).Cells(1 + 1).Value = DataGridView1.CurrentRow.Cells(13).Value
'                    .Rows(k).Cells(2 + 1).Value = "0"
'                    .Rows(k).Height = 38

'                    '-------------------- Out
'                    k += 1
'                    .Rows.Add()
'                    .Rows(k).Cells(0).Value = k + 1
'                    .Rows(k).Cells(0 + 1).Value = "အရောင်း"
'                    .Rows(k).Cells(1 + 1).Value = "0"
'                    .Rows(k).Cells(2 + 1).Value = DataGridView1.CurrentRow.Cells(14).Value
'                    .Rows(k).Height = 38
'                    '-------------------- 
'                    k += 1
'                    .Rows.Add()
'                    .Rows(k).Cells(0).Value = k + 1
'                    .Rows(k).Cells(0 + 1).Value = "အပြောင်းအရွှေ့"
'                    .Rows(k).Cells(1 + 1).Value = "0"
'                    .Rows(k).Cells(2 + 1).Value = DataGridView1.CurrentRow.Cells(15).Value
'                    .Rows(k).Height = 38
'                    '-------------------- 
'                    k += 1
'                    .Rows.Add()
'                    .Rows(k).Cells(0).Value = k + 1
'                    .Rows(k).Cells(0 + 1).Value = "ဆိုင်သုံး"
'                    .Rows(k).Cells(1 + 1).Value = "0"
'                    .Rows(k).Cells(2 + 1).Value = DataGridView1.CurrentRow.Cells(16).Value
'                    .Rows(k).Height = 38
'                    '-------------------- 
'                    k += 1
'                    .Rows.Add()
'                    .Rows(k).Cells(0).Value = k + 1
'                    .Rows(k).Cells(0 + 1).Value = "ပျက်စီး"
'                    .Rows(k).Cells(1 + 1).Value = "0"
'                    .Rows(k).Cells(2 + 1).Value = DataGridView1.CurrentRow.Cells(17).Value
'                    .Rows(k).Height = 38
'                    '-------------------- 
'                    k += 1
'                    .Rows.Add()
'                    .Rows(k).Cells(0).Value = k + 1
'                    .Rows(k).Cells(0 + 1).Value = "လက်ဆောင်ခြင်း"
'                    .Rows(k).Cells(1 + 1).Value = "0"
'                    .Rows(k).Cells(2 + 1).Value = DataGridView1.CurrentRow.Cells(18).Value
'                    .Rows(k).Height = 38
'                    '-------------------- 
'                    k += 1
'                    .Rows.Add()
'                    .Rows(k).Cells(0).Value = k + 1
'                    .Rows(k).Cells(0 + 1).Value = "အဝယ်ပြန်ပို့"
'                    .Rows(k).Cells(1 + 1).Value = "0"
'                    .Rows(k).Cells(2 + 1).Value = DataGridView1.CurrentRow.Cells(19).Value
'                    .Rows(k).Height = 38
'                    '-------------------- 
'                    k += 1
'                    .Rows.Add()
'                    .Rows(k).Cells(0).Value = k + 1
'                    .Rows(k).Cells(0 + 1).Value = "အော်ဒါ"
'                    .Rows(k).Cells(1 + 1).Value = "0"
'                    .Rows(k).Cells(2 + 1).Value = DataGridView1.CurrentRow.Cells(20).Value
'                    .Rows(k).Height = 38
'                    '-------------------- 
'                    k += 1
'                    .Rows.Add()
'                    .Rows(k).Cells(0).Value = k + 1
'                    .Rows(k).Cells(0 + 1).Value = "အရေအတွက်ညှိ"
'                    .Rows(k).Cells(1 + 1).Value = "0"
'                    .Rows(k).Cells(2 + 1).Value = DataGridView1.CurrentRow.Cells(21).Value
'                    .Rows(k).Height = 38
'                End With

'            End If
'        Catch ex As Exception

'        End Try
'    End Sub

'    Public Sub printbonus_1(ByVal Title_ As String)
'        GridPrinter = Nothing
'        If GridPrinter Is Nothing Then
'            GridPrinter = New DataGridPrinter(Me.DataGridView7)
'        End If
'        With GridPrinter
'            .HeaderText = Title_ ' "ROOM ITEM(Light Food)"
'            .HeaderHeightPercent = CInt(4)
'            .FooterHeightPercent = CInt(4)
'            .InterSectionSpacingPercent = CInt(1)
'            .HeaderPen = New Pen(Color.Black)
'            .FooterPen = New Pen(Color.Black)
'            .GridPen = New Pen(Color.Black)
'            'Page Setup
'            Dim a As New System.Drawing.Printing.PaperSize("A4", 827, 1169)
'            a.PaperName = Paper_Kind
'            Dim ps As New PageSettings
'            ps.PaperSize = a
'            ps.Landscape = Paper_Lansc
'            ps.Margins.Top = Paper_Top
'            ps.Margins.Bottom = Paper_Bottom
'            ps.Margins.Left = Paper_Left
'            ps.Margins.Right = Paper_Right
'            .PrintDocument.DefaultPageSettings = ps
'            'End Page Set Up
'            .PrintDocument.PrinterSettings.PrinterName = x_PrinterName
'        End With
'        With Me.PrintPreviewDialog1
'            'PrintPreviewDialog1.window
'            .Document = GridPrinter.PrintDocument
'            If .ShowDialog = DialogResult.OK Then
'                GridPrinter.Print()
'            End If
'        End With
'    End Sub
'    Public Sub exam_DGV_1() ' ByVal lst() As Integer, ByVal work_Std() As Boolean)
'        Dim dt As New DataTable
'        ReDim AlignBoday(Rpt_Print_Dgv.Columns.Count - 1)
'        For j As Integer = 0 To Rpt_Print_Dgv.Columns.Count - 1
'            If Rpt_Print_Dgv.Columns(j).Visible = True Then
'                dt.Columns.Add(Rpt_Print_Dgv.Columns(j).HeaderText, GetType(String))
'                If Rpt_Print_Dgv.Columns(j).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight Then
'                    AlignBoday(j) = 1
'                Else
'                    AlignBoday(j) = 0
'                End If
'            End If
'            'If work_Std(j) = True Then dt.Columns.Add(Dgv.Columns(j).HeaderText, GetType(String))
'        Next

'        For i As Integer = 0 To Rpt_Print_Dgv.Rows.Count - 1
'            Dim StRow As DataRow = dt.NewRow()
'            Dim k As Integer = 0
'            For j As Integer = 0 To Rpt_Print_Dgv.Columns.Count - 1
'                If Rpt_Print_Dgv.Columns(j).Visible = True Then
'                    StRow(k) = Rpt_Print_Dgv.Rows(i).Cells(j).Value & " "
'                    k += 1
'                End If
'            Next
'            dt.Rows.Add(StRow)
'        Next

'        With Me.DataGridView7
'            .DataSource = dt
'            Dim k As Integer = 0
'            For j As Integer = 0 To Rpt_Print_Dgv.Columns.Count - 1
'                If Rpt_Print_Dgv.Columns(j).Visible = True Then
'                    .Columns(k).Width = Rpt_Print_Dgv.Columns(j).Width
'                    k += 1
'                End If
'            Next
'        End With
'    End Sub
'    Private Sub Exp_Excel() 'ByVal Dgv As DataGridView)
'        'ExplorereVisible()
'        Dim SD As New SaveFileDialog()
'        SD.Filter = "Excel (*.xlsx)|*.xlsx"
'        If SD.ShowDialog() = DialogResult.OK Then
'            If SD.FileName <> "" Then

'                Dim TemPDgv As New DataGridView
'                Dim PrCount As Integer = 0
'                For i As Integer = 0 To Rpt_Print_Dgv.Columns.Count - 1
'                    If Rpt_Print_Dgv.Columns(i).Visible = True Then
'                        PrCount += 1
'                    End If
'                Next

'                Dim Clm As Integer = 0
'                TemPDgv.ColumnCount = PrCount  ' Dgv.Columns.Count
'                For i As Integer = 0 To Rpt_Print_Dgv.Columns.Count - 1
'                    If Rpt_Print_Dgv.Columns(i).Visible = True Then
'                        TemPDgv.Columns(Clm).HeaderText = Rpt_Print_Dgv.Columns(i).HeaderText
'                        Clm += 1
'                    End If
'                Next

'                For cc As Integer = 0 To Rpt_Print_Dgv.Rows.Count - 1
'                    Dim AddClm As Integer = 0
'                    TemPDgv.Rows.Add()
'                    For j As Integer = 0 To Rpt_Print_Dgv.Columns.Count - 1
'                        If Rpt_Print_Dgv.Columns(j).Visible = True Then

'                            TemPDgv.Rows(cc).Cells(AddClm).Value = Rpt_Print_Dgv.Rows(cc).Cells(j).Value
'                            'End If
'                            AddClm += 1
'                        End If
'                    Next
'                    'End If
'                Next

'                Cls_Global.dgv = TemPDgv
'                FrmExportToExcelProgrss.File_Name = SD.FileName
'                FrmExportToExcelProgrss.ShowDialog()

'            End If
'        End If
'    End Sub

'    Private Sub Button2_Click_1(sender As Object, e As EventArgs) Handles Button2.Click
'        Try
'            exam_DGV_1()
'            printbonus_1(Rpt_Print_Label) ' & ", Date: " & LoginDate.ToString("yyyy-MM-dd"))
'        Catch ex As Exception

'        End Try
'    End Sub
'End Class



Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports System.Drawing.Printing
Imports System.Management
Imports System.Threading
Imports System.Globalization
Imports Newtonsoft.Json.Linq
Public Class UCStockBalance
    Public Shared Current As UCStockBalance
    Dim U As UCStockBalance
    Private _toolTip As New ToolTip()
    Public Shared Dgv_1 As DataGridView

    Private AID_, bCode_, StName_, Store_, Catg_, Unit_, Qty_ As String
    Private isConvertion As Integer
    Private isCosign As Integer
    Private isImei As Integer
    Private _adjustmentClientRequestId As Guid = Guid.Empty

    Private GridPrinter As DataGridPrinter
    Public Sub New()
        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
            'Throw New Exception("UCRegisterItem must be created on STA thread")
            Exit Sub
        End If
        InitializeComponent()
        U = Me
        Current = Me
        'InitializeComponent()
        'U = Me
    End Sub

    Public Sub LoadIni()
        Current = Me
        CtrlAdd()

        Dgv_1.Visible = True
        Dgv_1.Columns(4).DefaultCellStyle.Format = "N2"
        Dgv_1.Columns(5).DefaultCellStyle.Format = "N2"
        Dgv_1.Columns(6).DefaultCellStyle.Format = "N2"
        Dgv_1.Columns(7).DefaultCellStyle.Format = "N2"

        DgvDetails.Columns(1).DefaultCellStyle.Format = "N2"
        DgvDetails.Columns(2).DefaultCellStyle.Format = "N2"
        DgvDetails.Rows.Clear()
    End Sub

    Private Sub UCRtnEdit_Load(sender As Object, e As EventArgs) Handles Me.Load

        DesignDGV(DataGridView1)
        DesignDGV_Bw(DgvDetails)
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
    Private Sub DesignDGV_Bw(ByVal dgv As DataGridView)
        With dgv
            .RowTemplate.Height = 38
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft14
            .ColumnHeadersDefaultCellStyle.Font = Ft14b
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.Black
            '.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(125, 125, 125)
            '.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(125, 125, 125)
            '.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(125, 125, 125)
            '.ColumnHeadersDefaultCellStyle.ForeColor = Color.White

            .AlternatingRowsDefaultCellStyle.BackColor = Color.White '  Color.FromArgb(247, 247, 247) '  Color.WhiteSmoke

            .GridColor = Color.FromArgb(190, 190, 190)
            .DefaultCellStyle.BackColor = Color.White '  Color.FromArgb(247, 247, 247) 'Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(247, 247, 247)  ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub
    'Public Async Sub StockBalance()
    '    DgvDetails.Rows.Clear()
    '    DataClrs()
    '    Dim dts As String = "" ' New Date(Today.Year, Today.Month, 1)   ' လ current ရဲ့ 1ရက်
    '    Dim dte As String = "" 'Today.ToString("yyyy-MM-dd")         ' လက်ရှိ Date အပြည့်
    '    Select Case cboDate.Text
    '        Case "Today"
    '            dts = Today.ToString("yyyy-MM-dd")
    '            dte = Today.ToString("yyyy-MM-dd")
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
    '            dts = startOfWeek.ToString("yyyy-MM-dd")
    '            dte = endOfWeek.ToString("yyyy-MM-dd")
    '        Case "This Month"
    '            Dim mth As Date = New Date(Today.Year, Today.Month, 1)
    '            dts = mth.ToString("yyyy-MM-dd")
    '            dte = mth.AddMonths(1).AddDays(-1).ToString("yyyy-MM-dd")
    '        Case "Custom"
    '            dts = txtSDate.Value.ToString("yyyy-MM-dd")
    '            dte = txtEDate.Value.ToString("yyyy-MM-dd")
    '    End Select
    '    'Dim dts As String = txtSDate.Value.ToString("yyyy-MM-dd")
    '    'Dim dte As String = txtEDate.Value.ToString("yyyy-MM-dd")

    '    Dim strBlcType As String = cboBlcType.Text
    '    Dim strBlcSerch As String = CboBlcSerch.Text
    '    Dim strBlcStore As String = cboBlcStore.Text
    '    strBlcType = If(String.IsNullOrWhiteSpace(strBlcType), "NULL", strBlcType)
    '    strBlcSerch = If(String.IsNullOrWhiteSpace(strBlcSerch), "NULL", strBlcSerch)
    '    strBlcStore = If(String.IsNullOrWhiteSpace(strBlcStore), "NULL", strBlcStore)
    '    Dim jsonObject As New JObject()
    '    jsonObject("RegKey") = RegKey
    '    jsonObject("LoginStore") = LoginStore
    '    jsonObject("cboBlcType") = strBlcType
    '    jsonObject("CboBlcSerch") = strBlcSerch
    '    jsonObject("cboBlcStore") = strBlcStore
    '    jsonObject("dts") = dts
    '    jsonObject("dte") = dte
    '    Dim jsonToSend As String = jsonObject.ToString()
    '    Dim dt As DataTable
    '    Me.Cursor = Cursors.WaitCursor
    '    Dim api As ApiResult = Await PostJsonToApi_DT("Stock/StockBalance_2", jsonToSend)
    '    Me.Cursor = Cursors.Arrow
    '    If api.Success Then
    '        dt = api.Table
    '    Else
    '        MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
    '        Exit Sub
    '    End If
    '    Dgv_1.DataSource = Nothing
    '    Try
    '        With Dgv_1
    '            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
    '                .AutoGenerateColumns = False
    '                .ColumnCount = 28
    '                .Columns(0).DataPropertyName = "Row"
    '                .Columns(1).DataPropertyName = "Barcode"
    '                .Columns(2).DataPropertyName = "StockName"
    '                .Columns(3).DataPropertyName = "Store"
    '                .Columns(4).DataPropertyName = "Opening"
    '                .Columns(5).DataPropertyName = "InTotal"
    '                .Columns(6).DataPropertyName = "OutTotal"
    '                .Columns(7).DataPropertyName = "Closing"
    '                .Columns(8).DataPropertyName = "AID"
    '                .Columns(9).DataPropertyName = "Pur"
    '                .Columns(10).DataPropertyName = "ConvIn"
    '                .Columns(11).DataPropertyName = "TranIn"
    '                .Columns(12).DataPropertyName = "Refund"
    '                .Columns(13).DataPropertyName = "AdjIn"
    '                .Columns(14).DataPropertyName = "Sale"
    '                .Columns(15).DataPropertyName = "TranOut" ' TrnOut
    '                .Columns(16).DataPropertyName = "Dmg" ' Damage
    '                .Columns(17).DataPropertyName = "Usg" 'Usage
    '                .Columns(18).DataPropertyName = "ConvOut" 'Conv
    '                .Columns(19).DataPropertyName = "Rtn"
    '                .Columns(20).DataPropertyName = "Ord"
    '                .Columns(21).DataPropertyName = "AdjOut"
    '                .Columns(22).DataPropertyName = "UName"
    '                .Columns(23).DataPropertyName = "Qty"
    '                .Columns(24).DataPropertyName = "Catg"
    '                .Columns(25).DataPropertyName = "isConversion"
    '                .Columns(26).DataPropertyName = "isConsign"
    '                .Columns(27).DataPropertyName = "isImei"
    '                .Columns(25).Visible = False
    '                .Columns(26).Visible = False
    '                .Columns(27).Visible = False
    '                .DataSource = dt
    '            End If
    '        End With

    '        Rpt_Print_Label = "အရေအတွက်ညှိ"
    '        Rpt_Print_Dgv = Dgv_1
    '    Catch ex As Exception
    '        Me.Cursor = Cursors.Arrow
    '        MsgBox("Error: " & ex.Message)
    '    End Try
    'End Sub
    Public Async Sub FindStockBalance(ByVal dts As String, ByVal dte As String, ByVal strBlcType As String, ByVal strBlcSerch As String, ByVal strBlcStore As String, ByVal SrhInfo As String)
        DgvDetails.Rows.Clear()
        DataClrs()
        lblSearchInfo.Text = ""
        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("LoginStore") = LoginStore
        jsonObject("cboBlcType") = strBlcType
        jsonObject("CboBlcSerch") = strBlcSerch
        jsonObject("cboBlcStore") = strBlcStore
        jsonObject("dts") = dts
        jsonObject("dte") = dte
        Dim jsonToSend As String = jsonObject.ToString()
        Dim dt As DataTable
        Me.Cursor = Cursors.WaitCursor
        Dim api As ApiResult = Await PostJsonToApi_DT("Stock/StockBalance_2", jsonToSend)
        Me.Cursor = Cursors.Arrow
        If api.Success Then
            dt = api.Table
        Else
            With FrmWarrningDialog
                .lblData.Text = ("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                .ShowDialog()
            End With
            'MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
            Exit Sub
        End If
        'Dgv_1.DataSource = Nothing
        Dgv_1.Rows.Clear()
        Try
            With Dgv_1
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    lblSearchInfo.Text = SrhInfo
                    For j = 0 To dt.Rows.Count - 1
                        .Rows.Add()
                        .Rows(j).Cells(0).Value = dt.Rows(j).Item("Row").ToString
                        .Rows(j).Cells(1).Value = dt.Rows(j).Item("Barcode").ToString
                        .Rows(j).Cells(2).Value = dt.Rows(j).Item("StockName").ToString
                        .Rows(j).Cells(3).Value = dt.Rows(j).Item("Store").ToString
                        .Rows(j).Cells(4).Value = dt.Rows(j).Item("Opening")
                        .Rows(j).Cells(5).Value = dt.Rows(j).Item("InTotal")
                        .Rows(j).Cells(6).Value = dt.Rows(j).Item("OutTotal")
                        .Rows(j).Cells(7).Value = dt.Rows(j).Item("Closing")
                        .Rows(j).Cells(8).Value = dt.Rows(j).Item("AID")
                        .Rows(j).Cells(9).Value = dt.Rows(j).Item("Pur")
                        .Rows(j).Cells(10).Value = dt.Rows(j).Item("ConvIn")
                        .Rows(j).Cells(11).Value = dt.Rows(j).Item("TranIn")
                        .Rows(j).Cells(12).Value = dt.Rows(j).Item("Refund")
                        .Rows(j).Cells(13).Value = dt.Rows(j).Item("AdjIn")
                        .Rows(j).Cells(14).Value = dt.Rows(j).Item("Sale")
                        .Rows(j).Cells(15).Value = dt.Rows(j).Item("TranOut")
                        .Rows(j).Cells(16).Value = dt.Rows(j).Item("Dmg")
                        .Rows(j).Cells(17).Value = dt.Rows(j).Item("Usg")
                        .Rows(j).Cells(18).Value = dt.Rows(j).Item("ConvOut")
                        .Rows(j).Cells(19).Value = dt.Rows(j).Item("Rtn")
                        .Rows(j).Cells(20).Value = dt.Rows(j).Item("Ord")
                        .Rows(j).Cells(21).Value = dt.Rows(j).Item("AdjOut")
                        .Rows(j).Cells(22).Value = dt.Rows(j).Item("UName")
                        .Rows(j).Cells(23).Value = dt.Rows(j).Item("Qty")
                        .Rows(j).Cells(24).Value = dt.Rows(j).Item("Catg").ToString
                        .Rows(j).Cells(25).Value = dt.Rows(j).Item("isConversion")
                        .Rows(j).Cells(26).Value = dt.Rows(j).Item("isConsign")
                        .Rows(j).Cells(27).Value = dt.Rows(j).Item("isImei")
                    Next

                End If
            End With
            'Dgv_1.Columns(28).HeaderText = "Details"
            'Dgv_1.Columns(28).colum
            Rpt_Print_Label = "အရေအတွက်ညှိ"
            Rpt_Print_Dgv = Dgv_1
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            With FrmWarrningDialog
                .lblData.Text = ("Error: " & ex.Message)
                .ShowDialog()
            End With
            'MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    Private Sub DataClrs()
        Qty_ = ""
        AID_ = ""
        bCode_ = ""
        Store_ = ""
        Catg_ = ""
        Unit_ = ""
        StName_ = ""
        lblStockName.Text = ""
        lblTotalQty.Text = "0"
        lblTotalIn.Text = "0"
        lblTotalOut.Text = "0"
        isConvertion = 0
        isCosign = 0
        isImei = 0
        _adjustmentClientRequestId = Guid.Empty
    End Sub
    Private Async Sub Button3_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If AID_ = "" Or bCode_ = "" Or Store_ = "" Or Catg_ = "" Or StName_ = "" Then
            'MsgBox("Select data first")
            With FrmNoData
                .data_ = ("Select data first")
                .ShowDialog()
            End With
            Exit Sub
        End If
        Try
            'Dim isConvert As Integer = ChangeNumber(Dgv_Row.CurrentRow.Cells(12).Value.ToString)
            Dim Qty_2 As Double = ChangeNumber(Qty_)
            'If isConvertion = 0 Then
            If Qty_2 > 0.0001 Or Qty_2 < 0 Then
                With frmQtyNotEnoung
                    .lblData.Text = "ဖျက်မရပါ၊ လက်ကျန်အရေအတွက်ရှိနေပါသည်။"
                    .ShowDialog()
                End With
                'MsgBox("ဖျက်မရပါ၊ လက်ကျန်အရေအတွက်ရှိနေပါသည်။")
                Exit Sub
            End If

            With FrmYesNoDiaglo
                .lblStatus.Text = StName_ & " အားဖျက်မည်?"
                .ShowDialog()
                If .isYes = False Then
                    Exit Sub
                End If
            End With

            Dim rtn As String = ""
            Dim jsonObject As New JObject()
            jsonObject("Rkey") = RegKey
            jsonObject("AID") = CInt(ChangeNumber(AID_))
            jsonObject("bcode") = bCode_
            jsonObject("store") = Store_
            jsonObject("user") = RegAcNo
            jsonObject("isconver") = isConvertion
            jsonObject("stkname") = StName_
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = Await PostJsonToApi_DT("Stock/sp_DeleteConversionItemdt_2", jsonToSend)
            If api.Success Then
                rtn = api.val_1
            Else
                With FrmNoData
                    .data_ = ("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                    .ShowDialog()
                End With
                Exit Sub
                'MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                'Exit Sub
            End If
            If rtn = "Success" Then
                'MsgBox("Delete Complete!")
                With FrmNoData
                    .data_ = ("Delete Complete!")
                    .ShowDialog()
                End With
                If DataGridView1.CurrentRow IsNot Nothing Then DataGridView1.Rows.Remove(DataGridView1.CurrentRow)
                DataClrs()
                DgvDetails.Rows.Clear()
            Else
                'MsgBox(rtn)
                With FrmNoData
                    .data_ = rtn
                    .ShowDialog()
                End With
            End If
        Catch Ex As Exception

        End Try
    End Sub
    Public Sub CtrlAdd()
        Dgv_1 = Me.DataGridView1

        RemoveHandler Dgv_1.CellFormatting, AddressOf Dgv_1_CellFormatting
        RemoveHandler Dgv_1.CellClick, AddressOf Dgv_1_CellClick

        AddHandler Dgv_1.CellFormatting, AddressOf Dgv_1_CellFormatting
        AddHandler Dgv_1.CellClick, AddressOf Dgv_1_CellClick

    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        FrmFindStockBalance2.ShowDialog()
    End Sub

    Public Sub CtrlRemove()
        'RemoveHandler Dgv_StkAdj.EditingControlShowing, AddressOf DataGridView1_EditingControlShowing
        Dgv_1 = Me.DataGridView1
    End Sub
    Private Sub UCRtnEdit_Leave(sender As Object, e As EventArgs) Handles Me.Leave
        CtrlRemove()
    End Sub
    Private Async Sub Button2_Click(sender As Object, e As EventArgs) Handles btnStkAdj.Click
        If AID_ = "" Or bCode_ = "" Or Store_ = "" Or StName_ = "" Then
            With FrmNoData
                .data_ = "Select data first"
                .ShowDialog()
            End With
            Exit Sub
        End If

        Try
            'Server is authoritative for Unit Conversion V2, tracking blocks and current Qty.
            Dim previewJson As New JObject()
            previewJson("rkey") = RegKey
            previewJson("AID") = CInt(ChangeNumber(AID_))

            Me.Cursor = Cursors.WaitCursor
            Dim previewApi As ApiResult = Await PostJsonToApi_DT("Stock/GetStockAdjustPreviewV2", previewJson.ToString())
            Me.Cursor = Cursors.Arrow

            If Not previewApi.Success OrElse previewApi.Table Is Nothing OrElse previewApi.Table.Rows.Count = 0 Then
                With FrmNoData
                    .data_ = If(previewApi.Success, "Stock Adjustment V2 preview data မရပါ။",
                                "Error: " & previewApi.Message & " (Code: " & previewApi.ErrorCode & ")")
                    .ShowDialog()
                End With
                Exit Sub
            End If

            Dim pr As DataRow = previewApi.Table.Rows(0)
            If Not Convert.ToBoolean(pr("CanAdjust")) Then
                With FrmNoData
                    .data_ = Convert.ToString(pr("BlockReason"))
                    .ShowDialog()
                End With
                Exit Sub
            End If

            Dim currentQty As Decimal = Convert.ToDecimal(pr("CurrentQuantity"))
            Dim adjustmentUnit As String = Convert.ToString(pr("AdjustmentUnit")).Trim()
            If adjustmentUnit = "" Then adjustmentUnit = Unit_

            Qty_ = currentQty.ToString("0.######", CultureInfo.InvariantCulture)
            Unit_ = adjustmentUnit
            lblTotalQty.Text = currentQty.ToString("0.######")

            Dim targetQty As Decimal
            With FrmAdjustStock
                .txtQty.Text = currentQty.ToString("0.######")
                .lblUnit.Text = adjustmentUnit
                .ShowDialog()
                If Not .isOk Then
                    With FrmNoData
                        .data_ = "Update cancel!"
                        .ShowDialog()
                    End With
                    Exit Sub
                End If

                If Not TryParseStockDecimal(.txtQty.Text, targetQty) OrElse targetQty < 0D Then
                    With FrmNoData
                        .data_ = "အရေအတွက် မမှန်ပါ။ 0 သို့မဟုတ် 0 ထက်ကြီးရပါမည်။"
                        .ShowDialog()
                    End With
                    Exit Sub
                End If
            End With

            If Math.Abs(targetQty - currentQty) <= 0.000001D Then
                With FrmNoData
                    .data_ = "အရေအတွက် ပြောင်းလဲမှုမရှိပါ။"
                    .ShowDialog()
                End With
                Exit Sub
            End If

            Dim adjustmentUnitCost As Nullable(Of Decimal) = Nothing
            If targetQty > currentQty + 0.000001D Then
                Dim suggestedText As String = ""
                Dim suggestedCost As Nullable(Of Decimal) = Nothing
                If Not pr.IsNull("SuggestedAdjustmentUnitCost") Then
                    suggestedCost = Convert.ToDecimal(pr("SuggestedAdjustmentUnitCost"))
                    suggestedText = suggestedCost.Value.ToString("0.######", CultureInfo.InvariantCulture)
                End If

                Dim costText As String = Microsoft.VisualBasic.Interaction.InputBox(
                    "Stock Adjust PLUS အတွက် Cost per " & adjustmentUnit & " ထည့်ပါ။" & vbCrLf &
                    "V2 trusted weighted cost ကို Default အဖြစ်ပြထားပါသည်။ လိုအပ်လျှင် ပြင်နိုင်ပါသည်။",
                    "Stock Adjustment V2 - Unit Cost",
                    suggestedText)

                If String.IsNullOrWhiteSpace(costText) Then
                    With FrmNoData
                        .data_ = "Stock Adjustment PLUS cancel!"
                        .ShowDialog()
                    End With
                    Exit Sub
                End If

                Dim parsedCost As Decimal
                If Not TryParseStockDecimal(costText, parsedCost) OrElse parsedCost < 0D Then
                    With FrmNoData
                        .data_ = "Unit Cost မမှန်ပါ။ 0 သို့မဟုတ် 0 ထက်ကြီးရပါမည်။"
                        .ShowDialog()
                    End With
                    Exit Sub
                End If

                'If the shown V2 weighted default is accepted unchanged, send NULL so SQL
                'audits it as AVERAGE/default. Send a value only for a real manual override.
                If suggestedCost.HasValue AndAlso Math.Abs(parsedCost - suggestedCost.Value) <= 0.000001D Then
                    adjustmentUnitCost = Nothing
                Else
                    adjustmentUnitCost = parsedCost
                End If
            End If

            AdjQtyV2(targetQty, adjustmentUnitCost)
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            With FrmNoData
                .data_ = ex.Message
                .ShowDialog()
            End With
        End Try
    End Sub

    Private Function TryParseStockDecimal(ByVal text As String, ByRef value As Decimal) As Boolean
        If Decimal.TryParse(text, NumberStyles.Any, CultureInfo.CurrentCulture, value) Then Return True
        Return Decimal.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, value)
    End Function

    Private Sub AdjQtyV2(ByVal targetQty As Decimal, ByVal adjustmentUnitCost As Nullable(Of Decimal))
        Me.Cursor = Cursors.WaitCursor
        Try
            If _adjustmentClientRequestId = Guid.Empty Then _adjustmentClientRequestId = Guid.NewGuid()

            Dim jsonObjectnew As New JObject()
            jsonObjectnew("rkey") = RegKey
            jsonObjectnew("RegAcNo") = RegAcNo
            jsonObjectnew("LoginDate") = LoginDate.ToString("yyyy-MM-dd")
            jsonObjectnew("AID") = CInt(ChangeNumber(AID_))
            jsonObjectnew("eQty") = targetQty
            jsonObjectnew("clientRequestId") = _adjustmentClientRequestId.ToString()
            jsonObjectnew("reason") = "Physical Count"
            If adjustmentUnitCost.HasValue Then
                jsonObjectnew("adjustmentUnitCost") = adjustmentUnitCost.Value
            Else
                jsonObjectnew("adjustmentUnitCost") = JValue.CreateNull()
            End If

            Dim responseDictnew As Dictionary(Of String, Object) =
                PostJsonToApi("Stock/DoStkAdj", jsonObjectnew.ToString())

            If responseDictnew Is Nothing OrElse Not responseDictnew.ContainsKey("message") Then
                Throw New InvalidOperationException("Stock Adjustment V2 response မရပါ။")
            End If

            Dim std As Integer = If(responseDictnew.ContainsKey("std"), CInt(ChangeNumber(responseDictnew("std").ToString())), 1)
            If std = 0 Then
                Dim msg As String = responseDictnew("message").ToString()
                If Dgv_1.CurrentRow IsNot Nothing Then Dgv_1.Rows.Remove(Dgv_1.CurrentRow)
                DataClrs()
                DgvDetails.Rows.Clear()
                With FrmNoData
                    .data_ = msg
                    .ShowDialog()
                End With
            Else
                'Keep the same ClientRequestId. If the server committed but the response was lost,
                'retrying is idempotent and cannot double-adjust stock.
                With FrmNoData
                    .data_ = responseDictnew("message").ToString()
                    .ShowDialog()
                End With
            End If
        Catch ex As Exception
            With FrmNoData
                .data_ = ex.Message
                .ShowDialog()
            End With
        Finally
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub
    Private Sub Button3_Click_1(sender As Object, e As EventArgs) Handles Button3.Click
        Try
            Exp_Excel()
        Catch ex As Exception

        End Try
    End Sub
    Private Sub Dgv_1_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) 'Handles DgvVr.CellFormatting
        If e.RowIndex < 0 Then Exit Sub
        If Dgv_1.Columns(e.ColumnIndex).Name = "Column21" Then
            e.Value = My.Resources.Resources.Edit_last_edit
            e.FormattingApplied = True
        End If
    End Sub
    Private Sub Dgv_1_CellClick(sender As Object, e As DataGridViewCellEventArgs) 'Handles DgvVr.CellClick
        If e.RowIndex < 0 Then Exit Sub
        If Dgv_1.Columns(e.ColumnIndex).Name = "Column21" Then
            GetDetails()
        End If
    End Sub
    Private Sub GetDetails() ' DataGridView1_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellDoubleClick
        Try
            _adjustmentClientRequestId = Guid.Empty

            AID_ = DataGridView1.CurrentRow.Cells(8).Value.ToString
            bCode_ = DataGridView1.CurrentRow.Cells(1).Value.ToString
            Store_ = DataGridView1.CurrentRow.Cells(3).Value.ToString
            Catg_ = DataGridView1.CurrentRow.Cells(24).Value.ToString
            Unit_ = DataGridView1.CurrentRow.Cells(22).Value.ToString
            StName_ = DataGridView1.CurrentRow.Cells(2).Value.ToString
            Qty_ = DataGridView1.CurrentRow.Cells(23).Value.ToString
            lblTotalQty.Text = Qty_
            lblTotalIn.Text = DataGridView1.CurrentRow.Cells(5).Value.ToString
            lblTotalOut.Text = DataGridView1.CurrentRow.Cells(6).Value.ToString

            isConvertion = ChangeNumber(DataGridView1.CurrentRow.Cells(25).Value.ToString)
            isCosign = ChangeNumber(DataGridView1.CurrentRow.Cells(26).Value.ToString)
            isImei = ChangeNumber(DataGridView1.CurrentRow.Cells(27).Value.ToString)
            lblStockName.Text = StName_
            DgvDetails.Rows.Clear()
            DgvDetails.Columns(2).HeaderText = "In - " & DataGridView1.CurrentRow.Cells(5).Value.ToString & " " & Unit_
            DgvDetails.Columns(3).HeaderText = "Out - " & DataGridView1.CurrentRow.Cells(6).Value.ToString & " " & Unit_
            If AID_ <> "" And bCode_ <> "" Then
                With DgvDetails
                    Dim k As Integer = 0
                    .Rows.Add()
                    .Rows(k).Cells(0).Value = k + 1
                    .Rows(k).Cells(0 + 1).Value = "အဝယ်"
                    .Rows(k).Cells(1 + 1).Value = DataGridView1.CurrentRow.Cells(9).Value
                    .Rows(k).Cells(2 + 1).Value = "0"
                    .Rows(k).Height = 38
                    '--------------------
                    k += 1
                    .Rows.Add()
                    .Rows(k).Cells(0).Value = k + 1
                    .Rows(k).Cells(0 + 1).Value = "လက်ဆောင်ခြင်း"
                    .Rows(k).Cells(1 + 1).Value = DataGridView1.CurrentRow.Cells(10).Value
                    .Rows(k).Cells(2 + 1).Value = "0"
                    .Rows(k).Height = 38
                    '--------------------
                    k += 1
                    .Rows.Add()
                    .Rows(k).Cells(0).Value = k + 1
                    .Rows(k).Cells(0 + 1).Value = "အပြောင်းအရွှေ့"
                    .Rows(k).Cells(1 + 1).Value = DataGridView1.CurrentRow.Cells(11).Value
                    .Rows(k).Cells(2 + 1).Value = "0"
                    .Rows(k).Height = 38
                    '--------------------
                    k += 1
                    .Rows.Add()
                    .Rows(k).Cells(0).Value = k + 1
                    .Rows(k).Cells(0 + 1).Value = "အရောင်းငွေပြန်အမ်း"
                    .Rows(k).Cells(1 + 1).Value = DataGridView1.CurrentRow.Cells(12).Value
                    .Rows(k).Cells(2 + 1).Value = "0"
                    .Rows(k).Height = 38
                    '--------------------
                    k += 1
                    .Rows.Add()
                    .Rows(k).Cells(0).Value = k + 1
                    .Rows(k).Cells(0 + 1).Value = "အရေအတွက်ညှိ"
                    .Rows(k).Cells(1 + 1).Value = DataGridView1.CurrentRow.Cells(13).Value
                    .Rows(k).Cells(2 + 1).Value = "0"
                    .Rows(k).Height = 38

                    '-------------------- Out
                    k += 1
                    .Rows.Add()
                    .Rows(k).Cells(0).Value = k + 1
                    .Rows(k).Cells(0 + 1).Value = "အရောင်း"
                    .Rows(k).Cells(1 + 1).Value = "0"
                    .Rows(k).Cells(2 + 1).Value = DataGridView1.CurrentRow.Cells(14).Value
                    .Rows(k).Height = 38
                    '-------------------- 
                    k += 1
                    .Rows.Add()
                    .Rows(k).Cells(0).Value = k + 1
                    .Rows(k).Cells(0 + 1).Value = "အပြောင်းအရွှေ့"
                    .Rows(k).Cells(1 + 1).Value = "0"
                    .Rows(k).Cells(2 + 1).Value = DataGridView1.CurrentRow.Cells(15).Value
                    .Rows(k).Height = 38
                    '-------------------- 
                    k += 1
                    .Rows.Add()
                    .Rows(k).Cells(0).Value = k + 1
                    .Rows(k).Cells(0 + 1).Value = "ဆိုင်သုံး"
                    .Rows(k).Cells(1 + 1).Value = "0"
                    .Rows(k).Cells(2 + 1).Value = DataGridView1.CurrentRow.Cells(17).Value
                    .Rows(k).Height = 38
                    '-------------------- 
                    k += 1
                    .Rows.Add()
                    .Rows(k).Cells(0).Value = k + 1
                    .Rows(k).Cells(0 + 1).Value = "ပျက်စီး"
                    .Rows(k).Cells(1 + 1).Value = "0"
                    .Rows(k).Cells(2 + 1).Value = DataGridView1.CurrentRow.Cells(16).Value
                    .Rows(k).Height = 38
                    '-------------------- 
                    k += 1
                    .Rows.Add()
                    .Rows(k).Cells(0).Value = k + 1
                    .Rows(k).Cells(0 + 1).Value = "လက်ဆောင်ခြင်း"
                    .Rows(k).Cells(1 + 1).Value = "0"
                    .Rows(k).Cells(2 + 1).Value = DataGridView1.CurrentRow.Cells(18).Value
                    .Rows(k).Height = 38
                    '-------------------- 
                    k += 1
                    .Rows.Add()
                    .Rows(k).Cells(0).Value = k + 1
                    .Rows(k).Cells(0 + 1).Value = "အဝယ်ပြန်ပို့"
                    .Rows(k).Cells(1 + 1).Value = "0"
                    .Rows(k).Cells(2 + 1).Value = DataGridView1.CurrentRow.Cells(19).Value
                    .Rows(k).Height = 38
                    '-------------------- 
                    k += 1
                    .Rows.Add()
                    .Rows(k).Cells(0).Value = k + 1
                    .Rows(k).Cells(0 + 1).Value = "အော်ဒါ"
                    .Rows(k).Cells(1 + 1).Value = "0"
                    .Rows(k).Cells(2 + 1).Value = DataGridView1.CurrentRow.Cells(20).Value
                    .Rows(k).Height = 38
                    '-------------------- 
                    k += 1
                    .Rows.Add()
                    .Rows(k).Cells(0).Value = k + 1
                    .Rows(k).Cells(0 + 1).Value = "အရေအတွက်ညှိ"
                    .Rows(k).Cells(1 + 1).Value = "0"
                    .Rows(k).Cells(2 + 1).Value = DataGridView1.CurrentRow.Cells(21).Value
                    .Rows(k).Height = 38
                End With

            End If
        Catch ex As Exception

        End Try
    End Sub

    Public Sub printbonus_1(ByVal Title_ As String)
        GridPrinter = Nothing
        If GridPrinter Is Nothing Then
            GridPrinter = New DataGridPrinter(Me.DataGridView7)
        End If
        With GridPrinter
            .HeaderText = Title_ ' "ROOM ITEM(Light Food)"
            .HeaderHeightPercent = CInt(4)
            .FooterHeightPercent = CInt(4)
            .InterSectionSpacingPercent = CInt(1)
            .HeaderPen = New Pen(Color.Black)
            .FooterPen = New Pen(Color.Black)
            .GridPen = New Pen(Color.Black)
            'Page Setup
            Dim a As New System.Drawing.Printing.PaperSize("A4", 827, 1169)
            a.PaperName = Paper_Kind
            Dim ps As New PageSettings
            ps.PaperSize = a
            ps.Landscape = Paper_Lansc
            ps.Margins.Top = Paper_Top
            ps.Margins.Bottom = Paper_Bottom
            ps.Margins.Left = Paper_Left
            ps.Margins.Right = Paper_Right
            .PrintDocument.DefaultPageSettings = ps
            'End Page Set Up
            .PrintDocument.PrinterSettings.PrinterName = x_PrinterName
        End With
        With Me.PrintPreviewDialog1
            'PrintPreviewDialog1.window
            .Document = GridPrinter.PrintDocument
            If .ShowDialog = DialogResult.OK Then
                GridPrinter.Print()
            End If
        End With
    End Sub
    Public Sub exam_DGV_1() ' ByVal lst() As Integer, ByVal work_Std() As Boolean)
        Dim dt As New DataTable
        ReDim AlignBoday(Rpt_Print_Dgv.Columns.Count - 1)
        For j As Integer = 0 To Rpt_Print_Dgv.Columns.Count - 1
            If Rpt_Print_Dgv.Columns(j).Visible = True Then
                dt.Columns.Add(Rpt_Print_Dgv.Columns(j).HeaderText, GetType(String))
                If Rpt_Print_Dgv.Columns(j).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight Then
                    AlignBoday(j) = 1
                Else
                    AlignBoday(j) = 0
                End If
            End If
            'If work_Std(j) = True Then dt.Columns.Add(Dgv.Columns(j).HeaderText, GetType(String))
        Next

        For i As Integer = 0 To Rpt_Print_Dgv.Rows.Count - 1
            Dim StRow As DataRow = dt.NewRow()
            Dim k As Integer = 0
            For j As Integer = 0 To Rpt_Print_Dgv.Columns.Count - 1
                If Rpt_Print_Dgv.Columns(j).Visible = True Then
                    StRow(k) = Rpt_Print_Dgv.Rows(i).Cells(j).Value & " "
                    k += 1
                End If
            Next
            dt.Rows.Add(StRow)
        Next

        With Me.DataGridView7
            .DataSource = dt
            Dim k As Integer = 0
            For j As Integer = 0 To Rpt_Print_Dgv.Columns.Count - 1
                If Rpt_Print_Dgv.Columns(j).Visible = True Then
                    .Columns(k).Width = Rpt_Print_Dgv.Columns(j).Width
                    k += 1
                End If
            Next
        End With
    End Sub
    Private Sub Exp_Excel() 'ByVal Dgv As DataGridView)
        'ExplorereVisible()
        Dim SD As New SaveFileDialog()
        SD.Filter = "Excel (*.xlsx)|*.xlsx"
        If SD.ShowDialog() = DialogResult.OK Then
            If SD.FileName <> "" Then

                Dim TemPDgv As New DataGridView
                Dim PrCount As Integer = 0
                For i As Integer = 0 To Rpt_Print_Dgv.Columns.Count - 1
                    If Rpt_Print_Dgv.Columns(i).Visible = True Then
                        PrCount += 1
                    End If
                Next

                Dim Clm As Integer = 0
                TemPDgv.ColumnCount = PrCount  ' Dgv.Columns.Count
                For i As Integer = 0 To Rpt_Print_Dgv.Columns.Count - 1
                    If Rpt_Print_Dgv.Columns(i).Visible = True Then
                        TemPDgv.Columns(Clm).HeaderText = Rpt_Print_Dgv.Columns(i).HeaderText
                        Clm += 1
                    End If
                Next

                For cc As Integer = 0 To Rpt_Print_Dgv.Rows.Count - 1
                    Dim AddClm As Integer = 0
                    TemPDgv.Rows.Add()
                    For j As Integer = 0 To Rpt_Print_Dgv.Columns.Count - 1
                        If Rpt_Print_Dgv.Columns(j).Visible = True Then

                            TemPDgv.Rows(cc).Cells(AddClm).Value = Rpt_Print_Dgv.Rows(cc).Cells(j).Value
                            'End If
                            AddClm += 1
                        End If
                    Next
                    'End If
                Next

                Cls_Global.dgv = TemPDgv
                FrmExportToExcelProgrss.File_Name = SD.FileName
                FrmExportToExcelProgrss.ShowDialog()

            End If
        End If
    End Sub

    Private Sub Button2_Click_1(sender As Object, e As EventArgs) Handles Button2.Click
        Try
            exam_DGV_1()
            printbonus_1(Rpt_Print_Label) ' & ", Date: " & LoginDate.ToString("yyyy-MM-dd"))
        Catch ex As Exception

        End Try
    End Sub
End Class




