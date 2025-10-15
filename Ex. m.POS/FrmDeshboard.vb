Imports System.IO
Imports Newtonsoft.Json.Linq

Public Class FrmDeshboard
    Dim UC_ItemRegister As UCItemRegister = New UCItemRegister
    Dim UC_ItemOut As UCItemOut = New UCItemOut
    Dim UC_Purchase As UC_P2 = New UC_P2
    Dim UC_PurchaseOut As UC_POut2 = New UC_POut2
    Dim UC_Sale As UCSale = New UCSale
    Dim UC_SaleOut As UCSaleOut = New UCSaleOut
    Dim UC_SettingOut As UCSettingOutLine = New UCSettingOutLine
    Dim UC_SetAdding As UCSet_Shop = New UCSet_Shop
    Dim UC_ReportOut As UCReportOut = New UCReportOut
    Dim UC_ReportAccount As UCReportAccount = New UCReportAccount
    Dim UC_AccountingOut As UCAccountOut = New UCAccountOut
    Dim UC_Shop As UCShop = New UCShop
    Dim UC_ShopOut As UCShopOut = New UCShopOut
    Dim UC_SPrinter As UCSet_Printer = New UCSet_Printer
    Dim UC_Bonus As UCBonus = New UCBonus
    Dim UC_CashBook As UCCashBook = New UCCashBook

    Public dwn_DefineStore As Integer
    Public chkDownTimer_2 As Timer
    Dim chk_Down As Boolean
    Public Sub UCFormPanel(ByVal v1 As Object, ByVal pnl As Panel)
        If pnl.Controls.Count > 0 Then
            pnl.Controls.RemoveAt(0)
        End If
        pnl.Controls.Clear()
        Dim UC As UserControl = TryCast(v1, UserControl)
        UC.Dock = DockStyle.Fill
        UC.AutoSize = True

        pnl.Controls.Add(UC)
        UC.Show()
    End Sub
    Public Function Ctrl_Check(ByVal pnl As Panel, ByVal pnlName As String) As Boolean
        If pnl.Controls.Count > 0 Then
            If pnl.Controls(0).Name = pnlName Then
                Return True
            Else
                Return False
            End If
        Else
            Return False
        End If
    End Function
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btnPurchase.Click
        If LoginStore = "" Then
            MessageBox.Show("အသုံးပြုရန်အတွက် (ဆိုင်) တွင်အချက်အလက်များဖြည့်သွင်းပြီး Save ကိုနိပ်ပါ", "Must do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If SrvLogin = False Then
            If Intr_Condi = False Then
                MsgBox("Offline ဖြင့်ဝင်ထားသည် အသုံးပြုမရပါ။")
                Exit Sub
            End If
            'If IsConnectedToInternet() = False Then
            '    Dim result As DialogResult = MessageBox.Show("internet connection မရှိပါ/ ပြန်လည်ချိတ်ဆက်ပါ။ Logout လုပ်ပြီး Oflline အရောင်းသုံးမည် Press(Yes), Internet ရသည်အထိစောင့်နေမည် Press(No)!", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            '    Select Case result
            '        Case DialogResult.Yes
            '            Intr_Condi = False
            '            UC_ShopClose.Close_ShopFunction()
            '        Case DialogResult.No
            '            Exit Sub
            '    End Select
            'End If
            Dim ChkInt As String = ChkLoginUserStd()
            If ChkInt <> "" Then
                If ChkInt = "Internet connection မရပါ။" Then
                    MsgBox(ChkInt)
                    Exit Sub
                Else
                    MsgBox(ChkInt)
                    End
                End If
            End If
        End If

        If ChkData_Purchase() = False Then Exit Sub
        If ChkData_Sale() = False Then Exit Sub
        SetClr()
        btnPurchase.BackColor = Sl_MainLeft
        'btnPurchase.Image = img_SPurchase
        UCFormPanel(UC_Purchase, Panel_Main)
        UCFormPanel(UC_PurchaseOut, Panel_Out)
        UC_PurchaseOut.OthClick(True)
        UC_Purchase.LoadIni()
        UC_PurchaseOut.InClr()
        UC_PurchaseOut.IniLoad()
        UC_PurchaseOut.btnPurchase.BackgroundImage = Ex.m.POS.My.Resources.sale_select2
        'UC_PurchaseOut.lblPurchase.ForeColor = Sl_Clr
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnSale.Click

        If LoginStore = "" Then
            MessageBox.Show("အသုံးပြုရန်အတွက် (ဆိုင်) တွင်အချက်အလက်များဖြည့်သွင်းပြီး Save ကိုနိပ်ပါ", "Must do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If Intr_Condi = True And SrvLogin = False Then
            'If IsConnectedToInternet() = False Then
            '    Dim result As DialogResult = MessageBox.Show("internet connection မရှိပါ/ ပြန်လည်ချိတ်ဆက်ပါ။ Logout လုပ်ပြီး Oflline အရောင်းသုံးမည် Press(Yes), Internet ရသည်အထိစောင့်နေမည် Press(No)!", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            '    Select Case result
            '        Case DialogResult.Yes
            '            Intr_Condi = False
            '            UC_ShopClose.Close_ShopFunction()
            '        Case DialogResult.No
            '            Exit Sub
            '    End Select
            'End If
            Dim ChkInt As String = ChkLoginUserStd()
            If ChkInt <> "" Then
                If ChkInt = "Internet connection မရပါ။" Then
                    MsgBox(ChkInt)
                    Exit Sub
                Else
                    MsgBox(ChkInt)
                    End
                End If
            End If
        End If

        If ChkData_Purchase() = False Then Exit Sub
        If ChkData_Sale() = False Then Exit Sub
        SetClr()
        btnSale.BackColor = Sl_MainLeft

        UC_SaleOut.InClr()
        UCFormPanel(UC_Sale, Panel_Main)
        UCFormPanel(UC_SaleOut, Panel_Out)

        UC_SaleOut.LoadIni()
        UC_Sale.LoadSaleSetting()

    End Sub
    Public Sub SetClr()
        btnHome.BackColor = N_Clr
        btnBalance.BackColor = N_Clr
        btnInOut.BackColor = N_Clr
        BtnSetting.BackColor = N_Clr
        btnSale.BackColor = N_Clr
        btnPurchase.BackColor = N_Clr
        btnItemReg.BackColor = N_Clr
        btnBonus.BackColor = N_Clr
    End Sub
    Private Function ChkData_Purchase() As Boolean
        Try
            If Intr_Condi = True Then
                If UC_P2.dt_Src.Rows.Count > 0 Then
                    Dim result As DialogResult = MessageBox.Show("အဝယ်တွင် စာရင်းသွင်းရန် Data များရှိနေပါသည်။ ခဏသိမ်းမည် Press(Yes), မသိမ်းပါ (No) , ဒီအတိုင်းရှိနေမည် Cancel!", "Warning", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Exclamation)
                    Select Case result
                        Case DialogResult.Cancel
                            Return False
                        Case DialogResult.Yes
                            Dim CName As String = ""
                            If UC_P2.lbl_CustomerName.Text = "" Then
                                Dim d2 As Integer = MessageBox.Show("ကုန်သွင်းသူအမည် ထည့်မည်။", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                                If d2 = 6 Then
                                    With FrmPurchaseDraftPName
                                        .ShowDialog()
                                        CName = .txtSearch.Text
                                    End With
                                End If
                            Else
                                CName = UC_P2.lbl_CustomerName.Text
                            End If
                            UC_P2.U.SaveDraft(CName)
                            Return True
                        Case DialogResult.No
                            UC_P2.dt_Src.Rows.Clear()
                            UC_P2.Dgv.Rows.Clear()
                            Return True
                        Case Else
                            Return True
                    End Select
                Else
                    Return True
                End If
            Else
                'UCSale.dt_Src.Rows.Clear()
                'UCSale.SDgv.DataSource = Nothing
                Return True
            End If

        Catch ex As Exception

        End Try
    End Function
    Private Function ChkData_Sale() As Boolean
        Try

            If Intr_Condi = True Then
                'For Cutter
                Select Case is_ExpiredUsed
                    Case True
                        If UCSale.dt_Src.Rows.Count > 0 Then
                            Dim result As DialogResult = MessageBox.Show("အရောင်း စာရင်းသွင်းရန် Data များရှိနေပါသည်။ ခဏသိမ်းမည် Press(Yes), မသိမ်းပါ (No) , ဒီအတိုင်းရှိနေမည် Cancel!", "Warning", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Exclamation)
                            Select Case result
                                Case DialogResult.Cancel
                                    Return False
                                Case DialogResult.Yes
                                    Dim CName As String = ""
                                    Dim d2 As Integer = MessageBox.Show("ဖေါက်သည်အမည် ထည့်မည်။", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                                    If d2 = 6 Then
                                        With FrmSaleSdraftCName
                                            .ShowDialog()
                                            CName = .txtSearch.Text
                                        End With
                                    End If
                                    UC_Sale.SaveDraft(CName, 0, ChangeNumber(UC_Sale.CustID))
                                    UCSale.dt_Src.Rows.Clear()
                                    UCSale.SDgv.DataSource = Nothing
                                    Return True
                                Case DialogResult.No
                                    UCSale.dt_Src.Rows.Clear()
                                    UCSale.SDgv.DataSource = Nothing
                                    Return True
                                Case Else
                                    Return True
                            End Select
                        Else
                            'UCSale.dt_Src.Rows.Clear()
                            'UCSale.SDgv.DataSource = Nothing
                            Return True
                        End If
                    Case Else
                        Return True
                End Select
                'For Expire

            Else
                'UCSale.dt_Src.Rows.Clear()
                'UCSale.SDgv.DataSource = Nothing
                Return True
            End If
        Catch ex As Exception

        End Try
    End Function
    Private Async Sub FrmDeshboard_LoadAsync(sender As Object, e As EventArgs) Handles Me.Load
        If IsConnectedToInternet() = True Then
            btnConnection.BackgroundImage = My.Resources.connect ' img_cont
        Else
            btnConnection.BackgroundImage = My.Resources.connect_no ' img_Nocont
        End If

        lblConnection.Visible = False
        Me.Cursor = Cursors.WaitCursor
        lblSfVr.Text = "version " & sf_version

        SetClr()
        GetConfig()
        VrLanCheck()
        ReadXmlPSetUp("PageSetup")
        GetPrinters(FrmSelectVrSetup.cboPrinterName)
        CreateDGV_2(8)
        CreateDGV(8)
        lblNet.Text = ""
        If Intr_Condi = True Then
            If LoginCashAccount = "" Then LoginCashAccount = "Nothing"
            If LoginStore = "" Then LoginStore = "Nothing"
            CashAccount_Table = Api_DtTable("http://" & ApiUrl & "/api/Shop/sp_getCashAccountCashBankAmount/" & DbName & "/" & RegKey & "/" & LoginCashAccount & "/" & LoginStore)

            GetAppSetting()
        Else
            GetAppSetting_Off()
        End If
        AllStoreLoad()

        'PicLogo.BackgroundImage = img_Cloud
        'AddDtRow()
        'If Intr_Condi = True Then
        '    loadNitification()
        'End If
        If Std_Currency <> "" Then
            'Dim c() As String = GetString_to_Double2Val("Select Top(1) Amt,AID From TblCurrency Order by AID DESC")
            Dim c() As String = GetData2valFromApi("http://" & ApiUrl & "/api/Shop/FrmDeshboardCurrency/" & DbName)
            Currency_Rate = c(0) ' GetString_to_ID_off("Select  Amt From TblCurrency Order by AID DESC LIMIT 1")
            Currency_AID = c(1) 'GetString_to_ID_off("Select AID From TblCurrency Order by AID DESC LIMIT 1")
        End If
        Timer1.Start()

        If Intr_Condi = False Then
            btnHalder.Text = "Excellent POS (OFFLINE)"
            btnHalder.ForeColor = Color.Gray
        Else
            btnHalder.Text = "Excellent POS"
            btnHalder.ForeColor = Color.White
        End If


        UC_POut2.U.lblExRate.Text = CStr(Currency_Rate) & " Ks"
        UCSaleOut.U.lblExRate.Text = CStr(Currency_Rate) & " Ks"

        UCFormPanel(UC_Shop, Panel_Main)
        UCFormPanel(UC_ShopOut, Panel_Out)
        UC_Shop.loadIni()
        UC_ShopOut.Ini()
        btnHome.BackColor = Sl_MainLeft

        A4img_vrStd = False
        If File.Exists(Application.StartupPath & "\xData\A4Logo.jpg") Then
            Dim fs As System.IO.FileStream
            fs = New System.IO.FileStream(Application.StartupPath & "\xData\A4Logo.jpg", IO.FileMode.Open, IO.FileAccess.Read)
            A4img_vr = System.Drawing.Image.FromStream(fs)
            A4img_vrStd = True
            fs.Close()
        End If
        '
        A5img_vrStd = False
        If File.Exists(Application.StartupPath & "\xData\A5Logo.jpg") Then
            Dim fs As System.IO.FileStream
            fs = New System.IO.FileStream(Application.StartupPath & "\xData\A5Logo.jpg", IO.FileMode.Open, IO.FileAccess.Read)
            A5img_vr = System.Drawing.Image.FromStream(fs)
            A5img_vrStd = True
            fs.Close()
        End If

        btnSale.BackColor = Color.FromArgb(102, 102, 102)
        btnPurchase.BackColor = Color.FromArgb(102, 102, 102)

        PictureBox3.BackgroundImage = My.Resources.staff
        Selected_SalePerson = ""
        lblSalerName.Text = "အရောင်းဝန်ထမ်း
ရွေးချယ်ရန်"

        dwn_DefineStore = 0
        chk_Down = False
        'btnBonus.Text = Ho_Bonus
        chkDownTimer_2 = Me.Timer1
        AddHandler chkDownTimer_2.Tick, AddressOf Timer1_Tick
        chkDownTimer_2.Start()

        If Intr_Condi = True Then
            If FrmLiveChatClient.u_chat_to = "" Then
                FrmLiveChatClient.LoadRegXml()
                FrmLiveChatClient.load_user()
            End If
            Dim isChat As Integer = is_chat_client(RegPhNo) 'Chat ဘူးတဲ့ record ရှိမှ timer run မယ်
            If isChat > 0 Then
                Timer2.Start()
                Dim m_ct As Integer = load_msg_count(FrmLiveChatClient.u_chat_to, RegPhNo)
                If m_ct > 0 Then
                    lblChatPlus.Text = m_ct
                Else
                    lblChatPlus.Text = ""
                End If
            End If
        End If

        Await InitSignalR()

        Me.Cursor = Cursors.Arrow
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles BtnSetting.Click

        If Intr_Condi = False Then
            MsgBox("Offline ဖြင့်ဝင်ထားသည် အသုံးပြုမရပါ။")
            Exit Sub
        End If
        If SrvLogin = False Then
            If p_Setting = 0 Then
                MsgBox("Not Allowed!")
                Exit Sub
            End If

            'If IsConnectedToInternet() = False Then
            '    Dim result As DialogResult = MessageBox.Show("internet connection မရှိပါ/ ပြန်လည်ချိတ်ဆက်ပါ။ Logout လုပ်ပြီး Oflline အရောင်းသုံးမည် Press(Yes), Internet ရသည်အထိစောင့်နေမည် Press(No)!", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            '    Select Case result
            '        Case DialogResult.Yes
            '            Intr_Condi = False
            '            UC_ShopClose.Close_ShopFunction()
            '        Case DialogResult.No
            '            Exit Sub
            '    End Select
            'End If
            Dim ChkInt As String = ChkLoginUserStd()
            If ChkInt <> "" Then
                If ChkInt = "Internet connection မရပါ။" Then
                    MsgBox(ChkInt)
                    Exit Sub
                Else
                    MsgBox(ChkInt)
                    End
                End If
            End If
        End If
        If LoginStore = "" Then
            MessageBox.Show("အသုံးပြုရန်အတွက် (ဆိုင်) တွင်အချက်အလက်များဖြည့်သွင်းပြီး Save ကိုနိပ်ပါ", "Must do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If


        If ChkData_Purchase() = False Then Exit Sub
        If ChkData_Sale() = False Then Exit Sub
        SetClr()
        BtnSetting.BackColor = Sl_MainLeft
        If p_Set_Info = 1 Then
            UCFormPanel(UC_SetAdding, Panel_Main)
        End If
        'UCFormPanel(UC_SetAdding, Panel_Main)
        UCFormPanel(UC_SettingOut, Panel_Out)
        UC_SetAdding.LoadIni()
        UC_SettingOut.InClr()
        UC_SettingOut.loadIni()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles btnBalance.Click

        If SrvLogin = False Then
            If Intr_Condi = False Then
                MsgBox("Offline ဖြင့်ဝင်ထားသည် အသုံးပြုမရပါ။")
                Exit Sub
            End If
            'If IsConnectedToInternet() = False Then
            '    Dim result As DialogResult = MessageBox.Show("internet connection မရှိပါ/ ပြန်လည်ချိတ်ဆက်ပါ။ Logout လုပ်ပြီး Oflline အရောင်းသုံးမည် Press(Yes), Internet ရသည်အထိစောင့်နေမည် Press(No)!", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            '    Select Case result
            '        Case DialogResult.Yes
            '            Intr_Condi = False
            '            UC_ShopClose.Close_ShopFunction()
            '        Case DialogResult.No
            '            Exit Sub
            '    End Select
            'End If
            Dim ChkInt As String = ChkLoginUserStd()
            If ChkInt <> "" Then
                If ChkInt = "Internet connection မရပါ။" Then
                    MsgBox(ChkInt)
                    Exit Sub
                Else
                    MsgBox(ChkInt)
                    End
                End If
            End If

        End If
        If LoginStore = "" Then
            MessageBox.Show("အသုံးပြုရန်အတွက် (ဆိုင်) တွင်အချက်အလက်များဖြည့်သွင်းပြီး Save ကိုနိပ်ပါ", "Must do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If ChkData_Purchase() = False Then Exit Sub
        If ChkData_Sale() = False Then Exit Sub
        SetClr()
        btnBalance.BackColor = Sl_MainLeft
        UCFormPanel(UC_ReportAccount, Panel_Main)
        UC_ReportAccount.LoadIni()
        UCFormPanel(UC_ReportOut, Panel_Out)
        UC_ReportOut.InClr()
        UC_ReportOut.LoadIni()
    End Sub
    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles btnInOut.Click

        If LoginStore = "" Then
            MessageBox.Show("အသုံးပြုရန်အတွက် (ဆိုင်) တွင်အချက်အလက်များဖြည့်သွင်းပြီး Save ကိုနိပ်ပါ", "Must do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If SrvLogin = False Then
            If p_InOut = 0 Then
                MsgBox("Not Allowed!")
                Exit Sub
            End If


            If Intr_Condi = False Then
                MsgBox("Offline ဖြင့်ဝင်ထားသည် အသုံးပြုမရပါ။")
                Exit Sub
            End If

            'If IsConnectedToInternet() = False Then
            '    Dim result As DialogResult = MessageBox.Show("internet connection မရှိပါ/ ပြန်လည်ချိတ်ဆက်ပါ။ Logout လုပ်ပြီး Oflline အရောင်းသုံးမည် Press(Yes), Internet ရသည်အထိစောင့်နေမည် Press(No)!", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            '    Select Case result
            '        Case DialogResult.Yes
            '            Intr_Condi = False
            '            UC_ShopClose.Close_ShopFunction()
            '        Case DialogResult.No
            '            Exit Sub
            '    End Select
            'End If
            Dim ChkInt As String = ChkLoginUserStd()
            If ChkInt <> "" Then
                If ChkInt = "Internet connection မရပါ။" Then
                    MsgBox(ChkInt)
                    Exit Sub
                Else
                    MsgBox(ChkInt)
                    End
                End If
            End If
        End If


        If ChkData_Purchase() = False Then Exit Sub
        If ChkData_Sale() = False Then Exit Sub

        SetClr()
        If pio_In = 1 Then
            btnInOut.BackColor = Sl_MainLeft
            UCFormPanel(UC_CashBook, Panel_Main)
            UC_CashBook.LoadIni()
        End If

        UCFormPanel(UC_AccountingOut, Panel_Out)
        UC_AccountingOut.InClr()
        UC_AccountingOut.imgCashBook.BackgroundImage = Ex.m.POS.My.Resources.sale_select2
        'UC_AccountingOut.LoadIni()
    End Sub
    Private Sub Button14_Click(sender As Object, e As EventArgs) Handles btnHome.Click
        If LoginStore <> "" Then
            If ChkData_Purchase() = False Then Exit Sub
            If ChkData_Sale() = False Then Exit Sub
        End If
        SetClr()
        btnHome.BackColor = Sl_MainLeft
        UCFormPanel(UC_Shop, Panel_Main)
        UCFormPanel(UC_ShopOut, Panel_Out)
        UC_Shop.loadIni()
        UC_ShopOut.Ini()
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) 'Handles Timer1.Tick
        If IsConnectedToInternet() = True Then
            btnConnection.BackgroundImage = My.Resources.connect
        Else
            btnConnection.BackgroundImage = My.Resources.connect_no
        End If
    End Sub


    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles btnItemReg.Click
        If LoginStore = "" Then
            MessageBox.Show("အသုံးပြုရန်အတွက် (ဆိုင်) တွင်အချက်အလက်များဖြည့်သွင်းပြီး Save ကိုနိပ်ပါ", "Must do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If SrvLogin = False Then
            If Intr_Condi = False Then
                MsgBox("Offline ဖြင့်ဝင်ထားသည် အသုံးပြုမရပါ။")
                Exit Sub
            End If
            'If IsConnectedToInternet() = False Then
            '    Dim result As DialogResult = MessageBox.Show("internet connection မရှိပါ/ ပြန်လည်ချိတ်ဆက်ပါ။ Logout လုပ်ပြီး Oflline အရောင်းသုံးမည် Press(Yes), Internet ရသည်အထိစောင့်နေမည် Press(No)!", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            '    Select Case result
            '        Case DialogResult.Yes
            '            Intr_Condi = False
            '            UC_ShopClose.Close_ShopFunction()
            '        Case DialogResult.No
            '            Exit Sub
            '    End Select
            'End If
            Dim ChkInt As String = ChkLoginUserStd()
            If ChkInt <> "" Then
                If ChkInt = "Internet connection မရပါ။" Then
                    MsgBox(ChkInt)
                    Exit Sub
                Else
                    MsgBox(ChkInt)
                    End
                End If
            End If
        End If

        If ChkData_Purchase() = False Then Exit Sub
        If ChkData_Sale() = False Then Exit Sub
        SetClr()
        btnItemReg.BackColor = Sl_MainLeft
        UCFormPanel(UC_ItemRegister, Panel_Main)
        UCFormPanel(UC_ItemOut, Panel_Out)
        UC_ItemRegister.LoadIni()
        UC_ItemOut.InClr()
        UC_ItemOut.imgItem.BackgroundImage = Ex.m.POS.My.Resources.sale_select2

    End Sub

    Private Sub PictureBox3_Click(sender As Object, e As EventArgs) Handles PictureBox3.Click, lblSalerName.Click
        FrmSelectSalePerson.ShowDialog()
        If Selected_SalePerson = "" Then
            PictureBox3.BackgroundImage = My.Resources.staff
            lblSalerName.Text = "အရောင်းဝန်ထမ်း
ရွေးချယ်ရန်"
        Else
            lblSalerName.Text = Selected_SalePerson
            PictureBox3.BackgroundImage = My.Resources.staff2
        End If
    End Sub

    Public Sub Close_ShopFunction()
        Me.Cursor = Cursors.WaitCursor
        Try
            If IsConnectedToInternet() = False And Intr_Condi = True Then
                Intr_Condi = False
            End If
            If LoginStore = "" Then
                Me.Cursor = Cursors.Arrow
                End
            End If
            If Intr_Condi = True Then
                'Dim Ct_msg As String = "(" & LoginCashAccount & ") မှထွက်ပြီးဖြစ်ပါသည်။"
                'Dim Sq As String = "Update TblLogin Set LogInStd = 0 where rKey = '" & RegKey & "' and UserName = N'" & LoginUser & "';"
                'Sq = Sq & "Update TblAccount Set LogInStd_79 = '0' Where UserName = N'" & RegAcNo & "' and rKey = '" & RegKey & "';"
                'Sq = Sq & "INSERT INTO TblLog (Action,Usr,rKey,Remark) values (N'Logout Counter',N'" & LoginUser & "','" & RegKey & "',N'ဆိုင်/ဆိုင်ခွဲ၊ " & LoginStore &
                '    ", Cash Account: " & LoginCashAccount & "');"
                'Dim ShpOpStd As Integer = GetString_to_ID("Select Top(1) StoreStd From TblStore Where rKey = '" & RegKey & "' and Store = N'" & LoginStore & "'")
                '################################
                'If ShpOpStd = 1 Then
                If isStockAdjFinish = False Then
                    FrmCloseShopProgress.ShowDialog() 'UpdCurrentStock() 'Store လိုက် update လုပ်ရန် ပြန်စစ်ရန်
                End If
                '    Ct_msg = Ct_msg & " (" & LoginStore & ") ဆိုင်ပိတ်ပြီး ဖြစ်ပါသည်။"
                'Else
                '    MsgBox("(" & LoginStore & ") ဆိုင်ပိတ်ပြီးထားပြီး ဖြစ်ပါသည်။ ဆိုင်ပိတ်ရန်မလိုပါ")
                'End If
                '###############################
                Dim jsonObjectnew As New JObject()
                jsonObjectnew("LoginCashAccount") = LoginCashAccount
                jsonObjectnew("RegKey") = RegKey
                jsonObjectnew("LoginUser") = LoginUser
                jsonObjectnew("RegAcNo") = RegAcNo

                jsonObjectnew("LoginStore") = LoginStore

                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Logout/Close_ShopFunction", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    SetAppSetting_Off()
                    Me.Cursor = Cursors.Arrow
                    End
                    MsgBox(responseDictnew("message").ToString)
                End If

                'If CreateTBL(Sq) = True Then
                '    SetAppSetting_Off()
                '    'If Ct_msg <> "" Then
                '    '    MsgBox(Ct_msg)
                '    'End If
                '    Me.Cursor = Cursors.Arrow
                '    End
                'End If
            Else
                Dim d2 As Integer = MessageBox.Show("Excellent POS မှထွက်မည် (Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                If d2 = 6 Then
                    End
                Else
                    End
                End If
            End If
        Catch ex As Exception

        End Try
        Me.Cursor = Cursors.Arrow
    End Sub

    Private Sub FrmDeshboard_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        Close_ShopFunction()
    End Sub
    Private Sub CkDownToLocal()
        Dim dwn_ As Boolean = True
        Try
            Dim pName As String = "Cloud_Sqlite_DefineStore"
            Dim psList() As Process
            psList = Process.GetProcesses()
            For Each p As Process In psList
                If (pName = p.ProcessName) Then
                    'btnDownload.BackgroundImage = My.Resources.download_data
                    dwn_ = True
                    Exit Sub
                End If
            Next p
            dwn_ = False
            If dwn_DefineStore = 1 Then dwn_DefineStore = 2
        Catch ex As Exception
        End Try

        'If dwn_ = False Then
        '    chk_Down = True
        '    'btnDownload.BackgroundImage = My.Resources.down_empty
        '    If dwn_DefineStore = 2 Then
        '        If System.IO.File.Exists(Application.StartupPath & "\DbBackground.exe") Then Process.Start(Application.StartupPath & "\DbBackground.exe", RegAcNo)
        '    End If
        'End If
    End Sub

    Private Sub btnBonus_Click(sender As Object, e As EventArgs) Handles btnBonus.Click
        If Intr_Condi = False Then
            MsgBox("Offline ဖြင့်ဝင်ထားသည် အသုံးပြုမရပါ။")
            Exit Sub
        End If
        If ChkData_Purchase() = False Then Exit Sub
        If ChkData_Sale() = False Then Exit Sub
        SetClr()
        btnBonus.BackColor = Sl_MainLeft
        UCFormPanel(UC_Bonus, Panel_Main)
        UCFormPanel(UC_ShopOut, Panel_Out)
        UC_Bonus.loadIni()
    End Sub

    Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick
        If Intr_Condi = True Then
            Try
                Timer2.Stop()
                Dim m_ct As Integer = load_msg_count(FrmLiveChatClient.u_chat_to, RegPhNo)
                If m_ct > 0 Then
                    lblChatPlus.Text = m_ct
                Else
                    lblChatPlus.Text = ""
                End If
                Timer2.Start()
            Catch ex As Exception

            End Try
        End If
    End Sub

    Private Sub btnChat_Click(sender As Object, e As EventArgs) Handles btnChat.Click
        If SrvLogin = False Then
            If Intr_Condi = False Then
                MsgBox("Offline ဖြင့်ဝင်ထားသည် အသုံးပြုမရပါ။")
                Exit Sub
            End If
            If ChkLoginUserStd() <> "" Then
                MsgBox(RegAcNo & " သည် အခြား computer တွင်အသုံးပြုနေသည်။")
                Exit Sub
            End If
        End If
        If LoginStore = "" Then
            MessageBox.Show("အချက်များဖြည့်ပြီး Login ကိုနိပ်ပါ", "Must Do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
            End
        End If
        FrmLiveChatClient.ShowDialog()
    End Sub

End Class
