Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports System.Net
Imports Newtonsoft.Json.Linq
Public Class UC_SupplierOut
    Public SAID As Integer
    'Public CName, CPh, CAddress As String
    Private Sub btnStore_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        FrmOtherUserList.type = FrmCashOut._activeCashOutCode
        SAID = 0
        frmSupplierSub.ShowDialog()
        LoadCustCatg()
    End Sub

    Private Sub FrmPersonalDrawing_Load(sender As Object, e As EventArgs) Handles Me.Load
    End Sub

    Private Sub LoadCustCatg()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select SName From TblSProfile Where isConsign = 0", con_off)
        da.Fill(ds, "A")
        Dim R As DataRow = ds.Tables("A").NewRow
        R("SName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        Me.txtSCName.DataSource = ds.Tables("A")
        Me.txtSCName.DisplayMember = "SName"
    End Sub

    Public Sub LoadIni()
        SAID = 0
        Me.cboCashBank.DataSource = If(LoginCashAccount = "Owner Account", CashAccount_Table, GetCashOnlyTable(False))
        Me.cboCashBank.DisplayMember = "Account"
        Me.cboCashBank.Text = "CASH"
        LoadCustCatg()
        LoadAbt()
        txtClrs()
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

        Dim OutAmt As Double = ChangeNumber(Me.txtAmount.Text)
        If OutAmt <= 0 Then
            MsgBox("Invalid amount")
            Exit Sub
        End If

        If SAID = 0 Then
            MsgBox("အမည် ရွေးချယ်ပါ။")
            Exit Sub
        End If

        Dim abt As String = UnUsedRemove(Me.cboAboutTitle.Text)
        Dim rmk As String = UnUsedRemove(Me.txtRemark.Text)
        Dim Disc As Double = ChangeNumber(Me.txtDiscount.Text)

        Dim q_clm As String = ""
        Dim q_data As String = ""

        If OutAmt = 0 Then
            MsgBox("Set the Amount!")
            Exit Sub
        End If
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("txtCashAccount") = LoginCashAccount
        jsonObjectnew("cboCashBank") = Me.cboCashBank.Text
        jsonObjectnew("OutAmt") = OutAmt.ToString
        jsonObjectnew("OutAmtC") = "0"
        jsonObjectnew("Disc") = Disc.ToString
        jsonObjectnew("SAID") = SAID.ToString
        jsonObjectnew("abt") = abt
        jsonObjectnew("rmk") = rmk
        'jsonObjectnew("MeText") = Me.Text
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("LoginStore") = LoginStore
        jsonObjectnew("RegAcNo") = RegAcNo
        jsonObjectnew("Std_Currency") = Std_Currency
        Dim t As String = FrmCashOut._activeCashOutCode 'GetDoType()
        jsonObjectnew("t") = t
        Me.Cursor = Cursors.WaitCursor
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/FrmSupplierOut_DoAction", jsonToSendnew)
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
    '        Case "အကြွေးဆပ် (ငွေပမာဏဖြင့်)"
    '            rtn = "SOutByAmt"
    '        Case "စရံပေး (Advance Payment)"
    '            rtn = "SOutSaYanPay"
    '        Case "ခေတ္တချေးငွေပေး (Other Receivable)"
    '            rtn = "SOutSitePay"
    '        Case "အခြားပေးရန်ရှိပေး (Paid Other Payable)"
    '            rtn = "SOutPaidOtherPayable"
    '    End Select
    '    Return rtn
    'End Function

    Private Sub LoadAbt()
        Dim rows() As DataRow = ExpenseTitle_Table.Select("Type = '" & FrmCashOut._activeCashOutCode & "'")
        Dim New_Dt As DataTable
        If rows.Length > 0 Then
            New_Dt = rows.CopyToDataTable()
            Me.cboAboutTitle.DataSource = New_Dt
            Me.cboAboutTitle.DisplayMember = "Abt"
        End If
    End Sub

    Private Sub txtClrs()
        SAID = 0
        Me.txtSCName.Text = ""
        Me.txtDiscount.Text = ""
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
    Private Sub txtSCName_TextChanged(sender As Object, e As EventArgs) Handles txtSCName.TextChanged
        If txtSCName.Text <> "" Then
            SAID = GetString_to_ID_off("Select AID From TblSProfile Where SName = '" & txtSCName.Text & "' and isConsign = 0")
        Else
            SAID = 0
        End If
    End Sub
End Class



