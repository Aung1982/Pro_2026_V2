Imports System.IO
Imports System.Data.SQLite
Imports System.ComponentModel
Imports System.Threading
Imports Newtonsoft.Json.Linq

Public Class UCShop
    Public Shared U As UCShop
    Dim UC_ShopOut As UCShopOut = New UCShopOut
    Public Shared cbo_CashAc, cbo_Store As ComboBox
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

    Public Event LoginSuccess(storeName As String, cashAccount As String)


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

        btnStarting.Visible = False
        lblShopDate.Text = RegisterShopName
        LnUShop_Std_off = "အသုံးပြုသူ ဝင်ရောက်ထားခြင်းမရှိပါ"
        LnUShop_Std_on = "အသုံးပြုသူ ဝင်ရောက်ပြီးဖြစ်ပါသည်။"
        lan_FillDetails = "အချက်အလက်ပြည့်စုံစွာထည့်ပါ"
        lan_NotPrtAdmin = "အသုံးပြုသူအမည်၊ Admin ဖြင့်အသုံးပြုမရပါ။"
        lan_InvOffUsed = "Offline ဖြင့်ဝင်ထားသည် အသုံးပြုမရပါ။"
        lan_UsedOthCom = " သည် အခြား computer တွင်အသုံးပြုနေသည်။"
        lan_PressLogin = "အချက်များဖြည့်ပြီး Login ကိုနိပ်ပါ"
        lan_CloudToLocal = "Cloud database မှ data များကို local database သို့ ထည့်မည်(synchronizing)"
        lan_OfftoCloud = "Excellent Multi POS (offline) data များကို mPOS cloud database သို့ ပြောင်းမည်။"

        cbo_CashAc = Me.cboCashAccount
        cbo_Store = Me.cboStore
        pnlLogInSuccess = Me.Panel2

        RemoveHandler cbo_CashAc.TextChanged, AddressOf cboCounter_TextChanged
        RemoveHandler cbo_Store.TextChanged, AddressOf cboStore_DropDownClosed
        AddHandler cbo_CashAc.TextChanged, AddressOf cboCounter_TextChanged
        AddHandler cbo_Store.TextChanged, AddressOf cboStore_DropDownClosed

        lblShopName.Text = x_ShpName
        lblOther.Text = x_Shpinfo
        lblAcNo.Text = RegAcNo

        With cbo_Store
            .DataSource = Nothing
            .DisplayMember = "Store"
            .ValueMember = "Store"
            .DataSource = Store_Table
        End With

        'lblExpAmt.Text = Tp(LoginBalance)
        'If LoginBalance < 1000 Then
        '    lblExpAmt.ForeColor = Color.Red
        'Else
        '    lblExpAmt.ForeColor = Color.FromArgb(255, 102, 0)
        'End If

        If LoginStore = "" Or LoginCashAccount = "" Then
            pnlLogInSuccess.Visible = False
            Button3.Visible = True
            cboCashAccount.Enabled = True
            cboStore.Enabled = True
        Else
            cboStore.Text = LoginStore
            cbo_CashAc.Text = LoginCashAccount
            If LoginCashAccountId <= 0 Then
                LoginCashAccountId = Get_LoginCashAccountId_Local(LoginStore, LoginCashAccount)
            End If

            Button3.Visible = False
            pnlLogInSuccess.BackgroundImage = My.Resources.succcess
            pnlLogInSuccess.Enabled = False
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

    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        OfflineSaleOnline()
    End Sub
    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        'FrmDeshboard.lblNet.Text = ""
        Me.Cursor = Cursors.Arrow
    End Sub
    Private Async Function Prv_ClosingAmt() As Task(Of DataTable)
        If Intr_Condi = True Then
            Dim dt As DataTable = Await Api_DtTable(HttpPrefix & "/api/Shop/sp_getLoginAllCashAccountAmount/" & DbName & "/" & RegKey)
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
            da1 = New SQLiteDataAdapter("SELECT CashAccount,Store,Cash,Bank,IFNULL(PaymentAccountId,0) PaymentAccountId FROM TblCashAccount", con_off)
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
        If cboStore.Text = "" Then
            MsgBox(lan_FillDetails)
            Exit Sub
        End If
        If cboCashAccount.Text = "" Then
            MsgBox("Select cash account!")
            Exit Sub
        End If
        If Intr_Condi = True Then
            OnlineCLoginNotOpening()
            'OnlineCLogin()
        Else
            OfflineCLogin()
        End If

    End Sub

    Private Sub btnOption_Click(sender As Object, e As EventArgs) Handles btnOption.Click
        Dim frm As New FrmAiChatBot()
        frm.Show()
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        If Banner_Link <> "" Then NavigateWebURL(Banner_Link, l_Browser)
    End Sub

    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click
        FrmFeedback.ShowDialog()
    End Sub

    Private Sub OnlineCLoginNotOpening()
        isStockAdjFinish = False
        Dim SrvDate As String = ""
        Dim CAmt As Double = ChangeNumber(txtOpAmt.Text)
        Dim BAmt As Double = ChangeNumber(txtOpAmtB.Text)
        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("Store") = cboStore.Text
        jsonObject("CashAccount") = cbo_CashAc.Text
        Dim jsonToSend As String = jsonObject.ToString()
        Dim dt As DataTable
        Try
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Shop/sp_ShopData_2", jsonToSend)
            Me.Cursor = Cursors.Arrow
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

                    'The Shop login now resolves one stable V2 CASH account identity on the server.
                    Dim loginCashV2Rows() As DataRow = dt.Select("gKey = 'LOGIN_CASH_ACCOUNT_V2'")
                    If loginCashV2Rows.Length <> 1 Then
                        MsgBox("Login Cash Account V2 mapping မရရှိပါ။ SQL 024 ကို Run ပြီး Cash Account sync ကိုစစ်ပါ။")
                        Exit Sub
                    End If
                    Dim resolvedCashAccountId As Integer = CInt(ChangeNumber(loginCashV2Rows(0)("Columns1").ToString()))
                    Dim resolvedCashAccountName As String = loginCashV2Rows(0)("Columns2").ToString().Trim()
                    Dim resolvedCashStore As String = loginCashV2Rows(0)("Columns3").ToString().Trim()
                    If resolvedCashAccountId <= 0 OrElse
                       Not String.Equals(resolvedCashAccountName, cbo_CashAc.Text.Trim(), StringComparison.OrdinalIgnoreCase) OrElse
                       Not String.Equals(resolvedCashStore, cboStore.Text.Trim(), StringComparison.OrdinalIgnoreCase) Then
                        MsgBox("ရွေးထားသော Cash Account ကို V2 Payment Account ဖြင့် resolve မလုပ်နိုင်ပါ။ Cash Account setup ကိုစစ်ပါ။")
                        Exit Sub
                    End If
                    LoginCashAccountId = resolvedCashAccountId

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
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("Shop Login မအောင်မြင်ပါ။ " & ex.Message)
            LoginCashAccountId = 0
            Exit Sub
        End Try

        If LoginCashAccountId <= 0 Then
            MsgBox("Login Cash Account V2 ID မရရှိသဖြင့် Login မလုပ်နိုင်ပါ။ Cash Account sync ကိုစစ်ပါ။")
            Exit Sub
        End If

        FrmDeshboard.lblExRate.Text = CStr(Currency_Rate) & " Ks"

        'With FrmCPwd
        LoginDate = SrvDate
        LoginStore = cboStore.Text
        LoginCashAccount = cbo_CashAc.Text
        If LoginCashAccountId <= 0 Then
            LoginCashAccountId = Get_LoginCashAccountId_Local(LoginStore, LoginCashAccount)
        End If
        '.ShowDialog()
        'If .loginStd = True Then
        For i As Integer = Store_TableForTransfer.Rows.Count - 1 To 0 Step -1
            If Store_TableForTransfer.Rows(i)("Store").ToString() = LoginStore Then
                Store_TableForTransfer.Rows.RemoveAt(i)
            End If
        Next
        If SqlCopyRun = False And Intr_Condi = True Then
            If System.IO.File.Exists(Application.StartupPath & "\Cloud_Sqlite_DefineStore.exe") Then
                Process.Start(Application.StartupPath & "\Cloud_Sqlite_DefineStore.exe", LoginStore & "£" & sf_SrvPwd & "£" & Item_row_limit)
                FrmDeshboard.dwn_DefineStore = 1
            Else
                MsgBox("File မစုံပါ။ Excellent နှင့်ဆက်သွယ်ပါ။")
                End
            End If
            SqlCopyRun = True
        End If
        'From Login
        RaiseEvent LoginSuccess(cboStore.Text, cboCashAccount.Text)
        Button3.Visible = False
        pnlLogInSuccess.BackgroundImage = My.Resources.succcess ' img_LoginFinish
        pnlLogInSuccess.Visible = True
        cboCashAccount.Enabled = False
        cboStore.Enabled = False
        Dim Chk As Integer = GetString_to_ID_off("Select  AID From TblOffSale Where VrNo IS NOT NULL  LIMIT 1")
        If Chk > 0 Then
            If BackgroundWorker1.IsBusy = False Then BackgroundWorker1.RunWorkerAsync()
        End If

        'End If
        '@@@@@@@@@@@@@@@@@
        'End With
    End Sub

    Private Sub OfflineCLogin()
        'Dim OAmt As Double = ChangeNumber(txtOpAmt.Text)
        'Dim St_Sql As String = "Select StoreDate,IFNULL(StartVrNo,'') As StartVrNo From TblStore where  Store = '" & cboStore.Text & "' LIMIT 1"
        'Dim ds As New DataSet
        'Dim da As SQLiteDataAdapter
        'da = New SQLiteDataAdapter(St_Sql, con_off)
        'da.Fill(ds, "E")
        Dim dt As DataTable = GetShopDataSQLite(cboStore.Text, cbo_CashAc.Text)
        If dt.Rows.Count > 0 Then
            'With FrmCPwd
            LoginDate = Today.ToString("yyyy-MM-dd")
            LoginStVrNo = dt.Rows(0).Item("Columns2").ToString
            LoginStore = cboStore.Text
            LoginCashAccount = cbo_CashAc.Text
            LoginCashAccountId = Get_LoginCashAccountId_Local(LoginStore, LoginCashAccount)
            If LoginCashAccountId <= 0 Then
                LoginStore = ""
                LoginCashAccount = ""
                MsgBox("Offline Login အတွက် Cash Account V2 ID မရှိသေးပါ။ Internet ရှိချိန် Cash Account sync ပြီး Login တစ်ကြိမ်လုပ်ပါ။")
                Exit Sub
            End If
            pnlLogInSuccess.BackgroundImage = My.Resources.succcess
            pnlLogInSuccess.Visible = True
            Button3.Visible = False
            btnStarting.Visible = False
            cboCashAccount.Enabled = False
            cboStore.Enabled = False
            'Cash Account

            Dim filteredRows() As DataRow = dt.Select("gKey = 'CASH_ACCOUNT'")
            ''--- အသစ်အနေနဲ့ DataTable ပြန်ယူမယ် ---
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
            ''End Cash Account

        Else
            MsgBox("Empty store!")
        End If
    End Sub
    Public Function GetShopDataSQLite(store As String, cashAccount As String) As DataTable
        Dim dt As New DataTable()
        Dim sql As String = "DROP TABLE IF EXISTS temp.CashBookSummary;
