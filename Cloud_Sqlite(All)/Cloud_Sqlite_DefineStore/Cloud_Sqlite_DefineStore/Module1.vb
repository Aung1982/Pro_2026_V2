Imports System.IO
Imports System.Data.SQLite
Imports Newtonsoft.Json
Imports System.Net
Imports System.Text
Imports System
Imports System.Net.Http

Module Module1
    Public wSrvAddress As String
    Public wSrvPassword As String
    'Public wDbName As String

    Public RegKey As String
    Public SrvAddress As String
    Public SrvIPAddress As String
    'Public SrvPassword As String
    Public DbName As String
    Public RegPhNo As String
    Public RegPhNo2 As String
    Public RegAcNo As String
    Public PosDb As String = Application.StartupPath & "\ExPosOffile.db3"
    Public SqLiteconnString As String = "Data Source={0};Version=3;"
    Public con_off As New SQLiteConnection(SqLiteconnString)
    Public HttpPrefix As String = ""
    Public Function DeCer(ByVal v1 As String) As String
        Dim passPhrase As String
        Dim saltValue As String
        Dim hashAlgorithm As String
        Dim passwordIterations As Integer
        Dim initVector As String
        Dim keySize As Integer
        passPhrase = "eXCELLENT@2021"        ' can be any string
        saltValue = "gETvALUES@"        ' can be any string
        hashAlgorithm = "SHA1"             ' can be "MD5"
        passwordIterations = 2                  ' can be any number
        initVector = "@1B2c3D4e5F6g7H8" ' must be 16 bytes
        keySize = 128                ' can be 192 or 128
        If v1 = "" Then
            Return v1
        Else
            Return RijndaelSimple.Decrypt(v1, passPhrase, saltValue, hashAlgorithm, passwordIterations, initVector, keySize)
        End If
    End Function
    Public Function EnCer(ByVal v1 As String) As String
        Dim passPhrase As String
        Dim saltValue As String
        Dim hashAlgorithm As String
        Dim passwordIterations As Integer
        Dim initVector As String
        Dim keySize As Integer
        passPhrase = "eXCELLENT@2021"        ' can be any string
        saltValue = "gETvALUES@"        ' can be any string
        hashAlgorithm = "SHA1"             ' can be "MD5"
        passwordIterations = 2                  ' can be any number
        initVector = "@1B2c3D4e5F6g7H8" ' must be 16 bytes
        keySize = 128                ' can be 192 or 128
        If v1 = "" Then
            Return v1
        Else
            Return RijndaelSimple.Encrypt(v1, passPhrase, saltValue, hashAlgorithm, passwordIterations, initVector, keySize)
        End If
    End Function
    Public Function GetID_to_String_off(ByVal v1 As String) As String
        Try
            Dim ds As New DataSet
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter(v1, con_off)
            da.Fill(ds, "E")
            If ds.Tables("E").Rows.Count > 0 Then
                Return ds.Tables("E").Rows(0).Item(0).ToString
            Else
                Return ""
            End If
        Catch ex As Exception
            Return ""
        End Try
    End Function
    Public Sub GetConfig()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select Title,Valx From TblConfig", con_off)
        da.Fill(ds, "A")
        If ds.Tables("A").Rows().Count > 0 Then
            For j As Integer = 0 To ds.Tables("A").Rows().Count - 1
                With ds.Tables("A").Rows(j)
                    If .Item("Title") = "RegKey" Then RegKey = DeCer(.Item("Valx"))
                    If .Item("Title") = "DbName" Then DbName = DeCer(.Item("Valx"))
                    If .Item("Title") = "SrvAddress" Then SrvAddress = DeCer(.Item("Valx"))
                    'If .Item("Title") = "SrvPassword" Then SrvPassword = DeCer(.Item("Valx"))
                    If .Item("Title") = "RegPhNo" Then RegPhNo = DeCer(.Item("Valx"))
                    If .Item("Title") = "RegPhNo2" Then RegPhNo2 = DeCer(.Item("Valx"))
                End With
            Next
        End If
    End Sub
    'Public Function Api_DtTable(ByVal url As String) As DataTable
    '    Try
    '        ServicePointManager.Expect100Continue = True
    '        ServicePointManager.SecurityProtocol = CType(3072, SecurityProtocolType)
    '        Dim tClient As WebClient = New WebClient
    '        'tClient.DownloadDataAsync()
    '        Dim Str = tClient.DownloadData(url)
    '        Dim get_ As String = Encoding.UTF8.GetString(Str)
    '        Dim dt As DataTable = CType(JsonConvert.DeserializeObject(get_, (GetType(DataTable))), DataTable)
    '        Return dt
    '    Catch ex As Exception
    '        Return Nothing
    '    End Try
    'End Function
    Public Function PostJsonToApi_DT(subUrl As String, jsonString As String, ApiUrl_ As String) As ApiResult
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
                'client.BaseAddress = New Uri("http://" & ApiUrl_ & "/api/")
                client.DefaultRequestHeaders.Accept.Clear()
                client.BaseAddress = New Uri(HttpPrefix & "/api/")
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
    Public Function CreateTBL_Off(ByVal v1 As String) As Boolean
        Dim cmd As SQLiteCommand
        Try
            cmd = New SQLiteCommand(v1, con_off)
            If con_off.State = ConnectionState.Closed Then con_off.Open()
            cmd.ExecuteNonQuery()
            If con_off.State = ConnectionState.Open Then con_off.Close()
            Return True
        Catch ex As Exception
            MsgBox("SqLite Er. " & ex.Message)
            If con_off.State = ConnectionState.Open Then con_off.Close()
            Return False
        End Try
    End Function
    Public Function KeyHide(ByVal j As String) As String
        Dim t As String = ""
        Dim i As Byte = 0
        For i = 1 To Len(CStr(j))
            Dim chr As String = Microsoft.VisualBasic.Mid(CStr(j), i, 1)
            Select Case chr
                Case "A"
                    t = t & "n"
                Case "B"
                    t = t & "o"
                Case "C"
                    t = t & "p"
                Case "D"
                    t = t & "q"
                Case "E"
                    t = t & "r"
                Case "F"
                    t = t & "s"
                Case "G"
                    t = t & "t"
                Case "H"
                    t = t & "u"
                Case "I"
                    t = t & "v"
                Case "J"
                    t = t & "w"
                Case "K"
                    t = t & "x"
                Case "L"
                    t = t & "y"
                Case "M"
                    t = t & "z"
                Case "N"
                    t = t & "a"
                Case "O"
                    t = t & "b"
                Case "P"
                    t = t & "c"
                Case "Q"
                    t = t & "d"
                Case "R"
                    t = t & "e"
                Case "S"
                    t = t & "f"
                Case "T"
                    t = t & "g"
                Case "U"
                    t = t & "h"
                Case "V"
                    t = t & "i"
                Case "W"
                    t = t & "j"
                Case "X"
                    t = t & "k"
                Case "Y"
                    t = t & "l"
                Case "Z"
                    t = t & "m"
                    'Small character
                Case "a"
                    t = t & "F"
                Case "b"
                    t = t & "E"
                Case "c"
                    t = t & "D"
                Case "d"
                    t = t & "C"
                Case "e"
                    t = t & "B"
                Case "f"
                    t = t & "A"
                Case "g"
                    t = t & "L"
                Case "h"
                    t = t & "K"
                Case "i"
                    t = t & "J"
                Case "j"
                    t = t & "I"
                Case "k"
                    t = t & "H"
                Case "l"
                    t = t & "G"
                Case "m"
                    t = t & "R"
                Case "n"
                    t = t & "Q"
                Case "o"
                    t = t & "P"
                Case "p"
                    t = t & "O"
                Case "q"
                    t = t & "N"
                Case "r"
                    t = t & "M"
                Case "s"
                    t = t & "Z"
                Case "t"
                    t = t & "Y"
                Case "u"
                    t = t & "X"
                Case "v"
                    t = t & "W"
                Case "w"
                    t = t & "V"
                Case "x"
                    t = t & "U"
                Case "y"
                    t = t & "T"
                Case "z"
                    t = t & "S"
                    'end
                Case "0"
                    t = t & "7"
                Case "1"
                    t = t & "3"
                Case "2"
                    t = t & "2"
                Case "3"
                    t = t & "1"
                Case "4"
                    t = t & "6"
                Case "5"
                    t = t & "5"
                Case "6"
                    t = t & "4"
                Case "7"
                    t = t & "0"
                Case "8"
                    t = t & "9"
                Case "9"
                    t = t & "8"
                Case " "
                    t = t & "*"
                Case Else
                    t = t & chr
            End Select
        Next i
        Return t
    End Function
    'Public Function GetDataFromApi(ByVal mPosCode As String) As String

    '    Dim responseText As String = String.Empty

    '    Try
    '        ' Create a web request
    '        Dim request As WebRequest = WebRequest.Create(mPosCode)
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

    '    Catch ex As WebException
    '        ' Handle network errors
    '        Using stream = ex.Response?.GetResponseStream()
    '            If stream IsNot Nothing Then
    '                Using reader As New StreamReader(stream)
    '                    responseText = "API Error: " & reader.ReadToEnd()
    '                End Using
    '            Else
    '                responseText = "Request Error: " & ex.Message
    '            End If
    '        End Using
    '    Catch ex As Exception
    '        ' Handle other errors
    '        responseText = "General Error: " & ex.Message
    '    End Try

    '    Return responseText
    'End Function
    'Public Function GetString_to_IDConn(ByVal v1 As String, ByVal con As SqlConnection) As Integer
    '    Dim ds As New DataSet
    '    Dim da As SqlDataAdapter
    '    da = New SqlDataAdapter(v1, con)
    '    da.Fill(ds, "E")
    '    If ds.Tables("E").Rows.Count > 0 Then
    '        Return ChangeNumber(ds.Tables("E").Rows(0).Item(0).ToString)
    '    Else
    '        Return 0
    '    End If
    'End Function
    Public Function ChangeNumber(ByVal k As String) As Double
        Try
            Dim t As String = ""
            Dim i As Byte = 0
            For i = 1 To Len(CStr(k))
                Select Case Microsoft.VisualBasic.Mid(CStr(k), i, 1)
                    Case "၀"
                        t = t & 0
                    Case "၁"
                        t = t & 1
                    Case "၂"
                        t = t & 2
                    Case "၃"
                        t = t & 3
                    Case "၄"
                        t = t & 4
                    Case "၅"
                        t = t & 5
                    Case "၆"
                        t = t & 6
                    Case "၇"
                        t = t & 7
                    Case "၈"
                        t = t & 8
                    Case "၉"
                        t = t & 9
                        ' ENG
                    Case "1"
                        t = t & 1
                    Case "2"
                        t = t & 2
                    Case "3"
                        t = t & 3
                    Case "4"
                        t = t & 4
                    Case "5"
                        t = t & 5
                    Case "6"
                        t = t & 6
                    Case "7"
                        t = t & 7
                    Case "8"
                        t = t & 8
                    Case "9"
                        t = t & 9
                    Case "0"
                        t = t & 0
                    Case "."
                        t = t & "."
                    Case "-"
                        t = t & "-"
                End Select
            Next i
            If t <> "" Then
                If t = "." Then
                    ChangeNumber = "0"
                Else
                    ChangeNumber = t
                End If
                ChangeNumber = t
            Else
                ChangeNumber = "0"
            End If
        Catch ex As Exception
            ChangeNumber = "0"
        End Try
    End Function
    Public Function Chk_Db_Off(ByVal v1 As String) As Boolean
        Try
            Dim sqladp As SQLiteDataAdapter = New SQLiteDataAdapter(v1, con_off)
            Dim ds As New DataSet
            sqladp.Fill(ds, "Table")
            If ds.Tables("Table").Rows.Count > 0 Then
                Return True
            Else
                Return True
            End If
        Catch ex As Exception
            Return False
        End Try
    End Function
    Private Sub SaveBaseUrlSQLite(ByVal baseUrl As String)
        Try
            If Chk_Db_Off("SELECT  KeyName FROM ApiSetting Limit 1") = False Then
                Dim CrSql_ As String = "CREATE TABLE IF NOT EXISTS ApiSetting(KeyName TEXT PRIMARY KEY,KeyValue TEXT);"
                If CreateTBL_Off(CrSql_) = False Then
                    MsgBox("Erorr")
                    End
                End If
            End If
            CreateTBL_Off("INSERT OR REPLACE INTO ApiSetting(KeyName, KeyValue) VALUES('BaseUrlClient', '" & baseUrl & "')")
        Catch ex As Exception
        End Try

    End Sub
    Private Function GetBaseUrlSQLite() As String
        Try
            If Chk_Db_Off("SELECT  KeyName FROM ApiSetting Limit 1") = False Then
                Dim CrSql_ As String = "CREATE TABLE IF NOT EXISTS ApiSetting(KeyName TEXT PRIMARY KEY,KeyValue TEXT);"
                If CreateTBL_Off(CrSql_) = False Then
                    MsgBox("Erorr")
                    End
                End If
            End If
            Return GetID_to_String_off("SELECT KeyValue  FROM ApiSetting   WHERE KeyName = 'BaseUrlClient' Limit 1")
        Catch ex As Exception
        End Try

        Return ""

    End Function
    Public Sub InitApiBaseUrlClient(ByVal domain As String, ByVal testPath As String)

        ServicePointManager.Expect100Continue = True
        ServicePointManager.SecurityProtocol = CType(3072, SecurityProtocolType)

        Dim httpsBase As String = "https://" & domain
        Dim httpBase As String = "http://" & domain
        '1. HTTPS အရင်စမ်း
        If TestApi(httpsBase & testPath) Then
            HttpPrefix = httpsBase
            SaveBaseUrlSQLite(httpsBase)
            Exit Sub
        End If
        '1. စစစစ
        If TestApi(httpBase & testPath) Then
            HttpPrefix = httpBase
            SaveBaseUrlSQLite(httpBase)
            Exit Sub
        End If
        '2. SQLite Saved URL စမ်း
        Dim savedBase As String = GetBaseUrlSQLite()
        If savedBase <> "" Then
            If TestApi(savedBase & testPath) Then
                HttpPrefix = savedBase
                Exit Sub
            End If
        End If
        '3. HTTP fallback
        If TestApi(httpBase & testPath) Then
            HttpPrefix = httpBase
            SaveBaseUrlSQLite(httpBase)
            Exit Sub
        End If
        HttpPrefix = ""
        MsgBox("API Server Connection Failed")
        End
        'Throw New Exception("API Server Connection Failed")
    End Sub
    Private Function TestApi(ByVal url As String) As Boolean
        Try
            Using wc As New WebClient()
                wc.DownloadData(url)
                Return True
            End Using
        Catch
            Return False
        End Try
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

