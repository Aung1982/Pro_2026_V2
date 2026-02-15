Imports System.Data.SQLite
Imports System.Threading
Imports Newtonsoft.Json.Linq
Imports Spire.Xls.Core

Public Class UC_SVr
    Public Shared U As UC_SVr
    Public Shared Dgv_Refund As DataGridView
    'Public Shared btnOk As Button
    'Dim RePrint As Integer
    Dim V_lbl() As String
    Dim Lbl_Dta() As String
    Dim Lbl_P() As String

    Dim ChPrice_CAmt As Double
    Dim ChPrice_BAmt As Double
    Dim ChPrice_AID As Integer
    Dim ChPrice_VNo_StName As String
    Dim rtnType As String
    'Public Shared AddCtrlStd As Boolean
    Public Sub New()
        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
            'Throw New Exception("UCRegisterItem must be created on STA thread")
            Exit Sub
        End If
        InitializeComponent()
        U = Me
    End Sub

    Public Sub ReportSellByDate(ByVal v1 As String)
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("VrNo") = v1
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Sale/ReportSellByDate_2", jsonToSend)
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
                lblVrNo.Text = dt.Rows(0).Item("VrNo").ToString

                Global_Print(Lbl_P, Lbl_Dta, V_lbl, True, x_PrinterName, x_CrPrintVrSize, V_lbl(0), True)
                Prt_Vr_DGV_2.Rows.Clear()

                lblName.Text = ""
                lblVrNo.Text = ""
                lblAmount.Text = "0"

            Else
                MsgBox("အရောင်း ဘောက်ချာမရှိပါ ( " & v1 & " )  reprint ထုတ်လို့မရပါ။")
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
        Dgv_Refund.DataSource = Nothing
        DgvRefundedItem.Rows.Clear()
        With FrmIsRePrintYesNo
            .ShowDialog()
            If .isYes Then
                ReportSellByDate(DgvVr.CurrentRow.Cells(2).Value.ToString)
            End If
        End With

    End Sub
    Private Sub SRtn()
        Dim Vno As String = (DgvVr.CurrentRow.Cells(2).Value.ToString)
        GetRefund(Vno)
        'MenuStrip1.Hide()
        'If P_s_Refund = 0 Then
        '    MsgBox("Not Allowed!")
        '    Exit Sub
        'End If
        'Try
        '    DgvRefundedItem.Rows.Clear()
        '    Dim SaleQty As Double = ChangeNumber(DgvVr.CurrentRow.Cells(4).Value.ToString)
        '    Dim Vno As String = (DgvVr.CurrentRow.Cells(2).Value.ToString)
        '    Dim RtnQty As Double = ChangeNumber(DgvVr.CurrentRow.Cells(11).Value.ToString)
        '    If SaleQty > RtnQty Then
        '        GetRefund(Vno)
        '    Else
        '        MsgBox("ငွေပြန်အမ်းပြီးသား ဘောက်ချာ ဖြစ်ပါသည်။ ထပ်မံ၍ ငွေပြန်အမ်းမရပါ။")
        '    End If

        'Catch ex As Exception

        'End Try
    End Sub
    Private Sub ChangeCashBank()
        MenuStrip1.Hide()
        If P_s_EdCB = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        Try
            Dgv_Refund.DataSource = Nothing
            DgvRefundedItem.Rows.Clear()
            Dim gDate As String = DgvVr.CurrentRow.Cells(1).Value.ToString
            Dim dateFormat As String = "yyyy-MM-dd" '"dd/MM/yyyy"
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
                Dim rtn As String = BankCashChange(DgvVr.CurrentRow.Cells(2).Value.ToString, toCh)
                MsgBox(rtn)
            End If

        Catch ex As Exception
            MsgBox("error! " & ex.Message)
        End Try
    End Sub
    Public Function BankCashChange(ByVal v1 As String, ByVal toChange As String) As String
        Try
            Dim BName As String = ""
            If toChange <> "CASH" Then
                With FrmRefundCashBank
                    .ShowDialog()
                    BName = .cboBankName.Text
                End With
            End If
            If BName = "" Then
                MsgBox("Bank Name is empty!")
                Exit Function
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
        Dgv_Refund.DataSource = Nothing
        DgvRefundedItem.Rows.Clear()
        Try
            Dim gDate As String = DgvVr.CurrentRow.Cells(1).Value.ToString
            Dim dateFormat As String = "yyyy-MM-dd" ' "dd/MM/yyyy"
            Dim convertedDate As DateTime = DateTime.ParseExact(gDate, dateFormat, System.Globalization.CultureInfo.InvariantCulture)

            If convertedDate <> Today.Date Then
                MsgBox("တနေ့တာအတွင်း ကျော်လွန်၍ ပြင်မရပါ။")
                Exit Sub
            End If

            Dim d2 As Integer = MessageBox.Show("အရောင်းဝန်ထမ်း အမည်ပြင်မည်?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim rtn As String = CashierChange(DgvVr.CurrentRow.Cells(2).Value.ToString)
                MsgBox(rtn)
            End If

        Catch ex As Exception
            MsgBox("error! " & ex.Message)
        End Try
    End Sub
    '31,32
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
                    DgvVr.CurrentRow.Cells(7).Value = CName
                End If
                Return responseDictnew("message").ToString()

            End If

        Catch ex As Exception
            Return ("Error: " & ex.Message)
        End Try
    End Function
    Public Function SalePriceChange(ByVal v1 As String) As String
        Try

            Dim CAID_ As Integer = 0
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("Vno") = v1
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Sale/SalePriceChange_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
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
    Private Sub DgvMoney()
        If x_VrInPoint = True Then
            DgvVr.Columns(5).DefaultCellStyle.Format = "N2"

            Dgv_Refund.Columns(3).DefaultCellStyle.Format = "N2"
            Dgv_Refund.Columns(4).DefaultCellStyle.Format = "N2"

            DgvRefundedItem.Columns(3).DefaultCellStyle.Format = "N2"
            DgvRefundedItem.Columns(4).DefaultCellStyle.Format = "N2"
        Else
            DgvVr.Columns(5).DefaultCellStyle.Format = "N0"

            Dgv_Refund.Columns(3).DefaultCellStyle.Format = "N0"
            Dgv_Refund.Columns(4).DefaultCellStyle.Format = "N0"

            DgvRefundedItem.Columns(3).DefaultCellStyle.Format = "N2"
            DgvRefundedItem.Columns(4).DefaultCellStyle.Format = "N2"
        End If
    End Sub
    'Public Sub CtrlAdd()
    '    AddCtrlStd = True
    '    AddHandler Dgv_Refund.MouseClick, AddressOf Dgv_MouseClick
    'End Sub
    'Private Sub UC_P2_Leave(sender As Object, e As EventArgs) Handles Me.Leave
    '    If AddCtrlStd = True Then
    '        CtrlRemove()
    '    End If
    'End Sub
    'Public Sub CtrlRemove()
    '    AddCtrlStd = False
    '    RemoveHandler Dgv_Refund.MouseClick, AddressOf Dgv_MouseClick
    'End Sub
    'Private Sub UC_P2_Enter(sender As Object, e As EventArgs) Handles Me.Enter
    '    If AddCtrlStd = False Then
    '        CtrlAdd()
    '    End If
    'End Sub
    'Private Sub UC_P2_VisibleChanged(sender As Object, e As EventArgs) Handles Me.VisibleChanged
    '    If Me.Visible = False AndAlso AddCtrlStd = True Then
    '        CtrlRemove()
    '    End If
    'End Sub
    Public Sub LoadIni()
        'CtrlAdd()
        rtnType = ""
        DgV_N(DgvVr)
        DgV_(DgvRefund)
        DgV_(DgvRefundedItem)
        Dgv_Refund.DataSource = Nothing
        DgvRefundedItem.Rows.Clear()
        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("ဘောက်ချာပြန်ထုတ်ရန်", Nothing, New EventHandler(AddressOf ReprintVr))
        MenuStrip1.Items.Add("ငွေပြန်အမ်းရန်", Nothing, New EventHandler(AddressOf SavedVr)) 'SRtn))
        'MenuStrip1.Items.Add("ငွေပြန်အမ်းရန် (ဘောင်ချာတစ်စောင်လုံး)", Nothing, New EventHandler(AddressOf DeleteWholeVr))
        MenuStrip1.Items.Add("CASH / BANK ပြင်ရန်", Nothing, New EventHandler(AddressOf ChangeCashBank))
        MenuStrip1.Items.Add("အရောင်းဝန်ထမ်းပြင်ရန်", Nothing, New EventHandler(AddressOf ChangeCashier))
        If is_Delivery Then
            MenuStrip1.Items.Add("Pick Deli", Nothing, New EventHandler(AddressOf DeliPick)) 'Control နှင့်ချိတ်ရန်
            MenuStrip1.Items.Add("Remove Deli", Nothing, New EventHandler(AddressOf RemoveDeli))
        End If
        MenuStrip1.Items.Add("Close", Nothing, New EventHandler(AddressOf closeMSt))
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


        If is_ImeiUsed = True Then '17
            Dgv_Refund.Columns(17).Visible = True
        Else
            Dgv_Refund.Columns(17).Visible = False
        End If

        Dim bTable As DataTable = Get_DeliOff()
        Dim Rd As DataRow = bTable.NewRow
        Rd("DName") = ""
        bTable.Rows.InsertAt(Rd, 0)
        FrmPickDeli.cboDeli.DataSource = bTable
        FrmPickDeli.cboDeli.DisplayMember = "DName"

        DgvMoney()
        cboSearchType.SelectedIndex = 2

        btnSave.Visible = False
        lblRtnAmt.Visible = False
        lblRtn.Visible = False
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        DeleteWholeVr()
    End Sub
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            With FrmSetRntRmk
                .ShowDialog()
                Edit_Purchaseing(False, .txtRmk.Text)
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        Dgv_Refund.Columns(31).Visible = False
        Dgv_Refund.Columns(32).Visible = False
        btnSave.Visible = False
        lblRtnAmt.Visible = False
        lblRtn.Visible = False
    End Sub
    Private Sub SavedVr()
        MenuStrip1.Hide()
        If P_s_Refund = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        Try
            DgvRefundedItem.Rows.Clear()
            Dim SaleQty As Double = ChangeNumber(DgvVr.CurrentRow.Cells(4).Value.ToString)
            Dim Vno As String = (DgvVr.CurrentRow.Cells(2).Value.ToString)
            Dim RtnQty As Double = ChangeNumber(DgvVr.CurrentRow.Cells(11).Value.ToString)
            If SaleQty > RtnQty Then
                Dgv_Refund.Columns(31).Visible = True
                Dgv_Refund.Columns(32).Visible = True

                btnSave.Visible = True
                lblRtnAmt.Visible = True
                lblRtn.Visible = True
            Else
                MsgBox("ငွေပြန်အမ်းပြီးသား ဘောက်ချာ ဖြစ်ပါသည်။ ထပ်မံ၍ ငွေပြန်အမ်းမရပါ။")
            End If

        Catch ex As Exception

        End Try

    End Sub
    Private Sub DeleteWholeVr() 'Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Try
            MenuStrip1.Hide()
            With FrmSetRntRmk
                .ShowDialog()
                'RePrint = 2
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

        Catch ex As Exception

        End Try
    End Sub
    Private Sub closeMSt()
        Dgv_Refund.DataSource = Nothing
        DgvRefundedItem.Rows.Clear()
        MenuStrip1.Hide()
    End Sub
    Private Sub DgV_N(ByVal dgv As DataGridView)
        With dgv
            .RowTemplate.Height = 38
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft11
            .ColumnHeadersDefaultCellStyle.Font = Ft11
            '.GridColor = Color.FromArgb(190, 190, 190)
            '.CellBorderStyle = DataGridViewCellBorderStyle.Single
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
    Private Sub DgV_(ByVal dgv As DataGridView)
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
    Private Sub EditQty()
        Try
            If isInRefund() Then
                MsgBox("အရောင်းပြန်အမ်းပြီးဖြစ်ပါသည် ထပ်မံစာရင်းသွင်းမရပါ။")
                Exit Sub
            End If
            'Dim d2 As Integer = MessageBox.Show("အရောင်း အရေအတွက်လျော့မည်?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            'If d2 = 6 Then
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

                    .ShowDialog()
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
                    Dim sUnit As String = Dgv_Refund.CurrentRow.Cells(33).Value.ToString
                    Dim m_ As String = Cal_USaleUnit_Sqlite(avlRpQty - pQty, sUnit)
                    'Dim CalDta As String = Cal_USaleUnit(avlRpQty - pQty, Su_List(0), Su_List(1), Su_List(2), Su_List(3), Su_Qty(0), Su_Qty(1), Su_Qty(2), Su_Qty(3))

                    Add_Refund_Dgv(avlRQty - t_sQty, avlRpQty - pQty, u1 & "¢" & u2 & "¢" & u3 & "¢" & u4, m_)
                End With
            Else
                MsgBox("အရောင်းပြန်အမ်းပြီးဖြစ်ပါတယ်။ အရေအတွက် ပြင်မရပါ!")
            End If
            'End If
        Catch ex As Exception

        End Try
    End Sub
    Private Function isInRefund() As Boolean
        Try
            Dim aid_ As String = Dgv_Refund.CurrentRow.Cells(10).Value.ToString
            For i As Integer = 0 To DgvRefundedItem.Rows.Count - 1
                If DgvRefundedItem.Rows(i).Cells(10).Value.ToString = aid_ Then
                    Return True
                    Exit Function
                End If
            Next
            Return False
        Catch ex As Exception
            Return False
        End Try
    End Function
    Private Sub Add_Refund_Dgv(ByVal C_24 As String, ByVal C_25 As String, ByVal C_30 As String, ByVal dQty As String)
        DgvRefundedItem.Rows.Add()
        Dim i As Integer = DgvRefundedItem.Rows.Count - 1
        DgvRefundedItem.Rows(i).Cells(0).Value = i

        'Dgv_Refund.CurrentRow.Cells(24).Value = avlRQty - t_sQty
        'Dgv_Refund.CurrentRow.Cells(25).Value = avlRpQty - pQty
        'Dgv_Refund.CurrentRow.Cells(30).Value = u1 & "¢" & u2 & "¢" & u3 & "¢" & u4 ' to update SaveSuQty
        'Dgv_Refund.CurrentRow.Cells(15).Value = "1"
        For j As Integer = 1 To 14
            DgvRefundedItem.Rows(i).Cells(j).Value = Dgv_Refund.CurrentRow.Cells(j).Value
        Next
        DgvRefundedItem.Rows(i).Cells(2).Value = dQty
        DgvRefundedItem.Rows(i).Cells(15).Value = "1"
        For j As Integer = 16 To 23
            DgvRefundedItem.Rows(i).Cells(j).Value = Dgv_Refund.CurrentRow.Cells(j).Value
        Next
        DgvRefundedItem.Rows(i).Cells(24).Value = C_24
        DgvRefundedItem.Rows(i).Cells(25).Value = C_25
        DgvRefundedItem.Rows(i).Cells(30).Value = C_30
        For j As Integer = 26 To 29
            DgvRefundedItem.Rows(i).Cells(j).Value = Dgv_Refund.CurrentRow.Cells(j).Value
        Next
        Cal_RtnAmt()
    End Sub
    Private Sub Cal_RtnAmt()
        Try
            Dim Total As Double = 0
            For i As Integer = 0 To DgvRefundedItem.Rows.Count - 1
                Total += DgvRefundedItem.Rows(i).Cells(24).Value * DgvRefundedItem.Rows(i).Cells(3).Value
                DgvRefundedItem.Rows(i).Cells(44).Value = DgvRefundedItem.Rows(i).Cells(24).Value * DgvRefundedItem.Rows(i).Cells(3).Value
            Next
            lblRtnAmt.Text = Tp(Total)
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

        Try
            If isInRefund() Then
                MsgBox("အရောင်းပြန်အမ်းပြီးဖြစ်ပါသည် ထပ်မံစာရင်းသွင်းမရပါ။")
                Exit Sub
            End If
            Dim avlRQty As Double = ChangeNumber(Dgv_Refund.CurrentRow.Cells(22).Value.ToString)
            If avlRQty > 0 Then
                'Dim d2 As Integer = MessageBox.Show("အရောင်းစာရင်းဖျက်မည်?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                'If d2 = 6 Then
                With Dgv_Refund.CurrentRow
                        rtnType = "အရောင်းစာရင်းဖျက်ခြင်း"
                        .Cells(15).Value = "1"
                        .Cells(24).Value = .Cells(22).Value
                        .Cells(25).Value = .Cells(23).Value
                        .Cells(30).Value = "0¢0¢0¢0"  ' to update SaveSuQty

                        Dim Su_Qty_Str As String = Dgv_Refund.CurrentRow.Cells(26).Value.ToString 'SaveSuQty
                        Dim Su_List_Str As String = Dgv_Refund.CurrentRow.Cells(27).Value.ToString 'SaveSuName
                        Dim Su_Qty() As String = Su_Qty_Str.Split("¢")
                        Dim Su_List() As String = Su_List_Str.Split("¢")
                        'Dim CalDta As String = Cal_USaleUnit(.Cells(23).Value, Su_List(0), Su_List(1), Su_List(2), Su_List(3), Su_Qty(0), Su_Qty(1), Su_Qty(2), Su_Qty(3))
                        Dim sUnit As String = Dgv_Refund.CurrentRow.Cells(33).Value.ToString
                        Dim m_ As String = Cal_USaleUnit_Sqlite(.Cells(23).Value, sUnit)
                        Add_Refund_Dgv(.Cells(22).Value.ToString, .Cells(23).Value.ToString, "0¢0¢0¢0", m_)
                    End With
                'End If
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
    'Private Sub DGPurchase_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles DgvVr.MouseClick
    '    Try
    '        If DgvVr.Rows.Count > 0 Then
    '            Dim hitTestInfo As DataGridView.HitTestInfo
    '            Dim RIndex As Integer = DgvVr.Rows.GetRowCount(DataGridViewElementStates.Displayed)
    '            Dim IndexRow As Integer
    '            If RIndex > 0 Then
    '                For i As Integer = 0 To RIndex - 1
    '                    IndexRow = DgvVr.CurrentRow.Index
    '                Next
    '            End If
    '            If (e.Button = Windows.Forms.MouseButtons.Right) Then
    '                hitTestInfo = DgvVr.HitTest(e.X, e.Y)
    '                If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
    '                    MenuStrip1.Location = New Point(e.X, e.Y - 80)
    '                    MenuStrip1.Show()
    '                End If
    '            End If
    '        End If
    '        '     End If
    '    Catch ex As Exception

    '    End Try
    'End Sub
    Private Sub MenuStrip2_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip2.MouseLeave
        MenuStrip2.Hide()
    End Sub
    Private Sub MenuStrip2_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip2.Paint
        Form_Gradient(Me.MenuStrip2, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    'Private Sub Dgv_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) 'Handles DataGridView1.MouseClick
    '    Try
    '        If Dgv_Refund.Rows.Count > 0 Then
    '            Dim hitTestInfo As DataGridView.HitTestInfo
    '            Dim RIndex As Integer = Dgv_Refund.Rows.GetRowCount(DataGridViewElementStates.Displayed)
    '            Dim IndexRow As Integer
    '            If RIndex > 0 Then
    '                For i As Integer = 0 To RIndex - 1
    '                    IndexRow = Dgv_Refund.CurrentRow.Index
    '                Next
    '            End If
    '            If (e.Button = Windows.Forms.MouseButtons.Right) Then
    '                hitTestInfo = Dgv_Refund.HitTest(e.X, e.Y)
    '                If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
    '                    MenuStrip2.Location = New Point(MousePosition.X - 170, e.Y + 250)
    '                    MenuStrip2.Show()
    '                End If
    '            End If
    '        End If
    '        '     End If
    '    Catch ex As Exception
    '        'MsgBox("Invalid Edit!")
    '    End Try
    'End Sub
    Private Sub UCSReprint_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dgv_Refund = Me.DgvRefund
        cboStation.DataSource = Store_Table
        cboStation.DisplayMember = "Store"
        cboStation.Text = LoginStore
    End Sub

    Private Sub PictureBox4_Click(sender As Object, e As EventArgs) Handles PictureBox4.Click
        FindVrNo()
    End Sub

    Private Sub FindVrNo()
        Dim VrNo As String = txtVrNo.Text
        Dim Store As String = cboStation.Text
        If Store = "" Then
            MsgBox("ဆိုင် / ဆိုင်ခွဲ ရွေးချယ်ပါ။")
            Exit Sub
        End If
        Dim dts As String = txtSDate.Value.ToString("yyyy-MM-dd")
        Dim dte As String = txtEDate.Value.ToString("yyyy-MM-dd")
        Dim vrNoParam As String = If(String.IsNullOrWhiteSpace(VrNo), "NULL", VrNo)
        Dim customerParam As String = If(String.IsNullOrWhiteSpace(cboCustomer.Text), "NULL", cboCustomer.Text)
        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("Store") = Store
        jsonObject("VrNo") = vrNoParam
        jsonObject("cboCustomer") = customerParam
        jsonObject("dts") = dts
        jsonObject("dte") = dte
        jsonObject("SerType") = cboSearchType.Text
        Dim jsonToSend As String = jsonObject.ToString()
        Dim dt As DataTable
        Dim api As ApiResult = PostJsonToApi_DT("Sale/FindVrNo_2", jsonToSend)
        If api.Success Then
            dt = api.Table
        Else
            MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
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
        Dgv_Refund.DataSource = Nothing
        DgvRefundedItem.Rows.Clear()
        lblName.Text = ""
        lblVrNo.Text = ""
        lblAmount.Text = "0"
    End Sub

    Public Function GetRefund(ByVal v1 As String) As Boolean
        Try
            Dgv_Refund.Columns(31).Visible = False
            Dgv_Refund.Columns(32).Visible = False
            btnSave.Visible = False
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("VrNo") = v1
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Sale/GetRefund_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
                Return False
            End If
            With Dgv_Refund
                .EditMode = DataGridViewEditMode.EditProgrammatically
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 34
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
                    'ExpDate
                    If is_ExpiredUsed Then
                        .Columns(17).DataPropertyName = "ExpDate"
                    Else
                        .Columns(17).DataPropertyName = "IMEI"
                    End If
                    .Columns(18).DataPropertyName = "isConsign"
                    .Columns(19).DataPropertyName = "Discount"
                    .Columns(20).DataPropertyName = "Tax"
                    .Columns(21).DataPropertyName = "isFOC"
                    .Columns(22).DataPropertyName = "avlRQty" 'Return  လုပ်လို့ရတဲ့ qTy
                    .Columns(23).DataPropertyName = "avlRpQty" 'Return  လုပ်လို့ရတဲ့ qTy
                    .Columns(26).DataPropertyName = "SaveSuQty"
                    .Columns(27).DataPropertyName = "SaveSuName"
                    .Columns(28).DataPropertyName = "duPriceName"
                    .Columns(29).DataPropertyName = "SaveSuQtyFList"
                    .Columns(30).DataPropertyName = "UpdSaveSuQty"
                    .Columns(33).DataPropertyName = "sUName"
                    '
                    '31,32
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
                    .Columns(33).Visible = False


                End If
            End With

        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function
    Private Sub DataGridView1_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DgvRefund.CellFormatting
        If e.RowIndex < 0 Then Exit Sub
        If DgvRefund.Columns(e.ColumnIndex).Name = "Column1" Then
            e.Value = My.Resources.Resources.edit_in_dgv
            e.FormattingApplied = True

        ElseIf DgvRefund.Columns(e.ColumnIndex).Name = "Column4" Then
            e.Value = My.Resources.Resources.delete_in_dgv
            e.FormattingApplied = True
        End If
    End Sub
    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvRefund.CellClick

        If e.RowIndex < 0 Then Exit Sub

        If DgvRefund.Columns(e.ColumnIndex).Name = "Column1" Then
            EditQty()

        ElseIf DgvRefund.Columns(e.ColumnIndex).Name = "Column4" Then
            DelQty()
        End If

    End Sub

    Private Sub DgvRefundedItem_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DgvRefundedItem.CellFormatting
        If e.RowIndex < 0 Then Exit Sub
        If DgvRefundedItem.Columns(e.ColumnIndex).Name = "DataGridViewImageColumn2" Then
            e.Value = My.Resources.Resources.delete_in_dgv
            e.FormattingApplied = True
        End If
    End Sub
    Private Sub DgvRefundedItem_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvRefundedItem.CellClick
        If e.RowIndex < 0 Then Exit Sub
        If DgvRefundedItem.Columns(e.ColumnIndex).Name = "DataGridViewImageColumn2" Then
            ReDelQty()
        End If
    End Sub
    Private Sub ReDelQty()
        'MenuStrip2.Hide()
        Try
            Dim aid_ As String = DgvRefundedItem.CurrentRow.Cells(10).Value.ToString
            If aid_ <> "" Then
                'Dim d2 As Integer = MessageBox.Show("အရောင်းစာရင်းဖျက်မည်?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                'If d2 = 6 Then
                For i As Integer = 0 To Dgv_Refund.Rows.Count - 1
                        If aid_ = Dgv_Refund.CurrentRow.Cells(10).Value.ToString Then
                            Dgv_Refund.Rows(i).Cells(15).Value = "0"
                            Dgv_Refund.Rows(i).Cells(24).Value = ""
                            Dgv_Refund.Rows(i).Cells(25).Value = ""
                            Dgv_Refund.Rows(i).Cells(30).Value = ""
                            DgvRefundedItem.Rows.Remove(DgvRefundedItem.CurrentRow)
                            Cal_RtnAmt()
                        End If
                    Next
                'End If
            Else
                MsgBox("Try Again!")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Public Sub Edit_Purchaseing(ByVal DelStd As Boolean, ByVal rmk As String)
        Try
            Dim dt_Cgn As New DataTable()
            dt_Cgn.Columns.Add("Barcode", GetType(String))
            dt_Cgn.Columns.Add("Qty", GetType(Double))
            dt_Cgn.Columns.Add("Store", GetType(String))
            dt_Cgn.Columns.Add("rKey", GetType(String))
            If Intr_Condi = True Then
                Dim DefAmt As Double = 0
                Dim Store As String = ""
                Dim CashBank As String = ""
                Dim b_VNo As String = lblVrNo.Text
                With FrmRefundCashBank
                    .ShowDialog()
                    CashBank = .cboBankName.Text
                End With
                For i As Integer = 0 To Dgv_Refund.Rows.Count - 1
                    With Dgv_Refund.Rows(i)
                        If .Cells(15).Value = "1" Then
                            Dim isFoc As Integer = .Cells(21).Value
                            If isFoc = 0 Then
                                DefAmt += (.Cells(3).Value + .Cells(20).Value) * .Cells(24).Value '((Price - Discount) + Tax) * Qty // if isFOC is False than
                            End If
                        End If
                    End With
                Next
                Dim ReFundAmt As Double = DefAmt
                Dim isCreditSale As Double = Dgv_Refund.Rows(0).Cells(16).Value
                Dim CID_ As Integer = Dgv_Refund.Rows(0).Cells(11).Value
                If isCreditSale = 1 And CID_ <> 0 Then
                    Dim b_Date As String = Dgv_Refund.Rows(0).Cells(5).Value.ToString() ' dt.ToString("yyyy-MM-dd")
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
                        MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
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
                            'ReFundAmt = Blc_Upd - ReFundTaxAmt
                            isCreditSale = 1
                        Else
                            'ReFundTaxAmt = 0
                            ReFundAmt = 0
                            isCreditSale = 0
                        End If
                    Else
                        'ReFundTaxAmt = 0
                        ReFundAmt = 0
                        isCreditSale = 0
                    End If
                    'End If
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
                'jsonObjectnew("ReFundTaxAmt") = ReFundTaxAmt.ToString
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
                        DgvRefundedItem.Rows.Clear()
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
    Public Sub GetDeliPick(ByVal v1 As String) 'As Boolean
        Try
            Dim r2 As Double = 0
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("VrNo") = v1
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Sale/GetDeliPick_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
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
                    lblVrNo.Text = FrmPickDeli.DGVDeliPick.Rows(0).Cells(8).Value.ToString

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
                End If
            End With

        Catch ex As Exception
            MsgBox(ex.Message)

        End Try
    End Sub
    'Private Sub DoDeliPick()
    '    Try
    '        Dim DAID As Integer = GetString_to_ID_off("Select AID From TblDProfile Where DName = '" & cboDeli.Text & "' LIMIT 1")
    '        Dim DmAID As Integer = GetString_to_ID_off("Select AID From TblDMenProfile Where MName = '" & cboDeliMen.Text & "' LIMIT 1")
    '        If DAID = 0 And DmAID = 0 Then
    '            MsgBox("Invalid Delivery!")
    '            Exit Sub
    '        End If
    '        txtDeliRemark.Text = UnUsedRemove(txtDeliRemark.Text)
    '        Dim VNo As String = DGVDeliPick.Rows(0).Cells(8).Value.ToString
    '        Dim CID As String = DGVDeliPick.Rows(0).Cells(3).Value.ToString
    '        Dim b_Date As String = DGVDeliPick.Rows(0).Cells(15).Value
    '        Dim ExSq As String = ""
    '        Dim DliCashType As String = cboDeliCashType.Text
    '        Dim orderList As New List(Of Dictionary(Of String, String))()
    '        Dim jsonObjectnew As New JObject()

    '        For Each row As DataGridViewRow In DGVDeliPick.Rows
    '            If Not row.IsNewRow Then
    '                Dim map As New Dictionary(Of String, String)()
    '                map("AID") = row.Cells(4).Value.ToString()
    '                orderList.Add(map)
    '            End If
    '        Next

    '        jsonObjectnew("DAID") = DAID.ToString
    '        jsonObjectnew("DmAID") = DmAID.ToString
    '        jsonObjectnew("txtDeliRemark") = txtDeliRemark.Text
    '        jsonObjectnew("DliCashType") = DliCashType
    '        jsonObjectnew("VNo") = VNo
    '        jsonObjectnew("CID") = CID.ToString
    '        jsonObjectnew("b_Date") = b_Date
    '        jsonObjectnew("cboDeliText") = cboDeli.Text
    '        jsonObjectnew("rkey") = RegKey
    '        jsonObjectnew("RegAcNo") = RegAcNo

    '        jsonObjectnew("address") = JArray.FromObject(orderList)
    '        Dim jsonToSendnew As String = jsonObjectnew.ToString()
    '        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/DoDeliPick", jsonToSendnew)
    '        Dim std As Boolean = responseDictnew("std")
    '        If std = True Then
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
    '    Catch ex As Exception
    '        MsgBox(ex.Message)
    '    End Try
    'End Sub
    Private Sub DeliPick()
        MenuStrip1.Hide()
        If P_s_pikDeli = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        Try
            Dim Vno As String = DgvVr.CurrentRow.Cells(2).Value.ToString()
            Dim RtnQty As Double = 0 'GetDataFromApi("http://" & ApiUrl & "/api/Sale/SRtn_RtnQty/" & DbName & "/" & Vno & "/" & RegKey)
            Dgv_Refund.DataSource = Nothing
            DgvRefundedItem.Rows.Clear()
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("VrNo") = Vno
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_DT("Sale/SRtn_RtnQty_2", jsonToSend)
            If api.Success Then
                RtnQty = ChangeNumber(api.val_1)
            Else
                MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            If RtnQty > 0 Then
                MsgBox("ငွေပြန်အမ်းပြီးထားသော ဘောက်ချာ ဖြစ်ပါသည်။ Deli pick သုံးမရပါ။")
                Exit Sub
            End If


            GetDeliPick(Vno)
        Catch ex As Exception
            MsgBox(ex)
        End Try
    End Sub

    Private Sub GetRemoveDeli(ByVal v1 As String, ByVal DAID As String)
        Try
            Dim jsonObjectnew As New JObject()
            jsonObjectnew("DAID") = DAID
            jsonObjectnew("VNo") = v1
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
                MsgBox("Complete!")
            Else
                MsgBox("Error!")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub RemoveDeli()
        MenuStrip1.Hide()
        If P_s_RemDeli = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        Try
            Dgv_Refund.DataSource = Nothing
            DgvRefundedItem.Rows.Clear()
            Dim Vno As String = DgvVr.CurrentRow.Cells(2).Value.ToString
            Dim RtnQty As Double = 0
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("VrNo") = Vno
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_DT("Sale/SRtn_RtnQty_2", jsonToSend)
            If api.Success Then
                RtnQty = ChangeNumber(api.val_1)
            Else
                MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            If RtnQty > 0 Then
                MsgBox("ငွေပြန်အမ်းပြီးထားသော ဘောက်ချာ ဖြစ်ပါသည်။ Remove Deli သုံးမရပါ။")
                Exit Sub
            End If

            Dim DelID As Integer = ChangeNumber(DgvVr.CurrentRow.Cells(10).Value.ToString)
            If DelID = 0 Then
                MsgBox("Deli အပ်ထားခြင်းမရှိပါ။")
                Exit Sub
            End If
            GetRemoveDeli(DgvVr.CurrentRow.Cells(2).Value.ToString, CStr(DelID))
        Catch ex As Exception

        End Try
    End Sub
    Private Sub cboSearchType_TextChanged(sender As Object, e As EventArgs) Handles cboSearchType.TextChanged
        Select Case cboSearchType.Text
            Case "Voucher No."
                txtVrNo.Visible = True
                cboCustomer.Visible = False
                txtSDate.Visible = False
                txtEDate.Visible = False
            Case "အမည်"
                txtVrNo.Visible = False
                cboCustomer.Visible = True
                txtSDate.Visible = False
                txtEDate.Visible = False
            Case "Date"
                txtVrNo.Visible = False
                cboCustomer.Visible = False
                txtSDate.Visible = True
                txtEDate.Visible = True
        End Select
    End Sub

    Private Sub DgvVr_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvVr.CellDoubleClick
        Try
            Dgv_Refund.Columns(31).Visible = False
            Dgv_Refund.Columns(32).Visible = False
            btnSave.Visible = False
            lblRtnAmt.Visible = False
            lblRtn.Visible = False
            SRtn()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        MenuStrip1.Left = (Me.ClientSize.Width - MenuStrip1.Width) \ 2
        MenuStrip1.Top = (Me.ClientSize.Height - MenuStrip1.Height) \ 2
        MenuStrip1.Show()
    End Sub


End Class


