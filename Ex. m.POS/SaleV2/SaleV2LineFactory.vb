Public Module SaleV2LineFactory

    Public Function CreateLine(
        ByVal lineNumber As Integer,
        ByVal legacyStockAID As Integer?,
        ByVal barcode As String,
        ByVal stockName As String,
        ByVal saleUnit As String,
        ByVal quantity As Decimal,
        ByVal factorToBase As Decimal,
        ByVal baseUnit As String,
        ByVal sourceCurrency As String,
        ByVal sourceUnitPrice As Decimal,
        ByVal todayUsdRate As Decimal,
        ByVal isNoStock As Boolean,
        ByVal isFoc As Boolean,
        ByVal breakdown As List(Of SaleV2UnitBreakdownData),
        Optional ByVal expiryDate As DateTime? = Nothing,
        Optional ByVal imei As String = Nothing) As SaleV2LineData

        Dim currency As String =
            If(sourceCurrency, "MMK").Trim().ToUpperInvariant()

        If currency = "" Then currency = "MMK"

        Dim rate As Decimal
        Dim mmkPrice As Decimal

        Select Case currency
            Case "MMK"
                rate = 1D
                mmkPrice =
                    Math.Round(
                        sourceUnitPrice,
                        0,
                        MidpointRounding.AwayFromZero)

            Case "USD"
                If todayUsdRate <= 0D Then
                    Throw New InvalidOperationException(
                        barcode & " အတွက် ယနေ့ USD Rate မရှိပါ။")
                End If

                rate = todayUsdRate

                mmkPrice =
                    Math.Round(
                        sourceUnitPrice * rate,
                        0,
                        MidpointRounding.AwayFromZero)

            Case Else
                Throw New InvalidOperationException(
                    "Sale V2 Price Source Currency သည် MMK/USD ပဲ support လုပ်ပါသည်။")
        End Select

        Dim baseQty As Decimal =
            Math.Round(
                quantity * factorToBase,
                6,
                MidpointRounding.AwayFromZero)

        Return New SaleV2LineData With {
            .LineNumber = lineNumber,
            .LegacyStockAID = legacyStockAID,
            .Barcode = barcode.Trim(),
            .StockName = stockName,
            .SaleUnit = saleUnit.Trim(),
            .Quantity = quantity,
            .UnitFactorToBase = factorToBase,
            .BaseUnit = baseUnit.Trim(),
            .BaseQuantity = baseQty,
            .PriceSourceCurrencyCode = currency,
            .PriceSourceUnitPrice = sourceUnitPrice,
            .PriceExchangeRate = rate,
            .UnitPriceMMK = mmkPrice,
            .IsNoStock = isNoStock,
            .IsFOC = isFoc,
            .ExpiryDate = expiryDate,
            .IMEI = imei,
            .UnitBreakdown = breakdown
        }
    End Function

End Module