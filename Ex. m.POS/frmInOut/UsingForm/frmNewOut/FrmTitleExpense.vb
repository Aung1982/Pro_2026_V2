Imports System.Data.SQLite
Imports System.Threading
Imports Newtonsoft.Json.Linq

Public Class FrmTitleExpense
    Public Shared DGVTitleName As DataGridView
    Public isActionService As Boolean
    Public Shared Srv_AID As Integer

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

    Private Sub UCCashAccount_Load(sender As Object, e As EventArgs) Handles Me.Load
        isActionService = False
        DesignDGV(DGV_TitleName)
        DesignDGV(DGVSubTitleName)

        DGVTitleName = Me.DGV_TitleName
        LoadIni()
    End Sub

    Public Sub LoadIni()
        Srv_AID = 0
        Srv_AID = 0
        txtSrv_Name.Text = ""

        LoadTitleName()
    End Sub
    'Private Sub UC_P2_VisibleChanged(sender As Object, e As EventArgs) Handles Me.VisibleChanged
    '    If Me.Visible = False AndAlso isActionService = True Then
    '        Try
    '            Me.Cursor = Cursors.WaitCursor
    '            SendNoti("ExpenseTitle", "")
    '            getExpenseTitle()
    '            getExpenseSubTitle()
    '            Me.Cursor = Cursors.Arrow
    '        Catch ex As Exception
    '            Me.Cursor = Cursors.Arrow
    '        End Try
    '    End If
    'End Sub
    Private Sub FrmTitleExpense_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        If isActionService = True Then
            Try
                Me.Cursor = Cursors.WaitCursor
                SendNoti("ExpenseTitle", "")
                getExpenseTitle()
                getExpenseSubTitle()
                Me.Cursor = Cursors.Arrow
            Catch ex As Exception
                Me.Cursor = Cursors.Arrow
            End Try
        End If
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button2.Click
        FrmTitleExpenseAdd.AID.Text = ""
        FrmTitleExpenseAdd.ShowDialog()
    End Sub

    Public Sub LoadTitleName()
        Try
            Dim dt As New DataTable
            Me.Cursor = Cursors.WaitCursor
            dt = Api_DtTable_no_Anyc("http://" & ApiUrl & "/api/Setting/loadDGV_ExpTitle/" & DbName & "/" & RegKey)
            Me.Cursor = Cursors.Arrow
            With DGVTitleName
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 3
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "tName"
                    .Columns(2).DataPropertyName = "AID"
                    .Columns(2).Visible = False
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                End If
            End With
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button1.Click
        'Dim x_ As Integer = Srv_AID ' ChangeNumber(txtCA_AID.Text)
        If Srv_AID > 0 Then
            With FrmTitleExpenseAddSub
                .Text = "ခေါင်းစဉ်ခွဲ"
                .txtSrvName.Text = txtSrv_Name.Text
                .OldAccount = ""
                .ShowDialog()
            End With
        Else
            MsgBox("Select Cash Account!")
        End If
    End Sub
    Public Sub LoadSubServices(ByVal id As Integer)
        'TblExpTitle AID,tName,rKey
        'TblExpSubTitle AID,tAID,SubName,rKey
        Dim dt As New DataTable
        Me.Cursor = Cursors.WaitCursor
        dt = Api_DtTable_no_Anyc("http://" & ApiUrl & "/api/Setting/loadDGV_ExpSubTitle/" & DbName & "/" & RegKey & "/" & id)
        Me.Cursor = Cursors.Arrow
        With DGVSubTitleName
            .DataSource = Nothing
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                .AutoGenerateColumns = False
                .ColumnCount = 4
                .Columns(0).DataPropertyName = "Row"
                .Columns(1).DataPropertyName = "SubName"
                .Columns(2).DataPropertyName = "AID"
                .Columns(3).DataPropertyName = "tAID"
                .DataSource = dt
                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
            End If
        End With
    End Sub
    'New Account
    Private Sub Edit_Acc()
        Try
            Dim d_ As String = DGVSubTitleName.CurrentRow.Cells(1).Value.ToString
            If d_ = "အကြွေးဆုံး" Then
                MsgBox("ဒီခေါင်းစဉ်ကို ပြင်မရပါ။")
                Exit Sub
            End If
            Dim AID_ As Integer = DGVSubTitleName.CurrentRow.Cells(3).Value
            If AID_ > 0 Then
                With FrmTitleExpenseAddSub
                    .Text = "ခေါင်းစဉ်ခွဲ"
                    .txtSrvName.Text = txtSrv_Name.Text
                    .OldAccount = DGVSubTitleName.CurrentRow.Cells(1).Value.ToString
                    .txtSubSrvName.Text = DGVSubTitleName.CurrentRow.Cells(1).Value.ToString
                    Srv_AID = DGVSubTitleName.CurrentRow.Cells(3).Value
                    .AID.Text = DGVSubTitleName.CurrentRow.Cells(2).Value
                    .ShowDialog()
                End With
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub DGVSubTitleName_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGVSubTitleName.CellDoubleClick
        Try
            Edit_Acc()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub DGV_TitleName_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGV_TitleName.CellClick
        Try
            Dim AID_ As Integer = DGV_TitleName.CurrentRow.Cells(2).Value
            If AID_ > 0 Then
                Me.Cursor = Cursors.WaitCursor
                Srv_AID = AID_
                txtSrv_Name.Text = DGV_TitleName.CurrentRow.Cells(1).Value.ToString
                LoadSubServices(AID_)
            End If
            Me.Cursor = Cursors.Arrow
        Catch ex As Exception
            Srv_AID = 0
            txtSrv_Name.Text = ""
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub
    Private Sub Edit_()
        Try
            Dim d_ As String = DGV_TitleName.CurrentRow.Cells(1).Value.ToString
            If d_ = "ဆိုင်ပေါ်အရောက်စရိတ်များ (Purchase Expenses)" Then
                MsgBox("ဒီခေါင်းစဉ်ကို ပြင်မရပါ။")
                Exit Sub
            End If

            With FrmTitleExpenseAdd
                .txtOName.Text = DGV_TitleName.CurrentRow.Cells(1).Value.ToString
                .txtName.Text = DGV_TitleName.CurrentRow.Cells(1).Value.ToString
                .AID.Text = DGV_TitleName.CurrentRow.Cells(2).Value
                .ShowDialog()
            End With

        Catch ex As Exception

        End Try
    End Sub
    Private Sub DGV_CAName_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGV_TitleName.CellDoubleClick
        Try
            Edit_()
        Catch ex As Exception

        End Try
    End Sub


End Class


