Imports System.Data.Entity.Core.Common.EntitySql
Imports System.Data.SqlClient
Imports Newtonsoft.Json.Linq

Public Class FrmCB_CATransfer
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

    Private Sub FrmCB_CATransfer_Load(sender As Object, e As EventArgs) Handles Me.Load
        Me.Cursor = Cursors.WaitCursor
        txtOCAccount.Text = LoginCashAccount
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
            MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
            'Exit Sub
        End If
        cboOAccount.DataSource = CashAccount_Table
        cboOAccount.DisplayMember = "Account"
        Dim cTable As DataTable = Get_CashAccountDataTable("")
        Dim R2 As DataRow = cTable.NewRow
        R2("CashAccount") = ""
        cTable.Rows.InsertAt(R2, 0)
        txtToCAccount.DataSource = cTable
        txtToCAccount.DisplayMember = "CashAccount"

        DgvDesign2(DgvRow)
        loadToday()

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

    Private Sub LoadAmount()
        If cboOAccount.Text <> "" Then
            Dim getBalance As Double = (From r In CashAccount_Table.AsEnumerable()
                                        Where r.Field(Of String)("Account") = cboOAccount.Text
                                        Select r.Field(Of Double)("Amt")).FirstOrDefault()
            txtOBalance.Text = Tp(getBalance)
        Else
            txtOBalance.Text = "0"
        End If
    End Sub
    '            Dim Opmz As String = "SELECT    CASE  WHEN ISNULL(Acc.isBank, 0) = 1 THEN Bal.InAmt_B - Bal.OutAmt_B    ELSE Bal.InAmt - Bal.OutAmt END AS blc
    'FROM (SELECT SUM(InAmt_B) AS InAmt_B,SUM(OutAmt_B) AS OutAmt_B,SUM(InAmt)  AS InAmt,SUM(OutAmt)  AS OutAmt   FROM TblBalance  WHERE rKey = '" & RegKey & "' 
    '      AND CashAccount = N'" & txtOCAccount.Text & "'   AND bankName = N'" & cboOAccount.Text & "') Bal CROSS APPLY (SELECT TOP (1) isBank FROM TblCA_Account
    '    WHERE rKey = '" & RegKey & "' AND Account = N'" & cboOAccount.Text & "' AND CA_AID = (SELECT AID  FROM TblCashAccount  WHERE rKey = '" & RegKey & "' 
    '              AND CashAccount = N'" & txtOCAccount.Text & "'  AND Store = N'" & LoginStore & "')) Acc;"
    '            Dim getBalance As Double = GetString_to_Double(Opmz)
    Private Sub cboOAccount_DropDownClosed(sender As Object, e As EventArgs) Handles cboOAccount.DropDownClosed
        If cboOAccount.Text <> "" Then
            Dim getBalance As Double = (From r In CashAccount_Table.AsEnumerable()
                                        Where r.Field(Of String)("Account") = cboOAccount.Text
                                        Select r.Field(Of Double)("Amt")).FirstOrDefault()
            txtOBalance.Text = Tp(getBalance)
        Else
            txtOBalance.Text = "0"
        End If
    End Sub

    Private Sub txtToCAccount_DropDownClosed(sender As Object, e As EventArgs) Handles txtToCAccount.DropDownClosed
        If txtToCAccount.Text <> "" Then
            Dim bTable As DataTable = Get_BankCADataTable(1, txtToCAccount.Text, True)
            Dim R As DataRow = bTable.NewRow
            R("Account") = ""
            bTable.Rows.InsertAt(R, 0)

            txtToAccount.DataSource = bTable
            txtToAccount.DisplayMember = "Account"
        Else
            txtToAccount.DataSource = Nothing
        End If
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If txtOCAccount.Text = "" Then
            MsgBox("invalid your cash account!")
            Exit Sub
        End If
        If cboOAccount.Text = "" Then
            MsgBox("invalid account!")
            Exit Sub
        End If
        Dim Amt As Double = ChangeNumber(txtOBalance.Text)
        If Amt <= 0 Then
            MsgBox("ငွေမလုံလောက်ပါ။")
            Exit Sub
        End If
        If txtToCAccount.Text = "" Then
            MsgBox("invalid လက်ခံ Cash Account!")
            Exit Sub
        End If
        If txtToAccount.Text = "" Then
            MsgBox("invalid လက်ခံ Account!")
            Exit Sub
        End If
        Dim TranAmt As Double = ChangeNumber(txtTranAmount.Text)
        If TranAmt <= 0 Then
            MsgBox("Invalid amount")
            Exit Sub
        End If
        If Amt < TranAmt Then
            MsgBox("လက်ကျန်ငွေ Amount ထက် လွဲငွေက များနေပါသည်")
            Exit Sub
        End If

        Dim jsonObjectnew As New JObject()
        jsonObjectnew("txtOCAccount") = txtOCAccount.Text
        jsonObjectnew("cboOAccount") = cboOAccount.Text
        jsonObjectnew("txtToAccount") = txtToCAccount.Text
        jsonObjectnew("Amt") = Amt.ToString
        jsonObjectnew("txtToCAccount") = txtToAccount.Text
        jsonObjectnew("TranAmt") = TranAmt.ToString

        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("LoginStore") = LoginStore
        jsonObjectnew("RegAcNo") = RegAcNo
        Me.Cursor = Cursors.WaitCursor
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/FrmCB_CATransfer_DoAction", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                cboOAccount.SelectedIndex = 0
                txtToCAccount.SelectedIndex = 0
                txtToAccount.SelectedIndex = 0
                txtOBalance.Text = ""
                txtTranAmount.Text = ""
                'MsgBox("Transfer complete!")
                loadToday()
            End If
            MsgBox(responseDictnew("message").ToString)
        End If
        Me.Cursor = Cursors.Arrow
    End Sub

    '       Dim abt1 As String = "To: CA. " & txtToCAccount.Text & ", CASH/BANK: " & txtToAccount.Text & "."
    '       Dim abt2 As String = "From: CA. " & txtOCAccount.Text & ", CASH/BANK: " & cboOAccount.Text '& " -> to: CA. " & txtToCAccount.Text & ", " & txtToAccount.Text & "."

    '       Dim qy_ As String = "OutAmt"
    '       Dim qy_in As String = "InAmt"
    '       If cboOAccount.Text <> "CASH" Then
    '           qy_ = "OutAmt_b"
    '           qy_in = "InAmt_b"
    '       End If
    '       'TIn
    '       Dim sq As String = "INSERT INTO TblBalance (VNo," & qy_ & ",Abt,rKey,Store,bankName,CashAccount,Type) values (" &
    '"N'လုပ်ငန်းငွေလွှဲ','" & TranAmt & "',N'" & abt1 & "','" & RegKey & "',N'" & LoginStore & "',N'" & cboOAccount.Text & "',N'" & txtOCAccount.Text & "','TrOut');"
    '       'TOt
    '       sq = sq & "INSERT INTO TblBalance (VNo," & qy_in & ",Abt,rKey,Store,bankName,CashAccount,Type) values (" &
    '"N'လုပ်ငန်းငွေလက်ခံ','" & TranAmt & "',N'" & abt2 & "','" & RegKey & "',N'" & LoginStore & "',N'" & txtToCAccount.Text & "',N'" & txtToAccount.Text & "','TrIn');"
    '       If CreateTBL(sq) = True Then
    '           cboOAccount.SelectedIndex = 0
    '           txtToCAccount.SelectedIndex = 0
    '           txtToAccount.SelectedIndex = 0
    '           txtOBalance.Text = ""
    '           txtTranAmount.Text = ""
    '           MsgBox("Transfer complete!")
    '           loadToday()
    '       End If

    Private Sub loadToday()
        Try
            'Dim Sq_ As String = "Select bankName,OutAmt,OutAmt_b From TblBalance Where rKey = '" & RegKey & "' and IDate = '" & LoginDate &
            '    "' and CashAccount = N'" & LoginCashAccount & "' and (OutAmt > 0 or OutAmt_b > 0) and (Type = 'TrOut')" 'Type = 'TrIn' or 
            'Dim da As SqlDataAdapter
            'Dim ds As New DataSet
            'da = New SqlDataAdapter(Sq_, conn)
            'da.Fill(ds, "E")
            Dim LDate As String = LoginDate.ToString("yyyy-MM-dd")
            'Dim dt As DataTable = Api_DtTable("http://" & ApiUrl & "/api/Cash/FrmCB_CATransfer_loadToday/" & DbName & "/" & RegKey & "/" & LDate & "/" & LoginCashAccount.Replace("/", "^"))

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("LoginDate") = LDate
            jsonObject("LoginCashAccount") = LoginCashAccount
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Cash/FrmCB_CATransfer_loadToday_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            With DgvRow
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 3
                    .Columns(0).DataPropertyName = "bankName"
                    .Columns(1).DataPropertyName = "OutAmt"
                    .Columns(2).DataPropertyName = "OutAmt_b"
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
            Me.Cursor = Cursors.Arrow
            MsgBox("message: " & ex.Message)
        End Try
    End Sub
End Class