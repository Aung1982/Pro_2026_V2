Public Class FrmOutEditAmt
    Dim Uc_InAmt As UCSupplierCredit = New UCSupplierCredit
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        txtRemark.Text = txtRemark.Text.Trim
        txtRemark.Text = txtRemark.Text.Replace(vbCrLf, " ")
        txtRemark.Text = txtRemark.Text.Replace("'", "")
        txtRemark.Text = txtRemark.Text.Replace("""", "")

        Dim STime As String = Now.TimeOfDay().ToString()
        If AID.Text <> "" Then

            Dim A1 As Double = ChangeNumber(txtCash.Text)
            Dim A2 As Double = ChangeNumber(txtCashC.Text)
            Dim A3 As Double = ChangeNumber(txtCashBank.Text)
            Dim A4 As Double = ChangeNumber(txtOutAmt.Text)
            Dim A5 As Double = ChangeNumber(txtOutAmtC.Text)
            Dim A6 As Double = ChangeNumber(txtOutAmtBank.Text)

            Dim M_ As String = ""
            Dim aid_ As Integer = ChangeNumber(CAID.Text)

            M_ = M_ & "Update TblBalance Set InAmt = '" & A1 & "',InAmtC = '" & A2 & "',InAmt_b = '" & A3 & "',Remark = N'" &
                        txtRemark.Text & "',OutAmt = '" & A4 & "',OutAmtC = '" & A5 & "',OutAmt_b = N'" &
                        A6 & "' Where rKey = '" & RegKey & "' and AID = '" & AID.Text & "';"

            M_ = M_ & "INSERT INTO TblLog (Action,Usr,rKey,Remark) values (N'" & "ကုန်သွင်းသူပေးငွေ ပြင်ခြင်း" & "',N'" & RegAcNo & "','" & RegKey &
                    "',N'ကုန်သွင်းသူအမည် ၊ " & txtSupplier.Text & "');"
            '##############

            If CreateTBL(M_) = True Then
                Dim Sq As String = " Where S.rKey = '" & RegKey & "'"
                If aid_ > 0 Then
                    Sq = Sq & " and S.SAID = '" & aid_ & "'"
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