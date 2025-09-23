Public Class FrmExpensesSelect


    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Close()
        'FrmOut.Show()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        FrmExpenseOut.Text = Button5.Text
        FrmExpenseOut.ShowDialog()
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        FrmExpenseOut.Text = Button6.Text
        FrmExpenseOut.ShowDialog()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        FrmExpenseOut.Text = Button2.Text
        FrmExpenseOut.ShowDialog()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        FrmExpenseOut.Text = Button1.Text
        FrmExpenseOut.ShowDialog()
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        FrmExpenseOut.Text = Button1.Text
        FrmExpenseOut.ShowDialog()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        FrmExpenseOut.Text = Button4.Text
        FrmExpenseOut.ShowDialog()
    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        FrmExpenseOut.Text = Button9.Text
        FrmExpenseOut.ShowDialog()
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        FrmExpenseOut.Text = Button8.Text
        FrmExpenseOut.ShowDialog()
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