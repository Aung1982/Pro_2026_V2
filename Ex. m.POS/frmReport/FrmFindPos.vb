Imports System.Data.SQLite
Imports System.IO
Imports System.Runtime.InteropServices.ComTypes

Public Class FrmFindPos
    Public SearchType As String
    Private ReadOnly _ucPosRpt As UCPosRpt

    Public Sub New(parentUC As UCPosRpt)
        InitializeComponent()
        _ucPosRpt = parentUC
    End Sub

    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click
        IniLoadData()
    End Sub
    Private Sub FrmFindSVr_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        IniLoadData()
    End Sub
    Public Sub AddComboSale()
        cboSaleType.Items.Clear()
        cboSaleType.Items.Add("All")
        'cboSaleType.Items.Add("All Item by date")
        cboSaleType.Items.Add("Barcode")
        cboSaleType.Items.Add("ကုန်ပစ္စည်းအမည်")
        cboSaleType.Items.Add("အမျိုးအစား")
        cboSaleType.Items.Add("အမျိုးအစားခွဲ")
        cboSaleType.Items.Add("Brand")
        cboSaleType.Items.Add("ဝန်ဆောင်ခများ")
        cboSaleType.Items.Add("ဘောင်ချာများ")
        cboSaleType.Items.Add("Cash Account အလိုက်")
        cboSaleType.Items.Add("Customer အမည်ဖြင့်")
        cboSaleType.Items.Add("Customer Level")
        cboSaleType.Items.Add("ဝန်ထမ်းတစ်ဦးချင်း")
        cboSaleType.Items.Add("ဝန်ထမ်းရောင်းအားနှိုင်းယှဉ်ချက်")
        cboSaleType.Items.Add("လက်ငင်းရောင်း")
        cboSaleType.Items.Add("အကြွေးရောင်း")
        cboSaleType.Items.Add("လက်လီရောင်း")
        cboSaleType.Items.Add("လက်ကားများ")
        cboSaleType.Items.Add("FOC")
        cboSaleType.Items.Add("Discount များ")
        cboSaleType.Items.Add("Taxes များ")
        cboSaleType.Items.Add("အရောင်းငွေပြန်အမ်း")
        cboSaleType.Items.Add("မြို့နယ်အလိုက်")
        cboSaleType.Items.Add("တိုင်း/ပြည်နယ်အလိုက်")
        cboSaleType.Items.Add("ရောင်းအကောင်းဆုံးကုန်ပစ္စည်း")
        cboSaleType.Items.Add("အရောင်းထိုင်းကုန်ပစ္စည်း")
        cboSaleType.Items.Add("အမြတ်အများဆုံးကုန်ပစ္စည်း")
        If is_Delivery Then cboSaleType.Items.Add("Delivery")
    End Sub

    Private Sub IniLoadData()
        LoadShop(Store_Table_with_All)
        BtnDtBackColor()
        btnDtToday.BackColor = Color.FromArgb(26, 92, 107)
        btnDtToday.ForeColor = Color.White
        cboSaleType.SelectedIndex = 0

        txtSDate.Enabled = False
        txtEDate.Enabled = False

        BtnRadtBackColor()
        RadByItem.BackColor = Color.FromArgb(26, 92, 107)
        RadByItem.ForeColor = Color.White

        Select Case SearchType
            Case "Sale"
                AddComboSale()
                RadByTotal.Visible = True
                RadByItem.Visible = True
                Label4.Visible = True
            Case "Purchase"
                RadByTotal.Visible = True
                RadByItem.Visible = True
                Label4.Visible = True
                AddComboPurchase()
            Case "Stock"
                RadByTotal.Visible = False
                RadByItem.Visible = False
                Label4.Visible = False
                AddComboStock()
        End Select

    End Sub
    Public Sub AddComboStock()
        cboSaleType.Items.Clear()
        cboSaleType.Items.Add("All")
        cboSaleType.Items.Add("Barcode")
        cboSaleType.Items.Add("ကုန်ပစ္စည်းအမည်")
        cboSaleType.Items.Add("အမျိုးအစား")
        cboSaleType.Items.Add("အမျိုးအစားခွဲ")
        cboSaleType.Items.Add("Brand")
        cboSaleType.Items.Add("လက်ကျန်မလို")
        cboSaleType.Items.Add("Discount %")
        If is_ExpiredUsed Then cboSaleType.Items.Add("Expired")
        cboSaleType.Items.Add("လက်ကျန်အများဆုံး")
        cboSaleType.Items.Add("လက်ကျန်အနည်းဆုံး")
        cboSaleType.Items.Add("လက်ကျန်မရှိ")
        cboSaleType.Items.Add("သတ်မှတ်လက်ကျန်အောက်")
        cboSaleType.Items.Add("အပြောင်းအရွှေ့စာရင်း")
        cboSaleType.Items.Add("ပျက်စီးစာရင်း")
        cboSaleType.Items.Add("ဆိုင်သုံးစာရင်း")
        cboSaleType.Items.Add("အရေအတွက်ညှိမှတ်တမ်း")
        cboSaleType.Items.Add("ကုန်လက်ကျန်တန်ဘိုး")
        If is_ImeiUsed Then cboSaleType.Items.Add("IMEI အဝင်အထွက်မှတ်တမ်း")
        If is_Consigment Then cboSaleType.Items.Add("Consignment ကုန်ပစ္စည်း")
        'cboSaleType.Items.Add("ကုန်လက်ကျန်တန်ဘိုး")
    End Sub
    Public Sub AddComboPurchase()
        cboSaleType.Items.Clear()
        cboSaleType.Items.Add("All")
        cboSaleType.Items.Add("Barcode")
        cboSaleType.Items.Add("ကုန်ပစ္စည်းအမည်")
        cboSaleType.Items.Add("အမျိုးအစား")
        cboSaleType.Items.Add("အမျိုးအစားခွဲ")
        cboSaleType.Items.Add("Brand")
        cboSaleType.Items.Add("ဘောင်ချာများ")
        cboSaleType.Items.Add("Cash Account အလိုက်")
        cboSaleType.Items.Add("Supplier တစ်ဦးချင်း")
        cboSaleType.Items.Add("လက်ငင်းအဝယ်")
        cboSaleType.Items.Add("အကြွေးအဝယ်")
        cboSaleType.Items.Add("FOC")
        cboSaleType.Items.Add("Discount များ")
        cboSaleType.Items.Add("အဝယ်ပြန်ပို့")
        If is_Consigment Then cboSaleType.Items.Add("Consign ကုန်ပစ္စည်း")
        cboSaleType.Items.Add("Gift Set Record")
        cboSaleType.Items.Add("စာရင်းဖွင့်ကုန်ပစ္စည်း")
        cboSaleType.Items.Add("ဝယ်ဈေး")
    End Sub
    Private Sub BtnRadtBackColor()
        RadByItem.BackColor = Color.White ' FromArgb(230, 230, 230)
        RadByItem.ForeColor = Color.Black

        RadByTotal.BackColor = Color.White 'FromArgb(230, 230, 230)
        RadByTotal.ForeColor = Color.Black
    End Sub

    Private Sub RadByItem_Click(sender As Object, e As EventArgs) Handles RadByTotal.Click, RadByItem.Click
        BtnRadtBackColor()
        Dim lbl As Label = CType(sender, Label)
        lbl.BackColor = Color.FromArgb(26, 92, 107)
        lbl.ForeColor = Color.White
    End Sub

    Private Sub BtnDtBackColor()
        btnDtToday.BackColor = Color.White ' FromArgb(230, 230, 230)
        btnDtToday.ForeColor = Color.Black

        btnDtWeek.BackColor = Color.White 'FromArgb(230, 230, 230)
        btnDtWeek.ForeColor = Color.Black

        btnDtMonth.BackColor = Color.White 'FromArgb(230, 230, 230)
        btnDtMonth.ForeColor = Color.Black

        btnDtCustom.BackColor = Color.White 'FromArgb(230, 230, 230)
        btnDtCustom.ForeColor = Color.Black
    End Sub
    Private Sub btnDtToday_Click(sender As Object, e As EventArgs) Handles btnDtWeek.Click, btnDtToday.Click, btnDtMonth.Click, btnDtCustom.Click
        BtnDtBackColor()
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
            Dim lbl As New Label
            With lbl
                .Name = "Slt" & i
                If dr("Store").ToString = "" Then
                    .Text = "All"
                Else
                    .Text = dr("Store").ToString
                End If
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
        Next

    End Sub
    Private Sub Shop_Click(sender As Object, e As EventArgs)
        'အားလုံးကို Normal ပြန်လုပ်
        For Each ctl As Control In pnlShop.Controls
            If TypeOf ctl Is Label Then
                ctl.BackColor = Color.White 'FromArgb(230, 230, 230)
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
    Private Sub cboSaleType_DropDownClosed(sender As Object, e As EventArgs) Handles cboSaleType.DropDownClosed
        'If lblStock.BackColor = Color.FromArgb(125, 125, 125) Then
        '    cboSaleDate.SelectedIndex = 0
        '    cboSaleDate.Enabled = False
        'End If
        Dim ShopName As String = getStore()
        Dim qyLite As String = ""
        If ShopName <> "All" Then
            qyLite = " Where Store = '" & ShopName & "'"
        End If
        _ucPosRpt.SaleTypeDropdown_Change(cboSaleType.Text)
        cboSaleSearch.DataSource = Nothing
        Select Case cboSaleType.Text
            Case "Barcode", "IMEI အဝင်အထွက်မှတ်တမ်း"
                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select Barcode From TblStock " & qyLite & " Group By Barcode", con_off)
                da.Fill(ds, "A")
                Dim R As DataRow = ds.Tables("A").NewRow
                R("Barcode") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                cboSaleSearch.DataSource = ds.Tables("A")
                cboSaleSearch.DisplayMember = "Barcode"

            Case "ကုန်ပစ္စည်းအမည်", "ပျက်စီးစာရင်း", "ဆိုင်သုံးစာရင်း", "အရေအတွက်ညှိမှတ်တမ်း", "ကုန်လက်ကျန်တန်ဘိုး", "ဝယ်ဈေး"
                If cboSaleType.Text = "ပျက်စီးစာရင်း" Or cboSaleType.Text = "ဆိုင်သုံးစာရင်း" Or cboSaleType.Text = "အရေအတွက်ညှိမှတ်တမ်း" Then
                    'cboSaleDate.Enabled = True
                End If

                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select StockName From TblStock " & qyLite & " Group By StockName", con_off)
                da.Fill(ds, "A")
                Dim R As DataRow = ds.Tables("A").NewRow
                R("StockName") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                cboSaleSearch.DataSource = ds.Tables("A")
                cboSaleSearch.DisplayMember = "StockName"

            Case "အမျိုးအစား"
                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select Catg From TblCatg Group By Catg", con_off)
                da.Fill(ds, "A")
                Dim R As DataRow = ds.Tables("A").NewRow
                R("Catg") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                cboSaleSearch.DataSource = ds.Tables("A")
                cboSaleSearch.DisplayMember = "Catg"

            Case "Delivery"
                Dim bTable As DataTable = Get_DeliOff()
                Dim Rd As DataRow = bTable.NewRow
                Rd("DName") = ""
                bTable.Rows.InsertAt(Rd, 0)
                cboSaleSearch.DataSource = bTable
                cboSaleSearch.DisplayMember = "DName"

            Case "အမျိုးအစားခွဲ"
                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select SubCatg From TblCatg Group By SubCatg", con_off)
                da.Fill(ds, "A")
                Dim R As DataRow = ds.Tables("A").NewRow
                R("SubCatg") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                cboSaleSearch.DataSource = ds.Tables("A")
                cboSaleSearch.DisplayMember = "SubCatg"

            Case "Brand"
                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select BrdnName From TblBrdnName", con_off)
                da.Fill(ds, "A")
                Dim R As DataRow = ds.Tables("A").NewRow
                R("BrdnName") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                cboSaleSearch.DataSource = ds.Tables("A")
                cboSaleSearch.DisplayMember = "BrdnName"

            Case "Customer အမည်ဖြင့်"
                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select CName From TblCProfile", con_off)
                da.Fill(ds, "E")
                Dim R As DataRow = ds.Tables("E").NewRow
                R("CName") = ""
                ds.Tables("E").Rows.InsertAt(R, 0)
                cboSaleSearch.DataSource = ds.Tables("E")
                cboSaleSearch.DisplayMember = "CName"

            Case "Customer Level"
                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select Category From TblCusSupCatg Where Type = 'Cust'", con_off)
                da.Fill(ds, "E")
                Dim R As DataRow = ds.Tables("E").NewRow
                R("Category") = ""
                ds.Tables("E").Rows.InsertAt(R, 0)
                cboSaleSearch.DataSource = ds.Tables("E")
                cboSaleSearch.DisplayMember = "Category"

            Case "Cash Account အလိုက်"
                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select CashAccount From TblCashAccount", con_off)
                da.Fill(ds, "A")
                Dim R As DataRow = ds.Tables("A").NewRow
                R("CashAccount") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                cboSaleSearch.DataSource = ds.Tables("A")
                cboSaleSearch.DisplayMember = "CashAccount"

            Case "ဝန်ထမ်းတစ်ဦးချင်း"
                Dim qry As String = "Select Staff From TblStaff"
                Dim ds As New DataSet
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter(qry, con_off)
                da.Fill(ds, "E")
                Dim R As DataRow = ds.Tables("E").NewRow
                R("Staff") = ""
                ds.Tables("E").Rows.InsertAt(R, 0)
                cboSaleSearch.DataSource = ds.Tables("E")
                cboSaleSearch.DisplayMember = "Staff"

            Case "မြို့နယ်အလိုက်"
                Dim qry As String = "Select  name From tbltownship where dvi_name <> ''"
                Dim ds As New DataSet
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter(qry, con_off)
                da.Fill(ds, "E")
                Dim R As DataRow = ds.Tables("E").NewRow
                R("name") = ""
                ds.Tables("E").Rows.InsertAt(R, 0)
                cboSaleSearch.DataSource = ds.Tables("E")
                cboSaleSearch.DisplayMember = "name"

            Case "တိုင်း/ပြည်နယ်အလိုက်"
                Dim fl As String = Application.StartupPath & "\Division.txt"
                If System.IO.File.Exists(fl) Then
                    Dim lines As String() = File.ReadAllLines(fl)
                    cboSaleSearch.Items.Clear()
                    cboSaleSearch.Items.AddRange(lines)
                End If
            Case "ဘောင်ချာများ"
            Case "အပြောင်းအရွှေ့စာရင်း"
                Dim dtSt As DataTable = Store_Table.Copy()
                cboSaleSearch.DataSource = dtSt ' Store_Table
                cboSaleSearch.DisplayMember = "Store"

            Case "Supplier တစ်ဦးချင်း"
                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select SName From TblSProfile", con_off)
                da.Fill(ds, "E")
                Dim R As DataRow = ds.Tables("E").NewRow
                R("SName") = ""
                ds.Tables("E").Rows.InsertAt(R, 0)
                cboSaleSearch.DataSource = ds.Tables("E")
                cboSaleSearch.DisplayMember = "SName"
            Case "Expired"
                Dim dt_Exp As DataTable = New DataTable()
                dt_Exp.Rows.Clear()
                dt_Exp.Columns.AddRange(New DataColumn() {
                  New DataColumn("Title", GetType(String))
                   })
                dt_Exp.Rows.Add(New Object() {"သက်တမ်းကုန်"})
                dt_Exp.Rows.Add(New Object() {"၇ ရက်"})
                dt_Exp.Rows.Add(New Object() {"၁၅ ရက်"})
                dt_Exp.Rows.Add(New Object() {"၁ လ"})
                dt_Exp.Rows.Add(New Object() {"၂ လ"})
                cboSaleSearch.DataSource = dt_Exp
                cboSaleSearch.DisplayMember = "Title"
        End Select

    End Sub

    Private Function getView() As String
        Dim gView As String = RadByItem.Name
        Select Case Color.FromArgb(26, 92, 107)
            Case RadByItem.BackColor
                gView = RadByItem.Name
            Case RadByTotal.BackColor
                gView = RadByTotal.Name
        End Select
        Return gView
    End Function

    Private Sub Button4_Click_1(sender As Object, e As EventArgs) Handles Button4.Click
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

        'data_ As String, ByVal store_ As String, ByVal serData As String, ByVal dte1 As String, ByVal dte2 As String)
        Dim ShopName As String = getStore()
        'Public Sub FindReport(ByVal d1 As String, ByVal d2 As String, ByVal Store_Name As String, ByVal Search_Type As String, ByVal Search_Data As String, ByVal View_Type As String, ByVal Chk_AllItembydate As Boolean)
        _ucPosRpt.FindReport(Sdt, Edt, ShopName, cboSaleType.Text, cboSaleSearch.Text, getView(), ChkAllItembydate.Checked)
        Me.Close()
    End Sub
End Class