Public Class FrmSetBankAcc

    Public SaleDone As Boolean
    Dim img_Printer As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\printer.png")

    Private Sub FrmSetBank_Load(sender As Object, e As EventArgs) Handles Me.Load
        SaleDone = False
        PicrEDate.BackgroundImage = img_Printer

        txtCash.Text = "0"
        txtBankAmt.Text = txtTotal.Text

        'Dim bTable As DataTable = Get_BankCADataTable(1, LoginCashAccount, False)
        cboBankAcc.DataSource = CashAccount_Table
        cboBankAcc.DisplayMember = "Account"

    End Sub

    Private Sub txtCash_TextChanged(sender As Object, e As EventArgs) Handles txtCash.TextChanged
        txtBankAmt.Text = ChangeNumber(txtTotal.Text) - ChangeNumber(txtCash.Text)
    End Sub

    Private Sub Label6_Click(sender As Object, e As EventArgs) Handles Label6.Click
        SaleDone = False
        Me.Close()
    End Sub
    Private Sub Paid()
        Dim CashAmt As Double = ChangeNumber(txtCash.Text)
        Dim BankAmt As Double = ChangeNumber(txtBankAmt.Text)
        Dim TotalAmt As Double = ChangeNumber(txtTotal.Text)
        If (TotalAmt <> (CashAmt + BankAmt)) Then
            MsgBox("ကျသင့်ငွေနှင့် ပေးချေငွေမကိုက်ပါ။")
            Exit Sub
        End If
        If BankAmt > 0 Then
            If cboBankAcc.Text = "" Then
                MsgBox("ဘဏ်အမည် ထည့်ပါ။")
                Exit Sub
            End If
            If cboBankAcc.Text = "CASH" Then
                MsgBox("ဘဏ်အမည် ရွေးချယ်ပါ။")
                Exit Sub
            End If
        End If
        SaleDone = True
        Me.Close()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Paid()
    End Sub
    Private Sub cboBankAcc_KeyDown(sender As Object, e As KeyEventArgs) Handles cboBankAcc.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Paid()
        End Select
    End Sub
End Class