Imports System.Data.SqlClient
Imports System.Data.SQLite

Public Class UCOthIn
    Public Shared U As UCOthIn
    Public Shared Dgv_Cust As DataGridView
    Public Shared DoSle As String
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub LoadIni()
        lblPayAmt.Text = "0"
        lblYaAmt.Text = "0"

        Dim Sq As String = " Where rKey = '" & RegKey & "' and Store = N'" & LoginStore & "'"
        ReportSellByDate(Sq & " and S.IDate = '" & txtSDate.Text & "'  and InAmt > 0")

        cboName.Text = ""

        cboName.DataSource = Cust_Table
        cboName.DisplayMember = "CName"
    End Sub
    Private Sub UCOthIn_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dgv_Cust = Me.DgvCust

        Dgv_Cust.DefaultCellStyle.Font = Ft9b
        Dgv_Cust.ColumnHeadersDefaultCellStyle.Font = Ft9b


        Dgv_Cust.Location = New Point(1, 168)
        Dgv_Cust.Width = 1091
        Dgv_Cust.Height = 443

        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("ဝင်ငွေ ပြင်ရန်", Nothing, New EventHandler(AddressOf EditInAmt))
        MenuStrip1.Items.Add("ဝင်ငွေ ဖျက်ရန်", Nothing, New EventHandler(AddressOf DelInAmt))
        MenuStrip1.Hide()

        AddHandler Dgv_Cust.MouseClick, AddressOf DataGridView1_MouseClick
    End Sub
    Public Sub IniClr()
        btnCust.BackColor = Color.White
        btnCust.ForeColor = Color.Black

        btnIn.BackColor = Color.White
        btnIn.ForeColor = Color.Black
    End Sub

    Public Sub ReportSellByDate(ByVal v1 As String)
        Try
            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            Dim SupName As String = "ISNULL((Select Top(1) D1.CName from TblCProfile As D1 where D1.AID = S.CAID and rKey = '" & RegKey & "'),'') As CName,"
            'TblBalance AID, IDate, VNo, InAmt, OutAmt, InAmtC, OutAmtC, DisAmt, DisAmtC, SAID, CAID, Abt, Remark, CrAID, CrRate, rKey
            Dim Sq_ As String = "Select " & SupName & "ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,IDate,VNo,InAmt,DisAmt,CAID,Abt,Remark,Store,AID,Edit_Std from TblBalance As S " & v1 & " Order By AID"
            da = New SqlDataAdapter(Sq_, conn)
            da.Fill(ds, "E")
            With Dgv_Cust
                .DataSource = Nothing
                If ds.Tables("E").Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 12
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "VNo"
                    .Columns(3).DataPropertyName = "InAmt"
                    .Columns(4).DataPropertyName = "DisAmt"
                    .Columns(5).DataPropertyName = "CName"
                    .Columns(6).DataPropertyName = "Store"
                    .Columns(7).DataPropertyName = "Abt"
                    .Columns(8).DataPropertyName = "Remark"
                    .Columns(9).DataPropertyName = "AID"
                    .Columns(10).DataPropertyName = "CAID"
                    .Columns(11).DataPropertyName = "Edit_Std"

                    Dim R As DataRow = ds.Tables("E").NewRow
                    Dim r1 As Double = ds.Tables("E").Compute("SUM(InAmt)", "")
                    Dim r2 As Double = ds.Tables("E").Compute("SUM(DisAmt)", "")

                    R("VNo") = "Total"
                    R("InAmt") = r1
                    R("DisAmt") = r2
                    ds.Tables("E").Rows.Add(R)
                    .DataSource = ds.Tables("E")

                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft9b
                    'UCRptExcelPrint.U.txtRptType.Text = "UCInAmt"
                End If
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub MenuStrip1_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip1.MouseLeave
        MenuStrip1.Hide()
    End Sub
    Private Sub MenuStrip1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip1.Paint
        Form_Gradient(Me.MenuStrip1, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub DataGridView1_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) 'Handles Dgv_Cust.MouseClick
        Try

            If Dgv_Cust.Rows.Count > 1 Then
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
                        MenuStrip1.Location = New Point(e.X, e.Y + 130)
                        MenuStrip1.Show()
                    End If
                End If
            End If
            '     End If
        Catch ex As Exception
            MsgBox("Invalid Edit!")
        End Try
    End Sub
    Private Sub EditInAmt()
        MenuStrip1.Hide()
        Try
            Dim Chk_ As Integer = ChangeNumber(Dgv_Cust.CurrentRow.Cells(11).Value.ToString)
            If Chk_ = 1 Then
                MsgBox("ဝယ်နှင့် အရောင်းမှ ဝင်ငွေ ထွက်ငွေများကိုပြင်မရပါ။")
                Exit Sub
            End If
            Dim Qty As Integer = ChangeNumber(Dgv_Cust.CurrentRow.Cells(9).Value.ToString)
            If Qty > 0 Then
                With FrmInEditAmt
                    .txtCash.Text = Dgv_Cust.CurrentRow.Cells(3).Value
                    Dim DAmt As Double = Dgv_Cust.CurrentRow.Cells(4).Value
                    If DAmt <> 0 Then
                        .txtDisc.Enabled = True
                    Else
                        .txtDisc.Enabled = False
                    End If
                    .txtDate.Text = Dgv_Cust.CurrentRow.Cells(1).Value
                    .txtDisc.Text = Dgv_Cust.CurrentRow.Cells(4).Value
                    .txtRemark.Text = Dgv_Cust.CurrentRow.Cells(8).Value
                    .cboStation.Text = Dgv_Cust.CurrentRow.Cells(6).Value
                    .CboAbt.Text = Dgv_Cust.CurrentRow.Cells(7).Value

                    .AID.Text = Qty
                    Dim CAID_ As Integer = ChangeNumber(Dgv_Cust.CurrentRow.Cells(10).Value.ToString)
                    If CAID_ > 0 Then
                        .CAID.Text = CAID_
                        Dim da As SqlDataAdapter
                        Dim ds As New DataSet
                        'Dim Q1 As String = "((ISNULL((Select  Sum(D.Price * D.Qty) As Amt from TblSale As D where D.CID = S.AID Group By D.CID),0) + S.OAmt) "
                        'Q1 = Q1 & " - ISNULL((Select Sum(InAmt) from TblBalance As D1 where D1.CAID = S.AID Group By D1.CAID),0)) As Amt"
                        Dim Qry As String = "Select Top(1) AID,CName,PhNo,Address from TblCProfile As S Where rKey = '" & RegKey & "' and AID = N'" & CAID_ & "'"
                        da = New SqlDataAdapter(Qry, conn)
                        da.Fill(ds, "E")
                        If ds.Tables("E").Rows().Count > 0 Then
                            .txtAddress.Text = ds.Tables("E").Rows(0).Item("Address").ToString
                            .txtPhNo.Text = ds.Tables("E").Rows(0).Item("PhNo").ToString
                            .txtCName.Text = ds.Tables("E").Rows(0).Item("CName").ToString
                            'Dim Amt As Double = ds.Tables("E").Rows(0).Item("Amt")
                            'If Amt > 0 Then
                            '    .txtYaAmt.Text = Amt
                            '    .txtPayAmt.Text = "0"
                            'Else
                            '    .txtYaAmt.Text = "0"
                            '    .txtPayAmt.Text = -1 * Amt
                            'End If
                        Else
                            .CAID.Text = ""
                            .txtCName.Text = ""
                            .txtPhNo.Text = ""
                            .txtAddress.Text = ""
                            '.txtPayAmt.Text = ""
                            '.txtYaAmt.Text = ""
                        End If
                    Else
                        .CAID.Text = ""
                        .txtCName.Text = ""
                        .txtPhNo.Text = ""
                        .txtAddress.Text = ""
                        '.txtPayAmt.Text = ""
                        '.txtYaAmt.Text = ""
                    End If
                    .ShowDialog()
                End With
            Else
                MsgBox("Invalid Qty!")
            End If
            'End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub DelInAmt()
        MenuStrip1.Hide()
        Try
            Dim Chk_ As Integer = ChangeNumber(Dgv_Cust.CurrentRow.Cells(11).Value.ToString)
            If Chk_ = 1 Then
                MsgBox("ဝယ်နှင့် အရောင်းမှ ဝင်ငွေ ထွက်ငွေများကိုပြင်မရပါ။")
                Exit Sub
            End If
            Dim Qty As Integer = ChangeNumber(Dgv_Cust.CurrentRow.Cells(9).Value.ToString)
            If Qty > 0 Then
                Dim d2 As Integer = MessageBox.Show("You want to Delete?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                If d2 = 6 Then
                    If CreateTBL("Delete From TblBalance Where AID = '" & Qty & "' and rKey = '" & RegKey & "'") = True Then
                        Dgv_Cust.Rows.Remove(Dgv_Cust.CurrentRow)
                        MsgBox("Delete Complete!")
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        FrmFindInAmt.ShowDialog()
        lblPayAmt.Text = "0"
        lblYaAmt.Text = "0"

        If DoSle = "Customer" Then
            cboName.Text = FrmFindInAmt.cboCust.Text
        End If
    End Sub



    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click

        'If cboStation.Text = "" Then
        '    MsgBox("Select Store!")
        '    Exit Sub
        'End If
        If cboName.Text = "" Then
            MsgBox("အကြောင်းအရာ !")
            Exit Sub
        End If
        Dim Amt As Double = ChangeNumber(txtCash.Text)
        Dim Disc As Double = ChangeNumber(txtDis.Text)
        If Amt = 0 Then
            MsgBox("Set the Cash Amount!")
            Exit Sub
        End If
        Dim Abt As String = ""
        If DoSle = "Customer" Then
            Abt = "ဖေါက်သည်မှ ပေးငွေ"
        Else
            Abt = cboName.Text
        End If

        Dim VNo As String = "အခြားဝင်ငွေ"
        'TblBalance AID,IDate,VNo,InAmt,OutAmt,InAmtC,OutAmtC,DisAmt,DisAmtC,CSAID,Abt,Remark,CrAID,CrRate,rKey
        Dim M_ As String = ""
        M_ = M_ & "INSERT INTO TblBalance (IDate,VNo,InAmt,OutAmt,InAmtC,OutAmtC,DisAmt,DisAmtC,SAID,CAID,Abt,Remark,CrAID,CrRate,Store,Edit_Std,InOutType,rKey) values ('"
        M_ = M_ & txtSDate.Text & "',N'" & VNo & "','" & Amt & "','0','0','0','" & Disc & "','0','0','" & AID.Text & "',N'" & Abt & "',N'" & txtRemark.Text & "','0','0',N'" & LoginStore & "','0','7','" & RegKey & "');"

        If CreateTBL(M_) = True Then
            If St_InOther = 1 Then
                Dim MaxAID As String = "(Select Top(1) Max(AID) From TblBalance  Where  rKey = '" & RegKey & "')"
                Dim CetAID As String = "(Select Top(1) AID From TblCounter Where Counter = N'" & LoginCounter & "' and rKey = '" & RegKey & "')"
                Dim Bl_ As String = "INSERT INTO TblCounterInOut (IDate,CtrAID,InAmt,OutAmt,Abt,Remark,Usr,blAID,rKey) values ('"
                Bl_ = Bl_ & txtSDate.Text & "'," & CetAID & ",'" & Amt & "','0',N'" & Abt & "',N'အခြားဝင်ငွေ မှတ်ချက်၊ " & txtRemark.Text & "',N'" & LoginUser & "'," & MaxAID & ",'" & RegKey & "');"
                CreateTBL(Bl_)
            End If
            Dim Sq As String = " Where rKey = '" & RegKey & "'"
            If DoSle = "Customer" Then
                Sq = Sq & " and S.CAID = '" & AID.Text & "'"
            End If
            ReportSellByDate(Sq & " and IDate = '" & txtSDate.Text & "' and InAmt > 0")
            txtClrs()
            If DoSle = "Customer" Then
                Get_Customer()
                AllLoadCust()
            End If
            If DoSle <> "Customer" Then
                Get_AboutTitle()
                cboName.DataSource = About_Table
                cboName.DisplayMember = "Abt"
            End If
            cboName.Text = ""
        Else
            MsgBox("Fail!")
        End If
    End Sub
    Public Sub txtClrs()
        txtCash.Text = ""
        txtRemark.Text = ""
        txtDis.Text = ""
        AID.Text = ""
        lblPayAmt.Text = "0"
        lblYaAmt.Text = "0"
    End Sub
    'Private Sub AllCust()
    '    Dim da As SQLiteDataAdapter
    '    Dim ds As New DataSet
    '    da = New SQLiteDataAdapter("Select CName From TblCProfile", con_off)
    '    ds = New DataSet()
    '    da.Fill(ds, "E")
    '    Dim R As DataRow = ds.Tables("E").NewRow
    '    R("CName") = ""
    '    ds.Tables("E").Rows.InsertAt(R, 0)

    '    cboName.DataSource = ds.Tables("E")
    '    cboName.DisplayMember = "CName"
    'End Sub

    Private Sub btnCust_Click(sender As Object, e As EventArgs) Handles btnCust.Click
        DoSle = "Customer"
        txtDis.Enabled = True
        txtDis.Text = "0"
        lblPayAmt.Text = ""
        lblYaAmt.Text = ""

        cboName.DataSource = Cust_Table
        cboName.DisplayMember = "CName"

        FrmFindInAmt.cboCust.DataSource = Cust_Table
        FrmFindInAmt.cboCust.DisplayMember = "CName"
        Label2.Text = "ဖေါက်သည်"

        cboName.Text = ""
        IniClr()
        btnCust.BackColor = Sl_ClrM
        btnCust.ForeColor = Color.White
    End Sub

    Private Sub btnIn_Click(sender As Object, e As EventArgs) Handles btnIn.Click
        lblPayAmt.Text = ""
        lblYaAmt.Text = ""

        txtDis.Enabled = False
        txtDis.Text = "0"
        DoSle = "Other"
        'Try
        '    Dim DD As Integer = About_Table.Rows.Count
        'Catch ex As Exception
        '    Get_AboutTitle()
        'End Try
        If About_Table.Rows.Count = 0 Then
            Get_AboutTitle()
        End If
        cboName.DataSource = About_Table
        cboName.DisplayMember = "Abt"

        FrmFindInAmt.cboCust.DataSource = About_Table
        FrmFindInAmt.cboCust.DisplayMember = "Abt"
        FrmFindInAmt.Label2.Text = "ခေါင်းစဉ်"

        cboName.Text = ""
        IniClr()
        btnIn.BackColor = Sl_ClrM
        btnIn.ForeColor = Color.White
    End Sub

    Private Sub cboName_TextChanged(sender As Object, e As EventArgs) Handles cboName.TextChanged
        UpdCust()
    End Sub
    Private Sub UpdCust()
        If DoSle = "Customer" Then
            'Dim Amt_ As Double = GetString_to_Double_off("Select Top(1) Balance From TblCProfile Where CName = N'" & cboName.Text & "'")
            'Dim rows As DataRow() = Cust_Table.Select("CName = '" & cboName.Text & "'")
            Dim ds As New DataSet
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select Balance,AID From TblCProfile Where CName = '" & cboName.Text & "' LIMIT 1", con_off)
            da.Fill(ds, "E")
            If ds.Tables("E").Rows.Count > 0 Then
                'If rows.Count > 0 Then
                Dim Amt As Double = ds.Tables("E").Rows(0).Item("Balance")
                If Amt > 0 Then
                    lblYaAmt.Text = CStr(Amt)
                    lblPayAmt.Text = "0"
                Else
                    lblPayAmt.Text = CStr((-1 * Amt))
                    lblYaAmt.Text = "0"
                End If
                AID.Text = ds.Tables("E").Rows(0).Item("AID").ToString
            Else
                    txtClrs()
                End If
            Else
                txtClrs()
        End If
    End Sub
End Class
