Imports System.Threading.Tasks
Imports Newtonsoft.Json
Imports System.Data
Imports System.Collections.Generic

' Uses the EXISTING Excellent POS API connection flow.
' IMPORTANT:
' - No ApiBaseUrl argument.
' - No hard-coded localhost / production URL.
' - PostJsonToApi() continues to use the application's existing HttpPrefix + DbName routing.
Public Class ServiceReceiptV2ApiClient

    Private Const PostRoute As String = "v2/service-receipts"

    Public Async Function PostReceiptAsync(request As ServiceReceiptV2PostRequest) As Task(Of ServiceReceiptV2PostResponse)
        If request Is Nothing Then Throw New ArgumentNullException(NameOf(request))

        Dim json As String = JsonConvert.SerializeObject(request)

        ' Keep the UI responsive while using the same existing POS API helper
        ' already used by Purchase V2 / Sale modules.
        Dim response As Dictionary(Of String, Object) = Await Task.Run(
            Function()
                Return PostJsonToApi(PostRoute, json)
            End Function)

        If response Is Nothing Then
            Throw New InvalidOperationException("Service Receipt API မှ response မရရှိပါ။")
        End If

        ' Existing helper returns the JSON object as Dictionary(Of String,Object).
        ' Re-serialize it so the strongly typed V2 response model stays consistent.
        Dim responseJson As String = JsonConvert.SerializeObject(response)

        ' If API returned an application error object, surface its message.
        Dim apiError As ServiceReceiptV2ApiError = Nothing
        Try
            apiError = JsonConvert.DeserializeObject(Of ServiceReceiptV2ApiError)(responseJson)
        Catch
        End Try

        If apiError IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(apiError.Code) Then
            Dim msg As String = If(String.IsNullOrWhiteSpace(apiError.Message), apiError.Code, apiError.Message)
            If apiError.SqlNumber.HasValue Then msg &= " (SQL " & apiError.SqlNumber.Value.ToString() & ")"
            Throw New ServiceReceiptV2ApiException(0, msg, responseJson)
        End If

        Dim result As ServiceReceiptV2PostResponse =
            JsonConvert.DeserializeObject(Of ServiceReceiptV2PostResponse)(responseJson)

        If result Is Nothing OrElse result.ServiceReceiptId <= 0 Then
            Throw New InvalidOperationException("Service Receipt API response မမှန်ပါ။ " & responseJson)
        End If

        Return result
    End Function

    ' Phase 2: list/search uses the existing POS GET helper + HttpPrefix/DbName routing.
    Public Async Function GetListAsync(Optional find As String = "",
                                       Optional serviceStatus As String = "",
                                       Optional financialStatus As String = "") As Task(Of List(Of ServiceReceiptV2ListRow))

        'Dim url As String = HttpPrefix & "/api/v2/service-receipts/" & DbName &
        '    "?tenantKey=" & System.Net.WebUtility.UrlEncode(RegKey) &
        '    "&storeName=" & System.Net.WebUtility.UrlEncode(LoginStore)

        Dim url As String =
    HttpPrefix & "/api/v2/service-receipts/" & DbName &
    "?rKey=" & System.Net.WebUtility.UrlEncode(RegKey) &
    "&storeName=" & System.Net.WebUtility.UrlEncode(LoginStore)

        If Not String.IsNullOrWhiteSpace(find) Then
            url &= "&find=" & System.Net.WebUtility.UrlEncode(find.Trim())
        End If

        If Not String.IsNullOrWhiteSpace(serviceStatus) Then
            url &= "&serviceStatus=" & System.Net.WebUtility.UrlEncode(serviceStatus.Trim().ToUpperInvariant())
        End If

        If Not String.IsNullOrWhiteSpace(financialStatus) Then
            url &= "&financialStatus=" & System.Net.WebUtility.UrlEncode(financialStatus.Trim().ToUpperInvariant())
        End If

        Dim dt As DataTable = Await Task.Run(Function() Api_DtTable_no_Anyc(url))
        Dim result As New List(Of ServiceReceiptV2ListRow)()

        If dt Is Nothing Then Return result

        For Each row As DataRow In dt.Rows
            result.Add(New ServiceReceiptV2ListRow With {
                .ServiceReceiptId = ReadLong(row, "serviceReceiptId"),
                .ReceiptNo = ReadString(row, "receiptNo"),
                .ReceiptDate = ReadDate(row, "receiptDate"),
                .StoreName = ReadString(row, "storeName"),
                .CustomerId = ReadNullableInt(row, "customerId"),
                .CustomerNameSnapshot = ReadString(row, "customerNameSnapshot"),
                .CustomerPhoneSnapshot = ReadString(row, "customerPhoneSnapshot"),
                .ServiceStatus = ReadString(row, "serviceStatus"),
                .FinancialStatus = ReadString(row, "financialStatus"),
                .ExpectedDate = ReadNullableDate(row, "expectedDate"),
                .CompletedDate = ReadNullableDate(row, "completedDate"),
                .DeliveredDate = ReadNullableDate(row, "deliveredDate"),
                .ReceivedBy = ReadString(row, "receivedBy"),
                .AssignedStaff = ReadString(row, "assignedStaff"),
                .DeliveredBy = ReadString(row, "deliveredBy"),
                .Remark = ReadString(row, "remark"),
                .ItemCount = ReadInt(row, "itemCount"),
                .ItemSummary = ReadString(row, "itemSummary"),
                .LinkedSaleCount = ReadInt(row, "linkedSaleCount"),
                .LatestSaleNo = ReadString(row, "latestSaleNo")
            })
        Next

        Return result
    End Function
    Public Async Function ChangeStatusAsync(serviceReceiptId As Long, newStatus As String, changedBy As String, Optional remark As String = "") As Task(Of ServiceReceiptV2StatusResponse)

        If serviceReceiptId <= 0 Then
            Throw New ArgumentException("ServiceReceiptId မမှန်ပါ။")
        End If

        newStatus = If(newStatus, "").Trim().ToUpperInvariant()
        changedBy = If(changedBy, "").Trim()

        Dim allowed = New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {
        "RECEIVED",
        "IN_SERVICE",
        "WAITING_PART",
        "READY",
        "DELIVERED",
        "CANCELLED",
        "UNREPAIRABLE"
    }

        If Not allowed.Contains(newStatus) Then
            Throw New InvalidOperationException(
            "Invalid ServiceStatus: " & newStatus
        )
        End If

        Dim request As New ServiceReceiptV2ChangeStatusRequest With {
        .TenantKey = RegKey,
        .NewStatus = newStatus,
        .ChangedBy = changedBy,
        .Remark = remark
    }

        Dim json As String =
        JsonConvert.SerializeObject(request)

        ' IMPORTANT:
        ' Status route မှာ DB name က ReceiptId မတိုင်ခင်လာရမယ်
        Dim url As String =
        HttpPrefix &
        "/api/v2/service-receipts/" &
        DbName &
        "/" &
        serviceReceiptId.ToString() &
        "/status"

        Using client As New Net.Http.HttpClient()

            Using content As New Net.Http.StringContent(
            json,
            System.Text.Encoding.UTF8,
            "application/json"
        )

                Dim response =
                Await client.PostAsync(url, content)

                Dim responseJson As String =
                Await response.Content.ReadAsStringAsync()

                If Not response.IsSuccessStatusCode Then
                    Throw New InvalidOperationException(
                    "Service Receipt Status API Error (" &
                    CInt(response.StatusCode).ToString() &
                    ")" &
                    Environment.NewLine &
                    responseJson
                )
                End If

                Dim result = JsonConvert.DeserializeObject(Of ServiceReceiptV2StatusResponse)(responseJson)

                If result Is Nothing OrElse
               result.ServiceReceiptId <= 0 Then
                    Throw New InvalidOperationException("Service Receipt Status API response မမှန်ပါ။ " & responseJson)
                End If

                Return result

            End Using
        End Using

    End Function
    'Public Async Function ChangeStatusAsync(serviceReceiptId As Long,
    '                                        newStatus As String,
    '                                        changedBy As String,
    '                                        Optional remark As String = "") As Task(Of ServiceReceiptV2StatusResponse)

    '    If serviceReceiptId <= 0 Then Throw New ArgumentException("ServiceReceiptId မမှန်ပါ။")
    '    newStatus = If(newStatus, "").Trim().ToUpperInvariant()
    '    changedBy = If(changedBy, "").Trim()

    '    Dim allowed = New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {
    '        "RECEIVED", "IN_SERVICE", "WAITING_PART", "READY",
    '        "DELIVERED", "CANCELLED", "UNREPAIRABLE"
    '    }

    '    If Not allowed.Contains(newStatus) Then
    '        Throw New InvalidOperationException("Invalid ServiceStatus: " & newStatus)
    '    End If

    '    Dim request As New ServiceReceiptV2ChangeStatusRequest With {
    '        .TenantKey = RegKey,
    '        .newStatus = newStatus,
    '        .changedBy = changedBy,
    '        .remark = remark
    '    }

    '    Dim json As String = JsonConvert.SerializeObject(request)
    '    Dim route As String = "v2/service-receipts/" & serviceReceiptId.ToString() & "/status"

    '    Dim response As Dictionary(Of String, Object) = Await Task.Run(
    '        Function()
    '            Return PostJsonToApi(route, json)
    '        End Function)

    '    If response Is Nothing Then
    '        Throw New InvalidOperationException("Service Receipt Status API မှ response မရရှိပါ။")
    '    End If

    '    Dim responseJson As String = JsonConvert.SerializeObject(response)

    '    Dim apiError As ServiceReceiptV2ApiError = Nothing
    '    Try
    '        apiError = JsonConvert.DeserializeObject(Of ServiceReceiptV2ApiError)(responseJson)
    '    Catch
    '    End Try

    '    If apiError IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(apiError.Code) Then
    '        Dim msg As String = If(String.IsNullOrWhiteSpace(apiError.Message), apiError.Code, apiError.Message)
    '        If apiError.SqlNumber.HasValue Then msg &= " (SQL " & apiError.SqlNumber.Value.ToString() & ")"
    '        Throw New ServiceReceiptV2ApiException(0, msg, responseJson)
    '    End If

    '    Dim result = JsonConvert.DeserializeObject(Of ServiceReceiptV2StatusResponse)(responseJson)
    '    If result Is Nothing OrElse result.ServiceReceiptId <= 0 Then
    '        Throw New InvalidOperationException("Service Receipt Status API response မမှန်ပါ။ " & responseJson)
    '    End If

    '    Return result
    'End Function

    Private Shared Function FindColumn(row As DataRow, name As String) As DataColumn
        For Each c As DataColumn In row.Table.Columns
            If String.Equals(c.ColumnName, name, StringComparison.OrdinalIgnoreCase) Then Return c
        Next
        Return Nothing
    End Function

    Private Shared Function ReadObject(row As DataRow, name As String) As Object
        Dim c = FindColumn(row, name)
        If c Is Nothing Then Return DBNull.Value
        Return row(c)
    End Function

    Private Shared Function ReadString(row As DataRow, name As String) As String
        Dim v = ReadObject(row, name)
        If v Is Nothing OrElse v Is DBNull.Value Then Return ""
        Return Convert.ToString(v)
    End Function

    Private Shared Function ReadLong(row As DataRow, name As String) As Long
        Dim v = ReadObject(row, name)
        If v Is Nothing OrElse v Is DBNull.Value Then Return 0
        Return Convert.ToInt64(v)
    End Function

    Private Shared Function ReadInt(row As DataRow, name As String) As Integer
        Dim v = ReadObject(row, name)
        If v Is Nothing OrElse v Is DBNull.Value Then Return 0
        Return Convert.ToInt32(v)
    End Function

    Private Shared Function ReadNullableInt(row As DataRow, name As String) As Integer?
        Dim v = ReadObject(row, name)
        If v Is Nothing OrElse v Is DBNull.Value OrElse String.IsNullOrWhiteSpace(Convert.ToString(v)) Then Return Nothing
        Return Convert.ToInt32(v)
    End Function

    Private Shared Function ReadDate(row As DataRow, name As String) As DateTime
        Dim v = ReadObject(row, name)
        If v Is Nothing OrElse v Is DBNull.Value Then Return DateTime.MinValue
        Return Convert.ToDateTime(v)
    End Function

    Private Shared Function ReadNullableDate(row As DataRow, name As String) As DateTime?
        Dim v = ReadObject(row, name)
        If v Is Nothing OrElse v Is DBNull.Value OrElse String.IsNullOrWhiteSpace(Convert.ToString(v)) Then Return Nothing
        Return Convert.ToDateTime(v)
    End Function

End Class

Public Class ServiceReceiptV2ApiException
    Inherits Exception

    Public ReadOnly Property HttpStatusCode As Integer
    Public ReadOnly Property ResponseBody As String

    Public Sub New(httpStatusCode As Integer, message As String, responseBody As String)
        MyBase.New(message)
        Me.HttpStatusCode = httpStatusCode
        Me.ResponseBody = responseBody
    End Sub
End Class
