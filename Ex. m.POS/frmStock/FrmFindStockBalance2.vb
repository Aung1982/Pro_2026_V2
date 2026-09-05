'Imports System.Data.SQLite
'Public Class FrmFindStockBalance2

'    Dim UC_StockBalance As UCStockBalance = New UCStockBalance
'    Private Sub FrmFindSVr_Load(sender As Object, e As EventArgs) Handles Me.Load
'        IniLoadData()
'    End Sub
'    Private Sub IniLoadData()
'        LoadShop(Store_Table)
'        BtnDtBackColor()
'        btnItmAll.BackColor = Color.FromArgb(26, 92, 107)
'        btnItmAll.ForeColor = Color.White

'    End Sub
'    Private Sub BtnDtBackColor()
'        btnItmAll.BackColor = Color.White '  Color.FromArgb(230, 230, 230)
'        btnItmAll.ForeColor = Color.Black

'        btnItmBarcode.BackColor = Color.White '  Color.FromArgb(230, 230, 230)
'        btnItmBarcode.ForeColor = Color.Black

'        btnItmName.BackColor = Color.White '  Color.FromArgb(230, 230, 230)
'        btnItmName.ForeColor = Color.Black

'        btnItmCatg.BackColor = Color.White '  Color.FromArgb(230, 230, 230)
'        btnItmCatg.ForeColor = Color.Black

'        btnItmBrand.BackColor = Color.White '  Color.FromArgb(230, 230, 230)
'        btnItmBrand.ForeColor = Color.Black

'        btnItmSubCatg.BackColor = Color.White '  Color.FromArgb(230, 230, 230)
'        btnItmSubCatg.ForeColor = Color.Black
'    End Sub
'    Private Sub LoadShop(dt As DataTable)

'        pnlShop.Controls.Clear()
'        pnlShop.AutoScroll = True

'        Const ItemWidth As Integer = 110
'        Const ItemHeight As Integer = 44
'        Const MarginX As Integer = 8
'        Const MarginY As Integer = 8
'        Const StartLeft As Integer = 19
'        Const StartTop As Integer = 8
'        Dim Col As Integer = 0
'        Dim Row As Integer = 0
'        Dim i As Integer = 1

'        For Each dr As DataRow In dt.Rows
'            If dr("Store").ToString <> "" Then
'                Dim lbl As New Label
'                With lbl
'                    .Name = "Slt" & i
'                    '    .Text = "All"
'                    'Else
'                    .Text = dr("Store").ToString
'                    .Tag = dr("Store").ToString
'                    .Width = ItemWidth
'                    .Height = ItemHeight
'                    .AutoSize = False
'                    '==========================
'                    .Left = StartLeft + (Col * (ItemWidth + MarginX))
'                    .Top = StartTop + (Row * (ItemHeight + MarginY))
'                    .TextAlign = ContentAlignment.MiddleCenter
'                    .Cursor = Cursors.Hand
'                    If LoginStore = dr("Store").ToString Then
'                        .BackColor = Color.FromArgb(26, 92, 107)
'                        .ForeColor = Color.White
'                    Else
'                        .BackColor = Color.White ' FromArgb(230, 230, 230)
'                        .ForeColor = Color.Black
'                    End If
'                    .BorderStyle = BorderStyle.None
'                    'Pyidaungsu, 11.25pt
'                    .Font = New Font("Pyidaungsu", 11, FontStyle.Regular)
'                End With
'                AddHandler lbl.Click, AddressOf Shop_Click
'                pnlShop.Controls.Add(lbl)
'                i += 1
'                '==========================
'                ' Next Column
'                '==========================
'                Col += 1
'                If Col = 4 Then
'                    Col = 0
'                    Row += 1
'                End If
'            End If
'        Next

'    End Sub

