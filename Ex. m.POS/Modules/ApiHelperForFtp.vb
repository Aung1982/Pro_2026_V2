Imports System.Data
Imports System.Data.SQLite
    Imports System.Net
    Imports System.Net.Http
    Imports System.Text
    Imports Newtonsoft.Json

Module ApiHelperForFtp
    Public Function GetFtpHostFromDomain(ByVal apiDomain As String) As String

        If String.IsNullOrWhiteSpace(apiDomain) Then
            Return ""
        End If

        apiDomain = apiDomain.Trim()

        'http:// / https:// ပါလာရင် ဖယ်
        apiDomain = apiDomain.Replace("https://", "")
        apiDomain = apiDomain.Replace("http://", "")

        'path ပါလာရင် ဖယ်
        If apiDomain.Contains("/") Then
            apiDomain = apiDomain.Substring(0, apiDomain.IndexOf("/"))
        End If

        'port ပါလာရင် ဖယ်
        If apiDomain.Contains(":") Then
            apiDomain = apiDomain.Substring(0, apiDomain.IndexOf(":"))
        End If
        'FTP port 21 သုံး
        Return "ftp://" & apiDomain & ":21/"

    End Function

    Public Sub InitFtpSetting()

        Dim ftpHost_ As String = GetFtpHostFromDomain(HttpPrefix)

        If ftpHost_ = "" Then
            'Throw New Exception("FTP Host မမှန်ပါ။")
        End If

        '1. App Start တိုင်း FTPS ကို အရင်စမ်း
        If TestFtp(ftpHost_, True) Then
            FtpHost = ftpHost_
            FtpEnableSsl = True
            SaveFtpSettingSQLite(ftpHost_, True)
            Exit Sub
        End If

        '2. Saved Setting စမ်း
        Dim saved = GetFtpSettingSQLite()

        If saved.Host <> "" AndAlso saved.Host = ftpHost_ Then
            If TestFtp(saved.Host, saved.EnableSsl) Then
                FtpHost = saved.Host
                FtpEnableSsl = saved.EnableSsl
                Exit Sub
            End If
        End If

        '3. FTP fallback
        If TestFtp(ftpHost_, False) Then
            FtpHost = ftpHost_
            FtpEnableSsl = False
            SaveFtpSettingSQLite(ftpHost_, False)
            Exit Sub
        End If
        FtpHost = ""
        FtpEnableSsl = False
        'Throw New Exception("FTP Server Connection Failed")
    End Sub
    Private Function TestFtp(ByVal ftpHost As String, ByVal enableSsl As Boolean) As Boolean
        Try
            Dim req As FtpWebRequest =
            CType(WebRequest.Create(ftpHost), FtpWebRequest)
            req.Method = WebRequestMethods.Ftp.ListDirectory
            req.Credentials = New NetworkCredential("Administrator", sf_SrvPwd)
            req.EnableSsl = enableSsl
            req.UsePassive = True
            req.UseBinary = True
            req.KeepAlive = False
            req.Timeout = 8000
            req.ReadWriteTimeout = 8000
            Using res As FtpWebResponse = CType(req.GetResponse(), FtpWebResponse)
            End Using
            Return True
        Catch
            Return False
        End Try

    End Function
    Private Sub SaveFtpSettingSQLite(ByVal host As String, ByVal enableSsl As Boolean)

        If Chk_Db_Off("SELECT  KeyName FROM ApiSetting Limit 1") = False Then
            Dim CrSql_ As String = "CREATE TABLE IF NOT EXISTS ApiSetting(KeyName TEXT PRIMARY KEY,KeyValue TEXT);"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        CreateTBL_Off("INSERT OR REPLACE INTO ApiSetting(KeyName, KeyValue) VALUES ('FtpHost', '" & host & "'),('FtpEnableSsl', '" & If(enableSsl, "1", "0") & "');")

        '    Using con As New SQLiteConnection(
        '    "Data Source=" & Application.StartupPath & "\ExPosOffile.db3;Version=3;"
        ')
        '        con.Open()

        '        Using cmd As New SQLiteCommand("
        '        CREATE TABLE IF NOT EXISTS AppSetting
        '        (
        '            KeyName TEXT PRIMARY KEY,
        '            KeyValue TEXT
        '        );
        '    ", con)
        '            cmd.ExecuteNonQuery()
        '        End Using

        '        Using cmd As New SQLiteCommand("
        '        INSERT OR REPLACE INTO AppSetting(KeyName, KeyValue)
        '        VALUES
        '        ('FtpHost', @Host),
        '        ('FtpEnableSsl', @Ssl);", con)

        '            cmd.Parameters.AddWithValue("@Host", host)
        '            cmd.Parameters.AddWithValue("@Ssl", If(enableSsl, "1", "0"))
        '            cmd.ExecuteNonQuery()

        '        End Using
        '    End Using

    End Sub
    Private Function GetFtpSettingSQLite() As (Host As String, EnableSsl As Boolean)

        Try
            If Chk_Db_Off("SELECT  KeyName FROM ApiSetting Limit 1") = False Then
                Dim CrSql_ As String = "CREATE TABLE IF NOT EXISTS ApiSetting(KeyName TEXT PRIMARY KEY,KeyValue TEXT);"
                If CreateTBL_Off(CrSql_) = False Then
                    MsgBox("Erorr")
                    End
                End If
            End If
            Dim host As String = GetID_to_String_off("SELECT KeyValue  FROM ApiSetting   WHERE KeyName = 'FtpHost' Limit 1")
            Dim ssl As Boolean = (GetID_to_String_off("SELECT KeyValue  FROM ApiSetting   WHERE KeyName = 'FtpEnableSsl' Limit 1") = "1")

            '    Using con As New SQLiteConnection(
            '    "Data Source=" & Application.StartupPath & "\ExPosOffile.db3;Version=3;"
            ')
            '        con.Open()

            '        Using cmd As New SQLiteCommand("
            '        CREATE TABLE IF NOT EXISTS AppSetting
            '        (
            '            KeyName TEXT PRIMARY KEY,
            '            KeyValue TEXT
            '        );
            '    ", con)
            '            cmd.ExecuteNonQuery()
            '        End Using

            '        Dim host As String = ""
            '        Dim ssl As Boolean = False

            '        Using cmd As New SQLiteCommand("
            '        SELECT KeyName, KeyValue
            '        FROM AppSetting
            '        WHERE KeyName IN ('FtpHost','FtpEnableSsl');
            '    ", con)

            '            Using rd = cmd.ExecuteReader()
            '                While rd.Read()
            '                    If rd("KeyName").ToString() = "FtpHost" Then
            '                        host = rd("KeyValue").ToString()
            '                    ElseIf rd("KeyName").ToString() = "FtpEnableSsl" Then
            '                        ssl = (rd("KeyValue").ToString() = "1")
            '                    End If
            '                End While
            '            End Using

            '        End Using

            Return (host, ssl)

            'End Using

        Catch
            Return ("", False)
        End Try

    End Function

End Module
