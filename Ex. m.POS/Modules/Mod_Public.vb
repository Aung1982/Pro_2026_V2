Imports System.Data.SqlClient
Module Mod_Public
    'TblPurchase (IDate,VNo,Barcode,StockName,Catg,Qty,Price,Store,SID,rKey)
    ' INTO TblStock (Barcode,StockName,Catg,Qty,SPrice1,SPrice2,Reorder,Store,rKey
    Public Sub Db_Updating()
        'CName
        If Chk_Db("SELECT Top(1) CName FROM TblSSaveDraft") = False Then
            If CreateTBL("ALTER TABLE TblSSaveDraft ADD CName nvarchar(50)") = False Then
                MsgBox("Erorr")
                End
            End If
        End If

        'If Chk_Db("SELECT Top(1) blAID FROM TblCounterInOut") = False Then
        '    If CreateTBL("ALTER TABLE TblCounterInOut ADD blAID int") = False Then
        '        MsgBox("Erorr")
        '        End
        '    End If
        'End If

        'If Chk_Db("SELECT Top(1) PkSale1 FROM TblPSaveDraft") = False Then
        '    If CreateTBL("ALTER TABLE TblPSaveDraft ADD PkSale1 float,PkSale2 float,PkSale3 float,PkSale4 float,PackingSize float") = False Then
        '        MsgBox("Erorr")
        '        End
        '    End If
        'End If
        'If Chk_Db("SELECT Top(1) CrStd FROM TblPSaveDraft") = False Then
        '    If CreateTBL("ALTER TABLE TblPSaveDraft ADD CrStd int") = False Then
        '        MsgBox("Erorr")
        '        End
        '    End If
        'End If

        'If Chk_Db("SELECT Top(1) PkSale1 FROM TblStock") = False Then
        '    If CreateTBL("ALTER TABLE TblStock ADD PkSale1 float,PkSale2 float,PkSale3 float,PkSale4 float,FPkSale1 float,FPkSale2 float,FPkSale3 float,FPkSale4 float,PackSize float") = False Then
        '        MsgBox("Erorr")
        '        End
        '    Else
        '        CreateTBL("Update TblStock Set PkSale1 = 0,PkSale2 = 0,PkSale3 = 0,PkSale4 = 0,FPkSale1 = 0,FPkSale2 = 0,FPkSale3 = 0,FPkSale4 = 0,PackSize = 0")
        '    End If
        'End If

        'If Chk_Db("SELECT Top(1) AID FROM TblAppSett") = False Then
        '    Dim CrSql_ As String = "CREATE TABLE TblAppSett (AID int IDENTITY,IDate SmallDateTime,NumSale int,Currency nvarchar(50),ItmBCode int,NoItmBCode int,NoItmBCodePack int,"
        '    CrSql_ = CrSql_ & "InSale int,InCustomer int,InOther int,OutPurchase int,OutSupplier int,OutOther int,rKey nvarchar(50))"
        '    If CreateTBL(CrSql_) = False Then
        '        MsgBox("Erorr")
        '        End
        '    End If
        'End If

        'If Chk_Db("SELECT Top(1) VcFc FROM TblBalance") = False Then
        '    If CreateTBL("ALTER TABLE TblBalance ADD VcFc int,Hr int") = False Then
        '        MsgBox("Erorr")
        '        End
        '        'Else
        '        '    CreateTBL("Update TblStore Set StartNum = 0")
        '    End If
        'End If

        'If Chk_Db("SELECT Top(1) pSize FROM TblSSaveDraft") = False Then
        '    If CreateTBL("ALTER TABLE TblSSaveDraft ADD pSize float") = False Then
        '        MsgBox("Erorr")
        '        End
        '    End If
        'End If

        'If Chk_Db("SELECT Top(1) AID FROM TblCounter") = False Then
        '    If CreateTBL("CREATE TABLE TblCounter " + "(Counter nvarchar(50),AID int IDENTITY,rKey nvarchar(50))") = False Then
        '        MsgBox("Erorr")
        '        End
        '    End If
        'End If
        ''TblCounter AID,Counter,rKey
        'If Chk_Db("SELECT Top(1) AID FROM TblCounterInOut") = False Then
        '    If CreateTBL("CREATE TABLE TblCounterInOut " + "(AID int IDENTITY,CtrAID int,InAmt float,OutAmt float,IDate smalldatetime,Abt nvarchar(MAX),Remark nvarchar(MAX),Usr nvarchar(50),rKey nvarchar(50))") = False Then
        '        MsgBox("Erorr")
        '        End
        '    End If
        'End If
        ''TblCounterInOut AID,IDate,CtrAID,InAmt,OutAmt,Abt,Remark,rKey
        'If Chk_Db("SELECT Top(1) AID FROM TbFixedAccess") = False Then
        '    If CreateTBL("CREATE TABLE TbFixedAccess (AID int IDENTITY,IDate smalldatetime,Store nvarchar(50),Title nvarchar(500),PrdMonth float,LstDate smalldatetime,Amount float,PerAmt float,Remark nvarchar(MAX),rKey nvarchar(50))") = False Then
        '        MsgBox("Erorr")
        '        End
        '    End If
        'End If
        ''Dim Sq_ As String = " AID, UserName, Pwd, ULevel, Store, rKey, RegPhNo, ExpDate, TopUpList, LoginType, Mac, LogInStd, p_Purchase, p_Sale, p_SaleEditPrice, p_Setting, p_RptStock, p_RptPurchase, p_RptSale, p_RptCCrdList, "
        ''Sq_ = Sq_ & "p_RptCCrdDetails, p_RptSCrdList, p_RptSCrdDetails, p_RptOthInOut, p_RptStaff, p_RptStaffDetails, p_RptProfit, p_RptReport, p_RtnSale, p_RtnPurchase, p_RtnEditStock, p_RtnRcd, p_AccIn, p_AccOut, p_RptSBalance,Counter"

        ''TblSSaveDraft ,DpyQty,Total
        'If Chk_Db("SELECT Top(1) DpyQty FROM TblSSaveDraft") = False Then
        '    If CreateTBL("ALTER TABLE TblSSaveDraft ADD DpyQty float,Total float,DpyPrice float") = False Then
        '        MsgBox("Erorr")
        '        End
        '    End If
        'End If
        'If Chk_Db("SELECT Top(1) Total FROM TblPSaveDraft") = False Then
        '    If CreateTBL("ALTER TABLE TblPSaveDraft ADD Total float") = False Then
        '        MsgBox("Erorr")
        '        End
        '    End If
        'End If

        ''TblAccount AID,UserName,Pwd,RegPhNo1,RegPhNo2,ExpDate,LoginType,Mac,LogInStd,rKey
        'If Chk_Db("SELECT Top(1) AID FROM TblAccount") = False Then
        '    If CreateTBL("CREATE TABLE TblAccount " + "(AID int IDENTITY,UserName nvarchar(100),Pwd nvarchar(100),ExpDate smalldatetime,LoginType nvarchar(50),Mac nvarchar(50),LogInStd int,rKey nvarchar(50))") = False Then
        '        MsgBox("Erorr")
        '        End
        '    End If
        'End If
        'If Chk_Db("SELECT Top(1) AID FROM TblLogin") = False Then
        '    Dim Sq As String = "p_Sale int,ps_Sale int,ps_Draft int,ps_Transfer int,"
        '    Sq = Sq & "p_Purchase int,pp_Purchase int,pp_Draft int,pp_Supplier int,"
        '    Sq = Sq & "p_Return int,pr_Sale int,pr_Purchase int,pr_Edit int,pr_Record int,"
        '    Sq = Sq & "p_InOut int,pio_In int,pio_Out int,pio_Fix int,"
        '    Sq = Sq & "p_Balance int,pb_SP int,pb_CS int,pb_IO int,pb_PL int,p_Setting int"
        '    If CreateTBL("CREATE TABLE TblLogin " + "(AID int IDENTITY,UserName nvarchar(100),PWD nvarchar(100),Mac nvarchar(50),LogInStd int,LoginType nvarchar(50),rKey nvarchar(50)," & Sq & ")") = False Then
        '        MsgBox("Erorr")
        '        End
        '    End If
        'End If
        ''TblAppSett SET ShopImg
        'If Chk_Db("SELECT Top(1) ShopImg FROM TblAppSett") = False Then
        '    If CreateTBL("ALTER TABLE TblAppSett ADD ShopImg image") = False Then
        '        MsgBox("Erorr")
        '        End
        '    End If
        'End If
        'TblLogin AID,ChrName,PWD,LoginType,Mac,LogInStd,rKey
        'p_Sale,ps_Sale,ps_Draft,ps_Transfer,
        'p_Purchase,pp_Purchase,pp_Draft,pp_Supplier,
        'p_Return,pr_Sale,pr_Purchase,pr_Edit,pr_Record,
        'p_InOut,pio_In,pio_Out,pio_Fix,
        'p_Balance,pb_SP,pb_CS,pb_IO,pb_PL,
        'p_Setting
    End Sub

    Public Sub UpdCurrentStock()
        'TblStock AID, Barcode, StockName, Catg, Qty, SPrice1, SPrice2, Reorder, Store, rKey, SPrice3, SPrice4, DSP1, DSP2, DSP3, DSP4, UName, FSPrice1, FSPrice2, FSPrice3, FSPrice4, CrStd, D1, D2, D3, D4, PkSale1, PkSale2,
        'PkSale3, PkSale4, FPkSale1, FPkSale2, FPkSale3, FPkSale4, PackSize
        'TblPurchase AID, IDate, VNo, Barcode, StockName, Catg, Qty, Price, Store, SID, rKey, Remark, AVrID, UName, FPrice, CrAID, CrRate, RQty, RDate, RQtyRcd, RDateRcd
        'TblSale AID, IDate, VNo, Barcode, StockName, Catg, Qty, Discount, Price, Store, CID, rKey, SaleType, AvAID, PPrice, UName, Tax, RQty, RDate, RQtyRcd, RDateRcd
        'TblStockTranfer AID, IDate, Barcode, StockName, Qty, Catg, FrmStore, ToStore, rKey, UName, Remark
        'TblUsgDmg AID, IDate, Barcode, StockName, Catg, Qty, SPrice, Store, rKey, PPrice, UName, Remark, U_Std


        Dim Exq_ As String = ""
        Dim Chk_ID As String = ""
        Dim da As SqlDataAdapter
        Dim ds As New DataSet
        Dim Pt1 As String = "ISNULL((Select Sum(ISNULL(Qty,0)) from TblPurchase As D Where D.Barcode = S.Barcode and D.Store = S.Store and rKey = '" & RegKey & "' Group By Barcode,Store),0)"
        Dim Pt1_1 As String = "ISNULL((Select Sum(ISNULL(Qty,0)) from TblStockTranfer As D Where D.Barcode = S.Barcode and D.FrmStore = S.Store and rKey = '" & RegKey & "'  Group By Barcode,FrmStore),0)"
        Dim Pt1_2 As String = "ISNULL((Select Sum(ISNULL(Qty,0)) from TblStockTranfer As D Where D.Barcode = S.Barcode and D.ToStore = S.Store and rKey = '" & RegKey & "'  Group By Barcode,ToStore),0)"

        Dim Pt2 As String = "ISNULL((Select Sum(ISNULL(Qty,0)) from TblSale As D Where D.Barcode = S.Barcode and D.Store = S.Store  and rKey = '" & RegKey & "' Group By Barcode,Store),0)"
        Dim Pt4 As String = "ISNULL((Select Sum(ISNULL(Qty,0)) from TblUsgDmg As D Where D.Barcode = S.Barcode and D.Store = S.Store  and rKey = '" & RegKey & "' Group By Barcode,Store),0)"
        'Dim Pt5 As String = "ISNULL((Select Sum(ISNULL(Qty,0)) from TblUsedItem As D Where D.ID = S.Item_ID and D.Station = S.Station Group By ID,Station),0)"

        Dim Exc_Sq As String = "round(((" & Pt1 & " + " & Pt1_2 & " - " & Pt1_1 & ") - (" & Pt2 & " + " & Pt4 & ")),5) As EQQty,"
        Dim dd As String = "Select " & Exc_Sq & "Barcode,Store,round(Sum(ISNULL(Qty,0)),5) As Quantity From TblStock  As S  Where rKey = '" & RegKey & "'  Group By Barcode,Store"
        da = New SqlDataAdapter(dd, conn)
        da.Fill(ds, "E")
        If ds.Tables("E").Rows().Count > 0 Then
            For j As Integer = 0 To ds.Tables("E").Rows().Count - 1
                If ds.Tables("E").Rows(j).Item("Quantity") <> ds.Tables("E").Rows(j).Item("EQQty") Then
                    Exq_ = Exq_ & "UPDATE TblStock  set Qty = '" & ds.Tables("E").Rows(j).Item("EQQty") & "' where  Barcode = N'" & ds.Tables("E").Rows(j).Item("Barcode").ToString & "' and Store = N'" & ds.Tables("E").Rows(j).Item("Store").ToString & "' and rKey = '" & RegKey & "';"
                    'Chk_ID = Chk_ID & ds.Tables("E").Rows(j).Item("Item_ID").ToString & ","
                End If
            Next
        End If
        'End If
        If Exq_ <> "" Then
            CreateTBL(Exq_)
        End If
    End Sub
End Module
