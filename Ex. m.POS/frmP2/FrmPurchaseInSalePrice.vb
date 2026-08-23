Imports Newtonsoft.Json.Linq
Public Class FrmPurchaseInSalePrice
    Private isUpdatingPrice As Boolean = False
    Private ReadOnly _targetPurchase As UCPurchase
    Private ReadOnly _saleQty As Double
    Private ReadOnly _priceInfo As PurchaseSalePriceInfo
    Private ReadOnly _pPrice As Double
    Private ReadOnly _unitCostPercent As Double
    Public Sub New()
        InitializeComponent()
    End Sub

    Public Sub New(targetPurchase As UCPurchase, saleQty As Double, priceInfo As PurchaseSalePriceInfo)
        Me.New()
        _targetPurchase = targetPurchase
        _saleQty = saleQty
        _priceInfo = priceInfo

        'Dialog ဖွင့်ချိန်မှာ ပို့လာတဲ့တန်ဖိုးများ
        _pPrice = priceInfo.PPrice
        _unitCostPercent = priceInfo.UnitCostPercent
    End Sub

    Private Async Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            If _targetPurchase Is Nothing Then
                MessageBox.Show("Purchase UserControl မတွေ့ပါ။")
                Exit Sub
            End If
            Dim u1s1 As Double = ChangeNumber(txtSPrice1_U1_Amt.Text)
            Dim u1s2 As Double = ChangeNumber(txtSPrice2_U1_Amt.Text)
            Dim u1s3 As Double = ChangeNumber(txtSPrice3_U1_Amt.Text)
            Dim u2s1 As Double = ChangeNumber(txtSPrice1_U2_Amt.Text)
            Dim u2s2 As Double = ChangeNumber(txtSPrice2_U2_Amt.Text)
            Dim u2s3 As Double = ChangeNumber(txtSPrice3_U2_Amt.Text)
            Dim u3s1 As Double = ChangeNumber(txtSPrice1_U3_Amt.Text)
            Dim u3s2 As Double = ChangeNumber(txtSPrice2_U3_Amt.Text)
            Dim u3s3 As Double = ChangeNumber(txtSPrice3_U3_Amt.Text)

            If Not _targetPurchase.ValidatePurchaseLineForSalePrice(_saleQty) Then Exit Sub

            btnSave.Enabled = False
            Me.Cursor = Cursors.WaitCursor
            If Not UpdatePrice() Then Exit Sub

            Dim saved As Boolean = _targetPurchase.SaveToDtAsync(_saleQty, u1s1, u1s2, u1s3, u2s1, u2s2, u2s3, u3s1, u3s2, u3s3)

            If saved Then
                'The server TblStock price update is mirrored into ItemUnitPriceV2 by SQL 018.
                'Refresh this POS cache incrementally and tell other connected POS clients.
                Await Get_CloudUnitConversionV2()
                SendNoti("UnitV2", "")
                Me.DialogResult = DialogResult.OK
                Me.Close()
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message)

        Finally
            btnSave.Enabled = True
            Me.Cursor = Cursors.Default
        End Try
    End Sub
    'Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
    '    Try
    '        If _targetPurchase Is Nothing Then
    '            MessageBox.Show("Purchase UserControl မတွေ့ပါ။", "Purchase", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    '            Exit Sub
    '        End If

    '        Dim u1s1 As Double = ChangeNumber(txtSPrice1_U1_Amt.Text)
    '        Dim u1s2 As Double = ChangeNumber(txtSPrice2_U1_Amt.Text)
    '        Dim u1s3 As Double = ChangeNumber(txtSPrice3_U1_Amt.Text)
    '        Dim u2s1 As Double = ChangeNumber(txtSPrice1_U2_Amt.Text)
    '        Dim u2s2 As Double = ChangeNumber(txtSPrice2_U2_Amt.Text)
    '        Dim u2s3 As Double = ChangeNumber(txtSPrice3_U2_Amt.Text)
    '        Dim u3s1 As Double = ChangeNumber(txtSPrice1_U3_Amt.Text)
    '        Dim u3s2 As Double = ChangeNumber(txtSPrice2_U3_Amt.Text)
    '        Dim u3s3 As Double = ChangeNumber(txtSPrice3_U3_Amt.Text)
    '        btnSave.Enabled = False
    '        Me.Cursor = Cursors.WaitCursor
    '        Dim saved As Boolean = _targetPurchase.SaveToDtAsync(_saleQty, u1s1, u1s2, u1s3, u2s1, u2s2, u2s3, u3s1, u3s2, u3s3)
    '        If saved Then
    '            Me.DialogResult = DialogResult.OK
    '            Me.Close()
    '        End If

    '    Catch ex As Exception
    '        MessageBox.Show(ex.Message, "Purchase", MessageBoxButtons.OK, MessageBoxIcon.Error)
    '    Finally
    '        btnSave.Enabled = True
    '        Me.Cursor = Cursors.Default
    '    End Try
    'End Sub
    Private Function UpdatePrice() As Boolean
        If txtBarcode.Text = "" Then
            MessageBox.Show("Barcode မရှိပါ။")
            Return False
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
            Dim jsonToSend As String = jsonObject.ToString()
            Dim responseDict As Dictionary(Of String, Object) = PostJsonToApi("Stock/UpdateSalePriceInPurchase", jsonToSend)
            If responseDict.ContainsKey("message") Then
                If responseDict.ContainsKey("std") AndAlso ChangeNumber(responseDict("std").ToString()) = 0 Then Return True
                MessageBox.Show(responseDict("message").ToString())
            Else
                MessageBox.Show("Sale Price API response မပြည့်စုံပါ။")
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
        Return False
    End Function

    'Private Sub FrmPurchaseInSalePrice_Load(sender As Object, e As EventArgs) Handles Me.Load

    '    AddPriceHandler(txtSPrice1_U1_Per, txtSPrice1_U1_Amt, txtUnitCost) 'lblSaleU1_PPrice)
    '    AddPriceHandler(txtSPrice2_U1_Per, txtSPrice2_U1_Amt, txtUnitCost) ' lblSaleU1_PPrice)
    '    AddPriceHandler(txtSPrice3_U1_Per, txtSPrice3_U1_Amt, txtUnitCost) 'lblSaleU1_PPrice)

    '    lblSaleU2_PPrice.Text = Tp((ChangeNumber(txtUnitCost.Text) / UC_Purchase.U1Qty_KeyEnter) / UC_Purchase.U2Qty_KeyEnter)
    '    AddPriceHandler(txtSPrice1_U2_Per, txtSPrice1_U2_Amt, lblSaleU2_PPrice)
    '    AddPriceHandler(txtSPrice2_U2_Per, txtSPrice2_U2_Amt, lblSaleU2_PPrice)
    '    AddPriceHandler(txtSPrice3_U2_Per, txtSPrice3_U2_Amt, lblSaleU2_PPrice)

    '    lblSaleU3_PPrice.Text = Tp(((ChangeNumber(txtUnitCost.Text) / UC_Purchase.U1Qty_KeyEnter) / UC_Purchase.U2Qty_KeyEnter) / UC_Purchase.U3Qty_KeyEnter)
    '    AddPriceHandler(txtSPrice1_U3_Per, txtSPrice1_U3_Amt, lblSaleU3_PPrice)
    '    AddPriceHandler(txtSPrice2_U3_Per, txtSPrice2_U3_Amt, lblSaleU3_PPrice)
    '    AddPriceHandler(txtSPrice3_U3_Per, txtSPrice3_U3_Amt, lblSaleU3_PPrice)

    '    LoadPriceInformation()
    'End Sub

    Private Sub FrmPurchaseInSalePrice_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If _priceInfo Is Nothing Then
            MessageBox.Show("Sale price information မရှိပါ။")
            Me.Close()
            Exit Sub
        End If

        'အရင်ဆုံး Form Controls ထဲ Data တင်ပါ
        LoadPriceInformation()
        Dim unitCost As Double = _pPrice
        If _unitCostPercent <> 0 Then unitCost = _pPrice + (_pPrice * _unitCostPercent / 100)
        txtUnitCost.Text = Tp(unitCost)

        Dim u1Qty As Double = SafeQty(_priceInfo.U1Qty)
        Dim u2Qty As Double = SafeQty(_priceInfo.U2Qty)
        Dim u3Qty As Double = SafeQty(_priceInfo.U3Qty)

        'Unit 1
        AddPriceHandler(txtSPrice1_U1_Per, txtSPrice1_U1_Amt, txtUnitCost)
        AddPriceHandler(txtSPrice2_U1_Per, txtSPrice2_U1_Amt, txtUnitCost)
        AddPriceHandler(txtSPrice3_U1_Per, txtSPrice3_U1_Amt, txtUnitCost)
        'Unit 2
        If Not String.IsNullOrWhiteSpace(_priceInfo.U2Name) Then
            lblSaleU2_PPrice.Text = Tp((unitCost / u1Qty) / u2Qty)
            AddPriceHandler(txtSPrice1_U2_Per, txtSPrice1_U2_Amt, lblSaleU2_PPrice)
            AddPriceHandler(txtSPrice2_U2_Per, txtSPrice2_U2_Amt, lblSaleU2_PPrice)
            AddPriceHandler(txtSPrice3_U2_Per, txtSPrice3_U2_Amt, lblSaleU2_PPrice)
        End If

        'Unit 3
        If Not String.IsNullOrWhiteSpace(_priceInfo.U3Name) Then
            lblSaleU3_PPrice.Text = Tp(((unitCost / u1Qty) / u2Qty) / u3Qty)
            AddPriceHandler(txtSPrice1_U3_Per, txtSPrice1_U3_Amt, lblSaleU3_PPrice)
            AddPriceHandler(txtSPrice2_U3_Per, txtSPrice2_U3_Amt, lblSaleU3_PPrice)
            AddPriceHandler(txtSPrice3_U3_Per, txtSPrice3_U3_Amt, lblSaleU3_PPrice)
        End If

    End Sub

    Private Function SafeQty(value As Double) As Double
        If value <= 0 Then
            Return 1
        End If
        Return value
    End Function
    Private Sub LoadPriceInformation()
        If _priceInfo Is Nothing Then Exit Sub

        cboItemName.Text = _priceInfo.ItemName
        txtBarcode.Text = _priceInfo.Barcode
        txtCrStd.Text = _priceInfo.CrStd.ToString()

        lblSaleU1.Text = _priceInfo.U1Qty.ToString() & " " & _priceInfo.U1Name
        lblSaleU2.Text = _priceInfo.U2Qty.ToString() & " " & _priceInfo.U2Name
        lblSaleU3.Text = _priceInfo.U3Qty.ToString() & " " & _priceInfo.U3Name

        SetCurrency(_priceInfo.CurrencyText)
        SaleUnit_2_UI(Not String.IsNullOrWhiteSpace(_priceInfo.U2Name))
        SaleUnit_3_UI(Not String.IsNullOrWhiteSpace(_priceInfo.U3Name))

        txtSPrice1_U1_Amt.Text = _priceInfo.U1SPrice1.ToString()
        txtSPrice2_U1_Amt.Text = _priceInfo.U1SPrice2.ToString()
        txtSPrice3_U1_Amt.Text = _priceInfo.U1SPrice3.ToString()
        txtSPrice1_U2_Amt.Text = _priceInfo.U2SPrice1.ToString()
        txtSPrice2_U2_Amt.Text = _priceInfo.U2SPrice2.ToString()
        txtSPrice3_U2_Amt.Text = _priceInfo.U2SPrice3.ToString()
        txtSPrice1_U3_Amt.Text = _priceInfo.U3SPrice1.ToString()
        txtSPrice2_U3_Amt.Text = _priceInfo.U3SPrice2.ToString()
        txtSPrice3_U3_Amt.Text = _priceInfo.U3SPrice3.ToString()

    End Sub
    Private Sub SetCurrency(currencyText As String)
        Dim currency As String = currencyText.Trim()
        If currency = "" Then
            currency = "Ks"
        End If

        lblKsSale1_U3.Text = currency
        lblKsSale2_U3.Text = currency
        lblKsSale3_U3.Text = currency
    End Sub

    Private Sub SaleUnit_3_UI(showUnit As Boolean)
        lblSaleU3.Visible = showUnit

        txtSPrice1_U3_Amt.Visible = showUnit
        txtSPrice2_U3_Amt.Visible = showUnit
        txtSPrice3_U3_Amt.Visible = showUnit

        Label17.Visible = showUnit
        Label14.Visible = showUnit
        Label13.Visible = showUnit

        txtSPrice1_U3_Per.Visible = showUnit
        txtSPrice2_U3_Per.Visible = showUnit
        txtSPrice3_U3_Per.Visible = showUnit

        txtSPrice1_U3_Amt.Enabled = showUnit
        txtSPrice2_U3_Amt.Enabled = showUnit
        txtSPrice3_U3_Amt.Enabled = showUnit

        If Not showUnit Then
            txtSPrice1_U3_Amt.Text = "0"
            txtSPrice2_U3_Amt.Text = "0"
            txtSPrice3_U3_Amt.Text = "0"
        End If
    End Sub
    Private Sub SaleUnit_2_UI(showUnit As Boolean)

        lblSaleU2.Visible = showUnit

        txtSPrice1_U2_Amt.Visible = showUnit
        txtSPrice2_U2_Amt.Visible = showUnit
        txtSPrice3_U2_Amt.Visible = showUnit

        txtSPrice1_U2_Amt.Enabled = showUnit
        txtSPrice2_U2_Amt.Enabled = showUnit
        txtSPrice3_U2_Amt.Enabled = showUnit

        If Not showUnit Then
            txtSPrice1_U2_Amt.Text = "0"
            txtSPrice2_U2_Amt.Text = "0"
            txtSPrice3_U2_Amt.Text = "0"
        End If
        '================================================
        Label17.Visible = showUnit
        Label14.Visible = showUnit
        Label13.Visible = showUnit

        txtSPrice1_U3_Per.Visible = showUnit
        txtSPrice2_U3_Per.Visible = showUnit
        txtSPrice3_U3_Per.Visible = showUnit

        Label9.Visible = showUnit
        Label10.Visible = showUnit
        Label11.Visible = showUnit

        txtSPrice1_U2_Per.Visible = showUnit
        txtSPrice2_U2_Per.Visible = showUnit
        txtSPrice3_U2_Per.Visible = showUnit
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
