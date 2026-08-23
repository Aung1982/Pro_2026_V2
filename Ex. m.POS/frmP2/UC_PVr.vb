Imports System.Runtime.CompilerServices
Imports System.Threading
Imports System.Web.Services.Description
Imports Newtonsoft.Json.Linq
Public Class UC_PVr
    Public U As UC_PVr
    Public Shared Dgv_Vr As DataGridView
    Public Shared Dgv_Refund As DataGridView

    'Public Shared btnOk As PictureBox
    Dim V_lbl() As String
    Dim Lbl_Dta() As String
    Dim Lbl_P() As String
    'Public rtnType As String
    'Private isRefund As Boolean
    Public Shared dt_Refund As DataTable = New DataTable()
    Public SelectedVouNo As String
    Public Shared lbl_Name, lbl_Amount, lbl_SalePerson, lbl_CashBank As Label

    Public Sub New()
        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
            Exit Sub
        End If
        InitializeComponent()
        U = Me
    End Sub
    Public Sub LoadIni()
        CtrlAdd()
        MstSaleOption.Hide()
        DgvRefund.DataSource = Nothing
        lblName.Text = ""
        lblAmount.Text = ""
        lblSalePerson.Text = ""
        lblCashBank.Text = ""

        DesignDGV(DgvVr)
        DesignDGV(DgvRefund)

        Dgv_Refund.Columns(7).Visible = is_ImeiUsed
        Dgv_Refund.Columns(6).Visible = is_ExpiredUsed

        'MenuStrip1.Font = Ft11
        'MenuStrip1.ForeColor = Color.White
        'MenuStrip1.Items.Clear()
        ''MenuStrip1.Items.Add("ဘောင်ချာပြန်ထုတ်ရန်", Nothing, New EventHandler(AddressOf Dele))
        'MenuStrip1.Items.Add("အဝယ်ပြန်ပို့ရန်", Nothing, New EventHandler(AddressOf SRtn)) 'IMEI များ အဝယ် ပြန်ပို့ အတွက် ကျန်
        'MenuStrip1.Items.Add("CASH / BANK ပြင်ရန်", Nothing, New EventHandler(AddressOf ChangeCashBank))
        'MenuStrip1.Items.Add("ဝန်ထမ်းအမည်ပြောင်းထည့်ရန်", Nothing, New EventHandler(AddressOf ChangeCashier))
        'MenuStrip1.Hide()
        Dgv_Vr.DataSource = Nothing

        If x_VrInPoint = True Then
            Dgv_Vr.Columns(6).DefaultCellStyle.Format = "N2"

            Dgv_Refund.Columns(4).DefaultCellStyle.Format = "N2"
            Dgv_Refund.Columns(5).DefaultCellStyle.Format = "N2"
        Else
            Dgv_Vr.Columns(6).DefaultCellStyle.Format = "N0"

            Dgv_Refund.Columns(4).DefaultCellStyle.Format = "N0"
            Dgv_Refund.Columns(5).DefaultCellStyle.Format = "N0"
        End If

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
                        New DataColumn("MinusQty", GetType(Double)),
                        New DataColumn("isOpening", GetType(Integer))
       })
            '   //dt_Refund AID,StockName,dQty,UName,Price,oQty,mQty,CID,IDate,Barcode,Store,isFOC,IMEI,StockName_o,PPrice,isConsign,SaveSuName,SaveSuQtyFList
        End If
        dt_Refund.Rows.Clear()
    End Sub

    Public Sub CtrlAdd()
        lbl_Name = Me.lblName
        lbl_Amount = Me.lblAmount
        lbl_SalePerson = Me.lblSalePerson
        lbl_CashBank = Me.lblCashBank

        'AddCtrlStd = True
        Dgv_Refund = Me.DgvRefund
        Dgv_Vr = Me.DgvVr
        'btnOk = Me.Button2
        If Dgv_Refund Is Nothing Then Exit Sub
        'RemoveHandler btnOk.Click, AddressOf Button2_Click
        'AddHandler btnOk.Click, AddressOf Button2_Click
        RemoveHandler Dgv_Vr.CellFormatting, AddressOf DgvVr_CellFormatting
        RemoveHandler Dgv_Vr.CellClick, AddressOf DgvVr_CellClick

        AddHandler Dgv_Vr.CellFormatting, AddressOf DgvVr_CellFormatting
        AddHandler Dgv_Vr.CellClick, AddressOf DgvVr_CellClick
    End Sub
    Private Sub DgvVr_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) 'Handles DgvVr.CellFormatting
        If e.RowIndex < 0 Then Exit Sub
        If Dgv_Vr.Columns(e.ColumnIndex).Name = "Column6" Then
            e.Value = My.Resources.Resources.Edit_last_edit
            e.FormattingApplied = True
        End If
    End Sub
    Private Sub DgvVr_CellClick(sender As Object, e As DataGridViewCellEventArgs) 'Handles DgvVr.CellClick
        Try
            If e.RowIndex < 0 Then Exit Sub
            If Dgv_Vr.Columns(e.ColumnIndex).Name = "Column6" Then
                GetRefund(Dgv_Vr.CurrentRow.Cells(2).Value.ToString)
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
                        .ShowDialog()
                        'rtnType = "အဝယ်အရေအတွက်ပြင်ခြင်း"
                        Dim eQty As Double = ChangeNumber(.txtQty.Text)
                        If eQty > OrgQty Then
                            'MsgBox("ရှိရင်အရေအတွက်ထက်ကျော်လွန်နေပါသည်။")
                            With FrmNoData
                                .data_ = ("ရှိရင်အရေအတွက်ထက်ကျော်လွန်နေပါသည်။")
                                .ShowDialog()
                            End With
                            Exit Sub
                        Else
                            rows(0).Item("MinusQty") = OrgQty - eQty
                            rows(0).Item("Edit") = 1
                        End If
                        .txtQty.Text = ""
                        UpdateDgv()
                    End With
                End If
            End If
        Catch ex As Exception
            With FrmNoData
                .data_ = ex.Message
                .ShowDialog()
            End With
            'MsgBox("Ex: " & ex.Message)
        End Try
    End Sub
    Private Sub EditExpDate()
        Try
            Dim AID As Integer = ChangeNumber(Dgv_Refund.CurrentRow.Cells(5).Value.ToString)
            If AID > 0 Then
                Dim rows As DataRow() = dt_Refund.Select(" AID = '" & AID & "'") '& "' and Station = '" & LoginStore
                If rows.Count > 0 Then
                    'New Adding
                    Dim expDate As String = rows(0).Item("ExpDate").ToString
                    Try
                        expDate = Convert.ToDateTime(rows(0).Item("ExpDate")).ToString("yyyy-MM-dd")
                    Catch ex As Exception
                        'MsgBox("Invalid expire date, message " & ex.Message)
                        With FrmNoData
                            .data_ = ("Invalid expire date, message " & ex.Message)
                            .ShowDialog()
                        End With
                    End Try
                    Dim isD As Boolean = isDateExp(expDate)
                    Dim pQty As Double = rows(0).Item("OrgQty")
                    'If pQty > 0 Then
                    If isD And pQty > 0 Then
                        With FrmPurchaseEditExpire
                            'rtnType = "Expired Date ပြင်ခြင်း"
                            .txtStockQty.Text = rows(0).Item("StockQty")
                            .txtOrgExpDate.Text = expDate
                            .txtPrice.Text = rows(0).Item("bPrice") ' "bPrice"
                            .AID.Text = AID
                            .txtSID.Text = rows(0).Item("Barcode").ToString ' Dgv_Refund.CurrentRow.Cells(8).Value ' "Barcode"
                            .txtStore.Text = rows(0).Item("Store").ToString   '"Store"
                            .txtPQty.Text = pQty 'Dgv_Refund.CurrentRow.Cells(14).Value
                            .ShowDialog()

                            'DgvRefundedItem.Rows.Clear()
                            DgvRefund.Rows.Clear()
                            dt_Refund.Clear()
                        End With
                    Else
                        'MsgBox("Invalid expire date or qty.")
                        With FrmNoData
                            .data_ = ("Invalid expire date or qty.")
                            .ShowDialog()
                        End With
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub ChangeSalePrice()
        'MenuStrip1.Hide()
        Try
            Dim gDate As String = Dgv_Refund.CurrentRow.Cells(19).Value.ToString '"IDate"
            Dim dateFormat As String = "yyyy-MM-dd" ' "dd/MM/yyyy"
            Dim convertedDate As DateTime = DateTime.ParseExact(gDate, dateFormat, System.Globalization.CultureInfo.InvariantCulture)
            If convertedDate <> Today.Date Then
                With FrmWarrningDialog
                    .lblData.Text = ("တနေ့တာအတွင်း ကျော်လွန်၍ ပြင်မရပါ။")
                    .ShowDialog()
                End With
                'MsgBox("တနေ့တာအတွင်း ကျော်လွန်၍ ပြင်မရပါ။")
                Exit Sub
            End If
            Dim ed_SRate As Double = 0
            With FrmYesNoDiaglo
                .lblStatus.Text = "ဝယ်ဈေး ပြင်မည်။"
                .ShowDialog()
                If .isYes Then
                    Dim o_SRate As Double = Dgv_Refund.CurrentRow.Cells(4).Value 'Dis နုတ်ပြီးသား  "bPrice"
                    With FrmChangeSalePrice
                        .txtPrice.Text = o_SRate
                        .ShowDialog()
                        ed_SRate = ChangeNumber(.txtPrice.Text)
                    End With
                    With Dgv_Refund.CurrentRow
                        .Cells(4).Value = ed_SRate
                        .Cells(15).Value = "1"
                    End With
                End If
            End With
        Catch ex As Exception
            With FrmWarrningDialog
                .lblData.Text = ("error! " & ex.Message)
                .ShowDialog()
            End With
            'MsgBox("error! " & ex.Message)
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
                    Dim vr_ As String = rows(0).Item("VNo").ToString
                    'If e.ColumnIndex = 21 Then
                    If imei_ = "None" Then
                        With FrmWarrningDialog
                            .lblData.Text = ("IMEI ဖြင့် အဝယ်သွင်းထားခြင်းမရှိပါ။")
                            .ShowDialog()
                        End With
                        Exit Sub
                        'MsgBox("IMEI ဖြင့် အဝယ်သွင်းထားခြင်းမရှိပါ။")
                    Else
                        ImeiClick(b_, s_, q_, vr_)
                        'End If
                    End If
                End If
            End If

        Catch ex As Exception
            With FrmWarrningDialog
                .lblData.Text = (ex.Message)
                .ShowDialog()
            End With
            'MsgBox(ex.Message)
        End Try
    End Sub
    Public Async Sub ImeiClick(ByVal bar_ As String, ByVal S_ As String, ByVal pQty As String, ByVal v_ As String)
        Try
            Dim imei_ As String = ""
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("VNo") = v_ 'lblVrNo.Text
            jsonObject("bar_") = bar_
            jsonObject("S_") = S_
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = Await PostJsonToApi_DT("Purchase/ImeiClick_Return_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                With FrmNoData
                    .lblData.Text = api.ErrorCode
                    .ShowDialog()
                End With
                'MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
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
                FrmIMEIEditPurchase.txtBarcode.Text = bar_
                FrmIMEIEditPurchase.txtVNo.Text = v_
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
            End With
        Catch ex As Exception
            'MsgBox(ex.Message)
            With FrmWarrningDialog
                .lblData.Text = (ex.Message)
                .ShowDialog()
            End With
        End Try
    End Sub
    Private Sub UCSReprint_Load(sender As Object, e As EventArgs) Handles MyBase.Load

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
    Public Function GetRefund(ByVal v1 As String) As Boolean
        Try
            Dim Std_CurrencyParam As String = If(String.IsNullOrWhiteSpace(Std_Currency), "NULL", Std_Currency)
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("VrNo") = v1
            jsonObject("Std_Currency") = Std_CurrencyParam
            jsonObject("is_ImeiUsed") = is_ImeiUsed
            jsonObject("is_PurchaseFocUsed") = is_PurchaseFocUsed
            Dim jsonToSend As String = jsonObject.ToString()
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Purchase/GetRefund_2", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt_Refund = api.Table
            Else
                'MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                With FrmWarrningDialog
                    .lblData.Text = api.ErrorCode
                    .ShowDialog()
                End With
                Return False
            End If
            If dt_Refund IsNot Nothing AndAlso dt_Refund.Rows.Count > 0 Then
                Dim r2 As Double = dt_Refund.Compute("SUM(Total)", "")
                Dim r1 As Double = dt_Refund.Compute("SUM(FOC)", "")
                lblAmount.Text = Tp(r2 - r1)
                lblName.Text = dt_Refund.Rows(0).Item("SName").ToString
                lblSalePerson.Text = Dgv_Vr.CurrentRow.Cells(8).Value.ToString
                lblCashBank.Text = Dgv_Vr.CurrentRow.Cells(9).Value.ToString

                Rpt_Print_Label = "အဝယ်ဘောင်ချာ (" & v1 & ")"
                Rpt_Print_Dgv = Dgv_Refund

                If dt_Refund.Rows(0).Item("CSign").ToString <> "" Then
                    Label6.Text = dt_Refund.Rows(0).Item("CSign").ToString
                Else
                    Label6.Text = "Ks"
                End If

                SelectedVouNo = v1
                UpdateDgv()
            End If
            Return True
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            With FrmWarrningDialog
                .lblData.Text = ex.Message
                .ShowDialog()
            End With
            'MsgBox("Error: " & ex.Message)
            Return False
        End Try

    End Function
    Private Sub UpdateDgv()
        Dim Total As Double = 0
        Dgv_Refund.Rows.Clear()
        'DgvRefundedItem.Rows.Clear()
        If dt_Refund IsNot Nothing AndAlso dt_Refund.Rows.Count > 0 Then
            For j As Integer = 0 To dt_Refund.Rows().Count - 1
                With dt_Refund.Rows(j) 'MinusQty
                    Dgv_Refund.Rows.Add()
                    Dgv_Refund.Rows(j).Cells(0).Value = .Item("StockName").ToString
                    Dgv_Refund.Rows(j).Cells(1).Value = Tp(.Item("OrgQty") - .Item("MinusQty")) & " " & .Item("UName").ToString
                    Dgv_Refund.Rows(j).Cells(2).Value = .Item("bPrice")
                    Dgv_Refund.Rows(j).Cells(3).Value = Tp((.Item("OrgQty") - .Item("MinusQty")) * .Item("bPrice"))
                    If .Item("CSign").ToString <> "" Then
                        Dgv_Refund.Rows(j).Cells(4).Value = .Item("CSign").ToString
                    Else
                        Dgv_Refund.Rows(j).Cells(4).Value = "Ks"
                    End If
                    Dgv_Refund.Rows(j).Cells(5).Value = .Item("AID")
                    Dgv_Refund.Rows(j).Cells(7).Value = .Item("IMEI").ToString 'IMEI
                    Dgv_Refund.Rows(j).Cells(8).Value = .Item("ExpDate").ToString
                End With
            Next
        End If
        'lblRtnAmt.Text = Tp(Total)
    End Sub
    Private Sub DataGridView1_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DgvRefund.CellFormatting
        If e.RowIndex < 0 Then Exit Sub
        If DgvRefund.Columns(e.ColumnIndex).Name = "Column1" Then
            e.Value = My.Resources.Resources.expDate_in_dgv_7_2026
            e.FormattingApplied = True
            'ElseIf DgvRefund.Columns(e.ColumnIndex).Name = "Column4" Then
            '    e.Value = My.Resources.Resources.del_in_dgv
            '    e.FormattingApplied = True
        ElseIf DgvRefund.Columns(e.ColumnIndex).Name = "Column5" Then
            e.Value = My.Resources.Resources.imei_in_dgv_7_2026
            e.FormattingApplied = True
        End If

    End Sub
    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvRefund.CellClick
        If e.RowIndex < 0 Then Exit Sub
        If DgvRefund.Columns(e.ColumnIndex).Name = "Column1" Then
            'If is_ExpiredUsed = False Then
            '    EditQty()
            'Else
            If Dgv_Vr.CurrentRow.Cells(8).Value.ToString() <> "" Then
                If is_ExpiredUsed Then EditExpDate()
            Else
                With FrmNoData
                    .data_ = ("ပြင်ဆင်ရန် Expire Date မရှိပါ။")
                    .ShowDialog()
                End With
                Exit Sub
                'MsgBox("ပြင်ဆင်ရန် Expire Date မရှိပါ။")
            End If
        ElseIf DgvRefund.Columns(e.ColumnIndex).Name = "Column5" Then
            If Dgv_Vr.CurrentRow.Cells(7).Value.ToString() <> "" Then
                If is_ImeiUsed Then EditIMEI()
            Else
                With FrmNoData
                    .data_ = ("ပြင်ဆင်ရန် Imei မရှိပါ။")
                    .ShowDialog()
                End With
                Exit Sub
                'MsgBox("ပြင်ဆင်ရန် Imei မရှိပါ။")
            End If
        End If
    End Sub
    'Private Sub DgvRefundedItem_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs)
    '    If e.RowIndex < 0 Then Exit Sub
    '    If DgvRefundedItem.Columns(e.ColumnIndex).Name = "DataGridViewImageColumn2" Then
    '        e.Value = My.Resources.Resources.delete_in_dgv_7_2026
    '        e.FormattingApplied = True
    '    End If
    'End Sub
    'Private Sub DgvRefundedItem_CellClick(sender As Object, e As DataGridViewCellEventArgs)
    '    If e.RowIndex < 0 Then Exit Sub
    '    If DgvRefundedItem.Columns(e.ColumnIndex).Name = "DataGridViewImageColumn2" Then
    '        ReDelQty()
    '    End If
    'End Sub
    'Private Sub ReDelQty()
    '    Try
    '        Dim AID As Integer = ChangeNumber(DgvRefundedItem.CurrentRow.Cells(5).Value.ToString)
    '        If AID > 0 Then
    '            Dim rows As DataRow() = dt_Refund.Select(" AID = '" & AID & "'") '& "' and Station = '" & LoginStore
    '            If rows.Count > 0 Then
    '                rows(0).Item("MinusQty") = 0
    '                rows(0).Item("Edit") = 0
    '                UpdateDgv()
    '            End If
    '        End If
    '    Catch ex As Exception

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
    Public Sub FindVrNo(ByVal cboSearch As String, ByVal store As String, ByVal d1 As String, ByVal d2 As String, ByVal data_ As String)
        Dim Std_CurrencyParam As String = If(String.IsNullOrWhiteSpace(Std_Currency), "NULL", Std_Currency)
        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("Store") = store
        jsonObject("cboSearch") = cboSearch
        jsonObject("data") = data_
        jsonObject("dts") = d1
        jsonObject("dte") = d2
        jsonObject("Std_Currency") = Std_CurrencyParam
        Dim jsonToSend As String = jsonObject.ToString()
        Dim dt As DataTable
        Me.Cursor = Cursors.WaitCursor
        Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Purchase/FindVrNo_2", jsonToSend)
        Me.Cursor = Cursors.Arrow
        If api.Success Then
            dt = api.Table
        Else
            With FrmNoData
                .data_ = api.ErrorCode
                .ShowDialog()
            End With
            Exit Sub
            'MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
        End If
        With Dgv_Vr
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
                    'Row,IDate,VNo,CName,Qty,UName,Total,CSign,bankName,Staff,RQty
                Next
                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders

                Rpt_Print_Label = "အဝယ်ဘောင်ချာ Find Data"
                Rpt_Print_Dgv = Dgv_Vr
            Else
                With FrmNoData
                    .data_ = ("No Data!")
                    .ShowDialog()
                End With
                Exit Sub
                'MsgBox("No Data!")
            End If
        End With
    End Sub
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        FrmFindPVr.ShowDialog()
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If DgvRefund.Rows.Count = 0 Then
            'MsgBox("အဝယ်ပြန်ကပို့လိုသည့် ဘောင်ချာအား ၂ ချက်နိပ်ပါ။")
            With FrmNoData
                .data_ = ("အဝယ်ပြန်ကပို့လိုသည့် ဘောင်ချာအား ၂ ချက်နိပ်ပါ။")
                .ShowDialog()
            End With

            Exit Sub
        End If

        If SelectedVouNo = "" Then
            With FrmNoData
                .data_ = ("Select vou no.!")
                .ShowDialog()
            End With
            Exit Sub
        End If
        Dim btnScreenPos As Point = Button1.PointToScreen(Point.Empty)
        Dim btnParentPos As Point = MstSaleOption.Parent.PointToClient(btnScreenPos)
        'Button နှင့် Panel ညာဘက်အစွန်းတန်းမယ်
        MstSaleOption.Left = btnParentPos.X + Button1.Width - MstSaleOption.Width
        'Button အပေါ်မှာ ကပ်မယ်
        MstSaleOption.Top = btnParentPos.Y - MstSaleOption.Height
        MstSaleOption.Visible = Not MstSaleOption.Visible
        MstSaleOption.BringToFront()
        MstSaleOption.Show()
    End Sub
    Private Sub MstSaleOption_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MstSaleOption.MouseLeave
        MstSaleOption.Hide()
    End Sub
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If SelectedVouNo = "" Then
            With FrmNoData
                .data_ = ("Select vou no.!")
                .ShowDialog()
            End With
            Exit Sub
        End If
        With FrmPurchaseReturnDialog
            .sName = lblName.Text
            .ShowDialog()
        End With
        'Clear
        Try
            Dgv_Vr.Rows.Remove(Dgv_Vr.CurrentRow)
        Catch ex As Exception
            Dgv_Vr.Rows.Clear()
        End Try
        dt_Refund.Rows.Clear()
        Dgv_Refund.Rows.Clear()

    End Sub
    Private Sub ToolStripMenuItem11_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem11.Click
        ChangeCashBank()
    End Sub
    Private Sub ToolStripMenuItem31_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem31.Click
        ChangeCashier()
    End Sub
    Private Sub ChangeCashBank()
        'MenuStrip1.Hide()
        If P_p_EdCB = 0 Then
            'MsgBox("Not Allowed!")
            With FrmNoData
                .data_ = ("Not Allowed!")
                .ShowDialog()
            End With
            Exit Sub
        End If
        Try

            Dim CStd As String = Dgv_Vr.CurrentRow.Cells(7).Value.ToString
            If CStd <> "Ks" Then
                'MsgBox("Currency ဖြင့်အဝယ်ထားသဖြင့် CASH/BANK ပြောင်းမရပါ။")
                With FrmNoData
                    .data_ = ("Currency ဖြင့်အဝယ်ထားသဖြင့် CASH/BANK ပြောင်းမရပါ။")
                    .ShowDialog()
                End With
                Exit Sub
            End If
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
            Dim getStd As String = Dgv_Vr.CurrentRow.Cells(8).Value.ToString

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
                    Dim rtn As String = BankCashChange(Dgv_Vr.CurrentRow.Cells(2).Value.ToString, toCh)
                    With FrmNoData
                        .data_ = rtn
                        .ShowDialog()
                    End With
                    'MsgBox(rtn)
                End If
            End With
            'Dim d2 As Integer = MessageBox.Show(ChangeStd, "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            'If d2 = 6 Then
            '    SelectedVouNo = ""
            '    Dim rtn As String = BankCashChange(Dgv_Vr.CurrentRow.Cells(2).Value.ToString, toCh)
            '    MsgBox(rtn)
            'End If

        Catch ex As Exception
            With FrmNoData
                .data_ = ex.Message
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
                        Dgv_Vr.CurrentRow.Cells(8).Value = "CASH"
                    Else
                        Dgv_Vr.CurrentRow.Cells(8).Value = BName
                        lbl_CashBank.Text = BName
                    End If
                End If
                Return responseDictnew("message").ToString()
            End If
        Catch ex As Exception
            Return ("Error: " & ex.Message)
        End Try
    End Function
    Private Sub ChangeCashier()
        'MenuStrip1.Hide()
        If P_p_EdStaff = 0 Then
            With FrmNoData
                .data_ = ("Not Allowed!")
                .ShowDialog()
            End With
            'MsgBox("Not Allowed!")
            Exit Sub
        End If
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
                .lblStatus.Text = "ဝန်ထမ်း အမည်ပြင်မည်?"
                .ShowDialog()
                If .isYes Then
                    SelectedVouNo = ""
                    Dim rtn As String = CashierChange(Dgv_Vr.CurrentRow.Cells(2).Value.ToString)
                    'MsgBox(rtn)
                    With FrmNoData
                        .data_ = rtn
                        .ShowDialog()
                    End With
                End If
            End With

            'Dim d2 As Integer = MessageBox.Show("ဝန်ထမ်း အမည်ပြင်မည်?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            'If d2 = 6 Then
            '    SelectedVouNo = ""
            '    Dim rtn As String = CashierChange(Dgv_Vr.CurrentRow.Cells(2).Value.ToString)
            '    MsgBox(rtn)
            'End If
        Catch ex As Exception
            With FrmNoData
                .data_ = ex.Message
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
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/ChangeCashier", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    Dgv_Vr.CurrentRow.Cells(9).Value = CName
                    lblSalePerson.Text = CName
                End If
                Return responseDictnew("message").ToString()
            End If
        Catch ex As Exception
            Return ("Error: " & ex.Message)
        End Try
    End Function

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If SelectedVouNo = "" Then
            With FrmNoData
                .data_ = ("Select vou no.!")
                .ShowDialog()
            End With
            Exit Sub
        End If

        Try
            Dim jsonObject As New JObject()
            Dim Std_CurrencyParam As String = If(String.IsNullOrWhiteSpace(Std_Currency), "NULL", Std_Currency)
            jsonObject("RegKey") = RegKey
            jsonObject("Store") = LoginStore
            jsonObject("VrNo") = SelectedVouNo
            jsonObject("Std_Currency") = Std_CurrencyParam
            Dim jsonToSend As String = jsonObject.ToString()
            dt_Refund.Rows.Clear()
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Purchase/FindAllVrNo_ForPurchaseCancel_VouNo", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt_Refund = api.Table
            Else
                With FrmNoData
                    .data_ = (api.Message & " (Code: " & api.ErrorCode & ")")
                    .ShowDialog()
                End With
                Exit Sub
            End If
            If dt_Refund.Rows.Count > 0 Then
                If dt_Refund.Columns.Contains("CanCancel") Then
                    Dim canCancel As Boolean = Convert.ToBoolean(dt_Refund.Rows(0).Item("CanCancel"))
                    If canCancel = False Then
                        Dim reason As String = "Purchase Edit လုပ်၍မရပါ။"
                        If dt_Refund.Columns.Contains("CancelReason") Then
                            Dim serverReason As String = dt_Refund.Rows(0).Item("CancelReason").ToString()
                            If serverReason <> "" Then reason = serverReason
                        End If
                        With FrmNoData
                            .data_ = reason
                            .ShowDialog()
                        End With
                        Exit Sub
                    End If
                End If

                With FrmSaledCancelYesNoDiaglog
                    'Row,IDate,VNo,CName,Qty,UName,Total,CSign,bankName,Staff,RQty
                    .lblTitle.Text = "အဝယ်ဘောင်ချာအား ပယ်ဖျက်၍ အသစ်ပြန်သွင်းမည်?"
                    .lblName.Text = "ကုန်သွင်းသူ"
                    .lblVrNo.Text = SelectedVouNo
                    .lblC.Text = dt_Refund.Rows(0).Item("CSign").ToString
                    .lblCustomer.Text = dt_Refund.Rows(0).Item("CName").ToString
                    .lblDate.Text = dt_Refund.Rows(0).Item("IDate").ToString
                    .lblCashBank.Text = dt_Refund.Rows(0).Item("bankName").ToString
                    Dim r1 As Double = ChangeNumber(dt_Refund.Rows(0).Item("Total").ToString)
                    .lblAmount.Text = Tp(r1)
                    .ShowDialog()
                    If .isYes Then
                        CallPurchaseCancel(SelectedVouNo)
                    End If
                End With
            Else
                With FrmNoData
                    .data_ = "Purchase Edit လုပ်မရပါ"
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
        'ဒီ အပိုင်းပြင်ရမယ် -
    End Sub
    Public Async Sub CallPurchaseCancel(ByVal val As String)
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("VNo") = val
            Dim jsonToSend As String = jsonObject.ToString()
            Me.Cursor = Cursors.WaitCursor
            Dim dt As DataTable
            Dim api As ApiResult = Await PostJsonToApi_DT("Purchase/FindOneVrNo_ForPurchaseCancel", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                Dim gRtn As String = Edit_For_PurchaseCancel(dt)
                If gRtn <> "" Then
                    With FrmNoData
                        .data_ = gRtn
                        .ShowDialog()
                    End With
                    Exit Sub
                Else
                    With FrmComplete
                        .lblData.Text = "Purchase Cancel Complete!"
                        .ShowDialog()
                    End With

                    Try
                        Dgv_Vr.Rows.Remove(Dgv_Vr.CurrentRow)
                    Catch ex As Exception
                        Dgv_Vr.Rows.Clear()
                    End Try
                    txtClrs()
                End If
                '############

            End If
        Catch ex As Exception
            With FrmNoData
                .data_ = ex.Message
                .ShowDialog()
            End With
        End Try
        Me.Cursor = Cursors.Arrow
    End Sub
    Public Function Edit_For_PurchaseCancel(ByVal dt_ As DataTable) As String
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

            Dim VrNo As String = dt_.Rows(0).Item("VNo").ToString
            Dim Store As String = dt_.Rows(0).Item("Store").ToString
            Dim IDate As String = dt_.Rows(0).Item("IDate").ToString
            Dim isConsign_ As Integer = dt_.Rows(0).Item("isConsig")
            Dim isOpening_ As Integer = dt_.Rows(0).Item("isOpening")
            'If is_ImeiUsed Then
            '    For j As Integer = 0 To dt_.Rows().Count - 1
            '        With dt_.Rows(j)
            '            If .Item("Edit") = 1 And .Item("IMEI").ToString = "IMEI" Then
            '                Dim imei() As String = .Item("Org_IMEI").ToString.Split("£") 'ဒီ အတွက်ကျန်
            '                Dim Qty As Double = .Item("Qty") ' (.Item("OrgQty") - .Item("MinusQty"))
            '                If (imei.Count - 1) <> Qty Then
            '                    Return ("ဖုန်းအရေအတွက်နှင့် IMEI အရေအတွက် မတူပါ။ အမည်၊ " & dt_.Rows(j).Item("StockName").ToString)
            '                End If
            '            End If
            '        End With
            '    Next
            'End If
            'For i As Integer = 0 To dt_.Rows().Count - 1
            '    With dt_.Rows(i)
            '        'If .Item("Edit") = 1 Then
            '        Dim DefQty As Double = .Item("Qty")
            '        Dim K_Bcode As String = .Item("Barcode").ToString
            '        If DefQty <> 0 Then
            '                If is_ExpiredUsed = False And is_ImeiUsed And .Item("del_IMEI").ToString <> "" Then ' del_IMEI -  'ဒီ အတွက်ကျန်
            '                    Dim g As String = ""
            '                    Dim jsonObject As New JObject()
            '                    jsonObject("RegKey") = RegKey
            '                    jsonObject("K_Bcode") = K_Bcode
            '                    jsonObject("VrNo") = VrNo
            '                    jsonObject("cell23") = .Item("del_IMEI").ToString 'ဒီ အတွက်ကျန်
            '                    Dim jsonToSend As String = jsonObject.ToString()
            '                    Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Purchase/sp_Purchase_Return_IMEI_PreCheck_2", jsonToSend)
            '                    If api.Success Then
            '                        g = api.val_1
            '                    Else
            '                        Return api.ErrorCode
            '                    End If
            '                    If g <> "" Then
            '                        Return ("နုတ်မည့် IMEI သည် ဆိုင်လက်ကျန်တွင်မရှိပါ။ အမည်၊  " & dt_Refund.Rows(i).Item("StockName").ToString)
            '                    End If
            '                End If
            '            End If
            '        'End If
            '    End With
            'Next
            'Dim ReFundAmt As Double = DefAmt
            'End Back
            'ဒီ နေရာက စပြီး api ရေးရမယ်

            Dim orderListnew As New List(Of Dictionary(Of String, String))()
            For i As Integer = 0 To dt_.Rows().Count - 1
                With dt_.Rows(i)
                    'If .Item("Edit") = 1 Then
                    Dim map As New Dictionary(Of String, String)()
                    map("DefQty") = .Item("Qty")
                    map("K_Bcode") = .Item("Barcode").ToString
                    map("AID") = .Item("AID")
                    map("K_BPrice") = .Item("bPrice") 'Price , FPrice
                    map("expDate") = .Item("ExpDate").ToString
                    map("Cells23") = "" '.Item("del_IMEI").ToString  'ဒီ အတွက်ကျန်
                    orderListnew.Add(map)
                    'End If
                End With
            Next
            'If isCrdeit_ = True Then 'true ဆိုရင် ငွေ ပြန်မအမ်းတော့ဘူး /  false လက်ငင် - ငွေပြန်အမ်း
            '    ReFundAmt = 0
            'End If

            'SELECT        TOP (200) AID, IDate, VNo, Barcode, StockName, Catg, Qty, Price, Store, SID, rKey, Remark, AVrID, UName, FPrice, CuryRate,
            'ExpDate, rRemark, bankName, SubCatg, BrdnName, isReturn, isCreditPurchase, Staff, Counter,
            'Cashier, Device, isConsig, ITime, RDate, RQty, VrPaid, Division, Town, ConQty, ConPaidQty, FifoQty, isFOC,
            'Discount, isOpening, isTransfer, FrmStore, TrnRemark, TrndQty, TrnIMEI, TrnExpDate
            'From TblPurchase

            Dim jsonObjectnew As New JObject()
            jsonObjectnew("Currency_Rate") = Currency_Rate.ToString
            jsonObjectnew("Selected_SalePerson") = Selected_SalePerson
            jsonObjectnew("LoginDate") = LoginDate.ToString("yyyy-MM-dd")
            jsonObjectnew("RegKey") = RegKey
            jsonObjectnew("Store") = Store
            jsonObjectnew("is_ImeiUsed") = is_ImeiUsed.ToString
            jsonObjectnew("isConsign_") = isConsign_.ToString
            jsonObjectnew("is_ExpiredUsed") = is_ExpiredUsed.ToString
            jsonObjectnew("VrNo") = VrNo
            jsonObjectnew("LoginStore") = LoginStore
            jsonObjectnew("LoginCashAccount") = LoginCashAccount
            jsonObjectnew("RegAcNo") = RegAcNo
            jsonObjectnew("address") = JArray.FromObject(orderListnew)
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/Edit_Cancel_Purchaseing", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    Return ""
                Else
                    Return responseDictnew("message").ToString()
                End If
            End If
        Catch ex As Exception
            Return ex.Message
        End Try
        Return "No. Data!"
    End Function
    '===========================================
    Public Function Edit_MMK_Purchaseing(ByVal rmk As String, ByVal type As String, ByVal isCrdPurchase As Integer, ByVal b_SAID As Integer,
                                    ByVal isCrdeit_ As Boolean, ByVal CashBank As String,
                                    Optional ByVal returnNo As String = Nothing,
                                    Optional ByVal returnAmount As Decimal = 0D,
                                    Optional ByVal returnPayments As List(Of PurchaseReturnPaymentSplitRow) = Nothing) ', ByVal DelStd_ As Boolean)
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
            'Dim isCrdPurchase As Integer = dt_Refund.Rows(0).Item("isCreditPurchase") ' Dgv_Refund.Rows(0).Cells(13).Value '"isCreditPurchase"
            Dim IDate As String = dt_Refund.Rows(0).Item("IDate").ToString '  Dgv_Refund.Rows(0).Cells(19).Value.ToString() ' "IDate"'
            Dim isConsign_ As Integer = dt_Refund.Rows(0).Item("isConsig") ' Dgv_Refund.Rows(0).Cells(22).Value '"isConsig"
            Dim isOpening_ As Integer = dt_Refund.Rows(0).Item("isOpening")
            'Dim b_SAID As Integer = dt_Refund.Rows(0).Item("SID") ' Dgv_Refund.Rows(0).Cells(10).Value '"SID"
            If is_ImeiUsed Then
                For j As Integer = 0 To dt_Refund.Rows().Count - 1
                    With dt_Refund.Rows(j)
                        If .Item("Edit") = 1 And .Item("IMEI").ToString = "IMEI" Then
                            Dim imei() As String = .Item("Org_IMEI").ToString.Split("£") ' .Cells(24).Value.ToString.Split("£") ' "Org_IMEI"
                            Dim Qty As Double = (.Item("OrgQty") - .Item("MinusQty")) '.Cells(2).Value '"Qty"
                            If (imei.Count - 1) <> Qty Then
                                With FrmNoData
                                    .data_ = ("ဖုန်းအရေအတွက်နှင့် IMEI အရေအတွက် မတူပါ။ အမည်၊ " & dt_Refund.Rows(j).Item("StockName").ToString)
                                    .ShowDialog()
                                End With
                                'MsgBox("ဖုန်းအရေအတွက်နှင့် IMEI အရေအတွက် မတူပါ။ အမည်၊ " & .Item("StockName").ToString) '.Cells(1).Value.ToString)
                                Return False
                            End If
                        End If
                    End With
                Next
            End If
            'Dim CashBank As String = ""
            'Dim isCrdeit_ As Boolean = False
            ''Start
            'If isCrdPurchase = 1 And b_SAID <> 0 Then
            '    With FrmReturnCashOrCreditvb
            '        .ShowDialog()
            '        isCrdeit_ = .isCredit
            '    End With
            'End If
            'End
            'If isCrdeit_ = False Then ' false လက်ငင် - ငွေပြန်အမ်း
            '    With FrmRefundCashBank
            '        .ShowDialog()
            '        If .isReturn = False Then Exit Sub
            '        CashBank = .cboBankName.Text
            '    End With
            'End If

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
                                Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Purchase/sp_Purchase_Return_IMEI_PreCheck_2", jsonToSend)
                                If api.Success Then
                                    g = api.val_1
                                Else
                                    With FrmNoData
                                        .data_ = api.ErrorCode
                                        .ShowDialog()
                                    End With
                                    'MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                                    Return False
                                End If
                                If g <> "" Then
                                    With FrmNoData
                                        .data_ = ("နုတ်မည့် IMEI သည် ဆိုင်လက်ကျန်တွင်မရှိပါ။ အမည်၊  " & dt_Refund.Rows(i).Item("StockName").ToString)
                                        .ShowDialog()
                                    End With
                                    'MsgBox("နုတ်မည့် IMEI သည် ဆိုင်လက်ကျန်တွင်မရှိပါ။ အမည်၊  " & .Item("StockName").ToString) ' .Cells(1).Value.ToString)
                                    Return False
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
            'End Back
            'ဒီ နေရာက စပြီး api ရေးရမယ်
            Dim orderListnew As New List(Of Dictionary(Of String, String))()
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
                        If .Table.Columns.Contains("PurchaseLineId") AndAlso Not Convert.IsDBNull(.Item("PurchaseLineId")) Then
                            map("PurchaseLineId") = .Item("PurchaseLineId").ToString()
                        End If
                        orderListnew.Add(map)
                    End If
                End With
            Next

            Dim hasReturnFinance As Boolean = returnAmount > 0D
            If Not hasReturnFinance AndAlso isCrdeit_ = True Then 'Legacy path only
                ReFundAmt = 0
            End If
            If hasReturnFinance Then
                ReFundAmt = 0
                If returnPayments IsNot Nothing Then
                    For Each payment As PurchaseReturnPaymentSplitRow In returnPayments
                        ReFundAmt += CDbl(payment.Amount)
                    Next
                End If
                If returnAmount <= 0D Then returnAmount = CDec(DefAmt)
            End If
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
            jsonObjectnew("LogType") = type ' rtnType
            jsonObjectnew("isOpening") = isOpening_
            jsonObjectnew("address") = JArray.FromObject(orderListnew)
            If Not String.IsNullOrWhiteSpace(returnNo) Then jsonObjectnew("purchaseReturnNo") = returnNo

            If hasReturnFinance Then
                Dim finance As New JObject()
                finance("returnNo") = returnNo
                finance("returnAmount") = returnAmount
                Dim paymentArray As New JArray()
                If returnPayments IsNot Nothing Then
                    Dim paymentNo As Integer = 1
                    For Each payment As PurchaseReturnPaymentSplitRow In returnPayments
                        Dim paymentJson As New JObject()
                        paymentJson("paymentNo") = paymentNo
                        paymentJson("paymentMethod") = payment.PaymentMethod
                        If String.Equals(payment.PaymentMethod, "CASH", StringComparison.OrdinalIgnoreCase) Then
                            paymentJson("cashAccountId") = payment.PaymentAccountId
                            paymentJson("financialAccountId") = JValue.CreateNull()
                        Else
                            paymentJson("cashAccountId") = JValue.CreateNull()
                            paymentJson("financialAccountId") = payment.PaymentAccountId
                        End If
                        paymentJson("amount") = payment.Amount
                        If String.IsNullOrWhiteSpace(payment.ReferenceNo) Then
                            paymentJson("referenceNo") = JValue.CreateNull()
                        Else
                            paymentJson("referenceNo") = payment.ReferenceNo
                        End If
                        paymentJson("remark") = JValue.CreateNull()
                        paymentArray.Add(paymentJson)
                        paymentNo += 1
                    Next
                End If
                finance("payments") = paymentArray
                jsonObjectnew("returnFinance") = finance
            End If
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/Edit_MMK_Purchaseing", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    Try
                        Dgv_Vr.Rows.Remove(Dgv_Vr.CurrentRow)
                    Catch ex As Exception
                        Dgv_Vr.Rows.Clear()
                    End Try
                    txtClrs()
                End If
                With FrmNoData
                    .data_ = responseDictnew("message").ToString()
                    .ShowDialog()
                End With
                'MsgBox(responseDictnew("message").ToString())
                Return Convert.ToInt32(responseDictnew("std")) = 0
            End If
        Catch ex As Exception
            With FrmNoData
                .data_ = (ex.Message)
                .ShowDialog()
            End With
            'MsgBox(ex.Message)
            Return False
        End Try
        Return False
    End Function
    Private Sub txtClrs()
        dt_Refund.Rows.Clear()
        Dgv_Refund.Rows.Clear()
        lbl_Name.Text = ""
        lbl_Amount.Text = ""
        lbl_SalePerson.Text = ""
        lbl_CashBank.Text = ""

        'Dgv_Refund.Columns(7).Visible = False
        'Dgv_Refund.Columns(6).Visible = False
        SelectedVouNo = ""
    End Sub
    Public Sub Edit_Currency_Purchaseing(ByVal rmk As String, ByVal type As String,
                                         Optional ByVal returnNo As String = Nothing)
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
                                With FrmNoData
                                    .data_ = ("ဖုန်းအရေအတွက်နှင့် IMEI အရေအတွက် မတူပါ။ အမည်၊ " & dt_Refund.Rows(i).Item("StockName").ToString)
                                    .ShowDialog()
                                End With
                                'MsgBox("ဖုန်းအရေအတွက်နှင့် IMEI အရေအတွက် မတူပါ။ အမည်၊ " & .Item("StockName").ToString) ' .Cells(1).Value.ToString)
                                Exit Sub
                            End If
                        End If
                    End With
                Next
            End If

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
                                Dim g As String = ""
                                Dim jsonObject As New JObject()
                                jsonObject("RegKey") = RegKey
                                jsonObject("K_Bcode") = K_Bcode
                                jsonObject("VrNo") = VrNo
                                jsonObject("cell23") = .Item("del_IMEI").ToString '  .Cells(23).Value.ToString ' "del_IMEI"
                                Dim jsonToSend As String = jsonObject.ToString()
                                Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Purchase/sp_Purchase_Return_IMEI_PreCheck_2", jsonToSend)
                                If api.Success Then
                                    g = api.val_1
                                Else
                                    With FrmNoData
                                        .data_ = api.ErrorCode
                                        .ShowDialog()
                                    End With
                                    'MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                                    Exit Sub
                                End If

                                If g <> "" Then
                                    With FrmNoData
                                        .data_ = ("နုတ်မည့် IMEI သည် ဆိုင်လက်ကျန်တွင်မရှိပါ။ အမည်၊  " & dt_Refund.Rows(i).Item("StockName").ToString)
                                        .ShowDialog()
                                    End With
                                    'MsgBox("နုတ်မည့် IMEI သည် ဆိုင်လက်ကျန်တွင်မရှိပါ။ အမည်၊  " & .Item("StockName").ToString) '.Cells(1).Value.ToString)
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
                        If .Table.Columns.Contains("PurchaseLineId") AndAlso Not Convert.IsDBNull(.Item("PurchaseLineId")) Then
                            map("PurchaseLineId") = .Item("PurchaseLineId").ToString()
                        End If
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
            jsonObjectnew("LoginStore") = LoginStore
            jsonObjectnew("LoginCashAccount") = LoginCashAccount
            jsonObjectnew("RegAcNo") = RegAcNo
            jsonObjectnew("LogType") = type
            jsonObjectnew("address") = JArray.FromObject(orderListnew)
            If Not String.IsNullOrWhiteSpace(returnNo) Then jsonObjectnew("purchaseReturnNo") = returnNo
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/Edit_Currency_Purchaseing", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    Try
                        Dgv_Vr.Rows.Remove(Dgv_Vr.CurrentRow)
                    Catch ex As Exception
                        Dgv_Vr.Rows.Clear()
                    End Try
                    txtClrs()
                End If
                With FrmNoData
                    .data_ = responseDictnew("message").ToString()
                    .ShowDialog()
                End With
                'MsgBox(responseDictnew("message").ToString())
            End If
        Catch ex As Exception
            With FrmNoData
                .data_ = ex.Message
                .ShowDialog()
            End With
            'MsgBox(ex.Message)
        End Try
    End Sub
    '===========================================
    'Public Sub Edit_Purchaseing(ByVal rmk As String) ', ByVal DelStd As Boolean)
    '    Try
    '        If is_StockQtyNoSale = False Then
    '            If Intr_Condi = True Then
    '                Dim BStr As String = ""
    '                Dim QStr As String = ""
    '                Dim pQtyStr As String = ""
    '                Dim SStr As String = ""
    '                Dim pAidStr As String = ""

    '                Dim orderListnew As New List(Of Dictionary(Of String, String))()
    '                Dim jsonObjectnew As New JObject()

    '                For j As Integer = 0 To dt_Refund.Rows().Count - 1
    '                    With dt_Refund.Rows(j)
    '                        If .Item("Edit") = 1 Then
    '                            Dim K_BCode As String = .Item("Barcode").ToString '  .Cells(8).Value ' "Barcode"
    '                            Dim K_Store As String = .Item("Store").ToString '  .Cells(9).Value ' "Store"
    '                            Dim DefQty As Double = .Item("MinusQty") '  .Cells(16).Value - .Cells(2).Value '"OrgQty"  "Qty"
    '                            Dim AID As Integer = .Item("AID") ' .Cells(12).Value '"AID"
    '                            If K_BCode <> "" Then
    '                                Dim map As New Dictionary(Of String, String)()
    '                                map("K_BCode") = K_BCode.ToString
    '                                map("DefQty") = Math.Round(DefQty, 5)
    '                                map("K_Store") = K_Store
    '                                map("RegKey") = RegKey
    '                                map("AID") = AID.ToString
    '                                orderListnew.Add(map)
    '                            End If
    '                        End If
    '                    End With
    '                Next
    '                jsonObjectnew("RegKey") = RegKey
    '                jsonObjectnew("address") = JArray.FromObject(orderListnew)
    '                Dim jsonToSendnew As String = jsonObjectnew.ToString()
    '                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/PVr_CheckPRtnInQty", jsonToSendnew)
    '                Dim Str As String = ""
    '                If responseDictnew.ContainsKey("message") Then Str = responseDictnew("message").ToString()
    '                If Str <> "" Then
    '                    MsgBox("နုတ်မည့် အရေအတွက် မလုံလောက်ပါ Barcode " & Str)
    '                    Exit Sub
    '                End If
    '            Else
    '                MsgBox("Offline mode ဖြင့် သုံးမရပါ")
    '                Exit Sub
    '            End If
    '        End If

    '        If Intr_Condi = True Then
    '            Dim isCuryPurchase As Integer = dt_Refund.Rows(0).Item("isCurrencyPurchase") ' Dgv_Refund.Rows(0).Cells(14).Value ' "isCurrencyPurchase"
    '            If isCuryPurchase = 0 Then
    '                Edit_MMK_Purchaseing(rmk)
    '            Else
    '                Edit_Currency_Purchaseing(rmk)
    '            End If

    '            lblName.Text = ""
    '            lblAmount.Text = ""
    '            lblSalePerson.Text = ""
    '            lblCashBank.Text = ""

    '            Dgv_Refund.Columns(7).Visible = False
    '            Dgv_Refund.Columns(8).Visible = False
    '            Dgv_Refund.Columns(6).Visible = False
    '            isRefund = False
    '            rtnType = ""
    '            SelectedVouNo = ""
    '        Else
    '            MsgBox("Offline mode ဖြင့် သုံးမရပါ")
    '        End If
    '    Catch ex As Exception
    '        MsgBox(ex.Message)
    '    End Try
    'End Sub
    'Public Async Sub Edit_MMK_Purchaseing(ByVal rmk As String) ', ByVal DelStd_ As Boolean)
    '    Try
    '        Dim dt_Exp As New DataTable()
    '        dt_Exp.Columns.Add("Barcode", GetType(String))
    '        dt_Exp.Columns.Add("Qty", GetType(Double))
    '        dt_Exp.Columns.Add("Store", GetType(String))
    '        dt_Exp.Columns.Add("rKey", GetType(String))
    '        dt_Exp.Columns.Add("ExpDate", GetType(String))

    '        Dim dt_IMEI As New DataTable()
    '        dt_IMEI.Columns.Add("BCode", GetType(String))
    '        dt_IMEI.Columns.Add("VNo", GetType(Double))
    '        dt_IMEI.Columns.Add("imeiList", GetType(String))
    '        dt_IMEI.Columns.Add("rKey", GetType(String))

    '        Dim DefAmt As Double = 0
    '        Dim VrNo As String = dt_Refund.Rows(0).Item("VNo").ToString ' Dgv_Refund.Rows(0).Cells(7).Value.ToString '"VNo"
    '        Dim Store As String = dt_Refund.Rows(0).Item("Store").ToString '  Dgv_Refund.Rows(0).Cells(9).Value.ToString '"Store"
    '        Dim isCrdPurchase As Integer = dt_Refund.Rows(0).Item("isCreditPurchase") ' Dgv_Refund.Rows(0).Cells(13).Value '"isCreditPurchase"
    '        Dim IDate As String = dt_Refund.Rows(0).Item("IDate").ToString '  Dgv_Refund.Rows(0).Cells(19).Value.ToString() ' "IDate"'
    '        Dim isConsign_ As Integer = dt_Refund.Rows(0).Item("isConsig") ' Dgv_Refund.Rows(0).Cells(22).Value '"isConsig"
    '        Dim isOpening_ As Integer = dt_Refund.Rows(0).Item("isOpening")
    '        Dim b_SAID As Integer = dt_Refund.Rows(0).Item("SID") ' Dgv_Refund.Rows(0).Cells(10).Value '"SID"

    '        If is_ImeiUsed Then
    '            For j As Integer = 0 To dt_Refund.Rows().Count - 1
    '                With dt_Refund.Rows(j)
    '                    If .Item("Edit") = 1 And .Item("IMEI").ToString = "IMEI" Then
    '                        Dim imei() As String = .Item("Org_IMEI").ToString.Split("£") ' .Cells(24).Value.ToString.Split("£") ' "Org_IMEI"
    '                        Dim Qty As Double = (.Item("OrgQty") - .Item("MinusQty")) '.Cells(2).Value '"Qty"
    '                        If (imei.Count - 1) <> Qty Then
    '                            MsgBox("ဖုန်းအရေအတွက်နှင့် IMEI အရေအတွက် မတူပါ။ အမည်၊ " & .Item("StockName").ToString) '.Cells(1).Value.ToString)
    '                            Exit Sub
    '                        End If
    '                    End If
    '                End With
    '            Next
    '        End If
    '        Dim CashBank As String = ""
    '        Dim isCrdeit_ As Boolean = False
    '        'Start
    '        If isCrdPurchase = 1 And b_SAID <> 0 Then
    '            With FrmReturnCashOrCreditvb
    '                .ShowDialog()
    '                isCrdeit_ = .isCredit
    '            End With
    '        End If
    '        'End
    '        If isCrdeit_ = False Then ' false လက်ငင် - ငွေပြန်အမ်း
    '            With FrmRefundCashBank
    '                .ShowDialog()
    '                If .isReturn = False Then Exit Sub
    '                CashBank = .cboBankName.Text
    '            End With
    '        End If

    '        For i As Integer = 0 To dt_Refund.Rows().Count - 1
    '            With dt_Refund.Rows(i)
    '                If .Item("Edit") = 1 Then
    '                    Dim DefQty As Double = .Item("MinusQty") ' .Cells(16).Value - .Cells(2).Value '"OrgQty" "Qty"
    '                    Dim K_BPrice As Double = .Item("bPrice") ' .Cells(4).Value ' "bPrice"
    '                    Dim K_OrgPrice As Double = .Item("OrgPrice") '.Cells(17).Value '"OrgPrice"
    '                    Dim isFOc As Integer = .Item("isFOC") ' .Cells(25).Value ' "isFOC"
    '                    Dim K_Bcode As String = .Item("Barcode").ToString ' .Cells(8).Value 'Barcode
    '                    If DefQty <> 0 Then
    '                        If is_ExpiredUsed = False And is_ImeiUsed And .Item("del_IMEI").ToString <> "" Then '  .Cells(23).Value.ToString <> "" Then '"del_IMEI"
    '                            Dim g As String = ""
    '                            Dim jsonObject As New JObject()
    '                            jsonObject("RegKey") = RegKey
    '                            jsonObject("K_Bcode") = K_Bcode
    '                            jsonObject("VrNo") = VrNo
    '                            jsonObject("cell23") = .Item("del_IMEI").ToString ' .Cells(23).Value.ToString '"del_IMEI"
    '                            Dim jsonToSend As String = jsonObject.ToString()
    '                            Dim api As ApiResult = Await PostJsonToApi_DT("Purchase/sp_Purchase_Return_IMEI_PreCheck_2", jsonToSend)
    '                            If api.Success Then
    '                                g = api.val_1
    '                            Else
    '                                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
    '                                Exit Sub
    '                            End If
    '                            If g <> "" Then
    '                                MsgBox("နုတ်မည့် IMEI သည် ဆိုင်လက်ကျန်တွင်မရှိပါ။ အမည်၊  " & .Item("StockName").ToString) ' .Cells(1).Value.ToString)
    '                                Exit Sub
    '                            End If
    '                        End If
    '                        If isFOc = 0 Then DefAmt += DefQty * K_BPrice
    '                    Else
    '                        If isFOc = 0 Then DefAmt += (.Item("OrgQty") - .Item("MinusQty")) * (K_OrgPrice - K_BPrice) '  .Cells(2).Value * (K_OrgPrice - K_BPrice)
    '                    End If
    '                End If
    '            End With
    '        Next
    '        Dim ReFundAmt As Double = DefAmt
    '        Dim orderListnew As New List(Of Dictionary(Of String, String))()
    '        For i As Integer = 0 To dt_Refund.Rows().Count - 1
    '            With dt_Refund.Rows(i)
    '                If .Item("Edit") = 1 Then
    '                    Dim map As New Dictionary(Of String, String)()
    '                    map("DefQty") = .Item("MinusQty") ' (.Cells(16).Value - .Cells(2).Value).ToString '"OrgQty" "Qty"
    '                    map("K_Bcode") = .Item("Barcode").ToString ' .Cells(8).Value.ToString() '"Barcode"
    '                    map("AID") = .Item("AID") ' .Cells(12).Value.ToString() 'AID
    '                    map("K_BPrice") = .Item("bPrice") ' .Cells(4).Value.ToString() '"bPrice"
    '                    map("expDate") = .Item("ExpDate").ToString '.Cells(18).Value.ToString() ' "ExpDate"
    '                    map("Cells23") = .Item("del_IMEI").ToString ' .Cells(23).Value.ToString() ' "del_IMEI"
    '                    orderListnew.Add(map)
    '                End If
    '            End With
    '        Next

    '        If isCrdeit_ = True Then 'true ဆိုရင် ငွေ ပြန်မအမ်းတော့ဘူး /  false လက်ငင် - ငွေပြန်အမ်း
    '            ReFundAmt = 0
    '        End If
    '        Dim jsonObjectnew As New JObject()
    '        jsonObjectnew("Currency_Rate") = Currency_Rate.ToString
    '        jsonObjectnew("Rmk") = rmk
    '        jsonObjectnew("CashBank") = CashBank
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
    '        jsonObjectnew("isOpening") = isOpening_
    '        jsonObjectnew("address") = JArray.FromObject(orderListnew)
    '        Dim jsonToSendnew As String = jsonObjectnew.ToString()
    '        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/Edit_MMK_Purchaseing", jsonToSendnew)
    '        If responseDictnew.ContainsKey("message") Then
    '            If responseDictnew("std") = 0 Then
    '                Try
    '                    Dgv_Vr.Rows.Remove(Dgv_Vr.CurrentRow)
    '                Catch ex As Exception
    '                    Dgv_Vr.Rows.Clear()
    '                End Try
    '                dt_Refund.Rows.Clear()
    '                DgvRefund.Rows.Clear()
    '                btnOk.Visible = False
    '                btnDeleteVou.Visible = False
    '            End If
    '            MsgBox(responseDictnew("message").ToString())
    '        End If
    '    Catch ex As Exception
    '        MsgBox(ex.Message)
    '    End Try
    'End Sub
    'Public Async Sub Edit_Currency_Purchaseing(ByVal rmk As String)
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
    '        Dim VrNo As String = dt_Refund.Rows(0).Item("VNo").ToString ' Dgv_Refund.Rows(0).Cells(7).Value.ToString ' "VNo"
    '        Dim Store As String = dt_Refund.Rows(0).Item("Store").ToString '  Dgv_Refund.Rows(0).Cells(9).Value.ToString '"Store"
    '        Dim IDate As String = dt_Refund.Rows(0).Item("IDate").ToString ' Dgv_Refund.Rows(0).Cells(19).Value.ToString() '  "IDate"
    '        Dim isConsign_ As Integer = dt_Refund.Rows(0).Item("isConsig") ' Dgv_Refund.Rows(0).Cells(22).Value '"isConsig"
    '        '---Pre Calculating
    '        If is_ImeiUsed Then
    '            For i As Integer = 0 To dt_Refund.Rows().Count - 1
    '                With dt_Refund.Rows(i)
    '                    If .Item("Edit") = 1 And .Item("IMEI").ToString = "IMEI" Then
    '                        Dim imei() As String = .Item("Org_IMEI").ToString.Split("£") ' .Cells(24).Value.ToString.Split("£") '"Org_IMEI"
    '                        Dim Qty As Double = (.Item("OrgQty") - .Item("MinusQty")) ' .Cells(2).Value 'Qty
    '                        If (imei.Count - 1) <> Qty Then
    '                            MsgBox("ဖုန်းအရေအတွက်နှင့် IMEI အရေအတွက် မတူပါ။ အမည်၊ " & .Item("StockName").ToString) ' .Cells(1).Value.ToString)
    '                            Exit Sub
    '                        End If
    '                    End If
    '                End With
    '            Next
    '        End If

    '        For i As Integer = 0 To dt_Refund.Rows().Count - 1
    '            With dt_Refund.Rows(i)
    '                If .Item("Edit") = 1 Then
    '                    Dim DefQty As Double = .Item("MinusQty") ' .Cells(16).Value - .Cells(2).Value ' "OrgQty" "Qty"
    '                    Dim K_Bcode As String = .Item("Barcode").ToString ' .Cells(8).Value ' "Barcode"
    '                    Dim K_BPrice As Double = .Item("bPrice") '.Cells(4).Value ' "bPrice"
    '                    Dim K_OrgPrice As Double = .Item("OrgPrice") ' .Cells(17).Value ' "OrgPrice"
    '                    Dim isFOc As Integer = .Item("isFOC") ' .Cells(25).Value ' "isFOC"
    '                    If DefQty <> 0 Then
    '                        If is_ExpiredUsed = False And is_ImeiUsed And .Item("del_IMEI").ToString <> "" Then
    '                            Dim g As String = ""
    '                            Dim jsonObject As New JObject()
    '                            jsonObject("RegKey") = RegKey
    '                            jsonObject("K_Bcode") = K_Bcode
    '                            jsonObject("VrNo") = VrNo
    '                            jsonObject("cell23") = .Item("del_IMEI").ToString '  .Cells(23).Value.ToString ' "del_IMEI"
    '                            Dim jsonToSend As String = jsonObject.ToString()
    '                            Dim api As ApiResult = Await PostJsonToApi_DT("Purchase/sp_Purchase_Return_IMEI_PreCheck_2", jsonToSend)
    '                            If api.Success Then
    '                                g = api.val_1
    '                            Else
    '                                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
    '                                Exit Sub
    '                            End If

    '                            If g <> "" Then
    '                                MsgBox("နုတ်မည့် IMEI သည် ဆိုင်လက်ကျန်တွင်မရှိပါ။ အမည်၊  " & .Item("StockName").ToString) '.Cells(1).Value.ToString)
    '                                Exit Sub
    '                            End If
    '                        End If
    '                        If isFOc = 0 Then DefAmtF += DefQty * K_BPrice
    '                    Else
    '                        If isFOc = 0 Then DefAmtF += (.Item("OrgQty") - .Item("MinusQty")) * (K_OrgPrice - K_BPrice)
    '                    End If
    '                End If
    '            End With
    '        Next

    '        Dim ReFundAmt As Double = DefAmtF
    '        Dim orderListnew As New List(Of Dictionary(Of String, String))()
    '        For i As Integer = 0 To dt_Refund.Rows().Count - 1
    '            With dt_Refund.Rows(i)
    '                If .Item("Edit") = 1 Then
    '                    Dim map As New Dictionary(Of String, String)()
    '                    map("DefQty") = .Item("MinusQty") ' (.Cells(16).Value - .Cells(2).Value).ToString '"OrgQty" "Qty"
    '                    map("K_Bcode") = .Item("Barcode").ToString ' .Cells(8).Value.ToString() '"Barcode"
    '                    map("AID") = .Item("AID") ' .Cells(12).Value.ToString() 'AID
    '                    map("K_BPrice") = .Item("bPrice") ' .Cells(4).Value.ToString() '"bPrice"
    '                    map("expDate") = .Item("ExpDate").ToString '.Cells(18).Value.ToString() ' "ExpDate"
    '                    map("Cells23") = .Item("del_IMEI").ToString ' .Cells(23).Value.ToString() ' "del_IMEI"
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
    '        'jsonObjectnew("b_SAID") = b_SAID.ToString
    '        jsonObjectnew("LoginStore") = LoginStore
    '        jsonObjectnew("LoginCashAccount") = LoginCashAccount
    '        'jsonObjectnew("isCrdPurchase") = isCrdPurchase.ToString
    '        jsonObjectnew("RegAcNo") = RegAcNo
    '        jsonObjectnew("LogType") = rtnType
    '        jsonObjectnew("address") = JArray.FromObject(orderListnew)
    '        Dim jsonToSendnew As String = jsonObjectnew.ToString()
    '        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/Edit_Currency_Purchaseing", jsonToSendnew)
    '        If responseDictnew.ContainsKey("message") Then
    '            If responseDictnew("std") = 0 Then
    '                Try
    '                    Dgv_Vr.Rows.Remove(Dgv_Vr.CurrentRow)
    '                Catch ex As Exception
    '                    Dgv_Vr.Rows.Clear()
    '                End Try
    '                dt_Refund.Rows.Clear()
    '                'DgvRefundedItem.Rows.Clear()
    '                DgvRefund.Rows.Clear()
    '                btnOk.Visible = False
    '                btnDeleteVou.Visible = False
    '            End If
    '            'FrmSaleComplete.ShowToast(responseDictnew("message").ToString(), "Message")
    '            MsgBox(responseDictnew("message").ToString())
    '        End If
    '    Catch ex As Exception
    '        MsgBox(ex.Message)
    '    End Try
    'End Sub
