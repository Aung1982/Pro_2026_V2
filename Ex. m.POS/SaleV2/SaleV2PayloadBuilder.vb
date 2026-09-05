'Imports Newtonsoft.Json.Linq

'Public Module SaleV2PayloadBuilder

'    Public Function BuildRequest(ByVal sale As SaleV2PostData) As JObject
'        ValidateSale(sale)

'        Dim request As New JObject()

'        request("payloadVersion") = 2
'        request("clientRequestId") = sale.ClientRequestId.ToString()
'        request("tenantKey") = sale.TenantKey
'        request("saleNo") = sale.SaleNo
'        request("saleDate") = sale.SaleDate.ToString("yyyy-MM-ddTHH:mm:ss")
'        request("storeName") = sale.StoreName
'        request("createdBy") = sale.CreatedBy
'        If String.IsNullOrWhiteSpace(sale.Device) Then
'            request("device") = JValue.CreateNull()
'        Else
'            request("device") = sale.Device
'        End If
'        request("originMode") = sale.OriginMode.Trim().ToUpperInvariant()
'        If sale.CustomerId.HasValue AndAlso sale.CustomerId.Value > 0 Then
'            request("customerId") = sale.CustomerId.Value
'        Else
'            request("customerId") = JValue.CreateNull()
'        End If

'        request("saleType") = If(sale.SaleType, "").Trim().ToUpperInvariant()
'        'If sale.DeliveryAID.HasValue AndAlso sale.DeliveryAID.Value > 0 Then
'        '    request("deliveryAID") = New JValue(sale.DeliveryAID.Value)
'        'Else
'        '    request("deliveryAID") = JValue.CreateNull()
'        'End If
'        'If sale.DeliveryManAID.HasValue AndAlso sale.DeliveryManAID.Value > 0 Then
'        '    request("deliveryManAID") = New JValue(sale.DeliveryManAID.Value)
'        'Else
'        '    request("deliveryManAID") = JValue.CreateNull()
'        'End If
'        'request("deliveryAID") = If(sale.DeliveryAID.HasValue AndAlso sale.DeliveryAID.Value > 0, CType(sale.DeliveryAID.Value, Object), JValue.CreateNull())
'        'request("deliveryManAID") = If(sale.DeliveryManAID.HasValue AndAlso sale.DeliveryManAID.Value > 0, CType(sale.DeliveryManAID.Value, Object), JValue.CreateNull())
'        request("deliveryAID") = If(sale.DeliveryAID.HasValue AndAlso sale.DeliveryAID.Value > 0, New JValue(sale.DeliveryAID.Value), JValue.CreateNull())
'        request("deliveryManAID") = If(sale.DeliveryManAID.HasValue AndAlso sale.DeliveryManAID.Value > 0, New JValue(sale.DeliveryManAID.Value), JValue.CreateNull())
'        request("deliveryRemark") = If(String.IsNullOrWhiteSpace(sale.DeliveryRemark), JValue.CreateNull(), CType(sale.DeliveryRemark, Object))
'        request("deliveryPicked") = sale.DeliveryPicked
'        'request("subTotal") = sale.SubTotal
'        'request("discountTotal") = sale.DiscountTotal
'        'request("taxTotal") = sale.TaxTotal
'        'request("grandTotal") = sale.GrandTotal

'        request("subTotal") = sale.SubTotal
'        request("discountTotal") = sale.DiscountTotal
'        request("promotionDiscount") = Math.Round(sale.PromotionDiscount, 4, MidpointRounding.AwayFromZero)
'        request("manualDiscount") = Math.Round(sale.ManualDiscount, 4, MidpointRounding.AwayFromZero)
'        request("voucherDiscount") = Math.Round(sale.VoucherDiscount, 4, MidpointRounding.AwayFromZero)
'        request("taxTotal") = sale.TaxTotal
'        request("grandTotal") = sale.GrandTotal

'        If sale.PaymentAccountId.HasValue Then
'            request("paymentAccountId") = sale.PaymentAccountId.Value
'        Else
'            request("paymentAccountId") = JValue.CreateNull()
'        End If

'        If String.IsNullOrWhiteSpace(sale.PaymentAccountName) Then
'            request("paymentAccountName") = JValue.CreateNull()
'        Else
'            request("paymentAccountName") = sale.PaymentAccountName
'        End If

'        Dim payments As New JArray()
'        For Each p As SaleV2PaymentData In sale.Payments
'            payments.Add(
'        New JObject From {
'            {"paymentAccountId", p.PaymentAccountId},
'            {"paymentAccountName", p.PaymentAccountName},
'            {"paymentType", p.PaymentType},
'            {"amount", p.Amount}
'        })
'        Next

'        request("payments") = payments
'        'request("legacy") = If(sale.Legacy, New JObject())
'        'request("legacy") = BuildLegacyPayload(sale.Legacy)
'        'request("legacy") = BuildLegacyPayload(If(sale.Legacy, New JObject()))
'        request("legacy") = BuildLegacyPayload(If(sale.Legacy, New JObject()), sale.TenantKey, sale)
'        Dim lines As New JArray()
'        For Each line As SaleV2LineData In sale.Lines.OrderBy(Function(x) x.LineNumber)
'            Dim j As New JObject()
'            j("lineNumber") = line.LineNumber
'            If line.LegacyStockAID.HasValue Then
'                j("legacyStockAID") = line.LegacyStockAID.Value
'            Else
'                j("legacyStockAID") = JValue.CreateNull()
'            End If

'            j("barcode") = line.Barcode
'            j("stockName") = line.StockName
'            j("saleUnit") = line.SaleUnit
'            j("quantity") = Math.Round(line.Quantity, 6, MidpointRounding.AwayFromZero)
'            j("unitFactorToBase") = Math.Round(line.UnitFactorToBase, 6, MidpointRounding.AwayFromZero)
'            j("baseUnit") = line.BaseUnit
'            j("baseQuantity") = Math.Round(line.BaseQuantity, 6, MidpointRounding.AwayFromZero)
'            j("priceSourceCurrencyCode") = line.PriceSourceCurrencyCode.Trim().ToUpperInvariant()
'            j("priceSourceUnitPrice") = Math.Round(line.PriceSourceUnitPrice, 6, MidpointRounding.AwayFromZero)
'            j("priceExchangeRate") = Math.Round(line.PriceExchangeRate, 6, MidpointRounding.AwayFromZero)

'            'j("unitPriceMMK") = Math.Round(line.UnitPriceMMK, 0, MidpointRounding.AwayFromZero)
'            'j("isNoStock") = line.IsNoStock
'            'j("isFOC") = line.IsFOC

'            j("unitPriceMMK") = Math.Round(line.UnitPriceMMK, 0, MidpointRounding.AwayFromZero)
'            j("promotionDiscount") = Math.Round(line.PromotionDiscount, 4, MidpointRounding.AwayFromZero)
'            j("manualDiscount") = Math.Round(line.ManualDiscount, 4, MidpointRounding.AwayFromZero)
'            j("isNoStock") = line.IsNoStock
'            j("isFOC") = line.IsFOC
'            j("trackingType") = NormalizeTrackingType(line.TrackingType)

'            If line.ExpiryDate.HasValue Then
'                j("expiryDate") = line.ExpiryDate.Value.ToString("yyyy-MM-ddTHH:mm:ss")
'            Else
'                j("expiryDate") = JValue.CreateNull()
'            End If

'            If String.IsNullOrWhiteSpace(line.IMEI) Then
'                j("imei") = JValue.CreateNull()
'            Else
'                j("imei") = line.IMEI
'            End If

