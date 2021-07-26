Public Class FrmFindOutAmt
    Dim Uc_InAmt As UCOthOut = New UCOthOut
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim Sq As String = " Where rKey = '" & RegKey & "'"
        If cboStation.Text <> "" Then
            Sq = Sq & " and Store = N'" & cboStation.Text & "'"
        End If
        If cboSup.Text <> "" Then
            If Label2.Text = "ဖေါက်သည်" Then
                Sq = Sq & " and S.SAID = (Select Top(1) AID From TblSProfile Where SName = N'" & cboSup.Text & "' and rKey = '" & RegKey & "')"
            Else
                Sq = Sq & " and Abt = '" & cboSup.Text & "'"
            End If
        End If

        If UCOthIn.DoSle = "Supplier" Then
            Sq = Sq & "  and S.SAID > '0'"
        Else
            Sq = Sq & "  and S.SAID = '0'"
        End If

        Uc_InAmt.ReportSellByDate(Sq & " and S.IDate BETWEEN '" & txtSDate.Text & "' AND '" & txtEDate.Text & "' and OutAmt > 0")
        Me.Close()
    End Sub

    Private Sub FrmFindOutAmt_Load(sender As Object, e As EventArgs) Handles Me.Load
        cboSup.Text = ""
    End Sub
End Class