End Class

'Imports System.Runtime.CompilerServices
'Imports System.Threading
'Imports System.Web.Services.Description
'Imports Newtonsoft.Json.Linq
'Public Class UC_PVr
'    Public U As UC_PVr
'    Public Shared Dgv_Vr As DataGridView
'    Public Shared Dgv_Refund As DataGridView

'    'Public Shared btnOk As PictureBox
'    Dim V_lbl() As String
'    Dim Lbl_Dta() As String
'    Dim Lbl_P() As String
'    'Public rtnType As String
'    'Private isRefund As Boolean
'    Public Shared dt_Refund As DataTable = New DataTable()
'    Public SelectedVouNo As String
'    Public Shared lbl_Name, lbl_Amount, lbl_SalePerson, lbl_CashBank As Label

'    Public Sub New()
'        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
'            Exit Sub
'        End If
'        InitializeComponent()
'        U = Me
'    End Sub
'    Public Sub LoadIni()
'        CtrlAdd()
'        MstSaleOption.Hide()
'        DgvRefund.DataSource = Nothing
'        lblName.Text = ""
'        lblAmount.Text = ""
'        lblSalePerson.Text = ""
'        lblCashBank.Text = ""

'        DesignDGV(DgvVr)
'        DesignDGV(DgvRefund)

