Imports System.IO
Imports System.Net
Imports System.Text
Imports Newtonsoft.Json.Linq

Public Module SaleV2ApiClient

    Public Function PostSale(ByVal requestPayload As JObject) As SaleV2SubmitResult

        If requestPayload Is Nothing Then
            Throw New ArgumentNullException(NameOf(requestPayload))
        End If
        Dim url As String = HttpPrefix.TrimEnd("/"c) & "/api/v2/sales/" & Uri.EscapeDataString(DbName)
        Dim json As String = requestPayload.ToString(Newtonsoft.Json.Formatting.None)

        Debug.WriteLine("POS SALE POST => " & "URL=[" & url & "] | " & "ClientRequestId=[" &
        Convert.ToString(requestPayload("clientRequestId")) & "]")

        Debug.WriteLine("===== SALE V2 HTTP BODY =====")
        Debug.WriteLine(json)
        Debug.WriteLine("===== END SALE V2 HTTP BODY =====")

        Dim req As HttpWebRequest =
        DirectCast(
            WebRequest.Create(url),
            HttpWebRequest)

        req.Method = "POST"
        req.ContentType = "application/json; charset=utf-8"
        req.Accept = "application/json"
        req.Timeout = 30000
        req.ReadWriteTimeout = 30000
        req.KeepAlive = True

        Dim data As Byte() =
        Encoding.UTF8.GetBytes(json)

        req.ContentLength = data.Length

        Try

            Using stream As Stream = req.GetRequestStream()
                stream.Write(data, 0, data.Length)
            End Using

            Using response As HttpWebResponse =
            DirectCast(req.GetResponse(), HttpWebResponse)

                Dim body As String =
                ReadResponseBody(response)

                If CInt(response.StatusCode) >= 200 AndAlso
               CInt(response.StatusCode) <= 299 Then

                    Return ParseSuccess(
                    body,
                    CInt(response.StatusCode))
                End If

                Return New SaleV2SubmitResult With {
                .State = SaleV2SubmitState.BusinessError,
                .HttpStatus = CInt(response.StatusCode),
                .Message = ExtractErrorMessage(body),
                .ResponseBody = body
            }

            End Using

        Catch ex As WebException

            Dim httpResponse As HttpWebResponse =
            TryCast(ex.Response, HttpWebResponse)

            If httpResponse IsNot Nothing Then

                Dim body As String = ""

                Using responseStream As Stream =
                httpResponse.GetResponseStream()

                    If responseStream IsNot Nothing Then
                        Using reader As New StreamReader(responseStream)
                            body = reader.ReadToEnd()
                        End Using
                    End If

                End Using

                Debug.WriteLine(
                "SALE V2 HTTP ERROR => " &
                "Status=" &
                CInt(httpResponse.StatusCode).ToString() &
                ", Body=" & body)

                Return New SaleV2SubmitResult With {
                .State = SaleV2SubmitState.BusinessError,
                .HttpStatus = CInt(httpResponse.StatusCode),
                .Message = body,
                .ResponseBody = body
            }

            End If

            Return New SaleV2SubmitResult With {
            .State = SaleV2SubmitState.NetworkFailure,
            .HttpStatus = 0,
            .Message = ex.Message,
            .ResponseBody = ""
        }

        Catch ex As Exception

            Return New SaleV2SubmitResult With {
            .State = SaleV2SubmitState.NetworkFailure,
            .HttpStatus = 0,
            .Message = ex.Message,
            .ResponseBody = ""
        }

        End Try

    End Function



    'Catch ex As WebException

    '    'IMPORTANT:
    '    'Server returned HTTP 400/409/500/etc.
    '    'This is NOT a network-loss fallback case.
    '    If ex.Response IsNot Nothing Then
    '        Dim httpResponse As HttpWebResponse =
    '            TryCast(ex.Response, HttpWebResponse)

    '        Dim body As String = ""

    '        Try
    '            If httpResponse IsNot Nothing Then
    '                body = ReadResponseBody(httpResponse)
    '            End If
    '        Catch
    '        End Try

    '        Return New SaleV2SubmitResult With {
    '            .State = SaleV2SubmitState.BusinessError,
    '            .HttpStatus =
    '                If(httpResponse Is Nothing,
    '                   0,
    '                   CInt(httpResponse.StatusCode)),
    '            .Message =
    '                If(String.IsNullOrWhiteSpace(body),
    '                   ex.Message,
    '                   ExtractErrorMessage(body)),
    '            .ResponseBody = body
    '        }
    '    End If

    '    'No HTTP response at all.
    '    If IsNetworkFailure(ex) Then
    '        Return New SaleV2SubmitResult With {
    '            .State = SaleV2SubmitState.NetworkFailure,
    '            .HttpStatus = 0,
    '            .Message = ex.Message,
    '            .ResponseBody = ""
    '        }
    '    End If

    '    Return New SaleV2SubmitResult With {
    '        .State = SaleV2SubmitState.BusinessError,
    '        .HttpStatus = 0,
    '        .Message = ex.Message,
    '        .ResponseBody = ""
    '    }

    'Catch ex As IOException
    '    Return New SaleV2SubmitResult With {
    '        .State = SaleV2SubmitState.NetworkFailure,
    '        .HttpStatus = 0,
    '        .Message = ex.Message,
    '        .ResponseBody = ""
    '    }

    'Catch ex As System.Net.Sockets.SocketException
    '    Return New SaleV2SubmitResult With {
    '        .State = SaleV2SubmitState.NetworkFailure,
    '        .HttpStatus = 0,
    '        .Message = ex.Message,
    '        .ResponseBody = ""
    '    }
    'End Try


    Private Function IsNetworkFailure(
        ByVal ex As WebException
    ) As Boolean

        Select Case ex.Status
            Case WebExceptionStatus.Timeout,
                 WebExceptionStatus.ConnectFailure,
                 WebExceptionStatus.NameResolutionFailure,
                 WebExceptionStatus.ProxyNameResolutionFailure,
                 WebExceptionStatus.ConnectionClosed,
                 WebExceptionStatus.ReceiveFailure,
                 WebExceptionStatus.SendFailure

                Return True

            Case Else
                Return False
        End Select
    End Function

    Private Function ReadResponseBody(
        ByVal response As HttpWebResponse
    ) As String

        If response Is Nothing OrElse
           response.GetResponseStream() Is Nothing Then
            Return ""
        End If

        Using sr As New StreamReader(
            response.GetResponseStream(),
            Encoding.UTF8)

            Return sr.ReadToEnd()
        End Using
    End Function

    Private Function ParseSuccess(
        ByVal body As String,
        ByVal statusCode As Integer
    ) As SaleV2SubmitResult

        Dim result As New SaleV2SubmitResult With {
            .State = SaleV2SubmitState.Success,
            .HttpStatus = statusCode,
            .ResponseBody = body
        }

        If String.IsNullOrWhiteSpace(body) Then
            result.Message = "Sale saved."
            Return result
        End If

        Try
            Dim j As JObject = JObject.Parse(body)

            result.SaleId =
                If(j("saleId") Is Nothing,
                   0L,
                   j.Value(Of Long)("saleId"))

            result.SaleNo =
                If(j("saleNo") Is Nothing,
                   "",
                   j.Value(Of String)("saleNo"))

            result.AlreadyPosted =
                If(j("alreadyPosted") Is Nothing,
                   False,
                   j.Value(Of Boolean)("alreadyPosted"))

            result.Message =
                If(result.AlreadyPosted,
                   "Sale already posted.",
                   "Sale saved.")

        Catch
            result.Message = "Sale saved."
        End Try

        Return result
    End Function

    Private Function ExtractErrorMessage(
        ByVal body As String
    ) As String

        If String.IsNullOrWhiteSpace(body) Then
            Return "Sale API error."
        End If

        Try
            Dim j As JObject = JObject.Parse(body)

            Dim message As String =
                Convert.ToString(j("message"))

            If Not String.IsNullOrWhiteSpace(message) Then
                Return message
            End If

            message = Convert.ToString(j("detail"))

            If Not String.IsNullOrWhiteSpace(message) Then
                Return message
            End If

            message = Convert.ToString(j("title"))

            If Not String.IsNullOrWhiteSpace(message) Then
                Return message
            End If

        Catch
        End Try

        Return body
    End Function

End Module