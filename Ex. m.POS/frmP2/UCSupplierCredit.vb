Imports System.Data.SqlClient
Imports System.Data.SQLite
Public Class UCSupplierCredit
    Public Shared U As UCSupplierCredit
    Public Shared Dgv_Cust As DataGridView
    Public Shared Dgv_ByVr As DataGridView
    Public Shared Dgv_Consign As DataGridView
    Public Shared lbl_YaAmt As Label
    Public Shared lbl_TotalKs As Label
    Public Shared lbl_SDate, lbl_EDate As DateTimePicker

    Dim img_entr As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\enter_img.png")
    Dim img_Cldr As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\calender.png")
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub LoadIni()
        btnCustomer.BackColor = Color.White
        btnSupplier.BackColor = Color.Yellow
        lbl_YaAmt.Text = "0"
        lbl_TotalKs.Text = "Ks"
        'Dim Sq As String = " Where S.rKey = '" & RegKey & "' and S.Store = N'" & LoginStore & "'"
        'FindInAmtRcd(Sq & " and S.IDate = '" & LoginDate & "'  and S.SAID > 0 ")

        cboStation.Text = LoginStore

        txtClrs()
        txtRemain.Text = ""
        txtRemainC.Text = ""
        txtDis.Enabled = True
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

        txtRemain.Visible = True
        txtRemain.Visible = True

        txtRemainC.Visible = True
        txtRemainC.Visible = True

        txtCashC.Visible = True
        lblCashC.Visible = True

        PicrSDate.Visible = False
        PicrEDate.Visible = False
        txtEDate.Visible = False
        txtSDate.Visible = False

        lblSearchTitle.Visible = True

        lblBankName.Visible = True
        cboBankName.Visible = True

        LoadBankName()

        If x_VrInPoint = True Then
            Dgv_Cust.Columns(3).DefaultCellStyle.Format = "N2"
            Dgv_Cust.Columns(4).DefaultCellStyle.Format = "N2"
            Dgv_Cust.Columns(5).DefaultCellStyle.Format = "N2"
            Dgv_Cust.Columns(6).DefaultCellStyle.Format = "N2"
            Dgv_Cust.Columns(7).DefaultCellStyle.Format = "N2"
            Dgv_Cust.Columns(8).DefaultCellStyle.Format = "N2"

            Dgv_ByVr.Columns(5).DefaultCellStyle.Format = "N2"
            Dgv_ByVr.Columns(6).DefaultCellStyle.Format = "N2"
            Dgv_ByVr.Columns(7).DefaultCellStyle.Format = "N2"

            Dgv_ByVr.Columns(6).DefaultCellStyle.Format = "N2"
            Dgv_ByVr.Columns(7).DefaultCellStyle.Format = "N2"
            Dgv_ByVr.Columns(8).DefaultCellStyle.Format = "N2"
            Dgv_ByVr.Columns(9).DefaultCellStyle.Format = "N2"
        Else
            Dgv_Cust.Columns(3).DefaultCellStyle.Format = "N0"
            Dgv_Cust.Columns(4).DefaultCellStyle.Format = "N0"
            Dgv_Cust.Columns(5).DefaultCellStyle.Format = "N0"
            Dgv_Cust.Columns(6).DefaultCellStyle.Format = "N0"
            Dgv_Cust.Columns(7).DefaultCellStyle.Format = "N0"
            Dgv_Cust.Columns(8).DefaultCellStyle.Format = "N0"

            Dgv_ByVr.Columns(5).DefaultCellStyle.Format = "N0"
            Dgv_ByVr.Columns(6).DefaultCellStyle.Format = "N0"
            Dgv_ByVr.Columns(7).DefaultCellStyle.Format = "N0"

            Dgv_ByVr.Columns(6).DefaultCellStyle.Format = "N0"
            Dgv_ByVr.Columns(7).DefaultCellStyle.Format = "N0"
            Dgv_ByVr.Columns(8).DefaultCellStyle.Format = "N0"
            Dgv_ByVr.Columns(9).DefaultCellStyle.Format = "N0"
        End If

        lblCashC.Text = "ရငွေ (" & Std_Currency & ")"
        lblReaminC.Text = "ကျန်ငွေ (" & Std_Currency & ")"

        Dgv_Cust.Columns(4).HeaderText = "ရငွေ (" & Std_Currency & ")"
        Dgv_Cust.Columns(7).HeaderText = "ပေးငွေ (" & Std_Currency & ")"

        AddCombo()
        If is_Consigment = True Then
            'cboSearchType.Items.Add("Consigment ရောင်ပြီး စာရင်း")
            cboSearchType.Items.Add("Consigment")
            chkAllConsign.Visible = True
        Else
            chkAllConsign.Visible = False
        End If

    End Sub
    Public Sub AddCombo()
        cboSearchType.Items.Clear()
        cboSearchType.Items.Add("အကြွေးဆပ်")
        cboSearchType.Items.Add("စရံပေး ငွေ")
        cboSearchType.Items.Add("စိုက်ပေးငွေ")
        cboSearchType.Items.Add("အကြွေးဆပ် ဘောင်ချာလိုက်")
        cboSearchType.Items.Add("ပြင်ဆင်ရန်")
    End Sub
    Private Sub UCOthIn_Load(sender As Object, e As EventArgs) Handles Me.Load
        PictureBox3.BackgroundImage = img_entr
        PicrSDate.BackgroundImage = img_Cldr
        PicrEDate.BackgroundImage = img_Cldr

        lbl_YaAmt = Me.lblTotal
        lbl_TotalKs = Me.lblTotalKs
        lbl_SDate = Me.txtSDate
        lbl_EDate = Me.txtEDate
        Dgv_Cust = Me.DgvCust
        Dgv_ByVr = Me.DGVByVr

        Dgv_Consign = Me.DgvConsign
        DesignDGV(Dgv_Cust)
        DesignDGV(Dgv_ByVr)
        DesignDGV(Dgv_Consign)

        Dgv_Cust.Location = New Point(1, 65)
        Dgv_Cust.Width = 1091
        Dgv_Cust.Height = 462

        Dgv_ByVr.Location = New Point(1, 65)
        Dgv_ByVr.Width = 1091
        Dgv_ByVr.Height = 462

        Dgv_Consign.Location = New Point(1, 65)
        Dgv_Consign.Width = 1091
        Dgv_Consign.Height = 462

        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("CASH / BANK ပြောင်းရန်", Nothing, New EventHandler(AddressOf ChangeCashBank))
        MenuStrip1.Items.Add("ပေးငွေ ပြင်ရန်", Nothing, New EventHandler(AddressOf EditInAmt))
        MenuStrip1.Items.Add("ပေးငွေ ဖျက်ရန်", Nothing, New EventHandler(AddressOf DelInAmt))
        MenuStrip1.Hide()
        AddHandler Dgv_Cust.MouseClick, AddressOf DataGridView1_MouseClick

        MenuStrip2.Font = Ft11
        MenuStrip2.ForeColor = Color.White
        MenuStrip2.Items.Clear()
        MenuStrip2.Items.Add("ဘောင်ချာလိုက်ငွေချေရန်", Nothing, New EventHandler(AddressOf PaidByVr))
        MenuStrip2.Items.Add("ဘောင်ချာလိုက် ပေးငွေစာရင်းပြင်ရန်", Nothing, New EventHandler(AddressOf EditByVr))
        MenuStrip2.Hide()
        AddHandler Dgv_ByVr.MouseClick, AddressOf DataGridView2_MouseClick

        txtSDate.Text = LoginDate
        cboStation.DataSource = Store_Table
        cboStation.DisplayMember = "Store"
        cboStation.Text = LoginStore

        'FrmSupplierPaidByVr.cboStation.DataSource = Store_Table
        'FrmSupplierPaidByVr.cboStation.DisplayMember = "Store"
        'FrmSupplierPaidByVr.cboStation.Text = LoginStore

        PnlSupCust.Location = New Point(txtSCName.Location.X, txtSCName.Location.Y + 33)
        LoadBankName()

        AddHandler Dgv_Consign.CellContentClick, AddressOf Dgv_Refund_CellContentClick
    End Sub

    Private Sub Dgv_Refund_CellContentClick(sender As System.Object, e As DataGridViewCellEventArgs) ' Handles DataGridView1.CellContentClick
        Try
            Dim senderGrid = DirectCast(sender, DataGridView)
            If TypeOf senderGrid.Columns(e.ColumnIndex) Is DataGridViewCheckBoxColumn AndAlso
            e.RowIndex >= 0 Then
                Dim chk As Boolean = Dgv_Consign.CurrentRow.Cells(15).Value
                'Dim b_ As String = Dgv_Refund.CurrentRow.Cells(8).Value.ToString
                'Dim s_ As String = Dgv_Refund.CurrentRow.Cells(9).Value.ToString
                'Dim q_ As String = Dgv_Refund.CurrentRow.Cells(16).Value.ToString

                If e.ColumnIndex = 15 Then
                    If chk Then
                        Dgv_Consign.CurrentRow.Cells(15).Value = False
                        'Cal_Consign_Cash(False)
                    Else
                        Dgv_Consign.CurrentRow.Cells(15).Value = True
                        'Cal_Consign_Cash(True)
                    End If
                    Cal_Consign_Cash()
                    'If imei_ = "None" Then
                    '    MsgBox("IMEI ဖြင့် အဝယ်သွင်းထားခြင်းမရှိပါ။")
                    'Else
                    '    ImeiClick(b_, s_, q_)
                    'End If
                End If
            End If
        Catch ex As Exception
            MsgBox("error: " & ex.Message)
        End Try

    End Sub
    Private Sub Cal_Consign_Cash() 'ByVal isChk As Boolean)
        Try
            Dim cAmt As Double = 0
            For i As Integer = 0 To Dgv_Consign.Rows.Count - 2
                With Dgv_Consign.Rows(i)
                    Dim isChk As Boolean = Dgv_Consign.Rows(i).Cells(15).Value
                    If isChk Then
                        Dim a_ As Double = Dgv_Consign.Rows(i).Cells(9).Value
                        cAmt += a_
                    End If
                End With
            Next
            txtCash.Text = Tp(cAmt)
        Catch ex As Exception

        End Try
    End Sub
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
            Dim CAmt As Integer = ChangeNumber(Dgv_ByVr.CurrentRow.Cells(5).Value.ToString)
            Dim PAmt As Integer = ChangeNumber(Dgv_ByVr.CurrentRow.Cells(6).Value.ToString)
            Dim BAmt As Double = CAmt - PAmt
            If BAmt > 0 Then
                With FrmSupplierEditByVr
                    .txtTotal.Text = CAmt
                    .txtPaidAmt.Text = PAmt
                    .txtOrgPaidAmt.Text = PAmt
                    .txtVr.Text = Dgv_ByVr.CurrentRow.Cells(2).Value
                    .txtSDt.Text = Dgv_ByVr.CurrentRow.Cells(1).Value
                    .CAID.Text = CAID_

                    Dim da As SqlDataAdapter
                    Dim ds As New DataSet
                    Dim Qry As String = "Select Top(1) AID,SName,PhNo,Address from TblSProfile As S Where rKey = '" & RegKey & "' and AID = N'" & CAID_ & "'"
                    da = New SqlDataAdapter(Qry, conn)
                    da.Fill(ds, "E")
                    If ds.Tables("E").Rows().Count > 0 Then
                        ' .txtAddress.Text = ds.Tables("E").Rows(0).Item("Address").ToString
                        '   .txtPhNo.Text = ds.Tables("E").Rows(0).Item("PhNo").ToString
                        .txtCName.Text = ds.Tables("E").Rows(0).Item("SName").ToString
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
            MsgBox("message: " & ex.Message)
        End Try
    End Sub

    Private Sub PaidByVr()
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
            Dim cSign As String = Dgv_ByVr.CurrentRow.Cells(8).Value.ToString
            Dim CAmt As Integer = ChangeNumber(Dgv_ByVr.CurrentRow.Cells(5).Value.ToString)
            Dim PAmt As Integer = ChangeNumber(Dgv_ByVr.CurrentRow.Cells(6).Value.ToString)
            Dim BAmt As Double = CAmt - PAmt
            If BAmt > 0 Then
                With FrmSupplierPaidByVr
                    .isCurrency = False
                    If (cSign <> "Ks") Then
                        .isCurrency = True
                    End If
                    .txtCash.Text = "0"
                    .txtRAmt.Text = BAmt
                    .txtTotal.Text = CAmt
                    .txtPaidAmt.Text = PAmt
                    .txtSDt.Text = Dgv_ByVr.CurrentRow.Cells(1).Value
                    .txtRemark.Text = ""
                    '.cboStation.Text = Dgv_ByVr.CurrentRow.Cells(9).Value
                    .txtVr.Text = Dgv_ByVr.CurrentRow.Cells(2).Value
                    .txtCName.Text = Dgv_ByVr.CurrentRow.Cells(3).Value
                    Find_SupData(CAID_)
                    .txtAddress.Text = txtAddress.Text
                    .txtPh.Text = txtPhNo.Text
                    .CAID.Text = CAID_
                    .ShowDialog()
                End With
            Else
                MsgBox("Invalid Qty!")
            End If
        Catch ex As Exception
            MsgBox("message: " & ex.Message)
        End Try
    End Sub
    Private Sub Find_SupData(ByVal aid As Integer)
        txtPhNo.Text = ""
        txtAddress.Text = ""
        Try
            Dim ds As New DataSet
            ds = New DataSet()
            If SrvCloud = "c" Then
                Dim sLite As String = "Select  AID,SName,PhNo,Address From TblSProfile Where  AID = '" & aid & "'"
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter(sLite, con_off)
                da.Fill(ds, "A")
            Else
                Dim sLite As String = "Select Top(100) AID,SName,PhNo,Address From TblSProfile Where AID = '" & aid & "'"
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
    Private Sub ChangeCashBank()
        MenuStrip1.Hide()
        Try
            Dim aid As Integer = ChangeNumber(Dgv_Cust.CurrentRow.Cells(14).Value.ToString)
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
            Dim getStd As String = Dgv_Cust.CurrentRow.Cells(9).Value.ToString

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
                    "',N'Cash InAmount၊ " & InAmt & ", Bank InAmount၊ " & InAmt_b & "," & toChange & " သို့ပြောင်းခြင်း (or) Cash OutAmount၊ " & OutAmt & ", Bank OutAmount၊ " & OutAmt_b & "," & toChange & " သို့ပြောင်းခြင်း');"
                '," & VNo & ", " & CName & " သို့ပြောင်းခြင်း');" '& CName & " သို့ပြောင်းခြင်း' " & toChange & " သို့ပြောင်းခြင်း
                If M_ <> "" Then
                    If CreateTBL(M_) = True Then
                        If toChange = "CASH" Then
                            Dgv_Cust.CurrentRow.Cells(9).Value = "CASH"
                        Else
                            Dgv_Cust.CurrentRow.Cells(9).Value = BName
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

            'InAmt,OutAmt,OutAmt_b,InAmt_b
            Dim bName As String = ",CASE WHEN  (InAmt > 0 or OutAmt> 0) THEN N'CASH' ELSE bankName END as bankName"
            Dim SupName As String = "(Select Top(1) D1.SName from TblSProfile As D1 where D1.AID = S.SAID and rKey = '" & RegKey & "') As CName,"
            Dim Sq_ As String = "Select " & SupName & "ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,convert(varchar,IDate,103) as  IDate,VNo,InAmt,OutAmt,SAID,Abt,Remark," &
                "Store,AID,OutAmt_b,InAmt_b,InAmtC,OutAmtC,Type" & bName & " from TblBalance As S " & v1 & " and (Type = 'PRA' or Type = 'PTS' or Type = 'RTS' or Type = 'PFS') Order By AID"
            da = New SqlDataAdapter(Sq_, conn)
            da.Fill(ds, "E")
            With Dgv_Cust
                .Visible = True
                'Dgv_ByVr.Visible = False
                .DataSource = Nothing
                If ds.Tables("E").Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 17
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "VNo"
                    .Columns(3).DataPropertyName = "InAmt"
                    .Columns(4).DataPropertyName = "InAmtC"
                    .Columns(5).DataPropertyName = "InAmt_b"

                    .Columns(6).DataPropertyName = "OutAmt"
                    .Columns(7).DataPropertyName = "OutAmtC"
                    .Columns(8).DataPropertyName = "OutAmt_b"

                    .Columns(9).DataPropertyName = "bankName"
                    .Columns(10).DataPropertyName = "CName"
                    .Columns(11).DataPropertyName = "Store"
                    .Columns(12).DataPropertyName = "Abt"
                    .Columns(13).DataPropertyName = "Remark"
                    .Columns(14).DataPropertyName = "AID"
                    .Columns(15).DataPropertyName = "SAID"
                    .Columns(16).DataPropertyName = "Type"

                    Dim R As DataRow = ds.Tables("E").NewRow
                    Dim r1 As Double = ds.Tables("E").Compute("SUM(InAmt)", "")
                    Dim r2 As Double = ds.Tables("E").Compute("SUM(OutAmt)", "")
                    Dim r3 As Double = ds.Tables("E").Compute("SUM(InAmtC)", "")
                    Dim r4 As Double = ds.Tables("E").Compute("SUM(OutAmtC)", "")
                    '.Columns(12).Visible = False
                    Dim r5 As Double = ds.Tables("E").Compute("SUM(InAmt_b)", "")
                    Dim r6 As Double = ds.Tables("E").Compute("SUM(OutAmt_b)", "")
                    R("VNo") = "Total"
                    R("InAmt") = r1
                    R("OutAmt") = r2
                    R("InAmtC") = r3
                    R("OutAmtC") = r4

                    R("InAmt_b") = r5
                    R("OutAmt_b") = r6
                    ds.Tables("E").Rows.Add(R)
                    .DataSource = ds.Tables("E")
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    lbl_YaAmt.Text = Tp((r1 + r5) - (r2 + r6))
                    lblTotal.Text = Tp((r1 + r5) - (r2 + r6))
                    lbl_TotalKs.Text = "Ks"
                End If
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    Private Sub EditInAmt()
        MenuStrip1.Hide()
        Try
            Dim Chk_ As String = Dgv_Cust.CurrentRow.Cells(16).Value.ToString
            If Chk_ <> "PTS" Then
                MsgBox("Supplier သို့ ပေးချေထားငွေကိုသာ ပြင်လို့ရပါသည်")
                Exit Sub
            End If
            Dim AID As Integer = ChangeNumber(Dgv_Cust.CurrentRow.Cells(14).Value.ToString)
            Dim CAID As Integer = ChangeNumber(Dgv_Cust.CurrentRow.Cells(15).Value.ToString)
            If AID > 0 And CAID > 0 Then
                With FrmOutEditAmt
                    .Text = "ပြင်ရန်" ' Dgv_Cust.CurrentRow.Cells(2).Value.ToString
                    .AID.Text = AID
                    .CAID.Text = CAID
                    .txtSupplier.Text = Dgv_Cust.CurrentRow.Cells(9).Value.ToString
                    .txtRemark.Text = Dgv_Cust.CurrentRow.Cells(13).Value.ToString

                    .txtCash.Text = Dgv_Cust.CurrentRow.Cells(3).Value
                    .txtCashC.Text = Dgv_Cust.CurrentRow.Cells(4).Value
                    .txtCashBank.Text = Dgv_Cust.CurrentRow.Cells(5).Value

                    .txtOutAmt.Text = Dgv_Cust.CurrentRow.Cells(6).Value
                    .txtOutAmtC.Text = Dgv_Cust.CurrentRow.Cells(7).Value
                    .txtOutAmtBank.Text = Dgv_Cust.CurrentRow.Cells(8).Value

                    If Dgv_Cust.CurrentRow.Cells(3).Value > 0 Then
                        .txtCash.Enabled = True
                    Else
                        .txtCash.Enabled = False
                    End If
                    If Dgv_Cust.CurrentRow.Cells(4).Value > 0 Then
                        .txtCashC.Enabled = True
                    Else
                        .txtCashC.Enabled = False
                    End If
                    If Dgv_Cust.CurrentRow.Cells(5).Value > 0 Then
                        .txtCashBank.Enabled = True
                    Else
                        .txtCashBank.Enabled = False
                    End If
                    If Dgv_Cust.CurrentRow.Cells(6).Value > 0 Then
                        .txtOutAmt.Enabled = True
                    Else
                        .txtOutAmt.Enabled = False
                    End If
                    If Dgv_Cust.CurrentRow.Cells(7).Value > 0 Then
                        .txtOutAmtC.Enabled = True
                    Else
                        .txtOutAmtC.Enabled = False
                    End If
                    If Dgv_Cust.CurrentRow.Cells(8).Value > 0 Then
                        .txtOutAmtBank.Enabled = True
                    Else
                        .txtOutAmtBank.Enabled = False
                    End If
                    .ShowDialog()
                End With
            Else
                MsgBox("Invalid Qty or Supplier ID!")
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
    Private Sub DelInAmt()
        MenuStrip1.Hide()
        Try
            Dim Chk_ As String = Dgv_Cust.CurrentRow.Cells(16).Value.ToString
            If Chk_ <> "PTS" Then
                MsgBox("Supplier သို့ ပေးချေထားငွေကိုသာ ဖျက်လို့ရပါသည်")
                Exit Sub
            End If

            Dim AID As Integer = ChangeNumber(Dgv_Cust.CurrentRow.Cells(14).Value.ToString)
            '   Dim Amt As Double = ChangeNumber(Dgv_Cust.CurrentRow.Cells(3).Value.ToString)
            '   Dim AmtC As Double = ChangeNumber(Dgv_Cust.CurrentRow.Cells(4).Value.ToString)
            Dim STime As String = Now.TimeOfDay().ToString()
            If AID > 0 Then
                Dim d2 As Integer = MessageBox.Show("You want to Delete?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                If d2 = 6 Then
                    Dim M_ As String = "INSERT INTO TblLog (Action,Usr,rKey,Remark) values (N'Supplier သို့ ပေးငွေ ဖျက်ခြင်း" & "',N'" & RegAcNo & "','" & RegKey &
                    "',N'ကုန်သွင်းသူအမည် ၊ " & Dgv_Cust.CurrentRow.Cells(10).Value.ToString & "');"

                    If CreateTBL("Delete From TblBalance Where AID = '" & AID & "' and rKey = '" & RegKey & "';" & M_) = True Then
                        Dgv_Cust.Rows.Remove(Dgv_Cust.CurrentRow)
                        MsgBox("Delete Complete!")
                    End If
                End If
            End If
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles PictureBox3.Click
        Select Case cboSearchType.Text
            Case "အကြွေးဆပ်"
                CashLone(False, "PTS", True)'"PTS","RTS","PFS"
            Case "စရံပေး ငွေ"
                CashLone(False, "RTS", True)
            Case "စိုက်ပေးငွေ"
                CashLone(False, "PFS", False)
            Case "အကြွေးဆပ် ဘောင်ချာလိုက်"
                FindByVrCash()
            Case "ပြင်ဆင်ရန်"
                FindByEditCash()
            Case "Consigment"
                Dim a_ As Double = ChangeNumber(txtCash.Text)
                If is_Consigment Then
                    If AID.Text <> "" Then
                        If a_ > 0 Then
                            CashLone(True, "PTS", False)
                        Else
                            FindConsign()
                            'MsgBox("Consigment အတွက် ပေးချေရန် ငွေ မရှိပါ။")
                        End If
                    Else
                        MsgBox("Find Consigment Supplier!")
                    End If
                End If
        End Select
    End Sub
    Public Sub FindConsign()
        If AID.Text = "" Then
            MsgBox("Select supplier!")
            Exit Sub
        End If
        txtCash.Text = "0"
        PnlSupCust.Visible = False
        Try
            Dim sb As String = ""
            If chkAllConsign.Checked Then
                sb = " and ConQty <> ConPaidQty"
            End If
            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            Dim b_ As String = "ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,convert(varchar,IDate,103) as  IDate,VNo,Barcode,StockName," &
            "Qty,Price,(Qty * Price) as Total,(ConPaidQty * Price) as pAmt,((ConQty - ConPaidQty) * Price) as rAmt,ConQty,ConPaidQty,Store,AID,SID,0 as std"
            Dim qy As String = "Select " & b_ & " From TblPurchase Where rKey = '" & RegKey & "' and SID = '" & AID.Text & "' and isConsig = '1' and isFOC = '0'" & sb
            da = New SqlDataAdapter(qy, conn)
            da.Fill(ds, "E")
            With Dgv_Consign
                .Visible = True
                'Dgv_ByVr.Visible = False
                .DataSource = Nothing
                If ds.Tables("E").Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 16
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "VNo"
                    .Columns(3).DataPropertyName = "Barcode"
                    .Columns(4).DataPropertyName = "StockName"
                    .Columns(5).DataPropertyName = "Qty"
                    .Columns(6).DataPropertyName = "Price"
                    .Columns(7).DataPropertyName = "Total"
                    .Columns(8).DataPropertyName = "pAmt"
                    .Columns(9).DataPropertyName = "rAmt"
                    .Columns(10).DataPropertyName = "ConQty"
                    .Columns(11).DataPropertyName = "ConPaidQty"
                    .Columns(12).DataPropertyName = "Store"
                    .Columns(13).DataPropertyName = "AID"
                    .Columns(14).DataPropertyName = "SID"
                    .Columns(15).DataPropertyName = "std"
                    Dim R As DataRow = ds.Tables("E").NewRow
                    Dim r1 As Double = ds.Tables("E").Compute("SUM(Total)", "")
                    Dim r2 As Double = ds.Tables("E").Compute("SUM(pAmt)", "")
                    Dim r3 As Double = ds.Tables("E").Compute("SUM(rAmt)", "")

                    R("VNo") = "Total"
                    R("Total") = r1
                    R("pAmt") = r2
                    R("rAmt") = r3

                    ds.Tables("E").Rows.Add(R)
                    .DataSource = ds.Tables("E")
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    lbl_YaAmt.Text = Tp(r3)
                    lblTotal.Text = Tp(r3)
                    lbl_TotalKs.Text = "Ks"
                    MsgBox("Search data complete!")
                End If
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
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
            Dim sq_l As String = " and S.SID = (Select Top(1) AID From TblSProfile Where SName = N'" & txtSCName.Text & "' and rKey = '" & RegKey & "')"
            '(SELECT TOP 1 AID FROM SupplierInfo)
            'Dim sq_l As String = " and S.SID = (SELECT TOP 1 AID FROM SupplierInfo)"
            ReportSell_2(qy & " and S.IDate BETWEEN '" & dte1 & "' AND '" & dte2 & "'" & sq_l) ', txtSCName.Text, 0)
        Else
            MsgBox("Select Supplier Name!")
            Exit Sub
        End If
    End Sub
    Public Sub ReportSell_2(ByVal dt_f As String) ', ByVal sName As String, ByVal sid As Integer)
        Try
            Dim dt As DataTable
            '           TblPurchase AID, IDate, VNo, Barcode, StockName, Catg, Qty, Price, Store, SID, rKey, Remark, AVrID, UName, FPrice, CuryRate, ExpDate, rRemark, bankName, SubCatg, BrdnName, isReturn, 
            'isCreditPurchase, Staff, Counter, Cashier, Device, isConsig, ITime, RQty, RDate
            'From TblPurchase

            Dim CSign As String = "'' as CSign,"
            Dim Price_ As String = "S.Price"
            If Std_Currency <> "" Then
                CSign = "CASE WHEN MAX(S.FPrice) > 0 THEN N'" & Std_Currency & "' ELSE 'Ks' END as CSign,"
                Price_ = "(CASE WHEN  S.FPrice > 0 THEN S.FPrice ELSE S.Price END)"
            End If

            Dim A1 As String = "(Select Top(1) D.IDate from TblPurchase As D where D.VNo = S.VNo and D.SID = S.SID) As IDate,"
            Dim A2 As String = "(Select Top(1) D.Store from TblPurchase As D where D.VNo = S.VNo and D.SID = S.SID) As Store,"
            Dim A3 As String = "(Select Top(1) D.SName from TblSProfile As D where D.AID = S.SID and rKey = '" & RegKey & "') As CName,"
            Dim sq As String = "Select " + A1 + A2 + A3 + CSign & "ROW_NUMBER() OVER(ORDER BY S.VNo ASC) AS Row,VNo,SID,Sum(Qty) As Qty,ROUND(SUM((Qty *  " & Price_ & ")),2) as Total,"
            sq = sq + "SUM(VrPaid) as paidAmt,ROUND(SUM((Qty * " & Price_ & ")) -SUM(VrPaid),2)  as BlcAmt from TblPurchase As S " +
                dt_f + " and Qty <> 0 and isCreditPurchase = 1 Group By VNo,SID Order by Max(AID) ASC"

            'Dim s_ As String = "SName = N'" & sName & "'"
            'If sid > 0 Then s_ = "AID = '" & sid & "'"
            'Dim q_ As String = "WITH SupplierInfo AS (SELECT AID FROM TblSProfile WHERE " & s_ & " AND rKey = '" & RegKey & "')," &
            '    "PurchaseData AS (SELECT  S.VNo,S.SID,MAX(S.IDate) AS IDate,MAX(S.Store) AS Store,SUM(S.Qty) AS Qty,SUM(S.VrPaid) AS paidAmt," &
            '    "ROUND(SUM(S.Qty * " & Price_ & "), 2) AS Total," &
            '    "ROUND(SUM(S.Qty * " & Price_ & ") - SUM(S.VrPaid), 2) AS BlcAmt," & CSign & 'CASE WHEN MAX(S.FPrice) > 0 THEN N'EUB' ELSE 'Ks' END AS CSign
            '" From TblPurchase AS S " & dt_f & ") SELECT  ROW_NUMBER() OVER (ORDER BY VNo ASC) AS Row,P.IDate," &
            '"P.Store,SProf.SName AS CName,P.CSign,P.VNo,P.SID,P.Qty,P.Total,P.paidAmt,P.BlcAmt FROM PurchaseData AS P LEFT JOIN TblSProfile AS SProf ON" &
            '" SProf.AID = P.SID AND SProf.rKey = ''  ORDER BY VNo ASC;"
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
                    .ColumnCount = 11
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "VNo"
                    .Columns(3).DataPropertyName = "CName"
                    .Columns(4).DataPropertyName = "Qty"
                    .Columns(5).DataPropertyName = "Total"
                    .Columns(6).DataPropertyName = "paidAmt"
                    .Columns(7).DataPropertyName = "BlcAmt"
                    .Columns(8).DataPropertyName = "CSign"
                    .Columns(9).DataPropertyName = "Store"
                    .Columns(10).DataPropertyName = "SID"

                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(Qty)", "")
                    Dim r2 As Double = dt.Compute("SUM(Total)", "")
                    'Dim r3 As Double = dt.Compute("SUM(TotalF)", "")
                    Dim r4 As Double = dt.Compute("SUM(paidAmt)", "")
                    Dim r5 As Double = dt.Compute("SUM(BlcAmt)", "")
                    R("VNo") = "Total"
                    R("Qty") = r1
                    R("Total") = r2
                    'R("TotalF") = r3
                    R("paidAmt") = r4
                    R("BlcAmt") = r5

                    dt.Rows.Add(R)
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    lbl_YaAmt.Text = Tp(CStr(r2))
                    lblTotal.Text = Tp(CStr(r2))
                    If Std_Currency <> "" Then
                        lbl_TotalKs.Text = ""
                        .Columns(8).Visible = True
                    Else
                        .Columns(8).Visible = False
                        lbl_TotalKs.Text = "Ks"
                    End If
                End If
            End With
            Me.Cursor = Cursors.Arrow
            PnlSupCust.Visible = False
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Me.Cursor = Cursors.Arrow
        End Try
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
        'If cboSearchTitle.Text <> "" Then Sq2 = Sq2 & " and VNo = N'" & cboSearchTitle.Text & "'"
        FindInAmtRcd(Sq2 & " and S.IDate BETWEEN '" & dte1 & "' AND '" & dte2 & "' and S.SAID > 0 ")
    End Sub
    'Private Sub FindByVrCash()
    '    If AID.Text = "" Then
    '        MsgBox("Find Customer First!")
    '        Exit Sub
    '    End If
    '    Dim dte1 As String = txtSDate.Text
    '    Dim dte2 As String = txtEDate.Text
    '    If dte1 = "Start Date" Then
    '        MsgBox("Select Start Date!")
    '        Exit Sub
    '    End If
    '    If dte2 = "End Date" Then
    '        MsgBox("Select End Date!")
    '        Exit Sub
    '    End If

    '    If txtSCName.Text <> "" Then
    '        Dim qy As String = " Where S.rKey = '" & RegKey & "'"
    '        If cboStation.Text <> "" Then
    '            qy = qy & " and S.Store = N'" & cboStation.Text & "'"
    '        End If
    '        Dim sq_l As String = " and S.CID = (Select Top(1) AID From TblSProfile Where SName = N'" & txtSCName.Text & "' and rKey = '" & RegKey & "')"
    '        ReportSell_2(qy & " and S.IDate BETWEEN '" & dte1 & "' AND '" & dte2 & "'" & sq_l)
    '    Else
    '        MsgBox("Select Customer Name!")
    '        Exit Sub
    '    End If

    'End Sub
    Private Function PaidToPurchase() As String
        Dim rtn As String = ""
        Try
            'Dim b_ As String = "ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,convert(varchar,IDate,103) as  IDate,VNo,Barcode,StockName," &
            '"Qty,Price,(Qty * Price) as Total,(ConPaidQty * Price) as pAmt,((ConQty - ConPaidQty)) * Price as rAmt,ConQty,ConPaidQty,Store,AID,SID,0 as std"
            'Dim qy As String = "Select " & b_ & " From TblPurchase Where rKey = '" & RegKey & "' and SID = '" & AID.Text & "' and isConsig = '1'" & sb

            For i As Integer = 0 To Dgv_Consign.Rows.Count - 2
                With Dgv_Consign.Rows(i)
                    Dim isChk As Boolean = Dgv_Consign.Rows(i).Cells(15).Value
                    Dim amt As Double = Dgv_Consign.Rows(i).Cells(9).Value
                    If isChk And amt > 0 Then
                        rtn = rtn & "Update TblPurchase Set ConPaidQty = ConQty Where AID = '" & Dgv_Consign.Rows(i).Cells(13).Value & "' and rKey = '" & RegKey & "';"
                    End If
                End With
            Next
        Catch ex As Exception
            MsgBox("message: " & ex.Message)
        End Try
        Return rtn
    End Function
    Private Sub CashLone(ByVal isCong As Boolean, ByVal key_ As String, ByVal isIn As Boolean)
        Dim Rmk As String = UnUsedRemove(txtRemark.Text)
        Dim bankName As String = cboBankName.Text

        If bankName = "" Then
            MsgBox("Select CASH / BANK !")
            Exit Sub
        End If

        Dim CName As String = ""
        Dim Amt As Double = ChangeNumber(txtCash.Text)
        Dim AmtC As Double = ChangeNumber(txtCashC.Text)
        Dim Disc As Double = 0
        Dim DiscC As Double = 0

        Dim OutAmt As Double = ChangeNumber(txtCash.Text)
        If ((Amt) = 0 And (AmtC) = 0) Then
            MsgBox("Set the Cash Amount!")
            Exit Sub
        End If

        Dim Abt As String = ""
        CName = txtSCName.Text.Trim

        If AID.Text = "" Or AID.Text = "0" Then
            MsgBox("ကုန်သွင်းသူအမည် ရွေးချယ်ပါ!")
            Exit Sub
        End If

        Abt = "ကုန်သွင်းသူသို့ ပေးငွေ"
        Dim M_ As String = ""
        Dim aid_ As Integer = ChangeNumber(AID.Text)
        Dim STime As String = Now.TimeOfDay().ToString()
        Dim VNo As String = cboSearchType.Text

        Dim q_clm As String = ""
        Dim q_data As String = ""
        If isCong Then
            M_ = M_ & PaidToPurchase()
            If Amt = 0 Then
                MsgBox("Set the Cash Amount!")
                Exit Sub
            End If
            If bankName <> "CASH" Then
                q_clm = "OutAmt_b"
                q_data = Amt
            Else
                q_clm = "OutAmt"
                q_data = Amt
            End If
            Abt = "ကုန်သွင်းသူသို့ ပေးငွေ by Consigment"
        Else
            '##############
            If isIn Then
                If Amt = 0 Then
                    MsgBox("Set the Cash Amount!")
                    Exit Sub
                End If
                If bankName <> "CASH" Then
                    q_clm = "OutAmt_b"
                    q_data = Amt
                Else
                    q_clm = "OutAmt"
                    q_data = Amt
                End If
            Else
                If OutAmt = 0 Then
                    MsgBox("Set the Amount!")
                    Exit Sub
                End If
                If bankName <> "CASH" Then
                    q_clm = "InAmt_b"
                    q_data = OutAmt
                Else
                    q_clm = "InAmt"
                    q_data = OutAmt
                End If
            End If

        End If

        M_ = M_ & "INSERT INTO TblBalance (VNo," & q_clm & ",DisAmt,SAID,Abt,Remark,Store,rKey,sTime,bankName,OutAmtC,CashAccount,Type) values (" &
             "N'" & VNo & "','" & q_data & "','" & Disc & "','" & aid_ & "',N'" & Abt & "',N'" & Rmk & "',N'" & LoginStore & "','" & RegKey & "','" & STime & "',N'" &
            bankName & "','" & AmtC & "',N'" & LoginCashAccount & "','" & key_ & "');" 'PTS

        M_ = M_ & "INSERT INTO TblLog (Action,Usr,rKey,Remark) values (N'" & Abt & "',N'" & RegAcNo & "','" & RegKey &
                    "',N'ကုန်သွင်းသူ ၊ " & txtSCName.Text & ", မှတ်ချက်၊ " & Rmk & "');"

        If CreateTBL(M_) = True Then
            If chkPrint.Checked = True Then
                Find_SupData(aid_)
                Print()
            End If
            If isCong Then
                Dgv_Consign.DataSource = Nothing
            Else
                Dim Sq As String = " Where S.rKey = '" & RegKey & "' and S.Store = N'" & LoginStore & "' and S.SAID = '" & aid_ & "'"
                FindInAmtRcd(Sq & " and S.IDate = '" & LoginDate & "'")
            End If
            MsgBox("Save Complete!")
            txtClrs()
            txtSCName.Text = ""
        Else
            MsgBox("Fail!")
        End If
    End Sub
    Private Sub AddToVrDGV()
        Dim Amt As Double = ChangeNumber(txtCash.Text)
        Dim AmtC As Double = ChangeNumber(txtCashC.Text)
        Dim s_ As String = ""
        If AmtC > 0 Then
            Amt = AmtC
            s_ = Std_Currency
        End If
        Prt_Vr_DGV_2.Rows.Clear()
        'For j = 0 To SDgv.RowCount - 1
        '    With SDgv.Rows(j)
        Prt_Vr_DGV_2.Rows.Add()
        Prt_Vr_DGV_2.Rows(0).Cells(0).Value = "1" ' .Cells(0).Value
        Prt_Vr_DGV_2.Rows(0).Cells(1).Value = "Supplier သို့ အကြွေးဆပ်" '.Cells(2).Value
        Prt_Vr_DGV_2.Rows(0).Cells(2).Value = "" '.Cells(3).Value
        Prt_Vr_DGV_2.Rows(0).Cells(3).Value = s_ ' Tpc(.Cells(6).Value)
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

        Dim Amt As Double = ChangeNumber(txtCash.Text)
        Dim AmtC As Double = ChangeNumber(txtCashC.Text)
        Dim rAmt As Double = ChangeNumber(txtRemain.Text)

        Dim NowRem As Double = rAmt - Amt
        Dim s_ As String = ""
        If AmtC > 0 Then
            Amt = AmtC

            rAmt = ChangeNumber(txtRemainC.Text)
            NowRem = rAmt - AmtC
            s_ = Std_Currency
        End If

        Dim Lbl_P() As String
        ReDim Lbl_P(9)
        Lbl_P(0) = "ယခင်ကျန်ငွေ" 'lblTotal.Text
        Lbl_P(1) = "Type" 'lblPaidAmt.Text
        Lbl_P(2) = ""
        Lbl_P(3) = ""
        Lbl_P(4) = "ပေးငွေ " & s_ 'lblRAmt.Text
        Lbl_P(5) = "ယခုကျန်ငွေ" 'lblCash.Text
        Lbl_P(6) = ""
        Lbl_P(7) = ""
        Lbl_P(8) = ""
        Lbl_P(9) = ""

        'Dim RAmt As Double = ChangeNumber(txtRAmt.Text)
        'Dim tAmt As Double = ChangeNumber(txtTotal.Text)
        'Dim pAmt As Double = ChangeNumber(txtPaidAmt.Text)
        Dim Lbl_Dta() As String
        ReDim Lbl_Dta(9)
        Lbl_Dta(0) = Tpc(rAmt)
        Lbl_Dta(1) = cboBankName.Text 'Tpc(pAmt)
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
        V_lbl(3) = "Supplier သို့ အကြွေးဆပ်"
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
    End Sub
    Public Sub txtClrs()
        txtCash.Text = ""
        txtCashC.Text = ""
        txtRemark.Text = ""
        txtDis.Text = ""
        AID.Text = ""
        txtRemain.Text = ""
        txtRemainC.Text = ""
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
            Dim c_ As String = " and isConsign = '0'"
            If cboSearchType.Text = "Consigment" Then c_ = " and isConsign = '1'"
            DataGridView2.Rows.Clear()
            Dim ds As New DataSet
            ds = New DataSet()
            If SrvCloud = "c" Then
                Dim sLite As String = "Select  AID,SName,PhNo,Address From TblSProfile Where UPPER(SName) like UPPER('%" & v1 & "%')" & c_ & "  order by SName LIMIT 100"
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter(sLite, con_off)
                da.Fill(ds, "A")
            Else 'AID,SName,PhNo,Address From TblSProfile
                Dim sLite As String = "Select Top(100) AID,SName,PhNo,Address From TblSProfile Where SName like '%" & v1 & "%' " & c_ & " order by SName"
                Dim da As SqlDataAdapter
                da = New SqlDataAdapter(sLite, conn)
                da.Fill(ds, "A")
            End If
            If ds.Tables("A").Rows().Count > 0 Then
                For j As Integer = 0 To ds.Tables("A").Rows().Count - 1
                    DataGridView2.Rows.Add()
                    With ds.Tables("A").Rows(j)
                        DataGridView2.Rows(j).Cells(0).Value = .Item("SName").ToString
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
        Dim ds As New DataSet
        Dim da As SqlDataAdapter
        Dim subQry As String = "(ISNULL(S.OAmt, 0) +    ISNULL((Select Sum((D.Price * D.Qty) - (D.Price * D.RQty))  from TblPurchase As D  where D.SID = S.AID and rKey = '" & RegKey & "'), 0) -
ISNULL((Select Sum(ISNULL(OutAmt,0) + ISNULL(DisAmt,0) + ISNULL(OutAmt_b,0))   from TblBalance As D1 where D1.SAID = S.AID and rKey = '" & RegKey & "' and Type = 'PTS'), 0 )) As Amt," &
 "(ISNULL((Select Sum((D.FPrice * D.Qty) - (D.FPrice * D.RQty))  from TblPurchase As D  where D.SID = S.AID and rKey = '" & RegKey & "'), 0) -
