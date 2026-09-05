Imports System.Data.SQLite
Imports System.IO

Module SqLite_Mod_Public
    Public Sub Chk_SqliteDb()
        If Chk_Db_Off("SELECT AID FROM TblStock Limit 1") = False Then
            Dim Stk As String = "CREATE TABLE TblStock (AID INTEGER,Barcode TEXT, StockName TEXT,Catg TEXT,Qty float DEFAULT 0,
SPrice1 float DEFAULT 0,SPrice2 float DEFAULT 0,Reorder float DEFAULT 0,Store TEXT,SPrice3 float DEFAULT 0,
SPrice4 float DEFAULT 0,DSP1 float DEFAULT 0,DSP2 float DEFAULT 0,DSP3 float DEFAULT 0,DSP4 float DEFAULT 0,
UName TEXT,FSPrice1 float DEFAULT 0,FSPrice2 float DEFAULT 0,FSPrice3 float DEFAULT 0,FSPrice4 float DEFAULT 0,
CrStd  float DEFAULT 0,D1  float DEFAULT 0,D2  float DEFAULT 0,D3  float DEFAULT 0,D4  float DEFAULT 0,PkSale1 float DEFAULT 0,PkSale2 float DEFAULT 0,PkSale3 float DEFAULT 0,
PkSale4 float DEFAULT 0,FPkSale1 float DEFAULT 0,FPkSale2 float DEFAULT 0,FPkSale3 float DEFAULT 0,FPkSale4 float DEFAULT 0,
PackSize float DEFAULT 0,sUName TEXT,Su2Price1 float DEFAULT 0,Su2Price2 float DEFAULT 0,Su2Price3 float DEFAULT 0,
Su3Price1 float DEFAULT 0,Su3Price2 float DEFAULT 0,Su3Price3 float DEFAULT 0,Su4Price1 float DEFAULT 0,Su4Price2 float DEFAULT 0,
Su4Price3 float DEFAULT 0,FSu2Price1 float DEFAULT 0,FSu2Price2 float DEFAULT 0,FSu2Price3 float DEFAULT 0,FSu3Price1 float DEFAULT 0,
FSu3Price2 float DEFAULT 0,FSu3Price3 float DEFAULT 0,FSu4Price1 float DEFAULT 0,FSu4Price2 float DEFAULT 0,FSu4Price3 float DEFAULT 0,PkUName TEXT DEFAULT '',
SrtSName TEXT,SubCatg TEXT,BrdnName TEXT,isConversion INTEGER DEFAULT 0,isConsign INTEGER DEFAULT 0,isIMEI INTEGER DEFAULT 0,PRIMARY KEY(AID AUTOINCREMENT));"
            If CreateTBL_Off(Stk) = False Then
                MsgBox("Erorr")
                End
            End If
        End If

        If Chk_Db_Off("SELECT  AID FROM TblTitle Limit 1") = False Then
            Dim CrSql_ As String = "CREATE TABLE TblTitle (AID INTEGER,Abt TEXT,Type TEXT,PRIMARY KEY(AID AUTOINCREMENT))"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If

        If Chk_Db_Off("SELECT  AID FROM TblCfTitle Limit 1") = False Then
            Dim CrSql_ As String = "CREATE TABLE TblCfTitle (AID INTEGER,Description TEXT,Type TEXT,PRIMARY KEY(AID AUTOINCREMENT))"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If

        If Chk_Db_Off("SELECT  AID FROM TblErrLog Limit 1") = False Then
            Dim CrSql_ As String = "CREATE TABLE TblErrLog (AID INTEGER,IDate TEXT,SvData TEXT,SvData2 TEXT,PRIMARY KEY(AID AUTOINCREMENT))"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If

        If Chk_Db_Off("SELECT  AID FROM TblOffSale Limit 1") = False Then
            Dim CrSql_ As String = "CREATE TABLE TblOffSale (AID INTEGER,IDate TEXT,SvData TEXT,SvData2 TEXT,VrNo TEXT,PRIMARY KEY(AID AUTOINCREMENT))"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If

        If Chk_Db_Off("SELECT  AID FROM TblPurchasePrice Limit 1") = False Then
            Dim CrSql_ As String = "CREATE TABLE TblPurchasePrice (AID INTEGER,SName TEXT,Qty Float  DEFAULT 0,Price Float  DEFAULT 0,Store TEXT,ExpDate TEXT, PRIMARY KEY(AID AUTOINCREMENT))"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If

        'SELECT   TOP (200) AID, Barcode, Store, IMEI, rKey
        If Chk_Db_Off("SELECT  AID FROM TblStockIMEI Limit 1") = False Then
            Dim CrSql_ As String = "CREATE TABLE TblStockIMEI (AID INTEGER,Barcode TEXT,Store  TEXT,IMEI  TEXT,PRIMARY KEY(AID AUTOINCREMENT))"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If

        '  If Chk_Db_Off("SELECT  KeyName FROM ApiSetting Limit 1") = False Then
        '    Dim CrSql_ As String = "CREATE TABLE ApiSetting ( KeyName TEXT PRIMARY KEY, KeyValue TEXT)"
        '    If CreateTBL_Off(CrSql_) = False Then
        '        MsgBox("Erorr")
        '        End
        '    End If
        'End If

        If Chk_Db_Off("SELECT  AID FROM TblServices Limit 1") = False Then
            Dim CrSql_ As String = "CREATE TABLE TblServices (AID INTEGER,SName TEXT,UName TEXT,Price Float  DEFAULT 0,PRIMARY KEY(AID AUTOINCREMENT))"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If

        If Chk_Db_Off("SELECT  AID FROM TblStore Limit 1") = False Then
            Dim CrSql_ As String = "CREATE TABLE TblStore (AID INTEGER,Store TEXT,StoreStd INTEGER DEFAULT 0,StoreDate TEXT,StartVrNo TEXT,StartNum INTEGER DEFAULT 0)"
            If CreateTBL_Off(CrSql_) = False Then 'AID, Store, rKey, StoreStd, StoreDate, StartVrNo, StartNum
                MsgBox("Erorr")
                End
            End If
        End If
        'AID, CName, PhNo, Address, OAmt, rKey, Remark, limitAmt, Town, Division
        If Chk_Db_Off("SELECT  AID FROM TblCProfile Limit 1") = False Then
            Dim CrSql_ As String = "CREATE TABLE TblCProfile (AID INTEGER,CName TEXT  DEFAULT '',PhNo TEXT  DEFAULT '',Address TEXT  DEFAULT ''," &
                "limitAmt float DEFAULT 0,Town TEXT,Division TEXT,Category TEXT)"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        If Chk_Db_Off("SELECT  AID FROM TblOProfile Limit 1") = False Then
            Dim CrSql_ As String = "CREATE TABLE TblOProfile (AID INTEGER,CName TEXT  DEFAULT '',PhNo TEXT  DEFAULT '',Address TEXT  DEFAULT '')"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If

        If Chk_Db_Off("SELECT  AID FROM TblSProfile Limit 1") = False Then
            Dim CrSql_ As String = "CREATE TABLE TblSProfile (AID INTEGER,SName TEXT  DEFAULT '',PhNo TEXT  DEFAULT '',Address TEXT  DEFAULT ''," &
                "Town TEXT  DEFAULT '',Division TEXT  DEFAULT '',isConsign INTEGER DEFAULT 0,Category TEXT)"
            'AID,SName, PhNo, Address, Town, isConsign, Division
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        'TblCusSupCatg (Category,Type)
        If Chk_Db_Off("SELECT  AID FROM TblCusSupCatg Limit 1") = False Then
            Dim CrSql_ As String = "CREATE TABLE TblCusSupCatg (AID INTEGER,Category TEXT  DEFAULT '',Type TEXT  DEFAULT '')"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If

        If Chk_Db_Off("SELECT  AID FROM TblAccount Limit 1") = False Then
            Dim CrSql_ As String = "CREATE TABLE TblAccount (AID INTEGER ,UserName  TEXT  DEFAULT '',Pwd TEXT  DEFAULT '',RegPhNo1 TEXT  DEFAULT '',RegPhNo2 TEXT DEFAULT '',LoginType TEXT DEFAULT '')"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If

        'If Chk_Db_Off("SELECT AID FROM TblLogin LIMIT 1") = False Then
        '    If CreateTBL_Off("CREATE TABLE TblLogin " + "(AID INTEGER,UserName TEXT,PWD TEXT,s_EdPrice INTEGER  DEFAULT 0,PRIMARY KEY(AID AUTOINCREMENT))") = False Then
        '        MsgBox("Erorr")
        '        End
        '    End If
        'End If

        If Chk_Db_Off("SELECT AID FROM TblCatg Limit 1") = False Then
            If CreateTBL_Off("CREATE TABLE TblCatg " + "(AID INTEGER,Catg TEXT DEFAULT '',PRIMARY KEY(AID AUTOINCREMENT))") = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        'TblCashBookTitle
        If Chk_Db_Off("SELECT tName FROM TblCashBookTitle Limit 1") = False Then
            If CreateTBL_Off("CREATE TABLE TblCashBookTitle " + "(tName TEXT DEFAULT '')") = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        'tName,SubName
        If Chk_Db_Off("SELECT tName FROM TblCashBookSubTitle Limit 1") = False Then
            If CreateTBL_Off("CREATE TABLE TblCashBookSubTitle " + "(tName TEXT DEFAULT '',SubName TEXT DEFAULT '')") = False Then
                MsgBox("Erorr")
                End
            End If
        End If

        If Chk_Db_Off("SELECT AID FROM TblBrdnName Limit 1") = False Then
            If CreateTBL_Off("CREATE TABLE TblBrdnName (AID INTEGER,BrdnName TEXT,PRIMARY KEY(AID AUTOINCREMENT))") = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        ' UName, rKey        From TblUnit
        If Chk_Db_Off("SELECT AID FROM TblUnit Limit 1") = False Then
            If CreateTBL_Off("CREATE TABLE TblUnit " + "(AID INTEGER,UName TEXT,PRIMARY KEY(AID AUTOINCREMENT))") = False Then
                MsgBox("Erorr")
                End
            End If
        End If

        If Chk_Db_Off("SELECT AID FROM TblSaleUnit Limit 1") = False Then
            If CreateTBL_Off("CREATE TABLE TblSaleUnit (AID INTEGER,pUName TEXT,sUName TEXT,u1Name TEXT,u2Name TEXT,u3Name TEXT,u4Name TEXT,u1Qty float DEFAULT 0,u2Qty float DEFAULT 0,u3Qty float DEFAULT 0,u4Qty float DEFAULT 0,PRIMARY KEY(AID AUTOINCREMENT))") = False Then
                MsgBox("Erorr")
                End
            End If
        End If

        '        Select Case TOP(200) AID, CA_AID, Account, isBank, rKey
        'From TblCA_Account
        If Chk_Db_Off("SELECT Account FROM TblCA_Account Limit 1") = False Then 'နောက်ပိုင်း ပြန်စစ်ရန်
            If CreateTBL_Off("CREATE TABLE TblCA_Account (AID INTEGER,CA_AID INTEGER,Account TEXT,isBank INTEGER)") = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        '        Select Case TOP(200) AID, Store, CashAccount, rKey
        'From TblCashAccount
        If Chk_Db_Off("SELECT Staff FROM TblStaff Limit 1") = False Then
            If CreateTBL_Off("CREATE TABLE TblStaff (AID INTEGER,Staff TEXT,PRIMARY KEY(AID AUTOINCREMENT))") = False Then
                MsgBox("Erorr")
                End
            End If
        End If

        If Chk_Db_Off("SELECT  AID FROM TblDProfile Limit 1") = False Then
            Dim CrSql_ As String = "CREATE TABLE TblDProfile (AID INTEGER ,DName TEXT,PhNo TEXT,Address TEXT,Town TEXT)"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If

        If Chk_Db_Off("SELECT  AID FROM tbltownship Limit 1") = False Then
            Dim CrSql_ As String = "CREATE TABLE tbltownship (AID INTEGER ,name TEXT,dvi_name TEXT)"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If

        If Chk_Db_Off("SELECT  AID FROM TblDMenProfile Limit 1") = False Then
            Dim CrSql_ As String = "CREATE TABLE TblDMenProfile (AID INTEGER,DAID INTEGER,IDNo TEXT,MName TEXT,PhNo TEXT,Address TEXT,Town TEXT)"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If

        If Chk_Db_Off("SELECT  Currency FROM TblAppSett Limit 1") = False Then
            Dim CrSql_ As String = "CREATE TABLE TblAppSett (AID INTEGER,Currency TEXT,NumSale INTEGER,St_SaleInDis INTEGER,St_SalePPrice INTEGER,St_StockQtyNoSale INTEGER,St_StockAdj INTEGER,St_Delivery INTEGER," &
                "St_ExpiredUsed INTEGER,St_ImeiUsed INTEGER,St_Consigment INTEGER,St_SaleDueDate INTEGER,St_SaleFocUsed INTEGER,St_TaxInclude INTEGER,get_TaxPer float,PRIMARY KEY(AID AUTOINCREMENT))"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        If Chk_Db_Off("SELECT  IDate FROM TblAppSett Limit 1") = False Then
            Dim CrSql_ As String = "ALTER TABLE TblAppSett ADD IDate TEXT"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        If Chk_Db_Off("SELECT  St_GpCalculationType FROM TblAppSett Limit 1") = False Then
            Dim CrSql_ As String = "ALTER TABLE TblAppSett ADD St_GpCalculationType INTEGER DEFAULT 0"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        'St_PurchaseFocUsed
        If Chk_Db_Off("SELECT  St_PurchaseFocUsed FROM TblAppSett Limit 1") = False Then
            Dim CrSql_ As String = "ALTER TABLE TblAppSett ADD St_PurchaseFocUsed INTEGER DEFAULT 0"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        'St_PurchaseFocUsed
        If Chk_Db_Off("SELECT  st_PointUsed FROM TblAppSett Limit 1") = False Then
            Dim CrSql_ As String = "ALTER TABLE TblAppSett ADD st_PointUsed INTEGER DEFAULT 0"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        'TblCashAccount CashAccount,Store,Cash,Bank
        If Chk_Db_Off("SELECT CashAccount FROM TblCashAccount Limit 1") = False Then 'နောက်ပိုင်း ပြန်စစ်ရန်
            If CreateTBL_Off("CREATE TABLE TblCashAccount (AID INTEGER,Store TEXT,CashAccount TEXT)") = False Then
                MsgBox("Erorr")
                End
            End If
        End If

        If Chk_Db_Off("SELECT  Cash FROM TblCashAccount Limit 1") = False Then
            Dim CrSql_ As String = "ALTER TABLE TblCashAccount ADD Cash FLOAT; ALTER TABLE TblCashAccount ADD Bank FLOAT;"
            'Dim CrSql_ As String = "CREATE TABLE TblCashAccount (AID INTEGER,CashAccount TEXT,Store TEXT,Cash FLOAT  DEFAULT 0,Bank FLOAT DEFAULT 0)"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        'V2 stable PaymentAccountId for Shop Login / Purchase / future Sale cash transactions.
        If Chk_Db_Off("SELECT PaymentAccountId FROM TblCashAccount Limit 1") = False Then
            Dim CrSqlLoginCashV2 As String = "ALTER TABLE TblCashAccount ADD PaymentAccountId INTEGER DEFAULT 0;"
            If CreateTBL_Off(CrSqlLoginCashV2) = False Then
                MsgBox("Error creating LoginCashAccount V2 local cache column.")
                End
            End If
        End If
        ' " TblPurchasePrice (SName,Qty,Price,Store,rKey,ExpDate)

        If Chk_Db_Off("SELECT  AID FROM TblPurchasePrice Limit 1") = False Then
            Dim CrSql_ As String = "CREATE TABLE TblPurchasePrice (AID INTEGER,SName TEXT,Qty FLOAT DEFAULT 0,Price FLOAT DEFAULT 0,Store TEXT,ExpDate TEXT)"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If

        'TblStockIMEI (Barcode,Store,IMEI,rKey)
        If Chk_Db_Off("SELECT  AID FROM TblStockIMEI Limit 1") = False Then
            Dim CrSql_ As String = "CREATE TABLE TblStockIMEI (AID INTEGER,Barcode TEXT,Store TEXT,IMEI TEXT)"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If

        If Chk_Db_Off("SELECT  PrttStore FROM TblAccount Limit 1") = False Then
            Dim CrSql_ As String = "ALTER TABLE TblAccount ADD PrttStore TEXT;"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        If Chk_Db_Off("SELECT  PrttCashAcc FROM TblAccount Limit 1") = False Then
            Dim CrSql_ As String = "ALTER TABLE TblAccount ADD PrttCashAcc TEXT;"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        If Chk_Db_Off("SELECT  VrNo FROM TblErrLog Limit 1") = False Then
            Dim CrSql_ As String = "ALTER TABLE TblErrLog ADD VrNo TEXT;"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If

        If Chk_Db_Off("SELECT SubCatg FROM TblCatg Limit 1") = False Then
            Dim CrSql_ As String = "ALTER TABLE TblCatg ADD SubCatg TEXT DEFAULT '';"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If

        If Chk_Db_Off("SELECT  AID FROM TblServicesNew Limit 1") = False Then
            Dim CrSql_ As String = "CREATE TABLE TblServicesNew (AID INTEGER,SName TEXT DEFAULT '',UName TEXT DEFAULT '',Price Float  DEFAULT 0)"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        'TblExpTitle AID,tName,rKey
        If Chk_Db_Off("SELECT  AID FROM TblExpTitle Limit 1") = False Then
            Dim CrSql_ As String = "CREATE TABLE TblExpTitle (AID INTEGER,tName TEXT DEFAULT '')"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If

        If Chk_Db_Off("SELECT  AID FROM TblServicesSub Limit 1") = False Then
            Dim CrSql_ As String = "CREATE TABLE TblServicesSub (AID INTEGER,SrvAID INTEGER DEFAULT 0,SubName TEXT DEFAULT '',Price FLOAT  DEFAULT 0)"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        'TblExpSubTitle AID,tAID,SubName,rKey
        If Chk_Db_Off("SELECT  AID FROM TblExpSubTitle Limit 1") = False Then
            Dim CrSql_ As String = "CREATE TABLE TblExpSubTitle (AID INTEGER,tAID INTEGER DEFAULT 0,SubName TEXT DEFAULT '')"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If

        If Chk_Db_Off("SELECT Type FROM TblOProfile Limit 1") = False Then
            Dim CrSql_ As String = "ALTER TABLE TblOProfile ADD Type TEXT DEFAULT '';"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        'isNoStock,isNoTax
        If Chk_Db_Off("SELECT isNoStock FROM TblStock Limit 1") = False Then
            Dim CrSql_ As String = "ALTER TABLE TblStock ADD isNoStock INTEGER DEFAULT 0;" +
              "ALTER TABLE TblStock ADD isNoTax INTEGER DEFAULT 0;"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        '  isNoStock, isNoTax
        'If Chk_Db_Off("SELECT isNoStock FROM TblStock Limit 1") = False Then
        '    Dim CrSql_ As String = "ALTER TABLE TblStock ADD isNoStock INTEGER DEFAULT 0;" +
        '      "ALTER TABLE TblStock ADD isNoTax INTEGER DEFAULT 0;"
        '    If CreateTBL_Off(CrSql_) = False Then
        '        MsgBox("Erorr")
        '        End
        '    End If
        'End If

        If Chk_Db_Off("SELECT Town FROM TblOProfile Limit 1") = False Then
            Dim CrSql_ As String = "ALTER TABLE TblOProfile ADD Town TEXT DEFAULT '';" +
              "ALTER TABLE TblOProfile ADD Division TEXT DEFAULT '';" +
                "ALTER TABLE TblOProfile ADD Remark TEXT DEFAULT '';"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If

        If Chk_Db_Off("SELECT Division FROM TblDProfile Limit 1") = False Then
            Dim CrSql_ As String = "ALTER TABLE TblDProfile ADD Division TEXT DEFAULT '';" +
                "ALTER TABLE TblDProfile ADD Remark TEXT DEFAULT '';"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If

        If Chk_Db_Off("SELECT  s_EdPrice FROM TblAccount Limit 1") = False Then
            Dim CrSql_ As String = "ALTER TABLE TblAccount ADD s_EdPrice INTEGER  DEFAULT 0;"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If

        If Chk_Db_Off("SELECT  st_Opening FROM TblAppSett Limit 1") = False Then
            Dim CrSql_ As String = "ALTER TABLE TblAppSett ADD st_Opening  INTEGER DEFAULT 1"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If

        If Chk_Db_Off("SELECT  is_SaleRptInGp FROM TblAppSett Limit 1") = False Then
            Dim CrSql_ As String = "ALTER TABLE TblAppSett ADD is_SaleRptInGp  INTEGER DEFAULT 1"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If

        If Chk_Db_Off("SELECT  Category FROM TblCProfile Limit 1") = False Then
            Dim CrSql_ As String = "ALTER TABLE TblCProfile ADD Category  TEXT DEFAULT ''"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        'ALTER TABLE TblCA_Account ADD COLUMN PaymentAccountId INTEGER DEFAULT 0;
        If Chk_Db_Off("SELECT  PaymentAccountId FROM TblCA_Account Limit 1") = False Then
            Dim CrSql_ As String = "ALTER TABLE TblCA_Account ADD COLUMN PaymentAccountId INTEGER DEFAULT 0;"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If

        If Chk_Db_Off("SELECT  Category FROM TblSProfile Limit 1") = False Then
            Dim CrSql_ As String = "ALTER TABLE TblSProfile ADD Category  TEXT DEFAULT ''"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        'TblPromotion PromotionID,rKey,Store,Barcode,StartDate,EndDate,DiscountP1,DiscountP2,DiscountP3
        Dim pmo1 As String = "CREATE TABLE IF NOT EXISTS TblPromotion (
    PromotionID INTEGER NOT NULL, rKey  EXT NOT NULL COLLATE NOCASE,Store   EXT NOT NULL COLLATE NOCASE,
    Barcode TEXT NOT NULL COLLATE NOCASE,StartDate   TEXT NOT NULL,EndDate   TEXT NOT NULL,
    DiscountP1  REAL NOT NULL DEFAULT 0,DiscountP2  REAL NOT NULL DEFAULT 0,DiscountP3  REAL NOT NULL DEFAULT 0,
    PRIMARY KEY   (rKey, Store, Barcode ),
    CHECK (length(StartDate) = 10 AND StartDate GLOB   '[0-9][0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9]' ),
    CHECK (length(EndDate) = 10  AND EndDate GLOB     '[0-9][0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9]'),
    CHECK  (EndDate >= StartDate), CHECK  (DiscountP1 >= 0  AND DiscountP1 <= 100 ),
    CHECK (DiscountP2 >= 0 AND DiscountP2 <= 100 ),CHECK (DiscountP3 >= 0 AND DiscountP3 <= 100 ),
    CHECK (DiscountP1 > 0 OR DiscountP2 > 0  OR DiscountP3 > 0));"
        If CreateTBL_Off(pmo1) = False Then
            MsgBox("Erorr")
            End
        End If

        If EnsureUnitConversionV2Sqlite() = False Then
            MsgBox("Unit Conversion V2 local cache could not be initialized.")
            End
        End If

    End Sub

    Public Function EnsureUnitConversionV2Sqlite() As Boolean
        Try
            Dim statements As String() = {
                "CREATE TABLE IF NOT EXISTS UnitConversionProfileV2 (UnitProfileId INTEGER PRIMARY KEY,TenantKey TEXT NOT NULL COLLATE NOCASE,ProfileName TEXT NOT NULL COLLATE NOCASE,PurchaseUnit TEXT COLLATE NOCASE,BaseUnit TEXT COLLATE NOCASE,LegacySaleUnitAID INTEGER,IsActive INTEGER NOT NULL DEFAULT 1,IsValid INTEGER NOT NULL DEFAULT 1,ValidationMessage TEXT,SyncVersion INTEGER NOT NULL DEFAULT 0,UpdatedAt TEXT)",
                "CREATE TABLE IF NOT EXISTS UnitConversionDetailV2 (UnitDetailId INTEGER PRIMARY KEY,UnitProfileId INTEGER NOT NULL,TenantKey TEXT NOT NULL COLLATE NOCASE,UnitName TEXT NOT NULL COLLATE NOCASE,SortOrder INTEGER NOT NULL,FactorToBase TEXT NOT NULL,IsBaseUnit INTEGER NOT NULL DEFAULT 0,LegacySlot INTEGER,IsActive INTEGER NOT NULL DEFAULT 1,SyncVersion INTEGER NOT NULL DEFAULT 0,UpdatedAt TEXT)",
                "CREATE TABLE IF NOT EXISTS ItemUnitConfigV2 (ItemUnitConfigId INTEGER PRIMARY KEY,TenantKey TEXT NOT NULL COLLATE NOCASE,StoreName TEXT NOT NULL COLLATE NOCASE,Barcode TEXT NOT NULL COLLATE NOCASE,LegacyStockAID INTEGER NOT NULL,LegacyProfileName TEXT,UnitProfileId INTEGER,PurchaseUnitDetailId INTEGER,PurchaseUnit TEXT NOT NULL COLLATE NOCASE,BaseUnit TEXT NOT NULL COLLATE NOCASE,PurchaseFactorToBase TEXT NOT NULL,IsActive INTEGER NOT NULL DEFAULT 1,IsValid INTEGER NOT NULL DEFAULT 1,ValidationMessage TEXT,SyncVersion INTEGER NOT NULL DEFAULT 0,UpdatedAt TEXT)",
                "CREATE TABLE IF NOT EXISTS ItemUnitPriceV2 (ItemUnitPriceId INTEGER PRIMARY KEY,ItemUnitConfigId INTEGER NOT NULL,TenantKey TEXT NOT NULL COLLATE NOCASE,StoreName TEXT NOT NULL COLLATE NOCASE,Barcode TEXT NOT NULL COLLATE NOCASE,UnitProfileId INTEGER,UnitDetailId INTEGER,UnitName TEXT NOT NULL COLLATE NOCASE,PriceLevelCode TEXT NOT NULL COLLATE NOCASE,CurrencyCode TEXT NOT NULL COLLATE NOCASE,SalePrice TEXT NOT NULL,MarkupPercent TEXT,SourceSystem TEXT NOT NULL DEFAULT 'LEGACY',IsActive INTEGER NOT NULL DEFAULT 1,SyncVersion INTEGER NOT NULL DEFAULT 0,UpdatedAt TEXT)",
                "CREATE TABLE IF NOT EXISTS UnitConversionSyncStateV2 (TenantKey TEXT PRIMARY KEY COLLATE NOCASE,LastSyncVersion INTEGER NOT NULL DEFAULT 0,LastSyncAt TEXT)",
                "CREATE INDEX IF NOT EXISTS IX_UnitConversionDetailV2_Profile_Unit ON UnitConversionDetailV2(UnitProfileId,UnitName,IsActive)",
                "CREATE INDEX IF NOT EXISTS IX_ItemUnitConfigV2_Item ON ItemUnitConfigV2(TenantKey,StoreName,Barcode,IsActive)",
                "CREATE INDEX IF NOT EXISTS IX_ItemUnitPriceV2_Config ON ItemUnitPriceV2(ItemUnitConfigId,UnitName,PriceLevelCode,CurrencyCode,IsActive)",
                "CREATE INDEX IF NOT EXISTS IX_ItemUnitPriceV2_Lookup ON ItemUnitPriceV2(TenantKey,StoreName,Barcode,UnitName,PriceLevelCode,CurrencyCode,IsActive)"
            }
            For Each sql As String In statements
                If CreateTBL_Off(sql) = False Then Return False
            Next
            Return True
        Catch
            Return False
        End Try
    End Function

    Private Sub SetIni()
        RegKey = ""
        DbName = ""
        SrvAddress = ""
        RegPhNo = ""
        RegPhNo2 = ""
        sf_additionalfile = ""

        bC_LblPWidth = 405
        bC_NumRwBcode = 3
        bT_bWidth = 126
        bT_MxBc = 9
        bC_bWidth = 126
        bC_bHeight = 75
        bC_tMrgn = 15
        bC_lMrgn = 8
        bC_hMrgn = 13
        bC_vMrgn = 10
        x_ComPort = 8
        x_BuadRate = 9600

        x_cPort = "COM8"
        x_PrinterName = ""
        x_A5Middle = 1
        x_SName = ""
        x_SType = ""
        x_SAddress = ""
        x_SPhNo = ""
        x_SeMail = ""
        x_SRemark = ""
        x_CrPrintStyle = "Normal"
        x_CrPrintVrSize = "3 in Slip"
        x_RptPrinter = ""

        x_CrPrintPreview = True
        x_VrInChange = True
        x_VrInPoint = True
        x_VrMyanmar = False
        Config_JustifyPrinter = 0
        l_Browser = "Firefox"
        w_LogoStd = 1
        x_VrPrtCopy = 1
        x_SlipAllign = "R"
        ChatCount = 0
        'x_VrInDeliRmk = 1
    End Sub
    Public Sub CreateConfig()
        If Chk_Db_Off("SELECT  AID FROM TblConfig Limit 1") = False Then
            Dim CrSql_ As String = "CREATE TABLE TblConfig (AID INTEGER AUTO INCREMENT,Title TEXT,Valx TEXT)"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr: TblConfig")
                End
            Else
                SetIni()
                'LoadRegXml()
                'LoadIniPrintXml()
                Dim SaveUPwd As String = "0"
                Dim uName As String = ""
                Dim Pwd As String = ""
                '"Insert Into TblConfig (Title,Valx) values ('SrvPassword','" & EnCer(SrvPassword) & "');" &
                Dim q_ As String = "Insert Into TblConfig (Title,Valx) values ('RegKey','" & EnCer(RegKey) & "');" &
                     "Insert Into TblConfig (Title,Valx) values ('DbName','" & EnCer(DbName) & "');" &
                  "Insert Into TblConfig (Title,Valx) values ('SrvAddress','" & EnCer(SrvAddress) & "');" &
                       "Insert Into TblConfig (Title,Valx) values ('RegPhNo','" & EnCer(RegPhNo) & "');" &
                        "Insert Into TblConfig (Title,Valx) values ('RegPhNo2','" & EnCer(RegPhNo2) & "');" &
                         "Insert Into TblConfig (Title,Valx) values ('sf_version','" & sf_version & "');" &
                                           "Insert Into TblConfig (Title,Valx) values ('bC_NumRwBcode','" & bC_NumRwBcode & "');" &
                         "Insert Into TblConfig (Title,Valx) values ('bC_LblPWidth','" & bC_LblPWidth & "');" &
                             "Insert Into TblConfig (Title,Valx) values ('bC_bWidth','" & bC_bWidth & "');" &
                                 "Insert Into TblConfig (Title,Valx) values ('bC_bHeight','" & bC_bHeight & "');" &
                                     "Insert Into TblConfig (Title,Valx) values ('bC_tMrgn','" & bC_tMrgn & "');" &
                                         "Insert Into TblConfig (Title,Valx) values ('bC_lMrgn','" & bC_lMrgn & "');" &
                                               "Insert Into TblConfig (Title,Valx) values ('bC_hMrgn','" & bC_hMrgn & "');" &
                                                 "Insert Into TblConfig (Title,Valx) values ('bC_vMrgn','" & bC_vMrgn & "');" &
                        "Insert Into TblConfig (Title,Valx) values ('bT_bWidth','" & bT_bWidth & "');" &
