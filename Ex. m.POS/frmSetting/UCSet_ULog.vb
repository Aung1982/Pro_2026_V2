Imports System.Data.SqlClient
Imports System.Data.SQLite

Public Class UCSet_ULog
    Public Shared U As UCSet_ULog
    Public Shared Dgv_Acc As DataGridView
    Public Shared Dgv_Ctr As DataGridView
    Public Shared Dgv_Bank As DataGridView
    Public Shared Dgv_CtrOut As DataGridView
    Public Shared Dgv_Topup As DataGridView
    Public Shared DoSle As String
    Dim img_entr As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\enter_img.png")
    Dim img_Cldr As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\calender.png")
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub LoadIni()
        LoadBankAcc()
        DgvLog.Visible = False
        DgvBank.Visible = False
        DgvCtrOut.Visible = False

        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("Take Offline Counter", Nothing, New EventHandler(AddressOf EdPerm))
        MenuStrip1.Hide()

        ForCtrOut(True)
    End Sub
    Private Sub EdPerm()
        MenuStrip1.Hide()

    End Sub
    Public Sub ReportCtrOut()
        Try
            Dim da As SqlDataAdapter
            Dim ds As New DataSet

            da = New SqlDataAdapter("", conn) '" & v1 & "
            da.Fill(ds, "E")
            With DgvCtrOut
                .DataSource = Nothing
                If ds.Tables("E").Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 6
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "Counter"
                    .Columns(2).DataPropertyName = "Status"
                    .Columns(3).DataPropertyName = "Mac"
                    .Columns(4).DataPropertyName = "AID"
                    .Columns(5).DataPropertyName = "LogInStd"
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
    Private Sub MenuStrip1_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip1.MouseLeave
        MenuStrip1.Hide()
    End Sub
    Private Sub MenuStrip1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip1.Paint
        Form_Gradient(Me.MenuStrip1, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub DataGridView1_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles DgvCtrOut.MouseClick
        Try
            If DgvCtrOut.Rows.Count > 1 Then
                If DgvCtrOut.CurrentRow.Cells(5).Value.ToString = "0" Then
                    MsgBox("Can't take offline!")
                    Exit Sub
                End If
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = DgvCtrOut.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = DgvCtrOut.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = DgvCtrOut.HitTest(e.X, e.Y)
                    If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                        MenuStrip1.Location = New Point(e.X + DgvCtrOut.Location.X, e.Y + 160)
                        MenuStrip1.Show()
                    End If
                End If
            End If
            '     End If
        Catch ex As Exception
            MsgBox("Invalid Edit!")
        End Try
    End Sub
    Private Sub LoadBankAcc()
        'Dim bTable As DataTable = Get_BankCADataTable(1, LoginCashAccount, False)
        cboBankAcc.DataSource = CashAccount_Table
        cboBankAcc.DisplayMember = "Account"

    End Sub

    Private Sub UCSet_ULog_Load(sender As Object, e As EventArgs) Handles Me.Load
        Button4.BackgroundImage = img_entr
        PicrSDate.BackgroundImage = img_Cldr
        PictureBox2.BackgroundImage = img_Cldr

        DesignDGV(DgvCounter)
        DesignDGV(DgvLog)
        DesignDGV(DgvBank)
        DesignDGV(DgvCtrOut)
        DesignDGV(DgvTopup)

        Dgv_CtrOut = Me.DgvCtrOut
        Dgv_Bank = Me.DgvBank
        cboBankAcc.Visible = True
        cboCtrFind.Visible = True
        Dgv_Bank.Visible = False
        Dgv_CtrOut.Visible = False

        Dgv_Bank.Location = New Point(1, 135)
        Dgv_Bank.Width = 1091
        Dgv_Bank.Height = 474

        Dgv_Acc = Me.DgvLog
        Dgv_Acc.Visible = False
        Dgv_Acc.Location = New Point(1, 135)
        Dgv_Acc.Width = 1091
        Dgv_Acc.Height = 474

        Dgv_Ctr = Me.DgvCounter
        Dgv_Ctr.Location = New Point(1, 135)
        Dgv_Ctr.Width = 1091
        Dgv_Ctr.Height = 474

        Dgv_CtrOut.Location = New Point(1, 135)
        Dgv_CtrOut.Width = 1091
        Dgv_CtrOut.Height = 474

        Dgv_Topup = Me.DgvTopup
        Dgv_Topup.Location = New Point(1, 135)
        Dgv_Topup.Width = 1091
        Dgv_Topup.Height = 474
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
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Select Case DoSle
            Case "Log"
                ReportSellByDate(" Where Date BETWEEN '" & txtSDate.Text & "' AND '" & txtEDate.Text & "' and rKey = '" & RegKey & "'")
            Case "Counter"
                Dim m_ As String = ""
                'CtrName,CasName,Store,OpAmt,InAmt,OutAmt,BlAmt,LoginTime,LogoutTime,AID
                Select Case cboCtrFind.Text
                    Case "ဆိုင်"
                        m_ = " and Store = N'" & cboBankAcc.Text & "'"
                    Case "Cash Account"
                        m_ = " and CtrName = N'" & cboBankAcc.Text & "'"
                    Case "အသုံးပြုသူ"
                        m_ = " and CasName = N'" & cboBankAcc.Text & "'"
                End Select
                ReportCtr(" Where IDate BETWEEN '" & txtSDate.Text & "' AND '" & txtEDate.Text & "' and rKey = '" & RegKey & "'" & m_, " and IDate BETWEEN '" & txtSDate.Text & "' AND '" & txtEDate.Text & "'")
            Case "Bank"
                Dim Bk As String = ""
                If cboBankAcc.Text <> "" Then
                    Bk = " and CashType = N'" & cboBankAcc.Text & "'"
                End If
                ReportBank(" Where IDate BETWEEN '" & txtSDate.Text & "' AND '" & txtEDate.Text & "' and rKey = '" & RegKey & "'" & Bk)
        End Select
    End Sub
    Public Sub ReportBank(ByVal v1 As String)
        Try
            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            Dim BName As String = "(Select Top(1) BName From TblBank As S Where S.AccNo = D.CashType) As BName,"
            Dim S_Qry As String = "Select " & BName & "ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,IDate,CashType,InAmt,OutAmt,AID,Abt,Remark,Store From TblBalance As D " & v1 & " and CashType != 'CASH' Order By AID"
            da = New SqlDataAdapter(S_Qry, conn) '" & v1 & "
            da.Fill(ds, "E")
            With Dgv_Bank
                .DataSource = Nothing
                If ds.Tables("E").Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 10
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "BName"
                    .Columns(3).DataPropertyName = "CashType"
                    .Columns(4).DataPropertyName = "InAmt"
                    .Columns(5).DataPropertyName = "OutAmt"
                    .Columns(6).DataPropertyName = "Store"
                    .Columns(7).DataPropertyName = "Abt"
                    .Columns(8).DataPropertyName = "Remark"
                    .Columns(9).DataPropertyName = "AID"

                    Dim R As DataRow = ds.Tables("E").NewRow
                    Dim r1 As Double = ds.Tables("E").Compute("SUM(InAmt)", "")
                    Dim r2 As Double = ds.Tables("E").Compute("SUM(OutAmt)", "")
                    R("CashType") = "Total"
                    R("InAmt") = r1
                    R("OutAmt") = r2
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
    Public Sub ReportCtr(ByVal v1 As String, ByVal dtStr As String)
        Try


        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    Public Sub ReportSellByDate(ByVal v1 As String)
        Try
            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            Dim Sq_ As String = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,Action,Date,DTime,Remark,Usr from TblLog " & v1 & " Order By AID DESC"
            da = New SqlDataAdapter(Sq_, conn)
            da.Fill(ds, "E")
            With Dgv_Acc
                .DataSource = Nothing
                If ds.Tables("E").Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 6
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "Date"
                    .Columns(2).DataPropertyName = "DTime"
                    .Columns(3).DataPropertyName = "Action"
                    .Columns(4).DataPropertyName = "Usr"
                    .Columns(5).DataPropertyName = "Remark"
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

    'Private Sub PictureBox7_Click(sender As Object, e As EventArgs) Handles PictureBox7.Click
    '    If l_SetUsrRcd <> "" Then NavigateWebURL(l_SetUsrRcd, l_Browser)
    'End Sub

    Private Sub cboCtrFind_DropDownClosed(sender As Object, e As EventArgs) Handles cboCtrFind.DropDownClosed
        Select Case cboCtrFind.Text
            Case "ဆိုင်"
                cboBankAcc.DataSource = Store_Table
                cboBankAcc.DisplayMember = "Store"
            Case "Cash Account"
                Load_Counter()
            Case "အသုံးပြုသူ"
                Load_User()
        End Select
    End Sub
    Private Sub Load_Counter()
        'Dim dt As DataTable = Get_BankCADataTable(0, LoginCashAccount, False)
        cboBankAcc.DataSource = CashAccount_Table
        cboBankAcc.DisplayMember = "Account"
    End Sub

    Private Sub Load_User()
        Dim ds As New DataSet
        ds = New DataSet()
        If SrvCloud = "f" Then
            Dim da As SqlDataAdapter
            da = New SqlDataAdapter("Select UserName From TblLogin", conn)
            da.Fill(ds, "A")
        Else
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select UserName From TblLogin", con_off)
            da.Fill(ds, "A")
        End If
        Dim R As DataRow = ds.Tables("A").NewRow
        R("UserName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        cboBankAcc.DataSource = ds.Tables("A")
        cboBankAcc.DisplayMember = "UserName"
    End Sub
    Private Sub ForCtrOut(ByVal std As Boolean)
        txtSDate.Visible = std
        txtEDate.Visible = std
        PictureBox2.Visible = std
        PicrSDate.Visible = std
        Button4.Visible = std
    End Sub

    Private Sub cboSearchType_DropDownClosed(sender As Object, e As EventArgs) Handles cboSearchType.DropDownClosed
        Select Case cboSearchType.Text
            Case "ကောင်တာငွေစာရင်း"
                DoSle = "Counter"
                Load_Counter()
                Dgv_Ctr.Visible = True
                Dgv_Acc.Visible = False
                cboBankAcc.Visible = True
                cboCtrFind.Visible = True
                Dgv_Bank.Visible = False
                Dgv_CtrOut.Visible = False
                Dgv_Topup.Visible = False
                ForCtrOut(True)
            Case "အသုံးပြုသူမှတ်တမ်း"
                DoSle = "Log"
                Load_User()
                Dgv_Ctr.Visible = False
                Dgv_Acc.Visible = True
                cboBankAcc.Visible = False
                cboCtrFind.Visible = False
                Dgv_Bank.Visible = False
                Dgv_CtrOut.Visible = False
                Dgv_Topup.Visible = False
                ForCtrOut(True)
            Case "ဘဏ်ငွေအဝင်/အထွက်"
                LoadBankAcc()
                DoSle = "Bank"
                Dgv_Ctr.Visible = False
                Dgv_Acc.Visible = False
                cboBankAcc.Visible = True
                cboCtrFind.Visible = False
                Dgv_Bank.Visible = True
                Dgv_CtrOut.Visible = False
                Dgv_Topup.Visible = False
                ForCtrOut(True)
            Case "ကောင်တာ logout"
                ReportCtrOut()
                DoSle = "CounterOut"
                Dgv_Ctr.Visible = False
                Dgv_Acc.Visible = False
                cboBankAcc.Visible = False
                cboCtrFind.Visible = False
                Dgv_Bank.Visible = False
                Dgv_CtrOut.Visible = True

                Dgv_Topup.Visible = False
                ForCtrOut(False)
            Case "ငွေဖြည့်မှတ်တမ်း"
                Dgv_Ctr.Visible = False
                Dgv_Acc.Visible = False
                cboBankAcc.Visible = False
                cboCtrFind.Visible = False
                Dgv_Bank.Visible = False
                Dgv_CtrOut.Visible = False
                Dgv_Topup.Visible = True

                ForCtrOut(True)
                LoadTopup(" and IDate Between '" & txtSDate.Text & "'  and '" & txtEDate.Text & "'")
        End Select
    End Sub
    Public Sub LoadTopup(ByVal sq As String)
        Try
            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            Dim Sq_ As String = "Select ROW_NUMBER() OVER(ORDER BY AID DESC) AS Row,IDate,InAmt,OutAmt,AccNo,Remark,Abt,rKey from TblTopup" &
                " Where rKey = '" & RegKey & "'" & sq & " and OutAmt > 0 Order By AID DESC"
            da = New SqlDataAdapter(Sq_, conn)
            da.Fill(ds, "E")
            With Dgv_Topup
                .DataSource = Nothing
                If ds.Tables("E").Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 7
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "InAmt"
                    .Columns(3).DataPropertyName = "OutAmt"
                    .Columns(4).DataPropertyName = "AccNo"
                    .Columns(5).DataPropertyName = "Abt"
                    .Columns(6).DataPropertyName = "Remark"

                    Dim R As DataRow = ds.Tables("E").NewRow
                    Dim r0 As Double = ds.Tables("E").Compute("SUM(InAmt)", "")
                    Dim r2 As Double = ds.Tables("E").Compute("SUM(OutAmt)", "")
                    'R("Address") = "Total"
                    R("InAmt") = r0
                    R("OutAmt") = r2
                    ds.Tables("E").Rows.Add(R)

                    Dim Topup As Double = GetString_to_Double("Select (Sum(InAmt) - Sum(OutAmt)) As Blc from TblTopup Where rKey = '" & RegKey & "' Group By rKey")
                    Dim R1 As DataRow = ds.Tables("E").NewRow
                    R1("AccNo") = "Total"
                    R1("InAmt") = Topup
                    'R("OutAmt") = r2
                    ds.Tables("E").Rows.Add(R1)
                    .DataSource = ds.Tables("E")

                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft9b
                    'lblTotal.Text = Tp(r0 - r2)
                End If
            End With

            'lblTotal.Text = Tp(Topup)
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
End Class
