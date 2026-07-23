Imports Newtonsoft.Json.Linq

Public Class UC_CapitalIn

    Private Sub FrmCB_CATransfer_Load(sender As Object, e As EventArgs) Handles Me.Load

    End Sub

    Public Sub LoadIni()
        Dim cTable As DataTable = Get_CashAccountDataTable("")
        Dim R2 As DataRow = cTable.NewRow
        R2("CashAccount") = ""
        cTable.Rows.InsertAt(R2, 0)
        Me.cboCashAccount.DataSource = cTable
        Me.cboCashAccount.DisplayMember = "CashAccount"
    End Sub
    Private Sub txtToCAccount_DropDownClosed(sender As Object, e As EventArgs) Handles cboCashAccount.DropDownClosed
        If Me.cboCashAccount.Text <> "" Then
            Dim bTable As DataTable = Get_BankCADataTable(1, Me.cboCashAccount.Text, True)
            Dim R As DataRow = bTable.NewRow
            R("Account") = ""
            bTable.Rows.InsertAt(R, 0)

            Me.cboAccount.DataSource = bTable
            Me.cboAccount.DisplayMember = "Account"
        Else
            Me.cboAccount.DataSource = Nothing
        End If
    End Sub

    Public Sub DoAction()
        If String.IsNullOrWhiteSpace(FrmCashIn._activeCashInCode) Then
            MessageBox.Show("ငွေအဝင်အမျိုးအစား အရင်ရွေးပါ။", "Cash In", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        If Me.cboCashAccount.Text = "" Then
            MsgBox("invalid လက်ခံ Cash Account!")
            Exit Sub
        End If
        If Me.cboAccount.Text = "" Then
            MsgBox("invalid လက်ခံ Account!")
            Exit Sub
        End If
        Dim TranAmt As Double = ChangeNumber(Me.txtTranAmount.Text)
        If TranAmt <= 0 Then
            MsgBox("Invalid amount")
            Exit Sub
        End If
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("cboCashAccount") = Me.cboCashAccount.Text
        jsonObjectnew("cboAccount") = Me.cboAccount.Text
        jsonObjectnew("Amount") = TranAmt.ToString
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("LoginStore") = LoginStore
        jsonObjectnew("RegAcNo") = RegAcNo
        Me.Cursor = Cursors.WaitCursor
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/Capital_In_DoAction", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                Me.cboCashAccount.SelectedIndex = 0
                Me.cboAccount.SelectedIndex = 0
                txtTranAmount.Text = ""

            End If
            MsgBox(responseDictnew("message").ToString)
        End If
        Me.Cursor = Cursors.Arrow
    End Sub
End Class
