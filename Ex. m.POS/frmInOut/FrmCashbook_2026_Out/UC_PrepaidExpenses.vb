Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq

Public Class UC_PrepaidExpenses
    Public OAID As Integer

    Private Sub FrmPersonalDrawing_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Public Sub LoadIni()
        Me.btnCustomer.BackColor = Color.FromArgb(26, 92, 107)
        Me.btnCustomer.ForeColor = Color.White

        OAID = 0
        Me.cboCashBank.DataSource = If(LoginCashAccount = "Owner Account", CashAccount_Table, GetCashOnlyTable(False))
        Me.cboCashBank.DisplayMember = "Account"
        Me.cboCashBank.Text = "CASH"
        LoadAbt()
        LoadCustCatg()
    End Sub
    '    FrmCashOut._activeCashOutCode  =  "PrePaidExpense"
    Private Sub LoadAbt()
        Try
            Dim rows() As DataRow = ExpenseTitle_Table.Select("Type = '" & FrmCashOut._activeCashOutCode & "'")
            Dim New_Dt As DataTable
            If rows.Length > 0 Then
                New_Dt = rows.CopyToDataTable()
                Me.cboAbout.DataSource = New_Dt
                Me.cboAbout.DisplayMember = "Abt"
            End If
        Catch ex As Exception

        End Try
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

        Dim NetAmt As Double = ChangeNumber(Me.txtAmount.Text)
        Dim abt As String = UnUsedRemove(Me.cboAbout.Text)
        Dim rmk As String = UnUsedRemove(Me.txtRemark.Text)
        Dim PerMonth As Integer = ChangeNumber(Me.txtFixedMonth.Text)
        If PerMonth <= 0 Then
            MsgBox("ငွေ Amount မှားနေသည်။")
            Exit Sub
        End If
        If PerMonth <= 0 Then
            MsgBox("သက်တမ်း မှားနေသည်။")
            Exit Sub
        End If

        Dim Dt_e As String = pikEDate.Value.ToString("yyyy-MM-dd")
        Dim orderListnew As New List(Of Dictionary(Of String, String))()
        Dim jsonObjectnew As New JObject()

        jsonObjectnew("txtCashAccount") = LoginCashAccount
        jsonObjectnew("cboCashBank") = Me.cboCashBank.Text
        jsonObjectnew("NetAmt") = NetAmt.ToString
        jsonObjectnew("PerMonth") = PerMonth.ToString
        jsonObjectnew("Dt_e") = Dt_e.ToString
        jsonObjectnew("abt") = abt
        jsonObjectnew("rmk") = rmk
        'jsonObjectnew("MeText") = Me.Text
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("LoginStore") = LoginStore
        jsonObjectnew("RegAcNo") = RegAcNo
        jsonObjectnew("OAID") = (OAID).ToString
        jsonObjectnew("Type") = FrmCashOut._activeCashOutCode ' "PrePaidExpense"
        Me.Cursor = Cursors.WaitCursor
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/FrmPrePaidExpense", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                Me.cboCashBank.SelectedIndex = 0
                Dim Dr() As DataRow = ExpenseTitle_Table.Select("Abt = '" & abt & "'  and Type = '" & FrmCashOut._activeCashOutCode & "'")
                If Dr.Length = 0 Then
                    Dim R As DataRow = ExpenseTitle_Table.NewRow
                    R("Abt") = abt
                    R("Type") = FrmCashOut._activeCashOutCode
                    ExpenseTitle_Table.Rows.InsertAt(R, 0)
                End If
                txtClrs()
            End If
            MsgBox(responseDictnew("message").ToString)
        End If
        Me.Cursor = Cursors.Arrow
    End Sub

    Private Sub txtClrs()
        OAID = 0
        Me.txtRemark.Text = ""
        Me.txtAmount.Text = ""
        Me.txtFixedMonth.Text = "1"
        Me.cboCashBank.SelectedIndex = 0
    End Sub
    Private Sub txtAmount_KeyDown(sender As Object, e As KeyEventArgs) Handles txtAmount.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                DoAction()
        End Select
    End Sub

    Private Sub btnStore_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        OAID = 0
        FrmOtherUserList.type = FrmCashOut._activeCashOutCode
        FrmOtherUserAdd.ShowDialog()
        LoadCustCatg()
    End Sub

    Private Sub LoadCustCatg()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select CName From TblOProfile Where Type = '" & FrmCashOut._activeCashOutCode & "'", con_off)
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
End Class



