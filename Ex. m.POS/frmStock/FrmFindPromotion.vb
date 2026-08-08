Imports System.Data.SQLite
Public Class FrmFindPromotion

    Dim UC_ItemPromotion As UCItemPromotion = New UCItemPromotion
    Private Sub FrmFindSVr_Load(sender As Object, e As EventArgs) Handles Me.Load
        IniLoadData()
    End Sub
    Private Sub IniLoadData()
        LoadShop(Store_Table)
        BtnDtBackColor()
        btnItmAll.BackColor = Color.FromArgb(26, 92, 107)
        btnItmAll.ForeColor = Color.White

    End Sub
    Private Sub BtnDtBackColor()
        btnItmAll.BackColor = Color.White '  Color.FromArgb(230, 230, 230)
        btnItmAll.ForeColor = Color.Black

        btnItmBarcode.BackColor = Color.White '  Color.FromArgb(230, 230, 230)
        btnItmBarcode.ForeColor = Color.Black

        btnItmName.BackColor = Color.White '  Color.FromArgb(230, 230, 230)
        btnItmName.ForeColor = Color.Black

        btnItmCatg.BackColor = Color.White '  Color.FromArgb(230, 230, 230)
        btnItmCatg.ForeColor = Color.Black

        btnItmBrand.BackColor = Color.White '  Color.FromArgb(230, 230, 230)
        btnItmBrand.ForeColor = Color.Black

        btnItmSubCatg.BackColor = Color.White '  Color.FromArgb(230, 230, 230)
        btnItmSubCatg.ForeColor = Color.Black
    End Sub
    Private Sub LoadShop(dt As DataTable)

        pnlShop.Controls.Clear()
        pnlShop.AutoScroll = True

        Const ItemWidth As Integer = 110
        Const ItemHeight As Integer = 44
        Const MarginX As Integer = 8
        Const MarginY As Integer = 8
        Const StartLeft As Integer = 27
        Const StartTop As Integer = 8
        Dim Col As Integer = 0
        Dim Row As Integer = 0
        Dim i As Integer = 1

        For Each dr As DataRow In dt.Rows
            If dr("Store").ToString <> "" Then
                Dim lbl As New Label
                With lbl
                    .Name = "Slt" & i
                    '    .Text = "All"
                    'Else
                    .Text = dr("Store").ToString
                    .Tag = dr("Store").ToString
                    .Width = ItemWidth
                    .Height = ItemHeight
                    .AutoSize = False
                    '==========================
                    .Left = StartLeft + (Col * (ItemWidth + MarginX))
                    .Top = StartTop + (Row * (ItemHeight + MarginY))
                    .TextAlign = ContentAlignment.MiddleCenter
                    .Cursor = Cursors.Hand
                    If LoginStore = dr("Store").ToString Then
                        .BackColor = Color.FromArgb(26, 92, 107)
                        .ForeColor = Color.White
                    Else
                        .BackColor = Color.White ' FromArgb(230, 230, 230)
                        .ForeColor = Color.Black
                    End If
                    .BorderStyle = BorderStyle.None
                    'Pyidaungsu, 11.25pt
                    .Font = New Font("Pyidaungsu", 11, FontStyle.Regular)
                End With
                AddHandler lbl.Click, AddressOf Shop_Click
                pnlShop.Controls.Add(lbl)
                i += 1
                '==========================
                ' Next Column
                '==========================
                Col += 1
                If Col = 4 Then
                    Col = 0
                    Row += 1
                End If
            End If
        Next

    End Sub

    Private Sub Shop_Click(sender As Object, e As EventArgs)
        'အားလုံးကို Normal ပြန်လုပ်
        For Each ctl As Control In pnlShop.Controls
            If TypeOf ctl Is Label Then
                ctl.BackColor = Color.White '  Color.FromArgb(230, 230, 230)
                ctl.ForeColor = Color.Black
            End If
        Next
        'Click လုပ်ထားတာကို Selected
        Dim lbl As Label = CType(sender, Label)
        lbl.BackColor = Color.FromArgb(26, 92, 107)
        lbl.ForeColor = Color.White
    End Sub
    Private Function getStore() As String
        Dim ShopName As String = ""
        For Each ctl As Control In pnlShop.Controls
            If TypeOf ctl Is Label Then
                If ctl.BackColor = Color.FromArgb(26, 92, 107) Then
                    ShopName = ctl.Text
                    Exit For
                End If
            End If
        Next
        If ShopName = "" Then ShopName = "All"
        Return ShopName
    End Function
    Private Function getItem() As String
        Dim ItmName As String = ""
        For Each ctl As Control In pnlItem.Controls
            If TypeOf ctl Is Label Then
                If ctl.BackColor = Color.FromArgb(26, 92, 107) Then
                    ItmName = ctl.Text
                    Exit For
                End If
            End If
        Next
        Return ItmName
    End Function

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim strBlcStore As String = getStore()
        Dim strType As String = getItem()
        Dim strType_Conv As String = Conv_SP(strType)
        Dim SerData As String = txtData.Text
        UC_ItemPromotion.Find_form_Promotion(strBlcStore, strType_Conv, SerData, "STOCK", 0, "ALL")
        Me.Close()
    End Sub
    Private Function Conv_SP(ByVal b As String) As String
        Select Case b
            Case "Barcode"
                Return "BARCODE"
            Case "အမည်"
                Return "NAME"
            Case "အမျိုးအစား"
                Return "CATEGORY"
            Case "အမျိုးအစားခွဲ"
                Return "SUBCATEGORY"
            Case "Brand"
                Return "BRAND"
            Case "All"
                Return "ALL"
            Case Else
                Return b
        End Select
    End Function
    Private Sub btnItmAll_Click(sender As Object, e As EventArgs) Handles btnItmAll.Click, btnItmBarcode.Click, btnItmName.Click, btnItmCatg.Click, btnItmBrand.Click, btnItmSubCatg.Click
        BtnDtBackColor()
        Dim lbl As Label = CType(sender, Label)
        lbl.BackColor = Color.FromArgb(26, 92, 107)
        lbl.ForeColor = Color.White
        Dim sto As String = getStore()
        Dim qyLite As String = " Where Store = '" & sto & "'"
        If sto = "All" Or sto = "" Then
            qyLite = ""
        End If
        Select Case lbl.Text
            Case "Barcode"
                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select Barcode From TblStock " & qyLite & " Group By Barcode", con_off)
                da.Fill(ds, "A")
                Dim R As DataRow = ds.Tables("A").NewRow
                R("Barcode") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                txtData.DataSource = ds.Tables("A")
                txtData.DisplayMember = "Barcode"

            Case "အမည်"
                qyLite = " Where Store = '" & sto & "'"
                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select StockName From TblStock  " & qyLite & " Group By StockName", con_off)
                da.Fill(ds, "A")
                Dim R As DataRow = ds.Tables("A").NewRow
                R("StockName") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                txtData.DataSource = ds.Tables("A")
                txtData.DisplayMember = "StockName"

            Case "အမျိုးအစား"
                LoadCatg("Select Catg as Itm From TblCatg  Where Catg <>''")

            Case "အမျိုးအစားခွဲ"
                LoadCatg("Select SubCatg as Itm From TblStock  " & qyLite & " Group By SubCatg")

            Case "Brand"
                LoadCatg("Select BrdnName as Itm From TblStock  " & qyLite & " and BrdnName <> ''  Group By BrdnName")
        End Select
    End Sub
    Private Sub LoadCatg(ByVal str As String)
        txtData.DataSource = Nothing
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter(str, con_off)
        da.Fill(ds, "A")
        Dim dt As DataTable = ds.Tables("A")
        txtData.DataSource = ds.Tables("A")
        txtData.DisplayMember = "Itm"
    End Sub

    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click
        IniLoadData()
    End Sub

End Class
