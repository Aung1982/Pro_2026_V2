Imports System.Security.Cryptography
Imports Newtonsoft.Json.Linq

Public Class UC_FixedAssets_Sale
    Public OthAID As Integer
    Public TblBlcAID As Integer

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
        If GetPaidedAmount() = False Then
            MsgBox("လုပ်ဆောင်မှုမအောင်မြင်ပါ ရောင်းချမည့် ပစ္စည်းအား ပြန်ရွေးချယ်ပါ။")
            Exit Sub
        End If

        Dim PrvAmt As Double = ChangeNumber(txtPrvAmount.Text)
        Dim SaleAmt As Double = ChangeNumber(txtSaleAmt.Text)
        Dim rmk As String = UnUsedRemove(txtRemark.Text)

        Dim orderListnew As New List(Of Dictionary(Of String, String))()
        Dim jsonObjectnew As New JObject()

        jsonObjectnew("FixedSaleAmt") = SaleAmt.ToString
        jsonObjectnew("FixedUsedAmt") = PrvAmt.ToString
        jsonObjectnew("txtCashAccount") = LoginCashAccount
        jsonObjectnew("cboCashBank") = cboCashBank.Text
        jsonObjectnew("TblBlcAID") = TblBlcAID.ToString
        jsonObjectnew("abt") = txtCgnItm.Text
        jsonObjectnew("rmk") = rmk
        'jsonObjectnew("MeText") = Me.Text
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("LoginStore") = LoginStore
        jsonObjectnew("RegAcNo") = RegAcNo
        jsonObjectnew("isStop") = 0
        jsonObjectnew("Type") = FrmCashOut._activeCashOutCode '"InFxAsstSale"
        Try
            Me.Cursor = Cursors.WaitCursor
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("UCFix/FixedItemSale", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    cboCashBank.SelectedIndex = 0
                    txtClrs()
                End If
                MsgBox(responseDictnew("message").ToString)
            End If
        Catch ex As Exception

        End Try

        Me.Cursor = Cursors.Arrow
    End Sub

    Private Sub txtClrs()
        TblBlcAID = 0
        txtRemark.Text = ""
        txtAmount.Text = ""
        cboCashBank.SelectedIndex = 0
        txtSaleAmt.Text = ""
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
        'FrmFixedConsignItemSelectForSale.isSelectForSale = 1
        'FrmFixedConsignItemSelectForSale.ShowDialog()
        Using frm As New FrmFixedConsignItemSelectForSale(Me)
            frm.ShowDialog(Me.FindForm())
        End Using
    End Sub
    Private Function GetPaidedAmount() As Boolean
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("AID") = TblBlcAID
            Dim jsonToSend As String = jsonObject.ToString()
            Dim v1 As Double = 0
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("UCFix/GetAssetRemainingValue_ByOne", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                v1 = ChangeNumber(api.val_1)
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Return False
            End If
            txtPrvAmount.Text = Tp(v1)
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
        Me.Cursor = Cursors.Arrow
    End Function


End Class

