Imports System.Data.SqlClient
Imports Newtonsoft.Json.Linq

Public Class FrmDeli
    Private Sub DesignDGV(ByVal dgv As DataGridView)
        With dgv
            .BorderStyle = BorderStyle.FixedSingle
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
    Private Sub FrmDeli_Load(sender As Object, e As EventArgs) Handles Me.Load
        LoadDeli()
        'btnDeli.BackgroundImage = img_plus
        'btnMen.BackgroundImage = img_plus

        DesignDGV(DgvDeli)
        DesignDGV(DgvMen)

        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("Deli ပြင်ရန်", Nothing, New EventHandler(AddressOf Edit_Profile))
        MenuStrip1.Items.Add("Deli ဖျက်ရန်", Nothing, New EventHandler(AddressOf Del_Profile))
        MenuStrip1.Hide()

        MenuStrip2.Font = Ft11
        MenuStrip2.ForeColor = Color.White
        MenuStrip2.Items.Clear()
        MenuStrip2.Items.Add("Delivery Men ပြင်ရန်", Nothing, New EventHandler(AddressOf Edit_DMen))
        MenuStrip2.Items.Add("Delivery Men ဖျက်ရန်", Nothing, New EventHandler(AddressOf Del_DMen))
        MenuStrip2.Hide()
    End Sub
    Private Sub Edit_DMen()
        MenuStrip2.Hide()
        If Intr_Condi = False Then
            MsgBox("Offline mode ဖြင့် ပြင်မရပါ")
            Exit Sub
        End If
        Try
            'Row,AID,DAID,IDNo,MName,PhNo,Town
            With FrmAddDeliMen
                'Dim ds As New DataSet
                'Dim da As SqlDataAdapter
                'da = New SqlDataAdapter("Select Top(1) AID,DAID,IDNo,MName,PhNo,Town From TblDMenProfile As S Where AID = N'" &
                '                        DgvMen.CurrentRow.Cells(5).Value & "'", conn)
                Dim dt As DataTable
                dt = Api_DtTable("http://" & ApiUrl & "/api/Setting/Edit_DMen/" & DbName & "/" & DgvMen.CurrentRow.Cells(5).Value)
                'da.Fill(ds, "E")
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
    Private Sub Del_DMen()
        MenuStrip2.Hide()
        If Intr_Condi = False Then
            MsgBox("Offline mode ဖြင့် ဖျက်မရပါ")
            Exit Sub
        End If
        Try
            Dim d2 As Integer = MessageBox.Show("You want to delivery men profile?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim jsonObjectnew As New JObject()
                jsonObjectnew("RegAcNo") = RegAcNo
                jsonObjectnew("RegKey") = RegKey
                jsonObjectnew("title") = DgvMen.CurrentRow.Cells(2).Value
                jsonObjectnew("AID") = DgvMen.CurrentRow.Cells(5).Value
                jsonObjectnew("Oth_AccountNo_List") = Oth_AccountNo_List
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/Del_DMen", jsonToSendnew)

                If responseDictnew.ContainsKey("message") Then

                    If responseDictnew("std") = 0 Then
                        CreateTBL_Off("Delete from TblDMenProfile Where AID = '" & DgvMen.CurrentRow.Cells(5).Value & "';")
                        DgvMen.Rows.Remove(DgvMen.CurrentRow)

                    End If
                    MsgBox(responseDictnew("message").ToString)

                End If
                'Dim log_ As String = "INSERT INTO TblLog (Action,Usr,rKey,Remark) values (N'Delete Delivery Men',N'" &
                '   RegAcNo & "','" & RegKey & "',N'အမည်၊ " & DgvMen.CurrentRow.Cells(2).Value & "');"

                'log_ = log_ & SqLiteUpdateStock("Customer©" & "Delete from TblDMenProfile Where AID = '" &
                '                                DgvMen.CurrentRow.Cells(5).Value & "';", "TblStockUpd")

                ''Dim Del As String = "Delete from TblDMenProfile Where AID = '" & DgvMen.CurrentRow.Cells(5).Value & "';"
                'Dim oth_ As String = SqLiteUpdateStock("Customer©" & Del, "TblStockUpd")

                'If CreateTBL("Delete from TblDMenProfile Where AID = '" & DgvMen.CurrentRow.Cells(5).Value & "' and rKey = '" & RegKey & "';" & log_) Then
                '    CreateTBL_Off("Delete from TblDMenProfile Where AID = '" & DgvMen.CurrentRow.Cells(5).Value & "';")
                '    DgvMen.Rows.Remove(DgvMen.CurrentRow)
                '    MsgBox("Complete!")
                'End If

            End If

        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try

    End Sub
    Private Sub Edit_Profile()
        MenuStrip1.Hide()
        If Intr_Condi = False Then
            MsgBox("Offline mode ဖြင့် ပြင်မရပါ")
            Exit Sub
        End If
        Try
            'Row,AID,DName,PhNo,Address,OAmt,Town From TblDProfile 
            With FrmAddDeli
                'Dim ds As New DataSet
                'Dim da As SqlDataAdapter
                'da = New SqlDataAdapter("Select Top(1)  AID,DName,PhNo,Address,OAmt,Town From TblDProfile As S Where AID = N'" &
                '                        DgvDeli.CurrentRow.Cells(6).Value & "'", conn)
                'da.Fill(ds, "E")

                Dim dt As DataTable
                dt = Api_DtTable("http://" & ApiUrl & "/api/Setting/Edit_Profile_Deli/" & DbName & "/" & DgvDeli.CurrentRow.Cells(6).Value)
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .txtName.Text = dt.Rows(0).Item("DName").ToString
                    .txtPhNo.Text = dt.Rows(0).Item("PhNo").ToString
                    .txtAddress.Text = dt.Rows(0).Item("Address").ToString
                    .txtOrgName.Text = dt.Rows(0).Item("DName").ToString
                    .txtTown.Text = dt.Rows(0).Item("Town").ToString
                    Dim Amt_ As Double = dt.Rows(0).Item("OAmt")
                    .txtYaAmt.Text = Amt_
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
    Private Sub Del_Profile()
        MenuStrip1.Hide()
        If Intr_Condi = False Then
            MsgBox("Offline mode ဖြင့် ဖျက်မရပါ")
            Exit Sub
        End If
        Try
            Dim d2 As Integer = MessageBox.Show("You want to deli profile?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then

                Dim jsonObjectnew As New JObject()
                jsonObjectnew("RegAcNo") = RegAcNo
                jsonObjectnew("RegKey") = RegKey
                jsonObjectnew("title") = DgvDeli.CurrentRow.Cells(1).Value
                jsonObjectnew("AID") = DgvDeli.CurrentRow.Cells(6).Value




                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/Del_Profile", jsonToSendnew)

                If responseDictnew.ContainsKey("message") Then

                    If responseDictnew("std") = 0 Then
                        CreateTBL_Off("Delete from TblDProfile Where AID = '" & DgvDeli.CurrentRow.Cells(6).Value & "';" &
                                      "Delete from TblDMenProfile Where DAID = '" & DgvDeli.CurrentRow.Cells(6).Value & "';")
                        DgvDeli.Rows.Remove(DgvDeli.CurrentRow)
                        DgvMen.DataSource = Nothing

                    End If
                    MsgBox(responseDictnew("message").ToString)

                End If



                'Dim Stq As String = "" ' " +  ISNULL(S.OAmt,0)"
                'Dim Q1 As String = "((ISNULL((Select  Sum(((Price -  Discount) *  Qty) - (RQty * (Price  -  Discount))) As Amt from TblSale As D where D.DliAID = S.AID  " &
                '    "and D.DliCashType = 'COD' and rKey = '" & RegKey & "' Group By D.DliAID),0)" & Stq & ") "
                'Q1 = Q1 & " - ISNULL((Select Sum(InAmt - OutAmt) from TblBalance As D1 where D1.DliAID = S.AID  and D1.DliCashType = 'COD' and rKey = '" & RegKey & "' Group By D1.DliAID),0)) As Blc"

                'Dim qry As String = "Select " + Q1 + " from TblDProfile As S Where rKey = '" & RegKey
                'qry = qry & "' and AID = N'" & DgvDeli.CurrentRow.Cells(6).Value & "'"
                'Dim Amt_ As Double = GetString_to_Double(qry)
                'If Amt_ = 0 Then
                '    Dim log_ As String = "INSERT INTO TblLog (Action,Usr,rKey,Remark) values (N'Delete Deli',N'" &
                '   RegAcNo & "','" & RegKey & "',N'အမည်၊ " & DgvDeli.CurrentRow.Cells(1).Value & "');"
                '    log_ = log_ & "Delete from TblDMenProfile Where DAID = '" & DgvDeli.CurrentRow.Cells(6).Value & "' and rKey = '" & RegKey & "';"

                '    Dim Del As String = "Delete from TblDProfile Where AID = '" & DgvDeli.CurrentRow.Cells(6).Value & "';" &
                '        "Delete from TblDMenProfile Where DAID = '" & DgvDeli.CurrentRow.Cells(6).Value & "';"
                '    Dim oth_ As String = SqLiteUpdateStock("Customer©" & Del, "TblStockUpd")

                '    If CreateTBL("Delete from TblDProfile Where AID = '" & DgvDeli.CurrentRow.Cells(6).Value & "' and rKey = '" & RegKey & "';" & log_ & oth_) Then
                '        CreateTBL_Off("Delete from TblDProfile Where AID = '" & DgvDeli.CurrentRow.Cells(6).Value & "';" &
                '                      "Delete from TblDMenProfile Where DAID = '" & DgvDeli.CurrentRow.Cells(6).Value & "';")
                '        DgvDeli.Rows.Remove(DgvDeli.CurrentRow)
                '        DgvMen.DataSource = Nothing
                '        MsgBox("Complete!")
                '    End If
                'Else
                '    MsgBox("ငွေလက်ကျန် (" & Amt_ & ") ရှိနေသဖြင့် ဖျက်မရပါ!")
                'End If
            End If
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub MenuStrip1_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip1.MouseLeave
        MenuStrip1.Hide()
    End Sub
    Private Sub MenuStrip1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip1.Paint
        Form_Gradient(Me.MenuStrip1, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub Dgv_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles DgvDeli.MouseClick
        Try
            If DgvDeli.Rows.Count > 0 Then
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = DgvDeli.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = DgvDeli.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = DgvDeli.HitTest(e.X, e.Y)
                    If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                        MenuStrip1.Location = New Point(e.X - 10, e.Y + 30)
                        MenuStrip1.Show()
                    End If
                End If
            End If
            '     End If
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub MenuStrip2_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip2.MouseLeave
        MenuStrip2.Hide()
    End Sub
    Private Sub MenuStrip2_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip2.Paint
        Form_Gradient(Me.MenuStrip2, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub DgvMen_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles DgvMen.MouseClick
        Try
            If DgvMen.Rows.Count > 0 Then
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = DgvMen.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = DgvMen.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = DgvMen.HitTest(e.X - 10, e.Y)
                    If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                        MenuStrip2.Location = New Point(e.X + 300, e.Y + 30)
                        MenuStrip2.Show()
                    End If
                End If
            End If
            '     End If
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub DataGridView1_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvDeli.CellDoubleClick
        Try
            If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
                Dim clickedCellValue As String = DgvDeli.Rows(e.RowIndex).Cells(6).Value.ToString
                LoadDeliMen(clickedCellValue)
            End If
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
            dt = Api_DtTable("http://" & ApiUrl & "/api/Setting/LoadDeliMen/" & DbName & "/" & RegKey)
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