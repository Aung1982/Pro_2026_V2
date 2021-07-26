Public Class frmPPriceEdit
    Private Sub FrmPurchaseEdit_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim CStd As Integer = ChangeNumber(txtCurStd.Text)
        If CStd > 0 Then
            lblSg1.Text = Std_Currency
        Else
            lblSg1.Text = "Ks"
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim O_Qty As Double = ChangeNumber(OrgQty.Text)
        'Dim E_Qty As Double = ChangeNumber(txtQty.Text)
        'Dim S_Qty As Double = ChangeNumber(txtStockQty.Text)
        'If O_Qty = E_Qty Then
        '    MsgBox("အရေအတွက်တူနေပါသည် ပြင်မရပါ။")
        '    txtQty.Focus()
        '    txtQty.SelectAll()
        '    Exit Sub
        'End If
        'Dim DefQty As Double = O_Qty - E_Qty

        'If E_Qty > O_Qty Then
        '    MsgBox("အဝယ်အရေအတွက်ထက် အဝယ်ပြင်သောအရေအတွက်ကများနေပါသည်။")
        '    txtQty.Focus()
        '    txtQty.SelectAll()
        '    Exit Sub
        'Else
        Dim BPrice As Double = ChangeNumber(txtPrice.Text)
        Dim Cur_Std As Integer = ChangeNumber(txtCurStd.Text)
        UCPRtn.U.EditPurchase(O_Qty, BPrice, Cur_Std)
            Me.Close()
        'End If
    End Sub

    'Private Sub txtQty_TextChanged(sender As Object, e As EventArgs) Handles txtQty.TextChanged, txtPrice.TextChanged
    '    Dim P_Price As Double = ChangeNumber(txtPrice.Text)
    '    Dim E_Qty As Double = ChangeNumber(txtQty.Text)
    '    txtAmt.Text = P_Price * E_Qty
    'End Sub
End Class