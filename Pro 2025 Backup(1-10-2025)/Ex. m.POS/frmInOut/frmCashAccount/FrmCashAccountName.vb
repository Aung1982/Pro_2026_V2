Public Class FrmCashAccountName
    Private Sub txtAcNo_KeyDown(sender As Object, e As KeyEventArgs) Handles txtCashAcName.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Save()
        End Select
    End Sub
    Private Sub Save()
        txtCashAcName.Text = UnUsedRemove(txtCashAcName.Text)
        If txtCashAcName.Text = "" Then
            MsgBox("Fill Account Name!")
            Exit Sub
        End If
        If cboStore.Text = "" Then
            MsgBox("ဆိုင်/ဆိုင်ခွဲ ?")
            Exit Sub
        End If
        Dim M_ As String = ""
        If AID.Text = "" Then
            'TblCashAccount AID, Store, CashAccount, rKey
            M_ = M_ & "IF NOT EXISTS (SELECT Top(1) CashAccount FROM TblCashAccount" &
            " WHERE CashAccount = N'" & txtCashAcName.Text & "' AND Store = N'" & cboStore.Text & "' AND rKey= '" & RegKey & "') BEGIN " &
                "INSERT INTO TblCashAccount (CashAccount,Store,rKey) values (N'" & txtCashAcName.Text & "',N'" & cboStore.Text & "','" & RegKey & "') End;"
        Else
            Dim c_ As Integer = GetString_to_ID("Select AID From TblCashAccount Where  CashAccount = N'" & txtCashAcName.Text & "' and Store = N'" & cboStore.Text & "' and rKey = '" & RegKey & "'")
            If c_ > 0 Then
                MsgBox("နာမည်တူရှိနေသည် ပြင်မရပါ")
                Exit Sub
            End If
            M_ = "Update TblCashAccount Set CashAccount = N'" & txtCashAcName.Text & "',Store = N'" & cboStore.Text & "' Where AID = '" & AID.Text & "' and rKey = '" & RegKey & "';"
        End If
        If CreateTBL(M_) = True Then
            txtCashAcName.Text = ""
            txtOName.Text = ""
            FrmCashAccount.LoadCashAcName()
            MsgBox("Complete!")
            Me.Close()
        End If
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Save()
    End Sub
End Class