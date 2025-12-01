Public Class FrmFixedForSelect
    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        'Me.Close()
        FrmSaYanForFixedAst.ShowDialog()
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        'Me.Close()
        FrmFixedAssets.ShowDialog()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Close()
        'FrmOut.Show()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        FrmFixedOpening.ShowDialog()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        FrmFixedConsignPaid.ShowDialog()
    End Sub
End Class