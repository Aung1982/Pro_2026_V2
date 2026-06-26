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

        cboToStore.DataSource = Store_Table
        cboToStore.DisplayMember = "Store"
        cboToStore.Text = LoginStore

        cboOAccount.DataSource = If(LoginCashAccount = "Owner Account", CashAccount_Table, GetCashOnlyTable(False))
        cboOAccount.DisplayMember = "Account"
        cboOAccount.Text = "CASH"
        'cboOAccount.DataSource = CashAccount_Table
        'cboOAccount.DisplayMember = "Account"
        DgvDesign2(DgvRow)
        'loadToday()

        If x_VrInPoint = True Then
            DgvRow.Columns(1).DefaultCellStyle.Format = "N2"
            DgvRow.Columns(2).DefaultCellStyle.Format = "N2"
        Else
            DgvRow.Columns(1).DefaultCellStyle.Format = "N0"
            DgvRow.Columns(2).DefaultCellStyle.Format = "N0"
        End If
        Me.ControlBox = False
    End Sub

    Private Sub cboToStore_TextChanged(sender As Object, e As EventArgs) Handles cboToStore.TextChanged
        If cboToStore.Text <> "" Then
            Dim cTable As DataTable = Get_CashAccountDataTable(cboToStore.Text).Copy
            Dim R2 As DataRow = cTable.NewRow
            R2("CashAccount") = ""
            cTable.Rows.InsertAt(R2, 0)
            txtToCAccount.DataSource = cTable
            txtToCAccount.DisplayMember = "CashAccount"
        Else
            txtToCAccount.DataSource = Nothing
        End If
    End Sub

    Private Sub txtToCAccount_DropDownClosed(sender As Object, e As EventArgs) Handles txtToCAccount.DropDownClosed
        If txtToCAccount.Text <> "" Then
            If txtToCAccount.Text = "Owner Account" Then

                Dim bTable As DataTable = Get_BankCADataTable(1, txtToCAccount.Text, True).Clone
                Dim rows As DataRow() = bTable.Select(" Account = 'CASH'")
                If rows.Count = 0 Then
                    Dim ca As DataRow = bTable.NewRow
                    ca("Account") = "CASH"
                    bTable.Rows.InsertAt(ca, 0)
                End If

                Dim R As DataRow = bTable.NewRow
                R("Account") = ""
                bTable.Rows.InsertAt(R, 0)

                txtToAccount.DataSource = bTable
                txtToAccount.DisplayMember = "Account"
            Else
                txtToAccount.DataSource = GetCashOnlyTable(True).Copy ' If(LoginCashAccount = "Owner Account", CashAccount_Table, )
                txtToAccount.DisplayMember = "Account"
                txtToAccount.Text = "CASH"
            End If

        Else
            txtToAccount.DataSource = Nothing
        End If
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If cboOAccount.Text = "" Then
            MsgBox("invalid account!")
            Exit Sub
        End If
        If cboToStore.Text = "" Then
            MsgBox("ဆိုင်/ဆိုင်ခွဲ ရွေးချယ်ပါ!")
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
        Dim rmk As String = UnUsedRemove(txtRemark.Text)
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("txtOCAccount") = LoginCashAccount
        jsonObjectnew("cboOAccount") = cboOAccount.Text
        jsonObjectnew("txtToAccount") = txtToCAccount.Text
        jsonObjectnew("txtToCAccount") = txtToAccount.Text
        jsonObjectnew("TranAmt") = TranAmt.ToString
        jsonObjectnew("ToStore") = cboToStore.Text
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("LoginStore") = LoginStore
        jsonObjectnew("RegAcNo") = RegAcNo
        jsonObjectnew("txtRemark") = rmk
        Me.Cursor = Cursors.WaitCursor
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/FrmCB_CATransfer_DoAction", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                cboOAccount.SelectedIndex = 0
                txtToCAccount.SelectedIndex = 0
                txtToAccount.SelectedIndex = 0
                txtTranAmount.Text = ""
                'loadToday()
            End If
            MsgBox(responseDictnew("message").ToString)
        End If
        Me.Cursor = Cursors.Arrow
    End Sub

    Private Async Sub loadToday()
        Try
            Dim LDate As String = LoginDate.ToString("yyyy-MM-dd")
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("LoginDate") = LDate
            jsonObject("LoginCashAccount") = LoginCashAccount
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = Await PostJsonToApi_DT("Cash/FrmCB_CATransfer_loadToday_2", jsonToSend)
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

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub
End Class
'Imports System.Data.Entity.Core.Common.EntitySql
'Imports System.Data.SqlClient
'Imports Newtonsoft.Json.Linq

