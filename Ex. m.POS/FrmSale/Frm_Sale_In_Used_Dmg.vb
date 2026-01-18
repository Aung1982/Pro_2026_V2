Public Class Frm_Sale_In_Used_Dmg
    Dim UC_Sale As UCSale = New UCSale
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        txtRemark.Text = UnUsedRemove(txtRemark.Text)
        Dim rmk As String = ""
        Select Case Me.Text
            Case "အပျက်စာရင်းသွင်းရန်"
                Me.Close()
                UC_Sale.UsgDmg(2, txtRemark.Text, "အပျက်စာရင်းသွင်းပြီးပါပြီ။")
            Case "အသုံးစာရင်းသွင်းရန်"
                Me.Close()
                UC_Sale.UsgDmg(1, txtRemark.Text, "အသုံးစာရင်းသွင်းပြီးပါပြီ။")

        End Select
    End Sub
End Class