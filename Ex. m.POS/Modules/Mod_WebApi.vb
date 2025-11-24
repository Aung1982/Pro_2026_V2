Imports System.IO
Imports System.Net
Imports System.Net.Http
Imports System.Text
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq
Module Mod_WebApi

    'Public HostApi As String

    'Public Sub jWeb_CBox(ByVal iBox As ComboBox, ByVal api_ As String, ByVal Clm As String)
    '    ServicePointManager.Expect100Continue = True
    '    ServicePointManager.SecurityProtocol = CType(3072, SecurityProtocolType)
    '    Dim json As String = (New WebClient).DownloadString(HostApi & api_) ' "/get/item/byshop/" & RegKey)
    '    Dim dt As DataTable = Tabulate(json)
    '    iBox.DataSource = dt
    '    iBox.DisplayMember = Clm
    'End Sub

    'Public Function Tabulate(ByVal json As String) As DataTable
    '    Dim Dt As New DataTable
    '    Dt = Nothing
    '    Try
    '        Dim jsonLinq = JObject.Parse(json)
    '        Find the first array using Linq
    '        Dim srcArray = jsonLinq.Descendants().Where(Function(d) (TypeOf d Is JArray)).First()
    '        Dim trgArray = New JArray()
    '        For Each row As JObject In srcArray.Children(Of JObject)()
    '            Dim cleanRow = New JObject()
    '            For Each column As JProperty In row.Properties()
    '                Only include JValue types
    '                If TypeOf column.Value Is JValue Then
    '                    cleanRow.Add(column.Name, column.Value)
    '                End If
    '            Next
    '            trgArray.Add(cleanRow)
    '        Next
    '        Return JsonConvert.DeserializeObject(Of DataTable)(trgArray.ToString())
    '    Catch ex As Exception
    '        Return Dt
    '    End Try
    'End Function
    'Public Function SetToApiWimg(ByVal dta() As String, ByVal subUrl As String, ByVal byt() As Byte) As Integer
    '    'Me.Cursor = Cursors.WaitCursor
    '    'INIT PARAMETERS        
    '    Dim params = New Dictionary(Of String, String)
    '    Dim imgB64Str = Convert.ToBase64String(byt)
    '    'Name,category_id,subcategory_id,discount_per,price,day_limit,description,brand
    '    params.Add("name", dta(0))
    '    params.Add("category_id", dta(1))
    '    params.Add("subcategory_id", dta(2))
    '    params.Add("childcategory_id", dta(3))
    '    params.Add("discount_per", dta(4))
    '    params.Add("price", dta(5))
    '    params.Add("day_limit", dta(6))
    '    params.Add("description", dta(7))
    '    params.Add("brand", dta(8))
    '    params.Add("rkey", RegKey)
    '    params.Add("img", imgB64Str)
    '    params.Add("min_price", dta(9))
    '    ''INVOKE API USING CALL FUNCTION
    '    Dim jsonResult = CallWebService(HostApi & subUrl, params)
    '    Dim status = 1
    '    Try
    '        status = jsonResult.Item("status")
    '    Catch ex As Exception

    '    End Try
    '    Return status
    'End Function

    'Public Function SetToApi_Text(dta As String, subUrl As String, Arr As String) As Object '  Dictionary(Of String, Object)
    '    Dim params As New Dictionary(Of String, String)()

    '    Try
    '        Dim St() As String = dta.Split(";"c)
    '        For Each item As String In St
    '            Dim get_() As String = item.Split("="c)
    '            If get_.Length = 2 Then
    '                Dim key As String = get_(0).Trim()
    '                Dim value As String = get_(1).Trim()

    '                If Not String.IsNullOrEmpty(Arr) AndAlso Arr = key Then
    '                    ' Parse JSON string
    '                    Dim jsonArray As JArray = JArray.Parse(value)
    '                    params(key) = jsonArray.ToString()
    '                Else
    '                    params(key) = value
    '                End If
    '            End If
    '        Next
    '        Dim apiResponse As Object = CallWebService(HostApi & subUrl, params)
    '        'Dim jObj As JObject = JObject.FromObject(apiResponse)

    '        If (TypeOf apiResponse Is Object) Then
    '            Return apiResponse 'jsonToMap(apiResponse) 'DirectCast(apiResponse, JObject))
    '        Else
    '            Console.WriteLine("Unexpected response type: " & apiResponse.GetType().ToString())
    '            Return New Dictionary(Of String, Object)()
    '        End If

    '    Catch ex As Exception
    '        Console.WriteLine("Error in SetToApi_Text: " & ex.Message)
    '        Return New Dictionary(Of String, Object)()
    '    End Try
    'End Function
    'Public Function jsonToMap(json As Object) As Dictionary(Of String, Object)
    '    ' Dim njson As JObject = CType(json, JObject)
    '    Dim map As New Dictionary(Of String, Object)()

    '    For Each prop As JProperty In json.Properties()
    '        Try
    '            map(prop.Name) = prop.Value
    '        Catch ex As Exception
    '            Throw New Exception("Error parsing JSON property: " & prop.Name, ex)
    '        End Try
    '    Next

    '    Return map
    'End Function
    Public Function GetData3valFromApi(ByVal url As String) As Double()
        Dim responseText As String = String.Empty
        Dim result() As Double = {0, 0, 0} ' default return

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

            ' Deserialize JSON response into double array
            result = JsonConvert.DeserializeObject(Of Double())(responseText)

        Catch ex As WebException
            ' On network error, return default {0,0,0}
            result = {0, 0, 0}
        Catch ex As Exception
            ' On other error, return default {0,0,0}
            result = {0, 0, 0}
        End Try

        Return result
    End Function
    Public Function CallWebService(serviceUrl As String, params As Dictionary(Of String, String)) As Dictionary(Of String, Object)
        Dim request As HttpWebRequest
        Dim writer As StreamWriter
        Dim response As HttpWebResponse = Nothing
        Dim reader As StreamReader
        Dim result As String
        Dim jsonResult As Dictionary(Of String, Object)
        Try
            'SERIALIZE JSON
            Dim jsonData = JsonConvert.SerializeObject(params)

            'POST REQUEST
            request = DirectCast(WebRequest.Create(serviceUrl), HttpWebRequest)
            request.ContentType = "application/json"
            request.Method = "POST"
            writer = New StreamWriter(request.GetRequestStream())
            writer.Write(jsonData)
            writer.Flush()
            writer.Close()

            'RESPONSE
            response = DirectCast(request.GetResponse(), HttpWebResponse)
            reader = New StreamReader(response.GetResponseStream())
            result = reader.ReadToEnd()
            jsonResult = JsonConvert.DeserializeObject(Of Dictionary(Of String, Object))(result)
        Catch ex As Exception
            jsonResult = New Dictionary(Of String, Object)
            jsonResult.Add("Error", ex.Message)
            MsgBox("Connection Error : " + ex.Message, MsgBoxStyle.DefaultButton1, "Error")
        End Try
        Return jsonResult
    End Function
    Public Function imgToByteConverter(ByVal inImg As Image) As Byte()
        Dim imgCon As New ImageConverter()
        Return DirectCast(imgCon.ConvertTo(inImg, GetType(Byte())), Byte())
    End Function

    'Public Function DelWebService(serviceUrl As String) As Dictionary(Of String, Object)
    '    Dim request As HttpWebRequest
    '    Dim writer As StreamWriter
    '    Dim response As HttpWebResponse = Nothing
    '    Dim reader As StreamReader
    '    Dim result As String
    '    Dim jsonResult As Dictionary(Of String, Object)
    '    Try
    '        'SERIALIZE JSON

    '        'POST REQUEST
    '        request = DirectCast(WebRequest.Create(serviceUrl), HttpWebRequest)
    '        request.ContentType = "application/json"
    '        request.Method = "POST"
    '        writer = New StreamWriter(request.GetRequestStream())
    '        writer.Flush()
    '        writer.Close()

    '        'RESPONSE
    '        response = DirectCast(request.GetResponse(), HttpWebResponse)
    '        reader = New StreamReader(response.GetResponseStream())
    '        result = reader.ReadToEnd()
    '        jsonResult = JsonConvert.DeserializeObject(Of Dictionary(Of String, Object))(result)
    '    Catch ex As Exception
    '        jsonResult = New Dictionary(Of String, Object)
    '        jsonResult.Add("Error", ex.Message)
    '        MsgBox("Connection Error : " + ex.Message, MsgBoxStyle.DefaultButton1, "Error")
    '    End Try
    '    Return jsonResult
    'End Function
    'Public Function ChkWebReg() As Boolean
    '    Try
    '        Dim SName As String = ""
    '        Dim MyCredentials As System.Net.NetworkCredential           ' define default app credentials
    '        MyCredentials = New System.Net.NetworkCredential(userName:="...", password:="...")
    '        Dim request As WebRequest = WebRequest.Create(HostApi & "/get/shop/" & RegKey)
    '        request.Method = "GET"
    '        request.Credentials = MyCredentials                         ' set default credentials
    '        Dim response As WebResponse = request.GetResponse()         ' fire this puppy off
    '        Dim inputstream1 As Stream = response.GetResponseStream()   ' define the stream(must be stream
    '        Dim reader As New StreamReader(inputstream1)                ' get the data stream set
    '        Dim workspace As String = reader.ReadToEnd
    '        Dim allData As JObject = JObject.Parse(workspace)
    '        For Each token As JToken In allData("result")
    '            SName = token("name").ToString
    '        Next
    '        inputstream1.Dispose()
    '        reader.Close()
    '        response.Close()
    '        If SName <> "" Then
    '            Return True
    '        Else
    '            Return False
    '        End If
    '    Catch ex As Exception
    '        Return False
    '    End Try
    'End Function

    'Public Function RegWebShop(ByVal SName As String, ByVal Ph As String, ByVal Ad As String) As Integer
    '    Dim params = New Dictionary(Of String, String)
    '    params.Add("name", SName)
    '    params.Add("phone", Ph)
    '    params.Add("address", Ad)
    '    params.Add("rkey", RegKey)
    '    Dim jsonResult = CallWebService(HostApi & "/shop/register", params)
    '    Dim status = 1
    '    Try
    '        status = jsonResult.Item("status")
    '    Catch ex As Exception

    '    End Try
    '    Return status
    'End Function

    'Public Function wDTable(ByVal json As String) As DataTable
    '    Dim Dt As New DataTable
    '    Dt = Nothing
    '    Try
    '        Dim jsonLinq = JObject.Parse(json)
    '        Dim srcArray = jsonLinq.Descendants().Where(Function(d) (TypeOf d Is JArray)).First()
    '        Dim trgArray = New JArray()
    '        For Each row As JObject In srcArray.Children(Of JObject)()
    '            Dim cleanRow = New JObject()
    '            For Each column As JProperty In row.Properties()
    '                ' Only include JValue types
    '                If TypeOf column.Value Is JValue Then
    '                    cleanRow.Add(column.Name, column.Value)
    '                End If
    '            Next
    '            trgArray.Add(cleanRow)
    '        Next
    '        Return JsonConvert.DeserializeObject(Of DataTable)(trgArray.ToString())
    '    Catch ex As Exception
    '        Return Dt
    '    End Try
    'End Function
    'Public Function UpdWebShop(ByVal SName As String, ByVal shop_category As String, ByVal ph As String, ByVal address As String, ByVal ty_id As Integer, ByVal twnsp_id As Integer, ByVal dv_id As Integer, ByVal sh_id As String, ByVal byt() As Byte) As Integer
    '    Dim params = New Dictionary(Of String, String)
    '    params.Add("name", SName)
    '    params.Add("shop_category", shop_category)
    '    params.Add("phone", ph)
    '    params.Add("address", address)
    '    params.Add("type_id", ty_id)
    '    params.Add("township_id", twnsp_id)
    '    params.Add("division_id", dv_id)
    '    Dim imgB64Str = Convert.ToBase64String(byt)
    '    params.Add("logo", imgB64Str)
    '    Dim jsonResult = CallWebService(HostApi & sh_id, params)
    '    Dim status = 1
    '    Try
    '        status = jsonResult.Item("status")
    '    Catch ex As Exception

    '    End Try
    '    Return status
    'End Function

    'Public Function SetImageShop(ByVal byt_1() As Byte, ByVal byt_2() As Byte, ByVal id As Integer, ByVal sh_id As String) As Integer
    '    Dim params = New Dictionary(Of String, String)
    '    params.Add("value", id)
    '    params.Add("rkey", RegKey)
    '    Dim imgB64Str = Convert.ToBase64String(byt_1)
    '    params.Add("img1", imgB64Str)
    '    Dim imgB64Str2 = Convert.ToBase64String(byt_2)
    '    params.Add("img2", imgB64Str2)
    '    Dim jsonResult = CallWebService(HostApi & sh_id, params)
    '    Dim status = 1
    '    Try
    '        status = jsonResult.Item("status")
    '    Catch ex As Exception

    '    End Try
    '    Return status
    'End Function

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
                    'MsgBox("API Error: " & response.StatusCode & " - " & response.ReasonPhrase)
                    Return False
                End If
            End Using

        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Return False
        End Try
    End Function

    'Public Function GetSh_id(ByVal url As String, ByVal clm As String) As String
    '    Try
    '        Dim SName As String = ""
    '        Dim MyCredentials As System.Net.NetworkCredential
    '        MyCredentials = New System.Net.NetworkCredential(userName:="...", password:="...")
    '        '"http://www.emarketmm.com/api/get/post/count/mPosReg2"
    '        Dim request As WebRequest = WebRequest.Create(HostApi & url) 'HostApi & "/get/shop/" & rKey)
    '        request.Method = "GET"
    '        request.Credentials = MyCredentials
    '        Dim response As WebResponse = request.GetResponse()
    '        Dim inputstream1 As Stream = response.GetResponseStream()
    '        Dim reader As New StreamReader(inputstream1)
    '        Dim workspace As String = reader.ReadToEnd
    '        Dim allData As JObject = JObject.Parse(workspace)
    '        'For Each token As JToken In allData("result")
    '        SName = allData(clm)
    '        'Next
    '        inputstream1.Dispose()
    '        reader.Close()
    '        response.Close()
    '        Return SName
    '    Catch ex As Exception
    '        Return ""
    '    End Try
    'End Function

    'Public Function Api_DtTableAwait(ByVal url As String) As DataTable
    '    ServicePointManager.Expect100Continue = True
    '    ServicePointManager.SecurityProtocol = CType(3072, SecurityProtocolType)
    '    Dim tClient As WebClient = New WebClient
    '    'tClient.DownloadDataAsync()
    '    Dim response As HttpResponseMessage = Await tClient.GetAsync(url)
    '    Dim get_ As String = Encoding.UTF8.GetString(Str)
    '    Dim dt As DataTable = CType(JsonConvert.DeserializeObject(get_, (GetType(DataTable))), DataTable)
    '    Return dt
    'End Function
    'Public Async Function GetAttachment(ByVal FileID As Integer) As Task(Of ActionResult)
    '    Dim uriBuilder As UriBuilder = New UriBuilder()
    '    uriBuilder.Scheme = "https"
    '    uriBuilder.Host = "api.example.com"
    '    Dim Path = "/files/download"
    '    uriBuilder.Path = Path

    '    Using client As HttpClient = New HttpClient()
    '        client.BaseAddress = New Uri(uriBuilder.ToString())
    '        client.DefaultRequestHeaders.Accept.Clear()
    '        client.DefaultRequestHeaders.Add("authorization", access_token)
    '        client.DefaultRequestHeaders.Accept.Add(New System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"))
    '        Dim response As HttpResponseMessage = Await client.GetAsync(uriBuilder.ToString())

    '        If response.IsSuccessStatusCode Then
    '            Dim content As System.Net.Http.HttpContent = response.Content
    '            Dim contentStream = Await content.ReadAsStreamAsync()
    '            Return File(contentStream, content_type, filename)
    '        Else
    '            Throw New FileNotFoundException()
    '        End If
    '    End Using
    'End Function

    'Public Function GetData3stringFromApi(ByVal url As String) As String()
    '    Dim responseText As String = String.Empty
    '    Dim result() As String = {"0", "0", "0"} ' default return
    '    Try
    '        ' Create a web request
    '        Dim request As WebRequest = WebRequest.Create(url)
    '        request.Method = "GET"
    '        request.Timeout = 30000 ' 30 seconds timeout
    '        ' Get response from server
    '        Using response As WebResponse = request.GetResponse()
    '            Using dataStream As Stream = response.GetResponseStream()
    '                Using reader As New StreamReader(dataStream)
    '                    responseText = reader.ReadToEnd()
    '                End Using
    '            End Using
    '        End Using

    '        ' Deserialize JSON response into string array
    '        result = JsonConvert.DeserializeObject(Of String())(responseText)

    '    Catch ex As WebException
    '        ' On network error, return default {"0","0","0"}
    '        result = {"0", "0", "0"}
    '    Catch ex As Exception
    '        ' On other error, return default {"0","0","0"}
    '        result = {"0", "0", "0"}
    '    End Try

    '    Return result
    'End Function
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
                        responseText = "API Error: " & reader.ReadToEnd()
                    End Using
                Else
                    responseText = "Request Error: " & ex.Message
                End If
            End Using
        Catch ex As Exception
            ' Handle other errors
            responseText = "General Error: " & ex.Message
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
                        result = {"API Error: " & responseText, "0"}
                    End Using
                Else
                    result = {"Request Error: " & ex.Message, "0"}
                End If
            End Using
        Catch ex As Exception
            ' Handle other errors
            result = {"General Error: " & ex.Message, "0"}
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


    'Public Function PostJsonToApi_DT(subUrl As String, jsonString As String) As DataTable ' Dictionary(Of String, Object)
    '    Dim dt As New DataTable()
    '    Try
    '        Using client As New HttpClient()
    '            'client.BaseAddress = New Uri("http://localhost:5244/api/")
    '            client.BaseAddress = New Uri("http://" & ApiUrl & "/api/")
    '            client.DefaultRequestHeaders.Accept.Clear()
    '            client.DefaultRequestHeaders.Add("Accept", "application/json")
    '            Dim content As New StringContent(jsonString, Encoding.UTF8, "application/json")
    '            Dim response As HttpResponseMessage = client.PostAsync(subUrl & "/" & DbName, content).Result
    '            Dim responseString As String = response.Content.ReadAsStringAsync().Result
    '            If response.IsSuccessStatusCode Then
    '                Dim clean As String = JsonConvert.DeserializeObject(Of String)(responseString)
    '                dt = JsonConvert.DeserializeObject(Of DataTable)(clean)
    '            Else
    '                MsgBox("API Error " & CInt(response.StatusCode) & " - " & response.ReasonPhrase & vbCrLf & responseString)
    '            End If
    '        End Using
    '    Catch ex As Exception
    '        MsgBox("Error in PostJsonToApi: " & ex.Message)
    '    End Try
    '    Return dt
    'End Function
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
                    result.Message = "API Error " & CInt(response.StatusCode)
                    result.ErrorCode = CInt(response.StatusCode)
                End If
            End Using

        Catch ex As Exception
            result.Success = False
            result.Message = "Exception: " & ex.Message
            result.ErrorCode = -1
        End Try

        Return result
    End Function


    'Public Function PostJsonToApi_DT(subUrl As String, jsonString As String) As ApiResult
    '    Dim result As New ApiResult()
    '    result.Table = New DataTable()
    '    result.Message = ""
    '    result.Success = False

    '    Try
    '        Using client As New HttpClient()
    '            client.BaseAddress = New Uri("http://" & ApiUrl & "/api/")
    '            client.DefaultRequestHeaders.Accept.Clear()
    '            client.DefaultRequestHeaders.Add("Accept", "application/json")

    '            Dim content As New StringContent(jsonString, Encoding.UTF8, "application/json")
    '            Dim response As HttpResponseMessage = client.PostAsync(subUrl & "/" & DbName, content).Result
    '            Dim responseString As String = response.Content.ReadAsStringAsync().Result

    '            If response.IsSuccessStatusCode Then
    '                Dim clean As String = JsonConvert.DeserializeObject(Of String)(responseString)
    '                result.Table = JsonConvert.DeserializeObject(Of DataTable)(clean)
    '                result.Success = True
    '            Else
    '                result.Message = "API Error " & CInt(response.StatusCode) & " - " & response.ReasonPhrase & vbCrLf & responseString
    '                result.Success = False
    '            End If
    '        End Using
    '    Catch ex As Exception
    '        result.Message = "Error in PostJsonToApi_DT: " & ex.Message
    '        result.Success = False
    '    End Try

    '    Return result
    'End Function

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
                    MsgBox("API Error " & CInt(response.StatusCode) & " - " & response.ReasonPhrase & vbCrLf & responseString)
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
                    MsgBox("API Error " & CInt(response.StatusCode) & " - " & response.ReasonPhrase & vbCrLf & responseString)
                End If
            End Using
        Catch ex As Exception
            MsgBox("Error in PostJsonToApi: " & ex.Message)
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
                    MsgBox("API Error " & CInt(response.StatusCode) & " - " & response.ReasonPhrase & vbCrLf & responseString)
                End If
            End Using

        Catch ex As Exception
            MsgBox("Error in PostToApi: " & ex.Message)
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
                    MsgBox("API Error " & CInt(response.StatusCode) & " - " & response.ReasonPhrase & vbCrLf & responseString)
                End If
            End Using

        Catch ex As Exception
            MsgBox("Error in PostJsonToApi: " & ex.Message)
        End Try

        Return dt
    End Function
    'Public Function PostMethodToAPISimple(apiUrl As String) As Boolean
    '    Using client As New HttpClient()
    '        Try
    '            ' Send POST request synchronously
    '            Dim response As HttpResponseMessage = client.PostAsync(apiUrl, Nothing).Result

    '            ' Check if success
    '            If response.IsSuccessStatusCode Then
    '                Dim result As String = response.Content.ReadAsStringAsync().Result
    '                Return Boolean.Parse(result)
    '            Else
    '                Return False
    '            End If

    '        Catch ex As Exception
    '            MessageBox.Show("API Call Error: " & ex.Message)
    '            Return False
    '        End Try
    '    End Using
    'End Function
    ' Convert JObject to Dictionary(Of String, Object)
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

