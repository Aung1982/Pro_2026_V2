Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports System.Windows.Forms
Public Class UCSale
    Public Shared dt_Src As DataTable = New DataTable()
    Public Shared U As UCSale
    Public Shared SDgv As DataGridView
    Dim StockCur_Std As Integer
    Public Shared tx_Total As Label
    Private _toolTip As New ToolTip()
    Dim DgvEdit As Boolean
    Public Shared DoOther As Boolean
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Private Sub LoadSP()
        cboSlaeType.Items.Clear()
        Select Case St_NumSalePrice
            Case 1
                cboSlaeType.Items.Add("လက်လီ (F10)")
                cboSlaeType.Items.Add("လက်ဆောင်")
            Case 2
                cboSlaeType.Items.Add("လက်လီ (F10)")
                cboSlaeType.Items.Add("လက်ကား ၁ (F11)")
                cboSlaeType.Items.Add("လက်ဆောင်")
            Case 3
                cboSlaeType.Items.Add("လက်လီ (F10)")
                cboSlaeType.Items.Add("လက်ကား ၁ (F11)")
                cboSlaeType.Items.Add("လက်ကား ၂ (F12)")
                cboSlaeType.Items.Add("လက်ဆောင်")
            Case 4
                cboSlaeType.Items.Add("လက်လီ (F10)")
                cboSlaeType.Items.Add("လက်ကား ၁ (F11)")
                cboSlaeType.Items.Add("လက်ကား ၂ (F12)")
                cboSlaeType.Items.Add("လက်ကား ၃")
                cboSlaeType.Items.Add("လက်ဆောင်")
            Case Else
                cboSlaeType.Items.Add("လက်လီ (F10)")
                cboSlaeType.Items.Add("လက်ဆောင်")
        End Select
    End Sub

    Private Sub UCSale_Load(sender As Object, e As EventArgs) Handles Me.Load
        LoadSaleSetting()
    End Sub
    Private Sub ToolTpLoad()
        'Dim Info1 As String = "F1 (Sale Not Print),F2 (Sale and Print),F3 (Find Stock),F7 (Sale with Customer)."

        _toolTip.Active = True
        _toolTip.AutoPopDelay = 5000
        _toolTip.IsBalloon = True
        _toolTip.InitialDelay = 100
        _toolTip.ToolTipIcon = ToolTipIcon.Info
        'Info1 = Info1 & "."
        _toolTip.SetToolTip(txtBarCode, "F1 (Sale Not Print),F2 (Sale and Print),F3 (Find Stock),F7 (Sale with Customer),F8 (Save Draft).")
    End Sub
    Private Sub LoadSrvUnit()
        'TblServices (AID INTEGER AUTO INCREMENT,SName TEXT,UName TEXT,Price
        Dim da As SQLiteDataAdapter
        Dim ds As New DataSet
        da = New SQLiteDataAdapter("Select UName From TblServices Group By UName", con_off)
        ds = New DataSet()
        da.Fill(ds, "A")
        Dim R As DataRow = ds.Tables("A").NewRow
        R("UName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        FrmAddServices.cboUnit.DataSource = ds.Tables("A")
        FrmAddServices.cboUnit.DisplayMember = "UName"
    End Sub
    Private Sub LoadSrvName()
        'TblServices (AID INTEGER AUTO INCREMENT,SName TEXT,UName TEXT,Price
        Dim da As SQLiteDataAdapter
        Dim ds As New DataSet
        da = New SQLiteDataAdapter("Select SName From TblServices Group By SName", con_off)
        ds = New DataSet()
        da.Fill(ds, "A")
        Dim R As DataRow = ds.Tables("A").NewRow
        R("SName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        FrmAddServices.CboName.DataSource = ds.Tables("A")
        FrmAddServices.CboName.DisplayMember = "SName"
        LoadSrvUnit()
    End Sub

    Public Sub LoadSaleSetting()
        DoOther = False
        DgvEdit = False
        Dim screenWidth As Integer = Screen.PrimaryScreen.Bounds.Width
        Dim screenHeight As Integer = Screen.PrimaryScreen.Bounds.Height
        Dim AddValues As Integer = screenWidth - 1280
        If St_itmPackSize = 0 Then
            RadByOne.Checked = True
            RadByOne.Visible = False
            RadByPack.Visible = False
            '396, 49
            txtBarCode.Width = 497 + AddValues
        Else
            RadByOne.Visible = True
            RadByPack.Visible = True
            '396, 49
            txtBarCode.Width = 396 + AddValues
        End If

        SaleDgv.DefaultCellStyle.Font = Ft9b
        SaleDgv.ColumnHeadersDefaultCellStyle.Font = Ft9b
        UCSaleOut.U.lblExRate.Text = CStr(Currency_Rate) & " Ks"
        ToolTpLoad()
        LoadSP()
        cboSlaeType.SelectedIndex = 0
        chkQty.Checked = False
        chkEditPrice.Checked = False
        tx_Total = Me.txtTotal

        'Private Sub SaleDgv_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles SDgv.CellEndEdit
        '    Private Sub DataGridView1_EditingControlShowing(sender As System.Object, e As DataGridViewEditingControlShowingEventArgs) Handles SDgv.EditingControlShowing
        SDgv = Me.SaleDgv
        AddHandler SDgv.CellEndEdit, AddressOf SaleDgv_CellEndEdit
        AddHandler SDgv.EditingControlShowing, AddressOf DataGridView1_EditingControlShowing
        'Get_StockSaleData()
        LoadSrvName()

        If dt_Src.Columns.Count = 0 Then
            dt_Src.Columns.AddRange(New DataColumn() {
          New DataColumn("No", GetType(Integer)),
          New DataColumn("StockName", GetType(String)),
          New DataColumn("Qty", GetType(Double)),
          New DataColumn("BCode", GetType(String)),
           New DataColumn("Catg", GetType(String)),
            New DataColumn("Discount", GetType(Double)),
             New DataColumn("Price", GetType(Double)),
              New DataColumn("Store", GetType(String)),
               New DataColumn("SaleType", GetType(String)),
                 New DataColumn("UName", GetType(String)),
                  New DataColumn("Services", GetType(String)),
                    New DataColumn("CrStd", GetType(String)),
             New DataColumn("pSize", GetType(Double)),
            New DataColumn("DpyQty", GetType(Double)),
             New DataColumn("Total", GetType(Double)),
             New DataColumn("DpyPrice", GetType(Double))
        })
        End If
        dt_Src.Rows.Clear()
        txtClrs_2()
        Panel3.Visible = False
        SDgv.Rows.Clear()
    End Sub

    Private Sub SaveToDt(ByVal Qty As Double, ByVal StName As String, ByVal BCode As String, ByVal StCatg As String, ByVal DpyPrice As Double, ByVal SType As String, ByVal UName As String, ByVal SrvStd As String, ByVal CStd As Integer, ByVal Dis As Double, ByVal PkSize As Double, ByVal perPrice As Double)
        If LoginStore = "" Then
            MsgBox("Select Store!")
            Exit Sub
        End If
        Dim DpyUnit As String = ""
        '    SaveToDt(Qt, rows(0).Item("StockName").ToString, rows(0).Item("Barcode").ToString, rows(0).Item("Catg").ToString, Q_Sp, Sale_Type, rows(0).Item("UName").ToString, "0", rows(0).Item("CrStd"), Dis_, pSize)
        Dim rows As DataRow() = dt_Src.Select(" BCode = '" & BCode & "' and Store = '" & LoginStore & "' and DpyPrice = '" & DpyPrice & "' and pSize = '" & PkSize & "' and  CrStd = '" & CStd & "' and Services = '0'")
        If rows.Count > 0 Then
            Dim OQty As Double = Qty + rows(0).Item("Qty")
            Dim DpyQty As Double = 0
            If PkSize > 0 Then
                DpyQty = CStr(OQty / PkSize)
                DpyUnit = " ပါကင်"
            Else
                DpyQty = OQty
                DpyUnit = UName
            End If
            rows(0).Item("Qty") = OQty
            rows(0).Item("UName") = DpyUnit
            rows(0).Item("Discount") = Dis
            rows(0).Item("DpyQty") = DpyQty
            rows(0).Item("Total") = DpyQty * DpyPrice
        Else
            Dim OQty As Double = Qty
            Dim DpyQty As Double = 0
            If PkSize > 0 Then
                DpyQty = CStr(Qty / PkSize)
                DpyUnit = " ပါကင်"
            Else
                DpyQty = OQty
                DpyUnit = UName
            End If
            dt_Src.Rows.Add(New Object() {dt_Src.Rows.Count + 1, StName, Qty, BCode, StCatg, Dis, perPrice, LoginStore, SType, DpyUnit, SrvStd, CStd, PkSize, DpyQty, DpyQty * DpyPrice, DpyPrice})
        End If
        AddingToDgv()
    End Sub

    Private Sub txtBarCode_MouseDown(sender As Object, e As KeyEventArgs) Handles txtBarCode.KeyDown
        Select Case e.KeyData
            Case Keys.Down
                If Panel3.Visible = True And DataGridView2.RowCount > 1 Then
                    DataGridView2.Focus()
                    DataGridView2.Rows(0).Selected = True
                End If
            Case Keys.F3
                With FrmSerchStockItem
                    .StName = LoginStore
                    .ShowDialog()
                    txtBarCode.Text = .SelectBCode
                End With
            Case Keys.F2
                Dim d2 As Integer = MessageBox.Show("အရောင်းစာရင်းသွင်းမည်, With Print Press(Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                If d2 = 6 Then
                    SaveToPurchase(True)
                End If
            Case Keys.F1
                Dim d2 As Integer = MessageBox.Show("အရောင်းစာရင်းသွင်းမည်, Without Print Press(Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                If d2 = 6 Then
                    SaveToPurchase(False)
                End If
            Case Keys.F7
                CustSale()
            Case Keys.Enter
                If LoginStore = "" Then
                    MsgBox("Select Store!")
                    Exit Sub
                End If
                Panel3.Visible = False
                If St_itmPackSize = 0 Then
                    BCodeKeyDown("")
                Else
                    Dim strQuery As String = "Barcode = '" & txtBarCode.Text & "' and Store = '" & LoginStore & "'"
                    Dim g_Chk As Integer = GetString_to_Double_off("Select Count(Barcode) From TblStock Where " & strQuery & " LIMIT 1")
                    If g_Chk > 0 Then
                        Dim PkSize As Double = GetString_to_Double_off("Select PackSize From TblStock Where " & strQuery & " LIMIT 1")
                        If PkSize > 0 Then
                            SelectPack()
                        Else
                            RadByOne.Focus()
                            BCodeKeyDown("")
                        End If
                    Else
                        MsgBox("Check Barcode,small or capital letter!!")
                    End If
                End If
            Case Keys.F8
                With FrmSaleSdraftCName
                    .ShowDialog()
                    SaveDraft(.txtSearch.Text)
                End With

            Case Keys.F10
                cboSlaeType.SelectedIndex = 0
            Case Keys.F11
                If St_NumSalePrice >= 2 Then cboSlaeType.SelectedIndex = 1
            Case Keys.F12
                If St_NumSalePrice >= 3 Then cboSlaeType.SelectedIndex = 2
            'Case Keys.
            '    If St_NumSalePrice >= 4 Then cboSlaeType.SelectedIndex = 3
            Case Keys.F5
                If chkQty.Checked = False Then
                    chkQty.Checked = True
                Else
                    chkQty.Checked = False
                End If
            Case Keys.F6
                If chkEditPrice.Checked = False Then
                    chkEditPrice.Checked = True
                Else
                    chkEditPrice.Checked = False
                End If
            Case Keys.F4
                If St_itmPackSize = 1 Then RadByOne.Checked = True
            Case Keys.F9
                If St_itmPackSize = 1 Then RadByPack.Checked = True
        End Select

    End Sub
    'Private Sub RadByOne_CheckedChanged(sender As Object, e As EventArgs) Handles RadByOne.CheckedChanged
    Private Sub SelectPack()
        If St_itmPackSize = 1 Then
            If txtBarCode.Text = "" Then
                Exit Sub
            End If
            If RadByPack.Checked = True Then
                BCodeKeyDown("Pack")
            Else
                BCodeKeyDown("")
            End If
        End If
    End Sub

    Private Sub BCodeKeyDown(ByVal pSizeStr As String)
        Dim Q_Sp As Double = 0
        Dim Dis_ As Double = 0
        Dim pkSale As Double = 0
        Dim PkSize As Double = 0
        Dim Sale_Type As String = ""

        Dim strQuery As String = " Barcode = '" & txtBarCode.Text & "' and Store = '" & LoginStore & "'"
        'Dim rows As DataRow() = StockSale_Table.Select(strQuery)
        Dim da As SQLiteDataAdapter
        Dim ds As New DataSet
        da = New SQLiteDataAdapter("Select * From TblStock Where " & strQuery, con_off)
        ds = New DataSet()
        da.Fill(ds, "A")
        If ds.Tables("A").Rows().Count > 0 Then
            With ds.Tables("A").Rows(0)
                '= .Item("Barcode").ToString
                'If rows.Count > 0 Then
                StockCur_Std = .Item("CrStd")
                PkSize = .Item("PackSize")
                Select Case cboSlaeType.Text 'cboSlaeType.SelectedIndex + 1
                    Case "လက်လီ (F10)" 'RadSale1.Checked
                        Sale_Type = "လက်လီ"
                        Q_Sp = .Item("SPrice1")
                        pkSale = .Item("PkSale1")
                        Dis_ = ChangeNumber(.Item("D1").ToString)
                        If StockCur_Std = 1 Then
                            If Std_Currency <> "" Then
                                Q_Sp = .Item("FSPrice1") * Currency_Rate
                                pkSale = .Item("FPkSale1") * Currency_Rate
                            End If
                        End If
                    Case "လက်ကား ၁ (F11)" 'RadSale2.Checked
                        pkSale = .Item("PkSale2")
                        Q_Sp = .Item("SPrice2")
                        Dis_ = ChangeNumber(.Item("D2").ToString)
                        If StockCur_Std = 1 Then
                            If Std_Currency <> "" Then
                                Q_Sp = .Item("FSPrice2") * Currency_Rate
                                pkSale = .Item("FPkSale2") * Currency_Rate
                            End If
                        End If
                        Sale_Type = "လက်ကား ၁"
                    Case "လက်ကား ၂ (F12)" 'RadSale3.Checked
                        pkSale = .Item("PkSale3")
                        Q_Sp = .Item("SPrice3")
                        Dis_ = ChangeNumber(.Item("D3").ToString)
                        If StockCur_Std = 1 Then
                            If Std_Currency <> "" Then
                                Q_Sp = .Item("FSPrice3") * Currency_Rate
                                pkSale = .Item("FPkSale3") * Currency_Rate
                            End If
                        End If
                        Sale_Type = "လက်ကား ၂"
                    Case "လက်ကား ၃" '4 'RadSale4.Checked
                        pkSale = .Item("PkSale4")
                        Q_Sp = .Item("SPrice4")
                        Dis_ = ChangeNumber(.Item("D4").ToString)
                        If StockCur_Std = 1 Then
                            If Std_Currency <> "" Then
                                Q_Sp = .Item("FSPrice4") * Currency_Rate
                                pkSale = .Item("FPkSale4") * Currency_Rate
                            End If
                        End If
                        Sale_Type = "လက်ကား ၃"
                    Case "လက်ဆောင်" '4 'RadSale4.Checked
                        pkSale = 0 '.Item("PkSale4")
                        Q_Sp = 0 ' .Item("SPrice4")
                        Dis_ = 0 ' .Item("D4")
                        Sale_Type = "လက်ဆောင်"
                End Select
            End With
        Else
                MsgBox("Invalid Stock!")
                txtBarCode.Focus()
            Exit Sub
        End If

        txtQty.Text = "1"
        txtItDiscount.Text = Dis_

        If pSizeStr <> "" Then
            txtPackSize.Text = PkSize
            txtPerPrice.Text = pkSale / PkSize
            txtPrice.Text = pkSale
        Else
            txtPackSize.Text = ""
            'txtCalCount.Text = ""
            txtPrice.Text = Q_Sp
            txtPerPrice.Text = ""
        End If
        Select Case True
            Case chkQty.Checked
                txtQty.Focus()
                txtQty.SelectAll()
            Case chkEditPrice.Checked
                txtPrice.Focus()
                txtPrice.SelectAll()
            Case Else
                AddToSell()
        End Select
    End Sub
    Private Sub txtQty_KeyDown(sender As Object, e As KeyEventArgs) Handles txtQty.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                If LoginStore = "" Then
                    MsgBox("Select Store!")
                    Exit Sub
                End If
                If chkEditPrice.Checked = True Then
                    txtPrice.Focus()
                    txtPrice.SelectAll()
                Else
                    AddToSell()
                End If
        End Select
    End Sub
    Private Sub txtPrice_KeyDown(sender As Object, e As KeyEventArgs) Handles txtPrice.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                If LoginStore = "" Then
                    MsgBox("Select Store!")
                    Exit Sub
                End If
                AddToSell()
        End Select
    End Sub
    Private Sub txtPrice_TextChanged(sender As Object, e As EventArgs) Handles txtPrice.TextChanged
        If txtPackSize.Text <> "" Then
            Dim PSize As Double = ChangeNumber(txtPackSize.Text)
            txtPerPrice.Text = ChangeNumber(txtPrice.Text) / PSize
        Else
            txtPerPrice.Text = txtPrice.Text
        End If
    End Sub
    Private Sub AddToSell()
        If txtBarCode.Text <> "" Then
            Dim Q_ As String = "Select (Qty) As Q From TblStock Where Barcode = '" & txtBarCode.Text & "' and Store = '" & LoginStore & "' and CrStd = '" & StockCur_Std & "'" ' Group By Barcode,Store,CrStd"
            Dim ChkQty As Double = GetString_to_Double_off(Q_)

            Dim O_Sp As Double = ChangeNumber(txtPrice.Text)
            Dim Qty As Double = ChangeNumber(txtQty.Text)
            Dim Qt As Double = Qty 'ChangeNumber(txtQty.Text)
            Dim Dis_ As Double = ChangeNumber(txtItDiscount.Text)
            Dim pSize As Double = ChangeNumber(txtPackSize.Text)
            Dim Q_Sp As Double = O_Sp
            If txtPackSize.Text <> "" Then
                Q_Sp = ChangeNumber(txtPerPrice.Text)
                Qt = Qty * pSize
            End If
            If Qt <= 0 Then
                MsgBox("Invalid Qty!")
                txtQty.Focus()
                Exit Sub
            End If
            'If Qt > ChkQty Then
            '    MsgBox("လက်ကျန်၊ " & Qt & " သာရှိသည်။ အရေအတွက် မလုံလောက်ပါ။")
            '    txtQty.Focus()
            '    Exit Sub
            'End If

            Dim Sale_Type As String = "လက်လီ"
            Dim Chk_Sql As String = "Select * From TblStock Where Barcode = '" & txtBarCode.Text & "' and Store = '" & LoginStore & "' and CrStd = '" & StockCur_Std & "'"
            Dim da As SQLiteDataAdapter
            Dim ds As New DataSet
            da = New SQLiteDataAdapter(Chk_Sql, con_off)
            ds = New DataSet()
            da.Fill(ds, "A")
            If ds.Tables("A").Rows().Count > 0 Then
                Select Case cboSlaeType.Text 'cboSlaeType.SelectedIndex + 1
                    Case "လက်ကား ၁ (F11)" '2
                        Sale_Type = "လက်ကား ၁"
                    Case "လက်ကား ၂ (F12)" ' 3
                        Sale_Type = "လက်ကား ၂"
                    Case "လက်ကား ၃" '4
                        Sale_Type = "လက်ကား ၃"
                    Case "လက်ဆောင်" '4
                        Sale_Type = "လက်ဆောင်"
                End Select
                With ds.Tables("A").Rows(0)
                    SaveToDt(Qt, .Item("StockName").ToString, .Item("Barcode").ToString, .Item("Catg").ToString, O_Sp, Sale_Type, .Item("UName").ToString, "0", .Item("CrStd"), Dis_, pSize, Q_Sp)
                    Upd_Del_SDtTable(Qt, .Item("Barcode").ToString, LoginStore, .Item("CrStd"))
                End With
            Else
                MsgBox("Invalid Stock!")
                txtBarCode.Focus()
                Exit Sub
            End If
            'End If

            txtBarCode.Text = ""
            txtQty.Text = "1"
            txtPrice.Text = "0"
            txtItDiscount.Text = "0"

            txtPackSize.Text = ""
            txtPerPrice.Text = ""

            txtBarCode.Focus()
        End If
    End Sub
    Private Sub Upd_Del_SDtTable(ByVal Qt As Double, ByVal BCode As String, ByVal St As String, ByVal CrStd As Integer)
        Dim Upd_SqLite As String = "Update TblStock Set Qty = Qty - '" & Qt & "' Where Barcode = '" & BCode & "' and Store = '" & St & "' and Qty > 0 and CrStd = " & CrStd
        If CreateTBL_Off(Upd_SqLite) = False Then
            MsgBox("Stock Qty Update Error!")
        End If
    End Sub

    Private Sub txtClrs_2()
        UCSaleOut.U.lblSubTotal.Text = "0"
        UCSaleOut.U.txtDiscount.Text = "0"
        tx_Total.Text = "0"
    End Sub

    Private Sub SendDisplay(ByVal Amt As String)
        Try

            If com_init(x_ComPort, x_BuadRate) = True Then
            End If
            Dim PDStr As String
            PDStr = Chr(27) + Chr(81) + Chr(65) + Amt + Chr(13)
            If com_send(PDStr, Len(PDStr)) Then
                PDStr = ""
                com_send(PDStr, Len(PDStr))
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub GetTota()
        Dim Total_ As Double = 0
        Dim Srv_ As Double = 0
        Dim Dis_ As Double = 0
        For i As Integer = 0 To SDgv.Rows.Count - 2
            If SDgv.Rows(i).Cells(7).Value.ToString = "0" Then
                Total_ += SDgv.Rows(i).Cells(6).Value
            Else
                Srv_ += SDgv.Rows(i).Cells(6).Value
            End If
            Dis_ += (SDgv.Rows(i).Cells(6).Value * SDgv.Rows(i).Cells(8).Value) / 100
        Next
        Dim NetTotal_ As Double = (Total_ + Srv_) - Dis_
        tx_Total.Text = Tp2(NetTotal_)
        UCSaleOut.lbl_SubTotal.Text = Tp2(Total_ + Srv_)
        UCSaleOut.lbl_Discount.Text = Dis_
        SendDisplay("$" & NetTotal_)
    End Sub

    Private Sub AddToVrDGV()
        For j = 0 To SDgv.RowCount - 2
            With SDgv.Rows(j)
                Prt_Vr_DGV_2.Rows.Add()
                Prt_Vr_DGV_2.Rows(j).Cells(0).Value = .Cells(0).Value
                Prt_Vr_DGV_2.Rows(j).Cells(1).Value = .Cells(2).Value
                Prt_Vr_DGV_2.Rows(j).Cells(2).Value = .Cells(3).Value & " " & .Cells(4).Value.ToString
                Prt_Vr_DGV_2.Rows(j).Cells(3).Value = Tp2(.Cells(5).Value)
                Prt_Vr_DGV_2.Rows(j).Cells(4).Value = Tp2(.Cells(6).Value)
            End With
        Next
    End Sub
    Public Sub SaveToPurchase(ByVal Prt As Boolean)
        If dt_Src.Rows.Count = 0 Then
            MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
            Exit Sub
        End If
        'Dim BStr As String = ""
        'Dim QStr As String = ""
        'Dim SStr As String = ""
        'For i As Integer = 0 To dt_Src.Rows.Count - 1
        '    With dt_Src.Rows(i)
        '        If .Item("BCode").ToString <> "" Then
        '            If i < dt_Src.Rows.Count - 1 Then
        '                BStr = BStr & .Item("BCode").ToString & "|"
        '                QStr = QStr & .Item("Qty").ToString & "|"
        '                SStr = SStr & LoginStore & "|" ' .Item("Store").ToString & "|"
        '            Else
        '                BStr = BStr & .Item("BCode").ToString
        '                QStr = QStr & .Item("Qty").ToString
        '                SStr = SStr & LoginStore '.Item("Store").ToString
        '            End If
        '        End If
        '    End With
        'Next

        'Dim Str As String = GetID_to_String("SELECT  dbo.chk_sale_qty4(N'" & BStr & "', '" & QStr & "', N'" & SStr & "','" & RegKey & "', '|') AS Result")
        'If Str <> "" Then
        '    MsgBox("အရေအတွက် မလုံလောက်ပါ ပစ္စည်းအမည်၊ " & Str)
        '    Exit Sub
        'End If

        Dim PayAmt_ As Double = 0 'ChangeNumber(tx_Cash.Text)
        Dim TotalAmt As Double = ChangeNumber(tx_Total.Text)
        Dim RemainAmt As Double = 0 'ChangeNumber(tx_Reamin.Text)
        'Dim CrdCheck As Integer = ChangeNumber(tx_CID.Text)
        Dim InAmt As Double = 0

        InAmt = TotalAmt

        Dim S_Total As Double = ChangeNumber(UCSaleOut.lbl_SubTotal.Text)
        Dim D_Amt As Double = ChangeNumber(UCSaleOut.lbl_Discount.Text)
        Dim T_Amt As Double = 0 'ChangeNumber(tx_Tax.Text)
        Dim Srv_Amt As Double = 0 ' ChangeNumber(tx_SrvTotal.Text)
        'Dim Prv_Amt As Double = ChangeNumber(tx_PrvReamin.Text)
        'Dim TotalRemain As Double = ChangeNumber(tx_TotalReamin.Text)
        Dim Lbl_P() As String
        ReDim Lbl_P(8)
        Lbl_P(0) = "Sub Total" ' lblSubTotal.Text
        Lbl_P(1) = "Discount" ' lblDisc.Text
        Lbl_P(2) = "" ' lblTax.Text
        Lbl_P(3) = "" ' lblServices.Text
        Lbl_P(4) = "Total" ' lblTotal.Text
        Lbl_P(5) = "Cash" 'lblCash.Text
        Lbl_P(6) = "" 'lblRem.Text
        Lbl_P(7) = ""
        Lbl_P(8) = ""

        Dim Lbl_Dta() As String
        ReDim Lbl_Dta(8)
        Lbl_Dta(0) = Tp2(S_Total)
        Lbl_Dta(1) = Tp2(D_Amt)
        Lbl_Dta(2) = Tp2(T_Amt)
        Lbl_Dta(3) = Tp2(Srv_Amt)
        Lbl_Dta(4) = Tp2(TotalAmt)
        Lbl_Dta(5) = Tp2(PayAmt_)
        Lbl_Dta(6) = Tp2(RemainAmt)
        Lbl_Dta(7) = "" 'Tp2(Prv_Amt)
        Lbl_Dta(8) = "" 'Tp2(TotalRemain)

        Dim V_lbl() As String
        ReDim V_lbl(8)
        V_lbl(0) = "" 'Cbo_Cust.Text
        V_lbl(1) = "" ' lbl_Caddress.Text 'Address
        V_lbl(2) = "" ' lbl_CPh.Text 'Ph No.
        V_lbl(3) = "" 'GetVrNo() ' tx_VrNo.Text
        V_lbl(4) = LoginDate & ": " & TimeOfDay()
        V_lbl(5) = LoginCounter ' tx_Cashier.Text
        V_lbl(6) = "" 'Tp(ChangeNumber(txtTotalQty.Text))
        V_lbl(7) = "0"
        V_lbl(8) = ""
        SaveSale(Lbl_P, Lbl_Dta, V_lbl, 0, InAmt, Prt, x_CrPrintPreview, 0)
    End Sub

    Public Sub SaveDraft(ByVal CName As String)
        If dt_Src.Rows.Count = 0 Then
            MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
            Exit Sub
        End If
        'StockName,Qty,BCode,Catg,Discount,Price,Store,SaleType,UName,Services
        ''TblSSaveDraft StockName,Qty,BCode,Catg,Discount,Price,Store,SaleType,UName,Services,IDate,rKey
        Dim VID As String = LoginUser & ".Drf." & Now.Year & Now.Day & Now.Minute & Now.Second
        Dim M_ As String = ""
        For i As Integer = 0 To dt_Src.Rows.Count - 1
            With dt_Src.Rows(i)
                M_ = M_ & "INSERT INTO TblSSaveDraft (IDate,VrNo,StockName,Qty,BCode,Catg,Discount,Price,Store,SaleType,UName,Services,Time,CID,CrStd,pSize,DpyQty,Total,DpyPrice,CName) values ('"
                M_ = M_ & LoginDate & "','" & VID & "','" & .Item("StockName").ToString & "','" & .Item("Qty") & "','" & .Item("BCode").ToString & "','"
                M_ = M_ & .Item("Catg") & "','" & .Item("Discount") & "','" & .Item("Price") & "','" & .Item("Store").ToString & "','" & .Item("SaleType").ToString & "','"
                M_ = M_ & .Item("UName").ToString & "','" & .Item("Services").ToString & "','" & CStr(TimeOfDay()) & "','0','" & .Item("CrStd") & "','"
                M_ = M_ & .Item("pSize") & "','" & .Item("DpyQty") & "','" & .Item("Total") & "','" & .Item("DpyPrice") & "','" & CName & "');"
            End With
        Next
        If M_ <> "" Then
            If CreateTBL_Off(M_) = True Then
                MsgBox("Save Draft Complete!")
                SDgv.Rows.Clear()
                dt_Src.Rows.Clear()
                txtClrs_2()
            End If
        End If
    End Sub
    Public Sub UsgDmg(ByVal Std As Integer, ByVal Rmk As String, ByVal Msg As String)
        Dim M_ As String = ""
        Dim Sqlite_Qry As String = ""
        For i As Integer = 0 To dt_Src.Rows.Count - 1
            With dt_Src.Rows(i)
                If .Item("BCode").ToString <> "" Then
                    Dim Get_PPrice() As String
                    Get_PPrice = GetPPrice(.Item("BCode").ToString, .Item("Qty"))
                    'TblUsgDmg AID,IDate,Barcode,StockName,Catg,Qty,SPrice,Store,rKey,PPrice,UName,Remark,U_Std
                    M_ = M_ & "INSERT INTO TblUsgDmg (IDate,Barcode,StockName,Catg,Qty,SPrice,Store,PPrice,UName,Remark,U_Std,rKey) values ('"
                    M_ = M_ & LoginDate & "',N'" & .Item("BCode").ToString & "',N'" & .Item("StockName").ToString & "',N'" & .Item("Catg").ToString & "','" & .Item("Qty") & "','" & .Item("Price")
                    M_ = M_ & "',N'" & .Item("Store").ToString & "','" & Get_PPrice(0) & "',N'" & .Item("UName").ToString & "',N'" & Rmk & "','" & Std & "','" & RegKey & "');"
                    Dim UpdSqlite() As String
                    UpdSqlite = UpdStock(.Item("BCode").ToString, .Item("Store").ToString, .Item("Qty"), .Item("CrStd"))
                    M_ = M_ & UpdSqlite(0)
                    Sqlite_Qry = Sqlite_Qry & UpdSqlite(1)
                    M_ = M_ & Get_PPrice(1)
                End If
            End With
        Next
        If M_ <> "" Then
            If CreateTBL(M_) = True Then
                If Sqlite_Qry <> "" Then CreateTBL_Off(Sqlite_Qry)
                MsgBox(Msg)
                SDgv.Rows.Clear()
                dt_Src.Rows.Clear()
                txtClrs_2()
                txtBarCode.Focus()
            End If
        End If
    End Sub
    Public Sub StoreTransfer(ByVal FrmStore As String, ByVal ToStore As String, ByVal Rmk As String)
        Dim M_ As String = ""
        Dim Sqlite_Qry As String = ""
        For i As Integer = 0 To dt_Src.Rows.Count - 1
            With dt_Src.Rows(i)
                If .Item("BCode").ToString <> "" Then
                    'Dim Get_PPrice() As String
                    'Get_PPrice = GetPPrice(.Item("StockName").ToString, .Item("Qty"))
                    'TblStockTranfer AID,IDate,Barcode,StockName,Catg,Qty,UName,Remark,FrmStore,ToStore,rKey
                    M_ = M_ & "INSERT INTO TblStockTranfer (IDate,Barcode,StockName,Catg,Qty,UName,Remark,FrmStore,ToStore,rKey) values ('"
                    M_ = M_ & LoginDate & "',N'" & .Item("BCode").ToString & "',N'" & .Item("StockName").ToString & "',N'" & .Item("Catg").ToString & "','" & .Item("Qty") & "',N'" & .Item("UName").ToString
                    M_ = M_ & "',N'" & Rmk & "',N'" & FrmStore & "',N'" & ToStore & "','" & RegKey & "');"
                    Dim Upd_SqLite() As String
                    Upd_SqLite = UpdStock(.Item("BCode").ToString, .Item("Store").ToString, .Item("Qty"), .Item("CrStd"))
                    M_ = M_ & Upd_SqLite(0)
                    Sqlite_Qry = Sqlite_Qry & Upd_SqLite(1)
                    '#############

                    Dim StQry As String = "INSERT INTO TblStock (Barcode,StockName,Catg,Qty,SPrice1,SPrice2,SPrice3,SPrice4,DSP1,DSP2,DSP3,DSP4,Reorder,Store,UName,FSPrice1,FSPrice2,FSPrice3,FSPrice4,CrStd,rKey,"
                    StQry = StQry & "PkSale1,PkSale2,PkSale3,PkSale4,FPkSale1,FPkSale2,FPkSale3,FPkSale4,PackSize) "
                    StQry = StQry & "Select Top(1) Barcode,StockName,Catg,'" & .Item("Qty") & "' as Qty,SPrice1,SPrice2,SPrice3,SPrice4,DSP1,DSP2,DSP3,DSP4,Reorder,N'" & ToStore & "' as Store,UName,FSPrice1,FSPrice2,FSPrice3,FSPrice4,CrStd,rKey,"
                    StQry = StQry & "PkSale1,PkSale2,PkSale3,PkSale4,FPkSale1,FPkSale2,FPkSale3,FPkSale4,PackSize  From TblStock "
                    StQry = StQry & "Where Barcode = N'" & .Item("BCode").ToString & "' and Store = N'" & FrmStore & "' and rKey = '" & RegKey & "'"

                    Dim StUpd As String = "Update TblStock set Qty= Qty + '" & .Item("Qty") & "' Where Barcode = N'" & .Item("BCode").ToString & "' and rKey = '" & RegKey & "' and Store = N'" & ToStore & "';"
                    M_ = M_ & "IF NOT EXISTS (SELECT Top(1) StockName FROM TblStock"
                    M_ = M_ & " WHERE Barcode = N'" & .Item("BCode").ToString & "' AND rKey= '" & RegKey & "' and Store = N'" & ToStore & "') BEGIN "
                    M_ = M_ & StQry & "  End ELSE "
                    M_ = M_ & StUpd

                    Sqlite_Qry = Sqlite_Qry & "IF NOT EXISTS (SELECT  StockName FROM TblStock"
                    Sqlite_Qry = Sqlite_Qry & " WHERE Barcode = '" & .Item("BCode").ToString & "' AND rKey= '" & RegKey & "' and Store = '" & ToStore & "' LIMIT 1) BEGIN "
                    Sqlite_Qry = Sqlite_Qry & StQry & "  End ELSE "
                    Sqlite_Qry = Sqlite_Qry & "Update TblStock set Qty= Qty + '" & .Item("Qty") & "' Where Barcode = '" & .Item("BCode").ToString & "' and rKey = '" & RegKey & "' and Store = '" & ToStore & "';"

                End If
            End With
        Next
        If M_ <> "" Then
            If CreateTBL(M_) = True Then
                If Sqlite_Qry <> "" Then CreateTBL_Off(Sqlite_Qry)
                MsgBox("ကုန်ပစ္စည်း ဆိုင် / ဂိုထောင်ပြောင်းပြီးဖြစ်ပါသည်။")
                SDgv.Rows.Clear()
                dt_Src.Rows.Clear()
                'txtClrs_1()
                txtClrs_2()
                txtBarCode.Focus()
            End If
        End If
    End Sub
    Public Sub CallSaveDraft(ByVal val As String, ByVal CName As String)
        dt_Src.Rows.Clear()
        Dim da As SQLiteDataAdapter
        Dim ds As New DataSet
        da = New SQLiteDataAdapter("SELECT * FROM TblSSaveDraft As S Where VrNo = '" & val & "'", con_off)
        da.Fill(ds, "E")
        If ds.Tables("E").Rows().Count > 0 Then
            For j As Integer = 0 To ds.Tables("E").Rows().Count - 1
                With ds.Tables("E").Rows(j)
                    dt_Src.Rows.Add(New Object() {dt_Src.Rows.Count + 1, .Item("StockName").ToString, .Item("Qty"),
                              .Item("BCode").ToString, .Item("Catg").ToString, .Item("Discount"), .Item("Price"), .Item("Store").ToString, .Item("SaleType").ToString, .Item("UName").ToString,
                              .Item("Services").ToString, .Item("CrStd"), .Item("pSize"), .Item("DpyQty"), .Item("Total"), .Item("DpyPrice")})
                End With
            Next
            CreateTBL_Off("Delete From TblSSaveDraft Where VrNo = '" & val & "'")
            AddingToDgv()
            txtClrs_2()
            GetTota()
            MsgBox("Draft Call Complete")
        End If
    End Sub
    Private Sub AddingToDgv()
        SDgv.Rows.Clear()
        For j As Integer = 0 To dt_Src.Rows.Count - 1
            SDgv.Rows.Add()
            With SDgv.Rows(j)
                .Cells(0).Value = j + 1
                .Cells(1).Value = dt_Src.Rows(j).Item("BCode")
                .Cells(2).Value = dt_Src.Rows(j).Item("StockName")
                .Cells(3).Value = dt_Src.Rows(j).Item("DpyQty")
                .Cells(4).Value = dt_Src.Rows(j).Item("UName")
                .Cells(5).Value = dt_Src.Rows(j).Item("DpyPrice")
                .Cells(6).Value = dt_Src.Rows(j).Item("Total")
                .Cells(7).Value = dt_Src.Rows(j).Item("Services")
                .Cells(8).Value = dt_Src.Rows(j).Item("Discount")
                .Cells(9).Value = dt_Src.Rows(j).Item("Qty")
                .Cells(10).Value = dt_Src.Rows(j).Item("Price")
                .Cells(0).ReadOnly = True
                .Cells(1).ReadOnly = True
                .Cells(2).ReadOnly = True
                .Cells(3).ReadOnly = False
                .Cells(4).ReadOnly = True
                .Cells(5).ReadOnly = True
                .Cells(6).ReadOnly = True
                .Cells(7).ReadOnly = True
                .Cells(8).ReadOnly = True
                .Cells(9).ReadOnly = True
                .Cells(10).ReadOnly = True
            End With
        Next
        'IniDgv()
        SDgv.Rows(dt_Src.Rows.Count).Cells(0).ReadOnly = True
        SDgv.Rows(dt_Src.Rows.Count).Cells(1).ReadOnly = True
        SDgv.Rows(dt_Src.Rows.Count).Cells(2).ReadOnly = True
        SDgv.Rows(dt_Src.Rows.Count).Cells(3).ReadOnly = True
        SDgv.Rows(dt_Src.Rows.Count).Cells(4).ReadOnly = True
        SDgv.Rows(dt_Src.Rows.Count).Cells(5).ReadOnly = True
        SDgv.Rows(dt_Src.Rows.Count).Cells(6).ReadOnly = True
        SDgv.Rows(dt_Src.Rows.Count).Cells(3).Style.BackColor = Color.FromArgb(218, 218, 218)
        GetTota()
    End Sub

    Private Function QtyToPack(ByVal Qt As Double, ByVal pxSize As Double) As String
        Dim Pk As String = GetOnlyInt(Qt / pxSize)
        Dim Oth As String = Qt Mod pxSize
        Return Pk & " x " & CStr(pxSize) & " + " & Oth
    End Function
    Public Function GetVrNo(ByVal i_Std As Integer)
        If i_Std = 3 Then
            Return 0
        End If
        Dim CaNo As String = ""
        If LoginUser.Count > 1 Then
            CaNo = LoginUser.Substring(0, 2)
        Else
            CaNo = LoginUser
        End If
        Dim AcNo As String = ""
        If RegAcNo.Count > 1 Then
            AcNo = RegAcNo.Substring(0, 3)
        Else
            AcNo = RegAcNo
        End If
        Dim StVr As Integer
        Dim Pre_ As String = ""
        If i_Std = 1 Then
            StVr = GetString_to_ID("Select Top(1) StartNum  From  TblStore  Where rKey = '" & RegKey & "' and Store = N'" & LoginStore & "'") + 1
        Else
            StVr = GetString_to_ID_off("Select StartNum  From  TblStore  Where  Store = '" & LoginStore & "' LIMIT 1") + 1
            Pre_ = "off."
        End If
        Return Pre_ & LoginStVrNo & "." & AcNo & "." & CaNo & "." & StVr
    End Function
    Public Sub SaveSale(ByVal P_lbl() As String, ByVal P_Dta() As String, ByVal P_Vr() As String, ByVal CrdPurchase As Integer, ByVal InAmt_ As Double, ByVal Prt As Boolean, ByVal PrtPrv As Boolean, ByVal CDis_ As Double)
        Prt_Vr_DGV_2.Rows.Clear()
        Prt_Vr_DGV.Rows.Clear()

        Dim SaleType As Integer = 1
        If IsConnectedToInternet() = False Then
            Dim result As DialogResult = MessageBox.Show("Internet မရပါ, Offline Sale အတွက် (Yes), Internet ရသည်အထိစောင့်မည် (No) ကိုနိပ်ပါ", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            Select Case result
                Case DialogResult.Yes
                    SaleType = 2
                Case DialogResult.No
                    SaleType = 3
            End Select
        End If

        P_Vr(3) = GetVrNo(SaleType)

        If Prt = True Then
            AddToVrDGV()
            Global_Print(P_lbl, P_Dta, P_Vr, 1, PrtPrv, x_PrinterName, x_CrPrintVrSize, P_Vr(0))
        End If
        Dim D_Per As Double = 0
        Dim T_Per As Double = 0
        Dim SubT As Double = ChangeNumber(P_Dta(0)) 'UCSaleOut.lbl_SubTotal.Text)
        Dim Di As Double = ChangeNumber(P_Dta(1)) 'UCSaleOut.lbl_Discount.Text)
        'Dim TaxAmt As Double = ChangeNumber(tx_Tax.Text)
        If SubT > 0 Then
            D_Per = (Di * 100) / SubT
            'T_Per = (TaxAmt * 100) / SubT
        End If

        Dim SrvStd As Boolean = False
        'AID,Store,StoreStd,StoreDate,StartVrNo,StartNum from TblStore
        'Dim VAID As String = GetString_to_ID("Select Top(1) StartNum  from TblStore  Where rKey = '" & RegKey & "' and Store = N'" & LoginStore & "'") + 1

        Dim Online_Sale As String = ""
        Dim Offline_Sale As String = ""
        Dim Offline_Sale2 As String = ""
        Dim Sqlite_Qry As String = ""
        For i As Integer = 0 To dt_Src.Rows.Count - 1
            With dt_Src.Rows(i)
                Dim M_ As String = ""

                M_ = M_ & "INSERT INTO TblRePrint (Description,Qty,Price,Amount,VrNo,DTime,CName,CAddress,CPh,STotal,Discount,Tax,Services,Total,Cash,Reamin,PrvAmt"
                M_ = M_ & ",L_STotal,L_Discount,L_Tax,L_Services,L_Total,L_Cash,L_Reamin,L_PrvAmt,Cashier,L_TRemAmt,TRemAmt,rKey) values ('"
                M_ = M_ & .Item("StockName").ToString & "',N'" & .Item("DpyQty").ToString & " " & .Item("UName").ToString & "',N'" & .Item("DpyPrice").ToString & "',N'"
                M_ = M_ & .Item("Total") & "',N'" & P_Vr(3) & "',N'" & P_Vr(4) & "',N'" & P_Vr(0) & "',N'" & P_Vr(1) & "',N'" & P_Vr(2) & "',N'"
                M_ = M_ & P_Dta(0) & "',N'" & P_Dta(1) & "',N'" & P_Dta(2) & "',N'" & P_Dta(3) & "',N'" & P_Dta(4) & "',N'" & P_Dta(5) & "',N'" & P_Dta(6) & "',N'" & P_Dta(7) & "',N'"
                M_ = M_ & P_lbl(0) & "',N'" & P_lbl(1) & "',N'" & P_lbl(2) & "',N'" & P_lbl(3) & "',N'" & P_lbl(4) & "',N'" & P_lbl(5) & "',N'" & P_lbl(6) & "',N'" & P_lbl(7) & "',N'" & P_Vr(5) & "',N'" & P_lbl(8) & "',N'" & P_Dta(8) & "','" & RegKey & "');"

                Dim Get_PPrice() As String
                If SaleType = 1 Then
                    Get_PPrice = GetPPrice(.Item("BCode").ToString, .Item("Qty"))
                Else
                    Get_PPrice = GetPPrice_off(.Item("BCode").ToString, .Item("Qty"))
                End If

                Dim DRate As Double = ((.Item("Price") * D_Per) / 100)
                Dim TxRate As Double = ((.Item("Price") * T_Per) / 100)

                M_ = M_ & "INSERT INTO TblSale (IDate,VNo,Barcode,StockName,Catg,Qty,Price,Store,CID,Discount,SaleType,PPrice,Tax,UName,RQty,RQtyRcd,RDateRcd,rKey) values ('"
                M_ = M_ & LoginDate & "',N'" & P_Vr(3) & "',N'" & .Item("BCode").ToString & "',N'" & .Item("StockName").ToString & "',N'" & .Item("Catg").ToString & "','" & .Item("Qty") & "','" & .Item("Price")
                M_ = M_ & "',N'" & .Item("Store").ToString & "','" & CrdPurchase & "','" & DRate & "',N'" & .Item("SaleType").ToString & "','" & Get_PPrice(0) & "','"
                M_ = M_ & TxRate & "',N'" & .Item("UName").ToString & "','0','','','" & RegKey & "');"

                If .Item("Services").ToString = "1" Then
                    M_ = M_ & "IF NOT EXISTS (SELECT Top(1) SName FROM TblServices"
                    M_ = M_ & " WHERE SName = N'" & .Item("StockName").ToString & "' AND rKey= '" & RegKey & "') BEGIN INSERT INTO TblServices (SName,Price,UName,rKey) values (N'"
                    M_ = M_ & .Item("StockName").ToString & "','" & .Item("Price") & "',N'" & .Item("UName").ToString & "','" & RegKey & "') End;"

                    'ToSave SQLite
                    Sqlite_Qry = Sqlite_Qry & "INSERT INTO TTblServices (SName,Price,UName) SELECT '"
                    Sqlite_Qry = Sqlite_Qry & .Item("StockName").ToString & "','" & .Item("Price").ToString & "','" & .Item("UName").ToString & "'  FROM TblStock WHERE NOT EXISTS "
                    Sqlite_Qry = Sqlite_Qry & "(SELECT SName FROM TblStock  WHERE SName = '" & .Item("StockName").ToString & "'  LIMIT 1) LIMIT 1;"
                    'End Save
                    SrvStd = True
                End If

                Dim Upd_Stock() As String
                Upd_Stock = UpdStock(.Item("BCode").ToString, .Item("Store").ToString, .Item("Qty"), .Item("CrStd"))
                'M_ = M_ & Get_PPrice(1)

                Online_Sale = Online_Sale & M_ & Upd_Stock(0) & Get_PPrice(1)
                Offline_Sale = Offline_Sale & M_
                Offline_Sale2 = Offline_Sale2 & Upd_Stock(2) & "§" & .Item("Qty").ToString & "§" & .Item("BCode").ToString & "£"
                'M_ = M_ & Upd_Stock(0)
                Sqlite_Qry = Sqlite_Qry & Upd_Stock(1)
                If SaleType = 2 Then Sqlite_Qry = Sqlite_Qry & Get_PPrice(1)
            End With
        Next

        Dim Abt As String = "ကုန်ရောင်းမှ ရငွေ"
        'TblBalance AID,IDate,VNo,InAmt,OutAmt,InAmtC,OutAmtC,DisAmt,DisAmtC,CSAID,Abt,Remark,CrAID,CrRate,rKey
        Dim O_ As String = "INSERT INTO TblBalance (IDate,VNo,InAmt,OutAmt,InAmtC,OutAmtC,DisAmt,DisAmtC,SAID,CAID,Abt,Remark,CrAID,CrRate,Edit_Std,InOutType,Store,rKey) values ('"
        O_ = O_ & LoginDate & "',N'" & P_Vr(3) & "','" & InAmt_ & "','0','0','" & CDis_ & "','0','0','0','" & CrdPurchase & "',N'" & Abt & "','','0','0','1','2',N'" & LoginStore & "','" & RegKey & "');"
        O_ = O_ & "Update TblStore Set StartNum = StartNum + '1' where rKey = '" & RegKey & "' and Store = N'" & LoginStore & "';"

        Online_Sale = Online_Sale & O_
        Offline_Sale = Offline_Sale & O_

        Dim CompleteStd As Boolean = False
        Select Case SaleType
            Case 1
                CompleteStd = CreateTBL(Online_Sale)
            Case 2
                Dim SqLiteSave As String = "INSERT INTO TblOffSale (IDate,SvData,SvData2) values ('" & Today.Date & "',""" & Offline_Sale & """,""" & Offline_Sale2 & """)"
                CompleteStd = CreateTBL_Off(SqLiteSave)
            Case 3
                Exit Sub
        End Select

        If CompleteStd = True Then
            If Sqlite_Qry <> "" Then CreateTBL_Off(Sqlite_Qry)
            'If St_InSale = 1 Then
            '    Dim MaxAID As String = "(Select Top(1) Max(AID) From TblBalance  Where  rKey = '" & RegKey & "')"
            '    Dim CetAID As String = "(Select Top(1) AID From TblCounter Where Counter = N'" & LoginCounter & "' and rKey = '" & RegKey & "')"
            '    Dim BlStr As String = "INSERT INTO TblCounterInOut (IDate,CtrAID,InAmt,OutAmt,Abt,Remark,Usr,blAID,rKey) values ('"
            '    BlStr = BlStr & LoginDate & "'," & CetAID & ",'" & InAmt_ & "','0',N'အရောင်း၊" & P_Vr(3) & "',N'ဖေါက်သည်၊ " & P_Vr(0) & "',N'" & LoginUser & "'," & MaxAID & ",'" & RegKey & "');"
            '    CreateTBL(BlStr)
            'End If

            MsgBox("Sale Complete!")
            SDgv.Rows.Clear()
            dt_Src.Rows.Clear()

            If CrdPurchase <> 0 And SaleType = 1 Then
                Get_Customer()
                AllLoadCust()
            End If

            txtClrs_2()
            txtPrice.Text = "0"
            txtQty.Text = "1"
            txtItDiscount.Text = "0"
            If SrvStd = True Then
                'Get_Services()
                LoadSrvName()
            End If
            txtBarCode.Focus()

            If SaleType = 1 Then
                If ChkLoginUserStd() = False Then
                    MsgBox(LoginUser & " သည် အခြား computer တွင်အသုံးပြုနေသည်။")
                    End
                End If
            End If
        End If
    End Sub

    Private Function GetPPrice(ByVal SName As String, ByVal Qty As Double) As Array
        'TblPurchasePrice AID, SName, Qty, Price, Store, rKey
        Dim RtnLst() As String
        ReDim RtnLst(1)
        Dim Rtn As String = ""
        Dim RtnPrice As Double = 0
        Dim LoopCount As Integer = 0
        Dim OQty As Double = Qty
        Dim da1 As SqlDataAdapter
        Dim ds1 As New DataSet
        Dim Sq_ As String = "Select Qty,AID,Price from TblPurchasePrice Where SName = N'" & SName & "' and rKey = '" & RegKey & "' and Qty > 0 Order By AID ASC"
        da1 = New SqlDataAdapter(Sq_, conn) ' and Store = N'" & St & "'
        da1.Fill(ds1, "F")
        If ds1.Tables("F").Rows().Count > 0 Then
            For i As Integer = 0 To ds1.Tables("F").Rows.Count - 1
                If OQty > 0 Then
                    If ds1.Tables("F").Rows(i).Item("Qty") >= OQty Then
                        RtnPrice += ds1.Tables("F").Rows(i).Item("Price")
                        LoopCount += 1
                        If ds1.Tables("F").Rows(i).Item("Qty") = OQty Then Rtn = Rtn & "Delete From TblPurchasePrice  WHERE AID = '" & ds1.Tables("F").Rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
                        If ds1.Tables("F").Rows(i).Item("Qty") > OQty Then Rtn = Rtn & "UPDATE TblPurchasePrice SET Qty = Qty - '" & OQty & "' WHERE AID = '" & ds1.Tables("F").Rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
                        RtnLst(0) = RtnPrice / LoopCount
                        RtnLst(1) = Rtn
                        Return RtnLst
                    Else
                        RtnPrice += ds1.Tables("F").Rows(i).Item("Price")
                        LoopCount += 1
                        OQty = OQty - ds1.Tables("F").Rows(i).Item("Qty")
                        Rtn = Rtn & "Delete From TblPurchasePrice  WHERE AID = '" & ds1.Tables("F").Rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
                    End If
                Else
                    Return RtnLst
                End If
            Next
        End If
        RtnLst(0) = 0
        RtnLst(1) = ""
        Return RtnLst
    End Function
    Private Function GetPPrice_off(ByVal SName As String, ByVal Qty As Double) As Array
        'TblPurchasePrice AID, SName, Qty, Price, Store, rKey
        Dim RtnLst() As String
        ReDim RtnLst(1)
        Dim Rtn As String = ""
        Dim RtnPrice As Double = 0
        Dim LoopCount As Integer = 0
        Dim OQty As Double = Qty
        Dim da1 As SQLiteDataAdapter
        Dim ds1 As New DataSet
        Dim Sq_ As String = "Select Qty,AID,Price from TblPurchasePrice Where SName = '" & SName & "' and Qty > 0 Order By AID ASC"
        da1 = New SQLiteDataAdapter(Sq_, con_off) ' and Store = N'" & St & "'
        da1.Fill(ds1, "F")
        If ds1.Tables("F").Rows().Count > 0 Then
            For i As Integer = 0 To ds1.Tables("F").Rows.Count - 1
                If OQty > 0 Then
                    If ds1.Tables("F").Rows(i).Item("Qty") >= OQty Then
                        RtnPrice += ds1.Tables("F").Rows(i).Item("Price")
                        LoopCount += 1
                        If ds1.Tables("F").Rows(i).Item("Qty") = OQty Then Rtn = Rtn & "Delete From TblPurchasePrice  WHERE AID = '" & ds1.Tables("F").Rows(i).Item("AID") & "';"
                        If ds1.Tables("F").Rows(i).Item("Qty") > OQty Then Rtn = Rtn & "UPDATE TblPurchasePrice SET Qty = Qty - '" & OQty & "' WHERE AID = '" & ds1.Tables("F").Rows(i).Item("AID") & "';"
                        RtnLst(0) = RtnPrice / LoopCount
                        RtnLst(1) = Rtn
                        Return RtnLst
                    Else
                        RtnPrice += ds1.Tables("F").Rows(i).Item("Price")
                        LoopCount += 1
                        OQty = OQty - ds1.Tables("F").Rows(i).Item("Qty")
                        Rtn = Rtn & "Delete From TblPurchasePrice  WHERE AID = '" & ds1.Tables("F").Rows(i).Item("AID") & "';"
                    End If
                Else
                    Return RtnLst
                End If
            Next
        End If
        RtnLst(0) = 0
        RtnLst(1) = ""
        Return RtnLst
    End Function
    Private Function UpdStock(ByVal BCode As String, ByVal St As String, ByVal Qty As Double, ByVal CrStd As Integer) As Array
        '   TblStock AID, Barcode, StockName, Catg, Qty, SPrice1, SPrice2, Reorder, Store, rKey
        Dim Rtn As String = ""
        Dim Rtn_sql As String = ""
        Dim RtnLst() As String
        ReDim RtnLst(2)
        Dim OQty As Double = Qty
        Dim da1 As SqlDataAdapter
        Dim ds1 As New DataSet
        Dim Sq_ As String = "Select Qty,AID from TblStock Where Barcode = N'" & BCode & "' and Store = N'" & St & "' and rKey = '" & RegKey & "' and CrStd = '" & CrStd & "' and Qty > 0 Order By AID ASC"
        da1 = New SqlDataAdapter(Sq_, conn)
        da1.Fill(ds1, "F")
        If ds1.Tables("F").Rows().Count > 0 Then
            For i As Integer = 0 To ds1.Tables("F").Rows.Count - 1
                If OQty > 0 Then
                    If ds1.Tables("F").Rows(i).Item("Qty") >= OQty Then
                        Rtn = Rtn & "UPDATE TblStock SET Qty=Qty - '" & OQty & "' WHERE AID = '" & ds1.Tables("F").Rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
                        Rtn_sql = Rtn_sql & "UPDATE TblStock SET Qty=Qty - '" & OQty & "' WHERE AID = '" & ds1.Tables("F").Rows(i).Item("AID") & "';"
                        RtnLst(0) = Rtn
                        RtnLst(1) = Rtn_sql
                        RtnLst(2) = Sq_
                        Return RtnLst
                    Else
                        OQty = OQty - ds1.Tables("F").Rows(i).Item("Qty")
                        Rtn = Rtn & "UPDATE TblStock SET Qty= '0' WHERE AID = '" & ds1.Tables("F").Rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
                        Rtn_sql = Rtn_sql & "UPDATE TblStock SET Qty= '0' WHERE AID = '" & ds1.Tables("F").Rows(i).Item("AID") & "';"
                    End If
                Else
                    RtnLst(0) = Rtn
                    RtnLst(1) = Rtn_sql
                    RtnLst(2) = Sq_
                    Return RtnLst
                    'Return Rtn
                End If
            Next
        End If
        RtnLst(0) = ""
        RtnLst(1) = ""
        RtnLst(2) = ""
        Return RtnLst
        'Return Rtn
    End Function

    Public Sub SetServices(ByVal Qty As Double, ByVal SvName As String, ByVal Sprice As Double, ByVal Uit As String) ', ByVal Store_ As String)
        Dim Sale_Type As String = "လက်လီ"
        Select Case cboSlaeType.Text 'cboSlaeType.SelectedIndex
            Case "လက်ကား ၁ (F11)" '1 'RadSale2.Checked
                Sale_Type = "လက်ကား ၁"
            Case "လက်ကား ၂ (F12)" ' 2 'RadSale3.Checked
                Sale_Type = "လက်ကား ၂"
            Case "လက်ကား ၃" ' 3'RadSale4.Checked
                Sale_Type = "လက်ကား ၃"
            Case "လက်ဆောင်" ' 3'RadSale4.Checked
                Sale_Type = "လက်ဆောင်"
        End Select
        SaveToDt(Qty, SvName, "", "Services", Sprice, Sale_Type, Uit, "1", 0, 0, 0, Sprice)
        txtBarCode.Text = ""
        txtQty.Text = "1"
        txtItDiscount.Text = "0"
        txtBarCode.Focus()
    End Sub
    Private Sub txtBarCode_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtBarCode.TextChanged
        If txtBarCode.Text <> "" Then
            Panel3.Visible = True
            Find_List("Barcode like '%" & txtBarCode.Text & "%' and Store = '" & LoginStore & "'")
        Else
            Panel3.Visible = False
        End If
    End Sub
    Private Sub Find_List(ByVal v1 As String)
        Try
            DataGridView2.Rows.Clear()
            'Dim j As Integer = 0
            Dim da As SQLiteDataAdapter
            Dim ds As New DataSet
            da = New SQLiteDataAdapter("Select * From TblStock Where " & v1, con_off)
            ds = New DataSet()
            da.Fill(ds, "A")
            If ds.Tables("A").Rows().Count > 0 Then
                For j As Integer = 0 To ds.Tables("A").Rows().Count - 1
                    DataGridView2.Rows.Add()
                    With ds.Tables("A").Rows(j)
                        DataGridView2.Rows(j).Cells(0).Value = .Item("Barcode").ToString
                        DataGridView2.Rows(j).Cells(1).Value = .Item("StockName").ToString
                        DataGridView2.Rows(j).Cells(2).Value = .Item("Catg").ToString
                        DataGridView2.Rows(j).Cells(3).Value = .Item("Qty")
                        DataGridView2.Rows(j).Cells(4).Value = .Item("Store").ToString
                        Dim Str() As String = SelectSPrice(.Item("CrStd")).Split("/")
                        If .Item("CrStd") = 1 And Std_Currency <> "" Then
                            DataGridView2.Rows(j).Cells(5).Value = .Item(Str(0)) * Currency_Rate
                            DataGridView2.Rows(j).Cells(6).Value = .Item(Str(1)) * Currency_Rate
                        Else
                            DataGridView2.Rows(j).Cells(5).Value = .Item(Str(0))
                            DataGridView2.Rows(j).Cells(6).Value = .Item(Str(1))
                        End If
                        DataGridView2.Rows(j).Cells(7).Value = .Item(Str(2))
                        DataGridView2.Rows(j).Height = 25
                        'j += 1
                    End With
                Next
            Else
                Panel3.Visible = False
            End If

            If St_itmPackSize = 0 Then
                DataGridView2.Columns(6).Visible = False
            End If
        Catch ex As Exception
            MsgBox("Error : " & ex.Message)
        End Try
    End Sub
    Private Function SelectSPrice(ByVal CStd As Integer) As String
        Select Case cboSlaeType.Text'cboSlaeType.SelectedIndex + 1'cboSlaeType.SelectedValue
            Case "လက်လီ (F10)" '1 'RadSale1.Checked
                If CStd = 1 And Std_Currency <> "" Then
                    Return "FSPrice1/PkSale1/D1"
                Else
                    Return "SPrice1/FPkSale1/D1"
                End If

            Case "လက်ကား ၁ (F11)" '2 'RadSale2.Checked
                If CStd = 1 And Std_Currency <> "" Then
                    Return "FSPrice2/PkSale2/D2"
                Else
                    Return "SPrice2/FPkSale2/D2"
                End If

            Case "လက်ကား ၂ (F12)" '3 'RadSale3.Checked
                If CStd = 1 And Std_Currency <> "" Then
                    Return "FSPrice3/PkSale3/D3"
                Else
                    Return "SPrice3/FPkSale3/D3"
                End If

            Case "လက်ကား ၃" '4 'RadSale4.Checked
                If CStd = 1 And Std_Currency <> "" Then
                    Return "FSPrice4/PkSale4/D4"
                Else
                    Return "SPrice4/FPkSale4/D4"
                End If
            Case "လက်ဆောင်" '"လက်ကား ၃" '4 'RadSale4.Checked
                If CStd = 1 And Std_Currency <> "" Then
                    Return "FSPrice1/PkSale1/D1"
                Else
                    Return "SPrice1/FPkSale1/D1"
                End If
            Case Else
                Return "SPrice1/PkSale1/D1"
        End Select
    End Function
    Private Sub DataGridView2_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView2.CellDoubleClick
        Try
            txtBarCode.Text = DataGridView2.CurrentRow.Cells(0).Value
            txtBarCode.Focus()
        Catch ex As Exception
        End Try
        Panel3.Visible = False
    End Sub
    Private Sub DataGridView2_KeyDown(sender As Object, e As KeyEventArgs) Handles DataGridView2.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Try
                    txtBarCode.Text = DataGridView2.CurrentRow.Cells(0).Value
                    txtBarCode.Focus()
                Catch ex As Exception
                End Try
                Panel3.Visible = False
            Case Keys.Up
                If Panel3.Visible = True And DataGridView2.RowCount > 1 And DataGridView2.CurrentRow.Index = 0 Then
                    txtBarCode.Focus()
                End If
        End Select
    End Sub

    Public Sub CustSale()
        If dt_Src.Rows.Count = 0 Then
            MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
            Exit Sub
        End If
        With FrmSaleCustomer
            .txtVNo.Text = "" 'GetVrNo()
            .txtDate.Text = LoginDate
            .txtSubTotal.Text = UCSaleOut.lbl_SubTotal.Text
            .txtDiscount.Text = UCSaleOut.lbl_Discount.Text
            '.txtTax.Text = tx_Tax.Text
            '.txtServices.Text = tx_SrvTotal.Text
            .txtTotal.Text = tx_Total.Text
            .txtCash.Text = "0" ' tx_Cash.Text
            .txtRemain.Text = "0" 'tx_Reamin.Text
            '.txtPrvReamin.Text = "0"
            .txtTotalRemain.Text = "0"
            .ShowDialog()
        End With
    End Sub

    Private Sub chkQty_CheckedChanged(sender As Object, e As EventArgs) Handles chkQty.CheckedChanged
        txtQty.Enabled = chkQty.Checked
    End Sub

    Private Sub chkEditPrice_CheckedChanged(sender As Object, e As EventArgs) Handles chkEditPrice.CheckedChanged
        txtPrice.Enabled = chkEditPrice.Checked
    End Sub

    Private Sub DataGridView1_EditingControlShowing(sender As System.Object, e As DataGridViewEditingControlShowingEventArgs) 'Handles SDgv.EditingControlShowing
        Dim tb As TextBox = CType(e.Control, TextBox)
        AddHandler tb.PreviewKeyDown, AddressOf TextBox_PreviewKeyDown
    End Sub

    Private Sub TextBox_PreviewKeyDown(ByVal sender As Object, ByVal e As PreviewKeyDownEventArgs)
        If e.KeyCode = Keys.Enter Or e.KeyCode = Keys.Return Then
            DgvEdit = True
            txtBarCode.Focus()
        End If
    End Sub
    Private Sub EditSaleDgv(ByVal No As Integer, ByVal EQt As Double)
        If LoginStore = "" Then
            MsgBox("Select Store!")
            Exit Sub
        End If
        Dim DpyUnit As String = ""
        Dim rows As DataRow() = dt_Src.Select(" No = '" & No & "'")
        If rows.Count > 0 Then
            Dim OQty As Double = 0
            Dim Pk As Double = rows(0).Item("pSize")
            If Pk > 0 Then
                OQty = EQt * Pk
            Else
                OQty = EQt
            End If
            rows(0).Item("DpyQty") = EQt
            rows(0).Item("Qty") = OQty
            rows(0).Item("Total") = EQt * rows(0).Item("DpyPrice")
        Else
            MsgBox("ပြင်မရပါ")
            Exit Sub
        End If
        AddingToDgv()
    End Sub
    Private Sub DelSaleDgv(ByVal No As Integer)

        For Each row As DataRow In dt_Src.Rows
            If row("No") = No Then
                dt_Src.Rows.Remove(row)
                AddingToDgv()
                Exit Sub
            End If
        Next
    End Sub

    Private Sub SaleDgv_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) 'Handles SDgv.CellEndEdit
        If DgvEdit = True Then
            Dim RtQt As Double = ChangeNumber(SDgv.CurrentRow.Cells(3).Value)
            Dim Num As Integer = ChangeNumber(SDgv.CurrentRow.Cells(0).Value)
            If RtQt > 0 Then
                EditSaleDgv(Num, RtQt)
            Else
                DelSaleDgv(Num)
            End If
            DgvEdit = False
        End If
    End Sub


End Class
