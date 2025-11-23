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
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft11
            .ColumnHeadersDefaultCellStyle.Font = Ft11

            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(102, 102, 102)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(102, 102, 102)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(102, 102, 102)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White

            .AlternatingRowsDefaultCellStyle.BackColor = Color.White ' Color.WhiteSmoke

            .GridColor = Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.BackColor = Color.White ' Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.WhiteSmoke ' Color.White ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub

    Public Sub LoadIni()
        Dgv_history = Me.DgvHistory
        Dgv_RptStkAdj = Me.DataGridView2
        'Dgv_Rpt = Me.DataGridView1
        Dgv_Conv = Me.DataGridView3
        Dgv_IMEI = Me.DgvIMEI
        LoadShop()

        AddCombo()
        If is_ImeiUsed = True Then
            cboType.Items.Add("IMEI ရာဇဝင်ကြည့်ရန်")
        End If

        '        အရေအတွက်ညှိခြင်း
        '        ပစ္စည်းရာဇဝင်ကြည့်ရန်
        '        Conversion Record
        'အရောင်းပြန်ဝင်
        '        အဝယ်ပြန်ပို့
        '        အပြောင်းအရွှေ့
        '        အပျက်စာရင်း
        '        ဆိုင်သုံးစာရင်း
    End Sub
    Public Sub AddCombo()
        cboType.Items.Clear()
        cboType.Items.Add("အရေအတွက်ညှိခြင်း")
        cboType.Items.Add("ပစ္စည်းရာဇဝင်ကြည့်ရန်")
        cboType.Items.Add("Conversion Record")
        'cboType.Items.Add("အရောင်းပြန်ဝင်")
        'cboType.Items.Add("အဝယ်ပြန်ပို့")
        'cboType.Items.Add("အပြောင်းအရွှေ့")
        'cboType.Items.Add("အပျက်စာရင်း")
        'cboType.Items.Add("ဆိုင်သုံးစာရင်း")
    End Sub
    'Private Sub Dele_Dmg_Usage()
    '    MenuStrip1.Hide()
    '    Try
    '        Dim str As String = ""
    '        Dim std As Double = ChangeNumber(Dgv_Rpt.CurrentRow.Cells(14).Value.ToString)
    '        Select Case std
    '            Case 1
    '                str = "ဆိုင်သုံးစာရင်း"
    '            Case 2
    '                str = "အပျက်စာရင်း"
    '            Case Else
    '                Exit Sub
    '        End Select
    '        Dim d2 As Integer = MessageBox.Show(str + " ဖျက်မည်?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '        If d2 = 6 Then
    '            Dim Qty As Double = ChangeNumber(Dgv_Rpt.CurrentRow.Cells(7).Value.ToString)
    '            If Qty > 0 Then
    '                Delete_(str)
    '            Else

    '                MsgBox("Invalid Qty!")
    '            End If
    '        End If
    '    Catch ex As Exception

    '    End Try

    'End Sub
    'Public Sub Delete_(ByVal Del_Section As String)
    '    Try
    '        Dim StUpdSqLiteOth As String = ""
    '        Dim ExSq As String = ""
    '        Dim Ex_Sqlite As String = ""
    '        'For i As Integer = 0 To Dgv_Rpt.Rows.Count - 3
    '        With Dgv_Rpt.CurrentRow
    '            Dim DefQty As Double = .Cells(17).Value
    '            Dim K_Bcode As String = .Cells(3).Value
    '            Dim K_Store As String = .Cells(6).Value
    '            Dim K_Date As Date = .Cells(1).Value
    '            Dim K_BPrice As Double = .Cells(15).Value
    '            Dim AID As Integer = .Cells(16).Value
    '            If DefQty <> 0 Then
    '                ExSq = ExSq & "Delete From TblUsgDmg  WHERE AID = N'" & AID & "' and rKey = '" & RegKey & "';"
    '                If K_Bcode <> "" Then
    '                    ExSq = ExSq & "Update TblStock Set Qty = Qty + '" & DefQty & "' Where Barcode = N'" & K_Bcode & "' and  Store = N'" & K_Store & "' and rKey = '" & RegKey & "';"
    '                    Ex_Sqlite = Ex_Sqlite & "Update TblStock Set Qty = Qty + '" & DefQty & "' Where UPPER(Barcode) = UPPER('" & K_Bcode & "') and  UPPER(Store) = UPPER('" & K_Store & "');"
    '                    StUpdSqLiteOth = StUpdSqLiteOth & "Update TblStock Set Qty = Qty + '" & DefQty & "' Where UPPER(Barcode) = UPPER('" & K_Bcode & "') and  UPPER(Store) = UPPER('" & K_Store & "');"
    '                    ExSq = ExSq & "INSERT INTO TblPurchasePrice (SName,Qty,Price,Store,rKey) values (N'"
    '                    ExSq = ExSq & K_Bcode & "','" & DefQty & "','" & K_BPrice & "',N'" & K_Store & "','" & RegKey & "');"
    '                End If
    '            End If
    '        End With
    '        'Next

    '        If ExSq <> "" Then
    '            ExSq = ExSq & "INSERT INTO TblLog (Action,Usr,rKey) values (N'" + Del_Section + " ဖျက်ခြင်း',N'" & LoginUser & "','" & RegKey & "');"
    '            If Intr_Condi = True Then
    '                ExSq = ExSq & SqLiteUpdateStock(StUpdSqLiteOth, "TblStockUpd")
    '            End If
    '            If ExSq <> "" Then
    '                If CreateTBL(ExSq) = True Then
    '                    If Ex_Sqlite <> "" Then CreateTBL_Off(Ex_Sqlite)
    '                    Dgv_Rpt.Rows.Remove(Dgv_Rpt.CurrentRow)
    '                    MsgBox(Del_Section + " ဖျက်ပြီးပါပြီ။")
    '                Else
    '                    MsgBox("Error")
    '                End If
    '            End If
    '        End If
    '    Catch ex As Exception
    '        MsgBox(ex.Message)
    '    End Try
    'End Sub
    'Private Sub MenuStrip1_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip1.MouseLeave
    '    MenuStrip1.Hide()
    'End Sub
    'Private Sub MenuStrip1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip1.Paint
    '    Form_Gradient(Me.MenuStrip1, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    'End Sub
    'Private Sub Dgv_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs)
    '    Try
    '        Dim Qty As Double = ChangeNumber(DataGridView1.CurrentRow.Cells(14).Value.ToString)
    '        If Qty <= 0 Then
    '            'MsgBox("Invalid Delete!")
    '            Exit Sub
    '        End If
    '        If DataGridView1.Rows.Count > 1 Then
    '            Dim hitTestInfo As DataGridView.HitTestInfo
    '            Dim RIndex As Integer = DataGridView1.Rows.GetRowCount(DataGridViewElementStates.Displayed)
    '            Dim IndexRow As Integer
    '            If RIndex > 0 Then
    '                For i As Integer = 0 To RIndex - 1
    '                    IndexRow = DataGridView1.CurrentRow.Index
    '                Next
    '            End If
    '            If (e.Button = Windows.Forms.MouseButtons.Right) Then
    '                hitTestInfo = DataGridView1.HitTest(e.X, e.Y)
    '                If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
    '                    MenuStrip1.Location = New Point(e.X, e.Y + 120)
    '                    MenuStrip1.Show()
    '                End If
    '            End If
    '        End If
    '        '     End If
    '    Catch ex As Exception
    '        MsgBox("Invalid Edit!")
    '    End Try
    'End Sub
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
        txtSDate.Visible = True
        PicrSDate.Visible = True
        txtEDate.Visible = True
        PicrEDate.Visible = True
        cboStore.Visible = False
        cboDoType.Visible = True
        CboSerch.Visible = True

        Select Case cboType.Text
            Case "ပစ္စည်းရာဇဝင်ကြည့်ရန်"
                txtSDate.Visible = False
                PicrSDate.Visible = False
                txtEDate.Visible = False
                PicrEDate.Visible = False
                Load_Store()
                SetBarcode()
                Dgv_IMEI.Visible = False
                Dgv_history.Visible = True
                Dgv_RptStkAdj.Visible = False
                'Dgv_Rpt.Visible = False
                Dgv_Conv.Visible = False
                'cboStore.Visible = False
            'Case "အပြောင်းအရွှေ့"
            '    'cboStore.Visible = False
            '    AddComboTran()
            '    Dgv_IMEI.Visible = False
            '    Dgv_history.Visible = False
            '    Dgv_RptStkAdj.Visible = False
            '    'Dgv_Rpt.Visible = True
            '    Dgv_Conv.Visible = False
            Case "အရေအတွက်ညှိခြင်း"
                'cboStore.Visible = False
                AddComboNormal()
                Dgv_IMEI.Visible = False
                Dgv_history.Visible = False
                Dgv_RptStkAdj.Visible = True
                'Dgv_Rpt.Visible = False
                Dgv_Conv.Visible = False

            Case "Conversion Record"
                cboDoType.Visible = False
                CboSerch.Visible = False
                AddComboNormal()
                Dgv_IMEI.Visible = False
                Dgv_history.Visible = False
                Dgv_RptStkAdj.Visible = False
                'Dgv_Rpt.Visible = False
                Dgv_Conv.Visible = True
                cboStore.Visible = True

            Case "IMEI ရာဇဝင်ကြည့်ရန်"
                txtSDate.Visible = False
                PicrSDate.Visible = False
                txtEDate.Visible = False
                PicrEDate.Visible = False
                Load_Store()
                SetBarcode()
                Dgv_IMEI.Visible = True
                Dgv_history.Visible = False
                Dgv_RptStkAdj.Visible = False
                'Dgv_Rpt.Visible = False
                Dgv_Conv.Visible = False
                'Case Else
                '    'cboStore.Visible = True
                '    AddComboNormal()
                '    Dgv_history.Visible = False
                '    Dgv_RptStkAdj.Visible = False
                '    Dgv_Rpt.Visible = True
                '    Dgv_Conv.Visible = False
        End Select
    End Sub
    Private Sub cboDoType_DropDownClosed(sender As Object, e As EventArgs) Handles cboDoType.TextChanged
        Select Case cboDoType.Text
            Case "Barcode"
                SetBarcode()
            Case "အမည်"
                Dim qy As String = ""
                Dim qyLite As String = ""
                'If cboStore.Text <> "" Then
                qy = " Where Store = N'" & LoginStore & "'"
                qyLite = " Where Store = '" & LoginStore & "'"
                'End If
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
    Public Sub AddComboNormal()
        AllStoreLoad()
        cboDoType.Items.Clear()
        cboDoType.Items.Add("")
        cboDoType.Items.Add("Barcode")
        cboDoType.Items.Add("အမည်")
        cboDoType.Items.Add("အမျိုးအစား")
        cboDoType.Items.Add("ဆိုင် / ဆိုင်ခွဲ")
    End Sub
    'Public Sub AddComboTran()
    '    cboDoType.Items.Clear()
    '    cboDoType.Items.Add("")
    '    cboDoType.Items.Add("Barcode")
    '    cboDoType.Items.Add("အမည်")
    '    cboDoType.Items.Add("အမျိုးအစား")
    '    cboDoType.Items.Add("နေရာ မှ")
    '    cboDoType.Items.Add("နေရာ သို့")
    'End Sub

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

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        'Form2.ShowDialog()
        'Exit Sub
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
            'Else
            '    'ReportSellByDate(GetTbl(), cboDoType.SelectedIndex.ToString)
            '    ReportSellByDate(cboDoType.SelectedIndex.ToString)
        End If
    End Sub
    Public Sub RptConv()
        Try
            'TblConversion (CBarcode,CStore,Barcode,Store,Qty,Unit,SalePrice,PurPrice,rKey)
            'TblConversionCreate (IDate,ITime,CBarcode,CStore,Barcode,Store,Qty,Price,cQty,rKey

            Dim store As String = If(String.IsNullOrWhiteSpace(cboStore.Text), "NULL", cboStore.Text)
            Dim dts As String = txtSDate.Value.ToString("yyyy-MM-dd")
            Dim dte As String = txtEDate.Value.ToString("yyyy-MM-dd")

            'Dim dt As System.Data.DataTable
            'dt = Api_DtTable("http://" & ApiUrl & "/api/Stock/RptConv/" & DbName & "/" & RegKey & "/" & dts & "/" & dte & "/" & store)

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
    End Sub
    'Public Sub RptConv()
    '    Try
    '        'TblConversion (CBarcode,CStore,Barcode,Store,Qty,Unit,SalePrice,PurPrice,rKey)
    '        'TblConversionCreate (IDate,ITime,CBarcode,CStore,Barcode,Store,Qty,Price,cQty,rKey
    '        Dim Sq_Tran As String = ""
    '        If cboStore.Text <> "" Then
    '            Sq_Tran = Sq_Tran & " and Store = N'" & cboStore.Text & "'"
    '        End If
    '        Dim c_ As String = "(Select Top(1) StockName From TblStock as j Where j.rKey = s.rKey and j.Barcode = s.cBarcode and j.Store = s.Store) as cName,"
    '        'Dim q_ As String = "(Select Top(1) Max(cQty) From TblConversionCreate as j Where j.rKey = s.rKey and j.cBarcode = s.cBarcode and j.Store = s.Store) as cName,"
    '        Dim u_ As String = "(Select Top(1) UName From TblStock as j Where j.rKey = s.rKey and j.Barcode = s.Barcode and j.Store = s.Store) as unit,"
    '        Dim n_ As String = "(Select Top(1) StockName From TblStock as j Where j.rKey = s.rKey and j.Barcode = s.Barcode and j.Store = s.Store) as SName"
    '        Dim Sq_ As String = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,IDate,cBarcode,Barcode,Store,ROUND(cQty,5) as cQty,ROUND(Qty,5) as Qty,Price,"

    '        'Row,IDate,cBarcode,Barcode,Store,cQty,Qty,Price,cName,unit,SName
    '        Sq_ = Sq_ & c_ & u_ & n_ & " From TblConversionCreate as s  Where rKey = '" &
    '                RegKey & "'" & Sq_Tran & " and IDate BETWEEN '" & txtSDate.Text & "' and '" & txtEDate.Text & "'"

    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet
    '        da = New SqlDataAdapter(Sq_, conn)
    '        da.Fill(ds, "E")
    '        BuildTreeGrid(ds.Tables("E"))
    '        'With Dgv_Conv
    '        '    .DataSource = Nothing
    '        '    If ds.Tables("E").Rows().Count > 0 Then
    '        '        .AutoGenerateColumns = False
    '        '        .ColumnCount = 9
    '        '        .Columns(0).DataPropertyName = "Row"
    '        '        .Columns(1).DataPropertyName = "IDate"
    '        '        .Columns(2).DataPropertyName = "Barcode"
    '        '        .Columns(3).DataPropertyName = "SName"
    '        '        .Columns(4).DataPropertyName = "Store"
    '        '        .Columns(5).DataPropertyName = "Qty"
    '        '        .Columns(6).DataPropertyName = "unit"
    '        '        .Columns(7).DataPropertyName = "Price"
    '        '        .Columns(8).DataPropertyName = "AID"

    '        '        Dim R As DataRow = ds.Tables("E").NewRow
    '        '        Dim r2 As Double = ds.Tables("E").Compute("SUM(Qty)", "")

    '        '        R("Store") = "Total"
    '        '        R("Qty") = r2
    '        '        ds.Tables("E").Rows.Add(R)
    '        '        .DataSource = ds.Tables("E")
    '        Dgv_Conv.DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '        Dgv_Conv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
    '        '    End If
    '        'End With
    '    Catch ex As Exception
    '        MsgBox("Error: " & ex.Message)
    '    End Try
    'End Sub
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
        'Dim groups = dt.AsEnumerable().
        '    GroupBy(Function(r) New With {
        '        Key .cBarcode = r.Field(Of String)("cBarcode"),
        '        Key .Date = r.Field(Of Date)("IDate")
        '    })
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
    'Public Sub ReportSellByDate(ByVal FindType As String)
    '    Try
    '        Dim dt As System.Data.DataTable
    '        Dim store As String = If(String.IsNullOrWhiteSpace(cboStore.Text), "NULL", cboStore.Text)

    '        Dim dts As String = txtSDate.Text.Replace("/", "^")
    '        Dim dte As String = txtEDate.Text.Replace("/", "^")
    '        dt = Api_DtTable("http://" & ApiUrl & "/api/Stock/ReportSellByDate/" & RegKey & "/" & dts & "/" & dte & "/" & store & "/" & cboType.Text)
    '        With Dgv_Rpt
    '            .DataSource = Nothing
    '            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
    '                .AutoGenerateColumns = False
    '                .ColumnCount = 18
    '                .Columns(0).DataPropertyName = "Row"
    '                .Columns(1).DataPropertyName = "RDate"
    '                .Columns(2).DataPropertyName = "VNo"
    '                .Columns(3).DataPropertyName = "Barcode"
    '                .Columns(4).DataPropertyName = "StockName"
    '                .Columns(5).DataPropertyName = "Catg"
    '                .Columns(6).DataPropertyName = "Store"
    '                .Columns(7).DataPropertyName = "Qt"
    '                .Columns(8).DataPropertyName = "Total"
    '                .Columns(9).DataPropertyName = "TotalF"
    '                .Columns(6).HeaderText = "ဆိုင်"
    '                .Columns(2).Visible = False
    '                .Columns(8).Visible = False
    '                .Columns(9).Visible = False
    '                .Columns(10).Visible = False
    '                .Columns(11).Visible = False
    '                .Columns(12).Visible = False

    '                .Columns(11).HeaderText = "Record Date"
    '                .Columns(12).HeaderText = "Record Qty"
    '                .Columns(10).DataPropertyName = "SC_Name"
    '                .Columns(11).DataPropertyName = "RDateRcd"
    '                .Columns(12).DataPropertyName = "RQtyRcd"
    '                .Columns(13).DataPropertyName = "Rmk"

    '                .Columns(14).DataPropertyName = "U_Std"
    '                .Columns(15).DataPropertyName = "PPrice"
    '                .Columns(16).DataPropertyName = "AID"
    '                .Columns(17).DataPropertyName = "pQty"
    '                .Columns(14).Visible = False
    '                .Columns(15).Visible = False
    '                .Columns(16).Visible = False
    '                .Columns(17).Visible = False

    '                Select Case FindType
    '                    Case "0"
    '                        .Columns(2).Visible = True
    '                        .Columns(8).Visible = True
    '                        .Columns(10).Visible = True
    '                        .Columns(10).HeaderText = "ဖေါက်သည်"
    '                    Case "1"
    '                        .Columns(2).Visible = True
    '                        .Columns(8).Visible = True
    '                        .Columns(9).Visible = True
    '                        .Columns(10).Visible = True
    '                        .Columns(10).HeaderText = "ကုန်သွင်းသူ"
    '                        .Columns(11).Visible = True
    '                        .Columns(12).Visible = True
    '                    Case "2"
    '                        .Columns(1).HeaderText = "ရက်စွဲ"
    '                        .Columns(6).HeaderText = "Unit"
    '                        .Columns(10).HeaderText = "ဆိုင်မှ"
    '                        .Columns(11).HeaderText = "ဆိုင်သို့"
    '                        .Columns(12).HeaderText = "မှတ်ချက်"
    '                        .Columns(8).HeaderText = "Total (ဝယ်ဈေး)"
    '                        .Columns(8).Visible = True
    '                        .Columns(10).Visible = True
    '                        .Columns(11).Visible = True
    '                        .Columns(12).Visible = True
    '                    Case "3", "4"
    '                        .Columns(1).HeaderText = "ရက်စွဲ"
    '                        .Columns(12).HeaderText = "မှတ်ချက်"
    '                        .Columns(8).Visible = True
    '                        .Columns(12).Visible = True
    '                End Select
    '                If FindType = "1" Or FindType = "0" Then
    '                    .Columns(13).Visible = True
    '                Else
    '                    .Columns(13).Visible = False
    '                End If
    '                Dim R As DataRow = dt.NewRow
    '                Dim r2 As Double = dt.Compute("SUM(Total)", "")
    '                If FindType = "1" Then
    '                    Dim r3 As Double = dt.Compute("SUM(TotalF)", "")
    '                    R("TotalF") = r3
    '                End If
    '                R("Store") = "Total"
    '                R("Total") = r2
    '                dt.Rows.Add(R)
    '                .DataSource = dt
    '                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
    '            End If
    '        End With
    '    Catch ex As Exception
    '        MsgBox("Error: " & ex.Message)
    '    End Try
    'End Sub
    'Public Sub ReportSellByDate(ByVal v1 As String, ByVal FindType As String)
    '    Try
    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet
    '        da = New SqlDataAdapter(v1, conn)
    '        da.Fill(ds, "E")
    '        With Dgv_Rpt
    '            .DataSource = Nothing
    '            If ds.Tables("E").Rows().Count > 0 Then
    '                .AutoGenerateColumns = False
    '                .ColumnCount = 18
    '                .Columns(0).DataPropertyName = "Row"
    '                .Columns(1).DataPropertyName = "RDate"
    '                .Columns(2).DataPropertyName = "VNo"
    '                .Columns(3).DataPropertyName = "Barcode"
    '                .Columns(4).DataPropertyName = "StockName"
    '                .Columns(5).DataPropertyName = "Catg"
    '                .Columns(6).DataPropertyName = "Store"
    '                .Columns(7).DataPropertyName = "Qt"
    '                .Columns(8).DataPropertyName = "Total"
    '                .Columns(9).DataPropertyName = "TotalF"
    '                .Columns(6).HeaderText = "ဆိုင်"
    '                .Columns(2).Visible = False
    '                .Columns(8).Visible = False
    '                .Columns(9).Visible = False
    '                .Columns(10).Visible = False
    '                .Columns(11).Visible = False
    '                .Columns(12).Visible = False

    '                .Columns(11).HeaderText = "Record Date"
    '                .Columns(12).HeaderText = "Record Qty"
    '                .Columns(10).DataPropertyName = "SC_Name"
    '                .Columns(11).DataPropertyName = "RDateRcd"
    '                .Columns(12).DataPropertyName = "RQtyRcd"
    '                .Columns(13).DataPropertyName = "Rmk"

    '                .Columns(14).DataPropertyName = "U_Std"
    '                .Columns(15).DataPropertyName = "PPrice"
    '                .Columns(16).DataPropertyName = "AID"
    '                .Columns(17).DataPropertyName = "pQty"
    '                .Columns(14).Visible = False
    '                .Columns(15).Visible = False
    '                .Columns(16).Visible = False
    '                .Columns(17).Visible = False

    '                Select Case FindType
    '                    Case "0"
    '                        .Columns(2).Visible = True
    '                        .Columns(8).Visible = True
    '                        .Columns(10).Visible = True
    '                        .Columns(10).HeaderText = "ဖေါက်သည်"
    '                    Case "1"
    '                        .Columns(2).Visible = True
    '                        .Columns(8).Visible = True
    '                        .Columns(9).Visible = True
    '                        .Columns(10).Visible = True
    '                        .Columns(10).HeaderText = "ကုန်သွင်းသူ"
    '                        .Columns(11).Visible = True
    '                        .Columns(12).Visible = True
    '                    Case "2"
    '                        .Columns(1).HeaderText = "ရက်စွဲ"
    '                        .Columns(6).HeaderText = "Unit"
    '                        .Columns(10).HeaderText = "ဆိုင်မှ"
    '                        .Columns(11).HeaderText = "ဆိုင်သို့"
    '                        .Columns(12).HeaderText = "မှတ်ချက်"
    '                        .Columns(8).HeaderText = "Total (ဝယ်ဈေး)"
    '                        .Columns(8).Visible = True
    '                        .Columns(10).Visible = True
    '                        .Columns(11).Visible = True
    '                        .Columns(12).Visible = True
    '                    Case "3", "4"
    '                        .Columns(1).HeaderText = "ရက်စွဲ"
    '                        .Columns(12).HeaderText = "မှတ်ချက်"
    '                        .Columns(8).Visible = True
    '                        .Columns(12).Visible = True
    '                End Select
    '                If FindType = "1" Or FindType = "0" Then
    '                    .Columns(13).Visible = True
    '                Else
    '                    .Columns(13).Visible = False
    '                End If
    '                Dim R As DataRow = ds.Tables("E").NewRow
    '                Dim r2 As Double = ds.Tables("E").Compute("SUM(Total)", "")
    '                If FindType = "1" Then
    '                    Dim r3 As Double = ds.Tables("E").Compute("SUM(TotalF)", "")
    '                    R("TotalF") = r3
    '                End If
    '                R("Store") = "Total"
    '                R("Total") = r2
    '                ds.Tables("E").Rows.Add(R)
    '                .DataSource = ds.Tables("E")
    '                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
    '            End If
    '        End With
    '    Catch ex As Exception
    '        MsgBox("Error: " & ex.Message)
    '    End Try
    'End Sub
    '    Public Sub IMEI_History()
    '        Try
    '            'Dim InQty As Double = 0
    '            'Dim OutQty As Double = 0
    '            Dim bc_ As String = CboSerch.Text
    '            Dim st_ As String = cboDoType.Text

    '            Dim Qy As String = "DECLARE @Barcode nvarchar(50) = N'" & bc_ & "';
    'DECLARE @Store   nvarchar(50) = N'" & st_ & "'; -- corrected
    'DECLARE @rKey    nvarchar(50) = '" & RegKey & "';
    '/*— Purchases (stock in) —*/
    'SELECT IMEI AS InImei,N'အဝယ်' AS TranType,CONVERT(varchar(10), IDate, 101) AS IDate,'' AS OutImei, '' AS StockImei FROM TblPurchaseIMEI
    'WHERE Barcode = @Barcode   AND Store = @Store  AND rKey = @rKey  AND isReturn = '0' UNION ALL
    '/*— Stock transfer IN —*/
    'SELECT IMEI,N'အပြောင်းအ‌ရွှေ့ အဝင်',CONVERT(varchar(10), IDate, 101),'','' FROM TblStockTranfer
    'WHERE Barcode = @Barcode  AND ToStore = @Store  AND rKey = @rKey AND IMEI <> '' UNION ALL
    '/*— Stock transfer OUT —*/
    'SELECT '',N'အပြောင်းအ‌ရွှေ့ အထွက်',CONVERT(varchar(10), IDate, 101),IMEI,'' FROM TblStockTranfer
    'WHERE Barcode = @Barcode  AND FrmStore = @Store  AND rKey = @rKey AND IMEI <> '' UNION ALL
    '/*— Sales —*/
    'SELECT '',N'အရောင်း',CONVERT(varchar(10), IDate, 101),IMEI,'' FROM TblSale
    'WHERE Barcode = @Barcode  AND Store = @Store  AND rKey = @rKey  AND IMEI <> '' UNION ALL
    '/*— Internal use (U_Std = 1) —*/
    'SELECT '',N'ဆိုင်သုံး',CONVERT(varchar(10), IDate, 101),ExpDate,'' FROM TblUsgDmg
    'WHERE Barcode = @Barcode  AND Store = @Store  AND rKey = @rKey  AND U_Std = '1'  AND ExpDate <> '' UNION ALL
    '/*— Damaged (U_Std = 2) —*/
    'SELECT '',N'အပျက်',CONVERT(varchar(10), IDate, 101),ExpDate,'' FROM TblUsgDmg
    'WHERE Barcode = @Barcode  AND Store = @Store  AND rKey = @rKey  AND U_Std = '2'  AND ExpDate <> '' UNION ALL
    '/*— Customer order drafts —*/
    'SELECT '',N'အော်ဒါ',CONVERT(varchar(10), IDate, 101),ExpDate,'' FROM TblSSaveDraft
    'WHERE BCode = @Barcode  AND Store = @Store  AND rKey = @rKey  AND OdType = '1'  AND ExpDate <> '' UNION ALL
    '/*—လက်ကျန်—*/
    'SELECT '',N'လက်ကျန်','' AS IDate,'',IMEI FROM TblStockIMEI
    'WHERE Barcode = @Barcode  AND Store = @Store  AND rKey = @rKey ;"
    '            Dim da As SqlDataAdapter
    '            Dim ds As New DataSet

    '            da = New SqlDataAdapter(Qy, conn)
    '            da.Fill(ds, "E")

    '            Dgv_IMEI.Rows.Clear()
    '                If ds.Tables("E").Rows().Count > 0 Then
    '                    For j As Integer = 0 To ds.Tables("E").Rows().Count - 1
    '                    Dgv_IMEI.Rows.Add()
    '                    With ds.Tables("E").Rows(j)
    '                        Dgv_IMEI.Rows(j).Cells(0).Value = j + 1
    '                        Dgv_IMEI.Rows(j).Cells(1).Value = .Item("IDate").ToString
    '                        Dgv_IMEI.Rows(j).Cells(2).Value = .Item("TranType").ToString
    '                        Dgv_IMEI.Rows(j).Cells(3).Value = .Item("InImei").ToString
    '                        Dgv_IMEI.Rows(j).Cells(4).Value = .Item("OutImei").ToString
    '                        Dgv_IMEI.Rows(j).Cells(5).Value = .Item("StockImei").ToString
    '                        'InQty += .Item("InQty")
    '                        '    OutQty += .Item("OutQty")
    '                    End With
    '                    Next

    '                'Dgv_IMEI.Rows.Add()
    '                'Dgv_IMEI.Rows(Dgv_IMEI.Rows.Count - 1).Cells(2).Value = "Total"
    '                'Dgv_IMEI.Rows(Dgv_IMEI.Rows.Count - 1).Cells(3).Value = InQty
    '                'Dgv_IMEI.Rows(Dgv_IMEI.Rows.Count - 1).Cells(4).Value = OutQty
    '                'Dgv_IMEI.Rows(Dgv_IMEI.Rows.Count - 1).Cells(3).Style.Font = Ft11b
    '                'Dgv_IMEI.Rows(Dgv_IMEI.Rows.Count - 1).Cells(4).Style.Font = Ft11b
    '                'Dim stQy As String = "Select Qty From TblStock WHERE  (Barcode = N'" &
    '                '                                             bc_ & "') AND (Store = N'" & st_ & "') AND (rKey = '" & RegKey & "')"
    '                '    Dim rQty As Double = GetString_to_Double(stQy)

    '                'Dgv_IMEI.Rows.Add()
    '                'Dgv_IMEI.Rows(Dgv_IMEI.Rows.Count - 1).Cells(2).Value = "ဆိုင်လက်ကျန်"
    '                'Dgv_IMEI.Rows(Dgv_IMEI.Rows.Count - 1).Cells(3).Value = rQty
    '                'Dgv_IMEI.Rows(Dgv_IMEI.Rows.Count - 1).Cells(4).Value = 0
    '                'Dgv_IMEI.Rows(Dgv_IMEI.Rows.Count - 1).Cells(3).Style.Font = Ft13b

    '                Dgv_IMEI.DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '                Dgv_IMEI.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders

    '            End If

    '            'MsgBox(Sq_)
    '        Catch ex As Exception
    '            Me.Cursor = Cursors.Arrow
    '            MsgBox("Error: " & ex.Message)
    '        End Try
    '    End Sub
    Public Sub IMEI_History()
        Try
            Dim bc_ As String = CboSerch.Text
            Dim st_ As String = cboDoType.Text
            'Dim dt As System.Data.DataTable
            'dt = Api_DtTable("http://" & ApiUrl & "/api/Stock/IMEI_History/" & DbName & "/" & RegKey & "/" & st_ & "/" & bc_)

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

            Dgv_IMEI.Rows.Clear()
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                For j As Integer = 0 To dt.Rows().Count - 1
                    Dgv_IMEI.Rows.Add()
                    With dt.Rows(j)
                        Dgv_IMEI.Rows(j).Cells(0).Value = j + 1
                        Dgv_IMEI.Rows(j).Cells(1).Value = .Item("IDate").ToString
                        Dgv_IMEI.Rows(j).Cells(2).Value = .Item("TranType").ToString
                        Dgv_IMEI.Rows(j).Cells(3).Value = .Item("InImei").ToString
                        Dgv_IMEI.Rows(j).Cells(4).Value = .Item("OutImei").ToString
                        Dgv_IMEI.Rows(j).Cells(5).Value = .Item("StockImei").ToString
                        'InQty += .Item("InQty")
                        '    OutQty += .Item("OutQty")
                    End With
                Next
                Rpt_Print_Label = "IMEI History"
                Rpt_Print_Dgv = Dgv_IMEI

                'Dgv_IMEI.Rows.Add()
                'Dgv_IMEI.Rows(Dgv_IMEI.Rows.Count - 1).Cells(2).Value = "Total"
                'Dgv_IMEI.Rows(Dgv_IMEI.Rows.Count - 1).Cells(3).Value = InQty
                'Dgv_IMEI.Rows(Dgv_IMEI.Rows.Count - 1).Cells(4).Value = OutQty
                'Dgv_IMEI.Rows(Dgv_IMEI.Rows.Count - 1).Cells(3).Style.Font = Ft11b
                'Dgv_IMEI.Rows(Dgv_IMEI.Rows.Count - 1).Cells(4).Style.Font = Ft11b
                'Dim stQy As String = "Select Qty From TblStock WHERE  (Barcode = N'" &
                '                                             bc_ & "') AND (Store = N'" & st_ & "') AND (rKey = '" & RegKey & "')"
                '    Dim rQty As Double = GetString_to_Double(stQy)

                'Dgv_IMEI.Rows.Add()
                'Dgv_IMEI.Rows(Dgv_IMEI.Rows.Count - 1).Cells(2).Value = "ဆိုင်လက်ကျန်"
                'Dgv_IMEI.Rows(Dgv_IMEI.Rows.Count - 1).Cells(3).Value = rQty
                'Dgv_IMEI.Rows(Dgv_IMEI.Rows.Count - 1).Cells(4).Value = 0
                'Dgv_IMEI.Rows(Dgv_IMEI.Rows.Count - 1).Cells(3).Style.Font = Ft13b

                Dgv_IMEI.DefaultCellStyle.WrapMode = DataGridViewTriState.True
                Dgv_IMEI.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders

            End If

            'MsgBox(Sq_)
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    Public Sub StockHistory()
        Try
            Dim InQty As Double = 0
            Dim OutQty As Double = 0
            Dim bc_ As String = CboSerch.Text
            Dim st_ As String = cboDoType.Text
            'Dim dt As System.Data.DataTable
            'dt = Api_DtTable("http://" & ApiUrl & "/api/Stock/StockHistory/" & DbName & "/" & RegKey & "/" & st_ & "/" & bc_)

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

            With Dgv_history
                .Rows.Clear()
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    For j As Integer = 0 To dt.Rows().Count - 1
                        Dgv_history.Rows.Add()
                        With dt.Rows(j)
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
                    'Dim stQy As String = "Select Qty From TblStock WHERE  (Barcode = N'" &
                    '                                         bc_ & "') AND (Store = N'" & st_ & "') AND (rKey = '" & RegKey & "')"
                    'Dim rQty As Double = GetString_to_Double(stQy)

                    Dim rQty As Double = 0 'GetDataFromApi("http://" & ApiUrl & "/api/Stock/StockHistoryGetQty/" & DbName & "/" & RegKey & "/" & st_ & "/" & bc_)

                    Dim jsonObj As New JObject()
                    jsonObj("RegKey") = RegKey
                    jsonObj("Store") = st_
                    jsonObj("Barcode") = bc_
                    Dim jsonSend As String = jsonObj.ToString()
                    Dim ai As ApiResult = PostJsonToApi_DT("Stock/StockHistoryGetQty_2", jsonSend)
                    If ai.Success Then
                        rQty = ChangeNumber(api.val_1)
                    Else
                        MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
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
            Me.Cursor = Cursors.Arrow
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    '    Public Sub StockHistory()
    '        Try
    '            Dim InQty As Double = 0
    '            Dim OutQty As Double = 0
    '            Dim bc_ As String = CboSerch.Text
    '            Dim st_ As String = cboDoType.Text
    '            'Dim Ord As String = " UNION ALL SELECT '0' AS InQty,N'အော်ဒါ' AS Expr1,convert(varchar,IDate,101) as IDate,Qty AS OutQty,UName FROM TblSSaveDraft AS tout WHERE  (BCode = N'" &
    '            '    bc_ & "') AND (rKey = '" & RegKey & "') AND (OdType = '1') and (Store = N'" & st_ & "') "
    '            'Dim Qy As String = "SELECT Qty AS InQty, N'အဝယ်' AS ID,convert(varchar,IDate,101) as IDate, '0' AS OutQty,UName FROM TblPurchase AS p" &
    '            '    " WHERE  (Barcode = N'" & bc_ & "') AND (Store = N'" & st_ & "') AND (rKey = '" & RegKey & "') UNION ALL" &
    '            '    " SELECT Qty AS InQty,N'အပြောင်းအ‌ရွှေ့ အဝင်' AS Expr1,convert(varchar,IDate,101) as IDate,'0' AS OutQty,UName" &
    '            '    " FROM TblStockTranfer AS tin WHERE  (Barcode = N'" & bc_ & "') AND (ToStore = N'" & st_ & "') AND (rKey = '" & RegKey & "') UNION ALL" &
    '            '    " SELECT '0' AS InQty, N'အပြောင်းအ‌ရွှေ့ အထွက်' AS Expr1,convert(varchar,IDate,101) as IDate,Qty AS OutQty,UName FROM TblStockTranfer" &
    '            '    " AS tout WHERE  (Barcode = N'" & bc_ & "') AND (rKey = '" & RegKey & "') AND (FrmStore = N'" & st_ & "') UNION ALL" &
    '            '    " SELECT '0' AS InQty,N'အရောင်း' AS Expr1,convert(varchar,IDate,101) as IDate, Qty AS OutQty,UName FROM TblSale AS tout" &
    '            '    " WHERE  (Barcode = N'" & bc_ & "') AND (rKey = '" & RegKey & "') AND (Store = N'" & st_ & "') UNION ALL" &
    '            '    " SELECT   CASE   WHEN dfQty > 0 THEN  dfQty  ELSE '0'  END AS InQty,N'အရေအတွက်ညှိ' AS Expr1," &
    '            '    "convert(varchar,IDate,101) as IDate,CASE WHEN dfQty < 0 THEN ((-1) * dfQty)  ELSE '0'  END AS OutQty," &
    '            '    "Unit as UName FROM TblStkAdj AS tin WHERE  (Barcode = N'" & bc_ & "') AND (Store = N'" & st_ &
    '            '    "') AND (rKey = '" & RegKey & "') UNION ALL" &
    '            '    " SELECT '0' AS InQty,N'ဆိုင်သုံး' AS Expr1,convert(varchar,IDate,101) as IDate,Qty AS OutQty,UName FROM TblUsgDmg" &
    '            '    " AS tout WHERE  (Barcode = N'" & bc_ & "') AND (rKey = '" & RegKey & "') AND (U_Std = '1') and (Store = N'" & st_ & "') UNION ALL" &
    '            '    " SELECT '0' AS InQty,N'အပျက်' AS Expr1,convert(varchar,IDate,101) as IDate, Qty AS OutQty,UName FROM TblUsgDmg AS tout" &
    '            '    " WHERE  (Barcode = N'" & bc_ & "') AND (rKey = '" & RegKey & "') AND (U_Std = '2') and (Store = N'" & st_ & "') " & Ord & " ORDER BY IDate ASC"

    '            Dim Qy As String = "DECLARE @Barcode nvarchar(50) = N'" & bc_ & "';
    'DECLARE @Store   nvarchar(50) = N'" & st_ & "';       -- <-- put your real store name here
    'DECLARE @rKey    nvarchar(50) = '" & RegKey & "';                 -- current rKey
    'DECLARE @zero    decimal(18,5) = 0;                  -- typed constant 0

    '/*— Purchases (stock in) —*/
    'SELECT  Qty                                          AS InQty,
    '        N'အဝယ်'                                     AS TranType,
    '        CONVERT(varchar(10), IDate, 101)             AS IDate,
    '        @zero                                        AS OutQty,
    '        UName
    'FROM    TblPurchase
    'WHERE   Barcode = @Barcode
    '  AND   Store   = @Store
    '  AND   rKey    = @rKey
    'UNION ALL        /*— Stock transfer IN —*/
    'SELECT  Qty,
    '        N'အပြောင်းအ‌ရွှေ့ အဝင်',
    '        CONVERT(varchar(10), IDate, 101),
    '        @zero,
    '        UName
    'FROM    TblStockTranfer
    'WHERE   Barcode = @Barcode
    '  AND   ToStore = @Store
    '  AND   rKey    = @rKey
    'UNION ALL        /*— Stock transfer OUT —*/
    'SELECT  @zero,
    '        N'အပြောင်းအ‌ရွှေ့ အထွက်',
    '        CONVERT(varchar(10), IDate, 101),
    '        Qty,
    '        UName
    'FROM    TblStockTranfer
    'WHERE   Barcode  = @Barcode
    '  AND   FrmStore = @Store
    '  AND   rKey     = @rKey
    'UNION ALL        /*— Sales —*/
    'SELECT  @zero,
    '        N'အရောင်း',
    '        CONVERT(varchar(10), IDate, 101),
    '        Qty,
    '        UName
    'FROM    TblSale
    'WHERE   Barcode = @Barcode
    '  AND   Store   = @Store
    '  AND   rKey    = @rKey

    'UNION ALL        /*— Stock adjustment (positive / negative) —*/
    'SELECT  CASE WHEN dfQty > 0 THEN dfQty ELSE @zero END,
    '        N'အရေအတွက်ညှိ',
    '        CONVERT(varchar(10), IDate, 101),
    '        CASE WHEN dfQty < 0 THEN -dfQty ELSE @zero END,
    '        Unit     -- original column name
    'FROM    TblStkAdj
    'WHERE   Barcode = @Barcode
    '  AND   Store   = @Store
    '  AND   rKey    = @rKey

    'UNION ALL        /*— Internal use (U_Std = 1) —*/
    'SELECT  @zero,
    '        N'ဆိုင်သုံး',
    '        CONVERT(varchar(10), IDate, 101),
    '        Qty,
    '        UName
    'FROM    TblUsgDmg
    'WHERE   Barcode = @Barcode
    '  AND   Store   = @Store
    '  AND   rKey    = @rKey
    '  AND   U_Std   = '1'

    'UNION ALL        /*— Damaged (U_Std = 2) —*/
    'SELECT  @zero,
    '        N'အပျက်',
    '        CONVERT(varchar(10), IDate, 101),
    '        Qty,
    '        UName
    'FROM    TblUsgDmg
    'WHERE   Barcode = @Barcode
    '  AND   Store   = @Store
    '  AND   rKey    = @rKey
    '  AND   U_Std   = '2'

    'UNION ALL        /*— Customer order drafts —*/
    'SELECT  @zero,
    '        N'အော်ဒါ',
    '        CONVERT(varchar(10), IDate, 101),
    '        Qty,
    '        UName
    'FROM    TblSSaveDraft
    'WHERE   BCode  = @Barcode
    '  AND   Store  = @Store
    '  AND   rKey   = @rKey
    '  AND   OdType = '1'
    'ORDER BY IDate, TranType;"
    '            Dim da As SqlDataAdapter
    '            Dim ds As New DataSet

    '            da = New SqlDataAdapter(Qy, conn)
    '            da.Fill(ds, "E")
    '            With Dgv_history
    '                .Rows.Clear()
    '                If ds.Tables("E").Rows().Count > 0 Then
    '                    For j As Integer = 0 To ds.Tables("E").Rows().Count - 1
    '                        Dgv_history.Rows.Add()
    '                        With ds.Tables("E").Rows(j)
    '                            Dgv_history.Rows(j).Cells(0).Value = j + 1
    '                            Dgv_history.Rows(j).Cells(1).Value = .Item("IDate").ToString
    '                            Dgv_history.Rows(j).Cells(2).Value = .Item("TranType").ToString
    '                            Dgv_history.Rows(j).Cells(3).Value = .Item("InQty")
    '                            Dgv_history.Rows(j).Cells(4).Value = .Item("OutQty")
    '                            Dgv_history.Rows(j).Cells(5).Value = .Item("UName").ToString
    '                            InQty += .Item("InQty")
    '                            OutQty += .Item("OutQty")
    '                        End With
    '                    Next

    '                    Dgv_history.Rows.Add()
    '                    Dgv_history.Rows(Dgv_history.Rows.Count - 1).Cells(2).Value = "Total"
    '                    Dgv_history.Rows(Dgv_history.Rows.Count - 1).Cells(3).Value = InQty
    '                    Dgv_history.Rows(Dgv_history.Rows.Count - 1).Cells(4).Value = OutQty
    '                    Dgv_history.Rows(Dgv_history.Rows.Count - 1).Cells(3).Style.Font = Ft11b
    '                    Dgv_history.Rows(Dgv_history.Rows.Count - 1).Cells(4).Style.Font = Ft11b
    '                    Dim stQy As String = "Select Qty From TblStock WHERE  (Barcode = N'" &
    '                                                             bc_ & "') AND (Store = N'" & st_ & "') AND (rKey = '" & RegKey & "')"
    '                    'Dim rQty As Double = GetString_to_Double(stQy)
    '                    Dim rQty As Double = GetDataFromApi("http://" & ApiUrl & "/api/Stock/StockHistoryGetQty/" & RegKey & "/" & st_ & "/" & bc_)
    '                    Dgv_history.Rows.Add()
    '                    Dgv_history.Rows(Dgv_history.Rows.Count - 1).Cells(2).Value = "ဆိုင်လက်ကျန်"
    '                    Dgv_history.Rows(Dgv_history.Rows.Count - 1).Cells(3).Value = rQty
    '                    Dgv_history.Rows(Dgv_history.Rows.Count - 1).Cells(4).Value = 0
    '                    Dgv_history.Rows(Dgv_history.Rows.Count - 1).Cells(3).Style.Font = Ft13b

    '                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders

    '                End If
    '            End With
    '            'MsgBox(Sq_)
    '        Catch ex As Exception
    '            Me.Cursor = Cursors.Arrow
    '            MsgBox("Error: " & ex.Message)
    '        End Try
    '    End Sub
    'Public Sub SearchStkAdj(ByVal v1 As String)
    '    Try '    ' TblStkAdj(IDate,ITime,Barcode,StockName,Catg,Store,Unit,oQty,eQty) 
    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet
    '        Dim Sq_ As String = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,IDate,ITime,Barcode,StockName,Catg,Store,Unit,oQty,eQty from TblStkAdj  " & v1
    '        da = New SqlDataAdapter(Sq_, conn)
    '        da.Fill(ds, "E")
    '        With Dgv_RptStkAdj
    '            .DataSource = Nothing
    '            If ds.Tables("E").Rows().Count > 0 Then
    '                .AutoGenerateColumns = False
    '                .ColumnCount = 10
    '                .Columns(0).DataPropertyName = "Row"
    '                .Columns(1).DataPropertyName = "IDate"
    '                .Columns(2).DataPropertyName = "ITime"
    '                .Columns(3).DataPropertyName = "Barcode"
    '                .Columns(4).DataPropertyName = "StockName"
    '                .Columns(5).DataPropertyName = "Catg"
    '                .Columns(6).DataPropertyName = "Store"
    '                .Columns(7).DataPropertyName = "oQty"
    '                .Columns(8).DataPropertyName = "eQty"
    '                .Columns(9).DataPropertyName = "Unit"

    '                Dim R As DataRow = ds.Tables("E").NewRow
    '                Dim r1 As Double = ds.Tables("E").Compute("SUM(eQty)", "")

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

            Dim dts As String = txtSDate.Value.ToString("yyyy-MM-dd")
            Dim dte As String = txtEDate.Value.ToString("yyyy-MM-dd")

            'Dim dt As System.Data.DataTable
            'dt = Api_DtTable("http://" & ApiUrl & "/api/Stock/SearchStkAdjHistory/" & DbName & "/" & RegKey & "/" & dts & "/" & dte & "/" & cboDoType.Text.Replace("/", "^") & "/" & CboSerch.Text.Replace("/", "^"))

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
    'Private Function GetTbl() As String
    '    Dim Rnt As String = "" '"TblSale"

    '    Dim Sq As String = ""
    '    If cboStore.Text <> "" Then
    '        Sq = Sq & " and Store = N'" & cboStore.Text & "'"
    '    End If

    '    Select Case cboType.Text
    '        Case "အရောင်းပြန်ဝင်"
    '            Dim SupName As String = "(Select Top(1) D1.CName from TblCProfile As D1 where D1.AID = S.CID  and rKey = '" & RegKey & "') As SC_Name,"
    '            Dim Stro As String = "Catg,duPriceName as UName,RQtyRcd,RDateRcd,Barcode,Barcode,0 as U_Std,0 as PPrice,AID,"
    '            Dim Sq_ As String = "Select " & SupName & Stro & "ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,StockName,Store,RDate,VNo,(RQtyRcd) As Qt,(RQty * (Price - Discount)) as Total,Remark  as Rmk"
    '            Sq_ = Sq_ & ",0 as pQty from TblSale As S Where RQty > 0  " & Sq & " and rKey = '" & RegKey & "' and RDate BETWEEN '" & txtSDate.Text & "' and '" & txtEDate.Text & "' Order by AID"
    '            Rnt = Sq_
    '            'Dgv_Rpt.Columns(9).HeaderText = "ကျသင့်ငွေ (" & Std_Currency & ")"
    '        Case "အဝယ်ပြန်ပို့"
    '            Dim SupName As String = "(Select Top(1) D1.SName from TblSProfile As D1 where D1.AID = S.SID and rKey = '" & RegKey & "')  As SC_Name,"
    '            Dim P_Std As String = "(RQty * Price)  As Total,"
    '            Dim P_StdF As String = "(RQty * FPrice)  As TotalF,"
    '            Dim Stro As String = "Catg,UName,RQtyRcd,RDateRcd,Barcode,Barcode,0 as U_Std,0 as PPrice,AID,"

    '            Dim Sq_ As String = "Select " & SupName & Stro & P_Std & P_StdF & "ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,StockName,Store,RDate,VNo,(RQty) As Qt,rRemark as Rmk,0 as pQty"
    '            Sq_ = Sq_ & " from TblPurchase As S Where RQty > 0  " & Sq & " and rKey = '" & RegKey & "' and RDate BETWEEN '" & txtSDate.Text & "' and '" & txtEDate.Text & "' Order By AID"
    '            Rnt = Sq_
    '        Case "အပြောင်းအရွှေ့"
    '            Dim Sq_Tran As String = ""
    '            If cboStore.Text <> "" Then
    '                Sq_Tran = Sq_Tran & " and FrmStore = N'" & cboStore.Text & "'"
    '            End If
    '            Dim Sq_ As String = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,IDate as RDate,'' as  VNo,Barcode,StockName,Catg,(UName) as Store,ROUND(Qty,5) as Qt,"
    '            Sq_ = Sq_ & "FrmStore as SC_Name,ToStore as RDateRcd,(Remark) as RQtyRcd,(Qty * PPrice) as Total,0  as TotalF,Barcode,0 as U_Std,0 as PPrice,AID,0 as pQty From TblStockTranfer  Where rKey = '" &
    '                RegKey & "'" & Sq_Tran & " and IDate BETWEEN '" & txtSDate.Text & "' and '" & txtEDate.Text & "' Order By AID"
    '            Rnt = Sq_
    '        Case "အပျက်စာရင်း"
    '            Dim Sq_ As String = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,IDate as RDate,'' As VNo,Barcode,StockName,Catg,(dQty) as Qt,"
    '            Sq_ = Sq_ & "Store,(Qty * SPrice) As Total,(sUName) as SC_Name,(Remark) as RQtyRcd,0  As TotalF,U_Std,PPrice,AID,pQty From TblUsgDmg Where U_Std = 2 and rKey = '" &
    '                RegKey & "'" & Sq & " and IDate BETWEEN '" & txtSDate.Text & "' and '" & txtEDate.Text & "' Order By AID"
    '            Rnt = Sq_
    '        Case "ဆိုင်သုံးစာရင်း"
    '            Dim Sq_ As String = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,IDate as RDate,'' As VNo,Barcode,StockName,Catg,(dQty) as Qt,"
    '            Sq_ = Sq_ & "Store,(Qty * SPrice) As Total,(sUName) as SC_Name,(Remark) as RQtyRcd,0  As TotalF,U_Std,PPrice,AID,pQty From TblUsgDmg Where U_Std = 1 and rKey = '" &
    '                RegKey & "'" & Sq & " and IDate BETWEEN '" & txtSDate.Text & "' and '" & txtEDate.Text & "' Order By AID"
    '            Rnt = Sq_
    '    End Select
    '    Sr_Type = cboDoType.Text
    '    Return Rnt
    'End Function

End Class
