Public Class FrmSetDueDate
    Private Sub FrmSetDueDate_Load(sender As Object, e As EventArgs) Handles Me.Load
        txtYear.Text = Today.Year
        txtMonth.Text = Today.Month
        txtDay.Text = Today.Day
    End Sub

    Private Sub txtDay_KeyDown(sender As Object, e As KeyEventArgs) Handles txtDay.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                isDate()
        End Select
    End Sub

    Private Sub txtMonth_KeyDown(sender As Object, e As KeyEventArgs) Handles txtMonth.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                isDate()
        End Select
    End Sub

    Private Sub txtYear_KeyDown(sender As Object, e As KeyEventArgs) Handles txtYear.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                isDate()
        End Select
    End Sub
    Private Sub isDate()
        Try
            Dim gDate As Date = DateSerial(CInt(ChangeNumber(txtYear.Text)), CInt(ChangeNumber(txtMonth.Text)), CInt(ChangeNumber(txtDay.Text)))
            'dueDate = ",'" & gDate.ToString("yyyy-MM-dd") & "'"
            FrmSaleCustomer.txtDueDate.Text = gDate.ToString("yyyy-MM-dd")
            FrmSaleCustomer.isDueDate = True
            Me.Close()
        Catch Ex As Exception
            FrmSaleCustomer.isDueDate = False
            MsgBox("Wrong Due Date: " & ex.Message)
                Exit Sub
            End Try

    End Sub
End Class