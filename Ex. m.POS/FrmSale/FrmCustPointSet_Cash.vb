'Public Class FrmCustPointSet_Cash
Public Class FrmCustPointSet_Cash
    Public PrvPoint As Double
    Dim UC_Sale As UCSale = New UCSale
    Private Sub FrmCustPointSet_Load(sender As Object, e As EventArgs) Handles Me.Load
        Me.ControlBox = False
        txtTotal.Text = Tp(UCSale.Sale_NetTotal_ + PrvPoint)
        UC_Sale.UsedPoint = 0
        Me.ControlBox = False
    End Sub
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim rm As Double = ChangeNumber(txtRemain.Text)
        If rm < 0 Then
            MsgBox("Point အရေအတွက် မှားနေပါသည်။")
            Exit Sub
        End If
        UC_Sale.UsedPoint = ChangeNumber(txtUsedPoint.Text)
        Me.Close()
        If chkPrint.Checked Then
            UC_Sale.Action_Sale(Keys.F2)
        Else
            UC_Sale.Action_Sale(Keys.F1)
        End If

    End Sub

    Private Sub txtUsedPoint_TextChanged(sender As Object, e As EventArgs) Handles txtUsedPoint.TextChanged
        txtRemain.Text = Tp((UCSale.Sale_NetTotal_ + PrvPoint) - ChangeNumber(txtUsedPoint.Text))
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
    End Sub
End Class