'        Dgv_Refund.Columns(7).Visible = is_ImeiUsed
'        Dgv_Refund.Columns(6).Visible = is_ExpiredUsed

'        'MenuStrip1.Font = Ft11
'        'MenuStrip1.ForeColor = Color.White
'        'MenuStrip1.Items.Clear()
'        ''MenuStrip1.Items.Add("ဘောင်ချာပြန်ထုတ်ရန်", Nothing, New EventHandler(AddressOf Dele))
'        'MenuStrip1.Items.Add("အဝယ်ပြန်ပို့ရန်", Nothing, New EventHandler(AddressOf SRtn)) 'IMEI များ အဝယ် ပြန်ပို့ အတွက် ကျန်
'        'MenuStrip1.Items.Add("CASH / BANK ပြင်ရန်", Nothing, New EventHandler(AddressOf ChangeCashBank))
'        'MenuStrip1.Items.Add("ဝန်ထမ်းအမည်ပြောင်းထည့်ရန်", Nothing, New EventHandler(AddressOf ChangeCashier))
'        'MenuStrip1.Hide()
'        Dgv_Vr.DataSource = Nothing

'        If x_VrInPoint = True Then
'            Dgv_Vr.Columns(6).DefaultCellStyle.Format = "N2"

'            Dgv_Refund.Columns(4).DefaultCellStyle.Format = "N2"
'            Dgv_Refund.Columns(5).DefaultCellStyle.Format = "N2"
'        Else
'            Dgv_Vr.Columns(6).DefaultCellStyle.Format = "N0"

