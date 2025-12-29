Imports System.Data.SqlClient
Imports System.Net
Imports Newtonsoft.Json.Linq
Public Class FrmSupplierOut
    Public SAID As Integer
    Public CName, CPh, CAddress As String

    'Private Sub loadMe()
    '    lblVr.Visible = False
    '    btnSave.Visible = True
    '    lblgpName.Text = "Supplier"
    '    If Me.Text = "Consigment ပေးငွေ" Or Me.Text = "အကြွေးဆပ် (ဘောက်ချာဖြင့်)" Then
    '        lblVr.Visible = True
    '        btnSave.Visible = False
    '    End If
    'End Sub
    Private Sub btnStore_Click(sender As Object, e As EventArgs) Handles btnStore.Click
        SAID = 0
        CName = ""
        CPh = ""
        CAddress = ""
        FrmSupplierInList.ShowDialog()
        txtCName.Text = CName
        If SAID > 0 Then
            cboName_TextChanged()
        End If
        '        အကြွေးဆပ်
        '        စရံပေး ငွေ
        'အကြွေးဆပ် ဘောက်ချာလိုက်
    End Sub

    'Dim ds As New DataSet
    'Dim da As SqlDataAdapter
    '    '        Dim subQry As String = "(ISNULL(S.OAmt, 0) +    ISNULL((Select Sum((D.Price * D.Qty) - (D.Price * D.RQty))  from TblPurchase As D  where D.SID = S.AID and rKey = '" & RegKey & "' and isFOC = 0), 0) -
    '    'ISNULL((Select Sum(ISNULL(OutAmt,0) + ISNULL(DisAmt,0) + ISNULL(OutAmt_b,0))   from TblBalance As D1 where D1.SAID = S.AID and rKey = '" & RegKey & "'), 0 )) As Amt," &
    '    '"(ISNULL((Select Sum((D.FPrice * D.Qty) - (D.FPrice * D.RQty))  from TblPurchase As D  where D.SID = S.AID and rKey = '" & RegKey & "' and isFOC = 0), 0) -
    '    'ISNULL((Select Sum(ISNULL(OutAmtC,0) + ISNULL(DisAmtC,0))   from TblBalance As D1 where D1.SAID = S.AID and rKey = '" & RegKey & "'), 0 )) As FrAmt"
    '    '        Dim newQry As String = "Select Top(1)  " & subQry & " from TblSProfile As S Where rKey = '" & RegKey & "' and AID = N'" & SAID & "'"

    '    Dim qy As String = "SELECT TOP(1)  (ISNULL(S.OAmt,0)  + ISNULL(P.PurchaseAmt,0) + ISNULL(B.InAmt,0)
    '    - ISNULL(B.OutAmt,0) ) AS Amt, ( ISNULL(P.FPurchaseAmt,0)
    '    - ISNULL(B.OutCost,0)) AS FrAmt FROM TblSProfile AS S LEFT JOIN ( SELECT D.SID,
    '       SUM((D.Price * D.Qty) - (D.Price * D.RQty)) AS PurchaseAmt,
    '       SUM((D.FPrice * D.Qty) - (D.FPrice * D.RQty)) AS FPurchaseAmt
    'FROM TblPurchase AS D    WHERE rKey = '" & RegKey & "' AND isFOC = 0
    'GROUP BY D.SID) P ON P.SID = S.AID LEFT JOIN ( SELECT D1.SAID,
    '       SUM(ISNULL(InAmt,0) + ISNULL(DisAmt,0) + ISNULL(InAmt_b,0)) AS InAmt,
    '       SUM(ISNULL(OutAmt,0) + ISNULL(DisAmt,0) + ISNULL(OutAmt_b,0)) AS OutAmt,
    '       SUM(ISNULL(OutAmtC,0) + ISNULL(DisAmtC,0)) AS OutCost
    'FROM TblBalance AS D1    WHERE rKey = '" & RegKey & "'    GROUP BY D1.SAID) B ON B.SAID = S.AID WHERE S.rKey = '" & RegKey & "'   AND S.AID = N'" & SAID & "';"
    Private Sub cboName_TextChanged()
        Dim dt As DataTable = Api_DtTable("http://" & ApiUrl & "/api/Cash/FrmSupplierOut_cboName_TextChanged/" & DbName & "/" & RegKey & "/" & SAID)
        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then

            Dim Amt As Double = dt.Rows(0).Item("Amt")
            If Amt > 0 Then
                txtAmtIn.Text = Tp(Amt)
                Label6.Text = "စုစုပေါင်းပေးရန်ကျန်"
            Else
                txtAmtIn.Text = Tp((-1) * Amt)
                Label6.Text = "စုစုပေါင်းရရန်ကျန်"
            End If

            Dim FrAmt As Double = dt.Rows(0).Item("FrAmt")
            If FrAmt > 0 Then
                txtAmtInC.Text = Tp(FrAmt)
                Label8.Text = "စုစုပေါင်းပေးရန်ကျန်"
            Else
                txtAmtInC.Text = Tp((-1) * FrAmt)
                Label8.Text = "စုစုပေါင်းရရန်ကျန်"
            End If
            Label12.Text = Std_Currency
        Else
            txtClrs()
        End If
    End Sub
    '///////////New Here
    Private Sub DgvDesign2(ByVal dgv As DataGridView)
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
            .DefaultCellStyle.SelectionBackColor = Color.WhiteSmoke ' Color.White ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub
    Private Sub FrmPersonalDrawing_Load(sender As Object, e As EventArgs) Handles Me.Load
        Me.Cursor = Cursors.WaitCursor
        SAID = 0
        CName = ""
        txtCName.Text = ""
        txtAmtIn.Text = ""
        txtAmtInC.Text = ""

        CPh = ""
        CAddress = ""
        If Me.Text = "အကြွေးဆပ် (ငွေပမာဏဖြင့်)" Then
            pnlPrinter.Visible = True
        Else
            pnlPrinter.Visible = False
            chkPrint.Checked = False
        End If

        Label12.Text = Std_Currency
        If Std_Currency <> "" Then
            lblAmtC.Text = "ပေးငွေ (" & Std_Currency & ")"
            txtAmountC.Enabled = True
        Else
            txtAmountC.Enabled = False
        End If

        txtCashAccount.Text = LoginCashAccount
        'loadMe()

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
            'Exit Sub
        End If
        cboCashBank.DataSource = CashAccount_Table
        cboCashBank.DisplayMember = "Account"
        DgvDesign2(DgvRow)
        loadToday()

        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("ပြင်ရန်", Nothing, New EventHandler(AddressOf Edit))
        MenuStrip1.Items.Add("ဖျက်ရန်", Nothing, New EventHandler(AddressOf Dele))
        MenuStrip1.Hide()

        LoadAbt()
        txtClrs()

        If x_VrInPoint = True Then
            DgvRow.Columns(1).DefaultCellStyle.Format = "N2"
            DgvRow.Columns(2).DefaultCellStyle.Format = "N2"
        Else
            DgvRow.Columns(1).DefaultCellStyle.Format = "N0"
            DgvRow.Columns(2).DefaultCellStyle.Format = "N0"
        End If

        LoadAmount()
        Me.Cursor = Cursors.Arrow
    End Sub

    Private Sub Dele()
        MenuStrip1.Hide()
        Try
            Dim aid As String = DgvRow.CurrentRow.Cells(3).Value.ToString
            If aid <> "" Then
                Dim cash As Double = ChangeNumber(DgvRow.CurrentRow.Cells(1).Value.ToString)
                Dim bank As Double = ChangeNumber(DgvRow.CurrentRow.Cells(2).Value.ToString)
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
                        DgvRow.Rows.Remove(DgvRow.CurrentRow)
                        loadToday()
                    End If
                    MsgBox(responseDictnew("message").ToString)
                End If

                '    Dim dAmt As Double = cash
                '    Dim cb As String = "CASH"
                '    If bank > 0 Then
                '        cb = "BANK"
                '        dAmt = bank
                '    End If
                '    Dim d As String = "Delete From TblBalance Where AID = '" & aid & "' and rKey ='" & RegKey & "';"
                '    d = d & "INSERT INTO TblLog (Action,Usr,rKey,Remark) values (N'" & Me.Text & " / Delete',N'" & RegAcNo & "','" & RegKey & "',N'" & cb & " / Amount: " & Tp(dAmt) & "');"
                '    If CreateTBL(d) Then
                '        DgvRow.Rows.Remove(DgvRow.CurrentRow)
                '        MsgBox("Delete complete!")
                '    End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub Edit()
        MenuStrip1.Hide()
        Try
            Dim aid As String = DgvRow.CurrentRow.Cells(3).Value.ToString
            Dim cash As Double = ChangeNumber(DgvRow.CurrentRow.Cells(1).Value.ToString)
            Dim bank As Double = ChangeNumber(DgvRow.CurrentRow.Cells(2).Value.ToString)
            'Dim cb As String = "CASH"
            'Dim qy_ As String = "OutAmt"
            If aid <> "" Then
                With FrmEditInCashAccount
                    If bank > 0 Then
                        'cb = "BANK"
                        'qy_ = "OutAmt_b"
                        .txtAmt.Text = Tp(bank)
                    Else
                        .txtAmt.Text = Tp(cash)
                    End If
                    .ShowDialog()
                    Dim eAmt As Double = ChangeNumber(.txtAmt.Text)
                    Dim jsonObjectnew As New JObject()
                    jsonObjectnew("aid") = aid
                    jsonObjectnew("cash") = cash.ToString
                    jsonObjectnew("bank") = bank.ToString
                    jsonObjectnew("eAmt") = eAmt.ToString
                    jsonObjectnew("MeText") = Me.Text
                    jsonObjectnew("RegAcNo") = RegAcNo
                    jsonObjectnew("RegKey") = RegKey
                    Dim jsonToSendnew As String = jsonObjectnew.ToString()
                    Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/Edit_CustomerOut", jsonToSendnew)
                    If responseDictnew.ContainsKey("message") Then
                        If responseDictnew("std") = 0 Then
                            loadToday()
                            txtClrs()
                            cboCashBank.SelectedText = 0
                        End If
                        MsgBox(responseDictnew("message").ToString)
                    End If
                    'Dim ed_ As String = "Update TblBalance Set " & qy_ & " = '" & eAmt & "' Where AID = '" & aid & "' and rKey = '" & RegKey & "';"
                    'ed_ = ed_ & "INSERT INTO TblLog (Action,Usr,rKey,Remark) values (N'" & Me.Text & " / Edit',N'" & RegAcNo & "','" & RegKey & "',N'" & cb & " / Amount: " & Tp(eAmt) & "');"
                    'If CreateTBL(ed_) Then
                    '    loadToday()
                    '    MsgBox("Update complete!")
                    '    txtClrs()
                    '    cboCashBank.SelectedText = 0
                    'End If
                End With
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub loadToday()
        Try
            Dim LDate As String = LoginDate.ToString("yyyy-MM-dd")
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("LoginDate") = LDate
            jsonObject("LoginCashAccount") = LoginCashAccount
            jsonObject("type") = GetDoType()
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Cash/loadToday_SupforPaidByVouAndConsig", jsonToSend)
            'Dim api As ApiResult = PostJsonToApi_DT("Cash/FrmCustomerOut_loadToday_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            With DgvRow
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 4
                    .Columns(0).DataPropertyName = "Name_"
                    .Columns(1).DataPropertyName = "OutAmt"
                    .Columns(2).DataPropertyName = "OutAmt_b"
                    .Columns(3).DataPropertyName = "AID"
                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(OutAmt)", "")
                    Dim r2 As Double = dt.Compute("SUM(OutAmt_b)", "")
                    R("Name_") = "Total"
                    R("OutAmt") = r1
                    R("OutAmt_b") = r2
                    dt.Rows.Add(R)
                    .DataSource = dt
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                End If
            End With

        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("message: " & ex.Message)
        End Try
    End Sub
    Private Sub cboOAccount_DropDownClosed(sender As Object, e As EventArgs) Handles cboCashBank.DropDownClosed
        LoadAmount()
    End Sub
    Private Sub LoadAmount()
        If cboCashBank.Text <> "" Then
            Dim getBalance As Double = (From r In CashAccount_Table.AsEnumerable()
                                        Where r.Field(Of String)("Account") = cboCashBank.Text
                                        Select r.Field(Of Double)("Amt")).FirstOrDefault()
            txtOBalance.Text = Tp(getBalance)
        Else
            txtOBalance.Text = "0"
        End If
    End Sub
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        DoAction()
    End Sub
    Private Sub DoAction()
        If txtCashAccount.Text = "" Then
            MsgBox("invalid your cash account!")
            Exit Sub
        End If
        If cboCashBank.Text = "" Then
            MsgBox("invalid account!")
            Exit Sub
        End If

        Dim Amt As Double = ChangeNumber(txtOBalance.Text)
        Dim OutAmt As Double = ChangeNumber(txtAmount.Text)
        Dim OutAmtC As Double = ChangeNumber(txtAmountC.Text)
        If OutAmt <= 0 And OutAmtC <= 0 Then
            MsgBox("Invalid amount")
            Exit Sub
        End If

        'Dim About_ As String = cboAbt.Text
        'If About_ = "" Then
        '    MsgBox("အကြောင်းအရာရွေးချယ်ပါ။")
        '    Exit Sub
        'End If

        If SAID = 0 Then
            MsgBox("အမည် ရွေးချယ်ပါ။")
            Exit Sub
        End If

        Dim abt As String = UnUsedRemove(cboAboutTitle.Text)
        Dim rmk As String = UnUsedRemove(txtRemark.Text)

        Dim q_clm As String = ""
        Dim q_data As String = ""

        If OutAmt = 0 Then
            MsgBox("Set the Amount!")
            Exit Sub
        End If
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("txtCashAccount") = txtCashAccount.Text
        jsonObjectnew("cboCashBank") = cboCashBank.Text
        jsonObjectnew("Amt") = Amt.ToString
        jsonObjectnew("OutAmt") = OutAmt.ToString
        jsonObjectnew("OutAmtC") = OutAmtC.ToString
        jsonObjectnew("SAID") = SAID.ToString
        jsonObjectnew("abt") = abt
        jsonObjectnew("rmk") = rmk
        jsonObjectnew("MeText") = Me.Text
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("LoginStore") = LoginStore
        jsonObjectnew("RegAcNo") = RegAcNo
        jsonObjectnew("Std_Currency") = Std_Currency
        Me.Cursor = Cursors.WaitCursor
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/FrmSupplierOut_DoAction", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                Print()
                Dim t As String = GetDoType()
                Dim Dr() As DataRow = ExpenseTitle_Table.Select("Abt = '" & abt & "'  and Type = '" & t & "'")
                If Dr.Length = 0 Then
                    Dim R As DataRow = ExpenseTitle_Table.NewRow
                    R("Abt") = abt
                    R("Type") = t ' "SupOut"
                    ExpenseTitle_Table.Rows.InsertAt(R, 0)
                End If
                LoadAbt()
                cboCashBank.SelectedIndex = 0
                SAID = 0
                CName = ""
                CPh = ""
                CAddress = ""
                txtClrs()

                loadToday()
            End If
            MsgBox(responseDictnew("message").ToString)
        End If
        Me.Cursor = Cursors.Arrow
    End Sub


    Private Function GetDoType() As String
        Dim rtn As String = ""
        Select Case Me.Text
            Case "အကြွေးဆပ် (ငွေပမာဏဖြင့်)"
                rtn = "SOutByAmt"
            'Case "အကြွေးဆပ် (ဘောက်ချာဖြင့်)"
            '    rtn = "SOutByVou"
            Case "စရံပေး"
                rtn = "SOutSaYanPay"
            Case "ပေးရန်ရှိ (ပေး)"
                rtn = "SOutPayYanShiPay"
            'Case "Consigment ပေးငွေ"
            '    rtn = "SOutConsg"
            Case "ပေးရန်ရှိစာရင်းသွင်းရန်"
                rtn = "SOutPayYanShiNote"
        End Select
        Return rtn
    End Function
    Private Sub LoadAbt()
        Dim rows() As DataRow = ExpenseTitle_Table.Select("Type = '" & GetDoType() & "'")
        Dim New_Dt As DataTable
        If rows.Length > 0 Then
            New_Dt = rows.CopyToDataTable()
            cboAboutTitle.DataSource = New_Dt
            cboAboutTitle.DisplayMember = "Abt"
        End If
    End Sub
    Private Sub txtClrs()
        txtCName.Text = ""
        txtAmtIn.Text = ""
        txtAmountC.Text = ""
        txtRemark.Text = ""
        txtAmount.Text = ""
        cboAboutTitle.Text = ""
        txtOBalance.Text = ""
        cboCashBank.SelectedIndex = 0
    End Sub
    Private Sub txtAmount_KeyDown(sender As Object, e As KeyEventArgs) Handles txtAmount.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                DoAction()
        End Select
    End Sub
    Private Sub MenuStrip1_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip1.MouseLeave
        MenuStrip1.Hide()
    End Sub
    Private Sub MenuStrip1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip1.Paint
        Form_Gradient(Me.MenuStrip1, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub DGPurchase_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles DgvRow.MouseClick
        Try
            If DgvRow.Rows.Count > 0 Then
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = DgvRow.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = DgvRow.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = DgvRow.HitTest(e.X, e.Y)
                    If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                        MenuStrip1.Location = New Point(e.X, e.Y + 370)
                        MenuStrip1.Show()
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        FrmSelectVrSetup.ShowDialog()
    End Sub

    Private Sub Print()
        If chkPrint.Checked = True Then
            AddToVrDGV()

            Dim InKs As Double = ChangeNumber(txtAmtIn.Text)
            Dim InC As Double = ChangeNumber(txtAmtInC.Text)

            Dim pAmtKs As Double = ChangeNumber(txtAmount.Text)
            Dim pAmtC As Double = ChangeNumber(txtAmountC.Text)

            Dim Lbl_P() As String
            ReDim Lbl_P(9)
            Lbl_P(0) = Label6.Text
            If InC > 0 Then
                Lbl_P(1) = Label8.Text
            Else
                Lbl_P(1) = ""
            End If
            Lbl_P(2) = ""
            Lbl_P(3) = ""
            Lbl_P(4) = Label5.Text
            If pAmtC > 0 Then
                Lbl_P(5) = lblAmtC.Text
            Else
                Lbl_P(5) = ""
            End If

            Lbl_P(6) = ""
            Lbl_P(7) = ""
            Lbl_P(8) = ""
            Lbl_P(9) = ""

            VouFooterList = New List(Of Tuple(Of String, String, Boolean))()
            VouFooterList.Add(Tuple.Create(Label6.Text, Tpc(InKs), False))
            If InC > 0 Then VouFooterList.Add(Tuple.Create(Label8.Text, Tpc(InC), False))
            VouFooterList.Add(Tuple.Create(Label5.Text, Tpc(pAmtKs), False))
            If pAmtC > 0 Then VouFooterList.Add(Tuple.Create(lblAmtC.Text, Tpc(pAmtC), False))

            Dim Lbl_Dta() As String
            ReDim Lbl_Dta(9)
            Lbl_Dta(0) = Tpc(InKs)
            If InC > 0 Then
                Lbl_Dta(1) = Tpc(InC)
            Else
                Lbl_Dta(1) = ""
            End If
            Lbl_Dta(2) = ""
            Lbl_Dta(3) = ""
            Lbl_Dta(4) = Tpc(pAmtKs)
            If pAmtC > 0 Then
                Lbl_Dta(5) = Tpc(pAmtC)
            Else
                Lbl_Dta(5) = ""
            End If
            Lbl_Dta(6) = ""
            Lbl_Dta(7) = ""
            Lbl_Dta(8) = ""
            Lbl_Dta(9) = ""

            Dim V_lbl() As String
            ReDim V_lbl(11)
            V_lbl(0) = txtCName.Text
            V_lbl(1) = CAddress ' txtAddress.Text
            V_lbl(2) = CPh ' txtPh.Text
            V_lbl(3) = "( - )" 'txtVr.Text
            V_lbl(4) = LoginDate & ": " & TimeOfDay()
            V_lbl(5) = LoginUser
            V_lbl(6) = ""
            V_lbl(7) = "0"
            V_lbl(8) = ""
            V_lbl(9) = ""
            V_lbl(10) = ""
            Global_Print(Lbl_P, Lbl_Dta, V_lbl, True, x_PrinterName, x_CrPrintVrSize, txtCName.Text, False)
        End If
    End Sub
    Private Sub AddToVrDGV()
        Dim Amt As Double = ChangeNumber(txtAmount.Text)
        Prt_Vr_DGV_2.Rows.Clear()
        Prt_Vr_DGV_2.Rows.Add()
        Dim rmk As String = ""
        If txtRemark.Text <> "" Then rmk = "မှတ်ချက်။    " & txtRemark.Text
        Prt_Vr_DGV_2.Rows(0).Cells(0).Value = "1" ' .Cells(0).Value
        Prt_Vr_DGV_2.Rows(0).Cells(1).Value = "အကြွေးဆပ်ငွေ၊ " & rmk
        Prt_Vr_DGV_2.Rows(0).Cells(2).Value = "" '.Cells(3).Value
        Prt_Vr_DGV_2.Rows(0).Cells(3).Value = "" ' Tpc(.Cells(6).Value)
        Prt_Vr_DGV_2.Rows(0).Cells(4).Value = Tpc(Amt) ' Tpc(.Cells(8).Value)
        Prt_Vr_DGV_2.Rows(0).Cells(5).Value = ""
        Prt_Vr_DGV_2.Rows(0).Cells(6).Value = "" '.Cells(5).Value.ToString
    End Sub
End Class

