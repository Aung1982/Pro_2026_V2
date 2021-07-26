Imports System.Data.SqlClient
Imports System.Drawing.Printing
Imports System.Data.SQLite
Public Class UC_P2

    Private GridPrinter As DataGridPrinter
    Public Shared dt_Src As DataTable = New DataTable()
    Public Shared U As UC_P2
    Public Shared SelectedCurrency As String
    Public Shared Dgv As DataGridView
    'Public Shared Cbo_Catg As ComboBox
    'Public Shared Cbo_Unit As ComboBox
    Dim ItSelected As Boolean
    Private _toolTip As New ToolTip()
    Dim BCodeEnter As Boolean
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Private Sub ByPack_SPrice()
        Dim screenWidth As Integer = Screen.PrimaryScreen.Bounds.Width
        Dim AddValues As Integer = screenWidth - 1280
        txtSPkPrice4.Visible = True
        txtSPkPrice3.Visible = True
        txtSPkPrice2.Visible = True
        txtSPkPrice1.Visible = True
        Label13.Visible = True
        Select Case St_NumSalePrice
            Case 3

                txtSPrice4.Visible = False
                txtSPkPrice4.Visible = False

                txtSPrice3.Location = New Point(886 + 105 + AddValues, txtSPrice3.Location.Y)
                txtSPkPrice3.Location = New Point(886 + 105 + AddValues, txtSPkPrice3.Location.Y)

                txtSPrice2.Location = New Point(781 + 105 + AddValues, txtSPrice2.Location.Y)
                txtSPkPrice2.Location = New Point(781 + 105 + AddValues, txtSPkPrice2.Location.Y)

                txtSPrice1.Location = New Point(676 + 105 + AddValues, txtSPrice1.Location.Y)
                txtSPkPrice1.Location = New Point(676 + 105 + AddValues, txtSPkPrice1.Location.Y)

                Label6.Location = New Point(608 + 105 + AddValues, Label6.Location.Y)
                Label13.Location = New Point(610 + 105 + AddValues, Label13.Location.Y)
            Case 2
                txtSPrice4.Visible = False
                txtSPkPrice4.Visible = False

                txtSPrice3.Visible = False
                txtSPkPrice3.Visible = False

                txtSPrice2.Location = New Point(781 + 105 + 105 + AddValues, txtSPrice2.Location.Y)
                txtSPkPrice2.Location = New Point(781 + 105 + 105 + AddValues, txtSPkPrice2.Location.Y)

                txtSPrice1.Location = New Point(676 + 105 + 105 + AddValues, txtSPrice1.Location.Y)
                txtSPkPrice1.Location = New Point(676 + 105 + 105 + AddValues, txtSPkPrice1.Location.Y)

                Label6.Location = New Point(608 + 105 + 105 + AddValues, Label6.Location.Y)
                Label13.Location = New Point(610 + 105 + 105 + AddValues, Label13.Location.Y)

            Case 1
                txtSPrice4.Visible = False
                txtSPkPrice4.Visible = False

                txtSPrice3.Visible = False
                txtSPkPrice3.Visible = False

                txtSPrice2.Visible = False
                txtSPkPrice2.Visible = False

                txtSPrice1.Location = New Point(676 + 105 + 105 + 105 + AddValues, txtSPrice1.Location.Y)
                txtSPkPrice1.Location = New Point(676 + 105 + 105 + 105 + AddValues, txtSPkPrice1.Location.Y)

                Label6.Location = New Point(608 + 105 + 105 + 105 + AddValues, Label6.Location.Y)
                Label13.Location = New Point(610 + 105 + 105 + 105 + AddValues, Label13.Location.Y)
        End Select
    End Sub
    Private Sub ByNoPack_SPrice()
        Dim screenWidth As Integer = Screen.PrimaryScreen.Bounds.Width
        Dim AddValues As Integer = screenWidth - 1280
        txtSPkPrice4.Visible = False
        txtSPkPrice3.Visible = False
        txtSPkPrice2.Visible = False
        txtSPkPrice1.Visible = False
        Label13.Visible = False

        Select Case St_NumSalePrice
            Case 3
                txtSPrice4.Visible = False

                txtSPrice3.Location = New Point(886 + 105 + AddValues, txtSPrice3.Location.Y)
                txtSPrice2.Location = New Point(781 + 105 + AddValues, txtSPrice2.Location.Y)
                txtSPrice1.Location = New Point(676 + 105 + AddValues, txtSPrice1.Location.Y)
                Label6.Location = New Point(608 + 105 + AddValues, Label6.Location.Y)
            Case 2
                txtSPrice4.Visible = False
                txtSPrice3.Visible = False

                txtSPrice2.Location = New Point(781 + 105 + 105 + AddValues, txtSPrice2.Location.Y)
                txtSPrice1.Location = New Point(676 + 105 + 105 + AddValues, txtSPrice1.Location.Y)
                Label6.Location = New Point(608 + 105 + 105 + AddValues, Label6.Location.Y)
            Case 1
                txtSPrice4.Visible = False
                txtSPrice3.Visible = False
                txtSPrice2.Visible = False

                txtSPrice1.Location = New Point(676 + 105 + 105 + 105 + AddValues, txtSPrice1.Location.Y)
                Label6.Location = New Point(608 + 105 + 105 + 105 + AddValues, Label6.Location.Y)

        End Select
    End Sub

    Private Sub ChkPurByCury_CheckedChanged(sender As Object, e As EventArgs) Handles ChkPurByCury.CheckedChanged
        chkSaleCury.Visible = ChkPurByCury.Checked
        If ChkPurByCury.Checked = True Then
            SelectedCurrency = Std_Currency
            lblCurcy.Text = SelectedCurrency
        Else
            SelectedCurrency = ""
            lblCurcy.Text = "Ks"
        End If
    End Sub

    Private Sub Dgv_RowAdd(ByVal sender As Object, e As DataGridViewRowsAddedEventArgs)
        If Dgv.Rows.Count > 1 Then
            ChkPurByCury.Enabled = False
        Else
            ChkPurByCury.Enabled = True
        End If
    End Sub
    Private Sub Dgv_RowRmv(ByVal sender As Object, e As DataGridViewRowsRemovedEventArgs)
        If Dgv.Rows.Count > 1 Then
            ChkPurByCury.Enabled = False
        Else
            ChkPurByCury.Enabled = True
        End If
    End Sub
    Private Sub LoadCatg()
        'Select Catg,UName From TblStock  group by Catg,UName
        Dim da As SQLiteDataAdapter
        Dim ds As New DataSet
        da = New SQLiteDataAdapter("Select Catg From TblStock Group By Catg", con_off)
        ds = New DataSet()
        da.Fill(ds, "A")
        Dim R As DataRow = ds.Tables("A").NewRow
        R("Catg") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        CboItCatgII.DataSource = ds.Tables("A")
        CboItCatgII.DisplayMember = "Catg"
    End Sub
    Private Sub LoadUnit()
        'Select Catg,UName From TblStock  group by Catg,UName
        Dim da As SQLiteDataAdapter
        Dim ds As New DataSet
        da = New SQLiteDataAdapter("Select UName From TblStock Group By UName", con_off)
        ds = New DataSet()
        da.Fill(ds, "A")
        Dim R As DataRow = ds.Tables("A").NewRow
        R("UName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        cboUnitII.DataSource = ds.Tables("A")
        cboUnitII.DisplayMember = "UName"
    End Sub
    Public Sub LoadIni()
        BCodeEnter = False
        If Std_Currency = "" Then
            ChkPurByCury.Visible = False
            lblCurcy.Text = "Ks"
        Else
            ChkPurByCury.Visible = True
            If ChkPurByCury.Checked = True Then
                lblCurcy.Text = SelectedCurrency
            Else
                lblCurcy.Text = "Ks"
            End If
        End If

        DGVSell.DefaultCellStyle.Font = Ft9b
        DGVSell.ColumnHeadersDefaultCellStyle.Font = Ft9b
        chkSaleCury.Visible = ChkPurByCury.Checked

        Panel3.Visible = False

        If St_itmPackSize = 1 Then ByPack_SPrice()
        If St_itmPackSize = 0 Then ByNoPack_SPrice()

        If St_itmPackSize = 1 Then
            lblPaking.Visible = True
            txtPacking.Visible = True
            txtQty.Width = 74
        Else
            lblPaking.Visible = False
            txtPacking.Visible = False
            txtQty.Width = 180
        End If

        Dgv = Me.DGVSell
        AddHandler Dgv.RowsAdded, AddressOf Dgv_RowAdd
        AddHandler Dgv.RowsRemoved, AddressOf Dgv_RowRmv
        AddHandler Dgv.MouseClick, AddressOf DataGridView1_MouseClick

        UC_POut2.U.lblExRate.Text = CStr(Currency_Rate) & " Ks"
        'QLite_Stock_Table()
        LoadCatg()
        LoadUnit()
        If Sup_Table.Rows.Count = 0 Then
            Get_Supllier()
        End If
        FrmPurchaseSupplier.cboSup.DataSource = Sup_Table
        FrmPurchaseSupplier.cboSup.DisplayMember = "SName"

        If dt_Src.Columns.Count = 0 Then
            dt_Src.Columns.AddRange(New DataColumn() {
          New DataColumn("No.", GetType(Integer)),
          New DataColumn("Barcode", GetType(String)),
          New DataColumn("StockName", GetType(String)),
          New DataColumn("Catg", GetType(String)),
         New DataColumn("Reorder", GetType(Double)),
         New DataColumn("UName", GetType(String)),
         New DataColumn("BPrice", GetType(Double)),
         New DataColumn("BDisPer", GetType(Double)),
         New DataColumn("BDis", GetType(Double)),
         New DataColumn("SPD1", GetType(Double)),
         New DataColumn("SPrice1", GetType(Double)),
         New DataColumn("SPD2", GetType(Double)),
         New DataColumn("SPrice2", GetType(Double)),
         New DataColumn("SPD3", GetType(Double)),
         New DataColumn("SPrice3", GetType(Double)),
         New DataColumn("SPD4", GetType(Double)),
         New DataColumn("SPrice4", GetType(Double)),
         New DataColumn("Qty", GetType(Double)),
         New DataColumn("Remark", GetType(String)),
         New DataColumn("Station", GetType(String)),
         New DataColumn("PkSale1", GetType(String)),
         New DataColumn("PkSale2", GetType(String)),
         New DataColumn("PkSale3", GetType(String)),
         New DataColumn("PkSale4", GetType(String)),
         New DataColumn("PackingSize", GetType(String)),
          New DataColumn("CrStd", GetType(Integer)),
               New DataColumn("Total", GetType(Double))
        })
        End If

        dt_Src.Rows.Clear()
        ItSelected = False
        ToolTpLoad()
        txtClrs_1()

        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("စာရင်းအား ပြင်ရန်", Nothing, New EventHandler(AddressOf Edit_))
        MenuStrip1.Items.Add("စာရင်းအား ဖျက်ရန်", Nothing, New EventHandler(AddressOf DeleteStock))
        MenuStrip1.Hide()

    End Sub
    Private Sub Edit_()
        MenuStrip1.Hide()
        Try
            If Dgv.CurrentRow.Cells(1).Value.ToString = "" Then
                MsgBox("Can't Edit!")
                Exit Sub
            End If

            Dim rows As DataRow() = dt_Src.Select(" Barcode = '" & Dgv.CurrentRow.Cells(1).Value.ToString & "'") '& "' and Station = '" & LoginStore 
            If rows.Count > 0 Then
                    txtBCode.Text = rows(0).Item("Barcode").ToString
                    cboItemName.Text = rows(0).Item("StockName").ToString
                    CboItCatgII.Text = rows(0).Item("Catg").ToString
                    cboUnitII.Text = rows(0).Item("UName").ToString
                    txtRdr.Text = rows(0).Item("Reorder").ToString
                    txtPPrice.Text = rows(0).Item("BPrice").ToString

                    txtSPrice1.Text = rows(0).Item("SPrice1").ToString
                    txtSPrice2.Text = rows(0).Item("SPrice2").ToString
                    txtSPrice3.Text = rows(0).Item("SPrice3").ToString
                    txtSPrice4.Text = rows(0).Item("SPrice4").ToString

                    txtSPkPrice1.Text = rows(0).Item("PkSale1").ToString
                    txtSPkPrice2.Text = rows(0).Item("PkSale2").ToString
                    txtSPkPrice3.Text = rows(0).Item("PkSale3").ToString
                    txtSPkPrice4.Text = rows(0).Item("PkSale4").ToString
                    txtPacking.Text = rows(0).Item("PackingSize").ToString

                    txtBCode.Enabled = False
                    cboItemName.Enabled = False
                    CboItCatgII.Enabled = False

                    BCodeEnter = True
                    Panel3.Visible = False
                txtQty.Focus()

                Dim Dr() As DataRow
                Dr = dt_Src.Select("Barcode = '" & Dgv.CurrentRow.Cells(1).Value.ToString & "'")
                For i As Integer = 0 To Dr.Length - 1
                    If Dr(i).Item("Barcode") = Dgv.CurrentRow.Cells(1).Value.ToString Then
                        dt_Src.Rows.Remove(Dr(i))
                        Exit For
                    End If
                Next
                dt_Src.AcceptChanges()
                AddingToDgv()

            Else
                    txtBCode.Enabled = True
                    cboItemName.Enabled = True
                    CboItCatgII.Enabled = True
                End If

            'With Dgv.CurrentRow
            '            txtBCode.Text = .Cells(1).Value.ToString
            '        End With

        Catch ex As Exception

        End Try
    End Sub
    Private Sub DeleteStock()
        MenuStrip1.Hide()
        Try
            If Dgv.CurrentRow.Cells(1).Value.ToString = "" Then
                MsgBox("Can't Delete!")
                Exit Sub
            End If
            Dim d2 As Integer = MessageBox.Show("You want to Delete Stock?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim Dr() As DataRow
                Dr = dt_Src.Select("Barcode = '" & Dgv.CurrentRow.Cells(1).Value.ToString & "'")
                For i As Integer = 0 To Dr.Length - 1
                    If Dr(i).Item("Barcode") = Dgv.CurrentRow.Cells(1).Value.ToString Then
                        dt_Src.Rows.Remove(Dr(i))
                        Exit For
                    End If

                Next
                dt_Src.AcceptChanges()
                'Dgv.Rows.Remove(Dgv.CurrentRow)
                AddingToDgv()
                'Cal_Total()
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub MenuStrip1_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip1.MouseLeave
        MenuStrip1.Hide()
    End Sub
    Private Sub MenuStrip1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip1.Paint
        Form_Gradient(Me.MenuStrip1, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub DataGridView1_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) 'Handles DataGridView1.MouseClick
        Try
            If Dgv.Rows.Count > 1 Then
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = Dgv.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = Dgv.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = Dgv.HitTest(e.X, e.Y)
                    If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                        MenuStrip1.Location = New Point(e.X, e.Y + 250)
                        MenuStrip1.Show()
                    End If
                End If
            End If
            '     End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub ToolTpLoad()

        Dim Info1 As String = "F1 (ADD Stock),F2 (CASH),F7 (CASH By Supplier),F8 (SAVE DRAFT)."
        _toolTip.Active = True
        _toolTip.AutoPopDelay = 5000
        _toolTip.IsBalloon = True
        _toolTip.InitialDelay = 100
        _toolTip.ToolTipIcon = ToolTipIcon.Info

        _toolTip.SetToolTip(txtQty, Info1)
        _toolTip.SetToolTip(txtBCode, "F2 (CASH),F7 (CASH By Supplier),F8 (SAVE DRAFT).")

        _toolTip.SetToolTip(txtSPrice1, Info1)
        _toolTip.SetToolTip(txtSPrice2, Info1)
        _toolTip.SetToolTip(txtSPrice3, Info1)
        _toolTip.SetToolTip(txtSPrice4, Info1)

        _toolTip.SetToolTip(txtSPkPrice1, Info1)
        _toolTip.SetToolTip(txtSPkPrice2, Info1)
        _toolTip.SetToolTip(txtSPkPrice3, Info1)
        _toolTip.SetToolTip(txtSPkPrice4, Info1)

    End Sub
    Private Sub SaveToDt(ByVal Qty As Double)
        Dim BPrice As Double = ChangeNumber(txtPPrice.Text)
        Dim BDisPer As Double = 0 ' ChangeNumber(txtBDisPer.Text)
        Dim BDis As Double = 0 ' ChangeNumber(txtBDis.Text)
        Dim Rdr As Double = ChangeNumber(txtRdr.Text)

        Dim SPrice1 As Double = ChangeNumber(txtSPrice1.Text)
        Dim SPrice2 As Double = ChangeNumber(txtSPrice2.Text)
        Dim SPrice3 As Double = ChangeNumber(txtSPrice3.Text)
        Dim SPrice4 As Double = ChangeNumber(txtSPrice4.Text)

        Dim Spk1 As Double = ChangeNumber(txtSPkPrice1.Text)
        Dim Spk2 As Double = ChangeNumber(txtSPkPrice2.Text)
        Dim Spk3 As Double = ChangeNumber(txtSPkPrice3.Text)
        Dim Spk4 As Double = ChangeNumber(txtSPkPrice4.Text)
        Dim pSize As Double = ChangeNumber(txtPacking.Text)

        Dim CrStd As Integer = 0
        If SelectedCurrency <> "" And chkSaleCury.Checked = True Then CrStd = 1

        Dim rows As DataRow() = dt_Src.Select(" Barcode = '" & txtBCode.Text.Trim & "' and Station = '" & LoginStore & "'")
        If rows.Count > 0 Then
            If CrStd <> rows(0).Item("CrStd") Then
                MsgBox("ရောင်းဈေးသတ်မှတ်ထားသည့် Currency မတူသဖြင့် စာရင်းသွင်းမရပါ။")
                Exit Sub
            End If
            rows(0).Item("Qty") = Qty + rows(0).Item("Qty")
            rows(0).Item("Reorder") = Rdr
            rows(0).Item("UName") = cboUnitII.Text
            rows(0).Item("BPrice") = BPrice
            rows(0).Item("BDisPer") = 0
            rows(0).Item("BDis") = 0
            rows(0).Item("SPD1") = 0
            rows(0).Item("SPrice1") = SPrice1
            rows(0).Item("SPD2") = 0
            rows(0).Item("SPrice2") = SPrice2
            rows(0).Item("SPD3") = 0
            rows(0).Item("SPrice3") = SPrice3
            rows(0).Item("SPD4") = 0
            rows(0).Item("SPrice4") = SPrice4
            rows(0).Item("Remark") = ""
            rows(0).Item("Station") = LoginStore
            rows(0).Item("PkSale1") = Spk1
            rows(0).Item("PkSale2") = Spk2
            rows(0).Item("PkSale3") = Spk3
            rows(0).Item("PkSale4") = Spk4
            rows(0).Item("PackingSize") = pSize

            rows(0).Item("Total") = (BPrice - BDis) * (Qty + rows(0).Item("Qty"))
        Else
            dt_Src.Rows.Add(New Object() {dt_Src.Rows.Count + 1, txtBCode.Text.Trim, cboItemName.Text,
                    CboItCatgII.Text, Rdr, cboUnitII.Text, BPrice, 0, 0, 0, SPrice1, 0, SPrice2, 0, SPrice3, 0, SPrice4, Qty, "", LoginStore,
                   Spk1, Spk2, Spk3, Spk4, pSize, CrStd, (BPrice - BDis) * Qty})
        End If

        AddingToDgv()
    End Sub
    Private Sub txtClrs()
        CboItCatgII.Text = ""
        cboItemName.Text = ""
        txtPPrice.Text = ""
        txtQty.Text = "1"
        txtRdr.Text = ""

        cboUnitII.Text = ""
        'txtBDisPer.Text = "0"
        'txtBDis.Text = "0"
        ItSelected = False

        txtSPrice1.Text = "လက်လီ"
        txtSPrice2.Text = "လက်ကား ၁"
        txtSPrice3.Text = "လက်ကား ၂"
        txtSPrice4.Text = "လက်ကား ၃"

        txtSPkPrice1.Text = "လက်လီ"
        txtSPkPrice2.Text = "လက်ကား ၁"
        txtSPkPrice3.Text = "လက်ကား ၂"
        txtSPkPrice4.Text = "လက်ကား ၃"

        txtPacking.Text = "0"
        txtBCode.Enabled = True
    End Sub
    'Private Sub ChkNewData()

    '    Dim ChkUName As Boolean = True
    '    For i As Integer = 0 To cboUnitII.Items.Count - 1
    '        If cboUnitII.Items(i).ToString = cboUnitII.Text Then
    '            ChkUName = False
    '            Exit For
    '        End If
    '    Next

    '    If ChkUName = True Then
    '        Dim Dt As New DataTable
    '        Dim R As DataRow = Dt.NewRow
    '        R(1) = cboUnitII.Text
    '        cboUnitII.Items.Add(R)

    '        'ds.Tables("E").Rows.InsertAt(R, 0)
    '        'About_Table = ds.Tables("E")
    '        'cboUnitII.Items.Add(cboUnitII.Text)
    '    End If
    'End Sub
    Private Sub itmBcode_QtyEnter()
        Dim Qty As Double = ChangeNumber(txtQty.Text)
        If CboItCatgII.Text.Trim = "" Or cboItemName.Text.Trim = "" Or txtBCode.Text = "" Then
            MsgBox("Fill Data Complete!")
            Exit Sub
        Else
            'Check MMK Or Currency
            If Chk_MMKCur() = False Then
                Dim msg As String = "Stock Name " & cboItemName.Text & " သည် " & SelectedCurrency & " ဖြင့်စာရင်းသွင်းထားပြီး ဖြစ်သဖြင့် MMK  ဖြင့်စာရင်းသွင်းမရပါ၊ အမည်းပြောင်းပါ။"
                msg = "Stock Name " & cboItemName.Text & " သည် MMK ဖြင့်စာရင်းသွင်းထားပြီး ဖြစ်သဖြင့် " & SelectedCurrency & " ဖြင့်စာရင်းသွင်းမရပါ၊ အမည်းပြောင်းပါ။"
                MsgBox(msg)
                cboItemName.Focus()
                Exit Sub
            End If
            SaveToDt(Qty)
            'ChkNewData()
            txtBCode.Text = ""
            txtQty.Text = "1"
            txtBCode.Focus()
        End If
    End Sub
    Private Sub txtPacking_KeyDown(sender As Object, e As KeyEventArgs) Handles txtPacking.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                If BCodeEnter = False Then
                    MessageBox.Show("Barcode ထည့်ပြီး Enter နိပ်ရမည်", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    txtBCode.Focus()
                Else
                    cboUnitII.Focus()
                End If
        End Select
    End Sub
    Private Sub txtQty_KeyDown(sender As Object, e As KeyEventArgs) Handles txtQty.KeyDown ', txtRemark.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                If BCodeEnter = False Then
                    MessageBox.Show("Barcode ထည့်ပြီး Enter နိပ်ရမည်", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    txtBCode.Focus()
                Else
                    txtQty.Focus()
                End If
            Case Keys.F7
                toCash()
            Case Keys.F2
                CashSave()
            Case Keys.F8
                SaveDraft()
                'Button14.Focus()
        End Select
    End Sub
    Private Sub toCash()
        If dt_Src.Rows.Count = 0 Then
            MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
            Exit Sub
        End If

        Dim Total_ As Double = 0
        Dim Discount_ As Double = 0
        For i As Integer = 0 To Dgv.Rows.Count - 1
            Total_ += Dgv.Rows(i).Cells(5).Value
            Discount_ += Dgv.Rows(i).Cells(6).Value
        Next

        With FrmPurchaseSupplier
            'Dim CaNo As String = ""
            'If LoginUser.Count > 1 Then
            '    CaNo = LoginUser.Substring(0, 2)
            'Else
            '    CaNo = LoginUser
            'End If

            'Dim VrAID As Integer = GetString_to_ID("Select Top(1) AVrID  From  TblPurchase Where rKey = '" & RegKey & "' Order By AID DESC")
            'Dim VNo As String = "p." & CaNo & "." & VrAID + 1
            '.txtVNo.Text = VNo
            '.txtSubTotal.Text = Total_ + Discount_
            .txtTotal.Text = Total_
            '.txtDiscount.Text = Discount_
            .txtCurStd.Text = SelectedCurrency
            .ShowDialog()
        End With

    End Sub
    Private Function Chk_MMKCur() As Boolean
        Dim strQuery As String = " Barcode = '" & txtBCode.Text & "' and Store = '" & LoginStore & "'"
        Dim CrStd As Integer = 1
        If SelectedCurrency <> "" And chkSaleCury.Checked = True Then CrStd = 0
        strQuery = strQuery & " and CrStd = '" & CStr(CrStd) & "'"
        Dim ChkAID As Integer = GetString_to_ID_off("Select AID From TblStock Where " & strQuery & " LIMIT 1")
        'Dim rows As DataRow() = Lite_Stock_Table.Select(strQuery)
        'If rows.Count > 0 Then
        If ChkAID > 0 Then
            Return False
        Else
            Return True
        End If
    End Function

    Public Sub SaveDraft()
        Panel3.Visible = False
        If dt_Src.Rows.Count = 0 Then
            MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
            Exit Sub
        End If
        Dim CaNo As String = ""
        If LoginUser.Count > 1 Then
            CaNo = LoginUser.Substring(0, 2)
        Else
            CaNo = LoginUser
        End If
        Dim VrAID As Integer = GetString_to_ID("Select Top(1) AVrID  From  TblPurchase Where rKey = '" & RegKey & "' Order By AID DESC")
        Dim VID As String = "p." & CaNo & "." & VrAID + 1 & Now.Year & Now.Day & Now.Minute & Now.Second
        Dim M_ As String = ""
        For i As Integer = 0 To dt_Src.Rows.Count - 1
            With dt_Src.Rows(i)
                M_ = M_ & "INSERT INTO TblPSaveDraft (IDate,VrNo,Barcode,StockName,Catg,Reorder,UName,BPrice,BDisPer,BDis,SPD1,SPrice1,SPD2,SPrice2,SPD3,SPrice3,SPD4,SPrice4,Qty,Remark,Station,Time,SID,SelectedCurrency,rKey,"
                M_ = M_ & "PkSale1,PkSale2,PkSale3,PkSale4,PackingSize,CrStd,Total) values ('"
                M_ = M_ & LoginDate & "',N'" & VID & "',N'" & .Item("Barcode").ToString & "',N'" & .Item("StockName").ToString & "',N'" & .Item("Catg").ToString & "','"
                M_ = M_ & .Item("Reorder") & "',N'" & .Item("UName").ToString & "','" & .Item("BPrice") & "','" & .Item("BDisPer") & "','" & .Item("BDis") & "','"
                M_ = M_ & .Item("SPD1") & "','" & .Item("SPrice1") & "','" & .Item("SPD2") & "','" & .Item("SPrice2") & "','" & .Item("SPD3") & "','" & .Item("SPrice3") & "','" & .Item("SPD4") & "','" & .Item("SPrice4") & "','"
                M_ = M_ & .Item("Qty") & "',N'" & .Item("Remark").ToString & "',N'" & .Item("Station").ToString & "',N'" & CStr(TimeOfDay) & "','0',N'" & SelectedCurrency & "','" & RegKey & "','"
                M_ = M_ & .Item("PkSale1") & "','" & .Item("PkSale2") & "','" & .Item("PkSale3") & "','" & .Item("PkSale4") & "','" & .Item("PackingSize") & "','" & .Item("CrStd") & "','" & .Item("Total") & "');"
            End With
        Next
        If M_ <> "" Then
            If CreateTBL(M_) = True Then
                MsgBox("Save Complete!")
                dt_Src.Rows.Clear()
                'tableResult.Rows.Clear()
                Dgv.DataSource = Nothing
                txtClrs()
                txtBCode.Text = ""
                txtBCode.Focus()
            End If
        End If
    End Sub

    Public Sub CallSaveDraft(ByVal val As String, ByVal Cury_Std As String) ', ByVal SName As String)
        If Cury_Std <> SelectedCurrency Then
            MsgBox("Save Draft သိမ်းစည်းမှုသည် Currency နှင့်ကိုက်ညီမှုမရှိပါ။ Change Currency Type!")
            Exit Sub
        End If

        dt_Src.Rows.Clear()
        Dim da As SqlDataAdapter
        Dim ds As New DataSet
        da = New SqlDataAdapter("SELECT * FROM TblPSaveDraft As S Where S.rKey = '" & RegKey & "' and VrNo = N'" & val & "'", conn)
        da.Fill(ds, "E")
        If ds.Tables("E").Rows().Count > 0 Then
            '   'Barcode,StockName,Catg,Reorder,UName,BPrice,BDisPer,BDis,SPD1,SPrice1,SPD2,SPrice2,SPD3,SPrice3,SPD4,SPrice4,Qty,Remark,Station
            For j As Integer = 0 To ds.Tables("E").Rows().Count - 1
                With ds.Tables("E").Rows(j)
                    dt_Src.Rows.Add(New Object() {dt_Src.Rows.Count + 1, .Item("Barcode").ToString, .Item("StockName").ToString,
                              .Item("Catg").ToString, .Item("Reorder"), .Item("UName").ToString, .Item("BPrice"), .Item("BDisPer"), .Item("BDis"), .Item("SPD1"), .Item("SPrice1"),
                              .Item("SPD2"), .Item("SPrice2"), .Item("SPD3"), .Item("SPrice3"), .Item("SPD4"), .Item("SPrice4"), .Item("Qty"), .Item("Remark").ToString, .Item("Station").ToString,
                             .Item("PkSale1"), .Item("PkSale2"), .Item("PkSale3"), .Item("PkSale4"), .Item("PackingSize"), .Item("CrStd"), .Item("Total")})
                End With
            Next

            CreateTBL("Delete From TblPSaveDraft Where rKey = '" & RegKey & "' and VrNo = N'" & val & "'")
            AddingToDgv()
            txtClrs()
            txtBCode.Text = ""
            txtBCode.Focus()
            MsgBox("Draft Call Complete")
        End If
    End Sub
    Private Sub AddingToDgv()
        With Dgv
            .DataSource = Nothing
            If dt_Src.Rows().Count > 0 Then
                .AutoGenerateColumns = False
                .ColumnCount = 8
                .Columns(0).DataPropertyName = "No"
                .Columns(1).DataPropertyName = "Barcode"
                .Columns(2).DataPropertyName = "StockName"
                .Columns(3).DataPropertyName = "Qty"
                .Columns(4).DataPropertyName = "BPrice"
                .Columns(5).DataPropertyName = "Total"
                .Columns(6).DataPropertyName = "BDis"
                .Columns(7).DataPropertyName = "SPrice1"
                .Columns(6).Visible = False
                .Columns(7).Visible = False
            End If
        End With
        Dgv.DataSource = dt_Src
        Cal_Total()
    End Sub

    'Private Sub txtBDisPer_TextChanged(sender As Object, e As EventArgs)
    '    If txtPPrice.Text <> "" Then
    '        Dim DPer As Double = ChangeNumber(txtBDisPer.Text)
    '        Dim PPrice As Double = ChangeNumber(txtPPrice.Text)
    '        Dim DAmt As Double = (PPrice * DPer) / 100
    '        txtBDis.Text = DAmt
    '    End If
    'End Sub

    Private Sub txtBarCode_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtBCode.TextChanged
        If txtBCode.Text <> "" Then
            Panel3.Visible = True
            Dim CrStd As Integer = 0
            If SelectedCurrency <> "" And chkSaleCury.Checked = True Then CrStd = 1
            Find_List(" Barcode like '%" & txtBCode.Text & "%' and Store = '" & LoginStore & "' and CrStd = '" & CrStd & "'")
        Else
            Panel3.Visible = False
        End If
    End Sub
    Private Sub Find_List(ByVal v1 As String)
        Try
            DataGridView2.Rows.Clear()
            Dim da As SQLiteDataAdapter
            Dim ds As New DataSet
            da = New SQLiteDataAdapter("Select Barcode,StockName,Catg,Store From TblStock Where " & v1, con_off)
            ds = New DataSet()
            da.Fill(ds, "A")
            If ds.Tables("A").Rows().Count > 0 Then
                For j As Integer = 0 To ds.Tables("A").Rows().Count - 1
                    DataGridView2.Rows.Add()
                    With ds.Tables("A").Rows(j)
                        DataGridView2.Rows(j).Cells(0).Value = .Item("Barcode").ToString
                        DataGridView2.Rows(j).Cells(1).Value = .Item("StockName").ToString
                        DataGridView2.Rows(j).Cells(2).Value = .Item("Catg").ToString
                        DataGridView2.Rows(j).Cells(3).Value = .Item("Store").ToString
                        DataGridView2.Rows(j).Height = 25
                    End With
                Next
            Else
                Panel3.Visible = False
            End If

        Catch ex As Exception
            MsgBox("Error : " & ex.Message)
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
                If Panel3.Visible = True And DataGridView2.RowCount > 1 And DataGridView2.CurrentRow.Index = 0 Then
                    txtBCode.Focus()
                End If
        End Select
    End Sub

    Private Sub txtBCode_KeyDown(sender As Object, e As KeyEventArgs) Handles txtBCode.KeyDown
        Select Case e.KeyData
            Case Keys.F8
                SaveDraft()
            Case Keys.Enter
                NoItmBCode_BEnter()
            Case Keys.F2
                Dim d2 As Integer = MessageBox.Show("အဝယ်စာရင်းသွင်းမည် Press(Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                If d2 = 6 Then
                    CashSave()
                End If
            Case Keys.F7
                'Button14.Focus()
                toCash()
            Case Keys.F3
                Panel3.Visible = False
                With FrmSerchStockItem
                    .StName = LoginStore
                    .ShowDialog()
                    txtBCode.Text = .SelectBCode
                End With

            Case Keys.Down
                If Panel3.Visible = True And DataGridView2.RowCount > 1 Then
                    DataGridView2.Focus()
                    DataGridView2.Rows(0).Selected = True
                End If
            Case Keys.F6
                If chkSaleCury.Checked = True Then
                    chkSaleCury.Checked = False
                Else
                    chkSaleCury.Checked = True
                End If
        End Select
    End Sub
    Private Sub NoItmBCode_BEnter()
        If txtBCode.Text <> "" Then
            BCodeEnter = True
            Panel3.Visible = False
            Dim strQuery As String = " Barcode = '" & txtBCode.Text & "' and Store = '" & LoginStore & "'"
            Dim CrStd As Integer = 0
            If SelectedCurrency <> "" And chkSaleCury.Checked = True Then CrStd = 1
            'Dim ChkAID As Integer = GetID_to_String_off("Select CrStd From TblStock Where " & strQuery & " LIMIT 1")
            'Dim rows As DataRow() = Lite_Stock_Table.Select(strQuery)
            'If rows.Count > 0 Then
            Dim da As SQLiteDataAdapter
            Dim ds As New DataSet
            da = New SQLiteDataAdapter("Select * From TblStock Where " & strQuery, con_off)
            ds = New DataSet()
            da.Fill(ds, "A")
            If ds.Tables("A").Rows().Count > 0 Then
                With ds.Tables("A").Rows(0)
                    If .Item("CrStd") <> CrStd Then
                        MsgBox("Barcode: " & txtBCode.Text & " ရောင်းဈေးသတ်မှတ်ထားသည့် Currency မတူသဖြင့် စာရင်းသွင်းမရပါ။")
                        Exit Sub
                    End If
                    cboItemName.Text = .Item("StockName").ToString
                    CboItCatgII.Text = .Item("Catg").ToString
                    cboItemName.Enabled = False
                    CboItCatgII.Enabled = False
                    txtPacking.Enabled = False

                    If CrStd = 0 Then
                        txtSPrice1.Text = .Item("SPrice1")
                        txtSPrice2.Text = .Item("SPrice2")
                        txtSPrice3.Text = .Item("SPrice3")
                        txtSPrice4.Text = .Item("SPrice4")

                        txtSPkPrice1.Text = .Item("PkSale1")
                        txtSPkPrice2.Text = .Item("PkSale2")
                        txtSPkPrice3.Text = .Item("PkSale3")
                        txtSPkPrice4.Text = .Item("PkSale4")
                    Else
                        txtSPrice1.Text = .Item("FSPrice1")
                        txtSPrice2.Text = .Item("FSPrice2")
                        txtSPrice3.Text = .Item("FSPrice3")
                        txtSPrice4.Text = .Item("FSPrice4")

                        txtSPkPrice1.Text = .Item("FPkSale1")
                        txtSPkPrice2.Text = .Item("FPkSale2")
                        txtSPkPrice3.Text = .Item("FPkSale3")
                        txtSPkPrice4.Text = .Item("FPkSale4")
                    End If
                    If ChkPurByCury.Checked = True Then
                        txtPPrice.Text = .Item("FPrice")
                    Else
                        txtPPrice.Text = .Item("Price")
                    End If

                    ItSelected = True
                    txtPacking.Text = .Item("PackSize")
                    cboUnitII.Text = .Item("UName")
                    txtRdr.Text = .Item("Reorder")

                    If txtBCode.Text <> "" Then
                        txtQty.Focus()
                    End If

                End With
                'If ChkAID > 0 Then
                'If rows(0).Item("CrStd") <> CrStd Then

            Else
                    txtClrs()
                    txtQty.Focus()
                    cboItemName.Enabled = True
                    CboItCatgII.Enabled = True
                    txtPacking.Enabled = True
            End If

        Else
            txtPacking.Enabled = True
            cboItemName.Enabled = True
            CboItCatgII.Enabled = True
            txtBCode.Text = ""
            txtClrs()
        End If
    End Sub
    Private Sub txtSPrice1_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSPrice1.KeyDown, txtSPkPrice1.KeyDown, txtSPrice2.KeyDown, txtSPkPrice2.KeyDown, txtSPrice3.KeyDown, txtSPkPrice3.KeyDown, txtSPrice4.KeyDown, txtSPkPrice4.KeyDown
        Select Case e.KeyData
            Case Keys.F1
                If BCodeEnter = False Then
                    MessageBox.Show("Barcode ထည့်ပြီး Enter နိပ်ရမည်", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    txtBCode.Focus()
                    Exit Sub
                End If
                If txtBCode.Text = "" Then
                    MsgBox("Barcode ထည့်ပါ။")
                    Exit Sub
                End If
                Dim Qty As Double = ChangeNumber(txtQty.Text)
                If CboItCatgII.Text.Trim = "" Or cboItemName.Text.Trim = "" Then
                    MsgBox("Fill Data Complete!")
                    Exit Sub

                Else
                    If Chk_MMKCur() = False Then
                        Dim msg As String = "Stock Name " & cboItemName.Text & " သည် " & SelectedCurrency & " ဖြင့်စာရင်းသွင်းထားပြီး ဖြစ်သဖြင့် MMK  ဖြင့်စာရင်းသွင်းမရပါ၊ အမည်းပြောင်းပါ။"
                        msg = "Stock Name " & cboItemName.Text & " သည် MMK ဖြင့်စာရင်းသွင်းထားပြီး ဖြစ်သဖြင့် " & SelectedCurrency & " ဖြင့်စာရင်းသွင်းမရပါ၊ အမည်းပြောင်းပါ။"
                        MsgBox(msg)
                        txtBCode.Focus()
                        Exit Sub
                    End If
                    SaveToDt(Qty)
                    'ChkNewData()

                    cboItemName.Enabled = True
                    CboItCatgII.Enabled = True
                    txtPacking.Enabled = True
                    txtBCode.Enabled = True

                    txtClrs()
                    txtBCode.Text = ""
                    BCodeEnter = False
                    txtBCode.Focus()
                End If
            Case Keys.F2
                CashSave()
            Case Keys.F7
                toCash()
            Case Keys.F8
                SaveDraft()
        End Select
    End Sub
    Private Sub CashSave()
        If dt_Src.Rows.Count = 0 Then
            MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
            Exit Sub
        End If
        Dim PayAmt As Double = ChangeNumber(lblTotal.Text)
        SaveToPurchase(0, PayAmt)
    End Sub
    Public Sub SaveToPurchase(ByVal S_AID As Integer, ByVal Out_Amt As Double) ', ByVal PDis As Double) 'ByVal VrNo As String,
        Dim CrdPurchase As Integer = S_AID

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

        Dim VrAID As Integer = GetString_to_ID("Select Top(1) AVrID  From  TblPurchase Where rKey = '" & RegKey & "' Order By AID DESC")
        Dim VrNo As String = "p." & AcNo & "." & CaNo & "." & VrAID + 1
        'Dim VrAID As Integer = GetString_to_ID("Select Top(1) AVrID  From  TblPurchase Where rKey = '" & RegKey & "' Order By AID DESC")
        Dim M_ As String = ""
        Dim SqLite_Sq As String = ""
        For i As Integer = 0 To dt_Src.Rows.Count - 1
            With dt_Src.Rows(i)
                Dim BCode As String = .Item("Barcode").ToString
                If .Item("CrStd") = 0 Then
                    Dim StQry As String = "INSERT INTO TblStock (Barcode,StockName,Catg,Qty,SPrice1,SPrice2,SPrice3,SPrice4,DSP1,DSP2,DSP3,DSP4,Reorder,Store,UName,FSPrice1,FSPrice2,FSPrice3,FSPrice4,CrStd,rKey,"
                    StQry = StQry & "PkSale1,PkSale2,PkSale3,PkSale4,FPkSale1,FPkSale2,FPkSale3,FPkSale4,PackSize) values (N'"
                    StQry = StQry & BCode & "',N'" & .Item("StockName").ToString & "',N'" & .Item("Catg").ToString & "','" & .Item("Qty") & "','" & .Item("SPrice1") & "','"
                    StQry = StQry & .Item("SPrice2") & "','" & .Item("SPrice3") & "','" & .Item("SPrice4") & "','" & .Item("SPD1") & "','" & .Item("SPD2") & "','" & .Item("SPD3") & "','" & .Item("SPD4") & "','" & .Item("Reorder")
                    StQry = StQry & "',N'" & .Item("Station").ToString & "',N'" & .Item("UName").ToString & "','0','0','0','0','0','" & RegKey & "','"
                    StQry = StQry & .Item("PkSale1") & "','" & .Item("PkSale2") & "','" & .Item("PkSale3") & "','" & .Item("PkSale4") & "','0','0','0','0','" & .Item("PackingSize") & "')"

                    Dim S_ As String = ",PkSale1 = '" & .Item("PkSale1") & "',PkSale2 = '" & .Item("PkSale2") & "',PkSale3 = '" & .Item("PkSale3") & "',PkSale4 = '" & .Item("PkSale4") & "',PackSize = '" & .Item("PackingSize") & "'"
                    Dim StUpd As String = "Update TblStock set Catg=N'" & .Item("Catg").ToString & "',SPrice1 = '" & .Item("SPrice1") & "',SPrice2 = '" & .Item("SPrice2") & "',SPrice3 = '" & .Item("SPrice3")
                    StUpd = StUpd & "',SPrice4 = '" & .Item("SPrice4") & "',DSP1 = '" & .Item("SPD1") & "',DSP2 = '" & .Item("SPD2") & "',DSP3 = '" & .Item("SPD3") & "',DSP4 = '" & .Item("SPD4")
                    StUpd = StUpd & "',Reorder = '" & .Item("Reorder") & "',UName= N'" & .Item("UName").ToString & "'" & S_

                    M_ = M_ & "IF NOT EXISTS (SELECT Top(1) StockName FROM TblStock"
                    M_ = M_ & " WHERE Barcode = N'" & BCode & "' AND rKey= '" & RegKey & "' and Store = N'" & .Item("Station").ToString & "') BEGIN "
                    M_ = M_ & StQry & "  End ELSE "
                    M_ = M_ & StUpd & " Where Barcode = N'" & BCode & "' and rKey = '" & RegKey & "' and Store = N'" & .Item("Station").ToString & "';"

                    '###### For SqLite
                    Dim StQry_Lite As String = "INSERT INTO TblStock (Barcode,StockName,Catg,Qty,SPrice1,SPrice2,SPrice3,SPrice4,DSP1,DSP2,DSP3,DSP4,Reorder,Store,UName,FSPrice1,FSPrice2,FSPrice3,FSPrice4,CrStd,"
                    StQry_Lite = StQry_Lite & "PkSale1,PkSale2,PkSale3,PkSale4,FPkSale1,FPkSale2,FPkSale3,FPkSale4,PackSize) SELECT '"
                    StQry_Lite = StQry_Lite & BCode & "','" & .Item("StockName").ToString & "','" & .Item("Catg").ToString & "','" & .Item("Qty") & "','" & .Item("SPrice1") & "','"
                    StQry_Lite = StQry_Lite & .Item("SPrice2") & "','" & .Item("SPrice3") & "','" & .Item("SPrice4") & "','" & .Item("SPD1") & "','" & .Item("SPD2") & "','" & .Item("SPD3") & "','" & .Item("SPD4") & "','" & .Item("Reorder")
                    StQry_Lite = StQry_Lite & "','" & .Item("Station").ToString & "','" & .Item("UName").ToString & "','0','0','0','0','0','"
                    StQry_Lite = StQry_Lite & .Item("PkSale1") & "','" & .Item("PkSale2") & "','" & .Item("PkSale3") & "','" & .Item("PkSale4") & "','0','0','0','0','" & .Item("PackingSize") & "'"

                    Dim S_Lite As String = ",PkSale1 = '" & .Item("PkSale1") & "',PkSale2 = '" & .Item("PkSale2") & "',PkSale3 = '" & .Item("PkSale3") & "',PkSale4 = '" & .Item("PkSale4") & "',PackSize = '" & .Item("PackingSize") & "'"
                    Dim StUpd_Lite As String = "Update TblStock set Catg='" & .Item("Catg").ToString & "',SPrice1 = '" & .Item("SPrice1") & "',SPrice2 = '" & .Item("SPrice2") & "',SPrice3 = '" & .Item("SPrice3")
                    StUpd_Lite = StUpd_Lite & "',SPrice4 = '" & .Item("SPrice4") & "',DSP1 = '" & .Item("SPD1") & "',DSP2 = '" & .Item("SPD2") & "',DSP3 = '" & .Item("SPD3") & "',DSP4 = '" & .Item("SPD4")
                    StUpd_Lite = StUpd_Lite & "',Reorder = '" & .Item("Reorder") & "',UName= '" & .Item("UName").ToString & "'" & S_Lite

                    'SqLite_Sq = SqLite_Sq & "IF NOT EXISTS (SELECT StockName FROM TblStock"
                    'SqLite_Sq = SqLite_Sq & " WHERE Barcode = '" & BCode & "' and Store = '" & .Item("Station").ToString & "' LIMIT 1) BEGIN "
                    'SqLite_Sq = SqLite_Sq & StQry_Lite & "  End ELSE "
                    'SqLite_Sq = SqLite_Sq & StUpd_Lite & " Where Barcode = '" & BCode & "' and Store =N'" & .Item("Station").ToString & "';"
                    SqLite_Sq = SqLite_Sq & StQry_Lite & " FROM TblStock WHERE NOT EXISTS "
                    SqLite_Sq = SqLite_Sq & "(SELECT StockName FROM TblStock  WHERE Barcode = '" & BCode & "' and Store = '" & .Item("Station").ToString & "' LIMIT 1) LIMIT 1;"

                    SqLite_Sq = SqLite_Sq & StUpd_Lite & " WHERE Barcode = '" & BCode & "' and Store = '" & .Item("Station").ToString & "';"
                    'SqLite_Sq = SqLite_Sq & "(SELECT StockName FROM TblStock  WHERE Barcode = '" & BCode & "' and Store = '" & .Item("Station").ToString & "' LIMIT 1) LIMIT 1;"
                    '#### End SqLite
                Else
                    Dim StQry As String = "INSERT INTO TblStock (Barcode,StockName,Catg,Qty,FSPrice1,FSPrice2,FSPrice3,FSPrice4,DSP1,DSP2,DSP3,DSP4,Reorder,Store,UName,SPrice1,SPrice2,SPrice3,SPrice4,CrStd,rKey,"
                    StQry = StQry & "PkSale1,PkSale2,PkSale3,PkSale4,FPkSale1,FPkSale2,FPkSale3,FPkSale4,PackSize) values (N'"
                    StQry = StQry & BCode & "',N'" & .Item("StockName").ToString & "',N'" & .Item("Catg").ToString & "','" & .Item("Qty") & "','" & .Item("SPrice1") & "','"
                    StQry = StQry & .Item("SPrice2") & "','" & .Item("SPrice3") & "','" & .Item("SPrice4") & "','" & .Item("SPD1") & "','" & .Item("SPD2") & "','" & .Item("SPD3") & "','" & .Item("SPD4") & "','" & .Item("Reorder")
                    StQry = StQry & "',N'" & .Item("Station").ToString & "',N'" & .Item("UName").ToString & "','0','0','0','0','1','" & RegKey & "','0','0','0','0','"
                    StQry = StQry & .Item("PkSale1") & "','" & .Item("PkSale2") & "','" & .Item("PkSale3") & "','" & .Item("PkSale4") & "','" & .Item("PackingSize") & "')"

                    Dim S_ As String = ",FPkSale1 = '" & .Item("PkSale1") & "',FPkSale2 = '" & .Item("PkSale2") & "',FPkSale3 = '" & .Item("PkSale3") & "',FPkSale4 = '" & .Item("PkSale4") & "',PackSize = '" & .Item("PackingSize") & "'"
                    Dim StUpd As String = "Update TblStock set Catg=N'" & .Item("Catg").ToString & "',FSPrice1 = '" & .Item("SPrice1") & "',FSPrice2 = '" & .Item("SPrice2") & "',FSPrice3 = '" & .Item("SPrice3")
                    StUpd = StUpd & "',FSPrice4 = '" & .Item("SPrice4") & "',DSP1 = '" & .Item("SPD1") & "',DSP2 = '" & .Item("SPD2") & "',DSP3 = '" & .Item("SPD3") & "',DSP4 = '" & .Item("SPD4")
                    StUpd = StUpd & "',Reorder = '" & .Item("Reorder") & "',UName= N'" & .Item("UName").ToString & "'" & S_

                    M_ = M_ & "IF NOT EXISTS (SELECT Top(1) StockName FROM TblStock"
                    M_ = M_ & " WHERE Barcode = N'" & BCode & "' AND rKey= '" & RegKey & "' and Store = N'" & .Item("Station").ToString & "') BEGIN "
                    M_ = M_ & StQry & " End ELSE "
                    M_ = M_ & StUpd & " Where Barcode = N'" & BCode & "' and rKey = '" & RegKey & "' and Store = N'" & .Item("Station").ToString & "';"

                    '### SqLite
                    Dim StQry_Lite As String = "INSERT INTO TblStock (Barcode,StockName,Catg,Qty,FSPrice1,FSPrice2,FSPrice3,FSPrice4,DSP1,DSP2,DSP3,DSP4,Reorder,Store,UName,SPrice1,SPrice2,SPrice3,SPrice4,CrStd,"
                    StQry_Lite = StQry_Lite & "PkSale1,PkSale2,PkSale3,PkSale4,FPkSale1,FPkSale2,FPkSale3,FPkSale4,PackSize) SELECT '"
                    StQry_Lite = StQry_Lite & BCode & "','" & .Item("StockName").ToString & "','" & .Item("Catg").ToString & "','" & .Item("Qty") & "','" & .Item("SPrice1") & "','"
                    StQry_Lite = StQry_Lite & .Item("SPrice2") & "','" & .Item("SPrice3") & "','" & .Item("SPrice4") & "','" & .Item("SPD1") & "','" & .Item("SPD2") & "','" & .Item("SPD3") & "','" & .Item("SPD4") & "','" & .Item("Reorder")
                    StQry_Lite = StQry_Lite & "','" & .Item("Station").ToString & "','" & .Item("UName").ToString & "','0','0','0','0','1','0','0','0','0','"
                    StQry_Lite = StQry_Lite & .Item("PkSale1") & "','" & .Item("PkSale2") & "','" & .Item("PkSale3") & "','" & .Item("PkSale4") & "','" & .Item("PackingSize") & "'"

                    Dim S_Lite As String = ",FPkSale1 = '" & .Item("PkSale1") & "',FPkSale2 = '" & .Item("PkSale2") & "',FPkSale3 = '" & .Item("PkSale3") & "',FPkSale4 = '" & .Item("PkSale4") & "',PackSize = '" & .Item("PackingSize") & "'"
                    Dim StUpd_Lite As String = "Update TblStock set Catg='" & .Item("Catg").ToString & "',FSPrice1 = '" & .Item("SPrice1") & "',FSPrice2 = '" & .Item("SPrice2") & "',FSPrice3 = '" & .Item("SPrice3")
                    StUpd_Lite = StUpd_Lite & "',FSPrice4 = '" & .Item("SPrice4") & "',DSP1 = '" & .Item("SPD1") & "',DSP2 = '" & .Item("SPD2") & "',DSP3 = '" & .Item("SPD3") & "',DSP4 = '" & .Item("SPD4")
                    StUpd_Lite = StUpd_Lite & "',Reorder = '" & .Item("Reorder") & "',UName= '" & .Item("UName").ToString & "'" & S_Lite

                    'SqLite_Sq = SqLite_Sq & "IF NOT EXISTS (SELECT StockName FROM TblStock"
                    'SqLite_Sq = SqLite_Sq & " WHERE Barcode = '" & BCode & "' and Store = '" & .Item("Station").ToString & "' LIMIT 1) BEGIN "
                    'SqLite_Sq = SqLite_Sq & StQry_Lite & " End ELSE "
                    'SqLite_Sq = SqLite_Sq & StUpd_Lite & " Where Barcode = '" & BCode & "' and Store = '" & .Item("Station").ToString & "';"
                    SqLite_Sq = SqLite_Sq & StQry_Lite & " FROM TblStock WHERE NOT EXISTS "
                    SqLite_Sq = SqLite_Sq & "(SELECT StockName FROM TblStock  WHERE Barcode = '" & BCode & "' and Store = '" & .Item("Station").ToString & "' LIMIT 1) LIMIT 1;"

                    SqLite_Sq = SqLite_Sq & StUpd_Lite & " WHERE Barcode = '" & BCode & "' and Store = '" & .Item("Station").ToString & "';"
                    'SqLite_Sq = SqLite_Sq & "(SELECT StockName FROM TblStock  WHERE Barcode = '" & BCode & "' and Store = '" & .Item("Station").ToString & "' LIMIT 1) LIMIT 1;"
                    'End SqLite
                End If

                If SelectedCurrency = "" Then
                    M_ = M_ & "INSERT INTO TblPurchase (IDate,VNo,Barcode,StockName,Catg,Qty,Price,Store,AVrID,UName,Remark,SID,FPrice,CrAID,CrRate,RQty,RQtyRcd,RDateRcd,rKey) values ('"
                    M_ = M_ & LoginDate & "',N'" & VrNo & "',N'" & BCode & "',N'" & .Item("StockName").ToString & "',N'" & .Item("Catg").ToString & "','"
                    M_ = M_ & .Item("Qty") & "','" & .Item("BPrice") - .Item("BDis") & "',N'" & .Item("Station").ToString & "','" & VrAID + 1 & "',N'"
                    M_ = M_ & .Item("UName").ToString & "',N'" & .Item("Remark").ToString & "','" & CrdPurchase & "','0','0','0','0','','','" & RegKey & "');"

                    M_ = M_ & "INSERT INTO TblPurchasePrice (SName,Qty,Price,Store,rKey) values (N'"
                    M_ = M_ & BCode & "','" & .Item("Qty") & "','" & .Item("BPrice") - .Item("BDis") & "',N'" & .Item("Station").ToString & "','" & RegKey & "');"
                Else
                    M_ = M_ & "INSERT INTO TblPurchase (IDate,VNo,Barcode,StockName,Catg,Qty,Price,Store,AVrID,UName,Remark,SID,FPrice,CrAID,CrRate,RQty,RQtyRcd,RDateRcd,rKey) values ('"
                    M_ = M_ & LoginDate & "',N'" & VrNo & "',N'" & BCode & "',N'" & .Item("StockName").ToString & "',N'" & .Item("Catg").ToString & "','"
                    M_ = M_ & .Item("Qty") & "','0',N'" & .Item("Station").ToString & "','" & VrAID + 1 & "',N'"
                    M_ = M_ & .Item("UName").ToString & "',N'" & .Item("Remark").ToString & "','" & CrdPurchase & "','" & .Item("BPrice") - .Item("BDis") & "','" & Currency_AID & "','"
                    M_ = M_ & Currency_Rate & "','0','','','" & RegKey & "');"

                    M_ = M_ & "INSERT INTO TblPurchasePrice (SName,Qty,Price,Store,rKey) values (N'"
                    M_ = M_ & BCode & "','" & .Item("Qty") & "','" & (.Item("BPrice") - .Item("BDis")) * Currency_Rate & "',N'" & .Item("Station").ToString & "','" & RegKey & "');"

                    SqLite_Sq = SqLite_Sq & "INSERT INTO TblPurchasePrice (SName,Qty,Price,Store) values ('"
                    SqLite_Sq = SqLite_Sq & BCode & "','" & .Item("Qty") & "','" & (.Item("BPrice") - .Item("BDis")) * Currency_Rate & "',N'" & .Item("Station").ToString & "');"
                End If

                M_ = M_ & "IF NOT EXISTS (SELECT Top(1) Catg FROM TblCatg"
                M_ = M_ & " WHERE Catg = N'" & .Item("Catg").ToString & "' AND rKey= '" & RegKey & "') BEGIN INSERT INTO TblCatg (Catg,rKey) values (N'" & .Item("Catg").ToString & "','" & RegKey & "') End;"

                M_ = M_ & "IF NOT EXISTS (SELECT Top(1) UName FROM TblUnit"
                M_ = M_ & " WHERE UName = N'" & .Item("UName").ToString & "' AND rKey= '" & RegKey & "') BEGIN INSERT INTO TblUnit (UName,rKey) values (N'" & .Item("UName").ToString & "','" & RegKey & "') End;"
                'end
            End With
        Next

        '        'TblPurchasePrice SName,Qty,Price,Store
        Dim Abt As String = "ကုန်ဝယ်အတွက် ပေးငွေ"
        'If cboCashType.SelectedValue <> "1" Then
        If SelectedCurrency = "" Then
            'TblBalance AID,IDate,VNo,InAmt,OutAmt,InAmtC,OutAmtC,DisAmt,DisAmtC,CSAID,Abt,Remark,CrAID,CrRate,rKey
            M_ = M_ & "INSERT INTO TblBalance (IDate,VNo,InAmt,OutAmt,InAmtC,OutAmtC,DisAmt,DisAmtC,SAID,CAID,Abt,Remark,CrAID,CrRate,Edit_Std,InOutType,Store,rKey) values ('"
            M_ = M_ & LoginDate & "',N'" & VrNo & "','0','" & Out_Amt & "','0','0','0','0','" & CrdPurchase & "','0',N'" & Abt & "','','0','0','1','1',N'" & LoginStore & "','" & RegKey & "');"
        Else
            M_ = M_ & "INSERT INTO TblBalance (IDate,VNo,InAmt,OutAmt,InAmtC,OutAmtC,DisAmt,DisAmtC,SAID,CAID,Abt,Remark,CrAID,CrRate,Edit_Std,InOutType,Store,rKey) values ('"
            M_ = M_ & LoginDate & "',N'" & VrNo & "','0','0','0','" & Out_Amt & "','0','0','" & CrdPurchase & "','0',N'" & Abt & "','','" & Currency_AID & "','" & Currency_Rate & "','1','1',N'" & LoginStore & "','" & RegKey & "');"
        End If

        If M_ <> "" Then
            If CreateTBL(M_) = True Then
                If SqLite_Sq <> "" Then CreateTBL_Off(SqLite_Sq)

                'If St_OutPurchase = 1 And SelectedCurrency = "" Then
                '    Dim MaxAID As String = "(Select Top(1) Max(AID) From TblBalance  Where  rKey = '" & RegKey & "')"
                '    Dim CetAID As String = "(Select Top(1) AID From TblCounter Where Counter = N'" & LoginCounter & "' and rKey = '" & RegKey & "')"
                '    Dim BlStr As String = "INSERT INTO TblCounterInOut (IDate,CtrAID,InAmt,OutAmt,Abt,Remark,Usr,blAID,rKey) values ('"
                '    BlStr = BlStr & LoginDate & "'," & CetAID & ",'0','" & Out_Amt & "',N'အဝယ် ဘောက်ချာအမှတ်၊ " & VrNo & "',N'',N'" & LoginUser & "'," & MaxAID & ",'" & RegKey & "');"
                '    CreateTBL(BlStr)
                'End If

                MsgBox("Save Complete!")
                Dgv.DataSource = Nothing
                dt_Src.Rows.Clear()
                If S_AID <> 0 Then
                    Get_Supllier()
                    FrmPurchaseSupplier.cboSup.DataSource = Sup_Table
                    FrmPurchaseSupplier.cboSup.DisplayMember = "SName"
                End If
                'QLite_Stock_Table()
                LoadCatg()
                LoadUnit()
                txtClrs_1()
                If ChkLoginUserStd() = False Then
                    MsgBox(LoginUser & " သည် အခြား computer တွင်အသုံးပြုနေသည်။")
                    End
                End If
            End If
        End If
    End Sub
    Private Sub txtClrs_1()
        lblTotal.Text = "0"
        UC_POut2.lbl_SubTotal.Text = "0"
        ' UC_POut2.lbl_Discount.Text = "0"
    End Sub
    Private Sub Cal_Total()
        Dim Total_ As Double = 0
        Dim Discount_ As Double = 0
        For i As Integer = 0 To Dgv.Rows.Count - 1
            Total_ += Dgv.Rows(i).Cells(5).Value
            Discount_ += Dgv.Rows(i).Cells(6).Value * Dgv.Rows(i).Cells(3).Value
            If i < Dgv.Rows.Count - 1 Then Dgv.Rows(i).Cells(0).Value = i + 1
        Next
        lblTotal.Text = Tp(Total_)
        UC_POut2.lbl_SubTotal.Text = Tp(Total_ + Discount_)
        UC_POut2.lbl_Discount.Text = Tp(Discount_)
    End Sub
#Region "Text Over lay"

    'Sell Price Color Over Lay
    Private Sub txtSPrice1_TextChanged(sender As Object, e As EventArgs) Handles txtSPrice1.TextChanged
        If (txtSPrice1.Text = "လက်လီ") Then
            txtSPrice1.ForeColor = Color.Silver
            txtSPrice1.Font = Ft12_I
        Else
            txtSPrice1.ForeColor = Color.Black
            txtSPrice1.Font = Ft14b
        End If
    End Sub

    Private Sub txtSPrice1_MouseDown(sender As Object, e As MouseEventArgs) Handles txtSPrice1.MouseDown
        If txtSPrice1.Text = "လက်လီ" Then
            txtSPrice1.Text = "0"
        End If
    End Sub
    Private Sub txtSPrice1_GotFocus(sender As Object, e As EventArgs) Handles txtSPrice1.GotFocus
        If txtSPrice1.Text = "လက်လီ" Then
            txtSPrice1.Text = "0"
        End If
    End Sub


    Private Sub txtSPrice2_TextChanged(sender As Object, e As EventArgs) Handles txtSPrice2.TextChanged
        If (txtSPrice2.Text = "လက်ကား ၁") Then
            txtSPrice2.ForeColor = Color.Silver
            txtSPrice2.Font = Ft12_I
        Else
            txtSPrice2.ForeColor = Color.Black
            txtSPrice2.Font = Ft14b
        End If
    End Sub

    Private Sub txtSPrice2_MouseDown(sender As Object, e As MouseEventArgs) Handles txtSPrice2.MouseDown
        If txtSPrice2.Text = "လက်ကား ၁" Then
            txtSPrice2.Text = "0"
        End If
    End Sub
    Private Sub txtSPrice2_GotFocus(sender As Object, e As EventArgs) Handles txtSPrice2.GotFocus
        If txtSPrice2.Text = "လက်ကား ၁" Then
            txtSPrice2.Text = "0"
        End If
    End Sub

    Private Sub txtSPrice3_TextChanged(sender As Object, e As EventArgs) Handles txtSPrice3.TextChanged
        If (txtSPrice3.Text = "လက်ကား ၂") Then
            txtSPrice3.ForeColor = Color.Silver
            txtSPrice3.Font = Ft12_I
        Else
            txtSPrice3.ForeColor = Color.Black
            txtSPrice3.Font = Ft14b
        End If
    End Sub

    Private Sub txtSPrice3_MouseDown(sender As Object, e As MouseEventArgs) Handles txtSPrice3.MouseDown
        If txtSPrice3.Text = "လက်ကား ၂" Then
            txtSPrice3.Text = "0"
        End If
    End Sub
    Private Sub txtSPrice3_GotFocus(sender As Object, e As EventArgs) Handles txtSPrice3.GotFocus
        If txtSPrice3.Text = "လက်ကား ၂" Then
            txtSPrice3.Text = "0"
        End If
    End Sub

    Private Sub txtSPrice4_TextChanged(sender As Object, e As EventArgs) Handles txtSPrice4.TextChanged
        If (txtSPrice4.Text = "လက်ကား ၃") Then
            txtSPrice4.ForeColor = Color.Silver
            txtSPrice4.Font = Ft12_I
        Else
            txtSPrice4.ForeColor = Color.Black
            txtSPrice4.Font = Ft14b
        End If
    End Sub

    Private Sub txtSPrice4_MouseDown(sender As Object, e As MouseEventArgs) Handles txtSPrice4.MouseDown
        If txtSPrice4.Text = "လက်ကား ၃" Then
            txtSPrice4.Text = "0"
        End If
    End Sub
    Private Sub txtSPrice4_GotFocus(sender As Object, e As EventArgs) Handles txtSPrice4.GotFocus
        If txtSPrice4.Text = "လက်ကား ၃" Then
            txtSPrice4.Text = "0"
        End If
    End Sub

    'Packing
    Private Sub txtSPkPrice1_TextChanged(sender As Object, e As EventArgs) Handles txtSPkPrice1.TextChanged
        If (txtSPkPrice1.Text = "လက်လီ") Then
            txtSPkPrice1.ForeColor = Color.Silver
            txtSPkPrice1.Font = Ft12_I
        Else
            txtSPkPrice1.ForeColor = Color.Black
            txtSPkPrice1.Font = Ft14b
        End If
    End Sub

    Private Sub txtSPkPrice1_MouseDown(sender As Object, e As MouseEventArgs) Handles txtSPkPrice1.MouseDown
        If txtSPkPrice1.Text = "လက်လီ" Then
            txtSPkPrice1.Text = "0"
        End If
    End Sub
    Private Sub txtSPkPrice1_GotFocus(sender As Object, e As EventArgs) Handles txtSPkPrice1.GotFocus
        If txtSPkPrice1.Text = "လက်လီ" Then
            txtSPkPrice1.Text = "0"
        End If
    End Sub


    Private Sub txtSPkPrice2_TextChanged(sender As Object, e As EventArgs) Handles txtSPkPrice2.TextChanged
        If (txtSPkPrice2.Text = "လက်ကား ၁") Then
            txtSPkPrice2.ForeColor = Color.Silver
            txtSPkPrice2.Font = Ft12_I
        Else
            txtSPkPrice2.ForeColor = Color.Black
            txtSPkPrice2.Font = Ft14b
        End If
    End Sub

    Private Sub txtSPkPrice2_MouseDown(sender As Object, e As MouseEventArgs) Handles txtSPkPrice2.MouseDown
        If txtSPkPrice2.Text = "လက်ကား ၁" Then
            txtSPkPrice2.Text = "0"
        End If
    End Sub
    Private Sub txtSPkPrice2_GotFocus(sender As Object, e As EventArgs) Handles txtSPkPrice2.GotFocus
        If txtSPkPrice2.Text = "လက်ကား ၁" Then
            txtSPkPrice2.Text = "0"
        End If
    End Sub

    Private Sub txtSPkPrice3_TextChanged(sender As Object, e As EventArgs) Handles txtSPkPrice3.TextChanged
        If (txtSPkPrice3.Text = "လက်ကား ၂") Then
            txtSPkPrice3.ForeColor = Color.Silver
            txtSPkPrice3.Font = Ft12_I
        Else
            txtSPkPrice3.ForeColor = Color.Black
            txtSPkPrice3.Font = Ft14b
        End If
    End Sub

    Private Sub txtSPkPrice3_MouseDown(sender As Object, e As MouseEventArgs) Handles txtSPkPrice3.MouseDown
        If txtSPkPrice3.Text = "လက်ကား ၂" Then
            txtSPkPrice3.Text = "0"
        End If
    End Sub
    Private Sub txtSPkPrice3_GotFocus(sender As Object, e As EventArgs) Handles txtSPkPrice3.GotFocus
        If txtSPkPrice3.Text = "လက်ကား ၂" Then
            txtSPkPrice3.Text = "0"
        End If
    End Sub

    Private Sub txtSPkPrice4_TextChanged(sender As Object, e As EventArgs) Handles txtSPkPrice4.TextChanged
        If (txtSPkPrice4.Text = "လက်ကား ၃") Then
            txtSPkPrice4.ForeColor = Color.Silver
            txtSPkPrice4.Font = Ft12_I
        Else
            txtSPkPrice4.ForeColor = Color.Black
            txtSPkPrice4.Font = Ft14b
        End If
    End Sub

    Private Sub txtSPkPrice4_MouseDown(sender As Object, e As MouseEventArgs) Handles txtSPkPrice4.MouseDown
        If txtSPkPrice4.Text = "လက်ကား ၃" Then
            txtSPkPrice4.Text = "0"
        End If
    End Sub
    Private Sub txtSPkPrice4_GotFocus(sender As Object, e As EventArgs) Handles txtSPkPrice4.GotFocus
        If txtSPkPrice4.Text = "လက်ကား ၃" Then
            txtSPkPrice4.Text = "0"
        End If
    End Sub

#End Region
End Class

