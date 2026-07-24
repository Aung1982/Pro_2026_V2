Imports Newtonsoft.Json.Linq

Public Class UC_InternalTransferPaid

    Private Sub FrmCB_CATransfer_Load(sender As Object, e As EventArgs) Handles Me.Load
    End Sub

    Public Sub LoadIni()
        Me.cboToStore.DataSource = Store_Table
        Me.cboToStore.DisplayMember = "Store"
        Me.cboToStore.Text = LoginStore

        Me.cboOAccount.DataSource = If(LoginCashAccount = "Owner Account", CashAccount_Table, GetCashOnlyTable(False))
        Me.cboOAccount.DisplayMember = "Account"
        Me.cboOAccount.Text = "CASH"
    End Sub

    Private Sub cboToStore_TextChanged(sender As Object, e As EventArgs) Handles cboToStore.TextChanged
        If Me.cboToStore.Text <> "" Then
            Dim cTable As DataTable = Get_CashAccountDataTable(Me.cboToStore.Text).Copy
            Dim R2 As DataRow = cTable.NewRow
            R2("CashAccount") = ""
            cTable.Rows.InsertAt(R2, 0)
            Me.txtToCAccount.DataSource = cTable
            Me.txtToCAccount.DisplayMember = "CashAccount"
        Else
            Me.txtToCAccount.DataSource = Nothing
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
                txtToAccount.DataSource = GetCashOnlyTable(True).Copy
                txtToAccount.DisplayMember = "Account"
                txtToAccount.Text = "CASH"
            End If

        Else
            txtToAccount.DataSource = Nothing
        End If
    End Sub

    Public Sub DoAction()
        If String.IsNullOrWhiteSpace(FrmCashOut._activeCashOutCode) Then
            MessageBox.Show("ထွက်ငွေအမျိုးအစား အရင်ရွေးပါ။", "Cash Out", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        If Me.cboOAccount.Text = "" Then
            MsgBox("invalid account!")
            Exit Sub
        End If
        If Me.cboToStore.Text = "" Then
            MsgBox("ဆိုင်/ဆိုင်ခွဲ ရွေးချယ်ပါ!")
            Exit Sub
        End If
        If Me.txtToCAccount.Text = "" Then
            MsgBox("invalid လက်ခံ Cash Account!")
            Exit Sub
        End If
        If Me.txtToAccount.Text = "" Then
            MsgBox("invalid လက်ခံ Account!")
            Exit Sub
        End If
        Dim TranAmt As Double = ChangeNumber(Me.txtTranAmount.Text)
        If TranAmt <= 0 Then
            MsgBox("Invalid amount")
            Exit Sub
        End If
        Dim rmk As String = UnUsedRemove(Me.txtRemark.Text)
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("txtOCAccount") = LoginCashAccount
        jsonObjectnew("cboOAccount") = Me.cboOAccount.Text
        jsonObjectnew("txtToAccount") = Me.txtToCAccount.Text
        jsonObjectnew("txtToCAccount") = Me.txtToAccount.Text
        jsonObjectnew("TranAmt") = TranAmt.ToString
        jsonObjectnew("ToStore") = Me.cboToStore.Text
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("LoginStore") = LoginStore
        jsonObjectnew("RegAcNo") = RegAcNo
        jsonObjectnew("txtRemark") = rmk
        Me.Cursor = Cursors.WaitCursor
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/FrmCB_CATransfer_DoAction", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                Me.cboOAccount.SelectedIndex = 0
                Me.txtToCAccount.SelectedIndex = 0
                Me.txtToAccount.SelectedIndex = 0
                Me.txtTranAmount.Text = ""
            End If
            MsgBox(responseDictnew("message").ToString)
        End If
        Me.Cursor = Cursors.Arrow
    End Sub

End Class
