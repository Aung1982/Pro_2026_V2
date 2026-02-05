Imports Newtonsoft.Json.Linq

Public Class FrmCEditByVr

    Private Sub uiBtnAdd_Click(sender As Object, e As EventArgs) Handles uiBtnAdd.Click

        Dim bankName As String = cboBankName.Text
        If bankName = "" Then
            MsgBox("Fill CASH or BANK")
            Exit Sub
        End If

        Dim caid_ As Integer = ChangeNumber(CAID.Text)
        Dim tAmt As Double = ChangeNumber(txtTotal.Text)
        Dim pAmt As Double = ChangeNumber(txtPaidAmt.Text)
        Dim OrgPAmt As Double = ChangeNumber(txtOrgPaidAmt.Text)
        If (tAmt < pAmt) Then
            MsgBox("ကျသင့်ငွေထက် ပေးငွေကများနေသည်၊ ပြင်မရပါ။")
            Exit Sub
        End If

        Dim D_AID As Integer = ChangeNumber(DAID.Text)
        Dim Dm_AID As Integer = ChangeNumber(DmAID.Text)
        Dim Str As String = "ပြင်ရန် " & "Deli COD ရငွေ"
        If Me.Text = "ပြင်ရန် " & "အကြွေးရငွေ (ဘောက်ချာဖြင့်)" Then Str = "ပြင်ရန် " & "အကြွေးရငွေ (ဘောက်ချာဖြင့်)"
        Dim Deli As String = txtDName.Text

        If Str = "ပြင်ရန် " & "Deli COD ရငွေ" Then
            If D_AID = 0 Or Deli = "" Then
                MsgBox("Deli COD ရငွေ ပြင် မရပါ။")
                Me.Close()
            End If
        End If

        If txtVr.Text <> "" And caid_ > 0 Then
            Dim VNo As String = txtVr.Text
            Dim jsonObjectnew As New JObject()
            jsonObjectnew("caid_") = caid_.ToString
            jsonObjectnew("bankName") = bankName
            jsonObjectnew("D_AID") = D_AID.ToString
            jsonObjectnew("Dm_AID") = Dm_AID.ToString
            jsonObjectnew("Deli") = Deli
            jsonObjectnew("pAmt") = pAmt.ToString
            jsonObjectnew("OrgPAmt") = OrgPAmt.ToString
            jsonObjectnew("txtCName") = txtCName.Text
            jsonObjectnew("MeText") = Me.Text

            jsonObjectnew("txtSDt") = txtSDt.Text
            jsonObjectnew("VNo") = VNo
            jsonObjectnew("Str") = Str
            jsonObjectnew("LoginStore") = LoginStore
            jsonObjectnew("LoginCashAccount") = LoginCashAccount
            jsonObjectnew("RegKey") = RegKey
            jsonObjectnew("RegAcNo") = RegAcNo
            Me.Cursor = Cursors.WaitCursor
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/CEditByVr_Add", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    Dim isdli As Boolean = False
                    'If FrmCustomerInPaidByVouOnly.Text = "Deli COD ရငွေ" Then
                    If FrmCustomerInPaidByVouOnly.Text = "COD" Then
                        isdli = True
                    End If
                    FrmCustomerInPaidByVouOnly.PaidByVouchercusp(FrmCustomerInPaidByVouOnly.txtSDate.Value.ToString("yyyy-MM-dd"), FrmCustomerInPaidByVouOnly.txtEDate.Value.ToString("yyyy-MM-dd"),
                                                                 FrmCustomerInPaidByVouOnly.CAID, "CustomerIn", FrmCustomerInPaidByVouOnly.Text, isdli)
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
        'Dim bTable As DataTable = Get_BankCADataTable(1, LoginCashAccount, True)
        cboBankName.DataSource = CashAccount_Table
        cboBankName.DisplayMember = "Account"
        cboBankName.Text = "CASH"
    End Sub
    Private Sub txtClrs()
        txtPaidAmt.Text = ""
        txtOrgPaidAmt.Text = ""
        txtTotal.Text = ""
        txtVr.Text = ""

    End Sub

    Private Sub FrmCPaidByVr_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        txtClrs()
    End Sub
End Class