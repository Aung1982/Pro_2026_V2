Imports System.Security.Cryptography
Imports Newtonsoft.Json.Linq

Public Class UCOpening
    Public Shared Dgv_Wallet, Dgv_Bank As DataGridView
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
            .RowTemplate.Height = 60
        End With
    End Sub
    Private Sub UCOpening_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(DgvWallet)
        DesignDGV(DgvBank)

        Dgv_Wallet = Me.DgvWallet
        Dgv_Bank = Me.DgvBank
    End Sub
    Public Async Sub LoadIni()
        Await LoadWallet()
        Await LoadBank()
        Await LoadSettingOpening()
    End Sub
    Public Async Function LoadWallet() As Task
        Me.Cursor = Cursors.WaitCursor
        Try
            Dim jsonObject As New JObject From {{"RegKey", RegKey}, {"isBank", 0}}
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = Await PostJsonToApi_DT("Cash/LoadWalletAndBankOpening", jsonToSend)
            If api Is Nothing Then
                MessageBox.Show("API မှ Response ပြန်မရပါ။", "Load Wallet", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Function
            End If

            If Not api.Success Then
                MessageBox.Show(api.Message & " (Code: " & api.ErrorCode & ")", "Load Wallet", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Function
            End If

            Dim dt As DataTable = api.Table
            If dt.Rows.Count > 0 Then
                With Dgv_Wallet
                    .Rows.Clear()
                    If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                        For j = 0 To dt.Rows.Count - 1
                            .Rows.Add()
                            .Rows(j).Cells(0).Value = dt.Rows(j).Item("Row").ToString
                            .Rows(j).Cells(1).Value = dt.Rows(j).Item("Store").ToString
                            .Rows(j).Cells(2).Value = dt.Rows(j).Item("CashAccount").ToString
                            .Rows(j).Cells(3).Value = dt.Rows(j).Item("Opening")
                            .Rows(j).Cells(4).Value = dt.Rows(j).Item("AID").ToString
                            .Rows(j).Cells(5).Value = dt.Rows(j).Item("BalanceAID").ToString
                            .Rows(j).Height = 50
                        Next
                    End If
                End With

            End If
        Catch ex As Exception
            MessageBox.Show("Load Wallet Error: " & ex.Message, "Load Wallet", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Me.Cursor = Cursors.Arrow
            Dgv_Bank.Cursor = Cursors.Arrow
        End Try
    End Function

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        FrmCashAccountName.AID.Text = ""
        FrmCashAccountName.txtBlc_AID.Text = ""
        FrmCashAccountName.cboStore.Enabled = True
        FrmCashAccountName.ShowDialog()
    End Sub

    'Public Async Sub LoadWallet()
    '    Dim jsonObject As New JObject()
    '    jsonObject("RegKey") = RegKey
    '    jsonObject("isBank") = "0"
    '    Dim jsonToSend As String = jsonObject.ToString()
    '    Dim dt As DataTable
    '    Me.Cursor = Cursors.WaitCursor
    '    Dim api As ApiResult = Await PostJsonToApi_DT("Cash/LoadWalletAndBankOpening", jsonToSend)
    '    Me.Cursor = Cursors.Arrow
    '    If api.Success Then
    '        dt = api.Table
    '    Else
    '        MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
    '        Exit Sub
    '    End If

    '    With Dgv_Wallet
    '        .DataSource = Nothing
    '        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
    '            .AutoGenerateColumns = False
    '            .ColumnCount = 5
    '            .Columns(0).DataPropertyName = "Row"
    '            .Columns(1).DataPropertyName = "Store"
    '            .Columns(2).DataPropertyName = "CashAccount"
    '            .Columns(3).DataPropertyName = "BalanceAID"
    '            .Columns(3).Visible = False
    '            .Columns(4).DataPropertyName = "Opening"
    '            .DataSource = dt
    '            .DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '            .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
    '        End If
    '    End With
    'End Sub
    '   CashAccount,   CashName,  Store, Opening,BalanceAID,            NCASH'                         Account,
    'isBank,           rKey

    Public Async Function LoadBank() As Task
        Me.Cursor = Cursors.WaitCursor
        Try
            Dim jsonObject As New JObject From {{"RegKey", RegKey}, {"isBank", 1}}
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = Await PostJsonToApi_DT("Cash/LoadWalletAndBankOpening", jsonToSend)

            If api Is Nothing Then
                MessageBox.Show("API မှ Response ပြန်မရပါ။", "Load Wallet", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Function
            End If

            If Not api.Success Then
                MessageBox.Show(api.Message & " (Code: " & api.ErrorCode & ")", "Load Wallet", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Function
            End If
            Dim dt As DataTable = api.Table
            If dt.Rows.Count > 0 Then
                With Dgv_Bank
                    .Rows.Clear()
                    If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                        For j = 0 To dt.Rows.Count - 1
                            .Rows.Add()
                            .Rows(j).Cells(0).Value = dt.Rows(j).Item("Row").ToString
                            .Rows(j).Cells(1).Value = dt.Rows(j).Item("Account").ToString
                            .Rows(j).Cells(2).Value = dt.Rows(j).Item("Opening")
                            .Rows(j).Cells(3).Value = dt.Rows(j).Item("AID").ToString
                            .Rows(j).Cells(4).Value = dt.Rows(j).Item("BalanceAID").ToString
                            .Rows(j).Cells(5).Value = dt.Rows(j).Item("CashAccount").ToString
                            .Rows(j).Height = 50
                        Next
                    End If
                End With
            End If


        Catch ex As Exception
            MessageBox.Show("Load Wallet Error: " & ex.Message, "Load Wallet", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Me.Cursor = Cursors.Arrow
            Dgv_Bank.Cursor = Cursors.Arrow
        End Try
    End Function

    Private Sub DgvWallet_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DgvWallet.CellFormatting
        If e.RowIndex < 0 Then Exit Sub
        If DgvWallet.Columns(e.ColumnIndex).Name = "Column5" Then
            e.Value = My.Resources.Resources.Edit_last_edit
            e.FormattingApplied = True
        ElseIf DgvWallet.Columns(e.ColumnIndex).Name = "Column11" Then
            e.Value = My.Resources.Resources.delete_7_2026
            e.FormattingApplied = True
        End If
    End Sub
    Private Sub DgvWallet_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvWallet.CellClick
        Try
            If e.RowIndex < 0 Then Exit Sub
            If DgvWallet.Columns(e.ColumnIndex).Name = "Column5" Then
                EditCashAccount()
                'GetRefund(Dgv_Vr.CurrentRow.Cells(2).Value.ToString)
            ElseIf DgvWallet.Columns(e.ColumnIndex).Name = "Column11" Then
                DeleteCashAccount()
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Async Sub DeleteCashAccount()

        Try
            Dim c_ As String = DgvWallet.CurrentRow.Cells(2).Value.ToString ' txtOName.Text
            If c_ = "Owner Account" Then
                MsgBox("Owner Account ကို ဖျက်မရပါ။")
                Exit Sub
            End If
            Dim d2 As Integer = MessageBox.Show("You want to Delete?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim AID_ As Integer = ChangeNumber(DgvWallet.CurrentRow.Cells(4).Value.ToString) 'AID.Text)
                Dim CashAccount As String = DgvWallet.CurrentRow.Cells(2).Value.ToString ' txtOName.Text
                Dim orderListnew As New List(Of Dictionary(Of String, String))()
                Dim jsonObjectnew As New JObject()

                jsonObjectnew("AID_") = AID_.ToString
                jsonObjectnew("CashAccount") = CashAccount
                jsonObjectnew("RegKey") = RegKey

                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/Dele_CashAccount", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        Await LoadWallet()
                    End If
                    MsgBox(responseDictnew("message").ToString)
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub


    Private Sub EditCashAccount()
        Try
            Dim c_ As String = DgvWallet.CurrentRow.Cells(2).Value.ToString
            If c_ = "Owner Account" Then
                MsgBox("Owner Account ကို ပြင်မရပါ။")
                Exit Sub
            End If
            Dim AID_ As Integer = DgvWallet.CurrentRow.Cells(4).Value
            If AID_ > 0 Then
                With FrmCashAccountName
                    .cboStore.Enabled = False
                    .cboStore.Text = DgvWallet.CurrentRow.Cells(1).Value.ToString
                    .txtOName.Text = DgvWallet.CurrentRow.Cells(2).Value.ToString
                    .txtCashAcName.Text = DgvWallet.CurrentRow.Cells(2).Value.ToString
                    .txtAmount.Text = DgvWallet.CurrentRow.Cells(3).Value.ToString
                    .AID.Text = AID_
                    .txtBlc_AID.Text = DgvWallet.CurrentRow.Cells(5).Value
                    .ShowDialog()
                End With
            End If
        Catch ex As Exception

        End Try
    End Sub
    '====================================
    Private Sub DgvBank_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DgvBank.CellFormatting
        If e.RowIndex < 0 Then Exit Sub
        If DgvBank.Columns(e.ColumnIndex).Name = "Column8" Then
            e.Value = My.Resources.Resources.Edit_last_edit
            e.FormattingApplied = True
        ElseIf DgvBank.Columns(e.ColumnIndex).Name = "Column12" Then
            e.Value = My.Resources.Resources.delete_7_2026
            e.FormattingApplied = True
        End If
    End Sub
    Private Sub DgvBank_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvBank.CellClick
        Try
            If e.RowIndex < 0 Then Exit Sub
            If DgvBank.Columns(e.ColumnIndex).Name = "Column8" Then
                EditBankAccount()
                'GetRefund(Dgv_Vr.CurrentRow.Cells(2).Value.ToString)
            ElseIf DgvBank.Columns(e.ColumnIndex).Name = "Column12" Then
                DeleteBankAcc()
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub EditBankAccount()
        Try
            Dim AID_ As Integer = DgvBank.CurrentRow.Cells(3).Value
            If AID_ > 0 Then
                With FrmAddAccount
                    .txtOName.Text = DgvBank.CurrentRow.Cells(1).Value.ToString
                    .txtBankAccount.Text = DgvBank.CurrentRow.Cells(1).Value.ToString
                    .OldAccount = DgvBank.CurrentRow.Cells(1).Value.ToString
                    .AID.Text = AID_

                    .txtAmount.Text = DgvBank.CurrentRow.Cells(2).Value.ToString
                    .txtBlc_AID.Text = DgvBank.CurrentRow.Cells(4).Value.ToString
                    .cboCashAccount.Text = DgvBank.CurrentRow.Cells(5).Value.ToString

                    .ShowDialog()
                End With
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Async Sub DeleteBankAcc()
        Try
            Dim aid_ As String = DgvBank.CurrentRow.Cells(3).Value.ToString
            Dim bacc_ As String = DgvBank.CurrentRow.Cells(1).Value.ToString
            If aid_ <> "" And bacc_ = "" Then
                MsgBox("Invalid Account!")
                Exit Sub
            End If

            Dim d2 As Integer = MessageBox.Show("You want to Delete?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                'Dim AID_ As Integer = DGV_CBName.CurrentRow.Cells(4).Value
                'Dim BankName As String = DgvBank.CurrentRow.Cells(1).Value.ToString
                Dim orderListnew As New List(Of Dictionary(Of String, String))()
                Dim jsonObjectnew As New JObject()
                jsonObjectnew("AID_") = aid_
                jsonObjectnew("BankName") = bacc_ 'BankName
                jsonObjectnew("RegKey") = RegKey
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/Dele_BankAccount", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        Await LoadBank()
                    End If
                    MsgBox(responseDictnew("message").ToString)
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        With FrmAddAccount
            .txtBankAccount.Text = ""
            .txtOName.Text = ""
            .AID.Text = ""
            .txtAmount.Text = ""
            .txtBlc_AID.Text = ""
            .cboCashAccount.Text = "Owner Account"
            .ShowDialog()
        End With
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        FrmPayYanShiOpening.ShowDialog()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        FrmPayYanShiOpening.ShowDialog()
    End Sub


    Private Async Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        With FrmFixedOpening
            .ShowDialog()
            If .isAction Then Await LoadSettingOpening()
        End With
    End Sub

    Private Async Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        With FrmPrePaidIncomeOpening
            .ShowDialog()
            If .isAction Then Await LoadSettingOpening()
        End With
    End Sub

    Private Async Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        With FrmKyoTinPayPrePaidExpnsOpening
            .ShowDialog()
            If .isAction Then Await LoadSettingOpening()
        End With
    End Sub

    Public Async Function LoadSettingOpening() As Task
        Me.Cursor = Cursors.WaitCursor
        Try
            Dim jsonObject As New JObject From {{"RegKey", RegKey}, {"isBank", 0}}
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = Await PostJsonToApi_DT("Setting/GetForSettingOpening", jsonToSend)
            If api Is Nothing Then
                MessageBox.Show("API မှ Response ပြန်မရပါ။", "Load Setting Opening", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Function
            End If

            If Not api.Success Then
                MessageBox.Show(api.Message & " (Code: " & api.ErrorCode & ")", "Load Setting Opening", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Function
            End If

            Dim dt As DataTable = api.Table
            If dt.Rows.Count > 0 Then
                'With Dgv_Wallet
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    For j = 0 To dt.Rows.Count - 1
                        'Description NVARCHAR(200),                        'Amt_m Decimal(18, 2)    
                        If dt.Rows(j).Item("Description").ToString = "YaYanShi" Then
                            lblYaAmt.Text = Tp(dt.Rows(j).Item("Amt_m"))
                        End If
                        If dt.Rows(j).Item("Description").ToString = "PayYanShi" Then
                            lblPayAmt.Text = Tp(dt.Rows(j).Item("Amt_m"))
                        End If

                        If dt.Rows(j).Item("Description").ToString = "Fixed" Then
                            lblFixedAmt.Text = Tp(dt.Rows(j).Item("Amt_m"))
                        End If

                        If dt.Rows(j).Item("Description").ToString = "PrePaidExpense" Then '"စာရင်းဖွင့် ကြိုတင်ပေးအသုံးစာရိတ်"
                            lblKyoTinPayAmt.Text = Tp(dt.Rows(j).Item("Amt_m"))
                        End If

                        If dt.Rows(j).Item("Description").ToString = "PrePaidIncome" Then 'ကြိုတင်ရဝင်ငွေ (စာရင်းဖွင့်သီးသန့်)
                            lblKyoTinYaAmt.Text = Tp(dt.Rows(j).Item("Amt_m"))
                        End If
                    Next
                End If
                'End With

            End If
        Catch ex As Exception
            MessageBox.Show("Load Wallet Error: " & ex.Message, "Load Wallet", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Me.Cursor = Cursors.Arrow
            Dgv_Bank.Cursor = Cursors.Arrow
        End Try
    End Function
End Class
