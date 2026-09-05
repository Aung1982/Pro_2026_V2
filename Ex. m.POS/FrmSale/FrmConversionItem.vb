Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq

Public Class FrmConversionItem

    Dim UC_Sale As UCSale = New UCSale

    Private _giftSetClientRequestId As Guid = Guid.Empty
    Private _giftSetConversionNo As String = ""

    Private Function GetGiftSetClientRequestId() As Guid
        If _giftSetClientRequestId = Guid.Empty Then
            _giftSetClientRequestId = Guid.NewGuid()
        End If
        Return _giftSetClientRequestId
    End Function

    Private Function GetGiftSetConversionNo() As String
        If String.IsNullOrWhiteSpace(_giftSetConversionNo) Then
            _giftSetConversionNo =
                "GS-" & DateTime.Now.ToString("yyyyMMdd-HHmmss") & "-" &
                GetGiftSetClientRequestId().ToString("N").Substring(0, 8).ToUpperInvariant()
        End If
        Return _giftSetConversionNo
    End Function

    Private Sub ResetGiftSetRequest()
        _giftSetClientRequestId = Guid.Empty
        _giftSetConversionNo = ""
    End Sub

    Private Function SqliteSafe(ByVal value As String) As String
        Return If(value, "").Replace("'", "''")
    End Function

    Private Function ReadApiObjectValue(ByVal source As Dictionary(Of String, Object),
                                        ByVal key As String,
                                        Optional ByVal defaultValue As String = "") As String
        If source Is Nothing OrElse Not source.ContainsKey(key) OrElse source(key) Is Nothing Then
            Return defaultValue
        End If
        Return Convert.ToString(source(key))
    End Function

    Private Sub LoadUnit()
        Dim ds As New DataSet
        Dim da As New SQLiteDataAdapter("Select UName From TblUnit", con_off)
        da.Fill(ds, "A")

        Dim R As DataRow = ds.Tables("A").NewRow
        R("UName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)

        cboUnit.DataSource = ds.Tables("A")
        cboUnit.DisplayMember = "UName"
    End Sub

    Private Sub LoadCatg()
        Dim ds As New DataSet
        Dim da As New SQLiteDataAdapter("Select Catg From TblCatg", con_off)
        da.Fill(ds, "A")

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
            .AlternatingRowsDefaultCellStyle.BackColor = Color.White
            .GridColor = Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.BackColor = Color.White
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.WhiteSmoke
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub

    Private Sub FrmConversionItem_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DgvDesign2(DGVStock)
        LoadUnit()
        LoadCatg()

        If x_VrInPoint = True Then
            DGVStock.Columns(6).DefaultCellStyle.Format = "N2"
            DGVStock.Columns(7).DefaultCellStyle.Format = "N2"
            DGVStock.Columns(8).DefaultCellStyle.Format = "N2"
        Else
            DGVStock.Columns(6).DefaultCellStyle.Format = "N0"
            DGVStock.Columns(7).DefaultCellStyle.Format = "N0"
            DGVStock.Columns(8).DefaultCellStyle.Format = "N0"
        End If

        cboBarcode.Text = ""
        txtStName.Text = ""
        cboCatg.Text = ""
        cboUnit.Text = ""

        ResetGiftSetRequest()
    End Sub

    Private Sub lblSaveUpdate_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs)
        Save_Conv_item()
    End Sub

    Private Sub Save_Conv_item()
        cboBarcode.Text = UnUsedRemove(cboBarcode.Text)
        txtStName.Text = UnUsedRemove(txtStName.Text)
        cboCatg.Text = UnUsedRemove(cboCatg.Text)

        If Intr_Condi = False Then
            With FrmNoData
                .data_ = "Gift Set V2 ကို ONLINE mode ဖြင့်သာ ဖန်တီးနိုင်ပါသည်။"
                .ShowDialog()
            End With
            Exit Sub
        End If

        If cboBarcode.Text = "" Then
            With FrmNoData
                .data_ = "Barcode ထည့်ပါ။"
                .ShowDialog()
            End With
            cboBarcode.Focus()
            Exit Sub
        End If

        If txtStName.Text = "" Then
            With FrmNoData
                .data_ = "အမည်ထည့်ပါ။"
                .ShowDialog()
            End With
            txtStName.Focus()
            Exit Sub
        End If

        If cboCatg.Text = "" Then
            With FrmNoData
                .data_ = "အမျိုးအစား ထည့်ပါ။"
                .ShowDialog()
            End With
            cboCatg.Focus()
            Exit Sub
        End If

        If cboUnit.Text = "" Then
            With FrmNoData
                .data_ = "အရောင်း unit ထည့်ပါ။"
                .ShowDialog()
            End With
            cboUnit.Focus()
            Exit Sub
        End If

        Dim outputQty As Decimal = CDec(ChangeNumber(txtQty.Text))
        If outputQty <= 0D Then
            With FrmNoData
                .data_ = "Gift Set Qty သည် 0 ထက်ကြီးရပါမည်။"
                .ShowDialog()
            End With
            txtQty.Focus()
            Exit Sub
        End If

        Dim outputSalePrice As Decimal = CDec(ChangeNumber(txtAmt.Text))
        If outputSalePrice < 0D Then
            With FrmNoData
                .data_ = "Sale Price မမှန်ပါ။"
                .ShowDialog()
            End With
            txtAmt.Focus()
            Exit Sub
        End If

        SaveItemV2()
    End Sub

    Private Sub SaveItemV2()
        Try
            If UCSale.dt_Src Is Nothing OrElse UCSale.dt_Src.Rows.Count = 0 Then
                Throw New InvalidOperationException("Gift Set component item မရှိပါ။")
            End If

            Dim components As New JArray()
            Dim seenBarcodes As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            Dim lineNo As Integer = 0

            For Each src As DataRow In UCSale.dt_Src.Rows
                Dim barcode As String = Convert.ToString(src("BCode")).Trim()
                Dim stockName As String = Convert.ToString(src("StockName")).Trim()

                If barcode = "" Then
                    Throw New InvalidOperationException(
                        stockName & " သည် Stock Item မဟုတ်သောကြောင့် Gift Set ထဲ မထည့်နိုင်ပါ။")
                End If

                If Convert.ToInt32(src("isConsign")) = 1 Then
                    Throw New InvalidOperationException(
                        barcode & " သည် Consignment Item ဖြစ်သောကြောင့် Gift Set ထဲ မထည့်နိုင်ပါ။")
                End If

                Dim trackingType As String = "NONE"
                If UCSale.dt_Src.Columns.Contains("V2TrackingType") Then
                    trackingType = Convert.ToString(src("V2TrackingType")).Trim().ToUpperInvariant()
                End If

                Dim expText As String = Convert.ToString(src("ExpDate")).Trim()
                If trackingType = "IMEI" OrElse trackingType = "EXPIRY" OrElse
                   (expText <> "" AndAlso expText <> "0") Then
                    Throw New InvalidOperationException(
                        barcode & " သည် IMEI/Expiry Item ဖြစ်သောကြောင့် Gift Set ထဲ မထည့်နိုင်ပါ။")
                End If

                If Convert.ToInt32(src("isNoStock")) = 1 OrElse
                   Convert.ToString(src("Services")).Trim() = "1" Then
                    Throw New InvalidOperationException(
                        barcode & " သည် stock-controlled item မဟုတ်သောကြောင့် Gift Set ထဲ မထည့်နိုင်ပါ။")
                End If

                If Not seenBarcodes.Add(barcode) Then
                    Throw New InvalidOperationException(
                        barcode & " ကို Gift Set component ထဲ တစ်ကြောင်းထက်ပိုထည့်ထားပါသည်။ " &
                        "Qty ကိုတစ်ကြောင်းတည်းတွင်ပေါင်းပြီး ပြန်လုပ်ပါ။")
                End If

                If Not UCSale.dt_Src.Columns.Contains("V2BaseQty") OrElse
                   Not UCSale.dt_Src.Columns.Contains("V2BaseUnit") Then
                    Throw New InvalidOperationException(
                        barcode & " Unit Conversion V2 snapshot မရှိပါ။ Item ကို Sale list မှဖျက်ပြီး ပြန်ထည့်ပါ။")
                End If

                Dim legacyQtyPerSet As Decimal = CDec(ChangeNumber(Convert.ToString(src("pQty"))))
                Dim baseQtyPerSet As Decimal = CDec(ChangeNumber(Convert.ToString(src("V2BaseQty"))))
                Dim baseUnit As String = Convert.ToString(src("V2BaseUnit")).Trim()

                If legacyQtyPerSet <= 0D OrElse baseQtyPerSet <= 0D OrElse baseUnit = "" Then
                    Throw New InvalidOperationException(
                        barcode & " Gift Set quantity/base quantity မမှန်ပါ။")
                End If

                lineNo += 1
                Dim component As New JObject()
                component("lineNumber") = lineNo
                component("barcode") = barcode
                component("componentName") = stockName
                component("componentUnit") = Convert.ToString(src("duPriceName")).Trim()
                component("legacyQtyPerSet") = legacyQtyPerSet
                component("baseQtyPerSet") = baseQtyPerSet
                component("baseUnit") = baseUnit
                component("suggestedSaleUnitPrice") = CDec(ChangeNumber(Convert.ToString(src("DpyPrice"))))
                components.Add(component)
            Next

            Dim payload As New JObject()
            payload("tenantKey") = RegKey
            payload("clientRequestId") = GetGiftSetClientRequestId().ToString()
            payload("conversionNo") = GetGiftSetConversionNo()
            payload("conversionDate") = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss")
            payload("storeName") = LoginStore
            payload("outputBarcode") = cboBarcode.Text.Trim()
            payload("outputName") = txtStName.Text.Trim()
            payload("outputCategory") = cboCatg.Text.Trim()
            payload("outputUnit") = cboUnit.Text.Trim()
            payload("outputQuantity") = CDec(ChangeNumber(txtQty.Text))
            payload("outputSalePrice") = CDec(ChangeNumber(txtAmt.Text))
            payload("createdBy") = RegAcNo
            payload("remark") = "Created from POS Gift Set V2"
            payload("components") = components

            Me.Cursor = Cursors.WaitCursor

            Dim response As Dictionary(Of String, Object) =
                PostJsonToApi("Sale/CreateGiftSetV2", payload.ToString())

            Me.Cursor = Cursors.Arrow

            If response Is Nothing Then
                Throw New InvalidOperationException("Gift Set V2 API response မရပါ။")
            End If

            Dim status As String = ReadApiObjectValue(response, "status").Trim().ToUpperInvariant()
            Dim returnCode As Integer = CInt(ChangeNumber(ReadApiObjectValue(response, "returnCode", "-1")))

            If returnCode <> 0 OrElse status <> "POSTED" Then
                Dim message As String = ReadApiObjectValue(response, "message")
                If String.IsNullOrWhiteSpace(message) Then
                    message = "Gift Set V2 save မအောင်မြင်ပါ။"
                End If
                Throw New InvalidOperationException(message)
            End If

            'Cloud is authoritative. This only keeps the local SQLite item cache usable
            'immediately after a successful ONLINE Gift Set post.
            ApplySuccessfulGiftSetToLocalCache()

            Dim giftSetId As String = ReadApiObjectValue(response, "giftSetId")
            Dim costMethod As String = ReadApiObjectValue(response, "costMethod")
            Dim totalCost As String = ReadApiObjectValue(response, "totalComponentCost")
            Dim unitCost As String = ReadApiObjectValue(response, "outputUnitCost")
            Dim alreadyPosted As String = ReadApiObjectValue(response, "alreadyPosted", "False")

            UCSale.SDgv.Rows.Clear()
            UCSale.dt_Src.Rows.Clear()
            UCSale.CustID = 0
            UCSale.CustName = ""
            UCSale.UsedPoint = 0
            UCSale.DoDisEnter = False

            If UCSale.tx_Price IsNot Nothing Then UCSale.tx_Price.Text = "0"
            If UCSale.tx_Total IsNot Nothing Then UCSale.tx_Total.Text = "0"
            If UCSale.lbl_Qty IsNot Nothing Then UCSale.lbl_Qty.Text = "0"

            LoadCatg()
            LoadUnit()

            Dim doneMessage As String =
                "Gift Set V2 Save Complete" & Environment.NewLine &
                "GiftSetId: " & giftSetId & Environment.NewLine &
                "Cost: " & totalCost & " / Unit: " & unitCost & Environment.NewLine &
                "Method: " & costMethod

            If String.Equals(alreadyPosted, "True", StringComparison.OrdinalIgnoreCase) Then
                doneMessage &= Environment.NewLine & "(Retry - Already Posted)"
            End If

            ResetGiftSetRequest()

            With FrmNoData
                .data_ = doneMessage
                .ShowDialog()
            End With

            Me.Close()

        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            With FrmNoData
                .data_ = ex.Message
                .ShowDialog()
            End With
        End Try
    End Sub

    Private Sub ApplySuccessfulGiftSetToLocalCache()
        Dim outputQty As Decimal = CDec(ChangeNumber(txtQty.Text))
        Dim sql As String = ""

        'Component local cache deduction.
        For Each src As DataRow In UCSale.dt_Src.Rows
            Dim barcode As String = SqliteSafe(Convert.ToString(src("BCode")).Trim())
            Dim store As String = SqliteSafe(LoginStore)
            Dim legacyQtyConsumed As Decimal =
                CDec(ChangeNumber(Convert.ToString(src("pQty")))) * outputQty

            sql &= "UPDATE TblStock SET Qty = ROUND(Qty - " &
                   legacyQtyConsumed.ToString(
                       Globalization.CultureInfo.InvariantCulture) &
                   ",5) WHERE Barcode = '" & barcode &
                   "' AND Store = '" & store & "';"
        Next

        Dim outBarcode As String = SqliteSafe(cboBarcode.Text.Trim())
        Dim outName As String = SqliteSafe(txtStName.Text.Trim())
        Dim outCatg As String = SqliteSafe(cboCatg.Text.Trim())
        Dim outUnit As String = SqliteSafe(cboUnit.Text.Trim())
        Dim outSalePrice As Decimal = CDec(ChangeNumber(txtAmt.Text))

        Dim exists As Integer =
            GetString_to_ID_off(
                "Select AID From TblStock Where Barcode = '" & outBarcode &
                "' and Store = '" & SqliteSafe(LoginStore) & "' LIMIT 1")

        If exists = 0 Then
            sql &=
                "INSERT INTO TblStock " &
                "(Barcode,StockName,Catg,Qty,Store,UName,CrStd,sUName,SPrice1,SubCatg,SrtSName,isConversion) VALUES (" &
                "'" & outBarcode & "'," &
                "'" & outName & "'," &
                "'" & outCatg & "'," &
                outputQty.ToString(Globalization.CultureInfo.InvariantCulture) & "," &
                "'" & SqliteSafe(LoginStore) & "'," &
                "'" & outUnit & "',0," &
                "'" & outUnit & "'," &
                outSalePrice.ToString(Globalization.CultureInfo.InvariantCulture) & "," &
                "'" & outCatg & "'," &
                "'" & SqliteSafe(MMWords(txtStName.Text)) & "',1);"
        Else
            sql &=
                "UPDATE TblStock SET Qty = Qty + " &
                outputQty.ToString(Globalization.CultureInfo.InvariantCulture) &
                ", StockName = '" & outName &
                "', Catg = '" & outCatg &
                "', UName = '" & outUnit &
                "', sUName = '" & outUnit &
                "', SPrice1 = " & outSalePrice.ToString(Globalization.CultureInfo.InvariantCulture) &
                ", SubCatg = '" & outCatg &
                "', isConversion = 1 " &
                "WHERE Barcode = '" & outBarcode &
                "' AND Store = '" & SqliteSafe(LoginStore) & "';"
        End If

        Dim stdCatg As String =
            GetID_to_String_off(
                "SELECT Catg FROM TblCatg WHERE Catg = '" & outCatg &
                "' AND SubCatg = '" & outCatg & "' LIMIT 1")

        If stdCatg = "" Then
            sql &= "INSERT INTO TblCatg (Catg,SubCatg) VALUES ('" &
                   outCatg & "','" & outCatg & "');"
        End If

        Dim stdUnit As String =
            GetID_to_String_off(
                "SELECT UName FROM TblUnit WHERE UName = '" & outUnit & "' LIMIT 1")

        If stdUnit = "" Then
            sql &= "INSERT INTO TblUnit (UName) VALUES ('" & outUnit & "');"
        End If

        If sql <> "" Then
            CreateTBL_Off(sql)
        End If
    End Sub

    Private Sub txtAmt_KeyDown(sender As Object, e As KeyEventArgs) Handles txtAmt.KeyDown
        If e.KeyData = Keys.Enter Then Save_Conv_item()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Save_Conv_item()
    End Sub

