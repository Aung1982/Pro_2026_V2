Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports System.Net

Public Class UCRpt_PS
    Public Shared U As UCRpt_PS
    Public Shared Dgv_Sale As DataGridView
    Public Shared Dgv_SaleBSelling As DataGridView
    Public Shared Dgv_Purchase As DataGridView
    Public Shared Dgv_Stock As DataGridView
    Public Shared Dgv_Sale3 As DataGridView
    Public Shared Dgv_Sale4 As DataGridView
    Public Shared Dgv_Sale2 As DataGridView
    Public Shared Dgv_Expired As DataGridView
    Public Shared Dgv_Deli As DataGridView
    Public Shared DoSle As String
    Dim img_entr As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\enter_img.png")
    Dim img_Cldr As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\calender.png")
    Public Shared AddCtrlStd As Boolean
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub LoadIni()
        Visi_Std()

        cboStore.DataSource = Store_Table
        cboStore.DisplayMember = "Store"
        chkStock.Visible = False
        chkStockSUnit.Visible = False
        cboSearch.DataSource = Nothing
        lblCury.Text = Std_Currency
        lbl_CAmt(False)
        'GetStockUpdateApi()
        PnlExpired.Visible = False

        cboRptType.SelectedIndex = 0
        Dgv_Stock.Columns(37).Visible = is_ImeiUsed
        Dgv_Stock.Columns(38).Visible = is_ExpiredUsed
        CtrlAdd()

    End Sub
    Public Sub CtrlAdd()
        AddCtrlStd = True
        Dgv_Stock = Me.DGVStock
        Dgv_Purchase = Me.DGVPurchase
        Dgv_Deli = Me.DGVDeli
        AddHandler Dgv_Stock.CellContentClick, AddressOf Dgv_Stock_CellContentClick
        AddHandler Dgv_Purchase.CellContentClick, AddressOf Dgv_Purchase_CellContentClick
    End Sub
    Public Sub CtrlRemove()
        AddCtrlStd = False
        RemoveHandler Dgv_Stock.CellContentClick, AddressOf Dgv_Stock_CellContentClick
        RemoveHandler Dgv_Purchase.CellContentClick, AddressOf Dgv_Purchase_CellContentClick
        Dgv_Stock.Controls.Clear()
        Dgv_Purchase.Controls.Clear()
        Dgv_Deli.Controls.Clear()
    End Sub
    Private Sub UC_P2_VisibleChanged(sender As Object, e As EventArgs) Handles Me.VisibleChanged
        If Me.Visible = False AndAlso AddCtrlStd = True Then
            CtrlRemove()
        End If
    End Sub
    Private Sub UC_P2_Leave(sender As Object, e As EventArgs) Handles Me.Leave
        If AddCtrlStd = True Then
            CtrlRemove()
        End If
    End Sub
    Private Sub Dgv_Purchase_CellContentClick(sender As System.Object, e As DataGridViewCellEventArgs)
        Dim senderGrid = DirectCast(sender, DataGridView)
        If TypeOf senderGrid.Columns(e.ColumnIndex) Is DataGridViewButtonColumn AndAlso
        e.RowIndex >= 0 Then
            Dim imei_ As String = Dgv_Purchase.CurrentRow.Cells(17).Value.ToString
            'Dim exp As String = Dgv_Purchase.CurrentRow.Cells(38).Value.ToString
            Try
                Dim b_ As String = Dgv_Purchase.CurrentRow.Cells(3).Value.ToString
                Dim s_ As String = Dgv_Purchase.CurrentRow.Cells(12).Value.ToString
                Dim q_ As String = Dgv_Purchase.CurrentRow.Cells(2).Value.ToString

                If e.ColumnIndex = 17 Then
                    If imei_ = "None" Then
                        MsgBox("IMEI ဖြင့် အဝယ်သွင်းထားခြင်းမရှိပါ။")
                    Else
                        ImeiClickPurchase(b_, s_, q_)
                    End If
                End If
            Catch ex As Exception
                MsgBox("error: " & ex.Message)
            End Try
        End If
    End Sub
    Public Sub ImeiClickPurchase(ByVal bar_ As String, ByVal S_ As String, ByVal vno As String)
        Try
            Dim q_ As Integer = 0
            Dim imei_ As String = ""
            Dim dt As DataTable
            Dim qy As String = "Select IMEI From TblPurchaseIMEI Where rKey = '" & RegKey & "' and Barcode = N'" & bar_ & "' and Store = N'" & S_ & "' and VNo = N'" & vno & "' and isReturn = '1'"
            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            da = New SqlDataAdapter(qy, conn)
            da.Fill(ds, "E")
            dt = ds.Tables("E")
            If dt.Rows().Count > 0 Then
                For j = 0 To dt.Rows.Count - 1
                    If dt.Rows(j).Item("IMEI").ToString <> "" Then
                        imei_ = imei_ & dt.Rows(j).Item("IMEI").ToString & "£"
                        q_ += 1
                    End If
                Next
            End If
            With FrmPurchaseIMEI
                .isEditType = 3
                .lblQty.Text = "Qty: " & q_
                .PurchasedIMEI = ""
                .PurchasedIMEI = imei_
                .ShowDialog()
            End With
        Catch ex As Exception
            MsgBox("error: " & ex.Message)
        End Try
    End Sub
    Private Sub Dgv_Stock_CellContentClick(sender As System.Object, e As DataGridViewCellEventArgs)
        Dim senderGrid = DirectCast(sender, DataGridView)
        If TypeOf senderGrid.Columns(e.ColumnIndex) Is DataGridViewButtonColumn AndAlso
        e.RowIndex >= 0 Then
            Dim imei_ As String = Dgv_Stock.CurrentRow.Cells(37).Value.ToString
            Dim exp As String = Dgv_Stock.CurrentRow.Cells(38).Value.ToString
            Try
                Dim b_ As String = Dgv_Stock.CurrentRow.Cells(1).Value.ToString
                Dim s_ As String = Dgv_Stock.CurrentRow.Cells(4).Value.ToString
                'Dim q_ As String = Dgv_Refund.CurrentRow.Cells(16).Value.ToString

                If e.ColumnIndex = 37 Then
                    If imei_ = "None" Then
                        MsgBox("IMEI ဖြင့် အဝယ်သွင်းထားခြင်းမရှိပါ။")
                    Else
                        ImeiClick(b_, s_)
                    End If
                ElseIf e.ColumnIndex = 38 Then

                    If exp = "None" Then
                        MsgBox("Expired ဖြင့် အဝယ်သွင်းထားခြင်းမရှိပါ။")
                    Else
                        ExpClick(b_, s_)
                    End If
                End If
            Catch ex As Exception
                MsgBox("error: " & ex.Message)
            End Try
        End If
    End Sub

    Public Sub ExpClick(ByVal bar_ As String, ByVal S_ As String)
        Try
            Dim q_ As Integer = 0
            Dim imei_ As String = ""
            Dim dt As DataTable
            Dim qy As String = "Select CONVERT(VARCHAR(10), ExpDate, 103) as ExpDate From TblPurchasePrice Where rKey = '" & RegKey & "' and SName = N'" & bar_ & "' and Store = N'" & S_ & "' and Qty > 0  and ExpDate IS NOT NULL"
            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            da = New SqlDataAdapter(qy, conn)
            da.Fill(ds, "E")
            dt = ds.Tables("E")
            If dt.Rows().Count > 0 Then
                For j = 0 To dt.Rows.Count - 1
                    If dt.Rows(j).Item("ExpDate").ToString <> "" Then
                        imei_ = imei_ & dt.Rows(j).Item("ExpDate").ToString & "£"
                        q_ += 1
                    End If
                Next
            End If
            With FrmReportExpiredDate
                .ExipredDate = ""
                .ExipredDate = imei_
                .ShowDialog()

            End With
        Catch ex As Exception
            MsgBox("error: " & ex.Message)
        End Try
    End Sub
    Public Sub ImeiClick(ByVal bar_ As String, ByVal S_ As String)
        Try
            Dim q_ As Integer = 0
            Dim imei_ As String = ""
            Dim dt As DataTable
            Dim qy As String = "Select IMEI From TblStockIMEI Where rKey = '" & RegKey & "' and Barcode = N'" & bar_ & "' and Store = N'" & S_ & "'"
            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            da = New SqlDataAdapter(qy, conn)
            da.Fill(ds, "E")
            dt = ds.Tables("E")
            If dt.Rows().Count > 0 Then
                For j = 0 To dt.Rows.Count - 1
                    If dt.Rows(j).Item("IMEI").ToString <> "" Then
                        imei_ = imei_ & dt.Rows(j).Item("IMEI").ToString & "£"
                        q_ += 1
                    End If
                Next
            End If
            With FrmPurchaseIMEI
                .isEditType = 3
                .lblQty.Text = "Qty: " & q_
                .PurchasedIMEI = ""
                .PurchasedIMEI = imei_
                .ShowDialog()

            End With
        Catch ex As Exception
            MsgBox("error: " & ex.Message)
        End Try
    End Sub

    Private Sub UCRptPurSell_Load(sender As Object, e As EventArgs) Handles Me.Load

        Button4.BackgroundImage = img_entr
        PicrSDate.BackgroundImage = img_Cldr
        PictureBox2.BackgroundImage = img_Cldr
        'LoadIni()
        DGVStock.Columns(24 + 1).HeaderText = "Unit 1 လက်လီ (" & Std_Currency & ")"
        DGVStock.Columns(25 + 1).HeaderText = "Unit 2 လက်လီ (" & Std_Currency & ")"
        DGVStock.Columns(26 + 1).HeaderText = "Unit 3 လက်လီ (" & Std_Currency & ")"
        DGVStock.Columns(27 + 1).HeaderText = "Unit 4 လက်လီ (" & Std_Currency & ")"

        DGVStock.Columns(28 + 1).HeaderText = "Unit 1 လက်ကား ၁ (" & Std_Currency & ")"
        DGVStock.Columns(29 + 1).HeaderText = "Unit 2 လက်ကား ၁ (" & Std_Currency & ")"
        DGVStock.Columns(30 + 1).HeaderText = "Unit 3 လက်ကား ၁ (" & Std_Currency & ")"
        DGVStock.Columns(31 + 1).HeaderText = "Unit 4 လက်ကား ၁ (" & Std_Currency & ")"

        DGVStock.Columns(32 + 1).HeaderText = "Unit 1 လက်ကား ၂ (" & Std_Currency & ")"
        DGVStock.Columns(33 + 1).HeaderText = "Unit 2 လက်ကား ၂ (" & Std_Currency & ")"
        DGVStock.Columns(34 + 1).HeaderText = "Unit 3 လက်ကား ၂ (" & Std_Currency & ")"
        DGVStock.Columns(35 + 1).HeaderText = "Unit 4 လက်ကား ၂ (" & Std_Currency & ")"

        DGVPurchase.Columns(9).HeaderText = "ဝယ်ဈေးနှုန်း (" & Std_Currency & ")"
        DGVPurchase.Columns(11).HeaderText = "ကျသင့်ငွေ (" & Std_Currency & ")"
        DGVPurchase.Columns(15).HeaderText = Std_Currency & " (ပေါက်ဈေး)"

        DesignDGV(DGVSale)
        DesignDGV(DGVSaleBSelling)
        DesignDGV(DGVPurchase)
        DesignDGV(DGVStock)
        DesignDGV(DgvExpired)
        DesignDGV(DGVSale3)
        DesignDGV(DGVSale4)
        DesignDGV(DGVSale2)
        DesignDGV(DGVDeli)

        Dgv_Sale3 = Me.DGVSale3
        Dgv_Sale4 = Me.DGVSale4
        Dgv_Sale2 = Me.DGVSale2
        Dgv_Sale = Me.DGVSale
        Dgv_Expired = Me.DgvExpired
        Dgv_SaleBSelling = Me.DGVSaleBSelling
        Dgv_Purchase = Me.DGVPurchase
        Dgv_Stock = Me.DGVStock
        Dgv_Deli = Me.DGVDeli

        Dgv_Expired.Location = New Point(1, 144)
        Dgv_Expired.Width = 1091
        Dgv_Expired.Height = 465

        Dgv_Sale3.Location = New Point(1, 144)
        Dgv_Sale3.Width = 1091
        Dgv_Sale3.Height = 465

        Dgv_Sale4.Location = New Point(1, 144)
        Dgv_Sale4.Width = 1091
        Dgv_Sale4.Height = 465

        Dgv_Sale2.Location = New Point(1, 144)
        Dgv_Sale2.Width = 1091
        Dgv_Sale2.Height = 465

        Dgv_Sale.Location = New Point(1, 144)
        Dgv_Sale.Width = 1091
        Dgv_Sale.Height = 465

        Dgv_SaleBSelling.Location = New Point(1, 144)
        Dgv_SaleBSelling.Width = 1091
        Dgv_SaleBSelling.Height = 465

        Dgv_Purchase.Location = New Point(1, 144)
        Dgv_Purchase.Width = 1091
        Dgv_Purchase.Height = 465

        Dgv_Stock.Location = New Point(1, 144)
        Dgv_Stock.Width = 1091
        Dgv_Stock.Height = 465

        Dgv_Deli.Location = New Point(1, 136)
        Dgv_Deli.Width = 1091
        Dgv_Deli.Height = 474
    End Sub
    Private Sub DesignDGV(ByVal dgv As DataGridView)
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
            .DefaultCellStyle.SelectionBackColor = Color.WhiteSmoke ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
            .RowTemplate.Height = 38
        End With
    End Sub
    Public Sub IniClr()

        Dgv_Expired.Visible = False
        Dgv_Sale3.Visible = False
        Dgv_Sale4.Visible = False
        Dgv_Sale2.Visible = False
        Dgv_Purchase.Visible = False
        Dgv_Sale.Visible = False
        Dgv_SaleBSelling.Visible = False
        Dgv_Stock.Visible = False
        DGVPurchase.Visible = False
        DGVSale.Visible = False
        DGVSaleBSelling.Visible = False
        DGVStock.Visible = False
        PnlExpired.Visible = False

    End Sub
    Private Sub lbl_CAmt(ByVal Std As Boolean)
        lblBalanceC.Visible = False
        lblCury.Visible = False
        If Std_Currency <> "" = True And Std = True Then
            lblBalanceC.Visible = True
            lblCury.Visible = True
        End If
    End Sub

    Private Sub cboDoType_TextChanged(sender As Object, e As EventArgs) Handles cboDoType.TextChanged
        Dim qy As String = ""
        Dim qyLite As String = ""
        If cboStore.Text <> "" Then
            qy = " Where Store = N'" & cboStore.Text & "'"
            qyLite = " Where Store = '" & cboStore.Text & "'"
        End If

        Select Case cboDoType.Text
            Case "အနည်းဆုံးလက်ကျန်အောက်", "အများဆုံးလက်ကျန်",
    "အနည်းဆုံးလက်ကျန်", "လက်ကျန်မရှိသောစာရင်း", "အားလုံးရှာရန်",
        "ဘောက်ချာနံပါတ်", "အရောင်းအကောင်းဆုံးပစ္စည်းများ", "အရောင်းထိုင်သောပစ္စည်းများ", "အမြတ်အများဆုံးပစ္စည်းစာရင်း"
                cboSearch.DataSource = Nothing
            Case "အမျိုးအစား"
                Dim ds As New DataSet
                ds = New DataSet()
                If SrvCloud = "f" Then
                    Dim da As SqlDataAdapter
                    da = New SqlDataAdapter("Select DISTINCT Catg From TblStock Where Catg <>'' and Catg IS NOT NULL", conn)
                    da.Fill(ds, "A")
                Else
                    Dim da As SQLiteDataAdapter
                    da = New SQLiteDataAdapter("Select Catg From TblCatg", con_off)
                    da.Fill(ds, "A")
                End If
                Dim R As DataRow = ds.Tables("A").NewRow
                R("Catg") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                cboSearch.DataSource = ds.Tables("A")
                cboSearch.DisplayMember = "Catg"

            Case "နေရာ"
                Dim ds As New DataSet
                ds = New DataSet()
                If SrvCloud = "f" Then
                    Dim da As SqlDataAdapter
                    da = New SqlDataAdapter("Select Store From TblStore", conn)
                    da.Fill(ds, "A")
                Else
                    Dim da As SQLiteDataAdapter
                    da = New SQLiteDataAdapter("Select Store From TblStore", con_off)
                    da.Fill(ds, "A")
                End If
                Dim R As DataRow = ds.Tables("A").NewRow
                R("Store") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                cboSearch.DataSource = ds.Tables("A")
                cboSearch.DisplayMember = "Store"

            Case "အမည်"
                Dim ds As New DataSet
                ds = New DataSet()
                If SrvCloud = "f" Then
                    Dim da As SqlDataAdapter
                    da = New SqlDataAdapter("Select StockName From TblStock " & qy & " Group By StockName", conn)
                    da.Fill(ds, "A")
                Else
                    Dim da As SQLiteDataAdapter
                    da = New SQLiteDataAdapter("Select StockName From TblStock " & qyLite & " Group By StockName", con_off)
                    da.Fill(ds, "A")
                End If
                Dim R As DataRow = ds.Tables("A").NewRow
                R("StockName") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                cboSearch.DataSource = ds.Tables("A")
                cboSearch.DisplayMember = "StockName"

            Case "ဝယ်သူအမည်"
                Dim ds As New DataSet
                ds = New DataSet()
                If SrvCloud = "f" Then
                    Dim da As SqlDataAdapter
                    da = New SqlDataAdapter("Select CName From TblCProfile", conn)
                    da.Fill(ds, "E")
                Else
                    Dim da As SQLiteDataAdapter
                    da = New SQLiteDataAdapter("Select CName From TblCProfile", con_off)
                    da.Fill(ds, "E")
                End If
                Dim R As DataRow = ds.Tables("E").NewRow
                R("CName") = ""
                ds.Tables("E").Rows.InsertAt(R, 0)

                cboSearch.DataSource = ds.Tables("E")
                cboSearch.DisplayMember = "CName"
            Case "အရောင်းဝန်ထမ်း"
                'If St_SaleInSP = 1 Then
                Dim qry As String = "Select Staff From TblStaff"
                Dim dt As DataTable
                Dim ds As New DataSet
                If SrvCloud = "f" Then
                    Dim da As SqlDataAdapter
                    da = New SqlDataAdapter(qry, conn)
                    da.Fill(ds, "E")
                Else
                    Dim da As SQLiteDataAdapter
                    da = New SQLiteDataAdapter(qry, con_off)
                    da.Fill(ds, "E")
                End If
                dt = ds.Tables("E")
                Dim R As DataRow = dt.NewRow
                R("Staff") = ""
                dt.Rows.InsertAt(R, 0)
                cboSearch.DataSource = dt
                cboSearch.DisplayMember = "Staff"

                'End If
            Case "ကုန်သွင်းသူအမည်"
                Dim ds As New DataSet
                ds = New DataSet()
                If SrvCloud = "f" Then
                    Dim da As SqlDataAdapter
                    da = New SqlDataAdapter("Select SName From TblSProfile", conn)
                    da.Fill(ds, "E")
                Else
                    Dim da As SQLiteDataAdapter
                    da = New SQLiteDataAdapter("Select SName From TblSProfile", con_off)
                    da.Fill(ds, "E")
                End If
                Dim R As DataRow = ds.Tables("E").NewRow
                R("CName") = ""
                ds.Tables("E").Rows.InsertAt(R, 0)

                cboSearch.DataSource = ds.Tables("E")
                cboSearch.DisplayMember = "SName"

            Case "Barcode"
                Dim ds As New DataSet
                ds = New DataSet()
                If SrvCloud = "f" Then
                    Dim da As SqlDataAdapter
                    da = New SqlDataAdapter("Select Barcode From TblStock " & qy & " Group By Barcode", conn)
                    da.Fill(ds, "A")
                Else
                    Dim da As SQLiteDataAdapter
                    da = New SQLiteDataAdapter("Select Barcode From TblStock " & qyLite & " Group By Barcode", con_off)
                    da.Fill(ds, "A")
                End If
                Dim R As DataRow = ds.Tables("A").NewRow
                R("Barcode") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                cboSearch.DataSource = ds.Tables("A")
                cboSearch.DisplayMember = "Barcode"

            Case "ကောင်တာ"
                'Dim dt As DataTable = Get_BankCADataTable(0, LoginCashAccount, False)
                cboSearch.DataSource = CashAccount_Table
                cboSearch.DisplayMember = "Account"

            Case "အသုံးပြုသူအမည်"
                Dim ds As New DataSet
                ds = New DataSet()
                If SrvCloud = "f" Then
                    Dim da As SqlDataAdapter
                    da = New SqlDataAdapter("Select UserName From TblLogin", conn)
                    da.Fill(ds, "A")
                Else
                    Dim da As SQLiteDataAdapter
                    da = New SQLiteDataAdapter("Select UserName From TblLogin", con_off)
                    da.Fill(ds, "A")
                End If
                Dim R As DataRow = ds.Tables("A").NewRow
                R("UserName") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                cboSearch.DataSource = ds.Tables("A")
                cboSearch.DisplayMember = "UserName"
        End Select
    End Sub
    Public Sub AddCombo()
        cboDoType.Items.Clear()
        cboDoType.Items.Add("")
        cboDoType.Items.Add("Barcode")
        cboDoType.Items.Add("အမည်")
        cboDoType.Items.Add("အမျိုးအစား")
        cboDoType.Items.Add("ဘောက်ချာနံပါတ်")
        cboDoType.Items.Add("ဝယ်သူအမည်")
        cboDoType.Items.Add("မြို့အမည်")
        cboDoType.Items.Add("တိုင်း/ပြည်နယ်")
        cboDoType.Items.Add("အရောင်းဝန်ထမ်း")
        cboDoType.Items.Add("ကောင်တာ")
        cboDoType.Items.Add("အသုံးပြုသူအမည်")
        cboDoType.Items.Add("အရောင်းအကောင်းဆုံးပစ္စည်းများ")
        cboDoType.Items.Add("အရောင်းထိုင်းသောပစ္စည်းများ")
        cboDoType.Items.Add("အမြတ်အများဆုံးပစ္စည်းစာရင်း")
        cboDoType.Items.Add("အားလုံးရှာရန်")

        cboDoType.Items.Add("လက်လီ")
        If St_NumSalePrice > 1 Then cboDoType.Items.Add("လက်ကား ၁")
        If St_NumSalePrice > 2 Then cboDoType.Items.Add("လက်ကား ၂")
        'If St_NumSalePrice > 3 Then cboDoType.Items.Add("လက်ကား ၃")
        cboDoType.Items.Add("လက်ဆောင်")
        If cboSType.Text = "Type 1" Then
            cboDoType.Items.Add("လက်ငင်းအရောင်း")
            cboDoType.Items.Add("အကြွေးအရောင်း")
        End If
        If is_Delivery Then cboDoType.Items.Add("Deli")
    End Sub
    Public Sub AddCombo_Purchase()
        cboDoType.Items.Clear()
        cboDoType.Items.Add("")
        cboDoType.Items.Add("Barcode")
        cboDoType.Items.Add("အမည်")
        cboDoType.Items.Add("အမျိုးအစား")
        cboDoType.Items.Add("ဘောက်ချာနံပါတ်")
        'cboDoType.Items.Add("အရောင်းဝန်ထမ်း")
        cboDoType.Items.Add("ကုန်သွင်းသူအမည်")
        If is_Consigment Then cboDoType.Items.Add("Consigment")
        cboDoType.Items.Add("အားလုံးရှာရန်")
    End Sub
    Public Sub AddCombo_Stock()
        cboDoType.Items.Clear()
        cboDoType.Items.Add("")
        cboDoType.Items.Add("Barcode")
        cboDoType.Items.Add("အမည်")
        cboDoType.Items.Add("အမျိုးအစား")
        cboDoType.Items.Add("အနည်းဆုံးလက်ကျန်အောက်")
        cboDoType.Items.Add("အများဆုံးလက်ကျန်")
        cboDoType.Items.Add("အနည်းဆုံးလက်ကျန်")
        cboDoType.Items.Add("လက်ကျန်မရှိသောစာရင်း")
        cboDoType.Items.Add("Discount %")
    End Sub
    Private Sub StLblVisi(ByVal Std As Boolean)
        txtSDate.Visible = Std
        txtEDate.Visible = Std

        PicrSDate.Visible = Std
        PictureBox2.Visible = Std
    End Sub
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Me.Cursor = Cursors.WaitCursor
        Select Case DoSle
            Case "Sale"
                If pb_SP_S = 0 Then
                    MsgBox("Not Allowed!")
                    Me.Cursor = Cursors.Arrow
                    Exit Sub
                End If
                StLblVisi(True)
                Dim Sq As String = " and S.rKey = '" & RegKey & "'"
                If cboStore.Text <> "" Then
                    Sq = Sq & " and S.Store = N'" & cboStore.Text & "'"
                End If
                'cboSType.Visible = False
                Select Case cboDoType.Text
                    Case "Barcode"
                        If cboSearch.Text <> "" Then Sq = Sq & " and S.Barcode = N'" & cboSearch.Text & "'"
                    Case "အမည်"
                        If cboSearch.Text <> "" Then Sq = Sq & " and S.StockName = N'" & cboSearch.Text & "'"
                    Case "အမျိုးအစား"
                        If cboSearch.Text <> "" Then Sq = Sq & " and S.Catg = N'" & cboSearch.Text & "'"
                    Case "ဘောက်ချာနံပါတ်"
                        If cboSearch.Text <> "" Then Sq = Sq & " and S.VNo = N'" & cboSearch.Text & "'"
                    'Case "ဝယ်သူအမည် (အကြွေး)"
                    Case "ဝယ်သူအမည်"
                        If cboSearch.Text <> "" Then Sq = Sq & " and S.CID = (Select Top(1) AID From TblCProfile Where CName = N'" & cboSearch.Text & "' and rKey = '" & RegKey & "')"
                        'If cboSearch.Text <> "" Then Sq = Sq & " and ChCustomer = N'" & cboSearch.Text & "'"
                    Case "မြို့အမည်"
                        If cboSearch.Text <> "" Then Sq = Sq & " and S.Town =N'" & cboSearch.Text & "'"
                    Case "တိုင်း/ပြည်နယ်"
                        If cboSearch.Text <> "" Then Sq = Sq & " and S.Division =N'" & cboSearch.Text & "'"
                    Case "အရောင်းဝန်ထမ်း"
                        If cboSearch.Text <> "" Then Sq = Sq & " and S.Staff = N'" & cboSearch.Text & "'"
                    Case "ကောင်တာ"
                        If cboSearch.Text <> "" Then Sq = Sq & " and S.Counter = N'" & cboSearch.Text & "'"
                    Case "အသုံးပြုသူအမည်"
                        If cboSearch.Text <> "" Then Sq = Sq & " and S.Cashier = N'" & cboSearch.Text & "'"
                    Case "အရောင်းအကောင်းဆုံးပစ္စည်းများ"
                        UCRptOut.U.Do_Dgv = "Sale2"
                        ReportSell_BSelItm(" where IDate BETWEEN '" & txtSDate.Text & "' AND '" & txtEDate.Text & "'", Sq, "Qty DESC")
                        Exit Sub
                    Case "အရောင်းထိုင်းသောပစ္စည်းများ"
                        UCRptOut.U.Do_Dgv = "Sale2"
                        ReportSell_BSelItm(" where IDate BETWEEN '" & txtSDate.Text & "' AND '" & txtEDate.Text & "'", Sq, "Qty ASC")
                        Exit Sub
                    Case "အမြတ်အများဆုံးပစ္စည်းစာရင်း"
                        UCRptOut.U.Do_Dgv = "Sale2"
                        ReportSell_BSelItm(" where IDate BETWEEN '" & txtSDate.Text & "' AND '" & txtEDate.Text & "'", Sq, "Amt DESC")
                        Exit Sub
                    Case "အားလုံးရှာရန်"
                    Case "လက်လီ"
                        Sq = Sq & " and SaleType = N'" & cboDoType.Text & "'"
                    Case "လက်ကား ၁"
                        Sq = Sq & " and SaleType = N'" & cboDoType.Text & "'"
                    Case "လက်ကား ၂"
                        Sq = Sq & " and SaleType = N'" & cboDoType.Text & "'"
                    Case "လက်ကား ၃"
                        Sq = Sq & " and SaleType = N'" & cboDoType.Text & "'"
                    Case "လက်ဆောင်"
                        Sq = Sq & " and SaleType = N'" & cboDoType.Text & "'"
                    Case "လက်ငင်းအရောင်း"
                        Sq = Sq & " and (S.CID = 0 or S.CID IS NULL)"
                    Case "အကြွေးအရောင်း"
                        Sq = Sq & " and (S.CID > 0)"
                    Case "Deli"
                        DeliSearch()
                        UCRptOut.U.Do_Dgv = "Deli"
                        Exit Sub
                End Select

                Select Case cboSType.SelectedIndex
                    Case 0
                        UCRptOut.U.Do_Dgv = "Sale1"
                        ReportSell(" Where S.IDate BETWEEN '" & txtSDate.Text & "' AND '" & txtEDate.Text & "'", Sq)
                    Case 1
                        UCRptOut.U.Do_Dgv = "Sale3"
                        ReportSell_2(" Where S.IDate BETWEEN '" & txtSDate.Text & "' AND '" & txtEDate.Text & "'", Sq)
                    Case 2
                        UCRptOut.U.Do_Dgv = "Sale4"
                        ReportSell_3(" Where S.IDate BETWEEN '" & txtSDate.Text & "' AND '" & txtEDate.Text & "'", Sq)
                    Case 3
                        UCRptOut.U.Do_Dgv = "Sale5"
                        ReportSell_4(" Where S.IDate BETWEEN '" & txtSDate.Text & "' AND '" & txtEDate.Text & "'", Sq)
                End Select

            Case "Purchase"
                If pb_SP_P = 0 Then
                    MsgBox("Not Allowed!")
                    Me.Cursor = Cursors.Arrow
                    Exit Sub
                End If
                StLblVisi(True)
                UCRptOut.U.Do_Dgv = "Purchase"
                Dim Sq As String = " and rKey = '" & RegKey & "'"
                If cboStore.Text <> "" Then
                    Sq = Sq & " and Store = N'" & cboStore.Text & "'"
                End If
                Select Case cboDoType.Text
                    Case "Barcode"
                        If cboSearch.Text <> "" Then Sq = Sq & " and Barcode = N'" & cboSearch.Text & "'"
                    Case "အမည်"
                        If cboSearch.Text <> "" Then Sq = Sq & " and StockName = N'" & cboSearch.Text & "'"
                    Case "အမျိုးအစား"
                        If cboSearch.Text <> "" Then Sq = Sq & " and Catg = N'" & cboSearch.Text & "'"
                    Case "ဘောက်ချာနံပါတ်"
                        If cboSearch.Text <> "" Then Sq = Sq & " and VNo = N'" & cboSearch.Text & "'"
                    'Case "ကုန်သွင်းသူအမည် (အကြွေး)"
                    '    If cboSearch.Text <> "" Then Sq = Sq & " and S.SID = (Select Top(1) AID From TblSProfile Where SName = N'" & cboSearch.Text & "' and rKey = '" & RegKey & "')"
                    Case "ကုန်သွင်းသူအမည်"
                        If cboSearch.Text <> "" Then Sq = Sq & " and S.Ch_sup = N'" & cboSearch.Text & "'"
                    Case "Consigment"
                        Sq = Sq & " and isConsig = '1'"
                    Case "အားလုံးရှာရန်"
                End Select
                ReportPurchase(" where S.IDate BETWEEN '" & txtSDate.Text & "' AND '" & txtEDate.Text & "'", Sq)

            Case "Stock"
                If pb_SP_St = 0 Then
                    MsgBox("Not Allowed!")
                    Me.Cursor = Cursors.Arrow
                    Exit Sub
                End If
                StLblVisi(False)
                UCRptOut.U.Do_Dgv = "Stock"
                Dim Sq As String = " Where S.rKey = '" & RegKey & "'"
                If cboStore.Text <> "" Then
                    Sq = Sq & " and S.Store = N'" & cboStore.Text & "'"
                End If
                Dim Sq2 As String = ""
                Select Case cboDoType.Text
                    Case "Barcode"
                        If cboSearch.Text <> "" Then Sq = Sq & " and S.Barcode = N'" & cboSearch.Text & "'"
                    Case "အမည်"
                        If cboSearch.Text <> "" Then Sq = Sq & " and S.StockName = N'" & cboSearch.Text & "'"
                    Case "အမျိုးအစား"
                        If cboSearch.Text <> "" Then Sq = Sq & " and S.Catg = N'" & cboSearch.Text & "'"
                    Case "အနည်းဆုံးလက်ကျန်အောက်"
                        Sq = Sq & " AND (S.Qty <= S.Reorder)"
                    Case "အများဆုံးလက်ကျန်"
                        Sq2 = Sq2 & " Order By (S.Qty) DESC "
                    Case "အနည်းဆုံးလက်ကျန်"
                        Sq2 = Sq2 & " Order By (S.Qty) ASC "
                    Case "လက်ကျန်မရှိသောစာရင်း"
                        Sq2 = Sq2 & " and S.Qty <= '0' Order By (S.Qty) ASC "
                    Case "Discount %"
                        Sq2 = Sq2 & " and (S.D1 > 0 or S.D2 > 0 or S.D3 > 0)"
                End Select
                ReportStock(Sq, Sq2)
            Case "Expire"
                UCRptOut.U.Do_Dgv = "Expire"
                Dim Sq As String = " Where S.rKey = '" & RegKey & "'"
                If cboStore.Text <> "" Then
                    Sq = Sq & " and S.Store = N'" & cboStore.Text & "'"
                End If
                Select Case cboDoType.Text
                    Case "Barcode"
                        If cboSearch.Text <> "" Then Sq = Sq & " and S.SName = N'" & cboSearch.Text & "'"
                End Select
                Dim bDay As Integer = ChangeNumber(txtbfDay.Text)
                If bDay > 0 Then
                    Dim chkDt As Date = Today.AddDays(bDay)
                    Sq = Sq & " and S.ExpDate <= '" & chkDt & "'"
                Else
                    If chkAllExpStock.Checked = True Then
                        Sq = Sq & " and CAST(S.ExpDate AS DATE) < CAST(GETDATE() AS DATE)"
                    End If
                End If
                ReportExpired(Sq)
        End Select
        Me.Cursor = Cursors.Arrow
    End Sub
    Public Sub DeliSearch() ', ByVal cdli As String)
        Dim dt_f As String = " Where S.rKey = '" & RegKey & "' and S.IDate BETWEEN '" & txtSDate.Text & "' AND '" & txtEDate.Text & "'"
        If cboStore.Text <> "" Then
            dt_f = dt_f & " and S.Store = N'" & cboStore.Text & "'"
        End If
        Select Case CboDeliDoType.Text
            Case "Deli Name"
                If cboDeliSearch.Text <> "" Then dt_f = dt_f & " and S.DliAID = (Select Top(1) AID From TblDProfile Where DName = N'" &
                    cboDeliSearch.Text & "' and rKey = '" & RegKey & "')"
            Case "Delivery Men"
                If cboDeliSearch.Text <> "" Then dt_f = dt_f & " and S.DMenAID = (Select Top(1) AID From TblDMenProfile Where MName = N'" &
          cboDeliSearch.Text & "' and rKey = '" & RegKey & "')"
            Case "Picked Deli"
                dt_f = dt_f & " and isPick = '1'"
            Case "unPick Deli"
                dt_f = dt_f & " and isPick = '0'"
        End Select
        Try
            '"အကြွေး (ရ) ဘောင်ချာလိုက်", "Deli COD အကြွေး (ရ) ငွေ"
            'TblSale DliAID,DMenAID,DliCashType,dliRmk,isPick, pDate ,pTime
            'TblBalance DliAID,DMenAID,DliCashType
            'TblDProfile (DName,PhNo,Address,OAmt,rKey,Town)
            'DAID,IDNo,MName,PhNo,Town From TblDMenProfile 
            Dim d1 As String = "ISNULL((Select Top(1) D.dliRmk from TblSale As D where D.VNo = S.VNo and D.DliAID = S.DliAID and D.rKey = '" & RegKey & "'),0) As dliRmk,"
            Dim p4 As String = "ISNULL((Select Top(1) D.DliCashType from TblSale As D where D.VNo = S.VNo and D.DliAID = S.DliAID and D.rKey = '" & RegKey & "'),'') As COD,"
            Dim p3 As String = "ISNULL((Select Top(1) D.isPick from TblSale As D where D.VNo = S.VNo and D.DliAID = S.DliAID and D.rKey = '" & RegKey & "'),0) As isPick,"
            Dim p1 As String = "(Select Top(1) D.pDate from TblSale As D where D.VNo = S.VNo and D.DliAID = S.DliAID and D.rKey = '" & RegKey & "') As pDate,"
            Dim p2 As String = "(Select Top(1) D.pTime from TblSale As D where D.VNo = S.VNo and D.DliAID = S.DliAID and D.rKey = '" & RegKey & "') As pTime,"
            Dim Am As String = "(Select Top(1) D.MName from TblDMenProfile As D where D.AID = S.DMenAID and rKey = '" & RegKey & "') As MName,"
            Dim A0 As String = "(Select Top(1) D.DName from TblDProfile As D where D.AID = S.DliAID and rKey = '" & RegKey & "') As DName,"
            Dim A1 As String = "(Select Top(1) D.IDate from TblSale As D where D.VNo = S.VNo and D.DliAID = S.DliAID and D.rKey = '" & RegKey & "') As IDate,"
            Dim A2 As String = "(Select Top(1) D.Store from TblSale As D where D.VNo = S.VNo and D.DliAID = S.DliAID and D.rKey = '" & RegKey & "') As Store,"
            Dim A3 As String = "(Select Top(1) D.CName from TblCProfile As D where D.AID = S.CID and rKey = '" & RegKey & "') As CName,"

            Dim x As String = "(Select Top(1) ROUND(SUM((Qty * ((Price + Tax) - Discount))),2) from TblSale As D where D.VNo = S.VNo and D.DliAID = S.DliAID and D.rKey = '" & RegKey &
                "' and D.CID = S.CID and isFOC = 0 Group By VNo,DliAID,DMenAID,CID)"
            Dim sq As String = "Select " + A1 + A2 + A3 + A0 + Am + p1 + p2 + p3 + p4 + d1 + "ROW_NUMBER() OVER(ORDER BY S.VNo ASC) AS Row,VNo,DliAID,DMenAID,Sum(Qty) As Qty," &
                x & " as Total,ROUND(SUM((Qty * ISNULL(Discount,0))),2) as DisTotal,SUM(ISNULL(VrPaid,0)) as paidAmt," &
                "ROUND(" & x & " - SUM(ISNULL(VrPaid,0)),2)  as BlcAmt from TblSale As S " + dt_f + " and Qty <> 0 " &
                " and DliAID > 0  Group By VNo,DliAID,DMenAID,CID Order by Max(AID) ASC" 'FOC ပစ္စည်းတွေကြည့် deli ပို့ရင် ပေါ်မှာ မဟုတ်

            'Dim sq As String = "Select " + A1 + A2 + A3 + A0 + Am + p1 + p2 + p3 + p4 + d1 + "ROW_NUMBER() OVER(ORDER BY S.VNo ASC) AS Row,VNo,DliAID,DMenAID,Sum(Qty) As Qty," &
            '    "ROUND(SUM((Qty * ((Price + Tax) - Discount))),2) as Total,ROUND(SUM((Qty * ISNULL(Discount,0))),2) as DisTotal,SUM(ISNULL(VrPaid,0)) as paidAmt," &
            '    "ROUND(SUM((Qty * ((Price + Tax) - Discount))) - SUM(ISNULL(VrPaid,0)),2)  as BlcAmt from TblSale As S " + dt_f + " and Qty <> 0 " &
            '    " and DliAID > 0 and isFOC = 0 Group By VNo,DliAID,DMenAID,CID Order by Max(AID) ASC" 'FOC ပစ္စည်းတွေကြည့် deli ပို့ရင် ပေါ်မှာ မဟုတ်
            Dim p As String = ";WITH SaleSummary AS (
    SELECT
        S.VNo,
        S.DliAID,
        S.DMenAID,
        S.CID,
        MAX(S.IDate) AS IDate,
        MAX(S.Store) AS Store,
        SUM(S.Qty) AS Qty,
        ROUND(SUM(CASE WHEN S.isFOC = 0 THEN S.Qty * ((S.Price + S.Tax) - S.Discount) ELSE 0 END), 2) AS Total,
        ROUND(SUM(S.Qty * ISNULL(S.Discount, 0)), 2) AS DisTotal,
        SUM(ISNULL(S.VrPaid, 0)) AS paidAmt,
        MAX(S.pDate) AS pDate,
        MAX(S.pTime) AS pTime,
        MAX(S.isPick) AS isPick,
        MAX(S.DliCashType) AS COD,
        MAX(S.dliRmk) AS dliRmk,
        MAX(S.AID) AS MaxAID
    FROM TblSale S
    WHERE 
        S.rKey = ''
        AND S.IDate BETWEEN '2025-07-01' AND '2025-08-15'
        AND S.Store = N'Main Store'
        AND S.Qty <> 0
        AND S.DliAID > 0
    GROUP BY S.VNo, S.DliAID, S.DMenAID, S.CID
)
SELECT
    ROW_NUMBER() OVER(ORDER BY ss.VNo ASC) AS Row,
    ss.IDate,
    ss.Store,
    cp.CName,
    dp.DName,
    mp.MName,
    ss.pDate,
    ss.pTime,
    ss.isPick,
    ss.COD,
    ss.dliRmk,
    ss.VNo,
    ss.DliAID,
    ss.DMenAID,
    ss.Qty,
    ss.Total,
    ss.DisTotal,
    ss.paidAmt,
    ROUND(ss.Total - ss.paidAmt, 2) AS BlcAmt
