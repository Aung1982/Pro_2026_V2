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
        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("ပြင်ရန်", Nothing, New EventHandler(AddressOf Edit_))
        MenuStrip1.Items.Add("ဖျက်ရန်", Nothing, New EventHandler(AddressOf Dele))
        MenuStrip1.Hide()

        MenuStrip2.Font = Ft11
        MenuStrip2.ForeColor = Color.White
        MenuStrip2.Items.Clear()
        MenuStrip2.Items.Add("ပြင်ရန်", Nothing, New EventHandler(AddressOf Edit_Acc))
        MenuStrip2.Items.Add("ဖျက်ရန်", Nothing, New EventHandler(AddressOf Dele_Acc))
        MenuStrip2.Hide()

        Srv_AID = 0
        txtSrv_Name.Text = ""

        LoadTitleName()
    End Sub
    Private Sub UC_P2_VisibleChanged(sender As Object, e As EventArgs) Handles Me.VisibleChanged
        If Me.Visible = False AndAlso isActionService = True Then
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
    Private Sub UC_P2_Leave(sender As Object, e As EventArgs) Handles Me.Leave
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
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        FrmTitleExpenseAdd.AID.Text = ""
        FrmTitleExpenseAdd.ShowDialog()
    End Sub
    Private Sub MenuStrip1_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip1.MouseLeave
        MenuStrip1.Hide()
    End Sub
    Private Sub MenuStrip1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip1.Paint
        Form_Gradient(Me.MenuStrip1, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub DataGridView1_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles DGV_TitleName.MouseClick
        Try
            If DGV_TitleName.Rows.Count > 0 Then
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = DGV_TitleName.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = DGV_TitleName.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = DGV_TitleName.HitTest(e.X, e.Y)
                    If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                        MenuStrip1.Location = New Point(e.X, e.Y + 10)
                        MenuStrip1.Show()
                    End If
                End If
            End If
        Catch ex As Exception
            MsgBox("Invalid Edit!")
        End Try
    End Sub
    Public Sub LoadTitleName()
        Try
            'TblExpTitle AID,tName,rKey
            'TblExpSubTitle AID,tAID,SubName,rKey
            Dim dt As New DataTable
            dt = Api_DtTable("http://" & ApiUrl & "/api/Setting/loadDGV_ExpTitle/" & DbName & "/" & RegKey)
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
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub Dele()
        MenuStrip1.Hide()
        Try
            Dim d_ As String = DGV_TitleName.CurrentRow.Cells(1).Value.ToString
            If d_ = "ဆိုင်ပေါ်အရောက်စရိတ်များ (Purchase Expenses)" Then
                MsgBox("ဒီခေါင်းစဉ်ကို ဖျက်မရပါ။")
                Exit Sub
            End If
            Dim d2 As Integer = MessageBox.Show("You want to Delete?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim StSDrt As String = ""
                Dim AID_ As Integer = DGV_TitleName.CurrentRow.Cells(2).Value
                Dim Name_ As String = DGV_TitleName.CurrentRow.Cells(1).Value.ToString
                If AID_ > 0 Then ' check all Store in table
                    Dim jsonObjectnew As New JObject()
                    jsonObjectnew("AID") = AID_.ToString
                    jsonObjectnew("Name_") = Name_
                    jsonObjectnew("RegKey") = RegKey
                    jsonObjectnew("RegAcNo") = RegAcNo
                    Dim jsonToSendnew As String = jsonObjectnew.ToString() ' Sqlite ထဲက data ဖျက်ရန်ကျန်
                    Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/Dele_ExpTitle", jsonToSendnew)
                    If responseDictnew.ContainsKey("message") Then
                        If responseDictnew("std") = 0 Then
                            isActionService = True
                            DGV_TitleName.Rows.Remove(DGV_TitleName.CurrentRow)
                        End If
                        MsgBox(responseDictnew("message").ToString)
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub Edit_()
        MenuStrip1.Hide()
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
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        'Dim x_ As Integer = Srv_AID ' ChangeNumber(txtCA_AID.Text)
        If Srv_AID > 0 Then
            With FrmTitleExpenseAddSub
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
        dt = Api_DtTable("http://" & ApiUrl & "/api/Setting/loadDGV_ExpSubTitle/" & DbName & "/" & RegKey & "/" & id)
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
        MenuStrip2.Hide()
        Try
            Dim d_ As String = DGVSubTitleName.CurrentRow.Cells(1).Value.ToString
            If d_ = "အကြွေးဆုံး" Then
                MsgBox("ဒီခေါင်းစဉ်ကို ပြင်မရပါ။")
                Exit Sub
            End If
            Dim AID_ As Integer = DGVSubTitleName.CurrentRow.Cells(3).Value
            If AID_ > 0 Then
                With FrmTitleExpenseAddSub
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
    Private Sub Dele_Acc()
        MenuStrip2.Hide()
        Dim d_ As String = DGVSubTitleName.CurrentRow.Cells(1).Value.ToString
        If d_ = "အကြွေးဆုံး" Then
            MsgBox("ဒီခေါင်းစဉ်ကို ဖျက်မရပါ။")
            Exit Sub
        End If
        Try 'Dele_ExpSubTitle
            Dim d2 As Integer = MessageBox.Show("You want to Delete?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim AID_ As Integer = DGVSubTitleName.CurrentRow.Cells(2).Value
                Dim orderListnew As New List(Of Dictionary(Of String, String))()
                Dim jsonObjectnew As New JObject()
                jsonObjectnew("AID_") = AID_.ToString
                jsonObjectnew("RegKey") = RegKey
                jsonObjectnew("AID") = AID_.ToString
                jsonObjectnew("Name_") = DGVSubTitleName.CurrentRow.Cells(1).Value.ToString
                jsonObjectnew("RegAcNo") = RegAcNo
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/Dele_ExpSubTitle", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        isActionService = True
                        DGVSubTitleName.Rows.Remove(DGVSubTitleName.CurrentRow)
                    End If
                    MsgBox(responseDictnew("message").ToString)
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub MenuStrip2_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip2.MouseLeave
        MenuStrip2.Hide()
    End Sub
    Private Sub MenuStrip2_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip2.Paint
        Form_Gradient(Me.MenuStrip2, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub DGV_CBName_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles DGVSubTitleName.MouseClick
        Try
            If DGVSubTitleName.Rows.Count > 0 Then
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = DGVSubTitleName.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = DGVSubTitleName.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = DGVSubTitleName.HitTest(e.X, e.Y)
                    If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                        MenuStrip2.Location = New Point(e.X + DGV_TitleName.Width + 10, e.Y + 10)
                        MenuStrip2.Show()
                    End If
                End If
            End If
        Catch ex As Exception
            MsgBox("Invalid Edit!")
        End Try
    End Sub


End Class


