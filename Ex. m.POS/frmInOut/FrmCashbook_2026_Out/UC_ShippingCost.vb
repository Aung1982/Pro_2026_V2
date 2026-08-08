Imports Newtonsoft.Json.Linq

Public Class UC_ShippingCost

    Private Sub FrmPersonalDrawing_Load(sender As Object, e As EventArgs) Handles Me.Load
    End Sub
    Public Sub LoadIni()
        Me.cboCashBank.DataSource = If(LoginCashAccount = "Owner Account", CashAccount_Table, GetCashOnlyTable(False))
        Me.cboCashBank.DisplayMember = "Account"
        Me.cboCashBank.Text = "CASH"

        'LoadAbt()
    End Sub
    Public Sub DoAction()
        If String.IsNullOrWhiteSpace(FrmCashOut._activeCashOutCode) Then
            MessageBox.Show("ထွက်ငွေအမျိုးအစား အရင်ရွေးပါ။", "Cash Out", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        If Me.cboCashBank.Text = "" Then
            MsgBox("invalid account!")
            Exit Sub
        End If

        Dim TranAmt As Double = ChangeNumber(Me.txtAmount.Text)
        If TranAmt <= 0 Then
            MsgBox("Invalid amount")
            Exit Sub
        End If
        Dim isShippingCost As Integer = 0
        If RadShippingCost.Checked Then isShippingCost = 1
        Dim Name_ As String = UnUsedRemove(Me.txtName.Text)
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("SC_Name") = Name_
        jsonObjectnew("isShippingCost") = isShippingCost
        jsonObjectnew("txtCashAccount") = LoginCashAccount
        jsonObjectnew("cboCashBank") = Me.cboCashBank.Text
        jsonObjectnew("TranAmt") = TranAmt.ToString
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("LoginStore") = LoginStore
        jsonObjectnew("RegAcNo") = RegAcNo
        'SC_Name,isShippingCost,txtCashAccount,cboCashBank,TranAmt,RegKey,LoginStore,RegAcNo
        Me.Cursor = Cursors.WaitCursor
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/DoAction_ShippingCost", jsonToSendnew) 'VNo,isShippingCost
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then

                Me.cboCashBank.SelectedIndex = 0
                txtClrs()
            End If
            MsgBox(responseDictnew("message").ToString)
        End If
        Me.Cursor = Cursors.Arrow
    End Sub

    'Private Sub LoadAbt()
    '    Dim rows() As DataRow = ExpenseTitle_Table.Select("Type = '" & FrmCashOut._activeCashOutCode & "'")
    '    Dim New_Dt As DataTable
    '    If rows.Length > 0 Then
    '        New_Dt = rows.CopyToDataTable()
    '        Me.cboAbout.DataSource = New_Dt
    '        Me.cboAbout.DisplayMember = "Abt"
    '    End If
    'End Sub

    Private Sub txtClrs()
        Me.txtName.Text = ""
        Me.txtAmount.Text = ""

        Me.cboCashBank.SelectedIndex = 0
    End Sub
    Private Sub txtAmount_KeyDown(sender As Object, e As KeyEventArgs) Handles txtAmount.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                DoAction()
        End Select
    End Sub

End Class