FROM SaleSummary ss
LEFT JOIN TblCProfile cp ON cp.AID = ss.CID AND cp.rKey = ''
LEFT JOIN TblDProfile dp ON dp.AID = ss.DliAID AND dp.rKey = ''
LEFT JOIN TblDMenProfile mp ON mp.AID = ss.DMenAID AND mp.rKey = ''
ORDER BY ss.MaxAID ASC;"

            Dim scd As String = ""
            Dim dt As DataTable
            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            da = New SqlDataAdapter(sq, conn)
            da.Fill(ds, "E")
            dt = ds.Tables("E")
            With Dgv_Deli
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 17
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "DName"
                    .Columns(3).DataPropertyName = "MName"
                    .Columns(4).DataPropertyName = "COD"
                    .Columns(5).DataPropertyName = "CName"
                    .Columns(6).DataPropertyName = "VNo"
                    .Columns(7).DataPropertyName = "Qty"
                    .Columns(8).DataPropertyName = "DisTotal"
                    .Columns(9).DataPropertyName = "Total"
                    .Columns(10).DataPropertyName = "paidAmt"
                    .Columns(11).DataPropertyName = "BlcAmt"
                    .Columns(12).DataPropertyName = "Store"
                    .Columns(13).DataPropertyName = "pDate"
                    .Columns(14).DataPropertyName = "pTime"
                    .Columns(15).DataPropertyName = "isPick"
                    .Columns(16).DataPropertyName = "dliRmk"
                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(Qty)", "")
                    Dim r2 As Double = dt.Compute("SUM(Total)", "")
                    Dim r3 As Double = dt.Compute("SUM(DisTotal)", "")
                    Dim r4 As Double = dt.Compute("SUM(paidAmt)", "")
                    Dim r5 As Double = dt.Compute("SUM(BlcAmt)", "")
                    R("VNo") = "Total"
                    R("Qty") = r1
                    R("Total") = r2
                    R("DisTotal") = r3
                    R("paidAmt") = r4
                    R("BlcAmt") = r5
                    '##########
                    dt.Rows.Add(R)

                    'New Version 2
                    Dim netTotal As Double = r2
                    Dim netQty As Double = r1
                    'If ref <> "1" And shAl = "" Then
                    Dim rFAmt() As String
                    rFAmt = GetString_to_2Val("Select Sum(RQty) as Qty,Sum(RQty * (Price  -  ISNULL(Discount,0))) as Amt From TblSale As S " & dt_f & " and DliAID > 0 ")
                    Dim rQty As Double = ChangeNumber(rFAmt(0))
                    Dim rAmt As Double = ChangeNumber(rFAmt(1))
                    Dim Rw1 As DataRow = dt.NewRow
                    Rw1("VNo") = "Refund Item"
                    Rw1("Total") = rAmt
                    Rw1("Qty") = rQty
                    dt.Rows.Add(Rw1)

                    Dim Rw2 As DataRow = dt.NewRow
                    Rw2("VNo") = "Net Total"
                    Rw2("Total") = r2 - rAmt
                    Rw2("Qty") = r1 - rQty
                    dt.Rows.Add(Rw2)
                    netTotal = r2 - rAmt
                    netQty = r1 - rQty
                    'End If

                    '#########
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    'lblTotal.Text = Tp(CStr(r2))
                    lblTotalQty.Text = Tp(CStr(netQty))
                    lblTotal.Text = Tp(CStr(netTotal))

                End If
            End With
            Me.Cursor = Cursors.Arrow

        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub
    Public Sub ReportExpired(ByVal v1 As String)
        Try
            Dim dt As DataTable
            'TblPurchasePrice (SName,Qty,Price,Store,rKey
            'If SrvCloud = "f" Then
            'Dim StQry As String = "Select  ROW_NUMBER() OVER(ORDER BY S.SName ASC) AS Row,S.SName,ROUND(S.Qty,5) As Qty,(S.Price * ROUND(S.Qty,5)) as Amt,S.Store,D.StockName,D.UName,"
            '    StQry = StQry + "CASE WHEN S.expDate IS NULL THEN ''  ELSE CONVERT(VARCHAR(10), S.ExpDate, 103) END as expDate"
            '    StQry = StQry + " From TblPurchasePrice As S Left Join TblStock As D On S.SName = D.Barcode and S.rKey = D.rKey and S.Store = D.Store"
            'StQry = StQry + v1

            Dim qry As String = "SELECT ROW_NUMBER() OVER (ORDER BY S.SName ASC) AS Row,S.SName,ROUND(S.Qty, 5) AS Qty,ROUND(S.Price * ROUND(S.Qty, 5), 2) AS Amt,
    S.Store,D.StockName,D.UName,CASE WHEN S.ExpDate IS NULL THEN '' ELSE CONVERT(VARCHAR(10), S.ExpDate, 103) END AS ExpDate FROM TblPurchasePrice AS S
