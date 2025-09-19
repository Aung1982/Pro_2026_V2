Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq
Imports Spire.Pdf

Public Class FrmConversionItem
    Dim UC_Sale As UCSale = New UCSale
    Private Sub LoadStore()
        Dim ds As New DataSet
        ds = New DataSet()
        If SrvCloud = "f" Then
            Dim da As SqlDataAdapter
            da = New SqlDataAdapter("Select Store From TblStore", conn)
            da.Fill(ds, "A")
        Else
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select Store From TblStore", con_off)
            da.Fill(ds, "A")
        End If
        cboStore.DataSource = ds.Tables("A")
        cboStore.DisplayMember = "Store"
    End Sub
    Private Sub LoadUnit()
        Dim ds As New DataSet
        ds = New DataSet()
        If SrvCloud = "f" Then
            Dim da As SqlDataAdapter
            da = New SqlDataAdapter("Select DISTINCT UName From TblStock Where UName <>'' and UName IS NOT NULL", conn)
            da.Fill(ds, "A")
        Else
            Dim da As SQLiteDataAdapter
            '"Select UName From TblUnit"
            '"Select DISTINCT UName From TblStock Where UName != '' and UName IS NOT NULL"
            da = New SQLiteDataAdapter("Select UName From TblUnit", con_off)
            da.Fill(ds, "A")
        End If

        Dim R As DataRow = ds.Tables("A").NewRow
        R("UName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        cboUnit.DataSource = ds.Tables("A")
        cboUnit.DisplayMember = "UName"
    End Sub
    Private Sub LoadBarcode()
        Dim ds As New DataSet
        ds = New DataSet()
        If SrvCloud = "f" Then
            Dim da As SqlDataAdapter
            da = New SqlDataAdapter("Select DISTINCT Barcode From TblStock Where Barcode <>'' and Barcode IS NOT NULL and isConversion = '1'", conn)
            da.Fill(ds, "A")
        Else
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select Barcode From TblStock Where isConversion = '1'", con_off)
            da.Fill(ds, "A")
        End If

        Dim R As DataRow = ds.Tables("A").NewRow
        R("Barcode") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        cboBarcode.DataSource = ds.Tables("A")
        cboBarcode.DisplayMember = "Barcode"
    End Sub
    Private Sub LoadCatg()
        Dim ds As New DataSet
        ds = New DataSet()
        If SrvCloud = "f" Then
            Dim da As SqlDataAdapter
            '"Select DISTINCT Catg From TblStock Where  Catg <>''"
            da = New SqlDataAdapter("Select DISTINCT Catg From TblStock Where Catg <>'' and Catg IS NOT NULL", conn) 'Group By Catg
            da.Fill(ds, "A")
        Else
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select Catg From TblCatg", con_off) 'Group By Catg
            da.Fill(ds, "A")
        End If

        Dim R As DataRow = ds.Tables("A").NewRow
        R("Catg") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        cboCatg.DataSource = ds.Tables("A")
        cboCatg.DisplayMember = "Catg"
    End Sub
    Private Sub DgvDesign2(ByVal dgv As DataGridView)
        With dgv
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft11
            .ColumnHeadersDefaultCellStyle.Font = Ft11

            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(102, 102, 102)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(102, 102, 102)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(102, 102, 102)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White

            .AlternatingRowsDefaultCellStyle.BackColor = Color.White ' Color.WhiteSmoke

            .GridColor = Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.BackColor = Color.White ' Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.WhiteSmoke ' Color.White ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub
    Private Sub FrmConversionItem_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DgvDesign2(DGVStock)
        LoadStore()
        LoadUnit()
        LoadBarcode()
        LoadCatg()
        'isConversion
    End Sub

    Private Sub cboBarcode_DropDownClosed(sender As Object, e As EventArgs) Handles cboBarcode.DropDownClosed
        If cboBarcode.Text <> "" Then

        End If
        'TblConversion AID,IDate,CBarcode,CStore,Barcode,Store,Qty,SalePrice,PurPrice,Unit
        'TblStock isConversion


        Dim Strw As String = "CREATE TABLE TblConversion (AID int IDENTITY,IDate smalldatetime,CBarcode nvarchar(500),CStore nvarchar(50),Barcode nvarchar(500)," &
        "Store nvarchar(50),Unit nvarchar(50),Qty float,SalePrice float,PurPrice float,rKey nvarchar(50));"
    End Sub

    Private Sub lblSaveUpdate_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lblSaveUpdate.LinkClicked
        If cboStore.Text = "" Then
            MsgBox("Select Store!")
            Exit Sub
        End If
        cboBarcode.Text = UnUsedRemove(cboBarcode.Text)
        txtStName.Text = UnUsedRemove(txtStName.Text)
        cboCatg.Text = UnUsedRemove(cboCatg.Text)

        If cboStore.Text = "" Then
            MsgBox("ဆိုင် / ဆိုင်ခွဲ ရွေးချယ်ပါ")
            cboStore.Focus()
            Exit Sub
        End If
        If cboBarcode.Text = "" Then
            MsgBox("Barcode ထည့်ပါ။")
            cboBarcode.Focus()
            Exit Sub
        End If

        If txtStName.Text = "" Then
            MsgBox("အမည်ထည့်ပါ ထည့်ပါ။")
            txtStName.Focus()
            Exit Sub
        End If
        'Dim dd As String = cboCatg.Text
        If cboCatg.Text = "" Then
            MsgBox("အမျိုးအစား ထည့်ပါ။")
            cboCatg.Focus()
            Exit Sub
        End If


        If cboUnit.Text = "" Then
            MsgBox("အရောင်း unit ထည့်ပါ။")
            cboUnit.Focus()
            Exit Sub
        End If
        Dim CrtQty As Double = ChangeNumber(txtQty.Text)

        If CrtQty <= 0 Then
            MsgBox("Invalid Qty!")
            Exit Sub
        End If
        SaveItem()
    End Sub
    Private Sub SaveItem()
        'CrStd

        '    For i As Integer = 0 To DGVStock.Rows.Count - 1
        '        With DGVStock.Rows(i)
        '            If .Cells(2).Value.ToString <> "" Then
        '                Dim isConv As Integer = GetString_to_ID("Select Top(1) isConversion as cov From TblStock Where Barcode = N'" & .Cells(2).Value.ToString &
        '                                               "' and Store = N'" & .Cells(1).Value.ToString & "' and rKey = '" & RegKey & "'")
        '                If isConv = 1 Then
        '                    MsgBox(.Cells(3).Value.ToString & " သည် Conversion သတ်မှာထားသော Item ဖြစ်သည်။ Conversion Item ပြုလုပ်မရပါ။")
        '                    Exit Sub
        '                    Me.Close()
        '                End If
        '            End If
        '        End With
        '    Next

        '    If is_StockQtyNoSale = False Then
        '        If Intr_Condi = True Or SrvCloud = "f" Then
        '            Dim dt As New DataTable()
        '            dt.Columns.Add("Barcode", GetType(String))
        '            dt.Columns.Add("Qty", GetType(Double))
        '            dt.Columns.Add("Store", GetType(String))
        '            dt.Columns.Add("rKey", GetType(String))
        '            For i As Integer = 0 To DGVStock.Rows.Count
        '                With DGVStock.Rows(i)
        '                    If .Cells(2).Value.ToString <> "" Then
        '                        Dim cQty As Double = ChangeNumber(.Cells(9).Value.ToString)
        '                        dt.Rows.Add(.Cells(2).Value.ToString, Math.Round(cQty, 5), .Cells(1).Value.ToString, RegKey)
        '                    End If
        '                End With
        '            Next
        '            Dim Str As String = ""
        '            If dt.Rows.Count > 0 Then Str = CheckSaledInQty(dt) ' GetID_to_String("SELECT  dbo.chk_sale_qty(N'" & BStr & "', '" & QStr & "', N'" & SStr & "','" & RegKey & "', '|') AS Result")
        '            If Str <> "" Then
        '                If is_StockQtyNoSale = False Then
        '                    MsgBox("အရေအတွက် မလုံလောက်ပါ Barcode " & Str)
        '                    Exit Sub
        '                Else
        '                    Dim result As DialogResult = MessageBox.Show("stock လက်ကျန်မရှိပဲ အနုတ် (-)ဖြင့်  စာရင်းသွင်းလျင် စာရင်းချုပ်နှင့် အရှုံးအမြတ် မမှန်နိုင်ပါ။ စာရင်းသွင်းမည် (Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
        '                    Select Case result
        '                        Case DialogResult.Yes
        '                        Case DialogResult.No
        '                            Exit Sub
        '                    End Select
        '                End If
        '            End If
        '        End If
        '    End If

        '    Dim S_AID As Integer = GetString_to_ID("Select Top(1) AID From TblStock Where Barcode = N'" & cboBarcode.Text &
        '                                               "' and Store = N'" & cboStore.Text & "' and rKey = '" & RegKey & "'")
        '    'If S_AID > 0 Then
        '    '    MsgBox(cboBarcode.Text & " ကို " & cboStore.Text & " တွင် Register လုပ်ထားပြီးဖြစ်ပါသည်။ ထပ်မံ ထည့်သွင်းမရပါ။")
        '    '    Exit Sub
        '    'End If
        '    Dim CrtQty As Double = ChangeNumber(txtQty.Text)
        '    Dim StUpdSqLiteOth As String = ""
        '    Dim ExcuteSLite As String = ""

        '    Dim cStd As Integer = 0
        '    Dim SPrice As Double = ChangeNumber(txtAmt.Text)
        '    '  If chkSaleCury.Checked Then cStd = 1

        '    Dim StQry As String = ""
        '    Dim SLite As String = ""
        '    If S_AID = 0 Then
        '        StQry = "INSERT INTO TblStock (Barcode,StockName,Catg,Qty,Reorder,Store,UName,CrStd,rKey,sUName,D1,D2,D3," &
        '"SPrice1,SPrice2,SPrice3,Su2Price1,Su2Price2,Su2Price3,Su3Price1,Su3Price2,Su3Price3,Su4Price1,Su4Price2,Su4Price3," &
        ' "FSPrice1,FSPrice2,FSPrice3,FSu2Price1,FSu2Price2,FSu2Price3,FSu3Price1,FSu3Price2,FSu3Price3,FSu4Price1,FSu4Price2,FSu4Price3,SubCatg,BrdnName,isConversion) values (N'" &
        'cboBarcode.Text & "',N'" & txtStName.Text & "',N'" & cboCatg.Text & "','" & CrtQty & "','0',N'" & cboStore.Text & "',N'" & cboUnit.Text &
        '"','" & cStd & "','" & RegKey & "',N'" & cboUnit.Text & "','0','0','0','" & SPrice & "','0','0','0','0','0','0','" &
        ' "0','0','0','0','0','0','0','0','0','0','0','0','0','0','0','0','0',N'" & cboCatg.Text & "',N'','1');"

        '        SLite = "INSERT INTO TblStock (Barcode,StockName,Catg,Qty,Reorder,Store,UName,CrStd,sUName,D1,D2,D3," &
        '       "SPrice1,SPrice2,SPrice3,Su2Price1,Su2Price2,Su2Price3,Su3Price1,Su3Price2,Su3Price3,Su4Price1,Su4Price2,Su4Price3," &
        '        "FSPrice1,FSPrice2,FSPrice3,FSu2Price1,FSu2Price2,FSu2Price3,FSu3Price1,FSu3Price2,FSu3Price3,FSu4Price1," &
        '        "FSu4Price2,FSu4Price3,SubCatg,BrdnName,SrtSName,isConversion) values ('" & cboBarcode.Text & "','" & txtStName.Text &
        '        "','" & cboCatg.Text & "','" & CrtQty & "','0','" & cboStore.Text & "','" & cboUnit.Text & "','" & cStd & "','" &
        '        cboUnit.Text & "','0','0','0','" & SPrice & "','0','0','0','0','0','0','0','0','0','0','0','0','0','0','0','0','0'," &
        '        "'0','0','0','0','0','0','" & cboCatg.Text & "','','" & MMWords(txtStName.Text) & "','1');"
        '    Else
        '        StQry = "Update TblStock set Qty = Qty + '" & CrtQty & "'  Where Barcode = N'" & cboBarcode.Text & "' and Store = N'" & cboStore.Text & "' and rKey = '" & RegKey & "';"
        '        SLite = "Update TblStock set Qty = Qty +  '" & CrtQty & "'  Where Barcode = '" & cboBarcode.Text & "' and Store = '" & cboStore.Text & "';"
        '    End If

        '    Dim Sq_Conv As String = ""
        '    For i As Integer = 0 To DGVStock.Rows.Count - 1
        '        With DGVStock.Rows(i)
        '            If .Cells(2).Value.ToString <> "" Then
        '                Dim cQty As Double = ChangeNumber(.Cells(9).Value.ToString)

        '                If S_AID = 0 Then
        '                    Sq_Conv = Sq_Conv & "INSERT INTO TblConversion (CBarcode,CStore,Barcode,Store,Qty,Unit,SalePrice,PurPrice,rKey) values (N'" &
        '                cboBarcode.Text & "',N'" & cboStore.Text & "',N'" & .Cells(2).Value.ToString & "',N'" & .Cells(1).Value.ToString & "','" & cQty & "',N'" &
        '                .Cells(6).Value.ToString & "','" & ChangeNumber(.Cells(7).Value.ToString) & "','" & ChangeNumber(.Cells(8).Value.ToString) & "','" & RegKey & "');"
        '                End If

        '                Dim UpdSqlite() As String
        '                UpdSqlite = UpdStock(.Cells(2).Value.ToString, .Cells(1).Value.ToString, cQty * CrtQty)
        '                StUpdSqLiteOth = StUpdSqLiteOth & UpdSqlite(1)
        '                Sq_Conv = Sq_Conv & UpdSqlite(0)
        '                ExcuteSLite = ExcuteSLite & UpdSqlite(1)
        '                'TblPurchasePrice ထဲက ပါဝင်ပစ္စည်းနုတ်ရန်ကျန်
        '                Dim Get_PPrice() As String
        '                Get_PPrice = GetPPrice_Exp(.Cells(2).Value.ToString, cQty * CrtQty, .Cells(1).Value.ToString, "")
        '                Sq_Conv = Sq_Conv & Get_PPrice(1)
        '                Dim CvQty As Double = 0
        '                If i = 0 Then CvQty = CrtQty
        '                Sq_Conv = Sq_Conv & "INSERT INTO TblConversionCreate (IDate,ITime,CBarcode,CStore,Barcode,Store,Qty,Price,cQty,rKey) values ('" &
        '               LoginDate & "','" & Now.TimeOfDay.ToString & "',N'" & cboBarcode.Text & "',N'" & cboStore.Text & "',N'" & .Cells(2).Value.ToString & "',N'" &
        '               .Cells(1).Value.ToString & "','" & cQty * CrtQty & "','" & ChangeNumber(.Cells(8).Value.ToString) & "','" & CvQty & "','" & RegKey & "');"
        '            End If
        '        End With
        '    Next

        '    'Sq_Conv = Sq_Conv & "INSERT INTO TblPurchasePrice (SName,Qty,Price,Store,rKey) values (N'" & cboBarcode.Text & "','" &
        '    '         CrtQty & "','" & ChangeNumber(txtPurchasePrice.Text) & "',N'" & cboStore.Text & "','" & RegKey & "');"

        '    If SrvCloud = "c" Then
        '        StQry = StQry & SqLiteUpdateStock(SLite, "TblStockUpd")
        '    End If
        '    If CreateTBL(StQry & Sq_Conv) = True Then
        '        Dim OffChk As Integer = GetString_to_ID_off("Select  AID From TblStock Where Barcode = '" & cboBarcode.Text &
        '                                            "' and Store = '" & cboStore.Text & "' LIMIT 1")

        '        If OffChk = 0 Then
        '            ExcuteSLite = ExcuteSLite & SLite
        '        Else
        '            ExcuteSLite = ExcuteSLite & "Update TblStock set StockName = '" & txtStName.Text & "',Catg = '" & cboCatg.Text &
        '            "',UName = '" & cboUnit.Text & "',sUName = '" & cboUnit.Text & "',SubCatg = '" & cboCatg.Text & "',BrdnName = '',SrtSName = '" &
        '            MMWords(txtStName.Text) & "',Reorder = '0',CrStd = '" & cStd & "' Where Barcode = '" & cboBarcode.Text & "' and Store = '" & cboStore.Text & "'"
        '        End If

        '        Dim StdCatg As String = GetID_to_String_off("SELECT Catg FROM TblCatg  WHERE Catg = '" & cboCatg.Text & "' LIMIT 1")
        '        If StdCatg = "" Then
        '            ExcuteSLite = ExcuteSLite & "INSERT INTO TblCatg (Catg) values ('" & cboCatg.Text & "');"
        '        End If
        '        Dim StdUnit As String = GetID_to_String_off("SELECT UName FROM TblUnit  WHERE UName = '" & cboUnit.Text & "' LIMIT 1")
        '        If StdUnit = "" Then
        '            ExcuteSLite = ExcuteSLite & "INSERT INTO TblUnit (UName) values ('" & cboUnit.Text & "');"
        '        End If

        '        Dim StdSubCatg As String = GetID_to_String_off("SELECT SubCatg FROM TblSubCatg  WHERE SubCatg = '" & cboCatg.Text & "' LIMIT 1")
        '        If StdSubCatg = "" Then
        '            ExcuteSLite = ExcuteSLite & "INSERT INTO TblSubCatg (SubCatg) values ('" & cboCatg.Text & "');"
        '        End If

        '        If SrvCloud = "c" And ExcuteSLite <> "" Then
        '            CreateTBL_Off(ExcuteSLite)
        '        End If
        '        If SrvCloud = "f" Then
        '            Dim offSql As String = "Update TblStock Set SrtSName = N'" & MMWords(txtStName.Text) &
        '                "' Where Barcode = '" & cboBarcode.Text & "' and Store = N'" & cboStore.Text & "';"
        '            CreateTBL(offSql)
        '        End If
        '        LoadCatg()
        '        LoadUnit()
        '        LoadStore()
        '        txtStName.Text = ""
        '        UC_Sale.SDgv.Rows.Clear()
        '        UC_Sale.dt_Src.Rows.Clear()
        '        UC_Sale.CustID = 0
        '        UC_Sale.CustName = ""
        '        UC_Sale.lbl_CustomerName.Text = ""
        '        MsgBox("Save Complete!")
        '        Me.Close()
        '    End If
        Dim cStd As Integer = 0
        Dim jsonObject As New JObject()
        jsonObject("rkey") = RegKey
        jsonObject("RegAcNo") = RegAcNo
        jsonObject("isStockQtyNoSale") = is_StockQtyNoSale
        jsonObject("Barcode") = cboBarcode.Text
        jsonObject("Store") = cboStore.Text
        jsonObject("qty") = txtQty.Text
        jsonObject("Amt") = txtAmt.Text
        jsonObject("STName") = txtStName.Text
        jsonObject("Catg") = cboCatg.Text
        jsonObject("Unit") = cboUnit.Text
        jsonObject("LoginDate") = LoginDate
        jsonObject("PurchasePrice") = txtPurchasePrice.Text
        jsonObject("cStd") = cStd


        Dim orderList As New List(Of Dictionary(Of String, String))()
        For Each row As DataGridViewRow In DGVStock.Rows
            If Not row.IsNewRow Then
                Dim map As New Dictionary(Of String, String)()
                map("store") = row.Cells(1).Value.ToString()
                map("barcode") = row.Cells(2).Value.ToString()
                map("name") = row.Cells(3).Value.ToString()
                map("dpyPrice") = row.Cells(6).Value.ToString()
                map("gPPrice") = row.Cells(7).Value.ToString()
                map("pQty") = row.Cells(8).Value.ToString()
                map("cQty") = row.Cells(9).Value.ToString()

                orderList.Add(map)
            End If
        Next


        jsonObject("address") = JArray.FromObject(orderList)


        Dim jsonToSend As String = jsonObject.ToString()


        Dim responseDict As Dictionary(Of String, Object) = PostJsonToApi("Sale/SaveItem", jsonToSend)


        If responseDict.ContainsKey("message") Then

            If responseDict("std") = 0 Then
                Dim OffChk As Integer = GetString_to_ID_off("Select  AID From TblStock Where Barcode = '" & cboBarcode.Text &
                                        "' and Store = '" & cboStore.Text & "' LIMIT 1")
                Dim ExcuteSLite As String = ""
                If OffChk = 0 Then
                    Dim Executelite = responseDict("executelite").ToString()

                    ExcuteSLite = responseDict("executelite").ToString() & responseDict("sliite").ToString()
                Else
                    ExcuteSLite = ExcuteSLite & "Update TblStock set StockName = '" & txtStName.Text & "',Catg = '" & cboCatg.Text &
                    "',UName = '" & cboUnit.Text & "',sUName = '" & cboUnit.Text & "',SubCatg = '" & cboCatg.Text & "',BrdnName = '',SrtSName = '" &
                    MMWords(txtStName.Text) & "',Reorder = '0',CrStd = '" & cStd & "' Where Barcode = '" & cboBarcode.Text & "' and Store = '" & cboStore.Text & "'"
                End If

                Dim StdCatg As String = GetID_to_String_off("SELECT Catg FROM TblCatg  WHERE Catg = '" & cboCatg.Text & "' LIMIT 1")
                If StdCatg = "" Then
                    ExcuteSLite = ExcuteSLite & "INSERT INTO TblCatg (Catg) values ('" & cboCatg.Text & "');"
                End If
                Dim StdUnit As String = GetID_to_String_off("SELECT UName FROM TblUnit  WHERE UName = '" & cboUnit.Text & "' LIMIT 1")
                If StdUnit = "" Then
                    ExcuteSLite = ExcuteSLite & "INSERT INTO TblUnit (UName) values ('" & cboUnit.Text & "');"
                End If

                Dim StdSubCatg As String = GetID_to_String_off("SELECT SubCatg FROM TblSubCatg  WHERE SubCatg = '" & cboCatg.Text & "' LIMIT 1")
                If StdSubCatg = "" Then
                    ExcuteSLite = ExcuteSLite & "INSERT INTO TblSubCatg (SubCatg) values ('" & cboCatg.Text & "');"
                End If

                If SrvCloud = "c" And ExcuteSLite <> "" Then
                    CreateTBL_Off(ExcuteSLite)
                End If
                If SrvCloud = "f" Then
                    Dim offSql As String = "Update TblStock Set SrtSName = N'" & MMWords(txtStName.Text) &
                        "' Where Barcode = '" & cboBarcode.Text & "' and Store = N'" & cboStore.Text & "';"
                    CreateTBL(offSql)
                End If
                LoadCatg()
                LoadUnit()
                LoadStore()
                txtStName.Text = ""
                UC_Sale.SDgv.Rows.Clear()
                UC_Sale.dt_Src.Rows.Clear()
                UC_Sale.CustID = 0
                UC_Sale.CustName = ""
                UC_Sale.lbl_CustomerName.Text = ""
                'MsgBox("Save Complete!")
                Me.Close()
            End If
            MsgBox(responseDict("message").ToString())
        Else
            MsgBox("No message received.")
        End If

        'Catch Ex As Exception
        'MsgBox("Error: " & Ex.Message)
        'End Try
    End Sub

    Public Function GetPPrice_Exp(ByVal SName As String, ByVal Qty As Double, ByVal Sro As String, ByVal expDt As String) As Array
        Dim RtnLst() As String
        Try
            ReDim RtnLst(1)
            Dim Rtn As String = "Delete From TblPurchasePrice Where Qty <= 0 and rKey = '" & RegKey & "';"
            Dim RtnPrice As Double = 0
            Dim LoopCount As Double = 0
            Dim ExpDo As Integer = 0
            Dim dt As DataTable
            Dim OQty As Double = Qty
            Dim da1 As SqlDataAdapter
            Dim ds1 As New DataSet
            Dim Stro As String = "CASE WHEN ExpDate IS NULL THEN ''  ELSE CONVERT(VARCHAR(10), ExpDate, 103) END as ExpDate"
            Dim Sq_ As String = "Select  Qty,AID,Price," & Stro & " from TblPurchasePrice Where SName = N'" & SName &
                "' and rKey = '" & RegKey & "' and Store = N'" & Sro & "' Order By AID ASC"
            da1 = New SqlDataAdapter(Sq_, conn)
            da1.Fill(ds1, "F")
            dt = ds1.Tables("F")
            If dt.Rows().Count > 0 Then
                '####
