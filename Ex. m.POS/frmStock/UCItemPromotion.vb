Imports System.Threading
Imports Newtonsoft.Json.Linq

Public Class UCItemPromotion
    Dim U As UCItemPromotion
    Public Shared Dgv_Promotion As DataGridView
    Private _editingPromotionID As Long = 0
    Private _editingPromotionStatus As String = ""
    Public Shared find_store As String

    Public Shared lbl_Search, lbl_EditType As Label
    Public Shared isGroupPromotion As Boolean
    Public Shared Select_Barcode As String
    Public Sub New()
        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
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
    Public Sub LoadIni()
        CtrlAdd()

        Select_Barcode = ""
        find_store = ""
        isGroupPromotion = False
        lbl_Search = Me.lblSearch
        lbl_EditType = Me.lblEditType
        EnsurePromotionIDColumn()
    End Sub
    Private Sub UCItemHistory_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(DgvPromotion)
        LoadIni()
    End Sub
    'Public Sub Find_form_Promotion(ByVal HistoryStore As String, ByVal DoType As String, ByVal SerchData As String)
    '    Me.Cursor = Cursors.WaitCursor
    '    Try
    '        Dgv_Promotion.Rows.Clear()
    '        Dim jsonObject As New JObject()
    '        jsonObject("RegKey") = RegKey
    '        jsonObject("LoginStore") = HistoryStore ' CboHistoryStore.Text
    '        jsonObject("cboDoType") = DoType 'cboDoTypeHistory.Text
    '        jsonObject("CboBlcSerch") = SerchData ' CboSerchHistory.Text
    '        Dim jsonToSend As String = jsonObject.ToString()
    '        Dim dt As DataTable
    '        Me.Cursor = Cursors.WaitCursor
    '        Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Stock/SearchStk_For_Promotion", jsonToSend)
    '        Me.Cursor = Cursors.Arrow
    '        If api.Success Then
    '            dt = api.Table
    '        Else
    '            With FrmNoData
    '                .data_ = api.ErrorCode
    '                .ShowDialog()
    '            End With
    '            Exit Sub
    '        End If
    '        If dt.Rows.Count > 0 Then
    '            lblSearchInfo.Text = HistoryStore & " " & DoType & " " & SerchData
    '            With Dgv_Promotion
    '                For j As Integer = 0 To dt.Rows().Count - 1
    '                    .Rows.Add()
    '                    .Rows(j).Cells(0).Value = j + 1
    '                    .Rows(j).Cells(1).Value = dt.Rows(j).Item("Barcode").ToString
    '                    .Rows(j).Cells(2).Value = dt.Rows(j).Item("StockName").ToString
    '                    .Rows(j).Cells(3).Value = dt.Rows(j).Item("Catg")
    '                    .Rows(j).Cells(4).Value = dt.Rows(j).Item("SubCatg")
    '                    .Rows(j).Cells(5).Value = dt.Rows(j).Item("BrdnName").ToString
    '                    .Rows(j).Cells(6).Value = dt.Rows(j).Item("Store").ToString
    '                    .Rows(j).Cells(7).Value = dt.Rows(j).Item("UName").ToString
    '                    .Rows(j).Cells(8).Value = dt.Rows(j).Item("AID").ToString
    '                Next
    '            End With
    '        End If
    '    Catch ex As Exception
    '        Me.Cursor = Cursors.Arrow
    '        With FrmNoData
    '            .data_ = (ex.Message)
    '            .ShowDialog()
    '        End With

    '    End Try
    'End Sub

    Public Sub CtrlAdd()
        Dgv_Promotion = Me.DgvPromotion
        RemoveHandler Dgv_Promotion.CellFormatting, AddressOf Dgv_His2_CellFormatting
        RemoveHandler Dgv_Promotion.CellClick, AddressOf Dgv_His2_CellClick

        AddHandler Dgv_Promotion.CellFormatting, AddressOf Dgv_His2_CellFormatting
        AddHandler Dgv_Promotion.CellClick, AddressOf Dgv_His2_CellClick
    End Sub
    Private Sub Dgv_His2_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) 'Handles DgvVr.CellFormatting
        If e.RowIndex < 0 Then Exit Sub
        If Dgv_Promotion.Columns(e.ColumnIndex).Name = "Column5" Then
            e.Value = My.Resources.Resources.Edit_last_edit
            e.FormattingApplied = True
        End If
    End Sub
    Private Sub Dgv_His2_CellClick(sender As Object, e As DataGridViewCellEventArgs) 'Handles DgvVr.CellClick
        If e.RowIndex < 0 Then Exit Sub
        If Dgv_Promotion.Columns(e.ColumnIndex).Name = "Column5" Then
            'StockHistory()
            Dim Barcode As String = Dgv_Promotion.Rows(e.RowIndex).Cells(1).Value.ToString()
            LoadPromotionDetail(Barcode)
        End If
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        FrmFindPromotion.ShowDialog()
    End Sub
    Private Function GetPromotionFilterType(ByVal doType As String) As String
        Select Case doType.Trim().ToUpper()
            Case "", "ALL", "အားလုံး"
                Return "ALL"

            Case "BARCODE"
                Return "BARCODE"

            Case "NAME", "အမည်"
                Return "NAME"

            Case "CATEGORY", "အမျိုးအစား"
                Return "CATEGORY"

            Case "SUBCATEGORY", "အမျိုးအစားခွဲ"
                Return "SUBCATEGORY"

            Case "BRAND"
                Return "BRAND"

            Case "RECORD"
                Return "RECORD"

            Case Else
                Return "ALL"
        End Select

    End Function
    Private Sub Conv_SP_toUpdate(ByVal b As String)
        Select Case b
            Case "BARCODE"
                isGroupPromotion = False
            Case "NAME"
                isGroupPromotion = False
            Case "CATEGORY"
                isGroupPromotion = True
            Case "SUBCATEGORY"
                isGroupPromotion = True
            Case "BRAND"
                isGroupPromotion = True
            Case "All"
                isGroupPromotion = False
            Case Else
                isGroupPromotion = False
        End Select
    End Sub
    Public Sub Find_form_Promotion(ByVal HistoryStore As String, ByVal DoType As String, ByVal SerchData As String,
    Optional ByVal SearchMode As String = "STOCK",
    Optional ByVal PromotionID As Long = 0,
    Optional ByVal Status As String = "ALL")
        'ByVal SDate As Date,
        'ByVal EDate As Date,
        Me.Cursor = Cursors.WaitCursor

        Try
            Dgv_Promotion.Rows.Clear()
            If String.IsNullOrWhiteSpace(HistoryStore) OrElse HistoryStore.Trim().ToUpper() = "ALL" Then
                With FrmWarrningDialog
                    .lblData.Text = "Promotion ပေးမည့်ဆိုင်ကို ရွေးချယ်ပါ။"
                    .ShowDialog()
                End With
                'MessageBox.Show("Promotion ပေးမည့်ဆိုင်ကို ရွေးချယ်ပါ။", "Promotion", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            End If
            'If EDate.Date < SDate.Date Then
            '    MessageBox.Show("Promotion ကုန်ဆုံးရက် မမှန်ပါ။", "Promotion",
            '        MessageBoxButtons.OK, MessageBoxIcon.Information)
            '    Exit Sub
            'End If

            Dim FilterType As String = GetPromotionFilterType(DoType)
            Dim RecordCount As Integer = 0
            If FilterType = "RECORD" Then
                If Not Integer.TryParse(SerchData.Trim(),
                    RecordCount) OrElse RecordCount <= 0 Then
                    With FrmWarrningDialog
                        .lblData.Text = "Record အရေအတွက်မှန်ကန်စွာ ထည့်ပါ။"
                        .ShowDialog()
                    End With
                    'MessageBox.Show("Record အရေအတွက်မှန်ကန်စွာ ထည့်ပါ။", "Promotion", MessageBoxButtons.OK,
                    'MessageBoxIcon.Information)
                    Exit Sub
                End If
            End If

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("LoginStore") = HistoryStore
            jsonObject("cboDoType") = FilterType
            jsonObject("CboBlcSerch") = SerchData
            jsonObject("SearchMode") = SearchMode
            jsonObject("RecordCount") = RecordCount
            'jsonObject("StartDate") = SDate.Date.ToString("yyyy-MM-dd")
            'jsonObject("EndDate") = EDate.Date.ToString("yyyy-MM-dd")
            jsonObject("PromotionID") = PromotionID
            jsonObject("Status") = Status
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Stock/SearchStk_For_Promotion", jsonToSend)

            If Not api.Success Then
                With FrmNoData
                    .data_ = api.ErrorCode
                    .ShowDialog()
                End With
                Exit Sub
            End If

            Dim dt As DataTable = api.Table

            If dt Is Nothing OrElse
               dt.Rows.Count = 0 Then
                lbl_Search.Text = HistoryStore & " - Data မရှိပါ"
                Exit Sub
            End If
            find_store = HistoryStore
            Conv_SP_toUpdate(DoType)
            lbl_Search.Text = HistoryStore & " / " & DoType & " / " & SerchData '& " (" & dt.Rows.Count.ToString() & ")"
            If isGroupPromotion Then
                lbl_EditType.Text = "အုပ်စုတစ်ခုလုံး promotion"
            Else
                lbl_EditType.Text = "ပစ္စည်းတစ်ခုချင်းစီ promotion"
            End If
            BindPromotionGrid(dt)
        Catch ex As Exception
            With FrmNoData
                .data_ = ex.Message
                .ShowDialog()
            End With
        Finally
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub

    Private Sub BindPromotionGrid(ByVal dt As DataTable)
        Dgv_Promotion.Rows.Clear()
        If dt Is Nothing Then Exit Sub

        With Dgv_Promotion
            For j As Integer = 0 To dt.Rows.Count - 1
                .Rows.Add()
                .Rows(j).Cells(0).Value = j + 1
                .Rows(j).Cells(1).Value = dt.Rows(j).Item("Barcode").ToString()
                .Rows(j).Cells(2).Value = dt.Rows(j).Item("StockName").ToString()
                Dim discountText As String = ""
                If dt.Columns.Contains("DiscountPercent") AndAlso dt.Rows(j)("DiscountPercent") IsNot DBNull.Value Then
                    Dim discountPercent As Decimal = CDec(dt.Rows(j)("DiscountPercent"))
                    If discountPercent > 0 Then
                        discountText = discountPercent.ToString("0.##") & " %"
                    End If
                End If
                .Rows(j).Cells("colDiscountPercent").Value = discountText                'ကျန်တဲ့ Hidden Column များ
                .Rows(j).Cells(3).Value = dt.Rows(j).Item("Catg").ToString()
                .Rows(j).Cells(4).Value = dt.Rows(j).Item("SubCatg").ToString()
                .Rows(j).Cells(5).Value = dt.Rows(j).Item("BrdnName").ToString()
                .Rows(j).Cells(6).Value = dt.Rows(j).Item("Store").ToString()
                .Rows(j).Cells(7).Value = dt.Rows(j).Item("UName").ToString()
                .Rows(j).Cells(8).Value = dt.Rows(j).Item("AID").ToString()

                'Dgv_Promotion.Columns("PromotionID").Visible = False
                .Rows(j).Cells("PromotionID").Value = dt.Rows(j).Item("PromotionID")
            Next

        End With
    End Sub

    Private Sub LoadPromotionDetail(ByVal Barcode As String)
        Me.Cursor = Cursors.WaitCursor
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("LoginStore") = find_store ' CboHistoryStore.Text.Trim()
            jsonObject("Barcode") = Barcode.Trim()
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Stock/GetPromotionDetail", jsonToSend)
            If Not api.Success Then
                With FrmNoData
                    .data_ = api.ErrorCode
                    .ShowDialog()
                End With
                Exit Sub
            End If

            If isGroupPromotion = False Then
                Select_Barcode = Barcode.Trim()
                lbl_Search.Text = find_store & " / Barcode - " & Select_Barcode
            End If
            Dim dt As DataTable = api.Table
            If dt Is Nothing OrElse
               dt.Rows.Count = 0 Then
                ClearPromotionDetail()
                'MessageBox.Show("ဒီ Item မှာ အရင် Promotion မရှိပါ။", "Promotion", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            End If

            Dim dr As DataRow = dt.Rows(0)
            _editingPromotionID = CLng(dr("PromotionID"))
            _editingPromotionStatus = dr("PromotionStatus").ToString()
            txtSDate.Value = CDate(dr("StartDate"))
            txtEDate.Value = CDate(dr("EndDate"))
            Dim d1 As Nullable(Of Decimal) = GetNullableDecimal(dr("DiscountP1"))
            Dim d2 As Nullable(Of Decimal) = GetNullableDecimal(dr("DiscountP2"))
            Dim d3 As Nullable(Of Decimal) = GetNullableDecimal(dr("DiscountP3"))

            chkPrice1.Checked = d1.HasValue
            chkPrice2.Checked = d2.HasValue
            chkPrice3.Checked = d3.HasValue

            If d1.HasValue Then
                txtPercent.Text = d1.Value.ToString()
            ElseIf d2.HasValue Then
                txtPercent.Text = d2.Value.ToString()
            ElseIf d3.HasValue Then
                txtPercent.Text = d3.Value.ToString()
            Else
                txtPercent.Text = "0"
            End If

            Dim isActive As Boolean = CBool(dr("IsActive"))
            btnStopPromotion.Enabled = isActive
            BtnSave.Enabled = isActive
            BtnSave.Text = If(isActive, "Update", "Stopped")
            '/*
            '    အရေးကြီး:
            '    PromotionID တူတဲ့ Item အားလုံး
            '    DGV ထဲပြန်တင်ပါမယ်။
            '*/
            'BindPromotionGrid(dt)
        Catch ex As Exception
            With FrmNoData
                .data_ = ex.Message
                .ShowDialog()
            End With

        Finally
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub
    Private Function GetNullableDecimal(ByVal value As Object) As Nullable(Of Decimal)
        If value Is Nothing OrElse
           value Is DBNull.Value OrElse
           String.IsNullOrWhiteSpace(value.ToString()) Then
            Return Nothing
        End If
        Return CDec(value)
    End Function
    Private Sub ClearPromotionDetail()
        _editingPromotionID = 0
        _editingPromotionStatus = ""
        txtSDate.Value = LoginDate
        txtEDate.Value = LoginDate
        txtPercent.Text = "0"
        chkPrice1.Checked = False
        chkPrice2.Checked = False
        chkPrice3.Checked = False
        BtnSave.Enabled = True
        'btnSavePromotion.Text = "Save"
        btnStopPromotion.Enabled = False
        'Select_Barcode = ""
        'find_store = ""
        isGroupPromotion = False
    End Sub
    Private Sub SavePromotion()
        If String.IsNullOrWhiteSpace(find_store) Then
            With FrmWarrningDialog
                .lblData.Text = ("Promotion ပေးမည့်ဆိုင်ကို ရွေးပါ။")
                .ShowDialog()
            End With
            'MessageBox.Show("Promotion ပေးမည့်ဆိုင်ကို ရွေးပါ။")
            Exit Sub
        End If

        If Dgv_Promotion.Rows.Count = 0 Then
            With FrmWarrningDialog
                .lblData.Text = ("Promotion ပေးမည့် Item မရှိပါ။")
                .ShowDialog()
            End With
            'MessageBox.Show("Promotion ပေးမည့် Item မရှိပါ။")
            Exit Sub
        End If

        If txtEDate.Value.Date < txtSDate.Value.Date Then
            With FrmWarrningDialog
                .lblData.Text = ("Promotion ကုန်ဆုံးရက် မမှန်ပါ။")
                .ShowDialog()
            End With
            'MessageBox.Show("Promotion ကုန်ဆုံးရက် မမှန်ပါ။")
            Exit Sub
        End If

        Dim discountPercent As Decimal
        If Not Decimal.TryParse(txtPercent.Text.Trim(), discountPercent) OrElse
           discountPercent <= 0 OrElse
           discountPercent > 100 Then
            With FrmWarrningDialog
                .lblData.Text = ("Promotion Discount % မှန်ကန်စွာထည့်ပါ။")
                .ShowDialog()
            End With
            'MessageBox.Show("Promotion Discount % မှန်ကန်စွာထည့်ပါ။")
            Exit Sub
        End If

        If Not chkPrice1.Checked AndAlso
           Not chkPrice2.Checked AndAlso
           Not chkPrice3.Checked Then
            'MessageBox.Show("Promotion ပေးမည့် ဈေးနှုန်းကို ရွေးပါ။")
            With FrmWarrningDialog
                .lblData.Text = ("Promotion ပေးမည့် ဈေးနှုန်းကို ရွေးပါ။")
                .ShowDialog()
            End With
            Exit Sub
        End If

        Dim itemArray As New JArray()
        If isGroupPromotion Then
            For Each dgvRow As DataGridViewRow
            In Dgv_Promotion.Rows
                If dgvRow.IsNewRow Then Continue For
                Dim Barcode As String = Convert.ToString(dgvRow.Cells(1).Value).Trim()
                If Barcode = "" Then Continue For
                Dim item As New JObject()
                item("Barcode") = Barcode
                If chkPrice1.Checked Then
                    item("DiscountP1") = discountPercent
                Else
                    item("DiscountP1") = JValue.CreateNull()
                End If
                If chkPrice2.Checked Then
                    item("DiscountP2") = discountPercent
                Else
                    item("DiscountP2") = JValue.CreateNull()
                End If
                If chkPrice3.Checked Then
                    item("DiscountP3") = discountPercent
                Else
                    item("DiscountP3") = JValue.CreateNull()
                End If
                itemArray.Add(item)
            Next
        Else
            If Select_Barcode = "" Then
                With FrmWarrningDialog
                    .lblData.Text = ("ပစ္စည်းတစ်ခုချင်းစီ Promotion ပေးရန်အတွက် Details click!")
                    .ShowDialog()
                End With
                'MessageBox.Show("ပစ္စည်းတစ်ခုချင်းစီ Promotion ပေးရန်အတွက် Details click!")
                Exit Sub
            End If
            '====================
            Dim item As New JObject()
            item("Barcode") = Select_Barcode
            If chkPrice1.Checked Then
                item("DiscountP1") = discountPercent
            Else
                item("DiscountP1") = JValue.CreateNull()
            End If
            If chkPrice2.Checked Then
                item("DiscountP2") = discountPercent
            Else
                item("DiscountP2") = JValue.CreateNull()
            End If
            If chkPrice3.Checked Then
                item("DiscountP3") = discountPercent
            Else
                item("DiscountP3") = JValue.CreateNull()
            End If
            itemArray.Add(item)
            '====================
        End If

        If itemArray.Count = 0 Then
            'MessageBox.Show("Promotion ပေးမည့် Item မရှိပါ။")
            With FrmWarrningDialog
                .lblData.Text = ("Promotion ပေးမည့် Item မရှိပါ။")
                .ShowDialog()
            End With
            Exit Sub
        End If
        Me.Cursor = Cursors.WaitCursor
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("LoginStore") = find_store ' CboHistoryStore.Text.Trim()
            jsonObject("UName") = "" ' LoginUserName
            jsonObject("PromotionID") = _editingPromotionID
            jsonObject("PromotionName") = ""
            jsonObject("StartDate") = txtSDate.Value.Date.ToString("yyyy-MM-dd")
            jsonObject("EndDate") = txtEDate.Value.Date.ToString("yyyy-MM-dd")
            jsonObject("Items") = itemArray
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Stock/SavePromotion", jsonToSend)
            If Not api.Success Then
                With FrmNoData
                    .data_ = api.ErrorCode
                    .ShowDialog()
                End With
                Exit Sub
            End If
            Dim dt As DataTable = api.Table
            If dt Is Nothing OrElse
               dt.Rows.Count = 0 Then
                With FrmWarrningDialog
                    .lblData.Text = ("Promotion Save မအောင်မြင်ပါ။")
                    .ShowDialog()
                End With
                'MessageBox.Show("Promotion Save မအောင်မြင်ပါ။")
                Exit Sub
            End If
            _editingPromotionID = CLng(dt.Rows(0)("PromotionID"))
            'MessageBox.Show(dt.Rows(0)("Message").ToString(), "Promotion", MessageBoxButtons.OK, MessageBoxIcon.Information)
            With FrmComplete
                .lblData.Text = dt.Rows(0)("Message").ToString()
                .ShowDialog()
            End With
            ClearPromotionDetail()
            Dgv_Promotion.Rows.Clear()
            'Dim firstBarcode As String = itemArray(0)("Barcode").ToString()
            'LoadPromotionDetail(firstBarcode)
            If isGroupPromotion = False Then lbl_Search.Text = ""
        Catch ex As Exception
            With FrmNoData
                .data_ = ex.Message
                .ShowDialog()
            End With
        Finally
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles BtnSave.Click
        SavePromotion()
    End Sub
    Private Sub StopPromotion()
        If _editingPromotionID <= 0 Then
            With FrmWarrningDialog
                .lblData.Text = "Stop လုပ်မည့် Promotion ကို Details မှရွေးပါ။"
                .ShowDialog()
            End With
            'MessageBox.Show("Stop လုပ်မည့် Promotion ကို Details မှရွေးပါ။")
            Exit Sub
        End If
        With FrmYesNoDiaglo
            .lblStatus.Text = ("ဒီ Promotion ကို ရပ်တန့်မှာ သေချာပါသလား?")
            .ShowDialog()
            If .isYes = False Then
                Exit Sub
            End If
        End With

        'If MessageBox.Show("ဒီ Promotion ကို ရပ်တန့်မှာ သေချာပါသလား?", "Stop Promotion", MessageBoxButtons.YesNo,
        '    MessageBoxIcon.Question) <> DialogResult.Yes Then
        '    Exit Sub
        'End If

        Me.Cursor = Cursors.WaitCursor
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("LoginStore") = find_store ' CboHistoryStore.Text.Trim()
            jsonObject("UName") = LoginCashAccount
            jsonObject("PromotionID") = _editingPromotionID
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Stock/StopPromotion", jsonToSend)
            If Not api.Success Then
                With FrmNoData
                    .data_ = api.ErrorCode
                    .ShowDialog()
                End With
                Exit Sub
            End If
            Dim dt As DataTable = api.Table
            If dt Is Nothing OrElse
               dt.Rows.Count = 0 Then
                With FrmWarrningDialog
                    .lblData.Text = ("Stop Promotion မအောင်မြင်ပါ။")
                    .ShowDialog()
                End With
                'MessageBox.Show("Stop Promotion မအောင်မြင်ပါ။")
                Exit Sub
            End If
            With FrmComplete
                .lblData.Text = dt.Rows(0)("Message").ToString()
                .ShowDialog()
            End With
            'MessageBox.Show(dt.Rows(0)("Message").ToString(), "Promotion", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ClearPromotionDetail()
            Dgv_Promotion.Rows.Clear()
            'လိုအပ်လျှင် Search ပြန်ခေါ်ပါ
            'btnSearchPromotion.PerformClick()
        Catch ex As Exception
            With FrmNoData
                .data_ = ex.Message
                .ShowDialog()
            End With
        Finally
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub
    Private Sub EnsurePromotionIDColumn()
        If Not Dgv_Promotion.Columns.Contains("PromotionID") Then
            Dim col As New DataGridViewTextBoxColumn()
            With col
                .Name = "PromotionID"
                .HeaderText = "PromotionID"
                .DataPropertyName = "PromotionID"
                .ValueType = GetType(Long)
                .Visible = False
            End With
            Dgv_Promotion.Columns.Add(col)
        Else
            Dgv_Promotion.Columns("PromotionID").Visible = False
        End If
    End Sub
    Private Function GetRowPromotionID(ByVal dgvRow As DataGridViewRow) As Long
        Dim promotionID As Long = 0
        Dim rawValue As Object = Nothing
        'Named Column မှ ဖတ်ခြင်း
        If Dgv_Promotion.Columns.Contains("PromotionID") Then
            rawValue = dgvRow.Cells("PromotionID").Value
            If rawValue IsNot Nothing AndAlso
               rawValue IsNot DBNull.Value AndAlso
               Long.TryParse(rawValue.ToString(), promotionID) Then
                Return promotionID
            End If
        End If
        'DataSource Binding ဖြစ်လျှင် ဖတ်ခြင်း
        If TypeOf dgvRow.DataBoundItem Is DataRowView Then
            Dim drv As DataRowView = DirectCast(dgvRow.DataBoundItem, DataRowView)
            If drv.Row.Table.Columns.Contains("PromotionID") Then
                rawValue = drv("PromotionID")
                If rawValue IsNot Nothing AndAlso
                   rawValue IsNot DBNull.Value AndAlso
                   Long.TryParse(rawValue.ToString(), promotionID) Then
                    Return promotionID
                End If
            End If
        End If
        Return 0
    End Function
    Private Sub BulkStopPromotion()
        If String.IsNullOrWhiteSpace(find_store) Then
            MessageBox.Show("Promotion ရပ်တန့်မည့်ဆိုင်ကို ရွေးပါ။")
            Exit Sub
        End If
        If Dgv_Promotion.Rows.Count = 0 Then
            MessageBox.Show("Stop လုပ်မည့် Promotion မရှိပါ။")
            Exit Sub
        End If
        'PromotionID တူတာတွေ ထပ်မပါစေရန်
        Dim promotionIDs As New HashSet(Of Long)()
        For Each dgvRow As DataGridViewRow
            In Dgv_Promotion.Rows
            If dgvRow.IsNewRow Then
                Continue For
            End If
            Dim promotionID As Long = GetRowPromotionID(dgvRow)
            If promotionID > 0 Then
                promotionIDs.Add(promotionID)
            End If
        Next
        If promotionIDs.Count = 0 Then
            MessageBox.Show("DGV ထဲမှာ PromotionID မတွေ့ပါ။")
            Exit Sub
        End If
        Dim confirmMessage As String = promotionIDs.Count.ToString() & " ခုသော Promotion များကို ရပ်တန့်မှာ သေချာပါသလား?"
        If MessageBox.Show(confirmMessage, "Bulk Stop Promotion", MessageBoxButtons.YesNo,
            MessageBoxIcon.Question) <> DialogResult.Yes Then
            Exit Sub
        End If
        Me.Cursor = Cursors.WaitCursor
        Try
            Dim itemArray As New JArray()
            For Each promotionID As Long
                In promotionIDs
                Dim item As New JObject()
                item("PromotionID") = promotionID
                itemArray.Add(item)
            Next
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("LoginStore") = find_store
            jsonObject("UName") = LoginCashAccount
            jsonObject("Items") = itemArray
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Stock/StopPromotion", jsonToSend)
            If Not api.Success Then
                With FrmNoData
                    .data_ = api.ErrorCode
                    .ShowDialog()
                End With
                Exit Sub
            End If
            Dim dt As DataTable = api.Table
            If dt Is Nothing OrElse dt.Rows.Count = 0 Then
                'MessageBox.Show("Bulk Stop Promotion မအောင်မြင်ပါ။")
                With FrmNoData
                    .data_ = "Bulk Stop Promotion မအောင်မြင်ပါ။"
                    .ShowDialog()
                End With
                Exit Sub
            End If
            With FrmComplete
                .lblData.Text = dt.Rows(0)("Message").ToString()
                .ShowDialog()
            End With
            'MessageBox.Show(dt.Rows(0)("Message").ToString(), "Bulk Stop Promotion", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ClearPromotionDetail()
            Dgv_Promotion.Rows.Clear()
            'Promotion Search ပြန်ခေါ်ရန်
            btnStopPromotion.PerformClick()
        Catch ex As Exception
            With FrmNoData
                .data_ = ex.Message
                .ShowDialog()
            End With
        Finally
            Me.Cursor = Cursors.Arrow
        End Try

    End Sub
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btnStopPromotion.Click
        'Group Promotion ဖြစ်လျှင် Bulk Stop
        If isGroupPromotion Then
            BulkStopPromotion()
            Exit Sub
        End If

        'Single Promotion Select လုပ်ထားလျှင် Single Stop
        If _editingPromotionID > 0 Then
            StopPromotion()
            Exit Sub
        End If
        'ဘာမှ Select မလုပ်ထားလျှင်
        With FrmWarrningDialog
            .lblData.Text = "Stop Promotion လုပ်ရန် Data Select လုပ်ပါ။"
            .ShowDialog()
        End With
        'MessageBox.Show("Stop Promotion လုပ်ရန် Data Select လုပ်ပါ။", "Stop Promotion", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub
    'Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btnStopPromotion.Click
    '    If isGroupPromotion = False And _editingPromotionID = 0 Then
    '        MessageBox.Show("Stop Promotion လုပ်ရန် Data Select လုပ်ပါ။")
    '    End If
    '    If isGroupPromotion Then
    '        BulkStopPromotion()
    '    ElseIf _editingPromotionID > 0 Then
    '        StopPromotion()
    '    End If
    'End Sub
End Class
