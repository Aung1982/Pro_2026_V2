Imports Newtonsoft.Json.Linq

Public Class FrmPurchaseInSalePrice
    Private isUpdatingPrice As Boolean = False
    Dim UC_Purchase As UCPurchase = New UCPurchase
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        UpdatePrice()
    End Sub
    Private Sub UpdatePrice()
        If txtBarcode.Text = "" Then
            MsgBox("Empty data!")
            Me.Close()
        End If
        Dim cStd As Integer = ChangeNumber(txtCrStd.Text)
        Dim jsonObject As New JObject()
        jsonObject("rkey") = RegKey
        jsonObject("Store") = LoginStore ' cboStore.Text
        jsonObject("Barcode") = txtBarcode.Text
        jsonObject("RegAcNo") = RegAcNo
        jsonObject("cStd") = cStd
        jsonObject("txtStName") = cboItemName.Text
        'For Sale Price
        '   SPrice1,SPrice2,SPrice3,Su2Price1,Su2Price2,Su2Price3,Su3Price1,Su3Price2,Su3Price3,Su4Price1,Su4Price2,Su4Price3," +
        '"FSPrice1,FSPrice2,FSPrice3,FSu2Price1,FSu2Price2,FSu2Price3,FSu3Price1,FSu3Price2,FSu3Price3,FSu4Price1,FSu4Price2,FSu4Price3
        jsonObject("D1") = "0"
        jsonObject("D2") = "0"
        jsonObject("D3") = "0"

        jsonObject("SPrice1") = "0"
        jsonObject("SPrice2") = "0"
        jsonObject("SPrice3") = "0"

        jsonObject("Su2Price1") = "0"
        jsonObject("Su2Price2") = "0"
        jsonObject("Su2Price3") = "0"

        jsonObject("Su3Price1") = "0"
        jsonObject("Su3Price2") = "0"
        jsonObject("Su3Price3") = "0"

        jsonObject("Su4Price1") = "0"
        jsonObject("Su4Price2") = "0"
        jsonObject("Su4Price3") = "0"

        jsonObject("FSPrice1") = "0"
        jsonObject("FSPrice2") = "0"
        jsonObject("FSPrice3") = "0"

        jsonObject("FSu2Price1") = "0"
        jsonObject("FSu2Price2") = "0"
        jsonObject("FSu2Price3") = "0"

        jsonObject("FSu3Price1") = "0"
        jsonObject("FSu3Price2") = "0"
        jsonObject("FSu3Price3") = "0"

        jsonObject("FSu4Price1") = "0"
        jsonObject("FSu4Price2") = "0"
        jsonObject("FSu4Price3") = "0"

        If cStd = 0 Then
            jsonObject("SPrice1") = ChangeNumber(txtSPrice1_U1_Amt.Text).ToString
            jsonObject("SPrice2") = ChangeNumber(txtSPrice2_U1_Amt.Text).ToString
            jsonObject("SPrice3") = ChangeNumber(txtSPrice3_U1_Amt.Text).ToString
        Else
            jsonObject("FSPrice1") = ChangeNumber(txtSPrice1_U1_Amt.Text).ToString
            jsonObject("FSPrice2") = ChangeNumber(txtSPrice2_U1_Amt.Text).ToString
            jsonObject("FSPrice3") = ChangeNumber(txtSPrice3_U1_Amt.Text).ToString
        End If

        If cStd = 0 Then
            jsonObject("Su2Price1") = ChangeNumber(txtSPrice1_U2_Amt.Text).ToString
            jsonObject("Su2Price2") = ChangeNumber(txtSPrice2_U2_Amt.Text).ToString
            jsonObject("Su2Price3") = ChangeNumber(txtSPrice3_U2_Amt.Text).ToString
        Else
            jsonObject("FSu2Price1") = ChangeNumber(txtSPrice1_U2_Amt.Text).ToString
            jsonObject("FSu2Price2") = ChangeNumber(txtSPrice2_U2_Amt.Text).ToString
            jsonObject("FSu2Price3") = ChangeNumber(txtSPrice3_U2_Amt.Text).ToString
        End If

        If cStd = 0 Then
            jsonObject("Su3Price1") = ChangeNumber(txtSPrice1_U3_Amt.Text).ToString
            jsonObject("Su3Price2") = ChangeNumber(txtSPrice2_U3_Amt.Text).ToString
            jsonObject("Su3Price3") = ChangeNumber(txtSPrice3_U3_Amt.Text).ToString
        Else
            jsonObject("FSu3Price1") = ChangeNumber(txtSPrice1_U3_Amt.Text).ToString
            jsonObject("FSu3Price2") = ChangeNumber(txtSPrice2_U3_Amt.Text).ToString
            jsonObject("FSu3Price3") = ChangeNumber(txtSPrice3_U3_Amt.Text).ToString
        End If

        If cStd = 0 Then
            jsonObject("Su4Price1") = "0"
            jsonObject("Su4Price2") = "0"
            jsonObject("Su4Price3") = "0"
        Else
            jsonObject("FSu4Price1") = "0"
            jsonObject("FSu4Price2") = "0"
            jsonObject("FSu4Price3") = "0"
        End If

        Try
            Dim orderList As New List(Of Dictionary(Of String, String))()
            Dim jsonToSend As String = jsonObject.ToString()
            Me.Cursor = Cursors.WaitCursor
            Dim responseDict As Dictionary(Of String, Object) = PostJsonToApi("Stock/UpdateSalePriceInPurchase", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If responseDict.ContainsKey("message") Then
                'If responseDict("std") = 0 Then
                'End If
                'AddingtoPList()
                MsgBox(responseDict("message").ToString)
                Me.Close()
            End If
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub

    Private Sub FrmPurchaseInSalePrice_Load(sender As Object, e As EventArgs) Handles Me.Load

        AddPriceHandler(txtSPrice1_U1_Per, txtSPrice1_U1_Amt, txtUnitCost) 'lblSaleU1_PPrice)
        AddPriceHandler(txtSPrice2_U1_Per, txtSPrice2_U1_Amt, txtUnitCost) ' lblSaleU1_PPrice)
        AddPriceHandler(txtSPrice3_U1_Per, txtSPrice3_U1_Amt, txtUnitCost) 'lblSaleU1_PPrice)

        'Public U1Qty_KeyEnter, U2Qty_KeyEnter, U3Qty_KeyEnter As Double
        lblSaleU2_PPrice.Text = Tp((ChangeNumber(txtUnitCost.Text) / UC_Purchase.U1Qty_KeyEnter) / UC_Purchase.U2Qty_KeyEnter)
        AddPriceHandler(txtSPrice1_U2_Per, txtSPrice1_U2_Amt, lblSaleU2_PPrice)
        AddPriceHandler(txtSPrice2_U2_Per, txtSPrice2_U2_Amt, lblSaleU2_PPrice)
        AddPriceHandler(txtSPrice3_U2_Per, txtSPrice3_U2_Amt, lblSaleU2_PPrice)

        lblSaleU3_PPrice.Text = Tp(((ChangeNumber(txtUnitCost.Text) / UC_Purchase.U1Qty_KeyEnter) / UC_Purchase.U2Qty_KeyEnter) / UC_Purchase.U3Qty_KeyEnter)
        AddPriceHandler(txtSPrice1_U3_Per, txtSPrice1_U3_Amt, lblSaleU3_PPrice)
        AddPriceHandler(txtSPrice2_U3_Per, txtSPrice2_U3_Amt, lblSaleU3_PPrice)
        AddPriceHandler(txtSPrice3_U3_Per, txtSPrice3_U3_Amt, lblSaleU3_PPrice)
    End Sub
    Private Sub AddPriceHandler(perBox As TextBox, amtBox As TextBox, baseLabel As Label)

        perBox.Tag = New Object() {amtBox, baseLabel}
        amtBox.Tag = New Object() {perBox, baseLabel}

        RemoveHandler perBox.TextChanged, AddressOf PricePercent_TextChanged
        RemoveHandler amtBox.Leave, AddressOf PriceAmount_Leave

        AddHandler perBox.TextChanged, AddressOf PricePercent_TextChanged
        AddHandler amtBox.Leave, AddressOf PriceAmount_Leave

    End Sub
    Private Sub PricePercent_TextChanged(sender As Object, e As EventArgs)
        If isUpdatingPrice Then Exit Sub
        Try
            isUpdatingPrice = True

            Dim perBox As TextBox = DirectCast(sender, TextBox)
            'If perBox.Text = "0" Then Exit Sub
            Dim Per_ As Double = ChangeNumber(perBox.Text)
            If Per_ = 0 Then Exit Sub

            Dim arr As Object() = DirectCast(perBox.Tag, Object())

            Dim amtBox As TextBox = DirectCast(arr(0), TextBox)
            Dim baseLabel As Label = DirectCast(arr(1), Label)

            Dim BPrice As Double = ChangeNumber(baseLabel.Text)
            Dim Per As Double = ChangeNumber(perBox.Text)

            Dim SaleAmt As Double = BPrice + ((BPrice * Per) / 100)

            amtBox.Text = Tp(SaleAmt)

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            isUpdatingPrice = False
        End Try

    End Sub
    Private Sub PriceAmount_Leave(sender As Object, e As EventArgs)
        If isUpdatingPrice Then Exit Sub
        Try
            isUpdatingPrice = True
            Dim amtBox As TextBox = DirectCast(sender, TextBox)
            Dim arr As Object() = DirectCast(amtBox.Tag, Object())
            Dim Per_ As Double = ChangeNumber(amtBox.Text)
            If Per_ = 0 Then Exit Sub
            Dim perBox As TextBox = DirectCast(arr(0), TextBox)
            Dim baseLabel As Label = DirectCast(arr(1), Label)

            Dim BPrice As Double = ChangeNumber(baseLabel.Text)
            Dim SaleAmt As Double = ChangeNumber(amtBox.Text)

            If BPrice <= 0 Then
                perBox.Text = "0"
                Exit Sub
            End If
            Dim Per As Double = ((SaleAmt - BPrice) / BPrice) * 100

            perBox.Text = Tp(Per)
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            isUpdatingPrice = False
        End Try
    End Sub
End Class