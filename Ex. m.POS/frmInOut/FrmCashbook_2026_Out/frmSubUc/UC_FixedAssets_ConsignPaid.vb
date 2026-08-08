Imports Newtonsoft.Json.Linq

Public Class UC_FixedAssets_ConsignPaid
    Public FixCgnAID As Integer
    Public OthAID As Integer

    Private Sub FrmPersonalDrawing_Load(sender As Object, e As EventArgs) Handles Me.Load

    End Sub
    Public Sub LoadIni()
        txtClrs()
        cboCashBank.DataSource = If(LoginCashAccount = "Owner Account", CashAccount_Table, GetCashOnlyTable(False))
        cboCashBank.DisplayMember = "Account"
        cboCashBank.Text = "CASH"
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

        Dim TotalAmt As Double = ChangeNumber(txtAmount.Text)
        Dim PaidAmt As Double = ChangeNumber(txtPaidAmt.Text)
        Dim NowAmt As Double = ChangeNumber(txtPayAmt.Text)
        If (PaidAmt + NowAmt) > TotalAmt Then
            MsgBox("ပေးငွေ က ကျသင့်ငွေထက်များနေပါသည်။")
            Exit Sub
        End If
        Dim rmk As String = UnUsedRemove(txtRemark.Text)
        Dim orderListnew As New List(Of Dictionary(Of String, String))()
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("txtCashAccount") = LoginCashAccount
        jsonObjectnew("cboCashBank") = cboCashBank.Text
        jsonObjectnew("FixCgnAID") = FixCgnAID.ToString
        jsonObjectnew("OthAID") = OthAID.ToString
        jsonObjectnew("abt") = txtCgnItm.Text
        jsonObjectnew("rmk") = rmk
        'jsonObjectnew("MeText") = Me.Text
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("LoginStore") = LoginStore
        jsonObjectnew("RegAcNo") = RegAcNo
        jsonObjectnew("NowAmt") = NowAmt.ToString
        jsonObjectnew("Type") = FrmCashOut._activeCashOutCode ' "OutFxAsstConPaid"
        Me.Cursor = Cursors.WaitCursor
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("UCFix/FixedCosgnPaid", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                cboCashBank.SelectedIndex = 0
                txtClrs()
            End If
            MsgBox(responseDictnew("message").ToString)
        End If
        Me.Cursor = Cursors.Arrow
    End Sub

    Private Sub txtClrs()
        FixCgnAID = 0
        txtRemark.Text = ""
        txtAmount.Text = ""
        cboCashBank.SelectedIndex = 0
        txtOName.Text = ""
        txtPayAmt.Text = ""
        txtPaidAmt.Text = ""
        OthAID = 0
        txtCgnItm.Text = ""
    End Sub

    Private Sub txtAmount_KeyDown(sender As Object, e As KeyEventArgs) Handles txtAmount.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                DoAction()
        End Select
    End Sub

    Private Sub btnStore_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        'FrmFixedCogsnItemSelect.ShowDialog()
        Using frm As New FrmFixedCogsnItemSelect(Me)
            frm.ShowDialog(Me.FindForm())
        End Using
    End Sub

End Class