ISNULL((Select Sum(ISNULL(OutAmtC,0) + ISNULL(DisAmtC,0))   from TblBalance As D1 where D1.SAID = S.AID and rKey = '" & RegKey & "' and Type = 'PTS'), 0 )) As FrAmt"

        Dim newQry As String = "Select Top(1)  S.AID, S.SName,S.PhNo,S.Address," & subQry & " from TblSProfile As S Where rKey = '" & RegKey & "' and SName = N'" & txtSCName.Text & "'"
        da = New SqlDataAdapter(newQry, conn)
        da.Fill(ds, "E")
        If ds.Tables("E").Rows.Count > 0 Then

            AID.Text = ds.Tables("E").Rows(0).Item("AID").ToString
            Dim Amt As Double = ds.Tables("E").Rows(0).Item("Amt")
            txtRemain.Text = Tp(CStr(Amt))
            If Std_Currency <> "" Then
                Dim AmtC As Double = ds.Tables("E").Rows(0).Item("FrAmt")
                txtRemainC.Text = Tp(CStr(AmtC))
            End If
        Else
            txtClrs()
        End If
    End Sub

    Private Sub cboSearchType_DropDownClosed(sender As Object, e As EventArgs) Handles cboSearchType.DropDownClosed
        txtClrs()
        Select Case cboSearchType.Text

            Case "အကြွေးဆပ်", "စရံပေး ငွေ"
                Dgv_Consign.Visible = False
                txtSCName.Visible = True
                lblName.Visible = True
                txtCash.Visible = True
                txtCash.Enabled = True
                lblCash.Visible = True
                txtRemark.Visible = True
                lblRemark.Visible = True

                txtCashC.Visible = True
                txtCashC.Enabled = True
                lblCashC.Visible = True

                txtRemain.Visible = True
                lblReamin.Visible = True

                txtRemainC.Visible = True
                lblReaminC.Visible = True

                PicrSDate.Visible = False
                PicrEDate.Visible = False
                txtSDate.Visible = False
                txtEDate.Visible = False

                lblSearchTitle.Visible = True

                lblBankName.Visible = True
                cboBankName.Visible = True

                'If cboSearchType.Text = "ရရန်အကြွေးစာရင်းသွင်း" Or cboSearchType.Text = "ပေးရန်ရှိ (ပေး)" Then
                lblCash.Text = "ပေးငွေ"
                lblCashC.Text = "ပေးငွေ (" & Std_Currency & ")"

                txtRemainC.Visible = True
                lblReaminC.Visible = True

            Case "စိုက်ပေးငွေ"
                Dgv_Consign.Visible = False
                txtSCName.Visible = True
                lblName.Visible = True
                txtCash.Visible = True
                txtCash.Enabled = True
                lblCash.Visible = True
                txtRemark.Visible = True
                lblRemark.Visible = True

                txtCashC.Visible = True
                txtCashC.Enabled = False
                lblCashC.Visible = True

                txtRemain.Visible = True
                lblReamin.Visible = True

                txtRemainC.Visible = True
                lblReaminC.Visible = True

                PicrSDate.Visible = False
                PicrEDate.Visible = False
                txtSDate.Visible = False
                txtEDate.Visible = False

                lblSearchTitle.Visible = True

                lblBankName.Visible = True
                cboBankName.Visible = True

                'If cboSearchType.Text = "ရရန်အကြွေးစာရင်းသွင်း" Or cboSearchType.Text = "ပေးရန်ရှိ (ပေး)" Then
                lblCash.Text = "စိုက်ငွေ"
                lblCashC.Text = "စိုက်ငွေ (" & Std_Currency & ")"

                txtRemainC.Visible = True
                lblReaminC.Visible = True


            Case "အကြွေးဆပ် ဘောင်ချာလိုက်"
                Dgv_Consign.Visible = False
                lblCash.Text = "ရငွေ"
                lblCashC.Text = "ရငွေ (" & Std_Currency & ")"
                txtSCName.Visible = True
                lblName.Visible = True
                txtCash.Visible = False
                lblCash.Visible = False
                txtRemark.Visible = False
                lblRemark.Visible = False

                txtRemain.Visible = False
                lblReamin.Visible = False

                txtCashC.Visible = False
                lblCashC.Visible = False

                PicrSDate.Visible = True
                PicrEDate.Visible = True
                txtSDate.Visible = True
                txtEDate.Visible = True

                lblSearchTitle.Visible = False
                'cboSearchTitle.Visible = False

                lblBankName.Visible = False
                cboBankName.Visible = False

                txtRemainC.Visible = False
                lblReaminC.Visible = False

            Case "ပြင်ဆင်ရန်"
                Dgv_Consign.Visible = False
                txtSCName.Visible = False
                lblName.Visible = False
                txtCash.Visible = False
                lblCash.Visible = False
                txtRemark.Visible = False
                lblRemark.Visible = False
                txtRemain.Visible = False
                lblReamin.Visible = False

                txtRemainC.Visible = False
                lblReaminC.Visible = False

                txtCashC.Visible = False
                lblCashC.Visible = False

                PicrSDate.Visible = True
                PicrEDate.Visible = True
                txtSDate.Visible = True
                txtEDate.Visible = True
                lblSearchTitle.Visible = False
                lblBankName.Visible = False
                cboBankName.Visible = False
                txtRemainC.Visible = False
                lblReaminC.Visible = False

            Case "Consigment"
                Dgv_Consign.Visible = True
                Dgv_Cust.Visible = False
                txtSCName.Visible = True
                lblName.Visible = True
                txtCash.Enabled = False
                txtCash.Visible = True
                lblCash.Visible = True
                txtRemark.Visible = True
                lblRemark.Visible = True

                txtCashC.Enabled = False
                txtCashC.Visible = True
                lblCashC.Visible = True

                txtRemain.Visible = True
                lblReamin.Visible = True

                txtRemainC.Visible = True
                lblReaminC.Visible = True

                PicrSDate.Visible = False
                PicrEDate.Visible = False
                txtSDate.Visible = False
                txtEDate.Visible = False

                lblSearchTitle.Visible = True

                lblBankName.Visible = True
                cboBankName.Visible = True

                'If cboSearchType.Text = "ရရန်အကြွေးစာရင်းသွင်း" Or cboSearchType.Text = "ပေးရန်ရှိ (ပေး)" Then
                lblCash.Text = "ပေးငွေ"
                lblCashC.Text = "ပေးငွေ (" & Std_Currency & ")"

                txtRemainC.Visible = True
                lblReaminC.Visible = True
        End Select
    End Sub

End Class
