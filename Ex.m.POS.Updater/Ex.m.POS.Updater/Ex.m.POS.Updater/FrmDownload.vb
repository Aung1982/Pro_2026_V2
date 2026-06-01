Imports System.ComponentModel
Imports System.IO
Imports System.Net
Imports System.IO.Compression

Public Class FrmDownload
    Private AppData As String
    'Private Upd_Complete As Boolean
    Private New_fileName As String
    Dim sf_versionNew As String
    Private Sub BackgroundWorker2_DoWork(sender As Object, e As DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        DoUpdate()
    End Sub
    Private Sub DoUpdate()
        Try
            Dim App_D() As String = AppData.Split("£")
            Dim host As String = App_D(0)
            Dim zip_File As String = App_D(1)
            sf_versionNew = App_D(2)
            Dim UName As String = App_D(3)
            Dim pwd As String = App_D(4)
            Dim isSSL As String = App_D(5)
            Dim FtpEnableSsl As Boolean = False
            If isSSL = "1" Then FtpEnableSsl = True
            Dim file_name As String = Application.StartupPath & "\" & zip_File
            If File.Exists(file_name) Then
                IO.File.Delete(file_name)
            End If
            'New
            BackgroundWorker1.ReportProgress(10)

            Dim localFile As String = Path.Combine(Application.StartupPath, zip_File)
            Dim ftpwebrequest As FtpWebRequest = DirectCast(WebRequest.Create(host), FtpWebRequest)

            ftpwebrequest.Credentials = New NetworkCredential(UName, pwd)
            ftpwebrequest.Method = WebRequestMethods.Ftp.DownloadFile
            ftpwebrequest.Timeout = 100000
            ftpwebrequest.ReadWriteTimeout = 100000
            ftpwebrequest.EnableSsl = FtpEnableSsl
            ftpwebrequest.UsePassive = True
            ftpwebrequest.UseBinary = True
            ftpwebrequest.KeepAlive = False

            Using ftpwebres As FtpWebResponse = CType(ftpwebrequest.GetResponse(), FtpWebResponse)
                Using ftpstream As Stream = ftpwebres.GetResponseStream()
                    BackgroundWorker1.ReportProgress(50)
                    Using ftpfilestream As FileStream = File.Create(localFile)
                        Dim buff(8192) As Byte
                        Dim bytesread As Integer
                        Do
                            bytesread = ftpstream.Read(buff, 0, buff.Length)
                            If bytesread > 0 Then
                                ftpfilestream.Write(buff, 0, bytesread)
                            End If
                        Loop While bytesread > 0
                    End Using
                End Using
            End Using

            Dim f_path As String = Path.GetFileNameWithoutExtension(Application.StartupPath & "\" & zip_File)
            oldfiledelete_folder(f_path)
            BackgroundWorker1.ReportProgress(60)
            Dim zipPath As String = Application.StartupPath & "\" & zip_File ' "c:\example\result.zip"
            Dim extractPath As String = Application.StartupPath & "\" & f_path  ' "c:\example\extract"
            ZipFile.ExtractToDirectory(zipPath, extractPath)

            BackgroundWorker1.ReportProgress(70)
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

            End Try

            BackgroundWorker1.ReportProgress(90)
            oldfiledelete_folder(f_path)
            BackgroundWorker1.ReportProgress(100)
        Catch ex As Exception
            MsgBox("error: " & ex.Message)
        End Try
    End Sub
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
    Private Sub BackgroundWorker2_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        'DoComplete()
        'RegDemo()
        MsgBox("Excellent mPOS Update Complete!")
        If System.IO.File.Exists(Application.StartupPath & "\Ex.m.POS_PRO.exe") Then Process.Start(Application.StartupPath & "\Ex.m.POS_PRO.exe")
        End
    End Sub


    Private Sub FrmDownload_Load(sender As Object, e As EventArgs) Handles Me.Load
        New_fileName = ""
        AppData = ChkOwner() ' "ftp://150.95.90.77:21/E-SELLER(v4 24-02-25).zip£E-SELLER(v4 24-02-25).zip£1.2.0.4££muuvingForwuat@2024"
        Dim App_() As String = AppData.Split("£")
        If App_.Count < 1 Then
            MsgBox("Update လုပ်ရန် file မစုံပါ, Call to excellent.")
            End
        End If
        Timer1.Start()

    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Timer1.Stop()
        BackgroundWorker1.RunWorkerAsync()
    End Sub

    Private Sub BackgroundWorker1_ProgressChanged(sender As Object, e As ProgressChangedEventArgs) Handles BackgroundWorker1.ProgressChanged
        ProgressBar1.Value = e.ProgressPercentage
        If e.ProgressPercentage = 10 Then
            Label5.Text = "Downloading..........(" & e.ProgressPercentage & "%)"
        Else
            Label5.Text = "Updating..........(" & e.ProgressPercentage & "%)"
        End If
    End Sub

    Private Function ChkOwner() As String
        Dim AA As String = Command()
        Return AA ' "ftp://150.95.90.71:21/Ex.m.POS(0.4) 11-06-25.zip£/Ex.m.POS(0.4) 11-06-25.zip£1.0.1.0.4£Administrator£2025StdVersionUpgr@deServerLucky" 'AA

    End Function


    'Private Sub DoUpdate()
    '    Try
    '        Dim App_D() As String = AppData.Split("£")
    '        Dim host As String = App_D(0)
    '        Dim zip_File As String = App_D(1)
    '        sf_versionNew = App_D(2)
    '        Dim UName As String = App_D(3)
    '        Dim pwd As String = App_D(4)
    '        Dim isSSL As String = App_D(5)
    '        Dim FtpEnableSsl As Boolean = False
    '        If isSSL = "1" Then FtpEnableSsl = True
    '        Dim file_name As String = Application.StartupPath & "\" & zip_File
    '        If File.Exists(file_name) Then
    '            IO.File.Delete(file_name)
    '        End If
    '        'New
    '        BackgroundWorker1.ReportProgress(10)

    '        Dim localFile As String = Path.Combine(Application.StartupPath, zip_File)
    '        Dim ftpwebrequest As FtpWebRequest = DirectCast(WebRequest.Create(host), FtpWebRequest)

    '        ftpwebrequest.Credentials = New NetworkCredential(UName, pwd)
    '        ftpwebrequest.Method = WebRequestMethods.Ftp.DownloadFile
    '        ftpwebrequest.Timeout = 100000
    '        ftpwebrequest.ReadWriteTimeout = 100000
    '        ftpwebrequest.EnableSsl = FtpEnableSsl
    '        ftpwebrequest.UsePassive = True
    '        ftpwebrequest.UseBinary = True
    '        ftpwebrequest.KeepAlive = False

    '        Using ftpwebres As FtpWebResponse = CType(ftpwebrequest.GetResponse(), FtpWebResponse)
    '            Using ftpstream As Stream = ftpwebres.GetResponseStream()
    '                BackgroundWorker1.ReportProgress(50)
    '                Using ftpfilestream As FileStream = File.Create(localFile)
    '                    Dim buff(8192) As Byte
    '                    Dim bytesread As Integer
    '                    Do
    '                        bytesread = ftpstream.Read(buff, 0, buff.Length)
    '                        If bytesread > 0 Then
    '                            ftpfilestream.Write(buff, 0, bytesread)
    '                        End If
    '                    Loop While bytesread > 0
    '                End Using
    '            End Using
    '        End Using
    '        Dim f_path As String = Path.GetFileNameWithoutExtension(Application.StartupPath & "\" & zip_File)
    '        oldfiledelete_folder(f_path)
    '        BackgroundWorker1.ReportProgress(60)
    '        Dim zipPath As String = Application.StartupPath & "\" & zip_File ' "c:\example\result.zip"
    '        Dim extractPath As String = Application.StartupPath & "\" & f_path  ' "c:\example\extract"
    '        ZipFile.ExtractToDirectory(zipPath, extractPath)

    '        BackgroundWorker1.ReportProgress(70)
    '        NewName_folder(f_path)
    '        Dim AF_Name() As String = New_fileName.Split("£")
    '        For i As Integer = 0 To AF_Name.Count - 1
    '            Dim nf_name As String = Application.StartupPath & "\" & AF_Name(i)
    '            If File.Exists(nf_name) Then
    '                IO.File.Delete(nf_name)
    '            End If
    '        Next

    '        Dim files() As String = IO.Directory.GetFiles(Application.StartupPath & "\" & f_path)
    '        For Each sFile As String In files
    '            If File.Exists(sFile) Then
    '                Dim fi As New IO.FileInfo(sFile)
    '                Dim f_name As String = Path.GetFileName(sFile)
    '                fi.CopyTo(Application.StartupPath & "\" & f_name, True)
    '            End If
    '        Next
    '        Try
    '            Dim sourcepath As String = Application.StartupPath & "\" & f_path
    '            Dim DestPath As String = Application.StartupPath
    '            Dim di = New DirectoryInfo(sourcepath)
    '            If Directory.Exists(sourcepath) Then
    '                For Each fi In di.EnumerateFileSystemInfos()
    '                    If (fi.Attributes) = FileAttributes.Directory Then
    '                        FileIO.FileSystem.CopyDirectory(fi.FullName, DestPath, True)
    '                    End If
    '                Next
    '            End If
    '        Catch ex As Exception

    '        End Try

    '        BackgroundWorker1.ReportProgress(90)
    '        oldfiledelete_folder(f_path)
    '        BackgroundWorker1.ReportProgress(100)
    '    Catch ex As Exception
    '        MsgBox("error: " & ex.Message)
    '    End Try
    'End Sub
End Class