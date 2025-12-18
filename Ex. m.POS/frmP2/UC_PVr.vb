Imports System.Data.SqlClient
Imports System.Threading
Imports Newtonsoft.Json.Linq
Public Class UC_PVr
    Public U As UC_PVr
    Public Shared Dgv_All As DataGridView
    Public Shared Dgv_Refund As DataGridView
    Public Shared btnOk As Button
    Dim RePrint As Integer
    Dim V_lbl() As String
    Dim Lbl_Dta() As String
    Dim Lbl_P() As String
    Public Shared AddCtrlStd As Boolean
    Dim rtnType As String
    Public Sub New()
        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
            'Throw New Exception("UCRegisterItem must be created on STA thread")
            Exit Sub
        End If
        InitializeComponent()
        U = Me
    End Sub
    Private Sub SRtn()
        MenuStrip1.Hide()
        If P_p_Return = 0 Then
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
            Dim RQty As Double = ChangeNumber(DgvVr.CurrentRow.Cells(10).Value.ToString)

            'Dim RtnQty As Double = GetString_to_Double("Select Sum(RQty) as OQty From TblPurchase Where VNo = N'" &
            '                                           DgvVr.CurrentRow.Cells(2).Value.ToString & "'  and isReturn = 1 Group By VNo")
            Dim Vno As String = (DgvVr.CurrentRow.Cells(2).Value)
            'Dim RtnQty As Double = GetDataFromApi("http://" & ApiUrl & "/api/Purchase/SRtn_RtnQty_Purchase/" & DbName & "/" & Vno & "/" & RegKey)
            If SaleQty > RQty Then
                'Dgv_All.Visible = False
                Dgv_Refund.Visible = True
                'Dim Sq As String = " Where rKey = '" & RegKey & "'"
                'GetRefund(Sq & " and VNo = N'" & DgvVr.CurrentRow.Cells(2).Value.ToString & "'")
                GetRefund(DgvVr.CurrentRow.Cells(2).Value.ToString)
                Button3.Visible = True
            Else
                MsgBox("ငွေပြန်အမ်းပြီးသား ဘောက်ချာ ဖြစ်ပါသည်။ ထပ်မံ၍ ငွေပြန်အမ်းမရပါ။")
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
            Dim gDate As String = DgvVr.CurrentRow.Cells(1).Value.ToString
            Dim dateFormat As String = "dd/MM/yyyy"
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
    'Public Function BankCashChange(ByVal v1 As String, ByVal toChange As String) As String
    '    Try
    '        'Dim M_ As String = ""
    '        'Dim CAmt As Double = 0
    '        'Dim BAmt As Double = 0
    '        Dim BName As String = ""
    '        'Dim AID_ As Integer = 0
    '        'Dim da As SqlDataAdapter
    '        'Dim ds As New DataSet
    '        'Dim Sq_ As String = "Select Top(1) OutAmt,OutAmt_b,AID,VNo,bankName from TblBalance As S " & v1
    '        'Dim VNo As String = ""
    '        'da = New SqlDataAdapter(Sq_, conn)
    '        'da.Fill(ds, "E")

    '        'If ds.Tables("E").Rows().Count > 0 Then
    '        '    CAmt = ds.Tables("E").Rows(0).Item("OutAmt")
    '        '    BAmt = ds.Tables("E").Rows(0).Item("OutAmt_b")
    '        '    BName = ds.Tables("E").Rows(0).Item("bankName").ToString
    '        '    VNo = ds.Tables("E").Rows(0).Item("VNo").ToString
    '        '    AID_ = ds.Tables("E").Rows(0).Item("AID")
    '        'End If
    '        'If CAmt = 0 And BAmt = 0 Then
    '        '    Return "ငွေ Amount များ သုည ဖြစ်နေသည်။ ပြောင်းမရပါ။"
    '        'Else
    '        If toChange = "CASH" Then
    '            'M_ = "Update TblBalance Set OutAmt = OutAmt + '" & BAmt &
    '            '    "',OutAmt_b = '0',bankName = '' Where AID = '" &
    '            '   AID_ & "' and rKey = '" & RegKey & "';"
    '        Else
    '            With FrmRefundCashBank
    '                .ShowDialog()
    '                BName = .cboBankName.Text
    '            End With
    '            'M_ = "Update TblBalance Set OutAmt_b = OutAmt_b + '" & CAmt &
    '            '   "',OutAmt = '0',bankName = N'" & BName & "' Where AID = '" &
    '            '  AID_ & "' and rKey = '" & RegKey & "';"
    '        End If

    '        '    M_ = M_ & "INSERT INTO TblLog (Action,Usr,rKey,Remark) values (N'CASH / BANK ပြောင်းခြင်း',N'" & RegAcNo & "','" & RegKey &
    '        '        "',N'Vou. " & VNo & ", Cash Amount၊ " & CAmt & ", Bank Amount၊ " & BAmt & "," & toChange & " သို့ပြောင်းခြင်း');"

    '        '    If M_ <> "" Then
    '        '        If CreateTBL(M_) = True Then
    '        '            If toChange = "CASH" Then
    '        '                DgvVr.CurrentRow.Cells(8).Value = "CASH"
    '        '            Else
    '        '                DgvVr.CurrentRow.Cells(8).Value = BName
    '        '            End If

    '        '            Return "Change Complete!"
    '        '        Else
    '        '            Return "Error!"
    '        '        End If
    '        '    Else
    '        '        Return "Error!"
    '        '    End If
    '        'End If
    '        Dim jsonObjectnew As New JObject()

    '        jsonObjectnew("Vno") = v1
    '        jsonObjectnew("toChange") = toChange
    '        jsonObjectnew("BName") = BName
    '        jsonObjectnew("RegAcNo") = RegAcNo
    '        jsonObjectnew("RegKey") = RegKey
    '        Dim jsonToSendnew As String = jsonObjectnew.ToString()
    '        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/BankCashChange", jsonToSendnew)
    '        If responseDictnew.ContainsKey("message") Then

    '            If responseDictnew("std") = 0 Then
    '                If toChange = "CASH" Then
    '                    DgvVr.CurrentRow.Cells(8).Value = "CASH"
    '                Else
    '                    DgvVr.CurrentRow.Cells(8).Value = BName
    '                End If
    '            End If
    '            Return responseDictnew("message").ToString()
    '        End If
    '    Catch ex As Exception
    '        Return ("Error: " & ex.Message)
    '    End Try
    'End Function
    Private Sub ChangeCashier()
        MenuStrip1.Hide()
        If P_p_EdStaff = 0 Then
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
            Dim d2 As Integer = MessageBox.Show("ဝန်ထမ်း အမည်ပြင်မည်?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim Sq As String = " Where rKey = '" & RegKey & "'"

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
    'Public Function CashierChange(ByVal v1 As String) As String
    '    Try
    '        'Dim M_ As String = ""
    '        Dim CName As String = ""
    '        'Dim AID_ As Integer = 0
    '        'Dim da As SqlDataAdapter
    '        'Dim ds As New DataSet
    '        'Dim Sq_ As String = "Select Top(1) Staff,AID,VNo from TblPurchase As S " & v1 & " and isReturn = 0"
    '        'Dim VNo As String = ""
    '        'da = New SqlDataAdapter(Sq_, conn)
    '        'da.Fill(ds, "E")

    '        'If ds.Tables("E").Rows().Count > 0 Then
    '        '    CName = ds.Tables("E").Rows(0).Item("Staff").ToString
    '        '    VNo = ds.Tables("E").Rows(0).Item("VNo").ToString
    '        '    AID_ = ds.Tables("E").Rows(0).Item("AID")
    '        'End If

    '        With FrmChangeStaffGetName
    '            .ShowDialog()
    '            CName = .cboBankName.Text
    '        End With
    '        'M_ = "Update TblPurchase Set Staff = N'" & CName & "' Where VNo = N'" &
    '        '          VNo & "' and rKey = '" & RegKey & "';"
    '        'M_ = M_ & "INSERT INTO TblLog (Action,Usr,rKey,Remark) values (N'ဝန်ထမ်းအမည်ပြောင်းခြင်း',N'" & RegAcNo & "','" & RegKey &
    '        '        "',N'Vou. " & VNo & ", " & CName & " သို့ပြောင်းခြင်း');" '& CName & " သို့ပြောင်းခြင်း'

    '        'If M_ <> "" Then
    '        '    If CreateTBL(M_) = True Then
    '        '        DgvVr.CurrentRow.Cells(9).Value = CName
    '        '        Return "Change Complete!"
    '        '    Else
    '        '        Return "Error!"
    '        '    End If
    '        'Else
    '        '    Return "Error!"
    '        'End If
    '        Dim jsonObjectnew As New JObject()
    '        jsonObjectnew("Vno") = v1
    '        jsonObjectnew("CName") = CName
    '        jsonObjectnew("RegAcNo") = RegAcNo
    '        jsonObjectnew("RegKey") = RegKey
    '        Dim jsonToSendnew As String = jsonObjectnew.ToString()
    '        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/ChangeCashier", jsonToSendnew)
    '        If responseDictnew.ContainsKey("message") Then
    '            If responseDictnew("std") = 0 Then
    '                DgvVr.CurrentRow.Cells(9).Value = CName
    '            End If
    '            Return responseDictnew("message").ToString()
    '        End If
    '    Catch ex As Exception
    '        Return ("Error: " & ex.Message)
    '    End Try
    'End Function
    Private Sub ChangeSalePrice()
        MenuStrip1.Hide()
        Try
            Dim gDate As String = Dgv_Refund.CurrentRow.Cells(19).Value.ToString
            Dim dateFormat As String = "dd/MM/yyyy"
            Dim convertedDate As DateTime = DateTime.ParseExact(gDate, dateFormat, System.Globalization.CultureInfo.InvariantCulture)
            If convertedDate <> Today.Date Then
                MsgBox("တနေ့တာအတွင်း ကျော်လွန်၍ ပြင်မရပါ။")
                Exit Sub
            End If
            Dim ed_SRate As Double = 0
            Dim d2 As Integer = MessageBox.Show("ဝယ်ဈေး ပြင်မည်။", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim o_SRate As Double = Dgv_Refund.CurrentRow.Cells(4).Value 'Dis နုတ်ပြီးသား
                With FrmChangeSalePrice
                    .txtPrice.Text = o_SRate
                    .ShowDialog()
                    ed_SRate = ChangeNumber(.txtPrice.Text)
                End With
                With Dgv_Refund.CurrentRow
                    rtnType = "ဝယ်ဈေးပြင်ခြင်း"
                    .Cells(4).Value = ed_SRate
                    .Cells(15).Value = "1"
                    btnOk.Visible = True
                    RePrint = 2
                End With
            End If
        Catch ex As Exception
            MsgBox("error! " & ex.Message)
        End Try

    End Sub
    Public Sub LoadIni()
        CtrlAdd()
        rtnType = ""
        Button3.Visible = False
        Button2.Visible = False
        btnOk.Visible = False

        DgV_(DgvVr)
        DgV_(DgvRefund)

        RePrint = 0
        Dgv_Refund.Visible = True

        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Clear()
        'MenuStrip1.Items.Add("ဘောက်ချာပြန်ထုတ်ရန်", Nothing, New EventHandler(AddressOf Dele))
        MenuStrip1.Items.Add("အဝယ်ပြန်ပို့ရန်", Nothing, New EventHandler(AddressOf SRtn)) 'IMEI များ အဝယ် ပြန်ပို့ အတွက် ကျန်
        MenuStrip1.Items.Add("CASH / BANK ပြင်ရန်", Nothing, New EventHandler(AddressOf ChangeCashBank))
        MenuStrip1.Items.Add("ဝန်ထမ်းအမည်ပြောင်းထည့်ရန်", Nothing, New EventHandler(AddressOf ChangeCashier))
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

        MenuStrip2.Font = Ft11
        MenuStrip2.ForeColor = Color.White
        MenuStrip2.Items.Clear()
        MenuStrip2.Items.Add("အရေအတွက်ပြင်ရန်", Nothing, New EventHandler(AddressOf EditQty))
        MenuStrip2.Items.Add("အဝယ်ဖျက်ရန်", Nothing, New EventHandler(AddressOf DelQty))
        MenuStrip2.Items.Add("ဝယ်ဈေးပြင်ရန်", Nothing, New EventHandler(AddressOf ChangeSalePrice))
        If is_ExpiredUsed = True Then MenuStrip2.Items.Add("Expired Date ပြင်ရန်", Nothing, New EventHandler(AddressOf EditExpDate))
        MenuStrip2.Hide()
    End Sub
    Public Sub CtrlAdd()
        AddCtrlStd = True
        Dgv_Refund = Me.DgvRefund
        btnOk = Me.Button2
        AddHandler DgvRefund.MouseClick, AddressOf Dgv_MouseClick
        AddHandler btnOk.Click, AddressOf Button2_Click
        AddHandler Dgv_Refund.CellContentClick, AddressOf Dgv_Refund_CellContentClick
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
    Private Sub UC_P2_Leave(sender As Object, e As EventArgs) Handles Me.Leave
        If AddCtrlStd = True Then
            CtrlRemove()
        End If
    End Sub
    Public Sub CtrlRemove()
        AddCtrlStd = False
        RemoveHandler DgvRefund.MouseClick, AddressOf Dgv_MouseClick
        RemoveHandler btnOk.Click, AddressOf Button2_Click
        RemoveHandler Dgv_Refund.CellContentClick, AddressOf Dgv_Refund_CellContentClick

        Dgv_Refund.Controls.Clear()
        btnOk.Controls.Clear()
    End Sub
    Private Sub Dgv_Refund_CellContentClick(sender As System.Object, e As DataGridViewCellEventArgs)
        Dim senderGrid = DirectCast(sender, DataGridView)
        If TypeOf senderGrid.Columns(e.ColumnIndex) Is DataGridViewButtonColumn AndAlso
        e.RowIndex >= 0 Then
            Dim imei_ As String = Dgv_Refund.CurrentRow.Cells(21).Value.ToString
            Try
                Dim b_ As String = Dgv_Refund.CurrentRow.Cells(8).Value.ToString
                Dim s_ As String = Dgv_Refund.CurrentRow.Cells(9).Value.ToString
                Dim q_ As String = Dgv_Refund.CurrentRow.Cells(16).Value.ToString

                If e.ColumnIndex = 21 Then
                    If imei_ = "None" Then
                        MsgBox("IMEI ဖြင့် အဝယ်သွင်းထားခြင်းမရှိပါ။")
                    Else
                        ImeiClick(b_, s_, q_)
                    End If
                End If
            Catch ex As Exception
                MsgBox("error: " & ex.Message)
            End Try
        End If
    End Sub
    Public Sub ImeiClick(ByVal bar_ As String, ByVal S_ As String, ByVal pQty As String)
        Try
            Dim imei_ As String = ""
            'Dim dt As DataTable
            'Dim Vno As String = lblVrNo.Text.Replace("/", "^")
            'dt = Api_DtTable("http://" & ApiUrl & "/api/Purchase/ImeiClick_Return/" & DbName & "/" & RegKey & "/" & bar_.Replace("/", "^") & "/" & S_.Replace("/", "^") & "/" & Vno)
            'Dim qy As String = "Select IMEI From TblPurchaseIMEI Where rKey = '" & RegKey & "' and Barcode = N'" & bar_ & "' and Store = N'" & S_ & "' and VNo = N'" & lblVrNo.Text & "' and isReturn = '0'"
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("VNo") = lblVrNo.Text
            jsonObject("bar_") = bar_
            jsonObject("S_") = S_
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Purchase/ImeiClick_Return_2", jsonToSend)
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
            With FrmPurchaseIMEI
                .isEditType = 2
                .lblQty.Text = "Qty: " & pQty
                .PurchasedIMEI = ""
                .PurchasedIMEI = imei_
                .ShowDialog()
                Dgv_Refund.CurrentRow.Cells(23).Value = .PRtnIMEI
                Dgv_Refund.CurrentRow.Cells(24).Value = .PurchasedIMEI
            End With
        Catch ex As Exception
            MsgBox("error: " & ex.Message)
        End Try
    End Sub
    Private Sub EditExpDate()
        MenuStrip1.Hide()
        Try
            Dim d2 As Integer = MessageBox.Show("Expired Date ပြင်မည်?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim expDate As String = Dgv_Refund.CurrentRow.Cells(18).Value.ToString
                Dim isD As Boolean = isDateExp(expDate)
                If isD = False Then
                    MsgBox("Invalid expire date!")
                    Exit Sub
                End If
                Dim pQty As Double = ChangeNumber(Dgv_Refund.CurrentRow.Cells(16).Value.ToString) 'Purchase Qty
                If pQty > 0 Then 'Qty > 0 And
                    With FrmPurchaseEditExpire
                        rtnType = "Expired Date ပြင်ခြင်း"
                        .txtStockQty.Text = Dgv_Refund.CurrentRow.Cells(20).Value
                        .txtOrgExpDate.Text = Dgv_Refund.CurrentRow.Cells(18).Value.ToString
                        .txtPrice.Text = Dgv_Refund.CurrentRow.Cells(4).Value
                        .AID.Text = Dgv_Refund.CurrentRow.Cells(12).Value
                        .txtSID.Text = Dgv_Refund.CurrentRow.Cells(8).Value
                        .txtStore.Text = Dgv_Refund.CurrentRow.Cells(9).Value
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
        MenuStrip2.Hide()
        Try
            Dim d2 As Integer = MessageBox.Show("အဝယ် အရေအတွက်ပြင်မည်?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim Qty As Double = ChangeNumber(Dgv_Refund.CurrentRow.Cells(2).Value.ToString) ' ChangeNumber(Dgv_Refund.CurrentRow.Cells(16).Value.ToString) -
                If Qty > 0 Then
                    With FrmPurchaseEdit
                        rtnType = "အဝယ်အရေအတွက်ပြင်ခြင်း"
                        .txtQty.Text = Dgv_Refund.CurrentRow.Cells(2).Value
                        .txtPOrgQty.Text = Dgv_Refund.CurrentRow.Cells(2).Value
                        .txtPOQty.Text = Dgv_Refund.CurrentRow.Cells(16).Value
                        .txtBarcode.Text = Dgv_Refund.CurrentRow.Cells(8).Value.ToString
                        .txtStockQty.Text = Dgv_Refund.CurrentRow.Cells(20).Value
                        RePrint = 2
                        .ShowDialog()
                    End With
                Else
                    MsgBox("အဝယ်ပြန်ပို့ပြီးဖြစ်ပါတယ်။ အရေအတွက် ပြင်မရပါ!")
                End If
            End If
        Catch ex As Exception
            MsgBox("Ex: " & ex.Message)
        End Try
    End Sub
    Private Sub DelQty()
        MenuStrip2.Hide()
        Try
            Dim Qty As Double = ChangeNumber(Dgv_Refund.CurrentRow.Cells(2).Value.ToString) ' - ChangeNumber(Dgv_Refund.CurrentRow.Cells(16).Value.ToString)
            If Qty > 0 Then
                Dim d2 As Integer = MessageBox.Show("အဝယ် ဖျက်မည်?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                If d2 = 6 Then
                    With Dgv_Refund.CurrentRow
                        rtnType = "အဝယ်ဖျက်ခြင်း"
                        .Cells(2).Value = 0
                        .Cells(15).Value = "1"
                        .Cells(23).Value = "All"
                        RePrint = 2
                        btnOk.Visible = True
                    End With
                End If
            Else
                MsgBox("အဝယ်ပြန်ပို့ ပြီးဖြစ်ပါတယ်။")
            End If
        Catch ex As Exception
            MsgBox("Ex: " & ex.Message)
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
                        MenuStrip1.Location = New Point(e.X, e.Y + 100)
                        MenuStrip1.Show()
                    End If
                End If
            End If
            '     End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub MenuStrip2_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip2.MouseLeave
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

    ''        Dim Sq_ As String = " Where S.IDate  Between '" & dt1 & "' and '" & dt2 & "' and S.rKey = '" & RegKey & "'"
    ''        If Store <> "" Then Sq_ = Sq_ & " and S.Store = N'" & Store & "'"
    ''        If VrNo <> "" Then Sq_ = Sq_ & " and S.VNo = N'" & VrNo & "'"
    ''        If cboCustomer.Text <> "" Then Sq_ = Sq_ & " and S.SID = (Select Top(1) AID From TblSProfile Where SName = N'" & cboCustomer.Text & "' and rKey = '" & RegKey & "')"

    ''        Dim tQry As String = "ROUND(SUM(Qty * Price), 2) AS Total,"

    ''        Dim dt As DataTable


    ''        Dim pmz As String = "SELECT CONVERT(varchar, MIN(S.IDate), 103) AS IDate,
    ''    MAX(S.UName) AS UName,COALESCE(MAX(CASE WHEN B.InAmt_b > 0 THEN B.bankName END), 'CASH') AS bankName,
    ''    ISNULL(MAX(P.SName),'') AS CName,MAX(S.Staff) AS Staff,ROW_NUMBER() OVER (ORDER BY MAX(S.AID) ASC) AS Row,
    ''    S.VNo,SUM(S.Qty) AS Qty," & tQry & "CASE WHEN MAX(S.FPrice) > 0 THEN N'" & Std_Currency &
    ''    "' ELSE 'Ks' END AS CSign,MAX(S.AID) AS MaxAID FROM TblPurchase AS S LEFT JOIN TblBalance AS B " &
    ''    " ON B.VNo = S.VNo AND B.rKey = S.rKey LEFT JOIN TblSProfile AS P ON P.AID = S.SID AND P.rKey = S.rKey" & Sq_ &
    ''"   AND S.Qty <> 0 AND S.isFOC = 0 GROUP BY S.VNo ORDER BY MaxAID ASC;"
    'Dim da As SqlDataAdapter
    'Dim ds As New DataSet
    'da = New SqlDataAdapter(pmz, conn)
    'da.Fill(ds, "E")
    'dt = ds.Tables("E")

    Private Sub FindVrNo()

        Dim VrNo As String = txtVrNo.Text
        Dim Store As String = cboStation.Text
        'Dim dt As DataTable
        Dim dts As String = txtSDate.Value.ToString("yyyy-MM-dd")
        Dim dte As String = txtEDate.Value.ToString("yyyy-MM-dd")
        Dim vrNoParam As String = If(String.IsNullOrWhiteSpace(VrNo), "NULL", VrNo)
        Dim Std_CurrencyParam As String = If(String.IsNullOrWhiteSpace(Std_Currency), "NULL", Std_Currency)
        Dim customerParam As String = If(String.IsNullOrWhiteSpace(cboCustomer.Text), "NULL", cboCustomer.Text)
        'dt = Api_DtTable("http://" & ApiUrl & "/api/Purchase/FindVrNo/" & DbName & "/" & Store & "/" & vrNoParam & "/" & customerParam & "/" & RegKey & "/" & dts & "/" & dte & "/" & Std_CurrencyParam)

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
        Dim api As ApiResult = PostJsonToApi_DT("Purchase/FindVrNo_2", jsonToSend)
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

                Rpt_Print_Label = "အဝယ်ဘောက်ချာ Find Data"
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

    'Private Function PayUpd(ByVal r_Amt As Double) As String
    '    Dim rtn As String = ""

    '    For i As Integer = 0 To Dgv_Refund.Rows.Count - 3
    '        With Dgv_Refund.Rows(i)
    '            If .Cells(15).Value = "1" Then
    '                Dim AID As Integer = .Cells(19).Value
    '                Dim csh As Double = .Cells(21).Value
    '                Dim bnk As Double = .Cells(22).Value
    '                Dim crd As Double = .Cells(23).Value
    '                If crd > 0 Or csh > 0 Or bnk > 0 Then
    '                    'If crd <= 0 And csh <= 0 And bnk <= 0 Then
    '                    '    Return rtn
    '                    'End If
    '                    If r_Amt <= 0 Then Return ""
    '                    Dim remain As Double = r_Amt
    '                    If crd > 0 Then
    '                        If remain <= crd Then
    '                            rtn = rtn & "CashAmt =CashAmt -  '" & remain & "'"
    '                            Return "UPDATE TblPurchase SET " & rtn & " WHERE AID = '" & AID & "' and rKey = '" & RegKey & "';"
    '                        Else
    '                            remain = remain - crd
    '                            rtn = rtn & "CashAmt =  '0',"
    '                        End If
    '                    End If
    '                    'SELECT TOP (200) AID,IDate,VNo,Barcode,StockName,Catg,Qty,Price,Store,SID,rKey,Remark,AVrID,UName,FPrice,
    '                    'CrAID, CrRate,RQty,RDate,RQtyRcd,RDateRcd,CashType,ExpDate,Ch_sup,rRemark,bankName,CashAmt,BankAmt
    '                    'From TblPurchase
    '                    If csh > 0 Then
    '                        If remain <= csh Then
    '                            rtn = rtn & "CashAmt =CashAmt -  '" & remain & "',"
    '                            If rtn.Substring(rtn.Length - 1, 1) = "," Then
    '                                rtn = rtn.Substring(0, rtn.Length - 1)
    '                            End If
    '                            Return "UPDATE TblPurchase SET " & rtn & " WHERE AID = '" & AID & "' and rKey = '" & RegKey & "';"
    '                        Else
    '                            remain = remain - csh
    '                            rtn = rtn & "CashAmt =  '0',"
    '                        End If
    '                    End If
    '                    If bnk > 0 Then
    '                        If remain <= bnk Then
    '                            rtn = rtn & "BankAmt =BankAmt -  '" & remain & "',"
    '                            If rtn.Substring(rtn.Length - 1, 1) = "," Then
    '                                rtn = rtn.Substring(0, rtn.Length - 1)
    '                            End If
    '                            Return "UPDATE TblPurchase SET " & rtn & " WHERE AID = '" & AID & "' and rKey = '" & RegKey & "';"
    '                        Else
    '                            remain = remain - bnk
    '                            rtn = rtn & "BankAmt =  '0'"
    '                        End If
    '                    End If

    '                    If rtn.Substring(rtn.Length - 1, 1) = "," Then
    '                        rtn = rtn.Substring(0, rtn.Length - 1)
    '                    End If
    '                    Return "UPDATE TblPurchase SET " & rtn & " WHERE AID = '" & AID & "' and rKey = '" & RegKey & "';"
    '                    Exit Function
    '                End If
    '            End If
    '        End With
    '    Next
    '    Return ""
    'End Function
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        'If ChkDelVr() = True Then
        With FrmSetRntRmk
            .ShowDialog()
            RePrint = 2
            For i As Integer = 0 To Dgv_Refund.Rows.Count - 1
                With Dgv_Refund.Rows(i)
                    .Cells(2).Value = 0
                    .Cells(15).Value = "1"
                    .Cells(23).Value = "All"
                End With
            Next
            rtnType = " အဝယ်ဘောက်ချာတစ်စောင် လုံးဖျက်ခြင်း"
            Edit_Purchaseing(.txtRmk.Text)
        End With
        'End If
    End Sub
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
    'New Adding

    '####
    'Dim a_ As String = "StockName"
    'If is_PurchaseFocUsed Then
    '    a_ = "(StockName + (Case When isFOC = 1 Then ' #(FOC)' else '' END)) as StockName"
    'End If

    'Dim da As SqlDataAdapter
    'Dim ds As New DataSet
    'Dim CSign As String = ",'' as CSign"
    'Dim isCurrencyPurchase As String = ",'0' as isCurrencyPurchase"
    'Dim Rate As String = "Price"
    'If Std_Currency <> "" Then
    '    CSign = ",CASE WHEN FPrice > 0 THEN N'" & Std_Currency & "' ELSE 'Ks' END as CSign"
    '    isCurrencyPurchase = ",CASE WHEN FPrice > 0 THEN '1' ELSE '0' END as isCurrencyPurchase"
    '    Rate = "(CASE WHEN FPrice > 0 THEN FPrice ELSE Price END)"
    'End If
    'Dim imei As String = ",'' as IMEI"
    'If is_ImeiUsed = True Then
    '    imei = ",Case When (Select Count(IMEI) From TblPurchaseIMEI as i Where i.Barcode = S.Barcode and rKey = '" & RegKey &
    '        "' and i.Store = S.Store) > 0  THEN 'IMEI'  Else 'None' END as IMEI,'' as del_IMEI,'' as Org_IMEI"
    'End If
    'Dim f_ As String = ",CASE WHEN isFOC = 1 THEN (Qty * " & Rate & ") ELSE 0 END as FOC"
    'Dim rQty As String = ",(Qty - ISNULL((Select Sum(ISNULL(RQty,0)) From TblPurchase As J " & v1 & " and j.Barcode = S.Barcode and isReturn = '1' and J.Store = S.Store Group By J.Barcode,J.Store),0)) As Qty," &
    '    "(Qty - ISNULL((Select Sum(ISNULL(RQty,0)) From TblPurchase As J " & v1 & " and j.Barcode = S.Barcode and isReturn = '1' and J.Store = S.Store Group By J.Barcode,J.Store),0)) As OrgQty"
    'Dim StkQty As String = ",(Select top(1) (Qty) From TblStock As D Where D.Barcode = S.Barcode and rKey = '" & RegKey & "' and D.Store = S.Store) As StockQty"
    'Dim cName As String = ",ISNULL((Select Top(1) D1.SName from TblSProfile As D1 where D1.AID = S.SID and rKey = '" & RegKey & "'),'') As SName"
    'Dim qy As String = "Select   ROW_NUMBER() OVER(ORDER BY S.Barcode ASC) AS Row," & a_ + ",UName,(Qty * " & Rate & ") as Total," &
    '    "VNo,Barcode,Store,SID,AID,isCreditPurchase,'' as Edit" & CSign & imei & isCurrencyPurchase & cName & "," & Rate & " as bPrice," & Rate &
    '    " as OrgPrice,ExpDate,CONVERT(VARCHAR, IDate, 103) as IDate" & StkQty & rQty & ",isConsig,isFOC" & f_ & "  From TblPurchase as S " & v1 & " and isReturn = 0"
    'da = New SqlDataAdapter(qy, conn)
    'da.Fill(ds, "E")
    Public Function GetRefund(ByVal v1 As String) As Boolean
        Try
            'Dim dt As DataTable

            Dim Std_CurrencyParam As String = If(String.IsNullOrWhiteSpace(Std_Currency), "NULL", Std_Currency)
            'dt = Api_DtTable("http://" & ApiUrl & "/api/Purchase/GetRefund/" & DbName & "/" & Vno & "/" & RegKey & "/" & Std_CurrencyParam & "/" & is_ImeiUsed & "/" & is_PurchaseFocUsed)

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("VrNo") = v1
            jsonObject("Std_Currency") = Std_CurrencyParam
            jsonObject("is_ImeiUsed") = is_ImeiUsed
            jsonObject("is_PurchaseFocUsed") = is_PurchaseFocUsed
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Purchase/GetRefund_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Return False
            End If

            With Dgv_Refund
                .EditMode = DataGridViewEditMode.EditProgrammatically
                .DataSource = Nothing
                .Visible = True
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 26
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "StockName"
                    .Columns(2).DataPropertyName = "Qty"
                    .Columns(3).DataPropertyName = "UName"
                    .Columns(4).DataPropertyName = "bPrice"
                    .Columns(5).DataPropertyName = "Total"
                    .Columns(6).DataPropertyName = "CSign"
                    .Columns(7).DataPropertyName = "VNo"
                    .Columns(8).DataPropertyName = "Barcode"
                    .Columns(9).DataPropertyName = "Store"
                    .Columns(10).DataPropertyName = "SID"
                    .Columns(11).DataPropertyName = "SName"
                    .Columns(12).DataPropertyName = "AID"
                    .Columns(13).DataPropertyName = "isCreditPurchase"
                    .Columns(14).DataPropertyName = "isCurrencyPurchase"
                    .Columns(15).DataPropertyName = "Edit"
                    .Columns(16).DataPropertyName = "OrgQty"
                    .Columns(17).DataPropertyName = "OrgPrice"
                    .Columns(18).DataPropertyName = "ExpDate"
                    .Columns(19).DataPropertyName = "IDate"
                    .Columns(20).DataPropertyName = "StockQty"
                    .Columns(21).DataPropertyName = "IMEI"
                    .Columns(22).DataPropertyName = "isConsig"
                    .Columns(23).DataPropertyName = "del_IMEI"
                    .Columns(24).DataPropertyName = "Org_IMEI"
                    .Columns(25).DataPropertyName = "isFOC"
                    'IMEI 21
                    Dim r2 As Double = dt.Compute("SUM(Total)", "")
                    Dim r1 As Double = dt.Compute("SUM(FOC)", "")
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    'If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                    lblAmount.Text = Tp(r2 - r1)
                    lblName.Text = Dgv_Refund.Rows(0).Cells(11).Value.ToString
                    lblVrNo.Text = Dgv_Refund.Rows(0).Cells(7).Value.ToString
                    .Columns(21).Visible = is_ImeiUsed
                    .Columns(25).Visible = False

                    Rpt_Print_Label = "အဝယ်ဘောက်ချာ (" & v1 & ")"
                    Rpt_Print_Dgv = Dgv_Refund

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
    Public Sub EditQtyPurchase(ByVal Qt As Double) ', ByVal peStd As Integer)
        With Dgv_Refund.CurrentRow
            .Cells(2).Value = Qt
            .Cells(15).Value = "1"
            Button2.Visible = True
            btnOk.Visible = True
            'Button2.Enabled = False
        End With
    End Sub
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
                    For i As Integer = 0 To Dgv_Refund.Rows.Count - 1
                        With Dgv_Refund.Rows(i)
                            If .Cells(15).Value = "1" Then ' အရေအတွက်ဆိုရင် 1, ရောင်းဈေး 2, Qty + Price 3
                                Dim K_BCode As String = .Cells(8).Value
                                Dim K_Store As String = .Cells(9).Value
                                Dim DefQty As Double = .Cells(16).Value - .Cells(2).Value
                                Dim AID As Integer = .Cells(12).Value
                                If K_BCode <> "" Then
                                    Dim map As New Dictionary(Of String, String)()
                                    map("K_BCode") = K_BCode.ToString
                                    map("DefQty") = Math.Round(DefQty, 5)
                                    map("K_Store") = K_Store
                                    map("RegKey") = RegKey
                                    map("AID") = AID.ToString
                                    orderListnew.Add(map)
                                    'dt.Rows.Add(K_BCode, Math.Round(DefQty, 5), K_Store, RegKey, AID, Math.Round(DefQty, 5))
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
                    'If dt.Rows.Count > 0 Then Str = CheckPRtnInQty(dt)မ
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
                Dim isCuryPurchase As Integer = Dgv_Refund.Rows(0).Cells(14).Value
                If isCuryPurchase = 0 Then
                    Edit_MMK_Purchaseing(rmk)
                Else
                    Edit_Currency_Purchaseing(rmk)
                End If
                rtnType = ""
            Else
                MsgBox("Offline mode ဖြင့် သုံးမရပါ")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Public Sub Edit_MMK_Purchaseing(ByVal rmk As String) ', ByVal DelStd_ As Boolean)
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
            Dim VrNo As String = Dgv_Refund.Rows(0).Cells(7).Value.ToString
            Dim Store As String = Dgv_Refund.Rows(0).Cells(9).Value.ToString
            Dim isCrdPurchase As Integer = Dgv_Refund.Rows(0).Cells(13).Value
            'Dim IDate As String = Dgv_Refund.Rows(0).Cells(19).Value.ToString("yyyy-MM-dd")
            'Dim dt As DateTime = DateTime.Parse(Dgv_Refund.Rows(0).Cells(19).Value.ToString())
            Dim IDate As String = Dgv_Refund.Rows(0).Cells(19).Value.ToString() 'dt.ToString("yyyy-MM-dd")

            Dim isConsign_ As Integer = Dgv_Refund.Rows(0).Cells(22).Value
            'Dim PPriceUpd_Off As String = ""

            If is_ImeiUsed Then
                For i As Integer = 0 To Dgv_Refund.Rows.Count - 1
                    With Dgv_Refund.Rows(i)
                        If .Cells(15).Value = "1" And .Cells(21).Value = "IMEI" Then
                            Dim imei() As String = .Cells(24).Value.ToString.Split("£")
                            Dim Qty As Double = .Cells(2).Value
                            If (imei.Count - 1) <> Qty Then
                                MsgBox("ဖုန်းအရေအတွက်နှင့် IMEI အရေအတွက် မတူပါ။ အမည်၊ " & .Cells(1).Value.ToString)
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

            Dim b_SAID As Integer = Dgv_Refund.Rows(0).Cells(10).Value
            'Cust pay back - TblPurchase ထဲမှာ Expire Date တစ်ခုပဲထားတယ် price တွေ သက်ရောက်မှု မရှိတော့
            For i As Integer = 0 To Dgv_Refund.Rows.Count - 1
                With Dgv_Refund.Rows(i)
                    If .Cells(15).Value = "1" Then
                        Dim DefQty As Double = .Cells(16).Value - .Cells(2).Value
                        Dim K_BPrice As Double = .Cells(4).Value
                        Dim K_OrgPrice As Double = .Cells(17).Value
                        Dim isFOc As Integer = .Cells(25).Value
                        Dim K_Bcode As String = .Cells(8).Value
                        If DefQty <> 0 Then
                            If is_ExpiredUsed = False And is_ImeiUsed And .Cells(23).Value.ToString <> "" Then
                                Dim g As String = "" ' GetDataFromApi("http://" & ApiUrl & "/api/Purchase/sp_Purchase_Return_IMEI_PreCheck/" & DbName & "/" & K_Bcode & "/" & VrNo & "/" & .Cells(23).Value.ToString & "/" & RegKey)

                                Dim jsonObject As New JObject()
                                jsonObject("RegKey") = RegKey
                                jsonObject("K_Bcode") = K_Bcode
                                jsonObject("VrNo") = VrNo
                                jsonObject("cell23") = .Cells(23).Value.ToString
                                Dim jsonToSend As String = jsonObject.ToString()
                                Dim api As ApiResult = PostJsonToApi_DT("Purchase/sp_Purchase_Return_IMEI_PreCheck_2", jsonToSend)
                                If api.Success Then
                                    g = api.val_1
                                Else
                                    MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                                    Exit Sub
                                End If

                                If g <> "" Then
                                    MsgBox("နုတ်မည့် IMEI သည် ဆိုင်လက်ကျန်တွင်မရှိပါ။ အမည်၊  " & .Cells(1).Value.ToString)
                                    Exit Sub
                                End If
                            End If
                            If isFOc = 0 Then DefAmt += DefQty * K_BPrice
                        Else
                            If isFOc = 0 Then DefAmt += .Cells(2).Value * (K_OrgPrice - K_BPrice)
                        End If
                    End If
                End With
            Next

            Dim ReFundAmt As Double = DefAmt
            If isCrdPurchase = 1 And b_SAID <> 0 Then ' API ရေးရန်
                'Dim CashAmt() As Double = GetData3valFromApi("http://" & ApiUrl & "/api/Purchase/PurchaseMMkEditing3val/" & DbName & "/" & IDate & "/" & VrNo & "/" & b_SAID & "/" & RegKey)

                Dim OutAmt As Double = 0 'CashAmt(0)
                Dim OutAmt_b As Double = 0 ' CashAmt(1)
                Dim Blc_AID As Integer = 0 'CInt(CashAmt(2))

                Dim jsonObject As New JObject()
                jsonObject("RegKey") = RegKey
                jsonObject("IDate") = IDate
                jsonObject("VrNo") = VrNo
                jsonObject("b_SAID") = b_SAID.ToString
                Dim jsonToSend As String = jsonObject.ToString()
                Dim api As ApiResult = PostJsonToApi_DT("Purchase/PurchaseMMkEditing3val_2", jsonToSend)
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
                If DefAmt < OutAmt Then
                    Blc_Upd = DefAmt
                Else
                    Blc_Upd = OutAmt
                End If
                If isPaidedBank = 0 Then
                    StrMsg = "ဒီဘောက်ချာအတွက် သွင်းထားသောငွေ၊ Cash: " & OutAmt & " ရှိသည်၊  အဝယ်ပြန်ပို့အတွက် Amount: " & Blc_Upd & " ကိုနုတ်မည် (Yes)"
                Else
                    StrMsg = "ဒီဘောက်ချာအတွက် သွင်းထားသောငွေ၊ Cash by Bank: " & OutAmt_b & " ရှိသည်၊  အဝယ်ပြန်ပို့အတွက် Amount: " & Blc_Upd & " ကိုနုတ်မည် (Yes)"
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

            'End Back
            'ဒီ နေရာက စပြီး api ရေးရမယ်
            Dim orderListnew As New List(Of Dictionary(Of String, String))()
            For i As Integer = 0 To Dgv_Refund.Rows.Count - 1
                With Dgv_Refund.Rows(i)
                    If .Cells(15).Value = "1" Then
                        Dim map As New Dictionary(Of String, String)()
                        map("DefQty") = (.Cells(16).Value - .Cells(2).Value).ToString
                        map("K_Bcode") = .Cells(8).Value.ToString()
                        map("AID") = .Cells(12).Value.ToString()
                        map("K_BPrice") = .Cells(4).Value.ToString()
                        map("expDate") = .Cells(18).Value.ToString()
                        map("Cells23") = .Cells(23).Value.ToString()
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
                    Dgv_Refund.DataSource = Nothing

                    btnOk.Visible = False
                    Button3.Visible = False
                End If
                MsgBox(responseDictnew("message").ToString())
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    'Dim ExSq As String = ""
    'For i As Integer = 0 To Dgv_Refund.Rows.Count - 1
    '    With Dgv_Refund.Rows(i)
    '        If .Cells(15).Value = "1" Then
    '            Dim DefQty As Double = .Cells(16).Value - .Cells(2).Value
    '            Dim K_Bcode As String = .Cells(8).Value
    '            Dim AID As Integer = .Cells(12).Value
    '            Dim K_BPrice As Double = .Cells(4).Value
    '            'Dim K_OrgPrice As Double = .Cells(17).Value
    '            'Dim isFOc As Integer = .Cells(25).Value

    '            If DefQty <> 0 Then
    '                ExSq = ExSq & "INSERT INTO TblPurchase (IDate,VNo,Barcode,StockName,Catg,Qty,Price,Store,SID,rKey,Remark,AVrID,UName,FPrice,CuryRate,ExpDate," &
    '                    "rRemark,bankName,SubCatg,BrdnName,isReturn,isCreditPurchase,Staff,Counter,Cashier,Device,isConsig,RQty,RDate,isFOC) SELECT Top(1) " &
    '                    "IDate,VNo,Barcode,StockName,Catg,'0' as Qty,'" & K_BPrice & "' as Price,Store,SID,rKey,Remark,AVrID,UName,'0' as FPrice,'" & Currency_Rate & "' as CuryRate,ExpDate," &
    '                    "N'" & rmk & "' as rRemark,N'" & CashBank & "' as bankName,SubCatg,BrdnName,'1' as isReturn,isCreditPurchase,N'" & Selected_SalePerson &
    '                    "' as Staff,Counter,Cashier,'Pc' as Device,isConsig,'" & DefQty & "' as RQty,'" & LoginDate &
    '                    "' as RDate,isFOC FROM TblPurchase  WHERE AID = N'" & AID & "' and rKey = '" & RegKey & "';"

    '                ExSq = ExSq & "Update TblStock Set Qty = Round(Qty - '" & DefQty & "',5) Where StockName = N'" & K_Bcode &
    '                    "' and  Store = N'" & Store & "' and rKey = '" & RegKey & "';"

    '                If isConsign_ = 1 Then
    '                    ExSq = ExSq & "Update TblPurchase Set ConQty = ConQty + '" & DefQty & "',ConPaidQty = ConPaidQty + '" & DefQty &
    '                        "' WHERE AID = N'" & AID & "' and rKey = '" & RegKey & "';"
    '                End If

    '                Dim expDate As String = .Cells(18).Value.ToString
    '                Dim isD As Boolean = isDateExp(expDate)
    '                If isD And is_ExpiredUsed Then
    '                    dt_Exp.Rows.Add(K_Bcode, DefQty, LoginStore, RegKey, expDate)
    '                ElseIf is_ImeiUsed And .Cells(23).Value.ToString <> "" Then
    '                    'New
    '                    Dim dt As DataTable
    '                    Dim Vno As String = ConvertandSplit(lblVrNo.Text)
    '                    dt = Api_DtTable("http://" & ApiUrl & "/api/Purchase/ImeiClick_Return/" & RegKey & "/" & K_Bcode & "/" & LoginStore & "/" & Vno)
    '                    If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
    '                        dt_IMEI.Rows.Add(K_Bcode, VrNo, .Cells(23).Value.ToString, RegKey)
    '                    End If
    '                End If

    '            Else
    '                ExSq = ExSq & "Update TblPurchase set Price = '" & K_BPrice & "' WHERE AID = N'" & AID & "' and rKey = '" & RegKey & "';"
    '            End If
    '        End If
    '    End With
    'Next

    'If ReFundAmt > 0 Then
    '    Dim Abt As String = "ကုန်ဝယ် ဘောက်ချာ " & VrNo & " အတွက် ပြန်အမ်းငွေ ရရှိခြင်း"
    '    If ReFundAmt > 0 Then
    '        If CashBank = "CASH" Then 'လက်ငင်း အရောင်း customer ကို ငွေပြန်ပေး cash / bank , အကြွေးဖြစ်ခဲ့ရင် ငွေပြန်မပေး or ငွေပြန်ပေး cash / bank
    '            Dim O_ As String = "INSERT INTO TblBalance (VNo,InAmt,SAID,Abt,Store,Type,rKey,bankName,CashAccount,isCrdPurchase) values ("
    '            O_ = O_ & "N'" & VrNo & "','" & ReFundAmt & "','" & b_SAID & "',N'" & Abt & "',N'" & LoginStore & "','PRA','" & RegKey & "',N'" & CashBank &
    '                    "',N'" & LoginCashAccount & "','" & isCrdPurchase & "');"
    '        Else
    '            Dim O_ As String = "INSERT INTO TblBalance (VNo,InAmt_b,CAID,Abt,Store,Type,rKey,bankName,CashAccount,isCrdPurchase) values ("
    '            O_ = O_ & "N'" & VrNo & "','" & ReFundAmt & "','" & b_SAID & "',N'" & Abt & "',N'" & LoginStore & "','PRA','" & RegKey & "',N'" & CashBank &
    '                    "',N'" & LoginCashAccount & "','" & isCrdPurchase & "');"
    '        End If
    '    End If
    'End If

    'ExSq = ExSq & "INSERT INTO TblLog (Action,Usr,rKey,Remark) values (N'အဝယ်ပြန်ပို့',N'" & RegAcNo & "','" & RegKey &
    '    "',N'ဘောက်ချာနံပါတ်၊ " & VrNo & ", မှတ်ချက်၊ " & rmk & "');"

    'If ExSq <> "" Then
    '    Dim sale_Exp As Integer = 0
    '    If dt_Exp.Rows.Count > 0 Then
    '        sale_Exp = 1
    '    End If

    '    Dim p_imei As Integer = 0
    '    If dt_IMEI.Rows.Count > 0 Then
    '        p_imei = 1
    '    End If
    '    Dim std As String = CheckPRtnExpireReduce(ExSq, dt_Exp, sale_Exp, dt_IMEI, p_imei)
    '    If std = "Success" Then
    '        Try
    '            DgvVr.Rows.Remove(DgvVr.CurrentRow)
    '        Catch ex As Exception
    '            DgvVr.Rows.Clear()
    '        End Try

    '        Dgv_Refund.DataSource = Nothing
    '        MsgBox("အဝယ်ပြန်ပို့ ပြီးပါပြီ။")
    '        btnOk.Visible = False
    '        Button3.Visible = False
    '    Else
    '        MsgBox(std)
    '    End If
    'End If

    Public Sub Edit_Currency_Purchaseing(ByVal rmk As String)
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
            Dim VrNo As String = Dgv_Refund.Rows(0).Cells(7).Value.ToString
            Dim Store As String = Dgv_Refund.Rows(0).Cells(9).Value.ToString
            Dim isCrdPurchase As Integer = Dgv_Refund.Rows(0).Cells(13).Value
            'Dim IDate As String = Dgv_Refund.Rows(0).Cells(19).Value.ToString("yyyy-MM-dd")
            'Dim dt As DateTime = DateTime.Parse(Dgv_Refund.Rows(0).Cells(19).Value.ToString())
            Dim IDate As String = Dgv_Refund.Rows(0).Cells(19).Value.ToString() ' dt.ToString("yyyy-MM-dd")
            Dim isConsign_ As Integer = Dgv_Refund.Rows(0).Cells(22).Value
            '---Pre Calculating
            If is_ImeiUsed Then
                For i As Integer = 0 To Dgv_Refund.Rows.Count - 1
                    With Dgv_Refund.Rows(i)
                        If .Cells(15).Value = "1" And .Cells(21).Value = "IMEI" Then
                            Dim imei() As String = .Cells(24).Value.ToString.Split("£")
                            Dim Qty As Double = .Cells(2).Value
                            If (imei.Count - 1) <> Qty Then
                                MsgBox("ဖုန်းအရေအတွက်နှင့် IMEI အရေအတွက် မတူပါ။ အမည်၊ " & .Cells(1).Value.ToString)
                                Exit Sub
                            End If
                        End If
                    End With
                Next
            End If

            For i As Integer = 0 To Dgv_Refund.Rows.Count - 1
                With Dgv_Refund.Rows(i)
                    If .Cells(15).Value = "1" Then

                        Dim DefQty As Double = .Cells(16).Value - .Cells(2).Value
                        Dim K_Bcode As String = .Cells(8).Value
                        'Dim AID As Integer = .Cells(12).Value
                        Dim K_BPrice As Double = .Cells(4).Value
                        Dim K_OrgPrice As Double = .Cells(17).Value
                        Dim isFOc As Integer = .Cells(25).Value

                        If DefQty <> 0 Then
                            If is_ExpiredUsed = False And is_ImeiUsed And .Cells(23).Value.ToString <> "" Then
                                Dim g As String = "" 'GetDataFromApi("http://" & ApiUrl & "/api/Purchase/sp_Purchase_Return_IMEI_PreCheck/" & DbName & "/" & K_Bcode & "/" & VrNo & "/" & .Cells(23).Value.ToString & "/" & RegKey)
                                Dim jsonObject As New JObject()
                                jsonObject("RegKey") = RegKey
                                jsonObject("K_Bcode") = K_Bcode
                                jsonObject("VrNo") = VrNo
                                jsonObject("cell23") = .Cells(23).Value.ToString
                                Dim jsonToSend As String = jsonObject.ToString()
                                Dim api As ApiResult = PostJsonToApi_DT("Purchase/sp_Purchase_Return_IMEI_PreCheck_2", jsonToSend)
                                If api.Success Then
                                    g = api.val_1
                                Else
                                    MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                                    Exit Sub
                                End If

                                If g <> "" Then
                                    MsgBox("နုတ်မည့် IMEI သည် ဆိုင်လက်ကျန်တွင်မရှိပါ။ အမည်၊  " & .Cells(1).Value.ToString)
                                    Exit Sub
                                End If
                            End If
                            If isFOc = 0 Then DefAmtF += DefQty * K_BPrice
                        Else
                            If isFOc = 0 Then DefAmtF += .Cells(2).Value * (K_OrgPrice - K_BPrice)
                        End If
                    End If
                End With
            Next

            Dim ReFundAmt As Double = DefAmtF
            Dim b_SAID As Integer = Dgv_Refund.Rows(0).Cells(10).Value
            If isCrdPurchase = 1 And b_SAID <> 0 Then
                If ExSq <> "" Then
                    'Dim CashAmt() As Double = GetData3valFromApi("http://" & ApiUrl & "/api/Purchase/PurchaseCurrencyEditing3val/" & DbName & "/" & IDate & "/" & VrNo & "/" & b_SAID & "/" & RegKey)
                    Dim OutAmt As Double = 0 'CashAmt(0)
                    Dim Blc_AID As Integer = 0 ' CInt(CashAmt(2))

                    Dim jsonObject As New JObject()
                    jsonObject("RegKey") = RegKey
                    jsonObject("IDate") = IDate
                    jsonObject("VrNo") = VrNo
                    jsonObject("b_SAID") = b_SAID.ToString
                    Dim jsonToSend As String = jsonObject.ToString()
                    Dim api As ApiResult = PostJsonToApi_DT("Purchase/PurchaseCurrencyEditing3val_2", jsonToSend)
                    If api.Success Then
                        OutAmt = ChangeNumber(api.val_1)
                        'OutAmt_b = ChangeNumber(api.val_2)
                        Blc_AID = CInt(ChangeNumber(api.val_3))
                    Else
                        MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                        Exit Sub
                    End If
                    'အဝယ် currency bank ဖြင့် ဝယ်မရ
                    Dim Blc_Upd As Double = 0
                    Dim StrMsg As String = ""
                    If DefAmtF < OutAmt Then
                        Blc_Upd = DefAmtF
                    Else
                        Blc_Upd = OutAmt
                    End If
                    If Blc_Upd > 0 Then
                        Dim d2 As Integer = MessageBox.Show("ဒီဘောက်ချာအတွက် သွင်းထားသောငွေ၊ Cash: " & OutAmt & " (" & Std_Currency & ") ရှိသည်၊  အဝယ်ပြန်ပို့အတွက် Amount: " & Blc_Upd & " (" & Std_Currency & ") ကိုနုတ်မည် (Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                        If d2 = 6 Then
                            ReFundAmt = Blc_Upd
                            isCrdPurchase = 1
                        Else
                            isCrdPurchase = 0
                            ReFundAmt = 0
                        End If
                    Else
                        isCrdPurchase = 0
                        ReFundAmt = 0
                    End If
                End If
            End If
            'API စ ရေးရန်း
            '---End calculating
            Dim orderListnew As New List(Of Dictionary(Of String, String))()
            For i As Integer = 0 To Dgv_Refund.Rows.Count - 1
                With Dgv_Refund.Rows(i)
                    If .Cells(15).Value = "1" Then
                        Dim map As New Dictionary(Of String, String)()
                        map("DefQty") = (.Cells(16).Value - .Cells(2).Value).ToString
                        map("K_Bcode") = .Cells(8).Value.ToString()
                        map("AID") = .Cells(12).Value.ToString()
                        map("K_BPrice") = .Cells(4).Value.ToString()

                        map("expDate") = .Cells(18).Value.ToString()
                        map("Cells23") = .Cells(23).Value.ToString()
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
            jsonObjectnew("b_SAID") = b_SAID.ToString
            jsonObjectnew("LoginStore") = LoginStore
            jsonObjectnew("LoginCashAccount") = LoginCashAccount
            jsonObjectnew("isCrdPurchase") = isCrdPurchase.ToString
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
                    Dgv_Refund.DataSource = Nothing
                    btnOk.Visible = False
                    Button3.Visible = False
                End If
                MsgBox(responseDictnew("message").ToString())
            End If




            'For i As Integer = 0 To Dgv_Refund.Rows.Count - 1
            '    With Dgv_Refund.Rows(i)
            '        If .Cells(15).Value = "1" Then
            '            Dim DefQty As Double = .Cells(16).Value - .Cells(2).Value
            '            Dim K_Bcode As String = .Cells(8).Value
            '            Dim AID As Integer = .Cells(12).Value
            '            Dim K_BPrice As Double = .Cells(4).Value
            '            Dim K_OrgPrice As Double = .Cells(17).Value
            '            Dim isFOc As Integer = .Cells(25).Value
            '            If DefQty <> 0 Then

            '                ExSq = ExSq & "INSERT INTO TblPurchase (IDate,VNo,Barcode,StockName,Catg,Qty,Price,Store,SID,rKey,Remark,AVrID,UName,FPrice,CuryRate,ExpDate," &
            '                    "rRemark,bankName,SubCatg,BrdnName,isReturn,isCreditPurchase,Staff,Counter,Cashier,Device,isConsig,RQty,RDate,isFOC) SELECT Top(1) " &
            '                    "IDate,VNo,Barcode,StockName,Catg,'0' as Qty,'0' as Price,Store,SID,rKey,Remark,AVrID,UName,''" & K_BPrice & "' as FPrice,'" & Currency_Rate & "' as CuryRate,ExpDate," &
            '                    "N'" & rmk & "' & rRemark,N'CASH' as bankName,SubCatg,BrdnName,'1' as isReturn,isCreditPurchase,N'" & Selected_SalePerson &
            '                    "' as Staff,Counter,Cashier,'Pc' as Device,isConsig,'" & DefQty & "' as RQty,'" & LoginDate &
            '                    "' as RDate,isFOC FROM TblPurchase  WHERE AID = N'" & AID & "' and rKey = '" & RegKey & "';"

            '                ExSq = ExSq & "Update TblStock Set Qty = Round(Qty - '" & DefQty & "',5) Where StockName = N'" & K_Bcode &
            '                    "' and  Store = N'" & Store & "' and rKey = '" & RegKey & "';"

            '                If isConsign_ = 1 Then
            '                    ExSq = ExSq & "Update TblPurchase Set ConQty = ConQty + '" & DefQty & "',ConPaidQty = ConPaidQty + '" & DefQty & "' WHERE AID = N'" & AID & "' and rKey = '" & RegKey & "';"
            '                End If

            '                'Expire item အတွက် ကျန်  / အရောင်းမှာ လဲ လုပ်ရန်ကျန်
            '                Dim expDate As String = .Cells(18).Value.ToString
            '                Dim isD As Boolean = isDateExp(expDate)

            '                If isD And is_ExpiredUsed Then
            '                    dt_Exp.Rows.Add(K_Bcode, DefQty, LoginStore, RegKey, expDate)
            '                ElseIf is_ImeiUsed And .Cells(23).Value.ToString <> "" Then
            '                    'New
            '                    Dim dt As DataTable
            '                    Dim Vno As String = ConvertandSplit(lblVrNo.Text)
            '                    dt = Api_DtTable("http://" & ApiUrl & "/api/Purchase/ImeiClick_Return/" & RegKey & "/" & K_Bcode & "/" & LoginStore & "/" & Vno)
            '                    If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
            '                        dt_IMEI.Rows.Add(K_Bcode, VrNo, .Cells(23).Value.ToString, RegKey)
            '                    End If
            '                End If
            '            Else
            '                ExSq = ExSq & "Update TblPurchase set FPrice = '" & K_BPrice & "' WHERE AID = N'" & AID & "' and rKey = '" & RegKey & "';"
            '            End If
            '        End If

            '    End With
            'Next

            'If ReFundAmt > 0 Then
            '    Dim Abt As String = "ကုန်ဝယ် ဘောက်ချာ " & VrNo & " အတွက် ပြန်အမ်းငွေ ရရှိခြင်း"
            '    If ReFundAmt > 0 Then
            '        Dim O_ As String = "INSERT INTO TblBalance (VNo,InAmtC,SAID,Abt,Store,Type,rKey,bankName,CashAccount,isCrdPurchase,CuryRate) values ("
            '        O_ = O_ & "N'" & VrNo & "','" & ReFundAmt & "','" & b_SAID & "',N'" & Abt & "',N'" & LoginStore & "','PRA','" & RegKey & "',N'CASH" &
            '                    "',N'" & LoginCashAccount & "','" & isCrdPurchase & "','" & Currency_Rate & "');"
            '    End If
            'End If
            'ExSq = ExSq & "INSERT INTO TblLog (Action,Usr,rKey,Remark) values (N'အဝယ်ပြန်ပို့',N'" & RegAcNo & "','" & RegKey &
            '    "',N'ဘောက်ချာနံပါတ်၊ " & VrNo & ", မှတ်ချက်၊ " & rmk & "');"
            ''#######

            ''#########
            'If ExSq <> "" Then
            '    Dim sale_Exp As Integer = 0
            '    If dt_Exp.Rows.Count > 0 Then
            '        sale_Exp = 1
            '    End If

            '    Dim p_imei As Integer = 0
            '    If dt_IMEI.Rows.Count > 0 Then
            '        p_imei = 1
            '    End If

            '    Dim std As String = CheckPRtnExpireReduce(ExSq, dt_Exp, sale_Exp, dt_IMEI, p_imei)
            '    If std = "Success" Then
            '        Try
            '            DgvVr.Rows.Remove(DgvVr.CurrentRow)
            '        Catch ex As Exception
            '            DgvVr.Rows.Clear()
            '        End Try

            '        Dgv_Refund.DataSource = Nothing
            '        MsgBox("အဝယ်ပြန်ပို့ ပြီးပါပြီ။")
            '        btnOk.Visible = False
            '        Button3.Visible = False
            '    Else
            '        MsgBox(std)
            '    End If
            '    End If

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    'Public Function reFund_IMEI(ByVal bcode As String, ByVal vNo As String, ByVal imeiList As String) As String
    '    Dim rtm As String = ""
    '    If imeiList = "All" Then rtm = rtm & "Update TblPurchaseIMEI Set isReturn = '1' Where rKey = '" & RegKey & "' and Barcode = N'" & bcode & "' and VNo = N'" & vNo & "';"
    '    If imeiList = "All" Then
    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet
    '        Dim qy As String = "Select IMEI from TblPurchaseIMEI Where rKey = '" & RegKey & "' and Barcode = N'" & bcode & "' and VNo = N'" & vNo & "'"
    '        da = New SqlDataAdapter(qy, conn)
    '        da.Fill(ds, "F")
    '        If ds.Tables("F").Rows().Count > 0 Then
    '            For i As Integer = 0 To ds.Tables("F").Rows.Count - 1
    '                rtm = rtm & "Delete From TblStockIMEI Where rKey = '" & RegKey & "' and IMEI = N'" &
    '                    ds.Tables("F").Rows(i).Item("IMEI").ToString & "' and Barcode = N'" & bcode & "';"
    '            Next
    '        End If
    '    Else
    '        Dim IMEI() As String = imeiList.Split("£")
    '        If IMEI.Count > 0 Then
    '            For i As Integer = 0 To IMEI.Count - 2
    '                If IMEI(i).ToString <> "" Then
    '                    rtm = rtm & "Update TblPurchaseIMEI Set isReturn = '1' Where rKey = '" & RegKey & "' and Barcode = N'" & bcode & "' and VNo = N'" & vNo &
    '                        "' and IMEI = N'" & IMEI(i).ToString & "';"
    '                    rtm = rtm & "Delete From TblStockIMEI Where rKey = '" & RegKey & "' and IMEI = N'" &
    '                IMEI(i).ToString & "' and Barcode = N'" & bcode & "';"
    '                End If
    '            Next
    '        End If
    '    End If
    '    Return rtm
    'End Function

    'Public Function reFund_IMEI_PreCheck(ByVal bcode As String, ByVal vNo As String, ByVal imeiList As String) As String
    '    Dim dt As New DataTable()
    '    dt.Columns.Add("IMEI", GetType(String))
    '    dt.Columns.Add("rKey", GetType(String))

    '    If imeiList = "All" Then
    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet 'API ရေးရန်
    '        Dim qy As String = "Select IMEI from TblPurchaseIMEI Where rKey = '" & RegKey & "' and Barcode = N'" & bcode & "' and VNo = N'" & vNo & "'"
    '        da = New SqlDataAdapter(qy, conn)
    '        da.Fill(ds, "F")
    '        If ds.Tables("F").Rows().Count > 0 Then
    '            For i As Integer = 0 To ds.Tables("F").Rows.Count - 1
    '                dt.Rows.Add(ds.Tables("F").Rows(i).Item("IMEI").ToString, RegKey)
    '            Next
    '        End If
    '    Else
    '        Dim IMEI() As String = imeiList.Split("£")
    '        If IMEI.Count > 0 Then
    '            For i As Integer = 0 To IMEI.Count - 2
    '                If IMEI(i).ToString <> "" Then
    '                    dt.Rows.Add(IMEI(i).ToString, RegKey)
    '                End If
    '            Next
    '        End If
    '    End If
    '    Dim rtn As String = ""
    '    If dt.Rows.Count > 0 Then
    '        rtn = CheckPRtnIMEICheck(dt, bcode)
    '    End If
    '    Return rtn
    'End Function
    Private Function isDateExp(ByVal str As String) As Boolean
        Try
            Dim result As Date
            Return Date.TryParse(str, result)
        Catch ex As Exception
            Return False
        End Try
    End Function

    'Public Sub Edit_Currency_Purchaseing(ByVal rmk As String)
    '    Try
    '        Dim dt_Exp As New DataTable()
    '        dt_Exp.Columns.Add("Barcode", GetType(String))
    '        dt_Exp.Columns.Add("Qty", GetType(Double))
    '        dt_Exp.Columns.Add("Store", GetType(String))
    '        dt_Exp.Columns.Add("rKey", GetType(String))
    '        dt_Exp.Columns.Add("ExpDate", GetType(String))
    '        '====================
    '        Dim DefAmtF As Double = 0
    '        Dim ExSq As String = ""
    '        Dim VrNo As String = Dgv_Refund.Rows(0).Cells(7).Value.ToString
    '        Dim Store As String = Dgv_Refund.Rows(0).Cells(9).Value.ToString
    '        Dim isCrdPurchase As Integer = Dgv_Refund.Rows(0).Cells(13).Value
    '        Dim IDate As String = Dgv_Refund.Rows(0).Cells(19).Value
    '        Dim isConsign_ As Integer = Dgv_Refund.Rows(0).Cells(22).Value
    '        For i As Integer = 0 To Dgv_Refund.Rows.Count - 1
    '            With Dgv_Refund.Rows(i)
    '                If .Cells(15).Value = "1" Then
    '                    Dim DefQty As Double = .Cells(16).Value - .Cells(2).Value
    '                    Dim K_Bcode As String = .Cells(8).Value
    '                    Dim AID As Integer = .Cells(12).Value
    '                    Dim K_BPrice As Double = .Cells(4).Value
    '                    Dim K_OrgPrice As Double = .Cells(17).Value
    '                    Dim isFOc As Integer = .Cells(25).Value
    '                    If DefQty <> 0 Then
    '                        ExSq = ExSq & "INSERT INTO TblPurchase (IDate,VNo,Barcode,StockName,Catg,Qty,Price,Store,SID,rKey,Remark,AVrID,UName,FPrice,CuryRate,ExpDate," &
    '                            "rRemark,bankName,SubCatg,BrdnName,isReturn,isCreditPurchase,Staff,Counter,Cashier,Device,isConsig,RQty,RDate,isFOC) SELECT Top(1) " &
    '                            "IDate,VNo,Barcode,StockName,Catg,'0' as Qty,'0' as Price,Store,SID,rKey,Remark,AVrID,UName,''" & K_BPrice & "' as FPrice,'" & Currency_Rate & "' as CuryRate,ExpDate," &
    '                            "N'" & rmk & "' & rRemark,N'CASH' as bankName,SubCatg,BrdnName,'1' as isReturn,isCreditPurchase,N'" & Selected_SalePerson &
    '                            "' as Staff,Counter,Cashier,'Pc' as Device,isConsig,'" & DefQty & "' as RQty,'" & LoginDate &
    '                            "' as RDate,isFOC FROM TblPurchase  WHERE AID = N'" & AID & "' and rKey = '" & RegKey & "';"

    '                        ExSq = ExSq & "Update TblStock Set Qty = Round(Qty - '" & DefQty & "',5) Where StockName = N'" & K_Bcode &
    '                            "' and  Store = N'" & Store & "' and rKey = '" & RegKey & "';"

    '                        If isConsign_ = 1 Then
    '                            ExSq = ExSq & "Update TblPurchase Set ConQty = ConQty + '" & DefQty & "',ConPaidQty = ConPaidQty + '" & DefQty & "' WHERE AID = N'" & AID & "' and rKey = '" & RegKey & "';"
    '                            'ExSq = ExSq & GetPPrice(K_Bcode, DefQty, Store, K_BPrice * Currency_Rate) ' Check Function
    '                        End If
    '                        'Expire item အတွက် ကျန်  / အရောင်းမှာ လဲ လုပ်ရန်ကျန်
    '                        Dim expDate As String = .Cells(18).Value.ToString
    '                        Dim isD As Boolean = isDateExp(expDate)
    '                        If isD And is_ExpiredUsed Then
    '                            dt_Exp.Rows.Add(K_Bcode, DefQty, LoginStore, RegKey, expDate)
    '                        End If
    '                        If is_ImeiUsed And .Cells(23).Value.ToString <> "All" And .Cells(23).Value.ToString <> "" Then
    '                            'If is_ImeiUsed = 1 Then
    '                            Dim g() As String = reFund_IMEI(K_Bcode, VrNo, .Cells(23).Value.ToString)
    '                            If g(1) <> "" Then
    '                                MsgBox("နုတ်မည့် IMEI သည် ဆိုင်လက်ကျန်တွင်မရှိပါ။ အမည်၊  " & .Cells(1).Value.ToString)
    '                                Exit Sub
    '                            Else
    '                                ExSq = ExSq & g(0)
    '                            End If
    '                        End If
    '                        If isFOc = 0 Then DefAmtF += DefQty * K_BPrice
    '                    Else
    '                        ExSq = ExSq & "Update TblPurchase set FPrice = '" & K_BPrice & "' WHERE AID = N'" & AID & "' and rKey = '" & RegKey & "';"
    '                        If isFOc = 0 Then DefAmtF += .Cells(2).Value * (K_OrgPrice - K_BPrice)
    '                    End If
    '                End If

    '            End With
    '        Next

    '        Dim ReFundAmt As Double = DefAmtF
    '        Dim b_SAID As Integer = Dgv_Refund.Rows(0).Cells(10).Value
    '        If isCrdPurchase = 1 And b_SAID <> 0 Then
    '            If ExSq <> "" Then

    '                Dim CashAmt() As Double = GetString_to_Double3Val("Select Top(1) OutAmtC,'0' as OutAmtC_b,AID From TblBalance  Where IDate = '" &
    '                                                                   IDate & "' and VNo = N'" & VrNo & "' and CAID = '" & b_SAID & "' and rKey = '" & RegKey & "'")

    '                Dim OutAmt As Double = CashAmt(0)
    '                Dim Blc_AID As Integer = CInt(CashAmt(2))
    '                'အဝယ် currency bank ဖြင့် ဝယ်မရ
    '                Dim Blc_Upd As Double = 0
    '                Dim StrMsg As String = ""
    '                If DefAmtF < OutAmt Then
    '                    Blc_Upd = DefAmtF
    '                Else
    '                    Blc_Upd = OutAmt
    '                End If
    '                If Blc_Upd > 0 Then
    '                    Dim d2 As Integer = MessageBox.Show("ဒီဘောက်ချာအတွက် သွင်းထားသောငွေ၊ Cash: " & OutAmt & " (" & Std_Currency & ") ရှိသည်၊  အဝယ်ပြန်ပို့အတွက် Amount: " & Blc_Upd & " (" & Std_Currency & ") ကိုနုတ်မည် (Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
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
    '        If ReFundAmt > 0 Then
    '            Dim Abt As String = "ကုန်ဝယ် ဘောက်ချာ " & VrNo & " အတွက် ပြန်အမ်းငွေ ရရှိခြင်း"
    '            If ReFundAmt > 0 Then
    '                Dim O_ As String = "INSERT INTO TblBalance (VNo,InAmtC,SAID,Abt,Store,Type,rKey,bankName,CashAccount,isCrdPurchase,CuryRate) values ("
    '                O_ = O_ & "N'" & VrNo & "','" & ReFundAmt & "','" & b_SAID & "',N'" & Abt & "',N'" & LoginStore & "','PRA','" & RegKey & "',N'CASH" &
    '                            "',N'" & LoginCashAccount & "','" & isCrdPurchase & "','" & Currency_Rate & "');"
    '            End If
    '        End If

    '        ExSq = ExSq & "INSERT INTO TblLog (Action,Usr,rKey,Remark) values (N'အဝယ်ပြန်ပို့',N'" & RegAcNo & "','" & RegKey &
    '            "',N'ဘောက်ချာနံပါတ်၊ " & VrNo & ", မှတ်ချက်၊ " & rmk & "');"
    '        '#######

    '        '#########
    '        If ExSq <> "" Then
    '            Dim sale_Exp As Integer = 0
    '            If dt_Exp.Rows.Count > 0 Then
    '                sale_Exp = 1
    '            End If
    '            Dim std As Boolean = CheckPRtnExpireReduce(ExSq, dt_Exp, sale_Exp)
    '            'If CreateTBL(ExSq) = True Then
    '            If std Then
    '                'If Ex_Sqlite <> "" Then CreateTBL_Off(Ex_Sqlite)
    '                Try
    '                    DgvVr.Rows.Remove(DgvVr.CurrentRow)
    '                Catch ex As Exception
    '                    DgvVr.Rows.Clear()
    '                End Try

    '                Dgv_Refund.DataSource = Nothing
    '                MsgBox("အဝယ်ပြန်ပို့ ပြီးပါပြီ။")
    '                btnOk.Visible = False
    '                Button3.Visible = False

    '            Else
    '                MsgBox("Error")
    '            End If
    '        End If

    '    Catch ex As Exception
    '        MsgBox(ex.Message)
    '    End Try
    'End Sub

    'Public Sub Edit_MMK_Purchaseing(ByVal rmk As String) ', ByVal DelStd_ As Boolean)
    '    Try
    '        Dim DefAmt As Double = 0
    '        Dim ExSq As String = ""
    '        Dim VrNo As String = Dgv_Refund.Rows(0).Cells(7).Value.ToString
    '        Dim Store As String = Dgv_Refund.Rows(0).Cells(9).Value.ToString
    '        Dim isCrdPurchase As Integer = Dgv_Refund.Rows(0).Cells(13).Value
    '        Dim IDate As String = Dgv_Refund.Rows(0).Cells(19).Value
    '        Dim isConsign_ As Integer = Dgv_Refund.Rows(0).Cells(22).Value
    '        Dim PPriceUpd_Off As String = ""

    '        If is_ImeiUsed Then
    '            For i As Integer = 0 To Dgv_Refund.Rows.Count - 1
    '                With Dgv_Refund.Rows(i)
    '                    If .Cells(15).Value = "1" And .Cells(21).Value = "IMEI" Then
    '                        Dim imei() As String = .Cells(24).Value.ToString.Split("£")
    '                        Dim Qty As Double = .Cells(2).Value
    '                        If (imei.Count - 1) <> Qty Then
    '                            MsgBox("ဖုန်းအရေအတွက်နှင့် IMEI အရေအတွက် မတူပါ။ အမည်၊ " & .Cells(1).Value.ToString)
    '                            Exit Sub
    '                        End If
    '                    End If
    '                End With
    '            Next
    '        End If
    '        Dim CashBank As String = ""
    '        With FrmRefundCashBank
    '            .ShowDialog()
    '            CashBank = .cboBankName.Text
    '        End With
    '        For i As Integer = 0 To Dgv_Refund.Rows.Count - 1
    '            With Dgv_Refund.Rows(i)
    '                If .Cells(15).Value = "1" Then
    '                    Dim DefQty As Double = .Cells(16).Value - .Cells(2).Value
    '                    Dim K_Bcode As String = .Cells(8).Value
    '                    Dim AID As Integer = .Cells(12).Value
    '                    Dim K_BPrice As Double = .Cells(4).Value
    '                    Dim K_OrgPrice As Double = .Cells(17).Value
    '                    Dim isFOc As Integer = .Cells(25).Value
    '                    If DefQty <> 0 Then
    '                        ExSq = ExSq & "INSERT INTO TblPurchase (IDate,VNo,Barcode,StockName,Catg,Qty,Price,Store,SID,rKey,Remark,AVrID,UName,FPrice,CuryRate,ExpDate," &
    '                            "rRemark,bankName,SubCatg,BrdnName,isReturn,isCreditPurchase,Staff,Counter,Cashier,Device,isConsig,RQty,RDate,isFOC) SELECT Top(1) " &
    '                            "IDate,VNo,Barcode,StockName,Catg,'0' as Qty,'" & K_BPrice & "' as Price,Store,SID,rKey,Remark,AVrID,UName,'0' as FPrice,'" & Currency_Rate & "' as CuryRate,ExpDate," &
    '                            "N'" & rmk & "' as rRemark,N'" & CashBank & "' as bankName,SubCatg,BrdnName,'1' as isReturn,isCreditPurchase,N'" & Selected_SalePerson &
    '                            "' as Staff,Counter,Cashier,'Pc' as Device,isConsig,'" & DefQty & "' as RQty,'" & LoginDate &
    '                            "' as RDate,isFOC FROM TblPurchase  WHERE AID = N'" & AID & "' and rKey = '" & RegKey & "';"

    '                        ExSq = ExSq & "Update TblStock Set Qty = Round(Qty - '" & DefQty & "',5) Where StockName = N'" & K_Bcode &
    '                            "' and  Store = N'" & Store & "' and rKey = '" & RegKey & "';"

    '                        'If isConsign_ = 1 Then ExSq = ExSq & GetPPrice(K_Bcode, DefQty, Store, K_BPrice) ' Check Function ဒီနေရာမှားနေ
    '                        If isConsign_ = 1 Then
    '                            ExSq = ExSq & "Update TblPurchase Set ConQty = ConQty + '" & DefQty & "',ConPaidQty = ConPaidQty + '" & DefQty & "' WHERE AID = N'" & AID & "' and rKey = '" & RegKey & "';"
    '                        End If

    '                        If is_ImeiUsed And .Cells(23).Value.ToString <> "All" And .Cells(23).Value.ToString <> "" Then
    '                            Dim g() As String = reFund_IMEI(K_Bcode, VrNo, .Cells(23).Value.ToString)
    '                            If g(1) <> "" Then
    '                                MsgBox("နုတ်မည့် IMEI သည် ဆိုင်လက်ကျန်တွင်မရှိပါ။ အမည်၊  " & .Cells(1).Value.ToString)
    '                                Exit Sub
    '                            Else
    '                                ExSq = ExSq & g(0)
    '                            End If
    '                        End If
    '                        If isFOc = 0 Then DefAmt += DefQty * K_BPrice
    '                    Else
    '                        'ရောင်းဈေးပြင်ခြင်း
    '                        ExSq = ExSq & "Update TblPurchase set Price = '" & K_BPrice & "' WHERE AID = N'" & AID & "' and rKey = '" & RegKey & "';"
    '                        If isFOc = 0 Then DefAmt += .Cells(2).Value * (K_OrgPrice - K_BPrice)
    '                    End If
    '                End If
    '            End With
    '        Next

    '        Dim ReFundAmt As Double = DefAmt
    '        Dim b_SAID As Integer = Dgv_Refund.Rows(0).Cells(10).Value
    '        If isCrdPurchase = 1 And b_SAID <> 0 Then
    '            If ExSq <> "" Then
    '                Dim CashAmt() As Double = GetString_to_Double3Val("Select Top(1) OutAmt,OutAmt_b,AID From TblBalance  Where IDate = '" & IDate & "' and VNo = N'" & VrNo &
    '                                                        "' and CAID = '" & b_SAID & "' and rKey = '" & RegKey & "'")

    '                Dim OutAmt As Double = CashAmt(0)
    '                Dim OutAmt_b As Double = CashAmt(1)
    '                Dim Blc_AID As Integer = CInt(CashAmt(2))

    '                Dim isPaidedBank As Integer = 0
    '                If OutAmt_b > 0 Then isPaidedBank = 1
    '                Dim Blc_Upd As Double = 0
    '                Dim StrMsg As String = ""
    '                If DefAmt < OutAmt Then
    '                    Blc_Upd = DefAmt
    '                Else
    '                    Blc_Upd = OutAmt
    '                End If

    '                If isPaidedBank = 0 Then
    '                    StrMsg = "ဒီဘောက်ချာအတွက် သွင်းထားသောငွေ၊ Cash: " & OutAmt & " ရှိသည်၊  အဝယ်ပြန်ပို့အတွက် Amount: " & Blc_Upd & " ကိုနုတ်မည် (Yes)"
    '                Else
    '                    StrMsg = "ဒီဘောက်ချာအတွက် သွင်းထားသောငွေ၊ Cash by Bank: " & OutAmt_b & " ရှိသည်၊  အဝယ်ပြန်ပို့အတွက် Amount: " & Blc_Upd & " ကိုနုတ်မည် (Yes)"
    '                End If

    '                If Blc_Upd > 0 Then
    '                    Dim d2 As Integer = MessageBox.Show(StrMsg, "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '                    If d2 = 6 Then
    '                        ReFundAmt = Blc_Upd
    '                        isCrdPurchase = 1
    '                    Else
    '                        ReFundAmt = 0
    '                        isCrdPurchase = 0
    '                    End If
    '                Else
    '                    ReFundAmt = 0
    '                    isCrdPurchase = 0
    '                End If
    '            End If
    '        End If
    '        If ReFundAmt > 0 Then
    '            Dim Abt As String = "ကုန်ဝယ် ဘောက်ချာ " & VrNo & " အတွက် ပြန်အမ်းငွေ ရရှိခြင်း"
    '            If ReFundAmt > 0 Then
    '                If CashBank = "CASH" Then 'လက်ငင်း အရောင်း customer ကို ငွေပြန်ပေး cash / bank , အကြွေးဖြစ်ခဲ့ရင် ငွေပြန်မပေး or ငွေပြန်ပေး cash / bank
    '                    Dim O_ As String = "INSERT INTO TblBalance (VNo,InAmt,SAID,Abt,Store,Type,rKey,bankName,CashAccount,isCrdPurchase) values ("
    '                    O_ = O_ & "N'" & VrNo & "','" & ReFundAmt & "','" & b_SAID & "',N'" & Abt & "',N'" & LoginStore & "','PRA','" & RegKey & "',N'" & CashBank &
    '                            "',N'" & LoginCashAccount & "','" & isCrdPurchase & "');"
    '                Else
    '                    Dim O_ As String = "INSERT INTO TblBalance (VNo,InAmt_b,CAID,Abt,Store,Type,rKey,bankName,CashAccount,isCrdPurchase) values ("
    '                    O_ = O_ & "N'" & VrNo & "','" & ReFundAmt & "','" & b_SAID & "',N'" & Abt & "',N'" & LoginStore & "','PRA','" & RegKey & "',N'" & CashBank &
    '                            "',N'" & LoginCashAccount & "','" & isCrdPurchase & "');"
    '                End If
    '            End If
    '        End If

    '        ExSq = ExSq & "INSERT INTO TblLog (Action,Usr,rKey,Remark) values (N'အဝယ်ပြန်ပို့',N'" & RegAcNo & "','" & RegKey &
    '            "',N'ဘောက်ချာနံပါတ်၊ " & VrNo & ", မှတ်ချက်၊ " & rmk & "');"
    '        If ExSq <> "" Then
    '            If CreateTBL(ExSq) = True Then
    '                Try
    '                    DgvVr.Rows.Remove(DgvVr.CurrentRow)
    '                Catch ex As Exception
    '                    DgvVr.Rows.Clear()
    '                End Try

    '                Dgv_Refund.DataSource = Nothing
    '                MsgBox("အဝယ်ပြန်ပို့ ပြီးပါပြီ။")
    '                btnOk.Visible = False
    '                Button3.Visible = False

    '            Else
    '                MsgBox("Error")
    '            End If
    '        End If

    '    Catch ex As Exception
    '        MsgBox(ex.Message)
    '    End Try
    'End Sub
    'Public Function reFund_IMEI(ByVal bcode As String, ByVal vNo As String, ByVal imeiList As String) As Array
    '    Dim rtm() As String
    '    ReDim rtm(2)
    '    Dim dt As New DataTable()
    '    dt.Columns.Add("IMEI", GetType(String))
    '    dt.Columns.Add("rKey", GetType(String))

    '    If imeiList = "All" Then rtm(0) = rtm(0) & "Update TblPurchaseIMEI Set isReturn = '1' Where rKey = '" & RegKey & "' and Barcode = N'" & bcode & "' and VNo = N'" & vNo & "';"
    '    If imeiList = "All" Then
    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet
    '        Dim qy As String = "Select IMEI from TblPurchaseIMEI Where rKey = '" & RegKey & "' and Barcode = N'" & bcode & "' and VNo = N'" & vNo & "'"
    '        da = New SqlDataAdapter(qy, conn)
    '        da.Fill(ds, "F")
    '        If ds.Tables("F").Rows().Count > 0 Then
    '            For i As Integer = 0 To ds.Tables("F").Rows.Count - 1
    '                rtm(0) = rtm(0) & "Delete From TblStockIMEI Where rKey = '" & RegKey & "' and IMEI = N'" &
    '                    ds.Tables("F").Rows(i).Item("IMEI").ToString & "' and Barcode = N'" & bcode & "';"
    '                dt.Rows.Add(ds.Tables("F").Rows(i).Item("IMEI").ToString, RegKey)
    '            Next
    '        End If
    '    Else
    '        Dim IMEI() As String = imeiList.Split("£")
    '        If IMEI.Count > 0 Then
    '            For i As Integer = 0 To IMEI.Count - 2
    '                If IMEI(i).ToString <> "" Then
    '                    rtm(0) = rtm(0) & "Update TblPurchaseIMEI Set isReturn = '1' Where rKey = '" & RegKey & "' and Barcode = N'" & bcode & "' and VNo = N'" & vNo &
    '                        "' and IMEI = N'" & IMEI(i).ToString & "';"
    '                    rtm(0) = rtm(0) & "Delete From TblStockIMEI Where rKey = '" & RegKey & "' and IMEI = N'" &
    '                IMEI(i).ToString & "' and Barcode = N'" & bcode & "';"
    '                    dt.Rows.Add(IMEI(i).ToString, RegKey)
    '                End If
    '            Next
    '        End If
    '        'တစ်ခုချင်း Update
    '    End If
    '    'CheckPRtnIMEICheck
    '    If dt.Rows.Count > 0 Then
    '        rtm(1) = CheckPRtnIMEICheck(dt, bcode)
    '    Else
    '        rtm(1) = ""
    '    End If
    '    Return rtm
    'End Function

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
    '        Dim VrNo As String = Dgv_Refund.Rows(0).Cells(7).Value.ToString
    '        Dim Store As String = Dgv_Refund.Rows(0).Cells(9).Value.ToString
    '        Dim isCrdPurchase As Integer = Dgv_Refund.Rows(0).Cells(13).Value
    '        Dim IDate As String = Dgv_Refund.Rows(0).Cells(19).Value
    '        Dim isConsign_ As Integer = Dgv_Refund.Rows(0).Cells(22).Value
    '        For i As Integer = 0 To Dgv_Refund.Rows.Count - 1
    '            With Dgv_Refund.Rows(i)
    '                If .Cells(15).Value = "1" Then
    '                    Dim DefQty As Double = .Cells(16).Value - .Cells(2).Value
    '                    Dim K_Bcode As String = .Cells(8).Value
    '                    Dim AID As Integer = .Cells(12).Value
    '                    Dim K_BPrice As Double = .Cells(4).Value
    '                    Dim K_OrgPrice As Double = .Cells(17).Value
    '                    Dim isFOc As Integer = .Cells(25).Value
    '                    If DefQty <> 0 Then
    '                        ExSq = ExSq & "INSERT INTO TblPurchase (IDate,VNo,Barcode,StockName,Catg,Qty,Price,Store,SID,rKey,Remark,AVrID,UName,FPrice,CuryRate,ExpDate," &
    '                            "rRemark,bankName,SubCatg,BrdnName,isReturn,isCreditPurchase,Staff,Counter,Cashier,Device,isConsig,RQty,RDate,isFOC) SELECT Top(1) " &
    '                            "IDate,VNo,Barcode,StockName,Catg,'0' as Qty,'0' as Price,Store,SID,rKey,Remark,AVrID,UName,''" & K_BPrice & "' as FPrice,'" & Currency_Rate & "' as CuryRate,ExpDate," &
    '                            "N'" & rmk & "' & rRemark,N'CASH' as bankName,SubCatg,BrdnName,'1' as isReturn,isCreditPurchase,N'" & Selected_SalePerson &
    '                            "' as Staff,Counter,Cashier,'Pc' as Device,isConsig,'" & DefQty & "' as RQty,'" & LoginDate &
    '                            "' as RDate,isFOC FROM TblPurchase  WHERE AID = N'" & AID & "' and rKey = '" & RegKey & "';"

    '                        ExSq = ExSq & "Update TblStock Set Qty = Round(Qty - '" & DefQty & "',5) Where StockName = N'" & K_Bcode &
    '                            "' and  Store = N'" & Store & "' and rKey = '" & RegKey & "';"

    '                        If isConsign_ = 1 Then
    '                            ExSq = ExSq & "Update TblPurchase Set ConQty = ConQty + '" & DefQty & "',ConPaidQty = ConPaidQty + '" & DefQty & "' WHERE AID = N'" & AID & "' and rKey = '" & RegKey & "';"
    '                            'ExSq = ExSq & GetPPrice(K_Bcode, DefQty, Store, K_BPrice * Currency_Rate) ' Check Function
    '                        End If
    '                        'Expire item အတွက် ကျန်  / အရောင်းမှာ လဲ လုပ်ရန်ကျန်
    '                        Dim expDate As String = .Cells(18).Value.ToString
    '                        Dim isD As Boolean = isDateExp(expDate)
    '                        If isD And is_ExpiredUsed Then
    '                            dt_Exp.Rows.Add(K_Bcode, DefQty, LoginStore, RegKey, expDate)
    '                        End If
    '                        If is_ImeiUsed And .Cells(23).Value.ToString <> "" Then 'And .Cells(23).Value.ToString <> "All"
    '                            'If is_ImeiUsed = 1 Then
    '                            Dim g As String = reFund_IMEI(K_Bcode, VrNo, .Cells(23).Value.ToString)
    '                            If g <> "" Then
    '                                MsgBox("နုတ်မည့် IMEI သည် ဆိုင်လက်ကျန်တွင်မရှိပါ။ အမည်၊  " & .Cells(1).Value.ToString)
    '                                Exit Sub
    '                            Else
    '                                ExSq = ExSq & g(0)
    '                            End If
    '                        End If
    '                        If isFOc = 0 Then DefAmtF += DefQty * K_BPrice
    '                    Else
    '                        ExSq = ExSq & "Update TblPurchase set FPrice = '" & K_BPrice & "' WHERE AID = N'" & AID & "' and rKey = '" & RegKey & "';"
    '                        If isFOc = 0 Then DefAmtF += .Cells(2).Value * (K_OrgPrice - K_BPrice)
    '                    End If
    '                End If

    '            End With
    '        Next

    '        Dim ReFundAmt As Double = DefAmtF
    '        Dim b_SAID As Integer = Dgv_Refund.Rows(0).Cells(10).Value
    '        If isCrdPurchase = 1 And b_SAID <> 0 Then
    '            If ExSq <> "" Then

    '                Dim CashAmt() As Double = GetString_to_Double3Val("Select Top(1) OutAmtC,'0' as OutAmtC_b,AID From TblBalance  Where IDate = '" &
    '                                                                   IDate & "' and VNo = N'" & VrNo & "' and CAID = '" & b_SAID & "' and rKey = '" & RegKey & "'")

    '                Dim OutAmt As Double = CashAmt(0)
    '                Dim Blc_AID As Integer = CInt(CashAmt(2))
    '                'အဝယ် currency bank ဖြင့် ဝယ်မရ
    '                Dim Blc_Upd As Double = 0
    '                Dim StrMsg As String = ""
    '                If DefAmtF < OutAmt Then
    '                    Blc_Upd = DefAmtF
    '                Else
    '                    Blc_Upd = OutAmt
    '                End If
    '                If Blc_Upd > 0 Then
    '                    Dim d2 As Integer = MessageBox.Show("ဒီဘောက်ချာအတွက် သွင်းထားသောငွေ၊ Cash: " & OutAmt & " (" & Std_Currency & ") ရှိသည်၊  အဝယ်ပြန်ပို့အတွက် Amount: " & Blc_Upd & " (" & Std_Currency & ") ကိုနုတ်မည် (Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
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
    '        If ReFundAmt > 0 Then
    '            Dim Abt As String = "ကုန်ဝယ် ဘောက်ချာ " & VrNo & " အတွက် ပြန်အမ်းငွေ ရရှိခြင်း"
    '            If ReFundAmt > 0 Then
    '                Dim O_ As String = "INSERT INTO TblBalance (VNo,InAmtC,SAID,Abt,Store,Type,rKey,bankName,CashAccount,isCrdPurchase,CuryRate) values ("
    '                O_ = O_ & "N'" & VrNo & "','" & ReFundAmt & "','" & b_SAID & "',N'" & Abt & "',N'" & LoginStore & "','PRA','" & RegKey & "',N'CASH" &
    '                            "',N'" & LoginCashAccount & "','" & isCrdPurchase & "','" & Currency_Rate & "');"
    '            End If
    '        End If
    '        ExSq = ExSq & "INSERT INTO TblLog (Action,Usr,rKey,Remark) values (N'အဝယ်ပြန်ပို့',N'" & RegAcNo & "','" & RegKey &
    '            "',N'ဘောက်ချာနံပါတ်၊ " & VrNo & ", မှတ်ချက်၊ " & rmk & "');"
    '        '#######

    '        '#########
    '        If ExSq <> "" Then
    '            Dim sale_Exp As Integer = 0
    '            If dt_Exp.Rows.Count > 0 Then
    '                sale_Exp = 1
    '            End If
    '            Dim std As Boolean = True ' CheckPRtnExpireReduce(ExSq, dt_Exp, sale_Exp)
    '            'If CreateTBL(ExSq) = True Then
    '            If std Then
    '                'If Ex_Sqlite <> "" Then CreateTBL_Off(Ex_Sqlite)
    '                Try
    '                    DgvVr.Rows.Remove(DgvVr.CurrentRow)
    '                Catch ex As Exception
    '                    DgvVr.Rows.Clear()
    '                End Try

    '                Dgv_Refund.DataSource = Nothing
    '                MsgBox("အဝယ်ပြန်ပို့ ပြီးပါပြီ။")
    '                btnOk.Visible = False
    '                Button3.Visible = False

    '            Else
    '                MsgBox("Error")
    '            End If
    '        End If

    '    Catch ex As Exception
    '        MsgBox(ex.Message)
    '    End Try
    'End Sub
End Class