End Class

'Imports System.Data.SQLite
'Imports Newtonsoft.Json.Linq

'Public Class FrmConversionItem
'    Dim UC_Sale As UCSale = New UCSale
'    Private Sub LoadUnit()
'        Dim ds As New DataSet
'        ds = New DataSet()
'        Dim da As SQLiteDataAdapter
'        da = New SQLiteDataAdapter("Select UName From TblUnit", con_off)
'        da.Fill(ds, "A")
'        Dim R As DataRow = ds.Tables("A").NewRow
'        R("UName") = ""
'        ds.Tables("A").Rows.InsertAt(R, 0)
'        cboUnit.DataSource = ds.Tables("A")
'        cboUnit.DisplayMember = "UName"
'    End Sub
'    'Private Sub LoadBarcode()
'    '    Dim ds As New DataSet
'    '    ds = New DataSet()
'    '    Dim da As SQLiteDataAdapter
'    '    da = New SQLiteDataAdapter("Select Barcode From TblStock Where isConversion = '1'", con_off)
'    '    da.Fill(ds, "A")
'    '    Dim R As DataRow = ds.Tables("A").NewRow
'    '    R("Barcode") = ""
'    '    ds.Tables("A").Rows.InsertAt(R, 0)
'    '    cboBarcode.DataSource = ds.Tables("A")
'    '    cboBarcode.DisplayMember = "Barcode"
'    'End Sub
'    Private Sub LoadCatg()
'        Dim ds As New DataSet
'        ds = New DataSet()
'        Dim da As SQLiteDataAdapter
'        da = New SQLiteDataAdapter("Select Catg From TblCatg", con_off) 'Group By Catg
'            da.Fill(ds, "A")
'        Dim R As DataRow = ds.Tables("A").NewRow
'        R("Catg") = ""
'        ds.Tables("A").Rows.InsertAt(R, 0)
'        cboCatg.DataSource = ds.Tables("A")
'        cboCatg.DisplayMember = "Catg"
'    End Sub
'    Private Sub DgvDesign2(ByVal dgv As DataGridView)
'        With dgv
'            .BorderStyle = BorderStyle.None
'            .DefaultCellStyle.Font = Ft11
'            .ColumnHeadersDefaultCellStyle.Font = Ft11

