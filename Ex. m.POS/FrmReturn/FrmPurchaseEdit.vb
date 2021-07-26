Public Class FrmPurchaseEdit

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim O_Qty As Double = ChangeNumber(OrgQty.Text)
        Dim E_Qty As Double = ChangeNumber(txtQty.Text)
        Dim S_Qty As Double = ChangeNumber(txtStockQty.Text)
        If O_Qty = E_Qty Then
            MsgBox("အရေအတွက်တူနေပါသည် ပြင်မရပါ။")
            txtQty.Focus()
            txtQty.SelectAll()
            Exit Sub
        End If
        Dim DefQty As Double = O_Qty - E_Qty

        If E_Qty > O_Qty Then
            MsgBox("အဝယ်အရေအတွက်ထက် အဝယ်ပြင်သောအရေအတွက်ကများနေပါသည်။")
            txtQty.Focus()
            txtQty.SelectAll()
            Exit Sub
        Else
            Dim BPrice As Double = ChangeNumber(txtPrice.Text)
            Dim Cur_Std As Integer = ChangeNumber(txtCurStd.Text)
            UCPRtn.U.EditPurchase(E_Qty, BPrice, Cur_Std)
            Me.Close()
        End If
    End Sub

End Class