CREATE TEMP TABLE CashBookSummary(
    AID INTEGER PRIMARY KEY AUTOINCREMENT,
    gKey TEXT,
    Columns1 TEXT,
    Columns2 TEXT,
    Columns3 TEXT,
    Columns4 TEXT);

INSERT INTO CashBookSummary (gKey, Columns1, Columns2, Columns3, Columns4)
SELECT 'OnlineCLoginNotOpening',
       IFNULL(StoreDate, ''),
       IFNULL(StartNum, 0),
       date('now', 'localtime'),  0
FROM TblStore
WHERE  Store = @Store LIMIT 1;

INSERT INTO CashBookSummary (gKey, Columns1, Columns2, Columns3, Columns4)
SELECT 'OnlineCLoginNotOpening','Nothing','0',    date('now', 'localtime'),0       
FROM TblStore WHERE  Store = @Store
  AND NOT EXISTS(
      SELECT 1 FROM TblStore
      WHERE  Store = @Store ) LIMIT 1;

INSERT INTO CashBookSummary (gKey, Columns1, Columns2, Columns3, Columns4)
SELECT 'TblCurrency',  IFNULL(Amt, 0) , IFNULL(AID, 0) , '', ''
FROM TblCurrency ORDER BY AID DESC LIMIT 1;

