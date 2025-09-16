Imports System.ComponentModel
Imports System.Data.SqlClient
Imports System.IO
Imports System.IO.Compression
Imports System.Net
Imports System.Text
Imports System.Text.RegularExpressions
Imports Microsoft.VisualBasic.FileIO

Public Class Form1
    Public sf_SrvPcPwd As String
    Public New_fileName As String
    Private Item_row_limit As Integer = 0
    'Public Sub SqLite_IniCopy(ByVal tp As String)
    '    SrvIPAddress = SrvAddress.Replace("-", ".")
    '    wSrvAddress = KeyHide(SrvAddress).Replace("/", "£")
    '    wSrvPassword = KeyHide(SrvPassword).Replace("/", "£")
    '    wDbName = KeyHide(DbName).Replace("/", "£")

    '    Dim SrvC As String = "DATA SOURCE=" & SrvAddress & ",1433;Initial Catalog = " & DbName & ";User Id =sa; Password = " & SrvPassword & ";"
    '    Dim SConn As New SqlConnection(SrvC)

    '    Dim RtnStr As String = FillCopy_SqLite_Stock("TblStock", RegKey, SConn, tp)
    '    If RtnStr <> "" Then
    '        FillCopy_SqLite_Stock("TblStock", RegKey, SConn, tp)
    '    End If
    'End Sub
    Public Sub SqLite_IniCopy(ByVal tp As String)
        SrvIPAddress = SrvAddress.Replace("-", ".")
        wSrvAddress = KeyHide(SrvAddress).Replace("/", "£")
        wSrvPassword = KeyHide(SrvPassword).Replace("/", "£")
        wDbName = KeyHide(DbName).Replace("/", "£")

        Dim SrvC As String = "DATA SOURCE=" & SrvAddress & ",1433;Initial Catalog = " & DbName & ";User Id =sa; Password = " & SrvPassword & ";MultipleActiveResultSets=True;"
        Dim SConn As New SqlConnection(SrvC)
        Dim isWork As Boolean = False
        Dim rCount As Integer = 0
        Dim iniLoad As Boolean = False
        Try
            Dim qySql As String = " and Store = N'" & tp & "'"
            rCount = GetString_to_IDConn("Select Count(AID) From TblStock Where rKey = '" & RegKey & "'" + qySql, SConn)
            iniLoad = True
        Catch ex As Exception
            iniLoad = False
        End Try

        If iniLoad = False Then
            Try
                Dim qySql As String = " and Store = N'" & tp & "'"
                rCount = GetString_to_IDConn("Select Count(AID) From TblStock Where rKey = '" & RegKey & "'" + qySql, SConn)
            Catch ex As Exception
            End Try
        End If

        If rCount > Item_row_limit Then
            If DownCsvToPc(SrvAddress, DbName, SrvPassword, RegKey, tp) = "" Then
                isWork = CsvToDataTable("StockFromMyStore_" & RegKey & ".txt")
            End If
        End If
        If isWork = False Then
            Dim RtnStr As String = FillCopy_SqLite_Stock("TblStock", RegKey, SConn, tp)
            If RtnStr <> "" Then
                If DownCsvToPc(SrvAddress, DbName, SrvPassword, RegKey, tp) = "" Then
                    isWork = CsvToDataTable("StockFromMyStore_" & RegKey & ".txt")
                End If
                If isWork = False Then
                    RtnStr = FillCopy_SqLite_Stock("TblStock", RegKey, SConn, tp)
                End If
            End If
        End If
        'Dim Qry_Store As String = "http://" & SrvIPAddress & ":8090/api/SpleshData/getStore/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey
        'StoreList = RtnStoreList(Qry_Store, tp)
    End Sub
    Private Sub BackgroundWorker2_DoWork(sender As Object, e As DoWorkEventArgs) Handles BackgroundWorker2.DoWork
        SqLite_IniCopy(e.Argument)
    End Sub

    Private Sub BackgroundWorker2_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles BackgroundWorker2.RunWorkerCompleted
        'If System.IO.File.Exists(Application.StartupPath & "\Cloud_Sqlite_OthStore.exe") Then Process.Start(Application.StartupPath & "\Cloud_Sqlite_OthStore.exe", StoreList)
        End
    End Sub

    Public Function FillCopy_SqLite_Stock(ByVal TblName As String, ByVal rkey As String, ByVal conn_ As SqlConnection, ByVal st As String) As String
        'Dim qylite As String = ""
        Dim qySql As String = ""
        If st <> "" Then
            'qylite = " Where Store = '" & st & "'"
            qySql = " and Store = N'" & st & "'"
        End If
        Try

            Dim SLite As String = "Select Barcode,StockName,Catg,Qty,Reorder,Store,UName,CrStd,sUName,D1,D2,D3," &
       "SPrice1,SPrice2,SPrice3,Su2Price1,Su2Price2,Su2Price3,Su3Price1,Su3Price2,Su3Price3,Su4Price1,Su4Price2,Su4Price3," &
        "FSPrice1,FSPrice2,FSPrice3,FSu2Price1,FSu2Price2,FSu2Price3,FSu3Price1,FSu3Price2,FSu3Price3,FSu4Price1," &
        "FSu4Price2,FSu4Price3,SubCatg,BrdnName,isConversion,isConsign,isIMEI From TblStock Where rKey = '" & rkey & "'" + qySql
            '   isConversion,isConsign,isIMEI
            'Dim QQ As String = "AID,Barcode,StockName,Catg,Qty,Reorder,UName,sUName,Store,PackSize,CrStd,"
            'QQ = QQ + "ISNULL(D1,0) As D1,ISNULL(D2,0) As D2,ISNULL(D3,0) As D3,"
            'QQ = QQ + "S.SPrice1,S.SPrice2,S.SPrice3,S.Su2Price1,S.Su2Price2,S.Su2Price3,S.Su3Price1,S.Su3Price2,S.Su3Price3,S.Su4Price1,S.Su4Price2,S.Su4Price3,"
            'QQ = QQ + "S.FSPrice1,S.FSPrice2,S.FSPrice3,S.FSu2Price1,S.FSu2Price2,S.FSu2Price3,S.FSu3Price1,S.FSu3Price2,S.FSu3Price3,S.FSu4Price1,S.FSu4Price2,S.FSu4Price3,"
            'QQ = QQ + "ISNULL((Select Top(1) D.Price from TblPurchase As D where D.Barcode = S.Barcode and D.Store = S.Store and rKey = '" + rkey + "' Order By AID DESC),0) As Price,"
            'QQ = QQ + "0 As FPrice"
            'Dim str As String = "Select " + QQ + " From TblStock As S Where rKey = '" & rkey & "'" + qySql

            Dim ds As New DataSet
            ds = New DataSet()
            Dim da As SqlDataAdapter
            da = New SqlDataAdapter(SLite, conn_)
            da.Fill(ds, "A")
            Dim dt As DataTable = ds.Tables("A")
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
        Me.WindowState = FormWindowState.Minimized
        GetConfig()
        If RegKey = "" Or DbName = "" Or SrvAddress = "" Or SrvPassword = "" Then
            End
        End If
        SrvIPAddress = SrvAddress.Replace("-", ".")
        Dim g_ = ChkOwner()
        Dim App_D() As String = g_.Split("£")
        Dim Store As String = App_D(0)
        sf_SrvPcPwd = App_D(1)
        Item_row_limit = ChangeNumber(App_D(2))
        BackgroundWorker2.RunWorkerAsync(Store)
    End Sub
    Private Function ChkOwner() As String
        Dim AA As String = Command()
        Return AA ' "Main Store" '
    End Function

    Private Function DownCsvToPc(ByVal srv As String, ByVal db As String, ByVal pwd As String, ByVal rKey As String, ByVal store As String) As String
        Try
            Dim pth As String = "D:^Share" ' Cloud ထဲ က share folder တွေကို D:/ ထဲ တစ်ပုံစံတည်း ထားရန်
            Dim Qry_ As String = "http://" & SrvIPAddress & ":8090/api/RptData/DownCsvToPc_API/" & srv & "/" & pwd & "/" &
                db & "/" & store & "/" & RegKey & "/" & pth
            Dim dt As DataTable
            dt = Api_DtTable(Qry_)
            If dt.Rows().Count > 0 Then
                Dim g As String = dt.Rows(0).Item("AID")
                If g = "" Then
                    'sf_SrvPcPwd
                    Try
                        Dim file_name As String = Application.StartupPath & "\" & "StockFromMyStore_" + rKey + ".zip"
                        If File.Exists(file_name) Then
                            IO.File.Delete(file_name)
                        End If
                        Dim host As String = "ftp://" & SrvIPAddress & ":21/" & "StockFromMyStore_" + rKey + ".zip"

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

                        'Dim zipPath As String = Application.StartupPath & "\" & zip_File ' "c:\example\result.zip"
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

                    ' Read rows
                    While Not parser.EndOfData
                        Dim fields As String() = parser.ReadFields()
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
                                If j = Clm_Count Then
                                    Add_Dta = Add_Dta & "'" & .Rows(k).Item(j) & "','" & MMWords(.Rows(k).Item("StockName")) & "'"
                                Else
                                    Add_Dta = Add_Dta & "'" & .Rows(k).Item(j) & "',"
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