'            'Service Sale V2 (SQL/API 051)
'            j("lineType") = If(line.LineType, "ITEM").Trim().ToUpperInvariant()
'            If line.ServiceAID.HasValue AndAlso line.ServiceAID.Value > 0 Then
'                j("serviceAID") = line.ServiceAID.Value
'            Else
'                j("serviceAID") = JValue.CreateNull()
'            End If
'            If line.SubServiceAID.HasValue AndAlso line.SubServiceAID.Value > 0 Then
'                j("subServiceAID") = line.SubServiceAID.Value
'            Else
'                j("subServiceAID") = JValue.CreateNull()
'            End If
'            'j("serviceCategorySnapshot") = If(String.IsNullOrWhiteSpace(line.ServiceCategorySnapshot), JValue.CreateNull(), CType(line.ServiceCategorySnapshot, Object))
'            'j("serviceNameSnapshot") = If(String.IsNullOrWhiteSpace(line.ServiceNameSnapshot), JValue.CreateNull(), CType(line.ServiceNameSnapshot, Object))
'            'j("serviceStaffSnapshot") = If(String.IsNullOrWhiteSpace(line.ServiceStaffSnapshot), JValue.CreateNull(), CType(line.ServiceStaffSnapshot, Object))
'            If String.IsNullOrWhiteSpace(line.ServiceCategorySnapshot) Then
'                j("serviceCategorySnapshot") = JValue.CreateNull()
'            Else
'                j("serviceCategorySnapshot") = New JValue(line.ServiceCategorySnapshot)
'            End If

'            If String.IsNullOrWhiteSpace(line.ServiceNameSnapshot) Then
'                j("serviceNameSnapshot") = JValue.CreateNull()
'            Else
'                j("serviceNameSnapshot") = New JValue(line.ServiceNameSnapshot)
'            End If

'            If String.IsNullOrWhiteSpace(line.ServiceStaffSnapshot) Then
'                j("serviceStaffSnapshot") = JValue.CreateNull()
'            Else
'                j("serviceStaffSnapshot") = New JValue(line.ServiceStaffSnapshot)
'            End If
'            Dim breakdowns As New JArray()
'            For Each b As SaleV2UnitBreakdownData In
'                line.UnitBreakdown.OrderBy(Function(x) x.SortOrder)
'                Dim jb As New JObject()
'                jb("sortOrder") = b.SortOrder
'                jb("unitName") = b.UnitName
'                jb("factorToBase") = Math.Round(b.FactorToBase, 6, MidpointRounding.AwayFromZero)
'                jb("quantity") = Math.Round(b.Quantity, 6, MidpointRounding.AwayFromZero)
'                jb("baseQuantity") = Math.Round(b.BaseQuantity, 6, MidpointRounding.AwayFromZero)
'                jb("isBaseUnit") = b.IsBaseUnit
'                breakdowns.Add(jb)
'            Next
'            j("unitBreakdown") = breakdowns
'            lines.Add(j)
'        Next
'        request("lines") = lines
'        Return request
'    End Function
'    Private Function BuildLegacyPayload(oldLegacy As JObject, tenantKey As String, sale As SaleV2PostData) As JObject
'        Dim legacy As New JObject()
'        Dim saleItems As New JArray()
'        Dim expiryItems As New JArray()

'        Dim canonicalSaleType As String = If(sale.SaleType, "").Trim().ToUpperInvariant()
'        Dim canonicalDeliveryAID As Integer = If(sale.DeliveryAID.HasValue, sale.DeliveryAID.Value, 0)
'        Dim canonicalDeliveryManAID As Integer = If(sale.DeliveryManAID.HasValue, sale.DeliveryManAID.Value, 0)
'        Dim canonicalDeliveryCashType As String = If(canonicalSaleType = "COD", "COD", "")
'        Dim canonicalIsCredit As Integer = If(canonicalSaleType = "CREDIT", 1, 0)
'        Dim canonicalDeliveryRemark As String = If(sale.DeliveryRemark, "")
'        Dim canonicalIsPick As Integer = If(sale.DeliveryPicked, 1, 0)
'        Dim oldItems As JArray =
'        TryCast(oldLegacy("address"), JArray)
'        Dim saleNo As String = GetLegacySaleNo(oldLegacy)

'        Dim expiryMode As Boolean = ToBooleanV2(oldLegacy("is_ExpiredUsed"))
'        Dim imeiMode As Boolean = ToBooleanV2(oldLegacy("is_ImeiUsed"))
'        If expiryMode AndAlso imeiMode Then
'            Throw New InvalidOperationException("IMEI and Expiry modes cannot be enabled together.")
'        End If
'        If oldItems IsNot Nothing Then
'            For Each token As JToken In oldItems
'                Dim oldItem As JObject = TryCast(token, JObject)
'                If oldItem Is Nothing Then Continue For
'                Dim item As New JObject()
'                item("vNo") = saleNo
'                item("barcode") = Convert.ToString(oldItem("BCode"))
'                item("stockName") = Convert.ToString(oldItem("StockName"))
'                item("category") = Convert.ToString(oldItem("Catg"))
'                item("tenantKey") = tenantKey
'                item("qty") = ToDecimalV2(oldItem("sQty"))
'                item("price") = ToDecimalV2(oldItem("DpyPrice"))
'                item("store") = Convert.ToString(oldItem("Store"))
'                item("purchaseQty") = ToDecimalV2(oldItem("pQty"))
'                item("saleUnitName") = Convert.ToString(oldItem("sUName"))
'                item("displayUnitPriceName") = Convert.ToString(oldItem("duPriceName"))
'                item("saveSaleUnitName") = Convert.ToString(oldItem("SaveSuName"))
'                item("saveSaleUnitQtyFormulaList") = Convert.ToString(oldItem("SaveSuQtyFList"))
'                item("saveSaleUnitQty") = Convert.ToString(oldItem("SaveSuQty"))
'                item("discount") = ToDecimalV2(oldItem("Discount"))
'                item("isFOC") = ToIntegerV2(oldItem("isFOC"))
'                item("services") = Convert.ToString(oldItem("Services"))

'                Dim trackingValue As String = Convert.ToString(oldItem("ExpDate")).Trim()
'                If expiryMode AndAlso trackingValue <> "" Then
'                    Dim parsedExpiry As DateTime
'                    If Not DateTime.TryParseExact(
'                        trackingValue,
'                        "yyyy-MM-dd",
'                        Globalization.CultureInfo.InvariantCulture,
'                        Globalization.DateTimeStyles.None,
'                        parsedExpiry) Then
'                        Throw New InvalidOperationException(
'                            "Legacy ExpiryDate must be yyyy-MM-dd. Barcode: " & Convert.ToString(oldItem("BCode")))
'                    End If
'                    item("expiryDate") = parsedExpiry.ToString("yyyy-MM-dd")
'                    item("imei") = JValue.CreateNull()

'                    Dim expItem As New JObject()
'                    expItem("barcode") = Convert.ToString(oldItem("BCode"))
'                    expItem("qty") = ToDecimalV2(oldItem("pQty"))
'                    expItem("store") = Convert.ToString(oldItem("Store"))
'                    expItem("tenantKey") = tenantKey
'                    expItem("expiryDate") = parsedExpiry.ToString("yyyy-MM-dd")
'                    expiryItems.Add(expItem)
'                ElseIf imeiMode AndAlso trackingValue <> "" Then
'                    item("expiryDate") = JValue.CreateNull()
'                    item("imei") = trackingValue
'                Else
'                    item("expiryDate") = JValue.CreateNull()
'                    item("imei") = JValue.CreateNull()
'                End If

'                If canonicalSaleType = "COD" Then
'                    legacy("cashAmount") = 0D
'                    legacy("bankAmount") = 0D
'                    legacy("netCreditSaleAmount") = 0D
'                Else
'                    legacy("cashAmount") = ToDecimalV2(oldLegacy("_CashAmt"))
'                    legacy("bankAmount") = ToDecimalV2(oldLegacy("_BnkAmt"))
'                    legacy("netCreditSaleAmount") = ToDecimalV2(oldLegacy("_NetCrdSaleAmt"))
'                End If
'                legacy("bankName") = Convert.ToString(oldLegacy("bankName"))
'                legacy("loginCashAccount") = Convert.ToString(oldLegacy("LoginCashAccount"))
'                legacy("loginStore") = Convert.ToString(oldLegacy("LoginStore"))
'                legacy("registeredAccountNo") = Convert.ToString(oldLegacy("RegAcNo"))
'                legacy("customerId") = ToIntegerV2(oldLegacy("CustID"))
'                legacy("deliveryAID") = canonicalDeliveryAID
'                legacy("deliveryManAID") = canonicalDeliveryManAID
'                legacy("deliveryCashType") = canonicalDeliveryCashType
'                legacy("isCreditSale") = canonicalIsCredit
'                legacy("isConsignment") = If(Convert.ToBoolean(oldLegacy("is_Consigment")), 1, 0)
'                legacy("isExpiry") = If(Convert.ToBoolean(oldLegacy("is_ExpiredUsed")), 1, 0)
'                legacy("isIMEI") = If(Convert.ToBoolean(oldLegacy("is_ImeiUsed")), 1, 0)
'                legacy("isOfflineSale") = 0
'                legacy("loginDate") = Convert.ToString(oldLegacy("LoginDate"))