INSERT INTO CashBookSummary (gKey, Columns1, Columns2, Columns3, Columns4)
VALUES ('CASH_ACCOUNT', 'CASH',0,'', '');

INSERT INTO CashBookSummary (gKey, Columns1, Columns2, Columns3, Columns4)
SELECT 'CASH_ACCOUNT', Account, 0,'',''        FROM TblCA_Account ;

SELECT * FROM CashBookSummary ORDER BY AID;"

        Using con As New SQLiteConnection(SqLiteconnString)
            con.Open()
            Using cmd As New SQLiteCommand(sql, con)
                cmd.Parameters.AddWithValue("@Store", store)
                cmd.Parameters.AddWithValue("@CashAccount", cashAccount)
                Using da As New SQLiteDataAdapter(cmd)
                    da.Fill(dt)
                End Using
            End Using
        End Using

        Return dt
    End Function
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

    Private Async Sub UCShop_Load(sender As Object, e As EventArgs) Handles Me.Load
        Ctr_Closing = Await Prv_ClosingAmt()
        lblRegPhNo.Text = Ln_PhNo
    End Sub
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
                    If .Item("CashAccount").ToString = cbo_CashAc.Text Then
                        If Intr_Condi = True Then
                            txtOpAmt.Text = Tp(.Item("Cash"))
                            If .Item("CashAccount").ToString = "Owner Account" Then
                                txtOpAmtB.Visible = True
                                Label3.Visible = True
                            Else
                                txtOpAmtB.Visible = False
                                Label3.Visible = False
                            End If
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

    Private Sub Button3_Click_1(sender As Object, e As EventArgs)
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
    Private Sub cboStore_DropDownClosed(sender As Object, e As EventArgs) 'Handles cboStore.DropDownClosed
        If cbo_Store.Text <> "" Then
            cbo_CashAc.DataSource = Get_CashAccountDataTable_Filter(cbo_Store.Text, lblAcNo.Text)
            cbo_CashAc.DisplayMember = "CashAccount"
            cbo_CashAc.ValueMember = "PaymentAccountId"
        Else
            cbo_CashAc.DataSource = Nothing
        End If
    End Sub

