Imports System.Data.SQLite
Imports System.IO
Imports System.Net
Imports System.Net.Http
Imports System.Net.NetworkInformation
Imports System.Text
Imports System.Windows.Input
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq

Public Class FrmSplesh
    Dim RegStd As Boolean
    Dim Adapters As NetworkInterface() = NetworkInterface.GetAllNetworkInterfaces()
    Dim NetworkBW As New NetworkBandwidth
    Private CurrentNetworkInterface As NetworkInterface

    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        If Intr_Condi = True Then
            If RegStd = True Then
                'If System.IO.File.Exists(Application.StartupPath & "\Cloud_Sqlite.exe") Then Process.Start(Application.StartupPath & "\Cloud_Sqlite.exe", "2")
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
        conn.ConnectionString = "DATA SOURCE=" & SrvAddress & ",1433; Initial Catalog = " & DbName & "; User Id =sa; Password = " & SrvPassword & ";MultipleActiveResultSets=true;"
        FrmLogin.Show()
        Me.Hide()
    End Sub
    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        LoadNetConn()
        BackgroundWorker1.ReportProgress(10)
        If IsConnectedToInternet() = False Then
            Dim result As DialogResult = MessageBox.Show("Internet မရပါ Offline database ဖြင့်အသုံးပြုမည် (Yes), ထွက်မည် (No)!", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Error)
            Select Case result
                Case DialogResult.Yes
                    Intr_Condi = False
                    SrvCloud = "c"
                    BackgroundWorker1.ReportProgress(100)
                    Exit Sub
                Case DialogResult.No
                    End
            End Select
        End If

        Intr_Condi = True
        BackgroundWorker1.ReportProgress(35)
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
            BackgroundWorker1.ReportProgress(45)
            SrvPassword = ""
            Upd_PhNoGet(RegKey)
            If sf_version <> sf_versionNew Then
                Upd_BCode_Format()
                Dim result As DialogResult = MessageBox.Show("Excellent mPOS version. " & sf_versionNew & " Update လုပ်မည်။", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                Select Case result
                    Case DialogResult.OK
                        'CreateTBL_Off("Delete From TblOffSale2")
                        Dim q_ As String = "Update TblConfig Set Valx = '" & sf_versionNew & "' Where Title = 'sf_version';"
                        CreateTBL_Off(q_)

                        'Dim UpdSrvData As String = GetID_to_String_Login("Select Top(1) loginUser + '£' + pwd From TblServer Where server = '" & SrvAddress.Trim & "' Order By AID DESC")
                        '    Dim App_D() As String = UpdSrvData.Split("£")
                        '    sf_SrvUName = App_D(0)
                        '    sf_SrvPwd = App_D(1)
                        Dim l_app As String = "ftp://" & SrvAddress.Trim & ":21" & sf_url & "£" & sf_details & "£" & sf_versionNew & "£" & sf_SrvUName & "£" & sf_SrvPwd
                        If System.IO.File.Exists(Application.StartupPath & "\Ex.m.POS.Updater.exe") Then Process.Start(Application.StartupPath & "\Ex.m.POS.Updater.exe", l_app)
                        End
                End Select
            Else
                If sf_additionalfile <> sf_additionalfileNew Then
                    Dim result As DialogResult = MessageBox.Show("Excellent POS Pro သီးခြားလိုအပ်သော file များ Download ချမည်။", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                    Select Case result
                        Case DialogResult.OK
                            CreateTBL_Off("Update TblConfig Set Valx = '" & sf_additionalfileNew & "' Where Valx ='sf_additionalfile';")
                            Dim l_app As String = "ftp://" & SrvAddress.Trim & ":21" & sf_additionalfileNew & "£" & sf_additionalfileNew & "£" & sf_versionNew & "£" & sf_SrvUName & "£" & sf_SrvPwd
                            If System.IO.File.Exists(Application.StartupPath & "\Ex.m.POS.Updater.exe") Then Process.Start(Application.StartupPath & "\Ex.m.POS.Updater.exe", l_app)
                            End
                    End Select
                End If
            End If
            conn.ConnectionString = "DATA SOURCE=" & SrvAddress & ",1433;  Initial Catalog = " & DbName & "; User Id =sa; Password = " & SrvPassword & ";MultipleActiveResultSets=true;"
            BackgroundWorker1.ReportProgress(50)
            Dload_Sqlite()
            RegStd = True
            BackgroundWorker1.ReportProgress(100)
        End If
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
        Try
            SrvIPAddress = SrvAddress.Replace("-", ".")
            Dim Qry_Login As String = "http://150.95.88.225:8030/api/ControlRpt/getLoginCtrlData/" & RegKey
            Dim dt As DataTable = Api_DtTable(Qry_Login)
            If dt.Rows.Count > 0 Then
                With dt
                    For i As Integer = 0 To .Rows.Count - 1
                        If i = 0 Then
                            RegPhNo = .Rows(0).Item("CName").ToString()
                            RegPhNo2 = .Rows(0).Item("gData").ToString()
                            HostApi = .Rows(0).Item("d1").ToString()
                            RegMail = .Rows(0).Item("d3").ToString
                        End If
                        If i = 1 Then
                            Ho_Information = .Rows(1).Item("CName").ToString()
                            Ho_BankAcc = .Rows(1).Item("gData").ToString()
                            Ln_PhNo = .Rows(1).Item("d1").ToString()
                        End If
                        'ti.Version,ti.vDetails,ti.url,ti.AndroidVr as c2,ti.AndroidUrl as c3,ti.Server as c4,'4500' as c5
                        'vDetails = Ex.m.POS.Pro(06-07-2025)v6.2.zip£Administrator£ServerNo10For2024StandardBriPiAs@
                        '(CName,gData,d1,d2,d3,d4,d5)
                        If i = 37 Then
                            sf_versionNew = .Rows(i).Item("CName").ToString()
                            Dim vr As String = .Rows(i).Item("gData").ToString()
                            Dim App_D() As String = vr.Split("£")
                            sf_details = App_D(0)
                            sf_url = .Rows(i).Item("d1").ToString()
                            Item_row_limit = ChangeNumber(.Rows(i).Item("d5").ToString)
                            sf_additionalfileNew = "" ' .Rows(38).Item("d3").ToString
                        End If

                        'If i > 2 Then
                        '    Db_Youtbue(.Rows(i).Item("CName").ToString(), .Rows(i).Item("gData").ToString())
                        'End If
                        If (i = 36) Then
                            Banner_Img = .Rows(i).Item("CName").ToString()
                            sf_SrvPwd = .Rows(i).Item("gData").ToString() 'ftp pwd
                            Banner_Link = .Rows(i).Item("d1").ToString()
                            SrvPassword = .Rows(i).Item("d2").ToString() 'Database password
                        End If

                    Next
                End With
            End If
            Dim q_ As String = "Update TblConfig Set Valx = '" & EnCer(SrvPassword) & "' Where Title = 'SrvPassword';"
            CreateTBL_Off(q_)
        Catch ex As Exception

        End Try
    End Sub

    Private Sub BackgroundWorker1_ProgressChanged(sender As Object, e As System.ComponentModel.ProgressChangedEventArgs) Handles BackgroundWorker1.ProgressChanged
        ProgressBar1.Value = e.ProgressPercentage
        Select Case e.ProgressPercentage
            Case 10
                lblStatus.Text = "Checking internet access....."
            Case 45
                lblStatus.Text = "Getting database connection...."
            Case > 55
                lblStatus.Text = "Data transferring cloud to local pc (" & e.ProgressPercentage & " %)"
        End Select
    End Sub
    Public Sub Dload_Sqlite()
        wSrvAddress = KeyHide(SrvAddress).Replace("/", "£")
        wSrvPassword = KeyHide(SrvPassword).Replace("/", "£")
        wDbName = KeyHide(DbName).Replace("/", "£")
        SrvIPAddress = SrvAddress.Replace("-", ".")

        Get_CloudTblLogin()
        BackgroundWorker1.ReportProgress(58)
        Get_CloudTblAccount()
        BackgroundWorker1.ReportProgress(60)
        Get_CloudTblStore()
        BackgroundWorker1.ReportProgress(62)
        Get_CloudTblAppSett()
        BackgroundWorker1.ReportProgress(63)
        Get_CloudTblServices()
        BackgroundWorker1.ReportProgress(65)
        Get_CloudTblCurrency()
        BackgroundWorker1.ReportProgress(68)
        Get_CloudTblSaleUnit()
        BackgroundWorker1.ReportProgress(70)
        Get_CA_Account()
        BackgroundWorker1.ReportProgress(73)
        Get_CashAccount()
        BackgroundWorker1.ReportProgress(75)
        Get_StaffName()
        BackgroundWorker1.ReportProgress(78)
        Get_CloudCatg()
        BackgroundWorker1.ReportProgress(80)
        Get_CloudSubCatg()
        BackgroundWorker1.ReportProgress(83)
        Get_CloudBrdnName()
        BackgroundWorker1.ReportProgress(85)
        Get_CloudPUnit()
        BackgroundWorker1.ReportProgress(88)
        Get_Customer()
        BackgroundWorker1.ReportProgress(90)
        Get_SupplierCloudToOff()
        BackgroundWorker1.ReportProgress(93)
        'GetInfoBanner()
        BackgroundWorker1.ReportProgress(95)
        Get_ExpenseTitle()
        BackgroundWorker1.ReportProgress(98)
        Get_OtherName()
        'Dim Qry_Store As String = "http://" & SrvIPAddress & ":8090/api/SpleshData/getStore/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey
        'FillCopy_SqLite_JsonAsp("TblStore", Qry_Store)
        'TblStore,TblCounter,TblAccount,TblTopup,TblServices,TblCurrency,TblSaleUnit,TblCProfile,TblSProfile

        'String qry = "Select AID,UserName,PWD,ISNULL(ps_EdSale,0) as ps_EdSale From TblLogin Where rKey = '" + RegKey + "'";
        'String qry = "Select AID,UserName,Pwd,RegPhNo1,RegPhNo2,PrttStore as LoginType From TblAccount Where rKey = '" + RegKey + "'";
        'String sq = "Select AID,Store,StoreStd,StoreDate,StartVrNo,StartNum from TblStore As S Where rKey = '" + RegKey + "'";
        'String qry = "Select SName,Max(UName) As UName,Max(Price) as Price From TblServices As S Where rKey = '" + RegKey + "' Group By SName";
        '        String qry = "Select Top(1) AID,Amt From TblCurrency Where rKey = '" + RegKey + "' Order By AID DESC";
        '      String qry = "Select pUName,sUName,u1Name,u2Name,u3Name,u4Name,u1Qty,u2Qty,u3Qty,u4Qty From TblSaleUnit Where rKey = '" + RegKey + "'";
        'Dim Qry_Acc As String = "http://" & SrvIPAddress & ":8090/api/SpleshData/getAccount/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey
        'FillCopy_SqLite_JsonAsp("TblAccount", Qry_Acc)
        'Dim Qry_Login As String = "http://" & SrvIPAddress & ":8090/api/SpleshData/getLogin/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey
        'FillCopy_SqLite_JsonAsp("TblLogin", Qry_Login)

        'CashAccount From TblCashAccount
        'BackgroundWorker1.ReportProgress(92)
        'Dim Qry_Pump As String = "http://" & SrvIPAddress & ":8090/api/SpleshData/getPump/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey
        'FillCopy_SqLite_JsonAsp("TblPump", Qry_Pump)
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
        Try
            Dim g_3Val() As String = GetString_to_LogIn3Val("Select Top(1) InfoImgPro,pwd,ISNULL(linkPro,'') As linkPro from TblServer Where server = '" & SrvAddress.Trim & "'")
            Banner_Img = g_3Val(0)
            Dim pwd As String = g_3Val(1)
            Banner_Link = g_3Val(2)
            Dim host As String = "ftp://" & SrvAddress.Trim & ":21/" & Banner_Img
            If Not File.Exists(Path_ & "\" & Banner_Img) Then
                'Download
                Dim ftpwebrequest As FtpWebRequest = DirectCast(WebRequest.Create(host), FtpWebRequest)
                ftpwebrequest.Credentials = New NetworkCredential("Administrator", pwd)
                ftpwebrequest.Method = WebRequestMethods.Ftp.DownloadFile
                ftpwebrequest.Timeout = "100000"
                Dim ftpwebres As FtpWebResponse = CType(ftpwebrequest.GetResponse(), FtpWebResponse)
                Dim ftpstream As Stream = ftpwebres.GetResponseStream()
                BackgroundWorker1.ReportProgress(50)

                Dim ftpfilestream As FileStream = File.Create(Path_ & "\" & Banner_Img)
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
    Private Sub LoadOffReg()
        conn.ConnectionString = "DATA SOURCE=" & SrvAddress & ";  Initial Catalog = " & DbName & "; User Id =sa; Password = " & SrvPassword & ";MultipleActiveResultSets=true;"
        If RegisterCheck() = True Then
            'ReadHelp()
            RegKey = ""
            RegStd = False
            Intr_Condi = False
            SrvLogin = False
            FrmLogin.Show()
            Me.Width = 1
            Me.Height = 1
            Me.Visible = False
            Me.ShowInTaskbar = False
            Me.Hide()
        Else
            FrmRegOffline.ShowDialog()
        End If
    End Sub

    Private Sub FrmSplesh_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            System.Threading.Thread.CurrentThread.CurrentCulture = New System.Globalization.CultureInfo("")
            System.Threading.Thread.CurrentThread.CurrentUICulture = New System.Globalization.CultureInfo("")
            lblStatus.Text = "initializing....."
            SrvLogin = False
            Dim r As String = RegKey
            create_sqlite_database()
            Chk_SqliteDb()

            Dim Get_AppData = ChkOwner()
            If Get_AppData = "" Then
                CreateConfig()
                GetConfig_Reg()
                GetConfig()
                If DbName = "" Or SrvAddress = "" Or SrvPassword = "" Then
                    FrmSFType.ShowDialog()

                Else
                    If SrvCloud = "f" Then
                        Me.Hide()
                        LoadOffReg()
                        Exit Sub
                    End If
                End If
            End If
            'End Offline
            ' SqliteConnSetup()
            sf_version = lblsf_version.Text
            If Get_AppData = "" Then
                RegStd = False
                BackgroundWorker1.RunWorkerAsync()
            Else
                If IsConnectedToInternet() = False Then
                    MsgBox("Internet မရပါ၊")
                    End
                End If
                Intr_Condi = True
                Dim AppData() As String = Get_AppData.Split("£")
                RegKey = AppData(0).Trim
                DbName = AppData(1).Trim
                SrvAddress = AppData(2).Trim
                SrvPassword = AppData(3).Trim
                RegPhNo = AppData(4).Trim
                RegPhNo2 = AppData(5).Trim

                wSrvAddress = KeyHide(SrvAddress).Replace("/", "£")
                wSrvPassword = KeyHide(wSrvPassword).Replace("/", "£")
                wDbName = KeyHide(wDbName).Replace("/", "£")
                SrvIPAddress = SrvAddress.Replace("-", ".")

                If RegKey = "" Or DbName = "" Or SrvAddress = "" Or RegPhNo = "" Or SrvPassword = "" Then
                    MsgBox("Invalid User!")
                    Exit Sub
                Else
                    LoadNetConn()
                    SrvPassword = ""
                    Upd_PhNoGet(RegKey)
                    If SrvPassword = "" Then
                        MsgBox("Cloud Server နှင့် ချိတ်ဆက်မရပါ၊ Internet ကို စစ်ဆေးပါ။")
                        End
                    End If

                    conn.ConnectionString = "DATA SOURCE=" & SrvAddress & ",1433; Initial Catalog = " & DbName & "; User Id =sa; Password = " & SrvPassword & ";MultipleActiveResultSets=true;"
                    SrvLogin = True
                    Dload_Sqlite()

                    'If System.IO.File.Exists(Application.StartupPath & "\Cloud_Sqlite.exe") Then Process.Start(Application.StartupPath & "\Cloud_Sqlite.exe", "2")
                    RegAcNo = "Ex HO Acc"
                    Form1.Show()
                    Me.Visible = False
                    Me.Hide()
                    Form1.BringToFront()
                End If
            End If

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
    'Private Sub NewReg(ByVal rPh As String)
    '    Dim CtrlCon() = connDeclare.Split(";")
    '    Dim SrvIP() = CtrlCon(0).Split("=")
    '    Dim StIP_Port() = SrvIP(1).Split(",")
    '    Dim CtrlIP As String = StIP_Port(0).Trim
    '    Dim CtrlPort As String = StIP_Port(1).Trim
    '    Dim CtrlIP_ As String = CtrlIP.Replace("-", ".")
    '    Dim SrvDb() = CtrlCon(1).Split("=")
    '    Dim CtrlDB As String = SrvDb(1)
    '    Dim SrvPwd() = CtrlCon(3).Split("=")
    '    Dim CtrlPwd As String = SrvPwd(1)

    '    CtrlSrvIPAddress = CtrlIP.Trim.Replace(" - ", ".")
    '    wCtrlSrvAddress = KeyHide(CtrlIP.Trim).Replace("/", "£")
    '    wCtrlSrvPassword = KeyHide(CtrlPwd.Trim).Replace("/", "£")
    '    wCtrlDbName = KeyHide(CtrlDB.Trim).Replace("/", "£")

    '    Dim Qry_Login As String = "http://" & CtrlSrvIPAddress.Trim & ":8070/api/Control/NewRegister/" & wCtrlSrvAddress & "/" & wCtrlSrvPassword & "/" & wCtrlDbName & "/" & rPh
    '    Dim dt As DataTable = Api_DtTable(Qry_Login)
    '    If dt.Rows.Count > 0 Then
    '        If dt.Rows(0).Item("Registed") = 0 Then
    '            If CreateTBL_LogIn("Update TblRegistration Set Registed = '1',OTP = '' Where RegPhNo = '" & rPh & "';") = False Then
    '                MsgBox("မှတ်ပုံတင်ခြင်း မအောင်မြင်ပါ။ ပြန်လည်မှတ်ပုံတင်ပါ။")
    '                Exit Sub
    '            End If
    '        End If
    '        Try
    '        Catch ex As Exception
    '            MsgBox("Web api not working!")
    '        End Try

    '        RegKey = dt.Rows(0).Item("RegKey").ToString()
    '        DbName = dt.Rows(0).Item("DBName").ToString()
    '        SrvAddress = dt.Rows(0).Item("SrvAddress").ToString()
    '        SrvPassword = dt.Rows(0).Item("SrvPwd").ToString()
    '        RegPhNo = rPh
    '        RegPhNo2 = dt.Rows(0).Item("RegPhNo2").ToString()
    '        'Rate_perday = dt.Rows(0).Item("PerRate")
    '        'wFree_Qty = dt.Rows(0).Item("FreeQty")
    '        'wFree_Day = dt.Rows(0).Item("FreeDay")
    '        'wOne_Amt = dt.Rows(0).Item("wPerDay")

    '        wSrvAddress = KeyHide(SrvAddress).Replace("/", "£")
    '        wSrvPassword = KeyHide(wSrvPassword).Replace("/", "£")
    '        wDbName = KeyHide(wDbName).Replace("/", "£")
    '        SrvIPAddress = SrvAddress.Replace("-", ".")

    '        GrantAccess(Application.StartupPath & "\RegConfig.ini")
    '        Dim IniFileConfig As New IniFile
    '        IniFileConfig.Load(Application.StartupPath & "\RegConfig.ini")
    '        IniFileConfig.SetKeyValue("CONFIG", "RegKey", EnCer(RegKey))
    '        IniFileConfig.SetKeyValue("CONFIG", "DbName", EnCer(DbName))
    '        IniFileConfig.SetKeyValue("CONFIG", "SrvAddress", EnCer(SrvAddress))
    '        IniFileConfig.SetKeyValue("CONFIG", "SrvPassword", EnCer(SrvPassword))
    '        IniFileConfig.SetKeyValue("CONFIG", "RegPhNo", EnCer(RegPhNo))
    '        IniFileConfig.SetKeyValue("CONFIG", "RegPhNo2", EnCer(RegPhNo2))
    '        'IniFileConfig.SetKeyValue("CONFIG", "PerRate", EnCer(Rate_perday))
    '        IniFileConfig.SetKeyValue("CONFIG", "SrvCloud", "c")
    '        IniFileConfig.Save(Application.StartupPath & "\RegConfig.ini")

    '        BkReg()
    '        'Check Folder Permission
    '        Dim IniFileC As New IniFile
    '        IniFileC.Load(Application.StartupPath & "\RegConfig.ini")
    '        Dim tmp_Srv As String = IniFileC.GetSection("CONFIG").GetKey("SrvAddress").Value
    '        If tmp_Srv = "" Then
    '            MsgBox("မှတ်ပုံတင်ခြင်း မအောင်မြင်ပါ၊ Installation folder full permission မဖြစ်ပါ။ ပြန်လည်မှတ်ပုံတင်ပါ။")
    '            End
    '        End If
    '        'End Check
    '        conn.ConnectionString = "DATA SOURCE=" & SrvAddress & ",1433;  Initial Catalog = " & DbName & "; User Id =sa; Password = " & SrvPassword & ";MultipleActiveResultSets=true;"
    '        NewUsr()
    '        If dt.Rows(0).Item("Registed") = 1 Then
    '            MsgBox("New pc registed!")
    '        End If
    '    Else
    '        MsgBox("Register လုပ်မထားပါ, Company နှင့်ဆက်သွယ်ပါ။ (or) Check your internet connection(2)")
    '        End
    '    End If
    'End Sub

    Public Sub NewUsr()
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("rkey") = RegKey
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Splesh/NewUsr", jsonToSendnew)

        'Dim M_ As String = "IF NOT EXISTS (SELECT Top(1) AID FROM TblAppSett WHERE  rKey= '" & RegKey &
        '    "') BEGIN INSERT INTO TblAppSett (Currency,NumSale,NoItmBCode,St_SaleInDis,St_VrInDis," &
        '    "SalePPrice,CashType,St_StockQtyNoSale,rKey,St_SaleInSP,St_StockAdj)"
        'M_ = M_ & " values ('','2','0','0','0','0','0','1','" & RegKey & "','0','0') End;"

        '        Dim M_ As String = "IF NOT EXISTS (SELECT Top(1) AID FROM TblAppSett" &
        '        " WHERE  rKey= '" & RegKey & "') BEGIN INSERT INTO TblAppSett (Currency,NumSale,St_SaleInDis," &
        '        "St_SalePPrice,St_StockQtyNoSale,rKey,St_StockAdj,St_Delivery,St_ExpiredUsed,St_ImeiUsed,St_Consigment,St_SaleDueDate,St_SaleFocUsed,St_TaxInclude,get_TaxPer) values (N'" &
        '        "','2','0','0','1','" & RegKey & "','1','0','0','0','0','0','0','0','0') End;"

        '        M_ = M_ & "IF NOT EXISTS (SELECT Top(1) Store FROM TblStore"
        '        M_ = M_ & " WHERE  rKey= '" & RegKey & "') BEGIN INSERT INTO TblStore (Store,rKey) values (N'Main Store','" & RegKey & "') End;"

        '        M_ = M_ & "IF NOT EXISTS (SELECT Top(1) CashAccount FROM TblCashAccount" &
        '" WHERE CashAccount = N'Main Account' AND rKey= '" & RegKey & "' and Store = 'Main Store') BEGIN " &
        '"INSERT INTO TblCashAccount (Store,CashAccount,rKey) values (N'Main Store','Main Account','" & RegKey & "') End;"

        '        'Main Store
        '        Dim ad As String = "pb_SP_S,pb_SP_P,pb_SP_St,pb_CS_C,pb_CS_S,pb_IO_In,pb_IO_Out,pb_PL_PL,pb_PL_BL,"
        '        ad = ad + "p_Set_Info,p_Set_Ac,p_Set_Add,p_Set_Ptr,p_Set_Log,p_Set_Paid,p_Set_Per,p_SC_IO,pb_SP_S_Prt,pr_EditStkAdj"

        '        M_ = M_ & "IF NOT EXISTS (SELECT Top(1) UserName FROM TblLogin"
        '        M_ = M_ & " WHERE  rKey= '" & RegKey & "') BEGIN INSERT INTO TblLogin (UserName,PWD,LoginType,Mac,LogInStd,rKey,"
        '        M_ = M_ & "p_Sale,ps_Sale,ps_Draft,ps_Transfer,p_Purchase,pp_Purchase,pp_Draft,pp_Supplier,p_Return,pr_Sale,pr_Purchase,pr_Edit,pr_Record,p_InOut,pio_In,pio_Out,pio_Fix,p_Balance,pb_SP,pb_CS,pb_IO,pb_PL,"
        '        M_ = M_ & "p_Setting,ps_rePrint,ps_EdSale," + ad + ") values (N'"
        '        M_ = M_ & "Admin" & "',N'1',N'PC','','0','" & RegKey & "','1','1','1','1','"
        '        M_ = M_ & "1','1','1','1','1','1','1','"
        '        M_ = M_ & "1','1','1','1','1','1','"
        '        M_ = M_ & "1','1','1','1','1','1','1','1','"
        '        M_ = M_ & "1','1','1','1','1','1','1','1','1','1','1','1','1','1','1','1','1','1','0') End;"

        '        If CreateTBL(M_) = True Then
        '            Dim c_aid As String = "(SELECT Top(1) AID FROM TblCashAccount WHERE CashAccount = N'Main Account' AND rKey= '" & RegKey & "' and Store = 'Main Store')"
        '            M_ = "IF NOT EXISTS (SELECT Top(1) CA_AID FROM TblCA_Account" &
        '" WHERE Account = N'CASH' AND rKey= '" & RegKey & "' and CA_AID = " & c_aid & ") BEGIN " &
        '"INSERT INTO TblCA_Account (CA_AID,Account,isBank,rKey) values (" & c_aid & ",'CASH','0','" & RegKey & "') End;"

        '            'Dim Sq_lite As String = "Delete From TblSSaveDraft;"
        '            'CreateTBL_Off(Sq_lite)
        '            If CreateTBL(M_) = True Then
        If responseDictnew("std") = 0 Then

            FrmNewUsing.ShowDialog()
        Else
            MsgBox("Initial data insert error! 2")
            End If

        'Else
        '    MsgBox("Initial data insert error! 1")
        '    End
        'End If
        ' '   ps_edSale = dt.Rows(0).Item("ps_EdSale")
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


    Async Function AccessTheWebAsync() As Task(Of String)
        Using client As New HttpClient()
            Dim getStringTask As Task(Of String) =
                client.GetStringAsync("https://drive.google.com/file/d/1DRlffewEkcz3AKcMPBlO3zr4edzuCkdq/view?usp=sharing")
            Dim urlContents As String = Await getStringTask
            Return urlContents

        End Using

    End Function
    Async Function DownloadAsync(ByVal url As String) As Task(Of String)
        ServicePointManager.Expect100Continue = True
        ServicePointManager.SecurityProtocol = CType(3072, SecurityProtocolType)
        Dim tClient As WebClient = New WebClient
        'tClient.DownloadDataAsync()
        Dim Str = Await tClient.DownloadDataTaskAsync(url)
        Dim get_ As String = Encoding.UTF8.GetString(Str)

        Using client As New HttpClient()
            Dim getStringTask As Task(Of String) = client.GetStringAsync(New Uri(url))
            Dim urlContents As String = Await getStringTask
            Return urlContents
        End Using

    End Function
    Public Function GetSrvConn() As String
        ServicePointManager.Expect100Continue = True
        ServicePointManager.SecurityProtocol = CType(3072, SecurityProtocolType)
        Dim tClient As WebClient = New WebClient
        Dim dl As String = "https://fs13n4.sendspace.com/dl/8e961edcb35f8dd16558800758ac2ac8/618537cd66669c4b/654fyq/ExConn.dll"
        Dim Str = tClient.DownloadData("https://drive.google.com/uc?export=download&id=14XrXUllKXLLQKm7ZEsKURkrqYLVjtxBr") ' tClient.DownloadData(url)
        Dim get_ As String = Encoding.UTF8.GetString(Str)

        Return get_ ' "DATA SOURCE=150.95.88.225,1433; Initial Catalog = DBRegExPOS; User Id =sa; Password =eXCELLENt@2021;" 'get_
    End Function
    Private Sub ChatTest()
        Dim data(1) As String
        data(0) = RegKey

        Dim dt As DataTable = SetChat(data, "/chat/shop/get/buddies")
        If dt.Rows.Count > 0 Then

        End If
    End Sub
    Public Function SetChat(ByVal dta() As String, ByVal subUrl As String) As DataTable
        Dim dt As New DataTable
        Dim params = New Dictionary(Of String, String)
        params.Add("rkey", dta(0))
        Dim jsonResult = CallWebService("http://www.emarketmm.com/api/chat/shop/get/buddies", params)
        Try
            dt = JsonConvert.DeserializeObject(Of DataTable)(jsonResult.Item("result").ToString)
            Return dt
        Catch ex As Exception
            Return dt
        End Try
    End Function

End Class