'Public Class FrmCB_CATransfer
'    Private Sub DgvDesign2(ByVal dgv As DataGridView)
'        With dgv
'            .BorderStyle = BorderStyle.None
'            .DefaultCellStyle.Font = Ft11
'            .ColumnHeadersDefaultCellStyle.Font = Ft11
'            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(102, 102, 102)
'            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(102, 102, 102)
'            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(102, 102, 102)
'            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White
'            .AlternatingRowsDefaultCellStyle.BackColor = Color.White ' Color.WhiteSmoke

'            .GridColor = Color.FromArgb(218, 218, 218)
'            .DefaultCellStyle.BackColor = Color.White ' Color.FromArgb(218, 218, 218)
'            .DefaultCellStyle.ForeColor = Color.Black
'            .DefaultCellStyle.SelectionBackColor = Color.WhiteSmoke ' Color.White ' Color.FromArgb(212, 228, 243)
'            .DefaultCellStyle.SelectionForeColor = Color.Black
'        End With
'    End Sub

'    Private Sub FrmCB_CATransfer_Load(sender As Object, e As EventArgs) Handles Me.Load

'        cboToStore.DataSource = Store_TableForTransfer ' Store_Table
'        cboToStore.DisplayMember = "Store"
'        cboToStore.Text = LoginStore

'        cboOAccount.DataSource = If(LoginCashAccount = "Owner Account", CashAccount_Table, GetCashOnlyTable(False))
'        cboOAccount.DisplayMember = "Account"
'        cboOAccount.Text = "CASH"
'        'cboOAccount.DataSource = CashAccount_Table
'        'cboOAccount.DisplayMember = "Account"
'        DgvDesign2(DgvRow)
'        'loadToday()

'        If x_VrInPoint = True Then
'            DgvRow.Columns(1).DefaultCellStyle.Format = "N2"
'            DgvRow.Columns(2).DefaultCellStyle.Format = "N2"
'        Else
'            DgvRow.Columns(1).DefaultCellStyle.Format = "N0"
'            DgvRow.Columns(2).DefaultCellStyle.Format = "N0"
'        End If
'        Me.ControlBox = False
'    End Sub

'    Private Sub cboToStore_TextChanged(sender As Object, e As EventArgs) Handles cboToStore.TextChanged
'        If cboToStore.Text <> "" Then
'            Dim cTable As DataTable = Get_CashAccountDataTable_M_Transfer(cboToStore.Text).Copy
'            Dim R2 As DataRow = cTable.NewRow
'            R2("CashAccount") = ""
'            cTable.Rows.InsertAt(R2, 0)
'            txtToCAccount.DataSource = cTable
'            txtToCAccount.DisplayMember = "CashAccount"
'        Else
'            txtToCAccount.DataSource = Nothing
'        End If
'    End Sub

'    Private Sub txtToCAccount_DropDownClosed(sender As Object, e As EventArgs) Handles txtToCAccount.DropDownClosed
'        If txtToCAccount.Text <> "" Then
'            If txtToCAccount.Text = "Owner Account" Then

'                Dim bTable As DataTable = Get_BankCADataTable(1, txtToCAccount.Text, True).Clone
'                Dim rows As DataRow() = bTable.Select(" Account = 'CASH'")
'                If rows.Count = 0 Then
'                    Dim ca As DataRow = bTable.NewRow
'                    ca("Account") = "CASH"
'                    bTable.Rows.InsertAt(ca, 0)
'                End If

'                Dim R As DataRow = bTable.NewRow
'                R("Account") = ""
'                bTable.Rows.InsertAt(R, 0)

'                txtToAccount.DataSource = bTable
'                txtToAccount.DisplayMember = "Account"
'            Else
'                txtToAccount.DataSource = GetCashOnlyTable(True).Copy ' If(LoginCashAccount = "Owner Account", CashAccount_Table, )
'                txtToAccount.DisplayMember = "Account"
'                txtToAccount.Text = "CASH"
'            End If

