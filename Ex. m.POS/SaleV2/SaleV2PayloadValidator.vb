Imports System.Collections.Generic
Imports Newtonsoft.Json.Linq

Public NotInheritable Class SaleV2PayloadValidator

    Private Sub New()
    End Sub

    Public Shared Function Validate(
        payload As JObject,
        ByRef errMsg As String
    ) As Boolean

        errMsg = ""

        If payload Is Nothing Then
            errMsg = "Payload is empty."
            Return False
        End If

        ' ------------------------------------------------------------
        ' Payload Version
        ' ------------------------------------------------------------
        Dim payloadVersion As Integer =
            GetInt(payload("payloadVersion"))

        If payloadVersion <> 2 Then
            errMsg =
                "Unsupported Sale V2 payload version: " &
                payloadVersion.ToString()
            Return False
        End If

        ' ------------------------------------------------------------
        ' Header
        ' ------------------------------------------------------------
        Dim tenantKey As String =
            GetText(payload("tenantKey"))

        Dim saleNo As String =
            GetText(payload("saleNo"))

        Dim clientRequestId As String =
            GetText(payload("clientRequestId"))

        Dim originMode As String =
            GetText(payload("originMode")).ToUpperInvariant()

        If tenantKey = "" Then
            errMsg = "tenantKey is required."
            Return False
        End If

        If saleNo = "" Then
            errMsg = "saleNo is required."
            Return False
        End If

        Dim requestId As Guid

        If Not Guid.TryParse(clientRequestId, requestId) Then
            errMsg = "clientRequestId is invalid."
            Return False
        End If

        If originMode <> "ONLINE" AndAlso
           originMode <> "OFFLINE" Then

            errMsg = "originMode must be ONLINE or OFFLINE."
            Return False
        End If

        Dim saleType As String = GetText(payload("saleType")).ToUpperInvariant()
        Dim deliveryAID As Integer = GetInt(payload("deliveryAID"))
        Dim deliveryManAID As Integer = GetInt(payload("deliveryManAID"))
        Dim deliveryPicked As Boolean = GetBool(payload("deliveryPicked"))
        Dim customerId As Integer = GetInt(payload("customerId"))
        Dim grandTotal As Decimal = GetDecimal(payload("grandTotal"))

        ' ------------------------------------------------------------
        ' Legacy
        ' ------------------------------------------------------------
        Dim legacy As JObject =
            TryCast(payload("legacy"), JObject)

        If legacy Is Nothing Then
            errMsg = "legacy payload is required."
            Return False
        End If

        If deliveryAID <= 0 Then deliveryAID = GetInt(legacy("deliveryAID"))
        If deliveryManAID <= 0 Then deliveryManAID = GetInt(legacy("deliveryManAID"))

        Dim payments As JArray = TryCast(payload("payments"), JArray)
        If payments Is Nothing Then payments = New JArray()

        Dim paidTotal As Decimal = 0D
        For i As Integer = 0 To payments.Count - 1
            Dim payment As JObject = TryCast(payments(i), JObject)
            If payment Is Nothing Then
                errMsg = "Invalid payments[" & i.ToString() & "]."
                Return False
            End If
            If GetInt(payment("paymentAccountId")) <= 0 Then
                errMsg = "payments[" & i.ToString() & "].paymentAccountId is invalid."
                Return False
            End If
            Dim paymentType As String = GetText(payment("paymentType")).ToUpperInvariant()
            If paymentType <> "CASH" AndAlso paymentType <> "BANK" Then
                errMsg = "payments[" & i.ToString() & "].paymentType must be CASH or BANK."
                Return False
            End If
            Dim amount As Decimal = GetDecimal(payment("amount"))
            If amount <= 0D Then
                errMsg = "payments[" & i.ToString() & "].amount must be greater than zero."
                Return False
            End If
            paidTotal += amount
        Next

        'Backward compatibility for queued V2 payloads created before explicit SaleType.
        If saleType = "" Then
            Dim legacyDeliveryType As String = GetText(legacy("deliveryCashType")).ToUpperInvariant()
            If legacyDeliveryType = "COD" AndAlso deliveryAID > 0 Then
                saleType = "COD"
            ElseIf GetInt(legacy("isCreditSale")) = 1 OrElse (grandTotal - paidTotal) > 0.01D Then
                saleType = "CREDIT"
            Else
                saleType = "CASH"
            End If
        End If

        If saleType <> "CASH" AndAlso saleType <> "CREDIT" AndAlso saleType <> "COD" Then
            errMsg = "saleType must be CASH, CREDIT or COD."
            Return False
        End If

        If paidTotal - grandTotal > 0.01D Then
            errMsg = "Paid amount exceeds Sale GrandTotal."
            Return False
        End If

        If deliveryManAID > 0 AndAlso deliveryAID <= 0 Then
            errMsg = "deliveryAID is required when deliveryManAID is supplied."
            Return False
        End If

        If deliveryPicked AndAlso deliveryManAID <= 0 Then
            errMsg = "deliveryManAID is required when deliveryPicked is true."
            Return False
        End If

        Dim remain As Decimal = grandTotal - paidTotal
        If saleType = "COD" Then
            If deliveryAID <= 0 Then
                errMsg = "COD Sale requires deliveryAID."
                Return False
            End If
            If grandTotal <= 0.01D Then
                errMsg = "COD Sale GrandTotal must be greater than zero."
                Return False
            End If
            If payments.Count > 0 Then
                errMsg = "COD Sale cannot contain CASH/BANK payments."
                Return False
            End If
        ElseIf saleType = "CREDIT" Then
            If customerId <= 0 Then
                errMsg = "Credit Sale requires customerId."
                Return False
            End If
            If remain <= 0.01D Then
                errMsg = "Credit Sale requires a positive customer receivable."
                Return False
            End If
        ElseIf Math.Abs(remain) > 0.01D Then
            errMsg = "Cash Sale must be fully paid."
            Return False
        End If

        Dim saleItems As JArray =
            TryCast(legacy("saleItems"), JArray)

        If saleItems Is Nothing OrElse
           saleItems.Count = 0 Then

            errMsg = "legacy.saleItems is required."
            Return False
        End If

        ' ------------------------------------------------------------
        ' V2 Lines
        ' ------------------------------------------------------------
        Dim lines As JArray =
            TryCast(payload("lines"), JArray)

        If lines Is Nothing OrElse
           lines.Count = 0 Then

            errMsg = "lines is required."
            Return False
        End If

        ' Phase 1: one legacy row must map to one V2 line.
        If saleItems.Count <> lines.Count Then
            errMsg =
                "legacy.saleItems count does not match lines count."
            Return False
        End If

        ' ------------------------------------------------------------
        ' Validate Legacy Sale Items
        ' ------------------------------------------------------------
        For i As Integer = 0 To saleItems.Count - 1

            Dim item As JObject =
                TryCast(saleItems(i), JObject)

            If item Is Nothing Then
                errMsg =
                    "Invalid legacy.saleItems[" &
                    i.ToString() & "]."
                Return False
            End If

            Dim itemTenantKey As String =
                GetText(item("tenantKey"))

            Dim itemVNo As String =
                GetText(item("vNo"))

            Dim barcode As String =
                GetText(item("barcode"))

            Dim displayUnit As String =
                GetText(item("displayUnitPriceName"))

            Dim category As String = GetText(item("category"))
            Dim servicesFlag As String = GetText(item("services"))
            Dim isServiceItem As Boolean =
                category.Equals("Services", StringComparison.OrdinalIgnoreCase) OrElse
                servicesFlag = "1"

            If itemTenantKey = "" Then
                errMsg =
                    "legacy.saleItems[" & i.ToString() &
                    "].tenantKey is required."
                Return False
            End If

            If Not String.Equals(
                itemTenantKey,
                tenantKey,
                StringComparison.OrdinalIgnoreCase) Then

                errMsg =
                    "legacy.saleItems[" & i.ToString() &
                    "].tenantKey mismatch."
                Return False
            End If

            If itemVNo = "" Then
                errMsg =
                    "legacy.saleItems[" & i.ToString() &
                    "].vNo is required."
                Return False
            End If

            If Not String.Equals(
                itemVNo,
                saleNo,
                StringComparison.OrdinalIgnoreCase) Then

                errMsg =
                    "legacy.saleItems[" & i.ToString() &
                    "].vNo mismatch."
                Return False
            End If

            If isServiceItem Then
                If GetInt(item("serviceAID")) <= 0 Then
                    errMsg =
                        "legacy.saleItems[" & i.ToString() &
                        "].serviceAID is required for Service line."
                    Return False
                End If
            Else
                If barcode = "" Then
                    errMsg =
                        "legacy.saleItems[" & i.ToString() &
                        "].barcode is required."
                    Return False
                End If

                If displayUnit = "" Then
                    errMsg =
                        "legacy.saleItems[" & i.ToString() &
                        "].displayUnitPriceName is required."
                    Return False
                End If
            End If
        Next

        ' ------------------------------------------------------------
        ' Validate V2 Lines + deterministic tracking-aware legacy bridge
        ' ------------------------------------------------------------
        If originMode = "OFFLINE" Then
            For Each token As JToken In lines
                Dim offlineLine As JObject = TryCast(token, JObject)
                If offlineLine Is Nothing Then Continue For
                Dim tt As String = NormalizeTrackingType(GetText(offlineLine("trackingType")))
                If tt = "IMEI" OrElse tt = "EXPIRY" Then
                    errMsg = "IMEI/Expiry Sale V2 is ONLINE-only in tracking v1.0."
                    Return False
                End If
            Next
        End If

        Dim lineKeys As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        Dim imeiKeys As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)

        For i As Integer = 0 To lines.Count - 1
            Dim line As JObject = TryCast(lines(i), JObject)
            If line Is Nothing Then
                errMsg = "Invalid lines[" & i.ToString() & "]."
                Return False
            End If

            Dim lineType As String = GetText(line("lineType")).ToUpperInvariant()
            If lineType = "" Then lineType = "ITEM"

            Dim barcode As String = GetText(line("barcode"))
            Dim saleUnit As String = GetText(line("saleUnit"))
            Dim tracking As String = NormalizeTrackingType(GetText(line("trackingType")))
            Dim expiry As String = GetDateOnly(line("expiryDate"))
            Dim imei As String = GetText(line("imei"))

            If lineType <> "ITEM" AndAlso lineType <> "SERVICE" Then
                errMsg = "lines[" & i.ToString() & "].lineType must be ITEM or SERVICE."
                Return False
            End If

            If lineType = "SERVICE" Then
                If GetInt(line("serviceAID")) <= 0 Then
                    errMsg = "lines[" & i.ToString() & "].serviceAID is required."
                    Return False
                End If
                If GetText(line("serviceNameSnapshot")) = "" Then
                    errMsg = "lines[" & i.ToString() & "].serviceNameSnapshot is required."
                    Return False
                End If
                If barcode <> "" Then
                    errMsg = "lines[" & i.ToString() & "].SERVICE barcode must be blank."
                    Return False
                End If
                If Math.Abs(GetDecimal(line("baseQuantity"))) > 0.000001D Then
                    errMsg = "lines[" & i.ToString() & "].SERVICE baseQuantity must be 0."
                    Return False
                End If
                If Not GetBool(line("isNoStock")) Then
                    errMsg = "lines[" & i.ToString() & "].SERVICE must be isNoStock=true."
                    Return False
                End If
                If tracking <> "NONE" OrElse expiry <> "" OrElse imei <> "" Then
                    errMsg = "lines[" & i.ToString() & "].SERVICE cannot use IMEI/Expiry tracking."
                    Return False
                End If
            Else
                If barcode = "" OrElse saleUnit = "" Then
                    errMsg = "lines[" & i.ToString() & "] Barcode/SaleUnit is required."
                    Return False
                End If
            End If
            If tracking <> "NONE" AndAlso tracking <> "EXPIRY" AndAlso tracking <> "IMEI" Then
                errMsg = "Invalid trackingType in lines[" & i.ToString() & "]."
                Return False
            End If
            If (tracking = "NONE" AndAlso (expiry <> "" OrElse imei <> "")) OrElse
               (tracking = "EXPIRY" AndAlso (expiry = "" OrElse imei <> "")) OrElse
               (tracking = "IMEI" AndAlso (expiry <> "" OrElse imei = "")) Then
                errMsg = "Tracking identity mismatch in lines[" & i.ToString() & "]."
                Return False
            End If

            If lineType = "SERVICE" Then
                Dim serviceName As String = GetText(line("stockName"))
                Dim serviceQty As Decimal = GetDecimal(line("quantity"))
                Dim servicePrice As Decimal = GetDecimal(line("unitPriceMMK"))
                Dim serviceMatchCount As Integer = 0

                For j As Integer = 0 To saleItems.Count - 1
                    Dim legacyItem As JObject = TryCast(saleItems(j), JObject)
                    If legacyItem Is Nothing Then Continue For

                    Dim legacyIsService As Boolean =
                        GetText(legacyItem("category")).Equals("Services", StringComparison.OrdinalIgnoreCase) OrElse
                        GetText(legacyItem("services")) = "1"
                    If Not legacyIsService Then Continue For

                    If String.Equals(serviceName, GetText(legacyItem("stockName")), StringComparison.OrdinalIgnoreCase) AndAlso
                       Math.Abs(serviceQty - GetDecimal(legacyItem("qty"))) <= 0.000001D AndAlso
                       Math.Abs(servicePrice - GetDecimal(legacyItem("price"))) <= 0.01D Then
                        serviceMatchCount += 1
                    End If
                Next

                If serviceMatchCount = 0 Then
                    errMsg = "lines[" & i.ToString() & "] SERVICE must match a legacy.saleItems Service row by StockName + Qty + Price."
                    Return False
                End If
            Else
                Dim key As String
                If tracking = "EXPIRY" Then
                    key = "EXPIRY|" & barcode & "|" & saleUnit & "|" & expiry
                ElseIf tracking = "IMEI" Then
                    key = "IMEI|" & imei
                    If Not imeiKeys.Add(imei) Then
                        errMsg = "Duplicate IMEI in Sale payload: " & imei
                        Return False
                    End If
                Else
                    key = "NONE|" & barcode & "|" & saleUnit
                End If
                If tracking <> "IMEI" AndAlso Not lineKeys.Add(key) Then
                    errMsg = "Duplicate Sale tracking key: " & key
                    Return False
                End If

                Dim matchCount As Integer = 0
                For j As Integer = 0 To saleItems.Count - 1
                    Dim legacyItem As JObject = TryCast(saleItems(j), JObject)
                    If legacyItem Is Nothing Then Continue For
                    If Not String.Equals(barcode, GetText(legacyItem("barcode")), StringComparison.OrdinalIgnoreCase) OrElse
                       Not String.Equals(saleUnit, GetText(legacyItem("displayUnitPriceName")), StringComparison.OrdinalIgnoreCase) Then
                        Continue For
                    End If

                    Dim legacyExpiry As String = GetDateOnly(legacyItem("expiryDate"))
                    Dim legacyImei As String = GetText(legacyItem("imei"))
                    Dim identityMatch As Boolean =
                        (tracking = "NONE" AndAlso legacyExpiry = "" AndAlso legacyImei = "") OrElse
                        (tracking = "EXPIRY" AndAlso String.Equals(expiry, legacyExpiry, StringComparison.OrdinalIgnoreCase) AndAlso legacyImei = "") OrElse
                        (tracking = "IMEI" AndAlso legacyExpiry = "" AndAlso String.Equals(imei, legacyImei, StringComparison.OrdinalIgnoreCase))
                    If identityMatch Then matchCount += 1
                Next

                If matchCount <> 1 Then
                    errMsg = "lines[" & i.ToString() & "] must match exactly one legacy.saleItems row by tracking identity."
                    Return False
                End If
            End If
        Next

        Dim legacyDeliveryTypeCheck As String = GetText(legacy("deliveryCashType")).ToUpperInvariant()
        Dim legacyCreditCheck As Integer = GetInt(legacy("isCreditSale"))
        If saleType = "COD" Then
            If legacyCreditCheck <> 0 Then
                errMsg = "COD legacy mirror must not be Customer Credit."
                Return False
            End If
            If legacyDeliveryTypeCheck <> "COD" Then
                errMsg = "COD legacy mirror deliveryCashType mismatch."
                Return False
            End If
        Else
            If legacyDeliveryTypeCheck = "COD" Then
                errMsg = "CASH/CREDIT legacy mirror must not be marked COD."
                Return False
            End If
            If saleType = "CREDIT" AndAlso legacyCreditCheck <> 1 Then
                errMsg = "CREDIT legacy mirror isCreditSale mismatch."
                Return False
            End If
            If saleType = "CASH" AndAlso legacyCreditCheck <> 0 Then
                errMsg = "CASH legacy mirror isCreditSale mismatch."
                Return False
            End If
        End If

        Return True
    End Function


    Private Shared Function GetText(
        token As JToken
    ) As String

        If token Is Nothing OrElse
           token.Type = JTokenType.Null Then

            Return ""
        End If

        Return Convert.ToString(token).Trim()

    End Function

    Private Shared Function NormalizeTrackingType(value As String) As String
        If String.IsNullOrWhiteSpace(value) Then Return "NONE"
        Return value.Trim().ToUpperInvariant()
    End Function

    Private Shared Function GetDateOnly(token As JToken) As String
        Dim text As String = GetText(token)
        If text = "" Then Return ""
        Dim value As DateTime
        If DateTime.TryParse(text, value) Then Return value.ToString("yyyy-MM-dd")
        Return "#INVALID#"
    End Function

    Private Shared Function GetInt(token As JToken) As Integer
        If token Is Nothing OrElse
           token.Type = JTokenType.Null Then
            Return 0
        End If

        Dim value As Integer

        Integer.TryParse(
            Convert.ToString(token),
            value)

        Return value

    End Function

    Private Shared Function GetDecimal(token As JToken) As Decimal
        If token Is Nothing OrElse token.Type = JTokenType.Null Then Return 0D
        Dim value As Decimal
        Decimal.TryParse(Convert.ToString(token), value)
        Return value
    End Function

    Private Shared Function GetBool(token As JToken) As Boolean
        If token Is Nothing OrElse token.Type = JTokenType.Null Then Return False
        Dim value As Boolean
        If Boolean.TryParse(Convert.ToString(token), value) Then Return value
        Dim i As Integer
        If Integer.TryParse(Convert.ToString(token), i) Then Return i <> 0
        Return False
    End Function

End Class
