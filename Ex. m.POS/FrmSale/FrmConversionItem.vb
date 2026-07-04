Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq

Public Class FrmConversionItem
    Dim UC_Sale As UCSale = New UCSale
    Private Sub LoadUnit()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select UName From TblUnit", con_off)
        da.Fill(ds, "A")
        Dim R As DataRow = ds.Tables("A").NewRow
        R("UName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        cboUnit.DataSource = ds.Tables("A")
        cboUnit.DisplayMember = "UName"
    End Sub
    'Private Sub LoadBarcode()
    '    Dim ds As New DataSet
    '    ds = New DataSet()
    '    Dim da As SQLiteDataAdapter
    '    da = New SQLiteDataAdapter("Select Barcode From TblStock Where isConversion = '1'", con_off)
    '    da.Fill(ds, "A")
    '    Dim R As DataRow = ds.Tables("A").NewRow
    '    R("Barcode") = ""
    '    ds.Tables("A").Rows.InsertAt(R, 0)
    '    cboBarcode.DataSource = ds.Tables("A")
    '    cboBarcode.DisplayMember = "Barcode"
    'End Sub
    Private Sub LoadCatg()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select Catg From TblCatg", con_off) 'Group By Catg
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
        'LoadStore()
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
        'Me.ControlBox = False

        cboBarcode.Text = ""
        txtStName.Text = ""
        cboCatg.Text = ""
        cboUnit.Text = ""
    End Sub

    Private Sub lblSaveUpdate_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs)
        Save_Conv_item()
    End Sub
    Private Sub Save_Conv_item()
        cboBarcode.Text = UnUsedRemove(cboBarcode.Text)
        txtStName.Text = UnUsedRemove(txtStName.Text)
        cboCatg.Text = UnUsedRemove(cboCatg.Text)
        'cboSubCatg.Text = UnUsedRemove(cboCatg.Text)
        'If cboStore.Text = "" Then
        '    MsgBox("ဆိုင် / ဆိုင်ခွဲ ရွေးချယ်ပါ")
        '    cboStore.Focus()
        '    Exit Sub
        'End If
        If cboBarcode.Text = "" Then
            'MsgBox("Barcode ထည့်ပါ။")
            With FrmNoData
                .data_ = ("Barcode ထည့်ပါ။")
                .ShowDialog()
            End With
            cboBarcode.Focus()
            Exit Sub
        End If

        If txtStName.Text = "" Then
            'MsgBox("အမည်ထည့်ပါ ထည့်ပါ။")
            With FrmNoData
                .data_ = ("အမည်ထည့်ပါ ထည့်ပါ။")
                .ShowDialog()
            End With
            txtStName.Focus()
            Exit Sub
        End If
        'Dim dd As String = cboCatg.Text
        If cboCatg.Text = "" Then
            'MsgBox("အမျိုးအစား ထည့်ပါ။")
            With FrmNoData
                .data_ = ("အမျိုးအစား ထည့်ပါ။")
                .ShowDialog()
            End With
            cboCatg.Focus()
            Exit Sub
        End If
        If cboUnit.Text = "" Then
            'MsgBox("အရောင်း unit ထည့်ပါ။")
            With FrmNoData
                .data_ = ("အရောင်း unit ထည့်ပါ။")
                .ShowDialog()
            End With
            cboUnit.Focus()
            Exit Sub
        End If
        Dim CrtQty As Double = ChangeNumber(txtQty.Text)

        If CrtQty <= 0 Then
            With FrmNoData
                .data_ = "Invalid Qty!"
                .ShowDialog()
            End With
            'MsgBox("Invalid Qty!")
            Exit Sub
        End If
        SaveItem()
    End Sub

    Private Sub SaveItem()
        'Dim sUnit As String = GetID_to_String_off("Select sUName From TblSaleUnit Where pUName = '" & cboUnit.Text & "' LIMIT 1")
        'If sUnit = "" Then
        '    MsgBox("Invalid sale unit!")
        '    Exit Sub
        'End If
        Dim cStd As Integer = 0
        Dim jsonObject As New JObject()
        jsonObject("rkey") = RegKey
        jsonObject("RegAcNo") = RegAcNo
        jsonObject("isStockQtyNoSale") = is_StockQtyNoSale
        jsonObject("Barcode") = cboBarcode.Text
        jsonObject("Store") = LoginStore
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
        Dim responseDict As Dictionary(Of String, Object) = PostJsonToApi("Sale/SaveItemConversation", jsonToSend)
        If responseDict.ContainsKey("message") Then
            If responseDict("std") = 0 Then
                Dim OffChk As Integer = GetString_to_ID_off("Select  AID From TblStock Where Barcode = '" & cboBarcode.Text &
                                        "' and Store = '" & LoginStore & "' LIMIT 1")
                Dim ExcuteSLite As String = ""
                If OffChk = 0 Then
                    ExcuteSLite = responseDict("executelite").ToString() & responseDict("sliite").ToString()
                Else
                    ExcuteSLite = ExcuteSLite & "Update TblStock set StockName = '" & txtStName.Text & "',Catg = '" & cboCatg.Text &
                    "',UName = '" & cboUnit.Text & "',sUName = '" & cboUnit.Text & "',SubCatg = '" & cboCatg.Text & "',BrdnName = '',SrtSName = '" &
                    MMWords(txtStName.Text) & "',Reorder = '0',CrStd = '" & cStd & "' Where Barcode = '" & cboBarcode.Text & "' and Store = '" & LoginStore & "'«"
                End If
                Dim StdCatg As String = GetID_to_String_off("SELECT Catg FROM TblCatg  WHERE Catg = '" & cboCatg.Text & "' AND SubCatg = '" & cboCatg.Text & "' LIMIT 1")
                If StdCatg = "" Then
                    ExcuteSLite = ExcuteSLite & "INSERT INTO TblCatg (Catg,SubCatg) values ('" & cboCatg.Text & "','" & cboCatg.Text & "')«"
                End If
                Dim StdUnit As String = GetID_to_String_off("SELECT UName FROM TblUnit  WHERE UName = '" & cboUnit.Text & "' LIMIT 1")
                If StdUnit = "" Then
                    ExcuteSLite = ExcuteSLite & "INSERT INTO TblUnit (UName) values ('" & cboUnit.Text & "')«"
                End If

                'Dim SaleUnit_ As String = GetID_to_String_off("Select sUName From TblSaleUnit Where pUName = '" & cboUnit.Text & "' LIMIT 1")
                'If StdUnit = "" Then
                '    ExcuteSLite = ExcuteSLite & "INSERT INTO TblUnit (UName) values ('" & cboUnit.Text & "')«"
                'End If

                'Dim sUnit As String = GetID_to_String_off("Select sUName From TblSaleUnit Where pUName = '" & cboUnit.Text & "' LIMIT 1")
                'If sUnit = "" Then
                '    MsgBox("Invalid sale unit!")
                '    Exit Sub
                'End If

                If ExcuteSLite <> "" Then
                    CreateTBL_Off(ExcuteSLite.Replace("«", ";"))
                    SendNoti("", ExcuteSLite)
                End If
                LoadCatg()
                LoadUnit()
                'LoadStore()
                txtStName.Text = ""
                UC_Sale.SDgv.Rows.Clear()
                UC_Sale.dt_Src.Rows.Clear()
                UC_Sale.CustID = 0
                UC_Sale.CustName = ""
                'UC_Sale.lbl_CustomerName.Text = ""
                'MsgBox("Save Complete!")

                'txtClrs
                UC_Sale.UsedPoint = 0
                UC_Sale.DoDisEnter = False
                'UC_Sale.txtClrs_2()
                UC_Sale.tx_Price.Text = "0"
                UC_Sale.tx_Total.Text = "0"
                UC_Sale.lbl_Qty.Text = "0"
                'txtoPrice.Text = "0"
                'txtQty.Text = "0"
                UC_Sale.txtGTotal.Text = "0"
                UC_Sale.txtItDiscount.Text = "0"
                'txtQty.Enabled = True
                'End Clrs

                Me.Close()
            End If
            'MsgBox(responseDict("message").ToString())
            With FrmNoData
                .data_ = responseDict("message").ToString()
                .ShowDialog()
            End With
        Else
            With FrmNoData
                .data_ = "No message received."
                .ShowDialog()
            End With
            MsgBox("No message received.")
        End If
        'Catch Ex As Exception
        'MsgBox("Error: " & Ex.Message)
        'End Try
    End Sub

    Private Sub txtAmt_KeyDown(sender As Object, e As KeyEventArgs) Handles txtAmt.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Save_Conv_item()
        End Select
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Save_Conv_item()
    End Sub

End Class