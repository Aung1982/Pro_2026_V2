Imports System.Drawing.Printing
Imports Newtonsoft.Json.Linq

Public Class FrmSsOption
    Public Shared SetBank As Boolean
    Private GridPrinter As DataGridPrinter
    Public Shared Do_Dgv As String
    Dim UC_Sale As UCSale = New UCSale
    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        Me.Close()
        FrmSelectVrSetup.ShowDialog()
    End Sub
    Private Sub Form1_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub

    Public Sub printbonus_1(ByVal Title_ As String)
        GridPrinter = Nothing
        If GridPrinter Is Nothing Then
            GridPrinter = New DataGridPrinter(Me.DataGridView7)
        End If
        With GridPrinter
            .HeaderText = Title_ ' "ROOM ITEM(Light Food)"
            .HeaderHeightPercent = CInt(4)
            .FooterHeightPercent = CInt(4)
            .InterSectionSpacingPercent = CInt(1)
            .HeaderPen = New Pen(Color.Black)
            .FooterPen = New Pen(Color.Black)
            .GridPen = New Pen(Color.Black)
            'Page Setup
            Dim a As New System.Drawing.Printing.PaperSize("A4", 827, 1169)
            a.PaperName = Paper_Kind
            Dim ps As New PageSettings
            ps.PaperSize = a
            ps.Landscape = Paper_Lansc
            ps.Margins.Top = Paper_Top
            ps.Margins.Bottom = Paper_Bottom
            ps.Margins.Left = Paper_Left
            ps.Margins.Right = Paper_Right
            .PrintDocument.DefaultPageSettings = ps
            'End Page Set Up
            .PrintDocument.PrinterSettings.PrinterName = x_PrinterName
        End With
        With Me.PrintPreviewDialog1
            'PrintPreviewDialog1.window
            .Document = GridPrinter.PrintDocument
            If .ShowDialog = DialogResult.OK Then
                GridPrinter.Print()
            End If
        End With
    End Sub
    Public Sub exam_DGV_1(ByVal Dgv As DataGridView) ' ByVal lst() As Integer, ByVal work_Std() As Boolean)
        Dim dt As New DataTable
        ReDim AlignBoday(Dgv.Columns.Count - 1)
        For j As Integer = 0 To Dgv.Columns.Count - 1
            If Dgv.Columns(j).Visible = True Then
                dt.Columns.Add(Dgv.Columns(j).HeaderText, GetType(String))
                If Dgv.Columns(j).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight Then
                    AlignBoday(j) = 1
                Else
                    AlignBoday(j) = 0
                End If
            End If
            'If work_Std(j) = True Then dt.Columns.Add(Dgv.Columns(j).HeaderText, GetType(String))
        Next

        For i As Integer = 0 To Dgv.Rows.Count - 1
            Dim StRow As DataRow = dt.NewRow()
            Dim k As Integer = 0
            For j As Integer = 0 To Dgv.Columns.Count - 1
                If Dgv.Columns(j).Visible = True Then
                    StRow(k) = Dgv.Rows(i).Cells(j).Value & " "
                    k += 1
                End If
            Next
            dt.Rows.Add(StRow)
        Next

        With Me.DataGridView7
            .DataSource = dt
            Dim k As Integer = 0
            For j As Integer = 0 To Dgv.Columns.Count - 1
                If Dgv.Columns(j).Visible = True Then
                    .Columns(k).Width = Dgv.Columns(j).Width
                    k += 1
                End If
            Next
        End With
    End Sub
    Private Sub Exp_Excel(ByVal Dgv As DataGridView)
        'ExplorereVisible()
        Dim SD As New SaveFileDialog()
        SD.Filter = "Excel (*.xlsx)|*.xlsx"
        If SD.ShowDialog() = DialogResult.OK Then
            If SD.FileName <> "" Then

                Dim TemPDgv As New DataGridView
                Dim PrCount As Integer = 0
                For i As Integer = 0 To Dgv.Columns.Count - 1
                    If Dgv.Columns(i).Visible = True Then
                        PrCount += 1
                    End If
                Next

                Dim Clm As Integer = 0
                TemPDgv.ColumnCount = PrCount  ' Dgv.Columns.Count
                For i As Integer = 0 To Dgv.Columns.Count - 1
                    If Dgv.Columns(i).Visible = True Then
                        TemPDgv.Columns(Clm).HeaderText = Dgv.Columns(i).HeaderText
                        Clm += 1
                    End If
                Next

                For cc As Integer = 0 To Dgv.Rows.Count - 1
                    Dim AddClm As Integer = 0
                    TemPDgv.Rows.Add()
                    For j As Integer = 0 To Dgv.Columns.Count - 1
                        If Dgv.Columns(j).Visible = True Then
                            'If IsDate(Dgv.Rows(cc).Cells(j).Value) = True Then
                            '    TemPDgv.Rows(cc).Cells(AddClm).Value = CDate(Dgv.Rows(cc).Cells(j).Value).ToShortDateString
                            'Else
                            TemPDgv.Rows(cc).Cells(AddClm).Value = Dgv.Rows(cc).Cells(j).Value
                            'End If
                            AddClm += 1
                        End If
                    Next
                    'End If
                Next

                Cls_Global.dgv = TemPDgv
                FrmExportToExcelProgrss.File_Name = SD.FileName
                FrmExportToExcelProgrss.ShowDialog()

            End If
        End If
    End Sub

    Private Sub btnDmg_Click(sender As Object, e As EventArgs)
        Select Case Do_Dgv
            Case "All"
                Exp_Excel(UCDraft.Dgv_Draft)
            Case "Details"
                Exp_Excel(UCDraft.Dgv_All)
        End Select
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
        FrmAddServices.ShowDialog()
    End Sub

    Private Sub btnDiscount_Click(sender As Object, e As EventArgs) Handles btnDiscount.Click
        Me.Close()
        FrmSaleDiscount.ShowDialog()

    End Sub

    Private Sub btnCrdSale_Click(sender As Object, e As EventArgs) Handles btnCrdSale.Click
        Me.Close()
        ' UC_Sale.CustSale()

        UC_Sale.Action_Sale(Keys.F7)
    End Sub

    Private Sub btnDraft_Click(sender As Object, e As EventArgs) Handles btnDraft.Click
        Me.Close()
        UC_Sale.Action_Sale(Keys.F8)
    End Sub

    Private Sub btnTras_Click_1(sender As Object, e As EventArgs) Handles btnTras.Click
        If P_s_Tran = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        With FrmSale_Tran_Usg_Dmg
            .Text = "ပြောင်းရွှေ့ရန်"
            .cboToStore.Visible = True
            .Label1.Visible = True
            .ChkTrnPrice.Visible = True
            .ChkTrnPrice.Checked = False
            Me.Close()
            .ShowDialog()
        End With
    End Sub

    Private Sub btnUsed_Click(sender As Object, e As EventArgs) Handles btnUsed.Click
        If P_s_Used = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        With FrmSale_Tran_Usg_Dmg
            .Text = "အသုံးစာရင်းသွင်းရန်"
            .cboToStore.Visible = False
            .Label1.Visible = False
            .ChkTrnPrice.Visible = False
            Me.Close()
            .ShowDialog()
        End With
    End Sub

    Private Sub FrmSsOption_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim def As Integer = 0 '-44
        If is_Delivery Then
            'Me.Height = 744
            'btnDeli.Visible = True
            btnDeli.Enabled = True
        Else
            'Me.Height = 700
            'btnDeli.Visible = False
            'def = 44
            btnDeli.Enabled = False
        End If
        'btnCrdSale.Location = New Point(1, 220 - def)
        'btnDraft.Location = New Point(1, 264 - def)
        'btnOrder.Location = New Point(1, 308 - def)
        'btnDiscount.Location = New Point(1, 352 - def)
        'btnBank.Location = New Point(1, 396 - def)
        'btnFind.Location = New Point(1, 440 - def)
        'btnTras.Location = New Point(1, 484 - def)
        'btnUsed.Location = New Point(1, 528 - def)
        'btnDmg.Location = New Point(1, 572 - def)
        'btnConv.Location = New Point(1, 616 - def)
        'btnPrint.Location = New Point(1, 660 - def)
        'btnClose.Location = New Point(1, 704 - def)
        btnClose.Focus()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btnDmg.Click
        If P_s_Dmg = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If

        With FrmSale_Tran_Usg_Dmg
            .Text = "အပျက်စာရင်းသွင်းရန် "
            .cboToStore.Visible = False
            .Label1.Visible = False
            .ChkTrnPrice.Visible = False
            Me.Close()
            .ShowDialog()
        End With
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub btnHome_Click(sender As Object, e As EventArgs) Handles btnHome.Click
        Me.Close()
        UC_Sale.Action_Sale(Keys.F1)

    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        Me.Close()
        UC_Sale.Action_Sale(Keys.F2)
    End Sub

    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click
        Me.Close()
        UC_Sale.Action_Sale(Keys.F3)
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles btnOrder.Click
        Me.Close()
        UC_Sale.Action_Sale(Keys.F9)
    End Sub

    Private Sub btnBank_Click(sender As Object, e As EventArgs) Handles btnBank.Click
        Me.Close()
        UC_Sale.Action_Sale(Keys.F10)
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles btnConv.Click
        If UC_Sale.dt_Src.Rows.Count = 0 Then
            MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
            Exit Sub
        End If

        '    New DataColumn("ExpDate", GetType(String)),
        For i As Integer = 0 To UC_Sale.dt_Src.Rows.Count - 1
            With UC_Sale.dt_Src.Rows(i)
                If .Item("ExpDate").ToString <> "" Then
                    MsgBox("Expire ပစ္စည်းနှင့် IMEI ပစ္စည်းများကို လက်ဆောင်ခြင်းပြုလုပ်မရပါ။")
                    Exit Sub
                End If
            End With
        Next
        FrmConversionItem.DGVStock.Rows.Clear()
        Dim SAmt As Double = 0
        Dim PAmt As Double = 0
        For i As Integer = 0 To UC_Sale.dt_Src.Rows.Count - 1
            With UC_Sale.dt_Src.Rows(i)
                FrmConversionItem.DGVStock.Rows.Add()
                FrmConversionItem.DGVStock.Rows(i).Cells(0).Value = i + 1
                FrmConversionItem.DGVStock.Rows(i).Cells(1).Value = .Item("Store").ToString
                FrmConversionItem.DGVStock.Rows(i).Cells(2).Value = .Item("BCode").ToString
                FrmConversionItem.DGVStock.Rows(i).Cells(3).Value = .Item("StockName").ToString
                FrmConversionItem.DGVStock.Rows(i).Cells(4).Value = .Item("dQty").ToString
                FrmConversionItem.DGVStock.Rows(i).Cells(5).Value = .Item("duPriceName").ToString
                FrmConversionItem.DGVStock.Rows(i).Cells(6).Value = .Item("DpyPrice")
                'Find Purchase Price
                'Dim Get_PPrice() As String
                Dim gPPrice As String = "0"
                If .Item("BCode").ToString <> "" Then

                    '                gPPrice = GetString_to_Double("SELECT CASE  WHEN SUM(Qty) = 0 THEN 0  ELSE SUM(Price * Qty) / SUM(Qty)  END AS AvgPricen  FROM (" &
                    '"SELECT TOP 50 Qty,Price  FROM TblPurchase WHERE rKey = '" & RegKey & "' AND Store = N'" & .Item("Store").ToString & "' AND Price > 0 AND Barcode = N'" &
                    '.Item("BCode").ToString & "' ORDER BY AID DESC) AS Sub")
                    gPPrice = 0 'GetDataFromApi("http://" & ApiUrl & "/api/Sale/GetP_Price_For_Conversion/" & DbName & "/" & .Item("BCode").ToString & "/" & .Item("Store").ToString & "/" & RegKey)

                    Dim jsonObject As New JObject()
                    jsonObject("rKey") = RegKey
                    jsonObject("BCode") = .Item("BCode").ToString
                    jsonObject("Store") = .Item("Store").ToString
                    Dim jsonToSend As String = jsonObject.ToString()
                    'Dim dt As DataTable
                    Dim api As ApiResult = PostJsonToApi_DT("Sale/GetP_Price_For_Conversion_2", jsonToSend)
                    If api.Success Then
                        gPPrice = ChangeNumber(api.val_1)
                    End If
                End If

                'If Intr_Condi = True  Then
                '    asdasd
                '    Get_PPrice = UC_Sale.GetPPrice_Exp(.Item("BCode").ToString, .Item("pQty"), .Item("Store").ToString, .Item("ExpDate").ToString)
                'Else
                '    Get_PPrice = UC_Sale.GetPPrice_offExp(.Item("BCode").ToString, .Item("pQty"), .Item("Store").ToString, .Item("ExpDate").ToString)
                'End If
                'Else
                '    ReDim Get_PPrice(2)
                '    Get_PPrice(0) = "0"
                '    Get_PPrice(1) = ""

                'Dim gPPrice As Double = ChangeNumber(Get_PPrice(0))
                'If ChangeNumber(Get_PPrice(0)) = 0 And .Item("BCode").ToString <> "" Then
                '    gPPrice = "(Select Top(1) Case When Price > 0 Then Price else FPrice * " &
                '            Currency_Rate & " END  From TblPurchase Where  Barcode = N'" &
                '            .Item("BCode").ToString & "' and rKey = '" & RegKey & "' Order By AID DESC)"
                'End If
                'End Find
                FrmConversionItem.DGVStock.Rows(i).Cells(7).Value = gPPrice ' ဝယ်ဈေး
                FrmConversionItem.DGVStock.Rows(i).Cells(8).Value = ChangeNumber(.Item("pQty").ToString) * gPPrice

                FrmConversionItem.DGVStock.Rows(i).Cells(9).Value = .Item("pQty").ToString 'ဝယ်ဈေး aMOUNT
                FrmConversionItem.DGVStock.Rows(i).Cells(10).Value = .Item("pUName").ToString

                SAmt += .Item("Total")
                PAmt += ChangeNumber(.Item("pQty").ToString) * gPPrice
            End With
        Next
        FrmConversionItem.DGVStock.DefaultCellStyle.WrapMode = DataGridViewTriState.True
        FrmConversionItem.DGVStock.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
        FrmConversionItem.txtQty.Text = "1"
        FrmConversionItem.txtSalePrice.Text = Tp(SAmt)
        FrmConversionItem.txtPurchasePrice.Text = Tp(PAmt)
        FrmConversionItem.txtAmt.Text = Tp(SAmt)
        FrmConversionItem.ShowDialog()
        Me.Close()
        'off_m = off_m & "INSERT INTO TblSSaveDraft (IDate,VrNo,StockName,dQty,BCode,Catg,Discount,Price,Store,SaleType,UName,Services,Time,CID,CrStd,Total,DpyPrice,CName,"
        '        off_m = off_m & "duPriceName,uFormula,pQty,oPrice,sUName,sQty,SaveSuName,SaveSuQtyFList,SaveSuQty,ExpDate,ChkCgPrice,rKey,OdType,SubCatg,BrdnName) values ('"
        '        off_m = off_m & LoginDate & "',N'" & VID & "',N'" & .Item("StockName").ToString & "',N'" & .Item("dQty") & "',N'" & .Item("BCode").ToString & "',N'"
        '        off_m = off_m & .Item("Catg") & "','" & .Item("Discount") & "','" & .Item("DpyPrice") & "',N'" & .Item("Store").ToString & "',N'" & .Item("SaleType").ToString & "',N'"
        '        off_m = off_m & .Item("pUName").ToString & "',N'" & .Item("Services").ToString & "','" & CStr(TimeOfDay()) & "','" & CID_ & "','" & .Item("CrStd") & "','"
        '        off_m = off_m & .Item("Total") & "','" & .Item("DpyPrice") & "',N'" & CName & "',N'" & .Item("duPriceName") & "',N'" & .Item("uFormula") & "','" & .Item("pQty") & "','" & .Item("oPrice") & "',N'"
        '        off_m = off_m & .Item("sUName") & "','" & .Item("sQty") & "',N'" & .Item("SaveSuName") & "',N'" & .Item("SaveSuQtyFList") &
        '            "',N'" & .Item("SaveSuQty") & "','" & .Item("ExpDate") & "','" & .Item("ChkCgPrice") &
        '            "','" & RegKey & "','" & Odr & "',N'" & .Item("SubCatg") & "',N'" & .Item("BrdnName") & "');"
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles btnDeli.Click
        'If ps_Sale = 0 Then
        '    MsgBox("Not Allowed!")
        '    Me.Close()
        '    Exit Sub
        'End If
        Me.Close()
        If is_Delivery Then UC_Sale.Action_Sale(Keys.F6)
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles btnFind.Click
        Me.Close()
        UC_Sale.Action_Sale(Keys.F12)

    End Sub

    Private Sub btnClose_KeyDown(sender As Object, e As KeyEventArgs) Handles btnClose.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub

    Private Sub Button2_Click_1(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
        FrmAddServiceItem.btnStore.Enabled = True
        FrmAddServiceItem.DraftNo = ""
        FrmAddServiceItem.txtCName.Text = ""
        FrmAddServiceItem.CAID = 0
        FrmAddServiceItem.CPh = ""
        FrmAddServiceItem.CAddress = ""
        FrmAddServiceItem.SaleDgv.Rows.Clear()
        FrmAddServiceItem.ShowDialog()
    End Sub
End Class