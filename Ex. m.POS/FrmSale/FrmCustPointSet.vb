Public Class FrmCustPointSet
    Public PrvPoint As Double
    Public UsedPoint As Double
    Private Sub FrmCustPointSet_Load(sender As Object, e As EventArgs) Handles Me.Load
        txtTotal.Text = Tp(UCSale.Sale_NetTotal_ + PrvPoint)
        UsedPoint = 0
    End Sub
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim rm As Double = ChangeNumber(txtRemain.Text)
        If rm < 0 Then
            MsgBox("Point အရေအတွက် မှားနေပါသည်။")
            Exit Sub
        End If
        UsedPoint = ChangeNumber(txtUsedPoint.Text)
        Me.Close()
    End Sub

    Private Sub txtUsedPoint_TextChanged(sender As Object, e As EventArgs) Handles txtUsedPoint.TextChanged
        txtRemain.Text = Tp((UCSale.Sale_NetTotal_ + PrvPoint) - ChangeNumber(txtUsedPoint.Text))
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        Me.Close()
    End Sub
End Class