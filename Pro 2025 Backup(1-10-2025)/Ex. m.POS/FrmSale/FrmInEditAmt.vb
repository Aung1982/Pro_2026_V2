Public Class FrmInEditAmt
    Dim Uc_InAmt As UCCredit = New UCCredit
    Private Sub uiBtnAdd_Click(sender As Object, e As EventArgs) Handles uiBtnAdd.Click
        txtRemark.Text = UnUsedRemove(txtRemark.Text)
        If AID.Text <> "" Then
            Dim STime As String = Now.TimeOfDay().ToString()
            Dim InAmt As Double = ChangeNumber(txtCash.Text)
            Dim InAmt_b As Double = ChangeNumber(txtCashByBank.Text)
            Dim Dis As Double = ChangeNumber(txtDiscount.Text)

            Dim OutAmt As Double = ChangeNumber(txtOutAmt.Text)
            Dim OutAmt_b As Double = ChangeNumber(txtOutAmtBank.Text)

            Dim M_ As String = ""
            Dim aid_ As Integer = ChangeNumber(CAID.Text)

            M_ = M_ & "Update TblBalance Set InAmt = '" & InAmt & "',DisAmt = '" & Dis & "',Remark = N'" & txtRemark.Text & "',InAmt_b = '" & InAmt_b &
         "',OutAmt = '" & OutAmt & "',OutAmt_b= '" & OutAmt_b & "' Where rKey = '" & RegKey & "' and AID = '" & AID.Text & "';"

            Dim VNo As String = txtVrNo.Text

            'Dim DefAmt As Double = ChangeNumber(txtOrgAmt.Text) - Amt
            'If DefAmt > 0 Then
            '    If txtByVr.Text = "By Vr Cash" And aid_ > 0 And VNo <> "" Then
            '        M_ = M_ & ";With cte as (Select Case Top(1) AID FROM TblSale WHERE  VNo = N'" & VNo
            '        M_ = M_ & "' and CID = '" & aid_ & "' and rKey = '" & RegKey & "' ORDER BY AID DESC) Update cte SET VrPaid = VrPaid + '" & DefAmt & "';"
            '    End If
            'Else
            '    If txtByVr.Text = "By Vr Cash" And aid_ > 0 And VNo <> "" Then
            '        M_ = M_ & ";With cte as (Select Case Top(1) AID FROM TblSale WHERE  VNo = N'" & VNo
            '        M_ = M_ & "' and CID = '" & aid_ & "' and rKey = '" & RegKey & "' ORDER BY AID DESC) Update cte SET VrPaid = VrPaid - '" & DefAmt & "';"
            '    End If
            'End If

            M_ = M_ & "INSERT INTO TblLog (Action,Usr,rKey,Remark) values (N'ဖေါက်သည်မှ ပေးငွေ ပြင်ခြင်း',N'" & RegAcNo & "','" & RegKey & "',N'ဝယ်သူအမည် ၊ " & txtCustomer.Text & "');"

            If CreateTBL(M_) = True Then
                Dim Sq As String = " Where S.rKey = '" & RegKey & "'"
                If aid_ > 0 Then
                    Sq = Sq & " and S.CAID = '" & aid_ & "'"
                End If
                Dim dte1 As String = Uc_InAmt.lbl_SDate.Text
                Dim dte2 As String = Uc_InAmt.lbl_EDate.Text
                Uc_InAmt.FindInAmtRcd(Sq & " and S.IDate BETWEEN '" & dte1 & "' AND '" & dte2 & "'") ' and S.InAmt <> 0
                Me.Close()
            Else
                MsgBox("Fail!")
                Me.Close()
            End If
        Else
            MsgBox("Invalid Edit!")
        End If
    End Sub

End Class