'            Dgv_Refund.Columns(4).DefaultCellStyle.Format = "N0"
'            Dgv_Refund.Columns(5).DefaultCellStyle.Format = "N0"
'        End If

'        If dt_Refund.Columns.Count = 0 Then
'            dt_Refund.Columns.AddRange(New DataColumn() {
'      New DataColumn("AID", GetType(Integer)),
'      New DataColumn("StockName", GetType(String)),
'       New DataColumn("UName", GetType(String)),     ' New DataColumn("Qty", GetType(Double)),
'      New DataColumn("bPrice", GetType(Double)),
'         New DataColumn("CSign", GetType(String)),
'         New DataColumn("VNo", GetType(String)),
'          New DataColumn("Barcode", GetType(String)),
'           New DataColumn("Store", GetType(String)),
'            New DataColumn("SID", GetType(Integer)),
'             New DataColumn("SName", GetType(String)),
'              New DataColumn("isCreditPurchase", GetType(Integer)),
'              New DataColumn("isCurrencyPurchase", GetType(Integer)),
'              New DataColumn("Edit", GetType(Integer)),
'                  New DataColumn("OrgQty", GetType(Double)),
'                     New DataColumn("OrgPrice", GetType(Double)),
'                         New DataColumn("ExpDate", GetType(String)),
'                             New DataColumn("IDate", GetType(String)),
'                                 New DataColumn("StockQty", GetType(Double)),
'              New DataColumn("IMEI", GetType(String)),
'              New DataColumn("isConsig", GetType(Integer)),
'                New DataColumn("del_IMEI", GetType(String)),
'                  New DataColumn("Org_IMEI", GetType(String)),
'                    New DataColumn("isFOC", GetType(Integer)),
'                        New DataColumn("MinusQty", GetType(Double)),
'                        New DataColumn("isOpening", GetType(Integer))
'       })
'            '   //dt_Refund AID,StockName,dQty,UName,Price,oQty,mQty,CID,IDate,Barcode,Store,isFOC,IMEI,StockName_o,PPrice,isConsign,SaveSuName,SaveSuQtyFList
'        End If
'        dt_Refund.Rows.Clear()
'    End Sub

'    Public Sub CtrlAdd()
'        lbl_Name = Me.lblName
'        lbl_Amount = Me.lblAmount
'        lbl_SalePerson = Me.lblSalePerson
'        lbl_CashBank = Me.lblCashBank

'        'AddCtrlStd = True
'        Dgv_Refund = Me.DgvRefund
'        Dgv_Vr = Me.DgvVr
'        'btnOk = Me.Button2
'        If Dgv_Refund Is Nothing Then Exit Sub
'        'RemoveHandler btnOk.Click, AddressOf Button2_Click
'        'AddHandler btnOk.Click, AddressOf Button2_Click
'        RemoveHandler Dgv_Vr.CellFormatting, AddressOf DgvVr_CellFormatting
'        RemoveHandler Dgv_Vr.CellClick, AddressOf DgvVr_CellClick

'        AddHandler Dgv_Vr.CellFormatting, AddressOf DgvVr_CellFormatting
'        AddHandler Dgv_Vr.CellClick, AddressOf DgvVr_CellClick
'    End Sub
'    Private Sub DgvVr_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) 'Handles DgvVr.CellFormatting
'        If e.RowIndex < 0 Then Exit Sub
'        If Dgv_Vr.Columns(e.ColumnIndex).Name = "Column6" Then
'            e.Value = My.Resources.Resources.Edit_last_edit
'            e.FormattingApplied = True
'        End If
'    End Sub
'    Private Sub DgvVr_CellClick(sender As Object, e As DataGridViewCellEventArgs) 'Handles DgvVr.CellClick
'        Try
'            If e.RowIndex < 0 Then Exit Sub
'            If Dgv_Vr.Columns(e.ColumnIndex).Name = "Column6" Then
'                GetRefund(Dgv_Vr.CurrentRow.Cells(2).Value.ToString)
'            End If
'        Catch ex As Exception

'        End Try

'    End Sub

'    Private Sub EditQty()
'        Try
'            Dim AID As Integer = ChangeNumber(Dgv_Refund.CurrentRow.Cells(5).Value.ToString)
'            If AID > 0 Then
'                Dim rows As DataRow() = dt_Refund.Select(" AID = '" & AID & "'") '& "' and Station = '" & LoginStore
'                If rows.Count > 0 Then
'                    With FrmPurchaseEdit
'                        Dim OrgQty As Double = rows(0).Item("OrgQty")
'                        .txtQty.Text = OrgQty 'Dgv_Refund.CurrentRow.Cells(2).Value '"Qty"
'                        .txtPOrgQty.Text = OrgQty 'Dgv_Refund.CurrentRow.Cells(2).Value '"Qty"
'                        '.txtPOQty.Text = OrgQty ' Dgv_Refund.CurrentRow.Cells(16).Value ' "OrgQty"
'                        .txtBarcode.Text = rows(0).Item("Barcode").ToString ' Dgv_Refund.CurrentRow.Cells(8).Value.ToString '"Barcode"
'                        .txtStockQty.Text = rows(0).Item("StockQty") ' Dgv_Refund.CurrentRow.Cells(20).Value '"StockQty"
'                        .lblUnit.Text = rows(0).Item("UName").ToString
'                        .lblUnit2.Text = rows(0).Item("UName").ToString
'                        .lblks.Text = rows(0).Item("CSign").ToString
'                        .txtPPrice.Text = rows(0).Item("bPrice")
'                        .txtpOrgPrice.Text = rows(0).Item("bPrice")
'                        .ShowDialog()
'                        'rtnType = "အဝယ်အရေအတွက်ပြင်ခြင်း"
'                        Dim eQty As Double = ChangeNumber(.txtQty.Text)
'                        If eQty > OrgQty Then
'                            'MsgBox("ရှိရင်အရေအတွက်ထက်ကျော်လွန်နေပါသည်။")
'                            With FrmNoData
'                                .data_ = ("ရှိရင်အရေအတွက်ထက်ကျော်လွန်နေပါသည်။")
'                                .ShowDialog()
'                            End With
'                            Exit Sub
'                        Else
'                            rows(0).Item("MinusQty") = OrgQty - eQty
'                            rows(0).Item("Edit") = 1
'                        End If
'                        .txtQty.Text = ""
'                        UpdateDgv()
'                    End With
'                End If
'            End If
'        Catch ex As Exception
'            With FrmNoData
'                .data_ = ex.Message
'                .ShowDialog()
'            End With
'            'MsgBox("Ex: " & ex.Message)
'        End Try
'    End Sub
'    Private Sub EditExpDate()
'        Try
'            Dim AID As Integer = ChangeNumber(Dgv_Refund.CurrentRow.Cells(5).Value.ToString)
'            If AID > 0 Then
'                Dim rows As DataRow() = dt_Refund.Select(" AID = '" & AID & "'") '& "' and Station = '" & LoginStore
'                If rows.Count > 0 Then
'                    'New Adding
'                    Dim expDate As String = rows(0).Item("ExpDate").ToString
'                    Try
'                        expDate = Convert.ToDateTime(rows(0).Item("ExpDate")).ToString("yyyy-MM-dd")
'                    Catch ex As Exception
'                        'MsgBox("Invalid expire date, message " & ex.Message)
'                        With FrmNoData
'                            .data_ = ("Invalid expire date, message " & ex.Message)
'                            .ShowDialog()
'                        End With
'                    End Try
'                    Dim isD As Boolean = isDateExp(expDate)
'                    Dim pQty As Double = rows(0).Item("OrgQty")
'                    'If pQty > 0 Then
'                    If isD And pQty > 0 Then
'                        With FrmPurchaseEditExpire
'                            'rtnType = "Expired Date ပြင်ခြင်း"
'                            .txtStockQty.Text = rows(0).Item("StockQty")
'                            .txtOrgExpDate.Text = expDate
'                            .txtPrice.Text = rows(0).Item("bPrice") ' "bPrice"
'                            .AID.Text = AID
'                            .txtSID.Text = rows(0).Item("Barcode").ToString ' Dgv_Refund.CurrentRow.Cells(8).Value ' "Barcode"
'                            .txtStore.Text = rows(0).Item("Store").ToString   '"Store"
'                            .txtPQty.Text = pQty 'Dgv_Refund.CurrentRow.Cells(14).Value
'                            .ShowDialog()

'                            'DgvRefundedItem.Rows.Clear()
'                            DgvRefund.Rows.Clear()
'                            dt_Refund.Clear()
'                        End With
'                    Else
'                        'MsgBox("Invalid expire date or qty.")
'                        With FrmNoData
'                            .data_ = ("Invalid expire date or qty.")
'                            .ShowDialog()
'                        End With
'                    End If
'                End If
'            End If
'        Catch ex As Exception

'        End Try
'    End Sub
'    Private Sub ChangeSalePrice()
'        'MenuStrip1.Hide()
'        Try
'            Dim gDate As String = Dgv_Refund.CurrentRow.Cells(19).Value.ToString '"IDate"
'            Dim dateFormat As String = "yyyy-MM-dd" ' "dd/MM/yyyy"
'            Dim convertedDate As DateTime = DateTime.ParseExact(gDate, dateFormat, System.Globalization.CultureInfo.InvariantCulture)
'            If convertedDate <> Today.Date Then
'                With FrmWarrningDialog
'                    .lblData.Text = ("တနေ့တာအတွင်း ကျော်လွန်၍ ပြင်မရပါ။")
'                    .ShowDialog()
'                End With
'                'MsgBox("တနေ့တာအတွင်း ကျော်လွန်၍ ပြင်မရပါ။")
'                Exit Sub
'            End If
'            Dim ed_SRate As Double = 0
'            With FrmYesNoDiaglo
'                .lblStatus.Text = "ဝယ်ဈေး ပြင်မည်။"
'                .ShowDialog()
'                If .isYes Then
'                    Dim o_SRate As Double = Dgv_Refund.CurrentRow.Cells(4).Value 'Dis နုတ်ပြီးသား  "bPrice"
'                    With FrmChangeSalePrice
'                        .txtPrice.Text = o_SRate
'                        .ShowDialog()
'                        ed_SRate = ChangeNumber(.txtPrice.Text)
'                    End With
'                    With Dgv_Refund.CurrentRow
'                        .Cells(4).Value = ed_SRate
'                        .Cells(15).Value = "1"
'                    End With
'                End If
'            End With
'        Catch ex As Exception
'            With FrmWarrningDialog
'                .lblData.Text = ("error! " & ex.Message)
'                .ShowDialog()
'            End With
'            'MsgBox("error! " & ex.Message)
'        End Try
'    End Sub
'    Private Sub DelQty()
'        Try
'            Dim AID As Integer = ChangeNumber(Dgv_Refund.CurrentRow.Cells(5).Value.ToString)
'            If AID > 0 Then
'                Dim rows As DataRow() = dt_Refund.Select(" AID = '" & AID & "'") '& "' and Station = '" & LoginStore
'                If rows.Count > 0 Then
'                    Dim OrgQty As Double = rows(0).Item("OrgQty")
'                    rows(0).Item("MinusQty") = OrgQty
'                    rows(0).Item("Edit") = 1
'                    rows(0).Item("del_IMEI") = "All"
'                    UpdateDgv()
'                End If
'            End If
'        Catch ex As Exception

'        End Try
'    End Sub
'    Private Sub EditIMEI()
'        Try
'            Dim AID As Integer = ChangeNumber(Dgv_Refund.CurrentRow.Cells(5).Value.ToString)
'            If AID > 0 Then
'                Dim rows As DataRow() = dt_Refund.Select(" AID = '" & AID & "'")
'                If rows.Count > 0 Then
'                    'Dim OrgQty As Double = rows(0).Item("OrgQty")
'                    Dim imei_ As String = rows(0).Item("IMEI").ToString '  Dgv_Refund.CurrentRow.Cells(21).Value.ToString '"IMEI"
'                    Dim b_ As String = rows(0).Item("Barcode").ToString '  Dgv_Refund.CurrentRow.Cells(8).Value.ToString ' "Barcode"
'                    Dim s_ As String = rows(0).Item("Store").ToString ' Dgv_Refund.CurrentRow.Cells(9).Value.ToString '"Store"
'                    Dim q_ As String = rows(0).Item("OrgQty").ToString ' Dgv_Refund.CurrentRow.Cells(16).Value.ToString ' "OrgQty"
'                    Dim vr_ As String = rows(0).Item("VNo").ToString
'                    'If e.ColumnIndex = 21 Then
'                    If imei_ = "None" Then
'                        With FrmWarrningDialog
'                            .lblData.Text = ("IMEI ဖြင့် အဝယ်သွင်းထားခြင်းမရှိပါ။")
'                            .ShowDialog()
'                        End With
'                        Exit Sub
'                        'MsgBox("IMEI ဖြင့် အဝယ်သွင်းထားခြင်းမရှိပါ။")
'                    Else
'                        ImeiClick(b_, s_, q_, vr_)
'                        'End If
'                    End If
'                End If
'            End If

