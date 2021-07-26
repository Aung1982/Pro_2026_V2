Imports System.Data
Imports System.Data.Common
Imports System.IO
Imports System.Drawing.Drawing2D
Imports System.Data.SqlClient
Imports System.Runtime.InteropServices
Imports System.Drawing.Printing
Module Global_Function
    Public Intr_Condi As Boolean ' = False
    'Public Stock_Table As DataTable = Nothing
    Public Sup_Table As DataTable = Nothing
    'Public Cust_Table As DataTable = Nothing
    'Public StockSale_Table As DataTable = Nothing
    'Public Services_Table As DataTable = Nothing
    Public About_Table As DataTable = Nothing
    Public AboutOut_Table As DataTable = Nothing
    Public Satff_Table As DataTable = Nothing

    'Public Counter_Table As DataTable = Nothing
    Public User_Table As DataTable = Nothing

    Public Std_Currency As String = ""
    Public RegKey As String '= "AA"
    Public SrvAddress As String
    Public DbName As String
    Public RegPhNo As String
    Public RegPhNo2 As String
    Public RegAcNo As String

    Public Currency_Rate As Double
    Public Currency_AID As Integer
    Public PurchaseRtnOR_Sale As Boolean

    Public LoginUser As String
    Public LoginLevel As String
    Public LoginStore As String
    Public LoginCounter As String
    Public LoginDate As Date
    Public LoginExpDate As Date
    Public LoginStVrNo As String
    'Permission

    Public p_Sale As Integer = 1
    Public ps_Sale As Integer = 1
    Public ps_Draft As Integer = 1
    Public ps_Transfer As Integer = 1

    Public p_Purchase As Integer = 1
    Public pp_Purchase As Integer = 1
    Public pp_Draft As Integer = 1
    Public pp_Supplier As Integer = 1

    Public p_Return As Integer = 1
    Public pr_Sale As Integer = 1
    Public pr_Purchase As Integer = 1
    Public pr_Edit As Integer = 1
    Public pr_Record As Integer = 1

    Public p_InOut As Integer = 1
    Public pio_In As Integer = 1
    Public pio_Out As Integer = 1
    Public pio_Fix As Integer = 1

    Public p_Balance As Integer = 1
    Public pb_SP As Integer = 1
    Public pb_CS As Integer = 1
    Public pb_IO As Integer = 1
    Public pb_PL As Integer = 1

    Public p_Setting As Integer = 1
    'Permission End

    'Print Xml 
    Public x_ComPort As Integer
    Public x_BuadRate As Integer
    Public x_PrinterName As String
    'Public x_PrtPreview As Boolean
    'Public x_VouType As String
    Public x_A5Middle As Integer
    Public x_SName As String
    Public x_SType As String
    Public x_SAddress As String
    Public x_SPhNo As String
    Public x_SeMail As String
    Public Config_JustifyPrinter As Integer

    Public x_SRemark As String
    Public x_CrPrintVrSize As String
    Public x_CrPrintPreview As Boolean

    Public x_Shpinfo As String
    Public x_ShpName As String
    Public x_VrNo As Boolean
    Public x_VrDate As Boolean
    'Public St_itmBarcode As Integer
    'Public St_NoitmBarcode As Integer
    Public St_itmPackSize As Integer
    Public St_NumSalePrice As Integer

    Public St_InSale As Integer
    Public St_InCustomer As Integer
    Public St_InOther As Integer
    Public St_OutPurchase As Integer
    Public St_OutSupplier As Integer
    Public St_OutOther As Integer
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
    'Public Sub Get_User()
    '    Try
    '        'TblLogin (UserName
    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet
    '        Dim Qry As String = "Select DISTINCT UserName from TblLogin As S Where rKey = '" & RegKey & "'"
    '        da = New SqlDataAdapter(Qry, conn)
    '        da.Fill(ds, "E")
    '        User_Table = ds.Tables("E")
    '    Catch ex As Exception
    '    End Try
    'End Sub
    'Public Sub Get_Counter()
    '    Try
    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet
    '        Dim Qry As String = "Select DISTINCT Counter from TblCounter As S Where rKey = '" & RegKey & "'"
    '        da = New SqlDataAdapter(Qry, conn)
    '        da.Fill(ds, "E")
    '        Counter_Table = ds.Tables("E")
    '    Catch ex As Exception
    '    End Try
    'End Sub
    'End Print Xml
    Public Sub LoadRegXml()
        Dim IniFileConfig As New IniFile
        IniFileConfig.Load(Application.StartupPath & "\RegConfig.ini")
        RegKey = IniFileConfig.GetSection("CONFIG").GetKey("RegKey").Value
        DbName = IniFileConfig.GetSection("CONFIG").GetKey("DbName ").Value
        SrvAddress = IniFileConfig.GetSection("CONFIG").GetKey("SrvAddress").Value
        RegPhNo = IniFileConfig.GetSection("CONFIG").GetKey("RegPhNo").Value
        RegPhNo2 = IniFileConfig.GetSection("CONFIG").GetKey("RegPhNo2").Value
    End Sub
    Public Sub LoadIniPrintXml()
        Dim IniFileConfig As New IniFile
        IniFileConfig.Load(Application.StartupPath & "\Config.ini")

        x_ComPort = IniFileConfig.GetSection("CONFIG").GetKey("ComPort").Value
        x_BuadRate = IniFileConfig.GetSection("CONFIG").GetKey("BuadRate ").Value
        x_PrinterName = IniFileConfig.GetSection("CONFIG").GetKey("PrinterName").Value
        'x_VouType = IniFileConfig.GetSection("CONFIG").GetKey("VouType").Value
        x_A5Middle = IniFileConfig.GetSection("CONFIG").GetKey("A5Middle").Value
        x_SName = IniFileConfig.GetSection("CONFIG").GetKey("SName").Value
        x_SType = IniFileConfig.GetSection("CONFIG").GetKey("SType").Value
        x_SAddress = IniFileConfig.GetSection("CONFIG").GetKey("SAddress").Value
        x_SPhNo = IniFileConfig.GetSection("CONFIG").GetKey("SPhNo").Value
        x_SeMail = IniFileConfig.GetSection("CONFIG").GetKey("SeMail").Value
        x_SRemark = IniFileConfig.GetSection("CONFIG").GetKey("SRemark").Value

        x_CrPrintVrSize = IniFileConfig.GetSection("CONFIG").GetKey("CrPrintVrSize").Value
        x_CrPrintPreview = IniFileConfig.GetSection("CONFIG").GetKey("CrPrintPreview").Value

        x_VrDate = IniFileConfig.GetSection("CONFIG").GetKey("VrDate").Value
        x_VrNo = IniFileConfig.GetSection("CONFIG").GetKey("VrInVr").Value
        x_ShpName = IniFileConfig.GetSection("CONFIG").GetKey("ShpName").Value
        x_Shpinfo = IniFileConfig.GetSection("CONFIG").GetKey("ShpInfo").Value
        Config_JustifyPrinter = IniFileConfig.GetSection("CONFIG").GetKey("JustifyPrinter").Value
    End Sub
    Private Sub SaveXmlConFig()
        Dim IniFileConfig As New IniFile
        IniFileConfig.Load(Application.StartupPath & "\Config.ini")

        IniFileConfig.SetKeyValue("CONFIG", "ComPort", x_ComPort)
        IniFileConfig.SetKeyValue("CONFIG", "BuadRate", x_BuadRate)
        IniFileConfig.SetKeyValue("CONFIG", "PrinterName", x_PrinterName)
        'IniFileConfig.SetKeyValue("CONFIG", "VouType", x_VouType)
        IniFileConfig.SetKeyValue("CONFIG", "A5Middle", x_A5Middle)
        IniFileConfig.SetKeyValue("CONFIG", "SName", x_SName)
        IniFileConfig.SetKeyValue("CONFIG", "SType", x_SType)
        IniFileConfig.SetKeyValue("CONFIG", "SAddress", x_SAddress)
        IniFileConfig.SetKeyValue("CONFIG", "SPhNo", x_SPhNo)
        IniFileConfig.SetKeyValue("CONFIG", "SeMail", x_SeMail)
        IniFileConfig.SetKeyValue("CONFIG", "SRemark", x_SRemark)
        IniFileConfig.SetKeyValue("CONFIG", "CrPrintVrSize", x_CrPrintVrSize)
        IniFileConfig.SetKeyValue("CONFIG", "CrPrintPreview", x_CrPrintPreview)

        IniFileConfig.SetKeyValue("CONFIG", "VrDate", x_VrDate)
        IniFileConfig.SetKeyValue("CONFIG", "VrInVr", x_VrNo)
        IniFileConfig.SetKeyValue("CONFIG", "ShpName", x_ShpName)
        IniFileConfig.SetKeyValue("CONFIG", "ShpInfo", x_Shpinfo)
        '
        IniFileConfig.SetKeyValue("CONFIG", "JustifyPrinter", Config_JustifyPrinter)
        IniFileConfig.Save(Application.StartupPath & "\Config.ini")
    End Sub
    Public Sub GetAppSetting()
        'TblAppSett AID,IDate,Currency,NumSale,ItmBCode,NoItmBCode,NoItmBCodePack,InSale,InCustomer,InOther,OutPurchase,OutSupplier,OutOther,rKey
        Dim da As SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        da = New SqlClient.SqlDataAdapter("Select Top(1) Currency,NumSale,ItmBCode,NoItmBCode,NoItmBCodePack,ISNULL(InSale,0) As InSale,ISNULL(InCustomer,0) As InCustomer,ISNULL(InOther,0) As InOther,ISNULL(OutPurchase,0) As OutPurchase,ISNULL(OutSupplier,0) As OutSupplier,ISNULL(OutOther,0) As OutOther From TblAppSett Where rKey = '" & RegKey & "'", conn)
        ds = New DataSet()
        da.Fill(ds, "Cat")
        If ds.Tables("Cat").Rows().Count > 0 Then
            Std_Currency = ds.Tables("Cat").Rows(0).Item("Currency").ToString
            St_NumSalePrice = ds.Tables("Cat").Rows(0).Item("NumSale")

            'St_itmBarcode = ds.Tables("Cat").Rows(0).Item("ItmBCode")
            St_itmPackSize = ds.Tables("Cat").Rows(0).Item("NoItmBCode")
            'St_itmPackSize = ds.Tables("Cat").Rows(0).Item("NoItmBCodePack")

            St_InSale = ds.Tables("Cat").Rows(0).Item("InSale")
            St_InCustomer = ds.Tables("Cat").Rows(0).Item("InCustomer")
            St_InOther = ds.Tables("Cat").Rows(0).Item("InOther")
            St_OutPurchase = ds.Tables("Cat").Rows(0).Item("OutPurchase")
            St_OutSupplier = ds.Tables("Cat").Rows(0).Item("OutSupplier")
            St_OutOther = ds.Tables("Cat").Rows(0).Item("OutOther")
        Else
            Std_Currency = ""
            St_NumSalePrice = 2

            'St_itmBarcode = 0
            St_itmPackSize = 0
            'St_itmPackSize = 0

            St_InSale = 1
            St_InCustomer = 1
            St_InOther = 1
            St_OutPurchase = 0
            St_OutSupplier = 0
            St_OutOther = 0
        End If
    End Sub
    Public Sub Get_AboutTitle()
        Try
            Dim da As SqlDataAdapter
            Dim ds As New DataSet

            Dim Qry As String = "Select DISTINCT Abt from TblBalance As S Where rKey = '" & RegKey & "' and InAmt > 0 and  CAID = 0 and SAID = 0 and Edit_Std = 0"
            da = New SqlDataAdapter(Qry, conn)
            da.Fill(ds, "E")
            Dim R As DataRow = ds.Tables("E").NewRow
            R("Abt") = ""
            ds.Tables("E").Rows.InsertAt(R, 0)
            About_Table = ds.Tables("E")
        Catch ex As Exception
        End Try
    End Sub
    Public Sub Get_AboutTitleOut()
        Try
            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            Dim Qry As String = "Select DISTINCT Abt from TblBalance  Where rKey = '" & RegKey & "' and (OutAmt > 0 or  OutAmtC > 0) and  CAID =0 and SAID =0 and Edit_Std = 0"
            da = New SqlDataAdapter(Qry, conn)
            da.Fill(ds, "E")
            Dim R As DataRow = ds.Tables("E").NewRow
            R("Abt") = ""
            ds.Tables("E").Rows.InsertAt(R, 0)
            AboutOut_Table = ds.Tables("E")
        Catch ex As Exception
        End Try
    End Sub

    'Public Sub Get_Customer()
    '    Try
    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet
    '        Dim Q1 As String = "((ISNULL((Select  Sum((D.Price + ISNULL(Tax,0) - ISNULL(Discount,0)) * D.Qty) As Amt from TblSale As D where D.CID = S.AID and rKey = '" & RegKey & "' Group By D.CID),0) + S.OAmt) "
    '        Q1 = Q1 & " - ISNULL((Select Sum(InAmt) from TblBalance As D1 where D1.CAID = S.AID and rKey = '" & RegKey & "' Group By D1.CAID),0)) As Amt"
    '        Dim Qry As String = "Select AID,CName,PhNo,Address,OAmt," & Q1 & " from TblCProfile As S Where rKey = '" & RegKey & "' Order By AID DESC"
    '        da = New SqlDataAdapter(Qry, conn)
    '        da.Fill(ds, "E")
    '        Dim R As DataRow = ds.Tables("E").NewRow
    '        R("AID") = 0
    '        R("CName") = ""
    '        R("PhNo") = ""
    '        R("Address") = ""
    '        R("OAmt") = 0
    '        R("Amt") = 0
    '        ds.Tables("E").Rows.InsertAt(R, 0)
    '        Cust_Table = ds.Tables("E")
    '    Catch ex As Exception
    '    End Try
    'End Sub
    'Public Sub Get_Staff()
    '    Try
    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet
    '        '' TblStfProfile AID, CName, PhNo, Address,  rKey
    '        'TblStfData AID,StfAID,IDate,Abt,InAmt,OutAmt,Remark,Store,Blc_Std,rKey
    '        Dim Q1 As String = "(ISNULL((Select  Sum(InAmt) As Amt from TblStfData As D where D.StfAID = S.AID and rKey = '" & RegKey & "'  Group By D.StfAID),0) "
    '        Q1 = Q1 & " - ISNULL((Select  Sum(OutAmt) As Amt from TblStfData As D where D.StfAID = S.AID  and rKey = '" & RegKey & "' Group By D.StfAID),0)) As Amt"
    '        Dim Qry As String = "Select AID,CName,PhNo,Address," & Q1 & " from TblStfProfile As S Where rKey = '" & RegKey & "' Order By AID DESC"
    '        da = New SqlDataAdapter(Qry, conn)
    '        da.Fill(ds, "E")
    '        Satff_Table = ds.Tables("E")
    '    Catch ex As Exception
    '    End Try
    'End Sub

    'Public Sub Get_Store()
    '    Try
    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet
    '        Dim Qry As String = "Select DISTINCT Store from TblStore As S Where rKey = '" & RegKey & "'"
    '        da = New SqlDataAdapter(Qry, conn)
    '        da.Fill(ds, "E")
    '        Dim R As DataRow = ds.Tables("E").NewRow
    '        R("Store") = ""
    '        ds.Tables("E").Rows.InsertAt(R, 0)
    '        Store_Table = ds.Tables("E")
    '    Catch ex As Exception
    '    End Try
    'End Sub
    'Public Sub Get_StockSaleData()
    '    Try
    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet
    '        'TblStock (Barcode,StockName,Catg,Qty,SPrice1,SPrice2,SPrice3,SPrice4,DSP1,DSP2,DSP3,DSP4,Reorder,Store,UName,rKey
    '        'TblPurchase (IDate,VNo,Barcode,StockName,Catg,Qty,Price,Store,AVrID,UName,Remark,SID,rKey

    '        Dim Qry As String = "Select Barcode,StockName,Catg,ISNULL(SPrice1,0) As SPrice1,ISNULL(SPrice2,0) As SPrice2,ISNULL(SPrice3,0) As SPrice3,ISNULL(SPrice4,0) As SPrice4,"
    '        Qry = Qry & "ISNULL(FSPrice1,0) As FSPrice1,ISNULL(FSPrice2,0) As FSPrice2,ISNULL(FSPrice3,0) As FSPrice3,ISNULL(FSPrice4,0) As FSPrice4,"
    '        Qry = Qry & "ISNULL(PkSale1,0) As PkSale1,ISNULL(PkSale2,0) As PkSale2,ISNULL(PkSale3,0) As PkSale3,ISNULL(PkSale4,0) As PkSale4,"
    '        Qry = Qry & "ISNULL(FPkSale1,0) As FPkSale1,ISNULL(FPkSale2,0) As FPkSale2,ISNULL(FPkSale3,0) As FPkSale3,ISNULL(FPkSale4,0) As FPkSale4,"
    '        Qry = Qry & "ISNULL(D1,0) As D1,ISNULL(D2,0) As D2,ISNULL(D3,0) As D3,ISNULL(D4,0) As D4,Reorder,Store,UName,CrStd,Qty,ISNULL(PackSize,0) As PackSize From TblStock As S Where rKey = '" & RegKey & "'"

    '        da = New SqlDataAdapter(Qry, conn)
    '        da.Fill(ds, "E")
    '        StockSale_Table = ds.Tables("E")
    '    Catch ex As Exception
    '    End Try
    'End Sub
    'Public Sub Get_StockData() 'ByVal Sto As String)
    '    Try
    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet

    '        Dim QQ As String = "Catg,Reorder,UName,Store,"
    '        'QQ = QQ & "PkSale1,PkSale2,PkSale3,PkSale4,FPkSale1,FPkSale2,FPkSale3,FPkSale4,DSP1,DSP2,DSP3,DSP4,"
    '        QQ = QQ & "ISNULL(SPrice1,0) As SPrice1,ISNULL(SPrice2,0) As SPrice2,ISNULL(SPrice3,0) As SPrice3,ISNULL(SPrice4,0) As SPrice4,"
    '        QQ = QQ & "ISNULL(FSPrice1,0) As FSPrice1,ISNULL(FSPrice2,0) As FSPrice2,ISNULL(FSPrice3,0) As FSPrice3,ISNULL(FSPrice4,0) As FSPrice4,"
    '        QQ = QQ & "ISNULL(PkSale1,0) As PkSale1,ISNULL(PkSale2,0) As PkSale2,ISNULL(PkSale3,0) As PkSale3,ISNULL(PkSale4,0) As PkSale4,"
    '        QQ = QQ & "ISNULL(FPkSale1,0) As FPkSale1,ISNULL(FPkSale2,0) As FPkSale2,ISNULL(FPkSale3,0) As FPkSale3,ISNULL(FPkSale4,0) As FPkSale4,"
    '        QQ = QQ & "ISNULL(D1,0) As D1,ISNULL(D2,0) As D2,ISNULL(D3,0) As D3,ISNULL(D4,0) As D4,ISNULL(DSP1,0) As DSP1,ISNULL(DSP2,0) As DSP2,ISNULL(DSP3,0) As DSP3,ISNULL(DSP4,0) As DSP4,"

    '        Dim Q8 As String = "ISNULL((Select Top(1) D.Price from TblPurchase As D where D.Barcode = S.Barcode and rKey = '" & RegKey & "' Order By AID DESC),0) As Price,"
    '        Q8 = Q8 & "ISNULL((Select Top(1) D.FPrice from TblPurchase As D where D.Barcode = S.Barcode and rKey = '" & RegKey & "'  Order By AID DESC),0) As FPrice,"
    '        Dim Qry As String = "Select " & QQ & Q8 & "StockName,CrStd,PackSize,Barcode From TblStock As S Where rKey = '" & RegKey & "'"

    '        da = New SqlDataAdapter(Qry, conn)
    '        da.Fill(ds, "E")
    '        Stock_Table = ds.Tables("E")
    '    Catch ex As Exception
    '    End Try
    'End Sub

    Public Sub Get_Supllier()
        Try
            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            'TblStock (Barcode,StockName,Catg,Qty,SPrice1,SPrice2,SPrice3,SPrice4,DSP1,DSP2,DSP3,DSP4,Reorder,Store,UName,rKey
            'TblPurchase (IDate,VNo,Barcode,StockName,Catg,Qty,Price,Store,AVrID,UName,Remark,SID,rKey
            '   'TblBalance AID,IDate,VNo,InAmt,OutAmt,InAmtC,OutAmtC,DisAmt,DisAmtC,SAID,CAID,Abt,Remark,CrAID,CrRate,rKey
            'TblSProfile FAmt
            Dim Q1 As String = "((ISNULL((Select  Sum(D.Price * D.Qty) As Amt from TblPurchase As D where D.SID = S.AID and rKey = '" & RegKey & "'  Group By D.SID),0) + S.OAmt) "
            Q1 = Q1 & " - ISNULL((Select Sum(OutAmt + DisAmt) from TblBalance As D1 where D1.SAID = S.AID and rKey = '" & RegKey & "'  Group By D1.SAID),0)) As Amt,"

            Q1 = Q1 & "((ISNULL((Select  Sum(D.FPrice * D.Qty) As Amt from TblPurchase As D where D.SID = S.AID and rKey = '" & RegKey & "'  Group By D.SID),0) + S.FAmt) "
            Q1 = Q1 & " - ISNULL((Select Sum(OutAmtC + DisAmtC) from TblBalance As D1 where D1.SAID = S.AID and rKey = '" & RegKey & "'  Group By D1.SAID),0)) As FrAmt"

            Dim Qry As String = "Select AID,SName,PhNo,Address,OAmt,FAmt," & Q1 & " from TblSProfile As S Where rKey = '" & RegKey & "' Order By AID DESC"
            da = New SqlDataAdapter(Qry, conn)
            da.Fill(ds, "E")

            Dim R As DataRow = ds.Tables("E").NewRow
            R("AID") = 0
            R("SName") = ""
            R("PhNo") = ""
            R("Address") = ""
            R("OAmt") = 0
            R("FAmt") = 0
            R("Amt") = 0
            R("FrAmt") = 0
            ds.Tables("E").Rows.InsertAt(R, 0)

            Sup_Table = ds.Tables("E")
        Catch ex As Exception
        End Try
    End Sub
    'Public Sub Get_Services()
    '    Try
    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet
    '        Dim Qry As String = "Select Max(Price) as Price,Max(UName) As UName,SName From TblServices As S Where rKey = '" & RegKey & "' Group By SName"
    '        da = New SqlDataAdapter(Qry, conn)
    '        da.Fill(ds, "E")
    '        Dim R As DataRow = ds.Tables("E").NewRow
    '        R("Price") = 0
    '        R("UName") = ""
    '        R("SName") = ""
    '        ds.Tables("E").Rows.InsertAt(R, 0)
    '        Services_Table = ds.Tables("E")
    '    Catch ex As Exception
    '    End Try
    'End Sub
    'TblAppSett AID,IDate,Currency,NumSale,ItmBCode,NoItmBCode,NoItmBCodePack,InSale,InCustomer,InOther,OutPurchase,OutSupplier,OutOther,rKey
    Public Function loadPermission(ByVal UName As String, ByVal Pwd As String) As Integer
        Try
            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            Dim Sq_ As String = "Select Top(1) AID,UserName,PWD,LoginType,Mac,LogInStd,rKey,"
            Sq_ = Sq_ & "p_Sale,ps_Sale,ps_Draft,ps_Transfer,p_Purchase,pp_Purchase,pp_Draft,pp_Supplier,"
            Sq_ = Sq_ & "p_Return,pr_Sale,pr_Purchase,pr_Edit,pr_Record,p_InOut,pio_In,pio_Out,pio_Fix,"
            Sq_ = Sq_ & "p_Balance,pb_SP,pb_CS,pb_IO,pb_PL,p_Setting from TblLogin Where rKey = '" & RegKey & "' and UserName = N'" & UName & "' and LoginType = 'PC' and LogInStd = '0' and PWD = N'" & Pwd & "'"
            da = New SqlDataAdapter(Sq_, conn)
            da.Fill(ds, "E")
            If ds.Tables("E").Rows().Count > 0 Then
                '.Columns(1).DataPropertyName = "UserName"
                '.Columns(2).DataPropertyName = "PWD"
                '.Columns(3).DataPropertyName = "LoginType"
                '.Columns(4).DataPropertyName = "LogInStd"
                '.Columns(5).DataPropertyName = "AID"
                'p_Sale,ps_Sale,ps_Draft,ps_Transfer,
                p_Sale = ds.Tables("E").Rows(0).Item("p_Sale")
                ps_Sale = ds.Tables("E").Rows(0).Item("ps_Sale")
                ps_Draft = ds.Tables("E").Rows(0).Item("ps_Draft")
                ps_Transfer = ds.Tables("E").Rows(0).Item("ps_Transfer")

                'p_Purchase,pp_Purchase,pp_Draft,pp_Supplier,
                p_Purchase = ds.Tables("E").Rows(0).Item("p_Purchase")
                pp_Purchase = ds.Tables("E").Rows(0).Item("pp_Purchase")
                pp_Draft = ds.Tables("E").Rows(0).Item("pp_Draft")
                pp_Supplier = ds.Tables("E").Rows(0).Item("pp_Supplier")
                'p_Return,pr_Sale,pr_Purchase,pr_Edit,pr_Record,
                p_Return = ds.Tables("E").Rows(0).Item("p_Return")
                pr_Sale = ds.Tables("E").Rows(0).Item("pr_Sale")
                pr_Purchase = ds.Tables("E").Rows(0).Item("pr_Purchase")
                pr_Edit = ds.Tables("E").Rows(0).Item("pr_Edit")
                pr_Record = ds.Tables("E").Rows(0).Item("pr_Record")
                'p_InOut,pio_In,pio_Out,pio_Fix,
                p_InOut = ds.Tables("E").Rows(0).Item("p_InOut")
                pio_In = ds.Tables("E").Rows(0).Item("pio_In")
                pio_Out = ds.Tables("E").Rows(0).Item("pio_Out")
                pio_Fix = ds.Tables("E").Rows(0).Item("pio_Fix")
                'p_Balance,pb_SP,pb_CS,pb_IO,pb_PL,
                p_Balance = ds.Tables("E").Rows(0).Item("p_Balance")
                pb_SP = ds.Tables("E").Rows(0).Item("pb_SP")
                pb_CS = ds.Tables("E").Rows(0).Item("pb_CS")
                pb_IO = ds.Tables("E").Rows(0).Item("pb_IO")
                pb_PL = ds.Tables("E").Rows(0).Item("pb_PL")
                'p_Setting
                p_Setting = ds.Tables("E").Rows(0).Item("p_Setting")
                Return ds.Tables("E").Rows(0).Item("AID")
            Else
                Return 0
            End If
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Return 0
        End Try
    End Function
    Public Function LoadOpening(ByVal sq As String, ByVal St As String) As Double
        Dim da7 As SqlDataAdapter
        Dim ds7 As New DataSet
        Dim Sq_InOut As String = "Select ISNULL(Sum(ISNULL(OutAmt,0) - ISNULL(DisAmt,0)),0) As OAmt,ISNULL(Sum((ISNULL(OutAmtC,0) * ISNULL(CrRate,0)) - (ISNULL(DisAmtC,0) * ISNULL(CrRate,0))),0) As OAmtC,"
        Sq_InOut = Sq_InOut & "ISNULL(Sum(ISNULL(InAmt,0) - ISNULL(DisAmt,0)),0) As IAmt from TblBalance  As S Where rKey = '" & RegKey & "' and Store = N'" & St & "'"
        da7 = New SqlDataAdapter(Sq_InOut & sq, conn)
        da7.Fill(ds7, "E")
        If ds7.Tables("E").Rows().Count > 0 Then
            Return (ds7.Tables("E").Rows(0).Item("IAmt") - (ds7.Tables("E").Rows(0).Item("OAmt") + ds7.Tables("E").Rows(0).Item("OAmtC")))
            'AddDGV("အခြားထွက်ငွေပေါင်း", ds7.Tables("E").Rows(0).Item("OAmt"), St_2)
            'AddDGV("အခြားထွက်ငွေပေါင်း (C)", ds7.Tables("E").Rows(0).Item("OAmtC"), St_2)
            'AddDGV("အခြားဝင်ငွေပေါင်း", ds7.Tables("E").Rows(0).Item("IAmt"), St_2)
        Else
            Return 0
        End If
    End Function
End Module
