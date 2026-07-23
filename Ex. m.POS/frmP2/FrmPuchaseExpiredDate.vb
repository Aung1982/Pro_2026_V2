Public Class FrmPuchaseExpiredDate
    Public ExpDate As String
    Private Sub AddExpiredDate()
        ExpDate = ""
        'If is_ExpiredUsed = True Then
        If txtExpDay.Text <> "ရက်" And txtExpMonth.Text <> "လ" And txtExpYear.Text <> "နှစ်" And txtExpDay.Text <> "" And txtExpMonth.Text <> "" And txtExpYear.Text <> "" Then
            Dim eDay As Integer = ChangeNumber(txtExpDay.Text)
            Dim eMonth As Integer = ChangeNumber(txtExpMonth.Text)
            Dim eYear As Integer = ChangeNumber(txtExpYear.Text)
            If DateCheck(eDay, eMonth, eYear) = False Then
                MsgBox("Expire Date ထည့်သွင်းရာတွင်မပြည့်စုံခြင်း (သို့) Date Format မှားနေပါသည် Format(DD/MM/YYYY)")
                txtExpDay.Focus()
                Exit Sub
            End If
            ExpDate = New Date(eYear, eMonth, eDay)
            Me.Close()
        End If
        'End If
    End Sub
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        AddExpiredDate()
    End Sub
    Private Sub txtExpDay_KeyDown(sender As Object, e As KeyEventArgs) Handles txtExpDay.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                txtExpMonth.Text = ""
                txtExpMonth.Focus()
        End Select
    End Sub

    Private Sub txtExpMonth_KeyDown(sender As Object, e As KeyEventArgs) Handles txtExpMonth.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                txtExpYear.Text = ""
                txtExpYear.Focus()
        End Select
    End Sub
    Private Sub txtExpYear_KeyDown(sender As Object, e As KeyEventArgs) Handles txtExpYear.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                AddExpiredDate()
        End Select
    End Sub

#Region "Text Over lay"
    'Expire Date
    Private Sub txtExpDay_TextChanged(sender As Object, e As EventArgs) Handles txtExpDay.TextChanged
        If (txtExpDay.Text = "ရက်") Then
            txtExpDay.ForeColor = Color.Silver
            txtExpDay.Font = Ft11I
        Else
            txtExpDay.ForeColor = Color.Black
            txtExpDay.Font = Ft11b
        End If
    End Sub
    Private Sub txtExpMonth_TextChanged(sender As Object, e As EventArgs) Handles txtExpMonth.TextChanged
        If (txtExpMonth.Text = "လ") Then
            txtExpMonth.ForeColor = Color.Silver
            txtExpMonth.Font = Ft11I
        Else
            txtExpMonth.ForeColor = Color.Black
            txtExpMonth.Font = Ft11b
        End If
    End Sub

    Private Sub txtExpYear_TextChanged(sender As Object, e As EventArgs) Handles txtExpYear.TextChanged
        If (txtExpYear.Text = "နှစ်") Then
            txtExpYear.ForeColor = Color.Silver
            txtExpYear.Font = Ft11I
        Else
            txtExpYear.ForeColor = Color.Black
            txtExpYear.Font = Ft11b
        End If
    End Sub

    Private Sub txtExpDay_MouseDown(sender As Object, e As MouseEventArgs) Handles txtExpDay.MouseDown
        If txtExpDay.Text = "ရက်" Then
            txtExpDay.Text = ""
        End If
    End Sub
    Private Sub txtExpMonth_MouseDown(sender As Object, e As MouseEventArgs) Handles txtExpMonth.MouseDown
        If txtExpMonth.Text = "လ" Then
            txtExpMonth.Text = ""
        End If
    End Sub
    Private Sub txtExpYear_MouseDown(sender As Object, e As MouseEventArgs) Handles txtExpYear.MouseDown
        If txtExpYear.Text = "နှစ်" Then
            txtExpYear.Text = ""
        End If
    End Sub

    Private Sub txtExpDay_GotFocus(sender As Object, e As EventArgs) Handles txtExpDay.GotFocus
        If txtExpDay.Text = "ရက်" Then
            txtExpDay.Text = ""
        End If
    End Sub
    Private Sub txtExpMonth_GotFocus(sender As Object, e As EventArgs) Handles txtExpMonth.GotFocus
        If txtExpMonth.Text = "လ" Then
            txtExpMonth.Text = ""
        End If
    End Sub
    Private Sub txtExpYear_GotFocus(sender As Object, e As EventArgs) Handles txtExpYear.GotFocus
        If txtExpYear.Text = "နှစ်" Then
            txtExpYear.Text = ""
        End If
    End Sub

    Private Sub FrmPuchaseExpiredDate_Load(sender As Object, e As EventArgs) Handles Me.Load
        ExpDate = ""
        txtExpDay.Text = "ရက်"
        txtExpMonth.Text = "လ"
        txtExpYear.Text = "နှစ်"
    End Sub
#End Region
End Class