Imports System.IO
Imports System.Net
Imports System.Text
Imports Newtonsoft.Json.Linq

Public Class SaleReturnV2VoucherInfo
    Public Property SaleId As Long
    Public Property SaleNo As String
    Public Property SaleDate As DateTime
    Public Property StoreName As String
    Public Property CustomerId As Integer?
    Public Property GrandTotal As Decimal
    Public Property PaidTotal As Decimal
    Public Property CreditTotal As Decimal
    Public Property SaleType As String
    Public Property DeliveryReceivableTotal As Decimal
    Public Property DeliveryAID As Integer?
    Public Property DeliveryNameSnapshot As String
    Public Property ReturnedCashBankRefundTotal As Decimal
    Public Property ReturnedCreditAdjustedTotal As Decimal
    Public Property ReturnedDeliveryReceivableAdjustedTotal As Decimal
    Public Property RemainingPaidRefundable As Decimal
    Public Property RemainingCreditAdjustable As Decimal
    Public Property RemainingDeliveryReceivableAdjustable As Decimal
    Public Property DeliveryReceivableLedgerReady As Boolean
    Public Property CanReturn As Boolean
    Public Property ReturnBlockReason As String
    Public Property Lines As New List(Of SaleReturnV2LineInfo)
End Class

Public Class SaleReturnV2LineInfo
    Public Property SaleLineId As Long
    Public Property LineNumber As Integer
    Public Property LegacyStockAID As Integer?
    Public Property Barcode As String
    Public Property StockName As String
    Public Property SaleUnit As String

    Public Property OriginalQuantity As Decimal
    Public Property UnitFactorToBase As Decimal
    Public Property BaseUnit As String
    Public Property OriginalBaseQuantity As Decimal

    Public Property ReturnedQuantity As Decimal
    Public Property ReturnedBaseQuantity As Decimal
    Public Property RemainingQuantity As Decimal
    Public Property RemainingBaseQuantity As Decimal

    Public Property UnitPrice As Decimal
    Public Property NetAmount As Decimal
    Public Property COGS As Decimal?
    Public Property GrossProfit As Decimal?

    Public Property IsFOC As Boolean
    Public Property IsNoStock As Boolean
    Public Property ExpiryDate As DateTime?
    Public Property IMEI As String
    Public Property TrackingType As String
    Public Property PurchaseLineSerialId As Long?
    Public Property CostStatus As String
    Public Property CanReturnLine As Boolean
    Public Property ReturnBlockReason As String
End Class

Public Class SaleReturnV2PaymentInfo
    Public Property PaymentNo As Integer
    Public Property PaymentMethod As String
    Public Property PaymentAccountId As Integer?
    Public Property AccountName As String
    Public Property Amount As Decimal
    Public Property ReferenceNo As String
End Class

Public Class SaleReturnV2PostInfo
    Public Property Success As Boolean
    Public Property Message As String

    Public Property SaleReturnId As Long
    Public Property ReturnNo As String
    Public Property OriginalSaleId As Long
    Public Property OriginalSaleNo As String
    Public Property Status As String

    Public Property NetReturnAmount As Decimal
    Public Property CashBankRefundTotal As Decimal
    Public Property CreditAdjustedTotal As Decimal
    Public Property DeliveryReceivableAdjustedTotal As Decimal
    Public Property COGSReversed As Decimal
    Public Property GrossProfitReversed As Decimal
    Public Property AlreadyPosted As Boolean
End Class

Public Class SaleReturnV2PaymentAccountInfo
    Public Property PaymentAccountId As Integer
    Public Property AccountName As String
    Public Property AccountType As String
End Class

