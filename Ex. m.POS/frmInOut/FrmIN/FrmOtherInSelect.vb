Public Class FrmOtherInSelect
    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Me.Width = 5
        Me.Height = 5

        frmOtherIn.Text = Button5.Text
        frmOtherIn.ShowDialog()

        Me.Width = 257
        Me.Height = 368
    End Sub


    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        frmOtherIn.Text = ""
        Me.Close()

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Me.Width = 5
        Me.Height = 5

        frmOtherIn.Text = Button1.Text
        frmOtherIn.ShowDialog()

        Me.Width = 257
        Me.Height = 368
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Width = 5
        Me.Height = 5

        FrmBankHire.Text = Button2.Text
        FrmBankHire.ShowDialog()

        Me.Width = 257
        Me.Height = 368
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click

        Me.Width = 5
        Me.Height = 5

        FrmBankHireOpening.ShowDialog()

        Me.Width = 257
        Me.Height = 368
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click

        Me.Width = 5
        Me.Height = 5

        FrmPrepaidReceivedSelect.ShowDialog()

        Me.Width = 257
        Me.Height = 368
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Me.Width = 5
        Me.Height = 5

        FrmCapitalIn.ShowDialog()

        Me.Width = 257
        Me.Height = 368
    End Sub
End Class