'                item("bankName") = Convert.ToString(oldLegacy("bankName"))
'                item("cashier") = Convert.ToString(oldLegacy("LoginUser"))
'                item("counter") = ""
'                item("customerId") = ToIntegerV2(oldLegacy("CustID"))
'                item("deliveryAID") = canonicalDeliveryAID
'                item("deliveryManAID") = canonicalDeliveryManAID
'                item("deliveryCashType") = canonicalDeliveryCashType
'                item("deliveryRemark") = canonicalDeliveryRemark
'                item("isPick") = canonicalIsPick
'                item("device") = Convert.ToString(oldLegacy("Machinetype"))
'                item("isConsignment") = ToIntegerV2(oldItem("isConsign"))
'                item("isCreditSale") = canonicalIsCredit
'                item("isFOC") = ToIntegerV2(oldItem("isFOC"))
'                item("standardCurrency") = Convert.ToString(oldLegacy("Std_Currency"))
'                item("currencyRate") = ToDecimalV2(oldLegacy("Currency_Rate"))
'                item("isFIFOUsed") = Convert.ToString(oldLegacy("isFIFOUsed"))
'                item("isLIFOUsed") = Convert.ToString(oldLegacy("isLifoUsed"))
'                item("unitFormula") = Convert.ToString(oldItem("uFormula"))
'                item("unitName") = Convert.ToString(oldItem("pUName"))
'                item("tax") = ToDecimalV2(oldItem("TaxRate"))
'                item("serviceStaff") = Convert.ToString(oldItem("SrvStaff"))
'                item("linkStaff") = Convert.ToString(oldItem("LinkStaff"))
'                item("serviceAID") = Convert.ToString(oldItem("SrvAID"))
'                item("isIMEIUsed") = If(imeiMode AndAlso trackingValue <> "", 1, 0)
'                item("voucherPaid") = 0D
'                saleItems.Add(item)
'            Next
'        End If

'        legacy("deliveryAID") = canonicalDeliveryAID
'        legacy("deliveryManAID") = canonicalDeliveryManAID
'        legacy("deliveryCashType") = canonicalDeliveryCashType
'        legacy("isCreditSale") = canonicalIsCredit
'        If canonicalSaleType = "COD" Then
'            legacy("cashAmount") = 0D
'            legacy("bankAmount") = 0D
'            legacy("netCreditSaleAmount") = 0D
'        End If

'        legacy("saleItems") = saleItems
'        legacy("expiryItems") = expiryItems
'        Return legacy
'    End Function
'    Private Function GetLegacySaleNo(ByVal oldLegacy As JObject) As String
'        Dim vrList As JArray = TryCast(oldLegacy("P_Vrlist"), JArray)
'        If vrList Is Nothing OrElse vrList.Count <= 3 Then
'            Return ""
'        End If
'        Dim obj As JObject = TryCast(vrList(3), JObject)
'        If obj Is Nothing Then Return ""
'        Return Convert.ToString(obj("Label"))
'    End Function
'    Private Function NormalizeTrackingType(ByVal value As String) As String
'        Return If(value, "NONE").Trim().ToUpperInvariant()
'    End Function

'    Private Function ToBooleanV2(ByVal token As JToken) As Boolean
'        If token Is Nothing OrElse token.Type = JTokenType.Null Then Return False
'        Dim b As Boolean
'        If Boolean.TryParse(Convert.ToString(token), b) Then Return b
'        Dim i As Integer
'        If Integer.TryParse(Convert.ToString(token), i) Then Return i <> 0
'        Return False
'    End Function

'    Private Function ToDecimalV2(ByVal token As JToken) As Decimal
'        If token Is Nothing Then Return 0D
'        Dim value As Decimal = 0D
'        Decimal.TryParse(Convert.ToString(token), value)
'        Return value
'    End Function
'    Private Function ToIntegerV2(ByVal token As JToken) As Integer
'        If token Is Nothing Then Return 0
'        Dim value As Integer = 0
'        Integer.TryParse(Convert.ToString(token), value)
'        Return value
'    End Function
'    'Private Function BuildLegacyPayload(ByVal oldLegacy As JObject) As JObject
'    '    Dim legacy As New JObject()
'    '    legacy("saleItems") =
'    '    If(oldLegacy("address") Is Nothing,
'    '       New JArray(),
'    '       oldLegacy("address").DeepClone())
'    '    Return legacy
'    'End Function
'    Private Sub ValidateSale(ByVal sale As SaleV2PostData)
'        If sale Is Nothing Then
'            Throw New InvalidOperationException("Sale V2 payload is missing.")
'        End If
'        If sale.ClientRequestId = Guid.Empty Then
'            Throw New InvalidOperationException("ClientRequestId is required.")
'        End If
'        If String.IsNullOrWhiteSpace(sale.TenantKey) Then
'            Throw New InvalidOperationException("TenantKey is required.")
'        End If
'        If String.IsNullOrWhiteSpace(sale.SaleNo) Then
'            Throw New InvalidOperationException("SaleNo is required.")
'        End If

'        If String.IsNullOrWhiteSpace(sale.StoreName) Then
'            Throw New InvalidOperationException("StoreName is required.")
'        End If

'        Dim mode As String = If(sale.OriginMode, "").Trim().ToUpperInvariant()

'        If mode <> "ONLINE" AndAlso mode <> "OFFLINE" Then
'            Throw New InvalidOperationException(
'                "OriginMode must be ONLINE or OFFLINE.")
'        End If

'        Dim saleType As String = If(sale.SaleType, "").Trim().ToUpperInvariant()
'        If saleType <> "CASH" AndAlso saleType <> "CREDIT" AndAlso saleType <> "COD" Then
'            Throw New InvalidOperationException("SaleType must be CASH, CREDIT or COD.")
'        End If

'        Dim paidTotal As Decimal = 0D
'        If sale.Payments IsNot Nothing Then paidTotal = sale.Payments.Sum(Function(x) x.Amount)
'        Dim remain As Decimal = sale.GrandTotal - paidTotal

'        If paidTotal - sale.GrandTotal > 0.01D Then
'            Throw New InvalidOperationException("Paid amount exceeds Sale GrandTotal.")
'        End If

'        If saleType = "COD" Then
'            If Not sale.DeliveryAID.HasValue OrElse sale.DeliveryAID.Value <= 0 Then
'                Throw New InvalidOperationException("COD Sale အတွက် Delivery Service ရွေးချယ်ရပါမည်။")
'            End If
'            If sale.GrandTotal <= 0.01D Then
'                Throw New InvalidOperationException("COD Sale Total သည် 0 ထက်ကြီးရပါမည်။")
'            End If
'            If sale.Payments IsNot Nothing AndAlso sale.Payments.Count > 0 Then
'                Throw New InvalidOperationException("COD Sale တွင် Cash/Bank payment မပါရပါ။")
'            End If
'        ElseIf saleType = "CREDIT" Then
'            If Not sale.CustomerId.HasValue OrElse sale.CustomerId.Value <= 0 Then
'                Throw New InvalidOperationException("Credit Sale အတွက် Customer လိုအပ်ပါသည်။")
'            End If
'            If remain <= 0.01D Then
'                Throw New InvalidOperationException("Credit Sale တွင် ရရန်ငွေ ရှိရပါမည်။")
'            End If
'        ElseIf Math.Abs(remain) > 0.01D Then
'            Throw New InvalidOperationException("Cash Sale သည် အပြည့်အဝပေးချေပြီး ဖြစ်ရပါမည်။")
'        End If