End Class

'Imports System.IO
'Imports System.Data.SQLite
'Imports System.ComponentModel
'Imports System.Threading
'Imports Newtonsoft.Json.Linq

'Public Class UCShop
'    Public Shared U As UCShop
'    Dim UC_ShopOut As UCShopOut = New UCShopOut
'    Public Shared cbo_CashAc, cbo_Store As ComboBox
'    Public Shared Ctr_Closing As DataTable = New DataTable()
'    Public Shared pnlLogInSuccess As Panel

'    Dim lan_FillDetails, lan_NotPrtAdmin, lan_InvOffUsed, lan_UsedOthCom, lan_PressLogin, lan_CloudToLocal, lan_OfftoCloud, LnUShop_Std_off, LnUShop_Std_on As String
'    Declare Auto Function FindWindow Lib "User32.dll" (ByVal lpClassName As String, ByVal lpWindowName As String) As IntPtr
'    Declare Auto Function SetForegroundWindow Lib "User32.dll" (ByVal Hwnd As IntPtr) As Long
'    Declare Auto Function FindWindowEx Lib "User32.dll" (ByVal hwndParent As IntPtr, ByVal hwndChildAfter As IntPtr, ByVal lpszClass As String, ByVal lpszWindow As String) As IntPtr
'    Declare Auto Function SetWindowPos Lib "User32.dll" (ByVal hWnd As Long, ByVal hWndInsertAfter As Long, ByVal X As Long, ByVal Y As Long, ByVal cx As Long, ByVal cy As Long, ByVal wFlags As Long)
'    Const HWND_TOPMOST = -1
'    Const HWND_NOTOPMOST = -2
'    Const SWP_NOSIZE = &H1
'    Const SWP_NOMOVE = &H2
'    Const SWP_NOACTIVATE = &H10
'    Const SWP_SHOWWINDOW = &H40
'    Declare Auto Function ShowWindow Lib "User32.dll" (handle As IntPtr, nCmdShow As Integer) As Boolean
'    Declare Auto Function IsIconic Lib "User32.dll" (handle As IntPtr) As Boolean

'    Public Event LoginSuccess(storeName As String, cashAccount As String)


'    Private Sub StartOrShowProcess(ByVal strProcessName As String)
'        Try
'            Dim handle As IntPtr
'            Dim proc As Process() = Process.GetProcessesByName(strProcessName)
'            If proc.Count > 0 Then
'                For Each procP As Process In proc
'                    handle = procP.MainWindowHandle
'                    ' Do we have handle and minimized or not minimized?
'                    If handle <> 0 Then
'                        ShowWindow(handle, 9)
'                        SetForegroundWindow(handle)
'                    End If

'                Next
'            Else 'Not running or started...
'                Process.Start(Application.StartupPath & "\LiveChatClient\Live Chat - Client.exe", RegAcNo)
'            End If

'        Catch ex As Exception
'            'Handle your error...
'        End Try
'    End Sub
'    Public Sub loadIni()

'        btnStarting.Visible = False
'        lblShopDate.Text = RegisterShopName
'        LnUShop_Std_off = "အသုံးပြုသူ ဝင်ရောက်ထားခြင်းမရှိပါ"
'        LnUShop_Std_on = "အသုံးပြုသူ ဝင်ရောက်ပြီးဖြစ်ပါသည်။"
'        lan_FillDetails = "အချက်အလက်ပြည့်စုံစွာထည့်ပါ"
'        lan_NotPrtAdmin = "အသုံးပြုသူအမည်၊ Admin ဖြင့်အသုံးပြုမရပါ။"
'        lan_InvOffUsed = "Offline ဖြင့်ဝင်ထားသည် အသုံးပြုမရပါ။"
'        lan_UsedOthCom = " သည် အခြား computer တွင်အသုံးပြုနေသည်။"
'        lan_PressLogin = "အချက်များဖြည့်ပြီး Login ကိုနိပ်ပါ"
'        lan_CloudToLocal = "Cloud database မှ data များကို local database သို့ ထည့်မည်(synchronizing)"
'        lan_OfftoCloud = "Excellent Multi POS (offline) data များကို mPOS cloud database သို့ ပြောင်းမည်။"

'        cbo_CashAc = Me.cboCashAccount
'        cbo_Store = Me.cboStore
'        pnlLogInSuccess = Me.Panel2