'    Private Sub Shop_Click(sender As Object, e As EventArgs)
'        'အားလုံးကို Normal ပြန်လုပ်
'        For Each ctl As Control In pnlShop.Controls
'            If TypeOf ctl Is Label Then
'                ctl.BackColor = Color.White '  Color.FromArgb(230, 230, 230)
'                ctl.ForeColor = Color.Black
'            End If
'        Next
'        'Click လုပ်ထားတာကို Selected
'        Dim lbl As Label = CType(sender, Label)
'        lbl.BackColor = Color.FromArgb(26, 92, 107)
'        lbl.ForeColor = Color.White
'    End Sub
'    Private Function getStore() As String
'        Dim ShopName As String = ""
'        For Each ctl As Control In pnlShop.Controls
'            If TypeOf ctl Is Label Then
'                If ctl.BackColor = Color.FromArgb(26, 92, 107) Then
'                    ShopName = ctl.Text
'                    Exit For
'                End If
'            End If
'        Next
'        If ShopName = "" Then ShopName = "All"
'        Return ShopName
'    End Function
'    Private Function getItem() As String
'        Dim ItmName As String = ""
'        For Each ctl As Control In pnlItem.Controls
'            If TypeOf ctl Is Label Then
'                If ctl.BackColor = Color.FromArgb(26, 92, 107) Then
'                    ItmName = ctl.Text
'                    Exit For
'                End If
'            End If
'        Next
'        Return ItmName
'    End Function
'    Private Function getDateString() As String
'        Dim dtName As String = ""
'        For Each ctl As Control In pnlDate.Controls
'            If TypeOf ctl Is Label Then
'                If ctl.BackColor = Color.FromArgb(26, 92, 107) Then
'                    dtName = ctl.Text
'                    Exit For
'                End If
'            End If
'        Next
'        If dtName = "" Then dtName = "Today"
'        Return dtName
'    End Function

'    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles Button4.Click
'        Dim Sdt As String = ""
'        Dim Edt As String = ""
'        Select Case getDateString()
'            Case "Today"
'                Sdt = Today.ToString("yyyy-MM-dd")
'                Edt = Today.ToString("yyyy-MM-dd")
'            Case "This Week"
'                Dim today As Date = Date.Today
'                Dim dow As Integer = CInt(today.DayOfWeek)
'                Dim offset As Integer = If(dow = 0, -6, (1 - dow))
'                Dim startOfWeek As Date = today.AddDays(offset)
'                Dim endOfWeek As Date = startOfWeek.AddDays(6)
'                Dim firstDayOfMonth As Date = New Date(today.Year, today.Month, 1)
'                Dim lastDayOfMonth As Date = firstDayOfMonth.AddMonths(1).AddDays(-1)
'                If startOfWeek < firstDayOfMonth Then
'                    startOfWeek = firstDayOfMonth
'                End If
'                If endOfWeek > lastDayOfMonth Then
'                    endOfWeek = lastDayOfMonth
'                End If
'                Sdt = startOfWeek.ToString("yyyy-MM-dd")
'                Edt = endOfWeek.ToString("yyyy-MM-dd")
'            Case "This Month"
'                Dim mth As Date = New Date(Today.Year, Today.Month, 1)
'                Sdt = mth.ToString("yyyy-MM-dd")
'                Edt = mth.AddMonths(1).AddDays(-1).ToString("yyyy-MM-dd")
'            Case "Custom"
'                Sdt = txtSDate.Value.ToString("yyyy-MM-dd")
'                Edt = txtEDate.Value.ToString("yyyy-MM-dd")
'        End Select

'        Dim strBlcStore As String = getStore()
'        Dim strBlcType As String = getItem()
'        'Dim gCatg As String = getCatg()
'        Dim strBlcSerch As String = txtData.Text
'        'If strBlcType = "" Then strBlcSerch = gCatg
'        Dim info As String = strBlcStore & " " & strBlcType & " " & Sdt & " to " & Edt
'        UC_StockBalance.FindStockBalance(Sdt, Edt, strBlcType, strBlcSerch, strBlcStore, info)
'        Me.Close()
'    End Sub
'    Private Function Conv_SP(ByVal b As String) As String
'        Select Case b
'            Case "Barcode"
'                Return "BARCODE"
'            Case "အမည်"
'                Return "NAME"
'            Case "အမျိုးအစား"
'                Return "CATEGORY"
'            Case "အမျိုးအစားခွဲ"
'                Return "SUBCATEGORY"
'            Case "Brand"
'                Return "BRAND"
'            Case "All"
'                Return "ALL"
'            Case Else
'                Return b
'        End Select
'    End Function
'    Private Sub btnItmAll_Click(sender As Object, e As EventArgs) Handles btnItmAll.Click, btnItmBarcode.Click, btnItmName.Click, btnItmCatg.Click, btnItmBrand.Click, btnItmSubCatg.Click
'        BtnDtBackColor()
'        Dim lbl As Label = CType(sender, Label)
'        lbl.BackColor = Color.FromArgb(26, 92, 107)
'        lbl.ForeColor = Color.White
'        Dim sto As String = getStore()
'        Dim qyLite As String = " Where Store = '" & sto & "'"
'        If sto = "All" Or sto = "" Then
'            qyLite = ""
'        End If
'        Select Case lbl.Text
'            Case "Barcode"
'                Dim ds As New DataSet
'                ds = New DataSet()
'                Dim da As SQLiteDataAdapter
'                da = New SQLiteDataAdapter("Select Barcode From TblStock " & qyLite & " Group By Barcode", con_off)
'                da.Fill(ds, "A")
'                Dim R As DataRow = ds.Tables("A").NewRow
'                R("Barcode") = ""
'                ds.Tables("A").Rows.InsertAt(R, 0)
'                txtData.DataSource = ds.Tables("A")
'                txtData.DisplayMember = "Barcode"

