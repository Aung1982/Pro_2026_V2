Imports System.Data.SQLite
Imports Microsoft.VisualBasic.ApplicationServices
Imports Newtonsoft.Json.Linq
Imports System.Net

Public Class FrmPurchaseReturnDialog
    Dim SelectAIDNo As String
    Dim UCPVr As UC_PVr = New UC_PVr
    Public sName As String
    Private Sub DesignDGV(ByVal dgv As DataGridView)
        With dgv
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft11
            .ColumnHeadersDefaultCellStyle.Font = Ft11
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
            .RowTemplate.Height = 45
        End With
    End Sub

    Private Sub FrmSaledRefundDialog_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(DgvRefundedItem)
        If UsesReturnFinanceV2() Then
            ConfigureReturnFinanceV2Panel()
        Else
            LoadBank()
        End If
        SelectAIDNo = ""
        Panel3.Visible = False

        txtQty.Text = "0"
        lblUnit.Text = ""
        SelectAIDNo = ""
        txtBarCode.Text = ""
        DgvRefundedItem.Rows.Clear()
        txtQty.Focus()

        If x_VrInPoint = True Then
            DgvRefundedItem.Columns(3).DefaultCellStyle.Format = "N2"
            DgvRefundedItem.Columns(4).DefaultCellStyle.Format = "N2"
            DgvRefundedItem.Columns(5).DefaultCellStyle.Format = "N2"
        Else
            DgvRefundedItem.Columns(3).DefaultCellStyle.Format = "N0"
            DgvRefundedItem.Columns(4).DefaultCellStyle.Format = "N0"
            DgvRefundedItem.Columns(5).DefaultCellStyle.Format = "N0"
        End If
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

            Dim AID As Integer = ChangeNumber(SelectAIDNo) 'ChangeNumber(Dgv_Refund.CurrentRow.Cells(5).Value.ToString)
            If AID > 0 Then
                Dim rows As DataRow() = UCPVr.dt_Refund.Select(" AID = '" & AID & "'") '& "' and Station = '" & LoginStore
                If rows.Count > 0 Then
                    'With FrmPurchaseEdit
                    Dim OrgQty As Double = rows(0).Item("OrgQty")
                    '.txtQty.Text = OrgQty 'Dgv_Refund.CurrentRow.Cells(2).Value '"Qty"
                    '.txtPOrgQty.Text = OrgQty 'Dgv_Refund.CurrentRow.Cells(2).Value '"Qty"
                    '.txtBarcode.Text = rows(0).Item("Barcode").ToString ' Dgv_Refund.CurrentRow.Cells(8).Value.ToString '"Barcode"
                    '.txtStockQty.Text = rows(0).Item("StockQty") ' Dgv_Refund.CurrentRow.Cells(20).Value '"StockQty"
                    '.lblUnit.Text = rows(0).Item("UName").ToString
                    '.lblUnit2.Text = rows(0).Item("UName").ToString
                    '.lblks.Text = rows(0).Item("CSign").ToString
                    '.txtPPrice.Text = rows(0).Item("bPrice")
                    '.txtpOrgPrice.Text = rows(0).Item("bPrice")
                    '.ShowDialog()

                    'lblUnit.Text = rows(0).Item("UName").ToString
                    Dim eQty As Double = ChangeNumber(txtQty.Text)
                    If eQty > OrgQty Then
                        With FrmNoData
                            .data_ = ("ရှိရင်အရေအတွက်ထက်ကျော်လွန်နေပါသည်။")
                            .ShowDialog()
                        End With
                        Exit Sub
                    Else
                        'rows(0).Item("MinusQty") = OrgQty - eQty
                        'rows(0).Item("Edit") = 1
                        Dim r As DataRow = rows(0)
                        r.BeginEdit()
                        r("MinusQty") = OrgQty - eQty
                        r("Edit") = 1
                        r.EndEdit()
                        r.AcceptChanges()
                    End If
                    txtQty.Text = "0"
                    lblUnit.Text = ""
                    SelectAIDNo = ""
                    txtBarCode.Text = ""
                    UpdateDgv()
                    txtBarCode.Focus()
                    'End With
                End If
            End If
        Catch ex As Exception
            MsgBox("Ex: " & ex.Message)
        End Try
    End Sub
    'Private Sub EditQty()
    '    Try
    '        If SelectAIDNo = "" Then
    '            With FrmNoData
    '                .data_ = "Select Item first!"
    '                .ShowDialog()
    '            End With
    '            Exit Sub
    '        End If

    '        Dim AID As Integer = ChangeNumber(SelectAIDNo) 'Dgv_Refund.CurrentRow.Cells(4).Value.ToString)
    '        If AID > 0 Then
    '            Dim rows As DataRow() = UCSVr.dt_Refund.Select(" AID = '" & AID & "'") '& "' and Station = '" & LoginStore
    '            If rows.Count > 0 Then
    '                'With FrmRefundQty
    '                Dim oQty As Double = rows(0).Item("oQty")
    '                lblUnit.Text = rows(0).Item("UName").ToString
    '                '.txt1Unit.Text = oQty
    '                '.ShowDialog()
    '                Dim eQty As Double = ChangeNumber(txtQty.Text)
    '                If eQty > oQty Then
    '                    With FrmNoData
    '                        .data_ = ("ရှိရင်အရေအတွက်ထက်ကျော်လွန်နေပါသည်။")
    '                        .ShowDialog()
    '                    End With
    '                    Exit Sub
    '                Else
    '                    'Dim q As Decimal = 0.5D
    '                    Dim q As Decimal = CDec(eQty)
    '                    Dim r As DataRow = rows(0)

    '                    r.BeginEdit()
    '                    r("mQty") = q
    '                    r("isEdit") = 1
    '                    'r("testQty") = q.ToString
    '                    r.EndEdit()
    '                    r.AcceptChanges()
    '                    'MsgBox("mQty=" & r("mQty").ToString() & " / isEdit=" & r("isEdit").ToString())
    '                    'rows(0).Item("mQty") = 0.5 'eQty ' oQty - eQty
    '                    'rows(0).Item("isEdit") = 0 '1
    '                    txtQty.Text = "0"
    '                    lblUnit.Text = ""
    '                    SelectAIDNo = ""
    '                    txtBarCode.Text = ""
    '                    UpdateDgv()
    '                    txtBarCode.Focus()
    '                End If
    '                'End With
    '            End If
    '        End If
    '        'End If
    '    Catch ex As Exception

    '    End Try
    'End Sub
    Private Sub UpdateDgv()
        Dim Total As Double = 0
        Dim k As Integer = 1
        DgvRefundedItem.Rows.Clear()
        If UCPVr.dt_Refund IsNot Nothing AndAlso UCPVr.dt_Refund.Rows.Count > 0 Then
            For j As Integer = 0 To UCPVr.dt_Refund.Rows().Count - 1
                With UCPVr.dt_Refund.Rows(j)
                    If .Item("MinusQty") > 0 Then
                        Dim rowIndex As Integer = DgvRefundedItem.Rows.Add()
                        DgvRefundedItem.Rows(rowIndex).Cells(0).Value = k
                        DgvRefundedItem.Rows(rowIndex).Cells(1).Value = .Item("StockName").ToString
                        DgvRefundedItem.Rows(rowIndex).Cells(2).Value = Tp(.Item("MinusQty")) & " " & .Item("UName").ToString
                        DgvRefundedItem.Rows(rowIndex).Cells(3).Value = .Item("bPrice")
                        DgvRefundedItem.Rows(rowIndex).Cells(4).Value = Tp(.Item("MinusQty") * .Item("bPrice"))
                        If .Item("CSign").ToString <> "" Then
                            DgvRefundedItem.Rows(rowIndex).Cells(5).Value = .Item("CSign").ToString
                        Else
                            DgvRefundedItem.Rows(rowIndex).Cells(5).Value = "Ks"
                        End If
                        DgvRefundedItem.Rows(rowIndex).Cells(6).Value = .Item("AID")
                        If Convert.ToInt32(.Item("isFOC")) = 0 Then
                            Total += CDbl(.Item("MinusQty")) * CDbl(.Item("bPrice"))
                        End If
                        k += 1
                    End If
                End With
            Next
        End If
        txtTotal.Text = Tp(Total)
    End Sub

    'Private Sub UpdateDgv()
    '    Dim Total As Double = 0
    '    DgvRefundedItem.Rows.Clear()
    '    If UCSVr.dt_Refund IsNot Nothing AndAlso UCSVr.dt_Refund.Rows.Count > 0 Then
    '        'dt_Refund AID,StockName,dQty,UName,Price,oQty,mQty,CID,IDate,Barcode,Store,isFOC,IMEI,StockName_o,isEdit
    '        Dim x As Integer = 0
    '        For k As Integer = 0 To UCSVr.dt_Refund.Rows().Count - 1
    '            With UCSVr.dt_Refund.Rows(k)
    '                If .Item("mQty") > 0 Then
    '                    DgvRefundedItem.Rows.Add()
    '                    DgvRefundedItem.Rows(x).Cells(0).Value = x + 1
    '                    DgvRefundedItem.Rows(x).Cells(1).Value = .Item("StockName_o").ToString
    '                    DgvRefundedItem.Rows(x).Cells(2).Value = Tp(.Item("mQty")) & " " & .Item("UName").ToString
    '                    DgvRefundedItem.Rows(x).Cells(3).Value = .Item("Price")
    '                    DgvRefundedItem.Rows(x).Cells(4).Value = Tp(.Item("mQty") * .Item("Price"))
    '                    DgvRefundedItem.Rows(x).Cells(5).Value = .Item("AID")
    '                    Total += (.Item("mQty") * .Item("Price"))
    '                    x += 1
    '                End If
    '            End With
    '        Next
    '    End If
    '    txtTotal.Text = Tp(Total)
    'End Sub
    '===============================
    Private Sub DgvRefundedItem_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DgvRefundedItem.CellFormatting
        If e.RowIndex < 0 Then Exit Sub
        If DgvRefundedItem.Columns(e.ColumnIndex).Name = "DataGridViewImageColumn2" Then
            e.Value = My.Resources.Resources.delete_in_dgv_7_2026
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
            Dim AID As Integer = ChangeNumber(DgvRefundedItem.CurrentRow.Cells(6).Value.ToString)
            If AID > 0 Then
                Dim rows As DataRow() = UCPVr.dt_Refund.Select(" AID = '" & AID & "'")
                If rows.Count > 0 Then
                    rows(0).Item("MinusQty") = 0
                    rows(0).Item("Edit") = 0
                    UpdateDgv()
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub chkRefundAllItem_CheckedChanged(sender As Object, e As EventArgs) Handles chkRefundAllItem.CheckedChanged
        If chkRefundAllItem.Checked Then
            For k As Integer = 0 To UCPVr.dt_Refund.Rows().Count - 1
                UCPVr.dt_Refund.Rows(k).Item("MinusQty") = UCPVr.dt_Refund.Rows(k).Item("OrgQty")
                UCPVr.dt_Refund.Rows(k).Item("Edit") = 1
            Next
        Else
            For k As Integer = 0 To UCPVr.dt_Refund.Rows().Count - 1
                UCPVr.dt_Refund.Rows(k).Item("MinusQty") = 0
                UCPVr.dt_Refund.Rows(k).Item("Edit") = 0
            Next
        End If
        UpdateDgv()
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
            V_lbl(0) = sName
            V_lbl(1) = "Purchase Return Voucher"
            V_lbl(2) = ""
            V_lbl(3) = UCPVr.SelectedVouNo
            V_lbl(4) = LoginDate & ": " & TimeOfDay()
            V_lbl(5) = RegAcNo
            V_lbl(6) = ""
            V_lbl(7) = "0"
            V_lbl(8) = ""
            V_lbl(9) = ""
            V_lbl(10) = ""
            Global_Print(Lbl_P, Lbl_Dta, V_lbl, True, x_PrinterName, x_CrPrintVrSize, sName, 1, "Simple", 0)
        End If
    End Sub
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        'Try
        '    Dim rows As DataRow() = UCSVr.dt_Refund.Select(" isEdit = '1'") '& "' and Station = '" & LoginStore
        '    If rows.Count > 0 Then
        '        With FrmSetRntRmk
        '            .ShowDialog()
        '            If .isReturn Then Edit_Purchaseing(False, .txtRmk.Text)
        '        End With
        '    Else
        '        MsgBox("Refund လုပ်ရန် Data မရှိပါ။")
        '        Exit Sub
        '    End If
        'Catch ex As Exception
        '    MsgBox(ex.Message)
        'End Try

        '=================
        Try
            Dim rows As DataRow() = UCPVr.dt_Refund.Select(" Edit = '1'") '& "' and Station = '" & LoginStore
            If rows.Count > 0 Then
                With FrmSetRntRmk
                    .ShowDialog()
                    If .isReturn Then
                        If Not Edit_Purchaseing(.txtRmk.Text) Then Exit Sub
                    Else
                        Exit Sub
                    End If
                End With
            Else
                MsgBox("Refund လုပ်ရန် Data မရှိပါ။")
                Exit Sub
            End If
        Catch ex As Exception

        End Try
        UCPVr.SelectedVouNo = ""
        Me.Close()
    End Sub
    'SearchFrom Saled Item
    Private Sub txtBarCode_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtBarCode.TextChanged
        If txtBarCode.Text <> "" Then
            Panel3.Visible = True
            Find_List()
        Else
            Panel3.Visible = False
        End If
    End Sub

    Private Sub Find_List()
        Try
            DataGridView2.Rows.Clear()

            Dim rows As DataRow() = UCPVr.dt_Refund.Select(" StockName Like '" & txtBarCode.Text & "%' or Barcode Like '" & txtBarCode.Text & "%'")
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
                        Dim rows As DataRow() = UCPVr.dt_Refund.Select(" Barcode = '" & txtBarCode.Text & "'") '& "' and Station = '" & LoginStore
                        If rows.Count > 0 Then
                            lblUnit.Text = rows(0).Item("UName").ToString
                            txtQty.Text = rows(0).Item("OrgQty")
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
    '========== New Adding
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
    Private Function UsesReturnFinanceV2() As Boolean
        If UCPVr.dt_Refund Is Nothing OrElse UCPVr.dt_Refund.Rows.Count = 0 Then Return False
        Dim row As DataRow = UCPVr.dt_Refund.Rows(0)
        Return GetApiInt32OrZero(row, "isCurrencyPurchase") = 0 AndAlso
               GetApiInt32OrZero(row, "isConsig") = 0 AndAlso
               GetApiInt32OrZero(row, "isOpening") = 0
    End Function

    Private Sub ConfigureReturnFinanceV2Panel()
        RadCash.Visible = False
        RadBank.Visible = False
        RadCredit.Visible = False
        cboBankName.Visible = False

        Dim ruleLabel As New Label() With {
            .Name = "lblReturnFinanceRuleV2",
            .AutoSize = False,
            .Left = 18,
            .Top = 54,
            .Width = Math.Max(350, Panel1.Width - 36),
            .Height = 62,
            .BackColor = Color.FromArgb(238, 246, 248),
            .ForeColor = Color.FromArgb(24, 96, 110),
            .TextAlign = ContentAlignment.MiddleCenter,
            .Text = "Supplier ပေးရန်ရှိကို အရင်နုတ်ပြီး ပိုသော Refund ကိုသာ Cash / Bank Account ခွဲလက်ခံပါမည်။"
        }
        Panel1.Controls.Add(ruleLabel)
        ruleLabel.BringToFront()
    End Sub

    Private Shared Function GetApiValue(ByVal row As DataRow, ByVal columnName As String) As Object
        For Each column As DataColumn In row.Table.Columns
            If String.Equals(column.ColumnName, columnName, StringComparison.OrdinalIgnoreCase) Then
                Return row(column)
            End If
        Next
        Throw New InvalidOperationException("API response column missing: " & columnName)
    End Function

    Private Shared Function GetApiInt32OrZero(ByVal row As DataRow, ByVal columnName As String) As Integer
        Dim value As Object = GetApiValue(row, columnName)
        If value Is Nothing OrElse Convert.IsDBNull(value) OrElse
           String.IsNullOrWhiteSpace(Convert.ToString(value)) Then Return 0

        Dim result As Integer
        If Integer.TryParse(Convert.ToString(value), result) Then Return result
        Throw New InvalidOperationException("API response value is not a valid integer: " & columnName)
    End Function

    Private Function GetPurchaseOutstanding(ByVal purchaseNo As String, ByVal supplierId As Integer) As Decimal
        Dim url As String = HttpPrefix & "/api/v2/purchase-finance/payables/" & DbName &
            "?rKey=" & WebUtility.UrlEncode(RegKey) &
            "&storeName=" & WebUtility.UrlEncode(LoginStore) & "&openOnly=false"
        If supplierId > 0 Then url &= "&supplierId=" & supplierId.ToString()

        Dim source As DataTable = Api_DtTable_no_Anyc(url)
        If source Is Nothing Then
            Throw New InvalidOperationException("Supplier outstanding ကို API မှ မရရှိပါ။ SQL 006/API update ကို စစ်ပါ။")
        End If

        For Each row As DataRow In source.Rows
            If String.Equals(Convert.ToString(GetApiValue(row, "purchaseNo")), purchaseNo,
                             StringComparison.OrdinalIgnoreCase) Then
                Return Math.Max(0D, Convert.ToDecimal(GetApiValue(row, "outstandingAmount")))
            End If
        Next
        Return 0D
    End Function

    Private Function CalculateReturnAmount() As Decimal
        Dim total As Decimal = 0D
        For Each row As DataRow In UCPVr.dt_Refund.Rows
            If Convert.ToInt32(row("Edit")) = 1 AndAlso Convert.ToInt32(row("isFOC")) = 0 Then
                Dim returnQty As Decimal = Convert.ToDecimal(row("MinusQty"))
                Dim purchasePrice As Decimal = Convert.ToDecimal(row("bPrice"))
                Dim originalPrice As Decimal = Convert.ToDecimal(row("OrgPrice"))
                If returnQty <> 0D Then
                    total += returnQty * purchasePrice
                Else
                    total += (Convert.ToDecimal(row("OrgQty")) - returnQty) * (originalPrice - purchasePrice)
                End If
            End If
        Next
        Return Math.Round(total, 4)
    End Function

    Private Function NewPurchaseReturnNo() As String
        Return "PR-" & DateTime.Now.ToString("yyyyMMddHHmmssfff") & "-" &
               Guid.NewGuid().ToString("N").Substring(0, 8).ToUpperInvariant()
    End Function

    Public Function Edit_Purchaseing(ByVal rmk As String) As Boolean
        Try
            If is_StockQtyNoSale = False Then
                If Intr_Condi = True Then
                    Dim orderListnew As New List(Of Dictionary(Of String, String))()
                    Dim jsonObjectnew As New JObject()

                    For j As Integer = 0 To UCPVr.dt_Refund.Rows().Count - 1
                        With UCPVr.dt_Refund.Rows(j)
                            If .Item("Edit") = 1 Then
                                Dim K_BCode As String = .Item("Barcode").ToString
                                Dim K_Store As String = .Item("Store").ToString
                                Dim DefQty As Double = .Item("MinusQty")
                                Dim AID As Integer = .Item("AID")
                                If K_BCode <> "" Then
                                    Dim map As New Dictionary(Of String, String)()
                                    map("K_BCode") = K_BCode
                                    map("DefQty") = Math.Round(DefQty, 5).ToString()
                                    map("K_Store") = K_Store
                                    map("RegKey") = RegKey
                                    map("AID") = AID.ToString()
                                    orderListnew.Add(map)
                                End If
                            End If
                        End With
                    Next
                    jsonObjectnew("RegKey") = RegKey
                    jsonObjectnew("address") = JArray.FromObject(orderListnew)
                    Dim responseDictnew As Dictionary(Of String, Object) =
                        PostJsonToApi("Purchase/PVr_CheckPRtnInQty", jsonObjectnew.ToString())
                    Dim resultMessage As String = ""
                    If responseDictnew.ContainsKey("message") Then resultMessage = responseDictnew("message").ToString()
                    If resultMessage <> "" Then
                        MsgBox("နုတ်မည့် အရေအတွက် မလုံလောက်ပါ Barcode " & resultMessage)
                        Return False
                    End If
                Else
                    MsgBox("Offline mode ဖြင့် သုံးမရပါ")
                    Return False
                End If
            End If

            If Intr_Condi = False Then
                MsgBox("Offline mode ဖြင့် သုံးမရပါ")
                Return False
            End If

            Dim firstRow As DataRow = UCPVr.dt_Refund.Rows(0)
            Dim purchaseReturnNo As String = NewPurchaseReturnNo()
            Dim isCurrencyPurchase As Integer = GetApiInt32OrZero(firstRow, "isCurrencyPurchase")
            If isCurrencyPurchase <> 0 Then
                UCPVr.Edit_Currency_Purchaseing(rmk, "Purchase return", purchaseReturnNo)
                Return True
            End If

            Dim isCreditPurchase As Integer = GetApiInt32OrZero(firstRow, "isCreditPurchase")
            Dim supplierId As Integer = GetApiInt32OrZero(firstRow, "SID")
            Dim isConsignment As Integer = GetApiInt32OrZero(firstRow, "isConsig")
            Dim isOpening As Integer = GetApiInt32OrZero(firstRow, "isOpening")

            If (isCreditPurchase <> 0 OrElse isConsignment <> 0) AndAlso supplierId <= 0 Then
                MessageBox.Show("ဒီ Credit/Consignment voucher မှာ Supplier data မရှိပါ။ Supplier SID ကိုအရင်စစ်ပါ။",
                                "Purchase Return", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return False
            End If

            'Consignment/Opening: preserve the existing stock return path and do not post V2 finance.
            If isConsignment <> 0 OrElse isOpening <> 0 Then
                Dim legacyCredit As Boolean = isCreditPurchase = 1 AndAlso supplierId <> 0 AndAlso RadCredit.Checked
                Dim legacyCashBank As String = If(RadCash.Checked, "CASH", cboBankName.Text)
                Return UCPVr.Edit_MMK_Purchaseing(rmk, "Purchase return", isCreditPurchase,
                                                  supplierId, legacyCredit, legacyCashBank,
                                                  purchaseReturnNo)
            End If

            Dim purchaseNo As String = firstRow("VNo").ToString()
            Dim returnAmount As Decimal = CalculateReturnAmount()
            If returnAmount <= 0D Then
                MessageBox.Show("Return Amount သည် 0 ထက်ကြီးရပါမည်။", "Purchase Return",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return False
            End If

            Dim outstanding As Decimal = GetPurchaseOutstanding(purchaseNo, supplierId)
            Dim payableOffset As Decimal = Math.Min(returnAmount, outstanding)
            Dim refundRequired As Decimal = Math.Round(returnAmount - payableOffset, 4)
            Dim payments As New List(Of PurchaseReturnPaymentSplitRow)()

            If refundRequired > 0D Then
                Using splitDialog As New FrmPurchaseReturnPaymentSplitV2(
                    purchaseNo, returnAmount, payableOffset, refundRequired)
                    If splitDialog.ShowDialog(Me) <> DialogResult.OK Then Return False
                    payments.AddRange(splitDialog.Payments)
                End Using
            Else
                Dim confirmText As String = "Return Total " & returnAmount.ToString("N0") &
                    " ကို Supplier ပေးရန်ရှိထဲမှ နုတ်ပါမည်။" & Environment.NewLine & "ဆက်လုပ်မလား?"
                If MessageBox.Show(confirmText, "Purchase Return", MessageBoxButtons.YesNo,
                                   MessageBoxIcon.Question) <> DialogResult.Yes Then Return False
            End If

            Return UCPVr.Edit_MMK_Purchaseing(
                rmk, "Purchase return", isCreditPurchase, supplierId, False, "",
                purchaseReturnNo, returnAmount, payments)
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function

    '==========End Adding
End Class