'        Catch ex As Exception
'            With FrmWarrningDialog
'                .lblData.Text = (ex.Message)
'                .ShowDialog()
'            End With
'            'MsgBox(ex.Message)
'        End Try
'    End Sub
'    Public Async Sub ImeiClick(ByVal bar_ As String, ByVal S_ As String, ByVal pQty As String, ByVal v_ As String)
'        Try
'            Dim imei_ As String = ""
'            Dim jsonObject As New JObject()
'            jsonObject("RegKey") = RegKey
'            jsonObject("VNo") = v_ 'lblVrNo.Text
'            jsonObject("bar_") = bar_
'            jsonObject("S_") = S_
'            Dim jsonToSend As String = jsonObject.ToString()
'            Dim dt As DataTable
'            Dim api As ApiResult = Await PostJsonToApi_DT("Purchase/ImeiClick_Return_2", jsonToSend)
'            If api.Success Then
'                dt = api.Table
'            Else
'                With FrmNoData
'                    .lblData.Text = api.ErrorCode
'                    .ShowDialog()
'                End With
'                'MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
'                Exit Sub
'            End If

'            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
'                For j = 0 To dt.Rows.Count - 1
'                    If dt.Rows(j).Item("IMEI").ToString <> "" Then
'                        imei_ = imei_ & dt.Rows(j).Item("IMEI").ToString & "£"
'                    End If
'                Next
'            End If
'            With FrmPurchaseIMEI_Edit
'                '.isEditType = 2
'                FrmIMEIEditPurchase.txtBarcode.Text = bar_
'                FrmIMEIEditPurchase.txtVNo.Text = v_
'                .lblQty.Text = "Qty: " & pQty
'                .PurchasedIMEI = ""
'                .PurchasedIMEI = imei_
'                .ShowDialog()
'                Dim AID As Integer = ChangeNumber(Dgv_Refund.CurrentRow.Cells(5).Value.ToString)
'                If AID > 0 Then
'                    Dim rows As DataRow() = dt_Refund.Select(" AID = '" & AID & "'") '& "' and Station = '" & LoginStore
'                    If rows.Count > 0 Then
'                        rows(0).Item("del_IMEI") = .PRtnIMEI
'                        rows(0).Item("Org_IMEI") = .PurchasedIMEI
'                    End If
'                End If
'            End With
'        Catch ex As Exception
'            'MsgBox(ex.Message)
'            With FrmWarrningDialog
'                .lblData.Text = (ex.Message)
'                .ShowDialog()
'            End With
'        End Try
'    End Sub
'    Private Sub UCSReprint_Load(sender As Object, e As EventArgs) Handles MyBase.Load

'    End Sub
'    Private Sub DesignDGV(ByVal dgv As DataGridView)
'        With dgv
'            .BorderStyle = BorderStyle.None
'            .DefaultCellStyle.Font = Ft14
'            .ColumnHeadersDefaultCellStyle.Font = Ft14
'            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
'            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
'            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
'            .ColumnHeadersDefaultCellStyle.ForeColor = Color.Black

'            .AlternatingRowsDefaultCellStyle.BackColor = Color.White ' Color.FromArgb(247, 247, 247) ' Color.WhiteSmoke

'            .GridColor = Color.FromArgb(190, 190, 190)
'            .DefaultCellStyle.BackColor = Color.White 'Color.FromArgb(218, 218, 218)
'            .DefaultCellStyle.ForeColor = Color.Black
'            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(250, 250, 250)  'Color.WhiteSmoke ' Color.FromArgb(212, 228, 243)
'            .DefaultCellStyle.SelectionForeColor = Color.Black
'            .RowTemplate.Height = 60
'        End With
'    End Sub
'    Public Function GetRefund(ByVal v1 As String) As Boolean
'        Try
'            Dim Std_CurrencyParam As String = If(String.IsNullOrWhiteSpace(Std_Currency), "NULL", Std_Currency)
'            Dim jsonObject As New JObject()
'            jsonObject("RegKey") = RegKey
'            jsonObject("VrNo") = v1
'            jsonObject("Std_Currency") = Std_CurrencyParam
'            jsonObject("is_ImeiUsed") = is_ImeiUsed
'            jsonObject("is_PurchaseFocUsed") = is_PurchaseFocUsed
'            Dim jsonToSend As String = jsonObject.ToString()
'            Me.Cursor = Cursors.WaitCursor
'            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Purchase/GetRefund_2", jsonToSend)
'            Me.Cursor = Cursors.Arrow
'            If api.Success Then
'                dt_Refund = api.Table
'            Else
'                'MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
'                With FrmWarrningDialog
'                    .lblData.Text = api.ErrorCode
'                    .ShowDialog()
'                End With
'                Return False
'            End If
'            If dt_Refund IsNot Nothing AndAlso dt_Refund.Rows.Count > 0 Then
'                Dim r2 As Double = dt_Refund.Compute("SUM(Total)", "")
'                Dim r1 As Double = dt_Refund.Compute("SUM(FOC)", "")
'                lblAmount.Text = Tp(r2 - r1)
'                lblName.Text = dt_Refund.Rows(0).Item("SName").ToString
'                lblSalePerson.Text = Dgv_Vr.CurrentRow.Cells(8).Value.ToString
'                lblCashBank.Text = Dgv_Vr.CurrentRow.Cells(9).Value.ToString

'                Rpt_Print_Label = "အဝယ်ဘောင်ချာ (" & v1 & ")"
'                Rpt_Print_Dgv = Dgv_Refund

'                If dt_Refund.Rows(0).Item("CSign").ToString <> "" Then
'                    Label6.Text = dt_Refund.Rows(0).Item("CSign").ToString
'                Else
'                    Label6.Text = "Ks"
'                End If

'                SelectedVouNo = v1
'                UpdateDgv()
'            End If
'            Return True
'        Catch ex As Exception
'            Me.Cursor = Cursors.Arrow
'            With FrmWarrningDialog
'                .lblData.Text = ex.Message
'                .ShowDialog()
'            End With
'            'MsgBox("Error: " & ex.Message)
'            Return False
'        End Try

'    End Function
'    Private Sub UpdateDgv()
'        Dim Total As Double = 0
'        Dgv_Refund.Rows.Clear()
'        'DgvRefundedItem.Rows.Clear()
'        If dt_Refund IsNot Nothing AndAlso dt_Refund.Rows.Count > 0 Then
'            For j As Integer = 0 To dt_Refund.Rows().Count - 1
'                With dt_Refund.Rows(j) 'MinusQty
'                    Dgv_Refund.Rows.Add()
'                    Dgv_Refund.Rows(j).Cells(0).Value = .Item("StockName").ToString
'                    Dgv_Refund.Rows(j).Cells(1).Value = Tp(.Item("OrgQty") - .Item("MinusQty")) & " " & .Item("UName").ToString
'                    Dgv_Refund.Rows(j).Cells(2).Value = .Item("bPrice")
'                    Dgv_Refund.Rows(j).Cells(3).Value = Tp((.Item("OrgQty") - .Item("MinusQty")) * .Item("bPrice"))
'                    If .Item("CSign").ToString <> "" Then
'                        Dgv_Refund.Rows(j).Cells(4).Value = .Item("CSign").ToString
'                    Else
'                        Dgv_Refund.Rows(j).Cells(4).Value = "Ks"
'                    End If
'                    Dgv_Refund.Rows(j).Cells(5).Value = .Item("AID")
'                    Dgv_Refund.Rows(j).Cells(7).Value = .Item("IMEI").ToString 'IMEI
'                    Dgv_Refund.Rows(j).Cells(8).Value = .Item("ExpDate").ToString
'                End With
'            Next
'        End If
'        'lblRtnAmt.Text = Tp(Total)
'    End Sub
'    Private Sub DataGridView1_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DgvRefund.CellFormatting
'        If e.RowIndex < 0 Then Exit Sub
'        If DgvRefund.Columns(e.ColumnIndex).Name = "Column1" Then
'            e.Value = My.Resources.Resources.expDate_in_dgv_7_2026
'            e.FormattingApplied = True
'            'ElseIf DgvRefund.Columns(e.ColumnIndex).Name = "Column4" Then
'            '    e.Value = My.Resources.Resources.del_in_dgv
'            '    e.FormattingApplied = True
'        ElseIf DgvRefund.Columns(e.ColumnIndex).Name = "Column5" Then
'            e.Value = My.Resources.Resources.imei_in_dgv_7_2026
'            e.FormattingApplied = True
'        End If

'    End Sub
'    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvRefund.CellClick
'        If e.RowIndex < 0 Then Exit Sub
'        If DgvRefund.Columns(e.ColumnIndex).Name = "Column1" Then
'            'If is_ExpiredUsed = False Then
'            '    EditQty()
'            'Else
'            If Dgv_Vr.CurrentRow.Cells(8).Value.ToString() <> "" Then
'                If is_ExpiredUsed Then EditExpDate()
'            Else
'                With FrmNoData
'                    .data_ = ("ပြင်ဆင်ရန် Expire Date မရှိပါ။")
'                    .ShowDialog()
'                End With
'                Exit Sub
'                'MsgBox("ပြင်ဆင်ရန် Expire Date မရှိပါ။")
'            End If
'        ElseIf DgvRefund.Columns(e.ColumnIndex).Name = "Column5" Then
'            If Dgv_Vr.CurrentRow.Cells(7).Value.ToString() <> "" Then
'                If is_ImeiUsed Then EditIMEI()
'            Else
'                With FrmNoData
'                    .data_ = ("ပြင်ဆင်ရန် Imei မရှိပါ။")
'                    .ShowDialog()
'                End With
'                Exit Sub
'                'MsgBox("ပြင်ဆင်ရန် Imei မရှိပါ။")
'            End If
'        End If
'    End Sub
'    'Private Sub DgvRefundedItem_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs)
'    '    If e.RowIndex < 0 Then Exit Sub
'    '    If DgvRefundedItem.Columns(e.ColumnIndex).Name = "DataGridViewImageColumn2" Then
'    '        e.Value = My.Resources.Resources.delete_in_dgv_7_2026
'    '        e.FormattingApplied = True
'    '    End If
'    'End Sub
'    'Private Sub DgvRefundedItem_CellClick(sender As Object, e As DataGridViewCellEventArgs)
'    '    If e.RowIndex < 0 Then Exit Sub
'    '    If DgvRefundedItem.Columns(e.ColumnIndex).Name = "DataGridViewImageColumn2" Then
'    '        ReDelQty()
'    '    End If
'    'End Sub
'    'Private Sub ReDelQty()
'    '    Try
'    '        Dim AID As Integer = ChangeNumber(DgvRefundedItem.CurrentRow.Cells(5).Value.ToString)
'    '        If AID > 0 Then
'    '            Dim rows As DataRow() = dt_Refund.Select(" AID = '" & AID & "'") '& "' and Station = '" & LoginStore
'    '            If rows.Count > 0 Then
'    '                rows(0).Item("MinusQty") = 0
'    '                rows(0).Item("Edit") = 0
'    '                UpdateDgv()
'    '            End If
'    '        End If
'    '    Catch ex As Exception

'    '    End Try

'    'End Sub
'    Private Function isDateExp(ByVal str As String) As Boolean
'        Try
'            Dim result As Date
'            Return Date.TryParse(str, result)
'        Catch ex As Exception
'            Return False
'        End Try
'    End Function
'    Public Sub FindVrNo(ByVal cboSearch As String, ByVal store As String, ByVal d1 As String, ByVal d2 As String, ByVal data_ As String)
'        Dim Std_CurrencyParam As String = If(String.IsNullOrWhiteSpace(Std_Currency), "NULL", Std_Currency)
'        Dim jsonObject As New JObject()
'        jsonObject("RegKey") = RegKey
'        jsonObject("Store") = store
'        jsonObject("cboSearch") = cboSearch
'        jsonObject("data") = data_
'        jsonObject("dts") = d1
'        jsonObject("dte") = d2
'        jsonObject("Std_Currency") = Std_CurrencyParam
'        Dim jsonToSend As String = jsonObject.ToString()
'        Dim dt As DataTable
'        Me.Cursor = Cursors.WaitCursor
'        Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Purchase/FindVrNo_2", jsonToSend)
'        Me.Cursor = Cursors.Arrow
'        If api.Success Then
'            dt = api.Table
'        Else
'            With FrmNoData
'                .data_ = api.ErrorCode
'                .ShowDialog()
'            End With
'            Exit Sub
'            'MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
'        End If
'        With Dgv_Vr
'            .Rows.Clear()
'            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
'                For j = 0 To dt.Rows.Count - 1
'                    .Rows.Add()
'                    .Rows(j).Cells(0).Value = dt.Rows(j).Item("Row").ToString
'                    .Rows(j).Cells(1).Value = dt.Rows(j).Item("IDate").ToString
'                    .Rows(j).Cells(2).Value = dt.Rows(j).Item("VNo").ToString
'                    .Rows(j).Cells(3).Value = dt.Rows(j).Item("CName").ToString
'                    .Rows(j).Cells(4).Value = dt.Rows(j).Item("Qty")
'                    .Rows(j).Cells(5).Value = dt.Rows(j).Item("UName").ToString
'                    .Rows(j).Cells(6).Value = dt.Rows(j).Item("Total")
'                    .Rows(j).Cells(7).Value = dt.Rows(j).Item("CSign").ToString
'                    .Rows(j).Cells(8).Value = dt.Rows(j).Item("bankName").ToString
'                    .Rows(j).Cells(9).Value = dt.Rows(j).Item("Staff").ToString
'                    .Rows(j).Cells(10).Value = dt.Rows(j).Item("RQty").ToString
'                    'Row,IDate,VNo,CName,Qty,UName,Total,CSign,bankName,Staff,RQty
'                Next
'                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
'                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders

'                Rpt_Print_Label = "အဝယ်ဘောင်ချာ Find Data"
'                Rpt_Print_Dgv = Dgv_Vr
'            Else
'                With FrmNoData
'                    .data_ = ("No Data!")
'                    .ShowDialog()
'                End With
'                Exit Sub
'                'MsgBox("No Data!")
'            End If
'        End With
'    End Sub
'    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
'        FrmFindPVr.ShowDialog()
'    End Sub
'    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
'        If DgvRefund.Rows.Count = 0 Then
'            'MsgBox("အဝယ်ပြန်ကပို့လိုသည့် ဘောင်ချာအား ၂ ချက်နိပ်ပါ။")
'            With FrmNoData
'                .data_ = ("အဝယ်ပြန်ကပို့လိုသည့် ဘောင်ချာအား ၂ ချက်နိပ်ပါ။")
'                .ShowDialog()
'            End With

'            Exit Sub
'        End If

'        If SelectedVouNo = "" Then
'            With FrmNoData
'                .data_ = ("Select vou no.!")
'                .ShowDialog()
'            End With
'            Exit Sub
'        End If
'        Dim btnScreenPos As Point = Button1.PointToScreen(Point.Empty)
'        Dim btnParentPos As Point = MstSaleOption.Parent.PointToClient(btnScreenPos)
'        'Button နှင့် Panel ညာဘက်အစွန်းတန်းမယ်
'        MstSaleOption.Left = btnParentPos.X + Button1.Width - MstSaleOption.Width
'        'Button အပေါ်မှာ ကပ်မယ်
'        MstSaleOption.Top = btnParentPos.Y - MstSaleOption.Height
'        MstSaleOption.Visible = Not MstSaleOption.Visible
'        MstSaleOption.BringToFront()
'        MstSaleOption.Show()
'    End Sub
'    Private Sub MstSaleOption_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MstSaleOption.MouseLeave
'        MstSaleOption.Hide()
'    End Sub
'    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
'        If SelectedVouNo = "" Then
'            With FrmNoData
'                .data_ = ("Select vou no.!")
'                .ShowDialog()
'            End With
'            Exit Sub
'        End If
'        With FrmPurchaseReturnDialog
'            .sName = lblName.Text
'            .ShowDialog()
'        End With
'        'Clear
'        Try
'            Dgv_Vr.Rows.Remove(Dgv_Vr.CurrentRow)
'        Catch ex As Exception
'            Dgv_Vr.Rows.Clear()
'        End Try
'        dt_Refund.Rows.Clear()
'        Dgv_Refund.Rows.Clear()

'    End Sub
'    Private Sub ToolStripMenuItem11_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem11.Click
'        ChangeCashBank()
'    End Sub
'    Private Sub ToolStripMenuItem31_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem31.Click
'        ChangeCashier()
'    End Sub
'    Private Sub ChangeCashBank()
'        'MenuStrip1.Hide()
'        If P_p_EdCB = 0 Then
'            'MsgBox("Not Allowed!")
'            With FrmNoData
'                .data_ = ("Not Allowed!")
'                .ShowDialog()
'            End With
'            Exit Sub
'        End If
'        Try

'            Dim CStd As String = Dgv_Vr.CurrentRow.Cells(7).Value.ToString
'            If CStd <> "Ks" Then
'                'MsgBox("Currency ဖြင့်အဝယ်ထားသဖြင့် CASH/BANK ပြောင်းမရပါ။")
'                With FrmNoData
'                    .data_ = ("Currency ဖြင့်အဝယ်ထားသဖြင့် CASH/BANK ပြောင်းမရပါ။")
'                    .ShowDialog()
'                End With
'                Exit Sub
'            End If
'            Dim gDate As String = Dgv_Vr.CurrentRow.Cells(1).Value.ToString
'            Dim dateFormat As String = "yyyy-MM-dd" ' "dd/MM/yyyy"
'            Dim convertedDate As DateTime = DateTime.ParseExact(gDate, dateFormat, System.Globalization.CultureInfo.InvariantCulture)

'            If convertedDate <> Today.Date Then
'                With FrmNoData
'                    .data_ = ("တနေ့တာအတွင်း ကျော်လွန်၍ ပြင်မရပါ။")
'                    .ShowDialog()
'                End With
'                'MsgBox("တနေ့တာအတွင်း ကျော်လွန်၍ ပြင်မရပါ။")
'                Exit Sub
'            End If
'            Dim getStd As String = Dgv_Vr.CurrentRow.Cells(8).Value.ToString

'            Dim ChangeStd As String = "BANK ဖြင့် ပေးငွေသို့ ပြောင်းမည်?"
'            Dim toCh As String = "BANK"
'            If getStd <> "CASH" Then
'                ChangeStd = "CASH ဖြင့် ပေးငွေသို့ ပြောင်းမည်?"
'                toCh = "CASH"
'            End If

