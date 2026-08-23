Imports System.Data.SQLite
Imports System.Drawing.Drawing2D
Imports System.IO
Imports System.Net
Imports System.Net.NetworkInformation
Imports System.Text
Imports Newtonsoft.Json.Linq

Public Class FrmSplesh
    Private WithEvents MyProgressBar As New CustomProgressBar()
    Dim RegStd As Boolean
    Dim Adapters As NetworkInterface() = NetworkInterface.GetAllNetworkInterfaces()
    Dim NetworkBW As New NetworkBandwidth
    Private CurrentNetworkInterface As NetworkInterface
    Dim isOfflineUser As Boolean
    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        If Intr_Condi = True Then
            If RegStd = True Then
                BandwidthUpdateTimer.Stop()
                FrmLogin.Show()
                Me.Hide()
            Else
                End
            End If
        Else
            LogInOffline()
        End If

    End Sub
    Private Sub LogInOffline()
        'LoadRegXml()
        If RegKey = "" Or DbName = "" Or SrvAddress = "" Or RegPhNo = "" Or RegPhNo2 = "" Then 'Or SrvPassword = "" 
            MsgBox("need to register!")
            End
        End If
        'offline လုပ်တဲ့ အခါ ဒီနေရာစစ်ရန်
        ApiUrl = SrvAddress.Trim & ":7070"
        BandwidthUpdateTimer.Stop()
        FrmLogin.Show()
        Me.Hide()
    End Sub
    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        LoadNetConn()
        BackgroundWorker1.ReportProgress(10)

        If isOfflineUser = False Then
            If IsConnectedToInternet_Splesh() = False Then
                Dim result As DialogResult = MessageBox.Show("Internet မရပါ Offline database ဖြင့်အသုံးပြုမည် (Yes), ထွက်မည် (No)!", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Error)
                Select Case result
                    Case DialogResult.Yes
                        Intr_Condi = False
                        BackgroundWorker1.ReportProgress(100)
                        Exit Sub
                    Case DialogResult.No
                        End
                End Select
            Else
                InitApiBaseUrl("excellentsoftmm.com")
                'InitApiBaseUrl("excellentsoftmm.com:8030")
            End If
        End If
        FrmDeshboard.isConnected = False
        Intr_Condi = True

        BackgroundWorker1.ReportProgress(20)
        If isOfflineUser = False Then
            If RegKey = "" Or DbName = "" Or SrvAddress = "" Or RegPhNo = "" Or RegPhNo2 = "" Then 'Or SrvPassword = "" 
                Dim r_ph As String = ""
                With FrmOTP
                    BackgroundWorker1.ReportProgress(40)
                    FrmRegOTP.ShowDialog()
                    .type_Otp = "new"
                    r_ph = FrmRegOTP.txtRegPhNo.Text
                    .lblRegPhNo.Text = r_ph
                    .ShowDialog()
                    BackgroundWorker1.ReportProgress(45)
                    If .VerifyStd = False Then
                        RegStd = False
                        MsgBox("Fill new register!")
                        Exit Sub
                    Else
                        RegStd = True
                        'NewReg(r_ph)
                    End If
                    BackgroundWorker1.ReportProgress(100)
                    MsgBox("မှတ်ပုံတင်ပြီးဖြစ်ပါသည်။ Software ပြန်ဖွင့်ပေးပါ။")
                    End
                End With
            Else
                ' lblStatus.Text = "connecting to the host..."
                BackgroundWorker1.ReportProgress(30)
                Upd_PhNoGet(RegKey)
                If sf_version <> sf_versionNew Then
                    Upd_BCode_Format()
                    'lblStatus.Text = "getting data from the host..."
                    Dim result As DialogResult = MessageBox.Show("Excellent mPOS version. " & sf_versionNew & " Update လုပ်မည်။", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                    Select Case result
                        Case DialogResult.OK
                            Dim q_ As String = "Update TblConfig Set Valx = '" & sf_versionNew & "' Where Title = 'sf_version';"
                            CreateTBL_Off(q_)
                            InitFtpSetting()
                            Dim hostUrl As String = FtpHost.TrimEnd("/"c) '& "/" & Banner_Img.TrimStart("/"c)
                            Dim ForDlr As String = "0"
                            If FtpEnableSsl Then ForDlr = "1"

                            Dim l_app As String = hostUrl & sf_url & "£" & sf_details & "£" & sf_versionNew & "£" & sf_SrvUName & "£" & sf_SrvPwd & "£" & FtpEnableSsl
                            If System.IO.File.Exists(Application.StartupPath & "\Ex.m.POS.Updater.exe") Then Process.Start(Application.StartupPath & "\Ex.m.POS.Updater.exe", l_app)
                            End
                    End Select
                Else
                    If sf_additionalfile <> sf_additionalfileNew Then
                        Dim result As DialogResult = MessageBox.Show("Excellent POS Pro သီးခြားလိုအပ်သော file များ Download ချမည်။", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                        Select Case result
                            Case DialogResult.OK
                                CreateTBL_Off("Update TblConfig Set Valx = '" & sf_additionalfileNew & "' Where Valx ='sf_additionalfile';")
                                InitFtpSetting()
                                Dim hostUrl As String = FtpHost.TrimEnd("/"c) '& "/" & Banner_Img.TrimStart("/"c)

                                Dim ForDlr As String = "0"
                                If FtpEnableSsl Then ForDlr = "1"

                                Dim l_app As String = hostUrl & sf_additionalfileNew & "£" & sf_additionalfileNew & "£" & sf_versionNew & "£" & sf_SrvUName & "£" & sf_SrvPwd & "£" & FtpEnableSsl
                                If System.IO.File.Exists(Application.StartupPath & "\Ex.m.POS.Updater.exe") Then Process.Start(Application.StartupPath & "\Ex.m.POS.Updater.exe", l_app)
                                End
                        End Select
                    End If
                End If
                Dim chk_api As String = GetID_to_String_off("Select  Title From TblConfig Where Title = 'ApiLink' LIMIT 1")
                If chk_api = "" Then
                    CreateTBL_Off("Insert Into TblConfig (Title,Valx) values ('ApiLink','" & ApiUrl & "');")
                Else
                    CreateTBL_Off("Update TblConfig Set Valx = '" & ApiUrl & "' Where Title = 'ApiLink';")
                End If
                'ApiUrl = SrvAddress.Trim & ":7070"
            End If
        Else
            ApiUrl = GetID_to_String_off("Select  Valx From TblConfig Where Title = 'ApiLink' LIMIT 1")
        End If
        RegStd = True
        BackgroundWorker1.ReportProgress(40)
        Dload_Sqlite()

        BackgroundWorker1.ReportProgress(100)
    End Sub

    Private Sub Upd_BCode_Format()
        bC_bWidth = 126
        bC_bHeight = 75
        bC_tMrgn = 15
        bC_lMrgn = 8
        bC_hMrgn = 13
        bC_vMrgn = 10
        x_ComPort = 8
        x_BuadRate = 9600
        ConfigUpdate()
        GetConfig()
    End Sub
    Private Sub Upd_PhNoGet(ByVal rKey As String)
        '     INSERT INTO @RtnTable (CName, gData, d1, d2, d3, d4, d5) --0
        'Select Case Top(1) ti.RegPhNo,ti.RegPhNo2,ti.HostApi,ti.ShName,ti.eMail,ti.AnncByShop,ti.ProSfType
        RegisterShopName = ""
        Try
            Dim dt As DataTable = Api_DtTable_no_Anyc_Control("/api/ControlRpt/getLoginCtrlData_Pro2026/" & RegKey) ' Api_DtTable_no_Anyc(Qry_Login)
            If dt.Rows.Count > 0 Then
                With dt
                    For i As Integer = 0 To .Rows.Count - 1
                        If i = 0 Then
                            RegPhNo = .Rows(0).Item("CName").ToString()
                            RegPhNo2 = .Rows(0).Item("gData").ToString()
                            RegisterShopName = .Rows(0).Item("d2").ToString()
                            RegMail = .Rows(0).Item("d3").ToString
                            RegProSfType = .Rows(0).Item("d5")
                            ApiUrl = .Rows(0).Item("dMain")
                        End If
                        If i = 1 Then
                            Ho_Information = .Rows(1).Item("CName").ToString()
                            Ho_BankAcc = .Rows(1).Item("gData").ToString()
                            Ln_PhNo = .Rows(1).Item("d1").ToString()
                        End If
                        If i = 2 Then
                            If .Rows(i).Item("CName").ToString() = "l_TermCondi" Then
                                TermCondiLink = .Rows(i).Item("gData").ToString()
                            End If
                        End If
                        If (i = 3) Then
                            '   SELECT Top(1) ti.imgPro_26_pc,ti.pwd,ti.link,ti.Pro26ApkUpdateName,ti.imgPro_26_and,ti.Pro26ApkVersion,ti.Pro26ApkManualUpdLink
                            ' For Android CName,gData,d1,d2,d3,d4,d5
                            'Android Image - Auto / manual update ဒီနေရာမှာ ယူရန်
                            Banner_Img = .Rows(i).Item("CName").ToString()
                            sf_SrvPwd = .Rows(i).Item("gData").ToString() 'ftp pwd
                            Banner_Link = .Rows(i).Item("d1").ToString()
                        End If

                        If i = 4 Then
                            sf_versionNew = .Rows(i).Item("CName").ToString()
                            Dim vr As String = .Rows(i).Item("gData").ToString()
                            Dim App_D() As String = vr.Split("£")
                            sf_details = App_D(0)
                            sf_url = .Rows(i).Item("d1").ToString()
                            Item_row_limit = ChangeNumber(.Rows(i).Item("d5").ToString)
                            sf_additionalfileNew = "" ' .Rows(38).Item("d3").ToString
                        End If
                    Next
                End With
            End If
        Catch ex As Exception

        End Try
    End Sub


    Private Sub SqliteToMainInsert()
        Try
            Dim dt_s As DataTable
            dt_s = Api_DtTable_no_Anyc(HttpPrefix & "/api/Splesh/Get_SpleshData/" & DbName & "/" & RegKey)
            Dim totalRows As Integer = dt_s.Rows.Count
            If totalRows = 0 Then Exit Sub
            Dim dl As String = "Delete From   TblAccount;" +
                "Delete From   TblStore;" +
              "Delete From     TblAppSett;" +
               "Delete From    TblServices;" +
               "Delete From    TblServicesNew;" +
               "Delete From    TblServicesSub;" +
                 "Delete From  TblDMenProfile;" +
                "Delete From   TblDProfile;" +
                "Delete From   TblSaleUnit;" +
                 "Delete From  TblCA_Account;" +
              "Delete From     TblCashAccount;" +
              "Delete From     TblStaff;" +
              "Delete From     TblCatg;" +
                "Delete From   TblBrdnName;" +
              "Delete From     TblUnit;" +
              "Delete From     TblCProfile;" +
              "Delete From     TblSProfile;" +
              "Delete From     TblTitle;" +
               "Delete From    TblOProfile;" +
               "Delete From    TblCfTitle;" +
                "Delete From   TblStockIMEI;" +
                 "Delete From   TblExpTitle;" +
                  "Delete From   TblExpSubTitle;" +
                    "Delete From   TblCashBookTitle;" +
               "Delete From    TblPurchasePrice;" +
                "Delete From    TblCashBookSubTitle;" +
                  "Delete From    TblPromotion;"
            If CreateTBL_Off(dl) = False Then Exit Sub
            Dim sb As New StringBuilder()
            Dim batchSize As Integer = 1000
            Dim lastProgress As Integer = 5
            BackgroundWorker1.ReportProgress(51)
            Using cn As New SQLiteConnection(con_off)
                cn.Open()
                Using tran As SQLiteTransaction = cn.BeginTransaction()
                    Using cmd As SQLiteCommand = cn.CreateCommand()
                        cmd.Transaction = tran
                        For j As Integer = 0 To totalRows - 1
                            Dim row As DataRow = dt_s.Rows(j)
                            If row("sData").ToString() <> "" AndAlso
                                   row("sColumns").ToString() <> "" Then
                                Dim cl As String = row("sColumns").ToString()
                                Dim dat As String = row("sData").ToString().Replace("¢", "'")
                                sb.Append(cl)
                                sb.Append(dat)
                                sb.AppendLine(";")
                            End If
                            ' Execute every 1000 rows
                            If (j + 1) Mod batchSize = 0 Then
                                If sb.Length > 0 Then
                                    cmd.CommandText = sb.ToString()
                                    cmd.ExecuteNonQuery()
                                    sb.Clear()
                                End If
                            End If
                            ' Real progress 55 -> 95
                            Dim progress As Integer = 51 + CInt(Math.Floor(((j + 1) / CDbl(totalRows)) * 15))
                            If progress > 75 Then
                                progress = 75
                            End If
                            If progress > lastProgress Then
                                lastProgress = progress
                                BackgroundWorker1.ReportProgress(progress)
                            End If
                            'Dim progress As Integer = 60 + CInt(Math.Floor(((j + 1) / CDbl(totalRows)) * 40))
                            'If progress > lastProgress Then
                            '    lastProgress = progress
                            '    BackgroundWorker1.ReportProgress(progress)
                            'End If
                        Next
                        ' Execute remaining rows
                        If sb.Length > 0 Then
                            cmd.CommandText = sb.ToString()
                            cmd.ExecuteNonQuery()
                            sb.Clear()
                        End If
                    End Using
                    '30,000 rows completed
                    tran.Commit()
                End Using
            End Using
            'End If
            If lastProgress < 75 Then
                BackgroundWorker1.ReportProgress(75)
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub BackgroundWorker1_ProgressChanged(sender As Object, e As System.ComponentModel.ProgressChangedEventArgs) Handles BackgroundWorker1.ProgressChanged
        CustomProgressBar1.Value = e.ProgressPercentage
        lblLoading.Text = "loading " & e.ProgressPercentage & " %"
        Select Case e.ProgressPercentage
            Case 0
                lblStatus.Text = "Initializing.........."
            Case 10
                lblStatus.Text = "Checking internet access....."
            Case 20
                lblStatus.Text = "internet connection is good....."
            Case 30
                lblStatus.Text = "Getting cloud data....."
            Case 40
                lblStatus.Text = "Connection to the api..."
            Case 45
                lblStatus.Text = "API connection established..."
            Case 50
                lblStatus.Text = "Downloading application data..."
            Case > 50 < 70
                lblStatus.Text = "Local database updated..."
            Case 75
                lblStatus.Text = "Loading system information..."
            Case > 55 < 85
                lblStatus.Text = "Preparing location data..."
            Case 85
                lblStatus.Text = "Loading business settings..."
            Case 90
                lblStatus.Text = "Preparing expense categories..."

            Case 95
                lblStatus.Text = "Preparing cash flow categories..."
            Case > 955 < 100
                lblStatus.Text = "Finalizing application setup..."
            Case 100
                lblStatus.Text = "Ready"
        End Select
    End Sub

    Public Sub Dload_Sqlite()
        BackgroundWorker1.ReportProgress(45)
        InitApiBaseUrlClient(ApiUrl, "/api/Splesh/TestApi/" & DbName)
        BackgroundWorker1.ReportProgress(50)
        SqliteToMainInsert()
        'Unit Conversion V2 is a local SQLite runtime cache. Synchronize it once
        'during startup so Purchase/Sale screens never need a cloud lookup per item.
        Get_CloudUnitConversionV2().GetAwaiter().GetResult()
        BackgroundWorker1.ReportProgress(75)
        GetInfoBanner()
        BackgroundWorker1.ReportProgress(78)
        'isAppInRealWorkflow = False
        'Dim ARW As Integer = GetDataFromApi(HttpPrefix &  "/api/Splesh/ARW_Return/" & DbName & "/" & RegKey)
        'If ARW = 0 Then isAppInRealWorkflow = True
        BackgroundWorker1.ReportProgress(85)
        Get_BS_SaveDate_Table()
        Get_Township() ' Register စလုပ်တဲ့ တစ်ကြိမ်သာလုပ်ရန် Pc ပြင်ထားပြီး
        BackgroundWorker1.ReportProgress(90)
        Set_ExpenseTitle()
        BackgroundWorker1.ReportProgress(92)
        Set_CashFlowTitle()
        BackgroundWorker1.ReportProgress(95)

        If DbName = "ExcellentOfflinePOS_PRO" Then ' and  Today.Day = 1
            'lblStatus.Text = "Checking offline account data..."
            'http://localhost:5244/
            '"http://localhost:5244/api/OffReg/MonthlyJob"
            Dim offClose As String = GetDataFromApi(HttpPrefix & "/api/OffReg/MonthlyJob")
            If offClose <> "ok" Then
                MsgBox("error: Monthly insert!")
            End If
        End If
        BackgroundWorker1.ReportProgress(100)
    End Sub
    Private Sub GetInfoBanner()
        Dim Path_ As String = Application.StartupPath & "\InfoBanner"
        Try
            If Not Directory.Exists(Path_) Then
                Directory.CreateDirectory(Path_)
            End If
        Catch ex As Exception
            MsgBox("Openfilelocation ကို full permission ပေးဖို့လိုပါသည်။ Excellent ကို ဆက်သွယ်ပါ။")
        End Try

        InitFtpSetting()
        Dim host As String = FtpHost.TrimEnd("/"c) & "/" & Banner_Img.TrimStart("/"c)
        If Not File.Exists(Path_ & "\" & Banner_Img) Then

            Dim ftpwebrequest As FtpWebRequest = DirectCast(WebRequest.Create(host), FtpWebRequest)
            ftpwebrequest.Credentials = New NetworkCredential("Administrator", sf_SrvPwd)

            ftpwebrequest.Method = WebRequestMethods.Ftp.DownloadFile
            ftpwebrequest.Timeout = 100000
            ftpwebrequest.ReadWriteTimeout = 100000
            ftpwebrequest.EnableSsl = FtpEnableSsl
            ftpwebrequest.UsePassive = True
            ftpwebrequest.UseBinary = True
            ftpwebrequest.KeepAlive = False
            Dim ftpwebres As FtpWebResponse =
                CType(ftpwebrequest.GetResponse(), FtpWebResponse)
            Dim ftpstream As Stream =
                ftpwebres.GetResponseStream()
            Dim ftpfilestream As FileStream =
                File.Create(Path_ & "\" & Banner_Img)

            Dim buff(1024) As Byte
            Dim bytesread As Integer = 0
            While True
                bytesread = ftpstream.Read(buff, 0, buff.Length)
                If bytesread = 0 Then Exit While
                ftpfilestream.Write(buff, 0, bytesread)
            End While
            ftpfilestream.Close()
            ftpstream.Close()
            ftpwebres.Close()

        End If
    End Sub
    'Try
    '    InitFtpSetting()
    '    'Dim host As String = "ftp://" & SrvAddress.Trim & ":21/" & Banner_Img
    '    Dim host As String = FtpHost & Banner_Img
    '    If Not File.Exists(Path_ & "\" & Banner_Img) Then
    '        'Download
    '        Dim ftpwebrequest As FtpWebRequest = DirectCast(WebRequest.Create(host), FtpWebRequest)
    '        ftpwebrequest.Credentials = New NetworkCredential("Administrator", sf_SrvPwd)
    '        ftpwebrequest.Method = WebRequestMethods.Ftp.DownloadFile
    '        ftpwebrequest.Timeout = "100000"
    '        ftpwebrequest.EnableSsl = FtpEnableSsl
    '        Dim ftpwebres As FtpWebResponse = CType(ftpwebrequest.GetResponse(), FtpWebResponse)
    '        Dim ftpstream As Stream = ftpwebres.GetResponseStream()
    '        'BackgroundWorker1.ReportProgress(50)

    '        Dim ftpfilestream As FileStream = File.Create(Path_ & "\" & Banner_Img)
    '        Dim buff(1024) As Byte
    '        Dim bytesread As Integer = 0
    '        While True
    '            bytesread = ftpstream.Read(buff, 0, buff.Length)
    '            If (bytesread = 0) Then Exit While
    '            ftpfilestream.Write(buff, 0, bytesread)
    '        End While
    '        ftpfilestream.Close()
    '        'End
    '    End If
    'Catch ex As Exception
    '    MsgBox("Banner image download error. " & ex.Message)
    'End Try


    Private Sub FrmSplesh_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        MeLoad()
        'Dim g As Double = SaleQtyToPurchaseQty("card¢lone¢¢", "12¢8¢0¢0", 2, "lone")
        '0.0208333333333334
        Try
            isOfflineUser = False
            System.Threading.Thread.CurrentThread.CurrentCulture = New System.Globalization.CultureInfo("")
            System.Threading.Thread.CurrentThread.CurrentUICulture = New System.Globalization.CultureInfo("")
            lblStatus.Text = "initializing....."
            lblLoading.Text = "loading 0%"
            Dim r As String = RegKey
            create_sqlite_database()
            Chk_SqliteDb()
            'Dim Get_AppData = ChkOwner()
            'If Get_AppData = "" Then
            CreateConfig()
            GetConfig_Reg()
            GetConfig()
            If DbName = "" Then
                FrmSFType.ShowDialog()
            Else
                If DbName = "ExcellentOfflinePOS_PRO" Then
                    OffSerialNo = ""
                    If ApiUrl = "" Then
                        FrmSFType.ShowDialog()
                        Exit Sub
                    End If
                    OffSerialNo = GetID_to_String_off("Select Valx From TblConfig Where Title = 'SerialNo' LIMIT 1")
                    If OffSerialNo = "" Then
                        MsgBox("local serial no. is not valid!")
                    End If
                    Dim isTblCreate As Boolean = Api_TrueFalse(HttpPrefix & "/api/OffReg/isServerAndDbOk")
                    If isTblCreate Then
                        Dim std As Boolean = RegisterCheck()
                        If std = False Then
                            MsgBox("Register လုပ်ရန်လိုအပ်သည်။")
                            FrmSFType.ShowDialog()
                        Else
                            isOfflineUser = True
                        End If
                    Else
                        FrmSFType.ShowDialog()
                    End If
                End If
            End If
            'ဒီနေရာက စစစ်ရန်

            'End If
            'End Offline
            ' SqliteConnSetup()
            sf_version = lblsf_version.Text
            RegStd = False

            Try
                Dim str As String = GetID_to_String_off("Select Title From TblConfig Where Title = 'x_A5LeftMergin' LIMIT 1")
                If str = "" Then
                    Dim d As String = "Insert Into TblConfig (Title,Valx) values ('x_A5LeftMergin','0');"
                    CreateTBL_Off(d)
                End If

                Dim strA4 As String = GetID_to_String_off("Select Title From TblConfig Where Title = 'x_A4RightMergin' LIMIT 1")
                If strA4 = "" Then
                    Dim d As String = "Insert Into TblConfig (Title,Valx) values ('x_A4RightMergin','40');"
                    CreateTBL_Off(d)
                End If
            Catch ex As Exception

            End Try

            BackgroundWorker1.RunWorkerAsync()
        Catch Ex As Exception
            MsgBox("Er:" & Ex.Message)
        End Try
    End Sub

    Private Sub LoadNetConn()
        LoadNicComboBox()
        GetInter_Div()
        BandwidthUpdateTimer.Start()
    End Sub

    Private Function GetIP() As String
        Return (
        From networkInterface In NetworkInterface.GetAllNetworkInterfaces()
        Where networkInterface.NetworkInterfaceType = NetworkInterfaceType.Ethernet
        From address In networkInterface.GetIPProperties().UnicastAddresses
        Where address.Address.AddressFamily = Net.Sockets.AddressFamily.InterNetwork
        Select ip = address.Address.ToString()
    ).FirstOrDefault()
    End Function
    Private Function getExternalIP(ByVal webPath As String) As String
        Dim output As String = ""
        Dim webReq As New System.Net.WebClient
        output = System.Text.Encoding.ASCII.GetString((webReq.DownloadData(webPath)))
        webReq.Dispose()
        Return output
    End Function

    Public Sub NewUsr()
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("rkey") = RegKey 'Offline Key is default: "OffRegNo"
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Splesh/NewUsr", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                FrmNewUsing.ShowDialog()
            End If

            MsgBox(responseDictnew("message").ToString)
        End If
    End Sub

    Private Function ChkOwner() As String
        Dim AA As String = Command()
        Return AA '"mPosReg3071£Ex_mPOS2021116_185616£150.95.88.201£tdwfZJvefhjrefrm@2021£09250111300£09794408858£"
    End Function

    Private Sub LoadNicComboBox()
        Adapters = NetworkInterface.GetAllNetworkInterfaces
        Dim NetInterfaceFilter As NetworkInterfaceType() = {NetworkInterfaceType.Ethernet, NetworkInterfaceType.Ppp, NetworkInterfaceType.Wireless80211}
        NICComboBox.Items.Clear()
        For Each nic As NetworkInterface In NetworkBW.GetNetInteface
            NICComboBox.Items.Add(nic)
        Next
    End Sub
    Private Function GetInter_Div() As Boolean
        For i As Integer = 0 To NICComboBox.Items.Count - 1
            If BandwidthPerSec_Check(NICComboBox.Items(i).GetIPv4Statistics) = True Then
                CurrentNetworkInterface = NICComboBox.Items(i)
                'Exit For
                Return True
            End If
        Next
        Return False
    End Function
    Private Function BandwidthPerSec_Check(ByVal NStatus As IPv4InterfaceStatistics) As Boolean
        Try
            Static LastUpload As Long = NStatus.BytesSent
            Static LastDownload As Long = NStatus.BytesReceived
            Dim Up = NStatus.BytesSent - LastUpload
            Dim Down = NStatus.BytesReceived - LastDownload
            If Down > 0 And Up > 0 Then
                Return True
            Else
                Return False
            End If
        Catch ex As Exception
            Return False
        End Try
    End Function
    Private Sub BandwidthPerSec(ByVal NStatus As IPv4InterfaceStatistics)
        Try
            Static LastUpload As Long = NStatus.BytesSent
            Static LastDownload As Long = NStatus.BytesReceived
            Dim Up = NStatus.BytesSent - LastUpload
            Dim Down = NStatus.BytesReceived - LastDownload
            Dim GetDta_1() As String = BytesConverter(If(Down < 0, 0, Down), True)
            Dim lbl1 As String = GetDta_1(0)
            Dim lbl2 As String = GetDta_1(1)
            Dim GetDta_2() As String = BytesConverter(If(Up < 0, 0, Up), False)
            Dim lbl3 As String = GetDta_2(0)
            lblNet.Text = lbl2 & lbl1 & "/s, Upload: " & lbl3 & "/s"
            If lbl2 <> "" Then
                lblNet.ForeColor = Color.Red
            Else
                lblNet.ForeColor = Color.Black
            End If
            LastUpload = NStatus.BytesSent
            LastDownload = NStatus.BytesReceived
        Catch ex As Exception

        End Try
    End Sub
    Public Function BytesConverter(ByVal bytes As Long, ByVal lowStd As Boolean) As Array
        Dim Rtn() As String
        ReDim Rtn(1)
        Dim KB As Long = 1024
        Dim MB As Long = KB * KB
        Dim GB As Long = KB * KB * KB
        Dim TB As Long = KB * KB * KB * KB
        Rtn(0) = "0 Bytes"
        Rtn(1) = ""
        Dim Str As String = ""
        Select Case bytes
            Case Is <= KB
                Rtn(0) = bytes & " Bytes"
            Case Is > TB
                Rtn(0) = (bytes / KB / KB / KB / KB).ToString("0.00") & " TB"
            Case Is > GB
                Rtn(0) = (bytes / KB / KB / KB).ToString("0.00") & " GB"
            Case Is > MB
                Rtn(0) = (bytes / KB / KB).ToString("0.00") & " MB"
            Case Is > KB
                If lowStd = True Then
                    If (bytes / KB) < 512 Then Rtn(1) = "Internet connection is poor. Download: "
                End If
                Rtn(0) = Str & (bytes / KB).ToString("0.00") & " KB"
        End Select
        Return Rtn
    End Function
    Private Sub BandwidthUpdateTimer_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BandwidthUpdateTimer.Tick
        If IsNothing(CurrentNetworkInterface) = False Then
            BandwidthPerSec(CurrentNetworkInterface.GetIPv4Statistics)
        End If
    End Sub
    '========================== New Ui

    Private Sub MeLoad()
        Me.FormBorderStyle = FormBorderStyle.None
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = Color.FromArgb(28, 98, 114)   'teal blue
        Me.DoubleBuffered = True

        ApplyRoundedCorners(28)

        'example
        CustomProgressBar1.Maximum = 100
        CustomProgressBar1.Value = 0

        lblLoading.Text = "loading 0%"
        lblStatus.Text = "Initializing database modules..."
    End Sub

    Private Sub FrmSplash_Resize(sender As Object, e As EventArgs) Handles Me.Resize
        ApplyRoundedCorners(28)
    End Sub

    Private Sub ApplyRoundedCorners(radius As Integer)
        Dim path As GraphicsPath = GetRoundedPath(New Rectangle(0, 0, Me.Width, Me.Height), radius)
        Me.Region = New Region(path)
    End Sub

    Private Function GetRoundedPath(rect As Rectangle, radius As Integer) As GraphicsPath
        Dim path As New GraphicsPath()
        Dim d As Integer = radius * 2

        path.StartFigure()
        path.AddArc(rect.X, rect.Y, d, d, 180, 90)
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90)
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90)
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90)
        path.CloseFigure()

        Return path
    End Function


End Class
'Imports System.Data.SQLite
'Imports System.Drawing.Drawing2D
'Imports System.IO
'Imports System.Net
'Imports System.Net.NetworkInformation
'Imports System.Text
'Imports Newtonsoft.Json.Linq

'Public Class FrmSplesh
'    Private WithEvents MyProgressBar As New CustomProgressBar()
'    Dim RegStd As Boolean
'    Dim Adapters As NetworkInterface() = NetworkInterface.GetAllNetworkInterfaces()
'    Dim NetworkBW As New NetworkBandwidth
'    Private CurrentNetworkInterface As NetworkInterface
'    Dim isOfflineUser As Boolean
'    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
'        If Intr_Condi = True Then
'            If RegStd = True Then
'                BandwidthUpdateTimer.Stop()
'                FrmLogin.Show()
'                Me.Hide()
'            Else
'                End
'            End If
'        Else
'            LogInOffline()
'        End If

'    End Sub
'    Private Sub LogInOffline()
'        'LoadRegXml()
'        If RegKey = "" Or DbName = "" Or SrvAddress = "" Or RegPhNo = "" Or RegPhNo2 = "" Then 'Or SrvPassword = "" 
'            MsgBox("need to register!")
'            End
'        End If
'        'offline လုပ်တဲ့ အခါ ဒီနေရာစစ်ရန်
'        ApiUrl = SrvAddress.Trim & ":7070"
'        BandwidthUpdateTimer.Stop()
'        FrmLogin.Show()
'        Me.Hide()
'    End Sub
'    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
'        LoadNetConn()
'        BackgroundWorker1.ReportProgress(10)

'        If isOfflineUser = False Then
'            If IsConnectedToInternet_Splesh() = False Then
'                Dim result As DialogResult = MessageBox.Show("Internet မရပါ Offline database ဖြင့်အသုံးပြုမည် (Yes), ထွက်မည် (No)!", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Error)
'                Select Case result
'                    Case DialogResult.Yes
'                        Intr_Condi = False
'                        BackgroundWorker1.ReportProgress(100)
'                        Exit Sub
'                    Case DialogResult.No
'                        End
'                End Select
'            Else
'                InitApiBaseUrl("excellentsoftmm.com")
'                'InitApiBaseUrl("excellentsoftmm.com:8030")
'            End If
'        End If
'        FrmDeshboard.isConnected = False
'        Intr_Condi = True

'        BackgroundWorker1.ReportProgress(20)
'        If isOfflineUser = False Then
'            If RegKey = "" Or DbName = "" Or SrvAddress = "" Or RegPhNo = "" Or RegPhNo2 = "" Then 'Or SrvPassword = "" 
'                Dim r_ph As String = ""
'                With FrmOTP
'                    BackgroundWorker1.ReportProgress(40)
'                    FrmRegOTP.ShowDialog()
'                    .type_Otp = "new"
'                    r_ph = FrmRegOTP.txtRegPhNo.Text
'                    .lblRegPhNo.Text = r_ph
'                    .ShowDialog()
'                    BackgroundWorker1.ReportProgress(45)
'                    If .VerifyStd = False Then
'                        RegStd = False
'                        MsgBox("Fill new register!")
'                        Exit Sub
'                    Else
'                        RegStd = True
'                        'NewReg(r_ph)
'                    End If
'                    BackgroundWorker1.ReportProgress(100)
'                    MsgBox("မှတ်ပုံတင်ပြီးဖြစ်ပါသည်။ Software ပြန်ဖွင့်ပေးပါ။")
'                    End
'                End With
'            Else
'                ' lblStatus.Text = "connecting to the host..."
'                BackgroundWorker1.ReportProgress(30)
'                Upd_PhNoGet(RegKey)
'                If sf_version <> sf_versionNew Then
'                    Upd_BCode_Format()
'                    'lblStatus.Text = "getting data from the host..."
'                    Dim result As DialogResult = MessageBox.Show("Excellent mPOS version. " & sf_versionNew & " Update လုပ်မည်။", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Stop)
'                    Select Case result
'                        Case DialogResult.OK
'                            Dim q_ As String = "Update TblConfig Set Valx = '" & sf_versionNew & "' Where Title = 'sf_version';"
'                            CreateTBL_Off(q_)
'                            InitFtpSetting()
'                            Dim hostUrl As String = FtpHost.TrimEnd("/"c) '& "/" & Banner_Img.TrimStart("/"c)
'                            Dim ForDlr As String = "0"
'                            If FtpEnableSsl Then ForDlr = "1"

'                            Dim l_app As String = hostUrl & sf_url & "£" & sf_details & "£" & sf_versionNew & "£" & sf_SrvUName & "£" & sf_SrvPwd & "£" & FtpEnableSsl
'                            If System.IO.File.Exists(Application.StartupPath & "\Ex.m.POS.Updater.exe") Then Process.Start(Application.StartupPath & "\Ex.m.POS.Updater.exe", l_app)
'                            End
'                    End Select
'                Else
'                    If sf_additionalfile <> sf_additionalfileNew Then
'                        Dim result As DialogResult = MessageBox.Show("Excellent POS Pro သီးခြားလိုအပ်သော file များ Download ချမည်။", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Stop)
'                        Select Case result
'                            Case DialogResult.OK
'                                CreateTBL_Off("Update TblConfig Set Valx = '" & sf_additionalfileNew & "' Where Valx ='sf_additionalfile';")
'                                InitFtpSetting()
'                                Dim hostUrl As String = FtpHost.TrimEnd("/"c) '& "/" & Banner_Img.TrimStart("/"c)

'                                Dim ForDlr As String = "0"
'                                If FtpEnableSsl Then ForDlr = "1"

'                                Dim l_app As String = hostUrl & sf_additionalfileNew & "£" & sf_additionalfileNew & "£" & sf_versionNew & "£" & sf_SrvUName & "£" & sf_SrvPwd & "£" & FtpEnableSsl
'                                If System.IO.File.Exists(Application.StartupPath & "\Ex.m.POS.Updater.exe") Then Process.Start(Application.StartupPath & "\Ex.m.POS.Updater.exe", l_app)
'                                End
'                        End Select
'                    End If
'                End If
'                Dim chk_api As String = GetID_to_String_off("Select  Title From TblConfig Where Title = 'ApiLink' LIMIT 1")
'                If chk_api = "" Then
'                    CreateTBL_Off("Insert Into TblConfig (Title,Valx) values ('ApiLink','" & ApiUrl & "');")
'                Else
'                    CreateTBL_Off("Update TblConfig Set Valx = '" & ApiUrl & "' Where Title = 'ApiLink';")
'                End If
'                'ApiUrl = SrvAddress.Trim & ":7070"
'            End If
'        Else
'            ApiUrl = GetID_to_String_off("Select  Valx From TblConfig Where Title = 'ApiLink' LIMIT 1")
'        End If
'        RegStd = True
'        BackgroundWorker1.ReportProgress(40)
'        Dload_Sqlite()

'        BackgroundWorker1.ReportProgress(100)
'    End Sub

'    Private Sub Upd_BCode_Format()
'        bC_bWidth = 126
'        bC_bHeight = 75
'        bC_tMrgn = 15
'        bC_lMrgn = 8
'        bC_hMrgn = 13
'        bC_vMrgn = 10
'        x_ComPort = 8
'        x_BuadRate = 9600
'        ConfigUpdate()
'        GetConfig()
'    End Sub
'    Private Sub Upd_PhNoGet(ByVal rKey As String)
'        '     INSERT INTO @RtnTable (CName, gData, d1, d2, d3, d4, d5) --0
'        'Select Case Top(1) ti.RegPhNo,ti.RegPhNo2,ti.HostApi,ti.ShName,ti.eMail,ti.AnncByShop,ti.ProSfType
'        RegisterShopName = ""
'        Try
'            Dim dt As DataTable = Api_DtTable_no_Anyc_Control("/api/ControlRpt/getLoginCtrlData_Pro2026/" & RegKey) ' Api_DtTable_no_Anyc(Qry_Login)
'            If dt.Rows.Count > 0 Then
'                With dt
'                    For i As Integer = 0 To .Rows.Count - 1
'                        If i = 0 Then
'                            RegPhNo = .Rows(0).Item("CName").ToString()
'                            RegPhNo2 = .Rows(0).Item("gData").ToString()
'                            RegisterShopName = .Rows(0).Item("d2").ToString()
'                            RegMail = .Rows(0).Item("d3").ToString
'                            RegProSfType = .Rows(0).Item("d5")
'                            ApiUrl = .Rows(0).Item("dMain")
'                        End If
'                        If i = 1 Then
'                            Ho_Information = .Rows(1).Item("CName").ToString()
'                            Ho_BankAcc = .Rows(1).Item("gData").ToString()
'                            Ln_PhNo = .Rows(1).Item("d1").ToString()
'                        End If
'                        If i = 2 Then
'                            If .Rows(i).Item("CName").ToString() = "l_TermCondi" Then
'                                TermCondiLink = .Rows(i).Item("gData").ToString()
'                            End If
'                        End If
'                        If (i = 3) Then
'                            '   SELECT Top(1) ti.imgPro_26_pc,ti.pwd,ti.link,ti.Pro26ApkUpdateName,ti.imgPro_26_and,ti.Pro26ApkVersion,ti.Pro26ApkManualUpdLink
'                            ' For Android CName,gData,d1,d2,d3,d4,d5
'                            'Android Image - Auto / manual update ဒီနေရာမှာ ယူရန်
'                            Banner_Img = .Rows(i).Item("CName").ToString()
'                            sf_SrvPwd = .Rows(i).Item("gData").ToString() 'ftp pwd
'                            Banner_Link = .Rows(i).Item("d1").ToString()
'                        End If

'                        If i = 4 Then
'                            sf_versionNew = .Rows(i).Item("CName").ToString()
'                            Dim vr As String = .Rows(i).Item("gData").ToString()
'                            Dim App_D() As String = vr.Split("£")
'                            sf_details = App_D(0)
'                            sf_url = .Rows(i).Item("d1").ToString()
'                            Item_row_limit = ChangeNumber(.Rows(i).Item("d5").ToString)
'                            sf_additionalfileNew = "" ' .Rows(38).Item("d3").ToString
'                        End If
'                    Next
'                End With
'            End If
'        Catch ex As Exception

'        End Try
'    End Sub


'    Private Sub SqliteToMainInsert()
'        Try
'            Dim dt_s As DataTable
'            dt_s = Api_DtTable_no_Anyc(HttpPrefix & "/api/Splesh/Get_SpleshData/" & DbName & "/" & RegKey)
'            Dim totalRows As Integer = dt_s.Rows.Count
'            If totalRows = 0 Then Exit Sub
'            Dim dl As String = "Delete From   TblAccount;" +
'                "Delete From   TblStore;" +
'              "Delete From     TblAppSett;" +
'               "Delete From    TblServices;" +
'               "Delete From    TblServicesNew;" +
'               "Delete From    TblServicesSub;" +
'                 "Delete From  TblDMenProfile;" +
'                "Delete From   TblDProfile;" +
'                "Delete From   TblSaleUnit;" +
'                 "Delete From  TblCA_Account;" +
'              "Delete From     TblCashAccount;" +
'              "Delete From     TblStaff;" +
'              "Delete From     TblCatg;" +
'                "Delete From   TblBrdnName;" +
'              "Delete From     TblUnit;" +
'              "Delete From     TblCProfile;" +
'              "Delete From     TblSProfile;" +
'              "Delete From     TblTitle;" +
'               "Delete From    TblOProfile;" +
'               "Delete From    TblCfTitle;" +
'                "Delete From   TblStockIMEI;" +
'                 "Delete From   TblExpTitle;" +
'                  "Delete From   TblExpSubTitle;" +
'                    "Delete From   TblCashBookTitle;" +
'               "Delete From    TblPurchasePrice;" +
'                "Delete From    TblCashBookSubTitle;" +
'                  "Delete From    TblPromotion;"
'            If CreateTBL_Off(dl) = False Then Exit Sub
'            Dim sb As New StringBuilder()
'            Dim batchSize As Integer = 1000
'            Dim lastProgress As Integer = 5
'            BackgroundWorker1.ReportProgress(51)
'            Using cn As New SQLiteConnection(con_off)
'                cn.Open()
'                Using tran As SQLiteTransaction = cn.BeginTransaction()
'                    Using cmd As SQLiteCommand = cn.CreateCommand()
'                        cmd.Transaction = tran
'                        For j As Integer = 0 To totalRows - 1
'                            Dim row As DataRow = dt_s.Rows(j)
'                            If row("sData").ToString() <> "" AndAlso
'                                   row("sColumns").ToString() <> "" Then
'                                Dim cl As String = row("sColumns").ToString()
'                                Dim dat As String = row("sData").ToString().Replace("¢", "'")
'                                sb.Append(cl)
'                                sb.Append(dat)
'                                sb.AppendLine(";")
'                            End If
'                            ' Execute every 1000 rows
'                            If (j + 1) Mod batchSize = 0 Then
'                                If sb.Length > 0 Then
'                                    cmd.CommandText = sb.ToString()
'                                    cmd.ExecuteNonQuery()
'                                    sb.Clear()
'                                End If
'                            End If
'                            ' Real progress 55 -> 95
'                            Dim progress As Integer = 51 + CInt(Math.Floor(((j + 1) / CDbl(totalRows)) * 15))
'                            If progress > 75 Then
'                                progress = 75
'                            End If
'                            If progress > lastProgress Then
'                                lastProgress = progress
'                                BackgroundWorker1.ReportProgress(progress)
'                            End If
'                            'Dim progress As Integer = 60 + CInt(Math.Floor(((j + 1) / CDbl(totalRows)) * 40))
'                            'If progress > lastProgress Then
'                            '    lastProgress = progress
'                            '    BackgroundWorker1.ReportProgress(progress)
'                            'End If
'                        Next
'                        ' Execute remaining rows
'                        If sb.Length > 0 Then
'                            cmd.CommandText = sb.ToString()
'                            cmd.ExecuteNonQuery()
'                            sb.Clear()
'                        End If
'                    End Using
'                    '30,000 rows completed
'                    tran.Commit()
'                End Using
'            End Using
'            'End If
'            If lastProgress < 75 Then
'                BackgroundWorker1.ReportProgress(75)
'            End If
'        Catch ex As Exception

'        End Try
'    End Sub
'    Private Sub BackgroundWorker1_ProgressChanged(sender As Object, e As System.ComponentModel.ProgressChangedEventArgs) Handles BackgroundWorker1.ProgressChanged
'        CustomProgressBar1.Value = e.ProgressPercentage
'        lblLoading.Text = "loading " & e.ProgressPercentage & " %"
'        Select Case e.ProgressPercentage
'            Case 0
'                lblStatus.Text = "Initializing.........."
'            Case 10
'                lblStatus.Text = "Checking internet access....."
'            Case 20
'                lblStatus.Text = "internet connection is good....."
'            Case 30
'                lblStatus.Text = "Getting cloud data....."
'            Case 40
'                lblStatus.Text = "Connection to the api..."
'            Case 45
'                lblStatus.Text = "API connection established..."
'            Case 50
'                lblStatus.Text = "Downloading application data..."
'            Case > 50 < 70
'                lblStatus.Text = "Local database updated..."
'            Case 75
'                lblStatus.Text = "Loading system information..."
'            Case > 55 < 85
'                lblStatus.Text = "Preparing location data..."
'            Case 85
'                lblStatus.Text = "Loading business settings..."
'            Case 90
'                lblStatus.Text = "Preparing expense categories..."

'            Case 95
'                lblStatus.Text = "Preparing cash flow categories..."
'            Case > 955 < 100
'                lblStatus.Text = "Finalizing application setup..."
'            Case 100
'                lblStatus.Text = "Ready"
'        End Select
'    End Sub

'    Public Sub Dload_Sqlite()
'        BackgroundWorker1.ReportProgress(45)
'        InitApiBaseUrlClient(ApiUrl, "/api/Splesh/TestApi/" & DbName)
'        BackgroundWorker1.ReportProgress(50)
'        SqliteToMainInsert()
'        BackgroundWorker1.ReportProgress(75)
'        GetInfoBanner()
'        BackgroundWorker1.ReportProgress(78)
'        'isAppInRealWorkflow = False
'        'Dim ARW As Integer = GetDataFromApi(HttpPrefix &  "/api/Splesh/ARW_Return/" & DbName & "/" & RegKey)
'        'If ARW = 0 Then isAppInRealWorkflow = True
'        BackgroundWorker1.ReportProgress(85)
'        Get_BS_SaveDate_Table()
'        Get_Township() ' Register စလုပ်တဲ့ တစ်ကြိမ်သာလုပ်ရန် Pc ပြင်ထားပြီး
'        BackgroundWorker1.ReportProgress(90)
'        Set_ExpenseTitle()
'        BackgroundWorker1.ReportProgress(92)
'        Set_CashFlowTitle()
'        BackgroundWorker1.ReportProgress(95)

'        If DbName = "ExcellentOfflinePOS_PRO" Then ' and  Today.Day = 1
'            'lblStatus.Text = "Checking offline account data..."
'            'http://localhost:5244/
'            '"http://localhost:5244/api/OffReg/MonthlyJob"
'            Dim offClose As String = GetDataFromApi(HttpPrefix & "/api/OffReg/MonthlyJob")
'            If offClose <> "ok" Then
'                MsgBox("error: Monthly insert!")
'            End If
'        End If
'        BackgroundWorker1.ReportProgress(100)
'    End Sub
'    Private Sub GetInfoBanner()
'        Dim Path_ As String = Application.StartupPath & "\InfoBanner"
'        Try
'            If Not Directory.Exists(Path_) Then
'                Directory.CreateDirectory(Path_)
'            End If
'        Catch ex As Exception
'            MsgBox("Openfilelocation ကို full permission ပေးဖို့လိုပါသည်။ Excellent ကို ဆက်သွယ်ပါ။")
'        End Try

'        InitFtpSetting()
'        Dim host As String = FtpHost.TrimEnd("/"c) & "/" & Banner_Img.TrimStart("/"c)
'        If Not File.Exists(Path_ & "\" & Banner_Img) Then

'            Dim ftpwebrequest As FtpWebRequest = DirectCast(WebRequest.Create(host), FtpWebRequest)
'            ftpwebrequest.Credentials = New NetworkCredential("Administrator", sf_SrvPwd)

'            ftpwebrequest.Method = WebRequestMethods.Ftp.DownloadFile
'            ftpwebrequest.Timeout = 100000
'            ftpwebrequest.ReadWriteTimeout = 100000
'            ftpwebrequest.EnableSsl = FtpEnableSsl
'            ftpwebrequest.UsePassive = True
'            ftpwebrequest.UseBinary = True
'            ftpwebrequest.KeepAlive = False
'            Dim ftpwebres As FtpWebResponse =
'                CType(ftpwebrequest.GetResponse(), FtpWebResponse)
'            Dim ftpstream As Stream =
'                ftpwebres.GetResponseStream()
'            Dim ftpfilestream As FileStream =
'                File.Create(Path_ & "\" & Banner_Img)

'            Dim buff(1024) As Byte
'            Dim bytesread As Integer = 0
'            While True
'                bytesread = ftpstream.Read(buff, 0, buff.Length)
'                If bytesread = 0 Then Exit While
'                ftpfilestream.Write(buff, 0, bytesread)
'            End While
'            ftpfilestream.Close()
'            ftpstream.Close()
'            ftpwebres.Close()

'        End If
'    End Sub
'    'Try
'    '    InitFtpSetting()
'    '    'Dim host As String = "ftp://" & SrvAddress.Trim & ":21/" & Banner_Img
'    '    Dim host As String = FtpHost & Banner_Img
'    '    If Not File.Exists(Path_ & "\" & Banner_Img) Then
'    '        'Download
'    '        Dim ftpwebrequest As FtpWebRequest = DirectCast(WebRequest.Create(host), FtpWebRequest)
'    '        ftpwebrequest.Credentials = New NetworkCredential("Administrator", sf_SrvPwd)
'    '        ftpwebrequest.Method = WebRequestMethods.Ftp.DownloadFile
'    '        ftpwebrequest.Timeout = "100000"
'    '        ftpwebrequest.EnableSsl = FtpEnableSsl
'    '        Dim ftpwebres As FtpWebResponse = CType(ftpwebrequest.GetResponse(), FtpWebResponse)
'    '        Dim ftpstream As Stream = ftpwebres.GetResponseStream()
'    '        'BackgroundWorker1.ReportProgress(50)

'    '        Dim ftpfilestream As FileStream = File.Create(Path_ & "\" & Banner_Img)
'    '        Dim buff(1024) As Byte
'    '        Dim bytesread As Integer = 0
'    '        While True
'    '            bytesread = ftpstream.Read(buff, 0, buff.Length)
'    '            If (bytesread = 0) Then Exit While
'    '            ftpfilestream.Write(buff, 0, bytesread)
'    '        End While
'    '        ftpfilestream.Close()
'    '        'End
'    '    End If
'    'Catch ex As Exception
'    '    MsgBox("Banner image download error. " & ex.Message)
'    'End Try


'    Private Sub FrmSplesh_Load(sender As Object, e As EventArgs) Handles MyBase.Load
'        MeLoad()
'        'Dim g As Double = SaleQtyToPurchaseQty("card¢lone¢¢", "12¢8¢0¢0", 2, "lone")
'        '0.0208333333333334
'        Try
'            isOfflineUser = False
'            System.Threading.Thread.CurrentThread.CurrentCulture = New System.Globalization.CultureInfo("")
'            System.Threading.Thread.CurrentThread.CurrentUICulture = New System.Globalization.CultureInfo("")
'            lblStatus.Text = "initializing....."
'            lblLoading.Text = "loading 0%"
'            Dim r As String = RegKey
'            create_sqlite_database()
'            Chk_SqliteDb()
'            'Dim Get_AppData = ChkOwner()
'            'If Get_AppData = "" Then
'            CreateConfig()
'            GetConfig_Reg()
'            GetConfig()
'            If DbName = "" Then
'                FrmSFType.ShowDialog()
'            Else
'                If DbName = "ExcellentOfflinePOS_PRO" Then
'                    OffSerialNo = ""
'                    If ApiUrl = "" Then
'                        FrmSFType.ShowDialog()
'                        Exit Sub
'                    End If
'                    OffSerialNo = GetID_to_String_off("Select Valx From TblConfig Where Title = 'SerialNo' LIMIT 1")
'                    If OffSerialNo = "" Then
'                        MsgBox("local serial no. is not valid!")
'                    End If
'                    Dim isTblCreate As Boolean = Api_TrueFalse(HttpPrefix & "/api/OffReg/isServerAndDbOk")
'                    If isTblCreate Then
'                        Dim std As Boolean = RegisterCheck()
'                        If std = False Then
'                            MsgBox("Register လုပ်ရန်လိုအပ်သည်။")
'                            FrmSFType.ShowDialog()
'                        Else
'                            isOfflineUser = True
'                        End If
'                    Else
'                        FrmSFType.ShowDialog()
'                    End If
'                End If
'            End If
'            'ဒီနေရာက စစစ်ရန်

'            'End If
'            'End Offline
'            ' SqliteConnSetup()
'            sf_version = lblsf_version.Text
'            RegStd = False

'            Try
'                Dim str As String = GetID_to_String_off("Select Title From TblConfig Where Title = 'x_A5LeftMergin' LIMIT 1")
'                If str = "" Then
'                    Dim d As String = "Insert Into TblConfig (Title,Valx) values ('x_A5LeftMergin','0');"
'                    CreateTBL_Off(d)
'                End If

'                Dim strA4 As String = GetID_to_String_off("Select Title From TblConfig Where Title = 'x_A4RightMergin' LIMIT 1")
'                If strA4 = "" Then
'                    Dim d As String = "Insert Into TblConfig (Title,Valx) values ('x_A4RightMergin','40');"
'                    CreateTBL_Off(d)
'                End If
'            Catch ex As Exception

'            End Try

'            BackgroundWorker1.RunWorkerAsync()
'        Catch Ex As Exception
'            MsgBox("Er:" & Ex.Message)
'        End Try
'    End Sub

'    Private Sub LoadNetConn()
'        LoadNicComboBox()
'        GetInter_Div()
'        BandwidthUpdateTimer.Start()
'    End Sub

'    Private Function GetIP() As String
'        Return (
'        From networkInterface In NetworkInterface.GetAllNetworkInterfaces()
'        Where networkInterface.NetworkInterfaceType = NetworkInterfaceType.Ethernet
'        From address In networkInterface.GetIPProperties().UnicastAddresses
'        Where address.Address.AddressFamily = Net.Sockets.AddressFamily.InterNetwork
'        Select ip = address.Address.ToString()
'    ).FirstOrDefault()
'    End Function
'    Private Function getExternalIP(ByVal webPath As String) As String
'        Dim output As String = ""
'        Dim webReq As New System.Net.WebClient
'        output = System.Text.Encoding.ASCII.GetString((webReq.DownloadData(webPath)))
'        webReq.Dispose()
'        Return output
'    End Function

'    Public Sub NewUsr()
'        Dim jsonObjectnew As New JObject()
'        jsonObjectnew("rkey") = RegKey 'Offline Key is default: "OffRegNo"
'        Dim jsonToSendnew As String = jsonObjectnew.ToString()
'        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Splesh/NewUsr", jsonToSendnew)
'        If responseDictnew.ContainsKey("message") Then
'            If responseDictnew("std") = 0 Then
'                FrmNewUsing.ShowDialog()
'            End If

'            MsgBox(responseDictnew("message").ToString)
'        End If
'    End Sub

'    Private Function ChkOwner() As String
'        Dim AA As String = Command()
'        Return AA '"mPosReg3071£Ex_mPOS2021116_185616£150.95.88.201£tdwfZJvefhjrefrm@2021£09250111300£09794408858£"
'    End Function

'    Private Sub LoadNicComboBox()
'        Adapters = NetworkInterface.GetAllNetworkInterfaces
'        Dim NetInterfaceFilter As NetworkInterfaceType() = {NetworkInterfaceType.Ethernet, NetworkInterfaceType.Ppp, NetworkInterfaceType.Wireless80211}
'        NICComboBox.Items.Clear()
'        For Each nic As NetworkInterface In NetworkBW.GetNetInteface
'            NICComboBox.Items.Add(nic)
'        Next
'    End Sub
'    Private Function GetInter_Div() As Boolean
'        For i As Integer = 0 To NICComboBox.Items.Count - 1
'            If BandwidthPerSec_Check(NICComboBox.Items(i).GetIPv4Statistics) = True Then
'                CurrentNetworkInterface = NICComboBox.Items(i)
'                'Exit For
'                Return True
'            End If
'        Next
'        Return False
'    End Function
'    Private Function BandwidthPerSec_Check(ByVal NStatus As IPv4InterfaceStatistics) As Boolean
'        Try
'            Static LastUpload As Long = NStatus.BytesSent
'            Static LastDownload As Long = NStatus.BytesReceived
'            Dim Up = NStatus.BytesSent - LastUpload
'            Dim Down = NStatus.BytesReceived - LastDownload
'            If Down > 0 And Up > 0 Then
'                Return True
'            Else
'                Return False
'            End If
'        Catch ex As Exception
'            Return False
'        End Try
'    End Function
'    Private Sub BandwidthPerSec(ByVal NStatus As IPv4InterfaceStatistics)
'        Try
'            Static LastUpload As Long = NStatus.BytesSent
'            Static LastDownload As Long = NStatus.BytesReceived
'            Dim Up = NStatus.BytesSent - LastUpload
'            Dim Down = NStatus.BytesReceived - LastDownload
'            Dim GetDta_1() As String = BytesConverter(If(Down < 0, 0, Down), True)
'            Dim lbl1 As String = GetDta_1(0)
'            Dim lbl2 As String = GetDta_1(1)
'            Dim GetDta_2() As String = BytesConverter(If(Up < 0, 0, Up), False)
'            Dim lbl3 As String = GetDta_2(0)
'            lblNet.Text = lbl2 & lbl1 & "/s, Upload: " & lbl3 & "/s"
'            If lbl2 <> "" Then
'                lblNet.ForeColor = Color.Red
'            Else
'                lblNet.ForeColor = Color.Black
'            End If
'            LastUpload = NStatus.BytesSent
'            LastDownload = NStatus.BytesReceived
'        Catch ex As Exception

'        End Try
'    End Sub
'    Public Function BytesConverter(ByVal bytes As Long, ByVal lowStd As Boolean) As Array
'        Dim Rtn() As String
'        ReDim Rtn(1)
'        Dim KB As Long = 1024
'        Dim MB As Long = KB * KB
'        Dim GB As Long = KB * KB * KB
'        Dim TB As Long = KB * KB * KB * KB
'        Rtn(0) = "0 Bytes"
'        Rtn(1) = ""
'        Dim Str As String = ""
'        Select Case bytes
'            Case Is <= KB
'                Rtn(0) = bytes & " Bytes"
'            Case Is > TB
'                Rtn(0) = (bytes / KB / KB / KB / KB).ToString("0.00") & " TB"
'            Case Is > GB
'                Rtn(0) = (bytes / KB / KB / KB).ToString("0.00") & " GB"
'            Case Is > MB
'                Rtn(0) = (bytes / KB / KB).ToString("0.00") & " MB"
'            Case Is > KB
'                If lowStd = True Then
'                    If (bytes / KB) < 512 Then Rtn(1) = "Internet connection is poor. Download: "
'                End If
'                Rtn(0) = Str & (bytes / KB).ToString("0.00") & " KB"
'        End Select
'        Return Rtn
'    End Function
'    Private Sub BandwidthUpdateTimer_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BandwidthUpdateTimer.Tick
'        If IsNothing(CurrentNetworkInterface) = False Then
'            BandwidthPerSec(CurrentNetworkInterface.GetIPv4Statistics)
'        End If
'    End Sub
'    '========================== New Ui

'    Private Sub MeLoad()
'        Me.FormBorderStyle = FormBorderStyle.None
'        Me.StartPosition = FormStartPosition.CenterScreen
'        Me.BackColor = Color.FromArgb(28, 98, 114)   'teal blue
'        Me.DoubleBuffered = True

'        ApplyRoundedCorners(28)

'        'example
'        CustomProgressBar1.Maximum = 100
'        CustomProgressBar1.Value = 0

'        lblLoading.Text = "loading 0%"
'        lblStatus.Text = "Initializing database modules..."
'    End Sub

'    Private Sub FrmSplash_Resize(sender As Object, e As EventArgs) Handles Me.Resize
'        ApplyRoundedCorners(28)
'    End Sub

'    Private Sub ApplyRoundedCorners(radius As Integer)
'        Dim path As GraphicsPath = GetRoundedPath(New Rectangle(0, 0, Me.Width, Me.Height), radius)
'        Me.Region = New Region(path)
'    End Sub

'    Private Function GetRoundedPath(rect As Rectangle, radius As Integer) As GraphicsPath
'        Dim path As New GraphicsPath()
'        Dim d As Integer = radius * 2

'        path.StartFigure()
'        path.AddArc(rect.X, rect.Y, d, d, 180, 90)
'        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90)
'        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90)
'        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90)
'        path.CloseFigure()

'        Return path
'    End Function


'End Class