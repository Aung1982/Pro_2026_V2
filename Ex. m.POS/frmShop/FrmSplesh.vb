Imports System.ComponentModel
Imports System.Data.SqlClient
Public Class FrmSplesh
    Dim RegStd As Boolean
    Private Sub BackgroundWorker1_ProgressChanged(sender As Object, e As System.ComponentModel.ProgressChangedEventArgs) Handles BackgroundWorker1.ProgressChanged
        ProgressBar1.Value = e.ProgressPercentage
    End Sub
    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        If RegStd = True Then
            Db_Updating()
            FrmLogin.Show()
            Me.Hide()
        Else
            End
        End If
    End Sub
    Private Sub LogInOffline()
        LoadRegXml()
        If RegKey = "" Or DbName = "" Or SrvAddress = "" Or RegPhNo = "" Or RegPhNo2 = "" Then
            MsgBox("need to register!")
            End
        Else
            Intr_Condi = False
            conn.ConnectionString = "DATA SOURCE=" & SrvAddress & ",1433; Initial Catalog = " & DbName & "; User Id =sa; Password = excellentsupermark;"
            FrmLogin.Show()
            Me.Hide()
        End If
    End Sub
    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        'Try
        BackgroundWorker1.ReportProgress(10)
        If IsConnectedToInternet() = False Then
            Dim result As DialogResult = MessageBox.Show("Internet မရပါ Offline database ဖြင့်အသုံးပြုမည် (Yes), ထွက်မည် (No)!", "Warning", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Error)
            Select Case result
                Case DialogResult.Yes
                    LogInOffline()
                Case DialogResult.No
                    End
            End Select
        End If
        Intr_Condi = True
        LoadRegXml()
        BackgroundWorker1.ReportProgress(35)
        If RegKey = "" Or DbName = "" Or SrvAddress = "" Or RegPhNo = "" Or RegPhNo2 = "" Then
            Dim r_ph As String = ""
            With FrmOTP
                BackgroundWorker1.ReportProgress(40)
                FrmRegOTP.ShowDialog()
                .type_Otp = "new"
                r_ph = FrmRegOTP.txtRegPhNo.Text
                .lblRegPhNo.Text = r_ph
                .ShowDialog()
                BackgroundWorker1.ReportProgress(45)
                If .VerifyStd = False Then
                    RegStd = False
                    MsgBox("Fill new register!")
                    Exit Sub
                Else
                    RegStd = True
                    NewReg(r_ph)
                End If
                create_sqlite_database()
                Chk_SqliteDb()
                SqLite_IniCopy()
                BackgroundWorker1.ReportProgress(100)
            End With
            'Me.Close()
        Else
            BackgroundWorker1.ReportProgress(45)
            conn.ConnectionString = "DATA SOURCE=" & SrvAddress & ",1433; Initial Catalog = " & DbName & "; User Id =sa; Password = excellentsupermark;"
            BackgroundWorker1.ReportProgress(50)
            create_sqlite_database()
            Chk_SqliteDb()
            SqLite_IniCopy()
            RegStd = True
            BackgroundWorker1.ReportProgress(100)
        End If
    End Sub
    Public Sub SqLite_IniCopy()
        'AID,Store,StoreStd,StoreDate,StartVrNo,StartNum
        Dim Qry_Store As String = "Select AID,Store,StoreStd,StoreDate,StartVrNo,StartNum from TblStore As S Where rKey = '" & RegKey & "'"
        FillCopy_SqLite("TblStore", Qry_Store)
        BackgroundWorker1.ReportProgress(55)
        'xxxx
        Dim QQ As String = "AID,Barcode,StockName,Catg,Qty,Reorder,UName,Store,ISNULL(PackSize,0) As PackSize,CrStd,"
        QQ = QQ & "ISNULL(SPrice1,0) As SPrice1,ISNULL(SPrice2,0) As SPrice2,ISNULL(SPrice3,0) As SPrice3,ISNULL(SPrice4,0) As SPrice4,"
        QQ = QQ & "ISNULL(D1,0) As D1,ISNULL(D2,0) As D2,ISNULL(D3,0) As D3,ISNULL(D4,0) As D4,"
        QQ = QQ & "ISNULL(FSPrice1,0) As FSPrice1,ISNULL(FSPrice2,0) As FSPrice2,ISNULL(FSPrice3,0) As FSPrice3,ISNULL(FSPrice4,0) As FSPrice4,"
        QQ = QQ & "ISNULL(PkSale1,0) As PkSale1,ISNULL(PkSale2,0) As PkSale2,ISNULL(PkSale3,0) As PkSale3,ISNULL(PkSale4,0) As PkSale4,"
        QQ = QQ & "ISNULL(FPkSale1,0) As FPkSale1,ISNULL(FPkSale2,0) As FPkSale2,ISNULL(FPkSale3,0) As FPkSale3,ISNULL(FPkSale4,0) As FPkSale4,"

        QQ = QQ & "ISNULL((Select Top(1) D.Price from TblPurchase As D where D.Barcode = S.Barcode and rKey = '" & RegKey & "' Order By AID DESC),0) As Price,"
        QQ = QQ & "ISNULL((Select Top(1) D.FPrice from TblPurchase As D where D.Barcode = S.Barcode and rKey = '" & RegKey & "'  Order By AID DESC),0) As FPrice,"
        QQ = QQ & "ISNULL(DSP1,0) As DSP1,ISNULL(DSP2,0) As DSP2,ISNULL(DSP3,0) As DSP3,ISNULL(DSP4,0) As DSP4"
        Dim Qry As String = "Select " & QQ & " From TblStock As S Where rKey = '" & RegKey & "'"
        FillCopy_SqLite("TblStock", Qry)
        BackgroundWorker1.ReportProgress(60)
        'xxxx
        '"CREATE TABLE TblServices (AID INTEGER AUTO INCREMENT,SName TEXT,UName TEXT,Price Float)"
        Dim Qry_Srv As String = "Select SName,Max(UName) As UName,Max(Price) as Price From TblServices As S Where rKey = '" & RegKey & "' Group By SName"
        FillCopy_SqLite("TblServices", Qry_Srv)
        BackgroundWorker1.ReportProgress(65)
        'xxxx
        '"CREATE TABLE TblCounter (AID INTEGER AUTO INCREMENT,Counter TEXT)"
        Dim Qry_Ctr As String = "Select DISTINCT Counter from TblCounter As S Where rKey = '" & RegKey & "'"
        FillCopy_SqLite("TblCounter", Qry_Ctr)
        BackgroundWorker1.ReportProgress(70)
        'xxxx
        ' "CREATE TABLE TblCurrency (AID INTEGER,Amt float)"
        Dim Qry_cury As String = "Select Top(1) AID,Amt From TblCurrency Where rKey = '" & RegKey & "' Order By AID DESC"
        FillCopy_SqLite("TblCurrency", Qry_cury)
        BackgroundWorker1.ReportProgress(75)
        'xxxx
        '"CREATE TABLE TblCProfile (AID INTEGER ,CName TEXT,PhNo TEXT,Address TEXT,OAmt float,Balance float)"
        Dim Q1 As String = "((ISNULL((Select  Sum((D.Price - ISNULL(Discount,0)) * D.Qty) As Amt from TblSale As D where D.CID = S.AID and rKey = '" & RegKey & "' Group By D.CID),0) + S.OAmt) "
        Q1 = Q1 & " - ISNULL((Select Sum(InAmt) from TblBalance As D1 where D1.CAID = S.AID and rKey = '" & RegKey & "' Group By D1.CAID),0)) As Balance"
        Dim Qry_Cust As String = "Select AID,CName,PhNo,Address,OAmt," & Q1 & " from TblCProfile As S Where rKey = '" & RegKey & "' Order By AID DESC"
        FillCopy_SqLite("TblCProfile", Qry_Cust)
        BackgroundWorker1.ReportProgress(80)
        'xxxx
        ' "CREATE TABLE TblAccount (AID INTEGER ,UserName TEXT,Pwd TEXT,RegPhNo1 TEXT,RegPhNo2 TEXT,LoginType TEXT)"
        Dim Qry_Acc As String = "Select AID,UserName,Pwd,RegPhNo1,RegPhNo2,LoginType From TblAccount Where rKey = '" & RegKey & "'"
        FillCopy_SqLite("TblAccount", Qry_Acc)
        BackgroundWorker1.ReportProgress(85)
        'xxxx
        'TblLogin " + "(AID INTEGER,UserName TEXT,PWD TEXT)
        Dim Qry_Login As String = "Select AID,UserName,PWD From TblLogin Where rKey = '" & RegKey & "'"
        FillCopy_SqLite("TblLogin", Qry_Login)
        BackgroundWorker1.ReportProgress(90)

        'TblPurchasePrice SName,Qty,Price,Store
        Dim Qry_PPrice As String = "Select AID,SName,Qty,Price,Store From TblPurchasePrice Where rKey = '" & RegKey & "'"
        FillCopy_SqLite("TblPurchasePrice", Qry_PPrice)
        BackgroundWorker1.ReportProgress(93)
    End Sub
    Private Sub FrmSplesh_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            RegStd = False

            BackgroundWorker1.RunWorkerAsync()
        Catch ex As Exception
            MsgBox("Er:" & ex.Message)
        End Try
    End Sub
    Private Sub NewReg(ByVal rPh As String)
        Dim Get_Sql As String = "Select Top(1)  AID,DBName,SrvAddress,OTP,RegPhNo,RegKey,RegPhNo,RegPhNo2,Registed From TblRegistration Where RegPhNo =  '" & rPh & "'"
        Dim ds As New DataSet
        Dim da As SqlDataAdapter
        da = New SqlDataAdapter(Get_Sql, LoginConn)
        da.Fill(ds, "E")
        If ds.Tables("E").Rows.Count > 0 Then

            If ds.Tables("E").Rows(0).Item("Registed") = 0 Then
                If CreateTBL_LogIn("Update TblRegistration Set Registed = '1',OTP = '' Where RegPhNo = '" & rPh & "';") = False Then
                    MsgBox("မှတ်ပုံတင်ခြင်း မအောင်မြင်ပါ။ ပြန်လည်မှတ်ပုံတင်ပါ။")
                    Exit Sub
                End If
            End If

            'If CreateTBL_LogIn(UpdSql) = True Then
            RegKey = ds.Tables("E").Rows(0).Item("RegKey").ToString()
            DbName = ds.Tables("E").Rows(0).Item("DBName").ToString()
            SrvAddress = ds.Tables("E").Rows(0).Item("SrvAddress").ToString()
            RegPhNo = rPh
            RegPhNo2 = ds.Tables("E").Rows(0).Item("RegPhNo2").ToString()
            Dim IniFileConfig As New IniFile
            IniFileConfig.Load(Application.StartupPath & "\RegConfig.ini")
            IniFileConfig.SetKeyValue("CONFIG", "RegKey", RegKey)
            IniFileConfig.SetKeyValue("CONFIG", "DbName", DbName)
            IniFileConfig.SetKeyValue("CONFIG", "SrvAddress", SrvAddress)
            IniFileConfig.SetKeyValue("CONFIG", "RegPhNo", RegPhNo)
            IniFileConfig.SetKeyValue("CONFIG", "RegPhNo2", RegPhNo2)
            IniFileConfig.Save(Application.StartupPath & "\RegConfig.ini")
            conn.ConnectionString = "DATA SOURCE=" & SrvAddress & ",1433; Initial Catalog = " & DbName & "; User Id =sa; Password = excellentsupermark;"
            'Db_Updating()
            'MessageBox.Show()
            'FrmCreateNewUser.Show()
            If ds.Tables("E").Rows(0).Item("Registed") = 0 Then
                NewUsr()
            Else
                MsgBox("New pc registed!")
                'FrmLogin.Show()
            End If
            'FrmLogin.Show()
            'Me.Hide()
            'Me.Close()
            'End
        Else
            MsgBox("Register လုပ်မထားပါ, Company နှင့်ဆက်သွယ်ပါ။ (or) Check your internet connection(2)")
            'Exit Sub
            End
        End If
    End Sub
    Private Sub NewUsr()
        Dim M_ As String = ""
        M_ = M_ & "IF NOT EXISTS (SELECT Top(1) AID FROM TblAppSett"
        M_ = M_ & " WHERE  rKey= '" & RegKey & "') BEGIN INSERT INTO TblAppSett (IDate,Currency,NumSale,NoItmBCode,rKey)"
        M_ = M_ & " values ('" & LoginDate & "','','2','0','" & RegKey & "') End;" ' ELSE "
        M_ = M_ & "IF NOT EXISTS (SELECT Top(1) Counter FROM TblCounter"
        M_ = M_ & " WHERE rKey= '" & RegKey & "') BEGIN INSERT INTO TblCounter (Counter,rKey) values (N'ကောင်တာ ၁','" & RegKey & "') End;"
        M_ = M_ & "IF NOT EXISTS (SELECT Top(1) Store FROM TblStore"
        M_ = M_ & " WHERE  rKey= '" & RegKey & "') BEGIN INSERT INTO TblStore (Store,rKey) values (N'Main Store','" & RegKey & "') End;"

        M_ = M_ & "IF NOT EXISTS (SELECT Top(1) UserName FROM TblLogin"
        M_ = M_ & " WHERE  rKey= '" & RegKey & "') BEGIN INSERT INTO TblLogin (UserName,PWD,LoginType,Mac,LogInStd,rKey,"
        M_ = M_ & "p_Sale,ps_Sale,ps_Draft,ps_Transfer,p_Purchase,pp_Purchase,pp_Draft,pp_Supplier,p_Return,pr_Sale,pr_Purchase,pr_Edit,pr_Record,p_InOut,pio_In,pio_Out,pio_Fix,p_Balance,pb_SP,pb_CS,pb_IO,pb_PL,"
        M_ = M_ & "p_Setting) values (N'"
        M_ = M_ & "Admin" & "',N'1',N'PC','','0','" & RegKey & "','1','1','1','1','"
        M_ = M_ & "1','1','1','1','1','1','1','"
        M_ = M_ & "1','1','1','1','1','1','"
        M_ = M_ & "1','1','1','1','1','1') End;"
        If CreateTBL(M_) = True Then
            FrmNewUsing.ShowDialog()
            'FrmLogin.Show()
            'Me.Hide()
        Else
            End
        End If
        ' M_ = M_ & "Update TblAppSett Set IDate = '" & LoginDate & "',Currency = '" & cboCurrency.Text & "',NumSale = '" & cboSalePrice.SelectedIndex + 1 & "',NoItmBCode = '" & itm2 & "' Where rKey = '" & RegKey & "';"
    End Sub
End Class