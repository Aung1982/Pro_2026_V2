Imports Newtonsoft.Json.Linq

Public Module SaleV2PayloadBuilder

    Public Function BuildRequest(ByVal sale As SaleV2PostData) As JObject
        ValidateSale(sale)

        Dim request As New JObject()

        request("payloadVersion") = 2
        request("clientRequestId") = sale.ClientRequestId.ToString()
        request("tenantKey") = sale.TenantKey
        request("saleNo") = sale.SaleNo
        request("saleDate") = sale.SaleDate.ToString("yyyy-MM-ddTHH:mm:ss")
        request("storeName") = sale.StoreName
        request("createdBy") = sale.CreatedBy
        If String.IsNullOrWhiteSpace(sale.Device) Then
            request("device") = JValue.CreateNull()
        Else
            request("device") = sale.Device
        End If
        request("originMode") = sale.OriginMode.Trim().ToUpperInvariant()
        If sale.PaymentAccountId.HasValue Then
            request("paymentAccountId") = sale.PaymentAccountId.Value
        Else
            request("paymentAccountId") = JValue.CreateNull()
        End If
        If String.IsNullOrWhiteSpace(sale.PaymentAccountName) Then
            request("paymentAccountName") = JValue.CreateNull()
        Else
            request("paymentAccountName") = sale.PaymentAccountName
        End If
        Dim payments As New JArray()
        For Each p As SaleV2PaymentData In sale.Payments
            payments.Add(
        New JObject From {
            {"paymentAccountId", p.PaymentAccountId},
            {"paymentAccountName", p.PaymentAccountName},
            {"paymentType", p.PaymentType},
            {"amount", p.Amount}
        })
        Next

        request("payments") = payments
        'request("legacy") = If(sale.Legacy, New JObject())
        'request("legacy") = BuildLegacyPayload(sale.Legacy)
        'request("legacy") = BuildLegacyPayload(If(sale.Legacy, New JObject()))
        request("legacy") = BuildLegacyPayload(If(sale.Legacy, New JObject()), sale.TenantKey)
        Dim lines As New JArray()
        For Each line As SaleV2LineData In sale.Lines.OrderBy(Function(x) x.LineNumber)
            Dim j As New JObject()
            j("lineNumber") = line.LineNumber
            If line.LegacyStockAID.HasValue Then
                j("legacyStockAID") = line.LegacyStockAID.Value
            Else
                j("legacyStockAID") = JValue.CreateNull()
            End If

            j("barcode") = line.Barcode
            j("stockName") = line.StockName
            j("saleUnit") = line.SaleUnit
            j("quantity") = Math.Round(line.Quantity, 6, MidpointRounding.AwayFromZero)
            j("unitFactorToBase") = Math.Round(line.UnitFactorToBase, 6, MidpointRounding.AwayFromZero)
            j("baseUnit") = line.BaseUnit
            j("baseQuantity") = Math.Round(line.BaseQuantity, 6, MidpointRounding.AwayFromZero)
            j("priceSourceCurrencyCode") = line.PriceSourceCurrencyCode.Trim().ToUpperInvariant()
            j("priceSourceUnitPrice") = Math.Round(line.PriceSourceUnitPrice, 6, MidpointRounding.AwayFromZero)
            j("priceExchangeRate") = Math.Round(line.PriceExchangeRate, 6, MidpointRounding.AwayFromZero)
            j("unitPriceMMK") = Math.Round(line.UnitPriceMMK, 0, MidpointRounding.AwayFromZero)
            j("isNoStock") = line.IsNoStock
            j("isFOC") = line.IsFOC
            If line.ExpiryDate.HasValue Then
                j("expiryDate") = line.ExpiryDate.Value.ToString("yyyy-MM-ddTHH:mm:ss")
            Else
                j("expiryDate") = JValue.CreateNull()
            End If

            If String.IsNullOrWhiteSpace(line.IMEI) Then
                j("imei") = JValue.CreateNull()
            Else
                j("imei") = line.IMEI
            End If

            Dim breakdowns As New JArray()
            For Each b As SaleV2UnitBreakdownData In
                line.UnitBreakdown.OrderBy(Function(x) x.SortOrder)
                Dim jb As New JObject()
                jb("sortOrder") = b.SortOrder
                jb("unitName") = b.UnitName
                jb("factorToBase") = Math.Round(b.FactorToBase, 6, MidpointRounding.AwayFromZero)
                jb("quantity") = Math.Round(b.Quantity, 6, MidpointRounding.AwayFromZero)
                jb("baseQuantity") = Math.Round(b.BaseQuantity, 6, MidpointRounding.AwayFromZero)
                jb("isBaseUnit") = b.IsBaseUnit
                breakdowns.Add(jb)
            Next
            j("unitBreakdown") = breakdowns
            lines.Add(j)
        Next
        request("lines") = lines
        Return request
    End Function
    Private Function BuildLegacyPayload(oldLegacy As JObject, tenantKey As String) As JObject
        Dim legacy As New JObject()
        Dim saleItems As New JArray()
        Dim oldItems As JArray =
        TryCast(oldLegacy("address"), JArray)
        Dim saleNo As String = GetLegacySaleNo(oldLegacy)
        If oldItems IsNot Nothing Then
            For Each token As JToken In oldItems
                Dim oldItem As JObject = TryCast(token, JObject)
                If oldItem Is Nothing Then Continue For
                Dim item As New JObject()
                item("vNo") = saleNo
                item("barcode") = Convert.ToString(oldItem("BCode"))
                item("stockName") = Convert.ToString(oldItem("StockName"))
                item("category") = Convert.ToString(oldItem("Catg"))
                item("tenantKey") = tenantKey
                item("qty") = ToDecimalV2(oldItem("sQty"))
                item("price") = ToDecimalV2(oldItem("DpyPrice"))
                item("store") = Convert.ToString(oldItem("Store"))
                item("purchaseQty") = ToDecimalV2(oldItem("pQty"))
                item("saleUnitName") = Convert.ToString(oldItem("sUName"))
                item("displayUnitPriceName") = Convert.ToString(oldItem("duPriceName"))
                item("saveSaleUnitName") = Convert.ToString(oldItem("SaveSuName"))
                item("saveSaleUnitQtyFormulaList") = Convert.ToString(oldItem("SaveSuQtyFList"))
                item("saveSaleUnitQty") = Convert.ToString(oldItem("SaveSuQty"))
                item("discount") = ToDecimalV2(oldItem("Discount"))
                item("isFOC") = ToIntegerV2(oldItem("isFOC"))
                item("services") = Convert.ToString(oldItem("Services"))

                legacy("cashAmount") = ToDecimalV2(oldLegacy("_CashAmt"))
                legacy("bankAmount") = ToDecimalV2(oldLegacy("_BnkAmt"))
                legacy("netCreditSaleAmount") = ToDecimalV2(oldLegacy("_NetCrdSaleAmt"))
                legacy("bankName") = Convert.ToString(oldLegacy("bankName"))
                legacy("loginCashAccount") = Convert.ToString(oldLegacy("LoginCashAccount"))
                legacy("loginStore") = Convert.ToString(oldLegacy("LoginStore"))
                legacy("registeredAccountNo") = Convert.ToString(oldLegacy("RegAcNo"))
                legacy("customerId") = ToIntegerV2(oldLegacy("CustID"))
                legacy("deliveryAID") = ToIntegerV2(oldLegacy("DliAID"))
                legacy("deliveryManAID") = ToIntegerV2(oldLegacy("DMenAID"))
                legacy("deliveryCashType") = Convert.ToString(oldLegacy("DliCashType"))
                legacy("isCreditSale") = ToIntegerV2(oldLegacy("isCrdSale"))
                legacy("isConsignment") = If(Convert.ToBoolean(oldLegacy("is_Consigment")), 1, 0)
                legacy("isExpiry") = If(Convert.ToBoolean(oldLegacy("is_ExpiredUsed")), 1, 0)
                legacy("isIMEI") = If(Convert.ToBoolean(oldLegacy("is_ImeiUsed")), 1, 0)
                legacy("isOfflineSale") = 0
                legacy("loginDate") = Convert.ToString(oldLegacy("LoginDate"))

                item("bankName") = Convert.ToString(oldLegacy("bankName"))
                item("cashier") = Convert.ToString(oldLegacy("LoginUser"))
                item("counter") = ""
                item("customerId") = ToIntegerV2(oldLegacy("CustID"))
                item("deliveryAID") = ToIntegerV2(oldLegacy("DliAID"))
                item("deliveryManAID") = ToIntegerV2(oldLegacy("DMenAID"))
                item("deliveryCashType") = Convert.ToString(oldLegacy("DliCashType"))
                item("device") = Convert.ToString(oldLegacy("Machinetype"))
                item("isConsignment") = ToIntegerV2(oldItem("isConsign"))
                item("isCreditSale") = ToIntegerV2(oldLegacy("isCrdSale"))
                item("isFOC") = ToIntegerV2(oldItem("isFOC"))
                item("standardCurrency") = Convert.ToString(oldLegacy("Std_Currency"))
                item("currencyRate") = ToDecimalV2(oldLegacy("Currency_Rate"))
                item("isFIFOUsed") = Convert.ToString(oldLegacy("isFIFOUsed"))
                item("isLIFOUsed") = Convert.ToString(oldLegacy("isLifoUsed"))
                item("unitFormula") = Convert.ToString(oldItem("uFormula"))
                item("unitName") = Convert.ToString(oldItem("pUName"))
                item("tax") = ToDecimalV2(oldItem("TaxRate"))
                item("serviceStaff") = Convert.ToString(oldItem("SrvStaff"))
                item("linkStaff") = Convert.ToString(oldItem("LinkStaff"))
                item("serviceAID") = Convert.ToString(oldItem("SrvAID"))
                item("isIMEIUsed") = If(Convert.ToBoolean(oldLegacy("is_ImeiUsed")), 1, 0)
                item("voucherPaid") = 0D
                saleItems.Add(item)
            Next
        End If

        legacy("saleItems") = saleItems
        Return legacy
    End Function
    Private Function GetLegacySaleNo(ByVal oldLegacy As JObject) As String
        Dim vrList As JArray = TryCast(oldLegacy("P_Vrlist"), JArray)
        If vrList Is Nothing OrElse vrList.Count <= 3 Then
            Return ""
        End If
        Dim obj As JObject = TryCast(vrList(3), JObject)
        If obj Is Nothing Then Return ""
        Return Convert.ToString(obj("Label"))
    End Function
    Private Function ToDecimalV2(ByVal token As JToken) As Decimal
        If token Is Nothing Then Return 0D
        Dim value As Decimal = 0D
        Decimal.TryParse(Convert.ToString(token), value)
        Return value
    End Function
    Private Function ToIntegerV2(ByVal token As JToken) As Integer
        If token Is Nothing Then Return 0
        Dim value As Integer = 0
        Integer.TryParse(Convert.ToString(token), value)
        Return value
    End Function
    'Private Function BuildLegacyPayload(ByVal oldLegacy As JObject) As JObject
    '    Dim legacy As New JObject()
    '    legacy("saleItems") =
    '    If(oldLegacy("address") Is Nothing,
    '       New JArray(),
    '       oldLegacy("address").DeepClone())
    '    Return legacy
    'End Function
    Private Sub ValidateSale(ByVal sale As SaleV2PostData)
        If sale Is Nothing Then
            Throw New InvalidOperationException("Sale V2 payload is missing.")
        End If
        If sale.ClientRequestId = Guid.Empty Then
            Throw New InvalidOperationException("ClientRequestId is required.")
        End If
        If String.IsNullOrWhiteSpace(sale.TenantKey) Then
            Throw New InvalidOperationException("TenantKey is required.")
        End If
        If String.IsNullOrWhiteSpace(sale.SaleNo) Then
            Throw New InvalidOperationException("SaleNo is required.")
        End If

        If String.IsNullOrWhiteSpace(sale.StoreName) Then
            Throw New InvalidOperationException("StoreName is required.")
        End If

        Dim mode As String = If(sale.OriginMode, "").Trim().ToUpperInvariant()

        If mode <> "ONLINE" AndAlso mode <> "OFFLINE" Then
            Throw New InvalidOperationException(
                "OriginMode must be ONLINE or OFFLINE.")
        End If

        If sale.Lines Is Nothing OrElse sale.Lines.Count = 0 Then
            Throw New InvalidOperationException(
                "Sale line is required.")
        End If

        Dim duplicate =
            sale.Lines.
                GroupBy(Function(x) x.Barcode.Trim().ToUpperInvariant() & "|" &
                                   x.SaleUnit.Trim().ToUpperInvariant()).
                Any(Function(g) g.Count() > 1)

        If duplicate Then
            Throw New InvalidOperationException(
                "Duplicate Barcode + SaleUnit ရှိနေပါသည်။ Qty ကို line တစ်ကြောင်းထဲ စုပေးပါ။")
        End If

        For Each line As SaleV2LineData In sale.Lines
            ValidateLine(line)
        Next
    End Sub

    Private Sub ValidateLine(ByVal line As SaleV2LineData)
        If line.LineNumber <= 0 Then
            Throw New InvalidOperationException("Invalid Sale LineNumber.")
        End If

        If String.IsNullOrWhiteSpace(line.Barcode) Then
            Throw New InvalidOperationException("Barcode is required.")
        End If

        If String.IsNullOrWhiteSpace(line.SaleUnit) Then
            Throw New InvalidOperationException(
                line.Barcode & " SaleUnit မရှိပါ။")
        End If

        If String.IsNullOrWhiteSpace(line.BaseUnit) Then
            Throw New InvalidOperationException(
                line.Barcode & " BaseUnit မရှိပါ။")
        End If

        If line.Quantity <= 0D OrElse line.UnitFactorToBase <= 0D Then
            Throw New InvalidOperationException(
                line.Barcode & " Qty / FactorToBase မှားနေပါသည်။")
        End If

        Dim expectedBase As Decimal =
            Math.Round(
                line.Quantity * line.UnitFactorToBase,
                6,
                MidpointRounding.AwayFromZero)

        If Math.Abs(expectedBase - line.BaseQuantity) > 0.0001D Then
            Throw New InvalidOperationException(
                line.Barcode & " BaseQuantity မကိုက်ပါ။")
        End If

        Dim sourceCurrency As String =
            If(line.PriceSourceCurrencyCode, "").
                Trim().
                ToUpperInvariant()

        If sourceCurrency <> "MMK" AndAlso sourceCurrency <> "USD" Then
            Throw New InvalidOperationException(
                line.Barcode & " Price Source Currency သည် MMK/USD ဖြစ်ရမည်။")
        End If

        Dim expectedMMK As Decimal

        If sourceCurrency = "USD" Then
            If line.PriceExchangeRate <= 0D Then
                Throw New InvalidOperationException(
                    line.Barcode & " USD exchange rate မရှိပါ။")
            End If

            expectedMMK =
                Math.Round(
                    line.PriceSourceUnitPrice * line.PriceExchangeRate,
                    0,
                    MidpointRounding.AwayFromZero)
        Else
            expectedMMK =
                Math.Round(
                    line.PriceSourceUnitPrice,
                    0,
                    MidpointRounding.AwayFromZero)

            If Math.Abs(line.PriceExchangeRate - 1D) > 0.000001D Then
                Throw New InvalidOperationException(
                    line.Barcode & " MMK price rate သည် 1 ဖြစ်ရမည်။")
            End If
        End If

        If Math.Abs(expectedMMK - line.UnitPriceMMK) > 0.01D Then
            Throw New InvalidOperationException(
                line.Barcode & " USD/MMK price calculation မကိုက်ပါ။")
        End If

        If line.UnitBreakdown Is Nothing OrElse line.UnitBreakdown.Count = 0 Then
            Throw New InvalidOperationException(
                line.Barcode & " Unit Breakdown မရှိပါ။")
        End If

        Dim breakdownBase As Decimal =
            line.UnitBreakdown.Sum(Function(x) x.BaseQuantity)

        If Math.Abs(breakdownBase - line.BaseQuantity) > 0.0001D Then
            Throw New InvalidOperationException(
                line.Barcode & " Unit Breakdown BaseQty မကိုက်ပါ။")
        End If
    End Sub

End Module