'        If sale.DeliveryManAID.HasValue AndAlso sale.DeliveryManAID.Value > 0 AndAlso
'           (Not sale.DeliveryAID.HasValue OrElse sale.DeliveryAID.Value <= 0) Then
'            Throw New InvalidOperationException("Rider ရွေးထားပါက Delivery Service လိုအပ်ပါသည်။")
'        End If

'        If sale.DeliveryPicked AndAlso
'           (Not sale.DeliveryManAID.HasValue OrElse sale.DeliveryManAID.Value <= 0) Then
'            Throw New InvalidOperationException("Delivery Picked အဖြစ်သတ်မှတ်ရန် Rider ရွေးထားရပါမည်။")
'        End If

'        If sale.Lines Is Nothing OrElse sale.Lines.Count = 0 Then
'            Throw New InvalidOperationException(
'                "Sale line is required.")
'        End If

'        For Each line As SaleV2LineData In sale.Lines
'            ValidateLine(line)
'        Next

'        If sale.OriginMode.Trim().ToUpperInvariant() = "OFFLINE" AndAlso
'           sale.Lines.Any(Function(x) NormalizeTrackingType(x.TrackingType) = "IMEI" OrElse
'                                     NormalizeTrackingType(x.TrackingType) = "EXPIRY") Then
'            Throw New InvalidOperationException(
'                "IMEI/Expiry Sale V2 is ONLINE-only in tracking v1.0.")
'        End If

'        Dim itemLines = sale.Lines.
'            Where(Function(x) Not String.Equals(If(x.LineType, "ITEM").Trim(), "SERVICE", StringComparison.OrdinalIgnoreCase))

'        Dim duplicateNone = itemLines.
'            Where(Function(x) NormalizeTrackingType(x.TrackingType) = "NONE").
'            GroupBy(Function(x) If(x.Barcode, "").Trim().ToUpperInvariant() & "|" &
'                               If(x.SaleUnit, "").Trim().ToUpperInvariant()).
'            Any(Function(g) g.Count() > 1)
'        If duplicateNone Then
'            Throw New InvalidOperationException(
'                "Duplicate NONE Barcode + SaleUnit ရှိနေပါသည်။ Qty ကို line တစ်ကြောင်းထဲ စုပေးပါ။")
'        End If

'        Dim duplicateExpiry = itemLines.
'            Where(Function(x) NormalizeTrackingType(x.TrackingType) = "EXPIRY").
'            GroupBy(Function(x) x.Barcode.Trim().ToUpperInvariant() & "|" &
'                               x.SaleUnit.Trim().ToUpperInvariant() & "|" &
'                               If(x.ExpiryDate.HasValue, x.ExpiryDate.Value.ToString("yyyy-MM-dd"), "")).
'            Any(Function(g) g.Count() > 1)
'        If duplicateExpiry Then
'            Throw New InvalidOperationException(
'                "Same Barcode + Unit + ExpiryDate ကို line နှစ်ကြောင်းမထားရပါ။ Qty ကိုစုပါ။")
'        End If

'        Dim duplicateImei = itemLines.
'            Where(Function(x) NormalizeTrackingType(x.TrackingType) = "IMEI").
'            GroupBy(Function(x) If(x.IMEI, "").Trim().ToUpperInvariant()).
'            Any(Function(g) g.Count() > 1)
'        If duplicateImei Then
'            Throw New InvalidOperationException("Same IMEI ကို Voucher တစ်စောင်ထဲ နှစ်ကြိမ်ရောင်းမရပါ။")
'        End If
'    End Sub
'    Private Sub ValidateLine(ByVal line As SaleV2LineData)

'        If line Is Nothing Then
'            Throw New InvalidOperationException("Sale line is missing.")
'        End If

'        If line.LineNumber <= 0 Then
'            Throw New InvalidOperationException("Invalid Sale LineNumber.")
'        End If

'        Dim lineType As String =
'            If(line.LineType, "ITEM").Trim().ToUpperInvariant()

'        Dim trackingType As String =
'            If(line.TrackingType, "NONE").Trim().ToUpperInvariant()

'        Dim sourceCurrency As String =
'            If(line.PriceSourceCurrencyCode, "").Trim().ToUpperInvariant()

'        '========================================================
'        ' Common rules
'        '========================================================
'        If lineType <> "ITEM" AndAlso lineType <> "SERVICE" Then
'            Throw New InvalidOperationException(
'                "Invalid LineType: " & lineType)
'        End If

'        If line.Quantity <= 0D Then
'            Throw New InvalidOperationException(
'                "Sale Qty must be greater than zero.")
'        End If

'        If line.UnitFactorToBase <= 0D Then
'            Throw New InvalidOperationException(
'                "UnitFactorToBase must be greater than zero.")
'        End If

'        If trackingType <> "NONE" AndAlso
'           trackingType <> "EXPIRY" AndAlso
'           trackingType <> "IMEI" Then

'            Throw New InvalidOperationException(
'                "Invalid TrackingType: " & trackingType)
'        End If

'        '========================================================
'        ' SERVICE
'        '========================================================
'        If lineType = "SERVICE" Then

'            'Service has no stock barcode.
'            If Not line.ServiceAID.HasValue OrElse
'               line.ServiceAID.Value <= 0 Then

'                Throw New InvalidOperationException(
'                    "ServiceAID is required for SERVICE line.")
'            End If

'            If String.IsNullOrWhiteSpace(line.ServiceNameSnapshot) Then
'                Throw New InvalidOperationException(
'                    "ServiceNameSnapshot is required for SERVICE line.")
'            End If

'            'SubServiceAID can be Nothing.
'            'SQL 051 can resolve it using
'            'ServiceAID + ServiceNameSnapshot.

'            If Not line.IsNoStock Then
'                Throw New InvalidOperationException(
'                    "SERVICE line must be IsNoStock=True.")
'            End If

'            If Math.Abs(line.BaseQuantity) > 0.000001D Then
'                Throw New InvalidOperationException(
'                    "SERVICE BaseQuantity must be 0.")
'            End If

'            If trackingType <> "NONE" Then
'                Throw New InvalidOperationException(
'                    "SERVICE TrackingType must be NONE.")
'            End If

'            If line.ExpiryDate.HasValue OrElse
'               Not String.IsNullOrWhiteSpace(line.IMEI) Then

'                Throw New InvalidOperationException(
'                    "SERVICE line cannot use IMEI/Expiry tracking.")
'            End If

'            'Service Sale is MMK only.
'            If sourceCurrency <> "MMK" Then
'                Throw New InvalidOperationException(
'                    "SERVICE price source must be MMK.")
'            End If

'            If Math.Abs(line.PriceExchangeRate - 1D) > 0.000001D Then
'                Throw New InvalidOperationException(
'                    "SERVICE MMK price rate must be 1.")
'            End If

'            Dim expectedServiceMMK As Decimal =
'                Math.Round(
'                    line.PriceSourceUnitPrice,
'                    0,
'                    MidpointRounding.AwayFromZero)

'            If Math.Abs(expectedServiceMMK - line.UnitPriceMMK) > 0.01D Then
'                Throw New InvalidOperationException(
'                    "SERVICE MMK price calculation mismatch.")
'            End If

'            'Service does not require BaseUnit/BaseQty stock conversion.
'            'Current POS may send a compatibility UnitBreakdown with BaseQty=0.
'            If line.UnitBreakdown IsNot Nothing Then

'                For Each b As SaleV2UnitBreakdownData In line.UnitBreakdown

'                    If b.Quantity < 0D Then
'                        Throw New InvalidOperationException(
'                            "SERVICE UnitBreakdown Quantity cannot be negative.")
'                    End If

'                    If b.FactorToBase <= 0D Then
'                        Throw New InvalidOperationException(
'                            "SERVICE UnitBreakdown FactorToBase must be greater than zero.")
'                    End If

