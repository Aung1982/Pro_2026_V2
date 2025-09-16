Public Class FrmSaleVrChangeTax
    Dim UC_Sale As UCSale = New UCSale
    Public SaleDone As Boolean
    Private Sub txtCash_TextChanged(sender As Object, e As EventArgs) Handles txtCash.TextChanged
        calTotal()
    End Sub
    Private Sub calTotal()
        Dim Tax As Double = ChangeNumber(txtTax.Text)
        Dim SubTotal As Double = ChangeNumber(lblSubTotal.Text)
        Dim Discount As Double = ChangeNumber(txtDiscount.Text)
        Dim Total As Double = (SubTotal + Tax) - Discount
        Dim Cash As Double = ChangeNumber(txtCash.Text)
        txtTotal.Text = Tp(Total)
        If Cash >= Total Then
            txtChange.Text = Tp(Cash - Total)
        Else
            txtChange.Text = "0"
        End If

    End Sub
    Private Sub txtCash_KeyDown(sender As Object, e As KeyEventArgs) Handles txtCash.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Dim Cash As Double = ChangeNumber(txtCash.Text)
                Dim Total As Double = ChangeNumber(txtTotal.Text)
                If Cash >= Total Then
                    SaleDone = True
                    Me.Close()
                Else
                    MsgBox("Fill Amount")
                    Exit Sub
                End If
        End Select
    End Sub

    Private Sub FrmSaleVrChange_Load(sender As Object, e As EventArgs) Handles Me.Load
        SaleDone = False
        txtCash.Focus()
        txtCash.SelectAll()
        txtDiscount.Text = Tp(UCSale.Sale_Dis_)
        txtTax.Text = Tp(UCSale.Sale_Tax_) 'FrmSaleDiscount.txtTax.Text
        lblSubTotal.Text = Tp(UCSale.Sale_SubTotal_) ' FrmSaleDiscount.lblSubTotal.Text
        txtOrgDis.Text = Tp(UCSale.Sale_Dis_) ' txtDiscount.Text
        txtFOC.Text = Tp(UCSale.Sale_Foc_)
        txtTax.Text = Tp(UCSale.Sale_Tax_)
        txtTotal.Text = Tp(UCSale.Sale_NetTotal_)
        txtChange.Text = "0"
        If is_TaxInclude And get_TaxPer > 0 Then
            'Me.Width = 504
            Me.Height = 484

            lblTax.Text = "Tax (" & get_TaxPer & ") %"
            lblTax.Visible = True
            txtTax.Visible = True
            pnlTax.Visible = True

            lblTotal.Location = New Point(6, 148)
            txtTotal.Location = New Point(188, 138)
            pnlTotal.Location = New Point(0, 197)

            lblCash.Location = New Point(6, 212)
            txtCash.Location = New Point(188, 202)
            pnlCash.Location = New Point(0, 262)

            lblChange.Location = New Point(6, 278)
            txtChange.Location = New Point(188, 268)
            pnlChange.Location = New Point(0, 330)

            btnOk.Location = New Point(2, 334)
            pnlOk.Location = New Point(0, 408)

            btnCancel.Location = New Point(2, 419)
            pnlCancel.Location = New Point(2, 482)
        Else
            lblTax.Visible = False
            txtTax.Visible = False
            pnlTax.Visible = False

            'Me.Width = 504
            Me.Height = 429

            lblTotal.Location = New Point(6, 84)
            txtTotal.Location = New Point(188, 74)
            pnlTotal.Location = New Point(0, 137)

            lblCash.Location = New Point(6, 155)
            txtCash.Location = New Point(188, 145)
            pnlCash.Location = New Point(0, 207)

            lblChange.Location = New Point(6, 226)
            txtChange.Location = New Point(188, 216)
            pnlChange.Location = New Point(0, 275)

            btnOk.Location = New Point(2, 281)
            pnlOk.Location = New Point(0, 353)

            btnCancel.Location = New Point(2, 356)
            pnlCancel.Location = New Point(0, 427)
        End If
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles btnOk.Click
        Dim Cash As Double = ChangeNumber(txtCash.Text)
        Dim Total As Double = ChangeNumber(txtTotal.Text)
        If Cash >= Total Then
            SaleDone = True
            Me.Close()
        Else
            MsgBox("Fill Amount")
            Exit Sub
        End If
    End Sub
    Private Sub DisKeyDown()
        Dim Discount_ As Double = ChangeNumber(txtDiscount.Text)
        Dim SubTotal_ As Double = ChangeNumber(lblSubTotal.Text)
        Dim DisRate As Double = 0
        DisRate = (100 * Discount_) / SubTotal_
        For i As Integer = 0 To UCSale.dt_Src.Rows.Count - 1
            With UCSale.dt_Src.Rows(i)
                If .Item("isFOC") = 0 Then .Item("Discount") = DisRate
            End With
        Next
        UC_Sale.AddingToDgv()
        calTotal()
    End Sub
    Private Sub txtDiscount_KeyDown(sender As Object, e As KeyEventArgs) Handles txtDiscount.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                DisKeyDown()
                txtCash.Focus()
        End Select
    End Sub
    Private Sub txtDiscountLostFocus(sender As Object, e As EventArgs) Handles txtDiscount.LostFocus
        Dim dis As Double = ChangeNumber(txtDiscount.Text)
        Dim o_dis As Double = ChangeNumber(txtOrgDis.Text)
        'If dis <> o_dis Then
        'End If
        If dis > 0 Then
            DisKeyDown()
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        SaleDone = False
        Me.Close()
    End Sub
End Class

