Public Class FrmPurchaseSupplier
    Private _toolTip As New ToolTip()
    Private Sub ToolTpLoad()
        _toolTip.Active = True
        _toolTip.AutoPopDelay = 5000
        _toolTip.IsBalloon = True
        _toolTip.InitialDelay = 100
        _toolTip.ToolTipIcon = ToolTipIcon.Info
        'Info1 = Info1 & "."
        _toolTip.SetToolTip(txtCash, "ENTER (Save to Purchase).")
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        'frmSupplierSub.ShowDialog()
        frmSupplierSub.txtName.Enabled = True
        frmSupplierSub.txtClrs()
        frmSupplierSub.ShowDialog()

        cboSup.DataSource = Sup_Table
        cboSup.DisplayMember = "SName"
        If Sup_Table.Rows.Count > 0 Then
            Dim GetDta As String = Sup_Table.Rows(0).Item("AID").ToString
            If GetDta <> "" Then
                cboSup.Text = Sup_Table.Rows(0).Item("SName").ToString
                txtRemKs.Text = Sup_Table.Rows(0).Item("Amt").ToString
                If txtCurStd.Text <> "" Then
                    txtRemC.Text = Sup_Table.Rows(0).Item("FrAmt").ToString
                End If
                SID.Text = GetDta
            Else
                txtRemKs.Text = "0"
                txtRemC.Text = "0"
                SID.Text = ""
            End If
        Else
            txtRemKs.Text = "0"
            txtRemC.Text = "0"
            SID.Text = ""
        End If
    End Sub

    Private Sub FrmPurchaseSupplier_Load(sender As Object, e As EventArgs) Handles Me.Load
        ToolTpLoad()
        lblCur.Text = txtCurStd.Text
        If txtCurStd.Text <> "" Then
            Label5.Visible = True
            lblCur.Visible = True
            txtRemC.Visible = True
        Else
            Label5.Visible = False
            lblCur.Visible = False
            txtRemC.Visible = False
        End If
    End Sub

    'Private Sub txtClrs_1()
    '    txtVNo.Text = ""
    '    cboSup.Text = ""
    '    txtRemC.Text = ""
    '    txtRemKs.Text = ""
    'End Sub
    'Private Sub txtClrs_2()
    '    txtSubTotal.Text = "0"
    '    txtDiscount.Text = "0"
    '    txtTotal.Text = "0"
    '    txtCash.Text = "0"
    '    txtRemain.Text = "0"
    '    txtTotalRemain.Text = "0"
    'End Sub
    Private Sub FrmPurchaseCash_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        txtCurStd.Text = ""
    End Sub

    Private Sub cboSup_TextChanged(sender As Object, e As EventArgs) Handles cboSup.TextChanged
        Dim rows As DataRow() = Sup_Table.Select("SName = '" & cboSup.Text & "'")
        If rows.Count > 0 Then
            txtRemKs.Text = rows(0).Item("Amt").ToString
            If txtCurStd.Text <> "" Then
                txtRemC.Text = rows(0).Item("FrAmt").ToString
            End If
            SID.Text = rows(0).Item("AID").ToString
        Else
            txtRemKs.Text = "0"
            txtRemC.Text = "0"
            SID.Text = ""
        End If
    End Sub
    Private Sub CashLabelStd()
        Dim PrvAmt_ As Double = ChangeNumber(txtRemKs.Text)
        If txtCurStd.Text <> "" Then
            PrvAmt_ = ChangeNumber(txtRemC.Text)
        End If
        Dim NetTotal_ As Double = ChangeNumber(txtTotal.Text)
        Dim Cash_ As Double = ChangeNumber(txtCash.Text)

        If NetTotal_ > Cash_ Then
            lbl_Cash.Text = "စရံငွေ"
            lbl_Rem.Text = "ကျန်ငွေ"
            txtRemain.Text = NetTotal_ - Cash_
        Else
            lbl_Cash.Text = "ပေးချေငွေ"
            lbl_Rem.Text = "ကြိုတင်ငွေ"
            txtRemain.Text = Cash_ - NetTotal_
        End If
        If (PrvAmt_ + NetTotal_) > Cash_ Then
            txtTotalRemain.Text = (PrvAmt_ + NetTotal_) - Cash_
            lbl_TotalRem.Text = "စုစုပေါင်းကျန်ငွေ"
        Else
            txtTotalRemain.Text = Cash_ - (PrvAmt_ + NetTotal_)
            lbl_TotalRem.Text = "စုစုပေါင်းကြိုတင်ငွေ"
        End If
    End Sub
    Private Sub sID_TextChanged(sender As Object, e As EventArgs) Handles SID.TextChanged
        CashLabelStd()
    End Sub
    Private Sub txtCash_KeyDown(sender As Object, e As KeyEventArgs) Handles txtCash.KeyDown
        Select Case e.KeyData
            Case Keys.Enter 'Keys.F4,
                'If txtVNo.Text = "" Then
                '    MsgBox("ဘောက်ချာနံပါတ်ထည့်ပါ၊")
                '    Exit Sub
                'End If
                Dim S_AID As Integer = ChangeNumber(SID.Text)
                If S_AID < 1 Then
                    MsgBox("Select Customer!")
                    Exit Sub
                End If
                Dim Cash_ As Double = ChangeNumber(txtCash.Text)
                'Dim DIsAmt As Double = ChangeNumber(txtDiscount.Text)
                UC_P2.U.SaveToPurchase(S_AID, Cash_)
                Me.Close()
        End Select
    End Sub
    Private Sub txtCash_TextChanged(sender As Object, e As EventArgs) Handles txtCash.TextChanged ', txtDiscount.TextChanged
        CashLabelStd()
    End Sub
End Class