'            With FrmYesNoDiaglo
'                .lblStatus.Text = ChangeStd
'                .ShowDialog()
'                If .isYes Then
'                    SelectedVouNo = ""
'                    Dim rtn As String = BankCashChange(Dgv_Vr.CurrentRow.Cells(2).Value.ToString, toCh)
'                    With FrmNoData
'                        .data_ = rtn
'                        .ShowDialog()
'                    End With
'                    'MsgBox(rtn)
'                End If
'            End With
'            'Dim d2 As Integer = MessageBox.Show(ChangeStd, "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
'            'If d2 = 6 Then
'            '    SelectedVouNo = ""
'            '    Dim rtn As String = BankCashChange(Dgv_Vr.CurrentRow.Cells(2).Value.ToString, toCh)
'            '    MsgBox(rtn)
'            'End If

'        Catch ex As Exception
'            With FrmNoData
'                .data_ = ex.Message
'                .ShowDialog()
'            End With
'            'MsgBox("error! " & ex.Message)
'        End Try
'    End Sub
'    Public Function BankCashChange(ByVal v1 As String, ByVal toChange As String) As String
'        Try
'            Dim BName As String = ""
'            If toChange <> "CASH" Then
'                With FrmRefundCashBank
'                    .ShowDialog()
'                    If .isReturn = False Then Exit Function
'                    BName = .cboBankName.Text
'                End With
'            End If
'            Dim jsonObjectnew As New JObject()
'            jsonObjectnew("Vno") = v1
'            jsonObjectnew("toChange") = toChange
'            jsonObjectnew("BName") = BName
'            jsonObjectnew("RegAcNo") = RegAcNo
'            jsonObjectnew("RegKey") = RegKey
'            Dim jsonToSendnew As String = jsonObjectnew.ToString()
'            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/BankCashChange", jsonToSendnew)
'            If responseDictnew.ContainsKey("message") Then
'                If responseDictnew("std") = 0 Then
'                    If toChange = "CASH" Then
'                        Dgv_Vr.CurrentRow.Cells(8).Value = "CASH"
'                    Else
'                        Dgv_Vr.CurrentRow.Cells(8).Value = BName
'                        lbl_CashBank.Text = BName
'                    End If
'                End If
'                Return responseDictnew("message").ToString()
'            End If
'        Catch ex As Exception
'            Return ("Error: " & ex.Message)
'        End Try
'    End Function
'    Private Sub ChangeCashier()
'        'MenuStrip1.Hide()
'        If P_p_EdStaff = 0 Then
'            With FrmNoData
'                .data_ = ("Not Allowed!")
'                .ShowDialog()
'            End With
'            'MsgBox("Not Allowed!")
'            Exit Sub
'        End If
'        Try
'            Dim gDate As String = Dgv_Vr.CurrentRow.Cells(1).Value.ToString
'            Dim dateFormat As String = "yyyy-MM-dd" ' "dd/MM/yyyy"
'            Dim convertedDate As DateTime = DateTime.ParseExact(gDate, dateFormat, System.Globalization.CultureInfo.InvariantCulture)
'            If convertedDate <> Today.Date Then
'                With FrmNoData
'                    .data_ = ("တနေ့တာအတွင်း ကျော်လွန်၍ ပြင်မရပါ။")
'                    .ShowDialog()
'                End With
'                'MsgBox("တနေ့တာအတွင်း ကျော်လွန်၍ ပြင်မရပါ။")
'                Exit Sub
'            End If

'            With FrmYesNoDiaglo
'                .lblStatus.Text = "ဝန်ထမ်း အမည်ပြင်မည်?"
'                .ShowDialog()
'                If .isYes Then
'                    SelectedVouNo = ""
'                    Dim rtn As String = CashierChange(Dgv_Vr.CurrentRow.Cells(2).Value.ToString)
'                    'MsgBox(rtn)
'                    With FrmNoData
'                        .data_ = rtn
'                        .ShowDialog()
'                    End With
'                End If
'            End With

'            'Dim d2 As Integer = MessageBox.Show("ဝန်ထမ်း အမည်ပြင်မည်?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
'            'If d2 = 6 Then
'            '    SelectedVouNo = ""
'            '    Dim rtn As String = CashierChange(Dgv_Vr.CurrentRow.Cells(2).Value.ToString)
'            '    MsgBox(rtn)
'            'End If
'        Catch ex As Exception
'            With FrmNoData
'                .data_ = ex.Message
'                .ShowDialog()
'            End With
'            'MsgBox("error! " & ex.Message)
'        End Try
'    End Sub
'    Public Function CashierChange(ByVal v1 As String) As String
'        Try
'            Dim CName As String = ""
'            With FrmChangeStaffGetName
'                .ShowDialog()
'                CName = .cboBankName.Text
'            End With
'            Dim jsonObjectnew As New JObject()
'            jsonObjectnew("Vno") = v1
'            jsonObjectnew("CName") = CName
'            jsonObjectnew("RegAcNo") = RegAcNo
'            jsonObjectnew("RegKey") = RegKey
'            Dim jsonToSendnew As String = jsonObjectnew.ToString()
'            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/ChangeCashier", jsonToSendnew)
'            If responseDictnew.ContainsKey("message") Then
'                If responseDictnew("std") = 0 Then
'                    Dgv_Vr.CurrentRow.Cells(9).Value = CName
'                    lblSalePerson.Text = CName
'                End If
'                Return responseDictnew("message").ToString()
'            End If
'        Catch ex As Exception
'            Return ("Error: " & ex.Message)
'        End Try
'    End Function

'    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
'        If SelectedVouNo = "" Then
'            With FrmNoData
'                .data_ = ("Select vou no.!")
'                .ShowDialog()
'            End With
'            Exit Sub
'        End If

'        Try
'            Dim jsonObject As New JObject()
'            Dim Std_CurrencyParam As String = If(String.IsNullOrWhiteSpace(Std_Currency), "NULL", Std_Currency)
'            jsonObject("RegKey") = RegKey
'            jsonObject("Store") = LoginStore
'            jsonObject("VrNo") = SelectedVouNo
'            jsonObject("Std_Currency") = Std_CurrencyParam
'            Dim jsonToSend As String = jsonObject.ToString()
'            dt_Refund.Rows.Clear()
'            Me.Cursor = Cursors.WaitCursor
'            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Purchase/FindAllVrNo_ForPurchaseCancel_VouNo", jsonToSend)
'            Me.Cursor = Cursors.Arrow
'            If api.Success Then
'                dt_Refund = api.Table
'            Else
'                With FrmNoData
'                    .data_ = (api.Message & " (Code: " & api.ErrorCode & ")")
'                    .ShowDialog()
'                End With
'                Exit Sub
'            End If
'            If dt_Refund.Rows.Count > 0 Then
'                With FrmSaledCancelYesNoDiaglog
'                    'Row,IDate,VNo,CName,Qty,UName,Total,CSign,bankName,Staff,RQty
'                    .lblTitle.Text = "အဝယ်ဘောင်ချာအား ပယ်ဖျက်၍ အသစ်ပြန်သွင်းမည်?"
'                    .lblName.Text = "ကုန်သွင်းသူ"
'                    .lblVrNo.Text = SelectedVouNo
'                    .lblC.Text = dt_Refund.Rows(0).Item("CSign").ToString
'                    .lblCustomer.Text = dt_Refund.Rows(0).Item("CName").ToString
'                    .lblDate.Text = dt_Refund.Rows(0).Item("IDate").ToString
'                    .lblCashBank.Text = dt_Refund.Rows(0).Item("bankName").ToString
'                    Dim r1 As Double = ChangeNumber(dt_Refund.Rows(0).Item("Total").ToString)
'                    .lblAmount.Text = Tp(r1)
'                    .ShowDialog()
'                    If .isYes Then
'                        CallPurchaseCancel(SelectedVouNo)
'                    End If
'                End With
'            Else
'                With FrmNoData
'                    .data_ = "အရောင်း Cancel လုပ်မရပါ"
'                    .ShowDialog()
'                End With
'            End If

'        Catch ex As Exception
'            Me.Cursor = Cursors.Arrow
'            With FrmNoData
'                .data_ = (ex.Message)
'                .ShowDialog()
'            End With
'        End Try
'        'ဒီ အပိုင်းပြင်ရမယ် -
'    End Sub
'    Public Async Sub CallPurchaseCancel(ByVal val As String)
'        Try
'            Dim jsonObject As New JObject()
'            jsonObject("RegKey") = RegKey
'            jsonObject("VNo") = val
'            Dim jsonToSend As String = jsonObject.ToString()
'            Me.Cursor = Cursors.WaitCursor
'            Dim dt As DataTable
'            Dim api As ApiResult = Await PostJsonToApi_DT("Purchase/FindOneVrNo_ForPurchaseCancel", jsonToSend)
'            Me.Cursor = Cursors.Arrow
'            If api.Success Then
'                dt = api.Table
'            Else
'                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
'                Exit Sub
'            End If
'            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
'                Dim gRtn As String = Edit_For_PurchaseCancel(dt)
'                If gRtn <> "" Then
'                    With FrmNoData
'                        .data_ = gRtn
'                        .ShowDialog()
'                    End With
'                    Exit Sub
'                Else
'                    With FrmComplete
'                        .lblData.Text = "Cancel Sale Complete!"
'                        .ShowDialog()
'                    End With

'                    Try
'                        Dgv_Vr.Rows.Remove(Dgv_Vr.CurrentRow)
'                    Catch ex As Exception
'                        Dgv_Vr.Rows.Clear()
'                    End Try
'                    txtClrs()
'                End If
'                '############

'            End If
'        Catch ex As Exception
'            With FrmNoData
'                .data_ = ex.Message
'                .ShowDialog()
'            End With
'        End Try
'        Me.Cursor = Cursors.Arrow
'    End Sub
'    Public Function Edit_For_PurchaseCancel(ByVal dt_ As DataTable) As String
'        Try
'            Dim dt_Exp As New DataTable()
'            dt_Exp.Columns.Add("Barcode", GetType(String))
'            dt_Exp.Columns.Add("Qty", GetType(Double))
'            dt_Exp.Columns.Add("Store", GetType(String))
'            dt_Exp.Columns.Add("rKey", GetType(String))
'            dt_Exp.Columns.Add("ExpDate", GetType(String))

'            Dim dt_IMEI As New DataTable()
'            dt_IMEI.Columns.Add("BCode", GetType(String))
'            dt_IMEI.Columns.Add("VNo", GetType(Double))
'            dt_IMEI.Columns.Add("imeiList", GetType(String))
'            dt_IMEI.Columns.Add("rKey", GetType(String))

'            Dim VrNo As String = dt_.Rows(0).Item("VNo").ToString
'            Dim Store As String = dt_.Rows(0).Item("Store").ToString
'            Dim IDate As String = dt_.Rows(0).Item("IDate").ToString
'            Dim isConsign_ As Integer = dt_.Rows(0).Item("isConsig")
'            Dim isOpening_ As Integer = dt_.Rows(0).Item("isOpening")
'            'If is_ImeiUsed Then
'            '    For j As Integer = 0 To dt_.Rows().Count - 1
'            '        With dt_.Rows(j)
'            '            If .Item("Edit") = 1 And .Item("IMEI").ToString = "IMEI" Then
'            '                Dim imei() As String = .Item("Org_IMEI").ToString.Split("£") 'ဒီ အတွက်ကျန်
'            '                Dim Qty As Double = .Item("Qty") ' (.Item("OrgQty") - .Item("MinusQty"))
'            '                If (imei.Count - 1) <> Qty Then
'            '                    Return ("ဖုန်းအရေအတွက်နှင့် IMEI အရေအတွက် မတူပါ။ အမည်၊ " & dt_.Rows(j).Item("StockName").ToString)
'            '                End If
'            '            End If
'            '        End With
'            '    Next
'            'End If
'            'For i As Integer = 0 To dt_.Rows().Count - 1
'            '    With dt_.Rows(i)
'            '        'If .Item("Edit") = 1 Then
'            '        Dim DefQty As Double = .Item("Qty")
'            '        Dim K_Bcode As String = .Item("Barcode").ToString
'            '        If DefQty <> 0 Then
'            '                If is_ExpiredUsed = False And is_ImeiUsed And .Item("del_IMEI").ToString <> "" Then ' del_IMEI -  'ဒီ အတွက်ကျန်
'            '                    Dim g As String = ""
'            '                    Dim jsonObject As New JObject()
'            '                    jsonObject("RegKey") = RegKey
'            '                    jsonObject("K_Bcode") = K_Bcode
'            '                    jsonObject("VrNo") = VrNo
'            '                    jsonObject("cell23") = .Item("del_IMEI").ToString 'ဒီ အတွက်ကျန်
'            '                    Dim jsonToSend As String = jsonObject.ToString()
'            '                    Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Purchase/sp_Purchase_Return_IMEI_PreCheck_2", jsonToSend)
'            '                    If api.Success Then
'            '                        g = api.val_1
'            '                    Else
'            '                        Return api.ErrorCode
'            '                    End If
'            '                    If g <> "" Then
'            '                        Return ("နုတ်မည့် IMEI သည် ဆိုင်လက်ကျန်တွင်မရှိပါ။ အမည်၊  " & dt_Refund.Rows(i).Item("StockName").ToString)
'            '                    End If
'            '                End If
'            '            End If
'            '        'End If
'            '    End With
'            'Next
'            'Dim ReFundAmt As Double = DefAmt
'            'End Back
'            'ဒီ နေရာက စပြီး api ရေးရမယ်

'            Dim orderListnew As New List(Of Dictionary(Of String, String))()
'            For i As Integer = 0 To dt_.Rows().Count - 1
'                With dt_.Rows(i)
'                    'If .Item("Edit") = 1 Then
'                    Dim map As New Dictionary(Of String, String)()
'                    map("DefQty") = .Item("Qty")
'                    map("K_Bcode") = .Item("Barcode").ToString
'                    map("AID") = .Item("AID")
'                    map("K_BPrice") = .Item("bPrice") 'Price , FPrice
'                    map("expDate") = .Item("ExpDate").ToString
'                    map("Cells23") = "" '.Item("del_IMEI").ToString  'ဒီ အတွက်ကျန်
'                    orderListnew.Add(map)
'                    'End If
'                End With
'            Next
'            'If isCrdeit_ = True Then 'true ဆိုရင် ငွေ ပြန်မအမ်းတော့ဘူး /  false လက်ငင် - ငွေပြန်အမ်း
'            '    ReFundAmt = 0
'            'End If

'            'SELECT        TOP (200) AID, IDate, VNo, Barcode, StockName, Catg, Qty, Price, Store, SID, rKey, Remark, AVrID, UName, FPrice, CuryRate,
'            'ExpDate, rRemark, bankName, SubCatg, BrdnName, isReturn, isCreditPurchase, Staff, Counter,
'            'Cashier, Device, isConsig, ITime, RDate, RQty, VrPaid, Division, Town, ConQty, ConPaidQty, FifoQty, isFOC,
'            'Discount, isOpening, isTransfer, FrmStore, TrnRemark, TrndQty, TrnIMEI, TrnExpDate
'            'From TblPurchase

'            Dim jsonObjectnew As New JObject()
'            jsonObjectnew("Currency_Rate") = Currency_Rate.ToString
'            jsonObjectnew("Selected_SalePerson") = Selected_SalePerson
'            jsonObjectnew("LoginDate") = LoginDate.ToString("yyyy-MM-dd")
'            jsonObjectnew("RegKey") = RegKey
'            jsonObjectnew("Store") = Store
'            jsonObjectnew("is_ImeiUsed") = is_ImeiUsed.ToString
'            jsonObjectnew("isConsign_") = isConsign_.ToString
'            jsonObjectnew("is_ExpiredUsed") = is_ExpiredUsed.ToString
'            jsonObjectnew("VrNo") = VrNo
'            jsonObjectnew("LoginStore") = LoginStore
'            jsonObjectnew("LoginCashAccount") = LoginCashAccount
'            jsonObjectnew("RegAcNo") = RegAcNo
'            jsonObjectnew("address") = JArray.FromObject(orderListnew)
'            Dim jsonToSendnew As String = jsonObjectnew.ToString()
'            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/Edit_Cancel_Purchaseing", jsonToSendnew)
'            If responseDictnew.ContainsKey("message") Then
'                If responseDictnew("std") = 0 Then
'                    Return ""
'                Else
'                    Return responseDictnew("message").ToString()
'                End If
'            End If
'        Catch ex As Exception
'            Return ex.Message
'        End Try
'        Return "No. Data!"
'    End Function
'    '===========================================
'    Public Function Edit_MMK_Purchaseing(ByVal rmk As String, ByVal type As String, ByVal isCrdPurchase As Integer, ByVal b_SAID As Integer,
'                                    ByVal isCrdeit_ As Boolean, ByVal CashBank As String,
'                                    Optional ByVal returnNo As String = Nothing,
'                                    Optional ByVal returnAmount As Decimal = 0D,
'                                    Optional ByVal returnPayments As List(Of PurchaseReturnPaymentSplitRow) = Nothing) ', ByVal DelStd_ As Boolean)
'        Try
'            Dim dt_Exp As New DataTable()
'            dt_Exp.Columns.Add("Barcode", GetType(String))
'            dt_Exp.Columns.Add("Qty", GetType(Double))
'            dt_Exp.Columns.Add("Store", GetType(String))
'            dt_Exp.Columns.Add("rKey", GetType(String))
'            dt_Exp.Columns.Add("ExpDate", GetType(String))

'            Dim dt_IMEI As New DataTable()
'            dt_IMEI.Columns.Add("BCode", GetType(String))
'            dt_IMEI.Columns.Add("VNo", GetType(Double))
'            dt_IMEI.Columns.Add("imeiList", GetType(String))
'            dt_IMEI.Columns.Add("rKey", GetType(String))

'            Dim DefAmt As Double = 0
'            Dim VrNo As String = dt_Refund.Rows(0).Item("VNo").ToString ' Dgv_Refund.Rows(0).Cells(7).Value.ToString '"VNo"
'            Dim Store As String = dt_Refund.Rows(0).Item("Store").ToString '  Dgv_Refund.Rows(0).Cells(9).Value.ToString '"Store"
'            'Dim isCrdPurchase As Integer = dt_Refund.Rows(0).Item("isCreditPurchase") ' Dgv_Refund.Rows(0).Cells(13).Value '"isCreditPurchase"
'            Dim IDate As String = dt_Refund.Rows(0).Item("IDate").ToString '  Dgv_Refund.Rows(0).Cells(19).Value.ToString() ' "IDate"'
'            Dim isConsign_ As Integer = dt_Refund.Rows(0).Item("isConsig") ' Dgv_Refund.Rows(0).Cells(22).Value '"isConsig"
'            Dim isOpening_ As Integer = dt_Refund.Rows(0).Item("isOpening")
'            'Dim b_SAID As Integer = dt_Refund.Rows(0).Item("SID") ' Dgv_Refund.Rows(0).Cells(10).Value '"SID"
'            If is_ImeiUsed Then
'                For j As Integer = 0 To dt_Refund.Rows().Count - 1
'                    With dt_Refund.Rows(j)
'                        If .Item("Edit") = 1 And .Item("IMEI").ToString = "IMEI" Then
'                            Dim imei() As String = .Item("Org_IMEI").ToString.Split("£") ' .Cells(24).Value.ToString.Split("£") ' "Org_IMEI"
'                            Dim Qty As Double = (.Item("OrgQty") - .Item("MinusQty")) '.Cells(2).Value '"Qty"
'                            If (imei.Count - 1) <> Qty Then
'                                With FrmNoData
'                                    .data_ = ("ဖုန်းအရေအတွက်နှင့် IMEI အရေအတွက် မတူပါ။ အမည်၊ " & dt_Refund.Rows(j).Item("StockName").ToString)
'                                    .ShowDialog()
'                                End With
'                                'MsgBox("ဖုန်းအရေအတွက်နှင့် IMEI အရေအတွက် မတူပါ။ အမည်၊ " & .Item("StockName").ToString) '.Cells(1).Value.ToString)
'                                Return False
'                            End If
'                        End If
'                    End With
'                Next
'            End If
'            'Dim CashBank As String = ""
'            'Dim isCrdeit_ As Boolean = False
'            ''Start
'            'If isCrdPurchase = 1 And b_SAID <> 0 Then
'            '    With FrmReturnCashOrCreditvb
'            '        .ShowDialog()
'            '        isCrdeit_ = .isCredit
'            '    End With
'            'End If
'            'End
'            'If isCrdeit_ = False Then ' false လက်ငင် - ငွေပြန်အမ်း
'            '    With FrmRefundCashBank
'            '        .ShowDialog()
'            '        If .isReturn = False Then Exit Sub
'            '        CashBank = .cboBankName.Text
'            '    End With
'            'End If

'            For i As Integer = 0 To dt_Refund.Rows().Count - 1
'                With dt_Refund.Rows(i)
'                    If .Item("Edit") = 1 Then
'                        Dim DefQty As Double = .Item("MinusQty") ' .Cells(16).Value - .Cells(2).Value '"OrgQty" "Qty"
'                        Dim K_BPrice As Double = .Item("bPrice") ' .Cells(4).Value ' "bPrice"
'                        Dim K_OrgPrice As Double = .Item("OrgPrice") '.Cells(17).Value '"OrgPrice"
'                        Dim isFOc As Integer = .Item("isFOC") ' .Cells(25).Value ' "isFOC"
'                        Dim K_Bcode As String = .Item("Barcode").ToString ' .Cells(8).Value 'Barcode
'                        If DefQty <> 0 Then
'                            If is_ExpiredUsed = False And is_ImeiUsed And .Item("del_IMEI").ToString <> "" Then '  .Cells(23).Value.ToString <> "" Then '"del_IMEI"
'                                Dim g As String = ""
'                                Dim jsonObject As New JObject()
'                                jsonObject("RegKey") = RegKey
'                                jsonObject("K_Bcode") = K_Bcode
'                                jsonObject("VrNo") = VrNo
'                                jsonObject("cell23") = .Item("del_IMEI").ToString ' .Cells(23).Value.ToString '"del_IMEI"
'                                Dim jsonToSend As String = jsonObject.ToString()
'                                Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Purchase/sp_Purchase_Return_IMEI_PreCheck_2", jsonToSend)
'                                If api.Success Then
'                                    g = api.val_1
'                                Else
'                                    With FrmNoData
'                                        .data_ = api.ErrorCode
'                                        .ShowDialog()
'                                    End With
'                                    'MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
'                                    Return False
'                                End If
'                                If g <> "" Then
'                                    With FrmNoData
'                                        .data_ = ("နုတ်မည့် IMEI သည် ဆိုင်လက်ကျန်တွင်မရှိပါ။ အမည်၊  " & dt_Refund.Rows(i).Item("StockName").ToString)
'                                        .ShowDialog()
'                                    End With
'                                    'MsgBox("နုတ်မည့် IMEI သည် ဆိုင်လက်ကျန်တွင်မရှိပါ။ အမည်၊  " & .Item("StockName").ToString) ' .Cells(1).Value.ToString)
'                                    Return False
'                                End If
'                            End If
'                            If isFOc = 0 Then DefAmt += DefQty * K_BPrice
'                        Else
'                            If isFOc = 0 Then DefAmt += (.Item("OrgQty") - .Item("MinusQty")) * (K_OrgPrice - K_BPrice) '  .Cells(2).Value * (K_OrgPrice - K_BPrice)
'                        End If
'                    End If
'                End With
'            Next
'            Dim ReFundAmt As Double = DefAmt
'            'End Back
'            'ဒီ နေရာက စပြီး api ရေးရမယ်
'            Dim orderListnew As New List(Of Dictionary(Of String, String))()
'            For i As Integer = 0 To dt_Refund.Rows().Count - 1
'                With dt_Refund.Rows(i)
'                    If .Item("Edit") = 1 Then
'                        Dim map As New Dictionary(Of String, String)()
'                        map("DefQty") = .Item("MinusQty") ' (.Cells(16).Value - .Cells(2).Value).ToString '"OrgQty" "Qty"
'                        map("K_Bcode") = .Item("Barcode").ToString ' .Cells(8).Value.ToString() '"Barcode"
'                        map("AID") = .Item("AID") ' .Cells(12).Value.ToString() 'AID
'                        map("K_BPrice") = .Item("bPrice") ' .Cells(4).Value.ToString() '"bPrice"
'                        map("expDate") = .Item("ExpDate").ToString '.Cells(18).Value.ToString() ' "ExpDate"
'                        map("Cells23") = .Item("del_IMEI").ToString ' .Cells(23).Value.ToString() ' "del_IMEI"
'                        If .Table.Columns.Contains("PurchaseLineId") AndAlso Not Convert.IsDBNull(.Item("PurchaseLineId")) Then
'                            map("PurchaseLineId") = .Item("PurchaseLineId").ToString()
'                        End If
'                        orderListnew.Add(map)
'                    End If
'                End With
'            Next

'            Dim hasReturnFinance As Boolean = returnAmount > 0D
'            If Not hasReturnFinance AndAlso isCrdeit_ = True Then 'Legacy path only
'                ReFundAmt = 0
'            End If
'            If hasReturnFinance Then
'                ReFundAmt = 0
'                If returnPayments IsNot Nothing Then
'                    For Each payment As PurchaseReturnPaymentSplitRow In returnPayments
'                        ReFundAmt += CDbl(payment.Amount)
'                    Next
'                End If
'                If returnAmount <= 0D Then returnAmount = CDec(DefAmt)
'            End If
'            Dim jsonObjectnew As New JObject()
'            jsonObjectnew("Currency_Rate") = Currency_Rate.ToString
'            jsonObjectnew("Rmk") = rmk
'            jsonObjectnew("CashBank") = CashBank
'            jsonObjectnew("Selected_SalePerson") = Selected_SalePerson
'            jsonObjectnew("LoginDate") = LoginDate.ToString("yyyy-MM-dd")
'            jsonObjectnew("RegKey") = RegKey
'            jsonObjectnew("Store") = Store
'            jsonObjectnew("is_ImeiUsed") = is_ImeiUsed.ToString
'            jsonObjectnew("isConsign_") = isConsign_.ToString
'            jsonObjectnew("is_ExpiredUsed") = is_ExpiredUsed.ToString
'            jsonObjectnew("VrNo") = VrNo
'            jsonObjectnew("ReFundAmt") = ReFundAmt.ToString
'            jsonObjectnew("b_SAID") = b_SAID.ToString
'            jsonObjectnew("LoginStore") = LoginStore
'            jsonObjectnew("LoginCashAccount") = LoginCashAccount
'            jsonObjectnew("isCrdPurchase") = isCrdPurchase.ToString
'            jsonObjectnew("RegAcNo") = RegAcNo
'            jsonObjectnew("LogType") = type ' rtnType
'            jsonObjectnew("isOpening") = isOpening_
'            jsonObjectnew("address") = JArray.FromObject(orderListnew)
'            If Not String.IsNullOrWhiteSpace(returnNo) Then jsonObjectnew("purchaseReturnNo") = returnNo

'            If hasReturnFinance Then
'                Dim finance As New JObject()
'                finance("returnNo") = returnNo
'                finance("returnAmount") = returnAmount
'                Dim paymentArray As New JArray()
'                If returnPayments IsNot Nothing Then
'                    Dim paymentNo As Integer = 1
'                    For Each payment As PurchaseReturnPaymentSplitRow In returnPayments
'                        Dim paymentJson As New JObject()
'                        paymentJson("paymentNo") = paymentNo
'                        paymentJson("paymentMethod") = payment.PaymentMethod
'                        If String.Equals(payment.PaymentMethod, "CASH", StringComparison.OrdinalIgnoreCase) Then
'                            paymentJson("cashAccountId") = payment.PaymentAccountId
'                            paymentJson("financialAccountId") = JValue.CreateNull()
'                        Else
'                            paymentJson("cashAccountId") = JValue.CreateNull()
'                            paymentJson("financialAccountId") = payment.PaymentAccountId
'                        End If
'                        paymentJson("amount") = payment.Amount
'                        If String.IsNullOrWhiteSpace(payment.ReferenceNo) Then
'                            paymentJson("referenceNo") = JValue.CreateNull()
'                        Else
'                            paymentJson("referenceNo") = payment.ReferenceNo
'                        End If
'                        paymentJson("remark") = JValue.CreateNull()
'                        paymentArray.Add(paymentJson)
'                        paymentNo += 1
'                    Next
'                End If
'                finance("payments") = paymentArray
'                jsonObjectnew("returnFinance") = finance
'            End If
'            Dim jsonToSendnew As String = jsonObjectnew.ToString()
'            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/Edit_MMK_Purchaseing", jsonToSendnew)
'            If responseDictnew.ContainsKey("message") Then
'                If responseDictnew("std") = 0 Then
'                    Try
'                        Dgv_Vr.Rows.Remove(Dgv_Vr.CurrentRow)
'                    Catch ex As Exception
'                        Dgv_Vr.Rows.Clear()
'                    End Try
'                    txtClrs()
'                End If
'                With FrmNoData
'                    .data_ = responseDictnew("message").ToString()
'                    .ShowDialog()
'                End With
'                'MsgBox(responseDictnew("message").ToString())
'                Return Convert.ToInt32(responseDictnew("std")) = 0
'            End If
'        Catch ex As Exception
'            With FrmNoData
'                .data_ = (ex.Message)
'                .ShowDialog()
'            End With
'            'MsgBox(ex.Message)
'            Return False
'        End Try
'        Return False
'    End Function
'    Private Sub txtClrs()
'        dt_Refund.Rows.Clear()
'        Dgv_Refund.Rows.Clear()
'        lbl_Name.Text = ""
'        lbl_Amount.Text = ""
'        lbl_SalePerson.Text = ""
'        lbl_CashBank.Text = ""

'        'Dgv_Refund.Columns(7).Visible = False
'        'Dgv_Refund.Columns(6).Visible = False
'        SelectedVouNo = ""
'    End Sub
'    Public Sub Edit_Currency_Purchaseing(ByVal rmk As String, ByVal type As String,
'                                         Optional ByVal returnNo As String = Nothing)
'        Try
'            Dim dt_Exp As New DataTable()
'            dt_Exp.Columns.Add("Barcode", GetType(String))
'            dt_Exp.Columns.Add("Qty", GetType(Double))
'            dt_Exp.Columns.Add("Store", GetType(String))
'            dt_Exp.Columns.Add("rKey", GetType(String))
'            dt_Exp.Columns.Add("ExpDate", GetType(String))
'            '====================
'            Dim dt_IMEI As New DataTable()
'            dt_IMEI.Columns.Add("BCode", GetType(String))
'            dt_IMEI.Columns.Add("VNo", GetType(Double))
'            dt_IMEI.Columns.Add("imeiList", GetType(String))
'            dt_IMEI.Columns.Add("rKey", GetType(String))
'            Dim DefAmtF As Double = 0
'            Dim ExSq As String = ""
'            Dim VrNo As String = dt_Refund.Rows(0).Item("VNo").ToString ' Dgv_Refund.Rows(0).Cells(7).Value.ToString ' "VNo"
'            Dim Store As String = dt_Refund.Rows(0).Item("Store").ToString '  Dgv_Refund.Rows(0).Cells(9).Value.ToString '"Store"
'            Dim IDate As String = dt_Refund.Rows(0).Item("IDate").ToString ' Dgv_Refund.Rows(0).Cells(19).Value.ToString() '  "IDate"
'            Dim isConsign_ As Integer = dt_Refund.Rows(0).Item("isConsig") ' Dgv_Refund.Rows(0).Cells(22).Value '"isConsig"
'            '---Pre Calculating
'            If is_ImeiUsed Then
'                For i As Integer = 0 To dt_Refund.Rows().Count - 1
'                    With dt_Refund.Rows(i)
'                        If .Item("Edit") = 1 And .Item("IMEI").ToString = "IMEI" Then
'                            Dim imei() As String = .Item("Org_IMEI").ToString.Split("£") ' .Cells(24).Value.ToString.Split("£") '"Org_IMEI"
'                            Dim Qty As Double = (.Item("OrgQty") - .Item("MinusQty")) ' .Cells(2).Value 'Qty
'                            If (imei.Count - 1) <> Qty Then
'                                With FrmNoData
'                                    .data_ = ("ဖုန်းအရေအတွက်နှင့် IMEI အရေအတွက် မတူပါ။ အမည်၊ " & dt_Refund.Rows(i).Item("StockName").ToString)
'                                    .ShowDialog()
'                                End With
'                                'MsgBox("ဖုန်းအရေအတွက်နှင့် IMEI အရေအတွက် မတူပါ။ အမည်၊ " & .Item("StockName").ToString) ' .Cells(1).Value.ToString)
'                                Exit Sub
'                            End If
'                        End If
'                    End With
'                Next
'            End If

'            For i As Integer = 0 To dt_Refund.Rows().Count - 1
'                With dt_Refund.Rows(i)
'                    If .Item("Edit") = 1 Then
'                        Dim DefQty As Double = .Item("MinusQty") ' .Cells(16).Value - .Cells(2).Value ' "OrgQty" "Qty"
'                        Dim K_Bcode As String = .Item("Barcode").ToString ' .Cells(8).Value ' "Barcode"
'                        Dim K_BPrice As Double = .Item("bPrice") '.Cells(4).Value ' "bPrice"
'                        Dim K_OrgPrice As Double = .Item("OrgPrice") ' .Cells(17).Value ' "OrgPrice"
'                        Dim isFOc As Integer = .Item("isFOC") ' .Cells(25).Value ' "isFOC"
'                        If DefQty <> 0 Then
'                            If is_ExpiredUsed = False And is_ImeiUsed And .Item("del_IMEI").ToString <> "" Then
'                                Dim g As String = ""
'                                Dim jsonObject As New JObject()
'                                jsonObject("RegKey") = RegKey
'                                jsonObject("K_Bcode") = K_Bcode
'                                jsonObject("VrNo") = VrNo
'                                jsonObject("cell23") = .Item("del_IMEI").ToString '  .Cells(23).Value.ToString ' "del_IMEI"
'                                Dim jsonToSend As String = jsonObject.ToString()
'                                Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Purchase/sp_Purchase_Return_IMEI_PreCheck_2", jsonToSend)
'                                If api.Success Then
'                                    g = api.val_1
'                                Else
'                                    With FrmNoData
'                                        .data_ = api.ErrorCode
'                                        .ShowDialog()
'                                    End With
'                                    'MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
'                                    Exit Sub
'                                End If

'                                If g <> "" Then
'                                    With FrmNoData
'                                        .data_ = ("နုတ်မည့် IMEI သည် ဆိုင်လက်ကျန်တွင်မရှိပါ။ အမည်၊  " & dt_Refund.Rows(i).Item("StockName").ToString)
'                                        .ShowDialog()
'                                    End With
'                                    'MsgBox("နုတ်မည့် IMEI သည် ဆိုင်လက်ကျန်တွင်မရှိပါ။ အမည်၊  " & .Item("StockName").ToString) '.Cells(1).Value.ToString)
'                                    Exit Sub
'                                End If
'                            End If
'                            If isFOc = 0 Then DefAmtF += DefQty * K_BPrice
'                        Else
'                            If isFOc = 0 Then DefAmtF += (.Item("OrgQty") - .Item("MinusQty")) * (K_OrgPrice - K_BPrice)
'                        End If
'                    End If
'                End With
'            Next

'            Dim ReFundAmt As Double = DefAmtF
'            Dim orderListnew As New List(Of Dictionary(Of String, String))()
'            For i As Integer = 0 To dt_Refund.Rows().Count - 1
'                With dt_Refund.Rows(i)
'                    If .Item("Edit") = 1 Then
'                        Dim map As New Dictionary(Of String, String)()
'                        map("DefQty") = .Item("MinusQty") ' (.Cells(16).Value - .Cells(2).Value).ToString '"OrgQty" "Qty"
'                        map("K_Bcode") = .Item("Barcode").ToString ' .Cells(8).Value.ToString() '"Barcode"
'                        map("AID") = .Item("AID") ' .Cells(12).Value.ToString() 'AID
'                        map("K_BPrice") = .Item("bPrice") ' .Cells(4).Value.ToString() '"bPrice"
'                        map("expDate") = .Item("ExpDate").ToString '.Cells(18).Value.ToString() ' "ExpDate"
'                        map("Cells23") = .Item("del_IMEI").ToString ' .Cells(23).Value.ToString() ' "del_IMEI"
'                        If .Table.Columns.Contains("PurchaseLineId") AndAlso Not Convert.IsDBNull(.Item("PurchaseLineId")) Then
'                            map("PurchaseLineId") = .Item("PurchaseLineId").ToString()
'                        End If
'                        orderListnew.Add(map)
'                    End If
'                End With
'            Next

'            Dim jsonObjectnew As New JObject()
'            jsonObjectnew("Currency_Rate") = Currency_Rate.ToString
'            jsonObjectnew("Rmk") = rmk
'            jsonObjectnew("Selected_SalePerson") = Selected_SalePerson
'            jsonObjectnew("LoginDate") = LoginDate.ToString("yyyy-MM-dd")
'            jsonObjectnew("RegKey") = RegKey
'            jsonObjectnew("Store") = Store
'            jsonObjectnew("is_ImeiUsed") = is_ImeiUsed.ToString
'            jsonObjectnew("isConsign_") = isConsign_.ToString
'            jsonObjectnew("is_ExpiredUsed") = is_ExpiredUsed.ToString
'            jsonObjectnew("VrNo") = VrNo
'            jsonObjectnew("ReFundAmt") = ReFundAmt.ToString
'            jsonObjectnew("LoginStore") = LoginStore
'            jsonObjectnew("LoginCashAccount") = LoginCashAccount
'            jsonObjectnew("RegAcNo") = RegAcNo
'            jsonObjectnew("LogType") = type
'            jsonObjectnew("address") = JArray.FromObject(orderListnew)
'            If Not String.IsNullOrWhiteSpace(returnNo) Then jsonObjectnew("purchaseReturnNo") = returnNo
'            Dim jsonToSendnew As String = jsonObjectnew.ToString()
'            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/Edit_Currency_Purchaseing", jsonToSendnew)
'            If responseDictnew.ContainsKey("message") Then
'                If responseDictnew("std") = 0 Then
'                    Try
'                        Dgv_Vr.Rows.Remove(Dgv_Vr.CurrentRow)
'                    Catch ex As Exception
'                        Dgv_Vr.Rows.Clear()
'                    End Try
'                    txtClrs()
'                End If
'                With FrmNoData
'                    .data_ = responseDictnew("message").ToString()
'                    .ShowDialog()
'                End With
'                'MsgBox(responseDictnew("message").ToString())
'            End If
'        Catch ex As Exception
'            With FrmNoData
'                .data_ = ex.Message
'                .ShowDialog()
'            End With
'            'MsgBox(ex.Message)
'        End Try
'    End Sub
'    '===========================================
'    'Public Sub Edit_Purchaseing(ByVal rmk As String) ', ByVal DelStd As Boolean)
'    '    Try
'    '        If is_StockQtyNoSale = False Then
'    '            If Intr_Condi = True Then
'    '                Dim BStr As String = ""
'    '                Dim QStr As String = ""
'    '                Dim pQtyStr As String = ""
'    '                Dim SStr As String = ""
'    '                Dim pAidStr As String = ""

'    '                Dim orderListnew As New List(Of Dictionary(Of String, String))()
'    '                Dim jsonObjectnew As New JObject()

'    '                For j As Integer = 0 To dt_Refund.Rows().Count - 1
'    '                    With dt_Refund.Rows(j)
'    '                        If .Item("Edit") = 1 Then
'    '                            Dim K_BCode As String = .Item("Barcode").ToString '  .Cells(8).Value ' "Barcode"
'    '                            Dim K_Store As String = .Item("Store").ToString '  .Cells(9).Value ' "Store"
'    '                            Dim DefQty As Double = .Item("MinusQty") '  .Cells(16).Value - .Cells(2).Value '"OrgQty"  "Qty"
'    '                            Dim AID As Integer = .Item("AID") ' .Cells(12).Value '"AID"
'    '                            If K_BCode <> "" Then
'    '                                Dim map As New Dictionary(Of String, String)()
'    '                                map("K_BCode") = K_BCode.ToString
'    '                                map("DefQty") = Math.Round(DefQty, 5)
'    '                                map("K_Store") = K_Store
'    '                                map("RegKey") = RegKey
'    '                                map("AID") = AID.ToString
'    '                                orderListnew.Add(map)
'    '                            End If
'    '                        End If
'    '                    End With
'    '                Next
'    '                jsonObjectnew("RegKey") = RegKey
'    '                jsonObjectnew("address") = JArray.FromObject(orderListnew)
'    '                Dim jsonToSendnew As String = jsonObjectnew.ToString()
'    '                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/PVr_CheckPRtnInQty", jsonToSendnew)
'    '                Dim Str As String = ""
'    '                If responseDictnew.ContainsKey("message") Then Str = responseDictnew("message").ToString()
'    '                If Str <> "" Then
'    '                    MsgBox("နုတ်မည့် အရေအတွက် မလုံလောက်ပါ Barcode " & Str)
'    '                    Exit Sub
'    '                End If
'    '            Else
'    '                MsgBox("Offline mode ဖြင့် သုံးမရပါ")
'    '                Exit Sub
'    '            End If
'    '        End If

'    '        If Intr_Condi = True Then
'    '            Dim isCuryPurchase As Integer = dt_Refund.Rows(0).Item("isCurrencyPurchase") ' Dgv_Refund.Rows(0).Cells(14).Value ' "isCurrencyPurchase"
'    '            If isCuryPurchase = 0 Then
'    '                Edit_MMK_Purchaseing(rmk)
'    '            Else
'    '                Edit_Currency_Purchaseing(rmk)
'    '            End If

'    '            lblName.Text = ""
'    '            lblAmount.Text = ""
'    '            lblSalePerson.Text = ""
'    '            lblCashBank.Text = ""

'    '            Dgv_Refund.Columns(7).Visible = False
'    '            Dgv_Refund.Columns(8).Visible = False
'    '            Dgv_Refund.Columns(6).Visible = False
'    '            isRefund = False
'    '            rtnType = ""
'    '            SelectedVouNo = ""
'    '        Else
'    '            MsgBox("Offline mode ဖြင့် သုံးမရပါ")
'    '        End If
'    '    Catch ex As Exception
'    '        MsgBox(ex.Message)
'    '    End Try
'    'End Sub
'    'Public Async Sub Edit_MMK_Purchaseing(ByVal rmk As String) ', ByVal DelStd_ As Boolean)
'    '    Try
'    '        Dim dt_Exp As New DataTable()
'    '        dt_Exp.Columns.Add("Barcode", GetType(String))
'    '        dt_Exp.Columns.Add("Qty", GetType(Double))
'    '        dt_Exp.Columns.Add("Store", GetType(String))
'    '        dt_Exp.Columns.Add("rKey", GetType(String))
'    '        dt_Exp.Columns.Add("ExpDate", GetType(String))

'    '        Dim dt_IMEI As New DataTable()
'    '        dt_IMEI.Columns.Add("BCode", GetType(String))
'    '        dt_IMEI.Columns.Add("VNo", GetType(Double))
'    '        dt_IMEI.Columns.Add("imeiList", GetType(String))
'    '        dt_IMEI.Columns.Add("rKey", GetType(String))

'    '        Dim DefAmt As Double = 0
'    '        Dim VrNo As String = dt_Refund.Rows(0).Item("VNo").ToString ' Dgv_Refund.Rows(0).Cells(7).Value.ToString '"VNo"
'    '        Dim Store As String = dt_Refund.Rows(0).Item("Store").ToString '  Dgv_Refund.Rows(0).Cells(9).Value.ToString '"Store"
'    '        Dim isCrdPurchase As Integer = dt_Refund.Rows(0).Item("isCreditPurchase") ' Dgv_Refund.Rows(0).Cells(13).Value '"isCreditPurchase"
'    '        Dim IDate As String = dt_Refund.Rows(0).Item("IDate").ToString '  Dgv_Refund.Rows(0).Cells(19).Value.ToString() ' "IDate"'
'    '        Dim isConsign_ As Integer = dt_Refund.Rows(0).Item("isConsig") ' Dgv_Refund.Rows(0).Cells(22).Value '"isConsig"
'    '        Dim isOpening_ As Integer = dt_Refund.Rows(0).Item("isOpening")
'    '        Dim b_SAID As Integer = dt_Refund.Rows(0).Item("SID") ' Dgv_Refund.Rows(0).Cells(10).Value '"SID"

'    '        If is_ImeiUsed Then
'    '            For j As Integer = 0 To dt_Refund.Rows().Count - 1
'    '                With dt_Refund.Rows(j)
'    '                    If .Item("Edit") = 1 And .Item("IMEI").ToString = "IMEI" Then
'    '                        Dim imei() As String = .Item("Org_IMEI").ToString.Split("£") ' .Cells(24).Value.ToString.Split("£") ' "Org_IMEI"
'    '                        Dim Qty As Double = (.Item("OrgQty") - .Item("MinusQty")) '.Cells(2).Value '"Qty"
'    '                        If (imei.Count - 1) <> Qty Then
'    '                            MsgBox("ဖုန်းအရေအတွက်နှင့် IMEI အရေအတွက် မတူပါ။ အမည်၊ " & .Item("StockName").ToString) '.Cells(1).Value.ToString)
'    '                            Exit Sub
'    '                        End If
'    '                    End If
'    '                End With
'    '            Next
'    '        End If
'    '        Dim CashBank As String = ""
'    '        Dim isCrdeit_ As Boolean = False
'    '        'Start
'    '        If isCrdPurchase = 1 And b_SAID <> 0 Then
'    '            With FrmReturnCashOrCreditvb
'    '                .ShowDialog()
'    '                isCrdeit_ = .isCredit
'    '            End With
'    '        End If
'    '        'End
'    '        If isCrdeit_ = False Then ' false လက်ငင် - ငွေပြန်အမ်း
'    '            With FrmRefundCashBank
'    '                .ShowDialog()
'    '                If .isReturn = False Then Exit Sub
'    '                CashBank = .cboBankName.Text
'    '            End With
'    '        End If

'    '        For i As Integer = 0 To dt_Refund.Rows().Count - 1
'    '            With dt_Refund.Rows(i)
'    '                If .Item("Edit") = 1 Then
'    '                    Dim DefQty As Double = .Item("MinusQty") ' .Cells(16).Value - .Cells(2).Value '"OrgQty" "Qty"
'    '                    Dim K_BPrice As Double = .Item("bPrice") ' .Cells(4).Value ' "bPrice"
'    '                    Dim K_OrgPrice As Double = .Item("OrgPrice") '.Cells(17).Value '"OrgPrice"
'    '                    Dim isFOc As Integer = .Item("isFOC") ' .Cells(25).Value ' "isFOC"
'    '                    Dim K_Bcode As String = .Item("Barcode").ToString ' .Cells(8).Value 'Barcode
'    '                    If DefQty <> 0 Then
'    '                        If is_ExpiredUsed = False And is_ImeiUsed And .Item("del_IMEI").ToString <> "" Then '  .Cells(23).Value.ToString <> "" Then '"del_IMEI"
'    '                            Dim g As String = ""
'    '                            Dim jsonObject As New JObject()
'    '                            jsonObject("RegKey") = RegKey
'    '                            jsonObject("K_Bcode") = K_Bcode
'    '                            jsonObject("VrNo") = VrNo
'    '                            jsonObject("cell23") = .Item("del_IMEI").ToString ' .Cells(23).Value.ToString '"del_IMEI"
'    '                            Dim jsonToSend As String = jsonObject.ToString()
'    '                            Dim api As ApiResult = Await PostJsonToApi_DT("Purchase/sp_Purchase_Return_IMEI_PreCheck_2", jsonToSend)
'    '                            If api.Success Then
'    '                                g = api.val_1
'    '                            Else
'    '                                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
'    '                                Exit Sub
'    '                            End If
'    '                            If g <> "" Then
'    '                                MsgBox("နုတ်မည့် IMEI သည် ဆိုင်လက်ကျန်တွင်မရှိပါ။ အမည်၊  " & .Item("StockName").ToString) ' .Cells(1).Value.ToString)
'    '                                Exit Sub
'    '                            End If
'    '                        End If
'    '                        If isFOc = 0 Then DefAmt += DefQty * K_BPrice
'    '                    Else
'    '                        If isFOc = 0 Then DefAmt += (.Item("OrgQty") - .Item("MinusQty")) * (K_OrgPrice - K_BPrice) '  .Cells(2).Value * (K_OrgPrice - K_BPrice)
'    '                    End If
'    '                End If
'    '            End With
'    '        Next
'    '        Dim ReFundAmt As Double = DefAmt
'    '        Dim orderListnew As New List(Of Dictionary(Of String, String))()
'    '        For i As Integer = 0 To dt_Refund.Rows().Count - 1
'    '            With dt_Refund.Rows(i)
'    '                If .Item("Edit") = 1 Then
'    '                    Dim map As New Dictionary(Of String, String)()
'    '                    map("DefQty") = .Item("MinusQty") ' (.Cells(16).Value - .Cells(2).Value).ToString '"OrgQty" "Qty"
'    '                    map("K_Bcode") = .Item("Barcode").ToString ' .Cells(8).Value.ToString() '"Barcode"
'    '                    map("AID") = .Item("AID") ' .Cells(12).Value.ToString() 'AID
'    '                    map("K_BPrice") = .Item("bPrice") ' .Cells(4).Value.ToString() '"bPrice"
'    '                    map("expDate") = .Item("ExpDate").ToString '.Cells(18).Value.ToString() ' "ExpDate"
'    '                    map("Cells23") = .Item("del_IMEI").ToString ' .Cells(23).Value.ToString() ' "del_IMEI"
'    '                    orderListnew.Add(map)
'    '                End If
'    '            End With
'    '        Next

'    '        If isCrdeit_ = True Then 'true ဆိုရင် ငွေ ပြန်မအမ်းတော့ဘူး /  false လက်ငင် - ငွေပြန်အမ်း
'    '            ReFundAmt = 0
'    '        End If
'    '        Dim jsonObjectnew As New JObject()
'    '        jsonObjectnew("Currency_Rate") = Currency_Rate.ToString
'    '        jsonObjectnew("Rmk") = rmk
'    '        jsonObjectnew("CashBank") = CashBank
'    '        jsonObjectnew("Selected_SalePerson") = Selected_SalePerson
'    '        jsonObjectnew("LoginDate") = LoginDate.ToString("yyyy-MM-dd")
'    '        jsonObjectnew("RegKey") = RegKey
'    '        jsonObjectnew("Store") = Store
'    '        jsonObjectnew("is_ImeiUsed") = is_ImeiUsed.ToString
'    '        jsonObjectnew("isConsign_") = isConsign_.ToString
'    '        jsonObjectnew("is_ExpiredUsed") = is_ExpiredUsed.ToString
'    '        jsonObjectnew("VrNo") = VrNo
'    '        jsonObjectnew("ReFundAmt") = ReFundAmt.ToString
'    '        jsonObjectnew("b_SAID") = b_SAID.ToString
'    '        jsonObjectnew("LoginStore") = LoginStore
'    '        jsonObjectnew("LoginCashAccount") = LoginCashAccount
'    '        jsonObjectnew("isCrdPurchase") = isCrdPurchase.ToString
'    '        jsonObjectnew("RegAcNo") = RegAcNo
'    '        jsonObjectnew("LogType") = rtnType
'    '        jsonObjectnew("isOpening") = isOpening_
'    '        jsonObjectnew("address") = JArray.FromObject(orderListnew)
'    '        Dim jsonToSendnew As String = jsonObjectnew.ToString()
'    '        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/Edit_MMK_Purchaseing", jsonToSendnew)
'    '        If responseDictnew.ContainsKey("message") Then
'    '            If responseDictnew("std") = 0 Then
'    '                Try
'    '                    Dgv_Vr.Rows.Remove(Dgv_Vr.CurrentRow)
'    '                Catch ex As Exception
'    '                    Dgv_Vr.Rows.Clear()
'    '                End Try
'    '                dt_Refund.Rows.Clear()
'    '                DgvRefund.Rows.Clear()
'    '                btnOk.Visible = False
'    '                btnDeleteVou.Visible = False
'    '            End If
'    '            MsgBox(responseDictnew("message").ToString())
'    '        End If
'    '    Catch ex As Exception
'    '        MsgBox(ex.Message)
'    '    End Try
'    'End Sub
'    'Public Async Sub Edit_Currency_Purchaseing(ByVal rmk As String)
'    '    Try
'    '        Dim dt_Exp As New DataTable()
'    '        dt_Exp.Columns.Add("Barcode", GetType(String))
'    '        dt_Exp.Columns.Add("Qty", GetType(Double))
'    '        dt_Exp.Columns.Add("Store", GetType(String))
'    '        dt_Exp.Columns.Add("rKey", GetType(String))
'    '        dt_Exp.Columns.Add("ExpDate", GetType(String))
'    '        '====================
'    '        Dim dt_IMEI As New DataTable()
'    '        dt_IMEI.Columns.Add("BCode", GetType(String))
'    '        dt_IMEI.Columns.Add("VNo", GetType(Double))
'    '        dt_IMEI.Columns.Add("imeiList", GetType(String))
'    '        dt_IMEI.Columns.Add("rKey", GetType(String))
'    '        Dim DefAmtF As Double = 0
'    '        Dim ExSq As String = ""
'    '        Dim VrNo As String = dt_Refund.Rows(0).Item("VNo").ToString ' Dgv_Refund.Rows(0).Cells(7).Value.ToString ' "VNo"
'    '        Dim Store As String = dt_Refund.Rows(0).Item("Store").ToString '  Dgv_Refund.Rows(0).Cells(9).Value.ToString '"Store"
'    '        Dim IDate As String = dt_Refund.Rows(0).Item("IDate").ToString ' Dgv_Refund.Rows(0).Cells(19).Value.ToString() '  "IDate"
'    '        Dim isConsign_ As Integer = dt_Refund.Rows(0).Item("isConsig") ' Dgv_Refund.Rows(0).Cells(22).Value '"isConsig"
'    '        '---Pre Calculating
'    '        If is_ImeiUsed Then
'    '            For i As Integer = 0 To dt_Refund.Rows().Count - 1
'    '                With dt_Refund.Rows(i)
'    '                    If .Item("Edit") = 1 And .Item("IMEI").ToString = "IMEI" Then
'    '                        Dim imei() As String = .Item("Org_IMEI").ToString.Split("£") ' .Cells(24).Value.ToString.Split("£") '"Org_IMEI"
'    '                        Dim Qty As Double = (.Item("OrgQty") - .Item("MinusQty")) ' .Cells(2).Value 'Qty
'    '                        If (imei.Count - 1) <> Qty Then
'    '                            MsgBox("ဖုန်းအရေအတွက်နှင့် IMEI အရေအတွက် မတူပါ။ အမည်၊ " & .Item("StockName").ToString) ' .Cells(1).Value.ToString)
'    '                            Exit Sub
'    '                        End If
'    '                    End If
'    '                End With
'    '            Next
'    '        End If

'    '        For i As Integer = 0 To dt_Refund.Rows().Count - 1
'    '            With dt_Refund.Rows(i)
'    '                If .Item("Edit") = 1 Then
'    '                    Dim DefQty As Double = .Item("MinusQty") ' .Cells(16).Value - .Cells(2).Value ' "OrgQty" "Qty"
'    '                    Dim K_Bcode As String = .Item("Barcode").ToString ' .Cells(8).Value ' "Barcode"
'    '                    Dim K_BPrice As Double = .Item("bPrice") '.Cells(4).Value ' "bPrice"
'    '                    Dim K_OrgPrice As Double = .Item("OrgPrice") ' .Cells(17).Value ' "OrgPrice"
'    '                    Dim isFOc As Integer = .Item("isFOC") ' .Cells(25).Value ' "isFOC"
'    '                    If DefQty <> 0 Then
'    '                        If is_ExpiredUsed = False And is_ImeiUsed And .Item("del_IMEI").ToString <> "" Then
'    '                            Dim g As String = ""
'    '                            Dim jsonObject As New JObject()
'    '                            jsonObject("RegKey") = RegKey
'    '                            jsonObject("K_Bcode") = K_Bcode
'    '                            jsonObject("VrNo") = VrNo
'    '                            jsonObject("cell23") = .Item("del_IMEI").ToString '  .Cells(23).Value.ToString ' "del_IMEI"
'    '                            Dim jsonToSend As String = jsonObject.ToString()
'    '                            Dim api As ApiResult = Await PostJsonToApi_DT("Purchase/sp_Purchase_Return_IMEI_PreCheck_2", jsonToSend)
'    '                            If api.Success Then
'    '                                g = api.val_1
'    '                            Else
'    '                                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
'    '                                Exit Sub
'    '                            End If

'    '                            If g <> "" Then
'    '                                MsgBox("နုတ်မည့် IMEI သည် ဆိုင်လက်ကျန်တွင်မရှိပါ။ အမည်၊  " & .Item("StockName").ToString) '.Cells(1).Value.ToString)
'    '                                Exit Sub
'    '                            End If
'    '                        End If
'    '                        If isFOc = 0 Then DefAmtF += DefQty * K_BPrice
'    '                    Else
'    '                        If isFOc = 0 Then DefAmtF += (.Item("OrgQty") - .Item("MinusQty")) * (K_OrgPrice - K_BPrice)
'    '                    End If
'    '                End If
'    '            End With
'    '        Next

'    '        Dim ReFundAmt As Double = DefAmtF
'    '        Dim orderListnew As New List(Of Dictionary(Of String, String))()
'    '        For i As Integer = 0 To dt_Refund.Rows().Count - 1
'    '            With dt_Refund.Rows(i)
'    '                If .Item("Edit") = 1 Then
'    '                    Dim map As New Dictionary(Of String, String)()
'    '                    map("DefQty") = .Item("MinusQty") ' (.Cells(16).Value - .Cells(2).Value).ToString '"OrgQty" "Qty"
'    '                    map("K_Bcode") = .Item("Barcode").ToString ' .Cells(8).Value.ToString() '"Barcode"
'    '                    map("AID") = .Item("AID") ' .Cells(12).Value.ToString() 'AID
'    '                    map("K_BPrice") = .Item("bPrice") ' .Cells(4).Value.ToString() '"bPrice"
'    '                    map("expDate") = .Item("ExpDate").ToString '.Cells(18).Value.ToString() ' "ExpDate"
'    '                    map("Cells23") = .Item("del_IMEI").ToString ' .Cells(23).Value.ToString() ' "del_IMEI"
'    '                    orderListnew.Add(map)
'    '                End If
'    '            End With
'    '        Next

'    '        Dim jsonObjectnew As New JObject()
'    '        jsonObjectnew("Currency_Rate") = Currency_Rate.ToString
'    '        jsonObjectnew("Rmk") = rmk
'    '        jsonObjectnew("Selected_SalePerson") = Selected_SalePerson
'    '        jsonObjectnew("LoginDate") = LoginDate.ToString("yyyy-MM-dd")
'    '        jsonObjectnew("RegKey") = RegKey
'    '        jsonObjectnew("Store") = Store
'    '        jsonObjectnew("is_ImeiUsed") = is_ImeiUsed.ToString
'    '        jsonObjectnew("isConsign_") = isConsign_.ToString
'    '        jsonObjectnew("is_ExpiredUsed") = is_ExpiredUsed.ToString
'    '        jsonObjectnew("VrNo") = VrNo
'    '        jsonObjectnew("ReFundAmt") = ReFundAmt.ToString
'    '        'jsonObjectnew("b_SAID") = b_SAID.ToString
'    '        jsonObjectnew("LoginStore") = LoginStore
'    '        jsonObjectnew("LoginCashAccount") = LoginCashAccount
'    '        'jsonObjectnew("isCrdPurchase") = isCrdPurchase.ToString
'    '        jsonObjectnew("RegAcNo") = RegAcNo
'    '        jsonObjectnew("LogType") = rtnType
'    '        jsonObjectnew("address") = JArray.FromObject(orderListnew)
'    '        Dim jsonToSendnew As String = jsonObjectnew.ToString()
'    '        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/Edit_Currency_Purchaseing", jsonToSendnew)
'    '        If responseDictnew.ContainsKey("message") Then
'    '            If responseDictnew("std") = 0 Then
'    '                Try
'    '                    Dgv_Vr.Rows.Remove(Dgv_Vr.CurrentRow)
'    '                Catch ex As Exception
'    '                    Dgv_Vr.Rows.Clear()
'    '                End Try
'    '                dt_Refund.Rows.Clear()
'    '                'DgvRefundedItem.Rows.Clear()
'    '                DgvRefund.Rows.Clear()
'    '                btnOk.Visible = False
'    '                btnDeleteVou.Visible = False
'    '            End If
'    '            'FrmSaleComplete.ShowToast(responseDictnew("message").ToString(), "Message")
'    '            MsgBox(responseDictnew("message").ToString())
'    '        End If
'    '    Catch ex As Exception
'    '        MsgBox(ex.Message)
'    '    End Try
'    'End Sub
'End Class
