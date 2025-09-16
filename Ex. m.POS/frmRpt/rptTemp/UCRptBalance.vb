Imports System.Data.SqlClient
Imports System.Data.SQLite
Public Class UCRptBalance
    Public Shared U As UCRptBalance
    Public Shared Dgv_Balance As DataGridView
    Public Shared Dgv_Rpt As DataGridView
    Public Shared Dgv_Dset As DataGridView
    Public Shared lbl_Profit As Label
    Public DoSle As String
    Private _toolTip As New ToolTip()
    Dim img_entr As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\enter_img.png")
    Dim img_Cldr As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\calender.png")
    Private Sub ToolTpLoad()
        _toolTip.Active = True
        _toolTip.AutoPopDelay = 5000
        _toolTip.IsBalloon = True
        _toolTip.InitialDelay = 100
        _toolTip.ToolTipIcon = ToolTipIcon.Info
        _toolTip.SetToolTip(cboStore, "ဆိုင်ဖြင့်ခွဲရှာလျင် ကုန်သွင်းသူ / ဖေါက်သည်များ၏ စာရင်းဖွင့်လက်ကျန်ငွေကို ထည့်သွင်းတွက်ချက်ပေးမည်မဟုတ်ပါ။")
        '_toolTip.SetToolTip(txtItDiscount, "Discount % or amount, rate.")
    End Sub
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub LoadIni()
        ToolTpLoad()

        cboStore.DataSource = Store_Table
        cboStore.DisplayMember = "Store"

        'DesignDGV(DgvRpt)
        Dgv_Rpt = Me.DgvRpt
        Dgv_Rpt.Location = New Point(1, 168)
        Dgv_Rpt.Width = 1091
        Dgv_Rpt.Height = 443

        Dgv_Dset = Me.DgvDset
        Dgv_Dset.Location = New Point(1, 168)
        Dgv_Dset.Width = 1091
        Dgv_Dset.Height = 443
    End Sub
    Public Sub IniClr()
        Dgv_Balance.Visible = False
        PnlProfitLoss.Visible = False
        Dgv_Rpt.Visible = False
        Dgv_Dset.Visible = False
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
    Private Sub UCRptBalance_Load(sender As Object, e As EventArgs) Handles Me.Load
        Button4.BackgroundImage = img_entr
        PictureBox4.BackgroundImage = img_Cldr
        PictureBox2.BackgroundImage = img_Cldr

        DesignDGV(DgvBalance)
        Dgv_Balance = Me.DgvBalance

        DesignDGV(DgvDset)
        Dgv_Dset = Me.DgvDset
        Dgv_Dset.Location = New Point(1, 168)
        Dgv_Dset.Width = 1091
        Dgv_Dset.Height = 443

        lbl_Profit = Me.lblProfit
        Dgv_Balance.Location = New Point(1, 168)
        Dgv_Balance.Width = 1091
        Dgv_Balance.Height = 443

        DesignDGV(DgvRpt)
        Dgv_Rpt = Me.DgvRpt
        Dgv_Rpt.Location = New Point(1, 168)
        Dgv_Rpt.Width = 1091
        Dgv_Rpt.Height = 443
    End Sub

    Private Sub btnProfit_Click(sender As Object, e As EventArgs)
        If pb_PL_PL = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        UCRptOut.U.Do_Dgv = "Profit"
        IniClr()
        DoSle = "Profit"
        PnlProfitLoss.Visible = True
        'btnProfit.BackColor = Sl_MainLeft
        'btnProfit.ForeColor = Color.White
        'Std_Visi(False)
        'Button1.Visible = True
    End Sub

    Private Sub btnBalance_Click(sender As Object, e As EventArgs)
        If pb_PL_BL = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        UCRptOut.U.Do_Dgv = "Balance"
        IniClr()
        DoSle = "Balance"
        Dgv_Balance.Visible = True
        'btnBalance.BackColor = Sl_MainLeft
        'btnBalance.ForeColor = Color.White
        'Std_Visi(True)
        'Button1.Visible = False
    End Sub

    Private Sub AddDgvProfit()
        Dim r_dt As DataTable = New DataTable()
        r_dt.Columns.AddRange(New DataColumn() {New DataColumn("No", GetType(Integer)), New DataColumn("Abt", GetType(String)), New DataColumn("Amt", GetType(Double)), New DataColumn("Store", GetType(String))})
        Dim R As DataRow '= r_dt.NewRow()

        R = r_dt.NewRow()
        r_dt.Rows.Add(AdDtRow(R, 1, Label2.Text, txtSellAmt.Text, cboStore.Text))

        R = r_dt.NewRow()
        r_dt.Rows.Add(AdDtRow(R, 2, Label6.Text, txtCOGS.Text, cboStore.Text))

        R = r_dt.NewRow()
        r_dt.Rows.Add(AdDtRow(R, 3, Label9.Text, txtGp.Text, cboStore.Text))

        R = r_dt.NewRow()
        r_dt.Rows.Add(AdDtRow(R, 4, Label13.Text, txtExpense.Text, cboStore.Text))

        R = r_dt.NewRow()
        r_dt.Rows.Add(AdDtRow(R, 5, Label15.Text, txtFix.Text, cboStore.Text))

        R = r_dt.NewRow()
        r_dt.Rows.Add(AdDtRow(R, 6, Label17.Text, txtProfit.Text, cboStore.Text))

        R = r_dt.NewRow()
        r_dt.Rows.Add(AdDtRow(R, 7, Label3.Text, txtOthIn.Text, cboStore.Text))

        R = r_dt.NewRow()
        r_dt.Rows.Add(AdDtRow(R, 8, Label8.Text, txtTotal.Text, cboStore.Text))

        With Dgv_Balance
            .DataSource = Nothing
            If r_dt.Rows().Count > 0 Then
                .AutoGenerateColumns = False
                .ColumnCount = 4
                .Columns(0).DataPropertyName = "No"
                .Columns(1).DataPropertyName = "Abt"
                .Columns(2).DataPropertyName = "Amt"
                .Columns(3).DataPropertyName = "Store"
                .DataSource = r_dt
            End If
        End With

    End Sub
    Public Sub ReportBalance(ByVal Dt1 As String, ByVal Dt2 As String, ByVal St_2 As String)
        'Dgv_Balance.Rows.Clear()
        Dim St As String = ""
        Dim Sub_Qry As String = ""
        Dim Grp_Store As String = ""
        If St_2 <> "" Then
            St = " and Store = N'" & St_2 & "'"
            Sub_Qry = " and  D1.Store = S.Store"
            Grp_Store = " Group By Store "
        Else
            St_2 = "none"
        End If
        Dim Dt As String = " and IDate Between '" & Dt1 & "' and '" & Dt2 & "'"
        Dim DtR As String = " and RDate Between '" & Dt1 & "' and '" & Dt2 & "'"

        Dim dt_1 As String = Dt.Replace("/", "^")
        Dim dt_2 As String = DtR.Replace("/", "^")
        Dim Stroe_ As String = St_2.Replace("/", "^")
        Stroe_ = Stroe_.Replace("+", "§")
        Dim C_Std As String = "None"
        If Std_Currency <> "" Then C_Std = Std_Currency
        '[Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{regKey}/{dt1}/{dt2}/{store}/{cury}")]
        Dim url_ As String = "http://" & SrvIPAddress & ":8090/api/RptPro/RptBalance/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey & "/" & dt_1 & "/" & dt_2 & "/" & Stroe_ & "/" & C_Std
        Dim dt_get As DataTable = Api_DtTable(url_)
        With Dgv_Balance
            .DataSource = Nothing
            If dt_get.Rows().Count > 0 Then
                .AutoGenerateColumns = False
                .ColumnCount = 4
                .Columns(0).DataPropertyName = "No"
                .Columns(1).DataPropertyName = "Abt"
                .Columns(2).DataPropertyName = "Amt"
                .Columns(3).DataPropertyName = "Store"
                .DataSource = dt_get
                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
            End If
        End With
    End Sub

    Public Sub ReportProfit(ByVal Year_ As String, ByVal Month_ As Integer, ByVal Store_ As String) ', ByVal SubQry As String)
        Dim StoreStOpeinig As String = " and rKey = '" & RegKey & "'"
        Dim StStore As String = "အားလုံး"
        Dim F_Month As Integer = 1
        If Store_ <> "" Then
            StoreStOpeinig = StoreStOpeinig & " and  store = N'" & Store_ & "'"
            StStore = Store_
        End If
        Dim Dy_Opening As Date
        Dim Dy_Current As Date

        If Year_ <> "" And Month_.ToString <> "0" Then
            Dim Mt As Integer = 0
            Dim yr As Integer = 0
            If Month_ = 1 Then
                Mt = 13
                yr = CInt(Year_) - 1
            Else
                Mt = Month_
                yr = Year_
            End If
            Dy_Opening = DateSerial(yr, Mt, 1)
            Dy_Current = DateSerial(CInt(Year_), Month_ + 1, 0)
        End If
        If Month_.ToString = "0" Then
            Dim yr As Integer = ChangeNumber(Year_)
            Dy_Opening = DateSerial(yr, 1, 1)
            Dy_Current = DateSerial(yr, 12, 31)
            F_Month = 12
        End If

        Dim StRevenue As Double = GetString_to_Double("Select SUM(Qty * (Price - Discount)) as Total From TblSale Where IDate Between '" & Dy_Opening.AddDays(0) & "' and '" & Dy_Current & "' and Barcode !=''" & StoreStOpeinig)
        Dim SrvAmt As Double = GetString_to_Double("Select SUM(Qty * (Price - Discount)) as Total From TblSale Where IDate Between '" & Dy_Opening.AddDays(0) & "' and '" & Dy_Current & "' and Barcode = ''" & StoreStOpeinig)
        Dim ProfitAmt As Double = GetString_to_Double("Select Sum((Qty * Price) - ((Qty * Discount) + (pQty * PPrice)))  As Amt From TblSale Where IDate Between '" & Dy_Opening.AddDays(0) & "' and '" & Dy_Current & "' and Barcode !=''" & StoreStOpeinig & " and pQty != 0")

        txtSellAmt.Text = Tp(StRevenue)
        Dim COGS As Double = GetString_to_Double("Select Sum(pQty *  PPrice) As Amt From TblSale Where IDate Between '" & Dy_Opening.AddDays(0) & "' and '" & Dy_Current & "' and Barcode !=''" & StoreStOpeinig & " and pQty != 0")

        txtCOGS.Text = Tp(COGS)
        Dim GP As Double = ProfitAmt '- SrvAmt ' StRevenue - COGS
        txtGp.Text = Tp(GP)

        'အခြားအသုံးစာရင်း ငွေစာရင်းခေါင်းစဉ်အလိုက်
        Dim Other_Cost As Double = OtherCost("Select Sum(OutAmt - DisAmt) As OAmtC From TblBalance Where IDate Between '" & Dy_Opening.AddDays(0) & "' and '" & Dy_Current & "' and VcFc = '2'" & StoreStOpeinig & " and CAID = '0'", StStore)
        txtExpense.Text = Tp(Other_Cost)

        Dim U_D1 As Double = GetString_to_Double("Select SUM(Qty * PPrice) As Amt from TblUsgDmg   Where IDate Between '" & Dy_Opening.AddDays(0) & "' and '" & Dy_Current & "' And U_Std = 1" & StoreStOpeinig)
        Dim U_D2 As Double = GetString_to_Double("Select SUM(Qty * PPrice) As Amt from TblUsgDmg   Where IDate Between '" & Dy_Opening.AddDays(0) & "' and '" & Dy_Current & "' And U_Std = 2" & StoreStOpeinig)
        txtDMTotal.Text = Tp(U_D1 + U_D2)
        'Depecration အတွက် ထည့်ရန်
        Dim Fixed_Cost As Double = Dept_Fix_PL(Dy_Opening.AddDays(0), StoreStOpeinig, F_Month, StStore)

        txtFix.Text = Tp(Fixed_Cost)
        Dim TFixedCost As Double = Other_Cost + Fixed_Cost

        txtProfit.Text = Tp((GP - TFixedCost) - (U_D1 + U_D2))

        Dim Other_Income As Double = GetString_to_Double("Select Sum(InAmt - DisAmt) As OAmtC From TblBalance Where IDate Between '" & Dy_Opening.AddDays(0) & "' and '" & Dy_Current & "' and InOutType = '7'" & StoreStOpeinig & " and CAID = '0'")

        txtOthIn.Text = Tp(Other_Income + SrvAmt)

        txtTotal.Text = Tp((Other_Income + SrvAmt) + (GP - TFixedCost)) - (U_D1 + U_D2)

    End Sub
    Private Function Dept_Fix_PL(ByVal SDt As String, ByVal StoStr As String, ByVal NumMonth As Integer, ByVal Store As String) As Double
        Dim Rtn As Double = 0

        Dim da As SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim Sq As String = "" ' "Select Title,PerAmt As InAmt,AID,Store,Remark From TbFixedAccess Where LstDate >='" & SDt & "' and IDate <= '" & SDt & "'" & StoStr
        da = New SqlClient.SqlDataAdapter(Sq, conn)
        da.Fill(ds, "A")
        For J = 0 To ds.Tables("A").Rows.Count - 1
            '###
            Dim Multip_Month As Integer = 1
            If NumMonth = 12 Then
                Multip_Month = 0
                For k As Integer = 0 To 11
                    Dim Ck_Date As Date = SDt
                    Dim New_Dt As Date = Ck_Date.AddMonths(k)
                    'If GetString_to_ID("Select Top(1) AID From TbFixedAccess AS S Where LstDate >='" & New_Dt & "' and IDate <= '" & New_Dt & "'" & StoStr & " and AID = '" & ds.Tables("A").Rows(J).Item("AID") & "'") > 0 Then
                    '    Multip_Month += 1
                    'End If
                Next
            End If
            '###
            Dim Amt_ As Double = ds.Tables("A").Rows(J).Item("InAmt") * Multip_Month
            Rtn += Amt_
            If Amt_ <> 0 Then
                Dim Dpc As String = ds.Tables("A").Rows(J).Item("Title").ToString & " (" & ds.Tables("A").Rows(J).Item("Remark").ToString & ") [  " & Multip_Month & " လအတွက် ]"

            End If
        Next
        Return Rtn
    End Function
    Private Function OtherCost(ByVal Str As String, ByVal Store As String) As Double
        Dim Rtn As Double = 0
        Dim da As SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        da = New SqlClient.SqlDataAdapter(Str, conn)
        da.Fill(ds, "A")
        For J = 0 To ds.Tables("A").Rows.Count - 1
            Dim Amt_ As Double = ds.Tables("A").Rows(J).Item("OAmtC")
            If Amt_ <> 0 Then
                Rtn += Amt_
                'AddDgv(ds.Tables("A").Rows(J).Item("STitle").ToString, Store, Amt_, "", Color.White)
            End If
        Next
        'Next
        Return Rtn
    End Function

    'Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
    '    If l_RptProfit <> "" Then NavigateWebURL(l_RptProfit, l_Browser)
    'End Sub
    Public Function AdDtRow(ByVal R As DataRow, ByVal no As Integer, ByVal abt As String, ByVal amt As Double, ByVal store As String) As DataRow
        R("No") = no
        R("Abt") = abt
        R("Amt") = amt
        R("Store") = store
        Return R
    End Function
    Public Function RptBalance(ByVal dt1 As String, ByVal dt2 As String, ByVal store As String, ByVal cury As String)
        Dim r_dt As DataTable = New DataTable()
        r_dt.Columns.AddRange(New DataColumn() {New DataColumn("No", GetType(Integer)), New DataColumn("Abt", GetType(String)), New DataColumn("Amt", GetType(Double)), New DataColumn("Store", GetType(String))})
        Dim Dt As String = dt1 '.Replace("^", "/")
        Dim DtR As String = dt2 '.Replace("^", "/")
        Dim Sstore As String = store '.Replace("^", "/")
        Dim St As String = ""
        Dim Sub_Qry As String = ""
        Dim Grp_Store As String = ""

        If Sstore <> "none" Then
            St = " and Store = N'" & Sstore & "'"
            Sub_Qry = " and  D1.Store = S.Store"
            Grp_Store = " Group By Store "
        Else
            Sstore = "အားလုံး"
        End If

        Dim i As Integer = 1

        Dim da As SqlDataAdapter
        Dim ds As DataSet = New DataSet()

        Dim Stro As String = "(Select  Sum(Qty * Price) As Amt  from TblPurchasePrice As D1 where  rKey = '" & RegKey & "'" & Sub_Qry & ") As RemAmt,"
        Dim P1 As String = "(Select  Sum(Qty * Price) As Amt  from TblPurchase As D1 where  CrAID = 0 and rKey = '" & RegKey & "'" & Dt & Sub_Qry & ") As PAmt,"
        Dim BkP1 As String = "(Select  Sum(Qty * Price) As Amt  from TblPurchase As D1 where  CrAID = 0 and CashType <> 'CASH' and rKey = '" & RegKey & "'" & Dt & Sub_Qry & ") As bkPAmt,"
        Dim P2 As String = "(Select  Sum(Qty) As Amt  from TblPurchase As D1 where  CrAID = 0 and rKey = '" & RegKey & "'" & Dt & Sub_Qry & ") As PQty,"
        Dim P1F As String = "(Select  Sum(Qty * FPrice) As Amt  from TblPurchase As D1 where  CrAID > 0 And rKey = '" & RegKey & "'" & Dt & Sub_Qry & ") As PAmtF,"
        Dim P2F As String = "(Select  Sum(Qty) As Amt  from TblPurchase As D1 where  CrAID > 0 and rKey = '" & RegKey & "'" & Dt & Sub_Qry & ") As PQtyF,"
        Dim S01 As String = "(Select  Sum(Qty * Price) As Amt  from TblSale As D1 where  rKey = '" & RegKey & "'" & Dt & Sub_Qry & " and CID > 0  and CashType = 'CASH') As CrdSAmt,"
        Dim S011 As String = "(Select  Sum(Qty * Price) As Amt  from TblSale As D1 where  rKey = '" & RegKey & "'" & Dt & Sub_Qry & " and CID > 0  and CashType = 'CASH' and Barcode <> '') As CrdSAmtNoSrv," 'New Adding
        Dim S2 As String = "(Select  Sum(pQty) As Amt  from TblSale As D1 where  rKey = '" + RegKey + "'" + Dt + Sub_Qry + ") As SQty,"
        Dim BSale As String = "(Select  (Sum(Qty * Price) - Sum(Qty * Discount)) As Amt  from TblSale As D1 where  rKey = '" & RegKey & "' and CashType <> 'CASH'" & Dt & Sub_Qry & ") As BkSAmt,"
        Dim PR1 As String = "(Select  Sum(RQty * Price) As Amt  from TblPurchase As D1 where CrAID = 0 and rKey = '" & RegKey & "'" & DtR & Sub_Qry & ") As PRAmt,"
        Dim PR2 As String = "(Select  Sum(RQty) As Amt  from TblPurchase As D1 where  CrAID = 0 and rKey = '" & RegKey & "'" & DtR & Sub_Qry & ") As PRQty,"
        Dim PR3 As String = "(Select  Sum(RQty * FPrice) As Amt  from TblPurchase As D1 where  CrAID > 0 and rKey = '" & RegKey & "'" & DtR & Sub_Qry & ") As PRAmtF,"
        Dim PR4 As String = "(Select  Sum(RQty) As Amt  from TblPurchase As D1 where  CrAID > 0 and rKey = '" & RegKey & "'" & DtR & Sub_Qry & ") As PRQtyF,"
        Dim SR1 As String = "(Select  Sum(RQty * (Price -  Discount)) As Amt  from TblSale As D1 where  rKey = '" & RegKey & "'" & DtR & Sub_Qry & ") As SRAmt,"
        Dim SR2 As String = "(Select  Sum(RQty) As Amt  from TblSale As D1 where  rKey = '" & RegKey & "'" & DtR & Sub_Qry & ") As SRQty,"
        'Sale/Discount/Profit/Service
        Dim S1 As String = "(Select  Sum(Qty * Price) As Amt  from TblSale As D1 where  rKey = '" & RegKey & "' and Barcode <> ''" & Dt & Sub_Qry & ") As SAmt,"
        Dim S6 As String = "(Select  Sum(Qty * Price) As Amt  from TblSale As D1 where  rKey = '" & RegKey & "' and Barcode = ''" & Dt & Sub_Qry & ") As SrvAmt,"
        Dim S3 As String = "(Select  Sum(Qty * Discount) As Amt  from TblSale As D1 where  rKey = '" & RegKey & "' and Barcode <> ''" & Dt & Sub_Qry & ") As SDisc,"
        Dim S3_1 As String = "(Select  Sum(Qty * Discount) As Amt  from TblSale As D1 where  rKey = '" & RegKey & "' and Barcode = ''" & Dt & Sub_Qry & ") As SrvDisc,"
        Dim S5 As String = "(Select  Sum((Qty * Price) - ((Qty * Discount) + (pQty * PPrice))) As Amt  from TblSale As D1 where  rKey = '" & RegKey & "' and Barcode <> ''" & Dt & Sub_Qry & ") As SProfit,"

        Dim Sq_ As String = "Select " & PR1 & PR2 & PR3 & PR4 & SR1 & SR2 & S01 & S011 & S1 & S2 & S3 & S3_1 & S5 & S6 & BSale & P1 & BkP1 & P2 & P1F & P2F & Stro & "SUM(Qty) As Qt from TblStock As S Where rKey = '" & RegKey & "'" & St & Grp_Store
        da = New SqlDataAdapter(Sq_, conn)
        Dim R As DataRow = r_dt.NewRow()
        da.Fill(ds, "E")

        For k As Integer = 0 To ds.Tables("E").Rows.Count - 1
            r_dt.Rows.Add(AdDtRow(R, i, "လက်ကျန်ပစ္စည်း အရေအတွက်", Convert.ToDouble(ds.Tables("E").Rows(k)("Qt")), Sstore))
            i += 1
            R = r_dt.NewRow()
            r_dt.Rows.Add(AdDtRow(R, i, "လက်ကျန်ပစ္စည်း တန်ဘိုး", Convert.ToDouble(ds.Tables("E").Rows(k)("RemAmt")), Sstore))
            i += 1
            R = r_dt.NewRow()
            r_dt.Rows.Add(AdDtRow(R, i, "အဝယ်ပစ္စည်း အရေအတွက်", Convert.ToDouble(ds.Tables("E").Rows(k)("PQty")), Sstore))
            Dim PurAmt As Double = Convert.ToDouble(ds.Tables("E").Rows(k)("PAmt"))
            Dim Bkpur As Double = Convert.ToDouble(ds.Tables("E").Rows(k)("bkPAmt"))

            If Bkpur > 0 Then
                i += 1
                R = r_dt.NewRow()
                r_dt.Rows.Add(AdDtRow(R, i, "Bank ဖြင့် အဝယ်ပစ္စည်း တန်ဘိုး", Bkpur, Sstore))
                i += 1
                R = r_dt.NewRow()
                r_dt.Rows.Add(AdDtRow(R, i, "Cash ဖြင့် အဝယ်ပစ္စည်း တန်ဘိုး", PurAmt - Bkpur, Sstore))
            End If

            i += 1
            R = r_dt.NewRow()
            r_dt.Rows.Add(AdDtRow(R, i, "အဝယ်ပစ္စည်း တန်ဘိုး", PurAmt, Sstore))
            i += 1

            If cury <> "None" Then
                R = r_dt.NewRow()
                r_dt.Rows.Add(AdDtRow(R, i, "အဝယ်ပစ္စည်း အရေအတွက် (" & cury & ")", Convert.ToDouble(ds.Tables("E").Rows(k)("PQtyF")), Sstore))
                i += 1
                R = r_dt.NewRow()
                r_dt.Rows.Add(AdDtRow(R, i, "အဝယ်ပစ္စည်း တန်ဘိုး (" & cury & ")", Convert.ToDouble(ds.Tables("E").Rows(k)("PAmtF")), Sstore))
                i += 1
            End If

            'R = r_dt.NewRow()
            'r_dt.Rows.Add(AdDtRow(R, i, "အရောင်းပစ္စည်း အရေအတွက်", Convert.ToDouble(ds.Tables("E").Rows(k)("SQty")), Sstore))
            'i += 1
            R = r_dt.NewRow()
            r_dt.Rows.Add(AdDtRow(R, i, "အကြွေးအရောင်း", Convert.ToDouble(ds.Tables("E").Rows(k)("CrdSAmt")), Sstore))
            i += 1
            R = r_dt.NewRow()

            Dim C_Sale As Double = Convert.ToDouble(ds.Tables("E").Rows(k)("SAmt")) - Convert.ToDouble(ds.Tables("E").Rows(k)("CrdSAmtNoSrv"))
            If C_Sale < 0 Then C_Sale = 0
            r_dt.Rows.Add(AdDtRow(R, i, "လက်ငင်းအရောင်း", C_Sale, Sstore))

            'Dim tSale As Double = Convert.ToDouble(ds.Tables("E").Rows(k)("SAmt")) + Convert.ToDouble(ds.Tables("E").Rows(k)("SrvAmt")) - Convert.ToDouble(ds.Tables("E").Rows(k)("SDisc"))
            'Dim bkSale As Double = Convert.ToDouble(ds.Tables("E").Rows(k)("BkSAmt"))
            Dim tDis As Double = Convert.ToDouble(ds.Tables("E").Rows(k)("SDisc")) + Convert.ToDouble(ds.Tables("E").Rows(k)("SrvDisc"))
            Dim tSale As Double = (Convert.ToDouble(ds.Tables("E").Rows(k)("SAmt")) + Convert.ToDouble(ds.Tables("E").Rows(k)("SrvAmt"))) - tDis
            Dim bkSale As Double = Convert.ToDouble(ds.Tables("E").Rows(k)("BkSAmt"))
            Dim SrvAmt As Double = Convert.ToDouble(ds.Tables("E").Rows(k)("SrvAmt")) ' - Convert.ToDouble(ds.Tables("E").Rows(k)("SrvDisc"))
            If bkSale > 0 Then
                i += 1
                R = r_dt.NewRow()
                r_dt.Rows.Add(AdDtRow(R, i, "Bank ဖြင့်ရောင်းရငွေ", bkSale, Sstore))
                i += 1
                R = r_dt.NewRow()
                r_dt.Rows.Add(AdDtRow(R, i, "Cash ဖြင့်ရောင်းရငွေ", (tSale - bkSale), Sstore))
            End If

            i += 1
            R = r_dt.NewRow()
            r_dt.Rows.Add(AdDtRow(R, i, "စုစုပေါင်း အရောင်းပစ္စည်း တန်ဘိုး", Convert.ToDouble(ds.Tables("E").Rows(k)("SAmt")), Sstore))
            i += 1
            R = r_dt.NewRow()
            r_dt.Rows.Add(AdDtRow(R, i, "စုစုပေါင်း ဝန်ဆောင်မှု တန်ဘိုး", SrvAmt, Sstore))
            i += 1
            R = r_dt.NewRow()
            r_dt.Rows.Add(AdDtRow(R, i, "လျော့ငွေ", tDis, Sstore))
            i += 1
            R = r_dt.NewRow()
            r_dt.Rows.Add(AdDtRow(R, i, "စုစုပေါင်း ရောင်းရငွေ", tSale, Sstore))
            i += 1
            R = r_dt.NewRow()
            r_dt.Rows.Add(AdDtRow(R, i, "ပစ္စည်းအရောင်းမှ အမြတ်ငွေ", Convert.ToDouble(ds.Tables("E").Rows(k)("SProfit")), Sstore)) '- Convert.ToDouble(ds.Tables("E").Rows(k)("SrvAmt"))
            i += 1
            R = r_dt.NewRow()
            r_dt.Rows.Add(AdDtRow(R, i, "အဝယ်ပြန်ပို့ အရေအတွက်", Convert.ToDouble(ds.Tables("E").Rows(k)("PRQty")), Sstore))
            i += 1
            R = r_dt.NewRow()
            r_dt.Rows.Add(AdDtRow(R, i, "အဝယ်ပြန်ပို့ တန်ဘိုး", Convert.ToDouble(ds.Tables("E").Rows(k)("PRAmt")), Sstore))
            i += 1

            If cury <> "None" Then
                R = r_dt.NewRow()
                r_dt.Rows.Add(AdDtRow(R, i, "အဝယ်ပြန်ပို့ အရေအတွက် (" & cury & ")", Convert.ToDouble(ds.Tables("E").Rows(k)("PRQtyF")), Sstore))
                i += 1
                R = r_dt.NewRow()
                r_dt.Rows.Add(AdDtRow(R, i, "အဝယ်ပြန်ပို့ တန်ဘိုး (" & cury & ")", Convert.ToDouble(ds.Tables("E").Rows(k)("PRAmtF")), Sstore))
                i += 1
            End If

            'R = r_dt.NewRow()
            'r_dt.Rows.Add(AdDtRow(R, i, "အရောင်းပြန်ဝင် အရေအတွက်", Convert.ToDouble(ds.Tables("E").Rows(k)("SRQty")), Sstore))
            'i += 1
            R = r_dt.NewRow()
            r_dt.Rows.Add(AdDtRow(R, i, "အရောင်းပြန်ဝင် တန်ဘိုး", Convert.ToDouble(ds.Tables("E").Rows(k)("SRAmt")), Sstore))
            i += 1
        Next
        Dim Stq1 As String = " +  S.OAmt"
        Dim Stq2 As String = " +  S.FAmt"
        If cboStore.Text <> "" Then
            Stq1 = ""
            Stq2 = ""
        End If
        Dim CAmt As Double = 0

        Dim PAmt As String = " (Select Sum(InAmt + DisAmt) from TblBalance As D1 where D1.CAID = S.AID  and rKey = '" & RegKey & "'" & St & " Group By D1.CAID)"
        Dim BuyAmt As String = "((Select (Sum((Price - Discount) * Qty)) from TblSale As D1 where D1.CID = S.AID and rKey = '" & RegKey & "'" & St & " Group by D1.CID)" & Stq1 & ") - "
        Dim Sq_c As String = "Select (" & BuyAmt & PAmt & ") As Blc from TblCProfile As S Where rKey = '" & RegKey & "'"
        da = New SqlDataAdapter(Sq_c, conn)
        da.Fill(ds, "A")

        For j As Integer = 0 To ds.Tables("A").Rows.Count - 1
            CAmt += Convert.ToDouble(ds.Tables("A").Rows(j)("Blc"))
        Next

        R = r_dt.NewRow()
        r_dt.Rows.Add(AdDtRow(R, i, "ဖေါက်သည်ထံမှ စုစုပေါင်းရရန်ရှိ", CAmt, Sstore))
        i += 1
        Dim Sq_cIO As String = "Select Sum(DisAmt) As DAmt,Sum(InAmt)  As Blc from TblBalance As S Where rKey = '" & RegKey & "' and CAID > 0 " & St & Dt
        da = New SqlDataAdapter(Sq_cIO, conn)
        da.Fill(ds, "B")

        For j As Integer = 0 To ds.Tables("B").Rows.Count - 1
            R = r_dt.NewRow()
            r_dt.Rows.Add(AdDtRow(R, i, "ဖေါက်သည်မှ သွင်းငွေ", Convert.ToDouble(ds.Tables("B").Rows(j)("Blc")), Sstore))
            i += 1
            R = r_dt.NewRow()
            r_dt.Rows.Add(AdDtRow(R, i, "ဖေါက်သည်သို့ လျော့ပေးငွေ", Convert.ToDouble(ds.Tables("B").Rows(j)("DAmt")), Sstore))
            i += 1
        Next

        Dim SupAmt As Double = 0
        Dim SupAmtF As Double = 0
        Dim PAmtS As String = " (Select Sum(OutAmt + DisAmt) from TblBalance As D1 where D1.SAID = S.AID " & St & " and rKey = '" & RegKey & "' Group By D1.SAID)"
        Dim BuyAmtS As String = "((Select Sum(Price * Qty) from TblPurchase As D1 where D1.SID = S.AID " & St & " and rKey = '" & RegKey & "' Group by D1.SID)" & Stq1 & ") - "
        Dim PAmtCS As String = " (Select Sum(OutAmtC + DisAmtC) from TblBalance As D1 where D1.SAID = S.AID " & St & " and rKey = '" & RegKey & "' Group By D1.SAID)"
        Dim BuyAmtCS As String = "((Select Sum(FPrice * Qty) from TblPurchase As D1 where D1.SID = S.AID " & St & " and rKey = '" & RegKey & "'  Group by D1.SID)" & Stq2 & ") - "
        Dim Sq_s As String = "Select (" & BuyAmtS & PAmtS & ") As Blc,(" & BuyAmtCS & PAmtCS & ") As Blc2 from TblSProfile As S Where rKey = '" & RegKey & "'"
        da = New SqlDataAdapter(Sq_s, conn)
        da.Fill(ds, "C")

        For j As Integer = 0 To ds.Tables("C").Rows.Count - 1
            SupAmt += Convert.ToDouble(ds.Tables("C").Rows(j)("Blc"))
            SupAmtF += Convert.ToDouble(ds.Tables("C").Rows(j)("Blc2"))
        Next

        R = r_dt.NewRow()
        r_dt.Rows.Add(AdDtRow(R, i, "ကုန်သွင်းသူ စုစုပေါင်းပေးရန်ရှိ", SupAmt, Sstore))
        i += 1

        If cury <> "None" Then
            R = r_dt.NewRow()
            r_dt.Rows.Add(AdDtRow(R, i, "ကုန်သွင်းသူ စုစုပေါင်းပေးရန်ရှိ (" & cury & ")", SupAmtF, Sstore))
            i += 1
        End If

        Dim Sq_sIO As String = "Select Sum(DisAmtC) As DAmtC,Sum(DisAmt) As DAmt,Sum(OutAmt)  As Blc,"
        Sq_sIO = Sq_sIO & "Sum(OutAmtC) As Blc2 from TblBalance As S Where rKey = '" & RegKey & "' and SAID > 0 " & St & Dt
        da = New SqlDataAdapter(Sq_sIO, conn)
        da.Fill(ds, "D")

        For j As Integer = 0 To ds.Tables("D").Rows.Count - 1
            R = r_dt.NewRow()
            r_dt.Rows.Add(AdDtRow(R, i, "ကုန်သွင်းသူသို့ ပေးငွေ", Convert.ToDouble(ds.Tables("D").Rows(j)("Blc")), Sstore))
            i += 1
            R = r_dt.NewRow()
            r_dt.Rows.Add(AdDtRow(R, i, "ကုန်သွင်းသူမှ လျော့ငွေ", Convert.ToDouble(ds.Tables("D").Rows(j)("DAmt")), Sstore))
            i += 1

            If cury <> "None" Then
                R = r_dt.NewRow()
                r_dt.Rows.Add(AdDtRow(R, i, "ကုန်သွင်းသူသို့ ပေးငွေ (" & cury & ")", Convert.ToDouble(ds.Tables("D").Rows(j)("Blc2")), Sstore))
                i += 1
                R = r_dt.NewRow()
                r_dt.Rows.Add(AdDtRow(R, i, "ကုန်သွင်းသူမှ လျော့ငွေ (" & cury & ")", Convert.ToDouble(ds.Tables("D").Rows(j)("DAmtC")), Sstore))
                i += 1
            End If
        Next

        Dim Sq_use As String = "Select SUM(Qty * SPrice) As Amt,Sum(Qty) As Qt   from TblUsgDmg  As S Where rKey = '" & RegKey & "'" & Dt & St & " and U_Std = 1"
        da = New SqlDataAdapter(Sq_use, conn)
        da.Fill(ds, "F")

        For j As Integer = 0 To ds.Tables("F").Rows.Count - 1
            'R = r_dt.NewRow()
            'r_dt.Rows.Add(AdDtRow(R, i, "ပစ္စည်းယူသုံး အရေအတွက်", Convert.ToDouble(ds.Tables("F").Rows(j)("Qt")), Sstore))
            'i += 1
            R = r_dt.NewRow()
            r_dt.Rows.Add(AdDtRow(R, i, "ပစ္စည်းယူသုံး တန်ဘိုး", Convert.ToDouble(ds.Tables("F").Rows(j)("Amt")), Sstore))
            i += 1
        Next

        Dim Sq_Dmg As String = "Select SUM(Qty * SPrice) As Amt,Sum(Qty) As Qt   from TblUsgDmg  As S Where rKey = '" & RegKey & "'" & Dt & St & " and U_Std = 2"
        da = New SqlDataAdapter(Sq_Dmg, conn)
        da.Fill(ds, "G")

        For j As Integer = 0 To ds.Tables("G").Rows.Count - 1

            R = r_dt.NewRow()
            r_dt.Rows.Add(AdDtRow(R, i, "ပျက်စီးဆုံးရှုံး တန်ဘိုး", Convert.ToDouble(ds.Tables("G").Rows(j)("Amt")), Sstore))
            i += 1
        Next

        Dim Sq_IO As String = "Select Sum(OutAmt - DisAmt) As OAmt,Sum(OutAmtC - DisAmtC) As OAmtC,Sum(InAmt - DisAmt) As IAmt from TblBalance  As S Where rKey = '" & RegKey & "' and Edit_Std = '0' and SAID = '0' and CAID = '0'" & Dt & St
        da = New SqlDataAdapter(Sq_IO, conn)
        da.Fill(ds, "H")

        For j As Integer = 0 To ds.Tables("H").Rows.Count - 1
            R = r_dt.NewRow()
            r_dt.Rows.Add(AdDtRow(R, i, "အခြားထွက်ငွေပေါင်း", Convert.ToDouble(ds.Tables("H").Rows(j)("OAmt")), Sstore))
            i += 1

            If cury <> "None" Then
                R = r_dt.NewRow()
                r_dt.Rows.Add(AdDtRow(R, i, "အခြားထွက်ငွေပေါင်း (" & cury & ")", Convert.ToDouble(ds.Tables("H").Rows(j)("OAmtC")), Sstore))
                i += 1
            End If

            R = r_dt.NewRow()
            r_dt.Rows.Add(AdDtRow(R, i, "အခြားဝင်ငွေပေါင်း", Convert.ToDouble(ds.Tables("H").Rows(j)("IAmt")), Sstore))
            i += 1
        Next
        'Dim dt_get As DataTable = Api_DtTable(url_)
        With Dgv_Balance
            .DataSource = Nothing
            If r_dt.Rows().Count > 0 Then
                .AutoGenerateColumns = False
                .ColumnCount = 4
                .Columns(0).DataPropertyName = "No"
                .Columns(1).DataPropertyName = "Abt"
                .Columns(2).DataPropertyName = "Amt"
                .Columns(3).DataPropertyName = "Store"
                .DataSource = r_dt
                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
            End If
        End With
        'Return Ok(DataTableToJSONWithJSONNet(r_dt))
    End Function
    'Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
    '    Dim result As DialogResult = MessageBox.Show("ဆိုင်ဖြင့်ခွဲရှာလျင် ကုန်သွင်းသူ / ဖေါက်သည်များ၏ စာရင်းဖွင့်လက်ကျန်ငွေကို ထည့်သွင်းတွက်ချက်ပေးမည်မဟုတ်ပါ။", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
    '    Select Case result
    '        Case DialogResult.OK
    '            Exit Sub
    '    End Select
    'End Sub

    Private Sub txtEDate_VisibleChanged(sender As Object, e As EventArgs) Handles txtEDate.VisibleChanged
        PictureBox2.Visible = txtEDate.Visible
    End Sub

    Private Sub SetCbo(ByVal val As String, ByVal cmb As ComboBox, ByVal Tbl As String)
        '         "SELECT Owner,Shop,Ph,TypeShop,Sale1,Sale2,Channel,SfType,PcAndroid,Device From TblCustomer"
        Dim dt As DataTable
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select DISTINCT " & val & " From " & Tbl, con_off)
        da.Fill(ds, "A")
        dt = ds.Tables("A")
        If dt.Rows.Count > 0 Then
            Dim R As DataRow = dt.NewRow
            R(val) = ""
            dt.Rows.InsertAt(R, 0)

            cmb.DataSource = ds.Tables("A")
            cmb.DisplayMember = val
        End If
    End Sub
    ''SetDgv("စဉ်/Name /ဆိုင်အမည်/လုပ်ငန်းအမျိုးအစား/PC Android/Device/Case/Solution/Status/လိပ်စာ/မြို့", "40/100/100/70/150/150/80/100/100/70/150")
    ''           SetCbo("SrvName", cboSearch, "TblServices")
    Private Sub SetDgv(ByVal clm As String, ByVal wd As String, ByVal DGVRpt As DataGridView)
        DGVRpt.Columns.Clear()
        DGVRpt.DataSource = Nothing
        Dim Str() As String = clm.Split("/")
        Dim wdt() As String = wd.Split("/")
        For i As Integer = 0 To Str.Length - 1
            DGVRpt.Columns.Add(Str(i) & "C", Str(i))
            'DGVRpt.Columns(Str(i) & "C").Width = ChangeNumber(wdt(i))
            Select Case ChangeNumber(wdt(i))
                Case 0
                    DGVRpt.Columns(Str(i) & "C").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
                Case 1
                    DGVRpt.Columns(Str(i) & "C").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                Case 2
                    DGVRpt.Columns(Str(i) & "C").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            End Select

        Next

        If DGVRpt.Columns.Count = 0 Then Exit Sub
        ' Calculate the total width of the DataGridView
        Dim totalWidth As Integer = DGVRpt.ClientSize.Width
        ' Distribute the width proportionally to all columns
        For Each column As DataGridViewColumn In DGVRpt.Columns
            column.Width = totalWidth \ DGVRpt.Columns.Count
        Next
        Dim Width As Integer = DGVRpt.Columns(0).Width - 45
        DGVRpt.Columns(0).Width = 40
        DGVRpt.Columns(1).Width = DGVRpt.Columns(1).Width + Width
    End Sub
    'Dim Sq As String = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,Owner,Shop,SfType,TypeShop,Address,Town From TblCustomer Where Town Like N'" & cboSearch.Text & "%'"
    'Dim Clm_ As String = "Row,Owner,Shop,SfType,TypeShop,Address,Town"
    '            Rpt_(Sq, Clm_)
    Private Sub Rpt_(ByVal dt_1 As String, ByVal Clm As String, ByVal DGVRpt As DataGridView)
        Try
            Me.Cursor = Cursors.WaitCursor
            Dim cum() As String = Clm.Split(",")
            Dim dt As DataTable
            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            da = New SqlDataAdapter(dt_1, conn)
            da.Fill(ds, "E")
            dt = ds.Tables("E")
            With DGVRpt
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = cum.Length
                    For i As Integer = 0 To cum.Length - 1
                        .Columns(i).DataPropertyName = cum(i)
                    Next

                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                End If
            End With
            Me.Cursor = Cursors.Arrow
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Me.Cursor = Cursors.WaitCursor
        Select Case cboType.Text
            Case "လက်ကျန်ရှင်းတမ်း"
                If pb_PL_BL = 0 Then
                    MsgBox("Not Allowed!")
                    Me.Cursor = Cursors.Arrow
                    Exit Sub
                End If
                UCRptOut.U.Do_Dgv = "Balance"
                'If SrvCloud = "f" Then
                Dim Dt1 As String = " and IDate Between '" & txtSDate.Text & "' and '" & txtEDate.Text & "'"
                    Dim Dt2 As String = " and RDate Between '" & txtSDate.Text & "' and '" & txtEDate.Text & "'"
                    Dim St As String = ""
                    If cboStore.Text <> "" Then
                        St = cboStore.Text
                    Else
                        St = "none"
                    End If
                    Dim C_Std As String = "None"
                    If Std_Currency <> "" Then C_Std = Std_Currency
                    RptBalance(Dt1, Dt2, St, C_Std)
                'Else
                '    ReportBalance(txtSDate.Text, txtEDate.Text, cboStore.Text)
                'End If
                    Case "အရှုံးအမြတ်"
                If pb_PL_PL = 0 Then
                    MsgBox("Not Allowed!")
                    Me.Cursor = Cursors.Arrow
                    Exit Sub
                End If
                IniClr()
                DoSle = "Profit"
                PnlProfitLoss.Visible = True
            Case "အသုံးစားရိတ်"
                Dim Sq As String = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,Owner,Shop,SfType,TypeShop,Address,Town" &
                    " From TblCustomer Where Town Like N'%'"
                Dim Clm_ As String = "Row,Owner,Shop,SfType,TypeShop,Address,Town"
                Rpt_(Sq, Clm_, Dgv_Rpt)
            Case "ပုံသေကုန်ကျစားရိတ်"
            Case "နေ့အလိုက်စာရင်းရှင်းတမ်း"
            Case "အရောင်းပြန်အမ်း"
                Dim Sq As String = ""
                If cboStore.Text <> "" Then
                    Sq = Sq & " and Store = N'" & cboStore.Text & "'"
                End If
                Dim SupName As String = "(Select Top(1) D1.CName from TblCProfile As D1 where D1.AID = S.CID  and rKey = '" & RegKey & "') As SC_Name,"

                Dim Sq_ As String = "Select ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,RDate,VNo,Barcode,StockName,Catg,Store,(RQty) As Qt," &
                    "dQty as Unit,(RQty * (Price - Discount)) as Total," & SupName & "Remark as Rmk  from TblSale As S Where RQty > 0  " & Sq &
                    " and rKey = '" & RegKey & "' and RDate BETWEEN '" & txtSDate.Text & "' and '" & txtEDate.Text & "' Order by AID"
                Dim Clm_ As String = "Row,RDate,VNo,Barcode,StockName,Catg,Store,Qt,Unit,Total,SC_Name,Rmk"
                Rpt_(Sq_, Clm_, Dgv_Dset)

            Case "အပျက်စာရင်း"
            Case "အသုံးစာရင်း"
            Case "အပြောင်းရွှေ့စာရင်း"
                Dim Sq_Tran As String = ""
                If cboStore.Text <> "" Then
                    Sq_Tran = Sq_Tran & " and FrmStore = N'" & cboStore.Text & "'"
                End If
                If CboMoneyTitle.Text <> "" Then Sq_Tran = Sq_Tran & " and StockName = N'" & CboMoneyTitle.Text & "'"
                Dim Sq_ As String = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,IDate,Barcode,StockName,Catg,(Qty) as Qt,UName as Unit,"
                Sq_ = Sq_ & "(Qty * PPrice) as Total,Store,FrmStore,Remark" &
                    " From TblStockTranfer  Where rKey = '" & RegKey & "'" & Sq_Tran & " and IDate BETWEEN '" & txtSDate.Text & "' and '" & txtEDate.Text & "' Order By AID"
                Dim Clm_ As String = "Row,IDate,Barcode,StockName,Catg,Qt,Unit,Total,Store,FrmStore,Rmk"
                Rpt_(Sq_, Clm_, Dgv_Dset)
                '  SetDgv("စဉ်/ရက်စွဲ/Barcode/အမည်/အမျိုးအစား/အရေအတွက်/unit/Total (အရင်းဈေး)/ဆိုင် ဆိုင်ခွဲမှ/ဆိုင် ဆိုင်ခွဲသို့/မှတ်ချက်", "0/0/0/0/0/0/0/1/0/2/0/0", Dgv_Rpt)
            Case "ဘဏ်ဝင်ငွေ"
                Rpt_Bank_Money(cboStore.Text)
            Case "ငွေသားဝင်ငွေ"
        End Select
        Me.Cursor = Cursors.Arrow
    End Sub

    Private Sub cboType_DropDownClosed(sender As Object, e As EventArgs) Handles cboType.DropDownClosed
        Select Case cboType.Text
            Case "လက်ကျန်ရှင်းတမ်း"
                If pb_PL_BL = 0 Then
                    MsgBox("Not Allowed!")
                    Exit Sub
                End If
                UCRptOut.U.Do_Dgv = "Balance"
                IniClr()
                DoSle = "Balance"
                Dgv_Balance.Visible = True
            Case "အရှုံးအမြတ်"
                If pb_PL_PL = 0 Then
                    MsgBox("Not Allowed!")
                    Exit Sub
                End If
                UCRptOut.U.Do_Dgv = "Profit"
                IniClr()
                DoSle = "Profit"
                PnlProfitLoss.Visible = True
            Case "အသုံးစားရိတ်"
                IniClr()
                Dgv_Rpt.Visible = True
                SetDgv("စဉ်/Name /ဆိုင်အမည်/လုပ်ငန်းအမျိုးအစား/PC Android/Device/Case/Solution/Status/လိပ်စာ/မြို့", "40/100/100/70/150/150/80/100/100/70/150", Dgv_Rpt)

            Case "ပုံသေကုန်ကျစားရိတ်"
                IniClr()
                Dgv_Rpt.Visible = True
                SetDgv("စဉ်/Name /ဆိုင်အမည်/လုပ်ငန်းအမျိုးအစား/PC Android/Device/Case/Solution/Status/လိပ်စာ/မြို့", "40/100/100/70/150/150/80/100/100/70/150", Dgv_Rpt)

            Case "နေ့အလိုက်စာရင်းရှင်းတမ်း"
                IniClr()
                Dgv_Rpt.Visible = True
                SetDgv("စဉ်/အကြောင်းအရာ/Amount/ဆိုင် ဆိုင်ခွဲ", "0/0/2", Dgv_Rpt)

            Case "အရောင်းပြန်အမ်း"
                IniClr()
                Dgv_Dset.Visible = True
                SetDgv("စဉ်/ရက်စွဲ/ဘောက်ချာ/Barcode/အမည်/အမျိုးအစား/ဆိုင် ဆိုင်ခွဲ/အရေအတွက်/unit/Total/ဝယ်သူအမည်/မှတ်ချက်", "0/0/0/0/0/0/0/1/0/2/0/0", Dgv_Dset)

            Case "အပျက်စာရင်း"
            Case "အသုံးစာရင်း"
            Case "အပြောင်းရွှေ့စာရင်း"
                IniClr()
                Dgv_Dset.Visible = True
                SetDgv("စဉ်/ရက်စွဲ/Barcode/အမည်/အမျိုးအစား/အရေအတွက်/unit/Total (အရင်းဈေး)//ဆိုင် ဆိုင်ခွဲမှ/ဆိုင် ဆိုင်ခွဲသို့/မှတ်ချက်", "0/0/0/0/0/0/0/1/0/2/0/0", Dgv_Rpt)

            Case "ဘဏ်ဝင်ငွေ"
                CboMoneyTitle.DataSource = CashAccount_Table 'Get_BankCADataTable(1, LoginCashAccount, False)
                CboMoneyTitle.DisplayMember = "Account"
                IniClr()
                Dgv_Rpt.Visible = True
                DgvRpt.Visible = True
                SetDgv("စဉ်/ဘဏ်အမည်/Amount/ဆိုင် ဆိုင်ခွဲ", "0/0/2/0", Dgv_Rpt)
            Case "ငွေသားဝင်ငွေ"
        End Select
    End Sub

    Private Sub Rpt_Bank_Money(ByVal val As String)

        Dim ad_ As String = " and IDate BETWEEN '" + txtSDate.Text + "' and '" + txtEDate.Text + "'"
        Dim eQry As String = ""
        If (val <> "") Then eQry = " and Store = N'" + val + "'"
        'Dim GetBank As String = ""
        'Dim GetBank2 As String = ""
        'If CboMoneyTitle.Text <> "" Then
        '    GetBank = " and bankName = N'" + CboMoneyTitle.Text + "'"
        '    GetBank2 = " and CashBank = N'" + CboMoneyTitle.Text + "'"
        'End If

        Dim qry As String = "SELECT TitleName FROM TblUnion Where rKey = '" & RegKey & "' and dept = 'bk'"

        Dim dt As DataTable
        Dim da As SqlDataAdapter
        Dim ds As New DataSet
        da = New SqlDataAdapter(qry, conn)
        da.Fill(ds, "E")
        dt = ds.Tables("E")
        Dgv_Rpt.Rows.Clear()
        Dim Amt As Double = 0
        For J = 0 To dt.Rows.Count - 1
            Dgv_Rpt.Rows.Add()
            Dgv_Rpt.Rows(J).Cells(0).Value = J + 1
            Dgv_Rpt.Rows(J).Cells(1).Value = dt.Rows(J).Item("TitleName").ToString

            Dim qy As String = "Select SUM(InAmt - OutAmt) As Blc  from TblBalance As S Where rKey = '" & RegKey &
                "' and CAID > 0 and bankName = N'" & dt.Rows(J).Item("TitleName").ToString & "'" & eQry & ad_

            Dim qr2 As String = "Select SUM(bnk_Amt) as Amt From TblSale As D Where  rKey = '" + RegKey + "'" & eQry & ad_ &
                " and bankName= N'" & dt.Rows(J).Item("TitleName").ToString & "' and refund != '1' Group By TitleName"

            'TblExpense (Title,Amt,OutAmt,IDate,Store,Remark,rKey,CashBank
            'Dim qy3 As String = "Select SUM(Amt) As Blc  from TblExpense As S Where rKey = '" & RegKey &
            '    "' and CashBank = N'" & dt.Rows(J).Item("bankName").ToString & "'" & eQry & ad_

            'Dim qy4 As String = "Select SUM(bnk_Amt) As Blc  from TblSRefund As S Where rKey = '" & RegKey &
            '    "' and bankName = N'" & dt.Rows(J).Item("TitleName").ToString & "'" & eQry & ad_

            Dim BkCrd As Double = GetString_to_Double(qy)
            Dim SAmt As Double = GetString_to_Double(qr2)
            'Dim EAmt As Double = GetString_to_Double(qy3)
            Dim RAmt As Double = 0 ' GetString_to_Double(qy4)
            Dgv_Rpt.Rows(J).Cells(2).Value = (SAmt + BkCrd) - (RAmt) ' + EAmt)
            Amt += (SAmt + BkCrd) - (RAmt) ' + EAmt)
        Next
        Dgv_Rpt.DefaultCellStyle.WrapMode = DataGridViewTriState.True
        Dgv_Rpt.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
        txtTotal.Text = Tp(Amt)
    End Sub


End Class
