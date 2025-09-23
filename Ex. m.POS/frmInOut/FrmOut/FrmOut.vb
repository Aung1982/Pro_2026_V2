Public Class FrmOut
    Private Sub Button16_Click(sender As Object, e As EventArgs) Handles Button16.Click
        Me.Width = 5
        Me.Height = 5
        FrmCustomerSelect.ShowDialog()
        '257, 383
        Me.Width = 257
        Me.Height = 383
    End Sub

    Private Sub FrmOut_Load(sender As Object, e As EventArgs) Handles Me.Load
        FrmCustomerOut.CAID = 0
        FrmCustomerOut.CName = ""

        'FrmCustomerOut.CAID = 0
        'FrmCustomerOut.CName = ""
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Width = 5
        Me.Height = 5
        FrmSupplierOutSelect.ShowDialog()
        Me.Width = 257
        Me.Height = 383
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Me.Width = 5
        Me.Height = 5
        FrmFixedForSelect.ShowDialog()
        Me.Width = 257
        Me.Height = 383
    End Sub


    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Close()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Me.Width = 5
        Me.Height = 5
        FrmExpensesSelect.ShowDialog()
        Me.Width = 257
        Me.Height = 383
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Width = 5
        Me.Height = 5

        ForOtherOutSelect.ShowDialog()
        Me.Width = 257
        Me.Height = 383
    End Sub


    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        Me.Width = 5
        Me.Height = 5
        FrmCB_CATransfer.ShowDialog()
        Me.Width = 257
        Me.Height = 383
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Me.Width = 5
        Me.Height = 5
        FrmExpenseOut.Text = Button6.Text
        FrmExpenseOut.ShowDialog()
        Me.Width = 257
        Me.Height = 383
    End Sub
End Class