'            Case "အမည်"
'                qyLite = " Where Store = '" & sto & "'"
'                Dim ds As New DataSet
'                ds = New DataSet()
'                Dim da As SQLiteDataAdapter
'                da = New SQLiteDataAdapter("Select StockName From TblStock  " & qyLite & " Group By StockName", con_off)
'                da.Fill(ds, "A")
'                Dim R As DataRow = ds.Tables("A").NewRow
'                R("StockName") = ""
'                ds.Tables("A").Rows.InsertAt(R, 0)
'                txtData.DataSource = ds.Tables("A")
'                txtData.DisplayMember = "StockName"

'            Case "အမျိုးအစား"
'                LoadCatg("Select Catg as Itm From TblCatg  Where Catg <>''")

'            Case "အမျိုးအစားခွဲ"
'                LoadCatg("Select SubCatg as Itm From TblStock  " & qyLite & " Group By SubCatg")

'            Case "Brand"
'                LoadCatg("Select BrdnName as Itm From TblStock  " & qyLite & " and BrdnName <> ''  Group By BrdnName")
'        End Select
'    End Sub
'    Private Sub LoadCatg(ByVal str As String)
'        txtData.DataSource = Nothing
'        Dim ds As New DataSet
'        ds = New DataSet()
'        Dim da As SQLiteDataAdapter
'        da = New SQLiteDataAdapter(str, con_off)
'        da.Fill(ds, "A")
'        Dim dt As DataTable = ds.Tables("A")
'        txtData.DataSource = ds.Tables("A")
'        txtData.DisplayMember = "Itm"
'    End Sub

'    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click
'        IniLoadData()
'    End Sub

'End Class

