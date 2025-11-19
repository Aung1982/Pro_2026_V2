Imports System.Threading
Imports Newtonsoft.Json.Linq

Public Class UCSet_Permission
    Public Shared U As UCSet_Permission
    Dim Dgv_Acc As DataGridView
    Dim Dgv_Permission As DataGridView

    Public Sub New()
        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
            'Throw New Exception("UCRegisterItem must be created on STA thread")
            Exit Sub
        End If
        InitializeComponent()
        U = Me
    End Sub
    Public Sub LoadIni()
        Dgv_Acc = Me.DgvAcc
        Dgv_Permission = Me.DgvPermission

        MenuStrip2.Font = Ft11
        MenuStrip2.ForeColor = Color.White
        MenuStrip2.Items.Clear()
        MenuStrip2.Items.Add("Edit permission", Nothing, New EventHandler(AddressOf EdPerm))
        MenuStrip2.Items.Add("အကောင့် ဖျက်ရန်", Nothing, New EventHandler(AddressOf DelLoginAcc))
        MenuStrip2.Hide()

        txtClrs()

        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Clear()
        If DbName = "ExcellentOfflinePOS_PRO" Then
            Button1.Visible = True
            MenuStrip1.Items.Add("ပြင်ရန်", Nothing, New EventHandler(AddressOf Edit_))
            MenuStrip1.Items.Add("ခွင့်ပြု ဆိုင်/ဆိုင်ခွဲ သတ်မှတ်ရန်", Nothing, New EventHandler(AddressOf Define_Store))
            MenuStrip1.Items.Add("ဖျက်ရန်", Nothing, New EventHandler(AddressOf Dele))
            MenuStrip1.Hide()
        Else
            MenuStrip1.Items.Clear()
            MenuStrip1.Items.Add("ခွင့်ပြု ဆိုင်/ဆိုင်ခွဲ သတ်မှတ်ရန်", Nothing, New EventHandler(AddressOf Define_Store))
            MenuStrip1.Hide()
            Button1.Visible = False
        End If

        btnPermission.ForeColor = Color.Orange
        btnAccount.ForeColor = Color.White
        PnlPermission.Visible = True
        PnlAccount.Visible = False
        loadUper()
    End Sub

    Private Sub txtClrs()
        GrSale(True)
        GrPurchase(True)
        GrAccount(True)
        GrStock(True)
        GrSetting(True)
        GrReport(True)
        AID.Text = ""
        txtCName.Text = ""
        txtPwd.Text = ""
    End Sub


    Private Sub GrSale(ByVal std As Boolean)

        ChkSale_Sale.Checked = std
        ChkSale_EditSale.Checked = std
        ChkSale_Trans.Checked = std
        ChkSale_Used.Checked = std
        ChkSale_Dmage.Checked = std

        ChkSale_rePrint.Checked = std
        ChkSale_Refund.Checked = std
        ChkSale_EdCashBank.Checked = std
        ChkSale_EdStaff.Checked = std
        ChkSale_pDeli.Checked = std
        ChkSale_rmDeli.Checked = std

    End Sub
    Private Sub GrPurchase(ByVal std As Boolean)

        chkPur_Purchase.Checked = std
        chkPur_Return.Checked = std
        chkPur_EdCashBank.Checked = std
        chkPur_EdStaff.Checked = std
    End Sub
    Private Sub GrAccount(ByVal std As Boolean)
        chkAc_CB.Checked = std
        chkAc_Lgr.Checked = std
        chkAc_Credit.Checked = std
        chkAc_CA.Checked = std
    End Sub
    Private Sub GrStock(ByVal std As Boolean)
        chkStock_Stock.Checked = std
        chkStock_SPrice.Checked = std
        chkStock_StLgr.Checked = std
        chkStock_StHty.Checked = std
    End Sub
    Private Sub GrReport(ByVal std As Boolean)
        chkRpt_Ac_Tri.Checked = std
        chkRpt_Ac_PL.Checked = std
        chkRpt_Ac_Balance.Checked = std
        chkRpt_Ac_CF.Checked = std

        chkRpt_Pos_Sale.Checked = std
        chkRpt_Pos_Purchase.Checked = std
        chkRpt_Pos_Remain.Checked = std
        chkRpt_Pos_Refund.Checked = std
        chkRpt_Pos_Return.Checked = std
        chkRpt_Pos_Tran.Checked = std
        chkRpt_Pos_Dmg.Checked = std
        chkRpt_Pos_Used.Checked = std
        chkRpt_Pos_ExpSt.Checked = std
        chkRpt_Pos_Deli.Checked = std
        'pb_SP_S,pb_SP_P,pb_SP_St,pb_CS_C,pb_CS_S,pb_IO_In,pb_IO_Out,pb_PL_PL,pb_PL_BL
        'p_Set_Info,p_Set_Ac,p_Set_Add,p_Set_Ptr,p_Set_Log,p_Set_Paid,p_Set_Per
    End Sub
    Private Sub GrSetting(ByVal std As Boolean)
        chkSet_Info.Checked = std
        chkSet_Ptr.Checked = std
        chkSet_Log.Checked = std
        chkSet_Per.Checked = std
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

    'Start Account
    Private Sub MenuStrip1_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip1.MouseLeave
        MenuStrip1.Hide()
    End Sub
    Private Sub MenuStrip1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip1.Paint
        Form_Gradient(Me.MenuStrip1, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub DataGridView1_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles DgvAcc.MouseClick
        Try
            If DgvAcc.Rows.Count > 1 Then
                'If DgvAcc.CurrentRow.Cells(1).Value.ToString = "Admin" Then
                '    MsgBox("Can't edit delete Admin Account!")
                '    Exit Sub
                'End If
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = DgvAcc.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = DgvAcc.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = DgvAcc.HitTest(e.X, e.Y)
                    If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                        MenuStrip1.Location = New Point(e.X + DgvAcc.Location.X, e.Y + 10)
                        MenuStrip1.Show()
                    End If
                End If
            End If
            '     End If
        Catch ex As Exception
            MsgBox("Invalid Edit!")
        End Try
    End Sub
    Private Sub Define_Store()
        MenuStrip1.Hide()
        Try
            With FrmAccSetStore
                Dim StData As String = Dgv_Acc.CurrentRow.Cells(3).Value.ToString
                Dim AppData() As String = StData.Split(",")
                .DgvCust.Rows.Clear()
                For i As Integer = 0 To AppData.Length - 1
                    If AppData(i) <> "" Then
                        .DgvCust.Rows.Add()
                        .DgvCust.Rows(i).Cells(0).Value = i + 1
                        .DgvCust.Rows(i).Cells(1).Value = AppData(i)
                    End If
                Next
                .txtAcc.Text = Dgv_Acc.CurrentRow.Cells(2).Value
                .ShowDialog()
                loadAccount()
            End With
        Catch ex As Exception

        End Try
    End Sub
    Private Sub Dele()
        MenuStrip1.Hide()
        Try
            If Dgv_Acc.CurrentRow.Cells(0).Value.ToString = "Admin" Then
                MsgBox("Cann't Delete Admin Account!")
                Exit Sub
            End If
            Dim d2 As Integer = MessageBox.Show("You want to Delete?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim jsonObjectnew As New JObject()
                jsonObjectnew("RegAcNo") = RegAcNo
                jsonObjectnew("RegKey") = RegKey
                jsonObjectnew("AID") = Dgv_Acc.CurrentRow.Cells(2).Value
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/DeleteAccount", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        'CreateTBL_Off("Delete from TblStaff Where Staff = '" & DgvEdit.CurrentRow.Cells(0).Value & "';")
                        'SendNoti("", "Delete from TblStaff Where Staff = '" & DgvEdit.CurrentRow.Cells(0).Value & "';")
                        Dgv_Acc.Rows.Remove(Dgv_Acc.CurrentRow)
                    End If
                    MsgBox(responseDictnew("message").ToString)
                End If

                'If CreateTBL("Delete From TblAccount where AID = '" & DgvAcc.CurrentRow.Cells(5).Value & "';") = True Then
                '    DgvAcc.Rows.Remove(DgvAcc.CurrentRow)
                '    MsgBox("Delete Complete!")
                'Else
                '    MsgBox("Invalid Delete!")
                'End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub Edit_()
        MenuStrip1.Hide()
        Try
            With FrmNewUserAcc
                .txtName.Text = Dgv_Acc.CurrentRow.Cells(0).Value
                .txtPwd.Text = Dgv_Acc.CurrentRow.Cells(1).Value
                .AID.Text = Dgv_Acc.CurrentRow.Cells(2).Value
                .ShowDialog()
            End With
        Catch ex As Exception

        End Try
    End Sub
    Public Sub loadAccount()
        Try
            'Dim da As SqlDataAdapter
            'Dim ds As New DataSet
            'Dim PrtStore As String = "REPLACE(PrttStore, '£', ',') as prtStore,"
            'Dim Sq_ As String = "Select " & PrtStore & "ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,AID,UserName,Pwd,ExpDate,LoginType,Mac,LogInStd_79,rKey from TblAccount As S Where rKey = '" & RegKey & "' Order By AID"
            'da = New SqlDataAdapter(Sq_, conn)
            'da.Fill(ds, "E") loadDGV_Account
            Dim dt As DataTable
            dt = Api_DtTable("http://" & ApiUrl & "/api/Setting/loadDGV_Account/" & DbName & "/" & RegKey)

            With Dgv_Acc
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 4
                    .Columns(0).DataPropertyName = "UserName"
                    .Columns(1).DataPropertyName = "Pwd"
                    .Columns(2).DataPropertyName = "AID"
                    .Columns(3).DataPropertyName = "prtStore"
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    'If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                End If
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        FrmNewUserAcc.AID.Text = ""
        FrmNewUserAcc.txtName.Text = ""
        FrmNewUserAcc.txtPwd.Text = ""
        FrmNewUserAcc.ShowDialog()
    End Sub
    'End Account
    Private Sub UCSet_Permission_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(DgvAcc)
        DesignDGV(DgvPermission)
    End Sub
    'Start Permission
    Private Sub DelLoginAcc()
        MenuStrip2.Hide()
        Try
            If Dgv_Permission.CurrentRow.Cells(1).Value.ToString = "Admin" Then
                MsgBox("Can't  delete Admin Account!")
                Exit Sub
            End If
            Dim a_ As Integer = ChangeNumber(Dgv_Permission.CurrentRow.Cells(3).Value.ToString)
            If a_ > 0 Then
                Dim d2 As Integer = MessageBox.Show("You want to Delete?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                If d2 = 6 Then
                    Dim jsonObjectnew As New JObject()
                    jsonObjectnew("RegAcNo") = RegAcNo
                    jsonObjectnew("RegKey") = RegKey
                    jsonObjectnew("AID") = Dgv_Permission.CurrentRow.Cells(3).Value.ToString
                    Dim jsonToSendnew As String = jsonObjectnew.ToString()
                    Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/DeleteLogInAcc", jsonToSendnew)
                    If responseDictnew.ContainsKey("message") Then
                        If responseDictnew("std") = 0 Then
                            txtClrs()
                            loadUper()
                        End If
                        MsgBox(responseDictnew("message").ToString)
                    End If
                    'If CreateTBL("Delete From TblLogin Where AID = '" & Qty & "' and rKey = '" & RegKey & "'") = True Then
                    '    DgvAcc.Rows.Remove(DgvAcc.CurrentRow)
                    '    MsgBox("Delete Complete!")
                    'End If
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub EdPerm()
        MenuStrip2.Hide()
        Try
            If Dgv_Permission.CurrentRow.Cells(1).Value.ToString = "Admin" Then
                MsgBox("Can't edit Admin Account!")
                Exit Sub
            End If
            txtClrs()
            Dim a_ As Integer = ChangeNumber(Dgv_Permission.CurrentRow.Cells(3).Value.ToString)
            If a_ > 0 Then
                Dim dt As DataTable
                dt = Api_DtTable("http://" & ApiUrl & "/api/Setting/load_Permission_Edit/" & DbName & "/" & RegKey & "/" & a_)
                If dt.Rows().Count > 0 Then
                    'UserName,PWD,rKey
                    txtCName.Text = dt.Rows(0).Item("UserName")
                    txtPwd.Text = dt.Rows(0).Item("PWD")
                    AID.Text = a_
                    '"s_Sale,s_EdPrice,s_Tran,s_Used,s_Dmg,s_RePrint,s_Refund,s_EdCB,s_EdStaff,s_pikDeli,s_RemDeli,"
                    ChkSale_Sale.Checked = dt.Rows(0).Item("s_Sale")
                    ChkSale_EditSale.Checked = dt.Rows(0).Item("s_EdPrice")
                    ChkSale_Trans.Checked = dt.Rows(0).Item("s_Tran")
                    ChkSale_Used.Checked = dt.Rows(0).Item("s_Used")
                    ChkSale_Dmage.Checked = dt.Rows(0).Item("s_Dmg")
                    ChkSale_rePrint.Checked = dt.Rows(0).Item("s_RePrint")
                    ChkSale_Refund.Checked = dt.Rows(0).Item("s_Refund")
                    ChkSale_EdCashBank.Checked = dt.Rows(0).Item("s_EdCB")
                    ChkSale_EdStaff.Checked = dt.Rows(0).Item("s_EdStaff")
                    ChkSale_pDeli.Checked = dt.Rows(0).Item("s_pikDeli")
                    ChkSale_rmDeli.Checked = dt.Rows(0).Item("s_RemDeli")

                    chkPur_Purchase.Checked = dt.Rows(0).Item("p_Purchase")
                    chkPur_Return.Checked = dt.Rows(0).Item("p_Return")
                    chkPur_EdCashBank.Checked = dt.Rows(0).Item("p_EdCB")
                    chkPur_EdStaff.Checked = dt.Rows(0).Item("p_EdStaff")

                    chkStock_Stock.Checked = dt.Rows(0).Item("stk_Stock")
                    chkStock_SPrice.Checked = dt.Rows(0).Item("stk_Price")
                    chkStock_StLgr.Checked = dt.Rows(0).Item("stk_Lgr")
                    chkStock_StHty.Checked = dt.Rows(0).Item("stk_History")

                    chkAc_CB.Checked = dt.Rows(0).Item("Acc_CB")
                    chkAc_Lgr.Checked = dt.Rows(0).Item("Acc_Lgr")
                    chkAc_Credit.Checked = dt.Rows(0).Item("Acc_Credit")
                    chkAc_CA.Checked = dt.Rows(0).Item("Acc_CA")

                    chkSet_Info.Checked = dt.Rows(0).Item("Sett_Info")
                    chkSet_Per.Checked = dt.Rows(0).Item("Sett_Permit")
                    chkSet_Log.Checked = dt.Rows(0).Item("Sett_Log")
                    chkSet_Ptr.Checked = dt.Rows(0).Item("Sett_Ptr")

                    chkRpt_Ac_Tri.Checked = dt.Rows(0).Item("Rpt_Tri")
                    chkRpt_Ac_PL.Checked = dt.Rows(0).Item("Rpt_PL")
                    chkRpt_Ac_Balance.Checked = dt.Rows(0).Item("Rpt_Balance")
                    chkRpt_Ac_CF.Checked = dt.Rows(0).Item("Rpt_CF")

                    chkRpt_Pos_Sale.Checked = dt.Rows(0).Item("Rpt_Sale")
                    chkRpt_Pos_Purchase.Checked = dt.Rows(0).Item("Rpt_Purchase")
                    chkRpt_Pos_Remain.Checked = dt.Rows(0).Item("Rpt_Remain")
                    chkRpt_Pos_Refund.Checked = dt.Rows(0).Item("Rpt_Refund")
                    chkRpt_Pos_Return.Checked = dt.Rows(0).Item("Rpt_Return")

                    chkRpt_Pos_Tran.Checked = dt.Rows(0).Item("Rpt_Tran")
                    chkRpt_Pos_Used.Checked = dt.Rows(0).Item("Rpt_Used")
                    chkRpt_Pos_Dmg.Checked = dt.Rows(0).Item("Rpt_Dmg")
                    chkRpt_Pos_ExpSt.Checked = dt.Rows(0).Item("Rpt_ExpStk")
                    chkRpt_Pos_Deli.Checked = dt.Rows(0).Item("Rpt_Deli")
                Else
                    MsgBox("Invalid!")
                End If
            Else
                MsgBox("Invalid!")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Public Sub loadUper()
        Try
            Dim dt As DataTable
            dt = Api_DtTable("http://" & ApiUrl & "/api/Setting/loadDGV_Permission/" & DbName & "/" & RegKey)
            With Dgv_Permission
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 4
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "UserName"
                    .Columns(2).DataPropertyName = "Pwd"
                    .Columns(3).DataPropertyName = "AID"
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                End If
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        txtCName.Text = UnUsedRemove(txtCName.Text)
        txtPwd.Text = UnUsedRemove(txtPwd.Text)
        If txtCName.Text = "" Then
            MsgBox("Fill user name!")
            Exit Sub
        End If
        If txtPwd.Text = "" Then
            MsgBox("Fill Password!")
            Exit Sub
        End If

        Dim jsonObject As New JObject()
        jsonObject("AID") = AID.Text
        jsonObject("UserName") = txtCName.Text
        jsonObject("PWD") = txtPwd.Text
        jsonObject("rKey") = RegKey

        jsonObject("s_Sale") = chkToStr(ChkSale_Sale.Checked)
        jsonObject("s_EdPrice") = chkToStr(ChkSale_EditSale.Checked)
        jsonObject("s_Tran") = chkToStr(ChkSale_Trans.Checked)
        jsonObject("s_Used") = chkToStr(ChkSale_Used.Checked)
        jsonObject("s_Dmg") = chkToStr(ChkSale_Dmage.Checked)
        jsonObject("s_RePrint") = chkToStr(ChkSale_rePrint.Checked)
        jsonObject("s_Refund") = chkToStr(ChkSale_Refund.Checked)
        jsonObject("s_EdCB") = chkToStr(ChkSale_EdCashBank.Checked)
        jsonObject("s_EdStaff") = chkToStr(ChkSale_EdStaff.Checked)
        jsonObject("s_pikDeli") = chkToStr(ChkSale_pDeli.Checked)
        jsonObject("s_RemDeli") = chkToStr(ChkSale_rmDeli.Checked)

        jsonObject("p_Purchase") = chkToStr(chkPur_Purchase.Checked)
        jsonObject("p_Return") = chkToStr(chkPur_Return.Checked)
        jsonObject("p_EdCB") = chkToStr(chkPur_EdCashBank.Checked)
        jsonObject("p_EdStaff") = chkToStr(chkPur_EdStaff.Checked)

        jsonObject("stk_Stock") = chkToStr(chkStock_Stock.Checked)
        jsonObject("stk_Price") = chkToStr(chkStock_SPrice.Checked)
        jsonObject("stk_Lgr") = chkToStr(chkStock_StLgr.Checked)
        jsonObject("stk_History") = chkToStr(chkStock_StHty.Checked)

        jsonObject("Acc_CB") = chkToStr(chkAc_CB.Checked)
        jsonObject("Acc_Lgr") = chkToStr(chkAc_Lgr.Checked)
        jsonObject("Acc_Credit") = chkToStr(chkAc_Credit.Checked)
        jsonObject("Acc_CA") = chkToStr(chkAc_CA.Checked)

        jsonObject("Sett_Info") = chkToStr(chkSet_Info.Checked)
        jsonObject("Sett_Permit") = chkToStr(chkSet_Per.Checked)
        jsonObject("Sett_Log") = chkToStr(chkSet_Log.Checked)
        jsonObject("Sett_Ptr") = chkToStr(chkSet_Ptr.Checked)

        jsonObject("Rpt_Tri") = chkToStr(chkRpt_Ac_Tri.Checked)
        jsonObject("Rpt_PL") = chkToStr(chkRpt_Ac_PL.Checked)
        jsonObject("Rpt_Balance") = chkToStr(chkRpt_Ac_Balance.Checked)
        jsonObject("Rpt_CF") = chkToStr(chkRpt_Ac_CF.Checked)

        jsonObject("Rpt_Sale") = chkToStr(chkRpt_Pos_Sale.Checked)
        jsonObject("Rpt_Purchase") = chkToStr(chkRpt_Pos_Purchase.Checked)
        jsonObject("Rpt_Remain") = chkToStr(chkRpt_Pos_Remain.Checked)
        jsonObject("Rpt_Refund") = chkToStr(chkRpt_Pos_Refund.Checked)
        jsonObject("Rpt_Return") = chkToStr(chkRpt_Pos_Return.Checked)

        jsonObject("Rpt_Tran") = chkToStr(chkRpt_Pos_Tran.Checked)
        jsonObject("Rpt_Used") = chkToStr(chkRpt_Pos_Used.Checked)
        jsonObject("Rpt_Dmg") = chkToStr(chkRpt_Pos_Dmg.Checked)
        jsonObject("Rpt_ExpStk") = chkToStr(chkRpt_Pos_ExpSt.Checked)
        jsonObject("Rpt_Deli") = chkToStr(chkRpt_Pos_Deli.Checked)

        jsonObject("RegAcNo") = RegAcNo
        Dim jsonToSend As String = jsonObject.ToString()
        Dim responseDict As Dictionary(Of String, Object) = PostJsonToApi("Setting/AddUpdTblLogin", jsonToSend)
        If responseDict.ContainsKey("message") Then
            If responseDict("std") = 0 Then
                loadUper()
                txtClrs()
            End If
            MsgBox(responseDict("message").ToString)
        End If
    End Sub
    Private Function chkToStr(ByVal t As Boolean) As String
        If t Then
            Return "1"
        Else
            Return "0"
        End If
    End Function
    '    Dim M_ As String = ""
    '    If AID.Text = "" Then

    '        M_ = M_ & "IF NOT EXISTS (SELECT Top(1) UserName FROM TblLogin"
    '        M_ = M_ & " WHERE UserName = N'" & txtCName.Text & "' AND rKey= '" & RegKey & "') BEGIN INSERT INTO TblLogin (UserName,PWD,rKey,"
    '        M_ = M_ & "s_Sale,s_EdPrice,s_Tran,s_Used,s_Dmg,s_RePrint,s_Refund,s_EdCB,s_EdStaff,s_pikDeli,s_RemDeli,"
    '        M_ = M_ & "p_Purchase,p_Return,p_EdCB,p_EdStaff,"
    '        M_ = M_ & "stk_Stock,stk_Price,stk_Lgr,stk_History,"
    '        M_ = M_ & "Acc_CB,Acc_Lgr,Acc_Credit,Acc_CA,"
    '        M_ = M_ & "Sett_Info,Sett_Permit,Sett_Log,Sett_Ptr"
    '        M_ = M_ & "Rpt_Tri,Rpt_PL,Rpt_Balance,Rpt_CF,Rpt_Sale,Rpt_Purchase,Rpt_Remain,Rpt_Refund,Rpt_Return,Rpt_Tran,Rpt_Used,Rpt_Dmg,Rpt_ExpStk,Rpt_Deli) values (N'"
    '        M_ = M_ & txtCName.Text & "',N'" & txtPwd.Text & "','" & RegKey & "','" & ChkSale_Sale.CheckState & "','" & ChkSale_EditSale.CheckState & "','" & ChkSale_Trans.CheckState & "','" & ChkSale_Used.CheckState & "','"
    '        M_ = M_ & ChkSale_Dmage.CheckState & "','" & ChkSale_rePrint.CheckState & "','" & ChkSale_Refund.CheckState & "','" & ChkSale_EdCashBank.CheckState & "','" & ChkSale_EdStaff.CheckState & "','" & ChkSale_pDeli.CheckState & "','" & ChkSale_rmDeli.CheckState & "','"
    '        M_ = M_ & chkRtn_Edit.CheckState & "','" & chkRtn_Rcd.CheckState & "','" & chkInOut.CheckState & "','" & chkInOut_In.CheckState & "','" & chkInOut_Out.CheckState & "','" & chkInOut_Fix.CheckState & "','"
    '        M_ = M_ & chkReport.CheckState & "','" & chkBalance_SP.CheckState & "','" & chkBalance_CS.CheckState & "','" & chkBalance_IO.CheckState & "','" & chkBalance_PL.CheckState & "','"
    '        M_ = M_ & chkSetting.CheckState & "','" & ChkSale_rePrint.CheckState & "','" & ChkSale_EditSale.CheckState & "','"
    '        M_ = M_ & chkB_SP_S.CheckState & "','" & chkB_SP_P.CheckState & "','" & chkB_SP_St.CheckState & "','" & chkB_CS_C.CheckState & "','" & chkB_CS_S.CheckState & "','"
    '        M_ = M_ & chkB_IO_In.CheckState & "','" & chkB_IO_Out.CheckState & "','" & chkB_PL_PL.CheckState & "','" & chkB_PL_BL.CheckState & "','"
    '        M_ = M_ & chkSet_Info.CheckState & "','" & chkSet_Ac.CheckState & "','" & chkSet_Add.CheckState & "','" & chkSet_Ptr.CheckState & "','"
    '        M_ = M_ & chkSet_Log.CheckState & "','" & chkSet_Log.CheckState & "','" & chkSet_Per.CheckState & "','" & ChkSCInOut.CheckState & "','" & chkB_SP_S_Prt.CheckState & "') End;"
    '    Else
    '        M_ = M_ & "Update TblLogin Set UserName = N'" & txtCName.Text & "',PWD = N'" & txtPwd.Text & "',p_Sale = '" & ChkSale.CheckState & "',ps_Sale = '" & ChkSale_Sale.CheckState & "',ps_Draft = '" & ChkSale_Draft.CheckState & "',ps_Transfer = '" & ChkSale_Trans.CheckState & "',"
    '        M_ = M_ & "p_Purchase = '" & chkPurchase.CheckState & "',pp_Purchase = '" & chkPur_Purchase.CheckState & "',pp_Draft = '" & chkPur_Draft.CheckState & "',pp_Supplier = '" & chkPur_Sup.CheckState & "',p_Return = '" & chkRtn.CheckState & "',pr_Sale = '" & chkRtn_Sale.CheckState
    '        M_ = M_ & "',pr_Purchase = '" & chkRtn_Pur.CheckState & "',pr_Edit = '" & chkRtn_Edit.CheckState & "',pr_Record = '" & chkRtn_Rcd.CheckState & "',"
    '        M_ = M_ & "p_InOut = '" & chkInOut.CheckState & "',pio_In = '" & chkInOut_In.CheckState & "',pio_Out = '" & chkInOut_Out.CheckState & "',pio_Fix = '" & chkInOut_Fix.CheckState & "',p_Balance = '" & chkReport.CheckState & "',pb_SP = '" & chkBalance_SP.CheckState
    '        M_ = M_ & "',pb_CS = '" & chkBalance_CS.CheckState & "',pb_IO = '" & chkBalance_IO.CheckState & "',pb_PL = '" & chkBalance_PL.CheckState & "',p_Setting = '" & chkSetting.CheckState & "',ps_rePrint = '" & ChkSale_rePrint.CheckState & "',"
    '        M_ = M_ & "ps_EdSale = '" & ChkSale_EditSale.CheckState & "',pb_SP_S = '" & chkB_SP_S.CheckState & "',pb_SP_P = '" & chkB_SP_P.CheckState & "',pb_SP_St = '" & chkB_SP_St.CheckState & "',"
    '        M_ = M_ & "pb_CS_C = '" & chkB_CS_C.CheckState & "',pb_CS_S = '" & chkB_CS_S.CheckState & "',pb_IO_In = '" & chkB_IO_In.CheckState & "',pb_IO_Out = '" & chkB_IO_Out.CheckState & "',"
    '        M_ = M_ & "pb_PL_PL = '" & chkB_PL_PL.CheckState & "',pb_PL_BL = '" & chkB_PL_BL.CheckState & "',"
    '        M_ = M_ & "p_Set_Info = '" & chkSet_Info.CheckState & "',p_Set_Ac = '" & chkSet_Ac.CheckState & "',p_Set_Add = '" & chkSet_Add.CheckState & "',p_Set_Ptr = '" & chkSet_Ptr.CheckState & "',"
    '        M_ = M_ & "p_Set_Log = '" & chkSet_Log.CheckState & "',p_Set_Paid = '" & chkSet_Log.CheckState & "',p_Set_Per = '" & chkSet_Per.CheckState
    '        M_ = M_ & "',p_SC_IO = '" & ChkSCInOut.CheckState & "',pb_SP_S_Prt = '" & chkB_SP_S_Prt.CheckState & "' Where AID = '" & AID.Text & "' and rKey = '" & RegKey & "';"
    '    End If
    '    If M_ <> "" Then
    '        'If CreateTBL(M_) = True Then
    '        '    loadUper()
    '        '    txtClrs()
    '        'Else
    '        '    MsgBox("Fail!")
    '        'End If
    '    End If
    'End Sub
    Private Sub MenuStrip2_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip2.MouseLeave
        MenuStrip2.Hide()
    End Sub
    Private Sub MenuStrip2_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip2.Paint
        Form_Gradient(Me.MenuStrip2, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub DataGridView2_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles DgvPermission.MouseClick
        Try
            If DgvPermission.Rows.Count > 1 Then
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = DgvPermission.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = DgvPermission.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = DgvPermission.HitTest(e.X, e.Y)
                    If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                        MenuStrip2.Location = New Point(e.X + DgvPermission.Location.X, e.Y + 310)
                        MenuStrip2.Show()
                    End If
                End If
            End If
            '     End If
        Catch ex As Exception
            MsgBox("Invalid Edit!")
        End Try
    End Sub

    Private Sub btnPermission_Click(sender As Object, e As EventArgs) Handles btnPermission.Click
        btnPermission.ForeColor = Color.Orange
        btnAccount.ForeColor = Color.White
        PnlPermission.Visible = True
        PnlAccount.Visible = False
        loadUper()
    End Sub

    Private Sub btnAccount_Click(sender As Object, e As EventArgs) Handles btnAccount.Click
        btnPermission.ForeColor = Color.White
        btnAccount.ForeColor = Color.Orange
        PnlPermission.Visible = False
        PnlAccount.Visible = True
        loadAccount()
    End Sub
    'End Permission
End Class
