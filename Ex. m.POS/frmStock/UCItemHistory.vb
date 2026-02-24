Imports System.Data.SQLite
Imports System.Threading
Imports Newtonsoft.Json.Linq

Public Class UCItemHistory
    Dim U As UCItemHistory
    Dim Dgv_history As DataGridView
    Dim Dgv_RptStkAdj, Dgv_Conv, Dgv_IMEI As DataGridView
    Dim Sr_Type As String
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
    Private Sub DgvDesign2(ByVal dgv As DataGridView)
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

    Public Sub LoadIni()
        Dgv_history = Me.DgvHistory
        Dgv_RptStkAdj = Me.DataGridView2
        Dgv_Conv = Me.DataGridView3
        Dgv_IMEI = Me.DgvIMEI
        LoadShop()

        AddCombo()
        If is_ImeiUsed = True Then
            cboType.Items.Add("IMEI ရာဇဝင်ကြည့်ရန်")
        End If
        cboDate.SelectedIndex = 0

        pnlAdj.Visible = True
        pnlItemHistory.Visible = False
        pnlConv.Visible = False
        cboType.SelectedIndex = 0
        CboDateConv.SelectedIndex = 0
    End Sub
    Public Sub AddCombo()
        cboType.Items.Clear()
        cboType.Items.Add("အရေအတွက်ညှိခြင်း")
        cboType.Items.Add("ပစ္စည်းရာဇဝင်ကြည့်ရန်")
        cboType.Items.Add("Conversion Record")
    End Sub

    Private Sub UCItemHistory_Load(sender As Object, e As EventArgs) Handles Me.Load
        DgvDesign2(DgvHistory)
        DgvDesign2(DataGridView2)
        'DgvDesign2(DataGridView1)
        DgvDesign2(DataGridView3)
        DgvDesign2(DgvIMEI)
        LoadIni()

        Dgv_history.Visible = False
        Dgv_RptStkAdj.Visible = False
        'Dgv_Rpt.Visible = True

        Dgv_RptStkAdj.Location = New Point(1, 98)
        Dgv_RptStkAdj.Width = 1092
        Dgv_RptStkAdj.Height = 511

        Dgv_history.Location = New Point(1, 98)
        Dgv_history.Width = 1092
        Dgv_history.Height = 511

        'Dgv_Rpt.Location = New Point(1, 82)
        'Dgv_Rpt.Width = 1091
        'Dgv_Rpt.Height = 530

        Dgv_Conv.Location = New Point(1, 98)
        Dgv_Conv.Width = 1092
        Dgv_Conv.Height = 511

        Dgv_IMEI.Location = New Point(1, 98)
        Dgv_IMEI.Width = 1092
        Dgv_IMEI.Height = 511
    End Sub
    Private Sub cboType_DropDownClosed(sender As Object, e As EventArgs) Handles cboType.DropDownClosed
        pnlAdj.Visible = False
        pnlItemHistory.Visible = False
        pnlConv.Visible = False
        Select Case cboType.Text
            Case "ပစ္စည်းရာဇဝင်ကြည့်ရန်"
                pnlItemHistory.Visible = True

                SetBarcode()
                Dgv_IMEI.Visible = False
                Dgv_history.Visible = True
                Dgv_RptStkAdj.Visible = False
                Dgv_Conv.Visible = False


            Case "အရေအတွက်ညှိခြင်း"
                pnlAdj.Visible = True
                AddComboNormal()
                Dgv_IMEI.Visible = False
                Dgv_history.Visible = False
                Dgv_RptStkAdj.Visible = True
                Dgv_Conv.Visible = False

            Case "Conversion Record"
                'Load_Store()
                pnlConv.Visible = True
                Dgv_IMEI.Visible = False
                Dgv_history.Visible = False
                Dgv_RptStkAdj.Visible = False
                Dgv_Conv.Visible = True

            Case "IMEI ရာဇဝင်ကြည့်ရန်"

                SetBarcode()
                Dgv_IMEI.Visible = True
                Dgv_history.Visible = False
                Dgv_RptStkAdj.Visible = False
                Dgv_Conv.Visible = False

        End Select
    End Sub
    Private Sub cboDoType_DropDownClosed(sender As Object, e As EventArgs) Handles cboDoType.TextChanged
        Select Case cboDoType.Text
            Case "Barcode"
                SetBarcode()
            Case "အမည်"
                Dim qy As String = ""
                Dim qyLite As String = ""
                qy = " Where Store = N'" & LoginStore & "'"
                qyLite = " Where Store = '" & LoginStore & "'"
                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select StockName From TblStock  " & qyLite & " Group By StockName", con_off)
                da.Fill(ds, "A")
                Dim R As DataRow = ds.Tables("A").NewRow
                R("StockName") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                CboSerch.DataSource = ds.Tables("A")
                CboSerch.DisplayMember = "StockName"
            Case "အမျိုးအစား"
                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select Catg From TblCatg", con_off)
                da.Fill(ds, "A")
                Dim R As DataRow = ds.Tables("A").NewRow
                R("Catg") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                CboSerch.DataSource = ds.Tables("A")
                CboSerch.DisplayMember = "Catg"
            Case "ဆိုင် / ဆိုင်ခွဲ မှ", "ဆိုင် / ဆိုင်ခွဲ သို့", "ဆိုင် / ဆိုင်ခွဲ"
                CboSerch.DataSource = Store_Table
                CboSerch.DisplayMember = "Store"
                CboSerch.Text = LoginStore
        End Select
    End Sub

    Private Sub cboDoTypeHistory_DropDownClosed(sender As Object, e As EventArgs) Handles cboDoTypeHistory.TextChanged
        Select Case cboDoType.Text
            Case "Barcode"
                Dim qy As String = " Where Store = N'" & LoginStore & "'"
                Dim qyLite As String = " Where Store = '" & LoginStore & "'"
                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select Barcode From TblStock " & qyLite & " Group By Barcode", con_off)
                da.Fill(ds, "A")
                Dim R As DataRow = ds.Tables("A").NewRow
                R("Barcode") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                CboSerchHistory.DataSource = ds.Tables("A")
                CboSerchHistory.DisplayMember = "Barcode"
            Case "အမည်"
                Dim qy As String = ""
                Dim qyLite As String = ""
                qy = " Where Store = N'" & LoginStore & "'"
                qyLite = " Where Store = '" & LoginStore & "'"
                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select StockName From TblStock  " & qyLite & " Group By StockName", con_off)
                da.Fill(ds, "A")
                Dim R As DataRow = ds.Tables("A").NewRow
                R("StockName") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                CboSerchHistory.DataSource = ds.Tables("A")
                CboSerchHistory.DisplayMember = "StockName"
            Case "အမျိုးအစား"
                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select Catg From TblCatg", con_off)
                da.Fill(ds, "A")
                Dim R As DataRow = ds.Tables("A").NewRow
                R("Catg") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                CboSerch.DataSource = ds.Tables("A")
                CboSerch.DisplayMember = "Catg"
            Case "ဆိုင် / ဆိုင်ခွဲ မှ", "ဆိုင် / ဆိုင်ခွဲ သို့", "ဆိုင် / ဆိုင်ခွဲ"
                CboSerchHistory.DataSource = Store_Table
                CboSerchHistory.DisplayMember = "Store"
                CboSerchHistory.Text = LoginStore
        End Select
    End Sub
    Public Sub AddComboNormal()
        AllStoreLoad()
        cboDoType.Items.Clear()
        cboDoType.Items.Add("")
        cboDoType.Items.Add("Barcode")
        cboDoType.Items.Add("အမည်")
        cboDoType.Items.Add("အမျိုးအစား")
        cboDoType.Items.Add("ဆိုင် / ဆိုင်ခွဲ")
    End Sub

    Private Sub LoadShop()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select Store From TblStore", con_off)
        da.Fill(ds, "A")
        Dim R As DataRow = ds.Tables("A").NewRow
        R("Store") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        cboStore.DataSource = ds.Tables("A")
        cboStore.DisplayMember = "Store"
    End Sub
    Private Sub Load_Store()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select Store From TblStore", con_off)
        da.Fill(ds, "A")
        cboDoType.Items.Clear()
        For i As Integer = 0 To ds.Tables("A").Rows.Count - 1
            If ds.Tables("A").Rows(i).Item("Store").ToString <> "" Then cboDoType.Items.Add(ds.Tables("A").Rows(i).Item("Store").ToString)
        Next
    End Sub
    Private Sub SetBarcode()
        Dim qy As String = " Where Store = N'" & LoginStore & "'"
        Dim qyLite As String = " Where Store = '" & LoginStore & "'"
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select Barcode From TblStock " & qyLite & " Group By Barcode", con_off)
        da.Fill(ds, "A")
        Dim R As DataRow = ds.Tables("A").NewRow
        R("Barcode") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        CboSerch.DataSource = ds.Tables("A")
        CboSerch.DisplayMember = "Barcode"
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
    Private Sub CboDateConv_TextChanged(sender As Object, e As EventArgs) Handles CboDateConv.TextChanged
        If CboDateConv.Text = "Custom" Then
            txtDt1.Visible = True
            txtDt2.Visible = True
            CboDateConv.Visible = False
        Else
            txtDt1.Visible = False
            txtDt2.Visible = False
            CboDateConv.Visible = True
        End If
    End Sub
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button15.Click


        If cboType.Text = "" Then
            MsgBox("Select ရှာဖွေမှုပုံစံ")
            Exit Sub
        End If

        If cboType.Text = "အရေအတွက်ညှိခြင်း" Then
            Sr_Type = cboType.Text
            SearchStkAdj()
        ElseIf cboType.Text = "ပစ္စည်းရာဇဝင်ကြည့်ရန်" Then
            If CboSerch.Text = "" Then
                MsgBox("Select barcode!")
                Exit Sub
            End If
            If cboDoType.Text = "" Then
                MsgBox("Select Store!")
                Exit Sub
            End If
            StockHistory()
        ElseIf cboType.Text = "IMEI ရာဇဝင်ကြည့်ရန်" Then
            If CboSerch.Text = "" Then
                MsgBox("Select barcode!")
                Exit Sub
            End If
            If cboDoType.Text = "" Then
                MsgBox("Select Store!")
                Exit Sub
            End If
            IMEI_History()
        ElseIf cboType.Text = "Conversion Record" Then
            RptConv()
        End If
    End Sub
    Public Sub RptConv()
        Me.Cursor = Cursors.WaitCursor
        Try
            Dim dts As String = "" ' New Date(Today.Year, Today.Month, 1)   ' လ current ရဲ့ 1ရက်
            Dim dte As String = "" 'Today.ToString("yyyy-MM-dd")         ' လက်ရှိ Date အပြည့်
            Select Case CboDateConv.Text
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
                    dts = txtDt1.Value.ToString("yyyy-MM-dd")
                    dte = txtDt2.Value.ToString("yyyy-MM-dd")
            End Select

            Dim store As String = If(String.IsNullOrWhiteSpace(cboStore.Text), "NULL", cboStore.Text)
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("StartDate") = dts
            jsonObject("EndDate") = dte
            jsonObject("Store") = store
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Stock/RptConv_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            BuildTreeGrid(dt)
            Dgv_Conv.DefaultCellStyle.WrapMode = DataGridViewTriState.True
            Dgv_Conv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
            '    End If
            'End With
            Rpt_Print_Label = cboType.Text
            Rpt_Print_Dgv = Dgv_Conv
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
        Me.Cursor = Cursors.Arrow
    End Sub

    Private Sub BuildTreeGrid(dt As DataTable)
        Dgv_Conv.Columns.Clear()
        Dgv_Conv.Rows.Clear()
        Dgv_Conv.AllowUserToAddRows = False

        ' Define columns
        Dgv_Conv.Columns.Add("No.", "Row")
        Dgv_Conv.Columns.Add("Barcode", "cBarcode")
        Dgv_Conv.Columns.Add("ပစ္စည်းအမည်", "cName")
        Dgv_Conv.Columns.Add("ဆိုင်/ဆိုင်ခွဲ", "Store")
        Dgv_Conv.Columns.Add("အရေအတွက်", "Qty")
        Dgv_Conv.Columns.Add("Unit", "unit")

        Dgv_Conv.Columns(1).Width = 200
        Dgv_Conv.Columns(2).Width = 200

        Dim groups = dt.AsEnumerable().
    GroupBy(Function(r)
                Dim dtVal As Date
                Dim raw = r("IDate").ToString()
                If Not Date.TryParseExact(raw, {"dd/MM/yyyy", "MM/dd/yyyy", "yyyy-MM-dd"},
                                  Globalization.CultureInfo.InvariantCulture,
                                  Globalization.DateTimeStyles.None, dtVal) Then
                    dtVal = Date.MinValue
                End If
                Return New With {
            Key .cBarcode = If(IsDBNull(r("cBarcode")), "", r("cBarcode").ToString()),
            Key .Date = dtVal
        }
            End Function)

        Dim i As Integer = 1
        For Each grp In groups
            ' Add Header Row
            Dim cQty As Double = 0
            Dim Dr() As DataRow
            Dr = dt.Select("cBarcode = '" & grp.Key.cBarcode & "'")
            Dim CName As String = Dr(0).Item("cName").ToString

            For g As Integer = 0 To Dr.Length - 1
                If Dr(g).Item("cQty") > 0 Then
                    cQty = Dr(g).Item("cQty")
                    Exit For
                End If
            Next

            Dim headerText = $"{grp.Key.cBarcode} ({grp.Key.Date:yyyy-MM-dd})"
            Dim headerIndex = Dgv_Conv.Rows.Add(i, headerText, CName, Dr(0).Item("Store"), cQty, Dr(0).Item("Unit"))
            Dgv_Conv.Rows(headerIndex).DefaultCellStyle.BackColor = Color.LightGray
            Dgv_Conv.Rows(headerIndex).DefaultCellStyle.Font = New Font(Dgv_Conv.Font, FontStyle.Bold)
            i += 1
            ' Add detail rows
            For Each r In grp
                Dim indentItem = "    " & r.Field(Of String)("Barcode")
                'Dim qty = r.Field(Of Decimal)("Qty").ToString("0.###")
                'Dim price = r.Field(Of Decimal)("Price").ToString("0.##")
                Dgv_Conv.Rows.Add("", r.Field(Of String)("Barcode"), r.Field(Of String)("SName"), r.Field(Of String)("Store"), r.Field(Of Double)("Qty"), r.Field(Of String)("unit"))
            Next
        Next
    End Sub

    Public Sub IMEI_History()
        Me.Cursor = Cursors.WaitCursor
        Try
            Dim bc_ As String = CboSerch.Text
            Dim st_ As String = cboDoType.Text
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("Store") = st_
            jsonObject("Barcode") = bc_
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Stock/IMEI_History_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            Dim dv As New DataView(dt)
            dv.Sort = "IDate  DESC"   ' Column နာမည်
            Dim sortedDt As DataTable = dv.ToTable()

            Dgv_IMEI.Rows.Clear()
            If sortedDt IsNot Nothing AndAlso sortedDt.Rows.Count > 0 Then
                For j As Integer = 0 To sortedDt.Rows().Count - 1
                    Dgv_IMEI.Rows.Add()
                    With sortedDt.Rows(j)
                        Dgv_IMEI.Rows(j).Cells(0).Value = j + 1
                        Dgv_IMEI.Rows(j).Cells(1).Value = .Item("IDate").ToString
                        Dgv_IMEI.Rows(j).Cells(2).Value = .Item("TranType").ToString
                        Dgv_IMEI.Rows(j).Cells(3).Value = .Item("InImei").ToString
                        Dgv_IMEI.Rows(j).Cells(4).Value = .Item("OutImei").ToString
                        Dgv_IMEI.Rows(j).Cells(5).Value = .Item("StockImei").ToString
                    End With
                Next
                Rpt_Print_Label = "IMEI History"
                Rpt_Print_Dgv = Dgv_IMEI
                Dgv_IMEI.DefaultCellStyle.WrapMode = DataGridViewTriState.True
                Dgv_IMEI.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders

            End If
        Catch ex As Exception

            MsgBox("Error: " & ex.Message)
        End Try
        Me.Cursor = Cursors.Arrow
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        cboDate.SelectedIndex = 0
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        CboDateConv.SelectedIndex = 0
    End Sub

    Public Sub StockHistory()
        Me.Cursor = Cursors.WaitCursor
        Try
            Dim InQty As Double = 0
            Dim OutQty As Double = 0
            Dim bc_ As String = CboSerchHistory.Text
            Dim st_ As String = cboDoTypeHistory.Text
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("Store") = st_
            jsonObject("Barcode") = bc_
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Stock/StockHistory_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            Dim dv As New DataView(dt)
            dv.Sort = "IDate  DESC"   ' Column နာမည်
            Dim sortedDt As DataTable = dv.ToTable()
            With Dgv_history
                .Rows.Clear()
                If sortedDt IsNot Nothing AndAlso sortedDt.Rows.Count > 0 Then
                    For j As Integer = 0 To sortedDt.Rows().Count - 1
                        Dgv_history.Rows.Add()
                        With sortedDt.Rows(j)
                            Dgv_history.Rows(j).Cells(0).Value = j + 1
                            Dgv_history.Rows(j).Cells(1).Value = .Item("IDate").ToString
                            Dgv_history.Rows(j).Cells(2).Value = .Item("TranType").ToString
                            Dgv_history.Rows(j).Cells(3).Value = .Item("InQty")
                            Dgv_history.Rows(j).Cells(4).Value = .Item("OutQty")
                            Dgv_history.Rows(j).Cells(5).Value = .Item("UName").ToString
                            InQty += .Item("InQty")
                            OutQty += .Item("OutQty")
                        End With
                    Next

                    Dgv_history.Rows.Add()
                    Dgv_history.Rows(Dgv_history.Rows.Count - 1).Cells(2).Value = "Total"
                    Dgv_history.Rows(Dgv_history.Rows.Count - 1).Cells(3).Value = InQty
                    Dgv_history.Rows(Dgv_history.Rows.Count - 1).Cells(4).Value = OutQty
                    Dgv_history.Rows(Dgv_history.Rows.Count - 1).Cells(3).Style.Font = Ft11b
                    Dgv_history.Rows(Dgv_history.Rows.Count - 1).Cells(4).Style.Font = Ft11b

                    Dim rQty As Double = 0

                    Dim jsonObj As New JObject()
                    jsonObj("RegKey") = RegKey
                    jsonObj("Store") = st_
                    jsonObj("Barcode") = bc_
                    Dim jsonSend As String = jsonObj.ToString()
                    Dim ai As ApiResult = PostJsonToApi_DT("Stock/StockHistoryGetQty_2", jsonSend)
                    If ai.Success Then
                        rQty = ChangeNumber(ai.val_1)
                    Else
                        MsgBox("Error: " & ai.Message & " (Code: " & ai.ErrorCode & ")")
                        'Exit Sub
                    End If

                    Dgv_history.Rows.Add()
                    Dgv_history.Rows(Dgv_history.Rows.Count - 1).Cells(2).Value = "ဆိုင်လက်ကျန်"
                    Dgv_history.Rows(Dgv_history.Rows.Count - 1).Cells(3).Value = rQty
                    Dgv_history.Rows(Dgv_history.Rows.Count - 1).Cells(4).Value = 0
                    Dgv_history.Rows(Dgv_history.Rows.Count - 1).Cells(3).Style.Font = Ft13b

                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    Rpt_Print_Label = cboType.Text
                    Rpt_Print_Dgv = Dgv_history
                End If
            End With
            'MsgBox(Sq_)
        Catch ex As Exception

            MsgBox("Error: " & ex.Message)
        End Try
        Me.Cursor = Cursors.Arrow
    End Sub

    Public Sub SearchStkAdj()
        Try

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

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("dts") = dts
            jsonObject("dte") = dte
            jsonObject("cboDoType") = cboDoType.Text
            jsonObject("CboBlcSerch") = CboSerch.Text
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Stock/SearchStkAdjHistory_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            With Dgv_RptStkAdj
                .DataSource = Nothing
                'If ds.Tables("E").Rows().Count > 0 Then
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 10
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "ITime"
                    .Columns(3).DataPropertyName = "Barcode"
                    .Columns(4).DataPropertyName = "StockName"
                    .Columns(5).DataPropertyName = "Catg"
                    .Columns(6).DataPropertyName = "Store"
                    .Columns(7).DataPropertyName = "oQty"
                    .Columns(8).DataPropertyName = "eQty"
                    .Columns(9).DataPropertyName = "Unit"

                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(eQty)", "")

                    .DataSource = dt

                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders

                    Rpt_Print_Label = cboType.Text
                    Rpt_Print_Dgv = Dgv_history
                End If
            End With
            'MsgBox(Sq_)
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub


End Class