Imports System.Data.SQLite
Public Class FrmFindStockBalance2

    'Use the active UCStockBalance already shown by the POS.
    'Do not create a hidden UC instance; that can detach search results from the visible screen.
    Private ReadOnly Property StockBalanceHost As UCStockBalance
        Get
            If UCStockBalance.Current Is Nothing Then
                Throw New InvalidOperationException("UCStockBalance active instance မရှိပါ။")
            End If
            Return UCStockBalance.Current
        End Get
    End Property
    Private Sub FrmFindSVr_Load(sender As Object, e As EventArgs) Handles Me.Load
        IniLoadData()
    End Sub
    Private Sub IniLoadData()
        LoadShop(Store_Table)
        BtnDtBackColor()
        btnItmAll.BackColor = Color.FromArgb(26, 92, 107)
        btnItmAll.ForeColor = Color.White

        BtnDateBackColor()
        txtSDate.Enabled = False
        txtEDate.Enabled = False
    End Sub
    Private Sub BtnDtBackColor()
        btnItmAll.BackColor = Color.White '  Color.FromArgb(230, 230, 230)
        btnItmAll.ForeColor = Color.Black

        btnItmBarcode.BackColor = Color.White '  Color.FromArgb(230, 230, 230)
        btnItmBarcode.ForeColor = Color.Black

        btnItmName.BackColor = Color.White '  Color.FromArgb(230, 230, 230)
        btnItmName.ForeColor = Color.Black

        btnItmCatg.BackColor = Color.White '  Color.FromArgb(230, 230, 230)
        btnItmCatg.ForeColor = Color.Black

        btnItmBrand.BackColor = Color.White '  Color.FromArgb(230, 230, 230)
        btnItmBrand.ForeColor = Color.Black

        btnItmSubCatg.BackColor = Color.White '  Color.FromArgb(230, 230, 230)
        btnItmSubCatg.ForeColor = Color.Black
    End Sub
    Private Sub LoadShop(dt As DataTable)

        pnlShop.Controls.Clear()
        pnlShop.AutoScroll = True

        Const ItemWidth As Integer = 110
        Const ItemHeight As Integer = 44
        Const MarginX As Integer = 8
        Const MarginY As Integer = 8
        Const StartLeft As Integer = 19
        Const StartTop As Integer = 8
        Dim Col As Integer = 0
        Dim Row As Integer = 0
        Dim i As Integer = 1

        For Each dr As DataRow In dt.Rows
            If dr("Store").ToString <> "" Then
                Dim lbl As New Label
                With lbl
                    .Name = "Slt" & i
                    '    .Text = "All"
                    'Else
                    .Text = dr("Store").ToString
                    .Tag = dr("Store").ToString
                    .Width = ItemWidth
                    .Height = ItemHeight
                    .AutoSize = False
                    '==========================
                    .Left = StartLeft + (Col * (ItemWidth + MarginX))
                    .Top = StartTop + (Row * (ItemHeight + MarginY))
                    .TextAlign = ContentAlignment.MiddleCenter
                    .Cursor = Cursors.Hand
                    If LoginStore = dr("Store").ToString Then
                        .BackColor = Color.FromArgb(26, 92, 107)
                        .ForeColor = Color.White
                    Else
                        .BackColor = Color.White ' FromArgb(230, 230, 230)
                        .ForeColor = Color.Black
                    End If
                    .BorderStyle = BorderStyle.None
                    'Pyidaungsu, 11.25pt
                    .Font = New Font("Pyidaungsu", 11, FontStyle.Regular)
                End With
                AddHandler lbl.Click, AddressOf Shop_Click
                pnlShop.Controls.Add(lbl)
                i += 1
                '==========================
                ' Next Column
                '==========================
                Col += 1
                If Col = 4 Then
                    Col = 0
                    Row += 1
                End If
            End If
        Next

    End Sub

    Private Sub Shop_Click(sender As Object, e As EventArgs)
        'အားလုံးကို Normal ပြန်လုပ်
        For Each ctl As Control In pnlShop.Controls
            If TypeOf ctl Is Label Then
                ctl.BackColor = Color.White '  Color.FromArgb(230, 230, 230)
                ctl.ForeColor = Color.Black
            End If
        Next
        'Click လုပ်ထားတာကို Selected
        Dim lbl As Label = CType(sender, Label)
        lbl.BackColor = Color.FromArgb(26, 92, 107)
        lbl.ForeColor = Color.White
    End Sub
    Private Function getStore() As String
        Dim ShopName As String = ""
        For Each ctl As Control In pnlShop.Controls
            If TypeOf ctl Is Label Then
                If ctl.BackColor = Color.FromArgb(26, 92, 107) Then
                    ShopName = ctl.Text
                    Exit For
                End If
            End If
        Next
        If ShopName = "" Then ShopName = "All"
        Return ShopName
    End Function
    Private Function getItem() As String
        Dim ItmName As String = ""
        For Each ctl As Control In pnlItem.Controls
            If TypeOf ctl Is Label Then
                If ctl.BackColor = Color.FromArgb(26, 92, 107) Then
                    ItmName = ctl.Text
                    Exit For
                End If
            End If
        Next
        Return ItmName
    End Function
    Private Function getDateString() As String
        Dim dtName As String = ""
        For Each ctl As Control In pnlDate.Controls
            If TypeOf ctl Is Label Then
                If ctl.BackColor = Color.FromArgb(26, 92, 107) Then
                    dtName = ctl.Text
                    Exit For
                End If
            End If
        Next
        If dtName = "" Then dtName = "Today"
        Return dtName
    End Function

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim Sdt As String = ""
        Dim Edt As String = ""
        Select Case getDateString()
            Case "Today"
                Sdt = Today.ToString("yyyy-MM-dd")
                Edt = Today.ToString("yyyy-MM-dd")
            Case "This Week"
                Dim today As Date = Date.Today
                Dim dow As Integer = CInt(today.DayOfWeek)
                Dim offset As Integer = If(dow = 0, -6, (1 - dow))
                Dim startOfWeek As Date = today.AddDays(offset)
                Dim endOfWeek As Date = startOfWeek.AddDays(6)
                Dim firstDayOfMonth As Date = New Date(today.Year, today.Month, 1)
                Dim lastDayOfMonth As Date = firstDayOfMonth.AddMonths(1).AddDays(-1)
                If startOfWeek < firstDayOfMonth Then
                    startOfWeek = firstDayOfMonth
                End If
                If endOfWeek > lastDayOfMonth Then
                    endOfWeek = lastDayOfMonth
                End If
                Sdt = startOfWeek.ToString("yyyy-MM-dd")
                Edt = endOfWeek.ToString("yyyy-MM-dd")
            Case "This Month"
                Dim mth As Date = New Date(Today.Year, Today.Month, 1)
                Sdt = mth.ToString("yyyy-MM-dd")
                Edt = mth.AddMonths(1).AddDays(-1).ToString("yyyy-MM-dd")
            Case "Custom"
                Sdt = txtSDate.Value.ToString("yyyy-MM-dd")
                Edt = txtEDate.Value.ToString("yyyy-MM-dd")
        End Select

        Dim strBlcStore As String = getStore()
        Dim strBlcType As String = getItem()
        'Dim gCatg As String = getCatg()
        Dim strBlcSerch As String = txtData.Text
        'If strBlcType = "" Then strBlcSerch = gCatg
        Dim info As String = strBlcStore & " " & strBlcType & " " & Sdt & " to " & Edt
        StockBalanceHost.FindStockBalance(Sdt, Edt, strBlcType, strBlcSerch, strBlcStore, info)
        Me.Close()
    End Sub
    Private Function Conv_SP(ByVal b As String) As String
        Select Case b
            Case "Barcode"
                Return "BARCODE"
            Case "အမည်"
                Return "NAME"
            Case "အမျိုးအစား"
                Return "CATEGORY"
            Case "အမျိုးအစားခွဲ"
                Return "SUBCATEGORY"
            Case "Brand"
                Return "BRAND"
            Case "All"
                Return "ALL"
            Case Else
                Return b
        End Select
    End Function
    Private Sub btnItmAll_Click(sender As Object, e As EventArgs) Handles btnItmAll.Click, btnItmBarcode.Click, btnItmName.Click, btnItmCatg.Click, btnItmBrand.Click, btnItmSubCatg.Click
        BtnDtBackColor()
        Dim lbl As Label = CType(sender, Label)
        lbl.BackColor = Color.FromArgb(26, 92, 107)
        lbl.ForeColor = Color.White
        Dim sto As String = getStore()
        Dim safeStore As String = sto.Replace("'", "''")
        Dim qyLite As String = ""
        If sto <> "All" AndAlso sto <> "" Then
            qyLite = " Where Store = '" & safeStore & "'"
        End If
        Select Case lbl.Text
            Case "Barcode"
                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select Barcode From TblStock " & qyLite & " Group By Barcode", con_off)
                da.Fill(ds, "A")
                Dim R As DataRow = ds.Tables("A").NewRow
                R("Barcode") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                txtData.DataSource = ds.Tables("A")
                txtData.DisplayMember = "Barcode"

            Case "အမည်"
                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select StockName From TblStock  " & qyLite & " Group By StockName", con_off)
                da.Fill(ds, "A")
                Dim R As DataRow = ds.Tables("A").NewRow
                R("StockName") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                txtData.DataSource = ds.Tables("A")
                txtData.DisplayMember = "StockName"

            Case "အမျိုးအစား"
                LoadCatg("Select Catg as Itm From TblCatg  Where Catg <>''")

            Case "အမျိုးအစားခွဲ"
                LoadCatg("Select SubCatg as Itm From TblStock  " & qyLite & " Group By SubCatg")

            Case "Brand"
                Dim brandWhere As String = If(qyLite = "", " Where BrdnName <> ''", qyLite & " AND BrdnName <> ''")
                LoadCatg("Select BrdnName as Itm From TblStock " & brandWhere & " Group By BrdnName")

            Case "All"
                txtData.DataSource = Nothing
                txtData.Text = ""
        End Select
    End Sub
    Private Sub LoadCatg(ByVal str As String)
        txtData.DataSource = Nothing
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter(str, con_off)
        da.Fill(ds, "A")
        Dim dt As DataTable = ds.Tables("A")
        txtData.DataSource = ds.Tables("A")
        txtData.DisplayMember = "Itm"
    End Sub

    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click
        IniLoadData()
    End Sub

    Private Sub btnDtToday_Click(sender As Object, e As EventArgs) Handles btnDtToday.Click, btnDtWeek.Click, btnDtMonth.Click, btnDtCustom.Click
        BtnDateBackColor()
        Dim lbl As Label = CType(sender, Label)
        lbl.BackColor = Color.FromArgb(26, 92, 107)
        lbl.ForeColor = Color.White

        If lbl.Text = "Custom" Then
            txtSDate.Enabled = True
            txtEDate.Enabled = True
        Else
            txtSDate.Enabled = False
            txtEDate.Enabled = False
        End If
    End Sub
    Private Sub BtnDateBackColor()
        btnDtToday.BackColor = Color.White ' FromArgb(230, 230, 230)
        btnDtToday.ForeColor = Color.Black

        btnDtWeek.BackColor = Color.White 'FromArgb(230, 230, 230)
        btnDtWeek.ForeColor = Color.Black

        btnDtMonth.BackColor = Color.White 'FromArgb(230, 230, 230)
        btnDtMonth.ForeColor = Color.Black

        btnDtCustom.BackColor = Color.White 'FromArgb(230, 230, 230)
        btnDtCustom.ForeColor = Color.Black

    End Sub
End Class