LEFT JOIN TblStock AS D ON S.SName = D.Barcode AND S.rKey = D.rKey AND S.Store = D.Store " + v1

            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            da = New SqlDataAdapter(qry, conn)
            da.Fill(ds, "E")
            dt = ds.Tables("E")
            'Else
            '    Dim v_ As String = v1.Replace("/", "^")
            '    v_ = v_.Replace("+", "§")
            '    Dim url_ As String = "http://" & SrvIPAddress & ":8090/api/RptPro/getStockExpired/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & v_
            '    dt = Api_DtTable(url_)
            'End If
            With Dgv_Expired
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 7
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "SName"
                    .Columns(2).DataPropertyName = "StockName"
                    .Columns(3).DataPropertyName = "Qty"
                    .Columns(4).DataPropertyName = "UName"
                    .Columns(5).DataPropertyName = "ExpDate"
                    .Columns(6).DataPropertyName = "Store"

                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(Qty)", "")
                    Dim r2 As Double = dt.Compute("SUM(Amt)", "")
                    R("StockName") = "Total"
                    R("Qty") = Math.Round(r1, 2)
                    'R("Amt") = Math.Round(r2, 2)
                    dt.Rows.Add(R)
                    .DataSource = dt

                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft9b
                    lblTotalQty.Text = Tp(CStr(r1))
                    lblTotal.Text = Tp(CStr(r2))
                    lblTotalQty.Visible = True
                    Label2.Visible = True
                End If
            End With
            Me.Cursor = Cursors.Arrow
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub
    Public Sub ReportStock(ByVal v1 As String, ByVal OrdBy As String)
        Try

            Dim imei As String = ",'' as IMEI"
            If is_ImeiUsed = True Then
                'imei = ",Case When ISNULL((Select Count(IMEI) From TblStockIMEI as i Where i.Barcode = S.Barcode and rKey = '" & RegKey &
                '    "' and i.Store = S.Store),0) > 0  THEN 'IMEI'  Else 'None' END as IMEI"
                imei = ",CASE WHEN EXISTS (SELECT 1  FROM TblStockIMEI AS i  WHERE i.Barcode = S.Barcode   AND i.rKey = '" & RegKey & "' 
              AND i.Store = S.Store ) THEN 'IMEI' ELSE 'None' END AS IMEI"
            End If
            Dim exp As String = ",'' as exp"
            If is_ExpiredUsed = True Then
                exp = ",Case When ISNULL((Select Count(ExpDate)  From TblPurchasePrice as i Where i.SName = S.Barcode and rKey = '" & RegKey &
                  "' and i.Store = S.Store),0) > 0 THEN 'Expired'  Else 'None' END as exp"
            End If

            Dim dt As DataTable
            'If SrvCloud = "f" Then
            Dim jDta As String = "D.u1Name,D.u2Name,D.u3Name,D.u4Name,D.u1Qty As u1Qty,D.u2Qty As u2Qty,D.u3Qty As u3Qty,D.u4Qty As u4Qty,'' As uSaleUnit" & imei & exp
            Dim StQry As String = "Select  ROW_NUMBER() OVER(ORDER BY S.Barcode ASC) AS Row,S.Barcode,S.StockName,S.Catg,ROUND(Qty,5) As Qt,Qty As Qty,S.Reorder,S.Store,S.UName,S.sUName,S.D1,S.D2,S.D3,"
            StQry = StQry & "S.SPrice1,S.SPrice2,S.SPrice3,S.Su2Price1,S.Su2Price2,S.Su2Price3,S.Su3Price1,S.Su3Price2,S.Su3Price3,S.Su4Price1,S.Su4Price2,S.Su4Price3,(S.SPrice1 * Qty) as Sp1Amt,"
            StQry = StQry & "S.FSPrice1,S.FSPrice2,S.FSPrice3,S.FSu2Price1,S.FSu2Price2,S.FSu2Price3,S.FSu3Price1,S.FSu3Price2,S.FSu3Price3,S.FSu4Price1,S.FSu4Price2,S.FSu4Price3," + jDta + " From TblStock As S "
            StQry = StQry + " Left Join TblSaleUnit As D On S.sUName = D.sUName and S.rKey = D.rKey "
            StQry = StQry + v1 + OrdBy
            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            da = New SqlDataAdapter(StQry, conn)
            da.Fill(ds, "E")
            dt = ds.Tables("E")
            'Else
            '    Dim v_ As String = v1.Replace("/", "^")
            '    v_ = v_.Replace("+", "§")
            '    Dim url_ As String = "http://" & SrvIPAddress & ":8090/api/RptPro/RptStock/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & v_ & OrdBy
            '    dt = Api_DtTable(url_)
            'End If
            With Dgv_Stock
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    If chkStockSUnit.Checked = True Then
                        Dgv_Stock.Columns(7).Visible = True
                        For j As Integer = 0 To dt.Rows.Count - 1
                            '"D.u1Name,D.u2Name,D.u3Name,D.u4Name,D.u1Qty,D.u2Qty,D.u3Qty,D.u4Qty,'' As uSaleUnit"
                            With dt.Rows(j)
                                If .Item("StockName").ToString <> "" Then
                                    Dim CalDta As String = Cal_USaleUnit(.Item("Qty"), .Item("u1Name").ToString, .Item("u2Name").ToString, .Item("u3Name").ToString, .Item("u4Name").ToString, .Item("u1Qty"), .Item("u2Qty"), .Item("u3Qty"), .Item("u4Qty"))
                                    .Item("uSaleUnit") = CalDta
                                End If
                            End With
                        Next
                    Else
                        Dgv_Stock.Columns(7).Visible = False
                    End If
                    .AutoGenerateColumns = False
                    .ColumnCount = 39
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "Barcode"
                    .Columns(2).DataPropertyName = "StockName"
                    .Columns(3).DataPropertyName = "Catg"
                    .Columns(4).DataPropertyName = "Store"
                    .Columns(5).DataPropertyName = "Qt"
                    .Columns(6).DataPropertyName = "UName"
                    .Columns(7).DataPropertyName = "uSaleUnit"
                    .Columns(8).DataPropertyName = "Reorder"
                    .Columns(9).DataPropertyName = "sUName"

                    .Columns(10).DataPropertyName = "SPrice1"
                    .Columns(11).DataPropertyName = "Su2Price1"
                    .Columns(12).DataPropertyName = "Su3Price1"
                    .Columns(13).DataPropertyName = "Su4Price1"

                    .Columns(14).DataPropertyName = "D1"
                    .Columns(15).DataPropertyName = "D2"
                    .Columns(16).DataPropertyName = "D3"

                    .Columns(17).DataPropertyName = "SPrice2"
                    .Columns(18).DataPropertyName = "Su2Price2"
                    .Columns(19).DataPropertyName = "Su3Price2"
                    .Columns(20).DataPropertyName = "Su4Price2"

                    .Columns(21).DataPropertyName = "SPrice3"
                    .Columns(22).DataPropertyName = "Su2Price3"
                    .Columns(23).DataPropertyName = "Su3Price3"
                    .Columns(24).DataPropertyName = "Su4Price3"

                    .Columns(25).DataPropertyName = "FSPrice1"
                    .Columns(26).DataPropertyName = "FSu2Price1"
                    .Columns(27).DataPropertyName = "FSu3Price1"
                    .Columns(28).DataPropertyName = "FSu4Price1"

                    .Columns(29).DataPropertyName = "FSPrice2"
                    .Columns(30).DataPropertyName = "FSu2Price2"
                    .Columns(31).DataPropertyName = "FSu3Price2"
                    .Columns(32).DataPropertyName = "FSu4Price2"

                    .Columns(33).DataPropertyName = "FSPrice3"
                    .Columns(34).DataPropertyName = "FSu2Price3"
                    .Columns(35).DataPropertyName = "FSu3Price3"
                    .Columns(36).DataPropertyName = "FSu4Price3"

                    .Columns(37).DataPropertyName = "IMEI"
                    .Columns(38).DataPropertyName = "exp"
                    'IMEI 37
                    'Expired
                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(Qt)", "")
                    Dim r2 As Double = dt.Compute("SUM(Sp1Amt)", "")


                    R("Store") = "Total"
                    R("Qt") = Math.Round(r1, 2)

                    dt.Rows.Add(R)
                    .DataSource = dt ' ds.Tables("E")

                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft9b
                    lblTotalQty.Text = Tp(CStr(r1))
                    lblTotal.Text = Tp(CStr(r2))
                    lblTotalQty.Visible = True
                    Label2.Visible = True
                    Dgv_Stock.Columns(37).Visible = is_ImeiUsed
                    Dgv_Stock.Columns(38).Visible = is_ExpiredUsed
                    If chkStock.Checked = False Then
                        ChkVisi(False)
                    Else
                        ChkVisi(True)
                        Visi_Std()
                    End If
                End If
            End With
            Me.Cursor = Cursors.Arrow
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub
    Private Sub ChkVisi(ByVal Std As Boolean)
        With Dgv_Stock
            For i = 13 + 1 To 35 + 1
                .Columns(i).Visible = Std
            Next
        End With
    End Sub
    Public Sub Visi_Std()
        With Dgv_Stock
            Select Case St_NumSalePrice
                Case 2
                    ' .Columns(1).Visible = False
                    .Columns(15 + 1).Visible = False

                    .Columns(20 + 1).Visible = False
                    .Columns(21 + 1).Visible = False
                    .Columns(22 + 1).Visible = False
                    .Columns(23 + 1).Visible = False
                Case 1
                    For i = 14 + 1 To 23 + 1
                        .Columns(i).Visible = False
                    Next
            End Select

            If Std_Currency <> "" Then
                Select Case St_NumSalePrice
                    Case 2
                        For r As Integer = 32 + 1 To 35 + 1
                            .Columns(r).Visible = False
                        Next
                    Case 1
                        For r As Integer = 28 + 1 To 35 + 1
                            .Columns(r).Visible = False
                        Next
                End Select
            Else
                For r As Integer = 24 + 1 To 35 + 1
                    .Columns(r).Visible = False
                Next
            End If
        End With
    End Sub
    Public Sub ReportPurchase(ByVal dt_f As String, ByVal v1 As String)
        Try
            Dim dt As DataTable
            'If SrvCloud = "f" Then
            'Dim SupName As String = "(Select Top(1) D1.SName from TblSProfile As D1 where D1.AID = S.SID) As SName,"
            '    SupName = SupName & "CASE WHEN expDate IS NULL THEN ''  ELSE CONVERT(VARCHAR(10), ExpDate, 103) END as expDate,"
            '    Dim sq As String = "Select " + SupName + "ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,Barcode,StockName,Store,IDate,VNo,ROUND(Qty,5) As Qty,Price,FPrice,(Qty * Price) as Total,"
            'sq = sq + "(Qty * FPrice) as FTotal,Catg,UName,Remark,CrRate,Ch_sup As Ch_sup from TblPurchase As S " + dt_f + v1 + " and Qty <> 0 Order by AID ASC"

            Dim imei As String = ",'' as IMEI"
            If is_ImeiUsed = True Then
                imei = ",CASE WHEN EXISTS (SELECT 1  FROM TblPurchaseIMEI AS i  WHERE i.Barcode = S.Barcode   AND i.rKey = '" & RegKey & "' 
              AND i.Store = S.Store ) THEN 'IMEI' ELSE 'None' END AS IMEI"
            End If
            'Dim exp As String = ",'' as exp"
            'If is_ExpiredUsed = True Then
            '    exp = ",Case When ISNULL((Select Count(ExpDate)  From TblPurchasePrice as i Where i.SName = S.Barcode and rKey = '" & RegKey &
            '      "' and i.Store = S.Store),0) > 0 THEN 'Expired'  Else 'None' END as exp"
            'End If

            Dim qry As String = "SELECT  (SELECT TOP 1 D1.SName  FROM TblSProfile AS D1  WHERE D1.AID = S.SID) AS SName,CASE   WHEN S.ExpDate IS NULL THEN ''  
