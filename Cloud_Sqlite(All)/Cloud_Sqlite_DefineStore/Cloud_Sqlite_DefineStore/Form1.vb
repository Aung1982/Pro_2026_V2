Imports System.ComponentModel
Imports System.IO
Imports System.IO.Compression
Imports System.Net
Imports System.Security.Cryptography
Imports System.Text
Imports System.Text.RegularExpressions
Imports Microsoft.VisualBasic.FileIO
Imports Newtonsoft.Json.Linq

Public Class Form1
    Public sf_SrvPcPwd As String
    Public New_fileName As String
    Private Item_row_limit As Integer = 0
    Public ApiUrl As String = ""
    Public Sub SqLite_IniCopy(ByVal tp As String)
        SrvIPAddress = SrvAddress.Replace("-", ".")
        wSrvAddress = KeyHide(SrvAddress).Replace("/", "£")

        Dim isWork As Boolean = False
        Dim rCount As Integer = 0
        Dim iniLoad As Boolean = False
        Try
            'rCount = GetDataFromApi("http://" & ApiUrl & "/api/Global/RCount/" & DbName & "/" & RegKey & "/" & tp)
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("Store") = tp
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Global/RCount_2", jsonToSend, ApiUrl)
            If api.Success Then
                rCount = ChangeNumber(api.val_1)
            End If

            iniLoad = True
        Catch ex As Exception
            iniLoad = False
        End Try

        If iniLoad = False Then
            Try

                Dim jsonObject As New JObject()
                jsonObject("RegKey") = RegKey
                jsonObject("Store") = tp
                Dim jsonToSend As String = jsonObject.ToString()
                Dim dt As DataTable
                Dim api As ApiResult = PostJsonToApi_DT("Global/RCount_2", jsonToSend, ApiUrl)
                If api.Success Then
                    rCount = ChangeNumber(api.val_1)
                End If
            Catch ex As Exception
            End Try
        End If

        If rCount > Item_row_limit Then
            If DownCsvToPc(SrvAddress, DbName, RegKey, tp) = "" Then '   If DownCsvToPc(SrvAddress, DbName, SrvPassword, RegKey, tp) = "" Then
                isWork = CsvToDataTable("StockFromMyStore_" & RegKey & ".txt")
            End If
        End If
        If isWork = False Then
            Dim RtnStr As String = FillCopy_SqLite_Stock("TblStock", RegKey, tp)
            If RtnStr <> "" Then
                If DownCsvToPc(SrvAddress, DbName, RegKey, tp) = "" Then
                    isWork = CsvToDataTable("StockFromMyStore_" & RegKey & ".txt")
                End If
                If isWork = False Then
                    RtnStr = FillCopy_SqLite_Stock("TblStock", RegKey, tp)
                End If
            End If
        End If
    End Sub
    Private Sub BackgroundWorker2_DoWork(sender As Object, e As DoWorkEventArgs) Handles BackgroundWorker2.DoWork
        SqLite_IniCopy(e.Argument)
    End Sub

    Private Sub BackgroundWorker2_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles BackgroundWorker2.RunWorkerCompleted
        'If System.IO.File.Exists(Application.StartupPath & "\Cloud_Sqlite_OthStore.exe") Then Process.Start(Application.StartupPath & "\Cloud_Sqlite_OthStore.exe", StoreList)
        End
    End Sub

    Public Function FillCopy_SqLite_Stock(ByVal TblName As String, ByVal rkey As String, ByVal st As String) As String

        Dim qySql As String = "All"
        If st <> "" Then
            qySql = st
        End If
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("Store") = qySql
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Global/sp_GetStockForAppStart_dt_2", jsonToSend, ApiUrl)
            If api.Success Then
                dt = api.Table
                Dim DelSq As String = "Delete From " & TblName '& qylite
                If CreateTBL_Off(DelSq) = True Then
                    If dt.Rows.Count > 0 Then
                        Dim ClmName As String = ""
                        Dim Clm_Count As Integer = dt.Columns.Count - 1
                        For i As Integer = 0 To Clm_Count
                            ClmName = ClmName & dt.Columns(i).ColumnName
                            If i <> Clm_Count Then
                                ClmName = ClmName & ","
                            End If
                        Next
                        ClmName = ClmName & ",SrtSName"
                        Dim Ins_1 As String = "Insert Into " & TblName & " (" & ClmName & ") values "
                        For k As Integer = 0 To dt.Rows.Count - 1
                            Dim Add_Dta As String = "("
                            For j As Integer = 0 To Clm_Count
                                With dt
                                    If j = Clm_Count Then
                                        Add_Dta = Add_Dta & "'" & .Rows(k).Item(j) & "','" & MMWords(.Rows(k).Item("StockName")) & "'"
                                    Else
                                        Add_Dta = Add_Dta & "'" & .Rows(k).Item(j) & "',"
                                    End If
                                End With
                            Next
                            If k = dt.Rows.Count - 1 Then
                                Add_Dta = Add_Dta & ");"
                            Else
                                Add_Dta = Add_Dta & "),"
                            End If
                            Ins_1 = Ins_1 & Add_Dta
                        Next
                        CreateTBL_Off(Ins_1)
                    End If
                End If
            End If
            Return ""
        Catch Ex As Exception
            Return TblName
        End Try
    End Function
    Public Function MMWords(ByVal str As String) As String
        Dim A1 As String = "[\u1000-\u1021]\u103A"
        Dim A2 As String = "[\u1000-\u1021]\u103A\u1037"
        Dim A3 As String = "[\u1000-\u1021]\u1037\u103A"
        Dim A4 As String = "[\u1000-\u1021]\u1039"
        Dim A5 As String = "[^က-အ၀-၉a-zA-Z0-9]"
        Dim n_Str As String = Regex.Replace(str, A1, "")
        n_Str = Regex.Replace(n_Str, A2, "")
        n_Str = Regex.Replace(n_Str, A3, "")
        n_Str = Regex.Replace(n_Str, A4, "")
        n_Str = Regex.Replace(n_Str, A5, "")
        Return n_Str
    End Function

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim mm As String = MMWords("မြန်မာလို ပစ္စည်း")
        Me.WindowState = FormWindowState.Minimized
        GetConfig()
        If RegKey = "" Or DbName = "" Or SrvAddress = "" Then
            MsgBox("Invalid register for Stock Download!")
            End
        End If
        Dim chk_api As String = GetID_to_String_off("Select  Valx From TblConfig Where Title = 'ApiLink' LIMIT 1")
        'If chk_api = "" Then
        '    CreateTBL_Off("Insert Into TblConfig (Title,Valx) values ('ApiLink','" & ApiUrl & "');")
        'Else
        '    CreateTBL_Off("Update TblConfig Set Valx = '" & ApiUrl & "' Where Title = 'ApiLink';")
        'End If
        SrvIPAddress = SrvAddress.Replace("-", ".")
        If chk_api <> "" Then
            ApiUrl = chk_api
        Else
            ApiUrl = SrvAddress.Trim & ":7070"
        End If

        Dim g_ = ChkOwner()
        Dim App_D() As String = g_.Split("£")
        Dim Store As String = App_D(0)
        sf_SrvPcPwd = App_D(1)
        Item_row_limit = ChangeNumber(App_D(2))
        InitApiBaseUrlClient(ApiUrl, "/api/Splesh/TestApi/" & DbName)
        'Dim a As String = HttpPrefix
        InitFtpSetting()
        BackgroundWorker2.RunWorkerAsync(Store)
    End Sub
    Private Function ChkOwner() As String
        Dim AA As String = Command()
        Return AA '"Main Store£2026@ProTesting£4600"
    End Function

    Private Function DownCsvToPc(ByVal srv As String, ByVal db As String, ByVal rKey As String, ByVal store As String) As String
        Try
            Dim pth As String = "D:^Share" ' Cloud ထဲ က share folder တွေကို D:/ ထဲ တစ်ပုံစံတည်း ထားရန်
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("SrvName") = srv
            jsonObject("DbName") = db
            jsonObject("Store") = store
            jsonObject("Path") = pth
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Global/DownCsvToPc_API_2", jsonToSend, ApiUrl)
            If api.Success Then
                dt = api.Table
            End If
            If dt.Rows().Count > 0 Then
                Dim g As String = dt.Rows(0).Item("AID")
                If g = "" Then
                    'sf_SrvPcPwd
                    Try
                        Dim file_name As String = Application.StartupPath & "\" & "StockFromMyStore_" + rKey + ".zip"
                        If File.Exists(file_name) Then
                            IO.File.Delete(file_name)
                        End If
                        'Dim host As String = "ftp://" & SrvIPAddress & ":21/" & "StockFromMyStore_" + rKey + ".zip"
                        Dim host As String = FtpHost.TrimEnd("/"c) & "/" & "StockFromMyStore_" + rKey + ".zip"

                        Dim ftpwebrequest As FtpWebRequest = DirectCast(WebRequest.Create(host), FtpWebRequest)
                        ftpwebrequest.Credentials = New NetworkCredential("Administrator", sf_SrvPcPwd)
                        ftpwebrequest.Method = WebRequestMethods.Ftp.DownloadFile
                        ftpwebrequest.Timeout = "100000"
                        Dim ftpwebres As FtpWebResponse = CType(ftpwebrequest.GetResponse(), FtpWebResponse)
                        Dim ftpstream As Stream = ftpwebres.GetResponseStream()

                        Dim ftpfilestream As FileStream = File.Create(file_name) 'savefildlg.FileName)
                        Dim buff(1024) As Byte
                        Dim bytesread As Integer = 0
                        While True
                            bytesread = ftpstream.Read(buff, 0, buff.Length)
                            If (bytesread = 0) Then Exit While
                            ftpfilestream.Write(buff, 0, bytesread)
                        End While
                        ftpfilestream.Close()

                        Dim f_path As String = Path.GetFileNameWithoutExtension(file_name)
                        oldfiledelete_folder(f_path)
                        Dim extractPath As String = Application.StartupPath & "\" & f_path  ' "c:\example\extract"
                        ZipFile.ExtractToDirectory(file_name, extractPath)

                        NewName_folder(f_path)
                        Dim AF_Name() As String = New_fileName.Split("£")
                        For i As Integer = 0 To AF_Name.Count - 1
                            Dim nf_name As String = Application.StartupPath & "\" & AF_Name(i)
                            If File.Exists(nf_name) Then
                                IO.File.Delete(nf_name)
                            End If
                        Next
                        Dim files() As String = IO.Directory.GetFiles(Application.StartupPath & "\" & f_path)
                        For Each sFile As String In files
                            If File.Exists(sFile) Then
                                Dim fi As New IO.FileInfo(sFile)
                                Dim f_name As String = Path.GetFileName(sFile)
                                fi.CopyTo(Application.StartupPath & "\" & f_name, True)
                            End If
                        Next
                        Try
                            Dim sourcepath As String = Application.StartupPath & "\" & f_path
                            Dim DestPath As String = Application.StartupPath
                            Dim di = New DirectoryInfo(sourcepath)
                            If Directory.Exists(sourcepath) Then
                                For Each fi In di.EnumerateFileSystemInfos()
                                    If (fi.Attributes) = FileAttributes.Directory Then
                                        FileIO.FileSystem.CopyDirectory(fi.FullName, DestPath, True)
                                    End If
                                Next
                            End If
                        Catch ex As Exception
                            Return ex.Message
                        End Try
                        oldfiledelete_folder(f_path)
                        Return ""
                    Catch ex As Exception
                        Return ex.Message
                    End Try
                Else
                    Return g
                End If
            Else
                Return ""
            End If
        Catch ex As Exception
            Return "TblStock"
        End Try
    End Function
    Private Sub NewName_folder(ByVal path_ As String)
        Try
            New_fileName = ""
            Dim folder As String = Application.StartupPath & "\" & path_
            Dim di = New DirectoryInfo(folder)
            If Directory.Exists(folder) Then
                For Each fi In di.EnumerateFileSystemInfos()
                    Dim f_name As String = Path.GetFileName(fi.FullName)
                    New_fileName = New_fileName & f_name & "£"
                Next
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub oldfiledelete_folder(ByVal path_ As String)
        Try
            Dim folder As String = Application.StartupPath & "\" & path_
            If Directory.Exists(folder) Then
                Directory.Delete(folder, True)
            End If
            If Directory.Exists(folder) Then
                System.IO.Directory.Delete(folder, True)
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Function IsDashValue(ByVal v As String) As Boolean
        v = If(v, "").Trim()
        Return v <> "" AndAlso v.Replace("-", "") = ""
    End Function

    Private Function IsValidNumber(ByVal v As String) As Boolean
        Dim d As Decimal
        Return Decimal.TryParse(v, d)
    End Function

    Private Function SqlSafe(ByVal v As Object) As String
        Return If(v, "").ToString().Replace("'", "''")
    End Function
    Public Function CsvToDataTable(ByVal csvPath As String) As Boolean
        Try
            '   Dim pth As String = "StockFromMyStore_mPosReg4917.txt"
            Dim dt As New DataTable()
            Using sr As New StreamReader(csvPath, Encoding.UTF8)
                Using parser As New TextFieldParser(sr)
                    parser.TextFieldType = FieldType.Delimited
                    parser.SetDelimiters("'")
                    parser.HasFieldsEnclosedInQuotes = True

                    ' Read headers
                    If Not parser.EndOfData Then
                        Dim headers As String() = parser.ReadFields()
                        If headers.Length > 1 Then
                            For Each header As String In headers
                                dt.Columns.Add(header.Trim())
                            Next
                        Else
                            Return False
                        End If
                    End If

                    '' Read rows
                    'While Not parser.EndOfData
                    '    Dim fields As String() = parser.ReadFields()
                    '    dt.Rows.Add(fields)
                    'End While
                    ' Read rows
                    While Not parser.EndOfData
                        Dim fields As String() = parser.ReadFields()

                        If fields Is Nothing OrElse fields.Length <> dt.Columns.Count Then
                            Continue While
                        End If

                        ' AID / Barcode / StockName / Qty စစ်မယ်
                        Dim aid As String = fields(0).Trim()
                        Dim barcode As String = fields(1).Trim()
                        Dim stockName As String = fields(2).Trim()
                        Dim qty As String = fields(4).Trim()

                        If IsDashValue(aid) OrElse Not IsValidNumber(aid) Then Continue While
                        If IsDashValue(barcode) OrElse barcode = "" Then Continue While
                        If IsDashValue(stockName) OrElse stockName = "" Then Continue While
                        If IsDashValue(qty) OrElse Not IsValidNumber(qty) Then Continue While

                        dt.Rows.Add(fields)
                    End While
                End Using
            End Using

            Dim DelSq As String = "Delete From TblStock" '& qylite
            If CreateTBL_Off(DelSq) = True Then
                If dt.Rows.Count > 0 Then
                    Dim ClmName As String = ""
                    Dim Clm_Count As Integer = dt.Columns.Count - 1
                    For i As Integer = 0 To Clm_Count
                        ClmName = ClmName & dt.Columns(i).ColumnName
                        If i <> Clm_Count Then
                            ClmName = ClmName & ","
                        End If
                    Next
                    ClmName = ClmName & ",SrtSName"
                    Dim Add_Dta As String = ""
                    Dim Ins_1 As String = "Insert Into TblStock (" & ClmName & ") values "
                    Dim LastData As Boolean = False
                    For k As Integer = 0 To dt.Rows.Count - 1
                        For j As Integer = 0 To Clm_Count
                            With dt

                                If j = 0 Then Add_Dta = Add_Dta & "("
                                'If j = Clm_Count Then
                                '    Add_Dta = Add_Dta & "'" & .Rows(k).Item(j) & "','" & MMWords(.Rows(k).Item("StockName")) & "'"
                                'Else
                                '    Add_Dta = Add_Dta & "'" & .Rows(k).Item(j) & "',"
                                'End If
                                If j = Clm_Count Then
                                    Add_Dta = Add_Dta & "'" & SqlSafe(.Rows(k).Item(j)) & "','" & SqlSafe(MMWords(.Rows(k).Item("StockName"))) & "'"
                                Else
                                    Add_Dta = Add_Dta & "'" & SqlSafe(.Rows(k).Item(j)) & "',"
                                End If
                            End With
                        Next

                        If ((k Mod 500) = 0 And k <> 0) Then
                            Add_Dta = Add_Dta & ");"
                            CreateTBL_Off(Ins_1 & Add_Dta)
                            Add_Dta = ""
                        Else
                            If k = dt.Rows.Count - 1 Then
                                Add_Dta = Add_Dta & ");"
                            Else
                                Add_Dta = Add_Dta & "),"
                            End If
                        End If
                        If k = dt.Rows.Count - 1 Then
                            LastData = True
                        End If
                    Next
                    If LastData = True And Add_Dta <> "" Then CreateTBL_Off(Ins_1 & Add_Dta)
                Else
                    CreateTBL_Off(DelSq)
                End If
            End If
            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function
End Class
