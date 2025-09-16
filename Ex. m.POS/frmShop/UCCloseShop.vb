Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports System.Reflection

Public Class UCCloseShop
    Public Shared U As UCCloseShop
    Dim UC_Shop As UCShop = New UCShop
    Dim UC_ShopOut As UCShopOut = New UCShopOut
    'Dim img_entr As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\enter_img.png")

    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub

    Public Sub loadIni()

        lblShopDate.Text = LoginDate.Date
        lblShop.Text = LoginStore
        lblCounter.Text = LoginCashAccount
        lblCashire.Text = LoginUser

        LogOut_Cal()
        If Std_Currency <> "" Then

            '$$$ 
            'Label25.Text = "အဝယ်ပစ္စည်း တန်ဘိုး (" & Std_Currency & ")"
            'Label14.Text = "အကြွေးအဝယ်ပစ္စည်း တန်ဘိုး (" & Std_Currency & ")"
            'Label18.Text = "ကုန်သွင်းသူသို့ ပေးငွေ(" & Std_Currency & ")"
            'Label10.Text = "အခြားထွက်ငွေပေါင်း (" & Std_Currency & ")"
            'Label27.Text = "စုစုပေါင်း ထွက်ငွေ(" & Std_Currency & ")"
            '$$$$
        Else

        End If


    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles btnCloseShop.Click
        If IsConnectedToInternet() = False And SrvCloud = "c" And Intr_Condi = True Then
            Intr_Condi = False
        End If
        If LoginStore = "" Then
            MsgBox("ကောင်တာဝင်ရောက်ထားခြင်းမရှိပါ။ Logout မှထွက်ပါ။")
            Exit Sub
        End If
        Dim sr As String = "ဆိုင်ပိတ်ရန်ကိုနှိပ်မည်ဆိုပါက ကောင်တာတွင်ဖေါ်ပြထားသောငွေများ '0' ဖြစ်သွားပါမည်။ သဘောတူပါသလား"
        Dim d2 As Integer = MessageBox.Show(sr, "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
        If d2 <> 6 Then
            Exit Sub
        End If

        If Intr_Condi = True Or SrvCloud = "f" Then
            Dim Ct_msg As String = ""
            Dim Sq As String = "Update TblLogin Set LogInStd = 0 where rKey = '" & RegKey & "' and UserName = N'" & LoginUser & "';"
            Sq = Sq & "Update TblAccount Set getLogin_79 = '0' Where UserName = N'" & RegAcNo & "' and rKey = '" & RegKey & "';"
            Sq = Sq & "INSERT INTO TblLog (Action,Usr,rKey) values (N'Logout Counter',N'" & LoginUser & "," & LoginCashAccount & "','" & RegKey & "');"

            Dim CtrBlcAmt As Double = 0 'ChangeNumber(txtBalance.Text)
            'If c_SpClCtrAmt = 1 Then Sq = Sq & InsNoti("ကောင်တာပိတ် ‌ငွေသားကျန်ငွေ", "Amount. " & Tp(CtrBlcAmt) & ", Cash Account " & LoginCashAccount & ", အသုံးပြုသူအမည် " & LoginUser & ".")
            Sq = Sq & "Update TblStore Set StoreStd = 0,CashOpening = 0,BankOpening = 0 where rKey = '" & RegKey & "' and Store = N'" & LoginStore & "';"
            Dim ShpOpStd As Integer = GetString_to_ID("Select Top(1) StoreStd From TblStore Where rKey = '" & RegKey & "' and Store = N'" & LoginStore & "'")
            If ShpOpStd = 1 Then
                StockClosing()
                UpdCurrentStock() 'Purchase Price တွင် Expire အတွက် ပြန်စစ်ရန် Sale Rtn အတွက် နုတ်တာ မှားနေ 
                Sq = Sq & "Update TblStore Set StoreStd = 0,CashOpening =0,BankOpening=0 where rKey = '" & RegKey & "' and Store = N'" & LoginStore & "';"

                Ct_msg = Ct_msg & " (" & LoginStore & ") ဆိုင်ပိတ်ပြီး ဖြစ်ပါသည်။"
            Else
                MsgBox("(" & LoginStore & ") ဆိုင်ပိတ်ပြီးထားပြီး ဖြစ်ပါသည်။ ဆိုင်ပိတ်ရန်မလိုပါ")
            End If
            'Sq = Sq & "Delete From TblNoti WHERE SysDate < DATEADD(hour, - 48, GETDATE()) and rKey = '" & RegKey & "';"
            If CreateTBL(Sq) = True Then
                SetAppSetting_Off()
                LoginStore = ""
                LoginUser = ""
                LoginCashAccount = ""
                ' Chr_Close()
                If Ct_msg <> "" Then
                    MsgBox(Ct_msg)
                End If
                End
            End If
        Else
            Off_logout()
        End If

        '        Select Case Top(200) AID, Barcode, StockName, IDate, Qty, rKey
        'From TblStockOpn
        '        INSERT INTO IT_Employees (EmpID, Name, Department, Salary)
        'Select Case EmpID, Name, Department, Salary * 1.10
        'From Employees
        'Where Department = 'IT';
    End Sub
    Private Function StockClosing() As Boolean
        Dim str As String = "INSERT INTO TblStockOpn (Barcode,StockName,IDate,Qty,Store,rKey) SELECT Barcode, StockName, '" & LoginDate & "',Qty,Store, N'" & RegKey & "'
    FROM TblStock    WHERE rKey = '" & RegKey & "' AND Store = N'" & LoginStore & "';"
        Dim nQ As String = "IF NOT EXISTS (SELECT TOP 1 StockName FROM TblStockOpn  WHERE IDate = '" & LoginDate & "' AND rKey = '" & RegKey & "' AND Store = N'" & LoginStore & "')
BEGIN  " & str & " END ELSE BEGIN DELETE FROM TblStockOpn 
    WHERE IDate = '" & LoginDate & "' AND rKey = '" & RegKey & "' AND Store = N'" & LoginStore & "'; " & str & " END"
        Return DoQryProcedure(nQ)
    End Function

    Private Sub Off_logout()
        Dim Ct_msg As String = "(" & LoginCashAccount & ") မှထွက်ပြီးဖြစ်ပါသည်။"
        Dim Sq As String = ""
        Dim ShpOpStd As Integer = GetString_to_ID_off("Select StoreStd From TblStore Where Store = '" & LoginStore & "' LIMIT 1")
        If ShpOpStd = 1 Then
            Sq = Sq & "Update TblStore Set StoreStd = 0,CashOpening =0,BankOpening = 0 where  Store = '" & LoginStore & "';"
            Ct_msg = Ct_msg & " (" & LoginStore & ") ဆိုင်ပိတ်ပြီး ဖြစ်ပါသည်။"
        Else
            MsgBox("(" & LoginStore & ") ဆိုင်ပိတ်ပြီးထားပြီး ဖြစ်ပါသည်။ ဆိုင်ပိတ်ရန်မလိုပါ")
        End If
        If Sq = "" Then
            End
        End If
        If CreateTBL_Off(Sq) = True Then
            If Ct_msg <> "" Then
                MsgBox(Ct_msg)
            End If
            End
        End If
    End Sub


    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnLogOut.Click
        Close_ShopFunction()
    End Sub
    Public Sub Close_ShopFunction()
        If IsConnectedToInternet() = False And SrvCloud = "c" And Intr_Condi = True Then
            Intr_Condi = False
        End If

        If LoginStore = "" Then
            End
        End If
        'Dim CtrBlcAmt As Double = ChangeNumber(txtBalance.Text)

        If Intr_Condi = True Or SrvCloud = "f" Then
            Dim Ct_msg As String = "(" & LoginCashAccount & ") မှထွက်ပြီးဖြစ်ပါသည်။"
            Dim Sq As String = "Update TblLogin Set LogInStd = 0 where rKey = '" & RegKey & "' and UserName = N'" & LoginUser & "';"
            Sq = Sq & "Update TblAccount Set LogInStd_79 = '0' Where UserName = N'" & RegAcNo & "' and rKey = '" & RegKey & "';"
            Sq = Sq & "INSERT INTO TblLog (Action,Usr,rKey) values (N'Logout Counter',N'" & LoginUser & ", Cash Account: " & LoginCashAccount & "','" & RegKey & "');"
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
                Dim d2 As Integer = MessageBox.Show("Excellent POS မှထွက်မည် (Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                If d2 = 6 Then
                    Dim ExSq As String = ""
                    If ExSq <> "" Then CreateTBL(ExSq)
                    End
                Else
                    ShopOp()
                End If
            End If
        Else
            Dim d2 As Integer = MessageBox.Show("Excellent POS မှထွက်မည် (Yes) or ကောင်တာမှထွက်မည် (No)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                End
            Else
                ShopOp()
            End If
        End If
    End Sub
    Private Sub ShopOp()
        Form1.btnHome.BackColor = Sl_MainLeft
        LoginStore = ""
        LoginUser = ""
        LoginCashAccount = ""
        Form1.SetClr()
        Form1.UCFormPanel(UC_Shop, Form1.Panel_Main)
        Form1.UCFormPanel(UC_ShopOut, Form1.Panel_Out)
        UC_Shop.loadIni()
        UC_Shop.Relogin()
    End Sub

    Public Sub UpdCurrentStock() 'Check
        Dim Exq_ As String = ""
        Dim da As SqlDataAdapter
        Dim ds As New DataSet

        Dim str As String = "SELECT Barcode, Store, rKey,(SELECT ROUND(SUM(Qty), 5) AS A  FROM TblStock AS S
WHERE (Barcode = C.Barcode) AND (Store = C.Store) AND (rKey = C.rKey)) AS Quantity,
((SELECT ROUND(SUM(Qty), 5) AS A  FROM TblPurchase AS S
WHERE (Barcode = C.Barcode) AND (Store = C.Store) AND (rKey = C.rKey)) +
(SELECT ROUND(SUM(cQty), 5) AS A  FROM TblConversionCreate AS S
WHERE (CBarcode = C.Barcode) AND (CStore = C.Store) AND (rKey = C.rKey)) +
(SELECT ROUND(SUM(Qty), 5) AS A  FROM TblStockTranfer AS S
WHERE (Barcode = C.Barcode) AND (ToStore = C.Store) AND (rKey = C.rKey)) -
(SELECT ROUND(SUM(Qty), 5) AS A  FROM TblStockTranfer AS S
WHERE (Barcode = C.Barcode) AND (FrmStore = C.Store) AND (rKey = C.rKey))) -(
(SELECT ROUND(SUM(pQty), 5) AS A  FROM TblSale AS S
WHERE (Barcode = C.Barcode) AND (Store = C.Store) AND (rKey = C.rKey))  +
(SELECT ROUND(SUM(pQty), 5) AS A  FROM TblUsgDmg AS S
WHERE (Barcode = C.Barcode) AND (Store = C.Store) AND (rKey = C.rKey)) +
(SELECT ROUND(SUM(Qty), 5) AS A  FROM TblConversionCreate AS S
WHERE (Barcode = C.Barcode) AND (Store = C.Store) AND (rKey = C.rKey))
) As EQQty,
(SELECT ROUND(SUM(Qty), 5) AS A  FROM TblPurchasePrice AS S
WHERE (SName = C.Barcode) AND (Store = C.Store) AND (rKey = C.rKey)) AS PPQty
FROM(SELECT DISTINCT Barcode, Store, rKey  FROM TblSale
WHERE (rKey = '" & RegKey & "') AND (Store = N'" & LoginStore & "')   AND (Barcode <> '')
UNION  SELECT DISTINCT Barcode, Store, rKey  FROM TblPurchase
WHERE (rKey = '" & RegKey & "') AND (Store = N'" & LoginStore & "')   AND (Barcode <> '')
UNION SELECT DISTINCT CBarcode as Barcode,CStore as Store, rKey  FROM TblConversionCreate
WHERE (rKey = '" & RegKey & "') AND (CStore = N'" & LoginStore & "') AND (CBarcode <> '')
UNION SELECT DISTINCT Barcode, Store, rKey  FROM TblUsgDmg
WHERE (rKey = '" & RegKey & "') AND (Store = N'" & LoginStore & "')   AND (Barcode <> '')
UNION SELECT DISTINCT Barcode,Store, rKey  FROM TblConversionCreate
WHERE (rKey = '" & RegKey & "') AND (Store = N'" & LoginStore & "')   AND (Barcode <> '')
UNION SELECT DISTINCT Barcode,FrmStore as Store, rKey  FROM TblStockTranfer
WHERE (rKey = '" & RegKey & "') AND (FrmStore = N'" & LoginStore & "')   AND (Barcode <> '')
UNION SELECT DISTINCT Barcode,ToStore as Store, rKey  FROM TblStockTranfer
WHERE (rKey = '" & RegKey & "') AND (ToStore = N'" & LoginStore & "')   AND (Barcode <> '')
UNION SELECT DISTINCT SName as Barcode,Store, rKey  FROM TblPurchasePrice
WHERE (rKey = '" & RegKey & "') AND (Store = N'" & LoginStore & "') AND (SName <> '')
) AS C ORDER BY Barcode"

        Dim query As String = "/* Parameters */
DECLARE @rKey  nvarchar(50) ='" & RegKey & "';          -- current rKey
DECLARE @store nvarchar(50) = N'" & LoginStore & "';-- current store
/* 1. Base list of (Barcode, Store, rKey) */
WITH base AS (
    SELECT DISTINCT Barcode, Store, rKey
    FROM (
        SELECT Barcode, Store, rKey          FROM TblSale             WHERE rKey=@rKey AND Store=@store AND Barcode<>''
        UNION ALL
        SELECT Barcode, Store, rKey          FROM TblPurchase         WHERE rKey=@rKey AND Store=@store AND Barcode<>''
        UNION ALL
        SELECT CBarcode, CStore, rKey       FROM TblConversionCreate WHERE rKey=@rKey AND CStore=@store AND CBarcode<>''
        UNION ALL
        SELECT Barcode, Store, rKey          FROM TblUsgDmg           WHERE rKey=@rKey AND Store=@store AND Barcode<>''
        UNION ALL
        SELECT Barcode, Store, rKey          FROM TblConversionCreate WHERE rKey=@rKey AND Store=@store AND Barcode<>''
        UNION ALL
        SELECT Barcode, FrmStore, rKey       FROM TblStockTranfer     WHERE rKey=@rKey AND FrmStore=@store AND Barcode<>''
        UNION ALL
        SELECT Barcode, ToStore, rKey        FROM TblStockTranfer     WHERE rKey=@rKey AND ToStore=@store AND Barcode<>''
        UNION ALL
        SELECT SName,  Store,   rKey         FROM TblPurchasePrice    WHERE rKey=@rKey AND Store=@store AND SName<>''
    ) x
),
/* 2. One aggregate row per source table */
stk      AS (SELECT Barcode, Store, rKey, SUM(Qty)           AS stkQty      FROM TblStock            WHERE rKey=@rKey GROUP BY Barcode,Store,rKey),
pur      AS (SELECT Barcode, Store, rKey, SUM(Qty)           AS purQty      FROM TblPurchase         WHERE rKey=@rKey GROUP BY Barcode,Store,rKey),
convIn   AS (SELECT CBarcode AS Barcode, CStore AS Store, rKey, SUM(cQty) AS convInQty
             FROM TblConversionCreate WHERE rKey=@rKey GROUP BY CBarcode,CStore,rKey),
tranIn   AS (SELECT Barcode, ToStore  AS Store, rKey, SUM(Qty) AS tranInQty
             FROM TblStockTranfer WHERE rKey=@rKey GROUP BY Barcode,ToStore,rKey),
tranOut  AS (SELECT Barcode, FrmStore AS Store, rKey, SUM(Qty) AS tranOutQty
             FROM TblStockTranfer WHERE rKey=@rKey GROUP BY Barcode,FrmStore,rKey),
sale     AS (SELECT Barcode, Store, rKey, SUM(pQty)          AS saleQty     FROM TblSale             WHERE rKey=@rKey GROUP BY Barcode,Store,rKey),
usgdmg   AS (SELECT Barcode, Store, rKey, SUM(pQty)          AS usdQty      FROM TblUsgDmg           WHERE rKey=@rKey GROUP BY Barcode,Store,rKey),
convOut  AS (SELECT Barcode, Store, rKey, SUM(Qty)           AS convOutQty
             FROM TblConversionCreate WHERE rKey=@rKey GROUP BY Barcode,Store,rKey),
pp       AS (SELECT SName  AS Barcode, Store, rKey, SUM(Qty) AS ppQty       FROM TblPurchasePrice    WHERE rKey=@rKey GROUP BY SName,Store,rKey)
/* 3. Final result */
SELECT   b.Barcode,
         b.Store,
         b.rKey,
         stk.stkQty      AS Quantity,
         /* Equivalent running-stock expression */
         (pur.purQty
         + convIn.convInQty   + tranIn.tranInQty   - tranOut.tranOutQty   - sale.saleQty - usgdmg.usdQty   - convOut.convOutQty)   AS EQQty,
         pp.ppQty 
FROM     base      AS b
LEFT JOIN stk      ON stk.Barcode   = b.Barcode AND stk.Store   = b.Store AND stk.rKey   = b.rKey
LEFT JOIN pur      ON pur.Barcode   = b.Barcode AND pur.Store   = b.Store AND pur.rKey   = b.rKey
LEFT JOIN convIn   ON convIn.Barcode= b.Barcode AND convIn.Store= b.Store AND convIn.rKey= b.rKey
LEFT JOIN tranIn   ON tranIn.Barcode= b.Barcode AND tranIn.Store= b.Store AND tranIn.rKey= b.rKey
LEFT JOIN tranOut  ON tranOut.Barcode= b.Barcode AND tranOut.Store= b.Store AND tranOut.rKey= b.rKey
LEFT JOIN sale     ON sale.Barcode  = b.Barcode AND sale.Store  = b.Store AND sale.rKey  = b.rKey
LEFT JOIN usgdmg   ON usgdmg.Barcode= b.Barcode AND usgdmg.Store= b.Store AND usgdmg.rKey= b.rKey
LEFT JOIN convOut  ON convOut.Barcode= b.Barcode AND convOut.Store= b.Store AND convOut.rKey= b.rKey
LEFT JOIN pp       ON pp.Barcode    = b.Barcode AND pp.Store    = b.Store AND pp.rKey    = b.rKey
ORDER BY b.Barcode;"
        da = New SqlDataAdapter(query, conn)
        da.Fill(ds, "E")
        If ds.Tables("E").Rows().Count > 0 Then
            For j As Integer = 0 To ds.Tables("E").Rows().Count - 1
                If ds.Tables("E").Rows(j).Item("Quantity") <> ds.Tables("E").Rows(j).Item("EQQty") Then
                    Exq_ = Exq_ & "UPDATE TblStock  set Qty = '" & ds.Tables("E").Rows(j).Item("EQQty") & "' where  Barcode = N'" & ds.Tables("E").Rows(j).Item("Barcode").ToString & "' and Store = N'" & ds.Tables("E").Rows(j).Item("Store").ToString & "'  and rKey = '" & RegKey & "';"
                End If
                If ds.Tables("E").Rows(j).Item("PPQty") <> ds.Tables("E").Rows(j).Item("EQQty") Then
                    Exq_ = Exq_ & JustPPrice_off(ds.Tables("E").Rows(j).Item("Barcode").ToString, ds.Tables("E").Rows(j).Item("EQQty"), ds.Tables("E").Rows(j).Item("Store").ToString)
                End If
                If (j Mod 300) = 0 Then
                    If Exq_ <> "" Then
                        CreateTBL(Exq_)
                        Exq_ = ""
                    End If
                End If
            Next
        End If
        'End If
        If Exq_ <> "" Then
            CreateTBL(Exq_)
        End If
    End Sub
    Private Function JustPPrice_off(ByVal SName As String, ByVal sQty As Double, ByVal Sro As String) As String
        Dim Rtn As String = ""
        Dim ok_ As Boolean = False
        Dim OQty As Double = sQty
        Dim da1 As SqlDataAdapter
        Dim ds1 As New DataSet
        Dim Sq_ As String = "Select Qty,AID from TblPurchasePrice Where SName = N'" & SName & "' and rKey = '" & RegKey & "' and Store = N'" & Sro & "' Order By AID ASC"
        da1 = New SqlDataAdapter(Sq_, conn)
        da1.Fill(ds1, "F")
        If ds1.Tables("F").Rows().Count > 0 Then
            For i As Integer = 0 To ds1.Tables("F").Rows.Count - 1
                If (ok_ = True) Or (OQty <= 0) Then
                    Rtn = Rtn & "Delete From TblPurchasePrice  WHERE AID = '" & ds1.Tables("F").Rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
                Else
                    If OQty > 0 Then
                        If ds1.Tables("F").Rows(i).Item("Qty") >= OQty Then
                            If ds1.Tables("F").Rows(i).Item("Qty") = OQty Then
                                OQty = 0
                                ok_ = True
                            End If
                            If ds1.Tables("F").Rows(i).Item("Qty") > OQty Then
                                Rtn = Rtn & "UPDATE TblPurchasePrice SET Qty = '" & OQty & "' WHERE AID = '" & ds1.Tables("F").Rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
                                OQty = 0
                                ok_ = True
                            End If
                        Else
                            OQty = OQty - ds1.Tables("F").Rows(i).Item("Qty")
                        End If
                    End If
                End If
            Next
        Else
            'ဒီနေရာတွင် exp date Qty စစ်ရန်
            If is_ExpiredUsed = True Then
                Rtn = Rtn & UpdExpireStock(SName, OQty, Sro)
            Else
                Dim P_Price As Double = GetString_to_Double("Select Top(1) Price From TblPurchase Where  Barcode = N'" & SName & "' and rKey = '" & RegKey & "' and Price > 0 Order By AID DESC") 'စာရင်းမရှိ
                Rtn = Rtn & "INSERT INTO TblPurchasePrice (SName,Qty,Price,Store,rKey) values (N'"
                Rtn = Rtn & SName & "','" & OQty & "','" & P_Price & "',N'" & Sro & "','" & RegKey & "');"
            End If
        End If
        If (ok_ = False) Or (OQty > 0) Then
            'ဒီနေရာတွင် exp date Qty စစ်ရန်
            If is_ExpiredUsed = True Then
                Rtn = Rtn & UpdExpireStock(SName, OQty, Sro)
            Else
                Dim P_Price As Double = GetString_to_Double("Select Top(1) Price From TblPurchase Where  Barcode = N'" & SName & "' and rKey = '" & RegKey & "' and Price > 0 Order By AID DESC") 'စာရင်းမရှိ
                Rtn = Rtn & "INSERT INTO TblPurchasePrice (SName,Qty,Price,Store,rKey) values (N'"
                Rtn = Rtn & SName & "','" & OQty & "','" & P_Price & "',N'" & Sro & "','" & RegKey & "');"
            End If
        End If
        Return Rtn
    End Function
    Public Function UpdExpireStock(ByVal BCode As String, ByVal Qty As Double, ByVal Stro As String) As String
        Dim P_Price As Double = 0
        Dim OQty As Double = Qty
        Dim Rtn As String = ""
        Dim ok_ As Boolean = False
        Dim Exq_ As String = ""
        Dim da As SqlDataAdapter
        Dim ds1 As New DataSet
        Dim Pt1 As String = "Sum(S.Qty)"
        Dim Pt1_1 As String = "(Select Sum(Qty) from TblStockTranfer As D Where D.Barcode = S.Barcode and D.FrmStore = S.Store and D.rKey = '" & RegKey & "' and D.ExpDate = S.ExpDate and ExpDate IS Not Null Group By Barcode,FrmStore,ExpDate)"
        Dim Pt1_2 As String = "(Select Sum(Qty) from TblStockTranfer As D Where D.Barcode = S.Barcode and D.ToStore = S.Store and D.rKey = '" & RegKey & "' and D.ExpDate = S.ExpDate and ExpDate IS Not Null Group By Barcode,ToStore,ExpDate)"
        Dim Pt2 As String = "(Select Sum(pQty) from TblSale As D Where D.Barcode = S.Barcode and D.Store = S.Store and D.rKey = '" & RegKey & "' and ExpDate IS Not Null and D.ExpDate = S.ExpDate  Group By Barcode,Store,ExpDate)"
        Dim Pt4 As String = "(Select Sum(pQty) from TblUsgDmg As D Where D.Barcode = S.Barcode and D.Store = S.Store and D.rKey = '" & RegKey & "' and D.ExpDate = S.ExpDate and ExpDate IS Not Null Group By Barcode,Store,ExpDate)"
        Dim Exc_Sq As String = "round(((" & Pt1 & " + " & Pt1_2 & " - " & Pt1_1 & ") - (" & Pt2 & " + " & Pt4 & ")),5) As EQQty,"
        Dim Pprice As String = "(Select Sum(Qty) from TblPurchasePrice As D Where D.SName = S.Barcode and D.Store = S.Store and D.rKey = '" & RegKey & "' and D.ExpDate = S.ExpDate and ExpDate IS Not Null  Group By SName,Store,ExpDate) as PPeQty,"
        Dim Psprice As String = "(Select Top(1) Price from TblPurchase As D Where D.Barcode = S.Barcode and D.Store = S.Store and D.rKey = '" & RegKey & "'  and D.ExpDate = S.ExpDate and ExpDate IS Not Null) as PrPrice,"
        Dim dd As String = "Select " & Psprice & Exc_Sq & Pprice & "Barcode,Store,ExpDate,Sum(S.Qty) pQty From TblPurchase As S  Where S.rKey = '" & RegKey & "' and Store = N'" & Stro & "' and Barcode = N'" & BCode & "' and ExpDate IS Not Null  Group By Barcode,Store,ExpDate"

        da = New SqlDataAdapter(dd, conn)
        da.Fill(ds1, "F")
        If ds1.Tables("F").Rows().Count > 0 Then
            For i As Integer = 0 To ds1.Tables("F").Rows().Count - 1
                P_Price = ds1.Tables("F").Rows(i).Item("PrPrice")
                If OQty > 0 Then
                    If ds1.Tables("F").Rows(i).Item("PPeQty") < ds1.Tables("F").Rows(i).Item("EQQty") Then
                        If ds1.Tables("F").Rows(i).Item("pQty") <= OQty Then
                            Rtn = Rtn & "INSERT INTO TblPurchasePrice (SName,Qty,Price,Store,rKey,ExpDate) values (N'"
                            Rtn = Rtn & BCode & "','" & ds1.Tables("F").Rows(i).Item("pQty") & "','" & ds1.Tables("F").Rows(i).Item("PrPrice") & "',N'" & Stro & "','" & RegKey & "','" & ds1.Tables("F").Rows(i).Item("ExpDate") & "');"
                            OQty = OQty - ds1.Tables("F").Rows(i).Item("pQty")
                        Else
                            Rtn = Rtn & "INSERT INTO TblPurchasePrice (SName,Qty,Price,Store,rKey,ExpDate) values (N'"
                            Rtn = Rtn & BCode & "','" & OQty & "','" & ds1.Tables("F").Rows(i).Item("PrPrice") & "',N'" & Stro & "','" & RegKey & "','" & ds1.Tables("F").Rows(i).Item("ExpDate") & "');"
                            OQty = 0
                            ok_ = True
                        End If
                    End If
                End If
            Next

        Else
            'ဒီနေရာတွင် exp date Qty စစ်ရန်
            Dim PrPrice As Double = GetString_to_Double("Select Top(1) Price From TblPurchase Where  Barcode = N'" & BCode & "' and rKey = '" & RegKey & "' and Price > 0 Order By AID DESC") 'စာရင်းမရှိ
            Rtn = Rtn & "INSERT INTO TblPurchasePrice (SName,Qty,Price,Store,rKey) values (N'"
            Rtn = Rtn & BCode & "','" & OQty & "','" & PrPrice & "',N'" & Stro & "','" & RegKey & "');"
        End If

        If (ok_ = False) Or (OQty > 0) Then
            'ဒီနေရာတွင် exp date Qty စစ်ရန်
            ' Dim P_Price As Double = GetString_to_Double("Select Top(1) Price From TblPurchase Where  Barcode = N'" & BCode & "' and rKey = '" & RegKey & "' and Price > 0 Order By AID DESC") 'စာရင်းမရှိ
            Rtn = Rtn & "INSERT INTO TblPurchasePrice (SName,Qty,Price,Store,rKey) values (N'"
            Rtn = Rtn & BCode & "','" & OQty & "','" & P_Price & "',N'" & Stro & "','" & RegKey & "');"
        End If
        Return Rtn
    End Function

    'Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
    '    If l_CloseShop <> "" Then NavigateWebURL(l_CloseShop, l_Browser)
    'End Sub
    '    Private Function ClosingStock() As String
    '        Dim da1 As SqlDataAdapter
    '        Dim ds1 As New DataSet
    '        Dim Ins As String = ""
    '        Dim avg As String = "(SELECT CASE  WHEN SUM(Qty) = 0 THEN 0  ELSE SUM(Price * Qty) / SUM(Qty)  END AS AvgPricen  FROM (" &
    '"SELECT TOP 50 Qty,Price  FROM TblPurchase As S WHERE S.rKey = D.rKey AND S.Store = D.Store  ORDER BY AID DESC) AS Sub)"

    '        Dim lp As String = "(SELECT TOP(1) CASE WHEN S.FPrice > 0 THEN (S.FPrice * S.CuryRate) 
    '                        ELSE S.Price   END  FROM TblPurchase As S
    '                WHERE S.Barcode = D.Barcode AND S.rKey = D.rKey AND S.Store = D.Store  ORDER BY S.AID DESC) AS LPrice"

    '        Dim fifo As String = "(CASE WHEN D.FPrice > 0 THEN (D.FPrice  * D.CuryRate) ELSE D.Price  END) as Price"
    '        Dim Sq_ As String = "Select D.Store,Sum(FifoQty * " & fifo & ") as FifiAmt,Sum(FifoQty * " & lp & ") as LpAmt,Sum(FifoQty * " & avg & ") as AvAmt  from TblPurchase as D Where   rKey = '" & RegKey & "' Group By Store"
    '        da1 = New SqlDataAdapter(Sq_, conn)
    '        da1.Fill(ds1, "F")
    '        If ds1.Tables("F").Rows().Count > 0 Then
    '            For i As Integer = 0 To ds1.Tables("F").Rows.Count - 1
    '                Ins = Ins & "INSERT INTO TblStockClosing (FifiAmt,LpAmt,AvAmt,Store,rKey) values  ('" &
    '                    ds1.Tables("F").Rows(i).Item("FifiAmt") & "','" & ds1.Tables("F").Rows(i).Item("LpAmt") & "','" & ds1.Tables("F").Rows(i).Item("AvAmt") & "','" & ds1.Tables("F").Rows(i).Item("Store") & "',);"
    '            Next
    '        End If
    '        ExceuteSql(Ins)
    '    End Function
    Private Sub LogOut_Cal()
        Try
            If Intr_Condi = True Then
                'LoadBalance()
            Else
                Dim i As Integer = 0

                DgvUSing.Rows.Add()
                DgvUSing.Rows(i).Cells(0).Value = "စာရင်းဖွင့်ငွေသား"
                DgvUSing.Rows(i).Cells(1).Value = 0
                DgvUSing.Rows(i).Height = 38
                i += 1

                DgvUSing.Rows.Add()
                DgvUSing.Rows(i).Cells(0).Value = "လက်ငင်းရောင်းရငွေ"
                DgvUSing.Rows(i).Cells(1).Value = 0
                DgvUSing.Rows(i).Height = 38
                i += 1

                DgvUSing.Rows.Add()
                DgvUSing.Rows(i).Cells(0).Value = "ရရန်ရှိ (ရ)" ' "အကြွေးရငွေသား"
                DgvUSing.Rows(i).Cells(1).Value = 0
                DgvUSing.Rows(i).Height = 38
                i += 1

                '==========
                DgvUSing.Rows.Add()
                DgvUSing.Rows(i).Cells(0).Value = "အသုံးစားရိတ်"
                DgvUSing.Rows(i).Cells(1).Value = 0
                DgvUSing.Rows(i).Height = 38
                i += 1

                DgvUSing.Rows.Add()
                DgvUSing.Rows(i).Cells(0).Value = "အရောင်းပြန်အမ်းငွေ"
                DgvUSing.Rows(i).Cells(1).Value = 0
                DgvUSing.Rows(i).Height = 38
                i += 1

                DgvUSing.Rows.Add()
                DgvUSing.Rows(i).Cells(0).Value = "ပေးရန်ရှိ (ပေး)" ' "ဖေါက်သည်ပေးငွေ"
                DgvUSing.Rows(i).Cells(1).Value = 0
                DgvUSing.Rows(i).Height = 38
                i += 1
                '==========
                DgvUSing.Rows.Add()
                DgvUSing.Rows(i).Cells(0).Value = "စာရင်းပိတ်ငွေသား"
                DgvUSing.Rows(i).Cells(0).Style.Font = Ft11b
                DgvUSing.Rows(i).Cells(1).Value = 0
                DgvUSing.Rows(i).Height = 38
                i += 1
                '==========

                DgvUSing.Rows.Add()
                DgvUSing.Rows(i).Cells(0).Value = "ဘဏ်ဖြင့်ရရန်ရှိ(ရ)"
                DgvUSing.Rows(i).Cells(0).Style.ForeColor = Color.FromArgb(153, 153, 153)
                DgvUSing.Rows(i).Cells(1).Value = 0
                DgvUSing.Rows(i).Height = 38
                i += 1

                DgvUSing.Rows.Add()
                DgvUSing.Rows(i).Cells(0).Value = "ဘဏ်ဖြင့်ရောင်းရငွေ"
                DgvUSing.Rows(i).Cells(0).Style.ForeColor = Color.FromArgb(153, 153, 153)
                DgvUSing.Rows(i).Cells(1).Value = 0
                DgvUSing.Rows(i).Height = 38
                i += 1

                DgvUSing.Rows.Add()
                DgvUSing.Rows(i).Cells(0).Value = "အကြွေးဖြင့်ရောင်းရငွေ"
                DgvUSing.Rows(i).Cells(0).Style.ForeColor = Color.FromArgb(153, 153, 153)
                DgvUSing.Rows(i).Cells(1).Value = 0
                DgvUSing.Rows(i).Height = 38
                i += 1

                DgvUSing.Rows.Add()
                DgvUSing.Rows(i).Cells(0).Value = "ဘဏ်ဖြင့် ပေးရန်ရှိ (ပေး)"
                DgvUSing.Rows(i).Cells(1).Value = 0
                DgvUSing.Rows(i).Cells(0).Style.ForeColor = Color.FromArgb(153, 153, 153)
                DgvUSing.Rows(i).Height = 38
                i += 1

                DgvUSing.Rows.Add()
                DgvUSing.Rows(i).Cells(0).Value = "လျှော့ငွေစုစုပေါင်း"
                DgvUSing.Rows(i).Cells(0).Style.ForeColor = Color.FromArgb(153, 153, 153)
                DgvUSing.Rows(i).Cells(1).Value = 0
                DgvUSing.Rows(i).Height = 38
                i += 1

                DgvUSing.Rows.Add()
                DgvUSing.Rows(i).Cells(0).Value = "ဘဏ်ဖြင့်အသုံးစားရိတ်"
                DgvUSing.Rows(i).Cells(0).Style.ForeColor = Color.FromArgb(153, 153, 153)
                DgvUSing.Rows(i).Cells(1).Value = 0
                DgvUSing.Rows(i).Height = 38
                i += 1

                DgvUSing.Rows.Add()
                DgvUSing.Rows(i).Cells(0).Value = "ဘဏ်ဖြင့်အရောင်းပြန်အမ်း"
                DgvUSing.Rows(i).Cells(0).Style.ForeColor = Color.FromArgb(153, 153, 153)
                DgvUSing.Rows(i).Cells(1).Value = 0
                DgvUSing.Rows(i).Height = 38
                i += 1

                DgvUSing.Rows.Add()
                DgvUSing.Rows(i).Cells(0).Value = "စုစုပေါင်းရောင်းရငွေ"
                DgvUSing.Rows(i).Cells(0).Style.Font = Ft11b
                DgvUSing.Rows(i).Cells(1).Value = 0
                DgvUSing.Rows(i).Height = 38
                i += 1
                lblTotal.Text = "0"
            End If
        Catch ex As Exception

        End Try
    End Sub

    'Private Sub LoadBalance()
    '    Dim Dt As String = " and IDate = '" + Today.Date + "'"
    '    Dim dt_1 As String = Dt.Replace("/", "^")
    '    Dim Stroe_ As String = LoginStore.Replace("/", "^")
    '    Stroe_ = Stroe_.Replace("+", "§")
    '    Dim DtR As String = " and RDate = '" + Today.Date + "'"
    '    Dim dt_2 As String = DtR.Replace("/", "^")

    '    Dim url_ As String = "http://" & SrvIPAddress & ":8015/api/MiniPosGet/GetLogOut_V4/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey & "/" & dt_1 & "/" & Stroe_ + "/" + dt_2
    '    Dim dt_get As DataTable = Api_DtTable(url_)
    '    If dt_get.Rows.Count > 0 Then
    '        DgvUSing.Rows.Clear()
    '        Dim i As Integer = 0

    '        DgvUSing.Rows.Add()
    '        DgvUSing.Rows(i).Cells(0).Value = "စာရင်းဖွင့်ငွေသား"
    '        DgvUSing.Rows(i).Cells(1).Value = dt_get.Rows(0).Item("Opening")
    '        DgvUSing.Rows(i).Cells(0).Style.Font = Ft11b
    '        DgvUSing.Rows(i).Cells(0).Style.ForeColor = Color.FromArgb(153, 153, 153)
    '        DgvUSing.Rows(i).Height = 38
    '        i += 1

    '        DgvUSing.Rows.Add()
    '        DgvUSing.Rows(i).Cells(0).Value = "လက်ငင်းရောင်းရငွေ"
    '        DgvUSing.Rows(i).Cells(1).Value = dt_get.Rows(0).Item("CashAmt")
    '        DgvUSing.Rows(i).Cells(0).Style.Font = Ft11b
    '        DgvUSing.Rows(i).Cells(0).Style.ForeColor = Color.FromArgb(153, 153, 153)
    '        DgvUSing.Rows(i).Height = 38
    '        i += 1

    '        '==========
    '        DgvUSing.Rows.Add()
    '        DgvUSing.Rows(i).Cells(0).Value = "အသုံးစားရိတ်"
    '        DgvUSing.Rows(i).Cells(1).Value = dt_get.Rows(0).Item("getUsing")
    '        DgvUSing.Rows(i).Height = 38
    '        i += 1

    '        DgvUSing.Rows.Add()
    '        DgvUSing.Rows(i).Cells(0).Value = "အရောင်းပြန်အမ်းငွေ"
    '        DgvUSing.Rows(i).Cells(1).Value = dt_get.Rows(0).Item("SRAmt")
    '        DgvUSing.Rows(i).Height = 38
    '        i += 1

    '        DgvUSing.Rows.Add()
    '        DgvUSing.Rows(i).Cells(0).Value = "ပေးရန်ရှိ (ပေး)" ' "ဖေါက်သည်ပေးငွေ"
    '        DgvUSing.Rows(i).Cells(1).Value = dt_get.Rows(0).Item("ReturnCredit")
    '        DgvUSing.Rows(i).Height = 38
    '        i += 1
    '        '==========
    '        closeAmt = (dt_get.Rows(0).Item("Opening") + dt_get.Rows(0).Item("CashAmt") + dt_get.Rows(0).Item("getCredit")) -
    '                            (dt_get.Rows(0).Item("getUsing") + dt_get.Rows(0).Item("SRAmt") + dt_get.Rows(0).Item("ReturnCredit"))
    '        DgvUSing.Rows.Add()
    '        DgvUSing.Rows(i).Cells(0).Value = "စာရင်းပိတ်ငွေသား"
    '        DgvUSing.Rows(i).Cells(0).Style.Font = Ft11b
    '        DgvUSing.Rows(i).Cells(1).Value = closeAmt
    '        DgvUSing.Rows(i).Height = 38
    '        i += 1
    '        '==========

    '        DgvUSing.Rows.Add()
    '        DgvUSing.Rows(i).Cells(0).Value = "ဘဏ်ဖြင့်ရရန်ရှိ(ရ)"
    '        DgvUSing.Rows(i).Cells(0).Style.ForeColor = Color.FromArgb(153, 153, 153)
    '        DgvUSing.Rows(i).Cells(1).Value = dt_get.Rows(0).Item("getCreditBank")
    '        DgvUSing.Rows(i).Height = 38
    '        i += 1

    '        DgvUSing.Rows.Add()
    '        DgvUSing.Rows(i).Cells(0).Value = "ဘဏ်ဖြင့်ရောင်းရငွေ"
    '        DgvUSing.Rows(i).Cells(0).Style.ForeColor = Color.FromArgb(153, 153, 153)
    '        DgvUSing.Rows(i).Cells(1).Value = dt_get.Rows(0).Item("BkSAmt")
    '        DgvUSing.Rows(i).Height = 38
    '        i += 1

    '        DgvUSing.Rows.Add()
    '        DgvUSing.Rows(i).Cells(0).Value = "အကြွေးဖြင့်ရောင်းရငွေ"
    '        DgvUSing.Rows(i).Cells(0).Style.ForeColor = Color.FromArgb(153, 153, 153)
    '        DgvUSing.Rows(i).Cells(1).Value = dt_get.Rows(0).Item("CrdSAmt")
    '        DgvUSing.Rows(i).Height = 38
    '        i += 1

    '        DgvUSing.Rows.Add()
    '        DgvUSing.Rows(i).Cells(0).Value = "ဘဏ်ဖြင့်ပေးရန်ရှိ (ပေး)"
    '        DgvUSing.Rows(i).Cells(1).Value = dt_get.Rows(0).Item("ReturnCredit_b")
    '        DgvUSing.Rows(i).Cells(0).Style.ForeColor = Color.FromArgb(153, 153, 153)
    '        DgvUSing.Rows(i).Height = 38
    '        i += 1

    '        DgvUSing.Rows.Add()
    '        DgvUSing.Rows(i).Cells(0).Value = "လျှော့ငွေစုစုပေါင်း"
    '        DgvUSing.Rows(i).Cells(0).Style.ForeColor = Color.FromArgb(153, 153, 153)
    '        DgvUSing.Rows(i).Cells(1).Value = dt_get.Rows(0).Item("TotalDisc")
    '        DgvUSing.Rows(i).Height = 38
    '        i += 1

    '        DgvUSing.Rows.Add()
    '        DgvUSing.Rows(i).Cells(0).Value = "ဘဏ်ဖြင့်အသုံးစားရိတ်"
    '        DgvUSing.Rows(i).Cells(0).Style.ForeColor = Color.FromArgb(153, 153, 153)
    '        DgvUSing.Rows(i).Cells(1).Value = dt_get.Rows(0).Item("getUsing_b")
    '        DgvUSing.Rows(i).Height = 38
    '        i += 1

    '        DgvUSing.Rows.Add()
    '        DgvUSing.Rows(i).Cells(0).Value = "ဘဏ်ဖြင့်အရောင်းပြန်အမ်း"
    '        DgvUSing.Rows(i).Cells(0).Style.ForeColor = Color.FromArgb(153, 153, 153)
    '        DgvUSing.Rows(i).Cells(1).Value = dt_get.Rows(0).Item("b_SRAmt")
    '        DgvUSing.Rows(i).Height = 38
    '        i += 1

    '        Dim TotalSale As Double = (dt_get.Rows(0).Item("CashAmt") + dt_get.Rows(0).Item("CrdSAmt") + dt_get.Rows(0).Item("BkSAmt"))
    '        'txtStTotalSaleAmt.Text = Tp(TotalSale)
    '        DgvUSing.Rows.Add()
    '        DgvUSing.Rows(i).Cells(0).Value = "စုစုပေါင်းရောင်းရငွေ"
    '        DgvUSing.Rows(i).Cells(0).Style.Font = Ft11b
    '        DgvUSing.Rows(i).Cells(1).Value = TotalSale
    '        DgvUSing.Rows(i).Height = 38
    '        i += 1
    '        lblTotal.Text = Tp(closeAmt)
    '    End If
    'End Sub
End Class
