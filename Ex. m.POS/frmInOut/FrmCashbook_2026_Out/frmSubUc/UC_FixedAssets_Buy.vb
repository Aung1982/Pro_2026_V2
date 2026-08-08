Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq

Public Class UC_FixedAssets_Buy
    Public OAID As Integer

    Private Sub FrmPersonalDrawing_Load(sender As Object, e As EventArgs) Handles MyBase.Load


    End Sub
    Public Sub LoadIni()
        OAID = 0
        ChkIsConsign.Checked = False
        cboCashBank.DataSource = If(LoginCashAccount = "Owner Account", CashAccount_Table, GetCashOnlyTable(False))
        cboCashBank.DisplayMember = "Account"
        cboCashBank.Text = "CASH"

        LoadAbt()
        LoadCustCatg()
    End Sub
    Private Sub LoadAbt()
        Try
            Dim rows() As DataRow = ExpenseTitle_Table.Select("Type =  '" & FrmCashOut._activeCashOutCode & "'")
            Dim New_Dt As DataTable
            If rows.Length > 0 Then
                New_Dt = rows.CopyToDataTable()
                cboAboutTitle.DataSource = New_Dt
                cboAboutTitle.DisplayMember = "Abt"
            End If
        Catch ex As Exception

        End Try
    End Sub


    Public Sub DoAction()
        If String.IsNullOrWhiteSpace(FrmCashOut._activeCashOutCode) Then
            MessageBox.Show("ထွက်ငွေ အမျိုးအစား အရင်ရွေးပါ။", "Cash out", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        If cboCashBank.Text = "" Then
            MsgBox("invalid account!")
            Exit Sub
        End If

        Dim NetAmt As Double = ChangeNumber(txtNetAmt.Text)
        If NetAmt < 0 Then
            MsgBox("Invalid amount")
            Exit Sub
        End If

        If ChkIsConsign.Checked Then
            If OAID = 0 Then
                MsgBox("အရစ်ကျ ပစ္စည်းဖြစ်လျင် အမည် ရွေးချယ်ရမည်။")
                Exit Sub
            End If
        End If
        Dim abt As String = UnUsedRemove(cboAbout.Text)
        Dim rmk As String = UnUsedRemove(txtRemark.Text)
        Dim AbtTitle As String = UnUsedRemove(cboAboutTitle.Text)

        Dim PerMonth As Integer = ChangeNumber(txtFixedMonth.Text)
        If PerMonth <= 0 Then
            MsgBox("ငွေ Amount မှားနေသည်။")
            Exit Sub
        End If
        If PerMonth <= 0 Then
            MsgBox("သက်တမ်း မှားနေသည်။")
            Exit Sub
        End If
        'New
        Dim Dt_e As String = pikEDate.Value.ToString("yyyy-MM-dd")
        Dim orderListnew As New List(Of Dictionary(Of String, String))()
        Dim jsonObjectnew As New JObject()

        jsonObjectnew("txtCashAccount") = LoginCashAccount
        jsonObjectnew("cboCashBank") = cboCashBank.Text
        jsonObjectnew("TranAmt") = NetAmt.ToString
        jsonObjectnew("PerMonth") = PerMonth.ToString
        jsonObjectnew("Dt_e") = Dt_e.ToString
        jsonObjectnew("abt") = abt
        jsonObjectnew("rmk") = rmk
        'jsonObjectnew("MeText") = Me.Text
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("LoginStore") = LoginStore
        jsonObjectnew("RegAcNo") = RegAcNo
        jsonObjectnew("isCondsign") = ChkIsConsign.Checked
        jsonObjectnew("AbtTitle") = AbtTitle
        jsonObjectnew("OAID") = (OAID).ToString
        Me.Cursor = Cursors.WaitCursor
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/Frmfixedast_DoAction", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                Dim Dr() As DataRow = ExpenseTitle_Table.Select("Abt = '" & abt & "'  and Type = '" & FrmCashOut._activeCashOutCode & "'")
                If Dr.Length = 0 Then
                    Dim R As DataRow = ExpenseTitle_Table.NewRow
                    R("Abt") = abt
                    R("Type") = FrmCashOut._activeCashOutCode
                    ExpenseTitle_Table.Rows.InsertAt(R, 0)
                End If
                LoadAbt()
                cboCashBank.SelectedIndex = 0
                txtClrs()
                'loadToday()
            End If
            MsgBox(responseDictnew("message").ToString)
        End If
        Me.Cursor = Cursors.Arrow
    End Sub

    Private Sub txtClrs()
        txtSCName.Text = ""
        txtNetAmt.Text = ""
        txtRemark.Text = ""
        txtFixedMonth.Text = "1"
        cboCashBank.SelectedIndex = 0
        ChkIsConsign.Checked = False
    End Sub
    Private Sub txtAmount_KeyDown(sender As Object, e As KeyEventArgs)
        Select Case e.KeyData
            Case Keys.Enter
                DoAction()
        End Select
    End Sub
    Private Sub btnStore_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        'OAID = 0
        'OName = ""
        'FrmOtherUserList.type = "OutFxAsst"
        'FrmOtherUserList.ShowDialog()
        'txtOName.Text = OName
        FrmOtherUserList.type = FrmCashOut._activeCashOutCode
        OAID = 0
        FrmOtherUserAdd.ShowDialog()
        LoadCustCatg()
    End Sub

    Private Sub txtSCName_TextChanged(sender As Object, e As EventArgs) Handles txtSCName.TextChanged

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
End Class




