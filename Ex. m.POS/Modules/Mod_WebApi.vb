Imports System.IO
Imports System.Net
Imports System.Net.Http
Imports System.Text
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq
Module Mod_WebApi

    Public Function imgToByteConverter(ByVal inImg As Image) As Byte()
        Dim imgCon As New ImageConverter()
        Return DirectCast(imgCon.ConvertTo(inImg, GetType(Byte())), Byte())
    End Function


    Public Function Api_TrueFalse(ByVal apiUrl As String) As Boolean
        Try
            Using client As New HttpClient()
                client.Timeout = TimeSpan.FromSeconds(10)
                ' 🔹 Send GET request
                Dim response As HttpResponseMessage = client.GetAsync(apiUrl).Result
                ' 🔹 Success check
                If response.IsSuccessStatusCode Then
                    Dim result As String = response.Content.ReadAsStringAsync().Result.Trim()
                    ' 🔹 "true" or "false" string ပြန်လာမယ် => Boolean ပြောင်း
                    If result.ToLower() = "true" Then
                        Return True
                    Else
                        Return False
                    End If
                Else

                    Return False
                End If
            End Using

        Catch ex As Exception
            MsgBox("Internet connection problem, Message: " & ex.Message)
            Return False
        End Try
    End Function


    Public Function GetDataFromApi(ByVal mPosCode As String) As String
        Dim responseText As String = String.Empty
        Try
            ' Create a web request
            Dim request As WebRequest = WebRequest.Create(mPosCode)
            request.Method = "GET"
            request.Timeout = 30000 ' 30 seconds timeout

            ' Get response from server
            Using response As WebResponse = request.GetResponse()
                Using dataStream As Stream = response.GetResponseStream()
                    Using reader As New StreamReader(dataStream)
                        responseText = reader.ReadToEnd()
                    End Using
                End Using
            End Using

        Catch ex As WebException
            ' Handle network errors
            Using stream = ex.Response?.GetResponseStream()
                If stream IsNot Nothing Then
                    Using reader As New StreamReader(stream)
                        responseText = "Internet connection problem, Message: " & reader.ReadToEnd()
                    End Using
                Else
                    responseText = "Internet connection problem, Message: " & ex.Message
                End If
            End Using
        Catch ex As Exception
            ' Handle other errors
            responseText = "Internet connection problem, Message: " & ex.Message
        End Try

        Return responseText
    End Function

    Public Function GetData2valFromApi(ByVal url As String) As String()
        Dim responseText As String = String.Empty
        Dim result() As String = {"0", "0"} ' default return

        Try
            ' Create a web request
            Dim request As WebRequest = WebRequest.Create(url)
            request.Method = "GET"
            request.Timeout = 30000 ' 30 seconds timeout

            ' Get response from server
            Using response As WebResponse = request.GetResponse()
                Using dataStream As Stream = response.GetResponseStream()
                    Using reader As New StreamReader(dataStream)
                        responseText = reader.ReadToEnd()
                    End Using
                End Using
            End Using

            ' Deserialize JSON response into string array
            result = JsonConvert.DeserializeObject(Of String())(responseText)

        Catch ex As WebException
            ' Handle network errors
            Using stream = ex.Response?.GetResponseStream()
                If stream IsNot Nothing Then
                    Using reader As New StreamReader(stream)
                        responseText = reader.ReadToEnd()
                        result = {"Internet connection problem, Message: " & responseText, "0"}
                    End Using
                Else
                    result = {"Internet connection problem, Message: " & ex.Message, "0"}
                End If
            End Using
        Catch ex As Exception
            ' Handle other errors
            result = {"Internet connection problem, Message: " & ex.Message, "0"}
        End Try

        Return result
    End Function

    Public Function Api_DtTable(ByVal url As String) As DataTable
        Try
            ServicePointManager.Expect100Continue = True
            ServicePointManager.SecurityProtocol = CType(3072, SecurityProtocolType)
            Dim tClient As WebClient = New WebClient
            'tClient.DownloadDataAsync()
            Dim Str = tClient.DownloadData(url)
            Dim get_ As String = Encoding.UTF8.GetString(Str)
            Dim dt As DataTable = CType(JsonConvert.DeserializeObject(get_, (GetType(DataTable))), DataTable)
            Return dt
        Catch ex As Exception
            Return Nothing
        End Try
    End Function

    Public Function PostJsonToApi_DT(subUrl As String, jsonString As String) As ApiResult
        Dim result As New ApiResult()
        result.Table = New DataTable()
        result.Message = ""
        result.Success = False
        result.val_1 = ""
        result.val_2 = ""
        result.ErrorCode = 0
        result.val_3 = ""
        Try
            Using client As New HttpClient()
                client.BaseAddress = New Uri("http://" & ApiUrl & "/api/")
                client.DefaultRequestHeaders.Accept.Clear()
                'client.BaseAddress = New Uri("http://localhost:5244/api/")
                client.DefaultRequestHeaders.Add("Accept", "application/json")
                Dim content As New StringContent(jsonString, Encoding.UTF8, "application/json")
                Dim response As HttpResponseMessage = client.PostAsync(subUrl & "/" & DbName, content).Result
                Dim responseString As String = response.Content.ReadAsStringAsync().Result
                If response.IsSuccessStatusCode Then
                    ' DataTable JSON received
                    Dim clean As String = JsonConvert.DeserializeObject(Of String)(responseString)
                    result.Table = JsonConvert.DeserializeObject(Of DataTable)(clean)

                    'Dim val = result.Table.Rows(0)(0)
                    result.Message = "Success"
                    result.Success = True
                    result.ErrorCode = 0
                    If result.Table.Rows.Count > 0 Then
                        result.val_1 = result.Table.Rows(0)(0).ToString
                        If result.Table.Columns.Count > 1 Then
                            result.val_2 = result.Table.Rows(0)(1).ToString
                        End If

                        If result.Table.Columns.Count > 2 Then
                            result.val_3 = result.Table.Rows(0)(2).ToString
                        End If
                    End If
                Else
                    result.Success = False
                    result.Message = "Internet connection problem, Message: " & CInt(response.StatusCode)
                    result.ErrorCode = CInt(response.StatusCode)
                End If
            End Using

        Catch ex As Exception
            result.Success = False
            result.Message = "Internet connection problem, Message: " & ex.Message
            result.ErrorCode = -1
        End Try

        Return result
    End Function


    Public Function PostJsonToApi(subUrl As String, jsonString As String) As Dictionary(Of String, Object)
        Dim result As New Dictionary(Of String, Object)()
        Try
            Using client As New HttpClient()
                'http://localhost:5244/swagger/index.html
                'client.BaseAddress = New Uri("http://localhost:5244/api/")
                client.BaseAddress = New Uri("http://" & ApiUrl & "/api/")
                client.DefaultRequestHeaders.Accept.Clear()
                client.DefaultRequestHeaders.Add("Accept", "application/json")
                Dim content As New StringContent(jsonString, Encoding.UTF8, "application/json")
                Dim response As HttpResponseMessage = client.PostAsync(subUrl & "/" & DbName, content).Result
                Dim responseString As String = response.Content.ReadAsStringAsync().Result
                If response.IsSuccessStatusCode Then
                    Dim jsonObject As JObject = JObject.Parse(responseString)
                    result = JsonToDictionary(jsonObject)
                Else
                    MsgBox("Internet connection problem, Message " & CInt(response.StatusCode) & " - " & response.ReasonPhrase & vbCrLf & responseString)
                End If
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        Return result
    End Function
    '######
    Public Function PostToApiNoDb(subUrl As String, jsonString As String) As Dictionary(Of String, Object)
        Dim result As New Dictionary(Of String, Object)()
        Try
            Using client As New HttpClient()
                'client.BaseAddress = New Uri("http://localhost:5244/api/")
                client.BaseAddress = New Uri("http://" & ApiUrl & "/api/")
                client.DefaultRequestHeaders.Accept.Clear()
                client.DefaultRequestHeaders.Add("Accept", "application/json")
                Dim content As New StringContent(jsonString, Encoding.UTF8, "application/json")
                Dim response As HttpResponseMessage = client.PostAsync(subUrl, content).Result
                Dim responseString As String = response.Content.ReadAsStringAsync().Result
                If response.IsSuccessStatusCode Then
                    Dim jsonObject As JObject = JObject.Parse(responseString)
                    result = JsonToDictionary(jsonObject)
                Else
                    MsgBox("Internet connection problem, Message " & CInt(response.StatusCode) & " - " & response.ReasonPhrase & vbCrLf & responseString)
                End If
            End Using
        Catch ex As Exception
            MsgBox("Internet connection problem, Message: " & ex.Message)
        End Try
        Return result
    End Function
    Public Function PostToApi(subUrl As String) As Dictionary(Of String, Object)
        Dim result As New Dictionary(Of String, Object)()
        Try
            Using client As New HttpClient()
                'client.BaseAddress = New Uri("http://localhost:5244/api/")
                client.BaseAddress = New Uri("http://" & ApiUrl & "/api/") 'http://localhost:5244/
                client.DefaultRequestHeaders.Accept.Clear()
                client.DefaultRequestHeaders.Add("Accept", "application/json")
                '---- Body မပါဘဲ Post လုပ်ချင်ရင် null သုံးရင်ရတယ် ----
                Dim response As HttpResponseMessage = client.PostAsync(subUrl, Nothing).Result
                Dim responseString As String = response.Content.ReadAsStringAsync().Result
                If response.IsSuccessStatusCode Then
                    Dim jsonObject As JObject = JObject.Parse(responseString)
                    result = JsonToDictionary(jsonObject)
                Else
                    MsgBox("Internet connection problem, Message " & CInt(response.StatusCode) & " - " & response.ReasonPhrase & vbCrLf & responseString)
                End If
            End Using

        Catch ex As Exception
            MsgBox("Internet connection problem, Message: " & ex.Message)
        End Try
        Return result
    End Function
    '######
    Public Function PostJsonToGetDt(subUrl As String, jsonString As String) As DataTable
        Dim dt As New DataTable()

        Try
            Using client As New HttpClient()
                'client.BaseAddress = New Uri("http://localhost:5244/api/")
                client.BaseAddress = New Uri("http://" & ApiUrl & "/api/")
                client.DefaultRequestHeaders.Accept.Clear()
                client.DefaultRequestHeaders.Add("Accept", "application/json")

                Dim content As New StringContent(jsonString, Encoding.UTF8, "application/json")
                Dim response As HttpResponseMessage = client.PostAsync(subUrl & "/" & DbName, content).Result
                Dim responseString As String = response.Content.ReadAsStringAsync().Result.Trim()
                If response.IsSuccessStatusCode Then

                    ' ✅ Step 1: Decode escaped quotes if necessary
                    If responseString.StartsWith("""[") AndAlso responseString.EndsWith("]""") Then
                        ' Remove outer quotes and unescape JSON
                        responseString = responseString.Trim(""""c)
                        responseString = responseString.Replace("\\", "\").Replace("\""", """")
                    End If

                    ' ✅ Step 2: Deserialize to DataTable
                    dt = JsonConvert.DeserializeObject(Of DataTable)(responseString)

                Else
                    MsgBox("Internet connection problem, Message " & CInt(response.StatusCode) & " - " & response.ReasonPhrase & vbCrLf & responseString)
                End If
            End Using

        Catch ex As Exception
            MsgBox("Internet connection problem, Message: " & ex.Message)
        End Try

        Return dt
    End Function

    Public Function JsonToDictionary(json As JObject) As Dictionary(Of String, Object)
        Dim dict As New Dictionary(Of String, Object)()
        For Each prop As JProperty In json.Properties()
            dict(prop.Name) = prop.Value
        Next
        Return dict
    End Function
End Module
Public Class ApiResult
    Public Property Table As DataTable       'Return DataTable
    Public Property Message As String        'Return Message
    Public Property Success As Boolean       'Return Boolean
    Public Property val_1 As String         'Return Double
    Public Property val_2 As String         'Return Integer
    Public Property ErrorCode As Integer     'Return Error Code (optional)
    Public Property Extra As Object          'Return Any Object
    Public Property val_3 As String
End Class

