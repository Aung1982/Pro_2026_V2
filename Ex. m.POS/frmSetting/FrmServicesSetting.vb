Imports System.Data.SQLite
Imports System.Security.Cryptography
Imports System.Threading
Imports Newtonsoft.Json.Linq

Public Class FrmServicesSetting
    Public isActionService As Boolean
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

    Private Sub UCCashAccount_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        isActionService = False
        DesignDGV(DGV_SubSrvName)
        LoadServicesName()

        LoadIni()
    End Sub

    Public Sub LoadIni()
        If x_VrInPoint = True Then
            DGV_SubSrvName.Columns(2).DefaultCellStyle.Format = "N2"
        Else
            DGV_SubSrvName.Columns(2).DefaultCellStyle.Format = "N0"
        End If
        LoadServicesName()
    End Sub
    Public Async Sub LoadServicesName()
        Try
            Dim dt As New DataTable
            Me.Cursor = Cursors.WaitCursor
            dt = Await Api_DtTable(HttpPrefix &  "/api/Setting/loadDGV_ServiceNew/" & DbName & "/" & RegKey)
            Me.Cursor = Cursors.Arrow
            cboSaveCatg.DataSource = dt
            cboSaveCatg.DisplayMember = "SName"

            cboFindCatg.DataSource = dt
            cboFindCatg.DisplayMember = "SName"
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        Me.Cursor = Cursors.Arrow
    End Sub
    'If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
    'For j As Integer = 0 To dt.Rows().Count - 1
    '    DGV_SrvName.Rows.Add()
    '    With dt.Rows(j)
    '        DGV_SrvName.Rows(j).Cells(0).Value = .Item("Row").ToString
    '        DGV_SrvName.Rows(j).Cells(1).Value = .Item("SName").ToString
    '        DGV_SrvName.Rows(j).Cells(2).Value = .Item("UName").ToString
    '        DGV_SrvName.Rows(j).Cells(3).Value = .Item("AID").ToString
    '        DGV_SrvName.Rows(j).Cells(4).Value = .Item("Price").ToString
    '    End With
    'Next
    'DGV_SrvName.Columns(4).Visible = False
    'DGV_SrvName.Columns(3).Visible = False
    'DGV_SrvName.DefaultCellStyle.WrapMode = DataGridViewTriState.True
    'DGV_SrvName.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
    'End If
    Public Async Sub LoadSubServices(ByVal catg As String)
        Try
            lblSearchType.Text = catg
            DGV_SubSrvName.Rows.Clear()
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("Srv_Catg") = catg
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("Setting/loadDGV_SubService_2026", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                For j As Integer = 0 To dt.Rows().Count - 1
                    DGV_SubSrvName.Rows.Add()
                    With dt.Rows(j)
                        DGV_SubSrvName.Rows(j).Cells(0).Value = .Item("Row").ToString
                        DGV_SubSrvName.Rows(j).Cells(1).Value = .Item("SubName").ToString
                        DGV_SubSrvName.Rows(j).Cells(2).Value = .Item("Price").ToString
                        DGV_SubSrvName.Rows(j).Cells(3).Value = .Item("AID").ToString
                        DGV_SubSrvName.Rows(j).Cells(4).Value = .Item("SrvAID").ToString
                        DGV_SubSrvName.Rows(j).Cells(7).Value = .Item("Catg").ToString
                    End With
                Next
                DGV_SubSrvName.DefaultCellStyle.WrapMode = DataGridViewTriState.True
                DGV_SubSrvName.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub



    Private Sub DGV_SubSrvName_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DGV_SubSrvName.CellFormatting
        If e.RowIndex < 0 Then Exit Sub
        If DGV_SubSrvName.Columns(e.ColumnIndex).Name = "Column8" Then
            e.Value = My.Resources.Resources.Edit_last_edit
            e.FormattingApplied = True
        ElseIf DGV_SubSrvName.Columns(e.ColumnIndex).Name = "Column1" Then
            e.Value = My.Resources.Resources.delete_7_2026
            e.FormattingApplied = True
        End If
    End Sub
    Private Sub DGV_SubSrvName_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGV_SubSrvName.CellClick
        If e.RowIndex < 0 Then Exit Sub
        If DGV_SubSrvName.Columns(e.ColumnIndex).Name = "Column8" Then
            Try
                Dim AID_ As Integer = DGV_SubSrvName.CurrentRow.Cells(3).Value
                If AID_ > 0 Then
                    cboSaveCatg.SelectedText = DGV_SubSrvName.CurrentRow.Cells(7).Value.ToString
                    txtAmount.Text = DGV_SubSrvName.CurrentRow.Cells(2).Value.ToString
                    txtOName.Text = DGV_SubSrvName.CurrentRow.Cells(1).Value.ToString
                    AID.Text = DGV_SubSrvName.CurrentRow.Cells(3).Value
                    txtSubSrvName.Text = DGV_SubSrvName.CurrentRow.Cells(1).Value.ToString
                End If
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        ElseIf DGV_SubSrvName.Columns(e.ColumnIndex).Name = "Column1" Then
            Delete_Service()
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

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        With FrmServiceCatg
            .ShowDialog()
            If .isUpdate Then
                LoadServicesName()
            End If
        End With
    End Sub
    Private Sub txtAccount_KeyDown(sender As Object, e As KeyEventArgs) Handles txtAmount.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                SaveAndUpdate()
        End Select
    End Sub
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        SaveAndUpdate()
    End Sub
    Private Sub SaveAndUpdate()
        Try
            If cboSaveCatg.Text = "" Then
                MsgBox("အမျိုးအစားရွေးချယ်ပါ!")
                Exit Sub
            End If
            If txtSubSrvName.Text = "" Then
                MsgBox("ဝန်ဆောင်မှုအမည်ထည့်ပါ!")
                Exit Sub
            End If
            If AID.Text <> "" And txtOName.Text = "" Then
                MsgBox("Invalid Data!")
                Exit Sub
            End If
            'Dim Srv_AID As Integer = ChangeNumber(FrmServicesSetting.Srv_AID)
            Dim orderListnew As New List(Of Dictionary(Of String, String))()
            Dim jsonObjectnew As New JObject()
            jsonObjectnew("Srv_Catg") = cboSaveCatg.Text
            jsonObjectnew("AID") = AID.Text
            jsonObjectnew("SubSrvName") = txtSubSrvName.Text
            jsonObjectnew("Amount") = ChangeNumber(txtAmount.Text).ToString
            jsonObjectnew("RegKey") = RegKey
            jsonObjectnew("OldAccount") = txtOName.Text
            Me.Cursor = Cursors.WaitCursor
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/Save_SubServiceName_2026", jsonToSendnew) 'Save_SubServiceName_2026
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    If responseDictnew("sqlite").ToString() <> "" Then
                        CreateTBL_Off(responseDictnew("sqlite").ToString())
                    End If
                    txtAmount.Text = ""
                    AID.Text = ""
                    txtOName.Text = ""
                    isActionService = True
                    LoadSubServices(cboSaveCatg.Text)
                    txtOName.Focus()
                End If
                MsgBox(responseDictnew("message").ToString)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        Me.Cursor = Cursors.Arrow
        Me.Close()
    End Sub
    Private Sub Delete_Service()
        Try
            Dim d2 As Integer = MessageBox.Show("You want to Delete?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim AID_ As Integer = ChangeNumber(AID.Text)
                Dim orderListnew As New List(Of Dictionary(Of String, String))()
                Dim jsonObjectnew As New JObject()
                jsonObjectnew("AID_") = DGV_SubSrvName.CurrentRow.Cells(3).Value.ToString ' AID_.ToString
                jsonObjectnew("RegKey") = RegKey
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Me.Cursor = Cursors.WaitCursor
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/Dele_SubServices", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        isActionService = True
                        DGV_SubSrvName.Rows.Remove(DGV_SubSrvName.CurrentRow)
                    End If
                    txtAmount.Text = ""
                    AID.Text = ""
                    txtOName.Text = ""
                    isActionService = True
                    txtOName.Focus()
                    MsgBox(responseDictnew("message").ToString)
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        Me.Cursor = Cursors.Arrow
        Me.Close()
    End Sub

    Private Sub PictureBox1_Click_1(sender As Object, e As EventArgs) Handles PictureBox1.Click
        If cboFindCatg.Text = "" Then
            MsgBox("အမျိုးအစားရွေးချယ်ပါ!")
            Exit Sub
        End If
        LoadSubServices(cboFindCatg.Text)
    End Sub
End Class

