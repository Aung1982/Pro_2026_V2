Imports System.Security.Cryptography
Imports System.Threading
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar
Imports Newtonsoft.Json.Linq
Public Class UCCashBook
    Public Shared U As UCCashBook
    'Public isLoadType As Integer
    Public Shared dt_left As DataTable = New DataTable()
    Public Shared dt_right As DataTable = New DataTable()
    Public Sub New()
        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
            'Throw New Exception("UCRegisterItem must be created on STA thread")
            Exit Sub
        End If
        InitializeComponent()
        U = Me
    End Sub
    Public Sub UCCashBook_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(DgvCB)
        'DesignDGV(DgvRow)

        cboStore.DataSource = Store_Table
        cboStore.DisplayMember = "Store"

        cboStore.Text = LoginStore

    End Sub
    Public Sub LoadIni()
        lblDate.Text = txtSDate.Value.ToString("yyyy-MM-ddd")
        MstPlus.Hide()
        MstMinus.Hide()
        MstLedger.Hide()
        MstOpening.Hide()
        If P_Acc_CB = 0 Then
            MsgBox("Not Allowed!")
            Button15.Enabled = False
            Button3.Enabled = False
            Button4.Enabled = False
        Else
            Button15.Enabled = True
            Button3.Enabled = True
            Button4.Enabled = True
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
        DataSetFrom_(LoginStore)

        If x_VrInPoint = True Then
            DgvCB.Columns(1).DefaultCellStyle.Format = "N2"
            DgvCB.Columns(2).DefaultCellStyle.Format = "N2"
            DgvCB.Columns(3).DefaultCellStyle.Format = "N2"
            DgvCB.Columns(5).DefaultCellStyle.Format = "N2"
            DgvCB.Columns(6).DefaultCellStyle.Format = "N2"
            DgvCB.Columns(7).DefaultCellStyle.Format = "N2"

            'DgvRow.Columns(1).DefaultCellStyle.Format = "N2"
            'DgvRow.Columns(2).DefaultCellStyle.Format = "N2"
        Else
            DgvCB.Columns(1).DefaultCellStyle.Format = "N0"
            DgvCB.Columns(2).DefaultCellStyle.Format = "N0"
            DgvCB.Columns(3).DefaultCellStyle.Format = "N0"
            DgvCB.Columns(5).DefaultCellStyle.Format = "N0"
            DgvCB.Columns(6).DefaultCellStyle.Format = "N0"
            DgvCB.Columns(7).DefaultCellStyle.Format = "N0"

            'DgvRow.Columns(1).DefaultCellStyle.Format = "N0"
            'DgvRow.Columns(2).DefaultCellStyle.Format = "N0"
        End If

        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("LoginCashAccount") = LoginCashAccount
        jsonObject("LoginStore") = LoginStore
        Dim jsonToSend As String = jsonObject.ToString()
        Dim api As ApiResult = PostJsonToApi_DT("Shop/sp_getCashAccountCashBankAmount_2", jsonToSend)
        If api.Success Then
            CashAccount_Table = api.Table
        Else
            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
        End If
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

    '    Private Sub LoadAll()
    '        Dim in_c, in_b, in_t As Double
    '        Dim out_c, out_b, out_t As Double
    '        in_c = 0
    '        in_b = 0
    '        in_t = 0

    '        out_c = 0
    '        out_b = 0
    '        out_t = 0
    '        Dim rc As Integer = dt_right.Rows().Count - 1
    '        Dim lc As Integer = dt_left.Rows.Count - 1
    '        Dim nf As Font = Ft11
    '        DgvCB.Rows.Clear()
    '        If rc > 0 Then
    '            For i As Integer = 0 To rc
    '                Dim outT As Double = ChangeNumber(dt_right.Rows(i).Item("Total").ToString)
    '                If lc >= i Then
    '                    If dt_left.Rows(i).Item("Title") = "ယနေ့စာရင်းဖွင့်ငွေ" Then
    '                        nf = Ft11b
    '                    Else
    '                        nf = Ft11
    '                    End If
    '                    Dim inT As Double = ChangeNumber(dt_left.Rows(i).Item("Total").ToString)
    '                    If dt_left.Rows(i).Item("Key") = "TrIn" Then
    '                        Dim a = 0
    '                    End If
    '                    If inT <> 0 Or outT <> 0 Then
    '                        AssignToRow(dt_left.Rows(i).Item("Title"), dt_left.Rows(i).Item("Cash"), dt_left.Rows(i).Item("Bank"), dt_left.Rows(i).Item("Total"),
    '                                dt_right.Rows(i).Item("Title"), dt_right.Rows(i).Item("Cash"), dt_right.Rows(i).Item("Bank"), dt_right.Rows(i).Item("Total"), nf, Ft11,
    '                                dt_left.Rows(i).Item("Key"), dt_right.Rows(i).Item("Key"))
    '                    ElseIf inT <> 0 Then
    '                        AssignToRow(dt_left.Rows(i).Item("Title"), dt_left.Rows(i).Item("Cash"), dt_left.Rows(i).Item("Bank"), dt_left.Rows(i).Item("Total"),
    '                               "", "", "", "", nf, Ft11,
    '                               dt_left.Rows(i).Item("Key"), "")
    '                    ElseIf outT <> 0 Then
    '                        AssignToRow("", "", "", "",
    '         dt_right.Rows(i).Item("Title"), dt_right.Rows(i).Item("Cash"), dt_right.Rows(i).Item("Bank"), dt_right.Rows(i).Item("Total"), nf, Ft11,
    '       "", dt_right.Rows(i).Item("Key"))
    '                    End If
    '                    in_c += ChangeNumber(dt_left.Rows(i).Item("Cash").ToString)
    '                    in_b += ChangeNumber(dt_left.Rows(i).Item("Bank").ToString)
    '                    in_t += inT ' ChangeNumber(dt_left.Rows(i).Item("Total").ToString)
    '                Else
    '                    If dt_right.Rows(i).Item("Title") = "ယနေ့စာရင်းပိတ်ငွေ" Then
    '                        nf = Ft11
    '                    Else
    '                        nf = Ft11
    '                    End If
    '                    If outT <> 0 Then
    '                        AssignToRow("", "", "", "",
    '                              dt_right.Rows(i).Item("Title"), dt_right.Rows(i).Item("Cash"), dt_right.Rows(i).Item("Bank"), dt_right.Rows(i).Item("Total"), Ft11, nf,
    '"", dt_right.Rows(i).Item("Key"))
    '                    End If

    '                End If
    '                out_c += ChangeNumber(dt_right.Rows(i).Item("Cash").ToString)
    '                out_b += ChangeNumber(dt_right.Rows(i).Item("Bank").ToString)
    '                out_t += outT ' ChangeNumber(dt_right.Rows(i).Item("Total").ToString)
    '            Next
    '            AssignToRow("စုစုပေါင်း", Tp(in_c), Tp(in_b), Tp(in_t),
    '                              "စုစုပေါင်း", Tp(out_c), Tp(out_b), Tp(out_t), Ft11, Ft11, "", "")

    '        End If
    '    End Sub
    'Public Sub AssignToRow(ByVal t1 As String, ByVal cash1 As String, ByVal bank1 As String, ByVal total1 As String,
    '                       ByVal t2 As String, ByVal cash2 As String, ByVal bank2 As String, ByVal total2 As String,
    '                       ByVal f1 As Font, ByVal f2 As Font, ByVal k1 As String, ByVal k2 As String)
    '    DgvCB.Rows.Add()
    '    Dim rw As Integer = DgvCB.Rows.Count - 1
    '    If ChangeNumber(total1) <> 0 Then
    '        DgvCB.Rows(rw).Cells(0).Value = t1
    '        DgvCB.Rows(rw).Cells(1).Value = cash1
    '        DgvCB.Rows(rw).Cells(2).Value = bank1
    '        DgvCB.Rows(rw).Cells(3).Value = total1
    '    Else
    '        DgvCB.Rows(rw).Cells(0).Value = ""
    '        DgvCB.Rows(rw).Cells(1).Value = ""
    '        DgvCB.Rows(rw).Cells(2).Value = ""
    '        DgvCB.Rows(rw).Cells(3).Value = ""
    '    End If
    '    If ChangeNumber(total2) <> 0 Then
    '        DgvCB.Rows(rw).Cells(4).Value = t2
    '        DgvCB.Rows(rw).Cells(5).Value = cash2
    '        DgvCB.Rows(rw).Cells(6).Value = bank2
    '        DgvCB.Rows(rw).Cells(7).Value = total2
    '    Else
    '        DgvCB.Rows(rw).Cells(4).Value = ""
    '        DgvCB.Rows(rw).Cells(5).Value = ""
    '        DgvCB.Rows(rw).Cells(6).Value = ""
    '        DgvCB.Rows(rw).Cells(7).Value = ""
    '    End If

    '    DgvCB.Rows(rw).Cells(0).Style.Font = f1
    '    DgvCB.Rows(rw).Cells(4).Style.Font = f2
    '    DgvCB.Rows(rw).Cells(8).Value = k1
    '    DgvCB.Rows(rw).Cells(9).Value = k2
    '    If t2 = "ယနေ့စာရင်းပိတ်ငွေ" Then
    '        DgvCB.Rows(rw).Cells(4).Style.ForeColor = Color.Red
    '    Else
    '        DgvCB.Rows(rw).Cells(4).Style.ForeColor = Color.Black
    '    End If
    '    If t2 = "စုစုပေါင်း" Then
    '        DgvCB.Rows(rw).DefaultCellStyle.BackColor = Color.FromArgb(247, 247, 247)
    '    End If
    '    'DgvRow.Rows(rw).DefaultCellStyle.BackColor = dgv_BClr
    'End Sub
    ''ဒီက စရန်
    Private Sub DataSetFrom_(ByVal st As String)
        If st = "" Then
            lblStore.Text = "ဆိုင်/ဆိုင်ခွဲ၊ အားလုံး"
        Else
            lblStore.Text = "ဆိုင်/ဆိုင်ခွဲ၊ " & st
        End If
        Me.Cursor = Cursors.WaitCursor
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
        Dim api As ApiResult = PostJsonToApi_DT("Cash/getCashBook_SP_dt_2", jsonToSend)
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
        Me.Cursor = Cursors.Arrow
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
                If Dr(i).Item("Amt") > 0 Or Dr(i).Item("Amt_b") Then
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
                    InAmt += Dr(i).Item("Amt")
                    InAmt_b += Dr(i).Item("Amt_b")

                    DgvCB.Rows(rw).Cells(4).Value = ""
                    DgvCB.Rows(rw).Cells(5).Value = ""
                    DgvCB.Rows(rw).Cells(6).Value = ""
                    DgvCB.Rows(rw).Cells(7).Value = ""
                    rw += 1
                End If
            Next
            '#########################
            Dim rw_l As Integer = 1
            Dim Dr_r() As DataRow
            Dr_r = dt.Select("IOs = 1")
            For i As Integer = 0 To Dr_r.Length - 1
                If Dr_r(i).Item("Amt") > 0 Or Dr_r(i).Item("Amt_b") Then
                    If DgvCB.Rows.Count <= rw_l Then
                        DgvCB.Rows.Add()
                        DgvCB.Rows(rw_l).Cells(0).Value = ""
                        DgvCB.Rows(rw_l).Cells(1).Value = ""
                        DgvCB.Rows(rw_l).Cells(2).Value = ""
                        DgvCB.Rows(rw_l).Cells(3).Value = ""
                        'rw += 1
                    End If
                    If Dr_r(i).Item("Description") = "ယနေ့စာရင်းပိတ်ငွေ" Then
                        Dim closing_ As Integer = DgvCB.Rows.Count - 1
                        DgvCB.Rows(closing_).Cells(4).Value = Dr_r(i).Item("Description")
                        DgvCB.Rows(closing_).Cells(5).Value = Tp(Dr_r(i).Item("Amt")).ToString
                        DgvCB.Rows(closing_).Cells(6).Value = Tp(Dr_r(i).Item("Amt_b")).ToString
                        DgvCB.Rows(closing_).Cells(7).Value = Tp(Dr_r(i).Item("Amt") + Dr(i).Item("Amt_b")).ToString

                        DgvCB.Rows(closing_).Cells(4).Style.ForeColor = Sl_Clr
                        DgvCB.Rows(closing_).Cells(5).Style.ForeColor = Sl_Clr
                        DgvCB.Rows(closing_).Cells(6).Style.ForeColor = Sl_Clr
                    Else
                        DgvCB.Rows(rw_l).Cells(4).Value = Dr_r(i).Item("Description")
                        DgvCB.Rows(rw_l).Cells(5).Value = Tp(Dr_r(i).Item("Amt")).ToString
                        DgvCB.Rows(rw_l).Cells(6).Value = Tp(Dr_r(i).Item("Amt_b")).ToString
                        DgvCB.Rows(rw_l).Cells(7).Value = Tp(Dr_r(i).Item("Amt") + Dr(i).Item("Amt_b")).ToString
                    End If
                    OutAmt += Dr_r(i).Item("Amt")
                    OutAmt_b += Dr_r(i).Item("Amt_b")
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
    Private Sub Prv_rcd_Search()
        DgvCB.Rows.Clear()
        dt_right.Rows.Clear()
        dt_left.Rows.Clear()
        'DgvRow.DataSource = Nothing
        Me.Cursor = Cursors.WaitCursor
        '	EXEC sp_InsertDailyCashBook @Store = @Store,@rKey = @RegKey, @LgDate = @LoginDate,@isNow=0;
        Dim stMonth As String = txtSDate.Value.ToString("yyyy-MM-dd")
        Dim st As String = "Nothing"
        If cboStore.Text <> "" Then st = cboStore.Text
        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("Store") = st
        jsonObject("stMonth") = stMonth
        Dim jsonToSend As String = jsonObject.ToString()
        Dim dt_d As DataTable
        Dim api As ApiResult = PostJsonToApi_DT("Cash/Prv_rcd_Search_2", jsonToSend)
        If api.Success Then
            dt_d = api.Table
        Else
            MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
            Exit Sub
        End If
        'New End
        DGV_Insert(dt_d)
        Rpt_Print_Label = "Cash Book (" & stMonth & ")"
        Rpt_Print_Dgv = DgvCB
        Me.Cursor = Cursors.Arrow
    End Sub
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        'FrmIn.ShowDialog()

        MstPlus.Left = (Me.ClientSize.Width - MstPlus.Width) \ 2
        MstPlus.Top = (Me.ClientSize.Height - MstPlus.Height) \ 2
        MstPlus.Show()
        'DataSetFrom_(LoginStore)
    End Sub
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        'FrmOut.ShowDialog()
        'DataSetFrom_(LoginStore)
        MstMinus.Left = (Me.ClientSize.Width - MstMinus.Width) \ 2
        MstMinus.Top = (Me.ClientSize.Height - MstMinus.Height) \ 2
        MstMinus.Show()
        'DataSetFrom_(LoginStore)
    End Sub

    Private Sub Button15_Click(sender As Object, e As EventArgs) Handles Button15.Click
        'isLoadType = 0
        If txtSDate.Value.Date = Today.Date Then
            DataSetFrom_(cboStore.Text)
        Else
        Prv_rcd_Search()
        End If
        lblDate.Text = txtSDate.Value.ToString("yyyy-MM-dd")
    End Sub
    'Private Sub DgvCB_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DgvCB.CellDoubleClick
    '    Me.Cursor = Cursors.WaitCursor
    '    Try
    '        Dim senderGrid = DirectCast(sender, DataGridView)
    '        If TypeOf senderGrid.Columns(e.ColumnIndex) Is DataGridViewTextBoxColumn AndAlso
    '        e.RowIndex >= 0 Then
    '            Dim chk As String = DgvCB.CurrentRow.Cells(8).Value.ToString
    '            If e.ColumnIndex = 0 Then
    '                'Label1.Text = "Details: " & DgvCB.CurrentRow.Cells(0).Value.ToString
    '                DetailClick(chk)
    '                DgvRow.Columns(0).HeaderText = DgvCB.CurrentRow.Cells(0).Value.ToString
    '            End If
    '            Dim chk2 As String = DgvCB.CurrentRow.Cells(9).Value.ToString
    '            If e.ColumnIndex = 4 Then
    '                'Label1.Text = "Details: " & DgvCB.CurrentRow.Cells(4).Value.ToString
    '                DetailClick(chk2)
    '                DgvRow.Columns(0).HeaderText = DgvCB.CurrentRow.Cells(4).Value.ToString
    '            End If
    '        End If
    '    Catch ex As Exception
    '        MsgBox(ex.Message)
    '    End Try
    '    Me.Cursor = Cursors.Arrow
    'End Sub
    'Private Sub DetailClick(ByVal cName As String)
    '    Select Case cName
    '        Case "CAOpening", "SLE", "CInByAmt", "CInSaYan", "CInCODYa", "CInYaYanShiYa", "SInSaYanBack", "SInYaYanShiYa", "OthInKyoYa", "OthInBnk", "OthInGenYa", "PrepaidRecv", "TrIn", "PRA", "PUR", "COutPayYanShiPay",
    '             "COutSaYanBack", "SOutByAmt", "SOutSaYanPay", "SOutSaYan", "SOutPayYanShiPay", "SOutConsg", "OthOutKyoAmt", "SOutBankAmt", "SRA", "Expense§", "VC§", "OutFxAsstConPaid", "PrepaidExp", "OutSyFixed",
    '             "OutFxAsst", "PD§", "TrOut", "CAClosing", "SOutBankAmtAtoe", "OthOutPayForTax", "CapitalIn"
    '            Exit Select
    '        Case Else
    '            MsgBox("ဒီခေါင်းစဉ်ကို အသေးစိတ်ကြည့်မရပါ")
    '            Exit Sub
    '    End Select
    '    'Dim st As String = ""
    '    Dim st_d As String = ""

    '    Dim st As String = "Nothing"
    '    If cboStore.Text <> "" Then st = cboStore.Text
    '    Dim dtime As Date = txtSDate.Value.ToString("yyyy-MM-dd")
    '    Dim title As String = DgvCB.CurrentRow.Cells(4).Value.ToString
    '    Dim jsonObject As New JObject()
    '    jsonObject("RegKey") = RegKey
    '    jsonObject("Store") = st
    '    jsonObject("serDate") = dtime
    '    jsonObject("cName") = cName
    '    jsonObject("title") = title
    '    Dim jsonToSend As String = jsonObject.ToString()
    '    Dim dt As DataTable
    '    Dim api As ApiResult = PostJsonToApi_DT("Cash/DetailClick_2", jsonToSend)
    '    If api.Success Then
    '        dt = api.Table
    '    Else
    '        MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
    '        Exit Sub
    '    End If
    '    'New End
    '    Try
    '        DgvRow.Columns(2).Visible = True
    '        Me.Cursor = Cursors.WaitCursor
    '        With DgvRow
    '            .DataSource = Nothing
    '            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
    '                .AutoGenerateColumns = False
    '                .ColumnCount = 3
    '                .Columns(0).DataPropertyName = "VNo"
    '                .Columns(1).DataPropertyName = "Amt"
    '                .Columns(2).DataPropertyName = "Amt_b"

    '                If cName = "CInByAmt" Then
    '                    Dim rR1 As Double = dt.Compute("SUM(Ad1)", "")
    '                    Dim rR2 As Double = dt.Compute("SUM(Ad2)", "")

    '                    Dim Rw As DataRow = dt.NewRow
    '                    Rw("VNo") = "ပြင်ဆင်ခြင်းမှ ပြန်အမ်းငွေများ (-)"
    '                    Rw("Amt") = rR1
    '                    Rw("Amt_b") = rR2
    '                    dt.Rows.Add(Rw)
    '                End If

    '                If cName = "SOutByAmt" Then 'd.InAmt AS Ad1,d.InAmt_b AS Ad2
    '                    Dim rR1 As Double = dt.Compute("SUM(Ad1)", "")
    '                    Dim rR2 As Double = dt.Compute("SUM(Ad2)", "")

    '                    Dim Rw As DataRow = dt.NewRow
    '                    Rw("VNo") = "ပြင်ဆင်ခြင်းမှ ပြန်ဝင်ငွေများ (-)"
    '                    Rw("Amt") = rR1
    '                    Rw("Amt_b") = rR2
    '                    dt.Rows.Add(Rw)
    '                End If

    '                .DataSource = dt
    '                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
    '                'If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b

    '            End If
    '        End With
    '    Catch Ex As Exception
    '        MsgBox(Ex.Message)

    '    End Try
    '    Me.Cursor = Cursors.Arrow
    'End Sub


    'ဒီကနေပြန်စရန်
    Private Sub PaidCreditByAmount_Click(sender As Object, e As EventArgs) Handles PaidCreditByAmount.Click
        FrmCustomerIn.Text = "အကြွေးရငွေ (ငွေပမာဏဖြင့်)"
        FrmCustomerIn.ShowDialog()
    End Sub
    Private Sub PaidCreditByVou_Click(sender As Object, e As EventArgs) Handles PaidCreditByVou.Click
        FrmCustomerInPaidByVouOnly.Text = "အကြွေးရငွေ (ဘောက်ချာဖြင့်)" ' PaidCreditByVou.Text
        FrmCustomerInPaidByVouOnly.ShowDialog()
    End Sub

    Private Sub ToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles CODMenuItem1.Click
        FrmCustomerInPaidByVouOnly.Text = "COD" ' CODMenuItem1.Text
        FrmCustomerInPaidByVouOnly.ShowDialog()
    End Sub

    Private Sub CustomerAdvRcdMenuItem_Click(sender As Object, e As EventArgs) Handles CustomerAdvRcdMenuItem.Click
        FrmCustomerIn.Text = "စရံရ (Advance received)" ' AdvanceReceivedToolStripMenuItem.Text
        FrmCustomerIn.ShowDialog()
    End Sub

    Private Sub APCustomerMenuItem_Click(sender As Object, e As EventArgs) Handles APCustomerMenuItem.Click
        FrmCustomerIn.Text = "ပေးရန်ရှိစာရင်းသွင်းရန်"
        FrmCustomerIn.ShowDialog()
    End Sub

    Private Sub APSupplierMenuItem_Click(sender As Object, e As EventArgs) Handles APSupplierMenuItem.Click
        FrmSupplierIn.Text = "ပေးရန်ရှိစာရင်းသွင်းရန်"
        FrmSupplierIn.ShowDialog()
    End Sub

    Private Sub APOtherMenuItem_Click(sender As Object, e As EventArgs) Handles APOtherMenuItem.Click
        frmOtherIn.Text = "ပေးရန်ရှိစာရင်းသွင်းရန်"
        frmOtherIn.ShowDialog()
    End Sub

    Private Sub APStaffMenuItem_Click(sender As Object, e As EventArgs) Handles APStaffMenuItem.Click
        FrmStaffIn.Text = "ပေးရန်ရှိစာရင်းသွင်းရန်"
        FrmStaffIn.ShowDialog()
    End Sub

    Private Sub SaYanBackSupplierMenuItem_Click(sender As Object, e As EventArgs) Handles SaYanBackSupplierMenuItem.Click
        FrmSupplierIn.Text = "စရံပြန်အမ်းငွေရ" ' SaYanBackMenuItem.Text
        FrmSupplierIn.ShowDialog()
    End Sub

    Private Sub SaYanBackOtherMenuItem_Click(sender As Object, e As EventArgs) Handles SaYanBackOtherMenuItem.Click
        frmOtherIn.Text = "စရံပြန်အမ်းငွေရ" 'SaYanBackMenuItem.Text
        frmOtherIn.ShowDialog()
    End Sub

    Private Sub CustomerSiteBackMenuItem_Click(sender As Object, e As EventArgs) Handles CustomerSiteBackMenuItem.Click
        FrmCustomerIn.Text = "ခေတ္တချေးငွေ/ကြိုတင်ငွေ/စိုက်ငွေ (ရ)"
        FrmCustomerIn.ShowDialog()
    End Sub

    Private Sub SupplierSiteBackMenuItem_Click(sender As Object, e As EventArgs) Handles SupplierSiteBackMenuItem.Click
        FrmSupplierIn.Text = "ခေတ္တချေးငွေ/ကြိုတင်ငွေ/စိုက်ငွေ (ရ)"
        FrmSupplierIn.ShowDialog()
    End Sub

    Private Sub StaffSiteBackToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles StaffSiteBackToolStripMenuItem.Click
        FrmStaffIn.Text = "ခေတ္တချေးငွေ/ကြိုတင်ငွေ/စိုက်ငွေ (ရ)"
        FrmStaffIn.ShowDialog()
    End Sub

    Private Sub OtherSiteBackMenuItem_Click(sender As Object, e As EventArgs) Handles OtherSiteBackMenuItem.Click
        frmOtherIn.Text = "ခေတ္တချေးငွေ/ကြိုတင်ငွေ/စိုက်ငွေ (ရ)"
        frmOtherIn.ShowDialog()
    End Sub

    Private Sub BankToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BankToolStripMenuItem.Click
        FrmBankHire.Text = "ဘဏ်ချေးငွေရ (Bank Loan)"
        FrmBankHire.ShowDialog()
    End Sub

    Private Sub OthIncomeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles OthIncomeToolStripMenuItem.Click
        FrmGeneralIncome.Text = "အထွေထွေရငွေ (Other Income)"
        FrmGeneralIncome.ShowDialog()
    End Sub

    Private Sub CapitalToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CapitalToolStripMenuItem.Click
        FrmCapitalIn.ShowDialog()
    End Sub

    Private Sub OtherPrePaidMenuItem_Click(sender As Object, e As EventArgs) Handles OtherPrePaidMenuItem.Click
        FrmPrePaidIncome.ShowDialog()
    End Sub

    'Private Sub YaYanIncomeOtherMenuItem_Click(sender As Object, e As EventArgs)
    '    frmOtherIn.Text = "ရရန်ရှိဝင်ငွေ (ရ)"
    '    frmOtherIn.ShowDialog()
    'End Sub

    Private Sub CLoseToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CLoseToolStripMenuItem.Click
        DataSetFrom_(cboStore.Text)
        MstPlus.Hide()
    End Sub

    Private Sub ToolStripMenuItem15_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem15.Click
        FrmCustomerOut.Text = "ရရန်ရှိ (Account Receivable)"
        FrmCustomerOut.ShowDialog()
    End Sub

    Private Sub ToolStripMenuItem16_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem16.Click
        FrmCustomerOut.Text = "စရံငွေပြန်အမ်း"
        FrmCustomerOut.ShowDialog()
    End Sub

    Private Sub ToolStripMenuItem19_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem19.Click
        FrmCustomerOut.Text = "ခေတ္တချေးငွေ/ကြိုတင်ငွေ/စိုက်ငွေ (ပေး)"
        FrmCustomerOut.ShowDialog()
    End Sub


    Private Sub ToolStripMenuItem29_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem29.Click
        FrmSupplierOut.Text = "အကြွေးဆပ် (ငွေပမာဏဖြင့်)"
        FrmSupplierOut.ShowDialog()
    End Sub

    Private Sub ToolStripMenuItem30_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem30.Click
        FrmSupplierPaidByVouOnly.Text = "အကြွေးဆပ် (ဘောက်ချာဖြင့်)"
        FrmSupplierPaidByVouOnly.ShowDialog()
    End Sub

    Private Sub ToolStripMenuItem18_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem18.Click
        FrmSupplierOut.Text = "စရံပေး"
        FrmSupplierOut.ShowDialog()
    End Sub

    Private Sub ToolStripMenuItem20_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem20.Click
        FrmSupplierOut.Text = "ခေတ္တချေးငွေ/ကြိုတင်ငွေ/စိုက်ငွေ (ပေး)"
        FrmSupplierOut.ShowDialog()
    End Sub

    Private Sub ToolStripMenuItem22_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem22.Click
        FrmOtherOut.Text = "ခေတ္တချေးငွေ/ကြိုတင်ငွေ/စိုက်ငွေ (ပေး)"
        FrmOtherOut.ShowDialog()
    End Sub

    Private Sub ToolStripMenuItem21_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem21.Click
        FrmStaffOut.Text = "ခေတ္တချေးငွေ/ကြိုတင်ငွေ/စိုက်ငွေ (ပေး)"
        FrmStaffOut.ShowDialog()
    End Sub

    Private Sub ToolStripMenuItem23_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem23.Click
        FrmBankLoneForPaid.Text = "Bank ချေးငွေဆပ်"
        FrmBankLoneForPaid.ShowDialog()
    End Sub

    Private Sub ToolStripMenuItem24_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem24.Click
        FrmSupplierOutPaidConsign.Text = "Consignment အတွက် ပေးငွေ"
        FrmSupplierOutPaidConsign.ShowDialog()
    End Sub

    Private Sub ToolStripMenuItem8_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem8.Click
        FrmCB_CATransfer.ShowDialog()
    End Sub

    Private Sub ToolStripMenuItem9_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem9.Click
        FrmExpenseOut.Text = "ပိုင်ရှင်ယူငွေ (Drawing)"
        FrmExpenseOut.ShowDialog()
    End Sub

    Private Sub ToolStripMenuItem25_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem25.Click
        'Depc
        FrmKyoTinPayPrePaidExpns.Text = "ကြိုတင်ပေးအသုံးစာရိတ်(Prepaid Expense)"
        FrmKyoTinPayPrePaidExpns.ShowDialog()
    End Sub

    'Private Sub ToolStripMenuItem26_Click(sender As Object, e As EventArgs)
    '    FrmKyoTinPayPrePaidExpns.Text = "ပေးရန်ရှိအသုံးစရိတ်ပေး"
    '    FrmKyoTinPayPrePaidExpns.ShowDialog()
    'End Sub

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

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        MstLedger.Left = (Me.ClientSize.Width - MstLedger.Width) \ 2
        MstLedger.Top = (Me.ClientSize.Height - MstLedger.Height) \ 2
        MstLedger.Show()
    End Sub

    Private Sub ToolStripMenuItem57_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem57.Click
        MstLedger.Hide()
    End Sub

    Private Sub ToolStripMenuItem11_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem11.Click
        FrmPayYanShiExpense.Text = "ပေးရန်ရှိအသုံးစားရိတ်"
        FrmPayYanShiExpense.ShowDialog()
    End Sub

    Private Sub ToolStripMenuItem31_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem31.Click
        FrmPayYanShiExpense.Text = "ရရန်ရှိဝင်ငွေ"
        FrmPayYanShiExpense.ShowDialog()
    End Sub


    Private Sub OtherToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles OtherToolStripMenuItem1.Click
        FrmPayYanShiPaid.Text = "ပေးရန်ရှိအသုံးစရိတ်ပေး"
        FrmPayYanShiPaid.ShowDialog()
    End Sub

    Private Sub OtherToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles OtherToolStripMenuItem.Click
        FrmPayYanShiPaid.Text = "ရရန်ရှိဝင်ငွေ (ရ)"
        FrmPayYanShiPaid.ShowDialog()
    End Sub

    Private Sub ToolStripMenuItem26_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub OtherPrePaidOpeningItem_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub ToolStripMenuItem32_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub CloseToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles CloseToolStripMenuItem1.Click
        MstOpening.Hide()
    End Sub

    Private Sub ToolStripMenuItem35_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem35.Click
        FrmPrePaidIncomeOpening.ShowDialog()
    End Sub

    Private Sub ToolStripMenuItem36_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem36.Click
        FrmKyoTinPayPrePaidExpnsOpening.ShowDialog()
    End Sub

    Private Sub ToolStripMenuItem37_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem37.Click
        FrmFixedOpening.ShowDialog()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        MstOpening.Left = (Me.ClientSize.Width - MstOpening.Width) \ 2
        MstOpening.Top = (Me.ClientSize.Height - MstOpening.Height) \ 2
        MstOpening.Show()
    End Sub
End Class
