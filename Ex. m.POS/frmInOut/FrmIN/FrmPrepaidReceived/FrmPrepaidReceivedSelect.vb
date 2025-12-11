Public Class FrmPrepaidReceivedSelect
    Private Sub FrmPrepaidReceivedSelect_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        With FrmPrepaidReceivedOpening
            .Text = Button5.Text
            .ShowDialog()
        End With
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        With FrmPrepaidReceived
            .Text = Button6.Text
            .ShowDialog()
        End With
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        With FrmPrepaidReceivedPaid
            .Text = Button1.Text
            .ShowDialog()
        End With
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Close()
    End Sub
End Class