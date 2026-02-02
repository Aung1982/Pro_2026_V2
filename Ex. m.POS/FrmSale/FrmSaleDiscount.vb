Public Class FrmSaleDiscount
    Dim UC_Sale As UCSale = New UCSale
    Private _toolTip As New ToolTip()
    Public Shared SetBank As Boolean
    Private isDisKDownAmt As Double
    Private isDiscountKDownAmt As Double
    Private Sub ToolTpLoad()
        _toolTip.Active = True
        _toolTip.AutoPopDelay = 5000
        _toolTip.IsBalloon = True
        _toolTip.InitialDelay = 100
        _toolTip.ToolTipIcon = ToolTipIcon.Info

        _toolTip.SetToolTip(txtDiscount, "ENTER (Set Discount),F1 (Sale Not Print),F2 (Sale and Print),F3 (Find Stock),F7 (Sale with Customer),F8 (Save Draft).")
        _toolTip.SetToolTip(txtDisP, "ENTER (Set Discount),F1 (Sale Not Print),F2 (Sale and Print),F3 (Find Stock),F7 (Sale with Customer),F8 (Save Draft).")
    End Sub

    Private Sub txtDiscount_MouseDown(sender As Object, e As KeyEventArgs) Handles txtDiscount.KeyDown
        Select Case e.KeyData
            Case Keys.F10
                Dim BName As String = ""
                With FrmSetBankAcc
                    .ShowDialog()
                    If .SaleDone = False Then Exit Sub
                    BName = .cboBankAcc.Text
                    Dim CAmt As Double = ChangeNumber(.txtCash.Text)
                    Dim BAmt As Double = ChangeNumber(.txtBankAmt.Text)
                    Dim V_Cash As String = Tpc(CAmt + BAmt)
                    Dim v_Change As String = Tpc((CAmt + BAmt) - UCSale.Sale_NetTotal_)
                    UC_Sale.SaveToPurchase(.chkPrint.Checked, BName, v_Change, V_Cash, CAmt, BAmt, 0)
                End With
                Me.Close()
            Case Keys.F2
                Dim v_Change As String = ""
                Dim V_Cash As String = ""
                Dim A_Cash As Double = 0
                Dim d2 As Integer = MessageBox.Show("အရောင်းစာရင်းသွင်းမည်, With Print Press(Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                If d2 = 6 Then
                    If x_VrInChange = True Then
                        With FrmSaleVrChangeTax
                            .txtTotal.Text = UCSale.Sale_NetTotal_ 'tx_Total.Text
                            .txtCash.Text = UCSale.Sale_NetTotal_ 'tx_Total.Text
                            .ShowDialog()
                            v_Change = Tpc(ChangeNumber(.txtChange.Text))
                            V_Cash = Tpc(ChangeNumber(.txtCash.Text))
                            A_Cash = ChangeNumber(.txtTotal.Text)
                            If .SaleDone = False Then Exit Sub
                        End With
                    End If
                    UC_Sale.SaveToPurchase(True, "CASH", "", V_Cash, A_Cash, 0, 0)
                    Me.Close()
                End If

            Case Keys.F1
                Dim d2 As Integer = MessageBox.Show("အရောင်းစာရင်းသွင်းမည်, Without Print Press(Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                If d2 = 6 Then
                    Dim A_Cash As Double = UCSale.Sale_NetTotal_ ' ChangeNumber(UCSale.tx_Total.Text)
                    Dim V_Cash As String = Tpc(UCSale.Sale_NetTotal_) ' ChangeNumber(UCSale.tx_Total.Text))
                    UC_Sale.SaveToPurchase(False, "CASH", "", V_Cash, A_Cash, 0, 0)
                    Me.Close()
                End If
            Case Keys.F7

                If UCSale.CustID <> 0 Then
                    UC_Sale.CustSale()
                Else
                    MsgBox("Select Customer!")
                End If
                Me.Close()
            Case Keys.Enter
                DisKeyDown()
                Me.Close()
        End Select
    End Sub
    Private Sub DisKeyDown()
        Dim Discount_ As Double = ChangeNumber(txtDiscount.Text)
        isDiscountKDownAmt = Discount_
        Dim DisRate As Double = 0
        UCSale.DoDisEnter = True
        DisRate = (100 * Discount_) / UCSale.Sale_SubTotal_
        For i As Integer = 0 To UCSale.dt_Src.Rows.Count - 1
            With UCSale.dt_Src.Rows(i)
                If .Item("isFOC") = 0 Then .Item("Discount") = DisRate
            End With
        Next
        UC_Sale.AddingToDgv()
    End Sub
    Private Sub txtDisP_MouseDown(sender As Object, e As KeyEventArgs) Handles txtDisP.KeyDown
        Select Case e.KeyData
            Case Keys.F10
                Dim BName As String = ""
                With FrmSetBankAcc
                    .ShowDialog()
                    If .SaleDone = False Then Exit Sub
                    BName = .cboBankAcc.Text
                    Dim CAmt As Double = ChangeNumber(.txtCash.Text)
                    Dim BAmt As Double = ChangeNumber(.txtBankAmt.Text)
                    Dim V_Cash As String = Tpc(CAmt + BAmt)
                    Dim v_Change As String = Tpc((CAmt + BAmt) - UCSale.Sale_NetTotal_)
                    UC_Sale.SaveToPurchase(.chkPrint.Checked, BName, v_Change, V_Cash, CAmt, BAmt, 0)
                End With
                Me.Close()
            Case Keys.F2
                Dim v_Change As String = ""
                Dim V_Cash As String = ""
                Dim A_Cash As Double = 0
                Dim d2 As Integer = MessageBox.Show("အရောင်းစာရင်းသွင်းမည်, With Print Press(Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                If d2 = 6 Then
                    If x_VrInChange = True Then
                        With FrmSaleVrChangeTax
                            .txtTotal.Text = UCSale.Sale_NetTotal_ 'tx_Total.Text
                            .txtCash.Text = UCSale.Sale_NetTotal_ 'tx_Total.Text
                            .ShowDialog()
                            v_Change = Tpc(ChangeNumber(.txtChange.Text))
                            V_Cash = Tpc(ChangeNumber(.txtCash.Text))
                            A_Cash = ChangeNumber(.txtTotal.Text)
                            If .SaleDone = False Then Exit Sub
                        End With
                    End If
                    'UC_Sale.SaveToPurchase(True, v_Change, True, "", A_Cash, 0)
                    'Dim V_Cash As String = Tpc(ChangeNumber(.txtCash.Text))
                    UC_Sale.SaveToPurchase(True, "CASH", "", V_Cash, A_Cash, 0, 0)
                    Me.Close()
                End If

            Case Keys.F1
                Dim d2 As Integer = MessageBox.Show("အရောင်းစာရင်းသွင်းမည်, Without Print Press(Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                If d2 = 6 Then
                    Dim A_Cash As Double = UCSale.Sale_NetTotal_ ' ChangeNumber(UCSale.tx_Total.Text)
                    Dim V_Cash As String = Tpc(UCSale.Sale_NetTotal_) ' ChangeNumber(UCSale.tx_Total.Text))
                    UC_Sale.SaveToPurchase(False, "CASH", "", V_Cash, A_Cash, 0, 0)
                    Me.Close()
                End If
            Case Keys.F7

                If UCSale.CustID <> 0 Then
                    UC_Sale.CustSale()
                Else
                    MsgBox("Select Customer!")
                End If
                Me.Close()
            Case Keys.Enter
                DisPKeyDown()
                Me.Close()
        End Select
    End Sub
    Private Function ChkDisSet() As Boolean
        Dim D_Amt As Double = ChangeNumber(txtDiscount.Text)
        Dim Dp_Amt As Double = ChangeNumber(txtDisP.Text)
        If D_Amt <> isDiscountKDownAmt Or Dp_Amt <> isDisKDownAmt Then
            Return True
        Else
            Return False
        End If
    End Function
    Private Sub DisPKeyDown()
        'Dim SubTotal_ As Double = ChangeNumber(lblSubTotal.Text)
        Dim DisRate As Double = ChangeNumber(txtDisP.Text)
        isDisKDownAmt = DisRate
        UCSale.DoDisEnter = True
        For i As Integer = 0 To UCSale.dt_Src.Rows.Count - 1
            With UCSale.dt_Src.Rows(i)
                If .Item("isFOC") = 0 Then .Item("Discount") = DisRate
            End With
        Next
        UC_Sale.AddingToDgv()
    End Sub
    Private Sub FrmSaleDiscount_Load(sender As Object, e As EventArgs) Handles Me.Load
        txtDiscount.Text = UCSale.Sale_Dis_
        isDisKDownAmt = 0
        isDiscountKDownAmt = 0
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim DisRate As Double = ChangeNumber(txtDisP.Text)
        If DisRate > 0 Then
            DisPKeyDown()
        Else
            DisKeyDown()
        End If
        Me.Close()
    End Sub
End Class