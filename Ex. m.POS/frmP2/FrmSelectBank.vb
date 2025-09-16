Public Class FrmSelectBank
    Public SaleDone As Boolean
    Dim img_Printer As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\Other\printer.png")

    Private Sub FrmSelectBank_Load(sender As Object, e As EventArgs) Handles Me.Load
        PicrEDate.BackgroundImage = img_Printer


        cboBankName.DataSource = CashAccount_Table 'Get_BankCADataTable(1, LoginCashAccount, False)
        cboBankName.DisplayMember = "Account"

        SaleDone = False
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click

        Dim CAmt As Double = ChangeNumber(txtCash.Text)
        Dim BAmt As Double = ChangeNumber(txtBankAmt.Text)
        Dim TAmt As Double = ChangeNumber(txtTotal.Text)
        If (CAmt + BAmt) <> TAmt Then
            MsgBox("ငွေ Amount မကိုက်ပါ။")
            Exit Sub
        Else
            If cboBankName.Text = "" Then
                MsgBox("ဘဏ်အမည် ထည့်ပါ။")
                Exit Sub
            End If
            If cboBankName.Text = "CASH" Then
                MsgBox("ဘဏ်အမည် ရွေးချယ်ပါ။")
                Exit Sub
            End If

            SaleDone = True
            Me.Close()
        End If

    End Sub

    Private Sub Label6_Click(sender As Object, e As EventArgs) Handles Label6.Click
        SaleDone = False
        Me.Close()
    End Sub
End Class