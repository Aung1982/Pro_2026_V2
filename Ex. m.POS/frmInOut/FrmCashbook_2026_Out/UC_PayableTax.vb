'Public Class UC_PayableTax
Imports Newtonsoft.Json.Linq

Public Class UC_PayableTax


    Private Sub FrmPersonalDrawing_Load(sender As Object, e As EventArgs) Handles Me.Load

    End Sub
    Public Sub LoadIni()
        txtClrs()
        cboCashBank.DataSource = If(LoginCashAccount = "Owner Account", CashAccount_Table, GetCashOnlyTable(False))
        cboCashBank.DisplayMember = "Account"
        cboCashBank.Text = "CASH"

        GetPayeAbleTax()

        LoadAbt()
    End Sub
    Private Async Sub GetPayeAbleTax()
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            Dim jsonToSend As String = jsonObject.ToString()
            Dim v1 As Double = 0
            Dim api As ApiResult = Await PostJsonToApi_DT("Cash/FrmTaxPaidForTaxAmount", jsonToSend)
            If api.Success Then
                v1 = api.val_1
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            txtTaxAmount.Text = Tp(v1)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub


    Public Sub DoAction()
        If String.IsNullOrWhiteSpace(FrmCashOut._activeCashOutCode) Then
            MessageBox.Show("ထွက်ငွေအမျိုးအစား အရင်ရွေးပါ။", "Cash Out", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        If cboCashBank.Text = "" Then
            MsgBox("invalid account!")
            Exit Sub
        End If

        Dim PaidAmt As Double = ChangeNumber(txtCashAmount.Text)
        If PaidAmt <= 0 Then
            MsgBox("Invalid amount")
            Exit Sub
        End If
        Dim abt As String = UnUsedRemove(cboAboutTitle.Text)
        Dim rmk As String = UnUsedRemove(txtRemark.Text)

        Dim jsonObjectnew As New JObject()
        jsonObjectnew("txtCashAccount") = LoginCashAccount
        jsonObjectnew("cboCashBank") = cboCashBank.Text
        jsonObjectnew("PaidAmt") = PaidAmt.ToString
        jsonObjectnew("abt") = abt
        jsonObjectnew("rmk") = rmk
        'jsonObjectnew("MeText") = Me.Text
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("LoginStore") = LoginStore
        jsonObjectnew("RegAcNo") = RegAcNo
        jsonObjectnew("LoginDate") = LoginDate
        jsonObjectnew("Type") = FrmCashOut._activeCashOutCode '"OthOutPayForTax"
        Me.Cursor = Cursors.WaitCursor
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/FrmOtherOut_ForTax", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                Dim t As String = FrmCashOut._activeCashOutCode ' "OthOutPayForTax" 
                Dim Dr() As DataRow = ExpenseTitle_Table.Select("Abt = '" & abt & "'  and Type = '" & t & "'")
                If Dr.Length = 0 Then
                    Dim R As DataRow = ExpenseTitle_Table.NewRow
                    R("Abt") = abt
                    R("Type") = t
                    ExpenseTitle_Table.Rows.InsertAt(R, 0)
                End If
                LoadAbt()
                cboCashBank.SelectedIndex = 0
                txtClrs()
            End If
            MsgBox(responseDictnew("message").ToString)
        End If
        Me.Cursor = Cursors.Arrow
    End Sub

    Private Sub LoadAbt()
        Dim ftr As String = "Type = '" + FrmCashOut._activeCashOutCode + "'"
        Dim rows() As DataRow = ExpenseTitle_Table.Select(ftr)
        Dim New_Dt As DataTable
        If rows.Length > 0 Then
            New_Dt = rows.CopyToDataTable()
            cboAboutTitle.DataSource = New_Dt
            cboAboutTitle.DisplayMember = "Abt"
        End If
    End Sub
    Private Sub txtClrs()
        txtRemark.Text = ""
        txtTaxAmount.Text = ""
        cboAboutTitle.Text = ""
        cboCashBank.SelectedIndex = 0
        txtCashAmount.Text = ""
    End Sub
    Private Sub txtTaxAmount_KeyDown(sender As Object, e As KeyEventArgs) Handles txtTaxAmount.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                DoAction()
        End Select
    End Sub

End Class


