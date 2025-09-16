Public Class FrmSetExRate
    Private Sub txtAmt_KeyDown(sender As Object, e As KeyEventArgs) Handles txtAmt.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Currency_Rate = ChangeNumber(txtAmt.Text)
                If Intr_Condi = True Or SrvCloud = "f" Then
                    Dim M_ As String = "INSERT INTO TblCurrency (Amt,rKey) values ('" & Currency_Rate & "','" & RegKey & "');"
                    'If c_SleCrRate = 1 Then M_ = M_ & InsNoti("Currency rate ပြောင်း", LoginStore & ", Cash Account: " & LoginCashAccount & ". ပေါက်ဈေး " & Currency_Rate)
                    CreateTBL(M_)
                End If
                If SrvCloud = "f" Then
                    Currency_Rate = GetString_to_ID("Select  Top(1) Amt From TblCurrency  Order By AID DESC")
                    Currency_AID = GetString_to_ID("Select  Top(1) AID From TblCurrency  Order By AID DESC")
                Else
                    Dim Max_AID As Integer = GetString_to_ID_off("Select AID From TblCurrency Order By AID DESC LIMIT 1")
                    CreateTBL_Off("INSERT INTO TblCurrency (AID,Amt) values ('" & Max_AID + 1 & "','" & Currency_Rate & "');")

                    Currency_Rate = GetString_to_ID_off("Select  Amt From TblCurrency  Order By AID DESC LIMIT 1")
                    Currency_AID = GetString_to_ID_off("Select  AID From TblCurrency  Order By AID DESC LIMIT 1")
                End If

                UC_POut2.U.lblExRate.Text = CStr(Currency_Rate) & " Ks"
                Me.Close()
        End Select

    End Sub

    Private Sub FrmSetExRate_Load(sender As Object, e As EventArgs) Handles Me.Load
        txtAmt.Text = CStr(Currency_Rate)
    End Sub
End Class