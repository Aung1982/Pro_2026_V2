Public Class FrmSetExRate
    Private Sub txtAmt_KeyDown(sender As Object, e As KeyEventArgs) Handles txtAmt.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Currency_Rate = ChangeNumber(txtAmt.Text)
                CreateTBL("INSERT INTO TblCurrency (Amt,rKey) values ('" & Currency_Rate & "','" & RegKey & "');")
                Currency_Rate = GetString_to_Double_off("Select Top(1) Amt From TblCurrency") ' ds.Tables("Cat").Rows(0).Item("Amt").ToString
                Currency_AID = GetString_to_Double_off("Select Top(1) AID From TblCurrency") 'ds.Tables("Cat").Rows(0).Item("AID").ToString
                'GetCurrencyData()
                UC_POut2.U.lblExRate.Text = CStr(Currency_Rate) & " Ks"
                'UC_P2.SelectedCurrency = Std_Currency
                'UCPurchaseSetting.U.lblCurInfo2.Text = "၁ " & Std_Currency & " သည် မြန်မာငွေ " & Currency_Rate & " ကျပ်ပေါက်ဈေးဖြစ်သည်။"
                Me.Close()
        End Select

    End Sub

    Private Sub FrmSetExRate_Load(sender As Object, e As EventArgs) Handles Me.Load
        txtAmt.Text = CStr(Currency_Rate)
    End Sub
End Class