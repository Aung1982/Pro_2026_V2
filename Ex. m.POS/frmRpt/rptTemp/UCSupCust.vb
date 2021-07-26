Imports System.Data.SqlClient
Imports System.Data.SQLite

Public Class UCSupCust
    Public Shared U As UCSupCust
    Public Shared Dgv_Cust As DataGridView
    Public Shared Dgv_Cust2 As DataGridView
    Public Shared Dgv_Sup As DataGridView
    Public Shared Dgv_Sup2 As DataGridView
    Public Shared Dgv_All As DataGridView
    Public Shared DoSle As String
    Dim DoSle_Std As String
    'Dim Rp_Out As UCRptOut = New UCRptOut
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub LoadIni()
        Dgv_Cust.DefaultCellStyle.Font = Ft9b
        Dgv_Cust.ColumnHeadersDefaultCellStyle.Font = Ft9b

        Dgv_Cust2.DefaultCellStyle.Font = Ft9b
        Dgv_Cust2.ColumnHeadersDefaultCellStyle.Font = Ft9b

        Dgv_Sup.DefaultCellStyle.Font = Ft9b
        Dgv_Sup.ColumnHeadersDefaultCellStyle.Font = Ft9b

        Dgv_Sup2.DefaultCellStyle.Font = Ft9b
        Dgv_Sup2.ColumnHeadersDefaultCellStyle.Font = Ft9b

        Dgv_All.DefaultCellStyle.Font = Ft9b
        Dgv_All.ColumnHeadersDefaultCellStyle.Font = Ft9b
    End Sub
    Public Sub IniClr()
        btnCustomer.BackColor = Color.White
        btnCustomer.ForeColor = Color.Black

        btnSupplier.BackColor = Color.White
        btnSupplier.ForeColor = Color.Black
        DgvFalse()
    End Sub
    Private Sub DgvFalse()
        Dgv_Cust.Visible = False
        Dgv_Cust2.Visible = False

        Dgv_Sup.Visible = False
        Dgv_Sup2.Visible = False

        Dgv_All.Visible = False
    End Sub
    Public Sub LoadCust()
        Dim da As SQLiteDataAdapter
        Dim ds As New DataSet
        da = New SQLiteDataAdapter("Select CName From TblCProfile", con_off)
        ds = New DataSet()
        da.Fill(ds, "A")
        Dim R As DataRow = ds.Tables("A").NewRow
        R("CName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)

        cboName.DataSource = ds.Tables("A")
        cboName.DisplayMember = "CName"
    End Sub
    'Public Sub LoadCust()
    '    cboName.DataSource = Cust_Table
    '    cboName.DisplayMember = "CName"
    'End Sub
    Public Sub LoadSup()
        cboName.DataSource = Sup_Table
        cboName.DisplayMember = "SName"
    End Sub
    Public Sub LblVisi(ByVal std As Boolean)
        lblPayAmtC.Visible = std
        lblYaAmtC.Visible = std
        lblPayC.Visible = std
        lblYaC.Visible = std
    End Sub
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Select Case DoSle
            Case "Customer"
                UCRptOut.U.Do_Dgv = "Customer"
                If cboName.Text = "" Then
                    MsgBox("ဖေါက်သည်ကို ရွေးချယ်ပါ။")
                    Exit Sub
                End If
                Dim Sq As String = " Where rKey = '" & RegKey & "'"
                If chkAll.Checked = False Then
                    Sq = Sq & " and S.IDate BETWEEN '" & txtSDate.Text & "' AND '" & txtEDate.Text & "'"
                End If
                ReportCust(Sq, cboName.Text)
                'ReportCust(" Where rKey = '" & RegKey & "' and S.IDate BETWEEN '" & txtSDate.Text & "' AND '" & txtEDate.Text & "'", cboName.Text)

            Case "Supplier"
                UCRptOut.U.Do_Dgv = "Supplier"
                If cboName.Text = "" Then
                    MsgBox("ကုန်သွင်းသူကို ရွေးချယ်ပါ။")
                    Exit Sub
                End If
                Dim Sq As String = " Where rKey = '" & RegKey & "'"
                If chkAll.Checked = False Then
                    Sq = Sq & " and S.IDate BETWEEN '" & txtSDate.Text & "' AND '" & txtEDate.Text & "'"
                End If
                ReportSupplier(Sq, cboName.Text)
        End Select
    End Sub
    Public Sub LoadDgvAllSup(ByVal v1 As String)
        Try
            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            'Dim PAmt As String = " ISNULL((Select Sum(OutAmt) from TblBalance As D1 where D1.SAID = S.AID and rKey = '" & RegKey & "' Group By D1.SAID),0)"
            'Dim BuyAmt As String = "(ISNULL((Select Sum(Price * Qty) from TblPurchase As D1 where D1.SID = S.AID and rKey = '" & RegKey & "' Group by D1.SID),0) +  ISNULL(S.OAmt,0)) - "
            'Dim PAmtC As String = " ISNULL((Select Sum(OutAmtC) from TblBalance As D1 where D1.SAID = S.AID and rKey = '" & RegKey & "' Group By D1.SAID),0)"
            'Dim BuyAmtC As String = "(ISNULL((Select Sum(FPrice * Qty) from TblPurchase As D1 where D1.SID = S.AID and rKey = '" & RegKey & "' Group by D1.SID),0) +  ISNULL(S.FAmt,0)) - "
            'Dim Sq_ As String = "Select (" & BuyAmt & PAmt & ") As Blc,(" & BuyAmtC & PAmtC & ") As Blc2,ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,SName,PhNo,Address,AID,OAmt,FAmt from TblSProfile As S " & v1

            da = New SqlDataAdapter(v1, conn)
            da.Fill(ds, "E")
            With DGV_AllList
                .DataSource = Nothing
                If ds.Tables("E").Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 9
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "SName"
                    .Columns(2).DataPropertyName = "PhNo"
                    .Columns(3).DataPropertyName = "Address"
                    .Columns(4).DataPropertyName = "OAmt"
                    .Columns(5).DataPropertyName = "FAmt"
                    .Columns(6).DataPropertyName = "Blc"
                    .Columns(7).DataPropertyName = "Blc2"
                    If Std_Currency <> "" Then
                        .Columns(7).Visible = True
                        .Columns(5).Visible = True
                    Else
                        .Columns(7).Visible = True
                        .Columns(5).Visible = True
                    End If
                    .Columns(8).DataPropertyName = "AID"

                    Dim R As DataRow = ds.Tables("E").NewRow
                    Dim r0 As Double = ds.Tables("E").Compute("SUM(Blc)", "")
                    Dim r2 As Double = ds.Tables("E").Compute("SUM(Blc2)", "")
                    R("Address") = "Total"
                    R("Blc") = r0
                    R("Blc2") = r2
                    ds.Tables("E").Rows.Add(R)
                    .DataSource = ds.Tables("E")
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders

                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft9b

                    If DoSle_Std = "CustomerAll" Then
                        lblYaAmtKs.Text = CStr(r0)
                    Else
                        lblPayAmtKs.Text = CStr(r0)
                        lblPayAmtC.Text = CStr(r2)
                    End If

                End If
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    Private Sub UCSupCust_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dgv_All = Me.DGV_AllList
        Dgv_All.Location = New Point(1, 168)
        Dgv_All.Width = 1091
        Dgv_All.Height = 443

        Dgv_Cust = Me.DgvCust
        Dgv_Cust2 = Me.DgvCust2

        Dgv_Sup = Me.DgvSup
        Dgv_Sup2 = Me.DgvSup2

        Dgv_Cust.Location = New Point(1, 168)
        Dgv_Cust.Width = 814
        Dgv_Cust.Height = 443
        '658, 443
        Dgv_Cust2.Location = New Point(815, 168)
        Dgv_Cust2.Width = 275
        Dgv_Cust2.Height = 443

        Dgv_Sup.Location = New Point(1, 168)
        Dgv_Sup.Width = 814
        Dgv_Sup.Height = 443
        '658, 443
        Dgv_Sup2.Location = New Point(815, 168)
        Dgv_Sup2.Width = 275
        Dgv_Sup2.Height = 443

        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("Profile ပြင်ရန်", Nothing, New EventHandler(AddressOf Edit_Profile))
        MenuStrip1.Items.Add("Profile ဖျက်ရန်", Nothing, New EventHandler(AddressOf Del_Profile))
        MenuStrip1.Hide()

        AddHandler DGV_AllList.MouseClick, AddressOf Dgv_MouseClick

    End Sub
    Private Sub Edit_Profile()
        MenuStrip1.Hide()
        Try
            If DoSle = "Supplier" And cboSearchType.Text <> "တစ်ဉီးချင်း" Then
                With frmSupplierSub
                    .txtName.Enabled = False
                    .txtName.Text = DGV_AllList.CurrentRow.Cells(1).Value
                    .txtPhNo.Text = DGV_AllList.CurrentRow.Cells(2).Value
                    .txtAddress.Text = DGV_AllList.CurrentRow.Cells(3).Value
                    .txtOAmt.Text = DGV_AllList.CurrentRow.Cells(4).Value
                    .txtOAmtF.Text = DGV_AllList.CurrentRow.Cells(5).Value
                    .AID.Text = DGV_AllList.CurrentRow.Cells(8).Value
                    .ShowDialog()
                    .txtName.Enabled = True
                    Exit Sub
                End With
            End If
            'Customer
            If DoSle = "Customer" And cboSearchType.Text <> "တစ်ဉီးချင်း" Then
                With FrmAddCustomer
                    .txtName.Enabled = False
                    .txtName.Text = DGV_AllList.CurrentRow.Cells(1).Value
                    .txtPhNo.Text = DGV_AllList.CurrentRow.Cells(2).Value
                    .txtAddress.Text = DGV_AllList.CurrentRow.Cells(3).Value
                    Dim Amt_ As Double = DGV_AllList.CurrentRow.Cells(4).Value
                    If Amt_ > 0 Then
                        .txtPayAmt.Text = 0
                        .txtYaAmt.Text = Amt_
                    Else
                        .txtPayAmt.Text = Amt_
                        .txtYaAmt.Text = 0
                    End If
                    .AID.Text = DGV_AllList.CurrentRow.Cells(8).Value
                    .ShowDialog()
                    .txtName.Enabled = True
                    Exit Sub
                End With
            End If
        Catch ex As Exception

        End Try
        'Dim d2 As Integer = MessageBox.Show("You want to purchase return and edit?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
        'If d2 = 6 Then

        'End If
    End Sub
    Private Sub Del_Profile()
        MenuStrip1.Hide()
        Try
            If (DoSle = "Supplier" Or DoSle = "Customer") And cboSearchType.Text <> "တစ်ဉီးချင်း" Then
                If DoSle = "Supplier" Then
                    Dim d2 As Integer = MessageBox.Show("You want to supplier profile?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                    If d2 = 6 Then
                        Dim Amt_ As Double = DGV_AllList.CurrentRow.Cells(6).Value
                        Dim Amt_f As Double = DGV_AllList.CurrentRow.Cells(7).Value
                        If Amt_ = 0 Or Amt_f = 0 Then
                            If CreateTBL("Delete from TblSProfile Where AID = '" & DGV_AllList.CurrentRow.Cells(7).Value & "'") Then
                                DGV_AllList.Rows.Remove(DGV_AllList.CurrentRow)
                                MsgBox("Complete!")
                            End If
                            'TblSProfile
                        Else
                                MsgBox("ငွေလက်ကျန်များရှိနေသဖြင့် ဖျက်မရပါ!")
                            End If
                        End If

                Else
                    Dim d2 As Integer = MessageBox.Show("You want to customer profile?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                    If d2 = 6 Then
                        Dim Amt_ As Double = DGV_AllList.CurrentRow.Cells(6).Value
                        If Amt_ = 0 Then
                            'TblCProfile
                            If CreateTBL("Delete from TblCProfile Where AID = '" & DGV_AllList.CurrentRow.Cells(7).Value & "'") Then
                                DGV_AllList.Rows.Remove(DGV_AllList.CurrentRow)
                                MsgBox("Complete!")
                            End If
                        Else
                            MsgBox("ငွေလက်ကျန်များရှိနေသဖြင့် ဖျက်မရပါ!")
                        End If
                    End If
                End If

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
    Private Sub Dgv_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) 'Handles DataGridView1.MouseClick
        Try
            'Dim Qty As Double = ChangeNumber(DGV_AllList.CurrentRow.Cells(14).Value.ToString)
            'If Qty <= 0 Then
            '    MsgBox("Invalid Edit!")
            'End If
            If DGV_AllList.Rows.Count > 1 Then
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = DGV_AllList.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = DGV_AllList.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = DGV_AllList.HitTest(e.X, e.Y)
                    If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                        MenuStrip1.Location = New Point(e.X, e.Y + 120)
                        MenuStrip1.Show()
                    End If
                End If
            End If
            '     End If
        Catch ex As Exception
            MsgBox("Invalid Edit!")
        End Try
    End Sub
    Public Sub ReportCust(ByVal valDate As String, ByVal SName As String)
        Try
            CustGetAmt(SName)
            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            Dim SupName As String = " and (S.CID) = (Select Top(1) AID From TblCProfile Where CName = N'" & SName & "'  and rKey = '" & RegKey & "')"
            'Dim Sq As String = " Where  rKey = '" & RegKey & "'"
            'AID, IDate, VNo, Barcode, StockName, Catg, Qty, Discount, Price, Store, CID, rKey, SaleType, AvAID, PPrice, UName, Tax, RQty, RDate, RQtyRcd, RDateRcd
            '(SUM(Qty * ISNULL(Tax,0)) +
            Dim Sq_ As String = "Select  ROW_NUMBER() OVER(ORDER BY S.IDate ASC) AS Row,Store,IDate,VNo,Barcode,StockName,Qty,Price,(Qty * (Price - Discount)) as Total from TblSale As S "
            Sq_ = Sq_ & valDate & SupName '& " Group By Store,IDate,VNo"
            da = New SqlDataAdapter(Sq_, conn)
            da.Fill(ds, "E")
            With Dgv_Cust
                .DataSource = Nothing
                If ds.Tables("E").Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 9
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "VNo"
                    .Columns(3).DataPropertyName = "Barcode"
                    .Columns(4).DataPropertyName = "StockName"
                    .Columns(5).DataPropertyName = "Qty"
                    .Columns(6).DataPropertyName = "Price"
                    .Columns(7).DataPropertyName = "Total"
                    .Columns(8).DataPropertyName = "Store"
                    Dim R As DataRow = ds.Tables("E").NewRow
                    Dim r2 As Double = ds.Tables("E").Compute("SUM(Total)", "")
                    R("VNo") = "Total"
                    R("Total") = r2
                    ds.Tables("E").Rows.Add(R)
                    .DataSource = ds.Tables("E")
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft9b
                    'UCRptExcelPrint.U.txtRptType.Text = "Customer Details"
                End If
            End With
            ReportSub(valDate, SName)
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    Public Sub ReportSub(ByVal valDate_ As String, ByVal SName_ As String)
        Try
            'TblPurchase AID, IDate, VNo, Barcode, StockName, Catg, Qty, Price, Store, SID, rKey, Remark, AVrID, UName, FPrice, CrAID, CrRate
            'TblSProfile AID, SName, PhNo, Address, OAmt, rKey, FAmt

            ' TblBalance AID,IDate,VNo,InAmt,OutAmt,InAmtC,OutAmtC,DisAmt,DisAmtC,SAID,CAID,Abt,Remark,CrAID,CrRate,rKey
            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            Dim SupName As String = " and S.CAID = (Select Top(1) AID From TblCProfile Where CName = N'" & SName_ & "' and rKey = '" & RegKey & "')"
            'Dim Sq As String = " Where  rKey = '" & RegKey & "'"
            Dim Sq_ As String = "Select  ROW_NUMBER() OVER(ORDER BY S.IDate ASC) AS Row,IDate,InAmt,DisAmt,Abt,Remark,Store from TblBalance As S "
            Sq_ = Sq_ & valDate_ & SupName
            da = New SqlDataAdapter(Sq_ & " and (InAmt > 0 or DisAmt > 0)", conn)
            da.Fill(ds, "E")
            With Dgv_Cust2
                .DataSource = Nothing
                If ds.Tables("E").Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 7
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "Abt"
                    .Columns(3).DataPropertyName = "InAmt"
                    .Columns(4).DataPropertyName = "DisAmt"
                    .Columns(5).DataPropertyName = "Store"
                    .Columns(6).DataPropertyName = "Remark"
                    Dim R As DataRow = ds.Tables("E").NewRow
                    Dim r2 As Double = ds.Tables("E").Compute("SUM(InAmt)", "")
                    Dim r3 As Double = ds.Tables("E").Compute("SUM(DisAmt)", "")
                    R("Abt") = "Total"
                    R("InAmt") = r2
                    R("DisAmt") = r3
                    ds.Tables("E").Rows.Add(R)
                    .DataSource = ds.Tables("E")
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft9b
                End If
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    Private Sub CustGetAmt(ByVal S_Name As String)
        Dim da As SqlDataAdapter
        Dim ds As New DataSet
        Dim Q1 As String = "((ISNULL((Select  Sum((D.Price - D.Discount) * D.Qty) As Amt from TblSale As D where D.CID = S.AID  and rKey = '" & RegKey & "' Group By D.CID),0) + S.OAmt) "
        Q1 = Q1 & " - ISNULL((Select Sum(InAmt) from TblBalance As D1 where D1.CAID = S.AID  and rKey = '" & RegKey & "' Group By D1.CAID),0)) As Amt"
        Dim Qry As String = "Select Top(1) AID,CName,PhNo,Address," & Q1 & " from TblCProfile As S Where rKey = '" & RegKey & "' and CName = N'" & S_Name & "'"
        da = New SqlDataAdapter(Qry, conn)
        da.Fill(ds, "E")
        If ds.Tables("E").Rows().Count > 0 Then
            Dim Amt As Double = ds.Tables("E").Rows(0).Item("Amt")
            If Amt > 0 Then
                lblYaAmtKs.Text = CStr(Amt)
                lblPayAmtKs.Text = "0"
            Else
                lblPayAmtKs.Text = CStr(-1 * Amt)
                lblYaAmtKs.Text = "0"
            End If
        End If
    End Sub
    Private Sub btnSupplier_Click(sender As Object, e As EventArgs) Handles btnSupplier.Click
        lblTitle.Text = btnSupplier.Text
        DoSle = "Supplier"
        IniClr()
        btnSupplier.BackColor = Sl_ClrM
        btnSupplier.ForeColor = Color.White
        lblTitle.Text = btnSupplier.Text

        If cboSearchType.Text = "တစ်ဉီးချင်း" Then
            Dgv_Sup.Visible = True
            Dgv_Sup2.Visible = True
        Else
            Dgv_All.Visible = True
        End If

        LoadSup()
        If Std_Currency <> "" Then
            LblVisi(True)
        Else
            LblVisi(False)
        End If
        DGV_AllList.DataSource = Nothing
    End Sub
    Private Sub cboSearchType_TextChanged(sender As Object, e As EventArgs) Handles cboSearchType.DropDownClosed 'cboSearchType.TextChanged,
        For_All()
    End Sub
    Private Sub For_All()
        DgvFalse()
        lblPayAmtKs.Text = "0"
        lblYaAmtKs.Text = "0"
        lblPayAmtC.Text = "0"
        lblYaAmtC.Text = "0"
        If DoSle = "Supplier" Then
            If cboSearchType.Text = "တစ်ဉီးချင်း" Then
                DoSle_Std = "Supplier"
                Dgv_Sup.Visible = True
                Dgv_Sup2.Visible = True
                ByOneVisible(True)
            Else
                ByOneVisible(False)
                DoSle_Std = "SupplierAll"
                UCRptOut.U.Do_Dgv = "SupplierAll"

                Dim PAmt As String = " ISNULL((Select Sum(OutAmt + DisAmt) from TblBalance As D1 where D1.SAID = S.AID and rKey = '" & RegKey & "' Group By D1.SAID),0)"
                Dim BuyAmt As String = "(ISNULL((Select Sum(Price * Qty) from TblPurchase As D1 where D1.SID = S.AID and rKey = '" & RegKey & "' Group by D1.SID),0) +  ISNULL(S.OAmt,0)) - "
                Dim PAmtC As String = " ISNULL((Select Sum(OutAmtC + DisAmtC) from TblBalance As D1 where D1.SAID = S.AID and rKey = '" & RegKey & "' Group By D1.SAID),0)"
                Dim BuyAmtC As String = "(ISNULL((Select Sum(FPrice * Qty) from TblPurchase As D1 where D1.SID = S.AID and rKey = '" & RegKey & "' Group by D1.SID),0) +  ISNULL(S.FAmt,0)) - "
                Dim Sq_ As String = "Select (" & BuyAmt & PAmt & ") As Blc,(" & BuyAmtC & PAmtC & ") As Blc2,ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,SName,PhNo,Address,AID,OAmt,FAmt from TblSProfile As S  Where  rKey = '" & RegKey & "'"
                LoadDgvAllSup(Sq_)
                Dgv_All.Visible = True
                Dgv_All.Columns(6).HeaderText = "ပေးရန်ကျန် (ks)"
                Dgv_All.Columns(5).Visible = True
                Dgv_All.Columns(7).Visible = True
            End If
        Else

            If cboSearchType.Text = "တစ်ဉီးချင်း" Then
                DoSle_Std = "Customer"
                Dgv_Cust.Visible = True
                Dgv_Cust2.Visible = True
                ByOneVisible(True)
            Else
                ByOneVisible(False)
                DoSle_Std = "CustomerAll"
                UCRptOut.U.Do_Dgv = "CustomerAll"

                Dim Q1 As String = "((ISNULL((Select  Sum((D.Price - ISNULL(Discount,0)) * D.Qty) As Amt from TblSale As D where D.CID = S.AID and rKey = '" & RegKey & "' Group By D.CID),0) + S.OAmt) "
                Q1 = Q1 & " - ISNULL((Select Sum(InAmt + DisAmt) from TblBalance As D1 where D1.CAID = S.AID and rKey = '" & RegKey & "' Group By D1.CAID),0)) As Blc"
                Dim Qry_Cust As String = "Select ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,AID,(CName) as SName,PhNo,Address,OAmt," & Q1 & ",0 as Blc2,0 As FAmt from TblCProfile As S Where rKey = '" & RegKey & "'"
                LoadDgvAllSup(Qry_Cust)
                Dgv_All.Visible = True
                Dgv_All.Columns(6).HeaderText = "ရရန်ကျန်"
                Dgv_All.Columns(5).Visible = False
                Dgv_All.Columns(7).Visible = False
            End If
        End If
    End Sub
    Private Sub ByOneVisible(ByVal std As Boolean)
        chkAll.Visible = std
        cboName.Visible = std
        txtPh.Visible = std
        txtAddress.Visible = std
        txtSDate.Visible = std
        txtEDate.Visible = std
        Label7.Visible = std
        Label4.Visible = std
        Button4.Visible = std
    End Sub
    Private Sub btnCustomer_Click(sender As Object, e As EventArgs) Handles btnCustomer.Click
        lblTitle.Text = btnCustomer.Text
        DoSle = "Customer"
        IniClr()
        btnCustomer.BackColor = Sl_ClrM
        btnCustomer.ForeColor = Color.White
        lblTitle.Text = btnCustomer.Text
        Dgv_Cust.Visible = True
        Dgv_Cust2.Visible = True
        LoadCust()
        LblVisi(False)
        DGV_AllList.DataSource = Nothing
    End Sub
    Public Sub ReportSupplier(ByVal valDate As String, ByVal SName As String)
        Try
            'TblPurchase AID, IDate, VNo, Barcode, StockName, Catg, Qty, Price, Store, SID, rKey, Remark, AVrID, UName, FPrice, CrAID, CrRate
            'TblSProfile AID, SName, PhNo, Address, OAmt, rKey, FAmt
            SupGetAmt(SName)
            ' TblBalance AID,IDate,VNo,InAmt,OutAmt,InAmtC,OutAmtC,DisAmt,DisAmtC,SAID,CAID,Abt,Remark,CrAID,CrRate,rKey
            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            Dim SupName As String = " and S.SID = (Select Top(1) AID From TblSProfile Where SName = N'" & SName & "' and rKey = '" & RegKey & "')"
            'Dim Sq As String = " Where  rKey = '" & RegKey & "'"
            'SELECT TOP (200) AID, IDate, VNo, Barcode, StockName, Catg, Qty, Price, Store, SID, rKey, Remark, AVrID, UName, FPrice, CrAID, CrRate, RQty, RDate, RQtyRcd, RDateRcd
            Dim Sq_ As String = "Select  ROW_NUMBER() OVER(ORDER BY S.IDate ASC) AS Row,Store,IDate,VNo,Barcode,StockName,Qty,Price,FPrice,(Qty * Price) as Total,(Qty * ISNULL(FPrice,0)) as FTotal from TblPurchase As S "
            Sq_ = Sq_ & valDate & SupName '& " Group By Store,IDate,VNo"
            da = New SqlDataAdapter(Sq_, conn)
            da.Fill(ds, "E")
            With Dgv_Sup
                .DataSource = Nothing
                If ds.Tables("E").Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 11
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "VNo"
                    .Columns(3).DataPropertyName = "Barcode"
                    .Columns(4).DataPropertyName = "StockName"
                    .Columns(5).DataPropertyName = "Qty"
                    .Columns(6).DataPropertyName = "Price"
                    .Columns(7).DataPropertyName = "FPrice"
                    If Std_Currency <> "" Then
                        .Columns(7).Visible = True
                    Else
                        .Columns(7).Visible = False
                    End If
                    .Columns(8).DataPropertyName = "Total"
                    .Columns(9).DataPropertyName = "FTotal"
                    If Std_Currency <> "" Then
                        .Columns(9).Visible = True
                    Else
                        .Columns(9).Visible = False
                    End If
                    .Columns(10).DataPropertyName = "Store"
                    Dim R As DataRow = ds.Tables("E").NewRow
                    Dim r2 As Double = ds.Tables("E").Compute("SUM(Total)", "")
                    Dim r3 As Double = ds.Tables("E").Compute("SUM(FTotal)", "")
                    R("VNo") = "Total"
                    R("Total") = r2
                    R("FTotal") = r3
                    ds.Tables("E").Rows.Add(R)
                    .DataSource = ds.Tables("E")
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft9b
                    'UCRptExcelPrint.U.txtRptType.Text = "SupplierDetailsRpt"
                End If
            End With
            ReportSubSup(valDate, SName)
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    Public Sub ReportSubSup(ByVal valDate_ As String, ByVal SName_ As String)
        Try
            'TblPurchase AID, IDate, VNo, Barcode, StockName, Catg, Qty, Price, Store, SID, rKey, Remark, AVrID, UName, FPrice, CrAID, CrRate
            'TblSProfile AID, SName, PhNo, Address, OAmt, rKey, FAmt

            ' TblBalance AID,IDate,VNo,InAmt,OutAmt,InAmtC,OutAmtC,DisAmt,DisAmtC,SAID,CAID,Abt,Remark,CrAID,CrRate,rKey
            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            Dim SupName As String = " and S.SAID = (Select Top(1) AID From TblSProfile Where SName = N'" & SName_ & "' and rKey = '" & RegKey & "')"
            'Dim Sq As String = " Where  rKey = '" & RegKey & "'"
            Dim Sq_ As String = "Select  ROW_NUMBER() OVER(ORDER BY S.IDate ASC) AS Row,IDate,OutAmt,OutAmtC,DisAmt,DisAmtC,Abt,Remark,Store from TblBalance As S "
            Sq_ = Sq_ & valDate_ & SupName
            da = New SqlDataAdapter(Sq_ & " and (OutAmt > 0 or OutAmtC > 0 or DisAmt > 0 or DisAmtC > 0)", conn)
            da.Fill(ds, "E")
            With Dgv_Sup2
                .DataSource = Nothing
                If ds.Tables("E").Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 9
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "Abt"
                    .Columns(3).DataPropertyName = "OutAmt"
                    .Columns(4).DataPropertyName = "DisAmt"
                    .Columns(5).DataPropertyName = "OutAmtC"
                    .Columns(6).DataPropertyName = "DisAmtC"
                    If Std_Currency <> "" Then
                        .Columns(5).Visible = True
                        .Columns(6).Visible = True
                    Else
                        .Columns(5).Visible = False
                        .Columns(6).Visible = False
                    End If
                    .Columns(7).DataPropertyName = "Store"
                    .Columns(8).DataPropertyName = "Remark"
                    Dim R As DataRow = ds.Tables("E").NewRow
                    Dim r2 As Double = ds.Tables("E").Compute("SUM(OutAmt)", "")
                    Dim r3 As Double = ds.Tables("E").Compute("SUM(DisAmt)", "")
                    Dim r4 As Double = ds.Tables("E").Compute("SUM(OutAmtC)", "")
                    Dim r5 As Double = ds.Tables("E").Compute("SUM(DisAmtC)", "")
                    R("Abt") = "Total"
                    R("OutAmt") = r2
                    R("DisAmt") = r3
                    R("OutAmtC") = r4
                    R("DisAmtC") = r5
                    ds.Tables("E").Rows.Add(R)
                    .DataSource = ds.Tables("E")
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft9b
                End If
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    Private Sub SupGetAmt(ByVal S_Name As String)
        Dim SetStr As String = ""
        Dim da As SqlDataAdapter
        Dim ds As New DataSet
        Dim Q1 As String = "((ISNULL((Select  Sum(D.Price * D.Qty) As Amt from TblPurchase As D where D.SID = S.AID and rKey = '" & RegKey & "' Group By D.SID),0) + S.OAmt) "
        Q1 = Q1 & " - ISNULL((Select Sum(OutAmt + DisAmt) from TblBalance As D1 where D1.SAID = S.AID and rKey = '" & RegKey & "' Group By D1.SAID),0)) As Amt,"
        Q1 = Q1 & "ISNULL(((ISNULL((Select  Sum(D.FPrice * D.Qty) As Amt from TblPurchase As D where D.SID = S.AID and rKey = '" & RegKey & "' Group By D.SID),0) + S.FAmt) "
        Q1 = Q1 & " - ISNULL((Select Sum(OutAmtC + DisAmtC) from TblBalance As D1 where D1.SAID = S.AID and rKey = '" & RegKey & "' Group By D1.SAID),0)),0) As FrAmt"
        Dim Qry As String = "Select Top(1) AID,SName,PhNo,Address," & Q1 & " from TblSProfile As S Where rKey = '" & RegKey & "' and SName = N'" & S_Name & "' Order By AID DESC"
        da = New SqlDataAdapter(Qry, conn)
        da.Fill(ds, "E")
        If ds.Tables("E").Rows().Count > 0 Then
            'SetStr = SetStr & "အမည်၊ " & ds.Tables("E").Rows(0).Item("SName").ToString & ",  "
            Dim Amt As Double = ds.Tables("E").Rows(0).Item("Amt")
            If Amt > 0 Then
                lblPayAmtKs.Text = CStr(Amt)
                lblYaAmtKs.Text = "0"
            Else
                lblYaAmtKs.Text = CStr((-1 * Amt))
                lblPayAmtKs.Text = "0"
            End If
            If Std_Currency <> "" Then
                lblPayC.Text = Std_Currency
                lblYaC.Text = Std_Currency
                Dim AmtC As Double = ds.Tables("E").Rows(0).Item("FrAmt")
                If AmtC > 0 Then
                    lblPayAmtC.Text = CStr(AmtC)
                    lblYaAmtC.Text = "0"
                Else
                    lblYaAmtC.Text = CStr((-1 * AmtC))
                    lblPayAmtC.Text = "0"
                End If
            End If
        End If
        'lblDetails.Text = SetStr
    End Sub
    Private Sub cboName_TextChanged(sender As Object, e As EventArgs) Handles cboName.TextChanged
        Select Case DoSle
            Case "Customer"
                Dim ds As New DataSet
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select AID,CName,PhNo,Address,OAmt,Balance From TblCProfile Where CName = '" & cboName.Text & "' LIMIT 1", con_off)
                da.Fill(ds, "E")
                If ds.Tables("E").Rows.Count > 0 Then
                    'End If
                    'Dim rows As DataRow() = Cust_Table.Select("CName = '" & cboName.Text & "'")
                    'If rows.Count > 0 Then
                    txtAddress.Text = ds.Tables("E").Rows(0).Item("Address").ToString
                    txtPh.Text = ds.Tables("E").Rows(0).Item("PhNo").ToString
                Else
                    txtAddress.Text = ""
                    txtPh.Text = ""
                End If
            Case "Supplier"
                Dim rows As DataRow() = Sup_Table.Select("SName = '" & cboName.Text & "'")
                If rows.Count > 0 Then
                    txtAddress.Text = Sup_Table.Rows(0).Item("Address").ToString
                    txtPh.Text = Sup_Table.Rows(0).Item("PhNo").ToString
                Else
                    txtAddress.Text = ""
                    txtPh.Text = ""
                End If
        End Select
    End Sub


End Class
