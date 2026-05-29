
Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports System.Management
Imports System.Threading
Imports Newtonsoft.Json.Linq

Public Class UCStockBalance
    Dim U As UCStockBalance
    Private _toolTip As New ToolTip()
    Dim Dgv_1 As DataGridView

    Private AID_, bCode_, StName_, Store_, Catg_, Unit_, Qty_ As String
    Private isConvertion As Integer
    Private isCosign As Integer
    Private isImei As Integer
    Public Sub New()
        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
            'Throw New Exception("UCRegisterItem must be created on STA thread")
            Exit Sub
        End If
        InitializeComponent()
        U = Me
        'InitializeComponent()
        'U = Me
    End Sub

    Public Sub LoadIni()
        cboDate.SelectedIndex = 0
        CtrlAdd()
        'ToolTpLoad()
        pNlDate.Visible = True
        'Action = "other"
        Dgv_1.Visible = True
        cboBlcStore.Text = LoginStore
        BcodeSet()
        Dgv_1.Columns(4).DefaultCellStyle.Format = "N2"
        Dgv_1.Columns(5).DefaultCellStyle.Format = "N2"
            Dgv_1.Columns(6).DefaultCellStyle.Format = "N2"
            Dgv_1.Columns(7).DefaultCellStyle.Format = "N2"

        DgvDetails.Columns(1).DefaultCellStyle.Format = "N2"
        DgvDetails.Columns(2).DefaultCellStyle.Format = "N2"
        DgvDetails.Rows.Clear()
    End Sub

    Private Sub UCRtnEdit_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select Store From TblStore", con_off)
        da.Fill(ds, "A")

        cboBlcStore.DataSource = ds.Tables("A")
        cboBlcStore.DisplayMember = "Store"
        cboBlcStore.SelectedIndex = 0

        DesignDGV(DataGridView1)
        DesignDGV_Bw(DgvDetails)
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

            .AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 247, 247) '  Color.WhiteSmoke

            .GridColor = Color.FromArgb(190, 190, 190)
            .DefaultCellStyle.BackColor = Color.FromArgb(247, 247, 247) 'Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.White ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub
    Private Sub DesignDGV_Bw(ByVal dgv As DataGridView)
        With dgv
            .RowTemplate.Height = 38
            .BorderStyle = BorderStyle.Fixed3D
            .DefaultCellStyle.Font = Ft11
            .ColumnHeadersDefaultCellStyle.Font = Ft11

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
    Public Async Sub StockBalance()
        DgvDetails.Rows.Clear()
        DataClrs()
        Dim dts As String = "" ' New Date(Today.Year, Today.Month, 1)   ' လ current ရဲ့ 1ရက်
        Dim dte As String = "" 'Today.ToString("yyyy-MM-dd")         ' လက်ရှိ Date အပြည့်
        Select Case cboDate.Text
            Case "Today"
                dts = Today.ToString("yyyy-MM-dd")
                dte = Today.ToString("yyyy-MM-dd")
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
                dts = startOfWeek.ToString("yyyy-MM-dd")
                dte = endOfWeek.ToString("yyyy-MM-dd")
            Case "This Month"
                Dim mth As Date = New Date(Today.Year, Today.Month, 1)
                dts = mth.ToString("yyyy-MM-dd")
                dte = mth.AddMonths(1).AddDays(-1).ToString("yyyy-MM-dd")
            Case "Custom"
                dts = txtSDate.Value.ToString("yyyy-MM-dd")
                dte = txtEDate.Value.ToString("yyyy-MM-dd")
        End Select
        'Dim dts As String = txtSDate.Value.ToString("yyyy-MM-dd")
        'Dim dte As String = txtEDate.Value.ToString("yyyy-MM-dd")

        Dim strBlcType As String = cboBlcType.Text
        Dim strBlcSerch As String = CboBlcSerch.Text
        Dim strBlcStore As String = cboBlcStore.Text
        strBlcType = If(String.IsNullOrWhiteSpace(strBlcType), "NULL", strBlcType)
        strBlcSerch = If(String.IsNullOrWhiteSpace(strBlcSerch), "NULL", strBlcSerch)
        strBlcStore = If(String.IsNullOrWhiteSpace(strBlcStore), "NULL", strBlcStore)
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
            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
            Exit Sub
        End If
        Dgv_1.DataSource = Nothing
        Try
            With Dgv_1
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 28
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "Barcode"
                    .Columns(2).DataPropertyName = "StockName"
                    .Columns(3).DataPropertyName = "Store"
                    .Columns(4).DataPropertyName = "Opening"
                    .Columns(5).DataPropertyName = "InTotal"
                    .Columns(6).DataPropertyName = "OutTotal"
                    .Columns(7).DataPropertyName = "Closing"
                    .Columns(8).DataPropertyName = "AID"
                    .Columns(9).DataPropertyName = "Pur"
                    .Columns(10).DataPropertyName = "ConvIn"
                    .Columns(11).DataPropertyName = "TranIn"
                    .Columns(12).DataPropertyName = "Refund"
                    .Columns(13).DataPropertyName = "AdjIn"
                    .Columns(14).DataPropertyName = "Sale"
                    .Columns(15).DataPropertyName = "TranOut" ' TrnOut
                    .Columns(16).DataPropertyName = "Dmg" ' Damage
                    .Columns(17).DataPropertyName = "Usg" 'Usage
                    .Columns(18).DataPropertyName = "ConvOut" 'Conv
                    .Columns(19).DataPropertyName = "Rtn"
                    .Columns(20).DataPropertyName = "Ord"
                    .Columns(21).DataPropertyName = "AdjOut"
                    .Columns(22).DataPropertyName = "UName"
                    .Columns(23).DataPropertyName = "Qty"
                    .Columns(24).DataPropertyName = "Catg"
                    .Columns(25).DataPropertyName = "isConversion"
                    .Columns(26).DataPropertyName = "isConsign"
                    .Columns(27).DataPropertyName = "isImei"
                    .Columns(25).Visible = False
                    .Columns(26).Visible = False
                    .Columns(27).Visible = False
                    .DataSource = dt
                End If
            End With

            Rpt_Print_Label = "အရေအတွက်ညှိ"
            Rpt_Print_Dgv = Dgv_1
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("Error: " & ex.Message)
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
    End Sub
    Private Sub DataGridView1_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellDoubleClick
        Try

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

            If AID_ <> "" And bCode_ <> "" Then
                With DgvDetails
                    Dim k As Integer = 0
                    .Rows.Add()
                    .Rows(k).Cells(0).Value = "အဝယ်"
                    .Rows(k).Cells(1).Value = DataGridView1.CurrentRow.Cells(9).Value
                    .Rows(k).Cells(2).Value = "0"
                    .Rows(k).Height = 38
                    '--------------------
                    k += 1
                    .Rows.Add()
                    .Rows(k).Cells(0).Value = "လက်ဆောင်ခြင်း"
                    .Rows(k).Cells(1).Value = DataGridView1.CurrentRow.Cells(10).Value
                    .Rows(k).Cells(2).Value = "0"
                    .Rows(k).Height = 38
                    '--------------------
                    k += 1
                    .Rows.Add()
                    .Rows(k).Cells(0).Value = "အပြောင်းအရွှေ့"
                    .Rows(k).Cells(1).Value = DataGridView1.CurrentRow.Cells(11).Value
                    .Rows(k).Cells(2).Value = "0"
                    .Rows(k).Height = 38
                    '--------------------
                    k += 1
                    .Rows.Add()
                    .Rows(k).Cells(0).Value = "အရောင်းငွေပြန်အမ်း"
                    .Rows(k).Cells(1).Value = DataGridView1.CurrentRow.Cells(12).Value
                    .Rows(k).Cells(2).Value = "0"
                    .Rows(k).Height = 38
                    '--------------------
                    k += 1
                    .Rows.Add()
                    .Rows(k).Cells(0).Value = "အရေအတွက်ညှိ"
                    .Rows(k).Cells(1).Value = DataGridView1.CurrentRow.Cells(13).Value
                    .Rows(k).Cells(2).Value = "0"
                    .Rows(k).Height = 38

                    '-------------------- Out
                    k += 1
                    .Rows.Add()
                    .Rows(k).Cells(0).Value = "အရောင်း"
                    .Rows(k).Cells(1).Value = "0"
                    .Rows(k).Cells(2).Value = DataGridView1.CurrentRow.Cells(14).Value
                    .Rows(k).Height = 38
                    '-------------------- 
                    k += 1
                    .Rows.Add()
                    .Rows(k).Cells(0).Value = "အပြောင်းအရွှေ့"
                    .Rows(k).Cells(1).Value = "0"
                    .Rows(k).Cells(2).Value = DataGridView1.CurrentRow.Cells(15).Value
                    .Rows(k).Height = 38
                    '-------------------- 
                    k += 1
                    .Rows.Add()
                    .Rows(k).Cells(0).Value = "ဆိုင်သုံး"
                    .Rows(k).Cells(1).Value = "0"
                    .Rows(k).Cells(2).Value = DataGridView1.CurrentRow.Cells(16).Value
                    .Rows(k).Height = 38
                    '-------------------- 
                    k += 1
                    .Rows.Add()
                    .Rows(k).Cells(0).Value = "ပျက်စီး"
                    .Rows(k).Cells(1).Value = "0"
                    .Rows(k).Cells(2).Value = DataGridView1.CurrentRow.Cells(17).Value
                    .Rows(k).Height = 38
                    '-------------------- 
                    k += 1
                    .Rows.Add()
                    .Rows(k).Cells(0).Value = "လက်ဆောင်ခြင်း"
                    .Rows(k).Cells(1).Value = "0"
                    .Rows(k).Cells(2).Value = DataGridView1.CurrentRow.Cells(18).Value
                    .Rows(k).Height = 38
                    '-------------------- 
                    k += 1
                    .Rows.Add()
                    .Rows(k).Cells(0).Value = "အဝယ်ပြန်ပို့"
                    .Rows(k).Cells(1).Value = "0"
                    .Rows(k).Cells(2).Value = DataGridView1.CurrentRow.Cells(19).Value
                    .Rows(k).Height = 38
                    '-------------------- 
                    k += 1
                    .Rows.Add()
                    .Rows(k).Cells(0).Value = "အော်ဒါ"
                    .Rows(k).Cells(1).Value = "0"
                    .Rows(k).Cells(2).Value = DataGridView1.CurrentRow.Cells(20).Value
                    .Rows(k).Height = 38
                    '-------------------- 
                    k += 1
                    .Rows.Add()
                    .Rows(k).Cells(0).Value = "အရေအတွက်ညှိ"
                    .Rows(k).Cells(1).Value = "0"
                    .Rows(k).Cells(2).Value = DataGridView1.CurrentRow.Cells(21).Value
                    .Rows(k).Height = 38
                End With

            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub BcodeSet()
        Dim qy As String = ""
        Dim qyLite As String = ""
        qy = " Where Store = N'" & LoginStore & "'"
        qyLite = " Where Store = '" & LoginStore & "'"
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select Barcode From TblStock " & qyLite & "  Group By Barcode", con_off)
        da.Fill(ds, "A")
        Dim R As DataRow = ds.Tables("A").NewRow
        R("Barcode") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)

        CboBlcSerch.DataSource = ds.Tables("A")
        CboBlcSerch.DisplayMember = "Barcode"
    End Sub
    Private Sub cboBlcType_TextChanged(sender As Object, e As EventArgs) Handles cboBlcType.TextChanged
        Select Case cboBlcType.Text
            Case "Barcode"
                BcodeSet()
            Case "အမျိုးအစား"
                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select Catg From TblCatg", con_off)
                da.Fill(ds, "A")
                Dim R As DataRow = ds.Tables("A").NewRow
                R("Catg") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                CboBlcSerch.DataSource = ds.Tables("A")
                CboBlcSerch.DisplayMember = "Catg"

            Case "အမည်"
                Dim qy As String = " Where Store = N'" & LoginStore & "'"
                Dim qyLite As String = " Where Store = '" & LoginStore & "'"

                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select StockName From TblStock " & qyLite & " Group By StockName", con_off)
                da.Fill(ds, "A")
                Dim R As DataRow = ds.Tables("A").NewRow
                R("StockName") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                CboBlcSerch.DataSource = ds.Tables("A")
                CboBlcSerch.DisplayMember = "StockName"
            Case "cboBlcType"
                CboBlcSerch.DataSource = Nothing
            Case "အမျိုးအစားခွဲ"
                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select SubCatg From TblCatg Group By SubCatg", con_off)
                da.Fill(ds, "A")
                Dim R As DataRow = ds.Tables("A").NewRow
                R("SubCatg") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                CboBlcSerch.DataSource = ds.Tables("A")
                CboBlcSerch.DisplayMember = "SubCatg"
        End Select

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        cboDate.SelectedIndex = 0
    End Sub

    Private Async Sub Button3_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click

        If AID_ = "" Or bCode_ = "" Or Store_ = "" Or Catg_ = "" Or StName_ = "" Then
            MsgBox("Select data first")
        End If
        Try
            'Dim isConvert As Integer = ChangeNumber(Dgv_Row.CurrentRow.Cells(12).Value.ToString)
            Dim Qty_2 As Double = ChangeNumber(Qty_)
            'If isConvertion = 0 Then
            If Qty_2 > 0.0001 Or Qty_2 < 0 Then
                MsgBox("ဖျက်မရပါ၊ လက်ကျန်အရေအတွက်ရှိနေပါသည်။")
                Exit Sub
            End If
            'Else
            '    MsgBox("လက်ဆောင်ခြင်းကိုဖျက်မရပါ")
            '    Exit Sub
            'End If
            Dim rtn As String = ""
            Dim jsonObject As New JObject()
            jsonObject("Rkey") = RegKey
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
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            DataClrs()
            If rtn = "Success" Then
                MsgBox("Delete Complete!")
                DataGridView1.Rows.Remove(DataGridView1.CurrentRow)
            Else
                MsgBox(rtn)
            End If

        Catch Ex As Exception

        End Try

    End Sub


    Public Sub CtrlAdd()
        Dgv_1 = Me.DataGridView1
    End Sub
    Public Sub CtrlRemove()
        'RemoveHandler Dgv_StkAdj.EditingControlShowing, AddressOf DataGridView1_EditingControlShowing
        Dgv_1 = Me.DataGridView1
    End Sub

    Private Sub UCRtnEdit_Leave(sender As Object, e As EventArgs) Handles Me.Leave
        CtrlRemove()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles PictureBox4.Click
        StockBalance()

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        If isConvertion = 1 Or isCosign = 1 Or isImei = 1 Then
            MsgBox("လက်ဆောင်ပစ္စည်း, Git Set နှင့် IMEI ပါဝင်သော ပစ္စည်းများကို အရေအတွက်ညှိမရပါ။")
            Exit Sub
        End If

        If AID_ = "" Or bCode_ = "" Or Store_ = "" Or Catg_ = "" Or StName_ = "" Then
            MsgBox("Select data first")
            Exit Sub
        End If

        Dim Qty As Double = ChangeNumber(lblTotalQty.Text)
        With FrmAdjustStock
            .txtQty.Text = Qty
            .lblUnit.Text = DataGridView1.CurrentRow.Cells(22).Value.ToString
            .ShowDialog()
            Qty = ChangeNumber(.txtQty.Text)
        End With
        If AID_ <> "" And bCode_ <> "" And FrmAdjustStock.isOk Then
            AdjQty(Qty)
        Else
            MsgBox("Update cancel!")
        End If
    End Sub
    Private Sub AdjQty(ByVal eQty As Double)
        Me.Cursor = Cursors.Hand
        Dim ins_ajd As String = ""
        Dim exq_c As String = ""
        'Dim orderList As New List(Of Dictionary(Of String, String))()
        'Dim map As New Dictionary(Of String, String)()
        'map("oQty") = ChangeNumber(Qty_)
        'map("eQty") = eQty
        'map("b_") = bCode_ 'Barcode
        'map("st_") = StName_ 'StockName
        'map("ctg_") = Catg_ 'Catg
        'map("u_") = Unit_ 'Unit
        'map("s_") = Store_ 'Store
        'map("AID") = AID_ 'Store
        'orderList.Add(map)

        Dim imei As Integer = 0
        If is_ImeiUsed Then imei = 1
        Dim exp As Integer = 0
        If is_ExpiredUsed Then exp = 1
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("rkey") = RegKey
        jsonObjectnew("RegAcNo") = RegAcNo
        jsonObjectnew("is_ExpireUsed") = exp
        jsonObjectnew("isIMEIUsed") = imei
        jsonObjectnew("LoginDate") = LoginDate.ToString("yyyy-MM-dd")
        'jsonObjectnew("address") = JArray.FromObject(orderList)
        jsonObjectnew("oQty") = ChangeNumber(Qty_).ToString
        jsonObjectnew("eQty") = eQty.ToString
        jsonObjectnew("b_") = bCode_ 'Barcode
        jsonObjectnew("st_") = StName_ 'StockName
        jsonObjectnew("ctg_") = Catg_ 'Catg
        jsonObjectnew("u_") = Unit_ 'Unit
        jsonObjectnew("s_") = Store_ 'Store
        jsonObjectnew("AID") = AID_ 'Store

        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Stock/DoStkAdj", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                Dgv_1.Rows.Remove(Dgv_1.CurrentRow)
                Me.Cursor = Cursors.Arrow
                DataClrs()
                DgvDetails.Rows.Clear()
            End If
            MsgBox(responseDictnew("message").ToString)
        End If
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
End Class



