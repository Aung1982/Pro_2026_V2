Imports System.IO
Imports System.ComponentModel
Imports System.Data.SqlClient

Public Class Form1
    Dim UC_ItemRegister As UCItemRegister = New UCItemRegister
    Dim UC_ItemOut As UCItemOut = New UCItemOut

    Dim UC_Purchase As UC_P2 = New UC_P2
    Dim UC_PurchaseOut As UC_POut2 = New UC_POut2
    Dim UC_Sale As UCSale = New UCSale
    Dim UC_SaleOut As UCSaleOut = New UCSaleOut
    Dim UC_SettingOut As UCSettingOutLine = New UCSettingOutLine
    Dim UC_SetAdding As UCSet_Shop = New UCSet_Shop

    Dim UC_RptOut As UCRptOut = New UCRptOut
    Dim UC_ReportOut As UCReportOut = New UCReportOut
    Dim UC_RptPSale As UCRpt_PS = New UCRpt_PS

    Dim UC_ReportAccount As UCReportAccount = New UCReportAccount
    Dim UC_Credit As UCCredit = New UCCredit
    Dim UC_Supplier As UCSupplierCredit = New UCSupplierCredit
    Dim UC_AccountingOut As UCAccountOut = New UCAccountOut
    Dim UC_Shop As UCShop = New UCShop
    Dim UC_ShopOut As UCShopOut = New UCShopOut
    Dim UC_SPrinter As UCSet_Printer = New UCSet_Printer
    Dim UC_ShopClose As UCCloseShop = New UCCloseShop
    'Public Loading_DfStore As Boolean
    Dim UC_CashBook As UCCashBook = New UCCashBook
    Dim img_staff As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\staff.png")
    Dim img_staff2 As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\staff2.png")

    Public dwn_DefineStore As Integer
    Public chkDownTimer As Timer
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
        'LoadNoti()

        If SrvCloud = "f" Then
            If LoginStore = "" Then
                MessageBox.Show("အသုံးပြုရန်အတွက် (ဆိုင်) တွင်အချက်အလက်များဖြည့်သွင်းပြီး Save ကိုနိပ်ပါ", "Must do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

        Else
            If LoginStore = "" Then
                MessageBox.Show("အသုံးပြုရန်အတွက် (ဆိုင်) တွင်အချက်အလက်များဖြည့်သွင်းပြီး Save ကိုနိပ်ပါ", "Must do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            If SrvLogin = False Then
                If Intr_Condi = False Then
                    MsgBox("Offline ဖြင့်ဝင်ထားသည် အသုံးပြုမရပါ။")
                    Exit Sub
                End If
                If IsConnectedToInternet() = False Then
                    Dim result As DialogResult = MessageBox.Show("internet connection မရှိပါ/ ပြန်လည်ချိတ်ဆက်ပါ။ Logout လုပ်ပြီး Oflline အရောင်းသုံးမည် Press(Yes), Internet ရသည်အထိစောင့်နေမည် Press(No)!", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                    Select Case result
                        Case DialogResult.Yes
                            Intr_Condi = False
                            UC_ShopClose.Close_ShopFunction()
                        Case DialogResult.No
                            Exit Sub
                    End Select
                End If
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
        'LoadNoti()
        If SrvCloud = "f" Then
            If LoginStore = "" Then
                MessageBox.Show("အသုံးပြုရန်အတွက် (ဆိုင်) တွင်အချက်အလက်များဖြည့်သွင်းပြီး Save ကိုနိပ်ပါ", "Must do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

        Else
            If LoginStore = "" Then
                MessageBox.Show("အသုံးပြုရန်အတွက် (ဆိုင်) တွင်အချက်အလက်များဖြည့်သွင်းပြီး Save ကိုနိပ်ပါ", "Must do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            If Intr_Condi = True And SrvLogin = False Then
                If IsConnectedToInternet() = False Then
                    Dim result As DialogResult = MessageBox.Show("internet connection မရှိပါ/ ပြန်လည်ချိတ်ဆက်ပါ။ Logout လုပ်ပြီး Oflline အရောင်းသုံးမည် Press(Yes), Internet ရသည်အထိစောင့်နေမည် Press(No)!", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                    Select Case result
                        Case DialogResult.Yes
                            Intr_Condi = False
                            UC_ShopClose.Close_ShopFunction()
                        Case DialogResult.No
                            Exit Sub
                    End Select
                End If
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
        BtnExit.BackColor = N_Clr
        btnSale.BackColor = N_Clr
        btnPurchase.BackColor = N_Clr
        btnItemReg.BackColor = N_Clr
    End Sub
    Private Function ChkData_Purchase() As Boolean
        Try

            If Intr_Condi = True Or SrvCloud = "f" Then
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

            If Intr_Condi = True Or SrvCloud = "f" Then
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
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles Me.Load

        is_ExpiredUsed = False
        is_ImeiUsed = True
        is_Consigment = True
        is_Delivery = True
        is_TaxInclude = True
        is_SaleDueDate = True
        is_SaleFocUsed = True
        is_PurchaseFocUsed = True
        If is_TaxInclude Then get_TaxPer = 5.0

        lblConnection.Visible = False
        Me.Cursor = Cursors.WaitCursor
        lblSfVr.Text = "version " & sf_version

        SetClr()
        GetConfig()
        'LoadIniPrintXml()
        VrLanCheck()
        ReadXmlPSetUp("PageSetup")
        GetPrinters(FrmSelectVrSetup.cboPrinterName)
        CreateDGV_2(8)
        CreateDGV(8)
        lblNet.Text = ""
        If SrvCloud = "f" Or Intr_Condi = True Then
            'CashAccount_Table = sp_getCashAccountCashBankAmount()
            'CashAccount_Table = Api_DtTable("http://150.95.89.109:8090/api/Shop/sp_getCashAccountCashBankAmount/" & RegKey & "/" & LoginCashAccount & "/" & LoginStore)

            If LoginCashAccount = "" Then LoginCashAccount = "Nothing"

            If LoginStore = "" Then LoginStore = "Nothing"


            CashAccount_Table = Api_DtTable("http://150.95.89.109:8090/api/Shop/sp_getCashAccountCashBankAmount/" & RegKey & "/" & LoginCashAccount & "/" & LoginStore)

            GetAppSetting()
        Else
            GetAppSetting_Off()
        End If
        AllStoreLoad()
        'AllLoadCust()
        If SrvCloud = "f" Then
            btnHalder.ForeColor = Color.White ' Color.FromArgb(255, 102, 0)
            btnHalder.Text = "Excellent Offline POS"
            If Std_Currency <> "" Then
                Currency_Rate = GetString_to_ID("Select Top(1) Amt From TblCurrency Order by AID DESC")
                Currency_AID = GetString_to_ID("Select Top(1) AID From TblCurrency Order by AID DESC")
            End If
            'Get_StaffName()
        Else
            'PicLogo.BackgroundImage = img_Cloud
            'AddDtRow()
            'If Intr_Condi = True Then
            '    loadNitification()
            'End If
            If Std_Currency <> "" Then
                Currency_Rate = GetString_to_ID_off("Select  Amt From TblCurrency Order by AID DESC LIMIT 1")
                Currency_AID = GetString_to_ID_off("Select AID From TblCurrency Order by AID DESC LIMIT 1")
            End If

            If SrvCloud = "c" Then
                Timer1.Start()
            Else
                Timer1.Stop()
            End If

            If Intr_Condi = False Then
                btnHalder.Text = "Excellent POS (OFFLINE)"
                btnHalder.ForeColor = Color.Gray
            Else
                btnHalder.Text = "Excellent POS"
                btnHalder.ForeColor = Color.White
            End If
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

        PictureBox3.BackgroundImage = img_staff
        Selected_SalePerson = ""
        lblSalerName.Text = "အရောင်းဝန်ထမ်း
ရွေးချယ်ရန်"

        dwn_DefineStore = 0
        chk_Down = False
        'btnBonus.Text = Ho_Bonus
        chkDownTimer = Me.Timer1
        AddHandler chkDownTimer.Tick, AddressOf Timer1_Tick

        Me.Cursor = Cursors.Arrow
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles BtnSetting.Click
        If SrvCloud = "f" Then
            If LoginStore = "" Then
                MessageBox.Show("အသုံးပြုရန်အတွက် (ဆိုင်) တွင်အချက်အလက်များဖြည့်သွင်းပြီး Save ကိုနိပ်ပါ", "Must do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If
            If p_Setting = 0 Then
                MsgBox("Not Allowed!")
                Exit Sub
            End If
        Else

            If Intr_Condi = False Then
                MsgBox("Offline ဖြင့်ဝင်ထားသည် အသုံးပြုမရပါ။")
                Exit Sub
            End If
            If SrvLogin = False Then
                If p_Setting = 0 Then
                    MsgBox("Not Allowed!")
                    Exit Sub
                End If

                If IsConnectedToInternet() = False Then
                    Dim result As DialogResult = MessageBox.Show("internet connection မရှိပါ/ ပြန်လည်ချိတ်ဆက်ပါ။ Logout လုပ်ပြီး Oflline အရောင်းသုံးမည် Press(Yes), Internet ရသည်အထိစောင့်နေမည် Press(No)!", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                    Select Case result
                        Case DialogResult.Yes
                            Intr_Condi = False
                            UC_ShopClose.Close_ShopFunction()
                        Case DialogResult.No
                            Exit Sub
                    End Select
                End If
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
    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles BtnExit.Click
        If LoginStore = "" And Intr_Condi = True Then
            CreateTBL("Update TblAccount Set LogInStd_79 = '0' Where UserName = N'" & RegAcNo & "' and rKey = '" & RegKey & "';")
            End
        End If
        If LoginStore = "" And SrvCloud = "f" Then
            CreateTBL("Update TblAccount Set LogInStd_79 = '0' Where UserName = N'" & RegAcNo & "';")
            End
        End If
        If ChkData_Purchase() = False Then Exit Sub
        If ChkData_Sale() = False Then Exit Sub
        SetClr()
        BtnExit.BackColor = Sl_MainLeft
        UCFormPanel(UC_ShopClose, Panel_Main)
        UCFormPanel(UC_ShopOut, Panel_Out)
        'If Intr_Condi = True Or SrvCloud = "f" Then
        '    UC_ShopClose.btnDay.BackColor = Sl_MainLeft
        '    UC_ShopClose.btnDay.ForeColor = Color.White
        'Else
        '    UC_ShopClose.btnSection.BackColor = Sl_MainLeft
        '    UC_ShopClose.btnSection.ForeColor = Color.White
        'End If
        UC_ShopClose.loadIni()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles btnBalance.Click
        If SrvCloud = "f" Then
            If LoginStore = "" Then
                MessageBox.Show("အသုံးပြုရန်အတွက် (ဆိုင်) တွင်အချက်အလက်များဖြည့်သွင်းပြီး Save ကိုနိပ်ပါ", "Must do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

        Else
            If SrvLogin = False Then
                If Intr_Condi = False Then
                    MsgBox("Offline ဖြင့်ဝင်ထားသည် အသုံးပြုမရပါ။")
                    Exit Sub
                End If
                If IsConnectedToInternet() = False Then
                    Dim result As DialogResult = MessageBox.Show("internet connection မရှိပါ/ ပြန်လည်ချိတ်ဆက်ပါ။ Logout လုပ်ပြီး Oflline အရောင်းသုံးမည် Press(Yes), Internet ရသည်အထိစောင့်နေမည် Press(No)!", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                    Select Case result
                        Case DialogResult.Yes
                            Intr_Condi = False
                            UC_ShopClose.Close_ShopFunction()
                        Case DialogResult.No
                            Exit Sub
                    End Select
                End If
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
        End If
        If ChkData_Purchase() = False Then Exit Sub
        If ChkData_Sale() = False Then Exit Sub
        SetClr()
        btnBalance.BackColor = Sl_MainLeft
        'If pb_SP = 1 Then
        UCFormPanel(UC_ReportAccount, Panel_Main)
        'UC_ReportAccount.AddCombo()
        UC_ReportAccount.LoadIni()
        'UC_ReportAccount.IniClr()
        'UC_ReportAccount.DGVSale.Visible = True
        'UC_ReportAccount.DoSle = "Sale"
        'UC_ReportAccount.cboSType.Visible = True
        'UC_ReportAccount.cboSType.SelectedIndex = 0
        'Else
        '    MsgBox("Not Allowed!")
        'End If

        UCFormPanel(UC_ReportOut, Panel_Out)
        UC_ReportOut.InClr()
        UC_ReportOut.LoadIni()
    End Sub
    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles btnInOut.Click
        If SrvCloud = "f" Then
            If LoginStore = "" Then
                MessageBox.Show("အသုံးပြုရန်အတွက် (ဆိုင်) တွင်အချက်အလက်များဖြည့်သွင်းပြီး Save ကိုနိပ်ပါ", "Must do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            If p_InOut = 0 Then
                MsgBox("Not Allowed!")
                Exit Sub
            End If

        Else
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

                If IsConnectedToInternet() = False Then
                    Dim result As DialogResult = MessageBox.Show("internet connection မရှိပါ/ ပြန်လည်ချိတ်ဆက်ပါ။ Logout လုပ်ပြီး Oflline အရောင်းသုံးမည် Press(Yes), Internet ရသည်အထိစောင့်နေမည် Press(No)!", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                    Select Case result
                        Case DialogResult.Yes
                            Intr_Condi = False
                            UC_ShopClose.Close_ShopFunction()
                        Case DialogResult.No
                            Exit Sub
                    End Select
                End If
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
    'Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
    '    If IsConnectedToInternet() = True Then
    '        lblConnection.Text = ""
    '        lblConnection.Visible = False
    '    Else
    '        lblConnection.Visible = True
    '        lblConnection.Text = "No internet connection."
    '    End If
    'End Sub
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) 'Handles Timer1.Tick
        If IsConnectedToInternet() = True Then
            'btnConnection.BackgroundImage = My.Resources.connect
            If chk_Down = False Then CkDownToLocal()
        Else
            'btnConnection.BackgroundImage = My.Resources.connect_no
        End If
    End Sub

    Private Sub bgWorker_DoWork(sender As Object, e As DoWorkEventArgs) Handles bgWorker.DoWork
        'Loading_DfStore = True
        SqLite_IniCopy()
    End Sub
    'Define Store
    Public Sub SqLite_IniCopy()
        Dim RtnStr As String = FillCopy_SqLite_Stock("TblStock", RegKey, conn, LoginStore)
        If RtnStr <> "" Then
            RtnStr = FillCopy_SqLite_Stock_Sp("TblStock", RegKey, conn, LoginStore)
            If RtnStr <> "" Then
                FillCopy_SqLite_Stock("TblStock", RegKey, conn, LoginStore)
            End If
        End If
    End Sub
    Public Function FillCopy_SqLite_Stock(ByVal TblName As String, ByVal rkey As String, ByVal conn_ As SqlConnection, ByVal st As String) As String
        Dim qySql As String = " Where S.rKey = '" & RegKey & "'"
        If st <> "" Then
            qySql = qySql & " and S.Store = N'" & st & "'"
        End If
        Try
            Dim QQ As String = "AID,Barcode,StockName,Catg,Qty,Reorder,UName,sUName,Store,PackSize,CrStd,"
            QQ = QQ + "D1,D2,D3,"
            QQ = QQ + "S.SPrice1,S.SPrice2,S.SPrice3,S.Su2Price1,S.Su2Price2,S.Su2Price3,S.Su3Price1,S.Su3Price2,S.Su3Price3,S.Su4Price1,S.Su4Price2,S.Su4Price3,"
            QQ = QQ + "S.FSPrice1,S.FSPrice2,S.FSPrice3,S.FSu2Price1,S.FSu2Price2,S.FSu2Price3,S.FSu3Price1,S.FSu3Price2,S.FSu3Price3,S.FSu4Price1,S.FSu4Price2,S.FSu4Price3,"
            QQ = QQ + "(Select Top(1) D.FPrice from TblPurchase As D where D.Barcode = S.Barcode and D.Store = S.Store and rKey = '" + RegKey + "' Order By AID DESC) As FPrice,"
            QQ = QQ + "(Select Top(1) D.Price from TblPurchase As D where D.Barcode = S.Barcode and D.Store = S.Store and rKey = '" + RegKey + "' Order By AID DESC) As Price"
            Dim str As String = "Select " + QQ + " From TblStock As S " + qySql

            Dim ds As New DataSet
            ds = New DataSet()
            Dim da As SqlDataAdapter
            da = New SqlDataAdapter(str, conn_)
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
                Else
                    CreateTBL_Off(DelSq)
                End If
            End If
            Return ""
        Catch Ex As Exception
            Return TblName
        End Try
    End Function
    Public Function FillCopy_SqLite_Stock_Sp(ByVal TblName As String, ByVal rkey As String, ByVal conn_ As SqlConnection, ByVal st As String) As String
        Dim qylite As String = " Where Store = '" & st & "'"
        Dim qySql As String = " and Store = N'" & st & "'"
        'exec Get_Stock 700,1,'',N'Main Store'
        Try
            Dim rCount As Integer = GetString_to_ID("Select Count(AID) From TblStock Where rKey = '" & rkey & "'" + qySql)
            Dim pg As Integer = rCount \ 2000
            Dim ck As Double = rCount Mod 2000
            If ck > 0 Then pg += 1
            For g As Integer = 0 To pg - 1
                Dim sql_cmnd As SqlCommand = New SqlCommand("Get_Stock", conn_)
                sql_cmnd.CommandType = CommandType.StoredProcedure
                sql_cmnd.Parameters.AddWithValue("@pagesize", SqlDbType.Int).Value = 2000
                sql_cmnd.Parameters.AddWithValue("@pagenum", SqlDbType.Int).Value = g + 1
                sql_cmnd.Parameters.AddWithValue("@rky", SqlDbType.NVarChar).Value = rkey
                sql_cmnd.Parameters.AddWithValue("@stro", SqlDbType.NVarChar).Value = st
                Dim sa As New SqlDataAdapter(sql_cmnd)

                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SqlDataAdapter
                da = New SqlDataAdapter(sql_cmnd)
                da.Fill(ds, "A")
                Dim dt As DataTable = ds.Tables("A")
                If dt.Rows.Count > 0 Then
                    CreateTBL_Off("Delete From " & TblName & qylite)
                    Dim ClmName As String = ""
                    Dim Clm_Count As Integer = dt.Columns.Count - 1
                    For i As Integer = 0 To Clm_Count
                        ClmName = ClmName & dt.Columns(i).ColumnName
                        If i <> Clm_Count Then
                            ClmName = ClmName & ","
                        End If
                    Next
                    Dim Ins_1 As String = "Insert Into " & TblName & " (" & ClmName & ") values "
                    For k As Integer = 0 To dt.Rows.Count - 1
                        Dim Add_Dta As String = "("
                        For j As Integer = 0 To Clm_Count
                            With dt
                                If j = Clm_Count Then
                                    Add_Dta = Add_Dta & "'" & .Rows(k).Item(j) & "'"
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
                Else
                    CreateTBL_Off("Delete From " & TblName & qylite)
                End If
            Next
            Return ""
        Catch Ex As Exception
            Return TblName
        End Try
    End Function
    Private Sub bgWorker_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bgWorker.RunWorkerCompleted
        'Loading_DfStore = False
        lblDfStore.Text = ""
        'Dim Qry_Store As String = "http://" & SrvIPAddress & ":8090/api/SpleshData/getStore/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey
        'StoreList = RtnStoreList(Qry_Store, Tp)
    End Sub

    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles btnItemReg.Click
        If SrvCloud = "f" Then
            If LoginStore = "" Then
                MessageBox.Show("အသုံးပြုရန်အတွက် (ဆိုင်) တွင်အချက်အလက်များဖြည့်သွင်းပြီး Save ကိုနိပ်ပါ", "Must do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

        Else
            If LoginStore = "" Then
                MessageBox.Show("အသုံးပြုရန်အတွက် (ဆိုင်) တွင်အချက်အလက်များဖြည့်သွင်းပြီး Save ကိုနိပ်ပါ", "Must do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            If SrvLogin = False Then
                If Intr_Condi = False Then
                    MsgBox("Offline ဖြင့်ဝင်ထားသည် အသုံးပြုမရပါ။")
                    Exit Sub
                End If
                If IsConnectedToInternet() = False Then
                    Dim result As DialogResult = MessageBox.Show("internet connection မရှိပါ/ ပြန်လည်ချိတ်ဆက်ပါ။ Logout လုပ်ပြီး Oflline အရောင်းသုံးမည် Press(Yes), Internet ရသည်အထိစောင့်နေမည် Press(No)!", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                    Select Case result
                        Case DialogResult.Yes
                            Intr_Condi = False
                            UC_ShopClose.Close_ShopFunction()
                        Case DialogResult.No
                            Exit Sub
                    End Select
                End If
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
        End If

        If ChkData_Purchase() = False Then Exit Sub
        If ChkData_Sale() = False Then Exit Sub
        SetClr()
        btnItemReg.BackColor = Sl_MainLeft
        'btnPurchase.Image = img_SPurchase
        UCFormPanel(UC_ItemRegister, Panel_Main)
        UCFormPanel(UC_ItemOut, Panel_Out)
        ' UC_PurchaseOut.OthClick(True)
        UC_ItemRegister.LoadIni()

        UC_ItemOut.InClr()
        'UC_ItemOut.IniLoad()
        UC_ItemOut.imgItem.BackgroundImage = Ex.m.POS.My.Resources.sale_select2

    End Sub

    Private Sub PictureBox3_Click(sender As Object, e As EventArgs) Handles PictureBox3.Click, lblSalerName.Click
        FrmSelectSalePerson.ShowDialog()
        If Selected_SalePerson = "" Then
            PictureBox3.BackgroundImage = img_staff
            lblSalerName.Text = "အရောင်းဝန်ထမ်း
ရွေးချယ်ရန်"
        Else
            lblSalerName.Text = Selected_SalePerson
            PictureBox3.BackgroundImage = img_staff2
        End If
    End Sub

    Public Sub Close_ShopFunction()
        Me.Cursor = Cursors.WaitCursor
        Try
            If IsConnectedToInternet() = False And SrvCloud = "c" And Intr_Condi = True Then
                Intr_Condi = False
            End If

            If LoginStore = "" Then
                Me.Cursor = Cursors.Arrow
                End
            End If

            If Intr_Condi = True Or SrvCloud = "f" Then
                Dim Ct_msg As String = "(" & LoginCashAccount & ") မှထွက်ပြီးဖြစ်ပါသည်။"
                Dim Sq As String = "Update TblLogin Set LogInStd = 0 where rKey = '" & RegKey & "' and UserName = N'" & LoginUser & "';"
                Sq = Sq & "Update TblAccount Set LogInStd_79 = '0' Where UserName = N'" & RegAcNo & "' and rKey = '" & RegKey & "';"

                Sq = Sq & "INSERT INTO TblLog (Action,Usr,rKey,Remark) values (N'Logout Counter',N'" & LoginUser & "','" & RegKey & "',N'ဆိုင်/ဆိုင်ခွဲ၊ " & LoginStore & ", Cash Account: " & LoginCashAccount & "');"

                Dim ShpOpStd As Integer = GetString_to_ID("Select Top(1) StoreStd From TblStore Where rKey = '" & RegKey & "' and Store = N'" & LoginStore & "'")
                '################################
                If ShpOpStd = 1 Then
                    If isStockAdjFinish = False Then
                        FrmCloseShopProgress.ShowDialog() 'UpdCurrentStock() 'Store လိုက် update လုပ်ရန် ပြန်စစ်ရန်
                    End If
                    Ct_msg = Ct_msg & " (" & LoginStore & ") ဆိုင်ပိတ်ပြီး ဖြစ်ပါသည်။"
                Else
                    MsgBox("(" & LoginStore & ") ဆိုင်ပိတ်ပြီးထားပြီး ဖြစ်ပါသည်။ ဆိုင်ပိတ်ရန်မလိုပါ")
                End If
                '###############################
                If CreateTBL(Sq) = True Then
                    SetAppSetting_Off()
                    If Ct_msg <> "" Then
                        MsgBox(Ct_msg)
                    End If
                    Me.Cursor = Cursors.Arrow
                    End
                End If
            Else
                Dim d2 As Integer = MessageBox.Show("Excellent POS မှထွက်မည် (Yes) or ကောင်တာမှထွက်မည် (No)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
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

    Private Sub Form1_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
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

        If dwn_ = False Then
            chk_Down = True
            'btnDownload.BackgroundImage = My.Resources.down_empty
            If dwn_DefineStore = 2 Then
                If System.IO.File.Exists(Application.StartupPath & "\DbBackground.exe") Then Process.Start(Application.StartupPath & "\DbBackground.exe", RegAcNo)
            End If
        End If
    End Sub
End Class
