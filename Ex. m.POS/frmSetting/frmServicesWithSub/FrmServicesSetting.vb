Imports System.Data.SQLite
Imports System.Threading
Imports Newtonsoft.Json.Linq

Public Class FrmServicesSetting
    Public isActionService As Boolean
    Public Shared Srv_AID As Integer

    Private Sub DesignDGV(ByVal dgv As DataGridView)
        With dgv
            .RowTemplate.Height = 38
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft11
            .ColumnHeadersDefaultCellStyle.Font = Ft11

            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(125, 125, 125)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(125, 125, 125)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White ' Color.FromArgb(125, 125, 125)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White

            .AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 247, 247) '  Color.WhiteSmoke

            .GridColor = Color.FromArgb(190, 190, 190)
            .DefaultCellStyle.BackColor = Color.FromArgb(247, 247, 247) 'Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.White ' Color.FromArgb(247, 247, 247) ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub

    Private Sub UCCashAccount_Load(sender As Object, e As EventArgs) Handles Me.Load
        isActionService = False
        DesignDGV(DGV_SrvName)
        DesignDGV(DGV_SubSrvName)

        'DGVCAName = Me.DGV_SrvName
        LoadIni()
    End Sub
    Private Sub LoadUnit()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select UName From TblUnit", con_off)
        da.Fill(ds, "A")
        Dim R As DataRow = ds.Tables("A").NewRow
        R("UName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        FrmServicesNewAdd.cboUnit.DataSource = ds.Tables("A")
        FrmServicesNewAdd.cboUnit.DisplayMember = "UName"
    End Sub

    'MenuStrip1.Font = Ft11
    'MenuStrip1.ForeColor = Color.White
    'MenuStrip1.Items.Clear()
    'MenuStrip1.Items.Add("ပြင်ရန်", Nothing, New EventHandler(AddressOf Edit_))
    'MenuStrip1.Items.Add("ဖျက်ရန်", Nothing, New EventHandler(AddressOf Dele))
    'MenuStrip1.Hide()

    'MenuStrip2.Font = Ft11
    'MenuStrip2.ForeColor = Color.White
    'MenuStrip2.Items.Clear()
    'MenuStrip2.Items.Add("ပြင်ရန်", Nothing, New EventHandler(AddressOf Edit_Acc))
    'MenuStrip2.Items.Add("ဖျက်ရန်", Nothing, New EventHandler(AddressOf Dele_Acc))
    'MenuStrip2.Hide()
    Public Sub LoadIni()
        Srv_AID = 0
        LoadUnit()
        Srv_AID = 0
        txtSrv_Name.Text = ""

        If x_VrInPoint = True Then
            DGV_SubSrvName.Columns(2).DefaultCellStyle.Format = "N2"
        Else
            DGV_SubSrvName.Columns(2).DefaultCellStyle.Format = "N0"
        End If
        LoadServicesName()
    End Sub
    Private Sub UC_P2_VisibleChanged(sender As Object, e As EventArgs) Handles Me.VisibleChanged
        If Me.Visible = False AndAlso isActionService = True Then
            Try
                Me.Cursor = Cursors.WaitCursor
                SendNoti("ServicesNew", "")
                Get_CloudTblServicesNewAll()
                Get_CloudTblServicesSub()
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
                SendNoti("ServicesNew", "")
                Get_CloudTblServicesNewAll()
                Get_CloudTblServicesSub()
                Me.Cursor = Cursors.Arrow
            Catch ex As Exception
                Me.Cursor = Cursors.Arrow
            End Try
        End If
    End Sub
    'Private Sub Button1_Click(sender As Object, e As EventArgs)
    '    BtnDelivery.AID.Text = ""
    '    BtnDelivery.ShowDialog()
    'End Sub
    'Private Sub MenuStrip1_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs)
    '    MenuStrip1.Hide()
    'End Sub
    'Private Sub MenuStrip1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs)
    '    Form_Gradient(Me.MenuStrip1, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    'End Sub
    'Private Sub DataGridView1_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles DGV_SrvName.MouseClick
    '    Try
    '        If DGV_SrvName.Rows.Count > 0 Then
    '            Dim hitTestInfo As DataGridView.HitTestInfo
    '            Dim RIndex As Integer = DGV_SrvName.Rows.GetRowCount(DataGridViewElementStates.Displayed)
    '            Dim IndexRow As Integer
    '            If RIndex > 0 Then
    '                For i As Integer = 0 To RIndex - 1
    '                    IndexRow = DGV_SrvName.CurrentRow.Index
    '                Next
    '            End If
    '            If (e.Button = Windows.Forms.MouseButtons.Right) Then
    '                hitTestInfo = DGV_SrvName.HitTest(e.X, e.Y)
    '                If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
    '                    MenuStrip1.Location = New Point(e.X, e.Y + 10)
    '                    MenuStrip1.Show()
    '                End If
    '            End If
    '        End If
    '    Catch ex As Exception
    '        MsgBox("Invalid Edit!")
    '    End Try
    'End Sub
    Public Sub LoadServicesName()
        Try
            Dim dt As New DataTable
            dt = Api_DtTable("http://" & ApiUrl & "/api/Setting/loadDGV_ServiceNew/" & DbName & "/" & RegKey)
            With DGV_SrvName
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 5
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "SName"
                    .Columns(2).DataPropertyName = "UName"
                    .Columns(3).DataPropertyName = "AID"
                    .Columns(4).DataPropertyName = "Price"
                    .Columns(4).Visible = False
                    .Columns(3).Visible = False
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                End If
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    'Private Sub Dele()
    '    MenuStrip1.Hide()
    '    Try
    '        Dim d2 As Integer = MessageBox.Show("You want to Delete?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '        If d2 = 6 Then
    '            Dim StSDrt As String = ""
    '            Dim AID_ As Integer = DGV_SrvName.CurrentRow.Cells(3).Value
    '            Dim Name_ As String = DGV_SrvName.CurrentRow.Cells(1).Value.ToString
    '            If AID_ > 0 Then ' check all Store in table
    '                Dim jsonObjectnew As New JObject()
    '                jsonObjectnew("AID") = AID_.ToString
    '                jsonObjectnew("Name_") = Name_
    '                jsonObjectnew("RegKey") = RegKey
    '                jsonObjectnew("RegAcNo") = RegAcNo
    '                Dim jsonToSendnew As String = jsonObjectnew.ToString() ' Sqlite ထဲက data ဖျက်ရန်ကျန်
    '                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/Dele_ServiceNew", jsonToSendnew)
    '                If responseDictnew.ContainsKey("message") Then
    '                    If responseDictnew("std") = 0 Then
    '                        isActionService = True
    '                        'SendNoti("Services", "")
    '                        DGV_SrvName.Rows.Remove(DGV_SrvName.CurrentRow)
    '                    End If
    '                    MsgBox(responseDictnew("message").ToString)
    '                End If
    '            End If
    '        End If
    '    Catch ex As Exception

    '    End Try
    'End Sub
    Private Sub DgvVr_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGV_SrvName.CellDoubleClick
        Try
            With FrmServicesNewAdd
                .txtOName.Text = DGV_SrvName.CurrentRow.Cells(1).Value.ToString
                .txtName.Text = DGV_SrvName.CurrentRow.Cells(1).Value.ToString
                .cboUnit.Text = DGV_SrvName.CurrentRow.Cells(2).Value.ToString
                '.txtPrice.Text = DGV_SrvName.CurrentRow.Cells(4).Value
                .AID.Text = DGV_SrvName.CurrentRow.Cells(3).Value
                .ShowDialog()
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    'Private Sub Edit_()
    '    MenuStrip1.Hide()
    '    Try
    '        With FrmServicesNewAdd
    '            .txtOName.Text = DGV_SrvName.CurrentRow.Cells(1).Value.ToString
    '            .txtName.Text = DGV_SrvName.CurrentRow.Cells(1).Value.ToString
    '            .cboUnit.Text = DGV_SrvName.CurrentRow.Cells(2).Value.ToString
    '            '.txtPrice.Text = DGV_SrvName.CurrentRow.Cells(4).Value
    '            .AID.Text = DGV_SrvName.CurrentRow.Cells(3).Value
    '            .ShowDialog()
    '        End With

    '    Catch ex As Exception

    '    End Try
    'End Sub

    Private Sub DGV_SrvName_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGV_SrvName.CellDoubleClick
        Try
            Dim AID_ As Integer = DGV_SrvName.CurrentRow.Cells(3).Value
            If AID_ > 0 Then
                Me.Cursor = Cursors.WaitCursor
                Srv_AID = AID_
                txtSrv_Name.Text = DGV_SrvName.CurrentRow.Cells(1).Value.ToString
                LoadSubServices(AID_)
            End If
            Me.Cursor = Cursors.Arrow
        Catch ex As Exception
            Srv_AID = 0
            txtSrv_Name.Text = ""
            Me.Cursor = Cursors.Arrow
        End Try

    End Sub
    Private Sub Button2_Click(sender As Object, e As EventArgs)
        'Dim x_ As Integer = Srv_AID ' ChangeNumber(txtCA_AID.Text)
        If Srv_AID > 0 Then
            With FrmSubServicesAdd
                .txtSrvName.Text = txtSrv_Name.Text
                .OldAccount = ""
                .ShowDialog()
            End With
        Else
            MsgBox("Select Cash Account!")
        End If
    End Sub
    Public Sub LoadSubServices(ByVal id As Integer)
        '        Select Case Top(200) AID, SrvAID, SubName, Price, rKey
        'From TblServicesSub
        'dt = Api_DtTable("http://" & ApiUrl & "/api/Setting/loadDGV_Service/" & DbName & "/" & RegKey)
        Dim dt As New DataTable
        dt = Api_DtTable("http://" & ApiUrl & "/api/Setting/loadDGV_SubService/" & DbName & "/" & RegKey & "/" & id)
        With DGV_SubSrvName
            .DataSource = Nothing
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                .AutoGenerateColumns = False
                .ColumnCount = 5
                'Row,SubName,Price,SrvAID,AID From TblServicesSub
                .Columns(0).DataPropertyName = "Row"
                .Columns(1).DataPropertyName = "SubName"
                .Columns(2).DataPropertyName = "Price"
                .Columns(3).DataPropertyName = "AID"
                .Columns(4).DataPropertyName = "SrvAID"
                .DataSource = dt
                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
            End If
        End With
    End Sub
    'New Account
    'Private Sub Edit_Acc()
    '    MenuStrip2.Hide()
    '    Try
    '        Dim AID_ As Integer = DGV_SubSrvName.CurrentRow.Cells(3).Value
    '        If AID_ > 0 Then
    '            With FrmSubServicesAdd
    '                .txtSrvName.Text = txtSrv_Name.Text
    '                .txtAmount.Text = DGV_SubSrvName.CurrentRow.Cells(1).Value.ToString
    '                .OldAccount = DGV_SubSrvName.CurrentRow.Cells(1).Value.ToString
    '                Srv_AID = DGV_SubSrvName.CurrentRow.Cells(4).Value
    '                .AID.Text = DGV_SubSrvName.CurrentRow.Cells(3).Value
    '                .ShowDialog()
    '            End With
    '        End If

    '    Catch ex As Exception

    '    End Try
    'End Sub
    Private Sub DGV_SubSrvName_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGV_SubSrvName.CellDoubleClick
        Try
            Dim AID_ As Integer = DGV_SubSrvName.CurrentRow.Cells(3).Value
            If AID_ > 0 Then
                With FrmSubServicesAdd
                    .txtSrvName.Text = txtSrv_Name.Text
                    .txtAmount.Text = DGV_SubSrvName.CurrentRow.Cells(1).Value.ToString
                    .OldAccount = DGV_SubSrvName.CurrentRow.Cells(1).Value.ToString
                    Srv_AID = DGV_SubSrvName.CurrentRow.Cells(4).Value
                    .AID.Text = DGV_SubSrvName.CurrentRow.Cells(3).Value
                    .ShowDialog()
                End With
            End If

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    'Private Sub Dele_Acc()
    '    MenuStrip2.Hide()
    '    Try
    '        Dim d2 As Integer = MessageBox.Show("You want to Delete?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '        If d2 = 6 Then
    '            Dim AID_ As Integer = DGV_SubSrvName.CurrentRow.Cells(3).Value
    '            Dim orderListnew As New List(Of Dictionary(Of String, String))()
    '            Dim jsonObjectnew As New JObject()
    '            jsonObjectnew("AID_") = AID_.ToString
    '            jsonObjectnew("RegKey") = RegKey
    '            Dim jsonToSendnew As String = jsonObjectnew.ToString()
    '            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/Dele_SubServices", jsonToSendnew)
    '            If responseDictnew.ContainsKey("message") Then
    '                If responseDictnew("std") = 0 Then
    '                    isActionService = True
    '                    DGV_SubSrvName.Rows.Remove(DGV_SubSrvName.CurrentRow)
    '                End If
    '                MsgBox(responseDictnew("message").ToString)
    '            End If
    '        End If
    '    Catch ex As Exception

    '    End Try
    'End Sub
    'Private Sub MenuStrip2_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs)
    '    MenuStrip2.Hide()
    'End Sub
    'Private Sub MenuStrip2_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs)
    '    Form_Gradient(Me.MenuStrip2, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    'End Sub
    'Private Sub DGV_CBName_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles DGV_SubSrvName.MouseClick
    '    Try
    '        If DGV_SubSrvName.Rows.Count > 0 Then
    '            Dim hitTestInfo As DataGridView.HitTestInfo
    '            Dim RIndex As Integer = DGV_SubSrvName.Rows.GetRowCount(DataGridViewElementStates.Displayed)
    '            Dim IndexRow As Integer
    '            If RIndex > 0 Then
    '                For i As Integer = 0 To RIndex - 1
    '                    IndexRow = DGV_SubSrvName.CurrentRow.Index
    '                Next
    '            End If
    '            If (e.Button = Windows.Forms.MouseButtons.Right) Then
    '                hitTestInfo = DGV_SubSrvName.HitTest(e.X, e.Y)
    '                If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
    '                    MenuStrip2.Location = New Point(e.X + DGV_SrvName.Width + 10, e.Y + 10)
    '                    MenuStrip2.Show()
    '                End If
    '            End If
    '        End If
    '    Catch ex As Exception
    '        MsgBox("Invalid Edit!")
    '    End Try
    'End Sub

    Private Sub BtnDelivery_Click(sender As Object, e As EventArgs) Handles BtnDelivery.Click
        FrmServicesNewAdd.AID.Text = ""
        FrmServicesNewAdd.ShowDialog()
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        If Srv_AID > 0 Then
            With FrmSubServicesAdd
                .txtSrvName.Text = txtSrv_Name.Text
                .OldAccount = ""
                .ShowDialog()
            End With
        Else
            MsgBox("Select Cash Account!")
        End If
    End Sub
End Class

