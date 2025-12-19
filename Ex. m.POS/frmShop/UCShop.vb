Imports System.IO
Imports System.Data.SQLite
Imports System.ComponentModel
Imports System.Threading
Imports Newtonsoft.Json.Linq

Public Class UCShop
    Public Shared U As UCShop
    Dim UC_ShopOut As UCShopOut = New UCShopOut
    Public Shared cbo_CashAc As ComboBox
    Public Shared Ctr_Closing As DataTable = New DataTable()
    Public Shared pnlLogInSuccess As Panel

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
        btnStarting.Visible = False

        'If Intr_Condi Then
        '    If isAppInRealWorkflow = False Then
        '        btnStarting.Visible = True
        '        Dim currentDate As Date = DateTime.Now
        '        Dim daysDiff As Integer = DateDiff(DateInterval.Day, St_AppRegDate, currentDate)
        '        Dim Remain_d As Integer = (30 - daysDiff)
        '        btnStarting.Text = "လုပ်ငန်းစတင်လည်ပါတ်ပါမည်, လက်ကျန် ရက် (" & Remain_d & " ရက်)"
        '        If Remain_d <= 0 Then
        '            MsgBox("လုပ်ငန်းစတင်လည်ပါတ်ရန် သတ်မှတ်ချိန်ပြည့်သွားပါသဖြင့် , Auto သတ်မှတ်ပါမည်။")

        '            Dim Success As Integer = GetDataFromApi("http://" & ApiUrl & "/api/Shop/sp_setAppStarting_String/" & DbName & "/" & RegKey)
        '            If Success = 1 Then
        '                MsgBox("လုပ်ငန်းစတင်လည်ပါတ်မည့်ရက် သတ်မှတ်ပြီးပါပြီ။")
        '                btnStarting.Visible = False
        '                isAppInRealWorkflow = True
        '            Else
        '                MsgBox("error: Excellent နှင့်ဆက်သွယ်ပါ။")
        '            End If
        '        End If
        '    Else
        '        btnStarting.Visible = False
        '    End If
        'Else
        '    btnStarting.Visible = False
        'End If

        LnUShop_Std_off = "အသုံးပြုသူ ဝင်ရောက်ထားခြင်းမရှိပါ"
        LnUShop_Std_on = "အသုံးပြုသူ ဝင်ရောက်ပြီးဖြစ်ပါသည်။"
        lan_FillDetails = "အချက်အလက်ပြည့်စုံစွာထည့်ပါ"
        lan_NotPrtAdmin = "အသုံးပြုသူအမည်၊ Admin ဖြင့်အသုံးပြုမရပါ။"
        lan_InvOffUsed = "Offline ဖြင့်ဝင်ထားသည် အသုံးပြုမရပါ။"
        lan_UsedOthCom = " သည် အခြား computer တွင်အသုံးပြုနေသည်။"
        lan_PressLogin = "အချက်များဖြည့်ပြီး Login ကိုနိပ်ပါ"
        lan_CloudToLocal = "Cloud database မှ data များကို local database သို့ ထည့်မည်(synchronizing)"
        lan_OfftoCloud = "Excellent Multi POS (offline) data များကို mPOS cloud database သို့ ပြောင်းမည်။"

        Load_User()
        cboStore.DataSource = Store_Table
        cboStore.DisplayMember = "Store"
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

            CboUName.Enabled = True
            cboCashAccount.Enabled = True
            cboStore.Enabled = True
        Else
            cboStore.Text = LoginStore
            CboUName.Text = LoginUser
            cbo_CashAc.Text = LoginCashAccount

            Button3.Visible = False
            pnlLogInSuccess.BackgroundImage = My.Resources.succcess ' img_LoginFinish
            pnlLogInSuccess.Enabled = False

            CboUName.Enabled = False
            cboCashAccount.Enabled = False
            cboStore.Enabled = False
        End If
    End Sub
    Public Sub New()
        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
            'Throw New Exception("UCRegisterItem must be created on STA thread")
            Exit Sub
        End If
        InitializeComponent()
        U = Me
    End Sub
    Private Sub Load_User()
        Dim ds As New DataSet
        ds = New DataSet()

        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select UserName From TblLogin", con_off)
        da.Fill(ds, "A")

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
        'FrmDeshboard.lblNet.Text = ""
        Me.Cursor = Cursors.Arrow
    End Sub
    Private Function Prv_ClosingAmt() As DataTable
        If Intr_Condi = True Then
            Dim dt As DataTable = Api_DtTable("http://" & ApiUrl & "/api/Shop/sp_getLoginAllCashAccountAmount/" & DbName & "/" & RegKey)
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                FillCopy_SqLite_Dt("Delete From TblCashAccount", "TblCashAccount", dt)
                Return dt
                '    'TblCashAccount CashAccount,Store,Cash,Bank
            Else
                Return Nothing
            End If
        Else
            Dim da1 As SQLiteDataAdapter
            Dim ds1 As New DataSet
            da1 = New SQLiteDataAdapter("SELECT CashAccount,Store,Cash,Bank FROM TblCashAccount", con_off)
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

        If Intr_Condi = True Then
            OnlineCLoginNotOpening()
            'OnlineCLogin()
        Else
            OfflineCLogin()
        End If
        'If LoginAdmin = True Then
        '    FrmDeshboard.BtnExit.Text = "Exit"
        'Else
        '    FrmDeshboard.BtnExit.Text = "ဆိုင်ပိတ်ရန်"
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
        'Dim dt As DataTable
        'dt = Api_DtTable("http://" & ApiUrl & "/api/Shop/sp_ShopData/" & DbName & "/" & RegKey & "/" & cboStore.Text & "/" & cbo_CashAc.Text)

        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("Store") = cboStore.Text
        jsonObject("CashAccount") = cbo_CashAc.Text
        Dim jsonToSend As String = jsonObject.ToString()
        Dim dt As DataTable
        Dim api As ApiResult = PostJsonToApi_DT("Shop/sp_ShopData_2", jsonToSend)
        If api.Success Then
            dt = api.Table
        Else
            MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
            Exit Sub
        End If

        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
            '(gKey,Columns1,Columns2,Columns3,Columns4)
            Dim OnlineCLoginNotOpening As String = ""
            Dim rows() As DataRow = dt.Select("gKey = 'OnlineCLoginNotOpening'")
            If rows.Length > 0 Then
                OnlineCLoginNotOpening = rows(0)("gKey").ToString()
                Dim Adjday_ As Integer = ChangeNumber(rows(0)("Columns4").ToString()) 'dt.Rows(0).Item("AdjDay")
                Dim curDay As Integer = Today.Day
                If (Adjday_ = curDay) Then isStockAdjFinish = True
                LoginStVrNo = ChangeNumber(rows(0)("Columns2").ToString) + 1 ' ChangeNumber(dt.Rows(0).Item("StartVrNo").ToString) + 1
                SrvDate = rows(0)("Columns3").ToString() 'dt.Rows(0).Item("FormattedDateTime").ToString
                'အခြား data များ ယူရန်
                '#Currency
                Dim rowC() As DataRow = dt.Select("gKey = 'TblCurrency'")
                If rowC.Length > 0 Then
                    'If Std_Currency <> "" Then
                    Currency_Rate = ChangeNumber(rowC(0)("Columns1").ToString)
                    Currency_AID = ChangeNumber(rowC(0)("Columns2").ToString)
                    'End If
                End If
                '#CASH_ACCOUNT
                '--- မူလ DataTable (dt) ထဲကနေ filter လုပ်မယ် ---
                Dim filteredRows() As DataRow = dt.Select("gKey = 'CASH_ACCOUNT'")
                '--- အသစ်အနေနဲ့ DataTable ပြန်ယူမယ် ---
                'AID,Account,Amt
                CashAccount_Table = Nothing
                If filteredRows.Length > 0 Then
                    Dim tmpDt As New DataTable
                    tmpDt.Columns.AddRange(New DataColumn() {
                          New DataColumn("AID", GetType(Integer)),
                          New DataColumn("Account", GetType(String)),
                          New DataColumn("Amt", GetType(Double))
                           })

                    For Each k As DataRow In filteredRows
                        Dim z As DataRow = tmpDt.NewRow
                        z("AID") = k("AID")
                        z("Account") = k("Columns1").ToString()
                        z("Amt") = ChangeNumber(k("Columns2").ToString())
                        tmpDt.Rows.InsertAt(z, 0)
                    Next
                    tmpDt.DefaultView.Sort = "AID ASC"
                    CashAccount_Table = tmpDt.DefaultView.ToTable()
                    'CashAccount_Table = tmpDt.Select("Order By AID")
                End If
                'End
            Else
                MsgBox("Server နှင့် ချိတ်ဆက်မှုမရပါ, Check your internet connection!")
                Exit Sub
            End If
        Else
            MsgBox("Server နှင့် ချိတ်ဆက်မှုမရပါ, Check your internet connection!")
            Exit Sub
        End If

        'Dim Get_() As String
        'Get_ = GetData2valFromApi("http://" & ApiUrl & "/api/Shop/OnlineCLoginNotOpening2val/" & DbName & "/" & RegKey & "/" & cboStore.Text)

        'Dim Adjday_ As Integer = CInt(Get_(1))
        'Dim curDay As Integer = Today.Day
        'If (Adjday_ = curDay) Then isStockAdjFinish = True
        'SrvDate = Get_(0)
        'If SrvDate <> "" Then
        '    SrvDate = ConvertandSplit(SrvDate)
        '    Dim std As Boolean = PostMethodToAPISimple("http://" & ApiUrl & "/api/Shop/Update_OnlineCLogin/" & DbName & "/" & SrvDate & "/" & RegKey & "/" & cboStore.Text)

        '    If std = False Then
        '        MsgBox("Error Login")
        '        Exit Sub
        '    Else
        '        LoginStVrNo = 1
        '    End If
        'Else
        '    MsgBox("Invalid server date!")
        '    Exit Sub
        'End If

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
            If .loginStd = True Then
                Button3.Visible = False
                pnlLogInSuccess.BackgroundImage = My.Resources.succcess ' img_LoginFinish
                pnlLogInSuccess.Visible = True

                CboUName.Enabled = False
                cboCashAccount.Enabled = False
                cboStore.Enabled = False

                Dim Chk As Integer = GetString_to_ID_off("Select  AID From TblOffSale Where VrNo IS NOT NULL  LIMIT 1")
                If Chk > 0 Then
                    If BackgroundWorker1.IsBusy = False Then BackgroundWorker1.RunWorkerAsync()
                End If
            End If
            '@@@@@@@@@@@@@@@@@
        End With
    End Sub
    'Private Sub OnlineCLoginNotOpening() 'မဖျက်ရ လိုအပ်နိုင်
    '    isStockAdjFinish = False
    '    Dim SrvDate As String = ""
    '    Dim CAmt As Double = ChangeNumber(txtOpAmt.Text)
    '    Dim BAmt As Double = ChangeNumber(txtOpAmtB.Text)
    '    Dim dt As DataTable
    '    dt = Api_DtTable("http://" & ApiUrl & "/api/Shop/OnlineCLoginNotOpening/" & DbName & "/" & RegKey & "/" & cboStore.Text)

    '    If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
    '        Dim Adjday_ As Integer = dt.Rows(0).Item("AdjDay")
    '        Dim curDay As Integer = Today.Day
    '        If (Adjday_ = curDay) Then isStockAdjFinish = True
    '        LoginStVrNo = ChangeNumber(dt.Rows(0).Item("StartVrNo").ToString) + 1
    '        SrvDate = dt.Rows(0).Item("FormattedDateTime").ToString
    '    Else
    '        Dim Get_() As String
    '        Get_ = GetData2valFromApi("http://" & ApiUrl & "/api/Shop/OnlineCLoginNotOpening2val/" & DbName & "/" & RegKey & "/" & cboStore.Text)

    '        Dim Adjday_ As Integer = CInt(Get_(1))
    '        Dim curDay As Integer = Today.Day
    '        If (Adjday_ = curDay) Then isStockAdjFinish = True
    '        SrvDate = Get_(0)
    '        If SrvDate <> "" Then
    '            SrvDate = ConvertandSplit(SrvDate)
    '            Dim std As Boolean = PostMethodToAPISimple("http://" & ApiUrl & "/api/Shop/Update_OnlineCLogin/" & DbName & "/" & SrvDate & "/" & RegKey & "/" & cboStore.Text)

    '            If std = False Then
    '                MsgBox("Error Login")
    '                Exit Sub
    '            Else
    '                LoginStVrNo = 1
    '            End If
    '        Else
    '            MsgBox("Invalid server date!")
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
    '        If .loginStd = True Then
    '            Button3.Visible = False
    '            pnlLogInSuccess.BackgroundImage = My.Resources.succcess ' img_LoginFinish
    '            pnlLogInSuccess.Visible = True

    '            Dim Chk As Integer = GetString_to_ID_off("Select  AID From TblOffSale Where VrNo IS NOT NULL  LIMIT 1")
    '            If Chk > 0 Then
    '                If BackgroundWorker1.IsBusy = False Then BackgroundWorker1.RunWorkerAsync()
    '            End If
    '        End If
    '        '@@@@@@@@@@@@@@@@@
    '    End With
    'End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs)
        FrmSendNoti.ShowDialog()
    End Sub
    'Private Sub SetSrtName()
    '    Dim Ins_1 As String = ""
    '    Dim ds As New DataSet
    '    ds = New DataSet()
    '    Dim da As SqlDataAdapter
    '    da = New SqlDataAdapter("Select StockName,Barcode,Store From TblStock Where Store = N'" & LoginStore & "'", conn)
    '    da.Fill(ds, "A")
    '    If ds.Tables("A").Rows().Count > 0 Then
    '        For i As Integer = 0 To ds.Tables("A").Rows().Count - 1
    '            With ds.Tables("A").Rows(i)
    '                Ins_1 = Ins_1 & "Update TblStock set SrtSName = N'" & MMWords(.Item("StockName").ToString) & "' Where Barcode = N'" & .Item("Barcode").ToString & "' and Store = N'" & .Item("Store").ToString & "';"
    '            End With
    '            If (i / 500) = 0 Then
    '                CreateTBL(Ins_1)
    '                Ins_1 = ""
    '            End If
    '        Next
    '        If Ins_1 <> "" Then
    '            CreateTBL(Ins_1)
    '        End If
    '    End If
    'End Sub
    Private Sub OfflineCLogin()
        'Dim OAmt As Double = ChangeNumber(txtOpAmt.Text)
        Dim St_Sql As String = "Select StoreDate,IFNULL(StartVrNo,'') As StartVrNo From TblStore where  Store = '" & cboStore.Text & "' LIMIT 1"
        Dim ds As New DataSet
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter(St_Sql, con_off)
        da.Fill(ds, "E")
        If ds.Tables("E").Rows.Count > 0 Then
            With FrmCPwd
                LoginDate = Today.ToString("yyyy-MM-dd")
                txtSDate.Text = LoginDate
                LoginStVrNo = ds.Tables("E").Rows(0).Item("StartVrNo").ToString
                .St_ = cboStore.Text
                .CashAc_ = cbo_CashAc.Text
                .Usr_ = CboUName.Text
                .ShowDialog()
                If .loginStd = True Then
                    'CtAmtSet() CashAccount အတွက် စဉ်စားရန်
                    pnlLogInSuccess.BackgroundImage = My.Resources.succcess
                    pnlLogInSuccess.Visible = True
                    txtSDate.Text = LoginDate
                    Button3.Visible = False
                    btnStarting.Visible = False

                    CboUName.Enabled = False
                    cboCashAccount.Enabled = False
                    cboStore.Enabled = False
                End If
            End With
        Else
            MsgBox("Empty store!")
        End If
    End Sub

    Private Sub btnChat_Click(sender As Object, e As EventArgs)
        If Intr_Condi = False Then
            MsgBox(lan_InvOffUsed)
            Exit Sub
        End If
        'If ChkLoginUserStd() <> "" Then
        '    MsgBox(RegAcNo & lan_UsedOthCom)
        '    Exit Sub
        'End If

        If LoginStore = "" Then
            MessageBox.Show(lan_PressLogin, "Must Do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
            End
        End If
        FrmLiveChatClient.ShowDialog()
    End Sub

    Private Sub UCShop_Load(sender As Object, e As EventArgs) Handles Me.Load
        Ctr_Closing = Prv_ClosingAmt()
        lblRegPhNo.Text = Ln_PhNo
    End Sub
    'Public Sub Relogin()
    '    Ctr_Closing = Prv_ClosingAmt()
    'End Sub

    Private Sub btnStarting_Click(sender As Object, e As EventArgs) Handles btnStarting.Click
        'With FrmStartAppUsing
        '    .ShowDialog()
        '    If .Success = 1 Then
        '        MsgBox("လုပ်ငန်းစတင်လည်ပါတ်မည့်ရက် သတ်မှတ်ပြီးပါပြီ။")
        '        btnStarting.Visible = False
        '        isAppInRealWorkflow = True
        '    Else
        '        MsgBox("error: Excellent နှင့်ဆက်သွယ်ပါ။")
        '    End If
        'End With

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
                        If Intr_Condi = True Then
                            txtOpAmt.Text = Tp(.Item("Cash"))
                            txtOpAmtB.Text = Tp(.Item("Bank"))
                        Else
                            txtOpAmt.Text = "Offline"
                            txtOpAmtB.Text = "Offline"
                        End If
                    End If
                End With
            Next
        End If

    End Sub


    Private Sub Button3_Click_1(sender As Object, e As EventArgs) Handles btnChat2.Click
        If Intr_Condi = False Then
            MsgBox(lan_InvOffUsed)
            Exit Sub
        End If
        'Dim ChkInt As String = ChkLoginUserStd()
        'If ChkInt <> "" Then
        '    MsgBox(ChkInt)
        '    End
        'End If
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
    'Private Sub Button1_Click_1(sender As Object, e As EventArgs)
    '    Dim d2 As Integer = MessageBox.Show(lan_CloudToLocal, "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '    If d2 = 6 Then
    '        If Intr_Condi = False Then
    '            MsgBox(lan_InvOffUsed)
    '            Exit Sub
    '        End If
    '        If LoginStore = "" Then
    '            MessageBox.Show(lan_PressLogin, "Must do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    '            Exit Sub
    '        End If
    '    End If
    'End Sub


    Private Sub cboStore_DropDownClosed(sender As Object, e As EventArgs) Handles cboStore.DropDownClosed
        If cboStore.Text <> "" Then

            cbo_CashAc.DataSource = Get_CashAccountDataTable(cboStore.Text)
            cbo_CashAc.DisplayMember = "CashAccount"
        Else
            cbo_CashAc.DataSource = Nothing
        End If
    End Sub

End Class
