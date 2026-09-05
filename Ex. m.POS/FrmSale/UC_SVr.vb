Imports System.Threading
Imports Microsoft.VisualBasic.ApplicationServices
Imports Newtonsoft.Json.Linq

Public Class UC_SVr

    Public Shared U As UC_SVr
    Public Shared Dgv_Refund, Dgv_Vr As DataGridView
    Dim V_lbl() As String
    Dim Lbl_Dta() As String
    Dim Lbl_P() As String
    Dim ChPrice_CAmt As Double
    Dim ChPrice_BAmt As Double
    Dim ChPrice_AID As Integer
    Dim ChPrice_VNo_StName As String
    Dim rtnType As String
    Public Shared SelectedVouNo, SelectDeliID As String
    Public Shared dt_Refund As DataTable = New DataTable()

    'Sale Cancel V2 retry identity.
    Private _saleCancelV2ClientRequestId As Guid = Guid.Empty
    Private _saleCancelV2SaleId As Long = 0

    Private Function GetSaleCancelV2ClientRequestId(ByVal saleId As Long) As Guid
        If _saleCancelV2ClientRequestId = Guid.Empty OrElse _saleCancelV2SaleId <> saleId Then
            _saleCancelV2ClientRequestId = Guid.NewGuid()
            _saleCancelV2SaleId = saleId
        End If
        Return _saleCancelV2ClientRequestId
    End Function

    Private Sub ResetSaleCancelV2ClientRequestId()
        _saleCancelV2ClientRequestId = Guid.Empty
        _saleCancelV2SaleId = 0
    End Sub
    Public Sub New()
        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
            'Throw New Exception("UCRegisterItem must be created on STA thread")
            Exit Sub
        End If
        InitializeComponent()
        U = Me
    End Sub
    Public Async Sub ReportSellByDate(ByVal v1 As String)
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("VrNo") = v1
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = Await PostJsonToApi_DT("Sale/ReportSellByDate_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            Prt_Vr_DGV_2.Rows.Clear()
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                '#############
                For j = 0 To dt.Rows.Count - 1
                    Prt_Vr_DGV_2.Rows.Add()
                    Prt_Vr_DGV_2.Rows(j).Cells(0).Value = dt.Rows(j).Item("Row").ToString
                    Prt_Vr_DGV_2.Rows(j).Cells(1).Value = dt.Rows(j).Item("Description").ToString & dt.Rows(j).Item("foc").ToString
                    If dt.Rows(j).Item("Description").ToString = "ယခင်ကျန်ငွေ" Then
                        Prt_Vr_DGV_2.Rows(j).Cells(2).Value = ""
                        Prt_Vr_DGV_2.Rows(j).Cells(3).Value = ""
                        Prt_Vr_DGV_2.Rows(j).Cells(5).Value = ""
                    Else
                        Prt_Vr_DGV_2.Rows(j).Cells(2).Value = dt.Rows(j).Item("Qty").ToString
                        Prt_Vr_DGV_2.Rows(j).Cells(3).Value = Tp2(dt.Rows(j).Item("Price"))
                        Prt_Vr_DGV_2.Rows(j).Cells(5).Value = Tp2(dt.Rows(j).Item("Discount"))
                    End If
                    Prt_Vr_DGV_2.Rows(j).Cells(4).Value = Tp2(dt.Rows(j).Item("Amount"))
                    Prt_Vr_DGV_2.Rows(j).Cells(6).Value = dt.Rows(j).Item("duPriceName").ToString
                    Prt_Vr_DGV_2.Rows(j).Cells(7).Value = dt.Rows(j).Item("foc").ToString

                Next
                'lblAmount.Text = Tp(total)

                ReDim Lbl_P(9)
                Lbl_P(0) = dt.Rows(0).Item("L_SubTotal").ToString
                Lbl_P(1) = dt.Rows(0).Item("L_Discount").ToString
                Lbl_P(2) = dt.Rows(0).Item("L_FOC").ToString
                Lbl_P(3) = dt.Rows(0).Item("L_Tax").ToString
                Lbl_P(4) = dt.Rows(0).Item("L_Total").ToString
                Lbl_P(5) = dt.Rows(0).Item("L_Cash").ToString
                Lbl_P(6) = dt.Rows(0).Item("L_Change").ToString
                Lbl_P(7) = dt.Rows(0).Item("L_PrvAmt").ToString
                Lbl_P(8) = dt.Rows(0).Item("L_TotalRemain").ToString
                Lbl_P(9) = ""

                VouFooterList = New List(Of Tuple(Of String, String, Boolean))()
                VouFooterList.Add(Tuple.Create(dt.Rows(0).Item("L_SubTotal").ToString, dt.Rows(0).Item("D_SubTotal").ToString, False))
                If dt.Rows(0).Item("L_Discount").ToString <> "" Then VouFooterList.Add(Tuple.Create(dt.Rows(0).Item("L_Discount").ToString, dt.Rows(0).Item("D_Discount").ToString, False))
                If dt.Rows(0).Item("L_FOC").ToString <> "" Then VouFooterList.Add(Tuple.Create(dt.Rows(0).Item("L_FOC").ToString, dt.Rows(0).Item("D_FOC").ToString, False))
                If dt.Rows(0).Item("L_Tax").ToString <> "" Then VouFooterList.Add(Tuple.Create(dt.Rows(0).Item("L_Tax").ToString, dt.Rows(0).Item("D_Tax").ToString, False))
                If dt.Rows(0).Item("L_Total").ToString <> "" Then VouFooterList.Add(Tuple.Create(dt.Rows(0).Item("L_Total").ToString, dt.Rows(0).Item("D_Total").ToString, True))
                If dt.Rows(0).Item("L_Cash").ToString <> "" Then VouFooterList.Add(Tuple.Create(dt.Rows(0).Item("L_Cash").ToString, dt.Rows(0).Item("D_Cash").ToString, False))
                If dt.Rows(0).Item("L_Change").ToString <> "" Then VouFooterList.Add(Tuple.Create(dt.Rows(0).Item("L_Change").ToString, dt.Rows(0).Item("D_Change").ToString, False))
                If dt.Rows(0).Item("L_PrvAmt").ToString <> "" Then VouFooterList.Add(Tuple.Create(dt.Rows(0).Item("L_PrvAmt").ToString, dt.Rows(0).Item("D_PrvAmt").ToString, False))
                If dt.Rows(0).Item("L_TotalRemain").ToString <> "" Then VouFooterList.Add(Tuple.Create(dt.Rows(0).Item("L_TotalRemain").ToString, dt.Rows(0).Item("D_TotalRemain").ToString, False))
                ReDim Lbl_Dta(9)
                Lbl_Dta(0) = dt.Rows(0).Item("D_SubTotal").ToString
                Lbl_Dta(1) = dt.Rows(0).Item("D_Discount").ToString
                Lbl_Dta(2) = dt.Rows(0).Item("D_FOC").ToString '"" PrvAmt
                Lbl_Dta(3) = dt.Rows(0).Item("D_Tax").ToString
                Lbl_Dta(4) = dt.Rows(0).Item("D_Total").ToString
                Lbl_Dta(5) = dt.Rows(0).Item("D_Cash").ToString
                Lbl_Dta(6) = dt.Rows(0).Item("D_Change").ToString
                Lbl_Dta(7) = dt.Rows(0).Item("D_PrvAmt").ToString
                Lbl_Dta(8) = dt.Rows(0).Item("D_TotalRemain").ToString
                Lbl_Dta(9) = ""
                'L_SubTotal, L_Discount, L_FOC, L_Tax, L_Total, L_Cash, L_Change, L_PrvAmt, L_TotalRemain, D_SubTotal, D_Discount, D_FOC, D_Tax, D_Total, D_Cash, D_Change,
                '             D_PrvAmt, D_TotalRemain
                ReDim V_lbl(8)

                V_lbl(0) = dt.Rows(0).Item("CName").ToString
                V_lbl(1) = dt.Rows(0).Item("CAddress").ToString
                V_lbl(2) = dt.Rows(0).Item("CPh").ToString
                V_lbl(3) = dt.Rows(0).Item("VrNo").ToString
                V_lbl(4) = dt.Rows(0).Item("DTime").ToString
                V_lbl(5) = dt.Rows(0).Item("Cashier").ToString
                V_lbl(6) = "" 'Tp(ChangeNumber(txtTotalQty.Text))
                V_lbl(7) = "0"
                V_lbl(8) = ""
                lblName.Text = dt.Rows(0).Item("CName").ToString
                'lblVrNo.Text = dt.Rows(0).Item("VrNo").ToString
                Global_Print(Lbl_P, Lbl_Dta, V_lbl, True, x_PrinterName, x_CrPrintVrSize, V_lbl(0), 1, x_CrPrintStyle, x_VrInDis)
                Prt_Vr_DGV_2.Rows.Clear()
                lblName.Text = ""
                'lblVrNo.Text = ""
                lblAmount.Text = "0"

            Else
                MsgBox("အရောင်း ဘောင်ချာမရှိပါ ( " & v1 & " )  reprint ထုတ်လို့မရပါ။")
            End If
        Catch ex As Exception
        End Try
    End Sub
    Private Sub ReprintVr()
        MenuStrip1.Hide()
        If P_s_RePrint = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        Dgv_Refund.Rows.Clear()
        empty()

        With FrmYesNoDiaglo
            .lblStatus.Text = "Sale Voucher Reprint?"
            .ShowDialog()
            If .isYes Then
                'Dim v_ As String = Dgv_Vr.CurrentRow.Cells(2).Value.ToString
                ReportSellByDate(SelectedVouNo)
                SelectedVouNo = ""
                SelectDeliID = ""
            End If
        End With

    End Sub
    Private Sub ChangeCashBank()
        MenuStrip1.Hide()
        If P_s_EdCB = 0 Then
            With FrmNoData
                .data_ = ("Not Allowed!")
                .ShowDialog()
            End With
            'MsgBox("Not Allowed!")
            Exit Sub
        End If
        Try
            Dgv_Refund.Rows.Clear()

            Dim gDate As String = Dgv_Vr.CurrentRow.Cells(1).Value.ToString
            Dim dateFormat As String = "yyyy-MM-dd" '"dd/MM/yyyy"
            Dim convertedDate As DateTime = DateTime.ParseExact(gDate, dateFormat, System.Globalization.CultureInfo.InvariantCulture)
            If convertedDate <> Today.Date Then
                With FrmNoData
                    .data_ = ("တနေ့တာအတွင်း ကျော်လွန်၍ ပြင်မရပါ။")
                    .ShowDialog()
                End With
                'MsgBox("တနေ့တာအတွင်း ကျော်လွန်၍ ပြင်မရပါ။")
                Exit Sub
            End If

            Dim getStd As String = Dgv_Vr.CurrentRow.Cells(6).Value.ToString
            Dim ChangeStd As String = "BANK ဖြင့် ပေးငွေသို့ ပြောင်းမည်?"
            Dim toCh As String = "BANK"
            If getStd <> "CASH" Then
                ChangeStd = "CASH ဖြင့် ပေးငွေသို့ ပြောင်းမည်?"
                toCh = "CASH"
            End If

            With FrmYesNoDiaglo
                .lblStatus.Text = ChangeStd
                .ShowDialog()
                If .isYes Then
                    SelectedVouNo = ""
                    Dim rtn As String = BankCashChange(SelectedVouNo, toCh)
                    With FrmNoData
                        .data_ = rtn
                        .ShowDialog()
                    End With
                End If
            End With
        Catch ex As Exception
            With FrmNoData
                .data_ = ("error! " & ex.Message)
                .ShowDialog()
            End With
            'MsgBox("error! " & ex.Message)
        End Try
    End Sub
    Public Function BankCashChange(ByVal v1 As String, ByVal toChange As String) As String
        Try
            Dim BName As String = ""
            If toChange <> "CASH" Then
                With FrmRefundCashBank
                    .ShowDialog()
                    If .isReturn = False Then Exit Function
                    BName = .cboBankName.Text
                End With

                If BName = "" Then
                    With FrmNoData
                        .data_ = ("Bank Name is empty!")
                        .ShowDialog()
                    End With
                    'MsgBox("Bank Name is empty!")
                    Exit Function
                End If
            End If

            Dim jsonObjectnew As New JObject()
            jsonObjectnew("Vno") = v1
            jsonObjectnew("toChange") = toChange
            jsonObjectnew("BName") = BName
            jsonObjectnew("RegAcNo") = RegAcNo
            jsonObjectnew("RegKey") = RegKey
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/BankCashChange", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    If toChange = "CASH" Then
                        Dgv_Vr.CurrentRow.Cells(6).Value = "CASH"
                        lblCashBank.Text = "CASH"
                    Else
                        Dgv_Vr.CurrentRow.Cells(6).Value = BName
                        lblCashBank.Text = BName
                    End If
                End If
                Return responseDictnew("message").ToString()

            End If
        Catch ex As Exception
            With FrmNoData
                .data_ = ("Error: " & ex.Message)
                .ShowDialog()
            End With
            'Return ("Error: " & ex.Message)
        End Try
    End Function
    Private Sub ChangeCashier()
        MenuStrip1.Hide()
        If P_s_EdStaff = 0 Then
            With FrmNoData
                .data_ = ("Not Allowed!")
                .ShowDialog()
            End With
            'MsgBox("Not Allowed!")
            Exit Sub
        End If
        Dgv_Refund.Rows.Clear()
        'DgvRefundedItem.Rows.Clear()
        Try
            Dim gDate As String = Dgv_Vr.CurrentRow.Cells(1).Value.ToString
            Dim dateFormat As String = "yyyy-MM-dd" ' "dd/MM/yyyy"
            Dim convertedDate As DateTime = DateTime.ParseExact(gDate, dateFormat, System.Globalization.CultureInfo.InvariantCulture)
            If convertedDate <> Today.Date Then
                With FrmNoData
                    .data_ = ("တနေ့တာအတွင်း ကျော်လွန်၍ ပြင်မရပါ။")
                    .ShowDialog()
                End With
                'MsgBox("တနေ့တာအတွင်း ကျော်လွန်၍ ပြင်မရပါ။")
                Exit Sub
            End If

            With FrmYesNoDiaglo
                .lblStatus.Text = "အရောင်းဝန်ထမ်း အမည်ပြင်မည်?"
                .ShowDialog()
                If .isYes Then
                    SelectedVouNo = ""
                    Dim rtn As String = CashierChange(SelectedVouNo)
                    With FrmNoData
                        .data_ = rtn
                        .ShowDialog()
                    End With
                    'MsgBox(rtn)
                End If
            End With

        Catch ex As Exception
            With FrmNoData
                .data_ = ("error! " & ex.Message)
                .ShowDialog()
            End With
            'MsgBox("error! " & ex.Message)
        End Try
    End Sub
    Public Function CashierChange(ByVal v1 As String) As String
        Try
            Dim CName As String = ""
            With FrmChangeStaffGetName
                .ShowDialog()
                CName = .cboBankName.Text
            End With
            Dim jsonObjectnew As New JObject()
            jsonObjectnew("Vno") = v1
            jsonObjectnew("CName") = CName
            jsonObjectnew("RegAcNo") = RegAcNo
            jsonObjectnew("RegKey") = RegKey
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/CashierChange", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    Dgv_Vr.CurrentRow.Cells(7).Value = CName
                    lblSalePerson.Text = CName
                End If
                Return responseDictnew("message").ToString()
            End If

        Catch ex As Exception
            Return ("Error: " & ex.Message)
        End Try
    End Function
    Public Async Function SalePriceChange(ByVal v1 As String) As Task(Of String)
        Try
            Dim CAID_ As Integer = 0
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("Vno") = v1
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = Await PostJsonToApi_DT("Sale/SalePriceChange_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                With FrmNoData
                    .data_ = (api.Message & " (Code: " & api.ErrorCode & ")")
                    .ShowDialog()
                End With
                'MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
                Return False
            End If

            If dt.Rows().Count > 0 Then
                ChPrice_CAmt = dt.Rows(0).Item("csh_Amt")
                ChPrice_BAmt = dt.Rows(0).Item("bnk_Amt")
                ChPrice_AID = dt.Rows(0).Item("AID")
                CAID_ = dt.Rows(0).Item("CID")
                ChPrice_VNo_StName = "Vou. " & dt.Rows(0).Item("VNo").ToString & ", Stock Name: " &
                    dt.Rows(0).Item("StockName").ToString
            Else
                Return "Invalid Voucher!"
            End If
            If ChPrice_CAmt > 0 And ChPrice_BAmt > 0 Then
                Return "Bank နှင့် Cash ပေးချေထားသော ဘောင်ချာကို ပြင်မရပါ။"
            End If
            If CAID_ > 0 Then
                Return "အကြွေးရောင်းထားသော ပစ္စည်းကို ဈေးနှုန်း ပြင်မရပါ။"
            Else
                Return ""
            End If

        Catch ex As Exception
            Return ("Error: " & ex.Message)
        End Try
    End Function
    Private Sub DgvMoney()
        If x_VrInPoint = True Then
            DgvVr.Columns(5).DefaultCellStyle.Format = "N2"

            Dgv_Refund.Columns(2).DefaultCellStyle.Format = "N2"
            Dgv_Refund.Columns(3).DefaultCellStyle.Format = "N2"

        Else
            DgvVr.Columns(5).DefaultCellStyle.Format = "N0"

            Dgv_Refund.Columns(2).DefaultCellStyle.Format = "N0"
            Dgv_Refund.Columns(3).DefaultCellStyle.Format = "N0"

        End If
    End Sub
    Public Sub LoadIni()
        'CtrlAdd()
        rtnType = ""
        SelectedVouNo = ""
        DesignDGV(DgvVr)
        DesignDGV(DgvRefund)

        CtrlAdd()
        empty()
        'DgV_(DgvRefundedItem)
        Dgv_Refund.Rows.Clear()
        Dgv_Vr.Rows.Clear()

        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Clear()
        'MenuStrip1.Items.Add("ဘောင်ချာပြန်ထုတ်ရန်", Nothing, New EventHandler(AddressOf ReprintVr))
        'MenuStrip1.Items.Add("ငွေပြန်အမ်းရန်", Nothing, New EventHandler(AddressOf SavedVr)) 'SRtn))
        'MenuStrip1.Items.Add("ငွေပြန်အမ်းရန် (ဘောင်ချာတစ်စောင်လုံး)", Nothing, New EventHandler(AddressOf DeleteWholeVr))
        If RegKey.Equals("mPosReg7766", StringComparison.OrdinalIgnoreCase) Then
            MenuStrip1.Items.Add("Sale Cancel", Nothing, New EventHandler(AddressOf SaledCancel))
        Else
            MenuStrip1.Items.Add("Sale Edit", Nothing, New EventHandler(AddressOf SaledCancel))
        End If
        MenuStrip1.Items.Add("CASH / BANK အမှားပြင်", Nothing, New EventHandler(AddressOf ChangeCashBank))
        MenuStrip1.Items.Add("အရောင်းဝန်ထမ်းပြင်ရန်", Nothing, New EventHandler(AddressOf ChangeCashier))
        If is_Delivery Then
            MenuStrip1.Items.Add("Delivery and Rider", Nothing, New EventHandler(AddressOf DeliPick)) 'Control နှင့်ချိတ်ရန်
            'MenuStrip1.Items.Add("Remove Deli", Nothing, New EventHandler(AddressOf RemoveDeli))
        End If
        'MenuStrip1.Items.Add("Close", Nothing, New EventHandler(AddressOf closeMSt))
        MenuStrip1.Hide()
        Dgv_Vr.DataSource = Nothing
        Dim bTable As DataTable = Get_DeliOff()
        Dim Rd As DataRow = bTable.NewRow
        Rd("DName") = ""
        bTable.Rows.InsertAt(Rd, 0)
        FrmPickDeli.cboDeli.DataSource = bTable
        FrmPickDeli.cboDeli.DisplayMember = "DName"

        DgvMoney()

        If dt_Refund.Columns.Count = 0 Then
            dt_Refund.Columns.AddRange(New DataColumn() {
          New DataColumn("AID", GetType(Integer)),
          New DataColumn("StockName", GetType(String)),
          New DataColumn("dQty", GetType(Integer)),
           New DataColumn("UName", GetType(String)),
          New DataColumn("Price", GetType(Double)),
             New DataColumn("oQty", GetType(Double)),
             New DataColumn("mQty", GetType(Decimal)),
              New DataColumn("CID", GetType(Integer)),
               New DataColumn("IDate", GetType(String)),
                New DataColumn("Barcode", GetType(String)),
                 New DataColumn("Store", GetType(String)),
                  New DataColumn("isFOC", GetType(Integer)),
                  New DataColumn("IMEI", GetType(String)),
                  New DataColumn("StockName_o", GetType(String)),
                     New DataColumn("isEdit", GetType(Integer)),
                      New DataColumn("isCrdSale", GetType(Integer)),
                         New DataColumn("PPrice", GetType(Double)),
                             New DataColumn("isConsign", GetType(Integer)),
                                 New DataColumn("SaveSuName", GetType(String)),
                                     New DataColumn("SaveSuQtyFList", GetType(String)),
                                      New DataColumn("SaveSuQty", GetType(String))})
            'New DataColumn("testQty", GetType(String))

            ' 
            '   //dt_Refund AID,StockName,dQty,UName,Price,oQty,mQty,CID,IDate,Barcode,Store,isFOC,IMEI,StockName_o,PPrice,isConsign,SaveSuName,SaveSuQtyFList,SaveSuQty
        End If
        dt_Refund.Rows.Clear()
        'dt_Refund AID,StockName,dQty,UName,Price,oQty,mQty
    End Sub
    Private Sub closeMSt()
        Dgv_Refund.Rows.Clear()
        MenuStrip1.Hide()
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
    Public Function Cal_PurchaseTotal(ByVal q1 As Double, ByVal q2 As Double, ByVal q3 As Double, ByVal q4 As Double, ByVal s1Q As Double, ByVal s2Q As Double, ByVal s3Q As Double, ByVal s4Q As Double) As Double ', ByVal Su_Qty As Double
        Dim u1TotalQ As Double = 0
        'အားလုံးကို unit 1 Qty ပြောင်းပြီး (အဝယ် ၁ မှာရှိတဲ့ unit 1 ပမာဏနှင့်မြောက်)
        If q1 > 0 And s1Q > 0 Then u1TotalQ += s1Q
        If q2 > 0 And s2Q > 0 Then u1TotalQ += (s2Q / q2)
        If q3 > 0 And s3Q > 0 Then u1TotalQ += (s3Q / (q2 * q3))
        If q4 > 0 And s4Q > 0 Then u1TotalQ += (s4Q / (q2 * q3 * q4))
        Dim Rtn As Double = u1TotalQ / q1
        Return Rtn
    End Function
    Public Function Cal_SaleTotal(ByVal q1 As Double, ByVal q2 As Double, ByVal q3 As Double, ByVal q4 As Double, ByVal Su_Qty As Double, ByVal u1Q As Double, ByVal u2Q As Double, ByVal u3Q As Double, ByVal u4Q As Double) As Double
        Dim Rtn As Double = 0 'u1Q * (SuPrice / q1)
        Select Case Su_Qty
            Case 1
                If q1 > 0 And u1Q > 0 Then Rtn += u1Q
                If q2 > 0 And u2Q > 0 Then Rtn += (u2Q / q2)
                If q3 > 0 And u3Q > 0 Then Rtn += u3Q / (q2 * q3)
                If q4 > 0 And u4Q > 0 Then Rtn += u4Q / (q2 * q3 * q4)
            Case 2
                If q1 > 0 And u1Q > 0 Then Rtn += u1Q * q2
                If q2 > 0 And u2Q > 0 Then Rtn += u2Q
                If q3 > 0 And u3Q > 0 Then Rtn += (u3Q / q3)
                If q4 > 0 And u4Q > 0 Then Rtn += u4Q / (q3 * q4)
            Case 3
                If q1 > 0 And u1Q > 0 Then Rtn += (u1Q * q2) * q3
                If q2 > 0 And u2Q > 0 Then Rtn += u2Q * q3
                If q3 > 0 And u3Q > 0 Then Rtn += u3Q
                If q4 > 0 And u4Q > 0 Then Rtn += (u4Q / q4)
            Case 4
                If q1 > 0 And u1Q > 0 Then Rtn += ((u1Q * q2) * q3) * q4
                If q2 > 0 And u2Q > 0 Then Rtn += (u2Q * q3) * q4
                If q3 > 0 And u3Q > 0 Then Rtn += u3Q * q4
                If q4 > 0 And u4Q > 0 Then Rtn += u4Q
        End Select
        Return Rtn
    End Function
    Private Sub MenuStrip1_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip1.MouseLeave
        MenuStrip1.Hide()
    End Sub
    Private Sub CtrlAdd()
        Dgv_Refund = Me.DgvRefund
        Dgv_Vr = Me.DgvVr

        'RemoveHandler Dgv_Vr.CellDoubleClick, AddressOf DgvVr_CellDoubleClick
        RemoveHandler Dgv_Vr.CellFormatting, AddressOf DgvVr_CellFormatting
        RemoveHandler Dgv_Vr.CellClick, AddressOf DgvVr_CellClick

        'AddHandler Dgv_Vr.CellDoubleClick, AddressOf DgvVr_CellDoubleClick
        AddHandler Dgv_Vr.CellFormatting, AddressOf DgvVr_CellFormatting
        AddHandler Dgv_Vr.CellClick, AddressOf DgvVr_CellClick
    End Sub
    Private Sub DgvVr_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) 'Handles DgvVr.CellFormatting
        If e.RowIndex < 0 Then Exit Sub
        If Dgv_Vr.Columns(e.ColumnIndex).Name = "Column5" Then
            e.Value = My.Resources.Resources.Edit_last_edit
            e.FormattingApplied = True
        End If
    End Sub
    Private Sub DgvVr_CellClick(sender As Object, e As DataGridViewCellEventArgs) 'Handles DgvVr.CellClick
        If e.RowIndex < 0 Then Exit Sub
        If Dgv_Vr.Columns(e.ColumnIndex).Name = "Column5" Then
            GetRefund()
        End If
    End Sub
    Public Sub FindVrNo(ByVal data_ As String, ByVal store_ As String, ByVal serData As String, ByVal dte1 As String, ByVal dte2 As String)

        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("Store") = store_
        jsonObject("data_") = data_
        jsonObject("dts") = dte1
        jsonObject("dte") = dte2
        jsonObject("SerType") = serData ' cboSearchType.Text

        Dim jsonToSend As String = jsonObject.ToString()
        Dim dt As DataTable
        Me.Cursor = Cursors.WaitCursor
        Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Sale/FindVrNo_3", jsonToSend)
        Me.Cursor = Cursors.Arrow
        If api.Success Then
            dt = api.Table
        Else
            With FrmNoData
                .data_ = (api.Message & " (Code: " & api.ErrorCode & ")")
                .ShowDialog()
            End With
            'MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
            Exit Sub
        End If
        With Dgv_Vr
            .Rows.Clear()
            If dt.Rows().Count > 0 Then
                For j = 0 To dt.Rows.Count - 1
                    .Rows.Add()
                    .Rows(j).Cells(0).Value = dt.Rows(j).Item("Row").ToString
                    .Rows(j).Cells(1).Value = dt.Rows(j).Item("IDate").ToString
                    .Rows(j).Cells(2).Value = dt.Rows(j).Item("VNo").ToString
                    .Rows(j).Cells(3).Value = dt.Rows(j).Item("CName").ToString
                    .Rows(j).Cells(4).Value = dt.Rows(j).Item("Qty")
                    .Rows(j).Cells(5).Value = dt.Rows(j).Item("Total")
                    .Rows(j).Cells(6).Value = dt.Rows(j).Item("bankName").ToString
                    .Rows(j).Cells(7).Value = dt.Rows(j).Item("Staff").ToString
                    .Rows(j).Cells(8).Value = dt.Rows(j).Item("DeliName").ToString
                    If dt.Rows(j).Item("isPick").ToString = "0" Then
                        .Rows(j).Cells(9).Value = False
                    Else
                        .Rows(j).Cells(9).Value = True
                    End If
                    .Rows(j).Cells(10).Value = dt.Rows(j).Item("DliAID").ToString
                    .Rows(j).Cells(11).Value = dt.Rows(j).Item("RQty").ToString
                    .Rows(j).Cells(13).Value = dt.Rows(j).Item("DMenAID").ToString
                    'RQty
                Next
                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders

                Rpt_Print_Label = "အရောင်းဘောင်ချာ Find Data"
                Rpt_Print_Dgv = Dgv_Vr
            Else
                With FrmNoData
                    .data_ = ("No Data")
                    .ShowDialog()
                End With
                'MsgBox("No Data")
            End If
        End With
        empty()
        Dgv_Vr.Cursor = Cursors.Arrow
    End Sub

    Public Sub empty()
        Dgv_Refund.Rows.Clear()
        lblName.Text = ""
        lblAmount.Text = "0"
        lblCashBank.Text = ""
        lblDeli.Text = ""
        lblRider.Text = ""
        lblSalePerson.Text = ""
    End Sub

    Private Sub SaledCancel()
        If RegKey.Equals("mPosReg7766", StringComparison.OrdinalIgnoreCase) Then
            SaledCancelV2()
        Else
            SaledCancelLegacy()
        End If
    End Sub

    Private Sub SaledCancelV2()
        If String.IsNullOrWhiteSpace(SelectedVouNo) Then
            With FrmNoData
                .data_ = "Select vou no.!"
                .ShowDialog()
            End With
            Exit Sub
        End If

        If Not Intr_Condi Then
            With FrmNoData
                .data_ = "Sale Cancel V2 ကို ONLINE mode ဖြင့်သာ အသုံးပြုနိုင်ပါသည်။"
                .ShowDialog()
            End With
            Exit Sub
        End If

        Try
            Me.Cursor = Cursors.WaitCursor

            Dim voucher As SaleCancelV2VoucherInfo =
                SaleCancelV2Client.GetVoucher(SelectedVouNo)

            Me.Cursor = Cursors.Arrow

            If Not voucher.CanCancel Then
                With FrmNoData
                    .data_ = If(String.IsNullOrWhiteSpace(voucher.BlockReason),
                                "အရောင်းဘောင်ချာကို Cancel လုပ်မရပါ။",
                                voucher.BlockReason)
                    .ShowDialog()
                End With
                Exit Sub
            End If

            Dim customerName As String = ""
            Try
                customerName = Convert.ToString(Dgv_Vr.CurrentRow.Cells(3).Value)
            Catch
            End Try

            With FrmSaledCancelYesNoDiaglog
                .lblTitle.Text = "အရောင်းဘောင်ချာတစ်စောင်လုံး ပယ်ဖျက်မည်?"
                .lblName.Text = "ဝယ်သူအမည်"
                .lblVrNo.Text = voucher.SaleNo
                .lblC.Text = "ks"
                .lblCustomer.Text = customerName
                .lblDate.Text = voucher.SaleDate.ToString("yyyy-MM-dd")
                .lblCashBank.Text = voucher.PaymentSummary
                .lblAmount.Text = Tp(voucher.GrandTotal)
                .ShowDialog()

                If Not .isYes Then Exit Sub
            End With

            Dim reason As String = ""

            With FrmSetRntRmk
                .ShowDialog()
                If Not .isReturn Then Exit Sub
                reason = .txtRmk.Text.Trim()
            End With

            If String.IsNullOrWhiteSpace(reason) Then
                With FrmNoData
                    .data_ = "Cancel reason ထည့်ရန်လိုအပ်ပါသည်။"
                    .ShowDialog()
                End With
                Exit Sub
            End If

            Dim clientRequestId As Guid =
                GetSaleCancelV2ClientRequestId(voucher.SaleId)

            Me.Cursor = Cursors.WaitCursor

            Dim result As SaleCancelV2PostInfo =
                SaleCancelV2Client.PostCancel(
                    voucher.SaleId,
                    clientRequestId,
                    reason)

            Me.Cursor = Cursors.Arrow

            If result.Success Then
                ResetSaleCancelV2ClientRequestId()

                With FrmNoData
                    If result.AlreadyCancelled Then
                        .data_ = "Sale Cancel ပြီးသားဖြစ်ပါသည်။"
                    Else
                        .data_ = "Cancel Sale Complete!"
                    End If
                    .ShowDialog()
                End With

                Try
                    If Dgv_Vr.CurrentRow IsNot Nothing Then
                        Dgv_Vr.Rows.Remove(Dgv_Vr.CurrentRow)
                    End If
                Catch
                    Dgv_Vr.Rows.Clear()
                End Try

                SelectedVouNo = ""
                dt_Refund.Rows.Clear()
                Dgv_Refund.Rows.Clear()
                empty()
            Else
                With FrmNoData
                    .data_ = result.Message
                    .ShowDialog()
                End With
            End If

        Catch ex As Exception
            Me.Cursor = Cursors.Arrow

            With FrmNoData
                .data_ = ex.Message
                .ShowDialog()
            End With
        End Try
    End Sub

    Private Sub SaledCancelLegacy()
        If SelectedVouNo = "" Then
            With FrmNoData
                .data_ = ("Select vou no.!")
                .ShowDialog()
            End With
            Exit Sub
        End If

        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("Store") = LoginStore
            jsonObject("VrNo") = SelectedVouNo
            Dim jsonToSend As String = jsonObject.ToString()
            dt_Refund.Rows.Clear()
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Sale/FindAllVrNo_ForSaleCancel_VouNo", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt_Refund = api.Table 'New Row SaveSuQty
            Else
                With FrmNoData
                    .data_ = (api.Message & " (Code: " & api.ErrorCode & ")")
                    .ShowDialog()
                End With
                Exit Sub
            End If
            If dt_Refund.Rows.Count > 0 Then
                With FrmSaledCancelYesNoDiaglog
                    .lblTitle.Text = "အရောင်းဘောင်ချာအား ပယ်ဖျက်၍ အသစ်ပြန်ရောင်းမည်?"
                    .lblName.Text = "ဝယ်သူအမည်"
                    .lblVrNo.Text = SelectedVouNo
                    .lblC.Text = "ks"
                    .lblCustomer.Text = dt_Refund.Rows(0).Item("CustomerName").ToString
                    .lblDate.Text = dt_Refund.Rows(0).Item("IDate").ToString
                    .lblCashBank.Text = Dgv_Vr.CurrentRow.Cells(6).Value.ToString
                    Dim r1 As Double = ChangeNumber(dt_Refund.Rows(0).Item("VouTotal").ToString)
                    .lblAmount.Text = Tp(r1)
                    .ShowDialog()
                    If .isYes Then
                        CallCancelSale(SelectedVouNo)
                    End If
                End With
            Else
                With FrmNoData
                    .data_ = "အရောင်း Cancel လုပ်မရပါ"
                    .ShowDialog()
                End With
            End If

        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            With FrmNoData
                .data_ = (ex.Message)
                .ShowDialog()
            End With
        End Try

    End Sub
    Public Async Sub CallCancelSale(ByVal val As String)
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("VNo") = val
            Dim jsonToSend As String = jsonObject.ToString()
            Me.Cursor = Cursors.WaitCursor
            Dim dt As DataTable
            Dim api As ApiResult = Await PostJsonToApi_DT("Sale/FindOneVrNo_ForSaleCancel", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                Dim gRtn As String = Edit_Purchaseing_ForSaledCancel(val, dt)
                If gRtn <> "" Then
                    With FrmNoData
                        .data_ = gRtn
                        .ShowDialog()
                    End With
                    Exit Sub
                Else
                    With FrmNoData
                        .data_ = "Cancel Sale Complete!"
                        .ShowDialog()
                    End With
                End If
            End If
        Catch ex As Exception
            With FrmNoData
                .data_ = ex.Message
                .ShowDialog()
            End With
        End Try
        Me.Cursor = Cursors.Arrow
    End Sub
    Public Function Edit_Purchaseing_ForSaledCancel(ByVal b_VNo As String, ByVal dtSale As DataTable) As String
        Try
            If Intr_Condi = True Then
                'Dim DefAmt As Double = 0
                'Dim Store As String = ""
                'ဒီနေရာမှစ၍ API ရေးရန်
                '   //dt_Refund AID,StockName,dQty,UName,Price,oQty,mQty,CID,IDate,Barcode,Store,isFOC,IMEI,StockName_o,PPrice,isConsign,SaveSuName,SaveSuQtyFList
                Dim orderListnew As New List(Of Dictionary(Of String, String))()
                For j As Integer = 0 To dtSale.Rows().Count - 1
                    With dtSale.Rows(j)
                        Dim map As New Dictionary(Of String, String)()
                        map("K_BPrice") = .Item("PPrice").ToString
                        map("K_Bcode") = .Item("Barcode").ToString
                        map("K_Store") = .Item("Store").ToString
                        map("AID") = .Item("AID").ToString
                        map("isConsign") = .Item("isConsign").ToString
                        map("IMEI") = .Item("IMEI").ToString
                        map("ReduceRQty") = .Item("Qty").ToString '  Sale Qty
                        map("pQty") = .Item("pQty").ToString 'ရောင်းထားတဲ့ အတိုင်းနုတ်
                        'ဒီနေရာကျန်
                        orderListnew.Add(map)
                    End With
                Next
                Dim jsonObjectnew As New JObject()
                jsonObjectnew("RegKey") = RegKey
                jsonObjectnew("is_ImeiUsed") = is_ImeiUsed.ToString
                jsonObjectnew("is_ExpiredUsed") = is_ExpiredUsed.ToString
                jsonObjectnew("is_Consigment") = is_Consigment.ToString
                jsonObjectnew("VrNo") = b_VNo
                jsonObjectnew("LoginStore") = LoginStore
                jsonObjectnew("RegAcNo") = RegAcNo
                Dim isFIFO_Lifi As Integer = 0
                If St_GpCalculationType = 2 Then isFIFO_Lifi = 1
                If St_GpCalculationType = 3 Then isFIFO_Lifi = 2
                jsonObjectnew("FifoLifo") = isFIFO_Lifi.ToString
                jsonObjectnew("address") = JArray.FromObject(orderListnew)
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/Action_ForSaleCancel", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        Return ""
                    Else
                        Return responseDictnew("message").ToString()
                    End If
                Else
                    Return "error!"
                End If
            Else
                Return ("Offline mode ဖြင့် သုံးမရပါ")
            End If
        Catch ex As Exception
            Return (ex.Message)
        End Try
    End Function
    Public Async Function GetRefund() As Task(Of Boolean)
        Dim v1 As String = (Dgv_Vr.CurrentRow.Cells(2).Value.ToString)

        lblName.Text = Dgv_Vr.CurrentRow.Cells(3).Value.ToString
        lblCashBank.Text = Dgv_Vr.CurrentRow.Cells(6).Value.ToString
        lblDeli.Text = Dgv_Vr.CurrentRow.Cells(8).Value.ToString
        lblRider.Text = Dgv_Vr.CurrentRow.Cells(13).Value.ToString
        lblSalePerson.Text = Dgv_Vr.CurrentRow.Cells(7).Value.ToString
        SelectDeliID = (Dgv_Vr.CurrentRow.Cells(10).Value.ToString)

        lblName.ForeColor = Color.Black
        lblCashBank.ForeColor = Color.Black
        lblDeli.ForeColor = Color.Black
        lblRider.ForeColor = Color.Black
        lblSalePerson.ForeColor = Color.Black
        lblAmount.ForeColor = Color.Black

        If RegKey.Equals(
            "mPosReg7766",
            StringComparison.OrdinalIgnoreCase) Then

            Return GetRefundV2(v1)
        End If

        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("VrNo") = v1

            Dim jsonToSend As String = jsonObject.ToString()

            dt_Refund.Rows.Clear()
            Me.Cursor = Cursors.WaitCursor

            Dim api As ApiResult =
                Await PostJsonToApi_DT(
                    "Sale/GetRefund_3",
                    jsonToSend)

            Me.Cursor = Cursors.Arrow

            If api.Success Then
                dt_Refund = api.Table
            Else
                With FrmNoData
                    .data_ =
                        api.Message &
                        " (Code: " &
                        api.ErrorCode &
                        ")"
                    .ShowDialog()
                End With
                Return False
            End If

            If dt_Refund.Rows.Count > 0 Then
                Dim r1 As Double =
                    dt_Refund.Compute("SUM(Total)", "")
                lblAmount.Text = Tp(r1)
            End If

            SelectedVouNo = v1
            SelectDeliID =
                Dgv_Vr.CurrentRow.Cells(10).Value.ToString

            UpdateDgv()
            Return True

        Catch ex As Exception
            Me.Cursor = Cursors.Arrow

            With FrmNoData
                .data_ = ex.Message
                .ShowDialog()
            End With

            Return False
        End Try
    End Function

    Private Function GetRefundV2(
        ByVal saleNo As String
    ) As Boolean

        If Not Intr_Condi Then
            With FrmNoData
                .data_ =
                    "Sale Return V2 ကို ONLINE mode ဖြင့်သာ အသုံးပြုနိုင်ပါသည်။"
                .ShowDialog()
            End With
            Return False
        End If

        Try
            Me.Cursor = Cursors.WaitCursor

            Dim voucher As SaleReturnV2VoucherInfo =
                SaleReturnV2Client.GetVoucher(
                    saleNo,
                    LoginStore)

            Me.Cursor = Cursors.Arrow

            If Not voucher.CanReturn Then
                dt_Refund = BuildSaleReturnV2Data(voucher)
                SelectedVouNo = saleNo
                UpdateDgv()

                With FrmNoData
                    Dim reason As String = voucher.ReturnBlockReason
                    If String.IsNullOrWhiteSpace(reason) Then
                        Dim blockedLine = voucher.Lines.FirstOrDefault(
                            Function(x) x.RemainingQuantity > 0D AndAlso Not x.CanReturnLine AndAlso
                                        Not String.IsNullOrWhiteSpace(x.ReturnBlockReason))
                        If blockedLine IsNot Nothing Then reason = blockedLine.ReturnBlockReason
                    End If
                    .data_ = If(String.IsNullOrWhiteSpace(reason),
                                "ဒီ Voucher တွင် Return လုပ်နိုင်သော Item မရှိပါ။", reason)
                    .ShowDialog()
                End With

                Return False
            End If

            dt_Refund = BuildSaleReturnV2Data(voucher)

            If dt_Refund.Rows.Count = 0 Then
                With FrmNoData
                    .data_ =
                        "ဒီ Voucher တွင် Return လုပ်နိုင်သော Item မရှိပါ။"
                    .ShowDialog()
                End With
                Return False
            End If

            Dim total As Decimal = 0D

            For Each row As DataRow In dt_Refund.Rows
                total += Convert.ToDecimal(row("Total"))
            Next

            lblAmount.Text =
                Tp(Convert.ToDouble(total))

            SelectedVouNo = saleNo
            UpdateDgv()

            Return True

        Catch ex As Exception
            Me.Cursor = Cursors.Arrow

            With FrmNoData
                .data_ = ex.Message
                .ShowDialog()
            End With

            Return False
        End Try
    End Function

    Private Function BuildSaleReturnV2Data(
        ByVal voucher As SaleReturnV2VoucherInfo
    ) As DataTable

        Dim table As New DataTable()

        table.Columns.Add("AID", GetType(Long))
        table.Columns.Add("StockName", GetType(String))
        table.Columns.Add("dQty", GetType(String))
        table.Columns.Add("UName", GetType(String))
        table.Columns.Add("Price", GetType(Decimal))
        table.Columns.Add("oQty", GetType(Decimal))
        table.Columns.Add("mQty", GetType(Decimal))
        table.Columns.Add("CID", GetType(Integer))
        table.Columns.Add("IDate", GetType(DateTime))
        table.Columns.Add("Barcode", GetType(String))
        table.Columns.Add("Store", GetType(String))
        table.Columns.Add("isFOC", GetType(Integer))
        table.Columns.Add("IMEI", GetType(String))
        table.Columns.Add("ExpiryDate", GetType(DateTime))
        table.Columns.Add("V2TrackingType", GetType(String))
        table.Columns.Add("V2PurchaseLineSerialId", GetType(Long))
        table.Columns.Add("StockName_o", GetType(String))
        table.Columns.Add("isEdit", GetType(Integer))
        table.Columns.Add("isCrdSale", GetType(Integer))
        table.Columns.Add("Total", GetType(Decimal))

        'V2 authoritative identity / calculation fields.
        table.Columns.Add("V2OriginalSaleId", GetType(Long))
        table.Columns.Add("V2OriginalSaleLineId", GetType(Long))
        table.Columns.Add("V2OriginalQuantity", GetType(Decimal))
        table.Columns.Add("V2OriginalBaseQuantity", GetType(Decimal))
        table.Columns.Add("V2RemainingBaseQuantity", GetType(Decimal))
        table.Columns.Add("V2UnitFactorToBase", GetType(Decimal))
        table.Columns.Add("V2NetAmount", GetType(Decimal))
        table.Columns.Add("V2CanReturnLine", GetType(Boolean))

        For Each line As SaleReturnV2LineInfo In voucher.Lines
            If line.RemainingQuantity <= 0D Then
                Continue For
            End If

            If Not line.CanReturnLine Then
                Continue For
            End If

            Dim unitNet As Decimal = 0D

            If line.OriginalQuantity > 0D Then
                unitNet =
                    Math.Round(
                        line.NetAmount /
                        line.OriginalQuantity,
                        4)
            End If

            Dim remainingValue As Decimal =
                Math.Round(
                    unitNet *
                    line.RemainingQuantity,
                    4)

            Dim legacyAID As Long =
                If(
                    line.LegacyStockAID.HasValue,
                    CLng(line.LegacyStockAID.Value),
                    0L)

            table.Rows.Add(
                legacyAID,
                line.StockName,
                line.RemainingQuantity.ToString(),
                line.SaleUnit,
                unitNet,
                line.RemainingQuantity,
                0D,
                If(voucher.CustomerId.HasValue, voucher.CustomerId.Value, 0),
                voucher.SaleDate,
                line.Barcode,
                voucher.StoreName,
                If(line.IsFOC, 1, 0),
                line.IMEI,
                If(line.ExpiryDate.HasValue, CType(line.ExpiryDate.Value, Object), DBNull.Value),
                If(String.IsNullOrWhiteSpace(line.TrackingType), "NONE", line.TrackingType),
                If(line.PurchaseLineSerialId.HasValue, CType(line.PurchaseLineSerialId.Value, Object), DBNull.Value),
                line.StockName,
                0,
                If(voucher.CreditTotal > 0D AndAlso voucher.CustomerId.HasValue, 1, 0),
                remainingValue,
                voucher.SaleId,
                line.SaleLineId,
                line.OriginalQuantity,
                line.OriginalBaseQuantity,
                line.RemainingBaseQuantity,
                line.UnitFactorToBase,
                line.NetAmount,
                line.CanReturnLine)
        Next

        Return table
    End Function
    Private Sub UpdateDgv()
        Dim Total As Double = 0
        Dgv_Refund.Rows.Clear()
        'empty()
        If dt_Refund IsNot Nothing AndAlso dt_Refund.Rows.Count > 0 Then
            For j As Integer = 0 To dt_Refund.Rows().Count - 1
                With dt_Refund.Rows(j)
                    Dgv_Refund.Rows.Add()
                    Dgv_Refund.Rows(j).Cells(0).Value = .Item("StockName").ToString
                    Dgv_Refund.Rows(j).Cells(1).Value = Tp(.Item("oQty") - .Item("mQty")) & " " & .Item("UName").ToString
                    Dgv_Refund.Rows(j).Cells(2).Value = .Item("Price")
                    Dgv_Refund.Rows(j).Cells(3).Value = Tp((.Item("oQty") - .Item("mQty")) * .Item("Price"))
                    Dgv_Refund.Rows(j).Cells(4).Value = .Item("AID")
                End With
            Next
            'dt_Refund AID,StockName,dQty,UName,Price,oQty,mQty,CID,IDate,Barcode,Store,isFOC,IMEI,StockName_o,isEdit
            Dim x As Integer = 0
            For k As Integer = 0 To dt_Refund.Rows().Count - 1
                With dt_Refund.Rows(k)
                    If .Item("mQty") > 0 Then
                        'DgvRefundedItem.Rows.Add()
                        'DgvRefundedItem.Rows(x).Cells(0).Value = .Item("StockName_o").ToString
                        'DgvRefundedItem.Rows(x).Cells(1).Value = Tp(.Item("mQty")) & " " & .Item("UName").ToString
                        'DgvRefundedItem.Rows(x).Cells(2).Value = .Item("Price")
                        'DgvRefundedItem.Rows(x).Cells(3).Value = Tp(.Item("mQty") * .Item("Price"))
                        'DgvRefundedItem.Rows(x).Cells(4).Value = .Item("AID")
                        Total += (.Item("mQty") * .Item("Price"))
                        x += 1
                    End If
                End With
            Next
        End If

        'lblRtnAmt.Text = Tp(Total)
    End Sub
    Public Async Sub GetDeliPick(ByVal v1 As String) 'As Boolean
        Try
            Dim r2 As Double = 0
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("VrNo") = v1
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("Sale/GetDeliPick_2", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                With FrmNoData
                    .data_ = (api.Message & " (Code: " & api.ErrorCode & ")")
                    .ShowDialog()
                End With
                'MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            With FrmPickDeli.DGVDeliPick
                FrmPickDeli.DGVDeliPick.Rows.Clear()
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    For j = 0 To dt.Rows.Count - 1
                        .Rows.Add()
                        .Rows(j).Cells(0).Value = dt.Rows(j).Item("StockName").ToString
                        .Rows(j).Cells(1).Value = dt.Rows(j).Item("OrgQt2").ToString & " x " & dt.Rows(j).Item("SRate").ToString
                        .Rows(j).Cells(2).Value = dt.Rows(j).Item("Total").ToString
                        .Rows(j).Cells(3).Value = dt.Rows(j).Item("CID").ToString
                        .Rows(j).Cells(4).Value = dt.Rows(j).Item("AID").ToString
                        .Rows(j).Cells(5).Value = dt.Rows(j).Item("DliCashType").ToString
                        .Rows(j).Cells(6).Value = dt.Rows(j).Item("AID").ToString
                        .Rows(j).Cells(7).Value = dt.Rows(j).Item("CName").ToString
                        .Rows(j).Cells(8).Value = dt.Rows(j).Item("VNo").ToString
                        .Rows(j).Cells(9).Value = dt.Rows(j).Item("DliAID").ToString
                        .Rows(j).Cells(10).Value = dt.Rows(j).Item("DliCashType").ToString
                        .Rows(j).Cells(11).Value = dt.Rows(j).Item("dliRmk").ToString
                        .Rows(j).Cells(12).Value = dt.Rows(j).Item("isPick").ToString
                        .Rows(j).Cells(13).Value = dt.Rows(j).Item("DMenAID").ToString
                        .Rows(j).Cells(15).Value = dt.Rows(j).Item("IDate").ToString
                        r2 += dt.Rows(j).Item("Total")
                    Next

                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    lblAmount.Text = Tp(r2)
                    lblName.Text = FrmPickDeli.DGVDeliPick.Rows(0).Cells(7).Value.ToString
                    'lblVrNo.Text = FrmPickDeli.DGVDeliPick.Rows(0).Cells(8).Value.ToString

                    FrmPickDeli.lblCustomer.Text = FrmPickDeli.DGVDeliPick.Rows(0).Cells(7).Value.ToString
                    FrmPickDeli.lblTotal.Text = Tp(r2)

                    FrmPickDeli.txtDeliRemark.Text = FrmPickDeli.DGVDeliPick.Rows(0).Cells(11).Value.ToString
                    If FrmPickDeli.DGVDeliPick.Rows(0).Cells(9).Value.ToString <> "" Then
                        Dim dName As String = GetID_to_String_off("Select DName From TblDProfile Where AID = '" & FrmPickDeli.DGVDeliPick.Rows(0).Cells(9).Value & "' LIMIT 1")

                        Dim bTable As DataTable = Get_DeliManOff(dName)
                        Dim R As DataRow = bTable.NewRow
                        R("MName") = ""
                        bTable.Rows.InsertAt(R, 0)
                        FrmPickDeli.cboDeliMen.DataSource = bTable
                        FrmPickDeli.cboDeliMen.DisplayMember = "MName"
                        For k As Integer = 0 To FrmPickDeli.cboDeli.Items.Count - 1
                            Dim item As DataRowView = CType(FrmPickDeli.cboDeli.Items(k), DataRowView)
                            If dName = item("DName").ToString() Then
                                FrmPickDeli.cboDeli.SelectedIndex = k
                                Exit For
                            End If
                        Next
                        FrmPickDeli.txtDeliRemark.Enabled = True

                        Rpt_Print_Label = v1
                        Rpt_Print_Dgv = FrmPickDeli.DGVDeliPick
                        If FrmPickDeli.DGVDeliPick.Rows(0).Cells(13).Value.ToString <> "" Then
                            Dim mName As String = GetID_to_String_off("Select MName From TblDMenProfile Where AID = '" & FrmPickDeli.DGVDeliPick.Rows(0).Cells(13).Value & "'  LIMIT 1")
                            If mName <> "" Then
                                For k As Integer = 0 To FrmPickDeli.cboDeliMen.Items.Count - 1
                                    Dim item As DataRowView = CType(FrmPickDeli.cboDeliMen.Items(k), DataRowView)
                                    If mName = item("MName").ToString() Then
                                        FrmPickDeli.cboDeliMen.SelectedIndex = k
                                        Exit For
                                    End If
                                Next
                            Else
                                FrmPickDeli.cboDeliMen.SelectedIndex = 0
                            End If
                        End If
                    Else
                        FrmPickDeli.txtDeliRemark.Enabled = False
                    End If
                    FrmPickDeli.ShowDialog()
                    empty()
                End If
            End With

        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Async Sub DeliPick()
        If P_s_pikDeli = 0 Then
            'MsgBox("Not Allowed!")
            With FrmNoData
                .data_ = ("Not Allowed!")
                .ShowDialog()
            End With
            Exit Sub
        End If
        Try
            If SelectedVouNo = "" Or SelectDeliID = "" Then
                With FrmNoData
                    .data_ = ("Select Vou!")
                    .ShowDialog()
                End With
                Exit Sub
            End If
            'Dim Vno As String = Dgv_Vr.CurrentRow.Cells(2).Value.ToString()
            Dim RtnQty As Double = 0 'GetDataFromApi(HttpPrefix &  "/api/Sale/SRtn_RtnQty/" & DbName & "/" & Vno & "/" & RegKey)
            Dgv_Refund.Rows.Clear()
            empty()

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("VrNo") = SelectedVouNo
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = Await PostJsonToApi_DT("Sale/SRtn_RtnQty_2", jsonToSend)
            If api.Success Then
                RtnQty = ChangeNumber(api.val_1)
            Else
                With FrmNoData
                    .data_ = (api.Message & " (Code: " & api.ErrorCode & ")")
                    .ShowDialog()
                End With
                'MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            If RtnQty > 0 Then
                With FrmNoData
                    .data_ = ("ငွေပြန်အမ်းပြီးထားသော ဘောင်ချာ ဖြစ်ပါသည်။ Deli pick သုံးမရပါ။")
                    .ShowDialog()
                End With
                Exit Sub
            End If
            GetDeliPick(SelectedVouNo)
        Catch ex As Exception
            With FrmNoData
                .data_ = ex.Message
                .ShowDialog()
            End With
            'MsgBox(ex)
        End Try
    End Sub
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles btnDeleteVou.Click
        If SelectedVouNo = "" Then
            With FrmNoData
                .data_ = "Select vou no.!"
                .ShowDialog()
            End With
            Exit Sub
        End If

        If RegKey.Equals(
            "mPosReg7766",
            StringComparison.OrdinalIgnoreCase) Then

            If Not Intr_Condi Then
                With FrmNoData
                    .data_ =
                        "Sale Return V2 ကို ONLINE mode ဖြင့်သာ အသုံးပြုနိုင်ပါသည်။"
                    .ShowDialog()
                End With
                Exit Sub
            End If

            'Refresh the authoritative V2 returnable state before opening.
            If GetRefundV2(SelectedVouNo) = False Then
                Exit Sub
            End If

            With FrmSaledRefundDialog
                .cName = lblName.Text
                .ShowDialog()
            End With

            'Keep the Sale voucher in history. Partial Return may still
            'leave a remaining returnable quantity.
            dt_Refund.Rows.Clear()
            Dgv_Refund.Rows.Clear()
            empty()
            Exit Sub
        End If

        'Legacy tenants unchanged.
        With FrmSaledRefundDialog
            .cName = lblName.Text
            .ShowDialog()
        End With

        Try
            Dgv_Vr.Rows.Remove(Dgv_Vr.CurrentRow)
        Catch ex As Exception
            Dgv_Vr.Rows.Clear()
        End Try

        dt_Refund.Rows.Clear()
        Dgv_Refund.Rows.Clear()
        empty()
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If SelectedVouNo = "" Then
            With FrmNoData
                .data_ = ("Select vou no.!")
                .ShowDialog()
            End With
            Exit Sub
        End If
        ReprintVr()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If SelectedVouNo = "" Then
            With FrmNoData
                .data_ = ("Select vou no.!")
                .ShowDialog()
            End With
            Exit Sub
        End If

        Dim btnScreenPos As Point = Button2.PointToScreen(Point.Empty)
        Dim btnParentPos As Point = MenuStrip1.Parent.PointToClient(btnScreenPos)
        MenuStrip1.Left = btnParentPos.X + Button2.Width - MenuStrip1.Width
        MenuStrip1.Top = btnParentPos.Y - MenuStrip1.Height
        MenuStrip1.Visible = Not MenuStrip1.Visible
        MenuStrip1.BringToFront()
        MenuStrip1.Show()
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        frmFindSVr.ShowDialog()
    End Sub
End Class