ELSE CONVERT(VARCHAR(10), S.ExpDate, 103)  END AS ExpDate,ROW_NUMBER() OVER (ORDER BY S.AID ASC) AS Row,S.Barcode,S.StockName,
S.Store,S.IDate,S.VNo,ROUND(S.Qty, 5) AS Qty,S.Price,S.FPrice,(S.Qty * S.Price) AS Total,(S.Qty * S.FPrice) AS FTotal,S.Catg,S.UName,S.Remark" + imei +
 " FROM TblPurchase AS S " + dt_f + v1 + " AND S.Qty <> 0 ORDER BY S.AID ASC;"
            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            da = New SqlDataAdapter(qry, conn)
            da.Fill(ds, "E")
            dt = ds.Tables("E")
            'Else
            '    Dim dtf As String = dt_f.Replace("/", "^")
            '    Dim v_ As String = v1.Replace("/", "^")
            '    v_ = v_.Replace("+", "§")
            '    Dim url_ As String = "http://" & SrvIPAddress & ":8090/api/RptPro/RptPurchase/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey & "/" & dtf & "/" & v_
            '    dt = Api_DtTable(url_)
            'End If

            With Dgv_Purchase
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 18
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "VNo"
                    .Columns(3).DataPropertyName = "Barcode"
                    .Columns(4).DataPropertyName = "StockName"
                    .Columns(5).DataPropertyName = "Catg"
                    .Columns(6).DataPropertyName = "Qty"
                    .Columns(7).DataPropertyName = "UName"
                    .Columns(8).DataPropertyName = "Price"
                    .Columns(9).DataPropertyName = "FPrice"
                    .Columns(10).DataPropertyName = "Total"
                    .Columns(11).DataPropertyName = "FTotal"

                    .Columns(12).DataPropertyName = "Store"
                    .Columns(13).DataPropertyName = "SName"
                    .Columns(14).DataPropertyName = "CrRate"

                    .Columns(15).DataPropertyName = "expDate"
                    .Columns(15).Visible = is_ExpiredUsed
                    .Columns(16).DataPropertyName = "Remark"
                    .Columns(17).DataPropertyName = "IMEI"
                    .Columns(17).Visible = is_ImeiUsed
                    If Std_Currency <> "" Then
                        .Columns(9).Visible = True
                        .Columns(11).Visible = True
                        .Columns(14).Visible = True
                    Else
                        .Columns(9).Visible = False
                        .Columns(11).Visible = False
                        .Columns(14).Visible = False
                    End If
                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(Qty)", "")
                    Dim r2 As Double = dt.Compute("SUM(Total)", "")
                    R("Catg") = "Total"
                    R("Qty") = r1
                    R("Total") = r2
                    Dim r3 As Double = dt.Compute("SUM(FTotal)", "")
                    R("FTotal") = r3
                    dt.Rows.Add(R)
                    .DataSource = dt ' ds.Tables("E")
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft9b
                    lblTotalQty.Visible = True
                    Label2.Visible = True
                    lblTotalQty.Text = Tp(CStr(r1))
                    lblTotal.Text = Tp(CStr(r2))
                    lblBalanceC.Text = Tp(CStr(r3))
                    'UCRptExcelPrint.U.txtRptType.Text = "Purchase"
                End If
            End With
            Me.Cursor = Cursors.Arrow
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub
    Public Sub ReportSell_BSelItm(ByVal dt_f As String, ByVal v1 As String, ByVal Ord As String)
        Try
            Dim dt As DataTable
            'If SrvCloud = "f" Then

            Dim sq As String = "Select ROW_NUMBER() OVER(ORDER BY Sum(Qty) ASC) AS Row,Max(Barcode) As Barcode,Store,Max(StockName) As StockName,"
            sq = sq + "Max(sUName) As sUName,Max(Catg) As Catg,Max(UName) As UName,Sum(pQty) As Qty,Sum((Price - Discount) *  (Qty)) as Amt,'' as suQty  From TblSale "
            sq = sq + dt_f + v1 + " And (Barcode Is Not NULL) And (Barcode <> '') and Qty <> 0  Group By Barcode,Store"
            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            da = New SqlDataAdapter(sq, conn)
            da.Fill(ds, "E")
            dt = ds.Tables("E")
            'Else
            '    Dim v_ As String = v1.Replace("/", "^")
            '    v_ = v_.Replace("+", "§")
            '    Dim dtf As String = dt_f.Replace("/", "^")
            '    Dim url_ As String = "http://" & SrvIPAddress & ":8090/api/RptPro/RptSale_BSelItm/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & dtf & "/" & v_
            '    dt = Api_DtTable(url_)
            'End If
            With Dgv_SaleBSelling
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 7
                    For j As Integer = 0 To dt.Rows.Count - 1
                        With dt.Rows(j)
                            Dim CalDta As String = Cal_USaleUnit_Sqlite(.Item("Qty"), .Item("sUName").ToString)
                            .Item("suQty") = CalDta
                        End With
                    Next

                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "Barcode"
                    .Columns(2).DataPropertyName = "StockName"
                    .Columns(3).DataPropertyName = "Catg"
                    .Columns(4).DataPropertyName = "Qty"
                    .Columns(5).DataPropertyName = "UName"
                    .Columns(6).DataPropertyName = "Store"

                    dt.DefaultView.Sort = Ord
                    .DataSource = dt 'ds.Tables("E")
                    Dim r1 As Double = dt.Compute("SUM(Qty)", "")
                    Dim r2 As Double = dt.Compute("SUM(Amt)", "")

                    For P As Integer = 0 To .Rows.Count - 1
                        .Rows(P).Cells(0).Value = P + 1
                    Next

                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft9b
                    lblTotalQty.Text = CStr(r1)
                    lblTotalQty.Visible = False
                    Label2.Visible = False
                    lblTotal.Text = CStr(r2)
                End If
            End With
            Me.Cursor = Cursors.Arrow
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub
    Public Sub ReportSell(ByVal dt_f As String, ByVal v1 As String)
        Try
            Dim dt As DataTable
            'If SrvCloud = "f" Then
            Dim a_ As String = "(Case When isFOC = 1 Then ' #(FOC)' else '' END)) as StockName"
            Dim foc As String = "(Case When isFOC = 1 Then (Price * Qty) else 0 END) as FOC"
            Dim Stro As String = "CASE WHEN Barcode != '' THEN duPriceName  ELSE '' END as duPName,"
            'Dim gp As String = "CASE WHEN Qty > 0  THEN ((Qty * Price) - ((Qty * Discount) + (pQty * PPrice)))  ELSE 0 END as gProfit,"
            Dim SupName As String = "((Select Top(1) D1.CName from TblCProfile As D1 where D1.AID = S.CID) + ', ' + Town + ',' + Division) As CName,Counter,Cashier,"
            Dim sq As String = "Select " + Stro + SupName + "ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,Barcode,(StockName + " & a_ & "," &
                    "Store,IDate,VNo,Qty,Price,ROUND((Qty * ((Price + Tax) - Discount)),2) as Total,dQty,ROUND((Qty * Discount),2)" &
                    " as DisTotal,ROUND((Qty * Tax),2) as TaxTotal,Catg,SaleType,CONVERT(VARCHAR(10), ExpDate, 103) AS ExpDate," &
                 "Staff," & foc & " from TblSale As S " + dt_f + v1 + " and Qty <> 0  Order By AID ASC"
            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            da = New SqlDataAdapter(sq, conn)
            da.Fill(ds, "E")
            dt = ds.Tables("E")
            'Else
            '    Dim v_ As String = v1.Replace("/", "^")
            '    v_ = v_.Replace("+", "§")
            '    Dim dtf As String = dt_f.Replace("/", "^")
            '    Dim url_ As String = "http://" & SrvIPAddress & ":8090/api/RptPro/RptSale/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey & "/" & dtf & "/" & v_
            '    dt = Api_DtTable(url_)
            'End If

            With Dgv_Sale
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 20
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "VNo"
                    .Columns(3).DataPropertyName = "Barcode"
                    .Columns(4).DataPropertyName = "StockName"
                    .Columns(5).DataPropertyName = "Catg"
                    .Columns(6).DataPropertyName = "dQty"
                    .Columns(7).DataPropertyName = "duPName"
                    .Columns(8).DataPropertyName = "Price"
                    .Columns(9).DataPropertyName = "DisTotal"
                    .Columns(10).DataPropertyName = "TaxTotal"
                    .Columns(11).DataPropertyName = "Total"
                    .Columns(12).DataPropertyName = "FOC"
                    .Columns(13).DataPropertyName = "ExpDate"
                    .Columns(14).DataPropertyName = "SaleType"
                    .Columns(15).DataPropertyName = "Store"
                    .Columns(16).DataPropertyName = "CName"
                    .Columns(17).DataPropertyName = "Counter"
                    .Columns(18).DataPropertyName = "Cashier"
                    .Columns(19).DataPropertyName = "Staff"
                    'Refund Amount တွေ ဖေါ်ပြပေးရန်လို
                    .Columns(10).Visible = is_TaxInclude
                    .Columns(12).Visible = is_SaleFocUsed
                    .Columns(13).Visible = is_ExpiredUsed
                    Dim R As DataRow = dt.NewRow
                    Dim r2 As Double = dt.Compute("SUM(Total)", "")
                    Dim r3 As Double = dt.Compute("SUM(DisTotal)", "")
                    Dim tx As Double = dt.Compute("SUM(TaxTotal)", "")
                    Dim fo As Double = dt.Compute("SUM(FOC)", "")
                    R("Catg") = "Total"
                    R("Total") = r2 - fo
                    R("DisTotal") = r3
                    R("TaxTotal") = tx
                    R("FOC") = fo
                    dt.Rows.Add(R)
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft9b
                    lblTotalQty.Visible = False
                    Label2.Visible = False
                    lblTotal.Text = Tp(CStr(r2))

                End If
            End With
            Me.Cursor = Cursors.Arrow
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub

    'Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
    '    If l_RptSP <> "" Then NavigateWebURL(l_RptSP, l_Browser)
    'End Sub
    Private Sub cboSType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboSType.SelectedIndexChanged
        StypeIndChange()
    End Sub
    Private Sub StypeIndChange()
        dgvFalse()
        Select Case cboSType.SelectedIndex
            Case 0
                Dgv_Sale.Visible = True
                Dim sys As Integer = cboDoType.FindString("လက်ငင်းအရောင်း")
                If sys <= 0 Then cboDoType.Items.Add("လက်ငင်းအရောင်း")
                Dim ggg As Integer = cboDoType.FindString("အကြွေးအရောင်း")
                If ggg <= 0 Then cboDoType.Items.Add("အကြွေးအရောင်း")
            Case 1
                Dgv_Sale2.Visible = True
            Case 2
                Dgv_Sale3.Visible = True
            Case 3
                Dgv_Sale4.Visible = True
        End Select
        If cboSType.SelectedIndex <> 0 Then
            Dim sys As Integer = cboDoType.FindString("လက်ငင်းအရောင်း")
            If sys > 0 Then
                cboDoType.Items.RemoveAt(sys)
            End If
            Dim ggg As Integer = cboDoType.FindString("အကြွေးအရောင်း")
            If ggg > 0 Then
                cboDoType.Items.RemoveAt(ggg)
            End If
        End If
    End Sub
    Private Sub dgvFalse()
        Dgv_Sale.Visible = False
        Dgv_Sale3.Visible = False
        Dgv_Sale4.Visible = False
        Dgv_Sale2.Visible = False
    End Sub
    Public Sub ReportSell_2(ByVal dt_f As String, ByVal v1 As String)
        Try

            'Dim qy As String = "Select ROUND(SUM(Qty * Discount), 2) AS DisTotal,ROUND(SUM(Qty * Tax), 2) AS TaxTotal," &
            '    "(Case When isFOC = 1 Then ROUND(SUM(Price * Qty),2) else 0 END) as FOC," &
            '    "ROUND(SUM(Qty * ((Price + Tax) - Discount)), 2) AS Total,VNo From TblSale As S " + dt_f + v1 + " and Qty <> 0 and isReturn = 0 Group By VNo,rKey"

            'Dim IDate, Store, CName

            Dim CName As String = "ISNULL((Select Top(1) CName From TblCProfile AS J Where j.rKey = S.rKey and J.AID = MIN(S.CID)),'') as CName,"
            Dim fixed As String = "SELECT  ROW_NUMBER() OVER(ORDER BY S.VNo ASC) AS Row," & CName & "MIN(IDate) AS IDate, MIN(Store) AS Store," &
                "SUM(CASE WHEN isFOC = 1 THEN ROUND(Price * Qty, 2) ELSE 0 END) AS FOC,ROUND(SUM(Qty * Discount), 2) AS DisTotal,
    ROUND(SUM(Qty * Tax), 2) AS TaxTotal,ROUND(SUM(Qty * (Price + Tax - Discount)), 2) AS Total,VNo FROM TblSale AS S WHERE Qty <> 0 AND isReturn = 0 GROUP BY VNo,rKey;"

            Dim dt As DataTable
            '            Dim foc As String = "(Case When isFOC = 1 Then ROUND(SUM(Price * Qty),2) else 0 END) as FOC,"
            '            Dim qry As String = "WITH SaleSummary AS (SELECT VNo,MAX(AID) AS MaxAID,SUM(pQty) AS Qty,ROUND(SUM(Qty * ((Price + Tax) - Discount)), 2) AS Total," & foc &
            '        "ROUND(SUM(Qty * Discount), 2) AS DisTotal,ROUND(SUM(Qty * Tax), 2) AS TaxTotal  FROM TblSale AS S " + dt_f + v1 + " AND Qty <> 0 GROUP BY VNo)
            'SELECT (SELECT TOP 1 D.IDate FROM TblSale AS D WHERE D.VNo = S.VNo) AS IDate,(SELECT TOP 1 D.Store FROM TblSale AS D WHERE D.VNo = S.VNo) AS Store,
            '    ISNULL((SELECT TOP 1 P.CName FROM TblCProfile AS P WHERE P.AID = (SELECT TOP 1 D.CID FROM TblSale AS D WHERE D.VNo = S.VNo)),'') AS CName,
            '(SELECT TOP 1 D.Staff FROM TblSale AS D WHERE D.VNo = S.VNo) AS Staff,ROW_NUMBER() OVER (ORDER BY S.MaxAID ASC) AS Row,S.VNo,S.Qty,S.Total,S.DisTotal,S.TaxTotal,S.FOC
            'FROM SaleSummary AS S ORDER BY S.MaxAID ASC;"
            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            da = New SqlDataAdapter(fixed, conn)
            da.Fill(ds, "E")
            dt = ds.Tables("E")
            'Else
            'Dim a_ As String = "(Case When isFOC = 1 Then ' #(FOC)' else '' END)) as StockName"
            'Dim foc As String = "(Case When isFOC = 1 Then (Price * Qty) else 0 END) as FOC"
            'Dim Stro As String = "CASE WHEN Barcode != '' THEN duPriceName  ELSE '' END as duPName,"
            'Dim SupName As String = "((Select Top(1) D1.CName from TblCProfile As D1 where D1.AID = S.CID) + ', ' + Town + ',' + Division) As CName,Counter,Cashier,"
            'Dim sq As String = "Select " + Stro + SupName + "ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,Barcode,(StockName + " & a_ & "," &
            '        "Store,IDate,VNo,Qty,Price,ROUND((Qty * ((Price + Tax) - Discount)),2) as Total,dQty,ROUND((Qty * Discount),2)" &
            '        " as DisTotal,ROUND((Qty * Tax),2) as TaxTotal,Catg,SaleType,CONVERT(VARCHAR(10), ExpDate, 103) AS ExpDate," &
            '     "Staff," & foc & " from TblSale As S " + dt_f + v1 + " and Qty <> 0  Order By AID ASC"

            '    Dim v_ As String = v1.Replace("/", "^")
            '    v_ = v_.Replace("+", "§")
            '    Dim dtf As String = dt_f.Replace("/", "^")
            '    Dim url_ As String = "http://" & SrvIPAddress & ":8090/api/RptPro/RptSale3/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey & "/" & dtf & "/" & v_
            '    dt = Api_DtTable(url_)
            'End If

            With Dgv_Sale2
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 9
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "VNo"
                    .Columns(3).DataPropertyName = "DisTotal"
                    .Columns(4).DataPropertyName = "TaxTotal"
                    .Columns(5).DataPropertyName = "Total"
                    .Columns(6).DataPropertyName = "FOC"
                    .Columns(7).DataPropertyName = "Store"
                    .Columns(8).DataPropertyName = "CName"

                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(TaxTotal)", "")
                    Dim r2 As Double = dt.Compute("SUM(Total)", "")
                    Dim r3 As Double = dt.Compute("SUM(DisTotal)", "")
                    Dim r4 As Double = dt.Compute("SUM(FOC)", "")
                    R("VNo") = "Total"
                    R("TaxTotal") = r1
                    R("Total") = r2
                    R("DisTotal") = r3
                    R("FOC") = r4

                    dt.Rows.Add(R)
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft9b

                    lblTotalQty.Visible = False
                    Label2.Visible = False
                    lblTotal.Text = Tp(CStr(r2))
                End If
            End With
            Me.Cursor = Cursors.Arrow
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub
    Public Sub ReportSell_3(ByVal dt_f As String, ByVal v1 As String)
        Try
            Dim All_Total As Double = 0
            Dim All_Tax As Double = 0
            Dim All_Disc As Double = 0
            Dim All_FOC As Double = 0
            Dim dt As DataTable
            Dim a_ As String = "(Case When isFOC = 1 Then ' #(FOC)' else '' END)) as StockName"
            Dim foc As String = "(Case When isFOC = 1 Then ROUND(Price * Qty,2) else 0 END) as FOC,"
            Dim qry As String = "SELECT " & foc & "ISNULL((SELECT TOP 1 D1.CName FROM TblCProfile AS D1 WHERE D1.AID = S.CID),'') AS CName," &
                "ROW_NUMBER() OVER (ORDER BY S.AID ASC) AS Row,Barcode,(StockName + " & a_ & ",Store,CONVERT(VARCHAR(10), IDate, 103) AS IDate,VNo,dQty,Qty," &
                "ROUND(Price, 2) AS Price,ROUND(Qty * ((Price + Tax) - Discount), 2) AS Total,ROUND(Qty * Discount, 2) AS DisTotal,ROUND(Qty * Tax, 2) AS TaxTotal,
    Catg,duPriceName FROM TblSale AS S " + dt_f + v1 + " AND Qty <> 0 ORDER BY S.AID ASC;"
            ',SaleType,Staff,Counter,Cashier
            Dim da As SqlDataAdapter
            Dim ds1 As New DataSet
            da = New SqlDataAdapter(qry, conn)
            da.Fill(ds1, "F")
            dt = ds1.Tables("F")
            'Else
            '    Dim v_ As String = v1.Replace("/", "^")
            '    v_ = v_.Replace("+", "§")
            '    Dim dtf As String = dt_f.Replace("/", "^")
            '    Dim url_ As String = "http://" & SrvIPAddress & ":8090/api/RptPro/RptSale4/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey & "/" & dtf & "/" & v_
            '    dt = Api_DtTable(url_)
            'End If
            With Dgv_Sale3
                Dgv_Sale3.Columns(6).Visible = True
                .Rows.Clear()
                If dt.Rows().Count > 0 Then
                    Dim Chk_VID As String = dt.Rows(0).Item("VNo").ToString
                    Dim Loop_Total As Double = 0
                    Dim Loop_Disc As Double = 0
                    Dim Loop_Tax As Double = 0
                    Dim Loop_Foc As Double = 0
                    Dim i As Integer = .Rows.Count '- 1
                    For j As Integer = 0 To dt.Rows().Count - 1
                        Dim Temp_Tot As Double = dt.Rows(j).Item("Total")
                        Dim Temp_Disc As Double = dt.Rows(j).Item("DisTotal")
                        Dim Temp_Tax As Double = dt.Rows(j).Item("TaxTotal")
                        Dim Temp_Foc As Double = dt.Rows(j).Item("FOC")
                        If Chk_VID <> dt.Rows(j).Item("VNo").ToString Then
                            .Rows.Add()
                            .Rows(i).Cells(5).Value = "Total"
                            .Rows(i).Cells(9).Value = Loop_Disc
                            .Rows(i).Cells(10).Value = Loop_Tax
                            .Rows(i).Cells(11).Value = Loop_Total
                            .Rows(i).Cells(12).Value = Loop_Foc
                            .Rows(i).DefaultCellStyle.BackColor = Color.LightBlue
                            i += 1
                            Loop_Disc = Temp_Disc
                            Loop_Total = Temp_Tot
                            Loop_Tax = Temp_Tax
                            Loop_Foc = Temp_Foc
                        Else
                            Loop_Disc += Temp_Disc
                            Loop_Total += Temp_Tot
                            Loop_Tax += Temp_Tax
                            Loop_Foc += Temp_Foc
                        End If
                        .Rows.Add()
                        .Rows(i).Cells(0).Value = j + 1
                        .Rows(i).Cells(1).Value = dt.Rows(j).Item("IDate")
                        .Rows(i).Cells(2).Value = dt.Rows(j).Item("VNo").ToString
                        .Rows(i).Cells(3).Value = dt.Rows(j).Item("Barcode").ToString
                        .Rows(i).Cells(4).Value = dt.Rows(j).Item("StockName").ToString
                        .Rows(i).Cells(5).Value = dt.Rows(j).Item("Catg").ToString
                        .Rows(i).Cells(6).Value = dt.Rows(j).Item("dQty")
                        .Rows(i).Cells(7).Value = dt.Rows(j).Item("duPriceName").ToString
                        .Rows(i).Cells(8).Value = dt.Rows(j).Item("Price")
                        .Rows(i).Cells(9).Value = Temp_Disc
                        .Rows(i).Cells(10).Value = Temp_Tax
                        .Rows(i).Cells(11).Value = Temp_Tot
                        .Rows(i).Cells(12).Value = Temp_Foc
                        .Rows(i).Cells(13).Value = dt.Rows(j).Item("Store").ToString
                        .Rows(i).Cells(14).Value = dt.Rows(j).Item("CName").ToString
                        '.Rows(i).Cells(13).Value = dt.Rows(j).Item("Counter").ToString
                        '.Rows(i).Cells(14).Value = dt.Rows(j).Item("Cashier").ToString
                        '.Rows(i).Cells(15).Value = dt.Rows(j).Item("Staff").ToString

                        All_Total += Temp_Tot
                        All_Tax += Temp_Tax
                        All_FOC += Temp_Foc
                        All_Disc += Temp_Disc
                        i = i + 1
                        Chk_VID = dt.Rows(j).Item("VNo").ToString
                    Next
                    .Rows.Add()
                    .Rows(i).Cells(5).Value = "Total"
                    .Rows(i).Cells(9).Value = Loop_Disc
                    .Rows(i).Cells(10).Value = Loop_Tax
                    .Rows(i).Cells(11).Value = Loop_Total
                    .Rows(i).Cells(12).Value = Loop_Foc
                    .Rows(i).DefaultCellStyle.BackColor = Color.LightBlue
                    i += 1
                    .Rows.Add()
                    .Rows(i).Cells(5).Value = "All Total"
                    .Rows(i).Cells(9).Value = All_Disc
                    .Rows(i).Cells(10).Value = All_Tax
                    .Rows(i).Cells(11).Value = All_Total
                    .Rows(i).Cells(12).Value = All_FOC
                    .Rows(i).DefaultCellStyle.BackColor = Color.LightGreen
                End If
                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
            End With
            Me.Cursor = Cursors.Arrow
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub
    Public Sub ReportSell_4(ByVal dt_f As String, ByVal v1 As String)
        Try
            Dim dt As DataTable

            Dim foc As String = "(Case When isFOC = 1 Then ROUND(SUM(S.Price * S.Qty),2) else 0 END) as FOC,"
            Dim qry As String = "SELECT  (SELECT TOP 1 D1.sUName   FROM TblSale AS D1  WHERE D1.Barcode = S.Barcode AND D1.Store = S.Store  ORDER BY AID DESC) AS sUName,
