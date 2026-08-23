Public Class FrmPurchaseDiscount
    Dim UC_Purchase As UCPurchase = New UCPurchase
    Private _toolTip As New ToolTip()
    Public Shared SetBank As Boolean
    Private Sub ToolTpLoad()
        _toolTip.Active = True
        _toolTip.AutoPopDelay = 5000
        _toolTip.IsBalloon = True
        _toolTip.InitialDelay = 100
        _toolTip.ToolTipIcon = ToolTipIcon.Info

        _toolTip.SetToolTip(txtDiscount, "ENTER (Set Discount)") ',F1 (Purchase Not Print),F2 (Purchase and Print),F3 (Find Stock),F7 (Sale with Customer),F8 (Save Draft).")
        _toolTip.SetToolTip(txtDisP, "ENTER (Set Discount)") ',F1 (Purchase Not Print),F2 (Purchase and Print),F3 (Find Stock),F7 (Sale with Customer),F8 (Save Draft).")
    End Sub
    Private Sub txtDiscount_MouseDown(sender As Object, e As KeyEventArgs) Handles txtDiscount.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                DisKeyDown()
        End Select
    End Sub
    Private Sub DisKeyDown()
        Dim Discount_ As Double = ChangeNumber(txtDiscount.Text)
        Dim SubTotal_ As Double = ChangeNumber(lblSubTotal.Text)
        Dim DisRate As Double = (100 * Discount_) / SubTotal_
        For i As Integer = 0 To UC_Purchase.dt_Src.Rows.Count - 1
            With UC_Purchase.dt_Src.Rows(i)
                If .Item("isFOC") = 0 Then
                    Dim d_s As Double = (.Item("BPrice") * DisRate) / 100
                    .Item("BDis") = d_s
                    .Item("Total") = (.Item("BPrice") - d_s) * (.Item("Qty"))
                    .Item("BDisPer") = d_s * (.Item("Qty"))
                End If
            End With
        Next
        UC_Purchase.AddingToDgv()
    End Sub
    Private Sub txtDisP_MouseDown(sender As Object, e As KeyEventArgs) Handles txtDisP.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                SetDisPer()
        End Select
    End Sub
    Private Sub SetDisPer()
        Dim Discount_ As Double = 0
        Dim SubTotal_ As Double = ChangeNumber(lblSubTotal.Text)
        Dim DisRate As Double = ChangeNumber(txtDisP.Text)
        For i As Integer = 0 To UC_Purchase.dt_Src.Rows.Count - 1
            With UC_Purchase.dt_Src.Rows(i)
                If .Item("isFOC") = 0 Then
                    Dim d_s As Double = (.Item("BPrice") * DisRate) / 100
                    .Item("BDis") = d_s
                    .Item("Total") = (.Item("BPrice") - d_s) * (.Item("Qty"))
                    .Item("BDisPer") = d_s * (.Item("Qty"))
                End If
            End With
        Next
        UC_Purchase.AddingToDgv()
    End Sub
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim DisRate As Double = ChangeNumber(txtDisP.Text)
        If DisRate > 0 Then
            SetDisPer()
        Else
            DisKeyDown()
        End If
        Me.Close()
    End Sub

    Private Sub FrmPurchaseDiscount_Load(sender As Object, e As EventArgs) Handles Me.Load
        Me.ControlBox = False
    End Sub
End Class