Imports System.Data.SqlClient
Imports System.Data.SQLite
Public Class UCCredit
    Public Shared U As UCCredit
    Public Shared UC_Supplier As UCSupplierCredit = New UCSupplierCredit
    Public Shared Dgv_Cust As DataGridView
    Public Shared Dgv_ByVr As DataGridView
    Public Shared lbl_YaAmt As Label
    Public Shared lbl_SDate, lbl_EDate As DateTimePicker

    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub LoadIni()
        'btnCustomer.BackColor = Color.Yellow
        'btnSupplier.BackColor = Color.White
        lbl_YaAmt.Text = "0"

        cboStation.Text = LoginStore
        txtClrs()
        txtRemain.Text = ""
        txtDis.Text = "0"
        txtSCName.Text = ""
        PnlSupCust.Visible = False

        PnlSupCust.Location = New Point(txtSCName.Location.X, txtSCName.Location.Y + 33)

        cboSearchType.SelectedIndex = 0
        txtSCName.Visible = True
        lblName.Visible = True
        txtCash.Visible = True
        lblCash.Visible = True
        txtRemark.Visible = True
        lblRemark.Visible = True
        txtDis.Visible = True
        lblDis.Visible = True

        PicrSDate.Visible = False
        PicrEDate.Visible = False
        txtEDate.Visible = False
        txtSDate.Visible = False

        lblBankName.Visible = True
        cboBankName.Visible = True

        LoadBankName()

        If x_VrInPoint = True Then
            Dgv_Cust.Columns(3).DefaultCellStyle.Format = "N2"
            Dgv_Cust.Columns(4).DefaultCellStyle.Format = "N2"
            Dgv_Cust.Columns(5).DefaultCellStyle.Format = "N2"
            Dgv_Cust.Columns(6).DefaultCellStyle.Format = "N2"
            Dgv_Cust.Columns(7).DefaultCellStyle.Format = "N2"

            Dgv_ByVr.Columns(6).DefaultCellStyle.Format = "N2"
            Dgv_ByVr.Columns(7).DefaultCellStyle.Format = "N2"
            Dgv_ByVr.Columns(8).DefaultCellStyle.Format = "N2"
        Else
            Dgv_Cust.Columns(3).DefaultCellStyle.Format = "N0"
            Dgv_Cust.Columns(4).DefaultCellStyle.Format = "N0"
            Dgv_Cust.Columns(5).DefaultCellStyle.Format = "N0"
            Dgv_Cust.Columns(6).DefaultCellStyle.Format = "N0"
            Dgv_Cust.Columns(7).DefaultCellStyle.Format = "N0"

            Dgv_ByVr.Columns(6).DefaultCellStyle.Format = "N0"
            Dgv_ByVr.Columns(7).DefaultCellStyle.Format = "N0"
            Dgv_ByVr.Columns(8).DefaultCellStyle.Format = "N0"
        End If

    End Sub
    Private Sub UCOthIn_Load(sender As Object, e As EventArgs) Handles Me.Load
        lbl_YaAmt = Me.lblTotal
        lbl_SDate = Me.txtSDate
        lbl_EDate = Me.txtEDate
        Dgv_Cust = Me.DgvCust
        Dgv_ByVr = Me.DGVSale2
        DesignDGV(Dgv_Cust)
        DesignDGV(Dgv_ByVr)
        Dgv_Cust.Location = New Point(1, 65)
        Dgv_Cust.Width = 1091
        Dgv_Cust.Height = 462

        Dgv_ByVr.Location = New Point(1, 65)
        Dgv_ByVr.Width = 1091
        Dgv_ByVr.Height = 462

        MenuStrip2.Font = Ft11
        MenuStrip2.ForeColor = Color.White
        MenuStrip2.Items.Clear()
        MenuStrip2.Items.Add("ဘောင်ချာလိုက်ငွေချေရန်", Nothing, New EventHandler(AddressOf PaidByVr))
        MenuStrip2.Items.Add("ဘောင်ချာလိုက် ပေးငွေစာရင်းပြင်ရန်", Nothing, New EventHandler(AddressOf EditByVr))
        MenuStrip2.Hide()
        AddHandler Dgv_ByVr.MouseClick, AddressOf DataGridView2_MouseClick

        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("CASH / BANK ပြောင်းရန်", Nothing, New EventHandler(AddressOf ChangeCashBank))
        MenuStrip1.Items.Add("ပေးငွေ ပြင်ရန်", Nothing, New EventHandler(AddressOf EditInAmt))
        MenuStrip1.Items.Add("ပေးငွေ ဖျက်ရန်", Nothing, New EventHandler(AddressOf DelInAmt))
        MenuStrip1.Hide()

        AddHandler Dgv_Cust.MouseClick, AddressOf DataGridView1_MouseClick
        txtSDate.Text = LoginDate

        cboStation.DataSource = Store_Table
        cboStation.DisplayMember = "Store"
        cboStation.Text = LoginStore

        'FrmCPaidByVr.cboStation.DataSource = Store_Table
        'FrmCPaidByVr.cboStation.DisplayMember = "Store"
        'FrmCPaidByVr.cboStation.Text = LoginStore

        'FrmInEditAmt.cboStation.DataSource = Store_Table
        'FrmInEditAmt.cboStation.DisplayMember = "Store"
        'FrmInEditAmt.cboStation.Text = LoginStore
        PnlSupCust.Location = New Point(txtSCName.Location.X, txtSCName.Location.Y + 33)
        AddCombo()
        'ဒီနေရာအထိပဲပြီးသေးတယ် deli cod ဆက်လုပ်ရမယ်
    End Sub
    Public Sub AddCombo()
        cboSearchType.Items.Clear()
        cboSearchType.Items.Add("အကြွေး (ရ) ငွေ")
        cboSearchType.Items.Add("စရံပေး ငွေ")
        cboSearchType.Items.Add("စိုက်ပေးငွေ")
        cboSearchType.Items.Add("အကြွေး (ရ) ဘောင်ချာလိုက်")
        If is_Delivery Then cboSearchType.Items.Add("Deli COD အကြွေး (ရ) ငွေ")
        cboSearchType.Items.Add("ပြင်ဆင်ရန်")
    End Sub
    Private Sub ChangeCashBank()
        MenuStrip1.Hide()
        Try
            Dim aid As Integer = ChangeNumber(Dgv_Cust.CurrentRow.Cells(13).Value.ToString)
            If aid <= 0 Then
                MsgBox("Invalid Auto ID.")
                Exit Sub
            End If
            Dim gDate As String = Dgv_Cust.CurrentRow.Cells(1).Value.ToString

            Dim dateFormat As String = "dd/MM/yyyy"
            Dim convertedDate As DateTime = DateTime.ParseExact(gDate, dateFormat, System.Globalization.CultureInfo.InvariantCulture)

            If convertedDate <> LoginDate Then
                MsgBox("တနေ့တာအတွင်း ကျော်လွန်၍ ပြင်မရပါ။")
                Exit Sub
            End If
            '  ဒီနေရာပြင် ရန် eseller အတိုင်း
            Dim getStd As String = Dgv_Cust.CurrentRow.Cells(8).Value.ToString
            Dim ChangeStd As String = "BANK ဖြင့် ပေးငွေသို့ ပြောင်းမည်?"
            Dim toCh As String = "BANK"
            If getStd <> "CASH" Then
                ChangeStd = "CASH ဖြင့် ပေးငွေသို့ ပြောင်းမည်?"
                toCh = "CASH"
            End If
            Dim d2 As Integer = MessageBox.Show(ChangeStd, "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim Sq As String = " Where rKey = '" & RegKey & "'"
                Dim rtn As String = BankCashChange(Sq & " and AID = N'" & aid & "'", toCh, aid)
                MsgBox(rtn)
            End If

        Catch ex As Exception
            MsgBox("error! " & ex.Message)
        End Try
    End Sub
    Public Function BankCashChange(ByVal v1 As String, ByVal toChange As String, ByVal id_ As Integer) As String
        Try
            Dim M_ As String = ""
            Dim InAmt As Double = 0
            Dim InAmt_b As Double = 0
            Dim OutAmt As Double = 0
            Dim OutAmt_b As Double = 0
            Dim BName As String = ""
            Dim da As SqlDataAdapter
            Dim ds As New DataSet

            Dim Sq_ As String = "Select Top(1) InAmt,OutAmt,OutAmt_b,InAmt_b from TblBalance As S " & v1
            da = New SqlDataAdapter(Sq_, conn)
            da.Fill(ds, "E")

            If ds.Tables("E").Rows().Count > 0 Then
                InAmt = ds.Tables("E").Rows(0).Item("InAmt")
                InAmt_b = ds.Tables("E").Rows(0).Item("InAmt_b")
                OutAmt = ds.Tables("E").Rows(0).Item("OutAmt")
                OutAmt_b = ds.Tables("E").Rows(0).Item("OutAmt_b").ToString
            End If
            If InAmt = 0 And InAmt_b = 0 And OutAmt = 0 And OutAmt_b = 0 Then
                Return "ငွေ Amount များ သုည ဖြစ်နေသည်။ ပြောင်းမရပါ။"
            Else
                If toChange = "CASH" Then
                    If InAmt_b > 0 Or OutAmt_b > 0 Then
                        Dim _b As String = ""
                        If InAmt_b > 0 Then
                            _b = "InAmt = InAmt + '" & InAmt_b & "',InAmt_b = '0'"
                        End If
                        If OutAmt_b > 0 Then
                            _b = "OutAmt = OutAmt + '" & OutAmt_b & "',OutAmt_b = '0'"
                        End If
                        If _b <> "" Then
                            M_ = "Update TblBalance Set " & _b & ",bankName = 'CASH' Where AID = '" & id_ & "' and rKey = '" & RegKey & "';"
                        End If
                    Else
                        Return "ငွေ Amount များ 0 ဖြစ်နေပါသဖြင့် CASH သို့ ပြောင်းမရပါ။"
                    End If
                Else
                    With FrmRefundCashBank
                        .ShowDialog()
                        BName = .cboBankName.Text
                    End With
                    Dim _b As String = ""
                    If InAmt > 0 Then
                        _b = "InAmt_b = InAmt_b + '" & InAmt & "',InAmt = '0'"
                    End If
                    If OutAmt > 0 Then
                        _b = "OutAmt_b = OutAmt_b + '" & OutAmt & "',OutAmt = '0'"
                    End If
                    If _b <> "" Then
                        M_ = "Update TblBalance Set " & _b & ",bankName = N'" & BName & "' Where AID = '" & id_ & "' and rKey = '" & RegKey & "';"
                    End If
                End If

                M_ = M_ & "INSERT INTO TblLog (Action,Usr,rKey,Remark) values (N'CASH / BANK ပြောင်းခြင်း',N'" & RegAcNo & "','" & RegKey &
                    "',N'Cash InAmount၊ " & InAmt & ", Bank InAmount၊ " & InAmt_b & "," & toChange & " သို့ပြောင်းခြင်း (or) Cash OutAmount၊ " & OutAmt &
                    ", Bank OutAmount၊ " & OutAmt_b & "," & toChange & " သို့ပြောင်းခြင်း');"

                If M_ <> "" Then
                    If CreateTBL(M_) = True Then
                        If toChange = "CASH" Then
                            Dgv_Cust.CurrentRow.Cells(8).Value = "CASH"
                        Else
                            Dgv_Cust.CurrentRow.Cells(8).Value = BName
                        End If

                        Return "Change Complete!"
                    Else
                        Return "Error!"
                    End If
                Else
                    Return "Error!"
                End If
            End If

        Catch ex As Exception
            Return ("Error: " & ex.Message)
        End Try
    End Function
    Private Sub EditByVr()
        MenuStrip2.Hide()
        Try
            Dim CAID_ As Integer = ChangeNumber(Dgv_ByVr.CurrentRow.Cells(10).Value.ToString)
            If CAID_ = 0 Then
                MsgBox("Invalid Customer!")
                Exit Sub
            End If
            If Dgv_ByVr.CurrentRow.Cells(2).Value.ToString = "" Then
                MsgBox("Invalid Vr No.!")
                Exit Sub
            End If
            'Dim CAID_ As Integer = ChangeNumber(Dgv_ByVr.CurrentRow.Cells(10).Value.ToString)
            Dim pQty As Double = ChangeNumber(Dgv_ByVr.CurrentRow.Cells(14).Value.ToString)
            Dim RtnQty As Double = GetString_to_Double("Select Sum(ISNULL(RQty,0)) as OQty From TblSale Where VNo = N'" &
                                                       Dgv_ByVr.CurrentRow.Cells(2).Value & "'  and isReturn = '1' and CID = '" & CAID_ & "' Group By VNo")
            If pQty <= RtnQty Then
                MsgBox("အရောင်းပြန်အမ်းပြီးဖြစ်ပါတယ်။ အကြွေးဆပ်မရပါ!")
                Exit Sub
            End If
            Dim Deli As String = Dgv_ByVr.CurrentRow.Cells(11).Value.ToString
            Dim CAmt As Integer = ChangeNumber(Dgv_ByVr.CurrentRow.Cells(6).Value.ToString)
            Dim PAmt As Integer = ChangeNumber(Dgv_ByVr.CurrentRow.Cells(7).Value.ToString)
            Dim BAmt As Double = CAmt - PAmt
            If BAmt > 0 Then
                With FrmCEditByVr
                    .Text = "ပြင်ရန် " & cboSearchType.Text
                    If Deli <> "" Then .Text = "ပြင်ရန် " & cboSearchType.Text & " (" & Deli & ")"
                    .txtTotal.Text = CAmt
                    .txtPaidAmt.Text = PAmt
                    .txtOrgPaidAmt.Text = PAmt
                    .txtVr.Text = Dgv_ByVr.CurrentRow.Cells(2).Value
                    .txtSDt.Text = Dgv_ByVr.CurrentRow.Cells(1).Value
                    '     .txtSStore.Text = Dgv_ByVr.CurrentRow.Cells(9).Value
                    .CAID.Text = CAID_
                    .DAID.Text = Dgv_ByVr.CurrentRow.Cells(12).Value.ToString
                    .DmAID.Text = Dgv_ByVr.CurrentRow.Cells(13).Value.ToString
                    .txtDName.Text = Deli
                    Dim da As SqlDataAdapter
                    Dim ds As New DataSet
                    Dim Qry As String = "Select Top(1) AID,CName,PhNo,Address from TblCProfile As S Where rKey = '" & RegKey & "' and AID = N'" & CAID_ & "'"
                    da = New SqlDataAdapter(Qry, conn)
                    da.Fill(ds, "E")
                    If ds.Tables("E").Rows().Count > 0 Then
                        ' .txtAddress.Text = ds.Tables("E").Rows(0).Item("Address").ToString
                        '   .txtPhNo.Text = ds.Tables("E").Rows(0).Item("PhNo").ToString
                        .txtCName.Text = ds.Tables("E").Rows(0).Item("CName").ToString
                    Else
                        .CAID.Text = ""
                        .txtCName.Text = ""
                        MsgBox("Invalid Customer!")
                        Exit Sub
                    End If

                    .ShowDialog()
                End With
            Else
                MsgBox("Invalid Qty!")
            End If

        Catch ex As Exception

        End Try
    End Sub
    Private Sub PaidByVr()
        MenuStrip2.Hide()
        Try
            Dim CAID_ As Integer = ChangeNumber(Dgv_ByVr.CurrentRow.Cells(10).Value.ToString)
            Dim pQty As Double = ChangeNumber(Dgv_ByVr.CurrentRow.Cells(14).Value.ToString)
            Dim RtnQty As Double = GetString_to_Double("Select Sum(ISNULL(RQty,0)) as OQty From TblSale Where VNo = N'" &
                                                       Dgv_ByVr.CurrentRow.Cells(2).Value & "'  and isReturn = '1' and CID = '" & CAID_ & "' Group By VNo")
            If pQty <= RtnQty Then
                MsgBox("အရောင်းပြန်အမ်းပြီးဖြစ်ပါတယ်။ အကြွေးဆပ်မရပါ!")
                Exit Sub
            End If

            If CAID_ = 0 Then
                MsgBox("Invalid Customer!")
                Exit Sub
            End If
            If Dgv_ByVr.CurrentRow.Cells(2).Value.ToString = "" Then
                MsgBox("Invalid Vr No.!")
                Exit Sub
            End If
            Dim DliName As String = Dgv_ByVr.CurrentRow.Cells(11).Value.ToString
            Dim CAmt As Integer = ChangeNumber(Dgv_ByVr.CurrentRow.Cells(6).Value.ToString)
            Dim PAmt As Integer = ChangeNumber(Dgv_ByVr.CurrentRow.Cells(7).Value.ToString)
            Dim BAmt As Double = CAmt - PAmt
            If BAmt > 0 Then
                With FrmCPaidByVr
                    .Text = cboSearchType.Text
                    .txtCash.Text = "0"
                    .txtRAmt.Text = BAmt
                    .txtTotal.Text = CAmt
                    .txtPaidAmt.Text = PAmt
                    .txtSDt.Text = Dgv_ByVr.CurrentRow.Cells(1).Value
                    .txtRemark.Text = "" ' Dgv_ByVr.CurrentRow.Cells(8).Value
                    '.cboStation.Text = Dgv_ByVr.CurrentRow.Cells(9).Value
                    .txtVr.Text = Dgv_ByVr.CurrentRow.Cells(2).Value
                    .txtCName.Text = Dgv_ByVr.CurrentRow.Cells(3).Value
                    Find_CustData(CAID_)
                    .txtAddress.Text = txtAddress.Text
                    .txtPh.Text = txtPhNo.Text

                    .DAID.Text = Dgv_ByVr.CurrentRow.Cells(12).Value.ToString
                    .DmAID.Text = Dgv_ByVr.CurrentRow.Cells(13).Value.ToString
                    .txtDName.Text = DliName

                    .CAID.Text = CAID_
                    .ShowDialog()
                End With
            Else
                MsgBox("Invalid Qty!")
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub Find_CustData(ByVal aid As Integer)
        txtPhNo.Text = ""
        txtAddress.Text = ""
        Try
            Dim ds As New DataSet
            ds = New DataSet()
            If SrvCloud = "c" Then
                Dim sLite As String = "Select  AID,CName,PhNo,Address From TblCProfile Where  AID = '" & aid & "'"
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter(sLite, con_off)
                da.Fill(ds, "A")
            Else
                Dim sLite As String = "Select Top(100) AID,CName,PhNo,Address From TblCProfile Where AID = '" & aid & "'"
                Dim da As SqlDataAdapter
                da = New SqlDataAdapter(sLite, conn)
                da.Fill(ds, "A")
            End If
            If ds.Tables("A").Rows().Count > 0 Then
                txtPhNo.Text = ds.Tables("A").Rows(0).Item("PhNo").ToString
                txtAddress.Text = ds.Tables("A").Rows(0).Item("Address").ToString
            End If
        Catch ex As Exception
            MsgBox("Error : " & ex.Message)
        End Try
    End Sub
    Private Sub DesignDGV(ByVal dgv As DataGridView)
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
            .DefaultCellStyle.SelectionBackColor = Color.WhiteSmoke ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
            .RowTemplate.Height = 38
        End With
    End Sub
    Public Sub FindInAmtRcd(ByVal v1 As String)
        'PnlAll.Visible = True
        PnlSupCust.Visible = False
        Try
            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            'Dim SupName As String = "(Select Top(1) D1.CName from TblCProfile As D1 where D1.AID = S.CAID and rKey = '" & RegKey & "') As CName,"
            'Dim Sq_ As String = "Select " & SupName & "ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,IDate,VNo,InAmt,OutAmt,CAID,Abt,Remark," &
            '    "Store,AID,Edit_Std,bankName from TblBalance As S " & v1 & " Order By AID"

            Dim bName As String = ",CASE WHEN  (InAmt > 0) THEN N'CASH' ELSE bankName END as bankName"
            Dim SupName As String = "(Select Top(1) D1.CName from TblCProfile As D1 where D1.AID = S.CAID and rKey = '" & RegKey & "') As CName,"
            Dim Sq_ As String = "Select " & SupName & "ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,convert(varchar,IDate,103) as IDate,VNo,InAmt,CAID,Abt,Remark," &
                "Store,AID,InAmt_b,DisAmt,Type" & bName & ",OutAmt,OutAmt_b from TblBalance As S " & v1 & " and (Type = 'PFC' or Type = 'SRA' or Type ='CPV' or Type ='RFC' or Type ='PTC') Order By AID"
            da = New SqlDataAdapter(Sq_, conn)
            da.Fill(ds, "E")
            With Dgv_Cust
                .Visible = True
                Dgv_ByVr.Visible = False
                .DataSource = Nothing
                If ds.Tables("E").Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 16
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "VNo"
                    .Columns(3).DataPropertyName = "InAmt"
                    .Columns(4).DataPropertyName = "InAmt_b"
                    .Columns(5).DataPropertyName = "DisAmt"

                    .Columns(6).DataPropertyName = "OutAmt"
                    .Columns(7).DataPropertyName = "OutAmt_b"

                    .Columns(8).DataPropertyName = "bankName"
                    .Columns(9).DataPropertyName = "CName"
                    .Columns(10).DataPropertyName = "Store"
                    .Columns(11).DataPropertyName = "Abt"
                    .Columns(12).DataPropertyName = "Remark"
                    .Columns(13).DataPropertyName = "AID"
                    .Columns(14).DataPropertyName = "CAID"
                    .Columns(15).DataPropertyName = "Type"

                    Dim R As DataRow = ds.Tables("E").NewRow
                    Dim r1 As Double = ds.Tables("E").Compute("SUM(InAmt)", "")
                    Dim r2 As Double = ds.Tables("E").Compute("SUM(InAmt_b)", "")
                    Dim r3 As Double = ds.Tables("E").Compute("SUM(DisAmt)", "")

                    Dim r4 As Double = ds.Tables("E").Compute("SUM(OutAmt)", "")
                    Dim r5 As Double = ds.Tables("E").Compute("SUM(OutAmt_b)", "")

                    R("VNo") = "Total"
                    R("InAmt") = r1
                    R("InAmt_b") = r2
                    R("DisAmt") = r3

                    R("OutAmt") = r4
                    R("OutAmt_b") = r5
                    ds.Tables("E").Rows.Add(R)
                    .DataSource = ds.Tables("E")
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    lbl_YaAmt.Text = Tp(CStr((r1 + r2) - (r4 + r5)))
                    lblTotal.Text = Tp(CStr((r1 + r2) - (r4 + r5)))
                End If
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    Public Sub ReportSell_2(ByVal dt_f As String)
        Try
            Dim CashType As String = ""
            If cboSearchType.Text = "အကြွေး (ရ) ဘောင်ချာလိုက်" Then
                CashType = " and DliCashType != N'COD' and S.CID > 0 and isCrdSale = 1"
                Dgv_ByVr.Columns(11).Visible = False
            Else
                CashType = " and DliCashType = N'COD' and S.DliAID > 0  and isCrdSale = 0"
                Dgv_ByVr.Columns(11).Visible = True
            End If

            'Dim A0 As String = "(Select Top(1) D.DName from TblDProfile As D where D.AID = S.DliAID and rKey = '" & RegKey & "') As DName,"
            'Dim A1 As String = "(Select Top(1) D.IDate from TblSale As D where D.VNo = S.VNo and D.CID = S.CID and D.rKey = '" & RegKey & "') As IDate,"
            'Dim A2 As String = "(Select Top(1) D.Store from TblSale As D where D.VNo = S.VNo and D.CID = S.CID and D.rKey = '" & RegKey & "') As Store,"
            'Dim A3 As String = "(Select Top(1) D.CName from TblCProfile As D where D.AID = S.CID and rKey = '" & RegKey & "') As CName,"
            'Dim sq As String = "Select " + A1 + A2 + A3 + A0 + "ROW_NUMBER() OVER(ORDER BY S.VNo ASC) AS Row,VNo,DliAID,DMenAID,CID,Sum(Qty) As Qty,ROUND(SUM((Qty * (Price - Discount))),2) as Total,"
            'sq = sq + "ROUND(SUM((Qty * ISNULL(Discount,0))),2) as DisTotal,SUM(ISNULL(VrPaid,0)) as paidAmt,ROUND(SUM((Qty * (Price - Discount))) -SUM(ISNULL(VrPaid,0))  ,2)  as BlcAmt from TblSale As S " +
            '    dt_f + " and Qty <> 0 " & CashType & " Group By VNo,CID,DliAID,DMenAID Order by Max(AID) ASC"

            'TblSale AID, IDate, VNo, Barcode, StockName, Catg, Qty, Discount, Price, Store, CID, rKey, SaleType, AvAID, PPrice, UName, Tax, isReturn, Counter,
            'Cashier, uFormula, duPriceName, dQty, pQty, sUName, SaveSuName, SaveSuQtyFList,
            'SaveSuQty, ExpDate, VrPaid, Remark, bankName, Staff, ITime, SubCatg, BrdnName, DliAID, DMenAID, DliCashType,
            'dliRmk, pDate, pTime, isPick, isCrdSale, Device, dueDay, RQty, RDate, RRemark

            Dim A0 As String = "(Select Top(1) D.DName from TblDProfile As D where D.AID = S.DliAID and rKey = '" & RegKey & "') As DName,"
            Dim A1 As String = "(Select Top(1) D.IDate from TblSale As D where D.VNo = S.VNo and D.CID = S.CID) As IDate,"
            Dim A2 As String = "(Select Top(1) D.Store from TblSale As D where D.VNo = S.VNo and D.CID = S.CID) As Store,"
            Dim A3 As String = "(Select Top(1) D.CName from TblCProfile As D where D.AID = S.CID and rKey = '" & RegKey & "') As CName,"
            Dim sq As String = "Select " + A1 + A2 + A3 + A0 + "ROW_NUMBER() OVER(ORDER BY S.VNo ASC) AS Row,VNo,DliAID,DMenAID,CID,Sum(Qty) As Qty,ROUND(SUM((Qty * ((Price + Tax) - Discount))),2) as Total,Sum(pQty) As pQty,"
            sq = sq + "ROUND(SUM((Qty * Discount)),2) as DisTotal,ROUND(SUM((Qty * Tax)),2) as TaxTotal,SUM(VrPaid) as paidAmt,ROUND(  SUM((Qty * ((Price + Tax) - Discount))) - SUM(VrPaid)  ,2)  as BlcAmt from TblSale As S " +
                dt_f + " and Qty <> 0 " & CashType & " Group By VNo,CID,DliAID,DMenAID Order by Max(AID) ASC"
            Dim dt As DataTable
            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            da = New SqlDataAdapter(sq, conn)
            da.Fill(ds, "E")
            dt = ds.Tables("E")
            With Dgv_ByVr
                .Visible = True
                Dgv_Cust.Visible = False
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 15
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "VNo"
                    .Columns(3).DataPropertyName = "CName"
                    .Columns(4).DataPropertyName = "Qty"
                    .Columns(5).DataPropertyName = "DisTotal"
                    .Columns(6).DataPropertyName = "Total"
                    .Columns(7).DataPropertyName = "paidAmt"
                    .Columns(8).DataPropertyName = "BlcAmt"
                    .Columns(9).DataPropertyName = "Store"
                    .Columns(10).DataPropertyName = "CID"
                    .Columns(11).DataPropertyName = "DName"
                    .Columns(12).DataPropertyName = "DliAID"
                    .Columns(13).DataPropertyName = "DMenAID"
                    .Columns(14).DataPropertyName = "pQty"
                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(Qty)", "")
                    Dim r2 As Double = dt.Compute("SUM(Total)", "")
                    Dim r3 As Double = dt.Compute("SUM(DisTotal)", "")
                    Dim r30 As Double = dt.Compute("SUM(TaxTotal)", "")
                    Dim r4 As Double = dt.Compute("SUM(paidAmt)", "")
                    Dim r5 As Double = dt.Compute("SUM(BlcAmt)", "")
                    R("VNo") = "Total"
                    R("Qty") = r1
                    R("Total") = r2
                    R("DisTotal") = r3
                    R("paidAmt") = r4
                    R("BlcAmt") = r5

                    dt.Rows.Add(R)
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    'If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                    .Columns(5).Visible = False
                    lbl_YaAmt.Text = Tp(CStr(r2))
                    lblTotal.Text = Tp(CStr(r2))
                End If
            End With
            Me.Cursor = Cursors.Arrow
            PnlSupCust.Visible = False
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub
    Private Sub MenuStrip1_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip1.MouseLeave
        MenuStrip1.Hide()
    End Sub
    Private Sub MenuStrip1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip1.Paint
        Form_Gradient(Me.MenuStrip1, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub MenuStrip2_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip2.MouseLeave
        MenuStrip2.Hide()
    End Sub
    Private Sub MenuStrip2_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip2.Paint
        Form_Gradient(Me.MenuStrip2, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub DataGridView1_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) 'Handles Dgv_Cust.MouseClick
        Try
            If Dgv_Cust.Rows.Count > 0 Then
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = Dgv_Cust.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = Dgv_Cust.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = Dgv_Cust.HitTest(e.X, e.Y)
                    If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                        MenuStrip1.Location = New Point(e.X, e.Y + 30)
                        MenuStrip1.Show()
                    End If
                End If
            End If
            '     End If
        Catch ex As Exception
            'MsgBox("Invalid Edit!")
        End Try
    End Sub
    Private Sub DataGridView2_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs)
        Try
            If Dgv_ByVr.Rows.Count > 0 Then
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = Dgv_ByVr.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = Dgv_ByVr.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = Dgv_ByVr.HitTest(e.X, e.Y)
                    If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                        MenuStrip2.Location = New Point(e.X, e.Y + 40)
                        MenuStrip2.Show()
                    End If
                End If
            End If
            '     End If
        Catch ex As Exception
            'MsgBox("Invalid Edit!")
        End Try
    End Sub
    Private Sub EditInAmt()
        MenuStrip1.Hide()
        Try
            Dim CAID_ As Integer = ChangeNumber(Dgv_Cust.CurrentRow.Cells(14).Value.ToString)
            If CAID_ = 0 Then
                MsgBox("Invalid Customer!")
                Exit Sub
            End If
            Dim Chk_ As String = Dgv_Cust.CurrentRow.Cells(15).Value.ToString
            If Chk_ = "PFC" Or Chk_ = "RPC" Or Chk_ = "PTC" Then

                Dim aid_ As Integer = ChangeNumber(Dgv_Cust.CurrentRow.Cells(13).Value.ToString)
                If aid_ = 0 Then
                    MsgBox("Invalid record!")
                    Exit Sub
                End If
                'adsadsadasdsadasdasdasd
                Dim InAmt As Integer = ChangeNumber(Dgv_Cust.CurrentRow.Cells(3).Value.ToString)
                Dim BankAmt As Integer = ChangeNumber(Dgv_Cust.CurrentRow.Cells(4).Value.ToString)
                Dim DisAmt As Integer = ChangeNumber(Dgv_Cust.CurrentRow.Cells(5).Value.ToString)

                Dim OutAmt As Integer = ChangeNumber(Dgv_Cust.CurrentRow.Cells(6).Value.ToString)
                Dim OutAmt_bank As Integer = ChangeNumber(Dgv_Cust.CurrentRow.Cells(7).Value.ToString)

                If InAmt = 0 And BankAmt = 0 And OutAmt = 0 And OutAmt_bank = 0 Then
                    MsgBox("Invalid Amount!")
                    Exit Sub
                End If
                '       ဒီနေရာပြင် ရန် eseller အတိုင်း
                With FrmInEditAmt
                    .txtCash.Enabled = False
                    .txtCashByBank.Enabled = False
                    .txtDiscount.Enabled = False
                    .txtOutAmt.Enabled = False
                    .txtOutAmtBank.Enabled = False

                    .Text = "ပြင်ရန်"

                    If InAmt > 0 Then
                        .txtCash.Enabled = True
                        .txtCash.Text = Tp(InAmt)
                    End If
                    If BankAmt > 0 Then
                        .txtCashByBank.Enabled = True
                        .txtCashByBank.Text = Tp(BankAmt)
                    End If

                    If DisAmt > 0 Then
                        .txtDiscount.Enabled = True
                        .txtDiscount.Text = Tp(DisAmt)
                    End If

                    If OutAmt > 0 Then
                        .txtOutAmt.Enabled = True
                        .txtOutAmt.Text = Tp(OutAmt)
                    End If

                    If OutAmt_bank > 0 Then
                        .txtOutAmtBank.Enabled = True
                        .txtOutAmtBank.Text = Tp(OutAmt_bank)
                    End If

                    .txtRemark.Text = Dgv_Cust.CurrentRow.Cells(12).Value
                    .txtCustomer.Text = Dgv_Cust.CurrentRow.Cells(9).Value.ToString
                    .AID.Text = aid_
                    .txtVrNo.Text = Dgv_Cust.CurrentRow.Cells(2).Value
                    .ShowDialog()
                End With

            Else
                MsgBox("Customer မှ ပေးချေထားငွေကိုသာ ပြင်လို့ရပါသည်")
                Exit Sub
            End If
        Catch ex As Exception
            MsgBox("error: " & ex.Message)
        End Try
    End Sub
    Private Sub DelInAmt()
        MenuStrip1.Hide()
        Try
            Dim CAID_ As Integer = ChangeNumber(Dgv_Cust.CurrentRow.Cells(14).Value.ToString)
            If CAID_ = 0 Then
                MsgBox("Invalid Customer!")
                Exit Sub
            End If
            Dim Chk_ As String = Dgv_Cust.CurrentRow.Cells(15).Value.ToString
            If Chk_ = "PFC" Or Chk_ = "RPC" Or Chk_ = "PTC" Then
                Dim aid_ As Integer = ChangeNumber(Dgv_Cust.CurrentRow.Cells(13).Value.ToString)
                If aid_ = 0 Then
                    MsgBox("Invalid!")
                    Exit Sub
                End If
                Dim d2 As Integer = MessageBox.Show("You want to Delete?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                If d2 = 6 Then
                    Dim M_ As String = "INSERT INTO TblLog(Action,Usr,rKey,Remark) values (N'ဖေါက်သည်မှ ပေးငွေ ဖျက်ခြင်း',N'" & RegAcNo & "','" & RegKey &
                        "',N'ဝယ်သူအမည် ၊ " & Dgv_Cust.CurrentRow.Cells(9).Value.ToString & "');"

                    If CreateTBL("Delete From TblBalance Where AID = '" & aid_ & "' and rKey = '" & RegKey & "';" & M_) = True Then
                        Dgv_Cust.Rows.Remove(Dgv_Cust.CurrentRow)
                        MsgBox("Delete Complete!")
                    End If
                End If
            Else
                MsgBox("Customer မှ ပေးချေထားငွေကိုသာ ဖျက်လို့ရပါသည်")
                Exit Sub
            End If

        Catch ex As Exception
            MsgBox("error: " & ex.Message)
        End Try
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles PictureBox3.Click
        Select Case cboSearchType.Text
            Case "အကြွေး (ရ) ငွေ"
                CashLone("PFC", True)
                'PFC = Paid From Customer
            Case "စရံပေး ငွေ"
                CashLone("RFC", True)
                'RFC = Reserve from Customer
            Case "စိုက်ပေးငွေ"
                CashLone("PTC", False)
                'PTC = Plant to Customer
            Case "အကြွေး (ရ) ဘောင်ချာလိုက်", "Deli COD အကြွေး (ရ) ငွေ"
                FindByVrCash()
            Case "ပြင်ဆင်ရန်"
                FindByEditCash()
        End Select

    End Sub
    Private Sub FindByEditCash()
        Dim dte1 As String = txtSDate.Text
        Dim dte2 As String = txtEDate.Text
        If dte1 = "Start Date" Then
            MsgBox("Select Start Date!")
            Exit Sub
        End If
        If dte2 = "End Date" Then
            MsgBox("Select End Date!")
            Exit Sub
        End If

        Dim q_ As String = ""
        If cboStation.Text <> "" Then
            q_ = " and S.Store = N'" & cboStation.Text & "'"
        End If

        Dim Sq2 As String = " Where S.rKey = '" & RegKey & "'" & q_
        FindInAmtRcd(Sq2 & " and S.IDate BETWEEN '" & dte1 & "' AND '" & dte2 & "' and S.CAID > 0 ")
    End Sub
    Private Sub FindByVrCash()
        If AID.Text = "" Then
            MsgBox("Find Customer First!")
            Exit Sub
        End If
        Dim dte1 As String = txtSDate.Text
        Dim dte2 As String = txtEDate.Text
        If dte1 = "Start Date" Then
            MsgBox("Select Start Date!")
            Exit Sub
        End If
        If dte2 = "End Date" Then
            MsgBox("Select End Date!")
            Exit Sub
        End If

        If txtSCName.Text <> "" Then
            Dim qy As String = " Where S.rKey = '" & RegKey & "'"
            If cboStation.Text <> "" Then
                qy = qy & " and S.Store = N'" & cboStation.Text & "'"
            End If
            'Dim sq_l As String = " and S.CID = (Select Top(1) AID From TblCProfile Where CName = N'" & txtSCName.Text & "' and rKey = '" & RegKey & "')"
            'ReportSell_2(qy & " and S.IDate BETWEEN '" & dte1 & "' AND '" & dte2 & "'" & sq_l)

            Dim sq_l As String = " and S.CID = (Select Top(1) AID From TblCProfile Where CName = N'" & txtSCName.Text & "' and rKey = '" & RegKey & "')"
            If cboSearchType.Text = "Deli COD အကြွေး (ရ) ငွေ" Then ' TblDProfile (DName,PhNo,Address,OAmt,rKey,Town)
                sq_l = " and S.DliAID = (Select Top(1) AID From TblDProfile Where DName = N'" & txtSCName.Text & "' and rKey = '" & RegKey & "')"
            End If
            ReportSell_2(qy & " and S.IDate BETWEEN '" & dte1 & "' AND '" & dte2 & "'" & sq_l)

        Else
            MsgBox("Select Customer Name!")
            Exit Sub
        End If

    End Sub
    Private Sub CashLone(ByVal key_ As String, ByVal isIn As Boolean)
        Dim Rmk As String = UnUsedRemove(txtRemark.Text)

        Dim bankName As String = cboBankName.Text
        If bankName = "" Then
            MsgBox("Select CASH / BANK !")
            Exit Sub
        End If

        'Dim Amt As Double = ChangeNumber(txtCash.Text)
        Dim Disc As Double = ChangeNumber(txtDis.Text)
        Dim OutAmt As Double = ChangeNumber(txtCash.Text)

        Dim Abt As String = cboSearchType.Text

        Dim CName As String = UnUsedRemove(txtSCName.Text)
        If AID.Text = "" Or AID.Text = "0" Then
            MsgBox("ဝယ်သူအမည် ရွေးချယ်ပါ!")
            Exit Sub
        End If

        Dim M_ As String = ""
        Dim SvStore As String = LoginStore
        Dim aid_ As Integer = ChangeNumber(AID.Text)
        Dim STime As String = Now.TimeOfDay().ToString()
        Dim VNo As String = cboSearchType.Text

        'AID, IDate, VNo, InAmt, OutAmt, InAmtC, OutAmtC, DisAmt, DisAmtC, SAID, CAID, Abt, Remark, CuryRate, rKey, Store, Type, sTime, bankName,
        'CashAccount, DliAID, DMenAID, DliCashType, CrdSaleAmt, CrdPurchaseAmt, 
        ' isCrdSale, isCrdPurchase, dueDay, InAmt_b, OutAmt_b

        Dim q_clm As String = ""
        Dim q_data As String = ""
        If isIn Then
            If OutAmt = 0 Then
                MsgBox("Set the Cash Amount!")
                Exit Sub
            End If
            If bankName <> "CASH" Then
                q_clm = "InAmt_b"
                q_data = "'" & OutAmt & "'"
            Else
                q_clm = "InAmt,DisAmt"
                q_data = "'" & OutAmt & "','" & Disc & "'"
            End If

        Else
            If OutAmt = 0 Then
                MsgBox("Set the Amount!")
                Exit Sub
            End If
            If bankName <> "CASH" Then
                q_clm = "OutAmt_b"
                q_data = "'" & OutAmt & "'"
            Else
                q_clm = "OutAmt"
                q_data = "'" & OutAmt & "'"
            End If
        End If
        'OutAmt_b, OutAmt
        'IDate,VNo," & cb & ",DisAmt,SAID,Abt,Remark,Store,rKey,sTime,bankName,OutAmtC,CashAccount,Type

        M_ = M_ & "INSERT INTO TblBalance (VNo," & q_clm & ",CAID,Abt,Remark,Store,rKey,sTime,bankName,CashAccount,Type) values (" &
         "N'" & VNo & "'," & q_data & ",'" & aid_ & "',N'" & Abt & "',N'" & Rmk & "',N'" & SvStore & "','" &
                    RegKey & "','" & STime & "',N'" & bankName & "',N'" & LoginCashAccount & "','" & key_ & "');"

        M_ = M_ & "INSERT INTO TblLog (Action,Usr,rKey,Remark) values (N'" & Abt & "',N'" & RegAcNo & "','" & RegKey &
                    "',N'ဝယ်သူအမည် ၊ " & txtSCName.Text & ", မှတ်ချက်၊ " & Rmk & ", Amount: " & Tp(OutAmt) & "');"
        If CreateTBL(M_) = True Then
            If chkPrint.Checked = True Then
                Find_CustData(aid_)
                Print()
            End If

            Dim Sq As String = " Where S.rKey = '" & RegKey & "' and S.Store = N'" & SvStore & "' and S.CAID = '" & aid_ & "'"
            FindInAmtRcd(Sq & " and S.IDate = '" & LoginDate & "'")
            txtClrs()
            txtSCName.Text = ""
        Else
            MsgBox("Fail!")
        End If
    End Sub
    Private Sub AddToVrDGV()
        Dim Amt As Double = ChangeNumber(txtCash.Text)
        Dim DisAmt As Double = ChangeNumber(txtDis.Text)
        Prt_Vr_DGV_2.Rows.Clear()
        'For j = 0 To SDgv.RowCount - 1
        '    With SDgv.Rows(j)
        Prt_Vr_DGV_2.Rows.Add()
        Prt_Vr_DGV_2.Rows(0).Cells(0).Value = "1" ' .Cells(0).Value
        Prt_Vr_DGV_2.Rows(0).Cells(1).Value = "Customer မှ အကြွေးဆပ်" '.Cells(2).Value
        Prt_Vr_DGV_2.Rows(0).Cells(2).Value = "" '.Cells(3).Value
        Prt_Vr_DGV_2.Rows(0).Cells(3).Value = Tpc(DisAmt) ' Tpc(.Cells(6).Value)
        'If DoDisEnter = True Then
        '    Prt_Vr_DGV_2.Rows(j).Cells(4).Value = Tpc(.Cells(10).Value * .Cells(6).Value)
        'Else
        Prt_Vr_DGV_2.Rows(0).Cells(4).Value = Tpc(Amt) ' Tpc(.Cells(8).Value)
        'End If
        Prt_Vr_DGV_2.Rows(0).Cells(5).Value = "" 'Tpc(.Cells(6).Value)
        Prt_Vr_DGV_2.Rows(0).Cells(6).Value = "" '.Cells(5).Value.ToString
        '    End With
        'Next
    End Sub
    Private Sub Print()
        AddToVrDGV()
        Dim Disc As Double = ChangeNumber(txtDis.Text)
        Dim Amt As Double = ChangeNumber(txtCash.Text)
        Dim rAmt As Double = ChangeNumber(txtRemain.Text)
        Dim NowRem As Double = rAmt - Amt

        Dim Lbl_P() As String
        ReDim Lbl_P(9)
        Lbl_P(0) = "ယခင်ကျန်ငွေ" 'lblTotal.Text
        Lbl_P(1) = "လျော့ငွေ" 'lblPaidAmt.Text
        Lbl_P(2) = ""
        Lbl_P(3) = ""
        Lbl_P(4) = "ရငွေ "  'lblRAmt.Text
        Lbl_P(5) = "ယခုကျန်ငွေ" 'lblCash.Text
        Lbl_P(6) = ""
        Lbl_P(7) = ""
        Lbl_P(8) = ""
        Lbl_P(9) = ""

        Dim Lbl_Dta() As String
        ReDim Lbl_Dta(9)
        Lbl_Dta(0) = Tpc(rAmt)
        Lbl_Dta(1) = Tpc(Disc)
        Lbl_Dta(2) = ""
        Lbl_Dta(3) = ""
        Lbl_Dta(4) = Tpc(Amt)
        Lbl_Dta(5) = Tpc(NowRem)
        Lbl_Dta(6) = ""
        Lbl_Dta(7) = ""
        Lbl_Dta(8) = ""
        Lbl_Dta(9) = ""

        Dim V_lbl() As String
        ReDim V_lbl(11)
        V_lbl(0) = txtSCName.Text
        V_lbl(1) = txtAddress.Text
        V_lbl(2) = txtPhNo.Text
        V_lbl(3) = "Customer မှ အကြွေးဆပ်"
        V_lbl(4) = LoginDate & ": " & TimeOfDay()
        V_lbl(5) = LoginUser
        V_lbl(6) = ""
        V_lbl(7) = "0"
        V_lbl(8) = ""
        V_lbl(9) = ""
        V_lbl(10) = ""
        Global_Print(Lbl_P, Lbl_Dta, V_lbl, x_VrPrtCopy, True, x_PrinterName, x_CrPrintVrSize, "")
    End Sub

    Public Sub LoadBankName()
        'Dim bTable As DataTable = Get_BankCADataTable(1, LoginCashAccount, True)
        cboBankName.DataSource = CashAccount_Table
        cboBankName.DisplayMember = "Account"
        cboBankName.Text = "CASH"

        'FrmInEditAmt.cboBankName.DataSource = bTable
        'FrmInEditAmt.cboBankName.DisplayMember = "TitleName"


        'FrmCPaidByVr.cboBankName.DataSource = bTable
        'FrmCPaidByVr.cboBankName.DisplayMember = "bankName"

        'FrmCEditByVr.cboBankName.DataSource = bTable
        'FrmCEditByVr.cboBankName.DisplayMember = "bankName"
    End Sub
    Public Sub txtClrs()
        txtCash.Text = ""
        txtRemark.Text = ""
        txtDis.Text = ""
        AID.Text = ""
        txtRemain.Text = ""
        lblTotal.Text = ""
        lbl_YaAmt.Text = "0"
    End Sub

    Private Sub txtSCName_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSCName.TextChanged
        If txtSCName.Text <> "" Then
            PnlSupCust.Visible = True
            Find_List(txtSCName.Text)
        Else
            PnlSupCust.Visible = False
        End If
    End Sub

    Private Sub Find_List(ByVal v1 As String)
        Try
            DataGridView2.Rows.Clear()
            Dim ds As New DataSet
            ds = New DataSet()
            If SrvCloud = "c" Then
                Dim sLite As String = "Select  AID,CName,PhNo,Address From TblCProfile Where UPPER(CName) like UPPER('%" & v1 & "%')  order by CName LIMIT 100"
                If cboSearchType.Text = "Deli COD အကြွေး (ရ) ငွေ" Then
                    ' TblDProfile (DName,PhNo,Address,OAmt,rKey,Town)
                    sLite = "Select  AID,DName as CName,PhNo,Address From TblDProfile Where UPPER(DName) like UPPER('%" & v1 & "%')  order by DName LIMIT 100"
                End If

                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter(sLite, con_off)
                da.Fill(ds, "A")
            Else
                Dim sLite As String = "Select Top(100) AID,CName,PhNo,Address From TblCProfile Where CName like N'%" & v1 & "%' order by CName"
                If cboSearchType.Text = "Deli COD အကြွေး (ရ) ငွေ" Then
                    sLite = "Select Top(100)   AID,DName as CName,PhNo,Address From TblDProfile Where DName like N'%" & v1 & "%'  order by DName"
                End If
                Dim da As SqlDataAdapter
                da = New SqlDataAdapter(sLite, conn)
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
                If PnlSupCust.Visible = True And DataGridView2.RowCount > 0 And DataGridView2.CurrentRow.Index = 0 Then
                    txtSCName.Focus()
                End If
        End Select
    End Sub
    Private Sub txtSCName_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSCName.KeyDown
        Select Case e.KeyData
            Case Keys.Down
                If PnlSupCust.Visible = True And DataGridView2.RowCount > 0 Then
                    DataGridView2.Focus()
                    DataGridView2.Rows(0).Selected = True
                End If
            Case Keys.Enter
                PnlSupCust.Visible = False
                cboName_TextChanged()
        End Select
    End Sub
    Private Sub cboName_TextChanged()
        Dim Cust As String = "SELECT TOP (1)  S.AID,S.OAmt + ISNULL(SUM_Sale.TotalSale, 0) - ISNULL(SUM_Balance.TotalBalance, 0) AS Amt
FROM TblCProfile AS S LEFT JOIN (SELECT  D.CID,SUM(((D.Price + D.Tax) - D.Discount) * D.Qty  - ((D.Price + D.Tax) - D.Discount) * D.RQty) AS TotalSale
    FROM TblSale AS D  WHERE D.rKey = '" & RegKey & "'  GROUP BY D.CID) AS SUM_Sale   ON SUM_Sale.CID = S.AID LEFT JOIN (SELECT  D1.CAID,
SUM((D1.InAmt + D1.DisAmt + D1.InAmt_b) - (D1.OutAmt + D1.OutAmt_b)) AS TotalBalance  FROM TblBalance AS D1 WHERE D1.rKey = '" & RegKey & "'
      AND D1.DliCashType != 'COD' GROUP BY D1.CAID) AS SUM_Balance  ON SUM_Balance.CAID = S.AID WHERE S.rKey = '" & RegKey & "'  AND S.CName = N'" & txtSCName.Text & "';"

        'Dim subQry As String = "(S.OAmt +    ISNULL((Select Sum((((D.Price + D.Tax) -D.Discount) * D.Qty) - (((D.Price + D.Tax) - D.Discount) * D.RQty))  from TblSale As D  where D.CID = S.AID and rKey = '" & RegKey & "'), 0) -" &
        '"ISNULL((Select Sum((InAmt + DisAmt + InAmt_b) - (OutAmt + OutAmt_b))   from TblBalance As D1 where D1.CAID = S.AID and rKey = '" & RegKey & "' and DliCashType !='COD'), 0 )) As Amt"
        'Dim newQry As String = "Select Top(1)  S.AID," & subQry & " from TblCProfile As S Where rKey = '" & RegKey & "' and CName = N'" & txtSCName.Text & "'"  -- Original Query

        If cboSearchType.Text = "Deli COD အကြွေး (ရ) ငွေ" Then
            Cust = "SELECT TOP (1)  S.AID,S.OAmt + ISNULL(SUM_Sale.TotalSale, 0) - ISNULL(SUM_Balance.TotalBalance, 0) AS Amt
FROM TblDProfile AS S LEFT JOIN (SELECT  D.DliAID,SUM(((D.Price + D.Tax) - D.Discount) * D.Qty  - ((D.Price + D.Tax) - D.Discount) * D.RQty) AS TotalSale
    FROM TblSale AS D  WHERE D.rKey = '" & RegKey & "'  GROUP BY D.DliAID) AS SUM_Sale   ON SUM_Sale.DliAID = S.AID LEFT JOIN (SELECT  D1.DliAID,
SUM((D1.InAmt + D1.DisAmt + D1.InAmt_b) - (D1.OutAmt + D1.OutAmt_b)) AS TotalBalance  FROM TblBalance AS D1 WHERE D1.rKey = '" & RegKey & "'
      AND D1.DliCashType != 'COD' GROUP BY D1.DliAID) AS SUM_Balance  ON SUM_Balance.DliAID = S.AID WHERE S.rKey = '" & RegKey & "'  AND S.DName = N'" & txtSCName.Text & "';"

            'Cust = "WITH SalesData AS (SELECT  D.DliAID, SUM((D.Price - ISNULL(D.Discount, 0)) * D.Qty) AS TotalSales, SUM(D.VrPaid) AS TotalPaid FROM TblSale D " &
            '   "WHERE D.DliCashType = 'COD'  AND D.rKey = '" & RegKey & "'  AND D.isReturn = '0'  GROUP BY D.DliAID)," &
            '   "RefundData AS (SELECT D.DliAID, SUM(D.Amt) AS TotalRefund  FROM TblRefund D WHERE D.DliCashType = 'COD' AND D.rKey = '" & RegKey & "' GROUP BY D.DliAID)," &
            '   "RefundedSales AS (SELECT D.DliAID, SUM(D.RQty * (D.Price - ISNULL(D.Discount, 0))) AS TotalRefundedSales FROM TblSale D  WHERE D.DliCashType = 'COD' AND D.rKey = '" & RegKey & "'  GROUP BY D.DliAID)" &
            '   "Select  ISNULL(SD.TotalSales, 0) + ISNULL(RD.TotalRefund, 0)  -  (ISNULL(SD.TotalPaid, 0) + ISNULL(RS.TotalRefundedSales, 0)) AS Amt,S.AID FROM TblDProfile S LEFT JOIN" &
            '   " SalesData SD ON S.AID = SD.DliAID LEFT JOIN RefundData RD ON S.AID = RD.DliAID LEFT JOIN RefundedSales RS ON S.AID = RS.DliAID WHERE S.rKey = '" & RegKey & "' and S.DName = N'" & txtSCName.Text & "';"
        End If
        'Start here from eSeller
        AID.Text = ""
        Dim ds As New DataSet
        Dim da As SqlDataAdapter
        da = New SqlDataAdapter(Cust, conn)
        da.Fill(ds, "E")
        If ds.Tables("E").Rows.Count > 0 Then
            Dim Amt As Double = ds.Tables("E").Rows(0).Item("Amt")
            txtRemain.Text = Tp(Amt)
            AID.Text = ds.Tables("E").Rows(0).Item("AID").ToString
        Else
            txtClrs()
        End If
        'Else
        '    txtClrs()
        'End If
    End Sub

    Private Sub cboSearchType_DropDownClosed(sender As Object, e As EventArgs) Handles cboSearchType.DropDownClosed
        Select Case cboSearchType.Text
            Case "အကြွေး (ရ) ငွေ", "စရံပေး ငွေ"
                txtSCName.Visible = True
                lblName.Visible = True
                txtCash.Visible = True
                lblCash.Visible = True
                txtRemark.Visible = True
                lblRemark.Visible = True
                txtRemain.Visible = True
                lblReamin.Visible = True

                txtDis.Visible = True
                lblDis.Visible = True

                PicrSDate.Visible = False
                PicrEDate.Visible = False
                txtSDate.Visible = False
                txtEDate.Visible = False

                lblBankName.Visible = True
                cboBankName.Visible = True

                lblCash.Text = "ရငွေ"
            Case "စိုက်ပေးငွေ"
                txtSCName.Visible = True
                lblName.Visible = True
                txtCash.Visible = True
                lblCash.Visible = True
                txtRemark.Visible = True
                lblRemark.Visible = True
                txtRemain.Visible = True
                lblReamin.Visible = True

                txtDis.Visible = True
                lblDis.Visible = True

                PicrSDate.Visible = False
                PicrEDate.Visible = False
                txtSDate.Visible = False
                txtEDate.Visible = False

                lblBankName.Visible = True
                cboBankName.Visible = True

                lblCash.Text = "စိုက်ငွေ"
            Case "အကြွေး (ရ) ဘောင်ချာလိုက်", "Deli COD အကြွေး (ရ) ငွေ"
                lblCash.Text = "ရငွေ"
                txtSCName.Visible = True
                lblName.Visible = True
                txtCash.Visible = False
                lblCash.Visible = False
                txtRemark.Visible = False
                lblRemark.Visible = False
                txtRemain.Visible = True
                lblReamin.Visible = True

                txtDis.Visible = False
                lblDis.Visible = False

                PicrSDate.Visible = True
                PicrEDate.Visible = True
                txtSDate.Visible = True
                txtEDate.Visible = True


                lblBankName.Visible = False
                cboBankName.Visible = False
            Case "ပြင်ဆင်ရန်"
                txtSCName.Visible = False
                lblName.Visible = False
                txtCash.Visible = False
                lblCash.Visible = False
                txtRemark.Visible = False
                lblRemark.Visible = False
                txtRemain.Visible = False
                lblReamin.Visible = False

                txtDis.Visible = False
                lblDis.Visible = False

                PicrSDate.Visible = True
                PicrEDate.Visible = True
                txtSDate.Visible = True
                txtEDate.Visible = True

                lblBankName.Visible = False
                cboBankName.Visible = False


        End Select
    End Sub

End Class