'        RemoveHandler cbo_CashAc.TextChanged, AddressOf cboCounter_TextChanged
'        RemoveHandler cbo_Store.TextChanged, AddressOf cboStore_DropDownClosed
'        AddHandler cbo_CashAc.TextChanged, AddressOf cboCounter_TextChanged
'        AddHandler cbo_Store.TextChanged, AddressOf cboStore_DropDownClosed

'        lblShopName.Text = x_ShpName
'        lblOther.Text = x_Shpinfo
'        lblAcNo.Text = RegAcNo

'        With cbo_Store
'            .DataSource = Nothing
'            .DisplayMember = "Store"
'            .ValueMember = "Store"
'            .DataSource = Store_Table
'        End With

'        'lblExpAmt.Text = Tp(LoginBalance)
'        'If LoginBalance < 1000 Then
'        '    lblExpAmt.ForeColor = Color.Red
'        'Else
'        '    lblExpAmt.ForeColor = Color.FromArgb(255, 102, 0)
'        'End If

'        If LoginStore = "" Or LoginCashAccount = "" Then
'            pnlLogInSuccess.Visible = False
'            Button3.Visible = True
'            cboCashAccount.Enabled = True
'            cboStore.Enabled = True
'        Else
'            cboStore.Text = LoginStore
'            cbo_CashAc.Text = LoginCashAccount

'            Button3.Visible = False
'            pnlLogInSuccess.BackgroundImage = My.Resources.succcess
'            pnlLogInSuccess.Enabled = False
'            cboCashAccount.Enabled = False
'            cboStore.Enabled = False
'        End If

'    End Sub
'    Public Sub New()
'        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
'            'Throw New Exception("UCRegisterItem must be created on STA thread")
'            Exit Sub
'        End If
'        InitializeComponent()
'        U = Me
'    End Sub

'    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
'        OfflineSaleOnline()
'    End Sub
'    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
'        'FrmDeshboard.lblNet.Text = ""
'        Me.Cursor = Cursors.Arrow
'    End Sub
'    Private Async Function Prv_ClosingAmt() As Task(Of DataTable)
'        If Intr_Condi = True Then
'            Dim dt As DataTable = Await Api_DtTable(HttpPrefix &  "/api/Shop/sp_getLoginAllCashAccountAmount/" & DbName & "/" & RegKey)
'            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
'                FillCopy_SqLite_Dt("Delete From TblCashAccount", "TblCashAccount", dt)
'                Return dt
'                '    'TblCashAccount CashAccount,Store,Cash,Bank
'            Else
'                Return Nothing
'            End If
'        Else
'            Dim da1 As SQLiteDataAdapter
'            Dim ds1 As New DataSet
'            da1 = New SQLiteDataAdapter("SELECT CashAccount,Store,Cash,Bank FROM TblCashAccount", con_off)
'            da1.Fill(ds1, "F")
'            If ds1.Tables("F").Rows().Count > 0 Then
'                Return ds1.Tables("F")
'            Else
'                Return Nothing
'            End If
'        End If
'    End Function
'    Private Sub LoadImg(ByVal pic As PictureBox, ByVal loc_ As String)
'        If File.Exists(loc_) Then
'            Dim fs As System.IO.FileStream
'            fs = New System.IO.FileStream(loc_, IO.FileMode.Open, IO.FileAccess.Read)
'            pic.Image = System.Drawing.Image.FromStream(fs)
'            fs.Close()
'        End If
'    End Sub

'    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button3.Click
'        If cboStore.Text = "" Then
'            MsgBox(lan_FillDetails)
'            Exit Sub
'        End If
'        If cboCashAccount.Text = "" Then
'            MsgBox("Select cash account!")
'            Exit Sub
'        End If
'        If Intr_Condi = True Then
'            OnlineCLoginNotOpening()
'            'OnlineCLogin()
'        Else
'            OfflineCLogin()
'        End If

'    End Sub

'    Private Sub btnOption_Click(sender As Object, e As EventArgs) Handles btnOption.Click
'        Dim frm As New FrmAiChatBot()
'        frm.Show()
'    End Sub

'    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
'        If Banner_Link <> "" Then NavigateWebURL(Banner_Link, l_Browser)
'    End Sub

'    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click
'        FrmFeedback.ShowDialog()
'    End Sub

