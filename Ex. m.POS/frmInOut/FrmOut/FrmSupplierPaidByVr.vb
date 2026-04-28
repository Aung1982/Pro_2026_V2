Imports Newtonsoft.Json.Linq

Public Class FrmSupplierPaidByVr
    Public isCurrency As Boolean
    Private Sub uiBtnAdd_Click(sender As Object, e As EventArgs) Handles Button1.Click
        txtRemark.Text = UnUsedRemove(txtRemark.Text)

        Dim caid_ As Integer = ChangeNumber(CAID.Text)
        If caid_ = 0 Then
            MsgBox("Invalid Supplier!")
            Exit Sub
        End If

        Dim bankName As String = cboBankName.Text
        If bankName = "" Then
            MsgBox("Select CASH / BANK !")
            Exit Sub
        End If

        Dim Amt As Double = ChangeNumber(txtCash.Text)
        Dim tAmt As Double = ChangeNumber(txtTotal.Text)
        Dim pAmt As Double = ChangeNumber(txtPaidAmt.Text)
        If (tAmt - pAmt) < Amt Then
            MsgBox("ကျန်ငွေထက် ပေးငွေကများနေသည်၊ ငွေပေးချေမရပါ။")
            Exit Sub
        End If
        If txtVr.Text <> "" And caid_ > 0 Then
            Dim VNo As String = txtVr.Text
            Dim jsonObjectnew As New JObject()
            jsonObjectnew("caid_") = caid_.ToString
            jsonObjectnew("bankName") = bankName
            jsonObjectnew("Amt") = Amt.ToString
            jsonObjectnew("txtCName") = txtCName.Text
            jsonObjectnew("txtRemark") = txtRemark.Text
            'jsonObjectnew("txtSDt") = txtSDt.Text
            jsonObjectnew("VNo") = VNo
            jsonObjectnew("LoginStore") = LoginStore
            jsonObjectnew("LoginCashAccount") = LoginCashAccount
            jsonObjectnew("RegKey") = RegKey
            jsonObjectnew("RegAcNo") = RegAcNo
            jsonObjectnew("isCurrency") = isCurrency.ToString
            Me.Cursor = Cursors.WaitCursor
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/SupplierPaidByVr_Clean", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    Dim dte1 As String = FrmSupplierPaidByVouOnly.txtSDate.Text
                    Dim dte2 As String = FrmSupplierPaidByVouOnly.txtEDate.Text
                    FrmSupplierPaidByVouOnly.PaidByVoucher(dte1, dte2, caid_)
                End If
                Me.Cursor = Cursors.WaitCursor
                MsgBox(responseDictnew("message").ToString)
                Me.Close()
            End If
        Else
            MsgBox("Invalid Edit!")
        End If
    End Sub

    Private Sub FrmInEditAmt_Load(sender As Object, e As EventArgs) Handles Me.Load
        cboBankName.DataSource = If(LoginCashAccount = "Owner Account", CashAccount_Table, GetCashOnlyTable(False))
        cboBankName.DisplayMember = "Account"
        cboBankName.Text = "CASH"

        If isCurrency Then
            cboBankName.Enabled = False
            lblCash.Text = "ပေးငွေ (" & Std_Currency & ")"
            lblPaidAmt.Text = "ပေးပြီးငွေ (" & Std_Currency & ")"
            lblTotal.Text = "သင့်ငွေ (" & Std_Currency & ")"
            lblRAmt.Text = "ကျန်ငွေ (" & Std_Currency & ")"
        Else
            lblCash.Text = "ပေးငွေ"
            lblPaidAmt.Text = "ပေးပြီးငွေ"
            lblTotal.Text = "သင့်ငွေ"
            lblRAmt.Text = "ကျန်ငွေ"
            cboBankName.Enabled = True
        End If
        Me.ControlBox = False
        'Me.Cursor = Cursors.Arrow
    End Sub
    Private Sub txtClrs()
        txtCash.Text = ""
        txtPaidAmt.Text = ""
        txtRAmt.Text = ""
        txtRemark.Text = ""
        txtTotal.Text = ""
        txtVr.Text = ""
    End Sub

    Private Sub FrmCPaidByVr_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        txtClrs()
    End Sub


    Private Sub PictureBox2_Click(sender As Object, e As EventArgs)
        FrmSelectVrSetup.ShowDialog()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub
End Class
