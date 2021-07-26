Public Class FrmOutEditAmt
    Dim Uc_InAmt As UCOthOut = New UCOthOut
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If AID.Text <> "" Then
            'TblBalance AID, IDate, VNo, InAmt, OutAmt, InAmtC, OutAmtC, DisAmt, DisAmtC, SAID, CAID, Abt, Remark, CrAID, CrRate, rKey
            Dim Amt As Double = ChangeNumber(txtCash.Text)
            Dim Disc As Double = ChangeNumber(txtDisc.Text)
            Dim AmtC As Double = ChangeNumber(txtCashC.Text)
            Dim DiscC As Double = ChangeNumber(txtDiscC.Text)
            Dim M_ As String = ""
            M_ = M_ & "Update TblBalance Set OutAmt = '" & Amt & "',DisAmt = '" & Disc & "',Abt = N'" & CboAbt.Text & "',Remark = N'" & txtRemark.Text & "',Store = N'" & cboStation.Text
            M_ = M_ & "',OutAmtC = '" & AmtC & "',DisAmtC = '" & DiscC & "',IDate = '" & txtDate.Text
            M_ = M_ & "' Where rKey = '" & RegKey & "' and AID = '" & AID.Text & "';"
            If Amt > 0 Then M_ = M_ & "Update TblCounterInOut Set IDate = '" & txtDate.Text & "',OutAmt = '" & (Amt - Disc) & "',Abt = N'" & CboAbt.Text & "' Where blAID = '" & AID.Text & "' and rKey = '" & RegKey & "';"
            If CreateTBL(M_) = True Then
                Dim Sq As String = " Where rKey = '" & RegKey & "'"
                If CAID.Text <> "" Then Sq = Sq & " and S.SAID = '" & AID.Text & "'"
                Uc_InAmt.ReportSellByDate(Sq & " and S.IDate BETWEEN '" & FrmFindOutAmt.txtSDate.Text & "' AND '" & FrmFindOutAmt.txtEDate.Text & "' and (OutAmt > 0 or OutAmtC > 0)")
                Me.Close()
            Else
                MsgBox("Fail!")
                Me.Close()
            End If
        Else
            MsgBox("Invalid Edit!")
        End If
    End Sub


    Private Sub FrmOutEditAmt_Load(sender As Object, e As EventArgs) Handles Me.Load
        'Try
        '    Dim DD As Integer = AboutOut_Table.Rows.Count
        'Catch ex As Exception
        '    Get_AboutTitleOut()
        'End Try
        If AboutOut_Table.Rows.Count = 0 Then
            Get_AboutTitleOut()
        End If
        CboAbt.DataSource = AboutOut_Table
        CboAbt.DisplayMember = "Abt"
    End Sub



End Class