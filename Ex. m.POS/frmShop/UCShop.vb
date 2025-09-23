Imports System.Data.SqlClient
Imports System.Management
Imports System.IO
Imports System.Data.SQLite
Imports System.Net
Imports System.ComponentModel
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar

Public Class UCShop
    Public Shared U As UCShop
    Public Shared lbl_NotiPlus As Label
    Public Shared lbl_ChatPlus As Label
    Dim UC_Notif As UCNotification = New UCNotification
    Dim UC_ShopOut As UCShopOut = New UCShopOut
    Public Shared cbo_CashAc As ComboBox
    Public Shared Ctr_Closing As DataTable = New DataTable()
    Public Shared pnlLogInSuccess As Panel
    Dim img_Chat As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\Deshboard\chat.png")
    Dim img_Noti As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\Deshboard\noti.png")
    'Dim culture As CultureInfo

    Dim lan_FillDetails, lan_NotPrtAdmin, lan_InvOffUsed, lan_UsedOthCom, lan_PressLogin, lan_CloudToLocal, lan_OfftoCloud, LnUShop_Std_off, LnUShop_Std_on As String
    Declare Auto Function FindWindow Lib "User32.dll" (ByVal lpClassName As String, ByVal lpWindowName As String) As IntPtr
    Declare Auto Function SetForegroundWindow Lib "User32.dll" (ByVal Hwnd As IntPtr) As Long
    Declare Auto Function FindWindowEx Lib "User32.dll" (ByVal hwndParent As IntPtr, ByVal hwndChildAfter As IntPtr, ByVal lpszClass As String, ByVal lpszWindow As String) As IntPtr
    Declare Auto Function SetWindowPos Lib "User32.dll" (ByVal hWnd As Long, ByVal hWndInsertAfter As Long, ByVal X As Long, ByVal Y As Long, ByVal cx As Long, ByVal cy As Long, ByVal wFlags As Long)
    Const HWND_TOPMOST = -1
    Const HWND_NOTOPMOST = -2
    Const SWP_NOSIZE = &H1
    Const SWP_NOMOVE = &H2
    Const SWP_NOACTIVATE = &H10
    Const SWP_SHOWWINDOW = &H40
    Declare Auto Function ShowWindow Lib "User32.dll" (handle As IntPtr, nCmdShow As Integer) As Boolean
    Declare Auto Function IsIconic Lib "User32.dll" (handle As IntPtr) As Boolean
    Private api_srv As String = "http://150.95.91.28:8010/api/RptData/"

    Public Shared img_LoginFinish As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\succcess.png")
    Private Sub StartOrShowProcess(ByVal strProcessName As String)
        Try
            Dim handle As IntPtr
            Dim proc As Process() = Process.GetProcessesByName(strProcessName)
            If proc.Count > 0 Then
                For Each procP As Process In proc
                    handle = procP.MainWindowHandle
                    ' Do we have handle and minimized or not minimized?
                    If handle <> 0 Then
                        ShowWindow(handle, 9)
                        SetForegroundWindow(handle)
                    End If

                Next
            Else 'Not running or started...
                Process.Start(Application.StartupPath & "\LiveChatClient\Live Chat - Client.exe", RegAcNo)
            End If

        Catch ex As Exception
            'Handle your error...
        End Try
    End Sub
    Public Sub loadIni()
        'LoadLanEng()
        'LoadLanMM()

        If isAppInRealWorkflow = False Then
            btnStarting.Visible = True
        Else
            btnStarting.Visible = False
        End If
        LnUShop_Std_off = "အသုံးပြုသူ ဝင်ရောက်ထားခြင်းမရှိပါ"
        LnUShop_Std_on = "အသုံးပြုသူ ဝင်ရောက်ပြီးဖြစ်ပါသည်။"
        lan_FillDetails = "အချက်အလက်ပြည့်စုံစွာထည့်ပါ"
        lan_NotPrtAdmin = "အသုံးပြုသူအမည်၊ Admin ဖြင့်အသုံးပြုမရပါ။"
        lan_InvOffUsed = "Offline ဖြင့်ဝင်ထားသည် အသုံးပြုမရပါ။"
        lan_UsedOthCom = " သည် အခြား computer တွင်အသုံးပြုနေသည်။"
        lan_PressLogin = "အချက်များဖြည့်ပြီး Login ကိုနိပ်ပါ"
        lan_CloudToLocal = "Cloud database မှ data များကို local database သို့ ထည့်မည်(synchronizing)"
        lan_OfftoCloud = "Excellent Multi POS (offline) data များကို mPOS cloud database သို့ ပြောင်းမည်။"

        btnOfftoOn.Visible = False
        If SrvCloud = "f" Then
            LoginBalance = 0
            lblExpAmt.Visible = False

            btnChat2.Visible = False
            btnNoti.Visible = False
            lblChatPlus.Visible = False
            lblNotiPlus.Visible = False
        Else
            If Intr_Condi = True Then
                Off_to_On_Sale_Check()
                LoginBalance = GetDataFromApi("http://150.95.89.109:8090/api/Shop/LoginBalanceApi/" & RegKey)
                'LoginBalance = GetString_to_Double("Select SUM(InAmt- OutAmt) As Blc From TblTopup Where rKey = '" & RegKey & "' Group By rKey")
            Else
            End If
        End If
        Load_User()
        'Load_Counter()
        cboStore.DataSource = Store_Table
        cboStore.DisplayMember = "Store"

        lbl_ChatPlus = Me.lblChatPlus
        lbl_NotiPlus = Me.lblNotiPlus
        cbo_CashAc = Me.cboCashAccount
        pnlLogInSuccess = Me.Panel2
        AddHandler cbo_CashAc.TextChanged, AddressOf cboCounter_TextChanged

        lblShopName.Text = x_ShpName
        lblOther.Text = x_Shpinfo
        lblAcNo.Text = RegAcNo
        lblExpAmt.Text = Tp(LoginBalance)
        If LoginBalance < 1000 Then
            lblExpAmt.ForeColor = Color.Red
        Else
            lblExpAmt.ForeColor = Color.FromArgb(255, 102, 0)
        End If
        If LoginStore = "" Or LoginUser = "" Or LoginCashAccount = "" Then
            pnlLogInSuccess.Visible = False
            Button3.Visible = True
        Else
            cboStore.Text = LoginStore
            CboUName.Text = LoginUser
            cbo_CashAc.Text = LoginCashAccount

            Button3.Visible = False
            pnlLogInSuccess.BackgroundImage = img_LoginFinish
            pnlLogInSuccess.Enabled = False
        End If
        lbl_NotiPlus.Text = ""

        If Intr_Condi = True Then
            'Dim Nti_ As Integer = GetString_to_ID("Select Count(AID) From TblNoti Where RStd = '0' and rKey = '" & RegKey & "'")
            'If Nti_ > 0 Then
            '    lbl_NotiPlus.Text = CStr(Nti_) & "+"
            'End If
            Dim m_ct As Integer = load_msg_count("Excellent POS", RegPhNo)
            If m_ct > 0 Then
                lbl_ChatPlus.Text = m_ct
            Else
                lbl_ChatPlus.Text = ""
            End If
        End If

        LoadImg(PictureBox1, Application.StartupPath & "\xData\ShopLogo.jpg")
        LoadImg(PictureBox2, Application.StartupPath & "\xData\NotiLogo.jpg")


    End Sub
    Private Function load_msg_count(ByVal sdr As String, ByVal rec As String) As Integer
        Try
            Dim rtn As Integer = 0
            Dim dt As DataTable = New DataTable()
            Dim api_ As String = api_srv + "load_msg_for_client/" + sdr + "/" + rec
            dt = Api_DtTable(api_)
            If dt.Rows.Count > 0 Then
                rtn = ChangeNumber(dt.Rows(0)(0).ToString())
            End If
            Return rtn
        Catch ex As Exception
            MsgBox(ex.Message)
            Return Nothing
        End Try
    End Function
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub Load_Counter()

    End Sub
    Private Sub Load_User()
        Dim ds As New DataSet
        ds = New DataSet()
        If SrvCloud = "f" Then
            Dim da As SqlDataAdapter
            da = New SqlDataAdapter("Select UserName From TblLogin", conn)
            da.Fill(ds, "A")
        Else
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select UserName From TblLogin", con_off)
            da.Fill(ds, "A")
        End If
        'If LoginAdmin = True Then
        '    LoginUser = ds.Tables("A").Rows(0).Item(0)
        'End If
        Dim R As DataRow = ds.Tables("A").NewRow
        R("UserName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        CboUName.DataSource = ds.Tables("A")
        CboUName.DisplayMember = "UserName"
    End Sub
    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        OfflineSaleOnline()
    End Sub
    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        Form1.lblNet.Text = ""
        'Dim Chk As Integer = GetString_to_ID_off("Select  AID From TblOffSale LIMIT 1")
        'If Chk = 0 Then
        '    If IsConnectedToInternet() = True Then
        '        If System.IO.File.Exists(Application.StartupPath & "\Cloud_Sqlite.exe") Then Process.Start(Application.StartupPath & "\Cloud_Sqlite.exe", "1")
        '    End If
        'End If
        Me.Cursor = Cursors.Arrow
    End Sub
    Private Sub Off_to_On_Sale_Data()
        If IsConnectedToInternet() = True Then
            Me.Cursor = Cursors.WaitCursor
            BackgroundWorker1.RunWorkerAsync()
            btnOfftoOn.Visible = False
        Else
            MsgBox("no internet connection")
        End If
    End Sub

    Private Sub Off_to_On_Sale_Check()
        If IsConnectedToInternet() = True Then
            Dim Chk As Integer = GetString_to_ID_off("Select  AID From TblOffSale LIMIT 1")
            If Chk <> 0 Then
                btnOfftoOn.Visible = True
            End If
        End If
    End Sub
    'sp_getLoginAllCashAccountAmount
    '            CashAccount NVARCHAR(50),
    'Store NVARCHAR(50),	
    'Cash FLOAT,
    'Bank FLOAT
    'Private Function Prv_ClosingAmt() As DataTable
    '    If Intr_Condi = True Or SrvCloud = "f" Then
    '        Dim dt As DataTable = sp_getLoginAllCashAccountAmount()

    '        'Dim da1 As SqlDataAdapter
    '        'Dim ds1 As New DataSet
    '        'Dim sq As String = "SELECT CashAccount,InAmt,OutAmt,InAmtB,OutAmtB  FROM dbo.GetCashAccountAmt"
    '        'da1 = New SqlDataAdapter(sq & "('" & RegKey & "')", conn)
    '        'da1.Fill(ds1, "F")
    '        If dt.Rows().Count > 0 Then
    '            Return dt
    '        Else
    '            Return Nothing
    '        End If
    '    Else
    '        Dim da1 As SQLiteDataAdapter
    '        Dim ds1 As New DataSet
    '        da1 = New SQLiteDataAdapter("", con_off)
    '        da1.Fill(ds1, "F")
    '        If ds1.Tables("F").Rows().Count > 0 Then
    '            Return ds1.Tables("F")
    '        Else
    '            Return Nothing
    '        End If
    '    End If
    'End Function
    Private Function Prv_ClosingAmt() As DataTable
        If Intr_Condi = True Or SrvCloud = "f" Then
            Dim dt As DataTable = Api_DtTable("http://150.95.89.109:8090/api/Shop/sp_getLoginAllCashAccountAmount/" & RegKey)


            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                Return dt
            Else
                Return Nothing
            End If
        Else
            Dim da1 As SQLiteDataAdapter
            Dim ds1 As New DataSet
            da1 = New SQLiteDataAdapter("", con_off)
            da1.Fill(ds1, "F")
            If ds1.Tables("F").Rows().Count > 0 Then
                Return ds1.Tables("F")
            Else
                Return Nothing
            End If
        End If
    End Function
    Private Sub LoadImg(ByVal pic As PictureBox, ByVal loc_ As String)
        If File.Exists(loc_) Then
            Dim fs As System.IO.FileStream
            fs = New System.IO.FileStream(loc_, IO.FileMode.Open, IO.FileAccess.Read)
            pic.Image = System.Drawing.Image.FromStream(fs)
            fs.Close()
        End If
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If cboStore.Text = "" Or CboUName.Text = "" Then
            MsgBox(lan_FillDetails)
            Exit Sub
        End If

        If Intr_Condi = True Or SrvCloud = "f" Then
            OnlineCLoginNotOpening()
            'OnlineCLogin()
        Else
            OfflineCLogin()
        End If
        'If LoginAdmin = True Then
        '    Form1.BtnExit.Text = "Exit"
        'Else
        '    Form1.BtnExit.Text = "ဆိုင်ပိတ်ရန်"
        'End If
    End Sub
    'Private Sub OnlineCLoginNotOpening()
    '    isStockAdjFinish = False
    '    Dim SrvDate As String = ""
    '    Dim CAmt As Double = ChangeNumber(txtOpAmt.Text)
    '    Dim BAmt As Double = ChangeNumber(txtOpAmtB.Text)
    '    Dim St_Sql As String = "Select Top(1)  StoreDate,ISNULL(StartVrNo,0) As StartVrNo,FORMAT(GETDATE(), 'yyyy-MM-dd') AS FormattedDateTime,AdjDay From TblStore where rKey = '" & RegKey &
    '        "' and Store = N'" & cboStore.Text & "' and StoreDate =  '" + Today.Date + "'"
    '    Dim ds As New DataSet
    '    Dim da As SqlDataAdapter
    '    da = New SqlDataAdapter(St_Sql, conn)
    '    da.Fill(ds, "E")
    '    If ds.Tables("E").Rows.Count > 0 Then
    '        Dim Adjday_ As Integer = ds.Tables("E").Rows(0).Item("AdjDay")
    '        Dim curDay As Integer = Today.Day
    '        If (Adjday_ = curDay) Then isStockAdjFinish = True

    '        LoginStVrNo = ChangeNumber(ds.Tables("E").Rows(0).Item("StartVrNo").ToString) + 1
    '        SrvDate = ds.Tables("E").Rows(0).Item("FormattedDateTime").ToString
    '    Else
    '        Dim Get_() As String
    '        Get_ = GetString_to_2Val("Select Top(1) FORMAT(GETDATE(), 'yyyy-MM-dd') AS FormattedDateTime,AdjDay From TblStore where rKey = '" &
    '                                 RegKey & "' and Store = N'" & cboStore.Text & "'")

    '        Dim Adjday_ As Integer = CInt(Get_(1))
    '        Dim curDay As Integer = Today.Day
    '        If (Adjday_ = curDay) Then isStockAdjFinish = True

    '        SrvDate = Get_(0)
    '        If SrvDate <> "" Then
    '            Dim upd_ As String = "Update TblStore Set StoreDate = '" + SrvDate + "',StartNum = '0' Where  rKey = '" + RegKey + "' and Store = N'" + cboStore.Text + "';"
    '            If CreateTBL(upd_) = False Then
    '                MsgBox("Error Login")
    '                Exit Sub
    '            Else
    '                LoginStVrNo = 1
    '            End If
    '        Else
    '            MsgBox("Invalid  store!")
    '            Exit Sub
    '        End If
    '    End If
    '    With FrmCPwd
    '        txtSDate.Text = SrvDate
    '        LoginDate = SrvDate
    '        .St_ = cboStore.Text
    '        .CashAc_ = cbo_CashAc.Text
    '        .Usr_ = CboUName.Text
    '        .CashAmt = CAmt
    '        .BankAmt = BAmt
    '        .ShowDialog()
    '        txtSDate.Text = SrvDate
    '        If SrvCloud = "f" Then SetSrtName()
    '        If .loginStd = True Then
    '            Button3.Visible = False
    '            pnlLogInSuccess.BackgroundImage = img_LoginFinish
    '            pnlLogInSuccess.Visible = True
    '        End If
    '        '@@@@@@@@@@@@@@@@@
    '    End With
    'End Sub

    'Private Sub OnlineCLogin()
    '    If cboStore.Text = "" Then
    '        MsgBox("ဆိုင်/ဆိုင်ခွဲ ရွေးချယ်ပါ")
    '        Exit Sub
    '    End If
    '    If cboCashAccount.Text = "" Then
    '        MsgBox("Cash Account ရွေးချယ်ပါ")
    '        Exit Sub
    '    End If
    '    Dim St_Sql As String = "Select Top(1)  StoreStd,StoreDate,StartVrNo From TblStore where rKey = '" & RegKey &
    '        "' and Store = N'" & cboStore.Text & "'"
    '    Dim ds As New DataSet
    '    Dim da As SqlDataAdapter
    '    da = New SqlDataAdapter(St_Sql, conn)
    '    da.Fill(ds, "E")
    '    If ds.Tables("E").Rows.Count > 0 Then
    '        If ds.Tables("E").Rows(0).Item("StoreStd") = 0 Then
    '            With FrmCashierPwd
    '                .St_ = cboStore.Text
    '                .CashAc_ = cbo_CashAc.Text
    '                .Usr_ = CboUName.Text
    '                .ShowDialog()
    '                txtSDate.Text = LoginDate
    '                If SrvCloud = "f" Then SetSrtName()
    '                If .loginStd = True Then
    '                    Button3.Visible = False
    '                    pnlLogInSuccess.BackgroundImage = img_LoginFinish
    '                    pnlLogInSuccess.Visible = True
    '                End If
    '            End With
    '        Else
    '            With FrmCPwd
    '                txtSDate.Text = LoginDate
    '                LoginDate = ds.Tables("E").Rows(0).Item("StoreDate")
    '                LoginStVrNo = ds.Tables("E").Rows(0).Item("StartVrNo").ToString
    '                .St_ = cboStore.Text
    '                .CashAc_ = cbo_CashAc.Text
    '                .Usr_ = CboUName.Text
    '                .ShowDialog()
    '                txtSDate.Text = LoginDate
    '                If SrvCloud = "f" Then SetSrtName()
    '                If .loginStd = True Then

    '                    Button3.Visible = False
    '                    pnlLogInSuccess.BackgroundImage = img_LoginFinish
    '                    pnlLogInSuccess.Visible = True
    '                End If
    '            End With
    '        End If
    '    Else
    '        MsgBox("Invalid pwd or Empty store!")
    '    End If
    'End Sub
    Private Sub OnlineCLoginNotOpening()
        isStockAdjFinish = False
        Dim SrvDate As String = ""
        Dim CAmt As Double = ChangeNumber(txtOpAmt.Text)
        Dim BAmt As Double = ChangeNumber(txtOpAmtB.Text)
        Dim dt As DataTable
        dt = Api_DtTable("http://150.95.89.109:8090/api/Shop/OnlineCLoginNotOpening/" & RegKey & "/" & cboStore.Text)

        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
            Dim Adjday_ As Integer = dt.Rows(0).Item("AdjDay")
            Dim curDay As Integer = Today.Day
            If (Adjday_ = curDay) Then isStockAdjFinish = True

            LoginStVrNo = ChangeNumber(dt.Rows(0).Item("StartVrNo").ToString) + 1
            SrvDate = dt.Rows(0).Item("FormattedDateTime").ToString
        Else
            Dim Get_() As String

            Get_ = GetData2valFromApi("http://150.95.89.109:8090/api/Shop/OnlineCLoginNotOpening2val/" & RegKey & "/" & cboStore.Text)
            'Get_ = GetString_to_2Val("Select Top(1) FORMAT(GETDATE(), 'yyyy-MM-dd') AS FormattedDateTime,AdjDay From TblStore where rKey = '" &
            '                         RegKey & "' and Store = N'" & cboStore.Text & "'")

            Dim Adjday_ As Integer = CInt(Get_(1))
            Dim curDay As Integer = Today.Day
            If (Adjday_ = curDay) Then isStockAdjFinish = True

            SrvDate = Get_(0)
            If SrvDate <> "" Then
                SrvDate = ConvertandSplit(SrvDate)
                Dim std As Boolean = PostMethodToAPISimple("http://150.95.89.109:8090/api/Shop/Update_OnlineCLogin/" & SrvDate & "/" & RegKey & "/" & cboStore.Text)
                'Dim upd_ As String = "Update TblStore Set StoreDate = '" + SrvDate + "',StartNum = '0' Where  rKey = '" + RegKey + "' and Store = N'" + cboStore.Text + "';"
                If std = False Then
                    MsgBox("Error Login")
                    Exit Sub
                Else
                    LoginStVrNo = 1
                End If
            Else
                MsgBox("Invalid  store!")
                Exit Sub
            End If
        End If
        With FrmCPwd
            txtSDate.Text = SrvDate
            LoginDate = SrvDate
            .St_ = cboStore.Text
            .CashAc_ = cbo_CashAc.Text
            .Usr_ = CboUName.Text
            .CashAmt = CAmt
            .BankAmt = BAmt
            .ShowDialog()
            txtSDate.Text = SrvDate
            If SrvCloud = "f" Then SetSrtName()
            If .loginStd = True Then
                Button3.Visible = False
                pnlLogInSuccess.BackgroundImage = img_LoginFinish
                pnlLogInSuccess.Visible = True
            End If
            '@@@@@@@@@@@@@@@@@
        End With
    End Sub
    Private Sub SetSrtName()
        Dim Ins_1 As String = ""
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SqlDataAdapter
        da = New SqlDataAdapter("Select StockName,Barcode,Store From TblStock Where Store = N'" & LoginStore & "'", conn)
        da.Fill(ds, "A")
        If ds.Tables("A").Rows().Count > 0 Then
            For i As Integer = 0 To ds.Tables("A").Rows().Count - 1
                With ds.Tables("A").Rows(i)
                    Ins_1 = Ins_1 & "Update TblStock set SrtSName = N'" & MMWords(.Item("StockName").ToString) & "' Where Barcode = N'" & .Item("Barcode").ToString & "' and Store = N'" & .Item("Store").ToString & "';"
                End With
                If (i / 500) = 0 Then
                    CreateTBL(Ins_1)
                    Ins_1 = ""
                End If
            Next
            If Ins_1 <> "" Then
                CreateTBL(Ins_1)
            End If
        End If
    End Sub

    Private Sub OfflineCLogin()
        'Dim OAmt As Double = ChangeNumber(txtOpAmt.Text)
        Dim St_Sql As String = "Select StoreStd,StoreDate,IFNULL(StartVrNo,'') As StartVrNo From TblStore where  Store = '" & cboStore.Text & "' LIMIT 1"
        Dim ds As New DataSet
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter(St_Sql, con_off)
        da.Fill(ds, "E")
        If ds.Tables("E").Rows.Count > 0 Then
            If ds.Tables("E").Rows(0).Item("StoreStd") = 0 Then
                With FrmCashierPwd
                    .St_ = cboStore.Text
                    .CashAc_ = cbo_CashAc.Text
                    .Usr_ = CboUName.Text
                    '.Ctr_Amt = OAmt
                    .ShowDialog()
                    txtSDate.Text = LoginDate
                    If .loginStd = True Then
                        ' CtAmtSet() CashAccount အတွက် စဉ်စားရန်
                    End If
                End With
            Else
                With FrmCPwd
                    txtSDate.Text = LoginDate
                    LoginDate = ds.Tables("E").Rows(0).Item("StoreDate")
                    LoginStVrNo = ds.Tables("E").Rows(0).Item("StartVrNo").ToString
                    .St_ = cboStore.Text
                    .CashAc_ = cbo_CashAc.Text
                    .Usr_ = CboUName.Text
                    '.Ctr_Amt = OAmt
                    .ShowDialog()
                    pnlLogInSuccess.BackgroundImage = img_LoginFinish
                    pnlLogInSuccess.Visible = True
                    txtSDate.Text = LoginDate
                    If .loginStd = True Then
                        'CtAmtSet() CashAccount အတွက် စဉ်စားရန်
                    End If
                End With
            End If
        Else
            MsgBox("Empty store!")
        End If
    End Sub
    Private Sub UCShop_Load(sender As Object, e As EventArgs) Handles Me.Load

        Ctr_Closing = Prv_ClosingAmt()
        lblRegPhNo.Text = Ln_PhNo
    End Sub
    Public Sub Relogin()
        Ctr_Closing = Prv_ClosingAmt()
    End Sub
    Private Sub LoadShopImg()
        Try
            ServicePointManager.Expect100Continue = True
            ServicePointManager.SecurityProtocol = CType(3072, SecurityProtocolType)
            Dim json As String = (New WebClient).DownloadString(HostApi & "/get/data/" & RegKey)
            Dim dt As DataTable = Tabulate(json)
            If dt.Rows.Count > 0 Then
                Dim _iImg1 As String = dt.Rows(0).Item("img1").ToString
                Dim _iImg2 As String = dt.Rows(0).Item("img2").ToString
                Dim _ivalue As Integer = dt.Rows(0).Item("value")
                If _ivalue > w_LogoStd Then
                    If _iImg1 <> "" Then
                        Me.Cursor = Cursors.WaitCursor
                        Dim tClient As WebClient = New WebClient
                        Dim tImage As Bitmap = Bitmap.FromStream(New MemoryStream(tClient.DownloadData(HostApi & "/" & _iImg1)))
                        PictureBox1.BackgroundImage = tImage
                        SaveLocal()
                        Me.Cursor = Cursors.Arrow
                    End If
                    If _iImg2 <> "" Then
                        Me.Cursor = Cursors.WaitCursor
                        Dim tClient As WebClient = New WebClient
                        Dim tImage As Bitmap = Bitmap.FromStream(New MemoryStream(tClient.DownloadData(HostApi & "/" & _iImg2)))
                        PictureBox2.BackgroundImage = tImage
                        SaveNotiLogo()
                        Me.Cursor = Cursors.Arrow
                    End If
                Else
                    LoadImg(PictureBox1, Application.StartupPath & "\xData\ShopLogo.jpg")
                    LoadImg(PictureBox2, Application.StartupPath & "\xData\NotiLogo.jpg")
                End If
            End If
        Catch ex As Exception
            LoadImg(PictureBox1, Application.StartupPath & "\xData\ShopLogo.jpg")
            LoadImg(PictureBox2, Application.StartupPath & "\xData\NotiLogo.jpg")
        End Try
    End Sub
    Private Sub SaveLocal()
        Dim file_name As String = Application.StartupPath & "\xData\ShopLogo.jpg"
        If File.Exists(file_name) Then
            IO.File.Delete(file_name)
        End If
        Dim bm As Bitmap = PictureBox1.BackgroundImage
        Dim bmp As New Bitmap(480, 370)
        Using g As Graphics = Graphics.FromImage(bmp)
            g.DrawImage(bm, 0, 0, bmp.Width, bmp.Height)
            bmp.Save(file_name)
        End Using
    End Sub


    Private Sub btnInfo_Click(sender As Object, e As EventArgs) Handles btnNoti.Click
        If SrvLogin = False Then
            If Intr_Condi = False Then
                MsgBox(lan_InvOffUsed)
                Exit Sub
            End If
            Dim ChkInt As String = ChkLoginUserStd()
            If ChkInt <> "" Then
                MsgBox(ChkInt)
                End
            End If
        End If
        If LoginStore = "" Then
            MessageBox.Show(lan_PressLogin, "Must do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
            End
        End If
        UC_Notif.InClr()
        Form1.UCFormPanel(UC_Notif, Form1.Panel_Main)
    End Sub

    Private Sub btnStarting_Click(sender As Object, e As EventArgs) Handles btnStarting.Click
        MsgBox("ရေးရန်ကျန်")
    End Sub

    Private Sub SaveNotiLogo()
        Try
            Dim file_name As String = Application.StartupPath & "\xData\NotiLogo.jpg"
            If File.Exists(file_name) Then
                IO.File.Delete(file_name)
            End If
            Dim bm As Bitmap = PictureBox2.BackgroundImage
            Dim bmp As New Bitmap(48, 48)
            Using g As Graphics = Graphics.FromImage(bmp)
                g.DrawImage(bm, 0, 0, bmp.Width, bmp.Height)
                bmp.Save(file_name)
            End Using
            SaveChatLogo()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub SaveChatLogo()
        Dim file_name As String = Application.StartupPath & "\xData\ChatLogo.jpg"
        If File.Exists(file_name) Then
            IO.File.Delete(file_name)
        End If
        Dim bm As Bitmap = PictureBox3.BackgroundImage
        Dim bmp As New Bitmap(16, 16)
        Using g As Graphics = Graphics.FromImage(bmp)
            g.DrawImage(bm, 0, 0, bmp.Width, bmp.Height)
            bmp.Save(file_name)
        End Using
    End Sub


    Private Sub Button2_Click_1(sender As Object, e As EventArgs)
        If SrvLogin = False Then
            If Intr_Condi = False Then
                MsgBox(lan_InvOffUsed)
                Exit Sub
            End If
        End If
        If LoginStore = "" Then
            MessageBox.Show(lan_PressLogin, "Must do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        FrmWebPost.ShowDialog()
    End Sub
    Private Sub cboCounter_TextChanged(sender As Object, e As EventArgs) 'Handles cboCounter.TextChanged
        If Ctr_Closing Is Nothing = False Then
            For i As Integer = 0 To Ctr_Closing.Rows.Count - 1
                With Ctr_Closing.Rows(i)
                    'sp_getLoginAllCashAccountAmount
                    '            CashAccount NVARCHAR(50),
                    'Store NVARCHAR(50),	
                    'Cash FLOAT,
                    'Bank FLOAT
                    If .Item("CashAccount").ToString = cbo_CashAc.Text Then
                        txtOpAmt.Text = Tp(.Item("Cash"))
                        txtOpAmtB.Text = Tp(.Item("Bank"))
                    End If
                End With
            Next
        End If

    End Sub


    Private Sub Button3_Click_1(sender As Object, e As EventArgs) Handles btnChat2.Click
        If SrvLogin = False Then
            If Intr_Condi = False Then
                MsgBox(lan_InvOffUsed)
                Exit Sub
            End If
            Dim ChkInt As String = ChkLoginUserStd()
            If ChkInt <> "" Then
                MsgBox(ChkInt)
                End
            End If
        End If
        If LoginStore = "" Then
            MessageBox.Show(lan_PressLogin, "Must do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
            End
        End If
        Dim path_ As String = Application.StartupPath & "\LiveChatClient\Live Chat - Client.exe"
        If File.Exists(path_) Then
            StartOrShowProcess("Live Chat - Client")
        Else
            MsgBox("Live Chat ကို အသုံးပြု၍ မရနိုင်ပါ။")
        End If
        'StartOrShowProcess("Live Chat - Client")
    End Sub
    Private Sub Button1_Click_1(sender As Object, e As EventArgs)
        Dim d2 As Integer = MessageBox.Show(lan_CloudToLocal, "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
        If d2 = 6 Then
            If SrvLogin = False Then
                If Intr_Condi = False Then
                    MsgBox(lan_InvOffUsed)
                    Exit Sub
                End If
            End If
            If LoginStore = "" Then
                MessageBox.Show(lan_PressLogin, "Must do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If
            'If System.IO.File.Exists(Application.StartupPath & "\Cloud_Sqlite.exe") Then Process.Start(Application.StartupPath & "\Cloud_Sqlite.exe", "0")
        End If
    End Sub

    'Private Sub PictureBox4_Click(sender As Object, e As EventArgs) Handles PictureBox4.Click
    '    If l_Shop <> "" Then NavigateWebURL(l_Shop, l_Browser)
    'End Sub


    Private Sub btnOfftoOn_Click(sender As Object, e As EventArgs) Handles btnOfftoOn.Click
        If SrvLogin = False Then
            If Intr_Condi = False Then
                MsgBox(lan_InvOffUsed)
                Exit Sub
            End If
        End If
        If LoginStore = "" Then
            MessageBox.Show(lan_PressLogin, "Must do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        Off_to_On_Sale_Data()
    End Sub

    Private Sub cboStore_DropDownClosed(sender As Object, e As EventArgs) Handles cboStore.DropDownClosed
        If cboStore.Text <> "" Then

            cbo_CashAc.DataSource = Get_CashAccountDataTable(cboStore.Text)
            cbo_CashAc.DisplayMember = "CashAccount"
        Else
            cbo_CashAc.DataSource = Nothing
        End If
    End Sub

    'Private Sub Duplicate_Stock()
    '    '     SELECT  Item_ID, Station FROM Purchase GROUP BY Item_ID, Station HAVING  (COUNT(Item_ID) > 1)
    '    Dim DelSql As String = ""
    '    'Dim InsSql As String = ""
    '    Dim da As SqlClient.SqlDataAdapter
    '    Dim ds As New DataSet
    '    Dim Sq As String = "SELECT  Barcode,Store FROM TblStock  Where rKey = '" & RegKey & "' GROUP BY Barcode,Store HAVING  (COUNT(Barcode) > 1)"
    '    da = New SqlDataAdapter(Sq, conn)
    '    da.Fill(ds, "E")
    '    If ds.Tables("E").Rows().Count > 0 Then
    '        For j As Integer = 0 To ds.Tables("E").Rows().Count - 1
    '            DelSql = DelSql & "Delete Top(1) From  TblStock  where Barcode= N'" & ds.Tables("E").Rows(j).Item("Barcode").ToString & "' and Store = N'" & ds.Tables("E").Rows(j).Item("Store").ToString & "' and rKey = '" & RegKey & "';"
    '            'InsSql = InsSql & Ins_Stock(ds.Tables("E").Rows(j).Item("Item_ID").ToString, ds.Tables("E").Rows(j).Item("Station").ToString)
    '        Next
    '    End If
    '    If DelSql <> "" Then CreateTBL(DelSql)
    '    'If InsSql <> "" Then CreateTBL(InsSql)
    'End Sub
End Class
