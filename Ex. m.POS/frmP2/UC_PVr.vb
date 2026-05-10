Imports System.Data.SqlClient
Imports System.Reflection.Emit
Imports System.Threading
Imports Newtonsoft.Json.Linq
Public Class UC_PVr
    Public U As UC_PVr
    Public Shared Dgv_All As DataGridView
    Public Shared Dgv_Refund As DataGridView
    Public Shared btnOk As PictureBox
    'Dim RePrint As Integer
    Dim V_lbl() As String
    Dim Lbl_Dta() As String
    Dim Lbl_P() As String
    'Public Shared AddCtrlStd As Boolean
    Public rtnType As String
    Private isRefund As Boolean
    Public Shared dt_Refund As DataTable = New DataTable()
    Dim SelectedVouNo As String


    Public Sub New()
        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
            'Throw New Exception("UCRegisterItem must be created on STA thread")
            Exit Sub
        End If
        InitializeComponent()
        U = Me
    End Sub
    Private Sub SRtn()
        'GetRefund(DgvVr.CurrentRow.Cells(2).Value.ToString)
        MenuStrip1.Hide()
        If P_p_Return = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If

        Try
            Dim SaleQty As Double = ChangeNumber(DgvVr.CurrentRow.Cells(4).Value.ToString)
            Dim RQty As Double = ChangeNumber(DgvVr.CurrentRow.Cells(10).Value.ToString)
            Dim Vno As String = (DgvVr.CurrentRow.Cells(2).Value)
            If SaleQty > RQty Then
                isRefund = True
                Button2.Visible = True
                btnDeleteVou.Visible = True
                Dgv_Refund.Columns(6).Visible = True
                Dgv_Refund.Columns(7).Visible = True
                Dgv_Refund.Columns(8).Visible = is_ImeiUsed
            Else
                isRefund = False
                MsgBox("ငွေပြန်အမ်းပြီးသား ဘောင်ချာ ဖြစ်ပါသည်။ ထပ်မံ၍ ငွေပြန်အမ်းမရပါ။")
            End If

        Catch ex As Exception

        End Try
    End Sub
    Private Sub ChangeCashBank()
        MenuStrip1.Hide()
        If P_p_EdCB = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        Try
            '         Dgv_Refund.Rows(j).Cells(4).Value = .Item("CSign").ToString
            Dim CStd As String = DgvVr.CurrentRow.Cells(7).Value.ToString
            If CStd <> "Ks" Then
                MsgBox("Currency ဖြင့်အဝယ်ထားသဖြင့် CASH/BANK ပြောင်းမရပါ။")
                Exit Sub
            End If
            Dim gDate As String = DgvVr.CurrentRow.Cells(1).Value.ToString
            Dim dateFormat As String = "yyyy-MM-dd" ' "dd/MM/yyyy"
            Dim convertedDate As DateTime = DateTime.ParseExact(gDate, dateFormat, System.Globalization.CultureInfo.InvariantCulture)

            If convertedDate <> Today.Date Then
                MsgBox("တနေ့တာအတွင်း ကျော်လွန်၍ ပြင်မရပါ။")
                Exit Sub
            End If
            Dim getStd As String = DgvVr.CurrentRow.Cells(8).Value.ToString

            Dim ChangeStd As String = "BANK ဖြင့် ပေးငွေသို့ ပြောင်းမည်?"
            Dim toCh As String = "BANK"
            If getStd <> "CASH" Then
                ChangeStd = "CASH ဖြင့် ပေးငွေသို့ ပြောင်းမည်?"
                toCh = "CASH"
            End If
            Dim d2 As Integer = MessageBox.Show(ChangeStd, "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                SelectedVouNo = ""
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
            Dim jsonObjectnew As New JObject()
            jsonObjectnew("Vno") = v1
            jsonObjectnew("toChange") = toChange
            jsonObjectnew("BName") = BName
            jsonObjectnew("RegAcNo") = RegAcNo
            jsonObjectnew("RegKey") = RegKey
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/BankCashChange", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    If toChange = "CASH" Then
                        DgvVr.CurrentRow.Cells(8).Value = "CASH"
                    Else
                        DgvVr.CurrentRow.Cells(8).Value = BName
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
        If P_p_EdStaff = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        Try
            Dim gDate As String = DgvVr.CurrentRow.Cells(1).Value.ToString
            Dim dateFormat As String = "yyyy-MM-dd" ' "dd/MM/yyyy"
            Dim convertedDate As DateTime = DateTime.ParseExact(gDate, dateFormat, System.Globalization.CultureInfo.InvariantCulture)
            If convertedDate <> Today.Date Then
                MsgBox("တနေ့တာအတွင်း ကျော်လွန်၍ ပြင်မရပါ။")
                Exit Sub
            End If
            Dim d2 As Integer = MessageBox.Show("ဝန်ထမ်း အမည်ပြင်မည်?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                SelectedVouNo = ""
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
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/ChangeCashier", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    DgvVr.CurrentRow.Cells(9).Value = CName
                End If
                Return responseDictnew("message").ToString()
            End If
        Catch ex As Exception
            Return ("Error: " & ex.Message)
        End Try
    End Function
    Public Sub LoadIni()
        CtrlAdd()
        isRefund = False
        rtnType = ""
        btnDeleteVou.Visible = False
        btnOk.Visible = False
        DgvRefund.DataSource = Nothing

        lblVrNo.Text = ""
        lblName.Text = ""
        lblAmount.Text = ""
        Label8.Text = ""
        Label5.Text = ""
        Label3.Text = ""
        Label6.Text = ""

        DgV_(DgvVr)
        DgV_(DgvRefund)
        DgV_(DgvRefundedItem)

        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Clear()
        'MenuStrip1.Items.Add("ဘောင်ချာပြန်ထုတ်ရန်", Nothing, New EventHandler(AddressOf Dele))
        MenuStrip1.Items.Add("အဝယ်ပြန်ပို့ရန်", Nothing, New EventHandler(AddressOf SRtn)) 'IMEI များ အဝယ် ပြန်ပို့ အတွက် ကျန်
        MenuStrip1.Items.Add("CASH / BANK ပြင်ရန်", Nothing, New EventHandler(AddressOf ChangeCashBank))
        'MenuStrip1.Items.Add("ဝန်ထမ်းအမည်ပြောင်းထည့်ရန်", Nothing, New EventHandler(AddressOf ChangeCashier))
        MenuStrip1.Hide()
        DgvVr.DataSource = Nothing

        cboCustomer.DataSource = Get_SuppliterDataTable()
        cboCustomer.DisplayMember = "SName"

        If x_VrInPoint = True Then
            DgvVr.Columns(6).DefaultCellStyle.Format = "N2"
            Dgv_Refund.Columns(4).DefaultCellStyle.Format = "N2"
            Dgv_Refund.Columns(5).DefaultCellStyle.Format = "N2"
        Else
            DgvVr.Columns(6).DefaultCellStyle.Format = "N0"
            Dgv_Refund.Columns(4).DefaultCellStyle.Format = "N0"
            Dgv_Refund.Columns(5).DefaultCellStyle.Format = "N0"
        End If

        'MenuStrip2.Font = Ft11
        'MenuStrip2.ForeColor = Color.White
        'MenuStrip2.Items.Clear()
        'MenuStrip2.Items.Add("အရေအတွက်ပြင်ရန်", Nothing, New EventHandler(AddressOf EditQty))
        'MenuStrip2.Items.Add("အဝယ်ဖျက်ရန်", Nothing, New EventHandler(AddressOf DelQty))
        'MenuStrip2.Items.Add("ဝယ်ဈေးပြင်ရန်", Nothing, New EventHandler(AddressOf ChangeSalePrice))
        'If is_ExpiredUsed = True Then MenuStrip2.Items.Add("Expired Date ပြင်ရန်", Nothing, New EventHandler(AddressOf EditExpDate))
        'MenuStrip2.Hide()

        cboSearchType.SelectedIndex = 2
        'StockName,Qty,UName,bPrice,CSign,VNo,Barcode,Store,SID,SName,isCreditPurchase
        'isCurrencyPurchase,Edit,OrgQty,OrgPrice,ExpDate,IDate,StockQty,IMEI,isConsig,del_IMEI,isFOC
        If dt_Refund.Columns.Count = 0 Then
            dt_Refund.Columns.AddRange(New DataColumn() {
      New DataColumn("AID", GetType(Integer)),
      New DataColumn("StockName", GetType(String)),
       New DataColumn("UName", GetType(String)),     ' New DataColumn("Qty", GetType(Double)),
      New DataColumn("bPrice", GetType(Double)),
         New DataColumn("CSign", GetType(String)),
         New DataColumn("VNo", GetType(String)),
          New DataColumn("Barcode", GetType(String)),
           New DataColumn("Store", GetType(String)),
            New DataColumn("SID", GetType(Integer)),
             New DataColumn("SName", GetType(String)),
              New DataColumn("isCreditPurchase", GetType(Integer)),
              New DataColumn("isCurrencyPurchase", GetType(Integer)),
              New DataColumn("Edit", GetType(Integer)),
                  New DataColumn("OrgQty", GetType(Double)),
                     New DataColumn("OrgPrice", GetType(Double)),
                         New DataColumn("ExpDate", GetType(String)),
                             New DataColumn("IDate", GetType(String)),
                                 New DataColumn("StockQty", GetType(Double)),
              New DataColumn("IMEI", GetType(String)),
              New DataColumn("isConsig", GetType(Integer)),
                New DataColumn("del_IMEI", GetType(String)),
                  New DataColumn("Org_IMEI", GetType(String)),
                    New DataColumn("isFOC", GetType(Integer)),
                        New DataColumn("MinusQty", GetType(Double))
       })
            '   //dt_Refund AID,StockName,dQty,UName,Price,oQty,mQty,CID,IDate,Barcode,Store,isFOC,IMEI,StockName_o,PPrice,isConsign,SaveSuName,SaveSuQtyFList
        End If
        dt_Refund.Rows.Clear()
    End Sub
    Private Sub DgvVr_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvVr.CellDoubleClick
        Try
            GetRefund(DgvVr.CurrentRow.Cells(2).Value.ToString)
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
    Public Sub CtrlAdd()
        'AddCtrlStd = True
        Dgv_Refund = Me.DgvRefund
        btnOk = Me.Button2
        If Dgv_Refund Is Nothing Then Exit Sub
        'RemoveHandler DgvRefund.MouseClick, AddressOf Dgv_MouseClick
        RemoveHandler btnOk.Click, AddressOf Button2_Click

        'AddHandler DgvRefund.MouseClick, AddressOf Dgv_MouseClick
        AddHandler btnOk.Click, AddressOf Button2_Click
    End Sub

    Private Sub EditExpDate()
        MenuStrip1.Hide()
        Try
            Dim d2 As Integer = MessageBox.Show("Expired Date ပြင်မည်?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim expDate As String = Dgv_Refund.CurrentRow.Cells(18).Value.ToString ' "ExpDate"
                Dim isD As Boolean = isDateExp(expDate)
                If isD = False Then
                    MsgBox("Invalid expire date!")
                    Exit Sub
                End If

                Dim pQty As Double = ChangeNumber(Dgv_Refund.CurrentRow.Cells(16).Value.ToString) 'Purchase Qty '"OrgQty"
                If pQty > 0 Then
                    With FrmPurchaseEditExpire
                        rtnType = "Expired Date ပြင်ခြင်း"
                        .txtStockQty.Text = Dgv_Refund.CurrentRow.Cells(20).Value '"StockQty"
                        .txtOrgExpDate.Text = Dgv_Refund.CurrentRow.Cells(18).Value.ToString ' "ExpDate"
                        .txtPrice.Text = Dgv_Refund.CurrentRow.Cells(4).Value ' "bPrice"
                        .AID.Text = Dgv_Refund.CurrentRow.Cells(12).Value ' "AID"
                        .txtSID.Text = Dgv_Refund.CurrentRow.Cells(8).Value ' "Barcode"
                        .txtStore.Text = Dgv_Refund.CurrentRow.Cells(9).Value '"Store"
                        .txtPQty.Text = pQty 'Dgv_Refund.CurrentRow.Cells(14).Value
                        .ShowDialog()
                    End With
                Else
                    MsgBox("stock လက်ကျန်မရှိသဖြင့်ပြင်မရပါ။")
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub EditQty()
        Try
            Dim AID As Integer = ChangeNumber(Dgv_Refund.CurrentRow.Cells(5).Value.ToString)
            If AID > 0 Then
                Dim rows As DataRow() = dt_Refund.Select(" AID = '" & AID & "'") '& "' and Station = '" & LoginStore 
                If rows.Count > 0 Then
                    With FrmPurchaseEdit
                        Dim OrgQty As Double = rows(0).Item("OrgQty")
                        .txtQty.Text = OrgQty 'Dgv_Refund.CurrentRow.Cells(2).Value '"Qty"
                        .txtPOrgQty.Text = OrgQty 'Dgv_Refund.CurrentRow.Cells(2).Value '"Qty"
                        '.txtPOQty.Text = OrgQty ' Dgv_Refund.CurrentRow.Cells(16).Value ' "OrgQty"
                        .txtBarcode.Text = rows(0).Item("Barcode").ToString ' Dgv_Refund.CurrentRow.Cells(8).Value.ToString '"Barcode"
                        .txtStockQty.Text = rows(0).Item("StockQty") ' Dgv_Refund.CurrentRow.Cells(20).Value '"StockQty"
                        .lblUnit.Text = rows(0).Item("UName").ToString
                        .lblUnit2.Text = rows(0).Item("UName").ToString
                        .lblks.Text = rows(0).Item("CSign").ToString
                        .txtPPrice.Text = rows(0).Item("bPrice")
                        .txtpOrgPrice.Text = rows(0).Item("bPrice")

                        'For Expired Date
                        If is_ExpiredUsed Then
                            Dim expDate As String = rows(0).Item("ExpDate").ToString 'Dgv_Refund.CurrentRow.Cells(18).Value.ToString ' "ExpDate"
                            Try
                                expDate = Convert.ToDateTime(rows(0).Item("ExpDate")).ToString("yyyy-MM-dd")
                            Catch ex As Exception

                            End Try
                            Dim isD As Boolean = isDateExp(expDate)
                            Dim pQty As Double = rows(0).Item("OrgQty") 'ChangeNumber(Dgv_Refund.CurrentRow.Cells(16).Value.ToString) 'Purchase Qty '"OrgQty"
                            'If pQty > 0 Then
                            If isD And pQty > 0 Then
                                rtnType = "Expired Date ပြင်ခြင်း"
                                .txt_StockQty = rows(0).Item("StockQty") 'Dgv_Refund.CurrentRow.Cells(20).Value '"StockQty"
                                .txtOrgExpDate.Text = expDate 'rows(0).Item("ExpDate").ToString 'Dgv_Refund.CurrentRow.Cells(18).Value.ToString ' "ExpDate"
                                .txt_Price = rows(0).Item("bPrice") 'Dgv_Refund.CurrentRow.Cells(4).Value ' "bPrice"
                                .AID_ = rows(0).Item("AID") 'Dgv_Refund.CurrentRow.Cells(12).Value ' "AID"
                                .txt_Barcode = rows(0).Item("Barcode").ToString 'Dgv_Refund.CurrentRow.Cells(8).Value ' "Barcode"
                                .txt_Store = rows(0).Item("Store").ToString 'Dgv_Refund.CurrentRow.Cells(9).Value '"Store"
                                .txt_PQty = pQty

                                .isExpire = True
                                .Label4.Visible = True
                                .txtOrgExpDate.Visible = True
                                .Label5.Visible = True
                                .txtExpDay.Visible = True
                                .txtExpMonth.Visible = True
                                .txtExpYear.Visible = True
                            Else
                                .isExpire = False
                                .Label4.Visible = False
                                .txtOrgExpDate.Visible = False
                                .Label5.Visible = False
                                .txtExpDay.Visible = False
                                .txtExpMonth.Visible = False
                                .txtExpYear.Visible = False
                            End If
                        End If
                        'End
                        .ShowDialog()
                        If .isEdit = 1 Then
                            rtnType = "အဝယ်အရေအတွက်ပြင်ခြင်း"
                            Dim eQty As Double = ChangeNumber(.txtQty.Text)
                            If eQty > OrgQty Then
                                MsgBox("ရှိရင်အရေအတွက်ထက်ကျော်လွန်နေပါသည်။")
                                Exit Sub
                            Else
                                rows(0).Item("MinusQty") = OrgQty - eQty
                                rows(0).Item("Edit") = 1
                            End If
                            .txtQty.Text = ""
                        End If

                        If .isEdit = 2 Then
                            Dim ed_SRate As Double = ChangeNumber(.txtPPrice.Text)
                            rows(0).Item("bPrice") = ed_SRate
                            rtnType = rtnType & "ဝယ်ဈေးပြင်ခြင်း"
                            rows(0).Item("Edit") = 1
                            .txtPPrice.Text = ""
                        End If
                        UpdateDgv()
                    End With
                End If
            End If
        Catch ex As Exception
            MsgBox("Ex: " & ex.Message)
        End Try
    End Sub
    Private Sub ChangeSalePrice()
        MenuStrip1.Hide()
        Try
            Dim gDate As String = Dgv_Refund.CurrentRow.Cells(19).Value.ToString '"IDate"
            Dim dateFormat As String = "yyyy-MM-dd" ' "dd/MM/yyyy"
            Dim convertedDate As DateTime = DateTime.ParseExact(gDate, dateFormat, System.Globalization.CultureInfo.InvariantCulture)
            If convertedDate <> Today.Date Then
                MsgBox("တနေ့တာအတွင်း ကျော်လွန်၍ ပြင်မရပါ။")
                Exit Sub
            End If
            Dim ed_SRate As Double = 0
            Dim d2 As Integer = MessageBox.Show("ဝယ်ဈေး ပြင်မည်။", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim o_SRate As Double = Dgv_Refund.CurrentRow.Cells(4).Value 'Dis နုတ်ပြီးသား  "bPrice"
                With FrmChangeSalePrice
                    .txtPrice.Text = o_SRate
                    .ShowDialog()
                    ed_SRate = ChangeNumber(.txtPrice.Text)
                End With
                With Dgv_Refund.CurrentRow
                    rtnType = "ဝယ်ဈေးပြင်ခြင်း"
                    .Cells(4).Value = ed_SRate ' "bPrice"
                    .Cells(15).Value = "1"
                    btnOk.Visible = True
                End With
            End If
        Catch ex As Exception
            MsgBox("error! " & ex.Message)
        End Try

    End Sub
    Private Sub DelQty()
        Try
            Dim AID As Integer = ChangeNumber(Dgv_Refund.CurrentRow.Cells(5).Value.ToString)
            If AID > 0 Then
                Dim rows As DataRow() = dt_Refund.Select(" AID = '" & AID & "'") '& "' and Station = '" & LoginStore 
                If rows.Count > 0 Then
                    Dim OrgQty As Double = rows(0).Item("OrgQty")
                    rows(0).Item("MinusQty") = OrgQty
                    rows(0).Item("Edit") = 1
                    rows(0).Item("del_IMEI") = "All"
                    UpdateDgv()
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    'Private Sub Dgv_Refund_CellContentClick(sender As System.Object, e As DataGridViewCellEventArgs)
    '    Dim senderGrid = DirectCast(sender, DataGridView)
    '    If TypeOf senderGrid.Columns(e.ColumnIndex) Is DataGridViewButtonColumn AndAlso
    '    e.RowIndex >= 0 Then
    '        Dim imei_ As String = Dgv_Refund.CurrentRow.Cells(21).Value.ToString '"IMEI"
    '        Try
    '            Dim b_ As String = Dgv_Refund.CurrentRow.Cells(8).Value.ToString ' "Barcode"
    '            Dim s_ As String = Dgv_Refund.CurrentRow.Cells(9).Value.ToString '"Store"
    '            Dim q_ As String = Dgv_Refund.CurrentRow.Cells(16).Value.ToString ' "OrgQty"

    '            If e.ColumnIndex = 21 Then
    '                If imei_ = "None" Then
    '                    MsgBox("IMEI ဖြင့် အဝယ်သွင်းထားခြင်းမရှိပါ။")
    '                Else
    '                    ImeiClick(b_, s_, q_)
    '                End If
    '            End If
    '        Catch ex As Exception
    '            MsgBox(ex.Message)
    '        End Try
    '    End If
    'End Sub
    Private Sub EditIMEI()
        Try
            Dim AID As Integer = ChangeNumber(Dgv_Refund.CurrentRow.Cells(5).Value.ToString)
            If AID > 0 Then
                Dim rows As DataRow() = dt_Refund.Select(" AID = '" & AID & "'")
                If rows.Count > 0 Then
                    'Dim OrgQty As Double = rows(0).Item("OrgQty")
                    Dim imei_ As String = rows(0).Item("IMEI").ToString '  Dgv_Refund.CurrentRow.Cells(21).Value.ToString '"IMEI"
                    Dim b_ As String = rows(0).Item("Barcode").ToString '  Dgv_Refund.CurrentRow.Cells(8).Value.ToString ' "Barcode"
                    Dim s_ As String = rows(0).Item("Store").ToString ' Dgv_Refund.CurrentRow.Cells(9).Value.ToString '"Store"
                    Dim q_ As String = rows(0).Item("OrgQty").ToString ' Dgv_Refund.CurrentRow.Cells(16).Value.ToString ' "OrgQty"

                    'If e.ColumnIndex = 21 Then
                    If imei_ = "None" Then
                        MsgBox("IMEI ဖြင့် အဝယ်သွင်းထားခြင်းမရှိပါ။")
                    Else
                        ImeiClick(b_, s_, q_)
                        'End If
                    End If

                End If
            End If

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub
    Public Async Sub ImeiClick(ByVal bar_ As String, ByVal S_ As String, ByVal pQty As String)
        Try
            Dim imei_ As String = ""
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("VNo") = lblVrNo.Text
            jsonObject("bar_") = bar_
            jsonObject("S_") = S_
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = Await PostJsonToApi_DT("Purchase/ImeiClick_Return_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                For j = 0 To dt.Rows.Count - 1
                    If dt.Rows(j).Item("IMEI").ToString <> "" Then
                        imei_ = imei_ & dt.Rows(j).Item("IMEI").ToString & "£"
                    End If
                Next
            End If
            With FrmPurchaseIMEI_Edit
                '.isEditType = 2
                .lblQty.Text = "Qty: " & pQty
                .PurchasedIMEI = ""
                .PurchasedIMEI = imei_
                .ShowDialog()
                Dim AID As Integer = ChangeNumber(Dgv_Refund.CurrentRow.Cells(5).Value.ToString)
                If AID > 0 Then
                    Dim rows As DataRow() = dt_Refund.Select(" AID = '" & AID & "'") '& "' and Station = '" & LoginStore 
                    If rows.Count > 0 Then
                        rows(0).Item("del_IMEI") = .PRtnIMEI
                        rows(0).Item("Org_IMEI") = .PurchasedIMEI
                    End If
                End If

                'Dgv_Refund.CurrentRow.Cells(23).Value = .PRtnIMEI '"del_IMEI"
                'Dgv_Refund.CurrentRow.Cells(24).Value = .PurchasedIMEI ' "Org_IMEI"
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub MenuStrip1_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip1.MouseLeave
        MenuStrip1.Hide()
    End Sub
    Private Sub MenuStrip1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip1.Paint
        Form_Gradient(Me.MenuStrip1, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    'Private Sub Dgv_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) 'Handles DataGridView1.MouseClick
    '    Try
    '        If Dgv_Refund.Rows.Count > 0 And isRefund = True Then
    '            'Dim Qty As Double = ChangeNumber(Dgv.CurrentRow.Cells(13).Value.ToString)
    '            'If Qty = 0 Then
    '            '    MsgBox("Invalid Edit!")
    '            '    Exit Sub
    '            'End If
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
    '                    MenuStrip2.Location = New Point(MousePosition.X - 170, e.Y + 100)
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
    Private Sub PictureBox4_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        FindVrNo()
    End Sub
    Private Async Sub FindVrNo()
        Dim VrNo As String = txtVrNo.Text
        Dim Store As String = cboStation.Text
        'Dim dt As DataTable
        Dim dts As String = txtSDate.Value.ToString("yyyy-MM-dd")
        Dim dte As String = txtEDate.Value.ToString("yyyy-MM-dd")
        Dim vrNoParam As String = If(String.IsNullOrWhiteSpace(VrNo), "NULL", VrNo)
        Dim Std_CurrencyParam As String = If(String.IsNullOrWhiteSpace(Std_Currency), "NULL", Std_Currency)
        Dim customerParam As String = If(String.IsNullOrWhiteSpace(cboCustomer.Text), "NULL", cboCustomer.Text)

        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("Store") = Store
        jsonObject("VrNo") = vrNoParam
        jsonObject("cboCustomer") = customerParam
        jsonObject("dts") = dts
        jsonObject("dte") = dte
        jsonObject("Std_Currency") = Std_CurrencyParam
        Dim jsonToSend As String = jsonObject.ToString()
        Dim dt As DataTable
        Me.Cursor = Cursors.WaitCursor
        Dim api As ApiResult = Await PostJsonToApi_DT("Purchase/FindVrNo_2", jsonToSend)
        Me.Cursor = Cursors.Arrow
        If api.Success Then
            dt = api.Table
        Else
            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
            Exit Sub
        End If

        With DgvVr
            .Rows.Clear()
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                For j = 0 To dt.Rows.Count - 1
                    .Rows.Add()
                    .Rows(j).Cells(0).Value = dt.Rows(j).Item("Row").ToString
                    .Rows(j).Cells(1).Value = dt.Rows(j).Item("IDate").ToString
                    .Rows(j).Cells(2).Value = dt.Rows(j).Item("VNo").ToString
                    .Rows(j).Cells(3).Value = dt.Rows(j).Item("CName").ToString
                    .Rows(j).Cells(4).Value = dt.Rows(j).Item("Qty")
                    .Rows(j).Cells(5).Value = dt.Rows(j).Item("UName").ToString
                    .Rows(j).Cells(6).Value = dt.Rows(j).Item("Total")
                    .Rows(j).Cells(7).Value = dt.Rows(j).Item("CSign").ToString
                    .Rows(j).Cells(8).Value = dt.Rows(j).Item("bankName").ToString
                    .Rows(j).Cells(9).Value = dt.Rows(j).Item("Staff").ToString
                    .Rows(j).Cells(10).Value = dt.Rows(j).Item("RQty").ToString
                Next
                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders

                Rpt_Print_Label = "အဝယ်ဘောင်ချာ Find Data"
                Rpt_Print_Dgv = DgvVr
            End If
        End With
    End Sub
    Private Sub Button2_Click(sender As Object, e As EventArgs) ' Handles Button2.Click
        With FrmSetRntRmk
            .ShowDialog()
            Edit_Purchaseing(.txtRmk.Text)
        End With
    End Sub
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles btnDeleteVou.Click
        Try
            Dim isDel As Boolean = True
            For j As Integer = 0 To dt_Refund.Rows().Count - 1
                With dt_Refund.Rows(j)
                    Dim OrgQty As Double = .Item("OrgQty")
                    If OrgQty = 0 Then isDel = False
                End With
            Next
            If isDel = False Then
                MsgBox("ရောင်းပြီးသော ဘောင်ချာဖြစ်ပါသည်။ ဖျက်မရပါ။")
                Exit Sub
            End If

            With FrmSetRntRmk
                .ShowDialog()
                For j As Integer = 0 To dt_Refund.Rows().Count - 1
                    With dt_Refund.Rows(j)
                        Dim OrgQty As Double = .Item("OrgQty")
                        .Item("MinusQty") = OrgQty
                        '.Item("mQty") = .Item("oQty")
                        .Item("Edit") = 1
                        .Item("del_IMEI") = "All"
                    End With
                Next
                rtnType = "အရောင်းဘောင်ချာ တစ်စောင်လုံးဖျက်ခြင်း"
                Edit_Purchaseing(.txtRmk.Text)
            End With
            'SelectedVouNo = ""
        Catch ex As Exception

        End Try

    End Sub
    'With FrmSetRntRmk
    '    .ShowDialog()
    '    For i As Integer = 0 To Dgv_Refund.Rows.Count - 1
    '        With Dgv_Refund.Rows(i)
    '            .Cells(2).Value = 0
    '            .Cells(15).Value = "1"
    '            .Cells(23).Value = "All" '"del_IMEI"
    '        End With
    '    Next
    '    rtnType = " အဝယ်ဘောင်ချာတစ်စောင် လုံးဖျက်ခြင်း"
    '    Edit_Purchaseing(.txtRmk.Text)
    'End With


    Public Function ChkDelVr() As Boolean
        For i As Integer = 0 To Dgv_Refund.Rows.Count - 1
            With Dgv_Refund.Rows(i)
                Dim O_Qty As Double = .Cells(16).Value
                Dim S_Qty As Double = .Cells(20).Value
                If O_Qty > S_Qty Then
                    MsgBox("ဆိုင်လက်ကျန်အရေအတွက်ထက် အဝယ်ပြင်သောအရေအတွက်ကများနေသည်။(" & .Cells(1).Value & ")")
                    Return False
                End If
            End With
        Next
        Return True
    End Function
    'With Dgv_Refund
    '.EditMode = DataGridViewEditMode.EditProgrammatically
    '.DataSource = Nothing
    '.Visible = True
    'If dt_Refund IsNot Nothing AndAlso dt_Refund.Rows.Count > 0 Then
    '.AutoGenerateColumns = False
    '.ColumnCount = 26
    '.Columns(0).DataPropertyName = "Row"
    '.Columns(1).DataPropertyName = "StockName"
    '.Columns(2).DataPropertyName = "Qty"
    '.Columns(3).DataPropertyName = "UName"
    '.Columns(4).DataPropertyName = "bPrice"
    '.Columns(5).DataPropertyName = "Total"
    '.Columns(6).DataPropertyName = "CSign"
    '.Columns(7).DataPropertyName = "VNo"
    '.Columns(8).DataPropertyName = "Barcode"
    '.Columns(9).DataPropertyName = "Store"
    '.Columns(10).DataPropertyName = "SID"
    '.Columns(11).DataPropertyName = "SName"
    '.Columns(12).DataPropertyName = "AID"
    '.Columns(13).DataPropertyName = "isCreditPurchase"
    '.Columns(14).DataPropertyName = "isCurrencyPurchase"
    '.Columns(15).DataPropertyName = "Edit"
    '.Columns(16).DataPropertyName = "OrgQty"
    '.Columns(17).DataPropertyName = "OrgPrice"
    '.Columns(18).DataPropertyName = "ExpDate"
    '.Columns(19).DataPropertyName = "IDate"
    '.Columns(20).DataPropertyName = "StockQty"
    '.Columns(21).DataPropertyName = "IMEI"
    '.Columns(22).DataPropertyName = "isConsig"
    '.Columns(23).DataPropertyName = "del_IMEI"
    '.Columns(24).DataPropertyName = "Org_IMEI"
    '.Columns(25).DataPropertyName = "isFOC"

    '.DataSource = dt_Refund
    '.DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
    '                lblAmount.Text = Tp(r2 - r1)
    '                lblName.Text = Dgv_Refund.Rows(0).Cells(11).Value.ToString ' "SName"
    '                lblVrNo.Text = Dgv_Refund.Rows(0).Cells(7).Value.ToString '"VNo"
    '                .Columns(21).Visible = is_ImeiUsed
    '.Columns(25).Visible = False

    '                Rpt_Print_Label = "အဝယ်ဘောင်ချာ (" & v1 & ")"
    '                Rpt_Print_Dgv = Dgv_Refund

    '                Label8.Text = "Vou."
    '                Label5.Text = "အမည်"
    '                Label3.Text = "ကျသင့်ငွေ"
    '                Label6.Text = "ks"

    '                Return True
    'Else
    'Return False
    'End If
    'End With
    Public Async Function GetRefund(ByVal v1 As String) As Task(Of Boolean)
        Try
            Dgv_Refund.Columns(7).Visible = False
            Dgv_Refund.Columns(8).Visible = False
            Dgv_Refund.Columns(6).Visible = False
            Dim Std_CurrencyParam As String = If(String.IsNullOrWhiteSpace(Std_Currency), "NULL", Std_Currency)
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("VrNo") = v1
            jsonObject("Std_Currency") = Std_CurrencyParam
            jsonObject("is_ImeiUsed") = is_ImeiUsed
            jsonObject("is_PurchaseFocUsed") = is_PurchaseFocUsed
            Dim jsonToSend As String = jsonObject.ToString()
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("Purchase/GetRefund_2", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt_Refund = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Return False
            End If
            If dt_Refund IsNot Nothing AndAlso dt_Refund.Rows.Count > 0 Then

                Dim r2 As Double = dt_Refund.Compute("SUM(Total)", "")
                Dim r1 As Double = dt_Refund.Compute("SUM(FOC)", "")
                lblAmount.Text = Tp(r2 - r1)
                lblName.Text = dt_Refund.Rows(0).Item("SName").ToString ' Dgv_Refund.Rows(0).Cells(11).Value.ToString ' "SName"
                lblVrNo.Text = dt_Refund.Rows(0).Item("VNo").ToString ' Dgv_Refund.Rows(0).Cells(7).Value.ToString '"VNo"

                Rpt_Print_Label = "အဝယ်ဘောင်ချာ (" & v1 & ")"
                Rpt_Print_Dgv = Dgv_Refund

                Label8.Text = "Vou."
                Label5.Text = "အမည်"
                Label3.Text = "ကျသင့်ငွေ"
                Label6.Text = dt_Refund.Rows(0).Item("CSign").ToString
                SelectedVouNo = v1
                UpdateDgv()
            End If
            Return True
            'StockName,UName,bPrice,CSign,VNo,Barcode,Store,SID,SName,isCreditPurchase
            'isCurrencyPurchase,Edit,OrgQty,OrgPrice,ExpDate,IDate,StockQty,IMEI,isConsig,del_IMEI,isFOC
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("Error: " & ex.Message)
            Return False
        End Try

    End Function
    Private Sub UpdateDgv()
        Dim Total As Double = 0
        Dgv_Refund.Rows.Clear()
        DgvRefundedItem.Rows.Clear()
        If dt_Refund IsNot Nothing AndAlso dt_Refund.Rows.Count > 0 Then
            For j As Integer = 0 To dt_Refund.Rows().Count - 1
                With dt_Refund.Rows(j) 'MinusQty
                    Dgv_Refund.Rows.Add()
                    Dgv_Refund.Rows(j).Cells(0).Value = .Item("StockName").ToString
                    Dgv_Refund.Rows(j).Cells(1).Value = Tp(.Item("OrgQty") - .Item("MinusQty")) & " " & .Item("UName").ToString
                    Dgv_Refund.Rows(j).Cells(2).Value = .Item("bPrice")
                    Dgv_Refund.Rows(j).Cells(3).Value = Tp((.Item("OrgQty") - .Item("MinusQty")) * .Item("bPrice"))
                    Dgv_Refund.Rows(j).Cells(4).Value = .Item("CSign").ToString
                    Dgv_Refund.Rows(j).Cells(5).Value = .Item("AID")
                End With
            Next

            For k As Integer = 0 To dt_Refund.Rows().Count - 1
                Dim x As Integer = 0
                With dt_Refund.Rows(k)
                    If .Item("MinusQty") > 0 Then
                        DgvRefundedItem.Rows.Add()
                        DgvRefundedItem.Rows(x).Cells(0).Value = .Item("StockName").ToString
                        DgvRefundedItem.Rows(x).Cells(1).Value = Tp(.Item("MinusQty")) & " " & .Item("UName").ToString
                        DgvRefundedItem.Rows(x).Cells(2).Value = .Item("bPrice")
                        DgvRefundedItem.Rows(x).Cells(3).Value = Tp(.Item("MinusQty") * .Item("bPrice"))
                        DgvRefundedItem.Rows(x).Cells(4).Value = .Item("CSign").ToString
                        DgvRefundedItem.Rows(x).Cells(5).Value = .Item("AID")
                        Total += (.Item("MinusQty") * .Item("bPrice"))
                        x += 1
                    End If
                End With
            Next
        End If

        lblRtnAmt.Text = Tp(Total)
    End Sub
    Private Sub DataGridView1_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DgvRefund.CellFormatting
        If e.RowIndex < 0 Then Exit Sub
        If DgvRefund.Columns(e.ColumnIndex).Name = "Column1" Then
            e.Value = My.Resources.Resources.book_in_dgv
            e.FormattingApplied = True

        ElseIf DgvRefund.Columns(e.ColumnIndex).Name = "Column4" Then
            e.Value = My.Resources.Resources.del_in_dgv
            e.FormattingApplied = True

        ElseIf DgvRefund.Columns(e.ColumnIndex).Name = "Column5" Then
            e.Value = My.Resources.Resources.imei_in_dgv
            e.FormattingApplied = True
        End If

    End Sub
    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvRefund.CellClick
        If e.RowIndex < 0 Then Exit Sub
        If DgvRefund.Columns(e.ColumnIndex).Name = "Column1" Then
            EditQty()
        ElseIf DgvRefund.Columns(e.ColumnIndex).Name = "Column4" Then
            DelQty()
        ElseIf DgvRefund.Columns(e.ColumnIndex).Name = "Column5" Then
            EditIMEI()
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
        Try
            Dim AID As Integer = ChangeNumber(DgvRefundedItem.CurrentRow.Cells(5).Value.ToString)
            If AID > 0 Then
                Dim rows As DataRow() = dt_Refund.Select(" AID = '" & AID & "'") '& "' and Station = '" & LoginStore 
                If rows.Count > 0 Then
                    rows(0).Item("MinusQty") = 0
                    rows(0).Item("Edit") = 0
                    UpdateDgv()
                End If
            End If
        Catch ex As Exception

        End Try

    End Sub
    'Public Sub EditQtyPurchase(ByVal Qt As Double) ', ByVal peStd As Integer)
    '    With Dgv_Refund.CurrentRow
    '        .Cells(2).Value = Qt ' "Qty"
    '        .Cells(15).Value = "1" ' "Edit"
    '        btnDeleteVou.Visible = True
    '        btnOk.Visible = True
    '    End With
    'End Sub
    Public Sub Edit_Purchaseing(ByVal rmk As String) ', ByVal DelStd As Boolean)
        Try
            If is_StockQtyNoSale = False Then
                If Intr_Condi = True Then
                    Dim BStr As String = ""
                    Dim QStr As String = ""
                    Dim pQtyStr As String = ""
                    Dim SStr As String = ""
                    Dim pAidStr As String = ""

                    Dim orderListnew As New List(Of Dictionary(Of String, String))()
                    Dim jsonObjectnew As New JObject()

                    For j As Integer = 0 To dt_Refund.Rows().Count - 1
                        With dt_Refund.Rows(j)
                            If .Item("Edit") = 1 Then
                                '        End If
                                '    End With
                                'Next
                                'For i As Integer = 0 To Dgv_Refund.Rows.Count - 1
                                '                With Dgv_Refund.Rows(i)
                                '                    If .Cells(15).Value = "1" Then ' အရေအတွက်ဆိုရင် 1, ရောင်းဈေး 2, Qty + Price 3
                                Dim K_BCode As String = .Item("Barcode").ToString '  .Cells(8).Value ' "Barcode"
                                Dim K_Store As String = .Item("Store").ToString '  .Cells(9).Value ' "Store" 
                                Dim DefQty As Double = .Item("MinusQty") '  .Cells(16).Value - .Cells(2).Value '"OrgQty"  "Qty"
                                Dim AID As Integer = .Item("AID") ' .Cells(12).Value '"AID"
                                If K_BCode <> "" Then
                                    Dim map As New Dictionary(Of String, String)()
                                    map("K_BCode") = K_BCode.ToString
                                    map("DefQty") = Math.Round(DefQty, 5)
                                    map("K_Store") = K_Store
                                    map("RegKey") = RegKey
                                    map("AID") = AID.ToString
                                    orderListnew.Add(map)
                                End If
                            End If
                        End With
                    Next
                    jsonObjectnew("RegKey") = RegKey
                    jsonObjectnew("address") = JArray.FromObject(orderListnew)
                    Dim jsonToSendnew As String = jsonObjectnew.ToString()
                    Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/PVr_CheckPRtnInQty", jsonToSendnew)
                    Dim Str As String = ""
                    If responseDictnew.ContainsKey("message") Then Str = responseDictnew("message").ToString()
                    If Str <> "" Then
                        MsgBox("နုတ်မည့် အရေအတွက် မလုံလောက်ပါ Barcode " & Str)
                        Exit Sub
                    End If
                Else
                    MsgBox("Offline mode ဖြင့် သုံးမရပါ")
                    Exit Sub
                End If
            End If

            If Intr_Condi = True Then
                Dim isCuryPurchase As Integer = dt_Refund.Rows(0).Item("isCurrencyPurchase") ' Dgv_Refund.Rows(0).Cells(14).Value ' "isCurrencyPurchase"
                If isCuryPurchase = 0 Then
                    Edit_MMK_Purchaseing(rmk)
                Else
                    Edit_Currency_Purchaseing(rmk)
                End If
                lblVrNo.Text = ""
                lblName.Text = ""
                lblAmount.Text = ""
                lblRtnAmt.Text = ""
                Label8.Text = ""
                Label5.Text = ""
                Label3.Text = ""
                Label6.Text = ""
                Dgv_Refund.Columns(7).Visible = False
                Dgv_Refund.Columns(8).Visible = False
                Dgv_Refund.Columns(6).Visible = False
                isRefund = False
                rtnType = ""
                SelectedVouNo = ""
            Else
                MsgBox("Offline mode ဖြင့် သုံးမရပါ")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Public Async Sub Edit_MMK_Purchaseing(ByVal rmk As String) ', ByVal DelStd_ As Boolean)
        Try
            Dim dt_Exp As New DataTable()
            dt_Exp.Columns.Add("Barcode", GetType(String))
            dt_Exp.Columns.Add("Qty", GetType(Double))
            dt_Exp.Columns.Add("Store", GetType(String))
            dt_Exp.Columns.Add("rKey", GetType(String))
            dt_Exp.Columns.Add("ExpDate", GetType(String))

            Dim dt_IMEI As New DataTable()
            dt_IMEI.Columns.Add("BCode", GetType(String))
            dt_IMEI.Columns.Add("VNo", GetType(Double))
            dt_IMEI.Columns.Add("imeiList", GetType(String))
            dt_IMEI.Columns.Add("rKey", GetType(String))

            Dim DefAmt As Double = 0
            Dim VrNo As String = dt_Refund.Rows(0).Item("VNo").ToString ' Dgv_Refund.Rows(0).Cells(7).Value.ToString '"VNo"
            Dim Store As String = dt_Refund.Rows(0).Item("Store").ToString '  Dgv_Refund.Rows(0).Cells(9).Value.ToString '"Store"
            Dim isCrdPurchase As Integer = dt_Refund.Rows(0).Item("isCreditPurchase") ' Dgv_Refund.Rows(0).Cells(13).Value '"isCreditPurchase"
            Dim IDate As String = dt_Refund.Rows(0).Item("IDate").ToString '  Dgv_Refund.Rows(0).Cells(19).Value.ToString() ' "IDate"'
            Dim isConsign_ As Integer = dt_Refund.Rows(0).Item("isConsig") ' Dgv_Refund.Rows(0).Cells(22).Value '"isConsig"

            If is_ImeiUsed Then
                For j As Integer = 0 To dt_Refund.Rows().Count - 1
                    With dt_Refund.Rows(j)
                        If .Item("Edit") = 1 And .Item("IMEI").ToString = "IMEI" Then
                            'For i As Integer = 0 To Dgv_Refund.Rows.Count - 1
                            '    With Dgv_Refund.Rows(i)
                            '        If .Cells(15).Value = "1" And .Cells(21).Value = "IMEI" Then '"IMEI"
                            Dim imei() As String = .Item("Org_IMEI").ToString.Split("£") ' .Cells(24).Value.ToString.Split("£") ' "Org_IMEI"
                            Dim Qty As Double = (.Item("OrgQty") - .Item("MinusQty")) '.Cells(2).Value '"Qty"
                            If (imei.Count - 1) <> Qty Then
                                MsgBox("ဖုန်းအရေအတွက်နှင့် IMEI အရေအတွက် မတူပါ။ အမည်၊ " & .Item("StockName").ToString) '.Cells(1).Value.ToString)
                                Exit Sub
                            End If
                        End If
                    End With
                Next
            End If
            Dim CashBank As String = ""
            With FrmRefundCashBank
                .ShowDialog()
                CashBank = .cboBankName.Text
            End With

            Dim b_SAID As Integer = dt_Refund.Rows(0).Item("SID") ' Dgv_Refund.Rows(0).Cells(10).Value '"SID"
            'Cust pay back - TblPurchase ထဲမှာ Expire Date တစ်ခုပဲထားတယ် price တွေ သက်ရောက်မှု မရှိတော့
            'For i As Integer = 0 To Dgv_Refund.Rows.Count - 1
            '    With Dgv_Refund.Rows(i)
            '        If .Cells(15).Value = "1" Then
            For i As Integer = 0 To dt_Refund.Rows().Count - 1
                With dt_Refund.Rows(i)
                    If .Item("Edit") = 1 Then
                        Dim DefQty As Double = .Item("MinusQty") ' .Cells(16).Value - .Cells(2).Value '"OrgQty" "Qty"
                        Dim K_BPrice As Double = .Item("bPrice") ' .Cells(4).Value ' "bPrice"
                        Dim K_OrgPrice As Double = .Item("OrgPrice") '.Cells(17).Value '"OrgPrice"
                        Dim isFOc As Integer = .Item("isFOC") ' .Cells(25).Value ' "isFOC"
                        Dim K_Bcode As String = .Item("Barcode").ToString ' .Cells(8).Value 'Barcode
                        If DefQty <> 0 Then
                            If is_ExpiredUsed = False And is_ImeiUsed And .Item("del_IMEI").ToString <> "" Then '  .Cells(23).Value.ToString <> "" Then '"del_IMEI"
                                Dim g As String = ""
                                Dim jsonObject As New JObject()
                                jsonObject("RegKey") = RegKey
                                jsonObject("K_Bcode") = K_Bcode
                                jsonObject("VrNo") = VrNo
                                jsonObject("cell23") = .Item("del_IMEI").ToString ' .Cells(23).Value.ToString '"del_IMEI"
                                Dim jsonToSend As String = jsonObject.ToString()
                                Dim api As ApiResult = Await PostJsonToApi_DT("Purchase/sp_Purchase_Return_IMEI_PreCheck_2", jsonToSend)
                                If api.Success Then
                                    g = api.val_1
                                Else
                                    MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                                    Exit Sub
                                End If
                                If g <> "" Then
                                    MsgBox("နုတ်မည့် IMEI သည် ဆိုင်လက်ကျန်တွင်မရှိပါ။ အမည်၊  " & .Item("StockName").ToString) ' .Cells(1).Value.ToString)
                                    Exit Sub
                                End If
                            End If
                            If isFOc = 0 Then DefAmt += DefQty * K_BPrice
                        Else
                            If isFOc = 0 Then DefAmt += (.Item("OrgQty") - .Item("MinusQty")) * (K_OrgPrice - K_BPrice) '  .Cells(2).Value * (K_OrgPrice - K_BPrice)
                        End If
                    End If
                End With
            Next

            Dim ReFundAmt As Double = DefAmt
            If isCrdPurchase = 1 And b_SAID <> 0 Then ' API ရေးရန်
                Dim OutAmt As Double = 0 'CashAmt(0)
                Dim OutAmt_b As Double = 0 ' CashAmt(1)
                Dim Blc_AID As Integer = 0 'CInt(CashAmt(2))

                Dim jsonObject As New JObject()
                jsonObject("RegKey") = RegKey
                jsonObject("IDate") = IDate
                jsonObject("VrNo") = VrNo
                jsonObject("b_SAID") = b_SAID.ToString
                Dim jsonToSend As String = jsonObject.ToString()
                Dim api As ApiResult = Await PostJsonToApi_DT("Purchase/PurchaseMMkEditing3val_2", jsonToSend)
                If api.Success Then
                    OutAmt = ChangeNumber(api.val_1)
                    OutAmt_b = ChangeNumber(api.val_2)
                    Blc_AID = CInt(ChangeNumber(api.val_3))
                Else
                    MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                    Exit Sub
                End If

                Dim isPaidedBank As Integer = 0
                If OutAmt_b > 0 Then isPaidedBank = 1
                Dim Blc_Upd As Double = 0
                Dim StrMsg As String = ""

                If isConsign_ = 0 Then
                    If DefAmt < OutAmt Then
                        Blc_Upd = DefAmt
                    Else
                        Blc_Upd = OutAmt
                    End If
                    If isPaidedBank = 0 Then
                        StrMsg = "ဒီဘောင်ချာအတွက် သွင်းထားသောငွေ၊ Cash: " & OutAmt & " ရှိသည်၊  အဝယ်ပြန်ပို့အတွက် Amount: " & Blc_Upd & " ကိုနုတ်မည် (Yes)"
                    Else
                        StrMsg = "ဒီဘောင်ချာအတွက် သွင်းထားသောငွေ၊ Cash by Bank: " & OutAmt_b & " ရှိသည်၊  အဝယ်ပြန်ပို့အတွက် Amount: " & Blc_Upd & " ကိုနုတ်မည် (Yes)"
                    End If
                    If Blc_Upd > 0 Then
                        Dim d2 As Integer = MessageBox.Show(StrMsg, "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                        If d2 = 6 Then
                            ReFundAmt = Blc_Upd
                            isCrdPurchase = 1
                        Else
                            ReFundAmt = 0
                            isCrdPurchase = 0
                        End If
                    Else
                        ReFundAmt = 0
                        isCrdPurchase = 0
                    End If
                End If
            End If

            'End Back
            'ဒီ နေရာက စပြီး api ရေးရမယ်
            Dim orderListnew As New List(Of Dictionary(Of String, String))()
            For i As Integer = 0 To dt_Refund.Rows().Count - 1
                With dt_Refund.Rows(i)
                    If .Item("Edit") = 1 Then
                        ' For i As Integer = 0 To Dgv_Refund.Rows.Count - 1
                        'With Dgv_Refund.Rows(i)
                        ' If .Cells(15).Value = "1" Then
                        Dim map As New Dictionary(Of String, String)()
                        map("DefQty") = .Item("MinusQty") ' (.Cells(16).Value - .Cells(2).Value).ToString '"OrgQty" "Qty"
                        map("K_Bcode") = .Item("Barcode").ToString ' .Cells(8).Value.ToString() '"Barcode"
                        map("AID") = .Item("AID") ' .Cells(12).Value.ToString() 'AID
                        map("K_BPrice") = .Item("bPrice") ' .Cells(4).Value.ToString() '"bPrice"
                        map("expDate") = .Item("ExpDate").ToString '.Cells(18).Value.ToString() ' "ExpDate"
                        map("Cells23") = .Item("del_IMEI").ToString ' .Cells(23).Value.ToString() ' "del_IMEI"
                        orderListnew.Add(map)
                    End If
                End With
            Next
            Dim jsonObjectnew As New JObject()
            jsonObjectnew("Currency_Rate") = Currency_Rate.ToString
            jsonObjectnew("Rmk") = rmk
            jsonObjectnew("CashBank") = CashBank
            jsonObjectnew("Selected_SalePerson") = Selected_SalePerson
            jsonObjectnew("LoginDate") = LoginDate.ToString("yyyy-MM-dd")
            jsonObjectnew("RegKey") = RegKey
            jsonObjectnew("Store") = Store
            jsonObjectnew("is_ImeiUsed") = is_ImeiUsed.ToString
            jsonObjectnew("isConsign_") = isConsign_.ToString
            jsonObjectnew("is_ExpiredUsed") = is_ExpiredUsed.ToString
            jsonObjectnew("VrNo") = VrNo
            jsonObjectnew("ReFundAmt") = ReFundAmt.ToString
            jsonObjectnew("b_SAID") = b_SAID.ToString
            jsonObjectnew("LoginStore") = LoginStore
            jsonObjectnew("LoginCashAccount") = LoginCashAccount
            jsonObjectnew("isCrdPurchase") = isCrdPurchase.ToString
            jsonObjectnew("RegAcNo") = RegAcNo
            jsonObjectnew("LogType") = rtnType
            jsonObjectnew("address") = JArray.FromObject(orderListnew)
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/Edit_MMK_Purchaseing", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    Try
                        DgvVr.Rows.Remove(DgvVr.CurrentRow)
                    Catch ex As Exception
                        DgvVr.Rows.Clear()
                    End Try
                    dt_Refund.Rows.Clear()
                    DgvRefundedItem.Rows.Clear()
                    DgvRefund.Rows.Clear()
                    btnOk.Visible = False
                    btnDeleteVou.Visible = False
                End If
                'FrmSaleComplete.ShowToast(responseDictnew("message").ToString(), "Message")
                MsgBox(responseDictnew("message").ToString())
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Public Async Sub Edit_Currency_Purchaseing(ByVal rmk As String)
        Try
            Dim dt_Exp As New DataTable()
            dt_Exp.Columns.Add("Barcode", GetType(String))
            dt_Exp.Columns.Add("Qty", GetType(Double))
            dt_Exp.Columns.Add("Store", GetType(String))
            dt_Exp.Columns.Add("rKey", GetType(String))
            dt_Exp.Columns.Add("ExpDate", GetType(String))
            '====================
            Dim dt_IMEI As New DataTable()
            dt_IMEI.Columns.Add("BCode", GetType(String))
            dt_IMEI.Columns.Add("VNo", GetType(Double))
            dt_IMEI.Columns.Add("imeiList", GetType(String))
            dt_IMEI.Columns.Add("rKey", GetType(String))
            Dim DefAmtF As Double = 0
            Dim ExSq As String = ""
            Dim VrNo As String = dt_Refund.Rows(0).Item("VNo").ToString ' Dgv_Refund.Rows(0).Cells(7).Value.ToString ' "VNo"
            Dim Store As String = dt_Refund.Rows(0).Item("Store").ToString '  Dgv_Refund.Rows(0).Cells(9).Value.ToString '"Store"
            'Dim isCrdPurchase As Integer = Dgv_Refund.Rows(0).Cells(13).Value ' "isCreditPurchase"
            Dim IDate As String = dt_Refund.Rows(0).Item("IDate").ToString ' Dgv_Refund.Rows(0).Cells(19).Value.ToString() '  "IDate"
            Dim isConsign_ As Integer = dt_Refund.Rows(0).Item("isConsig") ' Dgv_Refund.Rows(0).Cells(22).Value '"isConsig"
            '---Pre Calculating
            If is_ImeiUsed Then
                For i As Integer = 0 To dt_Refund.Rows().Count - 1
                    With dt_Refund.Rows(i)
                        If .Item("Edit") = 1 And .Item("IMEI").ToString = "IMEI" Then
                            Dim imei() As String = .Item("Org_IMEI").ToString.Split("£") ' .Cells(24).Value.ToString.Split("£") '"Org_IMEI"
                            Dim Qty As Double = (.Item("OrgQty") - .Item("MinusQty")) ' .Cells(2).Value 'Qty
                            If (imei.Count - 1) <> Qty Then
                                MsgBox("ဖုန်းအရေအတွက်နှင့် IMEI အရေအတွက် မတူပါ။ အမည်၊ " & .Item("StockName").ToString) ' .Cells(1).Value.ToString)
                                Exit Sub
                            End If
                        End If
                    End With
                Next
            End If

            'For i As Integer = 0 To Dgv_Refund.Rows.Count - 1
            '    With Dgv_Refund.Rows(i)
            '        If .Cells(15).Value = "1" Then
            For i As Integer = 0 To dt_Refund.Rows().Count - 1
                With dt_Refund.Rows(i)
                    If .Item("Edit") = 1 Then
                        Dim DefQty As Double = .Item("MinusQty") ' .Cells(16).Value - .Cells(2).Value ' "OrgQty" "Qty"
                        Dim K_Bcode As String = .Item("Barcode").ToString ' .Cells(8).Value ' "Barcode"
                        Dim K_BPrice As Double = .Item("bPrice") '.Cells(4).Value ' "bPrice"
                        Dim K_OrgPrice As Double = .Item("OrgPrice") ' .Cells(17).Value ' "OrgPrice"
                        Dim isFOc As Integer = .Item("isFOC") ' .Cells(25).Value ' "isFOC"
                        If DefQty <> 0 Then
                            If is_ExpiredUsed = False And is_ImeiUsed And .Item("del_IMEI").ToString <> "" Then
                                'If is_ExpiredUsed = False And is_ImeiUsed And .Cells(23).Value.ToString <> "" Then ' "del_IMEI"
                                Dim g As String = ""
                                Dim jsonObject As New JObject()
                                jsonObject("RegKey") = RegKey
                                jsonObject("K_Bcode") = K_Bcode
                                jsonObject("VrNo") = VrNo
                                jsonObject("cell23") = .Item("del_IMEI").ToString '  .Cells(23).Value.ToString ' "del_IMEI"
                                Dim jsonToSend As String = jsonObject.ToString()
                                Dim api As ApiResult = Await PostJsonToApi_DT("Purchase/sp_Purchase_Return_IMEI_PreCheck_2", jsonToSend)
                                If api.Success Then
                                    g = api.val_1
                                Else
                                    MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                                    Exit Sub
                                End If

                                If g <> "" Then
                                    MsgBox("နုတ်မည့် IMEI သည် ဆိုင်လက်ကျန်တွင်မရှိပါ။ အမည်၊  " & .Item("StockName").ToString) '.Cells(1).Value.ToString)
                                    Exit Sub
                                End If
                            End If
                            If isFOc = 0 Then DefAmtF += DefQty * K_BPrice
                        Else
                            If isFOc = 0 Then DefAmtF += (.Item("OrgQty") - .Item("MinusQty")) * (K_OrgPrice - K_BPrice)
                        End If
                    End If
                End With
            Next

            Dim ReFundAmt As Double = DefAmtF

            Dim orderListnew As New List(Of Dictionary(Of String, String))()
            'For i As Integer = 0 To Dgv_Refund.Rows.Count - 1
            '    With Dgv_Refund.Rows(i)
            '        If .Cells(15).Value = "1" Then
            For i As Integer = 0 To dt_Refund.Rows().Count - 1
                With dt_Refund.Rows(i)
                    If .Item("Edit") = 1 Then
                        Dim map As New Dictionary(Of String, String)()
                        map("DefQty") = .Item("MinusQty") ' (.Cells(16).Value - .Cells(2).Value).ToString '"OrgQty" "Qty"
                        map("K_Bcode") = .Item("Barcode").ToString ' .Cells(8).Value.ToString() '"Barcode"
                        map("AID") = .Item("AID") ' .Cells(12).Value.ToString() 'AID
                        map("K_BPrice") = .Item("bPrice") ' .Cells(4).Value.ToString() '"bPrice"
                        map("expDate") = .Item("ExpDate").ToString '.Cells(18).Value.ToString() ' "ExpDate"
                        map("Cells23") = .Item("del_IMEI").ToString ' .Cells(23).Value.ToString() ' "del_IMEI"
                        orderListnew.Add(map)
                    End If
                End With
            Next

            Dim jsonObjectnew As New JObject()
            jsonObjectnew("Currency_Rate") = Currency_Rate.ToString
            jsonObjectnew("Rmk") = rmk
            jsonObjectnew("Selected_SalePerson") = Selected_SalePerson
            jsonObjectnew("LoginDate") = LoginDate.ToString("yyyy-MM-dd")
            jsonObjectnew("RegKey") = RegKey
            jsonObjectnew("Store") = Store
            jsonObjectnew("is_ImeiUsed") = is_ImeiUsed.ToString
            jsonObjectnew("isConsign_") = isConsign_.ToString
            jsonObjectnew("is_ExpiredUsed") = is_ExpiredUsed.ToString
            jsonObjectnew("VrNo") = VrNo
            jsonObjectnew("ReFundAmt") = ReFundAmt.ToString
            'jsonObjectnew("b_SAID") = b_SAID.ToString
            jsonObjectnew("LoginStore") = LoginStore
            jsonObjectnew("LoginCashAccount") = LoginCashAccount
            'jsonObjectnew("isCrdPurchase") = isCrdPurchase.ToString
            jsonObjectnew("RegAcNo") = RegAcNo
            jsonObjectnew("LogType") = rtnType
            jsonObjectnew("address") = JArray.FromObject(orderListnew)
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/Edit_Currency_Purchaseing", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    Try
                        DgvVr.Rows.Remove(DgvVr.CurrentRow)
                    Catch ex As Exception
                        DgvVr.Rows.Clear()
                    End Try
                    dt_Refund.Rows.Clear()
                    DgvRefundedItem.Rows.Clear()
                    DgvRefund.Rows.Clear()
                    btnOk.Visible = False
                    btnDeleteVou.Visible = False
                End If
                'FrmSaleComplete.ShowToast(responseDictnew("message").ToString(), "Message")
                MsgBox(responseDictnew("message").ToString())
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    'Public Sub Edit_Currency_Purchaseing(ByVal rmk As String)
    '    Try
    '        Dim dt_Exp As New DataTable()
    '        dt_Exp.Columns.Add("Barcode", GetType(String))
    '        dt_Exp.Columns.Add("Qty", GetType(Double))
    '        dt_Exp.Columns.Add("Store", GetType(String))
    '        dt_Exp.Columns.Add("rKey", GetType(String))
    '        dt_Exp.Columns.Add("ExpDate", GetType(String))
    '        '====================
    '        Dim dt_IMEI As New DataTable()
    '        dt_IMEI.Columns.Add("BCode", GetType(String))
    '        dt_IMEI.Columns.Add("VNo", GetType(Double))
    '        dt_IMEI.Columns.Add("imeiList", GetType(String))
    '        dt_IMEI.Columns.Add("rKey", GetType(String))
    '        Dim DefAmtF As Double = 0
    '        Dim ExSq As String = ""
    '        Dim VrNo As String = Dgv_Refund.Rows(0).Cells(7).Value.ToString ' "VNo"
    '        Dim Store As String = Dgv_Refund.Rows(0).Cells(9).Value.ToString '"Store"
    '        Dim isCrdPurchase As Integer = Dgv_Refund.Rows(0).Cells(13).Value ' "isCreditPurchase"
    '        Dim IDate As String = Dgv_Refund.Rows(0).Cells(19).Value.ToString() '  "IDate"
    '        Dim isConsign_ As Integer = Dgv_Refund.Rows(0).Cells(22).Value '"isConsig"
    '        '---Pre Calculating
    '        If is_ImeiUsed Then
    '            For i As Integer = 0 To Dgv_Refund.Rows.Count - 1
    '                With Dgv_Refund.Rows(i)
    '                    If .Cells(15).Value = "1" And .Cells(21).Value = "IMEI" Then 'Edit  "IMEI"
    '                        Dim imei() As String = .Cells(24).Value.ToString.Split("£") '"Org_IMEI"
    '                        Dim Qty As Double = .Cells(2).Value 'Qty
    '                        If (imei.Count - 1) <> Qty Then
    '                            MsgBox("ဖုန်းအရေအတွက်နှင့် IMEI အရေအတွက် မတူပါ။ အမည်၊ " & .Cells(1).Value.ToString)
    '                            Exit Sub
    '                        End If
    '                    End If
    '                End With
    '            Next
    '        End If

    '        For i As Integer = 0 To Dgv_Refund.Rows.Count - 1
    '            With Dgv_Refund.Rows(i)
    '                If .Cells(15).Value = "1" Then
    '                    Dim DefQty As Double = .Cells(16).Value - .Cells(2).Value ' "OrgQty" "Qty"
    '                    Dim K_Bcode As String = .Cells(8).Value ' "Barcode"
    '                    Dim K_BPrice As Double = .Cells(4).Value ' "bPrice"
    '                    Dim K_OrgPrice As Double = .Cells(17).Value ' "OrgPrice"
    '                    Dim isFOc As Integer = .Cells(25).Value ' "isFOC"

    '                    If DefQty <> 0 Then
    '                        If is_ExpiredUsed = False And is_ImeiUsed And .Cells(23).Value.ToString <> "" Then ' "del_IMEI"
    '                            Dim g As String = ""
    '                            Dim jsonObject As New JObject()
    '                            jsonObject("RegKey") = RegKey
    '                            jsonObject("K_Bcode") = K_Bcode
    '                            jsonObject("VrNo") = VrNo
    '                            jsonObject("cell23") = .Cells(23).Value.ToString ' "del_IMEI"
    '                            Dim jsonToSend As String = jsonObject.ToString()
    '                            Dim api As ApiResult = PostJsonToApi_DT("Purchase/sp_Purchase_Return_IMEI_PreCheck_2", jsonToSend)
    '                            If api.Success Then
    '                                g = api.val_1
    '                            Else
    '                                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
    '                                Exit Sub
    '                            End If

    '                            If g <> "" Then
    '                                MsgBox("နုတ်မည့် IMEI သည် ဆိုင်လက်ကျန်တွင်မရှိပါ။ အမည်၊  " & .Cells(1).Value.ToString)
    '                                Exit Sub
    '                            End If
    '                        End If
    '                        If isFOc = 0 Then DefAmtF += DefQty * K_BPrice
    '                    Else
    '                        If isFOc = 0 Then DefAmtF += .Cells(2).Value * (K_OrgPrice - K_BPrice)
    '                    End If
    '                End If
    '            End With
    '        Next

    '        Dim ReFundAmt As Double = DefAmtF
    '        Dim b_SAID As Integer = Dgv_Refund.Rows(0).Cells(10).Value ' "SID"
    '        If isCrdPurchase = 1 And b_SAID <> 0 Then
    '            If ExSq <> "" Then
    '                Dim OutAmt As Double = 0 'CashAmt(0)
    '                Dim Blc_AID As Integer = 0 ' CInt(CashAmt(2))

    '                Dim jsonObject As New JObject()
    '                jsonObject("RegKey") = RegKey
    '                jsonObject("IDate") = IDate
    '                jsonObject("VrNo") = VrNo
    '                jsonObject("b_SAID") = b_SAID.ToString
    '                Dim jsonToSend As String = jsonObject.ToString()
    '                Dim api As ApiResult = PostJsonToApi_DT("Purchase/PurchaseCurrencyEditing3val_2", jsonToSend)
    '                If api.Success Then
    '                    OutAmt = ChangeNumber(api.val_1)
    '                    'OutAmt_b = ChangeNumber(api.val_2)
    '                    Blc_AID = CInt(ChangeNumber(api.val_3))
    '                Else
    '                    MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
    '                    Exit Sub
    '                End If
    '                'အဝယ် currency bank ဖြင့် ဝယ်မရ
    '                Dim Blc_Upd As Double = 0
    '                Dim StrMsg As String = ""
    '                If DefAmtF < OutAmt Then
    '                    Blc_Upd = DefAmtF
    '                Else
    '                    Blc_Upd = OutAmt
    '                End If
    '                If Blc_Upd > 0 Then
    '                    Dim d2 As Integer = MessageBox.Show("ဒီဘောင်ချာအတွက် သွင်းထားသောငွေ၊ Cash: " & OutAmt & " (" & Std_Currency & ") ရှိသည်၊  အဝယ်ပြန်ပို့အတွက် Amount: " & Blc_Upd & " (" & Std_Currency & ") ကိုနုတ်မည် (Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '                    If d2 = 6 Then
    '                        ReFundAmt = Blc_Upd
    '                        isCrdPurchase = 1
    '                    Else
    '                        isCrdPurchase = 0
    '                        ReFundAmt = 0
    '                    End If
    '                Else
    '                    isCrdPurchase = 0
    '                    ReFundAmt = 0
    '                End If
    '            End If
    '        End If
    '        'API စ ရေးရန်း
    '        '---End calculating
    '        Dim orderListnew As New List(Of Dictionary(Of String, String))()
    '        For i As Integer = 0 To Dgv_Refund.Rows.Count - 1
    '            With Dgv_Refund.Rows(i)
    '                If .Cells(15).Value = "1" Then
    '                    Dim map As New Dictionary(Of String, String)()
    '                    map("DefQty") = (.Cells(16).Value - .Cells(2).Value).ToString '  "OrgQty" Qty
    '                    map("K_Bcode") = .Cells(8).Value.ToString() 'Barcode
    '                    map("AID") = .Cells(12).Value.ToString() 'AID
    '                    map("K_BPrice") = .Cells(4).Value.ToString() '"bPrice"
    '                    map("expDate") = .Cells(18).Value.ToString() ' "ExpDate"
    '                    map("Cells23") = .Cells(23).Value.ToString() ' "del_IMEI"
    '                    orderListnew.Add(map)
    '                End If
    '            End With
    '        Next

    '        Dim jsonObjectnew As New JObject()
    '        jsonObjectnew("Currency_Rate") = Currency_Rate.ToString
    '        jsonObjectnew("Rmk") = rmk
    '        jsonObjectnew("Selected_SalePerson") = Selected_SalePerson
    '        jsonObjectnew("LoginDate") = LoginDate.ToString("yyyy-MM-dd")
    '        jsonObjectnew("RegKey") = RegKey
    '        jsonObjectnew("Store") = Store
    '        jsonObjectnew("is_ImeiUsed") = is_ImeiUsed.ToString
    '        jsonObjectnew("isConsign_") = isConsign_.ToString
    '        jsonObjectnew("is_ExpiredUsed") = is_ExpiredUsed.ToString
    '        jsonObjectnew("VrNo") = VrNo
    '        jsonObjectnew("ReFundAmt") = ReFundAmt.ToString
    '        jsonObjectnew("b_SAID") = b_SAID.ToString
    '        jsonObjectnew("LoginStore") = LoginStore
    '        jsonObjectnew("LoginCashAccount") = LoginCashAccount
    '        jsonObjectnew("isCrdPurchase") = isCrdPurchase.ToString
    '        jsonObjectnew("RegAcNo") = RegAcNo
    '        jsonObjectnew("LogType") = rtnType
    '        jsonObjectnew("address") = JArray.FromObject(orderListnew)
    '        Dim jsonToSendnew As String = jsonObjectnew.ToString()
    '        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/Edit_Currency_Purchaseing", jsonToSendnew)
    '        If responseDictnew.ContainsKey("message") Then
    '            If responseDictnew("std") = 0 Then
    '                Try
    '                    DgvVr.Rows.Remove(DgvVr.CurrentRow)
    '                Catch ex As Exception
    '                    DgvVr.Rows.Clear()
    '                End Try
    '                Dgv_Refund.DataSource = Nothing
    '                btnOk.Visible = False
    '                btnDeleteVou.Visible = False
    '            End If
    '            MsgBox(responseDictnew("message").ToString())
    '        End If
    '    Catch ex As Exception
    '        MsgBox(ex.Message)
    '    End Try
    'End Sub

    Private Function isDateExp(ByVal str As String) As Boolean
        Try
            Dim result As Date
            Return Date.TryParse(str, result)
        Catch ex As Exception
            Return False
        End Try
    End Function

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        If DgvRefund.Rows.Count = 0 Then
            MsgBox("အဝယ်ပြန်ကပို့လိုသည့် ဘောင်ချာအား ၂ ချက်နိပ်ပါ။")
            Exit Sub
        End If
        Dim x_ As Integer = PictureBox2.Location.X
        Dim y_ As Integer = PictureBox2.Location.Y
        MenuStrip1.Left = x_ - MenuStrip1.Width
        MenuStrip1.Top = y_
        MenuStrip1.Show()
        'MenuStrip1.Left = (Me.ClientSize.Width - MenuStrip1.Width) \ 2
        'MenuStrip1.Top = (Me.ClientSize.Height - MenuStrip1.Height) \ 2
        'MenuStrip1.Show()
    End Sub


End Class

