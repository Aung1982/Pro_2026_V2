Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq

Public Class UC_CustomerIn

    Public CAID As Integer

    Private Sub btnStore_Click(sender As Object, e As EventArgs) Handles btnStore.Click
        FrmOtherUserList.type = FrmCashIn._activeCashInCode
        CAID = 0
        FrmAddCustomer.ShowDialog()
        LoadCustCatg()
        'End If
    End Sub
    Private Sub LoadCustCatg()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select CName From TblCProfile", con_off)
        da.Fill(ds, "A")
        '"Select  AID,CName,PhNo,Address,Town,Division From TblCProfile "
        Dim R As DataRow = ds.Tables("A").NewRow
        R("CName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        txtSCName.DataSource = ds.Tables("A")
        txtSCName.DisplayMember = "CName"
    End Sub
    Private Sub FrmPersonalDrawing_Load(sender As Object, e As EventArgs) Handles Me.Load

    End Sub
    Public Sub LoadIni()
        CtrlAdd()
        CAID = 0
        Me.cboCashBank.DataSource = If(LoginCashAccount = "Owner Account", CashAccount_Table, GetCashOnlyTable(True))
        Me.cboCashBank.DisplayMember = "Account"
        'cbo_CashBank.Text = "CASH"
        LoadCustCatg()
        LoadAbt()
    End Sub

    Public Sub CtrlAdd()

        RemoveHandler Me.txtAmount.KeyDown, AddressOf txtAmount_KeyDown
        AddHandler Me.txtAmount.KeyDown, AddressOf txtAmount_KeyDown
    End Sub
    Public Sub DoAction()
        If String.IsNullOrWhiteSpace(FrmCashIn._activeCashInCode) Then
            MessageBox.Show("ငွေအဝင်အမျိုးအစား အရင်ရွေးပါ။", "Cash In", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        If LoginCashAccount = "" Then
            MsgBox("invalid your cash account!")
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

        If CAID = 0 Then
            MsgBox("အမည် ရွေးချယ်ပါ။")
            Exit Sub
        End If
        If TranAmt = 0 Then
            MsgBox("Set the Cash Amount!")
            Exit Sub
        End If
        Dim abt As String = UnUsedRemove(Me.cboAboutTitle.Text)
        Dim rmk As String = UnUsedRemove(Me.txtRemark.Text)
        Dim Disc As Double = ChangeNumber(Me.txtDiscount.Text)

        Me.Cursor = Cursors.WaitCursor
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("txtCashAccount") = LoginCashAccount
        jsonObjectnew("cboCashBank") = Me.cboCashBank.Text
        jsonObjectnew("TranAmt") = TranAmt.ToString
        jsonObjectnew("Disc") = Disc.ToString
        jsonObjectnew("CAID") = CAID.ToString
        jsonObjectnew("abt") = abt
        jsonObjectnew("rmk") = rmk
        'jsonObjectnew("MeText") = Me.Text
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("LoginStore") = LoginStore
        jsonObjectnew("RegAcNo") = RegAcNo
        Dim t As String = FrmCashIn._activeCashInCode ' GetDoType()
        jsonObjectnew("t") = t
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/DoAction", jsonToSendnew)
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
                CAID = 0
                txtClrs()
            End If
            MsgBox(responseDictnew("message").ToString)
        End If
        Me.Cursor = Cursors.Arrow
    End Sub

    'Private Function GetDoType() As String
    '    Dim rtn As String = ""
    '    Select Case Me.Text
    '        Case "အကြွေးရငွေ (ငွေပမာဏဖြင့်)"
    '            rtn = "CInByAmt"
    '        Case "စရံရ (Received Advance Payment)" '"စရံရငွေ"
    '            rtn = "CInSaYan"
    '        Case "အခြားပေးရန်ရှိ (Other Payable)"
    '            rtn = "CInPayYanShiNote"
    '        Case "ခေတ္တချေးငွေပြန်ရ (Received Other Receivable)" ' "ခေတ္တချေးငွေ/ကြိုတင်ငွေ/စိုက်ငွေ (ရ)"
    '            rtn = "CInSiteBack"
    '    End Select
    '    Return rtn
    'End Function

    Private Sub LoadAbt()
        Try
            Dim rows() As DataRow = ExpenseTitle_Table.Select("Type = '" & FrmCashIn._activeCashInCode & "'")
            Dim New_Dt As DataTable
            If rows.Length > 0 Then
                New_Dt = rows.CopyToDataTable()
                Me.cboAboutTitle.DataSource = New_Dt
                Me.cboAboutTitle.DisplayMember = "Abt"
            End If
        Catch ex As Exception
        End Try
    End Sub
    Private Sub txtClrs()
        Me.txtSCName.Text = ""
        Me.txtRemark.Text = ""
        Me.txtAmount.Text = ""
        Me.txtDiscount.Text = ""
        Me.cboAboutTitle.Text = ""
        Me.cboCashBank.SelectedIndex = 0
    End Sub
    Private Sub txtAmount_KeyDown(sender As Object, e As KeyEventArgs)
        Select Case e.KeyData
            Case Keys.Enter
                DoAction()
        End Select
    End Sub

    Private Sub txtSCName_TextChanged(sender As Object, e As EventArgs) Handles txtSCName.TextChanged
        If txtSCName.Text <> "" Then
            CAID = GetString_to_ID_off("Select AID From TblCProfile Where CName = '" & txtSCName.Text & "'")
            'If CAID = 0 Then
            '    MsgBox("Invalid Customer!")
            'End If
        Else
            CAID = 0
        End If
    End Sub
End Class

