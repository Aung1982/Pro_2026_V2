Imports System.IO
Imports System.Net
Imports System.Threading

Public Class UCBonus
    Dim U As UCBonus
    Dim gUrl() As String
    Dim gTitle() As String
    Dim gimg() As String
    Public Sub loadIni()
        Me.Cursor = Cursors.WaitCursor
        LoadPreData()
    End Sub
    Public Sub New()
        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
            'Throw New Exception("UCRegisterItem must be created on STA thread")
            Exit Sub
        End If
        InitializeComponent()
        U = Me
    End Sub
    Private Sub DownImg(ByVal img As String, ByVal pwd_ As String)
        Dim Path_ As String = Application.StartupPath & "\InfoBanner"
        Try
            If Not Directory.Exists(Path_) Then
                Directory.CreateDirectory(Path_)
            End If
        Catch ex As Exception
            MsgBox("Openfilelocation ကို full permission ပေးဖို့လိုပါသည်။ Excellent ကို ဆက်သွယ်ပါ။")
        End Try
        Try
            Dim host As String = "ftp://150.95.88.225:21/" & img
            If Not File.Exists(Path_ & "\" & img) Then
                'Download
                Dim ftpwebrequest As FtpWebRequest = DirectCast(WebRequest.Create(host), FtpWebRequest)
                ftpwebrequest.Credentials = New NetworkCredential("Administrator", pwd_)
                ftpwebrequest.Method = WebRequestMethods.Ftp.DownloadFile
                ftpwebrequest.Timeout = "100000"
                Dim ftpwebres As FtpWebResponse = CType(ftpwebrequest.GetResponse(), FtpWebResponse)
                Dim ftpstream As Stream = ftpwebres.GetResponseStream()
                Dim ftpfilestream As FileStream = File.Create(Path_ & "\" & img)
                Dim buff(1024) As Byte
                Dim bytesread As Integer = 0
                While True
                    bytesread = ftpstream.Read(buff, 0, buff.Length)
                    If (bytesread = 0) Then Exit While
                    ftpfilestream.Write(buff, 0, bytesread)
                End While
                ftpfilestream.Close()
                'End
            End If
        Catch ex As Exception
            MsgBox("Banner image download error. " & ex.Message)
        End Try
    End Sub
    Private Async Sub LoadPreData()
        Try
            Dim dt As DataTable
            'Dim Qry_Login As String = "http://150.95.88.225:8030/api/ControlRpt/getBonusLink"
            Dim Qry_Login As String = "/api/ControlRpt/getBonusLink"
            dt = Await Api_DtTable_Anyc_Control(Qry_Login)
            If dt.Rows().Count > 0 Then
                ReDim gUrl(dt.Rows().Count - 1)
                ReDim gTitle(dt.Rows().Count - 1)
                ReDim gimg(dt.Rows().Count - 1)
                'Title,url,AID,pc_img,and_img,pwd
                For i As Integer = 0 To dt.Rows().Count - 1
                    With dt.Rows(i)
                        gUrl(i) = .Item("url").ToString
                        gTitle(i) = .Item("Title").ToString
                        gimg(i) = .Item("pc_img").ToString
                        If .Item("pc_img").ToString <> "" Then DownImg(.Item("pc_img").ToString, .Item("pwd").ToString)
                    End With
                Next
            End If
        Catch ex As Exception
            MsgBox("Message: " & ex.Message)
        End Try

        Me.Cursor = Cursors.Arrow
        Load_Bonus()
    End Sub
    Private Sub Load_Bonus()
        Panel2.Controls.Clear()
        Dim T As Integer = 15
        Dim W As Integer = 284 '130
        Dim H As Integer = 105 '65
        Dim L As Integer = 10
        If gUrl.Length > 0 Then
            For i As Integer = 0 To gUrl.Length - 1
                Dim btn As New Button
                With gUrl(i)
                    If gimg(i) <> "" Then
                        Dim Path_ As String = Application.StartupPath & "\InfoBanner" & "\" & gimg(i)
                        If File.Exists(Path_) Then
                            Try
                                Dim img As Image = System.Drawing.Image.FromFile(Path_)
                                W = img.Width
                                H = img.Height
                                btn.BackgroundImage = img
                                btn.Text = ""
                            Catch ex As Exception
                                btn.Text = gTitle(i)
                            End Try
                        Else
                            btn.Text = gTitle(i)
                        End If
                    Else
                        btn.Text = gTitle(i)
                    End If
                    btn.Top = T
                    btn.Width = W
                    btn.Height = H
                    btn.Left = L
                    btn.Name = i
                    btn.Cursor = Cursors.Hand
                    btn.AutoSize = False
                    btn.BackgroundImageLayout = ImageLayout.Stretch
                    Panel2.Controls.Add(btn)
                    L += W + 20
                    If L > (Panel1.Width - W) Then
                        L = 20
                        T += H + 30
                    End If
                    AddHandler btn.Click, AddressOf btnClick
                End With
            Next
        End If

    End Sub
    Private Sub btnClick(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim btn As Button = sender
        Dim lnk_ As String = gUrl(CInt(btn.Name))
        If lnk_ <> "" Then
            If lnk_ <> "" Then NavigateWebURL(lnk_, l_Browser)
        End If
        'Dim MLockStd As Integer = LoadMenuInfo(btn.Name)
    End Sub
End Class

