Module SqLite_Mod_Public
    Public Sub Chk_SqliteDb()
        If Chk_Db_Off("SELECT  AID FROM TblOffSale Limit 1") = False Then
            Dim CrSql_ As String = "CREATE TABLE TblOffSale (AID INTEGER,IDate TEXT,SvData TEXT,SvData2 TEXT,PRIMARY KEY(AID AUTOINCREMENT))"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        'SELECT TOP (200) AID, SName, Qty, Price, Store, rKey From TblPurchasePrice
        If Chk_Db_Off("SELECT  AID FROM TblPurchasePrice Limit 1") = False Then
            Dim CrSql_ As String = "CREATE TABLE TblPurchasePrice (AID INTEGER,SName TEXT,Qty Float,Price Float,Store TEXT)"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If

        If Chk_Db_Off("SELECT  AID FROM TblServices Limit 1") = False Then
            Dim CrSql_ As String = "CREATE TABLE TblServices (AID INTEGER AUTO INCREMENT,SName TEXT,UName TEXT,Price Float)"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        ' "Select DISTINCT Counter from TblCounter As S Where rKey = '" & RegKey & "'"
        If Chk_Db_Off("SELECT  AID FROM TblCounter Limit 1") = False Then
            Dim CrSql_ As String = "CREATE TABLE TblCounter (AID INTEGER AUTO INCREMENT,Counter TEXT)"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        '"Select Top(1) Amt,AID From TblCurrency Where rKey = '" & RegKey & "' Order By AID DESC"
        If Chk_Db_Off("SELECT  AID FROM TblCurrency Limit 1") = False Then
            Dim CrSql_ As String = "CREATE TABLE TblCurrency (AID INTEGER,Amt float)"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        'SELECT TOP (200) AID,Store,StoreStd,StoreDate,StartVrNo,StartNum
        '  From TblStore
        If Chk_Db_Off("SELECT  AID FROM TblStore Limit 1") = False Then
            Dim CrSql_ As String = "CREATE TABLE TblStore (AID INTEGER,Store TEXT,StoreStd INTEGER,StoreDate TEXT,StartVrNo TEXT,StartNum INTEGER)"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If

        If Chk_Db_Off("SELECT  AID FROM TblCProfile Limit 1") = False Then
            Dim CrSql_ As String = "CREATE TABLE TblCProfile (AID INTEGER ,CName TEXT,PhNo TEXT,Address TEXT,OAmt float,Balance float)"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        If Chk_Db_Off("SELECT  AID FROM TblStock Limit 1") = False Then
            Dim CrSql_ As String = "CREATE TABLE TblStock (AID INTEGER AUTO INCREMENT, Barcode TEXT,StockName TEXT,Catg TEXT,Reorder float,UName TEXT,PackSize float,Store TEXT,CrStd NTEGER,"
            CrSql_ = CrSql_ & "SPrice1 float,SPrice2 float,SPrice3 float,SPrice4 float,FSPrice1 float,FSPrice2 float,FSPrice3 float,FSPrice4 float,PkSale1 float,PkSale2 float,PkSale3 float,PkSale4 float,"
            CrSql_ = CrSql_ & "FPkSale1 float,FPkSale2 float,FPkSale3 float,FPkSale4 float,D1 float,D2 float,D3 float,D4 float,Qty float,"
            CrSql_ = CrSql_ & "Price float,FPrice float,DSP1 float,DSP2 float,DSP3 float,DSP4 float)"
            '        'Price,FPrice,DSP1,DSP2,DSP3,DSP4
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        'Select AID From TblStock_Table Limit 1
        'AID, UserName, Pwd, RegPhNo1, RegPhNo2, LoginType TblAccount
        If Chk_Db_Off("SELECT  AID FROM TblAccount Limit 1") = False Then
            Dim CrSql_ As String = "CREATE TABLE TblAccount (AID INTEGER ,UserName TEXT,Pwd TEXT,RegPhNo1 TEXT,RegPhNo2 TEXT,LoginType TEXT)"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        If Chk_Db_Off("SELECT AID FROM TblLogin LIMIT 1") = False Then
            If CreateTBL_Off("CREATE TABLE TblLogin " + "(AID INTEGER,UserName TEXT,PWD TEXT)") = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        'SELECT TOP (200) AID,BCode,StockName,Catg,Qty,UName,Price,Discount,VrNo,Store,SaleType,Services,IDate,Time,CID,CrStd,pSize,DpyQty,Total,DpyPrice,CName
        'From TblSSaveDraft
        If Chk_Db_Off("SELECT AID FROM TblSSaveDraft LIMIT 1") = False Then
            Dim Qry As String = "(AID INTEGER,BCode TEXT,StockName TEXT,Catg TEXT,Qty float,UName TEXT,Price float,Discount float,VrNo TEXT,Store TEXT,SaleType TEXT,Services TEXT,IDate TEXT,Time TEXT,"
            Qry = Qry & "CID TEXT,CrStd INTEGER,pSize float,DpyQty float,Total float,DpyPrice float,CName TEXT,PRIMARY KEY(AID AUTOINCREMENT))"
            If CreateTBL_Off("CREATE TABLE TblSSaveDraft " & Qry) = False Then
                MsgBox("Erorr")
                End
            End If
        End If

    End Sub

End Module
