Imports Newtonsoft.Json.Linq
Imports System.Data.Entity.Core.Common.EntitySql

Public Class FrmCEditByVr
    Dim Uc_InAmt As UCCredit = New UCCredit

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
        If Me.Text = "ပြင်ရန် " & "အကြွေးရငွေ (ဘောင်ချာဖြင့်)" Then Str = "ပြင်ရန် " & "အကြွေးရငွေ (ဘောင်ချာဖြင့်)"
        Dim Deli As String = txtDName.Text

        If Str = "ပြင်ရန် " & "Deli COD ရငွေ" Then
            If D_AID = 0 Or Deli = "" Then
                MsgBox("Deli COD ရငွေ ပြင် မရပါ။")
                Me.Close()
            End If
        End If

        If txtVr.Text <> "" And caid_ > 0 Then
            'Dim STime As String = Now.TimeOfDay().ToString()
            'Dim InsDeli As String = ",'0','0',''"
            'Dim InsSale As String = ""
            'Dim LogRmk As String = "N'ဝယ်သူအမည် ၊ " & txtCName.Text & "'"
            'If Str = "ပြင်ရန် " & "Deli COD ရငွေ" Then
            '    InsDeli = ",'" & D_AID & "','" & Dm_AID & "',N'COD'"
            '    InsSale = " and DliAID = '" & D_AID & "'"
            '    LogRmk = "N'Deli: " & Deli & "'"
            'End If
            'Dim clm As String = "OutAmt"
            'Dim clm2 As String = "InAmt"
            'If bankName <> "CASH" Then
            '    clm = "OutAmt_b"
            '    clm2 = "InAmt_b"
            'End If

            Dim VNo As String = txtVr.Text
            'Dim Abt As String = "ဘောင်ချာလိုက် ပေးငွေပြင်ခြင်း"
            'Dim M_ As String = ""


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
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/CEditByVr_Add", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then

                    Dim isdli As Boolean = False

                    If FrmCustomerIn.Text = "Deli COD ရငွေ" Then
                        isdli = True

                    End If

                    FrmCustomerInPaidByVr.PaidByVouchercusp(FrmCustomerIn.txtEDate.Text, FrmCustomerIn.txtSDate.Text, FrmCustomerIn.CAID, "CustomerIn", FrmCustomerIn.Text, isdli)

                End If
                MsgBox(responseDictnew("message").ToString)
                Me.Close()
            End If





            'Select Case pAmt - OrgPAmt
            '    Case 0
            '    Case > 0
            '        M_ = M_ & "INSERT INTO TblBalance (VNo," & clm2 & ",CAID,Abt,Remark,Store,rKey,bankName," &
            ' "DliAID,DMenAID,DliCashType,Type,Title) values (N'" & VNo & "','" & pAmt - OrgPAmt & "','" & caid_ & "',N'" & Abt & "',N'',N'" &
            ' LoginStore & "','" & RegKey & "',N'" & bankName & "'" & InsDeli & ",'CInByVou',N'" & FrmCustomerIn.Text & "');"
            '    Case < 0
            '        M_ = M_ & "INSERT INTO TblBalance (VNo," & clm & ",CAID,Abt,Remark,Store,rKey,bankName,DliAID" &
            '          ",DMenAID,DliCashType,Type,Title) values (N'" & VNo & "','" & pAmt - OrgPAmt & "','" & caid_ & "',N'" & Abt & "',N'',N'" &
            '          LoginStore & "','" & RegKey & "',N'" & bankName & "'" & InsDeli & ",'CInByVou',N'" & FrmCustomerIn.Text & "');"
            'End Select

            'M_ = M_ & "UPDATE TblSale SET VrPaid =  '" & pAmt & "' WHERE AID  IN "
            'M_ = M_ & "(SELECT TOP(1) AID FROM TblSale  WHERE IDate = '" & txtSDt.Text & "' and VNo = N'" & txtVr.Text
            'M_ = M_ & "' and CID = '" & CAID.Text & "' and rKey = '" & RegKey & "' ORDER BY AID ASC);"

            'M_ = M_ & "INSERT INTO TblLog (Action,Usr,rKey,Remark) values (N'" & "ဘောင်ချာလိုက်ပေးငွေ ပြင်ခြင်း" & "',N'" & RegAcNo & "','" &
            '    RegKey & "',N'ဝယ်သူအမည် ၊ " & txtCName.Text & "');"
            'If CreateTBL(M_) = True Then
            '    'Dim qy As String = " Where S.rKey = '" & RegKey & "' and S.Store = N'" & LoginStore & "'"
            '    Dim isdli As Boolean = False
            '    'Dim sq_l As String = " and S.CID ='" & FrmCustomerIn.CAID & "'"
            '    If FrmCustomerIn.Text = "Deli COD ရငွေ" Then
            '        isdli = True
            '        'sq_l = " and S.DliAID = '" & FrmCustomerIn.CAID & "'"
            '    End If
            '    'FrmCustomerInPaidByVr.PaidByVoucher(qy & " and S.IDate BETWEEN '" & FrmCustomerIn.txtEDate.Text & "' AND '" & FrmCustomerIn.txtSDate.Text & "'" & sq_l, isdli)
            '    FrmCustomerInPaidByVr.PaidByVouchercusp(FrmCustomerIn.txtEDate.Text, FrmCustomerIn.txtSDate.Text, FrmCustomerIn.CAID, "CustomerIn", FrmCustomerIn.Text, isdli)
            '    Me.Close()
            'Else
            '    MsgBox("Fail!")
            '    Me.Close()
            'End If
        Else
            MsgBox("Invalid Edit!")
        End If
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