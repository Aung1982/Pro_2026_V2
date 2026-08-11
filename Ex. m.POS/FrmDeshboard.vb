Imports System.Drawing.Text
Imports System.IO

Public Class FrmDeshboard

    Dim UC_ItemOut As UCItemOut = New UCItemOut
    Dim UC_Purchase As UCPurchase = New UCPurchase
    Dim UC_PurchaseOut As UC_POut2 = New UC_POut2
    Dim UC_Sale As UCSale = New UCSale
    Dim UC_SaleOut As UCSaleOut = New UCSaleOut
    Dim UC_SettingOut As UCSettingOutLine = New UCSettingOutLine
    Dim UC_SetAdding As UCSet_Shop = New UCSet_Shop
    Dim UC_ReportOut As UCReportOut = New UCReportOut
    Dim UC_ReportAccount As UCReportAccount = New UCReportAccount
    Dim UC_AccountingOut As UCAccountOut = New UCAccountOut
    Dim UC_Shop As UCShop = New UCShop
    Dim UC_Deskboard_Owner As UCDeskboard_Owner = New UCDeskboard_Owner
    Dim UC_ShopOut As UCShopOut = New UCShopOut
    Dim UC_SPrinter As UCSet_Printer = New UCSet_Printer
    'Dim UCP2 As UC_P2 = New UC_P2
    Dim UC_CashBook As UCCashBook = New UCCashBook
    'Dim UC_ItemRegister As UCRegisterItem = New UCRegisterItem
    Dim UC_SalePrice As UCItemSetPrice = New UCItemSetPrice
    Public dwn_DefineStore As Integer
    Public chkDownTimer_2 As Timer
    Dim chk_Down As Boolean
    Public Shared isConnected As Boolean
    Public Option_Select As String
    Private _ownerDashboard As UCDeskboard_Owner

    Private previewPfc As PrivateFontCollection = Nothing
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
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btnPurchase.Click, icoPurchase.Click, lblPurchase.Click
        If LoginStore = "" Then
            MessageBox.Show("အသုံးပြုရန်အတွက် (ဆိုင်) တွင်အချက်အလက်များဖြည့်သွင်းပြီး Save ကိုနိပ်ပါ", "Must do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If Intr_Condi = False Then
            MsgBox("Offline ဖြင့်ဝင်ထားသည် အသုံးပြုမရပါ။")
            Exit Sub
        End If

        If ChkData_Purchase() = False Then Exit Sub
        If ChkData_Sale() = False Then Exit Sub
        SetClr()
        btnPurchase.BackColor = Sl_MainLeft
        UCFormPanel(UC_Purchase, Panel_Main)
        UCFormPanel(UC_PurchaseOut, Panel_Out)
        'UC_PurchaseOut.OthClick(True)
        UC_Purchase.LoadIni()
        UC_PurchaseOut.InClr()
        Option_Select = "Purchase"
        btnOption.Visible = True
        UC_PurchaseOut.IniLoad()

        UC_PurchaseOut.pnlPurchase.BackColor = Sl_Clr
        UC_PurchaseOut.lblPurchase.ForeColor = Color.White
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnSale.Click, icoSale.Click, lblSale.Click

        If LoginStore = "" Then
            MessageBox.Show("အသုံးပြုရန်အတွက် (ဆိုင်) တွင်အချက်အလက်များဖြည့်သွင်းပြီး Save ကိုနိပ်ပါ", "Must do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If ChkData_Purchase() = False Then Exit Sub
        If ChkData_Sale() = False Then Exit Sub
        SetClr()
        btnSale.BackColor = Sl_MainLeft
        UC_SaleOut.InClr()
        UCFormPanel(UC_Sale, Panel_Main)
        UCFormPanel(UC_SaleOut, Panel_Out)

        Option_Select = "Sale"
        btnOption.Visible = False

        UC_SaleOut.LoadIni()
        UC_Sale.LoadSaleSetting()
        If Intr_Condi Then
            Dim Chk As Integer = GetString_to_ID_off("Select  AID From TblOffSale Where VrNo IS NOT NULL  LIMIT 1")
            If Chk > 0 Then
                If BackgroundWorker1.IsBusy = False Then BackgroundWorker1.RunWorkerAsync()
            End If
        End If
    End Sub
    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        OfflineSaleOnline()
    End Sub
    Public Sub SetClr()
        btnHome.BackColor = N_Clr
        btnAccounting.BackColor = N_Clr
        btnReport.BackColor = N_Clr
        BtnSetting.BackColor = N_Clr
        btnSale.BackColor = N_Clr
        btnPurchase.BackColor = N_Clr
        btnItemReg.BackColor = N_Clr
        'btnBonus.BackColor = N_Clr
    End Sub
    Private Function ChkData_Purchase() As Boolean
        Try
            If Intr_Condi = True Then
                If UC_Purchase.dt_Src.Rows.Count > 0 Then
                    With FrmYesNoCancelDiaglog
                        .lblData.Text = "အဝယ်တွင် စာရင်းသွင်းရန် Data များရှိနေပါသည်။ 
ဆိုင်းငံ့လုပ်မည် Press(Yes), မလုပ်ပါ (No), 
ဒီအတိုင်းရှိနေမည် Cancel!"
                        .ShowDialog()
                        Dim CName As String = ""
                        Select Case .isYes
                            Case 0 ' No
                                UC_Purchase.dt_Src.Rows.Clear()
                                UC_Purchase.Dgv.Rows.Clear()
                                Return True
                            Case 1 ' Yes
                                Dim d2 As Integer = MessageBox.Show("ကုန်သွင်းသူအမည် ထည့်မည်။", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                                If d2 = 6 Then
                                    With FrmPurchaseDraftPName
                                        .ShowDialog()
                                        CName = .txtSearch.Text
                                    End With
                                End If
                                UC_Purchase.U.SaveDraft(CName)
                                Return True
                            Case 2 'Calcel
                                Return False
                        End Select
                    End With

                    'Dim result As DialogResult = MessageBox.Show("အဝယ်တွင် စာရင်းသွင်းရန် Data များရှိနေပါသည်။ ဆိုင်းငံ့လုပ်မည် Press(Yes), မလုပ်ပါ (No) , ဒီအတိုင်းရှိနေမည် Cancel!", "Warning", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Exclamation)
                    'Select Case result
                    '    Case DialogResult.Cancel
                    '        Return False
                    '    Case DialogResult.Yes
                    '        Dim CName As String = ""
                    '        'If UC_Purchase.lbl_CustomerName.Text = "" Then
                    '        Dim d2 As Integer = MessageBox.Show("ကုန်သွင်းသူအမည် ထည့်မည်။", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                    '        If d2 = 6 Then
                    '            With FrmPurchaseDraftPName
                    '                .ShowDialog()
                    '                CName = .txtSearch.Text
                    '            End With
                    '        End If
                    '        'Else
                    '        '    CName = UC_P2.lbl_CustomerName.Text
                    '        'End If
                    '        UC_Purchase.U.SaveDraft(CName)
                    '        Return True
                    '    Case DialogResult.No
                    '        UC_Purchase.dt_Src.Rows.Clear()
                    '        UC_Purchase.Dgv.Rows.Clear()
                    '        Return True
                    '    Case Else
                    '        Return True
                    'End Select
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
                If UCSale.dt_Src.Rows.Count > 0 Then
                    With FrmYesNoCancelDiaglog
                        .lblData.Text = "အရောင်း စာရင်းသွင်းရန် Data များရှိနေပါသည်။ 
ဆိုင်းငံ့လုပ်မည် Press(Yes), မလုပ်ပါ (No), 
ဒီအတိုင်းရှိနေမည် Cancel!"
                        .ShowDialog()
                        Dim CName As String = ""
                        Select Case .isYes
                            Case 0 ' No
                                UCSale.dt_Src.Rows.Clear()
                                UCSale.SDgv.DataSource = Nothing
                                Return True
                            Case 1 ' Yes
                                Dim d2 As Integer = MessageBox.Show("ဖေါက်သည်အမည် ထည့်မည်။", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                                If d2 = 6 Then
                                    With FrmPurchaseDraftPName
                                        .ShowDialog()
                                        CName = .txtSearch.Text
                                    End With
                                End If
                                UC_Sale.SaveDraft(CName, 0, ChangeNumber(UC_Sale.CustID))
                                UCSale.dt_Src.Rows.Clear()
                                UCSale.SDgv.DataSource = Nothing
                                Return True
                            Case 2 'Calcel
                                Return False
                        End Select
                    End With
                    'Dim result As DialogResult = MessageBox.Show("အရောင်း စာရင်းသွင်းရန် Data များရှိနေပါသည်။ ဆိုင်းငံ့လုပ်မည် Press(Yes), မလုပ်ပါ (No) , ဒီအတိုင်းရှိနေမည် Cancel!", "Warning", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Exclamation)
                    'Select Case result
                    '    Case DialogResult.Cancel
                    '        Return False
                    '    Case DialogResult.Yes
                    '        Dim CName As String = ""
                    '        Dim d2 As Integer = MessageBox.Show("ဖေါက်သည်အမည် ထည့်မည်။", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                    '        If d2 = 6 Then
                    '            With FrmSaleSdraftCName
                    '                .ShowDialog()
                    '                CName = .txtSearch.Text
                    '            End With
                    '        End If
                    '        UC_Sale.SaveDraft(CName, 0, ChangeNumber(UC_Sale.CustID))
                    '        UCSale.dt_Src.Rows.Clear()
                    '        UCSale.SDgv.DataSource = Nothing
                    '        Return True
                    '    Case DialogResult.No
                    '        UCSale.dt_Src.Rows.Clear()
                    '        UCSale.SDgv.DataSource = Nothing
                    '        Return True
                    '    Case Else
                    '        Return True
                    'End Select
                Else
                    'UCSale.dt_Src.Rows.Clear()
                    'UCSale.SDgv.DataSource = Nothing
                    Return True
                End If

            Else
                Return True
            End If
        Catch ex As Exception
        End Try
    End Function
    Private Sub LoadTextFiles()
        Dim fl As String = Application.StartupPath & "\Division.txt"
        If System.IO.File.Exists(fl) Then
            Dim lines As String() = File.ReadAllLines(fl)
            FrmAddCustomer.cboDivision.Items.Clear()
            FrmAddCustomer.cboDivision.Items.AddRange(lines)

            frmSupplierSub.cboDivision.Items.Clear()
            frmSupplierSub.cboDivision.Items.AddRange(lines)
        End If
    End Sub
    Private Async Sub FrmDeshboard_LoadAsync(sender As Object, e As EventArgs) Handles Me.Load
        btnOption.Visible = False
        If IsConnectedToInternet() = True Then
            btnConnection.BackgroundImage = My.Resources.des_connected ' img_cont
            lblConnectionStd.Text = "Connected"
            lblConnectionStd.ForeColor = Color.LimeGreen
        Else
            btnConnection.BackgroundImage = My.Resources.connect_no ' img_Nocont
            lblConnectionStd.Text = "not Connected"
            lblConnectionStd.ForeColor = Color.Red
        End If
        Option_Select = ""
        btnOption.Visible = False
        Me.Cursor = Cursors.WaitCursor
        SetClr()
        GetConfig()
        ReadXmlPSetUp("PageSetup")
        GetPrinters(FrmSelectVrSetup.cboPrinterName)
        GetPrinters(FrmSalePrinterSetting.cboPrinterName)
        CreateDGV_2(8)
        CreateDGV(8)
        LoadTextFiles()
        'If Intr_Condi = True Then
        '    If LoginCashAccount = "" Then LoginCashAccount = "Nothing"
        '    If LoginStore = "" Then LoginStore = "Nothing"
        'End If
        GetAppSetting_Off()
        VrLanCheck()
        AllStoreLoad()
        Currency_Rate = 0
        Currency_AID = 0
        'If Std_Currency <> "" Then
        '    Dim c() As String = GetData2valFromApi(HttpPrefix &  "/api/Shop/FrmDeshboardCurrency/" & DbName & "/" & RegKey)
        '    Currency_Rate = c(0) ' GetString_to_ID_off("Select  Amt From TblCurrency Order by AID DESC LIMIT 1")
        '    Currency_AID = c(1) 'GetString_to_ID_off("Select AID From TblCurrency Order by AID DESC LIMIT 1")
        'End If
        Timer1.Start()

        If Intr_Condi = False Then
            Me.Text = "EXCELLENT POS - PROFESSIONAL VERSION (OFFLINE)"
            'btnHalder.Text = "Excellent POS (OFFLINE)"
            'btnHalder.ForeColor = Color.Gray
        Else
            'btnHalder.Text = "Excellent POS"
            'btnHalder.ForeColor = Color.White
            Me.Text = "EXCELLENT POS - PROFESSIONAL VERSION (" & sf_version & ")"
        End If

        'UC_POut2.U.lblExRate.Text = CStr(Currency_Rate) & " Ks"
        'UCSaleOut.U.lblExRate.Text = CStr(Currency_Rate) & " Ks"
        _ownerDashboard = New UCDeskboard_Owner()
        UCFormPanel(_ownerDashboard, Panel_Main)
        Await _ownerDashboard.LoadIniAsync()

        'UCFormPanel(UC_Deskboard_Owner, Panel_Main)
        UCFormPanel(UC_ShopOut, Panel_Out)
        'UC_Deskboard_Owner.LoadIni()
        'UC_Shop.loadIni()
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

        Slipimg_vrStd = False
        If File.Exists(Application.StartupPath & "\xData\SlipLogo.jpg") Then
            Dim fs As System.IO.FileStream
            fs = New System.IO.FileStream(Application.StartupPath & "\xData\SlipLogo.jpg", IO.FileMode.Open, IO.FileAccess.Read)
            Slipimg_vr = System.Drawing.Image.FromStream(fs)
            Slipimg_vrStd = True
            fs.Close()
        End If

        Selected_SalePerson = ""
        If Intr_Condi Then
            dwn_DefineStore = 0
            chk_Down = False
            chkDownTimer_2 = Me.Timer1
            AddHandler chkDownTimer_2.Tick, AddressOf Timer1_Tick
            chkDownTimer_2.Start()
            Await InitSignalR()
        End If

        If Std_Currency = "" Then
            lblExRate.Visible = False
            lblCurrency.Visible = False
        Else
            lblExRate.Visible = True
            lblCurrency.Visible = True
            lblExRate.Text = CStr(Currency_Rate) & " Ks"
            lblCurrency.Text = Std_Currency
        End If
        ApplyPreviewFont()
        Me.Cursor = Cursors.Arrow
    End Sub
    Private Sub ApplyPreviewFont()
        VouFont = Ft14b
        Try
            x_VrLabelFonts = "Pyidaungsu"
            If x_VrLabelFonts = "" Or x_VrLabelFontsStyle = "" Or x_VrLabelFontsSize = "" Then
                Exit Sub
            End If
            Dim style As FontStyle = FontStyle.Regular
            Select Case x_VrLabelFontsStyle
                Case "Bold" : style = FontStyle.Bold
                Case "Italic" : style = FontStyle.Italic
                Case "BoldItalic" : style = FontStyle.Bold Or FontStyle.Italic
            End Select
            VouFont = New Font(x_VrLabelFonts, CSng(ChangeNumber(x_VrLabelFontsSize)), style, GraphicsUnit.Point)
            'lblFonts.Text = "မြန်မာစာ စမ်းသပ်ခြင်း / Voucher Preview"
        Catch ex As Exception

        End Try
    End Sub

    Private Sub LoadFontsToComboBox()
        Dim fontDir As String = Application.StartupPath & "\VouFonts"
        If Not Directory.Exists(fontDir) Then Exit Sub
        FontPathMap.Clear()
        For Each fpath In IO.Directory.GetFiles(fontDir, "*.ttf")
            Dim key As String = IO.Path.GetFileNameWithoutExtension(fpath)
            FontPathMap(key) = fpath
        Next
    End Sub
    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles BtnSetting.Click, icoSetting.Click, lblSetting.Click
        If LoginStore = "" Then
            MessageBox.Show("အသုံးပြုရန်အတွက် (ဆိုင်) တွင်အချက်အလက်များဖြည့်သွင်းပြီး Save ကိုနိပ်ပါ", "Must do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If Intr_Condi = False Then
            MsgBox("Offline ဖြင့်ဝင်ထားသည် အသုံးပြုမရပါ။")
            Exit Sub
        End If
        'Dim ChkInt As String = ChkLoginUserStd()
        'If ChkInt <> "" Then
        '    If ChkInt = "Internet connection မရပါ။" Then
        '        MsgBox(ChkInt)
        '        Exit Sub
        '    Else
        '        MsgBox(ChkInt)
        '        End
        '    End If
        'End If

        If ChkData_Purchase() = False Then Exit Sub
        If ChkData_Sale() = False Then Exit Sub
        SetClr()
        BtnSetting.BackColor = Sl_MainLeft
        UCFormPanel(UC_SetAdding, Panel_Main)
        UCFormPanel(UC_SettingOut, Panel_Out)
        UC_SetAdding.LoadIni()
        UC_SettingOut.InClr()
        UC_SettingOut.loadIni()
        Option_Select = "Report"
        btnOption.Visible = False
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles btnReport.Click, icoReport.Click, lblReport.Click
        If Intr_Condi = False Then
            MsgBox("Offline ဖြင့်ဝင်ထားသည် အသုံးပြုမရပါ။")
            Exit Sub
        End If

        If LoginStore = "" Then
            MessageBox.Show("အသုံးပြုရန်အတွက် (ဆိုင်) တွင်အချက်အလက်များဖြည့်သွင်းပြီး Save ကိုနိပ်ပါ", "Must do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If ChkData_Purchase() = False Then Exit Sub
        If ChkData_Sale() = False Then Exit Sub
        SetClr()
        btnReport.BackColor = Sl_MainLeft
        UCFormPanel(UC_ReportAccount, Panel_Main)
        UC_ReportAccount.LoadIni()
        UCFormPanel(UC_ReportOut, Panel_Out)
        UC_ReportOut.InClr()
        UC_ReportOut.LoadIni()
        Dim Chk As Integer = GetString_to_ID_off("Select  AID From TblOffSale Where VrNo IS NOT NULL  LIMIT 1")
        If Chk > 0 Then
            If BackgroundWorker1.IsBusy = False Then BackgroundWorker1.RunWorkerAsync()
        End If
        Option_Select = "Report"
        btnOption.Visible = True
    End Sub
    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles btnAccounting.Click, icoCashBook.Click, lblCashBook.Click

        If LoginStore = "" Then
            MessageBox.Show("အသုံးပြုရန်အတွက် (ဆိုင်) တွင်အချက်အလက်များဖြည့်သွင်းပြီး Save ကိုနိပ်ပါ", "Must do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If Intr_Condi = False Then
            MsgBox("Offline ဖြင့်ဝင်ထားသည် အသုံးပြုမရပါ။")
            Exit Sub
        End If
        'Dim ChkInt As String = ChkLoginUserStd()
        'If ChkInt <> "" Then
        '    If ChkInt = "Internet connection မရပါ။" Then
        '        MsgBox(ChkInt)
        '        Exit Sub
        '    Else
        '        MsgBox(ChkInt)
        '        End
        '    End If
        'End If

        If ChkData_Purchase() = False Then Exit Sub
        If ChkData_Sale() = False Then Exit Sub

        SetClr()
        btnAccounting.BackColor = Sl_MainLeft
        UCFormPanel(UC_CashBook, Panel_Main)
        UC_CashBook.LoadIni()
        UCFormPanel(UC_AccountingOut, Panel_Out)
        UC_AccountingOut.InClr()

        UC_AccountingOut.pnlCashBook.BackColor = Sl_Clr
        UC_AccountingOut.lblCashBook.ForeColor = Color.White
        Option_Select = "Report"
        btnOption.Visible = True
    End Sub
    Private Async Sub Button14_Click(sender As Object, e As EventArgs) Handles btnHome.Click, icoShop.Click, lblShop.Click
        If LoginStore <> "" Then
            If ChkData_Purchase() = False Then Exit Sub
            If ChkData_Sale() = False Then Exit Sub
        End If
        btnOption.Visible = False
        SetClr()
        btnHome.BackColor = Sl_MainLeft

        _ownerDashboard = New UCDeskboard_Owner()
        UCFormPanel(_ownerDashboard, Panel_Main)
        Await _ownerDashboard.LoadIniAsync()
        'UCFormPanel(UC_Deskboard_Owner, Panel_Main)
        UCFormPanel(UC_ShopOut, Panel_Out)
        'UC_Deskboard_Owner.LoadIni()
        'UC_Shop.loadIni()
        UC_ShopOut.Ini()
    End Sub
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) 'Handles Timer1.Tick
        If IsConnectedToInternet() = True Then
            btnConnection.BackgroundImage = My.Resources.des_connected
            lblConnectionStd.Text = "Connected"
            lblConnectionStd.ForeColor = Color.LimeGreen
        Else
            btnConnection.BackgroundImage = My.Resources.connect_no
            lblConnectionStd.Text = "not Connected"
            lblConnectionStd.ForeColor = Color.Red
        End If
    End Sub
    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles btnItemReg.Click, icoItem.Click, lblStock.Click
        If LoginStore = "" Then
            MessageBox.Show("အသုံးပြုရန်အတွက် (ဆိုင်) တွင်အချက်အလက်များဖြည့်သွင်းပြီး Save ကိုနိပ်ပါ", "Must do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If Intr_Condi = False Then
            MsgBox("Offline ဖြင့်ဝင်ထားသည် အသုံးပြုမရပါ။")
            Exit Sub
        End If


        If ChkData_Purchase() = False Then Exit Sub
        If ChkData_Sale() = False Then Exit Sub
        SetClr()
        btnItemReg.BackColor = Sl_MainLeft
        UCFormPanel(UC_SalePrice, Panel_Main)
        UCFormPanel(UC_ItemOut, Panel_Out)
        UC_SalePrice.LoadIni()
        UC_ItemOut.InClr()
        UC_ItemOut.pnlPrice.BackColor = Sl_Clr
        UC_ItemOut.lblPrice.ForeColor = Color.White
        Option_Select = "Report"
        btnOption.Visible = True
    End Sub
    Public Sub Close_ShopFunction()
        Try
            If IsConnectedToInternet() = False And Intr_Condi = True Then
                Intr_Condi = False
            End If
            If LoginStore = "" Then
                Me.Cursor = Cursors.Arrow
                End
            End If
            If Intr_Condi = True Then
                FrmCloseShopProgress.DoUpdStock = isStockAdjFinish
                FrmCloseShopProgress.ShowDialog()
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
        'Me.Cursor = Cursors.Arrow
    End Sub
    Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick
        If Intr_Condi = True Then
            Try
                Timer2.Stop()
                'Dim m_ct As Integer = load_msg_count(FrmLiveChatClient.u_chat_to, RegPhNo)
                'If m_ct > 0 Then
                '    lblChatPlus.Text = m_ct
                'Else
                '    lblChatPlus.Text = ""
                'End If
                Timer2.Start()
            Catch ex As Exception

            End Try
        End If
    End Sub
    Private Sub btnChat_Click(sender As Object, e As EventArgs)
        If Intr_Condi = False Then
            MsgBox("Offline ဖြင့်ဝင်ထားသည် အသုံးပြုမရပါ။")
            Exit Sub
        End If
        'If ChkLoginUserStd() <> "" Then
        '    MsgBox(RegAcNo & " သည် အခြား computer တွင်အသုံးပြုနေသည်။")
        '    Exit Sub
        'End If
        If LoginStore = "" Then
            MessageBox.Show("အချက်များဖြည့်ပြီး Login ကိုနိပ်ပါ", "Must Do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
            End
        End If
        FrmLiveChatClient.ShowDialog()
    End Sub
    Private Sub FrmDeshboard_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        Close_ShopFunction()
    End Sub
    Private Sub FrmDeshboard_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing

        Dim d2 As DialogResult = MessageBox.Show("Software မှ ထွက်မည်?",
                                             "Warning",
                                             MessageBoxButtons.YesNo,
                                             MessageBoxIcon.Exclamation)

        If d2 = DialogResult.Yes Then

            ' Purchase check fail => Form မပိတ်
            If ChkData_Purchase() = False Then
                e.Cancel = True
                Exit Sub
            End If

            ' Sale check fail => Form မပိတ်
            If ChkData_Sale() = False Then
                e.Cancel = True
                Exit Sub
            End If

            ' ✔ Yes + All OK => form ပိတ်

        Else
            ' User No ⇒ Form မပိတ်
            e.Cancel = True
        End If

    End Sub

    Private Sub lblStatus_TextChanged(sender As Object, e As EventArgs) Handles lblStatus.TextChanged
        If lblStatus.Text = "Connected" Then
            If isConnected = False Then
                SendNoti("UserLogin", "Pc")
                isConnected = True
            End If
        End If
    End Sub

    Private Sub btnOption_Click(sender As Object, e As EventArgs) Handles btnOption.Click
        Select Case Option_Select
            Case "Report"
                FrmRptOption.ShowDialog()
            Case "Purchase"
                FrmPurchaseOption.ShowDialog()
        End Select

    End Sub

    Private Sub lblExRate_Click(sender As Object, e As EventArgs) Handles lblExRate.Click, lblCurrency.Click
        FrmSetExRate.ShowDialog()
        lblExRate.Text = CStr(Currency_Rate) & " Ks"
    End Sub


End Class
