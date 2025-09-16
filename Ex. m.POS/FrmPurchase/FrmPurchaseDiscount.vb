Public Class FrmPurchaseDiscount
    Dim UC_Purchase As UC_P2 = New UC_P2
    Private _toolTip As New ToolTip()
    Public Shared SetBank As Boolean
    Private Sub ToolTpLoad()
        _toolTip.Active = True
        _toolTip.AutoPopDelay = 5000
        _toolTip.IsBalloon = True
        _toolTip.InitialDelay = 100
        _toolTip.ToolTipIcon = ToolTipIcon.Info

        '_toolTip.SetToolTip(txtDiscount, "ENTER (Set Discount),F1 (Sale Not Print),F2 (Sale and Print),F3 (Find Stock),F7 (Sale with Customer),F8 (Save Draft).")
        '_toolTip.SetToolTip(txtDisP, "ENTER (Set Discount),F1 (Sale Not Print),F2 (Sale and Print),F3 (Find Stock),F7 (Sale with Customer),F8 (Save Draft).")
        _toolTip.SetToolTip(txtDiscount, "ENTER (Set Discount)") ',F1 (Purchase Not Print),F2 (Purchase and Print),F3 (Find Stock),F7 (Sale with Customer),F8 (Save Draft).")
        _toolTip.SetToolTip(txtDisP, "ENTER (Set Discount)") ',F1 (Purchase Not Print),F2 (Purchase and Print),F3 (Find Stock),F7 (Sale with Customer),F8 (Save Draft).")
    End Sub
    Private Sub txtDiscount_MouseDown(sender As Object, e As KeyEventArgs) Handles txtDiscount.KeyDown
        Select Case e.KeyData
            'Case Keys.F11
            '    UC_Purchase.CashByBank(True)
            '    'If St_BankCash = 1 Then
            '    '    If SetBank = True Then
            '    '        UC_POut2.U.chkBankSale.Checked = False
            '    '    Else
            '    '        UC_POut2.U.chkBankSale.Checked = True
            '    '    End If
            '    'Else
            '    '    UC_POut2.U.chkBankSale.Checked = False
            '    'End If
            '    Me.Close()

            'Case Keys.F1 'Keys.F4,
            '    Dim d2 As Integer = MessageBox.Show("အဝယ်စာရင်းသွင်းမည် / အဝယ်ဘောက်ချာမထုတ်ပါ Press(Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            '    If d2 = 6 Then
            '        ToSale(False)
            '    End If
            'Case Keys.F2 'Keys.F4,
            '    Dim d2 As Integer = MessageBox.Show("အဝယ်စာရင်းသွင်းမည် / အဝယ်ဘောက်ချာထုတ်မည် Press(Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            '    If d2 = 6 Then
            '        ToSale(True)
            '    End If
            'Case Keys.F7
            '    UC_Purchase.toCash()
            '    Me.Close()
            Case Keys.Enter
                Dim Discount_ As Double = ChangeNumber(txtDiscount.Text)
                Dim SubTotal_ As Double = ChangeNumber(lblSubTotal.Text)
                Dim DisRate As Double = (100 * Discount_) / SubTotal_
                For i As Integer = 0 To UC_P2.dt_Src.Rows.Count - 1
                    With UC_P2.dt_Src.Rows(i)
                        If .Item("isFOC") = 0 Then
                            Dim d_s As Double = (.Item("BPrice") * DisRate) / 100
                            .Item("BDis") = d_s
                            .Item("Total") = (.Item("BPrice") - d_s) * (.Item("Qty"))
                            .Item("BDisPer") = d_s * (.Item("Qty"))
                        End If
                    End With
                Next
                UC_Purchase.AddingToDgv()
                '  End If
                Me.Close()
        End Select
    End Sub
    Private Sub txtDisP_MouseDown(sender As Object, e As KeyEventArgs) Handles txtDisP.KeyDown
        Select Case e.KeyData
            'Case Keys.F11
            '    UC_Purchase.CashByBank(True)
            '    Me.Close()

            'Case Keys.F1 'Keys.F4,
            '    Dim d2 As Integer = MessageBox.Show("အဝယ်စာရင်းသွင်းမည် / အဝယ်ဘောက်ချာမထုတ်ပါ Press(Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            '    If d2 = 6 Then
            '        ToSale(False)
            '    End If
            'Case Keys.F2 'Keys.F4,
            '    Dim d2 As Integer = MessageBox.Show("အဝယ်စာရင်းသွင်းမည် / အဝယ်ဘောက်ချာထုတ်မည် Press(Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            '    If d2 = 6 Then
            '        Dim PayAmt As Double = ChangeNumber(UC_Purchase.lbl_Total.Text)
            '        UC_Purchase.CashSave(True, "CASH", PayAmt, 0)
            '        'ToSale(True)
            '    End If
            'Case Keys.F7
            '    UC_Purchase.toCash()

            Case Keys.Enter
                Dim Discount_ As Double = 0
                Dim SubTotal_ As Double = ChangeNumber(lblSubTotal.Text)
                Dim DisRate As Double = ChangeNumber(txtDisP.Text)
                For i As Integer = 0 To UC_P2.dt_Src.Rows.Count - 1
                    With UC_P2.dt_Src.Rows(i)
                        If .Item("isFOC") = 0 Then
                            Dim d_s As Double = (.Item("BPrice") * DisRate) / 100
                            .Item("BDis") = d_s
                            .Item("Total") = (.Item("BPrice") - d_s) * (.Item("Qty"))
                            .Item("BDisPer") = d_s * (.Item("Qty"))
                        End If
                    End With
                Next
                UC_Purchase.AddingToDgv()
                '      End If
                Me.Close()
        End Select
    End Sub

End Class