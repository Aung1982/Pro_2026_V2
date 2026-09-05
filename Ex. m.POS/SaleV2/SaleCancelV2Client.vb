Imports System.IO
Imports System.Net
Imports System.Text
Imports Newtonsoft.Json.Linq

Public Class SaleCancelV2VoucherInfo
    Public Property SaleId As Long
    Public Property SaleNo As String
    Public Property SaleDate As DateTime
    Public Property GrandTotal As Decimal
    Public Property CanCancel As Boolean
    Public Property BlockReason As String
    Public Property PaymentSummary As String
End Class

Public Class SaleCancelV2PostInfo
    Public Property Success As Boolean
    Public Property Message As String

    Public Property SaleCancelId As Long
    Public Property SaleId As Long
    Public Property SaleNo As String

    Public Property ReversedGrandTotal As Decimal
    Public Property ReversedPaidTotal As Decimal
    Public Property ReversedCreditTotal As Decimal
    Public Property ReversedCOGS As Decimal
    Public Property ReversedGrossProfit As Decimal

    Public Property AlreadyCancelled As Boolean
End Class

Public Module SaleCancelV2Client

    Public Function GetVoucher(ByVal saleNo As String) As SaleCancelV2VoucherInfo
        If Not Intr_Condi Then
            Throw New InvalidOperationException(
                "Sale Cancel V2 ကို ONLINE mode ဖြင့်သာ အသုံးပြုနိုင်ပါသည်.")
        End If

        If String.IsNullOrWhiteSpace(saleNo) Then
            Throw New InvalidOperationException("SaleNo is required.")
        End If

        Dim url As String =
            HttpPrefix.TrimEnd("/"c) &
            "/api/v2/sale-cancels/" &
            Uri.EscapeDataString(DbName) &
            "/voucher?tenantKey=" &
            WebUtility.UrlEncode(RegKey) &
            "&saleNo=" &
            WebUtility.UrlEncode(saleNo.Trim())

        Dim root As JObject = SendJson("GET", url, Nothing)

        Dim header As JObject = TryCast(root("header"), JObject)
        If header Is Nothing Then
            Throw New InvalidOperationException(
                "Sale Cancel V2 header response မရရှိပါ.")
        End If

        Dim paymentNames As New List(Of String)()
        Dim payments As JArray = TryCast(root("payments"), JArray)

        If payments IsNot Nothing Then
            For Each token As JToken In payments
                Dim method As String =
                    Convert.ToString(token("paymentMethod")).Trim()

                Dim account As String =
                    Convert.ToString(token("accountName")).Trim()

                If account <> "" Then
                    paymentNames.Add(method & " - " & account)
                ElseIf method <> "" Then
                    paymentNames.Add(method)
                End If
            Next
        End If

        Return New SaleCancelV2VoucherInfo With {
            .SaleId = ReadLong(header, "saleId"),
            .SaleNo = ReadString(header, "saleNo"),
            .SaleDate = ReadDate(header, "saleDate"),
            .GrandTotal = ReadDecimal(header, "grandTotal"),
            .CanCancel = ReadBoolean(header, "canCancel"),
            .BlockReason = ReadString(header, "blockReason"),
            .PaymentSummary = String.Join(" + ", paymentNames)
        }
    End Function

    Public Function PostCancel(
        ByVal saleId As Long,
        ByVal clientRequestId As Guid,
        ByVal reason As String
    ) As SaleCancelV2PostInfo

        If Not Intr_Condi Then
            Return New SaleCancelV2PostInfo With {
                .Success = False,
                .Message = "Sale Cancel V2 ကို ONLINE mode ဖြင့်သာ အသုံးပြုနိုင်ပါသည်."
            }
        End If

        If saleId <= 0 Then
            Return New SaleCancelV2PostInfo With {
                .Success = False,
                .Message = "SaleId is required."
            }
        End If

        If clientRequestId = Guid.Empty Then
            Return New SaleCancelV2PostInfo With {
                .Success = False,
                .Message = "ClientRequestId is required."
            }
        End If

        If String.IsNullOrWhiteSpace(reason) Then
            Return New SaleCancelV2PostInfo With {
                .Success = False,
                .Message = "Cancel reason is required."
            }
        End If

        Dim requestBody As New JObject()
        requestBody("tenantKey") = RegKey
        requestBody("saleId") = saleId
        requestBody("clientRequestId") = clientRequestId.ToString()
        requestBody("cancelDate") =
            DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss")
        requestBody("reason") = reason.Trim()
        requestBody("cancelledBy") = RegAcNo
        requestBody("device") = "Pc"

        Dim url As String =
            HttpPrefix.TrimEnd("/"c) &
            "/api/v2/sale-cancels/" &
            Uri.EscapeDataString(DbName)

        Try
            Dim root As JObject =
                SendJson("POST", url, requestBody.ToString())

            Return New SaleCancelV2PostInfo With {
                .Success = True,
                .Message = "",
                .SaleCancelId = ReadLong(root, "saleCancelId"),
                .SaleId = ReadLong(root, "saleId"),
                .SaleNo = ReadString(root, "saleNo"),
                .ReversedGrandTotal = ReadDecimal(root, "reversedGrandTotal"),
                .ReversedPaidTotal = ReadDecimal(root, "reversedPaidTotal"),
                .ReversedCreditTotal = ReadDecimal(root, "reversedCreditTotal"),
                .ReversedCOGS = ReadDecimal(root, "reversedCOGS"),
                .ReversedGrossProfit = ReadDecimal(root, "reversedGrossProfit"),
                .AlreadyCancelled = ReadBoolean(root, "alreadyCancelled")
            }

        Catch ex As Exception
            Return New SaleCancelV2PostInfo With {
                .Success = False,
                .Message = ex.Message
            }
        End Try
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
                "Network error. Sale Cancel result မသေချာပါ။ " &
                "ဒီ Voucher ကို ထပ် Cancel လုပ်ပါက ClientRequestId တူတူဖြင့် retry လုပ်ပါမည်။ " &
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

    Private Function ReadString(
        ByVal obj As JObject,
        ByVal name As String
    ) As String

        If obj Is Nothing OrElse obj(name) Is Nothing Then Return ""
        Return Convert.ToString(obj(name))
    End Function

    Private Function ReadLong(
        ByVal obj As JObject,
        ByVal name As String
    ) As Long

        Dim value As Long = 0
        Long.TryParse(ReadString(obj, name), value)
        Return value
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

    Private Function ReadBoolean(
        ByVal obj As JObject,
        ByVal name As String
    ) As Boolean

        Dim value As Boolean = False
        Boolean.TryParse(ReadString(obj, name), value)
        Return value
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