CASE WHEN S.Barcode != '' THEN (SELECT TOP 1 D1.Qty FROM TblStock AS D1  WHERE D1.Barcode = S.Barcode AND D1.Store = S.Store) ELSE '0' END AS SQty,
CASE  WHEN S.Barcode != '' THEN  (SELECT TOP 1 D1.StockName  FROM TblSale AS D1   WHERE D1.Barcode = S.Barcode AND D1.Store = S.Store  ORDER BY AID DESC)  ELSE 'Services'  END AS SName,
(SELECT TOP 1 D1.Catg  FROM TblSale AS D1  WHERE D1.Barcode = S.Barcode AND D1.Store = S.Store  ORDER BY AID DESC) AS Cg,
ROW_NUMBER() OVER (ORDER BY S.Barcode ASC) AS Row,S.Barcode, S.Store,SUM(S.pQty) AS Qty,ROUND(SUM(S.Qty * ((S.Price + S.Tax) - S.Discount)), 2) AS Total,
 ROUND(SUM(S.Qty * S.Tax), 2) AS TaxTotal,ROUND(SUM(S.Qty * S.Discount), 2) AS DisTotal," & foc & "'' AS SaleQty,'' AS StockQty FROM TblSale AS S " + dt_f + v1 + " AND S.Qty <> 0 GROUP BY   S.Barcode,S.Store"

            Dim Optz As String = "SELECT  su.sUName,ISNULL(st.Qty, 0) AS SQty,
    ISNULL(sname.StockName, 'Services') AS SName,
    sname.Catg AS Cg,
    ROW_NUMBER() OVER (ORDER BY S.Barcode ASC) AS Row,
    S.Barcode, 
    S.Store,
    SUM(S.pQty) AS Qty,
    ROUND(SUM(S.Qty * ((S.Price + S.Tax) - S.Discount)), 2) AS Total,
    ROUND(SUM(S.Qty * S.Tax), 2) AS TaxTotal,
    ROUND(SUM(S.Qty * S.Discount), 2) AS DisTotal,
    SUM(CASE WHEN S.isFOC = 1 THEN ROUND(S.Price * S.Qty, 2) ELSE 0 END) AS FOC,
    '' AS SaleQty,
    '' AS StockQty
