Imports System.Data.SqlClient
Imports Newtonsoft.Json.Linq
Public Class FrmSupplierOut
    Public SAID As Integer
    Public CName As String

    Private Sub loadMe()
        lblVr.Visible = False
        btnSave.Visible = True
        lblgpName.Text = "Supplier"
        If Me.Text = "Consigment ပေးငွေ" Or Me.Text = "အကြွေးဆပ် (ဘောက်ချာဖြင့်)" Then
            lblVr.Visible = True
            btnSave.Visible = False
        End If
    End Sub
    Private Sub btnStore_Click(sender As Object, e As EventArgs) Handles btnStore.Click
        SAID = 0
        CName = ""
        FrmSupplierInList.ShowDialog()
        txtCName.Text = CName
        If SAID > 0 Then
            cboName_TextChanged()
        End If
        '        အကြွေးဆပ်
        '        စရံပေး ငွေ
        'အကြွေးဆပ် ဘောက်ချာလိုက်
    End Sub
    Private Sub cboName_TextChanged()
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
        Dim dt As DataTable = Api_DtTable("http://" & ApiUrl & "/api/Cash/FrmSupplierOut_cboName_TextChanged/" & DbName & "/" & RegKey & "/" & SAID)
        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
            '    da = New SqlDataAdapter(qy, conn)
            'da.Fill(ds, "E")
            'If ds.Tables("E").Rows.Count > 0 Then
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
                txtAmtInC.Text = Tp((-1) * Amt)
                Label8.Text = "စုစုပေါင်းရရန်ကျန်"
            End If

            'txtRemain.Text = Tp(CStr(Amt))
            'If Std_Currency <> "" Then
            '    Dim AmtC As Double = ds.Tables("E").Rows(0).Item("FrAmt")
            '    txtRemainC.Text = Tp(CStr(AmtC))
            'End If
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
        Label12.Text = Std_Currency
        If Std_Currency <> "" Then
            lblAmtC.Text = "ပေးငွေ (" & Std_Currency & ")"
            txtAmountC.Enabled = True
        Else
            txtAmountC.Enabled = False
        End If

        txtCashAccount.Text = LoginCashAccount
        loadMe()
        'CashAccount_Table = Api_DtTable("http://" & ApiUrl & "/api/Shop/sp_getCashAccountCashBankAmount/" & DbName & "/" & RegKey & "/" & LoginCashAccount.Replace("/", "^") & "/" & LoginStore.Replace("/", "^"))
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
        'Dim bTable As DataTable = Get_BankCADataTable(1, LoginCashAccount, True)
        'Dim R As DataRow = bTable.NewRow
        'R("Account") = ""
        'bTable.Rows.InsertAt(R, 0)
        'cboCashBank.DataSource = bTable
        'cboCashBank.DisplayMember = "Account"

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
            'Dim Sq_ As String = "Select bankName,OutAmt,OutAmt_b,AID From TblBalance Where rKey = '" & RegKey & "' and IDate = '" & LoginDate &
            '"' and CashAccount = N'" & LoginCashAccount & "' and (OutAmt > 0 or OutAmt_b > 0) and Type = '" & GetDoType() & "'"
            'Dim da As SqlDataAdapter
            'Dim ds As New DataSet
            'da = New SqlDataAdapter(Sq_, conn)
            'da.Fill(ds, "E")
            Dim LDate As String = LoginDate.ToString("yyyy-MM-dd")
            'Dim st As String = GetDoType().Replace("/", "^")
            'Dim dt As DataTable = Api_DtTable("http://" & ApiUrl & "/api/Cash/FrmCustomerOut_loadToday/" & DbName & "/" & RegKey & "/" & LDate & "/" & LoginCashAccount.Replace("/", "^") & "/" & st)
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("LoginDate") = LDate
            jsonObject("LoginCashAccount") = LoginCashAccount
            jsonObject("type") = GetDoType()
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Cash/FrmCustomerOut_loadToday_2", jsonToSend)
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
                    .Columns(0).DataPropertyName = "bankName"
                    .Columns(1).DataPropertyName = "OutAmt"
                    .Columns(2).DataPropertyName = "OutAmt_b"
                    .Columns(3).DataPropertyName = "AID"
                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(OutAmt)", "")
                    Dim r2 As Double = dt.Compute("SUM(OutAmt_b)", "")
                    R("bankName") = "Total"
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
            MsgBox("message: " & ex.Message)
        End Try
    End Sub
    Private Sub cboOAccount_DropDownClosed(sender As Object, e As EventArgs) Handles cboCashBank.DropDownClosed
        If cboCashBank.Text <> "" Then
            '            Dim Opmz As String = "SELECT    CASE  WHEN ISNULL(Acc.isBank, 0) = 1 THEN Bal.InAmt_B - Bal.OutAmt_B    ELSE Bal.InAmt - Bal.OutAmt END AS blc
            'FROM (SELECT SUM(InAmt_B) AS InAmt_B,SUM(OutAmt_B) AS OutAmt_B,SUM(InAmt)  AS InAmt,SUM(OutAmt)  AS OutAmt   FROM TblBalance  WHERE rKey = '" & RegKey & "' 
            '      AND CashAccount = N'" & txtCashAccount.Text & "'   AND bankName = N'" & cboCashBank.Text & "') Bal CROSS APPLY (SELECT TOP (1) isBank FROM TblCA_Account
            '    WHERE rKey = '" & RegKey & "' AND Account = N'" & cboCashBank.Text & "' AND CA_AID = (SELECT AID  FROM TblCashAccount  WHERE rKey = '" & RegKey & "' 
            '              AND CashAccount = N'" & txtCashAccount.Text & "'  AND Store = N'" & LoginStore & "')) Acc;"
            '            Dim getBalance As Double = GetString_to_Double(Opmz)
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
        Dim OutAmt As String = ChangeNumber(txtAmount.Text)
        Dim OutAmtC As String = ChangeNumber(txtAmountC.Text)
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
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/FrmSupplierOut_DoAction", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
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
                txtClrs()

                loadToday()
            End If
            MsgBox(responseDictnew("message").ToString)
        End If

        '        If cboCashBank.Text <> "CASH" Then
        '            q_clm = "OutAmt_b"
        '            q_data = OutAmt
        '        Else
        '            q_clm = "OutAmt"
        '            q_data = OutAmt
        '        End If
        '        Dim c_clm As String = ""
        '        Dim c_data As String = ""
        '        If OutAmtC > 0 Then
        '            c_clm = ",OutAmtC"
        '            c_data = ",'" & OutAmtC & "'"
        '        End If
        '        Dim t As String = GetDoType()
        '        Dim sq As String = "INSERT INTO TblBalance (VNo," & q_clm & ",Abt,rKey,Store,bankName,CashAccount,Type,Remark,SAID,Title" & c_clm & ") values (" &
        ' "N'Supplier ဆီသို့'," & q_data & ", N'" & abt & "','" & RegKey & "',N'" & LoginStore & "',N'" & cboCashBank.Text & "',N'" & txtCashAccount.Text &
        '"',N'" & t & "',N'" & rmk & "','" & SAID & "',N'" & Me.Text & "'" & c_data & ");"
        '        sq = sq & "INSERT INTO TblLog (Action,Usr,rKey,Remark) values (N'" & Me.Text & "',N'" & RegAcNo & "','" & RegKey & "',N'" & cboCashBank.Text & " / Amount: " & Tp(OutAmt) & ", " & Std_Currency & ": " & OutAmtC & "');"
        '        If CreateTBL(sq) = True Then
        '            Dim Dr() As DataRow = ExpenseTitle_Table.Select("Abt = '" & abt & "'  and Type = '" & t & "'")
        '            If Dr.Length = 0 Then
        '                Dim R As DataRow = ExpenseTitle_Table.NewRow
        '                R("Abt") = abt
        '                R("Type") = t ' "SupOut"
        '                ExpenseTitle_Table.Rows.InsertAt(R, 0)
        '            End If
        '            LoadAbt()
        '            cboCashBank.SelectedIndex = 0
        '            SAID = 0
        '            CName = ""
        '            txtClrs()
        '            MsgBox("Save complete!")
        '            loadToday()
        '        End If
    End Sub
    Private Function GetDoType() As String
        Dim rtn As String = ""
        Select Case Me.Text
            Case "အကြွေးဆပ် (ငွေပမာဏဖြင့်)"
                rtn = "SOutByAmt"
            Case "အကြွေးဆပ် (ဘောက်ချာဖြင့်)"
                rtn = "SOutByVou"
            Case "စရံပေး"
                rtn = "SOutSaYanPay"
            Case "ပေးရန်ရှိ (ပေး)"
                rtn = "SOutPayYanShiPay"
            Case "Consigment ပေးငွေ"
                rtn = "SOutConsg"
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
    Private Sub PictureBox3_Click(sender As Object, e As EventArgs) Handles PictureBox3.Click
        If SAID = 0 Then
            MsgBox("Supplier အမည် ရွေးချယ်ပါ။")
            Exit Sub
        End If
        FindByVr()

    End Sub
    Private Sub FindByVr()

        'Dim dte1 As String = txtSDate.Value.ToString("yyyy-MM-dd")
        'Dim dte2 As String = txtEDate.Value.ToString("yyyy-MM-dd")

        'Dim qy As String = " Where S.rKey = '" & RegKey & "'"
        'qy = qy & " and S.Store = N'" & LoginStore & "'"

        'Dim sq_l As String = " and S.SID = '" & SAID & "'"

        'FrmSupplierOutPaidByVr.findString = qy & " and S.IDate BETWEEN '" & dte1 & "' AND '" & dte2 & "'" & sq_l


        FrmSupplierOutPaidByVr.sdte = txtSDate.Value.ToString("yyyy-MM-dd") ' dte2
        FrmSupplierOutPaidByVr.edte = txtEDate.Value.ToString("yyyy-MM-dd") 'dte1

        FrmSupplierOutPaidByVr.CID = SAID
        FrmSupplierOutPaidByVr.findString = "Supplierout"
        FrmSupplierOutPaidByVr.MeText = Me.Text

        'FrmCustomerInPaidByVr.CID = SAID
        'FrmCustomerInPaidByVr.findString = "supplierout"
        'FrmCustomerInPaidByVr.MeText = "nothing"
        'FrmCustomerInPaidByVr.findString_Deli = False

        FrmSupplierOutPaidByVr.ShowDialog()
    End Sub
End Class