AA:             Dim qy As String = " AID > '0'"
                Dim expClm As String = ""
                If IsDate(expDt) = True Then
                    Try
                        Dim dtd() As String = expDt.Split("/")
                        Dim xmlDate_0 = New DateTime(dtd(2), dtd(1), dtd(0))
                        expClm = xmlDate_0.ToString("dd/MM/yyyy")

                    Catch ex As Exception
                        expClm = expDt
                    End Try
                End If
                If expDt <> "" Then
                    If ExpDo = 0 Then
                        qy = " ExpDate = '" & expClm & "'"
                    Else
                        qy = " ExpDate <> '" & expClm & "'"
                    End If
                End If
                Dim rows As DataRow() = dt.Select(qy)
                For i As Integer = 0 To rows.Count - 1
                    If OQty > 0 Then
                        If rows(i).Item("Qty") >= OQty Then
                            RtnPrice += rows(i).Item("Price") * OQty
                            LoopCount += OQty
                            If rows(i).Item("Qty") = OQty Then Rtn = Rtn & "Delete From TblPurchasePrice  WHERE AID = '" & rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
                            If rows(i).Item("Qty") > OQty Then Rtn = Rtn & "UPDATE TblPurchasePrice SET Qty = Round(Qty - '" & OQty & "',5) WHERE AID = '" & rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
                            If LoopCount <> 0 Then
                                RtnLst(0) = RtnPrice / LoopCount
                            Else
                                RtnLst(0) = RtnPrice
                            End If
                            RtnLst(1) = Rtn
                            Return RtnLst
                        Else
                            RtnPrice += rows(i).Item("Price") * rows(i).Item("Qty")
                            LoopCount += rows(i).Item("Qty")
                            OQty = OQty - rows(i).Item("Qty")
                            Rtn = Rtn & "Delete From TblPurchasePrice  WHERE AID = '" & rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
                        End If
                    Else
                        If LoopCount <> 0 Then
                            RtnLst(0) = RtnPrice / LoopCount
                        Else
                            RtnLst(0) = RtnPrice
                        End If
                        Return RtnLst
                    End If
                Next
                '###           
            Else
                RtnLst(0) = "0"
                RtnLst(1) = Rtn
                Return RtnLst
            End If

            If OQty > 0 Then
                If ExpDo = 0 Then
                    ExpDo = 1
                    GoTo AA
                Else
                    RtnLst(0) = "0"
                    RtnLst(1) = Rtn
                End If
            End If
            Return RtnLst
        Catch ex As Exception
            RtnLst(0) = "0"
            RtnLst(1) = ""
            Return RtnLst
        End Try
    End Function
    Private Function UpdStock(ByVal BCode As String, ByVal St As String, ByVal Qty As Double) As Array
        Dim RtnLst() As String
        ReDim RtnLst(2)
        Dim Sq_ As String = "Select Top(1) Qty,AID from TblStock Where Barcode = N'" & BCode & "' and Store = N'" & St & "' and rKey = '" & RegKey & "' Order By AID ASC"
        RtnLst(0) = "UPDATE TblStock SET Qty= Round(Qty - '" & Qty & "',5) WHERE Barcode = N'" & BCode & "' and Store = N'" & St & "' and rKey = '" & RegKey & "';"
        RtnLst(1) = "UPDATE TblStock SET Qty= Round(Qty - '" & Qty & "',5) WHERE UPPER(Barcode) = UPPER('" & BCode & "') and UPPER(Store) = UPPER('" & St & "');"
        RtnLst(2) = Sq_
        Return RtnLst
    End Function
End Class