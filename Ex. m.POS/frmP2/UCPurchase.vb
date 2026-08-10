Imports System.Data.SQLite
Imports System.Threading
Imports Newtonsoft.Json.Linq
Imports Spire.Xls

Public Class UCPurchase
    Public Shared U As UCPurchase
    'Dim UC_Out As UC_POut2 = New UC_POut2
    Private UC_Out As UC_POut2
    Private GridPrinter As DataGridPrinter
    Public Shared dt_Src As DataTable = New DataTable()
    Public Shared SelectedCurrency As String
    Public Shared Dgv As DataGridView
    Public Shared lbl_Total, lbl_Qty, lbl_CurySign As Label
    Dim ItSelected As Boolean
    Private _toolTip As New ToolTip()
    Public BCodeEnter As Boolean
    Dim _PUnit, _SUnit, _Catg, _SubCatg, _BrdName As String
    Dim isImei_ As Integer
    Public Shared CustName As String
    Public Shared CustID As Integer
    Public Shared ConsigID As Integer

    'Public Shared Btn_New As PictureBox
    Public Shared txt_Barcode As TextBox
    Public PurchasedIMEI As String
    Public Shared AddCtrlStd As Boolean
    Private isSaleUnitInsert As Boolean
    Dim DgvEdit As Boolean
    Dim isStockIsNew As Boolean
    Public Shared Purchase_Dis_ As Double = 0
    Public Shared Purchase_SubTotal_ As Double = 0
    Public Shared Purchase_FOC_ As Double = 0
    'Private _unitCostPercent As Double
    Public U1Qty_KeyEnter, U2Qty_KeyEnter, U3Qty_KeyEnter As Double
    Dim CurrentSelectedRow As DataGridViewRow
    Public Shared Chk_Consig As CheckBox
    Public Shared Chk_PurByCury As CheckBox

    Private _salePriceInfo As PurchaseSalePriceInfo
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub

    Private Sub Edit_(ByVal edQty As Double)
        Try
            If Dgv.CurrentRow.Cells(1).Value.ToString = "" Then
                With FrmNoData
                    .data_ = "Can't Edit!"
                    .ShowDialog()
                End With
                Exit Sub
            End If
            'Dim isFoc_ As Integer = 0
            'If chkFoc.Checked Then isFoc_ = 1
            'Dim qy As String = " Barcode = '" & txtBCode.Text.Trim & "' and Store = '" & LoginStore & "' and isFOC = '" & isFoc_ & "'"
            'If is_ExpiredUsed = True Then qy = " Barcode = '" & txtBCode.Text.Trim & "' and Store = '" & LoginStore & "' and ExpDate = '" & St_Dt & "' and isFOC = '" & isFoc_ & "'"

            Dim rows As DataRow() = dt_Src.Select(" Barcode = '" & Dgv.CurrentRow.Cells(1).Value.ToString & "'")
            If rows.Count > 0 Then
                Dim BPrice As Double = rows(0).Item("BPrice")
                Dim BDis As Double = rows(0).Item("BDis")
                rows(0).Item("Qty") = edQty
                rows(0).Item("Total") = (BPrice - BDis) * edQty
                BCodeEnter = True
                Panel3.Visible = False
                dt_Src.AcceptChanges()
                AddingToDgv()
                'If Dgv.CurrentCell IsNot Nothing Then
                '    Dgv.Focus()
                '    Dgv.CurrentCell.Selected = True
                'End If
                txtBCode.Focus()
            Else
                With FrmNoData
                    .data_ = ("ပြင်မရပါ")
                    .ShowDialog()
                End With
                Exit Sub
            End If

        Catch ex As Exception
            With FrmNoData
                .data_ = ex.Message
                .ShowDialog()
            End With
            'MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub Edit_Qty(ByVal q As String)
        Try
            Dim RtQt As Double = ChangeNumber(q)
            If RtQt > 0 Then
                Edit_(RtQt)
            Else
                DeleteStock()
            End If
        Catch ex As Exception
            With FrmNoData
                .data_ = ex.Message
                .ShowDialog()
            End With
        End Try
    End Sub
    Private Sub DeleteStock()
        'MenuStrip1.Hide()
        Try
            If Dgv.CurrentRow.Cells(1).Value.ToString = "" Then

                With FrmNoData
                    .data_ = ("Can't Delete!")
                    .ShowDialog()
                End With
                Exit Sub
            End If
            Dim Dr() As DataRow
            Dr = dt_Src.Select("Barcode = '" & Dgv.CurrentRow.Cells(1).Value.ToString & "'")
            For i As Integer = 0 To Dr.Length - 1
                If Dr(i).Item("Barcode") = Dgv.CurrentRow.Cells(1).Value.ToString Then
                    dt_Src.Rows.Remove(Dr(i))
                    Dgv.Rows.Remove(Dgv.CurrentRow)
                    Exit For
                End If
            Next
            dt_Src.AcceptChanges()
            AddingToDgv()

        Catch ex As Exception
            With FrmNoData
                .data_ = (ex.Message)
                .ShowDialog()
            End With
        End Try
    End Sub
    'End
    Private Sub DesignDGV(ByVal dgv As DataGridView)
        With dgv
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft14
            .ColumnHeadersDefaultCellStyle.Font = Ft14
            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.Black

            .AlternatingRowsDefaultCellStyle.BackColor = Color.White ' Color.FromArgb(247, 247, 247) ' Color.WhiteSmoke

            .GridColor = Color.FromArgb(190, 190, 190)
            .DefaultCellStyle.BackColor = Color.White 'Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(250, 250, 250)  'Color.WhiteSmoke ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
            .RowTemplate.Height = 60
        End With
    End Sub
    Private Sub UC_P2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DesignDGV(DGVSell)
        DesignDGV(DataGridView2)
        MstSaleOption.Hide()
    End Sub
    Private Sub MstSaleOption_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MstSaleOption.MouseLeave
        MstSaleOption.Hide()
    End Sub

    Private Sub DgvMoneyColumn()
        If x_VrInPoint = True Then
            Dgv.Columns(4).DefaultCellStyle.Format = "N2"
            Dgv.Columns(7).DefaultCellStyle.Format = "N2"
            Dgv.Columns(8).DefaultCellStyle.Format = "N2"

        Else
            Dgv.Columns(4).DefaultCellStyle.Format = "N0"
            Dgv.Columns(7).DefaultCellStyle.Format = "N0"
            Dgv.Columns(8).DefaultCellStyle.Format = "N0"
        End If
    End Sub
    Public Sub LoadIni()
        isStockIsNew = True
        '_unitCostPercent = 0
        isImei_ = 0
        _PUnit = ""
        _SUnit = ""
        _Catg = ""
        _SubCatg = ""
        _BrdName = ""
        U1Qty_KeyEnter = 0
        U2Qty_KeyEnter = 0
        U3Qty_KeyEnter = 0

        If P_p_Purchase = 0 Then
            txtBCode.Enabled = False
            With FrmNoData
                .data_ = ("Not Allowed!")
                .ShowDialog()
            End With
        Else
            txtBCode.Enabled = True
        End If
        BCodeEnter = False
        DgvEdit = False
        Panel3.Visible = False
        CtrlAdd()

        If dt_Src.Columns.Count = 0 Then
            dt_Src.Columns.AddRange(New DataColumn() {
          New DataColumn("No", GetType(Integer)),
          New DataColumn("Barcode", GetType(String)),
          New DataColumn("StockName", GetType(String)),
          New DataColumn("Catg", GetType(String)),
         New DataColumn("Reorder", GetType(Double)),
         New DataColumn("UName", GetType(String)),
         New DataColumn("BPrice", GetType(Double)),
         New DataColumn("BDisPer", GetType(Double)),
         New DataColumn("BDis", GetType(Double)),
         New DataColumn("SPrice1", GetType(Double)),
         New DataColumn("SPrice2", GetType(Double)),
         New DataColumn("SPrice3", GetType(Double)),
         New DataColumn("Su2Price1", GetType(Double)),
         New DataColumn("Su2Price2", GetType(Double)),
         New DataColumn("Su2Price3", GetType(Double)),
        New DataColumn("Su3Price1", GetType(Double)),
         New DataColumn("Su3Price2", GetType(Double)),
         New DataColumn("Su3Price3", GetType(Double)),
         New DataColumn("Su4Price1", GetType(Double)),
         New DataColumn("Su4Price2", GetType(Double)),
         New DataColumn("Su4Price3", GetType(Double)),
         New DataColumn("Qty", GetType(Double)),
         New DataColumn("Remark", GetType(String)),
         New DataColumn("Store", GetType(String)),
          New DataColumn("CrStd", GetType(Integer)),
         New DataColumn("Total", GetType(Double)),
         New DataColumn("sUName", GetType(String)),
           New DataColumn("ExpDate", GetType(String)),
            New DataColumn("SubCatg", GetType(String)),
             New DataColumn("BrdnName", GetType(String)),
              New DataColumn("IMEI_List", GetType(String)),
                New DataColumn("isIMEI", GetType(Integer)),
                 New DataColumn("isFOC", GetType(Integer)),
                   New DataColumn("ShippingCostAmt", GetType(Double)),
                        New DataColumn("ShippingCostPer", GetType(Double))
        })
        End If
        dt_Src.Rows.Clear()
        ItSelected = False
        ToolTpLoad()

        CustID = 0
        ConsigID = 0
        CustName = ""
        DgvMoneyColumn()

        isSaleUnitInsert = False
        lbl_CurySign.Text = "Ks"
        Sf_Design()
    End Sub
    Private Sub Sf_Design()
        Dgv.Columns(5).Visible = False 'Expire
        Dgv.Columns(6).Visible = False 'IMEI
        If is_ExpiredUsed = True Then
            Dgv.Columns(5).Visible = True
        Else
            If is_ImeiUsed = True Then
                Dgv.Columns(6).Visible = True
            Else
            End If
        End If

        SalePrice_3_UI(True)
        SalePrice_2_UI(True)
        Select Case St_NumSalePrice
            Case 1 'လက်လီ တစ်ခုပဲသုံး
                SalePrice_3_UI(False)
                SalePrice_2_UI(False)
            Case 2 'လက်လီ / လက်ကား ၂ ခုပဲသုံး
                SalePrice_3_UI(False)
        End Select
    End Sub
    Private Sub SalePrice_3_UI(ByVal v As Boolean)
        With FrmPurchaseInSalePrice
            '.Label15.Visible = v
            .txtSPrice3_U1_Per.Enabled = v
            .txtSPrice3_U1_Amt.Enabled = v
            '.lblKsSale3_U1.Visible = v

            .txtSPrice3_U2_Per.Enabled = v
            .txtSPrice3_U2_Amt.Enabled = v
            '.lblKsSale3_U2.Visible = v

            .txtSPrice3_U3_Per.Enabled = v
            .txtSPrice3_U3_Amt.Enabled = v
            '.lblKsSale3_U3.Visible = v
        End With
    End Sub
    Private Sub SalePrice_2_UI(ByVal v As Boolean)
        With FrmPurchaseInSalePrice
            '.Label13.Visible = v
            .txtSPrice2_U1_Per.Enabled = v
            .txtSPrice2_U1_Amt.Enabled = v
            '.lblKsSale2_U1.Visible = v

            .txtSPrice2_U2_Per.Enabled = v
            .txtSPrice2_U2_Amt.Enabled = v
            '.lblKsSale2_U2.Visible = v

            .txtSPrice2_U3_Per.Enabled = v
            .txtSPrice2_U3_Amt.Enabled = v
            '.lblKsSale2_U3.Visible = v
        End With
    End Sub
    'Private Sub SaleUnit_3_UI(ByVal v As Boolean)
    '    With FrmPurchaseInSalePrice
    '        .txtSPrice1_U3_Per.Enabled = v
    '        .txtSPrice1_U3_Amt.Enabled = v
    '        .lblKsSale1_U3.Enabled = v

    '        .txtSPrice2_U3_Per.Enabled = v
    '        .txtSPrice2_U3_Amt.Enabled = v
    '        .lblKsSale2_U3.Enabled = v

    '        .txtSPrice3_U3_Per.Enabled = v
    '        .txtSPrice3_U3_Amt.Enabled = v
    '        .lblKsSale3_U3.Enabled = v
    '    End With
    '    lbl3Unit.Visible = v
    '    txt3Unit.Visible = v
    'End Sub
    'Private Sub SaleUnit_2_UI(ByVal v As Boolean)
    '    With FrmPurchaseInSalePrice
    '        .txtSPrice1_U2_Per.Enabled = v
    '        .txtSPrice1_U2_Amt.Enabled = v
    '        '.lblKsSale1_U2.Visible = v

    '        .txtSPrice2_U2_Per.Enabled = v
    '        .txtSPrice2_U2_Amt.Enabled = v
    '        '.lblKsSale2_U2.Visible = v

    '        .txtSPrice3_U2_Per.Enabled = v
    '        .txtSPrice3_U2_Amt.Enabled = v
    '        '.lblKsSale3_U2.Visible = v
    '    End With
    '    lbl2Unit.Visible = v
    '    txt2Unit.Visible = v
    'End Sub
    Public Sub CtrlAdd()
        'txt1Unit
        Chk_Consig = Me.ChkConsig
        Chk_PurByCury = Me.ChkPurByCury

        Chk_Consig.Visible = False
        Chk_PurByCury.Visible = False
        Chk_Consig.Checked = False
        Chk_PurByCury.Checked = False
        If is_Consigment = True And Std_Currency <> "" Then
            Chk_Consig.Visible = True
            Chk_PurByCury.Visible = True
        ElseIf is_Consigment = True And Std_Currency = "" Then
            Chk_Consig.Visible = True
            Chk_PurByCury.Visible = False
        ElseIf is_Consigment = False And Std_Currency <> "" Then
            Chk_Consig.Visible = False
            Chk_PurByCury.Visible = True
        ElseIf is_Consigment = False And Std_Currency = "" Then
            Chk_Consig.Visible = False
            Chk_PurByCury.Visible = False
        End If
        lblPurByCury.Visible = Chk_PurByCury.Visible
        lblConsig.Visible = Chk_Consig.Visible
        AddCtrlStd = True
        Dgv = Me.DGVSell
        'Btn_New = Me.btnIn
        lbl_Total = Me.lblTotal
        lbl_CurySign = Me.lblCurSign
        lbl_Qty = Me.lblQty
        txt_Barcode = Me.txtBCode
        If Dgv Is Nothing Then Exit Sub

        RemoveHandler Dgv.CellFormatting, AddressOf Dgv_CellFormatting
        RemoveHandler Dgv.CellClick, AddressOf DataGridView1_CellClick

        'AddHandler Dgv.CellDoubleClick, AddressOf DGVSell_CellDoubleClick
        AddHandler Dgv.CellFormatting, AddressOf Dgv_CellFormatting
        AddHandler Dgv.CellClick, AddressOf DataGridView1_CellClick

        RemoveHandler Chk_PurByCury.CheckedChanged, AddressOf ChkPurByCury_CheckedChanged
        RemoveHandler Chk_Consig.CheckedChanged, AddressOf ChkConsig_CheckedChanged

        AddHandler Chk_PurByCury.CheckedChanged, AddressOf ChkPurByCury_CheckedChanged
        AddHandler Chk_Consig.CheckedChanged, AddressOf ChkConsig_CheckedChanged

        RemoveHandler dt_Src.DefaultView.ListChanged, AddressOf Dt_ListChanged
        AddHandler dt_Src.DefaultView.ListChanged, AddressOf Dt_ListChanged
    End Sub
    Private Sub Dt_ListChanged(sender As Object, e As ComponentModel.ListChangedEventArgs)
        If dt_Src.Rows.Count > 0 Then
            Chk_Consig.Enabled = False
            Chk_PurByCury.Enabled = False
        Else
            Chk_Consig.Enabled = True
            Chk_PurByCury.Enabled = True
        End If
    End Sub
    Private Sub ChkConsig_CheckedChanged(sender As Object, e As EventArgs)
        If ChkConsig.Checked = True Then
            ChkPurByCury.Checked = False
        End If
        lblConsig.Visible = Chk_Consig.Visible
    End Sub
    Private Sub ChkPurByCury_CheckedChanged(sender As Object, e As EventArgs) 'Handles ChkPurByCury.CheckedChanged
        If ChkPurByCury.Checked = True Then
            ChkConsig.Checked = False
            SelectedCurrency = Std_Currency
            lbl_CurySign.Text = Std_Currency
        Else
            SelectedCurrency = ""
            lbl_CurySign.Text = "Ks"
        End If
        lblPurByCury.Visible = Chk_PurByCury.Visible
    End Sub
    Private Sub Dgv_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) 'Handles DgvVr.CellFormatting
        If e.RowIndex < 0 Then Exit Sub
        If Dgv.Columns(e.ColumnIndex).Name = "Column4" Then
            e.Value = My.Resources.Resources.Edit_last_edit
            e.FormattingApplied = True
        ElseIf Dgv.Columns(e.ColumnIndex).Name = "Column7" Then
            e.Value = My.Resources.Resources.delete_in_dgv_7_2026
            e.FormattingApplied = True
        End If
    End Sub
    Public Sub ImeiClick(ByVal bar_ As String)
        Dim rows As DataRow() = dt_Src.Select(" Barcode = '" & bar_ & "'")
        If rows.Count > 0 Then
            Dim suName As String = rows(0).Item("sUName")
            Dim SecondUnit As Double = 0 ' GetDataFromApi(HttpPrefix &  "/api/Purchase/ImeiClick/" & DbName & "/" & RegKey & "/" & suName)
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("suName") = suName
            Dim jsonToSend As String = jsonObject.ToString()
            Try
                Me.Cursor = Cursors.WaitCursor
                Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Purchase/ImeiClick_2", jsonToSend)
                Me.Cursor = Cursors.Arrow
                If api.Success Then
                    SecondUnit = ChangeNumber(api.val_1)
                Else
                    With FrmNoData
                        .data_ = api.ErrorCode
                        .ShowDialog()
                    End With
                    'MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                    Exit Sub
                End If
                If SecondUnit > 0 Then
                    With FrmNoData
                        .data_ = ("IMEI အသုံးပြုရာတွင် အရောင်း Unit ကို  ၁ ခု ဝင် ၁ ထွက် Unit ကို အသုံးပြုရမည်")
                        .ShowDialog()
                    End With
                    'MsgBox("IMEI အသုံးပြုရာတွင် အရောင်း Unit ကို  ၁ ခု ဝင် ၁ ထွက် Unit ကို အသုံးပြုရမည်")
                Else
                    FrmPurchaseIMEI.lblQty.Text = "Qty: " & rows(0).Item("Qty").ToString
                    FrmPurchaseIMEI.PurchasedIMEI = rows(0).Item("IMEI_List").ToString
                    FrmPurchaseIMEI.ShowDialog()
                    rows(0).Item("IMEI_List") = FrmPurchaseIMEI.PurchasedIMEI
                    Dim i_count() As String = FrmPurchaseIMEI.PurchasedIMEI.Split("£")
                    Dgv.CurrentRow.Cells(6).Value = CStr(i_count.Count - 1)
                End If
            Catch ex As Exception
                Me.Cursor = Cursors.Arrow
            End Try
        End If
    End Sub
    Public Sub ExpireDateClick(ByVal bar_ As String)
        Try
            Dim rows As DataRow() = dt_Src.Select(" Barcode = '" & bar_ & "'")
            If rows.Count > 0 Then
                FrmPuchaseExpiredDate.ShowDialog()
                rows(0).Item("ExpDate") = FrmPuchaseExpiredDate.ExpDate
                Dgv.CurrentRow.Cells(5).Value = FrmPuchaseExpiredDate.ExpDate
            End If
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
        End Try

    End Sub
    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) '
        Dim senderGrid = DirectCast(sender, DataGridView)
        Dim b_ As String = Dgv.CurrentRow.Cells(1).Value.ToString
        Try
            If b_ <> "" Then
                If TypeOf senderGrid.Columns(e.ColumnIndex) Is DataGridViewButtonColumn AndAlso e.RowIndex >= 0 Then

                    Select Case e.ColumnIndex
                        Case 6
                            ImeiClick(b_)
                        Case 5
                            ExpireDateClick(b_)
                    End Select
                ElseIf TypeOf senderGrid.Columns(e.ColumnIndex) Is DataGridViewImageColumn AndAlso e.RowIndex >= 0 Then
                    Select Case e.ColumnIndex
                        Case 9
                            CurrentSelectedRow = Dgv.CurrentRow
                            pre_Edit()
                              'Edit ဒီ အပိုင်းကျန်
                        Case 10
                            'Delete
                            DeleteStock()
                    End Select
                End If
            End If
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
        End Try
        Me.Cursor = Cursors.Arrow
    End Sub
    Private Sub ToolTpLoad()
        Dim Info1 As String = "F1 (ADD Stock),F2 (CASH),F7 (CASH By Supplier),F8 (SAVE DRAFT)."
        _toolTip.Active = True
        _toolTip.AutoPopDelay = 5000
        _toolTip.IsBalloon = True
        _toolTip.InitialDelay = 100
        _toolTip.ToolTipIcon = ToolTipIcon.Info
        _toolTip.SetToolTip(txtBCode, "F1 (Purchase Not Print),F2 (Purchase and Print),F3 (FIND STOCK),F6 (Purchase By C. Rate),F7 (CASH By Supplier),F8 (SAVE DRAFT),F10 (SET DISCOUNT).")
    End Sub
    Public Function SaveToDtAsync(ByVal Qty As Double, u1s1 As Double, u1s2 As Double, u1s3 As Double,
                                   u2s1 As Double, u2s2 As Double, u2s3 As Double,
                                   u3s1 As Double, u3s2 As Double, u3s3 As Double) As Boolean
        Dim ChkSUnitExits As Integer = GetString_to_ID_off("Select AID From TblSaleUnit Where UPPER(sUName) = UPPER('" & _SUnit & "') LIMIT 1")
        If ChkSUnitExits = 0 Then
            'MsgBox("Sale Unit မှားနေပါသည် ပြန်ရွေးပါ။")
            With FrmNoData
                .data_ = ("Sale Unit မှားနေပါသည် ပြန်ရွေးပါ။")
                .ShowDialog()
            End With

            Return False
        End If

        txtBCode.Text = UnUsedRemove(txtBCode.Text)
        cboItemName.Text = UnUsedRemove(cboItemName.Text)
        Dim ChkPUnitExits As Integer = GetString_to_ID_off("Select AID From TblUnit Where UPPER(UName) = UPPER('" & _PUnit & "') LIMIT 1")
        Dim CrySaleItem As Integer = GetString_to_ID_off("Select CrStd From TblStock Where UPPER(Barcode) = UPPER('" & txtBCode.Text.Trim &
        "') and UPPER(Store) = UPPER('" & LoginStore & "') LIMIT 1")

        If ChkPUnitExits = 0 Then
            With FrmNoData
                .data_ = ("Purchase Unit မှားနေပါသည် ပြန်ရွေးပါ။")
                .ShowDialog()
            End With
            'MsgBox("Purchase Unit မှားနေပါသည် ပြန်ရွေးပါ။")
            Return False
        End If

        Dim BPrice As Double = ChangeNumber(txtPPrice.Text)
        Dim BDis As Double = ChangeNumber(txtDiscountDgv.Text)
        Dim ShippingCostAmt As Double = ChangeNumber(txtUnitCostPerPrice.Text)

        Dim SPrice1 As Double = u1s1
        Dim SPrice2 As Double = u1s2
        Dim SPrice3 As Double = u1s3

        Dim Spk1 As Double = u2s1
        Dim Spk2 As Double = u2s2
        Dim Spk3 As Double = u2s3

        Dim u3Spk1 As Double = u3s1
        Dim u3Spk2 As Double = u3s2
        Dim u3Spk3 As Double = u3s3

        Dim u4Spk1 As Double = 0
        Dim u4Spk2 As Double = 0
        Dim u4Spk3 As Double = 0

        Dim isFoc_ As Integer = 0
        If chkFoc.Checked Then isFoc_ = 1
        Dim qy As String = " Barcode = '" & txtBCode.Text.Trim & "' and Store = '" & LoginStore & "' and isFOC = '" & isFoc_ & "'"
        If is_ExpiredUsed = True Then qy = " Barcode = '" & txtBCode.Text.Trim & "' and Store = '" & LoginStore & "' and isFOC = '" & isFoc_ & "'"
        Dim rows As DataRow() = dt_Src.Select(qy)
        If rows.Count > 0 Then
            'If rows(0).Item("CrStd") > 0 And SelectedCurrency = "" Then
            '    MsgBox("Barcode: " & txtBCode.Text & " သည် Currency ဖြင့် ရောင်းဈေးသတ်မှတ်ထားသည်။ Currency ရွေးချယ်ထားခြင်းမရှိသဖြင့် စာရင်းသွင်းမရပါ။")
            '    txtBCode.Text = ""
            '    txtBCode.Focus()
            '    Return False
            'End If
            Dim updQty As Double = Qty + rows(0).Item("Qty")
            rows(0).Item("Qty") = updQty
            rows(0).Item("Reorder") = 0
            rows(0).Item("UName") = _PUnit
            rows(0).Item("BPrice") = BPrice
            rows(0).Item("BDisPer") = 0
            rows(0).Item("BDis") = BDis
            rows(0).Item("SPrice1") = SPrice1
            rows(0).Item("SPrice2") = SPrice2
            rows(0).Item("SPrice3") = SPrice3
            rows(0).Item("Su2Price1") = Spk1
            rows(0).Item("Su2Price2") = Spk2
            rows(0).Item("Su2Price3") = Spk3
            rows(0).Item("Su3Price1") = u3Spk1
            rows(0).Item("Su3Price2") = u3Spk2
            rows(0).Item("Su3Price3") = u3Spk3
            rows(0).Item("Su4Price1") = u4Spk1
            rows(0).Item("Su4Price2") = u4Spk2
            rows(0).Item("Su4Price3") = u4Spk3
            rows(0).Item("Remark") = ""
            rows(0).Item("Store") = LoginStore
            rows(0).Item("sUName") = _SUnit
            rows(0).Item("Total") = (BPrice - BDis) * updQty '(rows(0).Item("Qty"))
            rows(0).Item("ExpDate") = "" 'St_Dt
            rows(0).Item("ShippingCostAmt") = ShippingCostAmt
            rows(0).Item("ShippingCostPer") = txtUnitCostPer.Text
        Else
            'Dim result As String = Chk_MMKCur()
            'If result <> "" Then
            '    MsgBox(result)
            '    txtBCode.Focus()
            '    Return False
            'End If
            Dim PrvImei As String = ""
            If is_ImeiUsed = True Then
                PrvImei = PurchasedIMEI
            End If

            dt_Src.Rows.Add(New Object() {dt_Src.Rows.Count + 1, txtBCode.Text.Trim, cboItemName.Text,
                _Catg, 0, _PUnit, BPrice, 0, BDis, SPrice1, SPrice2, SPrice3, Spk1, Spk2, Spk3,
                u3Spk1, u3Spk2, u3Spk3, u4Spk1, u4Spk2, u4Spk3, Qty, "", LoginStore,
                CrySaleItem, (BPrice - BDis) * Qty, _SUnit, "", _SubCatg, _BrdName, PrvImei, isImei_, isFoc_, ShippingCostAmt, txtUnitCostPer.Text})
        End If
        ChkCurrencyAndConsignEnable()
        AddingToDgv()
        Return True
    End Function
    Private Sub pre_Edit()
        Try
            If CurrentSelectedRow IsNot Nothing Then
                txtBCode.Text = CurrentSelectedRow.Cells(1).Value.ToString
                'txtStName.Text = CurrentSelectedRow.Cells(2).Value.ToString
                'txtBcodeEnt.Text = txtBarCode.Text
                BCodeEnter = True
                Panel3.Visible = False
                Panel3.Hide()
                'Dim SuP_Name As String = ""
                Dim Num As Integer = ChangeNumber(CurrentSelectedRow.Cells(0).Value)
                Dim rows As DataRow() = dt_Src.Select(" Barcode = '" & CurrentSelectedRow.Cells(1).Value.ToString & "' and No = '" & Num & "'")
                If rows.Count > 0 Then
                    _PUnit = rows(0).Item("UName")
                    _SUnit = rows(0).Item("sUName")
                    _Catg = rows(0).Item("Catg").ToString
                    'isImei_ = rows(0).Item("isIMEI")
                    _SubCatg = rows(0).Item("SubCatg").ToString
                    _BrdName = rows(0).Item("BrdnName").ToString

                    txtQty.Text = rows(0).Item("Qty").ToString
                    txt1Unit.Text = rows(0).Item("Qty").ToString
                    lbl1Unit.Text = rows(0).Item("sUName").ToString
                    txt2Unit.Visible = False
                    lbl2Unit.Visible = False
                    txt3Unit.Visible = False
                    lbl3Unit.Visible = False
                    cboItemName.Text = rows(0).Item("StockName").ToString
                    txtDiscountDgv.Text = rows(0).Item("BDis").ToString
                    txtUnitCostPerPrice.Text = rows(0).Item("ShippingCostAmt").ToString
                    txtUnitCostPer.Text = rows(0).Item("ShippingCostPer").ToString
                    txtPPrice.Text = rows(0).Item("BPrice").ToString

                    Dim Dr() As DataRow
                    Dr = dt_Src.Select("Barcode = '" & CurrentSelectedRow.Cells(1).Value.ToString & "' and No = '" & Num & "'")
                    For i As Integer = 0 To Dr.Length - 1
                        If Dr(i).Item("Barcode") = CurrentSelectedRow.Cells(1).Value.ToString Then
                            dt_Src.Rows.Remove(Dr(i))
                            Exit For
                        End If
                    Next
                    dt_Src.AcceptChanges()
                    AddingToDgv()
                End If
            End If
        Catch ex As Exception
            With FrmNoData
                .data_ = ex.Message
                .ShowDialog()
            End With
        End Try
    End Sub
    Private Sub ChkCurrencyAndConsignEnable()
        If dt_Src.Rows.Count = 0 Then
            Chk_PurByCury.Enabled = True
            Chk_Consig.Enabled = True

            Chk_PurByCury.Checked = False
            Chk_Consig.Checked = False
        Else
            Chk_PurByCury.Enabled = False
            Chk_Consig.Enabled = False
        End If
    End Sub
    Private Sub txtClrs()
        cboItemName.Text = ""
        txtPPrice.Text = ""
        txtQty.Text = "0"
        _PUnit = ""
        _SUnit = ""
        isImei_ = 0
        ItSelected = False
        txtBCode.Enabled = True
    End Sub
    Public Sub toCash()
        If dt_Src.Rows.Count = 0 Then
            'MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
            With FrmNoData
                .data_ = ("စာရင်းသွင်းရန် Data မရှိပါ")
                .ShowDialog()
            End With
            Exit Sub
        End If
        If Chk_PurByCury.Checked Then
            'MsgBox("Currency ဖြင့် အဝယ်ပစ္စည်းများကို အကြွေးဖြင့်စာရင်းသွင်းမရပါ။")
            With FrmNoData
                .data_ = ("Currency ဖြင့် အဝယ်ပစ္စည်းများကို အကြွေးဖြင့်စာရင်းသွင်းမရပါ။")
                .ShowDialog()
            End With
            Exit Sub
        End If

        If Intr_Condi = True Then
            If Chk_Consig.Checked Then
                'MsgBox("Consigment ပစ္စည်းများ ဖြစ်နေသည် အကြွေးဖြင့်စာရင်းသွင်းမရပါ။")
                With FrmNoData
                    .data_ = ("Consigment ပစ္စည်းများ ဖြစ်နေသည် အကြွေးဖြင့်စာရင်းသွင်းမရပါ။")
                    .ShowDialog()
                End With
                Exit Sub
            End If

            With FrmPurchaseBySuppliervb
                .txtRemKs.Text = "0"
                .txtRemain.Text = "0"
                .txtTotalRemain.Text = "0"
                .txtTotal.Text = Tp(Purchase_SubTotal_ - Purchase_Dis_)
                .txtSubTotal.Text = Tp(Purchase_SubTotal_) 'FrmPurchaseDiscount.lblSubTotal.Text
                .txtDiscount.Text = Tp(Purchase_Dis_) 'FrmPurchaseDiscount.txtDiscount.Text
                .ShowDialog()
            End With
        Else
            'MsgBox("Offline အရောင်းတွင် အကြွေးဖြင့် စာရင်းသွင်းမရပါ")
            With FrmNoData
                .data_ = ("Offline အရောင်းတွင် အကြွေးဖြင့် စာရင်းသွင်းမရပါ")
                .ShowDialog()
            End With
        End If
    End Sub
    Public Sub SaveDraft(ByVal pName As String)
        Panel3.Visible = False
        If dt_Src.Rows.Count = 0 Then
            With FrmNoData
                .data_ = ("စာရင်းသွင်းရန် Data မရှိပါ")
                .ShowDialog()
            End With
            'MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
            Exit Sub
        End If
        Dim CaNo As String = ""
        If RegAcNo.Count > 1 Then
            CaNo = RegAcNo.Substring(0, 2)
        Else
            CaNo = RegAcNo
        End If
        Dim isConsign As Integer = 0
        If Chk_Consig.Checked = True Then
            isConsign = 1
        End If
        Dim SID_ As Integer = ChangeNumber(CustID)
        Dim VrAID As Integer = GetDataFromApi(HttpPrefix & "/api/Purchase/VrAID/" & DbName & "/" & RegKey)
        Dim VID As String = "p." & CaNo & "." & VrAID + 1 & Now.Year & Now.Day & Now.Minute & Now.Second

        'Dim ss As String = SelectedCurrency
        Dim orderListnew As New List(Of Dictionary(Of String, String))()
        For Each row As DataRow In dt_Src.Rows
            Dim map As New Dictionary(Of String, String)()
            map("Barcode") = row("Barcode").ToString()
            map("StockName") = row("StockName").ToString()
            map("Catg") = row("Catg").ToString()
            map("Reorder") = row("Reorder").ToString()
            map("UName") = row("UName").ToString()
            map("BPrice") = row("BPrice").ToString()
            map("BDisPer") = row("BDisPer").ToString()
            map("BDis") = row("BDis").ToString()
            map("Qty") = row("Qty").ToString()
            map("Remark") = row("Remark").ToString()
            map("Store") = row("Store").ToString()
            map("CrStd") = row("CrStd").ToString()
            map("Total") = row("Total").ToString()
            map("sUName") = row("sUName").ToString()
            map("SPrice1") = row("SPrice1").ToString()
            map("SPrice2") = row("SPrice2").ToString()
            map("SPrice3") = row("SPrice3").ToString()
            map("Su2Price1") = row("Su2Price1").ToString()
            map("Su2Price2") = row("Su2Price2").ToString()
            map("Su2Price3") = row("Su2Price3").ToString()
            map("Su3Price1") = row("Su3Price1").ToString()
            map("Su3Price2") = row("Su3Price2").ToString()
            map("Su3Price3") = row("Su3Price3").ToString()
            map("Su4Price1") = row("Su4Price1").ToString()
            map("Su4Price2") = row("Su4Price2").ToString()
            map("Su4Price3") = row("Su4Price3").ToString()
            map("ExpDate") = row("ExpDate").ToString()
            map("IMEI_List") = row("IMEI_List").ToString()
            map("SubCatg") = row("SubCatg").ToString()
            map("BrdnName") = row("BrdnName").ToString()
            map("isIMEI") = row("isIMEI").ToString()
            orderListnew.Add(map)
        Next

        Dim jsonObjectnew As New JObject()
        jsonObjectnew("rkey") = RegKey
        jsonObjectnew("SID_") = SID_.ToString
        jsonObjectnew("VID") = VID
        jsonObjectnew("SelectedCurrency") = SelectedCurrency
        jsonObjectnew("LoginDate") = LoginDate.ToString("yyyy-MM-dd")
        jsonObjectnew("pName") = pName
        jsonObjectnew("isConsign") = isConsign.ToString
        jsonObjectnew("address") = JArray.FromObject(orderListnew)
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Try
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/SaveDraft", jsonToSendnew)
            Dim std As Boolean = responseDictnew("std")
            If std = True Then
                With FrmComplete
                    .lblData.Text = ("Save Complete!")
                    .ShowDialog()
                End With

                'MsgBox("Save Complete!")
                Chk_Consig.Checked = False
                dt_Src.Rows.Clear()
                ChkCurrencyAndConsignEnable()
                Dgv.Rows.Clear()
                txtClrs()
                txtBCode.Text = ""
                txtBCode.Focus()
                CustID = 0
                ConsigID = 0
                CustName = ""
            End If
        Catch ex As Exception
            With FrmNoData
                .data_ = (ex.Message)
                .ShowDialog()
            End With
            'MsgBox(ex.Message)
        End Try
    End Sub
    Public Sub CallSaveDraft(ByVal val As String, ByVal Cury_Std As String)
        Chk_Consig.Checked = False

        If Cury_Std <> "" Then SelectedCurrency = Std_Currency
        If SelectedCurrency <> "" Then
            'If Cury_Std <> SelectedCurrency Then
            '    MsgBox("Save Draft သိမ်းစည်းမှုသည် Currency နှင့်ကိုက်ညီမှုမရှိပါ။ Change Currency Type!")
            '    Exit Sub
            'End If
            If Cury_Std <> "" Then
                Chk_PurByCury.Checked = True
            Else
                Chk_PurByCury.Checked = False
            End If
        End If
        If is_Consigment = True And Std_Currency <> "" Then
            Chk_Consig.Visible = True
            Chk_PurByCury.Visible = True
        ElseIf is_Consigment = True And Std_Currency = "" Then
            Chk_Consig.Visible = True
            Chk_PurByCury.Visible = False
        ElseIf is_Consigment = False And Std_Currency <> "" Then
            Chk_Consig.Visible = False
            Chk_PurByCury.Visible = True
        ElseIf is_Consigment = False And Std_Currency = "" Then
            Chk_Consig.Visible = False
            Chk_PurByCury.Visible = False
        End If

        Dim d_cid As Integer = 0
        Dim Purchase_Consign As Integer = 0
        dt_Src.Rows.Clear()
        ChkCurrencyAndConsignEnable()
        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("VrNo") = val
        Dim jsonToSend As String = jsonObject.ToString()
        Dim dt As DataTable
        Try
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Purchase/CallSaveDraft_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                With FrmNoData
                    .data_ = api.ErrorCode
                    .ShowDialog()
                End With
                'MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                For j As Integer = 0 To dt.Rows().Count - 1
                    With dt.Rows(j)
                        d_cid = ChangeNumber(dt.Rows(0).Item("SID").ToString)
                        Purchase_Consign = dt.Rows(0).Item("isConsign")
                        dt_Src.Rows.Add(New Object() {dt_Src.Rows.Count + 1, .Item("Barcode").ToString, .Item("StockName").ToString,
                              .Item("Catg").ToString, .Item("Reorder"), .Item("UName").ToString, .Item("BPrice"), .Item("BDisPer"),
                              .Item("BDis"), .Item("SPrice1"),
                             .Item("SPrice2"), .Item("SPrice3"), .Item("Su2Price1"), .Item("Su2Price2"), .Item("Su2Price3"),
                             .Item("Su3Price1"), .Item("Su3Price2"), .Item("Su3Price3"),
                            .Item("Su4Price1"), .Item("Su4Price2"), .Item("Su4Price3"), .Item("Qty"),
                            .Item("Remark").ToString, .Item("Station").ToString,
                             .Item("CrStd"), .Item("Total"), .Item("sUName"), .Item("ExpDate"), .Item("SubCatg").ToString,
                             .Item("BrdnName").ToString, .Item("IMEI_List").ToString, .Item("isIMEI"), .Item("isFOC")})
                    End With
                Next
                Dim std As Boolean = False

                Dim jsonObj As New JObject()
                jsonObj("RegKey") = RegKey
                jsonObj("vrNo") = val
                Dim jsonSend As String = jsonObj.ToString()
                Dim api_2 As ApiResult = PostJsonToApi_DT_No_Anyc("Purchase/DeleteCallSaveDraft_2", jsonSend)
                std = api_2.Success
                If api_2.Success = False Then
                    With FrmNoData
                        .data_ = api_2.ErrorCode
                        .ShowDialog()
                    End With
                    'MsgBox("Error: " & api_2.Message & " (Code: " & api_2.ErrorCode & ")")
                    Exit Sub
                End If

                If std = False Then
                    'MsgBox("Delete Draft Error!")
                    With FrmNoData
                        .data_ = ("Delete Draft Error!")
                        .ShowDialog()
                    End With
                    d_cid = 0
                    Purchase_Consign = 0
                    dt_Src.Rows.Clear()
                    ChkCurrencyAndConsignEnable()
                    Exit Sub
                End If
                If d_cid > 0 Then
                    CustID = d_cid
                    Dim jsonO As New JObject()
                    jsonO("RegKey") = RegKey
                    jsonO("vrNo") = val
                    jsonO("d_cid") = d_cid.ToString
                    Dim jSend As String = jsonO.ToString()
                    Dim ap As ApiResult = PostJsonToApi_DT_No_Anyc("Purchase/ReturnCallSaveDraftInt_2", jSend)
                    If ap.Success Then
                        ConsigID = CInt(ChangeNumber(ap.val_1))
                    Else
                        With FrmNoData
                            .data_ = ap.ErrorCode
                            .ShowDialog()
                        End With
                        'MsgBox("Error: " & ap.Message & " (Code: " & ap.ErrorCode & ")")
                        Exit Sub
                    End If
                Else
                    CustID = 0
                    ConsigID = 0
                    CustName = ""
                End If
                If Purchase_Consign > 0 And is_Consigment = True Then
                    Chk_Consig.Checked = True
                Else
                    Chk_Consig.Checked = False
                End If
                AddingToDgv()
                txtClrs()
                If Cury_Std <> "Ks" And Std_Currency <> "" Then
                    SelectedCurrency = Std_Currency
                    lbl_CurySign.Text = SelectedCurrency
                    Chk_PurByCury.Checked = True
                Else
                    SelectedCurrency = ""
                    lbl_CurySign.Text = "Ks"
                    Chk_PurByCury.Checked = False
                End If
                txtBCode.Text = ""
                txtBCode.Focus()
                With FrmNoData
                    .data_ = ("Draft Call Complete")
                    .ShowDialog()
                End With
                'MsgBox("Draft Call Complete")
            End If
            Me.Cursor = Cursors.Arrow
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub
    Public Sub AddingToDgv()
        Dgv.Rows.Clear()
        For j = 0 To dt_Src.Rows.Count - 1
            With dt_Src.Rows(j)
                Dgv.Rows.Add()
                Dgv.Rows(j).Cells(0).Value = .Item("No")
                Dgv.Rows(j).Cells(1).Value = .Item("Barcode")
                If .Item("isFOC") = 1 Then
                    Dgv.Rows(j).Cells(2).Value = .Item("StockName") & " #FOC"
                Else
                    Dgv.Rows(j).Cells(2).Value = .Item("StockName")
                End If
                Dgv.Rows(j).Cells(3).Value = .Item("Qty")
                Dgv.Rows(j).Cells(4).Value = .Item("BPrice")
                Dgv.Rows(j).Cells(5).Value = .Item("ExpDate")
                Dgv.Rows(j).Cells(7).Value = .Item("BDis")
                Dgv.Rows(j).Cells(8).Value = .Item("Total")
                Dim i_ As String = .Item("IMEI_List").ToString
                Dim i_count() As String = i_.Split("£")
                Dgv.Rows(j).Cells(6).Value = CStr(i_count.Count - 1)
                Dgv.Rows(j).Height = 68

                Dgv.Rows(j).Cells(3).Style.BackColor = Color.FromArgb(218, 218, 218)
                Dgv.Rows(j).Cells(0).ReadOnly = True
                Dgv.Rows(j).Cells(1).ReadOnly = True
                Dgv.Rows(j).Cells(2).ReadOnly = True
                Dgv.Rows(j).Cells(3).ReadOnly = True
                Dgv.Rows(j).Cells(4).ReadOnly = True
                Dgv.Rows(j).Cells(5).ReadOnly = True
                Dgv.Rows(j).Cells(6).ReadOnly = True
                Dgv.Rows(j).Cells(7).ReadOnly = True
                Dgv.Rows(j).Cells(8).ReadOnly = True
            End With
        Next
        Cal_Total()
    End Sub
    Private Sub txtBCode_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtBCode.TextChanged
        If txtBCode.Text <> "" Then
            Panel3.Visible = True
            Dim Cv As String = ""
            If Chk_Consig.Checked Then
                Cv = " and isConsign = '1'"
            Else
                Cv = " and isConsign = '0'"
            End If
            Find_List("(UPPER(Barcode) like UPPER('" & txtBCode.Text & "%') or UPPER(SrtSName) like UPPER('" &
                         txtBCode.Text & "%'))  and UPPER(Store) = UPPER('" & LoginStore & "') order by Barcode")
        Else
            Panel3.Visible = False
        End If
    End Sub
    Private Sub Find_List(ByVal v1 As String)
        Try
            DataGridView2.Rows.Clear()
            Dim q_ As String = ",CASE WHEN CrStd > 0 THEN '" & SelectedCurrency & "' ELSE 'Ks' END AS Cry"
            Dim ds As New DataSet
            ds = New DataSet()
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select Barcode,StockName,Catg,Store" & q_ & " From TblStock Where " & v1 & " LIMIT 100", con_off)
            da.Fill(ds, "A")
            If ds.Tables("A").Rows().Count > 0 Then
                For j As Integer = 0 To ds.Tables("A").Rows().Count - 1
                    DataGridView2.Rows.Add()
                    With ds.Tables("A").Rows(j)
                        DataGridView2.Rows(j).Cells(0).Value = .Item("Barcode").ToString
                        DataGridView2.Rows(j).Cells(1).Value = .Item("StockName").ToString
                        DataGridView2.Rows(j).Cells(2).Value = .Item("Catg").ToString
                        DataGridView2.Rows(j).Cells(3).Value = .Item("Store").ToString
                        DataGridView2.Rows(j).Cells(4).Value = .Item("Cry").ToString
                        DataGridView2.Rows(j).Height = 45
                    End With
                Next
            Else
                If CkDownToSqLite() <> "" Then
                    With FrmNoData
                        .data_ = ("Cloud မှ Data များ Local Database အတွင်း Download လုပ်နေသောကြောင့် ခဏစောင့်ပေးပါ။")
                        .ShowDialog()
                    End With
                    'MsgBox("Cloud မှ Data များ Local Database အတွင်း Download လုပ်နေသောကြောင့် ခဏစောင့်ပေးပါ။")
                End If
                Panel3.Visible = False
            End If

        Catch ex As Exception
            With FrmNoData
                .data_ = ex.Message
                .ShowDialog()
            End With
            'MsgBox("Error : " & ex.Message)
        End Try
    End Sub
    Private Sub DataGridView2_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView2.CellDoubleClick
        Try
            txtBCode.Text = DataGridView2.CurrentRow.Cells(0).Value
            txtBCode.Focus()
        Catch ex As Exception
        End Try
        Panel3.Visible = False
    End Sub
    Private Sub DataGridView2_KeyDown(sender As Object, e As KeyEventArgs) Handles DataGridView2.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Try
                    txtBCode.Text = DataGridView2.CurrentRow.Cells(0).Value
                    txtBCode.Focus()
                Catch ex As Exception
                End Try
                Panel3.Visible = False
            Case Keys.Up
                If Panel3.Visible = True And DataGridView2.RowCount > 0 And DataGridView2.CurrentRow.Index = 0 Then
                    txtBCode.Focus()
                End If
        End Select
    End Sub
    Private Sub txtBCode_KeyDown(sender As Object, e As KeyEventArgs) Handles txtBCode.KeyDown
        Select Case e.KeyData
            Case Keys.F8
                If dt_Src.Rows.Count = 0 Then
                    With FrmNoData
                        .data_ = ("စာရင်းသွင်းရန် Data မရှိပါ")
                        .ShowDialog()
                    End With
                    Exit Sub
                End If

                Dim CName As String = ""
                With FrmYesNoDiaglo
                    .lblStatus.Text = "ကုန်သွင်းသူအမည် ထည့်မည်။"
                    .ShowDialog()
                    If .isYes Then
                        FrmPurchaseDraftPName.ShowDialog()
                        CName = FrmPurchaseDraftPName.txtSearch.Text
                    End If
                End With
                SaveDraft(CName)

            Case Keys.Enter
                NoItmBCode_BEnter()
            Case Keys.F1
                If dt_Src.Rows.Count = 0 Then
                    With FrmNoData
                        .data_ = ("စာရင်းသွင်းရန် Data မရှိပါ")
                        .ShowDialog()
                    End With
                    Exit Sub
                End If
                If Chk_Consig.Checked = True And is_Consigment = True Then
                    With FrmPurchaseByConsign
                        .txtTotal.Text = Tp(Purchase_SubTotal_ - Purchase_Dis_)
                        .txtDiscount.Text = Purchase_Dis_
                        '.txtCash.Text = Tp(Purchase_SubTotal_ - Purchase_Dis_)
                        .ShowDialog()
                    End With

                    Exit Sub
                Else
                    With FrmPurchaseByCash
                        .txtTotal.Text = Tp(Purchase_SubTotal_ - Purchase_Dis_)
                        .txtDiscount.Text = Purchase_Dis_
                        .txtCash.Text = Tp(Purchase_SubTotal_ - Purchase_Dis_)
                        .ShowDialog()
                    End With
                End If
            Case Keys.F7
                If dt_Src.Rows.Count = 0 Then
                    With FrmNoData
                        .data_ = ("စာရင်းသွင်းရန် Data မရှိပါ")
                        .ShowDialog()
                    End With
                    Exit Sub
                End If
                toCash()

            Case Keys.F3
                With frmFindStockNew
                    .StName = LoginStore
                    .ShowDialog()
                    txt_Barcode.Text = .SelectBCode
                End With
                Panel3.Hide()

            Case Keys.Down
                If Panel3.Visible = True And DataGridView2.RowCount > 0 Then
                    DataGridView2.Focus()
                    DataGridView2.Rows(0).Selected = True
                End If

            Case Keys.F10
                If dt_Src.Rows.Count = 0 Then
                    With FrmNoData
                        .data_ = ("စာရင်းသွင်းရန် Data မရှိပါ")
                        .ShowDialog()
                    End With
                    Exit Sub
                End If
                CashByBank(True)
        End Select
    End Sub
    Private Function ConsignItemCheck(ByVal getCgn As Integer) As String
        Dim isConsign As Integer = 0
        If Chk_Consig.Checked = True And is_Consigment = True Then
            isConsign = 1
        End If
        If getCgn <> isConsign Then
            If getCgn = 1 Then Return "Consign ပစ္စည်းကို စာရင်းသွင်းမရပါ။"
            If isConsign = 1 Then Return "Consign ပစ္စည်း မဟုတ်ပါသဖြင့် စာရင်းသွင်းမရပါ။"
        End If
        Return ""
    End Function
    Private Sub txt1Unit_TextChanged(sender As Object, e As EventArgs) Handles txt3Unit.TextChanged, txt2Unit.TextChanged, txt1Unit.TextChanged  ', txt4Unit.TextChanged
        txtQty.Text = Cal_PurchaseTotal(ChangeNumber(U1Qty_KeyEnter), ChangeNumber(U2Qty_KeyEnter), ChangeNumber(U3Qty_KeyEnter)) ', ChangeNumber(txtOQty4.Text))
    End Sub

    Private Function Cal_PurchaseTotal(ByVal q1 As Double, ByVal q2 As Double, ByVal q3 As Double) As Double ', ByVal q4 As Double) As Double
        Dim s1Q As Double = ChangeNumber(txt1Unit.Text)
        Dim s2Q As Double = ChangeNumber(txt2Unit.Text)
        Dim s3Q As Double = ChangeNumber(txt3Unit.Text)
        'Dim s4Q As Double = ChangeNumber(txt4Unit.Text)

        Dim u1TotalQ As Double = 0
        'အားလုံးကို unit 1 Qty ပြောင်းပြီး (အဝယ် ၁ မှာရှိတဲ့ unit 1 ပမာဏနှင့်မြောက်)
        If q1 > 0 And s1Q > 0 Then u1TotalQ += s1Q
        If q2 > 0 And s2Q > 0 Then u1TotalQ += (s2Q / q2)
        If q3 > 0 And s3Q > 0 Then u1TotalQ += (s3Q / (q2 * q3))
        'If q4 > 0 And s4Q > 0 Then u1TotalQ += (s4Q / (q2 * q3 * q4))
        Dim Rtn As Double = u1TotalQ / q1
        Return Rtn
    End Function
    Private Sub NoItmBCode_BEnter()
        If txtBCode.Text <> "" Then
            BCodeEnter = True
            Panel3.Visible = False
            Dim dt As DataTable
            Dim SCurrency As String = ""
            If SelectedCurrency <> "" Then SCurrency = SelectedCurrency
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("txtBCode") = txtBCode.Text
            jsonObject("LoginStore") = LoginStore
            jsonObject("SelectedCurrency") = SCurrency
            Dim jsonToSend As String = jsonObject.ToString()
            Try
                Me.Cursor = Cursors.WaitCursor
                Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Purchase/Purchase_NoItmBCode_BEnter", jsonToSend)
                Me.Cursor = Cursors.Arrow
                If api.Success Then
                    dt = api.Table
                Else
                    With FrmNoData
                        .data_ = (api.Message)
                        .ShowDialog()
                    End With
                    'MsgBox(api.Message)
                    Exit Sub
                End If


                'New Adding
                If dt.Rows.Count > 0 Then
                    Dim row As DataRow = dt.Rows(0)
                    Dim gRtn As String = ConsignItemCheck(row("isConsign"))
                    If gRtn <> "" Then
                        BCodeEnter = False
                        MessageBox.Show(gRtn)
                        Exit Sub
                    End If
                    cboItemName.Text = Convert.ToString(row("StockName"))
                    txtPPrice.Text = Math.Round(ChangeNumber(Convert.ToString(row("Price"))), 2).ToString()
                    ItSelected = True
                    BCodeEnter = True

                    _PUnit = Convert.ToString(row("UName"))
                    _SUnit = Convert.ToString(row("sUName"))
                    _Catg = Convert.ToString(row("Catg"))
                    isImei_ = ChangeNumber(Convert.ToString(row("isIMEI")))
                    _SubCatg = Convert.ToString(row("SubCatg"))
                    _BrdName = Convert.ToString(row("BrdnName"))
                    U1Qty_KeyEnter = ChangeNumber(Convert.ToString(row("u1Qty")))
                    U2Qty_KeyEnter = ChangeNumber(Convert.ToString(row("u2Qty")))
                    U3Qty_KeyEnter = ChangeNumber(Convert.ToString(row("u3Qty")))

                    lbl1Unit.Text = Convert.ToString(row("u1Name"))
                    lbl2Unit.Text = Convert.ToString(row("u2Name"))
                    lbl3Unit.Text = Convert.ToString(row("u3Name"))

                    txt1Unit.Text = "0"
                    txt2Unit.Text = "0"
                    txt3Unit.Text = "0"

                    _salePriceInfo = New PurchaseSalePriceInfo With {.Barcode = txtBCode.Text.Trim(), .ItemName = Convert.ToString(row("StockName")), .CrStd = CInt(ChangeNumber(Convert.ToString(row("CrStd")))),
                        .CurrencyText = If(ChangeNumber(Convert.ToString(row("CrStd"))) = 0, "Ks", SelectedCurrency),
        .U1Name = Convert.ToString(row("u1Name")),
        .U2Name = Convert.ToString(row("u2Name")),
        .U3Name = Convert.ToString(row("u3Name")),
        .U1Qty = U1Qty_KeyEnter,
        .U2Qty = U2Qty_KeyEnter,
        .U3Qty = U3Qty_KeyEnter}

                    If _salePriceInfo.CrStd = 0 Then
                        _salePriceInfo.U1SPrice1 = ChangeNumber(Convert.ToString(row("SPrice1")))
                        _salePriceInfo.U1SPrice2 = ChangeNumber(Convert.ToString(row("SPrice2")))
                        _salePriceInfo.U1SPrice3 = ChangeNumber(Convert.ToString(row("SPrice3")))
                        If _salePriceInfo.U2Name <> "" Then
                            _salePriceInfo.U2SPrice1 = ChangeNumber(Convert.ToString(row("Su2Price1")))
                            _salePriceInfo.U2SPrice2 = ChangeNumber(Convert.ToString(row("Su2Price2")))
                            _salePriceInfo.U2SPrice3 = ChangeNumber(Convert.ToString(row("Su2Price3")))
                        End If
                        If _salePriceInfo.U3Name <> "" Then
                            _salePriceInfo.U3SPrice1 = ChangeNumber(Convert.ToString(row("Su3Price1")))
                            _salePriceInfo.U3SPrice2 = ChangeNumber(Convert.ToString(row("Su3Price2")))
                            _salePriceInfo.U3SPrice3 = ChangeNumber(Convert.ToString(row("Su3Price3")))
                        End If
                    Else
                        _salePriceInfo.U1SPrice1 = ChangeNumber(Convert.ToString(row("FSPrice1")))
                        _salePriceInfo.U1SPrice2 = ChangeNumber(Convert.ToString(row("FSPrice2")))
                        _salePriceInfo.U1SPrice3 = ChangeNumber(Convert.ToString(row("FSPrice3")))
                        If _salePriceInfo.U2Name <> "" Then
                            _salePriceInfo.U2SPrice1 = ChangeNumber(Convert.ToString(row("FSu2Price1")))
                            _salePriceInfo.U2SPrice2 = ChangeNumber(Convert.ToString(row("FSu2Price2")))
                            _salePriceInfo.U2SPrice3 = ChangeNumber(Convert.ToString(row("FSu2Price3")))
                        End If
                        If _salePriceInfo.U3Name <> "" Then
                            _salePriceInfo.U3SPrice1 = ChangeNumber(Convert.ToString(row("FSu3Price1")))
                            _salePriceInfo.U3SPrice2 = ChangeNumber(Convert.ToString(row("FSu3Price2")))
                            _salePriceInfo.U3SPrice3 = ChangeNumber(Convert.ToString(row("FSu3Price3")))
                        End If
                    End If

                    'နောက်ဆက်တွဲ Qty Focus Logic ကို ဒီမှာဆက်ထားပါ
                    'If .Item("isNoStock") = 1 Then
                    If row("isNoStock") = 1 Then
                        txtQty.Text = "0"
                        If txtPPrice.Enabled = True Then
                            txtPPrice.SelectAll()
                            txtPPrice.Focus()
                            'ElseIf txtExpDay.Visible = True Then
                            '    txtExpDay.Focus()
                        ElseIf txtDiscountDgv.Enabled = True Then
                            txtDiscountDgv.SelectAll()
                            txtDiscountDgv.Focus()
                        Else
                            AddingtoPList()
                        End If
                    Else
                        txtQty.Enabled = True
                        If txtBCode.Text <> "" Then
                            txt1Unit.Focus()
                            'txtQty.Focus()
                        End If
                    End If
                End If
                'End Adding
                'If dt.Rows().Count > 0 Then
                '    With dt.Rows(0)
                '        'If .Item("CrStd") > 0 And SelectedCurrency = "" Then
                '        '    MsgBox("Barcode: " & txtBCode.Text & " သည် Currency ဖြင့် ရောင်းဈေးသတ်မှတ်ထားသည်။ Currency ရွေးချယ်ထားခြင်းမရှိသဖြင့် စာရင်းသွင်းမရပါ။")
                '        '    txtBCode.Text = ""
                '        '    txtBCode.Focus()
                '        '    Exit Sub
                '        'End If
                '        Dim gRtn As String = ConsignItemCheck(.Item("isConsign"))
                '        If gRtn <> "" Then
                '            MsgBox(gRtn)
                '            Exit Sub
                '        End If

                '        cboItemName.Text = .Item("StockName").ToString
                '        FrmPurchaseInSalePrice.cboItemName.Text = .Item("StockName").ToString

                '        txtPPrice.Text = Math.Round(ChangeNumber(dt.Rows(0).Item("Price")), 2)
                '        ItSelected = True

                '        _PUnit = .Item("UName")
                '        _SUnit = .Item("sUName")
                '        _Catg = .Item("Catg").ToString
                '        isImei_ = .Item("isIMEI")
                '        _SubCatg = .Item("SubCatg").ToString
                '        _BrdName = .Item("BrdnName").ToString

                '        U1Qty_KeyEnter = .Item("u1Qty")
                '        U2Qty_KeyEnter = .Item("u2Qty")
                '        U3Qty_KeyEnter = .Item("u3Qty")

                '        FrmPurchaseInSalePrice.txtBarcode.Text = txtBCode.Text
                '        FrmPurchaseInSalePrice.txtCrStd.Text = .Item("CrStd")
                '        FrmPurchaseInSalePrice.lblSaleU1.Text = U1Qty_KeyEnter & " " & .Item("u1Name").ToString
                '        FrmPurchaseInSalePrice.lblSaleU2.Text = U2Qty_KeyEnter & " " & .Item("u2Name").ToString
                '        FrmPurchaseInSalePrice.lblSaleU3.Text = U3Qty_KeyEnter & " " & .Item("u3Name").ToString

                '        lbl1Unit.Text = .Item("u1Name").ToString
                '        lbl2Unit.Text = .Item("u2Name").ToString
                '        lbl3Unit.Text = .Item("u3Name").ToString
                '        txt1Unit.Text = "0"
                '        txt2Unit.Text = "0"
                '        txt3Unit.Text = "0"

                '        If .Item("u2Name").ToString = "" Then
                '            SaleUnit_2_UI(False)
                '            FrmPurchaseInSalePrice.txtSPrice1_U2_Amt.Text = "0"
                '            FrmPurchaseInSalePrice.txtSPrice2_U2_Amt.Text = "0"
                '            FrmPurchaseInSalePrice.txtSPrice3_U2_Amt.Text = "0"
                '        Else
                '            SaleUnit_2_UI(True)
                '        End If
                '        If .Item("u3Name").ToString = "" Then
                '            SaleUnit_3_UI(False)
                '            FrmPurchaseInSalePrice.txtSPrice1_U3_Amt.Text = "0"
                '            FrmPurchaseInSalePrice.txtSPrice2_U3_Amt.Text = "0"
                '            FrmPurchaseInSalePrice.txtSPrice3_U3_Amt.Text = "0"
                '        Else
                '            SaleUnit_3_UI(True)
                '        End If
                '        'New ############################
                '        If .Item("CrStd") = 0 Then
                '            SetCurrency("Ks")
                '            If .Item("u1Name").ToString <> "" Then
                '                FrmPurchaseInSalePrice.txtSPrice1_U1_Amt.Text = dt.Rows(0).Item("SPrice1")
                '                FrmPurchaseInSalePrice.txtSPrice2_U1_Amt.Text = dt.Rows(0).Item("SPrice2")
                '                FrmPurchaseInSalePrice.txtSPrice3_U1_Amt.Text = dt.Rows(0).Item("SPrice3")
                '                If .Item("u2Name").ToString <> "" Then
                '                    FrmPurchaseInSalePrice.txtSPrice1_U2_Amt.Text = dt.Rows(0).Item("Su2Price1")
                '                    FrmPurchaseInSalePrice.txtSPrice2_U2_Amt.Text = dt.Rows(0).Item("Su2Price2")
                '                    FrmPurchaseInSalePrice.txtSPrice3_U2_Amt.Text = dt.Rows(0).Item("Su2Price3")
                '                End If

                '                If .Item("u3Name").ToString <> "" Then
                '                    FrmPurchaseInSalePrice.txtSPrice1_U2_Amt.Text = dt.Rows(0).Item("Su3Price1")
                '                    FrmPurchaseInSalePrice.txtSPrice2_U3_Amt.Text = dt.Rows(0).Item("Su3Price2")
                '                    FrmPurchaseInSalePrice.txtSPrice3_U2_Amt.Text = dt.Rows(0).Item("Su3Price3")
                '                End If
                '            End If
                '        Else
                '            SetCurrency(SelectedCurrency)
                '            If .Item("u1Name").ToString <> "" Then
                '                FrmPurchaseInSalePrice.txtSPrice1_U1_Amt.Text = dt.Rows(0).Item("FSPrice1")
                '                FrmPurchaseInSalePrice.txtSPrice2_U1_Amt.Text = dt.Rows(0).Item("FSPrice2")
                '                FrmPurchaseInSalePrice.txtSPrice3_U1_Amt.Text = dt.Rows(0).Item("FSPrice3")
                '                If .Item("u2Name").ToString <> "" Then
                '                    FrmPurchaseInSalePrice.txtSPrice1_U2_Amt.Text = dt.Rows(0).Item("FSu2Price1")
                '                    FrmPurchaseInSalePrice.txtSPrice2_U2_Amt.Text = dt.Rows(0).Item("FSu2Price2")
                '                    FrmPurchaseInSalePrice.txtSPrice3_U2_Amt.Text = dt.Rows(0).Item("FSu2Price3")
                '                End If

                '                If .Item("u3Name").ToString <> "" Then
                '                    FrmPurchaseInSalePrice.txtSPrice1_U2_Amt.Text = dt.Rows(0).Item("FSu3Price1")
                '                    FrmPurchaseInSalePrice.txtSPrice2_U3_Amt.Text = dt.Rows(0).Item("FSu3Price2")
                '                    FrmPurchaseInSalePrice.txtSPrice3_U2_Amt.Text = dt.Rows(0).Item("FSu3Price3")
                '                End If
                '            End If
                '        End If

                '        'End ############################
                '        If .Item("isNoStock") = 1 Then
                '            txtQty.Text = "0"
                '            If txtPPrice.Enabled = True Then
                '                txtPPrice.SelectAll()
                '                txtPPrice.Focus()
                '                'ElseIf txtExpDay.Visible = True Then
                '                '    txtExpDay.Focus()
                '            ElseIf txtDiscountDgv.Enabled = True Then
                '                txtDiscountDgv.SelectAll()
                '                txtDiscountDgv.Focus()
                '            Else
                '                AddingtoPList()
                '            End If
                '        Else
                '            txtQty.Enabled = True
                '            If txtBCode.Text <> "" Then
                '                txt1Unit.Focus()
                '                'txtQty.Focus()
                '            End If
                '        End If
                '    End With
                'Else
                '    txtClrs()
                '    With FrmNoData
                '        .data_ = ("ကုန်ပစ္စည်းစာရင်းသွင်းထားခြင်းမရှိပါ။")
                '        .ShowDialog()
                '    End With
                '    'MsgBox("ကုန်ပစ္စည်းစာရင်းသွင်းထားခြင်းမရှိပါ။")
                '    txtBCode.Text = ""
                '    'FrmStockRegister.ShowDialog()
                '    'txtBCode.Focus()
                'End If
            Catch ex As Exception
                Me.Cursor = Cursors.Arrow
            End Try

        Else
            txtClrs()
            With FrmNoData
                .data_ = ("ကုန်ပစ္စည်းစာရင်းသွင်းထားခြင်းမရှိပါ။")
                .ShowDialog()
            End With
            'MsgBox("ကုန်ပစ္စည်းစာရင်းသွင်းထားခြင်းမရှိပါ။")
            txtBCode.Text = ""
            txtBCode.Focus()
        End If
    End Sub
    Private Sub SetCurrency(ByVal s As String)
        With FrmPurchaseInSalePrice
            .lblKsSale1_U3.Text = s
            .lblKsSale2_U3.Text = s
            .lblKsSale3_U3.Text = s
        End With
    End Sub
    Private Sub txtPPrice_TextChanged(sender As Object, e As EventArgs) Handles txtPPrice.TextChanged
        Dim BPrice As Double = ChangeNumber(txtPPrice.Text)
        Dim UnitCostPerPrice As Double = ChangeNumber(txtUnitCostPerPrice.Text)
        Dim UnitCost As Double = BPrice + UnitCostPerPrice
        txtUnitCost.Text = Tp(UnitCost)
        txtTotalDgv.Text = Tp((UnitCost - ChangeNumber(txtDiscountDgv.Text)) * ChangeNumber(txtQty.Text))
    End Sub
    'Public Sub AddingtoPList()
    '    If BCodeEnter = False Then
    '        With FrmWarrningDialog
    '            .lblData.Text = "ကုန်ပစ္စည်းစာရင်းသွင်းထားခြင်းမရှိပါ။"
    '            .ShowDialog()
    '        End With

    '        txtBCode.Focus()
    '        Exit Sub
    '    End If

    '    If String.IsNullOrWhiteSpace(txtBCode.Text) Then
    '        With FrmNoData
    '            .data_ = "Barcode ထည့်ပါ။"
    '            .ShowDialog()
    '        End With
    '        Exit Sub
    '    End If

    '    If String.IsNullOrWhiteSpace(cboItemName.Text) Then
    '        With FrmNoData
    '            .data_ = "Fill Data Complete!"
    '            .ShowDialog()
    '        End With
    '        Exit Sub
    '    End If

    '    Dim qty As Double = ChangeNumber(txtQty.Text)
    '    CurrentSelectedRow = Nothing
    '    Using frm As New FrmPurchaseInSalePrice(Me, qty)
    '        If frm.ShowDialog(Me.FindForm()) = DialogResult.OK Then
    '            txtBCode.Enabled = True
    '            txtQty.Enabled = True
    '            txtClrs()
    '            BCodeEnter = False
    '            txtBCode.Text = ""
    '            txtTotalDgv.Text = ""
    '            txtDiscountDgv.Text = ""
    '            chkFoc.Checked = False
    '            txtBCode.Focus()
    '        End If
    '    End Using

    'End Sub
    Public Sub AddingtoPList()

        If Not BCodeEnter Then
            MessageBox.Show("ကုန်ပစ္စည်းစာရင်းသွင်းထားခြင်းမရှိပါ။")
            txtBCode.Focus()
            Exit Sub
        End If

        If String.IsNullOrWhiteSpace(txtBCode.Text) Then
            MessageBox.Show("Barcode ထည့်ပါ။")
            txtBCode.Focus()
            Exit Sub
        End If

        If String.IsNullOrWhiteSpace(cboItemName.Text) Then
            MessageBox.Show("Fill Data Complete!")
            Exit Sub
        End If

        If _salePriceInfo Is Nothing Then
            MessageBox.Show("အရောင်းဈေးအချက်အလက် မရရှိသေးပါ။ Barcode ကို ပြန် Enter နှိပ်ပါ။")
            txtBCode.Focus()
            Exit Sub
        End If

        Dim qty As Double = ChangeNumber(txtQty.Text)

        _salePriceInfo.PPrice = ChangeNumber(txtPPrice.Text)
        _salePriceInfo.UnitCostPercent = ChangeNumber(txtUnitCostPer.Text) ' _unitCostPercent

        CurrentSelectedRow = Nothing
        Using frm As New FrmPurchaseInSalePrice(Me, qty, _salePriceInfo)
            If frm.ShowDialog(Me.FindForm()) = DialogResult.OK Then
                txtBCode.Enabled = True
                txtQty.Enabled = True
                txtClrs()
                BCodeEnter = False
                _salePriceInfo = Nothing
                txtBCode.Text = ""
                txtTotalDgv.Text = ""
                txtDiscountDgv.Text = ""
                chkFoc.Checked = False
                txtBCode.Focus()
            End If
        End Using

    End Sub
    Private Sub txtQty_KeyDown(sender As Object, e As KeyEventArgs) Handles txt3Unit.KeyDown, txt2Unit.KeyDown, txt1Unit.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                If BCodeEnter = False Then
                    With FrmWarrningDialog
                        .lblData.Text = "Barcode ထည့်ပြီး Enter နိပ်ရမည်"
                        .ShowDialog()
                    End With
                    'MessageBox.Show("Barcode ထည့်ပြီး Enter နိပ်ရမည်", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    txtBCode.Focus()
                ElseIf txtPPrice.Enabled = True Then
                    txtPPrice.SelectAll()
                    txtPPrice.Focus()
                    'ElseIf txtExpDay.Visible = True Then
                    '    txtExpDay.Focus()
                ElseIf txtDiscountDgv.Enabled = True Then
                    txtDiscountDgv.SelectAll()
                    txtDiscountDgv.Focus()
                Else
                    AddingtoPList()
                End If
        End Select
    End Sub
    Private Sub txtSPrice1_KeyDown(sender As Object, e As KeyEventArgs) Handles txtPPrice.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                If BCodeEnter = False Then
                    With FrmWarrningDialog
                        .lblData.Text = "Barcode ထည့်ပြီး Enter နိပ်ရမည်"
                        .ShowDialog()
                    End With
                    'MessageBox.Show("Barcode ထည့်ပြီး Enter နိပ်ရမည်", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    txtBCode.Focus()
                    'ElseIf txtExpDay.Visible = True Then
                    '    txtExpDay.Focus()
                ElseIf txtDiscountDgv.Enabled = True Then
                    txtDiscountDgv.SelectAll()
                    txtDiscountDgv.Focus()
                Else
                    AddingtoPList()
                End If
        End Select
    End Sub
    Private Sub txtDiscountDgv_KeyDown(sender As Object, e As KeyEventArgs) Handles txtDiscountDgv.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                If BCodeEnter = False Then
                    With FrmWarrningDialog
                        .lblData.Text = "Barcode ထည့်ပြီး Enter နိပ်ရမည်"
                        .ShowDialog()
                    End With
                    'MessageBox.Show("Barcode ထည့်ပြီး Enter နိပ်ရမည်", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    txtBCode.Focus()
                Else
                    AddingtoPList()
                End If
        End Select
    End Sub
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles pnlNext.Click, lblNext.Click, picNext.Click

        If BCodeEnter = False Then
            With FrmWarrningDialog
                .lblData.Text = "Barcode ထည့်ပြီး Enter နိပ်ရမည်"
                .ShowDialog()
            End With
            txtBCode.Focus()
        End If

        With FrmPurchaseInSalePrice
            .txtPPrice.Text = txtPPrice.Text
            .txtUnitCost.Text = txtUnitCost.Text
            .ShowDialog()
        End With

        'If BCodeEnter = False Then
        '    With FrmWarrningDialog
        '        .lblData.Text = "Barcode ထည့်ပြီး Enter နိပ်ရမည်"
        '        .ShowDialog()
        '    End With
        '    'MessageBox.Show("Barcode ထည့်ပြီး Enter နိပ်ရမည်", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        '    txtBCode.Focus()
        'Else
        AddingtoPList()
        'End If
    End Sub
    Private Function VrInSupData() As Array
        Dim ds As New DataSet
        Dim rtn() As String
        ReDim rtn(3)
        Dim qry As String = "Select SName,PhNo,Address  from TblSProfile Where AID = '" & CustID & "' LIMIT 1"
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter(qry, con_off)
        da.Fill(ds, "E")
        If ds.Tables("E").Rows.Count > 0 Then
            rtn(0) = ds.Tables("E").Rows(0).Item("PhNo").ToString
            rtn(1) = ds.Tables("E").Rows(0).Item("Address").ToString
            rtn(2) = ds.Tables("E").Rows(0).Item("SName").ToString
        Else
            rtn(0) = ""
            rtn(1) = ""
            rtn(2) = ""
        End If
        Return rtn
    End Function

    Public Sub CashSave(ByVal Prt_ As Boolean, ByVal CashTp As String, ByVal CAmt As Double, ByVal BAmt As Double, ByVal isOpeningStock As Boolean)
        If dt_Src.Rows.Count = 0 Then
            With FrmNoData
                .data_ = ("စာရင်းသွင်းရန် Data မရှိပါ")
                .ShowDialog()
            End With
            'MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
            Exit Sub
        End If
        If isOpeningStock Then
            CustName = ""
            CustID = 0
            ConsigID = 0
        End If
        'ဒီနေရာမှာ စစ်ရန်
        If Chk_Consig.Checked Then
            If ConsigID = 0 Or CustID = 0 Then
                With FrmNoData
                    .data_ = ("Consigment ပစ္စည်းများ စာရင်းသွင်းရန်အတွက် Consigment supplier ရွေးချယ်ပါ။")
                    .ShowDialog()
                End With
                'MsgBox("Consigment ပစ္စည်းများ စာရင်းသွင်းရန်အတွက် Consigment supplier ရွေးချယ်ပါ။")
                Exit Sub
            End If
        Else
            If ConsigID <> 0 Then
                With FrmNoData
                    .data_ = ("Consigment supplier ရွေးချယ်ထားသဖြင့် စာရင်းသွင်းမရပါ။")
                    .ShowDialog()
                End With
                'MsgBox("Consigment supplier ရွေးချယ်ထားသဖြင့် စာရင်းသွင်းမရပါ။")
                Exit Sub
            End If
        End If
        Dim supDta() As String = VrInSupData()
        Dim pAdd As String = supDta(1)
        Dim pPh As String = supDta(0)
        Dim pName As String = supDta(2)

        Dim PayAmt As Double = ChangeNumber(lbl_Total.Text)
        'Dim pName As String = "" ' ဒီ နေရာကိုပြန်ထည့်ရန် lbl_CustomerName.Text
        'New Adding 
        Dim S_Total As Double = Purchase_SubTotal_ ' ChangeNumber(FrmPurchaseDiscount.lblSubTotal.Text)
        Dim D_Amt As Double = Purchase_Dis_ ' ChangeNumber(FrmPurchaseDiscount.txtDiscount.Text)
        Dim foc_ As Double = Purchase_FOC_ 'ChangeNumber(FrmPurchaseSupplier.txtFOC.Text)
        Dim Lbl_P() As String
        ReDim Lbl_P(9)
        Lbl_P(0) = Vr_Footer_SubTotal
        Lbl_P(1) = Vr_Footer_Dis
        Lbl_P(2) = Vr_Footer_FOC
        Lbl_P(3) = ""
        Lbl_P(4) = Vr_Footer_Total
        Lbl_P(5) = Vr_Footer_Ca_Cash
        Lbl_P(6) = ""
        Lbl_P(7) = ""
        Lbl_P(8) = ""
        Lbl_P(9) = ""

        VouFooterList = New List(Of Tuple(Of String, String, Boolean))()
        VouFooterList.Add(Tuple.Create(Vr_Footer_SubTotal, Tp(S_Total + foc_), False))
        If Tp(D_Amt) <> "0" Then VouFooterList.Add(Tuple.Create(Vr_Footer_Dis, Tp(D_Amt), False))
        If foc_ <> "0" Then VouFooterList.Add(Tuple.Create(Vr_Footer_FOC, Tp(foc_), False))
        VouFooterList.Add(Tuple.Create(Vr_Footer_Total, Tp(PayAmt), True))
        VouFooterList.Add(Tuple.Create(Vr_Footer_Ca_Cash, Tp(PayAmt), False))

        Dim Lbl_Dta() As String
        ReDim Lbl_Dta(9)
        Lbl_Dta(0) = Tpc(S_Total)
        Lbl_Dta(1) = Tpc(D_Amt)
        Lbl_Dta(2) = Tpc(foc_)
        Lbl_Dta(3) = Tpc(0)
        Lbl_Dta(4) = Tpc(PayAmt)
        Lbl_Dta(5) = Tpc(PayAmt) '"Cash_Show
        Lbl_Dta(6) = "0"
        Lbl_Dta(7) = "0"
        Lbl_Dta(8) = "0"
        Lbl_Dta(9) = "0"

        Dim V_lbl() As String
        ReDim V_lbl(11)
        V_lbl(0) = pName 'CName
        V_lbl(1) = pAdd
        V_lbl(2) = pPh
        V_lbl(3) = ""
        V_lbl(4) = LoginDate & ": " & TimeOfDay()
        V_lbl(5) = Selected_SalePerson ' LoginUser
        V_lbl(6) = "Purchase"
        V_lbl(7) = ""
        V_lbl(8) = ""
        V_lbl(9) = ""
        V_lbl(10) = ""
        'End
        Dim isPurchacing As Boolean = True
        If isOpeningStock Then
            isPurchacing = False
        End If
        'If isAppInRealWorkflow = False And FrmPurchaseOption.chkOpening.Checked = True Then
        '    isPurchacing = False
        'End If
        SaveToPurchase(0, CashTp, Prt_, Lbl_P, Lbl_Dta, V_lbl, CAmt, BAmt, isPurchacing, 0, 0)
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        If BCodeEnter = False Then
            With FrmWarrningDialog
                .lblData.Text = "Barcode ထည့်ပြီး Enter နိပ်ရမည်"
                .ShowDialog()
            End With
            txtBCode.Focus()
        End If

        With FrmPurchaseInSalePrice
            .txtPPrice.Text = txtPPrice.Text
            .txtUnitCost.Text = txtUnitCost.Text
            .ShowDialog()
        End With
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles pnlShipCost.Click
        FrmShippingCost.ShowDialog()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If dt_Src.Rows.Count = 0 Then
            With FrmNoData
                .data_ = ("စာရင်းသွင်းရန် Data မရှိပါ")
                .ShowDialog()
            End With
            Exit Sub
        End If

        If Chk_Consig.Checked = True And is_Consigment = True Then
            With FrmPurchaseByConsign
                .txtTotal.Text = Tp(Purchase_SubTotal_ - Purchase_Dis_)
                .txtDiscount.Text = Purchase_Dis_
                .ShowDialog()
            End With

            Exit Sub
        Else
            With FrmPurchaseByCash
                .txtTotal.Text = Tp(Purchase_SubTotal_ - Purchase_Dis_)
                .txtDiscount.Text = Purchase_Dis_
                .txtCash.Text = Tp(Purchase_SubTotal_ - Purchase_Dis_)
                .ShowDialog()
            End With
        End If
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        If dt_Src.Rows.Count = 0 Then
            'MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
            With FrmNoData
                .data_ = ("စာရင်းသွင်းရန် Data မရှိပါ")
                .ShowDialog()
            End With
            Exit Sub
        End If
        CashByBank(True)
    End Sub
    Public Sub CashByBank(ByVal Pt_ As Boolean)
        If Chk_PurByCury.Checked Then
            With FrmNoData
                .data_ = ("Currency ဖြင့် အဝယ်ပစ္စည်းများကို အကြွေးဖြင့်စာရင်းသွင်းမရပါ။")
                .ShowDialog()
            End With
            Exit Sub
        End If

        Dim CAmt_ As Double = 0
        Dim BAmt_ As Double = 0
        Dim CashTp_ As String = "CASH"
        Dim PayAmt As Double = Purchase_SubTotal_ - Purchase_Dis_ ' ChangeNumber(lbl_Total.Text)
        With FrmPurchaseByBank
            .txtSubTotal.Text = Tp(Purchase_SubTotal_)
            .txtDiscount.Text = Tp(Purchase_Dis_)
            .txtTotal.Text = PayAmt
            .txtBankAmt.Text = PayAmt
            .ShowDialog()
        End With

    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click

        Dim btnScreenPos As Point = Button6.PointToScreen(Point.Empty)
        Dim btnParentPos As Point = MstSaleOption.Parent.PointToClient(btnScreenPos)

        'Button နှင့် Panel ညာဘက်အစွန်းတန်းမယ်
        MstSaleOption.Left = btnParentPos.X + Button6.Width - MstSaleOption.Width

        'Button အပေါ်မှာ ကပ်မယ်
        MstSaleOption.Top = btnParentPos.Y - MstSaleOption.Height

        MstSaleOption.Visible = Not MstSaleOption.Visible
        MstSaleOption.BringToFront()

        'Dim x_ As Integer = Button6.Location.X
        'Dim y_ As Integer = Button6.Location.Y
        'MstSaleOption.Left = x_ + 100
        'MstSaleOption.Top = y_ - MstSaleOption.Height
        MstSaleOption.Show()
    End Sub
    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        If dt_Src.Rows.Count = 0 Then
            With FrmNoData
                .data_ = ("စာရင်းသွင်းရန် Data မရှိပါ")
                .ShowDialog()
            End With
            Exit Sub
        End If
        toCash()
    End Sub

    Public Function GetVrNo(ByVal p As Boolean)
        Dim rtn() As String
        ReDim rtn(1)
        Dim CaNo As String = ""
        If LoginStore.Count > 1 Then
            CaNo = LoginStore.Substring(0, 1)
        Else
            CaNo = LoginStore
        End If
        Dim AcNo As String = ""
        If RegAcNo.Count > 1 Then
            AcNo = RegAcNo.Substring(0, 1)
        Else
            AcNo = RegAcNo
        End If
        Dim StVr As Integer = 1
        Try
            Dim get2() As String = GetData2valFromApi(HttpPrefix & "/api/Purchase/GetVrNo/" & DbName & "/" & RegKey)
            StVr = ChangeNumber(get2(0)) + 1
            LoginDate = get2(1)
        Catch ex As Exception

        End Try
        Dim pre As String = "p." & LoginDate.ToString("yyyy-MM-dd")
        If p = False Then
            pre = "Opening - "
        End If
        rtn(0) = pre & "." & AcNo & "." & Now.TimeOfDay.Hours & Now.TimeOfDay.Minutes & Now.TimeOfDay.Seconds & "." & CaNo & "." & StVr
        rtn(1) = StVr
        Return rtn
    End Function
    Public Sub SaveToPurchase(ByVal isCreditPurchase As Integer, ByVal CashType As String,
                              ByVal Prt As Boolean, ByVal P_lbl() As String, ByVal P_Dta() As String,
                              ByVal P_Vr() As String, ByVal CashAmt As Double, ByVal BankAmt As Double,
                              ByVal isAppInRW As Boolean, ByVal _NetCrdPurchaseAmt As Double, ByVal isConsign As Integer)
        Try
            'Dim isConsign As Integer = 0
            'If UC_POut2.Chk_Consig.Checked = True And is_Consigment = True Then
            '    If isCreditPurchase = 0 And ConsigID = 1 Then
            '        isConsign = 1
            '    Else
            '        MsgBox("Consigment Supplier ရွေးချယ်ပါ။")
            '        'OpenSupplier() frmPurchaseByConsign.ShowDiaglog
            '        Exit Sub
            '    End If
            'End If

            If is_ImeiUsed = True Then
                For i As Integer = 0 To dt_Src.Rows.Count - 1
                    With dt_Src.Rows(i)
                        If .Item("IMEI_List").ToString <> "" Then
                            Dim imei() As String = .Item("IMEI_List").ToString.Split("£")
                            Dim Qty As Double = .Item("Qty")
                            If (imei.Count - 1) <> Qty Then
                                With FrmNoData
                                    .data_ = ("ဖုန်းအရေအတွက်နှင့် IMEI အရေအတွက် မတူပါ။ အမည်၊ " & dt_Src.Rows(i).Item("StockName").ToString)
                                    .ShowDialog()
                                End With
                                'MsgBox("ဖုန်းအရေအတွက်နှင့် IMEI အရေအတွက် မတူပါ။ အမည်၊ " & .Item("StockName").ToString)
                                Exit Sub
                            End If
                        Else
                            If .Item("isIMEI") = 1 Then
                                With FrmNoData
                                    .data_ = ("IMEI သတ်မှတ်ထားသော Stock ဖြစ်သည်။ အမည်၊ " & dt_Src.Rows(i).Item("StockName").ToString & " ကို IMEI ထည့်သွင်းရမည်။")
                                    .ShowDialog()
                                End With
                                'MsgBox("IMEI သတ်မှတ်ထားသော Stock ဖြစ်သည်။ အမည်၊ " & .Item("StockName").ToString & " ကို IMEI ထည့်သွင်းရမည်။")
                                Exit Sub
                            End If
                        End If
                    End With
                Next
            End If

            Dim g() As String = GetVrNo(isAppInRW)
            P_Vr(3) = g(0)
            Dim VrAID As Integer = ChangeNumber(g(1))
            Dim orderListnew As New List(Of Dictionary(Of String, String))()
            Dim jsonObjectnew As New JObject()
            For Each row As DataRow In dt_Src.Rows
                Dim map As New Dictionary(Of String, String)()
                map("UName") = row("UName").ToString()
                map("sUName") = row("sUName").ToString()
                map("Barcode") = row("Barcode").ToString()
                map("BPrice") = row("BPrice").ToString()
                map("BDis") = row("BDis").ToString()
                map("IMEI_List") = row("IMEI_List").ToString()
                map("CrStd") = row("CrStd").ToString()
                map("Qty") = row("Qty").ToString()
                map("SPrice1") = row("SPrice1").ToString()
                map("SPrice2") = row("SPrice2").ToString()
                map("SPrice3") = row("SPrice3").ToString()
                map("Su2Price1") = row("Su2Price1").ToString()
                map("Su2Price2") = row("Su2Price2").ToString()
                map("Su2Price3") = row("Su2Price3").ToString()
                map("Su3Price1") = row("Su3Price1").ToString()
                map("Su3Price2") = row("Su3Price2").ToString()
                map("Su3Price3") = row("Su3Price3").ToString()
                map("Su4Price1") = row("Su4Price1").ToString()
                map("Su4Price2") = row("Su4Price2").ToString()
                map("Su4Price3") = row("Su4Price3").ToString()
                map("Store") = row("Store").ToString()
                map("ExpDate") = row("ExpDate").ToString()
                map("StockName") = row("StockName").ToString()
                map("Catg") = row("Catg").ToString()
                map("Remark") = row("Remark").ToString()
                map("SubCatg") = row("SubCatg").ToString()
                map("BrdnName") = row("BrdnName").ToString()
                map("FifoQty") = row("Qty").ToString()
                map("isFOC") = row("isFOC").ToString()
                map("BDis") = row("BDis").ToString()
                orderListnew.Add(map)
            Next
            jsonObjectnew("SelectedCurrency") = SelectedCurrency
            jsonObjectnew("is_ImeiUsed") = is_ImeiUsed
            jsonObjectnew("RegKey") = RegKey
            jsonObjectnew("is_ExpiredUsed") = is_ExpiredUsed
            jsonObjectnew("isCreditPurchase") = isCreditPurchase
            jsonObjectnew("LoginDate") = LoginDate.ToString("yyyy-MM-dd")
            jsonObjectnew("VrAID") = VrAID
            jsonObjectnew("CustID") = CustID
            jsonObjectnew("CashType") = CashType
            jsonObjectnew("Selected_SalePerson") = Selected_SalePerson
            jsonObjectnew("LoginCashAccount") = LoginCashAccount
            jsonObjectnew("LoginUser") = RegAcNo
            jsonObjectnew("LoginStore") = LoginStore
            jsonObjectnew("isConsign") = isConsign
            jsonObjectnew("CashAmt") = CashAmt
            jsonObjectnew("BankAmt") = BankAmt
            jsonObjectnew("_NetCrdPurchaseAmt") = _NetCrdPurchaseAmt
            jsonObjectnew("Currency_Rate") = Currency_Rate
            jsonObjectnew("Machinetype") = "Pc"
            jsonObjectnew("isAppInRealWorkflow") = isAppInRW ' isAppInRealWorkflow
            jsonObjectnew("RegAcNo") = RegAcNo

            Dim P_lbllist As New List(Of Dictionary(Of String, String))()
            Dim P_Dtalist As New List(Of Dictionary(Of String, String))()
            Dim P_Vrlist As New List(Of Dictionary(Of String, String))()
            For Each lbl As String In P_lbl
                Dim dict As New Dictionary(Of String, String)()
                dict("Label") = lbl
                P_lbllist.Add(dict)
            Next
            For Each lbl As String In P_Dta
                Dim dict As New Dictionary(Of String, String)()
                dict("Label") = lbl
                P_Dtalist.Add(dict)
            Next
            For Each lbl As String In P_Vr
                Dim dict As New Dictionary(Of String, String)()
                dict("Label") = lbl
                P_Vrlist.Add(dict)
            Next
            jsonObjectnew("P_lbllist") = JArray.FromObject(P_lbllist)
            jsonObjectnew("P_Dtalist") = JArray.FromObject(P_Dtalist)
            jsonObjectnew("P_Vrlist") = JArray.FromObject(P_Vrlist)
            jsonObjectnew("address") = JArray.FromObject(orderListnew)
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Me.Cursor = Cursors.WaitCursor
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/SaveToPurchase_2", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    If Prt Then
                        AddToVrDGV()
                        Global_Print(P_lbl, P_Dta, P_Vr, x_CrPrintPreview, x_PrinterName, x_CrPrintVrSize, P_Vr(0), 1, x_CrPrintStyle, x_VrInDis)
                    End If
                    Me.Cursor = Cursors.Arrow
                    Dgv.Rows.Clear()
                    dt_Src.Rows.Clear()
                    ChkCurrencyAndConsignEnable()
                    lbl_CurySign.Text = "Ks"
                    'txtClrs_1()
                    CustID = 0
                    ConsigID = 0
                    CustName = ""
                    If is_Consigment Then Chk_Consig.Checked = False
                    If Std_Currency <> "" Then Chk_PurByCury.Checked = False
                End If
                With FrmComplete
                    .lblData.Text = responseDictnew("message").ToString()
                    .ShowDialog()
                End With
                'MsgBox(responseDictnew("message").ToString())
            End If
        Catch ex As Exception
        End Try
        Me.Cursor = Cursors.Arrow
    End Sub
    Private Sub AddToVrDGV()
        Prt_Vr_DGV_2.Rows.Clear()
        'For j = 0 To Dgv.RowCount - 1
        Dim j As Integer = 0
        For Each row As DataRow In dt_Src.Rows
            With Dgv.Rows(j)
                Prt_Vr_DGV_2.Rows.Add()
                Prt_Vr_DGV_2.Rows(j).Cells(0).Value = j + 1 ' .Cells(0).Value
                Prt_Vr_DGV_2.Rows(j).Cells(1).Value = row("StockName").ToString() ' .Cells(2).Value
                Prt_Vr_DGV_2.Rows(j).Cells(2).Value = row("Qty").ToString() & " " & row("UName").ToString() ' .Cells(3).Value & " " & .Cells(11).Value.ToString 'Qty pUnit
                Prt_Vr_DGV_2.Rows(j).Cells(3).Value = Tp(row("BPrice")) ' Tpc(.Cells(4).Value) ' price
                Prt_Vr_DGV_2.Rows(j).Cells(5).Value = Tp(row("BDis")) 'Tpc(.Cells(9).Value) 'Dis Adding
                Prt_Vr_DGV_2.Rows(j).Cells(4).Value = Tp(row("Total")) 'Tpc(.Cells(10).Value) 'total
                Prt_Vr_DGV_2.Rows(j).Cells(6).Value = row("UName").ToString() ' .Cells(11).Value.ToString 'P Unit
                j += 1
            End With
        Next
    End Sub
    Public Sub Cal_Total()
        Dim Total_ As Double = 0
        Dim Dis_ As Double = 0
        Dim Qty_ As Double = 0
        Dim Foc_ As Double = 0

        For j As Integer = 0 To dt_Src.Rows.Count - 1
            With dt_Src.Rows(j)
                If .Item("isFOC") = 1 Then
                    Foc_ += .Item("Qty") * .Item("BPrice")
                Else
                    Total_ += .Item("Qty") * .Item("BPrice")
                    Dis_ += .Item("Qty") * .Item("BDis")
                End If
                Qty_ += .Item("Qty")
            End With
        Next
        lbl_Total.Text = Tp(Total_ - Dis_)
        'UC_POut2.lbl_SubTotal.Text = Tp(Total_ - Dis_)
        lbl_Qty.Text = Tp(Qty_)

        Purchase_SubTotal_ = Total_
        Purchase_Dis_ = Dis_
        Purchase_FOC_ = Foc_
        'FrmPurchaseDiscount.lblSubTotal.Text = Tp(Total_)
        'FrmPurchaseDiscount.txtDiscount.Text = Tp(Dis_)
        'FrmPurchaseSupplier.txtSubTotal.Text = Tp(Total_)
        'FrmPurchaseSupplier.txtDiscount.Text = Tp(Dis_)
        'FrmPurchaseSupplier.txtFOC.Text = Tp(Foc_)
    End Sub

    Private Function CkDownToSqLite() As String
        Dim pName As String = "Cloud_Sqlite_DefineStore"
        Dim psList() As Process
        Try
            psList = Process.GetProcesses()
            For Each p As Process In psList
                If (pName = p.ProcessName) Then
                    Return "Cloud မှ Data များ Local Database အတွင်း Download လုပ်နေသောကြောင့် ခဏစောင့်ပေးပါ။"
                    '  Exit Sub
                End If
            Next p
        Catch ex As Exception
            Return ""
        End Try
        Return ""
        ' MsgBox("Barcode အား Register ထည့်သွင်းထားခြင်းမရှိပါ သို့မဟုတ် Refesh ကိုနိပ်ပါ!")
    End Function

    Private Sub ToolStripMenuItem11_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem11.Click
        If Chk_Consig.Checked = True Then
            With FrmNoData
                .data_ = ("Consign ဖြင့်စာရင်းသွင်းရန်ပြုလုပ်ထားသဖြင့် စာရင်းဖွင့်စာရင်းသွင်းမရပါ။")
                .ShowDialog()
            End With
            Exit Sub
        End If
        If dt_Src.Rows.Count = 0 Then
            With FrmNoData
                .data_ = ("စာရင်းသွင်းရန် Data မရှိပါ")
                .ShowDialog()
            End With
            'MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
            Exit Sub
        End If
        Dim PayAmt As Double = ChangeNumber(lbl_Total.Text)
        CashSave(False, "CASH", PayAmt, 0, True)
    End Sub
    Private Sub ToolStripMenuItem31_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem31.Click
        With frmFindStockNew
            .StName = LoginStore
            .ShowDialog()
            txt_Barcode.Text = .SelectBCode
        End With
    End Sub
    Private Sub ToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem1.Click
        Dim CName As String = ""
        With FrmYesNoDiaglo
            .lblStatus.Text = "ကုန်သွင်းသူအမည် ထည့်မည်။"
            .ShowDialog()
            If .isYes Then
                FrmPurchaseDraftPName.ShowDialog()
                CName = FrmPurchaseDraftPName.txtSearch.Text
            End If
        End With
        SaveDraft(CName)
    End Sub

    Private Sub ToolStripMenuItem3_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem3.Click
        If dt_Src.Rows.Count > 0 Then
            With FrmBarcodeSelect
                .ShowDialog()
            End With
        Else
            FrmBarcodePrint.ShowDialog()
        End If
    End Sub

    Private Sub ToolStripMenuItem4_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem4.Click

        If UC_Out.ChkData_Purchase() = False Then Exit Sub
        Dim OpenFileDialog1 As New OpenFileDialog
        If OpenFileDialog1.ShowDialog = Windows.Forms.DialogResult.OK Then
            Dim FileName As String = OpenFileDialog1.FileName.ToUpper
            Dim workbook As Workbook = New Workbook
            workbook.LoadFromFile(FileName)
            Dim sheet As Worksheet = workbook.Worksheets(0)
            Dim dt As DataTable = sheet.ExportDataTable
            DGVRegisterFromExcel.DataSource = sheet.ExportDataTable
            AddDGV()
        End If
    End Sub
    Private Sub AddDGV()
        Me.Cursor = Cursors.WaitCursor
        Try
            For i As Integer = 1 To DGVRegisterFromExcel.RowCount - 2
                If DGVRegisterFromExcel.Rows(i).Cells(0).Value.ToString <> "" Then
                    With DGVRegisterFromExcel.Rows(i)
                        Dim bCode As String = .Cells(0).Value.ToString
                        bCode = bCode.Replace(vbCrLf, " ")
                        bCode = bCode.Replace("'", "")
                        bCode = bCode.Replace("""", "")

                        Dim ckStk As String = ""
                        Dim SCatg As String = ""
                        Dim pUnit As String = ""
                        Dim SUnit As String = ""
                        Dim CrySaleItem As Integer = 0
                        Dim _SubCatg As String = ""
                        Dim _BrdName As String = ""
                        Dim SName As String = ""
                        Dim ds As New DataSet
                        Dim da As SQLiteDataAdapter
                        da = New SQLiteDataAdapter("Select Barcode,UName,sUName,Catg,IFNULL(CrStd,0) As CrStd,SubCatg,BrdnName,StockName From TblStock Where UPPER(Barcode) = UPPER('" &
                                                                  bCode & "') and UPPER(Store) = UPPER('" & LoginStore & "') LIMIT 1", con_off)
                        da.Fill(ds, "E")
                        If ds.Tables("E").Rows.Count > 0 Then
                            ckStk = ds.Tables("E").Rows(0).Item("Barcode").ToString
                            SCatg = ds.Tables("E").Rows(0).Item("Catg").ToString
                            pUnit = ds.Tables("E").Rows(0).Item("UName").ToString
                            SUnit = ds.Tables("E").Rows(0).Item("sUName").ToString
                            CrySaleItem = ds.Tables("E").Rows(0).Item("CrStd")
                            _SubCatg = ds.Tables("E").Rows(0).Item("SubCatg").ToString
                            _BrdName = ds.Tables("E").Rows(0).Item("BrdnName").ToString
                            SName = ds.Tables("E").Rows(0).Item("StockName").ToString
                        End If
                        If ckStk = "" Then
                            With FrmNoData
                                .data_ = ("Barcode: " & DGVRegisterFromExcel.Rows(i).Cells(0).Value.ToString & "  ကို register လုပ်မရပါ။")
                                .ShowDialog()
                            End With
                            'MsgBox("Barcode: " & DGVRegisterFromExcel.Rows(i).Cells(0).Value.ToString & "  ကို register လုပ်မရပါ။")
                        Else

                            Dim Qty As Double = ChangeNumber(.Cells(2).Value.ToString)
                            Dim BPrice As Double = ChangeNumber(.Cells(3).Value.ToString)
                            Dim BDisPer As Double = 0
                            Dim BDis As Double = ChangeNumber(.Cells(4).Value.ToString)
                            Dim St_Dt As String = ""
                            If is_ExpiredUsed Then
                                If .Cells(5).Value.ToString <> "" And .Cells(6).Value.ToString <> "" And .Cells(7).Value.ToString <> "" Then
                                    Try
                                        Dim eDay As Integer = ChangeNumber(.Cells(5).Value.ToString)
                                        Dim eMonth As Integer = ChangeNumber(.Cells(6).Value.ToString)
                                        Dim eYear As Integer = ChangeNumber(.Cells(7).Value.ToString)
                                        If DateCheck(eDay, eMonth, eYear) = True Then
                                            St_Dt = New Date(eYear, eMonth, eDay)
                                        End If
                                    Catch ex As Exception
                                        St_Dt = ""
                                    End Try
                                End If
                            End If

                            Dim PrvImei As String = ""
                            dt_Src.Rows.Add(New Object() {dt_Src.Rows.Count + 1, bCode, SName, SCatg, 0, pUnit, BPrice, 0, BDis, 0, 0, 0, 0, 0, 0,
                        0, 0, 0, 0, 0, 0, Qty, "", LoginStore, CrySaleItem, (BPrice - BDis) * Qty, SUnit, St_Dt, _SubCatg, _BrdName, PrvImei, 0, 0})
                        End If
                    End With
                End If

            Next
            For j As Integer = 0 To DGVRegisterFromExcel.RowCount - 2
                DGVRegisterFromExcel.Rows.RemoveAt(0)
            Next
            DGVRegisterFromExcel.DataSource = Nothing
            If dt_Src.Rows.Count > 0 Then
                AddingToDgv()
                Cal_Total()
            End If
            Me.Cursor = Cursors.Arrow
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox(ex.Message)
        End Try
        DGVRegisterFromExcel.Cursor = Cursors.Arrow
    End Sub
    Private Sub ToolStripMenuItem5_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem5.Click
        FrmSalePrinterSetting.ShowDialog()
    End Sub
    Private Sub ToolStripMenuItem2_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem2.Click
        FrmSupplierInList.ShowDialog()
    End Sub
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles pnlItm.Click
        FrmItemSetup.ShowDialog()
    End Sub
End Class
Public Class PurchaseSalePriceInfo

    Public Property Barcode As String
    Public Property ItemName As String
    Public Property CrStd As Integer
    Public Property CurrencyText As String

    Public Property U1Name As String
    Public Property U2Name As String
    Public Property U3Name As String

    Public Property U1Qty As Double
    Public Property U2Qty As Double
    Public Property U3Qty As Double

    Public Property U1SPrice1 As Double
    Public Property U1SPrice2 As Double
    Public Property U1SPrice3 As Double

    Public Property U2SPrice1 As Double
    Public Property U2SPrice2 As Double
    Public Property U2SPrice3 As Double

    Public Property U3SPrice1 As Double
    Public Property U3SPrice2 As Double
    Public Property U3SPrice3 As Double

    Public Property PPrice As Double
    Public Property UnitCostPercent As Double
End Class