FROM TblSale AS S
OUTER APPLY (
    SELECT TOP 1 D1.sUName
    FROM TblSale AS D1  
    WHERE D1.Barcode = S.Barcode AND D1.Store = S.Store  
    ORDER BY D1.AID DESC
) su
OUTER APPLY (
    SELECT TOP 1 D1.StockName, D1.Catg
    FROM TblSale AS D1  
    WHERE D1.Barcode = S.Barcode AND D1.Store = S.Store  
    ORDER BY D1.AID DESC
) sname
LEFT JOIN TblStock st 
    ON st.Barcode = S.Barcode 
   AND st.Store = S.Store
" + dt_f + v1 + "   AND S.Qty <> 0
GROUP BY S.Barcode, S.Store, su.sUName, st.Qty, sname.StockName, sname.Catg
ORDER BY S.Barcode ASC;"
            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            da = New SqlDataAdapter(Optz, conn)
            da.Fill(ds, "E")
            dt = ds.Tables("E")
            'Else
            '    Dim v_ As String = v1.Replace("/", "^")
            '    v_ = v_.Replace("+", "§")
            '    Dim dtf As String = dt_f.Replace("/", "^")
            '    Dim url_ As String = "http://" & SrvIPAddress & ":8090/api/RptPro/RptSale5/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey & "/" & dtf & "/" & v_
            '    dt = Api_DtTable(url_)
            'End If

            With Dgv_Sale4
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 11
                    For j As Integer = 0 To dt.Rows.Count - 1
                        With dt.Rows(j)
                            Dim CalDta As String = Cal_USaleUnit_Sqlite(.Item("Qty"), .Item("sUName").ToString) ', .Item("u2Name").ToString, .Item("u3Name").ToString, .Item("u4Name").ToString, .Item("u1Qty"), .Item("u2Qty"), .Item("u3Qty"), .Item("u4Qty"))
                            .Item("SaleQty") = CalDta
                            Dim CalDta_2 As String = Cal_USaleUnit_Sqlite(.Item("SQty"), .Item("sUName").ToString) ', .Item("u2Name").ToString, .Item("u3Name").ToString, .Item("u4Name").ToString, .Item("u1Qty"), .Item("u2Qty"), .Item("u3Qty"), .Item("u4Qty"))
                            .Item("StockQty") = CalDta_2
                            '   End If
                        End With
                    Next
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "Barcode"
                    .Columns(2).DataPropertyName = "SName"
                    .Columns(3).DataPropertyName = "Cg"
                    .Columns(4).DataPropertyName = "SaleQty"
                    .Columns(5).DataPropertyName = "DisTotal"
                    .Columns(6).DataPropertyName = "TaxTotal"
                    .Columns(7).DataPropertyName = "Total"
                    .Columns(8).DataPropertyName = "FOC"
                    .Columns(9).DataPropertyName = "Store"
                    .Columns(10).DataPropertyName = "StockQty"
                    'Counter,Cashier
                    Dim R As DataRow = dt.NewRow
                    Dim r2 As Double = dt.Compute("SUM(Total)", "")
                    Dim r3 As Double = dt.Compute("SUM(DisTotal)", "")
                    Dim r4 As Double = dt.Compute("SUM(TaxTotal)", "")
                    Dim r5 As Double = dt.Compute("SUM(FOC)", "")
                    R("Cg") = "Total"
                    R("Total") = r2
                    R("DisTotal") = r3
                    R("TaxTotal") = r4
                    R("FOC") = r5
                    dt.Rows.Add(R)
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft9b
                    lblTotal.Text = Tp(CStr(r2))
                    lblTotalQty.Visible = False
                    Label2.Visible = False
                End If
            End With
            Me.Cursor = Cursors.Arrow
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub


    Public Sub AddCombo_Stock_Expire()
        cboDoType.Items.Clear()
        cboDoType.Items.Add("")
        cboDoType.Items.Add("Barcode")
    End Sub

    Private Sub cboRptType_DropDownClosed(sender As Object, e As EventArgs) Handles cboRptType.DropDownClosed
        Select Case cboRptType.Text
            Case "အရောင်းစာရင်း"
                If pb_SP_S = 0 Then
                    MsgBox("Not Allowed!")
                    Exit Sub
                End If
                chkStock.Visible = False
                chkStockSUnit.Visible = False
                cboSType.Visible = True
                cboSType.SelectedIndex = 0

                DoSle = "Sale"
                IniClr()

                Dgv_Sale.Visible = True
                AddCombo()
                StLblVisi(True)
                DGVSale.Visible = True
                lblTotalQty.Text = "0"
                lblTotal.Text = "0"
                lbl_CAmt(False)
            Case "အဝယ်စာရင်း"
                If pb_SP_P = 0 Then
                    MsgBox("Not Allowed!")
                    Exit Sub
                End If
                chkStock.Visible = False
                chkStockSUnit.Visible = False
                cboSType.Visible = False
                DoSle = "Purchase"
                IniClr()

                Dgv_Purchase.Visible = True
                AddCombo_Purchase()
                StLblVisi(True)
                DGVPurchase.Visible = True
                lblTotalQty.Text = "0"
                lblTotal.Text = "0"
                lblBalanceC.Text = "0"
                lbl_CAmt(True)
            Case "လက်ကျန်စာရင်း"
                If pb_SP_St = 0 Then
                    MsgBox("Not Allowed!")
                    Exit Sub
                End If
                cboSType.Visible = False
                DoSle = "Stock"
                IniClr()

                Dgv_Stock.Visible = True
                chkStock.Visible = True
                chkStockSUnit.Visible = True
                AddCombo_Stock()
                StLblVisi(False)
                DGVStock.Visible = True
                lblTotalQty.Text = "0"
                lblTotal.Text = "0"
                lbl_CAmt(False)
            Case "Expired Stock"
                'If pb_SP_St = 0 Then
                '    MsgBox("Not Allowed!")
                '    Exit Sub
                'End If
                cboSType.Visible = False
                DoSle = "Expire"
                IniClr()

                Dgv_Expired.Visible = True
                chkStock.Visible = False
                'btnExpired.Visible = True
                chkStockSUnit.Visible = False
                AddCombo_Stock_Expire()
                StLblVisi(False)
                lblTotalQty.Text = "0"
                lblTotal.Text = "0"
                lbl_CAmt(False)
                PnlExpired.Visible = True
        End Select

    End Sub
    Private Sub cboDoType_DropDownClosed(sender As Object, e As EventArgs) Handles cboDoType.DropDownClosed
        If DoSle = "Sale" Then
            cboSType.Visible = False
            If cboDoType.Text = "အရောင်းအကောင်းဆုံးပစ္စည်းများ" Or cboDoType.Text = "အရောင်းထိုင်းသောပစ္စည်းများ" Or cboDoType.Text = "အမြတ်အများဆုံးပစ္စည်းစာရင်း" Then
                Dgv_SaleBSelling.Visible = True
                'Dgv_Sale.Visible = False
                DGVSaleBSelling.Visible = True
                Dgv_Deli.Visible = False
                dgvFalse()
                cboSearch.Visible = True
            ElseIf cboDoType.Text = "Deli" Then
                dgvFalse()
                Dgv_Deli.Visible = True
                pnlDeli.Visible = True
                cboSearch.Visible = False
            Else
                Dgv_Deli.Visible = False
                Dgv_SaleBSelling.Visible = False
                DGVSaleBSelling.Visible = False
                StypeIndChange()
                cboSearch.Visible = True
                cboSType.Visible = True
            End If
        Else
            Dgv_SaleBSelling.Visible = False
            'Dgv_Sale.Visible = False
            DGVSaleBSelling.Visible = False
            'DGVSale.Visible = False
            dgvFalse()

        End If
    End Sub
    Private Sub CboDeliDoType_DropDownClosed(sender As Object, e As EventArgs) Handles CboDeliDoType.DropDownClosed
        Select Case CboDeliDoType.Text
            Case "Deli Name"
                cboDeliSearch.Visible = True
                Dim bTable As DataTable = Get_DeliOff()
                Dim Rd As DataRow = bTable.NewRow
                Rd("DName") = ""
                bTable.Rows.InsertAt(Rd, 0)
                cboDeliSearch.DataSource = bTable
                cboDeliSearch.DisplayMember = "DName"
            Case "Delivery Men"
                cboDeliSearch.Visible = True
                Dim bTable As DataTable = Get_DeliManOffAll()
                Dim R As DataRow = bTable.NewRow
                R("MName") = ""
                bTable.Rows.InsertAt(R, 0)
                cboDeliSearch.DataSource = bTable
                cboDeliSearch.DisplayMember = "MName"
            Case "Picked Deli"
                cboDeliSearch.Visible = False
            Case "unPick Deli"
                cboDeliSearch.Visible = False
        End Select
        'Deli Name
        '        Delivery Men
        'Pick Deli
        'unPick Deli
    End Sub

    Private Sub PicrSDate_Click(sender As Object, e As EventArgs) Handles PicrSDate.Click

    End Sub
End Class

