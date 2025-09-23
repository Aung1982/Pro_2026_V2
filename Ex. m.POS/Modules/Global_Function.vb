Imports System.IO
Imports System.Data.SqlClient
Imports System.Security.AccessControl
Imports System.Security.Principal
Imports System.Data.SQLite
Imports System.Text.RegularExpressions

Module Global_Function
    Public Intr_Condi As Boolean ' = False
    Public ExpenseTitle_Table As DataTable = Nothing
    Public CashFlowTitle_Table As DataTable = Nothing
    Public Std_Currency As String = ""
    Public RegKey As String '= "AA"
    Public SrvAddress As String
    Public SrvIPAddress As String
    Public SrvPassword As String
    Public SrvCloud As String
    'Public SrvSerData As String
    Public DbName As String
    Public RegPhNo As String
    Public RegPhNo2 As String
    Public RegAcNo As String
    Public RegMail As String
    'Public LoginAdmin As Boolean
    'SrvAddress & "/" & SrvPassword & "/" & DbName
    Public wSrvAddress As String
    Public wSrvPassword As String
    Public wDbName As String
    Public Banner_Img As String
    Public Banner_Link As String
    Public CtrlSrvIPAddress As String
    Public wCtrlSrvAddress As String
    Public wCtrlSrvPassword As String
    Public wCtrlDbName As String

    Public Currency_Rate As Double
    Public Currency_AID As Integer
    Public PurchaseRtnOR_Sale As Boolean

    Public LoginUser As String
    Public LoginLevel As String
    Public LoginStore As String
    'Public LoginCounter As String
    Public LoginCashAccount As String
    Public LoginDate As Date
    'Public LoginExpDate As Date
    Public LoginStVrNo As String
    'Public Rate_perday As Double ' = 200
    Public LoginBalance As Double = 0

    'Public wFree_Qty As Integer
    'Public wFree_Day As Integer
    ' Public wOne_Amt As Double
    Public Ln_PhNo As String = ""
    'Permission

    Public p_Sale As Integer = 0
    Public ps_Sale As Integer = 0
    Public ps_Draft As Integer = 0
    Public ps_Transfer As Integer = 0
    Public ps_rePrint As Integer = 0
    Public ps_edSale As Integer = 0
    Public pb_SP_S_Prt As Integer = 0
    Public p_Purchase As Integer = 0
    Public pp_Purchase As Integer = 0
    Public pp_Draft As Integer = 0
    Public pp_Supplier As Integer = 0

    Public p_Return As Integer = 0
    Public pr_Sale As Integer = 0
    Public pr_Purchase As Integer = 0
    Public pr_Edit As Integer = 0
    Public pr_Record As Integer = 0

    Public p_InOut As Integer = 0
    Public pio_In As Integer = 0
    Public pio_Out As Integer = 0
    Public pio_Fix As Integer = 0

    Public p_Balance As Integer = 0
    Public pb_SP As Integer = 0
    Public pb_CS As Integer = 0
    Public pb_IO As Integer = 0
    Public pb_PL As Integer = 0
    Public p_SC_IO As Integer = 0
    Public p_Setting As Integer = 0
    'Permission End
    'Print Xml 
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

    'Public St_itmPackSize As Integer
    Public St_NumSalePrice As Integer
    Public St_StockAdj As Integer

    Public is_SalePPrice As Boolean
    Public is_StockQtyNoSale As Boolean
    'Public St_BankCash As Integer
    'Public St_VrInCust As Integer

    Public Ho_Information As String = ""
    Public Ho_BankAcc As String = ""
    Public Item_row_limit As Integer = 0

    Public sf_versionNew As String = ""
    Public sf_SrvUName As String = ""
    Public sf_SrvPwd As String = ""
    Public sf_version As String = ""
    Public sf_details As String = ""
    Public sf_url As String = ""
    Public sf_additionalfile As String = ""
    Public sf_additionalfileNew As String = ""

    'Public l_Shop As String = ""
    'Public l_CloseShop As String = ""
    'Public l_Sell As String = ""
    'Public l_SellDraft As String = ""
    'Public l_SellTransf As String = ""
    'Public l_Purchase As String = ""
    'Public l_PurDraft As String = ""
    'Public l_PurSup As String = ""
    'Public l_RtnEdit As String = ""
    'Public l_RtnS As String = ""
    'Public l_Rtnp As String = ""
    'Public l_RtnRcd As String = ""
    'Public l_IOIn As String = ""
    'Public l_IOOut As String = ""
    'Public l_IOFix As String = ""
    'Public l_RptSP As String = ""
    'Public l_RptCS As String = ""
    'Public l_RptIO As String = ""
    'Public l_RptProfit As String = ""
    'Public l_SetInfo As String = ""
    'Public l_SetAdd As String = ""
    'Public l_SetUser As String = ""
    'Public l_SetPerm As String = ""
    'Public l_SetTopup As String = ""
    'Public l_SetUsrRcd As String = ""
    'Public l_SetVr As String = ""
    Public l_Browser As String = ""
    Public l_TermCondi As String = ""
    'Public l_Reprint As String = ""

    'Public Dt_Package As DataTable = Nothing
    'Barcode 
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

    Public pb_SP_S As Integer = 0
    Public pb_SP_P As Integer = 0
    Public pb_SP_St As Integer = 0
    Public pb_CS_C As Integer = 0
    Public pb_CS_S As Integer = 0
    Public pb_IO_In As Integer = 0
    Public pb_IO_Out As Integer = 0
    Public pb_PL_PL As Integer = 0
    Public pb_PL_BL As Integer = 0

    Public p_Set_Info As Integer = 0
    Public p_Set_Ac As Integer = 0
    Public p_Set_Add As Integer = 0
    Public p_Set_Ptr As Integer = 0
    Public p_Set_Log As Integer = 0
    Public p_Set_Paid As Integer = 0
    Public p_Set_Per As Integer = 0
    Public SqlCopyRun As Boolean = False
    Public Oth_AccountNo() As String
    'Public Ctr_Section_AID As Integer = 0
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
    Public x_VrInDeliRmk As Integer = 0
    Public x_A5SignHide As Integer = 0
    Public x_A5LeftMergin As Integer = 0
    Public x_3inSlipinNo As Integer = 0
    Public x_RptPrinter As String = ""
    Public isStockAdjFinish As Boolean
    Public CashAccount_Table As DataTable

    Public isAppInRealWorkflow As Boolean
    Public Function UnUsedRemove(ByVal str As String)
        Dim rtn As String = ""
        rtn = str.Trim
        rtn = rtn.Replace(vbCrLf, " ")
        rtn = rtn.Replace("'", "")
        rtn = rtn.Replace("""", "")
        Return rtn
    End Function
    Public Function ConvertandSplit(ByVal str As String) As String

        Dim n_Str As String = str.Replace("/", "^")

        Return n_Str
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
    Public Function SqLiteUpdateStock(ByVal qry As String, ByVal tbl As String) As String 'TblStockUpd
        Dim Rtn As String = ""
        If SrvCloud = "c" And qry <> "" Then
            Dim Sv_StUpdSqLiteOth As String = qry.Replace("'", "£")
            For t As Integer = 0 To Oth_AccountNo.Length - 1
                If Oth_AccountNo(t) <> "" And Oth_AccountNo(t) <> RegAcNo Then
                    Rtn = Rtn & "Insert Into " & tbl & " (Qry,AcNo,rKey) values (N'" & Sv_StUpdSqLiteOth & "',N'"
                    Rtn = Rtn & Oth_AccountNo(t) & "','" & RegKey & "');"
                End If
            Next
        End If
        Return Rtn
    End Function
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

    Public SrvLogin As Boolean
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
        "St_SalePPrice,St_StockQtyNoSale,rKey,St_StockAdj,St_Delivery,St_ExpiredUsed,St_ImeiUsed,St_Consigment,St_SaleDueDate,St_SaleFocUsed,St_TaxInclude,get_TaxPer) values ('" &
       Std_Currency & "','" & St_NumSalePrice & "','" & rv(is_SaleInDis) & "','" & rv(is_SalePPrice) & "','" & rv(is_StockQtyNoSale) & "','" &
        rv(St_StockAdj) & "','" & rv(is_Delivery) & "','" & rv(is_ExpiredUsed) & "','" & rv(is_ImeiUsed) & "','" & rv(is_Consigment) & "','" & rv(is_SaleDueDate) & "','" & rv(is_SaleFocUsed) & "','" & rv(is_TaxInclude) & "','" & get_TaxPer &
        "');"
        Else
            M_ = " Update TblAppSett Set Currency = '" & Std_Currency & "',NumSale = '" & St_NumSalePrice & "',St_SaleInDis = '" & rv(is_SaleInDis) & "',St_SalePPrice = '" & rv(is_SalePPrice) &
        "',St_StockQtyNoSale = '" & rv(is_StockQtyNoSale) & "',St_StockAdj = '" & rv(St_StockAdj) & "',St_Delivery = '" & rv(is_Delivery) & "',St_ExpiredUsed = '" & rv(is_ExpiredUsed) &
        "',St_ImeiUsed = '" & rv(is_ImeiUsed) & "',St_Consigment = '" & rv(is_Consigment) & "',St_SaleDueDate = '" & rv(is_SaleDueDate) & "',St_SaleFocUsed = '" & rv(is_SaleFocUsed) &
        "',St_TaxInclude = '" & rv(is_TaxInclude) & "',get_TaxPer = '" & get_TaxPer & "' Where AID = '" & aid_ & "';"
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
    Public Sub GetAppSetting_Off()
        Dim dt As DataTable
        Dim Qry_Login As String = "Select   Currency,NumSale,St_SaleInDis," &
            "St_SalePPrice,St_StockQtyNoSale,St_StockAdj,St_Delivery,St_ExpiredUsed,St_ImeiUsed,St_Consigment,St_SaleDueDate,St_SaleFocUsed,St_TaxInclude,get_TaxPer From TblAppSett LIMIT 1"
        Dim ds As New DataSet
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter(Qry_Login, con_off)
        da.Fill(ds, "E")
        dt = ds.Tables("E")
        If dt.Rows().Count > 0 Then
            Std_Currency = dt.Rows(0).Item("Currency").ToString
            St_NumSalePrice = dt.Rows(0).Item("NumSale")

            is_SaleInDis = wr(dt.Rows(0).Item("St_SaleInDis"))
            is_SalePPrice = wr(dt.Rows(0).Item("St_SalePPrice"))
            is_StockQtyNoSale = wr(dt.Rows(0).Item("St_StockQtyNoSale"))
            St_StockAdj = wr(dt.Rows(0).Item("St_StockAdj"))
            is_ExpiredUsed = wr(dt.Rows(0).Item("St_ExpiredUsed"))
            is_ImeiUsed = wr(dt.Rows(0).Item("St_ImeiUsed"))
            is_Consigment = wr(dt.Rows(0).Item("St_Consigment"))
            is_Delivery = wr(dt.Rows(0).Item("St_Delivery"))
            is_TaxInclude = wr(dt.Rows(0).Item("St_TaxInclude"))
            is_SaleDueDate = wr(dt.Rows(0).Item("St_SaleDueDate"))
            is_SaleFocUsed = wr(dt.Rows(0).Item("St_SaleFocUsed"))
            get_TaxPer = dt.Rows(0).Item("get_TaxPer")
        Else
            Std_Currency = ""
            St_NumSalePrice = 2
            is_SalePPrice = False
            is_StockQtyNoSale = False
            St_StockAdj = False
            is_ExpiredUsed = False
            is_ImeiUsed = False
            is_Consigment = False
            is_Delivery = False
            is_TaxInclude = False
            is_SaleDueDate = False
            is_SaleFocUsed = False
            get_TaxPer = 0
        End If
    End Sub
    'Public Function GetStockUpdateApi() As Boolean
    '    'Qty အတိုး အလျော့ , Supplier , customer Balance အတိုး အလျော့များ ဒီ နေရတွင်မရေးရန် - 
    '    If Intr_Condi = False Then
    '        Return True
    '    End If
    '    Dim Q1 As String = ""
    '    Dim Q2 As String = ""
    '    Try
    '        Dim CtoL As Boolean = True
    '        Dim pName As String = "Cloud_Sqlite_DefineStore"
    '        Dim psList() As Process
    '        Try
    '            psList = Process.GetProcesses()
    '            For Each p As Process In psList
    '                If (pName = p.ProcessName) Then
    '                    CtoL = False
    '                    Exit Function
    '                End If
    '            Next p
    '        Catch ex As Exception
    '            Exit Function
    '        End Try
    '        If CtoL = True Then
    '            Dim Qry_Login As String = "http://" & SrvIPAddress & ":8090/api/Global/getStockUpdate/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey & "/" & RegAcNo
    '            Dim dt As DataTable = Api_DtTable(Qry_Login)
    '            If dt.Rows().Count > 0 Then
    '                For j As Integer = 0 To dt.Rows().Count - 1
    '                    With dt.Rows(j)
    '                        Dim tmp As String = .Item("Qry").ToString.Replace("£", "'")
    '                        Dim St_PP() As String = tmp.Split("«")
    '                        If St_PP.Length >= 2 Then
    '                            For g As Integer = 0 To St_PP.Length - 1
    '                                If St_PP(g) <> "" Then
    '                                    'Q1 = Q1 & PPrice_MinusUpd(St_PP(g))
    '                                End If
    '                            Next
    '                            Q2 = Q2 & "Delete From TblStockUpd Where AID = '" & .Item("AID").ToString & "';"
    '                        Else

    '                            Dim St() As String = tmp.Split("¢")
    '                            If St.Length >= 4 Then
    '                                Dim spl As Integer = St.Length \ 4
    '                                For g As Integer = 0 To spl - 1
    '                                    If St(g * 4) <> "" And St((g * 4) + 1) <> "" And St((g * 4) + 2) <> "" And St((g * 4) + 3) <> "" Then
    '                                        If GetID_to_String_off("Select Barcode From TblStock Where UPPER(Barcode) = UPPER('" & St((g * 4) + 2) & "') and UPPER(Store) = UPPER('" & St((g * 4) + 3) & "')") = "" Then
    '                                            CreateTBL_OffNonRtn(St((g * 4) + 0))
    '                                        Else
    '                                            Q1 = Q1 & St((g * 4) + 1)
    '                                        End If
    '                                    End If
    '                                Next
    '                            Else
    '                                Dim St_SC() As String = tmp.Split("©")
    '                                If St_SC.Length = 2 Then
    '                                    Dim sc_aid As Integer = ChangeNumber(St_SC(1))
    '                                    If St_SC(0) = "Customer" Then
    '                                        Get_CustomerByOne_Sync(sc_aid)
    '                                    Else
    '                                        Get_SupplierByOne_Sync(sc_aid) 'ပြန်စစ်ရန်
    '                                        'Get_SupllierByOne_Sync(sc_aid)
    '                                        ' Get_Supllier()
    '                                    End If
    '                                Else
    '                                    Q1 = Q1 & tmp
    '                                End If
    '                            End If
    '                            Q2 = Q2 & "Delete From TblStockUpd Where AID = '" & .Item("AID").ToString & "';"
    '                        End If
    '                    End With
    '                Next
    '            End If
    '            If Q1 <> "" Then
    '                CreateTBL_OffNonRtn(Q1)
    '            End If
    '            If Q2 <> "" Then
    '                Return CreateTBL(Q2)
    '            End If
    '        End If
    '        Return True
    '    Catch ex As Exception
    '        Return False
    '    End Try
    'End Function
    'Public Sub Get_CustomerByOne_Sync(ByVal aid_ As Integer)
    '    Dim s_Qry As String = ""
    '    If aid_ > 0 Then
    '        s_Qry = " and AID = '" & aid_ & "'"
    '    End If
    '    Dim qry As String = "Select Top(1) AID,CName,PhNo,Address,OAmt,0 As Balance,limitAmt from TblCProfile As S Where rKey = '" & RegKey & "'" & s_Qry & " Order By AID DESC"
    '    Dim dt_s As DataTable
    '    Dim da As SqlDataAdapter
    '    Dim ds As New DataSet
    '    da = New SqlDataAdapter(qry, conn)
    '    da.Fill(ds, "E")
    '    dt_s = ds.Tables("E")
    '    If dt_s.Rows.Count > 0 Then
    '        FillCopy_SqLite_Dt("Delete From TblSProfile", "TblSProfile", dt_s)
    '        'If aid_ > 0 Then
    '        '    With dt_s.Rows(0)
    '        '        Dim Upd As String = "Update TblCProfile Set Balance = '" & .Item("Balance") & "',CName = '" & .Item("CName") & "',PhNo = '" & .Item("PhNo") & "',Address = '"
    '        '        Upd = Upd & .Item("Address") & "',OAmt = '" & .Item("OAmt") & "',limitAmt = '" & .Item("limitAmt") & "' Where AID = '" & aid_ & "'"
    '        '        CreateTBL_Off(Upd)
    '        '    End With
    '        'Else
    '        '    FillCopy_SqLite_Dt("Delete From TblCProfile", "TblCProfile", dt_s)
    '        'AllLoadCust()
    '        'End If
    '    End If
    'End Sub
    'Public Sub Get_SupplierByOne_Sync(ByVal aid_ As Integer)
    '    Dim s_Qry As String = ""
    '    If aid_ > 0 Then
    '        s_Qry = " and AID = '" & aid_ & "'"
    '    End If
    '    Dim qry As String = "Select Top(1) Remark,AID,SName,PhNo,Address,OAmt,FAmt,0 as Amt,0 as FrAmt from TblSProfile As S Where rKey = '" & RegKey & "'" & s_Qry & " Order By AID DESC"
    '    Dim dt_s As DataTable
    '    Dim da As SqlDataAdapter
    '    Dim ds As New DataSet
    '    da = New SqlDataAdapter(qry, conn)
    '    da.Fill(ds, "E")
    '    dt_s = ds.Tables("E")
    '    If dt_s.Rows.Count > 0 Then
    '        'If aid_ > 0 Then
    '        FillCopy_SqLite_Dt("Delete From TblSProfile", "TblSProfile", dt_s)

    '    End If
    'End Sub
    Public Sub GetAppSetting()
        Try
            'TblAppSett (Currency,NumSale,St_SaleInDis," &
            '"St_SalePPrice,St_StockQtyNoSale,rKey,St_StockAdj,St_Delivery,St_ExpiredUsed,St_ImeiUsed,St_Consigment,St_SaleDueDate,St_SaleFocUsed,St_TaxInclude,get_TaxPer
            Dim str As String = " Where rKey = '" & RegKey & "'"
            Dim dt As DataTable
            Dim Qry_Login As String = "Select Top(1) Currency,NumSale,St_SaleInDis," &
            "St_SalePPrice,St_StockQtyNoSale,St_StockAdj,St_Delivery,St_ExpiredUsed,St_ImeiUsed,St_Consigment,St_SaleDueDate,St_SaleFocUsed,St_TaxInclude,get_TaxPer From TblAppSett" & str
            Dim ds As New DataSet
            Dim da As SqlDataAdapter
            da = New SqlDataAdapter(Qry_Login, conn)
            da.Fill(ds, "E")
            dt = ds.Tables("E")
            If dt.Rows().Count > 0 Then
                Std_Currency = dt.Rows(0).Item("Currency").ToString
                St_NumSalePrice = dt.Rows(0).Item("NumSale")

                is_SaleInDis = wr(dt.Rows(0).Item("St_SaleInDis"))
                is_SalePPrice = wr(dt.Rows(0).Item("St_SalePPrice"))
                is_StockQtyNoSale = wr(dt.Rows(0).Item("St_StockQtyNoSale"))
                St_StockAdj = wr(dt.Rows(0).Item("St_StockAdj"))
                is_ExpiredUsed = wr(dt.Rows(0).Item("St_ExpiredUsed"))
                is_ImeiUsed = wr(dt.Rows(0).Item("St_ImeiUsed"))
                is_Consigment = wr(dt.Rows(0).Item("St_Consigment"))
                is_Delivery = wr(dt.Rows(0).Item("St_Delivery"))
                is_TaxInclude = wr(dt.Rows(0).Item("St_TaxInclude"))
                is_SaleDueDate = wr(dt.Rows(0).Item("St_SaleDueDate"))
                is_SaleFocUsed = wr(dt.Rows(0).Item("St_SaleFocUsed"))
                get_TaxPer = dt.Rows(0).Item("get_TaxPer")

            Else
                Std_Currency = ""
                St_NumSalePrice = 2
                is_SaleInDis = False
                is_SalePPrice = False
                is_StockQtyNoSale = False
                St_StockAdj = False
                is_ExpiredUsed = False
                is_ImeiUsed = False
                is_Consigment = False
                is_Delivery = False
                is_TaxInclude = False
                is_SaleDueDate = False
                is_SaleFocUsed = False
                get_TaxPer = 0
            End If
        Catch ex As Exception

        End Try

    End Sub
    Private Function wr(ByVal k As Boolean) As Integer
        If k Then
            Return 1
        Else
            Return 0
        End If
    End Function
    Public Sub FreeAccLogin()
        p_Sale = 0
        ps_Sale = 0
        ps_Draft = 0
        ps_Transfer = 0
        ps_rePrint = 0
        ps_edSale = 0
        'p_Purchase,pp_Purchase,pp_Draft,pp_Supplier,
        p_Purchase = 0
        pp_Purchase = 0
        pp_Draft = 0
        pp_Supplier = 0
        'p_Return,pr_Sale,pr_Purchase,pr_Edit,pr_Record,
        p_Return = 1
        pr_Sale = 1
        pr_Purchase = 1
        pr_Edit = 1
        pr_Record = 1
        'p_InOut,pio_In,pio_Out,pio_Fix,
        p_InOut = 1
        pio_In = 1
        pio_Out = 1
        pio_Fix = 1
        'p_Balance,pb_SP,pb_CS,pb_IO,pb_PL,
        p_Balance = 1
        pb_SP = 1
        pb_CS = 1
        pb_IO = 1
        pb_PL = 1
        'p_Setting
        p_Setting = 1

        pb_SP_S = 1
        pb_SP_P = 1
        pb_SP_St = 1
        pb_CS_C = 1
        pb_CS_S = 1
        pb_IO_In = 1
        pb_IO_Out = 1
        pb_PL_PL = 1
        pb_PL_BL = 1
        p_Set_Info = 1
        p_Set_Ac = 1
        p_Set_Add = 1
        p_Set_Ptr = 1
        p_Set_Log = 1
        p_Set_Paid = 1
        p_Set_Per = 1
        p_SC_IO = 1
        pb_SP_S_Prt = 1
    End Sub

    Public Function loadPermission(ByVal UName As String, ByVal Pwd As String) As Integer
        Try
            Dim dt As DataTable
            'If SrvCloud = "f" Then
            'Dim ad As String = "pb_SP_S,pb_SP_P,pb_SP_St,pb_CS_C,pb_CS_S,pb_IO_In,pb_IO_Out,pb_PL_PL,pb_PL_BL,"
            '    ad = ad & "p_Set_Info,p_Set_Ac,p_Set_Add,p_Set_Ptr,p_Set_Log,p_Set_Paid,p_Set_Per,p_SC_IO,pb_SP_S_Prt"
            '    Dim sq As String = "Select Top(1) AID,UserName,PWD,LoginType,Mac,LogInStd,rKey,"
            '    sq = sq & "p_Sale,ps_Sale,ps_Draft,ps_Transfer,p_Purchase,pp_Purchase,pp_Draft,pp_Supplier,"
            '    sq = sq & "p_Return,pr_Sale,pr_Purchase,pr_Edit,pr_Record,p_InOut,pio_In,pio_Out,pio_Fix,"
            '    sq = sq & "p_Balance,pb_SP,pb_CS,pb_IO,pb_PL,p_Setting,ps_rePrint,ps_EdSale," & ad & " from TblLogin Where  UserName = N'" & UName & "'  and PWD = N'" & Pwd & "'"
            '    Dim da As SqlDataAdapter
            '    Dim ds As New DataSet
            '    da = New SqlDataAdapter(sq, conn)
            '    ds = New DataSet()
            '    da.Fill(ds, "A")
            '    dt = ds.Tables("A")
            '    'Else
            '    '    Dim u_ As String = UName.Replace("/", "£")
            '    '    Dim p_ As String = Pwd.Replace("/", "£")
            '    '    Dim Qry_Login As String = "http://" & SrvIPAddress & ":8090/api/Global/loadPermissionV71/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey & "/" & u_ & "/" & p_
            '    '    dt = Api_DtTable(Qry_Login)
            '    'End If
            dt = Api_DtTable("http://150.95.89.109:8090/api/Global/loadPermission/" & UName & "/" & Pwd)
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                'If dt.Rows().Count > 0 Then
                'If LoginAdmin = True Then
                '    FreeAccLogin()
                'Else
                p_Sale = dt.Rows(0).Item("p_Sale")
                ps_Sale = dt.Rows(0).Item("ps_Sale")
                ps_Draft = dt.Rows(0).Item("ps_Draft")
                ps_Transfer = dt.Rows(0).Item("ps_Transfer")
                p_Purchase = dt.Rows(0).Item("p_Purchase")
                pp_Purchase = dt.Rows(0).Item("pp_Purchase")
                pp_Draft = dt.Rows(0).Item("pp_Draft")
                pp_Supplier = dt.Rows(0).Item("pp_Supplier")
                p_Return = dt.Rows(0).Item("p_Return")
                pr_Sale = dt.Rows(0).Item("pr_Sale")
                pr_Purchase = dt.Rows(0).Item("pr_Purchase")
                pr_Edit = dt.Rows(0).Item("pr_Edit")
                pr_Record = dt.Rows(0).Item("pr_Record")
                p_InOut = dt.Rows(0).Item("p_InOut")
                pio_In = dt.Rows(0).Item("pio_In")
                pio_Out = dt.Rows(0).Item("pio_Out")
                pio_Fix = dt.Rows(0).Item("pio_Fix")
                p_Balance = dt.Rows(0).Item("p_Balance")
                pb_SP = dt.Rows(0).Item("pb_SP")
                pb_CS = dt.Rows(0).Item("pb_CS")
                pb_IO = dt.Rows(0).Item("pb_IO")
                pb_PL = dt.Rows(0).Item("pb_PL")
                p_Setting = dt.Rows(0).Item("p_Setting")
                ps_rePrint = dt.Rows(0).Item("ps_rePrint")
                ps_edSale = dt.Rows(0).Item("ps_EdSale")
                pb_SP_S = dt.Rows(0).Item("pb_SP_S")
                pb_SP_P = dt.Rows(0).Item("pb_SP_P")
                pb_SP_St = dt.Rows(0).Item("pb_SP_St")
                pb_CS_C = dt.Rows(0).Item("pb_CS_C")
                pb_CS_S = dt.Rows(0).Item("pb_CS_S")
                pb_IO_In = dt.Rows(0).Item("pb_IO_In")
                pb_IO_Out = dt.Rows(0).Item("pb_IO_Out")
                pb_PL_PL = dt.Rows(0).Item("pb_PL_PL")
                pb_PL_BL = dt.Rows(0).Item("pb_PL_BL")
                p_Set_Info = dt.Rows(0).Item("p_Set_Info")
                p_Set_Ac = dt.Rows(0).Item("p_Set_Ac")
                p_Set_Add = dt.Rows(0).Item("p_Set_Add")
                p_Set_Ptr = dt.Rows(0).Item("p_Set_Ptr")
                p_Set_Log = dt.Rows(0).Item("p_Set_Log")
                p_Set_Paid = dt.Rows(0).Item("p_Set_Paid")
                p_Set_Per = dt.Rows(0).Item("p_Set_Per")
                p_SC_IO = dt.Rows(0).Item("p_SC_IO")
                pb_SP_S_Prt = dt.Rows(0).Item("pb_SP_S_Prt")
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
        If SrvCloud = "f" Then
            Dim ds As New DataSet
            ds = New DataSet()
            Dim da As SqlDataAdapter
            Dim str As String = "Select Top(1) D.u1Name,D.u2Name,D.u3Name,D.u4Name,D.u1Qty,D.u2Qty,D.u3Qty,D.u4Qty From TblSaleUnit As D "
            Dim strQuery As String = " Where sUName = N'" & s_UName & "'"
            da = New SqlDataAdapter(str & strQuery, conn)
            da.Fill(ds, "A")
            dt = ds.Tables("A")
        Else
            Dim ds As New DataSet 'TblSaleUnit ကို sqlite offline က ယူရန်
            ds = New DataSet()
            Dim da As SQLiteDataAdapter
            Dim str As String = "Select D.u1Name,D.u2Name,D.u3Name,D.u4Name,D.u1Qty,D.u2Qty,D.u3Qty,D.u4Qty From TblSaleUnit As D "
            Dim strQuery As String = " Where UPPER(sUName) = UPPER('" & s_UName & "') LIMIT 1"
            da = New SQLiteDataAdapter(str & strQuery, con_off)
            da.Fill(ds, "A")
            dt = ds.Tables("A")
        End If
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