Public Module SaleReturnV2Client

    Public CurrentVoucher As SaleReturnV2VoucherInfo = Nothing

    Public Function GetVoucher(
        ByVal saleNo As String,
        Optional ByVal storeName As String = Nothing
    ) As SaleReturnV2VoucherInfo

        If Not Intr_Condi Then
            Throw New InvalidOperationException(
                "Sale Return V2 ကို ONLINE mode ဖြင့်သာ အသုံးပြုနိုင်ပါသည်.")
        End If

        If String.IsNullOrWhiteSpace(saleNo) Then
            Throw New InvalidOperationException("SaleNo is required.")
        End If

        Dim url As String =
            HttpPrefix.TrimEnd("/"c) &
            "/api/v2/sale-returns/" &
            Uri.EscapeDataString(DbName) &
            "/voucher?tenantKey=" &
            WebUtility.UrlEncode(RegKey) &
            "&saleNo=" &
            WebUtility.UrlEncode(saleNo.Trim())

        If Not String.IsNullOrWhiteSpace(storeName) Then
            url &= "&storeName=" & WebUtility.UrlEncode(storeName.Trim())
        End If

        Dim root As JObject = SendJson("GET", url, Nothing)
        Dim header As JObject = TryCast(root("header"), JObject)

        If header Is Nothing Then
            Throw New InvalidOperationException(
                "Sale Return V2 header response မရရှိပါ.")
        End If

        'Mixed Return Step 2.4 requires these live API fields.
        'Fail closed if the IIS/live API is still running the older build;
        'otherwise missing fields are parsed as zero and can produce an
        'incorrect CASH/BANK-only payload after a previous partial return.
        Dim requiredFinanceFields() As String = {
            "returnedCashBankRefundTotal",
            "returnedCreditAdjustedTotal",
            "remainingPaidRefundable",
            "remainingCreditAdjustable",
            "saleType",
            "deliveryReceivableTotal",
            "returnedDeliveryReceivableAdjustedTotal",
            "remainingDeliveryReceivableAdjustable",
            "deliveryReceivableLedgerReady"
        }

        For Each fieldName As String In requiredFinanceFields
            If FindJsonToken(header, fieldName) Is Nothing Then
                Throw New InvalidOperationException(
                    "Live Sale Return V2 API သည် Delivery/COD Phase 3A build မဟုတ်သေးပါ။" & vbCrLf &
                    "API ကို Build သာမက IIS/Server သို့ Publish/Deploy လုပ်ပါ။" & vbCrLf &
                    "Missing response field: " & fieldName)
            End If
        Next

        Dim result As New SaleReturnV2VoucherInfo With {
            .SaleId = ReadLong(header, "saleId"),
            .SaleNo = ReadString(header, "saleNo"),
            .SaleDate = ReadDate(header, "saleDate"),
            .StoreName = ReadString(header, "storeName"),
            .CustomerId = ReadNullableInteger(header, "customerId"),
            .GrandTotal = ReadDecimal(header, "grandTotal"),
            .PaidTotal = ReadDecimal(header, "paidTotal"),
            .CreditTotal = ReadDecimal(header, "creditTotal"),
            .SaleType = ReadString(header, "saleType").Trim().ToUpperInvariant(),
            .DeliveryReceivableTotal = ReadDecimal(header, "deliveryReceivableTotal"),
            .DeliveryAID = ReadNullableInteger(header, "deliveryAID"),
            .DeliveryNameSnapshot = ReadString(header, "deliveryNameSnapshot"),
            .ReturnedCashBankRefundTotal = ReadDecimal(header, "returnedCashBankRefundTotal"),
            .ReturnedCreditAdjustedTotal = ReadDecimal(header, "returnedCreditAdjustedTotal"),
            .ReturnedDeliveryReceivableAdjustedTotal = ReadDecimal(header, "returnedDeliveryReceivableAdjustedTotal"),
            .RemainingPaidRefundable = ReadDecimal(header, "remainingPaidRefundable"),
            .RemainingCreditAdjustable = ReadDecimal(header, "remainingCreditAdjustable"),
            .RemainingDeliveryReceivableAdjustable = ReadDecimal(header, "remainingDeliveryReceivableAdjustable"),
            .DeliveryReceivableLedgerReady = ReadBoolean(header, "deliveryReceivableLedgerReady"),
            .CanReturn = ReadBoolean(header, "canReturn"),
            .ReturnBlockReason = ReadString(header, "returnBlockReason")
        }

        Dim lines As JArray = TryCast(root("lines"), JArray)

        If lines IsNot Nothing Then
            For Each token As JToken In lines
                Dim item As JObject = TryCast(token, JObject)
                If item Is Nothing Then Continue For

                result.Lines.Add(New SaleReturnV2LineInfo With {
                    .SaleLineId = ReadLong(item, "saleLineId"),
                    .LineNumber = ReadInteger(item, "lineNumber"),
                    .LegacyStockAID = ReadNullableInteger(item, "legacyStockAID"),
                    .Barcode = ReadString(item, "barcode"),
                    .StockName = ReadString(item, "stockName"),
                    .SaleUnit = ReadString(item, "saleUnit"),
                    .OriginalQuantity = ReadDecimal(item, "originalQuantity"),
                    .UnitFactorToBase = ReadDecimal(item, "unitFactorToBase"),
                    .BaseUnit = ReadString(item, "baseUnit"),
                    .OriginalBaseQuantity = ReadDecimal(item, "originalBaseQuantity"),
                    .ReturnedQuantity = ReadDecimal(item, "returnedQuantity"),
                    .ReturnedBaseQuantity = ReadDecimal(item, "returnedBaseQuantity"),
                    .RemainingQuantity = ReadDecimal(item, "remainingQuantity"),
                    .RemainingBaseQuantity = ReadDecimal(item, "remainingBaseQuantity"),
                    .UnitPrice = ReadDecimal(item, "unitPrice"),
                    .NetAmount = ReadDecimal(item, "netAmount"),
                    .COGS = ReadNullableDecimal(item, "cogs"),
                    .GrossProfit = ReadNullableDecimal(item, "grossProfit"),
                    .IsFOC = ReadBoolean(item, "isFOC"),
                    .IsNoStock = ReadBoolean(item, "isNoStock"),
                    .ExpiryDate = ReadNullableDate(item, "expiryDate"),
                    .IMEI = ReadString(item, "imei"),
                    .TrackingType = ReadString(item, "trackingType"),
                    .PurchaseLineSerialId = ReadNullableLong(item, "purchaseLineSerialId"),
                    .CostStatus = ReadString(item, "costStatus"),
                    .CanReturnLine = ReadBoolean(item, "canReturnLine"),
                    .ReturnBlockReason = ReadString(item, "returnBlockReason")
                })
            Next
        End If

        CurrentVoucher = result
        Return result
    End Function

    Public Function PostReturn(
        ByVal returnNo As String,
        ByVal clientRequestId As Guid,
        ByVal originalSaleId As Long,
        ByVal remark As String,
        ByVal lines As List(Of SaleReturnV2LineInfo),
        ByVal quantities As Dictionary(Of Long, Decimal),
        ByVal payments As List(Of SaleReturnV2PaymentInfo)
    ) As SaleReturnV2PostInfo

        If Not Intr_Condi Then
            Return New SaleReturnV2PostInfo With {
                .Success = False,
                .Message = "Sale Return V2 ကို ONLINE mode ဖြင့်သာ အသုံးပြုနိုင်ပါသည်."
            }
        End If

        If originalSaleId <= 0 Then
            Return New SaleReturnV2PostInfo With {
                .Success = False,
                .Message = "OriginalSaleId is required."
            }
        End If

        If clientRequestId = Guid.Empty Then
            Return New SaleReturnV2PostInfo With {
                .Success = False,
                .Message = "ClientRequestId is required."
            }
        End If

        Dim requestBody As New JObject()
        requestBody("tenantKey") = RegKey
        requestBody("returnNo") = returnNo
        requestBody("clientRequestId") = clientRequestId.ToString()
        requestBody("originalSaleId") = originalSaleId
        requestBody("returnDate") = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss")
        requestBody("remark") = If(remark, "").Trim()
        requestBody("createdBy") = RegAcNo
        requestBody("device") = "Pc"

        Dim lineArray As New JArray()
        Dim lineNo As Integer = 0

        For Each line As SaleReturnV2LineInfo In lines
            If Not quantities.ContainsKey(line.SaleLineId) Then Continue For

            Dim qty As Decimal = quantities(line.SaleLineId)
            If qty <= 0D Then Continue For

            lineNo += 1

            Dim row As New JObject()
            row("returnLineNumber") = lineNo
            row("originalSaleLineId") = line.SaleLineId
            row("quantity") = Math.Round(qty, 6)
            lineArray.Add(row)
        Next

        If lineArray.Count = 0 Then
            Return New SaleReturnV2PostInfo With {
                .Success = False,
                .Message = "Refund လုပ်ရန် Item Quantity မရှိပါ."
            }
        End If

        requestBody("lines") = lineArray

        Dim paymentArray As New JArray()

        Dim isCOD As Boolean =
            CurrentVoucher IsNot Nothing AndAlso
            CurrentVoucher.SaleId = originalSaleId AndAlso
            String.Equals(CurrentVoucher.SaleType, "COD", StringComparison.OrdinalIgnoreCase)

        If payments Is Nothing Then
            payments = New List(Of SaleReturnV2PaymentInfo)()
        End If

        'COD Return never creates CASH/BANK/CREDIT refund rows.
        'The SQL procedure reverses the Delivery Service receivable automatically.
        If isCOD Then
            payments.Clear()
        End If

        For Each payment As SaleReturnV2PaymentInfo In payments
            Dim p As New JObject()
            p("paymentNo") = payment.PaymentNo
            p("paymentMethod") = If(payment.PaymentMethod, "").Trim().ToUpperInvariant()

            If payment.PaymentAccountId.HasValue Then
                p("paymentAccountId") = payment.PaymentAccountId.Value
            Else
                p("paymentAccountId") = JValue.CreateNull()
            End If

            If String.IsNullOrWhiteSpace(payment.AccountName) Then
                p("accountName") = JValue.CreateNull()
            Else
                p("accountName") = payment.AccountName.Trim()
            End If

            p("amount") = Math.Round(payment.Amount, 4)

            If String.IsNullOrWhiteSpace(payment.ReferenceNo) Then
                p("referenceNo") = JValue.CreateNull()
            Else
                p("referenceNo") = payment.ReferenceNo.Trim()
            End If

            paymentArray.Add(p)
        Next

        requestBody("payments") = paymentArray

        Dim url As String =
            HttpPrefix.TrimEnd("/"c) &
            "/api/v2/sale-returns/" &
            Uri.EscapeDataString(DbName)

        Try
            Dim root As JObject =
                SendJson("POST", url, requestBody.ToString())

            Return New SaleReturnV2PostInfo With {
                .Success = True,
                .Message = "",
                .SaleReturnId = ReadLong(root, "saleReturnId"),
                .ReturnNo = ReadString(root, "returnNo"),
                .OriginalSaleId = ReadLong(root, "originalSaleId"),
                .OriginalSaleNo = ReadString(root, "originalSaleNo"),
                .Status = ReadString(root, "status"),
                .NetReturnAmount = ReadDecimal(root, "netReturnAmount"),
                .CashBankRefundTotal = ReadDecimal(root, "cashBankRefundTotal"),
                .CreditAdjustedTotal = ReadDecimal(root, "creditAdjustedTotal"),
                .DeliveryReceivableAdjustedTotal = ReadDecimal(root, "deliveryReceivableAdjustedTotal"),
                .COGSReversed = ReadDecimal(root, "cogsReversed"),
                .GrossProfitReversed = ReadDecimal(root, "grossProfitReversed"),
                .AlreadyPosted = ReadBoolean(root, "alreadyPosted")
            }

        Catch ex As Exception
            Return New SaleReturnV2PostInfo With {
                .Success = False,
                .Message = ex.Message
            }
        End Try
    End Function

    Public Function ResolvePaymentAccount(
        ByVal accountType As String,
        ByVal accountName As String
    ) As SaleReturnV2PaymentAccountInfo

        Dim typeName As String =
            If(accountType, "").Trim().ToUpperInvariant()

        Dim name As String =
            If(accountName, "").Trim()

        If typeName <> "CASH" AndAlso typeName <> "BANK" Then
            Throw New InvalidOperationException(
                "Payment Account Type must be CASH or BANK.")
        End If

        If name = "" Then
            Throw New InvalidOperationException(
                "Payment Account Name is required.")
        End If

        Dim source As DataTable = LoadPaymentAccounts()
        Dim found As SaleReturnV2PaymentAccountInfo = Nothing
        Dim count As Integer = 0

        For Each row As DataRow In source.Rows
            Dim rowType As String =
                Convert.ToString(
                    GetValue(row, "accountType")).
                    Trim().
                    ToUpperInvariant()

            Dim rowName As String =
                Convert.ToString(
                    GetValue(row, "accountName")).
                    Trim()

            If rowType = typeName AndAlso
               String.Equals(
                   rowName,
                   name,
                   StringComparison.OrdinalIgnoreCase) Then

                count += 1

                found = New SaleReturnV2PaymentAccountInfo With {
                    .PaymentAccountId =
                        Convert.ToInt32(
                            GetValue(row, "paymentAccountId")),
                    .AccountName = rowName,
                    .AccountType = rowType
                }
            End If
        Next

        If count = 0 OrElse found Is Nothing OrElse
           found.PaymentAccountId <= 0 Then

            Throw New InvalidOperationException(
                typeName & " Account '" & name &
                "' ကို V2 Payment Account တွင်မတွေ့ပါ.")
        End If

        If count > 1 Then
            Throw New InvalidOperationException(
                typeName & " Account '" & name &
                "' အတွက် V2 Payment Account တစ်ခုထက်ပိုနေပါသည်.")
        End If

        Return found
    End Function

    Public Function LoadPaymentAccounts() As DataTable
        Dim url As String =
            HttpPrefix.TrimEnd("/"c) &
            "/api/v2/purchase-finance/accounts/" &
            Uri.EscapeDataString(DbName) &
            "?rKey=" &
            WebUtility.UrlEncode(RegKey) &
            "&storeName=" &
            WebUtility.UrlEncode(LoginStore)

        Dim source As DataTable =
            Api_DtTable_no_Anyc(url)

        If source Is Nothing Then
            Throw New InvalidOperationException(
                "V2 Payment Account များကို API မှ မရရှိပါ.")
        End If

        Return source
    End Function

    Private Function SendJson(
        ByVal method As String,
        ByVal url As String,
        ByVal payload As String
    ) As JObject

        Dim request As HttpWebRequest =
            CType(WebRequest.Create(url), HttpWebRequest)

        request.Method = method
        request.Accept = "application/json"
        request.ContentType = "application/json"
        request.Timeout = 120000
        request.ReadWriteTimeout = 120000
        request.KeepAlive = False

        If method.Equals("POST", StringComparison.OrdinalIgnoreCase) Then
            Dim body() As Byte =
                Encoding.UTF8.GetBytes(If(payload, ""))

            request.ContentLength = body.Length

            Using stream As Stream = request.GetRequestStream()
                stream.Write(body, 0, body.Length)
            End Using
        End If

        Try
            Using response As HttpWebResponse =
                CType(request.GetResponse(), HttpWebResponse)

                Using reader As New StreamReader(response.GetResponseStream())
                    Dim responseBody As String = reader.ReadToEnd()
                    Return JObject.Parse(responseBody)
                End Using
            End Using

        Catch webEx As WebException
            If webEx.Response IsNot Nothing Then
                Dim responseBody As String = ""

                Using response As HttpWebResponse =
                    CType(webEx.Response, HttpWebResponse)

                    Using reader As New StreamReader(response.GetResponseStream())
                        responseBody = reader.ReadToEnd()
                    End Using
                End Using

                Throw New InvalidOperationException(
                    ExtractApiMessage(responseBody, webEx.Message))
            End If

            Throw New InvalidOperationException(
                "Network error. Sale Return result မသေချာပါ။ " &
                "Save ကိုထပ်နှိပ်ပါက ClientRequestId တူတူဖြင့် retry လုပ်ပါမည်။ " &
                webEx.Message)
        End Try
    End Function

    Private Function ExtractApiMessage(
        ByVal responseBody As String,
        ByVal fallback As String
    ) As String

        Try
            Dim obj As JObject = JObject.Parse(responseBody)

            Dim message As String =
                Convert.ToString(obj("message")).Trim()

            If message <> "" Then Return message

            Dim detail As String =
                Convert.ToString(obj("detail")).Trim()

            If detail <> "" Then Return detail

            Dim title As String =
                Convert.ToString(obj("title")).Trim()

            If title <> "" Then Return title

        Catch
        End Try

        Return fallback
    End Function

    Public Function GetValue(
        ByVal row As DataRow,
        ByVal columnName As String
    ) As Object

        For Each column As DataColumn In row.Table.Columns
            If String.Equals(
                column.ColumnName,
                columnName,
                StringComparison.OrdinalIgnoreCase) Then

                Return row(column)
            End If
        Next

        Return DBNull.Value
    End Function

    Private Function FindJsonToken(
        ByVal obj As JObject,
        ByVal name As String
    ) As JToken

        If obj Is Nothing OrElse String.IsNullOrWhiteSpace(name) Then
            Return Nothing
        End If

        For Each prop As JProperty In obj.Properties()
            If String.Equals(
                prop.Name,
                name,
                StringComparison.OrdinalIgnoreCase) Then
                Return prop.Value
            End If
        Next

        Return Nothing
    End Function

    Private Function ReadString(
        ByVal obj As JObject,
        ByVal name As String
    ) As String

        Dim token As JToken = FindJsonToken(obj, name)
        If token Is Nothing OrElse token.Type = JTokenType.Null Then Return ""

        Return Convert.ToString(token)
    End Function

    Private Function ReadLong(
        ByVal obj As JObject,
        ByVal name As String
    ) As Long

        Dim value As Long = 0
        Long.TryParse(ReadString(obj, name), value)
        Return value
    End Function

    Private Function ReadInteger(
        ByVal obj As JObject,
        ByVal name As String
    ) As Integer

        Dim value As Integer = 0
        Integer.TryParse(ReadString(obj, name), value)
        Return value
    End Function

    Private Function ReadNullableInteger(
        ByVal obj As JObject,
        ByVal name As String
    ) As Integer?

        Dim token As JToken = FindJsonToken(obj, name)
        If token Is Nothing OrElse token.Type = JTokenType.Null Then Return Nothing

        Dim value As Integer
        If Integer.TryParse(ReadString(obj, name), value) Then
            Return value
        End If

        Return Nothing
    End Function

    Private Function ReadDecimal(
        ByVal obj As JObject,
        ByVal name As String
    ) As Decimal

        Dim value As Decimal = 0D

        Decimal.TryParse(
            ReadString(obj, name),
            Globalization.NumberStyles.Any,
            Globalization.CultureInfo.InvariantCulture,
            value)

        If value = 0D Then
            Decimal.TryParse(ReadString(obj, name), value)
        End If

        Return value
    End Function

    Private Function ReadNullableDecimal(
        ByVal obj As JObject,
        ByVal name As String
    ) As Decimal?

        Dim token As JToken = FindJsonToken(obj, name)
        If token Is Nothing OrElse token.Type = JTokenType.Null Then Return Nothing

        Return ReadDecimal(obj, name)
    End Function

    Private Function ReadBoolean(
        ByVal obj As JObject,
        ByVal name As String
    ) As Boolean

        Dim value As Boolean = False
        Boolean.TryParse(ReadString(obj, name), value)
        Return value
    End Function

    Private Function ReadNullableLong(
        ByVal obj As JObject,
        ByVal name As String
    ) As Long?
        Dim token As JToken = FindJsonToken(obj, name)
        If token Is Nothing OrElse token.Type = JTokenType.Null Then Return Nothing
        Dim value As Long
        If Long.TryParse(ReadString(obj, name), value) Then Return value
        Return Nothing
    End Function

    Private Function ReadNullableDate(
        ByVal obj As JObject,
        ByVal name As String
    ) As DateTime?
        Dim token As JToken = FindJsonToken(obj, name)
        If token Is Nothing OrElse token.Type = JTokenType.Null Then Return Nothing
        Dim value As DateTime
        If DateTime.TryParse(ReadString(obj, name), value) Then Return value
        Return Nothing
    End Function

    Private Function ReadDate(
        ByVal obj As JObject,
        ByVal name As String
    ) As DateTime

        Dim value As DateTime = DateTime.MinValue
        DateTime.TryParse(ReadString(obj, name), value)
        Return value
    End Function

End Module