'                    If Math.Abs(b.BaseQuantity) > 0.000001D Then
'                        Throw New InvalidOperationException(
'                            "SERVICE UnitBreakdown BaseQuantity must be 0.")
'                    End If

'                Next

'            End If

'            Exit Sub
'        End If

'        '========================================================
'        ' ITEM
'        '========================================================
'        If String.IsNullOrWhiteSpace(line.Barcode) Then
'            Throw New InvalidOperationException(
'                "Barcode is required.")
'        End If

'        If String.IsNullOrWhiteSpace(line.SaleUnit) Then
'            Throw New InvalidOperationException(
'                line.Barcode & " SaleUnit မရှိပါ။")
'        End If

'        If String.IsNullOrWhiteSpace(line.BaseUnit) Then
'            Throw New InvalidOperationException(
'                line.Barcode & " BaseUnit မရှိပါ။")
'        End If

'        If line.BaseQuantity <= 0D Then
'            Throw New InvalidOperationException(
'                line.Barcode & " BaseQuantity must be greater than zero.")
'        End If

'        Dim expectedBase As Decimal =
'            Math.Round(
'                line.Quantity * line.UnitFactorToBase,
'                6,
'                MidpointRounding.AwayFromZero)

'        If Math.Abs(expectedBase - line.BaseQuantity) > 0.0001D Then
'            Throw New InvalidOperationException(
'                line.Barcode & " BaseQuantity မကိုက်ပါ။")
'        End If

'        '========================================================
'        ' ITEM Price
'        '========================================================
'        If sourceCurrency <> "MMK" AndAlso
'           sourceCurrency <> "USD" Then

'            Throw New InvalidOperationException(
'                line.Barcode &
'                " Price Source Currency သည် MMK/USD ဖြစ်ရမည်။")
'        End If

'        Dim expectedMMK As Decimal

'        If sourceCurrency = "USD" Then

'            If line.PriceExchangeRate <= 0D Then
'                Throw New InvalidOperationException(
'                    line.Barcode & " USD exchange rate မရှိပါ။")
'            End If

'            expectedMMK =
'                Math.Round(
'                    line.PriceSourceUnitPrice *
'                    line.PriceExchangeRate,
'                    0,
'                    MidpointRounding.AwayFromZero)

'        Else

'            If Math.Abs(line.PriceExchangeRate - 1D) > 0.000001D Then
'                Throw New InvalidOperationException(
'                    line.Barcode &
'                    " MMK price rate သည် 1 ဖြစ်ရမည်။")
'            End If

'            expectedMMK =
'                Math.Round(
'                    line.PriceSourceUnitPrice,
'                    0,
'                    MidpointRounding.AwayFromZero)

'        End If

'        If Math.Abs(expectedMMK - line.UnitPriceMMK) > 0.01D Then
'            Throw New InvalidOperationException(
'                line.Barcode &
'                " USD/MMK price calculation မကိုက်ပါ။")
'        End If

'        '========================================================
'        ' ITEM Unit Breakdown
'        '========================================================
'        If line.UnitBreakdown Is Nothing OrElse
'           line.UnitBreakdown.Count = 0 Then
'            Throw New InvalidOperationException(line.Barcode & " Unit Breakdown မရှိပါ။")
'        End If

'        Dim breakdownBase As Decimal = line.UnitBreakdown.Sum(Function(x) x.BaseQuantity)

'        If Math.Abs(breakdownBase -
'            line.BaseQuantity) > 0.0001D Then
'            Throw New InvalidOperationException(line.Barcode & " Unit Breakdown BaseQty မကိုက်ပါ။")
'        End If

'        '========================================================
'        ' ITEM Tracking
'        '========================================================
'        If line.IsNoStock AndAlso
'           trackingType <> "NONE" Then
'            Throw New InvalidOperationException(line.Barcode & " No-stock item cannot use IMEI/Expiry tracking.")
'        End If

'        Select Case trackingType

'            Case "NONE"
'                If line.ExpiryDate.HasValue OrElse
'                   Not String.IsNullOrWhiteSpace(line.IMEI) Then
'                    Throw New InvalidOperationException(line.Barcode & " TrackingType NONE တွင် Expiry/IMEI မရှိရပါ။")
'                End If

'            Case "EXPIRY"

'                If Not line.ExpiryDate.HasValue Then
'                    Throw New InvalidOperationException(line.Barcode & " Expiry Date လိုအပ်ပါသည်။")
'                End If

'                If Not String.IsNullOrWhiteSpace(line.IMEI) Then
'                    Throw New InvalidOperationException(line.Barcode & " Expiry line တွင် IMEI မရှိရပါ။")
'                End If
'            Case "IMEI"

'                If String.IsNullOrWhiteSpace(line.IMEI) Then
'                    Throw New InvalidOperationException(line.Barcode & " IMEI လိုအပ်ပါသည်။")
'                End If

'                If line.ExpiryDate.HasValue Then
'                    Throw New InvalidOperationException(line.Barcode & " IMEI line တွင် Expiry Date မရှိရပါ။")
'                End If

'                If Math.Abs(line.Quantity - 1D) > 0.000001D OrElse
'                   Math.Abs(line.UnitFactorToBase - 1D) > 0.000001D OrElse
'                   Math.Abs(line.BaseQuantity - 1D) > 0.000001D Then

'                    Throw New InvalidOperationException(
'                        line.Barcode & " IMEI item သည် Qty=1, FactorToBase=1, BaseQty=1 ဖြစ်ရပါမည်။")
'                End If

'        End Select

