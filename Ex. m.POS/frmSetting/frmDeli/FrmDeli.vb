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

    Private Sub DgvMen_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvMen.CellDoubleClick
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
    End Sub

    Private Sub DgvDeli_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvDeli.CellDoubleClick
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
            'If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
            Dim clickedCellValue As String = DgvDeli.CurrentRow.Cells(6).Value.ToString
            LoadDeliMen(clickedCellValue)
            'End If
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub btnDeli_Click(sender As Object, e As EventArgs) Handles btnDeli.Click, Label17.Click
        FrmAddDeli.txtClrs()
        FrmAddDeli.ShowDialog()
    End Sub

    Private Sub btnMen_Click(sender As Object, e As EventArgs) Handles btnMen.Click, Label1.Click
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
            Dim Sq As String = "Select ROW_NUMBER() OVER(ORDER BY DName ASC) AS Row,AID,DName,PhNo,Address,OAmt,Town From TblDProfile where rKey = '" &
                RegKey & "'  Order by DName"
            'Dim da As SqlDataAdapter
            'Dim ds As New DataSet
            'da = New SqlDataAdapter(Sq, conn)
            'da.Fill(ds, "E")
            Dim dt As DataTable
            dt = Api_DtTable("http://" & ApiUrl & "/api/Setting/LoadDeli/" & DbName & "/" & RegKey)
            With DgvDeli
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 7
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "DName"
                    .Columns(2).DataPropertyName = "PhNo"
                    .Columns(3).DataPropertyName = "Address"
                    .Columns(4).DataPropertyName = "Town"
                    .Columns(5).DataPropertyName = "OAmt"
                    .Columns(6).DataPropertyName = "AID"
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                End If
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    Public Sub LoadDeliMen(ByVal DAID As Integer)
        Try
            'Dim Sq As String = "Select ROW_NUMBER() OVER(ORDER BY MName ASC) AS Row,AID,DAID,IDNo,MName,PhNo,Town From TblDMenProfile Where DAID = '" &
            '    DAID & "' and rKey = '" & RegKey & "' Order by MName"
            'Dim da As SqlDataAdapter
            'Dim ds As New DataSet
            'da = New SqlDataAdapter(Sq, conn)
            'da.Fill(ds, "E")
            Dim dt As DataTable
            dt = Api_DtTable("http://" & ApiUrl & "/api/Setting/LoadDeliMen/" & DbName & "/" & RegKey & "/" & DAID)
            With DgvMen
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 7
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDNo"
                    .Columns(2).DataPropertyName = "MName"
                    .Columns(3).DataPropertyName = "PhNo"
                    .Columns(4).DataPropertyName = "Town"
                    .Columns(5).DataPropertyName = "AID"
                    .Columns(6).DataPropertyName = "DAID"
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                End If
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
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
End Class