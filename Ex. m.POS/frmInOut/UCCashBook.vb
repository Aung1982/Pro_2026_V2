Imports System.Security.Cryptography
Imports System.Threading
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar
Imports Newtonsoft.Json.Linq
Public Class UCCashBook
    Public Shared U As UCCashBook
    'Public isLoadType As Integer
    Public Shared dt_left As DataTable = New DataTable()
    Public Shared dt_right As DataTable = New DataTable()
    Dim ClickType As String
    Public Sub New()
        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
            Exit Sub
        End If
        InitializeComponent()
        U = Me
    End Sub
    Public Sub UCCashBook_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(DgvCB)
        DesignDGV(DgvDetails)

        cboStore.DataSource = Store_Table
        cboStore.DisplayMember = "Store"

        cboStore.Text = LoginStore
    End Sub
    Private Sub ShowSplitView()
        PnlOpening.Visible = True
        PnlOpening.Dock = DockStyle.Right
        PnlOpening.Width = 327   ' သင့် UI အလိုက်
        pnlCashBook.Dock = DockStyle.Fill
    End Sub
    Private Sub ShowFillView()
        PnlOpening.Visible = False   ' 🔥 အဓိက
        PnlOpening.Dock = DockStyle.None

        pnlCashBook.Dock = DockStyle.Fill
    End Sub
    Public Async Sub LoadIni()
        If is_Opening Then
            'PnlOpening.Visible = True
            Label4.Visible = True
            btnOpening.Visible = True
            'ShowSplitView()
            'pnlCashBook.Location = New Point(0, 98)
            'pnlCashBook.Anchor = Anchor.Top.Bottom.Left.Right
        Else
            'PnlOpening.Visible = False
            Label4.Visible = False
            btnOpening.Visible = False

            'pnlCashBook.Width = 785 + PnlOpening.Width 'New Point(0 + PnlOpening.Width, 98)
        End If
        ClickType = ""
        lblDate.Text = txtSDate.Value.ToString("yyyy-MM-ddd")
        MstPlus.Hide()
        MstMinus.Hide()
        MstLedger.Hide()
        MstOpening.Hide()
        If P_Acc_CB = 0 Then
            MsgBox("Not Allowed!")
            btnFind.Enabled = False
            btnIn.Enabled = False
            BtnOut.Enabled = False
        Else
            btnFind.Enabled = True
            btnIn.Enabled = True
            BtnOut.Enabled = True
        End If

        'isUpdate = False
        If dt_left.Columns.Count = 0 Then
            dt_left.Columns.AddRange(New DataColumn() {
          New DataColumn("Title", GetType(String)),
          New DataColumn("Cash", GetType(String)),
           New DataColumn("Bank", GetType(String)),
            New DataColumn("Total", GetType(String)),
            New DataColumn("Key", GetType(String))
          })
        End If

        If dt_right.Columns.Count = 0 Then
            dt_right.Columns.AddRange(New DataColumn() {
          New DataColumn("Title", GetType(String)),
          New DataColumn("Cash", GetType(String)),
           New DataColumn("Bank", GetType(String)),
            New DataColumn("Total", GetType(String)),
            New DataColumn("Key", GetType(String))
          })
        End If

        DgvCB.Columns.Clear()
        DgvCB.AutoGenerateColumns = False
        DgvCB.Columns.Add("LDesc", "DESCRIPTION")
        DgvCB.Columns.Add("LCash", "CASH")
        DgvCB.Columns.Add("LBank", "BANK")
        DgvCB.Columns.Add("LTotal", "TOTAL")

        DgvCB.Columns.Add("RDesc", "DESCRIPTION")
        DgvCB.Columns.Add("RCash", "CASH")
        DgvCB.Columns.Add("RBank", "BANK")
        DgvCB.Columns.Add("RTotal", "Total")

        DgvCB.Columns.Add("LType", "-")
        DgvCB.Columns.Add("RType", "-")
        With DgvCB.Columns
            .Item("LDesc").FillWeight = 28
            .Item("LCash").FillWeight = 11
            .Item("LBank").FillWeight = 11

            .Item("RDesc").FillWeight = 28
            .Item("RCash").FillWeight = 11
            .Item("RBank").FillWeight = 11

        End With
        DgvCB.Columns("LDesc").DisplayIndex = 0
        DgvCB.Columns("LCash").DisplayIndex = 1
        DgvCB.Columns("LBank").DisplayIndex = 2

        DgvCB.Columns("RDesc").DisplayIndex = 3
        DgvCB.Columns("RCash").DisplayIndex = 4
        DgvCB.Columns("RBank").DisplayIndex = 5
        'DgvCB.Columns("RBank").Width = 150
        DgvCB.DefaultCellStyle.Padding = New Padding(0)

        DgvCB.Columns.Item("LTotal").Visible = False
        DgvCB.Columns.Item("RTotal").Visible = False
        DgvCB.Columns.Item("LType").Visible = False
        DgvCB.Columns.Item("RType").Visible = False

        DgvCB.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        DgvCB.Columns("LTotal").AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        DgvCB.Columns("RTotal").AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        DgvCB.Columns("LType").AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        DgvCB.Columns("RType").AutoSizeMode = DataGridViewAutoSizeColumnMode.None

        DgvCB.Columns("LTotal").Width = 1
        DgvCB.Columns("RTotal").Width = 1
        DgvCB.Columns("LType").Width = 1
        DgvCB.Columns("RType").Width = 1

        DgvCB.Columns.Item("LTotal").FillWeight = 1
        DgvCB.Columns.Item("RTotal").FillWeight = 1
        DgvCB.Columns.Item("LType").FillWeight = 1
        DgvCB.Columns.Item("RType").FillWeight = 1

        DgvCB.Columns("LCash").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")
        DgvCB.Columns("LBank").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")
        DgvCB.Columns("RCash").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")
        DgvCB.Columns("RBank").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")

        DgvCB.Columns("LCash").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        DgvCB.Columns("LBank").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        DgvCB.Columns("RCash").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        DgvCB.Columns("RBank").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

        DgvCB.DefaultCellStyle.WrapMode = DataGridViewTriState.True
        DgvCB.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells

        'DgvCB.Columns("LDesc").DefaultCellStyle.WrapMode = DataGridViewTriState.True
        'DgvCB.Columns("RDesc").DefaultCellStyle.WrapMode = DataGridViewTriState.True

        DataSetFrom_(LoginStore)

        If x_VrInPoint = True Then
            DgvDetails.Columns(1).DefaultCellStyle.Format = "N2"
            'DgvCB.Columns(2).DefaultCellStyle.Format = "N2"
            'DgvCB.Columns(3).DefaultCellStyle.Format = "N2"
            'DgvCB.Columns(5).DefaultCellStyle.Format = "N2"
            'DgvCB.Columns(6).DefaultCellStyle.Format = "N2"
            'DgvCB.Columns(7).DefaultCellStyle.Format = "N2"
        Else
            DgvDetails.Columns(1).DefaultCellStyle.Format = "N0"
            'DgvCB.Columns(2).DefaultCellStyle.Format = "N0"
            'DgvCB.Columns(3).DefaultCellStyle.Format = "N0"
            'DgvCB.Columns(5).DefaultCellStyle.Format = "N0"
            'DgvCB.Columns(6).DefaultCellStyle.Format = "N0"
            'DgvCB.Columns(7).DefaultCellStyle.Format = "N0"
        End If

        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("LoginCashAccount") = LoginCashAccount
        jsonObject("LoginStore") = LoginStore
        Dim jsonToSend As String = jsonObject.ToString()
        Dim api As ApiResult = Await PostJsonToApi_DT("Shop/sp_getCashAccountCashBankAmount_2", jsonToSend)
        If api.Success Then
            CashAccount_Table = api.Table
        Else
            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
        End If
        DgvDetails.DataSource = Nothing
        'DgvCB.Columns("colNo").AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        'DgvCB.Columns("colNo").Width = 50
    End Sub
    Private Sub DesignDGV(ByVal dgv As DataGridView)
        With dgv
            .RowTemplate.Height = 38
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft11
            .ColumnHeadersDefaultCellStyle.Font = Ft11

            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(125, 125, 125)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(125, 125, 125)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(125, 125, 125)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White

            .AlternatingRowsDefaultCellStyle.BackColor = Color.White 'Color.FromArgb(247, 247, 247) '  Color.WhiteSmoke

            .GridColor = Color.FromArgb(190, 190, 190)
            .DefaultCellStyle.BackColor = Color.White ' Color.FromArgb(247, 247, 247) 'Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.White ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub
    Private Async Sub DataSetFrom_2(ByVal st As String)
        If st = "" Then
            lblStore.Text = "ဆိုင်/ဆိုင်ခွဲ၊ အားလုံး"
        Else
            lblStore.Text = "ဆိုင်/ဆိုင်ခွဲ၊ " & st
        End If

        dt_right.Rows.Clear()
        dt_left.Rows.Clear()
        DgvCB.Rows.Clear()
        'DgvRow.DataSource = Nothing
        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("Store") = cboStore.Text
        jsonObject("IDate") = txtSDate.Value.ToString("yyyy-MM-dd")
        Dim jsonToSend As String = jsonObject.ToString()
        Dim dt_d As DataTable
        Me.Cursor = Cursors.WaitCursor
        Dim api As ApiResult = Await PostJsonToApi_DT("Cash/getCashBook_SP_dt_2", jsonToSend)
        Me.Cursor = Cursors.Arrow
        If api.Success Then
            dt_d = api.Table
        Else
            MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
            Exit Sub

        End If
        'New End
        DGV_Insert(dt_d)
        'LoadAll()
        Rpt_Print_Label = "Cash Book (Today)"
        Rpt_Print_Dgv = DgvCB
        'Catch ex As Exception

        'End Try
    End Sub
    Private Sub DGV_Insert(ByVal dt As DataTable)
        Dim InAmt As Double = 0
        Dim InAmt_b As Double = 0
        Dim OutAmt As Double = 0
        Dim OutAmt_b As Double = 0
        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
            Dim rw As Integer = 0
            Dim Dr() As DataRow
            Dr = dt.Select("IOs = 0")
            For i As Integer = 0 To Dr.Length - 1
                If (Dr(i).Item("Amt") > 0 Or Dr(i).Item("Amt_b")) Then 'Or Dr(i).Item("Description") = "ယနေ့စာရင်းဖွင့်ငွေ" Then
                    DgvCB.Rows.Add()
                    DgvCB.Rows(rw).Cells(0).Value = Dr(i).Item("Description")
                    DgvCB.Rows(rw).Cells(1).Value = Tp(Dr(i).Item("Amt")).ToString
                    DgvCB.Rows(rw).Cells(2).Value = Tp(Dr(i).Item("Amt_b")).ToString
                    DgvCB.Rows(rw).Cells(3).Value = Tp(Dr(i).Item("Amt") + Dr(i).Item("Amt_b")).ToString
                    If Dr(i).Item("Description") = "ယနေ့စာရင်းဖွင့်ငွေ" Then
                        DgvCB.Rows(rw).Cells(0).Style.ForeColor = Sl_Clr
                        DgvCB.Rows(rw).Cells(1).Style.ForeColor = Sl_Clr
                        DgvCB.Rows(rw).Cells(2).Style.ForeColor = Sl_Clr
                    End If
                    DgvCB.Rows(rw).Cells(8).Value = Dr(i).Item("Type").ToString

                    InAmt += Dr(i).Item("Amt")
                    InAmt_b += Dr(i).Item("Amt_b")

                    rw += 1
                End If
            Next
            '#########################
            Dim rw_l As Integer = 1
            Dim Dr_r() As DataRow
            Dr_r = dt.Select("IOs = 1")
            For k As Integer = 0 To Dr_r.Length - 1

                If (Val(Dr_r(k).Item("Amt")) > 0 OrElse Val(Dr_r(k).Item("Amt_b")) > 0) Then 'Or Dr_r(k).Item("Description") = "ယနေ့စာရင်းပိတ်ငွေ" Then
                    If DgvCB.Rows.Count <= rw_l Then
                        DgvCB.Rows.Add()
                    End If

                    If Dr_r(k).Item("Description") = "ယနေ့စာရင်းပိတ်ငွေ" Then
                        Dim closing_ As Integer = DgvCB.Rows.Count - 1
                        DgvCB.Rows(closing_).Cells(4).Value = Dr_r(k).Item("Description")
                        DgvCB.Rows(closing_).Cells(5).Value = Tp(Dr_r(k).Item("Amt")).ToString
                        DgvCB.Rows(closing_).Cells(6).Value = Tp(Dr_r(k).Item("Amt_b")).ToString
                        DgvCB.Rows(closing_).Cells(7).Value = Tp(Dr_r(k).Item("Amt") + Dr(k).Item("Amt_b")).ToString

                        DgvCB.Rows(closing_).Cells(4).Style.ForeColor = Sl_Clr
                        DgvCB.Rows(closing_).Cells(5).Style.ForeColor = Sl_Clr
                        DgvCB.Rows(closing_).Cells(6).Style.ForeColor = Sl_Clr
                    Else
                        DgvCB.Rows(rw_l).Cells(4).Value = Dr_r(k).Item("Description")
                        DgvCB.Rows(rw_l).Cells(5).Value = Tp(Dr_r(k).Item("Amt")).ToString
                        DgvCB.Rows(rw_l).Cells(6).Value = Tp(Dr_r(k).Item("Amt_b")).ToString
                        DgvCB.Rows(rw_l).Cells(7).Value = Tp(Dr_r(k).Item("Amt") + Dr(k).Item("Amt_b")).ToString
                    End If

                    DgvCB.Rows(rw_l).Cells(9).Value = Dr_r(k).Item("Type").ToString
                    OutAmt += Dr_r(k).Item("Amt")
                    OutAmt_b += Dr_r(k).Item("Amt_b")
                    rw_l += 1
                End If
            Next
            DgvCB.Rows.Add()
            Dim ls_rw As Integer = DgvCB.Rows.Count - 1

            DgvCB.Rows(ls_rw).Cells(0).Value = "စုစုပေါင်း"
            DgvCB.Rows(ls_rw).Cells(1).Value = Tp(InAmt)
            DgvCB.Rows(ls_rw).Cells(2).Value = Tp(InAmt_b)
            DgvCB.Rows(ls_rw).Cells(3).Value = Tp(InAmt + InAmt_b)

            DgvCB.Rows(ls_rw).Cells(4).Value = "စုစုပေါင်း"
            DgvCB.Rows(ls_rw).Cells(5).Value = Tp(OutAmt)
            DgvCB.Rows(ls_rw).Cells(6).Value = Tp(OutAmt_b)
            DgvCB.Rows(ls_rw).Cells(7).Value = Tp(OutAmt + OutAmt_b)
            DgvCB.Rows(ls_rw).DefaultCellStyle.BackColor = Color.FromArgb(247, 247, 247)
        End If
    End Sub
    Private Async Sub Prv_rcd_Search()
        DgvCB.Rows.Clear()
        dt_right.Rows.Clear()
        dt_left.Rows.Clear()
        Dim stMonth As String = txtSDate.Value.ToString("yyyy-MM-dd")
        Dim st As String = "Nothing"
        If cboStore.Text <> "" Then st = cboStore.Text
        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("Store") = st
        jsonObject("stMonth") = stMonth
        Dim jsonToSend As String = jsonObject.ToString()
        Dim dt_d As DataTable
        Me.Cursor = Cursors.WaitCursor
        Dim api As ApiResult = Await PostJsonToApi_DT("Cash/Prv_rcd_Search_2", jsonToSend)
        Me.Cursor = Cursors.Arrow
        If api.Success Then
            dt_d = api.Table
        Else
            MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
            Exit Sub
        End If
        'New End
        BuildCashBookGrid(dt_d)
        'DGV_Insert(dt_d)
        Rpt_Print_Label = "Cash Book (" & stMonth & ")"
        Rpt_Print_Dgv = DgvCB
    End Sub
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles btnIn.Click
        'FrmIn.ShowDialog()
        Dim x_ As Integer = btnIn.Location.X
        Dim y_ As Integer = btnIn.Location.Y
        MstPlus.Left = x_ - MstPlus.Width
        MstPlus.Top = y_
        MstPlus.Show()

        'MstPlus.Left = (Me.ClientSize.Width - MstPlus.Width) \ 2
        'MstPlus.Top = (Me.ClientSize.Height - MstPlus.Height) \ 2
        'MstPlus.Show()
        'DataSetFrom_(LoginStore)
    End Sub
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles BtnOut.Click
        'FrmOut.ShowDialog()
        'DataSetFrom_(LoginStore)
        Dim x_ As Integer = BtnOut.Location.X
        Dim y_ As Integer = BtnOut.Location.Y
        MstMinus.Left = x_ - MstMinus.Width
        MstMinus.Top = y_
        MstMinus.Show()

        'MstMinus.Left = (Me.ClientSize.Width - MstMinus.Width) \ 2
        'MstMinus.Top = (Me.ClientSize.Height - MstMinus.Height) \ 2
        'MstMinus.Show()
        'DataSetFrom_(LoginStore)
    End Sub
    Private Sub Button15_Click(sender As Object, e As EventArgs) Handles btnFind.Click
        'isLoadType = 0
        If txtSDate.Value.Date = Today.Date Then
            DataSetFrom_(cboStore.Text)
        Else
            Prv_rcd_Search()
        End If
        lblDate.Text = txtSDate.Value.ToString("yyyy-MM-dd")
    End Sub
    Private Sub PaidCreditByAmount_Click(sender As Object, e As EventArgs) Handles PaidCreditByAmount.Click
        FrmCustomerIn.Text = "အကြွေးရငွေ (ငွေပမာဏဖြင့်)"
        FrmCustomerIn.ShowDialog()
    End Sub
    Private Sub PaidCreditByVou_Click(sender As Object, e As EventArgs) Handles PaidCreditByVou.Click
        FrmCustomerInPaidByVouOnly.Text = "အကြွေးရငွေ (ဘောင်ချာဖြင့်)" ' PaidCreditByVou.Text
        FrmCustomerInPaidByVouOnly.ShowDialog()
    End Sub

    Private Sub ToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles CODMenuItem1.Click
        FrmCustomerInPaidByVouOnly.Text = "COD"
        FrmCustomerInPaidByVouOnly.ShowDialog()
    End Sub
    Private Sub CustomerAdvRcdMenuItem_Click(sender As Object, e As EventArgs) Handles CustomerAdvRcdMenuItem.Click
        FrmCustomerIn.Text = "စရံရ (Received Advance Payment)" ' AdvanceReceivedToolStripMenuItem.Text
        FrmCustomerIn.ShowDialog()
    End Sub
    Private Sub APCustomerMenuItem_Click(sender As Object, e As EventArgs) Handles APCustomerMenuItem.Click
        FrmCustomerIn.Text = "အခြားပေးရန်ရှိ (Other Payable)"
        FrmCustomerIn.ShowDialog()
    End Sub
    Private Sub APSupplierMenuItem_Click(sender As Object, e As EventArgs) Handles APSupplierMenuItem.Click
        FrmSupplierIn.Text = "အခြားပေးရန်ရှိ (Other Payable)"
        FrmSupplierIn.ShowDialog()
    End Sub
    Private Sub APOtherMenuItem_Click(sender As Object, e As EventArgs) Handles APOtherMenuItem.Click
        frmOtherIn.Text = "အခြားပေးရန်ရှိ (Other Payable)"
        frmOtherIn.ShowDialog()
    End Sub

    Private Sub APStaffMenuItem_Click(sender As Object, e As EventArgs) Handles APStaffMenuItem.Click
        FrmStaffIn.Text = "အခြားပေးရန်ရှိ (Other Payable)"
        FrmStaffIn.ShowDialog()
    End Sub

    Private Sub SaYanBackSupplierMenuItem_Click(sender As Object, e As EventArgs) Handles SaYanBackSupplierMenuItem.Click
        FrmSupplierIn.Text = "စရံပြန်အမ်းငွေရ (Received Advance Payment)" ' SaYanBackMenuItem.Text
        FrmSupplierIn.ShowDialog()
    End Sub

    Private Sub SaYanBackOtherMenuItem_Click(sender As Object, e As EventArgs) Handles SaYanBackOtherMenuItem.Click
        frmOtherIn.Text = "စရံပြန်အမ်းငွေရ (Received Advance Payment)" 'SaYanBackMenuItem.Text
        frmOtherIn.ShowDialog()
    End Sub

    Private Sub CustomerSiteBackMenuItem_Click(sender As Object, e As EventArgs) Handles CustomerSiteBackMenuItem.Click
        FrmCustomerIn.Text = "ခေတ္တချေးငွေပြန်ရ (Received Other Receivable)"
        FrmCustomerIn.ShowDialog()
    End Sub

    Private Sub SupplierSiteBackMenuItem_Click(sender As Object, e As EventArgs) Handles SupplierSiteBackMenuItem.Click
        FrmSupplierIn.Text = "ခေတ္တချေးငွေပြန်ရ (Received Other Receivable)"
        FrmSupplierIn.ShowDialog()
    End Sub

    Private Sub StaffSiteBackToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles StaffSiteBackToolStripMenuItem.Click
        FrmStaffIn.Text = "ခေတ္တချေးငွေပြန်ရ (Received Other Receivable)"
        FrmStaffIn.ShowDialog()
    End Sub

    Private Sub OtherSiteBackMenuItem_Click(sender As Object, e As EventArgs) Handles OtherSiteBackMenuItem.Click
        frmOtherIn.Text = "ခေတ္တချေးငွေပြန်ရ (Received Other Receivable)"
        frmOtherIn.ShowDialog()
    End Sub

    Private Sub BankToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BankToolStripMenuItem.Click
        FrmBankHire.Text = "ဘဏ်ချေးငွေရ (Bank Loan)"
        FrmBankHire.ShowDialog()
    End Sub

    Private Sub OthIncomeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles OthIncomeToolStripMenuItem.Click
        FrmGeneralIncome.Text = "အခြားဝင်ငွေ Other Income" ' "အထွေထွေရငွေ (Other Income)"
        FrmGeneralIncome.ShowDialog()
    End Sub

    Private Sub CapitalToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CapitalToolStripMenuItem.Click
        FrmCapitalIn.ShowDialog()
    End Sub

    Private Sub OtherPrePaidMenuItem_Click(sender As Object, e As EventArgs) Handles OtherPrePaidMenuItem.Click
        FrmPrePaidIncome.ShowDialog()
    End Sub


    Private Sub CLoseToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CLoseToolStripMenuItem.Click
        DataSetFrom_(cboStore.Text)
        MstPlus.Hide()
    End Sub



    Private Sub ToolStripMenuItem16_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem16.Click
        FrmCustomerOut.Text = "စရံငွေပြန်အမ်း (Repaid  Advance Received)"
        FrmCustomerOut.ShowDialog()
    End Sub

    Private Sub ToolStripMenuItem19_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem19.Click
        FrmCustomerOut.Text = "ခေတ္တချေးငွေပေး (Other Receivable)"
        FrmCustomerOut.ShowDialog()
    End Sub


    Private Sub ToolStripMenuItem29_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem29.Click
        FrmSupplierOut.Text = "အကြွေးဆပ် (ငွေပမာဏဖြင့်)"
        FrmSupplierOut.ShowDialog()
    End Sub

    Private Sub ToolStripMenuItem30_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem30.Click
        FrmSupplierPaidByVouOnly.Text = "အကြွေးဆပ် (ဘောင်ချာဖြင့်)"
        FrmSupplierPaidByVouOnly.ShowDialog()
    End Sub

    Private Sub ToolStripMenuItem18_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem18.Click
        FrmSupplierOut.Text = "စရံပေး (Advance Payment)"
        FrmSupplierOut.ShowDialog()
    End Sub

    Private Sub ToolStripMenuItem20_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem20.Click
        FrmSupplierOut.Text = "ခေတ္တချေးငွေပေး (Other Receivable)"
        FrmSupplierOut.ShowDialog()
    End Sub

    Private Sub ToolStripMenuItem22_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem22.Click
        FrmOtherOut.Text = "ခေတ္တချေးငွေပေး (Other Receivable)"
        FrmOtherOut.ShowDialog()
    End Sub

    Private Sub ToolStripMenuItem21_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem21.Click
        FrmStaffOut.Text = "ခေတ္တချေးငွေပေး (Other Receivable)"
        FrmStaffOut.ShowDialog()
    End Sub

    Private Sub ToolStripMenuItem15_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem15.Click
        FrmCustomerOut.Text = "အခြားပေးရန်ရှိပေး (Paid Other Payable)"
        FrmCustomerOut.ShowDialog()
    End Sub
    Private Sub SupplierToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SupplierToolStripMenuItem.Click
        'Supplier
        FrmSupplierOut.Text = "အခြားပေးရန်ရှိပေး (Paid Other Payable)"
        FrmSupplierOut.ShowDialog()
    End Sub

    Private Sub ဝနထမToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ဝနထမToolStripMenuItem.Click
        'Staff
        FrmStaffOut.Text = "အခြားပေးရန်ရှိပေး (Paid Other Payable)"
        FrmStaffOut.ShowDialog()
    End Sub
    Private Sub OtherToolStripMenuItem2_Click(sender As Object, e As EventArgs) Handles OtherToolStripMenuItem2.Click
        'Other
        FrmOtherOut.Text = "အခြားပေးရန်ရှိပေး (Paid Other Payable)"
        FrmOtherOut.ShowDialog()
    End Sub

    Private Sub ToolStripMenuItem23_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem23.Click
        FrmBankLoneForPaid.Text = "ဘဏ်ချေးငွေဆပ် (Repaid Loan)"
        FrmBankLoneForPaid.ShowDialog()
    End Sub

    Private Sub ToolStripMenuItem24_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem24.Click
        If is_Consigment Then
            FrmConsignPaid.ShowDialog()
        Else
            MsgBox("Consigment Sale ပိတ်ထားပါသည်။")
        End If
        'FrmSupplierOutPaidConsign.Text = "Consignment အတွက် ပေးငွေ"
        'FrmSupplierOutPaidConsign.ShowDialog()
    End Sub

    Private Sub ToolStripMenuItem8_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem8.Click
        FrmCB_CATransfer.ShowDialog()
    End Sub

    Private Sub ToolStripMenuItem9_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem9.Click
        FrmExpenseOut.Text = "ပိုင်ရှင်ယူငွေ (Cash Drawing)"
        FrmExpenseOut.ShowDialog()
    End Sub

    Private Sub ToolStripMenuItem25_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem25.Click
        'Depc
        FrmKyoTinPayPrePaidExpns.Text = "ကြိုတင်ပေးအသုံးစာရိတ်(Prepaid Expense)"
        FrmKyoTinPayPrePaidExpns.ShowDialog()
    End Sub


    Private Sub ToolStripMenuItem27_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem27.Click
        FrmFixedAssets.ShowDialog()
    End Sub

    Private Sub ToolStripMenuItem13_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem13.Click
        FrmPaidForTax.Text = "ပေးရန်ရှိအခွန် (ပေး) (commercial tax)"
        FrmPaidForTax.ShowDialog()
    End Sub

    Private Sub ToolStripMenuItem28_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem28.Click
        FrmFixedConsignPaid.Text = "ပုံသေပိုင်အရစ်ကျဆပ်"
        FrmFixedConsignPaid.ShowDialog()
    End Sub

    Private Sub ToolStripMenuItem14_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem14.Click
        FrmExpense.ShowDialog()
    End Sub

    Private Sub CloseMinusMenuItem_Click_1(sender As Object, e As EventArgs) Handles CloseMinusMenuItem.Click
        DataSetFrom_(cboStore.Text)
        MstMinus.Hide()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles PictureBox4.Click
        Dim x_ As Integer = PictureBox4.Location.X
        Dim y_ As Integer = PictureBox4.Location.Y
        MstLedger.Left = x_ - MstLedger.Width
        MstLedger.Top = y_
        MstLedger.Show()

        'MstLedger.Left = (Me.ClientSize.Width - MstLedger.Width) \ 2
        'MstLedger.Top = (Me.ClientSize.Height - MstLedger.Height) \ 2
        'MstLedger.Show()
    End Sub

    Private Sub ToolStripMenuItem57_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem57.Click
        MstLedger.Hide()
    End Sub

    Private Sub ToolStripMenuItem11_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem11.Click
        FrmPayYanShiExpense.Text = "ပေးရန်ရှိအသုံးစားရိတ်"
        FrmPayYanShiExpense.ShowDialog()
        MstLedger.Hide()
    End Sub

    Private Sub ToolStripMenuItem31_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem31.Click
        FrmPayYanShiExpense.Text = "ရရန်ရှိဝင်ငွေ"
        FrmPayYanShiExpense.ShowDialog()
        MstLedger.Hide()
    End Sub

    Private Sub OtherToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles OtherToolStripMenuItem1.Click
        FrmPayYanShiPaid.Text = "ပေးရန်ရှိအသုံးစရိတ်ပေး (Paid Accrued Expenses)"
        FrmPayYanShiPaid.ShowDialog()
    End Sub

    Private Sub OtherToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles OtherToolStripMenuItem.Click
        FrmPayYanShiPaid.Text = "ရရန်ရှိဝင်ငွေရ (Received Accrued Income)"
        FrmPayYanShiPaid.ShowDialog()
    End Sub

    Private Sub ToolStripMenuItem26_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem26.Click
        FrmSaleDepItem.ShowDialog()
    End Sub

    Private Sub CloseToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles CloseToolStripMenuItem1.Click
        MstOpening.Hide()
    End Sub

    Private Sub ToolStripMenuItem35_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem35.Click
        FrmPrePaidIncomeOpening.ShowDialog()
        MstOpening.Hide()
    End Sub

    Private Sub ToolStripMenuItem36_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem36.Click
        FrmKyoTinPayPrePaidExpnsOpening.ShowDialog()
        MstOpening.Hide()
    End Sub

    Private Sub ToolStripMenuItem37_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem37.Click
        FrmFixedOpening.ShowDialog()
        MstOpening.Hide()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnOpening.Click
        Dim x_ As Integer = btnOpening.Location.X
        Dim y_ As Integer = btnOpening.Location.Y
        MstOpening.Left = x_ - MstOpening.Width
        MstOpening.Top = y_
        MstOpening.Show()

        'MstOpening.Left = (Me.ClientSize.Width - MstOpening.Width) \ 2
        'MstOpening.Top = (Me.ClientSize.Height - MstOpening.Height) \ 2
        'MstOpening.Show()
    End Sub

    Private Sub DgvCB_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DgvCB.CellDoubleClick
        ClickType = ""
        Me.Cursor = Cursors.WaitCursor
        Try
            If txtSDate.Value.Date <> Today.Date Then
                MsgBox("ယနေ့စာရင်းများကိုသာ အသေးစိတ်ကြည့်နိုင်သည်။")
                Exit Sub
            End If
            Dim senderGrid = DirectCast(sender, DataGridView)
                If TypeOf senderGrid.Columns(e.ColumnIndex) Is DataGridViewTextBoxColumn AndAlso
            e.RowIndex >= 0 Then
                    If e.ColumnIndex = 0 Then
                        Dim chk As String = DgvCB.CurrentRow.Cells(8).Value.ToString
                        ClickType = chk
                        FrmEditInCashAccount.InOutType = "InAmt"
                        DetailClick(chk)
                        lblAction.Text = DgvCB.CurrentRow.Cells(0).Value.ToString
                        Exit Sub
                    End If
                    If e.ColumnIndex = 4 Then
                        Dim isClosing As String = DgvCB.CurrentRow.Cells(4).Value.ToString
                        Dim chk2 As String = DgvCB.CurrentRow.Cells(9).Value.ToString
                    If isClosing = "ယနေ့စာရင်းပိတ်ငွေ >" Then
                        ClickType = isClosing
                        DetailClick(isClosing)
                    Else
                        ClickType = chk2
                        DetailClick(chk2)
                    End If
                    FrmEditInCashAccount.InOutType = "OutAmt"
                    lblAction.Text = isClosing ' DgvCB.CurrentRow.Cells(4).Value.ToString
                End If
            End If
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            'MsgBox(ex.Message)
        End Try

    End Sub
    Private Async Sub DetailClick(ByVal cName As String)
        'N'ယနေ့စာရင်းပိတ်ငွေ >'
        Dim st_d As String = ""
        Dim st As String = cboStore.Text
        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("LoginStore") = st
        jsonObject("cName") = cName
        Dim jsonToSend As String = jsonObject.ToString()
        Dim dt As DataTable
        Dim api As ApiResult = Await PostJsonToApi_DT("Cash/getCashBook_DetailClick_2", jsonToSend)
        If api.Success Then
            dt = api.Table
        Else
            MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
            Exit Sub
        End If
        'New End
        Try
            Me.Cursor = Cursors.WaitCursor
            With DgvDetails
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 8
                    .Columns(0).DataPropertyName = "VNo"
                    .Columns(1).DataPropertyName = "Amt"

                    .Columns(4).DataPropertyName = "AID"
                    .Columns(5).DataPropertyName = "isBank"
                    .Columns(6).DataPropertyName = "isEdit"
                    .Columns(7).DataPropertyName = "isDelete"
                    'AID,isBank,isEdit,isDelete
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders

                    .Columns(2).Visible = True
                    .Columns(3).Visible = True

                    .Columns(6).Visible = False
                    .Columns(7).Visible = False
                    If cName = "ယနေ့စာရင်းပိတ်ငွေ >" Then
                        .Columns(2).Visible = False
                        .Columns(3).Visible = False
                    End If
                End If
            End With
        Catch Ex As Exception
            MsgBox("အသေးစိတ်ကြည့်ရန်ခွင့်ပြုမထားပါ။") 'Ex.Message)
        End Try
        Me.Cursor = Cursors.Arrow
    End Sub
    'Private Sub DgvDetails_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DgvDetails.CellFormatting

    '    If e.RowIndex < 0 Then Exit Sub

    '    If DgvDetails.Columns(e.ColumnIndex).Name = "Column1" Then
    '        Dim isEdit As Integer = 0

    '        Dim rawVal = DgvDetails.Rows(e.RowIndex).Cells("colIsEdit").Value
    '        If rawVal IsNot Nothing Then
    '            Integer.TryParse(rawVal.ToString(), isEdit)
    '        End If

    '        If isEdit = 1 Then
    '            e.Value = My.Resources.Resources.edit_in_dgv
    '        Else
    '            e.Value = My.Resources.Resources.empty_in_dgv
    '        End If

    '        e.FormattingApplied = True
    '    End If

    'End Sub

    'Private Sub DgvDetails_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DgvDetails.CellFormatting
    '    If e.RowIndex < 0 Then Exit Sub
    '    If DgvDetails.Columns(e.ColumnIndex).Name = "Column1" Then
    '        e.Value = My.Resources.Resources.book_in_dgv
    '        e.FormattingApplied = True
    '        e.Value = My.Resources.Resources.empty_in_dgv
    '    ElseIf DgvDetails.Columns(e.ColumnIndex).Name = "Column2" Then
    '        e.Value = My.Resources.Resources.del_in_dgv
    '        e.FormattingApplied = True
    '    End If
    'End Sub
    Private Sub DgvDetails_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DgvDetails.CellFormatting
        If e.RowIndex < 0 Then Exit Sub
        ' ===== EDIT COLUMN =====
        'If DgvDetails.Columns(e.ColumnIndex).Name = "Column1" Then
        '    Dim isEdit As Integer = 0

        '    Dim rawVal = DgvDetails.Rows(e.RowIndex).Cells(0).Value
        '    If rawVal IsNot Nothing Then
        '        Integer.TryParse(rawVal.ToString(), isEdit)
        '    End If

        '    If isEdit = 1 Then
        '        e.Value = My.Resources.Resources.edit_in_dgv
        '    Else
        '        e.Value = My.Resources.Resources.empty_in_dgv
        '    End If

        '    e.FormattingApplied = True
        'End If
        If DgvDetails.Columns(e.ColumnIndex).Name = "Column1" Then
            Dim isEdit As Integer = 0
            If e.Value IsNot Nothing Then
                Integer.TryParse(e.Value.ToString(), isEdit)
            End If
            'If isEdit = 1 Then
            e.Value = My.Resources.Resources.book_in_dgv
            'Else
            '    e.Value = My.Resources.Resources.empty_in_dgv
            'End If
            e.FormattingApplied = True
            Exit Sub
        End If
        ' ===== DELETE COLUMN =====
        If DgvDetails.Columns(e.ColumnIndex).Name = "Column2" Then
            Dim isDel As Integer = 0
            If e.Value IsNot Nothing Then
                Integer.TryParse(e.Value.ToString(), isDel)
            End If
            'If isDel = 1 Then
            e.Value = My.Resources.Resources.del_in_dgv
            'Else
            '    e.Value = My.Resources.Resources.empty_in_dgv
            'End If
            e.FormattingApplied = True
            Exit Sub
        End If

    End Sub
    Private Sub DgvDetails_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvDetails.CellClick
        If e.RowIndex < 0 Then Exit Sub
        If DgvDetails.Columns(e.ColumnIndex).Name = "Column1" Then
            If ClickType = "CInByVou" Or ClickType = "CInCODYa" Or ClickType = "SOutByVou" Then
                If ClickType = "CInByVou" Or ClickType = "CInCODYa" Then
                    EditVouQty()
                ElseIf ClickType = "SOutByVou" Then
                    EditVouQty_Supplier()
                End If
            Else
                EditQty()
            End If
        ElseIf DgvDetails.Columns(e.ColumnIndex).Name = "Column2" Then
            DelQty()
        End If
        'DataSetFrom_(cboStore.Text)
        'DgvDetails.DataSource = Nothing
    End Sub
    Private Sub EditQty()
        Try
            If DgvDetails.CurrentRow.Cells(6).Value.ToString = "1" Then
                With FrmEditInCashAccount
                    .aid = ChangeNumber(DgvDetails.CurrentRow.Cells(4).Value.ToString)
                    .txtAmt.Text = Tp(ChangeNumber(DgvDetails.CurrentRow.Cells(1).Value.ToString))
                    If DgvDetails.CurrentRow.Cells(5).Value.ToString = "1" Then
                        .isbank = True
                    Else
                        .isbank = False
                    End If
                    .ShowDialog()
                    DataSetFrom_(cboStore.Text)
                    DgvDetails.DataSource = Nothing
                End With
            Else
                MsgBox("ပြင်ဆင်ခွင့်မရှိပါ။")
            End If
        Catch ex As Exception

        End Try

    End Sub
    Private Async Sub EditVouQty()
        Try
            If DgvDetails.CurrentRow.Cells(6).Value.ToString = "1" Then
                'New
                Dim aid_ As Integer = ChangeNumber(DgvDetails.CurrentRow.Cells(4).Value.ToString)
                Dim jsonObject As New JObject()
                jsonObject("RegKey") = RegKey
                jsonObject("LoginStore") = LoginStore
                jsonObject("blc_AID") = aid_.ToString
                Dim jsonToSend As String = jsonObject.ToString()
                Dim dt As DataTable
                Dim api As ApiResult = Await PostJsonToApi_DT("Cash/PaidByVouchercusp_Clean_ByVou", jsonToSend)
                If api.Success Then
                    dt = api.Table
                Else
                    Me.Cursor = Cursors.Arrow
                    MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                    Exit Sub
                End If
                'End
                With FrmEditPaidedByVou
                    .InOutType = "InAmt"
                    Dim amt As Double = ChangeNumber(DgvDetails.CurrentRow.Cells(1).Value.ToString)
                    .txtAmt.Text = Tp(amt)
                    .txtOrgAmt.Text = amt
                    .txtVouTotal.Text = dt.Rows(0).Item("Total")
                    .txtPaidedVou.Text = dt.Rows(0).Item("paidAmt")
                    .aid = aid_
                    If DgvDetails.CurrentRow.Cells(5).Value.ToString = "1" Then
                        .isbank = True
                    Else
                        .isbank = False
                    End If
                    .ShowDialog()
                    If .isOK Then
                        DetailClick(ClickType)
                        DataSetFrom_(cboStore.Text)
                        DgvDetails.DataSource = Nothing
                    End If
                End With

            Else
                MsgBox("ပြင်ဆင်ခွင့်မရှိပါ။")
            End If
        Catch ex As Exception

        End Try

    End Sub
    Private Async Sub EditVouQty_Supplier()
        Try
            If DgvDetails.CurrentRow.Cells(6).Value.ToString = "1" Then
                'New
                Dim aid_ As Integer = ChangeNumber(DgvDetails.CurrentRow.Cells(4).Value.ToString)
                Dim jsonObject As New JObject()
                jsonObject("RegKey") = RegKey
                jsonObject("LoginStore") = LoginStore
                jsonObject("blc_AID") = aid_.ToString
                Dim jsonToSend As String = jsonObject.ToString()
                Dim dt As DataTable
                Dim api As ApiResult = Await PostJsonToApi_DT("Cash/PaidByVouchersupplier_Clean_ByVou", jsonToSend)
                If api.Success Then
                    dt = api.Table
                Else
                    Me.Cursor = Cursors.Arrow
                    MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                    Exit Sub
                End If
                'End
                With FrmEditPaidedByVou
                    .InOutType = "OutAmt"
                    Dim amt As Double = ChangeNumber(DgvDetails.CurrentRow.Cells(1).Value.ToString)
                    .txtAmt.Text = Tp(amt)
                    .txtOrgAmt.Text = amt
                    .txtVouTotal.Text = dt.Rows(0).Item("Total")
                    .txtPaidedVou.Text = dt.Rows(0).Item("paidAmt")
                    .aid = aid_
                    If DgvDetails.CurrentRow.Cells(4).Value.ToString = "1" Then
                        .isbank = True
                    Else
                        .isbank = False
                    End If
                    .ShowDialog()
                    If .isOK Then
                        DetailClick(ClickType)
                        DataSetFrom_(cboStore.Text)
                        DgvDetails.DataSource = Nothing
                    End If
                End With

            Else
                MsgBox("ပြင်ဆင်ခွင့်မရှိပါ။")
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub DelQty()
        Try
            If DgvDetails.CurrentRow.Cells(7).Value.ToString = "1" Then
                Dele()
            Else
                MsgBox("ဖျက်ခွင့်မရှိပါ။")
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub Dele()
        Try
            Dim aid As String = DgvDetails.CurrentRow.Cells(4).Value.ToString
            If aid <> "" Then
                Dim d2 As Integer = MessageBox.Show("ဖျက်မည် " & DgvDetails.CurrentRow.Cells(0).Value.ToString & " ?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                If d2 <> 6 Then
                    Exit Sub
                End If
                Dim isBank As Int16 = ChangeNumber(DgvDetails.CurrentRow.Cells(5).Value.ToString)
                Dim bank As Double = 0
                Dim cash As Double = 0
                If isBank = 1 Then
                    bank = ChangeNumber(DgvDetails.CurrentRow.Cells(1).Value.ToString)
                Else
                    cash = ChangeNumber(DgvDetails.CurrentRow.Cells(1).Value.ToString)
                End If
                Dim jsonObjectnew As New JObject()
                jsonObjectnew("aid") = aid
                jsonObjectnew("cash") = cash.ToString
                jsonObjectnew("bank") = bank.ToString
                jsonObjectnew("MeText") = Me.Text
                jsonObjectnew("RegAcNo") = RegAcNo
                jsonObjectnew("RegKey") = RegKey
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/Dele_CustomerIn", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        DgvDetails.Rows.Remove(DgvDetails.CurrentRow)
                        DataSetFrom_(cboStore.Text)
                        DgvDetails.DataSource = Nothing
                    End If
                    MsgBox(responseDictnew("message").ToString)
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    'ဒီကနေပြန်စရန်
    'ဘောင်ချာလိုက်ပြင်ရန်
    Private Async Sub DataSetFrom_(ByVal st As String)
        If st = "" Then
            lblStore.Text = "ဆိုင်/ဆိုင်ခွဲ၊ အားလုံး"
        Else
            lblStore.Text = "ဆိုင်/ဆိုင်ခွဲ၊ " & st
        End If

        Me.Cursor = Cursors.WaitCursor

        Try
            'SetupCashBookGrid()
            AddCashBookColumns()
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("Store") = cboStore.Text
            jsonObject("IDate") = txtSDate.Value.ToString("yyyy-MM-dd")

            Dim api As ApiResult = Await PostJsonToApi_DT("Cash/getCashBook_SP_dt_2", jsonObject.ToString())

            If Not api.Success Then
                MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            BuildCashBookGrid(api.Table)

            Rpt_Print_Label = "Cash Book (Today)"
            Rpt_Print_Dgv = DgvCB

        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            Me.Cursor = Cursors.Arrow
        End Try
        DgvCB.Cursor = Cursors.Arrow
    End Sub
    Private Sub BuildCashBookGrid(ByVal dt As DataTable)
        DgvCB.Rows.Clear()
        If dt Is Nothing OrElse dt.Rows.Count = 0 Then Exit Sub
        Dim leftItems As List(Of CashBookItem) = GetCashBookItems(dt, 0)
        Dim rightItems As List(Of CashBookItem) = GetCashBookItems(dt, 1)

        Dim leftOpening As CashBookItem = leftItems.FirstOrDefault(Function(x) x.IsOpening)
        Dim rightClosing As CashBookItem = rightItems.FirstOrDefault(Function(x) x.IsClosing)

        Dim leftNoCalculate As CashBookItem = leftItems.FirstOrDefault(Function(x) x.IsNoCalculate)
        Dim rightNoCalculate As CashBookItem = rightItems.FirstOrDefault(Function(x) x.IsNoCalculate)

        Dim NoC_inAmt As Double = 0 ' leftNoCalculate.Cash
        Dim NoC_inAmt_b As Double = 0 'leftNoCalculate.Bank

        Dim NoC_outAmt As Double = 0 'rightNoCalculate.Cash
        Dim NoC_outAmt_b As Double = 0 'rightNoCalculate.Bank

        Try
            NoC_inAmt = leftNoCalculate.Cash
            NoC_inAmt_b = leftNoCalculate.Bank
        Catch ex As Exception

        End Try
        Try
            NoC_outAmt = rightNoCalculate.Cash
            NoC_outAmt_b = rightNoCalculate.Bank
        Catch ex As Exception

        End Try
        'Try
        '    NoC_inAmt
        'Catch ex As Exception

        'End Try
        Dim leftNormal As List(Of CashBookItem) =
        leftItems.Where(Function(x) Not x.IsOpening).ToList()
        '            If typ = "NoCalculate" Then Continue For
        Dim rightNormal As List(Of CashBookItem) =
        rightItems.Where(Function(x) Not x.IsClosing).ToList()

        Dim inAmt As Double = leftItems.Sum(Function(x) x.Cash) - NoC_inAmt
        Dim inAmt_b As Double = leftItems.Sum(Function(x) x.Bank) - NoC_inAmt_b

        Dim outAmt As Double = rightItems.Sum(Function(x) x.Cash) - NoC_outAmt
        Dim outAmt_b As Double = rightItems.Sum(Function(x) x.Bank) - NoC_outAmt_b

        ' (1) Opening row => left only
        If leftOpening IsNot Nothing Then
            Dim r As Integer = DgvCB.Rows.Add()
            ResetCashBookRow(DgvCB.Rows(r))
            FillCashBookLeft(DgvCB.Rows(r), leftOpening)
        End If

        ' (2) Normal rows => pair left / right
        Dim maxRows As Integer = Math.Max(leftNormal.Count, rightNormal.Count)

        For i As Integer = 0 To maxRows - 1

            Dim r As Integer = DgvCB.Rows.Add()
            ResetCashBookRow(DgvCB.Rows(r))

            If i < leftNormal.Count Then
                If leftNormal(i).IsNoCalculate = False Then FillCashBookLeft(DgvCB.Rows(r), leftNormal(i))
            End If

            If i < rightNormal.Count Then
                If rightNormal(i).IsNoCalculate = False Then FillCashBookRight(DgvCB.Rows(r), rightNormal(i))
            End If
        Next

        ' (3) Closing row => right only
        If rightClosing IsNot Nothing Then
            Dim r As Integer = DgvCB.Rows.Add()
            ResetCashBookRow(DgvCB.Rows(r))
            FillCashBookRight(DgvCB.Rows(r), rightClosing)
        End If

        ' (4) Total row
        Dim totalRow As Integer = DgvCB.Rows.Add()
        ResetCashBookRow(DgvCB.Rows(totalRow))

        If (NoC_inAmt > 0 Or NoC_inAmt_b > 0 Or NoC_outAmt > 0 Or NoC_outAmt_b > 0) Then
            With DgvCB.Rows(totalRow)
                .Cells("LDesc").Value = "Today Cash/Bank Total"
                .Cells("LCash").Value = NoC_inAmt
                .Cells("LBank").Value = NoC_inAmt_b
                .Cells("LTotal").Value = 0 ' inAmt + inAmt_b

                .Cells("RDesc").Value = "Today Cash/Bank Total"
                .Cells("RCash").Value = NoC_outAmt
                .Cells("RBank").Value = NoC_outAmt_b
                .Cells("RTotal").Value = 0 ' outAmt + outAmt_b

                .DefaultCellStyle.BackColor = Color.FromArgb(247, 247, 247)
                .DefaultCellStyle.Font = Ft13b
            End With
        End If
        DgvCB.Rows.Add()
        With DgvCB.Rows(totalRow + 1)
            .Cells("LDesc").Value = "စုစုပေါင်း"
            .Cells("LCash").Value = inAmt
            .Cells("LBank").Value = inAmt_b
            .Cells("LTotal").Value = inAmt + inAmt_b

            .Cells("RDesc").Value = "စုစုပေါင်း"
            .Cells("RCash").Value = outAmt
            .Cells("RBank").Value = outAmt_b
            .Cells("RTotal").Value = outAmt + outAmt_b

            .DefaultCellStyle.BackColor = Color.FromArgb(247, 247, 247)
            .DefaultCellStyle.Font = Ft13b
        End With
    End Sub

    Private Sub AddCashBookColumns()
        DgvCB.Columns("LDesc").SortMode = DataGridViewColumnSortMode.NotSortable
        DgvCB.Columns("LCash").SortMode = DataGridViewColumnSortMode.NotSortable
        DgvCB.Columns("LBank").SortMode = DataGridViewColumnSortMode.NotSortable
        DgvCB.Columns("LTotal").SortMode = DataGridViewColumnSortMode.NotSortable
        DgvCB.Columns("RDesc").SortMode = DataGridViewColumnSortMode.NotSortable
        DgvCB.Columns("RCash").SortMode = DataGridViewColumnSortMode.NotSortable
        DgvCB.Columns("RBank").SortMode = DataGridViewColumnSortMode.NotSortable
        DgvCB.Columns("RTotal").SortMode = DataGridViewColumnSortMode.NotSortable

        DgvCB.Columns("LCash").DefaultCellStyle.Format = "#,##0.##"
        DgvCB.Columns("LBank").DefaultCellStyle.Format = "#,##0.##"
        DgvCB.Columns("LTotal").DefaultCellStyle.Format = "#,##0.##"

        DgvCB.Columns("RCash").DefaultCellStyle.Format = "#,##0.##"
        DgvCB.Columns("RBank").DefaultCellStyle.Format = "#,##0.##"
        DgvCB.Columns("RTotal").DefaultCellStyle.Format = "#,##0.##"

        DgvCB.Columns("LCash").ValueType = GetType(Double)
        DgvCB.Columns("LBank").ValueType = GetType(Double)
        DgvCB.Columns("LTotal").ValueType = GetType(Double)

        DgvCB.Columns("RCash").ValueType = GetType(Double)
        DgvCB.Columns("RBank").ValueType = GetType(Double)
        DgvCB.Columns("RTotal").ValueType = GetType(Double)
    End Sub
    Private Function GetCashBookItems(ByVal dt As DataTable, ByVal iosValue As Integer) As List(Of CashBookItem)

        Dim lst As New List(Of CashBookItem)

        If dt Is Nothing OrElse dt.Rows.Count = 0 Then Return lst

        Dim rows() As DataRow = dt.Select("IOs = " & iosValue.ToString())

        For Each dr As DataRow In rows
            Dim desc As String = dr("Description").ToString().Trim()
            Dim amt As Double = Val(dr("Amt"))
            Dim amt_b As Double = Val(dr("Amt_b"))
            Dim typ As String = dr("Type").ToString()

            Dim isOpening As Boolean = (desc = "ယနေ့စာရင်းဖွင့်ငွေ" OrElse typ = "CAOpening")
            Dim isClosing As Boolean = (desc = "ယနေ့စာရင်းပိတ်ငွေ" OrElse typ = "CAClosing")

            Dim isNoCalculate As Boolean = (typ = "NoCalculate")
            If isNoCalculate = False Then
                If amt = 0 AndAlso amt_b = 0 AndAlso Not isOpening AndAlso Not isClosing Then
                    Continue For
                End If
            End If
            Dim x As New CashBookItem With {
            .Description = desc,
            .Cash = amt,
            .Bank = amt_b,
            .Total = amt + amt_b,
            .Type = typ,
            .IsOpening = isOpening,
            .IsClosing = isClosing,
            .IsNoCalculate = isNoCalculate
        }

            lst.Add(x)
        Next

        Return lst
    End Function
    Private Sub ResetCashBookRow(ByVal row As DataGridViewRow)
        For i As Integer = 0 To DgvCB.Columns.Count - 1
            row.Cells(i).Value = ""
            row.Cells(i).Style.ForeColor = Color.Black
            row.Cells(i).Style.BackColor = Color.White
            row.Cells(i).Style.Font = Ft13
        Next
    End Sub
    Private Sub FillCashBookLeft(ByVal row As DataGridViewRow, ByVal item As CashBookItem)

        row.Cells("LDesc").Value = item.Description
        row.Cells("LCash").Value = item.Cash
        row.Cells("LBank").Value = item.Bank
        row.Cells("LTotal").Value = item.Total
        row.Cells("LType").Value = item.Type

        If item.IsOpening Then
            row.Cells("LDesc").Style.ForeColor = Sl_Clr
            row.Cells("LCash").Style.ForeColor = Sl_Clr
            row.Cells("LBank").Style.ForeColor = Sl_Clr
            row.Cells("LTotal").Style.ForeColor = Sl_Clr
        End If

        If item.Cash < 0 Then row.Cells("LCash").Style.ForeColor = Sl_Clr
        If item.Bank < 0 Then row.Cells("LBank").Style.ForeColor = Sl_Clr
        If item.Total < 0 Then row.Cells("LTotal").Style.ForeColor = Sl_Clr
    End Sub

    Private Sub FillCashBookRight(ByVal row As DataGridViewRow, ByVal item As CashBookItem)
        row.Cells("RDesc").Value = item.Description
        row.Cells("RCash").Value = item.Cash
        row.Cells("RBank").Value = item.Bank
        row.Cells("RTotal").Value = item.Total
        row.Cells("RType").Value = item.Type

        If item.IsClosing Then
            row.Cells("RDesc").Style.ForeColor = Sl_Clr
            row.Cells("RCash").Style.ForeColor = Sl_Clr
            row.Cells("RBank").Style.ForeColor = Sl_Clr
            row.Cells("RTotal").Style.ForeColor = Sl_Clr
        End If

        If item.Cash < 0 Then row.Cells("RCash").Style.ForeColor = Sl_Clr
        If item.Bank < 0 Then row.Cells("RBank").Style.ForeColor = Sl_Clr
        If item.Total < 0 Then row.Cells("RTotal").Style.ForeColor = Sl_Clr
    End Sub
    Private Class CashBookItem
        Public Property Description As String = ""
        Public Property Cash As Double = 0
        Public Property Bank As Double = 0
        Public Property Total As Double = 0
        Public Property Type As String = ""
        Public Property IsOpening As Boolean = False
        Public Property IsClosing As Boolean = False
        Public Property IsNoCalculate As Boolean = False
    End Class
    Private Sub ToolStripMenuItem32_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem32.Click
        FrmPayYanShiExpense.Text = "ရရန်ရှိဝင်ငွေ (မှတ်တမ်း)"
        FrmPayYanShiExpense.ShowDialog()
    End Sub

    Private Sub ToolStripMenuItem38_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem38.Click
        FrmPayYanShiExpense.Text = "ပေးရန်ရှိအသုံးစားရိတ် (မှတ်တမ်း)" ' "ပေးရန်ရှိအသုံးစားရိတ်"
        FrmPayYanShiExpense.ShowDialog()
    End Sub

    Private Sub ToolStripMenuItem39_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem39.Click
        FrmStopDepItem.ShowDialog()
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        FrmCashIn.ShowDialog()
    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        FrmCashOut.ShowDialog()
    End Sub

    Private Sub MstMinus_ItemClicked(sender As Object, e As ToolStripItemClickedEventArgs) Handles MstMinus.ItemClicked

    End Sub
End Class