'    End Sub
'End Module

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
        If sale.CustomerId.HasValue AndAlso sale.CustomerId.Value > 0 Then
            request("customerId") = sale.CustomerId.Value
        Else
            request("customerId") = JValue.CreateNull()
        End If

        'Service Receipt V2 Phase 3.
        If sale.ServiceReceiptId.HasValue AndAlso sale.ServiceReceiptId.Value > 0 Then
            request("serviceReceiptId") = sale.ServiceReceiptId.Value
        Else
            request("serviceReceiptId") = JValue.CreateNull()
        End If

        request("saleType") = If(sale.SaleType, "").Trim().ToUpperInvariant()
        'If sale.DeliveryAID.HasValue AndAlso sale.DeliveryAID.Value > 0 Then
        '    request("deliveryAID") = New JValue(sale.DeliveryAID.Value)
        'Else
        '    request("deliveryAID") = JValue.CreateNull()
        'End If
        'If sale.DeliveryManAID.HasValue AndAlso sale.DeliveryManAID.Value > 0 Then
        '    request("deliveryManAID") = New JValue(sale.DeliveryManAID.Value)
        'Else
        '    request("deliveryManAID") = JValue.CreateNull()
        'End If
        'request("deliveryAID") = If(sale.DeliveryAID.HasValue AndAlso sale.DeliveryAID.Value > 0, CType(sale.DeliveryAID.Value, Object), JValue.CreateNull())
        'request("deliveryManAID") = If(sale.DeliveryManAID.HasValue AndAlso sale.DeliveryManAID.Value > 0, CType(sale.DeliveryManAID.Value, Object), JValue.CreateNull())
        request("deliveryAID") = If(sale.DeliveryAID.HasValue AndAlso sale.DeliveryAID.Value > 0, New JValue(sale.DeliveryAID.Value), JValue.CreateNull())
        request("deliveryManAID") = If(sale.DeliveryManAID.HasValue AndAlso sale.DeliveryManAID.Value > 0, New JValue(sale.DeliveryManAID.Value), JValue.CreateNull())
        request("deliveryRemark") = If(String.IsNullOrWhiteSpace(sale.DeliveryRemark), JValue.CreateNull(), CType(sale.DeliveryRemark, Object))
        request("deliveryPicked") = sale.DeliveryPicked
        'request("subTotal") = sale.SubTotal
        'request("discountTotal") = sale.DiscountTotal
        'request("taxTotal") = sale.TaxTotal
        'request("grandTotal") = sale.GrandTotal

        request("subTotal") = sale.SubTotal
        request("discountTotal") = sale.DiscountTotal
        request("promotionDiscount") = Math.Round(sale.PromotionDiscount, 4, MidpointRounding.AwayFromZero)
        request("manualDiscount") = Math.Round(sale.ManualDiscount, 4, MidpointRounding.AwayFromZero)
        request("voucherDiscount") = Math.Round(sale.VoucherDiscount, 4, MidpointRounding.AwayFromZero)
        request("taxTotal") = sale.TaxTotal
        request("grandTotal") = sale.GrandTotal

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
        request("legacy") = BuildLegacyPayload(If(sale.Legacy, New JObject()), sale.TenantKey, sale)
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

            'j("unitPriceMMK") = Math.Round(line.UnitPriceMMK, 0, MidpointRounding.AwayFromZero)
            'j("isNoStock") = line.IsNoStock
            'j("isFOC") = line.IsFOC

            j("unitPriceMMK") = Math.Round(line.UnitPriceMMK, 0, MidpointRounding.AwayFromZero)
            j("promotionDiscount") = Math.Round(line.PromotionDiscount, 4, MidpointRounding.AwayFromZero)
            j("manualDiscount") = Math.Round(line.ManualDiscount, 4, MidpointRounding.AwayFromZero)
            j("isNoStock") = line.IsNoStock
            j("isFOC") = line.IsFOC
            j("trackingType") = NormalizeTrackingType(line.TrackingType)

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

            'Service Sale V2 (SQL/API 051)
            j("lineType") = If(line.LineType, "ITEM").Trim().ToUpperInvariant()
            If line.ServiceAID.HasValue AndAlso line.ServiceAID.Value > 0 Then
                j("serviceAID") = line.ServiceAID.Value
            Else
                j("serviceAID") = JValue.CreateNull()
            End If
            If line.SubServiceAID.HasValue AndAlso line.SubServiceAID.Value > 0 Then
                j("subServiceAID") = line.SubServiceAID.Value
            Else
                j("subServiceAID") = JValue.CreateNull()
            End If
            'j("serviceCategorySnapshot") = If(String.IsNullOrWhiteSpace(line.ServiceCategorySnapshot), JValue.CreateNull(), CType(line.ServiceCategorySnapshot, Object))
            'j("serviceNameSnapshot") = If(String.IsNullOrWhiteSpace(line.ServiceNameSnapshot), JValue.CreateNull(), CType(line.ServiceNameSnapshot, Object))
            'j("serviceStaffSnapshot") = If(String.IsNullOrWhiteSpace(line.ServiceStaffSnapshot), JValue.CreateNull(), CType(line.ServiceStaffSnapshot, Object))
            If String.IsNullOrWhiteSpace(line.ServiceCategorySnapshot) Then
                j("serviceCategorySnapshot") = JValue.CreateNull()
            Else
                    j("serviceCategorySnapshot") = New JValue(line.ServiceCategorySnapshot)
            End If

            If String.IsNullOrWhiteSpace(line.ServiceNameSnapshot) Then
                j("serviceNameSnapshot") = JValue.CreateNull()
            Else
                j("serviceNameSnapshot") = New JValue(line.ServiceNameSnapshot)
            End If

            If String.IsNullOrWhiteSpace(line.ServiceStaffSnapshot) Then
                j("serviceStaffSnapshot") = JValue.CreateNull()
            Else
                j("serviceStaffSnapshot") = New JValue(line.ServiceStaffSnapshot)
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
    Private Function BuildLegacyPayload(oldLegacy As JObject, tenantKey As String, sale As SaleV2PostData) As JObject
        Dim legacy As New JObject()
        Dim saleItems As New JArray()
        Dim expiryItems As New JArray()

        Dim canonicalSaleType As String = If(sale.SaleType, "").Trim().ToUpperInvariant()
        Dim canonicalDeliveryAID As Integer = If(sale.DeliveryAID.HasValue, sale.DeliveryAID.Value, 0)
        Dim canonicalDeliveryManAID As Integer = If(sale.DeliveryManAID.HasValue, sale.DeliveryManAID.Value, 0)
        Dim canonicalDeliveryCashType As String = If(canonicalSaleType = "COD", "COD", "")
        Dim canonicalIsCredit As Integer = If(canonicalSaleType = "CREDIT", 1, 0)
        Dim canonicalDeliveryRemark As String = If(sale.DeliveryRemark, "")
        Dim canonicalIsPick As Integer = If(sale.DeliveryPicked, 1, 0)
        Dim oldItems As JArray =
        TryCast(oldLegacy("address"), JArray)
        Dim saleNo As String = GetLegacySaleNo(oldLegacy)

        Dim expiryMode As Boolean = ToBooleanV2(oldLegacy("is_ExpiredUsed"))
        Dim imeiMode As Boolean = ToBooleanV2(oldLegacy("is_ImeiUsed"))
        If expiryMode AndAlso imeiMode Then
            Throw New InvalidOperationException("IMEI and Expiry modes cannot be enabled together.")
        End If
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

                Dim trackingValue As String = Convert.ToString(oldItem("ExpDate")).Trim()
                If expiryMode AndAlso trackingValue <> "" Then
                    Dim parsedExpiry As DateTime
                    If Not DateTime.TryParseExact(
                        trackingValue,
                        "yyyy-MM-dd",
                        Globalization.CultureInfo.InvariantCulture,
                        Globalization.DateTimeStyles.None,
                        parsedExpiry) Then
                        Throw New InvalidOperationException(
                            "Legacy ExpiryDate must be yyyy-MM-dd. Barcode: " & Convert.ToString(oldItem("BCode")))
                    End If
                    item("expiryDate") = parsedExpiry.ToString("yyyy-MM-dd")
                    item("imei") = JValue.CreateNull()

                    Dim expItem As New JObject()
                    expItem("barcode") = Convert.ToString(oldItem("BCode"))
                    expItem("qty") = ToDecimalV2(oldItem("pQty"))
                    expItem("store") = Convert.ToString(oldItem("Store"))
                    expItem("tenantKey") = tenantKey
                    expItem("expiryDate") = parsedExpiry.ToString("yyyy-MM-dd")
                    expiryItems.Add(expItem)
                ElseIf imeiMode AndAlso trackingValue <> "" Then
                    item("expiryDate") = JValue.CreateNull()
                    item("imei") = trackingValue
                Else
                    item("expiryDate") = JValue.CreateNull()
                    item("imei") = JValue.CreateNull()
                End If

                If canonicalSaleType = "COD" Then
                    legacy("cashAmount") = 0D
                    legacy("bankAmount") = 0D
                    legacy("netCreditSaleAmount") = 0D
                Else
                    legacy("cashAmount") = ToDecimalV2(oldLegacy("_CashAmt"))
                    legacy("bankAmount") = ToDecimalV2(oldLegacy("_BnkAmt"))
                    legacy("netCreditSaleAmount") = ToDecimalV2(oldLegacy("_NetCrdSaleAmt"))
                End If
                legacy("bankName") = Convert.ToString(oldLegacy("bankName"))
                legacy("loginCashAccount") = Convert.ToString(oldLegacy("LoginCashAccount"))
                legacy("loginStore") = Convert.ToString(oldLegacy("LoginStore"))
                legacy("registeredAccountNo") = Convert.ToString(oldLegacy("RegAcNo"))
                legacy("customerId") = ToIntegerV2(oldLegacy("CustID"))
                legacy("deliveryAID") = canonicalDeliveryAID
                legacy("deliveryManAID") = canonicalDeliveryManAID
                legacy("deliveryCashType") = canonicalDeliveryCashType
                legacy("isCreditSale") = canonicalIsCredit
                legacy("isConsignment") = If(Convert.ToBoolean(oldLegacy("is_Consigment")), 1, 0)
                legacy("isExpiry") = If(Convert.ToBoolean(oldLegacy("is_ExpiredUsed")), 1, 0)
                legacy("isIMEI") = If(Convert.ToBoolean(oldLegacy("is_ImeiUsed")), 1, 0)
                legacy("isOfflineSale") = 0
                legacy("loginDate") = Convert.ToString(oldLegacy("LoginDate"))

                item("bankName") = Convert.ToString(oldLegacy("bankName"))
                item("cashier") = Convert.ToString(oldLegacy("LoginUser"))
                item("counter") = ""
                item("customerId") = ToIntegerV2(oldLegacy("CustID"))
                item("deliveryAID") = canonicalDeliveryAID
                item("deliveryManAID") = canonicalDeliveryManAID
                item("deliveryCashType") = canonicalDeliveryCashType
                item("deliveryRemark") = canonicalDeliveryRemark
                item("isPick") = canonicalIsPick
                item("device") = Convert.ToString(oldLegacy("Machinetype"))
                item("isConsignment") = ToIntegerV2(oldItem("isConsign"))
                item("isCreditSale") = canonicalIsCredit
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
                item("isIMEIUsed") = If(imeiMode AndAlso trackingValue <> "", 1, 0)
                item("voucherPaid") = 0D
                saleItems.Add(item)
            Next
        End If

        legacy("deliveryAID") = canonicalDeliveryAID
        legacy("deliveryManAID") = canonicalDeliveryManAID
        legacy("deliveryCashType") = canonicalDeliveryCashType
        legacy("isCreditSale") = canonicalIsCredit
        If canonicalSaleType = "COD" Then
            legacy("cashAmount") = 0D
            legacy("bankAmount") = 0D
            legacy("netCreditSaleAmount") = 0D
        End If

        legacy("saleItems") = saleItems
        legacy("expiryItems") = expiryItems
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
    Private Function NormalizeTrackingType(ByVal value As String) As String
        Return If(value, "NONE").Trim().ToUpperInvariant()
    End Function

    Private Function ToBooleanV2(ByVal token As JToken) As Boolean
        If token Is Nothing OrElse token.Type = JTokenType.Null Then Return False
        Dim b As Boolean
        If Boolean.TryParse(Convert.ToString(token), b) Then Return b
        Dim i As Integer
        If Integer.TryParse(Convert.ToString(token), i) Then Return i <> 0
        Return False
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

        Dim saleType As String = If(sale.SaleType, "").Trim().ToUpperInvariant()
        If saleType <> "CASH" AndAlso saleType <> "CREDIT" AndAlso saleType <> "COD" Then
            Throw New InvalidOperationException("SaleType must be CASH, CREDIT or COD.")
        End If

        Dim paidTotal As Decimal = 0D
        If sale.Payments IsNot Nothing Then paidTotal = sale.Payments.Sum(Function(x) x.Amount)
        Dim remain As Decimal = sale.GrandTotal - paidTotal

        If paidTotal - sale.GrandTotal > 0.01D Then
            Throw New InvalidOperationException("Paid amount exceeds Sale GrandTotal.")
        End If

        If saleType = "COD" Then
            If Not sale.DeliveryAID.HasValue OrElse sale.DeliveryAID.Value <= 0 Then
                Throw New InvalidOperationException("COD Sale အတွက် Delivery Service ရွေးချယ်ရပါမည်။")
            End If
            If sale.GrandTotal <= 0.01D Then
                Throw New InvalidOperationException("COD Sale Total သည် 0 ထက်ကြီးရပါမည်။")
            End If
            If sale.Payments IsNot Nothing AndAlso sale.Payments.Count > 0 Then
                Throw New InvalidOperationException("COD Sale တွင် Cash/Bank payment မပါရပါ။")
            End If
        ElseIf saleType = "CREDIT" Then
            If Not sale.CustomerId.HasValue OrElse sale.CustomerId.Value <= 0 Then
                Throw New InvalidOperationException("Credit Sale အတွက် Customer လိုအပ်ပါသည်။")
            End If
            If remain <= 0.01D Then
                Throw New InvalidOperationException("Credit Sale တွင် ရရန်ငွေ ရှိရပါမည်။")
            End If
        ElseIf Math.Abs(remain) > 0.01D Then
            Throw New InvalidOperationException("Cash Sale သည် အပြည့်အဝပေးချေပြီး ဖြစ်ရပါမည်။")
        End If

        If sale.DeliveryManAID.HasValue AndAlso sale.DeliveryManAID.Value > 0 AndAlso
           (Not sale.DeliveryAID.HasValue OrElse sale.DeliveryAID.Value <= 0) Then
            Throw New InvalidOperationException("Rider ရွေးထားပါက Delivery Service လိုအပ်ပါသည်။")
        End If

        If sale.DeliveryPicked AndAlso
           (Not sale.DeliveryManAID.HasValue OrElse sale.DeliveryManAID.Value <= 0) Then
            Throw New InvalidOperationException("Delivery Picked အဖြစ်သတ်မှတ်ရန် Rider ရွေးထားရပါမည်။")
        End If

        If sale.Lines Is Nothing OrElse sale.Lines.Count = 0 Then
            Throw New InvalidOperationException(
                "Sale line is required.")
        End If

        For Each line As SaleV2LineData In sale.Lines
            ValidateLine(line)
        Next

        If sale.OriginMode.Trim().ToUpperInvariant() = "OFFLINE" AndAlso
           sale.Lines.Any(Function(x) NormalizeTrackingType(x.TrackingType) = "IMEI" OrElse
                                     NormalizeTrackingType(x.TrackingType) = "EXPIRY") Then
            Throw New InvalidOperationException(
                "IMEI/Expiry Sale V2 is ONLINE-only in tracking v1.0.")
        End If

        Dim itemLines = sale.Lines.
            Where(Function(x) Not String.Equals(If(x.LineType, "ITEM").Trim(), "SERVICE", StringComparison.OrdinalIgnoreCase))

        Dim duplicateNone = itemLines.
            Where(Function(x) NormalizeTrackingType(x.TrackingType) = "NONE").
            GroupBy(Function(x) If(x.Barcode, "").Trim().ToUpperInvariant() & "|" &
                               If(x.SaleUnit, "").Trim().ToUpperInvariant()).
            Any(Function(g) g.Count() > 1)
        If duplicateNone Then
            Throw New InvalidOperationException(
                "Duplicate NONE Barcode + SaleUnit ရှိနေပါသည်။ Qty ကို line တစ်ကြောင်းထဲ စုပေးပါ။")
        End If

        Dim duplicateExpiry = itemLines.
            Where(Function(x) NormalizeTrackingType(x.TrackingType) = "EXPIRY").
            GroupBy(Function(x) x.Barcode.Trim().ToUpperInvariant() & "|" &
                               x.SaleUnit.Trim().ToUpperInvariant() & "|" &
                               If(x.ExpiryDate.HasValue, x.ExpiryDate.Value.ToString("yyyy-MM-dd"), "")).
            Any(Function(g) g.Count() > 1)
        If duplicateExpiry Then
            Throw New InvalidOperationException(
                "Same Barcode + Unit + ExpiryDate ကို line နှစ်ကြောင်းမထားရပါ။ Qty ကိုစုပါ။")
        End If

        Dim duplicateImei = itemLines.
            Where(Function(x) NormalizeTrackingType(x.TrackingType) = "IMEI").
            GroupBy(Function(x) If(x.IMEI, "").Trim().ToUpperInvariant()).
            Any(Function(g) g.Count() > 1)
        If duplicateImei Then
            Throw New InvalidOperationException("Same IMEI ကို Voucher တစ်စောင်ထဲ နှစ်ကြိမ်ရောင်းမရပါ။")
        End If
    End Sub
    Private Sub ValidateLine(ByVal line As SaleV2LineData)

        If line Is Nothing Then
            Throw New InvalidOperationException("Sale line is missing.")
        End If

        If line.LineNumber <= 0 Then
            Throw New InvalidOperationException("Invalid Sale LineNumber.")
        End If

        Dim lineType As String =
            If(line.LineType, "ITEM").Trim().ToUpperInvariant()

        Dim trackingType As String =
            If(line.TrackingType, "NONE").Trim().ToUpperInvariant()

        Dim sourceCurrency As String =
            If(line.PriceSourceCurrencyCode, "").Trim().ToUpperInvariant()

        '========================================================
        ' Common rules
        '========================================================
        If lineType <> "ITEM" AndAlso lineType <> "SERVICE" Then
            Throw New InvalidOperationException(
                "Invalid LineType: " & lineType)
        End If

        If line.Quantity <= 0D Then
            Throw New InvalidOperationException(
                "Sale Qty must be greater than zero.")
        End If

        If line.UnitFactorToBase <= 0D Then
            Throw New InvalidOperationException(
                "UnitFactorToBase must be greater than zero.")
        End If

        If trackingType <> "NONE" AndAlso
           trackingType <> "EXPIRY" AndAlso
           trackingType <> "IMEI" Then

            Throw New InvalidOperationException(
                "Invalid TrackingType: " & trackingType)
        End If

        '========================================================
        ' SERVICE
        '========================================================
        If lineType = "SERVICE" Then

            'Service has no stock barcode.
            If Not line.ServiceAID.HasValue OrElse
               line.ServiceAID.Value <= 0 Then

                Throw New InvalidOperationException(
                    "ServiceAID is required for SERVICE line.")
            End If

            If String.IsNullOrWhiteSpace(line.ServiceNameSnapshot) Then
                Throw New InvalidOperationException(
                    "ServiceNameSnapshot is required for SERVICE line.")
            End If

            'SubServiceAID can be Nothing.
            'SQL 051 can resolve it using
            'ServiceAID + ServiceNameSnapshot.

            If Not line.IsNoStock Then
                Throw New InvalidOperationException(
                    "SERVICE line must be IsNoStock=True.")
            End If

            If Math.Abs(line.BaseQuantity) > 0.000001D Then
                Throw New InvalidOperationException(
                    "SERVICE BaseQuantity must be 0.")
            End If

            If trackingType <> "NONE" Then
                Throw New InvalidOperationException(
                    "SERVICE TrackingType must be NONE.")
            End If

            If line.ExpiryDate.HasValue OrElse
               Not String.IsNullOrWhiteSpace(line.IMEI) Then

                Throw New InvalidOperationException(
                    "SERVICE line cannot use IMEI/Expiry tracking.")
            End If

            'Service Sale is MMK only.
            If sourceCurrency <> "MMK" Then
                Throw New InvalidOperationException(
                    "SERVICE price source must be MMK.")
            End If

            If Math.Abs(line.PriceExchangeRate - 1D) > 0.000001D Then
                Throw New InvalidOperationException(
                    "SERVICE MMK price rate must be 1.")
            End If

            Dim expectedServiceMMK As Decimal =
                Math.Round(
                    line.PriceSourceUnitPrice,
                    0,
                    MidpointRounding.AwayFromZero)

            If Math.Abs(expectedServiceMMK - line.UnitPriceMMK) > 0.01D Then
                Throw New InvalidOperationException(
                    "SERVICE MMK price calculation mismatch.")
            End If

            'Service does not require BaseUnit/BaseQty stock conversion.
            'Current POS may send a compatibility UnitBreakdown with BaseQty=0.
            If line.UnitBreakdown IsNot Nothing Then

                For Each b As SaleV2UnitBreakdownData In line.UnitBreakdown

                    If b.Quantity < 0D Then
                        Throw New InvalidOperationException(
                            "SERVICE UnitBreakdown Quantity cannot be negative.")
                    End If

                    If b.FactorToBase <= 0D Then
                        Throw New InvalidOperationException(
                            "SERVICE UnitBreakdown FactorToBase must be greater than zero.")
                    End If

                    If Math.Abs(b.BaseQuantity) > 0.000001D Then
                        Throw New InvalidOperationException(
                            "SERVICE UnitBreakdown BaseQuantity must be 0.")
                    End If

                Next

            End If

            Exit Sub
        End If

        '========================================================
        ' ITEM
        '========================================================
        If String.IsNullOrWhiteSpace(line.Barcode) Then
            Throw New InvalidOperationException(
                "Barcode is required.")
        End If

        If String.IsNullOrWhiteSpace(line.SaleUnit) Then
            Throw New InvalidOperationException(
                line.Barcode & " SaleUnit မရှိပါ။")
        End If

        If String.IsNullOrWhiteSpace(line.BaseUnit) Then
            Throw New InvalidOperationException(
                line.Barcode & " BaseUnit မရှိပါ။")
        End If

        If line.BaseQuantity <= 0D Then
            Throw New InvalidOperationException(
                line.Barcode & " BaseQuantity must be greater than zero.")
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

        '========================================================
        ' ITEM Price
        '========================================================
        If sourceCurrency <> "MMK" AndAlso
           sourceCurrency <> "USD" Then

            Throw New InvalidOperationException(
                line.Barcode &
                " Price Source Currency သည် MMK/USD ဖြစ်ရမည်။")
        End If

        Dim expectedMMK As Decimal

        If sourceCurrency = "USD" Then

            If line.PriceExchangeRate <= 0D Then
                Throw New InvalidOperationException(
                    line.Barcode & " USD exchange rate မရှိပါ။")
            End If

            expectedMMK =
                Math.Round(
                    line.PriceSourceUnitPrice *
                    line.PriceExchangeRate,
                    0,
                    MidpointRounding.AwayFromZero)

        Else

            If Math.Abs(line.PriceExchangeRate - 1D) > 0.000001D Then
                Throw New InvalidOperationException(
                    line.Barcode &
                    " MMK price rate သည် 1 ဖြစ်ရမည်။")
            End If

            expectedMMK =
                Math.Round(
                    line.PriceSourceUnitPrice,
                    0,
                    MidpointRounding.AwayFromZero)

        End If

        If Math.Abs(expectedMMK - line.UnitPriceMMK) > 0.01D Then
            Throw New InvalidOperationException(
                line.Barcode &
                " USD/MMK price calculation မကိုက်ပါ။")
        End If

        '========================================================
        ' ITEM Unit Breakdown
        '========================================================
        If line.UnitBreakdown Is Nothing OrElse
           line.UnitBreakdown.Count = 0 Then
            Throw New InvalidOperationException(line.Barcode & " Unit Breakdown မရှိပါ။")
        End If

        Dim breakdownBase As Decimal = line.UnitBreakdown.Sum(Function(x) x.BaseQuantity)

        If Math.Abs(breakdownBase -
            line.BaseQuantity) > 0.0001D Then
            Throw New InvalidOperationException(line.Barcode & " Unit Breakdown BaseQty မကိုက်ပါ။")
        End If

        '========================================================
        ' ITEM Tracking
        '========================================================
        If line.IsNoStock AndAlso
           trackingType <> "NONE" Then
            Throw New InvalidOperationException(line.Barcode & " No-stock item cannot use IMEI/Expiry tracking.")
        End If

        Select Case trackingType

            Case "NONE"
                If line.ExpiryDate.HasValue OrElse
                   Not String.IsNullOrWhiteSpace(line.IMEI) Then
                    Throw New InvalidOperationException(line.Barcode & " TrackingType NONE တွင် Expiry/IMEI မရှိရပါ။")
                End If

            Case "EXPIRY"

                If Not line.ExpiryDate.HasValue Then
                    Throw New InvalidOperationException(line.Barcode & " Expiry Date လိုအပ်ပါသည်။")
                End If

                If Not String.IsNullOrWhiteSpace(line.IMEI) Then
                    Throw New InvalidOperationException(line.Barcode & " Expiry line တွင် IMEI မရှိရပါ။")
                End If
            Case "IMEI"

                If String.IsNullOrWhiteSpace(line.IMEI) Then
                    Throw New InvalidOperationException(line.Barcode & " IMEI လိုအပ်ပါသည်။")
                End If

                If line.ExpiryDate.HasValue Then
                    Throw New InvalidOperationException(line.Barcode & " IMEI line တွင် Expiry Date မရှိရပါ။")
                End If

                If Math.Abs(line.Quantity - 1D) > 0.000001D OrElse
                   Math.Abs(line.UnitFactorToBase - 1D) > 0.000001D OrElse
                   Math.Abs(line.BaseQuantity - 1D) > 0.000001D Then

                    Throw New InvalidOperationException(
                        line.Barcode & " IMEI item သည် Qty=1, FactorToBase=1, BaseQty=1 ဖြစ်ရပါမည်။")
                End If

        End Select

    End Sub
End Module