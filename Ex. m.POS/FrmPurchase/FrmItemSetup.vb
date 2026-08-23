Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq

Public Class FrmItemSetup
    Dim isStockIsNew As Boolean
    Private isSaleUnitInsert As Boolean
    Private Sub LoadCatg()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select Catg From TblCatg Group By Catg", con_off) 'Group By Catg
        da.Fill(ds, "A")

        Dim R As DataRow = ds.Tables("A").NewRow
        R("Catg") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        cboCatg.DataSource = ds.Tables("A")
        cboCatg.DisplayMember = "Catg"
    End Sub
    Private Sub LoadBrdName()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select BrdnName From TblBrdnName Group By BrdnName", con_off) 'Group By Catg
        da.Fill(ds, "A")
        Dim R As DataRow = ds.Tables("A").NewRow
        R("BrdnName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        cboBrdName.DataSource = ds.Tables("A")
        cboBrdName.DisplayMember = "BrdnName"
    End Sub
    Private Sub LoadUnit()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select UName From TblUnit Group By UName", con_off)
        da.Fill(ds, "A")
        Dim R As DataRow = ds.Tables("A").NewRow
        R("UName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        cboPUnit.DataSource = ds.Tables("A")
        cboPUnit.DisplayMember = "UName"
    End Sub
    Private Sub LoadSaleUnit()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select sUName From TblSaleUnit Group By sUName", con_off)
        da.Fill(ds, "A")
        Dim R As DataRow = ds.Tables("A").NewRow
        R("sUName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        cboSUnit.DataSource = ds.Tables("A")
        cboSUnit.DisplayMember = "sUName"
    End Sub
    Private Sub btnSave_Click_1(sender As Object, e As EventArgs) Handles btnSave.Click
        DoSU()
    End Sub
    Private Sub DoSU()
        txtBarcode.Text = UnUsedRemove(txtBarcode.Text)
        txtStName.Text = UnUsedRemove(txtStName.Text)
        cboCatg.Text = UnUsedRemove(cboCatg.Text)
        cboSubCatg.Text = UnUsedRemove(cboSubCatg.Text)
        cboBrdName.Text = UnUsedRemove(cboBrdName.Text)

        txtReorder.Text = ChangeNumber(txtReorder.Text)
        'If cboStore.Text = "" Then
        '    MsgBox("ဆိုင် / ဆိုင်ခွဲ ရွေးချယ်ပါ")
        '    cboStore.Focus()
        '    Exit Sub
        'End If
        If txtBarcode.Text = "" Then
            MsgBox("Barcode ထည့်ပါ။")
            txtBarcode.Focus()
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

        If cboSubCatg.Text = "" Then
            MsgBox("အမျိုးအစားခွဲ ထည့်ပါ။")
            cboSubCatg.Focus()
            Exit Sub
        End If

        If cboPUnit.Text = "" Then
            MsgBox("Main unit ထည့်ပါ။")
            cboPUnit.Focus()
            Exit Sub
        End If
        If txtSaleUName.Text = "" Then
            MsgBox("အရောင်း unit မှားနေသည်။")
            cboPUnit.Focus()
            Exit Sub
        End If
        SaveItem()
        txtBarcode.Enabled = True
    End Sub
    Private Sub ClrsUnNeed()
        cboPUnit.Text = UnUsedRemove(cboPUnit.Text)
        txtSaleUName.Text = UnUsedRemove(txtSaleUName.Text)
        cbo1Unit.Text = UnUsedRemove(cbo1Unit.Text)
        cbo2Unit.Text = UnUsedRemove(cbo2Unit.Text)
        cbo3Unit.Text = UnUsedRemove(cbo3Unit.Text)
        cbo4Unit.Text = UnUsedRemove(cbo4Unit.Text)
    End Sub
    Private Function ChkUnitName() As String
        Dim rtn As String = ""
        Dim units As New List(Of String) From {
    cboPUnit.Text,
    cbo2Unit.Text,
    cbo3Unit.Text,
    cbo4Unit.Text}
        ' Blank မစစ်ချင်ရင် Remove
        units = units.Where(Function(x) x <> "").ToList()
        ' တူနေတဲ့ Unit ရှာ
        Dim duplicateUnit As String =
    units.GroupBy(Function(x) x).
          Where(Function(g) g.Count() > 1).
          Select(Function(g) g.Key).
          FirstOrDefault()
        If duplicateUnit IsNot Nothing Then
            rtn = "Unit တူနေပါတယ် : " & duplicateUnit
            'Exit Sub
        End If

        Return rtn
    End Function
    Private Function Chk() As String
        If cbo1Unit.Text = "" Then
            Return "1st Unit အမည်ထည့်ရမည်။"
        End If
        Dim u1q As Double = ChangeNumber(txt1Unit.Text)
        Dim u2q As Double = ChangeNumber(txt2Unit.Text)
        Dim u3q As Double = ChangeNumber(txt3Unit.Text)
        Dim u4q As Double = ChangeNumber(txt4Unit.Text)
        If u1q = 0 Then
            Return "1st Unit Qty အမည်ထည့်ရမည်။"
        End If
        If u2q > 0 And cbo2Unit.Text = "" Then
            Return "2nd Unit Qty ထည့်လျှင် Unit အမည်ပါထည့်ရမည်။"
        End If
        If u2q = 0 And cbo2Unit.Text <> "" Then
            Return "2nd Unit ထည့်လျှင် 2nd Unit Qty အမည်ပါထည့်ရမည်။"
        End If

        If u2q > 0 And cbo2Unit.Text <> "" Then
            If u3q > 0 And cbo3Unit.Text = "" Then
                Return "3rd Unit Qty ထည့်လျှင် Unit အမည်ပါထည့်ရမည်။"
            End If
            If u3q = 0 And cbo3Unit.Text <> "" Then
                Return "3rd Unit ထည့်လျှင် 2rd Unit Qty အမည်ပါထည့်ရမည်။"
            End If

            If u3q > 0 And cbo3Unit.Text <> "" Then
                If u4q > 0 And cbo4Unit.Text = "" Then
                    Return "4th Unit Qty ထည့်လျှင် Unit အမည်ပါထည့်ရမည်။"
                End If
                If u4q = 0 And cbo4Unit.Text <> "" Then
                    Return "4th Unit ထည့်လျှင် 4th Unit Qty အမည်ပါထည့်ရမည်။"
                End If
            Else
                txt3Unit.Text = "0"
                cbo3Unit.Text = ""

                txt4Unit.Text = "0"
                cbo4Unit.Text = ""
            End If
        Else
            txt2Unit.Text = "0"
            cbo2Unit.Text = ""

            txt3Unit.Text = "0"
            cbo3Unit.Text = ""

            txt4Unit.Text = "0"
            cbo4Unit.Text = ""
        End If
        Return ""
    End Function
    Private Async Sub SaveItem()
        ClrsUnNeed()
        If cboPUnit.Text = "" Then
            MsgBox("Main unit ထည့်ပါ")
            Exit Sub
        End If
        If txtSaleUName.Text = "" Then
            MsgBox("အရောင်း unit အမည်ထည့်ရမည်။")
            Exit Sub
        End If
        If cbo1Unit.Text = "" Then
            MsgBox("1st Unit အမည်ထည့်ရမည်။")
            Exit Sub
        End If
        Dim fg As String = ChkUnitName()
        If fg <> "" Then
            MsgBox(fg)
            Exit Sub
        End If

        Dim u1q As Double = ChangeNumber(txt1Unit.Text)
        Dim u2q As Double = ChangeNumber(txt2Unit.Text)
        Dim u3q As Double = ChangeNumber(txt3Unit.Text)
        Dim u4q As Double = ChangeNumber(txt4Unit.Text)
        Dim rData As String = Chk()
        If rData <> "" Then
            MsgBox(rData)
            Exit Sub
        End If

        Dim cStd As Integer = 0
        If chkSaleCury.Checked Then cStd = 1

        Dim isConsig As Integer = 0
        If chkConsig.Checked And is_Consigment Then isConsig = 1

        Dim jsonObject As New JObject()
        'jsonObject("cboPUnit") = cboPUnit.Text
        'jsonObject("txtSaleUName") = txtSaleUName.Text
        jsonObject("cbo1Unit") = cbo1Unit.Text
        jsonObject("cbo2Unit") = cbo2Unit.Text
        jsonObject("cbo3Unit") = cbo3Unit.Text
        jsonObject("cbo4Unit") = cbo4Unit.Text
        jsonObject("u1q") = u1q.ToString
        jsonObject("u2q") = u2q.ToString
        jsonObject("u3q") = u3q.ToString
        jsonObject("u4q") = u4q.ToString
        jsonObject("cboPUnit") = cboPUnit.Text
        jsonObject("cboSUnit") = txtSaleUName.Text 'cboSUnit.Text
        jsonObject("rkey") = RegKey
        jsonObject("Store") = LoginStore ' cboStore.Text
        jsonObject("Barcode") = txtBarcode.Text
        jsonObject("RegAcNo") = RegAcNo
        jsonObject("cStd") = cStd
        jsonObject("isConsig") = isConsig
        jsonObject("txtStName") = txtStName.Text
        jsonObject("STName") = txtStName.Text
        jsonObject("cboCatg") = cboCatg.Text
        jsonObject("txtReorder") = txtReorder.Text
        jsonObject("cboSubCatg") = cboSubCatg.Text
        jsonObject("cboBrdName") = cboBrdName.Text
        jsonObject("shortName") = MMWords(txtStName.Text)
        jsonObject("is_ImeiUsed") = is_ImeiUsed

        Dim isNoQty As Integer = 0
        If chkNoQty.Checked Then isNoQty = 1
        Dim isNoTax As Integer = 0
        If chkNoTax.Checked Then isNoTax = 1
        jsonObject("isNoQty") = isNoQty
        jsonObject("isNoTax") = isNoTax
        Dim savedBarcode As String = txtBarcode.Text.Trim()
        Dim saveSucceeded As Boolean = False
        Try
            Dim orderList As New List(Of Dictionary(Of String, String))()
            Dim jsonToSend As String = jsonObject.ToString()
            Me.Cursor = Cursors.WaitCursor
            Dim responseDict As Dictionary(Of String, Object) = PostJsonToApi("Stock/SaveItem_NoSalePrice", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If responseDict.ContainsKey("message") Then
                If responseDict("std") = 0 Then
                    saveSucceeded = True
                    Dim OffChk As Integer = GetString_to_ID_off("Select  AID From TblStock Where UPPER(Barcode) = UPPER('" & txtBarcode.Text &
                                                    "') and UPPER(Store) = UPPER('" & LoginStore & "') LIMIT 1")
                    Dim ExcuteSLite As String = ""
                    Dim SLite As String = responseDict("sliite").ToString
                    If OffChk = 0 Then
                        ExcuteSLite = ExcuteSLite & SLite
                    Else
                        ExcuteSLite = ExcuteSLite & "Update TblStock set StockName = '" & txtStName.Text & "',Catg = '" & cboCatg.Text &
                        "',UName = '" & cboPUnit.Text & "',sUName = '" & txtSaleUName.Text & "',SubCatg = '" & cboSubCatg.Text & "',BrdnName = '" &
                        cboBrdName.Text & "',SrtSName = '" & MMWords(txtStName.Text) & "',Reorder = '" & txtReorder.Text &
                        "',CrStd = '" & cStd & "',isConsign = '" & isConsig & "',isNoStock = '" & isNoQty & "',isNoTax = '" & isNoTax &
                        "' Where UPPER(Barcode) = UPPER('" & txtBarcode.Text & "') and UPPER(Store) = UPPER('" & LoginStore & "')«"
                    End If
                    Dim StdCatg As String = GetID_to_String_off("SELECT Catg FROM TblCatg  WHERE  UPPER(Catg) = UPPER('" & cboCatg.Text & "') and UPPER(SubCatg) = UPPER('" & cboSubCatg.Text & "') LIMIT 1")
                    If StdCatg = "" Then
                        ExcuteSLite = ExcuteSLite & "INSERT INTO TblCatg (Catg,SubCatg) values ('" & cboCatg.Text & "','" & cboSubCatg.Text & "')«"
                    End If
                    Dim StdUnit As String = GetID_to_String_off("SELECT UName FROM TblUnit  WHERE UPPER(UName) = UPPER('" & cboPUnit.Text & "') LIMIT 1")
                    If StdUnit = "" Then
                        ExcuteSLite = ExcuteSLite & "INSERT INTO TblUnit (UName) values ('" & cboPUnit.Text & "')«"
                    End If

                    Dim StdBrdName As String = GetID_to_String_off("SELECT BrdnName FROM TblBrdnName  WHERE UPPER(BrdnName) = UPPER('" & cboBrdName.Text & "') LIMIT 1")
                    If StdBrdName = "" Then
                        ExcuteSLite = ExcuteSLite & "INSERT INTO TblBrdnName (BrdnName) values ('" & cboBrdName.Text & "')«"
                    End If
                    If ExcuteSLite <> "" Then
                        CreateTBL_Off(ExcuteSLite.Replace("«", ";"))
                        SendNoti("", ExcuteSLite)
                    End If
                    If responseDict("isUnitInsert") = 1 Then isSaleUnitInsert = True
                    If ExcuteSLite <> "" Then
                        LoadCatg()
                        LoadUnit()
                        LoadBrdName()
                    End If
                    'SQL 018 keeps the cloud V2 master in sync through triggers. Pull only the
                    'incremental V2 changes so Purchase can resolve FactorToBase locally.
                    Await Get_CloudUnitConversionV2()
                    SendNoti("UnitV2", "")
                    txtClrs_SUnit()
                    isStockIsNew = False
                    txtBarcode.Text = ""
                    txtStName.Text = ""
                    txtReorder.Text = "0"
                    chkConsig.Enabled = True
                    chkConsig.Checked = False
                    chkSaleCury.Checked = False
                    txtBarcode.Focus()
                End If
                MsgBox(responseDict("message").ToString)
                If saveSucceeded AndAlso UCPurchase.U IsNot Nothing AndAlso Not UCPurchase.U.IsDisposed Then
                    If UCPurchase.U.SelectItemAfterSetup(savedBarcode) Then
                        Me.DialogResult = DialogResult.OK
                        Me.Close()
                    End If
                End If
            End If
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub txtClrs_SUnit()
        isStockIsNew = True
        txtSaleUName.Text = ""
        cbo1Unit.Text = ""
        cbo2Unit.Text = ""
        cbo3Unit.Text = ""
        cbo4Unit.Text = ""
        txt1Unit.Text = ""
        txt2Unit.Text = ""
        txt3Unit.Text = ""
        txt4Unit.Text = ""

        cboCatg.Text = ""
        cboSubCatg.Text = ""
        cboBrdName.Text = ""
        txtStName.Text = ""
        chkConsig.Checked = False
        chkSaleCury.Checked = False
        chkNoQty.Checked = False
        chkNoTax.Checked = False

        chkSaleCury.Enabled = True
        chkConsig.Enabled = True
        chkNoQty.Enabled = True

        txtReorder.Text = "0"
        cboPUnit.Text = ""
        lblPU1.Text = ""
        lblPU2.Text = ""
        lblPU3.Text = ""
        lblPU4.Text = ""
    End Sub

    Private Sub FrmItemSetup_Load(sender As Object, e As EventArgs) Handles Me.Load
        txtClrs_SUnit()
        If Std_Currency <> "" Then
            chkSaleCury.Visible = True
            chkSaleCury.Text = Std_Currency & "Sale"
        Else
            chkSaleCury.Visible = False
        End If

        LoadForStockRegister()
        chkSaleCury.Checked = False
        If Std_Currency <> "" Then
            chkSaleCury.Visible = True
        Else
            chkSaleCury.Visible = False
        End If
        chkConsig.Checked = False
        If is_Consigment Then
            chkConsig.Visible = True
        Else
            chkConsig.Visible = False
        End If

        isStockIsNew = True
        'LoadCatg()
        'LoadUnit()
        'LoadBrdName()
        LoadSaleUnit()
        isSaleUnitInsert = False
        txtBarcode.Enabled = True
    End Sub
    Private Sub LoadForStockRegister()
        LoadCatg()
        LoadBrdName()

        Dim sq As String = "Select DISTINCT u1Name From TblSaleUnit"
        LoadComboxAID_off(cbo1Unit, sq)
        LoadComboxAID_off(cbo2Unit, "Select DISTINCT u2Name From TblSaleUnit")
        LoadComboxAID_off(cbo3Unit, "Select DISTINCT u3Name From TblSaleUnit")
        LoadComboxAID_off(cbo4Unit, "Select DISTINCT u4Name From TblSaleUnit")
        LoadUnit()
    End Sub
    Private Sub FrmItemSetup_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        If isSaleUnitInsert Then
            Get_CloudTblSaleUnit()
            SendNoti("SaleUnit", "")
        End If
    End Sub
#Region "FindStock"
    Private Sub txtBarcode_KeyDown(sender As Object, e As KeyEventArgs) Handles txtBarcode.KeyDown
        Select Case e.KeyData
            Case Keys.Down
                If pnlStockHints.Visible = True And DataGridView1.RowCount > 0 Then
                    DataGridView1.Focus()
                    DataGridView1.Rows(0).Selected = True
                End If
            Case Keys.Enter
                pnlStockHints.Visible = False
                StockSerachForRegUpdate()
        End Select
    End Sub

    Private Sub txtBarcode_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtBarcode.TextChanged
        If txtBarcode.Text <> "" Then
            pnlStockHints.Visible = True

            Find_List_ForReg("(UPPER(Barcode) like UPPER('" & txtBarcode.Text & "%') or UPPER(SrtSName) like UPPER('" &
                             txtBarcode.Text & "%'))  and UPPER(Store) = UPPER('" & LoginStore & "')  order by Barcode")
        Else
            pnlStockHints.Visible = False
        End If
    End Sub
    Private Sub Find_List_ForReg(ByVal v1 As String)
        Try
            DataGridView1.Rows.Clear()
            Dim ds As New DataSet
            ds = New DataSet()
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select * From TblStock Where " & v1 & " LIMIT 100", con_off)
            da.Fill(ds, "A")
            If ds.Tables("A").Rows().Count > 0 Then
                For j As Integer = 0 To ds.Tables("A").Rows().Count - 1
                    DataGridView1.Rows.Add()
                    With ds.Tables("A").Rows(j)
                        DataGridView1.Rows(j).Cells(0).Value = .Item("Barcode").ToString
                        DataGridView1.Rows(j).Cells(1).Value = .Item("StockName").ToString
                        DataGridView1.Rows(j).Height = 25
                        'j += 1
                    End With
                Next
            Else
                pnlStockHints.Visible = False
            End If
        Catch ex As Exception
            MsgBox("Error : " & ex.Message)
        End Try
    End Sub
    Private Sub DataGridView1_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellDoubleClick
        Try
            txtBarcode.Text = DataGridView1.CurrentRow.Cells(0).Value
            txtBarcode.Focus()
        Catch ex As Exception
        End Try
        pnlStockHints.Visible = False
    End Sub
    Private Sub DataGridView1_KeyDown(sender As Object, e As KeyEventArgs) Handles DataGridView1.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Try
                    txtBarcode.Text = DataGridView1.CurrentRow.Cells(0).Value
                    txtBarcode.Focus()
                Catch ex As Exception
                End Try
                pnlStockHints.Visible = False
            Case Keys.Up
                If pnlStockHints.Visible = True And DataGridView1.RowCount > 0 And DataGridView1.CurrentRow.Index = 0 Then
                    txtBarcode.Focus()
                End If
        End Select
    End Sub
    Private Sub StockSerachForRegUpdate()
        If txtBarcode.Text <> "" Then
            Dim dt As DataTable
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("txtBCode") = txtBarcode.Text
            jsonObject("LoginStore") = LoginStore
            Dim jsonToSend As String = jsonObject.ToString()
            Try
                Me.Cursor = Cursors.WaitCursor
                Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Purchase/SearchStockAllColumn", jsonToSend)
                Me.Cursor = Cursors.Arrow
                If api.Success Then
                    dt = api.Table
                Else
                    MsgBox(api.Message)
                    Exit Sub
                End If
            Catch ex As Exception
                Me.Cursor = Cursors.Arrow
            End Try
            If dt.Rows().Count > 0 Then
                With dt.Rows(0)
                    Find_SaleUnit_ForReg(.Item("sUName"))
                    txtStName.Text = .Item("StockName").ToString
                    'txtPurchasePrice.Text = .Item("PPrice").ToString
                    cboPUnit.Text = .Item("UName")
                    txtSaleUName.Text = .Item("sUName")
                    cboCatg.Text = .Item("Catg").ToString
                    txtReorder.Text = .Item("Reorder").ToString
                    cboSubCatg.Text = .Item("SubCatg").ToString
                    cboBrdName.Text = .Item("BrdnName").ToString
                    If .Item("isConversion") = 1 Then
                        chkSaleCury.Enabled = False
                        chkConsig.Enabled = False
                        chkNoQty.Enabled = False
                    Else
                        chkSaleCury.Enabled = True
                        chkConsig.Enabled = True
                        chkNoQty.Enabled = True

                        If .Item("CrStd") = 0 Then
                            chkSaleCury.Checked = False
                        Else
                            chkSaleCury.Checked = True
                        End If
                        If .Item("isConsign") = 0 Then
                            chkConsig.Checked = False
                        Else
                            chkConsig.Checked = True
                        End If
                        If .Item("isNoStock") = 0 Then
                            chkNoQty.Checked = False
                        Else
                            chkNoQty.Checked = True
                        End If
                    End If
                    If .Item("isNoTax") = 0 Then
                        chkNoTax.Checked = False
                    Else
                        chkNoTax.Checked = True
                    End If
                End With
                isStockIsNew = False
            Else
                txtClrs_SUnit()
                txtStName.Focus()
            End If
        Else
            txtClrs_SUnit()
            txtStName.Focus()
        End If
    End Sub
    Private Sub Find_SaleUnit_ForReg(ByVal v1 As String)
        Try
            Dim ds As New DataSet
            ds = New DataSet()
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select pUName,sUName,u1Name,u2Name,u3Name,u4Name,u1Qty,u2Qty,u3Qty,u4Qty From TblSaleUnit Where UPPER(sUName) = UPPER('" & v1 & "') LIMIT 1", con_off)
            da.Fill(ds, "A")
            If ds.Tables("A").Rows().Count > 0 Then
                With ds.Tables("A").Rows(0)
                    'Dim s_ As String = .Item("u1Qty") & " - " & .Item("u1Name")
                    'If .Item("u2Name") <> "" Then s_ = s_ & ", " & .Item("u2Qty") & " - " & .Item("u2Name")
                    'If .Item("u3Name") <> "" Then s_ = s_ & ", " & .Item("u3Qty") & " - " & .Item("u3Name")
                    'If .Item("u4Name") <> "" Then s_ = s_ & ", " & .Item("u4Qty") & " - " & .Item("u4Name")

                    txt1Unit.Text = ds.Tables("A").Rows(0).Item("u1Qty")
                    cbo1Unit.Text = ds.Tables("A").Rows(0).Item("u1Name")

                    txt2Unit.Text = ds.Tables("A").Rows(0).Item("u2Qty")
                    cbo2Unit.Text = ds.Tables("A").Rows(0).Item("u2Name")

                    txt3Unit.Text = ds.Tables("A").Rows(0).Item("u3Qty")
                    cbo3Unit.Text = ds.Tables("A").Rows(0).Item("u3Name")

                    txt4Unit.Text = ds.Tables("A").Rows(0).Item("u4Qty")
                    cbo4Unit.Text = ds.Tables("A").Rows(0).Item("u4Name")
                End With
            Else
                'DgvPrice.Rows.Clear()
            End If

        Catch ex As Exception
            MsgBox("Error : " & ex.Message)
        End Try
    End Sub
    Private Sub txt1Unit_KeyDown(sender As Object, e As KeyEventArgs) Handles txt1Unit.KeyDown, txt2Unit.KeyDown, txt4Unit.KeyDown, txt3Unit.KeyDown, cbo1Unit.KeyDown, cbo2Unit.KeyDown, cbo3Unit.KeyDown, cbo4Unit.KeyDown
        Select Case e.KeyData
            Case Keys.F1
                DoSU()
        End Select
    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        FrmAddPUnit.ShowDialog()
        LoadUnit()
    End Sub

    Private Sub SUName()
        'SalePrice()
        Dim rtn As String = ""
        If cbo1Unit.Text <> "" Then rtn = rtn & txt1Unit.Text & cbo1Unit.Text & " "
        If cbo2Unit.Text <> "" Then rtn = rtn & txt2Unit.Text & cbo2Unit.Text & " "
        If cbo3Unit.Text <> "" Then rtn = rtn & txt3Unit.Text & cbo3Unit.Text & " "
        If cbo4Unit.Text <> "" Then rtn = rtn & txt4Unit.Text & cbo4Unit.Text '& " "
        If cbo1Unit.Text = "" And cbo2Unit.Text = "" And cbo3Unit.Text = "" And cbo4Unit.Text = "" Then
            txtSaleUName.Text = ""
        Else
            txtSaleUName.Text = rtn.Trim
        End If
    End Sub

    Private Sub cboPUnit_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboPUnit.SelectedIndexChanged
        If cboPUnit.Text <> "" Then
            lblPU1.Text = "၁ " & cboPUnit.Text & " ="
            txt1Unit.Text = "1"
            cbo1Unit.Text = cboPUnit.Text
        Else
            lblPU1.Text = ""
            txt1Unit.Text = ""
            cbo1Unit.Text = ""
        End If
    End Sub
    Private Sub cbo1Unit_TextChanged(sender As Object, e As EventArgs) Handles cbo1Unit.TextChanged
        If cbo1Unit.Text <> "" Then
            SUName()
            lblPU2.Text = "၁ " & cbo1Unit.Text & " ="
        Else
            lblPU2.Text = ""
        End If
    End Sub
    Private Sub cbo2Unit_TextChanged(sender As Object, e As EventArgs) Handles cbo2Unit.TextChanged
        If cbo2Unit.Text <> "" Then
            SUName()
            lblPU3.Text = "၁ " & cbo2Unit.Text & " ="
        Else
            lblPU3.Text = ""
        End If
    End Sub
    Private Sub cbo3Unit_TextChanged(sender As Object, e As EventArgs) Handles cbo3Unit.TextChanged
        If cbo3Unit.Text <> "" Then
            SUName()
            lblPU4.Text = "၁ " & cbo3Unit.Text & " ="
        Else
            lblPU4.Text = ""
        End If
    End Sub
    Private Sub cbo4Unit_TextChanged(sender As Object, e As EventArgs) Handles cbo4Unit.TextChanged
        SUName()
    End Sub
#End Region
End Class