'        Else
'            txtToAccount.DataSource = Nothing
'        End If
'    End Sub

'    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button1.Click
'        If cboOAccount.Text = "" Then
'            MsgBox("invalid account!")
'            Exit Sub
'        End If
'        If cboToStore.Text = "" Then
'            MsgBox("ဆိုင်/ဆိုင်ခွဲ ရွေးချယ်ပါ!")
'            Exit Sub
'        End If
'        If txtToCAccount.Text = "" Then
'            MsgBox("invalid လက်ခံ Cash Account!")
'            Exit Sub
'        End If
'        If txtToAccount.Text = "" Then
'            MsgBox("invalid လက်ခံ Account!")
'            Exit Sub
'        End If
'        Dim TranAmt As Double = ChangeNumber(txtTranAmount.Text)
'        If TranAmt <= 0 Then
'            MsgBox("Invalid amount")
'            Exit Sub
'        End If
'        txtRemark.Text = UnUsedRemove(txtRemark.Text)
'        Dim jsonObjectnew As New JObject()
'        jsonObjectnew("txtOCAccount") = LoginCashAccount
'        jsonObjectnew("cboOAccount") = cboOAccount.Text
'        jsonObjectnew("txtToAccount") = txtToCAccount.Text
'        jsonObjectnew("txtToCAccount") = txtToAccount.Text
'        jsonObjectnew("TranAmt") = TranAmt.ToString
'        jsonObjectnew("ToStore") = cboToStore.Text
'        jsonObjectnew("RegKey") = RegKey
'        jsonObjectnew("LoginStore") = LoginStore
'        jsonObjectnew("RegAcNo") = RegAcNo
'        jsonObjectnew("txtRemark") = txtRemark.Text
'        Me.Cursor = Cursors.WaitCursor
'        Dim jsonToSendnew As String = jsonObjectnew.ToString()
'        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/FrmCB_CATransfer_DoAction", jsonToSendnew)
'        If responseDictnew.ContainsKey("message") Then
'            If responseDictnew("std") = 0 Then
'                cboOAccount.SelectedIndex = 0
'                txtToCAccount.SelectedIndex = 0
'                txtToAccount.SelectedIndex = 0
'                txtTranAmount.Text = ""
'                'loadToday()
'            End If
'            MsgBox(responseDictnew("message").ToString)
'        End If
'        Me.Cursor = Cursors.Arrow
'    End Sub

'    Private Async Sub loadToday()
'        Try
'            Dim LDate As String = LoginDate.ToString("yyyy-MM-dd")
'            Dim jsonObject As New JObject()
'            jsonObject("RegKey") = RegKey
'            jsonObject("LoginDate") = LDate
'            jsonObject("LoginCashAccount") = LoginCashAccount
'            Dim jsonToSend As String = jsonObject.ToString()
'            Dim dt As DataTable
'            Dim api As ApiResult = Await PostJsonToApi_DT("Cash/FrmCB_CATransfer_loadToday_2", jsonToSend)
'            If api.Success Then
'                dt = api.Table
'            Else
'                MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
'                Exit Sub
'            End If

'            With DgvRow
'                .DataSource = Nothing
'                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
'                    .AutoGenerateColumns = False
'                    .ColumnCount = 3
'                    .Columns(0).DataPropertyName = "bankName"
'                    .Columns(1).DataPropertyName = "OutAmt"
'                    .Columns(2).DataPropertyName = "OutAmt_b"
'                    Dim R As DataRow = dt.NewRow
'                    Dim r1 As Double = dt.Compute("SUM(OutAmt)", "")
'                    Dim r2 As Double = dt.Compute("SUM(OutAmt_b)", "")
'                    R("bankName") = "Total"
'                    R("OutAmt") = r1
'                    R("OutAmt_b") = r2
'                    dt.Rows.Add(R)
'                    .DataSource = dt

'                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
'                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
'                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
'                End If
'            End With

'        Catch ex As Exception
'            Me.Cursor = Cursors.Arrow
'            MsgBox("message: " & ex.Message)
'        End Try
'    End Sub

'    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
'        Me.Close()
'    End Sub


'End Class