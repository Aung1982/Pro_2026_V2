Imports Seagull.BarTender.Print

Public Class FrmStartAppUsing
    Public Success As Integer
    Private Sub FrmStartAppUsing_Load(sender As Object, e As EventArgs) Handles Me.Load
        Success = 0
        lblStartDate.Text = Today.Date.ToString("yyyy-MM-dd")

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        'Success = sp_setAppStarting_String() 'lblStartDate.Text) 'ToString("yyyy-MM-dd"))
        Success = GetDataFromApi("http://" & ApiUrl & "/api/Shop/sp_setAppStarting_String/" & DbName & "/" & RegKey) 'lblStartDate.Text) 'ToString("yyyy-MM-dd"))
        Me.Close()
        'If result = 1 Then
        '    MessageBox.Show("Success: True")
        'Else
        '    MessageBox.Show("Fail: False")
        'End If

    End Sub
End Class