"Insert Into TblConfig (Title,Valx) values ('bT_MxBc','" & bT_MxBc & "');" &
                                     "Insert Into TblConfig (Title,Valx) values ('x_VrInChange','" & x_VrInChange & "');" &
                      "Insert Into TblConfig (Title,Valx) values ('x_VrInPoint','" & x_VrInPoint & "');" &
                            "Insert Into TblConfig (Title,Valx) values ('x_CrPrintStyle','" & x_CrPrintStyle & "');" &
                                  "Insert Into TblConfig (Title,Valx) values ('x_cPort','" & x_cPort & "');" &
                      "Insert Into TblConfig (Title,Valx) values ('x_RptPrinter','" & x_RptPrinter & "');" &
                    "Insert Into TblConfig (Title,Valx) values ('x_ComPort','" & x_ComPort & "');" &
                        "Insert Into TblConfig (Title,Valx) values ('x_BuadRate','" & x_BuadRate & "');" &
                           "Insert Into TblConfig (Title,Valx) values ('x_PrinterName','" & x_PrinterName & "');" &
                     "Insert Into TblConfig (Title,Valx) values ('x_A5Middle','" & x_A5Middle & "');" &
                         "Insert Into TblConfig (Title,Valx) values ('x_SName','" & x_SName & "');" &
                             "Insert Into TblConfig (Title,Valx) values ('x_SType','" & x_SType & "');" &
                    "Insert Into TblConfig (Title,Valx) values ('x_SAddress','" & x_SAddress & "');" &
                        "Insert Into TblConfig (Title,Valx) values ('x_SPhNo','" & x_SPhNo & "');" &
                           "Insert Into TblConfig (Title,Valx) values ('x_SeMail','" & x_SeMail & "');" &
                              "Insert Into TblConfig (Title,Valx) values ('x_SRemark','" & x_SRemark & "');" &
                                     "Insert Into TblConfig (Title,Valx) values ('x_CrPrintVrSize','" & x_CrPrintVrSize & "');" &
            "Insert Into TblConfig (Title,Valx) values ('x_CrPrintPreview','" & x_CrPrintPreview & "');" &
                                                                      "Insert Into TblConfig (Title,Valx) values ('x_VrMyanmar','" & x_VrMyanmar & "');" &
                         "Insert Into TblConfig (Title,Valx) values ('Config_JustifyPrinter','" & Config_JustifyPrinter & "');" &
                             "Insert Into TblConfig (Title,Valx) values ('l_Browser','" & l_Browser & "');" &
                                       "Insert Into TblConfig (Title,Valx) values ('w_LogoStd','" & w_LogoStd & "');" &
                              "Insert Into TblConfig (Title,Valx) values ('x_VrPrtCopy','" & x_VrPrtCopy & "');" &
                                       "Insert Into TblConfig (Title,Valx) values ('x_SlipAllign','" & x_SlipAllign & "');" &
                 "Insert Into TblConfig (Title,Valx) values ('SaveUPwd','" & SaveUPwd & "');" &
                 "Insert Into TblConfig (Title,Valx) values ('UserName','" & uName & "');" &
                  "Insert Into TblConfig (Title,Valx) values ('Password','" & Pwd & "');" &
                      "Insert Into TblConfig (Title,Valx) values ('x_Paper_Lansc','" & Paper_Lansc & "');" &
                                         "Insert Into TblConfig (Title,Valx) values ('x_VrIn3inRemark','" & x_VrIn3inRemark & "');" &
                   "Insert Into TblConfig (Title,Valx) values ('x_A5LineHide','" & x_A5LineHide & "');" &
                      "Insert Into TblConfig (Title,Valx) values ('x_A5SignHide','" & x_A5SignHide & "');" &
                         "Insert Into TblConfig (Title,Valx) values ('x_3inSlipinNo','" & x_3inSlipinNo & "');" &
                           "Insert Into TblConfig (Title,Valx) values ('sf_additionalfile','" & sf_additionalfileNew & "');" &
                               "Insert Into TblConfig (Title,Valx) values ('SaleChkQty','1');" &
                                   "Insert Into TblConfig (Title,Valx) values ('SaleChkPrice','1');" &
                                    "Insert Into TblConfig (Title,Valx) values ('ShpName','" & x_ShpName & "');" &
                                       "Insert Into TblConfig (Title,Valx) values ('NotiCount','" & ChatCount & "');" &
                                          "Insert Into TblConfig (Title,Valx) values ('ApiLink','');" &
                                             "Insert Into TblConfig (Title,Valx) values ('x_VrInDeliRmk','0');" &
                                              "Insert Into TblConfig (Title,Valx) values ('x_VrInUnitPrice','0');" &
                                               "Insert Into TblConfig (Title,Valx) values ('x_VrInDis','0');"
                'x_VrInUnitPrice,x_VrInDis,
                '    ChatCount = IniFileConfig.GetSection("CONFIG").GetKey("NotiCount").Value
                'x_VrIn3inRemark,x_A5LineHide,x_A5SignHide,x_3inSlipinNo,
                If CreateTBL_Off(q_) Then
                    GetConfig()
                End If
            End If
        End If

        '    "Insert Into TblConfig (Title,Valx) values ('Mini_SF_Type','" & Mini_SF_Type & "');" &
        '     "Insert Into TblConfig (Title,Valx) values ('x_Tooltip','" & x_Tooltip & "');" &
        '"sf_additionalfile", sf_additionalfileNew)
    End Sub
    Public Function ConfigUpdate() As Boolean
        Dim q_ As String = "Update TblConfig Set  Valx = '" & bC_NumRwBcode & "' where Title = 'bC_NumRwBcode';" &
                   "Update TblConfig Set  Valx = '" & bC_LblPWidth & "' where Title = 'bC_LblPWidth';" &
                       "Update TblConfig Set  Valx = '" & bC_bWidth & "' where Title = 'bC_bWidth';" &
                           "Update TblConfig Set  Valx = '" & bC_bHeight & "' where Title = 'bC_bHeight';" &
                               "Update TblConfig Set  Valx = '" & bC_tMrgn & "' where Title = 'bC_tMrgn';" &
                                   "Update TblConfig Set  Valx = '" & bC_lMrgn & "' where Title = 'bC_lMrgn';" &
                                         "Update TblConfig Set  Valx = '" & bC_hMrgn & "' where Title = 'bC_hMrgn';" &
                                           "Update TblConfig Set  Valx = '" & bC_vMrgn & "' where Title = 'bC_vMrgn';" &
                                               "Update TblConfig Set  Valx = '" & bT_bWidth & "' where Title = 'bT_bWidth';" &
                                                    "Update TblConfig Set  Valx = '" & bT_MxBc & "' where Title = 'bT_MxBc';" &
                                        "Update TblConfig Set  Valx = '" & x_VrInPoint & "' where Title = 'x_VrInPoint';" &
                 "Update TblConfig Set  Valx = '" & x_CrPrintStyle & "' where Title = 'x_CrPrintStyle';" &
                            "Update TblConfig Set  Valx = '" & x_cPort & "' where Title = 'x_cPort';" &
                "Update TblConfig Set  Valx = '" & x_RptPrinter & "' where Title = 'x_RptPrinter';" &
              "Update TblConfig Set  Valx = '" & x_ComPort & "' where Title = 'x_ComPort';" &
                  "Update TblConfig Set  Valx = '" & x_BuadRate & "' where Title = 'x_BuadRate';" &
                     "Update TblConfig Set  Valx = '" & x_PrinterName & "' where Title = 'x_PrinterName';" &
               "Update TblConfig Set  Valx = '" & x_A5Middle & "' where Title = 'x_A5Middle';" &
                   "Update TblConfig Set  Valx = '" & x_SName.Replace("'", "''") & "' where Title = 'x_SName';" &
                       "Update TblConfig Set  Valx = '" & x_SType.Replace("'", "''") & "' where Title = 'x_SType';" &
              "Update TblConfig Set  Valx = '" & x_SAddress.Replace("'", "''") & "' where Title = 'x_SAddress';" &
                  "Update TblConfig Set  Valx = '" & x_SPhNo.Replace("'", "''") & "' where Title = 'x_SPhNo';" &
                     "Update TblConfig Set  Valx = '" & x_SeMail & "' where Title = 'x_SeMail';" &
                        "Update TblConfig Set  Valx = '" & x_SRemark.Replace("'", "''") & "' where Title = 'x_SRemark';" &
                      "Update TblConfig Set  Valx = '" & x_CrPrintVrSize & "' where Title = 'x_CrPrintVrSize';" &
