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

    Private Sub UCCashAccount_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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
    Public Async Sub LoadServicesName()
        Try
            DGV_SrvName.Rows.Clear()
            Dim dt As New DataTable
            Me.Cursor = Cursors.WaitCursor
            dt = Await Api_DtTable("http://" & ApiUrl & "/api/Setting/loadDGV_ServiceNew/" & DbName & "/" & RegKey)
            Me.Cursor = Cursors.Arrow
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                For j As Integer = 0 To dt.Rows().Count - 1
                    DGV_SrvName.Rows.Add()
                    With dt.Rows(j)
                        DGV_SrvName.Rows(j).Cells(0).Value = .Item("Row").ToString
                        DGV_SrvName.Rows(j).Cells(1).Value = .Item("SName").ToString
                        DGV_SrvName.Rows(j).Cells(2).Value = .Item("UName").ToString
                        DGV_SrvName.Rows(j).Cells(3).Value = .Item("AID").ToString
                        DGV_SrvName.Rows(j).Cells(4).Value = .Item("Price").ToString
                    End With
                Next
                DGV_SrvName.Columns(4).Visible = False
                DGV_SrvName.Columns(3).Visible = False
                DGV_SrvName.DefaultCellStyle.WrapMode = DataGridViewTriState.True
                DGV_SrvName.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        Me.Cursor = Cursors.Arrow
    End Sub

    Private Sub DGV_SrvName_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles DGV_SrvName.MouseClick
        Try
            If DGV_SrvName.CurrentCell.ColumnIndex <> 5 Then
                Dim AID_ As Integer = DGV_SrvName.CurrentRow.Cells(3).Value
                If AID_ > 0 Then
                    Srv_AID = AID_
                    txtSrv_Name.Text = DGV_SrvName.CurrentRow.Cells(1).Value.ToString
                    LoadSubServices(AID_)
                End If
            End If
        Catch ex As Exception
            Srv_AID = 0
            txtSrv_Name.Text = ""
        End Try
    End Sub
    Private Sub Button2_Click(sender As Object, e As EventArgs)

    End Sub
    Public Async Sub LoadSubServices(ByVal id As Integer)
        Try
            DGV_SubSrvName.Rows.Clear()
            Dim dt As New DataTable
            Me.Cursor = Cursors.WaitCursor
            dt = Await Api_DtTable("http://" & ApiUrl & "/api/Setting/loadDGV_SubService/" & DbName & "/" & RegKey & "/" & id)
            Me.Cursor = Cursors.Arrow
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                For j As Integer = 0 To dt.Rows().Count - 1
                    DGV_SubSrvName.Rows.Add()
                    With dt.Rows(j)
                        DGV_SubSrvName.Rows(j).Cells(0).Value = .Item("Row").ToString
                        DGV_SubSrvName.Rows(j).Cells(1).Value = .Item("SubName").ToString
                        DGV_SubSrvName.Rows(j).Cells(2).Value = .Item("Price").ToString
                        DGV_SubSrvName.Rows(j).Cells(3).Value = .Item("AID").ToString
                        DGV_SubSrvName.Rows(j).Cells(4).Value = .Item("SrvAID").ToString
                    End With
                Next
                DGV_SubSrvName.DefaultCellStyle.WrapMode = DataGridViewTriState.True
                DGV_SubSrvName.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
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
    Private Sub BtnDelivery_Click(sender As Object, e As EventArgs) Handles Button2.Click
        FrmServicesNewAdd.AID.Text = ""
        FrmServicesNewAdd.ShowDialog()
    End Sub
    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles Button3.Click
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
    Private Sub DGV_SrvName_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DGV_SrvName.CellFormatting
        If e.RowIndex < 0 Then Exit Sub
        If DGV_SrvName.Columns(e.ColumnIndex).Name = "Column7" Then
            e.Value = My.Resources.Resources.book_in_dgv
            e.FormattingApplied = True
        End If
    End Sub
    Private Sub DGV_SrvName_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGV_SrvName.CellClick
        If e.RowIndex < 0 Then Exit Sub
        If DGV_SrvName.Columns(e.ColumnIndex).Name = "Column7" Then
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
        End If
    End Sub
    Private Sub DGV_SubSrvName_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DGV_SubSrvName.CellFormatting
        If e.RowIndex < 0 Then Exit Sub
        If DGV_SubSrvName.Columns(e.ColumnIndex).Name = "Column8" Then
            e.Value = My.Resources.Resources.book_in_dgv
            e.FormattingApplied = True
        End If
    End Sub
    Private Sub DGV_SubSrvName_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGV_SubSrvName.CellClick
        If e.RowIndex < 0 Then Exit Sub
        If DGV_SubSrvName.Columns(e.ColumnIndex).Name = "Column8" Then
            Try
                Dim AID_ As Integer = DGV_SubSrvName.CurrentRow.Cells(3).Value
                If AID_ > 0 Then
                    With FrmSubServicesAdd
                        .txtSrvName.Text = txtSrv_Name.Text
                        .txtAmount.Text = DGV_SubSrvName.CurrentRow.Cells(2).Value.ToString
                        .OldAccount = DGV_SubSrvName.CurrentRow.Cells(1).Value.ToString
                        Srv_AID = DGV_SubSrvName.CurrentRow.Cells(4).Value
                        .AID.Text = DGV_SubSrvName.CurrentRow.Cells(3).Value
                        .txtSubSrvName.Text = DGV_SubSrvName.CurrentRow.Cells(1).Value.ToString
                        .ShowDialog()
                    End With
                End If

            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If
    End Sub
    Private Sub FrmServicesSetting_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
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
End Class

