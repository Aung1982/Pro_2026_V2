Imports Newtonsoft.Json.Linq

Public Class FrmCPaidByVr
    Private Sub uiBtnAdd_Click(sender As Object, e As EventArgs) Handles Button1.Click
        txtRemark.Text = UnUsedRemove(txtRemark.Text)

        Dim caid_ As Integer = ChangeNumber(CAID.Text)
        If caid_ = 0 Then
            MsgBox("Invalid Customer!")
            Exit Sub
        End If
        Dim bankName As String = cboBankName.Text
        If bankName = "" Then
            MsgBox("Select CASH / BANK !")
            Exit Sub
        End If

        'New Insert
        Dim D_AID As Integer = ChangeNumber(DAID.Text)
        Dim Dm_AID As Integer = ChangeNumber(DmAID.Text)
        Dim Deli As String = txtDName.Text

        If Me.Text = "COD" Then
            If D_AID = 0 Or Deli = "" Then
                MsgBox("Deli COD ရငွေ ပေချေ၍ မရပါ။")
                Me.Close()
            End If
        End If
        'End insert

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
            jsonObjectnew("D_AID") = D_AID.ToString
            jsonObjectnew("Dm_AID") = Dm_AID.ToString
            jsonObjectnew("Deli") = Deli
            jsonObjectnew("Amt") = Amt.ToString
            jsonObjectnew("txtCName") = txtCName.Text
            jsonObjectnew("txtRemark") = txtRemark.Text
            'jsonObjectnew("txtSDt") = txtSDt.Text
            jsonObjectnew("VNo") = VNo
            jsonObjectnew("MeText") = Me.Text
            jsonObjectnew("LoginStore") = LoginStore
            jsonObjectnew("LoginCashAccount") = LoginCashAccount
            jsonObjectnew("RegKey") = RegKey
            jsonObjectnew("RegAcNo") = RegAcNo
            'If Me.Text = "Deli COD ရငွေ" Then
            If Me.Text = "COD" Then
                jsonObjectnew("Type") = "CInCODYa"
            Else
                jsonObjectnew("Type") = "CInByVou"
            End If
            Me.Cursor = Cursors.WaitCursor
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/CPaidByVr_Add_clean", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    Dim isdli As Boolean = False
                    If FrmCustomerInPaidByVouOnly.Text = "COD" Then
                        isdli = True
                    End If
                    FrmCustomerInPaidByVouOnly.PaidByVouchercusp(FrmCustomerInPaidByVouOnly.txtSDate.Value.ToString("yyyy-MM-dd"), FrmCustomerInPaidByVouOnly.txtEDate.Value.ToString("yyyy-MM-dd"),
                                                                 FrmCustomerInPaidByVouOnly.CAID, isdli)
                End If
                Me.Cursor = Cursors.Arrow
                MsgBox(responseDictnew("message").ToString)

                Me.Close()
            End If
        Else
            MsgBox("Invalid Edit!")
        End If
        Me.Cursor = Cursors.Arrow
    End Sub


    Private Sub FrmInEditAmt_Load(sender As Object, e As EventArgs) Handles Me.Load
        cboBankName.DataSource = If(LoginCashAccount = "Owner Account", CashAccount_Table, GetCashOnlyTable(True))
        cboBankName.DisplayMember = "Account"
        cboBankName.Text = "CASH"
        Me.ControlBox = False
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

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs)
        FrmSelectVrSetup.ShowDialog()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub
End Class