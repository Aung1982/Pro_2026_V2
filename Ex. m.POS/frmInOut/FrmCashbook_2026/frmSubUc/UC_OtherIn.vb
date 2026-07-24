
Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq

Public Class UC_OtherIn
    Public OAID As Integer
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
    Private Sub FrmPersonalDrawing_Load(sender As Object, e As EventArgs) Handles Me.Load

    End Sub
    Public Sub LoadIni()
        OAID = 0
        Me.cboCashBank.DataSource = If(LoginCashAccount = "Owner Account", CashAccount_Table, GetCashOnlyTable(True))
        Me.cboCashBank.DisplayMember = "Account"
        Me.cboCashBank.Text = "CASH"
        LoadCustCatg()
        LoadAbt()
    End Sub
    Public Sub DoAction()
        If String.IsNullOrWhiteSpace(FrmCashIn._activeCashInCode) Then
            MessageBox.Show("ငွေအဝင်အမျိုးအစား အရင်ရွေးပါ။", "Cash In", MessageBoxButtons.OK, MessageBoxIcon.Information)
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
        If OAID = 0 Then
            MsgBox("အမည် ရွေးချယ်ပါ။")
            Exit Sub
        End If

        Dim abt As String = UnUsedRemove(Me.cboAboutTitle.Text)
        Dim rmk As String = UnUsedRemove(Me.txtRemark.Text)

        Dim jsonObjectnew As New JObject()
        jsonObjectnew("txtCashAccount") = LoginCashAccount
        jsonObjectnew("cboCashBank") = Me.cboCashBank.Text
        Dim t As String = FrmCashIn._activeCashInCode 'GetDoType()
        jsonObjectnew("Type") = t
        jsonObjectnew("TranAmt") = TranAmt.ToString
        jsonObjectnew("OAID") = OAID.ToString
        jsonObjectnew("abt") = abt
        jsonObjectnew("rmk") = rmk
        jsonObjectnew("MeText") = Me.Text
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("LoginStore") = LoginStore
        jsonObjectnew("RegAcNo") = RegAcNo
        Me.Cursor = Cursors.WaitCursor
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/DoActionOther", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                Dim Dr() As DataRow = ExpenseTitle_Table.Select("Abt = '" & abt & "'  and Type = '" & t & "'")
                If Dr.Length = 0 Then
                    Dim R As DataRow = ExpenseTitle_Table.NewRow
                    R("Abt") = abt
                    R("Type") = t
                    ExpenseTitle_Table.Rows.InsertAt(R, 0)
                End If
                LoadAbt()
                Me.cboCashBank.SelectedIndex = 0
                txtClrs()
            End If
            MsgBox(responseDictnew("message").ToString)
        End If
        Me.Cursor = Cursors.Arrow
    End Sub

    'Private Function GetDoType() As String
    '    Dim rtn As String = ""
    '    Select Case Me.Text
    '        Case "အခြားပေးရန်ရှိ (Other Payable)"
    '            rtn = "OthInPayYanShiNote"
    '        Case "စရံပြန်အမ်းငွေရ (Received Advance Payment)"
    '            rtn = "OthInSaYanBack"
    '        Case "ခေတ္တချေးငွေပြန်ရ (Received Other Receivable)" '"ခေတ္တချေးငွေ/ကြိုတင်ငွေ/စိုက်ငွေ (ရ)"
    '            rtn = "OthInSiteBack"
    '    End Select
    '    Return rtn
    'End Function

    Private Sub LoadAbt()
        Dim rows() As DataRow = ExpenseTitle_Table.Select("Type = '" & FrmCashIn._activeCashInCode & "'")
        Dim New_Dt As DataTable
        If rows.Length > 0 Then
            New_Dt = rows.CopyToDataTable()
            Me.cboAboutTitle.DataSource = New_Dt
            Me.cboAboutTitle.DisplayMember = "Abt"
        End If
    End Sub
    Private Sub txtClrs()
        OAID = 0
        Me.txtSCName.Text = ""
        Me.txtRemark.Text = ""
        Me.txtAmount.Text = ""
        Me.cboAboutTitle.Text = ""
        Me.cboCashBank.SelectedIndex = 0
    End Sub
    Private Sub txtAmount_KeyDown(sender As Object, e As KeyEventArgs) Handles txtAmount.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                DoAction()
        End Select
    End Sub

    Private Sub btnStore_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        FrmOtherUserList.type = FrmCashIn._activeCashInCode
        OAID = 0
        FrmOtherUserAdd.ShowDialog()
        LoadCustCatg()
    End Sub
    Private Sub txtSCName_TextChanged(sender As Object, e As EventArgs) Handles txtSCName.TextChanged
        If txtSCName.Text <> "" Then
            OAID = GetString_to_ID_off("Select AID From TblOProfile Where CName = '" & txtSCName.Text & "' and Type = '" & FrmCashIn._activeCashInCode & "'")
        Else
            OAID = 0
        End If
    End Sub
End Class

