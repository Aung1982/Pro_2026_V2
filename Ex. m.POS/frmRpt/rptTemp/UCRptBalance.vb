Imports System.Data.SqlClient
Public Class UCRptBalance
    Public Shared U As UCRptBalance
    Public Shared Dgv_Balance As DataGridView
    Public DoSle As String
    'Public Shared S_Cbo As ComboBox
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub LoadIni()
        Dgv_Balance.DefaultCellStyle.Font = Ft9b
        Dgv_Balance.ColumnHeadersDefaultCellStyle.Font = Ft9b

        cboStore.DataSource = Store_Table
        cboStore.DisplayMember = "Store"
    End Sub
    Public Sub IniClr()
        btnProfit.BackColor = Color.White
        btnProfit.ForeColor = Color.Black

        btnBalance.BackColor = Color.White
        btnBalance.ForeColor = Color.Black

        Dgv_Balance.Visible = False
        PnlProfitLoss.Visible = False

    End Sub

    Private Sub UCRptBalance_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dgv_Balance = Me.DgvBalance

        Dgv_Balance.Location = New Point(1, 168)
        Dgv_Balance.Width = 1091
        Dgv_Balance.Height = 443

        'cboStore.Items.Clear()
        'Dim UnitKey = Store_Table.AsEnumerable().GroupBy(Function(row) row.Field(Of String)("Store"))
        'For Each Ugp In UnitKey
        '    cboStore.Items.Add(Ugp.Key)
        'Next
    End Sub

    Private Sub Std_Visi(ByVal std As Boolean)
        txtSDate.Visible = std
        Label7.Visible = std
        txtEDate.Visible = std
        Label4.Visible = std
    End Sub
    Private Sub btnProfit_Click(sender As Object, e As EventArgs) Handles btnProfit.Click
        IniClr()
        cboMonth.Visible = True
        cboYear.Visible = True
        DoSle = "Profit"
        PnlProfitLoss.Visible = True
        lblTitle.Text = btnProfit.Text
        btnProfit.BackColor = Sl_ClrM
        btnProfit.ForeColor = Color.White
        Std_Visi(False)
    End Sub

    Private Sub btnBalance_Click(sender As Object, e As EventArgs) Handles btnBalance.Click
        UCRptOut.U.Do_Dgv = "Balance"
        IniClr()
        cboMonth.Visible = False
        cboYear.Visible = False
        DoSle = "Balance"
        Dgv_Balance.Visible = True
        lblTitle.Text = btnBalance.Text
        btnBalance.BackColor = Sl_ClrM
        btnBalance.ForeColor = Color.White
        Std_Visi(True)
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Select Case DoSle
            Case "Balance"
                ReportBalance(txtSDate.Text, txtEDate.Text, cboStore.Text)
            Case "Profit"
                If cboYear.Text = "" Then
                    MsgBox("ခုနှစ်ထည့်ပါ")
                    Exit Sub
                End If
                Dim Mt As Integer = 0
                If cboMonth.Text <> "" Then
                    Mt = cboMonth.Text
                End If
                ReportProfit(cboYear.Text, Mt, cboStore.Text)
        End Select

    End Sub
    Public Sub ReportBalance(ByVal Dt1 As String, ByVal Dt2 As String, ByVal St_2 As String)
        Dgv_Balance.Rows.Clear()
        Dim St As String = ""
        Dim Sub_Qry As String = ""
        Dim Grp_Store As String = ""
        If St_2 <> "" Then
            St = " and Store = N'" & St_2 & "'"
            Sub_Qry = " and  D1.Store = S.Store"
            Grp_Store = " Group By Store "
        End If
        Dim Dt As String = " and IDate Between '" & Dt1 & "' and '" & Dt2 & "'"
        Dim DtR As String = " and RDate Between '" & Dt1 & "' and '" & Dt2 & "'"
        Dim da As SqlDataAdapter
        Dim ds As New DataSet
        Dim Stro As String = "ISNULL((Select  Sum(Qty * Price) As Amt  from TblPurchasePrice As D1 where  rKey = '" & RegKey & "'" & Sub_Qry & "),0) As RemAmt,"

        Dim P1 As String = "ISNULL((Select  Sum(Qty * Price) As Amt  from TblPurchase As D1 where  CrAID = 0 and rKey = '" & RegKey & "'" & Dt & "" & Sub_Qry & "),0) As PAmt,"
        Dim P2 As String = "ISNULL((Select  Sum(Qty) As Amt  from TblPurchase As D1 where  CrAID = 0 and rKey = '" & RegKey & "'" & Dt & "" & Sub_Qry & "),0) As PQty,"

        Dim P1F As String = "ISNULL((Select  Sum(Qty * FPrice) As Amt  from TblPurchase As D1 where  CrAID > 0 And rKey = '" & RegKey & "'" & Dt & "" & Sub_Qry & "),0) As PAmtF,"
        Dim P2F As String = "ISNULL((Select  Sum(Qty) As Amt  from TblPurchase As D1 where  CrAID > 0 and rKey = '" & RegKey & "'" & Dt & "" & Sub_Qry & "),0) As PQtyF,"

        Dim S1 As String = "ISNULL((Select  Sum(Qty * Price) As Amt  from TblSale As D1 where  rKey = '" & RegKey & "'" & Dt & "" & Sub_Qry & "),0) As SAmt,"
        Dim S2 As String = "ISNULL((Select  Sum(Qty) As Amt  from TblSale As D1 where  rKey = '" & RegKey & "'" & Dt & "" & Sub_Qry & "),0) As SQty,"
        Dim S3 As String = "ISNULL((Select  Sum(Qty * Discount) As Amt  from TblSale As D1 where  rKey = '" & RegKey & "'" & Dt & "" & Sub_Qry & "),0) As SDisc,"
        'Dim S4 As String = "ISNULL((Select  Sum(Qty * Tax) As Amt  from TblSale As D1 where  rKey = '" & RegKey & "'" & Dt & "" & Sub_Qry & "),0) As STax,"
        Dim S5 As String = "ISNULL((Select  Sum(Qty * ((Price - Discount) - PPrice)) As Amt  from TblSale As D1 where  rKey = '" & RegKey & "'" & Dt & "" & Sub_Qry & "),0) As SProfit,"

        Dim PR1 As String = "ISNULL((Select  Sum(RQty * Price) As Amt  from TblPurchase As D1 where CrAID = 0 and rKey = '" & RegKey & "'" & DtR & "" & Sub_Qry & "),0) As PRAmt,"
        Dim PR2 As String = "ISNULL((Select  Sum(RQty) As Amt  from TblPurchase As D1 where  CrAID = 0 and rKey = '" & RegKey & "'" & DtR & "" & Sub_Qry & "),0) As PRQty,"
        Dim PR3 As String = "ISNULL((Select  Sum(RQty * FPrice) As Amt  from TblPurchase As D1 where  CrAID > 0 and rKey = '" & RegKey & "'" & DtR & "" & Sub_Qry & "),0) As PRAmtF,"
        Dim PR4 As String = "ISNULL((Select  Sum(RQty) As Amt  from TblPurchase As D1 where  CrAID > 0 and rKey = '" & RegKey & "'" & DtR & "" & Sub_Qry & "),0) As PRQtyF,"

        Dim SR1 As String = "ISNULL((Select  Sum(RQty * (Price -  ISNULL(Discount,0))) As Amt  from TblSale As D1 where  rKey = '" & RegKey & "'" & DtR & "" & Sub_Qry & "),0) As SRAmt,"
        Dim SR2 As String = "ISNULL((Select  Sum(RQty) As Amt  from TblSale As D1 where  rKey = '" & RegKey & "'" & DtR & "" & Sub_Qry & "),0) As SRQty,"

        Dim Sq_ As String = "Select " & PR1 & PR2 & PR3 & PR4 & SR1 & SR2 & S1 & S2 & S3 & S5 & P1 & P2 & P1F & P2F & Stro & "SUM(Qty) As Qt from TblStock As S Where rKey = '" & RegKey & "'" & St & Grp_Store
        da = New SqlDataAdapter(Sq_, conn)
        da.Fill(ds, "E")
        If ds.Tables("E").Rows().Count > 0 Then
            For i As Integer = 0 To ds.Tables("E").Rows().Count - 1
                AddDGV("လက်ကျန်ပစ္စည်း အရေအတွက်", ds.Tables("E").Rows(i).Item("Qt"), St_2)
                AddDGV("လက်ကျန်ပစ္စည်း တန်ဘိုး", ds.Tables("E").Rows(i).Item("RemAmt"), St_2)

                AddDGV("အဝယ်ပစ္စည်း အရေအတွက်", ds.Tables("E").Rows(i).Item("PQty"), St_2)
                AddDGV("အဝယ်ပစ္စည်း တန်ဘိုး", ds.Tables("E").Rows(i).Item("PAmt"), St_2)
                If Std_Currency <> "" Then
                    AddDGV("အဝယ်ပစ္စည်း အရေအတွက် (C)", ds.Tables("E").Rows(i).Item("PQtyF"), St_2)
                    AddDGV("အဝယ်ပစ္စည်း တန်ဘိုး (C)", ds.Tables("E").Rows(i).Item("PAmtF"), St_2)
                End If
                AddDGV("အရောင်းပစ္စည်း အရေအတွက်", ds.Tables("E").Rows(i).Item("SQty"), St_2)
                AddDGV("အရောင်းပစ္စည်း တန်ဘိုး", ds.Tables("E").Rows(i).Item("SAmt"), St_2)
                AddDGV("လျော့ငွေ", ds.Tables("E").Rows(i).Item("SDisc"), St_2)
                'AddDGV("အခွန်", ds.Tables("E").Rows(i).Item("STax"), St_2)
                AddDGV("ရောင်းရငွေပေါင်း", ds.Tables("E").Rows(i).Item("SAmt"), St_2) '+ ds.Tables("E").Rows(i).Item("STax")
                AddDGV("ပစ္စည်းအရောင်းမှ အမြတ်ငွေ", ds.Tables("E").Rows(i).Item("SProfit"), St_2)

                AddDGV("အဝယ်ပြန်ပို့ အရေအတွက်", ds.Tables("E").Rows(i).Item("PRQty"), St_2)
                AddDGV("အဝယ်ပြန်ပို့ တန်ဘိုး", ds.Tables("E").Rows(i).Item("PRAmt"), St_2)
                If Std_Currency <> "" Then
                    AddDGV("အဝယ်ပြန်ပို့ အရေအတွက် (C)", ds.Tables("E").Rows(i).Item("PRQtyF"), St_2)
                    AddDGV("အဝယ်ပြန်ပို့ တန်ဘိုး (C)", ds.Tables("E").Rows(i).Item("PRAmtF"), St_2)
                End If
                AddDGV("အရောင်းပြန်ဝင် အရေအတွက်", ds.Tables("E").Rows(i).Item("SRQty"), St_2)
                AddDGV("အရောင်းပြန်ဝင် တန်ဘိုး", ds.Tables("E").Rows(i).Item("SRAmt"), St_2)
            Next
        End If

        'Customer
        Dim da2 As SqlDataAdapter
        Dim ds2 As New DataSet
        Dim PAmt As String = " ISNULL((Select Sum(InAmt) from TblBalance As D1 where D1.CAID = S.AID  and rKey = '" & RegKey & "' " & St & " Group By D1.CAID),0)"
        Dim BuyAmt As String = "(ISNULL((Select (Sum((Price - Discount) * Qty) ) from TblSale As D1 where D1.CID = S.AID and rKey = '" & RegKey & "' " & St & " Group by D1.CID),0) +  S.OAmt) - " '+ Sum(Tax * Qty)
        Dim Sql_ As String = "Select (" & BuyAmt & PAmt & ") As Blc from TblCProfile As S Where rKey = '" & RegKey & "'"
        Dim CustAmt As Double = 0
        da2 = New SqlDataAdapter(Sql_, conn)
        da2.Fill(ds2, "F")
        If ds2.Tables("F").Rows().Count > 0 Then
            For i As Integer = 0 To ds2.Tables("F").Rows().Count - 1
                CustAmt += ds2.Tables("F").Rows(i).Item("Blc")
            Next
        End If
        AddDGV("ဖေါက်သည်ထံမှ စုစုပေါင်းရရန်ရှိ", CustAmt, "")

        'TblBalance  AID, IDate, VNo, InAmt, OutAmt, InAmtC, OutAmtC, DisAmt, DisAmtC, SAID, CAID, Abt, Remark, CrAID, CrRate, rKey, Store, Edit_Std
        Dim da3 As SqlDataAdapter
        Dim ds3 As New DataSet
        Dim Sql_3 As String = "Select ISNULL(Sum(ISNULL(InAmt,0) - ISNULL(DisAmt,0)),0)  As Blc from TblBalance As S Where rKey = '" & RegKey & "' and CAID > 0 " & St & Dt
        da3 = New SqlDataAdapter(Sql_3, conn)
        da3.Fill(ds3, "F")
        If ds3.Tables("F").Rows().Count > 0 Then
            For i As Integer = 0 To ds3.Tables("F").Rows().Count - 1
                AddDGV("ဖေါက်သည်မှ သွင်းငွေ", ds3.Tables("F").Rows(i).Item("Blc"), St_2)
            Next
        End If
        'Supplier
        Dim da4 As SqlDataAdapter
        Dim ds4 As New DataSet
        Dim PAmtS As String = " ISNULL((Select Sum(OutAmt) from TblBalance As D1 where D1.SAID = S.AID " & St & " and rKey = '" & RegKey & "' Group By D1.SAID),0)"
        Dim BuyAmtS As String = "(ISNULL((Select Sum(Price * Qty) from TblPurchase As D1 where D1.SID = S.AID " & St & " and rKey = '" & RegKey & "' Group by D1.SID),0) +  ISNULL(S.OAmt,0)) - "

        Dim PAmtCS As String = " ISNULL((Select Sum(OutAmtC) from TblBalance As D1 where D1.SAID = S.AID " & St & " and rKey = '" & RegKey & "' Group By D1.SAID),0)"
        Dim BuyAmtCS As String = "(ISNULL((Select Sum(FPrice * Qty) from TblPurchase As D1 where D1.SID = S.AID " & St & " and rKey = '" & RegKey & "'  Group by D1.SID),0) +  ISNULL(S.FAmt,0)) - "
        Dim Sql_S As String = "Select (" & BuyAmtS & PAmtS & ") As Blc,(" & BuyAmtCS & PAmtCS & ") As Blc2 from TblSProfile As S Where rKey = '" & RegKey & "'"

        Dim SupAmt As Double = 0
        Dim SupAmtF As Double = 0
        da4 = New SqlDataAdapter(Sql_S, conn)
        da4.Fill(ds4, "F")
        If ds4.Tables("F").Rows().Count > 0 Then
            For i As Integer = 0 To ds4.Tables("F").Rows().Count - 1
                SupAmt += ds4.Tables("F").Rows(i).Item("Blc")
                SupAmtF += ds4.Tables("F").Rows(i).Item("Blc2")
            Next
        End If
        AddDGV("ကုန်သွင်းသူ စုစုပေါင်းပေးရန်ရှိ", SupAmt, "")
        If Std_Currency <> "" Then AddDGV("ကုန်သွင်းသူ စုစုပေါင်းပေးရန်ရှိ (C)", SupAmtF, "")

        'TblBalance  AID, IDate, VNo, InAmt, OutAmt, InAmtC, OutAmtC, DisAmt, DisAmtC, SAID, CAID, Abt, Remark, CrAID, CrRate, rKey, Store, Edit_Std
        Dim da5 As SqlDataAdapter
        Dim ds5 As New DataSet
        Dim Sql_5 As String = "Select ISNULL(Sum(ISNULL(OutAmt,0) - ISNULL(DisAmt,0)),0)  As Blc,ISNULL(Sum(ISNULL(OutAmtC,0) - ISNULL(DisAmtC,0)),0) As Blc2 from TblBalance As S Where rKey = '" & RegKey & "' and SAID > 0 " & St & Dt
        da5 = New SqlDataAdapter(Sql_5, conn)
        da5.Fill(ds5, "F")
        If ds5.Tables("F").Rows().Count > 0 Then
            For i As Integer = 0 To ds5.Tables("F").Rows().Count - 1
                AddDGV("ကုန်သွင်းသူသို့ ပေးငွေ", ds5.Tables("F").Rows(i).Item("Blc"), St_2)
                If Std_Currency <> "" Then AddDGV("ကုန်သွင်းသူသို့ ပေးငွေ (C)", ds5.Tables("F").Rows(i).Item("Blc2"), St_2)
            Next
        End If
        'Staff

        'Dim da6 As SqlDataAdapter
        'Dim ds6 As New DataSet
        'Dim Q1 As String = "(ISNULL((Select  Sum(InAmt) As Amt from TblStfData As D where D.StfAID = S.AID " & St & " and rKey = '" & RegKey & "' Group By D.StfAID),0) "
        'Dim Q2 As String = " - ISNULL((Select  Sum(OutAmt) As Amt from TblStfData As D where D.StfAID = S.AID " & St & " and rKey = '" & RegKey & "' Group By D.StfAID),0)) "
        'Dim Sq_stf As String = "Select (" & Q1 & Q2 & ") As Blc from TblStfProfile  As S Where rKey = '" & RegKey & "'"
        'Dim Stf_Amt As Double = 0
        'da6 = New SqlDataAdapter(Sq_stf, conn)
        'da6.Fill(ds6, "E")
        'If ds6.Tables("E").Rows().Count > 0 Then
        '    For i As Integer = 0 To ds6.Tables("E").Rows().Count - 1
        '        Stf_Amt += ds6.Tables("E").Rows(i).Item("Blc")
        '    Next
        'End If
        'If Stf_Amt > 0 Then
        '    AddDGV("ဝန်ထမ်းထံမှ ရရန်ရှိ", Stf_Amt, "")
        'Else
        '    AddDGV("ဝန်ထမ်းသို့ ပေးရန်ရှိ", -1 * Stf_Amt, "")
        'End If

        'TblUsgDmg AID, IDate, Barcode, StockName, Catg, Qty, SPrice, Store, rKey, PPrice, UName, Remark, U_Std
        Dim da8 As SqlDataAdapter
        Dim ds8 As New DataSet
        Dim Sq_DmgUs As String = "Select ISNULL(SUM(ISNULL(Qty,0) * ISNULL(SPrice,0)),0) As Amt,ISNULL(Sum(Qty),0) As Qt   from TblUsgDmg  As S Where rKey = '" & RegKey & "'" & Dt & St & " and U_Std = 1"
        da8 = New SqlDataAdapter(Sq_DmgUs, conn)
        da8.Fill(ds8, "E")
        If ds8.Tables("E").Rows().Count > 0 Then
            AddDGV("ပစ္စည်းယူသုံး အရေအတွက်", ds8.Tables("E").Rows(0).Item("Qt"), St_2)
            AddDGV("ပစ္စည်းယူသုံး တန်ဘိုး", ds8.Tables("E").Rows(0).Item("Amt"), St_2)
        End If

        Dim da9 As SqlDataAdapter
        Dim ds9 As New DataSet
        Dim Sq_Dmg As String = "Select ISNULL(SUM(ISNULL(Qty,0) * ISNULL(SPrice,0)),0) As Amt,ISNULL(Sum(Qty),0) As Qt   from TblUsgDmg  As S Where rKey = '" & RegKey & "'" & Dt & St & " and U_Std = 2"
        da9 = New SqlDataAdapter(Sq_Dmg, conn)
        da9.Fill(ds9, "E")
        If ds9.Tables("E").Rows().Count > 0 Then
            AddDGV("ပျက်စီးဆုံးရှုံး အရေအတွက်", ds9.Tables("E").Rows(0).Item("Qt"), St_2)
            AddDGV("ပျက်စီးဆုံးရှုံး တန်ဘိုး", ds9.Tables("E").Rows(0).Item("Amt"), St_2)
        End If

        'စာရင်းဖွင့် ငွေသား
        'စာရင်းပိတ် ငွေသား
        Dim da7 As SqlDataAdapter
        Dim ds7 As New DataSet
        Dim Sq_InOut As String = "Select ISNULL(Sum(ISNULL(OutAmt,0) - ISNULL(DisAmt,0)),0) As OAmt,ISNULL(Sum(ISNULL(OutAmtC,0) - ISNULL(DisAmtC,0)),0) As OAmtC,ISNULL(Sum(ISNULL(InAmt,0) - ISNULL(DisAmt,0)),0) As IAmt from TblBalance  As S Where rKey = '" & RegKey & "' and Edit_Std = '0' and SAID = '0' and CAID = '0'" & Dt & St
        da7 = New SqlDataAdapter(Sq_InOut, conn)
        da7.Fill(ds7, "E")
        If ds7.Tables("E").Rows().Count > 0 Then
            AddDGV("အခြားထွက်ငွေပေါင်း", ds7.Tables("E").Rows(0).Item("OAmt"), St_2)
            If Std_Currency <> "" Then AddDGV("အခြားထွက်ငွေပေါင်း (C)", ds7.Tables("E").Rows(0).Item("OAmtC"), St_2)
            AddDGV("အခြားဝင်ငွေပေါင်း", ds7.Tables("E").Rows(0).Item("IAmt"), St_2)
        End If
        'UCRptExcelPrint.U.txtRptType.Text = "Final Report"
    End Sub
    Public Sub AddDGV(ByVal Abt As String, ByVal InAmt As String, ByVal Store As String) ', ByVal cl As Color)
        Try
            Dim Row As Integer = Dgv_Balance.Rows.Count - 1
            Dgv_Balance.Rows.Add()
            Dgv_Balance.Rows(Row).Cells(0).Value = (Row + 1)
            'End If
            Dgv_Balance.Rows(Row).Cells(1).Value = Abt
            If InAmt <> "" Then
                Dgv_Balance.Rows(Row).Cells(2).Value = ChangeNumber(InAmt)
            Else
                Dgv_Balance.Rows(Row).Cells(2).Value = InAmt
            End If
            Dgv_Balance.Rows(Row).Cells(3).Value = Store
            Dgv_Balance.Rows(Row).Height = 30
        Catch ex As Exception

        End Try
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

        If Year_ <> "" And Month_.ToString <> "" Then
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
        If Month_.ToString = "" Then
            Dim yr As Integer = ChangeNumber(Year_)
            Dy_Opening = DateSerial(yr, 1, 1)
            Dy_Current = DateSerial(yr, 12, 31)
            F_Month = 12
        End If

        Dim Ck_Op As String = GetID_to_String("Select Top(1) StName From TblSOpening Where IDate = '" & Dy_Opening.AddDays(0) & "'" & StoreStOpeinig)
        If Ck_Op = "" Then
            MsgBox("စာရင်းဖွင့် Stock လက်ကျန်မရှိပါ")
            Exit Sub
        End If

        Dim Ck_Close As String = GetID_to_String("Select Top(1) StName From TblSOpening Where IDate = '" & Dy_Current & "'" & StoreStOpeinig)
        If Ck_Close = "" Then
            MsgBox("စာရင်းပိတ် Stock လက်ကျန်မရှိပါ")
            Exit Sub
        End If

        Dim StOpening As Double = GetString_to_Double("Select  SUM(ISNULL(Amt,0)) As Amt From TblSOpening Where IDate = '" & Dy_Opening.AddDays(0) & "'" & StoreStOpeinig)
        Dim StClosing As Double = GetString_to_Double("Select  SUM(ISNULL(Amt,0)) As Amt From TblSOpening Where IDate = '" & Dy_Current & "'" & StoreStOpeinig)
        'SUM(Qty * Price) as Total,SUM(Qty * ISNULL(FPrice,0)) as FTotal
        'Dim P_Std As String = "CASE WHEN ISNULL(CrAID,0) > 0 THEN SUM(Qty * ISNULL(FPrice,0)) ELSE SUM(Qty * Price) END As BPrice"
        Dim P1 As Double = GetString_to_Double("Select SUM(Qty * Price) As Amt From TblPurchase Where IDate Between '" & Dy_Opening.AddDays(0) & "' and '" & Dy_Current & "'" & StoreStOpeinig)
        Dim P2 As Double = GetString_to_Double("Select SUM(Qty * (ISNULL(FPrice,0) * CrRate)) As Amt From TblPurchase Where IDate Between '" & Dy_Opening.AddDays(0) & "' and '" & Dy_Current & "'" & StoreStOpeinig)
        Dim StPurchase As Double = P1 + P2
        Dim StRevenue As Double = GetString_to_Double("Select SUM(Qty * (Price - ISNULL(Discount,0))) as Total From TblSale Where IDate Between '" & Dy_Opening.AddDays(0) & "' and '" & Dy_Current & "'" & StoreStOpeinig)
        ' + ISNULL(Tax,0)
        'AddDgv("Revenue", StStore, StRevenue, "", Color.White)
        txtSellAmt.Text = Tp(StRevenue)
        'Dim C_OthOut As String = "Select ISNULL(Sum(ISNULL(OutAmt,0) - ISNULL(DisAmt,0)),0) As OAmtC"
        'C_OthOut = C_OthOut & " from TblBalance  As S Where rKey = '" & RegKey & "' and IDate = '" & LoginDate & "' and Store = N'" & cboStation.Text & "' and InOutType = '5'"
        'txtOthOut.Text = GetString_to_Double(C_OthOut)

        'Dim Vc_Amt As Double = GetString_to_Double("Select ISNULL(Sum(ISNULL(OutAmt,0) - ISNULL(DisAmt,0)),0) As OAmtC From TblBalance Where IDate Between '" & Dy_Opening.AddDays(0) & "' and '" & Dy_Current & "' and VcFc = '1'" & StoreStOpeinig)

        Dim COGS As Double = ((StOpening + StPurchase) - StClosing) '+ Vc_Amt
        'AddDgv("COGS (Cost of Goods Sold)", StStore, COGS, "", Color.White)
        txtCOGS.Text = Tp(COGS)
        Dim GP As Double = StRevenue - COGS
        txtGp.Text = Tp(GP)
        'AddDGV("Gross Profit (GP)", StStore, GP, StRevenue, Color.LightBlue)
        'အခြားအသုံးစာရင်း ငွေစာရင်းခေါင်းစဉ်အလိုက်
        Dim Other_Cost As Double = OtherCost("Select ISNULL(Sum(ISNULL(OutAmt,0) - ISNULL(DisAmt,0)),0) As OAmtC From TblBalance Where IDate Between '" & Dy_Opening.AddDays(0) & "' and '" & Dy_Current & "' and VcFc = '2'" & StoreStOpeinig, StStore)
        txtExpense.Text = Tp(Other_Cost)
        'Depecration အတွက် ထည့်ရန်
        Dim Fixed_Cost As Double = Dept_Fix_PL(Dy_Opening.AddDays(0), StoreStOpeinig, F_Month, StStore)
        ' Dim FixItem As Double = Dept_Fix_PL(Dy_Opening.AddDays(0), StoreDept, F_Month)
        '"INSERT INTO TbFixedAccess (IDate,Store,Title,PrdMonth,LstDate,Amount,PerAmt,Remark,rKey) values ('"
        txtFix.Text = Tp(Fixed_Cost)
        Dim TFixedCost As Double = Other_Cost + Fixed_Cost
        'AddDgv("Total Fixed Cost", StStore, TFixedCost, StRevenue, Color.White)

        'AddDGV("Net Profit", StStore, GP - TFixedCost, StRevenue, Color.LightBlue)
        txtProfit.Text = Tp(GP - TFixedCost)
        'InOutType = 7
        'TblBalance (IDate,VNo,InAmt,OutAmt,InAmtC,OutAmtC,DisAmt,DisAmtC,SAID,CAID,Abt,Remark,CrAID,CrRate,Store,Edit_Std,InOutType,rKey)
        Dim Other_Income As Double = GetString_to_Double("Select ISNULL(Sum(ISNULL(InAmt,0) - ISNULL(DisAmt,0)),0) As OAmtC From TblBalance Where IDate Between '" & Dy_Opening.AddDays(0) & "' and '" & Dy_Current & "' and InOutType = '7'" & StoreStOpeinig)
        'AddDGV("Other Income", StStore, Other_Income, "", Color.White)
        txtOthIn.Text = Tp(Other_Income)
        'AddDGV("TOTAL", StStore, Other_Income + (GP - TFixedCost), StRevenue, Color.LightGreen)
        txtTotal.Text = Tp(Other_Income + (GP - TFixedCost))
        'Dim Staff_Cost As Double = GetString_to_Double("Select ISNULL(Sum(ISNULL(OutAmt,0) - ISNULL(DisAmt,0)),0) As OAmtC From TblBalance Where IDate Between '" & Dy_Opening.AddDays(0) & "' and '" & Dy_Current & "' and Hr = '1'" & StoreStOpeinig)
        'AddDgv("ဝန်ထမ်းနှင့်သက်ဆိုင်သောစာရိတ် (HR)", "မှတ်ချက်", Staff_Cost, StRevenue, Color.LightGray)

    End Sub
    Private Function Dept_Fix_PL(ByVal SDt As String, ByVal StoStr As String, ByVal NumMonth As Integer, ByVal Store As String) As Double
        Dim Rtn As Double = 0
        ' '"INSERT INTO TbFixedAccess (IDate,Store,Title,PrdMonth,LstDate,Amount,PerAmt,Remark,rKey) values ('"
        Dim da As SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim Sq As String = "Select Title,ISNULL(PrdMonth,0) As InAmt,AID,Store,Remark From TbFixedAccess Where LstDate >='" & SDt & "' and IDate <= '" & SDt & "'" & StoStr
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
                    If GetString_to_ID("Select Top(1) AID From TbFixedAccess AS S Where LstDate >='" & New_Dt & "' and IDate <= '" & New_Dt & "'" & StoStr & " and AID = '" & ds.Tables("A").Rows(J).Item("AID") & "'") > 0 Then
                        Multip_Month += 1
                    End If
                Next
            End If
            '###
            Dim Amt_ As Double = ds.Tables("A").Rows(J).Item("InAmt") * Multip_Month
            Rtn += Amt_
            If Amt_ <> 0 Then
                Dim Dpc As String = ds.Tables("A").Rows(J).Item("Title").ToString & " (" & ds.Tables("A").Rows(J).Item("Remark").ToString & ") [  " & Multip_Month & " လအတွက် ]"
                'AddDgv(Dpc, Store, Amt_, "", Color.White)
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

End Class