'            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(102, 102, 102)
'            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(102, 102, 102)
'            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(102, 102, 102)
'            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White

'            .AlternatingRowsDefaultCellStyle.BackColor = Color.White ' Color.WhiteSmoke

'            .GridColor = Color.FromArgb(218, 218, 218)
'            .DefaultCellStyle.BackColor = Color.White ' Color.FromArgb(218, 218, 218)
'            .DefaultCellStyle.ForeColor = Color.Black
'            .DefaultCellStyle.SelectionBackColor = Color.WhiteSmoke ' Color.White ' Color.FromArgb(212, 228, 243)
'            .DefaultCellStyle.SelectionForeColor = Color.Black
'        End With
'    End Sub
'    Private Sub FrmConversionItem_Load(sender As Object, e As EventArgs) Handles MyBase.Load
'        DgvDesign2(DGVStock)
'        'LoadStore()
'        LoadUnit()
'        LoadCatg()
'        If x_VrInPoint = True Then
'            DGVStock.Columns(6).DefaultCellStyle.Format = "N2"
'            DGVStock.Columns(7).DefaultCellStyle.Format = "N2"
'            DGVStock.Columns(8).DefaultCellStyle.Format = "N2"
'        Else
'            DGVStock.Columns(6).DefaultCellStyle.Format = "N0"
'            DGVStock.Columns(7).DefaultCellStyle.Format = "N0"
'            DGVStock.Columns(8).DefaultCellStyle.Format = "N0"
'        End If
'        'Me.ControlBox = False

