Imports System.Data.SqlClient
Public Class UCOthOut
    Public Shared U As UCOthOut
    Public Shared Dgv_Sup As DataGridView

    Public Shared DoSle As String
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub LoadIni()
        lblPayAmtKs.Text = "0"
        lblPayAmtC.Text = "0"
        lblYaAmtKs.Text = "0"
        lblYaAmtC.Text = "0"

        If Std_Currency <> "" Then
            Label10.Visible = True
            Label11.Visible = True
            Label12.Visible = True
            Label13.Visible = True
            txtPayC.Visible = True
            txtDisC.Visible = True
            Panel6.Visible = True
            Panel7.Visible = True
        Else
            Label10.Visible = False
            Label11.Visible = False
            Label12.Visible = False
            Label13.Visible = False
            txtPayC.Visible = False
            txtDisC.Visible = False
            Panel6.Visible = False
            Panel7.Visible = False
        End If
    End Sub
    Public Sub IniClr()
        btnSup.BackColor = Color.White
        btnSup.ForeColor = Color.Black

        btnUsed.BackColor = Color.White
        btnUsed.ForeColor = Color.Black
    End Sub
    Private Sub UCOthIn_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dgv_Sup = Me.DgvSup
        Dgv_Sup.DefaultCellStyle.Font = Ft9b
        Dgv_Sup.ColumnHeadersDefaultCellStyle.Font = Ft9b
        Dgv_Sup.Location = New Point(1, 209)
        '1091, 403
        Dgv_Sup.Width = 1091
        Dgv_Sup.Height = 403

        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("ထွက်ငွေ ပြင်ရန်", Nothing, New EventHandler(AddressOf EditInAmt))
        MenuStrip1.Items.Add("ထွက်ငွေ ဖျက်ရန်", Nothing, New EventHandler(AddressOf DelInAmt))
        MenuStrip1.Hide()

        AddHandler Dgv_Sup.MouseClick, AddressOf DataGridView1_MouseClick

        'Try
        '    Dim DD As Integer = AboutOut_Table.Rows.Count
        'Catch ex As Exception
        '    Get_AboutTitleOut()
        'End Try
        If AboutOut_Table.Rows.Count = 0 Then
            Get_AboutTitleOut()
        End If
        FrmOutEditAmt.CboAbt.DataSource = AboutOut_Table
        FrmOutEditAmt.CboAbt.DisplayMember = "Abt"
    End Sub
    Public Sub txtClrs()
        lblPayAmtKs.Text = "0"
        lblPayAmtC.Text = "0"
        lblYaAmtKs.Text = "0"
        lblYaAmtC.Text = "0"

        txtPayKs.Text = ""
        txtDisKs.Text = ""
        txtPayC.Text = ""
        txtDisC.Text = ""
        txtSRemark.Text = ""

        txtOPay.Text = ""
        txtORemark.Text = ""
        AID.Text = ""
    End Sub
    Private Sub btnUsed_Click(sender As Object, e As EventArgs) Handles btnUsed.Click
        DoSle = "Used"

        cboOAbt.DataSource = AboutOut_Table
        cboOAbt.DisplayMember = "Abt"

        FrmFindOutAmt.cboSup.DataSource = AboutOut_Table
        FrmFindOutAmt.cboSup.DisplayMember = "Abt"
        FrmFindOutAmt.Label2.Text = "ခေါင်းစဉ်"

        pnlOut.Visible = True
        pnlSup.Visible = False

        IniClr()
        btnUsed.BackColor = Sl_ClrM
        btnUsed.ForeColor = Color.White
        txtClrs()
    End Sub

    Private Sub btnSup_Click(sender As Object, e As EventArgs) Handles btnSup.Click
        DoSle = "Supplier"

        cboSName.DataSource = Sup_Table
        cboSName.DisplayMember = "SName"

        FrmFindOutAmt.cboSup.DataSource = Sup_Table
        FrmFindOutAmt.cboSup.DisplayMember = "SName"
        FrmFindOutAmt.Label2.Text = "ကုန်သွင်းသူ"

        pnlOut.Visible = False
        pnlSup.Visible = True

        IniClr()
        btnSup.BackColor = Sl_ClrM
        btnSup.ForeColor = Color.White
        txtClrs()
    End Sub
    Private Sub cboSName_TextChanged(sender As Object, e As EventArgs) Handles cboSName.TextChanged
        UpdCust()
    End Sub
    Private Sub UpdCust()
        If DoSle = "Supplier" Then
            Dim rows As DataRow() = Sup_Table.Select("SName = '" & cboSName.Text & "'")
            If rows.Count > 0 Then
                'txtAddress.Text = rows(0).Item("Address").ToString
                'txtPhNo.Text = rows(0).Item("PhNo").ToString
                Dim Amt As Double = rows(0).Item("Amt")
                Dim FrAmt As Double = rows(0).Item("FrAmt")
                If Amt > 0 Then
                    lblPayAmtKs.Text = CStr(Amt)
                    lblYaAmtKs.Text = "0"
                Else
                    lblYaAmtKs.Text = CStr((-1 * Amt))
                    lblPayAmtKs.Text = "0"
                End If

                If FrAmt > 0 Then
                    lblPayAmtC.Text = CStr(FrAmt)
                    lblYaAmtC.Text = "0"
                Else
                    lblYaAmtC.Text = CStr((-1 * Amt))
                    lblPayAmtC.Text = "0"
                End If

                AID.Text = rows(0).Item("AID").ToString
            Else
                txtClrs()
            End If
        Else
            txtClrs()
        End If
    End Sub

    Public Sub ReportSellByDate(ByVal v1 As String)
        Try
            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            Dim SupName As String = "ISNULL((Select Top(1) D1.SName from TblSProfile As D1 where D1.AID = S.SAID and rKey = '" & RegKey & "'),'') As CName,"
            'TblBalance AID, IDate, VNo, InAmt, OutAmt, InAmtC, OutAmtC, DisAmt, DisAmtC, SAID, CAID, Abt, Remark, CrAID, CrRate, rKey
            Dim Sq_ As String = "Select " & SupName & "ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,IDate,VNo,OutAmt,DisAmt,OutAmtC,DisAmtC,SAID,Abt,Remark,Store,AID,CrAID,Edit_Std from TblBalance As S " & v1 & " Order By AID"
            da = New SqlDataAdapter(Sq_, conn)
            da.Fill(ds, "E")
            With Dgv_Sup
                .DataSource = Nothing
                If ds.Tables("E").Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 15
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "VNo"
                    .Columns(3).DataPropertyName = "OutAmt"
                    .Columns(4).DataPropertyName = "DisAmt"
                    .Columns(5).DataPropertyName = "OutAmtC"
                    .Columns(6).DataPropertyName = "DisAmtC"
                    .Columns(7).DataPropertyName = "CName"
                    .Columns(8).DataPropertyName = "Store"
                    .Columns(9).DataPropertyName = "Abt"
                    .Columns(10).DataPropertyName = "Remark"
                    .Columns(11).DataPropertyName = "AID"
                    .Columns(12).DataPropertyName = "SAID"
                    .Columns(13).DataPropertyName = "CrAID"
                    .Columns(14).DataPropertyName = "Edit_Std"
                    Dim R As DataRow = ds.Tables("E").NewRow
                    Dim r1 As Double = ds.Tables("E").Compute("SUM(OutAmt)", "")
                    Dim r2 As Double = ds.Tables("E").Compute("SUM(DisAmt)", "")
                    Dim r3 As Double = ds.Tables("E").Compute("SUM(OutAmtC)", "")
                    Dim r4 As Double = ds.Tables("E").Compute("SUM(DisAmtC)", "")
                    R("VNo") = "Total"
                    R("OutAmt") = r1
                    R("DisAmt") = r2
                    R("OutAmtC") = r3
                    R("DisAmtC") = r4
                    ds.Tables("E").Rows.Add(R)
                    .DataSource = ds.Tables("E")

                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft9b
                    'UCRptExcelPrint.U.txtRptType.Text = "UCOutAmt"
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
    Private Sub DataGridView1_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) ' Handles Dgv_Sup.MouseClick
        Try

            If Dgv_Sup.Rows.Count > 1 Then
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = Dgv_Sup.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = Dgv_Sup.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = Dgv_Sup.HitTest(e.X, e.Y)
                    If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                        MenuStrip1.Location = New Point(e.X, e.Y + 170)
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
            'Dim d2 As Integer = MessageBox.Show("You want to Sale Return?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            'If d2 = 6 Then
            Dim Qty As Integer = ChangeNumber(Dgv_Sup.CurrentRow.Cells(14).Value.ToString)
            If Qty = 1 Then
                MsgBox("ဝယ်နှင့် အရောင်းမှ ဝင်ငွေ ထွက်ငွေများကိုပြင်မရပါ။")
                Exit Sub
            End If
            Dim AID As Integer = ChangeNumber(Dgv_Sup.CurrentRow.Cells(11).Value.ToString)
            If AID > 0 Then
                With FrmOutEditAmt
                    Dim CAmt As Double = Dgv_Sup.CurrentRow.Cells(3).Value
                    .txtCash.Text = CAmt
                    If CAmt <> 0 Then
                        .txtCash.Enabled = True
                    Else
                        .txtCash.Enabled = False
                    End If

                    Dim DAmt As Double = Dgv_Sup.CurrentRow.Cells(4).Value
                    If DAmt <> 0 Then
                        .txtDisc.Enabled = True
                    Else
                        .txtDisc.Enabled = False
                    End If
                    .txtDisc.Text = DAmt
                    'Currency
                    Dim CAmtC As Double = Dgv_Sup.CurrentRow.Cells(5).Value
                    .txtCashC.Text = CAmtC
                    If CAmtC <> 0 Then
                        .txtCashC.Enabled = True
                    Else
                        .txtCashC.Enabled = False
                    End If

                    Dim DAmtC As Double = Dgv_Sup.CurrentRow.Cells(6).Value
                    If DAmtC <> 0 Then
                        .txtDiscC.Enabled = True
                    Else
                        .txtDiscC.Enabled = False
                    End If
                    .txtDiscC.Text = DAmtC
                    'End
                    .cboStation.Text = Dgv_Sup.CurrentRow.Cells(8).Value
                    .CboAbt.Text = Dgv_Sup.CurrentRow.Cells(9).Value
                    .txtRemark.Text = Dgv_Sup.CurrentRow.Cells(10).Value
                    .CrAID.Text = Dgv_Sup.CurrentRow.Cells(13).Value
                    '.CboCashType.Text = Dgv_Sup.CurrentRow.Cells(2).Value
                    .txtDate.Text = Dgv_Sup.CurrentRow.Cells(1).Value
                    .AID.Text = AID
                    Dim CAID_ As Integer = ChangeNumber(Dgv_Sup.CurrentRow.Cells(12).Value.ToString)
                    If CAID_ > 0 Then
                        .CAID.Text = CAID_
                        Dim da As SqlDataAdapter
                        Dim ds As New DataSet
                        Dim Qry As String = "Select AID,SName,PhNo,Address from TblSProfile As S Where rKey = '" & RegKey & "' and AID = N'" & CAID_ & "' Order By AID DESC"

                        da = New SqlDataAdapter(Qry, conn)
                        da.Fill(ds, "E")
                        If ds.Tables("E").Rows().Count > 0 Then
                            .txtAddress.Text = ds.Tables("E").Rows(0).Item("Address").ToString
                            .txtPhNo.Text = ds.Tables("E").Rows(0).Item("PhNo").ToString
                            .txtSupplier.Text = ds.Tables("E").Rows(0).Item("SName").ToString
                        Else
                            .CAID.Text = ""
                            .txtSupplier.Text = ""
                            .txtPhNo.Text = ""
                            .txtAddress.Text = ""
                        End If
                    Else
                        .CAID.Text = ""
                        .txtSupplier.Text = ""
                        .txtPhNo.Text = ""
                        .txtAddress.Text = ""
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
            Dim Chk_ As Integer = ChangeNumber(Dgv_Sup.CurrentRow.Cells(14).Value.ToString)
            If Chk_ = 1 Then
                MsgBox("ဝယ်နှင့် အရောင်းမှ ဝင်ငွေ ထွက်ငွေများကိုပြင်မရပါ။")
                Exit Sub
            End If

            Dim Qty As Integer = ChangeNumber(Dgv_Sup.CurrentRow.Cells(11).Value.ToString)
            If Qty > 0 Then
                Dim d2 As Integer = MessageBox.Show("You want to Delete?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                If d2 = 6 Then
                    If CreateTBL("Delete From TblBalance Where AID = '" & Qty & "'") = True Then
                        Dgv_Sup.Rows.Remove(Dgv_Sup.CurrentRow)
                        MsgBox("Delete Complete!")
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnCashSup_Click(sender As Object, e As EventArgs) Handles btnCashSup.Click
        'If cboStation.Text = "" Then
        '    MsgBox("Select Store!")
        '    Exit Sub
        'End If

        If AID.Text = "" Then
            MsgBox("Select Supplier!")
            Exit Sub
        End If
        Dim Amt As Double = ChangeNumber(txtPayKs.Text)
        Dim AmtC As Double = ChangeNumber(txtPayC.Text)
        Dim Disc As Double = ChangeNumber(txtDisKs.Text)
        Dim DiscC As Double = ChangeNumber(txtDisC.Text)

        Dim PrvAmt As Double = ChangeNumber(lblPayAmtKs.Text)
        Dim PrvAmtC As Double = ChangeNumber(lblPayAmtC.Text)

        If ((Amt) = 0 And (AmtC) = 0) Then
            MsgBox("Set the Cash Amount!")
            Exit Sub
        End If

        Dim Abt As String = "ကုန်သွင်းသူသို့ ပေးငွေ"
        Dim VNo As String = "အခြားထွက်ငွေ"
        'TblBalance AID,IDate,VNo,InAmt,OutAmt,InAmtC,OutAmtC,DisAmt,DisAmtC,CSAID,Abt,Remark,CrAID,CrRate,rKey
        Dim M_ As String = ""
        M_ = M_ & "INSERT INTO TblBalance (IDate,VNo,InAmt,OutAmt,InAmtC,OutAmtC,DisAmt,DisAmtC,SAID,CAID,Abt,Remark,CrAID,CrRate,Store,Edit_Std,InOutType,rKey) values ('"
        M_ = M_ & txtSDate.Text & "',N'" & VNo & "','0','" & Amt & "','0','" & AmtC & "','" & Disc & "','" & DiscC & "','" & AID.Text & "','0',N'" & Abt & "',N'" & txtSRemark.Text & "','" & Currency_AID & "','" & Currency_Rate & "',N'" & LoginStore & "','0','3','" & RegKey & "');"
        If CreateTBL(M_) = True Then
            If St_OutSupplier = 1 And Amt > 0 Then
                Dim MaxAID As String = "(Select Top(1) Max(AID) From TblBalance  Where  rKey = '" & RegKey & "')"
                Dim CetAID As String = "(Select Top(1) AID From TblCounter Where Counter = N'" & LoginCounter & "' and rKey = '" & RegKey & "')"
                Dim Bl_ As String = "INSERT INTO TblCounterInOut (IDate,CtrAID,InAmt,OutAmt,Abt,Remark,Usr,blAID,rKey) values ('"
                Bl_ = Bl_ & txtSDate.Text & "'," & CetAID & ",'0','" & (Amt - Disc) & "',N'" & Abt & "',N'ကုန်သွင်းသူသို့ ပေးငွေ အမည်၊ " & cboSName.Text & "',N'" & LoginUser & "'," & MaxAID & ",'" & RegKey & "');"
                CreateTBL(Bl_)
            End If
            Dim Sq As String = " Where rKey = '" & RegKey & "' and S.SAID = '" & AID.Text & "'"
            ReportSellByDate(Sq & " and IDate = '" & txtSDate.Text & "' and (OutAmt > 0 or OutAmtC > 0)")
            txtClrs()
            '   If DoSle = "Supplier" Then
            Get_Supllier()
            ' End If
            cboSName.Text = ""
        Else
            MsgBox("Fail!")
        End If

    End Sub

    Private Sub btnCashOut_Click(sender As Object, e As EventArgs) Handles btnCashOut.Click
        If cboOAbt.Text = "" Then
            MsgBox("အကြောင်းအရာ !")
            Exit Sub
        End If
        Dim C_Type As Integer = 5
        Dim Amt As Double = ChangeNumber(txtOPay.Text)
        If Amt <= 0 Then
            MsgBox("Wrong Amount!")
            Exit Sub
        End If
        'Dim Abt As String = "ဖေါက်သည်မှ ပေးငွေ"
        Dim VNo As String = "အခြားထွက်ငွေ"
        'TblBalance AID,IDate,VNo,InAmt,OutAmt,InAmtC,OutAmtC,DisAmt,DisAmtC,CSAID,Abt,Remark,CrAID,CrRate,rKey
        Dim M_ As String = ""
        M_ = M_ & "INSERT INTO TblBalance (IDate,VNo,InAmt,OutAmt,InAmtC,OutAmtC,DisAmt,DisAmtC,SAID,CAID,Abt,Remark,CrAID,CrRate,Store,Edit_Std,InOutType,VcFc,Hr,rKey) values ('"
        M_ = M_ & txtODate.Text & "',N'" & VNo & "','0','" & Amt & "','0','0','0','0','0','0',N'" & cboOAbt.Text & "',N'" & txtORemark.Text & "','0','0',N'" & LoginStore & "','0','" & C_Type & "','2','0','" & RegKey & "');" '& "','" & ChangeNumber(VcFc.Text) & "','" & ChangeNumber(Hr.Text) & "','" & RegKey & "');"
        If CreateTBL(M_) = True Then
            If St_OutOther = 1 And Amt > 0 Then
                Dim MaxAID As String = "(Select Top(1) Max(AID) From TblBalance  Where  rKey = '" & RegKey & "')"
                Dim CetAID As String = "(Select Top(1) AID From TblCounter Where Counter = N'" & LoginCounter & "' and rKey = '" & RegKey & "')"
                Dim Bl_ As String = "INSERT INTO TblCounterInOut (IDate,CtrAID,InAmt,OutAmt,Abt,Remark,Usr,blAID,rKey) values ('"
                Bl_ = Bl_ & txtODate.Text & "'," & CetAID & ",'0','" & Amt & "',N'" & cboOAbt.Text & "',N'အခြားထွက်ငွေ မှတ်ချက်၊ " & txtORemark.Text & "',N'" & LoginUser & "'," & MaxAID & ",'" & RegKey & "');"
                CreateTBL(Bl_)
            End If
            Dim Sq As String = " Where rKey = '" & RegKey & "'"
            Sq = Sq & " and S.SAID = '0'"
            ReportSellByDate(Sq & " and S.IDate = '" & txtSDate.Text & "' and OutAmt > 0")
            txtClrs()
            Get_AboutTitleOut()
        Else
            MsgBox("Fail!")
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        FrmFindOutAmt.ShowDialog()
    End Sub
End Class
