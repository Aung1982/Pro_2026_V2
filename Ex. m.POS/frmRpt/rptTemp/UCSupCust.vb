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
    Public Shared Srh_Name As TextBox
    Dim DoSle_Std As String
    Dim img_entr As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\enter_img.png")
    Dim img_Cldr As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\calender.png")
    Private _toolTip As New ToolTip()
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Private Sub ToolTpLoad()
        _toolTip.Active = True
        _toolTip.AutoPopDelay = 5000
        _toolTip.IsBalloon = True
        _toolTip.InitialDelay = 100
        _toolTip.ToolTipIcon = ToolTipIcon.Info
        _toolTip.SetToolTip(cboStore, "ဆိုင်ဖြင့်ခွဲရှာလျင် စာရင်းဖွင့်လက်ကျန်ငွေကို ထည့်သွင်းတွက်ချက်ပေးမည်မဟုတ်ပါ။")
        '_toolTip.SetToolTip(txtItDiscount, "Discount % or amount, rate.")
    End Sub
    Public Sub LoadIni()
        ToolTpLoad()
        cboRptType.SelectedIndex = 0
    End Sub
    Private Sub DesignDGV(ByVal dgv As DataGridView)
        With dgv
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
            .DefaultCellStyle.SelectionBackColor = Color.WhiteSmoke ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
            .RowTemplate.Height = 38
        End With
    End Sub
    Private Sub UCSupCust_Load(sender As Object, e As EventArgs) Handles Me.Load
        Button4.BackgroundImage = img_entr
        PictureBox4.BackgroundImage = img_Cldr
        PictureBox3.BackgroundImage = img_Cldr
        btnAll.BackgroundImage = img_entr
        DesignDGV(DgvCust)
        DesignDGV(DgvCust2)
        DesignDGV(DgvSup)
        DesignDGV(DgvSup2)
        DesignDGV(DGV_AllList)
        If Std_Currency <> "" Then
            DgvSup.Columns(7).HeaderText = "နှုန်း (" & Std_Currency & ")"
            DgvSup.Columns(9).HeaderText = "သင့်ငွေ (" & Std_Currency & ")"

            DGV_AllList.Columns(5).HeaderText = "စာရင်းဖွင့် (" & Std_Currency & ")"
            DGV_AllList.Columns(7).HeaderText = "ပေးရန်ကျန် (" & Std_Currency & ")"

            DgvSup2.Columns(5).HeaderText = "ပေးငွေ (" & Std_Currency & ")"
            DgvSup2.Columns(6).HeaderText = "လျော့ငွေ (" & Std_Currency & ")"
        Else
            DgvSup.Columns(7).Visible = False
            DgvSup.Columns(9).Visible = False

            DGV_AllList.Columns(5).Visible = False
            DGV_AllList.Columns(7).Visible = False

            DgvSup2.Columns(5).Visible = False
            DgvSup2.Columns(6).Visible = False
        End If
        Srh_Name = Me.txtSCName
        'Srh_Name = Me.cboName
        Dgv_All = Me.DGV_AllList
        Dgv_All.Location = New Point(1, 144)
        Dgv_All.Width = 1091
        Dgv_All.Height = 467

        Dgv_Cust = Me.DgvCust
        Dgv_Cust2 = Me.DgvCust2

        Dgv_Sup = Me.DgvSup
        Dgv_Sup2 = Me.DgvSup2

        Dgv_Cust.Location = New Point(1, 144)
        Dgv_Cust.Width = 814
        Dgv_Cust.Height = 467
        '658, 443
        Dgv_Cust2.Location = New Point(815, 144)
        Dgv_Cust2.Width = 275
        Dgv_Cust2.Height = 467

        Dgv_Sup.Location = New Point(1, 144)
        Dgv_Sup.Width = 814
        Dgv_Sup.Height = 467
        '658, 443
        Dgv_Sup2.Location = New Point(815, 144)
        Dgv_Sup2.Width = 275
        Dgv_Sup2.Height = 467
        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("Profile ပြင်ရန်", Nothing, New EventHandler(AddressOf Edit_Profile))
        MenuStrip1.Items.Add("Profile ဖျက်ရန်", Nothing, New EventHandler(AddressOf Del_Profile))
        MenuStrip1.Hide()

        AddHandler DGV_AllList.MouseClick, AddressOf Dgv_MouseClick
        lblPayC.Text = Std_Currency
        lblYaC.Text = Std_Currency
        txtSCAll.Visible = False
        btnAll.Visible = False

        cboStore.DataSource = Store_Table
        cboStore.DisplayMember = "Store"

        PnlSupCust.Location = New Point(txtSCName.Location.X, txtSCName.Location.Y + 30)
        pnlAllSC.Location = New Point(txtSCAll.Location.X, txtSCAll.Location.Y + 30)
        PnlSupCust.Visible = False
        pnlAllSC.Visible = False
    End Sub
    Private Sub DgvFalse()
        Dgv_Cust.Visible = False
        Dgv_Cust2.Visible = False

        Dgv_Sup.Visible = False
        Dgv_Sup2.Visible = False

        Dgv_All.Visible = False
    End Sub


    Public Sub LblVisi(ByVal std As Boolean)
        lblPayAmtC.Visible = std
        lblYaAmtC.Visible = std
        lblPayC.Visible = std
        lblYaC.Visible = std

        Dim screenWidth As Integer = Screen.PrimaryScreen.Bounds.Width
        Dim screenHeight As Integer = Screen.PrimaryScreen.Bounds.Height
        Dim AddValues As Integer = screenWidth - 1280

        If std = False Then
            Label2.Location = New Point(563 + 154 + AddValues, 12)
            Label6.Location = New Point(580 + 154 + AddValues, 54)

            lblPayAmtKs.Location = New Point(713 + 154 + AddValues, 4)
            lblYaAmtKs.Location = New Point(713 + 154 + AddValues, 46)

            Label11.Location = New Point(892 + 154 + AddValues, 12)
            Label8.Location = New Point(892 + 154 + AddValues, 54)
        Else
            Label2.Location = New Point(563 + AddValues, 12)
            Label6.Location = New Point(580 + AddValues, 54)

            lblPayAmtKs.Location = New Point(713 + AddValues, 4)
            lblYaAmtKs.Location = New Point(713 + AddValues, 46)

            Label11.Location = New Point(892 + AddValues, 12)
            Label8.Location = New Point(892 + AddValues, 54)
        End If
    End Sub
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Me.Cursor = Cursors.WaitCursor
        Dim Stq As String = ""
        If cboStore.Text <> "" Then Stq = " and Store = N'" & cboStore.Text & "'"
        Select Case DoSle
            Case "Customer"
                If pb_CS_C = 0 Then
                    MsgBox("Not Allowed!")
                    Me.Cursor = Cursors.Arrow
                    Exit Sub
                End If
                UCRptOut.U.Do_Dgv = "Customer"
                If txtSCName.Text = "" Then
                    MsgBox("ဖေါက်သည်ကို ရွေးချယ်ပါ။")
                    Me.Cursor = Cursors.Arrow
                    Exit Sub
                End If
                Dim Sq As String = " Where rKey = '" & RegKey & "'" & Stq
                Dim Dt_ As String = "none"
                If chkAll.Checked = False Then
                    Dt_ = " and S.IDate BETWEEN '" & txtSDate.Text & "' AND '" & txtEDate.Text & "'"
                End If
                ReportCust(Sq, txtSCName.Text, Dt_)

            Case "Supplier"
                If pb_CS_S = 0 Then
                    MsgBox("Not Allowed!")
                    Me.Cursor = Cursors.Arrow
                    Exit Sub
                End If
                UCRptOut.U.Do_Dgv = "Supplier"
                If txtSCName.Text = "" Then
                    MsgBox("ကုန်သွင်းသူကို ရွေးချယ်ပါ။")
                    Me.Cursor = Cursors.Arrow
                    Exit Sub
                End If
                Dim Sq As String = " Where rKey = '" & RegKey & "'" & Stq
                Dim Dt_ As String = "none"
                If chkAll.Checked = False Then
                    Dt_ = " and S.IDate BETWEEN '" & txtSDate.Text & "' AND '" & txtEDate.Text & "'"
                End If
                ReportSupplier(Sq, txtSCName.Text, Dt_)
        End Select
        Me.Cursor = Cursors.Arrow
    End Sub

    Public Sub LoadDgvAllSup(ByVal v1 As String, ByVal str As String)
        Try
            Dim Stq As String = ""
            Dim st_Oamt1 As String = " +  S.OAmt"
            Dim st_Oamt2 As String = " +  S.FAmt"
            If cboStore.Text <> "" Then
                Stq = " and D1.Store = N'" & cboStore.Text & "'"
                st_Oamt1 = ""
                st_Oamt2 = ""
            End If
            Dim dt As DataTable
            Dim sq As String
            If v1 = "RptAllSup_v2" Then
                '  If str <> "" Then SQry = str ' " Where SName Like N'" & str & "%'"
                Dim PAmt As String = " (Select Sum(OutAmt + DisAmt) from TblBalance As D1 where D1.SAID = S.AID  " & Stq & "  Group By D1.SAID)"
                Dim BuyAmt As String = "((Select Sum(Price * Qty) from TblPurchase As D1 where D1.SID = S.AID  " & Stq & "  Group by D1.SID)" & st_Oamt1 & ") - "
                Dim PAmtC As String = " (Select Sum(OutAmtC + DisAmtC) from TblBalance As D1 where D1.SAID = S.AID  " & Stq & "  Group By D1.SAID)"
                Dim BuyAmtC As String = "((Select Sum(FPrice * Qty) from TblPurchase As D1 where D1.SID = S.AID  " & Stq & "  Group by D1.SID)" & st_Oamt2 & ") - "
                sq = "Select (" + BuyAmt + PAmt + ") As Blc,(" + BuyAmtC + PAmtC + ") As Blc2,ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,SName,PhNo,Address,AID,OAmt,FAmt,Remark from TblSProfile As S  Where AID > 0 and rKey = '" & RegKey & "'" & str
            Else
                Dim Q1 As String = "(((Select  Sum((D1.Price - Discount) * D1.Qty) As Amt from TblSale As D1 where D1.CID = S.AID  " & Stq & "  Group By D1.CID)" & st_Oamt1 & ") "
                Q1 = Q1 + " - (Select Sum(InAmt + DisAmt) from TblBalance As D1 where D1.CAID = S.AID  " & Stq & "  Group By D1.CAID)) As Blc"
                sq = "Select ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,AID,(CName) as SName,PhNo,Address,OAmt," + Q1 + ",0 as Blc2,0 As FAmt,Remark,limitAmt as limitAmt from TblCProfile As S  Where AID > 0  and rKey = '" & RegKey & "'" & str
            End If
            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            da = New SqlDataAdapter(sq, conn)
            da.Fill(ds, "E")
            dt = ds.Tables("E")
            With DGV_AllList
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 11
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
                    .Columns(9).DataPropertyName = "Remark"
                    If v1 = "RptAllSup_v2" Then
                        .Columns(10).Visible = False
                    Else
                        .Columns(10).Visible = True
                        .Columns(10).DataPropertyName = "limitAmt"
                    End If
                    Dim R As DataRow = dt.NewRow
                    Dim r0 As Double = dt.Compute("SUM(Blc)", "")
                    Dim r2 As Double = dt.Compute("SUM(Blc2)", "")
                    R("Address") = "Total"
                    R("Blc") = r0
                    R("Blc2") = r2
                    dt.Rows.Add(R)
                    .DataSource = dt ' ds.Tables("E")
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders

                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft9b

                    If DoSle_Std = "CustomerAll" Then
                        lblYaAmtKs.Text = Tp(CStr(r0))
                    Else
                        lblPayAmtKs.Text = Tp(CStr(r0))
                        lblPayAmtC.Text = Tp(CStr(r2))
                    End If
                End If
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    Private Sub Edit_Profile()
        MenuStrip1.Hide()
        Try
            If DoSle = "Supplier" And cboSearchType.Text <> "တစ်ဉီးချင်း" Then
                With frmSupplierSub
                    .txtName.Enabled = False
                    .txtOrgName.Text = DGV_AllList.CurrentRow.Cells(1).Value
                    .txtName.Text = DGV_AllList.CurrentRow.Cells(1).Value
                    .txtPhNo.Text = DGV_AllList.CurrentRow.Cells(2).Value
                    .txtAddress.Text = DGV_AllList.CurrentRow.Cells(3).Value
                    .txtOAmt.Text = DGV_AllList.CurrentRow.Cells(4).Value
                    .txtOAmtF.Text = DGV_AllList.CurrentRow.Cells(5).Value
                    .AID.Text = DGV_AllList.CurrentRow.Cells(8).Value.ToString
                    .txtRemark.Text = DGV_AllList.CurrentRow.Cells(9).Value.ToString
                    .ShowDialog()

                    ByOneVisible(False)
                    txtSCAll.Visible = True
                    btnAll.Visible = True
                    Dgv_All.Visible = True
                    DoSle_Std = "SupplierAll"
                    UCRptOut.U.Do_Dgv = "SupplierAll"
                    LoadDgvAllSup("RptAllSup_v2", "")
                    Dgv_All.Columns(6).HeaderText = "ပေးရန်ကျန် (ks)"
                    If Std_Currency <> "" Then
                        Dgv_All.Columns(5).Visible = True
                        Dgv_All.Columns(7).Visible = True
                    Else
                        Dgv_All.Columns(5).Visible = False
                        Dgv_All.Columns(7).Visible = False
                    End If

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
                    .txtOrgName.Text = DGV_AllList.CurrentRow.Cells(1).Value
                    Dim Amt_ As Double = DGV_AllList.CurrentRow.Cells(4).Value
                    If Amt_ > 0 Then
                        .txtPayAmt.Text = 0
                        .txtYaAmt.Text = Amt_
                    Else
                        .txtPayAmt.Text = (-1) * Amt_
                        .txtYaAmt.Text = 0
                    End If
                    .AID.Text = DGV_AllList.CurrentRow.Cells(8).Value.ToString
                    .txtRemark.Text = DGV_AllList.CurrentRow.Cells(9).Value.ToString
                    .ShowDialog()
                    .txtName.Enabled = True
                    ByOneVisible(False)
                    txtSCAll.Visible = True
                    btnAll.Visible = True
                    Dgv_All.Visible = True
                    DoSle_Std = "CustomerAll"
                    UCRptOut.U.Do_Dgv = "CustomerAll"
                    LoadDgvAllSup("RptAllCust_v2V15", "")
                    Dgv_All.Columns(6).HeaderText = "ရရန်ကျန်"
                    Dgv_All.Columns(5).Visible = False
                    Dgv_All.Columns(7).Visible = False
                    Exit Sub
                End With
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub Del_Profile()
        MenuStrip1.Hide()
        Try
            If (DoSle = "Supplier" Or DoSle = "Customer") And cboSearchType.Text <> "တစ်ဉီးချင်း" Then
                If DoSle = "Supplier" Then
                    Dim d2 As Integer = MessageBox.Show("You want to supplier profile?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                    If d2 = 6 Then
                        Dim r01() As String
                        Dim Q1 As String = "(((Select  Sum(D.Price * D.Qty) As Amt from TblPurchase As D where D.SID = S.AID   Group By D.SID) + S.OAmt) "
                        Q1 = Q1 & " - (Select Sum(OutAmt + DisAmt) from TblBalance As D1 where D1.SAID = S.AID   Group By D1.SAID)) As Amt,"
                        Q1 = Q1 & "(((Select  Sum(D.FPrice * D.Qty) As Amt from TblPurchase As D where D.SID = S.AID   Group By D.SID) + S.FAmt) "
                        Q1 = Q1 & " - (Select Sum(OutAmtC + DisAmtC) from TblBalance As D1 where D1.SAID = S.AID  Group By D1.SAID)) As FrAmt"
                        Dim qry As String = "Select " & Q1 & " from TblSProfile As S Where  rKey = '" & RegKey
                        qry = qry & "' and AID = N'" & DGV_AllList.CurrentRow.Cells(8).Value & "'"

                        r01 = GetString_to_2Val(qry)
                        Dim Amt_ As Double = ChangeNumber(r01(0))
                        Dim Amt_f As Double = ChangeNumber(r01(1))
                        If Amt_ = 0 And Amt_f = 0 Then
                            If CreateTBL("Delete from TblSProfile Where AID = '" & DGV_AllList.CurrentRow.Cells(8).Value & "'") Then
                                DGV_AllList.Rows.Remove(DGV_AllList.CurrentRow)
                                'Get_Supllier()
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
                        Dim QQ As String = "(((Select  Sum((D.Price - Discount) * D.Qty) As Amt from TblSale As D where D.CID = S.AID and rKey = '" + RegKey + "' Group By D.CID) + S.OAmt) "
                        QQ = QQ + " - (Select Sum(InAmt  + DisAmt) from TblBalance As D1 where D1.CAID = S.AID and rKey = '" + RegKey + "' Group By D1.CAID)) As Balance"
                        Dim qry As String = "Select " + QQ + " from TblCProfile As S Where rKey = '" & RegKey
                        qry = qry & "' and AID = N'" & DGV_AllList.CurrentRow.Cells(8).Value & "'"

                        Dim Amt_ As Double = GetString_to_Double(qry)
                        If Amt_ = 0 Then
                            'TblCProfile
                            If CreateTBL("Delete from TblCProfile Where AID = '" & DGV_AllList.CurrentRow.Cells(8).Value & "'") Then
                                DGV_AllList.Rows.Remove(DGV_AllList.CurrentRow)
                                'If SrvCloud = "c" Then
                                '    Get_Customer()
                                'End If
                                cboCSType.SelectedIndex = 0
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
    Public Sub ReportCust(ByVal qry As String, ByVal SName As String, ByVal dt_f As String)
        Try
            CustGetAmt(SName)
            Dim dt As DataTable
            If SrvCloud = "f" Then
                Dim SupName As String = " and (S.CID) = (Select Top(1) AID From TblCProfile Where CName = N'" + SName + "')"
                Dim sq As String = "Select  ROW_NUMBER() OVER(ORDER BY S.IDate ASC) AS Row,Store,IDate,VNo,Barcode,StockName,Qty,Price,(Qty * (Price - Discount)) as Total,(Qty *  Discount) as Dis from TblSale As S "
                If dt_f <> "none" Then
                    sq = sq + qry + SupName + dt_f
                Else
                    sq = sq + qry + SupName '+ dt_f
                End If

                Dim da As SqlDataAdapter
                Dim ds As New DataSet
                da = New SqlDataAdapter(sq + " and S.Qty <> 0", conn)
                da.Fill(ds, "E")
                dt = ds.Tables("E")
            Else
                Dim v_ As String = qry.Replace("/", "^")
                Dim dtf As String = dt_f.Replace("/", "^")
                Dim S_ As String = SName.Replace("/", "^")

                v_ = v_.Replace("+", "§")
                S_ = S_.Replace("+", "§")
                Dim url_ As String = "http://" & SrvIPAddress & ":8090/api/RptData/RptByCust/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey & "/" & S_ & "/" & dtf & "/" & v_
                dt = Api_DtTable(url_)
            End If
            With Dgv_Cust
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 10
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "VNo"
                    .Columns(3).DataPropertyName = "Barcode"
                    .Columns(4).DataPropertyName = "StockName"
                    .Columns(5).DataPropertyName = "Qty"
                    .Columns(6).DataPropertyName = "Price"
                    .Columns(7).DataPropertyName = "Dis"
                    .Columns(8).DataPropertyName = "Total"
                    .Columns(9).DataPropertyName = "Store"
                    Dim r01 As Double = 0
                    If chkAll.Checked = True Then
                        'Add Starting Amount
                        Dim R0 As DataRow = dt.NewRow
                        r01 = GetString_to_Double("Select OAmt As Amt From TblCProfile Where  rKey = '" & RegKey & "' and CName = N'" & SName & "'")
                        R0("StockName") = "စာရင်းဖွင့်လက်ကျန်"
                        R0("Total") = r01
                        dt.Rows.Add(R0)
                        'End
                    End If
                    Dim R As DataRow = dt.NewRow
                    Dim r2 As Double = dt.Compute("SUM(Total)", "")
                    R("VNo") = "Total"
                    R("Total") = r2 '+ r01
                    dt.Rows.Add(R)

                    .DataSource = dt 'ds.Tables("E")
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft9b
                End If
            End With
            ReportSub(qry, SName, dt_f)
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    Public Sub ReportSub(ByVal qry As String, ByVal SName_ As String, ByVal dt_ As String)
        Try
            Dim dt As DataTable
            If SrvCloud = "f" Then
                Dim SupName As String = " and S.CAID = (Select Top(1) AID From TblCProfile Where CName = N'" + SName_ + "')"
                Dim sq As String = "Select  ROW_NUMBER() OVER(ORDER BY S.IDate ASC) AS Row,IDate,InAmt,DisAmt,Abt,Remark,Store from TblBalance As S "
                If dt_ <> "none" Then
                    sq = sq + qry + SupName + dt_
                Else
                    sq = sq + qry + SupName '+ dt_
                End If
                Dim da As SqlDataAdapter
                Dim ds As New DataSet
                da = New SqlDataAdapter(sq + " and (InAmt > 0 or DisAmt > 0)", conn)
                da.Fill(ds, "E")
                dt = ds.Tables("E")
            Else
                Dim v_ As String = qry.Replace("/", "^")
                Dim dtf As String = dt_.Replace("/", "^")
                Dim S_ As String = SName_.Replace("/", "^")
                v_ = v_.Replace("+", "§")
                S_ = S_.Replace("+", "§")
                Dim url_ As String = "http://" & SrvIPAddress & ":8090/api/RptData/RptByCustSub/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey & "/" & v_ & "/" & S_ & "/" & dtf
                dt = Api_DtTable(url_)
            End If

            With Dgv_Cust2
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 7
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "Abt"
                    .Columns(3).DataPropertyName = "InAmt"
                    .Columns(4).DataPropertyName = "DisAmt"
                    .Columns(5).DataPropertyName = "Store"
                    .Columns(6).DataPropertyName = "Remark"
                    Dim R As DataRow = dt.NewRow
                    Dim r2 As Double = dt.Compute("SUM(InAmt)", "")
                    Dim r3 As Double = dt.Compute("SUM(DisAmt)", "")
                    R("Abt") = "Total"
                    R("InAmt") = r2
                    R("DisAmt") = r3
                    dt.Rows.Add(R)
                    .DataSource = dt ' ds.Tables("E")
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
        Dim Stq As String = " +  S.OAmt"
        If cboStore.Text <> "" Then
            Stq = ""
        End If
        Dim da As SqlDataAdapter
        Dim ds As New DataSet
        Dim Q1 As String = "(((Select  Sum((D.Price - D.Discount) * D.Qty) As Amt from TblSale As D where D.CID = S.AID  and rKey = '" & RegKey & "' Group By D.CID)" & Stq & ") "
        Q1 = Q1 & " - (Select Sum(InAmt + DisAmt) from TblBalance As D1 where D1.CAID = S.AID  and rKey = '" & RegKey & "' Group By D1.CAID)) As Amt"
        Dim Qry As String = "Select Top(1) AID,CName,PhNo,Address," & Q1 & " from TblCProfile As S Where rKey = '" & RegKey & "' and CName = N'" & S_Name & "'"
        da = New SqlDataAdapter(Qry, conn)
        da.Fill(ds, "E")
        If ds.Tables("E").Rows().Count > 0 Then
            Dim Amt As Double = ds.Tables("E").Rows(0).Item("Amt")
            If Amt > 0 Then
                lblYaAmtKs.Text = Tp(CStr(Amt))
                lblPayAmtKs.Text = "0"
            Else
                lblPayAmtKs.Text = Tp(CStr(-1 * Amt))
                lblYaAmtKs.Text = "0"
            End If
        End If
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
            If pb_CS_S = 0 Then
                MsgBox("Not Allowed!")
                Me.Cursor = Cursors.Arrow
                Exit Sub
            End If
            If cboSearchType.Text = "တစ်ဉီးချင်း" Then
                DoSle_Std = "Supplier"
                Dgv_Sup.Visible = True
                Dgv_Sup2.Visible = True
                ByOneVisible(True)
                txtSCAll.Visible = False
                btnAll.Visible = False
            Else
                ByOneVisible(False)
                txtSCAll.Visible = True
                btnAll.Visible = True
                Dgv_All.Visible = True
                DoSle_Std = "SupplierAll"
                UCRptOut.U.Do_Dgv = "SupplierAll"

                LoadDgvAllSup("RptAllSup_v2", "")
                Dgv_All.Columns(6).HeaderText = "ပေးရန်ကျန် (ks)"
                If Std_Currency <> "" Then
                    Dgv_All.Columns(5).Visible = True
                    Dgv_All.Columns(7).Visible = True
                Else
                    Dgv_All.Columns(5).Visible = False
                    Dgv_All.Columns(7).Visible = False
                End If
            End If
        Else
            If pb_CS_C = 0 Then
                MsgBox("Not Allowed!")
                Me.Cursor = Cursors.Arrow
                Exit Sub
            End If
            If cboSearchType.Text = "တစ်ဉီးချင်း" Then
                DoSle_Std = "Customer"
                Dgv_Cust.Visible = True
                Dgv_Cust2.Visible = True
                ByOneVisible(True)
                txtSCAll.Visible = False
                btnAll.Visible = False
            Else
                ByOneVisible(False)
                txtSCAll.Visible = True
                btnAll.Visible = True
                Dgv_All.Visible = True
                DoSle_Std = "CustomerAll"
                UCRptOut.U.Do_Dgv = "CustomerAll"
                LoadDgvAllSup("RptAllCust_v2V15", "")
                Dgv_All.Columns(6).HeaderText = "ရရန်ကျန်"
                Dgv_All.Columns(5).Visible = False
                Dgv_All.Columns(7).Visible = False
            End If
        End If
    End Sub
    Private Sub ByOneVisible(ByVal std As Boolean)
        chkAll.Visible = std
        txtSCName.Visible = std
        'lblSCDtata.Visible = std
        'txtAddress.Visible = std
        txtSDate.Visible = std
        txtEDate.Visible = std
        PictureBox3.Visible = std
        PictureBox4.Visible = std
        Button4.Visible = std
    End Sub

    Public Sub ReportSupplier(ByVal qry As String, ByVal SName As String, ByVal dt_f As String)
        Try
            SupGetAmt(SName)
            Dim dt As DataTable
            If SrvCloud = "f" Then
                Dim SupName As String = " and S.SID = (Select Top(1) AID From TblSProfile Where SName = N'" + SName + "')"
                Dim sq As String = "Select  ROW_NUMBER() OVER(ORDER BY S.IDate ASC) AS Row,Store,IDate,VNo,Barcode,StockName,Qty,Price,FPrice,(Qty * Price) as Total,(Qty * FPrice) as FTotal from TblPurchase As S "
                If dt_f <> "none" Then
                    sq = sq + qry + SupName + dt_f
                Else
                    sq = sq + qry + SupName ' + dt_f
                End If

                Dim da As SqlDataAdapter
                Dim ds As New DataSet
                da = New SqlDataAdapter(sq + " and S.Qty <> 0", conn)
                da.Fill(ds, "E")
                dt = ds.Tables("E")
            Else
                Dim v_ As String = qry.Replace("/", "^")
                Dim dtf As String = dt_f.Replace("/", "^")
                Dim S_ As String = SName.Replace("/", "^")
                v_ = v_.Replace("+", "§")
                S_ = S_.Replace("+", "§")
                Dim url_ As String = "http://" & SrvIPAddress & ":8090/api/RptData/RptBySup/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey & "/" & S_ & "/" & dtf & "/" & v_
                dt = Api_DtTable(url_)
            End If

            With Dgv_Sup
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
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

                    Dim r01() As String
                    'Dim r02 As Double = 0
                    Dim A1 As Double = 0
                    Dim A2 As Double = 0
                    If chkAll.Checked = True Then
                        'Add Starting Amount
                        Dim R0 As DataRow = dt.NewRow
                        r01 = GetString_to_2Val("Select OAmt As Amt,FAmt As FAmt From TblSProfile Where  rKey = '" & RegKey & "' and SName = N'" & SName & "'")
                        R0("StockName") = "စာရင်းဖွင့်လက်ကျန်"
                        A1 = ChangeNumber(r01(0))
                        A2 = ChangeNumber(r01(1))
                        R0("Total") = A1
                        R0("FTotal") = A2
                        dt.Rows.Add(R0)
                    End If

                    Dim R As DataRow = dt.NewRow
                    Dim r2 As Double = dt.Compute("SUM(Total)", "")
                    Dim r3 As Double = dt.Compute("SUM(FTotal)", "")
                    R("VNo") = "Total"
                    R("Total") = r2 '+ A1
                    R("FTotal") = r3 '+ A2
                    dt.Rows.Add(R)
                    .DataSource = dt 'ds.Tables("E")
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft9b
                End If
            End With
            ReportSubSup(qry, SName, dt_f)
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    Public Sub ReportSubSup(ByVal qy As String, ByVal SName_ As String, ByVal dt_ As String)
        Try
            Dim dt As DataTable
            If SrvCloud = "f" Then
                Dim SupName As String = " and S.SAID = (Select Top(1) AID From TblSProfile Where SName = N'" + SName_ + "')"
                Dim sq As String = "Select  ROW_NUMBER() OVER(ORDER BY S.IDate ASC) AS Row,IDate,OutAmt,OutAmtC,DisAmt,DisAmtC,Abt,Remark,Store from TblBalance As S "
                If dt_ <> "none" Then
                    sq = sq + qy + SupName + dt_
                Else
                    sq = sq + qy + SupName '+ dt_
                End If
                Dim da As SqlDataAdapter
                Dim ds As New DataSet
                da = New SqlDataAdapter(sq + " and (OutAmt > 0 or OutAmtC > 0 or DisAmt > 0 or DisAmtC > 0)", conn)
                da.Fill(ds, "E")
                dt = ds.Tables("E")
            Else
                Dim v_ As String = qy.Replace("/", "^")
                Dim dtf As String = dt_.Replace("/", "^")
                Dim S_ As String = SName_.Replace("/", "^")
                v_ = v_.Replace("+", "§")
                S_ = S_.Replace("+", "§")
                Dim url_ As String = "http://" & SrvIPAddress & ":8090/api/RptData/RptBySupSub/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey & "/" & S_ & "/" & dtf & "/" & v_
                dt = Api_DtTable(url_)
            End If

            With Dgv_Sup2
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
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
                    Dim R As DataRow = dt.NewRow
                    Dim r2 As Double = dt.Compute("SUM(OutAmt)", "")
                    Dim r3 As Double = dt.Compute("SUM(DisAmt)", "")
                    Dim r4 As Double = dt.Compute("SUM(OutAmtC)", "")
                    Dim r5 As Double = dt.Compute("SUM(DisAmtC)", "")
                    R("Abt") = "Total"
                    R("OutAmt") = r2
                    R("DisAmt") = r3
                    R("OutAmtC") = r4
                    R("DisAmtC") = r5
                    dt.Rows.Add(R)
                    .DataSource = dt ' ds.Tables("E")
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
        Dim Stq1 As String = " +  S.OAmt"
        Dim Stq2 As String = " +  S.FAmt"
        If cboStore.Text <> "" Then
            Stq1 = ""
            Stq2 = ""
        End If

        Dim SetStr As String = ""
        Dim da As SqlDataAdapter
        Dim ds As New DataSet
        Dim Q1 As String = "(((Select  Sum(D.Price * D.Qty) As Amt from TblPurchase As D where D.SID = S.AID and rKey = '" & RegKey & "' Group By D.SID) " & Stq1 & ") "
        Q1 = Q1 & " - (Select Sum(OutAmt + DisAmt) from TblBalance As D1 where D1.SAID = S.AID and rKey = '" & RegKey & "' Group By D1.SAID)) As Amt,"
        Q1 = Q1 & "(((Select  Sum(D.FPrice * D.Qty) As Amt from TblPurchase As D where D.SID = S.AID and rKey = '" & RegKey & "' Group By D.SID) " & Stq2 & ") "
        Q1 = Q1 & " - (Select Sum(OutAmtC + DisAmtC) from TblBalance As D1 where D1.SAID = S.AID and rKey = '" & RegKey & "' Group By D1.SAID)) As FrAmt"
        Dim Qry As String = "Select Top(1) AID,SName,PhNo,Address," & Q1 & " from TblSProfile As S Where rKey = '" & RegKey & "' and SName = N'" & S_Name & "' Order By AID DESC"
        da = New SqlDataAdapter(Qry, conn)
        da.Fill(ds, "E")
        If ds.Tables("E").Rows().Count > 0 Then
            Dim Amt As Double = ds.Tables("E").Rows(0).Item("Amt")
            If Amt > 0 Then
                lblPayAmtKs.Text = Tp(CStr(Amt))
                lblYaAmtKs.Text = "0"
            Else
                lblYaAmtKs.Text = Tp(CStr((-1 * Amt)))
                lblPayAmtKs.Text = "0"
            End If
            If Std_Currency <> "" Then
                lblPayC.Text = Std_Currency
                lblYaC.Text = Std_Currency
                Dim AmtC As Double = ds.Tables("E").Rows(0).Item("FrAmt")
                If AmtC > 0 Then
                    lblPayAmtC.Text = Tp(CStr(AmtC))
                    lblYaAmtC.Text = "0"
                Else
                    lblYaAmtC.Text = Tp(CStr((-1 * AmtC)))
                    lblPayAmtC.Text = "0"
                End If
            End If
        End If

    End Sub

    'Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
    '    If l_RptCS <> "" Then NavigateWebURL(l_RptCS, l_Browser)
    'End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnAll.Click
        If txtSCAll.Text <> "" Then
            For_All_()
        End If
    End Sub
    Private Sub For_All_()
        DgvFalse()
        lblPayAmtKs.Text = "0"
        lblYaAmtKs.Text = "0"
        lblPayAmtC.Text = "0"
        lblYaAmtC.Text = "0"
        If DoSle = "Supplier" Then
            If pb_CS_S = 0 Then
                MsgBox("Not Allowed!")
                Me.Cursor = Cursors.Arrow
                Exit Sub
            End If
            ByOneVisible(False)
            txtSCAll.Visible = True
            btnAll.Visible = True
            Dgv_All.Visible = True
            DoSle_Std = "SupplierAll"
            UCRptOut.U.Do_Dgv = "SupplierAll"
            Dim qy As String = byOneRtnQry()
            LoadDgvAllSup("RptAllSup_v2", qy)
            Dgv_All.Columns(6).HeaderText = "ပေးရန်ကျန် (ks)"
            If Std_Currency <> "" Then
                Dgv_All.Columns(5).Visible = True
                Dgv_All.Columns(7).Visible = True
            Else
                Dgv_All.Columns(5).Visible = False
                Dgv_All.Columns(7).Visible = False
            End If
        Else
            If pb_CS_C = 0 Then
                MsgBox("Not Allowed!")
                Me.Cursor = Cursors.Arrow
                Exit Sub
            End If
            ByOneVisible(False)
            txtSCAll.Visible = True
            btnAll.Visible = True
            Dgv_All.Visible = True
            DoSle_Std = "CustomerAll"
            UCRptOut.U.Do_Dgv = "CustomerAll"
            Dim qy As String = byOneRtnQry()
            LoadDgvAllSup("RptAllCust_v2V15", qy)
            Dgv_All.Columns(6).HeaderText = "ရရန်ကျန်"
            Dgv_All.Columns(5).Visible = False
            Dgv_All.Columns(7).Visible = False
        End If
    End Sub
    Private Sub cboAllName_VisibleChanged(sender As Object, e As EventArgs) Handles txtSCAll.VisibleChanged
        cboCSType.Visible = txtSCAll.Visible
    End Sub
    Private Sub txtSCAll_VisibleChanged(sender As Object, e As EventArgs) Handles txtSCAll.VisibleChanged
        cboCSType.Visible = txtSCAll.Visible
    End Sub

    Private Function byOneRtnQry() As String
        Dim rtn As String = ""
        Select Case cboCSType.Text
            Case "အမည်"
                If DoSle = "Supplier" Then
                    rtn = " and SName Like N'" & txtSCAll.Text & "%'"
                Else
                    rtn = " and CName Like N'" & txtSCAll.Text & "%'"
                End If
            Case "ဖုန်းနံပါတ်"
                rtn = " and PhNo Like N'" & txtSCAll.Text & "%'"
            Case "လိပ်စာ"
                rtn = " and Address Like N'" & txtSCAll.Text & "%'"
        End Select
        Return rtn
    End Function

    Private Sub txtSCName_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSCName.TextChanged
        If txtSCName.Text <> "" Then
            PnlSupCust.Visible = True
            ' AID,CName,PhNo,Address
            If DoSle = "Customer" Then
                If SrvCloud = "f" Then
                    Find_List("CName like N'%" & txtSCName.Text & "%' order by CName")
                Else
                    Find_List("UPPER(CName) like UPPER('%" & txtSCName.Text & "%')  order by CName")
                End If
            Else
                Find_List_Sup(txtSCName.Text)
            End If
        Else
            PnlSupCust.Visible = False
        End If
    End Sub
    Private Sub Find_List_Sup(ByVal v1 As String)
        Try
            DataGridView2.Rows.Clear()
            Dim ds As New DataSet
            ds = New DataSet()
            If SrvCloud = "f" Then
                Dim da As SqlDataAdapter
                da = New SqlDataAdapter("Select Top(100)  AID,SName,PhNo,Address From TblSProfile Where " & v1, conn)
                da.Fill(ds, "A")
            Else
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select  AID,SName,PhNo,Address From TblSProfile Where " & v1 & " LIMIT 100", con_off)
                da.Fill(ds, "A")
            End If
            If ds.Tables("A").Rows().Count > 0 Then
                For i As Integer = 0 To ds.Tables("A").Rows().Count - 1
                    'Dim i As Integer = 0
                    'Dim fruitGroups = Sup_Table.AsEnumerable().Where(Function(y) y.Item("SName").ToString.Contains(v1.ToUpper) Or y.Item("SName").ToString.Contains(v1.ToLower))
                    'For Each grp In fruitGroups
                    DataGridView2.Rows.Add()
                    DataGridView2.Rows(i).Cells(0).Value = ds.Tables("A").Rows(i).Item("SName")
                    DataGridView2.Rows(i).Cells(1).Value = ds.Tables("A").Rows(i).Item("PhNo").ToString
                    DataGridView2.Rows(i).Cells(2).Value = ds.Tables("A").Rows(i).Item("Address").ToString
                    DataGridView2.Rows(i).Cells(3).Value = ds.Tables("A").Rows(i).Item("AID")
                    DataGridView2.Rows(i).Height = 25
                    'i += 1
                Next
            End If
        Catch ex As Exception
            MsgBox("Error : " & ex.Message)
        End Try
    End Sub
    Private Sub Find_List(ByVal v1 As String)
        Try
            DataGridView2.Rows.Clear()

            Dim ds As New DataSet
            ds = New DataSet()
            If SrvCloud = "f" Then
                Dim da As SqlDataAdapter
                da = New SqlDataAdapter("Select Top(100)  AID,CName,PhNo,Address From TblCProfile Where " & v1, conn)
                da.Fill(ds, "A")
            Else
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select  AID,CName,PhNo,Address From TblCProfile Where " & v1 & " LIMIT 100", con_off)
                da.Fill(ds, "A")
            End If
            If ds.Tables("A").Rows().Count > 0 Then
                For j As Integer = 0 To ds.Tables("A").Rows().Count - 1
                    DataGridView2.Rows.Add()
                    With ds.Tables("A").Rows(j)
                        DataGridView2.Rows(j).Cells(0).Value = .Item("CName").ToString
                        DataGridView2.Rows(j).Cells(1).Value = .Item("PhNo").ToString
                        DataGridView2.Rows(j).Cells(2).Value = .Item("Address").ToString
                        DataGridView2.Rows(j).Cells(3).Value = .Item("AID")
                        DataGridView2.Rows(j).Height = 25
                    End With
                Next
            Else
                PnlSupCust.Visible = False
            End If
        Catch ex As Exception
            MsgBox("Error : " & ex.Message)
        End Try
    End Sub
    Private Sub DataGridView2_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView2.CellDoubleClick
        Try
            txtSCName.Text = DataGridView2.CurrentRow.Cells(0).Value
            txtSCName.Focus()
            cboName_TextChanged()
        Catch ex As Exception
        End Try
        PnlSupCust.Visible = False
    End Sub
    Private Sub DataGridView2_KeyDown(sender As Object, e As KeyEventArgs) Handles DataGridView2.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Try
                    txtSCName.Text = DataGridView2.CurrentRow.Cells(0).Value
                    txtSCName.Focus()
                    cboName_TextChanged()
                Catch ex As Exception
                End Try
                PnlSupCust.Visible = False
            Case Keys.Up
                If PnlSupCust.Visible = True And DataGridView2.RowCount > 1 And DataGridView2.CurrentRow.Index = 0 Then
                    txtSCName.Focus()
                End If
        End Select
    End Sub
    Private Sub txtSCName_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSCName.KeyDown
        Select Case e.KeyData
            Case Keys.Down
                If PnlSupCust.Visible = True And DataGridView2.RowCount > 1 Then
                    DataGridView2.Focus()
                    DataGridView2.Rows(0).Selected = True
                End If
            Case Keys.Enter
                PnlSupCust.Visible = False
                cboName_TextChanged()
        End Select
    End Sub
    Private Sub cboName_TextChanged() 'sender As Object, e As EventArgs)
        Select Case DoSle
            Case "Customer"
                'Dim ds As New DataSet
                'ds = New DataSet()
                'If SrvCloud = "f" Then
                '    Dim da As SqlDataAdapter
                '    da = New SqlDataAdapter("Select AID,CName,PhNo,Address From TblCProfile Where CName = N'" & txtSCName.Text & "'", conn)
                '    da.Fill(ds, "E")
                'Else
                '    Dim da As SQLiteDataAdapter
                '    da = New SQLiteDataAdapter("Select AID,CName,PhNo,Address,OAmt,Balance From TblCProfile Where CName = '" & txtSCName.Text & "' LIMIT 1", con_off)
                '    da.Fill(ds, "E")
                'End If

                'If ds.Tables("E").Rows.Count > 0 Then
                '    lblSCDtata.Text = ds.Tables("E").Rows(0).Item("Address").ToString & ", " & ds.Tables("E").Rows(0).Item("PhNo").ToString
                'Else
                '    lblSCDtata.Text = ""
                'End If
            Case "Supplier"
                'Dim ds As New DataSet
                'ds = New DataSet()
                'If SrvCloud = "f" Then
                '    Dim da As SqlDataAdapter
                '    da = New SqlDataAdapter("Select PhNo,Address From TblSProfile Where SName = N'" & txtSCName.Text & "'", conn)
                '    da.Fill(ds, "E")
                'Else
                '    Dim da As SQLiteDataAdapter
                '    da = New SQLiteDataAdapter("Select PhNo,Address From TblSProfile Where SName = '" & txtSCName.Text & "' LIMIT 1", con_off)
                '    da.Fill(ds, "E")
                'End If

                'If ds.Tables("E").Rows.Count > 0 Then
                '    lblSCDtata.Text = ds.Tables("E").Rows(0).Item("Address").ToString & ", " & ds.Tables("E").Rows(0).Item("PhNo").ToString
                'Else
                '    lblSCDtata.Text = ""
                'End If
        End Select
    End Sub
    'End

    'New Vr
    Private Sub txtSCAll_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSCAll.TextChanged
        If txtSCAll.Text <> "" Then
            pnlAllSC.Visible = True
            ' AID,CName,PhNo,Address
            If DoSle = "Customer" Then
                Select Case cboCSType.Text
                    Case "အမည်"
                        If SrvCloud = "f" Then
                            Find_List_All("CName like N'%" & txtSCAll.Text & "%' order by CName", "CName")
                        Else
                            Find_List_All("UPPER(CName) like UPPER('%" & txtSCAll.Text & "%')  order by CName", "CName")
                        End If
                    Case "ဖုန်းနံပါတ်"
                        If SrvCloud = "f" Then
                            Find_List_All("PhNo like N'%" & txtSCAll.Text & "%' order by PhNo", "PhNo")
                        Else
                            Find_List_All("UPPER(PhNo) like UPPER('%" & txtSCAll.Text & "%')  order by PhNo", "PhNo")
                        End If
                    Case "လိပ်စာ"
                        If SrvCloud = "f" Then
                            Find_List_All("Address like N'%" & txtSCAll.Text & "%' order by Address", "Address")
                        Else
                            Find_List_All("UPPER(Address) like UPPER('%" & txtSCAll.Text & "%')  order by Address", "Address")
                        End If
                End Select
            Else
                Select Case cboCSType.Text
                    Case "အမည်"
                        Find_List_Sup_All(txtSCAll.Text, "SName")
                    Case "ဖုန်းနံပါတ်"
                        Find_List_Sup_All(txtSCAll.Text, "PhNo")
                    Case "လိပ်စာ"
                        Find_List_Sup_All(txtSCAll.Text, "Address")
                End Select

            End If
        Else
            pnlAllSC.Visible = False
        End If
    End Sub
    Private Sub Find_List_Sup_All(ByVal v1 As String, ByVal clm As String)
        Try
            DataGridView1.Rows.Clear()
            'Dim i As Integer = 0
            'Dim fruitGroups = Sup_Table.AsEnumerable().Where(Function(y) y.Item(clm).ToString.Contains(v1.ToUpper) Or y.Item(clm).ToString.Contains(v1.ToLower))
            'For Each grp In fruitGroups
            Dim ds As New DataSet
            ds = New DataSet()
            If SrvCloud = "f" Then
                Dim da As SqlDataAdapter
                da = New SqlDataAdapter("Select Top(100)  AID,SName,PhNo,Address From TblSProfile Where " & v1, conn)
                da.Fill(ds, "A")
            Else
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select  AID,SName,PhNo,Address From TblSProfile Where " & v1 & " LIMIT 100", con_off)
                da.Fill(ds, "A")
            End If
            If ds.Tables("A").Rows().Count > 0 Then
                For i As Integer = 0 To ds.Tables("A").Rows().Count - 1
                    DataGridView1.Rows.Add()
                    DataGridView1.Rows(i).Cells(0).Value = ds.Tables("A").Rows(i).Item(clm) '"SName")
                    DataGridView1.Rows(i).Cells(1).Value = ds.Tables("A").Rows(i).Item("PhNo").ToString
                    DataGridView1.Rows(i).Cells(2).Value = ds.Tables("A").Rows(i).Item("Address").ToString
                    DataGridView1.Rows(i).Cells(3).Value = ds.Tables("A").Rows(i).Item("AID")
                    DataGridView1.Rows(i).Height = 25
                    'i += 1
                Next
            End If
        Catch ex As Exception
            MsgBox("Error : " & ex.Message)
        End Try
    End Sub
    Private Sub Find_List_All(ByVal v1 As String, ByVal clm As String)
        Try
            DataGridView1.Rows.Clear()
            Dim ds As New DataSet
            ds = New DataSet()
            '"Select  AID,CName,PhNo,Address From TblCProfile  where PhNo <> '' and PhNo IS NOT NULL"
            If SrvCloud = "f" Then
                Dim da As SqlDataAdapter
                da = New SqlDataAdapter("Select Top(100)  AID,CName,PhNo,Address From TblCProfile Where " & v1, conn)
                da.Fill(ds, "A")
            Else
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select  AID,CName,PhNo,Address From TblCProfile Where " & v1 & " LIMIT 100", con_off)
                da.Fill(ds, "A")
            End If
            If ds.Tables("A").Rows().Count > 0 Then
                For j As Integer = 0 To ds.Tables("A").Rows().Count - 1
                    DataGridView1.Rows.Add()
                    With ds.Tables("A").Rows(j)
                        DataGridView1.Rows(j).Cells(0).Value = .Item(clm).ToString '"CName"
                        DataGridView1.Rows(j).Cells(1).Value = .Item("PhNo").ToString
                        DataGridView1.Rows(j).Cells(2).Value = .Item("Address").ToString
                        DataGridView1.Rows(j).Cells(3).Value = .Item("AID")
                        DataGridView1.Rows(j).Height = 25
                    End With
                Next
            Else
                pnlAllSC.Visible = False
            End If
        Catch ex As Exception
            MsgBox("Error : " & ex.Message)
        End Try
    End Sub
    Private Sub DataGridView1_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellDoubleClick
        Try
            txtSCAll.Text = DataGridView1.CurrentRow.Cells(0).Value
            txtSCAll.Focus()
            ' cboAllName_TextChanged()
        Catch ex As Exception
        End Try
        pnlAllSC.Visible = False
    End Sub
    Private Sub DataGridView1_KeyDown(sender As Object, e As KeyEventArgs) Handles DataGridView1.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Try
                    txtSCAll.Text = DataGridView1.CurrentRow.Cells(0).Value
                    txtSCAll.Focus()
                    '    cboAllName_TextChanged()
                Catch ex As Exception
                End Try
                pnlAllSC.Visible = False
            Case Keys.Up
                If pnlAllSC.Visible = True And DataGridView1.RowCount > 1 And DataGridView1.CurrentRow.Index = 0 Then
                    txtSCAll.Focus()
                End If
        End Select
    End Sub
    Private Sub txtSCAll_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSCAll.KeyDown
        Select Case e.KeyData
            Case Keys.Down
                If pnlAllSC.Visible = True And DataGridView1.RowCount > 1 Then
                    DataGridView1.Focus()
                    DataGridView1.Rows(0).Selected = True
                End If
            Case Keys.Enter
                pnlAllSC.Visible = False
                'cboAllName_TextChanged()
        End Select
    End Sub

    Private Sub cboRptType_DropDownClosed(sender As Object, e As EventArgs) Handles cboRptType.DropDownClosed
        Select Case cboRptType.Text
            Case "ဝယ်သူ"
                If pb_CS_C = 0 Then
                    MsgBox("Not Allowed!")
                    Exit Sub
                End If
                DoSle = "Customer"
                Dgv_Cust.Visible = True
                Dgv_Cust2.Visible = True
                cboCSType.SelectedIndex = 0
                LblVisi(False)
                DGV_AllList.DataSource = Nothing
                txtSCAll.Visible = False
                btnAll.Visible = False
            Case "ကုန်သွင်းသူ"
                If pb_CS_S = 0 Then
                    MsgBox("Not Allowed!")
                    Exit Sub
                End If
                DoSle = "Supplier"
                If cboSearchType.Text = "တစ်ဉီးချင်း" Then
                    Dgv_Sup.Visible = True
                    Dgv_Sup2.Visible = True
                Else
                    Dgv_All.Visible = True
                End If
                cboCSType.SelectedIndex = 0
                If Std_Currency <> "" Then
                    LblVisi(True)
                Else
                    LblVisi(False)
                End If
                'LoadSup()
                DGV_AllList.DataSource = Nothing
                txtSCAll.Visible = False
                btnAll.Visible = False
        End Select
    End Sub

    'Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
    '    Dim result As DialogResult = MessageBox.Show("ဆိုင်ဖြင့်ခွဲရှာလျင် စာရင်းဖွင့်လက်ကျန်ငွေကို ထည့်သွင်းတွက်ချက်ပေးမည်မဟုတ်ပါ။", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
    '    Select Case result
    '        Case DialogResult.OK
    '            Exit Sub
    '    End Select
    'End Sub
    'End
End Class
