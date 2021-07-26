Public Class frmFindFix
    Dim Uc_InAmt As UCFix = New UCFix
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim Sq As String = " Where rKey = '" & RegKey & "'"
        If cboStation.Text <> "" Then
            Sq = Sq & " and Store = N'" & cboStation.Text & "'"
        End If
        Uc_InAmt.ReportSellByDate(Sq & " and IDate BETWEEN '" & txtSDate.Text & "' AND '" & txtEDate.Text & "'")
        Me.Close()
    End Sub
End Class