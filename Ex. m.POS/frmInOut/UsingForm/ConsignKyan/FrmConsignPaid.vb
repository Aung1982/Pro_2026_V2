'Public Class FrmConsignPaid
Imports System.Data.Entity.Core.Common.EntitySql
Imports System.Data.SqlClient
Imports System.Net
Imports Newtonsoft.Json.Linq
Public Class FrmConsignPaid
    Public SAID As Integer
    Public CName, CPh, CAddress As String
    Private Sub btnStore_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        SAID = 0
        CName = ""
        CPh = ""
        CAddress = ""
        FrmSupplierInList.filter = "1"
        FrmSupplierInList.ShowDialog()
        FrmSupplierInList.filter = ""
        txtCName.Text = CName
        If SAID > 0 Then
            cboName_TextChanged()
        End If
    End Sub
    '///////////New Here

    Private Sub FrmPersonalDrawing_Load(sender As Object, e As EventArgs) Handles Me.Load
        SAID = 0
        CName = ""
        txtCName.Text = ""
        CPh = ""
        CAddress = ""

        cboCashBank.DataSource = If(LoginCashAccount = "Owner Account", CashAccount_Table, GetCashOnlyTable(False))
        cboCashBank.DisplayMember = "Account"
        cboCashBank.Text = "CASH"

        LoadAbt()
        txtClrs()
        Me.ControlBox = False
    End Sub


    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button1.Click
        DoAction()
    End Sub
    Private Sub DoAction()

        If cboCashBank.Text = "" Then
            MsgBox("invalid account!")
            Exit Sub
        End If

        Dim Balance As Double = ChangeNumber(txtBalance.Text)
        Dim Amount As Double = ChangeNumber(txtAmount.Text)
        If Amount > Balance Then
            MsgBox("ကျသင့်ငွေထက် ပေးငွေကများနေပါသည်")
            Exit Sub
        End If

        If SAID = 0 Then
            MsgBox("အမည် ရွေးချယ်ပါ။")
            Exit Sub
        End If

        Dim abt As String = UnUsedRemove(cboAboutTitle.Text)
        Dim rmk As String = UnUsedRemove(txtRemark.Text)

        Dim q_clm As String = ""
        Dim q_data As String = ""

        If Amount = 0 Then
            MsgBox("Set the Amount!")
            Exit Sub
        End If
        Dim jsonObjectnew As New JObject()

        jsonObjectnew("txtCashAccount") = LoginCashAccount ' txtCashAccount.Text
        jsonObjectnew("cboCashBank") = cboCashBank.Text
        jsonObjectnew("OutAmt") = Amount.ToString
        jsonObjectnew("SAID") = SAID.ToString
        jsonObjectnew("abt") = abt
        jsonObjectnew("rmk") = rmk
        jsonObjectnew("MeText") = Me.Text
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("LoginStore") = LoginStore
        jsonObjectnew("RegAcNo") = RegAcNo
        Me.Cursor = Cursors.WaitCursor
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/DoActionSupplierOutPaidConsign", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                Dim Dr() As DataRow = ExpenseTitle_Table.Select("Abt = '" & abt & "'  and Type = 'SOutConsg'")
                If Dr.Length = 0 Then
                    Dim R As DataRow = ExpenseTitle_Table.NewRow
                    R("Abt") = abt
                    R("Type") = "SOutConsg"
                    ExpenseTitle_Table.Rows.InsertAt(R, 0)
                End If
                LoadAbt()
                cboCashBank.SelectedIndex = 0
                SAID = 0
                CName = ""
                CPh = ""
                CAddress = ""
                txtClrs()

            End If
            MsgBox(responseDictnew("message").ToString)
        End If
        Me.Cursor = Cursors.Arrow
    End Sub

    Private Sub LoadAbt()
        Dim rows() As DataRow = ExpenseTitle_Table.Select("Type = 'SOutConsg'")
        Dim New_Dt As DataTable
        If rows.Length > 0 Then
            New_Dt = rows.CopyToDataTable()
            cboAboutTitle.DataSource = New_Dt
            cboAboutTitle.DisplayMember = "Abt"
        End If
    End Sub
    Private Sub txtClrs()
        txtCName.Text = ""
        txtAmount.Text = ""
        txtRemark.Text = ""
        txtBalance.Text = ""
        cboAboutTitle.Text = ""
        cboCashBank.SelectedIndex = 0
    End Sub
    Private Sub txtAmount_KeyDown(sender As Object, e As KeyEventArgs) Handles txtBalance.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                DoAction()
        End Select
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub
    Private Async Sub cboName_TextChanged()
        Dim dt As DataTable
        dt = Await Api_DtTable("http://" & ApiUrl & "/api/UCOthOut/SupplierConsignBalance/" & DbName & "/" & RegKey & "/" & SAID)
        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
            txtBalance.Text = Tp(dt.Rows(0).Item("Amt"))
        Else
            txtClrs()
        End If
    End Sub
End Class


