Public Class FrmFindInAmt
    Dim Uc_InAmt As UCOthIn = New UCOthIn
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Dim Sq As String = " Where rKey = '" & RegKey & "'"
        If cboStation.Text <> "" Then
            Sq = Sq & " and Store = N'" & cboStation.Text & "'"
        End If

        If cboCust.Text <> "" Then
            If Label2.Text = "ဖေါက်သည်" Then
                Sq = Sq & " and S.CAID = (Select Top(1) AID From TblCProfile Where CName = N'" & cboCust.Text & "' and rKey = '" & RegKey & "')"
            Else
                Sq = Sq & "  and Abt = N'" & cboCust.Text & "'"
            End If
        End If
        If UCOthIn.DoSle = "Customer" Then
            Sq = Sq & "  and S.CAID > '0'"
        Else
            Sq = Sq & "  and S.CAID = '0'"
        End If
        Uc_InAmt.ReportSellByDate(Sq & " and S.IDate BETWEEN '" & txtSDate.Text & "' AND '" & txtEDate.Text & "' and InAmt > 0")
        Me.Close()
    End Sub

    Private Sub FrmFindInAmt_Load(sender As Object, e As EventArgs) Handles Me.Load
        cboCust.Text = ""
    End Sub
End Class