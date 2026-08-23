Imports Newtonsoft.Json.Linq

Public Class SaleV2LineData
    Public Property LineNumber As Integer
    Public Property LegacyStockAID As Integer?
    Public Property Barcode As String
    Public Property StockName As String

    Public Property SaleUnit As String
    Public Property Quantity As Decimal

    Public Property UnitFactorToBase As Decimal
    Public Property BaseUnit As String
    Public Property BaseQuantity As Decimal

    Public Property PriceSourceCurrencyCode As String
    Public Property PriceSourceUnitPrice As Decimal
    Public Property PriceExchangeRate As Decimal
    Public Property UnitPriceMMK As Decimal

    Public Property IsNoStock As Boolean
    Public Property IsFOC As Boolean

    Public Property ExpiryDate As DateTime?
    Public Property IMEI As String

    Public Property UnitBreakdown As New List(Of SaleV2UnitBreakdownData)
End Class

Public Class SaleV2UnitBreakdownData
    Public Property SortOrder As Integer
    Public Property UnitName As String
    Public Property FactorToBase As Decimal
    Public Property Quantity As Decimal
    Public Property BaseQuantity As Decimal
    Public Property IsBaseUnit As Boolean
End Class
Public Class SaleV2PaymentData
    Public Property PaymentAccountId As Integer
    Public Property PaymentAccountName As String
    Public Property PaymentType As String
    Public Property Amount As Decimal
End Class
Public Class SaleV2PostData
    Public Property ClientRequestId As Guid
    Public Property TenantKey As String
    Public Property SaleNo As String
    Public Property SaleDate As DateTime
    Public Property StoreName As String
    Public Property CreatedBy As String
    Public Property Device As String
    Public Property OriginMode As String

    Public Property PaymentAccountId As Integer?
    Public Property PaymentAccountName As String
    Public Property Payments As New List(Of SaleV2PaymentData)
    Public Property Lines As New List(Of SaleV2LineData)

    'Existing sp_SaveSale_FULL_3 payload.
    Public Property Legacy As JObject
    Public Property CustomerId As Integer?
End Class