'        cboBarcode.Text = ""
'        txtStName.Text = ""
'        cboCatg.Text = ""
'        cboUnit.Text = ""
'    End Sub

'    Private Sub lblSaveUpdate_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs)
'        Save_Conv_item()
'    End Sub
'    Private Sub Save_Conv_item()
'        cboBarcode.Text = UnUsedRemove(cboBarcode.Text)
'        txtStName.Text = UnUsedRemove(txtStName.Text)
'        cboCatg.Text = UnUsedRemove(cboCatg.Text)
'        'cboSubCatg.Text = UnUsedRemove(cboCatg.Text)
'        'If cboStore.Text = "" Then
'        '    MsgBox("ဆိုင် / ဆိုင်ခွဲ ရွေးချယ်ပါ")
'        '    cboStore.Focus()
'        '    Exit Sub
'        'End If
'        If cboBarcode.Text = "" Then
'            'MsgBox("Barcode ထည့်ပါ။")
'            With FrmNoData
'                .data_ = ("Barcode ထည့်ပါ။")
'                .ShowDialog()
'            End With
'            cboBarcode.Focus()
'            Exit Sub
'        End If

'        If txtStName.Text = "" Then
'            'MsgBox("အမည်ထည့်ပါ ထည့်ပါ။")
'            With FrmNoData
'                .data_ = ("အမည်ထည့်ပါ ထည့်ပါ။")
'                .ShowDialog()
'            End With
'            txtStName.Focus()
'            Exit Sub
'        End If
'        'Dim dd As String = cboCatg.Text
'        If cboCatg.Text = "" Then
'            'MsgBox("အမျိုးအစား ထည့်ပါ။")
'            With FrmNoData
'                .data_ = ("အမျိုးအစား ထည့်ပါ။")
'                .ShowDialog()
'            End With
'            cboCatg.Focus()
'            Exit Sub
'        End If
'        If cboUnit.Text = "" Then
'            'MsgBox("အရောင်း unit ထည့်ပါ။")
'            With FrmNoData
'                .data_ = ("အရောင်း unit ထည့်ပါ။")
'                .ShowDialog()
'            End With
'            cboUnit.Focus()
'            Exit Sub
'        End If
'        Dim CrtQty As Double = ChangeNumber(txtQty.Text)

