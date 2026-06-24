Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports System.IO
Imports System.Reflection.Emit
Imports Newtonsoft.Json.Linq

Public Class FrmCustomerList
    Private Sub LoadCustCatg()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select Category From TblCusSupCatg Where Type = 'Cust'", con_off)
        da.Fill(ds, "A")

        Dim R As DataRow = ds.Tables("A").NewRow
        R("Category") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        cboCategory.DataSource = ds.Tables("A")
        cboCategory.DisplayMember = "Category"
    End Sub
    Private Sub LoadTextFiles()
        Dim fl As String = Application.StartupPath & "\Division.txt"
        If System.IO.File.Exists(fl) Then
            Dim lines As String() = File.ReadAllLines(fl)
            FrmAddCustomer.cboDivision.Items.Clear()
            FrmAddCustomer.cboDivision.Items.AddRange(lines)
        End If
    End Sub
    Private Sub txtSCName_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSCName.TextChanged
        If cboSearchType.Text <> "" Then
            If txtSCName.Text <> "" Then
                Dim fit As String = "CName"
                Select Case cboSearchType.Text
                    Case "အမည်"
                        fit = "CName"
                    Case "ဖုန်းနံပါတ်"
                        fit = "PhNo"
                    Case "မြို့"
                        fit = "Town"
                End Select
                Dim Catg_ As String = ""
                If cboCategory.Text <> "" Then
                    Catg_ = " AND UPPER(Category) = UPPER('" & cboCategory.Text & "') "
                End If
                LoadCustomer(" Where UPPER(" & fit & ") like UPPER('%" & txtSCName.Text & "%') " & Catg_ & " order by CName")
            Else
                Dim Catg_ As String = ""
                If cboCategory.Text <> "" Then
                    Catg_ = " WHERE UPPER(Category) = UPPER('" & cboCategory.Text & "')"
                End If
                LoadCustomer(Catg_)
            End If
        End If
    End Sub
    'TblCProfile (CName,PhNo,Address,OAmt,rKey,Remark,limitAmt)

    Private Sub SelectData()
        Try
            Dim n_ As String = DGV_AllList.CurrentRow.Cells(1).Value
            txtSCName.Focus()
            Dim cAID As String = DGV_AllList.CurrentRow.Cells(4).Value.ToString
            If cAID <> "" Then
                UCSale.CustName = n_ ' txtSCName.Text
                UCSale.CustID = cAID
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
                    Dim n_ As String = DGV_AllList.CurrentRow.Cells(1).Value
                    txtSCName.Focus()
                    Dim cAID As String = DGV_AllList.CurrentRow.Cells(4).Value.ToString
                    If cAID <> "" Then
                        UCSale.CustName = n_ ' txtSCName.Text
                        UCSale.CustID = cAID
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
                Dim cAID As String = GetID_to_String_off("Select AID From TblCProfile Where CName = '" & txtSCName.Text & "' LIMIT 1")
                If cAID <> "" Then
                    Dim n_ As String = GetID_to_String_off("Select AID From TblCProfile Where AID = '" & cAID & "' LIMIT 1")
                    UCSale.CustName = txtSCName.Text
                    UCSale.CustID = cAID
                    Me.Close()
                End If
        End Select
    End Sub
    Private Sub DesignDGV(ByVal dgv As DataGridView)
        With dgv
            .RowTemplate.Height = 38
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft11
            .ColumnHeadersDefaultCellStyle.Font = Ft11
            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(125, 125, 125)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(125, 125, 125)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(125, 125, 125)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White
            .AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 247, 247) '  Color.WhiteSmoke
            .GridColor = Color.FromArgb(190, 190, 190)
            .DefaultCellStyle.BackColor = Color.FromArgb(247, 247, 247) 'Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.White ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub
    Private Sub FrmAddCustomerList_Load(sender As Object, e As EventArgs) Handles Me.Load
        LoadTextFiles()
        LoadCustomer("")
        DesignDGV(DGV_AllList)
        txtSCName.Text = ""
        cboSearchType.SelectedIndex = 0
        LoadCustCatg()
    End Sub

    Private Async Sub Edit_Profile()
        If Intr_Condi = False Then
            MsgBox("Offline mode ဖြင့် ပြင်မရပါ")
            Exit Sub
        End If
        Try
            With FrmAddCustomer
                Dim CName_ As String = ""
                Dim jsonObject As New JObject()
                jsonObject("RegKey") = RegKey
                jsonObject("AID") = DGV_AllList.CurrentRow.Cells(4).Value.ToString
                Dim jsonToSend As String = jsonObject.ToString()
                Dim dt As DataTable
                Dim api As ApiResult = Await PostJsonToApi_DT("Sale/Edit_Profile_Customer_2", jsonToSend)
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
                    .cboTown.Text = dt.Rows(0).Item("Town").ToString
                    .cboDivision.Text = dt.Rows(0).Item("Division").ToString
                    Dim Amt_ As Double = dt.Rows(0).Item("OAmt")
                    .AID.Text = dt.Rows(0).Item("AID").ToString
                    .txtRemark.Text = dt.Rows(0).Item("Remark").ToString
                    .ShowDialog()
                    LoadCustomer("")
                    Exit Sub
                End If
            End With
        Catch ex As Exception

        End Try
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        FrmAddCustomer.ShowDialog()
        Dim cAID As String = GetID_to_String_off("Select CName From TblCProfile Order by AID DESC LIMIT 1")
        txtSCName.Text = cAID
    End Sub

    Private Sub Dgv_Refund_CellContentClick(sender As System.Object, e As DataGridViewCellEventArgs) Handles DGV_AllList.CellContentClick
        Try
            Dim senderGrid = DirectCast(sender, DataGridView)
            If TypeOf senderGrid.Columns(e.ColumnIndex) Is DataGridViewButtonColumn AndAlso
            e.RowIndex >= 0 Then
                Dim CAid As Integer = DGV_AllList.CurrentRow.Cells(4).Value
                If e.ColumnIndex = 8 Then
                    GetCredit(CAid)
                End If
                If e.ColumnIndex = 7 Then
                    GetPoint(CAid)
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Async Sub GetCredit(ByVal id As Integer)
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("CAID") = id.ToString()
            jsonObject("MeText") = Me.Text
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("Cash/cboName_TextChanged_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                DGV_AllList.CurrentRow.Cells(8).Value = dt.Rows(0).Item("Amt").ToString
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        Me.Cursor = Cursors.Arrow
    End Sub
    Private Async Sub GetPoint(ByVal id As Integer)
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("CAID") = id
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("Cash/GetCustPoint", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                DGV_AllList.CurrentRow.Cells(7).Value = dt.Rows(0).Item("PointAmt").ToString
            End If
        Catch Ex As Exception
            MsgBox(Ex.Message)
        End Try
        Me.Cursor = Cursors.Arrow
    End Sub
    Private Sub LoadCustomer(ByVal v1 As String)
        DGV_AllList.Columns(8).Visible = is_PointUsed
        DGV_AllList.Rows.Clear()
        Dim dt As DataTable
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select  AID,CName,PhNo,Address,Town,Division From TblCProfile " & v1, con_off)
        da.Fill(ds, "A")
        dt = ds.Tables("A")
        If ds.Tables("A").Rows().Count > 0 Then
            For j As Integer = 0 To ds.Tables("A").Rows().Count - 1
                DGV_AllList.Rows.Add()
                With ds.Tables("A").Rows(j)
                    DGV_AllList.Rows(j).Cells(0).Value = j + 1
                    DGV_AllList.Rows(j).Cells(1).Value = .Item("CName").ToString
                    DGV_AllList.Rows(j).Cells(2).Value = .Item("PhNo").ToString
                    DGV_AllList.Rows(j).Cells(3).Value = .Item("Address").ToString
                    DGV_AllList.Rows(j).Cells(4).Value = .Item("AID")
                    DGV_AllList.Rows(j).Cells(5).Value = .Item("Town").ToString
                    DGV_AllList.Rows(j).Cells(6).Value = .Item("Division").ToString
                    DGV_AllList.Rows(j).Cells(7).Value = "Point"
                    DGV_AllList.Rows(j).Cells(8).Value = "အကြွေး"
                    DGV_AllList.Rows(j).Height = 30
                    DGV_AllList.Rows(j).DefaultCellStyle.Font = Ft11

                End With
            Next
        End If
    End Sub
    Private Sub DataGridView1_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DGV_AllList.CellFormatting
        If e.RowIndex < 0 Then Exit Sub
        If DGV_AllList.Columns(e.ColumnIndex).Name = "Column6" Then
            e.Value = My.Resources.Resources.dgv_in_select
            e.FormattingApplied = True

        ElseIf DGV_AllList.Columns(e.ColumnIndex).Name = "Column7" Then
            e.Value = My.Resources.Resources.book_in_dgv
            e.FormattingApplied = True
        End If
    End Sub
    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGV_AllList.CellClick
        If e.RowIndex < 0 Then Exit Sub
        If DGV_AllList.Columns(e.ColumnIndex).Name = "Column6" Then
            SelectData()
        ElseIf DGV_AllList.Columns(e.ColumnIndex).Name = "Column7" Then
            Try
                Edit_Profile()
            Catch ex As Exception

            End Try
        End If
    End Sub
End Class