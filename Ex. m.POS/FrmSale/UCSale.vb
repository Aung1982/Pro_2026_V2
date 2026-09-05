Imports System.Linq
Imports System.Collections.Generic
Imports System.Data.SQLite
Imports System.IO.Ports
Imports System.Threading
Imports Newtonsoft.Json.Linq
Imports Seagull.BarTender.Print
Imports Spire
Imports Spire.Pdf.Exporting.XPS.Schema

Public Class UCSale
    Public Shared dt_Src As DataTable = New DataTable()
    Public Shared dt_TSUPrice As DataTable = New DataTable()
    Dim tmpDt_ExpDt As New DataTable
    Public Shared U As UCSale
    Public Shared SDgv As DataGridView
    Dim StockCur_Std As Integer
    Public Shared tx_Total As Label
    Private _toolTip As New ToolTip()
    Dim DgvEdit As Boolean

    Public Shared DoDisEnter As Boolean
    Public Shared tx_Price As TextBox
    Public Shared tx_ExpDate As TextBox
    Public Shared tx_Barcode As TextBox
    Public Shared tx_ExpQty As TextBox
    Public Shared chk_EditItem As CheckBox

    Public Shared CustName As String
    Public Shared CustID As Integer
    Public Shared lbl_Total, lbl_Qty As Label
    Dim sl_SubCatg, sl_BrdnName As String
    Dim gImei As Integer = 0
    Dim gExp As Integer = 0
    Dim StkQty As Double = 0
    Dim isCong As Integer = 0
    Dim isNoStock As Integer = 0
    Dim isNoTax As Integer = 0

    Public Shared Sale_SubTotal_ As Double = 0
    Public Shared Sale_NetTotal_ As Double = 0
    Public Shared Sale_tQty As Double = 0
    Public Shared Sale_Dis_ As Double = 0
    Public Shared Sale_Tax_ As Double = 0
    Public Shared Sale_Foc_ As Double = 0

    Dim CurrentSelectedRow As DataGridViewRow
    Public Shared UsedPoint As Double = 0
    Public Shared chk_SaleFoc As CheckBox

    Public Shared SaledUnitQty As Double
    Public Shared SaledUnitPosition As Integer
    Public Shared SaledUnitName As String
    Private _saleV2Payments As List(Of SaleV2PaymentData)
    Public Sub New()
        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
            Exit Sub
        End If
        InitializeComponent()
        U = Me
    End Sub
    Private _saleV2ClientRequestId As Guid = Guid.Empty

    'Sale V2 Discount Classification runtime state.
    'Promotion rate is filled automatically by the promotion engine.
    'If the cashier edits txtItDiscount, the final line discount becomes MANUAL.
    Private _currentPromotionDiscountRate As Decimal = 0D
    Private _discountEditedByUser As Boolean = False
    Private _settingDiscountTextProgrammatically As Boolean = False
    Private Function GetSaleV2ClientRequestId() As Guid
        If _saleV2ClientRequestId = Guid.Empty Then
            _saleV2ClientRequestId = Guid.NewGuid()
        End If
        Return _saleV2ClientRequestId
    End Function
    Private Sub ResetSaleV2ClientRequestId()
        _saleV2ClientRequestId = Guid.Empty
    End Sub
    Private Function ReadSaleV2AccountValue(ByVal row As DataRow, ByVal columnName As String) As Object
        For Each column As DataColumn In row.Table.Columns
            If String.Equals(column.ColumnName, columnName, StringComparison.OrdinalIgnoreCase) Then
                Return row(column)
            End If
        Next
        Return DBNull.Value
    End Function

    Private Function ResolveLoginCashPaymentAccountIdV2() As Integer
        If Not RegKey.Equals("mPosReg7766", StringComparison.OrdinalIgnoreCase) Then
            Throw New InvalidOperationException(
                "Sale V2 PaymentAccountId mapping is enabled only for test tenant.")
        End If

        If Not LoginStore.Equals("Main Store", StringComparison.OrdinalIgnoreCase) Then
            Throw New InvalidOperationException(
                "Unexpected LoginStore for Sale V2 test.")
        End If

        If Not LoginCashAccount.Equals("Counter", StringComparison.OrdinalIgnoreCase) Then
            Throw New InvalidOperationException(
                "Unexpected LoginCashAccount for Sale V2 test.")
        End If

        Return 31
        'Dim loginAccountName As String = If(LoginCashAccount, "").Trim()
        'If loginAccountName = "" Then
        '    Throw New InvalidOperationException("ဆိုင် Login တွင် Cash Account ရွေးချယ်ထားရန်လိုအပ်ပါသည်။")
        'End If

        'Dim url As String = HttpPrefix & "/api/v2/purchase-finance/accounts/" & DbName &
        '    "?rKey=" & System.Net.WebUtility.UrlEncode(RegKey) &
        '    "&storeName=" & System.Net.WebUtility.UrlEncode(LoginStore)

        'Dim source As DataTable = Api_DtTable_no_Anyc(url)
        'If source Is Nothing Then
        '    Throw New InvalidOperationException("V2 Payment Account များကို API မှ မရရှိပါ။")
        'End If

        'Dim paymentAccountId As Integer = 0
        'Dim matchCount As Integer = 0

        'For Each row As DataRow In source.Rows
        '    Dim accountType As String = Convert.ToString(ReadSaleV2AccountValue(row, "accountType")).Trim().ToUpperInvariant()
        '    Dim accountName As String = Convert.ToString(ReadSaleV2AccountValue(row, "accountName")).Trim()

        '    If accountType = "CASH" AndAlso
        '       String.Equals(accountName, loginAccountName, StringComparison.OrdinalIgnoreCase) Then
        '        paymentAccountId = Convert.ToInt32(ReadSaleV2AccountValue(row, "paymentAccountId"))
        '        matchCount += 1
        '    End If
        'Next

        'If matchCount = 0 OrElse paymentAccountId <= 0 Then
        '    Throw New InvalidOperationException(
        '        "Login Cash Account '" & loginAccountName & "' ကို Store '" & LoginStore &
        '        "' အတွက် V2 Payment Account တွင်မတွေ့ပါ။")
        'End If
        'If matchCount > 1 Then
        '    Throw New InvalidOperationException(
        '        "Login Cash Account '" & loginAccountName & "' အတွက် V2 CASH Account တစ်ခုထက်ပိုနေပါသည်။")
        'End If

        'Return paymentAccountId
    End Function
    Private Function ResolveBankPaymentAccountIdV2(ByVal bankName As String) As Integer
        Dim selectedBankName As String = If(bankName, "").Trim()

        If selectedBankName = "" OrElse
       selectedBankName.Equals("CASH", StringComparison.OrdinalIgnoreCase) Then
            Throw New InvalidOperationException("Bank Account ရွေးချယ်ထားရန်လိုအပ်ပါသည်။")
        End If

        Dim url As String =
        HttpPrefix & "/api/v2/purchase-finance/accounts/" & DbName &
        "?rKey=" & System.Net.WebUtility.UrlEncode(RegKey) &
        "&storeName=" & System.Net.WebUtility.UrlEncode(LoginStore)

        Dim source As DataTable = Api_DtTable_no_Anyc(url)

        If source Is Nothing Then
            Throw New InvalidOperationException("V2 Payment Account များကို API မှ မရရှိပါ။")
        End If

        Dim paymentAccountId As Integer = 0
        Dim matchCount As Integer = 0

        For Each row As DataRow In source.Rows
            Dim accountType As String =
            Convert.ToString(
                ReadSaleV2AccountValue(row, "accountType")
            ).Trim().ToUpperInvariant()

            Dim accountName As String =
            Convert.ToString(
                ReadSaleV2AccountValue(row, "accountName")
            ).Trim()

            If accountType = "BANK" AndAlso
           String.Equals(
               accountName,
               selectedBankName,
               StringComparison.OrdinalIgnoreCase) Then

                paymentAccountId =
                Convert.ToInt32(
                    ReadSaleV2AccountValue(row, "paymentAccountId"))

                matchCount += 1
            End If
        Next

        If matchCount = 0 OrElse paymentAccountId <= 0 Then
            Throw New InvalidOperationException(
            "Bank Account '" & selectedBankName &
            "' ကို V2 Payment Account တွင်မတွေ့ပါ။")
        End If

        If matchCount > 1 Then
            Throw New InvalidOperationException(
            "Bank Account '" & selectedBankName &
            "' အတွက် V2 Payment Account တစ်ခုထက်ပိုနေပါသည်။")
        End If

        Return paymentAccountId
    End Function
    Private Function BuildEffectiveSaleV2Payments(ByVal cashAmount As Decimal,
                                                      ByVal bankAmount As Decimal,
                                                      ByVal bankName As String) As List(Of SaleV2PaymentData)
        Dim result As New List(Of SaleV2PaymentData)()

        If _saleV2Payments IsNot Nothing AndAlso _saleV2Payments.Count > 0 Then
            For Each p As SaleV2PaymentData In _saleV2Payments
                result.Add(New SaleV2PaymentData With {
                    .PaymentAccountId = p.PaymentAccountId,
                    .PaymentAccountName = p.PaymentAccountName,
                    .PaymentType = If(p.PaymentType, "").Trim().ToUpperInvariant(),
                    .Amount = p.Amount
                })
            Next
            Return result
        End If

        If cashAmount > 0D Then
            result.Add(New SaleV2PaymentData With {
                .PaymentAccountId = ResolveLoginCashPaymentAccountIdV2(),
                .PaymentAccountName = LoginCashAccount,
                .PaymentType = "CASH",
                .Amount = cashAmount
            })
        End If

        If bankAmount > 0D Then
            result.Add(New SaleV2PaymentData With {
                .PaymentAccountId = ResolveBankPaymentAccountIdV2(bankName),
                .PaymentAccountName = bankName,
                .PaymentType = "BANK",
                .Amount = bankAmount
            })
        End If

        Return result
    End Function

    Private Function IsSaleV2Phase1Eligible(ByVal bankAmount As Double, ByVal creditAmount As Double,
                                            ByVal dliAid As Integer, ByVal deliveryManAid As Integer,
                                            ByVal isCreditSale As Integer) As Boolean
        If Not RegKey.Equals("mPosReg7766", StringComparison.OrdinalIgnoreCase) Then Return False
        'If bankAmount <> 0 OrElse creditAmount <> 0 OrElse isCreditSale <> 0 Then Return False
        'If creditAmount <> 0 OrElse isCreditSale <> 0 Then Return False

        For Each row As DataRow In dt_Src.Rows
            Dim isService As Boolean = row("Services").ToString() = "1" OrElse
                row("Catg").ToString().Equals("Services", StringComparison.OrdinalIgnoreCase)
            Dim noStock As Boolean = Convert.ToInt32(row("isNoStock")) = 1

            'Service Sale V2 is supported from SQL/API 051.
            'Other legacy no-stock item types remain outside this controlled scope.
            If noStock AndAlso Not isService Then Return False
        Next

        Return True
    End Function

    Private Sub RefreshSaleV2Snapshot(ByVal row As DataRow)
        If row Is Nothing Then Exit Sub

        Dim isService As Boolean = row("Services").ToString() = "1" OrElse
            row("Catg").ToString().Equals("Services", StringComparison.OrdinalIgnoreCase)
        Dim noStock As Boolean = Convert.ToInt32(row("isNoStock")) = 1

        If isService OrElse noStock Then
            row("V2LegacyStockAID") = 0
            row("V2BaseUnit") = ""
            row("V2FactorToBase") = 1D
            row("V2BaseQty") = 0D
            row("V2PriceCurrency") = "MMK"
            row("V2SourcePrice") = Convert.ToDecimal(row("DpyPrice"))
            row("V2PriceRate") = 1D
            Exit Sub
        End If

        Dim selectedSaleUnit As String = Convert.ToString(row("duPriceName")).Trim()
        If selectedSaleUnit = "" Then
            Throw New InvalidOperationException(Convert.ToString(row("BCode")) & " selected Sale Unit မရှိပါ။")
        End If

        Dim uv2 As SaleUnitV2Resolved = ResolveSaleUnitV2(Convert.ToString(row("BCode")), selectedSaleUnit)
        Dim qty As Decimal = Convert.ToDecimal(row("sQty"))

        row("V2LegacyStockAID") = uv2.LegacyStockAID
        row("V2BaseUnit") = uv2.BaseUnit
        row("V2FactorToBase") = uv2.FactorToBase
        row("V2BaseQty") = Math.Round(qty * uv2.FactorToBase, 6, MidpointRounding.AwayFromZero)

        Dim mmkPrice As Decimal = Convert.ToDecimal(row("DpyPrice"))
        Dim crStd As Integer = Convert.ToInt32(row("CrStd"))

        If crStd = 1 Then
            If Currency_Rate <= 0 Then
                Throw New InvalidOperationException(Convert.ToString(row("BCode")) & " အတွက် ယနေ့ USD Rate မရှိပါ။")
            End If
            row("V2PriceCurrency") = "USD"
            row("V2SourcePrice") = Math.Round(mmkPrice / Convert.ToDecimal(Currency_Rate), 6, MidpointRounding.AwayFromZero)
            row("V2PriceRate") = Convert.ToDecimal(Currency_Rate)
        Else
            row("V2PriceCurrency") = "MMK"
            row("V2SourcePrice") = mmkPrice
            row("V2PriceRate") = 1D
        End If
    End Sub

    Private Function RoundSaleMoneyV2(ByVal value As Decimal) As Decimal
        Return Math.Round(value, 0, MidpointRounding.AwayFromZero)
    End Function

    'Sale V2 monetary source of truth.
    'Must match sp_Sale_PostCore_V2_034:
    'SUM(ROUND(Quantity * UnitPriceMMK, 0)) for non-FOC lines.
    Private Function GetSaleV2CanonicalSubTotal() As Decimal
        Dim total As Decimal = 0D

        For Each row As DataRow In dt_Src.Rows
            If Convert.ToInt32(row("isFOC")) = 1 Then Continue For

            Dim qty As Decimal = CDec(row("sQty"))
            Dim unitPriceMMK As Decimal = RoundSaleMoneyV2(CDec(row("DpyPrice")))

            total += RoundSaleMoneyV2(qty * unitPriceMMK)
        Next

        Return total
    End Function

    Private Function GetSaleV2CanonicalGrandTotal() As Decimal
        Dim subTotal As Decimal = GetSaleV2CanonicalSubTotal()
        Dim discountTotal As Decimal = RoundSaleMoneyV2(CDec(Sale_Dis_))
        Dim taxTotal As Decimal = RoundSaleMoneyV2(CDec(Sale_Tax_))

        Return subTotal - discountTotal + taxTotal
    End Function
    Private Function BuildSaleV2Data(ByVal saleNo As String, ByVal saleDate As DateTime, ByVal legacyPayload As JObject, ByVal payments As List(Of SaleV2PaymentData)) As SaleV2PostData
        Dim sale As New SaleV2PostData()

        If CustID > 0 Then
            sale.CustomerId = CustID
        Else
            sale.CustomerId = Nothing
        End If

        sale.ClientRequestId = GetSaleV2ClientRequestId()
        sale.TenantKey = RegKey
        sale.SaleNo = saleNo
        sale.SaleDate = saleDate
        sale.StoreName = LoginStore
        sale.CreatedBy = RegAcNo
        sale.Device = "Pc"

        If Intr_Condi Then
            sale.OriginMode = "ONLINE"
        Else
            sale.OriginMode = "OFFLINE"
        End If

        '====================================================
        ' Immutable Sale Type + Delivery snapshot
        ' CASH/CREDIT cannot be converted to COD later.
        ' COD receivable belongs to the Delivery Service.
        '====================================================
        Dim legacyDeliveryCashType As String = Convert.ToString(legacyPayload("DliCashType")).Trim().ToUpperInvariant()
        Dim legacyIsCreditSale As Integer = CInt(ChangeNumber(Convert.ToString(legacyPayload("isCrdSale"))))
        Dim legacyDeliveryAID As Integer = CInt(ChangeNumber(Convert.ToString(legacyPayload("DliAID"))))
        Dim legacyDeliveryManAID As Integer = CInt(ChangeNumber(Convert.ToString(legacyPayload("DMenAID"))))
        Dim legacyDeliveryPicked As Integer = CInt(ChangeNumber(Convert.ToString(legacyPayload("DeliPick"))))

        If legacyDeliveryCashType = "COD" Then
            sale.SaleType = "COD"
        ElseIf legacyIsCreditSale = 1 Then
            sale.SaleType = "CREDIT"
        Else
            sale.SaleType = "CASH"
        End If

        If legacyDeliveryAID > 0 Then
            sale.DeliveryAID = legacyDeliveryAID
        Else
            sale.DeliveryAID = Nothing
        End If

        If legacyDeliveryManAID > 0 Then
            sale.DeliveryManAID = legacyDeliveryManAID
        Else
            sale.DeliveryManAID = Nothing
        End If

        sale.DeliveryRemark = Convert.ToString(legacyPayload("DeliRemark")).Trim()
        sale.DeliveryPicked = (legacyDeliveryPicked = 1)

        If sale.SaleType = "COD" AndAlso Not sale.DeliveryAID.HasValue Then
            Throw New InvalidOperationException("COD Sale အတွက် Delivery Service ရွေးချယ်ရပါမည်။")
        End If

        If sale.DeliveryManAID.HasValue AndAlso Not sale.DeliveryAID.HasValue Then
            Throw New InvalidOperationException("Rider ရွေးထားပါက Delivery Service လိုအပ်ပါသည်။")
        End If

        If sale.DeliveryPicked AndAlso Not sale.DeliveryManAID.HasValue Then
            Throw New InvalidOperationException("Delivery Picked အဖြစ်သတ်မှတ်ရန် Rider ရွေးထားရပါမည်။")
        End If
        'sale.SubTotal = Math.Round(CDec(Sale_SubTotal_), 0)
        'sale.DiscountTotal = Math.Round(CDec(Sale_Dis_), 0)
        'sale.TaxTotal = Math.Round(CDec(Sale_Tax_), 0)
        'sale.GrandTotal = Math.Round(CDec(Sale_NetTotal_), 0)

        sale.SubTotal = GetSaleV2CanonicalSubTotal()
        sale.DiscountTotal = RoundSaleMoneyV2(CDec(Sale_Dis_))
        sale.TaxTotal = RoundSaleMoneyV2(CDec(Sale_Tax_))
        sale.GrandTotal = sale.SubTotal - sale.DiscountTotal + sale.TaxTotal

        '====================================================
        ' Payment
        '====================================================
        Dim cashPaymentAccountId As Integer = 0

        'If cashAmount > 0D Then
        '    cashPaymentAccountId = ResolveLoginCashPaymentAccountIdV2()

        '    sale.Payments.Add(
        '    New SaleV2PaymentData With {
        '        .PaymentAccountId = cashPaymentAccountId,
        '        .PaymentAccountName = LoginCashAccount,
        '        .PaymentType = "CASH",
        '        .Amount = cashAmount
        '    })
        'End If

        'If bankAmount > 0D Then
        '    Dim bankPaymentAccountId As Integer =
        '    ResolveBankPaymentAccountIdV2(bankName)

        '    sale.Payments.Add(
        '    New SaleV2PaymentData With {
        '        .PaymentAccountId = bankPaymentAccountId,
        '        .PaymentAccountName = bankName,
        '        .PaymentType = "BANK",
        '        .Amount = bankAmount
        '    })
        'End If

        'Temporary backward compatibility
        'If cashAmount > 0D Then
        '    sale.PaymentAccountId = cashPaymentAccountId
        '    sale.PaymentAccountName = LoginCashAccount

        'ElseIf bankAmount > 0D Then
        '    Dim bankPaymentAccountId As Integer =
        '    sale.Payments.
        '        First(Function(x) x.PaymentType = "BANK").
        '        PaymentAccountId

        '    sale.PaymentAccountId = bankPaymentAccountId
        '    sale.PaymentAccountName = bankName
        'Else
        '    sale.PaymentAccountId = Nothing
        '    sale.PaymentAccountName = ""
        'End If

        'COD has no CASH/BANK payment at Sale posting time.
        'The full GrandTotal becomes DeliveryReceivableTotal on the server.
        If sale.SaleType <> "COD" AndAlso payments IsNot Nothing Then
            For Each p As SaleV2PaymentData In payments
                sale.Payments.Add(
                    New SaleV2PaymentData With {
                        .PaymentAccountId = p.PaymentAccountId,
                        .PaymentAccountName = p.PaymentAccountName,
                        .PaymentType = If(p.PaymentType, "").Trim().ToUpperInvariant(),
                        .Amount = p.Amount
                    })
            Next
        End If

        If sale.Payments.Count > 0 Then
            sale.PaymentAccountId = sale.Payments(0).PaymentAccountId
            sale.PaymentAccountName = sale.Payments(0).PaymentAccountName
        Else
            sale.PaymentAccountId = Nothing
            sale.PaymentAccountName = ""
        End If

        sale.Legacy = legacyPayload

        '====================================================
        ' Sale Lines
        '====================================================
        Dim lineNo As Integer = 0

        For Each row As DataRow In dt_Src.Rows
            lineNo += 1
            Dim isService As Boolean = row("Services").ToString() = "1" OrElse
            row("Catg").ToString().Equals("Services", StringComparison.OrdinalIgnoreCase)
            Dim line As New SaleV2LineData()

            line.LineNumber = lineNo
            line.Barcode = row("BCode").ToString()
            line.StockName = row("StockName").ToString()

            Dim saleUnit As String = row("duPriceName").ToString().Trim()
            If isService AndAlso saleUnit = "" Then
                saleUnit = "Service"
            ElseIf saleUnit = "" Then
                Throw New InvalidOperationException(
                    line.Barcode & " selected Sale Unit မရှိပါ။")
            End If
            line.SaleUnit = saleUnit
            line.Quantity = CDec(row("sQty"))
            line.IsNoStock = Convert.ToInt32(row("isNoStock")) = 1
            line.IsFOC = Convert.ToInt32(row("isFOC")) = 1
            '================================================
            ' Service / Stock Item
            '================================================
            If isService Then
                line.LineType = "SERVICE"
                line.LegacyStockAID = Nothing
                line.BaseUnit = ""
                line.UnitFactorToBase = 1D
                line.BaseQuantity = 0D
                line.IsNoStock = True

                line.ServiceAID = CInt(ChangeNumber(row("SrvAID").ToString()))

                Dim subServiceId As Integer = 0
                If dt_Src.Columns.Contains("V2SubServiceAID") Then
                    subServiceId = CInt(ChangeNumber(row("V2SubServiceAID").ToString()))
                End If
                If subServiceId > 0 Then
                    line.SubServiceAID = subServiceId
                Else
                    line.SubServiceAID = Nothing
                End If

                line.ServiceCategorySnapshot =
                    If(dt_Src.Columns.Contains("V2ServiceCategorySnapshot"),
                       Convert.ToString(row("V2ServiceCategorySnapshot")).Trim(),
                       "")

                line.ServiceNameSnapshot =
                    If(dt_Src.Columns.Contains("V2ServiceNameSnapshot"),
                       Convert.ToString(row("V2ServiceNameSnapshot")).Trim(),
                       line.StockName)

                line.ServiceStaffSnapshot =
                    If(dt_Src.Columns.Contains("V2ServiceStaffSnapshot"),
                       Convert.ToString(row("V2ServiceStaffSnapshot")).Trim(),
                       Convert.ToString(row("SrvStaff")).Trim())

                line.PriceSourceCurrencyCode = "MMK"
                line.PriceSourceUnitPrice = CDec(row("DpyPrice"))
                line.PriceExchangeRate = 1D
                line.UnitPriceMMK = CDec(row("DpyPrice"))

            Else
                line.LineType = "ITEM"
                line.ServiceAID = Nothing
                line.SubServiceAID = Nothing
                line.ServiceCategorySnapshot = Nothing
                line.ServiceNameSnapshot = Nothing
                line.ServiceStaffSnapshot = Nothing

                line.LegacyStockAID = Convert.ToInt32(row("V2LegacyStockAID"))
                line.BaseUnit = row("V2BaseUnit").ToString()
                line.UnitFactorToBase = CDec(row("V2FactorToBase"))
                line.BaseQuantity = CDec(row("V2BaseQty"))
                line.PriceSourceCurrencyCode = row("V2PriceCurrency").ToString()
                line.PriceSourceUnitPrice = CDec(row("V2SourcePrice"))
                line.PriceExchangeRate = CDec(row("V2PriceRate"))
                'Current DpyPrice is final MMK sale-unit price
                line.UnitPriceMMK = Math.Round(CDec(row("DpyPrice")), 0, MidpointRounding.AwayFromZero)
            End If

            '================================================
            ' Unit Breakdown
            '================================================
            If Not isService Then

                line.UnitBreakdown.Add(
                New SaleV2UnitBreakdownData With {
                    .SortOrder = 1,
                    .UnitName = line.SaleUnit,
                    .FactorToBase = line.UnitFactorToBase,
                    .Quantity = line.Quantity,
                    .BaseQuantity = line.BaseQuantity,
                    .IsBaseUnit =
                        line.SaleUnit.Equals(
                            line.BaseUnit,
                            StringComparison.OrdinalIgnoreCase)
                })

            Else

                line.UnitBreakdown.Add(
                New SaleV2UnitBreakdownData With {
                    .SortOrder = 1,
                    .UnitName = line.SaleUnit,
                    .FactorToBase = 1D,
                    .Quantity = line.Quantity,
                    .BaseQuantity = 0D,
                    .IsBaseUnit = True
                })

            End If

            '================================================
            ' Expiry / IMEI
            '================================================
            Dim expText As String = row("ExpDate").ToString().Trim()
            Dim trackingType As String = "NONE"
            If dt_Src.Columns.Contains("V2TrackingType") Then
                trackingType = Convert.ToString(row("V2TrackingType")).Trim().ToUpperInvariant()
            End If
            If trackingType = "" Then trackingType = "NONE"
            line.TrackingType = trackingType

            Select Case trackingType
                Case "EXPIRY"
                    Dim expDate As DateTime
                    If Not DateTime.TryParseExact(
                        expText, "yyyy-MM-dd",
                        Globalization.CultureInfo.InvariantCulture,
                        Globalization.DateTimeStyles.None,
                        expDate) Then
                        Throw New InvalidOperationException(
                            line.Barcode & " Expiry Date မမှန်ပါ။ yyyy-MM-dd format ဖြစ်ရပါမည်။")
                    End If
                    line.ExpiryDate = expDate
                    line.IMEI = Nothing

                Case "IMEI"
                    If expText = "" Then
                        Throw New InvalidOperationException(line.Barcode & " IMEI မရွေးရသေးပါ။")
                    End If
                    line.ExpiryDate = Nothing
                    line.IMEI = expText

                Case "NONE"
                    line.ExpiryDate = Nothing
                    line.IMEI = Nothing

                Case Else
                    Throw New InvalidOperationException(line.Barcode & " V2TrackingType မမှန်ပါ။")
            End Select

            '================================================
            ' Discount classification (line TOTAL amounts)
            '================================================
            line.PromotionDiscount = 0D
            line.ManualDiscount = 0D
            'If Not line.IsFOC Then
            '    Dim discountRate As Decimal = CDec(ChangeNumber(row("Discount").ToString()))
            If Not line.IsFOC AndAlso DoDisEnter = False Then
                Dim discountRate As Decimal = CDec(ChangeNumber(row("Discount").ToString()))
                If discountRate > 0D Then
                    Dim gross As Decimal = RoundSaleMoneyV2(line.Quantity * line.UnitPriceMMK)
                    Dim lineDiscount As Decimal = Math.Round(gross * discountRate / 100D, 4, MidpointRounding.AwayFromZero)
                    Dim source As String = "MANUAL"
                    If dt_Src.Columns.Contains("V2DiscountSource") Then
                        source = Convert.ToString(row("V2DiscountSource")).Trim().ToUpperInvariant()
                    End If
                    If source = "PROMOTION" Then
                        line.PromotionDiscount = lineDiscount
                    Else
                        line.ManualDiscount = lineDiscount
                    End If
                End If
            End If

            sale.Lines.Add(line)

        Next

        'Keep the existing POS DiscountTotal as the exact monetary source of truth.
        'Raw percentage math can contain fractions (e.g. 575 * 11% = 63.25 while POS total is 63).
        'Put the rounding residual on the last discounted line so line classifications sum exactly.
        If DoDisEnter Then

            'Voucher / Global Discount
            'Legacy POS already redistributed this discount across all non-FOC lines.
            sale.PromotionDiscount = 0D
            sale.ManualDiscount = 0D
            sale.VoucherDiscount = sale.DiscountTotal

        Else

            'Promotion / Manual item discount
            'Keep POS DiscountTotal as the exact monetary source of truth.
            Dim classifiedTotal As Decimal = sale.Lines.Sum(Function(x) x.PromotionDiscount + x.ManualDiscount)
            Dim classificationResidual As Decimal = sale.DiscountTotal - classifiedTotal
            If Math.Abs(classificationResidual) > 0.0001D Then
                Dim residualLine As SaleV2LineData = sale.Lines.LastOrDefault(Function(x) x.PromotionDiscount > 0D OrElse x.ManualDiscount > 0D)
                If residualLine Is Nothing Then
                    If Math.Abs(sale.DiscountTotal) > 0.01D Then
                        Throw New InvalidOperationException("DiscountTotal ရှိသော်လည်း classified Sale line မတွေ့ပါ။")
                    End If
                ElseIf residualLine.ManualDiscount > 0D Then
                    residualLine.ManualDiscount += classificationResidual
                Else
                    residualLine.PromotionDiscount += classificationResidual
                End If
            End If
            sale.PromotionDiscount = sale.Lines.Sum(Function(x) x.PromotionDiscount)
            sale.ManualDiscount = sale.Lines.Sum(Function(x) x.ManualDiscount)
            sale.VoucherDiscount = 0D
        End If
        sale.DiscountTotal = sale.PromotionDiscount + sale.ManualDiscount + sale.VoucherDiscount
        sale.GrandTotal = sale.SubTotal - sale.DiscountTotal + sale.TaxTotal


        Dim dbg As String = Newtonsoft.Json.JsonConvert.SerializeObject(sale, Newtonsoft.Json.Formatting.Indented)

        System.Diagnostics.Debug.WriteLine("===== BUILD SALE V2 DATA =====")
        System.Diagnostics.Debug.WriteLine(dbg)
        System.Diagnostics.Debug.WriteLine("===== END BUILD =====")

        Return sale

    End Function

    Private Sub SetSaleDiscountTextV2(ByVal value As Decimal, Optional ByVal userEdited As Boolean = False)
        _settingDiscountTextProgrammatically = True
        Try
            txtItDiscount.Text = value.ToString()
        Finally
            _settingDiscountTextProgrammatically = False
        End Try
        _discountEditedByUser = userEdited
    End Sub

    Private Sub txtItDiscount_TextChanged_V2(sender As Object, e As EventArgs) Handles txtItDiscount.TextChanged
        If Not _settingDiscountTextProgrammatically Then
            _discountEditedByUser = True
        End If
    End Sub

    Private Sub DesignDGV(ByVal dgv As DataGridView)
        With dgv
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft14
            .ColumnHeadersDefaultCellStyle.Font = Ft14
            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.Black

            .AlternatingRowsDefaultCellStyle.BackColor = Color.White ' Color.FromArgb(247, 247, 247) ' Color.WhiteSmoke

            .GridColor = Color.FromArgb(190, 190, 190)
            .DefaultCellStyle.BackColor = Color.White 'Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(250, 250, 250)  'Color.WhiteSmoke ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
            .RowTemplate.Height = 60
        End With
    End Sub
    Private Sub LoadSP()
        pnSalePrice_1.Visible = False
        pnSalePrice_2.Visible = False
        pnSalePrice_3.Visible = False

        Select Case St_NumSalePrice
            Case 1
                pnSalePrice_1.Visible = True
            Case 2
                pnSalePrice_1.Visible = True
                pnSalePrice_2.Visible = True
            Case 3
                pnSalePrice_1.Visible = True
                pnSalePrice_2.Visible = True
                pnSalePrice_3.Visible = True
            Case Else
                pnSalePrice_1.Visible = True
        End Select
    End Sub
    Private Sub ToolTpLoad()
        _toolTip.Active = True
        _toolTip.AutoPopDelay = 5000
        _toolTip.IsBalloon = True
        _toolTip.InitialDelay = 100
        _toolTip.ToolTipIcon = ToolTipIcon.Info
        _toolTip.SetToolTip(txtBarCode, "F1 (Sale Not Print),F2 (Sale and Print),F7 (Sale with Customer),F8 (Save Draft).")
        _toolTip.SetToolTip(txtItDiscount, "Discount % or amount, rate.")
    End Sub
    'Private Sub LoadNewSrvName()
    '    Dim ds As New DataSet
    '    ds = New DataSet()
    '    Dim da As SQLiteDataAdapter
    '    'da = New SQLiteDataAdapter("Select SName From TblServices Group By SName", con_off)
    '    da = New SQLiteDataAdapter("Select SName From TblServicesNew", con_off)
    '    da.Fill(ds, "A")
    '    Dim R As DataRow = ds.Tables("A").NewRow
    '    R("SName") = ""
    '    ds.Tables("A").Rows.InsertAt(R, 0)
    '    FrmSetServices.cboService.DataSource = ds.Tables("A")
    '    FrmSetServices.cboService.DisplayMember = "SName"
    '    'LoadSrvUnit()
    'End Sub
    Private Sub DgvMoney()
        If x_VrInPoint = True Then
            SDgv.Columns(9).DefaultCellStyle.Format = "N2"
            SDgv.Columns(7).DefaultCellStyle.Format = "N2"
            SDgv.Columns(8).DefaultCellStyle.Format = "N2"
        Else
            SDgv.Columns(9).DefaultCellStyle.Format = "N0"
            SDgv.Columns(7).DefaultCellStyle.Format = "N0"
            SDgv.Columns(8).DefaultCellStyle.Format = "N0"
        End If
    End Sub

    Public Sub LoadSaleSetting()
        Me.TabStop = True
        Me.Focus()
        lblAdd.Visible = False
        MstSaleOption.Visible = False
        CtrlAdd()
        DgvMoney()

        'Intr_Condi = True

        If Intr_Condi = True Then
            If P_s_Sale = 0 Then
                txtBarCode.Enabled = False
                'MsgBox("Not Allowed!")
                With FrmNoData
                    .data_ = "Not Allowed!"
                    .ShowDialog()
                End With
            Else
                txtBarCode.Enabled = True
            End If
        End If
        LoadQtyChk()

        SDgv.Columns(11).Visible = False
        txtItDiscount.Visible = is_SaleInDis
        lblItDiscount.Visible = is_SaleInDis
        txtItDiscount.Enabled = txtItDiscount.Visible
        ChkDisPercent.Visible = txtItDiscount.Visible

        SDgv.Columns(8).Visible = is_SaleInDis

        If is_ExpiredUsed AndAlso is_ImeiUsed Then
            With FrmNoData
                .data_ = "Setting မှာ IMEI နှင့် Expiry Date ကို တစ်ပြိုင်နက်တည်း မဖွင့်ရပါ။ တစ်ခုသာရွေးပါ။"
                .ShowDialog()
            End With
            txtBarCode.Enabled = False
            Return
        End If

        If is_ExpiredUsed = True Then
            SDgv.Columns(5).Visible = True
            SDgv.Columns(5).HeaderText = "Expired date"
            'lbl_ExpOrImei.Text = "Expired date"
            OrgLocation()
        ElseIf is_ImeiUsed = True Then
            SDgv.Columns(5).Visible = True
            'lbl_ExpOrImei.Text = "IMEI"
            SDgv.Columns(5).HeaderText = "IMEI"
            OrgLocation()
        Else
            SDgv.Columns(5).Visible = False
            cboExpDate.Visible = False
            lblExpireDate.Visible = cboExpDate.Visible
            NewLocation()
        End If

        DgvEdit = False
        DoDisEnter = False
        _currentPromotionDiscountRate = 0D
        _discountEditedByUser = False
        ToolTpLoad()

        If dt_Src.Columns.Count = 0 Then
            dt_Src.Columns.AddRange(New DataColumn() {
          New DataColumn("No", GetType(Integer)),
          New DataColumn("StockName", GetType(String)),
          New DataColumn("dQty", GetType(String)),
          New DataColumn("BCode", GetType(String)),
          New DataColumn("Catg", GetType(String)),
          New DataColumn("Discount", GetType(Double)), '% သာထည့်ရန်
          New DataColumn("DpyPrice", GetType(Double)),
          New DataColumn("Total", GetType(Double)),
          New DataColumn("duPriceName", GetType(String)), 'ကဒ်ဈေး
          New DataColumn("uFormula", GetType(String)),
          New DataColumn("Store", GetType(String)),
          New DataColumn("SaleType", GetType(String)),
          New DataColumn("Services", GetType(String)),
          New DataColumn("CrStd", GetType(String)),
          New DataColumn("pUName", GetType(String)),
          New DataColumn("sUName", GetType(String)),
          New DataColumn("pQty", GetType(Double)),
          New DataColumn("sQty", GetType(Double)),
          New DataColumn("oPrice", GetType(Double)),
          New DataColumn("SaveSuName", GetType(String)),
          New DataColumn("SaveSuQtyFList", GetType(String)),
          New DataColumn("SaveSuQty", GetType(String)),
          New DataColumn("ExpDate", GetType(String)),
          New DataColumn("ChkCgPrice", GetType(Double)),
          New DataColumn("SubCatg", GetType(String)),
          New DataColumn("BrdnName", GetType(String)),
          New DataColumn("isConsign", GetType(Integer)),
          New DataColumn("TaxRate", GetType(Double)),
             New DataColumn("isFOC", GetType(Integer)),
              New DataColumn("LinkItem", GetType(String)),
               New DataColumn("LinkQty", GetType(String)),
                New DataColumn("SrvAID", GetType(Integer)),
                 New DataColumn("SrvisTitle", GetType(Integer)),
                 New DataColumn("SrvStaff", GetType(String)),
                  New DataColumn("LinkRemark", GetType(String)),
                    New DataColumn("LinkStaff", GetType(String)),
                     New DataColumn("isNoStock", GetType(Integer)),
                      New DataColumn("isNoTax", GetType(Integer)),
                        New DataColumn("StockQty", GetType(Double)),
                        New DataColumn("V2LegacyStockAID", GetType(Integer)),
New DataColumn("V2BaseUnit", GetType(String)),
New DataColumn("V2FactorToBase", GetType(Double)),
New DataColumn("V2BaseQty", GetType(Double)),
New DataColumn("V2PriceCurrency", GetType(String)),
New DataColumn("V2SourcePrice", GetType(Double)),
New DataColumn("V2PriceRate", GetType(Double)),
New DataColumn("V2DiscountSource", GetType(String)),
New DataColumn("V2TrackingType", GetType(String)),
New DataColumn("V2SubServiceAID", GetType(Integer)),
New DataColumn("V2ServiceCategorySnapshot", GetType(String)),
New DataColumn("V2ServiceNameSnapshot", GetType(String)),
New DataColumn("V2ServiceStaffSnapshot", GetType(String))
        })
            'isNoStock,isNoTax
            'LinkStaff
        End If
        'SrvAID, SrvisTitle,SrvStaff
        dt_Src.Rows.Clear()
        If dt_TSUPrice.Columns.Count = 0 Then
            dt_TSUPrice.Columns.AddRange(New DataColumn() {
          New DataColumn("SUnit", GetType(String)),
          New DataColumn("Stype", GetType(String)),
          New DataColumn("CrStd", GetType(Integer)),
           New DataColumn("Discount", GetType(Double)),
          New DataColumn("Amt", GetType(Double)),
             New DataColumn("SuQty", GetType(String)),
           New DataColumn("StockName", GetType(String)),
           New DataColumn("Barcode", GetType(String)),
           New DataColumn("Catg", GetType(String)),
           New DataColumn("UName", GetType(String)),
             New DataColumn("SuQtyOne", GetType(Double)),
             New DataColumn("SuList", GetType(String)),
              New DataColumn("SaveSunit", GetType(String))
           })
        End If
        UsedPoint = 0
        dt_TSUPrice.Rows.Clear()
        LoadSP()
        Panel3.Visible = False
        txtBcodeEnt.Text = ""
        gImei = 0
        gExp = 0
        StkQty = 0
        isCong = 0
        isNoStock = 0
        isNoTax = 0
        SDgv.Rows.Clear()

        SetSaleTypeBackColor()
        pnSalePrice_1.BackColor = Color.FromArgb(255, 102, 0)


        txtClrs_2()
        CustID = 0
        CustName = ""
        sl_SubCatg = ""
        sl_BrdnName = ""
        txtBarCode.Focus()
        lblAddUpdate.Visible = False
        BtnServiceList.Visible = False
        FirstLoadHide(False)
    End Sub
    Private Sub BtnServiceList_Click(sender As Object, e As EventArgs) Handles BtnServiceList.Click
        ServiceClick()
    End Sub

    Private Sub DeleteStock()
        lblAddUpdate.Visible = False
        BtnServiceList.Visible = False
        If CurrentSelectedRow IsNot Nothing Then
            Try
                If CurrentSelectedRow.Cells(1).Value.ToString = "" And CurrentSelectedRow.Cells(2).Value.ToString = "" Then
                    'MsgBox("Can't Delete!")
                    With FrmNoData
                        .data_ = "Can't Delete!"
                        .ShowDialog()
                    End With
                    Exit Sub
                End If

                With FrmYesNoDiaglo
                    .lblStatus.Text = "You want to Delete Stock? Press(Yes)"
                    .ShowDialog()
                    If .isYes Then
                        'SaleDgv is rebuilt in the same order as dt_Src, so remove the exact selected row.
                        'This is required when the same Barcode appears multiple times for different IMEIs/expiry lots.
                        Dim sourceIndex As Integer = CurrentSelectedRow.Index
                        If sourceIndex >= 0 AndAlso sourceIndex < dt_Src.Rows.Count Then
                            dt_Src.Rows.RemoveAt(sourceIndex)
                        Else
                            Throw New InvalidOperationException("Selected Sale row cannot be mapped to source data.")
                        End If
                        CurrentSelectedRow = Nothing
                        dt_Src.AcceptChanges()
                        AddingToDgv()
                        vClrs()
                    End If
                End With
            Catch ex As Exception

            End Try
        Else
            With FrmNoData
                .data_ = "Select row!"
                .ShowDialog()
            End With
            'MsgBox("Select row!")
        End If
    End Sub
    Private Sub ServiceClick()
        lblAddUpdate.Visible = False
        BtnServiceList.Visible = False
        If CurrentSelectedRow IsNot Nothing Then
            Try
                Dim catg As String = CurrentSelectedRow.Cells(12).Value.ToString
                If catg = "§Special" Then
                    Dim Dr() As DataRow
                    If CurrentSelectedRow.Cells(2).Value.ToString <> "" Then
                        Dr = dt_Src.Select("Catg = '" & catg & "'")
                        Dim itm_ As String = Dr(0).Item("LinkItem")
                        Dim qty_ As String = Dr(0).Item("LinkQty")
                        Dim rmk_ As String = Dr(0).Item("LinkRemark")
                        Dim stf As String = Dr(0).Item("LinkStaff")
                        getServiceItem(itm_, qty_, rmk_, stf)
                    End If
                End If
            Catch ex As Exception

            End Try
        Else
            With FrmNoData
                .data_ = "Select row!"
                .ShowDialog()
            End With
        End If
    End Sub
    Private Sub Edit_For_Service()
        Try
            Dim rw As Integer = 0
            FrmSetServices.DGV_SubSrv.Rows.Clear()
            Dim rows As DataRow() = dt_Src.Select(" SrvAID > '0' and BCode = '' and Services = '1'")
            If rows.Count > 0 Then
                For i As Integer = 0 To rows.Length - 1
                    With FrmSetServices
                        .DGV_SubSrv.Rows.Add()
                        .DGV_SubSrv.Rows(rw).Cells(0).Value = rw + 1
                        .DGV_SubSrv.Rows(rw).Cells(1).Value = rows(i).Item("StockName").ToString '.Replace(" - ", "")
                        .DGV_SubSrv.Rows(rw).Cells(2).Value = rows(i).Item("pQty").ToString
                        .DGV_SubSrv.Rows(rw).Cells(3).Value = rows(i).Item("pUName").ToString
                        .DGV_SubSrv.Rows(rw).Cells(4).Value = rows(i).Item("pQty") * rows(i).Item("DpyPrice")
                        .DGV_SubSrv.Rows(rw).Cells(5).Value = rows(i).Item("SrvStaff").ToString ' cboStaffName.Text dQty
                        .DGV_SubSrv.Rows(rw).Cells(6).Value = rows(i).Item("DpyPrice")
                        rw += 1
                    End With
                Next

                'Delete From Old
                Dim Dr() As DataRow
                Dr = dt_Src.Select(" SrvAID > '0' and BCode = '' and Services = '1'")
                For i As Integer = 0 To Dr.Length - 1
                    dt_Src.Rows.Remove(Dr(i))
                Next
                dt_Src.AcceptChanges()
                AddingToDgv()
                'End
                FrmSetServices.ShowDialog()
            End If
        Catch ex As Exception
            With FrmNoData
                .data_ = ex.Message
                .ShowDialog()
            End With
        End Try
    End Sub
    Private Sub PreEdit_()
        Try
            If CurrentSelectedRow.Cells(5).Value.ToString <> "0" And CurrentSelectedRow.Cells(5).Value.ToString <> "" Then
                With FrmYesNoDiaglo
                    .lblStatus.Text = "Expired date or IMEI ဖြင့်အရောင်းစာရင်းသွင်းထားလျင် ပြင်မရပါ။ ဖျက်မည် Press(Yes)။"
                    .ShowDialog()
                    If .isYes Then
                        DeleteStock()
                    End If
                End With

                'Dim result As DialogResult = MessageBox.Show("Expired date or IMEI ဖြင့်အရောင်းစာရင်းသွင်းထားလျင် ပြင်မရပါ။ ဖျက်မည် Press(Yes)။", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                'Select Case result
                '    Case DialogResult.Yes
                '        DeleteStock()
                '    Case DialogResult.No
                '        Exit Sub
                'End Select

                Exit Sub
            End If
            If CurrentSelectedRow.Cells(1).Value.ToString = "" Then
                Dim id As Integer = ChangeNumber(CurrentSelectedRow.Cells(13).Value.ToString)
                Dim isTitle As Integer = ChangeNumber(CurrentSelectedRow.Cells(14).Value.ToString)
                If id > 0 And isTitle = 0 Then
                    Edit_For_Service()
                    'If id > 0 And isTitle = 1 Then
                    'Load_Edit_For_Service(id.ToString)
                    Exit Sub
                Else
                    With FrmNoData
                        .data_ = "ပြင်မရပါ, Service ခေါင်းစဉ်ကိုသာပြင်ရပါသည်။"
                        .ShowDialog()
                    End With
                    'MsgBox("ပြင်မရပါ, Service ခေါင်းစဉ်ကိုသာပြင်ရပါသည်။")
                    Exit Sub
                End If
            End If

            Dim catg As String = CurrentSelectedRow.Cells(12).Value.ToString
            If catg = "§Special" Then
                BtnServiceList.Visible = True
            Else
                lblAddUpdate.Visible = True
            End If

            FirstLoadHide(True)
            'lbl4Unit.Visible = False
            'lblUnit4.Visible = False

            txtBarCode.Text = CurrentSelectedRow.Cells(1).Value.ToString
            txtStName.Text = CurrentSelectedRow.Cells(2).Value.ToString
            txtBcodeEnt.Text = txtBarCode.Text
            Panel3.Hide()
            Dim SuP_Name As String = ""
            Dim Num As Integer = ChangeNumber(CurrentSelectedRow.Cells(0).Value)
            Dim rows As DataRow() = dt_Src.Select(" BCode = '" & CurrentSelectedRow.Cells(1).Value.ToString & "' and No = '" & Num & "'")
            If rows.Count > 0 Then
                tx_Price.Text = rows(0).Item("DpyPrice").ToString
                Dim oldDiscountSource As String = ""
                If dt_Src.Columns.Contains("V2DiscountSource") Then
                    oldDiscountSource = Convert.ToString(rows(0).Item("V2DiscountSource")).Trim().ToUpperInvariant()
                End If
                If oldDiscountSource = "PROMOTION" Then
                    _currentPromotionDiscountRate = CDec(ChangeNumber(rows(0).Item("Discount").ToString))
                    SetSaleDiscountTextV2(_currentPromotionDiscountRate, False)
                Else
                    _currentPromotionDiscountRate = 0D
                    SetSaleDiscountTextV2(CDec(ChangeNumber(rows(0).Item("Discount").ToString)), oldDiscountSource = "MANUAL")
                End If
                cboExpDate.DataSource = Nothing
                Dim Su_Qty() As String = rows(0).Item("SaveSuQty").ToString.Split("¢")
                Dim Su_List() As String = rows(0).Item("SaveSuName").ToString.Split("¢")

                If Su_Qty(0) > 0 Then
                    SaledUnitQty = Su_Qty(0)
                    SaledUnitName = Su_List(0)
                    SaledUnitPosition = 1
                ElseIf Su_Qty(1) > 0 Then
                    SaledUnitQty = Su_Qty(1)
                    SaledUnitName = Su_List(1)
                    SaledUnitPosition = 2
                ElseIf Su_Qty(2) > 0 Then
                    SaledUnitQty = Su_Qty(2)
                    SaledUnitName = Su_List(2)
                    SaledUnitPosition = 3
                ElseIf Su_Qty(3) > 0 Then
                    SaledUnitQty = Su_Qty(3)
                    SaledUnitName = Su_List(3)
                    SaledUnitPosition = 4
                End If
                lbl1Unit.Text = SaledUnitName
                txtQty.Text = SaledUnitQty

                'lbl1Unit.Text = Su_List(0)
                'lbl_2Unit.Text = Su_List(1)
                'lbl3Unit.Text = Su_List(2)
                'lbl4Unit.Text = Su_List(3)
                'txtQty.Text = Su_Qty(0)
                'lbl_Unit2.Text = Su_Qty(1)
                'lblUnit3.Text = Su_Qty(2)
                'lblUnit4.Text = Su_Qty(3)
                chk_EditItem.Enabled = False
                If ChangeNumber(Su_Qty(0)) > 0 Then
                    txtQty.Enabled = True
                    txtQty.Visible = True
                Else
                    txtQty.Enabled = False
                End If
                If ChangeNumber(Su_Qty(1)) > 0 Then
                    '    lbl_Unit2.Enabled = True
                    'Else
                    '    lbl_Unit2.Enabled = False
                End If

                If ChangeNumber(Su_Qty(2)) > 0 Then
                    '    lblUnit3.Enabled = True
                    'Else
                    '    lblUnit3.Enabled = False
                End If

                lbl1Unit.Visible = txtQty.Enabled
                'lbl2Unit.Visible = lbl_Unit2.Enabled
                'lbl3Unit.Visible = lblUnit3.Enabled

                txtQty.Visible = txtQty.Enabled

                'lbl_Unit2.Visible = lbl_Unit2.Enabled
                'lblUnit3.Visible = lblUnit3.Enabled
                'lblUnit4.Visible = lblUnit4.Enabled
                CalAmount()
            Else
                With FrmNoData
                    .data_ = "ပြင်မရပါ"
                    .ShowDialog()
                End With
                'MsgBox("ပြင်မရပါ")
                Exit Sub
            End If
            'txtClrs_sUnit()
        Catch ex As Exception
            txtClrs_sUnit()
            MsgBox("Error." & ex.Message)
        End Try
    End Sub
    Private Sub Edit_()
        chk_EditItem.Enabled = True
        lblAddUpdate.Visible = False
        BtnServiceList.Visible = False
        If CurrentSelectedRow IsNot Nothing Then
            Try
                'Dim SuP_Name As String = ""
                Dim Num As Integer = ChangeNumber(CurrentSelectedRow.Cells(0).Value)
                Dim gRow As DataRow() = dt_Src.Select(" No = '" & Num & "'")
                If gRow.Count > 0 Then
                    'Public SaledUnitQty As Boolean
                    'Public SaledUnitPosition As Integer
                    'Public SaledUnitName As String
                    Dim Suq As String = "" ' txtQty.Text & "¢" & lbl_Unit2.Text & "¢" & lblUnit3.Text & "¢" & lblUnit4.Text
                    Select Case SaledUnitPosition
                        Case 1
                            Suq = SaledUnitQty & "¢¢¢"
                        Case 2
                            Suq = "¢" & SaledUnitQty & "¢¢"
                        Case 3
                            Suq = "¢¢" & SaledUnitQty & "¢"
                        Case 4
                            Suq = "¢¢¢" & SaledUnitQty
                    End Select

                    Dim SuPName As String = gRow(0).Item("duPriceName").ToString
                    Dim Su_Name() As String = gRow(0).Item("SaveSuName").ToString.Split("¢")
                    Dim Su_Flist() As String = gRow(0).Item("SaveSuQtyFList").ToString.Split("¢")
                    Dim SuQtyOne_ As Double = 0
                    For r As Integer = 0 To Su_Name.Length - 1
                        If Su_Name(r) = SuPName Then
                            SuQtyOne_ = r + 1 'Su_Flist(r)
                            Exit For
                        End If
                    Next
                    'New Adding
                    'Dim Dis_Rate As Double = ChangeNumber(txtItDiscount.Text)
                    'Dim Dis_ As Double = 0
                    'If is_Foc = 0 Then Dis_ = Dis_Rate
                    'End Adding
                    Dim dpy_Sprice As Double = ChangeNumber(tx_Price.Text)
                    Dim t_sQty As Double = Cal_SaleTotal(Su_Flist(0), Su_Flist(1), Su_Flist(2), Su_Flist(3), SuQtyOne_)
                    Dim pQty As Double = Cal_PurchaseTotal(Su_Flist(0), Su_Flist(1), Su_Flist(2), Su_Flist(3))
                    Dim Dis_ As Double = ChangeNumber(txtItDiscount.Text)
                    'Dim Dis_Rate As Double = ChangeNumber(txtItDiscount.Text)
                    'Dis_Rate = ChangeNumber(txtItDiscount.Text)
                    'Dis_ = (dpy_Sprice * Dis_Rate) / 100
                    Dim is_Foc As Integer = 0

                    If chk_SaleFoc.Checked Then is_Foc = 1
                    If is_Foc = 1 Then Dis_ = 0
                    Dim Q_Sp As Double = dpy_Sprice
                    If t_sQty <= 0 Then
                        RmRow()
                        With frmQtyNotEnoung
                            .lblData.Text = "အရေအတွက်ပြင်မရပါ အရောင်းစာရင်ပြန်ထည့်ပါ"
                            .ShowDialog()
                        End With

                        txtBarCode.Focus()
                        Exit Sub
                    Else
                        'Start 
                        Dim dt As DataTable
                        Dim jsonObject As New JObject()
                        jsonObject("RegKey") = RegKey
                        jsonObject("BCode") = txtBarCode.Text
                        jsonObject("LoginStore") = LoginStore
                        jsonObject("is_ExpiredUsed") = is_ExpiredUsed
                        jsonObject("is_ImeiUsed") = is_ImeiUsed
                        Dim jsonToSend As String = jsonObject.ToString()
                        Try
                            Me.Cursor = Cursors.WaitCursor
                            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Sale/BarCode_KeyDown_2", jsonToSend)
                            Me.Cursor = Cursors.Arrow
                            If api.Success Then
                                dt = api.Table
                            Else
                                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                                Exit Sub
                            End If
                        Catch ex As Exception
                            Me.Cursor = Cursors.Arrow
                            Exit Sub
                        End Try
                        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                            Dim catg As String = gRow(0).Item("Catg").ToString()
                            Dim punit As String = gRow(0).Item("pUName").ToString()
                            Dim ReaminQty As Double = dt.Rows(0).Item("Qty")
                            If is_StockQtyNoSale = False And catg <> "Services" And isNoStock = 0 And Intr_Condi Then
                                If ReaminQty < pQty Then
                                    With frmQtyNotEnoung
                                        .lblData.Text = "အရေအတွက် မလုံလောက်ပါ - လက်ကျန် (" & ReaminQty & " " & punit & ")"
                                        .ShowDialog()
                                    End With

                                    Exit Sub
                                End If
                            End If
                        End If
                        'End

                    End If
                    Dim dQty As String = RtnSUnitLintl(gRow(0).Item("SaveSuName").ToString) ', Suq, gRow(0).Item("pUName").ToString)
                    'Dim dQty As String = Get_Lst(0)
                    gRow(0).Item("dQty") = dQty
                    gRow(0).Item("Total") = t_sQty * dpy_Sprice
                    gRow(0).Item("pQty") = pQty
                    gRow(0).Item("sQty") = t_sQty
                    gRow(0).Item("SaveSuQty") = Suq
                    gRow(0).Item("Discount") = Dis_
                    If dt_Src.Columns.Contains("V2DiscountSource") Then
                        If is_Foc = 1 OrElse Math.Abs(Dis_) < 0.000001 Then
                            gRow(0).Item("V2DiscountSource") = "NONE"
                        ElseIf Not _discountEditedByUser AndAlso
                               _currentPromotionDiscountRate > 0D AndAlso
                               Math.Abs(CDec(Dis_) - _currentPromotionDiscountRate) < 0.000001D Then
                            gRow(0).Item("V2DiscountSource") = "PROMOTION"
                        Else
                            gRow(0).Item("V2DiscountSource") = "MANUAL"
                        End If
                    End If
                    gRow(0).Item("DpyPrice") = dpy_Sprice
                    RefreshSaleV2Snapshot(gRow(0))
                Else
                    With FrmNoData
                        .data_ = "ပြင်မရပါ"
                        .ShowDialog()
                    End With
                    'MsgBox("ပြင်မရပါ")
                    Exit Sub
                End If
                CurrentSelectedRow = Nothing
                dt_Src.AcceptChanges()
                AddingToDgv()
                txtClrs_sUnit()
                vClrs()
                With FrmNoData
                    .data_ = "Edit Complete!"
                    .ShowDialog()
                End With
                'MsgBox("Edit Complete!")
            Catch ex As Exception
                txtClrs_sUnit()
                vClrs()
                With FrmNoData
                    .data_ = "Error." & ex.Message
                    .ShowDialog()
                End With
                'MsgBox("Error." & ex.Message)
            End Try
        Else
            With FrmNoData
                .data_ = "Select row!"
                .ShowDialog()
            End With
            'MsgBox("Select row!")
        End If
    End Sub
    Private Sub vClrs()
        sl_SubCatg = ""
        sl_BrdnName = ""
        dt_TSUPrice.Rows.Clear()
        txtBcodeEnt.Text = ""
        tx_ExpDate.Text = ""
        tx_ExpQty.Text = ""
        gImei = 0
        gExp = 0
        StkQty = 0
        isCong = 0
        isNoStock = 0
        isNoTax = 0
        txtBarCode.Text = ""
        txtStName.Text = ""
        txtQty.Text = ""
        tx_Price.Text = ""
        txtItDiscount.Text = ""
        txtGTotal.Text = ""
        chkSaleFoc.Checked = False
        txtClrs_sUnit()
        txtBarCode.Focus()
    End Sub
    Private Sub BCodeKeyDown() 'ByVal pSizeStr As String)
        Try
            Dim sU1Qty As Double = 0
            Dim sU2Qty As Double = 0
            Dim sU3Qty As Double = 0
            Dim sU4Qty As Double = 0
            chk_EditItem.Enabled = True
            Dim lblu1 As String = ""
            Dim lblu2 As String = ""
            Dim lblu3 As String = ""
            Dim lblu4 As String = ""

            Dim Q_Sp As Double = 0
            Dim Dis_ As Double = 0

            gImei = 0
            gExp = 0
            StkQty = 0
            isCong = 0
            isNoStock = 0
            isNoTax = 0
            Dim dt As DataTable
            If Intr_Condi = False Then
                'ဒီ Internet မရတဲ့ အခါမှာ TblPurchasePrice,TblStockIMEI မှာ update လုပ်မယ် ကျန်တဲ့အချိန် မလုပ်ဘူး
                'SF ဝင်ထွက်မှာ last update ကို down မယ် ဒီ TblPurchasePrice,TblStockIMEI Table ၂ ခုပဲ
                ' "INSERT INTO TblPurchasePrice (SName,Qty,Price,Store,rKey,ExpDate)
                'TblStockIMEI (Barcode,Store,IMEI,rKey)
                Dim ds As New DataSet
                ds = New DataSet()
                Dim strQuery As String = " Where S.Barcode = '" & txtBarCode.Text & "' and S.Store = '" & LoginStore & "'"
                Dim exp As String = "0 as exp,"
                If is_ExpiredUsed = True Then
                    exp = "CASE  WHEN EXISTS (SELECT 1  FROM TblPurchasePrice AS i  WHERE i.SName = S.Barcode AND i.Store = S.Store) THEN 1   ELSE 0  END AS exp,"
                End If
                Dim ime As String = "0 as imei,"
                If is_ImeiUsed = True Then
                    ime = " CASE  WHEN EXISTS (SELECT 1  FROM TblStockIMEI AS i  WHERE i.Barcode = S.Barcode AND i.Store = S.Store) THEN 1 ELSE 0  END AS imei,"
                End If
                Dim Pm As String = " LEFT JOIN TblPromotion AS P ON  P.Store = S.Store   AND P.Barcode = S.Barcode  AND date('now', 'localtime')  BETWEEN P.StartDate AND P.EndDate "
                Dim n_ As String = "SELECT " & exp & ime & "S.Barcode,S.StockName,S.Catg,S.UName,S.sUName,S.CrStd,S.SPrice1,
                        S.SPrice2, S.SPrice3,S.Su2Price1,S.Su2Price2, S.Su2Price3,S.Su3Price1, S.Su3Price2, S.Su3Price3,S.Su4Price1, S.Su4Price2,
                        S.Su4Price3,S.FSPrice1,S.FSPrice2,S.FSPrice3,S.FSu2Price1, S.FSu2Price2, IFNULL(P.DiscountP1, 0) AS D1,IFNULL(P.DiscountP2, 0) AS D2, IFNULL(P.DiscountP3, 0) AS D3,
                        S.FSu2Price3,S.FSu3Price1,S.FSu3Price2,S.FSu3Price3,S.FSu4Price1, S.FSu4Price2, S.FSu4Price3,D.u1Name, D.u2Name, 
                        D.u3Name,D.u4Name,D.u1Qty,D.u2Qty,D.u3Qty, D.u4Qty,S.SubCatg,S.BrdnName,S.Qty,S.isConsign,S.isNoStock,S.isNoTax FROM TblStock AS S
                        LEFT JOIN TblSaleUnit AS D ON S.sUName = D.sUName " & Pm & strQuery & ";"
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter(n_, con_off)
                da.Fill(ds, "A")
                dt = ds.Tables("A")
            Else
                Dim jsonObject As New JObject()
                jsonObject("RegKey") = RegKey
                jsonObject("BCode") = txtBarCode.Text
                jsonObject("LoginStore") = LoginStore
                jsonObject("is_ExpiredUsed") = is_ExpiredUsed
                jsonObject("is_ImeiUsed") = is_ImeiUsed
                Dim jsonToSend As String = jsonObject.ToString()
                Try
                    Me.Cursor = Cursors.WaitCursor
                    Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Sale/BarCode_KeyDown_2", jsonToSend)
                    Me.Cursor = Cursors.Arrow
                    If api.Success Then
                        dt = api.Table
                    Else
                        With FrmNoData
                            .data_ = "Error: " & api.Message & " (Code: " & api.ErrorCode & ")"
                            .ShowDialog()
                        End With
                        'MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                        Exit Sub
                    End If
                Catch ex As Exception
                    Me.Cursor = Cursors.Arrow
                    Exit Sub
                End Try
            End If
            FirstLoadHide(True)
            dt_TSUPrice.Rows.Clear()
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                With dt.Rows(0)
                    gImei = .Item("imei")
                    gExp = .Item("exp")
                    StkQty = .Item("Qty")
                    isCong = .Item("isConsign")
                    isNoStock = .Item("isNoStock")
                    isNoTax = .Item("isNoTax")

                    txtBcodeEnt.Text = .Item("Barcode").ToString
                    txtStName.Text = .Item("StockName").ToString
                    sl_SubCatg = .Item("SubCatg").ToString
                    sl_BrdnName = .Item("BrdnName").ToString
                    StockCur_Std = .Item("CrStd")
                    sU1Qty = ChangeNumber(.Item("u1Qty").ToString)
                    sU2Qty = ChangeNumber(.Item("u2Qty").ToString)
                    'txtU2QtyChk.Text = sU2Qty
                    sU3Qty = ChangeNumber(.Item("u3Qty").ToString)
                    sU4Qty = ChangeNumber(.Item("u4Qty").ToString)

                    Dim SuQty As String = sU1Qty & "¢" & sU2Qty & "¢" & sU3Qty & "¢" & sU4Qty
                    lblu1 = .Item("u1Name").ToString
                    lblu2 = .Item("u2Name").ToString
                    lblu3 = .Item("u3Name").ToString
                    lblu4 = .Item("u4Name").ToString
                    Dim SuList As String = lblu1 & "¢" & lblu2 & "¢" & lblu3 & "¢" & lblu4

                    lblAdd.Visible = True
                    If lblu1 <> "" Then
                        If StockCur_Std = 1 And Std_Currency <> "" Then
                            dt_TSUPrice.Rows.Add(New Object() {lblu1, "လက်လီ", 1, ChangeNumber(.Item("D1").ToString), .Item("FSPrice1") * Currency_Rate, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 1, SuList, .Item("sUName")})
                            dt_TSUPrice.Rows.Add(New Object() {lblu1, "လက်ကား ၁", 1, ChangeNumber(.Item("D2").ToString), .Item("FSPrice2") * Currency_Rate, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 1, SuList, .Item("sUName")})
                            dt_TSUPrice.Rows.Add(New Object() {lblu1, "လက်ကား ၂", 1, ChangeNumber(.Item("D3").ToString), .Item("FSPrice3") * Currency_Rate, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 1, SuList, .Item("sUName")})
                            dt_TSUPrice.Rows.Add(New Object() {lblu1, "လက်ဆောင်", 1, 0, 0, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 1, SuList, .Item("sUName")})
                        Else
                            dt_TSUPrice.Rows.Add(New Object() {lblu1, "လက်လီ", 0, ChangeNumber(.Item("D1").ToString), .Item("SPrice1"), SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 1, SuList, .Item("sUName")})
                            dt_TSUPrice.Rows.Add(New Object() {lblu1, "လက်ကား ၁", 0, ChangeNumber(.Item("D2").ToString), .Item("SPrice2"), SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 1, SuList, .Item("sUName")})
                            dt_TSUPrice.Rows.Add(New Object() {lblu1, "လက်ကား ၂", 0, ChangeNumber(.Item("D3").ToString), .Item("SPrice3"), SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 1, SuList, .Item("sUName")})
                            dt_TSUPrice.Rows.Add(New Object() {lblu1, "လက်ဆောင်", 0, 0, 0, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 1, SuList, .Item("sUName")})
                        End If
                    End If
                    If lblu2 <> "" Then
                        If StockCur_Std = 1 And Std_Currency <> "" Then
                            dt_TSUPrice.Rows.Add(New Object() {lblu2, "လက်လီ", 1, ChangeNumber(.Item("D1").ToString), .Item("FSu2Price1") * Currency_Rate, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 2, SuList, .Item("sUName")})
                            dt_TSUPrice.Rows.Add(New Object() {lblu2, "လက်ကား ၁", 1, ChangeNumber(.Item("D2").ToString), .Item("FSu2Price2") * Currency_Rate, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 2, SuList, .Item("sUName")})
                            dt_TSUPrice.Rows.Add(New Object() {lblu2, "လက်ကား ၂", 1, ChangeNumber(.Item("D3").ToString), .Item("FSu2Price3") * Currency_Rate, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 2, SuList, .Item("sUName")})
                            dt_TSUPrice.Rows.Add(New Object() {lblu2, "လက်ဆောင်", 1, 0, 0, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 2, SuList, .Item("sUName")})
                        Else
                            dt_TSUPrice.Rows.Add(New Object() {lblu2, "လက်လီ", 0, ChangeNumber(.Item("D1").ToString), .Item("Su2Price1"), SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 2, SuList, .Item("sUName")})
                            dt_TSUPrice.Rows.Add(New Object() {lblu2, "လက်ကား ၁", 0, ChangeNumber(.Item("D2").ToString), .Item("Su2Price2"), SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 2, SuList, .Item("sUName")})
                            dt_TSUPrice.Rows.Add(New Object() {lblu2, "လက်ကား ၂", 0, ChangeNumber(.Item("D3").ToString), .Item("Su2Price3"), SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 2, SuList, .Item("sUName")})
                            dt_TSUPrice.Rows.Add(New Object() {lblu2, "လက်ဆောင်", 0, 0, 0, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 2, SuList, .Item("sUName")})
                        End If
                    End If
                    If lblu3 <> "" Then
                        If StockCur_Std = 1 And Std_Currency <> "" Then
                            dt_TSUPrice.Rows.Add(New Object() {lblu3, "လက်လီ", 1, ChangeNumber(.Item("D1").ToString), .Item("FSu3Price1") * Currency_Rate, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 3, SuList, .Item("sUName")})
                            dt_TSUPrice.Rows.Add(New Object() {lblu3, "လက်ကား ၁", 1, ChangeNumber(.Item("D2").ToString), .Item("FSu3Price2") * Currency_Rate, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 3, SuList, .Item("sUName")})
                            dt_TSUPrice.Rows.Add(New Object() {lblu3, "လက်ကား ၂", 1, ChangeNumber(.Item("D3").ToString), .Item("FSu3Price3") * Currency_Rate, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 3, SuList, .Item("sUName")})
                            dt_TSUPrice.Rows.Add(New Object() {lblu3, "လက်ဆောင်", 1, 0, 0, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 3, SuList, .Item("sUName")})
                        Else
                            dt_TSUPrice.Rows.Add(New Object() {lblu3, "လက်လီ", 0, ChangeNumber(.Item("D1").ToString), .Item("Su3Price1"), SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 3, SuList, .Item("sUName")})
                            dt_TSUPrice.Rows.Add(New Object() {lblu3, "လက်ကား ၁", 0, ChangeNumber(.Item("D2").ToString), .Item("Su3Price2"), SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 3, SuList, .Item("sUName")})
                            dt_TSUPrice.Rows.Add(New Object() {lblu3, "လက်ကား ၂", 0, ChangeNumber(.Item("D3").ToString), .Item("Su3Price3"), SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 3, SuList, .Item("sUName")})
                            dt_TSUPrice.Rows.Add(New Object() {lblu3, "လက်ဆောင်", 0, 0, 0, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 3, SuList, .Item("sUName")})
                        End If
                    End If
                    If lblu4 <> "" Then
                        If StockCur_Std = 1 And Std_Currency <> "" Then
                            dt_TSUPrice.Rows.Add(New Object() {lblu4, "လက်လီ", 1, ChangeNumber(.Item("D1").ToString), .Item("FSu4Price1") * Currency_Rate, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 4, SuList, .Item("sUName")})
                            dt_TSUPrice.Rows.Add(New Object() {lblu4, "လက်ကား ၁", 1, ChangeNumber(.Item("D2").ToString), .Item("FSu4Price2") * Currency_Rate, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 4, SuList, .Item("sUName")})
                            dt_TSUPrice.Rows.Add(New Object() {lblu4, "လက်ကား ၂", 1, ChangeNumber(.Item("D3").ToString), .Item("FSu4Price3") * Currency_Rate, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 4, SuList, .Item("sUName")})
                            dt_TSUPrice.Rows.Add(New Object() {lblu4, "လက်ဆောင်", 1, 0, 0, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 4, SuList, .Item("sUName")})
                        Else
                            dt_TSUPrice.Rows.Add(New Object() {lblu4, "လက်လီ", 0, ChangeNumber(.Item("D1").ToString), .Item("Su4Price1"), SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 4, SuList, .Item("sUName")})
                            dt_TSUPrice.Rows.Add(New Object() {lblu4, "လက်ကား ၁", 0, ChangeNumber(.Item("D2").ToString), .Item("Su4Price2"), SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 4, SuList, .Item("sUName")})
                            dt_TSUPrice.Rows.Add(New Object() {lblu4, "လက်ကား ၂", 0, ChangeNumber(.Item("D3").ToString), .Item("Su4Price3"), SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 4, SuList, .Item("sUName")})
                            dt_TSUPrice.Rows.Add(New Object() {lblu4, "လက်ဆောင်", 0, 0, 0, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 4, SuList, .Item("sUName")})
                        End If
                    End If
                    If chk_SaleFoc.Checked Then
                        Q_Sp = .Item("SPrice1")
                        Dis_ = 0
                        If StockCur_Std = 1 Then
                            If Std_Currency <> "" Then
                                Q_Sp = .Item("FSPrice1") * Currency_Rate
                            End If
                        End If
                    Else
                        Dim SaleType As String = SelectSaleType()
                        Select Case SaleType'Cbo_SType.Text
                            Case "လက်လီ"
                                Q_Sp = .Item("SPrice1")
                                Dis_ = ChangeNumber(.Item("D1").ToString)
                                If StockCur_Std = 1 Then
                                    If Std_Currency <> "" Then
                                        Q_Sp = .Item("FSPrice1") * Currency_Rate
                                    End If
                                End If
                            Case "လက်ကား ၁"
                                Q_Sp = .Item("SPrice2")
                                Dis_ = ChangeNumber(.Item("D2").ToString)
                                If StockCur_Std = 1 Then
                                    If Std_Currency <> "" Then
                                        Q_Sp = .Item("FSPrice2") * Currency_Rate
                                    End If
                                End If
                            Case "လက်ကား ၂"
                                Q_Sp = .Item("SPrice3")
                                Dis_ = ChangeNumber(.Item("D3").ToString)
                                If StockCur_Std = 1 Then
                                    If Std_Currency <> "" Then
                                        Q_Sp = .Item("FSPrice3") * Currency_Rate
                                    End If
                                End If
                        End Select
                    End If
                End With
            Else
                lblAdd.Visible = False
                txtBcodeEnt.Text = ""
                'CkDownToSqLite()
                With FrmNoData
                    .data_ = "စာရင်းသွင်းထားခြင်းမရှိပါ။"
                    .ShowDialog()
                End With
                'MsgBox("စာရင်းသွင်းထားခြင်းမရှိပါ။")
                txtBarCode.Focus()
                Exit Sub
            End If
            cboExpDate.DataSource = Nothing
            'If (gExp > 0 Or gImei > 0) Then 'Canonical V2 tracking selection
            If gImei > 0 Then
                '    If Exp_Select() Then
                '        Exit Sub
                '    End If
                'Else
                lbl1Unit.Text = lblu1
                txtGTotal.Text = "0"
                _currentPromotionDiscountRate = CDec(Dis_)
                SetSaleDiscountTextV2(CDec(Dis_), False)
                tx_Price.Text = Q_Sp ' ပထမ unit လက်လီဈေး
                txtoPrice.Text = Q_Sp

                Dim d As Boolean = Imei_Select()
                If Not d Then
                    Exit Sub
                Else
                    SaledUnitQty = 1
                    SaledUnitPosition = 1
                    SaledUnitName = lblu1
                    txtQty.Text = SaledUnitQty
                    lbl1Unit.Text = SaledUnitName
                    txtQty.Text = "1"
                End If
                Exit Sub
            End If
            'End If

            lbl1Unit.Text = lblu1
            With FrmSetSaleQty
                .txtU1.Text = lblu1
                .txtU2.Text = lblu2
                .txtU3.Text = lblu3
                .txtU4.Text = lblu4

                .SaleU1 = sU1Qty
                .SaleU2 = sU2Qty
                .SaleU3 = sU3Qty
                .SaleU4 = sU4Qty
            End With
            txtQty.Text = "0"

            txtQty.Enabled = chk_EditItem.Checked
            If chk_EditItem.Checked Then
                tx_Price.ReadOnly = False
            Else
                tx_Price.ReadOnly = True
            End If

            _currentPromotionDiscountRate = CDec(Dis_)
            SetSaleDiscountTextV2(CDec(Dis_), False)
            tx_Price.Text = Q_Sp ' ပထမ unit လက်လီဈေး
            txtoPrice.Text = Q_Sp

            SaledUnitQty = 0
            SaledUnitPosition = 1
            SaledUnitName = lblu1
            If sU2Qty > 0 Then
                txtQty.Enabled = True
                FrmSetSaleQty.txtQty.Text = ""
                FrmSetSaleQty.ShowDialog()
                txtQty.Text = SaledUnitQty
                lbl1Unit.Text = SaledUnitName
            End If
            With FrmSetSaleQty
                If lblu2 <> "" Then
                    .txtU2.Visible = True
                Else
                    .txtU2.Visible = False
                End If

                If lblu3 <> "" Then
                    .txtU3.Visible = True
                Else
                    .txtU3.Visible = False
                End If
            End With
            If txtQty.Enabled = False And sU2Qty = 0 And gExp = 0 And gImei = 0 Then
                txtQty.Text = "1"
                If txtBcodeEnt.Text <> "" And txtBarCode.Text <> "" Then AddToSell()
                Exit Sub
            End If
            'End Direct Sell
            If txtQty.Enabled = False Then 'sU2Qty = 0 And
                txtQty.Text = "1"
                txtQty.Enabled = True
                'Set imei
                If cboExpDate.Items.Count > 0 Then
                    Dim isDropDown_ As Boolean = False
                    Try
                        cboExpDate.Focus()
                        cboExpDate.DroppedDown = True
                        isDropDown_ = True
                    Catch ex As Exception

                    End Try
                End If
                'End imei
                If txtQty.Enabled = True Then
                    txtQty.Focus()
                    txtQty.SelectAll()
                    Exit Sub
                End If
            Else
                If txtQty.Enabled = True Then 'sU2Qty = 0 And
                    txtQty.Text = "1"
                    'lblUShow.Text = lblu1
                    txtQty.Focus()
                    txtQty.SelectAll()
                    Exit Sub
                End If
            End If

            If tx_Price.ReadOnly = False Then
                tx_Price.Focus()
                tx_Price.SelectAll()
            ElseIf txtItDiscount.Enabled Then
                txtItDiscount.Focus()
                txtItDiscount.SelectAll()
            Else
                If txtBcodeEnt.Text <> "" And txtBarCode.Text <> "" Then AddToSell()
            End If

        Catch ex As Exception
            lblAdd.Visible = False
            With FrmNoData
                .data_ = "message: " & ex.Message
                .ShowDialog()
            End With
            'MsgBox("message: " & ex.Message)
        End Try
    End Sub
    Private Sub txtBarCode_MouseDown(sender As Object, e As KeyEventArgs) Handles txtBarCode.KeyDown
        Select Case e.KeyData
            Case Keys.Down

                If Panel3.Visible = True And DataGridView2.RowCount > 0 Then
                    DataGridView2.Focus()
                    DataGridView2.Rows(0).Selected = True
                End If

            Case Keys.F12
                With frmFindStockNew
                    .StName = LoginStore
                    .ShowDialog()
                    txtBarCode.Text = .SelectBCode
                    tx_Barcode.Text = .SelectBCode
                End With

            Case Keys.F3
                Action_Sale(Keys.F3)
            Case Keys.F2
                Action_Sale(Keys.F2)
            Case Keys.F1
                Action_Sale(Keys.F1)
            Case Keys.F6
                If is_Delivery Then Action_Sale(Keys.F6)
            Case Keys.F7
                Action_Sale(Keys.F7)
            Case Keys.Enter
                'If LoginStore = "" Then
                '    MsgBox("Select Store!")
                '    Exit Sub
                'End If
                Panel3.Visible = False
                BCodeKeyDown()

            Case Keys.F8
                Action_Sale(Keys.F8)
            Case Keys.F9
                Action_Sale(Keys.F9)
            'Case Keys.F11
            '    FrmSaleDiscount.ShowDialog()

            Case Keys.F10
                Action_Sale(Keys.F10)
            Case Keys.F5
                If chk_EditItem.Checked = False Then
                    chk_EditItem.Checked = True
                Else
                    chk_EditItem.Checked = False
                End If
            Case Keys.F4
                FrmSetServices.DGV_SubSrv.Rows.Clear()
                FrmSetServices.ShowDialog()
        End Select

    End Sub
    Public Sub getServiceItem(ByVal itm As String, ByVal qty As String, ByVal r_ As String, ByVal AName As String)
        Me.Cursor = Cursors.WaitCursor
        Try
            Dim q_ As Integer = 0
            Dim imei_ As String = ""
            If itm <> "" Then
                With FrmViewServiceItem
                    .SaleDgv.Rows.Clear()
                    .lblAccept.Text = AName
                    Dim Qty_() As String = qty.Split("§")
                    Dim IMEI() As String = itm.Split("§")
                    Dim rmk() As String = r_.Split("§")
                    If IMEI.Count > 0 Then
                        For j As Integer = 0 To IMEI.Count - 2
                            If IMEI(j).ToString <> "" Then
                                .SaleDgv.Rows.Add()
                                .SaleDgv.Rows(j).Cells(0).Value = j + 1
                                .SaleDgv.Rows(j).Cells(1).Value = IMEI(j).ToString
                                .SaleDgv.Rows(j).Cells(2).Value = Qty_(j).ToString
                                .SaleDgv.Rows(j).Cells(3).Value = rmk(j).ToString
                            End If
                        Next
                    End If
                    .ShowDialog()
                End With
            Else
                With FrmNoData
                    .data_ = "Service ပစ္စည်းမရှိပါ"
                    .ShowDialog()
                End With
                'MsgBox("Service ပစ္စည်းမရှိပါ")
                Exit Sub
            End If

        Catch ex As Exception
            With FrmNoData
                .data_ = ex.Message
                .ShowDialog()
            End With
            'MsgBox(ex.Message)
        End Try
        Me.Cursor = Cursors.Arrow
    End Sub
    Private Sub FirstLoadHide(ByVal v As Boolean)
        'lblItDiscount.Visible = is_SaleInDis
        'If v And is_SaleInDis Then
        '    txtItDiscount.Visible = True
        '    ChkDisPercent.Visible = True
        'Else
        '    txtItDiscount.Visible = False
        '    ChkDisPercent.Visible = False
        'End If
        'If is_ExpiredUsed = False And is_ImeiUsed = False Then
        '    lblExpOrImei.Visible = False
        '    lbl_ExpOrImei.Visible = False
        '    cboExpDate.Visible = False
        'Else
        '    lblExpOrImei.Visible = True
        '    lbl_ExpOrImei.Visible = True
        '    cboExpDate.Visible = v
        'End If

        'cboSlaeType.Visible = v
        'txtPrice.Visible = v

        'txtGTotal.Visible = v

        'If is_SaleFocUsed Then
        '    chkSaleFoc.Visible = v
        '    chk_SaleFoc.Visible = v
        'Else
        '    chkSaleFoc.Visible = False
        '    chk_SaleFoc.Visible = False
        'End If

        'txtQty.Visible = v
        'lbl1Unit.Visible = v
        'lbl_Unit2.Visible = v
        'lbl_2Unit.Visible = v
        'lblUnit3.Visible = v
        'lbl3Unit.Visible = v

        'lblUnit4.Visible = False
        'lbl4Unit.Visible = False

    End Sub
    Private Sub OrgLocation()
        cboExpDate.Visible = True
        lblExpireDate.Visible = cboExpDate.Visible
        'lbl_ExpOrImei.Visible = True

        'lblSlaeType.Location = New Point(43, 217)
        'cboSlaeType.Location = New Point(149, 215)

        'lblPrice.Location = New Point(43, 270)
        'txtPrice.Location = New Point(149, 269)

        'If txtItDiscount.Visible = True Then
        '    lblItDiscount.Location = New Point(43, 316)
        '    txtItDiscount.Location = New Point(149, 315)
        '    ChkDisPercent.Location = New Point(330, 314)

        '    lblGTotal.Location = New Point(43, 362)
        '    txtGTotal.Location = New Point(149, 361)
        '    chkSaleFoc.Location = New Point(330, 360)
        'Else
        '    lblGTotal.Location = New Point(43, 316)
        '    txtGTotal.Location = New Point(149, 315)
        '    chkSaleFoc.Location = New Point(330, 314)
        'End If
    End Sub
    Private Sub NewLocation()
        'lbl_ExpOrImei.Visible = False
        cboExpDate.Visible = False
        lblExpireDate.Visible = cboExpDate.Visible
        'lblSlaeType.Location = New Point(43, 164) '  lbl_ExpOrImei.Location
        'cboSlaeType.Location = New Point(149, 161) ' cboExpDate.Location

        'lblPrice.Location = New Point(43, 217) '  lblSlaeType.Location
        'txtPrice.Location = New Point(149, 215) '  cboSlaeType.Location

        If txtItDiscount.Visible = True Then
            'lblItDiscount.Location = New Point(43, 270) '  lblPrice.Location
            'txtItDiscount.Location = New Point(149, 269) '  txtPrice.Location
            'ChkDisPercent.Location = New Point(330, 268) '  txtPrice.Location

            'lblGTotal.Location = New Point(43, 316) ' lblItDiscount.Location
            'txtGTotal.Location = New Point(149, 315) ' txtItDiscount.Location
            'chkSaleFoc.Location = New Point(330, 314) ' txtItDiscount.Location
        Else
            txtItDiscount.Visible = False
            ChkDisPercent.Visible = False
            'lblGTotal.Location = New Point(43, 270) ' lblPrice.Location
            'txtGTotal.Location = New Point(149, 269) '  txtPrice.Location
            'chkSaleFoc.Location = New Point(330, 268) '  txtPrice.Location
        End If
    End Sub
    Public Sub CtrlAdd()
        'Cbo_SType = Me.cboSlaeType
        tx_Total = Me.txtTotal
        tx_ExpDate = Me.txtExpDate
        tx_ExpQty = Me.txtExpQty
        chk_EditItem = Me.chkEditItem
        SDgv = Me.SaleDgv
        'lbl_ExpOrImei = Me.lblExpOrImei
        tx_Price = Me.txtPrice
        'lbl_CustomerName = Me.lblCustomerName
        lbl_Qty = Me.lblTotalQty
        'Btn_New = Me.BtnNew
        tx_Barcode = Me.txtBarCode
        'lbl_SalerName = Me.lblSalerName
        'lbl_Unit2 = Me.lblUnit2
        'lbl_2Unit = Me.lbl2Unit
        chk_SaleFoc = Me.chkSaleFoc
        If SDgv Is Nothing Then Exit Sub   ' 🔒 safety

        'RemoveHandler Cbo_SType.TextChanged, AddressOf cboSlaeType_TabIndexChanged
        'RemoveHandler Cbo_SType.DropDownClosed, AddressOf cboSlaeType_DropDownClosed
        RemoveHandler tx_Price.KeyDown, AddressOf txtPrice_KeyDown
        RemoveHandler chk_EditItem.CheckedChanged, AddressOf chkEditItem_CheckedChanged
        RemoveHandler SDgv.CellClick, AddressOf SaleDgv_CellDoubleClick
        'RemoveHandler lbl_Unit2.KeyDown, AddressOf lblUnit2_KeyDown

        'AddHandler Cbo_SType.TextChanged, AddressOf cboSlaeType_TabIndexChanged
        'AddHandler Cbo_SType.DropDownClosed, AddressOf cboSlaeType_DropDownClosed
        AddHandler tx_Price.KeyDown, AddressOf txtPrice_KeyDown
        AddHandler chk_EditItem.CheckedChanged, AddressOf chkEditItem_CheckedChanged
        AddHandler SDgv.CellClick, AddressOf SaleDgv_CellDoubleClick
        'AddHandler lbl_Unit2.KeyDown, AddressOf lblUnit2_KeyDown

        RemoveHandler tx_Price.MouseClick, AddressOf txtPrice_MouseClick
        AddHandler tx_Price.MouseClick, AddressOf txtPrice_MouseClick

    End Sub
    'Private Sub cboSlaeType_DropDownClosed() 'sender As Object, e As EventArgs) ' Handles cboSlaeType.DropDownClosed
    '    '        If tx_Price.Enabled = True Then
    '    If tx_Price.ReadOnly = False Then
    '        tx_Price.Focus()
    '        tx_Price.SelectAll()
    '    ElseIf txtItDiscount.Enabled = True Then
    '        txtItDiscount.Focus()
    '        txtItDiscount.SelectAll()
    '    Else
    '        If txtBcodeEnt.Text <> "" And txtBcodeEnt.Text <> "" Then AddToSell()
    '    End If
    'End Sub
    'Private Sub cboSlaeType_TabIndexChanged(sender As Object, e As EventArgs) 'Handles cboSlaeType.TabIndexChanged
    '    'If UCSaleOut.isFocSale Then
    '    If chk_SaleFoc.Checked Then
    '        tx_Price.Text = 0
    '    Else
    '        getSPrice(SelectSaleType()) 'Cbo_SType.Text)
    '    End If
    'End Sub
    Private Sub UCSale_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(SaleDgv)
        DesignDGV(DataGridView2)
    End Sub
    Public Sub Action_Sale(ByVal k As Keys)

        Select Case k
            'Case Keys.F1
            '    If dt_Src.Rows.Count = 0 Then
            '        With FrmNoData
            '            .data_ = "စာရင်းသွင်းရန် Data မရှိပါ"
            '            .ShowDialog()
            '        End With
            '        Exit Sub
            '    End If
            '    With FrmYesNoDiaglo
            '        .lblStatus.Text = "အရောင်းစာရင်းသွင်းမည်, Without Print Press(Yes)"
            '        If .isYes Then
            '            Dim CashTp As String = "CASH"
            '            SaveToPurchase(False, CashTp, "", "", Sale_NetTotal_, 0, 0)
            '        End If
            '    End With

            Case Keys.F1
                If dt_Src.Rows.Count = 0 Then
                    With FrmNoData
                        .data_ = "စာရင်းသွင်းရန် Data မရှိပါ"
                        .ShowDialog()
                    End With
                    Exit Sub
                End If
                Dim v_Change As String = ""
                Dim V_Cash As String = ""
                Dim SP_Chk As Boolean = False
                'With FrmYesNoDiaglo
                '    .lblStatus.Text = "အရောင်းစာရင်းသွင်းမည်, With Print Press(Yes)"
                '    .ShowDialog()
                '    If .isYes Then
                Dim isPrint As Boolean
                Dim CashTp As String = "CASH"
                'If x_VrInChange = True Then
                With FrmSaleVrChangeTax
                    .txtSubTotal.Text = Sale_SubTotal_
                    .txtTotal.Text = Sale_NetTotal_
                    .txtCash.Text = Sale_NetTotal_
                    .ShowDialog()
                    v_Change = Tpc(ChangeNumber(.txtChange.Text))
                    V_Cash = Tpc(ChangeNumber(.txtCash.Text))
                    isPrint = .chkPrint.Checked
                    If .SaleDone = False Then Exit Sub
                    SP_Chk = True
                End With
                'End If
                _saleV2Payments = Nothing
                SaveToPurchase(isPrint, CashTp, v_Change, V_Cash, Sale_NetTotal_, 0, 0)

            Case Keys.F2 'Cash / Bank Split
                If dt_Src.Rows.Count = 0 Then
                    With FrmNoData
                        .data_ = "စာရင်းသွင်းရန် Data မရှိပါ"
                        .ShowDialog()
                    End With
                    Exit Sub
                End If

                Dim grandTotal As Decimal = Convert.ToDecimal(Sale_NetTotal_)

                Using paymentForm As New FrmSalePaymentSplit(grandTotal, False)
                    If paymentForm.ShowDialog(Me.FindForm()) <> DialogResult.OK Then Exit Sub

                    _saleV2Payments =
                        New List(Of SaleV2PaymentData)(paymentForm.Payments)

                    Dim cashTotal As Decimal =
                        _saleV2Payments.
                            Where(Function(x) String.Equals(x.PaymentType, "CASH", StringComparison.OrdinalIgnoreCase)).
                            Sum(Function(x) x.Amount)

                    Dim bankTotal As Decimal =
                        _saleV2Payments.
                            Where(Function(x) String.Equals(x.PaymentType, "BANK", StringComparison.OrdinalIgnoreCase)).
                            Sum(Function(x) x.Amount)

                    'Temporary legacy compatibility.
                    'V2 keeps every payment row exactly in SalePaymentV2.
                    Dim legacyBankName As String = "CASH"
                    Dim firstBank As SaleV2PaymentData =
                        _saleV2Payments.
                            FirstOrDefault(Function(x) String.Equals(x.PaymentType, "BANK", StringComparison.OrdinalIgnoreCase))

                    If firstBank IsNot Nothing Then
                        legacyBankName = firstBank.PaymentAccountName
                    End If

                    Dim vCash As String = Tpc(Convert.ToDouble(cashTotal + bankTotal))
                    Dim vChange As String = Tpc(Convert.ToDouble((cashTotal + bankTotal) - grandTotal))

                    SaveToPurchase(
                        paymentForm.PrintVoucher,
                        legacyBankName,
                        vChange,
                        vCash,
                        Convert.ToDouble(cashTotal),
                        Convert.ToDouble(bankTotal),
                        0)
                End Using

            Case Keys.F3
                If dt_Src.Rows.Count = 0 Then
                    With FrmNoData
                        .data_ = "စာရင်းသွင်းရန် Data မရှိပါ"
                        .ShowDialog()
                    End With
                    Exit Sub
                End If
                Dim v_Change As String = ""
                Dim V_Cash As String = ""
                Dim SP_Chk As Boolean = False
                With FrmYesNoDiaglo
                    .lblStatus.Text = "အရောင်းစာရင်းသွင်းမည်, With Print Press(Yes)"
                    .ShowDialog()
                    If .isYes Then
                        Dim CashTp As String = "CASH"
                        If x_VrInChange = True Then
                            With FrmSaleVrChangeTax
                                .txtTotal.Text = Sale_NetTotal_
                                .txtCash.Text = Sale_NetTotal_ ' tx_Total.Text
                                .ShowDialog()
                                v_Change = Tpc(ChangeNumber(.txtChange.Text))
                                V_Cash = Tpc(ChangeNumber(.txtCash.Text))
                                If .SaleDone = False Then Exit Sub
                                SP_Chk = True
                            End With
                        End If
                        _saleV2Payments = Nothing
                        SaveToPurchase(False, CashTp, v_Change, V_Cash, Sale_NetTotal_, 0, 0)
                    End If
                End With

                'Dim d2 As Integer = MessageBox.Show("အရောင်းစာရင်းသွင်းမည်, With Print Press(Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                'If d2 = 6 Then
                '    Dim CashTp As String = "CASH"
                '    If x_VrInChange = True Then
                '        With FrmSaleVrChangeTax
                '            .txtTotal.Text = Sale_NetTotal_
                '            '                            FOC နဲ့ Tax ကိုထည့်ထားတယ်
                '            'vou နဲ့ refund  ပိုင်းပြင်ရမယ်
                '            'Sale မှာ total amountပြောင်ထား - error က ဒီဟတွေ
                '            .txtCash.Text = Sale_NetTotal_ ' tx_Total.Text
                '            .ShowDialog()
                '            v_Change = Tpc(ChangeNumber(.txtChange.Text))
                '            V_Cash = Tpc(ChangeNumber(.txtCash.Text))
                '            If .SaleDone = False Then Exit Sub
                '            SP_Chk = True
                '        End With
                '    End If
                '    '  Dim ch_ As Double = ChangeNumber(tx_Total.Text)
                '    SaveToPurchase(False, CashTp, v_Change, V_Cash, Sale_NetTotal_, 0, 0)
                'End If

            Case Keys.F4
                FrmSetServices.DGV_SubSrv.Rows.Clear()
                FrmSetServices.ShowDialog()

            Case Keys.F6
                'Started-offline rule: Cash Sale only.
                'IMPORTANT: this guard is only at COD entry. If COD was selected while ONLINE
                'and network fails later during final POST, SaleV2Submitter must still queue it.
                If Intr_Condi = False Then
                    With FrmNoData
                        .data_ = "Offline mode တွင် CASH Sale သာ ရောင်းနိုင်ပါသည်။ COD Sale မရပါ။"
                        .ShowDialog()
                    End With
                    Exit Sub
                End If

                If is_Delivery = False Then
                    With FrmNoData
                        .data_ = "Deli Setting ပိတ်ထားသည်။"
                        .ShowDialog()
                    End With
                    Exit Sub
                End If

                DeliSale()

            Case Keys.F7
                If dt_Src.Rows.Count = 0 Then
                    With FrmNoData
                        .data_ = "စာရင်းသွင်းရန် Data မရှိပါ"
                        .ShowDialog()
                    End With
                    Exit Sub
                End If

                'Started-offline rule: do not enter Customer/Credit/Split flow.
                'If this flow was entered while ONLINE and the network fails later at final save,
                'the existing SaleV2 network-failure fallback remains allowed.
                If Intr_Condi = False Then
                    With FrmNoData
                        .data_ = "Offline mode တွင် CASH Sale သာ ရောင်းနိုင်ပါသည်။ Customer Credit Sale မရပါ။"
                        .ShowDialog()
                    End With
                    Exit Sub
                End If

                If RegKey.Equals("mPosReg7766", StringComparison.OrdinalIgnoreCase) Then

                    Dim grandTotal As Decimal =
                        Convert.ToDecimal(Sale_NetTotal_)

                    Using paymentForm As New FrmSalePaymentSplit(
                        grandTotal,
                        True)

                        If paymentForm.ShowDialog(Me.FindForm()) <>
                           DialogResult.OK Then
                            Exit Sub
                        End If

                        CustID = paymentForm.CustomerId
                        CustName = paymentForm.CustomerName

                        _saleV2Payments =
                            New List(Of SaleV2PaymentData)(
                                paymentForm.Payments)

                        Dim cashTotal As Decimal =
                            _saleV2Payments.
                                Where(Function(x) String.Equals(
                                    x.PaymentType,
                                    "CASH",
                                    StringComparison.OrdinalIgnoreCase)).
                                Sum(Function(x) x.Amount)

                        Dim bankTotal As Decimal = _saleV2Payments.Where(Function(x) String.Equals(x.PaymentType, "BANK",
                                    StringComparison.OrdinalIgnoreCase)).
                                Sum(Function(x) x.Amount)

                        Dim creditTotal As Decimal = Math.Round(grandTotal - cashTotal - bankTotal, 4)

                        Dim legacyBankName As String = "CASH"

                        Dim firstBank As SaleV2PaymentData =
                            _saleV2Payments.
                                FirstOrDefault(Function(x) String.Equals(x.PaymentType, "BANK", StringComparison.OrdinalIgnoreCase))

                        If firstBank IsNot Nothing Then
                            legacyBankName = firstBank.PaymentAccountName
                        End If
                        Dim vCash As String = Tpc(Convert.ToDouble(cashTotal + bankTotal))
                        Dim vChange As String = Tpc(0)
                        SaveToPurchase(
                            paymentForm.PrintVoucher,
                            legacyBankName,
                            vChange,
                            vCash,
                            Convert.ToDouble(cashTotal),
                            Convert.ToDouble(bankTotal),
                            Convert.ToDouble(creditTotal))
                    End Using

                Else
                    CustSale()
                End If
                'If dt_Src.Rows.Count = 0 Then
                '    With FrmNoData
                '        .data_ = "စာရင်းသွင်းရန် Data မရှိပါ"
                '        .ShowDialog()
                '    End With
                '    Exit Sub
                'End If
                'CustSale()

            Case Keys.F8
                If dt_Src.Rows.Count = 0 Then
                    With FrmNoData
                        .data_ = "စာရင်းသွင်းရန် Data မရှိပါ"
                        .ShowDialog()
                    End With
                    Exit Sub
                End If
                If Intr_Condi = True Then
                    Dim CName As String = ""
                    With FrmYesNoDiaglo
                        .lblStatus.Text = "ဖေါက်သည်အမည် ထည့်မည်။"
                        .ShowDialog()
                        If .isYes Then
                            With FrmSaleSdraftCName
                                .ShowDialog()
                                CName = .txtSearch.Text
                            End With
                        End If
                    End With
                    SaveDraft(CName, 0, ChangeNumber(CustID))
                End If

            Case Keys.F9
                If dt_Src.Rows.Count = 0 Then
                    With FrmNoData
                        .data_ = "စာရင်းသွင်းရန် Data မရှိပါ"
                        .ShowDialog()
                    End With
                    Exit Sub
                End If

                If Intr_Condi = True Then
                    Dim CName As String = ""
                    CustID = 0
                    With FrmSetCustomerNameInOrder
                        .ShowDialog()
                        CustID = .C_AID
                        CName = .txtSCName.Text
                    End With
                    SaveDraft(CName, 1, CustID)
                    'If CustID <> 0 Then
                    '    Dim ds As New DataSet
                    '    Dim da As SQLiteDataAdapter
                    '    da = New SQLiteDataAdapter("Select CName From TblCProfile Where AID = '" & CustID & "' LIMIT 1", con_off)
                    '    da.Fill(ds, "E")
                    '    If ds.Tables("E").Rows.Count > 0 Then
                    '        CName = ds.Tables("E").Rows(0).Item("CName").ToString
                    '    End If
                    'Else
                    '    CustID = 0
                    '    CustName = ""
                    '    FrmCustomerList.isSelect = True
                    '    FrmCustomerList.ShowDialog()
                    '    If CustID <> 0 Then
                    '        CName = GetID_to_String_off("Select CName From TblCProfile Where AID = '" & CustID & "' LIMIT 1")
                    '    Else
                    '        With FrmNoData
                    '            .data_ = "ဝယ်သူမရွေးချယ်ထားပါ။"
                    '            .ShowDialog()
                    '        End With
                    '        Exit Sub
                    '    End If
                    'End If

                Else
                    With FrmNoData
                        .data_ = "Offline အရောင်းတွင် အော်ဒါကောက်မရပါ"
                        .ShowDialog()
                    End With
                End If

            Case Keys.F11

            Case Keys.F12
                With frmFindStockNew
                    .StName = LoginStore
                    .ShowDialog()
                    txtBarCode.Text = .SelectBCode
                    tx_Barcode.Text = .SelectBCode
                End With
        End Select
    End Sub
    Public Sub DeliSale()
        If dt_Src.Rows.Count = 0 Then
            With FrmNoData
                .data_ = "စာရင်းသွင်းရန် Data မရှိပါ"
                .ShowDialog()
            End With
            Exit Sub
        End If
        With FrmDeliSale
            CustID = 0
            '.txtVNo.Text = ""
            '.txtFoc.Text = Tp(Sale_Foc_)
            ' .txtSubTotal.Text = Tp(Sale_SubTotal_) ' FrmSaleDiscount.lblSubTotal.Text
            .txtDiscount.Text = Tp(Sale_Dis_) ' FrmSaleDiscount.txtDiscount.Text
            .txtTotal.Text = Tp(Sale_NetTotal_) ' tx_Total.Text
            '.txtTax.Text = Tp(Sale_Tax_)

            '.txtDisP.Text = "0"
            '.txtCash.Text = "0"
            .txtRemain.Text = "0"
            .txtTotalRemain.Text = "0"

            '.txtDisP.Text = "0"
            '.txtCash.Text = "0"
            .txtRemain.Text = "0"
            .ShowDialog()
        End With
    End Sub
    Private Sub txtQty_KeyDown(sender As Object, e As KeyEventArgs) Handles txtQty.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                If txtBcodeEnt.Text = "" Then
                    With FrmNoData
                        .data_ = "Barcode ထည့်ပြီး Enter နိပ်ပါ။"
                        .ShowDialog()
                    End With
                    'MsgBox("Barcode ထည့်ပြီး Enter နိပ်ပါ။")
                    txtBarCode.Focus()
                    Exit Sub
                End If

                SaledUnitQty = ChangeNumber(txtQty.Text)

                'If (gExp > 0 Or gImei > 0) Then 'Canonical V2 tracking selection
                If gExp > 0 Then
                    If Exp_Select() Then
                        Exit Sub
                    End If
                End If

                If cboExpDate.Enabled = True Then
                    Dim isDropDown_ As Boolean = False
                    Try
                        If cboExpDate.Items.Count > 0 Then
                            cboExpDate.Focus()
                            cboExpDate.DroppedDown = True
                            isDropDown_ = True
                        End If
                    Catch ex As Exception

                    End Try
                    If isDropDown_ = False Then
                        If tx_Price.ReadOnly = False Then
                            tx_Price.Focus()
                            tx_Price.SelectAll()
                        ElseIf txtItDiscount.Enabled = True Then
                            txtItDiscount.Focus()
                            txtItDiscount.SelectAll()
                        Else
                            If txtBcodeEnt.Text <> "" And txtBcodeEnt.Text <> "" Then AddToSell()
                        End If
                    End If
                ElseIf tx_Price.ReadOnly = False Then
                    tx_Price.Focus()
                    tx_Price.SelectAll()
                ElseIf txtItDiscount.Enabled = True Then
                    txtItDiscount.Focus()
                    txtItDiscount.SelectAll()
                Else
                    If txtBcodeEnt.Text <> "" And txtBcodeEnt.Text <> "" Then AddToSell()
                End If
                CalAmount()
        End Select
    End Sub
    'Private Sub SPriceAuto()
    '    If Cbo_SType.SelectedIndex = 0 Then
    '        Cbo_SType.Focus()
    '        Cbo_SType.DroppedDown = True
    '    Else
    '        If chk_SaleFoc.Checked Then
    '            tx_Price.Text = 0
    '        Else
    '            getSPrice(Cbo_SType.Text)
    '        End If
    '        cboSlaeType_DropDownClosed()
    '    End If
    'End Sub
    'Private Sub lblUnit2_KeyDown(sender As Object, e As KeyEventArgs) 'Handles lblUnit2.KeyDown
    '    Select Case e.KeyData
    '        Case Keys.Enter
    '            If txtBcodeEnt.Text = "" Then
    '                With FrmNoData
    '                    .data_ = "Barcode ထည့်ပြီး Enter နိပ်ပါ။"
    '                    .ShowDialog()
    '                End With
    '                'MsgBox("Barcode ထည့်ပြီး Enter နိပ်ပါ။")
    '                txtBarCode.Focus()
    '                Exit Sub
    '            End If
    '            'ဒီ unit ရဲ့ ဈေးကိုပြရန်
    '            'ရှေ့ qty မှာ 0 ဖြစ်နေရင် tx_Price.ReadOnly = False

    '            Try
    '                Dim prv_q1 As Double = ChangeNumber(txtQty.Text)
    '                Dim u2_qty As Double = ChangeNumber(lbl_Unit2.Text)
    '                'If u2_qty > 0 And prv_q1 = 0 Then
    '                If lbl_Unit2.Visible Then
    '                    If u2_qty > 0 Then
    '                        Dim a_ As Double = getSPriceByUnit(lbl2Unit.Text)
    '                        tx_Price.Text = a_
    '                        txtoPrice.Text = a_
    '                        '    tx_Price.ReadOnly = False
    '                        'Else
    '                        '    tx_Price.ReadOnly = True
    '                    End If
    '                    tx_Price.ReadOnly = False
    '                Else
    '                    tx_Price.ReadOnly = True
    '                End If
    '            Catch ex As Exception

    '            End Try
    '            If lblUnit3.Visible = True And lblUnit3.Enabled Then
    '                lblUnit3.Text = "0"
    '                lblUnit3.Focus()
    '                lblUnit3.SelectAll()
    '            Else
    '                Dim u2Qty As Double = ChangeNumber(txtU2QtyChk.Text)
    '                If u2Qty = 0 Then
    '                    txtU2QtyChk.Text = ""
    '                End If
    '                If cboExpDate.Enabled = True Then
    '                    Dim isDropDown_ As Boolean = False
    '                    Try
    '                        If cboExpDate.Items.Count > 0 Then
    '                            cboExpDate.Focus()
    '                            cboExpDate.DroppedDown = True
    '                            isDropDown_ = True
    '                        End If
    '                    Catch ex As Exception

    '                    End Try
    '                    If isDropDown_ = False Then
    '                        'If Cbo_SType.Enabled = True And chk_SaleFoc.Checked = False Then
    '                        '    SPriceAuto()
    '                        'Else
    '                        If tx_Price.ReadOnly = False Then
    '                            tx_Price.Focus()
    '                            tx_Price.SelectAll()
    '                        ElseIf txtItDiscount.Enabled = True Then
    '                            txtItDiscount.Focus()
    '                            txtItDiscount.SelectAll()
    '                        Else
    '                            If txtBcodeEnt.Text <> "" And txtBcodeEnt.Text <> "" Then AddToSell()
    '                        End If
    '                    End If
    '                    'ElseIf Cbo_SType.Enabled = True And chk_SaleFoc.Checked = False Then
    '                    '    SPriceAuto()
    '                ElseIf tx_Price.ReadOnly = False Then
    '                    tx_Price.Focus()
    '                    tx_Price.SelectAll()
    '                ElseIf txtItDiscount.Enabled = True Then
    '                    txtItDiscount.Focus()
    '                    txtItDiscount.SelectAll()
    '                Else
    '                    If txtBcodeEnt.Text <> "" And txtBcodeEnt.Text <> "" Then AddToSell()
    '                End If
    '            End If
    '            CalAmount()
    '    End Select
    'End Sub
    Private Function SelectSaleType() As String
        Dim rtn As String = "လက်လီ"
        Select Case Color.FromArgb(255, 102, 0)'lblSaleType1.BackColor
            Case pnSalePrice_2.BackColor
                rtn = "လက်ကား ၁"
            Case pnSalePrice_3.BackColor
                rtn = "လက်ကား ၂"
        End Select
        Return rtn
    End Function

    Private Sub SetSaleTypeBackColor()
        'lblSaleType1.BackColor = Color.White ' Color.FromArgb(26, 92, 107)
        'lblSaleType2.BackColor = Color.White '  Color.FromArgb(26, 92, 107)
        'lblSaleType3.BackColor = Color.White '  Color.FromArgb(26, 92, 107)

        'lblSaleType1.ForeColor = Color.Black
        'lblSaleType2.ForeColor = Color.Black
        'lblSaleType3.ForeColor = Color.Black

        pnSalePrice_1.BackColor = Color.FromArgb(215, 215, 215)
        pnSalePrice_2.BackColor = Color.FromArgb(215, 215, 215)
        pnSalePrice_3.BackColor = Color.FromArgb(215, 215, 215)
    End Sub
    Private Sub lblSaleType1_Click(sender As Object, e As EventArgs) Handles lblSaleType1.Click, lblSaleType2.Click, lblSaleType3.Click
        SetSaleTypeBackColor()
        Dim lbl As Label = CType(sender, Label)
        'lbl.ForeColor = Color.White
        Select Case lbl.Name
            Case "lblSaleType1"
                pnSalePrice_1.BackColor = Color.FromArgb(255, 102, 0)
            Case "lblSaleType2"
                pnSalePrice_2.BackColor = Color.FromArgb(255, 102, 0)
            Case "lblSaleType3"
                pnSalePrice_3.BackColor = Color.FromArgb(255, 102, 0)
        End Select

        If chk_SaleFoc.Checked Then
            tx_Price.Text = 0
            SetSaleTypeBackColor()
        Else
            getSPrice(SelectSaleType()) 'Cbo_SType.Text)
        End If
    End Sub
    Public Function getSPriceByUnit(ByVal lUnit As String) As Double
        Dim saleType As String = SelectSaleType()
        If lUnit <> "" And saleType <> "" Then
            Dim rows As DataRow() = dt_TSUPrice.Select(" SUnit = '" & lUnit & "' and Stype = '" & saleType & "'")
            If rows.Count > 0 Then
                Return rows(0).Item("Amt")
            End If
        End If
        Return 0
    End Function
    Public Function CheckValues(val1 As Double, val2 As Double, val3 As Double) As Boolean
        If val1 > 0 OrElse val2 > 0 OrElse val3 > 0 Then
            Return False
        Else
            Return True
        End If
    End Function
    'Private Sub lblUnit3_KeyDown(sender As Object, e As KeyEventArgs)
    '    Select Case e.KeyData
    '        Case Keys.Enter
    '            If txtBcodeEnt.Text = "" Then
    '                With FrmNoData
    '                    .data_ = "Barcode ထည့်ပြီး Enter နိပ်ပါ။"
    '                    .ShowDialog()
    '                End With
    '                'MsgBox("Barcode ထည့်ပြီး Enter နိပ်ပါ။")
    '                txtBarCode.Focus()
    '                Exit Sub
    '            End If
    '            Try
    '                Dim prv_q1 As Double = ChangeNumber(txtQty.Text)

    '                Dim u2_qty As Double = ChangeNumber(lbl_Unit2.Text)
    '                Dim u3_qty As Double = ChangeNumber(lblUnit3.Text)
    '                tx_Price.ReadOnly = CheckValues(prv_q1, u2_qty, u3_qty)
    '                'If u3_qty > 0 And prv_q1 = 0 And u2_qty = 0 Then
    '                If u3_qty > 0 Then
    '                    Dim a_ As Double = getSPriceByUnit(lbl3Unit.Text)
    '                    tx_Price.Text = a_
    '                    txtoPrice.Text = a_
    '                    '    tx_Price.ReadOnly = False
    '                    'Else
    '                    '    tx_Price.ReadOnly = True
    '                End If
    '            Catch ex As Exception

    '            End Try
    '            If lblUnit4.Visible = True And lblUnit4.Enabled Then
    '                lblUnit4.Text = "0"
    '                lblUnit4.Focus()
    '                lblUnit4.SelectAll()
    '            Else
    '                Dim u2Qty As Double = ChangeNumber(txtU2QtyChk.Text)
    '                If u2Qty = 0 Then
    '                    'If (gExp > 0 Or gImei > 0) Then
    '                    '    If (gExp > 0) Then
    '                    '        Exp_Select()
    '                    '    Else
    '                    '        Imei_Select()
    '                    '    End If
    '                    'End If
    '                    txtU2QtyChk.Text = ""
    '                End If
    '                If cboExpDate.Enabled = True Then
    '                    Dim isDropDown_ As Boolean = False
    '                    Try
    '                        If cboExpDate.Items.Count > 0 Then
    '                            cboExpDate.Focus()
    '                            cboExpDate.DroppedDown = True
    '                            isDropDown_ = True
    '                        End If
    '                    Catch ex As Exception

    '                    End Try
    '                    If isDropDown_ = False Then
    '                        'If Cbo_SType.Enabled = True And chk_SaleFoc.Checked = False Then
    '                        '    SPriceAuto()
    '                        'Else
    '                        If tx_Price.ReadOnly = False Then
    '                            tx_Price.Focus()
    '                            tx_Price.SelectAll()
    '                        ElseIf txtItDiscount.Enabled = True Then
    '                            txtItDiscount.Focus()
    '                            txtItDiscount.SelectAll()
    '                        Else
    '                            If txtBcodeEnt.Text <> "" And txtBcodeEnt.Text <> "" Then AddToSell()
    '                        End If
    '                    End If
    '                    'ElseIf Cbo_SType.Enabled = True And chk_SaleFoc.Checked = False Then
    '                    '    SPriceAuto()
    '                ElseIf tx_Price.ReadOnly = False Then
    '                    tx_Price.Focus()
    '                    tx_Price.SelectAll()
    '                ElseIf txtItDiscount.Enabled = True Then
    '                    txtItDiscount.Focus()
    '                    txtItDiscount.SelectAll()
    '                Else
    '                    If txtBcodeEnt.Text <> "" And txtBcodeEnt.Text <> "" Then AddToSell()
    '                End If
    '            End If
    '            CalAmount()
    '    End Select
    'End Sub
    'Private Sub lblUnit4_KeyDown(sender As Object, e As KeyEventArgs)
    '    Select Case e.KeyData
    '        Case Keys.Enter
    '            If txtBcodeEnt.Text = "" Then
    '                'MsgBox("Barcode ထည့်ပြီး Enter နိပ်ပါ။")
    '                With FrmNoData
    '                    .data_ = "Barcode ထည့်ပြီး Enter နိပ်ပါ။"
    '                    .ShowDialog()
    '                End With
    '                txtBarCode.Focus()
    '                Exit Sub
    '            End If
    '            Try
    '                Dim prv_q1 As Double = ChangeNumber(txtQty.Text)
    '                Dim u2_qty As Double = ChangeNumber(lbl_Unit2.Text)
    '                Dim u3_qty As Double = ChangeNumber(lblUnit3.Text)
    '                Dim u4_qty As Double = ChangeNumber(lblUnit4.Text)
    '                If u4_qty > 0 And prv_q1 = 0 And u2_qty = 0 And u3_qty = 0 Then
    '                    Dim a_ As Double = getSPriceByUnit(lbl4Unit.Text)
    '                    tx_Price.Text = a_
    '                    txtoPrice.Text = a_
    '                    tx_Price.ReadOnly = False
    '                Else
    '                    tx_Price.ReadOnly = True
    '                End If
    '            Catch ex As Exception

    '            End Try

    '            Dim u2Qty As Double = ChangeNumber(txtU2QtyChk.Text)
    '            If u2Qty = 0 Then
    '                'If (gExp > 0 Or gImei > 0) Then
    '                '    If (gExp > 0) Then
    '                '        Exp_Select()
    '                '    Else
    '                '        Imei_Select()
    '                '    End If
    '                'End If
    '                txtU2QtyChk.Text = ""
    '            End If
    '            If cboExpDate.Enabled = True Then
    '                Dim isDropDown_ As Boolean = False
    '                Try
    '                    If cboExpDate.Items.Count > 0 Then
    '                        cboExpDate.Focus()
    '                        cboExpDate.DroppedDown = True
    '                        isDropDown_ = True
    '                    End If
    '                Catch ex As Exception

    '                End Try
    '                If isDropDown_ = False Then
    '                    'If Cbo_SType.Enabled = True And chk_SaleFoc.Checked = False Then
    '                    '    SPriceAuto()
    '                    'Else
    '                    If tx_Price.ReadOnly = False Then
    '                        tx_Price.Focus()
    '                        tx_Price.SelectAll()
    '                    ElseIf txtItDiscount.Enabled = True Then
    '                        txtItDiscount.Focus()
    '                        txtItDiscount.SelectAll()
    '                    Else
    '                        If txtBcodeEnt.Text <> "" And txtBcodeEnt.Text <> "" Then AddToSell()
    '                    End If
    '                    '####
    '                End If

    '                'ElseIf Cbo_SType.Enabled = True And chk_SaleFoc.Checked = False Then
    '                '    SPriceAuto()
    '            ElseIf tx_Price.ReadOnly = False Then
    '                tx_Price.Focus()
    '                tx_Price.SelectAll()
    '            ElseIf txtItDiscount.Enabled = True Then
    '                txtItDiscount.Focus()
    '                txtItDiscount.SelectAll()
    '            Else
    '                If txtBcodeEnt.Text <> "" And txtBcodeEnt.Text <> "" Then AddToSell()
    '            End If
    '            CalAmount()
    '    End Select
    'End Sub
    Private Sub cboExpDate_DropDownClosed(sender As Object, e As EventArgs) Handles cboExpDate.DropDownClosed
        If is_ExpiredUsed = True Then
            Try
                tx_ExpDate.Text = cboExpDate.Text
                Dim rows As DataRow() = tmpDt_ExpDt.Select("[ExpDate] = '" & cboExpDate.Text & "'")
                If rows.Count > 0 Then
                    tx_ExpQty.Text = CStr(rows(0).Item("Qty"))
                Else
                    tx_ExpQty.Text = ""
                End If
            Catch ex As Exception
                tx_ExpQty.Text = ""
            End Try
        ElseIf is_ImeiUsed = True Then
            'The same UI control is reused for IMEI. Keep the shared tracking text
            'in sync so Edit/Add/validation never read a stale expiry/serial value.
            tx_ExpDate.Text = cboExpDate.Text
            tx_ExpQty.Text = ""
            If cboExpDate.Text <> "" Then
                txtQty.Text = "1"
            End If
        End If

        'If Cbo_SType.Enabled = True And chk_SaleFoc.Checked = False Then
        '    SPriceAuto()
        'Else
        If tx_Price.ReadOnly = False Then
            tx_Price.Focus()
            tx_Price.SelectAll()
        ElseIf txtItDiscount.Enabled = True Then
            txtItDiscount.Focus()
            txtItDiscount.SelectAll()
        Else
            If txtBcodeEnt.Text <> "" And txtBcodeEnt.Text <> "" Then AddToSell()
        End If
    End Sub

    'Private Async Sub Exp_Select_ForPack() 'byval isExp As Integer)
    '    Try
    '        tx_ExpDate.Text = ""
    '        tx_ExpQty.Text = ""
    '        cboExpDate.DataSource = Nothing
    '        Dim dt As DataTable
    '        If Intr_Condi = False Then
    '            'Dim MyNew As String = "SELECT  COALESCE(strftime('%d/%m/%Y', S.ExpDate), '') AS expDate,SUM(S.Qty) AS Qty," &
    '            Dim MyNew As String = "SELECT  COALESCE(strftime('%Y-%m-%Y', S.ExpDate), '') AS expDate,SUM(S.Qty) AS Qty," &
    '            "MAX(D.sUName) AS sUName,'' AS uSaleUnit FROM TblPurchasePrice AS S LEFT JOIN TblStock AS D " &
    '            "On S.SName = D.Barcode  AND S.Store = D.Store WHERE  S.SName = '" & txtBcodeEnt.Text & "'  AND S.Store = '" & LoginStore & "'" &
    '            "GROUP BY S.ExpDate, S.SName;"
    '            Dim dsExp As DataSet = New DataSet()
    '            Dim da As SQLiteDataAdapter
    '            da = New SQLiteDataAdapter(MyNew, con_off)
    '            da.Fill(dsExp, "A")
    '            dt = dsExp.Tables("A")
    '        Else

    '            Dim jsonObject As New JObject()
    '            jsonObject("RegKey") = RegKey
    '            jsonObject("txtBcodeEnt") = txtBcodeEnt.Text
    '            jsonObject("LoginStore") = LoginStore
    '            Dim jsonToSend As String = jsonObject.ToString()
    '            'Dim dt As DataTable
    '            Dim api As ApiResult = Await PostJsonToApi_DT("Sale/Exp_Select_ForPack_2", jsonToSend)
    '            If api.Success Then
    '                dt = api.Table
    '            Else
    '                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
    '                Exit Sub
    '            End If

    '        End If
    '        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
    '            'With FrmSalePacking
    '            Dim tmpDt As New DataTable
    '            cboExpDate.DataSource = Nothing
    '            tmpDt.Columns.AddRange(New DataColumn() {
    '                      New DataColumn("ExpDate", GetType(String)),
    '                      New DataColumn("Qty", GetType(Double)),
    '                      New DataColumn("uSaleUnit", GetType(String)),
    '                       New DataColumn("sUName", GetType(String))
    '                       })
    '            Dim R1 As DataRow = tmpDt.NewRow
    '            tmpDt.Rows.InsertAt(R1, 0)
    '            'End
    '            For k As Integer = 0 To dt.Rows.Count - 1
    '                Dim R As DataRow = tmpDt.NewRow
    '                R("ExpDate") = dt.Rows(k).Item("ExpDate")
    '                R("Qty") = dt.Rows(k).Item("Qty")
    '                Dim saleQty As Double = ChangeNumber(dt_Src.Compute("Sum(pQty)", " BCode = '" & txtBcodeEnt.Text & "' and Store = '" & LoginStore & "'").ToString)
    '                'ဒီနေရာမှာလဲ ပြင်ရန်

    '                R("uSaleUnit") = Cal_USaleUnit_Sqlite(dt.Rows(k).Item("Qty") - saleQty, dt.Rows(k).Item("sUName"))
    '                R("sUName") = dt.Rows(k).Item("sUName").ToString
    '                tmpDt.Rows.InsertAt(R, 0)
    '            Next
    '            If tmpDt.Rows.Count > 0 Then
    '                cboExpDate.Enabled = True
    '                'txtPrQty.Text = tmpDt.Rows(0).Item("Qty")
    '                'txtSlQty.Text = tmpDt.Rows(0).Item("uSaleUnit")
    '                'dt_Expired = tmpDt
    '                cboExpDate.DataSource = tmpDt
    '                cboExpDate.DisplayMember = "ExpDate"
    '                cboExpDate.SelectedIndex = 0
    '                '.ShowDialog()
    '            End If
    '            'End With
    '        End If
    '    Catch ex As Exception
    '        MsgBox("message: " & ex.Message)
    '    End Try
    'End Sub
    Private Function Exp_Select() As Boolean
        tx_ExpDate.Text = ""
        tx_ExpQty.Text = ""

        If Intr_Condi = False Then
            With FrmNoData
                .data_ = "Expiry tracked Sale ကို tracking v1.0 တွင် ONLINE mode ဖြင့်သာ ရောင်းနိုင်ပါသည်။"
                .ShowDialog()
            End With
            cboExpDate.Enabled = False
            Return False
        End If

        Dim dt As DataTable = Nothing
        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("txtBcodeEnt") = txtBcodeEnt.Text
        jsonObject("LoginStore") = LoginStore

        Try
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Sale/Exp_Select_2", jsonObject.ToString())
            Me.Cursor = Cursors.Arrow

            If Not api.Success Then
                With FrmNoData
                    .data_ = "Error: " & api.Message & " (Code: " & api.ErrorCode & ")"
                    .ShowDialog()
                End With
                cboExpDate.Enabled = False
                Return False
            End If
            dt = api.Table
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            With FrmNoData
                .data_ = ex.Message
                .ShowDialog()
            End With
            cboExpDate.Enabled = False
            Return False
        End Try

        tmpDt_ExpDt.Rows.Clear()
        cboExpDate.DataSource = Nothing
        If tmpDt_ExpDt.Columns.Count = 0 Then
            tmpDt_ExpDt.Columns.AddRange(New DataColumn() {
                New DataColumn("ExpDate", GetType(String)),
                New DataColumn("Qty", GetType(Double)),
                New DataColumn("uSaleUnit", GetType(String)),
                New DataColumn("sUName", GetType(String))
            })
        End If

        Dim availableRows As Integer = 0
        If dt IsNot Nothing Then
            For k As Integer = 0 To dt.Rows.Count - 1
                Dim expiryText As String = Convert.ToString(dt.Rows(k).Item("ExpDate")).Trim()
                Dim availableBaseQty As Decimal = CDec(ChangeNumber(dt.Rows(k).Item("Qty").ToString()))
                If expiryText = "" OrElse availableBaseQty <= 0D Then Continue For

                'The server returns canonical V2 remaining BASE quantity for this expiry date.
                'Subtract only the same expiry identity already waiting in the current voucher.
                Dim usedBaseQty As Decimal = 0D
                For Each current As DataRow In dt_Src.Rows
                    If String.Equals(Convert.ToString(current("BCode")), txtBcodeEnt.Text, StringComparison.OrdinalIgnoreCase) AndAlso
                       String.Equals(Convert.ToString(current("Store")), LoginStore, StringComparison.OrdinalIgnoreCase) AndAlso
                       String.Equals(Convert.ToString(current("ExpDate")), expiryText, StringComparison.OrdinalIgnoreCase) AndAlso
                       dt_Src.Columns.Contains("V2TrackingType") AndAlso
                       String.Equals(Convert.ToString(current("V2TrackingType")), "EXPIRY", StringComparison.OrdinalIgnoreCase) Then
                        usedBaseQty += CDec(ChangeNumber(current("V2BaseQty").ToString()))
                    End If
                Next

                Dim remainingBaseQty As Decimal = Math.Max(0D, availableBaseQty - usedBaseQty)
                If remainingBaseQty <= 0.000001D Then Continue For

                Dim r As DataRow = tmpDt_ExpDt.NewRow()
                r("ExpDate") = expiryText
                r("Qty") = CDbl(remainingBaseQty)
                r("uSaleUnit") = remainingBaseQty.ToString("0.######") & " Base"
                r("sUName") = If(dt.Columns.Contains("sUName"), Convert.ToString(dt.Rows(k).Item("sUName")), "")
                tmpDt_ExpDt.Rows.Add(r)
                availableRows += 1
            Next
        End If

        If availableRows = 0 Then
            cboExpDate.Enabled = False
            With FrmNoData
                .data_ = "ဒီ Item အတွက် ရောင်းနိုင်သော Expiry stock မရှိပါ။"
                .ShowDialog()
            End With
            Return False
        End If

        'Blank first row forces the cashier to select an exact expiry identity.
        Dim blank As DataRow = tmpDt_ExpDt.NewRow()
        blank("ExpDate") = ""
        blank("Qty") = 0D
        blank("uSaleUnit") = ""
        blank("sUName") = ""
        tmpDt_ExpDt.Rows.InsertAt(blank, 0)

        cboExpDate.Enabled = True
        cboExpDate.DataSource = tmpDt_ExpDt
        cboExpDate.DisplayMember = "ExpDate"
        cboExpDate.SelectedIndex = 0
        cboExpDate.Focus()
        cboExpDate.DroppedDown = True
        Return True
    End Function
    Private Function Imei_Select() As Boolean
        Try
            tx_ExpDate.Text = ""
            tx_ExpQty.Text = ""

            If Intr_Condi = False Then
                With FrmNoData
                    .data_ = "IMEI tracked Sale ကို tracking v1.0 တွင် ONLINE mode ဖြင့်သာ ရောင်းနိုင်ပါသည်။"
                    .ShowDialog()
                End With
                cboExpDate.Enabled = False
                Return False
            End If

            Dim selected As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            For Each dr As DataRow In dt_Src.Rows
                If String.Equals(Convert.ToString(dr("BCode")), txtBcodeEnt.Text, StringComparison.OrdinalIgnoreCase) AndAlso
                   String.Equals(Convert.ToString(dr("Store")), LoginStore, StringComparison.OrdinalIgnoreCase) AndAlso
                   dt_Src.Columns.Contains("V2TrackingType") AndAlso
                   String.Equals(Convert.ToString(dr("V2TrackingType")), "IMEI", StringComparison.OrdinalIgnoreCase) Then
                    Dim serial As String = Convert.ToString(dr("ExpDate")).Trim()
                    If serial <> "" Then selected.Add(serial)
                End If
            Next

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("txtBcodeEnt") = txtBcodeEnt.Text
            jsonObject("LoginStore") = LoginStore

            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Sale/Imei_Select_2", jsonObject.ToString())
            Me.Cursor = Cursors.Arrow

            If Not api.Success Then
                With FrmNoData
                    .data_ = "Error: " & api.Message & " (Code: " & api.ErrorCode & ")"
                    .ShowDialog()
                End With
                cboExpDate.Enabled = False
                Return False
            End If

            Dim source As DataTable = api.Table
            Dim available As New List(Of String)()
            If source IsNot Nothing Then
                For Each row As DataRow In source.Rows
                    Dim serial As String = Convert.ToString(row("ExpDate")).Trim()
                    If serial <> "" AndAlso Not selected.Contains(serial) AndAlso
                       Not available.Any(Function(x) String.Equals(x, serial, StringComparison.OrdinalIgnoreCase)) Then
                        available.Add(serial)
                    End If
                Next
            End If

            If available.Count = 0 Then
                cboExpDate.DataSource = Nothing
                cboExpDate.Enabled = False
                With FrmNoData
                    .data_ = "ဒီ Item အတွက် ရောင်းနိုင်သော IMEI မရှိပါ။"
                    .ShowDialog()
                End With
                Return False
            End If

            Dim display As New DataTable()
            display.Columns.Add("ExpDate", GetType(String))
            display.Rows.Add("")
            For Each serial As String In available
                display.Rows.Add(serial)
            Next

            cboExpDate.Enabled = True
            cboExpDate.DataSource = display
            cboExpDate.DisplayMember = "ExpDate"
            cboExpDate.SelectedIndex = 0
            cboExpDate.Focus()
            cboExpDate.DroppedDown = True
            Return True
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            With FrmNoData
                .data_ = ex.Message
                .ShowDialog()
            End With
            cboExpDate.Enabled = False
            Return False
        End Try
    End Function
    Private Sub txtItDiscount_KeyDown(sender As Object, e As KeyEventArgs) Handles txtItDiscount.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                If txtBcodeEnt.Text = "" Then
                    With FrmNoData
                        .data_ = "Barcode ထည့်ပြီး Enter နိပ်ပါ။"
                        .ShowDialog()
                    End With
                    'MsgBox("Barcode ထည့်ပြီး Enter နိပ်ပါ။")
                    txtBarCode.Focus()
                    Exit Sub
                End If
                If LoginStore = "" Then
                    MsgBox("Select Store!")
                    Exit Sub
                End If
                CalAmount()
                If txtBcodeEnt.Text <> "" And txtBcodeEnt.Text <> "" Then AddToSell()
        End Select
    End Sub
    Private Sub txtPrice_KeyDown(sender As Object, e As KeyEventArgs) 'Handles tx_Price.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                If txtBcodeEnt.Text = "" Then
                    txtBarCode.Focus()
                    Exit Sub
                End If
                If LoginStore = "" And txtBcodeEnt.Text <> "" Then
                    MsgBox("Select Store!")
                    Exit Sub
                End If
                CalAmount()
                If txtItDiscount.Visible = True And txtItDiscount.Enabled Then
                    txtItDiscount.Focus()
                    txtItDiscount.SelectAll()
                Else
                    If txtBcodeEnt.Text <> "" And txtBarCode.Text <> "" Then AddToSell()
                End If
        End Select
    End Sub
    Private Sub txtClrs_2()
        'FrmSaleDiscount.txtDiscount.Text = "0"
        'FrmSaleDiscount.txtDisP.Text = "0"

        Sale_SubTotal_ = 0
        Sale_NetTotal_ = 0
        Sale_tQty = 0
        Sale_Dis_ = 0
        Sale_Tax_ = 0
        Sale_Foc_ = 0
        UsedPoint = 0
    End Sub
    Private Sub SendDisplay(ByVal Amt As String, ByVal qt As String)
        Try
            If x_cPort <> "" And x_BuadRate > 0 And x_ComPort > 0 Then
                Dim availableSerialPorts As System.Collections.ObjectModel.ReadOnlyCollection(Of String) = My.Computer.Ports.SerialPortNames
                If availableSerialPorts.Contains(x_cPort) Then
                    Dim sp As SerialPort = New SerialPort(x_cPort, x_BuadRate, Parity.None, x_ComPort, StopBits.One)
                    If sp.IsOpen = False Then sp.Open()
                    sp.Write(New Byte() {&HC}, 0, 1)
                    sp.Write("Total Qty = " & qt)
                    sp.Write(New Byte() {&HA, &HD}, 0, 2)
                    sp.Write("Total     = " & Tp2(Amt))
                    '    Thread.Sleep(500) '3000
                    If sp.IsOpen = True Then sp.Close()
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub AddToVrDGV()

        Prt_Vr_DGV_2.Rows.Clear()
        Dim num As Integer = 0
        For j As Integer = 0 To dt_Src.Rows.Count - 1
            With SDgv.Rows(j)
                If dt_Src.Rows(j).Item("Catg").ToString = "§Special" Then
                    Dim Itm() As String = dt_Src.Rows(j).Item("LinkItem").ToString.Split("§")
                    Dim Qty_() As String = dt_Src.Rows(j).Item("LinkQty").ToString.Split("§")
                    Dim Rmk_() As String = dt_Src.Rows(j).Item("LinkRemark").ToString.Split("§")
                    If Itm.Count > 0 Then
                        For g As Integer = 0 To Itm.Count - 2
                            If Itm(g).ToString <> "" Then
                                Prt_Vr_DGV_2.Rows.Add()
                                Prt_Vr_DGV_2.Rows(num).Cells(0).Value = num + 1
                                Prt_Vr_DGV_2.Rows(num).Cells(1).Value = Itm(g).ToString
                                Prt_Vr_DGV_2.Rows(num).Cells(2).Value = Qty_(g).ToString
                                Prt_Vr_DGV_2.Rows(num).Cells(3).Value = Rmk_(g).ToString
                                Prt_Vr_DGV_2.Rows(num).Cells(4).Value = "0"
                                Prt_Vr_DGV_2.Rows(num).Cells(5).Value = "0"
                                Prt_Vr_DGV_2.Rows(num).Cells(6).Value = ""
                                Prt_Vr_DGV_2.Rows(num).Cells(7).Value = ""
                                num += 1
                            End If
                        Next
                    End If
                Else
                    Prt_Vr_DGV_2.Rows.Add()
                    Prt_Vr_DGV_2.Rows(num).Cells(0).Value = num + 1
                    Dim imei_ As String = ""
                    If (is_ImeiUsed = True And dt_Src.Rows(j).Item("ExpDate").ToString <> "") Then imei_ = " @(" & dt_Src.Rows(j).Item("ExpDate").ToString & ")"
                    Dim foc As String = ""
                    If dt_Src.Rows(j).Item("isFOC") = 1 Then foc = " #(FOC)"
                    Prt_Vr_DGV_2.Rows(num).Cells(1).Value = dt_Src.Rows(j).Item("StockName").ToString & imei_ & foc
                    Prt_Vr_DGV_2.Rows(num).Cells(2).Value = dt_Src.Rows(j).Item("dQty")
                    Prt_Vr_DGV_2.Rows(num).Cells(3).Value = Tp(dt_Src.Rows(j).Item("DpyPrice"))
                    Dim DRate As Double = 0
                    If dt_Src.Rows(j).Item("isFOC") = 0 Then DRate = ((dt_Src.Rows(j).Item("DpyPrice") * ChangeNumber(dt_Src.Rows(j).Item("Discount").ToString)) / 100)
                    If DoDisEnter = True Then
                        Prt_Vr_DGV_2.Rows(num).Cells(4).Value = Tp(dt_Src.Rows(j).Item("DpyPrice") * dt_Src.Rows(j).Item("sQty"))
                    Else
                        Prt_Vr_DGV_2.Rows(num).Cells(4).Value = Tp(dt_Src.Rows(j).Item("Total") - (DRate * dt_Src.Rows(j).Item("sQty")))
                    End If
                    Prt_Vr_DGV_2.Rows(num).Cells(5).Value = Tp(DRate * dt_Src.Rows(j).Item("DpyPrice"))
                    Prt_Vr_DGV_2.Rows(num).Cells(6).Value = dt_Src.Rows(j).Item("duPriceName")
                    Prt_Vr_DGV_2.Rows(num).Cells(7).Value = foc
                    num += 1
                End If

            End With
        Next
    End Sub
    Private Function getCustomerData() As Array
        Dim rtn() As String
        ReDim rtn(5)
        Dim dt As DataTable
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select  CName,PhNo,Address,Town,Division From TblCProfile  Where AID = '" & CustID & "' LIMIT 1", con_off)
        da.Fill(ds, "A")
        'TblCProfile (CName,PhNo,Address,OAmt,rKey,Remark,limitAmt)
        dt = ds.Tables("A")
        If ds.Tables("A").Rows().Count > 0 Then
            rtn(0) = ds.Tables("A").Rows(0).Item("CName").ToString
            rtn(1) = ds.Tables("A").Rows(0).Item("PhNo").ToString
            rtn(2) = ds.Tables("A").Rows(0).Item("Address").ToString
            rtn(3) = ds.Tables("A").Rows(0).Item("Town").ToString
            rtn(4) = ds.Tables("A").Rows(0).Item("Division").ToString
        Else
            rtn(0) = ""
            rtn(1) = ""
            rtn(2) = ""
            rtn(3) = ""
            rtn(4) = ""
        End If
        Return rtn
    End Function
    Public Sub SaveToPurchase(ByVal Prt As Boolean, ByVal CashTp As String, ByVal vChange As String,
                              ByVal Cash As String, ByVal Cash_Amt As Double, ByVal Bank_Amt As Double, ByVal Crd_Amt As Double)
        If dt_Src.Rows.Count = 0 Then
            With FrmNoData
                .data_ = "စာရင်းသွင်းရန် Data မရှိပါ"
                .ShowDialog()
            End With
            Exit Sub
        End If
        Me.Cursor = Cursors.WaitCursor
        '############
        If Intr_Condi = True Then
            Dim dt As New DataTable()
            dt.Columns.Add("Barcode", GetType(String))
            dt.Columns.Add("Qty", GetType(Double))
            dt.Columns.Add("Store", GetType(String))
            dt.Columns.Add("rKey", GetType(String))
            Dim orderListnew As New List(Of Dictionary(Of String, String))()
            Dim jsonObjectnew As New JObject()

            Dim fruitGroups = dt_Src.AsEnumerable().GroupBy(Function(row) New With {Key .BCode = row.Field(Of String)("BCode")})
            For Each grp In fruitGroups
                If grp.First().Field(Of String)("BCode").ToString <> "" Then
                    dt.Rows.Add(grp.First().Field(Of String)("BCode").ToString, Math.Round(grp.Sum(Function(row) row.Field(Of Double)("pQty")), 5), LoginStore, RegKey)
                    Dim map As New Dictionary(Of String, String)()
                    map("BCode") = grp.First().Field(Of String)("BCode").ToString
                    map("pQty") = Math.Round(grp.Sum(Function(row) row.Field(Of Double)("pQty")), 5).ToString
                    map("LoginStore") = LoginStore
                    map("RegKey") = RegKey
                    orderListnew.Add(map)
                End If
            Next

            If orderListnew.Count > 0 Then
                jsonObjectnew("RegKey") = RegKey
                jsonObjectnew("address") = JArray.FromObject(orderListnew)
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/SaveDraft_CheckQty", jsonToSendnew)
                Dim Str As String = ""
                If responseDictnew.ContainsKey("message") Then Str = responseDictnew("message").ToString()
                If Str <> "" Then
                    If is_StockQtyNoSale = False Then
                        With frmQtyNotEnoung
                            .lblData.Text = "အရေအတွက် မလုံလောက်ပါ Barcode " & Str
                            .ShowDialog()
                        End With
                        Me.Cursor = Cursors.Arrow
                        Exit Sub
                    Else
                        'New
                        With FrmYesNoDiaglo
                            .lblStatus.Text = "Stock လက်ကျန်မရှိပဲ အနုတ် (-)ဖြင့်ရောင်းလျင် စာရင်းချုပ်နှင့် အရှုံးအမြတ် မမှန်နိုင်ပါ။ ရောင်းမည် (Yes)"
                            .ShowDialog()
                            If .isYes = False Then
                                Me.Cursor = Cursors.Arrow
                                Exit Sub
                            End If
                        End With
                        'End
                        'Dim result As DialogResult = MessageBox.Show("stock လက်ကျန်မရှိပဲ အနုတ် (-)ဖြင့်ရောင်းလျင် စာရင်းချုပ်နှင့် အရှုံးအမြတ် မမှန်နိုင်ပါ။ ရောင်းမည် (Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                        'Select Case result
                        '    Case DialogResult.Yes
                        '    Case DialogResult.No
                        '        Me.Cursor = Cursors.Arrow
                        '        Exit Sub
                        'End Select
                    End If
                End If
            End If
        End If

        Dim CName As String = ""
        Dim CPh As String = ""
        Dim CAddress As String = ""
        Dim CTown As String = ""
        Dim CDivision As String = ""
        If CustID <> 0 Then
            Dim g() As String = getCustomerData()
            CName = g(0)
            CPh = g(1)
            CAddress = g(2)
            CTown = g(3)
            CDivision = g(4)
        End If

        Dim Lbl_P() As String
        ReDim Lbl_P(9)
        Lbl_P(0) = Vr_Footer_SubTotal 'Sub Total
        Lbl_P(1) = ""
        Lbl_P(2) = ""
        Lbl_P(3) = ""
        Lbl_P(4) = Vr_Footer_Total 'Total
        Lbl_P(5) = ""
        Lbl_P(6) = ""
        Lbl_P(7) = ""
        Lbl_P(8) = ""
        Lbl_P(9) = ""

        VouFooterList = New List(Of Tuple(Of String, String, Boolean))()
        VouFooterList.Add(Tuple.Create(Vr_Footer_SubTotal, Tp(Sale_SubTotal_ + UCSale.Sale_Foc_), False))
        If Sale_Dis_ > 0 Then
            VouFooterList.Add(Tuple.Create(Vr_Footer_Dis, Tp(Sale_Dis_), False))
            Lbl_P(1) = Vr_Footer_Dis 'Discount
        End If
        If Sale_Foc_ > 0 Then
            VouFooterList.Add(Tuple.Create(Vr_Footer_FOC, Tp(Sale_Foc_), False))
            Lbl_P(2) = Vr_Footer_FOC  'Tax
        End If
        If Sale_Tax_ > 0 Then
            VouFooterList.Add(Tuple.Create(Vr_Footer_Tax, Tp(Sale_Tax_), False))
            Lbl_P(3) = Vr_Footer_Tax 'FOC
        End If
        VouFooterList.Add(Tuple.Create(Vr_Footer_Total, Tp(Sale_NetTotal_), True))
        If x_VrInChange = True Then
            VouFooterList.Add(Tuple.Create(Vr_Footer_Ca_Cash, Cash, False))
            VouFooterList.Add(Tuple.Create(Vr_Footer_Change, vChange, False))
            Lbl_P(5) = Vr_Footer_Ca_Cash 'Cash
            Lbl_P(6) = Vr_Footer_Change 'Change
        End If

        Dim Lbl_Dta() As String
        ReDim Lbl_Dta(9)
        Lbl_Dta(0) = Tp(Sale_SubTotal_ + UCSale.Sale_Foc_)
        Lbl_Dta(1) = Tp(Sale_Dis_)
        Lbl_Dta(2) = Tp(Sale_Foc_)
        Lbl_Dta(3) = Tp(Sale_Tax_)
        Lbl_Dta(4) = Tp(Sale_NetTotal_)
        Lbl_Dta(5) = Cash
        Lbl_Dta(6) = vChange
        Lbl_Dta(7) = "0"
        Lbl_Dta(8) = "0"
        Lbl_Dta(9) = "0"

        Dim V_lbl() As String
        ReDim V_lbl(11)
        V_lbl(0) = CName
        V_lbl(1) = CAddress
        V_lbl(2) = CPh
        V_lbl(3) = ""
        V_lbl(4) = LoginDate & ": " & TimeOfDay()
        V_lbl(5) = Selected_SalePerson 'LoginUser
        V_lbl(6) = ""
        V_lbl(7) = ""
        V_lbl(8) = ""
        V_lbl(9) = CTown
        V_lbl(10) = CDivision
        'SaveSale(Lbl_P, Lbl_Dta, V_lbl, Prt, x_CrPrintPreview, CashTp, Cash_Amt, Bank_Amt, Crd_Amt, 0, 0, "", 0, 0, "", 0)

        Dim isCreditSale As Integer = 0
        Dim netCreditSaleAmount As Double = 0

        If Crd_Amt > 0 Then
            isCreditSale = 1
            netCreditSaleAmount = Sale_NetTotal_
        End If

        SaveSale(
            Lbl_P,
            Lbl_Dta,
            V_lbl,
            Prt,
            x_CrPrintPreview,
            CashTp,
            Cash_Amt,
            Bank_Amt,
            Crd_Amt,
            0,
            0,
            "",
            0,
            isCreditSale,
            "",
            netCreditSaleAmount)
    End Sub
    Public Sub SaveDraft(ByVal CName As String, ByVal Odr As Integer, ByVal CID_ As Integer)
        If dt_Src.Rows.Count = 0 Then
            With FrmNoData
                .data_ = "စာရင်းသွင်းရန် Data မရှိပါ"
                .ShowDialog()
            End With
            Exit Sub
        End If

        If Intr_Condi = False Then
            With FrmNoData
                .data_ = If(Odr = 1, "Offline အရောင်းတွင် အော်ဒါကောက်မရပါ", "Offline အရောင်းတွင် Preorder သိမ်းမရပါ")
                .ShowDialog()
            End With
            Exit Sub
        End If

        Try
            'Always refresh the V2 snapshot before any validation / save.
            'This keeps Unit Conversion, IMEI/Expiry and price snapshot consistent.
            For Each row As DataRow In dt_Src.Rows
                RefreshSaleV2Snapshot(row)
            Next

            'ORDER only: read-only BaseQtyV2 precheck for cashier warning.
            'Authoritative stock/cost validation and reservation is inside sp_SaleHold_Post_V2.
            If Odr = 1 Then
                Dim checkLines As New List(Of Dictionary(Of String, Object))()

                For Each row As DataRow In dt_Src.Rows
                    Dim mapCheck As New Dictionary(Of String, Object)()
                    mapCheck("BCode") = row("BCode").ToString()
                    mapCheck("isNoStock") = CInt(ChangeNumber(row("isNoStock").ToString()))
                    mapCheck("V2BaseQty") = CDec(ChangeNumber(row("V2BaseQty").ToString()))
                    checkLines.Add(mapCheck)
                Next

                Dim jsonCheck As New JObject()
                jsonCheck("RegKey") = RegKey
                jsonCheck("LoginStore") = LoginStore
                jsonCheck("address") = JArray.FromObject(checkLines)

                Dim checkResult As Dictionary(Of String, Object) =
                    PostJsonToApi("Sale/SaveDraft_CheckQtyV2", jsonCheck.ToString())

                If checkResult Is Nothing Then
                    Throw New InvalidOperationException("Order V2 stock check API result မရပါ။")
                End If

                Dim notEnough As String = ""
                If checkResult.ContainsKey("message") Then
                    notEnough = Convert.ToString(checkResult("message")).Trim()
                End If

                If notEnough <> "" Then
                    If is_StockQtyNoSale = False Then
                        With frmQtyNotEnoung
                            .lblData.Text = "အရေအတွက် မလုံလောက်ပါ - " & notEnough
                            .ShowDialog()
                        End With
                        Exit Sub
                    Else
                        With FrmYesNoDiaglo
                            .lblStatus.Text = "Stock လက်ကျန်မလုံလောက်ပါ။ BaseQtyV2 အနုတ်ဖြင့် Order သိမ်းမည် (Yes)"
                            .ShowDialog()
                            If .isYes = False Then Exit Sub
                        End With
                    End If
                End If
            End If

            Dim CaNo As String = If(LoginStore.Length > 1, LoginStore.Substring(0, 1), LoginStore)
            Dim VID As String = CaNo & ".Drf." & Now.Year & Now.Day & Now.Minute & Now.Second
            Dim orderList As New List(Of Dictionary(Of String, String))()

            For Each row As DataRow In dt_Src.Rows
                Dim map As New Dictionary(Of String, String)()

                map("VID") = VID
                map("StockName") = row("StockName").ToString()
                map("dQty") = row("dQty").ToString()
                map("BCode") = row("BCode").ToString()
                map("Catg") = row("Catg").ToString()
                map("Discount") = row("Discount").ToString()
                map("DpyPrice") = row("DpyPrice").ToString()
                map("Store") = row("Store").ToString()
                map("SaleType") = row("SaleType").ToString()
                map("pUName") = row("pUName").ToString()
                map("Services") = row("Services").ToString()
                map("CID_") = CID_.ToString()
                map("CrStd") = row("CrStd").ToString()
                map("Total") = row("Total").ToString()
                map("CName") = CName
                map("duPriceName") = row("duPriceName").ToString()
                map("uFormula") = row("uFormula").ToString()
                map("pQty") = row("pQty").ToString() 'Legacy mirror only; never V2 stock source of truth.
                map("oPrice") = row("oPrice").ToString()
                map("sUName") = row("sUName").ToString()
                map("sQty") = row("sQty").ToString()
                map("SaveSuName") = row("SaveSuName").ToString()
                map("SaveSuQtyFList") = row("SaveSuQtyFList").ToString()
                map("SaveSuQty") = row("SaveSuQty").ToString()
                map("ExpDate") = row("ExpDate").ToString()
                map("ChkCgPrice") = row("ChkCgPrice").ToString()
                map("RegKey") = RegKey
                map("Odr") = Odr.ToString()
                map("SubCatg") = row("SubCatg").ToString()
                map("BrdnName") = row("BrdnName").ToString()
                map("isConsign") = row("isConsign").ToString()
                map("TaxRate") = row("TaxRate").ToString()
                map("isFOC") = row("isFOC").ToString()
                map("LinkItem") = row("LinkItem").ToString()
                map("LinkQty") = row("LinkQty").ToString()
                map("LinkRemark") = row("LinkRemark").ToString()
                map("LinkStaff") = row("LinkStaff").ToString()
                map("SrvAID") = row("SrvAID").ToString()
                map("SrvisTitle") = row("SrvisTitle").ToString()
                map("isNoStock") = row("isNoStock").ToString()
                map("isNoTax") = row("isNoTax").ToString()

                'Canonical V2 snapshot persisted with the Draft/Order.
                map("V2LegacyStockAID") = row("V2LegacyStockAID").ToString()
                map("V2BaseUnit") = row("V2BaseUnit").ToString()
                map("V2FactorToBase") = row("V2FactorToBase").ToString()
                map("V2BaseQty") = row("V2BaseQty").ToString()
                map("V2PriceCurrency") = row("V2PriceCurrency").ToString()
                map("V2SourcePrice") = row("V2SourcePrice").ToString()
                map("V2PriceRate") = row("V2PriceRate").ToString()
                map("V2DiscountSource") = row("V2DiscountSource").ToString()
                map("V2TrackingType") = row("V2TrackingType").ToString()

                orderList.Add(map)
            Next

            Dim jsonObject As New JObject()
            jsonObject("CreatedBy") = RegAcNo
            jsonObject("Device") = "PC"
            jsonObject("HoldDate") = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss")
            jsonObject("AllowNegativeStock") = is_StockQtyNoSale
            jsonObject("address1") = JArray.FromObject(orderList)

            Dim response As Dictionary(Of String, Object) =
                PostJsonToApi("Sale/SaveDraft", jsonObject.ToString())

            If response Is Nothing Then
                Throw New InvalidOperationException("Preorder / Order V2 API result မရပါ။")
            End If

            Dim message As String = If(response.ContainsKey("message"), Convert.ToString(response("message")), "")
            Dim ok As Boolean = response.ContainsKey("std") AndAlso CInt(ChangeNumber(response("std").ToString())) = 0

            If ok Then
                SDgv.Rows.Clear()
                dt_Src.Rows.Clear()
                CustID = 0
                CustName = ""
                UsedPoint = 0
                DoDisEnter = False
                txtClrs_2()
                tx_Price.Text = "0"
                tx_Total.Text = "0"
                lbl_Qty.Text = "0"
                txtoPrice.Text = "0"
                txtQty.Text = "0"
                txtGTotal.Text = "0"
                chkSaleFoc.Checked = False
                txtItDiscount.Text = "0"
                txtQty.Enabled = True
            End If

            With FrmNoData
                .data_ = message
                .ShowDialog()
            End With

        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            With FrmNoData
                .data_ = ex.Message
                .ShowDialog()
            End With
        End Try
    End Sub

    'Public Sub UsgDmg(ByVal Std As Integer, ByVal Rmk As String, ByVal Msg As String)
    '    Dim dt_Consign As New DataTable()
    '    dt_Consign.Columns.Add("Barcode", GetType(String))
    '    dt_Consign.Columns.Add("Qty", GetType(Double))
    '    dt_Consign.Columns.Add("Store", GetType(String))
    '    dt_Consign.Columns.Add("rKey", GetType(String))
    '    '===================================
    '    Dim dt_Exp As New DataTable()
    '    dt_Exp.Columns.Add("Barcode", GetType(String))
    '    dt_Exp.Columns.Add("Qty", GetType(Double))
    '    dt_Exp.Columns.Add("Store", GetType(String))
    '    dt_Exp.Columns.Add("rKey", GetType(String))
    '    dt_Exp.Columns.Add("ExpDate", GetType(String))
    '    '===========================================
    '    Dim isFIFOUsed As Integer = 0
    '    Dim isLifoUsed As Integer = 0
    '    'If St_GpCalculationType = 2 Then isFIFOUsed = 1
    '    If St_GpCalculationType = 3 Then
    '        isLifoUsed = 1
    '    Else
    '        isFIFOUsed = 1
    '    End If
    '    If is_StockQtyNoSale = False Then
    '        If Intr_Condi = True Then
    '            Dim dt As New DataTable()
    '            dt.Columns.Add("Barcode", GetType(String))
    '            dt.Columns.Add("Qty", GetType(Double))
    '            dt.Columns.Add("Store", GetType(String))
    '            dt.Columns.Add("rKey", GetType(String))

    '            Dim fruitGroups = dt_Src.AsEnumerable().GroupBy(Function(row) New With {Key .BCode = row.Field(Of String)("BCode")})
    '            Dim orderList As New List(Of Dictionary(Of String, String))()
    '            For Each grp In fruitGroups
    '                If grp.First().Field(Of String)("BCode").ToString() <> "" Then ' And grp.First().Field(Of String)("isNoStock") = 0 Then
    '                    Dim map As New Dictionary(Of String, String)()
    '                    map("BCode") = grp.First().Field(Of String)("BCode").ToString()
    '                    map("pQty") = Math.Round(grp.Sum(Function(r) r.Field(Of Double)("pQty")), 5).ToString()
    '                    map("LoginStore") = LoginStore
    '                    map("RegKey") = RegKey
    '                    orderList.Add(map)
    '                End If
    '            Next
    '            If orderList.Count > 0 Then
    '                Dim Str As String = ""
    '                Dim jsonObject As New JObject()
    '                jsonObject("address") = JArray.FromObject(orderList)
    '                Dim jsonToSend As String = jsonObject.ToString()
    '                Dim responseDict As Dictionary(Of String, Object) = PostJsonToApi("Global/CheckSaledInQtyReturn", jsonToSend)
    '                If orderList.Count > 0 Then Str = responseDict("message").ToString()
    '                If Str <> "" Then
    '                    If is_StockQtyNoSale = False Then
    '                        With frmQtyNotEnoung
    '                            .lblData.Text = "အရေအတွက် မလုံလောက်ပါ Barcode " & Str
    '                            .ShowDialog()
    '                        End With
    '                        Exit Sub
    '                    Else
    '                        With FrmYesNoDiaglo
    '                            .lblStatus.Text = "stock လက်ကျန်မရှိပဲ အနုတ် (-)ဖြင့် ဆိုင်သုံးစာရင်း / အပျက်စာရင်းသွင်းလျင် စာရင်းချုပ်နှင့် အရှုံးအမြတ် မမှန်နိုင်ပါ။ ဆိုင်သုံးစာရင်း / အပျက်စာရင်းသွင်းမည် (Yes)"
    '                            .ShowDialog()
    '                            If .isYes = False Then
    '                                Exit Sub
    '                            End If
    '                        End With

    '                        'Dim result As DialogResult = MessageBox.Show("stock လက်ကျန်မရှိပဲ အနုတ် (-)ဖြင့် ဆိုင်သုံးစာရင်း / အပျက်စာရင်းသွင်းလျင် စာရင်းချုပ်နှင့် အရှုံးအမြတ် မမှန်နိုင်ပါ။ ဆိုင်သုံးစာရင်း / အပျက်စာရင်းသွင်းမည် (Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '                        'Select Case result
    '                        '    Case DialogResult.Yes
    '                        '    Case DialogResult.No
    '                        '        Exit Sub
    '                        'End Select
    '                    End If
    '                End If
    '            End If
    '        End If
    '    End If

    '    Dim M_ As String = ""
    '    Dim Noti_ As String = ""
    '    Dim orderListnew As New List(Of Dictionary(Of String, String))()
    '    For Each row As DataRow In dt_Src.Rows
    '        Dim map As New Dictionary(Of String, String)()
    '        map("BCode") = row("BCode").ToString()
    '        map("StockName") = row("StockName").ToString()
    '        map("Catg") = row("Catg").ToString()
    '        map("ExpDate") = row("ExpDate").ToString()
    '        map("Services") = row("Services").ToString()
    '        map("StockName") = row("StockName").ToString()
    '        map("Catg") = row("Catg").ToString()
    '        map("sQty") = row("sQty").ToString()
    '        map("oPrice") = row("oPrice").ToString()
    '        map("Store") = row("Store").ToString()

    '        map("pUName") = row("pUName").ToString()
    '        map("uFormula") = row("uFormula").ToString()
    '        map("duPriceName") = row("duPriceName").ToString()
    '        map("dQty") = row("dQty").ToString()
    '        map("pQty") = row("pQty").ToString()
    '        map("sUName") = row("sUName").ToString()
    '        map("SaveSuName") = row("SaveSuName").ToString()
    '        map("SaveSuQtyFList") = row("SaveSuQtyFList").ToString()
    '        map("SaveSuQty") = row("SaveSuQty").ToString()
    '        map("SubCatg") = row("SubCatg").ToString()
    '        map("BrdnName") = row("BrdnName").ToString()
    '        map("CrStd") = row("CrStd").ToString()
    '        map("isConsign") = row("isConsign").ToString()
    '        orderListnew.Add(map)
    '    Next

    '    Dim jsonObjectnew As New JObject()
    '    jsonObjectnew("rkey") = RegKey
    '    jsonObjectnew("LoginDate") = LoginDate.ToString("yyyy-MM-dd")
    '    jsonObjectnew("LoginStore") = LoginStore
    '    jsonObjectnew("Rmk") = Rmk
    '    jsonObjectnew("is_Consigment") = is_Consigment
    '    jsonObjectnew("is_ExpiredUsed") = is_ExpiredUsed
    '    jsonObjectnew("is_ImeiUsed") = is_ImeiUsed
    '    jsonObjectnew("Std") = Std
    '    jsonObjectnew("Std_Currency") = Std_Currency.ToString
    '    jsonObjectnew("Currency_Rate") = Currency_Rate.ToString
    '    jsonObjectnew("isFIFOUsed") = isFIFOUsed.ToString
    '    jsonObjectnew("isLifoUsed") = isLifoUsed.ToString
    '    jsonObjectnew("address") = JArray.FromObject(orderListnew)
    '    Dim jsonToSendnew As String = jsonObjectnew.ToString()
    '    Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/UsgDmg", jsonToSendnew)
    '    If responseDictnew("std") = 0 Then
    '        MsgBox(Msg)
    '        SDgv.Rows.Clear()
    '        dt_Src.Rows.Clear()
    '        txtClrs_2()
    '        CustID = 0
    '        CustName = ""
    '        'lbl_CustomerName.Text = ""
    '        UsedPoint = 0
    '        DoDisEnter = False
    '        txtClrs_2()
    '        tx_Price.Text = "0"
    '        tx_Total.Text = "0"
    '        lbl_Qty.Text = "0"
    '        txtoPrice.Text = "0"
    '        txtQty.Text = "0"
    '        txtGTotal.Text = "0"
    '        chkSaleFoc.Checked = False
    '        txtItDiscount.Text = "0"
    '        txtQty.Enabled = True
    '        'End Clrs
    '        txtBarCode.Focus()
    '        With FrmComplete
    '            .lblData.Text = "Complete!"
    '            .ShowDialog()
    '        End With

    '    Else
    '        With FrmNoData
    '            .data_ = "Error!"
    '            .ShowDialog()
    '        End With
    '        'MsgBox("Error!")
    '    End If
    'End Sub

    Public Sub UsgDmg(ByVal Std As Integer, ByVal Rmk As String, ByVal Msg As String)
        If Std <> 1 AndAlso Std <> 2 Then Exit Sub

        If Intr_Condi = False Then
            With FrmNoData
                .data_ = If(Std = 2, "Damage V2", "Usage V2") & " ကို ONLINE mode ဖြင့်သာ သုံးနိုင်ပါသည်။"
                .ShowDialog()
            End With
            Exit Sub
        End If

        If dt_Src.Rows.Count = 0 Then Exit Sub
        Try
            Dim orderList As New List(Of Dictionary(Of String, Object))()

            For Each row As DataRow In dt_Src.Rows
                If Convert.ToInt32(row("isNoStock")) = 1 OrElse
               row("Services").ToString() = "1" OrElse
               row("Catg").ToString().Equals("Services", StringComparison.OrdinalIgnoreCase) Then
                    With FrmNoData
                        .data_ = row("BCode").ToString() & " ကို stock consume စာရင်းမသွင်းနိုင်ပါ။"
                        .ShowDialog()
                    End With
                    Exit Sub
                End If

                RefreshSaleV2Snapshot(row)

                Dim trackingType As String =
                If(dt_Src.Columns.Contains("V2TrackingType"),
                   Convert.ToString(row("V2TrackingType")).Trim().ToUpperInvariant(),
                   "NONE")
                If trackingType = "" Then trackingType = "NONE"

                If trackingType <> "NONE" AndAlso
               trackingType <> "IMEI" AndAlso
               trackingType <> "EXPIRY" Then
                    With FrmNoData
                        .data_ = "Unsupported V2 TrackingType: " & trackingType
                        .ShowDialog()
                    End With
                    Exit Sub
                End If

                Dim trackingText As String = ""
                If trackingType <> "NONE" AndAlso dt_Src.Columns.Contains("ExpDate") Then
                    trackingText = Convert.ToString(row("ExpDate")).Trim()
                End If

                If trackingType = "IMEI" Then
                    If trackingText = "" Then
                        With FrmNoData
                            .data_ = row("BCode").ToString() & " IMEI မရှိပါ။"
                            .ShowDialog()
                        End With
                        Exit Sub
                    End If

                    If Math.Abs(Convert.ToDecimal(row("V2BaseQty")) - 1D) > 0.000001D Then
                        With FrmNoData
                            .data_ = "IMEI item တစ်ကြောင်းလျှင် BaseQuantity = 1 ဖြစ်ရပါမည်။"
                            .ShowDialog()
                        End With
                        Exit Sub
                    End If
                ElseIf trackingType = "EXPIRY" Then
                    Dim expDate As DateTime
                    If trackingText = "" OrElse Not DateTime.TryParse(trackingText, expDate) Then
                        With FrmNoData
                            .data_ = row("BCode").ToString() & " Expiry Date မမှန်ပါ။"
                            .ShowDialog()
                        End With
                        Exit Sub
                    End If
                    trackingText = expDate.ToString("yyyy-MM-dd")
                End If

                Dim map As New Dictionary(Of String, Object)()
                map("BCode") = row("BCode").ToString()
                map("StockName") = row("StockName").ToString()
                map("Catg") = row("Catg").ToString()
                map("SubCatg") = row("SubCatg").ToString()
                map("BrdnName") = row("BrdnName").ToString()
                map("ConsumeUnit") = row("duPriceName").ToString().Trim()
                map("Quantity") = Convert.ToDecimal(row("sQty"))
                map("UnitFactorToBase") = Convert.ToDecimal(row("V2FactorToBase"))
                map("BaseUnit") = row("V2BaseUnit").ToString()
                map("BaseQuantity") = Convert.ToDecimal(row("V2BaseQty"))
                map("dQty") = row("dQty").ToString()
                map("TrackingType") = trackingType
                map("IMEI") = If(trackingType = "IMEI", trackingText, Nothing)
                map("ExpiryDate") = If(trackingType = "EXPIRY", trackingText, Nothing)

                orderList.Add(map)
            Next

            Dim caNo As String = If(LoginStore.Count > 1, LoginStore.Substring(0, 1), LoginStore)
            Dim acNo As String = If(RegAcNo.Count > 1, RegAcNo.Substring(0, 1), RegAcNo)
            Dim prefix As String = If(Std = 2, "DmgV2.", "UsgV2.")

            Dim vNo As String =
            prefix & LoginDate.ToString("yyyyMMdd") & "." &
            acNo & "." & Now.ToString("HHmmssfff") & "." & caNo

            Dim payload As New JObject()
            payload("rkey") = RegKey
            payload("LoginDate") = LoginDate.ToString("yyyy-MM-dd")
            payload("LoginStore") = LoginStore
            payload("Rmk") = Rmk
            payload("Std") = Std
            payload("VNo") = vNo
            payload("RegAcNo") = RegAcNo
            payload("address") = JArray.FromObject(orderList)

            Me.Cursor = Cursors.WaitCursor
            Dim result As Dictionary(Of String, Object) =
            PostJsonToApi("Sale/UsgDmg", payload.ToString())
            Me.Cursor = Cursors.Arrow

            If Not result.ContainsKey("std") OrElse Convert.ToInt32(result("std")) <> 0 Then
                Throw New InvalidOperationException(
                If(result.ContainsKey("message"), result("message").ToString(), "Stock Consume V2 Save Fail!"))
            End If

            SDgv.Rows.Clear()
            dt_Src.Rows.Clear()
            txtClrs_2()

            CustID = 0
            CustName = ""
            UsedPoint = 0
            DoDisEnter = False
            tx_Price.Text = "0"
            tx_Total.Text = "0"
            lbl_Qty.Text = "0"
            txtoPrice.Text = "0"
            txtQty.Text = "0"
            txtGTotal.Text = "0"
            chkSaleFoc.Checked = False
            txtItDiscount.Text = "0"
            txtQty.Enabled = True
            txtBarCode.Focus()

            With FrmComplete
                .lblData.Text = Msg
                .ShowDialog()
            End With

        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            With FrmNoData
                .data_ = ex.Message
                .ShowDialog()
            End With
        End Try
    End Sub


    Public Sub StoreTransfer(ByVal FrmStore As String, ByVal ToStore As String, ByVal Rmk As String, ByVal P_Std As Boolean, ByVal prt As Boolean)
        If Intr_Condi = False Then
            With FrmNoData
                .data_ = "Store Transfer V2 ကို ONLINE mode ဖြင့်သာ သုံးနိုင်ပါသည်။"
                .ShowDialog()
            End With
            Exit Sub
        End If

        If String.Equals(FrmStore, ToStore, StringComparison.OrdinalIgnoreCase) Then
            With FrmNoData
                .data_ = "Source Store နှင့် Destination Store တူနေပါသည်။"
                .ShowDialog()
            End With
            Exit Sub
        End If

        If dt_Src.Rows.Count = 0 Then Exit Sub

        'V2 ONLY:
        'Legacy TblStock.Qty / TblPurchase.FifoQty / old FIFO-LIFO-AVG logic is not used.
        'Every line is resolved to canonical BaseQuantity before API posting.
        For Each row As DataRow In dt_Src.Rows
            If Convert.ToInt32(row("isNoStock")) = 1 OrElse
               row("Services").ToString() = "1" OrElse
               row("Catg").ToString().Equals("Services", StringComparison.OrdinalIgnoreCase) Then
                With FrmNoData
                    .data_ = row("BCode").ToString() & " ကို Store Transfer မလုပ်နိုင်ပါ။ Stock Item သာ Transfer လုပ်နိုင်ပါသည်။"
                    .ShowDialog()
                End With
                Exit Sub
            End If

            RefreshSaleV2Snapshot(row)

            Dim trackingType As String =
                If(dt_Src.Columns.Contains("V2TrackingType"),
                   Convert.ToString(row("V2TrackingType")).Trim().ToUpperInvariant(),
                   "NONE")
            If trackingType = "" Then trackingType = "NONE"

            'Tracked Store Transfer must be implemented on V2 provenance first.
            'Do not fall back to legacy costing.
            If trackingType <> "NONE" Then
                With FrmNoData
                    .data_ = "IMEI / Expiry Store Transfer ကို V2 tracking flow ပြီးမှ ဖွင့်ပါမည်။ Legacy FIFO/LIFO ကို fallback မလုပ်ပါ။"
                    .ShowDialog()
                End With
                Exit Sub
            End If
        Next

        Prt_Vr_DGV_2.Rows.Clear()

        Dim p As Integer = 0
        Dim totalDisplayQty As Double = 0
        Dim lines As New List(Of Dictionary(Of String, Object))()

        For Each row As DataRow In dt_Src.Rows
            Dim map As New Dictionary(Of String, Object)()

            map("BCode") = row("BCode").ToString()
            map("StockName") = row("StockName").ToString()
            map("Store") = FrmStore
            map("TransferUnit") = row("duPriceName").ToString().Trim()
            map("Quantity") = Convert.ToDecimal(row("sQty"))
            map("UnitFactorToBase") = Convert.ToDecimal(row("V2FactorToBase"))
            map("BaseUnit") = row("V2BaseUnit").ToString()
            map("BaseQuantity") = Convert.ToDecimal(row("V2BaseQty"))
            map("TrackingType") = "NONE"
            lines.Add(map)

            totalDisplayQty += Convert.ToDouble(row("sQty"))

            Prt_Vr_DGV_2.Rows.Add()
            Prt_Vr_DGV_2.Rows(p).Cells(0).Value = p + 1
            Prt_Vr_DGV_2.Rows(p).Cells(1).Value = row("BCode").ToString()
            Prt_Vr_DGV_2.Rows(p).Cells(2).Value = row("StockName").ToString()
            Prt_Vr_DGV_2.Rows(p).Cells(3).Value = row("dQty").ToString()
            Prt_Vr_DGV_2.Rows(p).Cells(4).Value = ""
            Prt_Vr_DGV_2.Rows(p).Cells(5).Value = ""
            Prt_Vr_DGV_2.Rows(p).Cells(6).Value = ""
            Prt_Vr_DGV_2.Rows(p).Cells(7).Value = ""
            p += 1
        Next

        Dim CaNo As String = If(LoginStore.Count > 1, LoginStore.Substring(0, 1), LoginStore)
        Dim AcNo As String = If(RegAcNo.Count > 1, RegAcNo.Substring(0, 1), RegAcNo)
        Dim VNo As String = "Trn." & LoginDate & "." & AcNo & "." &
                            Now.TimeOfDay.Hours & Now.TimeOfDay.Minutes & Now.TimeOfDay.Seconds & "." & CaNo

        Try
            Dim payload As New JObject()
            payload("rkey") = RegKey
            payload("LoginDate") = LoginDate.ToString("yyyy-MM-dd")
            payload("Rmk") = Rmk
            payload("FrmStore") = FrmStore
            payload("ToStore") = ToStore
            payload("P_Std") = P_Std
            payload("VNo") = VNo
            payload("RegAcNo") = RegAcNo
            payload("address") = JArray.FromObject(lines)

            Me.Cursor = Cursors.WaitCursor
            Dim result As Dictionary(Of String, Object) =
                PostJsonToApi("Sale/StoreTransfer", payload.ToString())
            Me.Cursor = Cursors.Arrow

            If Not result.ContainsKey("std") Then
                Throw New InvalidOperationException("Store Transfer API response မမှန်ပါ။")
            End If

            If Convert.ToInt32(result("std")) = 0 Then
                If prt Then
                    Print_TransferVou(totalDisplayQty, FrmStore & " to " & ToStore, VNo, Rmk)
                End If

                SDgv.Rows.Clear()
                dt_Src.Rows.Clear()
                txtClrs_2()
                txtBarCode.Focus()

                With FrmComplete
                    .lblData.Text = If(result.ContainsKey("message"),
                                       result("message").ToString(),
                                       "Store Transfer Complete!")
                    .ShowDialog()
                End With
            Else
                With FrmNoData
                    .data_ = If(result.ContainsKey("message"),
                                result("message").ToString(),
                                "Store Transfer Fail!")
                    .ShowDialog()
                End With
            End If

        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            With FrmNoData
                .data_ = ex.Message
                .ShowDialog()
            End With
        End Try
    End Sub
    Private Sub Print_TransferVou(ByVal amt As Double, ByVal RrmTo As String, ByVal vno As String, ByVal Remark As String)
        Dim Lbl_P() As String
        ReDim Lbl_P(9)
        Lbl_P(0) = ""
        Lbl_P(1) = ""
        Lbl_P(2) = ""
        Lbl_P(3) = ""
        Lbl_P(4) = "စုစုပေါင်း Qty"
        Lbl_P(5) = ""
        Lbl_P(6) = ""
        Lbl_P(7) = ""
        Lbl_P(8) = ""
        Lbl_P(9) = ""
        '        P_lbl_5 = Ar_lbl(4)
        VouFooterList = New List(Of Tuple(Of String, String, Boolean))()
        VouFooterList.Add(Tuple.Create("စုစုပေါင်း", Tpc(amt), False))

        Dim Lbl_Dta() As String
        ReDim Lbl_Dta(9)
        Lbl_Dta(0) = ""
        Lbl_Dta(1) = ""
        Lbl_Dta(2) = ""
        Lbl_Dta(3) = ""
        Lbl_Dta(4) = Tp(amt)
        Lbl_Dta(5) = ""
        Lbl_Dta(6) = ""
        Lbl_Dta(7) = ""
        Lbl_Dta(8) = ""
        Lbl_Dta(9) = ""

        Dim V_lbl() As String
        ReDim V_lbl(11)
        V_lbl(0) = Selected_SalePerson 'lblName.Text
        V_lbl(1) = RrmTo   ' "Sale Refund Voucher"
        V_lbl(2) = ""
        V_lbl(3) = vno
        V_lbl(4) = LoginDate & ": " & TimeOfDay()
        V_lbl(5) = RegAcNo
        V_lbl(6) = Remark
        V_lbl(7) = "0"
        V_lbl(8) = ""
        V_lbl(9) = ""
        V_lbl(10) = ""
        Global_Print(Lbl_P, Lbl_Dta, V_lbl, True, x_PrinterName, x_CrPrintVrSize, Selected_SalePerson, 0, "Simple", 0)

    End Sub
    Public Function CallSaveDraft(ByVal val As String, ByVal OdType As String, ByVal CAID As String) As Boolean
        dt_Src.Rows.Clear()
        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("VrNo") = val
        jsonObject("OdType") = OdType
        jsonObject("ReleasedBy") = RegAcNo
        Dim jsonToSend As String = jsonObject.ToString()
        Dim dt As DataTable
        Try
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Sale/CallSaveDraft_2", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                With FrmNoData
                    .data_ = "Error: " & api.Message & " (Code: " & api.ErrorCode & ")"
                    .ShowDialog()
                End With
                'MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Return False
            End If
            ',SrvAID,SrvisTitle
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                For j As Integer = 0 To dt.Rows().Count - 1
                    With dt.Rows(j)
                        dt_Src.Rows.Add(New Object() {dt_Src.Rows.Count + 1, .Item("StockName").ToString, .Item("dQty"), .Item("BCode").ToString,
                                                    .Item("Catg").ToString, .Item("Discount"), .Item("DpyPrice"), .Item("Total").ToString,
                                                 .Item("duPriceName").ToString, .Item("uFormula").ToString, .Item("Store").ToString, .Item("SaleType").ToString,
                                                 .Item("Services").ToString, .Item("CrStd"), .Item("UName").ToString, .Item("sUName").ToString,
                                                .Item("pQty"), .Item("sQty"), .Item("oPrice"), .Item("SaveSuName").ToString, .Item("SaveSuQtyFList").ToString,
                                                .Item("SaveSuQty").ToString, .Item("ExpDate").ToString, .Item("ChkCgPrice"), .Item("SubCatg"), .Item("BrdnName"),
                                                .Item("isConsign"), .Item("TaxRate"), .Item("isFOC"), .Item("LinkItem"), .Item("LinkQty"),
                                                .Item("SrvAID"), .Item("SrvisTitle"), .Item("SrvStaff"), .Item("LinkRemark"), .Item("LinkStaff"), .Item("isNoStock"), .Item("isNoTax")}) 'SrvStaff

                        'Restore the saved V2 snapshot exactly. Do NOT recalculate with current unit settings.
                        Dim nr As DataRow = dt_Src.Rows(dt_Src.Rows.Count - 1)

                        If dt.Columns.Contains("V2BaseUnit") Then
                            nr("V2BaseUnit") = Convert.ToString(.Item("V2BaseUnit"))
                        End If

                        If dt.Columns.Contains("V2UnitFactorToBase") AndAlso .Item("V2UnitFactorToBase") IsNot DBNull.Value Then
                            nr("V2FactorToBase") = CDec(.Item("V2UnitFactorToBase"))
                        ElseIf dt.Columns.Contains("V2FactorToBase") AndAlso .Item("V2FactorToBase") IsNot DBNull.Value Then
                            nr("V2FactorToBase") = CDec(.Item("V2FactorToBase"))
                        Else
                            nr("V2FactorToBase") = 1D
                        End If

                        If dt.Columns.Contains("V2BaseQuantity") AndAlso .Item("V2BaseQuantity") IsNot DBNull.Value Then
                            nr("V2BaseQty") = CDec(.Item("V2BaseQuantity"))
                        ElseIf dt.Columns.Contains("V2BaseQty") AndAlso .Item("V2BaseQty") IsNot DBNull.Value Then
                            nr("V2BaseQty") = CDec(.Item("V2BaseQty"))
                        Else
                            nr("V2BaseQty") = 0D
                        End If

                        nr("V2TrackingType") = If(dt.Columns.Contains("V2TrackingType"), Convert.ToString(.Item("V2TrackingType")), "NONE")
                        nr("V2DiscountSource") = If(dt.Columns.Contains("V2DiscountSource"), Convert.ToString(.Item("V2DiscountSource")), "NONE")
                        nr("V2PriceCurrency") = If(dt.Columns.Contains("V2PriceCurrency"), Convert.ToString(.Item("V2PriceCurrency")), "MMK")

                        If dt.Columns.Contains("V2SourcePrice") AndAlso .Item("V2SourcePrice") IsNot DBNull.Value Then
                            nr("V2SourcePrice") = CDec(.Item("V2SourcePrice"))
                        Else
                            nr("V2SourcePrice") = CDec(.Item("DpyPrice"))
                        End If

                        If dt.Columns.Contains("V2PriceRate") AndAlso .Item("V2PriceRate") IsNot DBNull.Value Then
                            nr("V2PriceRate") = CDec(.Item("V2PriceRate"))
                        Else
                            nr("V2PriceRate") = 1D
                        End If

                        If dt.Columns.Contains("V2LegacyStockAID") AndAlso .Item("V2LegacyStockAID") IsNot DBNull.Value Then
                            nr("V2LegacyStockAID") = CInt(ChangeNumber(.Item("V2LegacyStockAID").ToString()))
                        ElseIf dt.Columns.Contains("V2HoldId") AndAlso .Item("V2HoldId") IsNot DBNull.Value Then
                            Try
                                Dim uv2 As SaleUnitV2Resolved = ResolveSaleUnitV2(Convert.ToString(nr("BCode")), Convert.ToString(nr("duPriceName")))
                                nr("V2LegacyStockAID") = uv2.LegacyStockAID
                            Catch
                                nr("V2LegacyStockAID") = 0
                            End Try
                        End If
                    End With
                Next
                Dim c_ As Integer = ChangeNumber(CAID)
                If c_ > 0 Then
                    CustID = c_
                    'lbl_CustomerName.Text = GetID_to_String_off("Select CName From TblCProfile Where AID = '" & CustID & "' LIMIT 1")
                Else
                    CustID = 0
                    CustName = ""
                    'lbl_CustomerName.Text = ""
                End If

                AddingToDgv()
                txtClrs_2()
                GetTota()
                With FrmNoData
                    .data_ = "Draft Call Complete"
                    .ShowDialog()
                End With
                'MsgBox("Draft Call Complete")
            End If
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            With FrmNoData
                .data_ = ex.Message
                .ShowDialog()
            End With
            Return False
        End Try
        Me.Cursor = Cursors.Arrow
        Return (dt IsNot Nothing AndAlso dt.Rows.Count > 0)
    End Function
    Public Async Sub CallCancelSale(ByVal val As String)
        Try
            dt_Src.Rows.Clear()
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("VNo") = val
            Dim jsonToSend As String = jsonObject.ToString()
            Me.Cursor = Cursors.WaitCursor
            Dim dt As DataTable
            Dim api As ApiResult = Await PostJsonToApi_DT("Sale/FindOneVrNo_ForSaleCancel", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            '        //'SELECT TOP (200) AID, IDate, VNo, Barcode, StockName, Catg, dQty, pQty, Qty, RQty, RpQty, Discount, Price, Store, CID, rKey, 
            'SaleType, AvAID, PPrice, UName, Tax, Counter, Cashier, uFormula, duPriceName, sUName, SaveSuName, 
            '       SaveSuQtyFList, SaveSuQty, ExpDate, VrPaid, Remark, bankName, Staff, ITime, SubCatg, BrdnName, DliAID, 
            'DMenAID, DliCashType, dliRmk, pDate, pTime, isPick, isCrdSale, Device, dueDay, RDate, RRemark, PPriceLP, IMEI, Town, Division,
            '   isConsign, isFOC, FifoPrice, Std_Currency, Currency_Rate, isFIFOUsed, LIFoPrice, isLiFoUsed, SrvStaff, LinkStaff
            'From TblSale
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                '################   Action for cancel sale
                Dim gRtn As String = Edit_Purchaseing(val, dt)
                If gRtn <> "" Then
                    With FrmNoData
                        .data_ = gRtn
                        .ShowDialog()
                    End With
                    'MsgBox(gRtn)
                    Exit Sub
                End If
                '############
                dt_Src.Rows.Clear()
                For j As Integer = 0 To dt.Rows().Count - 1
                    With dt.Rows(j)
                        '.Item("Total") မှားနေ ပြန်စစ်ရန်
                        'Discount - check % or Amount
                        ' Price = DpyPrice (- Discount ?)
                        ' Total =( .Item("Total") *  .Item("Qty"))
                        'SrvAID,SrvisTitle =0
                        ' LinkItem,LinkQty,LinkRemark,LinkStaff - Empty ထည့်ထား
                        '   {"Column 'DpyPrice' does not belong to table ."}
                        'Discount က % ထည့်ပြီး / Tax က Amount ထည့်တာတွေ့ရ
                        'Dim dpy_Sprice As Double = .Item("Price")

                        Dim Dis_Rate As Double = (.Item("Discount") / .Item("Price")) * 100
                        'Dim Dis_ As Double = 0
                        'If is_Foc = 0 Then Dis_ = Dis_Rate
                        'Dim Tax_ As Double = 0
                        'If is_TaxInclude And get_TaxPer > 0 And isNoTax = 0 Then
                        '    Tax_ = (dpy_Sprice * get_TaxPer) / 100
                        'End If
                        Dim ID() As Integer = GetString_to_ID_off3Val("Select CrStd,isNoStock,isNoTax From TblStock Where UPPER(Barcode) like UPPER('" &
                                                                  .Item("Barcode").ToString & "') and UPPER(Store) = UPPER('" & .Item("Store").ToString & "')  LIMIT 1")
                        Dim SrvStd As String = "0"
                        If .Item("Catg").ToString = "Services" Then SrvStd = "1"
                        'dt.Rows(0).Item("Discount") dt.Rows(0).Item("Price")
                        dt_Src.Rows.Add(New Object() {dt_Src.Rows.Count + 1, .Item("StockName").ToString, .Item("dQty"), .Item("Barcode").ToString,
                                                    .Item("Catg").ToString, Dis_Rate, .Item("Price"), (.Item("Price") * .Item("Qty")),
                                                 .Item("duPriceName").ToString, .Item("uFormula").ToString, .Item("Store").ToString, .Item("SaleType").ToString,
                                                 SrvStd, ID(0), .Item("UName").ToString, .Item("sUName").ToString,
                                                .Item("pQty"), .Item("Qty"), .Item("Price"), .Item("SaveSuName").ToString, .Item("SaveSuQtyFList").ToString,
                                                .Item("SaveSuQty").ToString, .Item("ExpDate").ToString, .Item("Price"), .Item("SubCatg"), .Item("BrdnName"),
                                                .Item("isConsign"), .Item("Tax"), .Item("isFOC"), "", "",
                                               0, 0, .Item("SrvStaff"), "", "", ID(1), ID(2)})
                    End With
                Next

                'Dim c_ As Integer = ChangeNumber(dt.Rows(0).Item("CID").ToString)
                'If c_ > 0 Then
                '    CustID = c_
                '    lbl_CustomerName.Text = GetID_to_String_off("Select CName From TblCProfile Where AID = '" & CustID & "' LIMIT 1")
                'Else
                '    CustID = 0
                '    CustName = ""
                '    lbl_CustomerName.Text = ""
                'End If
                AddingToDgv()
                txtClrs_2()
                GetTota()
                With FrmNoData
                    .data_ = "Cancel Sale Complete!"
                    .ShowDialog()
                End With
                'MsgBox("Cancel Sale Complete!")
            End If
        Catch ex As Exception
            With FrmNoData
                .data_ = ex.Message
                .ShowDialog()
            End With
            'MsgBox(ex.Message)
        End Try
        Me.Cursor = Cursors.Arrow
    End Sub
    Public Function Edit_Purchaseing(ByVal b_VNo As String, ByVal dtSale As DataTable) As String
        Try
            If Intr_Condi = True Then
                'Dim DefAmt As Double = 0
                'Dim Store As String = ""
                'ဒီနေရာမှစ၍ API ရေးရန်
                '   //dt_Refund AID,StockName,dQty,UName,Price,oQty,mQty,CID,IDate,Barcode,Store,isFOC,IMEI,StockName_o,PPrice,isConsign,SaveSuName,SaveSuQtyFList
                Dim orderListnew As New List(Of Dictionary(Of String, String))()
                For j As Integer = 0 To dtSale.Rows().Count - 1
                    With dtSale.Rows(j)
                        Dim map As New Dictionary(Of String, String)()
                        map("K_BPrice") = .Item("PPrice").ToString
                        map("K_Bcode") = .Item("Barcode").ToString
                        map("K_Store") = .Item("Store").ToString
                        map("AID") = .Item("AID").ToString
                        map("isConsign") = .Item("isConsign").ToString
                        map("IMEI") = .Item("IMEI").ToString
                        map("ReduceRQty") = .Item("Qty").ToString '  Sale Qty
                        map("pQty") = .Item("pQty").ToString 'ရောင်းထားတဲ့ အတိုင်းနုတ်
                        'ဒီနေရာကျန်
                        orderListnew.Add(map)
                    End With
                Next
                Dim jsonObjectnew As New JObject()
                jsonObjectnew("RegKey") = RegKey
                jsonObjectnew("is_ImeiUsed") = is_ImeiUsed.ToString
                jsonObjectnew("is_ExpiredUsed") = is_ExpiredUsed.ToString
                jsonObjectnew("is_Consigment") = is_Consigment.ToString
                jsonObjectnew("VrNo") = b_VNo
                jsonObjectnew("LoginStore") = LoginStore
                jsonObjectnew("RegAcNo") = RegAcNo
                Dim isFIFO_Lifi As Integer = 0
                If St_GpCalculationType = 2 Then isFIFO_Lifi = 1
                If St_GpCalculationType = 3 Then isFIFO_Lifi = 2
                jsonObjectnew("FifoLifo") = isFIFO_Lifi.ToString
                jsonObjectnew("address") = JArray.FromObject(orderListnew)
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/Action_ForSaleCancel", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        Return ""
                    Else
                        Return responseDictnew("message").ToString()
                    End If
                    '  MsgBox(responseDictnew("message").ToString())
                Else
                    Return "error!"
                End If
            Else

                Return ("Offline mode ဖြင့် သုံးမရပါ")
            End If
        Catch ex As Exception
            Return (ex.Message)
        End Try
    End Function
    Public Function GetVrNo(ByVal i_Std As Integer) As String
        Dim CaNo As String = ""
        If LoginStore.Count > 1 Then
            CaNo = LoginStore.Substring(0, 1)
        Else
            CaNo = LoginStore
        End If
        Dim AcNo As String = ""
        If RegAcNo.Count > 1 Then
            AcNo = RegAcNo.Substring(0, 1)
        Else
            AcNo = RegAcNo
        End If
        Dim StVr As Integer = 1
        Dim Pre_ As String = ""
        Try
            If i_Std = 1 Then
                'Dim a As String = "Select Top(1) StartNum,FORMAT(GETDATE(), 'yyyy-MM-dd') AS FormattedDateTime  From  TblStore  Where rKey = '" & RegKey & "' and Store = N'" & LoginStore & "'"
                'Dim get2() As String = GetData2valFromApi(HttpPrefix &  "/api/Sale/GetVrNo/" & DbName & "/" & RegKey & "/" & LoginStore)

                Dim g1 As Integer = 0
                Dim g2 As String = Today.ToString("yyyy-MM-dd")
                Dim jsonObject As New JObject()
                jsonObject("RegKey") = RegKey
                jsonObject("LoginStore") = LoginStore
                Dim jsonToSend As String = jsonObject.ToString()
                Me.Cursor = Cursors.WaitCursor
                Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Sale/GetVrNo_2", jsonToSend)
                Me.Cursor = Cursors.Arrow
                If api.Success Then
                    g1 = ChangeNumber(api.val_1)
                    g2 = api.val_2
                End If

                StVr = g1 + 1 ' ChangeNumber(get2(0)) + 1
                LoginDate = g2 ' get2(1)
            Else
                StVr = GetString_to_ID_off("Select StartNum From  TblStore  Where  UPPER(Store) = UPPER('" & LoginStore & "') LIMIT 1") + 1
                Pre_ = "off."
            End If
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            Pre_ = "off."
        End Try
        Return Pre_ & LoginDate.ToString("yyyy-MM-dd") & "." & AcNo & "." & Now.TimeOfDay.Hours & Now.TimeOfDay.Minutes & Now.TimeOfDay.Seconds & "." & CaNo & "." & StVr
    End Function
    Public Sub SaveSale_Bak(ByVal P_lbl() As String, ByVal P_Dta() As String, ByVal P_Vr() As String, ByVal Prt As Boolean, ByVal PrtPrv As Boolean,
                        ByVal bankName As String, ByVal _CashAmt As Double, ByVal _BnkAmt As Double, ByVal _CrdAmt As Double, ByVal DliAID As Integer,
                        ByVal DMenAID As Integer, ByVal DliCashType As String, ByVal DeliPick As Integer, ByVal isCrdSale As Integer, ByVal dueDate As String, ByVal _NetCrdSaleAmt As Double)
        Try
            If IsConnectedToInternet() = False And Intr_Condi = True Then
                Dim result As DialogResult = MessageBox.Show("internet connection မရှိပါ/ ပြန်လည်ချိတ်ဆက်ပါ။ Logout လုပ်ပြီး Oflline အရောင်းလုပ်မည် Press(Yes), Internet ရသည်အထိစောင့်နေမည် Press(No)!", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                Select Case result
                    Case DialogResult.Yes
                        Intr_Condi = False
                        End
                    Case DialogResult.No
                        Exit Sub
                End Select
            End If

            Dim isFIFOUsed As Integer = 0
            Dim isLifoUsed As Integer = 0
            'If St_GpCalculationType = 2 Then isFIFOUsed = 1
            If St_GpCalculationType = 3 Then
                isLifoUsed = 1
            Else
                isFIFOUsed = 1
            End If
            Dim SaleTime As String = Now.TimeOfDay.ToString
            Dim pickSql As String = ""
            Dim pickData As String = ""
            Dim dliRmk As String = P_Vr(6)
            Dim dliCTRmk As String = P_Vr(8)
            Dim dueD_Clm As String = ""
            txtBarCode.Enabled = False
            Prt_Vr_DGV_2.Rows.Clear()
            Prt_Vr_DGV.Rows.Clear()
            Dim SaleType As Integer = 1
            If Intr_Condi = False Then SaleType = 2
            P_Vr(3) = GetVrNo(SaleType)

            Dim T_Per As Double = 0
            Dim Di As Double = ChangeNumber(P_Dta(1))
            Dim SrvStd As Boolean = False
            Dim Online_Sale As String = ""
            Dim Offline_Sale As String = ""
            Dim Offline_Sale2 As String = ""
            Dim Sqlite_Qry As String = ""
            Dim orderListnew As New List(Of Dictionary(Of String, String))()
            Dim jsonObjectnew As New JObject()
            For Each row As DataRow In dt_Src.Rows
                Dim map As New Dictionary(Of String, String)()
                map("isFOC") = row("isFOC").ToString()
                map("DpyPrice") = row("DpyPrice").ToString()
                map("Discount") = row("Discount").ToString()
                map("Total") = row("Total").ToString()
                map("sQty") = row("sQty").ToString()
                map("StockName") = row("StockName").ToString()
                map("dQty") = row("dQty").ToString()
                map("pUName") = row("pUName").ToString()
                map("uFormula") = row("uFormula").ToString()
                map("duPriceName") = row("duPriceName").ToString()
                map("sUName") = row("sUName").ToString()
                map("BCode") = row("BCode").ToString()
                map("isConsign") = row("isConsign").ToString()
                map("pQty") = row("pQty").ToString()
                map("oPrice") = row("oPrice").ToString()
                map("TaxRate") = row("TaxRate").ToString()
                map("ExpDate") = row("ExpDate").ToString()
                map("Store") = row("Store").ToString()
                map("Catg") = row("Catg").ToString()
                map("StockName") = row("StockName").ToString()
                map("SaleType") = row("SaleType").ToString()
                map("SaveSuName") = row("SaveSuName").ToString()
                map("SaveSuQtyFList") = row("SaveSuQtyFList").ToString()
                map("SaveSuQty") = row("SaveSuQty").ToString()
                map("SubCatg") = row("SubCatg").ToString()
                map("BrdnName") = row("BrdnName").ToString()
                map("CrStd") = row("CrStd").ToString()
                map("Services") = row("Services").ToString()
                map("LinkItem") = row("LinkItem").ToString()
                map("LinkQty") = row("LinkQty").ToString()
                map("SrvStaff") = row("SrvStaff").ToString()
                map("SrvAID") = row("SrvAID").ToString()
                map("LinkRemark") = row("LinkRemark").ToString()
                map("LinkStaff") = row("LinkStaff").ToString()
                map("isNoStock") = row("isNoStock").ToString()
                map("isNoTax") = row("isNoTax").ToString()

                If row("Services").ToString = "1" And row("SrvAID").ToString = "0" Then
                    Dim Std As String = GetID_to_String_off("SELECT SName FROM TblServices  WHERE UPPER(SName )= UPPER('" &
                                                      row("StockName").ToString & "') LIMIT 1")
                    If Std = "" Then
                        Sqlite_Qry = Sqlite_Qry & "INSERT INTO TblServices (SName,Price,UName) values ('" &
                               row("StockName").ToString & "','" & row("oPrice").ToString & "','" & row("uFormula").ToString & "');"
                        SrvStd = True
                    End If
                End If

                If SaleType = 2 Then
                    If is_ExpiredUsed Then Sqlite_Qry = Sqlite_Qry & GetPPrice_offExp(row("BCode").ToString, row("pQty"), row("Store").ToString, row("ExpDate").ToString)
                    If is_ImeiUsed Then
                        Sqlite_Qry = Sqlite_Qry & "Delete From TblStockIMEI Where  UPPER(IMEI) = UPPER('" & row("ExpDate").ToString & "') and UPPER(Barcode) = UPPER('" &
                          row("BCode").ToString() & "') and UPPER(Store) = UPPER('" + row("Store").ToString() & "');"
                    End If
                    'Sqlite_Qry = Sqlite_Qry & "UPDATE TblStock SET Qty= Qty - '" & row("pQty") & "' WHERE Barcode = '" & row("BCode").ToString & "' and Store = '" &
                    '    row("Store").ToString & "' and CrStd = '" & row("CrStd") & "';"
                End If
                orderListnew.Add(map)
            Next

            jsonObjectnew("rkey") = RegKey
            jsonObjectnew("SaleTime") = SaleTime
            jsonObjectnew("dueDate") = dueDate
            jsonObjectnew("Std_Currency") = Std_Currency.ToString
            jsonObjectnew("LoginStore") = LoginStore
            jsonObjectnew("bankName") = bankName
            jsonObjectnew("LoginCashAccount") = LoginCashAccount
            jsonObjectnew("LoginUser") = RegAcNo
            jsonObjectnew("Selected_SalePerson") = Selected_SalePerson
            jsonObjectnew("DliCashType") = DliCashType
            jsonObjectnew("LoginDate") = LoginDate
            jsonObjectnew("Machinetype") = "Pc"
            jsonObjectnew("isFIFOUsed") = isFIFOUsed.ToString
            jsonObjectnew("isLifoUsed") = isLifoUsed.ToString
            jsonObjectnew("RegAcNo") = RegAcNo
            jsonObjectnew("DoDisEnter") = DoDisEnter
            jsonObjectnew("is_Consigment") = is_Consigment
            jsonObjectnew("is_ExpiredUsed") = is_ExpiredUsed
            jsonObjectnew("is_ImeiUsed") = is_ImeiUsed
            jsonObjectnew("_CashAmt") = _CashAmt
            jsonObjectnew("_BnkAmt") = _BnkAmt
            jsonObjectnew("_NetCrdSaleAmt") = _NetCrdSaleAmt
            jsonObjectnew("Currency_Rate") = Currency_Rate ' isAppInRealWorkflow
            jsonObjectnew("DeliPick") = DeliPick
            jsonObjectnew("isCrdSale") = isCrdSale
            jsonObjectnew("DliAID") = DliAID
            jsonObjectnew("DMenAID") = DMenAID
            jsonObjectnew("CustID") = CustID
            jsonObjectnew("UsedPoint") = UsedPoint
            'jsonObjectnew("Sale_Tax_Amt") = Sale_Tax_ 'Tax ခ ကျသင့်ငွေ
            Dim P_lbllist As New List(Of Dictionary(Of String, String))()
            Dim P_Dtalist As New List(Of Dictionary(Of String, String))()
            Dim P_Vrlist As New List(Of Dictionary(Of String, String))()
            For Each lbl As String In P_lbl
                Dim dict As New Dictionary(Of String, String)()
                dict("Label") = lbl
                P_lbllist.Add(dict)
            Next
            For Each lbl As String In P_Dta
                Dim dict As New Dictionary(Of String, String)()
                dict("Label") = lbl
                P_Dtalist.Add(dict)
            Next
            For Each lbl As String In P_Vr
                Dim dict As New Dictionary(Of String, String)()
                dict("Label") = lbl
                P_Vrlist.Add(dict)
            Next
            jsonObjectnew("P_lbllist") = JArray.FromObject(P_lbllist)
            jsonObjectnew("P_Dtalist") = JArray.FromObject(P_Dtalist)
            jsonObjectnew("P_Vrlist") = JArray.FromObject(P_Vrlist)
            jsonObjectnew("address") = JArray.FromObject(orderListnew)
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            If SaleType = 2 Then Sqlite_Qry = Sqlite_Qry & "Update TblStore Set StartNum = StartNum + '1' where  UPPER(Store) = UPPER('" & LoginStore & "');"
            Dim CompleteStd As Boolean = False
            Select Case SaleType
                Case 1
                    Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/SaveSale", jsonToSendnew)
                    If responseDictnew.ContainsKey("message") Then
                        CompleteStd = responseDictnew("std")
                    End If
                Case 2
                    CompleteStd = SaveOfflineSale(jsonToSendnew, "TblOffSale")
                Case 3
                    Exit Sub
            End Select
            If SaleType = 1 And CompleteStd = False Then
                CompleteStd = SaveOfflineSale(jsonToSendnew, "TblOffSale")
            End If
            '// 0 = Complete
            '  // 1 = Duplicate Voucher No
            '  // Other Number = Query Error
            'end 
            If CompleteStd = True Then
                If Sqlite_Qry <> "" Then CreateTBL_Off(Sqlite_Qry)
                If Prt = True Then
                    AddToVrDGV() 'If dt.Rows(0).Item("L_Tax").ToString <> "" Then VouFooterList.Add(Tuple.Create(dt.Rows(0).Item("L_Tax").ToString, dt.Rows(0).Item("D_Tax").ToString, False))
                    Global_Print(P_lbl, P_Dta, P_Vr, PrtPrv, x_PrinterName, x_CrPrintVrSize, P_Vr(0), 1, x_CrPrintStyle, x_VrInDis) ' Android ကိုပြောရန် empty ဆိုရင် Print မှာ မပါ
                End If
                Dim Chk As Integer = GetString_to_ID_off("Select  AID From TblOffSale Where VrNo IS NOT NULL  LIMIT 1")
                If Chk > 0 Then
                    RunOfflineSaleOnlineAsync()
                End If
                Me.Cursor = Cursors.Arrow
                MsgBox("Sale Complete!")
                SDgv.Rows.Clear()
                dt_Src.Rows.Clear()
                dt_TSUPrice.Rows.Clear()
                If is_ExpiredUsed = True Or is_ImeiUsed = True Then
                    cboExpDate.DataSource = Nothing
                    cboExpDate.Text = ""
                End If
                UsedPoint = 0
                DoDisEnter = False
                txtClrs_2()
                tx_Price.Text = "0"
                tx_Total.Text = "0"
                lbl_Qty.Text = "0"
                txtoPrice.Text = "0"
                txtQty.Text = "0"
                txtGTotal.Text = "0"
                chkSaleFoc.Checked = False
                txtItDiscount.Text = "0"
                txtQty.Enabled = True
                txtClrs_sUnit()
                CustID = 0
                CustName = ""
                If is_SaleFocUsed Then chk_SaleFoc.Checked = False
            Else
                MsgBox("Sale not complete!")
            End If
        Catch Ex As Exception
            MsgBox("Internet connection error. " & Ex.Message)
            Me.Cursor = Cursors.Arrow
        End Try
        Me.Cursor = Cursors.Arrow
        txtBarCode.Enabled = True
        txtBarCode.Text = ""
        txtBarCode.Focus()
    End Sub
    Private ReadOnly _offlineSyncLock As New SemaphoreSlim(1, 1)

    Private Async Sub RunOfflineSaleOnlineAsync()
        Dim chk As Integer = GetString_to_ID_off("SELECT AID FROM TblOffSale WHERE VrNo IS NOT NULL LIMIT 1")
        If chk > 0 Then
            Await Task.Run(Sub()
                               OfflineSaleOnline_Thread()
                           End Sub)
        End If
    End Sub
    'Public Sub OfflineSaleOnline_Thread()
    Public Sub OfflineSaleOnline_Thread()
        If Not _offlineSyncLock.Wait(0) Then Exit Sub
        Try
            SaleV2OfflineSync.SyncPending()
            Using con As New SQLiteConnection(SqLiteconnString)
                'existing legacy sync...

                '    If Not _offlineSyncLock.Wait(0) Then Exit Sub  ' already running
                '   Try
                '       Using con As New SQLiteConnection(SqLiteconnString)
                con.Open()
                Dim dt As New DataTable()
                Using da As New SQLiteDataAdapter("SELECT AID, SvData, VrNo FROM TblOffSale 
                 WHERE VrNo IS NOT NULL AND IFNULL(SvData,'') <> ''
                 ORDER BY AID ASC", con)
                    da.Fill(dt)
                End Using

                For Each r As DataRow In dt.Rows
                    Dim aid As Integer = CInt(r("AID"))
                    Dim jsonStr As String = r("SvData").ToString()
                    Dim completeStd As Boolean = False
                    Try
                        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi_ForSale("Sale/SaveSale", jsonStr, "1")
                        If responseDictnew IsNot Nothing AndAlso
                       responseDictnew.ContainsKey("std") Then
                            completeStd = Convert.ToBoolean(responseDictnew("std"))
                        End If
                        If completeStd = False Then
                            SaveOfflineSale(jsonStr, "TblErrLog")
                        End If
                        Using cmd As New SQLiteCommand("DELETE FROM TblOffSale WHERE AID = @AID", con)
                            cmd.Parameters.AddWithValue("@AID", aid)
                            cmd.ExecuteNonQuery()
                        End Using
                    Catch ex As Exception
                        SaveOfflineSale(jsonStr, "TblErrLog")
                        ' ဒီ row မ delete လုပ်ချင်ရင် ဒီနေရာမှာ delete မလုပ်ပါ
                    End Try
                Next
            End Using
        Catch ex As Exception
            ' log ထည့်သင့်ပါတယ်
        Finally
            _offlineSyncLock.Release()
        End Try
    End Sub
    Public Sub SaveSale(ByVal P_lbl() As String, ByVal P_Dta() As String, ByVal P_Vr() As String, ByVal Prt As Boolean, ByVal PrtPrv As Boolean,
                        ByVal bankName As String, ByVal _CashAmt As Double, ByVal _BnkAmt As Double, ByVal _CrdAmt As Double, ByVal DliAID As Integer,
                        ByVal DMenAID As Integer, ByVal DliCashType As String, ByVal DeliPick As Integer, ByVal isCrdSale As Integer, ByVal dueDate As String, ByVal _NetCrdSaleAmt As Double)
        Try
            'Try
            '    Dim result As SaleV2SubmitResult = SaleV2Submitter.Submit(saleV2Data)
            '    If result.IsSuccess Then
            '        'Existing success / receipt flow
            '        'Clear sale grid only after this point.
            '    Else
            '        With FrmNoData
            '            .data_ = result.Message
            '            .ShowDialog()
            '        End With

            '        Exit Sub
            '    End If

            'Catch ex As Exception
            '    With FrmNoData
            '        .data_ = ex.Message
            '        .ShowDialog()
            '    End With

            '    Exit Sub
            'End Try

            If IsConnectedToInternet() = False And Intr_Condi = True Then
                With FrmYesNoDiaglo
                    .lblStatus.Text = "internet connection မရှိပါ/ ပြန်လည်ချိတ်ဆက်ပါ။ Logout လုပ်ပြီး Oflline အရောင်းလုပ်မည် Press(Yes), Internet ရသည်အထိစောင့်နေမည် Press(No)!"
                    .ShowDialog()
                    If .isYes Then
                        Intr_Condi = False
                        End
                    Else
                        Exit Sub
                    End If
                End With
                'Dim result As DialogResult = MessageBox.Show("internet connection မရှိပါ/ ပြန်လည်ချိတ်ဆက်ပါ။ Logout လုပ်ပြီး Oflline အရောင်းလုပ်မည် Press(Yes), Internet ရသည်အထိစောင့်နေမည် Press(No)!", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                'Select Case result
                '    Case DialogResult.Yes
                '        Intr_Condi = False
                '        End
                '    Case DialogResult.No
                '        Exit Sub
                'End Select
            End If

            Dim isFIFOUsed As Integer = 0
            Dim isLifoUsed As Integer = 0
            'If St_GpCalculationType = 2 Then isFIFOUsed = 1
            If St_GpCalculationType = 3 Then
                isLifoUsed = 1
            Else
                isFIFOUsed = 1
            End If

            Dim SaleTime As String = Now.TimeOfDay.ToString
            Dim pickSql As String = ""
            Dim pickData As String = ""
            Dim dliRmk As String = If(P_Vr IsNot Nothing AndAlso P_Vr.Length > 7, P_Vr(7), "")
            Dim dliCTRmk As String = P_Vr(8)
            Dim dueD_Clm As String = ""
            txtBarCode.Enabled = False
            Prt_Vr_DGV_2.Rows.Clear()
            Prt_Vr_DGV.Rows.Clear()
            Dim SaleType As Integer = 1
            If Intr_Condi = False Then SaleType = 2
            P_Vr(3) = GetVrNo(SaleType)

            Dim T_Per As Double = 0
            Dim Di As Double = ChangeNumber(P_Dta(1))
            Dim SrvStd As Boolean = False
            Dim Online_Sale As String = ""
            Dim Offline_Sale As String = ""
            Dim Offline_Sale2 As String = ""
            Dim Sqlite_Qry As String = ""
            Dim orderListnew As New List(Of Dictionary(Of String, String))()
            Dim jsonObjectnew As New JObject()
            For Each row As DataRow In dt_Src.Rows
                Dim map As New Dictionary(Of String, String)()
                map("isFOC") = row("isFOC").ToString()
                map("DpyPrice") = row("DpyPrice").ToString()
                map("Discount") = row("Discount").ToString()
                map("Total") = row("Total").ToString()
                map("sQty") = row("sQty").ToString()
                map("StockName") = row("StockName").ToString()
                map("dQty") = row("dQty").ToString()
                map("pUName") = row("pUName").ToString()
                map("uFormula") = row("uFormula").ToString()
                map("duPriceName") = row("duPriceName").ToString()
                map("sUName") = row("sUName").ToString()
                map("BCode") = row("BCode").ToString()
                map("isConsign") = row("isConsign").ToString()
                map("pQty") = row("pQty").ToString()
                map("oPrice") = row("oPrice").ToString()
                map("TaxRate") = row("TaxRate").ToString()
                map("ExpDate") = row("ExpDate").ToString()
                map("Store") = row("Store").ToString()
                map("Catg") = row("Catg").ToString()
                map("StockName") = row("StockName").ToString()
                map("SaleType") = row("SaleType").ToString()
                map("SaveSuName") = row("SaveSuName").ToString()
                map("SaveSuQtyFList") = row("SaveSuQtyFList").ToString()
                map("SaveSuQty") = row("SaveSuQty").ToString()
                map("SubCatg") = row("SubCatg").ToString()
                map("BrdnName") = row("BrdnName").ToString()
                map("CrStd") = row("CrStd").ToString()
                map("Services") = row("Services").ToString()
                map("LinkItem") = row("LinkItem").ToString()
                map("LinkQty") = row("LinkQty").ToString()
                map("SrvStaff") = row("SrvStaff").ToString()
                map("SrvAID") = row("SrvAID").ToString()
                map("LinkRemark") = row("LinkRemark").ToString()
                map("LinkStaff") = row("LinkStaff").ToString()
                map("isNoStock") = row("isNoStock").ToString()
                map("isNoTax") = row("isNoTax").ToString()

                If row("Services").ToString = "1" And row("SrvAID").ToString = "0" Then
                    Dim Std As String = GetID_to_String_off("SELECT SName FROM TblServices  WHERE UPPER(SName )= UPPER('" &
                                                      row("StockName").ToString & "') LIMIT 1")
                    If Std = "" Then
                        Sqlite_Qry = Sqlite_Qry & "INSERT INTO TblServices (SName,Price,UName) values ('" &
                               row("StockName").ToString & "','" & row("oPrice").ToString & "','" & row("uFormula").ToString & "');"
                        SrvStd = True
                    End If
                End If

                If SaleType = 2 Then
                    If is_ExpiredUsed Then Sqlite_Qry = Sqlite_Qry & GetPPrice_offExp(row("BCode").ToString, row("pQty"), row("Store").ToString, row("ExpDate").ToString)
                    If is_ImeiUsed Then
                        Sqlite_Qry = Sqlite_Qry & "Delete From TblStockIMEI Where  UPPER(IMEI) = UPPER('" & row("ExpDate").ToString & "') and UPPER(Barcode) = UPPER('" &
                          row("BCode").ToString() & "') and UPPER(Store) = UPPER('" + row("Store").ToString() & "');"
                    End If
                    'Sqlite_Qry = Sqlite_Qry & "UPDATE TblStock SET Qty= Qty - '" & row("pQty") & "' WHERE Barcode = '" & row("BCode").ToString & "' and Store = '" &
                    '    row("Store").ToString & "' and CrStd = '" & row("CrStd") & "';" 
                End If
                orderListnew.Add(map)
            Next

            jsonObjectnew("rkey") = RegKey
            jsonObjectnew("SaleTime") = SaleTime
            jsonObjectnew("dueDate") = dueDate
            jsonObjectnew("Std_Currency") = Std_Currency.ToString
            jsonObjectnew("LoginStore") = LoginStore
            jsonObjectnew("bankName") = bankName
            jsonObjectnew("LoginCashAccount") = LoginCashAccount
            jsonObjectnew("LoginUser") = RegAcNo
            jsonObjectnew("Selected_SalePerson") = Selected_SalePerson
            jsonObjectnew("DliCashType") = DliCashType
            jsonObjectnew("DeliRemark") = If(P_Vr IsNot Nothing AndAlso P_Vr.Length > 7, P_Vr(7), "")
            jsonObjectnew("LoginDate") = LoginDate.ToString("yyyy-MM-dd") 'ဒီနေရာပြင်ရန်
            jsonObjectnew("Machinetype") = "Pc"
            jsonObjectnew("isFIFOUsed") = isFIFOUsed.ToString
            jsonObjectnew("isLifoUsed") = isLifoUsed.ToString
            jsonObjectnew("RegAcNo") = RegAcNo
            jsonObjectnew("DoDisEnter") = DoDisEnter
            jsonObjectnew("is_Consigment") = is_Consigment
            jsonObjectnew("is_ExpiredUsed") = is_ExpiredUsed
            jsonObjectnew("is_ImeiUsed") = is_ImeiUsed
            jsonObjectnew("_CashAmt") = _CashAmt
            jsonObjectnew("_BnkAmt") = _BnkAmt
            jsonObjectnew("_NetCrdSaleAmt") = _NetCrdSaleAmt
            jsonObjectnew("Currency_Rate") = Currency_Rate ' isAppInRealWorkflow
            jsonObjectnew("DeliPick") = DeliPick
            jsonObjectnew("isCrdSale") = isCrdSale
            jsonObjectnew("DliAID") = DliAID
            jsonObjectnew("DMenAID") = DMenAID
            jsonObjectnew("CustID") = CustID
            jsonObjectnew("UsedPoint") = UsedPoint
            Dim P_lbllist As New List(Of Dictionary(Of String, String))()
            Dim P_Dtalist As New List(Of Dictionary(Of String, String))()
            Dim P_Vrlist As New List(Of Dictionary(Of String, String))()
            For Each lbl As String In P_lbl
                Dim dict As New Dictionary(Of String, String)()
                dict("Label") = lbl
                P_lbllist.Add(dict)
            Next
            For Each lbl As String In P_Dta
                Dim dict As New Dictionary(Of String, String)()
                dict("Label") = lbl
                P_Dtalist.Add(dict)
            Next
            For Each lbl As String In P_Vr
                Dim dict As New Dictionary(Of String, String)()
                dict("Label") = lbl
                P_Vrlist.Add(dict)
            Next
            jsonObjectnew("P_lbllist") = JArray.FromObject(P_lbllist)
            jsonObjectnew("P_Dtalist") = JArray.FromObject(P_Dtalist)
            jsonObjectnew("P_Vrlist") = JArray.FromObject(P_Vrlist)
            jsonObjectnew("address") = JArray.FromObject(orderListnew)
            Dim jsonToSendnew As String = jsonObjectnew.ToString()

            Dim useSaleV2 As Boolean = IsSaleV2Phase1Eligible(_BnkAmt, _CrdAmt, DliAID, DMenAID, isCrdSale)
            Dim saleV2Data As SaleV2PostData = Nothing
            If useSaleV2 Then
                'saleV2Data = BuildSaleV2Data(P_Vr(3), DateTime.Now, jsonObjectnew)
                Dim effectivePayments As List(Of SaleV2PaymentData) =
                    BuildEffectiveSaleV2Payments(CDec(_CashAmt), CDec(_BnkAmt), bankName)

                saleV2Data =
                    BuildSaleV2Data(P_Vr(3), LoginDate, jsonObjectnew, effectivePayments)
            End If

            If SaleType = 2 Then Sqlite_Qry = Sqlite_Qry & "Update TblStore Set StartNum = StartNum + '1' where  UPPER(Store) = UPPER('" & LoginStore & "');"

            Dim CompleteStd As Integer = -1
            Select Case SaleType
                Case 1
                    If useSaleV2 Then
                        Dim v2Result As SaleV2SubmitResult = SaleV2Submitter.Submit(saleV2Data)
                        If v2Result.IsSuccess Then
                            CompleteStd = 0
                        Else
                            With FrmNoData
                                .data_ = v2Result.Message
                                .ShowDialog()
                            End With
                            CompleteStd = -1
                        End If
                    Else
                        'Legacy tenants unchanged.
                        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi_ForSale("Sale/SaveSale4", jsonToSendnew, "0")
                        If responseDictnew.ContainsKey("message") Then
                            CompleteStd = Convert.ToInt32(responseDictnew("std"))
                        End If
                    End If
                Case 2
                    If useSaleV2 Then
                        Dim v2Result As SaleV2SubmitResult = SaleV2Submitter.Submit(saleV2Data)
                        If v2Result.IsSuccess Then
                            CompleteStd = 0
                        Else
                            CompleteStd = -1
                        End If
                    Else
                        Dim s As Boolean = SaveOfflineSale(jsonToSendnew, "TblOffSale")
                        If s Then CompleteStd = 0
                    End If

                Case 3
                    Exit Sub
            End Select

            If SaleType = 1 AndAlso CompleteStd <> 0 AndAlso Not useSaleV2 Then
                Dim s1 As Boolean = SaveOfflineSale(jsonToSendnew, "TblOffSale")
                If s1 Then CompleteStd = 0
            End If
            'end 
            If CompleteStd = 0 Then
                If useSaleV2 Then
                    ResetSaleV2ClientRequestId()
                    _saleV2Payments = Nothing
                End If
                If Sqlite_Qry <> "" Then CreateTBL_Off(Sqlite_Qry)
                If Prt = True Then
                    AddToVrDGV() 'If dt.Rows(0).Item("L_Tax").ToString <> "" Then VouFooterList.Add(Tuple.Create(dt.Rows(0).Item("L_Tax").ToString, dt.Rows(0).Item("D_Tax").ToString, False))
                    Global_Print(P_lbl, P_Dta, P_Vr, PrtPrv, x_PrinterName, x_CrPrintVrSize, P_Vr(0), 1, x_CrPrintStyle, x_VrInDis) ' Android ကိုပြောရန် empty ဆိုရင် Print မှာ မပါ
                End If
                Me.Cursor = Cursors.Arrow
                With FrmSaledComplete
                    .lblVrNo.Text = P_Vr(3)
                    .lblCustomer.Text = P_Vr(0)
                    .lblCashBank.Text = bankName
                    .lblDate.Text = P_Vr(4)
                    .lblAmount.Text = P_Dta(4)
                    .ShowDialog()
                End With

                'MsgBox("Sale Complete!")
                SDgv.Rows.Clear()
                dt_Src.Rows.Clear()
                dt_TSUPrice.Rows.Clear()
                If is_ExpiredUsed = True Or is_ImeiUsed = True Then
                    cboExpDate.DataSource = Nothing
                    cboExpDate.Text = ""
                End If
                UsedPoint = 0
                DoDisEnter = False
                txtClrs_2()
                tx_Price.Text = "0"
                tx_Total.Text = "0"
                lbl_Qty.Text = "0"
                txtoPrice.Text = "0"
                txtQty.Text = "0"
                txtGTotal.Text = "0"
                chkSaleFoc.Checked = False
                txtItDiscount.Text = "0"
                txtQty.Enabled = True
                txtClrs_sUnit()
                CustID = 0
                CustName = ""
                Dim Chk As Integer = GetString_to_ID_off("Select  AID From TblOffSale Where VrNo IS NOT NULL  LIMIT 1")
                If Chk > 0 Then
                    If IsConnectedToInternet() And Intr_Condi = True Then
                        RunOfflineSaleOnlineAsync()
                    End If
                End If
                'lbl_CustomerName.Text = ""
                If is_SaleFocUsed Then chk_SaleFoc.Checked = False
            Else
                With FrmNoData
                    .data_ = "Sale not complete! Error No.(" & CompleteStd & ")"
                    .ShowDialog()
                End With
                'MsgBox("Sale not complete! Error No.(" & CompleteStd & ")")
            End If
        Catch Ex As Exception
            With FrmNoData
                .data_ = "Internet connection error. " & Ex.Message
                .ShowDialog()
            End With
            'MsgBox("Internet connection error. " & Ex.Message)
            Me.Cursor = Cursors.Arrow
        End Try
        Me.Cursor = Cursors.Arrow
        txtBarCode.Enabled = True
        txtBarCode.Text = ""
        txtBarCode.Focus()
    End Sub

    Private Function GetPPrice_offExp(ByVal SName As String, ByVal Qty As Double, ByVal Sro As String, ByVal expDt As String) As String
        'Dim RtnLst() As String
        'ReDim RtnLst(1)
        Dim Rtn As String = "Delete From TblPurchasePrice Where Qty <= 0;"
        'Dim RtnPrice As Double = 0
        'Dim LoopCount As Double = 0
        Dim r_ As String = ""
        Dim ExpDo As Integer = 0
        Dim dt As DataTable
        Dim OQty As Double = Qty
        Dim da1 As SQLiteDataAdapter
        Dim ds1 As New DataSet
        Dim Sq_ As String = "Select IFNULL(Qty,0) as Qty,AID,IFNULL(Price,0) as Price,ExpDate from TblPurchasePrice Where UPPER(SName) = UPPER('" & SName & "') and UPPER(Store) = UPPER('" & Sro & "') Order By AID ASC"
        da1 = New SQLiteDataAdapter(Sq_, con_off)
        da1.Fill(ds1, "F")
        dt = ds1.Tables("F")
        If dt.Rows().Count > 0 Then
AA:         Dim qy As String = " AID > '0'"
            Dim expClm As String = ""
            If IsDate(expDt) = True Then
                expClm = expDt
                'Try
                '    Dim dtd() As String = expDt.Split("/")
                '    Dim xmlDate_0 = New DateTime(dtd(2), dtd(1), dtd(0))
                '    expClm = xmlDate_0.ToString("yyyy-MM-dd") '"dd/MM/yyyy")
                'Catch ex As Exception
                '    expClm = expDt
                'End Try
            End If
            If expDt <> "" Then
                If ExpDo = 0 Then
                    qy = " ExpDate = '" & expClm & "'"
                Else
                    qy = " ExpDate <> '" & expClm & "'"
                End If
            End If
            Dim rows As DataRow() = dt.Select(qy)
            For i As Integer = 0 To rows.Count - 1
                If OQty > 0 Then
                    If rows(i).Item("Qty") >= OQty Then
                        If rows(i).Item("Qty") = OQty Then Rtn = Rtn & "Delete From TblPurchasePrice  WHERE AID = '" & rows(i).Item("AID") & "';"
                        If rows(i).Item("Qty") > OQty Then Rtn = Rtn & "UPDATE TblPurchasePrice SET Qty = Round(Qty - '" & OQty & "',5) WHERE AID = '" & rows(i).Item("AID") & "';"
                        Return Rtn
                    Else
                        OQty = OQty - rows(i).Item("Qty")
                        Rtn = Rtn & "Delete From TblPurchasePrice  WHERE AID = '" & rows(i).Item("AID") & "';"
                    End If
                Else
                    'If LoopCount <> 0 Then
                    '    RtnLst(0) = GetString_to_Double_off("Select Top(1) Price from TblPurchasePrice Where UPPER(SName) = UPPER('" & SName & "')and UPPER(Store) = UPPER('" & Sro & "') Order By AID DESC") 'RtnPrice / LoopCount
                    'Else
                    '    RtnLst(0) = RtnPrice
                    'End If
                    Return Rtn
                End If
            Next
        Else
            'RtnLst(0) = GetString_to_Double_off("Select Top(1) Price from TblPurchasePrice Where UPPER(SName) = UPPER('" & SName & "')and UPPER(Store) = UPPER('" & Sro & "') Order By AID DESC")
            'RtnLst(1) = Rtn
            Return Rtn
        End If
        If OQty > 0 Then
            If ExpDo = 0 Then 'IsDate(expDt) = True And
                ExpDo = 1
                GoTo AA
                'Else
                '    'RtnLst(0) = GetString_to_Double_off("Select Top(1) Price from TblPurchasePrice Where UPPER(SName) = UPPER('" & SName & "')and UPPER(Store) = UPPER('" & Sro & "') Order By AID DESC")
                '    RtnLst(1) = Rtn
            End If
        End If
        Return Rtn
    End Function
    Public Sub SetServices(ByVal Qty As Double, ByVal SvName As String, ByVal Sprice As Double, ByVal Uit As String, ByVal D_ As Double,
                           ByVal Srv_AID As Integer, ByVal Srv_isTitle As Integer, ByVal Srv_Staff As String,
                           Optional ByVal SubSrv_AID As Integer = 0,
                           Optional ByVal Srv_Catg As String = "")
        Dim is_Foc As Integer = 0
        If chk_SaleFoc.Checked Then is_Foc = 1
        Dim Sale_Type As String = SelectSaleType()
        txtoPrice.Text = Sprice
        Dim Tax_ As Double = 0
        If is_TaxInclude And get_TaxPer > 0 And is_Foc = 0 Then
            Tax_ = (Sprice * get_TaxPer) / 100
        End If
        sl_SubCatg = "Services"
        sl_BrdnName = "Services"
        SaveToDt(SvName, Qty & " " & Uit, "", "Services", D_, Sprice, "", Sale_Type, "1", 0, Uit, "", Qty, Qty, "", "", "", Tax_, is_Foc,
                 Srv_AID, Srv_isTitle, Srv_Staff, Uit, SubSrv_AID, Srv_Catg)

        txtoPrice.Text = "0"
        txtBcodeEnt.Text = ""
        txtBarCode.Text = ""
        sl_SubCatg = ""
        sl_BrdnName = ""
        gImei = 0
        gExp = 0
        StkQty = 0
        isCong = 0
        isNoStock = 0
        isNoTax = 0
        txtGTotal.Text = "0"
        chkSaleFoc.Checked = False
        txtItDiscount.Text = "0"
        txtQty.Enabled = True
        txtClrs_sUnit()

        txtBarCode.Text = ""
        txtStName.Text = ""
        txtQty.Text = ""
        tx_Price.Text = ""
        txtItDiscount.Text = ""
        txtBarCode.Focus()
    End Sub
    Private Sub txtBarCode_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtBarCode.TextChanged
        If txtBarCode.Text <> "" Then
            Panel3.Visible = True
            Find_List("(UPPER(Barcode) like UPPER('" & txtBarCode.Text & "%') or UPPER(SrtSName) like UPPER('" &
                      txtBarCode.Text & "%'))  and UPPER(Store) = UPPER('" & LoginStore & "')  order by Barcode")
        Else
            Panel3.Visible = False
        End If
    End Sub

    Private Sub Find_List(ByVal v1 As String)
        Try
            DataGridView2.Rows.Clear()
            Dim ds As New DataSet
            ds = New DataSet()
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select * From TblStock Where " & v1 & " LIMIT 100", con_off)
            da.Fill(ds, "A")
            If ds.Tables("A").Rows().Count > 0 Then
                For j As Integer = 0 To ds.Tables("A").Rows().Count - 1
                    DataGridView2.Rows.Add()
                    With ds.Tables("A").Rows(j)
                        DataGridView2.Rows(j).Cells(0).Value = .Item("Barcode").ToString
                        DataGridView2.Rows(j).Cells(1).Value = .Item("StockName").ToString
                        DataGridView2.Rows(j).Cells(2).Value = .Item("Catg").ToString
                        '    Dim CalDta As String = Cal_USaleUnit_Sqlite(.Item("Qty"), .Item("sUName").ToString)
                        DataGridView2.Rows(j).Cells(3).Value = .Item("Catg").ToString ' CalDta
                        DataGridView2.Rows(j).Cells(5).Value = .Item("Store").ToString
                        DataGridView2.Rows(j).Height = 45
                        'j += 1
                    End With
                Next
            Else
                Panel3.Visible = False
            End If
        Catch ex As Exception
            With FrmNoData
                .data_ = "Error : " & ex.Message
                .ShowDialog()
            End With
            'MsgBox("Error : " & ex.Message)
        End Try
    End Sub
    Private Sub DataGridView2_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView2.CellDoubleClick
        Try
            txtBarCode.Text = DataGridView2.CurrentRow.Cells(0).Value
            txtBarCode.Focus()
        Catch ex As Exception
        End Try
        Panel3.Visible = False
    End Sub
    Private Sub DataGridView2_KeyDown(sender As Object, e As KeyEventArgs) Handles DataGridView2.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Try
                    txtBarCode.Text = DataGridView2.CurrentRow.Cells(0).Value
                    txtBarCode.Focus()
                Catch ex As Exception
                End Try
                Panel3.Visible = False
            Case Keys.Up
                If Panel3.Visible = True And DataGridView2.RowCount > 0 And DataGridView2.CurrentRow.Index = 0 Then
                    txtBarCode.Focus()
                End If
        End Select
    End Sub
    Public Sub CustSale()
        If Intr_Condi = True Then
            With FrmSaleByCustomer ' FrmSaleCustomer
                CustID = 0
                .txtFOC.Text = Tp(Sale_Foc_)
                .txtSubTotal.Text = Tp(Sale_SubTotal_)
                .txtDiscount.Text = Tp(Sale_Dis_)
                .txtTotal.Text = Tp(Sale_NetTotal_)
                .txtTax.Text = Tp(Sale_Tax_)
                .txtCash.Text = "0"
                .txtRemain.Text = "0"
                .txtTotalRemain.Text = "0"
                .ShowDialog()
            End With
        Else
            With FrmNoData
                .data_ = "Offline အရောင်းတွင် အကြွေးဖြင့် အရောင်းစာရင်း သွင်းမရပါ"
                .ShowDialog()
            End With
            'MsgBox("Offline အရောင်းတွင် အကြွေးဖြင့် အဝယ်စာရင်း သွင်းမရပါ")
        End If
    End Sub
    Private Sub UCSale_Leave(sender As Object, e As EventArgs) Handles Me.Leave
        Dim p_ As Integer = 0
        If chk_EditItem.Checked = True Then p_ = 1
        Dim e_ As Integer = 0
        'If chkEditPrice.Checked = True Then e_ = 1
        Dim q_ As String = "Update TblConfig Set Valx = '" & p_ & "' Where Title = 'SaleChkQty';Update TblConfig Set Valx = '" & e_ & "' Where Title = 'SaleChkPrice';"
        CreateTBL_Off(q_)
        'CtrlRemove()
    End Sub
    Private Sub LoadQtyChk()
        Dim ckQty_ As Integer = GetString_to_ID_off("Select Valx From TblConfig Where Title = 'SaleChkQty' LIMIT 1")
        If ckQty_ > 0 Then
            chk_EditItem.Checked = True
            tx_Price.ReadOnly = False
            txtQty.Enabled = True
            'tx_Price.Enabled = True
        Else
            txtQty.Enabled = False
            chk_EditItem.Checked = False
            'tx_Price.Enabled = False
            tx_Price.ReadOnly = True
        End If
    End Sub

    'Public Function GetLastUnitName() As String
    '    Dim s1Q As Double = ChangeNumber(txtQty.Text)
    '    Dim s2Q As Double = ChangeNumber(lbl_Unit2.Text)
    '    Dim s3Q As Double = ChangeNumber(lblUnit3.Text)
    '    Dim s4Q As Double = ChangeNumber(lblUnit4.Text)
    '    If s1Q > 0 Then
    '        Return lbl1Unit.Text
    '    End If
    '    If s2Q > 0 Then
    '        Return lbl_2Unit.Text
    '    End If
    '    If s3Q > 0 Then
    '        Return lbl3Unit.Text
    '    End If
    '    If s4Q > 0 Then
    '        Return lbl4Unit.Text
    '    End If
    '    Return ""
    'End Function
    Public Sub getSPrice(ByVal Stype As String)
        'Public SaledUnitQty As Boolean
        'Public SaledUnitPosition As Integer
        'Public SaledUnitName As String
        'Dim lUnit As String = GetLastUnitName()
        If SaledUnitName <> "" And Stype <> "" Then
            Dim rows As DataRow() = dt_TSUPrice.Select(" SUnit = '" & SaledUnitName & "' and Stype = '" & Stype & "'")
            If rows.Count > 0 Then
                tx_Price.Text = rows(0).Item("Amt")
                txtoPrice.Text = rows(0).Item("Amt")
            Else
                dt_TSUPrice.Rows.Clear()
                txtBarCode.Focus()
            End If
        End If
    End Sub
    Private Function RtnSUnitLintl(ByVal SuList As String) As String ', ByVal SuQty As String, ByVal pUnit As String) As String
        Dim Su_List() As String = SuList.Split("¢")
        Dim r1 As String = ""
        Select Case SaledUnitPosition
            Case 1
                r1 = SaledUnitQty & " " & Su_List(0)
            Case 2
                r1 = SaledUnitQty & " " & Su_List(1)
            Case 3
                r1 = SaledUnitQty & " " & Su_List(2)
            Case 4
                r1 = SaledUnitQty & " " & Su_List(3)
        End Select
        Return r1
    End Function
    'If u1Q > 0 Then r1 = r1 & u1Q & " " & Su_List(0)
    'If u2Q > 0 Then
    '    If r1 <> "" Then
    '        r1 = r1 & ", " & u2Q & " " & Su_List(1)
    '    Else
    '        r1 = r1 & u2Q & " " & Su_List(1)
    '    End If
    'End If
    'If u3Q > 0 Then
    '    If r1 <> "" Then
    '        r1 = r1 & ", " & u3Q & " " & Su_List(2)
    '    Else
    '        r1 = r1 & u3Q & " " & Su_List(2)
    '    End If
    'End If
    'If u4Q > 0 Then
    '    If r1 <> "" Then
    '        r1 = r1 & ", " & u4Q & " " & Su_List(3)
    '    Else
    '        r1 = r1 & u4Q & " " & Su_List(3)
    '    End If
    'End If
    'Rtn(0) = r1

    'Dim r2 As String = u1Q & "¢" & u2Q & "¢" & u3Q & "¢" & u4Q
    'Rtn(1) = r2

    'Dim Su_Qty() As String = SuQty.Split("¢")
    'Dim uQty1 As Double = Su_Qty(0)
    'Dim uQty2 As Double = Su_Qty(1)
    'Dim uQty3 As Double = Su_Qty(2)
    'Dim uQty4 As Double = Su_Qty(3)

    'Dim r3 As String = "( ၁ " & pUnit & " = "
    'If uQty1 > 0 Then r3 = r3 & uQty1 & " " & Su_List(0)
    'If uQty2 > 0 Then
    '    If r3 <> "" Then
    '        r3 = r3 & ", " & uQty2 & " " & Su_List(1)
    '    Else
    '        r3 = r3 & uQty2 & " " & Su_List(1)
    '    End If
    'End If
    'If uQty3 > 0 Then
    '    If r3 <> "" Then
    '        r3 = r3 & ", " & uQty3 & " " & Su_List(2)
    '    Else
    '        r3 = r3 & uQty3 & " " & Su_List(2)
    '    End If
    'End If
    'If uQty4 > 0 Then
    '    If r3 <> "" Then
    '        r3 = r3 & ", " & uQty4 & " " & Su_List(3)
    '    Else
    '        r3 = r3 & uQty4 & " " & Su_List(3)
    '    End If
    'End If
    'Rtn(2) = r3 & ")"
    'Return Rtn

    Public Sub Load_Edit_For_Service(ByVal SrvAID As String)
        '  Dim isTitle As Integer = ChangeNumber(SDgv.CurrentRow.Cells(13).Value.ToString)
        'Service တစ်မျိုးထဲ ၂ ကြိမ်ထည့်မရ
        'r("pQty") = pQty
        'r("sQty") = sQty
        Dim rw As Integer = 0
        Dim rows As DataRow() = dt_Src.Select(" SrvAID = '" & SrvAID & "'") '"' and StockName = '" & SDgv.CurrentRow.Cells(2).Value.ToString &
        If rows.Count > 0 Then
            For i As Integer = 0 To rows.Length - 1
                With FrmSetServiceForUpdate
                    If rows(i).Item("SrvisTitle").ToString = "1" Then
                        .cboService.Text = rows(i).Item("StockName").ToString
                        .txtUnit.Text = rows(i).Item("pUName").ToString
                        .SrvAID.Text = SrvAID
                    Else
                        .DGV_SubSrv.Rows.Add()
                        .DGV_SubSrv.Rows(rw).Cells(0).Value = rw + 1
                        .DGV_SubSrv.Rows(rw).Cells(1).Value = rows(i).Item("StockName").ToString.Replace(" - ", "")
                        .DGV_SubSrv.Rows(rw).Cells(2).Value = rows(i).Item("DpyPrice").ToString  'DpyPrice
                        .DGV_SubSrv.Rows(rw).Cells(3).Value = rows(i).Item("pQty").ToString
                        .DGV_SubSrv.Rows(rw).Cells(4).Value = rows(i).Item("pUName").ToString
                        .DGV_SubSrv.Rows(rw).Cells(5).Value = rows(i).Item("SrvStaff").ToString ' cboStaffName.Text
                        rw += 1
                    End If
                End With
            Next
            'Delete From Old
            Dim Dr() As DataRow
            Dr = dt_Src.Select(" SrvAID = '" & SrvAID & "'") '"StockName = '" & SDgv.CurrentRow.Cells(2).Value.ToString & "' and SrvAID = '" & SrvAID & "'")
            For i As Integer = 0 To Dr.Length - 1
                dt_Src.Rows.Remove(Dr(i))
            Next
            dt_Src.AcceptChanges()
            AddingToDgv()
            'End
            FrmSetServiceForUpdate.ShowDialog()
        End If
    End Sub
    Private Sub RmRow()
        Dim Dr() As DataRow
        Dr = dt_Src.Select("BCode = '" & CurrentSelectedRow.Cells(1).Value.ToString & "'")
        For i As Integer = 0 To Dr.Length - 1
            If Dr(i).Item("BCode") = CurrentSelectedRow.Cells(1).Value.ToString Then
                dt_Src.Rows.Remove(Dr(i))
                Exit For
            End If
        Next
    End Sub
    Private Sub GetTota()
        Sale_SubTotal_ = 0
        Sale_Foc_ = 0
        Sale_Dis_ = 0
        Sale_tQty = 0
        Sale_Tax_ = 0
        For j As Integer = 0 To dt_Src.Rows.Count - 1
            With dt_Src.Rows(j)
                If .Item("isFOC") = 1 Then
                    Sale_Foc_ += .Item("DpyPrice") * .Item("sQty")
                Else
                    Sale_SubTotal_ += .Item("DpyPrice") * .Item("sQty")
                    Dim DRate As Double = ((.Item("DpyPrice") * ChangeNumber(.Item("Discount").ToString)) / 100)
                    Sale_Dis_ += (DRate * .Item("sQty"))
                End If
                Sale_tQty += .Item("sQty")
                If is_TaxInclude And get_TaxPer > 0 And .Item("isFOC") = 0 And .Item("isNoTax") = 0 Then
                    Sale_Tax_ += ((.Item("DpyPrice") * get_TaxPer) / 100) * .Item("sQty")
                End If
            End With
        Next
        lbl_Qty.Text = Tp(Sale_tQty)

        If RegKey.Equals("mPosReg7766", StringComparison.OrdinalIgnoreCase) Then
            'Keep POS display, F1/F2/F3/F7 payment amounts, legacy bridge totals
            'and Sale V2 API totals on one MMK-rounded source of truth.
            Sale_SubTotal_ = CDbl(GetSaleV2CanonicalSubTotal())
            Sale_Dis_ = CDbl(RoundSaleMoneyV2(CDec(Sale_Dis_)))
            Sale_Tax_ = CDbl(RoundSaleMoneyV2(CDec(Sale_Tax_)))
            Sale_NetTotal_ = CDbl(GetSaleV2CanonicalGrandTotal())
        Else
            Sale_NetTotal_ = (Sale_SubTotal_ + Sale_Tax_) - (Sale_Dis_)
        End If

        tx_Total.Text = Tp(Sale_NetTotal_)
        SendDisplay(Sale_NetTotal_, Sale_tQty)
    End Sub
    Public Sub AddingToDgv()
        Try
            SDgv.Rows.Clear()
            For j As Integer = 0 To dt_Src.Rows.Count - 1
                SDgv.Rows.Add()
                With SDgv.Rows(j)
                    .Cells(0).Value = j + 1
                    .Cells(1).Value = dt_Src.Rows(j).Item("BCode")
                    Dim stName As String = dt_Src.Rows(j).Item("StockName").ToString
                    If dt_Src.Rows(j).Item("isFOC") = 1 Then stName = stName & " (FOC)"
                    .Cells(2).Value = stName
                    .Cells(3).Value = dt_Src.Rows(j).Item("StockQty")
                    .Cells(3).Style.ForeColor = Color.FromArgb(125, 125, 125)
                    .Cells(4).Value = dt_Src.Rows(j).Item("dQty")
                    .Cells(5).Value = dt_Src.Rows(j).Item("ExpDate")
                    .Cells(6).Value = dt_Src.Rows(j).Item("duPriceName")
                    .Cells(7).Value = dt_Src.Rows(j).Item("DpyPrice")
                    Dim DRate As Double = 0
                    If dt_Src.Rows(j).Item("isFOC") = 0 Then DRate = ((dt_Src.Rows(j).Item("DpyPrice") * ChangeNumber(dt_Src.Rows(j).Item("Discount").ToString)) / 100)
                    .Cells(8).Value = (DRate * dt_Src.Rows(j).Item("sQty"))
                    .Cells(9).Value = dt_Src.Rows(j).Item("Total") - (DRate * dt_Src.Rows(j).Item("sQty"))
                    .Cells(10).Value = dt_Src.Rows(j).Item("uFormula")
                    .Cells(11).Value = dt_Src.Rows(j).Item("sQty")
                    .Cells(12).Value = dt_Src.Rows(j).Item("Catg")
                    .Cells(13).Value = dt_Src.Rows(j).Item("SrvAID")
                    .Cells(14).Value = dt_Src.Rows(j).Item("SrvisTitle")
                    .Height = 50
                End With
            Next
            GetTota()
            txtQty.Enabled = True
        Catch ex As Exception

        End Try
    End Sub
    Public Function GetSingleQty(qty() As Double) As Double
        Dim count As Integer = 0
        Dim amount As Double = 0
        For Each q As Double In qty
            If q > 0 Then
                count += 1
                amount = q
                If count > 1 Then
                    Return 0
                End If
            End If
        Next
        If count = 1 Then
            Return amount
        End If
        Return 0
    End Function
    Private Sub CalAmount()
        'SaledUnitQty = ChangeNumber(txtQty.Text)
        Dim s1Q As Double = 0 'ChangeNumber(txtQty.Text)
        Dim s2Q As Double = 0 ' ChangeNumber(lbl_Unit2.Text)
        Dim s3Q As Double = 0 'ChangeNumber(lblUnit3.Text)
        Dim s4Q As Double = 0 ' ChangeNumber(lblUnit4.Text)

        Select Case SaledUnitPosition
            Case 1
                s1Q = SaledUnitQty
            Case 2
                s2Q = SaledUnitQty
            Case 3
                s3Q = SaledUnitQty
            Case 4
                s4Q = SaledUnitQty
        End Select
        Dim d_ As Double = ChangeNumber(txtItDiscount.Text)

        If ChkDisPercent.Checked Then
            Dim DisRate As Double = d_
            d_ = (Sale_SubTotal_ * DisRate) / 100
        End If
        Dim SaleType As String = SelectSaleType()
        Dim qty() As Double = {s1Q, s2Q, s3Q, s4Q}
        Dim result = GetSingleQty(qty) ' IsSingleQty(qty)
        If result > 0 Then
            Dim t_ As Double = result * (ChangeNumber(tx_Price.Text))
            Dim dAmt_ As Double = (t_ * d_) / 100
            txtGTotal.Text = Tp(t_ - dAmt_)
        Else
            Dim t_ As Double = 0
            Select Case SaledUnitPosition
                Case 1
                    If s1Q > 0 Then
                        Dim rows As DataRow() = dt_TSUPrice.Select(" SUnit = '" & SaledUnitName & "' and Stype = '" & SaleType & "'")
                        If rows.Count > 0 Then
                            t_ += rows(0).Item("Amt") * s1Q
                        End If
                    End If
                Case 2
                    If s2Q > 0 Then
                        Dim rows As DataRow() = dt_TSUPrice.Select(" SUnit = '" & SaledUnitName & "' and Stype = '" & SaleType & "'")
                        If rows.Count > 0 Then
                            t_ += rows(0).Item("Amt") * s2Q
                        End If
                    End If
                Case 3
                    If s3Q > 0 Then
                        Dim rows As DataRow() = dt_TSUPrice.Select(" SUnit = '" & SaledUnitName & "' and Stype = '" & SaleType & "'")
                        If rows.Count > 0 Then
                            t_ += rows(0).Item("Amt") * s3Q
                        End If
                    End If
                Case 4
                    If s4Q > 0 Then
                        Dim rows As DataRow() = dt_TSUPrice.Select(" SUnit = '" & SaledUnitName & "' and Stype = '" & SaleType & "'")
                        If rows.Count > 0 Then
                            t_ += rows(0).Item("Amt") * s4Q
                        End If
                    End If
            End Select
            'If s1Q > 0 Then
            '    Dim rows As DataRow() = dt_TSUPrice.Select(" SUnit = '" & lbl1Unit.Text & "' and Stype = '" & SaleType & "'")
            '    If rows.Count > 0 Then
            '        t_ += rows(0).Item("Amt") * s1Q
            '    End If
            'End If

            'If s2Q > 0 Then
            '    Dim rows As DataRow() = dt_TSUPrice.Select(" SUnit = '" & lbl2Unit.Text & "' and Stype = '" & SaleType & "'")
            '    If rows.Count > 0 Then
            '        t_ += rows(0).Item("Amt") * s2Q
            '    End If
            'End If

            'If s3Q > 0 Then
            '    Dim rows As DataRow() = dt_TSUPrice.Select(" SUnit = '" & lbl3Unit.Text & "' and Stype = '" & SaleType & "'")
            '    If rows.Count > 0 Then
            '        t_ += rows(0).Item("Amt") * s3Q
            '    End If
            'End If

            'If s4Q > 0 Then
            '    Dim rows As DataRow() = dt_TSUPrice.Select(" SUnit = '" & lbl4Unit.Text & "' and Stype = '" & SaleType & "'")
            '    If rows.Count > 0 Then
            '        t_ += rows(0).Item("Amt") * s4Q
            '    End If
            'End If
            Dim dAmt_ As Double = (t_ * d_) / 100
            txtGTotal.Text = Tp(t_ - dAmt_)
        End If
    End Sub
    Public Function GetLastUnitPosition(ParamArray qty() As Double) As Boolean
        If qty(0) > 0 And qty(1) = 0 And qty(2) = 0 And qty(3) = 0 Then
            Return True
        Else
            Return False
        End If
    End Function
    'Private Function getUnit_(ByVal p As Integer)
    '    Dim rtn As String = ""
    '    Select Case p
    '        Case 0
    '            Return lbl1Unit.Text
    '        Case 1
    '            Return lbl_2Unit.Text
    '        Case 2
    '            Return lbl3Unit.Text
    '        Case 3
    '            Return lbl4Unit.Text
    '    End Select
    '    Return rtn
    'End Function
    'Public Function IsSingleQty(qty() As Double) As Boolean
    '    Return qty.Count(Function(x) x > 0) <= 1
    'End Function
    Public Function IsSingleQty(qty() As Double) As Boolean
        Dim count As Integer = 0
        For Each q As Double In qty
            If q > 0 Then
                count += 1
                If count > 1 Then
                    Return False
                End If
            End If
        Next
        Return True
    End Function
    Private Sub AddToSell()
        SaledUnitQty = ChangeNumber(txtQty.Text)
        Dim s1Q As Double = 0 'ChangeNumber(txtQty.Text)
        Dim s2Q As Double = 0 ' ChangeNumber(lbl_Unit2.Text)
        Dim s3Q As Double = 0 'ChangeNumber(lblUnit3.Text)
        Dim s4Q As Double = 0 ' ChangeNumber(lblUnit4.Text)
        Select Case SaledUnitPosition
            Case 1
                s1Q = SaledUnitQty
            Case 2
                s2Q = SaledUnitQty
            Case 3
                s3Q = SaledUnitQty
            Case 4
                s4Q = SaledUnitQty
            Case Else
                If SaledUnitPosition = 0 And is_ImeiUsed Then
                    s1Q = SaledUnitQty
                End If
        End Select
        Dim qty() As Double = {s1Q, s2Q, s3Q, s4Q}
        Dim result = IsSingleQty(qty)
        'Dim result = GetSingleQty(qty) ' IsSingleQty(qty)
        For i As Integer = 0 To qty.Length - 1
            If qty(i) > 0 Then
                Dim rtn() As Double = {0, 0, 0, 0}
                rtn(i) = qty(i)
                If AddtoSell_MoreOne(SaledUnitName, result, rtn) = False Then
                    Exit For
                End If
            End If
        Next
        AddToSellClrs()
    End Sub
    Public Function Cal_PurchaseTotal_2(ByVal q1 As Double, ByVal q2 As Double, ByVal q3 As Double, ByVal q4 As Double, ParamArray qty() As Double) As Double ', ByVal Su_Qty As Double
        Dim s1Q As Double = qty(0) ' ChangeNumber(txtQty.Text)
        Dim s2Q As Double = qty(1) ' ChangeNumber(lbl_Unit2.Text)
        Dim s3Q As Double = qty(2) 'ChangeNumber(lblUnit3.Text)
        Dim s4Q As Double = qty(3) 'ChangeNumber(lblUnit4.Text)

        Dim u1TotalQ As Double = 0
        'အားလုံးကို unit 1 Qty ပြောင်းပြီး (အဝယ် ၁ မှာရှိတဲ့ unit 1 ပမာဏနှင့်မြောက်)
        If q1 > 0 And s1Q > 0 Then u1TotalQ += s1Q
        If q2 > 0 And s2Q > 0 Then u1TotalQ += (s2Q / q2)
        If q3 > 0 And s3Q > 0 Then u1TotalQ += (s3Q / (q2 * q3))
        If q4 > 0 And s4Q > 0 Then u1TotalQ += (s4Q / (q2 * q3 * q4))
        Dim Rtn As Double = u1TotalQ / q1
        Return Rtn
    End Function
    Public Function Cal_SaleTotal_2(ByVal q1 As Double, ByVal q2 As Double, ByVal q3 As Double, ByVal q4 As Double, ByVal Su_Qty As Double, ParamArray qty() As Double) As Double
        Dim u1Q As Double = qty(0) 'ChangeNumber(txtQty.Text)
        Dim u2Q As Double = qty(1) 'ChangeNumber(lbl_Unit2.Text)
        Dim u3Q As Double = qty(2) 'ChangeNumber(lblUnit3.Text)
        Dim u4Q As Double = qty(3) ' ChangeNumber(lblUnit4.Text)
        Dim Rtn As Double = 0 'u1Q * (SuPrice / q1)
        Select Case Su_Qty
            Case 1
                If q1 > 0 And u1Q > 0 Then Rtn += u1Q
                If q2 > 0 And u2Q > 0 Then Rtn += (u2Q / q2)
                If q3 > 0 And u3Q > 0 Then Rtn += u3Q / (q2 * q3)
                If q4 > 0 And u4Q > 0 Then Rtn += u4Q / (q2 * q3 * q4)
            Case 2
                If q1 > 0 And u1Q > 0 Then Rtn += u1Q * q2
                If q2 > 0 And u2Q > 0 Then Rtn += u2Q
                If q3 > 0 And u3Q > 0 Then Rtn += (u3Q / q3)
                If q4 > 0 And u4Q > 0 Then Rtn += u4Q / (q3 * q4)
            Case 3
                If q1 > 0 And u1Q > 0 Then Rtn += (u1Q * q2) * q3
                If q2 > 0 And u2Q > 0 Then Rtn += u2Q * q3
                If q3 > 0 And u3Q > 0 Then Rtn += u3Q
                If q4 > 0 And u4Q > 0 Then Rtn += (u4Q / q4)
            Case 4
                If q1 > 0 And u1Q > 0 Then Rtn += ((u1Q * q2) * q3) * q4
                If q2 > 0 And u2Q > 0 Then Rtn += (u2Q * q3) * q4
                If q3 > 0 And u3Q > 0 Then Rtn += u3Q * q4
                If q4 > 0 And u4Q > 0 Then Rtn += u4Q
        End Select
        Return Rtn
    End Function
    Private Function RtnSUnitLintl_2(ByVal SuList As String, ByVal SuQty As String, ByVal pUnit As String, ParamArray qty() As Double) As Array
        Dim Rtn() As String
        ReDim Rtn(3)
        Dim Su_List() As String = SuList.Split("¢")

        Dim u1Q As Double = qty(0) ' ChangeNumber(txtQty.Text)
        Dim u2Q As Double = qty(1) '  ChangeNumber(lbl_Unit2.Text)
        Dim u3Q As Double = qty(2) '  ChangeNumber(lblUnit3.Text)
        Dim u4Q As Double = qty(3) '  ChangeNumber(lblUnit4.Text)
        Dim SaleOne As String = ""
        Dim r1 As String = ""
        If u1Q > 0 Then
            r1 = r1 & u1Q & " " & Su_List(0)
            SaleOne = Su_List(0)
        End If
        If u2Q > 0 Then
            SaleOne = Su_List(1)
            If r1 <> "" Then
                r1 = r1 & ", " & u2Q & " " & Su_List(1)
            Else
                r1 = r1 & u2Q & " " & Su_List(1)
            End If
        End If
        If u3Q > 0 Then
            SaleOne = Su_List(2)
            If r1 <> "" Then
                r1 = r1 & ", " & u3Q & " " & Su_List(2)
            Else
                r1 = r1 & u3Q & " " & Su_List(2)
            End If
        End If
        If u4Q > 0 Then
            SaleOne = Su_List(3)
            If r1 <> "" Then
                r1 = r1 & ", " & u4Q & " " & Su_List(3)
            Else
                r1 = r1 & u4Q & " " & Su_List(3)
            End If
        End If
        Rtn(0) = r1
        Rtn(3) = SaleOne
        Dim r2 As String = u1Q & "¢" & u2Q & "¢" & u3Q & "¢" & u4Q
        Rtn(1) = r2

        Dim Su_Qty() As String = SuQty.Split("¢")
        Dim uQty1 As Double = Su_Qty(0)
        Dim uQty2 As Double = Su_Qty(1)
        Dim uQty3 As Double = Su_Qty(2)
        Dim uQty4 As Double = Su_Qty(3)

        Dim r3 As String = "( ၁ " & pUnit & " = "
        If uQty1 > 0 Then r3 = r3 & uQty1 & " " & Su_List(0)
        If uQty2 > 0 Then
            If r3 <> "" Then
                r3 = r3 & ", " & uQty2 & " " & Su_List(1)
            Else
                r3 = r3 & uQty2 & " " & Su_List(1)
            End If
        End If
        If uQty3 > 0 Then
            If r3 <> "" Then
                r3 = r3 & ", " & uQty3 & " " & Su_List(2)
            Else
                r3 = r3 & uQty3 & " " & Su_List(2)
            End If
        End If
        If uQty4 > 0 Then
            If r3 <> "" Then
                r3 = r3 & ", " & uQty4 & " " & Su_List(3)
            Else
                r3 = r3 & uQty4 & " " & Su_List(3)
            End If
        End If
        Rtn(2) = r3 & ")"
        Return Rtn
    End Function
    Private Function AddtoSell_MoreOne(ByVal u_ As String, ByVal isOneItem As Boolean, ParamArray u_qty() As Double) As Boolean 'ByVal isOneItem As Boolean,
        Try
            Dim SaleType As String = SelectSaleType()
            If txtBcodeEnt.Text <> "" Then
                Dim rows As DataRow() = dt_TSUPrice.Select(" SUnit = '" & u_ & "' and Stype = '" & SaleType & "'") 'Card လက်လီ
                If rows.Count > 0 Then
                    Dim Su_Qty() As String = rows(0).Item("SuQty").ToString.Split("¢")

                    Dim dpy_Sprice As Double = ChangeNumber(tx_Price.Text)
                    If isOneItem = False Then dpy_Sprice = rows(0).Item("Amt") 'ကြားထဲက ဟာဖောက်ရောင်းတဲ့ condition

                    Dim pQty As Double = Cal_PurchaseTotal_2(Su_Qty(0), Su_Qty(1), Su_Qty(2), Su_Qty(3), u_qty) 'ok
                    Dim is_Foc As Integer = 0
                    Dim t_sQty As Double = Cal_SaleTotal_2(Su_Qty(0), Su_Qty(1), Su_Qty(2), Su_Qty(3), rows(0).Item("SuQtyOne"), u_qty)
                    Dim Q_Sp As Double = dpy_Sprice
                    If pQty <= 0 Then
                        MsgBox("Invalid Qty!")
                        txtBarCode.Focus()
                        Return False
                    End If
                    If chk_SaleFoc.Checked Then is_Foc = 1

                    Dim Dis_Rate As Double = ChangeNumber(txtItDiscount.Text)
                    Dim Dis_ As Double = 0
                    'Discount % New
                    If ChkDisPercent.Checked Then
                        Dim DisRate As Double = Dis_Rate
                        Dis_Rate = (UCSale.Sale_SubTotal_ * DisRate) / 100
                    End If
                    'End Discount %
                    If is_Foc = 0 Then Dis_ = Dis_Rate

                    Dim Tax_ As Double = 0
                    If is_TaxInclude And get_TaxPer > 0 And is_Foc = 0 And isNoTax = 0 Then
                        Tax_ = (dpy_Sprice * get_TaxPer) / 100
                    End If

                    Dim Get_Lst() As String = RtnSUnitLintl_2(rows(0).Item("SuList").ToString, rows(0).Item("SuQty").ToString, rows(0).Item("UName").ToString, u_qty)
                    Dim dQty As String = Get_Lst(0)
                    Dim SaveSuName As String = rows(0).Item("SuList").ToString
                    Dim SaveSuQtyFList As String = rows(0).Item("SuQty").ToString
                    Dim SaveSuQty As String = Get_Lst(1)
                    Dim u_Formula As String = Get_Lst(2)
                    Dim SaleOne_Unit As String = Get_Lst(3)
                    With rows(0)
                        SaveToDt(.Item("StockName").ToString, dQty, .Item("Barcode").ToString, .Item("Catg").ToString, Dis_, dpy_Sprice,
                                 u_Formula, SaleType, "0", .Item("CrStd"), .Item("UName").ToString, .Item("SaveSunit").ToString,
                            pQty, t_sQty, SaveSuName, SaveSuQtyFList, SaveSuQty, Tax_, is_Foc, 0, 0, "", SaleOne_Unit)
                    End With

                Else
                    txtBcodeEnt.Text = ""
                    txtBarCode.Focus()
                    With FrmNoData
                        .data_ = "Enter in Barcode Textbox again!"
                        .ShowDialog()
                    End With
                    'MsgBox("Enter in Barcode Textbox again!")
                    Return False
                End If
            End If

        Catch ex As Exception
            Return False
        End Try
        Return True
    End Function
    Private Sub AddToSellClrs()
        _currentPromotionDiscountRate = 0D
        _discountEditedByUser = False
        sl_SubCatg = ""
        sl_BrdnName = ""
        dt_TSUPrice.Rows.Clear()
        txtBcodeEnt.Text = ""
        tx_ExpDate.Text = ""
        tx_ExpQty.Text = ""
        gImei = 0
        gExp = 0
        StkQty = 0
        isCong = 0
        isNoStock = 0
        isNoTax = 0
        txtBarCode.Text = ""
        txtStName.Text = ""
        txtQty.Text = ""
        tx_Price.Text = ""
        txtItDiscount.Text = ""
        txtGTotal.Text = ""
        chkSaleFoc.Checked = False
        lblAdd.Visible = False
        txtClrs_sUnit()
        txtBarCode.Focus()
    End Sub
    Private Class SaleUnitV2Resolved
        Public Property LegacyStockAID As Integer
        Public Property BaseUnit As String
        Public Property FactorToBase As Decimal
    End Class

    Private Function ResolveSaleUnitV2(
    ByVal barcode As String,
    ByVal saleUnit As String
) As SaleUnitV2Resolved

        Using con As New SQLiteConnection(SqLiteconnString)
            con.Open()

            Const sql As String =
            "SELECT " &
            " c.LegacyStockAID," &
            " c.BaseUnit," &
            " d.FactorToBase " &
            "FROM ItemUnitConfigV2 c " &
            "INNER JOIN UnitConversionDetailV2 d " &
            " ON d.UnitProfileId=c.UnitProfileId " &
            " AND d.TenantKey=c.TenantKey " &
            "WHERE c.TenantKey=@TenantKey " &
            " AND UPPER(c.StoreName)=UPPER(@StoreName) " &
            " AND UPPER(c.Barcode)=UPPER(@Barcode) " &
            " AND UPPER(d.UnitName)=UPPER(@SaleUnit) " &
            " AND c.IsActive=1 " &
            " AND c.IsValid=1 " &
            " AND d.IsActive=1 " &
            "LIMIT 1;"

            Using cmd As New SQLiteCommand(sql, con)
                cmd.Parameters.AddWithValue("@TenantKey", RegKey)
                cmd.Parameters.AddWithValue("@StoreName", LoginStore)
                cmd.Parameters.AddWithValue("@Barcode", barcode.Trim())
                cmd.Parameters.AddWithValue("@SaleUnit", saleUnit.Trim())

                Using rd As SQLiteDataReader = cmd.ExecuteReader()
                    If Not rd.Read() Then
                        Throw New InvalidOperationException(
                        barcode & " / " & saleUnit &
                        " Unit Conversion V2 config မတွေ့ပါ။")
                    End If

                    Dim result As New SaleUnitV2Resolved()

                    result.LegacyStockAID =
                    Convert.ToInt32(rd("LegacyStockAID"))

                    result.BaseUnit =
                    Convert.ToString(rd("BaseUnit")).Trim()

                    result.FactorToBase =
                    Convert.ToDecimal(rd("FactorToBase"))

                    If result.BaseUnit = "" Then
                        Throw New InvalidOperationException(
                        barcode & " BaseUnitV2 မရှိပါ။")
                    End If

                    If result.FactorToBase <= 0D Then
                        Throw New InvalidOperationException(
                        barcode & " FactorToBase မမှန်ပါ။")
                    End If

                    Return result
                End Using
            End Using
        End Using
    End Function
    Private Sub SaveToDt(ByVal StName As String, ByVal dQty As String, ByVal BCode As String, ByVal StCatg As String, ByVal Dis As Double,
                         ByVal DpyPrice As Double, ByVal uFormula As String, ByVal SType As String, ByVal SrvStd As String,
                 ByVal CStd As Integer, ByVal pUnit As String, ByVal sUnit As String, ByVal pQty As Double, ByVal sQty As Double,
                 ByVal SaveSuName As String, ByVal SaveSuQtyFList As String, ByVal SaveSuQty As String, ByVal Tax_Rate As Double, ByVal isFOC As Integer,
                         ByVal SrvAID As Integer, ByVal SrvisTitle As Integer, ByVal SrvStaff As String, ByVal SaleOneUnit As String,
                         Optional ByVal SubServiceAID As Integer = 0,
                         Optional ByVal ServiceCategorySnapshot As String = "") 'SrvAID, SrvisTitle,SrvStaff)
        If LoginStore = "" Then
            MsgBox("Select Store!")
            Exit Sub
        End If

        If is_ExpiredUsed AndAlso is_ImeiUsed Then
            Throw New InvalidOperationException(
                "IMEI နှင့် Expiry Date ကို တစ်ပြိုင်နက်တည်း သုံးလို့မရပါ။ Setting မှာ တစ်ခုသာရွေးပါ။")
        End If

        If is_StockQtyNoSale = False And StCatg <> "Services" And isNoStock = 0 And Intr_Condi Then
            If StkQty < pQty Then
                With frmQtyNotEnoung
                    .lblData.Text = "အရေအတွက် မလုံလောက်ပါ - လက်ကျန် (" & StkQty & " " & pUnit & ")"
                    .ShowDialog()
                End With
                Exit Sub
            End If
        End If
        Dim exp_Imei As String = ""
        If is_ImeiUsed = True Then
            exp_Imei = cboExpDate.Text
            If cboExpDate.Items.Count > 0 And exp_Imei = "" Then
                'MsgBox("Select IMEI!")
                With FrmNoData
                    .data_ = "Select IMEI!"
                    .ShowDialog()
                End With
                Exit Sub
            End If
        ElseIf is_ExpiredUsed = True Then
            exp_Imei = tx_ExpDate.Text
            If exp_Imei = "0" Then exp_Imei = ""
            If cboExpDate.Items.Count > 0 And exp_Imei = "" Then
                'MsgBox("Select Expired Date!")
                With FrmNoData
                    .data_ = "Select Expired Date!"
                    .ShowDialog()
                End With
                Exit Sub
            Else
                'IsDateMulti(tx_ExpDate.Text)
                If cboExpDate.Items.Count > 0 Then
                    exp_Imei = ToDate_YYYY_MM_DD(tx_ExpDate.Text)
                    If exp_Imei = "" Then
                        With FrmNoData
                            .data_ = "Expired Date is wrong!"
                            .ShowDialog()
                        End With
                        'MsgBox("Expired Date is wrong!")
                        Exit Sub
                    End If
                End If
            End If
        End If

        Dim r As DataRow = dt_Src.NewRow()
        r("No") = dt_Src.Rows.Count + 1
        r("StockName") = StName
        r("dQty") = dQty
        r("BCode") = BCode
        r("Catg") = StCatg
        r("Discount") = Dis
        If dt_Src.Columns.Contains("V2DiscountSource") Then
            If isFOC = 1 OrElse Math.Abs(Dis) < 0.000001 Then
                r("V2DiscountSource") = "NONE"
            ElseIf Not _discountEditedByUser AndAlso
                   _currentPromotionDiscountRate > 0D AndAlso
                   Math.Abs(CDec(Dis) - _currentPromotionDiscountRate) < 0.000001D Then
                r("V2DiscountSource") = "PROMOTION"
            Else
                r("V2DiscountSource") = "MANUAL"
            End If
        End If
        r("DpyPrice") = DpyPrice
        r("Total") = sQty * DpyPrice
        r("duPriceName") = SaleOneUnit ' lbl1Unit.Text '& " ဈေး"
        r("uFormula") = uFormula
        r("Store") = LoginStore
        r("SaleType") = SType
        r("Services") = SrvStd
        r("CrStd") = CStd
        r("pUName") = pUnit
        r("sUName") = sUnit
        r("pQty") = pQty
        r("sQty") = sQty
        r("oPrice") = DpyPrice
        r("SaveSuName") = SaveSuName
        r("SaveSuQtyFList") = SaveSuQtyFList
        r("SaveSuQty") = SaveSuQty
        r("ExpDate") = exp_Imei
        If exp_Imei <> "" AndAlso is_ImeiUsed Then
            r("V2TrackingType") = "IMEI"
        ElseIf exp_Imei <> "" AndAlso is_ExpiredUsed Then
            r("V2TrackingType") = "EXPIRY"
        Else
            r("V2TrackingType") = "NONE"
        End If
        If Intr_Condi = False AndAlso Convert.ToString(r("V2TrackingType")) <> "NONE" Then
            Throw New InvalidOperationException(
                "IMEI / Expiry tracked Sale ကို tracking v1.0 တွင် ONLINE mode ဖြင့်သာ ရောင်းနိုင်ပါသည်။")
        End If
        r("ChkCgPrice") = ChangeNumber(txtoPrice.Text)
        r("SubCatg") = sl_SubCatg
        r("BrdnName") = sl_BrdnName
        r("isConsign") = isCong
        If isNoTax = 1 Then Tax_Rate = 0
        r("TaxRate") = Tax_Rate
        r("isFOC") = isFOC
        r("LinkItem") = ""
        r("LinkQty") = "" ' LinkItem,LinkQty,LinkRemark,LinkStaff
        r("LinkRemark") = ""
        r("LinkStaff") = ""
        r("SrvAID") = If(String.IsNullOrEmpty(SrvAID), 0, CInt(SrvAID))
        r("SrvisTitle") = If(String.IsNullOrEmpty(SrvisTitle), 0, CInt(SrvisTitle))
        r("SrvStaff") = SrvStaff

        If dt_Src.Columns.Contains("V2SubServiceAID") Then
            r("V2SubServiceAID") = If(StCatg = "Services", SubServiceAID, 0)
            r("V2ServiceCategorySnapshot") = If(StCatg = "Services", If(ServiceCategorySnapshot, "").Trim(), "")
            r("V2ServiceNameSnapshot") = If(StCatg = "Services", If(StName, "").Trim(), "")
            r("V2ServiceStaffSnapshot") = If(StCatg = "Services", If(SrvStaff, "").Trim(), "")
        End If

        'Pure Service lines are always no-stock in Sale V2.
        r("isNoStock") = If(StCatg = "Services", 1, isNoStock)
        r("isNoTax") = isNoTax
        r("StockQty") = StkQty
        '=================
        If StCatg <> "Services" AndAlso isNoStock = 0 Then
            'SaleOneUnit is the exact unit selected for this sale line.
            'SaveSuName is the legacy full unit-name list (¢ separated), not the selected unit.
            Dim selectedSaleUnit As String = If(SaleOneUnit, "").Trim()
            If String.IsNullOrWhiteSpace(selectedSaleUnit) Then
                selectedSaleUnit = sUnit
            End If
            Dim uv2 As SaleUnitV2Resolved = ResolveSaleUnitV2(BCode, selectedSaleUnit)
            Dim v2BaseQty As Decimal = Math.Round(CDec(sQty) * uv2.FactorToBase, 6, MidpointRounding.AwayFromZero)
            r("V2LegacyStockAID") = uv2.LegacyStockAID
            r("V2BaseUnit") = uv2.BaseUnit
            r("V2FactorToBase") = CDbl(uv2.FactorToBase)
            r("V2BaseQty") = CDbl(v2BaseQty)

            If Convert.ToString(r("V2TrackingType")) = "IMEI" Then
                If Math.Abs(CDec(sQty) - 1D) > 0.000001D OrElse
                   Math.Abs(uv2.FactorToBase - 1D) > 0.000001D OrElse
                   Math.Abs(v2BaseQty - 1D) > 0.000001D Then
                    Throw New InvalidOperationException(
                        BCode & " IMEI item သည် Qty=1, FactorToBase=1, BaseQty=1 ဖြစ်ရပါမည်။")
                End If
            ElseIf Convert.ToString(r("V2TrackingType")) = "EXPIRY" Then
                Dim selectedAvailableBaseQty As Decimal = CDec(ChangeNumber(tx_ExpQty.Text))
                If selectedAvailableBaseQty <= 0D Then
                    Throw New InvalidOperationException(
                        BCode & " ရွေးထားသော Expiry Date တွင် ရောင်းနိုင်သော stock မရှိပါ။")
                End If
                If v2BaseQty > selectedAvailableBaseQty + 0.000001D Then
                    Throw New InvalidOperationException(
                        BCode & " ရွေးထားသော Expiry stock မလုံလောက်ပါ။ Available BaseQty=" &
                        selectedAvailableBaseQty.ToString("0.######"))
                End If
            End If
        Else
            'Service = MMK only, no stock/BaseQty movement.
            r("V2LegacyStockAID") = 0
            r("V2BaseUnit") = ""
            r("V2FactorToBase") = 1
            r("V2BaseQty") = 0
            r("V2TrackingType") = "NONE"
        End If
        If StCatg = "Services" Then
            'Service is MMK only.
            r("V2PriceCurrency") = "MMK"
            r("V2SourcePrice") = DpyPrice
            r("V2PriceRate") = 1
        ElseIf CStd = 1 Then
            If Currency_Rate <= 0 Then
                Throw New InvalidOperationException(
            BCode & " အတွက် ယနေ့ USD Rate မရှိပါ။")
            End If
            r("V2PriceCurrency") = "USD"
            'DpyPrice is already USD × Currency_Rate in current Sale UI.
            r("V2SourcePrice") = Math.Round(DpyPrice / Currency_Rate, 6, MidpointRounding.AwayFromZero)
            r("V2PriceRate") = Currency_Rate
        Else
            r("V2PriceCurrency") = "MMK"
            r("V2SourcePrice") = DpyPrice
            r("V2PriceRate") = 1
        End If
        '=================
        dt_Src.Rows.Add(r)
        AddingToDgv()
        Exit Sub
    End Sub
    Public Function ToDate_YYYY_MM_DD(value As String) As String
        Dim dt As DateTime
        Dim formats() As String = {"yyyy-MM-dd", "yyyy/MM/dd"}
        If DateTime.TryParseExact(
            If(value, "").Trim(), formats,
            Globalization.CultureInfo.InvariantCulture,
            Globalization.DateTimeStyles.None, dt) Then
            Return dt.ToString("yyyy-MM-dd")
        End If
        Return ""
    End Function
    Public Function IsDateMulti(value As String) As Boolean
        Dim dt As DateTime
        Dim formats() As String = {
        "dd/MM/yyyy",
        "MM/dd/yyyy",
        "yyyy-MM-dd",
        "dd-MM-yyyy",
        "yyyy/MM/dd"}

        Return DateTime.TryParseExact(
        value,
        formats,
        System.Globalization.CultureInfo.InvariantCulture,
        System.Globalization.DateTimeStyles.None,
        dt)
    End Function
    Public Function Cal_PurchaseTotal(ByVal q1 As Double, ByVal q2 As Double, ByVal q3 As Double, ByVal q4 As Double) As Double ', ByVal Su_Qty As Double

        Dim u1TotalQ As Double = 0
        Select Case SaledUnitPosition
            Case 1
                u1TotalQ += SaledUnitQty
            Case 2
                u1TotalQ += (SaledUnitQty / q2)
            Case 3
                u1TotalQ += (SaledUnitQty / (q2 * q3))
            Case 4
                u1TotalQ += (SaledUnitQty / (q2 * q3 * q4))
        End Select
        Dim Rtn As Double = u1TotalQ / q1
        Return Rtn
    End Function
    'Dim s1Q As Double = ChangeNumber(txtQty.Text)
    'Dim s2Q As Double = ChangeNumber(lbl_Unit2.Text)
    'Dim s3Q As Double = ChangeNumber(lblUnit3.Text)
    'Dim s4Q As Double = ChangeNumber(lblUnit4.Text)
    'Public SaledUnitQty As Boolean
    'Public SaledUnitPosition As Integer
    'Public SaledUnitName As String

    'အားလုံးကို unit 1 Qty ပြောင်းပြီး (အဝယ် ၁ မှာရှိတဲ့ unit 1 ပမာဏနှင့်မြောက်)
    'If q1 > 0 And s1Q > 0 Then u1TotalQ += s1Q
    'If q2 > 0 And s2Q > 0 Then u1TotalQ += (s2Q / q2)
    'If q3 > 0 And s3Q > 0 Then u1TotalQ += (s3Q / (q2 * q3))
    'If q4 > 0 And s4Q > 0 Then u1TotalQ += (s4Q / (q2 * q3 * q4))

    '           Dim t_sQty As Double = Cal_SaleTotal(Su_Qty(0), Su_Qty(1), Su_Qty(2), Su_Qty(3), rows(0).Item("SuQtyOne"))
    Public Function Cal_SaleTotal(ByVal q1 As Double, ByVal q2 As Double, ByVal q3 As Double, ByVal q4 As Double, ByVal Su_Qty As Double) As Double
        'Dim u1Q As Double = ChangeNumber(txtQty.Text)
        'Dim u2Q As Double = ChangeNumber(lbl_Unit2.Text)
        'Dim u3Q As Double = ChangeNumber(lblUnit3.Text)
        'Dim u4Q As Double = ChangeNumber(lblUnit4.Text)
        Dim Rtn As Double = 0 'u1Q * (SuPrice / q1)
        Select Case Su_Qty
            Case 1
                Select Case SaledUnitPosition
                    Case 1
                        Rtn += SaledUnitQty
                    Case 2
                        Rtn += (SaledUnitQty / q2)
                    Case 3
                        Rtn += SaledUnitQty / (q2 * q3)
                    Case 4
                        Rtn += SaledUnitQty / (q2 * q3 * q4)
                End Select
                'If q1 > 0 And u1Q > 0 Then Rtn += u1Q
                'If q2 > 0 And u2Q > 0 Then Rtn += (u2Q / q2)
                'If q3 > 0 And u3Q > 0 Then Rtn += u3Q / (q2 * q3)
                'If q4 > 0 And u4Q > 0 Then Rtn += u4Q / (q2 * q3 * q4)
            Case 2
                Select Case SaledUnitPosition
                    Case 1
                        Rtn += SaledUnitQty * q2
                    Case 2
                        Rtn += SaledUnitQty
                    Case 3
                        Rtn += (SaledUnitQty / q3)
                    Case 4
                        Rtn += SaledUnitQty / (q3 * q4)
                End Select
                'If q1 > 0 And u1Q > 0 Then Rtn += u1Q * q2
                'If q2 > 0 And u2Q > 0 Then Rtn += u2Q
                'If q3 > 0 And u3Q > 0 Then Rtn += (u3Q / q3)
                'If q4 > 0 And u4Q > 0 Then Rtn += u4Q / (q3 * q4)
            Case 3
                Select Case SaledUnitPosition
                    Case 1
                        Rtn += (SaledUnitQty * q2) * q3
                    Case 2
                        Rtn += SaledUnitQty * q3
                    Case 3
                        Rtn += SaledUnitQty
                    Case 4
                        Rtn += (SaledUnitQty / q4)
                End Select
                'If q1 > 0 And u1Q > 0 Then Rtn += (u1Q * q2) * q3
                'If q2 > 0 And u2Q > 0 Then Rtn += u2Q * q3
                'If q3 > 0 And u3Q > 0 Then Rtn += u3Q
                'If q4 > 0 And u4Q > 0 Then Rtn += (u4Q / q4)
            Case 4
                Select Case SaledUnitPosition
                    Case 1
                        Rtn += ((SaledUnitQty * q2) * q3) * q4
                    Case 2
                        Rtn += (SaledUnitQty * q3) * q4
                    Case 3
                        Rtn += SaledUnitQty * q4
                    Case 4
                        Rtn += SaledUnitQty
                End Select
                'If q1 > 0 And u1Q > 0 Then Rtn += ((u1Q * q2) * q3) * q4
                'If q2 > 0 And u2Q > 0 Then Rtn += (u2Q * q3) * q4
                'If q3 > 0 And u3Q > 0 Then Rtn += u3Q * q4
                'If q4 > 0 And u4Q > 0 Then Rtn += u4Q
        End Select
        Return Rtn
    End Function
    Private Sub BtnNew_Click(sender As Object, e As EventArgs)
        CustID = 0
        'lbl_CustomerName.Text = ""
        CustName = ""
        FrmCustomerList.ShowDialog()
        If CustID <> 0 Then
            'lbl_CustomerName.Text = CustName
        End If
    End Sub
    Private Sub txtQty_TextChanged(sender As Object, e As EventArgs) Handles txtQty.TextChanged
        Dim qt As Double = ChangeNumber(txtQty.Text)
        If qt > 0 Then
            txtQty.Text = qt
        End If
    End Sub
    Private Sub txtClrs_sUnit()
        txtQty.Text = ""
        'lbl_Unit2.Text = ""
        'lblUnit3.Text = ""
        'lblUnit4.Text = ""
    End Sub

    Private Sub chkEditItem_CheckedChanged(sender As Object, e As EventArgs) Handles chkEditItem.CheckedChanged
        If chk_EditItem.Checked Then
            If P_s_EdPrice = 1 Then
                'tx_Price.Enabled = True
                tx_Price.ReadOnly = False
            Else
                tx_Price.ReadOnly = True
                'tx_Price.Enabled = False
            End If
            txtItDiscount.Enabled = is_SaleInDis
            'End If
        Else
            txtItDiscount.Enabled = False
            'tx_Price.Enabled = False
            tx_Price.ReadOnly = True
        End If

        txtQty.Enabled = chk_EditItem.Checked
        'Cbo_SType.Enabled = chk_EditItem.Checked
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        Dim btnScreenPos As Point = Button8.PointToScreen(Point.Empty)
        Dim btnParentPos As Point = MstSaleOption.Parent.PointToClient(btnScreenPos)

        'Button နှင့် Panel ညာဘက်အစွန်းတန်းမယ်
        MstSaleOption.Left = btnParentPos.X + Button8.Width - MstSaleOption.Width

        'Button အပေါ်မှာ ကပ်မယ်
        MstSaleOption.Top = btnParentPos.Y - MstSaleOption.Height

        MstSaleOption.Visible = Not MstSaleOption.Visible
        MstSaleOption.BringToFront()

        MstSaleOption.Show()
    End Sub

    'Private Sub txtQty_EnabledChanged(sender As Object, e As EventArgs) Handles txtQty.EnabledChanged
    '    lbl_Unit2.Enabled = txtQty.Enabled
    '    lblUnit3.Enabled = txtQty.Enabled
    '    lblUnit4.Enabled = txtQty.Enabled
    'End Sub

    Private Sub UCSale_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        Select Case e.KeyData
            Case Keys.Down
                If Panel3.Visible = True And DataGridView2.RowCount > 0 Then
                    DataGridView2.Focus()
                    DataGridView2.Rows(0).Selected = True
                End If

            Case Keys.F12
                With frmFindStockNew
                    .StName = LoginStore
                    .ShowDialog()
                    txtBarCode.Text = .SelectBCode
                    tx_Barcode.Text = .SelectBCode
                End With

            Case Keys.F3
                Action_Sale(Keys.F3)
            Case Keys.F2
                Action_Sale(Keys.F2)
            Case Keys.F1
                Action_Sale(Keys.F1)
            Case Keys.F6
                If is_Delivery Then Action_Sale(Keys.F6)
            Case Keys.F7
                Action_Sale(Keys.F7)
            'Case Keys.Enter
            '    If LoginStore = "" Then
            '        MsgBox("Select Store!")
            '        Exit Sub
            '    End If
            '    Panel3.Visible = False
            '    BCodeKeyDown()

            Case Keys.F8
                Action_Sale(Keys.F8)
            Case Keys.F9
                Action_Sale(Keys.F9)
            'Case Keys.F11
            '    FrmSaleDiscount.ShowDialog()
            Case Keys.F10
                Action_Sale(Keys.F10)
            Case Keys.F5
                If chk_EditItem.Checked = False Then
                    chk_EditItem.Checked = True
                Else
                    chk_EditItem.Checked = False
                End If
            Case Keys.F4
                FrmSetServices.DGV_SubSrv.Rows.Clear()
                FrmSetServices.ShowDialog()
        End Select

    End Sub
    Private Sub MstSaleOption_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MstSaleOption.MouseLeave
        MstSaleOption.Hide()
    End Sub

    Private Sub Panel3_Paint(sender As Object, e As PaintEventArgs) Handles Panel3.Paint

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If dt_Src.Rows.Count = 0 Then
            'MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
            With FrmNoData
                .data_ = "စာရင်းသွင်းရန် Data မရှိပါ"
                .ShowDialog()
            End With
            Exit Sub
        End If
        Action_Sale(Keys.F1)
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If dt_Src.Rows.Count = 0 Then
            'MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
            With FrmNoData
                .data_ = "စာရင်းသွင်းရန် Data မရှိပါ"
                .ShowDialog()
            End With
            Exit Sub
        End If
        Action_Sale(Keys.F2)
    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        If dt_Src.Rows.Count = 0 Then
            'MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
            With FrmNoData
                .data_ = "စာရင်းသွင်းရန် Data မရှိပါ"
                .ShowDialog()
            End With
            Exit Sub
        End If
        Action_Sale(Keys.F7)
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        FrmSetServices.DGV_SubSrv.Rows.Clear()
        FrmSetServices.ShowDialog()
    End Sub


    Private Sub SaleDgv_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles SaleDgv.CellFormatting
        If e.RowIndex < 0 Then Exit Sub
        If SaleDgv.Columns(e.ColumnIndex).Name = "ClmEdit" Then
            Dim isEdit As Integer = 0
            If e.Value IsNot Nothing Then
                Integer.TryParse(e.Value.ToString(), isEdit)
            End If
            e.Value = My.Resources.Resources.Edit_last_edit
            e.FormattingApplied = True
            Exit Sub
        End If

        If SaleDgv.Columns(e.ColumnIndex).Name = "ClmDelete" Then
            'Dim isEdit As Integer = 0
            'If e.Value IsNot Nothing Then
            '    Integer.TryParse(e.Value.ToString(), isEdit)
            'End If
            e.Value = My.Resources.Resources.delete_in_dgv_7_2026
            e.FormattingApplied = True
            Exit Sub
        End If
    End Sub
    ' ===== DELETE COLUMN =====
    'If DgvDetails.Columns(e.ColumnIndex).Name = "Column2" Then
    '    Dim isDel As Integer = 0
    '    If e.Value IsNot Nothing Then
    '        Integer.TryParse(e.Value.ToString(), isDel)
    '    End If
    '    'If isDel = 1 Then
    '    e.Value = My.Resources.Resources.del_in_dgv
    '    'Else
    '    '    e.Value = My.Resources.Resources.empty_in_dgv
    '    'End If
    '    e.FormattingApplied = True
    '    Exit Sub
    'End If
    'Private Sub SaleDgv_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) ' Handles SaleDgv.CellDoubleClick
    '    Try
    '        CurrentSelectedRow = SDgv.CurrentRow
    '        PreEdit_()
    '    Catch ex As Exception

    '    End Try
    'End Sub

    Private Sub SaleDgv_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) 'Handles SaleDgv.CellClick
        If e.RowIndex < 0 Then Exit Sub
        If SaleDgv.Columns(e.ColumnIndex).Name = "ClmEdit" Then
            'DelQty()
            CurrentSelectedRow = SDgv.CurrentRow
            PreEdit_()
        End If

        If SaleDgv.Columns(e.ColumnIndex).Name = "ClmDelete" Then
            'DelQty()
            CurrentSelectedRow = SDgv.CurrentRow
            DeleteStock()
        End If
        '
        'DataSetFrom_(cboStore.Text)
        'DgvDetails.DataSource = Nothing
    End Sub

    'Private Sub MstSaleOption_ItemClicked(sender As Object, e As ToolStripItemClickedEventArgs) Handles MstSaleOption.ItemClicked
    '    Action_Sale(Keys.F12)
    'End Sub
    Private Sub ToolStripMenuItem11_Click(sender As Object, e As EventArgs)
        Action_Sale(Keys.F12)
    End Sub
    Private Sub ToolStripMenuItem31_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem31.Click
        If dt_Src.Rows.Count = 0 Then ' အရောင်းဆိုင်ငံ့
            'MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
            With FrmNoData
                .data_ = "စာရင်းသွင်းရန် Data မရှိပါ"
                .ShowDialog()
            End With
            Exit Sub
        End If
        Action_Sale(Keys.F8)
    End Sub

    'Private Sub ToolStripMenuItem57_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem57.Click
    '    If dt_Src.Rows.Count = 0 Then 'Preorder
    '        'MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
    '        With FrmNoData
    '            .data_ = "စာရင်းသွင်းရန် Data မရှိပါ"
    '            .ShowDialog()
    '        End With
    '        Exit Sub
    '    End If
    '    Action_Sale(Keys.F9)
    'End Sub

    Private Sub ToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem1.Click
        If dt_Src.Rows.Count = 0 Then 'Order ကောက်ရန်
            'MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
            With FrmNoData
                .data_ = "စာရင်းသွင်းရန် Data မရှိပါ"
                .ShowDialog()
            End With
            Exit Sub
        End If
        Action_Sale(Keys.F9)
    End Sub

    Private Sub ToolStripMenuItem2_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem2.Click
        If dt_Src.Rows.Count = 0 Then
            'MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
            With FrmNoData
                .data_ = "စာရင်းသွင်းရန် Data မရှိပါ"
                .ShowDialog()
            End With
            Exit Sub
        End If
        If is_Delivery Then
            Action_Sale(Keys.F6) 'COD
        Else
            With FrmNoData
                .data_ = "Not Allowed!"
                .ShowDialog()
            End With
            Exit Sub
        End If
    End Sub

    Private Sub ToolStripMenuItem3_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem3.Click
        'Service 
        'FrmAddServiceItem.DraftNo = ""
        'FrmAddServiceItem.txtSCName.Text = ""
        'FrmAddServiceItem.CAID = 0
        'FrmAddServiceItem.CPh = ""
        'FrmAddServiceItem.CAddress = ""
        'FrmAddServiceItem.SaleDgv.Rows.Clear()
        'FrmAddServiceItem.ShowDialog()

        Using frm As New FrmServiceReceiptV2()
            frm.ShowDialog()
        End Using
    End Sub
    Private Sub ToolStripMenuItem4_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem4.Click
        'Transfer 
        If P_s_Tran = 0 Then
            With FrmNoData
                .data_ = "Not Allowed!"
                .ShowDialog()
            End With
            Exit Sub
        End If
        If dt_Src.Rows.Count = 0 Then
            'MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
            With FrmNoData
                .data_ = "စာရင်းသွင်းရန် Data မရှိပါ"
                .ShowDialog()
            End With
            Exit Sub
        End If
        With FrmSale_Tran_Usg_Dmg
            .Text = "ပြောင်းရွှေ့ရန်"
            .txtQty.Text = lblTotalQty.Text & " pcs"
            .cboToStore.Visible = True
            .Label1.Visible = True
            .ChkTrnPrice.Visible = True
            .ChkTrnPrice.Checked = False
            .ShowDialog()
        End With
    End Sub
    Private Sub ToolStripMenuItem5_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem5.Click
        'Used 
        If P_s_Used = 0 Then
            With FrmNoData
                .data_ = "Not Allowed!"
                .ShowDialog()
            End With
            Exit Sub
        End If
        If dt_Src.Rows.Count = 0 Then
            With FrmNoData
                .data_ = "စာရင်းသွင်းရန် Data မရှိပါ"
                .ShowDialog()
            End With
            'MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
            Exit Sub
        End If
        With Frm_Sale_In_Used_Dmg
            .Text = "ဆိုင်သုံးစာရင်းသွင်းရန်"
            .ShowDialog()
        End With
    End Sub
    Private Sub ToolStripMenuItem6_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem6.Click
        'Damange 
        If P_s_Dmg = 0 Then
            With FrmNoData
                .data_ = "Not Allowed!"
                .ShowDialog()
            End With
            Exit Sub
        End If
        If dt_Src.Rows.Count = 0 Then
            'MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
            With FrmNoData
                .data_ = "စာရင်းသွင်းရန် Data မရှိပါ"
                .ShowDialog()
            End With
            Exit Sub
        End If
        With Frm_Sale_In_Used_Dmg
            .Text = "အပျက်အစီးစာရင်းသွင်းရန်"
            .ShowDialog()
        End With
    End Sub
    Private Sub ToolStripMenuItem7_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem7.Click
        'GiteSet 
        CreateGitSet()
    End Sub
    Private Sub ToolStripMenuItem8_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem8.Click
        'Customer List 
        FrmCustomerList.isSelect = False
        FrmCustomerList.ShowDialog()
    End Sub
    Private Sub ToolStripMenuItem9_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem9.Click
        'Free Vou 
        If P_s_PlaneVou = 0 Then
            With FrmNoData
                .data_ = "Not Allowed!"
                .ShowDialog()
            End With
            Exit Sub
        End If
        FrmEmptyVoucherPrint.ShowDialog()
    End Sub

    Private Sub lblAddUpdate_Click(sender As Object, e As EventArgs) Handles lblAddUpdate.Click
        Dim u1Q As Double = ChangeNumber(txtQty.Text)
        'Dim u2Q As Double = ChangeNumber(lbl_Unit2.Text)
        'Dim u3Q As Double = ChangeNumber(lblUnit3.Text)
        'Dim u4Q As Double = ChangeNumber(lblUnit4.Text)

        If u1Q = 0 Then 'And u2Q = 0 And u3Q = 0 And u4Q = 0 Then
            DeleteStock()
        Else
            Edit_()
        End If
        GetTota()
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Action_Sale(Keys.F12)
    End Sub

    Private Sub ToolStripMenuItem10_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem10.Click
        FrmSalePrinterSetting.ShowDialog()
        'Printer Setting 
    End Sub

    '    =============================================================
    'UCSale.vb - Replace only CreateGitSet()
    '=============================================================

    Private Async Sub CreateGitSet()
        If dt_Src.Rows.Count = 0 Then
            With FrmNoData
                .data_ = "စာရင်းသွင်းရန် Data မရှိပါ"
                .ShowDialog()
            End With
            Exit Sub
        End If

        If Intr_Condi = False Then
            With FrmNoData
                .data_ = "Gift Set V2 ကို ONLINE mode ဖြင့်သာ ဖန်တီးနိုင်ပါသည်။"
                .ShowDialog()
            End With
            Exit Sub
        End If

        For i As Integer = 0 To dt_Src.Rows.Count - 1
            With dt_Src.Rows(i)

                Dim barcode As String = Convert.ToString(.Item("BCode")).Trim()
                Dim stockName As String = Convert.ToString(.Item("StockName")).Trim()

                If barcode = "" Then
                    With FrmNoData
                        .data_ = stockName & " သည် Stock Item မဟုတ်သောကြောင့် Gift Set ထဲ မထည့်နိုင်ပါ။"
                        .ShowDialog()
                    End With
                    Exit Sub
                End If

                If Convert.ToInt32(.Item("isConsign")) = 1 Then
                    With FrmNoData
                        .data_ = barcode & " သည် Consignment Item ဖြစ်သောကြောင့် Gift Set ထဲ မထည့်နိုင်ပါ။"
                        .ShowDialog()
                    End With
                    Exit Sub
                End If

                Dim trackingType As String = "NONE"
                If dt_Src.Columns.Contains("V2TrackingType") Then
                    trackingType = Convert.ToString(.Item("V2TrackingType")).Trim().ToUpperInvariant()
                End If

                Dim exp As String = Convert.ToString(.Item("ExpDate")).Trim()

                If trackingType = "IMEI" OrElse
                   trackingType = "EXPIRY" OrElse
                   (exp <> "" AndAlso exp <> "0") Then

                    With FrmNoData
                        .data_ = barcode & " သည် IMEI / Expiry Item ဖြစ်သောကြောင့် Gift Set ထဲ မထည့်နိုင်ပါ။"
                        .ShowDialog()
                    End With
                    Exit Sub
                End If

                If Convert.ToInt32(.Item("isNoStock")) = 1 OrElse
                   Convert.ToString(.Item("Services")).Trim() = "1" Then

                    With FrmNoData
                        .data_ = barcode & " သည် stock-controlled item မဟုတ်သောကြောင့် Gift Set ထဲ မထည့်နိုင်ပါ။"
                        .ShowDialog()
                    End With
                    Exit Sub
                End If

                If Not dt_Src.Columns.Contains("V2BaseQty") OrElse
                   Not dt_Src.Columns.Contains("V2BaseUnit") OrElse
                   ChangeNumber(Convert.ToString(.Item("V2BaseQty"))) <= 0 OrElse
                   Convert.ToString(.Item("V2BaseUnit")).Trim() = "" Then

                    With FrmNoData
                        .data_ = barcode & " Unit Conversion V2 snapshot မပြည့်စုံပါ။ Item ကိုဖျက်ပြီး ပြန်ထည့်ပါ။"
                        .ShowDialog()
                    End With
                    Exit Sub
                End If

            End With
        Next

        FrmConversionItem.DGVStock.Rows.Clear()

        Dim SAmt As Double = 0
        Dim PAmt As Double = 0

        For i As Integer = 0 To dt_Src.Rows.Count - 1
            With dt_Src.Rows(i)

                FrmConversionItem.DGVStock.Rows.Add()
                FrmConversionItem.DGVStock.Rows(i).Cells(0).Value = i + 1
                FrmConversionItem.DGVStock.Rows(i).Cells(1).Value = .Item("Store").ToString
                FrmConversionItem.DGVStock.Rows(i).Cells(2).Value = .Item("BCode").ToString
                FrmConversionItem.DGVStock.Rows(i).Cells(3).Value = .Item("StockName").ToString
                FrmConversionItem.DGVStock.Rows(i).Cells(4).Value = .Item("dQty").ToString
                FrmConversionItem.DGVStock.Rows(i).Cells(5).Value = .Item("duPriceName").ToString
                FrmConversionItem.DGVStock.Rows(i).Cells(6).Value = .Item("DpyPrice")

                'DISPLAY ONLY.
                'Final V2 cost is calculated by sp_GiftSet_Create_V2 from InventoryCostLayer.
                Dim gPPrice As String = "0"

                If .Item("BCode").ToString <> "" Then
                    Dim jsonObject As New JObject()
                    jsonObject("rKey") = RegKey
                    jsonObject("BCode") = .Item("BCode").ToString
                    jsonObject("Store") = .Item("Store").ToString

                    Dim api As ApiResult =
                        Await PostJsonToApi_DT(
                            "Sale/GetP_Price_For_Conversion_2",
                            jsonObject.ToString())

                    If api.Success Then
                        gPPrice = ChangeNumber(api.val_1)
                    End If
                End If

                FrmConversionItem.DGVStock.Rows(i).Cells(7).Value = gPPrice
                FrmConversionItem.DGVStock.Rows(i).Cells(8).Value =
                    ChangeNumber(.Item("pQty").ToString) * ChangeNumber(gPPrice)

                FrmConversionItem.DGVStock.Rows(i).Cells(9).Value = .Item("pQty").ToString
                FrmConversionItem.DGVStock.Rows(i).Cells(10).Value = .Item("pUName").ToString

                SAmt += ChangeNumber(.Item("Total").ToString)
                PAmt += ChangeNumber(.Item("pQty").ToString) * ChangeNumber(gPPrice)

            End With
        Next

        FrmConversionItem.DGVStock.DefaultCellStyle.WrapMode = DataGridViewTriState.True
        FrmConversionItem.DGVStock.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders

        FrmConversionItem.txtQty.Text = "1"
        FrmConversionItem.txtSalePrice.Text = Tp(SAmt)
        FrmConversionItem.txtPurchasePrice.Text = Tp(PAmt)
        FrmConversionItem.txtAmt.Text = Tp(SAmt)

        FrmConversionItem.ShowDialog()
    End Sub

    'Private Async Sub CreateGitSet()
    '    If dt_Src.Rows.Count = 0 Then
    '        'MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
    '        With FrmNoData
    '            .data_ = "စာရင်းသွင်းရန် Data မရှိပါ"
    '            .ShowDialog()
    '        End With
    '        Exit Sub
    '    End If

    '    '    New DataColumn("ExpDate", GetType(String)),
    '    For i As Integer = 0 To dt_Src.Rows.Count - 1
    '        With dt_Src.Rows(i)
    '            Dim exp As String = If(IsDBNull(.Item("ExpDate")), "", .Item("ExpDate").ToString.Trim())
    '            If exp <> "" And exp <> "0" Then
    '                'MsgBox("Expire ပစ္စည်းနှင့် IMEI ပစ္စည်းများကို လက်ဆောင်ခြင်းပြုလုပ်မရပါ။")
    '                With FrmNoData
    '                    .data_ = "Expire ပစ္စည်းနှင့် IMEI ပစ္စည်းများကို လက်ဆောင်ခြင်းပြုလုပ်မရပါ။"
    '                    .ShowDialog()
    '                End With
    '                Exit Sub
    '            End If
    '        End With
    '    Next
    '    'UC_Sale.dt_Src.Rows(i) .Item("ExpDate").ToString
    '    FrmConversionItem.DGVStock.Rows.Clear()
    '    Dim SAmt As Double = 0
    '    Dim PAmt As Double = 0
    '    For i As Integer = 0 To dt_Src.Rows.Count - 1
    '        With dt_Src.Rows(i)
    '            FrmConversionItem.DGVStock.Rows.Add()
    '            FrmConversionItem.DGVStock.Rows(i).Cells(0).Value = i + 1
    '            FrmConversionItem.DGVStock.Rows(i).Cells(1).Value = .Item("Store").ToString
    '            FrmConversionItem.DGVStock.Rows(i).Cells(2).Value = .Item("BCode").ToString
    '            FrmConversionItem.DGVStock.Rows(i).Cells(3).Value = .Item("StockName").ToString
    '            FrmConversionItem.DGVStock.Rows(i).Cells(4).Value = .Item("dQty").ToString
    '            FrmConversionItem.DGVStock.Rows(i).Cells(5).Value = .Item("duPriceName").ToString
    '            FrmConversionItem.DGVStock.Rows(i).Cells(6).Value = .Item("DpyPrice")
    '            'Find Purchase Price
    '            'Dim Get_PPrice() As String
    '            Dim gPPrice As String = "0"
    '            If .Item("BCode").ToString <> "" Then
    '                gPPrice = 0
    '                Dim jsonObject As New JObject()
    '                jsonObject("rKey") = RegKey
    '                jsonObject("BCode") = .Item("BCode").ToString
    '                jsonObject("Store") = .Item("Store").ToString
    '                Dim jsonToSend As String = jsonObject.ToString()
    '                'Dim dt As DataTable
    '                Dim api As ApiResult = Await PostJsonToApi_DT("Sale/GetP_Price_For_Conversion_2", jsonToSend) ' လက်ကျန်တန်ဘိုးမကိုက်ရင် ဒီနေရာဖြစ်နိုင် avg နဲ့ ယူထား
    '                If api.Success Then
    '                    gPPrice = ChangeNumber(api.val_1)
    '                End If
    '            End If
    '            FrmConversionItem.DGVStock.Rows(i).Cells(7).Value = gPPrice ' ဝယ်ဈေး
    '            FrmConversionItem.DGVStock.Rows(i).Cells(8).Value = ChangeNumber(.Item("pQty").ToString) * gPPrice

    '            FrmConversionItem.DGVStock.Rows(i).Cells(9).Value = .Item("pQty").ToString 'ဝယ်ဈေး aMOUNT
    '            FrmConversionItem.DGVStock.Rows(i).Cells(10).Value = .Item("pUName").ToString

    '            SAmt += .Item("Total")
    '            PAmt += ChangeNumber(.Item("pQty").ToString) * gPPrice
    '        End With
    '    Next
    '    FrmConversionItem.DGVStock.DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '    FrmConversionItem.DGVStock.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
    '    FrmConversionItem.txtQty.Text = "1"
    '    FrmConversionItem.txtSalePrice.Text = Tp(SAmt)
    '    FrmConversionItem.txtPurchasePrice.Text = Tp(PAmt)
    '    FrmConversionItem.txtAmt.Text = Tp(SAmt)
    '    FrmConversionItem.ShowDialog()

    'End Sub

    Private Sub txtQty_MouseClick(sender As Object, e As MouseEventArgs) Handles txtQty.MouseClick
        SaledUnitQty = ChangeNumber(txtQty.Text)
        FrmSetSaleQty.ShowDialog()
        txtQty.Text = SaledUnitQty
        lbl1Unit.Text = SaledUnitName
    End Sub
    Private Sub txtPrice_MouseClick(sender As Object, e As MouseEventArgs) ' Handles txtPrice.MouseClick
        With FrmSetSaleNumPad
            .txtQty.Text = tx_Price.Text
            .ShowDialog()
            tx_Price.Text = ChangeNumber(.txtQty.Text)
        End With
    End Sub

    Private Sub ToolStripMenuItem11_Click_1(sender As Object, e As EventArgs) Handles ToolStripMenuItem11.Click
        Action_Sale(Keys.F12)
    End Sub

    Private Sub ToolStripMenuItem12_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem12.Click
        FrmSetServices.DGV_SubSrv.Rows.Clear()
        FrmSetServices.ShowDialog()
    End Sub

    Private Sub ToolStripMenuItem13_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem13.Click
        Using frm As New FrmServiceReceiptListV2()
            frm.ShowDialog(Me)
        End Using
    End Sub

    Private Sub txtItDiscount_MouseClick(sender As Object, e As MouseEventArgs) Handles txtItDiscount.MouseClick
        With FrmSetSaleNumPad
            .txtQty.Text = txtItDiscount.Text
            .ShowDialog()
            txtItDiscount.Text = ChangeNumber(.txtQty.Text)
        End With
    End Sub

    Private Sub lblAdd_Click(sender As Object, e As EventArgs) Handles lblAdd.Click
        If txtBcodeEnt.Text = "" Then
            With FrmNoData
                .data_ = "Barcode ထည့်ပြီး Enter နိပ်ပါ။"
                .ShowDialog()
            End With
            'MsgBox("Barcode ထည့်ပြီး Enter နိပ်ပါ။")
            txtBarCode.Focus()
            Exit Sub
        End If
        SaledUnitQty = ChangeNumber(txtQty.Text)
        If txtBcodeEnt.Text <> "" And txtBcodeEnt.Text <> "" Then AddToSell()
    End Sub
End Class
'Imports System.Linq
'Imports System.Collections.Generic
'Imports System.Data.SQLite
'Imports System.IO.Ports
'Imports System.Threading
'Imports Newtonsoft.Json.Linq
'Imports Seagull.BarTender.Print
'Imports Spire
'Imports Spire.Pdf.Exporting.XPS.Schema

'Public Class UCSale
'    Public Shared dt_Src As DataTable = New DataTable()
'    Public Shared dt_TSUPrice As DataTable = New DataTable()
'    Dim tmpDt_ExpDt As New DataTable
'    Public Shared U As UCSale
'    Public Shared SDgv As DataGridView
'    Dim StockCur_Std As Integer
'    Public Shared tx_Total As Label
'    Private _toolTip As New ToolTip()
'    Dim DgvEdit As Boolean

'    Public Shared DoDisEnter As Boolean
'    Public Shared tx_Price As TextBox
'    Public Shared tx_ExpDate As TextBox
'    Public Shared tx_Barcode As TextBox
'    Public Shared tx_ExpQty As TextBox
'    Public Shared chk_EditItem As CheckBox

'    Public Shared CustName As String
'    Public Shared CustID As Integer
'    Public Shared lbl_Total, lbl_Qty As Label
'    Dim sl_SubCatg, sl_BrdnName As String
'    Dim gImei As Integer = 0
'    Dim gExp As Integer = 0
'    Dim StkQty As Double = 0
'    Dim isCong As Integer = 0
'    Dim isNoStock As Integer = 0
'    Dim isNoTax As Integer = 0

'    Public Shared Sale_SubTotal_ As Double = 0
'    Public Shared Sale_NetTotal_ As Double = 0
'    Public Shared Sale_tQty As Double = 0
'    Public Shared Sale_Dis_ As Double = 0
'    Public Shared Sale_Tax_ As Double = 0
'    Public Shared Sale_Foc_ As Double = 0

'    Dim CurrentSelectedRow As DataGridViewRow
'    Public Shared UsedPoint As Double = 0
'    Public Shared chk_SaleFoc As CheckBox

'    Public Shared SaledUnitQty As Double
'    Public Shared SaledUnitPosition As Integer
'    Public Shared SaledUnitName As String
'    Private _saleV2Payments As List(Of SaleV2PaymentData)
'    Public Sub New()
'        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
'            Exit Sub
'        End If
'        InitializeComponent()
'        U = Me
'    End Sub
'    Private _saleV2ClientRequestId As Guid = Guid.Empty

'    'Sale V2 Discount Classification runtime state.
'    'Promotion rate is filled automatically by the promotion engine.
'    'If the cashier edits txtItDiscount, the final line discount becomes MANUAL.
'    Private _currentPromotionDiscountRate As Decimal = 0D
'    Private _discountEditedByUser As Boolean = False
'    Private _settingDiscountTextProgrammatically As Boolean = False
'    Private Function GetSaleV2ClientRequestId() As Guid
'        If _saleV2ClientRequestId = Guid.Empty Then
'            _saleV2ClientRequestId = Guid.NewGuid()
'        End If
'        Return _saleV2ClientRequestId
'    End Function
'    Private Sub ResetSaleV2ClientRequestId()
'        _saleV2ClientRequestId = Guid.Empty
'    End Sub
'    Private Function ReadSaleV2AccountValue(ByVal row As DataRow, ByVal columnName As String) As Object
'        For Each column As DataColumn In row.Table.Columns
'            If String.Equals(column.ColumnName, columnName, StringComparison.OrdinalIgnoreCase) Then
'                Return row(column)
'            End If
'        Next
'        Return DBNull.Value
'    End Function

'    Private Function ResolveLoginCashPaymentAccountIdV2() As Integer
'        If Not RegKey.Equals("mPosReg7766", StringComparison.OrdinalIgnoreCase) Then
'            Throw New InvalidOperationException(
'                "Sale V2 PaymentAccountId mapping is enabled only for test tenant.")
'        End If

'        If Not LoginStore.Equals("Main Store", StringComparison.OrdinalIgnoreCase) Then
'            Throw New InvalidOperationException(
'                "Unexpected LoginStore for Sale V2 test.")
'        End If

'        If Not LoginCashAccount.Equals("Counter", StringComparison.OrdinalIgnoreCase) Then
'            Throw New InvalidOperationException(
'                "Unexpected LoginCashAccount for Sale V2 test.")
'        End If

'        Return 31
'        'Dim loginAccountName As String = If(LoginCashAccount, "").Trim()
'        'If loginAccountName = "" Then
'        '    Throw New InvalidOperationException("ဆိုင် Login တွင် Cash Account ရွေးချယ်ထားရန်လိုအပ်ပါသည်။")
'        'End If

'        'Dim url As String = HttpPrefix & "/api/v2/purchase-finance/accounts/" & DbName &
'        '    "?rKey=" & System.Net.WebUtility.UrlEncode(RegKey) &
'        '    "&storeName=" & System.Net.WebUtility.UrlEncode(LoginStore)

'        'Dim source As DataTable = Api_DtTable_no_Anyc(url)
'        'If source Is Nothing Then
'        '    Throw New InvalidOperationException("V2 Payment Account များကို API မှ မရရှိပါ။")
'        'End If

'        'Dim paymentAccountId As Integer = 0
'        'Dim matchCount As Integer = 0

'        'For Each row As DataRow In source.Rows
'        '    Dim accountType As String = Convert.ToString(ReadSaleV2AccountValue(row, "accountType")).Trim().ToUpperInvariant()
'        '    Dim accountName As String = Convert.ToString(ReadSaleV2AccountValue(row, "accountName")).Trim()

'        '    If accountType = "CASH" AndAlso
'        '       String.Equals(accountName, loginAccountName, StringComparison.OrdinalIgnoreCase) Then
'        '        paymentAccountId = Convert.ToInt32(ReadSaleV2AccountValue(row, "paymentAccountId"))
'        '        matchCount += 1
'        '    End If
'        'Next

'        'If matchCount = 0 OrElse paymentAccountId <= 0 Then
'        '    Throw New InvalidOperationException(
'        '        "Login Cash Account '" & loginAccountName & "' ကို Store '" & LoginStore &
'        '        "' အတွက် V2 Payment Account တွင်မတွေ့ပါ။")
'        'End If
'        'If matchCount > 1 Then
'        '    Throw New InvalidOperationException(
'        '        "Login Cash Account '" & loginAccountName & "' အတွက် V2 CASH Account တစ်ခုထက်ပိုနေပါသည်။")
'        'End If

'        'Return paymentAccountId
'    End Function
'    Private Function ResolveBankPaymentAccountIdV2(ByVal bankName As String) As Integer
'        Dim selectedBankName As String = If(bankName, "").Trim()

'        If selectedBankName = "" OrElse
'       selectedBankName.Equals("CASH", StringComparison.OrdinalIgnoreCase) Then
'            Throw New InvalidOperationException("Bank Account ရွေးချယ်ထားရန်လိုအပ်ပါသည်။")
'        End If

'        Dim url As String =
'        HttpPrefix & "/api/v2/purchase-finance/accounts/" & DbName &
'        "?rKey=" & System.Net.WebUtility.UrlEncode(RegKey) &
'        "&storeName=" & System.Net.WebUtility.UrlEncode(LoginStore)

'        Dim source As DataTable = Api_DtTable_no_Anyc(url)

'        If source Is Nothing Then
'            Throw New InvalidOperationException("V2 Payment Account များကို API မှ မရရှိပါ။")
'        End If

'        Dim paymentAccountId As Integer = 0
'        Dim matchCount As Integer = 0

'        For Each row As DataRow In source.Rows
'            Dim accountType As String =
'            Convert.ToString(
'                ReadSaleV2AccountValue(row, "accountType")
'            ).Trim().ToUpperInvariant()

'            Dim accountName As String =
'            Convert.ToString(
'                ReadSaleV2AccountValue(row, "accountName")
'            ).Trim()

'            If accountType = "BANK" AndAlso
'           String.Equals(
'               accountName,
'               selectedBankName,
'               StringComparison.OrdinalIgnoreCase) Then

'                paymentAccountId =
'                Convert.ToInt32(
'                    ReadSaleV2AccountValue(row, "paymentAccountId"))

'                matchCount += 1
'            End If
'        Next

'        If matchCount = 0 OrElse paymentAccountId <= 0 Then
'            Throw New InvalidOperationException(
'            "Bank Account '" & selectedBankName &
'            "' ကို V2 Payment Account တွင်မတွေ့ပါ။")
'        End If

'        If matchCount > 1 Then
'            Throw New InvalidOperationException(
'            "Bank Account '" & selectedBankName &
'            "' အတွက် V2 Payment Account တစ်ခုထက်ပိုနေပါသည်။")
'        End If

'        Return paymentAccountId
'    End Function
'    Private Function BuildEffectiveSaleV2Payments(ByVal cashAmount As Decimal,
'                                                      ByVal bankAmount As Decimal,
'                                                      ByVal bankName As String) As List(Of SaleV2PaymentData)
'        Dim result As New List(Of SaleV2PaymentData)()

'        If _saleV2Payments IsNot Nothing AndAlso _saleV2Payments.Count > 0 Then
'            For Each p As SaleV2PaymentData In _saleV2Payments
'                result.Add(New SaleV2PaymentData With {
'                    .PaymentAccountId = p.PaymentAccountId,
'                    .PaymentAccountName = p.PaymentAccountName,
'                    .PaymentType = If(p.PaymentType, "").Trim().ToUpperInvariant(),
'                    .Amount = p.Amount
'                })
'            Next
'            Return result
'        End If

'        If cashAmount > 0D Then
'            result.Add(New SaleV2PaymentData With {
'                .PaymentAccountId = ResolveLoginCashPaymentAccountIdV2(),
'                .PaymentAccountName = LoginCashAccount,
'                .PaymentType = "CASH",
'                .Amount = cashAmount
'            })
'        End If

'        If bankAmount > 0D Then
'            result.Add(New SaleV2PaymentData With {
'                .PaymentAccountId = ResolveBankPaymentAccountIdV2(bankName),
'                .PaymentAccountName = bankName,
'                .PaymentType = "BANK",
'                .Amount = bankAmount
'            })
'        End If

'        Return result
'    End Function

'    Private Function IsSaleV2Phase1Eligible(ByVal bankAmount As Double, ByVal creditAmount As Double,
'                                            ByVal dliAid As Integer, ByVal deliveryManAid As Integer,
'                                            ByVal isCreditSale As Integer) As Boolean
'        If Not RegKey.Equals("mPosReg7766", StringComparison.OrdinalIgnoreCase) Then Return False
'        'If bankAmount <> 0 OrElse creditAmount <> 0 OrElse isCreditSale <> 0 Then Return False
'        'If creditAmount <> 0 OrElse isCreditSale <> 0 Then Return False

'        For Each row As DataRow In dt_Src.Rows
'            Dim isService As Boolean = row("Services").ToString() = "1" OrElse
'                row("Catg").ToString().Equals("Services", StringComparison.OrdinalIgnoreCase)
'            Dim noStock As Boolean = Convert.ToInt32(row("isNoStock")) = 1

'            'Service Sale V2 is supported from SQL/API 051.
'            'Other legacy no-stock item types remain outside this controlled scope.
'            If noStock AndAlso Not isService Then Return False
'        Next

'        Return True
'    End Function

'    Private Sub RefreshSaleV2Snapshot(ByVal row As DataRow)
'        If row Is Nothing Then Exit Sub

'        Dim isService As Boolean = row("Services").ToString() = "1" OrElse
'            row("Catg").ToString().Equals("Services", StringComparison.OrdinalIgnoreCase)
'        Dim noStock As Boolean = Convert.ToInt32(row("isNoStock")) = 1

'        If isService OrElse noStock Then
'            row("V2LegacyStockAID") = 0
'            row("V2BaseUnit") = ""
'            row("V2FactorToBase") = 1D
'            row("V2BaseQty") = 0D
'            row("V2PriceCurrency") = "MMK"
'            row("V2SourcePrice") = Convert.ToDecimal(row("DpyPrice"))
'            row("V2PriceRate") = 1D
'            Exit Sub
'        End If

'        Dim selectedSaleUnit As String = Convert.ToString(row("duPriceName")).Trim()
'        If selectedSaleUnit = "" Then
'            Throw New InvalidOperationException(Convert.ToString(row("BCode")) & " selected Sale Unit မရှိပါ။")
'        End If

'        Dim uv2 As SaleUnitV2Resolved = ResolveSaleUnitV2(Convert.ToString(row("BCode")), selectedSaleUnit)
'        Dim qty As Decimal = Convert.ToDecimal(row("sQty"))

'        row("V2LegacyStockAID") = uv2.LegacyStockAID
'        row("V2BaseUnit") = uv2.BaseUnit
'        row("V2FactorToBase") = uv2.FactorToBase
'        row("V2BaseQty") = Math.Round(qty * uv2.FactorToBase, 6, MidpointRounding.AwayFromZero)

'        Dim mmkPrice As Decimal = Convert.ToDecimal(row("DpyPrice"))
'        Dim crStd As Integer = Convert.ToInt32(row("CrStd"))

'        If crStd = 1 Then
'            If Currency_Rate <= 0 Then
'                Throw New InvalidOperationException(Convert.ToString(row("BCode")) & " အတွက် ယနေ့ USD Rate မရှိပါ။")
'            End If
'            row("V2PriceCurrency") = "USD"
'            row("V2SourcePrice") = Math.Round(mmkPrice / Convert.ToDecimal(Currency_Rate), 6, MidpointRounding.AwayFromZero)
'            row("V2PriceRate") = Convert.ToDecimal(Currency_Rate)
'        Else
'            row("V2PriceCurrency") = "MMK"
'            row("V2SourcePrice") = mmkPrice
'            row("V2PriceRate") = 1D
'        End If
'    End Sub

'    Private Function RoundSaleMoneyV2(ByVal value As Decimal) As Decimal
'        Return Math.Round(value, 0, MidpointRounding.AwayFromZero)
'    End Function

'    'Sale V2 monetary source of truth.
'    'Must match sp_Sale_PostCore_V2_034:
'    'SUM(ROUND(Quantity * UnitPriceMMK, 0)) for non-FOC lines.
'    Private Function GetSaleV2CanonicalSubTotal() As Decimal
'        Dim total As Decimal = 0D

'        For Each row As DataRow In dt_Src.Rows
'            If Convert.ToInt32(row("isFOC")) = 1 Then Continue For

'            Dim qty As Decimal = CDec(row("sQty"))
'            Dim unitPriceMMK As Decimal = RoundSaleMoneyV2(CDec(row("DpyPrice")))

'            total += RoundSaleMoneyV2(qty * unitPriceMMK)
'        Next

'        Return total
'    End Function

'    Private Function GetSaleV2CanonicalGrandTotal() As Decimal
'        Dim subTotal As Decimal = GetSaleV2CanonicalSubTotal()
'        Dim discountTotal As Decimal = RoundSaleMoneyV2(CDec(Sale_Dis_))
'        Dim taxTotal As Decimal = RoundSaleMoneyV2(CDec(Sale_Tax_))

'        Return subTotal - discountTotal + taxTotal
'    End Function
'    Private Function BuildSaleV2Data(ByVal saleNo As String, ByVal saleDate As DateTime, ByVal legacyPayload As JObject, ByVal payments As List(Of SaleV2PaymentData)) As SaleV2PostData
'        Dim sale As New SaleV2PostData()

'        If CustID > 0 Then
'            sale.CustomerId = CustID
'        Else
'            sale.CustomerId = Nothing
'        End If

'        sale.ClientRequestId = GetSaleV2ClientRequestId()
'        sale.TenantKey = RegKey
'        sale.SaleNo = saleNo
'        sale.SaleDate = saleDate
'        sale.StoreName = LoginStore
'        sale.CreatedBy = RegAcNo
'        sale.Device = "Pc"

'        If Intr_Condi Then
'            sale.OriginMode = "ONLINE"
'        Else
'            sale.OriginMode = "OFFLINE"
'        End If

'        '====================================================
'        ' Immutable Sale Type + Delivery snapshot
'        ' CASH/CREDIT cannot be converted to COD later.
'        ' COD receivable belongs to the Delivery Service.
'        '====================================================
'        Dim legacyDeliveryCashType As String = Convert.ToString(legacyPayload("DliCashType")).Trim().ToUpperInvariant()
'        Dim legacyIsCreditSale As Integer = CInt(ChangeNumber(Convert.ToString(legacyPayload("isCrdSale"))))
'        Dim legacyDeliveryAID As Integer = CInt(ChangeNumber(Convert.ToString(legacyPayload("DliAID"))))
'        Dim legacyDeliveryManAID As Integer = CInt(ChangeNumber(Convert.ToString(legacyPayload("DMenAID"))))
'        Dim legacyDeliveryPicked As Integer = CInt(ChangeNumber(Convert.ToString(legacyPayload("DeliPick"))))

'        If legacyDeliveryCashType = "COD" Then
'            sale.SaleType = "COD"
'        ElseIf legacyIsCreditSale = 1 Then
'            sale.SaleType = "CREDIT"
'        Else
'            sale.SaleType = "CASH"
'        End If

'        If legacyDeliveryAID > 0 Then
'            sale.DeliveryAID = legacyDeliveryAID
'        Else
'            sale.DeliveryAID = Nothing
'        End If

'        If legacyDeliveryManAID > 0 Then
'            sale.DeliveryManAID = legacyDeliveryManAID
'        Else
'            sale.DeliveryManAID = Nothing
'        End If

'        sale.DeliveryRemark = Convert.ToString(legacyPayload("DeliRemark")).Trim()
'        sale.DeliveryPicked = (legacyDeliveryPicked = 1)

'        If sale.SaleType = "COD" AndAlso Not sale.DeliveryAID.HasValue Then
'            Throw New InvalidOperationException("COD Sale အတွက် Delivery Service ရွေးချယ်ရပါမည်။")
'        End If

'        If sale.DeliveryManAID.HasValue AndAlso Not sale.DeliveryAID.HasValue Then
'            Throw New InvalidOperationException("Rider ရွေးထားပါက Delivery Service လိုအပ်ပါသည်။")
'        End If

'        If sale.DeliveryPicked AndAlso Not sale.DeliveryManAID.HasValue Then
'            Throw New InvalidOperationException("Delivery Picked အဖြစ်သတ်မှတ်ရန် Rider ရွေးထားရပါမည်။")
'        End If
'        'sale.SubTotal = Math.Round(CDec(Sale_SubTotal_), 0)
'        'sale.DiscountTotal = Math.Round(CDec(Sale_Dis_), 0)
'        'sale.TaxTotal = Math.Round(CDec(Sale_Tax_), 0)
'        'sale.GrandTotal = Math.Round(CDec(Sale_NetTotal_), 0)

'        sale.SubTotal = GetSaleV2CanonicalSubTotal()
'        sale.DiscountTotal = RoundSaleMoneyV2(CDec(Sale_Dis_))
'        sale.TaxTotal = RoundSaleMoneyV2(CDec(Sale_Tax_))
'        sale.GrandTotal = sale.SubTotal - sale.DiscountTotal + sale.TaxTotal

'        '====================================================
'        ' Payment
'        '====================================================
'        Dim cashPaymentAccountId As Integer = 0

'        'If cashAmount > 0D Then
'        '    cashPaymentAccountId = ResolveLoginCashPaymentAccountIdV2()

'        '    sale.Payments.Add(
'        '    New SaleV2PaymentData With {
'        '        .PaymentAccountId = cashPaymentAccountId,
'        '        .PaymentAccountName = LoginCashAccount,
'        '        .PaymentType = "CASH",
'        '        .Amount = cashAmount
'        '    })
'        'End If

'        'If bankAmount > 0D Then
'        '    Dim bankPaymentAccountId As Integer =
'        '    ResolveBankPaymentAccountIdV2(bankName)

'        '    sale.Payments.Add(
'        '    New SaleV2PaymentData With {
'        '        .PaymentAccountId = bankPaymentAccountId,
'        '        .PaymentAccountName = bankName,
'        '        .PaymentType = "BANK",
'        '        .Amount = bankAmount
'        '    })
'        'End If

'        'Temporary backward compatibility
'        'If cashAmount > 0D Then
'        '    sale.PaymentAccountId = cashPaymentAccountId
'        '    sale.PaymentAccountName = LoginCashAccount

'        'ElseIf bankAmount > 0D Then
'        '    Dim bankPaymentAccountId As Integer =
'        '    sale.Payments.
'        '        First(Function(x) x.PaymentType = "BANK").
'        '        PaymentAccountId

'        '    sale.PaymentAccountId = bankPaymentAccountId
'        '    sale.PaymentAccountName = bankName
'        'Else
'        '    sale.PaymentAccountId = Nothing
'        '    sale.PaymentAccountName = ""
'        'End If

'        'COD has no CASH/BANK payment at Sale posting time.
'        'The full GrandTotal becomes DeliveryReceivableTotal on the server.
'        If sale.SaleType <> "COD" AndAlso payments IsNot Nothing Then
'            For Each p As SaleV2PaymentData In payments
'                sale.Payments.Add(
'                    New SaleV2PaymentData With {
'                        .PaymentAccountId = p.PaymentAccountId,
'                        .PaymentAccountName = p.PaymentAccountName,
'                        .PaymentType = If(p.PaymentType, "").Trim().ToUpperInvariant(),
'                        .Amount = p.Amount
'                    })
'            Next
'        End If

'        If sale.Payments.Count > 0 Then
'            sale.PaymentAccountId = sale.Payments(0).PaymentAccountId
'            sale.PaymentAccountName = sale.Payments(0).PaymentAccountName
'        Else
'            sale.PaymentAccountId = Nothing
'            sale.PaymentAccountName = ""
'        End If

'        sale.Legacy = legacyPayload

'        '====================================================
'        ' Sale Lines
'        '====================================================
'        Dim lineNo As Integer = 0

'        For Each row As DataRow In dt_Src.Rows
'            lineNo += 1
'            Dim isService As Boolean = row("Services").ToString() = "1" OrElse
'            row("Catg").ToString().Equals("Services", StringComparison.OrdinalIgnoreCase)
'            Dim line As New SaleV2LineData()

'            line.LineNumber = lineNo
'            line.Barcode = row("BCode").ToString()
'            line.StockName = row("StockName").ToString()

'            Dim saleUnit As String = row("duPriceName").ToString().Trim()
'            If isService AndAlso saleUnit = "" Then
'                saleUnit = "Service"
'            ElseIf saleUnit = "" Then
'                Throw New InvalidOperationException(
'                    line.Barcode & " selected Sale Unit မရှိပါ။")
'            End If
'            line.SaleUnit = saleUnit
'            line.Quantity = CDec(row("sQty"))
'            line.IsNoStock = Convert.ToInt32(row("isNoStock")) = 1
'            line.IsFOC = Convert.ToInt32(row("isFOC")) = 1
'            '================================================
'            ' Service / Stock Item
'            '================================================
'            If isService Then
'                line.LineType = "SERVICE"
'                line.LegacyStockAID = Nothing
'                line.BaseUnit = ""
'                line.UnitFactorToBase = 1D
'                line.BaseQuantity = 0D
'                line.IsNoStock = True

'                line.ServiceAID = CInt(ChangeNumber(row("SrvAID").ToString()))

'                Dim subServiceId As Integer = 0
'                If dt_Src.Columns.Contains("V2SubServiceAID") Then
'                    subServiceId = CInt(ChangeNumber(row("V2SubServiceAID").ToString()))
'                End If
'                If subServiceId > 0 Then
'                    line.SubServiceAID = subServiceId
'                Else
'                    line.SubServiceAID = Nothing
'                End If

'                line.ServiceCategorySnapshot =
'                    If(dt_Src.Columns.Contains("V2ServiceCategorySnapshot"),
'                       Convert.ToString(row("V2ServiceCategorySnapshot")).Trim(),
'                       "")

'                line.ServiceNameSnapshot =
'                    If(dt_Src.Columns.Contains("V2ServiceNameSnapshot"),
'                       Convert.ToString(row("V2ServiceNameSnapshot")).Trim(),
'                       line.StockName)

'                line.ServiceStaffSnapshot =
'                    If(dt_Src.Columns.Contains("V2ServiceStaffSnapshot"),
'                       Convert.ToString(row("V2ServiceStaffSnapshot")).Trim(),
'                       Convert.ToString(row("SrvStaff")).Trim())

'                line.PriceSourceCurrencyCode = "MMK"
'                line.PriceSourceUnitPrice = CDec(row("DpyPrice"))
'                line.PriceExchangeRate = 1D
'                line.UnitPriceMMK = CDec(row("DpyPrice"))

'            Else
'                line.LineType = "ITEM"
'                line.ServiceAID = Nothing
'                line.SubServiceAID = Nothing
'                line.ServiceCategorySnapshot = Nothing
'                line.ServiceNameSnapshot = Nothing
'                line.ServiceStaffSnapshot = Nothing

'                line.LegacyStockAID = Convert.ToInt32(row("V2LegacyStockAID"))
'                line.BaseUnit = row("V2BaseUnit").ToString()
'                line.UnitFactorToBase = CDec(row("V2FactorToBase"))
'                line.BaseQuantity = CDec(row("V2BaseQty"))
'                line.PriceSourceCurrencyCode = row("V2PriceCurrency").ToString()
'                line.PriceSourceUnitPrice = CDec(row("V2SourcePrice"))
'                line.PriceExchangeRate = CDec(row("V2PriceRate"))
'                'Current DpyPrice is final MMK sale-unit price
'                line.UnitPriceMMK = Math.Round(CDec(row("DpyPrice")), 0, MidpointRounding.AwayFromZero)
'            End If

'            '================================================
'            ' Unit Breakdown
'            '================================================
'            If Not isService Then

'                line.UnitBreakdown.Add(
'                New SaleV2UnitBreakdownData With {
'                    .SortOrder = 1,
'                    .UnitName = line.SaleUnit,
'                    .FactorToBase = line.UnitFactorToBase,
'                    .Quantity = line.Quantity,
'                    .BaseQuantity = line.BaseQuantity,
'                    .IsBaseUnit =
'                        line.SaleUnit.Equals(
'                            line.BaseUnit,
'                            StringComparison.OrdinalIgnoreCase)
'                })

'            Else

'                line.UnitBreakdown.Add(
'                New SaleV2UnitBreakdownData With {
'                    .SortOrder = 1,
'                    .UnitName = line.SaleUnit,
'                    .FactorToBase = 1D,
'                    .Quantity = line.Quantity,
'                    .BaseQuantity = 0D,
'                    .IsBaseUnit = True
'                })

'            End If

'            '================================================
'            ' Expiry / IMEI
'            '================================================
'            Dim expText As String = row("ExpDate").ToString().Trim()
'            Dim trackingType As String = "NONE"
'            If dt_Src.Columns.Contains("V2TrackingType") Then
'                trackingType = Convert.ToString(row("V2TrackingType")).Trim().ToUpperInvariant()
'            End If
'            If trackingType = "" Then trackingType = "NONE"
'            line.TrackingType = trackingType

'            Select Case trackingType
'                Case "EXPIRY"
'                    Dim expDate As DateTime
'                    If Not DateTime.TryParseExact(
'                        expText, "yyyy-MM-dd",
'                        Globalization.CultureInfo.InvariantCulture,
'                        Globalization.DateTimeStyles.None,
'                        expDate) Then
'                        Throw New InvalidOperationException(
'                            line.Barcode & " Expiry Date မမှန်ပါ။ yyyy-MM-dd format ဖြစ်ရပါမည်။")
'                    End If
'                    line.ExpiryDate = expDate
'                    line.IMEI = Nothing

'                Case "IMEI"
'                    If expText = "" Then
'                        Throw New InvalidOperationException(line.Barcode & " IMEI မရွေးရသေးပါ။")
'                    End If
'                    line.ExpiryDate = Nothing
'                    line.IMEI = expText

'                Case "NONE"
'                    line.ExpiryDate = Nothing
'                    line.IMEI = Nothing

'                Case Else
'                    Throw New InvalidOperationException(line.Barcode & " V2TrackingType မမှန်ပါ။")
'            End Select

'            '================================================
'            ' Discount classification (line TOTAL amounts)
'            '================================================
'            line.PromotionDiscount = 0D
'            line.ManualDiscount = 0D
'            'If Not line.IsFOC Then
'            '    Dim discountRate As Decimal = CDec(ChangeNumber(row("Discount").ToString()))
'            If Not line.IsFOC AndAlso DoDisEnter = False Then
'                Dim discountRate As Decimal = CDec(ChangeNumber(row("Discount").ToString()))
'                If discountRate > 0D Then
'                    Dim gross As Decimal = RoundSaleMoneyV2(line.Quantity * line.UnitPriceMMK)
'                    Dim lineDiscount As Decimal = Math.Round(gross * discountRate / 100D, 4, MidpointRounding.AwayFromZero)
'                    Dim source As String = "MANUAL"
'                    If dt_Src.Columns.Contains("V2DiscountSource") Then
'                        source = Convert.ToString(row("V2DiscountSource")).Trim().ToUpperInvariant()
'                    End If
'                    If source = "PROMOTION" Then
'                        line.PromotionDiscount = lineDiscount
'                    Else
'                        line.ManualDiscount = lineDiscount
'                    End If
'                End If
'            End If

'            sale.Lines.Add(line)

'        Next

'        'Keep the existing POS DiscountTotal as the exact monetary source of truth.
'        'Raw percentage math can contain fractions (e.g. 575 * 11% = 63.25 while POS total is 63).
'        'Put the rounding residual on the last discounted line so line classifications sum exactly.
'        If DoDisEnter Then

'            'Voucher / Global Discount
'            'Legacy POS already redistributed this discount across all non-FOC lines.
'            sale.PromotionDiscount = 0D
'            sale.ManualDiscount = 0D
'            sale.VoucherDiscount = sale.DiscountTotal

'        Else

'            'Promotion / Manual item discount
'            'Keep POS DiscountTotal as the exact monetary source of truth.
'            Dim classifiedTotal As Decimal = sale.Lines.Sum(Function(x) x.PromotionDiscount + x.ManualDiscount)
'            Dim classificationResidual As Decimal = sale.DiscountTotal - classifiedTotal
'            If Math.Abs(classificationResidual) > 0.0001D Then
'                Dim residualLine As SaleV2LineData = sale.Lines.LastOrDefault(Function(x) x.PromotionDiscount > 0D OrElse x.ManualDiscount > 0D)
'                If residualLine Is Nothing Then
'                    If Math.Abs(sale.DiscountTotal) > 0.01D Then
'                        Throw New InvalidOperationException("DiscountTotal ရှိသော်လည်း classified Sale line မတွေ့ပါ။")
'                    End If
'                ElseIf residualLine.ManualDiscount > 0D Then
'                    residualLine.ManualDiscount += classificationResidual
'                Else
'                    residualLine.PromotionDiscount += classificationResidual
'                End If
'            End If
'            sale.PromotionDiscount = sale.Lines.Sum(Function(x) x.PromotionDiscount)
'            sale.ManualDiscount = sale.Lines.Sum(Function(x) x.ManualDiscount)
'            sale.VoucherDiscount = 0D
'        End If
'        sale.DiscountTotal = sale.PromotionDiscount + sale.ManualDiscount + sale.VoucherDiscount
'        sale.GrandTotal = sale.SubTotal - sale.DiscountTotal + sale.TaxTotal


'        Dim dbg As String = Newtonsoft.Json.JsonConvert.SerializeObject(sale, Newtonsoft.Json.Formatting.Indented)

'        System.Diagnostics.Debug.WriteLine("===== BUILD SALE V2 DATA =====")
'        System.Diagnostics.Debug.WriteLine(dbg)
'        System.Diagnostics.Debug.WriteLine("===== END BUILD =====")

'        Return sale

'    End Function

'    Private Sub SetSaleDiscountTextV2(ByVal value As Decimal, Optional ByVal userEdited As Boolean = False)
'        _settingDiscountTextProgrammatically = True
'        Try
'            txtItDiscount.Text = value.ToString()
'        Finally
'            _settingDiscountTextProgrammatically = False
'        End Try
'        _discountEditedByUser = userEdited
'    End Sub

'    Private Sub txtItDiscount_TextChanged_V2(sender As Object, e As EventArgs) Handles txtItDiscount.TextChanged
'        If Not _settingDiscountTextProgrammatically Then
'            _discountEditedByUser = True
'        End If
'    End Sub

'    Private Sub DesignDGV(ByVal dgv As DataGridView)
'        With dgv
'            .BorderStyle = BorderStyle.None
'            .DefaultCellStyle.Font = Ft14
'            .ColumnHeadersDefaultCellStyle.Font = Ft14
'            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
'            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
'            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
'            .ColumnHeadersDefaultCellStyle.ForeColor = Color.Black

'            .AlternatingRowsDefaultCellStyle.BackColor = Color.White ' Color.FromArgb(247, 247, 247) ' Color.WhiteSmoke

'            .GridColor = Color.FromArgb(190, 190, 190)
'            .DefaultCellStyle.BackColor = Color.White 'Color.FromArgb(218, 218, 218)
'            .DefaultCellStyle.ForeColor = Color.Black
'            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(250, 250, 250)  'Color.WhiteSmoke ' Color.FromArgb(212, 228, 243)
'            .DefaultCellStyle.SelectionForeColor = Color.Black
'            .RowTemplate.Height = 60
'        End With
'    End Sub
'    Private Sub LoadSP()
'        pnSalePrice_1.Visible = False
'        pnSalePrice_2.Visible = False
'        pnSalePrice_3.Visible = False

'        Select Case St_NumSalePrice
'            Case 1
'                pnSalePrice_1.Visible = True
'            Case 2
'                pnSalePrice_1.Visible = True
'                pnSalePrice_2.Visible = True
'            Case 3
'                pnSalePrice_1.Visible = True
'                pnSalePrice_2.Visible = True
'                pnSalePrice_3.Visible = True
'            Case Else
'                pnSalePrice_1.Visible = True
'        End Select
'    End Sub
'    Private Sub ToolTpLoad()
'        _toolTip.Active = True
'        _toolTip.AutoPopDelay = 5000
'        _toolTip.IsBalloon = True
'        _toolTip.InitialDelay = 100
'        _toolTip.ToolTipIcon = ToolTipIcon.Info
'        _toolTip.SetToolTip(txtBarCode, "F1 (Sale Not Print),F2 (Sale and Print),F7 (Sale with Customer),F8 (Save Draft).")
'        _toolTip.SetToolTip(txtItDiscount, "Discount % or amount, rate.")
'    End Sub
'    'Private Sub LoadNewSrvName()
'    '    Dim ds As New DataSet
'    '    ds = New DataSet()
'    '    Dim da As SQLiteDataAdapter
'    '    'da = New SQLiteDataAdapter("Select SName From TblServices Group By SName", con_off)
'    '    da = New SQLiteDataAdapter("Select SName From TblServicesNew", con_off)
'    '    da.Fill(ds, "A")
'    '    Dim R As DataRow = ds.Tables("A").NewRow
'    '    R("SName") = ""
'    '    ds.Tables("A").Rows.InsertAt(R, 0)
'    '    FrmSetServices.cboService.DataSource = ds.Tables("A")
'    '    FrmSetServices.cboService.DisplayMember = "SName"
'    '    'LoadSrvUnit()
'    'End Sub
'    Private Sub DgvMoney()
'        If x_VrInPoint = True Then
'            SDgv.Columns(9).DefaultCellStyle.Format = "N2"
'            SDgv.Columns(7).DefaultCellStyle.Format = "N2"
'            SDgv.Columns(8).DefaultCellStyle.Format = "N2"
'        Else
'            SDgv.Columns(9).DefaultCellStyle.Format = "N0"
'            SDgv.Columns(7).DefaultCellStyle.Format = "N0"
'            SDgv.Columns(8).DefaultCellStyle.Format = "N0"
'        End If
'    End Sub

'    Public Sub LoadSaleSetting()
'        Me.TabStop = True
'        Me.Focus()
'        lblAdd.Visible = False
'        MstSaleOption.Visible = False
'        CtrlAdd()
'        DgvMoney()

'        'Intr_Condi = True

'        If Intr_Condi = True Then
'            If P_s_Sale = 0 Then
'                txtBarCode.Enabled = False
'                'MsgBox("Not Allowed!")
'                With FrmNoData
'                    .data_ = "Not Allowed!"
'                    .ShowDialog()
'                End With
'            Else
'                txtBarCode.Enabled = True
'            End If
'        End If
'        LoadQtyChk()

'        SDgv.Columns(11).Visible = False
'        txtItDiscount.Visible = is_SaleInDis
'        lblItDiscount.Visible = is_SaleInDis
'        txtItDiscount.Enabled = txtItDiscount.Visible
'        ChkDisPercent.Visible = txtItDiscount.Visible

'        SDgv.Columns(8).Visible = is_SaleInDis

'        If is_ExpiredUsed AndAlso is_ImeiUsed Then
'            With FrmNoData
'                .data_ = "Setting မှာ IMEI နှင့် Expiry Date ကို တစ်ပြိုင်နက်တည်း မဖွင့်ရပါ။ တစ်ခုသာရွေးပါ။"
'                .ShowDialog()
'            End With
'            txtBarCode.Enabled = False
'            Return
'        End If

'        If is_ExpiredUsed = True Then
'            SDgv.Columns(5).Visible = True
'            SDgv.Columns(5).HeaderText = "Expired date"
'            'lbl_ExpOrImei.Text = "Expired date"
'            OrgLocation()
'        ElseIf is_ImeiUsed = True Then
'            SDgv.Columns(5).Visible = True
'            'lbl_ExpOrImei.Text = "IMEI"
'            SDgv.Columns(5).HeaderText = "IMEI"
'            OrgLocation()
'        Else
'            SDgv.Columns(5).Visible = False
'            cboExpDate.Visible = False
'            lblExpireDate.Visible = cboExpDate.Visible
'            NewLocation()
'        End If

'        DgvEdit = False
'        DoDisEnter = False
'        _currentPromotionDiscountRate = 0D
'        _discountEditedByUser = False
'        ToolTpLoad()

'        If dt_Src.Columns.Count = 0 Then
'            dt_Src.Columns.AddRange(New DataColumn() {
'          New DataColumn("No", GetType(Integer)),
'          New DataColumn("StockName", GetType(String)),
'          New DataColumn("dQty", GetType(String)),
'          New DataColumn("BCode", GetType(String)),
'          New DataColumn("Catg", GetType(String)),
'          New DataColumn("Discount", GetType(Double)), '% သာထည့်ရန်
'          New DataColumn("DpyPrice", GetType(Double)),
'          New DataColumn("Total", GetType(Double)),
'          New DataColumn("duPriceName", GetType(String)), 'ကဒ်ဈေး
'          New DataColumn("uFormula", GetType(String)),
'          New DataColumn("Store", GetType(String)),
'          New DataColumn("SaleType", GetType(String)),
'          New DataColumn("Services", GetType(String)),
'          New DataColumn("CrStd", GetType(String)),
'          New DataColumn("pUName", GetType(String)),
'          New DataColumn("sUName", GetType(String)),
'          New DataColumn("pQty", GetType(Double)),
'          New DataColumn("sQty", GetType(Double)),
'          New DataColumn("oPrice", GetType(Double)),
'          New DataColumn("SaveSuName", GetType(String)),
'          New DataColumn("SaveSuQtyFList", GetType(String)),
'          New DataColumn("SaveSuQty", GetType(String)),
'          New DataColumn("ExpDate", GetType(String)),
'          New DataColumn("ChkCgPrice", GetType(Double)),
'          New DataColumn("SubCatg", GetType(String)),
'          New DataColumn("BrdnName", GetType(String)),
'          New DataColumn("isConsign", GetType(Integer)),
'          New DataColumn("TaxRate", GetType(Double)),
'             New DataColumn("isFOC", GetType(Integer)),
'              New DataColumn("LinkItem", GetType(String)),
'               New DataColumn("LinkQty", GetType(String)),
'                New DataColumn("SrvAID", GetType(Integer)),
'                 New DataColumn("SrvisTitle", GetType(Integer)),
'                 New DataColumn("SrvStaff", GetType(String)),
'                  New DataColumn("LinkRemark", GetType(String)),
'                    New DataColumn("LinkStaff", GetType(String)),
'                     New DataColumn("isNoStock", GetType(Integer)),
'                      New DataColumn("isNoTax", GetType(Integer)),
'                        New DataColumn("StockQty", GetType(Double)),
'                        New DataColumn("V2LegacyStockAID", GetType(Integer)),
'New DataColumn("V2BaseUnit", GetType(String)),
'New DataColumn("V2FactorToBase", GetType(Double)),
'New DataColumn("V2BaseQty", GetType(Double)),
'New DataColumn("V2PriceCurrency", GetType(String)),
'New DataColumn("V2SourcePrice", GetType(Double)),
'New DataColumn("V2PriceRate", GetType(Double)),
'New DataColumn("V2DiscountSource", GetType(String)),
'New DataColumn("V2TrackingType", GetType(String)),
'New DataColumn("V2SubServiceAID", GetType(Integer)),
'New DataColumn("V2ServiceCategorySnapshot", GetType(String)),
'New DataColumn("V2ServiceNameSnapshot", GetType(String)),
'New DataColumn("V2ServiceStaffSnapshot", GetType(String))
'        })
'            'isNoStock,isNoTax
'            'LinkStaff
'        End If
'        'SrvAID, SrvisTitle,SrvStaff
'        dt_Src.Rows.Clear()
'        If dt_TSUPrice.Columns.Count = 0 Then
'            dt_TSUPrice.Columns.AddRange(New DataColumn() {
'          New DataColumn("SUnit", GetType(String)),
'          New DataColumn("Stype", GetType(String)),
'          New DataColumn("CrStd", GetType(Integer)),
'           New DataColumn("Discount", GetType(Double)),
'          New DataColumn("Amt", GetType(Double)),
'             New DataColumn("SuQty", GetType(String)),
'           New DataColumn("StockName", GetType(String)),
'           New DataColumn("Barcode", GetType(String)),
'           New DataColumn("Catg", GetType(String)),
'           New DataColumn("UName", GetType(String)),
'             New DataColumn("SuQtyOne", GetType(Double)),
'             New DataColumn("SuList", GetType(String)),
'              New DataColumn("SaveSunit", GetType(String))
'           })
'        End If
'        UsedPoint = 0
'        dt_TSUPrice.Rows.Clear()
'        LoadSP()
'        Panel3.Visible = False
'        txtBcodeEnt.Text = ""
'        gImei = 0
'        gExp = 0
'        StkQty = 0
'        isCong = 0
'        isNoStock = 0
'        isNoTax = 0
'        SDgv.Rows.Clear()

'        SetSaleTypeBackColor()
'        pnSalePrice_1.BackColor = Color.FromArgb(255, 102, 0)


'        txtClrs_2()
'        CustID = 0
'        CustName = ""
'        sl_SubCatg = ""
'        sl_BrdnName = ""
'        txtBarCode.Focus()
'        lblAddUpdate.Visible = False
'        BtnServiceList.Visible = False
'        FirstLoadHide(False)
'    End Sub
'    Private Sub BtnServiceList_Click(sender As Object, e As EventArgs) Handles BtnServiceList.Click
'        ServiceClick()
'    End Sub

'    Private Sub DeleteStock()
'        lblAddUpdate.Visible = False
'        BtnServiceList.Visible = False
'        If CurrentSelectedRow IsNot Nothing Then
'            Try
'                If CurrentSelectedRow.Cells(1).Value.ToString = "" And CurrentSelectedRow.Cells(2).Value.ToString = "" Then
'                    'MsgBox("Can't Delete!")
'                    With FrmNoData
'                        .data_ = "Can't Delete!"
'                        .ShowDialog()
'                    End With
'                    Exit Sub
'                End If

'                With FrmYesNoDiaglo
'                    .lblStatus.Text = "You want to Delete Stock? Press(Yes)"
'                    .ShowDialog()
'                    If .isYes Then
'                        'SaleDgv is rebuilt in the same order as dt_Src, so remove the exact selected row.
'                        'This is required when the same Barcode appears multiple times for different IMEIs/expiry lots.
'                        Dim sourceIndex As Integer = CurrentSelectedRow.Index
'                        If sourceIndex >= 0 AndAlso sourceIndex < dt_Src.Rows.Count Then
'                            dt_Src.Rows.RemoveAt(sourceIndex)
'                        Else
'                            Throw New InvalidOperationException("Selected Sale row cannot be mapped to source data.")
'                        End If
'                        CurrentSelectedRow = Nothing
'                        dt_Src.AcceptChanges()
'                        AddingToDgv()
'                        vClrs()
'                    End If
'                End With
'            Catch ex As Exception

'            End Try
'        Else
'            With FrmNoData
'                .data_ = "Select row!"
'                .ShowDialog()
'            End With
'            'MsgBox("Select row!")
'        End If
'    End Sub
'    Private Sub ServiceClick()
'        lblAddUpdate.Visible = False
'        BtnServiceList.Visible = False
'        If CurrentSelectedRow IsNot Nothing Then
'            Try
'                Dim catg As String = CurrentSelectedRow.Cells(12).Value.ToString
'                If catg = "§Special" Then
'                    Dim Dr() As DataRow
'                    If CurrentSelectedRow.Cells(2).Value.ToString <> "" Then
'                        Dr = dt_Src.Select("Catg = '" & catg & "'")
'                        Dim itm_ As String = Dr(0).Item("LinkItem")
'                        Dim qty_ As String = Dr(0).Item("LinkQty")
'                        Dim rmk_ As String = Dr(0).Item("LinkRemark")
'                        Dim stf As String = Dr(0).Item("LinkStaff")
'                        getServiceItem(itm_, qty_, rmk_, stf)
'                    End If
'                End If
'            Catch ex As Exception

'            End Try
'        Else
'            With FrmNoData
'                .data_ = "Select row!"
'                .ShowDialog()
'            End With
'        End If
'    End Sub
'    Private Sub Edit_For_Service()
'        Try
'            Dim rw As Integer = 0
'            FrmSetServices.DGV_SubSrv.Rows.Clear()
'            Dim rows As DataRow() = dt_Src.Select(" SrvAID > '0' and BCode = '' and Services = '1'")
'            If rows.Count > 0 Then
'                For i As Integer = 0 To rows.Length - 1
'                    With FrmSetServices
'                        .DGV_SubSrv.Rows.Add()
'                        .DGV_SubSrv.Rows(rw).Cells(0).Value = rw + 1
'                        .DGV_SubSrv.Rows(rw).Cells(1).Value = rows(i).Item("StockName").ToString '.Replace(" - ", "")
'                        .DGV_SubSrv.Rows(rw).Cells(2).Value = rows(i).Item("pQty").ToString
'                        .DGV_SubSrv.Rows(rw).Cells(3).Value = rows(i).Item("pUName").ToString
'                        .DGV_SubSrv.Rows(rw).Cells(4).Value = rows(i).Item("pQty") * rows(i).Item("DpyPrice")
'                        .DGV_SubSrv.Rows(rw).Cells(5).Value = rows(i).Item("SrvStaff").ToString ' cboStaffName.Text dQty
'                        .DGV_SubSrv.Rows(rw).Cells(6).Value = rows(i).Item("DpyPrice")
'                        rw += 1
'                    End With
'                Next

'                'Delete From Old
'                Dim Dr() As DataRow
'                Dr = dt_Src.Select(" SrvAID > '0' and BCode = '' and Services = '1'")
'                For i As Integer = 0 To Dr.Length - 1
'                    dt_Src.Rows.Remove(Dr(i))
'                Next
'                dt_Src.AcceptChanges()
'                AddingToDgv()
'                'End
'                FrmSetServices.ShowDialog()
'            End If
'        Catch ex As Exception
'            With FrmNoData
'                .data_ = ex.Message
'                .ShowDialog()
'            End With
'        End Try
'    End Sub
'    Private Sub PreEdit_()
'        Try
'            If CurrentSelectedRow.Cells(5).Value.ToString <> "0" And CurrentSelectedRow.Cells(5).Value.ToString <> "" Then
'                With FrmYesNoDiaglo
'                    .lblStatus.Text = "Expired date or IMEI ဖြင့်အရောင်းစာရင်းသွင်းထားလျင် ပြင်မရပါ။ ဖျက်မည် Press(Yes)။"
'                    .ShowDialog()
'                    If .isYes Then
'                        DeleteStock()
'                    End If
'                End With

'                'Dim result As DialogResult = MessageBox.Show("Expired date or IMEI ဖြင့်အရောင်းစာရင်းသွင်းထားလျင် ပြင်မရပါ။ ဖျက်မည် Press(Yes)။", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
'                'Select Case result
'                '    Case DialogResult.Yes
'                '        DeleteStock()
'                '    Case DialogResult.No
'                '        Exit Sub
'                'End Select

'                Exit Sub
'            End If
'            If CurrentSelectedRow.Cells(1).Value.ToString = "" Then
'                Dim id As Integer = ChangeNumber(CurrentSelectedRow.Cells(13).Value.ToString)
'                Dim isTitle As Integer = ChangeNumber(CurrentSelectedRow.Cells(14).Value.ToString)
'                If id > 0 And isTitle = 0 Then
'                    Edit_For_Service()
'                    'If id > 0 And isTitle = 1 Then
'                    'Load_Edit_For_Service(id.ToString)
'                    Exit Sub
'                Else
'                    With FrmNoData
'                        .data_ = "ပြင်မရပါ, Service ခေါင်းစဉ်ကိုသာပြင်ရပါသည်။"
'                        .ShowDialog()
'                    End With
'                    'MsgBox("ပြင်မရပါ, Service ခေါင်းစဉ်ကိုသာပြင်ရပါသည်။")
'                    Exit Sub
'                End If
'            End If

'            Dim catg As String = CurrentSelectedRow.Cells(12).Value.ToString
'            If catg = "§Special" Then
'                BtnServiceList.Visible = True
'            Else
'                lblAddUpdate.Visible = True
'            End If

'            FirstLoadHide(True)
'            'lbl4Unit.Visible = False
'            'lblUnit4.Visible = False

'            txtBarCode.Text = CurrentSelectedRow.Cells(1).Value.ToString
'            txtStName.Text = CurrentSelectedRow.Cells(2).Value.ToString
'            txtBcodeEnt.Text = txtBarCode.Text
'            Panel3.Hide()
'            Dim SuP_Name As String = ""
'            Dim Num As Integer = ChangeNumber(CurrentSelectedRow.Cells(0).Value)
'            Dim rows As DataRow() = dt_Src.Select(" BCode = '" & CurrentSelectedRow.Cells(1).Value.ToString & "' and No = '" & Num & "'")
'            If rows.Count > 0 Then
'                tx_Price.Text = rows(0).Item("DpyPrice").ToString
'                Dim oldDiscountSource As String = ""
'                If dt_Src.Columns.Contains("V2DiscountSource") Then
'                    oldDiscountSource = Convert.ToString(rows(0).Item("V2DiscountSource")).Trim().ToUpperInvariant()
'                End If
'                If oldDiscountSource = "PROMOTION" Then
'                    _currentPromotionDiscountRate = CDec(ChangeNumber(rows(0).Item("Discount").ToString))
'                    SetSaleDiscountTextV2(_currentPromotionDiscountRate, False)
'                Else
'                    _currentPromotionDiscountRate = 0D
'                    SetSaleDiscountTextV2(CDec(ChangeNumber(rows(0).Item("Discount").ToString)), oldDiscountSource = "MANUAL")
'                End If
'                cboExpDate.DataSource = Nothing
'                Dim Su_Qty() As String = rows(0).Item("SaveSuQty").ToString.Split("¢")
'                Dim Su_List() As String = rows(0).Item("SaveSuName").ToString.Split("¢")

'                If Su_Qty(0) > 0 Then
'                    SaledUnitQty = Su_Qty(0)
'                    SaledUnitName = Su_List(0)
'                    SaledUnitPosition = 1
'                ElseIf Su_Qty(1) > 0 Then
'                    SaledUnitQty = Su_Qty(1)
'                    SaledUnitName = Su_List(1)
'                    SaledUnitPosition = 2
'                ElseIf Su_Qty(2) > 0 Then
'                    SaledUnitQty = Su_Qty(2)
'                    SaledUnitName = Su_List(2)
'                    SaledUnitPosition = 3
'                ElseIf Su_Qty(3) > 0 Then
'                    SaledUnitQty = Su_Qty(3)
'                    SaledUnitName = Su_List(3)
'                    SaledUnitPosition = 4
'                End If
'                lbl1Unit.Text = SaledUnitName
'                txtQty.Text = SaledUnitQty

'                'lbl1Unit.Text = Su_List(0)
'                'lbl_2Unit.Text = Su_List(1)
'                'lbl3Unit.Text = Su_List(2)
'                'lbl4Unit.Text = Su_List(3)
'                'txtQty.Text = Su_Qty(0)
'                'lbl_Unit2.Text = Su_Qty(1)
'                'lblUnit3.Text = Su_Qty(2)
'                'lblUnit4.Text = Su_Qty(3)
'                chk_EditItem.Enabled = False
'                If ChangeNumber(Su_Qty(0)) > 0 Then
'                    txtQty.Enabled = True
'                    txtQty.Visible = True
'                Else
'                    txtQty.Enabled = False
'                End If
'                If ChangeNumber(Su_Qty(1)) > 0 Then
'                    '    lbl_Unit2.Enabled = True
'                    'Else
'                    '    lbl_Unit2.Enabled = False
'                End If

'                If ChangeNumber(Su_Qty(2)) > 0 Then
'                    '    lblUnit3.Enabled = True
'                    'Else
'                    '    lblUnit3.Enabled = False
'                End If

'                lbl1Unit.Visible = txtQty.Enabled
'                'lbl2Unit.Visible = lbl_Unit2.Enabled
'                'lbl3Unit.Visible = lblUnit3.Enabled

'                txtQty.Visible = txtQty.Enabled

'                'lbl_Unit2.Visible = lbl_Unit2.Enabled
'                'lblUnit3.Visible = lblUnit3.Enabled
'                'lblUnit4.Visible = lblUnit4.Enabled
'                CalAmount()
'            Else
'                With FrmNoData
'                    .data_ = "ပြင်မရပါ"
'                    .ShowDialog()
'                End With
'                'MsgBox("ပြင်မရပါ")
'                Exit Sub
'            End If
'            'txtClrs_sUnit()
'        Catch ex As Exception
'            txtClrs_sUnit()
'            MsgBox("Error." & ex.Message)
'        End Try
'    End Sub
'    Private Sub Edit_()
'        chk_EditItem.Enabled = True
'        lblAddUpdate.Visible = False
'        BtnServiceList.Visible = False
'        If CurrentSelectedRow IsNot Nothing Then
'            Try
'                'Dim SuP_Name As String = ""
'                Dim Num As Integer = ChangeNumber(CurrentSelectedRow.Cells(0).Value)
'                Dim gRow As DataRow() = dt_Src.Select(" No = '" & Num & "'")
'                If gRow.Count > 0 Then
'                    'Public SaledUnitQty As Boolean
'                    'Public SaledUnitPosition As Integer
'                    'Public SaledUnitName As String
'                    Dim Suq As String = "" ' txtQty.Text & "¢" & lbl_Unit2.Text & "¢" & lblUnit3.Text & "¢" & lblUnit4.Text
'                    Select Case SaledUnitPosition
'                        Case 1
'                            Suq = SaledUnitQty & "¢¢¢"
'                        Case 2
'                            Suq = "¢" & SaledUnitQty & "¢¢"
'                        Case 3
'                            Suq = "¢¢" & SaledUnitQty & "¢"
'                        Case 4
'                            Suq = "¢¢¢" & SaledUnitQty
'                    End Select

'                    Dim SuPName As String = gRow(0).Item("duPriceName").ToString
'                    Dim Su_Name() As String = gRow(0).Item("SaveSuName").ToString.Split("¢")
'                    Dim Su_Flist() As String = gRow(0).Item("SaveSuQtyFList").ToString.Split("¢")
'                    Dim SuQtyOne_ As Double = 0
'                    For r As Integer = 0 To Su_Name.Length - 1
'                        If Su_Name(r) = SuPName Then
'                            SuQtyOne_ = r + 1 'Su_Flist(r)
'                            Exit For
'                        End If
'                    Next
'                    'New Adding
'                    'Dim Dis_Rate As Double = ChangeNumber(txtItDiscount.Text)
'                    'Dim Dis_ As Double = 0
'                    'If is_Foc = 0 Then Dis_ = Dis_Rate
'                    'End Adding
'                    Dim dpy_Sprice As Double = ChangeNumber(tx_Price.Text)
'                    Dim t_sQty As Double = Cal_SaleTotal(Su_Flist(0), Su_Flist(1), Su_Flist(2), Su_Flist(3), SuQtyOne_)
'                    Dim pQty As Double = Cal_PurchaseTotal(Su_Flist(0), Su_Flist(1), Su_Flist(2), Su_Flist(3))
'                    Dim Dis_ As Double = ChangeNumber(txtItDiscount.Text)
'                    'Dim Dis_Rate As Double = ChangeNumber(txtItDiscount.Text)
'                    'Dis_Rate = ChangeNumber(txtItDiscount.Text)
'                    'Dis_ = (dpy_Sprice * Dis_Rate) / 100
'                    Dim is_Foc As Integer = 0

'                    If chk_SaleFoc.Checked Then is_Foc = 1
'                    If is_Foc = 1 Then Dis_ = 0
'                    Dim Q_Sp As Double = dpy_Sprice
'                    If t_sQty <= 0 Then
'                        RmRow()
'                        With frmQtyNotEnoung
'                            .lblData.Text = "အရေအတွက်ပြင်မရပါ အရောင်းစာရင်ပြန်ထည့်ပါ"
'                            .ShowDialog()
'                        End With

'                        txtBarCode.Focus()
'                        Exit Sub
'                    Else
'                        'Start 
'                        Dim dt As DataTable
'                        Dim jsonObject As New JObject()
'                        jsonObject("RegKey") = RegKey
'                        jsonObject("BCode") = txtBarCode.Text
'                        jsonObject("LoginStore") = LoginStore
'                        jsonObject("is_ExpiredUsed") = is_ExpiredUsed
'                        jsonObject("is_ImeiUsed") = is_ImeiUsed
'                        Dim jsonToSend As String = jsonObject.ToString()
'                        Try
'                            Me.Cursor = Cursors.WaitCursor
'                            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Sale/BarCode_KeyDown_2", jsonToSend)
'                            Me.Cursor = Cursors.Arrow
'                            If api.Success Then
'                                dt = api.Table
'                            Else
'                                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
'                                Exit Sub
'                            End If
'                        Catch ex As Exception
'                            Me.Cursor = Cursors.Arrow
'                            Exit Sub
'                        End Try
'                        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
'                            Dim catg As String = gRow(0).Item("Catg").ToString()
'                            Dim punit As String = gRow(0).Item("pUName").ToString()
'                            Dim ReaminQty As Double = dt.Rows(0).Item("Qty")
'                            If is_StockQtyNoSale = False And catg <> "Services" And isNoStock = 0 And Intr_Condi Then
'                                If ReaminQty < pQty Then
'                                    With frmQtyNotEnoung
'                                        .lblData.Text = "အရေအတွက် မလုံလောက်ပါ - လက်ကျန် (" & ReaminQty & " " & punit & ")"
'                                        .ShowDialog()
'                                    End With

'                                    Exit Sub
'                                End If
'                            End If
'                        End If
'                        'End

'                    End If
'                    Dim dQty As String = RtnSUnitLintl(gRow(0).Item("SaveSuName").ToString) ', Suq, gRow(0).Item("pUName").ToString)
'                    'Dim dQty As String = Get_Lst(0)
'                    gRow(0).Item("dQty") = dQty
'                    gRow(0).Item("Total") = t_sQty * dpy_Sprice
'                    gRow(0).Item("pQty") = pQty
'                    gRow(0).Item("sQty") = t_sQty
'                    gRow(0).Item("SaveSuQty") = Suq
'                    gRow(0).Item("Discount") = Dis_
'                    If dt_Src.Columns.Contains("V2DiscountSource") Then
'                        If is_Foc = 1 OrElse Math.Abs(Dis_) < 0.000001 Then
'                            gRow(0).Item("V2DiscountSource") = "NONE"
'                        ElseIf Not _discountEditedByUser AndAlso
'                               _currentPromotionDiscountRate > 0D AndAlso
'                               Math.Abs(CDec(Dis_) - _currentPromotionDiscountRate) < 0.000001D Then
'                            gRow(0).Item("V2DiscountSource") = "PROMOTION"
'                        Else
'                            gRow(0).Item("V2DiscountSource") = "MANUAL"
'                        End If
'                    End If
'                    gRow(0).Item("DpyPrice") = dpy_Sprice
'                    RefreshSaleV2Snapshot(gRow(0))
'                Else
'                    With FrmNoData
'                        .data_ = "ပြင်မရပါ"
'                        .ShowDialog()
'                    End With
'                    'MsgBox("ပြင်မရပါ")
'                    Exit Sub
'                End If
'                CurrentSelectedRow = Nothing
'                dt_Src.AcceptChanges()
'                AddingToDgv()
'                txtClrs_sUnit()
'                vClrs()
'                With FrmNoData
'                    .data_ = "Edit Complete!"
'                    .ShowDialog()
'                End With
'                'MsgBox("Edit Complete!")
'            Catch ex As Exception
'                txtClrs_sUnit()
'                vClrs()
'                With FrmNoData
'                    .data_ = "Error." & ex.Message
'                    .ShowDialog()
'                End With
'                'MsgBox("Error." & ex.Message)
'            End Try
'        Else
'            With FrmNoData
'                .data_ = "Select row!"
'                .ShowDialog()
'            End With
'            'MsgBox("Select row!")
'        End If
'    End Sub
'    Private Sub vClrs()
'        sl_SubCatg = ""
'        sl_BrdnName = ""
'        dt_TSUPrice.Rows.Clear()
'        txtBcodeEnt.Text = ""
'        tx_ExpDate.Text = ""
'        tx_ExpQty.Text = ""
'        gImei = 0
'        gExp = 0
'        StkQty = 0
'        isCong = 0
'        isNoStock = 0
'        isNoTax = 0
'        txtBarCode.Text = ""
'        txtStName.Text = ""
'        txtQty.Text = ""
'        tx_Price.Text = ""
'        txtItDiscount.Text = ""
'        txtGTotal.Text = ""
'        chkSaleFoc.Checked = False
'        txtClrs_sUnit()
'        txtBarCode.Focus()
'    End Sub
'    Private Sub BCodeKeyDown() 'ByVal pSizeStr As String)
'        Try
'            Dim sU1Qty As Double = 0
'            Dim sU2Qty As Double = 0
'            Dim sU3Qty As Double = 0
'            Dim sU4Qty As Double = 0
'            chk_EditItem.Enabled = True
'            Dim lblu1 As String = ""
'            Dim lblu2 As String = ""
'            Dim lblu3 As String = ""
'            Dim lblu4 As String = ""

'            Dim Q_Sp As Double = 0
'            Dim Dis_ As Double = 0

'            gImei = 0
'            gExp = 0
'            StkQty = 0
'            isCong = 0
'            isNoStock = 0
'            isNoTax = 0
'            Dim dt As DataTable
'            If Intr_Condi = False Then
'                'ဒီ Internet မရတဲ့ အခါမှာ TblPurchasePrice,TblStockIMEI မှာ update လုပ်မယ် ကျန်တဲ့အချိန် မလုပ်ဘူး
'                'SF ဝင်ထွက်မှာ last update ကို down မယ် ဒီ TblPurchasePrice,TblStockIMEI Table ၂ ခုပဲ
'                ' "INSERT INTO TblPurchasePrice (SName,Qty,Price,Store,rKey,ExpDate)
'                'TblStockIMEI (Barcode,Store,IMEI,rKey)
'                Dim ds As New DataSet
'                ds = New DataSet()
'                Dim strQuery As String = " Where S.Barcode = '" & txtBarCode.Text & "' and S.Store = '" & LoginStore & "'"
'                Dim exp As String = "0 as exp,"
'                If is_ExpiredUsed = True Then
'                    exp = "CASE  WHEN EXISTS (SELECT 1  FROM TblPurchasePrice AS i  WHERE i.SName = S.Barcode AND i.Store = S.Store) THEN 1   ELSE 0  END AS exp,"
'                End If
'                Dim ime As String = "0 as imei,"
'                If is_ImeiUsed = True Then
'                    ime = " CASE  WHEN EXISTS (SELECT 1  FROM TblStockIMEI AS i  WHERE i.Barcode = S.Barcode AND i.Store = S.Store) THEN 1 ELSE 0  END AS imei,"
'                End If
'                Dim Pm As String = " LEFT JOIN TblPromotion AS P ON  P.Store = S.Store   AND P.Barcode = S.Barcode  AND date('now', 'localtime')  BETWEEN P.StartDate AND P.EndDate "
'                Dim n_ As String = "SELECT " & exp & ime & "S.Barcode,S.StockName,S.Catg,S.UName,S.sUName,S.CrStd,S.SPrice1,
'                        S.SPrice2, S.SPrice3,S.Su2Price1,S.Su2Price2, S.Su2Price3,S.Su3Price1, S.Su3Price2, S.Su3Price3,S.Su4Price1, S.Su4Price2,
'                        S.Su4Price3,S.FSPrice1,S.FSPrice2,S.FSPrice3,S.FSu2Price1, S.FSu2Price2, IFNULL(P.DiscountP1, 0) AS D1,IFNULL(P.DiscountP2, 0) AS D2, IFNULL(P.DiscountP3, 0) AS D3,
'                        S.FSu2Price3,S.FSu3Price1,S.FSu3Price2,S.FSu3Price3,S.FSu4Price1, S.FSu4Price2, S.FSu4Price3,D.u1Name, D.u2Name, 
'                        D.u3Name,D.u4Name,D.u1Qty,D.u2Qty,D.u3Qty, D.u4Qty,S.SubCatg,S.BrdnName,S.Qty,S.isConsign,S.isNoStock,S.isNoTax FROM TblStock AS S
'                        LEFT JOIN TblSaleUnit AS D ON S.sUName = D.sUName " & Pm & strQuery & ";"
'                Dim da As SQLiteDataAdapter
'                da = New SQLiteDataAdapter(n_, con_off)
'                da.Fill(ds, "A")
'                dt = ds.Tables("A")
'            Else
'                Dim jsonObject As New JObject()
'                jsonObject("RegKey") = RegKey
'                jsonObject("BCode") = txtBarCode.Text
'                jsonObject("LoginStore") = LoginStore
'                jsonObject("is_ExpiredUsed") = is_ExpiredUsed
'                jsonObject("is_ImeiUsed") = is_ImeiUsed
'                Dim jsonToSend As String = jsonObject.ToString()
'                Try
'                    Me.Cursor = Cursors.WaitCursor
'                    Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Sale/BarCode_KeyDown_2", jsonToSend)
'                    Me.Cursor = Cursors.Arrow
'                    If api.Success Then
'                        dt = api.Table
'                    Else
'                        With FrmNoData
'                            .data_ = "Error: " & api.Message & " (Code: " & api.ErrorCode & ")"
'                            .ShowDialog()
'                        End With
'                        'MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
'                        Exit Sub
'                    End If
'                Catch ex As Exception
'                    Me.Cursor = Cursors.Arrow
'                    Exit Sub
'                End Try
'            End If
'            FirstLoadHide(True)
'            dt_TSUPrice.Rows.Clear()
'            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
'                With dt.Rows(0)
'                    gImei = .Item("imei")
'                    gExp = .Item("exp")
'                    StkQty = .Item("Qty")
'                    isCong = .Item("isConsign")
'                    isNoStock = .Item("isNoStock")
'                    isNoTax = .Item("isNoTax")

'                    txtBcodeEnt.Text = .Item("Barcode").ToString
'                    txtStName.Text = .Item("StockName").ToString
'                    sl_SubCatg = .Item("SubCatg").ToString
'                    sl_BrdnName = .Item("BrdnName").ToString
'                    StockCur_Std = .Item("CrStd")
'                    sU1Qty = ChangeNumber(.Item("u1Qty").ToString)
'                    sU2Qty = ChangeNumber(.Item("u2Qty").ToString)
'                    'txtU2QtyChk.Text = sU2Qty
'                    sU3Qty = ChangeNumber(.Item("u3Qty").ToString)
'                    sU4Qty = ChangeNumber(.Item("u4Qty").ToString)

'                    Dim SuQty As String = sU1Qty & "¢" & sU2Qty & "¢" & sU3Qty & "¢" & sU4Qty
'                    lblu1 = .Item("u1Name").ToString
'                    lblu2 = .Item("u2Name").ToString
'                    lblu3 = .Item("u3Name").ToString
'                    lblu4 = .Item("u4Name").ToString
'                    Dim SuList As String = lblu1 & "¢" & lblu2 & "¢" & lblu3 & "¢" & lblu4

'                    lblAdd.Visible = True
'                    If lblu1 <> "" Then
'                        If StockCur_Std = 1 And Std_Currency <> "" Then
'                            dt_TSUPrice.Rows.Add(New Object() {lblu1, "လက်လီ", 1, ChangeNumber(.Item("D1").ToString), .Item("FSPrice1") * Currency_Rate, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 1, SuList, .Item("sUName")})
'                            dt_TSUPrice.Rows.Add(New Object() {lblu1, "လက်ကား ၁", 1, ChangeNumber(.Item("D2").ToString), .Item("FSPrice2") * Currency_Rate, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 1, SuList, .Item("sUName")})
'                            dt_TSUPrice.Rows.Add(New Object() {lblu1, "လက်ကား ၂", 1, ChangeNumber(.Item("D3").ToString), .Item("FSPrice3") * Currency_Rate, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 1, SuList, .Item("sUName")})
'                            dt_TSUPrice.Rows.Add(New Object() {lblu1, "လက်ဆောင်", 1, 0, 0, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 1, SuList, .Item("sUName")})
'                        Else
'                            dt_TSUPrice.Rows.Add(New Object() {lblu1, "လက်လီ", 0, ChangeNumber(.Item("D1").ToString), .Item("SPrice1"), SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 1, SuList, .Item("sUName")})
'                            dt_TSUPrice.Rows.Add(New Object() {lblu1, "လက်ကား ၁", 0, ChangeNumber(.Item("D2").ToString), .Item("SPrice2"), SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 1, SuList, .Item("sUName")})
'                            dt_TSUPrice.Rows.Add(New Object() {lblu1, "လက်ကား ၂", 0, ChangeNumber(.Item("D3").ToString), .Item("SPrice3"), SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 1, SuList, .Item("sUName")})
'                            dt_TSUPrice.Rows.Add(New Object() {lblu1, "လက်ဆောင်", 0, 0, 0, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 1, SuList, .Item("sUName")})
'                        End If
'                    End If
'                    If lblu2 <> "" Then
'                        If StockCur_Std = 1 And Std_Currency <> "" Then
'                            dt_TSUPrice.Rows.Add(New Object() {lblu2, "လက်လီ", 1, ChangeNumber(.Item("D1").ToString), .Item("FSu2Price1") * Currency_Rate, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 2, SuList, .Item("sUName")})
'                            dt_TSUPrice.Rows.Add(New Object() {lblu2, "လက်ကား ၁", 1, ChangeNumber(.Item("D2").ToString), .Item("FSu2Price2") * Currency_Rate, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 2, SuList, .Item("sUName")})
'                            dt_TSUPrice.Rows.Add(New Object() {lblu2, "လက်ကား ၂", 1, ChangeNumber(.Item("D3").ToString), .Item("FSu2Price3") * Currency_Rate, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 2, SuList, .Item("sUName")})
'                            dt_TSUPrice.Rows.Add(New Object() {lblu2, "လက်ဆောင်", 1, 0, 0, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 2, SuList, .Item("sUName")})
'                        Else
'                            dt_TSUPrice.Rows.Add(New Object() {lblu2, "လက်လီ", 0, ChangeNumber(.Item("D1").ToString), .Item("Su2Price1"), SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 2, SuList, .Item("sUName")})
'                            dt_TSUPrice.Rows.Add(New Object() {lblu2, "လက်ကား ၁", 0, ChangeNumber(.Item("D2").ToString), .Item("Su2Price2"), SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 2, SuList, .Item("sUName")})
'                            dt_TSUPrice.Rows.Add(New Object() {lblu2, "လက်ကား ၂", 0, ChangeNumber(.Item("D3").ToString), .Item("Su2Price3"), SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 2, SuList, .Item("sUName")})
'                            dt_TSUPrice.Rows.Add(New Object() {lblu2, "လက်ဆောင်", 0, 0, 0, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 2, SuList, .Item("sUName")})
'                        End If
'                    End If
'                    If lblu3 <> "" Then
'                        If StockCur_Std = 1 And Std_Currency <> "" Then
'                            dt_TSUPrice.Rows.Add(New Object() {lblu3, "လက်လီ", 1, ChangeNumber(.Item("D1").ToString), .Item("FSu3Price1") * Currency_Rate, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 3, SuList, .Item("sUName")})
'                            dt_TSUPrice.Rows.Add(New Object() {lblu3, "လက်ကား ၁", 1, ChangeNumber(.Item("D2").ToString), .Item("FSu3Price2") * Currency_Rate, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 3, SuList, .Item("sUName")})
'                            dt_TSUPrice.Rows.Add(New Object() {lblu3, "လက်ကား ၂", 1, ChangeNumber(.Item("D3").ToString), .Item("FSu3Price3") * Currency_Rate, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 3, SuList, .Item("sUName")})
'                            dt_TSUPrice.Rows.Add(New Object() {lblu3, "လက်ဆောင်", 1, 0, 0, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 3, SuList, .Item("sUName")})
'                        Else
'                            dt_TSUPrice.Rows.Add(New Object() {lblu3, "လက်လီ", 0, ChangeNumber(.Item("D1").ToString), .Item("Su3Price1"), SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 3, SuList, .Item("sUName")})
'                            dt_TSUPrice.Rows.Add(New Object() {lblu3, "လက်ကား ၁", 0, ChangeNumber(.Item("D2").ToString), .Item("Su3Price2"), SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 3, SuList, .Item("sUName")})
'                            dt_TSUPrice.Rows.Add(New Object() {lblu3, "လက်ကား ၂", 0, ChangeNumber(.Item("D3").ToString), .Item("Su3Price3"), SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 3, SuList, .Item("sUName")})
'                            dt_TSUPrice.Rows.Add(New Object() {lblu3, "လက်ဆောင်", 0, 0, 0, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 3, SuList, .Item("sUName")})
'                        End If
'                    End If
'                    If lblu4 <> "" Then
'                        If StockCur_Std = 1 And Std_Currency <> "" Then
'                            dt_TSUPrice.Rows.Add(New Object() {lblu4, "လက်လီ", 1, ChangeNumber(.Item("D1").ToString), .Item("FSu4Price1") * Currency_Rate, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 4, SuList, .Item("sUName")})
'                            dt_TSUPrice.Rows.Add(New Object() {lblu4, "လက်ကား ၁", 1, ChangeNumber(.Item("D2").ToString), .Item("FSu4Price2") * Currency_Rate, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 4, SuList, .Item("sUName")})
'                            dt_TSUPrice.Rows.Add(New Object() {lblu4, "လက်ကား ၂", 1, ChangeNumber(.Item("D3").ToString), .Item("FSu4Price3") * Currency_Rate, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 4, SuList, .Item("sUName")})
'                            dt_TSUPrice.Rows.Add(New Object() {lblu4, "လက်ဆောင်", 1, 0, 0, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 4, SuList, .Item("sUName")})
'                        Else
'                            dt_TSUPrice.Rows.Add(New Object() {lblu4, "လက်လီ", 0, ChangeNumber(.Item("D1").ToString), .Item("Su4Price1"), SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 4, SuList, .Item("sUName")})
'                            dt_TSUPrice.Rows.Add(New Object() {lblu4, "လက်ကား ၁", 0, ChangeNumber(.Item("D2").ToString), .Item("Su4Price2"), SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 4, SuList, .Item("sUName")})
'                            dt_TSUPrice.Rows.Add(New Object() {lblu4, "လက်ကား ၂", 0, ChangeNumber(.Item("D3").ToString), .Item("Su4Price3"), SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 4, SuList, .Item("sUName")})
'                            dt_TSUPrice.Rows.Add(New Object() {lblu4, "လက်ဆောင်", 0, 0, 0, SuQty, .Item("StockName"), .Item("Barcode"), .Item("Catg"), .Item("UName"), 4, SuList, .Item("sUName")})
'                        End If
'                    End If
'                    If chk_SaleFoc.Checked Then
'                        Q_Sp = .Item("SPrice1")
'                        Dis_ = 0
'                        If StockCur_Std = 1 Then
'                            If Std_Currency <> "" Then
'                                Q_Sp = .Item("FSPrice1") * Currency_Rate
'                            End If
'                        End If
'                    Else
'                        Dim SaleType As String = SelectSaleType()
'                        Select Case SaleType'Cbo_SType.Text
'                            Case "လက်လီ"
'                                Q_Sp = .Item("SPrice1")
'                                Dis_ = ChangeNumber(.Item("D1").ToString)
'                                If StockCur_Std = 1 Then
'                                    If Std_Currency <> "" Then
'                                        Q_Sp = .Item("FSPrice1") * Currency_Rate
'                                    End If
'                                End If
'                            Case "လက်ကား ၁"
'                                Q_Sp = .Item("SPrice2")
'                                Dis_ = ChangeNumber(.Item("D2").ToString)
'                                If StockCur_Std = 1 Then
'                                    If Std_Currency <> "" Then
'                                        Q_Sp = .Item("FSPrice2") * Currency_Rate
'                                    End If
'                                End If
'                            Case "လက်ကား ၂"
'                                Q_Sp = .Item("SPrice3")
'                                Dis_ = ChangeNumber(.Item("D3").ToString)
'                                If StockCur_Std = 1 Then
'                                    If Std_Currency <> "" Then
'                                        Q_Sp = .Item("FSPrice3") * Currency_Rate
'                                    End If
'                                End If
'                        End Select
'                    End If
'                End With
'            Else
'                lblAdd.Visible = False
'                txtBcodeEnt.Text = ""
'                'CkDownToSqLite()
'                With FrmNoData
'                    .data_ = "စာရင်းသွင်းထားခြင်းမရှိပါ။"
'                    .ShowDialog()
'                End With
'                'MsgBox("စာရင်းသွင်းထားခြင်းမရှိပါ။")
'                txtBarCode.Focus()
'                Exit Sub
'            End If
'            cboExpDate.DataSource = Nothing
'            'If (gExp > 0 Or gImei > 0) Then 'Canonical V2 tracking selection
'            If gImei > 0 Then
'                '    If Exp_Select() Then
'                '        Exit Sub
'                '    End If
'                'Else
'                lbl1Unit.Text = lblu1
'                txtGTotal.Text = "0"
'                _currentPromotionDiscountRate = CDec(Dis_)
'                SetSaleDiscountTextV2(CDec(Dis_), False)
'                tx_Price.Text = Q_Sp ' ပထမ unit လက်လီဈေး
'                txtoPrice.Text = Q_Sp

'                Dim d As Boolean = Imei_Select()
'                If Not d Then
'                    Exit Sub
'                Else
'                    SaledUnitQty = 1
'                    SaledUnitPosition = 1
'                    SaledUnitName = lblu1
'                    txtQty.Text = SaledUnitQty
'                    lbl1Unit.Text = SaledUnitName
'                    txtQty.Text = "1"
'                End If
'                Exit Sub
'            End If
'            'End If

'            lbl1Unit.Text = lblu1
'            With FrmSetSaleQty
'                .txtU1.Text = lblu1
'                .txtU2.Text = lblu2
'                .txtU3.Text = lblu3
'                .txtU4.Text = lblu4

'                .SaleU1 = sU1Qty
'                .SaleU2 = sU2Qty
'                .SaleU3 = sU3Qty
'                .SaleU4 = sU4Qty
'            End With
'            txtQty.Text = "0"

'            txtQty.Enabled = chk_EditItem.Checked
'            If chk_EditItem.Checked Then
'                tx_Price.ReadOnly = False
'            Else
'                tx_Price.ReadOnly = True
'            End If

'            _currentPromotionDiscountRate = CDec(Dis_)
'            SetSaleDiscountTextV2(CDec(Dis_), False)
'            tx_Price.Text = Q_Sp ' ပထမ unit လက်လီဈေး
'            txtoPrice.Text = Q_Sp

'            SaledUnitQty = 0
'            SaledUnitPosition = 1
'            SaledUnitName = lblu1
'            If sU2Qty > 0 Then
'                txtQty.Enabled = True
'                FrmSetSaleQty.txtQty.Text = ""
'                FrmSetSaleQty.ShowDialog()
'                txtQty.Text = SaledUnitQty
'                lbl1Unit.Text = SaledUnitName
'            End If
'            With FrmSetSaleQty
'                If lblu2 <> "" Then
'                    .txtU2.Visible = True
'                Else
'                    .txtU2.Visible = False
'                End If

'                If lblu3 <> "" Then
'                    .txtU3.Visible = True
'                Else
'                    .txtU3.Visible = False
'                End If
'            End With
'            If txtQty.Enabled = False And sU2Qty = 0 And gExp = 0 And gImei = 0 Then
'                txtQty.Text = "1"
'                If txtBcodeEnt.Text <> "" And txtBarCode.Text <> "" Then AddToSell()
'                Exit Sub
'            End If
'            'End Direct Sell
'            If txtQty.Enabled = False Then 'sU2Qty = 0 And
'                txtQty.Text = "1"
'                txtQty.Enabled = True
'                'Set imei
'                If cboExpDate.Items.Count > 0 Then
'                    Dim isDropDown_ As Boolean = False
'                    Try
'                        cboExpDate.Focus()
'                        cboExpDate.DroppedDown = True
'                        isDropDown_ = True
'                    Catch ex As Exception

'                    End Try
'                End If
'                'End imei
'                If txtQty.Enabled = True Then
'                    txtQty.Focus()
'                    txtQty.SelectAll()
'                    Exit Sub
'                End If
'            Else
'                If txtQty.Enabled = True Then 'sU2Qty = 0 And
'                    txtQty.Text = "1"
'                    'lblUShow.Text = lblu1
'                    txtQty.Focus()
'                    txtQty.SelectAll()
'                    Exit Sub
'                End If
'            End If

'            If tx_Price.ReadOnly = False Then
'                tx_Price.Focus()
'                tx_Price.SelectAll()
'            ElseIf txtItDiscount.Enabled Then
'                txtItDiscount.Focus()
'                txtItDiscount.SelectAll()
'            Else
'                If txtBcodeEnt.Text <> "" And txtBarCode.Text <> "" Then AddToSell()
'            End If

'        Catch ex As Exception
'            lblAdd.Visible = False
'            With FrmNoData
'                .data_ = "message: " & ex.Message
'                .ShowDialog()
'            End With
'            'MsgBox("message: " & ex.Message)
'        End Try
'    End Sub
'    Private Sub txtBarCode_MouseDown(sender As Object, e As KeyEventArgs) Handles txtBarCode.KeyDown
'        Select Case e.KeyData
'            Case Keys.Down

'                If Panel3.Visible = True And DataGridView2.RowCount > 0 Then
'                    DataGridView2.Focus()
'                    DataGridView2.Rows(0).Selected = True
'                End If

'            Case Keys.F12
'                With frmFindStockNew
'                    .StName = LoginStore
'                    .ShowDialog()
'                    txtBarCode.Text = .SelectBCode
'                    tx_Barcode.Text = .SelectBCode
'                End With

'            Case Keys.F3
'                Action_Sale(Keys.F3)
'            Case Keys.F2
'                Action_Sale(Keys.F2)
'            Case Keys.F1
'                Action_Sale(Keys.F1)
'            Case Keys.F6
'                If is_Delivery Then Action_Sale(Keys.F6)
'            Case Keys.F7
'                Action_Sale(Keys.F7)
'            Case Keys.Enter
'                'If LoginStore = "" Then
'                '    MsgBox("Select Store!")
'                '    Exit Sub
'                'End If
'                Panel3.Visible = False
'                BCodeKeyDown()

'            Case Keys.F8
'                Action_Sale(Keys.F8)
'            Case Keys.F9
'                Action_Sale(Keys.F9)
'            'Case Keys.F11
'            '    FrmSaleDiscount.ShowDialog()

'            Case Keys.F10
'                Action_Sale(Keys.F10)
'            Case Keys.F5
'                If chk_EditItem.Checked = False Then
'                    chk_EditItem.Checked = True
'                Else
'                    chk_EditItem.Checked = False
'                End If
'            Case Keys.F4
'                FrmSetServices.DGV_SubSrv.Rows.Clear()
'                FrmSetServices.ShowDialog()
'        End Select

'    End Sub
'    Public Sub getServiceItem(ByVal itm As String, ByVal qty As String, ByVal r_ As String, ByVal AName As String)
'        Me.Cursor = Cursors.WaitCursor
'        Try
'            Dim q_ As Integer = 0
'            Dim imei_ As String = ""
'            If itm <> "" Then
'                With FrmViewServiceItem
'                    .SaleDgv.Rows.Clear()
'                    .lblAccept.Text = AName
'                    Dim Qty_() As String = qty.Split("§")
'                    Dim IMEI() As String = itm.Split("§")
'                    Dim rmk() As String = r_.Split("§")
'                    If IMEI.Count > 0 Then
'                        For j As Integer = 0 To IMEI.Count - 2
'                            If IMEI(j).ToString <> "" Then
'                                .SaleDgv.Rows.Add()
'                                .SaleDgv.Rows(j).Cells(0).Value = j + 1
'                                .SaleDgv.Rows(j).Cells(1).Value = IMEI(j).ToString
'                                .SaleDgv.Rows(j).Cells(2).Value = Qty_(j).ToString
'                                .SaleDgv.Rows(j).Cells(3).Value = rmk(j).ToString
'                            End If
'                        Next
'                    End If
'                    .ShowDialog()
'                End With
'            Else
'                With FrmNoData
'                    .data_ = "Service ပစ္စည်းမရှိပါ"
'                    .ShowDialog()
'                End With
'                'MsgBox("Service ပစ္စည်းမရှိပါ")
'                Exit Sub
'            End If

'        Catch ex As Exception
'            With FrmNoData
'                .data_ = ex.Message
'                .ShowDialog()
'            End With
'            'MsgBox(ex.Message)
'        End Try
'        Me.Cursor = Cursors.Arrow
'    End Sub
'    Private Sub FirstLoadHide(ByVal v As Boolean)
'        'lblItDiscount.Visible = is_SaleInDis
'        'If v And is_SaleInDis Then
'        '    txtItDiscount.Visible = True
'        '    ChkDisPercent.Visible = True
'        'Else
'        '    txtItDiscount.Visible = False
'        '    ChkDisPercent.Visible = False
'        'End If
'        'If is_ExpiredUsed = False And is_ImeiUsed = False Then
'        '    lblExpOrImei.Visible = False
'        '    lbl_ExpOrImei.Visible = False
'        '    cboExpDate.Visible = False
'        'Else
'        '    lblExpOrImei.Visible = True
'        '    lbl_ExpOrImei.Visible = True
'        '    cboExpDate.Visible = v
'        'End If

'        'cboSlaeType.Visible = v
'        'txtPrice.Visible = v

'        'txtGTotal.Visible = v

'        'If is_SaleFocUsed Then
'        '    chkSaleFoc.Visible = v
'        '    chk_SaleFoc.Visible = v
'        'Else
'        '    chkSaleFoc.Visible = False
'        '    chk_SaleFoc.Visible = False
'        'End If

'        'txtQty.Visible = v
'        'lbl1Unit.Visible = v
'        'lbl_Unit2.Visible = v
'        'lbl_2Unit.Visible = v
'        'lblUnit3.Visible = v
'        'lbl3Unit.Visible = v

'        'lblUnit4.Visible = False
'        'lbl4Unit.Visible = False

'    End Sub
'    Private Sub OrgLocation()
'        cboExpDate.Visible = True
'        lblExpireDate.Visible = cboExpDate.Visible
'        'lbl_ExpOrImei.Visible = True

'        'lblSlaeType.Location = New Point(43, 217)
'        'cboSlaeType.Location = New Point(149, 215)

'        'lblPrice.Location = New Point(43, 270)
'        'txtPrice.Location = New Point(149, 269)

'        'If txtItDiscount.Visible = True Then
'        '    lblItDiscount.Location = New Point(43, 316)
'        '    txtItDiscount.Location = New Point(149, 315)
'        '    ChkDisPercent.Location = New Point(330, 314)

'        '    lblGTotal.Location = New Point(43, 362)
'        '    txtGTotal.Location = New Point(149, 361)
'        '    chkSaleFoc.Location = New Point(330, 360)
'        'Else
'        '    lblGTotal.Location = New Point(43, 316)
'        '    txtGTotal.Location = New Point(149, 315)
'        '    chkSaleFoc.Location = New Point(330, 314)
'        'End If
'    End Sub
'    Private Sub NewLocation()
'        'lbl_ExpOrImei.Visible = False
'        cboExpDate.Visible = False
'        lblExpireDate.Visible = cboExpDate.Visible
'        'lblSlaeType.Location = New Point(43, 164) '  lbl_ExpOrImei.Location
'        'cboSlaeType.Location = New Point(149, 161) ' cboExpDate.Location

'        'lblPrice.Location = New Point(43, 217) '  lblSlaeType.Location
'        'txtPrice.Location = New Point(149, 215) '  cboSlaeType.Location

'        If txtItDiscount.Visible = True Then
'            'lblItDiscount.Location = New Point(43, 270) '  lblPrice.Location
'            'txtItDiscount.Location = New Point(149, 269) '  txtPrice.Location
'            'ChkDisPercent.Location = New Point(330, 268) '  txtPrice.Location

'            'lblGTotal.Location = New Point(43, 316) ' lblItDiscount.Location
'            'txtGTotal.Location = New Point(149, 315) ' txtItDiscount.Location
'            'chkSaleFoc.Location = New Point(330, 314) ' txtItDiscount.Location
'        Else
'            txtItDiscount.Visible = False
'            ChkDisPercent.Visible = False
'            'lblGTotal.Location = New Point(43, 270) ' lblPrice.Location
'            'txtGTotal.Location = New Point(149, 269) '  txtPrice.Location
'            'chkSaleFoc.Location = New Point(330, 268) '  txtPrice.Location
'        End If
'    End Sub
'    Public Sub CtrlAdd()
'        'Cbo_SType = Me.cboSlaeType
'        tx_Total = Me.txtTotal
'        tx_ExpDate = Me.txtExpDate
'        tx_ExpQty = Me.txtExpQty
'        chk_EditItem = Me.chkEditItem
'        SDgv = Me.SaleDgv
'        'lbl_ExpOrImei = Me.lblExpOrImei
'        tx_Price = Me.txtPrice
'        'lbl_CustomerName = Me.lblCustomerName
'        lbl_Qty = Me.lblTotalQty
'        'Btn_New = Me.BtnNew
'        tx_Barcode = Me.txtBarCode
'        'lbl_SalerName = Me.lblSalerName
'        'lbl_Unit2 = Me.lblUnit2
'        'lbl_2Unit = Me.lbl2Unit
'        chk_SaleFoc = Me.chkSaleFoc
'        If SDgv Is Nothing Then Exit Sub   ' 🔒 safety

'        'RemoveHandler Cbo_SType.TextChanged, AddressOf cboSlaeType_TabIndexChanged
'        'RemoveHandler Cbo_SType.DropDownClosed, AddressOf cboSlaeType_DropDownClosed
'        RemoveHandler tx_Price.KeyDown, AddressOf txtPrice_KeyDown
'        RemoveHandler chk_EditItem.CheckedChanged, AddressOf chkEditItem_CheckedChanged
'        RemoveHandler SDgv.CellClick, AddressOf SaleDgv_CellDoubleClick
'        'RemoveHandler lbl_Unit2.KeyDown, AddressOf lblUnit2_KeyDown

'        'AddHandler Cbo_SType.TextChanged, AddressOf cboSlaeType_TabIndexChanged
'        'AddHandler Cbo_SType.DropDownClosed, AddressOf cboSlaeType_DropDownClosed
'        AddHandler tx_Price.KeyDown, AddressOf txtPrice_KeyDown
'        AddHandler chk_EditItem.CheckedChanged, AddressOf chkEditItem_CheckedChanged
'        AddHandler SDgv.CellClick, AddressOf SaleDgv_CellDoubleClick
'        'AddHandler lbl_Unit2.KeyDown, AddressOf lblUnit2_KeyDown

'        RemoveHandler tx_Price.MouseClick, AddressOf txtPrice_MouseClick
'        AddHandler tx_Price.MouseClick, AddressOf txtPrice_MouseClick

'    End Sub
'    'Private Sub cboSlaeType_DropDownClosed() 'sender As Object, e As EventArgs) ' Handles cboSlaeType.DropDownClosed
'    '    '        If tx_Price.Enabled = True Then
'    '    If tx_Price.ReadOnly = False Then
'    '        tx_Price.Focus()
'    '        tx_Price.SelectAll()
'    '    ElseIf txtItDiscount.Enabled = True Then
'    '        txtItDiscount.Focus()
'    '        txtItDiscount.SelectAll()
'    '    Else
'    '        If txtBcodeEnt.Text <> "" And txtBcodeEnt.Text <> "" Then AddToSell()
'    '    End If
'    'End Sub
'    'Private Sub cboSlaeType_TabIndexChanged(sender As Object, e As EventArgs) 'Handles cboSlaeType.TabIndexChanged
'    '    'If UCSaleOut.isFocSale Then
'    '    If chk_SaleFoc.Checked Then
'    '        tx_Price.Text = 0
'    '    Else
'    '        getSPrice(SelectSaleType()) 'Cbo_SType.Text)
'    '    End If
'    'End Sub
'    Private Sub UCSale_Load(sender As Object, e As EventArgs) Handles Me.Load
'        DesignDGV(SaleDgv)
'        DesignDGV(DataGridView2)
'    End Sub
'    Public Sub Action_Sale(ByVal k As Keys)

'        Select Case k
'            'Case Keys.F1
'            '    If dt_Src.Rows.Count = 0 Then
'            '        With FrmNoData
'            '            .data_ = "စာရင်းသွင်းရန် Data မရှိပါ"
'            '            .ShowDialog()
'            '        End With
'            '        Exit Sub
'            '    End If
'            '    With FrmYesNoDiaglo
'            '        .lblStatus.Text = "အရောင်းစာရင်းသွင်းမည်, Without Print Press(Yes)"
'            '        If .isYes Then
'            '            Dim CashTp As String = "CASH"
'            '            SaveToPurchase(False, CashTp, "", "", Sale_NetTotal_, 0, 0)
'            '        End If
'            '    End With

'            Case Keys.F1
'                If dt_Src.Rows.Count = 0 Then
'                    With FrmNoData
'                        .data_ = "စာရင်းသွင်းရန် Data မရှိပါ"
'                        .ShowDialog()
'                    End With
'                    Exit Sub
'                End If
'                Dim v_Change As String = ""
'                Dim V_Cash As String = ""
'                Dim SP_Chk As Boolean = False
'                'With FrmYesNoDiaglo
'                '    .lblStatus.Text = "အရောင်းစာရင်းသွင်းမည်, With Print Press(Yes)"
'                '    .ShowDialog()
'                '    If .isYes Then
'                Dim isPrint As Boolean
'                Dim CashTp As String = "CASH"
'                'If x_VrInChange = True Then
'                With FrmSaleVrChangeTax
'                    .txtSubTotal.Text = Sale_SubTotal_
'                    .txtTotal.Text = Sale_NetTotal_
'                    .txtCash.Text = Sale_NetTotal_
'                    .ShowDialog()
'                    v_Change = Tpc(ChangeNumber(.txtChange.Text))
'                    V_Cash = Tpc(ChangeNumber(.txtCash.Text))
'                    isPrint = .chkPrint.Checked
'                    If .SaleDone = False Then Exit Sub
'                    SP_Chk = True
'                End With
'                'End If
'                _saleV2Payments = Nothing
'                SaveToPurchase(isPrint, CashTp, v_Change, V_Cash, Sale_NetTotal_, 0, 0)

'            Case Keys.F2 'Cash / Bank Split
'                If dt_Src.Rows.Count = 0 Then
'                    With FrmNoData
'                        .data_ = "စာရင်းသွင်းရန် Data မရှိပါ"
'                        .ShowDialog()
'                    End With
'                    Exit Sub
'                End If

'                Dim grandTotal As Decimal = Convert.ToDecimal(Sale_NetTotal_)

'                Using paymentForm As New FrmSalePaymentSplit(grandTotal, False)
'                    If paymentForm.ShowDialog(Me.FindForm()) <> DialogResult.OK Then Exit Sub

'                    _saleV2Payments =
'                        New List(Of SaleV2PaymentData)(paymentForm.Payments)

'                    Dim cashTotal As Decimal =
'                        _saleV2Payments.
'                            Where(Function(x) String.Equals(x.PaymentType, "CASH", StringComparison.OrdinalIgnoreCase)).
'                            Sum(Function(x) x.Amount)

'                    Dim bankTotal As Decimal =
'                        _saleV2Payments.
'                            Where(Function(x) String.Equals(x.PaymentType, "BANK", StringComparison.OrdinalIgnoreCase)).
'                            Sum(Function(x) x.Amount)

'                    'Temporary legacy compatibility.
'                    'V2 keeps every payment row exactly in SalePaymentV2.
'                    Dim legacyBankName As String = "CASH"
'                    Dim firstBank As SaleV2PaymentData =
'                        _saleV2Payments.
'                            FirstOrDefault(Function(x) String.Equals(x.PaymentType, "BANK", StringComparison.OrdinalIgnoreCase))

'                    If firstBank IsNot Nothing Then
'                        legacyBankName = firstBank.PaymentAccountName
'                    End If

'                    Dim vCash As String = Tpc(Convert.ToDouble(cashTotal + bankTotal))
'                    Dim vChange As String = Tpc(Convert.ToDouble((cashTotal + bankTotal) - grandTotal))

'                    SaveToPurchase(
'                        paymentForm.PrintVoucher,
'                        legacyBankName,
'                        vChange,
'                        vCash,
'                        Convert.ToDouble(cashTotal),
'                        Convert.ToDouble(bankTotal),
'                        0)
'                End Using

'            Case Keys.F3
'                If dt_Src.Rows.Count = 0 Then
'                    With FrmNoData
'                        .data_ = "စာရင်းသွင်းရန် Data မရှိပါ"
'                        .ShowDialog()
'                    End With
'                    Exit Sub
'                End If
'                Dim v_Change As String = ""
'                Dim V_Cash As String = ""
'                Dim SP_Chk As Boolean = False
'                With FrmYesNoDiaglo
'                    .lblStatus.Text = "အရောင်းစာရင်းသွင်းမည်, With Print Press(Yes)"
'                    .ShowDialog()
'                    If .isYes Then
'                        Dim CashTp As String = "CASH"
'                        If x_VrInChange = True Then
'                            With FrmSaleVrChangeTax
'                                .txtTotal.Text = Sale_NetTotal_
'                                .txtCash.Text = Sale_NetTotal_ ' tx_Total.Text
'                                .ShowDialog()
'                                v_Change = Tpc(ChangeNumber(.txtChange.Text))
'                                V_Cash = Tpc(ChangeNumber(.txtCash.Text))
'                                If .SaleDone = False Then Exit Sub
'                                SP_Chk = True
'                            End With
'                        End If
'                        _saleV2Payments = Nothing
'                        SaveToPurchase(False, CashTp, v_Change, V_Cash, Sale_NetTotal_, 0, 0)
'                    End If
'                End With

'                'Dim d2 As Integer = MessageBox.Show("အရောင်းစာရင်းသွင်းမည်, With Print Press(Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
'                'If d2 = 6 Then
'                '    Dim CashTp As String = "CASH"
'                '    If x_VrInChange = True Then
'                '        With FrmSaleVrChangeTax
'                '            .txtTotal.Text = Sale_NetTotal_
'                '            '                            FOC နဲ့ Tax ကိုထည့်ထားတယ်
'                '            'vou နဲ့ refund  ပိုင်းပြင်ရမယ်
'                '            'Sale မှာ total amountပြောင်ထား - error က ဒီဟတွေ
'                '            .txtCash.Text = Sale_NetTotal_ ' tx_Total.Text
'                '            .ShowDialog()
'                '            v_Change = Tpc(ChangeNumber(.txtChange.Text))
'                '            V_Cash = Tpc(ChangeNumber(.txtCash.Text))
'                '            If .SaleDone = False Then Exit Sub
'                '            SP_Chk = True
'                '        End With
'                '    End If
'                '    '  Dim ch_ As Double = ChangeNumber(tx_Total.Text)
'                '    SaveToPurchase(False, CashTp, v_Change, V_Cash, Sale_NetTotal_, 0, 0)
'                'End If

'            Case Keys.F4
'                FrmSetServices.DGV_SubSrv.Rows.Clear()
'                FrmSetServices.ShowDialog()

'            Case Keys.F6
'                'Started-offline rule: Cash Sale only.
'                'IMPORTANT: this guard is only at COD entry. If COD was selected while ONLINE
'                'and network fails later during final POST, SaleV2Submitter must still queue it.
'                If Intr_Condi = False Then
'                    With FrmNoData
'                        .data_ = "Offline mode တွင် CASH Sale သာ ရောင်းနိုင်ပါသည်။ COD Sale မရပါ။"
'                        .ShowDialog()
'                    End With
'                    Exit Sub
'                End If

'                If is_Delivery = False Then
'                    With FrmNoData
'                        .data_ = "Deli Setting ပိတ်ထားသည်။"
'                        .ShowDialog()
'                    End With
'                    Exit Sub
'                End If

'                DeliSale()

'            Case Keys.F7
'                If dt_Src.Rows.Count = 0 Then
'                    With FrmNoData
'                        .data_ = "စာရင်းသွင်းရန် Data မရှိပါ"
'                        .ShowDialog()
'                    End With
'                    Exit Sub
'                End If

'                'Started-offline rule: do not enter Customer/Credit/Split flow.
'                'If this flow was entered while ONLINE and the network fails later at final save,
'                'the existing SaleV2 network-failure fallback remains allowed.
'                If Intr_Condi = False Then
'                    With FrmNoData
'                        .data_ = "Offline mode တွင် CASH Sale သာ ရောင်းနိုင်ပါသည်။ Customer Credit Sale မရပါ။"
'                        .ShowDialog()
'                    End With
'                    Exit Sub
'                End If

'                If RegKey.Equals("mPosReg7766", StringComparison.OrdinalIgnoreCase) Then

'                    Dim grandTotal As Decimal =
'                        Convert.ToDecimal(Sale_NetTotal_)

'                    Using paymentForm As New FrmSalePaymentSplit(
'                        grandTotal,
'                        True)

'                        If paymentForm.ShowDialog(Me.FindForm()) <>
'                           DialogResult.OK Then
'                            Exit Sub
'                        End If

'                        CustID = paymentForm.CustomerId
'                        CustName = paymentForm.CustomerName

'                        _saleV2Payments =
'                            New List(Of SaleV2PaymentData)(
'                                paymentForm.Payments)

'                        Dim cashTotal As Decimal =
'                            _saleV2Payments.
'                                Where(Function(x) String.Equals(
'                                    x.PaymentType,
'                                    "CASH",
'                                    StringComparison.OrdinalIgnoreCase)).
'                                Sum(Function(x) x.Amount)

'                        Dim bankTotal As Decimal = _saleV2Payments.Where(Function(x) String.Equals(x.PaymentType, "BANK",
'                                    StringComparison.OrdinalIgnoreCase)).
'                                Sum(Function(x) x.Amount)

'                        Dim creditTotal As Decimal = Math.Round(grandTotal - cashTotal - bankTotal, 4)

'                        Dim legacyBankName As String = "CASH"

'                        Dim firstBank As SaleV2PaymentData =
'                            _saleV2Payments.
'                                FirstOrDefault(Function(x) String.Equals(x.PaymentType, "BANK", StringComparison.OrdinalIgnoreCase))

'                        If firstBank IsNot Nothing Then
'                            legacyBankName = firstBank.PaymentAccountName
'                        End If
'                        Dim vCash As String = Tpc(Convert.ToDouble(cashTotal + bankTotal))
'                        Dim vChange As String = Tpc(0)
'                        SaveToPurchase(
'                            paymentForm.PrintVoucher,
'                            legacyBankName,
'                            vChange,
'                            vCash,
'                            Convert.ToDouble(cashTotal),
'                            Convert.ToDouble(bankTotal),
'                            Convert.ToDouble(creditTotal))
'                    End Using

'                Else
'                    CustSale()
'                End If
'                'If dt_Src.Rows.Count = 0 Then
'                '    With FrmNoData
'                '        .data_ = "စာရင်းသွင်းရန် Data မရှိပါ"
'                '        .ShowDialog()
'                '    End With
'                '    Exit Sub
'                'End If
'                'CustSale()

'            Case Keys.F8
'                If dt_Src.Rows.Count = 0 Then
'                    With FrmNoData
'                        .data_ = "စာရင်းသွင်းရန် Data မရှိပါ"
'                        .ShowDialog()
'                    End With
'                    Exit Sub
'                End If
'                If Intr_Condi = True Then
'                    Dim CName As String = ""
'                    With FrmYesNoDiaglo
'                        .lblStatus.Text = "ဖေါက်သည်အမည် ထည့်မည်။"
'                        .ShowDialog()
'                        If .isYes Then
'                            With FrmSaleSdraftCName
'                                .ShowDialog()
'                                CName = .txtSearch.Text
'                            End With
'                        End If
'                    End With
'                    SaveDraft(CName, 0, ChangeNumber(CustID))
'                End If

'            Case Keys.F9
'                If dt_Src.Rows.Count = 0 Then
'                    With FrmNoData
'                        .data_ = "စာရင်းသွင်းရန် Data မရှိပါ"
'                        .ShowDialog()
'                    End With
'                    Exit Sub
'                End If

'                If Intr_Condi = True Then
'                    Dim CName As String = ""
'                    CustID = 0
'                    With FrmSetCustomerNameInOrder
'                        .ShowDialog()
'                        CustID = .C_AID
'                        CName = .txtSCName.Text
'                    End With
'                    SaveDraft(CName, 1, CustID)
'                    'If CustID <> 0 Then
'                    '    Dim ds As New DataSet
'                    '    Dim da As SQLiteDataAdapter
'                    '    da = New SQLiteDataAdapter("Select CName From TblCProfile Where AID = '" & CustID & "' LIMIT 1", con_off)
'                    '    da.Fill(ds, "E")
'                    '    If ds.Tables("E").Rows.Count > 0 Then
'                    '        CName = ds.Tables("E").Rows(0).Item("CName").ToString
'                    '    End If
'                    'Else
'                    '    CustID = 0
'                    '    CustName = ""
'                    '    FrmCustomerList.isSelect = True
'                    '    FrmCustomerList.ShowDialog()
'                    '    If CustID <> 0 Then
'                    '        CName = GetID_to_String_off("Select CName From TblCProfile Where AID = '" & CustID & "' LIMIT 1")
'                    '    Else
'                    '        With FrmNoData
'                    '            .data_ = "ဝယ်သူမရွေးချယ်ထားပါ။"
'                    '            .ShowDialog()
'                    '        End With
'                    '        Exit Sub
'                    '    End If
'                    'End If

'                Else
'                    With FrmNoData
'                        .data_ = "Offline အရောင်းတွင် အော်ဒါကောက်မရပါ"
'                        .ShowDialog()
'                    End With
'                End If

'            Case Keys.F11

'            Case Keys.F12
'                With frmFindStockNew
'                    .StName = LoginStore
'                    .ShowDialog()
'                    txtBarCode.Text = .SelectBCode
'                    tx_Barcode.Text = .SelectBCode
'                End With
'        End Select
'    End Sub
'    Public Sub DeliSale()
'        If dt_Src.Rows.Count = 0 Then
'            With FrmNoData
'                .data_ = "စာရင်းသွင်းရန် Data မရှိပါ"
'                .ShowDialog()
'            End With
'            Exit Sub
'        End If
'        With FrmDeliSale
'            CustID = 0
'            '.txtVNo.Text = ""
'            '.txtFoc.Text = Tp(Sale_Foc_)
'            ' .txtSubTotal.Text = Tp(Sale_SubTotal_) ' FrmSaleDiscount.lblSubTotal.Text
'            .txtDiscount.Text = Tp(Sale_Dis_) ' FrmSaleDiscount.txtDiscount.Text
'            .txtTotal.Text = Tp(Sale_NetTotal_) ' tx_Total.Text
'            '.txtTax.Text = Tp(Sale_Tax_)

'            '.txtDisP.Text = "0"
'            '.txtCash.Text = "0"
'            .txtRemain.Text = "0"
'            .txtTotalRemain.Text = "0"

'            '.txtDisP.Text = "0"
'            '.txtCash.Text = "0"
'            .txtRemain.Text = "0"
'            .ShowDialog()
'        End With
'    End Sub
'    Private Sub txtQty_KeyDown(sender As Object, e As KeyEventArgs) Handles txtQty.KeyDown
'        Select Case e.KeyData
'            Case Keys.Enter
'                If txtBcodeEnt.Text = "" Then
'                    With FrmNoData
'                        .data_ = "Barcode ထည့်ပြီး Enter နိပ်ပါ။"
'                        .ShowDialog()
'                    End With
'                    'MsgBox("Barcode ထည့်ပြီး Enter နိပ်ပါ။")
'                    txtBarCode.Focus()
'                    Exit Sub
'                End If

'                SaledUnitQty = ChangeNumber(txtQty.Text)

'                'If (gExp > 0 Or gImei > 0) Then 'Canonical V2 tracking selection
'                If gExp > 0 Then
'                    If Exp_Select() Then
'                        Exit Sub
'                    End If
'                End If

'                If cboExpDate.Enabled = True Then
'                    Dim isDropDown_ As Boolean = False
'                    Try
'                        If cboExpDate.Items.Count > 0 Then
'                            cboExpDate.Focus()
'                            cboExpDate.DroppedDown = True
'                            isDropDown_ = True
'                        End If
'                    Catch ex As Exception

'                    End Try
'                    If isDropDown_ = False Then
'                        If tx_Price.ReadOnly = False Then
'                            tx_Price.Focus()
'                            tx_Price.SelectAll()
'                        ElseIf txtItDiscount.Enabled = True Then
'                            txtItDiscount.Focus()
'                            txtItDiscount.SelectAll()
'                        Else
'                            If txtBcodeEnt.Text <> "" And txtBcodeEnt.Text <> "" Then AddToSell()
'                        End If
'                    End If
'                ElseIf tx_Price.ReadOnly = False Then
'                    tx_Price.Focus()
'                    tx_Price.SelectAll()
'                ElseIf txtItDiscount.Enabled = True Then
'                    txtItDiscount.Focus()
'                    txtItDiscount.SelectAll()
'                Else
'                    If txtBcodeEnt.Text <> "" And txtBcodeEnt.Text <> "" Then AddToSell()
'                End If
'                CalAmount()
'        End Select
'    End Sub
'    'Private Sub SPriceAuto()
'    '    If Cbo_SType.SelectedIndex = 0 Then
'    '        Cbo_SType.Focus()
'    '        Cbo_SType.DroppedDown = True
'    '    Else
'    '        If chk_SaleFoc.Checked Then
'    '            tx_Price.Text = 0
'    '        Else
'    '            getSPrice(Cbo_SType.Text)
'    '        End If
'    '        cboSlaeType_DropDownClosed()
'    '    End If
'    'End Sub
'    'Private Sub lblUnit2_KeyDown(sender As Object, e As KeyEventArgs) 'Handles lblUnit2.KeyDown
'    '    Select Case e.KeyData
'    '        Case Keys.Enter
'    '            If txtBcodeEnt.Text = "" Then
'    '                With FrmNoData
'    '                    .data_ = "Barcode ထည့်ပြီး Enter နိပ်ပါ။"
'    '                    .ShowDialog()
'    '                End With
'    '                'MsgBox("Barcode ထည့်ပြီး Enter နိပ်ပါ။")
'    '                txtBarCode.Focus()
'    '                Exit Sub
'    '            End If
'    '            'ဒီ unit ရဲ့ ဈေးကိုပြရန်
'    '            'ရှေ့ qty မှာ 0 ဖြစ်နေရင် tx_Price.ReadOnly = False

'    '            Try
'    '                Dim prv_q1 As Double = ChangeNumber(txtQty.Text)
'    '                Dim u2_qty As Double = ChangeNumber(lbl_Unit2.Text)
'    '                'If u2_qty > 0 And prv_q1 = 0 Then
'    '                If lbl_Unit2.Visible Then
'    '                    If u2_qty > 0 Then
'    '                        Dim a_ As Double = getSPriceByUnit(lbl2Unit.Text)
'    '                        tx_Price.Text = a_
'    '                        txtoPrice.Text = a_
'    '                        '    tx_Price.ReadOnly = False
'    '                        'Else
'    '                        '    tx_Price.ReadOnly = True
'    '                    End If
'    '                    tx_Price.ReadOnly = False
'    '                Else
'    '                    tx_Price.ReadOnly = True
'    '                End If
'    '            Catch ex As Exception

'    '            End Try
'    '            If lblUnit3.Visible = True And lblUnit3.Enabled Then
'    '                lblUnit3.Text = "0"
'    '                lblUnit3.Focus()
'    '                lblUnit3.SelectAll()
'    '            Else
'    '                Dim u2Qty As Double = ChangeNumber(txtU2QtyChk.Text)
'    '                If u2Qty = 0 Then
'    '                    txtU2QtyChk.Text = ""
'    '                End If
'    '                If cboExpDate.Enabled = True Then
'    '                    Dim isDropDown_ As Boolean = False
'    '                    Try
'    '                        If cboExpDate.Items.Count > 0 Then
'    '                            cboExpDate.Focus()
'    '                            cboExpDate.DroppedDown = True
'    '                            isDropDown_ = True
'    '                        End If
'    '                    Catch ex As Exception

'    '                    End Try
'    '                    If isDropDown_ = False Then
'    '                        'If Cbo_SType.Enabled = True And chk_SaleFoc.Checked = False Then
'    '                        '    SPriceAuto()
'    '                        'Else
'    '                        If tx_Price.ReadOnly = False Then
'    '                            tx_Price.Focus()
'    '                            tx_Price.SelectAll()
'    '                        ElseIf txtItDiscount.Enabled = True Then
'    '                            txtItDiscount.Focus()
'    '                            txtItDiscount.SelectAll()
'    '                        Else
'    '                            If txtBcodeEnt.Text <> "" And txtBcodeEnt.Text <> "" Then AddToSell()
'    '                        End If
'    '                    End If
'    '                    'ElseIf Cbo_SType.Enabled = True And chk_SaleFoc.Checked = False Then
'    '                    '    SPriceAuto()
'    '                ElseIf tx_Price.ReadOnly = False Then
'    '                    tx_Price.Focus()
'    '                    tx_Price.SelectAll()
'    '                ElseIf txtItDiscount.Enabled = True Then
'    '                    txtItDiscount.Focus()
'    '                    txtItDiscount.SelectAll()
'    '                Else
'    '                    If txtBcodeEnt.Text <> "" And txtBcodeEnt.Text <> "" Then AddToSell()
'    '                End If
'    '            End If
'    '            CalAmount()
'    '    End Select
'    'End Sub
'    Private Function SelectSaleType() As String
'        Dim rtn As String = "လက်လီ"
'        Select Case Color.FromArgb(255, 102, 0)'lblSaleType1.BackColor
'            Case pnSalePrice_2.BackColor
'                rtn = "လက်ကား ၁"
'            Case pnSalePrice_3.BackColor
'                rtn = "လက်ကား ၂"
'        End Select
'        Return rtn
'    End Function

'    Private Sub SetSaleTypeBackColor()
'        'lblSaleType1.BackColor = Color.White ' Color.FromArgb(26, 92, 107)
'        'lblSaleType2.BackColor = Color.White '  Color.FromArgb(26, 92, 107)
'        'lblSaleType3.BackColor = Color.White '  Color.FromArgb(26, 92, 107)

'        'lblSaleType1.ForeColor = Color.Black
'        'lblSaleType2.ForeColor = Color.Black
'        'lblSaleType3.ForeColor = Color.Black

'        pnSalePrice_1.BackColor = Color.FromArgb(215, 215, 215)
'        pnSalePrice_2.BackColor = Color.FromArgb(215, 215, 215)
'        pnSalePrice_3.BackColor = Color.FromArgb(215, 215, 215)
'    End Sub
'    Private Sub lblSaleType1_Click(sender As Object, e As EventArgs) Handles lblSaleType1.Click, lblSaleType2.Click, lblSaleType3.Click
'        SetSaleTypeBackColor()
'        Dim lbl As Label = CType(sender, Label)
'        'lbl.ForeColor = Color.White
'        Select Case lbl.Name
'            Case "lblSaleType1"
'                pnSalePrice_1.BackColor = Color.FromArgb(255, 102, 0)
'            Case "lblSaleType2"
'                pnSalePrice_2.BackColor = Color.FromArgb(255, 102, 0)
'            Case "lblSaleType3"
'                pnSalePrice_3.BackColor = Color.FromArgb(255, 102, 0)
'        End Select

'        If chk_SaleFoc.Checked Then
'            tx_Price.Text = 0
'            SetSaleTypeBackColor()
'        Else
'            getSPrice(SelectSaleType()) 'Cbo_SType.Text)
'        End If
'    End Sub
'    Public Function getSPriceByUnit(ByVal lUnit As String) As Double
'        Dim saleType As String = SelectSaleType()
'        If lUnit <> "" And saleType <> "" Then
'            Dim rows As DataRow() = dt_TSUPrice.Select(" SUnit = '" & lUnit & "' and Stype = '" & saleType & "'")
'            If rows.Count > 0 Then
'                Return rows(0).Item("Amt")
'            End If
'        End If
'        Return 0
'    End Function
'    Public Function CheckValues(val1 As Double, val2 As Double, val3 As Double) As Boolean
'        If val1 > 0 OrElse val2 > 0 OrElse val3 > 0 Then
'            Return False
'        Else
'            Return True
'        End If
'    End Function
'    'Private Sub lblUnit3_KeyDown(sender As Object, e As KeyEventArgs)
'    '    Select Case e.KeyData
'    '        Case Keys.Enter
'    '            If txtBcodeEnt.Text = "" Then
'    '                With FrmNoData
'    '                    .data_ = "Barcode ထည့်ပြီး Enter နိပ်ပါ။"
'    '                    .ShowDialog()
'    '                End With
'    '                'MsgBox("Barcode ထည့်ပြီး Enter နိပ်ပါ။")
'    '                txtBarCode.Focus()
'    '                Exit Sub
'    '            End If
'    '            Try
'    '                Dim prv_q1 As Double = ChangeNumber(txtQty.Text)

'    '                Dim u2_qty As Double = ChangeNumber(lbl_Unit2.Text)
'    '                Dim u3_qty As Double = ChangeNumber(lblUnit3.Text)
'    '                tx_Price.ReadOnly = CheckValues(prv_q1, u2_qty, u3_qty)
'    '                'If u3_qty > 0 And prv_q1 = 0 And u2_qty = 0 Then
'    '                If u3_qty > 0 Then
'    '                    Dim a_ As Double = getSPriceByUnit(lbl3Unit.Text)
'    '                    tx_Price.Text = a_
'    '                    txtoPrice.Text = a_
'    '                    '    tx_Price.ReadOnly = False
'    '                    'Else
'    '                    '    tx_Price.ReadOnly = True
'    '                End If
'    '            Catch ex As Exception

'    '            End Try
'    '            If lblUnit4.Visible = True And lblUnit4.Enabled Then
'    '                lblUnit4.Text = "0"
'    '                lblUnit4.Focus()
'    '                lblUnit4.SelectAll()
'    '            Else
'    '                Dim u2Qty As Double = ChangeNumber(txtU2QtyChk.Text)
'    '                If u2Qty = 0 Then
'    '                    'If (gExp > 0 Or gImei > 0) Then
'    '                    '    If (gExp > 0) Then
'    '                    '        Exp_Select()
'    '                    '    Else
'    '                    '        Imei_Select()
'    '                    '    End If
'    '                    'End If
'    '                    txtU2QtyChk.Text = ""
'    '                End If
'    '                If cboExpDate.Enabled = True Then
'    '                    Dim isDropDown_ As Boolean = False
'    '                    Try
'    '                        If cboExpDate.Items.Count > 0 Then
'    '                            cboExpDate.Focus()
'    '                            cboExpDate.DroppedDown = True
'    '                            isDropDown_ = True
'    '                        End If
'    '                    Catch ex As Exception

'    '                    End Try
'    '                    If isDropDown_ = False Then
'    '                        'If Cbo_SType.Enabled = True And chk_SaleFoc.Checked = False Then
'    '                        '    SPriceAuto()
'    '                        'Else
'    '                        If tx_Price.ReadOnly = False Then
'    '                            tx_Price.Focus()
'    '                            tx_Price.SelectAll()
'    '                        ElseIf txtItDiscount.Enabled = True Then
'    '                            txtItDiscount.Focus()
'    '                            txtItDiscount.SelectAll()
'    '                        Else
'    '                            If txtBcodeEnt.Text <> "" And txtBcodeEnt.Text <> "" Then AddToSell()
'    '                        End If
'    '                    End If
'    '                    'ElseIf Cbo_SType.Enabled = True And chk_SaleFoc.Checked = False Then
'    '                    '    SPriceAuto()
'    '                ElseIf tx_Price.ReadOnly = False Then
'    '                    tx_Price.Focus()
'    '                    tx_Price.SelectAll()
'    '                ElseIf txtItDiscount.Enabled = True Then
'    '                    txtItDiscount.Focus()
'    '                    txtItDiscount.SelectAll()
'    '                Else
'    '                    If txtBcodeEnt.Text <> "" And txtBcodeEnt.Text <> "" Then AddToSell()
'    '                End If
'    '            End If
'    '            CalAmount()
'    '    End Select
'    'End Sub
'    'Private Sub lblUnit4_KeyDown(sender As Object, e As KeyEventArgs)
'    '    Select Case e.KeyData
'    '        Case Keys.Enter
'    '            If txtBcodeEnt.Text = "" Then
'    '                'MsgBox("Barcode ထည့်ပြီး Enter နိပ်ပါ။")
'    '                With FrmNoData
'    '                    .data_ = "Barcode ထည့်ပြီး Enter နိပ်ပါ။"
'    '                    .ShowDialog()
'    '                End With
'    '                txtBarCode.Focus()
'    '                Exit Sub
'    '            End If
'    '            Try
'    '                Dim prv_q1 As Double = ChangeNumber(txtQty.Text)
'    '                Dim u2_qty As Double = ChangeNumber(lbl_Unit2.Text)
'    '                Dim u3_qty As Double = ChangeNumber(lblUnit3.Text)
'    '                Dim u4_qty As Double = ChangeNumber(lblUnit4.Text)
'    '                If u4_qty > 0 And prv_q1 = 0 And u2_qty = 0 And u3_qty = 0 Then
'    '                    Dim a_ As Double = getSPriceByUnit(lbl4Unit.Text)
'    '                    tx_Price.Text = a_
'    '                    txtoPrice.Text = a_
'    '                    tx_Price.ReadOnly = False
'    '                Else
'    '                    tx_Price.ReadOnly = True
'    '                End If
'    '            Catch ex As Exception

'    '            End Try

'    '            Dim u2Qty As Double = ChangeNumber(txtU2QtyChk.Text)
'    '            If u2Qty = 0 Then
'    '                'If (gExp > 0 Or gImei > 0) Then
'    '                '    If (gExp > 0) Then
'    '                '        Exp_Select()
'    '                '    Else
'    '                '        Imei_Select()
'    '                '    End If
'    '                'End If
'    '                txtU2QtyChk.Text = ""
'    '            End If
'    '            If cboExpDate.Enabled = True Then
'    '                Dim isDropDown_ As Boolean = False
'    '                Try
'    '                    If cboExpDate.Items.Count > 0 Then
'    '                        cboExpDate.Focus()
'    '                        cboExpDate.DroppedDown = True
'    '                        isDropDown_ = True
'    '                    End If
'    '                Catch ex As Exception

'    '                End Try
'    '                If isDropDown_ = False Then
'    '                    'If Cbo_SType.Enabled = True And chk_SaleFoc.Checked = False Then
'    '                    '    SPriceAuto()
'    '                    'Else
'    '                    If tx_Price.ReadOnly = False Then
'    '                        tx_Price.Focus()
'    '                        tx_Price.SelectAll()
'    '                    ElseIf txtItDiscount.Enabled = True Then
'    '                        txtItDiscount.Focus()
'    '                        txtItDiscount.SelectAll()
'    '                    Else
'    '                        If txtBcodeEnt.Text <> "" And txtBcodeEnt.Text <> "" Then AddToSell()
'    '                    End If
'    '                    '####
'    '                End If

'    '                'ElseIf Cbo_SType.Enabled = True And chk_SaleFoc.Checked = False Then
'    '                '    SPriceAuto()
'    '            ElseIf tx_Price.ReadOnly = False Then
'    '                tx_Price.Focus()
'    '                tx_Price.SelectAll()
'    '            ElseIf txtItDiscount.Enabled = True Then
'    '                txtItDiscount.Focus()
'    '                txtItDiscount.SelectAll()
'    '            Else
'    '                If txtBcodeEnt.Text <> "" And txtBcodeEnt.Text <> "" Then AddToSell()
'    '            End If
'    '            CalAmount()
'    '    End Select
'    'End Sub
'    Private Sub cboExpDate_DropDownClosed(sender As Object, e As EventArgs) Handles cboExpDate.DropDownClosed
'        If is_ExpiredUsed = True Then
'            Try
'                tx_ExpDate.Text = cboExpDate.Text
'                Dim rows As DataRow() = tmpDt_ExpDt.Select("[ExpDate] = '" & cboExpDate.Text & "'")
'                If rows.Count > 0 Then
'                    tx_ExpQty.Text = CStr(rows(0).Item("Qty"))
'                Else
'                    tx_ExpQty.Text = ""
'                End If
'            Catch ex As Exception
'                tx_ExpQty.Text = ""
'            End Try
'        ElseIf is_ImeiUsed = True Then
'            'The same UI control is reused for IMEI. Keep the shared tracking text
'            'in sync so Edit/Add/validation never read a stale expiry/serial value.
'            tx_ExpDate.Text = cboExpDate.Text
'            tx_ExpQty.Text = ""
'            If cboExpDate.Text <> "" Then
'                txtQty.Text = "1"
'            End If
'        End If

'        'If Cbo_SType.Enabled = True And chk_SaleFoc.Checked = False Then
'        '    SPriceAuto()
'        'Else
'        If tx_Price.ReadOnly = False Then
'            tx_Price.Focus()
'            tx_Price.SelectAll()
'        ElseIf txtItDiscount.Enabled = True Then
'            txtItDiscount.Focus()
'            txtItDiscount.SelectAll()
'        Else
'            If txtBcodeEnt.Text <> "" And txtBcodeEnt.Text <> "" Then AddToSell()
'        End If
'    End Sub

'    'Private Async Sub Exp_Select_ForPack() 'byval isExp As Integer)
'    '    Try
'    '        tx_ExpDate.Text = ""
'    '        tx_ExpQty.Text = ""
'    '        cboExpDate.DataSource = Nothing
'    '        Dim dt As DataTable
'    '        If Intr_Condi = False Then
'    '            'Dim MyNew As String = "SELECT  COALESCE(strftime('%d/%m/%Y', S.ExpDate), '') AS expDate,SUM(S.Qty) AS Qty," &
'    '            Dim MyNew As String = "SELECT  COALESCE(strftime('%Y-%m-%Y', S.ExpDate), '') AS expDate,SUM(S.Qty) AS Qty," &
'    '            "MAX(D.sUName) AS sUName,'' AS uSaleUnit FROM TblPurchasePrice AS S LEFT JOIN TblStock AS D " &
'    '            "On S.SName = D.Barcode  AND S.Store = D.Store WHERE  S.SName = '" & txtBcodeEnt.Text & "'  AND S.Store = '" & LoginStore & "'" &
'    '            "GROUP BY S.ExpDate, S.SName;"
'    '            Dim dsExp As DataSet = New DataSet()
'    '            Dim da As SQLiteDataAdapter
'    '            da = New SQLiteDataAdapter(MyNew, con_off)
'    '            da.Fill(dsExp, "A")
'    '            dt = dsExp.Tables("A")
'    '        Else

'    '            Dim jsonObject As New JObject()
'    '            jsonObject("RegKey") = RegKey
'    '            jsonObject("txtBcodeEnt") = txtBcodeEnt.Text
'    '            jsonObject("LoginStore") = LoginStore
'    '            Dim jsonToSend As String = jsonObject.ToString()
'    '            'Dim dt As DataTable
'    '            Dim api As ApiResult = Await PostJsonToApi_DT("Sale/Exp_Select_ForPack_2", jsonToSend)
'    '            If api.Success Then
'    '                dt = api.Table
'    '            Else
'    '                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
'    '                Exit Sub
'    '            End If

'    '        End If
'    '        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
'    '            'With FrmSalePacking
'    '            Dim tmpDt As New DataTable
'    '            cboExpDate.DataSource = Nothing
'    '            tmpDt.Columns.AddRange(New DataColumn() {
'    '                      New DataColumn("ExpDate", GetType(String)),
'    '                      New DataColumn("Qty", GetType(Double)),
'    '                      New DataColumn("uSaleUnit", GetType(String)),
'    '                       New DataColumn("sUName", GetType(String))
'    '                       })
'    '            Dim R1 As DataRow = tmpDt.NewRow
'    '            tmpDt.Rows.InsertAt(R1, 0)
'    '            'End
'    '            For k As Integer = 0 To dt.Rows.Count - 1
'    '                Dim R As DataRow = tmpDt.NewRow
'    '                R("ExpDate") = dt.Rows(k).Item("ExpDate")
'    '                R("Qty") = dt.Rows(k).Item("Qty")
'    '                Dim saleQty As Double = ChangeNumber(dt_Src.Compute("Sum(pQty)", " BCode = '" & txtBcodeEnt.Text & "' and Store = '" & LoginStore & "'").ToString)
'    '                'ဒီနေရာမှာလဲ ပြင်ရန်

'    '                R("uSaleUnit") = Cal_USaleUnit_Sqlite(dt.Rows(k).Item("Qty") - saleQty, dt.Rows(k).Item("sUName"))
'    '                R("sUName") = dt.Rows(k).Item("sUName").ToString
'    '                tmpDt.Rows.InsertAt(R, 0)
'    '            Next
'    '            If tmpDt.Rows.Count > 0 Then
'    '                cboExpDate.Enabled = True
'    '                'txtPrQty.Text = tmpDt.Rows(0).Item("Qty")
'    '                'txtSlQty.Text = tmpDt.Rows(0).Item("uSaleUnit")
'    '                'dt_Expired = tmpDt
'    '                cboExpDate.DataSource = tmpDt
'    '                cboExpDate.DisplayMember = "ExpDate"
'    '                cboExpDate.SelectedIndex = 0
'    '                '.ShowDialog()
'    '            End If
'    '            'End With
'    '        End If
'    '    Catch ex As Exception
'    '        MsgBox("message: " & ex.Message)
'    '    End Try
'    'End Sub
'    Private Function Exp_Select() As Boolean
'        tx_ExpDate.Text = ""
'        tx_ExpQty.Text = ""

'        If Intr_Condi = False Then
'            With FrmNoData
'                .data_ = "Expiry tracked Sale ကို tracking v1.0 တွင် ONLINE mode ဖြင့်သာ ရောင်းနိုင်ပါသည်။"
'                .ShowDialog()
'            End With
'            cboExpDate.Enabled = False
'            Return False
'        End If

'        Dim dt As DataTable = Nothing
'        Dim jsonObject As New JObject()
'        jsonObject("RegKey") = RegKey
'        jsonObject("txtBcodeEnt") = txtBcodeEnt.Text
'        jsonObject("LoginStore") = LoginStore

'        Try
'            Me.Cursor = Cursors.WaitCursor
'            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Sale/Exp_Select_2", jsonObject.ToString())
'            Me.Cursor = Cursors.Arrow

'            If Not api.Success Then
'                With FrmNoData
'                    .data_ = "Error: " & api.Message & " (Code: " & api.ErrorCode & ")"
'                    .ShowDialog()
'                End With
'                cboExpDate.Enabled = False
'                Return False
'            End If
'            dt = api.Table
'        Catch ex As Exception
'            Me.Cursor = Cursors.Arrow
'            With FrmNoData
'                .data_ = ex.Message
'                .ShowDialog()
'            End With
'            cboExpDate.Enabled = False
'            Return False
'        End Try

'        tmpDt_ExpDt.Rows.Clear()
'        cboExpDate.DataSource = Nothing
'        If tmpDt_ExpDt.Columns.Count = 0 Then
'            tmpDt_ExpDt.Columns.AddRange(New DataColumn() {
'                New DataColumn("ExpDate", GetType(String)),
'                New DataColumn("Qty", GetType(Double)),
'                New DataColumn("uSaleUnit", GetType(String)),
'                New DataColumn("sUName", GetType(String))
'            })
'        End If

'        Dim availableRows As Integer = 0
'        If dt IsNot Nothing Then
'            For k As Integer = 0 To dt.Rows.Count - 1
'                Dim expiryText As String = Convert.ToString(dt.Rows(k).Item("ExpDate")).Trim()
'                Dim availableBaseQty As Decimal = CDec(ChangeNumber(dt.Rows(k).Item("Qty").ToString()))
'                If expiryText = "" OrElse availableBaseQty <= 0D Then Continue For

'                'The server returns canonical V2 remaining BASE quantity for this expiry date.
'                'Subtract only the same expiry identity already waiting in the current voucher.
'                Dim usedBaseQty As Decimal = 0D
'                For Each current As DataRow In dt_Src.Rows
'                    If String.Equals(Convert.ToString(current("BCode")), txtBcodeEnt.Text, StringComparison.OrdinalIgnoreCase) AndAlso
'                       String.Equals(Convert.ToString(current("Store")), LoginStore, StringComparison.OrdinalIgnoreCase) AndAlso
'                       String.Equals(Convert.ToString(current("ExpDate")), expiryText, StringComparison.OrdinalIgnoreCase) AndAlso
'                       dt_Src.Columns.Contains("V2TrackingType") AndAlso
'                       String.Equals(Convert.ToString(current("V2TrackingType")), "EXPIRY", StringComparison.OrdinalIgnoreCase) Then
'                        usedBaseQty += CDec(ChangeNumber(current("V2BaseQty").ToString()))
'                    End If
'                Next

'                Dim remainingBaseQty As Decimal = Math.Max(0D, availableBaseQty - usedBaseQty)
'                If remainingBaseQty <= 0.000001D Then Continue For

'                Dim r As DataRow = tmpDt_ExpDt.NewRow()
'                r("ExpDate") = expiryText
'                r("Qty") = CDbl(remainingBaseQty)
'                r("uSaleUnit") = remainingBaseQty.ToString("0.######") & " Base"
'                r("sUName") = If(dt.Columns.Contains("sUName"), Convert.ToString(dt.Rows(k).Item("sUName")), "")
'                tmpDt_ExpDt.Rows.Add(r)
'                availableRows += 1
'            Next
'        End If

'        If availableRows = 0 Then
'            cboExpDate.Enabled = False
'            With FrmNoData
'                .data_ = "ဒီ Item အတွက် ရောင်းနိုင်သော Expiry stock မရှိပါ။"
'                .ShowDialog()
'            End With
'            Return False
'        End If

'        'Blank first row forces the cashier to select an exact expiry identity.
'        Dim blank As DataRow = tmpDt_ExpDt.NewRow()
'        blank("ExpDate") = ""
'        blank("Qty") = 0D
'        blank("uSaleUnit") = ""
'        blank("sUName") = ""
'        tmpDt_ExpDt.Rows.InsertAt(blank, 0)

'        cboExpDate.Enabled = True
'        cboExpDate.DataSource = tmpDt_ExpDt
'        cboExpDate.DisplayMember = "ExpDate"
'        cboExpDate.SelectedIndex = 0
'        cboExpDate.Focus()
'        cboExpDate.DroppedDown = True
'        Return True
'    End Function
'    Private Function Imei_Select() As Boolean
'        Try
'            tx_ExpDate.Text = ""
'            tx_ExpQty.Text = ""

'            If Intr_Condi = False Then
'                With FrmNoData
'                    .data_ = "IMEI tracked Sale ကို tracking v1.0 တွင် ONLINE mode ဖြင့်သာ ရောင်းနိုင်ပါသည်။"
'                    .ShowDialog()
'                End With
'                cboExpDate.Enabled = False
'                Return False
'            End If

'            Dim selected As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
'            For Each dr As DataRow In dt_Src.Rows
'                If String.Equals(Convert.ToString(dr("BCode")), txtBcodeEnt.Text, StringComparison.OrdinalIgnoreCase) AndAlso
'                   String.Equals(Convert.ToString(dr("Store")), LoginStore, StringComparison.OrdinalIgnoreCase) AndAlso
'                   dt_Src.Columns.Contains("V2TrackingType") AndAlso
'                   String.Equals(Convert.ToString(dr("V2TrackingType")), "IMEI", StringComparison.OrdinalIgnoreCase) Then
'                    Dim serial As String = Convert.ToString(dr("ExpDate")).Trim()
'                    If serial <> "" Then selected.Add(serial)
'                End If
'            Next

'            Dim jsonObject As New JObject()
'            jsonObject("RegKey") = RegKey
'            jsonObject("txtBcodeEnt") = txtBcodeEnt.Text
'            jsonObject("LoginStore") = LoginStore

'            Me.Cursor = Cursors.WaitCursor
'            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Sale/Imei_Select_2", jsonObject.ToString())
'            Me.Cursor = Cursors.Arrow

'            If Not api.Success Then
'                With FrmNoData
'                    .data_ = "Error: " & api.Message & " (Code: " & api.ErrorCode & ")"
'                    .ShowDialog()
'                End With
'                cboExpDate.Enabled = False
'                Return False
'            End If

'            Dim source As DataTable = api.Table
'            Dim available As New List(Of String)()
'            If source IsNot Nothing Then
'                For Each row As DataRow In source.Rows
'                    Dim serial As String = Convert.ToString(row("ExpDate")).Trim()
'                    If serial <> "" AndAlso Not selected.Contains(serial) AndAlso
'                       Not available.Any(Function(x) String.Equals(x, serial, StringComparison.OrdinalIgnoreCase)) Then
'                        available.Add(serial)
'                    End If
'                Next
'            End If

'            If available.Count = 0 Then
'                cboExpDate.DataSource = Nothing
'                cboExpDate.Enabled = False
'                With FrmNoData
'                    .data_ = "ဒီ Item အတွက် ရောင်းနိုင်သော IMEI မရှိပါ။"
'                    .ShowDialog()
'                End With
'                Return False
'            End If

'            Dim display As New DataTable()
'            display.Columns.Add("ExpDate", GetType(String))
'            display.Rows.Add("")
'            For Each serial As String In available
'                display.Rows.Add(serial)
'            Next

'            cboExpDate.Enabled = True
'            cboExpDate.DataSource = display
'            cboExpDate.DisplayMember = "ExpDate"
'            cboExpDate.SelectedIndex = 0
'            cboExpDate.Focus()
'            cboExpDate.DroppedDown = True
'            Return True
'        Catch ex As Exception
'            Me.Cursor = Cursors.Arrow
'            With FrmNoData
'                .data_ = ex.Message
'                .ShowDialog()
'            End With
'            cboExpDate.Enabled = False
'            Return False
'        End Try
'    End Function
'    Private Sub txtItDiscount_KeyDown(sender As Object, e As KeyEventArgs) Handles txtItDiscount.KeyDown
'        Select Case e.KeyData
'            Case Keys.Enter
'                If txtBcodeEnt.Text = "" Then
'                    With FrmNoData
'                        .data_ = "Barcode ထည့်ပြီး Enter နိပ်ပါ။"
'                        .ShowDialog()
'                    End With
'                    'MsgBox("Barcode ထည့်ပြီး Enter နိပ်ပါ။")
'                    txtBarCode.Focus()
'                    Exit Sub
'                End If
'                If LoginStore = "" Then
'                    MsgBox("Select Store!")
'                    Exit Sub
'                End If
'                CalAmount()
'                If txtBcodeEnt.Text <> "" And txtBcodeEnt.Text <> "" Then AddToSell()
'        End Select
'    End Sub
'    Private Sub txtPrice_KeyDown(sender As Object, e As KeyEventArgs) 'Handles tx_Price.KeyDown
'        Select Case e.KeyData
'            Case Keys.Enter
'                If txtBcodeEnt.Text = "" Then
'                    txtBarCode.Focus()
'                    Exit Sub
'                End If
'                If LoginStore = "" And txtBcodeEnt.Text <> "" Then
'                    MsgBox("Select Store!")
'                    Exit Sub
'                End If
'                CalAmount()
'                If txtItDiscount.Visible = True And txtItDiscount.Enabled Then
'                    txtItDiscount.Focus()
'                    txtItDiscount.SelectAll()
'                Else
'                    If txtBcodeEnt.Text <> "" And txtBarCode.Text <> "" Then AddToSell()
'                End If
'        End Select
'    End Sub
'    Private Sub txtClrs_2()
'        'FrmSaleDiscount.txtDiscount.Text = "0"
'        'FrmSaleDiscount.txtDisP.Text = "0"

'        Sale_SubTotal_ = 0
'        Sale_NetTotal_ = 0
'        Sale_tQty = 0
'        Sale_Dis_ = 0
'        Sale_Tax_ = 0
'        Sale_Foc_ = 0
'        UsedPoint = 0
'    End Sub
'    Private Sub SendDisplay(ByVal Amt As String, ByVal qt As String)
'        Try
'            If x_cPort <> "" And x_BuadRate > 0 And x_ComPort > 0 Then
'                Dim availableSerialPorts As System.Collections.ObjectModel.ReadOnlyCollection(Of String) = My.Computer.Ports.SerialPortNames
'                If availableSerialPorts.Contains(x_cPort) Then
'                    Dim sp As SerialPort = New SerialPort(x_cPort, x_BuadRate, Parity.None, x_ComPort, StopBits.One)
'                    If sp.IsOpen = False Then sp.Open()
'                    sp.Write(New Byte() {&HC}, 0, 1)
'                    sp.Write("Total Qty = " & qt)
'                    sp.Write(New Byte() {&HA, &HD}, 0, 2)
'                    sp.Write("Total     = " & Tp2(Amt))
'                    '    Thread.Sleep(500) '3000
'                    If sp.IsOpen = True Then sp.Close()
'                End If
'            End If
'        Catch ex As Exception

'        End Try
'    End Sub
'    Private Sub AddToVrDGV()

'        Prt_Vr_DGV_2.Rows.Clear()
'        Dim num As Integer = 0
'        For j As Integer = 0 To dt_Src.Rows.Count - 1
'            With SDgv.Rows(j)
'                If dt_Src.Rows(j).Item("Catg").ToString = "§Special" Then
'                    Dim Itm() As String = dt_Src.Rows(j).Item("LinkItem").ToString.Split("§")
'                    Dim Qty_() As String = dt_Src.Rows(j).Item("LinkQty").ToString.Split("§")
'                    Dim Rmk_() As String = dt_Src.Rows(j).Item("LinkRemark").ToString.Split("§")
'                    If Itm.Count > 0 Then
'                        For g As Integer = 0 To Itm.Count - 2
'                            If Itm(g).ToString <> "" Then
'                                Prt_Vr_DGV_2.Rows.Add()
'                                Prt_Vr_DGV_2.Rows(num).Cells(0).Value = num + 1
'                                Prt_Vr_DGV_2.Rows(num).Cells(1).Value = Itm(g).ToString
'                                Prt_Vr_DGV_2.Rows(num).Cells(2).Value = Qty_(g).ToString
'                                Prt_Vr_DGV_2.Rows(num).Cells(3).Value = Rmk_(g).ToString
'                                Prt_Vr_DGV_2.Rows(num).Cells(4).Value = "0"
'                                Prt_Vr_DGV_2.Rows(num).Cells(5).Value = "0"
'                                Prt_Vr_DGV_2.Rows(num).Cells(6).Value = ""
'                                Prt_Vr_DGV_2.Rows(num).Cells(7).Value = ""
'                                num += 1
'                            End If
'                        Next
'                    End If
'                Else
'                    Prt_Vr_DGV_2.Rows.Add()
'                    Prt_Vr_DGV_2.Rows(num).Cells(0).Value = num + 1
'                    Dim imei_ As String = ""
'                    If (is_ImeiUsed = True And dt_Src.Rows(j).Item("ExpDate").ToString <> "") Then imei_ = " @(" & dt_Src.Rows(j).Item("ExpDate").ToString & ")"
'                    Dim foc As String = ""
'                    If dt_Src.Rows(j).Item("isFOC") = 1 Then foc = " #(FOC)"
'                    Prt_Vr_DGV_2.Rows(num).Cells(1).Value = dt_Src.Rows(j).Item("StockName").ToString & imei_ & foc
'                    Prt_Vr_DGV_2.Rows(num).Cells(2).Value = dt_Src.Rows(j).Item("dQty")
'                    Prt_Vr_DGV_2.Rows(num).Cells(3).Value = Tp(dt_Src.Rows(j).Item("DpyPrice"))
'                    Dim DRate As Double = 0
'                    If dt_Src.Rows(j).Item("isFOC") = 0 Then DRate = ((dt_Src.Rows(j).Item("DpyPrice") * ChangeNumber(dt_Src.Rows(j).Item("Discount").ToString)) / 100)
'                    If DoDisEnter = True Then
'                        Prt_Vr_DGV_2.Rows(num).Cells(4).Value = Tp(dt_Src.Rows(j).Item("DpyPrice") * dt_Src.Rows(j).Item("sQty"))
'                    Else
'                        Prt_Vr_DGV_2.Rows(num).Cells(4).Value = Tp(dt_Src.Rows(j).Item("Total") - (DRate * dt_Src.Rows(j).Item("sQty")))
'                    End If
'                    Prt_Vr_DGV_2.Rows(num).Cells(5).Value = Tp(DRate * dt_Src.Rows(j).Item("DpyPrice"))
'                    Prt_Vr_DGV_2.Rows(num).Cells(6).Value = dt_Src.Rows(j).Item("duPriceName")
'                    Prt_Vr_DGV_2.Rows(num).Cells(7).Value = foc
'                    num += 1
'                End If

'            End With
'        Next
'    End Sub
'    Private Function getCustomerData() As Array
'        Dim rtn() As String
'        ReDim rtn(5)
'        Dim dt As DataTable
'        Dim ds As New DataSet
'        ds = New DataSet()
'        Dim da As SQLiteDataAdapter
'        da = New SQLiteDataAdapter("Select  CName,PhNo,Address,Town,Division From TblCProfile  Where AID = '" & CustID & "' LIMIT 1", con_off)
'        da.Fill(ds, "A")
'        'TblCProfile (CName,PhNo,Address,OAmt,rKey,Remark,limitAmt)
'        dt = ds.Tables("A")
'        If ds.Tables("A").Rows().Count > 0 Then
'            rtn(0) = ds.Tables("A").Rows(0).Item("CName").ToString
'            rtn(1) = ds.Tables("A").Rows(0).Item("PhNo").ToString
'            rtn(2) = ds.Tables("A").Rows(0).Item("Address").ToString
'            rtn(3) = ds.Tables("A").Rows(0).Item("Town").ToString
'            rtn(4) = ds.Tables("A").Rows(0).Item("Division").ToString
'        Else
'            rtn(0) = ""
'            rtn(1) = ""
'            rtn(2) = ""
'            rtn(3) = ""
'            rtn(4) = ""
'        End If
'        Return rtn
'    End Function
'    Public Sub SaveToPurchase(ByVal Prt As Boolean, ByVal CashTp As String, ByVal vChange As String,
'                              ByVal Cash As String, ByVal Cash_Amt As Double, ByVal Bank_Amt As Double, ByVal Crd_Amt As Double)
'        If dt_Src.Rows.Count = 0 Then
'            With FrmNoData
'                .data_ = "စာရင်းသွင်းရန် Data မရှိပါ"
'                .ShowDialog()
'            End With
'            Exit Sub
'        End If
'        Me.Cursor = Cursors.WaitCursor
'        '############
'        If Intr_Condi = True Then
'            Dim dt As New DataTable()
'            dt.Columns.Add("Barcode", GetType(String))
'            dt.Columns.Add("Qty", GetType(Double))
'            dt.Columns.Add("Store", GetType(String))
'            dt.Columns.Add("rKey", GetType(String))
'            Dim orderListnew As New List(Of Dictionary(Of String, String))()
'            Dim jsonObjectnew As New JObject()

'            Dim fruitGroups = dt_Src.AsEnumerable().GroupBy(Function(row) New With {Key .BCode = row.Field(Of String)("BCode")})
'            For Each grp In fruitGroups
'                If grp.First().Field(Of String)("BCode").ToString <> "" Then
'                    dt.Rows.Add(grp.First().Field(Of String)("BCode").ToString, Math.Round(grp.Sum(Function(row) row.Field(Of Double)("pQty")), 5), LoginStore, RegKey)
'                    Dim map As New Dictionary(Of String, String)()
'                    map("BCode") = grp.First().Field(Of String)("BCode").ToString
'                    map("pQty") = Math.Round(grp.Sum(Function(row) row.Field(Of Double)("pQty")), 5).ToString
'                    map("LoginStore") = LoginStore
'                    map("RegKey") = RegKey
'                    orderListnew.Add(map)
'                End If
'            Next

'            If orderListnew.Count > 0 Then
'                jsonObjectnew("RegKey") = RegKey
'                jsonObjectnew("address") = JArray.FromObject(orderListnew)
'                Dim jsonToSendnew As String = jsonObjectnew.ToString()
'                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/SaveDraft_CheckQty", jsonToSendnew)
'                Dim Str As String = ""
'                If responseDictnew.ContainsKey("message") Then Str = responseDictnew("message").ToString()
'                If Str <> "" Then
'                    If is_StockQtyNoSale = False Then
'                        With frmQtyNotEnoung
'                            .lblData.Text = "အရေအတွက် မလုံလောက်ပါ Barcode " & Str
'                            .ShowDialog()
'                        End With
'                        Me.Cursor = Cursors.Arrow
'                        Exit Sub
'                    Else
'                        'New
'                        With FrmYesNoDiaglo
'                            .lblStatus.Text = "Stock လက်ကျန်မရှိပဲ အနုတ် (-)ဖြင့်ရောင်းလျင် စာရင်းချုပ်နှင့် အရှုံးအမြတ် မမှန်နိုင်ပါ။ ရောင်းမည် (Yes)"
'                            .ShowDialog()
'                            If .isYes = False Then
'                                Me.Cursor = Cursors.Arrow
'                                Exit Sub
'                            End If
'                        End With
'                        'End
'                        'Dim result As DialogResult = MessageBox.Show("stock လက်ကျန်မရှိပဲ အနုတ် (-)ဖြင့်ရောင်းလျင် စာရင်းချုပ်နှင့် အရှုံးအမြတ် မမှန်နိုင်ပါ။ ရောင်းမည် (Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
'                        'Select Case result
'                        '    Case DialogResult.Yes
'                        '    Case DialogResult.No
'                        '        Me.Cursor = Cursors.Arrow
'                        '        Exit Sub
'                        'End Select
'                    End If
'                End If
'            End If
'        End If

'        Dim CName As String = ""
'        Dim CPh As String = ""
'        Dim CAddress As String = ""
'        Dim CTown As String = ""
'        Dim CDivision As String = ""
'        If CustID <> 0 Then
'            Dim g() As String = getCustomerData()
'            CName = g(0)
'            CPh = g(1)
'            CAddress = g(2)
'            CTown = g(3)
'            CDivision = g(4)
'        End If

'        Dim Lbl_P() As String
'        ReDim Lbl_P(9)
'        Lbl_P(0) = Vr_Footer_SubTotal 'Sub Total
'        Lbl_P(1) = ""
'        Lbl_P(2) = ""
'        Lbl_P(3) = ""
'        Lbl_P(4) = Vr_Footer_Total 'Total
'        Lbl_P(5) = ""
'        Lbl_P(6) = ""
'        Lbl_P(7) = ""
'        Lbl_P(8) = ""
'        Lbl_P(9) = ""

'        VouFooterList = New List(Of Tuple(Of String, String, Boolean))()
'        VouFooterList.Add(Tuple.Create(Vr_Footer_SubTotal, Tp(Sale_SubTotal_ + UCSale.Sale_Foc_), False))
'        If Sale_Dis_ > 0 Then
'            VouFooterList.Add(Tuple.Create(Vr_Footer_Dis, Tp(Sale_Dis_), False))
'            Lbl_P(1) = Vr_Footer_Dis 'Discount
'        End If
'        If Sale_Foc_ > 0 Then
'            VouFooterList.Add(Tuple.Create(Vr_Footer_FOC, Tp(Sale_Foc_), False))
'            Lbl_P(2) = Vr_Footer_FOC  'Tax
'        End If
'        If Sale_Tax_ > 0 Then
'            VouFooterList.Add(Tuple.Create(Vr_Footer_Tax, Tp(Sale_Tax_), False))
'            Lbl_P(3) = Vr_Footer_Tax 'FOC
'        End If
'        VouFooterList.Add(Tuple.Create(Vr_Footer_Total, Tp(Sale_NetTotal_), True))
'        If x_VrInChange = True Then
'            VouFooterList.Add(Tuple.Create(Vr_Footer_Ca_Cash, Cash, False))
'            VouFooterList.Add(Tuple.Create(Vr_Footer_Change, vChange, False))
'            Lbl_P(5) = Vr_Footer_Ca_Cash 'Cash
'            Lbl_P(6) = Vr_Footer_Change 'Change
'        End If

'        Dim Lbl_Dta() As String
'        ReDim Lbl_Dta(9)
'        Lbl_Dta(0) = Tp(Sale_SubTotal_ + UCSale.Sale_Foc_)
'        Lbl_Dta(1) = Tp(Sale_Dis_)
'        Lbl_Dta(2) = Tp(Sale_Foc_)
'        Lbl_Dta(3) = Tp(Sale_Tax_)
'        Lbl_Dta(4) = Tp(Sale_NetTotal_)
'        Lbl_Dta(5) = Cash
'        Lbl_Dta(6) = vChange
'        Lbl_Dta(7) = "0"
'        Lbl_Dta(8) = "0"
'        Lbl_Dta(9) = "0"

'        Dim V_lbl() As String
'        ReDim V_lbl(11)
'        V_lbl(0) = CName
'        V_lbl(1) = CAddress
'        V_lbl(2) = CPh
'        V_lbl(3) = ""
'        V_lbl(4) = LoginDate & ": " & TimeOfDay()
'        V_lbl(5) = Selected_SalePerson 'LoginUser
'        V_lbl(6) = ""
'        V_lbl(7) = ""
'        V_lbl(8) = ""
'        V_lbl(9) = CTown
'        V_lbl(10) = CDivision
'        'SaveSale(Lbl_P, Lbl_Dta, V_lbl, Prt, x_CrPrintPreview, CashTp, Cash_Amt, Bank_Amt, Crd_Amt, 0, 0, "", 0, 0, "", 0)

'        Dim isCreditSale As Integer = 0
'        Dim netCreditSaleAmount As Double = 0

'        If Crd_Amt > 0 Then
'            isCreditSale = 1
'            netCreditSaleAmount = Sale_NetTotal_
'        End If

'        SaveSale(
'            Lbl_P,
'            Lbl_Dta,
'            V_lbl,
'            Prt,
'            x_CrPrintPreview,
'            CashTp,
'            Cash_Amt,
'            Bank_Amt,
'            Crd_Amt,
'            0,
'            0,
'            "",
'            0,
'            isCreditSale,
'            "",
'            netCreditSaleAmount)
'    End Sub
'    Public Sub SaveDraft(ByVal CName As String, ByVal Odr As Integer, ByVal CID_ As Integer)
'        If dt_Src.Rows.Count = 0 Then
'            With FrmNoData
'                .data_ = "စာရင်းသွင်းရန် Data မရှိပါ"
'                .ShowDialog()
'            End With
'            Exit Sub
'        End If

'        If Intr_Condi = False Then
'            With FrmNoData
'                .data_ = If(Odr = 1, "Offline အရောင်းတွင် အော်ဒါကောက်မရပါ", "Offline အရောင်းတွင် Preorder သိမ်းမရပါ")
'                .ShowDialog()
'            End With
'            Exit Sub
'        End If

'        Try
'            'Always refresh the V2 snapshot before any validation / save.
'            'This keeps Unit Conversion, IMEI/Expiry and price snapshot consistent.
'            For Each row As DataRow In dt_Src.Rows
'                RefreshSaleV2Snapshot(row)
'            Next

'            'ORDER only: read-only BaseQtyV2 precheck for cashier warning.
'            'Authoritative stock/cost validation and reservation is inside sp_SaleHold_Post_V2.
'            If Odr = 1 Then
'                Dim checkLines As New List(Of Dictionary(Of String, Object))()

'                For Each row As DataRow In dt_Src.Rows
'                    Dim mapCheck As New Dictionary(Of String, Object)()
'                    mapCheck("BCode") = row("BCode").ToString()
'                    mapCheck("isNoStock") = CInt(ChangeNumber(row("isNoStock").ToString()))
'                    mapCheck("V2BaseQty") = CDec(ChangeNumber(row("V2BaseQty").ToString()))
'                    checkLines.Add(mapCheck)
'                Next

'                Dim jsonCheck As New JObject()
'                jsonCheck("RegKey") = RegKey
'                jsonCheck("LoginStore") = LoginStore
'                jsonCheck("address") = JArray.FromObject(checkLines)

'                Dim checkResult As Dictionary(Of String, Object) =
'                    PostJsonToApi("Sale/SaveDraft_CheckQtyV2", jsonCheck.ToString())

'                If checkResult Is Nothing Then
'                    Throw New InvalidOperationException("Order V2 stock check API result မရပါ။")
'                End If

'                Dim notEnough As String = ""
'                If checkResult.ContainsKey("message") Then
'                    notEnough = Convert.ToString(checkResult("message")).Trim()
'                End If

'                If notEnough <> "" Then
'                    If is_StockQtyNoSale = False Then
'                        With frmQtyNotEnoung
'                            .lblData.Text = "အရေအတွက် မလုံလောက်ပါ - " & notEnough
'                            .ShowDialog()
'                        End With
'                        Exit Sub
'                    Else
'                        With FrmYesNoDiaglo
'                            .lblStatus.Text = "Stock လက်ကျန်မလုံလောက်ပါ။ BaseQtyV2 အနုတ်ဖြင့် Order သိမ်းမည် (Yes)"
'                            .ShowDialog()
'                            If .isYes = False Then Exit Sub
'                        End With
'                    End If
'                End If
'            End If

'            Dim CaNo As String = If(LoginStore.Length > 1, LoginStore.Substring(0, 1), LoginStore)
'            Dim VID As String = CaNo & ".Drf." & Now.Year & Now.Day & Now.Minute & Now.Second
'            Dim orderList As New List(Of Dictionary(Of String, String))()

'            For Each row As DataRow In dt_Src.Rows
'                Dim map As New Dictionary(Of String, String)()

'                map("VID") = VID
'                map("StockName") = row("StockName").ToString()
'                map("dQty") = row("dQty").ToString()
'                map("BCode") = row("BCode").ToString()
'                map("Catg") = row("Catg").ToString()
'                map("Discount") = row("Discount").ToString()
'                map("DpyPrice") = row("DpyPrice").ToString()
'                map("Store") = row("Store").ToString()
'                map("SaleType") = row("SaleType").ToString()
'                map("pUName") = row("pUName").ToString()
'                map("Services") = row("Services").ToString()
'                map("CID_") = CID_.ToString()
'                map("CrStd") = row("CrStd").ToString()
'                map("Total") = row("Total").ToString()
'                map("CName") = CName
'                map("duPriceName") = row("duPriceName").ToString()
'                map("uFormula") = row("uFormula").ToString()
'                map("pQty") = row("pQty").ToString() 'Legacy mirror only; never V2 stock source of truth.
'                map("oPrice") = row("oPrice").ToString()
'                map("sUName") = row("sUName").ToString()
'                map("sQty") = row("sQty").ToString()
'                map("SaveSuName") = row("SaveSuName").ToString()
'                map("SaveSuQtyFList") = row("SaveSuQtyFList").ToString()
'                map("SaveSuQty") = row("SaveSuQty").ToString()
'                map("ExpDate") = row("ExpDate").ToString()
'                map("ChkCgPrice") = row("ChkCgPrice").ToString()
'                map("RegKey") = RegKey
'                map("Odr") = Odr.ToString()
'                map("SubCatg") = row("SubCatg").ToString()
'                map("BrdnName") = row("BrdnName").ToString()
'                map("isConsign") = row("isConsign").ToString()
'                map("TaxRate") = row("TaxRate").ToString()
'                map("isFOC") = row("isFOC").ToString()
'                map("LinkItem") = row("LinkItem").ToString()
'                map("LinkQty") = row("LinkQty").ToString()
'                map("LinkRemark") = row("LinkRemark").ToString()
'                map("LinkStaff") = row("LinkStaff").ToString()
'                map("SrvAID") = row("SrvAID").ToString()
'                map("SrvisTitle") = row("SrvisTitle").ToString()
'                map("isNoStock") = row("isNoStock").ToString()
'                map("isNoTax") = row("isNoTax").ToString()

'                'Canonical V2 snapshot persisted with the Draft/Order.
'                map("V2LegacyStockAID") = row("V2LegacyStockAID").ToString()
'                map("V2BaseUnit") = row("V2BaseUnit").ToString()
'                map("V2FactorToBase") = row("V2FactorToBase").ToString()
'                map("V2BaseQty") = row("V2BaseQty").ToString()
'                map("V2PriceCurrency") = row("V2PriceCurrency").ToString()
'                map("V2SourcePrice") = row("V2SourcePrice").ToString()
'                map("V2PriceRate") = row("V2PriceRate").ToString()
'                map("V2DiscountSource") = row("V2DiscountSource").ToString()
'                map("V2TrackingType") = row("V2TrackingType").ToString()

'                orderList.Add(map)
'            Next

'            Dim jsonObject As New JObject()
'            jsonObject("CreatedBy") = RegAcNo
'            jsonObject("Device") = "PC"
'            jsonObject("HoldDate") = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss")
'            jsonObject("AllowNegativeStock") = is_StockQtyNoSale
'            jsonObject("address1") = JArray.FromObject(orderList)

'            Dim response As Dictionary(Of String, Object) =
'                PostJsonToApi("Sale/SaveDraft", jsonObject.ToString())

'            If response Is Nothing Then
'                Throw New InvalidOperationException("Preorder / Order V2 API result မရပါ။")
'            End If

'            Dim message As String = If(response.ContainsKey("message"), Convert.ToString(response("message")), "")
'            Dim ok As Boolean = response.ContainsKey("std") AndAlso CInt(ChangeNumber(response("std").ToString())) = 0

'            If ok Then
'                SDgv.Rows.Clear()
'                dt_Src.Rows.Clear()
'                CustID = 0
'                CustName = ""
'                UsedPoint = 0
'                DoDisEnter = False
'                txtClrs_2()
'                tx_Price.Text = "0"
'                tx_Total.Text = "0"
'                lbl_Qty.Text = "0"
'                txtoPrice.Text = "0"
'                txtQty.Text = "0"
'                txtGTotal.Text = "0"
'                chkSaleFoc.Checked = False
'                txtItDiscount.Text = "0"
'                txtQty.Enabled = True
'            End If

'            With FrmNoData
'                .data_ = message
'                .ShowDialog()
'            End With

'        Catch ex As Exception
'            Me.Cursor = Cursors.Arrow
'            With FrmNoData
'                .data_ = ex.Message
'                .ShowDialog()
'            End With
'        End Try
'    End Sub

'    'Public Sub UsgDmg(ByVal Std As Integer, ByVal Rmk As String, ByVal Msg As String)
'    '    Dim dt_Consign As New DataTable()
'    '    dt_Consign.Columns.Add("Barcode", GetType(String))
'    '    dt_Consign.Columns.Add("Qty", GetType(Double))
'    '    dt_Consign.Columns.Add("Store", GetType(String))
'    '    dt_Consign.Columns.Add("rKey", GetType(String))
'    '    '===================================
'    '    Dim dt_Exp As New DataTable()
'    '    dt_Exp.Columns.Add("Barcode", GetType(String))
'    '    dt_Exp.Columns.Add("Qty", GetType(Double))
'    '    dt_Exp.Columns.Add("Store", GetType(String))
'    '    dt_Exp.Columns.Add("rKey", GetType(String))
'    '    dt_Exp.Columns.Add("ExpDate", GetType(String))
'    '    '===========================================
'    '    Dim isFIFOUsed As Integer = 0
'    '    Dim isLifoUsed As Integer = 0
'    '    'If St_GpCalculationType = 2 Then isFIFOUsed = 1
'    '    If St_GpCalculationType = 3 Then
'    '        isLifoUsed = 1
'    '    Else
'    '        isFIFOUsed = 1
'    '    End If
'    '    If is_StockQtyNoSale = False Then
'    '        If Intr_Condi = True Then
'    '            Dim dt As New DataTable()
'    '            dt.Columns.Add("Barcode", GetType(String))
'    '            dt.Columns.Add("Qty", GetType(Double))
'    '            dt.Columns.Add("Store", GetType(String))
'    '            dt.Columns.Add("rKey", GetType(String))

'    '            Dim fruitGroups = dt_Src.AsEnumerable().GroupBy(Function(row) New With {Key .BCode = row.Field(Of String)("BCode")})
'    '            Dim orderList As New List(Of Dictionary(Of String, String))()
'    '            For Each grp In fruitGroups
'    '                If grp.First().Field(Of String)("BCode").ToString() <> "" Then ' And grp.First().Field(Of String)("isNoStock") = 0 Then
'    '                    Dim map As New Dictionary(Of String, String)()
'    '                    map("BCode") = grp.First().Field(Of String)("BCode").ToString()
'    '                    map("pQty") = Math.Round(grp.Sum(Function(r) r.Field(Of Double)("pQty")), 5).ToString()
'    '                    map("LoginStore") = LoginStore
'    '                    map("RegKey") = RegKey
'    '                    orderList.Add(map)
'    '                End If
'    '            Next
'    '            If orderList.Count > 0 Then
'    '                Dim Str As String = ""
'    '                Dim jsonObject As New JObject()
'    '                jsonObject("address") = JArray.FromObject(orderList)
'    '                Dim jsonToSend As String = jsonObject.ToString()
'    '                Dim responseDict As Dictionary(Of String, Object) = PostJsonToApi("Global/CheckSaledInQtyReturn", jsonToSend)
'    '                If orderList.Count > 0 Then Str = responseDict("message").ToString()
'    '                If Str <> "" Then
'    '                    If is_StockQtyNoSale = False Then
'    '                        With frmQtyNotEnoung
'    '                            .lblData.Text = "အရေအတွက် မလုံလောက်ပါ Barcode " & Str
'    '                            .ShowDialog()
'    '                        End With
'    '                        Exit Sub
'    '                    Else
'    '                        With FrmYesNoDiaglo
'    '                            .lblStatus.Text = "stock လက်ကျန်မရှိပဲ အနုတ် (-)ဖြင့် ဆိုင်သုံးစာရင်း / အပျက်စာရင်းသွင်းလျင် စာရင်းချုပ်နှင့် အရှုံးအမြတ် မမှန်နိုင်ပါ။ ဆိုင်သုံးစာရင်း / အပျက်စာရင်းသွင်းမည် (Yes)"
'    '                            .ShowDialog()
'    '                            If .isYes = False Then
'    '                                Exit Sub
'    '                            End If
'    '                        End With

'    '                        'Dim result As DialogResult = MessageBox.Show("stock လက်ကျန်မရှိပဲ အနုတ် (-)ဖြင့် ဆိုင်သုံးစာရင်း / အပျက်စာရင်းသွင်းလျင် စာရင်းချုပ်နှင့် အရှုံးအမြတ် မမှန်နိုင်ပါ။ ဆိုင်သုံးစာရင်း / အပျက်စာရင်းသွင်းမည် (Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
'    '                        'Select Case result
'    '                        '    Case DialogResult.Yes
'    '                        '    Case DialogResult.No
'    '                        '        Exit Sub
'    '                        'End Select
'    '                    End If
'    '                End If
'    '            End If
'    '        End If
'    '    End If

'    '    Dim M_ As String = ""
'    '    Dim Noti_ As String = ""
'    '    Dim orderListnew As New List(Of Dictionary(Of String, String))()
'    '    For Each row As DataRow In dt_Src.Rows
'    '        Dim map As New Dictionary(Of String, String)()
'    '        map("BCode") = row("BCode").ToString()
'    '        map("StockName") = row("StockName").ToString()
'    '        map("Catg") = row("Catg").ToString()
'    '        map("ExpDate") = row("ExpDate").ToString()
'    '        map("Services") = row("Services").ToString()
'    '        map("StockName") = row("StockName").ToString()
'    '        map("Catg") = row("Catg").ToString()
'    '        map("sQty") = row("sQty").ToString()
'    '        map("oPrice") = row("oPrice").ToString()
'    '        map("Store") = row("Store").ToString()

'    '        map("pUName") = row("pUName").ToString()
'    '        map("uFormula") = row("uFormula").ToString()
'    '        map("duPriceName") = row("duPriceName").ToString()
'    '        map("dQty") = row("dQty").ToString()
'    '        map("pQty") = row("pQty").ToString()
'    '        map("sUName") = row("sUName").ToString()
'    '        map("SaveSuName") = row("SaveSuName").ToString()
'    '        map("SaveSuQtyFList") = row("SaveSuQtyFList").ToString()
'    '        map("SaveSuQty") = row("SaveSuQty").ToString()
'    '        map("SubCatg") = row("SubCatg").ToString()
'    '        map("BrdnName") = row("BrdnName").ToString()
'    '        map("CrStd") = row("CrStd").ToString()
'    '        map("isConsign") = row("isConsign").ToString()
'    '        orderListnew.Add(map)
'    '    Next

'    '    Dim jsonObjectnew As New JObject()
'    '    jsonObjectnew("rkey") = RegKey
'    '    jsonObjectnew("LoginDate") = LoginDate.ToString("yyyy-MM-dd")
'    '    jsonObjectnew("LoginStore") = LoginStore
'    '    jsonObjectnew("Rmk") = Rmk
'    '    jsonObjectnew("is_Consigment") = is_Consigment
'    '    jsonObjectnew("is_ExpiredUsed") = is_ExpiredUsed
'    '    jsonObjectnew("is_ImeiUsed") = is_ImeiUsed
'    '    jsonObjectnew("Std") = Std
'    '    jsonObjectnew("Std_Currency") = Std_Currency.ToString
'    '    jsonObjectnew("Currency_Rate") = Currency_Rate.ToString
'    '    jsonObjectnew("isFIFOUsed") = isFIFOUsed.ToString
'    '    jsonObjectnew("isLifoUsed") = isLifoUsed.ToString
'    '    jsonObjectnew("address") = JArray.FromObject(orderListnew)
'    '    Dim jsonToSendnew As String = jsonObjectnew.ToString()
'    '    Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/UsgDmg", jsonToSendnew)
'    '    If responseDictnew("std") = 0 Then
'    '        MsgBox(Msg)
'    '        SDgv.Rows.Clear()
'    '        dt_Src.Rows.Clear()
'    '        txtClrs_2()
'    '        CustID = 0
'    '        CustName = ""
'    '        'lbl_CustomerName.Text = ""
'    '        UsedPoint = 0
'    '        DoDisEnter = False
'    '        txtClrs_2()
'    '        tx_Price.Text = "0"
'    '        tx_Total.Text = "0"
'    '        lbl_Qty.Text = "0"
'    '        txtoPrice.Text = "0"
'    '        txtQty.Text = "0"
'    '        txtGTotal.Text = "0"
'    '        chkSaleFoc.Checked = False
'    '        txtItDiscount.Text = "0"
'    '        txtQty.Enabled = True
'    '        'End Clrs
'    '        txtBarCode.Focus()
'    '        With FrmComplete
'    '            .lblData.Text = "Complete!"
'    '            .ShowDialog()
'    '        End With

'    '    Else
'    '        With FrmNoData
'    '            .data_ = "Error!"
'    '            .ShowDialog()
'    '        End With
'    '        'MsgBox("Error!")
'    '    End If
'    'End Sub

'    Public Sub UsgDmg(ByVal Std As Integer, ByVal Rmk As String, ByVal Msg As String)
'        If Std <> 1 AndAlso Std <> 2 Then Exit Sub

'        If Intr_Condi = False Then
'            With FrmNoData
'                .data_ = If(Std = 2, "Damage V2", "Usage V2") & " ကို ONLINE mode ဖြင့်သာ သုံးနိုင်ပါသည်။"
'                .ShowDialog()
'            End With
'            Exit Sub
'        End If

'        If dt_Src.Rows.Count = 0 Then Exit Sub
'        Try
'            Dim orderList As New List(Of Dictionary(Of String, Object))()

'            For Each row As DataRow In dt_Src.Rows
'                If Convert.ToInt32(row("isNoStock")) = 1 OrElse
'               row("Services").ToString() = "1" OrElse
'               row("Catg").ToString().Equals("Services", StringComparison.OrdinalIgnoreCase) Then
'                    With FrmNoData
'                        .data_ = row("BCode").ToString() & " ကို stock consume စာရင်းမသွင်းနိုင်ပါ။"
'                        .ShowDialog()
'                    End With
'                    Exit Sub
'                End If

'                RefreshSaleV2Snapshot(row)

'                Dim trackingType As String =
'                If(dt_Src.Columns.Contains("V2TrackingType"),
'                   Convert.ToString(row("V2TrackingType")).Trim().ToUpperInvariant(),
'                   "NONE")
'                If trackingType = "" Then trackingType = "NONE"

'                If trackingType <> "NONE" AndAlso
'               trackingType <> "IMEI" AndAlso
'               trackingType <> "EXPIRY" Then
'                    With FrmNoData
'                        .data_ = "Unsupported V2 TrackingType: " & trackingType
'                        .ShowDialog()
'                    End With
'                    Exit Sub
'                End If

'                Dim trackingText As String = ""
'                If trackingType <> "NONE" AndAlso dt_Src.Columns.Contains("ExpDate") Then
'                    trackingText = Convert.ToString(row("ExpDate")).Trim()
'                End If

'                If trackingType = "IMEI" Then
'                    If trackingText = "" Then
'                        With FrmNoData
'                            .data_ = row("BCode").ToString() & " IMEI မရှိပါ။"
'                            .ShowDialog()
'                        End With
'                        Exit Sub
'                    End If

'                    If Math.Abs(Convert.ToDecimal(row("V2BaseQty")) - 1D) > 0.000001D Then
'                        With FrmNoData
'                            .data_ = "IMEI item တစ်ကြောင်းလျှင် BaseQuantity = 1 ဖြစ်ရပါမည်။"
'                            .ShowDialog()
'                        End With
'                        Exit Sub
'                    End If
'                ElseIf trackingType = "EXPIRY" Then
'                    Dim expDate As DateTime
'                    If trackingText = "" OrElse Not DateTime.TryParse(trackingText, expDate) Then
'                        With FrmNoData
'                            .data_ = row("BCode").ToString() & " Expiry Date မမှန်ပါ။"
'                            .ShowDialog()
'                        End With
'                        Exit Sub
'                    End If
'                    trackingText = expDate.ToString("yyyy-MM-dd")
'                End If

'                Dim map As New Dictionary(Of String, Object)()
'                map("BCode") = row("BCode").ToString()
'                map("StockName") = row("StockName").ToString()
'                map("Catg") = row("Catg").ToString()
'                map("SubCatg") = row("SubCatg").ToString()
'                map("BrdnName") = row("BrdnName").ToString()
'                map("ConsumeUnit") = row("duPriceName").ToString().Trim()
'                map("Quantity") = Convert.ToDecimal(row("sQty"))
'                map("UnitFactorToBase") = Convert.ToDecimal(row("V2FactorToBase"))
'                map("BaseUnit") = row("V2BaseUnit").ToString()
'                map("BaseQuantity") = Convert.ToDecimal(row("V2BaseQty"))
'                map("dQty") = row("dQty").ToString()
'                map("TrackingType") = trackingType
'                map("IMEI") = If(trackingType = "IMEI", trackingText, Nothing)
'                map("ExpiryDate") = If(trackingType = "EXPIRY", trackingText, Nothing)

'                orderList.Add(map)
'            Next

'            Dim caNo As String = If(LoginStore.Count > 1, LoginStore.Substring(0, 1), LoginStore)
'            Dim acNo As String = If(RegAcNo.Count > 1, RegAcNo.Substring(0, 1), RegAcNo)
'            Dim prefix As String = If(Std = 2, "DmgV2.", "UsgV2.")

'            Dim vNo As String =
'            prefix & LoginDate.ToString("yyyyMMdd") & "." &
'            acNo & "." & Now.ToString("HHmmssfff") & "." & caNo

'            Dim payload As New JObject()
'            payload("rkey") = RegKey
'            payload("LoginDate") = LoginDate.ToString("yyyy-MM-dd")
'            payload("LoginStore") = LoginStore
'            payload("Rmk") = Rmk
'            payload("Std") = Std
'            payload("VNo") = vNo
'            payload("RegAcNo") = RegAcNo
'            payload("address") = JArray.FromObject(orderList)

'            Me.Cursor = Cursors.WaitCursor
'            Dim result As Dictionary(Of String, Object) =
'            PostJsonToApi("Sale/UsgDmg", payload.ToString())
'            Me.Cursor = Cursors.Arrow

'            If Not result.ContainsKey("std") OrElse Convert.ToInt32(result("std")) <> 0 Then
'                Throw New InvalidOperationException(
'                If(result.ContainsKey("message"), result("message").ToString(), "Stock Consume V2 Save Fail!"))
'            End If

'            SDgv.Rows.Clear()
'            dt_Src.Rows.Clear()
'            txtClrs_2()

'            CustID = 0
'            CustName = ""
'            UsedPoint = 0
'            DoDisEnter = False
'            tx_Price.Text = "0"
'            tx_Total.Text = "0"
'            lbl_Qty.Text = "0"
'            txtoPrice.Text = "0"
'            txtQty.Text = "0"
'            txtGTotal.Text = "0"
'            chkSaleFoc.Checked = False
'            txtItDiscount.Text = "0"
'            txtQty.Enabled = True
'            txtBarCode.Focus()

'            With FrmComplete
'                .lblData.Text = Msg
'                .ShowDialog()
'            End With

'        Catch ex As Exception
'            Me.Cursor = Cursors.Arrow
'            With FrmNoData
'                .data_ = ex.Message
'                .ShowDialog()
'            End With
'        End Try
'    End Sub


'    Public Sub StoreTransfer(ByVal FrmStore As String, ByVal ToStore As String, ByVal Rmk As String, ByVal P_Std As Boolean, ByVal prt As Boolean)
'        If Intr_Condi = False Then
'            With FrmNoData
'                .data_ = "Store Transfer V2 ကို ONLINE mode ဖြင့်သာ သုံးနိုင်ပါသည်။"
'                .ShowDialog()
'            End With
'            Exit Sub
'        End If

'        If String.Equals(FrmStore, ToStore, StringComparison.OrdinalIgnoreCase) Then
'            With FrmNoData
'                .data_ = "Source Store နှင့် Destination Store တူနေပါသည်။"
'                .ShowDialog()
'            End With
'            Exit Sub
'        End If

'        If dt_Src.Rows.Count = 0 Then Exit Sub

'        'V2 ONLY:
'        'Legacy TblStock.Qty / TblPurchase.FifoQty / old FIFO-LIFO-AVG logic is not used.
'        'Every line is resolved to canonical BaseQuantity before API posting.
'        For Each row As DataRow In dt_Src.Rows
'            If Convert.ToInt32(row("isNoStock")) = 1 OrElse
'               row("Services").ToString() = "1" OrElse
'               row("Catg").ToString().Equals("Services", StringComparison.OrdinalIgnoreCase) Then
'                With FrmNoData
'                    .data_ = row("BCode").ToString() & " ကို Store Transfer မလုပ်နိုင်ပါ။ Stock Item သာ Transfer လုပ်နိုင်ပါသည်။"
'                    .ShowDialog()
'                End With
'                Exit Sub
'            End If

'            RefreshSaleV2Snapshot(row)

'            Dim trackingType As String =
'                If(dt_Src.Columns.Contains("V2TrackingType"),
'                   Convert.ToString(row("V2TrackingType")).Trim().ToUpperInvariant(),
'                   "NONE")
'            If trackingType = "" Then trackingType = "NONE"

'            'Tracked Store Transfer must be implemented on V2 provenance first.
'            'Do not fall back to legacy costing.
'            If trackingType <> "NONE" Then
'                With FrmNoData
'                    .data_ = "IMEI / Expiry Store Transfer ကို V2 tracking flow ပြီးမှ ဖွင့်ပါမည်။ Legacy FIFO/LIFO ကို fallback မလုပ်ပါ။"
'                    .ShowDialog()
'                End With
'                Exit Sub
'            End If
'        Next

'        Prt_Vr_DGV_2.Rows.Clear()

'        Dim p As Integer = 0
'        Dim totalDisplayQty As Double = 0
'        Dim lines As New List(Of Dictionary(Of String, Object))()

'        For Each row As DataRow In dt_Src.Rows
'            Dim map As New Dictionary(Of String, Object)()

'            map("BCode") = row("BCode").ToString()
'            map("StockName") = row("StockName").ToString()
'            map("Store") = FrmStore
'            map("TransferUnit") = row("duPriceName").ToString().Trim()
'            map("Quantity") = Convert.ToDecimal(row("sQty"))
'            map("UnitFactorToBase") = Convert.ToDecimal(row("V2FactorToBase"))
'            map("BaseUnit") = row("V2BaseUnit").ToString()
'            map("BaseQuantity") = Convert.ToDecimal(row("V2BaseQty"))
'            map("TrackingType") = "NONE"
'            lines.Add(map)

'            totalDisplayQty += Convert.ToDouble(row("sQty"))

'            Prt_Vr_DGV_2.Rows.Add()
'            Prt_Vr_DGV_2.Rows(p).Cells(0).Value = p + 1
'            Prt_Vr_DGV_2.Rows(p).Cells(1).Value = row("BCode").ToString()
'            Prt_Vr_DGV_2.Rows(p).Cells(2).Value = row("StockName").ToString()
'            Prt_Vr_DGV_2.Rows(p).Cells(3).Value = row("dQty").ToString()
'            Prt_Vr_DGV_2.Rows(p).Cells(4).Value = ""
'            Prt_Vr_DGV_2.Rows(p).Cells(5).Value = ""
'            Prt_Vr_DGV_2.Rows(p).Cells(6).Value = ""
'            Prt_Vr_DGV_2.Rows(p).Cells(7).Value = ""
'            p += 1
'        Next

'        Dim CaNo As String = If(LoginStore.Count > 1, LoginStore.Substring(0, 1), LoginStore)
'        Dim AcNo As String = If(RegAcNo.Count > 1, RegAcNo.Substring(0, 1), RegAcNo)
'        Dim VNo As String = "Trn." & LoginDate & "." & AcNo & "." &
'                            Now.TimeOfDay.Hours & Now.TimeOfDay.Minutes & Now.TimeOfDay.Seconds & "." & CaNo

'        Try
'            Dim payload As New JObject()
'            payload("rkey") = RegKey
'            payload("LoginDate") = LoginDate.ToString("yyyy-MM-dd")
'            payload("Rmk") = Rmk
'            payload("FrmStore") = FrmStore
'            payload("ToStore") = ToStore
'            payload("P_Std") = P_Std
'            payload("VNo") = VNo
'            payload("RegAcNo") = RegAcNo
'            payload("address") = JArray.FromObject(lines)

'            Me.Cursor = Cursors.WaitCursor
'            Dim result As Dictionary(Of String, Object) =
'                PostJsonToApi("Sale/StoreTransfer", payload.ToString())
'            Me.Cursor = Cursors.Arrow

'            If Not result.ContainsKey("std") Then
'                Throw New InvalidOperationException("Store Transfer API response မမှန်ပါ။")
'            End If

'            If Convert.ToInt32(result("std")) = 0 Then
'                If prt Then
'                    Print_TransferVou(totalDisplayQty, FrmStore & " to " & ToStore, VNo, Rmk)
'                End If

'                SDgv.Rows.Clear()
'                dt_Src.Rows.Clear()
'                txtClrs_2()
'                txtBarCode.Focus()

'                With FrmComplete
'                    .lblData.Text = If(result.ContainsKey("message"),
'                                       result("message").ToString(),
'                                       "Store Transfer Complete!")
'                    .ShowDialog()
'                End With
'            Else
'                With FrmNoData
'                    .data_ = If(result.ContainsKey("message"),
'                                result("message").ToString(),
'                                "Store Transfer Fail!")
'                    .ShowDialog()
'                End With
'            End If

'        Catch ex As Exception
'            Me.Cursor = Cursors.Arrow
'            With FrmNoData
'                .data_ = ex.Message
'                .ShowDialog()
'            End With
'        End Try
'    End Sub
'    Private Sub Print_TransferVou(ByVal amt As Double, ByVal RrmTo As String, ByVal vno As String, ByVal Remark As String)
'        Dim Lbl_P() As String
'        ReDim Lbl_P(9)
'        Lbl_P(0) = ""
'        Lbl_P(1) = ""
'        Lbl_P(2) = ""
'        Lbl_P(3) = ""
'        Lbl_P(4) = "စုစုပေါင်း Qty"
'        Lbl_P(5) = ""
'        Lbl_P(6) = ""
'        Lbl_P(7) = ""
'        Lbl_P(8) = ""
'        Lbl_P(9) = ""
'        '        P_lbl_5 = Ar_lbl(4)
'        VouFooterList = New List(Of Tuple(Of String, String, Boolean))()
'        VouFooterList.Add(Tuple.Create("စုစုပေါင်း", Tpc(amt), False))

'        Dim Lbl_Dta() As String
'        ReDim Lbl_Dta(9)
'        Lbl_Dta(0) = ""
'        Lbl_Dta(1) = ""
'        Lbl_Dta(2) = ""
'        Lbl_Dta(3) = ""
'        Lbl_Dta(4) = Tp(amt)
'        Lbl_Dta(5) = ""
'        Lbl_Dta(6) = ""
'        Lbl_Dta(7) = ""
'        Lbl_Dta(8) = ""
'        Lbl_Dta(9) = ""

'        Dim V_lbl() As String
'        ReDim V_lbl(11)
'        V_lbl(0) = Selected_SalePerson 'lblName.Text
'        V_lbl(1) = RrmTo   ' "Sale Refund Voucher"
'        V_lbl(2) = ""
'        V_lbl(3) = vno
'        V_lbl(4) = LoginDate & ": " & TimeOfDay()
'        V_lbl(5) = RegAcNo
'        V_lbl(6) = Remark
'        V_lbl(7) = "0"
'        V_lbl(8) = ""
'        V_lbl(9) = ""
'        V_lbl(10) = ""
'        Global_Print(Lbl_P, Lbl_Dta, V_lbl, True, x_PrinterName, x_CrPrintVrSize, Selected_SalePerson, 0, "Simple", 0)

'    End Sub
'    Public Sub CallSaveDraft(ByVal val As String, ByVal OdType As String, ByVal CAID As String)
'        dt_Src.Rows.Clear()
'        Dim jsonObject As New JObject()
'        jsonObject("RegKey") = RegKey
'        jsonObject("VrNo") = val
'        jsonObject("OdType") = OdType
'        jsonObject("ReleasedBy") = RegAcNo
'        Dim jsonToSend As String = jsonObject.ToString()
'        Dim dt As DataTable
'        Try
'            Me.Cursor = Cursors.WaitCursor
'            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Sale/CallSaveDraft_2", jsonToSend)
'            Me.Cursor = Cursors.Arrow
'            If api.Success Then
'                dt = api.Table
'            Else
'                With FrmNoData
'                    .data_ = "Error: " & api.Message & " (Code: " & api.ErrorCode & ")"
'                    .ShowDialog()
'                End With
'                'MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
'                Exit Sub
'            End If
'            ',SrvAID,SrvisTitle
'            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
'                For j As Integer = 0 To dt.Rows().Count - 1
'                    With dt.Rows(j)
'                        dt_Src.Rows.Add(New Object() {dt_Src.Rows.Count + 1, .Item("StockName").ToString, .Item("dQty"), .Item("BCode").ToString,
'                                                    .Item("Catg").ToString, .Item("Discount"), .Item("DpyPrice"), .Item("Total").ToString,
'                                                 .Item("duPriceName").ToString, .Item("uFormula").ToString, .Item("Store").ToString, .Item("SaleType").ToString,
'                                                 .Item("Services").ToString, .Item("CrStd"), .Item("UName").ToString, .Item("sUName").ToString,
'                                                .Item("pQty"), .Item("sQty"), .Item("oPrice"), .Item("SaveSuName").ToString, .Item("SaveSuQtyFList").ToString,
'                                                .Item("SaveSuQty").ToString, .Item("ExpDate").ToString, .Item("ChkCgPrice"), .Item("SubCatg"), .Item("BrdnName"),
'                                                .Item("isConsign"), .Item("TaxRate"), .Item("isFOC"), .Item("LinkItem"), .Item("LinkQty"),
'                                                .Item("SrvAID"), .Item("SrvisTitle"), .Item("SrvStaff"), .Item("LinkRemark"), .Item("LinkStaff"), .Item("isNoStock"), .Item("isNoTax")}) 'SrvStaff

'                        'Restore the saved V2 snapshot exactly. Do NOT recalculate with current unit settings.
'                        Dim nr As DataRow = dt_Src.Rows(dt_Src.Rows.Count - 1)

'                        If dt.Columns.Contains("V2BaseUnit") Then
'                            nr("V2BaseUnit") = Convert.ToString(.Item("V2BaseUnit"))
'                        End If

'                        If dt.Columns.Contains("V2UnitFactorToBase") AndAlso .Item("V2UnitFactorToBase") IsNot DBNull.Value Then
'                            nr("V2FactorToBase") = CDec(.Item("V2UnitFactorToBase"))
'                        ElseIf dt.Columns.Contains("V2FactorToBase") AndAlso .Item("V2FactorToBase") IsNot DBNull.Value Then
'                            nr("V2FactorToBase") = CDec(.Item("V2FactorToBase"))
'                        Else
'                            nr("V2FactorToBase") = 1D
'                        End If

'                        If dt.Columns.Contains("V2BaseQuantity") AndAlso .Item("V2BaseQuantity") IsNot DBNull.Value Then
'                            nr("V2BaseQty") = CDec(.Item("V2BaseQuantity"))
'                        ElseIf dt.Columns.Contains("V2BaseQty") AndAlso .Item("V2BaseQty") IsNot DBNull.Value Then
'                            nr("V2BaseQty") = CDec(.Item("V2BaseQty"))
'                        Else
'                            nr("V2BaseQty") = 0D
'                        End If

'                        nr("V2TrackingType") = If(dt.Columns.Contains("V2TrackingType"), Convert.ToString(.Item("V2TrackingType")), "NONE")
'                        nr("V2DiscountSource") = If(dt.Columns.Contains("V2DiscountSource"), Convert.ToString(.Item("V2DiscountSource")), "NONE")
'                        nr("V2PriceCurrency") = If(dt.Columns.Contains("V2PriceCurrency"), Convert.ToString(.Item("V2PriceCurrency")), "MMK")

'                        If dt.Columns.Contains("V2SourcePrice") AndAlso .Item("V2SourcePrice") IsNot DBNull.Value Then
'                            nr("V2SourcePrice") = CDec(.Item("V2SourcePrice"))
'                        Else
'                            nr("V2SourcePrice") = CDec(.Item("DpyPrice"))
'                        End If

'                        If dt.Columns.Contains("V2PriceRate") AndAlso .Item("V2PriceRate") IsNot DBNull.Value Then
'                            nr("V2PriceRate") = CDec(.Item("V2PriceRate"))
'                        Else
'                            nr("V2PriceRate") = 1D
'                        End If

'                        If dt.Columns.Contains("V2LegacyStockAID") AndAlso .Item("V2LegacyStockAID") IsNot DBNull.Value Then
'                            nr("V2LegacyStockAID") = CInt(ChangeNumber(.Item("V2LegacyStockAID").ToString()))
'                        ElseIf dt.Columns.Contains("V2HoldId") AndAlso .Item("V2HoldId") IsNot DBNull.Value Then
'                            Try
'                                Dim uv2 As SaleUnitV2Resolved = ResolveSaleUnitV2(Convert.ToString(nr("BCode")), Convert.ToString(nr("duPriceName")))
'                                nr("V2LegacyStockAID") = uv2.LegacyStockAID
'                            Catch
'                                nr("V2LegacyStockAID") = 0
'                            End Try
'                        End If
'                    End With
'                Next
'                Dim c_ As Integer = ChangeNumber(CAID)
'                If c_ > 0 Then
'                    CustID = c_
'                    'lbl_CustomerName.Text = GetID_to_String_off("Select CName From TblCProfile Where AID = '" & CustID & "' LIMIT 1")
'                Else
'                    CustID = 0
'                    CustName = ""
'                    'lbl_CustomerName.Text = ""
'                End If

'                AddingToDgv()
'                txtClrs_2()
'                GetTota()
'                With FrmNoData
'                    .data_ = "Draft Call Complete"
'                    .ShowDialog()
'                End With
'                'MsgBox("Draft Call Complete")
'            End If
'        Catch ex As Exception

'        End Try
'        Me.Cursor = Cursors.Arrow
'    End Sub
'    Public Async Sub CallCancelSale(ByVal val As String)
'        Try
'            dt_Src.Rows.Clear()
'            Dim jsonObject As New JObject()
'            jsonObject("RegKey") = RegKey
'            jsonObject("VNo") = val
'            Dim jsonToSend As String = jsonObject.ToString()
'            Me.Cursor = Cursors.WaitCursor
'            Dim dt As DataTable
'            Dim api As ApiResult = Await PostJsonToApi_DT("Sale/FindOneVrNo_ForSaleCancel", jsonToSend)
'            Me.Cursor = Cursors.Arrow
'            If api.Success Then
'                dt = api.Table
'            Else
'                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
'                Exit Sub
'            End If
'            '        //'SELECT TOP (200) AID, IDate, VNo, Barcode, StockName, Catg, dQty, pQty, Qty, RQty, RpQty, Discount, Price, Store, CID, rKey, 
'            'SaleType, AvAID, PPrice, UName, Tax, Counter, Cashier, uFormula, duPriceName, sUName, SaveSuName, 
'            '       SaveSuQtyFList, SaveSuQty, ExpDate, VrPaid, Remark, bankName, Staff, ITime, SubCatg, BrdnName, DliAID, 
'            'DMenAID, DliCashType, dliRmk, pDate, pTime, isPick, isCrdSale, Device, dueDay, RDate, RRemark, PPriceLP, IMEI, Town, Division,
'            '   isConsign, isFOC, FifoPrice, Std_Currency, Currency_Rate, isFIFOUsed, LIFoPrice, isLiFoUsed, SrvStaff, LinkStaff
'            'From TblSale
'            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
'                '################   Action for cancel sale
'                Dim gRtn As String = Edit_Purchaseing(val, dt)
'                If gRtn <> "" Then
'                    With FrmNoData
'                        .data_ = gRtn
'                        .ShowDialog()
'                    End With
'                    'MsgBox(gRtn)
'                    Exit Sub
'                End If
'                '############
'                dt_Src.Rows.Clear()
'                For j As Integer = 0 To dt.Rows().Count - 1
'                    With dt.Rows(j)
'                        '.Item("Total") မှားနေ ပြန်စစ်ရန်
'                        'Discount - check % or Amount
'                        ' Price = DpyPrice (- Discount ?)
'                        ' Total =( .Item("Total") *  .Item("Qty"))
'                        'SrvAID,SrvisTitle =0
'                        ' LinkItem,LinkQty,LinkRemark,LinkStaff - Empty ထည့်ထား
'                        '   {"Column 'DpyPrice' does not belong to table ."}
'                        'Discount က % ထည့်ပြီး / Tax က Amount ထည့်တာတွေ့ရ
'                        'Dim dpy_Sprice As Double = .Item("Price")

'                        Dim Dis_Rate As Double = (.Item("Discount") / .Item("Price")) * 100
'                        'Dim Dis_ As Double = 0
'                        'If is_Foc = 0 Then Dis_ = Dis_Rate
'                        'Dim Tax_ As Double = 0
'                        'If is_TaxInclude And get_TaxPer > 0 And isNoTax = 0 Then
'                        '    Tax_ = (dpy_Sprice * get_TaxPer) / 100
'                        'End If
'                        Dim ID() As Integer = GetString_to_ID_off3Val("Select CrStd,isNoStock,isNoTax From TblStock Where UPPER(Barcode) like UPPER('" &
'                                                                  .Item("Barcode").ToString & "') and UPPER(Store) = UPPER('" & .Item("Store").ToString & "')  LIMIT 1")
'                        Dim SrvStd As String = "0"
'                        If .Item("Catg").ToString = "Services" Then SrvStd = "1"
'                        'dt.Rows(0).Item("Discount") dt.Rows(0).Item("Price")
'                        dt_Src.Rows.Add(New Object() {dt_Src.Rows.Count + 1, .Item("StockName").ToString, .Item("dQty"), .Item("Barcode").ToString,
'                                                    .Item("Catg").ToString, Dis_Rate, .Item("Price"), (.Item("Price") * .Item("Qty")),
'                                                 .Item("duPriceName").ToString, .Item("uFormula").ToString, .Item("Store").ToString, .Item("SaleType").ToString,
'                                                 SrvStd, ID(0), .Item("UName").ToString, .Item("sUName").ToString,
'                                                .Item("pQty"), .Item("Qty"), .Item("Price"), .Item("SaveSuName").ToString, .Item("SaveSuQtyFList").ToString,
'                                                .Item("SaveSuQty").ToString, .Item("ExpDate").ToString, .Item("Price"), .Item("SubCatg"), .Item("BrdnName"),
'                                                .Item("isConsign"), .Item("Tax"), .Item("isFOC"), "", "",
'                                               0, 0, .Item("SrvStaff"), "", "", ID(1), ID(2)})
'                    End With
'                Next

'                'Dim c_ As Integer = ChangeNumber(dt.Rows(0).Item("CID").ToString)
'                'If c_ > 0 Then
'                '    CustID = c_
'                '    lbl_CustomerName.Text = GetID_to_String_off("Select CName From TblCProfile Where AID = '" & CustID & "' LIMIT 1")
'                'Else
'                '    CustID = 0
'                '    CustName = ""
'                '    lbl_CustomerName.Text = ""
'                'End If
'                AddingToDgv()
'                txtClrs_2()
'                GetTota()
'                With FrmNoData
'                    .data_ = "Cancel Sale Complete!"
'                    .ShowDialog()
'                End With
'                'MsgBox("Cancel Sale Complete!")
'            End If
'        Catch ex As Exception
'            With FrmNoData
'                .data_ = ex.Message
'                .ShowDialog()
'            End With
'            'MsgBox(ex.Message)
'        End Try
'        Me.Cursor = Cursors.Arrow
'    End Sub
'    Public Function Edit_Purchaseing(ByVal b_VNo As String, ByVal dtSale As DataTable) As String
'        Try
'            If Intr_Condi = True Then
'                'Dim DefAmt As Double = 0
'                'Dim Store As String = ""
'                'ဒီနေရာမှစ၍ API ရေးရန်
'                '   //dt_Refund AID,StockName,dQty,UName,Price,oQty,mQty,CID,IDate,Barcode,Store,isFOC,IMEI,StockName_o,PPrice,isConsign,SaveSuName,SaveSuQtyFList
'                Dim orderListnew As New List(Of Dictionary(Of String, String))()
'                For j As Integer = 0 To dtSale.Rows().Count - 1
'                    With dtSale.Rows(j)
'                        Dim map As New Dictionary(Of String, String)()
'                        map("K_BPrice") = .Item("PPrice").ToString
'                        map("K_Bcode") = .Item("Barcode").ToString
'                        map("K_Store") = .Item("Store").ToString
'                        map("AID") = .Item("AID").ToString
'                        map("isConsign") = .Item("isConsign").ToString
'                        map("IMEI") = .Item("IMEI").ToString
'                        map("ReduceRQty") = .Item("Qty").ToString '  Sale Qty
'                        map("pQty") = .Item("pQty").ToString 'ရောင်းထားတဲ့ အတိုင်းနုတ်
'                        'ဒီနေရာကျန်
'                        orderListnew.Add(map)
'                    End With
'                Next
'                Dim jsonObjectnew As New JObject()
'                jsonObjectnew("RegKey") = RegKey
'                jsonObjectnew("is_ImeiUsed") = is_ImeiUsed.ToString
'                jsonObjectnew("is_ExpiredUsed") = is_ExpiredUsed.ToString
'                jsonObjectnew("is_Consigment") = is_Consigment.ToString
'                jsonObjectnew("VrNo") = b_VNo
'                jsonObjectnew("LoginStore") = LoginStore
'                jsonObjectnew("RegAcNo") = RegAcNo
'                Dim isFIFO_Lifi As Integer = 0
'                If St_GpCalculationType = 2 Then isFIFO_Lifi = 1
'                If St_GpCalculationType = 3 Then isFIFO_Lifi = 2
'                jsonObjectnew("FifoLifo") = isFIFO_Lifi.ToString
'                jsonObjectnew("address") = JArray.FromObject(orderListnew)
'                Dim jsonToSendnew As String = jsonObjectnew.ToString()
'                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/Action_ForSaleCancel", jsonToSendnew)
'                If responseDictnew.ContainsKey("message") Then
'                    If responseDictnew("std") = 0 Then
'                        Return ""
'                    Else
'                        Return responseDictnew("message").ToString()
'                    End If
'                    '  MsgBox(responseDictnew("message").ToString())
'                Else
'                    Return "error!"
'                End If
'            Else

'                Return ("Offline mode ဖြင့် သုံးမရပါ")
'            End If
'        Catch ex As Exception
'            Return (ex.Message)
'        End Try
'    End Function
'    Public Function GetVrNo(ByVal i_Std As Integer) As String
'        Dim CaNo As String = ""
'        If LoginStore.Count > 1 Then
'            CaNo = LoginStore.Substring(0, 1)
'        Else
'            CaNo = LoginStore
'        End If
'        Dim AcNo As String = ""
'        If RegAcNo.Count > 1 Then
'            AcNo = RegAcNo.Substring(0, 1)
'        Else
'            AcNo = RegAcNo
'        End If
'        Dim StVr As Integer = 1
'        Dim Pre_ As String = ""
'        Try
'            If i_Std = 1 Then
'                'Dim a As String = "Select Top(1) StartNum,FORMAT(GETDATE(), 'yyyy-MM-dd') AS FormattedDateTime  From  TblStore  Where rKey = '" & RegKey & "' and Store = N'" & LoginStore & "'"
'                'Dim get2() As String = GetData2valFromApi(HttpPrefix &  "/api/Sale/GetVrNo/" & DbName & "/" & RegKey & "/" & LoginStore)

'                Dim g1 As Integer = 0
'                Dim g2 As String = Today.ToString("yyyy-MM-dd")
'                Dim jsonObject As New JObject()
'                jsonObject("RegKey") = RegKey
'                jsonObject("LoginStore") = LoginStore
'                Dim jsonToSend As String = jsonObject.ToString()
'                Me.Cursor = Cursors.WaitCursor
'                Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Sale/GetVrNo_2", jsonToSend)
'                Me.Cursor = Cursors.Arrow
'                If api.Success Then
'                    g1 = ChangeNumber(api.val_1)
'                    g2 = api.val_2
'                End If

'                StVr = g1 + 1 ' ChangeNumber(get2(0)) + 1
'                LoginDate = g2 ' get2(1)
'            Else
'                StVr = GetString_to_ID_off("Select StartNum From  TblStore  Where  UPPER(Store) = UPPER('" & LoginStore & "') LIMIT 1") + 1
'                Pre_ = "off."
'            End If
'        Catch ex As Exception
'            Me.Cursor = Cursors.Arrow
'            Pre_ = "off."
'        End Try
'        Return Pre_ & LoginDate.ToString("yyyy-MM-dd") & "." & AcNo & "." & Now.TimeOfDay.Hours & Now.TimeOfDay.Minutes & Now.TimeOfDay.Seconds & "." & CaNo & "." & StVr
'    End Function
'    Public Sub SaveSale_Bak(ByVal P_lbl() As String, ByVal P_Dta() As String, ByVal P_Vr() As String, ByVal Prt As Boolean, ByVal PrtPrv As Boolean,
'                        ByVal bankName As String, ByVal _CashAmt As Double, ByVal _BnkAmt As Double, ByVal _CrdAmt As Double, ByVal DliAID As Integer,
'                        ByVal DMenAID As Integer, ByVal DliCashType As String, ByVal DeliPick As Integer, ByVal isCrdSale As Integer, ByVal dueDate As String, ByVal _NetCrdSaleAmt As Double)
'        Try
'            If IsConnectedToInternet() = False And Intr_Condi = True Then
'                Dim result As DialogResult = MessageBox.Show("internet connection မရှိပါ/ ပြန်လည်ချိတ်ဆက်ပါ။ Logout လုပ်ပြီး Oflline အရောင်းလုပ်မည် Press(Yes), Internet ရသည်အထိစောင့်နေမည် Press(No)!", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
'                Select Case result
'                    Case DialogResult.Yes
'                        Intr_Condi = False
'                        End
'                    Case DialogResult.No
'                        Exit Sub
'                End Select
'            End If

'            Dim isFIFOUsed As Integer = 0
'            Dim isLifoUsed As Integer = 0
'            'If St_GpCalculationType = 2 Then isFIFOUsed = 1
'            If St_GpCalculationType = 3 Then
'                isLifoUsed = 1
'            Else
'                isFIFOUsed = 1
'            End If
'            Dim SaleTime As String = Now.TimeOfDay.ToString
'            Dim pickSql As String = ""
'            Dim pickData As String = ""
'            Dim dliRmk As String = P_Vr(6)
'            Dim dliCTRmk As String = P_Vr(8)
'            Dim dueD_Clm As String = ""
'            txtBarCode.Enabled = False
'            Prt_Vr_DGV_2.Rows.Clear()
'            Prt_Vr_DGV.Rows.Clear()
'            Dim SaleType As Integer = 1
'            If Intr_Condi = False Then SaleType = 2
'            P_Vr(3) = GetVrNo(SaleType)

'            Dim T_Per As Double = 0
'            Dim Di As Double = ChangeNumber(P_Dta(1))
'            Dim SrvStd As Boolean = False
'            Dim Online_Sale As String = ""
'            Dim Offline_Sale As String = ""
'            Dim Offline_Sale2 As String = ""
'            Dim Sqlite_Qry As String = ""
'            Dim orderListnew As New List(Of Dictionary(Of String, String))()
'            Dim jsonObjectnew As New JObject()
'            For Each row As DataRow In dt_Src.Rows
'                Dim map As New Dictionary(Of String, String)()
'                map("isFOC") = row("isFOC").ToString()
'                map("DpyPrice") = row("DpyPrice").ToString()
'                map("Discount") = row("Discount").ToString()
'                map("Total") = row("Total").ToString()
'                map("sQty") = row("sQty").ToString()
'                map("StockName") = row("StockName").ToString()
'                map("dQty") = row("dQty").ToString()
'                map("pUName") = row("pUName").ToString()
'                map("uFormula") = row("uFormula").ToString()
'                map("duPriceName") = row("duPriceName").ToString()
'                map("sUName") = row("sUName").ToString()
'                map("BCode") = row("BCode").ToString()
'                map("isConsign") = row("isConsign").ToString()
'                map("pQty") = row("pQty").ToString()
'                map("oPrice") = row("oPrice").ToString()
'                map("TaxRate") = row("TaxRate").ToString()
'                map("ExpDate") = row("ExpDate").ToString()
'                map("Store") = row("Store").ToString()
'                map("Catg") = row("Catg").ToString()
'                map("StockName") = row("StockName").ToString()
'                map("SaleType") = row("SaleType").ToString()
'                map("SaveSuName") = row("SaveSuName").ToString()
'                map("SaveSuQtyFList") = row("SaveSuQtyFList").ToString()
'                map("SaveSuQty") = row("SaveSuQty").ToString()
'                map("SubCatg") = row("SubCatg").ToString()
'                map("BrdnName") = row("BrdnName").ToString()
'                map("CrStd") = row("CrStd").ToString()
'                map("Services") = row("Services").ToString()
'                map("LinkItem") = row("LinkItem").ToString()
'                map("LinkQty") = row("LinkQty").ToString()
'                map("SrvStaff") = row("SrvStaff").ToString()
'                map("SrvAID") = row("SrvAID").ToString()
'                map("LinkRemark") = row("LinkRemark").ToString()
'                map("LinkStaff") = row("LinkStaff").ToString()
'                map("isNoStock") = row("isNoStock").ToString()
'                map("isNoTax") = row("isNoTax").ToString()

'                If row("Services").ToString = "1" And row("SrvAID").ToString = "0" Then
'                    Dim Std As String = GetID_to_String_off("SELECT SName FROM TblServices  WHERE UPPER(SName )= UPPER('" &
'                                                      row("StockName").ToString & "') LIMIT 1")
'                    If Std = "" Then
'                        Sqlite_Qry = Sqlite_Qry & "INSERT INTO TblServices (SName,Price,UName) values ('" &
'                               row("StockName").ToString & "','" & row("oPrice").ToString & "','" & row("uFormula").ToString & "');"
'                        SrvStd = True
'                    End If
'                End If

'                If SaleType = 2 Then
'                    If is_ExpiredUsed Then Sqlite_Qry = Sqlite_Qry & GetPPrice_offExp(row("BCode").ToString, row("pQty"), row("Store").ToString, row("ExpDate").ToString)
'                    If is_ImeiUsed Then
'                        Sqlite_Qry = Sqlite_Qry & "Delete From TblStockIMEI Where  UPPER(IMEI) = UPPER('" & row("ExpDate").ToString & "') and UPPER(Barcode) = UPPER('" &
'                          row("BCode").ToString() & "') and UPPER(Store) = UPPER('" + row("Store").ToString() & "');"
'                    End If
'                    'Sqlite_Qry = Sqlite_Qry & "UPDATE TblStock SET Qty= Qty - '" & row("pQty") & "' WHERE Barcode = '" & row("BCode").ToString & "' and Store = '" &
'                    '    row("Store").ToString & "' and CrStd = '" & row("CrStd") & "';"
'                End If
'                orderListnew.Add(map)
'            Next

'            jsonObjectnew("rkey") = RegKey
'            jsonObjectnew("SaleTime") = SaleTime
'            jsonObjectnew("dueDate") = dueDate
'            jsonObjectnew("Std_Currency") = Std_Currency.ToString
'            jsonObjectnew("LoginStore") = LoginStore
'            jsonObjectnew("bankName") = bankName
'            jsonObjectnew("LoginCashAccount") = LoginCashAccount
'            jsonObjectnew("LoginUser") = RegAcNo
'            jsonObjectnew("Selected_SalePerson") = Selected_SalePerson
'            jsonObjectnew("DliCashType") = DliCashType
'            jsonObjectnew("LoginDate") = LoginDate
'            jsonObjectnew("Machinetype") = "Pc"
'            jsonObjectnew("isFIFOUsed") = isFIFOUsed.ToString
'            jsonObjectnew("isLifoUsed") = isLifoUsed.ToString
'            jsonObjectnew("RegAcNo") = RegAcNo
'            jsonObjectnew("DoDisEnter") = DoDisEnter
'            jsonObjectnew("is_Consigment") = is_Consigment
'            jsonObjectnew("is_ExpiredUsed") = is_ExpiredUsed
'            jsonObjectnew("is_ImeiUsed") = is_ImeiUsed
'            jsonObjectnew("_CashAmt") = _CashAmt
'            jsonObjectnew("_BnkAmt") = _BnkAmt
'            jsonObjectnew("_NetCrdSaleAmt") = _NetCrdSaleAmt
'            jsonObjectnew("Currency_Rate") = Currency_Rate ' isAppInRealWorkflow
'            jsonObjectnew("DeliPick") = DeliPick
'            jsonObjectnew("isCrdSale") = isCrdSale
'            jsonObjectnew("DliAID") = DliAID
'            jsonObjectnew("DMenAID") = DMenAID
'            jsonObjectnew("CustID") = CustID
'            jsonObjectnew("UsedPoint") = UsedPoint
'            'jsonObjectnew("Sale_Tax_Amt") = Sale_Tax_ 'Tax ခ ကျသင့်ငွေ
'            Dim P_lbllist As New List(Of Dictionary(Of String, String))()
'            Dim P_Dtalist As New List(Of Dictionary(Of String, String))()
'            Dim P_Vrlist As New List(Of Dictionary(Of String, String))()
'            For Each lbl As String In P_lbl
'                Dim dict As New Dictionary(Of String, String)()
'                dict("Label") = lbl
'                P_lbllist.Add(dict)
'            Next
'            For Each lbl As String In P_Dta
'                Dim dict As New Dictionary(Of String, String)()
'                dict("Label") = lbl
'                P_Dtalist.Add(dict)
'            Next
'            For Each lbl As String In P_Vr
'                Dim dict As New Dictionary(Of String, String)()
'                dict("Label") = lbl
'                P_Vrlist.Add(dict)
'            Next
'            jsonObjectnew("P_lbllist") = JArray.FromObject(P_lbllist)
'            jsonObjectnew("P_Dtalist") = JArray.FromObject(P_Dtalist)
'            jsonObjectnew("P_Vrlist") = JArray.FromObject(P_Vrlist)
'            jsonObjectnew("address") = JArray.FromObject(orderListnew)
'            Dim jsonToSendnew As String = jsonObjectnew.ToString()
'            If SaleType = 2 Then Sqlite_Qry = Sqlite_Qry & "Update TblStore Set StartNum = StartNum + '1' where  UPPER(Store) = UPPER('" & LoginStore & "');"
'            Dim CompleteStd As Boolean = False
'            Select Case SaleType
'                Case 1
'                    Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/SaveSale", jsonToSendnew)
'                    If responseDictnew.ContainsKey("message") Then
'                        CompleteStd = responseDictnew("std")
'                    End If
'                Case 2
'                    CompleteStd = SaveOfflineSale(jsonToSendnew, "TblOffSale")
'                Case 3
'                    Exit Sub
'            End Select
'            If SaleType = 1 And CompleteStd = False Then
'                CompleteStd = SaveOfflineSale(jsonToSendnew, "TblOffSale")
'            End If
'            '// 0 = Complete
'            '  // 1 = Duplicate Voucher No
'            '  // Other Number = Query Error
'            'end 
'            If CompleteStd = True Then
'                If Sqlite_Qry <> "" Then CreateTBL_Off(Sqlite_Qry)
'                If Prt = True Then
'                    AddToVrDGV() 'If dt.Rows(0).Item("L_Tax").ToString <> "" Then VouFooterList.Add(Tuple.Create(dt.Rows(0).Item("L_Tax").ToString, dt.Rows(0).Item("D_Tax").ToString, False))
'                    Global_Print(P_lbl, P_Dta, P_Vr, PrtPrv, x_PrinterName, x_CrPrintVrSize, P_Vr(0), 1, x_CrPrintStyle, x_VrInDis) ' Android ကိုပြောရန် empty ဆိုရင် Print မှာ မပါ
'                End If
'                Dim Chk As Integer = GetString_to_ID_off("Select  AID From TblOffSale Where VrNo IS NOT NULL  LIMIT 1")
'                If Chk > 0 Then
'                    RunOfflineSaleOnlineAsync()
'                End If
'                Me.Cursor = Cursors.Arrow
'                MsgBox("Sale Complete!")
'                SDgv.Rows.Clear()
'                dt_Src.Rows.Clear()
'                dt_TSUPrice.Rows.Clear()
'                If is_ExpiredUsed = True Or is_ImeiUsed = True Then
'                    cboExpDate.DataSource = Nothing
'                    cboExpDate.Text = ""
'                End If
'                UsedPoint = 0
'                DoDisEnter = False
'                txtClrs_2()
'                tx_Price.Text = "0"
'                tx_Total.Text = "0"
'                lbl_Qty.Text = "0"
'                txtoPrice.Text = "0"
'                txtQty.Text = "0"
'                txtGTotal.Text = "0"
'                chkSaleFoc.Checked = False
'                txtItDiscount.Text = "0"
'                txtQty.Enabled = True
'                txtClrs_sUnit()
'                CustID = 0
'                CustName = ""
'                If is_SaleFocUsed Then chk_SaleFoc.Checked = False
'            Else
'                MsgBox("Sale not complete!")
'            End If
'        Catch Ex As Exception
'            MsgBox("Internet connection error. " & Ex.Message)
'            Me.Cursor = Cursors.Arrow
'        End Try
'        Me.Cursor = Cursors.Arrow
'        txtBarCode.Enabled = True
'        txtBarCode.Text = ""
'        txtBarCode.Focus()
'    End Sub
'    Private ReadOnly _offlineSyncLock As New SemaphoreSlim(1, 1)

'    Private Async Sub RunOfflineSaleOnlineAsync()
'        Dim chk As Integer = GetString_to_ID_off("SELECT AID FROM TblOffSale WHERE VrNo IS NOT NULL LIMIT 1")
'        If chk > 0 Then
'            Await Task.Run(Sub()
'                               OfflineSaleOnline_Thread()
'                           End Sub)
'        End If
'    End Sub
'    'Public Sub OfflineSaleOnline_Thread()
'    Public Sub OfflineSaleOnline_Thread()
'        If Not _offlineSyncLock.Wait(0) Then Exit Sub
'        Try
'            SaleV2OfflineSync.SyncPending()
'            Using con As New SQLiteConnection(SqLiteconnString)
'                'existing legacy sync...

'                '    If Not _offlineSyncLock.Wait(0) Then Exit Sub  ' already running
'                '   Try
'                '       Using con As New SQLiteConnection(SqLiteconnString)
'                con.Open()
'                Dim dt As New DataTable()
'                Using da As New SQLiteDataAdapter("SELECT AID, SvData, VrNo FROM TblOffSale 
'                 WHERE VrNo IS NOT NULL AND IFNULL(SvData,'') <> ''
'                 ORDER BY AID ASC", con)
'                    da.Fill(dt)
'                End Using

'                For Each r As DataRow In dt.Rows
'                    Dim aid As Integer = CInt(r("AID"))
'                    Dim jsonStr As String = r("SvData").ToString()
'                    Dim completeStd As Boolean = False
'                    Try
'                        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi_ForSale("Sale/SaveSale", jsonStr, "1")
'                        If responseDictnew IsNot Nothing AndAlso
'                       responseDictnew.ContainsKey("std") Then
'                            completeStd = Convert.ToBoolean(responseDictnew("std"))
'                        End If
'                        If completeStd = False Then
'                            SaveOfflineSale(jsonStr, "TblErrLog")
'                        End If
'                        Using cmd As New SQLiteCommand("DELETE FROM TblOffSale WHERE AID = @AID", con)
'                            cmd.Parameters.AddWithValue("@AID", aid)
'                            cmd.ExecuteNonQuery()
'                        End Using
'                    Catch ex As Exception
'                        SaveOfflineSale(jsonStr, "TblErrLog")
'                        ' ဒီ row မ delete လုပ်ချင်ရင် ဒီနေရာမှာ delete မလုပ်ပါ
'                    End Try
'                Next
'            End Using
'        Catch ex As Exception
'            ' log ထည့်သင့်ပါတယ်
'        Finally
'            _offlineSyncLock.Release()
'        End Try
'    End Sub
'    Public Sub SaveSale(ByVal P_lbl() As String, ByVal P_Dta() As String, ByVal P_Vr() As String, ByVal Prt As Boolean, ByVal PrtPrv As Boolean,
'                        ByVal bankName As String, ByVal _CashAmt As Double, ByVal _BnkAmt As Double, ByVal _CrdAmt As Double, ByVal DliAID As Integer,
'                        ByVal DMenAID As Integer, ByVal DliCashType As String, ByVal DeliPick As Integer, ByVal isCrdSale As Integer, ByVal dueDate As String, ByVal _NetCrdSaleAmt As Double)
'        Try
'            'Try
'            '    Dim result As SaleV2SubmitResult = SaleV2Submitter.Submit(saleV2Data)
'            '    If result.IsSuccess Then
'            '        'Existing success / receipt flow
'            '        'Clear sale grid only after this point.
'            '    Else
'            '        With FrmNoData
'            '            .data_ = result.Message
'            '            .ShowDialog()
'            '        End With

'            '        Exit Sub
'            '    End If

'            'Catch ex As Exception
'            '    With FrmNoData
'            '        .data_ = ex.Message
'            '        .ShowDialog()
'            '    End With

'            '    Exit Sub
'            'End Try

'            If IsConnectedToInternet() = False And Intr_Condi = True Then
'                With FrmYesNoDiaglo
'                    .lblStatus.Text = "internet connection မရှိပါ/ ပြန်လည်ချိတ်ဆက်ပါ။ Logout လုပ်ပြီး Oflline အရောင်းလုပ်မည် Press(Yes), Internet ရသည်အထိစောင့်နေမည် Press(No)!"
'                    .ShowDialog()
'                    If .isYes Then
'                        Intr_Condi = False
'                        End
'                    Else
'                        Exit Sub
'                    End If
'                End With
'                'Dim result As DialogResult = MessageBox.Show("internet connection မရှိပါ/ ပြန်လည်ချိတ်ဆက်ပါ။ Logout လုပ်ပြီး Oflline အရောင်းလုပ်မည် Press(Yes), Internet ရသည်အထိစောင့်နေမည် Press(No)!", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
'                'Select Case result
'                '    Case DialogResult.Yes
'                '        Intr_Condi = False
'                '        End
'                '    Case DialogResult.No
'                '        Exit Sub
'                'End Select
'            End If

'            Dim isFIFOUsed As Integer = 0
'            Dim isLifoUsed As Integer = 0
'            'If St_GpCalculationType = 2 Then isFIFOUsed = 1
'            If St_GpCalculationType = 3 Then
'                isLifoUsed = 1
'            Else
'                isFIFOUsed = 1
'            End If

'            Dim SaleTime As String = Now.TimeOfDay.ToString
'            Dim pickSql As String = ""
'            Dim pickData As String = ""
'            Dim dliRmk As String = If(P_Vr IsNot Nothing AndAlso P_Vr.Length > 7, P_Vr(7), "")
'            Dim dliCTRmk As String = P_Vr(8)
'            Dim dueD_Clm As String = ""
'            txtBarCode.Enabled = False
'            Prt_Vr_DGV_2.Rows.Clear()
'            Prt_Vr_DGV.Rows.Clear()
'            Dim SaleType As Integer = 1
'            If Intr_Condi = False Then SaleType = 2
'            P_Vr(3) = GetVrNo(SaleType)

'            Dim T_Per As Double = 0
'            Dim Di As Double = ChangeNumber(P_Dta(1))
'            Dim SrvStd As Boolean = False
'            Dim Online_Sale As String = ""
'            Dim Offline_Sale As String = ""
'            Dim Offline_Sale2 As String = ""
'            Dim Sqlite_Qry As String = ""
'            Dim orderListnew As New List(Of Dictionary(Of String, String))()
'            Dim jsonObjectnew As New JObject()
'            For Each row As DataRow In dt_Src.Rows
'                Dim map As New Dictionary(Of String, String)()
'                map("isFOC") = row("isFOC").ToString()
'                map("DpyPrice") = row("DpyPrice").ToString()
'                map("Discount") = row("Discount").ToString()
'                map("Total") = row("Total").ToString()
'                map("sQty") = row("sQty").ToString()
'                map("StockName") = row("StockName").ToString()
'                map("dQty") = row("dQty").ToString()
'                map("pUName") = row("pUName").ToString()
'                map("uFormula") = row("uFormula").ToString()
'                map("duPriceName") = row("duPriceName").ToString()
'                map("sUName") = row("sUName").ToString()
'                map("BCode") = row("BCode").ToString()
'                map("isConsign") = row("isConsign").ToString()
'                map("pQty") = row("pQty").ToString()
'                map("oPrice") = row("oPrice").ToString()
'                map("TaxRate") = row("TaxRate").ToString()
'                map("ExpDate") = row("ExpDate").ToString()
'                map("Store") = row("Store").ToString()
'                map("Catg") = row("Catg").ToString()
'                map("StockName") = row("StockName").ToString()
'                map("SaleType") = row("SaleType").ToString()
'                map("SaveSuName") = row("SaveSuName").ToString()
'                map("SaveSuQtyFList") = row("SaveSuQtyFList").ToString()
'                map("SaveSuQty") = row("SaveSuQty").ToString()
'                map("SubCatg") = row("SubCatg").ToString()
'                map("BrdnName") = row("BrdnName").ToString()
'                map("CrStd") = row("CrStd").ToString()
'                map("Services") = row("Services").ToString()
'                map("LinkItem") = row("LinkItem").ToString()
'                map("LinkQty") = row("LinkQty").ToString()
'                map("SrvStaff") = row("SrvStaff").ToString()
'                map("SrvAID") = row("SrvAID").ToString()
'                map("LinkRemark") = row("LinkRemark").ToString()
'                map("LinkStaff") = row("LinkStaff").ToString()
'                map("isNoStock") = row("isNoStock").ToString()
'                map("isNoTax") = row("isNoTax").ToString()

'                If row("Services").ToString = "1" And row("SrvAID").ToString = "0" Then
'                    Dim Std As String = GetID_to_String_off("SELECT SName FROM TblServices  WHERE UPPER(SName )= UPPER('" &
'                                                      row("StockName").ToString & "') LIMIT 1")
'                    If Std = "" Then
'                        Sqlite_Qry = Sqlite_Qry & "INSERT INTO TblServices (SName,Price,UName) values ('" &
'                               row("StockName").ToString & "','" & row("oPrice").ToString & "','" & row("uFormula").ToString & "');"
'                        SrvStd = True
'                    End If
'                End If

'                If SaleType = 2 Then
'                    If is_ExpiredUsed Then Sqlite_Qry = Sqlite_Qry & GetPPrice_offExp(row("BCode").ToString, row("pQty"), row("Store").ToString, row("ExpDate").ToString)
'                    If is_ImeiUsed Then
'                        Sqlite_Qry = Sqlite_Qry & "Delete From TblStockIMEI Where  UPPER(IMEI) = UPPER('" & row("ExpDate").ToString & "') and UPPER(Barcode) = UPPER('" &
'                          row("BCode").ToString() & "') and UPPER(Store) = UPPER('" + row("Store").ToString() & "');"
'                    End If
'                    'Sqlite_Qry = Sqlite_Qry & "UPDATE TblStock SET Qty= Qty - '" & row("pQty") & "' WHERE Barcode = '" & row("BCode").ToString & "' and Store = '" &
'                    '    row("Store").ToString & "' and CrStd = '" & row("CrStd") & "';" 
'                End If
'                orderListnew.Add(map)
'            Next

'            jsonObjectnew("rkey") = RegKey
'            jsonObjectnew("SaleTime") = SaleTime
'            jsonObjectnew("dueDate") = dueDate
'            jsonObjectnew("Std_Currency") = Std_Currency.ToString
'            jsonObjectnew("LoginStore") = LoginStore
'            jsonObjectnew("bankName") = bankName
'            jsonObjectnew("LoginCashAccount") = LoginCashAccount
'            jsonObjectnew("LoginUser") = RegAcNo
'            jsonObjectnew("Selected_SalePerson") = Selected_SalePerson
'            jsonObjectnew("DliCashType") = DliCashType
'            jsonObjectnew("DeliRemark") = If(P_Vr IsNot Nothing AndAlso P_Vr.Length > 7, P_Vr(7), "")
'            jsonObjectnew("LoginDate") = LoginDate.ToString("yyyy-MM-dd") 'ဒီနေရာပြင်ရန်
'            jsonObjectnew("Machinetype") = "Pc"
'            jsonObjectnew("isFIFOUsed") = isFIFOUsed.ToString
'            jsonObjectnew("isLifoUsed") = isLifoUsed.ToString
'            jsonObjectnew("RegAcNo") = RegAcNo
'            jsonObjectnew("DoDisEnter") = DoDisEnter
'            jsonObjectnew("is_Consigment") = is_Consigment
'            jsonObjectnew("is_ExpiredUsed") = is_ExpiredUsed
'            jsonObjectnew("is_ImeiUsed") = is_ImeiUsed
'            jsonObjectnew("_CashAmt") = _CashAmt
'            jsonObjectnew("_BnkAmt") = _BnkAmt
'            jsonObjectnew("_NetCrdSaleAmt") = _NetCrdSaleAmt
'            jsonObjectnew("Currency_Rate") = Currency_Rate ' isAppInRealWorkflow
'            jsonObjectnew("DeliPick") = DeliPick
'            jsonObjectnew("isCrdSale") = isCrdSale
'            jsonObjectnew("DliAID") = DliAID
'            jsonObjectnew("DMenAID") = DMenAID
'            jsonObjectnew("CustID") = CustID
'            jsonObjectnew("UsedPoint") = UsedPoint
'            Dim P_lbllist As New List(Of Dictionary(Of String, String))()
'            Dim P_Dtalist As New List(Of Dictionary(Of String, String))()
'            Dim P_Vrlist As New List(Of Dictionary(Of String, String))()
'            For Each lbl As String In P_lbl
'                Dim dict As New Dictionary(Of String, String)()
'                dict("Label") = lbl
'                P_lbllist.Add(dict)
'            Next
'            For Each lbl As String In P_Dta
'                Dim dict As New Dictionary(Of String, String)()
'                dict("Label") = lbl
'                P_Dtalist.Add(dict)
'            Next
'            For Each lbl As String In P_Vr
'                Dim dict As New Dictionary(Of String, String)()
'                dict("Label") = lbl
'                P_Vrlist.Add(dict)
'            Next
'            jsonObjectnew("P_lbllist") = JArray.FromObject(P_lbllist)
'            jsonObjectnew("P_Dtalist") = JArray.FromObject(P_Dtalist)
'            jsonObjectnew("P_Vrlist") = JArray.FromObject(P_Vrlist)
'            jsonObjectnew("address") = JArray.FromObject(orderListnew)
'            Dim jsonToSendnew As String = jsonObjectnew.ToString()

'            Dim useSaleV2 As Boolean = IsSaleV2Phase1Eligible(_BnkAmt, _CrdAmt, DliAID, DMenAID, isCrdSale)
'            Dim saleV2Data As SaleV2PostData = Nothing
'            If useSaleV2 Then
'                'saleV2Data = BuildSaleV2Data(P_Vr(3), DateTime.Now, jsonObjectnew)
'                Dim effectivePayments As List(Of SaleV2PaymentData) =
'                    BuildEffectiveSaleV2Payments(CDec(_CashAmt), CDec(_BnkAmt), bankName)

'                saleV2Data =
'                    BuildSaleV2Data(P_Vr(3), LoginDate, jsonObjectnew, effectivePayments)
'            End If

'            If SaleType = 2 Then Sqlite_Qry = Sqlite_Qry & "Update TblStore Set StartNum = StartNum + '1' where  UPPER(Store) = UPPER('" & LoginStore & "');"

'            Dim CompleteStd As Integer = -1
'            Select Case SaleType
'                Case 1
'                    If useSaleV2 Then
'                        Dim v2Result As SaleV2SubmitResult = SaleV2Submitter.Submit(saleV2Data)
'                        If v2Result.IsSuccess Then
'                            CompleteStd = 0
'                        Else
'                            With FrmNoData
'                                .data_ = v2Result.Message
'                                .ShowDialog()
'                            End With
'                            CompleteStd = -1
'                        End If
'                    Else
'                        'Legacy tenants unchanged.
'                        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi_ForSale("Sale/SaveSale4", jsonToSendnew, "0")
'                        If responseDictnew.ContainsKey("message") Then
'                            CompleteStd = Convert.ToInt32(responseDictnew("std"))
'                        End If
'                    End If
'                Case 2
'                    If useSaleV2 Then
'                        Dim v2Result As SaleV2SubmitResult = SaleV2Submitter.Submit(saleV2Data)
'                        If v2Result.IsSuccess Then
'                            CompleteStd = 0
'                        Else
'                            CompleteStd = -1
'                        End If
'                    Else
'                        Dim s As Boolean = SaveOfflineSale(jsonToSendnew, "TblOffSale")
'                        If s Then CompleteStd = 0
'                    End If

'                Case 3
'                    Exit Sub
'            End Select

'            If SaleType = 1 AndAlso CompleteStd <> 0 AndAlso Not useSaleV2 Then
'                Dim s1 As Boolean = SaveOfflineSale(jsonToSendnew, "TblOffSale")
'                If s1 Then CompleteStd = 0
'            End If
'            'end 
'            If CompleteStd = 0 Then
'                If useSaleV2 Then
'                    ResetSaleV2ClientRequestId()
'                    _saleV2Payments = Nothing
'                End If
'                If Sqlite_Qry <> "" Then CreateTBL_Off(Sqlite_Qry)
'                If Prt = True Then
'                    AddToVrDGV() 'If dt.Rows(0).Item("L_Tax").ToString <> "" Then VouFooterList.Add(Tuple.Create(dt.Rows(0).Item("L_Tax").ToString, dt.Rows(0).Item("D_Tax").ToString, False))
'                    Global_Print(P_lbl, P_Dta, P_Vr, PrtPrv, x_PrinterName, x_CrPrintVrSize, P_Vr(0), 1, x_CrPrintStyle, x_VrInDis) ' Android ကိုပြောရန် empty ဆိုရင် Print မှာ မပါ
'                End If
'                Me.Cursor = Cursors.Arrow
'                With FrmSaledComplete
'                    .lblVrNo.Text = P_Vr(3)
'                    .lblCustomer.Text = P_Vr(0)
'                    .lblCashBank.Text = bankName
'                    .lblDate.Text = P_Vr(4)
'                    .lblAmount.Text = P_Dta(4)
'                    .ShowDialog()
'                End With

'                'MsgBox("Sale Complete!")
'                SDgv.Rows.Clear()
'                dt_Src.Rows.Clear()
'                dt_TSUPrice.Rows.Clear()
'                If is_ExpiredUsed = True Or is_ImeiUsed = True Then
'                    cboExpDate.DataSource = Nothing
'                    cboExpDate.Text = ""
'                End If
'                UsedPoint = 0
'                DoDisEnter = False
'                txtClrs_2()
'                tx_Price.Text = "0"
'                tx_Total.Text = "0"
'                lbl_Qty.Text = "0"
'                txtoPrice.Text = "0"
'                txtQty.Text = "0"
'                txtGTotal.Text = "0"
'                chkSaleFoc.Checked = False
'                txtItDiscount.Text = "0"
'                txtQty.Enabled = True
'                txtClrs_sUnit()
'                CustID = 0
'                CustName = ""
'                Dim Chk As Integer = GetString_to_ID_off("Select  AID From TblOffSale Where VrNo IS NOT NULL  LIMIT 1")
'                If Chk > 0 Then
'                    If IsConnectedToInternet() And Intr_Condi = True Then
'                        RunOfflineSaleOnlineAsync()
'                    End If
'                End If
'                'lbl_CustomerName.Text = ""
'                If is_SaleFocUsed Then chk_SaleFoc.Checked = False
'            Else
'                With FrmNoData
'                    .data_ = "Sale not complete! Error No.(" & CompleteStd & ")"
'                    .ShowDialog()
'                End With
'                'MsgBox("Sale not complete! Error No.(" & CompleteStd & ")")
'            End If
'        Catch Ex As Exception
'            With FrmNoData
'                .data_ = "Internet connection error. " & Ex.Message
'                .ShowDialog()
'            End With
'            'MsgBox("Internet connection error. " & Ex.Message)
'            Me.Cursor = Cursors.Arrow
'        End Try
'        Me.Cursor = Cursors.Arrow
'        txtBarCode.Enabled = True
'        txtBarCode.Text = ""
'        txtBarCode.Focus()
'    End Sub

'    Private Function GetPPrice_offExp(ByVal SName As String, ByVal Qty As Double, ByVal Sro As String, ByVal expDt As String) As String
'        'Dim RtnLst() As String
'        'ReDim RtnLst(1)
'        Dim Rtn As String = "Delete From TblPurchasePrice Where Qty <= 0;"
'        'Dim RtnPrice As Double = 0
'        'Dim LoopCount As Double = 0
'        Dim r_ As String = ""
'        Dim ExpDo As Integer = 0
'        Dim dt As DataTable
'        Dim OQty As Double = Qty
'        Dim da1 As SQLiteDataAdapter
'        Dim ds1 As New DataSet
'        Dim Sq_ As String = "Select IFNULL(Qty,0) as Qty,AID,IFNULL(Price,0) as Price,ExpDate from TblPurchasePrice Where UPPER(SName) = UPPER('" & SName & "') and UPPER(Store) = UPPER('" & Sro & "') Order By AID ASC"
'        da1 = New SQLiteDataAdapter(Sq_, con_off)
'        da1.Fill(ds1, "F")
'        dt = ds1.Tables("F")
'        If dt.Rows().Count > 0 Then
'AA:         Dim qy As String = " AID > '0'"
'            Dim expClm As String = ""
'            If IsDate(expDt) = True Then
'                expClm = expDt
'                'Try
'                '    Dim dtd() As String = expDt.Split("/")
'                '    Dim xmlDate_0 = New DateTime(dtd(2), dtd(1), dtd(0))
'                '    expClm = xmlDate_0.ToString("yyyy-MM-dd") '"dd/MM/yyyy")
'                'Catch ex As Exception
'                '    expClm = expDt
'                'End Try
'            End If
'            If expDt <> "" Then
'                If ExpDo = 0 Then
'                    qy = " ExpDate = '" & expClm & "'"
'                Else
'                    qy = " ExpDate <> '" & expClm & "'"
'                End If
'            End If
'            Dim rows As DataRow() = dt.Select(qy)
'            For i As Integer = 0 To rows.Count - 1
'                If OQty > 0 Then
'                    If rows(i).Item("Qty") >= OQty Then
'                        If rows(i).Item("Qty") = OQty Then Rtn = Rtn & "Delete From TblPurchasePrice  WHERE AID = '" & rows(i).Item("AID") & "';"
'                        If rows(i).Item("Qty") > OQty Then Rtn = Rtn & "UPDATE TblPurchasePrice SET Qty = Round(Qty - '" & OQty & "',5) WHERE AID = '" & rows(i).Item("AID") & "';"
'                        Return Rtn
'                    Else
'                        OQty = OQty - rows(i).Item("Qty")
'                        Rtn = Rtn & "Delete From TblPurchasePrice  WHERE AID = '" & rows(i).Item("AID") & "';"
'                    End If
'                Else
'                    'If LoopCount <> 0 Then
'                    '    RtnLst(0) = GetString_to_Double_off("Select Top(1) Price from TblPurchasePrice Where UPPER(SName) = UPPER('" & SName & "')and UPPER(Store) = UPPER('" & Sro & "') Order By AID DESC") 'RtnPrice / LoopCount
'                    'Else
'                    '    RtnLst(0) = RtnPrice
'                    'End If
'                    Return Rtn
'                End If
'            Next
'        Else
'            'RtnLst(0) = GetString_to_Double_off("Select Top(1) Price from TblPurchasePrice Where UPPER(SName) = UPPER('" & SName & "')and UPPER(Store) = UPPER('" & Sro & "') Order By AID DESC")
'            'RtnLst(1) = Rtn
'            Return Rtn
'        End If
'        If OQty > 0 Then
'            If ExpDo = 0 Then 'IsDate(expDt) = True And
'                ExpDo = 1
'                GoTo AA
'                'Else
'                '    'RtnLst(0) = GetString_to_Double_off("Select Top(1) Price from TblPurchasePrice Where UPPER(SName) = UPPER('" & SName & "')and UPPER(Store) = UPPER('" & Sro & "') Order By AID DESC")
'                '    RtnLst(1) = Rtn
'            End If
'        End If
'        Return Rtn
'    End Function
'    Public Sub SetServices(ByVal Qty As Double, ByVal SvName As String, ByVal Sprice As Double, ByVal Uit As String, ByVal D_ As Double,
'                           ByVal Srv_AID As Integer, ByVal Srv_isTitle As Integer, ByVal Srv_Staff As String,
'                           Optional ByVal SubSrv_AID As Integer = 0,
'                           Optional ByVal Srv_Catg As String = "")
'        Dim is_Foc As Integer = 0
'        If chk_SaleFoc.Checked Then is_Foc = 1
'        Dim Sale_Type As String = SelectSaleType()
'        txtoPrice.Text = Sprice
'        Dim Tax_ As Double = 0
'        If is_TaxInclude And get_TaxPer > 0 And is_Foc = 0 Then
'            Tax_ = (Sprice * get_TaxPer) / 100
'        End If
'        sl_SubCatg = "Services"
'        sl_BrdnName = "Services"
'        SaveToDt(SvName, Qty & " " & Uit, "", "Services", D_, Sprice, "", Sale_Type, "1", 0, Uit, "", Qty, Qty, "", "", "", Tax_, is_Foc,
'                 Srv_AID, Srv_isTitle, Srv_Staff, Uit, SubSrv_AID, Srv_Catg)

'        txtoPrice.Text = "0"
'        txtBcodeEnt.Text = ""
'        txtBarCode.Text = ""
'        sl_SubCatg = ""
'        sl_BrdnName = ""
'        gImei = 0
'        gExp = 0
'        StkQty = 0
'        isCong = 0
'        isNoStock = 0
'        isNoTax = 0
'        txtGTotal.Text = "0"
'        chkSaleFoc.Checked = False
'        txtItDiscount.Text = "0"
'        txtQty.Enabled = True
'        txtClrs_sUnit()

'        txtBarCode.Text = ""
'        txtStName.Text = ""
'        txtQty.Text = ""
'        tx_Price.Text = ""
'        txtItDiscount.Text = ""
'        txtBarCode.Focus()
'    End Sub
'    Private Sub txtBarCode_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtBarCode.TextChanged
'        If txtBarCode.Text <> "" Then
'            Panel3.Visible = True
'            Find_List("(UPPER(Barcode) like UPPER('" & txtBarCode.Text & "%') or UPPER(SrtSName) like UPPER('" &
'                      txtBarCode.Text & "%'))  and UPPER(Store) = UPPER('" & LoginStore & "')  order by Barcode")
'        Else
'            Panel3.Visible = False
'        End If
'    End Sub

'    Private Sub Find_List(ByVal v1 As String)
'        Try
'            DataGridView2.Rows.Clear()
'            Dim ds As New DataSet
'            ds = New DataSet()
'            Dim da As SQLiteDataAdapter
'            da = New SQLiteDataAdapter("Select * From TblStock Where " & v1 & " LIMIT 100", con_off)
'            da.Fill(ds, "A")
'            If ds.Tables("A").Rows().Count > 0 Then
'                For j As Integer = 0 To ds.Tables("A").Rows().Count - 1
'                    DataGridView2.Rows.Add()
'                    With ds.Tables("A").Rows(j)
'                        DataGridView2.Rows(j).Cells(0).Value = .Item("Barcode").ToString
'                        DataGridView2.Rows(j).Cells(1).Value = .Item("StockName").ToString
'                        DataGridView2.Rows(j).Cells(2).Value = .Item("Catg").ToString
'                        '    Dim CalDta As String = Cal_USaleUnit_Sqlite(.Item("Qty"), .Item("sUName").ToString)
'                        DataGridView2.Rows(j).Cells(3).Value = .Item("Catg").ToString ' CalDta
'                        DataGridView2.Rows(j).Cells(5).Value = .Item("Store").ToString
'                        DataGridView2.Rows(j).Height = 45
'                        'j += 1
'                    End With
'                Next
'            Else
'                Panel3.Visible = False
'            End If
'        Catch ex As Exception
'            With FrmNoData
'                .data_ = "Error : " & ex.Message
'                .ShowDialog()
'            End With
'            'MsgBox("Error : " & ex.Message)
'        End Try
'    End Sub
'    Private Sub DataGridView2_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView2.CellDoubleClick
'        Try
'            txtBarCode.Text = DataGridView2.CurrentRow.Cells(0).Value
'            txtBarCode.Focus()
'        Catch ex As Exception
'        End Try
'        Panel3.Visible = False
'    End Sub
'    Private Sub DataGridView2_KeyDown(sender As Object, e As KeyEventArgs) Handles DataGridView2.KeyDown
'        Select Case e.KeyData
'            Case Keys.Enter
'                Try
'                    txtBarCode.Text = DataGridView2.CurrentRow.Cells(0).Value
'                    txtBarCode.Focus()
'                Catch ex As Exception
'                End Try
'                Panel3.Visible = False
'            Case Keys.Up
'                If Panel3.Visible = True And DataGridView2.RowCount > 0 And DataGridView2.CurrentRow.Index = 0 Then
'                    txtBarCode.Focus()
'                End If
'        End Select
'    End Sub
'    Public Sub CustSale()
'        If Intr_Condi = True Then
'            With FrmSaleByCustomer ' FrmSaleCustomer
'                CustID = 0
'                .txtFOC.Text = Tp(Sale_Foc_)
'                .txtSubTotal.Text = Tp(Sale_SubTotal_)
'                .txtDiscount.Text = Tp(Sale_Dis_)
'                .txtTotal.Text = Tp(Sale_NetTotal_)
'                .txtTax.Text = Tp(Sale_Tax_)
'                .txtCash.Text = "0"
'                .txtRemain.Text = "0"
'                .txtTotalRemain.Text = "0"
'                .ShowDialog()
'            End With
'        Else
'            With FrmNoData
'                .data_ = "Offline အရောင်းတွင် အကြွေးဖြင့် အရောင်းစာရင်း သွင်းမရပါ"
'                .ShowDialog()
'            End With
'            'MsgBox("Offline အရောင်းတွင် အကြွေးဖြင့် အဝယ်စာရင်း သွင်းမရပါ")
'        End If
'    End Sub
'    Private Sub UCSale_Leave(sender As Object, e As EventArgs) Handles Me.Leave
'        Dim p_ As Integer = 0
'        If chk_EditItem.Checked = True Then p_ = 1
'        Dim e_ As Integer = 0
'        'If chkEditPrice.Checked = True Then e_ = 1
'        Dim q_ As String = "Update TblConfig Set Valx = '" & p_ & "' Where Title = 'SaleChkQty';Update TblConfig Set Valx = '" & e_ & "' Where Title = 'SaleChkPrice';"
'        CreateTBL_Off(q_)
'        'CtrlRemove()
'    End Sub
'    Private Sub LoadQtyChk()
'        Dim ckQty_ As Integer = GetString_to_ID_off("Select Valx From TblConfig Where Title = 'SaleChkQty' LIMIT 1")
'        If ckQty_ > 0 Then
'            chk_EditItem.Checked = True
'            tx_Price.ReadOnly = False
'            txtQty.Enabled = True
'            'tx_Price.Enabled = True
'        Else
'            txtQty.Enabled = False
'            chk_EditItem.Checked = False
'            'tx_Price.Enabled = False
'            tx_Price.ReadOnly = True
'        End If
'    End Sub

'    'Public Function GetLastUnitName() As String
'    '    Dim s1Q As Double = ChangeNumber(txtQty.Text)
'    '    Dim s2Q As Double = ChangeNumber(lbl_Unit2.Text)
'    '    Dim s3Q As Double = ChangeNumber(lblUnit3.Text)
'    '    Dim s4Q As Double = ChangeNumber(lblUnit4.Text)
'    '    If s1Q > 0 Then
'    '        Return lbl1Unit.Text
'    '    End If
'    '    If s2Q > 0 Then
'    '        Return lbl_2Unit.Text
'    '    End If
'    '    If s3Q > 0 Then
'    '        Return lbl3Unit.Text
'    '    End If
'    '    If s4Q > 0 Then
'    '        Return lbl4Unit.Text
'    '    End If
'    '    Return ""
'    'End Function
'    Public Sub getSPrice(ByVal Stype As String)
'        'Public SaledUnitQty As Boolean
'        'Public SaledUnitPosition As Integer
'        'Public SaledUnitName As String
'        'Dim lUnit As String = GetLastUnitName()
'        If SaledUnitName <> "" And Stype <> "" Then
'            Dim rows As DataRow() = dt_TSUPrice.Select(" SUnit = '" & SaledUnitName & "' and Stype = '" & Stype & "'")
'            If rows.Count > 0 Then
'                tx_Price.Text = rows(0).Item("Amt")
'                txtoPrice.Text = rows(0).Item("Amt")
'            Else
'                dt_TSUPrice.Rows.Clear()
'                txtBarCode.Focus()
'            End If
'        End If
'    End Sub
'    Private Function RtnSUnitLintl(ByVal SuList As String) As String ', ByVal SuQty As String, ByVal pUnit As String) As String
'        Dim Su_List() As String = SuList.Split("¢")
'        Dim r1 As String = ""
'        Select Case SaledUnitPosition
'            Case 1
'                r1 = SaledUnitQty & " " & Su_List(0)
'            Case 2
'                r1 = SaledUnitQty & " " & Su_List(1)
'            Case 3
'                r1 = SaledUnitQty & " " & Su_List(2)
'            Case 4
'                r1 = SaledUnitQty & " " & Su_List(3)
'        End Select
'        Return r1
'    End Function
'    'If u1Q > 0 Then r1 = r1 & u1Q & " " & Su_List(0)
'    'If u2Q > 0 Then
'    '    If r1 <> "" Then
'    '        r1 = r1 & ", " & u2Q & " " & Su_List(1)
'    '    Else
'    '        r1 = r1 & u2Q & " " & Su_List(1)
'    '    End If
'    'End If
'    'If u3Q > 0 Then
'    '    If r1 <> "" Then
'    '        r1 = r1 & ", " & u3Q & " " & Su_List(2)
'    '    Else
'    '        r1 = r1 & u3Q & " " & Su_List(2)
'    '    End If
'    'End If
'    'If u4Q > 0 Then
'    '    If r1 <> "" Then
'    '        r1 = r1 & ", " & u4Q & " " & Su_List(3)
'    '    Else
'    '        r1 = r1 & u4Q & " " & Su_List(3)
'    '    End If
'    'End If
'    'Rtn(0) = r1

'    'Dim r2 As String = u1Q & "¢" & u2Q & "¢" & u3Q & "¢" & u4Q
'    'Rtn(1) = r2

'    'Dim Su_Qty() As String = SuQty.Split("¢")
'    'Dim uQty1 As Double = Su_Qty(0)
'    'Dim uQty2 As Double = Su_Qty(1)
'    'Dim uQty3 As Double = Su_Qty(2)
'    'Dim uQty4 As Double = Su_Qty(3)

'    'Dim r3 As String = "( ၁ " & pUnit & " = "
'    'If uQty1 > 0 Then r3 = r3 & uQty1 & " " & Su_List(0)
'    'If uQty2 > 0 Then
'    '    If r3 <> "" Then
'    '        r3 = r3 & ", " & uQty2 & " " & Su_List(1)
'    '    Else
'    '        r3 = r3 & uQty2 & " " & Su_List(1)
'    '    End If
'    'End If
'    'If uQty3 > 0 Then
'    '    If r3 <> "" Then
'    '        r3 = r3 & ", " & uQty3 & " " & Su_List(2)
'    '    Else
'    '        r3 = r3 & uQty3 & " " & Su_List(2)
'    '    End If
'    'End If
'    'If uQty4 > 0 Then
'    '    If r3 <> "" Then
'    '        r3 = r3 & ", " & uQty4 & " " & Su_List(3)
'    '    Else
'    '        r3 = r3 & uQty4 & " " & Su_List(3)
'    '    End If
'    'End If
'    'Rtn(2) = r3 & ")"
'    'Return Rtn

'    Public Sub Load_Edit_For_Service(ByVal SrvAID As String)
'        '  Dim isTitle As Integer = ChangeNumber(SDgv.CurrentRow.Cells(13).Value.ToString)
'        'Service တစ်မျိုးထဲ ၂ ကြိမ်ထည့်မရ
'        'r("pQty") = pQty
'        'r("sQty") = sQty
'        Dim rw As Integer = 0
'        Dim rows As DataRow() = dt_Src.Select(" SrvAID = '" & SrvAID & "'") '"' and StockName = '" & SDgv.CurrentRow.Cells(2).Value.ToString &
'        If rows.Count > 0 Then
'            For i As Integer = 0 To rows.Length - 1
'                With FrmSetServiceForUpdate
'                    If rows(i).Item("SrvisTitle").ToString = "1" Then
'                        .cboService.Text = rows(i).Item("StockName").ToString
'                        .txtUnit.Text = rows(i).Item("pUName").ToString
'                        .SrvAID.Text = SrvAID
'                    Else
'                        .DGV_SubSrv.Rows.Add()
'                        .DGV_SubSrv.Rows(rw).Cells(0).Value = rw + 1
'                        .DGV_SubSrv.Rows(rw).Cells(1).Value = rows(i).Item("StockName").ToString.Replace(" - ", "")
'                        .DGV_SubSrv.Rows(rw).Cells(2).Value = rows(i).Item("DpyPrice").ToString  'DpyPrice
'                        .DGV_SubSrv.Rows(rw).Cells(3).Value = rows(i).Item("pQty").ToString
'                        .DGV_SubSrv.Rows(rw).Cells(4).Value = rows(i).Item("pUName").ToString
'                        .DGV_SubSrv.Rows(rw).Cells(5).Value = rows(i).Item("SrvStaff").ToString ' cboStaffName.Text
'                        rw += 1
'                    End If
'                End With
'            Next
'            'Delete From Old
'            Dim Dr() As DataRow
'            Dr = dt_Src.Select(" SrvAID = '" & SrvAID & "'") '"StockName = '" & SDgv.CurrentRow.Cells(2).Value.ToString & "' and SrvAID = '" & SrvAID & "'")
'            For i As Integer = 0 To Dr.Length - 1
'                dt_Src.Rows.Remove(Dr(i))
'            Next
'            dt_Src.AcceptChanges()
'            AddingToDgv()
'            'End
'            FrmSetServiceForUpdate.ShowDialog()
'        End If
'    End Sub
'    Private Sub RmRow()
'        Dim Dr() As DataRow
'        Dr = dt_Src.Select("BCode = '" & CurrentSelectedRow.Cells(1).Value.ToString & "'")
'        For i As Integer = 0 To Dr.Length - 1
'            If Dr(i).Item("BCode") = CurrentSelectedRow.Cells(1).Value.ToString Then
'                dt_Src.Rows.Remove(Dr(i))
'                Exit For
'            End If
'        Next
'    End Sub
'    Private Sub GetTota()
'        Sale_SubTotal_ = 0
'        Sale_Foc_ = 0
'        Sale_Dis_ = 0
'        Sale_tQty = 0
'        Sale_Tax_ = 0
'        For j As Integer = 0 To dt_Src.Rows.Count - 1
'            With dt_Src.Rows(j)
'                If .Item("isFOC") = 1 Then
'                    Sale_Foc_ += .Item("DpyPrice") * .Item("sQty")
'                Else
'                    Sale_SubTotal_ += .Item("DpyPrice") * .Item("sQty")
'                    Dim DRate As Double = ((.Item("DpyPrice") * ChangeNumber(.Item("Discount").ToString)) / 100)
'                    Sale_Dis_ += (DRate * .Item("sQty"))
'                End If
'                Sale_tQty += .Item("sQty")
'                If is_TaxInclude And get_TaxPer > 0 And .Item("isFOC") = 0 And .Item("isNoTax") = 0 Then
'                    Sale_Tax_ += ((.Item("DpyPrice") * get_TaxPer) / 100) * .Item("sQty")
'                End If
'            End With
'        Next
'        lbl_Qty.Text = Tp(Sale_tQty)

'        If RegKey.Equals("mPosReg7766", StringComparison.OrdinalIgnoreCase) Then
'            'Keep POS display, F1/F2/F3/F7 payment amounts, legacy bridge totals
'            'and Sale V2 API totals on one MMK-rounded source of truth.
'            Sale_SubTotal_ = CDbl(GetSaleV2CanonicalSubTotal())
'            Sale_Dis_ = CDbl(RoundSaleMoneyV2(CDec(Sale_Dis_)))
'            Sale_Tax_ = CDbl(RoundSaleMoneyV2(CDec(Sale_Tax_)))
'            Sale_NetTotal_ = CDbl(GetSaleV2CanonicalGrandTotal())
'        Else
'            Sale_NetTotal_ = (Sale_SubTotal_ + Sale_Tax_) - (Sale_Dis_)
'        End If

'        tx_Total.Text = Tp(Sale_NetTotal_)
'        SendDisplay(Sale_NetTotal_, Sale_tQty)
'    End Sub
'    Public Sub AddingToDgv()
'        Try
'            SDgv.Rows.Clear()
'            For j As Integer = 0 To dt_Src.Rows.Count - 1
'                SDgv.Rows.Add()
'                With SDgv.Rows(j)
'                    .Cells(0).Value = j + 1
'                    .Cells(1).Value = dt_Src.Rows(j).Item("BCode")
'                    Dim stName As String = dt_Src.Rows(j).Item("StockName").ToString
'                    If dt_Src.Rows(j).Item("isFOC") = 1 Then stName = stName & " (FOC)"
'                    .Cells(2).Value = stName
'                    .Cells(3).Value = dt_Src.Rows(j).Item("StockQty")
'                    .Cells(3).Style.ForeColor = Color.FromArgb(125, 125, 125)
'                    .Cells(4).Value = dt_Src.Rows(j).Item("dQty")
'                    .Cells(5).Value = dt_Src.Rows(j).Item("ExpDate")
'                    .Cells(6).Value = dt_Src.Rows(j).Item("duPriceName")
'                    .Cells(7).Value = dt_Src.Rows(j).Item("DpyPrice")
'                    Dim DRate As Double = 0
'                    If dt_Src.Rows(j).Item("isFOC") = 0 Then DRate = ((dt_Src.Rows(j).Item("DpyPrice") * ChangeNumber(dt_Src.Rows(j).Item("Discount").ToString)) / 100)
'                    .Cells(8).Value = (DRate * dt_Src.Rows(j).Item("sQty"))
'                    .Cells(9).Value = dt_Src.Rows(j).Item("Total") - (DRate * dt_Src.Rows(j).Item("sQty"))
'                    .Cells(10).Value = dt_Src.Rows(j).Item("uFormula")
'                    .Cells(11).Value = dt_Src.Rows(j).Item("sQty")
'                    .Cells(12).Value = dt_Src.Rows(j).Item("Catg")
'                    .Cells(13).Value = dt_Src.Rows(j).Item("SrvAID")
'                    .Cells(14).Value = dt_Src.Rows(j).Item("SrvisTitle")
'                    .Height = 50
'                End With
'            Next
'            GetTota()
'            txtQty.Enabled = True
'        Catch ex As Exception

'        End Try
'    End Sub
'    Public Function GetSingleQty(qty() As Double) As Double
'        Dim count As Integer = 0
'        Dim amount As Double = 0
'        For Each q As Double In qty
'            If q > 0 Then
'                count += 1
'                amount = q
'                If count > 1 Then
'                    Return 0
'                End If
'            End If
'        Next
'        If count = 1 Then
'            Return amount
'        End If
'        Return 0
'    End Function
'    Private Sub CalAmount()
'        'SaledUnitQty = ChangeNumber(txtQty.Text)
'        Dim s1Q As Double = 0 'ChangeNumber(txtQty.Text)
'        Dim s2Q As Double = 0 ' ChangeNumber(lbl_Unit2.Text)
'        Dim s3Q As Double = 0 'ChangeNumber(lblUnit3.Text)
'        Dim s4Q As Double = 0 ' ChangeNumber(lblUnit4.Text)

'        Select Case SaledUnitPosition
'            Case 1
'                s1Q = SaledUnitQty
'            Case 2
'                s2Q = SaledUnitQty
'            Case 3
'                s3Q = SaledUnitQty
'            Case 4
'                s4Q = SaledUnitQty
'        End Select
'        Dim d_ As Double = ChangeNumber(txtItDiscount.Text)

'        If ChkDisPercent.Checked Then
'            Dim DisRate As Double = d_
'            d_ = (Sale_SubTotal_ * DisRate) / 100
'        End If
'        Dim SaleType As String = SelectSaleType()
'        Dim qty() As Double = {s1Q, s2Q, s3Q, s4Q}
'        Dim result = GetSingleQty(qty) ' IsSingleQty(qty)
'        If result > 0 Then
'            Dim t_ As Double = result * (ChangeNumber(tx_Price.Text))
'            Dim dAmt_ As Double = (t_ * d_) / 100
'            txtGTotal.Text = Tp(t_ - dAmt_)
'        Else
'            Dim t_ As Double = 0
'            Select Case SaledUnitPosition
'                Case 1
'                    If s1Q > 0 Then
'                        Dim rows As DataRow() = dt_TSUPrice.Select(" SUnit = '" & SaledUnitName & "' and Stype = '" & SaleType & "'")
'                        If rows.Count > 0 Then
'                            t_ += rows(0).Item("Amt") * s1Q
'                        End If
'                    End If
'                Case 2
'                    If s2Q > 0 Then
'                        Dim rows As DataRow() = dt_TSUPrice.Select(" SUnit = '" & SaledUnitName & "' and Stype = '" & SaleType & "'")
'                        If rows.Count > 0 Then
'                            t_ += rows(0).Item("Amt") * s2Q
'                        End If
'                    End If
'                Case 3
'                    If s3Q > 0 Then
'                        Dim rows As DataRow() = dt_TSUPrice.Select(" SUnit = '" & SaledUnitName & "' and Stype = '" & SaleType & "'")
'                        If rows.Count > 0 Then
'                            t_ += rows(0).Item("Amt") * s3Q
'                        End If
'                    End If
'                Case 4
'                    If s4Q > 0 Then
'                        Dim rows As DataRow() = dt_TSUPrice.Select(" SUnit = '" & SaledUnitName & "' and Stype = '" & SaleType & "'")
'                        If rows.Count > 0 Then
'                            t_ += rows(0).Item("Amt") * s4Q
'                        End If
'                    End If
'            End Select
'            'If s1Q > 0 Then
'            '    Dim rows As DataRow() = dt_TSUPrice.Select(" SUnit = '" & lbl1Unit.Text & "' and Stype = '" & SaleType & "'")
'            '    If rows.Count > 0 Then
'            '        t_ += rows(0).Item("Amt") * s1Q
'            '    End If
'            'End If

'            'If s2Q > 0 Then
'            '    Dim rows As DataRow() = dt_TSUPrice.Select(" SUnit = '" & lbl2Unit.Text & "' and Stype = '" & SaleType & "'")
'            '    If rows.Count > 0 Then
'            '        t_ += rows(0).Item("Amt") * s2Q
'            '    End If
'            'End If

'            'If s3Q > 0 Then
'            '    Dim rows As DataRow() = dt_TSUPrice.Select(" SUnit = '" & lbl3Unit.Text & "' and Stype = '" & SaleType & "'")
'            '    If rows.Count > 0 Then
'            '        t_ += rows(0).Item("Amt") * s3Q
'            '    End If
'            'End If

'            'If s4Q > 0 Then
'            '    Dim rows As DataRow() = dt_TSUPrice.Select(" SUnit = '" & lbl4Unit.Text & "' and Stype = '" & SaleType & "'")
'            '    If rows.Count > 0 Then
'            '        t_ += rows(0).Item("Amt") * s4Q
'            '    End If
'            'End If
'            Dim dAmt_ As Double = (t_ * d_) / 100
'            txtGTotal.Text = Tp(t_ - dAmt_)
'        End If
'    End Sub
'    Public Function GetLastUnitPosition(ParamArray qty() As Double) As Boolean
'        If qty(0) > 0 And qty(1) = 0 And qty(2) = 0 And qty(3) = 0 Then
'            Return True
'        Else
'            Return False
'        End If
'    End Function
'    'Private Function getUnit_(ByVal p As Integer)
'    '    Dim rtn As String = ""
'    '    Select Case p
'    '        Case 0
'    '            Return lbl1Unit.Text
'    '        Case 1
'    '            Return lbl_2Unit.Text
'    '        Case 2
'    '            Return lbl3Unit.Text
'    '        Case 3
'    '            Return lbl4Unit.Text
'    '    End Select
'    '    Return rtn
'    'End Function
'    'Public Function IsSingleQty(qty() As Double) As Boolean
'    '    Return qty.Count(Function(x) x > 0) <= 1
'    'End Function
'    Public Function IsSingleQty(qty() As Double) As Boolean
'        Dim count As Integer = 0
'        For Each q As Double In qty
'            If q > 0 Then
'                count += 1
'                If count > 1 Then
'                    Return False
'                End If
'            End If
'        Next
'        Return True
'    End Function
'    Private Sub AddToSell()
'        SaledUnitQty = ChangeNumber(txtQty.Text)
'        Dim s1Q As Double = 0 'ChangeNumber(txtQty.Text)
'        Dim s2Q As Double = 0 ' ChangeNumber(lbl_Unit2.Text)
'        Dim s3Q As Double = 0 'ChangeNumber(lblUnit3.Text)
'        Dim s4Q As Double = 0 ' ChangeNumber(lblUnit4.Text)
'        Select Case SaledUnitPosition
'            Case 1
'                s1Q = SaledUnitQty
'            Case 2
'                s2Q = SaledUnitQty
'            Case 3
'                s3Q = SaledUnitQty
'            Case 4
'                s4Q = SaledUnitQty
'            Case Else
'                If SaledUnitPosition = 0 And is_ImeiUsed Then
'                    s1Q = SaledUnitQty
'                End If
'        End Select
'        Dim qty() As Double = {s1Q, s2Q, s3Q, s4Q}
'        Dim result = IsSingleQty(qty)
'        'Dim result = GetSingleQty(qty) ' IsSingleQty(qty)
'        For i As Integer = 0 To qty.Length - 1
'            If qty(i) > 0 Then
'                Dim rtn() As Double = {0, 0, 0, 0}
'                rtn(i) = qty(i)
'                If AddtoSell_MoreOne(SaledUnitName, result, rtn) = False Then
'                    Exit For
'                End If
'            End If
'        Next
'        AddToSellClrs()
'    End Sub
'    Public Function Cal_PurchaseTotal_2(ByVal q1 As Double, ByVal q2 As Double, ByVal q3 As Double, ByVal q4 As Double, ParamArray qty() As Double) As Double ', ByVal Su_Qty As Double
'        Dim s1Q As Double = qty(0) ' ChangeNumber(txtQty.Text)
'        Dim s2Q As Double = qty(1) ' ChangeNumber(lbl_Unit2.Text)
'        Dim s3Q As Double = qty(2) 'ChangeNumber(lblUnit3.Text)
'        Dim s4Q As Double = qty(3) 'ChangeNumber(lblUnit4.Text)

'        Dim u1TotalQ As Double = 0
'        'အားလုံးကို unit 1 Qty ပြောင်းပြီး (အဝယ် ၁ မှာရှိတဲ့ unit 1 ပမာဏနှင့်မြောက်)
'        If q1 > 0 And s1Q > 0 Then u1TotalQ += s1Q
'        If q2 > 0 And s2Q > 0 Then u1TotalQ += (s2Q / q2)
'        If q3 > 0 And s3Q > 0 Then u1TotalQ += (s3Q / (q2 * q3))
'        If q4 > 0 And s4Q > 0 Then u1TotalQ += (s4Q / (q2 * q3 * q4))
'        Dim Rtn As Double = u1TotalQ / q1
'        Return Rtn
'    End Function
'    Public Function Cal_SaleTotal_2(ByVal q1 As Double, ByVal q2 As Double, ByVal q3 As Double, ByVal q4 As Double, ByVal Su_Qty As Double, ParamArray qty() As Double) As Double
'        Dim u1Q As Double = qty(0) 'ChangeNumber(txtQty.Text)
'        Dim u2Q As Double = qty(1) 'ChangeNumber(lbl_Unit2.Text)
'        Dim u3Q As Double = qty(2) 'ChangeNumber(lblUnit3.Text)
'        Dim u4Q As Double = qty(3) ' ChangeNumber(lblUnit4.Text)
'        Dim Rtn As Double = 0 'u1Q * (SuPrice / q1)
'        Select Case Su_Qty
'            Case 1
'                If q1 > 0 And u1Q > 0 Then Rtn += u1Q
'                If q2 > 0 And u2Q > 0 Then Rtn += (u2Q / q2)
'                If q3 > 0 And u3Q > 0 Then Rtn += u3Q / (q2 * q3)
'                If q4 > 0 And u4Q > 0 Then Rtn += u4Q / (q2 * q3 * q4)
'            Case 2
'                If q1 > 0 And u1Q > 0 Then Rtn += u1Q * q2
'                If q2 > 0 And u2Q > 0 Then Rtn += u2Q
'                If q3 > 0 And u3Q > 0 Then Rtn += (u3Q / q3)
'                If q4 > 0 And u4Q > 0 Then Rtn += u4Q / (q3 * q4)
'            Case 3
'                If q1 > 0 And u1Q > 0 Then Rtn += (u1Q * q2) * q3
'                If q2 > 0 And u2Q > 0 Then Rtn += u2Q * q3
'                If q3 > 0 And u3Q > 0 Then Rtn += u3Q
'                If q4 > 0 And u4Q > 0 Then Rtn += (u4Q / q4)
'            Case 4
'                If q1 > 0 And u1Q > 0 Then Rtn += ((u1Q * q2) * q3) * q4
'                If q2 > 0 And u2Q > 0 Then Rtn += (u2Q * q3) * q4
'                If q3 > 0 And u3Q > 0 Then Rtn += u3Q * q4
'                If q4 > 0 And u4Q > 0 Then Rtn += u4Q
'        End Select
'        Return Rtn
'    End Function
'    Private Function RtnSUnitLintl_2(ByVal SuList As String, ByVal SuQty As String, ByVal pUnit As String, ParamArray qty() As Double) As Array
'        Dim Rtn() As String
'        ReDim Rtn(3)
'        Dim Su_List() As String = SuList.Split("¢")

'        Dim u1Q As Double = qty(0) ' ChangeNumber(txtQty.Text)
'        Dim u2Q As Double = qty(1) '  ChangeNumber(lbl_Unit2.Text)
'        Dim u3Q As Double = qty(2) '  ChangeNumber(lblUnit3.Text)
'        Dim u4Q As Double = qty(3) '  ChangeNumber(lblUnit4.Text)
'        Dim SaleOne As String = ""
'        Dim r1 As String = ""
'        If u1Q > 0 Then
'            r1 = r1 & u1Q & " " & Su_List(0)
'            SaleOne = Su_List(0)
'        End If
'        If u2Q > 0 Then
'            SaleOne = Su_List(1)
'            If r1 <> "" Then
'                r1 = r1 & ", " & u2Q & " " & Su_List(1)
'            Else
'                r1 = r1 & u2Q & " " & Su_List(1)
'            End If
'        End If
'        If u3Q > 0 Then
'            SaleOne = Su_List(2)
'            If r1 <> "" Then
'                r1 = r1 & ", " & u3Q & " " & Su_List(2)
'            Else
'                r1 = r1 & u3Q & " " & Su_List(2)
'            End If
'        End If
'        If u4Q > 0 Then
'            SaleOne = Su_List(3)
'            If r1 <> "" Then
'                r1 = r1 & ", " & u4Q & " " & Su_List(3)
'            Else
'                r1 = r1 & u4Q & " " & Su_List(3)
'            End If
'        End If
'        Rtn(0) = r1
'        Rtn(3) = SaleOne
'        Dim r2 As String = u1Q & "¢" & u2Q & "¢" & u3Q & "¢" & u4Q
'        Rtn(1) = r2

'        Dim Su_Qty() As String = SuQty.Split("¢")
'        Dim uQty1 As Double = Su_Qty(0)
'        Dim uQty2 As Double = Su_Qty(1)
'        Dim uQty3 As Double = Su_Qty(2)
'        Dim uQty4 As Double = Su_Qty(3)

'        Dim r3 As String = "( ၁ " & pUnit & " = "
'        If uQty1 > 0 Then r3 = r3 & uQty1 & " " & Su_List(0)
'        If uQty2 > 0 Then
'            If r3 <> "" Then
'                r3 = r3 & ", " & uQty2 & " " & Su_List(1)
'            Else
'                r3 = r3 & uQty2 & " " & Su_List(1)
'            End If
'        End If
'        If uQty3 > 0 Then
'            If r3 <> "" Then
'                r3 = r3 & ", " & uQty3 & " " & Su_List(2)
'            Else
'                r3 = r3 & uQty3 & " " & Su_List(2)
'            End If
'        End If
'        If uQty4 > 0 Then
'            If r3 <> "" Then
'                r3 = r3 & ", " & uQty4 & " " & Su_List(3)
'            Else
'                r3 = r3 & uQty4 & " " & Su_List(3)
'            End If
'        End If
'        Rtn(2) = r3 & ")"
'        Return Rtn
'    End Function
'    Private Function AddtoSell_MoreOne(ByVal u_ As String, ByVal isOneItem As Boolean, ParamArray u_qty() As Double) As Boolean 'ByVal isOneItem As Boolean,
'        Try
'            Dim SaleType As String = SelectSaleType()
'            If txtBcodeEnt.Text <> "" Then
'                Dim rows As DataRow() = dt_TSUPrice.Select(" SUnit = '" & u_ & "' and Stype = '" & SaleType & "'") 'Card လက်လီ
'                If rows.Count > 0 Then
'                    Dim Su_Qty() As String = rows(0).Item("SuQty").ToString.Split("¢")

'                    Dim dpy_Sprice As Double = ChangeNumber(tx_Price.Text)
'                    If isOneItem = False Then dpy_Sprice = rows(0).Item("Amt") 'ကြားထဲက ဟာဖောက်ရောင်းတဲ့ condition

'                    Dim pQty As Double = Cal_PurchaseTotal_2(Su_Qty(0), Su_Qty(1), Su_Qty(2), Su_Qty(3), u_qty) 'ok
'                    Dim is_Foc As Integer = 0
'                    Dim t_sQty As Double = Cal_SaleTotal_2(Su_Qty(0), Su_Qty(1), Su_Qty(2), Su_Qty(3), rows(0).Item("SuQtyOne"), u_qty)
'                    Dim Q_Sp As Double = dpy_Sprice
'                    If pQty <= 0 Then
'                        MsgBox("Invalid Qty!")
'                        txtBarCode.Focus()
'                        Return False
'                    End If
'                    If chk_SaleFoc.Checked Then is_Foc = 1

'                    Dim Dis_Rate As Double = ChangeNumber(txtItDiscount.Text)
'                    Dim Dis_ As Double = 0
'                    'Discount % New
'                    If ChkDisPercent.Checked Then
'                        Dim DisRate As Double = Dis_Rate
'                        Dis_Rate = (UCSale.Sale_SubTotal_ * DisRate) / 100
'                    End If
'                    'End Discount %
'                    If is_Foc = 0 Then Dis_ = Dis_Rate

'                    Dim Tax_ As Double = 0
'                    If is_TaxInclude And get_TaxPer > 0 And is_Foc = 0 And isNoTax = 0 Then
'                        Tax_ = (dpy_Sprice * get_TaxPer) / 100
'                    End If

'                    Dim Get_Lst() As String = RtnSUnitLintl_2(rows(0).Item("SuList").ToString, rows(0).Item("SuQty").ToString, rows(0).Item("UName").ToString, u_qty)
'                    Dim dQty As String = Get_Lst(0)
'                    Dim SaveSuName As String = rows(0).Item("SuList").ToString
'                    Dim SaveSuQtyFList As String = rows(0).Item("SuQty").ToString
'                    Dim SaveSuQty As String = Get_Lst(1)
'                    Dim u_Formula As String = Get_Lst(2)
'                    Dim SaleOne_Unit As String = Get_Lst(3)
'                    With rows(0)
'                        SaveToDt(.Item("StockName").ToString, dQty, .Item("Barcode").ToString, .Item("Catg").ToString, Dis_, dpy_Sprice,
'                                 u_Formula, SaleType, "0", .Item("CrStd"), .Item("UName").ToString, .Item("SaveSunit").ToString,
'                            pQty, t_sQty, SaveSuName, SaveSuQtyFList, SaveSuQty, Tax_, is_Foc, 0, 0, "", SaleOne_Unit)
'                    End With

'                Else
'                    txtBcodeEnt.Text = ""
'                    txtBarCode.Focus()
'                    With FrmNoData
'                        .data_ = "Enter in Barcode Textbox again!"
'                        .ShowDialog()
'                    End With
'                    'MsgBox("Enter in Barcode Textbox again!")
'                    Return False
'                End If
'            End If

'        Catch ex As Exception
'            Return False
'        End Try
'        Return True
'    End Function
'    Private Sub AddToSellClrs()
'        _currentPromotionDiscountRate = 0D
'        _discountEditedByUser = False
'        sl_SubCatg = ""
'        sl_BrdnName = ""
'        dt_TSUPrice.Rows.Clear()
'        txtBcodeEnt.Text = ""
'        tx_ExpDate.Text = ""
'        tx_ExpQty.Text = ""
'        gImei = 0
'        gExp = 0
'        StkQty = 0
'        isCong = 0
'        isNoStock = 0
'        isNoTax = 0
'        txtBarCode.Text = ""
'        txtStName.Text = ""
'        txtQty.Text = ""
'        tx_Price.Text = ""
'        txtItDiscount.Text = ""
'        txtGTotal.Text = ""
'        chkSaleFoc.Checked = False
'        lblAdd.Visible = False
'        txtClrs_sUnit()
'        txtBarCode.Focus()
'    End Sub
'    Private Class SaleUnitV2Resolved
'        Public Property LegacyStockAID As Integer
'        Public Property BaseUnit As String
'        Public Property FactorToBase As Decimal
'    End Class

'    Private Function ResolveSaleUnitV2(
'    ByVal barcode As String,
'    ByVal saleUnit As String
') As SaleUnitV2Resolved

'        Using con As New SQLiteConnection(SqLiteconnString)
'            con.Open()

'            Const sql As String =
'            "SELECT " &
'            " c.LegacyStockAID," &
'            " c.BaseUnit," &
'            " d.FactorToBase " &
'            "FROM ItemUnitConfigV2 c " &
'            "INNER JOIN UnitConversionDetailV2 d " &
'            " ON d.UnitProfileId=c.UnitProfileId " &
'            " AND d.TenantKey=c.TenantKey " &
'            "WHERE c.TenantKey=@TenantKey " &
'            " AND UPPER(c.StoreName)=UPPER(@StoreName) " &
'            " AND UPPER(c.Barcode)=UPPER(@Barcode) " &
'            " AND UPPER(d.UnitName)=UPPER(@SaleUnit) " &
'            " AND c.IsActive=1 " &
'            " AND c.IsValid=1 " &
'            " AND d.IsActive=1 " &
'            "LIMIT 1;"

'            Using cmd As New SQLiteCommand(sql, con)
'                cmd.Parameters.AddWithValue("@TenantKey", RegKey)
'                cmd.Parameters.AddWithValue("@StoreName", LoginStore)
'                cmd.Parameters.AddWithValue("@Barcode", barcode.Trim())
'                cmd.Parameters.AddWithValue("@SaleUnit", saleUnit.Trim())

'                Using rd As SQLiteDataReader = cmd.ExecuteReader()
'                    If Not rd.Read() Then
'                        Throw New InvalidOperationException(
'                        barcode & " / " & saleUnit &
'                        " Unit Conversion V2 config မတွေ့ပါ။")
'                    End If

'                    Dim result As New SaleUnitV2Resolved()

'                    result.LegacyStockAID =
'                    Convert.ToInt32(rd("LegacyStockAID"))

'                    result.BaseUnit =
'                    Convert.ToString(rd("BaseUnit")).Trim()

'                    result.FactorToBase =
'                    Convert.ToDecimal(rd("FactorToBase"))

'                    If result.BaseUnit = "" Then
'                        Throw New InvalidOperationException(
'                        barcode & " BaseUnitV2 မရှိပါ။")
'                    End If

'                    If result.FactorToBase <= 0D Then
'                        Throw New InvalidOperationException(
'                        barcode & " FactorToBase မမှန်ပါ။")
'                    End If

'                    Return result
'                End Using
'            End Using
'        End Using
'    End Function
'    Private Sub SaveToDt(ByVal StName As String, ByVal dQty As String, ByVal BCode As String, ByVal StCatg As String, ByVal Dis As Double,
'                         ByVal DpyPrice As Double, ByVal uFormula As String, ByVal SType As String, ByVal SrvStd As String,
'                 ByVal CStd As Integer, ByVal pUnit As String, ByVal sUnit As String, ByVal pQty As Double, ByVal sQty As Double,
'                 ByVal SaveSuName As String, ByVal SaveSuQtyFList As String, ByVal SaveSuQty As String, ByVal Tax_Rate As Double, ByVal isFOC As Integer,
'                         ByVal SrvAID As Integer, ByVal SrvisTitle As Integer, ByVal SrvStaff As String, ByVal SaleOneUnit As String,
'                         Optional ByVal SubServiceAID As Integer = 0,
'                         Optional ByVal ServiceCategorySnapshot As String = "") 'SrvAID, SrvisTitle,SrvStaff)
'        If LoginStore = "" Then
'            MsgBox("Select Store!")
'            Exit Sub
'        End If

'        If is_ExpiredUsed AndAlso is_ImeiUsed Then
'            Throw New InvalidOperationException(
'                "IMEI နှင့် Expiry Date ကို တစ်ပြိုင်နက်တည်း သုံးလို့မရပါ။ Setting မှာ တစ်ခုသာရွေးပါ။")
'        End If

'        If is_StockQtyNoSale = False And StCatg <> "Services" And isNoStock = 0 And Intr_Condi Then
'            If StkQty < pQty Then
'                With frmQtyNotEnoung
'                    .lblData.Text = "အရေအတွက် မလုံလောက်ပါ - လက်ကျန် (" & StkQty & " " & pUnit & ")"
'                    .ShowDialog()
'                End With
'                Exit Sub
'            End If
'        End If
'        Dim exp_Imei As String = ""
'        If is_ImeiUsed = True Then
'            exp_Imei = cboExpDate.Text
'            If cboExpDate.Items.Count > 0 And exp_Imei = "" Then
'                'MsgBox("Select IMEI!")
'                With FrmNoData
'                    .data_ = "Select IMEI!"
'                    .ShowDialog()
'                End With
'                Exit Sub
'            End If
'        ElseIf is_ExpiredUsed = True Then
'            exp_Imei = tx_ExpDate.Text
'            If exp_Imei = "0" Then exp_Imei = ""
'            If cboExpDate.Items.Count > 0 And exp_Imei = "" Then
'                'MsgBox("Select Expired Date!")
'                With FrmNoData
'                    .data_ = "Select Expired Date!"
'                    .ShowDialog()
'                End With
'                Exit Sub
'            Else
'                'IsDateMulti(tx_ExpDate.Text)
'                If cboExpDate.Items.Count > 0 Then
'                    exp_Imei = ToDate_YYYY_MM_DD(tx_ExpDate.Text)
'                    If exp_Imei = "" Then
'                        With FrmNoData
'                            .data_ = "Expired Date is wrong!"
'                            .ShowDialog()
'                        End With
'                        'MsgBox("Expired Date is wrong!")
'                        Exit Sub
'                    End If
'                End If
'            End If
'        End If

'        Dim r As DataRow = dt_Src.NewRow()
'        r("No") = dt_Src.Rows.Count + 1
'        r("StockName") = StName
'        r("dQty") = dQty
'        r("BCode") = BCode
'        r("Catg") = StCatg
'        r("Discount") = Dis
'        If dt_Src.Columns.Contains("V2DiscountSource") Then
'            If isFOC = 1 OrElse Math.Abs(Dis) < 0.000001 Then
'                r("V2DiscountSource") = "NONE"
'            ElseIf Not _discountEditedByUser AndAlso
'                   _currentPromotionDiscountRate > 0D AndAlso
'                   Math.Abs(CDec(Dis) - _currentPromotionDiscountRate) < 0.000001D Then
'                r("V2DiscountSource") = "PROMOTION"
'            Else
'                r("V2DiscountSource") = "MANUAL"
'            End If
'        End If
'        r("DpyPrice") = DpyPrice
'        r("Total") = sQty * DpyPrice
'        r("duPriceName") = SaleOneUnit ' lbl1Unit.Text '& " ဈေး"
'        r("uFormula") = uFormula
'        r("Store") = LoginStore
'        r("SaleType") = SType
'        r("Services") = SrvStd
'        r("CrStd") = CStd
'        r("pUName") = pUnit
'        r("sUName") = sUnit
'        r("pQty") = pQty
'        r("sQty") = sQty
'        r("oPrice") = DpyPrice
'        r("SaveSuName") = SaveSuName
'        r("SaveSuQtyFList") = SaveSuQtyFList
'        r("SaveSuQty") = SaveSuQty
'        r("ExpDate") = exp_Imei
'        If exp_Imei <> "" AndAlso is_ImeiUsed Then
'            r("V2TrackingType") = "IMEI"
'        ElseIf exp_Imei <> "" AndAlso is_ExpiredUsed Then
'            r("V2TrackingType") = "EXPIRY"
'        Else
'            r("V2TrackingType") = "NONE"
'        End If
'        If Intr_Condi = False AndAlso Convert.ToString(r("V2TrackingType")) <> "NONE" Then
'            Throw New InvalidOperationException(
'                "IMEI / Expiry tracked Sale ကို tracking v1.0 တွင် ONLINE mode ဖြင့်သာ ရောင်းနိုင်ပါသည်။")
'        End If
'        r("ChkCgPrice") = ChangeNumber(txtoPrice.Text)
'        r("SubCatg") = sl_SubCatg
'        r("BrdnName") = sl_BrdnName
'        r("isConsign") = isCong
'        If isNoTax = 1 Then Tax_Rate = 0
'        r("TaxRate") = Tax_Rate
'        r("isFOC") = isFOC
'        r("LinkItem") = ""
'        r("LinkQty") = "" ' LinkItem,LinkQty,LinkRemark,LinkStaff
'        r("LinkRemark") = ""
'        r("LinkStaff") = ""
'        r("SrvAID") = If(String.IsNullOrEmpty(SrvAID), 0, CInt(SrvAID))
'        r("SrvisTitle") = If(String.IsNullOrEmpty(SrvisTitle), 0, CInt(SrvisTitle))
'        r("SrvStaff") = SrvStaff

'        If dt_Src.Columns.Contains("V2SubServiceAID") Then
'            r("V2SubServiceAID") = If(StCatg = "Services", SubServiceAID, 0)
'            r("V2ServiceCategorySnapshot") = If(StCatg = "Services", If(ServiceCategorySnapshot, "").Trim(), "")
'            r("V2ServiceNameSnapshot") = If(StCatg = "Services", If(StName, "").Trim(), "")
'            r("V2ServiceStaffSnapshot") = If(StCatg = "Services", If(SrvStaff, "").Trim(), "")
'        End If

'        'Pure Service lines are always no-stock in Sale V2.
'        r("isNoStock") = If(StCatg = "Services", 1, isNoStock)
'        r("isNoTax") = isNoTax
'        r("StockQty") = StkQty
'        '=================
'        If StCatg <> "Services" AndAlso isNoStock = 0 Then
'            'SaleOneUnit is the exact unit selected for this sale line.
'            'SaveSuName is the legacy full unit-name list (¢ separated), not the selected unit.
'            Dim selectedSaleUnit As String = If(SaleOneUnit, "").Trim()
'            If String.IsNullOrWhiteSpace(selectedSaleUnit) Then
'                selectedSaleUnit = sUnit
'            End If
'            Dim uv2 As SaleUnitV2Resolved = ResolveSaleUnitV2(BCode, selectedSaleUnit)
'            Dim v2BaseQty As Decimal = Math.Round(CDec(sQty) * uv2.FactorToBase, 6, MidpointRounding.AwayFromZero)
'            r("V2LegacyStockAID") = uv2.LegacyStockAID
'            r("V2BaseUnit") = uv2.BaseUnit
'            r("V2FactorToBase") = CDbl(uv2.FactorToBase)
'            r("V2BaseQty") = CDbl(v2BaseQty)

'            If Convert.ToString(r("V2TrackingType")) = "IMEI" Then
'                If Math.Abs(CDec(sQty) - 1D) > 0.000001D OrElse
'                   Math.Abs(uv2.FactorToBase - 1D) > 0.000001D OrElse
'                   Math.Abs(v2BaseQty - 1D) > 0.000001D Then
'                    Throw New InvalidOperationException(
'                        BCode & " IMEI item သည် Qty=1, FactorToBase=1, BaseQty=1 ဖြစ်ရပါမည်။")
'                End If
'            ElseIf Convert.ToString(r("V2TrackingType")) = "EXPIRY" Then
'                Dim selectedAvailableBaseQty As Decimal = CDec(ChangeNumber(tx_ExpQty.Text))
'                If selectedAvailableBaseQty <= 0D Then
'                    Throw New InvalidOperationException(
'                        BCode & " ရွေးထားသော Expiry Date တွင် ရောင်းနိုင်သော stock မရှိပါ။")
'                End If
'                If v2BaseQty > selectedAvailableBaseQty + 0.000001D Then
'                    Throw New InvalidOperationException(
'                        BCode & " ရွေးထားသော Expiry stock မလုံလောက်ပါ။ Available BaseQty=" &
'                        selectedAvailableBaseQty.ToString("0.######"))
'                End If
'            End If
'        Else
'            'Service = MMK only, no stock/BaseQty movement.
'            r("V2LegacyStockAID") = 0
'            r("V2BaseUnit") = ""
'            r("V2FactorToBase") = 1
'            r("V2BaseQty") = 0
'            r("V2TrackingType") = "NONE"
'        End If
'        If StCatg = "Services" Then
'            'Service is MMK only.
'            r("V2PriceCurrency") = "MMK"
'            r("V2SourcePrice") = DpyPrice
'            r("V2PriceRate") = 1
'        ElseIf CStd = 1 Then
'            If Currency_Rate <= 0 Then
'                Throw New InvalidOperationException(
'            BCode & " အတွက် ယနေ့ USD Rate မရှိပါ။")
'            End If
'            r("V2PriceCurrency") = "USD"
'            'DpyPrice is already USD × Currency_Rate in current Sale UI.
'            r("V2SourcePrice") = Math.Round(DpyPrice / Currency_Rate, 6, MidpointRounding.AwayFromZero)
'            r("V2PriceRate") = Currency_Rate
'        Else
'            r("V2PriceCurrency") = "MMK"
'            r("V2SourcePrice") = DpyPrice
'            r("V2PriceRate") = 1
'        End If
'        '=================
'        dt_Src.Rows.Add(r)
'        AddingToDgv()
'        Exit Sub
'    End Sub
'    Public Function ToDate_YYYY_MM_DD(value As String) As String
'        Dim dt As DateTime
'        Dim formats() As String = {"yyyy-MM-dd", "yyyy/MM/dd"}
'        If DateTime.TryParseExact(
'            If(value, "").Trim(), formats,
'            Globalization.CultureInfo.InvariantCulture,
'            Globalization.DateTimeStyles.None, dt) Then
'            Return dt.ToString("yyyy-MM-dd")
'        End If
'        Return ""
'    End Function
'    Public Function IsDateMulti(value As String) As Boolean
'        Dim dt As DateTime
'        Dim formats() As String = {
'        "dd/MM/yyyy",
'        "MM/dd/yyyy",
'        "yyyy-MM-dd",
'        "dd-MM-yyyy",
'        "yyyy/MM/dd"}

'        Return DateTime.TryParseExact(
'        value,
'        formats,
'        System.Globalization.CultureInfo.InvariantCulture,
'        System.Globalization.DateTimeStyles.None,
'        dt)
'    End Function
'    Public Function Cal_PurchaseTotal(ByVal q1 As Double, ByVal q2 As Double, ByVal q3 As Double, ByVal q4 As Double) As Double ', ByVal Su_Qty As Double

'        Dim u1TotalQ As Double = 0
'        Select Case SaledUnitPosition
'            Case 1
'                u1TotalQ += SaledUnitQty
'            Case 2
'                u1TotalQ += (SaledUnitQty / q2)
'            Case 3
'                u1TotalQ += (SaledUnitQty / (q2 * q3))
'            Case 4
'                u1TotalQ += (SaledUnitQty / (q2 * q3 * q4))
'        End Select
'        Dim Rtn As Double = u1TotalQ / q1
'        Return Rtn
'    End Function
'    'Dim s1Q As Double = ChangeNumber(txtQty.Text)
'    'Dim s2Q As Double = ChangeNumber(lbl_Unit2.Text)
'    'Dim s3Q As Double = ChangeNumber(lblUnit3.Text)
'    'Dim s4Q As Double = ChangeNumber(lblUnit4.Text)
'    'Public SaledUnitQty As Boolean
'    'Public SaledUnitPosition As Integer
'    'Public SaledUnitName As String

'    'အားလုံးကို unit 1 Qty ပြောင်းပြီး (အဝယ် ၁ မှာရှိတဲ့ unit 1 ပမာဏနှင့်မြောက်)
'    'If q1 > 0 And s1Q > 0 Then u1TotalQ += s1Q
'    'If q2 > 0 And s2Q > 0 Then u1TotalQ += (s2Q / q2)
'    'If q3 > 0 And s3Q > 0 Then u1TotalQ += (s3Q / (q2 * q3))
'    'If q4 > 0 And s4Q > 0 Then u1TotalQ += (s4Q / (q2 * q3 * q4))

'    '           Dim t_sQty As Double = Cal_SaleTotal(Su_Qty(0), Su_Qty(1), Su_Qty(2), Su_Qty(3), rows(0).Item("SuQtyOne"))
'    Public Function Cal_SaleTotal(ByVal q1 As Double, ByVal q2 As Double, ByVal q3 As Double, ByVal q4 As Double, ByVal Su_Qty As Double) As Double
'        'Dim u1Q As Double = ChangeNumber(txtQty.Text)
'        'Dim u2Q As Double = ChangeNumber(lbl_Unit2.Text)
'        'Dim u3Q As Double = ChangeNumber(lblUnit3.Text)
'        'Dim u4Q As Double = ChangeNumber(lblUnit4.Text)
'        Dim Rtn As Double = 0 'u1Q * (SuPrice / q1)
'        Select Case Su_Qty
'            Case 1
'                Select Case SaledUnitPosition
'                    Case 1
'                        Rtn += SaledUnitQty
'                    Case 2
'                        Rtn += (SaledUnitQty / q2)
'                    Case 3
'                        Rtn += SaledUnitQty / (q2 * q3)
'                    Case 4
'                        Rtn += SaledUnitQty / (q2 * q3 * q4)
'                End Select
'                'If q1 > 0 And u1Q > 0 Then Rtn += u1Q
'                'If q2 > 0 And u2Q > 0 Then Rtn += (u2Q / q2)
'                'If q3 > 0 And u3Q > 0 Then Rtn += u3Q / (q2 * q3)
'                'If q4 > 0 And u4Q > 0 Then Rtn += u4Q / (q2 * q3 * q4)
'            Case 2
'                Select Case SaledUnitPosition
'                    Case 1
'                        Rtn += SaledUnitQty * q2
'                    Case 2
'                        Rtn += SaledUnitQty
'                    Case 3
'                        Rtn += (SaledUnitQty / q3)
'                    Case 4
'                        Rtn += SaledUnitQty / (q3 * q4)
'                End Select
'                'If q1 > 0 And u1Q > 0 Then Rtn += u1Q * q2
'                'If q2 > 0 And u2Q > 0 Then Rtn += u2Q
'                'If q3 > 0 And u3Q > 0 Then Rtn += (u3Q / q3)
'                'If q4 > 0 And u4Q > 0 Then Rtn += u4Q / (q3 * q4)
'            Case 3
'                Select Case SaledUnitPosition
'                    Case 1
'                        Rtn += (SaledUnitQty * q2) * q3
'                    Case 2
'                        Rtn += SaledUnitQty * q3
'                    Case 3
'                        Rtn += SaledUnitQty
'                    Case 4
'                        Rtn += (SaledUnitQty / q4)
'                End Select
'                'If q1 > 0 And u1Q > 0 Then Rtn += (u1Q * q2) * q3
'                'If q2 > 0 And u2Q > 0 Then Rtn += u2Q * q3
'                'If q3 > 0 And u3Q > 0 Then Rtn += u3Q
'                'If q4 > 0 And u4Q > 0 Then Rtn += (u4Q / q4)
'            Case 4
'                Select Case SaledUnitPosition
'                    Case 1
'                        Rtn += ((SaledUnitQty * q2) * q3) * q4
'                    Case 2
'                        Rtn += (SaledUnitQty * q3) * q4
'                    Case 3
'                        Rtn += SaledUnitQty * q4
'                    Case 4
'                        Rtn += SaledUnitQty
'                End Select
'                'If q1 > 0 And u1Q > 0 Then Rtn += ((u1Q * q2) * q3) * q4
'                'If q2 > 0 And u2Q > 0 Then Rtn += (u2Q * q3) * q4
'                'If q3 > 0 And u3Q > 0 Then Rtn += u3Q * q4
'                'If q4 > 0 And u4Q > 0 Then Rtn += u4Q
'        End Select
'        Return Rtn
'    End Function
'    Private Sub BtnNew_Click(sender As Object, e As EventArgs)
'        CustID = 0
'        'lbl_CustomerName.Text = ""
'        CustName = ""
'        FrmCustomerList.ShowDialog()
'        If CustID <> 0 Then
'            'lbl_CustomerName.Text = CustName
'        End If
'    End Sub
'    Private Sub txtQty_TextChanged(sender As Object, e As EventArgs) Handles txtQty.TextChanged
'        Dim qt As Double = ChangeNumber(txtQty.Text)
'        If qt > 0 Then
'            txtQty.Text = qt
'        End If
'    End Sub
'    Private Sub txtClrs_sUnit()
'        txtQty.Text = ""
'        'lbl_Unit2.Text = ""
'        'lblUnit3.Text = ""
'        'lblUnit4.Text = ""
'    End Sub

'    Private Sub chkEditItem_CheckedChanged(sender As Object, e As EventArgs) Handles chkEditItem.CheckedChanged
'        If chk_EditItem.Checked Then
'            If P_s_EdPrice = 1 Then
'                'tx_Price.Enabled = True
'                tx_Price.ReadOnly = False
'            Else
'                tx_Price.ReadOnly = True
'                'tx_Price.Enabled = False
'            End If
'            txtItDiscount.Enabled = is_SaleInDis
'            'End If
'        Else
'            txtItDiscount.Enabled = False
'            'tx_Price.Enabled = False
'            tx_Price.ReadOnly = True
'        End If

'        txtQty.Enabled = chk_EditItem.Checked
'        'Cbo_SType.Enabled = chk_EditItem.Checked
'    End Sub

'    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
'        Dim btnScreenPos As Point = Button8.PointToScreen(Point.Empty)
'        Dim btnParentPos As Point = MstSaleOption.Parent.PointToClient(btnScreenPos)

'        'Button နှင့် Panel ညာဘက်အစွန်းတန်းမယ်
'        MstSaleOption.Left = btnParentPos.X + Button8.Width - MstSaleOption.Width

'        'Button အပေါ်မှာ ကပ်မယ်
'        MstSaleOption.Top = btnParentPos.Y - MstSaleOption.Height

'        MstSaleOption.Visible = Not MstSaleOption.Visible
'        MstSaleOption.BringToFront()

'        MstSaleOption.Show()
'    End Sub

'    'Private Sub txtQty_EnabledChanged(sender As Object, e As EventArgs) Handles txtQty.EnabledChanged
'    '    lbl_Unit2.Enabled = txtQty.Enabled
'    '    lblUnit3.Enabled = txtQty.Enabled
'    '    lblUnit4.Enabled = txtQty.Enabled
'    'End Sub

'    Private Sub UCSale_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
'        Select Case e.KeyData
'            Case Keys.Down
'                If Panel3.Visible = True And DataGridView2.RowCount > 0 Then
'                    DataGridView2.Focus()
'                    DataGridView2.Rows(0).Selected = True
'                End If

'            Case Keys.F12
'                With frmFindStockNew
'                    .StName = LoginStore
'                    .ShowDialog()
'                    txtBarCode.Text = .SelectBCode
'                    tx_Barcode.Text = .SelectBCode
'                End With

'            Case Keys.F3
'                Action_Sale(Keys.F3)
'            Case Keys.F2
'                Action_Sale(Keys.F2)
'            Case Keys.F1
'                Action_Sale(Keys.F1)
'            Case Keys.F6
'                If is_Delivery Then Action_Sale(Keys.F6)
'            Case Keys.F7
'                Action_Sale(Keys.F7)
'            'Case Keys.Enter
'            '    If LoginStore = "" Then
'            '        MsgBox("Select Store!")
'            '        Exit Sub
'            '    End If
'            '    Panel3.Visible = False
'            '    BCodeKeyDown()

'            Case Keys.F8
'                Action_Sale(Keys.F8)
'            Case Keys.F9
'                Action_Sale(Keys.F9)
'            'Case Keys.F11
'            '    FrmSaleDiscount.ShowDialog()
'            Case Keys.F10
'                Action_Sale(Keys.F10)
'            Case Keys.F5
'                If chk_EditItem.Checked = False Then
'                    chk_EditItem.Checked = True
'                Else
'                    chk_EditItem.Checked = False
'                End If
'            Case Keys.F4
'                FrmSetServices.DGV_SubSrv.Rows.Clear()
'                FrmSetServices.ShowDialog()
'        End Select

'    End Sub
'    Private Sub MstSaleOption_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MstSaleOption.MouseLeave
'        MstSaleOption.Hide()
'    End Sub

'    Private Sub Panel3_Paint(sender As Object, e As PaintEventArgs) Handles Panel3.Paint

'    End Sub

'    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
'        If dt_Src.Rows.Count = 0 Then
'            'MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
'            With FrmNoData
'                .data_ = "စာရင်းသွင်းရန် Data မရှိပါ"
'                .ShowDialog()
'            End With
'            Exit Sub
'        End If
'        Action_Sale(Keys.F1)
'    End Sub

'    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
'        If dt_Src.Rows.Count = 0 Then
'            'MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
'            With FrmNoData
'                .data_ = "စာရင်းသွင်းရန် Data မရှိပါ"
'                .ShowDialog()
'            End With
'            Exit Sub
'        End If
'        Action_Sale(Keys.F2)
'    End Sub

'    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
'        If dt_Src.Rows.Count = 0 Then
'            'MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
'            With FrmNoData
'                .data_ = "စာရင်းသွင်းရန် Data မရှိပါ"
'                .ShowDialog()
'            End With
'            Exit Sub
'        End If
'        Action_Sale(Keys.F7)
'    End Sub

'    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
'        FrmSetServices.DGV_SubSrv.Rows.Clear()
'        FrmSetServices.ShowDialog()
'    End Sub


'    Private Sub SaleDgv_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles SaleDgv.CellFormatting
'        If e.RowIndex < 0 Then Exit Sub
'        If SaleDgv.Columns(e.ColumnIndex).Name = "ClmEdit" Then
'            Dim isEdit As Integer = 0
'            If e.Value IsNot Nothing Then
'                Integer.TryParse(e.Value.ToString(), isEdit)
'            End If
'            e.Value = My.Resources.Resources.Edit_last_edit
'            e.FormattingApplied = True
'            Exit Sub
'        End If

'        If SaleDgv.Columns(e.ColumnIndex).Name = "ClmDelete" Then
'            'Dim isEdit As Integer = 0
'            'If e.Value IsNot Nothing Then
'            '    Integer.TryParse(e.Value.ToString(), isEdit)
'            'End If
'            e.Value = My.Resources.Resources.delete_in_dgv_7_2026
'            e.FormattingApplied = True
'            Exit Sub
'        End If
'    End Sub
'    ' ===== DELETE COLUMN =====
'    'If DgvDetails.Columns(e.ColumnIndex).Name = "Column2" Then
'    '    Dim isDel As Integer = 0
'    '    If e.Value IsNot Nothing Then
'    '        Integer.TryParse(e.Value.ToString(), isDel)
'    '    End If
'    '    'If isDel = 1 Then
'    '    e.Value = My.Resources.Resources.del_in_dgv
'    '    'Else
'    '    '    e.Value = My.Resources.Resources.empty_in_dgv
'    '    'End If
'    '    e.FormattingApplied = True
'    '    Exit Sub
'    'End If
'    'Private Sub SaleDgv_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) ' Handles SaleDgv.CellDoubleClick
'    '    Try
'    '        CurrentSelectedRow = SDgv.CurrentRow
'    '        PreEdit_()
'    '    Catch ex As Exception

'    '    End Try
'    'End Sub

'    Private Sub SaleDgv_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) 'Handles SaleDgv.CellClick
'        If e.RowIndex < 0 Then Exit Sub
'        If SaleDgv.Columns(e.ColumnIndex).Name = "ClmEdit" Then
'            'DelQty()
'            CurrentSelectedRow = SDgv.CurrentRow
'            PreEdit_()
'        End If

'        If SaleDgv.Columns(e.ColumnIndex).Name = "ClmDelete" Then
'            'DelQty()
'            CurrentSelectedRow = SDgv.CurrentRow
'            DeleteStock()
'        End If
'        '
'        'DataSetFrom_(cboStore.Text)
'        'DgvDetails.DataSource = Nothing
'    End Sub

'    'Private Sub MstSaleOption_ItemClicked(sender As Object, e As ToolStripItemClickedEventArgs) Handles MstSaleOption.ItemClicked
'    '    Action_Sale(Keys.F12)
'    'End Sub
'    Private Sub ToolStripMenuItem11_Click(sender As Object, e As EventArgs)
'        Action_Sale(Keys.F12)
'    End Sub
'    Private Sub ToolStripMenuItem31_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem31.Click
'        If dt_Src.Rows.Count = 0 Then ' အရောင်းဆိုင်ငံ့
'            'MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
'            With FrmNoData
'                .data_ = "စာရင်းသွင်းရန် Data မရှိပါ"
'                .ShowDialog()
'            End With
'            Exit Sub
'        End If
'        Action_Sale(Keys.F8)
'    End Sub

'    'Private Sub ToolStripMenuItem57_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem57.Click
'    '    If dt_Src.Rows.Count = 0 Then 'Preorder
'    '        'MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
'    '        With FrmNoData
'    '            .data_ = "စာရင်းသွင်းရန် Data မရှိပါ"
'    '            .ShowDialog()
'    '        End With
'    '        Exit Sub
'    '    End If
'    '    Action_Sale(Keys.F9)
'    'End Sub

'    Private Sub ToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem1.Click
'        If dt_Src.Rows.Count = 0 Then 'Order ကောက်ရန်
'            'MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
'            With FrmNoData
'                .data_ = "စာရင်းသွင်းရန် Data မရှိပါ"
'                .ShowDialog()
'            End With
'            Exit Sub
'        End If
'        Action_Sale(Keys.F9)
'    End Sub

'    Private Sub ToolStripMenuItem2_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem2.Click
'        If dt_Src.Rows.Count = 0 Then
'            'MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
'            With FrmNoData
'                .data_ = "စာရင်းသွင်းရန် Data မရှိပါ"
'                .ShowDialog()
'            End With
'            Exit Sub
'        End If
'        If is_Delivery Then
'            Action_Sale(Keys.F6) 'COD
'        Else
'            With FrmNoData
'                .data_ = "Not Allowed!"
'                .ShowDialog()
'            End With
'            Exit Sub
'        End If
'    End Sub

'    Private Sub ToolStripMenuItem3_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem3.Click
'        'Service 
'        'FrmAddServiceItem.DraftNo = ""
'        'FrmAddServiceItem.txtSCName.Text = ""
'        'FrmAddServiceItem.CAID = 0
'        'FrmAddServiceItem.CPh = ""
'        'FrmAddServiceItem.CAddress = ""
'        'FrmAddServiceItem.SaleDgv.Rows.Clear()
'        'FrmAddServiceItem.ShowDialog()

'        Using frm As New FrmServiceReceiptV2()
'            frm.ShowDialog()
'        End Using
'    End Sub
'    Private Sub ToolStripMenuItem4_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem4.Click
'        'Transfer 
'        If P_s_Tran = 0 Then
'            With FrmNoData
'                .data_ = "Not Allowed!"
'                .ShowDialog()
'            End With
'            Exit Sub
'        End If
'        If dt_Src.Rows.Count = 0 Then
'            'MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
'            With FrmNoData
'                .data_ = "စာရင်းသွင်းရန် Data မရှိပါ"
'                .ShowDialog()
'            End With
'            Exit Sub
'        End If
'        With FrmSale_Tran_Usg_Dmg
'            .Text = "ပြောင်းရွှေ့ရန်"
'            .txtQty.Text = lblTotalQty.Text & " pcs"
'            .cboToStore.Visible = True
'            .Label1.Visible = True
'            .ChkTrnPrice.Visible = True
'            .ChkTrnPrice.Checked = False
'            .ShowDialog()
'        End With
'    End Sub
'    Private Sub ToolStripMenuItem5_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem5.Click
'        'Used 
'        If P_s_Used = 0 Then
'            With FrmNoData
'                .data_ = "Not Allowed!"
'                .ShowDialog()
'            End With
'            Exit Sub
'        End If
'        If dt_Src.Rows.Count = 0 Then
'            With FrmNoData
'                .data_ = "စာရင်းသွင်းရန် Data မရှိပါ"
'                .ShowDialog()
'            End With
'            'MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
'            Exit Sub
'        End If
'        With Frm_Sale_In_Used_Dmg
'            .Text = "ဆိုင်သုံးစာရင်းသွင်းရန်"
'            .ShowDialog()
'        End With
'    End Sub
'    Private Sub ToolStripMenuItem6_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem6.Click
'        'Damange 
'        If P_s_Dmg = 0 Then
'            With FrmNoData
'                .data_ = "Not Allowed!"
'                .ShowDialog()
'            End With
'            Exit Sub
'        End If
'        If dt_Src.Rows.Count = 0 Then
'            'MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
'            With FrmNoData
'                .data_ = "စာရင်းသွင်းရန် Data မရှိပါ"
'                .ShowDialog()
'            End With
'            Exit Sub
'        End If
'        With Frm_Sale_In_Used_Dmg
'            .Text = "အပျက်အစီးစာရင်းသွင်းရန်"
'            .ShowDialog()
'        End With
'    End Sub
'    Private Sub ToolStripMenuItem7_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem7.Click
'        'GiteSet 
'        CreateGitSet()
'    End Sub
'    Private Sub ToolStripMenuItem8_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem8.Click
'        'Customer List 
'        FrmCustomerList.isSelect = False
'        FrmCustomerList.ShowDialog()
'    End Sub
'    Private Sub ToolStripMenuItem9_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem9.Click
'        'Free Vou 
'        If P_s_PlaneVou = 0 Then
'            With FrmNoData
'                .data_ = "Not Allowed!"
'                .ShowDialog()
'            End With
'            Exit Sub
'        End If
'        FrmEmptyVoucherPrint.ShowDialog()
'    End Sub

'    Private Sub lblAddUpdate_Click(sender As Object, e As EventArgs) Handles lblAddUpdate.Click
'        Dim u1Q As Double = ChangeNumber(txtQty.Text)
'        'Dim u2Q As Double = ChangeNumber(lbl_Unit2.Text)
'        'Dim u3Q As Double = ChangeNumber(lblUnit3.Text)
'        'Dim u4Q As Double = ChangeNumber(lblUnit4.Text)

'        If u1Q = 0 Then 'And u2Q = 0 And u3Q = 0 And u4Q = 0 Then
'            DeleteStock()
'        Else
'            Edit_()
'        End If
'        GetTota()
'    End Sub
'    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
'        Action_Sale(Keys.F12)
'    End Sub

'    Private Sub ToolStripMenuItem10_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem10.Click
'        FrmSalePrinterSetting.ShowDialog()
'        'Printer Setting 
'    End Sub

'    '    =============================================================
'    'UCSale.vb - Replace only CreateGitSet()
'    '=============================================================

'    Private Async Sub CreateGitSet()
'        If dt_Src.Rows.Count = 0 Then
'            With FrmNoData
'                .data_ = "စာရင်းသွင်းရန် Data မရှိပါ"
'                .ShowDialog()
'            End With
'            Exit Sub
'        End If

'        If Intr_Condi = False Then
'            With FrmNoData
'                .data_ = "Gift Set V2 ကို ONLINE mode ဖြင့်သာ ဖန်တီးနိုင်ပါသည်။"
'                .ShowDialog()
'            End With
'            Exit Sub
'        End If

'        For i As Integer = 0 To dt_Src.Rows.Count - 1
'            With dt_Src.Rows(i)

'                Dim barcode As String = Convert.ToString(.Item("BCode")).Trim()
'                Dim stockName As String = Convert.ToString(.Item("StockName")).Trim()

'                If barcode = "" Then
'                    With FrmNoData
'                        .data_ = stockName & " သည် Stock Item မဟုတ်သောကြောင့် Gift Set ထဲ မထည့်နိုင်ပါ။"
'                        .ShowDialog()
'                    End With
'                    Exit Sub
'                End If

'                If Convert.ToInt32(.Item("isConsign")) = 1 Then
'                    With FrmNoData
'                        .data_ = barcode & " သည် Consignment Item ဖြစ်သောကြောင့် Gift Set ထဲ မထည့်နိုင်ပါ။"
'                        .ShowDialog()
'                    End With
'                    Exit Sub
'                End If

'                Dim trackingType As String = "NONE"
'                If dt_Src.Columns.Contains("V2TrackingType") Then
'                    trackingType = Convert.ToString(.Item("V2TrackingType")).Trim().ToUpperInvariant()
'                End If

'                Dim exp As String = Convert.ToString(.Item("ExpDate")).Trim()

'                If trackingType = "IMEI" OrElse
'                   trackingType = "EXPIRY" OrElse
'                   (exp <> "" AndAlso exp <> "0") Then

'                    With FrmNoData
'                        .data_ = barcode & " သည် IMEI / Expiry Item ဖြစ်သောကြောင့် Gift Set ထဲ မထည့်နိုင်ပါ။"
'                        .ShowDialog()
'                    End With
'                    Exit Sub
'                End If

'                If Convert.ToInt32(.Item("isNoStock")) = 1 OrElse
'                   Convert.ToString(.Item("Services")).Trim() = "1" Then

'                    With FrmNoData
'                        .data_ = barcode & " သည် stock-controlled item မဟုတ်သောကြောင့် Gift Set ထဲ မထည့်နိုင်ပါ။"
'                        .ShowDialog()
'                    End With
'                    Exit Sub
'                End If

'                If Not dt_Src.Columns.Contains("V2BaseQty") OrElse
'                   Not dt_Src.Columns.Contains("V2BaseUnit") OrElse
'                   ChangeNumber(Convert.ToString(.Item("V2BaseQty"))) <= 0 OrElse
'                   Convert.ToString(.Item("V2BaseUnit")).Trim() = "" Then

'                    With FrmNoData
'                        .data_ = barcode & " Unit Conversion V2 snapshot မပြည့်စုံပါ။ Item ကိုဖျက်ပြီး ပြန်ထည့်ပါ။"
'                        .ShowDialog()
'                    End With
'                    Exit Sub
'                End If

'            End With
'        Next

'        FrmConversionItem.DGVStock.Rows.Clear()

'        Dim SAmt As Double = 0
'        Dim PAmt As Double = 0

'        For i As Integer = 0 To dt_Src.Rows.Count - 1
'            With dt_Src.Rows(i)

'                FrmConversionItem.DGVStock.Rows.Add()
'                FrmConversionItem.DGVStock.Rows(i).Cells(0).Value = i + 1
'                FrmConversionItem.DGVStock.Rows(i).Cells(1).Value = .Item("Store").ToString
'                FrmConversionItem.DGVStock.Rows(i).Cells(2).Value = .Item("BCode").ToString
'                FrmConversionItem.DGVStock.Rows(i).Cells(3).Value = .Item("StockName").ToString
'                FrmConversionItem.DGVStock.Rows(i).Cells(4).Value = .Item("dQty").ToString
'                FrmConversionItem.DGVStock.Rows(i).Cells(5).Value = .Item("duPriceName").ToString
'                FrmConversionItem.DGVStock.Rows(i).Cells(6).Value = .Item("DpyPrice")

'                'DISPLAY ONLY.
'                'Final V2 cost is calculated by sp_GiftSet_Create_V2 from InventoryCostLayer.
'                Dim gPPrice As String = "0"

'                If .Item("BCode").ToString <> "" Then
'                    Dim jsonObject As New JObject()
'                    jsonObject("rKey") = RegKey
'                    jsonObject("BCode") = .Item("BCode").ToString
'                    jsonObject("Store") = .Item("Store").ToString

'                    Dim api As ApiResult =
'                        Await PostJsonToApi_DT(
'                            "Sale/GetP_Price_For_Conversion_2",
'                            jsonObject.ToString())

'                    If api.Success Then
'                        gPPrice = ChangeNumber(api.val_1)
'                    End If
'                End If

'                FrmConversionItem.DGVStock.Rows(i).Cells(7).Value = gPPrice
'                FrmConversionItem.DGVStock.Rows(i).Cells(8).Value =
'                    ChangeNumber(.Item("pQty").ToString) * ChangeNumber(gPPrice)

'                FrmConversionItem.DGVStock.Rows(i).Cells(9).Value = .Item("pQty").ToString
'                FrmConversionItem.DGVStock.Rows(i).Cells(10).Value = .Item("pUName").ToString

'                SAmt += ChangeNumber(.Item("Total").ToString)
'                PAmt += ChangeNumber(.Item("pQty").ToString) * ChangeNumber(gPPrice)

'            End With
'        Next

'        FrmConversionItem.DGVStock.DefaultCellStyle.WrapMode = DataGridViewTriState.True
'        FrmConversionItem.DGVStock.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders

'        FrmConversionItem.txtQty.Text = "1"
'        FrmConversionItem.txtSalePrice.Text = Tp(SAmt)
'        FrmConversionItem.txtPurchasePrice.Text = Tp(PAmt)
'        FrmConversionItem.txtAmt.Text = Tp(SAmt)

'        FrmConversionItem.ShowDialog()
'    End Sub

'    'Private Async Sub CreateGitSet()
'    '    If dt_Src.Rows.Count = 0 Then
'    '        'MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
'    '        With FrmNoData
'    '            .data_ = "စာရင်းသွင်းရန် Data မရှိပါ"
'    '            .ShowDialog()
'    '        End With
'    '        Exit Sub
'    '    End If

'    '    '    New DataColumn("ExpDate", GetType(String)),
'    '    For i As Integer = 0 To dt_Src.Rows.Count - 1
'    '        With dt_Src.Rows(i)
'    '            Dim exp As String = If(IsDBNull(.Item("ExpDate")), "", .Item("ExpDate").ToString.Trim())
'    '            If exp <> "" And exp <> "0" Then
'    '                'MsgBox("Expire ပစ္စည်းနှင့် IMEI ပစ္စည်းများကို လက်ဆောင်ခြင်းပြုလုပ်မရပါ။")
'    '                With FrmNoData
'    '                    .data_ = "Expire ပစ္စည်းနှင့် IMEI ပစ္စည်းများကို လက်ဆောင်ခြင်းပြုလုပ်မရပါ။"
'    '                    .ShowDialog()
'    '                End With
'    '                Exit Sub
'    '            End If
'    '        End With
'    '    Next
'    '    'UC_Sale.dt_Src.Rows(i) .Item("ExpDate").ToString
'    '    FrmConversionItem.DGVStock.Rows.Clear()
'    '    Dim SAmt As Double = 0
'    '    Dim PAmt As Double = 0
'    '    For i As Integer = 0 To dt_Src.Rows.Count - 1
'    '        With dt_Src.Rows(i)
'    '            FrmConversionItem.DGVStock.Rows.Add()
'    '            FrmConversionItem.DGVStock.Rows(i).Cells(0).Value = i + 1
'    '            FrmConversionItem.DGVStock.Rows(i).Cells(1).Value = .Item("Store").ToString
'    '            FrmConversionItem.DGVStock.Rows(i).Cells(2).Value = .Item("BCode").ToString
'    '            FrmConversionItem.DGVStock.Rows(i).Cells(3).Value = .Item("StockName").ToString
'    '            FrmConversionItem.DGVStock.Rows(i).Cells(4).Value = .Item("dQty").ToString
'    '            FrmConversionItem.DGVStock.Rows(i).Cells(5).Value = .Item("duPriceName").ToString
'    '            FrmConversionItem.DGVStock.Rows(i).Cells(6).Value = .Item("DpyPrice")
'    '            'Find Purchase Price
'    '            'Dim Get_PPrice() As String
'    '            Dim gPPrice As String = "0"
'    '            If .Item("BCode").ToString <> "" Then
'    '                gPPrice = 0
'    '                Dim jsonObject As New JObject()
'    '                jsonObject("rKey") = RegKey
'    '                jsonObject("BCode") = .Item("BCode").ToString
'    '                jsonObject("Store") = .Item("Store").ToString
'    '                Dim jsonToSend As String = jsonObject.ToString()
'    '                'Dim dt As DataTable
'    '                Dim api As ApiResult = Await PostJsonToApi_DT("Sale/GetP_Price_For_Conversion_2", jsonToSend) ' လက်ကျန်တန်ဘိုးမကိုက်ရင် ဒီနေရာဖြစ်နိုင် avg နဲ့ ယူထား
'    '                If api.Success Then
'    '                    gPPrice = ChangeNumber(api.val_1)
'    '                End If
'    '            End If
'    '            FrmConversionItem.DGVStock.Rows(i).Cells(7).Value = gPPrice ' ဝယ်ဈေး
'    '            FrmConversionItem.DGVStock.Rows(i).Cells(8).Value = ChangeNumber(.Item("pQty").ToString) * gPPrice

'    '            FrmConversionItem.DGVStock.Rows(i).Cells(9).Value = .Item("pQty").ToString 'ဝယ်ဈေး aMOUNT
'    '            FrmConversionItem.DGVStock.Rows(i).Cells(10).Value = .Item("pUName").ToString

'    '            SAmt += .Item("Total")
'    '            PAmt += ChangeNumber(.Item("pQty").ToString) * gPPrice
'    '        End With
'    '    Next
'    '    FrmConversionItem.DGVStock.DefaultCellStyle.WrapMode = DataGridViewTriState.True
'    '    FrmConversionItem.DGVStock.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
'    '    FrmConversionItem.txtQty.Text = "1"
'    '    FrmConversionItem.txtSalePrice.Text = Tp(SAmt)
'    '    FrmConversionItem.txtPurchasePrice.Text = Tp(PAmt)
'    '    FrmConversionItem.txtAmt.Text = Tp(SAmt)
'    '    FrmConversionItem.ShowDialog()

'    'End Sub

'    Private Sub txtQty_MouseClick(sender As Object, e As MouseEventArgs) Handles txtQty.MouseClick
'        SaledUnitQty = ChangeNumber(txtQty.Text)
'        FrmSetSaleQty.ShowDialog()
'        txtQty.Text = SaledUnitQty
'        lbl1Unit.Text = SaledUnitName
'    End Sub
'    Private Sub txtPrice_MouseClick(sender As Object, e As MouseEventArgs) ' Handles txtPrice.MouseClick
'        With FrmSetSaleNumPad
'            .txtQty.Text = tx_Price.Text
'            .ShowDialog()
'            tx_Price.Text = ChangeNumber(.txtQty.Text)
'        End With
'    End Sub

'    Private Sub ToolStripMenuItem11_Click_1(sender As Object, e As EventArgs) Handles ToolStripMenuItem11.Click
'        Action_Sale(Keys.F12)
'    End Sub

'    Private Sub ToolStripMenuItem12_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem12.Click
'        FrmSetServices.DGV_SubSrv.Rows.Clear()
'        FrmSetServices.ShowDialog()
'    End Sub

'    Private Sub ToolStripMenuItem13_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem13.Click
'        Using frm As New FrmServiceReceiptListV2()
'            frm.ShowDialog(Me)
'        End Using
'    End Sub

'    Private Sub txtItDiscount_MouseClick(sender As Object, e As MouseEventArgs) Handles txtItDiscount.MouseClick
'        With FrmSetSaleNumPad
'            .txtQty.Text = txtItDiscount.Text
'            .ShowDialog()
'            txtItDiscount.Text = ChangeNumber(.txtQty.Text)
'        End With
'    End Sub

'    Private Sub lblAdd_Click(sender As Object, e As EventArgs) Handles lblAdd.Click
'        If txtBcodeEnt.Text = "" Then
'            With FrmNoData
'                .data_ = "Barcode ထည့်ပြီး Enter နိပ်ပါ။"
'                .ShowDialog()
'            End With
'            'MsgBox("Barcode ထည့်ပြီး Enter နိပ်ပါ။")
'            txtBarCode.Focus()
'            Exit Sub
'        End If
'        SaledUnitQty = ChangeNumber(txtQty.Text)
'        If txtBcodeEnt.Text <> "" And txtBcodeEnt.Text <> "" Then AddToSell()
'    End Sub
'End Class




