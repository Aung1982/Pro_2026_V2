Public Class FrmOut
    Private Sub Button16_Click(sender As Object, e As EventArgs) Handles Button16.Click
        'Me.Close()
        'FrmCustomerOut.ShowDialog()
        Me.Hide()
        FrmCustomerSelect.ShowDialog()
    End Sub

    Private Sub FrmOut_Load(sender As Object, e As EventArgs) Handles Me.Load
        FrmCustomerOut.CAID = 0
        FrmCustomerOut.CName = ""

        'FrmCustomerOut.CAID = 0
        'FrmCustomerOut.CName = ""
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Hide()
        FrmSupplierOutSelect.ShowDialog()
        'MsgBox("အတည်ဖြစ်မှရေးရန် / currency and consign တွေ ပါနေ")
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        'Me.Close()
        Me.Hide()
        FrmFixedForSelect.ShowDialog()
    End Sub


    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Close()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Me.Hide()
        FrmExpensesSelect.ShowDialog()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        'Me.Close()
        'FrmOtherOut.ShowDialog()
        Me.Hide()
        ForOtherOutSelect.ShowDialog()
    End Sub


    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        Me.Hide()
        FrmCB_CATransfer.ShowDialog()
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        FrmExpenseOut.Text = Button6.Text
        FrmExpenseOut.ShowDialog()
    End Sub
End Class