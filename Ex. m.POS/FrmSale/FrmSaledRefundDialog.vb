Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq

Public Class FrmSaledRefundDialog
    Dim SelectAIDNo As String
    Dim UCSVr As UC_SVr = New UC_SVr
    Public cName As String
    Private Sub DesignDGV(ByVal dgv As DataGridView)
        With dgv
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft13
            .ColumnHeadersDefaultCellStyle.Font = Ft13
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
    Private Sub FrmSaledRefundDialog_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(DgvRefundedItem)
        LoadBank()
        SelectAIDNo = ""
        Panel3.Visible = False

        txtQty.Text = "0"
        lblUnit.Text = ""
        SelectAIDNo = ""
        txtBarCode.Text = ""
        DgvRefundedItem.Rows.Clear()
        txtQty.Focus()
    End Sub
    Private Sub EditQty()
        Try
            If SelectAIDNo = "" Then
                With FrmNoData
                    .data_ = "Select Item first!"
                    .ShowDialog()
                End With
                Exit Sub
            End If

            Dim AID As Integer = ChangeNumber(SelectAIDNo) 'Dgv_Refund.CurrentRow.Cells(4).Value.ToString)
            If AID > 0 Then
                Dim rows As DataRow() = UCSVr.dt_Refund.Select(" AID = '" & AID & "'") '& "' and Station = '" & LoginStore 
                If rows.Count > 0 Then
                    'With FrmRefundQty
                    Dim oQty As Double = rows(0).Item("oQty")
                    lblUnit.Text = rows(0).Item("UName").ToString
                    'txtQty.Text = oQty
                    '.txt1Unit.Text = oQty
                    '.ShowDialog()
                    Dim eQty As Double = ChangeNumber(txtQty.Text)
                    If eQty > oQty Then
                        With FrmNoData
                            .data_ = ("ရှိရင်အရေအတွက်ထက်ကျော်လွန်နေပါသည်။")
                            .ShowDialog()
                        End With
                        Exit Sub
                    Else
                        'Dim q As Decimal = 0.5D
                        Dim q As Decimal = CDec(eQty)
                        Dim r As DataRow = rows(0)

                        r.BeginEdit()
                        r("mQty") = q
                        r("isEdit") = 1
                        'r("testQty") = q.ToString
                        r.EndEdit()
                        r.AcceptChanges()
                        'MsgBox("mQty=" & r("mQty").ToString() & " / isEdit=" & r("isEdit").ToString())
                        'rows(0).Item("mQty") = 0.5 'eQty ' oQty - eQty
                        'rows(0).Item("isEdit") = 0 '1
                        txtQty.Text = "0"
                        lblUnit.Text = ""
                        SelectAIDNo = ""
                        txtBarCode.Text = ""
                        UpdateDgv()
                        txtBarCode.Focus()
                    End If
                    'End With
                End If
            End If
            'End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub UpdateDgv()
        Dim Total As Double = 0
        DgvRefundedItem.Rows.Clear()
        If UCSVr.dt_Refund IsNot Nothing AndAlso UCSVr.dt_Refund.Rows.Count > 0 Then
            'dt_Refund AID,StockName,dQty,UName,Price,oQty,mQty,CID,IDate,Barcode,Store,isFOC,IMEI,StockName_o,isEdit
            Dim x As Integer = 0
            For k As Integer = 0 To UCSVr.dt_Refund.Rows().Count - 1
                With UCSVr.dt_Refund.Rows(k)
                    If .Item("mQty") > 0 Then
                        DgvRefundedItem.Rows.Add()
                        DgvRefundedItem.Rows(x).Cells(0).Value = x + 1
                        DgvRefundedItem.Rows(x).Cells(1).Value = .Item("StockName_o").ToString
                        DgvRefundedItem.Rows(x).Cells(2).Value = Tp(.Item("mQty")) & " " & .Item("UName").ToString
                        DgvRefundedItem.Rows(x).Cells(3).Value = .Item("Price")
                        DgvRefundedItem.Rows(x).Cells(4).Value = Tp(.Item("mQty") * .Item("Price"))
                        DgvRefundedItem.Rows(x).Cells(5).Value = .Item("AID")
                        Total += (.Item("mQty") * .Item("Price"))
                        x += 1
                    End If
                End With
            Next
        End If
        txtTotal.Text = Tp(Total)
    End Sub
    '===============================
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
                Dim rows As DataRow() = UCSVr.dt_Refund.Select(" AID = '" & AID & "'")
                If rows.Count > 0 Then
                    rows(0).Item("mQty") = 0
                    rows(0).Item("isEdit") = 0
                    UpdateDgv()
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub chkRefundAllItem_CheckedChanged(sender As Object, e As EventArgs) Handles chkRefundAllItem.CheckedChanged
        If chkRefundAllItem.Checked Then
            For k As Integer = 0 To UCSVr.dt_Refund.Rows().Count - 1
                UCSVr.dt_Refund.Rows(k).Item("mQty") = UCSVr.dt_Refund.Rows(k).Item("oQty")
                UCSVr.dt_Refund.Rows(k).Item("isEdit") = 1
            Next
        Else
            For k As Integer = 0 To UCSVr.dt_Refund.Rows().Count - 1
                UCSVr.dt_Refund.Rows(k).Item("mQty") = 0
                UCSVr.dt_Refund.Rows(k).Item("isEdit") = 0
            Next
        End If
        UpdateDgv()
    End Sub

    Private Async Sub getCB()
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("LoginCashAccount") = LoginCashAccount
            jsonObject("LoginStore") = LoginStore
            Dim jsonToSend As String = jsonObject.ToString()
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("Shop/sp_getCashAccountCashBankAmount_2", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                CashAccount_Table = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
            End If
        Catch ex As Exception

        End Try
        Me.Cursor = Cursors.Arrow
    End Sub
    Private Sub LoadBank()
        Try
            If CashAccount_Table.Rows.Count = 0 Then
                getCB()
            End If
        Catch ex As Exception
            getCB()
        End Try
        cboBankName.Items.Clear()
        For i As Integer = 0 To CashAccount_Table.Rows.Count - 1
            If CashAccount_Table.Rows(i).Item("Account") <> "CASH" And CashAccount_Table.Rows(i).Item("Account") <> "" Then
                cboBankName.Items.Add(CashAccount_Table.Rows(i).Item("Account"))
            End If
        Next
        'cboBankName.DataSource = CashAccount_Table
        'cboBankName.DisplayMember = "Account"
        Try
            cboBankName.SelectedIndex = 0
        Catch ex As Exception

        End Try
    End Sub
    Public Sub Edit_Purchaseing(ByVal DelStd As Boolean, ByVal rmk As String)
        Try

            If Intr_Condi = True Then
                Dim isCreditSale As Integer = UCSVr.dt_Refund.Rows(0).Item("isCrdSale")
                Dim CID_ As Integer = UCSVr.dt_Refund.Rows(0).Item("CID")
                Dim isCrdeit_ As Boolean = False
                'Start 
                If isCreditSale = 1 And CID_ <> 0 Then
                    'With FrmReturnCashOrCreditvb
                    '.ShowDialog()
                    isCrdeit_ = RadCredit.Checked '.isCredit
                    'End With
                End If
                'End

                Dim DefAmt As Double = 0
                Dim Store As String = ""
                Dim CashBank As String = ""
                If isCrdeit_ = False Then ' false လက်ငင် - ငွေပြန်အမ်း
                    If RadCash.Checked Then
                        CashBank = "CASH"
                    Else
                        CashBank = cboBankName.Text 'CASH မပါရ
                        If CashBank = "" Then
                            With FrmNoData
                                .data_ = "ဘဏ်အမည်ရွေးချယ်ပါ။"
                                .ShowDialog()
                            End With
                            Exit Sub
                        End If
                        'With FrmRefundCashBank
                        '    .ShowDialog()
                        '    If .isReturn = False Then Exit Sub
                        '    CashBank = .cboBankName.Text 'CASH မပါရ
                        'End With
                    End If
                End If

                'Qty * ((Price + Tax) - Discount)
                For j As Integer = 0 To UCSVr.dt_Refund.Rows().Count - 1
                    With UCSVr.dt_Refund.Rows(j)
                        If .Item("isEdit") = 1 And .Item("isFOC") = 0 Then
                            DefAmt += .Item("mQty") * .Item("Price")
                        End If
                    End With
                Next

                Dim ReFundAmt As Double = DefAmt
                Prt_Vr_DGV_2.Rows.Clear()
                Dim p As Integer = 0
                Dim PrintAmt As Double = 0 'ChangeNumber(txtAmount.Text)
                Dim orderListnew As New List(Of Dictionary(Of String, String))()
                For j As Integer = 0 To UCSVr.dt_Refund.Rows().Count - 1
                    With UCSVr.dt_Refund.Rows(j)
                        If .Item("isEdit") = 1 Then
                            Dim map As New Dictionary(Of String, String)()
                            map("SaveSuName") = .Item("SaveSuName").ToString
                            map("SaveSuQtyFList") = .Item("SaveSuQtyFList").ToString
                            map("SaveSuQty") = .Item("SaveSuQty").ToString
                            map("K_BPrice") = .Item("PPrice").ToString ' .Cells(9).Value.ToString()
                            map("K_Bcode") = .Item("Barcode").ToString ' .Cells(7).Value.ToString()
                            map("K_Store") = .Item("Store").ToString '  .Cells(8).Value.ToString()
                            map("AID") = .Item("AID").ToString '  .Cells(10).Value.ToString()
                            map("isConsign") = .Item("isConsign").ToString '  .Cells(18).Value.ToString()
                            map("IMEI") = .Item("IMEI").ToString '  .Cells(17).Value.ToString()
                            map("ReduceRQty") = .Item("mQty").ToString '  .Cells(24).Value.ToString()
                            map("sUName") = .Item("UName").ToString '  .Cells(33).Value.ToString() ' အသစ်ထည့်ထား
                            map("StockName") = .Item("StockName_o").ToString '  .Cells(1).Value.ToString() ' အသစ်ထည့်ထား
                            map("Price") = .Item("Price").ToString '  .Cells(3).Value.ToString() ' အသစ်ထည့်ထား 
                            'Print
                            Prt_Vr_DGV_2.Rows.Add()
                            Prt_Vr_DGV_2.Rows(p).Cells(0).Value = p + 1
                            Prt_Vr_DGV_2.Rows(p).Cells(1).Value = .Item("StockName_o").ToString
                            Prt_Vr_DGV_2.Rows(p).Cells(2).Value = .Item("mQty").ToString & " " & .Item("UName").ToString
                            Prt_Vr_DGV_2.Rows(p).Cells(3).Value = .Item("Price").ToString
                            Prt_Vr_DGV_2.Rows(p).Cells(4).Value = Tp(.Item("Price") * .Item("mQty")) ' Tpc(.Cells(8).Value)
                            Prt_Vr_DGV_2.Rows(p).Cells(5).Value = "0" 'Tpc(Dis)
                            Prt_Vr_DGV_2.Rows(p).Cells(6).Value = .Item("UName").ToString
                            Prt_Vr_DGV_2.Rows(p).Cells(7).Value = ""
                            PrintAmt += (.Item("Price") * .Item("mQty"))
                            p += 1
                            'End Prin
                            '#########
                            'ဒီနေရာကျန်
                            orderListnew.Add(map)
                        End If
                    End With
                Next

                If isCrdeit_ = True Then 'true ဆိုရင် ငွေ ပြန်မအမ်းတော့ဘူး /  false လက်ငင် - ငွေပြန်အမ်း
                    ReFundAmt = 0
                End If

                Dim jsonObjectnew As New JObject()
                jsonObjectnew("Rmk") = rmk
                jsonObjectnew("Selected_SalePerson") = Selected_SalePerson
                jsonObjectnew("CashBank") = CashBank
                jsonObjectnew("LoginDate") = LoginDate.ToString("yyyy-MM-dd")
                jsonObjectnew("RegKey") = RegKey
                jsonObjectnew("is_ImeiUsed") = is_ImeiUsed.ToString
                jsonObjectnew("is_ExpiredUsed") = is_ExpiredUsed.ToString
                jsonObjectnew("VrNo") = UCSVr.SelectedVouNo
                jsonObjectnew("ReFundAmt") = ReFundAmt.ToString
                jsonObjectnew("LoginStore") = LoginStore
                jsonObjectnew("LoginCashAccount") = LoginCashAccount
                jsonObjectnew("isCreditSale") = isCreditSale.ToString
                jsonObjectnew("RegAcNo") = RegAcNo
                jsonObjectnew("is_Consigment") = is_Consigment.ToString
                jsonObjectnew("CID_") = CID_.ToString
                jsonObjectnew("LogType") = "Sale refund" 'rtnType
                'Dim isFIFO_Lifi As Integer = 0
                'If St_GpCalculationType = 2 Then isFIFO_Lifi = 1
                'If St_GpCalculationType = 3 Then isFIFO_Lifi = 2
                'jsonObjectnew("FifoLifo") = isFIFO_Lifi.ToString

                jsonObjectnew("address") = JArray.FromObject(orderListnew)
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Me.Cursor = Cursors.WaitCursor
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/Edit_Refund_Sale", jsonToSendnew)
                Me.Cursor = Cursors.Arrow
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        Print(PrintAmt)
                        'Try
                        '    UCSVr.Dgv_Vr.Rows.Remove(UCSVr.Dgv_Vr.CurrentRow)
                        'Catch ex As Exception
                        '    UCSVr.Dgv_Vr.Rows.Clear()
                        'End Try
                        'UCSVr.dt_Refund.Rows.Clear()
                        'UCSVr.Dgv_Refund.Rows.Clear()
                        DgvRefundedItem.Rows.Clear()
                        'Empty()
                    End If
                    MsgBox(responseDictnew("message").ToString())
                End If
            Else
                MsgBox("Offline mode ဖြင့် သုံးမရပါ")
            End If
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub Print(ByVal amt As Double)
        If RadNotPrint.Checked = False Then
            Dim Lbl_P() As String
            ReDim Lbl_P(9)
            Lbl_P(0) = ""
            Lbl_P(1) = ""
            Lbl_P(2) = ""
            Lbl_P(3) = ""
            Lbl_P(4) = "စုစုပေါင်း"
            Lbl_P(5) = ""
            Lbl_P(6) = ""
            Lbl_P(7) = ""
            Lbl_P(8) = ""
            Lbl_P(9) = ""
            '        P_lbl_5 = Ar_lbl(4)
            VouFooterList = New List(Of Tuple(Of String, String, Boolean))()
            VouFooterList.Add(Tuple.Create("စုစုပေါင်း", Tpc(amt), False))

            Dim Lbl_Dta() As String
            ReDim Lbl_Dta(9)
            Lbl_Dta(0) = ""
            Lbl_Dta(1) = ""
            Lbl_Dta(2) = ""
            Lbl_Dta(3) = ""
            Lbl_Dta(4) = Tp(amt)
            Lbl_Dta(5) = ""
            Lbl_Dta(6) = ""
            Lbl_Dta(7) = ""
            Lbl_Dta(8) = ""
            Lbl_Dta(9) = ""

            Dim V_lbl() As String
            ReDim V_lbl(11)
            V_lbl(0) = cName
            V_lbl(1) = "Sale Refund Voucher"
            V_lbl(2) = ""
            V_lbl(3) = UCSVr.SelectedVouNo
            V_lbl(4) = LoginDate & ": " & TimeOfDay()
            V_lbl(5) = RegAcNo
            V_lbl(6) = ""
            V_lbl(7) = "0"
            V_lbl(8) = ""
            V_lbl(9) = ""
            V_lbl(10) = ""
            Global_Print(Lbl_P, Lbl_Dta, V_lbl, True, x_PrinterName, x_CrPrintVrSize, cName, 1, "Simple", 0)
        End If
    End Sub
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Try
            Dim rows As DataRow() = UCSVr.dt_Refund.Select(" isEdit = '1'") '& "' and Station = '" & LoginStore 
            If rows.Count > 0 Then
                With FrmSetRntRmk
                    .ShowDialog()
                    If .isReturn Then Edit_Purchaseing(False, .txtRmk.Text)
                End With
            Else
                MsgBox("Refund လုပ်ရန် Data မရှိပါ။")
                Exit Sub
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        UCSVr.SelectedVouNo = ""
        Me.Close()
    End Sub
    'SearchFrom Saled Item
    Private Sub txtBarCode_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtBarCode.TextChanged
        If txtBarCode.Text <> "" Then
            Panel3.Visible = True
            Find_List()
            'Find_List("(UPPER(Barcode) like UPPER('" & txtBarCode.Text & "%') or UPPER(SrtSName) like UPPER('" &
            '          txtBarCode.Text & "%'))  and UPPER(Store) = UPPER('" & LoginStore & "')  order by Barcode")
        Else
            Panel3.Visible = False
        End If
    End Sub
    Private Sub Find_List()
        Try
            DataGridView2.Rows.Clear()

            Dim rows As DataRow() = UCSVr.dt_Refund.Select(" StockName Like '" & txtBarCode.Text & "%' or Barcode Like '" & txtBarCode.Text & "%'")
            If rows.Count > 0 Then
                'rows(0).Item("mQty") = 0
                For j As Integer = 0 To rows.Count - 1
                    DataGridView2.Rows.Add()
                    With rows(j)
                        DataGridView2.Rows(j).Cells(0).Value = .Item("Barcode").ToString
                        DataGridView2.Rows(j).Cells(1).Value = .Item("StockName").ToString
                        DataGridView2.Rows(j).Cells(2).Value = .Item("UName").ToString
                        DataGridView2.Rows(j).Cells(3).Value = .Item("UName").ToString ' CalDta
                        DataGridView2.Rows(j).Cells(5).Value = .Item("AID").ToString
                        DataGridView2.Rows(j).Height = 45
                    End With
                Next
            Else
                Panel3.Visible = False
            End If
        Catch ex As Exception
            With FrmNoData
                .data_ = "Error : " & ex.Message
                .ShowDialog()
            End With
            'MsgBox("Error : " & ex.Message)
        End Try
    End Sub
    Private Sub DataGridView2_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView2.CellDoubleClick
        Try
            SelectAIDNo = DataGridView2.CurrentRow.Cells(5).Value
            txtBarCode.Text = DataGridView2.CurrentRow.Cells(0).Value
            txtBarCode.Focus()
        Catch ex As Exception
        End Try
        Panel3.Visible = False
    End Sub
    Private Sub DataGridView2_KeyDown(sender As Object, e As KeyEventArgs) Handles DataGridView2.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Try
                    SelectAIDNo = DataGridView2.CurrentRow.Cells(5).Value
                    txtBarCode.Text = DataGridView2.CurrentRow.Cells(0).Value
                    txtBarCode.Focus()
                Catch ex As Exception
                End Try
                Panel3.Visible = False
            Case Keys.Up
                If Panel3.Visible = True And DataGridView2.RowCount > 0 And DataGridView2.CurrentRow.Index = 0 Then
                    txtBarCode.Focus()
                End If
        End Select
    End Sub
    Private Sub txtBarCode_MouseDown(sender As Object, e As KeyEventArgs) Handles txtBarCode.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                If txtBarCode.Text <> "" Then
                    Try
                        Dim rows As DataRow() = UCSVr.dt_Refund.Select(" Barcode = '" & txtBarCode.Text & "'") '& "' and Station = '" & LoginStore 
                        If rows.Count > 0 Then
                            lblUnit.Text = rows(0).Item("UName").ToString
                            txtQty.Text = rows(0).Item("oQty")
                            SelectAIDNo = rows(0).Item("AID").ToString
                            txtQty.SelectAll()
                            txtQty.Focus()
                        Else
                            txtQty.Text = "0"
                            lblUnit.Text = ""
                            SelectAIDNo = ""
                        End If
                    Catch ex As Exception
                    End Try
                Else
                    txtQty.Text = "0"
                    lblUnit.Text = ""
                    SelectAIDNo = ""
                End If
        End Select
    End Sub
    Private Sub txtQty_KeyDown(sender As Object, e As KeyEventArgs) Handles txtQty.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                EditQty()
        End Select

    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        EditQty()
    End Sub
End Class