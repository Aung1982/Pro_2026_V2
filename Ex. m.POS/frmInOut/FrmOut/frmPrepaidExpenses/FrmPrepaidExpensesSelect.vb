Public Class FrmPrepaidExpensesSelect
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Close()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        With frmPrepaidExpensesOpening
            .Text = Button5.Text
            .ShowDialog()
        End With
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        With frmPrepaidExpenses
            .Text = Button6.Text
            .ShowDialog()
        End With
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        With frmPrepaidExpensesPaid
            .Text = Button1.Text
            .ShowDialog()
        End With
    End Sub
End Class