'        If CrtQty <= 0 Then
'            With FrmNoData
'                .data_ = "Invalid Qty!"
'                .ShowDialog()
'            End With
'            'MsgBox("Invalid Qty!")
'            Exit Sub
'        End If
'        SaveItem()
'    End Sub

'    Private Sub SaveItem()
'        'Dim sUnit As String = GetID_to_String_off("Select sUName From TblSaleUnit Where pUName = '" & cboUnit.Text & "' LIMIT 1")
'        'If sUnit = "" Then
'        '    MsgBox("Invalid sale unit!")
'        '    Exit Sub
'        'End If
'        Dim cStd As Integer = 0
'        Dim jsonObject As New JObject()
'        jsonObject("rkey") = RegKey
'        jsonObject("RegAcNo") = RegAcNo
'        jsonObject("isStockQtyNoSale") = is_StockQtyNoSale
'        jsonObject("Barcode") = cboBarcode.Text
'        jsonObject("Store") = LoginStore
'        jsonObject("qty") = txtQty.Text
'        jsonObject("Amt") = txtAmt.Text
'        jsonObject("STName") = txtStName.Text
'        jsonObject("Catg") = cboCatg.Text
'        jsonObject("Unit") = cboUnit.Text
'        jsonObject("LoginDate") = LoginDate
'        jsonObject("PurchasePrice") = txtPurchasePrice.Text
'        jsonObject("cStd") = cStd
'        Dim orderList As New List(Of Dictionary(Of String, String))()
'        For Each row As DataGridViewRow In DGVStock.Rows
'            If Not row.IsNewRow Then
'                Dim map As New Dictionary(Of String, String)()
'                map("store") = row.Cells(1).Value.ToString()
'                map("barcode") = row.Cells(2).Value.ToString()
'                map("name") = row.Cells(3).Value.ToString()
'                map("dpyPrice") = row.Cells(6).Value.ToString()
'                map("gPPrice") = row.Cells(7).Value.ToString()
'                map("pQty") = row.Cells(8).Value.ToString()
'                map("cQty") = row.Cells(9).Value.ToString()
'                orderList.Add(map)
'            End If
'        Next
'        jsonObject("address") = JArray.FromObject(orderList)
'        Dim jsonToSend As String = jsonObject.ToString()
'        Dim responseDict As Dictionary(Of String, Object) = PostJsonToApi("Sale/SaveItemConversation", jsonToSend)
'        If responseDict.ContainsKey("message") Then
'            If responseDict("std") = 0 Then
'                Dim OffChk As Integer = GetString_to_ID_off("Select  AID From TblStock Where Barcode = '" & cboBarcode.Text &
'                                        "' and Store = '" & LoginStore & "' LIMIT 1")
'                Dim ExcuteSLite As String = ""
'                If OffChk = 0 Then
'                    ExcuteSLite = responseDict("executelite").ToString() & responseDict("sliite").ToString()
'                Else
'                    ExcuteSLite = ExcuteSLite & "Update TblStock set StockName = '" & txtStName.Text & "',Catg = '" & cboCatg.Text &
'                    "',UName = '" & cboUnit.Text & "',sUName = '" & cboUnit.Text & "',SubCatg = '" & cboCatg.Text & "',BrdnName = '',SrtSName = '" &
'                    MMWords(txtStName.Text) & "',Reorder = '0',CrStd = '" & cStd & "' Where Barcode = '" & cboBarcode.Text & "' and Store = '" & LoginStore & "'«"
'                End If
'                Dim StdCatg As String = GetID_to_String_off("SELECT Catg FROM TblCatg  WHERE Catg = '" & cboCatg.Text & "' AND SubCatg = '" & cboCatg.Text & "' LIMIT 1")
'                If StdCatg = "" Then
'                    ExcuteSLite = ExcuteSLite & "INSERT INTO TblCatg (Catg,SubCatg) values ('" & cboCatg.Text & "','" & cboCatg.Text & "')«"
'                End If
'                Dim StdUnit As String = GetID_to_String_off("SELECT UName FROM TblUnit  WHERE UName = '" & cboUnit.Text & "' LIMIT 1")
'                If StdUnit = "" Then
'                    ExcuteSLite = ExcuteSLite & "INSERT INTO TblUnit (UName) values ('" & cboUnit.Text & "')«"
'                End If