'    Private Sub OnlineCLoginNotOpening()
'        isStockAdjFinish = False
'        Dim SrvDate As String = ""
'        Dim CAmt As Double = ChangeNumber(txtOpAmt.Text)
'        Dim BAmt As Double = ChangeNumber(txtOpAmtB.Text)
'        Dim jsonObject As New JObject()
'        jsonObject("RegKey") = RegKey
'        jsonObject("Store") = cboStore.Text
'        jsonObject("CashAccount") = cbo_CashAc.Text
'        Dim jsonToSend As String = jsonObject.ToString()
'        Dim dt As DataTable
'        Try
'            Me.Cursor = Cursors.WaitCursor
'            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Shop/sp_ShopData_2", jsonToSend)
'            Me.Cursor = Cursors.Arrow
'            If api.Success Then
'                dt = api.Table
'            Else
'                MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
'                Exit Sub
'            End If
'            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
'                '(gKey,Columns1,Columns2,Columns3,Columns4)
'                Dim OnlineCLoginNotOpening As String = ""
'                Dim rows() As DataRow = dt.Select("gKey = 'OnlineCLoginNotOpening'")
'                If rows.Length > 0 Then
'                    OnlineCLoginNotOpening = rows(0)("gKey").ToString()
'                    Dim Adjday_ As Integer = ChangeNumber(rows(0)("Columns4").ToString()) 'dt.Rows(0).Item("AdjDay")
'                    Dim curDay As Integer = Today.Day
'                    If (Adjday_ = curDay) Then isStockAdjFinish = True
'                    LoginStVrNo = ChangeNumber(rows(0)("Columns2").ToString) + 1 ' ChangeNumber(dt.Rows(0).Item("StartVrNo").ToString) + 1
'                    SrvDate = rows(0)("Columns3").ToString() 'dt.Rows(0).Item("FormattedDateTime").ToString
'                    'အခြား data များ ယူရန်
'                    '#Currency
'                    Dim rowC() As DataRow = dt.Select("gKey = 'TblCurrency'")
'                    If rowC.Length > 0 Then
'                        'If Std_Currency <> "" Then
'                        Currency_Rate = ChangeNumber(rowC(0)("Columns1").ToString)
'                        Currency_AID = ChangeNumber(rowC(0)("Columns2").ToString)
'                        'End If
'                    End If
'                    '#CASH_ACCOUNT
'                    '--- မူလ DataTable (dt) ထဲကနေ filter လုပ်မယ် ---
'                    Dim filteredRows() As DataRow = dt.Select("gKey = 'CASH_ACCOUNT'")
'                    '--- အသစ်အနေနဲ့ DataTable ပြန်ယူမယ် ---
'                    'AID,Account,Amt
'                    CashAccount_Table = Nothing
'                    If filteredRows.Length > 0 Then
'                        Dim tmpDt As New DataTable
'                        tmpDt.Columns.AddRange(New DataColumn() {
'                              New DataColumn("AID", GetType(Integer)),
'                              New DataColumn("Account", GetType(String)),
'                              New DataColumn("Amt", GetType(Double))
'                               })

'                        For Each k As DataRow In filteredRows
'                            Dim z As DataRow = tmpDt.NewRow
'                            z("AID") = k("AID")
'                            z("Account") = k("Columns1").ToString()
'                            z("Amt") = ChangeNumber(k("Columns2").ToString())
'                            tmpDt.Rows.InsertAt(z, 0)
'                        Next
'                        tmpDt.DefaultView.Sort = "AID ASC"
'                        CashAccount_Table = tmpDt.DefaultView.ToTable()
'                        'CashAccount_Table = tmpDt.Select("Order By AID")
'                    End If
'                    'End
'                Else
'                    MsgBox("Server နှင့် ချိတ်ဆက်မှုမရပါ, Check your internet connection!")
'                    Exit Sub
'                End If
'            Else
'                MsgBox("Server နှင့် ချိတ်ဆက်မှုမရပါ, Check your internet connection!")
'                Exit Sub
'            End If
'        Catch ex As Exception
'            Me.Cursor = Cursors.Arrow
'        End Try

'        FrmDeshboard.lblExRate.Text = CStr(Currency_Rate) & " Ks"

'        'With FrmCPwd
'        LoginDate = SrvDate
'        LoginStore = cboStore.Text
'        LoginCashAccount = cbo_CashAc.Text
'        '.ShowDialog()
'        'If .loginStd = True Then
'        For i As Integer = Store_TableForTransfer.Rows.Count - 1 To 0 Step -1
'            If Store_TableForTransfer.Rows(i)("Store").ToString() = LoginStore Then
'                Store_TableForTransfer.Rows.RemoveAt(i)
'            End If
'        Next
'        If SqlCopyRun = False And Intr_Condi = True Then
'            If System.IO.File.Exists(Application.StartupPath & "\Cloud_Sqlite_DefineStore.exe") Then
'                Process.Start(Application.StartupPath & "\Cloud_Sqlite_DefineStore.exe", LoginStore & "£" & sf_SrvPwd & "£" & Item_row_limit)
'                FrmDeshboard.dwn_DefineStore = 1
'            Else
'                MsgBox("File မစုံပါ။ Excellent နှင့်ဆက်သွယ်ပါ။")
'                End
'            End If
'            SqlCopyRun = True
'        End If
'        'From Login
'        RaiseEvent LoginSuccess(cboStore.Text, cboCashAccount.Text)
'        Button3.Visible = False
'        pnlLogInSuccess.BackgroundImage = My.Resources.succcess ' img_LoginFinish
'        pnlLogInSuccess.Visible = True
'        cboCashAccount.Enabled = False
'        cboStore.Enabled = False
'        Dim Chk As Integer = GetString_to_ID_off("Select  AID From TblOffSale Where VrNo IS NOT NULL  LIMIT 1")
'        If Chk > 0 Then
'            If BackgroundWorker1.IsBusy = False Then BackgroundWorker1.RunWorkerAsync()
'        End If

