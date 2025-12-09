Imports Newtonsoft.Json.Linq

Public Class FrmSalePerson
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
    Private Sub FrmStore_Load(sender As Object, e As EventArgs) Handles Me.Load
        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("ပြင်ရန်", Nothing, New EventHandler(AddressOf Edit_))
        MenuStrip1.Items.Add("ဖျက်ရန်", Nothing, New EventHandler(AddressOf Dele))
        MenuStrip1.Hide()
        loadDGV()
        DesignDGV(DgvEdit)
    End Sub
    Private Sub Edit_()
        MenuStrip1.Hide()
        Try
            With FrmAddSalePerson
                .txtName.Text = DgvEdit.CurrentRow.Cells(0).Value
                .txtOrgName.Text = DgvEdit.CurrentRow.Cells(0).Value
                .AID.Text = DgvEdit.CurrentRow.Cells(1).Value
                .ShowDialog()
            End With

        Catch ex As Exception

        End Try
    End Sub
    Private Sub Dele()
        MenuStrip1.Hide()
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
                jsonObjectnew("Staff") = DgvEdit.CurrentRow.Cells(0).Value.ToString
                jsonObjectnew("AID") = DgvEdit.CurrentRow.Cells(1).Value.ToString
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/Del_Staff", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        CreateTBL_Off("Delete from TblStaff Where Staff = '" & DgvEdit.CurrentRow.Cells(0).Value & "';")
                        SendNoti("", "Delete from TblStaff Where Staff = '" & DgvEdit.CurrentRow.Cells(0).Value & "'«")
                        DgvEdit.Rows.Remove(DgvEdit.CurrentRow)
                    End If
                    MsgBox(responseDictnew("message").ToString)
                End If
            End If

        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try

    End Sub

    Public Sub loadDGV()
        Try
            'Dim Rnt As String = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,Store,AID From TblStore Where rKey = '" & RegKey & "'"
            'Dim da As SqlDataAdapter
            'Dim ds As New DataSet
            'da = New SqlDataAdapter(Rnt, conn)
            'da.Fill(ds, "E")
            Dim dt As DataTable
            dt = Api_DtTable("http://" & ApiUrl & "/api/Splesh/Get_StaffName/" & DbName & "/" & RegKey)
            '  string qry = "Select AID,Staff From TblStaff Where  rKey = '" + rkey + "' and Staff <>''";
            With DgvEdit
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 2
                    .Columns(0).DataPropertyName = "Staff"
                    .Columns(1).DataPropertyName = "AID"
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders

                End If
            End With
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
    Private Sub DataGridView1_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles DgvEdit.MouseClick
        Try
            If DgvEdit.Rows.Count > 0 Then
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = DgvEdit.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = DgvEdit.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = DgvEdit.HitTest(e.X, e.Y)
                    If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                        MenuStrip1.Location = New Point(e.X, e.Y + 10)
                        MenuStrip1.Show()
                    End If
                End If
            End If
            '     End If
        Catch ex As Exception
            MsgBox("Invalid Edit!")
        End Try
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        FrmAddSalePerson.txtOrgName.Text = ""
        FrmAddSalePerson.AID.Text = ""
        FrmAddSalePerson.ShowDialog()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Me.Close()
    End Sub
End Class