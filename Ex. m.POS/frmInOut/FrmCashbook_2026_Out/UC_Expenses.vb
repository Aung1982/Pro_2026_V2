Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq

Public Class UC_Expenses

    Private Sub FrmPersonalDrawing_Load(sender As Object, e As EventArgs) Handles Me.Load

    End Sub
    Public Sub LoadIni()
        cboCashBank.DataSource = If(LoginCashAccount = "Owner Account", CashAccount_Table, GetCashOnlyTable(False))
        cboCashBank.DisplayMember = "Account"
        cboCashBank.Text = "CASH"
        LoadTitle()
    End Sub
    Private Sub cboTitle_DropDownClosed(sender As Object, e As EventArgs) Handles cboTitle.DropDownClosed
        If cboTitle.Text <> "" Then
            cboSubTitle.DataSource = Nothing
            Dim ds As New DataSet
            ds = New DataSet()
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select SubName From TblExpSubTitle where tAID = (Select AID From TblExpTitle Where tName = '" & cboTitle.Text & "' LIMIT 1)", con_off)
            da.Fill(ds, "A")
            Dim R As DataRow = ds.Tables("A").NewRow
            R("SubName") = ""
            ds.Tables("A").Rows.InsertAt(R, 0)
            cboSubTitle.DataSource = ds.Tables("A")
            cboSubTitle.DisplayMember = "SubName"
        End If
    End Sub
    Private Sub LoadTitle()
        cboTitle.DataSource = Nothing
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select tName From TblExpTitle", con_off)
        da.Fill(ds, "A")
        Dim R As DataRow = ds.Tables("A").NewRow
        R("tName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        cboTitle.DataSource = ds.Tables("A")
        cboTitle.DisplayMember = "tName"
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
        Dim TranAmt As Double = ChangeNumber(txtAmount.Text)
        If TranAmt <= 0 Then
            MsgBox("Invalid amount")
            Exit Sub
        End If
        FrmCashOut._activeCashOutCode = GetDoType()
        Dim rmk As String = UnUsedRemove(txtRemark.Text)
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("txtCashAccount") = LoginCashAccount
        jsonObjectnew("cboCashBank") = cboCashBank.Text
        jsonObjectnew("Amt") = TranAmt.ToString
        jsonObjectnew("Title") = cboTitle.Text
        jsonObjectnew("rmk") = rmk
        jsonObjectnew("SubTitle") = cboSubTitle.Text
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("LoginStore") = LoginStore
        jsonObjectnew("RegAcNo") = RegAcNo
        jsonObjectnew("Type") = FrmCashOut._activeCashOutCode
        Me.Cursor = Cursors.WaitCursor
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/FrmExpense_DoAction", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                cboCashBank.SelectedIndex = 0
                txtClrs()
            End If
            MsgBox(responseDictnew("message").ToString)
        End If
        Me.Cursor = Cursors.Arrow
    End Sub

    Private Function GetDoType() As String
        Dim vno As String = ""
        Select Case cboTitle.Text
            Case "ဆိုင်ပေါ်အရောက်စရိတ်များ (Purchase Expenses)"
                vno = "PurchaseExpenses"
            Case Else
                vno = "Expenses"
        End Select
        Return vno
    End Function
    Private Sub txtClrs()
        txtRemark.Text = ""
        txtAmount.Text = ""
        cboTitle.Text = ""
        cboSubTitle.Text = ""
        cboCashBank.SelectedIndex = 0
    End Sub
    Private Sub txtAmount_KeyDown(sender As Object, e As KeyEventArgs) Handles txtAmount.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                DoAction()
        End Select
    End Sub
    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        'FrmTitleExpense.ShowDialog()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("RegKey") = RegKey
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Global/sp_InsertExpenseTitle", jsonToSendnew)
    End Sub

End Class

