Imports Newtonsoft.Json.Linq
Imports System.Security.Cryptography

Public Class UCPermission_bk
    Dim uName As String
    Dim aid As String
    Public Shared Dgv_Acc As DataGridView
    Public Sub LoadIni()
        uName = ""
        aid = ""
        Dgv_Acc = Me.DgvDetails
        loadUper()
    End Sub
    Private Sub DgvDesign_White(ByVal dgv As DataGridView)
        With dgv
            .RowTemplate.Height = 38
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft11
            .ColumnHeadersDefaultCellStyle.Font = Ft11

            .ColumnHeadersDefaultCellStyle.BackColor = Color.White '  Color.FromArgb(125, 125, 125)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White '  Color.FromArgb(125, 125, 125)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(91, 91, 91) ' Color.White ' Color.FromArgb(125, 125, 125)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(91, 91, 91) ' Color.White

            .AlternatingRowsDefaultCellStyle.BackColor = Color.White ' Color.FromArgb(247, 247, 247) '  Color.WhiteSmoke

            .GridColor = Color.FromArgb(190, 190, 190)
            .DefaultCellStyle.BackColor = Color.White ' Color.FromArgb(247, 247, 247) 'Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.White ' Color.FromArgb(247, 247, 247) ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub
    Private Sub UCPermission_Load(sender As Object, e As EventArgs) Handles Me.Load
        'uName = ""
        'aid = ""
        'loadUper()

        DgvDesign_White(DgvDetails)

    End Sub
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        'txtCName.Text = UnUsedRemove(txtCName.Text)
        'txtPwd.Text = UnUsedRemove(txtPwd.Text)
        If uName = "" Then
            MsgBox("Select Account!")
            Exit Sub
        End If
        'If txtPwd.Text = "" Then
        '    MsgBox("Fill Password!")
        '    Exit Sub
        'End If

        Dim jsonObject As New JObject()
        jsonObject("AID") = aid
        jsonObject("UserName") = uName
        'jsonObject("PWD") = txtPwd.Text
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
        Dim responseDict As Dictionary(Of String, Object) = PostJsonToApi("Setting/UpdatePermission", jsonToSend)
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
        reSetRadio()
        uName = ""
        aid = ""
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

    Private Sub DgvDetailsCellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DgvDetails.CellFormatting
        If e.RowIndex < 0 Then Exit Sub
        If DgvDetails.Columns(e.ColumnIndex).Name = "Column3" Then
            e.Value = My.Resources.Resources.Edit_Dgv
            e.FormattingApplied = True
        End If
    End Sub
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
                    With FrmChangeAccountPwd
                        .AID.Text = a_
                        .txtName.Text = DgvDetails.CurrentRow.Cells(1).Value.ToString
                        .txtPwd.Text = DgvDetails.CurrentRow.Cells(2).Value.ToString
                        .txtStoreList.Text = DgvDetails.CurrentRow.Cells(3).Value.ToString
                        .txtAccList.Text = DgvDetails.CurrentRow.Cells(4).Value.ToString
                        .ShowDialog()
                    End With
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
    Private Sub DgvDetails_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvDetails.CellDoubleClick
        If e.RowIndex < 0 Then Exit Sub
        Try
            EdPerm()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub RadSale_Click(sender As Object, e As EventArgs) Handles RadSale.Click
        RadSale.Focus()
        If RadSale.Tag Is Nothing OrElse RadSale.Tag.ToString() = "0" Then
            RadSale.Tag = "1"
            RadSale.BackgroundImage = My.Resources.radio_yes
            GrSale(True)
        Else
            RadSale.Tag = "0"
            RadSale.BackgroundImage = My.Resources.radio_no
            GrSale(False)
        End If
    End Sub
    Private Sub RadPurchase_Click(sender As Object, e As EventArgs) Handles RadPurchase.Click
        RadPurchase.Focus()
        If RadPurchase.Tag Is Nothing OrElse RadPurchase.Tag.ToString() = "0" Then
            RadPurchase.Tag = "1"
            RadPurchase.BackgroundImage = My.Resources.radio_yes
            GrPurchase(True)
        Else
            RadPurchase.Tag = "0"
            RadPurchase.BackgroundImage = My.Resources.radio_no
            GrPurchase(False)
        End If
    End Sub
    Private Sub RadStock_Click(sender As Object, e As EventArgs) Handles RadStock.Click
        RadStock.Focus()
        If RadStock.Tag Is Nothing OrElse RadStock.Tag.ToString() = "0" Then
            RadStock.Tag = "1"
            RadStock.BackgroundImage = My.Resources.radio_yes
            GrStock(True)
        Else
            RadStock.Tag = "0"
            RadStock.BackgroundImage = My.Resources.radio_no
            GrStock(False)
        End If
    End Sub
    Private Sub RadCashBook_Click(sender As Object, e As EventArgs) Handles RadCashBook.Click
        RadCashBook.Focus()
        If RadCashBook.Tag Is Nothing OrElse RadCashBook.Tag.ToString() = "0" Then
            RadCashBook.Tag = "1"
            RadCashBook.BackgroundImage = My.Resources.radio_yes
            GrAccount(True)
        Else
            RadCashBook.Tag = "0"
            RadCashBook.BackgroundImage = My.Resources.radio_no
            GrAccount(False)
        End If
    End Sub
    Private Sub RadSetting_Click(sender As Object, e As EventArgs) Handles RadSetting.Click
        RadSetting.Focus()
        If RadSetting.Tag Is Nothing OrElse RadSetting.Tag.ToString() = "0" Then
            RadSetting.Tag = "1"
            RadSetting.BackgroundImage = My.Resources.radio_yes
            GrSetting(True)
        Else
            RadSetting.Tag = "0"
            RadSetting.BackgroundImage = My.Resources.radio_no
            GrSetting(False)
        End If
    End Sub
    Private Sub RadCBReport_Click(sender As Object, e As EventArgs) Handles RadCBReport.Click
        RadCBReport.Focus()
        If RadCBReport.Tag Is Nothing OrElse RadCBReport.Tag.ToString() = "0" Then
            RadCBReport.Tag = "1"
            RadCBReport.BackgroundImage = My.Resources.radio_yes
            GrReportAcc(True)
        Else
            RadCBReport.Tag = "0"
            RadCBReport.BackgroundImage = My.Resources.radio_no
            GrReportAcc(False)
        End If
    End Sub
    Private Sub RadPosReport_Click(sender As Object, e As EventArgs) Handles RadPosReport.Click
        RadPosReport.Focus()
        If RadPosReport.Tag Is Nothing OrElse RadPosReport.Tag.ToString() = "0" Then
            RadPosReport.Tag = "1"
            RadPosReport.BackgroundImage = My.Resources.radio_yes
            GrReport(True)
        Else
            RadPosReport.Tag = "0"
            RadPosReport.BackgroundImage = My.Resources.radio_no
            GrReport(False)
        End If
    End Sub
    Private Sub reSetRadio()
        RadSale.Tag = "0"
        RadSale.BackgroundImage = My.Resources.radio_no

        RadPurchase.Tag = "0"
        RadPurchase.BackgroundImage = My.Resources.radio_no

        RadStock.Tag = "0"
        RadStock.BackgroundImage = My.Resources.radio_no

        RadCashBook.Tag = "0"
        RadCashBook.BackgroundImage = My.Resources.radio_no

        RadSetting.Tag = "0"
        RadSetting.BackgroundImage = My.Resources.radio_no

        RadCBReport.Tag = "0"
        RadCBReport.BackgroundImage = My.Resources.radio_no

        RadPosReport.Tag = "0"
        RadPosReport.BackgroundImage = My.Resources.radio_no
    End Sub
End Class
