Public Class FrmExpensesSelect


    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Close()
        'FrmOut.Show()
    End Sub

    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click
        If cboAbout.Text = "" Then
            MsgBox("Fill title!")
            Exit Sub
        End If
        FrmExpenseOut.Text = cboAbout.Text
        FrmExpenseOut.ShowDialog()
    End Sub

    Private Sub Button11_Click(sender As Object, e As EventArgs) Handles Button11.Click
        FrmExpenseOut.Text = Button11.Text
        FrmExpenseOut.ShowDialog()
    End Sub

End Class