'        'End If
'        '@@@@@@@@@@@@@@@@@
'        'End With
'    End Sub

'    Private Sub OfflineCLogin()
'        'Dim OAmt As Double = ChangeNumber(txtOpAmt.Text)
'        'Dim St_Sql As String = "Select StoreDate,IFNULL(StartVrNo,'') As StartVrNo From TblStore where  Store = '" & cboStore.Text & "' LIMIT 1"
'        'Dim ds As New DataSet
'        'Dim da As SQLiteDataAdapter
'        'da = New SQLiteDataAdapter(St_Sql, con_off)
'        'da.Fill(ds, "E")
'        Dim dt As DataTable = GetShopDataSQLite(cboStore.Text, cbo_CashAc.Text)
'        If dt.Rows.Count > 0 Then
'            'With FrmCPwd
'            LoginDate = Today.ToString("yyyy-MM-dd")
'            LoginStVrNo = dt.Rows(0).Item("Columns2").ToString
'            LoginStore = cboStore.Text
'            LoginCashAccount = cbo_CashAc.Text
'            pnlLogInSuccess.BackgroundImage = My.Resources.succcess
'            pnlLogInSuccess.Visible = True
'            Button3.Visible = False
'            btnStarting.Visible = False
'            cboCashAccount.Enabled = False
'            cboStore.Enabled = False
'            'Cash Account

'            Dim filteredRows() As DataRow = dt.Select("gKey = 'CASH_ACCOUNT'")
'            ''--- အသစ်အနေနဲ့ DataTable ပြန်ယူမယ် ---
'            CashAccount_Table = Nothing
'            If filteredRows.Length > 0 Then
'                Dim tmpDt As New DataTable
'                tmpDt.Columns.AddRange(New DataColumn() {
'                      New DataColumn("AID", GetType(Integer)),
'                      New DataColumn("Account", GetType(String)),
'                      New DataColumn("Amt", GetType(Double))
'                       })

'                For Each k As DataRow In filteredRows
'                    Dim z As DataRow = tmpDt.NewRow
'                    z("AID") = k("AID")
'                    z("Account") = k("Columns1").ToString()
'                    z("Amt") = ChangeNumber(k("Columns2").ToString())
'                    tmpDt.Rows.InsertAt(z, 0)
'                Next
'                tmpDt.DefaultView.Sort = "AID ASC"
'                CashAccount_Table = tmpDt.DefaultView.ToTable()
'                'CashAccount_Table = tmpDt.Select("Order By AID")
'            End If
'            ''End Cash Account

'        Else
'            MsgBox("Empty store!")
'        End If
'    End Sub
'    Public Function GetShopDataSQLite(store As String, cashAccount As String) As DataTable
'        Dim dt As New DataTable()
'        Dim sql As String = "DROP TABLE IF EXISTS temp.CashBookSummary;
'CREATE TEMP TABLE CashBookSummary(
'    AID INTEGER PRIMARY KEY AUTOINCREMENT,
'    gKey TEXT,
'    Columns1 TEXT,
'    Columns2 TEXT,
'    Columns3 TEXT,
'    Columns4 TEXT);

'INSERT INTO CashBookSummary (gKey, Columns1, Columns2, Columns3, Columns4)
'SELECT 'OnlineCLoginNotOpening',
'       IFNULL(StoreDate, ''),
'       IFNULL(StartNum, 0),
'       date('now', 'localtime'),  0
'FROM TblStore
'WHERE  Store = @Store LIMIT 1;

'INSERT INTO CashBookSummary (gKey, Columns1, Columns2, Columns3, Columns4)
'SELECT 'OnlineCLoginNotOpening','Nothing','0',    date('now', 'localtime'),0       
'FROM TblStore WHERE  Store = @Store
'  AND NOT EXISTS(
'      SELECT 1 FROM TblStore
'      WHERE  Store = @Store ) LIMIT 1;

'INSERT INTO CashBookSummary (gKey, Columns1, Columns2, Columns3, Columns4)
'SELECT 'TblCurrency',  IFNULL(Amt, 0) , IFNULL(AID, 0) , '', ''
'FROM TblCurrency ORDER BY AID DESC LIMIT 1;

