
Imports System.Data
Imports System.Data.SQLite
Imports System.Net
Imports System.Net.Http
Imports System.Text
Imports Newtonsoft.Json

Module ApiHelperForHttpsClient

    Public Sub InitApiBaseUrlClient(ByVal domain As String, ByVal testPath As String)
        'Dim domain As String =
        '"www.excellentsoftmmpos.com:8030"
        'www.s109.excellentsoftmm.com
        'Dim testPath As String = "/api/ControlRpt/getBonusLink"
        '"/api/ControlRpt/getLoginCtrlData_Pro2026/mPosReg7766"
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

End Module