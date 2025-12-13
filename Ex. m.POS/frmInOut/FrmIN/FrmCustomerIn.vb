Imports Newtonsoft.Json.Linq

Public Class FrmCustomerIn
    Public CAID As Integer
    Public CName As String
    Private Sub loadMe()
        lblVr.Visible = False
        btnSave.Visible = True
        'Dim abt As String = cboAbt.Text
        Select Case Me.Text
            Case "Deli COD ရငွေ"
                lblgpName.Text = "Deli"
                lblVr.Visible = True
                btnSave.Visible = False
            Case "အကြွေးရငွေ (ဘောက်ချာဖြင့်)"
                lblgpName.Text = "Customer"
                lblVr.Visible = True
                btnSave.Visible = False
        End Select
    End Sub

    Private Sub btnStore_Click(sender As Object, e As EventArgs) Handles btnStore.Click
        CAID = 0
        CName = ""
        Dim abt As String = Me.Text
        If abt = "" Then
            MsgBox("အကြောင်းအရာ ရွေးချယ်ပါ။")
        Else
            If Me.Text = "Deli COD ရငွေ" Then
                FrmCustomerInList.isDeli = True
                FrmCustomerInList.lblTile.Text = "Deli အမည်ရွေးချယ်ရန်"
            Else
                FrmCustomerInList.isDeli = False
                FrmCustomerInList.lblTile.Text = "ဝယ်သူ အမည်ရွေးချယ်ရန်"
            End If
            FrmCustomerInList.ShowDialog()
            txtCName.Text = CName
            If CAID > 0 Then
                cboName_TextChanged()
            End If
        End If
    End Sub

    'Private Sub Calculate_Cust()

    '    Dim Q As String = "(Select Sum((InAmt  + InAmt_b) - (OutAmt + OutAmt_b)) from TblBalance As D1 where D1.OAID = S.AID and rKey = '" + RegKey + "' Group By D1.OAID) As Balance"
    '    Dim qry As String = "Select " + Q + " from TblOProfile As S Where rKey = '" & RegKey & "' and AID = '" & OAID & "'"
    '    Dim Amt As Double = GetString_to_Double(qry)
    '    If Amt > 0 Then
    '        txtAmtIn.Text = Tp(Amt)
    '    Else
    '        txtAmtout.Text = Tp((-1) * Amt)
    '    End If
    'End Sub


    '        Dim c2 As String = "SELECT  S.AID, ( ISNULL(S.OAmt,0)  + ISNULL(SaleData.SaleAmt,0)   + ISNULL(BalData.OutAmt,0)  - ISNULL(BalData.InAmt,0)
    '    ) AS Amt FROM TblCProfile AS S LEFT JOIN (SELECT D.CID, SUM(((D.Price + D.Tax - D.Discount) * D.Qty)    - ((D.Price + D.Tax - D.Discount) * D.RQty)) AS SaleAmt
    '    FROM TblSale AS D   WHERE D.rKey = '" & RegKey & "' and isFOC = 0   GROUP BY D.CID) SaleData ON SaleData.CID = S.AID LEFT JOIN ( SELECT D1.CAID,
    '           SUM(CASE WHEN D1.DliCashType != 'COD' THEN (OutAmt + OutAmt_b) ELSE 0 END) AS OutAmt,  SUM(CASE WHEN D1.DliCashType != 'COD' THEN (InAmt + DisAmt + InAmt_b) ELSE 0 END) AS InAmt
    '    FROM TblBalance AS D1    WHERE D1.rKey ='" & RegKey & "'    GROUP BY D1.CAID) BalData ON BalData.CAID = S.AID WHERE S.rKey = '" & RegKey & "'  AND S.AID = '" & CAID & "';"
    '        If Me.Text = "Deli COD ရငွေ" Then 'D1.DliCashType != 'COD' ဒီ အကြောင်းအရာကိုပြန်စစ်ရန်

    '            c2 = "SELECT  S.AID, (ISNULL(S.OAmt,0) + ISNULL(SaleData.SaleAmt,0)  + ISNULL(BalData.OutAmt,0)  - ISNULL(BalData.InAmt,0)) AS Amt FROM TblDProfile AS S
    'LEFT JOIN (SELECT D.DliAID,   SUM(((D.Price + D.Tax - D.Discount) * D.Qty)  - ((D.Price + D.Tax - D.Discount) * D.RQty)) AS SaleAmt
    '    FROM TblSale AS D    WHERE D.rKey ='" & RegKey & "' AND D.isFOC = 0    GROUP BY D.DliAID) SaleData ON SaleData.DliAID = S.AID LEFT JOIN (SELECT D1.DliAID,
    '           SUM(CASE WHEN D1.DliCashType != 'COD' THEN (OutAmt + OutAmt_b) ELSE 0 END) AS OutAmt,
    '           SUM(CASE WHEN D1.DliCashType != 'COD' THEN (InAmt + DisAmt + InAmt_b) ELSE 0 END) AS InAmt
    '    FROM TblBalance AS D1     WHERE D1.rKey = '" & RegKey & "'    GROUP BY D1.DliAID
    ') BalData ON BalData.DliAID = S.AID WHERE S.rKey = '" & RegKey & "'   AND S.AID = '" & CAID & "';"
    Private Sub cboName_TextChanged()
        'Dim dt As DataTable = Api_DtTable("http://" & ApiUrl & "/api/Cash/cboName_TextChanged/" & DbName & "/" & RegKey & "/" & CAID & "/" & Me.Text.Replace("/", "^"))
        'New
        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("CAID") = CAID.ToString()
        jsonObject("MeText") = Me.Text
        Dim jsonToSend As String = jsonObject.ToString()
        Dim dt As DataTable '= PostJsonToApi_DT("Cash/cboName_TextChanged_2", jsonToSend)
        Dim api As ApiResult = PostJsonToApi_DT("Cash/cboName_TextChanged_2", jsonToSend)
        If api.Success Then
            dt = api.Table
        Else
            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
            Exit Sub
        End If

        'New End
        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
            Dim Amt As Double = dt.Rows(0).Item("Amt")
            If Amt > 0 Then
                txtAmtIn.Text = Tp(Amt)
                Label6.Text = "စုစုပေါင်းရရန်ကျန်"
            Else
                txtAmtIn.Text = Tp((-1) * Amt)
                Label6.Text = "စုစုပေါင်းပေးရန်ကျန်"
            End If
        Else
            txtAmtIn.Text = "0"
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

        DgvDesign2(DgvRow)
        loadToday()

        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("ပြင်ရန်", Nothing, New EventHandler(AddressOf Edit))
        MenuStrip1.Items.Add("ဖျက်ရန်", Nothing, New EventHandler(AddressOf Dele))
        MenuStrip1.Hide()

        LoadAbt()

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
                        loadToday()
                    End If
                    MsgBox(responseDictnew("message").ToString)
                End If
                'Dim dAmt As Double = cash
                'Dim cb As String = "CASH"
                'If bank > 0 Then
                '    cb = "BANK"
                '    dAmt = bank
                'End If
                'Dim d As String = "Delete From TblBalance Where AID = '" & aid & "' and rKey ='" & RegKey & "';"
                'd = d & "INSERT INTO TblLog (Action,Usr,rKey,Remark) values (N'" & Me.Text & " / Delete',N'" & RegAcNo & "','" & RegKey & "',N'" & cb & " / Amount: " & Tp(dAmt) & "');"
                'If CreateTBL(d) Then
                '    DgvRow.Rows.Remove(DgvRow.CurrentRow)
                '    MsgBox("Delete complete!")
                'End If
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
            'Dim qy_ As String = "InAmt"
            If aid <> "" Then
                With FrmEditInCashAccount
                    If bank > 0 Then
                        'cb = "BANK"
                        'qy_ = "InAmt_b"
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
                    Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/Edit_CustomerIn", jsonToSendnew)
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

            'Dim Sq_ As String = "Select bankName,InAmt,InAmt_b,AID From TblBalance Where rKey = '" & RegKey & "' and IDate = '" & LoginDate &
            '    "' and CashAccount = N'" & LoginCashAccount & "' and (InAmt > 0 or InAmt_b > 0) and Type = '" & GetDoType() & "'"

            'Dim LDate As String = LoginDate.ToString("yyyy-MM-dd")
            'Dim dt As DataTable = Api_DtTable("http://" & ApiUrl & "/api/Cash/loadToday/" & DbName & "/" & RegKey & "/" & LDate & "/" &
            '                                  LoginCashAccount.Replace("/", "^") & "/" & LoginStore.Replace("/", "^"))
            'New
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("LoginDate") = LoginDate.ToString("yyyy-MM-dd")
            jsonObject("LoginCashAccount") = LoginCashAccount
            jsonObject("type") = GetDoType()
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable '= PostJsonToApi_DT("Cash/loadToday_2", jsonToSend)
            Dim api As ApiResult = PostJsonToApi_DT("Cash/loadToday_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            'New End
            With DgvRow
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 4
                    .Columns(0).DataPropertyName = "bankName"
                    .Columns(1).DataPropertyName = "InAmt"
                    .Columns(2).DataPropertyName = "InAmt_b"
                    .Columns(3).DataPropertyName = "AID"
                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(InAmt)", "")
                    Dim r2 As Double = dt.Compute("SUM(InAmt_b)", "")
                    R("bankName") = "Total"
                    R("InAmt") = r1
                    R("InAmt_b") = r2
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
    'Private Sub LoadAmount()
    '    If cboCashBank.Text <> "" Then
    '        'ဒီနေရာပြင်ရန်
    '        'sp_getCashAccountCashBankAmount()
    '        '            Dim Opmz As String = "SELECT    CASE  WHEN ISNULL(Acc.isBank, 0) = 1 THEN Bal.InAmt_B - Bal.OutAmt_B    ELSE Bal.InAmt - Bal.OutAmt END AS blc
    '        'FROM (SELECT SUM(InAmt_B) AS InAmt_B,SUM(OutAmt_B) AS OutAmt_B,SUM(InAmt)  AS InAmt,SUM(OutAmt)  AS OutAmt   FROM TblBalance  WHERE rKey = '" & RegKey & "' 
    '        '      AND CashAccount = N'" & txtCashAccount.Text & "'   AND bankName = N'" & cboCashBank.Text & "') Bal CROSS APPLY (SELECT TOP (1) isBank FROM TblCA_Account
    '        '    WHERE rKey = '" & RegKey & "' AND Account = N'" & cboCashBank.Text & "' AND CA_AID = (SELECT AID  FROM TblCashAccount  WHERE rKey = '" & RegKey & "' 
    '        '              AND CashAccount = N'" & txtCashAccount.Text & "'  AND Store = N'" & LoginStore & "')) Acc;"
    '        Dim getBalance As Double = (From r In CashAccount_Table.AsEnumerable()
    '                                    Where r.Field(Of String)("Account") = cboCashBank.Text
    '                                    Select r.Field(Of Double)("Amt")).FirstOrDefault()
    '        'Dim getBalance As Double = CashAccount_Table.Select(" Account = '" & cboCashBank.Text & "'") ' GetString_to_Double(Opmz)
    '        txtOBalance.Text = Tp(getBalance)
    '    Else
    '        txtOBalance.Text = "0"
    '    End If
    'End Sub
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
        Dim TranAmt As Double = ChangeNumber(txtAmount.Text)
        If TranAmt <= 0 Then
            MsgBox("Invalid amount")
            Exit Sub
        End If

        If CAID = 0 Then
            MsgBox("အမည် ရွေးချယ်ပါ။")
            Exit Sub
        End If
        If TranAmt = 0 Then
            MsgBox("Set the Cash Amount!")
            Exit Sub
        End If
        Dim abt As String = UnUsedRemove(cboAboutTitle.Text)
        Dim rmk As String = UnUsedRemove(txtRemark.Text)

        Dim CustOrDli As String = "CAID"
        If Me.Text = "Deli COD ရငွေ" Then CustOrDli = "DliAID"
        Dim Disc As Double = ChangeNumber(txtDiscount.Text)
        'Dim OutAmt As Double = ChangeNumber(txtCash.Text)
        'Dim q_clm As String = ""
        'Dim q_data As String = ""

        Me.Cursor = Cursors.WaitCursor
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("txtCashAccount") = txtCashAccount.Text
        jsonObjectnew("cboCashBank") = cboCashBank.Text
        jsonObjectnew("Amt") = Amt.ToString
        jsonObjectnew("TranAmt") = TranAmt.ToString
        jsonObjectnew("Disc") = Disc.ToString
        jsonObjectnew("CAID") = CAID.ToString
        jsonObjectnew("abt") = abt
        jsonObjectnew("rmk") = rmk
        jsonObjectnew("MeText") = Me.Text
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("LoginStore") = LoginStore
        jsonObjectnew("RegAcNo") = RegAcNo
        Dim t As String = GetDoType()
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/DoAction", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then

                Dim Dr() As DataRow = ExpenseTitle_Table.Select("Abt = '" & abt & "'  and Type = '" & t & "'")
                If Dr.Length = 0 Then
                    Dim R As DataRow = ExpenseTitle_Table.NewRow
                    R("Abt") = abt
                    R("Type") = t
                    ExpenseTitle_Table.Rows.InsertAt(R, 0)
                End If
                LoadAbt()
                cboCashBank.SelectedIndex = 0
                CAID = 0
                CName = ""
                txtClrs()
                loadToday()
            End If
            MsgBox(responseDictnew("message").ToString)
        End If
        Me.Cursor = Cursors.Arrow
    End Sub
    '        If cboCashBank.Text <> "CASH" Then
    '            q_clm = "InAmt_b"
    '            q_data = "'" & TranAmt & "'"
    '        Else
    '            q_clm = "InAmt,DisAmt"
    '            q_data = "'" & TranAmt & "','" & Disc & "'"
    '        End If
    '        Dim t As String = GetDoType()
    '        Dim sq As String = "INSERT INTO TblBalance (VNo," & q_clm & ",Abt,rKey,Store,bankName,CashAccount,Type,Remark," & CustOrDli & ",Title) values (" &
    '  "N'Customer ဆီမှ'," & q_data & ",N'" & abt & "','" & RegKey & "',N'" & LoginStore & "',N'" & cboCashBank.Text & "',N'" & txtCashAccount.Text &
    '"',N'" & t & "',N'" & rmk & "','" & CAID & "',N'" & Me.Text & "');"
    '        sq = sq & "INSERT INTO TblLog (Action,Usr,rKey,Remark) values (N'" & Me.Text & "',N'" & RegAcNo & "','" & RegKey & "',N'" & cboCashBank.Text & " / Amount: " & Tp(TranAmt) & "');"
    '        If CreateTBL(sq) = True Then
    '            Dim Dr() As DataRow = ExpenseTitle_Table.Select("Abt = '" & abt & "'  and Type = '" & t & "'")
    '            If Dr.Length = 0 Then
    '                Dim R As DataRow = ExpenseTitle_Table.NewRow
    '                R("Abt") = abt
    '                R("Type") = t
    '                ExpenseTitle_Table.Rows.InsertAt(R, 0)
    '            End If
    '            LoadAbt()
    '            cboCashBank.SelectedIndex = 0
    '            CAID = 0
    '            CName = ""
    '            txtClrs()
    '            MsgBox("Save complete!")
    '            loadToday()
    'End If

    Private Function GetDoType() As String
        Dim rtn As String = ""
        Select Case Me.Text
            Case "အကြွေးရငွေ (ငွေပမာဏဖြင့်)"
                rtn = "CInByAmt"
            Case "အကြွေးရငွေ (ဘောက်ချာဖြင့်)"
                rtn = "CInByVou"
            Case "စရံရငွေ"
                rtn = "CInSaYan"
            Case "ရရန်ရှိ (ရ)"
                rtn = "CInYaYanShiYa"
            Case "Deli COD ရငွေ"
                rtn = "CInCODYa"
            Case "ရရန်ရှိစာရင်းသွင်းရန်"
                rtn = "CInYaYanShiNote"
        End Select
        Return rtn
    End Function
    Private Sub LoadAbt()
        Try
            Dim rows() As DataRow = ExpenseTitle_Table.Select("Type = '" & GetDoType() & "'")
            Dim New_Dt As DataTable
            If rows.Length > 0 Then
                New_Dt = rows.CopyToDataTable()
                cboAboutTitle.DataSource = New_Dt
                cboAboutTitle.DisplayMember = "Abt"
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub txtClrs()
        txtCName.Text = ""
        txtAmtIn.Text = ""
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
        If CAID = 0 Then
            MsgBox(lblgpName.Text & " အမည် ရွေးချယ်ပါ။")
            Exit Sub
        End If
        FindByVr()

    End Sub
    Private Sub FindByVr()
        Dim dte1 As String = txtSDate.Value.ToString("yyyy-MM-dd")
        Dim dte2 As String = txtEDate.Value.ToString("yyyy-MM-dd")

        'If txtSCName.Text <> "" Then
        'Dim qy As String = " Where S.rKey = '" & RegKey & "'"
        ''If cboStation.Text <> "" Then
        'qy = qy & " and S.Store = N'" & LoginStore & "'"
        ''End If
        Dim isdli As Boolean = False
        'Dim sq_l As String = " and S.CID ='" & CAID & "'"
        If Me.Text = "Deli COD ရငွေ" Then
            isdli = True

        End If
        'FrmCustomerInPaidByVr.PaidByVoucher(qy & " and S.IDate BETWEEN '" & dte2 & "' AND '" & dte1 & "'" & sq_l, isdli)
        'FrmCustomerInPaidByVr.findString = qy & " and S.IDate BETWEEN '" & dte2 & "' AND '" & dte1 & "'" & sq_l
        FrmCustomerInPaidByVr.sdte = dte2
        FrmCustomerInPaidByVr.edte = dte1

        FrmCustomerInPaidByVr.CID = CAID
        FrmCustomerInPaidByVr.findString = "CustomerIn"
        FrmCustomerInPaidByVr.MeText = Me.Text
        FrmCustomerInPaidByVr.findString_Deli = isdli
        FrmCustomerInPaidByVr.ShowDialog()
        loadToday()
    End Sub

End Class
