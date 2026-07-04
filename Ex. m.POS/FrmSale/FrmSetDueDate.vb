Public Class FrmSetDueDate
    Private Sub FrmSetDueDate_Load(sender As Object, e As EventArgs) Handles Me.Load
        txtYear.Text = Today.Year
        txtMonth.Text = Today.Month
        txtDay.Text = Today.Day

        Me.ControlBox = False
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
            FrmSaleByCustomer.txtDueDate.Text = gDate.ToString("yyyy-MM-dd")
            FrmSaleByCustomer.isDueDate = True
            Me.Close()
        Catch Ex As Exception
            FrmSaleByCustomer.isDueDate = False
            MsgBox("Wrong Due Date: " & ex.Message)
                Exit Sub
            End Try

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        FrmSaleByCustomer.isDueDate = False
        Me.Close()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        isDate()
    End Sub
End Class