Imports System.Data.SQLite
Imports System.Threading
Imports Newtonsoft.Json.Linq

Public Class UC_SVr
    Public Shared U As UC_SVr

    Public Shared Dgv_All As DataGridView
    Public Shared Dgv_Refund As DataGridView
    Public Shared btnOk As Button
    Dim RePrint As Integer
    Dim V_lbl() As String
    Dim Lbl_Dta() As String
    Dim Lbl_P() As String

    Dim ChPrice_CAmt As Double
    Dim ChPrice_BAmt As Double
    Dim ChPrice_AID As Integer
    Dim ChPrice_VNo_StName As String
    Dim rtnType As String
    Public Shared AddCtrlStd As Boolean
    Public Sub New()
        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
            'Throw New Exception("UCRegisterItem must be created on STA thread")
            Exit Sub
        End If
        InitializeComponent()
        U = Me
    End Sub

    'Dim a_ As String = "(Case When isFOC = 1 Then ' #(FOC)' else '' END) as foc"
    'Dim sq As String = "Select  ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,Description,Qty,Discount,Price,Amount,VrNo," &
    '    "DTime,CName,CAddress,CPh,Cashier,rKey,rpType,uFormula,duPriceName,sQty,sUName," & a_ &
    ' ",L_SubTotal,L_Discount,L_FOC,L_Tax,L_Total,L_Cash,L_Change,L_PrvAmt,L_TotalRemain,D_SubTotal,D_Discount," &
    ' "D_FOC, D_Tax,D_Total,D_Cash,D_Change,D_PrvAmt,D_TotalRemain From TblRePrint  where rKey = N'" + RegKey + "' and VrNo= N'" + v1 + "' Order By AID"

    'Dim da As SqlDataAdapter
    'Dim ds As New DataSet
    'da = New SqlDataAdapter(sq, conn)
    'da.Fill(ds, "E")
    'dt = ds.Tables("E")
    Public Sub ReportSellByDate(ByVal v1 As String)
        Try
            'Dim dt As DataTable
            Dgv_All.Columns(8).Visible = False
            'dt = Api_DtTable("http://" & ApiUrl & "/api/Sale/ReportSellByDate/" & DbName & "/" & Vno & "/" & RegKey)

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("VrNo") = v1
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Sale/ReportSellByDate_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            Prt_Vr_DGV_2.Rows.Clear()
            Dgv_All.Rows.Clear()
            Dim total As Double = 0
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                RePrint = 1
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

                    Dgv_All.Rows.Add()
                    Dgv_All.Rows(j).DefaultCellStyle.Font = Ft11
                    Dgv_All.Rows(j).Cells(0).Value = dt.Rows(j).Item("Row").ToString
                    'Dgv_All.Rows(j).Cells(1).Value = dt.Rows(j).Item("foc").ToString
                    Dgv_All.Rows(j).Cells(2).Value = dt.Rows(j).Item("Description").ToString & dt.Rows(j).Item("foc").ToString
                    If dt.Rows(j).Item("Description").ToString = "ယခင်ကျန်ငွေ" Then
                        Dgv_All.Rows(j).Cells(3).Value = ""
                        Dgv_All.Rows(j).Cells(4).Value = ""
                        Dgv_All.Rows(j).Cells(5).Value = ""
                        Dgv_All.Rows(j).Cells(6).Value = ""
                    Else
                        Dgv_All.Rows(j).Cells(3).Value = dt.Rows(j).Item("Qty").ToString
                        Dgv_All.Rows(j).Cells(4).Value = dt.Rows(j).Item("Qty").ToString & " x " & dt.Rows(j).Item("Price").ToString & " ks"
                        Dgv_All.Rows(j).Cells(5).Value = dt.Rows(j).Item("Price").ToString
                        Dgv_All.Rows(j).Cells(6).Value = dt.Rows(j).Item("Discount").ToString
                    End If

                    Dgv_All.Rows(j).Cells(7).Value = dt.Rows(j).Item("Amount").ToString & " ks"
                    Dgv_All.Rows(j).Cells(8).Value = "" ' dt.Rows(j).Item("foc").ToString
                    total += dt.Rows(j).Item("Amount")
                    ' End
                Next
                lblAmount.Text = Tp(total)
                '#############
                'Dim Lbl_P() As String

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
                If dt.Rows(0).Item("D_Discount").ToString <> "" Then VouFooterList.Add(Tuple.Create(dt.Rows(0).Item("L_Discount").ToString, dt.Rows(0).Item("D_Discount").ToString, False))
                If dt.Rows(0).Item("D_FOC").ToString <> "" Then VouFooterList.Add(Tuple.Create(dt.Rows(0).Item("L_FOC").ToString, dt.Rows(0).Item("D_FOC").ToString, False))
                If dt.Rows(0).Item("D_Tax").ToString <> "" Then VouFooterList.Add(Tuple.Create(dt.Rows(0).Item("L_Tax").ToString, dt.Rows(0).Item("D_Tax").ToString, False))
                VouFooterList.Add(Tuple.Create(dt.Rows(0).Item("L_Total").ToString, dt.Rows(0).Item("D_Total").ToString, True))
                VouFooterList.Add(Tuple.Create(dt.Rows(0).Item("L_Cash").ToString, dt.Rows(0).Item("D_Cash").ToString, False))
                VouFooterList.Add(Tuple.Create(dt.Rows(0).Item("L_Change").ToString, dt.Rows(0).Item("D_Change").ToString, False))
                If dt.Rows(0).Item("D_PrvAmt").ToString <> "0" Then VouFooterList.Add(Tuple.Create(dt.Rows(0).Item("L_PrvAmt").ToString, dt.Rows(0).Item("D_PrvAmt").ToString, False))
                If dt.Rows(0).Item("D_TotalRemain").ToString <> "0" Then VouFooterList.Add(Tuple.Create(dt.Rows(0).Item("L_TotalRemain").ToString, dt.Rows(0).Item("D_TotalRemain").ToString, False))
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
                lblVrNo.Text = dt.Rows(0).Item("VrNo").ToString
                btnOk.Visible = True
                btnOk.Text = "Reprint"
                'Global_Print(Lbl_P, Lbl_Dta, V_lbl, 1, True, x_PrinterName, x_CrPrintVrSize, V_lbl(0))
            Else
                MsgBox("အရောင်း ဘောက်ချာမရှိပါ ( " & v1 & " )  reprint ထုတ်လို့မရပါ။")
            End If
        Catch ex As Exception
        End Try
    End Sub
    Private Sub Dele()
        MenuStrip1.Hide()
        If P_s_RePrint = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        Dgv_All.Visible = True
        Dgv_Refund.Visible = False
        Button3.Visible = False
        DGVDeliPick.Visible = False
        PnlDeli.Visible = False
        Button2.Text = "Reprint"
        ReportSellByDate(DgvVr.CurrentRow.Cells(2).Value.ToString)
    End Sub
    Private Sub SRtn()
        MenuStrip1.Hide()
        If P_s_Refund = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        Dim gDate As String = DgvVr.CurrentRow.Cells(1).Value.ToString
        Dim dateFormat As String = "dd/MM/yyyy"
        Dim convertedDate As DateTime = DateTime.ParseExact(gDate, dateFormat, System.Globalization.CultureInfo.InvariantCulture)
        If convertedDate <> Today.Date Then
            MsgBox("တနေ့တာအတွင်း ကျော်လွန်၍ ပြင်မရပါ။")
            Exit Sub
        End If

        Try
            Dim SaleQty As Double = ChangeNumber(DgvVr.CurrentRow.Cells(4).Value.ToString)
            Dim Vno As String = (DgvVr.CurrentRow.Cells(2).Value.ToString)
            Dim RtnQty As Double = ChangeNumber(DgvVr.CurrentRow.Cells(11).Value.ToString) '  .Rows(j).Cells(11).Value = dt.Rows(j).Item("RQty").ToString GetDataFromApi("http://" & ApiUrl & "/api/Sale/SRtn_RtnQty/" & DbName & "/" & Vno & "/" & RegKey)
            If SaleQty > RtnQty Then
                Dgv_All.Visible = False
                Dgv_Refund.Visible = True
                DGVDeliPick.Visible = False
                PnlDeli.Visible = False
                'Dim Sq As String = " Where rKey = '" & RegKey & "'"
                'GetRefund(Sq & " and VNo = N'" & DgvVr.CurrentRow.Cells(2).Value.ToString & "'")
                GetRefund(Vno)
                Button3.Visible = True
                btnOk.Text = "Save"
            Else
                MsgBox("ငွေပြန်အမ်းပြီးသား ဘောက်ချာ ဖြစ်ပါသည်။ ထပ်မံ၍ ငွေပြန်အမ်းမရပါ။")
            End If

        Catch ex As Exception

        End Try
    End Sub
    Private Sub ChangeCashBank()
        MenuStrip1.Hide()
        If P_s_EdCB = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        Try
            Dim gDate As String = DgvVr.CurrentRow.Cells(1).Value.ToString
            Dim dateFormat As String = "dd/MM/yyyy"
            Dim convertedDate As DateTime = DateTime.ParseExact(gDate, dateFormat, System.Globalization.CultureInfo.InvariantCulture)
            If convertedDate <> Today.Date Then
                MsgBox("တနေ့တာအတွင်း ကျော်လွန်၍ ပြင်မရပါ။")
                Exit Sub
            End If

            Dim getStd As String = DgvVr.CurrentRow.Cells(6).Value.ToString

            Dim ChangeStd As String = "BANK ဖြင့် ပေးငွေသို့ ပြောင်းမည်?"
            Dim toCh As String = "BANK"
            If getStd <> "CASH" Then
                ChangeStd = "CASH ဖြင့် ပေးငွေသို့ ပြောင်းမည်?"
                toCh = "CASH"
            End If
            Dim d2 As Integer = MessageBox.Show(ChangeStd, "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                'Dim Sq As String = " Where rKey = '" & RegKey & "'"
                'Dim rtn As String = BankCashChange(Sq & " and VNo = N'" & DgvVr.CurrentRow.Cells(2).Value.ToString & "'", toCh)
                Dim rtn As String = BankCashChange(DgvVr.CurrentRow.Cells(2).Value.ToString, toCh)
                MsgBox(rtn)
            End If

        Catch ex As Exception
            MsgBox("error! " & ex.Message)
        End Try
    End Sub
    Public Function BankCashChange(ByVal v1 As String, ByVal toChange As String) As String
        Try
            'Dim M_ As String = ""
            'Dim CAmt As Double = 0
            'Dim BAmt As Double = 0
            Dim BName As String = ""
            'Dim AID_ As Integer = 0
            'Dim da As SqlDataAdapter
            'Dim ds As New DataSet
            ''            Select Case Top(200) AID, IDate, VNo, InAmt, OutAmt, InAmtC, OutAmtC, DisAmt, DisAmtC, SAID, CAID, Abt, Remark, CuryRate,
            ''            rKey, Store, Type, sTime, bankName, CashAccount, DliAID, DMenAID, DliCashType, CrdSaleAmt, 
            ''                         CrdPurchaseAmt, isCrdSale, isCrdPurchase, dueDay, InAmt_b, OutAmt_b
            ''From TblBalance
            'Dim Sq_ As String = "Select Top(1) InAmt,InAmt_b,AID,VNo,bankName from TblBalance As S " & v1
            'Dim VNo As String = ""
            'da = New SqlDataAdapter(Sq_, conn)
            'da.Fill(ds, "E")

            'If ds.Tables("E").Rows().Count > 0 Then
            '    CAmt = ds.Tables("E").Rows(0).Item("InAmt")
            '    BAmt = ds.Tables("E").Rows(0).Item("InAmt_b")
            '    BName = ds.Tables("E").Rows(0).Item("bankName").ToString
            '    VNo = ds.Tables("E").Rows(0).Item("VNo").ToString
            '    AID_ = ds.Tables("E").Rows(0).Item("AID")
            'End If
            'If CAmt = 0 And BAmt = 0 Then
            '    Return "ငွေ Amount များ သုည ဖြစ်နေသည်။ ပြောင်းမရပါ။"
            'Else
            If toChange = "CASH" Then
                'M_ = "Update TblBalance Set InAmt = InAmt + '" & BAmt &
                '    "',InAmt_b = '0',bankName = 'CASH' Where AID = '" &
                '   AID_ & "' and rKey = '" & RegKey & "';"
            Else
                With FrmRefundCashBank
                    .ShowDialog()
                    BName = .cboBankName.Text
                End With
                'M_ = "Update TblBalance Set InAmt_b = InAmt_b + '" & CAmt &
                '   "',InAmt = '0',bankName = N'" & BName & "' Where AID = '" &
                '  AID_ & "' and rKey = '" & RegKey & "';"
            End If

            '    M_ = M_ & "INSERT INTO TblLog(Action,Usr,rKey,Remark) values (N'CASH / BANK ပြောင်းခြင်း',N'" & RegAcNo & "','" & RegKey &
            '        "',N'Vou. " & VNo & ", Cash Amount၊ " & CAmt & ", Bank Amount၊ " & BAmt & "," & toChange & " သို့ပြောင်းခြင်း');"
            '    '," & VNo & ", " & CName & " သို့ပြောင်းခြင်း');" '& CName & " သို့ပြောင်းခြင်း' " & toChange & " သို့ပြောင်းခြင်း
            '    If M_ <> "" Then
            '        If CreateTBL(M_) = True Then
            '            If toChange = "CASH" Then
            '                DgvVr.CurrentRow.Cells(6).Value = "CASH"
            '            Else
            '                DgvVr.CurrentRow.Cells(6).Value = BName
            '            End If

            '            Return "Change Complete!"
            '        Else
            '            Return "Error!"
            '        End If
            '    Else
            '        Return "Error!"
            '    End If
            'End If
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
                        DgvVr.CurrentRow.Cells(6).Value = "CASH"
                    Else
                        DgvVr.CurrentRow.Cells(6).Value = BName
                    End If
                End If
                Return responseDictnew("message").ToString()

            End If
        Catch ex As Exception
            Return ("Error: " & ex.Message)
        End Try
    End Function
    Private Sub ChangeCashier()
        MenuStrip1.Hide()
        If P_s_EdStaff = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If

        Try
            Dim gDate As String = DgvVr.CurrentRow.Cells(1).Value.ToString

            'Dim dateString As String = "19/11/2024" ' Date string in "dd/MM/yyyy" format
            Dim dateFormat As String = "dd/MM/yyyy"
            Dim convertedDate As DateTime = DateTime.ParseExact(gDate, dateFormat, System.Globalization.CultureInfo.InvariantCulture)

            If convertedDate <> Today.Date Then
                MsgBox("တနေ့တာအတွင်း ကျော်လွန်၍ ပြင်မရပါ။")
                Exit Sub
            End If

            Dim d2 As Integer = MessageBox.Show("အရောင်းဝန်ထမ်း အမည်ပြင်မည်?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                'Dim Sq As String = " Where rKey = '" & RegKey & "'"
                'Dim rtn As String = CashierChange(Sq & " and VNo = N'" & DgvVr.CurrentRow.Cells(2).Value.ToString & "'")

                Dim rtn As String = CashierChange(DgvVr.CurrentRow.Cells(2).Value.ToString)
                MsgBox(rtn)
            End If

        Catch ex As Exception
            MsgBox("error! " & ex.Message)
        End Try
    End Sub
    Public Function CashierChange(ByVal v1 As String) As String
        Try
            'Dim M_ As String = ""

            Dim CName As String = ""
            'Dim AID_ As Integer = 0
            'Dim da As SqlDataAdapter
            'Dim ds As New DataSet
            'Dim Sq_ As String = "Select Top(1) bankName,Staff,AID,VNo from TblSale As S " & v1 & " and isReturn = 0 "
            'Dim VNo As String = ""
            'da = New SqlDataAdapter(Sq_, conn)
            'da.Fill(ds, "E")

            'If ds.Tables("E").Rows().Count > 0 Then
            '    CName = ds.Tables("E").Rows(0).Item("Staff").ToString
            '    VNo = ds.Tables("E").Rows(0).Item("VNo").ToString
            '    AID_ = ds.Tables("E").Rows(0).Item("AID")
            'End If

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
                    DgvVr.CurrentRow.Cells(7).Value = CName
                End If
                Return responseDictnew("message").ToString()

            End If
            'M_ = "Update TblSale Set Staff = N'" & CName & "' Where VNo = N'" &
            '          VNo & "' and rKey = '" & RegKey & "';"

            'M_ = M_ & "Update TblRePrint Set Cashier = N'" & CName & "' Where VrNo = N'" &
            '          VNo & "' and rKey = '" & RegKey & "';"

            'M_ = M_ & "INSERT INTO TblLog(Action,Usr,rKey,Remark) values (N'ဝန်ထမ်းအမည်ပြောင်းခြင်း',N'" & RegAcNo & "','" & RegKey &
            '        "',N'Vou. " & VNo & ", " & CName & " သို့ပြောင်းခြင်း');" '& CName & " သို့ပြောင်းခြင်း'

            'If M_ <> "" Then
            '    If CreateTBL(M_) = True Then
            '        DgvVr.CurrentRow.Cells(7).Value = CName
            '        Return "Change Complete!"
            '    Else
            '        Return "Error!"
            '    End If
            'Else
            '    Return "Error!"
            'End If
        Catch ex As Exception
            Return ("Error: " & ex.Message)
        End Try
    End Function
    'Private Sub ChangeSalePrice()
    '    MenuStrip1.Hide()
    '    Try
    '        Dim gDate As String = Dgv_Refund.CurrentRow.Cells(1).Value.ToString
    '        Dim dateFormat As String = "dd/MM/yyyy"
    '        Dim convertedDate As DateTime = DateTime.ParseExact(gDate, dateFormat, System.Globalization.CultureInfo.InvariantCulture)

    '        If convertedDate <> Today.Date Then
    '            MsgBox("တနေ့တာအတွင်း ကျော်လွန်၍ ပြင်မရပါ။")
    '            Exit Sub
    '        End If

    '        ChPrice_CAmt = 0
    '        ChPrice_BAmt = 0
    '        ChPrice_AID = 0

    '        Dim M_ As String = ""
    '        Dim d2 As Integer = MessageBox.Show("ရောင်းဈေးနှုန်း ပြင်မည်။", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '        If d2 = 6 Then
    '            'Dim Sq As String = " Where rKey = '" & RegKey & "'"
    '            Dim rtn As String = SalePriceChange(Dgv_Refund.CurrentRow.Cells(2).Value.ToString)
    '            'Dim rtn As String = SalePriceChange(Sq & " and VNo = N'" & Dgv_Refund.CurrentRow.Cells(2).Value.ToString & "'")
    '            If rtn = "" Then
    '                Dim ed_AID As Integer = Dgv_Refund.CurrentRow.Cells(19).Value
    '                Dim o_SRate As Double = Dgv_Refund.CurrentRow.Cells(8).Value 'Dis နုတ်ပြီးသား
    '                Dim o_SQty As Double = Dgv_Refund.CurrentRow.Cells(6).Value
    '                Dim ed_SRate As Double = 0
    '                With FrmChangeSalePrice
    '                    .txtPrice.Text = o_SRate
    '                    .ShowDialog()
    '                    ed_SRate = ChangeNumber(.txtPrice.Text)
    '                End With
    '                'For Bank cash update
    '                Dim upd_Qry As String = ""
    '                Dim DefPrice As Double = ed_SRate - o_SRate

    '                Dim jsonObjectnew As New JObject()
    '                jsonObjectnew("ChPrice_CAmt") = ChPrice_CAmt
    '                jsonObjectnew("DefPrice") = DefPrice
    '                jsonObjectnew("o_SQty") = o_SQty
    '                jsonObjectnew("ChPrice_AID") = ChPrice_AID

    '                jsonObjectnew("RegKey") = RegKey
    '                jsonObjectnew("RegAcNo") = RegAcNo
    '                jsonObjectnew("ChPrice_VNo_StName") = ChPrice_VNo_StName

    '                Dim jsonToSendnew As String = jsonObjectnew.ToString()
    '                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/UsgDmg", jsonToSendnew)

    '                If ChPrice_CAmt > 0 Then
    '                    If DefPrice > 0 Then
    '                        upd_Qry = "csh_Amt = csh_Amt + '" & DefPrice * o_SQty & "'"
    '                    Else
    '                        upd_Qry = "csh_Amt = csh_Amt - '" & (-1) * (DefPrice * o_SQty) & "'"
    '                    End If
    '                Else
    '                    If DefPrice > 0 Then
    '                        upd_Qry = "bnk_Amt = bnk_Amt + '" & DefPrice * o_SQty & "'"
    '                    Else
    '                        upd_Qry = "bnk_Amt = bnk_Amt - '" & (-1) * (DefPrice * o_SQty) & "'"
    '                    End If
    '                End If
    '                'End update
    '                M_ = "Update TblSale Set " & upd_Qry & " Where AID = '" &
    '                         ChPrice_AID & "' and rKey = '" & RegKey & "';" ' Update for Cash / Bank

    '                M_ = M_ & "Update TblSale Set Price = '" & ed_SRate & "' Where AID = '" &
    '                         ed_AID & "' and rKey = '" & RegKey & "';" ' Update for price

    '                M_ = M_ & "INSERT INTO TblLog(Action,Usr,rKey,Remark) values (N'ရောင်းဈေး ပြင်ခြင်း','" & RegAcNo & "','" & RegKey &
    '                        "',N'" & ChPrice_VNo_StName & "');"

    '                If CreateTBL(M_) = True Then
    '                    'Dgv_Refund.Rows.Remove(Dgv_Refund.CurrentRow)
    '                    Dgv_Refund.DataSource = Nothing
    '                    DgvVr.Rows.Remove(DgvVr.CurrentRow)
    '                    'Dgv_Refund.CurrentRow.Cells(8).Value = ed_SRate
    '                    MsgBox("Change Complete!")
    '                Else
    '                    MsgBox("Error!")
    '                End If
    '                ChPrice_CAmt = 0
    '                ChPrice_BAmt = 0
    '                ChPrice_AID = 0
    '                ChPrice_VNo_StName = ""
    '            Else
    '                MsgBox(rtn)
    '            End If

    '        End If

    '    Catch ex As Exception
    '        MsgBox("error! " & ex.Message)
    '    End Try
    'End Sub
    Public Function SalePriceChange(ByVal v1 As String) As String
        Try

            Dim CAID_ As Integer = 0
            'Dim da As SqlDataAdapter
            'Dim ds As New DataSet
            'Dim Sq_ As String = "Select Top(1) CID,csh_Amt as csh_Amt,bnk_Amt as bnk_Amt," &
            '    "bankName,StockName,AID,VNo from TblSale As S " & v1 & " and isReturn <> 1 and (csh_Amt > 0 or " &
            '    "bnk_Amt > 0)"
            'Dim VNo As String = ""
            'da = New SqlDataAdapter(Sq_, conn)
            'da.Fill(ds, "E")
            'Dim dt As DataTable
            'dt = Api_DtTable("http://" & ApiUrl & "/api/Sale/SalePriceChange/" & DbName & "/" & v1 & "/" & RegKey)

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("Vno") = v1
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Sale/SalePriceChange_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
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
                Return "Bank နှင့် Cash ပေးချေထားသော ဘောက်ချာကို ပြင်မရပါ။"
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
    'Public Function SalePriceChange(ByVal v1 As String) As String
    '    Try

    '        Dim CAID_ As Integer = 0
    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet
    '        Dim Sq_ As String = "Select Top(1) CID,csh_Amt as csh_Amt,bnk_Amt as bnk_Amt," &
    '            "bankName,StockName,AID,VNo from TblSale As S " & v1 & " and isReturn <> 1 and (csh_Amt > 0 or " &
    '            "bnk_Amt > 0)"
    '        Dim VNo As String = ""
    '        da = New SqlDataAdapter(Sq_, conn)
    '        da.Fill(ds, "E")

    '        If ds.Tables("E").Rows().Count > 0 Then
    '            ChPrice_CAmt = ds.Tables("E").Rows(0).Item("csh_Amt")
    '            ChPrice_BAmt = ds.Tables("E").Rows(0).Item("bnk_Amt")
    '            ChPrice_AID = ds.Tables("E").Rows(0).Item("AID")
    '            CAID_ = ds.Tables("E").Rows(0).Item("CID")
    '            ChPrice_VNo_StName = "Vou. " & ds.Tables("E").Rows(0).Item("VNo").ToString & ", Stock Name: " &
    '                ds.Tables("E").Rows(0).Item("StockName").ToString
    '        Else
    '            Return "Invalid Voucher!"
    '        End If
    '        If ChPrice_CAmt > 0 And ChPrice_BAmt > 0 Then
    '            Return "Bank နှင့် Cash ပေးချေထားသော ဘောက်ချာကို ပြင်မရပါ။"
    '        End If
    '        If CAID_ > 0 Then
    '            Return "အကြွေးရောင်းထားသော ပစ္စည်းကို ဈေးနှုန်း ပြင်မရပါ။"
    '        Else
    '            Return ""
    '        End If

    '    Catch ex As Exception
    '        Return ("Error: " & ex.Message)
    '    End Try
    'End Function
    Private Sub DgvMoney()
        If x_VrInPoint = True Then
            DgvVr.Columns(5).DefaultCellStyle.Format = "N2"

            DetailsDgv.Columns(5).DefaultCellStyle.Format = "N2"
            DetailsDgv.Columns(6).DefaultCellStyle.Format = "N2"
            DetailsDgv.Columns(7).DefaultCellStyle.Format = "N2"
            DetailsDgv.Columns(8).DefaultCellStyle.Format = "N2"

            Dgv_Refund.Columns(3).DefaultCellStyle.Format = "N2"
            Dgv_Refund.Columns(4).DefaultCellStyle.Format = "N2"

            DGVDeliPick.Columns(2).DefaultCellStyle.Format = "N2"
        Else
            DgvVr.Columns(5).DefaultCellStyle.Format = "N0"

            DetailsDgv.Columns(5).DefaultCellStyle.Format = "N0"
            DetailsDgv.Columns(6).DefaultCellStyle.Format = "N0"
            DetailsDgv.Columns(7).DefaultCellStyle.Format = "N0"
            DetailsDgv.Columns(8).DefaultCellStyle.Format = "N0"

            Dgv_Refund.Columns(3).DefaultCellStyle.Format = "N0"
            Dgv_Refund.Columns(4).DefaultCellStyle.Format = "N0"

            DGVDeliPick.Columns(2).DefaultCellStyle.Format = "N0"
        End If
    End Sub
    Public Sub CtrlAdd()
        AddCtrlStd = True
        AddHandler Dgv_Refund.MouseClick, AddressOf Dgv_MouseClick
        AddHandler btnOk.Click, AddressOf Button2_Click
    End Sub
    Private Sub UC_P2_Leave(sender As Object, e As EventArgs) Handles Me.Leave
        If AddCtrlStd = True Then
            CtrlRemove()
        End If
    End Sub
    Public Sub CtrlRemove()
        AddCtrlStd = False
        RemoveHandler Dgv_Refund.MouseClick, AddressOf Dgv_MouseClick
        RemoveHandler btnOk.Click, AddressOf Button2_Click
        btnOk.Controls.Clear()
    End Sub
    Private Sub UC_P2_Enter(sender As Object, e As EventArgs) Handles Me.Enter
        If AddCtrlStd = False Then
            CtrlAdd()
        End If
    End Sub
    Private Sub UC_P2_VisibleChanged(sender As Object, e As EventArgs) Handles Me.VisibleChanged
        If Me.Visible = False AndAlso AddCtrlStd = True Then
            CtrlRemove()
        End If
    End Sub
    Public Sub LoadIni()
        CtrlAdd()

        rtnType = ""
        Button3.Visible = False
        Button2.Visible = False
        btnOk.Visible = False

        DgV_(DgvVr)
        DgV_(Dgv_All)
        DgV_(DgvRefund)
        DgV_(DGVDeliPick)

        RePrint = 0

        Dgv_All.Visible = True
        Dgv_Refund.Visible = False

        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("ဘောက်ချာပြန်ထုတ်ရန်", Nothing, New EventHandler(AddressOf Dele))
        MenuStrip1.Items.Add("ငွေပြန်အမ်းရန်", Nothing, New EventHandler(AddressOf SRtn))
        MenuStrip1.Items.Add("CASH / BANK ပြင်ရန်", Nothing, New EventHandler(AddressOf ChangeCashBank))
        MenuStrip1.Items.Add("အရောင်းဝန်ထမ်းပြင်ရန်", Nothing, New EventHandler(AddressOf ChangeCashier))
        If is_Delivery Then
            MenuStrip1.Items.Add("Pick Deli", Nothing, New EventHandler(AddressOf DeliPick)) 'Control နှင့်ချိတ်ရန်
            MenuStrip1.Items.Add("Remove Deli", Nothing, New EventHandler(AddressOf RemoveDeli))
        End If
        MenuStrip1.Hide()
        DgvVr.DataSource = Nothing

        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select CName From TblCProfile", con_off)
        da.Fill(ds, "E")
        Dim R As DataRow = ds.Tables("E").NewRow
        R("CName") = ""
        ds.Tables("E").Rows.InsertAt(R, 0)

        cboCustomer.DataSource = ds.Tables("E")
        cboCustomer.DisplayMember = "CName"

        If is_Delivery Then
            DgvVr.Columns(8).Visible = True
            DgvVr.Columns(9).Visible = True
        Else
            DgvVr.Columns(8).Visible = False
            DgvVr.Columns(9).Visible = False
        End If
        'AddHandler Dgv_Refund.MouseClick, AddressOf Dgv_MouseClick

        MenuStrip2.Font = Ft11
        MenuStrip2.ForeColor = Color.White
        MenuStrip2.Items.Clear()
        MenuStrip2.Items.Add("အရေအတွက်လျော့", Nothing, New EventHandler(AddressOf EditQty))
        MenuStrip2.Items.Add("အရောင်းဖျက်ရန်", Nothing, New EventHandler(AddressOf DelQty))
        'MenuStrip2.Items.Add("ရောင်ဈေးပြင်ရန် (ဘောက်ပြန်ထုတ်ရာတွင်ပြင်သွားမည်မဟုတ်)", Nothing, New EventHandler(AddressOf ChangeSalePrice))
        MenuStrip2.Hide()
        'AddHandler btnOk.Click, AddressOf Button2_Click

        'If Std_Currency <> "" Then
        'DgvVr.Columns(6).Visible = True
        'Else
        '    DgvVr.Columns(6).Visible = False
        'End If

        If is_ImeiUsed = True Then '17
            Dgv_Refund.Columns(17).Visible = True
        Else
            Dgv_Refund.Columns(17).Visible = False
        End If

        If is_SaleFocUsed Then
            Dgv_All.Columns(8).Visible = True
        Else
            Dgv_All.Columns(8).Visible = False
        End If

        Dim bTable As DataTable = Get_DeliOff()
        Dim Rd As DataRow = bTable.NewRow
        Rd("DName") = ""
        bTable.Rows.InsertAt(Rd, 0)
        cboDeli.DataSource = bTable
        cboDeli.DisplayMember = "DName"
        PnlDeli.Visible = False

        DgvMoney()
    End Sub
    Private Sub EditQty()
        MenuStrip2.Hide()
        Try
            Dim d2 As Integer = MessageBox.Show("အရောင်း အရေအတွက်လျော့မည်?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim avlRQty As Double = ChangeNumber(Dgv_Refund.CurrentRow.Cells(22).Value.ToString)
                Dim avlRpQty As Double = ChangeNumber(Dgv_Refund.CurrentRow.Cells(23).Value.ToString)

                Dim Su_Qty_Str As String = Dgv_Refund.CurrentRow.Cells(26).Value.ToString 'SaveSuQty
                Dim Su_List_Str As String = Dgv_Refund.CurrentRow.Cells(27).Value.ToString 'SaveSuName
                Dim SaveSuQtyFList As String = Dgv_Refund.CurrentRow.Cells(29).Value.ToString 'SaveSuQtyFList

                If avlRQty > 0 Then
                    Dim u1 As Double = 0
                    Dim u2 As Double = 0
                    Dim u3 As Double = 0
                    Dim u4 As Double = 0
                    Dim PerPrice As String = Dgv_Refund.CurrentRow.Cells(28).Value.ToString 'duPriceName
                    With FrmRefundQty
                        Dim Su_Qty() As String = Su_Qty_Str.Split("¢") ' rows(0).Item("SaveSuQty").ToString.Split("¢")
                        Dim Su_List() As String = Su_List_Str.Split("¢") ' rows(0).Item("SaveSuName").ToString.Split("¢")
                        .lbl1Unit.Text = Su_List(0)
                        .lbl2Unit.Text = Su_List(1)
                        .lbl3Unit.Text = Su_List(2)
                        .lbl4Unit.Text = Su_List(3)

                        .txt1Unit.Text = Su_Qty(0)
                        .txt2Unit.Text = Su_Qty(1)
                        .txt3Unit.Text = Su_Qty(2)
                        .txt4Unit.Text = Su_Qty(3)

                        If Su_List(0) <> "" Then
                            .lbl1Unit.Enabled = True
                            .txt1Unit.Enabled = True
                        Else
                            .lbl1Unit.Enabled = False
                            .txt1Unit.Enabled = False
                        End If
                        If Su_List(1) <> "" Then
                            .lbl2Unit.Enabled = True
                            .txt2Unit.Enabled = True
                        Else
                            .lbl2Unit.Enabled = False
                            .txt2Unit.Enabled = False
                        End If
                        If Su_List(2) <> "" Then
                            .lbl3Unit.Enabled = True
                            .txt3Unit.Enabled = True
                        Else
                            .lbl3Unit.Enabled = False
                            .txt3Unit.Enabled = False
                        End If
                        If Su_List(3) <> "" Then
                            .lbl4Unit.Enabled = True
                            .txt4Unit.Enabled = True
                        Else
                            .lbl4Unit.Enabled = False
                            .txt4Unit.Enabled = False
                        End If

                        .lblPerPrice.Text = PerPrice

                        RePrint = 2
                        .ShowDialog()
                        '.OrgQty.Text = Qty
                        '.txtPrice.Text = Tp(Dgv_Refund.CurrentRow.Cells(8).Value)
                        u1 = ChangeNumber(.txt1Unit.Text)
                        u2 = ChangeNumber(.txt2Unit.Text)
                        u3 = ChangeNumber(.txt3Unit.Text)
                        u4 = ChangeNumber(.txt4Unit.Text)
                        Dim gP As String = PerPrice.Replace(" ဈေး", "")
                        Dim Su_Flist() As String = SaveSuQtyFList.Split("¢")
                        Dim SuQtyOne_ As Double = 0
                        For r As Integer = 0 To Su_List.Length - 1
                            If Su_List(r) = gP Then
                                SuQtyOne_ = r + 1 'Su_Flist(r)
                                Exit For
                            End If
                        Next

                        Dim t_sQty As Double = Cal_SaleTotal(Su_Flist(0), Su_Flist(1), Su_Flist(2), Su_Flist(3), SuQtyOne_, u1, u2, u3, u4)
                        Dim pQty As Double = Cal_PurchaseTotal(Su_Flist(0), Su_Flist(1), Su_Flist(2), Su_Flist(3), u1, u2, u3, u4) 'CalQty_Uint(Su_Flist(0), Su_Flist(1), Su_Flist(2), Su_Flist(3))

                        If t_sQty <= 0 Then
                            'RmRow()
                            MsgBox("အရေအတွက်ပြင်မရပါ / ဖျက်ပါ")
                            'txtBarCode.Focus()
                            Exit Sub
                        End If
                        If avlRQty < t_sQty Then
                            MsgBox("ပြင်နိုင်သောအရေအတွက်ထက်ကျော်လွန်နေပါသည် ပြင်မရပါ။")
                            'txtBarCode.Focus()
                            Exit Sub
                        End If
                        Dgv_Refund.CurrentRow.Cells(24).Value = avlRQty - t_sQty
                        Dgv_Refund.CurrentRow.Cells(25).Value = avlRpQty - pQty
                        Dgv_Refund.CurrentRow.Cells(30).Value = u1 & "¢" & u2 & "¢" & u3 & "¢" & u4 ' to update SaveSuQty
                        Dgv_Refund.CurrentRow.Cells(15).Value = "1"
                        btnOk.Visible = True
                        'Dim Get_Lst() As String = RtnSUnitLintl(gRow(0).Item("SaveSuName").ToString, Suq, gRow(0).Item("pUName").ToString)
                        'Dim dQty As String = Get_Lst(0)
                        'End If
                    End With
                Else
                    MsgBox("အရောင်းပြန်အမ်းပြီးဖြစ်ပါတယ်။ အရေအတွက် ပြင်မရပါ!")
                End If
            End If
        Catch ex As Exception

        End Try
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
    '           Dim t_sQty As Double = Cal_SaleTotal(Su_Qty(0), Su_Qty(1), Su_Qty(2), Su_Qty(3), rows(0).Item("SuQtyOne"))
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

    Private Sub DelQty()
        MenuStrip2.Hide()
        Try
            Dim avlRQty As Double = ChangeNumber(Dgv_Refund.CurrentRow.Cells(22).Value.ToString)
            If avlRQty > 0 Then
                Dim d2 As Integer = MessageBox.Show("အရောင်းစာရင်းဖျက်မည်?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                If d2 = 6 Then
                    With Dgv_Refund.CurrentRow
                        rtnType = "အရောင်းစာရင်းဖျက်ခြင်း"
                        .Cells(15).Value = "1"
                        .Cells(24).Value = .Cells(22).Value
                        .Cells(25).Value = .Cells(23).Value
                        .Cells(30).Value = "0¢0¢0¢0"  ' to update SaveSuQty
                        RePrint = 2
                        btnOk.Visible = True
                    End With
                End If
            Else
                MsgBox("အရောင်းပြန်အမ်းပြီးဖြစ်ပါတယ်။ အရေအတွက် ဖျက်မရပါ!")
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub MenuStrip1_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip1.MouseLeave
        MenuStrip1.Hide()
    End Sub
    Private Sub MenuStrip1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip1.Paint
        Form_Gradient(Me.MenuStrip1, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub DGPurchase_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles DgvVr.MouseClick
        Try
            If DgvVr.Rows.Count > 0 Then
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = DgvVr.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = DgvVr.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = DgvVr.HitTest(e.X, e.Y)
                    If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                        MenuStrip1.Location = New Point(e.X, e.Y + 10)
                        MenuStrip1.Show()
                    End If
                End If
            End If
            '     End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub MenuStrip2_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip2.Click
        MenuStrip2.Hide()
    End Sub
    Private Sub MenuStrip2_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip2.Paint
        Form_Gradient(Me.MenuStrip2, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub Dgv_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) 'Handles DataGridView1.MouseClick
        Try
            If Dgv_Refund.Rows.Count > 0 Then
                'Dim Qty As Double = ChangeNumber(Dgv.CurrentRow.Cells(13).Value.ToString)
                'If Qty = 0 Then
                '    MsgBox("Invalid Edit!")
                '    Exit Sub
                'End If
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = Dgv_Refund.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = Dgv_Refund.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = Dgv_Refund.HitTest(e.X, e.Y)
                    If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                        MenuStrip2.Location = New Point(MousePosition.X - 170, e.Y + 250)
                        MenuStrip2.Show()
                    End If
                End If
            End If
            '     End If
        Catch ex As Exception
            'MsgBox("Invalid Edit!")
        End Try
    End Sub
    Private Sub UCSReprint_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dgv_All = Me.DetailsDgv
        Dgv_Refund = Me.DgvRefund
        btnOk = Me.Button2
        cboStation.DataSource = Store_Table
        cboStation.DisplayMember = "Store"
        cboStation.Text = LoginStore
    End Sub
    Private Sub DgV_(ByVal dgv As DataGridView)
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
    Private Sub PictureBox4_Click(sender As Object, e As EventArgs) Handles PictureBox4.Click
        FindVrNo()
    End Sub

    '      Dim ad_ As String = ""
    '      If Store <> "" Then ad_ = ad_ & " and S.Store = N'" & Store & "'"
    '      If VrNo <> "" Then ad_ = ad_ & " and S.VNo = N'" & VrNo & "'"
    '      If cboCustomer.Text <> "" Then ad_ = ad_ & " and S.CID = (Select Top(1) AID From TblCProfile Where CName = N'" & cboCustomer.Text & "' and rKey = '" & RegKey & "')"
    '      Dim DName As String = "(SELECT TOP 1 p.DName  FROM TblDProfile AS p  WHERE p.AID = MAX(S.DliAID) AND p.rKey = '" & RegKey & "') as DeliName,"

    '      Dim wq As String = "SELECT  ISNULL(ROUND(SUM(CASE WHEN S.isFOC = 0  THEN (S.Qty * ((S.Price + S.Tax) - S.Discount)) ELSE 0 END), 2), 0) AS Total,
    '  CONVERT(VARCHAR,MIN(S.IDate),103)  AS IDate, CASE WHEN MAX(B.InAmt_b) > 0  THEN MAX(B.bankName)  ELSE 'CASH'  END AS bankName,MAX(C.CName) AS CName," & DName &
    '  "MAX(S.Staff) AS Staff,MAX(S.DliAID) AS DliAID,MAX(S.isPick) AS isPick, ROW_NUMBER() OVER (ORDER BY MAX(S.AID) ASC) AS Row,
    '  S.VNo,ROUND(SUM(S.Qty),2) AS Qty FROM TblSale AS S LEFT JOIN TblBalance AS B ON B.VNo = S.VNo AND B.rKey = '" & RegKey & "' LEFT JOIN TblCProfile AS C 
    '  ON C.AID = (SELECT TOP 1 CID FROM TblSale AS J WHERE J.VNo = S.VNo AND J.rKey = '" & RegKey & "') AND C.rKey = '" & RegKey & "' WHERE S.IDate BETWEEN '" & dt1 & "' AND '" & dt2 & "'
    'AND S.rKey = '" & RegKey & "'" & ad_ & "  AND S.Qty <> 0 GROUP BY S.VNo ORDER BY MAX(S.AID) ASC;"

    'Dim da As SqlDataAdapter
    'Dim ds As New DataSet
    'da = New SqlDataAdapter(wq, conn)
    'da.Fill(ds, "E")
    'dt = ds.Tables("E")
    Private Sub FindVrNo()
        'Dim dt1 As String = txtSDate.Text
        'Dim dt2 As String = txtEDate.Text
        Dim VrNo As String = txtVrNo.Text
        Dim Store As String = cboStation.Text
        If Store = "" Then
            MsgBox("ဆိုင် / ဆိုင်ခွဲ ရွေးချယ်ပါ။")
            Exit Sub
        End If
        'Dim dt As DataTable
        Dim dts As String = txtSDate.Value.ToString("yyyy-MM-dd")
        Dim dte As String = txtEDate.Value.ToString("yyyy-MM-dd")

        Dim vrNoParam As String = If(String.IsNullOrWhiteSpace(VrNo), "NULL", VrNo)
        Dim customerParam As String = If(String.IsNullOrWhiteSpace(cboCustomer.Text), "NULL", cboCustomer.Text)
        'dt = Api_DtTable("http://" & ApiUrl & "/api/Sale/FindVrNo/" & DbName & "/" & Store & "/" & vrNoParam & "/" & customerParam & "/" & RegKey & "/" & dts & "/" & dte)

        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("Store") = Store
        jsonObject("VrNo") = vrNoParam
        jsonObject("cboCustomer") = customerParam
        jsonObject("dts") = dts
        jsonObject("dte") = dte
        Dim jsonToSend As String = jsonObject.ToString()
        Dim dt As DataTable
        Dim api As ApiResult = PostJsonToApi_DT("Sale/FindVrNo_2", jsonToSend)
        If api.Success Then
            dt = api.Table
        Else
            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
            Exit Sub
        End If

        With DgvVr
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
                    'RQty
                Next
                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders

                Rpt_Print_Label = "အရောင်းဘောက်ချာ Find Data"
                Rpt_Print_Dgv = DgvVr
            End If
        End With
        empty()
    End Sub
    Private Sub empty()
        btnOk.Visible = False
        Button3.Visible = False
        Dgv_Refund.DataSource = Nothing
        lblName.Text = ""
        lblVrNo.Text = ""
        lblAmount.Text = "0"
    End Sub
    Private Sub Button2_Click(sender As Object, e As EventArgs) ' Handles Button2.Click
        If btnOk.Visible = True Then
            Select Case RePrint
                Case 1
                    Global_Print(Lbl_P, Lbl_Dta, V_lbl, True, x_PrinterName, x_CrPrintVrSize, V_lbl(0))
                    Prt_Vr_DGV_2.Rows.Clear()
                    Dgv_All.Rows.Clear()
                    RePrint = 0
                    lblName.Text = ""
                    lblVrNo.Text = ""
                    lblAmount.Text = "0"
                    btnOk.Visible = False
                    PnlDeli.Visible = False
                Case 2
                    PnlDeli.Visible = False
                    With FrmSetRntRmk
                        .ShowDialog()
                        Edit_Purchaseing(False, .txtRmk.Text)
                    End With
                Case 3
                    If cboDeli.Text = "" Then
                        MsgBox("Deli Name ရွေးပါ။")
                        Exit Sub
                    End If
                    If cboDeliMen.Text = "" Then
                        MsgBox("Delivery Men ရွေးပါ။")
                        Exit Sub
                    End If
                    RePrint = 0
                    DoDeliPick()
                    DGVDeliPick.Rows.Clear()
                    Dgv_All.Rows.Clear()
                    lblName.Text = ""
                    lblVrNo.Text = ""
                    lblAmount.Text = "0"
                    PnlDeli.Visible = False
                    cboDeliMen.DataSource = Nothing
                    txtDeliRemark.Text = ""
                    btnOk.Visible = False
            End Select

        End If
    End Sub
    Public Function GetRefund(ByVal v1 As String) As Boolean
        Try

            'Dim ds As New DataSet
            'Dim a_ As String = "(Case When isFOC = 1 Then ' #(FOC)' else '' END)) as StockName"
            'Dim f_ As String = "CASE WHEN isFOC = 1 THEN (Qty * (Price - Discount)) ELSE 0 END as FOC,"
            'Dim cName As String = "ISNULL((Select Top(1) D1.CName from TblCProfile As D1 where D1.AID = S.CID and rKey = '" & RegKey & "'),'') As CName,"
            'Dim Sq_ As String = "Select  " & f_ & cName & "ROW_NUMBER() OVER(ORDER BY S.Barcode ASC) AS Row,AID,Barcode,(StockName + " & a_ & "," &
            '    "Store,convert(varchar,IDate,103) as IDate,VNo,dQty,(Qty * (Price - Discount)) as Total,(Price - Discount) As SRate," &
            '    "Qty,pQty,CID,PPrice,'' as edit,isCrdSale,IMEI,isConsign,Discount,Tax,(Qty * Tax) as TaxTotal,isFOC from TblSale As S " & v1 & " and isReturn = 0"
            'da = New SqlDataAdapter(Sq_, conn)
            'da.Fill(ds, "E")

            'Dim dt As DataTable
            'dt = Api_DtTable("http://" & ApiUrl & "/api/Sale/GetRefund/" & DbName & "/" & v1 & "/" & RegKey)

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("VrNo") = v1

            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Sale/GetRefund_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Return False
            End If

            With Dgv_Refund
                .EditMode = DataGridViewEditMode.EditProgrammatically
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 31
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "StockName"
                    .Columns(2).DataPropertyName = "dQty"
                    .Columns(3).DataPropertyName = "SRate"
                    .Columns(4).DataPropertyName = "Total"
                    .Columns(5).DataPropertyName = "IDate"
                    .Columns(6).DataPropertyName = "VNo"
                    .Columns(7).DataPropertyName = "Barcode"
                    .Columns(8).DataPropertyName = "Store"
                    .Columns(9).DataPropertyName = "PPrice"
                    .Columns(10).DataPropertyName = "AID"
                    .Columns(11).DataPropertyName = "CID"
                    .Columns(12).DataPropertyName = "Qty"
                    .Columns(13).DataPropertyName = "pQty"
                    .Columns(14).DataPropertyName = "CName"
                    .Columns(15).DataPropertyName = "edit"
                    .Columns(16).DataPropertyName = "isCrdSale"
                    .Columns(17).DataPropertyName = "IMEI"
                    .Columns(18).DataPropertyName = "isConsign"
                    .Columns(19).DataPropertyName = "Discount"
                    .Columns(20).DataPropertyName = "Tax"
                    .Columns(21).DataPropertyName = "isFOC"
                    '.Columns(22).DataPropertyName = "Now Ed Qty"
                    '22 is Ed Qty
                    .Columns(22).DataPropertyName = "avlRQty" 'Return  လုပ်လို့ရတဲ့ qTy
                    .Columns(23).DataPropertyName = "avlRpQty" 'Return  လုပ်လို့ရတဲ့ qTy

                    '.Columns(24).DataPropertyName = "ReduceQty"
                    '.Columns(25).DataPropertyName = "ReducepQty"
                    'Dim Su_Qty_Str As String = Dgv_Refund.CurrentRow.Cells(26).Value.ToString 'SaveSuQty
                    'Dim Su_List_Str As String = Dgv_Refund.CurrentRow.Cells(27).Value.ToString 'SaveSuName
                    'Dim SaveSuQtyFList As String = Dgv_Refund.CurrentRow.Cells(29).Value.ToString 'SaveSuQtyFList
                    'Dim PerPrice As String = Dgv_Refund.CurrentRow.Cells(28).Value.ToString 'duPriceName
                    'Dgv_Refund.CurrentRow.Cells(30).Value = u1 & "¢" & u2 & "¢" & u3 & "¢" & u4 ' to update SaveSuQty
                    'SaveSuQty,SaveSuName,duPriceName,SaveSuQtyFList

                    .Columns(26).DataPropertyName = "SaveSuQty"
                    .Columns(27).DataPropertyName = "SaveSuName"
                    .Columns(28).DataPropertyName = "duPriceName"
                    .Columns(29).DataPropertyName = "SaveSuQtyFList"
                    '  .Columns(30).DataPropertyName = "UpdSaveSuQty" 

                    Dim r1 As Double = dt.Compute("SUM(TaxTotal)", "")
                    Dim r2 As Double = dt.Compute("SUM(Total)", "")
                    Dim fo As Double = dt.Compute("SUM(FOC)", "")
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    lblAmount.Text = Tp((r2 + r1) - fo)
                    lblName.Text = Dgv_Refund.Rows(0).Cells(14).Value.ToString
                    lblVrNo.Text = Dgv_Refund.Rows(0).Cells(6).Value.ToString

                    Rpt_Print_Label = v1
                    Rpt_Print_Dgv = Dgv_Refund
                    .Columns(17).Visible = False
                    Return True
                Else
                    Return False
                End If
            End With

        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Return False
        End Try
    End Function
    Public Sub Edit_Purchaseing(ByVal DelStd As Boolean, ByVal rmk As String)
        Try
            Dim dt_Cgn As New DataTable()
            dt_Cgn.Columns.Add("Barcode", GetType(String))
            dt_Cgn.Columns.Add("Qty", GetType(Double))
            dt_Cgn.Columns.Add("Store", GetType(String))
            dt_Cgn.Columns.Add("rKey", GetType(String))
            If Intr_Condi = True Then
                Dim DefAmt As Double = 0
                Dim ExSq As String = ""
                'Dim VrNo As String = ""
                Dim Store As String = ""
                Dim CashBank As String = ""
                Dim b_VNo As String = lblVrNo.Text ' Dgv_Refund.Rows(0).Cells(2).Value.ToString
                With FrmRefundCashBank
                    .ShowDialog()
                    CashBank = .cboBankName.Text
                End With
                For i As Integer = 0 To Dgv_Refund.Rows.Count - 1
                    With Dgv_Refund.Rows(i)
                        If .Cells(15).Value = "1" Then
                            Dim isFoc As Integer = .Cells(21).Value
                            If isFoc = 0 Then DefAmt += (.Cells(3).Value + .Cells(20).Value) * .Cells(12).Value '((Price - Discount) + Tax) * Qty // if isFOC is False than
                        End If
                    End With
                Next
                Dim ReFundAmt As Double = DefAmt

                Dim isCreditSale As Double = Dgv_Refund.Rows(0).Cells(16).Value
                Dim CID_ As Integer = Dgv_Refund.Rows(0).Cells(11).Value
                If isCreditSale = 1 And CID_ <> 0 Then
                    If ExSq <> "" Then
                        'Dim b_Date As String = Dgv_Refund.Rows(0).Cells(27).Value.ToString("yyyy-MM-dd")
                        Dim dt As DateTime = DateTime.Parse(Dgv_Refund.Rows(0).Cells(27).Value.ToString())
                        Dim b_Date As String = dt.ToString("yyyy-MM-dd")
                        'b_VNo = Dgv_Refund.Rows(0).Cells(2).Value
                        'Dim CashAmt() As Double = GetData3valFromApi("http://" & ApiUrl & "/api/Purchase/PurchaseRefund3val/" & DbName & "/" & b_Date & "/" & b_VNo & "/" & CID_ & "/" & RegKey)

                        Dim InAmt As Double = 0 ' CashAmt(0)
                        Dim InAmt_b As Double = 0 ' CashAmt(1)
                        Dim Blc_AID As Integer = 0 'CInt(CashAmt(2))

                        Dim jsonObject As New JObject()
                        jsonObject("RegKey") = RegKey
                        jsonObject("IDate") = b_Date
                        jsonObject("VrNo") = b_VNo
                        jsonObject("b_SAID") = CID_.ToString()
                        Dim jsonToSend As String = jsonObject.ToString()
                        Dim api As ApiResult = PostJsonToApi_DT("Purchase/PurchaseRefund3val_2", jsonToSend)
                        If api.Success Then
                            InAmt = ChangeNumber(api.val_1)
                            InAmt_b = ChangeNumber(api.val_2)
                            Blc_AID = CInt(ChangeNumber(api.val_3))
                        Else
                            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                            Exit Sub
                        End If

                        Dim Blc_Upd As Double = 0
                        Dim B_Upd As String = ""

                        Dim CashTypeAmt As Double = 0
                        Dim CashType As String
                        If InAmt > 0 Then
                            CashTypeAmt = InAmt
                            CashType = "InAmt"
                        Else
                            CashTypeAmt = InAmt_b
                            CashType = "InAmt_b"
                        End If

                        B_Upd = CashType & " =  " & CashType & " - '" & CashTypeAmt & "'"
                        If DefAmt < CashTypeAmt Then
                            B_Upd = CashType & " =  " & CashType & " - '" & CashTypeAmt & "'"
                            Blc_Upd = DefAmt
                        Else
                            B_Upd = CashType & " =  " & CashType & " - '" & CashTypeAmt & "'"
                            Blc_Upd = CashTypeAmt
                        End If
                        If Blc_Upd > 0 Then
                            Dim d2 As Integer = MessageBox.Show("အရောင်းဘောက်ချာအတွက် သွင်းထားသောငွေ၊ " & CashTypeAmt &
                                                                " ရှိသည်၊ ယခု Cancel အတွက် Amount: " & Blc_Upd & " ကိုနုတ်မည် (Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                            If d2 = 6 Then
                                ReFundAmt = Blc_Upd
                                isCreditSale = 1
                            Else
                                ReFundAmt = 0
                                isCreditSale = 0
                            End If
                        Else
                            ReFundAmt = 0
                            isCreditSale = 0
                        End If
                    End If
                End If

                'ဒီနေရာမှစ၍ API ရေးရန်

                Dim orderListnew As New List(Of Dictionary(Of String, String))()
                For i As Integer = 0 To Dgv_Refund.Rows.Count - 1
                    With Dgv_Refund.Rows(i)
                        If .Cells(15).Value = "1" Then
                            Dim map As New Dictionary(Of String, String)()
                            map("pQty") = .Cells(13).Value.ToString()
                            map("K_BPrice") = .Cells(9).Value.ToString()
                            map("K_Bcode") = .Cells(7).Value.ToString()
                            map("K_Store") = .Cells(8).Value.ToString()
                            map("AID") = .Cells(10).Value.ToString()
                            map("isConsign") = .Cells(18).Value.ToString()
                            map("IMEI") = .Cells(17).Value.ToString()
                            'Double ReduceRQty = Convert.ToDouble(chk.GetProperty("ReduceRQty").GetString()); // ဒါနဲ့ စစ်ရင် ရပြ
                            'Double ReduceRpQty = Convert.ToDouble(chk.GetProperty("ReduceRpQty").GetString());
                            map("ReduceRQty") = .Cells(24).Value.ToString()
                            map("ReduceRpQty") = .Cells(25).Value.ToString()
                            map("UpdSaveSuQty") = .Cells(30).Value.ToString()
                            'ဒီနေရာကျန်
                            orderListnew.Add(map)
                        End If
                    End With
                Next
                Dim jsonObjectnew As New JObject()
                jsonObjectnew("Rmk") = rmk
                jsonObjectnew("Selected_SalePerson") = Selected_SalePerson
                jsonObjectnew("CashBank") = CashBank
                jsonObjectnew("LoginDate") = LoginDate.ToString("yyyy-MM-dd")
                jsonObjectnew("RegKey") = RegKey
                jsonObjectnew("is_ImeiUsed") = is_ImeiUsed.ToString
                jsonObjectnew("is_ExpiredUsed") = is_ExpiredUsed.ToString
                jsonObjectnew("VrNo") = b_VNo
                jsonObjectnew("ReFundAmt") = ReFundAmt.ToString
                jsonObjectnew("LoginStore") = LoginStore
                jsonObjectnew("LoginCashAccount") = LoginCashAccount
                jsonObjectnew("isCreditSale") = isCreditSale.ToString
                jsonObjectnew("RegAcNo") = RegAcNo
                jsonObjectnew("is_Consigment") = is_Consigment.ToString
                jsonObjectnew("CID_") = CID_.ToString
                jsonObjectnew("LogType") = rtnType

                Dim isFIFO_Lifi As Integer = 0
                If St_GpCalculationType = 2 Then isFIFO_Lifi = 1
                If St_GpCalculationType = 3 Then isFIFO_Lifi = 2
                jsonObjectnew("FifoLifo") = isFIFO_Lifi.ToString

                jsonObjectnew("address") = JArray.FromObject(orderListnew)
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/Edit_Refund_Sale", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        Try
                            DgvVr.Rows.Remove(DgvVr.CurrentRow)
                        Catch ex As Exception
                            DgvVr.Rows.Clear()
                        End Try
                        Dgv_Refund.DataSource = Nothing
                        empty()
                    End If
                    MsgBox(responseDictnew("message").ToString())
                End If
            Else
                MsgBox("Offline mode ဖြင့် သုံးမရပါ")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    'For i As Integer = 0 To Dgv_Refund.Rows.Count - 1
    '    With Dgv_Refund.Rows(i)
    '        If .Cells(15).Value = "1" Then
    '            Dim pQty As Double = .Cells(13).Value
    '            Dim K_BPrice As Double = .Cells(9).Value
    '            Dim K_Bcode As String = .Cells(7).Value
    '            Dim K_Store As String = .Cells(8).Value
    '            Dim AID As Integer = .Cells(10).Value
    '            Dim isFoc As Integer = .Cells(21).Value
    '            If pQty <> 0 Then
    '                ExSq = ExSq & "INSERT INTO TblSale (IDate,VNo,Barcode,StockName,Catg,Qty,Discount,Price,Store,CID,rKey, SaleType, AvAID,PPrice," &
    '                " UName,Tax,isReturn,Counter,Cashier,uFormula,duPriceName,dQty,pQty, sUName, SaveSuName, SaveSuQtyFList," &
    '                  "SaveSuQty,ExpDate,VrPaid,Remark,bankName,Staff,SubCatg,BrdnName,DliAID,DMenAID,DliCashType,dliRmk," &
    '                  "pDate,pTime,isPick,isCrdSale,Device,dueDay,RQty,RDate,RRemark,PPriceLP,IMEI,Town,Division,isConsign,isFOC,isFIFOUsed) SELECT Top(1) " &
    '                    "IDate,VNo,Barcode,StockName,Catg,'0' as Qty,Discount,Price,Store,CID,rKey, SaleType, AvAID,PPrice," &
    '                " UName,Tax,'1' as isReturn,Counter,Cashier,uFormula,duPriceName, dQty, pQty,sUName,SaveSuName,SaveSuQtyFList," &
    '                  "SaveSuQty,ExpDate,VrPaid,Remark,N'" & CashBank & "' as bankName,N'" & Selected_SalePerson & "' as Staff,SubCatg,BrdnName,DliAID,DMenAID,DliCashType,dliRmk," &
    '                  "pDate,pTime,isPick,isCrdSale,'Pc' as Device,dueDay,'" & pQty & "' as RQty,'" & LoginDate & "' as RDate,N'" & rmk &
    '                  "' as RRemark,PPriceLP,IMEI,Town,Division,isConsign,isFOC,isFIFOUsed From TblSale WHERE AID = N'" & AID & "' and rKey = '" & RegKey & "';"

    '                If K_Bcode <> "" Then
    '                    ExSq = ExSq & "Update TblStock Set Qty = Qty + '" & pQty & "' Where StockName = N'" & K_Bcode & "' and  Store = N'" & K_Store & "' and rKey = '" & RegKey & "';"
    '                    Dim expClm As String = ""
    '                    Dim Ins_Sql As String = ""
    '                    Dim eDt_sLite As String = ""
    '                    If .Cells(17).Value.ToString <> "" Then
    '                        If is_ExpiredUsed = True Then
    '                            expClm = ",ExpDate"
    '                            Ins_Sql = ",'" & .Cells(17).Value.ToString & "'"
    '                            eDt_sLite = .Cells(17).Value.ToString
    '                            Try
    '                                Dim dtd() As String = .Cells(17).Value.ToString.Split("/")
    '                                Dim xmlDate_0 = New DateTime(dtd(2), dtd(1), dtd(0))
    '                                eDt_sLite = xmlDate_0.ToString("dd/MM/yyyy")
    '                                Ins_Sql = ",'" & xmlDate_0 & "'"
    '                            Catch ex As Exception
    '                            End Try
    '                        Else
    '                            If is_ImeiUsed = True Then
    '                                expClm = ",IMEI"
    '                                Ins_Sql = ",'" & .Cells(17).Value.ToString & "'"
    '                            End If
    '                        End If
    '                    End If
    '                    Dim isConsign As Integer = .Cells(18).Value
    '                    If isConsign = 1 And is_Consigment = True Then
    '                        dt_Cgn.Rows.Add(K_Bcode, pQty, LoginStore, RegKey)
    '                    End If
    '                    If is_ExpiredUsed = True And eDt_sLite <> "" Then
    '                        ExSq = ExSq & "INSERT INTO TblPurchasePrice (SName,Qty,Price,Store,rKey" & expClm & ") values (N'" &
    '                K_Bcode & "','" & pQty & "','" & K_BPrice & "',N'" & K_Store & "','" & RegKey & "'" & Ins_Sql & ")"
    '                    End If
    '                End If
    '            End If
    '        End If
    '    End With
    'Next
    ''asdsadsadasdsa

    'Dim Abt As String = "ကုန်ရောင်း vr. no. " & b_VNo & " အတွက် ငွေပြန်အမ်းခြင်း"
    'Dim O_ As String = ""
    'If ReFundAmt > 0 Then
    '    If CashBank = "CASH" Then 'လက်ငင်း အရောင်း customer ကို ငွေပြန်ပေး cash / bank , အကြွေးဖြစ်ခဲ့ရင် ငွေပြန်မပေး or ငွေပြန်ပေး cash / bank
    '        ExSq = ExSq & "INSERT INTO TblBalance (VNo,OutAmt,CAID,Abt,Store,Type,rKey,bankName,CashAccount,isCrdSale) values ("
    '        ExSq = ExSq & "N'" & VrNo & "','" & ReFundAmt & "','" & CID_ & "',N'" & Abt & "',N'" & LoginStore & "','SRA','" & RegKey & "',N'" & CashBank &
    '                "',N'" & LoginCashAccount & "','" & isCreditSale & "');"
    '    Else
    '        ExSq = ExSq & "INSERT INTO TblBalance (VNo,OutAmt_b,CAID,Abt,Store,Type,rKey,bankName,CashAccount,isCrdSale) values ("
    '        ExSq = ExSq & "N'" & VrNo & "','" & ReFundAmt & "','" & CID_ & "',N'" & Abt & "',N'" & LoginStore & "','SRA','" & RegKey & "',N'" & CashBank &
    '                "',N'" & LoginCashAccount & "','" & isCreditSale & "');"
    '    End If
    'End If
    'ExSq = ExSq & "INSERT INTO TblLog(Action,Usr,rKey,Remark) values (N'Refund',N'" & RegAcNo & "','" & RegKey &
    '    "',N'ဘောက်ချာနံပါတ်၊ " & VrNo & ", မှတ်ချက်၊ " & rmk & "');"
    'If ExSq <> "" Then
    '    Dim sale_Cgn As Integer = 0
    '    If dt_Cgn.Rows.Count > 0 Then
    '        sale_Cgn = 1
    '    End If
    '    Dim std As Boolean = ExcuteConsign_SRtn(ExSq, dt_Cgn, sale_Cgn)
    '    If std Then
    '        Try
    '            DgvVr.Rows.Remove(DgvVr.CurrentRow)
    '        Catch ex As Exception
    '            DgvVr.Rows.Clear()
    '        End Try
    '        Dgv_Refund.DataSource = Nothing
    '        MsgBox("အရောင်းပြင်ပြီးပါပြီ။")
    '        empty()
    '    Else
    '        MsgBox("Error")
    '    End If
    'End If

    'Public Sub Edit_Purchaseing(ByVal DelStd As Boolean, ByVal rmk As String)
    '    Try
    '        Dim dt_Cgn As New DataTable()
    '        dt_Cgn.Columns.Add("Barcode", GetType(String))
    '        dt_Cgn.Columns.Add("Qty", GetType(Double))
    '        dt_Cgn.Columns.Add("Store", GetType(String))
    '        dt_Cgn.Columns.Add("rKey", GetType(String))
    '        If Intr_Condi = True Then
    '            'Dim StUpdSqLiteOth As String = ""
    '            Dim DefAmt As Double = 0
    '            Dim ExSq As String = ""
    '            'Dim Ex_Sqlite As String = ""
    '            Dim VrNo As String = ""
    '            Dim Store As String = ""
    '            'Dim PPrice_Sync As String = ""
    '            'Dim STime As String = Now.TimeOfDay().ToString()
    '            'Dim kd_ As Date = DgvVr.Rows(0).Cells(1).Value.ToString
    '            'Dim gDate As String = DgvVr.Rows(0).Cells(1).Value.ToString
    '            'Dim dateFormat As String = "yyyy-MM-dd"
    '            'Dim K_Date As DateTime = DateTime.ParseExact(gDate, dateFormat, System.Globalization.CultureInfo.InvariantCulture)
    '            'If convertedDate <> Today.Date Then
    '            '    MsgBox("တနေ့တာအတွင်း ကျော်လွန်၍ ပြင်မရပါ။")
    '            '    Exit Sub
    '            'End If
    '            Dim CashBank As String = ""
    '            With FrmRefundCashBank
    '                .ShowDialog()
    '                CashBank = .cboBankName.Text
    '            End With
    '            'Dim S_CBName As String = ""
    '            'If CashBank <> "CASH" Then S_CBName = CashBank
    '            For i As Integer = 0 To Dgv_Refund.Rows.Count - 1
    '                With Dgv_Refund.Rows(i)
    '                    If .Cells(15).Value = "1" Then
    '                        Dim pQty As Double = .Cells(13).Value
    '                        Dim K_BPrice As Double = .Cells(9).Value
    '                        Dim K_Bcode As String = .Cells(7).Value
    '                        Dim K_Store As String = .Cells(8).Value
    '                        Dim AID As Integer = .Cells(10).Value
    '                        Dim isFoc As Integer = .Cells(21).Value
    '                        If isFoc = 0 Then DefAmt += (.Cells(3).Value + .Cells(20).Value) * .Cells(12).Value '((Price - Discount) + Tax) * Qty // if isFOC is False than
    '                        If pQty <> 0 Then
    '                            ExSq = ExSq & "INSERT INTO TblSale (IDate,VNo,Barcode,StockName,Catg,Qty,Discount,Price,Store,CID,rKey, SaleType, AvAID,PPrice," &
    '                            " UName,Tax,isReturn,Counter,Cashier,uFormula,duPriceName,dQty,pQty, sUName, SaveSuName, SaveSuQtyFList," &
    '                              "SaveSuQty,ExpDate,VrPaid,Remark,bankName,Staff,SubCatg,BrdnName,DliAID,DMenAID,DliCashType,dliRmk," &
    '                              "pDate,pTime,isPick,isCrdSale,Device,dueDay,RQty,RDate,RRemark,PPriceLP,IMEI,Town,Division,isConsign,isFOC,isFIFOUsed) SELECT Top(1) " &
    '                                "IDate,VNo,Barcode,StockName,Catg,'0' as Qty,Discount,Price,Store,CID,rKey, SaleType, AvAID,PPrice," &
    '                            " UName,Tax,'1' as isReturn,Counter,Cashier,uFormula,duPriceName, dQty, pQty,sUName,SaveSuName,SaveSuQtyFList," &
    '                              "SaveSuQty,ExpDate,VrPaid,Remark,N'" & CashBank & "' as bankName,N'" & Selected_SalePerson & "' as Staff,SubCatg,BrdnName,DliAID,DMenAID,DliCashType,dliRmk," &
    '                              "pDate,pTime,isPick,isCrdSale,'Pc' as Device,dueDay,'" & pQty & "' as RQty,'" & LoginDate & "' as RDate,N'" & rmk &
    '                              "' as RRemark,PPriceLP,IMEI,Town,Division,isConsign,isFOC,isFIFOUsed From TblSale WHERE AID = N'" & AID & "' and rKey = '" & RegKey & "';"

    '                            If K_Bcode <> "" Then
    '                                ExSq = ExSq & "Update TblStock Set Qty = Qty + '" & pQty & "' Where StockName = N'" & K_Bcode & "' and  Store = N'" & K_Store & "' and rKey = '" & RegKey & "';"
    '                                Dim expClm As String = ""
    '                                Dim Ins_Sql As String = ""
    '                                Dim eDt_sLite As String = ""

    '                                If .Cells(17).Value.ToString <> "" Then ' နောက်မှထည့်မည် IMEI ပါ ထည့်ရမယ်
    '                                    If is_ExpiredUsed = True Then
    '                                        expClm = ",ExpDate"
    '                                        Ins_Sql = ",'" & .Cells(17).Value.ToString & "'"
    '                                        eDt_sLite = .Cells(17).Value.ToString
    '                                        Try
    '                                            Dim dtd() As String = .Cells(17).Value.ToString.Split("/")
    '                                            Dim xmlDate_0 = New DateTime(dtd(2), dtd(1), dtd(0))
    '                                            eDt_sLite = xmlDate_0.ToString("dd/MM/yyyy")
    '                                            Ins_Sql = ",'" & xmlDate_0 & "'"
    '                                        Catch ex As Exception
    '                                        End Try
    '                                    Else
    '                                        If is_ImeiUsed = True Then
    '                                            expClm = ",IMEI"
    '                                            Ins_Sql = ",'" & .Cells(17).Value.ToString & "'"
    '                                        End If
    '                                    End If
    '                                    End If
    '                                Dim isConsign As Integer = .Cells(18).Value
    '                                If isConsign = 1 And is_Consigment = True Then
    '                                    dt_Cgn.Rows.Add(K_Bcode, pQty, LoginStore, RegKey)
    '                                End If
    '                                If is_ExpiredUsed = True And eDt_sLite <> "" Then
    '                                    'Sql Server Update
    '                                    ExSq = ExSq & "INSERT INTO TblPurchasePrice (SName,Qty,Price,Store,rKey" & expClm & ") values (N'" &
    '                            K_Bcode & "','" & pQty & "','" & K_BPrice & "',N'" & K_Store & "','" & RegKey & "'" & Ins_Sql & ")"
    '                                End If
    '                            End If
    '                        End If
    '                    End If
    '                End With
    '            Next

    '            'asdsadsadasdsa
    '            Dim ReFundAmt As Double = DefAmt
    '            Dim b_VNo As String = ""
    '            Dim isCreditSale As Double = Dgv_Refund.Rows(0).Cells(16).Value
    '            Dim CID_ As Integer = Dgv_Refund.Rows(0).Cells(11).Value
    '            If isCreditSale = 1 And CID_ <> 0 Then
    '                If ExSq <> "" Then
    '                    Dim b_Date As String = Dgv_Refund.Rows(0).Cells(27).Value
    '                    b_VNo = Dgv_Refund.Rows(0).Cells(2).Value
    '                    Dim CashAmt() As Double = GetString_to_Double3Val("Select Top(1) InAmt,InAmt_b,AID From TblBalance  Where IDate = '" & b_Date & "' and VNo = N'" & b_VNo & "' and CAID = '" & CID_ & "' and rKey = '" & RegKey & "'")

    '                    Dim InAmt As Double = CashAmt(0)
    '                    Dim InAmt_b As Double = CashAmt(1)
    '                    Dim Blc_AID As Integer = CInt(CashAmt(2))

    '                    Dim Blc_Upd As Double = 0
    '                    Dim B_Upd As String = ""

    '                    Dim CashTypeAmt As Double = 0
    '                    Dim CashType As String
    '                    If InAmt > 0 Then
    '                        CashTypeAmt = InAmt
    '                        CashType = "InAmt"
    '                    Else
    '                        CashTypeAmt = InAmt_b
    '                        CashType = "InAmt_b"
    '                    End If

    '                    B_Upd = CashType & " =  " & CashType & " - '" & CashTypeAmt & "'"
    '                    If DefAmt < CashTypeAmt Then
    '                        B_Upd = CashType & " =  " & CashType & " - '" & CashTypeAmt & "'"
    '                        Blc_Upd = DefAmt
    '                    Else
    '                        B_Upd = CashType & " =  " & CashType & " - '" & CashTypeAmt & "'"
    '                        Blc_Upd = CashTypeAmt
    '                    End If
    '                    If Blc_Upd > 0 Then
    '                        Dim d2 As Integer = MessageBox.Show("အရောင်းဘောက်ချာအတွက် သွင်းထားသောငွေ၊ " & CashTypeAmt &
    '                                                            " ရှိသည်၊ ယခု Cancel အတွက် Amount: " & Blc_Upd & " ကိုနုတ်မည် (Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '                        If d2 = 6 Then
    '                            ReFundAmt = Blc_Upd
    '                            isCreditSale = 1
    '                        Else
    '                            ReFundAmt = 0
    '                            isCreditSale = 0
    '                        End If
    '                    Else
    '                        ReFundAmt = 0
    '                        isCreditSale = 0
    '                    End If
    '                End If
    '            End If

    '            Dim Abt As String = "ကုန်ရောင်း vr. no. " & b_VNo & " အတွက် ငွေပြန်အမ်းခြင်း"
    '            If ReFundAmt > 0 Then
    '                If CashBank = "CASH" Then 'လက်ငင်း အရောင်း customer ကို ငွေပြန်ပေး cash / bank , အကြွေးဖြစ်ခဲ့ရင် ငွေပြန်မပေး or ငွေပြန်ပေး cash / bank
    '                    Dim O_ As String = "INSERT INTO TblBalance (VNo,OutAmt,CAID,Abt,Store,Type,rKey,bankName,CashAccount,isCrdSale) values ("
    '                    O_ = O_ & "N'" & VrNo & "','" & ReFundAmt & "','" & CID_ & "',N'" & Abt & "',N'" & LoginStore & "','SRA','" & RegKey & "',N'" & CashBank &
    '                            "',N'" & LoginCashAccount & "','" & isCreditSale & "');"
    '                Else
    '                    Dim O_ As String = "INSERT INTO TblBalance (VNo,OutAmt_b,CAID,Abt,Store,Type,rKey,bankName,CashAccount,isCrdSale) values ("
    '                    O_ = O_ & "N'" & VrNo & "','" & ReFundAmt & "','" & CID_ & "',N'" & Abt & "',N'" & LoginStore & "','SRA','" & RegKey & "',N'" & CashBank &
    '                            "',N'" & LoginCashAccount & "','" & isCreditSale & "');"
    '                End If
    '            End If
    '            ExSq = ExSq & "INSERT INTO TblLog(Action,Usr,rKey,Remark) values (N'အရောင်းပြန်ဝင်',N'" & RegAcNo & "','" & RegKey &
    '                "',N'ဘောက်ချာနံပါတ်၊ " & VrNo & ", မှတ်ချက်၊ " & rmk & "');"
    '            If ExSq <> "" Then
    '                'ExcuteConsign_SRtn
    '                Dim sale_Cgn As Integer = 0
    '                If dt_Cgn.Rows.Count > 0 Then
    '                    sale_Cgn = 1
    '                End If
    '                Dim std As Boolean = ExcuteConsign_SRtn(ExSq, dt_Cgn, sale_Cgn)
    '                If std Then
    '                    Try
    '                        DgvVr.Rows.Remove(DgvVr.CurrentRow)
    '                    Catch ex As Exception
    '                        DgvVr.Rows.Clear()
    '                    End Try
    '                    Dgv_Refund.DataSource = Nothing
    '                    MsgBox("အရောင်းပြင်ပြီးပါပြီ။")
    '                    empty()
    '                Else
    '                    MsgBox("Error")
    '                End If
    '            End If
    '        Else
    '            MsgBox("Offline mode ဖြင့် သုံးမရပါ")
    '        End If
    '    Catch ex As Exception
    '        MsgBox(ex.Message)
    '    End Try
    'End Sub
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        With FrmSetRntRmk
            .ShowDialog()
            RePrint = 2
            For i As Integer = 0 To Dgv_Refund.Rows.Count - 1
                With Dgv_Refund.Rows(i)
                    .Cells(15).Value = "1"
                    .Cells(24).Value = .Cells(22).Value
                    .Cells(25).Value = .Cells(23).Value
                    .Cells(30).Value = "0¢0¢0¢0"  ' to update SaveSuQty
                End With
            Next
            rtnType = "အရောင်းဘောက်ချာ တစ်စောင်လုံးဖျက်ခြင်း"
            Edit_Purchaseing(True, .txtRmk.Text)
        End With
    End Sub
    Public Function GetDeliPick(ByVal v1 As String) As Boolean

        Try
            Dim r2 As Double = 0
            'Dim da As SqlDataAdapter
            'Dim ds As New DataSet
            'Dim Oqty As String = "(Qty - ISNULL((Select Sum(ISNULL(RQty,0)) as OQty From TblSale As J " & v1 & " and j.Barcode = S.Barcode and isReturn = '1' Group By J.Barcode),0)) As OrgQt2"
            'Dim SupName As String = "ISNULL((Select Top(1) D1.CName from TblCProfile As D1 where D1.AID = S.CID and rKey = '" & RegKey & "'),'') As CName," & Oqty & ",CID,"
            'Dim Sq_ As String = "Select " & SupName & "ROW_NUMBER() OVER(ORDER BY S.Barcode ASC) AS Row,AID,Barcode,StockName,isReturn," &
            '    "VNo,(Qty * (Price - ISNULL(Discount,0))) as Total,(Price - ISNULL(Discount,0)) As SRate,DliAID,DMenAID,DliCashType,dliRmk,isPick," &
            '    "IDate  from TblSale As S " & v1 & " and isReturn <> 1"
            'da = New SqlDataAdapter(Sq_, conn)
            'da.Fill(ds, "E")
            'Dim dt As DataTable
            'dt = Api_DtTable("http://" & ApiUrl & "/api/Sale/GetDeliPick/" & DbName & "/" & v1 & "/" & RegKey)

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("VrNo") = v1

            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Sale/GetDeliPick_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Return False
            End If

            With DGVDeliPick
                '.EditMode = DataGridViewEditMode.EditProgrammatically
                .Rows.Clear()
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    RePrint = 3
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
                    'DliAID,DMenAID,DliCashType,dliRmk,isPick 

                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    lblAmount.Text = Tp(r2)
                    lblName.Text = DGVDeliPick.Rows(0).Cells(7).Value.ToString
                    lblVrNo.Text = DGVDeliPick.Rows(0).Cells(8).Value.ToString
                    'DliAID,DMenAID,DliCashType,dliRmk,isPick
                    cboDeliCashType.SelectedIndex = 1
                    If DGVDeliPick.Rows(0).Cells(10).Value.ToString = "" Then cboDeliCashType.SelectedIndex = 0
                    cboDeliCashType.Enabled = False
                    txtDeliRemark.Text = DGVDeliPick.Rows(0).Cells(11).Value.ToString
                    If DGVDeliPick.Rows(0).Cells(9).Value.ToString <> "" Then
                        'TblDProfile (DName
                        Dim dName As String = GetID_to_String_off("Select DName From TblDProfile Where AID = '" & DGVDeliPick.Rows(0).Cells(9).Value & "' LIMIT 1")

                        Dim bTable As DataTable = Get_DeliManOff(dName)
                        Dim R As DataRow = bTable.NewRow
                        R("MName") = ""
                        bTable.Rows.InsertAt(R, 0)
                        cboDeliMen.DataSource = bTable
                        cboDeliMen.DisplayMember = "MName"
                        'cboDeli.SelectedItem = dName
                        For k As Integer = 0 To cboDeli.Items.Count - 1
                            Dim item As DataRowView = CType(cboDeli.Items(k), DataRowView)
                            'MessageBox.Show(item("ColumnName").ToString()) ' Replace "ColumnName"
                            If dName = item("DName").ToString() Then
                                cboDeli.SelectedIndex = k
                                Exit For
                            End If
                        Next
                        txtDeliRemark.Enabled = True

                        Rpt_Print_Label = v1
                        Rpt_Print_Dgv = DGVDeliPick

                        'cboDeliCashType.Enabled = True
                        If DGVDeliPick.Rows(0).Cells(13).Value.ToString <> "" Then
                            'TblDProfile (DName
                            Dim mName As String = GetID_to_String_off("Select MName From TblDMenProfile Where AID = '" & DGVDeliPick.Rows(0).Cells(13).Value & "'  LIMIT 1")
                            'cboDeliMen.SelectedItem = mName
                            If mName <> "" Then
                                For k As Integer = 0 To cboDeliMen.Items.Count - 1
                                    Dim item As DataRowView = CType(cboDeliMen.Items(k), DataRowView)
                                    If mName = item("MName").ToString() Then
                                        cboDeliMen.SelectedIndex = k
                                        Exit For
                                    End If
                                Next
                            Else
                                cboDeliMen.SelectedIndex = 0
                            End If
                        End If
                    Else
                        txtDeliRemark.Enabled = False
                        'cboDeliCashType.Enabled = False
                    End If
                    Return True
                Else
                    Return False
                End If
            End With

        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Return False
        End Try
    End Function
    Private Sub DoDeliPick()
        Try
            Dim DAID As Integer = GetString_to_ID_off("Select AID From TblDProfile Where DName = '" & cboDeli.Text & "' LIMIT 1")
            Dim DmAID As Integer = GetString_to_ID_off("Select AID From TblDMenProfile Where MName = '" & cboDeliMen.Text & "' LIMIT 1")
            If DAID = 0 And DmAID = 0 Then
                MsgBox("Invalid Delivery!")
                Exit Sub
            End If
            txtDeliRemark.Text = UnUsedRemove(txtDeliRemark.Text)
            Dim VNo As String = DGVDeliPick.Rows(0).Cells(8).Value.ToString
            Dim CID As String = DGVDeliPick.Rows(0).Cells(3).Value.ToString
            Dim b_Date As String = DGVDeliPick.Rows(0).Cells(15).Value
            Dim ExSq As String = ""
            Dim DliCashType As String = cboDeliCashType.Text
            Dim orderList As New List(Of Dictionary(Of String, String))()
            Dim jsonObjectnew As New JObject()

            For Each row As DataGridViewRow In DGVDeliPick.Rows
                If Not row.IsNewRow Then
                    Dim map As New Dictionary(Of String, String)()
                    map("AID") = row.Cells(4).Value.ToString()
                    orderList.Add(map)
                End If
            Next

            jsonObjectnew("DAID") = DAID.ToString
            jsonObjectnew("DmAID") = DmAID.ToString
            jsonObjectnew("txtDeliRemark") = txtDeliRemark.Text
            jsonObjectnew("DliCashType") = DliCashType

            jsonObjectnew("VNo") = VNo
            jsonObjectnew("CID") = CID.ToString
            jsonObjectnew("b_Date") = b_Date
            jsonObjectnew("cboDeliText") = cboDeli.Text
            jsonObjectnew("rkey") = RegKey
            jsonObjectnew("RegAcNo") = RegAcNo


            jsonObjectnew("address") = JArray.FromObject(orderList)
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/DoDeliPick", jsonToSendnew)
            Dim std As Boolean = responseDictnew("std")
            If std = True Then
                Try
                    DgvVr.Rows.Remove(DgvVr.CurrentRow)
                Catch ex As Exception
                    DgvVr.Rows.Clear()
                End Try
                DGVDeliPick.DataSource = Nothing
                MsgBox("Complete!")
                btnOk.Visible = False
                Button3.Visible = False
            Else
                MsgBox("Error!")

            End If
            '    Dim ExSq As String = ""
            '    Dim DliCashType As String = cboDeliCashType.Text
            '    For i As Integer = 0 To DGVDeliPick.Rows.Count - 1
            '        With DGVDeliPick.Rows(i)
            '            Dim AID As Integer = ChangeNumber(.Cells(4).Value.ToString)
            '            'pDate smalldatetime,pTime
            '            ExSq = ExSq & "Update TblSale Set   DliAID = '" & DAID & "',DMenAID = '" & DmAID & "',dliRmk = N'" & txtDeliRemark.Text & "',isPick = '1',pDate = '" &
            '                Today.Date & "',pTime = '" & Now.TimeOfDay().ToString & "',DliCashType=N'" & DliCashType & "' Where AID = '" & AID & "' and rKey = '" & RegKey & "';"

            '        End With
            '    Next
            '    Dim VNo As String = DGVDeliPick.Rows(0).Cells(8).Value.ToString
            '    Dim CID As String = DGVDeliPick.Rows(0).Cells(3).Value.ToString
            '    Dim b_Date As String = DGVDeliPick.Rows(0).Cells(15).Value

            '    If ExSq <> "" Then
            '        ' DliAID, DMenAID, DliCashType
            '        ExSq = ExSq & "Update TblBalance set DliAID='" & DAID & "',DMenAID='" & DmAID & "',DliCashType=N'" & DliCashType &
            '            "' Where IDate = '" & b_Date & "' and VNo = N'" & VNo & "' and CAID = '" & CID & "' and rKey = '" & RegKey & "';"

            '        ExSq = ExSq & "Update TblRePrint set dliRmk=N'" & txtDeliRemark.Text &
            '            "' Where  VrNo = N'" & VNo & "' and rKey = '" & RegKey & "';"

            '        'TblRePrint(Description, Qty, Price, Amount, VrNo

            '        ExSq = ExSq & "INSERT INTO TblLog(Action,Usr,rKey,Remark) values (N'Pick Deli',N'" &
            'RegAcNo & "','" & RegKey & "',N'ဘောက်ချာနံပါတ်၊ " & VNo & ", မှတ်ချက်၊ " & txtDeliRemark.Text & ", Deli: " & cboDeli.Text & "');"
            '        If CreateTBL(ExSq) Then
            '            Try
            '                DgvVr.Rows.Remove(DgvVr.CurrentRow)
            '            Catch ex As Exception
            '                DgvVr.Rows.Clear()
            '            End Try
            '            DGVDeliPick.DataSource = Nothing
            '            MsgBox("Complete!")
            '            btnOk.Visible = False
            '            Button3.Visible = False
            '        Else
            '            MsgBox("Error!")
            '        End If
            '    End If
        Catch ex As Exception
            MsgBox("error: " & ex.Message)
        End Try
    End Sub
    Private Sub DeliPick()
        MenuStrip1.Hide()
        If P_s_pikDeli = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If

        Try
            'Dim RtnQty As Double = GetString_to_Double("Select Sum(ISNULL(RQty,0)) as OQty From TblSale Where VNo = N'" &
            '                                           DgvVr.CurrentRow.Cells(2).Value.ToString & "'  and isReturn = '1' Group By VNo")
            Dim Vno As String = DgvVr.CurrentRow.Cells(2).Value.ToString()
            Dim RtnQty As Double = 0 'GetDataFromApi("http://" & ApiUrl & "/api/Sale/SRtn_RtnQty/" & DbName & "/" & Vno & "/" & RegKey)

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("VrNo") = Vno
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_DT("Sale/SRtn_RtnQty_2", jsonToSend)
            If api.Success Then
                RtnQty = ChangeNumber(api.val_1)
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            If RtnQty > 0 Then
                MsgBox("ငွေပြန်အမ်းပြီးထားသော ဘောက်ချာ ဖြစ်ပါသည်။ Deli pick သုံးမရပါ။")
                Exit Sub
            End If
            Dgv_All.Visible = False
            Dgv_Refund.Visible = False
            DGVDeliPick.Visible = True
            PnlDeli.Visible = True
            'Dim Sq As String = " Where rKey = '" & RegKey & "'"
            'GetDeliPick(Sq & " and VNo = N'" & DgvVr.CurrentRow.Cells(2).Value.ToString & "'")
            GetDeliPick(Vno)
            Button3.Visible = False
            Button2.Text = "Pick Deli"
            Button2.Visible = True
            btnOk.Visible = True
        Catch ex As Exception
            MsgBox(ex)
        End Try
    End Sub

    'Dim ExSq As String = ""

    'Dim da As SqlDataAdapter
    'Dim ds As New DataSet
    'Dim Sq_ As String = "Select IDate,VNo,CID,IDate,AID  from TblSale As S " & v1 & " and DliAID = '" & DAID & "' and isReturn <> 1"
    'da = New SqlDataAdapter(Sq_, conn)
    'da.Fill(ds, "E")
    'If ds.Tables("E").Rows().Count > 0 Then
    '    For j = 0 To ds.Tables("E").Rows.Count - 1

    '        Dim AID As Integer = ds.Tables("E").Rows(j).Item("AID").ToString 'isCrdSale
    '        ExSq = ExSq & "Update TblSale Set   DliAID = '0',DMenAID = '0',dliRmk = N'',isPick = '0',pDate = '" &
    '                    Today.Date & "',pTime = '',DliCashType=N'',isCrdSale ='1' Where AID = '" & AID & "' and rKey = '" & RegKey & "';"
    '    Next
    'End If
    'Dim VNo As String = ds.Tables("E").Rows(0).Item("VNo").ToString
    'Dim CID As String = ds.Tables("E").Rows(0).Item("CID").ToString
    'Dim b_Date As String = ds.Tables("E").Rows(0).Item("IDate").ToString

    'If ExSq <> "" Then
    '    'IDate, VNo, InAmt, OutAmt, InAmtC, OutAmtC, DisAmt, DisAmtC, SAID, CAID, Abt, Remark, CuryRate, rKey, Store, Type, sTime, bankName, CashAccount, DliAID, DMenAID, DliCashType, CrdSaleAmt,
    '    '     CrdPurchaseAmt, isCrdSale, isCrdPurchase, dueDay, InAmt_b, OutAmt_b
    '    ExSq = ExSq & "Update TblBalance set DliAID='0',DMenAID='0',DliCashType=N'' Where IDate = '" & b_Date &
    '                "' and VNo = N'" & VNo & "' and CAID = '" & CID & "' and rKey = '" & RegKey & "';"

    '    ExSq = ExSq & "INSERT INTO TblLog(Action,Usr,rKey,Remark) values (N'Remove Deli',N'" &
    '    RegAcNo & "','" & RegKey & "',N'ဘောက်ချာနံပါတ်၊ " & VNo & ", Customer ID ၊ " & CID & ", Deli ID: " & DAID & "');"

    '    If CreateTBL(ExSq) Then
    '        Try
    '            DgvVr.Rows.Remove(DgvVr.CurrentRow)
    '        Catch ex As Exception
    '            DgvVr.Rows.Clear()
    '        End Try
    '        'DGVDeliPick.DataSource = Nothing
    '        MsgBox("Complete!")
    '        btnOk.Visible = False
    '        Button3.Visible = False
    '    Else
    '        MsgBox("Error!")
    '    End If
    'End If
    '##############
    Private Sub GetRemoveDeli(ByVal v1 As String, ByVal DAID As String)
        Try
            Dim jsonObjectnew As New JObject()
            jsonObjectnew("DAID") = DAID
            jsonObjectnew("VNo") = v1
            '  jsonObjectnew("CID") = CID
            '   jsonObjectnew("b_Date") = b_Date
            jsonObjectnew("rkey") = RegKey
            jsonObjectnew("RegAcNo") = RegAcNo
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/GetRemoveDeli", jsonToSendnew)
            Dim std As Boolean = responseDictnew("std")
            If std = True Then
                Try
                    DgvVr.Rows.Remove(DgvVr.CurrentRow)
                Catch ex As Exception
                    DgvVr.Rows.Clear()
                End Try
                'DGVDeliPick.DataSource = Nothing
                MsgBox("Complete!")
                btnOk.Visible = False
                Button3.Visible = False
            Else
                MsgBox("Error!")

            End If
        Catch ex As Exception
            MsgBox("error: " & ex.Message)
        End Try
    End Sub
    Private Sub RemoveDeli()
        MenuStrip1.Hide()
        If P_s_RemDeli = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        Try
            'Dim RtnQty As Double = GetString_to_Double("Select Sum(ISNULL(RQty,0)) as OQty From TblSale Where VNo = N'" &
            '                                           DgvVr.CurrentRow.Cells(2).Value.ToString & "'  and isReturn = '1' Group By VNo")
            'ISNULL((Select Sum(ISNULL(RQty,0)) as OQty From TblSale As J " & v1 & " and j.StockName = S.StockName and refund = '1' Group By J.StockName),0))
            Dim Vno As String = DgvVr.CurrentRow.Cells(2).Value.ToString

            Dim RtnQty As Double = 0 'GetDataFromApi("http://" & ApiUrl & "/api/Sale/SRtn_RtnQty/" & DbName & "/" & Vno & "/" & RegKey)
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("VrNo") = Vno
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_DT("Sale/SRtn_RtnQty_2", jsonToSend)
            If api.Success Then
                RtnQty = ChangeNumber(api.val_1)
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            If RtnQty > 0 Then
                MsgBox("ငွေပြန်အမ်းပြီးထားသော ဘောက်ချာ ဖြစ်ပါသည်။ Remove Deli သုံးမရပါ။")
                Exit Sub
            End If
            Dgv_All.Visible = False
            Dgv_Refund.Visible = False
            DGVDeliPick.Visible = False
            PnlDeli.Visible = False
            Dim DelID As Integer = ChangeNumber(DgvVr.CurrentRow.Cells(10).Value.ToString)
            If DelID = 0 Then
                MsgBox("Deli အပ်ထားခြင်းမရှိပါ။")
                Exit Sub
            End If
            'Dim Sq As String = " Where rKey = '" & RegKey & "'"
            'GetRemoveDeli(Sq & " and VNo = N'" & DgvVr.CurrentRow.Cells(2).Value.ToString & "'", CStr(DelID))

            GetRemoveDeli(DgvVr.CurrentRow.Cells(2).Value.ToString, CStr(DelID))
            Button3.Visible = False
            Button2.Text = "Save"
            Button2.Visible = False
            btnOk.Visible = False
            'Else
            '    MsgBox("ငွေပြန်အမ်းပြီးသား ဘောက်ချာ ဖြစ်ပါသည်။ Deli Setting သုံးမရပါ။")
            'End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub cboDeli_DropDownClosed(sender As Object, e As EventArgs) Handles cboDeli.DropDownClosed
        If cboDeli.Text <> "" Then
            Dim bTable As DataTable = Get_DeliManOff(cboDeli.Text)
            Dim R As DataRow = bTable.NewRow
            R("MName") = ""
            bTable.Rows.InsertAt(R, 0)
            cboDeliMen.DataSource = bTable
            cboDeliMen.DisplayMember = "MName"
        Else
            cboDeliCashType.SelectedIndex = 0
            cboDeliMen.DataSource = Nothing
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs)

    End Sub
End Class

