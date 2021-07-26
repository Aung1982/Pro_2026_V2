Public Class FrmInEditAmt
    Dim Uc_InAmt As UCOthIn = New UCOthIn
    Private Sub uiBtnAdd_Click(sender As Object, e As EventArgs) Handles uiBtnAdd.Click
        If AID.Text <> "" Then
            Dim Amt As Double = ChangeNumber(txtCash.Text)
            Dim Disc As Double = ChangeNumber(txtDisc.Text)
            Dim M_ As String = ""
            M_ = M_ & "Update TblBalance Set InAmt = '" & Amt & "',DisAmt = '" & Disc & "',Abt = N'" & CboAbt.Text & "',Remark = N'" & txtRemark.Text & "',Store = N'" & cboStation.Text
            M_ = M_ & "',IDate = '" & txtDate.Text & "',VNo = N'' Where rKey = '" & RegKey & "' and AID = '" & AID.Text & "';"

            M_ = M_ & "Update TblCounterInOut Set IDate = '" & txtDate.Text & "',InAmt = '" & (Amt - Disc) & "',Abt = N'" & CboAbt.Text & "' Where blAID = '" & AID.Text & "' and rKey = '" & RegKey & "';"
            If CreateTBL(M_) = True Then
                Dim Sq As String = " Where rKey = '" & RegKey & "'"
                If CAID.Text <> "" Then Sq = Sq & " and S.CAID = '" & AID.Text & "'"
                Uc_InAmt.ReportSellByDate(Sq & " and S.IDate BETWEEN '" & FrmFindInAmt.txtSDate.Text & "' AND '" & FrmFindInAmt.txtEDate.Text & "' and InAmt > 0")
                Me.Close()
            Else
                MsgBox("Fail!")
                Me.Close()
            End If
        Else
            MsgBox("Invalid Edit!")
        End If
    End Sub

    Private Sub FrmInEditAmt_Load(sender As Object, e As EventArgs) Handles Me.Load
        'txtDate.Text = LoginDate
    End Sub
End Class