'                'Dim SaleUnit_ As String = GetID_to_String_off("Select sUName From TblSaleUnit Where pUName = '" & cboUnit.Text & "' LIMIT 1")
'                'If StdUnit = "" Then
'                '    ExcuteSLite = ExcuteSLite & "INSERT INTO TblUnit (UName) values ('" & cboUnit.Text & "')«"
'                'End If

'                'Dim sUnit As String = GetID_to_String_off("Select sUName From TblSaleUnit Where pUName = '" & cboUnit.Text & "' LIMIT 1")
'                'If sUnit = "" Then
'                '    MsgBox("Invalid sale unit!")
'                '    Exit Sub
'                'End If

'                If ExcuteSLite <> "" Then
'                    CreateTBL_Off(ExcuteSLite.Replace("«", ";"))
'                    SendNoti("", ExcuteSLite)
'                End If
'                LoadCatg()
'                LoadUnit()
'                'LoadStore()
'                txtStName.Text = ""
'                UC_Sale.SDgv.Rows.Clear()
'                UC_Sale.dt_Src.Rows.Clear()
'                UC_Sale.CustID = 0
'                UC_Sale.CustName = ""
'                'UC_Sale.lbl_CustomerName.Text = ""
'                'MsgBox("Save Complete!")

'                'txtClrs
'                UC_Sale.UsedPoint = 0
'                UC_Sale.DoDisEnter = False
'                'UC_Sale.txtClrs_2()
'                UC_Sale.tx_Price.Text = "0"
'                UC_Sale.tx_Total.Text = "0"
'                UC_Sale.lbl_Qty.Text = "0"
'                'txtoPrice.Text = "0"
'                'txtQty.Text = "0"
'                UC_Sale.txtGTotal.Text = "0"
'                UC_Sale.txtItDiscount.Text = "0"
'                'txtQty.Enabled = True
'                'End Clrs

'                Me.Close()
'            End If
'            'MsgBox(responseDict("message").ToString())
'            With FrmNoData
'                .data_ = responseDict("message").ToString()
'                .ShowDialog()
'            End With
'        Else
'            With FrmNoData
'                .data_ = "No message received."
'                .ShowDialog()
'            End With
'            MsgBox("No message received.")
'        End If
'        'Catch Ex As Exception
'        'MsgBox("Error: " & Ex.Message)
'        'End Try
'    End Sub

'    Private Sub txtAmt_KeyDown(sender As Object, e As KeyEventArgs) Handles txtAmt.KeyDown
'        Select Case e.KeyData
'            Case Keys.Enter
'                Save_Conv_item()
'        End Select
'    End Sub

'    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
'        Save_Conv_item()
'    End Sub

'End Class