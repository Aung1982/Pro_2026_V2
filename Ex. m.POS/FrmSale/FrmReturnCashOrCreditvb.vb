Public Class FrmReturnCashOrCreditvb
    Public isCredit As Boolean
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        isCredit = False
        Me.Close()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        isCredit = True
        Me.Close()
    End Sub

    Private Sub FrmIsRePrintYesNo_Load(sender As Object, e As EventArgs) Handles Me.Load
        isCredit = False
        Me.ControlBox = False
    End Sub
End Class

