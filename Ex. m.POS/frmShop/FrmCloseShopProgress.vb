Imports Newtonsoft.Json.Linq

Public Class FrmCloseShopProgress
    Public DoUpdStock As Boolean
    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        Dim rtn As String = "true"
        If DoUpdStock = False Then
            Dim bcode As String = "All"
            Dim imei As Integer = 0
            If is_ImeiUsed Then imei = 1
            Dim exp As Integer = 0
            If is_ExpiredUsed Then exp = 1
            'rtn = GetDataFromApi("http://" & ApiUrl & "/api/Shop/UpdCurrentStock_dt/" & DbName & "/" & LoginStore & "/" & bcode & "/" & RegKey & "/" & imei & "/" & exp)

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("Store") = LoginStore
            jsonObject("bCode") = bcode
            jsonObject("isIMEIUsed") = imei
            jsonObject("is_ExpiredUsed") = exp
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_DT("Shop/UpdCurrentStock_dt_2", jsonToSend)
            If api.Success Then
                rtn = api.val_1
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                'Exit Sub
            End If
        End If
        If rtn <> "True" Then
            MsgBox(rtn)
        End If
        Try
            If LoginStore <> "Nothing" Then
                Dim jsonObjectnew As New JObject()
                jsonObjectnew("LoginCashAccount") = LoginCashAccount
                jsonObjectnew("RegKey") = RegKey
                jsonObjectnew("LoginUser") = LoginUser
                jsonObjectnew("RegAcNo") = RegAcNo
                jsonObjectnew("LoginStore") = LoginStore
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim dt_s As DataTable
                dt_s = PostJsonToGetDt("Logout/Close_ShopFunction", jsonToSendnew)
                If dt_s.Rows.Count > 0 Then
                    SetToLocalDb(dt_s)
                End If

                If DbName = "ExcellentOfflinePOS_PRO" Then
                    Dim offClose As String = GetDataFromApi("http://" & ApiUrl & "/api/OffReg/DailyJob")
                    If offClose <> "ok" Then
                        MsgBox("error: Daily insert!")
                    End If
                End If
            End If


            e.Result = "true"
        Catch ex As Exception
            e.Result = "false"
        End Try
        'ဒီမှာ Close shop ထည့်ရန်
        '    imei -exp redown
    End Sub
    Private Sub SetToLocalDb(ByVal dt_s As DataTable)
        Dim dl As String = "Delete From   TblStockIMEI;" +
               "Delete From    TblPurchasePrice;"
        If CreateTBL_Off(dl) Then
            Dim exSlite As String = ""
            If dt_s.Rows().Count > 1 Then '1 row မှာ default empty ထည့်ထားတယ်
                For j As Integer = 0 To dt_s.Rows().Count - 1
                    With dt_s.Rows(j)
                        Dim cl As String = .Item("sColumns").ToString()
                        Dim dat As String = .Item("sData").ToString().Replace("¢", "'")
                        exSlite = exSlite & cl & dat & ";"
                    End With
                    If (j > 0 And j Mod 100) = 0 Then
                        If CreateTBL_Off(exSlite) Then
                            exSlite = ""
                        End If
                    End If
                Next
            End If
            If exSlite <> "" Then
                CreateTBL_Off(exSlite)
            End If
        End If
    End Sub
    Private Sub BackgroundWorker1_ProgressChanged(sender As Object, e As System.ComponentModel.ProgressChangedEventArgs) Handles BackgroundWorker1.ProgressChanged
        ProgressBar1.Value = e.ProgressPercentage
        lblProgrssStd.Text = "App Closing ............" & ProgressBar1.Value.ToString() & "%"
    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        Dim result As String = e.Result 'Convert.ToInt32()
        If result = "true" Then
            MessageBox.Show("✅ Success!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Else
            MessageBox.Show("❌ Failed!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
        End
    End Sub

    Private Sub FrmExportToExcelProgrss_Load(sender As Object, e As EventArgs) Handles Me.Load
        ProgressBar1.Style = ProgressBarStyle.Marquee
        ProgressBar1.MarqueeAnimationSpeed = 30   ' Speed adjust (ms)
        BackgroundWorker1.RunWorkerAsync()
    End Sub
    'Public Function UpdCurrentStock_dt() As Integer
    '    Dim result As Integer = -1
    '    Try
    '        Dim imei As Integer = 0
    '        If is_ImeiUsed Then imei = 1
    '        Dim exp As Integer = 0
    '        If is_ExpiredUsed Then exp = 1

    '        Dim cmd As SqlCommand = New SqlCommand("sp_AdjustAllStockQtyDaily", conn)
    '        cmd.CommandType = CommandType.StoredProcedure
    '        cmd.Parameters.AddWithValue("@Store", LoginStore)
    '        cmd.Parameters.AddWithValue("@RegKey", RegKey)
    '        cmd.Parameters.AddWithValue("@isExpireUsed", exp)
    '        cmd.Parameters.AddWithValue("@isIMEIUsed", imei)
    '        cmd.Parameters.AddWithValue("@SingleBarcode", DBNull.Value) 'If(String.IsNullOrEmpty(st), DBNull.Value, st))

    '        Dim returnParam As New SqlParameter()
    '        returnParam.Direction = ParameterDirection.ReturnValue
    '        cmd.Parameters.Add(returnParam)
    '        If conn.State = ConnectionState.Closed Then conn.Open()

    '        cmd.ExecuteNonQuery()
    '        If conn.State = ConnectionState.Open Then conn.Close()
    '        ' Get return value
    '        result = Convert.ToInt32(returnParam.Value)

    '        Return result
    '    Catch ex As Exception
    '        If conn.State = ConnectionState.Open Then conn.Close()
    '        Return result
    '    End Try
    'End Function

    'Public Sub UpdCurrentStock()
    '    Dim str_4 As String = "SELECT Count(IMEI)   FROM TblStockIMEI AS S
    '        WHERE (Barcode = C.Barcode) AND (Store = C.Store) AND (rKey = C.rKey),0) AS Quantity,
    '        ((SELECT ROUND(SUM(Qty), 5) AS A  FROM TblPurchase AS S
    '        WHERE (Barcode = C.Barcode) AND (Store = C.Store) AND (rKey = C.rKey)) +
    '        (SELECT ROUND(SUM(cQty), 5) AS A  FROM TblConversionCreate AS S
    '        WHERE (CBarcode = C.Barcode) AND (CStore = C.Store) AND (rKey = C.rKey)) +
    '        (SELECT ROUND(SUM(Qty), 5) AS A  FROM TblStockTranfer AS S
    '        WHERE (Barcode = C.Barcode) AND (ToStore = C.Store) AND (rKey = C.rKey)) -
    '        (SELECT ROUND(SUM(Qty), 5) AS A  FROM TblStockTranfer AS S
    '        WHERE (Barcode = C.Barcode) AND (FrmStore = C.Store) AND (rKey = C.rKey))) -(
    '        (SELECT ROUND(SUM(pQty), 5) AS A  FROM TblSale AS S
    '        WHERE (Barcode = C.Barcode) AND (Store = C.Store) AND (rKey = C.rKey))  +
    '        (SELECT ROUND(SUM(pQty), 5) AS A  FROM TblUsgDmg AS S
    '        WHERE (Barcode = C.Barcode) AND (Store = C.Store) AND (rKey = C.rKey)) +
    '        (SELECT ROUND(SUM(Qty), 5) AS A  FROM TblConversionCreate AS S
    '        WHERE (Barcode = C.Barcode) AND (Store = C.Store) AND (rKey = C.rKey))),0) As EQQty,
    '        (SELECT ROUND(SUM(Qty), 5) AS A  FROM TblPurchasePrice AS S
    '        WHERE (SName = C.Barcode) AND (Store = C.Store) AND (rKey = C.rKey)) AS PPQty
    '        FROM(SELECT DISTINCT Barcode, Store, rKey  FROM TblSale
    '        WHERE (rKey = '" & RegKey & "') AND (Store = N'" & LoginStore & "')   AND (Barcode <> '')
    '        UNION  SELECT DISTINCT Barcode, Store, rKey  FROM TblPurchase
    '        WHERE (rKey = '" & RegKey & "') AND (Store = N'" & LoginStore & "')   AND (Barcode <> '')
    '        UNION SELECT DISTINCT CBarcode as Barcode,CStore as Store, rKey  FROM TblConversionCreate
    '        WHERE (rKey = '" & RegKey & "') AND (CStore = N'" & LoginStore & "') AND (CBarcode <> '')
    '        UNION SELECT DISTINCT Barcode, Store, rKey  FROM TblUsgDmg
    '        WHERE (rKey = '" & RegKey & "') AND (Store = N'" & LoginStore & "')   AND (Barcode <> '')
    '        UNION SELECT DISTINCT Barcode,Store, rKey  FROM TblConversionCreate
    '        WHERE (rKey = '" & RegKey & "') AND (Store = N'" & LoginStore & "')   AND (Barcode <> '')
    '        UNION SELECT DISTINCT Barcode,FrmStore as Store, rKey  FROM TblStockTranfer
    '        WHERE (rKey = '" & RegKey & "') AND (FrmStore = N'" & LoginStore & "')   AND (Barcode <> '')
    '        UNION SELECT DISTINCT Barcode,ToStore as Store, rKey  FROM TblStockTranfer
    '        WHERE (rKey = '" & RegKey & "') AND (ToStore = N'" & LoginStore & "')   AND (Barcode <> '')
    '        UNION SELECT DISTINCT SName as Barcode,Store, rKey  FROM TblPurchasePrice
    '        WHERE (rKey = '" & RegKey & "') AND (Store = N'" & LoginStore & "') AND (SName <> '')
    '        ) AS C ORDER BY Barcode"

    '    Try
    '        Dim Exq_ As String = ""
    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet
    '        Dim str As String = "SELECT Barcode, Store, rKey,ISNULL((SELECT ROUND(SUM(Qty), 5) AS A  FROM TblStock AS S
    '        WHERE (Barcode = C.Barcode) AND (Store = C.Store) AND (rKey = C.rKey),0) AS Quantity,
    '        ((SELECT ROUND(SUM(Qty), 5) AS A  FROM TblPurchase AS S
    '        WHERE (Barcode = C.Barcode) AND (Store = C.Store) AND (rKey = C.rKey)) +
    '        (SELECT ROUND(SUM(cQty), 5) AS A  FROM TblConversionCreate AS S
    '        WHERE (CBarcode = C.Barcode) AND (CStore = C.Store) AND (rKey = C.rKey)) +
    '        (SELECT ROUND(SUM(Qty), 5) AS A  FROM TblStockTranfer AS S
    '        WHERE (Barcode = C.Barcode) AND (ToStore = C.Store) AND (rKey = C.rKey)) -
    '        (SELECT ROUND(SUM(Qty), 5) AS A  FROM TblStockTranfer AS S
    '        WHERE (Barcode = C.Barcode) AND (FrmStore = C.Store) AND (rKey = C.rKey))) -(
    '        (SELECT ROUND(SUM(pQty), 5) AS A  FROM TblSale AS S
    '        WHERE (Barcode = C.Barcode) AND (Store = C.Store) AND (rKey = C.rKey))  +
    '        (SELECT ROUND(SUM(pQty), 5) AS A  FROM TblUsgDmg AS S
    '        WHERE (Barcode = C.Barcode) AND (Store = C.Store) AND (rKey = C.rKey)) +
    '        (SELECT ROUND(SUM(Qty), 5) AS A  FROM TblConversionCreate AS S
    '        WHERE (Barcode = C.Barcode) AND (Store = C.Store) AND (rKey = C.rKey))),0) As EQQty,
    '        (SELECT ROUND(SUM(Qty), 5) AS A  FROM TblPurchasePrice AS S
    '        WHERE (SName = C.Barcode) AND (Store = C.Store) AND (rKey = C.rKey)) AS PPQty
    '        FROM(SELECT DISTINCT Barcode, Store, rKey  FROM TblSale
    '        WHERE (rKey = '" & RegKey & "') AND (Store = N'" & LoginStore & "')   AND (Barcode <> '')
    '        UNION  SELECT DISTINCT Barcode, Store, rKey  FROM TblPurchase
    '        WHERE (rKey = '" & RegKey & "') AND (Store = N'" & LoginStore & "')   AND (Barcode <> '')
    '        UNION SELECT DISTINCT CBarcode as Barcode,CStore as Store, rKey  FROM TblConversionCreate
    '        WHERE (rKey = '" & RegKey & "') AND (CStore = N'" & LoginStore & "') AND (CBarcode <> '')
    '        UNION SELECT DISTINCT Barcode, Store, rKey  FROM TblUsgDmg
    '        WHERE (rKey = '" & RegKey & "') AND (Store = N'" & LoginStore & "')   AND (Barcode <> '')
    '        UNION SELECT DISTINCT Barcode,Store, rKey  FROM TblConversionCreate
    '        WHERE (rKey = '" & RegKey & "') AND (Store = N'" & LoginStore & "')   AND (Barcode <> '')
    '        UNION SELECT DISTINCT Barcode,FrmStore as Store, rKey  FROM TblStockTranfer
    '        WHERE (rKey = '" & RegKey & "') AND (FrmStore = N'" & LoginStore & "')   AND (Barcode <> '')
    '        UNION SELECT DISTINCT Barcode,ToStore as Store, rKey  FROM TblStockTranfer
    '        WHERE (rKey = '" & RegKey & "') AND (ToStore = N'" & LoginStore & "')   AND (Barcode <> '')
    '        UNION SELECT DISTINCT SName as Barcode,Store, rKey  FROM TblPurchasePrice
    '        WHERE (rKey = '" & RegKey & "') AND (Store = N'" & LoginStore & "') AND (SName <> '')
    '        ) AS C ORDER BY Barcode"

    '        Dim query As String = "DECLARE @rKey  nvarchar(50) ='" & RegKey & "';        
    'DECLARE @store nvarchar(50) = N'" & LoginStore & "';
    '/* 1. Base list of (Barcode, Store, rKey) */
    'WITH base AS (
    '    SELECT DISTINCT Barcode, Store, rKey
    '    FROM (
    '        SELECT Barcode, Store, rKey          FROM TblSale             WHERE rKey=@rKey AND Store=@store AND Barcode<>''
    '        UNION ALL
    '        SELECT Barcode, Store, rKey          FROM TblPurchase         WHERE rKey=@rKey AND Store=@store AND Barcode<>''
    '        UNION ALL
    '        SELECT CBarcode, CStore, rKey       FROM TblConversionCreate WHERE rKey=@rKey AND CStore=@store AND CBarcode<>''
    '        UNION ALL
    '        SELECT Barcode, Store, rKey          FROM TblUsgDmg           WHERE rKey=@rKey AND Store=@store AND Barcode<>''
    '        UNION ALL
    '        SELECT Barcode, Store, rKey          FROM TblConversionCreate WHERE rKey=@rKey AND Store=@store AND Barcode<>''
    '        UNION ALL
    '        SELECT Barcode, FrmStore, rKey       FROM TblStockTranfer     WHERE rKey=@rKey AND FrmStore=@store AND Barcode<>''
    '        UNION ALL
    '        SELECT Barcode, ToStore, rKey        FROM TblStockTranfer     WHERE rKey=@rKey AND ToStore=@store AND Barcode<>''     
    '		--New
    '		UNION ALL
    '        SELECT BCode AS Barcode, Store, rKey    FROM TblSSaveDraft    WHERE rKey=@rKey AND Store=@store AND BCode<>'' AND (OdType = 1)
    '		UNION ALL
    '		  SELECT Barcode, Store, rKey  FROM     TblStkAdj   WHERE  (rKey = @rKey) AND (Store =@store) AND (Barcode <> '')
    '		)
    '	 x),
    '/* 2. One aggregate row per source table */
    'stk      AS (SELECT Barcode, Store, rKey, SUM(Qty)   AS stkQty      FROM TblStock  WHERE rKey=@rKey GROUP BY Barcode,Store,rKey),
    'pur      AS (SELECT Barcode, Store, rKey, SUM(Qty)           AS purQty      FROM TblPurchase      WHERE rKey=@rKey GROUP BY Barcode,Store,rKey),
    'convIn   AS (SELECT CBarcode AS Barcode, CStore AS Store, rKey, SUM(cQty) AS convInQty
    '             FROM TblConversionCreate WHERE rKey=@rKey GROUP BY CBarcode,CStore,rKey),
    'tranIn   AS (SELECT Barcode, ToStore  AS Store, rKey, SUM(Qty) AS tranInQty
    '             FROM TblStockTranfer WHERE rKey=@rKey GROUP BY Barcode,ToStore,rKey),
    'tranOut  AS (SELECT Barcode, FrmStore AS Store, rKey, SUM(Qty) AS tranOutQty
    '             FROM TblStockTranfer WHERE rKey=@rKey GROUP BY Barcode,FrmStore,rKey),
    'sale     AS (SELECT Barcode, Store, rKey, SUM(pQty)          AS saleQty     FROM TblSale             WHERE rKey=@rKey GROUP BY Barcode,Store,rKey),
    'usgdmg   AS (SELECT Barcode, Store, rKey, SUM(pQty)          AS usdQty      FROM TblUsgDmg           WHERE rKey=@rKey GROUP BY Barcode,Store,rKey),
    'convOut  AS (SELECT Barcode, Store, rKey, SUM(Qty)           AS convOutQty FROM TblConversionCreate WHERE rKey=@rKey GROUP BY Barcode,Store,rKey),
    'draftOut  AS (SELECT BCode AS Barcode, Store, rKey, SUM(Qty)           AS draftOutQty FROM TblSSaveDraft WHERE rKey=@rKey  AND  (OdType = 1) GROUP BY BCode,Store,rKey),
    'adj  AS (SELECT Barcode, Store, rKey, SUM(dfQty)           AS AdjQty FROM TblStkAdj WHERE rKey=@rKey GROUP BY Barcode,Store,rKey)
    'SELECT   b.Barcode,b.Store,b.rKey,isnull(stk.stkQty,0)  AS Quantity,(isnull(pur.purQty,0)   + isnull(convIn.convInQty,0)   + isnull(tranIn.tranInQty,0)) -
    ' (isnull(tranOut.tranOutQty,0)   + isnull(sale.saleQty,0) + isnull(usgdmg.usdQty,0)   + isnull(convOut.convOutQty,0) + ISNULL(draftOut.draftOutQty,0)) + ISNULL(adj.AdjQty,0)  AS EQQty
    ' FROM     base      AS b
    'LEFT JOIN stk      ON stk.Barcode   = b.Barcode AND stk.Store   = b.Store AND stk.rKey   = b.rKey
    'LEFT JOIN pur      ON pur.Barcode   = b.Barcode AND pur.Store   = b.Store AND pur.rKey   = b.rKey
    'LEFT JOIN convIn   ON convIn.Barcode= b.Barcode AND convIn.Store= b.Store AND convIn.rKey= b.rKey
    'LEFT JOIN tranIn   ON tranIn.Barcode= b.Barcode AND tranIn.Store= b.Store AND tranIn.rKey= b.rKey
    'LEFT JOIN tranOut  ON tranOut.Barcode= b.Barcode AND tranOut.Store= b.Store AND tranOut.rKey= b.rKey
    'LEFT JOIN sale     ON sale.Barcode  = b.Barcode AND sale.Store  = b.Store AND sale.rKey  = b.rKey
    'LEFT JOIN usgdmg   ON usgdmg.Barcode= b.Barcode AND usgdmg.Store= b.Store AND usgdmg.rKey= b.rKey
    'LEFT JOIN convOut  ON convOut.Barcode= b.Barcode AND convOut.Store= b.Store AND convOut.rKey= b.rKey
    'LEFT JOIN draftOut       ON draftOut.Barcode    = b.Barcode AND draftOut.Store = b.Store AND draftOut.rKey = b.rKey
    'LEFT JOIN adj       ON adj.Barcode    = b.Barcode AND adj.Store    = b.Store AND adj.rKey    = b.rKey
    'ORDER BY b.Barcode;"
    '        If is_ExpiredUsed = True Then
    '            query = "DECLARE @rKey  nvarchar(50) ='" & RegKey & "';        
    'DECLARE @store nvarchar(50) = N'" & LoginStore & "';
    'WITH base AS (
    '    SELECT DISTINCT Barcode, Store, rKey
    '    FROM (
    '        SELECT Barcode, Store, rKey          FROM TblSale             WHERE rKey=@rKey AND Store=@store AND Barcode<>''
    '        UNION ALL
    '        SELECT Barcode, Store, rKey          FROM TblPurchase         WHERE rKey=@rKey AND Store=@store AND Barcode<>''
    '        UNION ALL
    '        SELECT CBarcode, CStore, rKey       FROM TblConversionCreate WHERE rKey=@rKey AND CStore=@store AND CBarcode<>''
    '        UNION ALL
    '        SELECT Barcode, Store, rKey          FROM TblUsgDmg           WHERE rKey=@rKey AND Store=@store AND Barcode<>''
    '        UNION ALL
    '        SELECT Barcode, Store, rKey          FROM TblConversionCreate WHERE rKey=@rKey AND Store=@store AND Barcode<>''
    '        UNION ALL
    '        SELECT Barcode, FrmStore, rKey       FROM TblStockTranfer     WHERE rKey=@rKey AND FrmStore=@store AND Barcode<>''
    '        UNION ALL
    '        SELECT Barcode, ToStore, rKey        FROM TblStockTranfer     WHERE rKey=@rKey AND ToStore=@store AND Barcode<>''
    '        UNION ALL
    '        SELECT SName,  Store,   rKey         FROM TblPurchasePrice    WHERE rKey=@rKey AND Store=@store AND SName<>''  AND ExpDate IS NOT NULL
    '		--New
    '		UNION ALL
    '        SELECT BCode AS Barcode, Store, rKey    FROM TblSSaveDraft    WHERE rKey=@rKey AND Store=@store AND BCode<>'' AND (OdType = 1)
    '		UNION ALL
    '		SELECT Barcode, Store, rKey  FROM     TblStkAdj   WHERE  (rKey = @rKey) AND (Store =@store) AND (Barcode <> '')
    '		UNION ALL
    '        SELECT Barcode, Store, rKey          FROM TblPurchase         WHERE rKey=@rKey AND Store=@store AND Barcode<> '' AND ExpDate IS NOT NULL
    '		)
    '	 x),
    '/* 2. One aggregate row per source table */
    'stk      AS (SELECT Barcode, Store, rKey, SUM(Qty)   AS stkQty      FROM TblStock  WHERE rKey=@rKey GROUP BY Barcode,Store,rKey),
    'pur      AS (SELECT Barcode, Store, rKey, SUM(Qty)           AS purQty      FROM TblPurchase      WHERE rKey=@rKey GROUP BY Barcode,Store,rKey),
    'convIn   AS (SELECT CBarcode AS Barcode, CStore AS Store, rKey, SUM(cQty) AS convInQty
    '             FROM TblConversionCreate WHERE rKey=@rKey GROUP BY CBarcode,CStore,rKey),
    'tranIn   AS (SELECT Barcode, ToStore  AS Store, rKey, SUM(Qty) AS tranInQty
    '             FROM TblStockTranfer WHERE rKey=@rKey GROUP BY Barcode,ToStore,rKey),
    'tranOut  AS (SELECT Barcode, FrmStore AS Store, rKey, SUM(Qty) AS tranOutQty
    '             FROM TblStockTranfer WHERE rKey=@rKey GROUP BY Barcode,FrmStore,rKey),
    'sale     AS (SELECT Barcode, Store, rKey, SUM(pQty)          AS saleQty     FROM TblSale             WHERE rKey=@rKey GROUP BY Barcode,Store,rKey),
    'usgdmg   AS (SELECT Barcode, Store, rKey, SUM(pQty)          AS usdQty      FROM TblUsgDmg           WHERE rKey=@rKey GROUP BY Barcode,Store,rKey),
    'convOut  AS (SELECT Barcode, Store, rKey, SUM(Qty)           AS convOutQty FROM TblConversionCreate WHERE rKey=@rKey GROUP BY Barcode,Store,rKey),
    'draftOut  AS (SELECT BCode AS Barcode, Store, rKey, SUM(Qty)           AS draftOutQty FROM TblSSaveDraft WHERE rKey=@rKey  AND  (OdType = 1) GROUP BY BCode,Store,rKey),
    'adj  AS (SELECT Barcode, Store, rKey, SUM(dfQty)           AS AdjQty FROM TblStkAdj WHERE rKey=@rKey GROUP BY Barcode,Store,rKey),
    'pp     AS (SELECT SName  AS Barcode, Store, rKey,isnull(SUM(Qty),0) AS ppQty   FROM TblPurchasePrice   WHERE rKey=@rKey AND ExpDate IS NOT NULL GROUP BY SName,Store,rKey),
    'isExp     AS (SELECT Barcode, Store, rKey,Max(AID) AS isExpQty   FROM TblPurchase   WHERE rKey=@rKey AND ExpDate IS NOT NULL GROUP BY Barcode,Store,rKey)    
    'SELECT   b.Barcode,b.Store,b.rKey,isnull(stk.stkQty,0)  AS Quantity,(isnull(pur.purQty,0)   + isnull(convIn.convInQty,0)   + isnull(tranIn.tranInQty,0)) -
    ' (isnull(tranOut.tranOutQty,0)   + isnull(sale.saleQty,0) + isnull(usgdmg.usdQty,0)   + isnull(convOut.convOutQty,0) + ISNULL(draftOut.draftOutQty,0)) + ISNULL(adj.AdjQty,0)  AS EQQty,
    '         ISNULL(pp.ppQty,0) as ppQty,ISNULL(isExp.isExpQty,0) as isExpHave  FROM     base      AS b
    'LEFT JOIN stk      ON stk.Barcode   = b.Barcode AND stk.Store   = b.Store AND stk.rKey   = b.rKey
    'LEFT JOIN pur      ON pur.Barcode   = b.Barcode AND pur.Store   = b.Store AND pur.rKey   = b.rKey
    'LEFT JOIN convIn   ON convIn.Barcode= b.Barcode AND convIn.Store= b.Store AND convIn.rKey= b.rKey
    'LEFT JOIN tranIn   ON tranIn.Barcode= b.Barcode AND tranIn.Store= b.Store AND tranIn.rKey= b.rKey
    'LEFT JOIN tranOut  ON tranOut.Barcode= b.Barcode AND tranOut.Store= b.Store AND tranOut.rKey= b.rKey
    'LEFT JOIN sale     ON sale.Barcode  = b.Barcode AND sale.Store  = b.Store AND sale.rKey  = b.rKey
    'LEFT JOIN usgdmg   ON usgdmg.Barcode= b.Barcode AND usgdmg.Store= b.Store AND usgdmg.rKey= b.rKey
    'LEFT JOIN convOut  ON convOut.Barcode= b.Barcode AND convOut.Store= b.Store AND convOut.rKey= b.rKey
    'LEFT JOIN pp       ON pp.Barcode    = b.Barcode AND pp.Store    = b.Store AND pp.rKey    = b.rKey
    'LEFT JOIN draftOut       ON draftOut.Barcode    = b.Barcode AND draftOut.Store = b.Store AND draftOut.rKey = b.rKey
    'LEFT JOIN adj       ON adj.Barcode    = b.Barcode AND adj.Store    = b.Store AND adj.rKey    = b.rKey
    'LEFT JOIN isExp       ON isExp.Barcode    = b.Barcode AND isExp.Store    = b.Store AND isExp.rKey    = b.rKey
    'ORDER BY b.Barcode;"

    '        ElseIf is_ImeiUsed = True Then
    '            'IMEI Adj အတွက် ထပ်ရေးရန်

    '        End If

    '        da = New SqlDataAdapter(query, conn)
    '        da.Fill(ds, "E")
    '        Dim rw As Integer = ds.Tables("E").Rows().Count
    '        If rw > 0 Then
    '            For j As Integer = 0 To rw - 1
    '                If ds.Tables("E").Rows(j).Item("Quantity") <> ds.Tables("E").Rows(j).Item("EQQty") Then
    '                    Exq_ = Exq_ & "UPDATE TblStock  set Qty = '" & ds.Tables("E").Rows(j).Item("EQQty") & "' where  Barcode = N'" & ds.Tables("E").Rows(j).Item("Barcode").ToString & "' and Store = N'" & ds.Tables("E").Rows(j).Item("Store").ToString & "'  and rKey = '" & RegKey & "';"
    '                End If

    '                If is_ExpiredUsed = True Then
    '                    If ds.Tables("E").Rows(j).Item("PPQty") <> ds.Tables("E").Rows(j).Item("EQQty") And ds.Tables("E").Rows(j).Item("isExpHave") > 0 Then
    '                        sp_UpdExpireStock(ds.Tables("E").Rows(j).Item("Barcode").ToString, ds.Tables("E").Rows(j).Item("EQQty"), ds.Tables("E").Rows(j).Item("Store").ToString)
    '                    End If
    '                End If
    '                If is_ImeiUsed = True Then
    '                    'ဒီနေရာမှာ IMEI Adj ထပ်ရေးရန်

    '                End If

    '                If (j Mod 100) = 0 Then
    '                    If Exq_ <> "" Then
    '                        CreateTBL(Exq_)
    '                        Exq_ = ""
    '                    End If
    '                End If
    '                If rw <> 1 Then
    '                    Dim Pc As Integer = (j * 200) / (rw - 1)
    '                    If Pc <= 100 Then BackgroundWorker1.ReportProgress(Pc)
    '                Else
    '                    BackgroundWorker1.ReportProgress(100)
    '                End If
    '            Next
    '        End If
    '        If Exq_ <> "" Then
    '            CreateTBL(Exq_)
    '        End If
    '        Exq_ = Exq_ & "Update TblStore Set AdjDay = '" & Today.Day & "' Where Store = N'" & LoginStore & "'  and rKey = '" & RegKey & "';"
    '        CreateTBL(Exq_)

    '    Catch ex As Exception

    '    End Try
    'End Sub


End Class