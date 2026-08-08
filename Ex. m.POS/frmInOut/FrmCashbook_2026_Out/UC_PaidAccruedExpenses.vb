Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq

Public Class UC_PaidAccruedExpenses
    Public OAID As Integer


    Private Sub FrmPersonalDrawing_Load(sender As Object, e As EventArgs) Handles Me.Load

    End Sub
    Public Sub LoadIni()
        LoadCustCatg()
        btnCustomer.BackColor = Color.FromArgb(26, 92, 107)
        btnCustomer.ForeColor = Color.White

        OAID = 0
        'If GetDoType_Cust() = "YaYanShiIncome" Then
        If FrmCashOut._activeCashOutCode = "YaYanShiIncome" Then
            cboCashBank.DataSource = If(LoginCashAccount = "Owner Account", CashAccount_Table, GetCashOnlyTable(True))
        Else
            cboCashBank.DataSource = If(LoginCashAccount = "Owner Account", CashAccount_Table, GetCashOnlyTable(False))
        End If
        cboCashBank.DisplayMember = "Account"
        cboCashBank.Text = "CASH"

        LoadAbt()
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

        If OAID = 0 Then
            MsgBox("အမည် ရွေးချယ်ပါ။")
            Exit Sub
        End If
        Dim PaidAmt As Double = ChangeNumber(txtPaid.Text)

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
        jsonObjectnew("OAID") = OAID.ToString
        jsonObjectnew("abt") = abt
        jsonObjectnew("rmk") = rmk
        'jsonObjectnew("MeText") = Me.Text
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("LoginStore") = LoginStore
        jsonObjectnew("RegAcNo") = RegAcNo
        jsonObjectnew("LoginDate") = LoginDate
        jsonObjectnew("Type") = FrmCashOut._activeCashOutCode 'GetDoType()
        Me.Cursor = Cursors.WaitCursor
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/FrmPayYanShiPaid", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                Dim t As String = FrmCashOut._activeCashOutCode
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
        Dim rows() As DataRow = ExpenseTitle_Table.Select("Type = '" & FrmCashOut._activeCashOutCode & "'")
        Dim New_Dt As DataTable
        If rows.Length > 0 Then
            New_Dt = rows.CopyToDataTable()
            cboAboutTitle.DataSource = New_Dt
            cboAboutTitle.DisplayMember = "Abt"
        End If
    End Sub
    Private Sub txtClrs()
        OAID = 0
        txtSCName.Text = ""
        txtRemark.Text = ""
        txtPaid.Text = ""
        cboAboutTitle.Text = ""
        cboCashBank.SelectedIndex = 0
    End Sub
    Private Sub txtAmount_KeyDown(sender As Object, e As KeyEventArgs) Handles txtPaid.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                DoAction()
        End Select
    End Sub

    Private Sub btnStore_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        FrmOtherUserList.type = FrmCashOut._activeCashOutCode
        OAID = 0
        FrmOtherUserAdd.ShowDialog()
        LoadCustCatg()
    End Sub
    Private Sub LoadCustCatg()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select CName From TblOProfile Where Type = '" & FrmCashIn._activeCashInCode & "'", con_off)
        da.Fill(ds, "A")
        Dim R As DataRow = ds.Tables("A").NewRow
        R("CName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        Me.txtSCName.DataSource = ds.Tables("A")
        Me.txtSCName.DisplayMember = "CName"
    End Sub
    Private Sub txtSCName_TextChanged(sender As Object, e As EventArgs) Handles txtSCName.TextChanged
        If txtSCName.Text <> "" Then
            OAID = GetString_to_ID_off("Select AID From TblOProfile Where CName = '" & txtSCName.Text & "' and Type = '" & FrmCashOut._activeCashOutCode & "'")
        Else
            OAID = 0
        End If
    End Sub
    'Private Function GetDoType() As String
    '    Dim rtn As String = ""
    '    Select Case Me.Text
    '        Case "ရရန်ရှိဝင်ငွေရ (Received Accrued Income)"
    '            rtn = "OthInYaYanShiIncome"
    '        Case "ပေးရန်ရှိအသုံးစရိတ်ပေး (Paid Accrued Expenses)"
    '            rtn = "OthOutPayYanShiExpense"
    '    End Select
    '    Return rtn
    'End Function
    'Private Function GetDoType_Cust() As String
    '    Dim rtn As String = ""
    '    Select Case Me.Text
    '        Case "ရရန်ရှိဝင်ငွေရ (Received Accrued Income)"
    '            rtn = "YaYanShiIncome"
    '        Case "ပေးရန်ရှိအသုံးစရိတ်ပေး (Paid Accrued Expenses)"
    '            rtn = "PaYanShiExpense"
    '    End Select
    '    Return rtn
    'End Function

End Class


