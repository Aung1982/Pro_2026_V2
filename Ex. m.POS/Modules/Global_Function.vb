Imports System.IO

Imports System.Security.AccessControl
Imports System.Security.Principal
Imports System.Data.SQLite
Imports System.Text.RegularExpressions
Imports Newtonsoft.Json.Linq

Module Global_Function
    Public Intr_Condi As Boolean ' = False
    Public ExpenseTitle_Table As DataTable = Nothing
    Public CashFlowTitle_Table As DataTable = Nothing
    Public LogActionTitle_Table As DataTable = Nothing

    Public BS_SaveDate_Table As DataTable = Nothing

    Public Std_Currency As String = ""

    Public OffSerialNo As String '= "AA"
    Public RegKey As String '= "AA"
    Public SrvAddress As String
    Public DbName As String
    Public RegPhNo As String
    Public RegPhNo2 As String
    Public RegAcNo As String
    Public RegMail As String
    Public RegisterShopName As String = ""

    Public Banner_Img As String
    Public Banner_Link As String
    Public Currency_Rate As Double
    Public Currency_AID As Integer
    Public PurchaseRtnOR_Sale As Boolean

    Public LoginUser As String
    Public LoginLevel As String
    Public LoginStore As String = ""
    Public LoginCashAccount As String
    Public LoginDate As Date
    Public LoginStVrNo As String
    Public LoginBalance As Double = 0
    Public Ln_PhNo As String = ""
    'Permission

    Public x_cPort As String
    Public x_ComPort As Integer
    Public x_BuadRate As Integer
    Public x_PrinterName As String
    Public x_VrMyanmar As String
    Public x_VrPrtCopy As Integer
    Public x_SlipAllign As String
    Public x_A5Middle As Boolean
    Public x_SName As String
    Public x_SType As String
    Public x_SAddress As String
    Public x_SPhNo As String
    Public x_SeMail As String
    Public x_VrInChange As Boolean
    Public x_VrInPoint As Boolean
    Public Config_JustifyPrinter As Integer

    Public x_SRemark As String
    Public x_CrPrintVrSize As String
    Public x_CrPrintStyle As String
    Public x_CrPrintPreview As Boolean
    Public w_LogoStd As Integer
    Public x_Shpinfo As String
    Public x_ShpName As String

    Public St_GpCalculationType As Integer
    Public St_NumSalePrice As Integer
    'Public St_StockAdj As Integer
    Public St_AppRegDate As Date

    Public is_SalePPrice As Boolean
    Public is_StockQtyNoSale As Boolean

    Public Ho_Information As String = ""
    Public Ho_BankAcc As String = ""
    Public Item_row_limit As Integer = 0
    Public TermCondiLink As String = ""

    Public sf_versionNew As String = ""
    Public sf_SrvUName As String = ""
    Public sf_SrvPwd As String = ""
    Public sf_version As String = ""
    Public sf_details As String = ""
    Public sf_url As String = ""
    Public sf_additionalfile As String = ""
    Public sf_additionalfileNew As String = ""

    Public l_Browser As String = ""

    Public bC_NumRwBcode As Integer
    Public bC_LblPWidth As Double
    Public bC_bWidth As Double
    Public bC_bHeight As Double
    Public bC_tMrgn As Double
    Public bC_lMrgn As Double
    Public bC_hMrgn As Double
    Public bC_vMrgn As Double
    Public bT_bWidth As Double
    Public bT_MxBc As Integer

    Public SqlCopyRun As Boolean = False
    Public Selected_SalePerson As String
    Public is_Delivery As Boolean

    Public is_SaleInDis As Boolean
    Public is_SaleFocUsed As Boolean
    Public is_PurchaseFocUsed As Boolean
    Public is_SaleDueDate As Boolean
    Public is_ExpiredUsed As Boolean
    Public is_Consigment As Boolean
    Public is_ImeiUsed As Boolean
    Public is_TaxInclude As Boolean
    Public get_TaxPer As Double
    Public ChatCount As Integer = 0
    Public x_VrIn3inRemark As Boolean = False
    Public x_VrInDis As Integer = 0
    Public x_A5LineHide As Integer = 0
    Public x_VrInUnitPrice As Integer = 0
    Public x_A5SignHide As Integer = 0
    Public x_A5LeftMergin As Integer = 0
    Public x_A4RightMergin As Integer = 0
    Public x_3inSlipinNo As Integer = 0
    Public x_RptPrinter As String = ""
    Public x_VrLabelFonts As String = ""
    Public x_VrLabelFontsStyle As String = ""
    Public x_VrLabelFontsSize As String = ""
    Public isStockAdjFinish As Boolean
    Public CashAccount_Table As DataTable
    'Public isAppInRealWorkflow As Boolean
    Public ApiUrl As String = ""

    Public P_s_Sale, P_s_EdPrice, P_s_Tran, P_s_Used, P_s_Dmg, P_s_RePrint, P_s_Refund, P_s_EdCB, P_s_EdStaff, P_s_pikDeli, P_s_RemDeli As Integer
    Public P_p_Purchase, P_p_Return, P_p_EdCB, P_p_EdStaff As Integer
    Public P_stk_Stock, P_stk_Price, P_stk_Lgr, P_stk_History As Integer
    Public P_Acc_CB, P_Acc_Lgr, P_Acc_Credit, P_Acc_CA As Integer
    Public P_Sett_Info, P_Sett_Permit, P_Sett_Log, P_Sett_Ptr As Integer
    Public P_Rpt_Tri, P_Rpt_PL, P_Rpt_Balance, P_Rpt_CF, P_Rpt_Sale, P_Rpt_Purchase, P_Rpt_Remain, P_Rpt_Refund, P_Rpt_Return, P_Rpt_Tran, P_Rpt_Used, P_Rpt_Dmg, P_Rpt_ExpStk, P_Rpt_Deli As Integer

    Public Rpt_Print_Label As String = ""
    Public Rpt_Print_Dgv As DataGridView


    Public FontPathMap As New Dictionary(Of String, String)
    Public Function UnUsedRemove(ByVal str As String)
        Dim rtn As String = ""
        rtn = str.Trim
        rtn = rtn.Replace(vbCrLf, " ")
        rtn = rtn.Replace("'", "")
        rtn = rtn.Replace("""", "")
        rtn = rtn.Replace("^", "-")
        Return rtn
    End Function

    Public Function MMWords(ByVal str As String) As String
        Dim A1 As String = "[\u1000-\u1021]\u103A"
        Dim A2 As String = "[\u1000-\u1021]\u103A\u1037"
        Dim A3 As String = "[\u1000-\u1021]\u1037\u103A"
        Dim A4 As String = "[\u1000-\u1021]\u1039"
        Dim A5 As String = "[^က-အ၀-၉a-zA-Z0-9]"
        Dim n_Str As String = Regex.Replace(str, A1, "")
        n_Str = Regex.Replace(n_Str, A2, "")
        n_Str = Regex.Replace(n_Str, A3, "")
        n_Str = Regex.Replace(n_Str, A4, "")
        n_Str = Regex.Replace(n_Str, A5, "")
        Return n_Str
    End Function
    Public Function DateCheck(ByVal dy As String, ByVal mt As String, ByVal yr As String) As Boolean
        Try
            Dim ts As Date = New Date(yr, mt, dy)
            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function
    'Public Function UnUsedRe()

    'Public Function SqLiteUpdateStock(ByVal qry As String, ByVal tbl As String) As String 'TblStockUpd
    '    Dim Rtn As String = ""
    '    If qry <> "" Then
    '        Dim Sv_StUpdSqLiteOth As String = qry.Replace("'", "£")
    '        For t As Integer = 0 To Oth_AccountNo.Length - 1
    '            If Oth_AccountNo(t) <> "" And Oth_AccountNo(t) <> RegAcNo Then
    '                Rtn = Rtn & "Insert Into " & tbl & " (Qry,AcNo,rKey) values (N'" & Sv_StUpdSqLiteOth & "',N'"
    '                Rtn = Rtn & Oth_AccountNo(t) & "','" & RegKey & "');"
    '            End If
    '        Next
    '    End If
    '    Return Rtn
    'End Function
    'Public Function SqLiteUpdateStock(ByVal qry As String) As String
    '    Dim Rtn As String = ""
    '    If SrvCloud = "c" And qry <> "" Then
    '        Dim Sv_StUpdSqLiteOth As String = qry.Replace("'", "£")
    '        For t As Integer = 0 To Oth_AccountNo.Length - 1
    '            If Oth_AccountNo(t) <> "" And Oth_AccountNo(t) <> RegAcNo Then
    '                Rtn = Rtn & "Insert Into TblStockUpd (Qry,AcNo,rKey) values (N'" & Sv_StUpdSqLiteOth & "',N'"
    '                Rtn = Rtn & Oth_AccountNo(t) & "','" & RegKey & "');"
    '            End If
    '        Next
    '    End If
    '    Return Rtn
    'End Function
    'Public Function SqLiteUpdateStock(ByVal qry As String) As String
    '    Dim Rtn As String = ""
    '    If SrvCloud = "c" And qry <> "" Then
    '        Dim Sv_StUpdSqLiteOth As String = qry.Replace("'", "£")
    '        Dim AccUpdSt_Table() As String = Oth_AccountNo.Split("£")
    '        For t As Integer = 0 To AccUpdSt_Table.Length - 1
    '            If AccUpdSt_Table(t) <> "" Then
    '                Rtn = Rtn & "Insert Into TblStockUpd (Qry,AcNo,rKey) values (N'" & Sv_StUpdSqLiteOth & "',N'"
    '                Rtn = Rtn & AccUpdSt_Table(t) & "','" & RegKey & "');"
    '            End If
    '        Next
    '    End If
    '    Return Rtn
    'End Function

    'Public Function GetAccUpdSt_Table() As String
    '    Dim RtnLst As String = ""
    '    Try
    '        Dim da1 As SQLiteDataAdapter
    '        Dim ds1 As New DataSet
    '        Dim Sq_ As String = "Select UserName from TblAccount"
    '        da1 = New SQLiteDataAdapter(Sq_, con_off)
    '        da1.Fill(ds1, "F")
    '        If ds1.Tables("F").Rows().Count > 0 Then
    '            For i As Integer = 0 To ds1.Tables("F").Rows.Count - 1
    '                Dim LoginAA As String = ds1.Tables("F").Rows(i).Item("UserName").ToString.Substring(0, 2)
    '                If ChkLoginAdmin(LoginAA) = False And ds1.Tables("F").Rows(i).Item("UserName").ToString <> RegAcNo Then
    '                    RtnLst = RtnLst & ds1.Tables("F").Rows(i).Item("UserName").ToString & "£"
    '                End If
    '            Next
    '        Else
    '            RtnLst = ""
    '        End If
    '    Catch ex As Exception
    '        RtnLst = ""
    '    End Try
    '    Return RtnLst
    'End Function
    Public Function ChkLoginAdmin(ByVal std As String) As Boolean
        Try
            If CInt(std) = 0 Then
                Return True
            Else
                Return True
            End If
        Catch ex As Exception
            Return False
        End Try

    End Function
    Public Sub NavigateWebURL(ByVal URL As String, Optional browser As String = "default")
        If Not (browser = "default") Then
            Try
                Process.Start(browser, URL)
            Catch ex As Exception
                Process.Start(URL)
            End Try
        Else
            Process.Start(URL)
        End If
    End Sub
    'Public Sub Db_Youtbue(ByVal loc As String, ByVal link As String)
    '    'Chk_NewLine_ini(loc, "Help.ini", link)
    '    Select Case loc
    '        Case "l_Shop"
    '            l_Shop = link
    '        Case "l_CloseShop"
    '            l_CloseShop = link

    '        Case "l_Sell"
    '            l_Sell = link
    '        Case "l_SellDraft"
    '            l_SellDraft = link
    '        Case "l_SellTransf"
    '            l_SellTransf = link

    '        Case "l_Purchase"
    '            l_Purchase = link
    '        Case "l_PurDraft"
    '            l_PurDraft = link
    '        Case "l_PurSup"
    '            l_PurSup = link

    '        Case "l_RtnEdit"
    '            l_RtnEdit = link
    '        Case "l_RtnS"
    '            l_RtnS = link
    '        Case "l_Rtnp"
    '            l_Rtnp = link
    '        Case "l_RtnRcd"
    '            l_RtnRcd = link

    '        Case "l_IOIn"
    '            l_IOIn = link
    '        Case "l_IOOut"
    '            l_IOOut = link
    '        Case "l_IOFix"
    '            l_IOFix = link

    '        Case "l_RptSP"
    '            l_RptSP = link
    '        Case "l_RptCS"
    '            l_RptCS = link
    '        Case "l_RptIO"
    '            l_RptIO = link
    '        Case "l_RptProfit"
    '            l_RptProfit = link

    '        Case "l_SetInfo"
    '            l_SetInfo = link
    '        Case "l_SetAdd"
    '            l_SetAdd = link
    '        Case "l_SetUser"
    '            l_SetUser = link
    '        Case "l_SetPerm"
    '            l_SetPerm = link
    '        Case "l_SetTopup"
    '            l_SetTopup = link
    '        Case "l_SetUsrRcd"
    '            l_SetUsrRcd = link
    '        Case "l_SetVr"
    '            l_SetVr = link
    '        Case "l_TermCondi"
    '            l_TermCondi = link
    '        Case "l_Reprint"
    '            l_Reprint = link
    '    End Select

    'End Sub
    'Public Sub ReadHelp()
    '    Dim IniFileConfig As New IniFile
    '    IniFileConfig.Load(Application.StartupPath & "\Help.ini")
    '    l_Shop = IniFileConfig.GetSection("CONFIG").GetKey("l_Shop").Value
    '    l_CloseShop = IniFileConfig.GetSection("CONFIG").GetKey("l_CloseShop ").Value
    '    l_Sell = IniFileConfig.GetSection("CONFIG").GetKey("l_Sell").Value
    '    l_SellDraft = IniFileConfig.GetSection("CONFIG").GetKey("l_SellDraft").Value
    '    l_SellTransf = IniFileConfig.GetSection("CONFIG").GetKey("l_SellTransf").Value
    '    l_Purchase = IniFileConfig.GetSection("CONFIG").GetKey("l_Purchase").Value
    '    l_PurDraft = IniFileConfig.GetSection("CONFIG").GetKey("l_PurDraft").Value
    '    l_PurSup = IniFileConfig.GetSection("CONFIG").GetKey("l_PurSup").Value
    '    l_RtnEdit = IniFileConfig.GetSection("CONFIG").GetKey("l_RtnEdit").Value
    '    l_RtnS = IniFileConfig.GetSection("CONFIG").GetKey("l_RtnS").Value

    '    l_Rtnp = IniFileConfig.GetSection("CONFIG").GetKey("l_Rtnp").Value
    '    l_RtnRcd = IniFileConfig.GetSection("CONFIG").GetKey("l_RtnRcd").Value
    '    l_IOIn = IniFileConfig.GetSection("CONFIG").GetKey("l_IOIn").Value
    '    l_IOOut = IniFileConfig.GetSection("CONFIG").GetKey("l_IOOut").Value
    '    l_IOFix = IniFileConfig.GetSection("CONFIG").GetKey("l_IOFix").Value
    '    l_RptSP = IniFileConfig.GetSection("CONFIG").GetKey("l_RptSP").Value
    '    l_RptCS = IniFileConfig.GetSection("CONFIG").GetKey("l_RptCS").Value
    '    l_RptIO = IniFileConfig.GetSection("CONFIG").GetKey("l_RptIO").Value
    '    l_RptProfit = IniFileConfig.GetSection("CONFIG").GetKey("l_RptProfit").Value

    '    l_SetInfo = IniFileConfig.GetSection("CONFIG").GetKey("l_SetInfo").Value
    '    l_SetAdd = IniFileConfig.GetSection("CONFIG").GetKey("l_SetAdd").Value
    '    l_SetUser = IniFileConfig.GetSection("CONFIG").GetKey("l_SetUser").Value
    '    l_SetPerm = IniFileConfig.GetSection("CONFIG").GetKey("l_SetPerm").Value
    '    l_SetTopup = IniFileConfig.GetSection("CONFIG").GetKey("l_SetTopup").Value
    '    l_SetUsrRcd = IniFileConfig.GetSection("CONFIG").GetKey("l_SetUsrRcd").Value
    '    l_SetVr = IniFileConfig.GetSection("CONFIG").GetKey("l_SetVr").Value
    '    l_TermCondi = IniFileConfig.GetSection("CONFIG").GetKey("l_TermCondi").Value
    '    l_Reprint = IniFileConfig.GetSection("CONFIG").GetKey("l_Reprint").Value
    'End Sub
#Region "Noti"
    'Public c_LogAcc As Integer = 0
    'Public c_LogCtr As Integer = 0
    'Public c_ShpCtrIn As Integer = 0
    'Public c_ShpAccAmt As Integer = 0
    'Public c_SleEditSPrice As Integer = 0
    'Public c_SleFoc As Integer = 0
    'Public c_SleDist As Integer = 0
    'Public c_SleSaleCrd As Integer = 0
    'Public c_SleTrans As Integer = 0
    'Public c_SleDmge As Integer = 0
    'Public c_SleUse As Integer = 0
    'Public c_SleUndROrd As Integer = 0
    'Public c_SleQtyZro As Integer = 0
    'Public c_SleCrRate As Integer = 0
    'Public c_SpClSaleAmt As Integer = 0
    'Public c_SpClCtrAmt As Integer = 0
    'Public c_PurcCrd As Integer = 0
    'Public c_RtnESPrice As Integer = 0
    'Public c_RtnEOrdLvl As Integer = 0
    'Public c_RtnDist As Integer = 0
    'Public c_RtnPRtn As Integer = 0
    'Public c_RtnSRtn As Integer = 0
    'Public c_RtnDelStk As Integer = 0
    'Public c_IOGetCrd As Integer = 0
    'Public c_IOOutCrd As Integer = 0
    'Public c_IOOthIn As Integer = 0
    'Public c_IOOutOth As Integer = 0
    'Public c_IOOutFix As Integer = 0

    'Public SrvLogin As Boolean
#End Region
    Public Function convertPicBoxImageToByte(ByVal PB As PictureBox) As Byte()
        Dim ms As MemoryStream = New MemoryStream()
        PB.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Png)
        Return ms.ToArray()
    End Function
    Public Sub GetPrinters(ByVal Lis As ComboBox)
        Lis.Items.Clear()
        Lis.Items.Add("")
        For Each printer In System.Drawing.Printing.PrinterSettings.InstalledPrinters
            Dim St As String = (printer.ToString)
            Lis.Items.Add(printer)
        Next
    End Sub

    Public Sub GrantAccess(ByVal file As String)
        Dim exists As Boolean = System.IO.Directory.Exists(file)
        Dim dInfo As DirectoryInfo = New DirectoryInfo(file)
        Dim dSecurity As DirectorySecurity = dInfo.GetAccessControl()
        dSecurity.AddAccessRule(New FileSystemAccessRule(New SecurityIdentifier(WellKnownSidType.WorldSid, Nothing), FileSystemRights.FullControl, InheritanceFlags.ObjectInherit Or InheritanceFlags.ContainerInherit, PropagationFlags.NoPropagateInherit, AccessControlType.Allow))
        dInfo.SetAccessControl(dSecurity)
    End Sub

    Public Sub SetAppSetting_Off()
        Dim aid_ As Integer = GetString_to_ID_off("Select AID From TblAppSett LIMIT 1")
        Dim M_ As String = ""
        If aid_ = 0 Then
            M_ = "INSERT INTO TblAppSett (Currency,NumSale,St_SaleInDis," &
        "St_SalePPrice,St_StockQtyNoSale,rKey,St_Delivery,St_ExpiredUsed,St_ImeiUsed,St_Consigment,St_SaleDueDate,St_SaleFocUsed,St_TaxInclude,get_TaxPer,St_GpCalculationType) values ('" &
       Std_Currency & "','" & St_NumSalePrice & "','" & rv(is_SaleInDis) & "','" & rv(is_SalePPrice) & "','" & rv(is_StockQtyNoSale) & "','" &
    rv(is_Delivery) & "','" & rv(is_ExpiredUsed) & "','" & rv(is_ImeiUsed) & "','" & rv(is_Consigment) & "','" & rv(is_SaleDueDate) & "','" &
        rv(is_SaleFocUsed) & "','" & rv(is_TaxInclude) & "','" & get_TaxPer & "','" & St_GpCalculationType & "');"
        Else
            M_ = " Update TblAppSett Set Currency = '" & Std_Currency & "',NumSale = '" & St_NumSalePrice & "',St_SaleInDis = '" & rv(is_SaleInDis) & "',St_SalePPrice = '" & rv(is_SalePPrice) &
        "',St_StockQtyNoSale = '" & rv(is_StockQtyNoSale) & "',St_Delivery = '" & rv(is_Delivery) & "',St_ExpiredUsed = '" & rv(is_ExpiredUsed) &
        "',St_ImeiUsed = '" & rv(is_ImeiUsed) & "',St_Consigment = '" & rv(is_Consigment) & "',St_SaleDueDate = '" & rv(is_SaleDueDate) & "',St_SaleFocUsed = '" & rv(is_SaleFocUsed) &
        "',St_TaxInclude = '" & rv(is_TaxInclude) & "',get_TaxPer = '" & get_TaxPer & "',St_GpCalculationType = '" & St_GpCalculationType & "' Where AID = '" & aid_ & "';"
        End If
        If M_ <> "" Then
            If CreateTBL_Off(M_) = False Then
                MsgBox("Error")
            End If
        End If
    End Sub
    Private Function rv(ByVal ck As Boolean) As Integer
        If ck Then
            Return 1
        Else
            Return 0
        End If
    End Function
    'Public Sub GetAppSetting_Off()
    '    Dim dt As DataTable
    '    Dim Qry_Login As String = "Select   Currency,NumSale,St_SaleInDis," &
    '        "St_SalePPrice,St_StockQtyNoSale,St_StockAdj,St_Delivery,St_ExpiredUsed,St_ImeiUsed,St_Consigment,St_SaleDueDate,St_SaleFocUsed,St_TaxInclude,get_TaxPer,St_GpCalculationType From TblAppSett LIMIT 1"
    '    Dim ds As New DataSet
    '    Dim da As SQLiteDataAdapter
    '    da = New SQLiteDataAdapter(Qry_Login, con_off)
    '    da.Fill(ds, "E")
    '    dt = ds.Tables("E")
    '    If dt.Rows().Count > 0 Then
    '        Std_Currency = dt.Rows(0).Item("Currency").ToString
    '        St_NumSalePrice = dt.Rows(0).Item("NumSale")
    '        is_SaleInDis = wr(dt.Rows(0).Item("St_SaleInDis"))
    '        is_SalePPrice = wr(dt.Rows(0).Item("St_SalePPrice"))
    '        is_StockQtyNoSale = wr(dt.Rows(0).Item("St_StockQtyNoSale"))
    '        'St_StockAdj = wr(dt.Rows(0).Item("St_StockAdj"))
    '        is_ExpiredUsed = wr(dt.Rows(0).Item("St_ExpiredUsed"))
    '        is_ImeiUsed = wr(dt.Rows(0).Item("St_ImeiUsed"))
    '        is_Consigment = wr(dt.Rows(0).Item("St_Consigment"))
    '        is_Delivery = wr(dt.Rows(0).Item("St_Delivery"))
    '        is_TaxInclude = wr(dt.Rows(0).Item("St_TaxInclude"))
    '        is_SaleDueDate = wr(dt.Rows(0).Item("St_SaleDueDate"))
    '        is_SaleFocUsed = wr(dt.Rows(0).Item("St_SaleFocUsed"))
    '        get_TaxPer = dt.Rows(0).Item("get_TaxPer")
    '        St_GpCalculationType = dt.Rows(0).Item("St_GpCalculationType")
    '    Else
    '        Std_Currency = ""
    '        St_NumSalePrice = 2
    '        is_SalePPrice = False
    '        is_StockQtyNoSale = False
    '        ' St_StockAdj = False
    '        is_ExpiredUsed = False
    '        is_ImeiUsed = False
    '        is_Consigment = False
    '        is_Delivery = False
    '        is_TaxInclude = False
    '        is_SaleDueDate = False
    '        is_SaleFocUsed = False
    '        get_TaxPer = 0
    '        St_GpCalculationType = 0
    '    End If
    'End Sub
    Public Sub GetAppSetting_Off()
        Try
            'St_PurchaseFocUsed,
            Dim dt As DataTable
            Dim Qry_Login As String = "Select   Currency,NumSale,St_SaleInDis,IDate,St_PurchaseFocUsed," &
            "St_SalePPrice,St_StockQtyNoSale,St_StockAdj,St_Delivery,St_ExpiredUsed,St_ImeiUsed,St_Consigment,St_SaleDueDate,St_SaleFocUsed,St_TaxInclude,get_TaxPer,St_GpCalculationType From TblAppSett LIMIT 1"
            Dim ds As New DataSet
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter(Qry_Login, con_off)
            da.Fill(ds, "E")
            dt = ds.Tables("E")
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                Std_Currency = dt.Rows(0).Item("Currency").ToString
                St_NumSalePrice = dt.Rows(0).Item("NumSale")
                is_SaleInDis = wr(dt.Rows(0).Item("St_SaleInDis"))
                is_SalePPrice = wr(dt.Rows(0).Item("St_SalePPrice"))
                is_StockQtyNoSale = wr(dt.Rows(0).Item("St_StockQtyNoSale"))
                is_ExpiredUsed = wr(dt.Rows(0).Item("St_ExpiredUsed"))
                is_ImeiUsed = wr(dt.Rows(0).Item("St_ImeiUsed"))
                is_Consigment = wr(dt.Rows(0).Item("St_Consigment"))
                is_Delivery = wr(dt.Rows(0).Item("St_Delivery"))
                is_TaxInclude = wr(dt.Rows(0).Item("St_TaxInclude"))
                is_SaleDueDate = wr(dt.Rows(0).Item("St_SaleDueDate"))
                is_SaleFocUsed = wr(dt.Rows(0).Item("St_SaleFocUsed"))
                is_PurchaseFocUsed = wr(dt.Rows(0).Item("St_PurchaseFocUsed"))
                get_TaxPer = dt.Rows(0).Item("get_TaxPer") 'St_AppRegDate
                St_AppRegDate = Date.ParseExact(dt.Rows(0).Item("IDate").ToString(), "yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture)
                St_GpCalculationType = dt.Rows(0).Item("St_GpCalculationType")
            Else
                Std_Currency = ""
                St_NumSalePrice = 2
                is_SaleInDis = False
                is_SalePPrice = False
                is_StockQtyNoSale = False
                'St_StockAdj = False
                is_ExpiredUsed = False
                is_ImeiUsed = False
                is_Consigment = False
                is_Delivery = False
                is_TaxInclude = False
                is_SaleDueDate = False
                is_SaleFocUsed = False
                get_TaxPer = 0
                St_GpCalculationType = 0
            End If
        Catch ex As Exception

        End Try

    End Sub

    'Public Sub GetAppSetting()
    '    Try
    '        Dim dt As DataTable
    '        dt = Api_DtTable("http://" & ApiUrl & "/api/Global/GetAppSetting/" & DbName & "/" & RegKey)
    '        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
    '            Std_Currency = dt.Rows(0).Item("Currency").ToString
    '            St_NumSalePrice = dt.Rows(0).Item("NumSale")
    '            is_SaleInDis = wr(dt.Rows(0).Item("St_SaleInDis"))
    '            is_SalePPrice = wr(dt.Rows(0).Item("St_SalePPrice"))
    '            is_StockQtyNoSale = wr(dt.Rows(0).Item("St_StockQtyNoSale"))
    '            is_ExpiredUsed = wr(dt.Rows(0).Item("St_ExpiredUsed"))
    '            is_ImeiUsed = wr(dt.Rows(0).Item("St_ImeiUsed"))
    '            is_Consigment = wr(dt.Rows(0).Item("St_Consigment"))
    '            is_Delivery = wr(dt.Rows(0).Item("St_Delivery"))
    '            is_TaxInclude = wr(dt.Rows(0).Item("St_TaxInclude"))
    '            is_SaleDueDate = wr(dt.Rows(0).Item("St_SaleDueDate"))
    '            is_SaleFocUsed = wr(dt.Rows(0).Item("St_SaleFocUsed"))
    '            is_PurchaseFocUsed = wr(dt.Rows(0).Item("St_PurchaseFocUsed"))
    '            get_TaxPer = dt.Rows(0).Item("get_TaxPer") 'TblAppSett
    '            St_AppRegDate = Date.ParseExact(dt.Rows(0).Item("IDate").ToString(), "dd/MM/yyyy", Globalization.CultureInfo.InvariantCulture)
    '            St_GpCalculationType = dt.Rows(0).Item("St_GpCalculationType")
    '        Else
    '            Std_Currency = ""
    '            St_NumSalePrice = 2
    '            is_SaleInDis = False
    '            is_SalePPrice = False
    '            is_StockQtyNoSale = False
    '            'St_StockAdj = False
    '            is_ExpiredUsed = False
    '            is_ImeiUsed = False
    '            is_Consigment = False
    '            is_Delivery = False
    '            is_TaxInclude = False
    '            is_SaleDueDate = False
    '            is_SaleFocUsed = False
    '            get_TaxPer = 0
    '            St_GpCalculationType = 0
    '        End If
    '    Catch ex As Exception

    '    End Try

    'End Sub
    Private Function wr(ByVal k As Boolean) As Integer
        If k Then
            Return 1
        Else
            Return 0
        End If
    End Function

    Public Function loadPermission(ByVal UName As String, ByVal Pwd As String) As Integer
        Try
            'Dim dt As DataTable
            'dt = Api_DtTable("http://" & ApiUrl & "/api/Global/loadPermission/" & DbName & "/" & UName & "/" & Pwd & "/" & RegKey)
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("UName") = UName
            jsonObject("Pwd") = Pwd
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Global/loadPermission_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Return 0
            End If

            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    If UName = "Admin" Then
                        P_s_Sale = 1
                        P_s_EdPrice = 1
                        P_s_Tran = 1
                        P_s_Used = 1
                        P_s_Dmg = 1
                        P_s_RePrint = 1
                        P_s_Refund = 1
                        P_s_EdCB = 1
                        P_s_EdStaff = 1
                        P_s_pikDeli = 1
                        P_s_RemDeli = 1

                        'Public P_p_Purchase, P_p_Return, P_p_EdCB, P_p_EdStaff As Integer
                        P_p_Purchase = 1
                        P_p_Return = 1
                        P_p_EdCB = 1
                        P_p_EdStaff = 1

                        'Public P_stk_Stock, P_stk_Price, P_stk_Lgr, P_stk_History As Integer
                        P_stk_Stock = 1
                        P_stk_Price = 1
                        P_stk_Lgr = 1
                        P_stk_History = 1

                        'Public P_Acc_CB, P_Acc_Lgr, P_Acc_Credit, P_Acc_CA As Integer
                        P_Acc_CB = 1
                        P_Acc_Lgr = 1
                        P_Acc_Credit = 1
                        P_Acc_CA = 1

                        'Public P_Sett_Info, P_Sett_Permit, P_Sett_Log, P_Sett_Ptr As Integer
                        P_Sett_Info = 1
                        P_Sett_Permit = 1
                        P_Sett_Log = 1
                        P_Sett_Ptr = 1

                        'Public P_Rpt_Tri, P_Rpt_PL, P_Rpt_Balance, P_Rpt_CF,
                        P_Rpt_Tri = 1
                        P_Rpt_PL = 1
                        P_Rpt_Balance = 1
                        P_Rpt_CF = 1

                        'P_Rpt_Sale, P_Rpt_Purchase, P_Rpt_Remain, P_Rpt_Refund, P_Rpt_Return,
                        P_Rpt_Sale = 1
                        P_Rpt_Purchase = 1
                        P_Rpt_Remain = 1
                        P_Rpt_Refund = 1
                        P_Rpt_Return = 1

                        'P_Rpt_Tran, P_Rpt_Used, P_Rpt_Dmg, P_Rpt_ExpStk, P_Rpt_Deli As Integer
                        P_Rpt_Tran = 1
                        P_Rpt_Used = 1
                        P_Rpt_Dmg = 1
                        P_Rpt_ExpStk = 1
                        P_Rpt_Deli = 1
                    Else
                        'Public P_s_Sale, P_s_EdPrice, P_s_Tran, P_s_Used, P_s_Dmg, P_s_RePrint, P_s_Refund, P_s_EdCB, P_s_EdStaff, P_s_pikDeli, P_s_RemDeli As Integer
                        P_s_Sale = dt.Rows(0).Item("s_Sale")
                        P_s_EdPrice = dt.Rows(0).Item("s_EdPrice")
                        P_s_Tran = dt.Rows(0).Item("s_Tran")
                        P_s_Used = dt.Rows(0).Item("s_Used")
                        P_s_Dmg = dt.Rows(0).Item("s_Dmg")
                        P_s_RePrint = dt.Rows(0).Item("s_RePrint")
                        P_s_Refund = dt.Rows(0).Item("s_Refund")
                        P_s_EdCB = dt.Rows(0).Item("s_EdCB")
                        P_s_EdStaff = dt.Rows(0).Item("s_EdStaff")
                        P_s_pikDeli = dt.Rows(0).Item("s_pikDeli")
                        P_s_RemDeli = dt.Rows(0).Item("s_RemDeli")

                        'Public P_p_Purchase, P_p_Return, P_p_EdCB, P_p_EdStaff As Integer
                        P_p_Purchase = dt.Rows(0).Item("p_Purchase")
                        P_p_Return = dt.Rows(0).Item("p_Return")
                        P_p_EdCB = dt.Rows(0).Item("p_EdCB")
                        P_p_EdStaff = dt.Rows(0).Item("p_EdStaff")

                        'Public P_stk_Stock, P_stk_Price, P_stk_Lgr, P_stk_History As Integer
                        P_stk_Stock = dt.Rows(0).Item("stk_Stock")
                        P_stk_Price = dt.Rows(0).Item("stk_Price")
                        P_stk_Lgr = dt.Rows(0).Item("stk_Lgr")
                        P_stk_History = dt.Rows(0).Item("stk_History")

                        'Public P_Acc_CB, P_Acc_Lgr, P_Acc_Credit, P_Acc_CA As Integer
                        P_Acc_CB = dt.Rows(0).Item("Acc_CB")
                        P_Acc_Lgr = dt.Rows(0).Item("Acc_Lgr")
                        P_Acc_Credit = dt.Rows(0).Item("Acc_Credit")
                        P_Acc_CA = dt.Rows(0).Item("Acc_CA")

                        'Public P_Sett_Info, P_Sett_Permit, P_Sett_Log, P_Sett_Ptr As Integer
                        P_Sett_Info = dt.Rows(0).Item("Sett_Info")
                        P_Sett_Permit = dt.Rows(0).Item("Sett_Permit")
                        P_Sett_Log = dt.Rows(0).Item("Sett_Log")
                        P_Sett_Ptr = dt.Rows(0).Item("Sett_Ptr")

                        'Public P_Rpt_Tri, P_Rpt_PL, P_Rpt_Balance, P_Rpt_CF,
                        P_Rpt_Tri = dt.Rows(0).Item("Rpt_Tri")
                        P_Rpt_PL = dt.Rows(0).Item("Rpt_PL")
                        P_Rpt_Balance = dt.Rows(0).Item("Rpt_Balance")
                        P_Rpt_CF = dt.Rows(0).Item("Rpt_CF")

                        'P_Rpt_Sale, P_Rpt_Purchase, P_Rpt_Remain, P_Rpt_Refund, P_Rpt_Return,
                        P_Rpt_Sale = dt.Rows(0).Item("Rpt_Sale")
                        P_Rpt_Purchase = dt.Rows(0).Item("Rpt_Purchase")
                        P_Rpt_Remain = dt.Rows(0).Item("Rpt_Remain")
                        P_Rpt_Refund = dt.Rows(0).Item("Rpt_Refund")
                        P_Rpt_Return = dt.Rows(0).Item("Rpt_Return")

                        'P_Rpt_Tran, P_Rpt_Used, P_Rpt_Dmg, P_Rpt_ExpStk, P_Rpt_Deli As Integer
                        P_Rpt_Tran = dt.Rows(0).Item("Rpt_Tran")
                        P_Rpt_Used = dt.Rows(0).Item("Rpt_Used")
                        P_Rpt_Dmg = dt.Rows(0).Item("Rpt_Dmg")
                        P_Rpt_ExpStk = dt.Rows(0).Item("Rpt_ExpStk")
                        P_Rpt_Deli = dt.Rows(0).Item("Rpt_Deli")
                        'p_SC_IO = dt.Rows(0).Item("p_SC_IO")
                        'pb_SP_S_Prt = dt.Rows(0).Item("pb_SP_S_Prt")
                    End If

                    'End If
                    Return dt.Rows(0).Item("AID")
                Else
                    Return 0
                End If
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Return 0
        End Try
    End Function

    Public Function Cal_USaleUnit(ByVal pQty As Double, ByVal un1 As String, ByVal un2 As String, ByVal un3 As String, ByVal un4 As String, ByVal uq1 As Double,
                                  ByVal uq2 As Double, ByVal uq3 As Double, ByVal uq4 As Double) As String
        If pQty > 0 Then
            Dim r1 As String = ""
            Dim g1Q As Double = pQty * uq1
            Dim p1Q As Integer = Decimal.Truncate(g1Q)
            If uq1 > 0 Then r1 = r1 & (p1Q) & " " & un1
            Dim g2Q As Double = 0
            Dim p2Q As Integer = 0
            Dim g3Q As Double = 0
            Dim p3Q As Integer = 0
            Dim g4Q As Integer = 0
            If un2 = "" Then Return r1
            If (g1Q - p1Q) > 0 Then
                g2Q = (g1Q - p1Q) * uq2
                If un3 <> "" Then
                    p2Q = Decimal.Truncate(g2Q)
                Else
                    p2Q = (g2Q)
                End If
                r1 = r1 & ", " & p2Q & " " & un2
            End If

            If un3 = "" Then Return r1
            If (g2Q - p2Q) > 0 Then
                g3Q = (g2Q - p2Q) * uq3
                If un4 <> "" Then
                    p3Q = Decimal.Truncate(g3Q)
                Else
                    p3Q = (g3Q)
                End If
                r1 = r1 & ", " & p3Q & " " & un3
            End If

            If un4 = "" Then Return r1
            If (g3Q - p3Q) > 0 Then
                g4Q = (g3Q - p3Q) * uq4
                r1 = r1 & ", " & g4Q & " " & un4
            End If
            Return r1
        Else
            Return ""
        End If
    End Function
    Public Function Cal_USaleUnit_Sqlite(ByVal pQty As Double, ByVal s_UName As String) As String
        Dim dt As DataTable
        Dim ds As New DataSet 'TblSaleUnit ကို sqlite offline က ယူရန်
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        Dim str As String = "Select D.u1Name,D.u2Name,D.u3Name,D.u4Name,D.u1Qty,D.u2Qty,D.u3Qty,D.u4Qty From TblSaleUnit As D "
        Dim strQuery As String = " Where UPPER(sUName) = UPPER('" & s_UName & "') LIMIT 1"
        da = New SQLiteDataAdapter(str & strQuery, con_off)
        da.Fill(ds, "A")
        dt = ds.Tables("A")
        If dt.Rows().Count > 0 Then
            With dt.Rows(0)
                Dim un1 As String = .Item("u1Name")
                Dim un2 As String = .Item("u2Name")
                Dim un3 As String = .Item("u3Name")
                Dim un4 As String = .Item("u4Name")

                Dim uq1 As Double = .Item("u1Qty")
                Dim uq2 As Double = .Item("u2Qty")
                Dim uq3 As Double = .Item("u3Qty")
                Dim uq4 As Double = .Item("u4Qty")

                If pQty > 0 Then
                    Dim r1 As String = ""
                    Dim g1Q As Double = pQty * uq1
                    Dim p1Q As Integer = Decimal.Truncate(g1Q)
                    If uq1 > 0 Then r1 = r1 & (p1Q) & " " & un1
                    Dim g2Q As Double = 0
                    Dim p2Q As Integer = 0
                    Dim g3Q As Double = 0
                    Dim p3Q As Integer = 0
                    Dim g4Q As Integer = 0

                    If un2 = "" Then Return r1
                    If (g1Q - p1Q) > 0 Then
                        g2Q = (g1Q - p1Q) * uq2
                        If un3 <> "" Then
                            p2Q = Decimal.Truncate(g2Q)
                        Else
                            p2Q = (g2Q)
                        End If
                        r1 = r1 & ", " & p2Q & " " & un2
                    End If

                    If un3 = "" Then Return r1
                    If (g2Q - p2Q) > 0 Then
                        g3Q = (g2Q - p2Q) * uq3
                        If un4 <> "" Then
                            p3Q = Decimal.Truncate(g3Q)
                        Else
                            p3Q = (g3Q)
                        End If
                        r1 = r1 & ", " & p3Q & " " & un3
                    End If

                    If un4 = "" Then Return r1
                    If (g3Q - p3Q) > 0 Then
                        g4Q = (g3Q - p3Q) * uq4
                        r1 = r1 & ", " & g4Q & " " & un4
                    End If

                    'If un2 = "" Then Return r1
                    'If (g1Q - p1Q) > 0 Then
                    '    g2Q = (g1Q - p1Q) * uq2
                    '    p2Q = Decimal.Truncate(g2Q)
                    '    r1 = r1 & ", " & p2Q & " " & un2
                    'End If

                    'If un3 = "" Then Return r1
                    'If (g2Q - p2Q) > 0 Then
                    '    g3Q = (g2Q - p2Q) * uq3
                    '    p3Q = Decimal.Truncate(g3Q)
                    '    r1 = r1 & ", " & p3Q & " " & un3
                    'End If

                    'If un4 = "" Then Return r1
                    'If (g3Q - p3Q) > 0 Then
                    '    g4Q = (g3Q - p3Q) * uq4
                    '    r1 = r1 & ", " & g4Q & " " & un4
                    'End If
                    Return r1
                Else
                    Return ""
                End If
            End With
        Else
            Return ""
        End If
    End Function

End Module
