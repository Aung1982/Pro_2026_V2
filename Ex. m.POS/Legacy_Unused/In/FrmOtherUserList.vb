Imports System.Data.SQLite
Imports System.Security.Cryptography
Imports Newtonsoft.Json.Linq

Public Class FrmOtherUserList
    Public type As String
    Private Sub LoadCustomer(ByVal v1 As String)
        DGV_AllList.Rows.Clear()
        Dim dt As DataTable
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select AID,CName,PhNo,Address From TblOProfile " & v1, con_off)
        da.Fill(ds, "A")
        dt = ds.Tables("A")
        If ds.Tables("A").Rows().Count > 0 Then
            For j As Integer = 0 To ds.Tables("A").Rows().Count - 1
                DGV_AllList.Rows.Add()
                With ds.Tables("A").Rows(j)
                    DGV_AllList.Rows(j).Cells(0).Value = .Item("CName").ToString
                    DGV_AllList.Rows(j).Cells(1).Value = .Item("PhNo").ToString
                    DGV_AllList.Rows(j).Cells(2).Value = .Item("Address").ToString
                    DGV_AllList.Rows(j).Cells(3).Value = .Item("AID")
                    DGV_AllList.Rows(j).Height = 30
                    DGV_AllList.Rows(j).DefaultCellStyle.Font = Ft11
                End With
            Next
        End If
    End Sub
    'စာရင်းဖွင့်ထည့်ရတာဖြစ်တဲ့အတွက် ဘယ်က profile လဲဆိုတာ မသိတော့ဘူး
    'Opening က isFixed = 10 ထည်
    Private Sub txtSCName_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSCName.TextChanged
        If cboSearchType.Text <> "" Then
            If txtSCName.Text <> "" Then
                Dim fit As String = "CName"
                Select Case cboSearchType.Text
                    Case "အမည်"
                        fit = "CName"
                    Case "ဖုန်းနံပါတ်"
                        fit = "PhNo"
                End Select
                LoadCustomer(" Where UPPER(" & fit & ") like UPPER('%" & txtSCName.Text & "%') and Type = '" & Type & "' order by CName")
            Else
                LoadCustomer(" Where Type = '" & Type & "'   order by CName")
            End If
        End If
    End Sub


    Private Sub SelectData()
        Try
            txtSCName.Text = DGV_AllList.CurrentRow.Cells(0).Value
            txtSCName.Focus()
            Dim cAID As String = DGV_AllList.CurrentRow.Cells(3).Value.ToString
            If cAID <> "" Then
                frmOtherIn.OName = txtSCName.Text
                frmOtherIn.OAID = cAID

                'FrmSaYanForFixedAst.OName = txtSCName.Text
                'FrmSaYanForFixedAst.OAID = cAID

                FrmFixedAssets.OName = txtSCName.Text
                FrmFixedAssets.OAID = cAID

                FrmOtherOut.OName = txtSCName.Text
                FrmOtherOut.OAID = cAID

                FrmFixedOpening.OName = txtSCName.Text
                FrmFixedOpening.OAID = cAID

                FrmBankHire.OName = txtSCName.Text
                FrmBankHire.OAID = cAID

                'FrmBankHireOpening.OName = txtSCName.Text
                'FrmBankHireOpening.OAID = cAID

                'FrmPayYanShiExpense.OName = txtSCName.Text
                'FrmPayYanShiExpense.OAID = cAID

                FrmStaffIn.OName = txtSCName.Text
                FrmStaffIn.OAID = cAID

                FrmStaffOut.OName = txtSCName.Text
                FrmStaffOut.OAID = cAID

                FrmPrePaidIncome.OName = txtSCName.Text
                FrmPrePaidIncome.OAID = cAID

                FrmKyoTinPayPrePaidExpns.OName = txtSCName.Text
                FrmKyoTinPayPrePaidExpns.OAID = cAID

                'FrmPayYanShiPaid.OName = txtSCName.Text
                'FrmPayYanShiPaid.OAID = cAID

                FrmBankLoneForPaid.OName = txtSCName.Text
                FrmBankLoneForPaid.OAID = cAID

                FrmPrePaidIncomeOpening.OName = txtSCName.Text
                FrmPrePaidIncomeOpening.OAID = cAID

                FrmKyoTinPayPrePaidExpnsOpening.OName = txtSCName.Text
                FrmKyoTinPayPrePaidExpnsOpening.OAID = cAID
                Me.Close()
            End If

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub DataGridView2_KeyDown(sender As Object, e As KeyEventArgs) Handles DGV_AllList.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Try
                    txtSCName.Text = DGV_AllList.CurrentRow.Cells(0).Value
                    txtSCName.Focus()
                    Dim cAID As String = DGV_AllList.CurrentRow.Cells(3).Value.ToString
                    If cAID <> "" Then
                        frmOtherIn.OName = txtSCName.Text
                        frmOtherIn.OAID = cAID

                        'FrmSaYanForFixedAst.OName = txtSCName.Text
                        'FrmSaYanForFixedAst.OAID = cAID

                        FrmFixedAssets.OName = txtSCName.Text
                        FrmFixedAssets.OAID = cAID

                        FrmOtherOut.OName = txtSCName.Text
                        FrmOtherOut.OAID = cAID

                        FrmFixedOpening.OName = txtSCName.Text
                        FrmFixedOpening.OAID = cAID

                        FrmBankHire.OName = txtSCName.Text
                        FrmBankHire.OAID = cAID

                        'FrmBankHireOpening.OName = txtSCName.Text
                        'FrmBankHireOpening.OAID = cAID

                        'FrmPayYanShiExpense.OName = txtSCName.Text
                        'FrmPayYanShiExpense.OAID = cAID

                        FrmStaffIn.OName = txtSCName.Text
                        FrmStaffIn.OAID = cAID

                        FrmStaffOut.OName = txtSCName.Text
                        FrmStaffOut.OAID = cAID

                        FrmPrePaidIncome.OName = txtSCName.Text
                        FrmPrePaidIncome.OAID = cAID

                        FrmKyoTinPayPrePaidExpns.OName = txtSCName.Text
                        FrmKyoTinPayPrePaidExpns.OAID = cAID

                        'FrmPayYanShiPaid.OName = txtSCName.Text
                        'FrmPayYanShiPaid.OAID = cAID

                        FrmBankLoneForPaid.OName = txtSCName.Text
                        FrmBankLoneForPaid.OAID = cAID

                        FrmPrePaidIncomeOpening.OName = txtSCName.Text
                        FrmPrePaidIncomeOpening.OAID = cAID

                        FrmKyoTinPayPrePaidExpnsOpening.OName = txtSCName.Text
                        FrmKyoTinPayPrePaidExpnsOpening.OAID = cAID
                        Me.Close()
                    End If
                Catch ex As Exception
                End Try
            Case Keys.Up
                If DGV_AllList.RowCount > 0 And DGV_AllList.CurrentRow.Index = 0 Then
                    txtSCName.Focus()
                End If
        End Select
    End Sub
    Private Sub txtSCName_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSCName.KeyDown
        Select Case e.KeyData
            Case Keys.Down
                If DGV_AllList.RowCount > 0 Then
                    DGV_AllList.Focus()
                    DGV_AllList.Rows(0).Selected = True
                End If
            Case Keys.Enter
                Dim cAID As String = GetID_to_String_off("Select AID From TblOProfile Where CName = '" & txtSCName.Text & "'  LIMIT 1")
                If cAID <> "" Then
                    frmOtherIn.OName = txtSCName.Text
                    frmOtherIn.OAID = cAID

                    'FrmSaYanForFixedAst.OName = txtSCName.Text
                    'FrmSaYanForFixedAst.OAID = cAID

                    FrmFixedAssets.OName = txtSCName.Text
                    FrmFixedAssets.OAID = cAID

                    FrmOtherOut.OName = txtSCName.Text
                    FrmOtherOut.OAID = cAID

                    FrmFixedOpening.OName = txtSCName.Text
                    FrmFixedOpening.OAID = cAID

                    FrmBankHire.OName = txtSCName.Text
                    FrmBankHire.OAID = cAID

                    'FrmBankHireOpening.OName = txtSCName.Text
                    'FrmBankHireOpening.OAID = cAID

                    'FrmPayYanShiExpense.OName = txtSCName.Text
                    'FrmPayYanShiExpense.OAID = cAID

                    FrmStaffIn.OName = txtSCName.Text
                    FrmStaffIn.OAID = cAID

                    FrmStaffOut.OName = txtSCName.Text
                    FrmStaffOut.OAID = cAID

                    FrmPrePaidIncome.OName = txtSCName.Text
                    FrmPrePaidIncome.OAID = cAID

                    FrmKyoTinPayPrePaidExpns.OName = txtSCName.Text
                    FrmKyoTinPayPrePaidExpns.OAID = cAID

                    'FrmPayYanShiPaid.OName = txtSCName.Text
                    'FrmPayYanShiPaid.OAID = cAID

                    FrmBankLoneForPaid.OName = txtSCName.Text
                    FrmBankLoneForPaid.OAID = cAID

                    FrmPrePaidIncomeOpening.OName = txtSCName.Text
                    FrmPrePaidIncomeOpening.OAID = cAID

                    FrmKyoTinPayPrePaidExpnsOpening.OName = txtSCName.Text
                    FrmKyoTinPayPrePaidExpnsOpening.OAID = cAID
                    Me.Close()
                End If
        End Select
    End Sub
    Private Sub FrmAddCustomerList_Load(sender As Object, e As EventArgs) Handles Me.Load
        LoadCustomer("  Where Type = '" & Type & "'   order by CName")

        txtSCName.Text = ""
        cboSearchType.SelectedIndex = 0
    End Sub

    Private Async Sub Edit_Profile()
        If Intr_Condi = False Then
            MsgBox("Offline mode ဖြင့် ပြင်မရပါ")
            Exit Sub
        End If
        Try
            With FrmOtherUserAdd
                Dim CName_ As String = ""
                Dim jsonObject As New JObject()
                jsonObject("RegKey") = RegKey
                jsonObject("AID") = DGV_AllList.CurrentRow.Cells(3).Value.ToString
                Dim jsonToSend As String = jsonObject.ToString()
                Dim dt As DataTable
                Dim api As ApiResult = Await PostJsonToApi_DT("UCOthOut/Edit_Profile_2", jsonToSend)
                If api.Success Then
                    dt = api.Table
                Else
                    MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                    Exit Sub
                End If
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    CName_ = dt.Rows(0).Item("CName").ToString
                    .txtName.Text = dt.Rows(0).Item("CName").ToString
                    .txtPhNo.Text = dt.Rows(0).Item("PhNo").ToString
                    .txtAddress.Text = dt.Rows(0).Item("Address").ToString
                    .txtOrgName.Text = dt.Rows(0).Item("CName").ToString
                    .AID.Text = dt.Rows(0).Item("AID").ToString
                    .ShowDialog()
                    LoadCustomer(" Where Type = '" & Type & "'   order by CName")
                    Exit Sub
                End If
            End With
        Catch ex As Exception

        End Try
    End Sub
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        FrmOtherUserAdd.txtClrs()
        FrmOtherUserAdd.ShowDialog()
        Dim cAID As String = GetID_to_String_off("Select CName From TblOProfile  Order by AID DESC LIMIT 1")
        txtSCName.Text = cAID
    End Sub

    Private Sub DataGridView1_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DGV_AllList.CellFormatting
        If e.RowIndex < 0 Then Exit Sub
        If DGV_AllList.Columns(e.ColumnIndex).Name = "Column2" Then
            e.Value = My.Resources.Resources.dgv_in_select
            e.FormattingApplied = True

        ElseIf DGV_AllList.Columns(e.ColumnIndex).Name = "Column3" Then
            e.Value = My.Resources.Resources.book_in_dgv
            e.FormattingApplied = True
        End If
    End Sub
    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGV_AllList.CellClick
        If e.RowIndex < 0 Then Exit Sub
        If DGV_AllList.Columns(e.ColumnIndex).Name = "Column2" Then
            SelectData()

        ElseIf DGV_AllList.Columns(e.ColumnIndex).Name = "Column3" Then
            Try
                Edit_Profile()
            Catch ex As Exception

            End Try
        End If
    End Sub
End Class