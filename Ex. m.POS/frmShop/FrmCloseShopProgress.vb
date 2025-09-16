Imports System.Data.SqlClient

Public Class FrmCloseShopProgress
    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        UpdCurrentStock()
    End Sub

    Private Sub BackgroundWorker1_ProgressChanged(sender As Object, e As System.ComponentModel.ProgressChangedEventArgs) Handles BackgroundWorker1.ProgressChanged
        ProgressBar1.Value = e.ProgressPercentage
        lblProgrssStd.Text = "Processing....." & ProgressBar1.Value.ToString() & "%"
    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        MsgBox("Complete!")
        Me.Close()
    End Sub

    Private Sub FrmExportToExcelProgrss_Load(sender As Object, e As EventArgs) Handles Me.Load
        BackgroundWorker1.RunWorkerAsync()
    End Sub
    Public Async Sub UpdCurrentStock()
        Try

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
            Dim rw As Integer = ds.Tables("E").Rows().Count
            If rw > 0 Then
                For j As Integer = 0 To rw - 1
                    If ds.Tables("E").Rows(j).Item("Quantity") <> ds.Tables("E").Rows(j).Item("EQQty") Then
                        Exq_ = Exq_ & "UPDATE TblStock  set Qty = '" & ds.Tables("E").Rows(j).Item("EQQty") & "' where  Barcode = N'" & ds.Tables("E").Rows(j).Item("Barcode").ToString & "' and Store = N'" & ds.Tables("E").Rows(j).Item("Store").ToString & "'  and rKey = '" & RegKey & "';"
                    End If
                    If ds.Tables("E").Rows(j).Item("PPQty") <> ds.Tables("E").Rows(j).Item("EQQty") Then
                        Exq_ = Exq_ & JustPPrice_off(ds.Tables("E").Rows(j).Item("Barcode").ToString, ds.Tables("E").Rows(j).Item("EQQty"), ds.Tables("E").Rows(j).Item("Store").ToString)
                    End If
                    If (j Mod 100) = 0 Then
                        If Exq_ <> "" Then
                            CreateTBL(Exq_)
                            Exq_ = ""
                        End If
                    End If
                    If rw <> 1 Then
                        Dim Pc As Integer = (j * 200) / (rw - 1)
                        If Pc <= 100 Then BackgroundWorker1.ReportProgress(Pc)
                    Else
                        BackgroundWorker1.ReportProgress(100)
                    End If
                Next
            End If
            If Exq_ <> "" Then
                CreateTBL(Exq_)
            End If
            Exq_ = Exq_ & "Update TblStore Set AdjDay = '" & Today.Day & "' Where Store = N'" & LoginStore & "'  and rKey = '" & RegKey & "';"
            Await CreateTBLAsync(Exq_)

        Catch ex As Exception

        End Try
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

End Class