"Update TblConfig Set  Valx = '" & x_CrPrintPreview & "' where Title = 'x_CrPrintPreview';" &
                   "Update TblConfig Set  Valx = '" & x_VrInChange & "' where Title = 'x_VrInChange';" &
               "Update TblConfig Set  Valx = '" & x_VrMyanmar & "' where Title = 'x_VrMyanmar';" &
                   "Update TblConfig Set  Valx = '" & Config_JustifyPrinter & "' where Title = 'Config_JustifyPrinter';" &
                       "Update TblConfig Set  Valx = '" & l_Browser & "' where Title = 'l_Browser';" &
                                 "Update TblConfig Set  Valx = '" & w_LogoStd & "' where Title = 'w_LogoStd';" &
                        "Update TblConfig Set  Valx = '" & x_VrPrtCopy & "' where Title = 'x_VrPrtCopy';" &
                                 "Update TblConfig Set Valx = '" & x_SlipAllign & "' Where Title ='x_SlipAllign';" &
                                  "Update TblConfig Set Valx = '" & Paper_Lansc & "' Where Title ='x_Paper_Lansc';" &
        "Update TblConfig Set Valx = '" & x_VrIn3inRemark & "' Where Title ='x_VrIn3inRemark';" &
        "Update TblConfig Set Valx = '" & x_A5LineHide & "' Where Title ='x_A5LineHide';" &
        "Update TblConfig Set Valx = '" & x_A5SignHide & "' Where Title ='x_A5SignHide';" &
        "Update TblConfig Set Valx = '" & x_3inSlipinNo & "' Where Title ='x_3inSlipinNo';" &
              "Update TblConfig Set Valx = '" & x_ShpName & "' Where Title ='ShpName';" &
                 "Update TblConfig Set Valx = '" & ApiUrl & "' Where Title ='ApiLink';"

        'Dim g_ As String = GetID_to_String_off("Select Valx From TblConfig Where Title = 'x_VrInUnitPrice' LIMIT 1")
        'If g_ <> "" Then
        '    q_ = q_ & "Update TblConfig Set Valx = '" & x_VrInUnitPrice & "' Where Title ='x_VrInUnitPrice';"
        'Else
        '    q_ = q_ & "Insert Into TblConfig (Title,Valx) values ('x_VrInUnitPrice','" & x_VrInUnitPrice & "');"
        'End If
        ''x_VrInUnitPrice,x_VrInDis,
        'Dim b_ As String = GetID_to_String_off("Select Valx From TblConfig Where Title = 'x_VrInUnitPrice' LIMIT 1")
        'If b_ <> "" Then
        '    q_ = q_ & "Update TblConfig Set Valx = '" & x_VrInUnitPrice & "' Where Title ='x_VrInUnitPrice';"
        'Else
        '    q_ = q_ & "Insert Into TblConfig (Title,Valx) values ('x_VrInUnitPrice','" & x_VrInUnitPrice & "');"
        'End If
        'x_VrInDis
        Dim c_ As String = GetID_to_String_off("Select Valx From TblConfig Where Title = 'x_VrInDis' LIMIT 1")
        If c_ <> "" Then
            q_ = q_ & "Update TblConfig Set Valx = '" & x_VrInDis & "' Where Title ='x_VrInDis';"
        Else
            q_ = q_ & "Insert Into TblConfig (Title,Valx) values ('x_VrInDis','" & x_VrInDis & "');"
        End If

        Dim f_ As String = GetID_to_String_off("Select Valx From TblConfig Where Title = 'x_VrLabelFonts' LIMIT 1")
        If f_ <> "" Then
            q_ = q_ & "Update TblConfig Set Valx = '" & x_VrLabelFonts & "' Where Title ='x_VrLabelFonts';"
        Else
            q_ = q_ & "Insert Into TblConfig (Title,Valx) values ('x_VrLabelFonts','" & x_VrLabelFonts & "');"
        End If

        Dim x_ As String = GetID_to_String_off("Select Valx From TblConfig Where Title = 'x_VrLabelFontsStyle' LIMIT 1")
        If x_ <> "" Then
            q_ = q_ & "Update TblConfig Set Valx = '" & x_VrLabelFontsStyle & "' Where Title ='x_VrLabelFontsStyle';"
        Else
            q_ = q_ & "Insert Into TblConfig (Title,Valx) values ('x_VrLabelFontsStyle','" & x_VrLabelFontsStyle & "');"
        End If

        Dim y_ As String = GetID_to_String_off("Select Valx From TblConfig Where Title = 'x_VrLabelFontsSize' LIMIT 1")
        If y_ <> "" Then
            q_ = q_ & "Update TblConfig Set Valx = '" & x_VrLabelFontsSize & "' Where Title ='x_VrLabelFontsSize';"
        Else
            q_ = q_ & "Insert Into TblConfig (Title,Valx) values ('x_VrLabelFontsSize','" & x_VrLabelFontsSize & "');"
        End If

        Dim z_ As String = GetID_to_String_off("Select Valx From TblConfig Where Title = 'x_VrOneUnit' LIMIT 1")
        If z_ <> "" Then
            q_ = q_ & "Update TblConfig Set Valx = '" & x_VrOneUnit & "' Where Title ='x_VrOneUnit';"
        Else
            q_ = q_ & "Insert Into TblConfig (Title,Valx) values ('x_VrOneUnit','" & x_VrOneUnit & "');"
        End If

        Return CreateTBL_Off(q_)

    End Function

    Public Sub GetConfig_Reg()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select Title,Valx From TblConfig", con_off)
        da.Fill(ds, "A")
        If ds.Tables("A").Rows().Count > 0 Then
            For j As Integer = 0 To ds.Tables("A").Rows().Count - 1
                With ds.Tables("A").Rows(j)
                    If .Item("Title") = "RegKey" Then RegKey = DeCer(.Item("Valx"))
                    If .Item("Title") = "DbName" Then DbName = DeCer(.Item("Valx"))
                    If .Item("Title") = "SrvAddress" Then SrvAddress = DeCer(.Item("Valx"))
                    'If .Item("Title") = "SrvPassword" Then SrvPassword = DeCer(.Item("Valx"))
                    If .Item("Title") = "RegPhNo" Then RegPhNo = DeCer(.Item("Valx"))
                    If .Item("Title") = "RegPhNo2" Then RegPhNo2 = DeCer(.Item("Valx"))
                End With
            Next
        End If
        If DbName = "ExcellentOfflinePOS_PRO" Then
            ApiUrl = GetID_to_String_off("Select Valx From TblConfig Where Title = 'ApiLink' LIMIT 1")
        End If
    End Sub
    Public Function SaveReg() As Boolean
        '    "Update TblConfig Set  Valx = '" & EnCer(SrvPassword) & "' where Title = 'SrvPassword';" &
        Dim q_ As String = "Update TblConfig Set  Valx = '" & EnCer(RegKey) & "' where Title = 'RegKey';" &
               "Update TblConfig Set  Valx = '" & EnCer(DbName) & "' where Title = 'DbName';" &
            "Update TblConfig Set  Valx = '" & EnCer(SrvAddress) & "' where Title = 'SrvAddress';" &
                 "Update TblConfig Set  Valx = '" & EnCer(RegPhNo) & "' where Title = 'RegPhNo';" &
                  "Update TblConfig Set  Valx = '" & EnCer(RegPhNo2) & "' where Title = 'RegPhNo2';"
        Return CreateTBL_Off(q_)
    End Function
    Public Sub GetConfig()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select Title,Valx From TblConfig", con_off)
        da.Fill(ds, "A")
        If ds.Tables("A").Rows().Count > 0 Then
            For j As Integer = 0 To ds.Tables("A").Rows().Count - 1
                With ds.Tables("A").Rows(j)
                    If .Item("Title") = "bC_NumRwBcode" Then bC_NumRwBcode = .Item("Valx")
                    If .Item("Title") = "bC_LblPWidth" Then bC_LblPWidth = .Item("Valx")
                    If .Item("Title") = "bC_bWidth" Then bC_bWidth = .Item("Valx")
                    If .Item("Title") = "bC_bHeight" Then bC_bHeight = .Item("Valx")
                    If .Item("Title") = "bC_tMrgn" Then bC_tMrgn = .Item("Valx")
                    If .Item("Title") = "bC_lMrgn" Then bC_lMrgn = .Item("Valx")
                    If .Item("Title") = "bC_hMrgn" Then bC_hMrgn = .Item("Valx")
                    If .Item("Title") = "bC_vMrgn" Then bC_vMrgn = .Item("Valx")
                    If .Item("Title") = "bT_bWidth" Then bT_bWidth = .Item("Valx")
                    If .Item("Title") = "bT_MxBc" Then bT_MxBc = .Item("Valx")
                    'If .Item("Title") = "x_Tooltip" Then x_Tooltip = .Item("Valx")
                    If .Item("Title") = "x_VrInPoint" Then x_VrInPoint = .Item("Valx")
                    If .Item("Title") = "x_CrPrintStyle" Then x_CrPrintStyle = .Item("Valx")
                    If .Item("Title") = "x_cPort" Then x_cPort = .Item("Valx")
                    If .Item("Title") = "x_RptPrinter" Then x_RptPrinter = .Item("Valx")
                    If .Item("Title") = "x_ComPort" Then x_ComPort = .Item("Valx")
                    If .Item("Title") = "x_BuadRate" Then x_BuadRate = .Item("Valx")
                    If .Item("Title") = "x_PrinterName" Then x_PrinterName = .Item("Valx")
                    If .Item("Title") = "x_A5Middle" Then x_A5Middle = .Item("Valx")
                    If .Item("Title") = "x_SName" Then x_SName = .Item("Valx")
                    If .Item("Title") = "x_SType" Then x_SType = .Item("Valx")
                    If .Item("Title") = "x_SAddress" Then x_SAddress = .Item("Valx")
                    If .Item("Title") = "x_SPhNo" Then x_SPhNo = .Item("Valx")
                    If .Item("Title") = "x_SeMail" Then x_SeMail = .Item("Valx")
                    If .Item("Title") = "x_SRemark" Then x_SRemark = .Item("Valx")
                    'If .Item("Title") = "x_Tooltip" Then x_Tooltip = .Item("Valx")
                    If .Item("Title") = "x_CrPrintVrSize" Then x_CrPrintVrSize = .Item("Valx")
                    If .Item("Title") = "x_CrPrintPreview" Then x_CrPrintPreview = .Item("Valx")
                    If .Item("Title") = "x_VrInChange" Then x_VrInChange = .Item("Valx")
                    If .Item("Title") = "x_VrMyanmar" Then x_VrMyanmar = .Item("Valx")
                    If .Item("Title") = "Config_JustifyPrinter" Then Config_JustifyPrinter = .Item("Valx")
                    If .Item("Title") = "l_Browser" Then l_Browser = .Item("Valx")
                    If .Item("Title") = "w_LogoStd" Then w_LogoStd = .Item("Valx")
                    If .Item("Title") = "x_VrPrtCopy" Then x_VrPrtCopy = .Item("Valx")
                    If .Item("Title") = "x_SlipAllign" Then x_SlipAllign = .Item("Valx")
                    If .Item("Title") = "x_Paper_Lansc" Then Paper_Lansc = .Item("Valx")
                    If .Item("Title") = "x_VrIn3inRemark" Then x_VrIn3inRemark = .Item("Valx")
                    If .Item("Title") = "x_A5LineHide" Then
                        x_A5LineHide = .Item("Valx")
                    End If
                    If .Item("Title") = "x_A5SignHide" Then x_A5SignHide = .Item("Valx")
                    If .Item("Title") = "x_3inSlipinNo" Then x_3inSlipinNo = .Item("Valx")
                    If .Item("Title") = "sf_additionalfile" Then sf_additionalfile = .Item("Valx")
                    If .Item("Title") = "ShpName" Then x_ShpName = .Item("Valx")
                    If .Item("Title") = "x_A5LeftMergin" Then x_A5LeftMergin = .Item("Valx")
                    If .Item("Title") = "x_A4RightMergin" Then x_A4RightMergin = .Item("Valx")
                    'If .Item("Title") = "x_VrInUnitPrice" Then x_VrInUnitPrice = .Item("Valx")
                    If .Item("Title") = "x_VrInDis" Then x_VrInDis = .Item("Valx")
                    'If .Item("Title") = "x_VrLabelFonts" Then x_VrLabelFonts = .Item("Valx")
                    If .Item("Title") = "x_VrLabelFontsStyle" Then x_VrLabelFontsStyle = .Item("Valx")
                    If .Item("Title") = "x_VrLabelFontsSize" Then x_VrLabelFontsSize = .Item("Valx")
                    If .Item("Title") = "x_VrOneUnit" Then x_VrOneUnit = .Item("Valx")
                    x_VrLabelFonts = "Pyidaungsu"
                    If .Item("Title") = "ApiLink" Then
                        If DbName = "ExcellentOfflinePOS_PRO" Then
                            ApiUrl = .Item("Valx")
                        End If
                    End If
                End With
            Next
        End If
    End Sub


End Module
