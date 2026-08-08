Imports System.Data.SQLite
Imports System.Security.Cryptography
Imports Newtonsoft.Json.Linq

Public Class UCPermission
    Dim uName As String
    Dim aid As String
    Public Shared Dgv_Acc As DataGridView
    Public Sub LoadIni()
        uName = ""
        aid = ""
        Dgv_Acc = Me.DgvDetails
        loadUper()

        LoadShop(Store_Table)

        pnlWallet.Controls.Clear()
    End Sub
    Private Sub LoadShop(dt As DataTable)

        pnlShop.Controls.Clear()
        pnlShop.AutoScroll = True

        Const ItemWidth As Integer = 170
        Const ItemHeight As Integer = 37
        Const MarginX As Integer = 8
        Const MarginY As Integer = 8
        Const StartLeft As Integer = 29
        Const StartTop As Integer = 11
        Dim Col As Integer = 0
        Dim Row As Integer = 0
        Dim i As Integer = 1

        For Each dr As DataRow In dt.Rows
            Dim lbl As New CheckBox
            With lbl

                .Name = "Slt" & i
                If dr("Store").ToString = "" Then
                    .Text = "All"
                Else
                    .Text = dr("Store").ToString
                End If
                .Tag = dr("Store").ToString

                .Width = ItemWidth
                .Height = ItemHeight
                .AutoSize = False
                '==========================
                .Left = StartLeft + (Col * (ItemWidth + MarginX))
                .Top = StartTop + (Row * (ItemHeight + MarginY))
                '.TextAlign = ContentAlignment.MiddleCenter
                .Cursor = Cursors.Hand
                lbl.Checked = False
                .Font = New Font("Pyidaungsu", 13, FontStyle.Regular)
            End With
            'AddHandler lbl.Click, AddressOf Shop_Click
            pnlShop.Controls.Add(lbl)
            i += 1
            '==========================
            Col += 1
            If Col = 1 Then '4
                Col = 0
                Row += 1
            End If
        Next
    End Sub

    'Private Sub Shop_Click(sender As Object, e As EventArgs)
    '    'အားလုံးကို Normal ပြန်လုပ်
    '    For Each ctl As Control In pnlShop.Controls
    '        If TypeOf ctl Is Label Then
    '            ctl.BackColor = Color.White 'FromArgb(230, 230, 230)
    '            ctl.ForeColor = Color.Black
    '        End If
    '    Next
    '    'Click လုပ်ထားတာကို Selected
    '    Dim lbl As Label = CType(sender, Label)
    '    lbl.BackColor = Color.FromArgb(26, 92, 107)
    '    lbl.ForeColor = Color.White
    'End Sub
    'Private Sub DgvDesign_White(ByVal dgv As DataGridView)
    '    With dgv
    '        .RowTemplate.Height = 38
    '        .BorderStyle = BorderStyle.None
    '        .DefaultCellStyle.Font = Ft11
    '        .ColumnHeadersDefaultCellStyle.Font = Ft11

    '        .ColumnHeadersDefaultCellStyle.BackColor = Color.White '  Color.FromArgb(125, 125, 125)
    '        .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White '  Color.FromArgb(125, 125, 125)
    '        .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(91, 91, 91) ' Color.White ' Color.FromArgb(125, 125, 125)
    '        .ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(91, 91, 91) ' Color.White

    '        .AlternatingRowsDefaultCellStyle.BackColor = Color.White ' Color.FromArgb(247, 247, 247) '  Color.WhiteSmoke

    '        .GridColor = Color.FromArgb(190, 190, 190)
    '        .DefaultCellStyle.BackColor = Color.White ' Color.FromArgb(247, 247, 247) 'Color.FromArgb(218, 218, 218)
    '        .DefaultCellStyle.ForeColor = Color.Black
    '        .DefaultCellStyle.SelectionBackColor = Color.White ' Color.FromArgb(247, 247, 247) ' Color.FromArgb(212, 228, 243)
    '        .DefaultCellStyle.SelectionForeColor = Color.Black
    '    End With
    'End Sub
    Private Sub DesignDGV(ByVal dgv As DataGridView)
        With dgv
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft14
            .ColumnHeadersDefaultCellStyle.Font = Ft14
            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.Black

            .AlternatingRowsDefaultCellStyle.BackColor = Color.White ' Color.FromArgb(247, 247, 247) ' Color.WhiteSmoke

            .GridColor = Color.FromArgb(190, 190, 190)
            .DefaultCellStyle.BackColor = Color.White 'Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(250, 250, 250)  'Color.WhiteSmoke ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
            .RowTemplate.Height = 68
        End With
    End Sub
    Private Sub UCPermission_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(DgvDetails)
    End Sub
    Private Function getStore() As String
        Dim ShopName As String = ""
        For Each ctl As Control In pnlShop.Controls
            If TypeOf ctl Is CheckBox Then
                If ctl.BackColor = Color.FromArgb(26, 92, 107) Then
                    ShopName = ctl.Text
                    Exit For
                End If
            End If
        Next
        If ShopName = "" Then ShopName = "All"
        Return ShopName
    End Function

    Private Function chkToStr(ByVal t As Boolean) As String
        If t Then
            Return "1"
        Else
            Return "0"
        End If
    End Function
    Public Async Sub loadUper()
        Try
            Dgv_Acc.Rows.Clear()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            dt = Await Api_DtTable(HttpPrefix & "/api/Setting/load_Permission_2/" & DbName & "/" & RegKey)
            Me.Cursor = Cursors.Arrow
            Dim k As Integer = 0
            If dt.Rows().Count > 0 Then
                For j As Integer = 0 To dt.Rows().Count - 1
                    If isOwnerAccount(dt.Rows(j).Item("UserName").ToString) = False Then
                        Dgv_Acc.Rows.Add()
                        With dt.Rows(j)
                            Dgv_Acc.Rows(k).Cells(0).Value = k + 1
                            Dgv_Acc.Rows(k).Cells(1).Value = .Item("UserName").ToString
                            Dgv_Acc.Rows(k).Cells(2).Value = .Item("Pwd").ToString
                            Dgv_Acc.Rows(k).Cells(3).Value = .Item("PrttStore").ToString
                            Dgv_Acc.Rows(k).Cells(4).Value = .Item("PrttCashAcc").ToString
                            Dgv_Acc.Rows(k).Cells(6).Value = .Item("AID").ToString
                        End With
                        k += 1
                    End If
                Next
                Dgv_Acc.DefaultCellStyle.WrapMode = DataGridViewTriState.True
                Dgv_Acc.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
            End If
            'End With
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    Private Sub txtClrs()
        GrSale(False)
        GrPurchase(False)
        GrAccount(False)
        GrStock(False)
        GrSetting(False)
        GrReport(False)
        GrReportAcc(False)
        uName = ""
        aid = ""
        txtLoginAcc.Text = ""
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
        ChkSale_pPrice.Checked = std
        ChkSale_SaleCancel.Checked = std
        ChkSale_PlaneVouPrint.Checked = std
    End Sub
    Private Sub GrPurchase(ByVal std As Boolean)
        chkPur_Purchase.Checked = std
        chkPur_Return.Checked = std
        chkPur_EdCashBank.Checked = std
        chkPur_EdStaff.Checked = std
    End Sub
    Private Sub GrAccount(ByVal std As Boolean)
        chkAc_CB.Checked = std
        'chkAc_Lgr.Checked = std
        chkAc_Credit.Checked = std
        chkAc_BankIn.Checked = std
        chkAc_BankOut.Checked = std
        chkRpt_Ac_Tri.Checked = std
    End Sub
    Private Sub GrStock(ByVal std As Boolean)
        chkStock_Stock.Checked = std
        chkStock_SPrice.Checked = std
        chkStock_StLgr.Checked = std
        chkStock_StHty.Checked = std
    End Sub
    Private Sub GrReportAcc(ByVal std As Boolean)
        'chkRpt_Ac_Tri.Checked = std
        chkRpt_Ac_PL.Checked = std
        chkRpt_Ac_Balance.Checked = std
        chkRpt_Ac_CF.Checked = std
        chkAc_Lgr.Checked = std
    End Sub
    Private Sub GrReport(ByVal std As Boolean)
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
        chkAc_CA.Checked = std
    End Sub
    Private Sub DgvDetailsCellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DgvDetails.CellFormatting
        If e.RowIndex < 0 Then Exit Sub
        If DgvDetails.Columns(e.ColumnIndex).Name = "Column3" Then
            e.Value = My.Resources.Resources.Edit_Dgv
            e.FormattingApplied = True
        End If
    End Sub
    'Private Sub DgvDetails_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvDetails.CellClick
    '    Try
    '        If e.RowIndex < 0 Then Exit Sub
    '        If DgvDetails.Columns(e.ColumnIndex).Name = "Column3" Then
    '            If isOwnerAccount(DgvDetails.CurrentRow.Cells(1).Value.ToString) Then
    '                MsgBox("Owner account ကို ပြင်မရပါ။")
    '                Exit Sub
    '            End If
    '            Dim a_ As Integer = ChangeNumber(DgvDetails.CurrentRow.Cells(6).Value.ToString)
    '            If a_ > 0 Then
    '                With FrmChangeAccountPwd
    '                    .AID.Text = a_
    '                    .txtName.Text = DgvDetails.CurrentRow.Cells(1).Value.ToString
    '                    .txtPwd.Text = DgvDetails.CurrentRow.Cells(2).Value.ToString
    '                    .txtStoreList.Text = DgvDetails.CurrentRow.Cells(3).Value.ToString
    '                    .txtAccList.Text = DgvDetails.CurrentRow.Cells(4).Value.ToString
    '                    .ShowDialog()
    '                End With
    '            Else
    '                MsgBox("Invalid!")
    '            End If
    '        End If
    '    Catch ex As Exception
    '        MsgBox(ex.Message)
    '    End Try
    'End Sub
    Private Sub DgvDetails_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvDetails.CellClick
        Try
            If e.RowIndex < 0 Then Exit Sub
            If DgvDetails.Columns(e.ColumnIndex).Name = "Column3" Then
                If isOwnerAccount(DgvDetails.CurrentRow.Cells(1).Value.ToString) Then
                    MsgBox("Owner account ကို ပြင်မရပါ။")
                    Exit Sub
                End If
                Dim a_ As Integer = ChangeNumber(DgvDetails.CurrentRow.Cells(6).Value.ToString)
                If a_ > 0 Then
                    EdPerm()
                    'With FrmChangeAccountPwd
                    '    .AID.Text = a_
                    '    .txtName.Text = DgvDetails.CurrentRow.Cells(1).Value.ToString
                    '    .txtPwd.Text = DgvDetails.CurrentRow.Cells(2).Value.ToString
                    '    .txtStoreList.Text = DgvDetails.CurrentRow.Cells(3).Value.ToString
                    '    .txtAccList.Text = DgvDetails.CurrentRow.Cells(4).Value.ToString
                    '    .ShowDialog()
                    'End With
                Else
                    MsgBox("Invalid!")
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Async Sub EdPerm()
        Try
            If isOwnerAccount(DgvDetails.CurrentRow.Cells(1).Value.ToString) Then
                MsgBox("Owner account ကို ပြင်မရပါ။")
                Exit Sub
            End If
            txtClrs()
            Dim a_ As Integer = ChangeNumber(DgvDetails.CurrentRow.Cells(6).Value.ToString)
            If a_ > 0 Then
                Dim dt As DataTable
                Me.Cursor = Cursors.WaitCursor
                dt = Await Api_DtTable(HttpPrefix & "/api/Setting/Edit_Permission/" & DbName & "/" & RegKey & "/" & a_)
                Me.Cursor = Cursors.Arrow
                If dt.Rows().Count > 0 Then
                    uName = dt.Rows(0).Item("UserName")
                    aid = a_
                    'UserName, Pwd
                    txtPwd.Text = dt.Rows(0).Item("Pwd")
                    txtLoginAcc.Text = dt.Rows(0).Item("UserName")
                    LoadPreviousStore(dt.Rows(0).Item("PrttStore"))
                    LoadStoreFromCashAcc(dt.Rows(0).Item("PrttStore"), dt.Rows(0).Item("PrttCashAcc"))
                    'StoreList -> dt.Rows(0).Item("PrttStore") 'Main Store£Shop 3
                    'AccList -> dt.Rows(0).Item("PrttCashAcc")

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
                    ChkSale_pPrice.Checked = dt.Rows(0).Item("s_pPrice")

                    ChkSale_SaleCancel.Checked = dt.Rows(0).Item("s_SaleCancel")
                    ChkSale_PlaneVouPrint.Checked = dt.Rows(0).Item("s_PlaneVouPrint")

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
                    chkAc_BankIn.Checked = dt.Rows(0).Item("Acc_CB_BankIn") 'New
                    chkAc_BankOut.Checked = dt.Rows(0).Item("Acc_CB_BankOut")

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
            Me.Cursor = Cursors.Arrow
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub LoadPreviousStore(ByVal stores As String)
        Dim checkBoxes = pnlShop.Controls.OfType(Of CheckBox)()
        If String.IsNullOrWhiteSpace(stores) Then
            For Each chk As CheckBox In checkBoxes
                chk.Checked = True
            Next
            Exit Sub
        End If
        'အားလုံးကို Uncheck အရင်လုပ်မယ်
        For Each chk As CheckBox In checkBoxes
            chk.Checked = False
        Next
        'ဥပမာ: Main Store£Shop 3
        Dim storeList() As String = stores.Split(New Char() {"£"c}, StringSplitOptions.RemoveEmptyEntries)
        For Each storeName As String In storeList
            CheckBySingleStore(storeName)
        Next
    End Sub
    Private Sub CheckBySingleStore(ByVal storeName As String)
        For Each chk As CheckBox In pnlShop.Controls.OfType(Of CheckBox)()
            If String.Equals(chk.Text, storeName, StringComparison.OrdinalIgnoreCase) Then
                chk.Checked = True
                Exit For
            End If
        Next
    End Sub

    'Private Sub LoadStoreFromCashAcc(ByVal stores As String, ByVal previous_CA As String) ' Store အောက်က Cash Account တွေ ကို Load လုပ်တာ 
    '    Dim filter_ As String = "IN ("
    '    If stores <> "" Then
    '        Dim st() As String = stores.Split(New String() {"£"}, StringSplitOptions.None)
    '        For i As Integer = 0 To st.Count - 1
    '            filter_ = filter_ & "'" & st(i) & "'"
    '            If i <> st.Count - 1 Then
    '                filter_ = filter_ & ","
    '            End If
    '        Next
    '        LoadWallet(Get_CashAccountDataTable(filter_ & ")"))
    '    End If
    '    '===================== Load Previous CashAccount
    '    Dim checkBoxes = pnlWallet.Controls.OfType(Of CheckBox)()
    '    If String.IsNullOrWhiteSpace(previous_CA) Then
    '        For Each chk As CheckBox In checkBoxes
    '            chk.Checked = True
    '        Next
    '        Exit Sub
    '    End If
    '    'အားလုံးကို Uncheck အရင်လုပ်မယ်
    '    For Each chk As CheckBox In checkBoxes
    '        chk.Checked = False
    '    Next
    '    'ဥပမာ: Main Store£Shop 3
    '    Dim previous_CA_List() As String = previous_CA.Split(New Char() {"£"c}, StringSplitOptions.RemoveEmptyEntries)
    '    For Each CA_Name As String In previous_CA_List
    '        CheckBySingleCA(CA_Name)
    '    Next
    'End Sub
    'Private Sub CheckBySingleCA(ByVal CaName As String)
    '    For Each chk As CheckBox In pnlWallet.Controls.OfType(Of CheckBox)()
    '        If String.Equals(chk.Text, CaName, StringComparison.OrdinalIgnoreCase) Then
    '            chk.Checked = True
    '            Exit For
    '        End If
    '    Next
    'End Sub
    'Private Function Get_CashAccountDataTable(ByVal Store As String) As DataTable
    '    Try
    '        Dim dt As DataTable
    '        Dim ds As New DataSet
    '        Dim qry As String = "SELECT CashAccount From TblCashAccount Where Store " & Store
    '        Dim da As SQLiteDataAdapter
    '        da = New SQLiteDataAdapter(qry, con_off)
    '        da.Fill(ds, "E")
    '        dt = ds.Tables("E")
    '        Return dt
    '    Catch ex As Exception
    '        Return Nothing
    '    End Try
    'End Function
    'Private Sub LoadWallet(dt As DataTable)

    '    pnlWallet.Controls.Clear()
    '    pnlWallet.AutoScroll = True

    '    Const ItemWidth As Integer = 170
    '    Const ItemHeight As Integer = 37
    '    Const MarginX As Integer = 8
    '    Const MarginY As Integer = 8
    '    Const StartLeft As Integer = 29
    '    Const StartTop As Integer = 11
    '    Dim Col As Integer = 0
    '    Dim Row As Integer = 0
    '    Dim i As Integer = 1

    '    For Each dr As DataRow In dt.Rows
    '        Dim lbl As New CheckBox
    '        With lbl
    '            .Name = "Slt" & i
    '            .Text = dr("CashAccount").ToString
    '            .Tag = dr("CashAccount").ToString

    '            .Width = ItemWidth
    '            .Height = ItemHeight
    '            .AutoSize = False
    '            '==========================
    '            .Left = StartLeft + (Col * (ItemWidth + MarginX))
    '            .Top = StartTop + (Row * (ItemHeight + MarginY))
    '            '.TextAlign = ContentAlignment.MiddleCenter
    '            .Cursor = Cursors.Hand
    '            lbl.Checked = False
    '            .Font = New Font("Pyidaungsu", 13, FontStyle.Regular)
    '        End With
    '        'AddHandler lbl.Click, AddressOf Shop_Click
    '        pnlWallet.Controls.Add(lbl)
    '        i += 1
    '        '==========================
    '        Col += 1
    '        If Col = 1 Then '4
    '            Col = 0
    '            Row += 1
    '        End If
    '    Next
    'End Sub




    'Private Sub DgvDetails_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvDetails.CellDoubleClick
    '    If e.RowIndex < 0 Then Exit Sub
    '    Try
    '        EdPerm()
    '    Catch ex As Exception

    '    End Try
    'End Sub

    Private Sub LoadStoreFromCashAcc(ByVal stores As String, ByVal previousCA As String)
        'အရင် Wallet Controls တွေကို ရှင်းမယ်
        pnlWallet.Controls.Clear()

        'Store List ပြုလုပ်မယ်
        Dim storeList As List(Of String) = If(stores, String.Empty).Split(New Char() {"£"c}, StringSplitOptions.RemoveEmptyEntries).
            Select(Function(x) x).Where(Function(x) x <> String.Empty).Distinct(StringComparer.OrdinalIgnoreCase).ToList()

        'Store မရှိရင် Cash Account မတင်တော့ဘူး
        'If storeList.Count = 0 Then
        '    Exit Sub
        'End If

        'Store တွေရဲ့ Cash Account တွေကို Load လုပ်မယ်
        Dim cashAccountDT As DataTable = GetCashAccountDataTable(storeList)
        LoadWallet(cashAccountDT)

        'Previous Cash Account မရှိရင် အားလုံး Check လုပ်မယ်
        If String.IsNullOrWhiteSpace(previousCA) Then
            For Each chk As CheckBox In pnlWallet.Controls.OfType(Of CheckBox)()
                chk.Checked = True
            Next
            Exit Sub
        End If
        'Previous Cash Account List
        Dim previousAccountList As New HashSet(Of String)(previousCA.Split(New Char() {"£"c},
                  StringSplitOptions.RemoveEmptyEntries).Select(Function(x) x), StringComparer.OrdinalIgnoreCase)

        'သိမ်းထားတဲ့ Cash Account များကိုသာ Check လုပ်မယ်
        For Each chk As CheckBox In
            pnlWallet.Controls.OfType(Of CheckBox)()
            chk.Checked = previousAccountList.Contains(chk.Text)
        Next

    End Sub
    Private Function GetCashAccountDataTable(ByVal stores As List(Of String)) As DataTable
        Dim dt As New DataTable()
        Try
            Using cmd As New SQLiteCommand()
                cmd.Connection = con_off
                If stores Is Nothing OrElse stores.Count = 0 Then
                    'stores = "" ဆိုရင် All Store / All Cash Account
                    cmd.CommandText = "SELECT DISTINCT [CashAccount] FROM [TblCashAccount] " &
                    "WHERE IFNULL([CashAccount], '') <> '' ORDER BY [CashAccount]"
                Else

                    Dim parameterNames As New List(Of String)
                    For i As Integer = 0 To stores.Count - 1
                        Dim parameterName As String = "@Store" & i
                        parameterNames.Add(parameterName)
                        cmd.Parameters.AddWithValue(parameterName, stores(i))
                    Next

                    cmd.CommandText = "SELECT DISTINCT [CashAccount] FROM [TblCashAccount] " &
                    "WHERE [Store] IN (" & String.Join(",", parameterNames) & ") " &
                    "AND IFNULL([CashAccount], '') <> '' ORDER BY [CashAccount]"
                End If

                Using da As New SQLiteDataAdapter(cmd)
                    da.Fill(dt)
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show(
            ex.Message,
            "Load Cash Account Error",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error
        )
        End Try

        Return dt

    End Function
    Private Sub LoadWallet(ByVal dt As DataTable)
        pnlWallet.Controls.Clear()
        pnlWallet.AutoScroll = True

        If dt Is Nothing OrElse
           Not dt.Columns.Contains("CashAccount") Then
            Exit Sub
        End If

        Const ItemWidth As Integer = 170
        Const ItemHeight As Integer = 37
        Const MarginX As Integer = 8
        Const MarginY As Integer = 8
        Const StartLeft As Integer = 29
        Const StartTop As Integer = 11

        Const ColumnCount As Integer = 1

        Dim col As Integer = 0
        Dim row As Integer = 0
        Dim index As Integer = 1

        For Each dr As DataRow In dt.Rows
            Dim accountName As String = Convert.ToString(dr("CashAccount")).Trim()

            If accountName = String.Empty Then
                Continue For
            End If

            Dim chk As New CheckBox()
            With chk
                .Name = "Slt" & index
                .Text = accountName
                .Tag = accountName

                .Width = ItemWidth
                .Height = ItemHeight
                .AutoSize = False

                .Left = StartLeft + (col * (ItemWidth + MarginX))
                .Top = StartTop + (row * (ItemHeight + MarginY))

                .Cursor = Cursors.Hand
                .Checked = False
                .Font = New Font("Pyidaungsu", 13, FontStyle.Regular)
            End With

            pnlWallet.Controls.Add(chk)
            index += 1
            col += 1
            If col >= ColumnCount Then
                col = 0
                row += 1
            End If
        Next
    End Sub

    'Update

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        'txtCName.Text = UnUsedRemove(txtCName.Text)
        txtPwd.Text = UnUsedRemove(txtPwd.Text)
        If uName = "" Then
            MsgBox("Select Account!")
            Exit Sub
        End If
        If txtPwd.Text = "" Then
            MsgBox("Fill Password!")
            Exit Sub
        End If

        Dim jsonObject As New JObject()
        jsonObject("AID") = aid
        jsonObject("UserName") = uName
        jsonObject("rKey") = RegKey

        jsonObject("PWD") = txtPwd.Text
        jsonObject("PrttStore") = GetUpdateStore()
        jsonObject("PrttCashAcc") = GetUpdateCashAccount()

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
        jsonObject("s_pPrice") = chkToStr(ChkSale_pPrice.Checked)

        jsonObject("s_SaleCancel") = chkToStr(ChkSale_SaleCancel.Checked)
        jsonObject("s_PlaneVouPrint") = chkToStr(ChkSale_PlaneVouPrint.Checked)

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
        jsonObject("Acc_CB_BankIn") = chkToStr(chkAc_BankIn.Checked)
        jsonObject("Acc_CB_BankOut") = chkToStr(chkAc_BankOut.Checked)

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
        Dim responseDict As Dictionary(Of String, Object) = PostJsonToApi("Setting/UpdatePermission_2026", jsonToSend)
        If responseDict.ContainsKey("message") Then
            If responseDict("std") = 0 Then
                loadUper()
                txtClrs()
            End If
            MsgBox(responseDict("message").ToString)
        End If
    End Sub
    Private Function GetUpdateStore() As String
        Dim checkBoxes As List(Of CheckBox) = pnlShop.Controls.OfType(Of CheckBox)().ToList()
        Dim checkedStores As List(Of String) = checkBoxes.Where(Function(chk) chk.Checked).
        Select(Function(chk) chk.Text.Trim()).Where(Function(storeName) storeName <> "").ToList()

        'CheckBox မရှိခြင်း၊ အားလုံး Unchecked သို့မဟုတ် အားလုံး Checked
        If checkedStores.Count = 0 OrElse
       checkedStores.Count = checkBoxes.Count Then
            Return ""
        End If
        Return String.Join("£", checkedStores)
    End Function
    Private Function GetUpdateCashAccount() As String
        Dim checkBoxes As List(Of CheckBox) = pnlWallet.Controls.OfType(Of CheckBox)().ToList()
        'Cash Account CheckBox မရှိရင် ""
        If checkBoxes.Count = 0 Then
            Return ""
        End If

        Dim checkedCashAccounts As List(Of String) = checkBoxes.
            Where(Function(chk) chk.Checked).Select(Function(chk) chk.Text.Trim()).
            Where(Function(cashAccount) cashAccount <> "").ToList()

        'အားလုံး Unchecked သို့မဟုတ် အားလုံး Checked
        If checkedCashAccounts.Count = 0 OrElse checkedCashAccounts.Count = checkBoxes.Count Then
            Return ""
        End If
        'တချို့သာ Checked ဖြစ်ရင် £ နဲ့ဆက်ပြီး ပြန်ပေးမယ်
        Return String.Join("£", checkedCashAccounts)

    End Function
End Class