'INSERT INTO CashBookSummary (gKey, Columns1, Columns2, Columns3, Columns4)
'VALUES ('CASH_ACCOUNT', 'CASH',0,'', '');

'INSERT INTO CashBookSummary (gKey, Columns1, Columns2, Columns3, Columns4)
'SELECT 'CASH_ACCOUNT', Account, 0,'',''        FROM TblCA_Account ;

'SELECT * FROM CashBookSummary ORDER BY AID;"

'        Using con As New SQLiteConnection(SqLiteconnString)
'            con.Open()
'            Using cmd As New SQLiteCommand(sql, con)
'                cmd.Parameters.AddWithValue("@Store", store)
'                cmd.Parameters.AddWithValue("@CashAccount", cashAccount)
'                Using da As New SQLiteDataAdapter(cmd)
'                    da.Fill(dt)
'                End Using
'            End Using
'        End Using

'        Return dt
'    End Function
'    Private Sub btnChat_Click(sender As Object, e As EventArgs)
'        If Intr_Condi = False Then
'            MsgBox(lan_InvOffUsed)
'            Exit Sub
'        End If
'        'If ChkLoginUserStd() <> "" Then
'        '    MsgBox(RegAcNo & lan_UsedOthCom)
'        '    Exit Sub
'        'End If

'        If LoginStore = "" Then
'            MessageBox.Show(lan_PressLogin, "Must Do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
'            Exit Sub
'            End
'        End If
'        FrmLiveChatClient.ShowDialog()
'    End Sub

'    Private Async Sub UCShop_Load(sender As Object, e As EventArgs) Handles Me.Load
'        Ctr_Closing = Await Prv_ClosingAmt()
'        lblRegPhNo.Text = Ln_PhNo
'    End Sub
'    Private Sub btnStarting_Click(sender As Object, e As EventArgs) Handles btnStarting.Click
'        'With FrmStartAppUsing
'        '    .ShowDialog()
'        '    If .Success = 1 Then
'        '        MsgBox("လုပ်ငန်းစတင်လည်ပါတ်မည့်ရက် သတ်မှတ်ပြီးပါပြီ။")
'        '        btnStarting.Visible = False
'        '        isAppInRealWorkflow = True
'        '    Else
'        '        MsgBox("error: Excellent နှင့်ဆက်သွယ်ပါ။")
'        '    End If
'        'End With

'    End Sub

'    Private Sub cboCounter_TextChanged(sender As Object, e As EventArgs) 'Handles cboCounter.TextChanged
'        If Ctr_Closing Is Nothing = False Then
'            For i As Integer = 0 To Ctr_Closing.Rows.Count - 1
'                With Ctr_Closing.Rows(i)
'                    If .Item("CashAccount").ToString = cbo_CashAc.Text Then
'                        If Intr_Condi = True Then
'                            txtOpAmt.Text = Tp(.Item("Cash"))
'                            If .Item("CashAccount").ToString = "Owner Account" Then
'                                txtOpAmtB.Visible = True
'                                Label3.Visible = True
'                            Else
'                                txtOpAmtB.Visible = False
'                                Label3.Visible = False
'                            End If
'                            txtOpAmtB.Text = Tp(.Item("Bank"))
'                        Else
'                            txtOpAmt.Text = "Offline"
'                            txtOpAmtB.Text = "Offline"
'                        End If
'                    End If
'                End With
'            Next
'        End If

'    End Sub

'    Private Sub Button3_Click_1(sender As Object, e As EventArgs)
'        If Intr_Condi = False Then
'            MsgBox(lan_InvOffUsed)
'            Exit Sub
'        End If
'        'Dim ChkInt As String = ChkLoginUserStd()
'        'If ChkInt <> "" Then
'        '    MsgBox(ChkInt)
'        '    End
'        'End If
'        If LoginStore = "" Then
'            MessageBox.Show(lan_PressLogin, "Must do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
'            Exit Sub
'            End
'        End If
'        Dim path_ As String = Application.StartupPath & "\LiveChatClient\Live Chat - Client.exe"
'        If File.Exists(path_) Then
'            StartOrShowProcess("Live Chat - Client")
'        Else
'            MsgBox("Live Chat ကို အသုံးပြု၍ မရနိုင်ပါ။")
'        End If
'        'StartOrShowProcess("Live Chat - Client")
'    End Sub
'    Private Sub cboStore_DropDownClosed(sender As Object, e As EventArgs) 'Handles cboStore.DropDownClosed
'        If cbo_Store.Text <> "" Then
'            cbo_CashAc.DataSource = Get_CashAccountDataTable_Filter(cbo_Store.Text, lblAcNo.Text)
'            cbo_CashAc.DisplayMember = "CashAccount"
'        Else
'            cbo_CashAc.DataSource = Nothing
'        End If
'    End Sub

'End Class
