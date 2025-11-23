Imports Newtonsoft.Json.Linq

Public Class FrmSupplierEditByVr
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
        'Dim clm As String = "OutAmt"
        'Dim clm2 As String = "InAmt"
        'If bankName <> "CASH" Then
        '    clm = "OutAmt_b"
        '    clm2 = "InAmt_b"
        'End If

        If txtVr.Text <> "" And caid_ > 0 Then
            Dim STime As String = Now.TimeOfDay().ToString()
            Dim VNo As String = txtVr.Text

            Dim jsonObjectnew As New JObject()
            jsonObjectnew("caid_") = caid_.ToString
            jsonObjectnew("bankName") = bankName

            jsonObjectnew("pAmt") = pAmt.ToString
            jsonObjectnew("OrgPAmt") = OrgPAmt.ToString
            jsonObjectnew("txtCName") = txtCName.Text
            jsonObjectnew("MeText") = "အဝယ် ဘောက်ချာလိုက်ပေးငွေ ပြင်ဆင်ခြင်း" ' FrmSupplierIn.Text

            jsonObjectnew("txtSDt") = txtSDt.Text
            jsonObjectnew("VNo") = VNo

            jsonObjectnew("LoginStore") = LoginStore

            jsonObjectnew("RegKey") = RegKey
            jsonObjectnew("RegAcNo") = RegAcNo
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/SupplierEditByVr_Add", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then

                    Dim dte1 As String = FrmSupplierOut.txtSDate.Text
                    Dim dte2 As String = FrmSupplierOut.txtEDate.Text
                    FrmSupplierOutPaidByVr.PaidByVoucher(dte1, dte2, caid_, "")

                    Me.Close()
                End If
                MsgBox(responseDictnew("message").ToString)
                Me.Close()
            End If



            'Dim Abt As String = "ဘောက်ချာလိုက် ပေးငွေပြင်ခြင်း"
            'Dim M_ As String = ""
            'Select Case pAmt - OrgPAmt
            '    Case 0
            '    Case > 0
            '        M_ = M_ & "INSERT INTO TblBalance (VNo," & clm & ",SAID,Abt,Remark,Store,rKey,bankName," &
            ' "Type,Title) values (N'" & VNo & "','" & pAmt - OrgPAmt & "','" & caid_ & "',N'" & Abt & "',N'',N'" &
            ' LoginStore & "','" & RegKey & "',N'" & bankName & "','SOutByVou',N'" & FrmSupplierIn.Text & "');"

            '    Case < 0
            '        M_ = M_ & "INSERT INTO TblBalance (VNo," & clm2 & ",SAID,Abt,Remark,Store,rKey,bankName," &
            '          "Type,Title) values (N'" & VNo & "','" & pAmt - OrgPAmt & "','0','0','" & caid_ & "',N'" & Abt & "',N'',N'" &
            '          LoginStore & "','" & RegKey & "',N'" & bankName & "','SOutByVou',N'" & FrmSupplierIn.Text & "');"

            'End Select
            ''TblPurchase Top(200) AID, IDate, VNo, Barcode, StockName, Catg, Qty, Price, Store, SID, rKey, Remark, AVrID, UName, FPrice, CuryRate, ExpDate, rRemark, bankName, SubCatg, BrdnName, isReturn,
            ''             isCreditPurchase, Staff, Counter, Cashier, Device, isConsig, ITime, RQty, RDate, VrPaid, Division, Town

            'M_ = M_ & "UPDATE TblPurchase SET VrPaid =  '" & pAmt & "' WHERE AID  IN "
            'M_ = M_ & "(SELECT TOP(1) AID FROM TblPurchase  WHERE IDate = '" & txtSDt.Text & "' and VNo = N'" & txtVr.Text
            'M_ = M_ & "' and SID = '" & CAID.Text & "' and rKey = '" & RegKey & "' ORDER BY AID ASC);"

            'M_ = M_ & "INSERT INTO TblLog (Action,Usr,rKey,Remark) values (N'" & "ဘောက်ချာလိုက် ကုန်သွင်းသူ ပေးငွေ ပြင်ခြင်း" & "',N'" & RegAcNo & "','" & RegKey &
            '        "',N'ကုန်သွင်းသူအမည် ၊ " & txtCName.Text & "');"

            'If CreateTBL(M_) = True Then

            '    'Dim Sq As String = " Where S.rKey = '" & RegKey & "'"
            '    'Sq = Sq & " and S.SID = '" & caid_ & "'"

            '    Dim dte1 As String = FrmSupplierOut.txtSDate.Text
            '    Dim dte2 As String = FrmSupplierOut.txtEDate.Text
            '    FrmSupplierOutPaidByVr.PaidByVoucher(dte1, dte2, caid_, "")
            '    'FrmSupplierOutPaidByVr.PaidByVoucher(Sq & " and S.IDate BETWEEN '" & dte1 & "' AND '" & dte2 & "'")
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
        'CashAccount_Table = sp_getCashAccountCashBankAmount()
        'CashAccount_Table = Api_DtTable("http://" & ApiUrl & "/api/Shop/sp_getCashAccountCashBankAmount/" & DbName & "/" & RegKey & "/" & LoginCashAccount.Replace("/", "^") & "/" & LoginStore.Replace("/", "^"))
        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("LoginCashAccount") = LoginCashAccount
        jsonObject("LoginStore") = LoginStore
        Dim jsonToSend As String = jsonObject.ToString()
        Dim api As ApiResult = PostJsonToApi_DT("Shop/sp_getCashAccountCashBankAmount_2", jsonToSend)
        If api.Success Then
            CashAccount_Table = api.Table
        Else
            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
            'Exit Sub
        End If
        cboBankName.DataSource = CashAccount_Table
        cboBankName.DisplayMember = "Account"
        cboBankName.Text = "CASH"
        'Dim bTable As DataTable = Get_BankCADataTable(1, LoginCashAccount, True)
        'cboBankName.DataSource = bTable
        'cboBankName.DisplayMember = "Account"
        'cboBankName.Text = "CASH"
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
