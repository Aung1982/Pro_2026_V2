Imports System.Data.SqlClient
Imports Newtonsoft.Json.Linq

Public Class FrmDeli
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
    Private Sub FrmDeli_Load(sender As Object, e As EventArgs) Handles Me.Load
        LoadDeli()
        'btnDeli.BackgroundImage = img_plus
        'btnMen.BackgroundImage = img_plus

        DesignDGV(DgvDeli)
        DesignDGV(DgvMen)

    End Sub


    'Private Sub Edit_Profile()
    '    MenuStrip1.Hide()
    '    If Intr_Condi = False Then
    '        MsgBox("Offline mode ဖြင့် ပြင်မရပါ")
    '        Exit Sub
    '    End If
    '    Try
    '        With FrmAddDeli
    '            Dim dt As DataTable
    '            dt = Api_DtTable("http://" & ApiUrl & "/api/Setting/Edit_Profile_Deli/" & DbName & "/" & DgvDeli.CurrentRow.Cells(6).Value & "/" & RegKey)
    '            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
    '                .txtName.Text = dt.Rows(0).Item("DName").ToString
    '                .txtPhNo.Text = dt.Rows(0).Item("PhNo").ToString
    '                .txtAddress.Text = dt.Rows(0).Item("Address").ToString
    '                .txtOrgName.Text = dt.Rows(0).Item("DName").ToString
    '                .txtTown.Text = dt.Rows(0).Item("Town").ToString
    '                'Dim Amt_ As Double = dt.Rows(0).Item("OAmt")
    '                '.txtYaAmt.Text = Amt_
    '                .AID.Text = dt.Rows(0).Item("AID").ToString
    '                .ShowDialog()
    '                LoadDeli()
    '                Exit Sub
    '            End If
    '        End With
    '    Catch ex As Exception
    '        MsgBox("Error: " & ex.Message)
    '    End Try
    'End Sub
    'Private Sub Del_Profile()
    '    MenuStrip1.Hide()
    '    If Intr_Condi = False Then
    '        MsgBox("Offline mode ဖြင့် ဖျက်မရပါ")
    '        Exit Sub
    '    End If
    '    Try
    '        Dim d2 As Integer = MessageBox.Show("You want to deli profile?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '        If d2 = 6 Then
    '            Dim jsonObjectnew As New JObject()
    '            jsonObjectnew("RegAcNo") = RegAcNo
    '            jsonObjectnew("RegKey") = RegKey
    '            jsonObjectnew("title") = DgvDeli.CurrentRow.Cells(1).Value.ToString
    '            jsonObjectnew("AID") = DgvDeli.CurrentRow.Cells(6).Value.ToString
    '            Dim jsonToSendnew As String = jsonObjectnew.ToString()
    '            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/Del_Profile", jsonToSendnew)
    '            If responseDictnew.ContainsKey("message") Then
    '                If responseDictnew("std") = 0 Then
    '                    CreateTBL_Off("Delete from TblDProfile Where AID = '" & DgvDeli.CurrentRow.Cells(6).Value.ToString() & "';" &
    '                                  "Delete from TblDMenProfile Where DAID = '" & DgvDeli.CurrentRow.Cells(6).Value.ToString() & "';")
    '                    DgvDeli.Rows.Remove(DgvDeli.CurrentRow)
    '                    DgvMen.DataSource = Nothing
    '                End If
    '                MsgBox(responseDictnew("message").ToString)
    '            End If
    '        End If
    '    Catch ex As Exception
    '        MsgBox("Error: " & ex.Message)
    '    End Try
    'End Sub



    'Private Sub DataGridView1_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvDeli.CellDoubleClick
    Private Sub Dgv_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles DgvDeli.MouseClick
        Try
            'If e.RowIndex < 0 Then Exit Sub
            If DgvDeli.CurrentCell.ColumnIndex <> 7 Then
                Dim clickedCellValue As String = DgvDeli.CurrentRow.Cells(6).Value.ToString
                LoadDeliMen(clickedCellValue)
            End If

            'End If
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub btnDeli_Click(sender As Object, e As EventArgs) Handles Button1.Click
        FrmAddDeli.txtClrs()
        FrmAddDeli.ShowDialog()
    End Sub

    Private Sub btnMen_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Try
            Dim clickedCellValue As String = DgvDeli.CurrentRow.Cells(6).Value.ToString
            If clickedCellValue <> "" Then
                FrmAddDeliMen.DAID.Text = clickedCellValue
                FrmAddDeliMen.ShowDialog()
            Else
                MsgBox("Select Deli!")
            End If
        Catch ex As Exception
            MsgBox("Select Deli!")
        End Try
    End Sub
    Public Sub LoadDeli()
        Try
            'With DgvDeli
            '    .DataSource = Nothing
            '    If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
            '        .AutoGenerateColumns = False
            '        .ColumnCount = 7
            '        .Columns(0).DataPropertyName = "Row"
            '        .Columns(1).DataPropertyName = "DName"
            '        .Columns(2).DataPropertyName = "PhNo"
            '        .Columns(3).DataPropertyName = "Address"
            '        .Columns(4).DataPropertyName = "Town"
            '        .Columns(5).DataPropertyName = "OAmt"
            '        .Columns(6).DataPropertyName = "AID"
            '        .DataSource = dt
            '        .DefaultCellStyle.WrapMode = DataGridViewTriState.True
            '        .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
            '    End If
            'End With
            DgvDeli.Rows.Clear()
            Me.Cursor = Cursors.WaitCursor
            Dim dt As DataTable
            dt = Api_DtTable("http://" & ApiUrl & "/api/Setting/LoadDeli/" & DbName & "/" & RegKey)
            Me.Cursor = Cursors.Arrow
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                For j As Integer = 0 To dt.Rows().Count - 1
                    DgvDeli.Rows.Add()
                    With dt.Rows(j)
                        DgvDeli.Rows(j).Cells(0).Value = .Item("Row").ToString
                        DgvDeli.Rows(j).Cells(1).Value = .Item("DName").ToString
                        DgvDeli.Rows(j).Cells(2).Value = .Item("PhNo").ToString
                        DgvDeli.Rows(j).Cells(3).Value = .Item("Address").ToString
                        DgvDeli.Rows(j).Cells(4).Value = .Item("Town").ToString
                        DgvDeli.Rows(j).Cells(5).Value = .Item("OAmt").ToString
                        DgvDeli.Rows(j).Cells(6).Value = .Item("AID").ToString
                    End With
                Next
                DgvDeli.DefaultCellStyle.WrapMode = DataGridViewTriState.True
                DgvDeli.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
            End If
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
        Me.Cursor = Cursors.Arrow
    End Sub
    Public Sub LoadDeliMen(ByVal DAID As Integer)
        Try
            Me.Cursor = Cursors.WaitCursor
            Dim dt As DataTable
            dt = Api_DtTable("http://" & ApiUrl & "/api/Setting/LoadDeliMen/" & DbName & "/" & RegKey & "/" & DAID)
            Me.Cursor = Cursors.Arrow
            'With DgvMen
            '    .DataSource = Nothing
            '    If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
            '        .AutoGenerateColumns = False
            '        .ColumnCount = 7
            '        .Columns(0).DataPropertyName = "Row"
            '        .Columns(1).DataPropertyName = "IDNo"
            '        .Columns(2).DataPropertyName = "MName"
            '        .Columns(3).DataPropertyName = "PhNo"
            '        .Columns(4).DataPropertyName = "Town"
            '        .Columns(5).DataPropertyName = "AID"
            '        .Columns(6).DataPropertyName = "DAID"
            '        .DataSource = dt
            '        .DefaultCellStyle.WrapMode = DataGridViewTriState.True
            '        .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
            '    End If
            'End With
            DgvMen.Rows.Clear()
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                For j As Integer = 0 To dt.Rows().Count - 1
                    DgvMen.Rows.Add()
                    With dt.Rows(j)
                        DgvMen.Rows(j).Cells(0).Value = .Item("Row").ToString
                        DgvMen.Rows(j).Cells(1).Value = .Item("IDNo").ToString
                        DgvMen.Rows(j).Cells(2).Value = .Item("MName").ToString
                        DgvMen.Rows(j).Cells(3).Value = .Item("PhNo").ToString
                        DgvMen.Rows(j).Cells(4).Value = .Item("Town").ToString
                        DgvMen.Rows(j).Cells(5).Value = .Item("AID").ToString
                        DgvMen.Rows(j).Cells(6).Value = .Item("DAID").ToString
                    End With
                Next
                DgvMen.DefaultCellStyle.WrapMode = DataGridViewTriState.True
                DgvMen.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
            End If
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
        Me.Cursor = Cursors.Arrow
    End Sub
    'Public Sub LoadDeli()
    '    Try
    '        'Dim Sq As String = "Select ROW_NUMBER() OVER(ORDER BY DName ASC) AS Row,AID,DName,PhNo,Address,OAmt,Town From TblDProfile where rKey = '" &
    '        '    RegKey & "'  Order by DName"
    '        'Dim da As SqlDataAdapter
    '        'Dim ds As New DataSet
    '        'da = New SqlDataAdapter(Sq, conn)
    '        'da.Fill(ds, "E")
    '        'With DgvDeli
    '        '    .DataSource = Nothing
    '        '    If ds.Tables("E").Rows().Count > 0 Then
    '        '        .AutoGenerateColumns = False
    '        '        .ColumnCount = 7
    '        '        .Columns(0).DataPropertyName = "Row"
    '        '        .Columns(1).DataPropertyName = "DName"
    '        '        .Columns(2).DataPropertyName = "PhNo"
    '        '        .Columns(3).DataPropertyName = "Address"
    '        '        .Columns(4).DataPropertyName = "Town"
    '        '        .Columns(5).DataPropertyName = "OAmt"
    '        '        .Columns(6).DataPropertyName = "AID"
    '        '        .DataSource = ds.Tables("E")
    '        '        .DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '        '        .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
    '        '    End If
    '        'End With
    '    Catch ex As Exception
    '        MsgBox("Error: " & ex.Message)
    '    End Try
    'End Sub
    'Public Sub LoadDeliMen(ByVal DAID As Integer)
    '    Try
    '        'Dim Sq As String = "Select ROW_NUMBER() OVER(ORDER BY MName ASC) AS Row,AID,DAID,IDNo,MName,PhNo,Town From TblDMenProfile Where DAID = '" &
    '        '    DAID & "' and rKey = '" & RegKey & "' Order by MName"
    '        'Dim da As SqlDataAdapter
    '        'Dim ds As New DataSet
    '        'da = New SqlDataAdapter(Sq, conn)
    '        'da.Fill(ds, "E")
    '        'With DgvMen
    '        '    .DataSource = Nothing
    '        '    If ds.Tables("E").Rows().Count > 0 Then
    '        '        .AutoGenerateColumns = False
    '        '        .ColumnCount = 7
    '        '        .Columns(0).DataPropertyName = "Row"
    '        '        .Columns(1).DataPropertyName = "IDNo"
    '        '        .Columns(2).DataPropertyName = "MName"
    '        '        .Columns(3).DataPropertyName = "PhNo"
    '        '        .Columns(4).DataPropertyName = "Town"
    '        '        .Columns(5).DataPropertyName = "AID"
    '        '        .Columns(6).DataPropertyName = "DAID"
    '        '        .DataSource = ds.Tables("E")
    '        '        .DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '        '        .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
    '        '    End If
    '        'End With
    '    Catch ex As Exception
    '        MsgBox("Error: " & ex.Message)
    '    End Try
    'End Sub

    Private Sub DgvDeli_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DgvDeli.CellFormatting
        If e.RowIndex < 0 Then Exit Sub
        If DgvDeli.Columns(e.ColumnIndex).Name = "Column8" Then
            e.Value = My.Resources.Resources.book_in_dgv
            e.FormattingApplied = True
        End If
    End Sub
    Private Sub DgvDeli_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvDeli.CellClick
        If e.RowIndex < 0 Then Exit Sub
        If DgvDeli.Columns(e.ColumnIndex).Name = "Column8" Then
            If Intr_Condi = False Then
                MsgBox("Offline mode ဖြင့် ပြင်မရပါ")
                Exit Sub
            End If
            Try
                With FrmAddDeli
                    Dim dt As DataTable
                    dt = Api_DtTable("http://" & ApiUrl & "/api/Setting/Edit_Profile_Deli/" & DbName & "/" & DgvDeli.CurrentRow.Cells(6).Value & "/" & RegKey)
                    If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                        .txtName.Text = dt.Rows(0).Item("DName").ToString
                        .txtPhNo.Text = dt.Rows(0).Item("PhNo").ToString
                        .txtAddress.Text = dt.Rows(0).Item("Address").ToString
                        .txtOrgName.Text = dt.Rows(0).Item("DName").ToString
                        .txtTown.Text = dt.Rows(0).Item("Town").ToString
                        .AID.Text = dt.Rows(0).Item("AID").ToString
                        .ShowDialog()
                        LoadDeli()
                        Exit Sub
                    End If
                End With
            Catch ex As Exception
                MsgBox("Error: " & ex.Message)
            End Try
        End If
    End Sub
    'Rider

    Private Sub DgvMen_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DgvMen.CellFormatting
        If e.RowIndex < 0 Then Exit Sub
        If DgvMen.Columns(e.ColumnIndex).Name = "Column9" Then
            e.Value = My.Resources.Resources.book_in_dgv
            e.FormattingApplied = True
        End If
    End Sub
    Private Sub DgvMen_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvMen.CellClick
        If e.RowIndex < 0 Then Exit Sub
        If DgvMen.Columns(e.ColumnIndex).Name = "Column9" Then
            If Intr_Condi = False Then
                MsgBox("Offline mode ဖြင့် ပြင်မရပါ")
                Exit Sub
            End If
            Try
                'Row,AID,DAID,IDNo,MName,PhNo,Town
                With FrmAddDeliMen
                    Dim dt As DataTable
                    dt = Api_DtTable("http://" & ApiUrl & "/api/Setting/Edit_DMen/" & DbName & "/" & DgvMen.CurrentRow.Cells(5).Value & "/" & RegKey)
                    If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                        .txtName.Text = dt.Rows(0).Item("MName").ToString
                        .txtPhNo.Text = dt.Rows(0).Item("PhNo").ToString
                        .txtIDNo.Text = dt.Rows(0).Item("IDNo").ToString
                        .txtOrgName.Text = dt.Rows(0).Item("MName").ToString
                        .txtTown.Text = dt.Rows(0).Item("Town").ToString
                        .AID.Text = dt.Rows(0).Item("AID").ToString
                        .DAID.Text = dt.Rows(0).Item("DAID").ToString
                        .ShowDialog()
                        LoadDeli()
                        Exit Sub
                    End If
                End With
            Catch ex As Exception
                MsgBox("Error: " & ex.Message)
            End Try
        End If
    End Sub
End Class